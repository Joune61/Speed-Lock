// Minisign (Ed25519 + BLAKE2b) imzası doğrular. İndirilen VISE'ın gerçekten yapımcısından geldiğini kanıtlar.
using System;
using System.Linq;
using System.Numerics;
using System.Security.Cryptography;
using System.Text;

public static class Imza
{
    // VISE'ın resmî açık anahtarı (v1.2.0 sürüm notunda yayımlandı).
    public const string ViseAnahtari = "RWQoFIylBEuwfoV37G1wCAoikk04TaMTY/gDsJ5B3RpomEAVrfy+nsSL";

    // İmza geçerliyse içindeki güvenilir açıklamayı döndürür, değilse null.
    public static string Dogrula(byte[] veri, string minisig, string anahtar)
    {
        try
        {
            var satir = minisig.Replace("\r", "").Split('\n');
            const string onek = "trusted comment: ";
            if (satir.Length < 4 || !satir[2].StartsWith(onek, StringComparison.Ordinal)) return null;
            byte[] a = Convert.FromBase64String(anahtar), i = Convert.FromBase64String(satir[1]), genel = Convert.FromBase64String(satir[3]);
            if (a.Length != 42 || i.Length != 74 || genel.Length != 64) return null;
            if (a[0] != 'E' || a[1] != 'd' || i[0] != 'E' || i[1] != 'D') return null;
            for (int k = 2; k < 10; k++) if (a[k] != i[k]) return null;
            byte[] acik = a.Skip(10).ToArray(), imza = i.Skip(10).ToArray();
            var aciklama = satir[2].Substring(onek.Length);
            if (!Ed25519.Dogrula(Blake2b.Ozet(veri), imza, acik)) return null;
            return Ed25519.Dogrula(imza.Concat(Encoding.UTF8.GetBytes(aciklama)).ToArray(), genel, acik) ? aciklama : null;
        }
        catch (FormatException) { return null; }
    }
}

static class Ed25519
{
    static readonly BigInteger P = BigInteger.Pow(2, 255) - 19;
    static readonly BigInteger L = BigInteger.Pow(2, 252) + BigInteger.Parse("27742317777372353535851937790883648493");
    static readonly BigInteger D = Mod(-121665 * Ters(121666));
    static readonly BigInteger KokEksi1 = BigInteger.ModPow(2, (P - 1) / 4, P);
    static readonly Nokta B = Ac(Baytlar(Mod(4 * Ters(5))));

    struct Nokta { public BigInteger X, Y, Z, T; }

    static BigInteger Mod(BigInteger v) { v %= P; return v.Sign < 0 ? v + P : v; }
    static BigInteger Ters(BigInteger v) { return BigInteger.ModPow(v, P - 2, P); }
    static BigInteger Sayi(byte[] b) { var c = new byte[b.Length + 1]; Array.Copy(b, c, b.Length); return new BigInteger(c); }
    static byte[] Baytlar(BigInteger v) { var b = v.ToByteArray(); Array.Resize(ref b, 32); return b; }

    static Nokta Topla(Nokta p, Nokta q)
    {
        BigInteger a = Mod((p.Y - p.X) * (q.Y - q.X)), b = Mod((p.Y + p.X) * (q.Y + q.X)), c = Mod(2 * p.T * q.T * D), d = Mod(2 * p.Z * q.Z);
        BigInteger e = b - a, f = d - c, g = d + c, h = b + a;
        return new Nokta { X = Mod(e * f), Y = Mod(g * h), Z = Mod(f * g), T = Mod(e * h) };
    }

    static Nokta Carp(BigInteger s, Nokta p)
    {
        var r = new Nokta { X = 0, Y = 1, Z = 1, T = 0 };
        for (; s > 0; s >>= 1) { if (!s.IsEven) r = Topla(r, p); p = Topla(p, p); }
        return r;
    }

