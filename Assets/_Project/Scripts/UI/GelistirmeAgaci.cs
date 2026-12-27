using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace BenzinIstasyonu
{
    /// <summary>
    /// Geliştirme ağacı penceresi. Sahnedeki PurchasePad'leri "önce bu alınmalı" bağına göre
    /// soldan sağa dizer; yeni bir PurchasePad eklenince ağaçta kendiliğinden görünür.
    /// Tab ile ya da ekrandaki düğmeyle açılır, açıkken oyun durur.
    /// </summary>
    public class GelistirmeAgaci : MonoBehaviour
    {
        const string Pencere = "agac";

        [SerializeField] GameObject panel;
        [Tooltip("Düğümlerin dizildiği alan; ekrana sığacak kadar küçültülür")]
        [SerializeField] RectTransform icerik;
        [SerializeField] GelistirmeDugumu dugumSablonu;
        [SerializeField] Image cizgiSablonu;
        [SerializeField] TMPro.TMP_Text coinYazisi;
        [SerializeField] Vector2 aralik = new Vector2(310f, 100f);

        readonly List<GelistirmeDugumu> dugumler = new List<GelistirmeDugumu>();
        float satir;
        Vector2 boyut;

        public bool Acik => panel.activeSelf;

        void Start()
        {
            foreach (PurchasePad pad in PurchasePad.All)
                if (pad.Previous == null) Diz(pad, 0);
            icerik.sizeDelta = boyut;
            dugumSablonu.gameObject.SetActive(false);
            cizgiSablonu.gameObject.SetActive(false);
            panel.SetActive(false);
        }

        // alt dalları yerleştirir, düğümü onların ortasına koyar; düğümün y'sini döndürür
        float Diz(PurchasePad pad, int sutun)
        {
            var dallar = new List<float>();
            foreach (PurchasePad diger in PurchasePad.All)
                if (diger.Previous == pad) dallar.Add(Diz(diger, sutun + 1));

            float y = dallar.Count > 0 ? (dallar[0] + dallar[dallar.Count - 1]) / 2f : -aralik.y * satir++;
            float x = sutun * aralik.x;
            foreach (float dalY in dallar) Baglanti(new Vector2(x, y), new Vector2(x + aralik.x, dalY));

            GelistirmeDugumu dugum = Instantiate(dugumSablonu, icerik);
            dugum.name = "Dugum_" + pad.name;
            Yerlestir((RectTransform)dugum.transform, new Vector2(x, y));
            dugum.Kur(pad);
            dugumler.Add(dugum);

            Vector2 d = ((RectTransform)dugum.transform).sizeDelta;
            boyut = new Vector2(Mathf.Max(boyut.x, x + d.x), Mathf.Max(boyut.y, -y + d.y));
            return y;
        }

        // düğümün sağından dalın soluna köşeli çizgi
        void Baglanti(Vector2 a, Vector2 b)
        {
            Vector2 d = ((RectTransform)dugumSablonu.transform).sizeDelta;
            const float kalinlik = 6f;
            float x0 = a.x + d.x, xo = (x0 + b.x) / 2f, ya = a.y - d.y / 2f, yb = b.y - d.y / 2f;
            Cizgi(x0, ya, xo - x0 + kalinlik, kalinlik);
            Cizgi(xo, Mathf.Max(ya, yb), kalinlik, Mathf.Abs(ya - yb) + kalinlik);
            Cizgi(xo, yb, b.x - xo, kalinlik);
        }

        void Cizgi(float x, float y, float en, float boy)
        {
            Image c = Instantiate(cizgiSablonu, icerik);
            c.transform.SetAsFirstSibling(); // düğümlerin arkasında kalsın
            Yerlestir(c.rectTransform, new Vector2(x, y));
            c.rectTransform.sizeDelta = new Vector2(en, boy);
        }

        static void Yerlestir(RectTransform r, Vector2 konum)
        {
            r.anchorMin = r.anchorMax = r.pivot = new Vector2(0f, 1f);
            r.anchoredPosition = konum;
        }

        void Update()
        {
            if (Keyboard.current != null && Keyboard.current.tabKey.wasPressedThisFrame) Degistir();
            if (!Acik) return;

            coinYazisi.text = CoinWallet.Coins.ToString();
            var alan = (RectTransform)icerik.parent;
            float olcek = Mathf.Min(1f, alan.rect.width / boyut.x, alan.rect.height / boyut.y);
            icerik.localScale = Vector3.one * olcek;
            foreach (GelistirmeDugumu d in dugumler) d.Yenile();
        }

        // ekrandaki düğme ve Tab
        public void Degistir()
        {
            // menü, ayarlar ya da gün sonu açıkken açılmasın
            if (!Acik && Time.timeScale == 0f) return;
            panel.SetActive(!Acik);
            Duraklatma.Ayarla(Pencere, Acik);
        }
    }
}
