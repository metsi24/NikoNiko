using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace NikoNiko;

public class Animasyon
{
    private const float KareSuresi = 0.12f;

    private List<Texture2D> kareler;
    private int aktifKare;
    private float sayac;

    public Animasyon(List<Texture2D> kareler)
    {
        this.kareler = kareler;
    }

    
    public void Update(float sure)
    {
        sayac += sure;

        if (sayac >= KareSuresi)
        {
            sayac -= KareSuresi;
            aktifKare = (aktifKare + 1) % kareler.Count;
        }
    }

    public void Draw(SpriteBatch spriteBatch, Vector2 konum, float aci, bool ters, Color renk)
    {
        Texture2D kare = kareler[aktifKare];
        Vector2 merkez = new Vector2(kare.Width / 2f, kare.Height / 2f);

        if (ters)
        {
            spriteBatch.Draw(kare, konum + merkez, null, renk, aci, merkez, 1f, SpriteEffects.FlipHorizontally, 0f);
        }
        else
        {
            spriteBatch.Draw(kare, konum + merkez, null, renk, aci, merkez, 1f, SpriteEffects.None, 0f);
        }
    }
}
