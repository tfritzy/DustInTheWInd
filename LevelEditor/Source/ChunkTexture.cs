using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

public class ChunkTexture
{
    private Chunk _chunk;
    private Texture2D _texture;
    private Color[] _pixelBuffer;

    public ChunkTexture(Chunk chunk, GraphicsDevice graphicsDevice)
    {
        _chunk = chunk;
        _texture = new Texture2D(graphicsDevice, chunk.Width, chunk.Height);
        _pixelBuffer = new Color[_chunk.Length];
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        if (_chunk.Dirty)
        {
            var pixels = _chunk.Pixels.Data;
            var w = pixels.GetLength(0);
            var h = pixels.GetLength(1);
            for (int x = 0; x < w; x++)
            {
                for (int y = 0; y < h; y++)
                {
                    var mat = (int)Msk.GetMat(pixels[x, y]);
                    _pixelBuffer[(h - y - 1) * w + x] = new Color(MatProps.Colors[mat]);
                }
            }

            _texture.SetData(_pixelBuffer);
            _chunk.Dirty = false;
        }

        spriteBatch.Draw(
              _texture,           // texture
              new Vector2(        // position
                _chunk.WorldX * Constants.SCALE,
                (Constants.HEIGHT - _chunk.WorldY - _chunk.Width) * Constants.SCALE),
              null,               // sourceRectangle
              Color.White,        // color
              0.0f,               // rotation
              Vector2.Zero,       // origin
              4.0f,               // scale
              SpriteEffects.None, // effects
              0.0f                // layerDepth
          );
    }
}