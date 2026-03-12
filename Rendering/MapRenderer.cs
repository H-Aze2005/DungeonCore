using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using DungeonCore.Core;
using DungeonCore.World;
using Camera = DungeonCore.Core.Camera;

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
    public void CollectDrawCalls(SceneRenderer scene, float playerDepth, Vector2 playerFeet,
                                 Camera camera, int screenWidth, int screenHeight)
    {
        // Extra tile margin beyond the screen edge to prevent pop-in
        const int margin = 3;

        for (int y = 0; y < _map.Height; y++)
        {
            for (int x = 0; x < _map.Width; x++)
            {
                Vector2 pos = CoordinateSystem.GridToScreen(x, y, _startX);

                // Cull tiles outside the visible viewport
                Vector2 screenPos = pos - camera.Position;
                if (screenPos.X < -Constants.TileWidth  * margin ||
                    screenPos.X >  screenWidth  + Constants.TileWidth  * margin ||
                    screenPos.Y < -Constants.TileHeight * margin ||
                    screenPos.Y >  screenHeight + Constants.TileHeight * margin)
                    continue;

                Tile tile = _map.GetTile(x, y);
                float depth = x + y;

                bool isObjectTile = tile.Type == TileType.Rock || tile.Type == TileType.Rock2;
                TileType groundType = isObjectTile ? TileType.Grass : tile.Type;
                scene.Add(new DrawCall(_textures.ForTile(groundType), pos, Color.White, depth));

                if (isObjectTile)
                {
                    Texture2D objTexture = _textures.ForTile(tile.Type);
                    int heightOverhang = objTexture.Height - Constants.TileHeight;
                    Vector2 objPos = pos - new Vector2(0, heightOverhang);
                    float objDepth = depth + 0.5f;

                    // Correct direction: player is behind when depth is smaller
                    bool playerBehind = playerDepth < objDepth - 0.05f;

                    // Fade only when player is actually within this object's screen footprint
                    float objBaseX = pos.X + Constants.TileWidth / 2f;
                    float objBaseY = pos.Y + Constants.TileHeight / 2f; // bottom tip of diamond = ground level

                    bool nearObject =
                        MathF.Abs(playerFeet.X - objBaseX) < Constants.TileWidth * 0.45f &&
                        playerFeet.Y >= objPos.Y &&          // player feet below top of sprite
                        playerFeet.Y <= objBaseY + 4f;       // player feet at or near object ground level

                    Color tint = (playerBehind && nearObject) ? Color.White * 0.45f : Color.White;

                    scene.Add(new DrawCall(objTexture, objPos, tint, objDepth));
                }
            }
        }
    }
}
