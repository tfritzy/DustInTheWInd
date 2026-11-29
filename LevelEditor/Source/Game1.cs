using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGameLibrary;
using MonoGameLibrary.Input;

namespace LevelEditor;

public class Game1 : Core
{
    private Sandbox _sandbox;
    private ChunkTexture[,] _chunks;

    public Game1() : base("Dust in the Wind - Level Editor", 1920, 1080, false)
    {
    }

    protected override void Initialize()
    {
        base.Initialize();

        int w = 1920 / 4;
        int h = 1080 / 4;
        _sandbox = new(w, h);
        _chunks = new ChunkTexture[_sandbox.Chunks.GetLength(0), _sandbox.Chunks.GetLength(1)];

        for (int x = 0; x < _sandbox.Width / 2; x += 2)
        {
            for (int y = 0; y < _sandbox.Height; y += 2)
            {
                _sandbox.SetPixelMat(x, y, new Random().Next(0, 2) == 0 ? Mat.Water : Mat.Sand);
            }
        }

        for (int x = 0; x < _sandbox.Chunks.GetLength(0); x++)
        {
            for (int y = 0; y < _sandbox.Chunks.GetLength(1); y++)
            {
                _chunks[x, y] = new ChunkTexture(_sandbox.Chunks[x, y], GraphicsDevice);
            }
        }

        base.Initialize();
    }

    protected override void LoadContent()
    {
    }

    protected override void Update(GameTime gameTime)
    {
#if !__IOS__
        // Exit the game if the Back button (GamePad) or Escape key (Keyboard) is pressed.
        // (iOS does not allow programmatically closing an app.)
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();
#endif

        CheckKeyboardInput();

        SandSimulation.Step(_sandbox);

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(new Color(46, 46, 67, 1));


        SpriteBatch.Begin(samplerState: SamplerState.PointClamp);

        for (int x = 0; x < _chunks.GetLength(0); x++)
        {
            for (int y = 0; y < _chunks.GetLength(1); y++)
            {
                _chunks[x, y].Draw(SpriteBatch);
            }
        }

        SpriteBatch.End();

        base.Draw(gameTime);
    }

    private void CheckKeyboardInput()
    {
        MouseInfo mouse = Input.Mouse;

        if (Input.Mouse.IsButtonDown(MouseButton.Left))
        {
            _sandbox.SetPixelMat(mouse.Position.X / 4, (1080 - 1 - mouse.Position.Y) / 4, Mat.Sand);
        }
    }
}