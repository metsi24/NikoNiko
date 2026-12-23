using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace NikoNiko;

public class SuzulenCop : Engel
{
    float baslangicY;
    float sayac;
    bool petrol;
    bool kullanildi;

    public SuzulenCop(Texture2D doku, float x, float y, float hiz, bool petrol) : base(doku, x, y, hiz)
    {
        baslangicY = y;
        this.petrol = petrol;
    }

    public override void Update(float sure)
    {
        base.Update(sure);
        sayac += sure;
        // trash movement
        konum.Y = baslangicY + (float)Math.Sin(sayac * 2f) * 25f;
    }

    public override void BaligaDegdi(OyuncuBalik balik)
    {
        if (petrol)
        {
            // prevent the oil effect being applied again and again
            if (!kullanildi)
            {
                kullanildi = true;
                balik.Agirlas();
            }
        }
        else
        {
            base.BaligaDegdi(balik);
        }
    }

    public override void Draw(SpriteBatch spriteBatch)
    {
        if (kullanildi)
            spriteBatch.Draw(doku, konum, Color.White * 0.4f);
        else
            base.Draw(spriteBatch);
    }
}
