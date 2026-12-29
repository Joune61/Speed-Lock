// Desteklenen GTA VI portlarını tanır ve bilgisayarda kurulu olanları bulur. Hiçbir portu indirmez ya da değiştirmez.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;

public class Port
{
    public string Ad;
    public string[] Exe;     // portun program adları
    public string[] Ipucu;   // doluysa klasör yolunda bunlardan biri de geçmeli
    public bool Kanca;       // VISE'ı kendi klasöründe "script hook" olarak yükleyenler
}

public class Bulunan
{
    public Port Port;
    public string Klasor;
}

public static class Portlar
{
    const string KancaDosyasi = "vise_kelvaroq_hook.dll";

    static Port P(string ad, string exe, string ipucu)
    {
        return new Port { Ad = ad, Exe = exe.Split(' '), Ipucu = ipucu == null ? null : ipucu.Split(' ') };
    }

    public static readonly Port Kelvaroq = new Port { Ad = "Kelvaroq / Coroq", Exe = new[] { KancaDosyasi }, Kanca = true };
    public static readonly Port Diger = new Port { Ad = null, Exe = ("larp*.exe aura*.exe scarlett*.exe thanos*.exe kittygasm*.exe dilih*.exe sousa*.exe oceandrive*.exe " +
        "inevitable*.exe bandaid.exe ctavi.exe fatality.exe flint-vi*.exe el1xr*.exe " +
        "kovak.exe leonida.exe pengvin*.exe port.exe port-gellhorn.exe ravana.exe sixmoon.exe vivid.exe xcl.exe whiskey.exe vice-tay.exe vesper*.exe ditto.exe " +
        "xmem.exe xmem-win.exe vice.exe vibox.exe vibox-*.exe dagorhir*.exe off-record.exe ghostx-engine.exe shadder-v10-engine.exe jhx.exe " +
        "legend-fac.exe viking-engine.exe sludgemu.exe jbox.exe").Split(' ') };

    // Sıra önemlidir: ilk uyan port seçilir, bu yüzden özel olanlar önce gelir.
    static readonly Port[] Tanima =
    {
        P("VODKA-RDNA", "vodka*.exe", "rdna"),
        P("Anachronic", "anachronic*.exe", null),
        P("Anachronic", "vodka*.exe", "anachronic"),
        P("Vodka Continued", "vodka-continued*.exe", null),
        P("VODKA", "vodka*.exe", null),
        P("Tequila", "tequila*.exe", null),
        P("Larp More Better", "lmb*.exe larpmorebetter*.exe", null),
        P("Larp More Better", "larp*.exe", "larpmorebetter larp-more-better lmb"),
        P("GIMZZY", "gimzzy*.exe gimmzy*.exe", null),
        P("GIMZZY", "larp*.exe", "gimzzy gimmzy"),
        P("Larp-AMD", "larp*.exe", "larp-amd"),
        P("LarpSandwich", "larpsandwich*.exe", null),
        P("LarpSandwich", "hustler*.exe", "larpsandwich"),
        P("LarpCity / CNF-Larp", "larp*.exe cnf*.exe", null),
        P("VIctory-Bogdy", "victory*.exe", "bogdy"),
        P("ReVIctory", "revictory*.exe", null),
        P("VIctory", "victory*.exe nvictory*.exe", null),
        P("Darner", "darner*.exe", null),
        P("FoxHound", "foxhound.exe", null),
        P("MiniXS", "minixs*.exe minivi*.exe", null),
        P("Leila", "leila.exe", null),
        P("Clancy", "clancy.exe", null),
        P("Suspect Classic", "suspect-classic*.exe", null),
        P("JustCity", "justcity.exe", null),
        P("DarlingLucia", "darlinglucia.exe", null),
        P("Project ReVIve", "revive-runtime.exe", null),
        P("yotikz", "yotikz.exe yotikz-*.exe", null),
        P("VCRR", "vcrr*.exe", null),
        P("Kestrel-Next", "kestrel-next.exe", null),
        P("Palmline", "palmline.exe", null),
        P("jaxe", "jaxe*.exe", null),
        P("Hustler / CoinTosser", "hustler*.exe cointosser*.exe fidelity-hustler*.exe", null),
        Diger
    };

    // Listede gösterilen sıra: en yaygın olanlar önce.
    static readonly string[] Sira = { "VODKA", "Vodka Continued", "Larp More Better", "Tequila", "LarpCity / CNF-Larp", "Leila", "Clancy", "Darner", "VIctory", "VIctory-Bogdy", "ReVIctory",
        "Suspect Classic", "JustCity", "yotikz", "Project ReVIve", "DarlingLucia", "VCRR", "Kestrel-Next", "VODKA-RDNA", "Anachronic", "Larp-AMD", "GIMZZY", "LarpSandwich", "Hustler / CoinTosser", "jaxe",
        "FoxHound", "MiniXS", "Palmline" };

