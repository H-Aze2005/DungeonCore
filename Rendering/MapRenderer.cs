using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using DungeonCore.Core;
using DungeonCore.World;

namespace DungeonCore.Rendering;

public class MapRenderer
{
    private readonly Map             _map;
    private readonly TextureRegistry _textures;
    private readonly float           _startX;

    public MapRenderer(Map map, TextureRegistry textures, float startX)
    {
        _map      = map;
        _textures = textures;
        _startX   = startX;
    }

    /// <summary>
    /// Registers all tile draw calls into the scene.
    /// Depth = x + y so back-row tiles sort before front-row tiles.
    /// Object tiles get +0.5 so they always render on top of the ground at the same cell.
    /// </summary>
    public void CollectDrawCalls(SceneRenderer scene)
    {
        for (int y = 0; y < _map.Height; y++)
        {
            for (int x = 0; x < _map.Width; x++)
            {
                Tile    tile  = _map.GetTile(x, y);
                Vector2 pos   = CoordinateSystem.GridToScreen(x, y, _startX);
                float   depth = x + y;

                // Ground layer — always draw the grass base
                scene.Add(new DrawCall(_textures.ForTile(TileType.Grass), pos, Color.White, depth));

                // Object layer — non-grass tiles sit slightly in front at the same depth bucket
                if (tile.Type != TileType.Grass)
                    scene.Add(new DrawCall(_textures.ForTile(tile.Type), pos, Color.White, depth + 0.5f));
            }
        }
    }
}
