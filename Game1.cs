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
    private SpriteBatch           _spriteBatch;

    private Map             _map;
    private Player          _player;
    private MapRenderer     _mapRenderer;
    private SceneRenderer   _sceneRenderer;
    private TextureRegistry _textures;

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
        _map    = new Map();
        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch   = new SpriteBatch(GraphicsDevice);
        _sceneRenderer = new SceneRenderer();

        _textures = new TextureRegistry();
        _textures.Load(Content);
        _textures.LoadPlayer(Content);

        Vector2 playerStart = CoordinateSystem.GridToScreen(1, 1, _startX);
        _player      = new Player(playerStart, _textures.Player, _map, _startX);
        _mapRenderer = new MapRenderer(_map, _textures, _startX);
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

        _sceneRenderer.Begin();
        Vector2 playerFeet = new(
            _player.Position.X + Constants.TileWidth / 4f,
            _player.Position.Y + Constants.TileHeight / 4f
        );

        _mapRenderer.CollectDrawCalls(_sceneRenderer, _player.GetIsometricDepth(), playerFeet);
        _player.CollectDrawCalls(_sceneRenderer);
        _player.CollectDrawCalls(_sceneRenderer);
        _sceneRenderer.Flush(_spriteBatch);

        base.Draw(gameTime);
    }
}
