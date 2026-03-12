using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using DungeonCore.Rendering;

namespace DungeonCore.Entities;

public abstract class Entity
{
    public Vector2   Position { get; protected set; }
    public Texture2D Texture  { get; protected set; }

    protected Entity(Vector2 startPosition, Texture2D texture)
    {
        Position = startPosition;
        Texture  = texture;
    }

    public abstract void Update(GameTime gameTime);

    /// <summary>
    /// Registers this entity's draw call(s) into the scene.
    /// Override to use a custom depth or emit multiple sprites.
    /// </summary>
    public virtual void CollectDrawCalls(SceneRenderer scene)
    {
        scene.Add(new DrawCall(Texture, Position, Color.White, IsometricDepth()));
    }

    /// <summary>
    /// Isometric sort key. Higher value = closer to camera = drawn later.
    /// Defaults to screen Y so entities naturally sort front-to-back.
    /// </summary>
    protected virtual float IsometricDepth() => Position.Y;
}
