using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using DungeonCore.Core;
using DungeonCore.Input;
using DungeonCore.World;

namespace DungeonCore.Entities;

public class Player : Entity
{
    private readonly Map   _map;
    private readonly float _startX;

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

    private bool CanMoveTo(Vector2 screenPos)
    {
        // Align the hitbox with the sprite's centred draw position
        Vector2 hitboxOrigin = screenPos + new Vector2(
            Constants.TileWidth  / 4f - Constants.HitboxSize / 2f,
            Constants.TileHeight / 4f - Constants.HitboxSize / 2f
        );

        // Test all 4 corners of the 32x32 hitbox
        Vector2[] corners = [
            hitboxOrigin,
            hitboxOrigin + new Vector2(Constants.HitboxSize, 0),
            hitboxOrigin + new Vector2(0,                    Constants.HitboxSize),
            hitboxOrigin + new Vector2(Constants.HitboxSize, Constants.HitboxSize)
        ];

        foreach (var corner in corners)
        {
            if (!CoordinateSystem.ScreenToGrid(corner, _startX, out int gx, out int gy))
                return false; // corner is outside the map

            if (!_map.IsPassable(gx, gy))
                return false;
        }

        return true;
    }

    public override void Draw(SpriteBatch spriteBatch)
    {
        // Centre the sprite on the tile's diamond midpoint
        Vector2 drawPos = Position + new Vector2(
            Constants.TileWidth  / 4f - Texture.Width  / 2f,
            Constants.TileHeight / 4f - Texture.Height / 2f
        );
        spriteBatch.Draw(Texture, drawPos, Color.White);
    }
}
