using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGame.Extended.Animations;
using MonoGame.Extended.Graphics;

namespace SpriteSheetAnimator;

public class Animator : Game
{
    // Components
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;

    // SpriteSheet
    private Texture2DAtlas _atlas;
    private SpriteSheet _spriteSheet;

    // Animation
    private AnimationController _runAnimationController;

    public Animator()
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

        // Load the sprite sheet
        Texture2D spriteSheet = Content.Load<Texture2D>("spritesheet");
        _atlas = Texture2DAtlas.Create("Atlas/SpriteSheet", spriteSheet, 40, 80);
        _spriteSheet = new SpriteSheet("SpriteSheet/SpriteSheet", _atlas); // SpriteSheet is a wrapper for Texture2DAtlas

        // Load the sprite sheet animation
        _spriteSheet.DefineAnimation("run", builder =>
        {
            builder.IsLooping(true)
                   .AddFrame(regionIndex: 0, duration: TimeSpan.FromSeconds(1f / 16f))
                   .AddFrame(regionIndex: 1, duration: TimeSpan.FromSeconds(1f / 16f))
                   .AddFrame(regionIndex: 2, duration: TimeSpan.FromSeconds(1f / 16f))
                   .AddFrame(regionIndex: 3, duration: TimeSpan.FromSeconds(1f / 16f))
                   .AddFrame(regionIndex: 4, duration: TimeSpan.FromSeconds(1f / 16f))
                   .AddFrame(regionIndex: 5, duration: TimeSpan.FromSeconds(1f / 16f));
        });

        // Get animation
        SpriteSheetAnimation runAnimation = _spriteSheet.GetAnimation("run");
        _runAnimationController = new AnimationController(runAnimation);
    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        // Update the animation
        _runAnimationController.Update(gameTime);

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);

        // Get the current frame texture
        Texture2DRegion currentFrameTexture = _spriteSheet.TextureAtlas[_runAnimationController.CurrentFrame];

        // Begin the sprite batch
        _spriteBatch.Begin();

        // Draw the current frame
        _spriteBatch.Draw(currentFrameTexture.Texture, Vector2.Zero, currentFrameTexture.Bounds, Color.White);

        // End the sprite batch
        _spriteBatch.End();

        base.Draw(gameTime);
    }
}
