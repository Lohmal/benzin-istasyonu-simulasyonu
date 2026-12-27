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

        [Tooltip("Günün olayını ekranın ortasında duyurur (isteğe bağlı)")]
        [SerializeField] Juice juice;

        public const string DayKey = "bi_gun";
        const string SnapshotDayKey = "bi_gunbasi_gun";
        const string SnapshotCoinsKey = "bi_gunbasi_para";

        float timeLeft;
        int earned;     // bu gün kazanılan coin (harcamalar düşülmez)
        int lastCoins;
        bool over;

        /// <summary>Günün ne kadarı geçti (0-1).</summary>
        public float Ilerleme => 1f - timeLeft / dayLength;

        void Start()
        {
            int gun = PlayerPrefs.GetInt(DayKey, 1);
            if (PlayerPrefs.GetInt(SnapshotDayKey, 0) != gun)
            {
                PlayerPrefs.SetInt(SnapshotCoinsKey, CoinWallet.Coins);
                PurchasePad.GunBasiKaydet();
                PlayerPrefs.SetInt(SnapshotDayKey, gun);
                PlayerPrefs.Save();
            }
            timeLeft = dayLength;
            lastCoins = CoinWallet.Coins;
            DayEvents.Pick(PlayerPrefs.GetInt(DayKey, 1));
            if (juice != null && DayEvents.Name != "") juice.ShowBanner(DayEvents.Name);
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
            Duraklatma.Ayarla("gunsonu", true); // dünya durur; panel kendi saatiyle (Unscaled Time) oynar
            dayOverPanel.Show(PlayerPrefs.GetInt(DayKey, 1), earned);
        }

        public void DuserekGunuBitir()
        {
            if (over) return;
            over = true;
            Duraklatma.Ayarla("gunsonu", true);
            dayOverPanel.ShowFall();
        }

        public static void GunBasiniGeriYukle()
        {
            PurchasePad.GunBasinaDon();
            CoinWallet.RestoreCoins(PlayerPrefs.GetInt(SnapshotCoinsKey, 0));
            PlayerPrefs.Save();
        }

        void ShowTime()
        {
            int seconds = Mathf.CeilToInt(timeLeft);
            timeText.text = PlayerPrefs.GetInt(DayKey, 1) + ". Gün  " + seconds / 60 + ":" + (seconds % 60).ToString("00")
                + (DayEvents.Name == "" ? "" : "\n<size=55%>" + DayEvents.Name + "</size>");
        }
    }
}
