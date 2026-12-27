using UnityEngine;
using UnityEngine.UI;

namespace BenzinIstasyonu
{
    /// <summary>Ekrandaki günlük görev listesi; satırlar sahnede hazır durur (en çok üç).</summary>
    public class GorevUI : MonoBehaviour
    {
        [System.Serializable]
        public class Satir
        {
            public GameObject kok;
            public Image ikon;
            public Image ikonZemini;
            public TMPro.TMP_Text yazi;
            public TMPro.TMP_Text sayac;
            public RectTransform dolum;
        }

        [SerializeField] Gorevler gorevler;
        [SerializeField] Satir[] satirlar;
        [SerializeField] Sprite tamamIkonu;
        [SerializeField] Color bittiRengi = new Color(0.24f, 0.68f, 0.36f);

        void OnEnable()
        {
            gorevler.Degisti += Yenile;
            Yenile();
        }

        void OnDisable() => gorevler.Degisti -= Yenile;

        void Yenile()
        {
            for (int i = 0; i < satirlar.Length; i++)
            {
                Satir s = satirlar[i];
                bool var = i < gorevler.Bugun.Count;
                s.kok.SetActive(var);
                if (!var) continue;
                Gorevler.Gorev g = gorevler.Bugun[i];
                s.ikon.sprite = g.Bitti ? tamamIkonu : g.tanim.ikon;
                if (g.Bitti) s.ikonZemini.color = bittiRengi;
                s.yazi.text = Gorevler.Yazi(g);
                s.yazi.alpha = g.Bitti ? 0.6f : 1f;
                s.sayac.text = g.Bitti ? "+" + g.odul : g.yapilan + "/" + g.hedef;
                s.dolum.anchorMax = new Vector2(Mathf.Clamp01((float)g.yapilan / g.hedef), 1f);
            }
        }
    }
}
