// VISE'ı resmî GitHub deposundan indirir, yapımcı imzasını ve özetini doğrular, VISE'ın kendi kurucusunu çalıştırır.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

public class ViseSurum
{
    public string Etiket;  // v1.1.0
    public Version No;
    public string Dosya;   // VISE-Runner-Bundle-1.1.0-windows-x64.zip
    public string Ozet;    // SHA-256
    public string Adres;
}

public class ViseHatasi : Exception
{
    public ViseHatasi(string metin) : base(metin) { }
}

public static class Vise
{
    public const string Depo = "https://github.com/letilav0/VISE";
    const long EnBuyuk = 300L * 1024 * 1024;

    static HttpClient Istemci(bool yonlendir)
    {
        ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
        var c = new HttpClient(new HttpClientHandler { AllowAutoRedirect = yonlendir });
        c.DefaultRequestHeaders.UserAgent.ParseAdd("Joune-Setup/" + Mod.Surum);
        return c;
    }

    public static Version SurumOku(string metin)
    {
        var e = Regex.Match(metin ?? "", @"^v?(\d+)\.(\d+)(?:\.(\d+))?(?:\.(\d+))?");
        if (!e.Success) return null;
        Func<int, int> al = i => e.Groups[i].Success ? int.Parse(e.Groups[i].Value) : 0;
        try { return new Version(al(1), al(2), al(3), al(4)); }
        catch (OverflowException) { return null; }
    }

    public static string Yaz(Version v)
    {
        return v == null ? "?" : v.Revision > 0 ? v.ToString(4) : v.ToString(3);
    }

    // github.com/.../releases/tag/v1.1.0 -> v1.1.0. Adres başka bir depoyu gösteriyorsa kabul edilmez.
    public static string EtiketBul(string adres)
    {
        var e = Regex.Match(adres ?? "", "^" + Regex.Escape(Depo) + @"/releases/tag/([\w.\-]+)$", RegexOptions.IgnoreCase);
        return e.Success ? e.Groups[1].Value : null;
    }

    // Özet listesinin imzasını VISE'ın açık anahtarıyla denetler; imza bu sürüme ait değilse reddeder.
    public static ViseSurum Sec(string etiket, byte[] ozetler, string imza)
    {
        if (Imza.Dogrula(ozetler, imza, Imza.ViseAnahtari) != "VISE release " + etiket) throw new ViseHatasi(Dil.Al("h_imza"));
        return OzetlerdenBul(etiket, Encoding.UTF8.GetString(ozetler));
    }

    public static ViseSurum OzetlerdenBul(string etiket, string ozetler)
    {
        var e = Regex.Match(ozetler ?? "", @"^([0-9a-fA-F]{64})\s+\*?(VISE-Runner-Bundle-[\w.\-]+-windows-x64\.zip)\s*$", RegexOptions.Multiline);
        var no = SurumOku(etiket);
        if (!e.Success || no == null) return null;
        return new ViseSurum
        {
            Etiket = etiket, No = no, Dosya = e.Groups[2].Value, Ozet = e.Groups[1].Value.ToLowerInvariant(),
            Adres = Depo + "/releases/download/" + etiket + "/" + e.Groups[2].Value
        };
    }

    // Deponun en son yayımlanmış sürümü (deneme sürümleri sayılmaz).
    public static async Task<ViseSurum> SonSurum(CancellationToken iptal)
    {
        using (var sure = CancellationTokenSource.CreateLinkedTokenSource(iptal))
        {
            sure.CancelAfter(TimeSpan.FromSeconds(20));
            string etiket;
            using (var c = Istemci(false))
            using (var y = await c.GetAsync(Depo + "/releases/latest", HttpCompletionOption.ResponseHeadersRead, sure.Token).ConfigureAwait(false))
                etiket = EtiketBul(y.Headers.Location == null ? null : y.Headers.Location.ToString());
            if (etiket == null) throw new ViseHatasi(Dil.Al("h_paket"));
            using (var c = Istemci(true))
            {
                c.MaxResponseContentBufferSize = 256 * 1024;
                var kok = Depo + "/releases/download/" + etiket + "/SHA256SUMS.txt";
                var ozetler = await c.GetByteArrayAsync(kok).ConfigureAwait(false);
                var surum = Sec(etiket, ozetler, Encoding.UTF8.GetString(await c.GetByteArrayAsync(kok + ".minisig").ConfigureAwait(false)));
                if (surum == null) throw new ViseHatasi(Dil.Al("h_paket"));
                return surum;
            }
        }
    }

    public static string OzetAl(string dosya)
    {
        using (var sha = SHA256.Create())
        using (var f = File.OpenRead(dosya))
            return BitConverter.ToString(sha.ComputeHash(f)).Replace("-", "").ToLowerInvariant();
    }

