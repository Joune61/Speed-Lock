// Haritadaki rota. 0 = port yok, 1/3 = port bulundu, 2/3 = VISE hazır, 1 = mod kurulu. Davranışı prototipteki B/rota.js ile aynıdır.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;

public class Rota
{
    const double Boy = 630, Kalinlik = 9, Sure = 800; // rota uzunluğu ve çizgi kalınlığı (piksel), geçiş (ms)
    static readonly string[] Duraklar = { "DurakPort", "DurakVise", "DurakMod" };
    static readonly Brush Dolu = Firca("#FF5FA2"), Bos = Firca("#14171B"), Kenar = Firca("#8B3560");
    static Brush Firca(string k) { var b = (Brush)new BrushConverter().ConvertFromString(k); b.Freeze(); return b; }

    readonly FrameworkElement kok;
    readonly Path cizgi;
    readonly PathGeometry yolu;
    readonly RotateTransform yon;
    readonly TranslateTransform yer;
    readonly Stopwatch saat = new Stopwatch();
    double simdi = -1, bas, hedef;

    // Windows'ta animasyonlar kapalıysa geçiş anında olur.
    public static bool Hareketli = SystemParameters.ClientAreaAnimation;

    public Rota(FrameworkElement kok)
    {
        this.kok = kok;
        cizgi = (Path)kok.FindName("Rota");
        yolu = PathGeometry.CreateFromGeometry(cizgi.Data);
        yon = (RotateTransform)kok.FindName("OkYon");
        yer = (TranslateTransform)kok.FindName("OkYer");
    }

    public double Hedef { get { return hedef; } }

    public void Git(double y)
    {
        if (simdi >= 0 && Math.Abs(y - hedef) < 0.0001) return;
        hedef = y;
        CompositionTarget.Rendering -= Adim;
        if (simdi < 0 || !Hareketli || Math.Abs(y - simdi) < .02) { Koy(y); return; }
        bas = simdi;
        saat.Restart();
        CompositionTarget.Rendering += Adim;
    }

    // Pencere kapanınca hareket de durur.
    public void Dur() { CompositionTarget.Rendering -= Adim; }

    void Adim(object s, EventArgs e)
    {
        double k = Math.Min(1, saat.ElapsedMilliseconds / Sure);
        Koy(k >= 1 ? hedef : bas + (hedef - bas) * k * k * (3 - 2 * k));
        if (k >= 1) CompositionTarget.Rendering -= Adim;
    }

    void Koy(double y)
    {
        simdi = y;
        // Ok, durağın üstünü kapatmasın diye bir sonraki yola biraz çıkmış durur; varışta durağın önünde bekler.
        double u = Math.Min(y + .07, .93);
        Point a, b, t;
        yolu.GetPointAtFractionLength(u - 1 / Boy, out a, out t);
        yolu.GetPointAtFractionLength(u + 1 / Boy, out b, out t);
        yer.X = b.X; yer.Y = b.Y;
        yon.Angle = Math.Atan2(b.Y - a.Y, b.X - a.X) * 180 / Math.PI;
        // Kesik çizginin birimi çizgi kalınlığıdır: tek uzun parça, sonra hiç bitmeyen boşluk.
        cizgi.StrokeDashArray = new DoubleCollection { Math.Max(u, y) * Boy / Kalinlik, 1000 };
        for (int i = 0; i < Duraklar.Length; i++)
        {
            bool gecildi = y >= (i + 1) / 3.0 - .001;
            var daire = (Ellipse)kok.FindName(Duraklar[i] + "Daire");
            daire.Fill = gecildi ? Dolu : Bos;
            daire.Stroke = gecildi ? Dolu : Kenar;
            ((Path)kok.FindName(Duraklar[i] + "Onay")).Visibility = gecildi ? Visibility.Visible : Visibility.Hidden;
        }
    }

    // Durak adları, haritanın üstünde okunsun diye koyu kenarlı çizilir.
    public void Adlar(FontFamily yazi, string port)
    {
        var adlar = new Dictionary<string, string> { { "DurakPort", port }, { "DurakVise", "VISE" }, { "DurakMod", "Mod" } };
        foreach (var ad in adlar)
        {
            var m = new FormattedText(ad.Value, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface(yazi, FontStyles.Normal, FontWeights.Bold, FontStretches.Normal), 17, Brushes.White, null, TextFormattingMode.Ideal, 1.0);
            // Port ve VISE adları durağın solunda, Mod üstünde durur (prototipteki taban çizgisi: 6 ve -24).
            var g = m.BuildGeometry(ad.Key == "DurakMod" ? new Point(-4 - m.Width / 2, -24 - m.Baseline) : new Point(-23 - m.Width, 6 - m.Baseline));
            ((Path)kok.FindName(ad.Key + "Golge")).Data = g;
            ((Path)kok.FindName(ad.Key + "Yazi")).Data = g;
        }
    }
}
