using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using DungeonCore.Core;
using DungeonCore.Entities;
using DungeonCore.Input;
using DungeonCore.Rendering;
using DungeonCore.World;
using Camera = DungeonCore.Core.Camera;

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
    private Camera          _camera;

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
        _map    = new Map(seed: 42);
        _camera = new Camera(
            _graphics.PreferredBackBufferWidth,
            _graphics.PreferredBackBufferHeight);
        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch   = new SpriteBatch(GraphicsDevice);
        _sceneRenderer = new SceneRenderer();

        _textures = new TextureRegistry();
        _textures.Load(Content);
        _textures.LoadPlayer(Content);

        // Prime chunks around origin before spawning
        _map.UpdateChunks(0, 0);

        // Spawn at world origin (0,0)
        Vector2 playerStart = CoordinateSystem.GridToScreen(0, 0, _startX);
        _player      = new Player(playerStart, _textures.Player, _map, _startX);
        _mapRenderer = new MapRenderer(_map, _textures, _startX);
    }

    protected override void Update(GameTime gameTime)
    {
        if (InputHandler.ShouldExit()) Exit();
        _player.Update(gameTime);

        // Stream chunks around the player's current tile
        CoordinateSystem.ScreenToGrid(_player.Position, _startX, out int tileX, out int tileY);
        _map.UpdateChunks(tileX, tileY);

        // Keep the camera centred on the player
        Vector2 playerCentre = _player.Position + new Vector2(
            Constants.TileWidth  / 4f,
            Constants.TileHeight / 4f);
        _camera.Follow(playerCentre);

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);

        _sceneRenderer.Begin();
        Vector2 playerFeet = new(
            _player.Position.X + Constants.TileWidth  / 4f,
            _player.Position.Y + Constants.TileHeight / 4f);

        _mapRenderer.CollectDrawCalls(
            _sceneRenderer,
            _player.GetIsometricDepth(),
            playerFeet,
            _camera,
            _graphics.PreferredBackBufferWidth,
            _graphics.PreferredBackBufferHeight);
        _player.CollectDrawCalls(_sceneRenderer);
        _sceneRenderer.Flush(_spriteBatch, _camera.Transform);

        base.Draw(gameTime);
    }
}
