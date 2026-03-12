using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace DungeonCore.Entities;

public abstract class Entity
{
    public Vector2 Position { get; protected set; }
    public Texture2D Texture { get; protected set; }

    protected Entity(Vector2 startPosition, Texture2D texture)
    {
        Position = startPosition;
        Texture  = texture;
    }

    public abstract void Update(GameTime gameTime);

    public virtual void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(Texture, Position, Color.White);
    }
}
