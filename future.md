User: @workspace ok now i have a very basic start for my game, i have a plain and a moveable character, now i want to start getting the project into shape and doing things the correct way, therefore i want your help in explaining to me how i should organize my project directory, what should go where, and how, how to seperate different object into classes, structs and other stuff. I want a deep thorough breakdown of everything so i can fully understand how my game works and is strucuted

Workspace: Collecting workspace information# DungeonCore Project Structure & Architecture Guide

## Current State

Right now, everything lives in Game1.cs — initialization, input, physics, rendering, and coordinate math all mixed together. This is fine for prototyping but will become unmanageable fast.

---

## Recommended Directory Structure

```
DungeonCore/
├── DungeonCore.csproj
├── Program.cs
├── Game1.cs                        # Thin orchestrator only
│
├── Core/
│   ├── Constants.cs                # TileWidth, TileHeight, MapWidth, etc.
│   └── CoordinateSystem.cs         # GridToScreen, ScreenToGrid math
│
├── World/
│   ├── Map.cs                      # Tile grid data & logic
│   ├── Tile.cs                     # Tile struct (type, passable, etc.)
│   └── TileType.cs                 # Enum: Grass, Stone, Water, etc.
│
├── Entities/
│   ├── Entity.cs                   # Abstract base class
│   ├── Player.cs                   # Player-specific logic
│   └── components/                 # (later) ECS-style components
│       ├── TransformComponent.cs
│       └── SpriteComponent.cs
│
├── Input/
│   └── InputHandler.cs             # Keyboard/mouse abstraction
│
├── Rendering/
│   ├── Renderer.cs                 # Orchestrates draw calls
│   ├── MapRenderer.cs              # Draws the tile map
│   └── EntityRenderer.cs          # Draws entities
│
└── Content/
    ├── Content.mgcb
    ├── Textures/
    │   ├── grass_tile.png
    │   └── player.png
    └── (future: Audio/, Fonts/, etc.)
```

---

## Layer-by-Layer Breakdown

### 1. `Core/` — Foundation Layer

This holds things that **everything else depends on** but that depend on nothing else.

#### `Constants.cs`
Pull all your magic numbers out of Game1.cs:

````csharp
namespace DungeonCore.Core;

public static class Constants
{
    // Tile dimensions (must match your tile sprite size)
    public const int TileWidth = 64;
    public const int TileHeight = 64;

    // Map size in tiles
    public const int MapWidth = 10;
    public const int MapHeight = 10;

    // World origin (screen position of the map's top point)
    public const float StartY = 100f;

    // Player
    public const float PlayerSpeed = 150f; // pixels per second
}
````

#### `CoordinateSystem.cs`
The `GridToScreen` and `ScreenToGrid` math currently in Game1.cs is **pure math** — it has no business being in the game class:

````csharp
using Microsoft.Xna.Framework;

namespace DungeonCore.Core;

public static class CoordinateSystem
{
    // startX changes with window size so it's passed in, not a constant
    public static Vector2 GridToScreen(int x, int y, float startX)
    {
        float screenX = startX + (x - y) * (Constants.TileWidth / 2f) - Constants.TileWidth / 2f;
        float screenY = Constants.StartY + (x + y) * (Constants.TileHeight / 4f);
        return new Vector2(screenX, screenY);
    }

    public static bool ScreenToGrid(Vector2 screenPos, float startX, out int gridX, out int gridY)
    {
        float tileHalfW = Constants.TileWidth / 2f;
        float tileHalfH = Constants.TileHeight / 4f;

        float relX = screenPos.X - startX;
        float relY = screenPos.Y - Constants.StartY - tileHalfH;

        float fx = (relX / tileHalfW + relY / tileHalfH) / 2f;
        float fy = (relY / tileHalfH - relX / tileHalfW) / 2f;

        gridX = (int)Math.Round(fx);
        gridY = (int)Math.Round(fy);

        return gridX >= 0 && gridX < Constants.MapWidth &&
               gridY >= 0 && gridY < Constants.MapHeight;
    }
}
````

---

### 2. `World/` — Data Layer

This is the **state of the game world** — no rendering, no input, just data and rules.

#### `TileType.cs` — An Enum
````csharp
namespace DungeonCore.World;

public enum TileType
{
    Grass,
    Stone,
    Water,
    Wall
}
````

#### `Tile.cs` — A Struct
Use a `struct` here, not a `class`. Why? Because:
- Tiles are **value types** — they don't have identity, just data
- You'll have hundreds/thousands of them
- Structs avoid heap allocation and GC pressure

````csharp
namespace DungeonCore.World;

public struct Tile
{
    public TileType Type;
    public bool IsPassable;

    public static Tile Grass => new Tile { Type = TileType.Grass, IsPassable = true };
    public static Tile Wall  => new Tile { Type = TileType.Wall,  IsPassable = false };
    public static Tile Water => new Tile { Type = TileType.Water, IsPassable = false };
}
````

#### `Map.cs` — The Grid
````csharp
using DungeonCore.Core;

namespace DungeonCore.World;

public class Map
{
    private readonly Tile[,] _tiles;

    public int Width  => Constants.MapWidth;
    public int Height => Constants.MapHeight;

