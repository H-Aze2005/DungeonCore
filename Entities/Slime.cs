using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using DungeonCore.Core;
using DungeonCore.Rendering;
using DungeonCore.World;

namespace DungeonCore.Entities;

public class Slime : Entity
{
    private readonly Map   _map;
    private readonly float _startX;

    // Wander state
    private Vector2 _direction;
    private float   _moveTimer;
    private float   _idleTimer;
    private bool    _isIdle;

    private const float MoveSpeed   = 40f;
    private const float MinMoveTime = 0.6f;
    private const float MaxMoveTime = 2.0f;
    private const float MinIdleTime = 0.4f;
    private const float MaxIdleTime = 1.5f;

    private static readonly Random Rng = new();

    public Slime(Vector2 startPosition, Texture2D texture, Map map, float startX)
        : base(startPosition, texture)
    {
        _map    = map;
        _startX = startX;
        PickNewDirection();
    }

    public override void Update(GameTime gameTime)
    {
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

        if (_isIdle)
        {
            _idleTimer -= dt;
            if (_idleTimer <= 0f)
            {
                _isIdle = false;
                PickNewDirection();
            }
            return;
        }

        _moveTimer -= dt;
        if (_moveTimer <= 0f)
        {
            if (Rng.NextDouble() < 0.4)
                StartIdle();
            else
                PickNewDirection();
            return;
        }

        Vector2 newPos = Position + _direction * MoveSpeed * dt;
        if (CanMoveTo(newPos))
            Position = newPos;
        else
            PickNewDirection();
    }

    public override void CollectDrawCalls(SceneRenderer scene)
    {
        Vector2 drawPos = Position + new Vector2(
            Constants.TileWidth  / 4f - Texture.Width  / 2f,
            Constants.TileHeight / 4f - Texture.Height / 2f);

        // +0.5f bias ensures slimes always sort above the ground tile they stand on
        scene.Add(new DrawCall(Texture, drawPos, Color.White, IsometricDepth() + 0.5f, Scale: 0.5f));
    }

    protected override float IsometricDepth()
    {
        float tileHalfW = Constants.TileWidth  / 2f;
        float tileHalfH = Constants.TileHeight / 4f;

        float screenX = Position.X + Constants.TileWidth  / 4f;
        float screenY = Position.Y + Constants.TileHeight / 4f;

        float relX = screenX - _startX;
        float relY = screenY - Constants.StartY;

        float gridX = (relX / tileHalfW + relY / tileHalfH) / 2f;
        float gridY = (relY / tileHalfH - relX / tileHalfW) / 2f;

        return gridX + gridY;
    }

    // ── Helpers ───────────────────────────────────────────────────────────

    private void PickNewDirection()
    {
        float angle = (float)(Rng.NextDouble() * Math.PI * 2);
        _direction = new Vector2(MathF.Cos(angle), MathF.Sin(angle));
        _moveTimer = MinMoveTime + (float)Rng.NextDouble() * (MaxMoveTime - MinMoveTime);
        _isIdle    = false;
    }

    private void StartIdle()
    {
        _isIdle    = true;
        _idleTimer = MinIdleTime + (float)Rng.NextDouble() * (MaxIdleTime - MinIdleTime);
    }

    private bool CanMoveTo(Vector2 screenPos)
    {
        Vector2 hitboxOrigin = screenPos + new Vector2(
            Constants.TileWidth  / 4f - Constants.HitboxSize / 2f,
            Constants.TileHeight / 4f - Constants.HitboxSize / 2f);

        Vector2[] corners =
        [
            hitboxOrigin,
            hitboxOrigin + new Vector2(Constants.HitboxSize, 0),
            hitboxOrigin + new Vector2(0,                    Constants.HitboxSize),
            hitboxOrigin + new Vector2(Constants.HitboxSize, Constants.HitboxSize)
        ];

        foreach (var corner in corners)
        {
            CoordinateSystem.ScreenToGrid(corner, _startX, out int gx, out int gy);
            if (!_map.IsPassable(gx, gy))
                return false;
        }
        return true;
    }
}
