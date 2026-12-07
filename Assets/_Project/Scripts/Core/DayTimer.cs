using UnityEngine;

namespace BenzinIstasyonu
{
    /// <summary>
    /// Günün saati: sol üstte "1. Gün 3:59" yazar, süre bitince dünyayı durdurur
    /// ve gün sonu panelini o günün kazancıyla açar. Para ve açılan alanlar kayıtta kalır.
    /// </summary>
    public class DayTimer : MonoBehaviour
    {
        [Tooltip("Bir gün kaç saniye sürer")]
        [SerializeField] float dayLength = 240f;

        [SerializeField] TMPro.TMP_Text timeText;
        [SerializeField] DayOverPanel dayOverPanel;

        public const string DayKey = "bi_gun";

        float timeLeft;
        int earned;     // bu gün kazanılan coin (harcamalar düşülmez)
        int lastCoins;
        bool over;

        void Start()
        {
            timeLeft = dayLength;
            lastCoins = CoinWallet.Coins;
        }

        void OnEnable() => CoinWallet.Changed += OnCoinsChanged;
        void OnDisable() => CoinWallet.Changed -= OnCoinsChanged;

        void OnCoinsChanged(int coins)
        {
            if (!over && coins > lastCoins) earned += coins - lastCoins;
            lastCoins = coins;
        }

        void Update()
        {
            if (over) return;
            timeLeft = Mathf.Max(0f, timeLeft - Time.deltaTime);
            ShowTime();
            if (timeLeft <= 0f) EndDay();
        }

        public void EndDay()
        {
            if (over) return;
            over = true;
            Time.timeScale = 0f; // dünya durur; panel kendi saatiyle (Unscaled Time) oynar
            dayOverPanel.Show(PlayerPrefs.GetInt(DayKey, 1), earned);
        }

        void ShowTime()
        {
            int seconds = Mathf.CeilToInt(timeLeft);
            timeText.text = PlayerPrefs.GetInt(DayKey, 1) + ". Gün  " + seconds / 60 + ":" + (seconds % 60).ToString("00");
        }
    }
}
