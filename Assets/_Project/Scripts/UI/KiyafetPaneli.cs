using UnityEngine;
using UnityEngine.UI;

namespace BenzinIstasyonu
{
    /// <summary>
    /// Ana menüdeki kıyafet penceresi. Oklarla gezilen parça hemen karakterin üstünde denenir;
    /// düğme satın alır ya da giyer. Pencere kapanınca karakter kayıtlı haline döner.
    /// </summary>
    public class KiyafetPaneli : MonoBehaviour
    {
        [System.Serializable]
        public class Satir
        {
            public Kozmetik.Tur tur;
            public TMPro.TMP_Text ad;
            public TMPro.TMP_Text durum;
            public GameObject coinIkonu;
            public Image dugme;
            [HideInInspector] public int no;
        }

        [SerializeField] KarakterGorunumu karakter;
        [SerializeField] Satir[] satirlar;
        [SerializeField] TMPro.TMP_Text coinYazisi;

        static readonly Color Giyili = new Color(0.45f, 0.5f, 0.6f), Giyilebilir = new Color(0.24f, 0.68f, 0.36f),
                              Alinabilir = new Color(0.98f, 0.69f, 0.16f), ParaYok = new Color(0.55f, 0.35f, 0.35f);

        void OnEnable()
        {
            foreach (Satir s in satirlar) s.no = Kozmetik.Secili(s.tur);
            Yenile();
        }

        void OnDisable()
        {
            if (karakter == null) return;
            karakter.Giydir();
            karakter.GetComponent<PlayerStick>().Goster = false;
        }

        // düğmeler satır numarasını verir
        public void Onceki(int satir) => Gez(satirlar[satir], -1);
        public void Sonraki(int satir) => Gez(satirlar[satir], 1);

        public void Sec(int satir)
        {
            Satir s = satirlar[satir];
            Kozmetik.Giy(s.tur, s.no);
            Yenile();
        }

        void Gez(Satir s, int yon)
        {
            int n = Kozmetik.Liste(s.tur).Length;
            s.no = (s.no + yon + n) % n;
            karakter.Dene(s.tur, s.no);
            karakter.GetComponent<PlayerStick>().Goster = s.tur == Kozmetik.Tur.Sopa;
            Yenile();
        }

        void Yenile()
        {
            coinYazisi.text = CoinWallet.Coins.ToString();
            foreach (Satir s in satirlar)
            {
                Kozmetik.Parca p = Kozmetik.Liste(s.tur)[s.no];
                bool sahip = Kozmetik.Sahip(s.tur, s.no), giyili = Kozmetik.Secili(s.tur) == s.no;
                s.ad.text = p.ad;
                s.durum.text = giyili ? "Giyili" : sahip ? "Giy" : p.fiyat.ToString();
                s.coinIkonu.SetActive(!sahip);
                s.dugme.color = giyili ? Giyili : sahip ? Giyilebilir : CoinWallet.Coins >= p.fiyat ? Alinabilir : ParaYok;
            }
        }
    }
}
