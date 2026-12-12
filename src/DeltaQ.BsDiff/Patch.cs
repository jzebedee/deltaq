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
            => diff.Slice((int)offset, length > 0 ? (int)length : diff.Length - (int)offset).AsStream();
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
            headerStream.Read(header);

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

            if (controlLength < 0 || diffLength < 0 || newSize < 0)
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
            Span<byte> ctrlBuffer = stackalloc byte[sizeof(long) * 3];
            ReadOnlySpan<byte> addBuffer = ctrlBuffer[..sizeof(long)];
            ReadOnlySpan<byte> copyBuffer = ctrlBuffer[sizeof(long)..(sizeof(long) * 2)];
            ReadOnlySpan<byte> seekBuffer = ctrlBuffer[(sizeof(long) * 2)..];
            while (output.Position < newSize)
            {
                //read control data:
                // set of triples (x,y,z) meaning
                ctrl.Read(ctrlBuffer);

                // add x bytes from oldfile to x bytes from the diff block;
                var addSize = addBuffer.ReadPackedLong();
                // copy y bytes from the extra block;
                var copySize = copyBuffer.ReadPackedLong();
                // seek forwards in oldfile by z bytes;
                var seekAmount = seekBuffer.ReadPackedLong();

                // sanity-check
                if (output.Position + addSize > newSize)
                {
                    ThrowOnCorruptPatch();
                }

                // read diff string in chunks

                while (addSize > 0)
                {
                    int length = (int)Math.Min(addSize, int.MaxValue);
                    using var diffBufferOwner = SpanOwner<byte>.Allocate(length);
                    using var inputBufferOwner = SpanOwner<byte>.Allocate(length);
                    var diffBuffer = diffBufferOwner.Span;
                    var inputBuffer = inputBufferOwner.Span;
                    var diffBytesRead = diff.Read(diffBuffer);
                    var inputBytesRead = input.Read(inputBuffer);

                    if (inputBytesRead != diffBytesRead)
                    {
                        ThrowOnCorruptPatch();
                    }

                    // add old data to diff string
                    VectorHelpers.AddSpans(diffBuffer[..diffBytesRead], inputBuffer[..inputBytesRead]);

                    output.Write(diffBuffer[..diffBytesRead]);
                    addSize -= diffBytesRead;
                }

                // sanity-check
                if (output.Position + copySize > newSize)
                {
                    ThrowOnCorruptPatch();
                }

                // read extra string in chunks
                while (copySize > 0)
                {
                    int length = (int)Math.Min(copySize, int.MaxValue);
                    using var extraBufferOwner = SpanOwner<byte>.Allocate(length);
                    var extraBuffer = extraBufferOwner.Span;
                    var bytesRead = extra.Read(extraBuffer);
                    output.Write(extraBuffer[..bytesRead]);
                    copySize -= bytesRead;
                }

                // adjust position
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
