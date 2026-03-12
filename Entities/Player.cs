using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using DungeonCore.Core;
using DungeonCore.Input;
using DungeonCore.Rendering;
using DungeonCore.World;

namespace DungeonCore.Entities;

public class Player : Entity
{
    private readonly Map   _map;
    private readonly float _startX;
    public Vector2 GetFeetPosition()
    {
        return new Vector2(
            Position.X + (Texture.Width * 0.5f),
            Position.Y + Texture.Height
        );
    }

    public float GetIsometricDepth() => IsometricDepth();

    public Player(Vector2 startPosition, Texture2D texture, Map map, float startX)
        : base(startPosition, texture)
    {
        _map    = map;
        _startX = startX;
    }

    public override void Update(GameTime gameTime)
    {
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        Vector2 velocity = InputHandler.GetMovementVelocity();

        if (velocity == Vector2.Zero) return;

        velocity.Normalize();
        Vector2 newPosition = Position + velocity * Constants.PlayerSpeed * dt;

        if (CanMoveTo(newPosition))
            Position = newPosition;
    }

    public override void CollectDrawCalls(SceneRenderer scene)
    {
        // Centre the sprite on the tile's diamond midpoint
        Vector2 drawPos = Position + new Vector2(
            Constants.TileWidth  / 4f - Texture.Width  / 2f,
            Constants.TileHeight / 4f - Texture.Height / 2f
        );
        scene.Add(new DrawCall(Texture, drawPos, Color.White, IsometricDepth()));
    }

    /// <summary>
    /// Converts the player's ground point from screen space to fractional
    /// grid space using the inverse isometric transform, then returns x+y.
    /// This matches the exact depth metric used by tile draw calls.
    /// </summary>
    protected override float IsometricDepth()
    {
        float tileHalfW = Constants.TileWidth / 2f;
        float tileHalfH = Constants.TileHeight / 4f;

        // Ground point (feet) at the tile diamond midpoint
        float screenX = Position.X + Constants.TileWidth / 4f;
        float screenY = Position.Y + Constants.TileHeight / 4f;

        // Inverse isometric projection
        float relX = screenX - _startX;
        float relY = screenY - Constants.StartY;

        float gridX = (relX / tileHalfW + relY / tileHalfH) / 2f;
        float gridY = (relY / tileHalfH - relX / tileHalfW) / 2f;

        return gridX + gridY;
    }

    private bool CanMoveTo(Vector2 screenPos)
    {
        // Align the hitbox with the sprite's centred draw position
        Vector2 hitboxOrigin = screenPos + new Vector2(
            Constants.TileWidth  / 4f - Constants.HitboxSize / 2f,
            Constants.TileHeight / 4f - Constants.HitboxSize / 2f
        );

        // Test all 4 corners of the hitbox
        Vector2[] corners = [
            hitboxOrigin,
            hitboxOrigin + new Vector2(Constants.HitboxSize, 0),
            hitboxOrigin + new Vector2(0,                    Constants.HitboxSize),
            hitboxOrigin + new Vector2(Constants.HitboxSize, Constants.HitboxSize)
        ];

        foreach (var corner in corners)
        {
            if (!CoordinateSystem.ScreenToGrid(corner, _startX, out int gx, out int gy))
                return false;

            if (!_map.IsPassable(gx, gy))
                return false;
        }

        return true;
    }
}
