using TMPro;
using UnityEngine;

namespace BenzinIstasyonu
{
    /// <summary>
    /// Ayarlar'daki Grafik düğmesi: Yüksek ile Düşük arasında geçer, seçim kayıtta kalır.
    /// Düşük, "Mobile" kalite seviyesidir: daha düşük çözünürlük ve daha sade gölgeler.
    /// </summary>
    public class GrafikAyari : MonoBehaviour
    {
        const string Anahtar = "grafik";
        const int Dusuk = 0, Yuksek = 1; // Project Settings > Quality sırası

        [SerializeField] TMP_Text yazi;

        void Start() => Uygula(PlayerPrefs.GetInt(Anahtar, Yuksek));

#if UNITY_EDITOR
        // editörde seçilen seviye proje ayarına yazılıyor, oyun kapanınca geri al
        void OnApplicationQuit() => QualitySettings.SetQualityLevel(Yuksek);
#endif

        public void Degistir()
        {
            int yeni = QualitySettings.GetQualityLevel() == Dusuk ? Yuksek : Dusuk;
            PlayerPrefs.SetInt(Anahtar, yeni);
            Uygula(yeni);
        }

        void Uygula(int seviye)
        {
            if (QualitySettings.GetQualityLevel() != seviye) QualitySettings.SetQualityLevel(seviye);
            yazi.text = seviye == Dusuk ? "Düşük" : "Yüksek";
        }
    }
}