    // Portun yanında duran ama portun kendisi olmayan programlar.
    static readonly string[] PortDegil = ("*-test *_test *-debug *_debug *-bench *_bench *setup* *install* unins* *crash* *updat* *launcher* *helper* vc_redist* build-script-* game_* gta6 gtavi " +
        "ignition xsemu revive larpgpufixer shadermaker* packtool* dxc cargo rustc *trainer* probe larp-pack sixm-server* buildengine* play-series-* play-ps5-* quicksilver* " +
        "tequila-native* larp-convert larp-baker larp-shader-baker darner-native make-pack kelvaroq* coroq*").Split(' ');

    // bin önce gelir: bazı portların (GIMZZY, LarpSandwich, yotikz) ana klasöründeki aynı adlı program yalnızca başlatıcıdır, oyunu bin içindeki çalıştırır.
    static readonly string[] AltKlasorler = { "bin", "", "engine", "runtime", "release", "dist", "app", "game", "runner", @"runtime\bin", @"larp\bin", @"vcrr\bin", @"vodka\bin", @"target\release", @"target\dist",
        @"target\x86_64-pc-windows-msvc\release" };

    public static List<Port> Liste()
    {
        var liste = new List<Port>();
        foreach (var ad in Sira) liste.Add(Array.Find(Tanima, p => p.Ad == ad));
        liste.Add(Kelvaroq);
        liste.Add(Diger);
        return liste;
    }