    public static async Task Indir(ViseSurum surum, string hedef, IProgress<double> ilerleme, CancellationToken iptal)
    {
        using (var c = Istemci(true))
        {
            c.Timeout = Timeout.InfiniteTimeSpan;
            using (var y = await c.GetAsync(surum.Adres, HttpCompletionOption.ResponseHeadersRead, iptal).ConfigureAwait(false))
            {
                y.EnsureSuccessStatusCode();
                long toplam = y.Content.Headers.ContentLength ?? 0, okunan = 0;
                if (toplam > EnBuyuk) throw new ViseHatasi(Dil.Al("h_paket"));
                using (var g = await y.Content.ReadAsStreamAsync().ConfigureAwait(false))
                using (var f = File.Create(hedef))
                {
                    var tampon = new byte[81920];
                    while (true)
                    {
                        // Bağlantı 30 saniye boyunca hiç veri vermezse vazgeçilir.
                        var oku = g.ReadAsync(tampon, 0, tampon.Length, iptal);
                        if (await Task.WhenAny(oku, Task.Delay(30000, iptal)).ConfigureAwait(false) != oku)
                        {
                            iptal.ThrowIfCancellationRequested();
                            throw new ViseHatasi(Dil.Al("inet"));
                        }
                        int n = await oku.ConfigureAwait(false);
                        if (n == 0) break;
                        await f.WriteAsync(tampon, 0, n, iptal).ConfigureAwait(false);
                        okunan += n;
                        if (okunan > EnBuyuk) throw new ViseHatasi(Dil.Al("h_paket"));
                        if (toplam > 0) ilerleme.Report((double)okunan / toplam);
                    }
                }
            }
        }
        Dogrula(hedef, surum.Ozet);
    }

    public static void Dogrula(string dosya, string ozet)
    {
        if (OzetAl(dosya) != ozet)
            throw new ViseHatasi(Dil.Al("h_ozet"));
    }

    // Paketi açar ve kurucunun yolunu döndürür. Klasör dışına çıkan dosya adı kabul edilmez.
    public static string Ac(string zip, string klasor)
    {
        var kok = Path.GetFullPath(klasor).TrimEnd('\\') + "\\";
        string kurucu = null;
        using (var arsiv = ZipFile.OpenRead(zip))
            foreach (var oge in arsiv.Entries)
            {
                var yol = Path.GetFullPath(Path.Combine(kok, oge.FullName));
                if (!yol.StartsWith(kok, StringComparison.OrdinalIgnoreCase)) throw new ViseHatasi(Dil.Al("h_paket"));
                if (oge.FullName.EndsWith("/") || oge.FullName.EndsWith("\\")) { Directory.CreateDirectory(yol); continue; }
                Directory.CreateDirectory(Path.GetDirectoryName(yol));
                oge.ExtractToFile(yol, false);
                if (Path.GetFileName(yol).Equals("Install-VISE.cmd", StringComparison.OrdinalIgnoreCase)) kurucu = yol;
            }
        if (kurucu == null) throw new ViseHatasi(Dil.Al("h_paket"));
        return kurucu;
    }

