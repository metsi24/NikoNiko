using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;

namespace NikoNiko;

public class OyunEkrani : Ekran
{
    OyuncuBalik balik;
    List<Engel> engeller = new List<Engel>();
    List<SeviyeData> seviyeler;
    int seviyeNo = 0;
    int siradakiEngel = 0;
    float engelSayaci = 1f;
    float arkaPlanKayma;
    float yaziSuresi = 2.5f;
    Vector2 gemiKonumu;
    bool gemiGeldi;

    public OyunEkrani(Game1 oyun) : base(oyun)
    {
        balik = new OyuncuBalik(new Vector2(250, Game1.EkranYukseklik / 2));
        
        balik.Carpti += BalikCarpinca;

        string json = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "seviyeler.json"));
       
        seviyeler = JsonSerializer.Deserialize<List<SeviyeData>>(json);

        oyun.PuanSifirla();
        MediaPlayer.Play(Assetler.Muzik);
    }

    public override void Update(float sure)
    {
        if (oyun.TusaBasildi(Keys.Escape))
        {
            oyun.EkranDegistir(new MenuEkrani(oyun));
            return;
        }

        SeviyeData seviye = seviyeler[seviyeNo];

        if (oyun.Basildi)
            balik.Yuz();

        
        arkaPlanKayma = (arkaPlanKayma + seviye.kaymaHizi * 0.5f * sure) % Game1.EkranGenislik;

        if (yaziSuresi > 0)
            yaziSuresi -= sure;

        if (gemiGeldi)
        {
            gemiKonumu.X -= seviye.kaymaHizi * sure;
            GemiKontrol();
        }

        // obsticale 
        engelSayaci -= sure;
        if (engelSayaci <= 0 && siradakiEngel < seviye.engelTurleri.Count)
        {
            EngelEkle(seviye);
            siradakiEngel++;
            engelSayaci = seviye.engelAraligi;
        }

        foreach (Engel engel in engeller)
        {
            engel.Update(sure);

            if (engel.CarpismaKutusu().Intersects(balik.CarpismaKutusu))
                engel.BaligaDegdi(balik);

            if (!engel.Gecildi && engel.CarpismaKutusu().Right < balik.CarpismaKutusu.Left)
            {
                engel.Gecildi = true;
                oyun.PuanArttir();

                if (oyun.Puan >= (seviyeNo + 1) * 100)
                    SeviyeAtla();
            }
        }

        // Clear old obsticale using linq
        engeller = engeller.Where(e => !e.EkrandanCikti()).ToList();

        balik.Update(sure);
    }

    
    void EngelEkle(SeviyeData seviye)
    {
        string tur = seviye.engelTurleri[siradakiEngel];
        float y = seviye.yukseklikler[siradakiEngel];
        float x = Game1.EkranGenislik;
        float hiz = seviye.kaymaHizi;

        if (tur == "olta")
            engeller.Add(new OltaEngeli(x, y, hiz));
        else if (tur == "mercan")
            engeller.Add(new Engel(Assetler.Mercan, x, 720 - Assetler.Mercan.Height, hiz));
        else if (tur == "metal")
            engeller.Add(new Engel(Assetler.MetalHurda, x, 720 - Assetler.MetalHurda.Height, hiz));
        else if (tur == "plastik")
            engeller.Add(new SuzulenCop(Assetler.Plastik, x, y, hiz, false));
        else if (tur == "petrol")
            engeller.Add(new SuzulenCop(Assetler.Petrol, x, y, hiz, true));
        else if (tur == "buyukbalik")
            engeller.Add(new BuyukBalik(x, y, hiz));
        else
            engeller.Add(new SuzulenCop(Assetler.Poset, x, y, hiz, false));
    }

    
    void SeviyeAtla()
    {
        yaziSuresi = 2.5f;

        if (seviyeNo == seviyeler.Count - 1)
        {
            gemiGeldi = true;
            gemiKonumu = new Vector2(Game1.EkranGenislik, Game1.EkranYukseklik - Assetler.BatikGemi.Height);
            return;
        }

        seviyeNo++;
        siradakiEngel = 0;

        if (seviyeNo == 2)
            MediaPlayer.Play(Assetler.SonMuzik);
    }

    // Game ending isnt just finishing the level also you need to go inside titanic
    void GemiKontrol()
    {
        Texture2D gemi = Assetler.BatikGemi;
        Rectangle kapi = new Rectangle((int)gemiKonumu.X + gemi.Width * 2 / 5, (int)gemiKonumu.Y + gemi.Height / 2, gemi.Width / 20, gemi.Height / 3);

        if (kapi.Intersects(balik.CarpismaKutusu))
        {
            balik.Carpti -= BalikCarpinca;
            MediaPlayer.Stop();
            Assetler.KazanmaSesi.Play();
            oyun.EkranDegistir(new SonucEkrani(oyun, true));
        }
        else if (kapi.Right < balik.CarpismaKutusu.Left)
        {
            Assetler.CarpmaSesi.Play();
            balik.Carp();
        }
    }

    void BalikCarpinca()
    {
        balik.Carpti -= BalikCarpinca;
        MediaPlayer.Stop();
        oyun.EkranDegistir(new SonucEkrani(oyun, false));
    }

    public override void Draw(SpriteBatch spriteBatch)
    {
        
        Texture2D arkaPlan = Assetler.ArkaPlanlar[seviyeNo];
        spriteBatch.Draw(arkaPlan, new Rectangle((int)-arkaPlanKayma, 0, Game1.EkranGenislik, Game1.EkranYukseklik), Color.White);
        spriteBatch.Draw(arkaPlan, new Rectangle((int)-arkaPlanKayma + Game1.EkranGenislik, 0, Game1.EkranGenislik, Game1.EkranYukseklik), Color.White);

        if (gemiGeldi)
            spriteBatch.Draw(Assetler.BatikGemi, gemiKonumu, Color.White);

        foreach (Engel engel in engeller)
            engel.Draw(spriteBatch);

        balik.Draw(spriteBatch);

        string seviyeYazisi = "Level " + (seviyeNo + 1) + ": " + seviyeler[seviyeNo].seviyeAdi;
        spriteBatch.DrawString(Assetler.Font, "Score: " + oyun.Puan, new Vector2(Game1.EkranGenislik - 200, 15), Color.White, 0f, Vector2.Zero, 0.8f, SpriteEffects.None, 0f);
        OrtayaYaz(spriteBatch, seviyeYazisi, 15, 0.7f, Color.White);

        if (yaziSuresi > 0)
        {
            if (gemiGeldi)
                OrtayaYaz(spriteBatch, "Your home is in sight! Swim through the door!", 280, 1.1f, Color.Yellow);
            else
                OrtayaYaz(spriteBatch, seviyeYazisi, 280, 1.4f, Color.Yellow);
        }
    }
}
