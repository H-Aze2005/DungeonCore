using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace DungeonCore;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private Texture2D _isoTile;
    private Texture2D _playerTexture;

    // Player state
    private Vector2 _playerPosition;
    private Vector2 _playerTarget;
    private float _playerSpeed = 150f; // pixels per second
    private bool _isMoving = false;

    // Mouse state tracking
    private MouseState _previousMouseState;

    // Grid settings
    private const int MapWidth = 10;
    private const int MapHeight = 10;
    private const int TileWidth = 64;
    private const int TileHeight = 64;
    private float _startX;
    private const float StartY = 100f;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        _startX = _graphics.PreferredBackBufferWidth / 2f;

        // Start the player at grid tile (0, 0)
        _playerPosition = GridToScreen(0, 0);
        _playerTarget = _playerPosition;

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _isoTile = Content.Load<Texture2D>("grass_tile");
        _playerTexture = Content.Load<Texture2D>("player");
    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed ||
            Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        MouseState currentMouse = Mouse.GetState();

        // Detect a left click (pressed this frame, not held)
        if (currentMouse.LeftButton == ButtonState.Pressed &&
            _previousMouseState.LeftButton == ButtonState.Released)
        {
            Vector2 clickPos = new Vector2(currentMouse.X, currentMouse.Y);
            if (ScreenToGrid(clickPos, out int gridX, out int gridY))
            {
                _playerTarget = clickPos - new Vector2(
                    TileWidth / 2f - _playerTexture.Width / 2f,
                    TileHeight / 2f - _playerTexture.Height / 2f
                );
                _isMoving = true;
            }
        }

        _previousMouseState = currentMouse;

        // Move the player toward the target
        if (_isMoving)
        {
            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
            Vector2 direction = _playerTarget - _playerPosition;
            float distance = direction.Length();

            if (distance <= _playerSpeed * dt)
            {
                _playerPosition = _playerTarget;
                _isMoving = false;
            }
            else
            {
                direction.Normalize();
                _playerPosition += direction * _playerSpeed * dt;
            }
        }

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);
        _spriteBatch.Begin();

        // Draw tile map
        for (int y = 0; y < MapHeight; y++)
        {
            for (int x = 0; x < MapWidth; x++)
            {
                _spriteBatch.Draw(_isoTile, GridToScreen(x, y), Color.White);
            }
        }

        // Draw player centered on its tile position
        Vector2 playerDraw = _playerPosition + new Vector2(
            TileWidth / 4f - _playerTexture.Width / 2f,
            TileHeight / 4f - _playerTexture.Height / 2f
        );
        _spriteBatch.Draw(_playerTexture, playerDraw, Color.White);

        _spriteBatch.End();
        base.Draw(gameTime);
    }

    // Converts a grid coordinate to the top-left screen position of that tile
    private Vector2 GridToScreen(int x, int y)
    {
        // Use only the visible top diamond height to stack tiles correctly
        float screenX = _startX + (x - y) * (TileWidth / 2f) - TileWidth / 2f;
        float screenY = StartY + (x + y) * (TileHeight / 4f); // /4f accounts for the 3D block height
        return new Vector2(screenX, screenY);
    }

    // Converts a screen position back to the nearest grid tile
    private bool ScreenToGrid(Vector2 screenPos, out int gridX, out int gridY)
    {
        float relX = screenPos.X - _startX;
        float relY = screenPos.Y - StartY - TileHeight / 4f;

        float tileHalfW = TileWidth / 2f;
        float tileHalfH = TileHeight / 4f; // must match GridToScreen

        float fx = (relX / tileHalfW + relY / tileHalfH) / 2f;
        float fy = (relY / tileHalfH - relX / tileHalfW) / 2f;

        gridX = (int)Math.Round(fx);
        gridY = (int)Math.Round(fy);

        return gridX >= 0 && gridX < MapWidth && gridY >= 0 && gridY < MapHeight;
    }
}
