using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Media;

namespace NikoNiko;

public static class Assetler
{
    public static List<Texture2D> BalikKareleri;
    public static List<Texture2D> BuyukBalikKareleri;
    public static Texture2D Olta;
    public static Texture2D Poset;
    public static Texture2D Mercan;
    public static Texture2D MetalHurda;
    public static Texture2D Plastik;
    public static Texture2D Petrol;
    public static Texture2D BatikGemi;
    public static List<Texture2D> ArkaPlanlar;
    public static Texture2D Piksel;
    public static SpriteFont Font;
    public static Song Muzik;
    public static Song SonMuzik;
    public static SoundEffect CarpmaSesi;
    public static SoundEffect KazanmaSesi;
    public static SoundEffect SharkSesi;

    public static void Yukle(ContentManager content, GraphicsDevice grafik)
    {
        BalikKareleri = new List<Texture2D>();
        BuyukBalikKareleri = new List<Texture2D>();
        ArkaPlanlar = new List<Texture2D>();

        for (int i = 1; i <= 3; i++)
        {
            BalikKareleri.Add(content.Load<Texture2D>("Gorseller/balik" + i));
            BuyukBalikKareleri.Add(content.Load<Texture2D>("Gorseller/buyukbalik" + i));
            ArkaPlanlar.Add(content.Load<Texture2D>("Gorseller/arkaplan" + i));
        }

        Olta = content.Load<Texture2D>("Gorseller/olta");
        Poset = content.Load<Texture2D>("Gorseller/poset");
        Mercan = content.Load<Texture2D>("Gorseller/mercan");
        MetalHurda = content.Load<Texture2D>("Gorseller/metalhurda");
        Plastik = content.Load<Texture2D>("Gorseller/plastik");
        Petrol = content.Load<Texture2D>("Gorseller/petrol");
        BatikGemi = content.Load<Texture2D>("Gorseller/batikgemi");

        Font = content.Load<SpriteFont>("Font/font");

        Muzik = content.Load<Song>("Sesler/muzik");
        SonMuzik = content.Load<Song>("Sesler/sonmuzik");
        CarpmaSesi = content.Load<SoundEffect>("Sesler/carpma");
        KazanmaSesi = content.Load<SoundEffect>("Sesler/kazanma");
        SharkSesi = content.Load<SoundEffect>("Sesler/shark");

        // we make fishing line using spritebatch draw in oltaengeli.cs
        Piksel = new Texture2D(grafik, 1, 1);
        Piksel.SetData(new Color[] { Color.White });
    }
}
