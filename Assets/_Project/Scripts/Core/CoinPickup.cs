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

        public int Value
        {
            get => value;
            set => this.value = Mathf.Max(0, value);
        }

        void Awake()
        {
            GetComponent<Collider>().isTrigger = true;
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
            CoinWallet.Add(value);
            Destroy(gameObject);
        }
    }
}
