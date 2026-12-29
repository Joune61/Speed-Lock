// Kurulan modun bilgileri. Derlenirken programa gömülen mod.json dosyasından okunur; bu klasörde moda özel başka bir şey yoktur.
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using System.Web.Script.Serialization;

public static class Mod
{
    static readonly Dictionary<string, object> bilgi = Oku();

    public static readonly string Ad = (string)bilgi["ad"], Surum = (string)bilgi["surum"];
    // Modun betiği, örneğin scripts/Speed_Lock.luau. Ses klasörü ve ayar dosyası da aynı adı taşır.
    public static readonly string Ana = (string)bilgi["ana"], Dosya = Path.GetFileNameWithoutExtension(Ana);

    public static string Alt { get { return Metin("alt"); } }
    public static string Son { get { return Metin("son"); } }

    static Dictionary<string, object> Oku()
    {
        using (var s = Assembly.GetExecutingAssembly().GetManifestResourceStream("mod.json"))
        using (var o = new StreamReader(s, Encoding.UTF8))
            return new JavaScriptSerializer().Deserialize<Dictionary<string, object>>(o.ReadToEnd());
    }

    // Seçili dilde yazılmamışsa İngilizcesi.
    static string Metin(string ad)
    {
        var diller = (Dictionary<string, object>)bilgi[ad];
        object m;
        return (string)(diller.TryGetValue(Dil.Kodlar[Dil.Secili], out m) ? m : diller["en"]);
    }
}