    public Map()
    {
        _tiles = new Tile[Width, Height];
        // Fill with grass by default
        for (int y = 0; y < Height; y++)
            for (int x = 0; x < Width; x++)
                _tiles[x, y] = Tile.Grass;
    }

    public Tile GetTile(int x, int y) => _tiles[x, y];
    public void SetTile(int x, int y, Tile tile) => _tiles[x, y] = tile;

    public bool IsPassable(int x, int y)
    {
        if (x < 0 || x >= Width || y < 0 || y >= Height) return false;
        return _tiles[x, y].IsPassable;
    }
}
````

---

### 3. `Entities/` — Behaviour Layer

#### When to use `class` vs `struct`
| Use `struct` | Use `class` |
|---|---|
| Small, value-like data (Position, Tile) | Objects with identity (Player, Enemy) |
| No inheritance needed | Need polymorphism/inheritance |
| Short-lived or very numerous | Long-lived with many methods |

#### `Entity.cs` — Abstract Base Class
````csharp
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
        Texture = texture;
    }

    public abstract void Update(GameTime gameTime);

    public virtual void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(Texture, Position, Color.White);
    }
}
````

#### `Player.cs`
````csharp
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using DungeonCore.Core;
using DungeonCore.Input;
using DungeonCore.World;

namespace DungeonCore.Entities;

public class Player : Entity
{
    private readonly Map _map;
    private readonly float _startX; // needed for coord conversion

    public Player(Vector2 startPosition, Texture2D texture, Map map, float startX)
        : base(startPosition, texture)
    {
        _map = map;
        _startX = startX;
    }

    public override void Update(GameTime gameTime)
    {
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        Vector2 velocity = InputHandler.GetMovementVelocity();

        if (velocity == Vector2.Zero) return;

        velocity.Normalize();
        Vector2 newPosition = Position + velocity * Constants.PlayerSpeed * dt;

        // Bounds check using coordinate system
        float relX = newPosition.X - _startX + Constants.TileWidth / 2f;
        float relY = newPosition.Y - Constants.StartY;
        int gx = (int)Math.Round((relX / (Constants.TileWidth / 2f) + relY / (Constants.TileHeight / 4f)) / 2f);
        int gy = (int)Math.Round((relY / (Constants.TileHeight / 4f) - relX / (Constants.TileWidth / 2f)) / 2f);

        if (_map.IsPassable(gx, gy))
            Position = newPosition;
    }

    public override void Draw(SpriteBatch spriteBatch)
    {
        // Center the sprite on the tile
        Vector2 drawPos = Position + new Vector2(
            Constants.TileWidth / 4f  - Texture.Width  / 2f,
            Constants.TileHeight / 4f - Texture.Height / 2f
        );
        spriteBatch.Draw(Texture, drawPos, Color.White);
    }
}
````

---

### 4. `Input/` — Input Layer

Decoupling input from entities means you can later add rebinding, gamepad support, or even replay systems:

````csharp
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using DungeonCore.Core;

namespace DungeonCore.Input;

public static class InputHandler
{
    // Returns the raw isometric velocity vector based on WASD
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

    public static bool ShouldExit()
    {
        return GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed
            || Keyboard.GetState().IsKeyDown(Keys.Escape);
    }
}
````

---

### 5. `Rendering/` — Rendering Layer

Rendering is **completely separate** from game logic. The renderer reads data, it never writes it.

````csharp
using Microsoft.Xna.Framework.Graphics;
using DungeonCore.Core;
using DungeonCore.World;

namespace DungeonCore.Rendering;

public class MapRenderer
{
    private readonly Map _map;
    private readonly Texture2D _grassTile; // expand to a texture dictionary later
    private readonly float _startX;

    public MapRenderer(Map map, Texture2D grassTile, float startX)
    {
        _map = map;
        _grassTile = grassTile;
        _startX = startX;
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        for (int y = 0; y < _map.Height; y++)
            for (int x = 0; x < _map.Width; x++)
                spriteBatch.Draw(_grassTile, CoordinateSystem.GridToScreen(x, y, _startX), Microsoft.Xna.Framework.Color.White);
    }
}
````

---

### 6. The New Game1.cs — Thin Orchestrator

After all the above, Game1.cs becomes a **coordinator only** — no logic, just wiring:

````csharp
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

        Vector2 playerStart = CoordinateSystem.GridToScreen(0, 0, _startX);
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
````

---

## Key Principles Summary

| Principle | What it means in practice |
|---|---|
| **Single Responsibility** | Each class does one thing. `Player` moves, `MapRenderer` draws, `Map` stores data |
| **Separation of Concerns** | Input, logic, and rendering never live in the same class |
| **Dependency Injection** | Pass `Map`, `startX`, textures into constructors — don't reach for globals |
| **Data vs Behaviour** | `Tile` is a struct (data). `Player` is a class (behaviour + state) |
| **Static for stateless** | `CoordinateSystem`, `InputHandler`, `Constants` have no instance state → `static` |

---

## Migration Order

Do this **incrementally**, not all at once:

1. `Constants.cs` — easiest win, just move values
2. `CoordinateSystem.cs` — move the two math methods
3. `InputHandler.cs` — extract input logic
4. `World/` — `TileType`, `Tile`, `Map`
5. `Rendering/MapRenderer.cs`
6. `Entities/Entity.cs` + `Player.cs`
7. Slim down Game1.cs last