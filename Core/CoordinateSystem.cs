using System;
using Microsoft.Xna.Framework;

namespace DungeonCore.Core;

public static class CoordinateSystem
{
    /// <summary>
    /// Converts a grid coordinate to the top-left screen position of that tile.
    /// startX is the horizontal screen centre (PreferredBackBufferWidth / 2).
    /// </summary>
    public static Vector2 GridToScreen(int x, int y, float startX)
    {
        float screenX = startX + (x - y) * (Constants.TileWidth / 2f) - Constants.TileWidth / 2f;
        float screenY = Constants.StartY + (x + y) * (Constants.TileHeight / 4f);
        return new Vector2(screenX, screenY);
    }

    /// <summary>
    /// Converts a screen position back to the nearest grid tile.
    /// Returns false when the result lies outside the map bounds.
    /// </summary>
    public static bool ScreenToGrid(Vector2 screenPos, float startX, out int gridX, out int gridY)
    {
        float tileHalfW = Constants.TileWidth / 2f;
        float tileHalfH = Constants.TileHeight / 4f;

        float relX = screenPos.X - startX;
        float relY = screenPos.Y - Constants.StartY - tileHalfH;

        float fx = (relX / tileHalfW + relY / tileHalfH) / 2f;
        float fy = (relY / tileHalfH - relX / tileHalfW) / 2f;

        gridX = (int)Math.Round(fx);
        gridY = (int)Math.Round(fy);

        return gridX >= 0 && gridX < Constants.MapWidth &&
               gridY >= 0 && gridY < Constants.MapHeight;
    }
}
