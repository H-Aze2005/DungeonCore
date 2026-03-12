using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace DungeonCore.Rendering;

/// <summary>
/// A single deferred draw request. Lower Depth = further from camera = drawn first.
/// </summary>
public readonly record struct DrawCall(
    Texture2D Texture,
    Vector2   Position,
    Color     Colour,
    float     Depth,
    float     Scale = 1f);
