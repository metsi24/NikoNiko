using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace NikoNiko;

public class BuyukBalik : Engel
{
    Animasyon animasyon = new Animasyon(Assetler.BuyukBalikKareleri);

   
    public BuyukBalik(float x, float y, float hiz) : base(Assetler.BuyukBalikKareleri[0], x, y, hiz * 1.6f)
    {
    }

    public override void Update(float sure)
    {
        base.Update(sure);
        animasyon.Update(sure);
    }

    public override void BaligaDegdi(OyuncuBalik balik)
    {
        Assetler.SharkSesi.Play();
        balik.Carp();
    }

    public override void Draw(SpriteBatch spriteBatch)
    {
        animasyon.Draw(spriteBatch, konum, 0f, false, Color.White);
    }
}
