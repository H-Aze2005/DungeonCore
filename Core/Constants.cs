namespace DungeonCore.Core;

public static class Constants
{
    // Tile dimensions (must match your tile sprite size)
    public const int TileWidth  = 64;
    public const int TileHeight = 64;

    // Chunk size in tiles
    public const int ChunkSize = 16;

    // How many chunks around the player to keep loaded/unloaded
    public const int ChunkLoadRadius   = 4;
    public const int ChunkUnloadRadius = 6;  // must be > ChunkLoadRadius

    // World origin — screen Y position of the map's top point
    public const float StartY = 0f;

    // Player movement speed in pixels per second
    public const float PlayerSpeed = 150f;

    // Player hitbox size in pixels (square)
    public const int HitboxSize = 8;

    // Perlin noise terrain thresholds (tune to taste)
    public const float WaterThreshold = 0.38f;  // below → water
}
