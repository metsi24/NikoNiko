using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;

namespace NikoNiko;

public class MenuEkrani : Ekran
{
    float sayac;

    public MenuEkrani(Game1 oyun) : base(oyun)
    {
        MediaPlayer.Play(Assetler.Muzik);
    }

    public override void Update(float sure)
    {
        sayac += sure;

        if (oyun.Basildi)
            oyun.EkranDegistir(new OyunEkrani(oyun));
        else if (oyun.TusaBasildi(Keys.Escape))
            oyun.Exit();
    }

    public override void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(Assetler.ArkaPlanlar[0], new Rectangle(0, 0, 1280, 720), Color.White);
        // Adding shadow behind text 2
        spriteBatch.Draw(Assetler.Piksel, new Rectangle(0, 0, 1280, 720), Color.Black * 0.35f);

        OrtayaYaz(spriteBatch, "Niko Niko", 130, 2f, Color.White);
        OrtayaYaz(spriteBatch, "Get back to your home in the sunken Titanic!", 250, 0.8f, Color.LightCyan);

        // On- off system for starting start text
        if ((int)(sayac * 2) % 2 == 0)
        {
            OrtayaYaz(spriteBatch, "Press SPACE or CLICK to start", 390, 1f, Color.Yellow);
        }

        OrtayaYaz(spriteBatch, "High Score: " + oyun.Rekor, 470, 0.8f, Color.White);
        OrtayaYaz(spriteBatch, "Swim: Space / Left Click     Quit: Esc", 640, 0.6f, Color.LightGray);
    }
}
