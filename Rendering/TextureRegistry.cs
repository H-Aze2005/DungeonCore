using System.Collections.Generic;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using DungeonCore.World;

namespace DungeonCore.Rendering;

/// <summary>
/// Central store for all game textures. Load once; query anywhere.
/// Add new tile types here — no other file needs to change.
/// </summary>
public class TextureRegistry
{
    private readonly Dictionary<TileType, Texture2D> _tileTextures = new();
    private Texture2D _playerTexture = null!;
    private Texture2D _slimeTexture  = null!;

    public void Load(ContentManager content)
    {
        var grass      = content.Load<Texture2D>("grass_tile");
        var water      = content.Load<Texture2D>("water");
        var rock       = content.Load<Texture2D>("rock");
        var rock2      = content.Load<Texture2D>("rock_2");
        var worldStone = content.Load<Texture2D>("world_stone");

        _tileTextures[TileType.Grass]      = grass;
        _tileTextures[TileType.Rock]       = rock;
        _tileTextures[TileType.Rock2]      = rock2;
        _tileTextures[TileType.Water]      = water;
        _tileTextures[TileType.WorldStone] = worldStone;

        // Fallback tiles reuse grass until art is added
        _tileTextures[TileType.Stone] = grass;
        _tileTextures[TileType.Wall]  = grass;
    }

    public void LoadPlayer(ContentManager content)
        => _playerTexture = content.Load<Texture2D>("player");

    public void LoadSlime(ContentManager content)
        => _slimeTexture = content.Load<Texture2D>("slime");

    /// <summary>Returns the texture for a tile type, falling back to grass.</summary>
    public Texture2D ForTile(TileType type)
        => _tileTextures.TryGetValue(type, out var t) ? t : _tileTextures[TileType.Grass];

    public Texture2D Player => _playerTexture;
    public Texture2D Slime  => _slimeTexture;
}
