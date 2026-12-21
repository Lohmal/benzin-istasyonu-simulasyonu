using UnityEngine;

namespace BenzinIstasyonu
{
    /// <summary>
    /// Ara sıra yol şeritlerinden birinin üstüne coin bırakır. Coin kısa süre durur,
    /// son saniyelerde yanıp söner ve alınmazsa kaybolur. Oyuncu "araba gelmeden alabilir miyim?" diye düşünür.
    /// </summary>
    public class RoadCoinSpawner : MonoBehaviour
    {
        [Tooltip("Yola bırakılacak coin (YolCoin)")]
        [SerializeField] CoinPickup coinPrefab;

        [Tooltip("Kaç saniyede bir yeni coin çıksın")]
        [SerializeField] float interval = 20f;

        [Tooltip("Coin alınmazsa kaç saniye sonra kaybolsun")]
        [SerializeField] float lifetime = 8f;

        [Tooltip("Kaybolmadan önce kaç saniye yanıp sönsün")]
        [SerializeField] float blinkTime = 2.5f;

        [Tooltip("Şeritlerin yolun ortasına uzaklığı (z)")]
        [SerializeField] float[] laneOffsets = { -2f, 1.7f };

        [Tooltip("Yolun ortasından en fazla ne kadar sağa / sola çıkabilir (x)")]
        [SerializeField] float halfLength = 16f;

        [Tooltip("Coinin yerden yüksekliği")]
        [SerializeField] float height = 0.9f;

        CoinPickup coin;        // şu an yolda duran coin (yoksa null)
        Collider coinCollider;
        Renderer[] coinRenderers;
        float age;
        float timer;

        void Start()
        {
            timer = interval;
        }

        void Update()
        {
            if (coin != null) UpdateCoin();

            timer -= Time.deltaTime;
            if (timer > 0f || coin != null) return;

            timer = interval;
            SpawnCoin();
        }

        void SpawnCoin()
        {
            float z = laneOffsets[Random.Range(0, laneOffsets.Length)];
            Vector3 spot = transform.TransformPoint(new Vector3(Random.Range(-halfLength, halfLength), height, z));

            coin = Instantiate(coinPrefab, spot, Quaternion.identity, transform);
            coinCollider = coin.GetComponent<Collider>();
            coinRenderers = coin.GetComponentsInChildren<Renderer>();
            age = 0f;
        }

        void UpdateCoin()
        {
            // Oyuncu aldı: coin ona uçuyor, artık karışma
            if (!coinCollider.enabled)
            {
                Show(true);
                return;
            }

            age += Time.deltaTime;
            if (age >= lifetime)
            {
                Destroy(coin.gameObject);
                return;
            }

            // Son saniyelerde yanıp söner: "acele et"
            bool blinking = age > lifetime - blinkTime;
            Show(!blinking || Mathf.Repeat(age * 5f, 1f) < 0.6f);
        }

        void Show(bool visible)
        {
            foreach (Renderer r in coinRenderers) r.enabled = visible;
        }

        // Coinin çıkabileceği çizgileri Scene penceresinde gösterir
        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            foreach (float z in laneOffsets)
                Gizmos.DrawLine(transform.TransformPoint(new Vector3(-halfLength, height, z)),
                                transform.TransformPoint(new Vector3(halfLength, height, z)));
        }
    }
}
