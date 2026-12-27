using UnityEngine;

namespace BenzinIstasyonu
{
    /// <summary>
    /// İstasyonun 1-5 yıldızı. İyi hizmet artırır, kızan müşteri ve kaçan hırsız düşürür.
    /// Yıldız yükseldikçe müşteriler daha sık gelir. Kayıtta kalır.
    /// </summary>
    public class Memnuniyet : MonoBehaviour
    {
        const string Anahtar = "bi_yildiz";
        const float Baslangic = 3f;

        public static event System.Action Degisti;

        public static float Yildiz
        {
            get => PlayerPrefs.GetFloat(Anahtar, Baslangic);
            private set => PlayerPrefs.SetFloat(Anahtar, value);
        }

        /// <summary>Müşteri gelme hızı çarpanı: 1 yıldızda 0.7, 3 yıldızda 1, 5 yıldızda 1.3.</summary>
        public static float MusteriCarpani => 0.55f + 0.15f * Yildiz;

        void OnEnable() => Olaylar.Oldu += OnOlay;
        void OnDisable() => Olaylar.Oldu -= OnOlay;

        static float Etki(Olay olay) => olay switch
        {
            Olay.MusteriKizdi => -0.12f,
            Olay.HirsizKacti => -0.3f,
            Olay.CakmakBekliyor => -0.1f,
            Olay.HirsizYakalandi => 0.15f,
            Olay.YagTemizlendi => 0.08f,
            Olay.KoliTeslim => 0f,
            _ => 0.025f, // hizmet alan her müşteri
        };

        void OnOlay(Olay olay)
        {
            float etki = Etki(olay);
            // beşe yaklaştıkça yükselmek zorlaşır, düşüş hep aynı
            if (etki > 0f) etki *= Mathf.Clamp(5f - Yildiz, 0.2f, 1f);
            float yeni = Mathf.Clamp(Yildiz + etki, 1f, 5f);
            if (Mathf.Approximately(yeni, Yildiz)) return;
            Yildiz = yeni;
            Degisti?.Invoke();
        }
    }
}
