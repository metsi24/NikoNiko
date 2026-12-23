using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace NikoNiko;

public class OyuncuBalik
{
    private const float YuzmeGucu = -380f;
    private const float BatmaIvmesi = 1100f;

    private Vector2 konum;
    private float dikeyHiz;
    private Animasyon animasyon;
    private float agirlikSuresi;

    
    public event Action Carpti;

    // Adjust some hitboxes for clear gameplay
    public Rectangle CarpismaKutusu
    {
        get
        {
            return new Rectangle(
                (int)konum.X + Assetler.BalikKareleri[0].Width / 6,
                (int)konum.Y + Assetler.BalikKareleri[0].Height / 4,
                Assetler.BalikKareleri[0].Width * 2 / 3,
                Assetler.BalikKareleri[0].Height / 2);
        }
    }

    public OyuncuBalik(Vector2 konum)
    {
        this.konum = konum;
        animasyon = new Animasyon(Assetler.BalikKareleri);
    }

    public void Yuz()
    {
        if (agirlikSuresi > 0)
        {
            dikeyHiz = YuzmeGucu * 0.6f;
        }
        else
        {
            dikeyHiz = YuzmeGucu;
        }
    }

    
    public void Agirlas()
    {
        agirlikSuresi = 3f;
    }

    public void Carp()
    {
        if (Carpti != null)
        {
            Carpti();
        }
    }

    public void Update(float sure)
    {
        float ivme = BatmaIvmesi;

        if (agirlikSuresi > 0)
        {
            agirlikSuresi -= sure;
            ivme = BatmaIvmesi * 1.8f;
        }

        // Frame rate independet stuff
        dikeyHiz += ivme * sure;
        konum.Y += dikeyHiz * sure;
        animasyon.Update(sure);

        if (konum.Y < 0 || konum.Y + Assetler.BalikKareleri[0].Height > Game1.EkranYukseklik)
        {
            Assetler.CarpmaSesi.Play();
            Carp();
        }
    }

    // Petrol oil interaction with fish
    public void Draw(SpriteBatch spriteBatch)
    {
        if (agirlikSuresi > 0)
        {
            animasyon.Draw(spriteBatch, konum, MathHelper.Clamp(dikeyHiz / 900f, -0.5f, 0.6f), true, Color.DimGray);
        }
        else
        {
            animasyon.Draw(spriteBatch, konum, MathHelper.Clamp(dikeyHiz / 900f, -0.5f, 0.6f), true, Color.White);
        }
    }
}
