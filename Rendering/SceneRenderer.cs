using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace DungeonCore.Rendering;

/// <summary>
/// Collects <see cref="DrawCall"/>s from every game object each frame,
/// sorts them back-to-front by isometric depth, then flushes to the GPU.
/// </summary>
public class SceneRenderer
{
    private readonly List<DrawCall> _drawCalls = new(256);

    /// <summary>Call at the start of Draw() to clear the previous frame's calls.</summary>
    public void Begin() => _drawCalls.Clear();

    /// <summary>Register a single draw call from any game system.</summary>
    public void Add(DrawCall drawCall) => _drawCalls.Add(drawCall);

    /// <summary>
    /// Sort by depth (ascending = back-to-front) and flush everything to the SpriteBatch.
    /// The SpriteBatch Begin/End is owned here so callers don't need to manage it.
    /// </summary>
    public void Flush(SpriteBatch spriteBatch, Matrix? transform = null)
    {
        // Stable sort: equal-depth objects keep their insertion order
        _drawCalls.Sort(static (a, b) => a.Depth.CompareTo(b.Depth));

        spriteBatch.Begin(
            blendState: BlendState.AlphaBlend,
            transformMatrix: transform);
        foreach (var call in _drawCalls)
        {
            if (call.Scale == 1f)
            {
                spriteBatch.Draw(call.Texture, call.Position, call.Colour);
            }
            else
            {
                var origin  = new Vector2(call.Texture.Width / 2f, call.Texture.Height / 2f);
                Vector2 centred = call.Position + origin;
                spriteBatch.Draw(call.Texture, centred, null, call.Colour,
                    0f, origin, call.Scale, SpriteEffects.None, 0f);
            }
        }
        spriteBatch.End();
    }
}
