using UnityEngine;

namespace BenzinIstasyonu
{
    /// <summary>
    /// Oyuncu üstünden geçince toplanan coin. Değerini CoinWallet'a ekler ve kaybolur.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class CoinPickup : MonoBehaviour
    {
        [Tooltip("Bu coin toplanınca kaç para kazandırır")]
        [SerializeField] int value = 10;

        [Tooltip("İsteğe bağlı özel konum adı; boş bırakılırsa yakındaki alan veya parent adı kullanılır")]
        [SerializeField] string alertLocationLabel = "";

        public int Value
        {
            get => value;
            set => this.value = Mathf.Max(0, value);
        }

        private string registeredLocationId;
        private bool isRegistered;
        private bool isCollected;

        void Awake()
        {
            GetComponent<Collider>().isTrigger = true;
        }

        void Start()
        {
            // Sahne ilk açılırken sahnede hazır duran şablon/örnek coin'leri yanlış saymamak için
            // sadece oyun başladıktan sonra oluşan coin'leri veya aktif coin'leri kaydedelim.
            if (Time.timeSinceLevelLoad > 0.05f)
            {
                RegisterToAlertUI();
            }
        }

        void OnEnable()
        {
            // Çalışma sırasında sonradan aktif edilen coin'ler için
            if (Time.timeSinceLevelLoad > 0.05f && !isRegistered && !isCollected)
            {
                RegisterToAlertUI();
            }
        }

        private void RegisterToAlertUI()
        {
            if (isRegistered || CoinAlertUI.Instance == null) return;

            string label = ResolveLocationLabel();
            registeredLocationId = label;
            isRegistered = true;

            CoinAlertUI.Instance.NotifyCoinSpawned(registeredLocationId, label, gameObject);
        }

        private string ResolveLocationLabel()
        {
            if (!string.IsNullOrWhiteSpace(alertLocationLabel))
                return alertLocationLabel;

            // Yakındaki istasyon / kasa / kapı objesini bulmaya çalış
            Collider[] nearby = Physics.OverlapSphere(transform.position, 4.5f);
            foreach (Collider col in nearby)
            {
                if (col == null) continue;

                // Benzinlik istasyonu
                var fuel = col.GetComponentInParent<FuelStation>();
                if (fuel != null)
                    return "Benzinlikte coin oluştu";

                // Kafe / istasyon kasası
                var cashier = col.GetComponentInParent<CashierStation>();
                if (cashier != null)
                    return "Kafede coin oluştu";

                // Market kasası
                var market = col.GetComponentInParent<Market.MarketCashierStation>();
                if (market != null)
                    return "Markette coin oluştu";

                // Kapı / bariyer
                var gate = col.GetComponentInParent<GateTrigger>();
                if (gate != null)
                    return "Otoparkta coin oluştu";
            }

            for (Transform t = transform.parent; t != null; t = t.parent)
                if (t.name == "Zone_Market") return "Markette coin oluştu";

            if (transform.parent != null)
                return $"{transform.parent.name}'da coin oluştu";

            return "Coin oluştu";
        }

        void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player")) return;
            GetComponent<Collider>().enabled = false; // iki kere toplanmasın
            StartCoroutine(FlyTo(other.transform));
        }

        // coin oyuncuya uçar, küçülür; varınca para eklenir
        System.Collections.IEnumerator FlyTo(Transform player)
        {
            foreach (MonoBehaviour b in GetComponents<MonoBehaviour>())
                if (b != this) b.enabled = false; // dönme ve zıplama uçuşla kavga etmesin
            Vector3 start = transform.position;
            Vector3 startScale = transform.localScale;
            const float duration = 0.25f;
            for (float t = 0f; t < 1f; t += Time.deltaTime / duration)
            {
                float e = 1f - Mathf.Pow(1f - t, 3f); // OutCubic
                transform.position = Vector3.Lerp(start, player.position + Vector3.up * 1.5f, e);
                transform.localScale = Vector3.Lerp(startScale, startScale * 0.4f, e);
                yield return null;
            }
            isCollected = true;
            CoinWallet.Add(value);
            Destroy(gameObject);
        }

        void OnDestroy()
        {
            if (isRegistered && CoinAlertUI.Instance != null)
            {
                CoinAlertUI.Instance.NotifyCoinCollected(registeredLocationId);
            }
        }
    }
}