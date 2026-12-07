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

        const string BestKey = "bi_enIyiGun";

        public void Show(int day, int earned)
        {
            int best = Mathf.Max(PlayerPrefs.GetInt(BestKey, 0), earned);
            PlayerPrefs.SetInt(BestKey, best);
            resultText.text = day + ". Gün bitti!\nKazanç " + earned + "\nEn iyi gün " + best;
            gameObject.SetActive(true);
        }

        // "Yeni gün" butonu çağırır
        public void NextDay()
        {
            PlayerPrefs.SetInt(DayTimer.DayKey, PlayerPrefs.GetInt(DayTimer.DayKey, 1) + 1);
            PlayerPrefs.Save();
            Time.timeScale = 1f; // DayTimer durdurmuştu; sahne yeniden yüklense de timeScale kalır
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