    // Oyuncunun daha önce seçtiği menü korunur; yoksa VISE'ın kendi menüsü kurulur.
    public static string MenuSecimi(string klasor)
    {
        try
        {
            var e = Regex.Match(File.ReadAllText(Path.Combine(klasor, ".vise-install-manifest.json")), "\"trainer_menu\"\\s*:\\s*\"(vise|kerosene|kerosene-only|none)\"");
            if (e.Success) return e.Groups[1].Value;
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
        return "vise";
    }

    static JavaScriptSerializer Json() { return new JavaScriptSerializer { MaxJsonLength = 64 * 1024 * 1024 }; }

    // VISE güncellenirken kendi dil dosyalarının üzerine yazar. Oyuncunun değiştirdiği dil dosyaları önceden okunur.
    public static Dictionary<string, byte[]> OzelDiller(string klasor)
    {
        var ozel = new Dictionary<string, byte[]>();
        var diller = Path.Combine(klasor, "plugins", "locales");
        if (!Directory.Exists(diller)) return ozel;
        var kayit = Path.Combine(klasor, ".vise-install-manifest.json");
        string bilinen = File.Exists(kayit) ? File.ReadAllText(kayit) : "";
        foreach (var dosya in Directory.GetFiles(diller, "*.json"))
            if (bilinen.IndexOf(OzetAl(dosya), StringComparison.OrdinalIgnoreCase) < 0) ozel[dosya] = File.ReadAllBytes(dosya);
        return ozel;
    }

    // Değişen dil dosyasının eskisi yedeklenir, yeni dosyada bulunmayan çeviriler sonuna eklenir.
    public static void DilleriGeriKat(Dictionary<string, byte[]> ozel)
    {
        foreach (var oge in ozel)
            try
            {
                var yeni = File.Exists(oge.Key) ? File.ReadAllText(oge.Key, Encoding.UTF8) : null;
                var eski = new StreamReader(new MemoryStream(oge.Value), Encoding.UTF8).ReadToEnd();
                if (yeni == eski) continue;
                File.WriteAllBytes(Kurucu.YedekAdi(oge.Key), oge.Value);
                if (yeni == null) { File.WriteAllBytes(oge.Key, oge.Value); continue; }
                var json = Json();
                var resmi = json.Deserialize<Dictionary<string, object>>(yeni);
                var ek = new StringBuilder();
                foreach (var c in json.Deserialize<Dictionary<string, object>>(eski))
                    if (c.Value is string && !resmi.ContainsKey(c.Key))
                        ek.Append(resmi.Count + ek.Length > 0 ? ",\n  " : "\n  ").Append(json.Serialize(c.Key)).Append(": ").Append(json.Serialize(c.Value));
                if (ek.Length == 0) continue;
                var sonuc = yeni.Substring(0, yeni.LastIndexOf('}')).TrimEnd() + ek + "\n}\n";
                json.Deserialize<Dictionary<string, object>>(sonuc); // bozuksa yazılmaz
                File.WriteAllText(oge.Key, sonuc, new UTF8Encoding(false));
            }
            catch (Exception) { /* çeviri birleştirilemezse VISE yine çalışır; oyuncunun dosyası yedekte durur */ }
    }

    // VISE'ın resmî sessiz kurulumu: Install-VISE.cmd /install "<klasör>"
    public static void KurucuyuCalistir(string kurucu, string klasor)
    {
        var bilgi = new ProcessStartInfo(Path.Combine(Environment.SystemDirectory, "cmd.exe"),
            "/d /v:off /s /c \"\"%JOUNE_KURUCU%\" /install \"%JOUNE_HEDEF%\"\"")
        {
            UseShellExecute = false, CreateNoWindow = true, WorkingDirectory = Path.GetDirectoryName(kurucu),
            RedirectStandardOutput = true, RedirectStandardError = true, RedirectStandardInput = true
        };
        // Yollar ortam değişkeniyle geçer: klasör adındaki % ya da & komut sayılmaz.
        bilgi.EnvironmentVariables["JOUNE_KURUCU"] = kurucu;
        bilgi.EnvironmentVariables["JOUNE_HEDEF"] = klasor.TrimEnd('\\');
        bilgi.EnvironmentVariables["VISE_MENU"] = MenuSecimi(klasor);
        var cikti = new StringBuilder();
        DataReceivedEventHandler yaz = (s, e) => { if (e.Data != null) lock (cikti) cikti.AppendLine(e.Data); };
        using (var p = new Process { StartInfo = bilgi })
        {
            p.OutputDataReceived += yaz;
            p.ErrorDataReceived += yaz;
            p.Start();
            p.StandardInput.Close();
            p.BeginOutputReadLine();
            p.BeginErrorReadLine();
            if (!p.WaitForExit(10 * 60 * 1000)) throw new ViseHatasi(string.Format(Dil.Al("h_kod"), "10 min"));
            p.WaitForExit();
            if (p.ExitCode == 0) return;
            if (p.ExitCode == 3) throw new ViseHatasi(Dil.Al("acik_m"));
            string son;
            lock (cikti) son = cikti.ToString().Trim();
            if (son.Length > 400) son = "..." + son.Substring(son.Length - 400);
            throw new ViseHatasi(string.Format(Dil.Al("h_kod"), p.ExitCode) + "\n\n" + son);
        }
    }

    // İndir, doğrula, aç, kur, sonucu kontrol et. kuruluyor(): artık yarıda kesilmemesi gereken an.
    public static async Task Kur(ViseSurum surum, string klasor, IProgress<double> ilerleme, Action kuruluyor, CancellationToken iptal)
    {
        var port = Portlar.Tani(klasor);
        if (port == null || port.Kanca) throw new ViseHatasi(Dil.Al("yanlis"));
        var gecici = Path.Combine(Path.GetTempPath(), "Joune-" + Guid.NewGuid().ToString("N").Substring(0, 8));
        Directory.CreateDirectory(gecici);
        try
        {
            var zip = Path.Combine(gecici, "vise.zip");
            await Indir(surum, zip, ilerleme, iptal).ConfigureAwait(false);
            var kurucu = Ac(zip, Path.Combine(gecici, "p"));
            iptal.ThrowIfCancellationRequested();
            kuruluyor();
            var diller = OzelDiller(klasor);
            KurucuyuCalistir(kurucu, klasor);
            DilleriGeriKat(diller);
        }
        finally
        {
            try { Directory.Delete(gecici, true); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
        if (!Kurucu.ViseVarMi(klasor)) throw new ViseHatasi(Dil.Al("h_sonuc"));
        if (Kurucu.ViseSurumu(klasor) != surum.No) throw new ViseHatasi(Dil.Al("h_sonuc"));
    }
}
