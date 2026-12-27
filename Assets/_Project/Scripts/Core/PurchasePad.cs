using System.Collections.Generic;
using UnityEngine;

namespace BenzinIstasyonu
{
    /// <summary>
    /// Geliştirme ağacındaki bir düğüm: alan, personel ya da yükseltme. Ağaçta düğmeye basılı
    /// tutuldukça coin akar; fiyat dolunca "unlocks" listesindeki objeler açılır.
    /// Ödenen kısım ve satın alım kaydedilir: yarım kalan ödeme kaybolmaz.
    /// </summary>
    [DefaultExecutionOrder(-100)] // kilitli objeler kendi Awake'leri çalışmadan kapansın
    public class PurchasePad : MonoBehaviour
    {
        [Tooltip("Kayıt anahtarı, her düğümde farklı olmalı (ör. market)")]
        [SerializeField] string id = "market";

        [Tooltip("Ekranda görünen ad (ör. Market)")]
        [SerializeField] string displayName = "Market";

        [SerializeField] int price = 50;

        [Tooltip("Ağaçtaki düğmenin ikonu")]
        [SerializeField] Sprite icon;

        [Tooltip("Tam fiyatın akması kaç saniye sürsün")]
        [SerializeField] float payDuration = 2f;

        [Tooltip("Önce bu düğüm alınmalı; boşsa baştan açık")]
        [SerializeField] PurchasePad previous;

        [Tooltip("Satın alınınca açılacak objeler; o zamana kadar kapalı durur")]
        [SerializeField] GameObject[] unlocks;

        /// <summary>Bir düğüm satın alındığı an (ses, yazı, konfeti için).</summary>
        public static event System.Action<PurchasePad> Purchased;

        static readonly List<PurchasePad> all = new List<PurchasePad>();
        public static IReadOnlyList<PurchasePad> All => all;

        float pending; // henüz tam coin'e ulaşmamış akış

        public string DisplayName => displayName;
        public PurchasePad Previous => previous;
        public Sprite Icon => icon;
        public int Remaining => price - Paid;
        public float Progress => (float)Paid / price;
        public bool Bought => PlayerPrefs.GetInt("bi_satin_" + id, 0) == 1;
        public bool Available => !Bought && (previous == null || previous.Bought);

        public static void GunBasiKaydet()
        {
            foreach (PurchasePad pad in Object.FindObjectsByType<PurchasePad>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                PlayerPrefs.SetInt("bi_gunbasi_satin_" + pad.id, pad.Bought ? 1 : 0);
                PlayerPrefs.SetInt("bi_gunbasi_odenen_" + pad.id, pad.Paid);
            }
        }

        public static void GunBasinaDon()
        {
            foreach (PurchasePad pad in Object.FindObjectsByType<PurchasePad>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                PlayerPrefs.SetInt("bi_satin_" + pad.id, PlayerPrefs.GetInt("bi_gunbasi_satin_" + pad.id, 0));
                PlayerPrefs.SetInt("bi_odenen_" + pad.id, PlayerPrefs.GetInt("bi_gunbasi_odenen_" + pad.id, 0));
            }
        }

        int Paid
        {
            get => PlayerPrefs.GetInt("bi_odenen_" + id, 0);
            set => PlayerPrefs.SetInt("bi_odenen_" + id, value);
        }

        /// <summary>Sıradaki hedef: alınabilir düğümlerin en ucuzu; hepsi alındıysa null.</summary>
        public static PurchasePad Next
        {
            get
            {
                PurchasePad best = null;
                foreach (PurchasePad pad in all)
                    if (pad.Available && (best == null || pad.Remaining < best.Remaining)) best = pad;
                return best;
            }
        }

        void Awake()
        {
            bool bought = Bought;
            foreach (GameObject go in unlocks)
                if (go != null) go.SetActive(bought);
        }

        void OnEnable() => all.Add(this);
        void OnDisable() => all.Remove(this);

        /// <summary>Ağaçtaki düğme basılıyken her kare çağrılır; geçen süre kadar coin aktarır.</summary>
        public void Pay(float seconds)
        {
            if (!Available) return;
            pending += price / payDuration * seconds;
            int amount = Mathf.Min((int)pending, Remaining, CoinWallet.Coins);
            pending -= (int)pending;
            if (amount > 0 && CoinWallet.TrySpend(amount)) Paid += amount;
            if (Remaining <= 0) Buy();
        }

        void Buy()
        {
            PlayerPrefs.SetInt("bi_satin_" + id, 1);
            PlayerPrefs.Save();
            foreach (GameObject go in unlocks)
                if (go != null) go.SetActive(true);
            Purchased?.Invoke(this);
        }
    }
}
