using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace NikoNiko;

public class SonucEkrani : Ekran
{
    private bool kazandi;
    private bool yeniRekor;

    public SonucEkrani(Game1 oyun, bool kazandi) : base(oyun)
    {
        this.kazandi = kazandi;
        yeniRekor = oyun.RekorKontrol();
    }

    public override void Update(float sure)
    {
        if (oyun.TusaBasildi(Keys.Space))
        {
            oyun.EkranDegistir(new OyunEkrani(oyun));
        }
        else if (oyun.TusaBasildi(Keys.Escape))
        {
            oyun.EkranDegistir(new MenuEkrani(oyun));
        }
    }

    public override void Draw(SpriteBatch spriteBatch)
    {
        if (kazandi)
        {
            spriteBatch.Draw(Assetler.ArkaPlanlar[2], new Rectangle(0, 0, Game1.EkranGenislik, Game1.EkranYukseklik), Color.White);
        }
        else
        {
            spriteBatch.Draw(Assetler.ArkaPlanlar[0], new Rectangle(0, 0, Game1.EkranGenislik, Game1.EkranYukseklik), Color.White);
        }

        spriteBatch.Draw(Assetler.Piksel, new Rectangle(0, 0, Game1.EkranGenislik, Game1.EkranYukseklik), Color.Black * 0.5f);

        if (kazandi)
        {
            OrtayaYaz(spriteBatch, "YOU MADE IT HOME!", 140, 1.8f, Color.Gold);
            OrtayaYaz(spriteBatch, "You got back safely to your home in the sunken Titanic.", 260, 0.8f, Color.White);
        }
        else
        {
            OrtayaYaz(spriteBatch, "GAME OVER", 140, 1.8f, Color.OrangeRed);
            OrtayaYaz(spriteBatch, "Your fish crashed!", 260, 0.8f, Color.White);
        }

        OrtayaYaz(spriteBatch, "Score: " + oyun.Puan, 350, 1f, Color.White);

        if (yeniRekor)
        {
            OrtayaYaz(spriteBatch, "NEW HIGH SCORE!", 420, 1f, Color.Yellow);
        }
        else
        {
            OrtayaYaz(spriteBatch, "High Score: " + oyun.Rekor, 420, 0.8f, Color.LightGray);
        }

        OrtayaYaz(spriteBatch, "SPACE to play again     ESC for menu", 600, 0.7f, Color.LightCyan);
    }
}
