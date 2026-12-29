// Kurulum programını sahte port klasörleriyle dener. Gerçek port klasörlerine dokunmaz.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

static class Deneme
{
    // VISE v1.2.0'ın gerçek özet listesi ve imzası
    static readonly byte[] Ozetler = Convert.FromBase64String("MzAxMmIxMjQ2N2VkZDIxNGUyZjM2NDY2NmM1OGU5NWI4NjU0NjVhOTU2OGJlOGMyOTUwMGU1MjRmNTQwYTMxOCAgVklTRS1EZXZlbG9wZXItU0RLLTEuMi4wLXdpbmRvd3MteDY0LnppcAo0MGVhYWU2ZGFjYjUzNjQ0ZDM4OTk0NDA5NGU4NmEzOTNmNzg1ODU0NzMyYmY2OWNlMWQwMWIxMjU4OWIzNGExICBWSVNFLUtlbHZhcm9xLTEuMi4wLXdpbmRvd3MteDY0LnppcAowYzI1N2ZiZGIwYjFmOTU2ZWJkZmJhMzFmNDAyNzIxNmMwNjk4NGI2YzI2ZmIwMzhkYWIyZjlmMzMyMDE0ZWFkICBWSVNFLUxpbnV4LVJ1bm5lci1CdW5kbGUtMS4yLjAtbGludXgteDY0LnRhci5negplYjIwMTY4NTJiMjU1NDhmODUwYjNhZWZlNjk0ZmQ5OTQ1ZjNhNTIwOWJiZWRlNmNiMmZkM2EwMDA1MGQ5MmI0ICBWSVNFLU1hbmFnZXItMS4yLjAtd2luZG93cy14NjQuemlwCjUyODM4ZDJhMTliMWQxMDNmNjRjMjY2NDE4OWI2ODJjMDhmZmE4MmIzOGMyM2Q0YjRkOGFhMGY5ZTZkOTdlZTYgIFZJU0UtUnVubmVyLUJ1bmRsZS0xLjIuMC13aW5kb3dzLXg2NC56aXAK");
    const string Minisig = "untrusted comment: signature from minisign secret key\nRUQoFIylBEuwftGVgfjqp3DJi2R/nkZYQpGN27qU+x44gIQw0GTWZk94wLvfjPWisUXWx+FIbEr/Gwni1RcHBWUD3lHrGCZbDQo=\ntrusted comment: VISE release v1.2.0\ntRzCBY6JQRiVjlJeG8EAyDJrYOUKUho4kjpADLmJLVRUsMY1C++IdEdJm1+zxTD/opDiQxxDOfQMq8v3CD1CAg==\n";
    static int hata, sayi;
    static bool Reddeder(Action a) { try { a(); return false; } catch (ViseHatasi) { return true; } }
    static void Bak(string ad, bool dogru) { sayi++; if (!dogru) { hata++; Console.WriteLine("HATA: " + ad); } }
    static string Yaz(string kok, string yol) { var y = Path.Combine(kok, yol); Directory.CreateDirectory(Path.GetDirectoryName(y)); File.WriteAllText(y, "x"); return Path.GetDirectoryName(y); }
    static void ViseKoy(string k, string surum) { Yaz(k, "vise_core.dll"); Yaz(k, @"plugins\vise-luau.asi"); Yaz(k, @"xinput1_4.dll"); File.WriteAllText(Path.Combine(k, "vise-bundle.json"), "{\"version\": \"" + surum + "\"}"); }
    static ViseSurum Son = new ViseSurum { Etiket = "v1.2.0", No = new Version(1, 2, 0, 0) };