    static bool Uyar(string ad, string desen)
    {
        return Regex.IsMatch(ad, "^" + Regex.Escape(desen).Replace("\\*", ".*") + "$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    }

    static bool Uyar(string ad, string[] desenler) { return Array.Exists(desenler, d => Uyar(ad, d)); }

    static bool ProgramMi(string dosya) { return !Uyar(Path.GetFileNameWithoutExtension(dosya), PortDegil); }

    // Klasörün kendisinde bir port varsa hangisi olduğunu döndürür, yoksa null.
    public static Port Tani(string klasor)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(klasor) || !Path.IsPathRooted(klasor) || !Directory.Exists(klasor)) return null;
            if (File.Exists(Path.Combine(klasor, KancaDosyasi))) return Kelvaroq;
            var exeler = new List<string>();
            foreach (var f in Directory.GetFiles(klasor, "*.exe")) if (ProgramMi(f)) exeler.Add(Path.GetFileName(f));
            if (exeler.Count == 0) return null;
            var yol = klasor.ToLowerInvariant();
            foreach (var p in Tanima)
                if (exeler.Exists(e => Uyar(e, p.Exe)) && (p.Ipucu == null || Array.Exists(p.Ipucu, i => yol.Contains(i))))
                    return Array.Find(Tanima, t => t.Ad == p.Ad);
            return null;
        }
        catch (Exception) { return null; /* okunamayan klasör port sayılmaz */ }
    }

    // Seçilen klasörde ya da bilinen alt klasörlerinde (bin, target\release...) portu bulur.
    public static Bulunan Coz(string klasor)
    {
        if (string.IsNullOrWhiteSpace(klasor)) return null;
        foreach (var alt in AltKlasorler)
        {
            string yol;
            try { yol = Path.GetFullPath(Path.Combine(klasor, alt)); }
            catch (Exception) { return null; }
            var p = Tani(yol);
            if (p != null) return new Bulunan { Port = p, Klasor = yol.Length > 3 ? yol.TrimEnd('\\') : yol };
        }
        return null;
    }

    public static bool AcikMi(string klasor)
    {
        foreach (var s in Process.GetProcesses())
            using (s)
            {
                if (!ProgramMi(s.ProcessName + ".exe") || !Array.Exists(Tanima, p => Uyar(s.ProcessName + ".exe", p.Exe))) continue;
                try { if (string.Equals(Path.GetDirectoryName(s.MainModule.FileName), klasor.TrimEnd('\\'), StringComparison.OrdinalIgnoreCase)) return true; }
                catch (Exception) { /* yolu okunamayan süreç başka bir programdır; VISE'ın kurucusu da ayrıca denetler */ }
            }
        return false;
    }

    static readonly string[] Atla = ("Microsoft Packages Temp Google Mozilla NVIDIA npm-cache pip JetBrains CrashDumps D3DSCache ConnectedDevicesPlatform Comms Windows ProgramData $Recycle.Bin " +
        "node_modules Users Windows.old PerfLogs Recovery WindowsApps deps incremental cache").Split(' ');
    static readonly string[] Umut = ("*larp* *vodka* *tequila* *gimzzy* *gimmzy* *ignition* *americas* *cnf* *launcher* *runner* *gta* *vise* *victory* *kelvaroq* *coroq* *xsemu* *leonida* *lmb* " +
        "*darner* *foxhound* *minixs* revive* *leila* *clancy* *justcity* *darling* *yotikz* *vcrr* *kestrel* *palmline* *anachronic* *hustler* *fidelity* *cointosser* *sandwich* *jaxe* project* builds runners sources versions ports games target bin").Split(' ');

    // Alt klasörleri gezer; adı bir portu andıran klasörlerde daha derine iner. Süre dolunca durur.
    static void Gez(string kok, int derinlik, Action<string> ekle, Stopwatch saat, int sonMs)
    {
        if (string.IsNullOrEmpty(kok) || !Directory.Exists(kok)) return;
        var sira = new Queue<Tuple<string, int>>();
        sira.Enqueue(Tuple.Create(kok, derinlik));
        while (sira.Count > 0 && saat.ElapsedMilliseconds < sonMs)
        {
            var o = sira.Dequeue();
            if (Tani(o.Item1) != null) ekle(o.Item1);
            if (o.Item2 <= 0) continue;
            string[] altlar;
            try { altlar = Directory.GetDirectories(o.Item1); }
            catch (Exception) { continue; }
            foreach (var a in altlar)
            {
                var ad = Path.GetFileName(a);
                if (ad.StartsWith(".") || Array.Exists(Atla, x => x.Equals(ad, StringComparison.OrdinalIgnoreCase))) continue;
                sira.Enqueue(Tuple.Create(a, Uyar(ad, Umut) ? Math.Max(o.Item2 - 1, 2) : o.Item2 - 1));
            }
        }
    }

    // JSON içindeki bütün metinleri toplar.
    static void Metinler(object o, List<string> liste)
    {
        var sozluk = o as IDictionary;
        if (sozluk != null) { foreach (var v in sozluk.Values) Metinler(v, liste); return; }
        if (o is string) { liste.Add((string)o); return; }
        var dizi = o as IEnumerable;
        if (dizi != null) foreach (var v in dizi) Metinler(v, liste);
    }

    static List<string> AyarMetinleri(string dosya)
    {
        var liste = new List<string>();
        try { if (File.Exists(dosya)) Metinler(new JavaScriptSerializer { MaxJsonLength = 32 * 1024 * 1024 }.DeserializeObject(File.ReadAllText(dosya)), liste); }
        catch (Exception) { /* ayar okunamazsa öteki yerlere bakılır */ }
        return liste;
    }

    // Bilgisayardaki portlar. Önce başlatıcıların kendi ayarlarına, sonra alışılmış klasörlere bakar.
    public static List<Bulunan> Bul(string yerel, string gezici, string[] kisisel, bool suruculer, int enCokMs)
    {
        var bulunan = new List<Bulunan>();
        var gorulen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var saat = Stopwatch.StartNew();
        Action<string> ekle = yol =>
        {
            var b = Coz(yol);
            if (b != null && gorulen.Add(b.Klasor)) bulunan.Add(b);
        };

        foreach (var ayar in new[] { Path.Combine(gezici, "app.skuza.vodka"), Path.Combine(yerel, "VODKA"), Path.Combine(gezici, "app.tequila.launcher"), Path.Combine(yerel, "app.tequila.launcher") })
            foreach (var m in AyarMetinleri(Path.Combine(ayar, "launcher-config.json")))
                if (m.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) && File.Exists(m)) ekle(Path.GetDirectoryName(m));
        foreach (var ad in new[] { "Kelvaroq", "Coroq" })
        {
            var ayar = Path.Combine(gezici, ad, "settings");
            var dosyalar = new List<string>();
            if (File.Exists(ayar)) dosyalar.Add(ayar);
            else if (Directory.Exists(ayar)) try { dosyalar.AddRange(Directory.GetFiles(ayar)); } catch (Exception) { }
            foreach (var d in dosyalar)
                try
                {
                    foreach (Match e in Regex.Matches(File.ReadAllText(d), @"[A-Za-z]:[\\/][^""\r\n<>|]*?" + Regex.Escape(KancaDosyasi)))
                        ekle(Path.GetDirectoryName(e.Value.Replace(@"\\", @"\").Replace('/', '\\')));
                }
                catch (Exception) { }
        }
        foreach (var m in AyarMetinleri(Path.Combine(yerel, "AmericasLauncher", "config.json")))
            if (m.Length > 3 && m[1] == ':' && Directory.Exists(m)) ekle(m);
        foreach (var ad in new[] { "VODKA", "app.tequila.launcher", "tequila-n", "minixs", "CNF-Larp", "CNF-Larp-Community", "CNF-Larp-AMD", @"Programs\ReVIve" }) ekle(Path.Combine(yerel, ad));
        Gez(Path.Combine(yerel, "VIctoryBogdy", "launcher", "versions"), 1, ekle, saat, enCokMs);
        Gez(Path.Combine(yerel, "AmericasLauncher", "sources"), 4, ekle, saat, enCokMs);
        Gez(Path.Combine(yerel, "Leila"), 3, ekle, saat, enCokMs / 3);
        Gez(Path.Combine(yerel, "Suspect"), 3, ekle, saat, enCokMs / 3);
        Gez(yerel, 1, ekle, saat, enCokMs / 3);
        Gez(Path.Combine(yerel, "Programs"), 1, ekle, saat, enCokMs / 3);
        foreach (var k in kisisel) Gez(k, 2, ekle, saat, enCokMs * 2 / 3);
        if (suruculer)
            foreach (var s in DriveInfo.GetDrives())
                if (s.DriveType == DriveType.Fixed && s.IsReady) Gez(s.RootDirectory.FullName, 2, ekle, saat, enCokMs);
        return bulunan;
    }
}
