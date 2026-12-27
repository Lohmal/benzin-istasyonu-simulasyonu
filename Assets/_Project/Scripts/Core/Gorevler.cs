using System.Collections.Generic;
using UnityEngine;

namespace BenzinIstasyonu
{
    /// <summary>
    /// Her gün üç küçük görev. Sadece o gün yapılabilecek olanlardan seçilir (alanı açılmışsa),
    /// ilerleme kaydedilir, bitince ödülü hemen verir.
    /// </summary>
    public class Gorevler : MonoBehaviour
    {
        [System.Serializable]
        public class Tanim
        {
            public Olay olay;
            [Tooltip("{0} hedef sayıdır (ör. \"{0} arabaya benzin doldur\")")]
            public string yazi;
            public int hedef = 5;
            public int odul = 30;
            public Sprite ikon;
            [Tooltip("Bu obje açıksa görev çıkabilir; boşsa her zaman")]
            public GameObject gerekli;
        }

        public class Gorev
        {
            public Tanim tanim;
            public int hedef, odul, yapilan;
            public bool Bitti => yapilan >= hedef;
        }

        const string Anahtar = "bi_gorev_";

        [SerializeField] Tanim[] tanimlar;
        [SerializeField] Juice juice;

        public readonly List<Gorev> Bugun = new List<Gorev>();
        public event System.Action Degisti;

        void OnEnable() => Olaylar.Oldu += OnOlay;
        void OnDisable() => Olaylar.Oldu -= OnOlay;

        void Start()
        {
            int gun = PlayerPrefs.GetInt(DayTimer.DayKey, 1);
            if (PlayerPrefs.GetInt(Anahtar + "gun", 0) != gun) YeniGun(gun);

            for (int i = 0; i < 3; i++)
            {
                int no = PlayerPrefs.GetInt(Anahtar + "no" + i, -1);
                if (no < 0 || no >= tanimlar.Length) continue;
                Tanim t = tanimlar[no];
                // günler ilerledikçe hedef ve ödül büyür
                float zorluk = 1f + 0.15f * Mathf.Min(gun - 1, 10);
                Bugun.Add(new Gorev
                {
                    tanim = t,
                    hedef = Mathf.RoundToInt(t.hedef * zorluk),
                    odul = Mathf.RoundToInt(t.odul * zorluk),
                    yapilan = PlayerPrefs.GetInt(Anahtar + "yapilan" + i, 0),
                });
            }
            Degisti?.Invoke();
        }

        void YeniGun(int gun)
        {
            var adaylar = new List<int>();
            for (int i = 0; i < tanimlar.Length; i++)
                if (tanimlar[i].gerekli == null || tanimlar[i].gerekli.activeInHierarchy) adaylar.Add(i);

            PlayerPrefs.SetInt(Anahtar + "gun", gun);
            for (int i = 0; i < 3; i++)
            {
                int sira = adaylar.Count == 0 ? -1 : Random.Range(0, adaylar.Count);
                PlayerPrefs.SetInt(Anahtar + "no" + i, sira < 0 ? -1 : adaylar[sira]);
                PlayerPrefs.SetInt(Anahtar + "yapilan" + i, 0);
                if (sira >= 0) adaylar.RemoveAt(sira);
            }
        }

        void OnOlay(Olay olay)
        {
            for (int i = 0; i < Bugun.Count; i++)
            {
                Gorev g = Bugun[i];
                if (g.tanim.olay != olay || g.Bitti) continue;
                g.yapilan++;
                PlayerPrefs.SetInt(Anahtar + "yapilan" + i, g.yapilan);
                if (g.Bitti)
                {
                    CoinWallet.Add(g.odul);
                    juice.ShowBanner("Görev tamam!  +" + g.odul);
                }
                Degisti?.Invoke();
            }
        }

        public static string Yazi(Gorev g) => string.Format(g.tanim.yazi, g.hedef);
    }
}
