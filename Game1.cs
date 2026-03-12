using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using DungeonCore.Core;
using DungeonCore.Entities;
using DungeonCore.Input;
using DungeonCore.Rendering;
using DungeonCore.World;

namespace DungeonCore;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;

    private Map _map;
    private Player _player;
    private MapRenderer _mapRenderer;

    private float _startX;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        _startX = _graphics.PreferredBackBufferWidth / 2f;
        _map = new Map();
        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        var grassTexture  = Content.Load<Texture2D>("grass_tile");
        var playerTexture = Content.Load<Texture2D>("player");

        Vector2 playerStart = CoordinateSystem.GridToScreen(1, 1, _startX);
        _player      = new Player(playerStart, playerTexture, _map, _startX);
        _mapRenderer = new MapRenderer(_map, grassTexture, _startX);
    }

    protected override void Update(GameTime gameTime)
    {
        if (InputHandler.ShouldExit()) Exit();
        _player.Update(gameTime);
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);
        _spriteBatch.Begin();
        _mapRenderer.Draw(_spriteBatch);
        _player.Draw(_spriteBatch);
        _spriteBatch.End();
        base.Draw(gameTime);
    }
}
