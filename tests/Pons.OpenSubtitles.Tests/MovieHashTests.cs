namespace Pons.OpenSubtitles.Tests;

public sealed class MovieHashTests
{
    [Fact]
    public void Compute_IsTheLengthPlusTheWordsOfTheFirstAndLast64KiB()
    {
        var data = new byte[300_000];
        new Random(42).NextBytes(data);

        // Written another way than the implementation: BitConverter on a little-endian machine.
        BitConverter.IsLittleEndian.ShouldBeTrue();
        var expected = (ulong)data.Length;
        for (var i = 0; i < 65536; i += 8)
        {
            expected = unchecked(expected + BitConverter.ToUInt64(data, i) + BitConverter.ToUInt64(data, data.Length - 65536 + i));
        }

        using var stream = new MemoryStream(data);
        MovieHash.Compute(stream).ShouldBe(expected.ToString("x16", System.Globalization.CultureInfo.InvariantCulture));
    }

    [Fact]
    public void Compute_AllZeros_IsTheLength()
    {
        using var stream = new MemoryStream(new byte[200_000]);

        MovieHash.Compute(stream).ShouldBe("0000000000030d40");
    }

    [Fact]
    public void Compute_FileUnder128KiB_IsNull()
    {
        using var stream = new MemoryStream(new byte[131_071]);

        MovieHash.Compute(stream).ShouldBeNull();
    }
}
