using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using DungeonCore.Core;
using DungeonCore.World;

namespace DungeonCore.Rendering;

public class MapRenderer
{
    private readonly Map _map;
    private readonly Texture2D _grassTile;
    private readonly float _startX;

    public MapRenderer(Map map, Texture2D grassTile, float startX)
    {
        _map = map;
        _grassTile = grassTile;
        _startX = startX;
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        for (int y = 0; y < _map.Height; y++)
            for (int x = 0; x < _map.Width; x++)
                spriteBatch.Draw(_grassTile, CoordinateSystem.GridToScreen(x, y, _startX), Color.White);
    }
}
