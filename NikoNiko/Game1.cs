using System;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;

namespace NikoNiko;

public class Game1 : Game
{
    public const int EkranGenislik = 1280;
    public const int EkranYukseklik = 720;

    private GraphicsDeviceManager graphics;
    private SpriteBatch spriteBatch;
    private Ekran aktifEkran;
    private KeyboardState oncekiKlavye;
    private MouseState oncekiFare;

    public bool Basildi { get; private set; }
    public int Puan { get; private set; }
    public int Rekor { get; private set; }
    private string rekorDosyasi = Path.Combine(AppContext.BaseDirectory, "rekor.txt");

    public Game1()
    {
        graphics = new GraphicsDeviceManager(this);
        graphics.PreferredBackBufferWidth = EkranGenislik;
        graphics.PreferredBackBufferHeight = EkranYukseklik;
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
        Window.Title = "Niko Niko";
    }

    protected override void LoadContent()
    {
        spriteBatch = new SpriteBatch(GraphicsDevice);
        Assetler.Yukle(Content, GraphicsDevice);

        try
        {
            Rekor = int.Parse(File.ReadAllText(rekorDosyasi));
        }
        catch (Exception)
        {
            Rekor = 0;
        }

        MediaPlayer.IsRepeating = true;
        MediaPlayer.Volume = 0.5f;

        EkranDegistir(new MenuEkrani(this));
    }

    public void PuanSifirla()
    {
        Puan = 0;
    }

    public void PuanArttir()
    {
        Puan += 10;
    }

   
    public bool RekorKontrol()
    {
        if (Puan <= Rekor)
            return false;

        Rekor = Puan;
        try
        {
            File.WriteAllText(rekorDosyasi, Rekor.ToString());
        }
        catch (Exception)
        {
        }
        return true;
    }

    public void EkranDegistir(Ekran yeniEkran)
    {
        aktifEkran = yeniEkran;
    }

    public bool TusaBasildi(Keys tus)
    {
        return Keyboard.GetState().IsKeyDown(tus) && oncekiKlavye.IsKeyUp(tus);
    }

    protected override void Update(GameTime gameTime)
    {
        KeyboardState klavye = Keyboard.GetState();
        MouseState fare = Mouse.GetState();

        Basildi = (klavye.IsKeyDown(Keys.Space) && oncekiKlavye.IsKeyUp(Keys.Space))
            || (IsActive && fare.LeftButton == ButtonState.Pressed && oncekiFare.LeftButton == ButtonState.Released);

        aktifEkran.Update((float)gameTime.ElapsedGameTime.TotalSeconds);

        oncekiKlavye = klavye;
        oncekiFare = fare;

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);

        spriteBatch.Begin();
        aktifEkran.Draw(spriteBatch);
        spriteBatch.End();

        base.Draw(gameTime);
    }
}
