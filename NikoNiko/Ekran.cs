using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace NikoNiko;

public class Ekran
{
    protected Game1 oyun;

    public Ekran(Game1 oyun)
    {
        this.oyun = oyun;
    }

    public virtual void Update(float sure)
    {
    }

    public virtual void Draw(SpriteBatch spriteBatch)
    {
    }

    // Adding shadow behind text 
    protected void OrtayaYaz(SpriteBatch spriteBatch, string yazi, float y, float boyut, Color renk)
    {
        Vector2 olcu = Assetler.Font.MeasureString(yazi) * boyut;
        Vector2 yer = new Vector2((Game1.EkranGenislik - olcu.X) / 2, y);

        spriteBatch.DrawString(Assetler.Font, yazi, yer + new Vector2(3, 3), Color.Black * 0.5f, 0f, Vector2.Zero, boyut, SpriteEffects.None, 0f);
        spriteBatch.DrawString(Assetler.Font, yazi, yer, renk, 0f, Vector2.Zero, boyut, SpriteEffects.None, 0f);
    }
}
