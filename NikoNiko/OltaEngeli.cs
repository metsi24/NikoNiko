using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace NikoNiko;

public class OltaEngeli : Engel
{
    public OltaEngeli(float x, float y, float hiz) : base(Assetler.Olta, x, y, hiz)
    {
    }

    public override void Draw(SpriteBatch spriteBatch)
    {
        // we dont want to use stabil assets for fishing lines we use spritebatch for drawing thin lines
        spriteBatch.Draw(Assetler.Piksel, new Rectangle((int)konum.X + doku.Width / 2 - 1, 0, 2, (int)konum.Y + 2), Color.LightGray);
        base.Draw(spriteBatch);
    }
}
