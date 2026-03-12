using DungeonCore.Core;

namespace DungeonCore.World;

public class Map
{
    private readonly Tile[,] _tiles;

    public int Width  => Constants.MapWidth;
    public int Height => Constants.MapHeight;

    public Map(int seed = 0)
    {
        _tiles = new Tile[Width, Height];
        var terrainNoise = new PerlinNoise(seed);
        var objectNoise  = new PerlinNoise(seed + 1); // offset seed → independent pattern
        Generate(terrainNoise, objectNoise);
    }

    private void Generate(PerlinNoise terrainNoise, PerlinNoise objectNoise)
    {
        // ── Terrain frequencies ─────────────────────────────────────────
        const float scale      = 0.07f;
        const float scale2     = 0.18f;
        const float octave2Mix = 0.35f;

        // ── Object frequencies ──────────────────────────────────────────
        const float objScale      = 0.15f;
        const float objScale2     = 0.30f;
        const float objOctave2Mix = 0.40f;

        // Tiles are placed where noise exceeds these thresholds (higher = rarer)
        const float rock1Threshold = 0.72f;
        const float rock2Threshold = 0.68f;

        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                // 1. Terrain pass
                float t = terrainNoise.Sample(x * scale,  y * scale)  * (1f - octave2Mix)
                        + terrainNoise.Sample(x * scale2, y * scale2) * octave2Mix;

                Tile ground = t < Constants.WaterThreshold ? Tile.Water : Tile.Grass;
                _tiles[x, y] = ground;

                // 2. Object pass — only on walkable ground
                if (!ground.IsPassable) continue;

                float o = objectNoise.Sample(x * objScale,  y * objScale)  * (1f - objOctave2Mix)
                        + objectNoise.Sample(x * objScale2, y * objScale2) * objOctave2Mix;

                if      (o > rock1Threshold) _tiles[x, y] = Tile.Rock;
                else if (o > rock2Threshold) _tiles[x, y] = Tile.Rock2;
            }
        }
    }

    public Tile GetTile(int x, int y) => _tiles[x, y];

    public void SetTile(int x, int y, Tile tile) => _tiles[x, y] = tile;

    /// <summary>
    /// Returns true when the tile at (x, y) can be walked on.
    /// Out-of-bounds coordinates always return false.
    /// </summary>
    public bool IsPassable(int x, int y)
    {
        if (x < 0 || x >= Width || y < 0 || y >= Height) return false;
        return _tiles[x, y].IsPassable;
    }
}
