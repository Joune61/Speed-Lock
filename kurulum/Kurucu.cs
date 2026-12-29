// Modun dosyalarını portun klasörüne kurar ve kaldırır.
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;

public static class Kurucu
{
    const string Onek = "scripts/";

    // Uygulamanın içinde taşınan dosyalar: "scripts/..." -> aynı göreli yol
    public static List<string> Dosyalar()
    {
        var liste = new List<string>();
        foreach (var ad in Assembly.GetExecutingAssembly().GetManifestResourceNames())
            if (ad.StartsWith(Onek, StringComparison.Ordinal)) liste.Add(ad);
        liste.Sort(StringComparer.Ordinal);
        return liste;
    }

    static byte[] Oku(string ad)
    {
        using (var kaynak = Assembly.GetExecutingAssembly().GetManifestResourceStream(ad))
        using (var bellek = new MemoryStream())
        {
            kaynak.CopyTo(bellek);
            return bellek.ToArray();
        }
    }

    static string Yol(string klasor, string ad)
    {
        return Path.Combine(klasor, ad.Replace('/', Path.DirectorySeparatorChar));
    }

    public static string YedekAdi(string yol)
    {
        var yedek = yol + ".yedek";
        for (int i = 2; File.Exists(yedek); i++) yedek = yol + ".yedek" + i;
        return yedek;
    }

    static bool Ayni(string yol, byte[] veri)
    {
        var eski = File.ReadAllBytes(yol);
        if (eski.Length != veri.Length) return false;
        for (int i = 0; i < veri.Length; i++) if (eski[i] != veri[i]) return false;
        return true;
    }

    public static bool ViseVarMi(string klasor)
    {
        return File.Exists(Path.Combine(klasor, "vise_core.dll")) &&
            File.Exists(Path.Combine(klasor, "plugins", "vise-luau.asi"));
    }

    // Kurulu VISE'ın sürümü. Okunamazsa null döner.
    public static Version ViseSurumu(string klasor)
    {
        try
        {
            var e = Regex.Match(File.ReadAllText(Path.Combine(klasor, "vise-bundle.json")), "\"version\"\\s*:\\s*\"([^\"]+)\"");
            return e.Success ? Vise.SurumOku(e.Groups[1].Value) : null;
        }
        catch (IOException) { return null; }
        catch (UnauthorizedAccessException) { return null; }
    }

    static string BetikYolu(string klasor) { return Yol(klasor, Mod.Ana); }

    // Modun VISE deposundaki ayarı. Kurulumda dokunulmaz, kaldırınca silinir.
    static string AyarYolu(string klasor) { return Path.Combine(klasor, "scripts", ".data", Mod.Dosya + ".json"); }

    public static bool KuruluMu(string klasor) { return File.Exists(BetikYolu(klasor)); }

    // Kurulu modun sürümü: betiğin ilk satırındaki ilk numara, örneğin "-- Speed Lock 1.0.0 - ...". Okunamazsa null.
    public static Version KuruluSurum(string klasor)
    {
        try
        {
            using (var o = new StreamReader(BetikYolu(klasor)))
            {
                var e = Regex.Match(o.ReadLine() ?? "", @"^--\D*(\d+\.\d+\.\d+)");
                return e.Success ? Vise.SurumOku(e.Groups[1].Value) : null;
            }
        }
        catch (IOException) { return null; }
        catch (UnauthorizedAccessException) { return null; }
    }

    static void Denetle(string klasor)
    {
        if (Portlar.Tani(klasor) == null) throw new InvalidOperationException(Dil.Al("yanlis"));
        if (Portlar.AcikMi(klasor)) throw new InvalidOperationException(Dil.Al("acik_b"));
    }

    // Modun kendi ses klasöründe önceki sürümlerden kalan sesler.
    static List<string> EskiSesler(string klasor)
    {
        var eski = new List<string>();
        var kok = Path.Combine(klasor, "scripts", Mod.Dosya);
        if (!Directory.Exists(kok)) return eski;
        var yeni = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var ad in Dosyalar()) yeni.Add(Yol(klasor, ad));
        foreach (var f in Directory.GetFiles(kok, "*", SearchOption.AllDirectories))
            if (!yeni.Contains(f) && (f.EndsWith(".wav", StringComparison.OrdinalIgnoreCase) || f.EndsWith(".opus", StringComparison.OrdinalIgnoreCase))) eski.Add(f);
        return eski;
    }

    // VISE menüsünden kapatılmış kopya; yanında yenisi dururken iki kez yüklenmesin.
    static string KapaliKopya(string klasor) { return Path.Combine(klasor, "scripts", ".disabled", Mod.Dosya + ".luau"); }

    // Dosyaları yazar. Değiştirilmiş eski betik varsa yedeğini alır ve yedeğin adını döndürür (yoksa null).
    public static string Kur(string klasor)
    {
        Denetle(klasor);
        string yedek = null;
        foreach (var ad in Dosyalar())
        {
            var hedef = Yol(klasor, ad);
            var veri = Oku(ad);
            Directory.CreateDirectory(Path.GetDirectoryName(hedef));
            if (File.Exists(hedef))
            {
                if (Ayni(hedef, veri)) continue;
                if (hedef.EndsWith(".luau", StringComparison.OrdinalIgnoreCase))
                {
                    yedek = YedekAdi(hedef);
                    File.Copy(hedef, yedek);
                }
            }
            File.WriteAllBytes(hedef, veri);
        }
        foreach (var ad in Dosyalar())
            if (!Ayni(Yol(klasor, ad), Oku(ad))) throw new IOException(string.Format(Dil.Al("yazilamadi"), ad));
        foreach (var f in EskiSesler(klasor)) File.Delete(f);
        if (File.Exists(KapaliKopya(klasor))) File.Delete(KapaliKopya(klasor));
        return yedek;
    }

    // Yalnızca bu modun dosyalarını siler. Ses klasörü başka dosya içeriyorsa yerinde kalır.
    public static int Kaldir(string klasor)
    {
        Denetle(klasor);
        int silinen = 0;
        foreach (var ad in Dosyalar())
        {
            var hedef = Yol(klasor, ad);
            if (File.Exists(hedef)) { File.Delete(hedef); silinen++; }
        }
        foreach (var f in EskiSesler(klasor)) { File.Delete(f); silinen++; }
        foreach (var f in new[] { KapaliKopya(klasor), AyarYolu(klasor) }) if (File.Exists(f)) { File.Delete(f); silinen++; }
        BosKlasoruSil(Path.Combine(klasor, "scripts", Mod.Dosya));
        return silinen;
    }

    static void BosKlasoruSil(string klasor)
    {
        if (!Directory.Exists(klasor)) return;
        foreach (var alt in Directory.GetDirectories(klasor)) BosKlasoruSil(alt);
        if (Directory.GetFileSystemEntries(klasor).Length == 0) Directory.Delete(klasor);
    }
}
