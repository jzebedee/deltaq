using DeltaQ.BsDiff;
using ICSharpCode.SharpZipLib.BZip2;
using System;
using System.IO;
using System.Security.Cryptography;
using System.Threading.Tasks;
using Xunit;

namespace DeltaQ.Tests;

public class BsPatchTests
{
    private static readonly RandomNumberGenerator _cryptoRNG = RandomNumberGenerator.Create();
    private static byte[] GetRandomFilledBuffer(int count)
    {
        var buffer = new byte[count];
        _cryptoRNG.GetBytes(buffer);
        return buffer;
    }

    [Fact]
    public void BsPatchFlushesOutput()
    {
        var oldBuffer = GetRandomFilledBuffer(0x123);
        var newBuffer = GetRandomFilledBuffer(0x4567);

        //can't use MemoryStream directly as Flush has no effect
        var patchMs = new MemoryStream();
        var wrappedPatchMs = new BufferedStream(patchMs);
        Diff.Create(oldBuffer, newBuffer, wrappedPatchMs, new SuffixSorting.SAIS.SAIS());

        var patchBuffer = patchMs.ToArray();

        var reconstructMs = new MemoryStream();
        var wrappedReconstructMs = new BufferedStream(reconstructMs);
        Patch.Apply(oldBuffer, patchBuffer, wrappedReconstructMs);

        var reconstructedBuffer = reconstructMs.ToArray();

        Assert.Equal(newBuffer, reconstructedBuffer);
    }

    // Malformed patches (found by fuzz/ bspatch target): each must be rejected as corrupt, promptly, without
    // allocating buffers sized by the lengths the patch declares.

    [Fact]
    public Task BsPatchRejectsAddRunLongerThanDiffBlock()
        => AssertCorrupt([], MakePatch(newSize: 10, ctrl: Triple(10, 0, 0), diff: [], extra: []));

    [Fact]
    public Task BsPatchRejectsCopyRunLongerThanExtraBlock()
        => AssertCorrupt([], MakePatch(newSize: 10, ctrl: Triple(0, 10, 0), diff: [], extra: []));

    [Fact]
    public Task BsPatchRejectsAddRunLongerThanOldData()
        => AssertCorrupt(new byte[4], MakePatch(newSize: 8, ctrl: Triple(8, 0, 0), diff: new byte[8], extra: []));

    [Fact]
    public async Task BsPatchRejectsHugeDeclaredRunWithoutHugeAllocation()
    {
        const long huge = 1L << 30;
        long allocated = await AssertCorrupt([], MakePatch(newSize: huge, ctrl: Triple(huge, 0, 0), diff: [], extra: []));
        Assert.True(allocated < 16 * 1024 * 1024, $"allocated {allocated} bytes");
    }

    [Fact]
    public Task BsPatchRejectsTruncatedControlBlock()
        => AssertCorrupt(new byte[4], MakePatch(newSize: 8, ctrl: new byte[12], diff: [], extra: []));

    [Fact]
    public Task BsPatchRejectsSeekBeforeStartOfOldData()
        => AssertCorrupt(new byte[4], MakePatch(newSize: 4, ctrl: [.. Triple(2, 0, -3), .. Triple(2, 0, 0)], diff: new byte[4], extra: []));

    [Fact]
    public Task BsPatchRejectsTruncatedHeader()
        => AssertCorrupt([], MakePatch(newSize: 1, ctrl: Triple(0, 1, 0), diff: [], extra: [1]).AsSpan(0, 20).ToArray());

    [Fact]
    public Task BsPatchRejectsBlockLengthsPastEndOfPatch()
    {
        var patch = MakePatch(newSize: 1, ctrl: Triple(0, 1, 0), diff: [], extra: [1]);
        WritePackedLong(patch.AsSpan(8), patch.Length); // control block length beyond the patch
        return AssertCorrupt([], patch);
    }

    // bspatch fuzz finding: SharpZipLib's BZip2 decoder throws IndexOutOfRangeException on this control block
    private const string FuzzCrashPatch = "QlNESUZGNDAtAAAAAAAAAGgAAAAAAAAAQwQAAAAAAABCWmg5MUFZJlNZFgAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAoF7IAAADZABEABAACAAgACGaaDNNAqPF3JFOFCQFqBeyAEJaaDkxQVkmU1kjzbzkAAAC/e/BpUJRAECCAAAEQAAAAigAEgAgAAQQECAAEAARIABBBIeoDJoPJNihQADQAAJfrVK0S3nDrDLSogIC5ADkKlQg+La8gszHDGcSgvxdyRThQkCPNvOQQlpoORdyRThQkAAAAAA=";

