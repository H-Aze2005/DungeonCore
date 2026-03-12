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

        // Convert the prospective screen position back to grid coords for passability check
        float relX = newPosition.X - _startX + Constants.TileWidth / 2f;
        float relY = newPosition.Y - Constants.StartY;
        int gx = (int)Math.Round((relX / (Constants.TileWidth  / 2f) + relY / (Constants.TileHeight / 4f)) / 2f);
        int gy = (int)Math.Round((relY / (Constants.TileHeight / 4f) - relX / (Constants.TileWidth  / 2f)) / 2f);

        if (_map.IsPassable(gx, gy))
            Position = newPosition;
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
