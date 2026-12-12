using CommunityToolkit.HighPerformance;
using CommunityToolkit.HighPerformance.Buffers;
using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;

namespace DeltaQ.BsDiff;
using static Constants;

public static class Patch
{
    /// <summary>
    /// Opens a BSDIFF-format patch at a specific position
    /// </summary>
    /// <param name="offset">Zero-based offset into the patch</param>
    /// <param name="length">Length of the Stream from offset, or 0 for the rest of the patch</param>
    /// <returns>Readable, seekable stream with specified offset and length</returns>
    public delegate Stream OpenPatchStream(long offset, long length);

    /// <summary>
    /// Applies a BSDIFF-format patch to an original and produces the updated version
    /// </summary>
    /// <param name="input">Byte array of the original (older) data</param>
    /// <param name="diff">Byte array of the BSDIFF-format patch data</param>
    /// <param name="output">Writable stream where the updated data will be written</param>
    public static void Apply(ReadOnlyMemory<byte> input, ReadOnlyMemory<byte> diff, Stream output)
    {
        var newSize = CreatePatchStreams(openPatchStream, out Stream controlStream, out Stream diffStream, out Stream extraStream);

        // prepare to read three parts of the patch in parallel
        using var inputStream = input.AsStream();
        ApplyInternal(newSize, inputStream, controlStream, diffStream, extraStream, output);
        return;

        Stream openPatchStream(long offset, long length)
        {
            // offsets and lengths come from the patch header, so a malformed patch can point outside the buffer
            if (offset < 0 || offset > diff.Length || length < 0 || length > diff.Length - offset)
            {
                ThrowOnCorruptPatch();
            }

            return diff.Slice((int)offset, length > 0 ? (int)length : diff.Length - (int)offset).AsStream();
        }
    }

    /// <summary>
    /// Applies a BSDIFF-format patch to an original and produces the updated version
    /// </summary>
    /// <param name="input">Readable, seekable stream of the original (older) data</param>
    /// <param name="openPatchStream"><see cref="OpenPatchStream"/></param>
    /// <param name="output">Writable stream where the updated data will be written</param>
    public static void Apply(Stream input, OpenPatchStream openPatchStream, Stream output)
    {
        var newSize = CreatePatchStreams(openPatchStream, out Stream controlStream, out Stream diffStream, out Stream extraStream);

        // prepare to read three parts of the patch in parallel
        ApplyInternal(newSize, input, controlStream, diffStream, extraStream, output);
    }

    private static long CreatePatchStreams(OpenPatchStream openPatchStream, out Stream ctrl, out Stream diff, out Stream extra)
    {
        // read header
        long controlLength, diffLength, newSize;
        using (var headerStream = openPatchStream(0, HeaderSize))
        {
            // check patch stream capabilities
            if (!headerStream.CanRead)
            {
                ThrowOnBadPatchStream("Patch stream must be readable");
            }

            if (!headerStream.CanSeek)
            {
                ThrowOnBadPatchStream("Patch stream must be seekable");
            }

            Span<byte> header = stackalloc byte[HeaderSize];
            if (ReadFully(headerStream, header) != HeaderSize)
            {
                ThrowOnCorruptPatch();
            }

            // check for appropriate magic
            var signature = header.ReadPackedLong();
            if (signature != Signature)
            {
                ThrowOnCorruptPatch();
            }

            // read lengths from header
            controlLength = header[HeaderOffsetCtrl..].ReadPackedLong();
            diffLength = header[HeaderOffsetDiff..].ReadPackedLong();
            newSize = header[HeaderOffsetNewData..].ReadPackedLong();

            // a length of 0 asks openPatchStream for the rest of the patch, and BZip2 never encodes to 0 bytes
            if (controlLength <= 0 || diffLength <= 0 || newSize < 0 || diffLength > long.MaxValue - HeaderSize - controlLength)
            {
                ThrowOnCorruptPatch();
            }
        }

        // prepare to read three parts of the patch in parallel
        Stream
            compressedControlStream = openPatchStream(HeaderSize, controlLength),
            compressedDiffStream = openPatchStream(HeaderSize + controlLength, diffLength),
            compressedExtraStream = openPatchStream(HeaderSize + controlLength + diffLength, 0);

        // decompress each part (to read it)
        ctrl = Diff.GetEncodingStream(compressedControlStream, false);
        diff = Diff.GetEncodingStream(compressedDiffStream, false);
        extra = Diff.GetEncodingStream(compressedExtraStream, false);

        return newSize;

        [DoesNotReturn]
        static void ThrowOnBadPatchStream(string message) => throw new ArgumentException(message, nameof(openPatchStream));
    }

