// Kurulum penceresi. Yönetici izni istemez; internete yalnızca VISE sürümünü denetlemek ve VISE'ı indirmek için bağlanır.
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using Path = System.IO.Path;

// Ad ve sürüm bilgisi derlenirken mod.json dosyasından eklenir (derle.ps1).
[assembly: AssemblyCompany("Joune")]
[assembly: DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
[assembly: TargetFramework(".NETFramework,Version=v4.7.2")]

public class Pencere
{
    enum Is { Bos, Indiriyor, Kuruyor, Bitiyor }

    public readonly Window W;
    readonly Func<CancellationToken, Task<ViseSurum>> surumSor;
    readonly Func<List<Bulunan>> portAra;
    readonly CancellationTokenSource kapaninca = new CancellationTokenSource();
    readonly Rota rota;
    readonly FontFamily baslikYazisi = BaslikYazisi();
    readonly List<Port> portlar = new List<Port>();       // seçim listesiyle aynı sırada
    readonly List<string> klasorler = new List<string>(); // o satırın klasörü; bulunmadıysa null
    bool dolduruluyor, araniyor, denetleniyor;
    ViseSurum sonSurum;     // GitHub'daki son sürüm; henüz bilinmiyorsa null
    string soruldu = "";    // VISE sorusu aynı klasör için kendiliğinden yalnızca bir kez çıkar
    Is durum = Is.Bos;
    TaskCompletionSource<bool> yanit;
    IInputElement oncekiOdak;
    Action soruYaz = () => { };

    static readonly Brush Yesil = Renk("#5FD39A"), Sari = Renk("#FFC65C"), Kirmizi = Renk("#FF6464"), Gri = Renk("#5D666F");
    static Brush Renk(string k) { var b = (Brush)new BrushConverter().ConvertFromString(k); b.Freeze(); return b; }

    // Başlık yazısı programın içindedir. Onda bulunmayan Rusça ve Çince harfler Segoe UI / Microsoft YaHei UI ile çizilir.
    static FontFamily BaslikYazisi()
    {
        if (Application.Current == null)
        {
            new Application { ShutdownMode = ShutdownMode.OnMainWindowClose };
            // Saydam pencerede ekran kartı yolu yavaş: ok yolda ~18 kare, yazılımla ~40 kare çiziliyor (ölçüm: derle.ps1 -Deneme -Kip akici).
            RenderOptions.ProcessRenderMode = System.Windows.Interop.RenderMode.SoftwareOnly;
        }
        return new FontFamily(new Uri("pack://application:,,,/"), "./yazi/#Barlow Semi Condensed, Segoe UI, Microsoft YaHei UI");
    }

    T Bul<T>(string ad) where T : class { return (T)W.FindName(ad); }
    TextBlock Yazi(string ad) { return Bul<TextBlock>(ad); }
    Button Dugme(string ad) { return Bul<Button>(ad); }
    ComboBox Secim { get { return Bul<ComboBox>("PortSec"); } }
    ComboBox DilSecim { get { return Bul<ComboBox>("DilSec"); } }

    Port SeciliPort { get { return portlar[Math.Max(0, Secim.SelectedIndex)]; } }
    public string Klasor { get { return klasorler[Math.Max(0, Secim.SelectedIndex)]; } }

    public Pencere(Func<List<Bulunan>> portKaynagi, Func<CancellationToken, Task<ViseSurum>> surumKaynagi)
    {
        portAra = portKaynagi;
        surumSor = surumKaynagi;
        using (var s = Assembly.GetExecutingAssembly().GetManifestResourceStream("Pencere.xaml")) W = (Window)XamlReader.Load(s);
        Yazi("ModAdi").Text = Mod.Ad;
        Yazi("ModAdi").FontFamily = Yazi("SoruBaslik").FontFamily = baslikYazisi;
        rota = new Rota(W);
        W.Closed += (s, e) => rota.Dur();
        // Haritanın bellekteki resmi ekran ölçeğinde tutulur, büyük ölçekte de net kalır.
        Action<double> haritaOlcegi = o => Bul<Canvas>("Harita").CacheMode = new BitmapCache(o) { SnapsToDevicePixels = true };
        haritaOlcegi(VisualTreeHelper.GetDpi(W).DpiScaleX);
        W.DpiChanged += (s, e) => haritaOlcegi(e.NewDpi.DpiScaleX);
        foreach (var ad in Dil.Adlar) DilSecim.Items.Add(new ComboBoxItem { Content = ad });
        DilSecim.SelectedIndex = Dil.Secili;
        SabitMetinler();
        DilSecim.SelectionChanged += (s, e) => { Dil.Secili = Math.Max(0, DilSecim.SelectedIndex); SabitMetinler(); Mesaj(araniyor ? Dil.Al("araniyor") : ""); Yenile(); if (yanit != null) soruYaz(); };

        Bul<Border>("Tutamac").MouseLeftButtonDown += (s, e) => { if (e.ButtonState == MouseButtonState.Pressed) W.DragMove(); };
        Dugme("Alta").Click += (s, e) => W.WindowState = WindowState.Minimized;
        Dugme("Kapat").Click += (s, e) => W.Close();
        Secim.SelectionChanged += async (s, e) => { if (dolduruluyor) return; Mesaj(""); Yenile(); await ViseOner(false); };
        Dugme("KlasorSec").Click += async (s, e) => { if (Sec()) await ViseOner(false); };
        Dugme("ViseDugme").Click += async (s, e) => { if (sonSurum == null) await Denetle(); else await ViseOner(true); };
        Dugme("Kur").Click += async (s, e) => await ModKur();
        Dugme("Kaldir").Click += async (s, e) => await ModKaldir();
        Dugme("Evet").Click += (s, e) => Yanitla(true);
        Dugme("Hayir").Click += (s, e) => Yanitla(false);
        W.PreviewKeyDown += (s, e) => { if (e.Key == Key.Escape && yanit != null) { Yanitla(false); e.Handled = true; } };
        W.StateChanged += (s, e) => { if (W.WindowState == WindowState.Maximized) W.WindowState = WindowState.Normal; };
        W.Closing += (s, e) =>
        {
            if (durum == Is.Kuruyor) { e.Cancel = true; Mesaj(Dil.Al("bekle")); return; }
            kapaninca.Cancel();
        };
        W.Loaded += async (s, e) => await Basla();
        Doldur(new List<Bulunan>(), null);
    }

    // Duruma bağlı olmayan metinler; dil değişince yeniden yazılır. Kalanları Yenile yazar.
    void SabitMetinler()
    {
        W.Title = string.Format(Dil.Al("baslik"), Mod.Ad);
        Yazi("ModAlt").Text = Mod.Alt;
        Yazi("PortEtiket").Text = Dil.Al("port");
        rota.Adlar(baslikYazisi, Dil.Al("port"));
        Yazi("KlasorEtiket").Text = Dil.Al("klasor");
        Dugme("Kaldir").Content = Dil.Al("kaldir");
        foreach (var ad in new[] { "Alta", "Kapat" })
        {
            Dugme(ad).ToolTip = Dil.Al(ad.ToLowerInvariant());
            System.Windows.Automation.AutomationProperties.SetName(Dugme(ad), Dil.Al(ad.ToLowerInvariant()));
        }
        System.Windows.Automation.AutomationProperties.SetName(Secim, Dil.Al("port"));
        System.Windows.Automation.AutomationProperties.SetName(DilSecim, Dil.Al("dil"));
        for (int i = 0; i < Secim.Items.Count; i++) ((ComboBoxItem)Secim.Items[i]).Content = SatirMetni(i);
    }

    string SatirMetni(int i) { return (portlar[i].Ad ?? Dil.Al("diger")) + (klasorler[i] == null ? "" : "  ·  " + Dil.Al("bulundu")); }

    public async Task Basla()
    {
        araniyor = true;
        Yenile();
        Mesaj(Dil.Al("araniyor"));
        var surum = Denetle();
        List<Bulunan> bulunan;
        try { bulunan = await Task.Run(portAra); }
        catch (Exception) { bulunan = new List<Bulunan>(); }
        if (kapaninca.IsCancellationRequested) return;
        araniyor = false;
        Mesaj("");
        Doldur(bulunan, null);
        await surum;
        await ViseOner(false);
    }

    // Önce bulunan portlar (klasörüyle), sonra desteklenen ama bulunamayanlar.
    void Doldur(List<Bulunan> bulunan, string secilecek)
    {
        dolduruluyor = true;
        portlar.Clear();
        klasorler.Clear();
        Secim.Items.Clear();
        foreach (var b in bulunan) Satir(b.Port, b.Klasor);
        foreach (var p in Portlar.Liste()) if (!portlar.Contains(p)) Satir(p, null);
        Secim.SelectedIndex = Math.Max(0, secilecek == null ? 0 : klasorler.FindIndex(k => string.Equals(k, secilecek, StringComparison.OrdinalIgnoreCase)));
        dolduruluyor = false;
        Yenile();
    }

    void Satir(Port p, string klasor)
    {
        portlar.Add(p);
        klasorler.Add(klasor);
        var oge = new ComboBoxItem { Content = SatirMetni(portlar.Count - 1), ToolTip = klasor };
        if (klasor == null) oge.Foreground = Renk("#9EA8B1");
        Secim.Items.Add(oge);
    }

    void Mesaj(string metin) { Yazi("Durum").Text = metin; }

    void Isik(string ad, Brush renk) { Bul<Ellipse>(ad).Fill = renk; }

    // Ekranı klasörün gerçek durumuna göre tazeler.
    public void Yenile()
    {
        var klasor = Klasor;
        bool bos = durum == Is.Bos && !araniyor, port = klasor != null && Portlar.Tani(klasor) != null, kanca = SeciliPort.Kanca;
        bool vise = port && Kurucu.ViseVarMi(klasor), mod = port && Kurucu.KuruluMu(klasor);
        Secim.IsEnabled = bos;
        DilSecim.IsEnabled = durum == Is.Bos;
        Isik("PortIsik", port ? Yesil : araniyor ? Gri : Kirmizi);
        Yazi("PortBilgi").Text = port ? klasor : araniyor ? "…" : Dil.Al(kanca ? "kanca_yok" : "bulunamadi");
        Yazi("PortBilgi").ToolTip = port ? klasor : null;
        Dugme("KlasorSec").Content = Dil.Al(port ? "degistir" : "sec");
        Dugme("KlasorSec").IsEnabled = bos;

        var eldeki = vise ? Kurucu.ViseSurumu(klasor) : null;
        bool yeni = vise && !kanca && sonSurum != null && (eldeki == null || sonSurum.No > eldeki);
        Isik("ViseIsik", !port ? Gri : !vise ? Kirmizi : yeni ? Sari : Yesil);
        string bilgi = !port ? Dil.Al("vise_once") : !vise ? Dil.Al("vise_yok") : string.Format(Dil.Al("vise_kurulu"), Vise.Yaz(eldeki));
        if (yeni) bilgi = string.Format(Dil.Al("vise_yeni"), Vise.Yaz(eldeki), Vise.Yaz(sonSurum.No));
        else if (vise && !kanca) bilgi += " · " + Dil.Al(sonSurum != null ? "guncel" : denetleniyor ? "denetleniyor" : "denetlenemedi");
        Yazi("ViseBilgi").Text = bilgi;
        Yazi("ViseBilgi").ToolTip = bilgi;
        var vd = Dugme("ViseDugme");
        vd.Content = Dil.Al(sonSurum == null ? "yeniden_dene" : vise ? "guncelle" : "kur");
        vd.IsEnabled = bos;
        vd.Visibility = port && !kanca && !denetleniyor && (sonSurum == null || !vise || yeni) ? Visibility.Visible : Visibility.Collapsed;

        var modSurum = mod ? Kurucu.KuruluSurum(klasor) : null;
        var bizim = Vise.SurumOku(Mod.Surum);
        bool eski = modSurum != null && modSurum < bizim;
        Isik("ModIsik", !mod ? Gri : eski ? Sari : Yesil);
        Yazi("ModBilgi").Text = !mod ? Dil.Al("kurulu_degil") : modSurum == null ? Dil.Al("kurulu") : eski ? string.Format(Dil.Al("vise_yeni"), Vise.Yaz(modSurum), Mod.Surum) : string.Format(Dil.Al("vise_kurulu"), Vise.Yaz(modSurum));
        Dugme("Kaldir").Visibility = mod ? Visibility.Visible : Visibility.Collapsed;
        Dugme("Kaldir").IsEnabled = bos;
        Dugme("Kur").Content = Dil.Al(!mod ? "mod_kur" : eski ? "mod_guncelle" : "mod_yeniden");
        Dugme("Kur").IsEnabled = port && bos;
        RotayiSur(indirmeOrani);
    }

    double indirmeOrani;
    public double RotaYolu { get { return rota.Hedef; } }

    // Haritadaki oku kurulumun geldiği yere götürür. VISE inerken indirme oranıyla ilerler.
    void RotayiSur(double oran)
    {
        indirmeOrani = oran;
        bool port = Klasor != null && Portlar.Tani(Klasor) != null;
        if (araniyor || !port) rota.Git(0);
        else if (durum == Is.Indiriyor || durum == Is.Kuruyor) rota.Git((1 + oran) / 3);
        else rota.Git(Kurucu.KuruluMu(Klasor) ? 1 : Kurucu.ViseVarMi(Klasor) ? 2 / 3.0 : 1 / 3.0);
    }

    bool Sec()
    {
        var p = new Microsoft.Win32.OpenFileDialog { Title = SeciliPort.Ad ?? Dil.Al("port"), Filter = SeciliPort.Kanca ? "vise_kelvaroq_hook.dll|vise_kelvaroq_hook.dll" : "*.exe|*.exe", CheckFileExists = true };
        if (Klasor != null && Directory.Exists(Klasor)) p.InitialDirectory = Klasor;
        return p.ShowDialog(W) == true && KlasorAyarla(Path.GetDirectoryName(p.FileName));
    }

    // Seçilen klasördeki portu tanır ve listede ona geçer. Başka bir portun klasörü seçildiyse o port seçilir.
    public bool KlasorAyarla(string yol)
    {
        var b = Portlar.Coz(yol);
        if (b == null) { Mesaj(Dil.Al("yanlis")); return false; }
        var liste = new List<Bulunan>();
        for (int i = 0; i < portlar.Count; i++)
            if (klasorler[i] != null && !string.Equals(klasorler[i], b.Klasor, StringComparison.OrdinalIgnoreCase)) liste.Add(new Bulunan { Port = portlar[i], Klasor = klasorler[i] });
        liste.Insert(0, b);
        Mesaj("");
        Doldur(liste, b.Klasor);
        return true;
    }

    // Uygulama içi soru kutusu. hayir boşsa yalnızca tek düğme gösterilir.
    // Metinler işlev olarak gelir: soru açıkken dil değişirse yeniden yazılır.
    public Task<bool> Sor(Func<string> baslik, Func<string> metin, string evet, string hayir)
    {
        if (yanit != null) yanit.TrySetResult(false);
        var bu = yanit = new TaskCompletionSource<bool>();
        soruYaz = () =>
        {
            Yazi("SoruBaslik").Text = baslik();
            Yazi("SoruMetin").Text = metin();
            Dugme("Evet").Content = Dil.Al(evet);
            Dugme("Hayir").Content = hayir == null ? "" : Dil.Al(hayir);
        };
        soruYaz();
        Dugme("Hayir").Visibility = hayir == null ? Visibility.Collapsed : Visibility.Visible;
        if (Bul<Border>("Soru").Visibility != Visibility.Visible) oncekiOdak = Keyboard.FocusedElement;
        Bul<Border>("Soru").Visibility = Visibility.Visible;
        Dugme("Kur").IsDefault = false;
        Dugme("Evet").IsDefault = true;
        Dugme("Evet").Focus();
        return bu.Task;
    }

    void Yanitla(bool evet)
    {
        var bekleyen = yanit;
        yanit = null;
        Bul<Border>("Soru").Visibility = Visibility.Collapsed;
        Dugme("Evet").IsDefault = false;
        Dugme("Kur").IsDefault = true;
        if (oncekiOdak != null) oncekiOdak.Focus();
        if (bekleyen != null) bekleyen.TrySetResult(evet);
    }

    // GitHub'daki son sürümü öğrenir.
    async Task Denetle()
    {
        denetleniyor = true;
        string hata = Dil.Al("inet");
        Yenile();
        try { sonSurum = await surumSor(kapaninca.Token); }
        catch (ViseHatasi h) { sonSurum = null; hata = h.Message; }
        catch (Exception) { sonSurum = null; }
        denetleniyor = false;
        if (kapaninca.IsCancellationRequested) return;
        Yenile();
        if (sonSurum == null && !araniyor) Mesaj(hata);
    }

    // istendi: kullanıcı düğmeye bastı. Değilse aynı klasör için ikinci kez sorulmaz. VISE hazırsa true döner.
    async Task<bool> ViseOner(bool istendi)
    {
        var klasor = Klasor;
        if (durum != Is.Bos || araniyor || klasor == null || Portlar.Tani(klasor) == null) return false;
        bool var = Kurucu.ViseVarMi(klasor);
        if (SeciliPort.Kanca) return var;
        var eldeki = var ? Kurucu.ViseSurumu(klasor) : null;
        if (sonSurum == null || (var && eldeki != null && eldeki >= sonSurum.No)) return var;
        if (!istendi && soruldu == klasor) return var;
        soruldu = klasor;
        string v = Vise.Yaz(sonSurum.No);
        bool kur = var
            ? await Sor(() => Dil.Al("guncel_b"), () => string.Format(Dil.Al("guncel_m"), Vise.Yaz(eldeki), v), "guncelle", "simdi_degil")
            : await Sor(() => Dil.Al("yok_b"), () => string.Format(Dil.Al("yok_m"), v), "indir_kur", "simdi_degil");
        return kur ? await ViseKur(klasor) : var;
    }

    async Task<bool> ViseKur(string klasor)
    {
        if (await OyunAcik(klasor)) return false;
        string hata = null, v = Vise.Yaz(sonSurum.No);
        var surum = sonSurum;
        durum = Is.Indiriyor;
        Yenile();
        Bul<Grid>("Ilerleme").Visibility = Visibility.Visible;
        Dolu(0);
        Mesaj(string.Format(Dil.Al("indiriliyor"), v, 0));
        int sonYuzde = 0;
        var ilerleme = new Ilerleme(o =>
        {
            int yuzde = (int)(o * 100);
            if (yuzde == sonYuzde) return;
            sonYuzde = yuzde;
            W.Dispatcher.BeginInvoke(new Action(() =>
            {
                if (durum != Is.Indiriyor) return;
                Dolu(o);
                Mesaj(string.Format(Dil.Al("indiriliyor"), v, yuzde));
            }));
        });
        try
        {
            await Task.Run(() => Vise.Kur(surum, klasor, ilerleme, () => W.Dispatcher.Invoke(() =>
            {
                if (kapaninca.IsCancellationRequested) throw new OperationCanceledException();
                durum = Is.Kuruyor;
                Dolu(1);
                Mesaj(Dil.Al("kuruluyor"));
            }), kapaninca.Token));
        }
        catch (OperationCanceledException) { hata = ""; }
        catch (HttpRequestException) { hata = Dil.Al("inet"); }
        catch (Exception h) { hata = h.Message; }
        durum = Is.Bos;
        if (kapaninca.IsCancellationRequested) return false;
        Bul<Grid>("Ilerleme").Visibility = Visibility.Hidden;
        Yenile();
        Mesaj(hata == null ? string.Format(Dil.Al("vise_tamam"), v) : Dil.Al("vise_olmadi"));
        if (!string.IsNullOrEmpty(hata)) await Sor(() => Dil.Al("vise_olmadi"), () => hata, "tamam", null);
        return hata == null;
    }

    void Dolu(double oran)
    {
        RotayiSur(oran);
        Bul<Border>("IlerlemeDolu").Width = Math.Max(0, Math.Min(1, oran)) * Bul<Grid>("Ilerleme").ActualWidth;
    }

    // Oyun açıkken mod kurulmaz, güncellenmez ve kaldırılmaz. Açıksa söyler ve true döner.
    async Task<bool> OyunAcik(string klasor)
    {
        if (!Portlar.AcikMi(klasor)) return false;
        await Sor(() => Dil.Al("acik_b"), () => Dil.Al("acik_m"), "tamam", null);
        return true;
    }

    async Task ModKur()
    {
        var klasor = Klasor;
        if (klasor == null || await OyunAcik(klasor)) return;
        if (!Kurucu.ViseVarMi(klasor))
        {
            if (sonSurum != null && !SeciliPort.Kanca) { if (!await ViseOner(true)) return; }
            else if (!await Sor(() => Dil.Al("yok_b"), () => Dil.Al("yinede_m"), "yinede", "vazgec")) return;
        }
        var kurulu = Kurucu.KuruluSurum(klasor);
        if (kurulu != null && kurulu > Vise.SurumOku(Mod.Surum) &&
            !await Sor(() => Dil.Al("eskiye_b"), () => string.Format(Dil.Al("eskiye_m"), Vise.Yaz(kurulu), Mod.Surum), "mod_kur", "vazgec")) return;
        string yedek = null, hata = null;
        try { yedek = Kurucu.Kur(klasor); }
        catch (Exception h) { hata = h.Message; }
        if (hata == null && Rota.Hareketli)
        {
            // Kurulum bir andan kısa sürer; ok varışa ulaşsın diye sonuç biraz sonra gösterilir.
            durum = Is.Bitiyor;
            Yenile();
            await Task.Delay(900);
            durum = Is.Bos;
            if (kapaninca.IsCancellationRequested) return;
        }
        Yenile();
        if (hata != null)
        {
            await Sor(() => Dil.Al("mod_olmadi"), () => hata + "\n\n" + Dil.Al("acik_m"), "tamam", null);
            return;
        }
        Mesaj("");
        await Sor(() => string.Format(Dil.Al("mod_tamam"), Mod.Ad), () => Mod.Son + (yedek == null ? "" : "\n\n" + string.Format(Dil.Al("yedek"), Path.GetFileName(yedek))), "tamam", null);
    }

    async Task ModKaldir()
    {
        var klasor = Klasor;
        if (klasor == null || await OyunAcik(klasor) || !await Sor(() => string.Format(Dil.Al("kaldir_b"), Mod.Ad), () => Dil.Al("kaldir_m"), "kaldir", "vazgec")) return;
        string hata = null;
        try { Kurucu.Kaldir(klasor); }
        catch (Exception h) { hata = h.Message; }
        Yenile();
        Mesaj(hata == null ? string.Format(Dil.Al("kaldirildi"), Mod.Ad) : Dil.Al("kaldirilamadi"));
        if (hata != null) await Sor(() => Dil.Al("kaldirilamadi"), () => hata + "\n\n" + Dil.Al("acik_m"), "tamam", null);
    }
}

class Ilerleme : IProgress<double>
{
    readonly Action<double> bildir;
    public Ilerleme(Action<double> bildir) { this.bildir = bildir; }
    public void Report(double oran) { bildir(oran); }
}

static class Program
{
    public static List<Bulunan> PortBul()
    {
        Func<Environment.SpecialFolder, string> k = Environment.GetFolderPath;
        var kisisel = new[] { k(Environment.SpecialFolder.DesktopDirectory), Path.Combine(k(Environment.SpecialFolder.UserProfile), "Downloads"), k(Environment.SpecialFolder.MyDocuments) };
        return Portlar.Bul(k(Environment.SpecialFolder.LocalApplicationData), k(Environment.SpecialFolder.ApplicationData), kisisel, true, 6000);
    }

    [DllImport("kernel32.dll")]
    static extern bool SetDefaultDllDirectories(int yerler);

    // Sistem DLL'leri yalnızca System32'den yüklenir; programın yanına bırakılmış sahteleri yok sayılır.
    public static void DllKoru() { SetDefaultDllDirectories(0x800); }

    [STAThread]
    static void Main()
    {
        DllKoru();
        Dil.WindowsDili(System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName);
        var pencere = new Pencere(PortBul, Vise.SonSurum).W; // Application nesnesini de kurar
        Application.Current.Run(pencere);
    }
}
