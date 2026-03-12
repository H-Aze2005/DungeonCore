namespace DungeonCore.Core;

public static class Constants
{
    // Tile dimensions (must match your tile sprite size)
    public const int TileWidth = 64;
    public const int TileHeight = 64;

    // Map size in tiles
    public const int MapWidth = 10;
    public const int MapHeight = 10;

    // World origin — screen Y position of the map's top point
    public const float StartY = 100f;

    // Player movement speed in pixels per second
    public const float PlayerSpeed = 150f;

    // Player hitbox size in pixels (square)
    public const int HitboxSize = 16;
}