    static Nokta Ac(byte[] b)
    {
        var c = (byte[])b.Clone();
        bool tek = (c[31] & 0x80) != 0;
        c[31] &= 0x7f;
        var y = Sayi(c);
        if (y >= P) throw new FormatException();
        var x2 = Mod((y * y - 1) * Ters(Mod(D * y * y + 1)));
        var x = BigInteger.ModPow(x2, (P + 3) / 8, P);
        if (Mod(x * x - x2) != 0) x = Mod(x * KokEksi1);
        if (Mod(x * x - x2) != 0 || (x.IsZero && tek)) throw new FormatException();
        if (!x.IsEven != tek) x = P - x;
        return new Nokta { X = x, Y = y, Z = 1, T = Mod(x * y) };
    }

    static byte[] Kapat(Nokta p)
    {
        BigInteger z = Ters(p.Z), x = Mod(p.X * z);
        var b = Baytlar(Mod(p.Y * z));
        if (!x.IsEven) b[31] |= 0x80;
        return b;
    }

    public static bool Dogrula(byte[] ileti, byte[] imza, byte[] acik)
    {
        byte[] r = imza.Take(32).ToArray();
        var s = Sayi(imza.Skip(32).ToArray());
        if (s >= L) return false;
        var a = Ac(acik);
        a.X = Mod(-a.X);
        a.T = Mod(-a.T);
        BigInteger h;
        using (var sha = SHA512.Create()) h = Sayi(sha.ComputeHash(r.Concat(acik).Concat(ileti).ToArray())) % L;
        return Kapat(Topla(Carp(s, B), Carp(h, a))).SequenceEqual(r);
    }
}

static class Blake2b
{
    static readonly ulong[] IV = { 0x6a09e667f3bcc908, 0xbb67ae8584caa73b, 0x3c6ef372fe94f82b, 0xa54ff53a5f1d36f1, 0x510e527fade682d1, 0x9b05688c2b3e6c1f, 0x1f83d9abfb41bd6b, 0x5be0cd19137e2179 };
    static readonly string[] Sira = { "0123456789abcdef", "ea489fd61c02b753", "b8c052fdae367194", "7931dcbe265a40f8", "905724afe1bc683d",
        "2c6a0b834d75fe19", "c51fed4a0763928b", "db7ec13950f4862a", "6fe9b308c2d714a5", "a2847615fb9e3cd0" };

    static ulong Don(ulong v, int n) { return (v >> n) | (v << (64 - n)); }

    public static byte[] Ozet(byte[] veri)
    {
        var h = (ulong[])IV.Clone();
        h[0] ^= 0x01010000 ^ 64;
        int yer = 0;
        do
        {
            int n = Math.Min(128, veri.Length - yer);
            var blok = new byte[128];
            Array.Copy(veri, yer, blok, 0, n);
            yer += n;
            var m = new ulong[16];
            for (int i = 0; i < 16; i++) m[i] = BitConverter.ToUInt64(blok, i * 8);
            var v = new ulong[16];
            Array.Copy(h, v, 8);
            Array.Copy(IV, 0, v, 8, 8);
            v[12] ^= (ulong)yer;
            if (yer == veri.Length) v[14] = ~v[14];
            Action<int, int, int, int, ulong, ulong> g = (a, b, c, d, x, y) =>
            {
                v[a] += v[b] + x; v[d] = Don(v[d] ^ v[a], 32); v[c] += v[d]; v[b] = Don(v[b] ^ v[c], 24);
                v[a] += v[b] + y; v[d] = Don(v[d] ^ v[a], 16); v[c] += v[d]; v[b] = Don(v[b] ^ v[c], 63);
            };
            for (int tur = 0; tur < 12; tur++)
            {
                var s = Sira[tur % 10];
                Func<int, ulong> k = i => m[Convert.ToInt32(s[i].ToString(), 16)];
                g(0, 4, 8, 12, k(0), k(1)); g(1, 5, 9, 13, k(2), k(3)); g(2, 6, 10, 14, k(4), k(5)); g(3, 7, 11, 15, k(6), k(7));
                g(0, 5, 10, 15, k(8), k(9)); g(1, 6, 11, 12, k(10), k(11)); g(2, 7, 8, 13, k(12), k(13)); g(3, 4, 9, 14, k(14), k(15));
            }
            for (int i = 0; i < 8; i++) h[i] ^= v[i] ^ v[i + 8];
        } while (yer < veri.Length);
        return h.SelectMany(BitConverter.GetBytes).ToArray();
    }
}
