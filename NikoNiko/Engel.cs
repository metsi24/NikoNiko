using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace NikoNiko;

public class Engel
{
    protected Texture2D doku;
    protected Vector2 konum;
    protected float hiz;
    public bool Gecildi;

    public Engel(Texture2D doku, float x, float y, float hiz)
    {
        this.doku = doku;
        this.hiz = hiz;
        konum = new Vector2(x, y);
    }

    // matematical adjustment for hitboxes 
    public bool EkrandanCikti()
    {
        return konum.X + doku.Width < 0;
    }

    
    public Rectangle CarpismaKutusu()
    {
        return new Rectangle((int)konum.X + doku.Width / 8, (int)konum.Y + doku.Height / 8, doku.Width * 3 / 4, doku.Height * 3 / 4);
    }

    public virtual void Update(float sure)
    {
        konum.X -= hiz * sure;
    }

    public virtual void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(doku, konum, Color.White);
    }

    public virtual void BaligaDegdi(OyuncuBalik balik)
    {
        Assetler.CarpmaSesi.Play();
        balik.Carp();
    }
}
