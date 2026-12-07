using System.Collections.Generic;
using UnityEngine;

namespace BenzinIstasyonu
{
    /// <summary>
    /// Zemindeki satın alma kutucuğu. Oyuncu üstünde durdukça coin yavaş yavaş akar;
    /// fiyat dolunca "unlocks" listesindeki objeler açılır (yeni alan ya da personel).
    /// Ödenen kısım ve satın alım kaydedilir: yarım kalan ödeme kaybolmaz.
    /// </summary>
    [DefaultExecutionOrder(-100)] // kilitli objeler kendi Awake'leri çalışmadan kapansın
    public class PurchasePad : MonoBehaviour
    {
        [Tooltip("Kayıt anahtarı, her kutucukta farklı olmalı (ör. market)")]
        [SerializeField] string id = "market";

        [Tooltip("Ekranda görünen ad (ör. Market)")]
        [SerializeField] string displayName = "Market";

        [SerializeField] int price = 50;

        [Tooltip("Tam fiyatın akması kaç saniye sürsün")]
        [SerializeField] float payDuration = 2f;

        [Tooltip("Önce bu kutucuk alınmalı; boşsa baştan görünür")]
        [SerializeField] PurchasePad previous;

        [Tooltip("Satın alınınca açılacak objeler; o zamana kadar kapalı durur")]
        [SerializeField] GameObject[] unlocks;

        [Tooltip("Kutucuğun görünen kısmı (zemin, yazı, dolum çubuğu)")]
        [SerializeField] GameObject visual;

        [SerializeField] TMPro.TMP_Text label;

        [Tooltip("Ödeme ilerledikçe X'te büyüyen dolum çubuğu")]
        [SerializeField] Transform fill;

        /// <summary>Bir kutucuk satın alındığı an (ses, yazı, konfeti için).</summary>
        public static event System.Action<PurchasePad> Purchased;

        static readonly List<PurchasePad> all = new List<PurchasePad>();

        Collider trigger;
        bool playerOn;
        float pending; // henüz tam coin'e ulaşmamış akış

        public string DisplayName => displayName;
        public int Remaining => price - Paid;
        public bool Bought => PlayerPrefs.GetInt("bi_satin_" + id, 0) == 1;
        public bool Available => !Bought && (previous == null || previous.Bought);

        int Paid
        {
            get => PlayerPrefs.GetInt("bi_odenen_" + id, 0);
            set => PlayerPrefs.SetInt("bi_odenen_" + id, value);
        }

        /// <summary>Sıradaki hedef: alınabilir kutucukların en ucuzu; hepsi alındıysa null.</summary>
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
            trigger = GetComponent<Collider>();
            trigger.isTrigger = true;
            bool bought = Bought;
            foreach (GameObject go in unlocks)
                if (go != null) go.SetActive(bought);
        }

        void OnEnable() => all.Add(this);
        void OnDisable() => all.Remove(this);

        // Editörde etiket gerçek isim ve fiyatı göstersin.
        void OnValidate() { if (label != null && !Application.isPlaying) label.text = displayName + "\n" + price; }

        void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player")) playerOn = true;
        }

        void OnTriggerExit(Collider other)
        {
            if (other.CompareTag("Player")) playerOn = false;
        }

        void Update()
        {
            bool show = Available;
            if (visual.activeSelf != show) visual.SetActive(show);
            trigger.enabled = show;
            if (!show) return;

            if (playerOn && CoinWallet.Coins > 0)
            {
                pending += price / payDuration * Time.deltaTime;
                int amount = Mathf.Min((int)pending, Remaining, CoinWallet.Coins);
                if (amount > 0 && CoinWallet.TrySpend(amount))
                {
                    Paid += amount;
                    pending -= amount;
                }
                if (Remaining <= 0) Buy();
            }
            else pending = 0f;

            if (label != null) label.text = displayName + "\n" + Remaining;
            if (fill != null)
            {
                Vector3 s = fill.localScale;
                s.x = (float)Paid / price;
                fill.localScale = s;
            }
        }

        void Buy()
        {
            PlayerPrefs.SetInt("bi_satin_" + id, 1);
            PlayerPrefs.Save();
            foreach (GameObject go in unlocks)
                if (go != null) go.SetActive(true);
            playerOn = false;
            Purchased?.Invoke(this);
        }
    }
}
