using System;

namespace DungeonCore.Core;

/// <summary>
/// Classic improved Perlin noise (Ken Perlin, 2002).
/// Call <see cref="Sample"/> with any (x, y) to get a value in [0, 1].
/// </summary>
public class PerlinNoise
{
    private readonly int[] _p = new int[512];

    // Ken Perlin's reference permutation table
    private static readonly int[] Permutation =
    [
        151,160,137, 91, 90, 15,131, 13,201, 95, 96, 53,194,233,  7,225,
        140, 36,103, 30, 69,142,  8, 99, 37,240, 21, 10, 23,190,  6,148,
        247,120,234, 75,  0, 26,197, 62, 94,252,219,203,117, 35, 11, 32,
         57,177, 33, 88,237,149, 56, 87,174, 20,125,136,171,168, 68,175,
         74,165, 71,134,139, 48, 27,166, 77,146,158,231, 83,111,229,122,
         60,211,133,230,220,105, 92, 41, 55, 46,245, 40,244,102,143, 54,
         65, 25, 63,161,  1,216, 80, 73,209, 76,132,187,208, 89, 18,169,
        200,196,135,130,116,188,159, 86,164,100,109,198,173,186,  3, 64,
         52,217,226,250,124,123,  5,202, 38,147,118,126,255, 82, 85,212,
        207,206, 59,227, 47, 16, 58, 17,182,189, 28, 42,223,183,170,213,
        119,248,152,  2, 44,154,163, 70,221,153,101,155,167, 43,172,  9,
        129, 22, 39,253, 19, 98,108,110, 79,113,224,232,178,185,112,104,
        218,246, 97,228,251, 34,242,193,238,210,144, 12,191,179,162,241,
         81, 51,145,235,249, 14,239,107, 49,192,214, 31,181,199,106,157,
        184, 84,204,176,115,121, 50, 45,127,  4,150,254,138,236,205, 93,
        222,114, 67, 29, 24, 72,243,141,128,195, 78, 66,215, 61,156,180
    ];

    public PerlinNoise(int seed = 0)
    {
        int[] src = (int[])Permutation.Clone();
        if (seed != 0) Shuffle(src, seed);

        for (int i = 0; i < 256; i++)
            _p[i] = _p[i + 256] = src[i];
    }

    /// <summary>Returns a smoothed noise value in [0, 1].</summary>
    public float Sample(float x, float y)
        => (Noise(x, y) + 1f) * 0.5f;

    // ── internals ──────────────────────────────────────────────────────────

    private float Noise(float x, float y)
    {
        int X = (int)MathF.Floor(x) & 255;
        int Y = (int)MathF.Floor(y) & 255;
        x -= MathF.Floor(x);
        y -= MathF.Floor(y);

        float u = Fade(x), v = Fade(y);

        int a  = _p[X]     + Y; int aa = _p[a]; int ab = _p[a + 1];
        int b  = _p[X + 1] + Y; int ba = _p[b]; int bb = _p[b + 1];

        return Lerp(v,
            Lerp(u, Grad(_p[aa], x,     y    ), Grad(_p[ba], x - 1, y    )),
            Lerp(u, Grad(_p[ab], x,     y - 1), Grad(_p[bb], x - 1, y - 1)));
    }

    private static float Fade(float t) => t * t * t * (t * (t * 6 - 15) + 10);
    private static float Lerp(float t, float a, float b) => a + t * (b - a);

    private static float Grad(int hash, float x, float y)
    {
        int h   = hash & 3;
        float u = h < 2 ? x : y;
        float v = h < 2 ? y : x;
        return ((h & 1) == 0 ? u : -u) + ((h & 2) == 0 ? v : -v);
    }

    private static void Shuffle(int[] arr, int seed)
    {
        var rng = new Random(seed);
        for (int i = arr.Length - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            (arr[i], arr[j]) = (arr[j], arr[i]);
        }
    }
}
