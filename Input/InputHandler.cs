using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using DungeonCore.Core;

namespace DungeonCore.Input;

public static class InputHandler
{
    /// <summary>
    /// Returns the raw isometric velocity vector for WASD input.
    /// The vector is NOT normalised — call Normalize() before applying speed.
    /// </summary>
    public static Vector2 GetMovementVelocity()
    {
        KeyboardState kb = Keyboard.GetState();
        Vector2 velocity = Vector2.Zero;

        float hw = Constants.TileWidth  / 2f;
        float hh = Constants.TileHeight / 4f;

        if (kb.IsKeyDown(Keys.W)) velocity += new Vector2( hw, -hh); // up-right
        if (kb.IsKeyDown(Keys.S)) velocity += new Vector2(-hw,  hh); // down-left
        if (kb.IsKeyDown(Keys.A)) velocity += new Vector2(-hw, -hh); // up-left
        if (kb.IsKeyDown(Keys.D)) velocity += new Vector2( hw,  hh); // down-right

        return velocity;
    }

    /// <summary>Returns true when the player has requested to quit the game.</summary>
    public static bool ShouldExit()
    {
        return GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed
            || Keyboard.GetState().IsKeyDown(Keys.Escape);
    }
}
