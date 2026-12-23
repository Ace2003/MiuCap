namespace MiaoCap.Services;

public sealed record VideoEncodingOptions(int Width, int Height, int Fps = 30, int? Bitrate = null, bool PreferHardware = true)
{
    public int NormalizedWidth => Math.Max(2, Width & ~1);

    public int NormalizedHeight => Math.Max(2, Height & ~1);

    public int NormalizedFps => Math.Clamp(Fps, 1, 60);

    public int NormalizedBitrate => Bitrate ?? Math.Clamp(NormalizedWidth * NormalizedHeight * 4, 1_000_000, 12_000_000);
}
