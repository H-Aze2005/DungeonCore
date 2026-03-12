using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using DungeonCore.Core;
using DungeonCore.Rendering;

namespace DungeonCore.Entities;

/// <summary>
/// A tall static world landmark (64x192px) anchored to a tile.
/// The sprite's bottom edge aligns flush with the tile's ground diamond.
/// </summary>
public class WorldStone : Entity
{
    private readonly int _tileX;
    private readonly int _tileY;

    // How many pixels the sprite extends above a normal tile height
    private int HeightOverhang => Texture.Height - Constants.TileHeight;

    public WorldStone(int tileX, int tileY, Texture2D texture, float startX)
        : base(CoordinateSystem.GridToScreen(tileX, tileY, startX), texture)
    {
        _tileX = tileX;
        _tileY = tileY;
    }

    // Static — nothing to update
    public override void Update(GameTime gameTime) { }

    public override void CollectDrawCalls(SceneRenderer scene)
    {
        // Shift upward by the overhang so the base sits on the tile ground
        Vector2 drawPos = Position - new Vector2(0, HeightOverhang);

        // Same depth metric as tiles (+0.5 so it draws above the ground tile)
        float depth = _tileX + _tileY + 0.5f;

        scene.Add(new DrawCall(Texture, drawPos, Color.White, depth));
    }
}
