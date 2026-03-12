using DungeonCore.Core;

namespace DungeonCore.World;

public class Map
{
    private readonly Tile[,] _tiles;

    public int Width  => Constants.MapWidth;
    public int Height => Constants.MapHeight;

    public Map()
    {
        _tiles = new Tile[Width, Height];
        for (int y = 0; y < Height; y++)
            for (int x = 0; x < Width; x++)
                _tiles[x, y] = Tile.Grass;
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
