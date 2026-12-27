using UnityEngine;

namespace BenzinIstasyonu
{
    /// <summary>
    /// Kozmetik listeleri, fiyatları ve kayıtları. İlk seçenek herkeste vardır.
    /// Modeller KarakterGorunumu'nda aynı sırayla durur.
    /// </summary>
    public static class Kozmetik
    {
        public enum Tur { Sapka, Tisort, Sopa }

        public readonly struct Parca
        {
            public readonly string ad;
            public readonly int fiyat;
            public readonly Color renk;

            public Parca(string ad, int fiyat, string hex = "FFFFFF")
            {
                this.ad = ad;
                this.fiyat = fiyat;
                ColorUtility.TryParseHtmlString("#" + hex, out renk);
            }
        }

        static readonly Parca[] Sapkalar =
        {
            new Parca("Şapkasız", 0), new Parca("Kep", 60), new Parca("Baret", 90),
            new Parca("Hasır Şapka", 120), new Parca("Kovboy Şapkası", 180), new Parca("Kral Tacı", 400),
        };

        static readonly Parca[] Tisortler =
        {
            new Parca("Mavi", 0, "2F6FD6"), new Parca("Kırmızı", 40, "D8453C"), new Parca("Turkuaz", 40, "35B0A8"),
            new Parca("Turuncu", 40, "EE8A3A"), new Parca("Mor", 60, "8256C4"), new Parca("Pembe", 60, "EC7FB0"),
            new Parca("Siyah", 80, "2B2E38"), new Parca("Beyaz", 80, "F1EEE8"),
        };

        static readonly Parca[] Sopalar =
        {
            new Parca("Beyzbol Sopası", 0), new Parca("Tava", 100), new Parca("Taze Balık", 150), new Parca("Gitar", 250),
        };

        public static Parca[] Liste(Tur tur) => tur == Tur.Sapka ? Sapkalar : tur == Tur.Tisort ? Tisortler : Sopalar;

        public static bool Sahip(Tur tur, int no) => no == 0 || PlayerPrefs.GetInt("bi_koz_" + tur + no, 0) == 1;

        public static int Secili(Tur tur) => Mathf.Clamp(PlayerPrefs.GetInt("bi_koz_" + tur, 0), 0, Liste(tur).Length - 1);

        // sahip değilse ve parası yetiyorsa alır, sonra giyer; giyilemezse false
        public static bool Giy(Tur tur, int no)
        {
            if (!Sahip(tur, no))
            {
                if (!CoinWallet.TrySpend(Liste(tur)[no].fiyat)) return false;
                PlayerPrefs.SetInt("bi_koz_" + tur + no, 1);
            }
            PlayerPrefs.SetInt("bi_koz_" + tur, no);
            PlayerPrefs.Save();
            return true;
        }
    }
}
