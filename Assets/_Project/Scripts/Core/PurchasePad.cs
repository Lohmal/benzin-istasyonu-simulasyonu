using System.Collections.Generic;
using UnityEngine;

namespace BenzinIstasyonu
{
    /// <summary>
    /// Zemindeki satın alma kutucuğu. Oyuncu üstünde durdukça coin yavaş yavaş akar;
    /// fiyat dolunca "unlocks" listesindeki objeler açılır (yeni alan ya da personel).
    /// Sıradaki kilitli kutucuk soluk görünür ve "Önce X" yazar.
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
        bool tinted;

        static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
        static readonly Color LockedColor = new Color(0.42f, 0.47f, 0.44f);

        public string DisplayName => displayName;
        public int Remaining => price - Paid;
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
            bool available = Available;
            // sıradaki kilitli kutucuk da soluk görünür, ne zaman açılacağını söyler
            // aynı yerdeki yükseltme zincirinde (Hız 1 → Hız 2) üst üste binmesin
            bool locked = !available && !Bought && previous != null && previous.Available
                          && (previous.transform.position - transform.position).sqrMagnitude > 1f;
            bool show = available || locked;
            if (visual.activeSelf != show) visual.SetActive(show);
            trigger.enabled = available;
            if (locked != tinted) Tint(locked);
            if (locked && label != null) label.text = displayName + "\n<size=60%>Önce " + previous.displayName + "</size>";
            if (fill != null)
            {
                // sıfır genişlik ışıkta NaN üretir, bloom bunu beyaz patlamaya çevirir: boşken gizle
                int paid = Paid;
                if (fill.gameObject.activeSelf != paid > 0) fill.gameObject.SetActive(paid > 0);
                if (paid > 0)
                {
                    Vector3 s = fill.localScale;
                    s.x = (float)paid / price;
                    fill.localScale = s;
                }
            }
            if (!available) return;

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
        }

        void Tint(bool on)
        {
            tinted = on;
            var block = new MaterialPropertyBlock();
            block.SetColor(BaseColor, LockedColor);
            foreach (Renderer r in visual.GetComponentsInChildren<Renderer>(true))
                if (r.GetComponent<TMPro.TMP_Text>() == null) r.SetPropertyBlock(on ? block : null);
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