    [Fact]
    public Task BsPatchRejectsFuzzFoundCorruptCompressedBlock()
        => AssertCorrupt([], Convert.FromBase64String(FuzzCrashPatch));

    [Fact]
    public async Task BsPatchRejectsEveryCorruptedOrTruncatedPatchCleanly()
    {
        var oldData = GetRandomFilledBuffer(0x200);
        var newData = (byte[])oldData.Clone();
        newData[0x40] ^= 0x5A;
        var ms = new MemoryStream();
        Diff.Create(oldData, newData, ms, new SuffixSorting.SAIS.SAIS());
        var patch = ms.ToArray();

        await WithinTimeout(TimeSpan.FromSeconds(60), () =>
        {
            for (int i = 0; i < patch.Length; i++)
            {
                var corrupted = (byte[])patch.Clone();
                corrupted[i] ^= 0xFF;
                ApplyOrRejectAsCorrupt(oldData, corrupted);
                ApplyOrRejectAsCorrupt(oldData, patch.AsSpan(0, i).ToArray());
            }
        });

        static void ApplyOrRejectAsCorrupt(byte[] oldData, byte[] patch)
        {
            try
            {
                Patch.Apply(oldData, patch, new MemoryStream());
            }
            catch (InvalidOperationException)
            {
            }
        }
    }

    /// <summary>
    /// Applies the patch on a worker thread; returns bytes it allocated (0 on .NET Framework, which cannot measure it).
    /// Fails if it hangs or does not throw "Corrupt patch".
    /// </summary>
    private static async Task<long> AssertCorrupt(byte[] oldData, byte[] patch)
    {
        long allocated = 0;
        await WithinTimeout(TimeSpan.FromSeconds(30), () =>
        {
            long before = AllocatedBytes();
            try
            {
                Assert.Throws<InvalidOperationException>(() => Patch.Apply(oldData, patch, new MemoryStream()));
            }
            finally
            {
                allocated = AllocatedBytes() - before;
            }
        });
        return allocated;
    }

    /// <summary>Runs <paramref name="action"/> on a worker thread so a hang fails the test instead of stalling the run.</summary>
    private static async Task WithinTimeout(TimeSpan timeout, Action action)
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var work = Task.Run(action, cancellationToken);
        var finished = await Task.WhenAny(work, Task.Delay(timeout, cancellationToken));
        Assert.True(finished == work, "Patch.Apply did not finish");
        await work;
    }

#if NETFRAMEWORK
    private static long AllocatedBytes() => 0;
#else
    private static long AllocatedBytes() => GC.GetAllocatedBytesForCurrentThread();
#endif

    private static byte[] Triple(long add, long copy, long seek)
    {
        var triple = new byte[24];
        WritePackedLong(triple, add);
        WritePackedLong(triple.AsSpan(8), copy);
        WritePackedLong(triple.AsSpan(16), seek);
        return triple;
    }

    private static byte[] MakePatch(long newSize, byte[] ctrl, byte[] diff, byte[] extra)
    {
        byte[] c = Compress(ctrl), d = Compress(diff), e = Compress(extra);
        var patch = new byte[32 + c.Length + d.Length + e.Length];
        "BSDIFF40"u8.CopyTo(patch);
        WritePackedLong(patch.AsSpan(8), c.Length);
        WritePackedLong(patch.AsSpan(16), d.Length);
        WritePackedLong(patch.AsSpan(24), newSize);
        c.CopyTo(patch, 32);
        d.CopyTo(patch, 32 + c.Length);
        e.CopyTo(patch, 32 + c.Length + d.Length);
        return patch;
    }

    private static byte[] Compress(byte[] data)
    {
        var ms = new MemoryStream();
        using (var bz = new BZip2OutputStream(ms) { IsStreamOwner = false })
        {
            bz.Write(data, 0, data.Length);
        }
        return ms.ToArray();
    }

    // BSDIFF "offtin" encoding: little-endian magnitude, sign in the top bit
    private static void WritePackedLong(Span<byte> span, long value)
    {
        ulong magnitude = (ulong)Math.Abs(value);
        for (int i = 0; i < 8; i++)
        {
            span[i] = (byte)(magnitude >> (8 * i));
        }
        if (value < 0)
        {
            span[7] |= 0x80;
        }
    }
}
