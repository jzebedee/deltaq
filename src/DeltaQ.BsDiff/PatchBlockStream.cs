using ICSharpCode.SharpZipLib.BZip2;
using System;
using System.IO;

namespace DeltaQ.BsDiff;

/// <summary>
/// Read-only BZip2 decoder for one patch block. SharpZipLib (1.4.2) reports malformed compressed data with
/// <see cref="BZip2Exception"/> or <see cref="EndOfStreamException"/>, but some inputs make its decoder throw
/// <see cref="IndexOutOfRangeException"/> or <see cref="NullReferenceException"/> instead (found by fuzz/ bspatch).
/// All of these mean the patch is corrupt, so they surface as <see cref="InvalidOperationException"/>
/// ("Corrupt patch") like every other patch validation failure. I/O errors from the underlying patch stream and
/// out-of-memory conditions propagate unchanged.
/// </summary>
internal sealed class PatchBlockStream : Stream
{
    private readonly Stream _decoder;

    private PatchBlockStream(Stream decoder) => _decoder = decoder;

    public static Stream Open(Stream compressed)
    {
        try
        {
            return new PatchBlockStream(new BZip2InputStream(compressed));
        }
        catch (Exception ex) when (IsDecodeError(ex))
        {
            compressed.Dispose();
            throw Corrupt(ex);
        }
    }

    public override int Read(byte[] buffer, int offset, int count)
    {
        try
        {
            return _decoder.Read(buffer, offset, count);
        }
        catch (Exception ex) when (IsDecodeError(ex))
        {
            throw Corrupt(ex);
        }
    }

#if NET
    public override int Read(Span<byte> buffer)
    {
        try
        {
            return _decoder.Read(buffer);
        }
        catch (Exception ex) when (IsDecodeError(ex))
        {
            throw Corrupt(ex);
        }
    }
#endif

    private static bool IsDecodeError(Exception ex)
        => ex is EndOfStreamException or not (IOException or OutOfMemoryException);

    private static InvalidOperationException Corrupt(Exception inner) => new("Corrupt patch", inner);

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _decoder.Dispose();
        }
        base.Dispose(disposing);
    }

    public override bool CanRead => true;
    public override bool CanSeek => false;
    public override bool CanWrite => false;
    public override long Length => throw new NotSupportedException();
    public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
    public override void Flush() { }
    public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
    public override void SetLength(long value) => throw new NotSupportedException();
    public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
}
