using System.IO;
using System.Media;

namespace MiaoCap.Services;

public static class SoundService
{
    private static readonly object SyncRoot = new();
    private static SoundPlayer? _player;

    public static bool Enabled { get; set; }

    public static void PlayCapture() => Play(CreateWave(
        new Tone(880, 0.16f),
        new Tone(1320, 0.10f)));

    public static void PlayRecord() => Play(CreateWave(
        new Tone(220, 0.18f),
        new Tone(440, 0.12f)));

    public static void PlayStop() => Play(CreateWave(
        new Tone(660, 0.13f),
        new Tone(440, 0.11f)));

    public static void PlayError() => Play(CreateWave(new Tone(160, 0.22f)));

    private static void Play(byte[] wave)
    {
        if (!Enabled)
        {
            return;
        }

        try
        {
            lock (SyncRoot)
            {
                _player ??= new SoundPlayer();
                _player.Stream = new MemoryStream(wave);
                _player.Play();
            }
        }
        catch
        {
            // Audio feedback must never interrupt capture or recording.
        }
    }

    private static byte[] CreateWave(params Tone[] tones)
    {
        const int sampleRate = 44100;
        const int durationMilliseconds = 220;
        var sampleCount = sampleRate * durationMilliseconds / 1000;
        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);
        writer.Write("RIFF"u8);
        writer.Write(36 + sampleCount * 2);
        writer.Write("WAVE"u8);
        writer.Write("fmt "u8);
        writer.Write(16);
        writer.Write((short)1);
        writer.Write((short)1);
        writer.Write(sampleRate);
        writer.Write(sampleRate * 2);
        writer.Write((short)2);
        writer.Write((short)16);
        writer.Write("data"u8);
        writer.Write(sampleCount * 2);

        for (var index = 0; index < sampleCount; index++)
        {
            var time = index / (double)sampleRate;
            var progress = index / (double)sampleCount;
            var envelope = Math.Sin(Math.PI * progress);
            double sample = 0;
            foreach (var tone in tones)
            {
                sample += Math.Sin(2 * Math.PI * tone.Frequency * time) * tone.Volume;
            }

            sample *= envelope;
            writer.Write((short)Math.Clamp(sample * 32767, -32768, 32767));
        }

        writer.Flush();
        return stream.ToArray();
    }

    private readonly record struct Tone(double Frequency, double Volume);
}