    static void Bekle(Task t) { var f = new DispatcherFrame(); t.ContinueWith(_ => f.Continue = false, TaskScheduler.FromCurrentSynchronizationContext()); Dispatcher.PushFrame(f); if (t.IsFaulted) throw t.Exception; }
    static void Isle() { Dispatcher.CurrentDispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle); }
    static GlyphTypeface yz;
    static double Yukseklik(TextBlock t) { return new FormattedText(t.Text, System.Globalization.CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface(t.FontFamily, t.FontStyle, t.FontWeight, t.FontStretch), t.FontSize, Brushes.White, null, TextFormattingMode.Display, 1.0) { MaxTextWidth = t.ActualWidth }.Height; }
    static bool Bekle(int sn, Func<bool> ne) { var bitis = DateTime.Now.AddSeconds(sn); while (!ne()) { if (DateTime.Now > bitis) return false; Isle(); Thread.Sleep(10); } return true; }

    // Okun yolculuğunda saniyede kaç kare çiziliyor?
    // Pencereyi gerçek programdaki gibi kendi haline bırakır.
    static void Birak(int ms) { var f = new DispatcherFrame(); var t = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(ms) }; t.Tick += (s, e) => { t.Stop(); f.Continue = false; }; t.Start(); Dispatcher.PushFrame(f); }
    static void Akici(string kok)
    {
        var k = Yaz(kok, @"TEQUILA\tequila.exe"); ViseKoy(k, "1.2.0"); SynchronizationContext.SetSynchronizationContext(new DispatcherSynchronizationContext()); Rota.Hareketli = true;
        var p = new Pencere(() => new List<Bulunan> { Portlar.Coz(k) }, _ => Task.FromResult(Son)); Application.Current.ShutdownMode = ShutdownMode.OnExplicitShutdown; p.W.ShowActivated = false; p.W.WindowStartupLocation = WindowStartupLocation.Manual; p.W.Left = SystemParameters.VirtualScreenWidth - 40; p.W.Top = 0; p.W.Show();
        Bekle(3, () => Oge<Button>(p, "Kur").IsEnabled && p.RotaYolu > 0.6); Birak(1500);
        var saat = System.Diagnostics.Stopwatch.StartNew(); var anlar = new List<long>(); double onceki = -1; EventHandler say = (s, e) => { double y = Oge<TranslateTransform>(p, "OkYer").Y + Oge<TranslateTransform>(p, "OkYer").X; if (y != onceki) { onceki = y; anlar.Add(saat.ElapsedMilliseconds); } }; CompositionTarget.Rendering += say;
        Bas(p, "Kur"); Birak(1500); CompositionTarget.Rendering -= say;
        var ara = anlar.Skip(1).Zip(anlar, (x, y) => x - y).ToList(); Console.WriteLine("kare: " + anlar.Count + ", en uzun ara " + (ara.Count > 0 ? ara.Max() : -1) + " ms, katman " + (RenderCapability.Tier >> 16)); Bak("ok akici (" + anlar.Count + " kare)", anlar.Count >= 20); p.W.Close();
        try { Directory.Delete(kok, true); } catch (IOException) { }
    }

    // Animasyonlar açıkken baştan sona: gerçek VISE sahte bir port klasörüne iner ve kurulur, sonra mod kurulur ve kaldırılır.
    static void Canli(string kok, string resim)
    {
        var k = Yaz(kok, @"TEQUILA\tequila.exe"); File.Copy(typeof(Deneme).Assembly.Location, Path.Combine(k, "tequila.exe"), true);
        SynchronizationContext.SetSynchronizationContext(new DispatcherSynchronizationContext()); Dil.WindowsDili("tr"); Rota.Hareketli = true;
        var p = new Pencere(() => new List<Bulunan> { Portlar.Coz(k) }, Vise.SonSurum); Application.Current.ShutdownMode = ShutdownMode.OnExplicitShutdown; p.W.ShowActivated = false; p.W.Left = -4000; p.W.WindowStartupLocation = WindowStartupLocation.Manual; p.W.Show();
        Func<bool> soru = () => Oge<Border>(p, "Soru").Visibility == Visibility.Visible; Func<string> durum = () => Oge<TextBlock>(p, "Durum").Text;
        Bak("canli: VISE soruldu", Bekle(30, soru)); Bas(p, "Evet");
        Bak("canli: indiriliyor", Bekle(20, () => p.RotaYolu > 0.45 && p.RotaYolu < 0.6)); Resim(p, Path.Combine(resim, "indiriliyor.png")); Bak("canli: inerken dugmeler kapali", !Oge<Button>(p, "Kur").IsEnabled);
        Bak("canli: VISE kuruldu: " + durum(), Bekle(60, () => Oge<Button>(p, "Kur").IsEnabled) && Kurucu.ViseVarMi(k) && !soru()); Console.WriteLine("canli: " + durum());
        Bas(p, "Kur"); Bak("canli: sonuc hemen cikmaz", !soru() && Kurucu.KuruluMu(k)); var saat = System.Diagnostics.Stopwatch.StartNew(); double ilk = Oge<TranslateTransform>(p, "OkYer").Y; int kare = 0; double onceki = ilk;
        Bak("canli: sonuc cikti", Bekle(5, () => { double y = Oge<TranslateTransform>(p, "OkYer").Y; if (y != onceki) { kare++; onceki = y; } return soru(); })); Console.WriteLine("canli: ok " + kare + " adimda gitti, sonuc " + saat.ElapsedMilliseconds + " ms"); Bak("canli: ok akici ve varista", Math.Abs(onceki - 164.1) < 1.5);
        Bas(p, "Evet"); Resim(p, Path.Combine(resim, "canli-kurulu.png")); Bas(p, "Kaldir"); Bas(p, "Evet"); Bak("canli: kaldirildi, VISE duruyor", !Kurucu.KuruluMu(k) && Kurucu.ViseVarMi(k)); p.W.Close();
    }
    static bool Yakin(Pencere p, double yol) { return Math.Abs(p.RotaYolu - yol) < 0.001; }
    static double Alt(FrameworkElement o, Visual kok) { return o.TransformToAncestor(kok).Transform(new Point(0, o.ActualHeight)).Y; }
    static double Ust(FrameworkElement o, Visual kok) { return o.TransformToAncestor(kok).Transform(new Point(0, 0)).Y; }
    // Düğme yazısı düğmeye, bilgiler alttaki alana, soru panele sığıyor mu?
    static bool Sigiyor(Pencere p, bool soru)
    {
        var kok = (FrameworkElement)p.W.Content;
        foreach (var ad in soru ? new[] { "Evet", "Hayir" } : new[] { "Kur", "KlasorSec", "ViseDugme", "Kaldir" })
        {
            var b = Oge<Button>(p, ad); if (!b.IsVisible) continue;
            var y = new FormattedText((string)b.Content, System.Globalization.CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface(b.FontFamily, b.FontStyle, b.FontWeight, b.FontStretch), b.FontSize, Brushes.White, null, TextFormattingMode.Display, 1.0);
            if (y.Width > b.ActualWidth - 27) { Console.WriteLine("  dar dugme: " + b.Content + " " + y.Width + " > " + (b.ActualWidth - 28)); return false; }
        }
        if (soru) { var m = Oge<TextBlock>(p, "SoruMetin"); return m.ActualHeight <= 240 && Ust(Oge<TextBlock>(p, "SoruBaslik"), kok) >= 24 && Alt(Oge<Button>(p, "Evet"), kok) <= 516; }
        double alt = Alt(Oge<StackPanel>(p, "Duraklar"), kok), sinir = Ust(Oge<TextBlock>(p, "Durum").Text == "" ? Oge<Button>(p, "Kur") : (FrameworkElement)Oge<TextBlock>(p, "Durum"), kok);
        if (alt > sinir) Console.WriteLine("  tasma: " + alt + " > " + sinir); return alt <= sinir;
    }

    static void DilTestleri()
    {
        foreach (var m in Dil.Metin)
        {
            Bak("dil sayisi " + m.Key, m.Value.Length == Dil.Kodlar.Length && Dil.Adlar.Length == Dil.Kodlar.Length && m.Value.All(x => !string.IsNullOrWhiteSpace(x)));
            foreach (var yer in new[] { "{0}", "{1}" }) Bak("yer tutucu " + m.Key + " " + yer, m.Value.Select(x => x.Contains(yer)).Distinct().Count() == 1);
            foreach (var x in m.Value) string.Format(x, "a", "b");
        }
        foreach (var k in Dil.Kodlar) { Dil.WindowsDili(k); Bak("windows dili " + k, Dil.Kodlar[Dil.Secili] == k); }
        Dil.WindowsDili("ja"); Bak("desteklenmeyen dil", Dil.Secili == 1); Dil.Secili = 0;
    }

    static T Oge<T>(Pencere p, string ad) where T : class { return (T)p.W.FindName(ad); }
    static void Bas(Pencere p, string ad) { Oge<Button>(p, ad).RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent)); Isle(); }
    static void Resim(Pencere p, string dosya)
    {
        Isle();
        var g = (FrameworkElement)p.W.Content;
        var r = new RenderTargetBitmap((int)(g.ActualWidth * 1.5), (int)(g.ActualHeight * 1.5), 144, 144, PixelFormats.Pbgra32);
        r.Render(g);
        var e = new PngBitmapEncoder(); e.Frames.Add(BitmapFrame.Create(r));
        using (var f = File.Create(dosya)) e.Save(f);
    }

    static void ImzaTestleri()
    {
        Func<byte[], string> onalti = b => BitConverter.ToString(b).Replace("-", "").ToLowerInvariant();
        Bak("BLAKE2b abc", onalti(Blake2b.Ozet(Encoding.ASCII.GetBytes("abc"))) == "ba80a53f981c4d0d6a2797b69f12f6e94c212f14685ac4b74b12bb6fdbffa2d17d87c5392aab792dc252d5de4533cc9518d38aa8dbf1925ab92386edd4009923");
        Bak("BLAKE2b boş", onalti(Blake2b.Ozet(new byte[0])) == "786a02f742015903c6c6fd852552d272912f4740e15847618a86e217f71f5419d25e1031afee585313896444934eb04b903a685b1448b755d56f701afe9be2ce");
        Bak("BLAKE2b tam blok", onalti(Blake2b.Ozet(new byte[256])) == "ec9c6b301a6c98946d742a74710e658f0243e0e6d3525f4afa94dfc2395456fa54ebe5ef0f413b5a9abfe6501dabb4b9a0fbca164d6cd80b1e79dbbed8d4202e");
        Bak("BLAKE2b 300 bayt", onalti(Blake2b.Ozet(Enumerable.Range(0, 300).Select(x => (byte)x).ToArray())) == "d9cf5983dc6b34c0fa1f0226926855ad3eccd2bcdcd8f8053b9a80664d33b5afcc32fd21c70ea14f4ef50ca97c3203c4d1803159f0e01bb6cb1d1c83db52b63c");
        Bak("gerçek VISE imzası geçerli", Imza.Dogrula(Ozetler, Minisig, Imza.ViseAnahtari) == "VISE release v1.2.0");
        var s = Vise.Sec("v1.2.0", Ozetler, Minisig);
        Bak("Windows paketi seçildi", s.Ozet == "52838d2a19b1d103f64c2664189b682c08ffa82b38c23d4b4d8aa0f9e6d97ee6" && s.Adres.EndsWith("/v1.2.0/VISE-Runner-Bundle-1.2.0-windows-x64.zip"));
        // Saldırı: tek bit değişse, başka sürüme yapıştırılsa, başka anahtarla imzalansa geçmemeli
        for (int i = 0; i < Ozetler.Length; i += 97) { var b = (byte[])Ozetler.Clone(); b[i] ^= 1; Bak("değişmiş özet listesi " + i, Imza.Dogrula(b, Minisig, Imza.ViseAnahtari) == null); }
        Bak("eski imza yeni sürüme yapıştırılamaz", Reddeder(() => Vise.Sec("v9.9.9", Ozetler, Minisig)));
        Bak("açıklama değiştirilemez", Imza.Dogrula(Ozetler, Minisig.Replace("release v1.2.0", "release v9.9.9"), Imza.ViseAnahtari) == null);
        var satir = Minisig.Split('\n');
        foreach (var n in new[] { 1, 3 }) { var k = Convert.FromBase64String(satir[n]); k[k.Length - 1] ^= 1; var t = (string[])satir.Clone(); t[n] = Convert.ToBase64String(k); Bak("bozuk imza satırı " + n, Imza.Dogrula(Ozetler, string.Join("\n", t), Imza.ViseAnahtari) == null); }
        var a = Convert.FromBase64String(Imza.ViseAnahtari); a[20] ^= 1; Bak("başka anahtar", Imza.Dogrula(Ozetler, Minisig, Convert.ToBase64String(a)) == null);
        foreach (var c in new[] { "", "\n\n\n\n", "a\nb\nc\nd", "x\nAAAA\ntrusted comment: y\nAAAA", "x\n!!\ntrusted comment: y\n!!" }) Bak("çöp imza", Imza.Dogrula(Ozetler, c, Imza.ViseAnahtari) == null);
    }

    // Klasör adı komut gibi yazılmış olsa da yalnızca klasör adıdır
    static void KomutTestleri(string kok)
    {
        var kurucu = Path.Combine(kok, "sahte.cmd"); Directory.CreateDirectory(kok); File.WriteAllText(kurucu, "@echo off\r\nsetlocal DisableDelayedExpansion\r\n>\"%~2\\gelen.txt\" echo tamam\r\nexit /b 0\r\n");
        foreach (var ad in new[] { "a & md PWNED & rem", "%TEMP%", "100% ^ (oyun)!", "Türkçe ğüşı", "a' ; calc" }) { var d = Yaz(kok, @"k\" + ad + @"\vodka.exe"); Vise.KurucuyuCalistir(kurucu, d); Bak("klasör adı komut sayılmaz: " + ad, File.Exists(Path.Combine(d, "gelen.txt"))); }
        Bak("komut kaçmadı", !Directory.GetDirectories(kok, "PWNED*", SearchOption.AllDirectories).Any());
    }

    [STAThread]
    static int Main(string[] arg)
    {
        var kok = Path.Combine(Path.GetFullPath(arg[0]), "t" + Guid.NewGuid().ToString("N").Substring(0, 6));
        var resim = arg[0];
        // Tanıtım görüntüsü: <çıktı klasörü> resim <içinde port olan klasör>
        if (arg.Length > 2 && arg[1] == "resim")
        {
            foreach (var kod in new[] { "tr", "en" })
            {
                Dil.WindowsDili(kod); SynchronizationContext.SetSynchronizationContext(new DispatcherSynchronizationContext());
                var r = new Pencere(() => new List<Bulunan> { Portlar.Coz(arg[2]) }, _ => Task.FromResult(Son)); r.W.ShowActivated = false; r.W.Left = -4000; r.W.WindowStartupLocation = WindowStartupLocation.Manual; r.W.Show();
                var bitis = DateTime.Now.AddSeconds(2); while (DateTime.Now < bitis) { Isle(); Thread.Sleep(20); }
                Resim(r, Path.Combine(resim, "kurulum-" + kod + ".png")); r.W.Close();
            }
            return 0;
        }
        Program.DllKoru();
        if (arg.Length > 1 && arg[1] == "akici") { Akici(kok); return hata; }
        if (arg.Length > 1 && arg[1] == "canli") { Canli(kok, resim); try { Directory.Delete(kok, true); } catch (IOException) { } Console.WriteLine(sayi + " kontrol, " + hata + " hata"); return hata; }
        ImzaTestleri(); KomutTestleri(Path.Combine(kok, "komut"));
        // 1. Her port doğru tanınıyor mu? Başlatıcı ve kurucular port sayılmamalı.
        var beklenen = new Dictionary<string, string> {
            { @"VODKA\vodka.exe", "VODKA" }, { @"VC\vodka-continued.exe", "Vodka Continued" }, { @"vodka-rdna\vodka.exe", "VODKA-RDNA" }, { @"Teq\tequila.exe", "Tequila" },
            { @"LarpMoreBetter-0.9.1\larp.exe", "Larp More Better" }, { @"x1\lmb.exe", "Larp More Better" }, { @"CNF-Larp\bin\larp.exe", "LarpCity / CNF-Larp" }, { @"CNF-Larp-AMD\bin\larp.exe", "Larp-AMD" },
            { @"g\GIMZZY\larp.exe", "GIMZZY" }, { @"x2\larpsandwich.exe", "LarpSandwich" }, { @"VIctoryBogdy\launcher\versions\2.5\victory-amd.exe", "VIctory-Bogdy" }, { @"x3\target\release\victory.exe", "VIctory" },
            { @"x4\revictory.exe", "ReVIctory" }, { @"x5\darner.exe", "Darner" }, { @"x6\Foxhound.exe", "FoxHound" }, { @"x7\bin\minixs.exe", "MiniXS" }, { @"kel\vise_kelvaroq_hook.dll", "Kelvaroq / Coroq" }, { @"x8\vivid.exe", null },
            { @"y1\leila.exe", "Leila" }, { @"y2\bin\clancy.exe", "Clancy" }, { @"su\versions\v3.0.0\suspect-classic.exe", "Suspect Classic" }, { @"y3\JustCity.exe", "JustCity" }, { @"y4\bin\DarlingLucia.exe", "DarlingLucia" }, { @"y5\revive-runtime.exe", "Project ReVIve" },
            { @"y6\bin\yotikz.exe", "yotikz" }, { @"y7\VCRR\bin\vcrr.exe", "VCRR" }, { @"y8\bin\kestrel-next.exe", "Kestrel-Next" }, { @"y9\palmline.exe", "Palmline" }, { @"z1\bin\jaxe.exe", "jaxe" },
            { @"z2\bin\hustler.exe", "Hustler / CoinTosser" }, { @"LarpSandwich\bin\hustler.exe", "LarpSandwich" }, { @"Anachronic-1.0.3\vodka.exe", "Anachronic" }, { @"GimzzyLarpV5\bin\larp.exe", "GIMZZY" } };
        foreach (var b in beklenen) { var d = Yaz(kok, b.Key); var p = Portlar.Tani(d); Bak("tanima " + b.Key + " -> " + (p == null ? "yok" : p.Ad), p != null && p.Ad == b.Value); }
        foreach (var y in new[] { @"n1\vodka-launcher.exe", @"n2\Install-VISE.exe", @"n3\AmericasLauncher.exe", @"n4\game_scarlett_master.exe", @"n5\GTA6.exe", @"n6\vodka-continued-Setup.exe", @"n7\kelvaroq-engine.exe", @"n8\notepad.exe", @"n9\Clancy Launcher.exe", @"n10\clancy-crash-dump.exe", @"n11\DarlingLucia Launcher.exe", @"n12\vcrr-launcher.exe", @"n13\revive.exe", @"n14\coroq-engine.exe", @"n15\Suspect-Launcher.exe" })
            Bak("port sayilmamali " + y, Portlar.Tani(Yaz(kok, y)) == null);
        Bak("alt klasor bin", Portlar.Coz(Path.Combine(kok, "CNF-Larp")).Klasor == Path.Combine(kok, @"CNF-Larp\bin"));
        Bak("alt klasor target", Portlar.Coz(Path.Combine(kok, "x3")).Klasor == Path.Combine(kok, @"x3\target\release"));
        // Ana klasördeki aynı adlı program yalnızca başlatıcı: mod bin içine gitmeli
        foreach (var o in new[] { @"y6\Yotikz.exe", @"LarpSandwich\LarpSandwich.exe", @"GimzzyLarpV5\GimzzyLarp.exe" }) { var k0 = Yaz(kok, o); Bak("bin once " + o, Portlar.Coz(k0).Klasor == Path.Combine(k0, "bin")); }
        Bak("VCRR ust klasor", Portlar.Coz(Path.Combine(kok, "y7")).Klasor.Equals(Path.Combine(kok, @"y7\VCRR\bin"), StringComparison.OrdinalIgnoreCase));
        DilTestleri();
        Bak("yok klasor", Portlar.Coz(Path.Combine(kok, "yok")) == null && Portlar.Coz("") == null && Portlar.Coz("C:\\a|b") == null);
        // 2. Başlatıcı ayarlarından ve klasörlerden bulma
        string yerel = Path.Combine(kok, "Y"), gezici = Path.Combine(kok, "G"), masa = Path.Combine(kok, "M");
        var tasinan = Yaz(kok, @"baska yer\VODKA ü\vodka.exe"); Yaz(gezici, @"app.skuza.vodka\a"); File.WriteAllText(Path.Combine(gezici, @"app.skuza.vodka\launcher-config.json"), "{\"paths\":{\"larpExe\":\"" + Path.Combine(tasinan, "vodka.exe").Replace("\\", "\\\\") + "\"}}");
        Yaz(yerel, @"AmericasLauncher\sources\darner\target\release\darner.exe"); Yaz(yerel, @"CNF-Larp\bin\larp.exe"); Yaz(masa, @"Oyunlar\LarpMoreBetter-0.9.1\larp.exe"); Yaz(yerel, @"VIctoryBogdy\launcher\versions\2.5\victory-amd.exe"); Yaz(yerel, @"tequila-n\tequila.exe"); Yaz(yerel, @"Programs\ReVIve\revive-runtime.exe"); Yaz(masa, @"Clancy-3.1.0\bin\clancy.exe"); Yaz(masa, @"Clancy-3.1.0\Clancy Launcher.exe");
        var kel = Path.Combine(kok, "kel"); Yaz(gezici, @"Kelvaroq\settings\x"); File.WriteAllText(Path.Combine(gezici, @"Kelvaroq\settings\x"), "{\"h\":\"" + Path.Combine(kel, "vise_kelvaroq_hook.dll").Replace("\\", "\\\\") + "\"}");
        var bul = Portlar.Bul(yerel, gezici, new[] { masa }, false, 4000);
        Bak("bulunan: " + string.Join(", ", bul.Select(b => b.Port.Ad)), bul.Count == 9 && bul[0].Klasor == tasinan && new[] { "VODKA", "Kelvaroq / Coroq", "LarpCity / CNF-Larp", "VIctory-Bogdy", "Darner", "Larp More Better", "Tequila", "Project ReVIve", "Clancy" }.All(a => bul.Any(b => b.Port.Ad == a)));
        // 3. Kurma, yedek, sürüm tanıma, kaldırma
        foreach (var b in new[] { bul.First(x => x.Port.Ad == "LarpCity / CNF-Larp").Klasor, kel })
        {
            string e = Path.Combine(b, "scripts"), ana = Path.Combine(b, Mod.Ana.Replace('/', '\\')), ses = Path.Combine(e, Mod.Dosya), ayar = Path.Combine(e, @".data\" + Mod.Dosya + ".json"), kapali = Path.Combine(e, @".disabled\" + Mod.Dosya + ".luau");
            var yabanci = new[] { "Baska.luau", @"Baska\a.wav", @".data\Baska.json", @".disabled\Baska.luau", @"..\plugins\Baska.asi", @"..\vise_core.dll" }; foreach (var y in yabanci) Yaz(e, y);
            Bak("temiz kurulumda yedek yok", Kurucu.Kur(b) == null); Bak("kuruldu", Kurucu.KuruluMu(b) && Kurucu.Dosyalar().Count >= 2 && Kurucu.Dosyalar().All(a => File.Exists(Path.Combine(b, a)) && new FileInfo(Path.Combine(b, a)).Length > 100));
            Bak("kurulu surum", Kurucu.KuruluSurum(b) == Vise.SurumOku(Mod.Surum)); Bak("yeniden kurulumda yedek yok", Kurucu.Kur(b) == null);
            File.WriteAllText(ayar, "{\"key\":\"L\"}"); Yaz(ses, "eski.wav"); Yaz(e, @".disabled\" + Mod.Dosya + ".luau"); File.WriteAllText(ana, "-- " + Mod.Ad + " 0.1.1 - eski\n");
            Bak("eski surum okundu", Kurucu.KuruluSurum(b) == new Version(0, 1, 1, 0)); var yedek = Kurucu.Kur(b);
            Bak("degismis betik yedeklendi", yedek != null && File.ReadAllText(yedek).Contains("0.1.1") && Kurucu.KuruluSurum(b) == Vise.SurumOku(Mod.Surum));
            Bak("ayara dokunulmadi", File.ReadAllText(ayar).Contains("\"L\"")); Bak("eski ses ve kapali kopya silindi", !File.Exists(Path.Combine(ses, "eski.wav")) && !File.Exists(kapali));
            foreach (var y in new[] { "", "bozuk", "-- surumsuz", "x 1.0.0" }) { File.WriteAllText(ana, y); Bak("okunamayan surum: " + y, Kurucu.KuruluSurum(b) == null); }
            Kurucu.Kaldir(b); Bak("kaldirildi", !Kurucu.KuruluMu(b) && !Directory.Exists(ses) && !File.Exists(ayar)); Bak("yabanci dosyalar duruyor", yabanci.All(y => File.ReadAllText(Path.Combine(e, y)) == "x"));
            Kurucu.Kur(b); Yaz(ses, "benim.txt"); Kurucu.Kaldir(b); Bak("ses klasorundeki yabanci dosya duruyor", File.Exists(Path.Combine(ses, "benim.txt")) && !File.Exists(Path.Combine(ses, "ac.wav")));
        }
        // Oyun açıkken dokunmaz
        var acik = Yaz(kok, @"acik\vodka.exe"); File.Copy(Path.Combine(Environment.SystemDirectory, "ping.exe"), Path.Combine(acik, "vodka.exe"), true);
        using (var oyun = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(Path.Combine(acik, "vodka.exe"), "-n 60 127.0.0.1") { UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true }))
        {
            Thread.Sleep(300); bool red2 = false; try { Kurucu.Kur(acik); } catch (InvalidOperationException) { red2 = true; } Bak("oyun acikken kurmaz", red2 && !Kurucu.KuruluMu(acik)); Yaz(acik, @"scripts\" + Mod.Dosya + ".luau"); red2 = false; try { Kurucu.Kaldir(acik); } catch (InvalidOperationException) { red2 = true; } Bak("oyun acikken kaldirmaz", red2 && Kurucu.KuruluMu(acik));
            oyun.Kill(); oyun.WaitForExit(); Kurucu.Kur(acik); Bak("oyun kapaninca kurar", Kurucu.KuruluMu(acik));
        }
        bool red = false; try { Kurucu.Kur(Path.Combine(kok, "n8")); } catch (InvalidOperationException) { red = true; } Bak("port olmayan klasore kurmaz", red);
        // 4. Pencere
        SynchronizationContext.SetSynchronizationContext(new DispatcherSynchronizationContext());
        ViseKoy(tasinan, "1.1.0"); var larp = bul.First(x => x.Port.Ad == "LarpCity / CNF-Larp").Klasor;
        Rota.Hareketli = false;
        var w = new Pencere(() => bul, _ => Task.FromResult(Son)); Application.Current.ShutdownMode = ShutdownMode.OnExplicitShutdown; w.W.ShowActivated = false; w.W.Left = -4000; w.W.WindowStartupLocation = WindowStartupLocation.Manual; w.W.Show();
        var son = DateTime.Now.AddSeconds(5); while (Oge<Border>(w, "Soru").Visibility != Visibility.Visible && DateTime.Now < son) { Isle(); Thread.Sleep(20); }
        Bak("vodka eski VISE sorusu", Oge<Border>(w, "Soru").Visibility == Visibility.Visible && Oge<TextBlock>(w, "SoruMetin").Text.Contains("1.2.0")); Resim(w, Path.Combine(resim, "soru.png"));
        Bas(w, "Hayir"); Resim(w, Path.Combine(resim, "ana.png"));
        Bak("liste", Oge<ComboBox>(w, "PortSec").Items.Count >= 17); Bak("secili klasor", w.Klasor == tasinan); Bak("kur acik", Oge<Button>(w, "Kur").IsEnabled);
        Bak("rota VISE hazir", Yakin(w, 2 / 3.0));
        Bak("baslik yazisi programin icinden yuklendi", new Typeface(Oge<TextBlock>(w, "ModAdi").FontFamily, FontStyles.Normal, FontWeights.Bold, FontStretches.Normal).TryGetGlyphTypeface(out yz) && yz.FamilyNames.Values.Any(x => x.StartsWith("Barlow")));
        Bas(w, "Kur"); Bak("pencereden kuruldu", Kurucu.KuruluMu(tasinan)); Bak("rota varista", Yakin(w, 1)); Bak("sonuc metni", Oge<TextBlock>(w, "SoruMetin").Text == Mod.Son); Resim(w, Path.Combine(resim, "kuruldu.png")); Bas(w, "Evet"); Resim(w, Path.Combine(resim, "kurulu.png"));
        // Eski, aynı, okunamayan ve yeni sürümde yazı ve düğme
        var betik = Path.Combine(tasinan, Mod.Ana.Replace('/', '\\')); var gercek = File.ReadAllBytes(betik);
        Func<string, string, bool> gorunen = (bilgi, dugme) => { w.Yenile(); Isle(); return Oge<TextBlock>(w, "ModBilgi").Text == bilgi && (string)Oge<Button>(w, "Kur").Content == dugme; };
        Bak("ayni surum", gorunen("Kurulu: " + Mod.Surum, "YENİDEN KUR"));
        File.WriteAllText(betik, "-- x 0.9.0"); Bak("eski surum", gorunen("Yeni sürüm var: 0.9.0 → " + Mod.Surum, "GÜNCELLE")); Resim(w, Path.Combine(resim, "eski.png"));
        File.WriteAllText(betik, "-- x"); Bak("okunamayan surum", gorunen("Kurulu", "YENİDEN KUR"));
        File.WriteAllText(betik, "-- x 9.0.0"); Bak("yeni surum", gorunen("Kurulu: 9.0.0", "YENİDEN KUR"));
        Bas(w, "Kur"); Bak("eskiye donme sorusu", Oge<TextBlock>(w, "SoruBaslik").Text == Dil.Al("eskiye_b")); Resim(w, Path.Combine(resim, "eskiye.png")); Bas(w, "Hayir"); Bak("vazgecince dokunulmadi", File.ReadAllText(betik) == "-- x 9.0.0");
        Bas(w, "Kur"); Bas(w, "Evet"); Bak("onaylayinca kuruldu ve yedek soylendi", File.ReadAllBytes(betik).SequenceEqual(gercek) && Oge<TextBlock>(w, "SoruMetin").Text.Contains(".luau.yedek")); Bas(w, "Evet");
        Bas(w, "Kaldir"); Resim(w, Path.Combine(resim, "kaldir.png")); Bas(w, "Evet"); Bak("pencereden kaldirildi", !Kurucu.KuruluMu(tasinan) && Yakin(w, 2 / 3.0));
        var c = Oge<ComboBox>(w, "PortSec"); int i = c.Items.Cast<ComboBoxItem>().ToList().FindIndex(o => ((string)o.Content) == "Palmline"); c.SelectedIndex = i; Isle();
        Bak("bulunamayan port kur kapali", i > 0 && !Oge<Button>(w, "Kur").IsEnabled && w.Klasor == null && Yakin(w, 0)); Resim(w, Path.Combine(resim, "yok.png"));
        Bak("yanlis klasor", !w.KlasorAyarla(Path.Combine(kok, "n8"))); Bak("elle secim", w.KlasorAyarla(Path.Combine(kok, "Teq")) && w.Klasor == Path.Combine(kok, "Teq")); Isle(); if (Oge<Border>(w, "Soru").Visibility == Visibility.Visible) Bas(w, "Hayir");
        Bak("VISE'siz portta VISE kur dugmesi", Oge<Button>(w, "ViseDugme").Visibility == Visibility.Visible);
        i = c.Items.Cast<ComboBoxItem>().ToList().FindIndex(o => ((string)o.Content).StartsWith("Kelvaroq")); ViseKoy(kel, "1.2.0"); c.SelectedIndex = i; Isle(); Bak("kelvaroq VISE dugmesi yok", w.Klasor == kel && Oge<Button>(w, "ViseDugme").Visibility != Visibility.Visible && Oge<Button>(w, "Kur").IsEnabled);
        c.IsDropDownOpen = true; Isle(); Thread.Sleep(250); Isle(); var pop = (System.Windows.Controls.Primitives.Popup)c.Template.FindName("PART_Popup", c); var g = (FrameworkElement)pop.Child; var rt = new RenderTargetBitmap((int)(g.ActualWidth * 1.5), (int)(g.ActualHeight * 1.5), 144, 144, PixelFormats.Pbgra32); rt.Render(g); var en = new PngBitmapEncoder(); en.Frames.Add(BitmapFrame.Create(rt)); using (var f = File.Create(Path.Combine(resim, "liste.png"))) en.Save(f);
        c.IsDropDownOpen = false;
        // Dil değişince pencere hemen değişir, seçili port aynı kalır; hiçbir yazı kesilmez
        var dl = Oge<ComboBox>(w, "DilSec"); int port = c.SelectedIndex; Bak("dil listesi", dl.Items.Count == Dil.Kodlar.Length);
        for (int n = 0; n < Dil.Kodlar.Length; n++)
        {
            dl.SelectedIndex = n; Isle(); Bak("dil " + Dil.Kodlar[n], (string)Oge<Button>(w, "Kur").Content == Dil.Metin["mod_kur"][n] && c.SelectedIndex == port && ((string)((ComboBoxItem)c.SelectedItem).Content).EndsWith(Dil.Metin["bulundu"][n]));
            c.SelectedIndex = c.Items.Cast<ComboBoxItem>().ToList().FindIndex(o => ((string)o.Content).StartsWith("Clancy")); Isle(); Bas(w, "ViseDugme"); // soru açıkken dil değişir
            dl.SelectedIndex = (n + 1) % Dil.Kodlar.Length; Isle(); dl.SelectedIndex = n; Isle();
            Bak("acik soru cevrildi " + Dil.Kodlar[n], Oge<Border>(w, "Soru").Visibility == Visibility.Visible && Oge<TextBlock>(w, "SoruBaslik").Text == Dil.Metin["yok_b"][n] && (string)Oge<Button>(w, "Evet").Content == Dil.Metin["indir_kur"][n]);
            Resim(w, Path.Combine(resim, "soru-" + Dil.Kodlar[n] + ".png")); Bas(w, "Hayir"); Bak("soru kapandi", Oge<Border>(w, "Soru").Visibility != Visibility.Visible);
            Resim(w, Path.Combine(resim, "dil-" + Dil.Kodlar[n] + ".png"));
            Bak("tasma " + Dil.Kodlar[n], Sigiyor(w, false));
            foreach (var son2 in new[] { "Kelvaroq", Dil.Metin["diger"][n] })
            {
                // klasörü bulunmayan satırlar en uzun metinleri gösterir
                var w2 = new Pencere(() => new List<Bulunan>(), _ => Task.FromResult(Son)); w2.W.ShowActivated = false; w2.W.Left = -4000; w2.W.WindowStartupLocation = WindowStartupLocation.Manual; w2.W.Show(); for (int z = 0; z < 20 && !Oge<ComboBox>(w2, "PortSec").IsEnabled; z++) { Isle(); Thread.Sleep(20); }
                var c2 = Oge<ComboBox>(w2, "PortSec"); c2.SelectedIndex = c2.Items.Cast<ComboBoxItem>().ToList().FindIndex(o => ((string)o.Content).StartsWith(son2)); Isle();
                Bak("tasma " + Dil.Kodlar[n] + " " + son2, Sigiyor(w2, false)); Bak("port bilgisi kesilmiyor " + Dil.Kodlar[n], Yukseklik(Oge<TextBlock>(w2, "PortBilgi")) <= 77); if (son2 == "Kelvaroq") Resim(w2, Path.Combine(resim, "kelvaroq-" + Dil.Kodlar[n] + ".png")); w2.W.Close();
            }
            foreach (var m in new[] { "yok_m", "guncel_m", "kaldir_m", "yinede_m" }) { var evet = m == "yok_m" ? "indir_kur" : m == "guncel_m" ? "guncelle" : m == "kaldir_m" ? "kaldir" : "yinede"; w.Sor(() => Dil.Al("vise_olmadi"), () => string.Format(Dil.Al(m), "1.2.0", "1.3.0"), evet, m[0] == 'k' || m == "yinede_m" ? "vazgec" : "simdi_degil"); Isle(); Bak("soru sigiyor " + Dil.Kodlar[n] + " " + m, Sigiyor(w, true)); Bas(w, "Hayir"); }
            w.Sor(() => string.Format(Dil.Al("mod_tamam"), Mod.Ad), () => Mod.Son, "tamam", null); Isle(); Bak("son sigiyor " + Dil.Kodlar[n], Sigiyor(w, true)); Resim(w, Path.Combine(resim, "son-" + Dil.Kodlar[n] + ".png")); Bas(w, "Evet");
            c.SelectedIndex = port; Isle();
            Bak("secim korundu " + Dil.Kodlar[n], w.Klasor == kel);
        }
        w.W.Close();
        // 5. Bu bilgisayardaki gerçek portlar (yalnızca okuma)
        var saat = System.Diagnostics.Stopwatch.StartNew(); foreach (var b in Program.PortBul()) Console.WriteLine("bu PC: " + b.Port.Ad + " | VISE " + Vise.Yaz(Kurucu.ViseSurumu(b.Klasor)) + " | " + b.Klasor.Substring(0, 3) + "..." + Path.GetFileName(b.Klasor)); Console.WriteLine("arama " + saat.ElapsedMilliseconds + " ms");
        // 6. İstenirse gerçek VISE'ı her port adıyla sahte klasörlere kurar (bir kez indirir)
        if (arg.Length > 1 && arg[1] == "gercek")
        {
            var sv = Task.Run(() => Vise.SonSurum(CancellationToken.None)).Result; var zip = Path.Combine(kok, "v.zip"); Task.Run(() => Vise.Indir(sv, zip, new Progress<double>(), CancellationToken.None)).Wait();
            var kur = Vise.Ac(zip, Path.Combine(kok, "v"));
            Parallel.ForEach(new[] { @"VODKA\vodka.exe", @"VC\vodka-continued.exe", @"Anachronic\vodka.exe", @"LMB\larp.exe", @"TEQUILA\tequila.exe", @"Larp\bin\larp.exe", @"Leila\leila.exe", @"Clancy\bin\clancy.exe", @"d\darner.exe", @"v\victory.exe", @"b\victory-amd.exe", @"r\revictory.exe",
                @"j\JustCity.exe", @"yo\bin\yotikz.exe", @"rv\revive-runtime.exe", @"dl\bin\DarlingLucia.exe", @"VCRR\bin\vcrr.exe", @"kn\bin\kestrel-next.exe", @"pl\palmline.exe", @"jx\bin\jaxe.exe", @"hu\bin\hustler.exe", @"LarpSandwich\bin\hustler.exe", @"fh\Foxhound.exe", @"mx\MiniXS.exe", @"su\suspect-classic.exe" },
                new ParallelOptions { MaxDegreeOfParallelism = 6 }, y =>
            {
                var h = Yaz(kok, @"gercek\" + y); File.Copy(typeof(Deneme).Assembly.Location, Path.Combine(h, Path.GetFileName(y)), true); string sonuc;
                try { Vise.KurucuyuCalistir(kur, h); sonuc = Kurucu.ViseVarMi(h) && Kurucu.ViseSurumu(h) == sv.No && File.Exists(Path.Combine(h, "xinput1_4.dll")) ? "tamam" : "EKSIK"; } catch (Exception e) { sonuc = "HATA " + e.Message.Replace("\r", "").Replace("\n", " / "); }
                bool tani = Portlar.Tani(h) != null; if (tani && sonuc == "tamam") { Kurucu.Kur(h); if (!Kurucu.KuruluMu(h)) sonuc = "MOD YOK"; }
                lock (typeof(Deneme)) { Console.WriteLine("VISE " + Vise.Yaz(sv.No) + " " + y + ": " + sonuc + (tani ? "" : " (listede yok)")); Bak("VISE " + y, !tani || sonuc == "tamam"); }
            });
        }
        try { Directory.Delete(kok, true); } catch (IOException) { }
        Console.WriteLine(sayi + " kontrol, " + hata + " hata"); return hata;
    }
}
