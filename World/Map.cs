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
        Generate(new PerlinNoise(seed));
    }

    private void Generate(PerlinNoise noise)
    {
        // Primary frequency — smaller = larger terrain features
        const float scale      = 0.07f;
        // Second octave adds finer detail
        const float scale2     = 0.18f;
        const float octave2Mix = 0.35f;

        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                float n = noise.Sample(x * scale,  y * scale)  * (1f - octave2Mix)
                        + noise.Sample(x * scale2, y * scale2) * octave2Mix;

                _tiles[x, y] = n < Constants.WaterThreshold ? Tile.Water : Tile.Grass;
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
