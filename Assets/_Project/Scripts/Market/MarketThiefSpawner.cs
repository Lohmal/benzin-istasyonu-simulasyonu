using UnityEngine;

namespace Market
{
    /// <summary>Market açıkken arada bir markete hırsız yollar; aynı anda en fazla bir tane.</summary>
    public class MarketThiefSpawner : MonoBehaviour
    {
        [SerializeField] MarketThief thiefPrefab;
        [SerializeField] UrunSpawner shelves;
        [SerializeField] GuvenlikKapisi gate;
        [Tooltip("Kapının hemen içi")]
        [SerializeField] Transform insidePoint;
        [Tooltip("Geldiği ve kaçtığı yerler")]
        [SerializeField] Transform[] exits;
        [SerializeField] float firstDelay = 40f;
        [SerializeField] Vector2 interval = new Vector2(45f, 75f);

        float timer;
        MarketThief current;

        void Start() => timer = firstDelay;

        void Update()
        {
            if (current != null) return;
            timer -= Time.deltaTime;
            if (timer > 0f || shelves.Stok == 0) return;

            timer = Random.Range(interval.x, interval.y);
            Transform from = exits[Random.Range(0, exits.Length)];
            current = Instantiate(thiefPrefab, from.position, from.rotation, transform);
            current.Setup(shelves, gate, insidePoint, exits);
        }
    }
}
