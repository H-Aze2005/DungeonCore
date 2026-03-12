using Microsoft.Xna.Framework;

namespace DungeonCore.Core;

/// <summary>
/// Tracks a world-space target and exposes the screen-space translation
/// needed to keep it centred. Pass <see cref="Transform"/> to
/// SpriteBatch.Begin(transformMatrix: …).
/// </summary>
public class Camera
{
    private Vector2 _position;
    private readonly int _screenWidth;
    private readonly int _screenHeight;

    public Camera(int screenWidth, int screenHeight)
    {
        _screenWidth  = screenWidth;
        _screenHeight = screenHeight;
    }

    /// <summary>Top-left corner of the viewport in world space.</summary>
    public Vector2 Position => _position;

    /// <summary>Centre the camera on <paramref name="target"/> (world-space coordinates).</summary>
    public void Follow(Vector2 target)
    {
        _position = target - new Vector2(_screenWidth / 2f, _screenHeight / 2f);
    }

    /// <summary>Pass to SpriteBatch.Begin() as the transformMatrix argument.</summary>
    public Matrix Transform =>
        Matrix.CreateTranslation(-_position.X, -_position.Y, 0f);
}
