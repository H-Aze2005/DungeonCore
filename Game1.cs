using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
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

    private readonly List<Slime> _slimes = new();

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
        _textures.LoadSlime(Content);

        // Prime chunks around origin before spawning
        _map.UpdateChunks(0, 0);

        // Spawn player a few tiles from the WorldStone at origin
        Vector2 playerStart = CoordinateSystem.GridToScreen(3, 3, _startX);
        _player      = new Player(playerStart, _textures.Player, _map, _startX);
        _mapRenderer = new MapRenderer(_map, _textures, _startX);

        SpawnSlimes(count: 10, nearTileX: 0, nearTileY: 0, radius: 8);
    }

    protected override void Update(GameTime gameTime)
    {
        if (InputHandler.ShouldExit()) Exit();
        _player.Update(gameTime);

        foreach (var slime in _slimes)
            slime.Update(gameTime);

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

        foreach (var slime in _slimes)
            slime.CollectDrawCalls(_sceneRenderer);

        _sceneRenderer.Flush(_spriteBatch, _camera.Transform);

        base.Draw(gameTime);
    }

    private void SpawnSlimes(int count, int nearTileX, int nearTileY, int radius)
    {
        int attempts = 0;
        int spawned  = 0;

        while (spawned < count && attempts < count * 20)
        {
            attempts++;
            int tx = nearTileX + Random.Shared.Next(-radius, radius + 1);
            int ty = nearTileY + Random.Shared.Next(-radius, radius + 1);

            if (!_map.IsPassable(tx, ty)) continue;

            Vector2 pos = CoordinateSystem.GridToScreen(tx, ty, _startX);
            _slimes.Add(new Slime(pos, _textures.Slime, _map, _startX));
            spawned++;
        }
    }
}
