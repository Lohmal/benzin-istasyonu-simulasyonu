using UnityEngine;
using UnityEngine.SceneManagement;

namespace BenzinIstasyonu
{
    /// <summary>
    /// Gün sonu ekranı: günün kazancını ve en iyi günü yazar. "Yeni gün" butonu sahneyi baştan yükler.
    /// </summary>
    public class DayOverPanel : MonoBehaviour
    {
        [SerializeField] TMPro.TMP_Text resultText;
        [SerializeField] TMPro.TMP_Text buttonText;

        bool dustu;

        const string BestKey = "bi_enIyiGun";

        public void Show(int day, int earned)
        {
            dustu = false;
            if (buttonText != null) buttonText.text = "Yeni Gün";
            int best = Mathf.Max(PlayerPrefs.GetInt(BestKey, 0), earned);
            PlayerPrefs.SetInt(BestKey, best);
            resultText.text = day + ". Gün bitti!\nKazanç " + earned + "\nEn iyi gün " + best;
            gameObject.SetActive(true);
        }

        public void ShowFall()
        {
            dustu = true;
            resultText.text = "Aşağıya düştün!\nGün yeniden başlayacak.";
            if (buttonText != null) buttonText.text = "Yeniden Başla";
            gameObject.SetActive(true);
        }

        // "Yeni gün" butonu çağırır
        public void NextDay()
        {
            if (dustu) DayTimer.GunBasiniGeriYukle();
            else PlayerPrefs.SetInt(DayTimer.DayKey, PlayerPrefs.GetInt(DayTimer.DayKey, 1) + 1);
            PlayerPrefs.Save();
            Duraklatma.Sifirla(); // DayTimer durdurmuştu; sahne yeniden yüklense de timeScale kalır
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
