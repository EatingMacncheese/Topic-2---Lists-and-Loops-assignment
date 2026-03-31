using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using static System.Net.Mime.MediaTypeNames;

namespace Topic_2___Lists_and_Loops_assignment
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        Texture2D background;
        Rectangle backgroundRect, window;
        Random generator;
        List<Texture2D> textures;
        List<Texture2D> randomTextures;
        List<Rectangle> textRects;
        int size;
        float seconds, respawnTime;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            Window.Title = "e";
            window = new Rectangle(0, 0, 800, 600);
            _graphics.PreferredBackBufferHeight = window.Height;
            _graphics.PreferredBackBufferWidth = window.Width;
            generator = new Random();
            textures = new List<Texture2D>();
            randomTextures = new List<Texture2D>();
            textRects = new List<Rectangle>();
            for (int i = 0; i < 30; i++)
            {
                textRects.Add
                (
                new Rectangle(generator.Next(window.Width - 25),
                generator.Next(window.Height - 25), 25, 25)
                );
            }

            seconds = 0;
            respawnTime = 3f;

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            background = Content.Load<Texture2D>("Images/Background");
            for (int i = 1; i <= 22; i++)
                textures.Add(Content.Load<Texture2D>("Images/image-" + i));
            // Create List of random Textures that will be drawn (this must be done after we have loaded all 13 textures into our program)
            for (int i = 0; i < textRects.Count; i++)
                randomTextures.Add(textures[generator.Next(textures.Count)]);
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();
            seconds += (float)gameTime.ElapsedGameTime.TotalMilliseconds;
            // TODO: Add your update logic here
            if (seconds > respawnTime)
            {
                size = generator.Next(35, 51);
                randomTextures.Add(textures[generator.Next(textures.Count)]);
                textRects.Add(new Rectangle(generator.Next(_graphics.PreferredBackBufferWidth - 50), generator.Next(_graphics.PreferredBackBufferHeight - 50), size, size));

                // Restarts Timer
                seconds = 0f;
            }
            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here
            _spriteBatch.Begin();


            _spriteBatch.Draw(background, window, Color.White);
            for (int i = 0; i < textRects.Count; i++)
                _spriteBatch.Draw(randomTextures[i], textRects[i], Color.White);
            _spriteBatch.End();
            base.Draw(gameTime);
        }
    }
}
