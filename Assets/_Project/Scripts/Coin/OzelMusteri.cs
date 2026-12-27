using UnityEngine;

namespace BenzinIstasyonu
{
    /// <summary>
    /// Pompaya ya da şarja gelen müşterinin sabrı ve türü. VIP üç kat öder, aceleci iki kat öder ama
    /// az bekler. Sabrı biten müşteri kızıp gider.
    /// </summary>
    public class OzelMusteri : MonoBehaviour
    {
        public enum Tur { Normal, Vip, Aceleci }

        const float VipSansi = 0.12f, AceleciSansi = 0.15f;
        const float RozetYuksekligi = 3f;
        static readonly Color AltinBoya = new Color(1f, 0.74f, 0.2f);

        Tur tur;
        float sabir;
        FuelStation istasyon;
        MusteriRozetleri rozetler;
        SpriteRenderer rozet;

        public int CoinCarpani => tur == Tur.Vip ? 3 : tur == Tur.Aceleci ? 2 : 1;

        public static void Ekle(GameObject araba, FuelStation istasyon, MusteriRozetleri rozetler)
        {
            var m = araba.AddComponent<OzelMusteri>();
            float zar = Random.value;
            m.tur = zar < VipSansi ? Tur.Vip : zar < VipSansi + AceleciSansi ? Tur.Aceleci : Tur.Normal;
            m.sabir = m.tur == Tur.Aceleci ? 20f : 60f;
            m.istasyon = istasyon;
            m.rozetler = rozetler;
            if (m.tur == Tur.Normal) return;
            m.RozetKoy(m.tur == Tur.Vip ? rozetler.vip : rozetler.aceleci);
            if (m.tur == Tur.Vip) araba.GetComponent<AracRengi>().Boya(AltinBoya);
        }

        void RozetKoy(Sprite sprite)
        {
            if (rozet == null)
            {
                rozet = new GameObject("Rozet").AddComponent<SpriteRenderer>();
                rozet.transform.SetParent(transform, false);
                rozet.transform.localPosition = Vector3.up * RozetYuksekligi;
                rozet.gameObject.AddComponent<Billboard>();
                rozet.sharedMaterial = rozetler.malzeme;
                rozet.sortingOrder = 110; // araba ikonunun önünde
            }
            rozet.sprite = sprite;
        }

        void Update()
        {
            if (!istasyon.Bekliyor(gameObject)) return;
            sabir -= Time.deltaTime;
            // son saniyelerde rozet zıplayıp uyarsın
            if (rozet != null && sabir < 6f)
                rozet.transform.localScale = Vector3.one * (1f + 0.2f * Mathf.Abs(Mathf.Sin(Time.time * 8f)));
            if (sabir > 0f) return;

            RozetKoy(rozetler.kizgin);
            istasyon.MusteriyiGonder();
            Olaylar.Bildir(Olay.MusteriKizdi);
            enabled = false;
        }
    }

    [System.Serializable]
    public class MusteriRozetleri
    {
        public Sprite vip, aceleci, kizgin;
        [Tooltip("Çatının altında kalsa da görünsün diye her şeyin üstüne çizen malzeme")]
        public Material malzeme;
    }
}