    [DoesNotReturn]
    private static void ThrowOnCorruptPatch() => throw new InvalidOperationException("Corrupt patch");

    /// <summary>Chunk size for add/copy runs; runs are declared by the patch, so they are never allocated whole.</summary>
    private const int BufferSize = 0x10000;

    /// <summary>Reads until <paramref name="buffer"/> is full or the stream ends; returns the number of bytes read.</summary>
    private static int ReadFully(Stream stream, Span<byte> buffer)
    {
        int total = 0;
        while (total < buffer.Length)
        {
            int read = stream.Read(buffer[total..]);
            if (read == 0)
            {
                break;
            }
            total += read;
        }
        return total;
    }

    private static void ApplyInternal(long newSize, Stream input, Stream ctrl, Stream diff, Stream extra, Stream output)
    {
        if (!input.CanRead)
        {
            ThrowOnBadInputStream("Input stream must be readable");
        }

        if (!input.CanSeek)
        {
            ThrowOnBadInputStream("Input stream must be seekable");
        }

        if (!output.CanWrite)
        {
            ThrowOnBadOutputStream("Output stream must be writable");
        }

        using (ctrl)
        using (diff)
        using (extra)
        {
            using var diffBufferOwner = SpanOwner<byte>.Allocate(BufferSize);
            using var inputBufferOwner = SpanOwner<byte>.Allocate(BufferSize);
            var diffBuffer = diffBufferOwner.Span;
            var inputBuffer = inputBufferOwner.Span;

            Span<byte> ctrlBuffer = stackalloc byte[sizeof(long) * 3];
            ReadOnlySpan<byte> addBuffer = ctrlBuffer[..sizeof(long)];
            ReadOnlySpan<byte> copyBuffer = ctrlBuffer[sizeof(long)..(sizeof(long) * 2)];
            ReadOnlySpan<byte> seekBuffer = ctrlBuffer[(sizeof(long) * 2)..];
            while (output.Position < newSize)
            {
                //read control data:
                // set of triples (x,y,z) meaning
                if (ReadFully(ctrl, ctrlBuffer) != ctrlBuffer.Length)
                {
                    ThrowOnCorruptPatch();
                }

                // add x bytes from oldfile to x bytes from the diff block;
                var addSize = addBuffer.ReadPackedLong();
                // copy y bytes from the extra block;
                var copySize = copyBuffer.ReadPackedLong();
                // seek forwards in oldfile by z bytes;
                var seekAmount = seekBuffer.ReadPackedLong();

                // sanity-check (written to avoid overflow: sizes come from the patch)
                if (addSize < 0 || copySize < 0 || addSize > newSize - output.Position)
                {
                    ThrowOnCorruptPatch();
                }

                // read diff string in chunks; old data must supply exactly as many bytes as the diff
                while (addSize > 0)
                {
                    var chunk = (int)Math.Min(addSize, BufferSize);
                    var diffBytesRead = diff.Read(diffBuffer[..chunk]);
                    if (diffBytesRead == 0 || ReadFully(input, inputBuffer[..diffBytesRead]) != diffBytesRead)
                    {
                        ThrowOnCorruptPatch();
                    }

                    // add old data to diff string
                    VectorHelpers.AddSpans(diffBuffer[..diffBytesRead], inputBuffer[..diffBytesRead]);

                    output.Write(diffBuffer[..diffBytesRead]);
                    addSize -= diffBytesRead;
                }

                // sanity-check
                if (copySize > newSize - output.Position)
                {
                    ThrowOnCorruptPatch();
                }

                // read extra string in chunks
                while (copySize > 0)
                {
                    var bytesRead = extra.Read(diffBuffer[..(int)Math.Min(copySize, BufferSize)]);
                    if (bytesRead == 0)
                    {
                        ThrowOnCorruptPatch();
                    }
                    output.Write(diffBuffer[..bytesRead]);
                    copySize -= bytesRead;
                }

                // adjust position; bsdiff only ever seeks within the old data
                if (seekAmount < -input.Position || seekAmount > input.Length - input.Position)
                {
                    ThrowOnCorruptPatch();
                }
                input.Seek(seekAmount, SeekOrigin.Current);
            }
        }

        output.Flush();
        return;

        [DoesNotReturn]
        static void ThrowOnBadInputStream(string message) => throw new ArgumentException(message, nameof(input));

        [DoesNotReturn]
        static void ThrowOnBadOutputStream(string message) => throw new ArgumentException(message, nameof(output));
    }
}
