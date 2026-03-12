namespace DungeonCore.World;

public struct Tile
{
    public TileType Type;
    public bool IsPassable;

    public static Tile Grass => new Tile { Type = TileType.Grass, IsPassable = true  };
    public static Tile Stone => new Tile { Type = TileType.Stone, IsPassable = true  };
    public static Tile Water => new Tile { Type = TileType.Water, IsPassable = false };
    public static Tile Wall  => new Tile { Type = TileType.Wall,  IsPassable = false };
    public static Tile Rock       => new Tile { Type = TileType.Rock,       IsPassable = false };
    public static Tile Rock2      => new Tile { Type = TileType.Rock2,      IsPassable = false };
    public static Tile WorldStone => new Tile { Type = TileType.WorldStone, IsPassable = false };
}
