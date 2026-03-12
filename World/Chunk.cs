using DungeonCore.Core;

namespace DungeonCore.World;

public class Chunk
{
    public readonly int ChunkX;
    public readonly int ChunkY;
    private readonly Tile[,] _tiles;

    public Chunk(int chunkX, int chunkY)
    {
        ChunkX = chunkX;
        ChunkY = chunkY;
        _tiles = new Tile[Constants.ChunkSize, Constants.ChunkSize];
    }

    /// <summary>Local tile coordinates (0..ChunkSize-1).</summary>
    public Tile GetTile(int localX, int localY) => _tiles[localX, localY];
    public void SetTile(int localX, int localY, Tile tile) => _tiles[localX, localY] = tile;
}
