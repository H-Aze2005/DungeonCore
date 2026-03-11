using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace DungeonCore;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private Texture2D _isoTile;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        // TODO: Add your initialization logic here

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        // TODO: use this.Content to load your game content here
        _isoTile = Content.Load<Texture2D>("grass_tile");
    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        // TODO: Add your update logic here

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        // Clear the screen
        GraphicsDevice.Clear(Color.CornflowerBlue);

        _spriteBatch.Begin();

        // 1. Define your grid size and tile dimensions
        int mapWidth = 10;
        int mapHeight = 10;
        
        // Replace these with your actual image dimensions if they are different!
        int tileWidth = 64; 
        int tileHeight = 32;

        // 2. Decide where the top tip of the diamond should start on the screen
        float startX = GraphicsDevice.Viewport.Width / 2f; // Center horizontally
        float startY = 100f; // Push it down 100 pixels from the top of the window

        // 3. Loop through every X and Y coordinate in our 10x10 grid
        for (int y = 0; y < mapHeight; y++)
        {
            for (int x = 0; x < mapWidth; x++)
            {
                // 4. THE MAGIC MATH: Convert grid (x,y) to screen pixels
                float screenX = startX + (x - y) * (tileWidth / 2f);
                float screenY = startY + (x + y) * (tileHeight / 2f);

                // Because Monogame draws from the top-left corner of the image, 
                // we shift it left by half the width to center the tile perfectly on our math point.
                screenX -= tileWidth / 2f;

                Vector2 position = new Vector2(screenX, screenY);

                // 5. Draw the tile at the calculated position
                _spriteBatch.Draw(_isoTile, position, Color.White);
            }
        }

        _spriteBatch.End();

        base.Draw(gameTime);
    }
}
