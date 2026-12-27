using BenzinIstasyonu;
using UnityEngine;

// market rafındaki teslim noktası. kutuyu getirince alıp siliyor, rafa ürün koyuyor, coin düşürüyor
public class ShelfDropZone : MonoBehaviour
{
    [SerializeField] private CoinPickup coinPrefab;   // düşecek coin
    [SerializeField] private Transform coinDropPoint; // coinlerin düşeceği yer
    [SerializeField] private int coinValue = 10;
    [SerializeField] private UrunSpawner raf;         // kolideki ürünlerin gideceği raf

    void OnTriggerEnter(Collider other)
    {
        // gelen kutu taşıyan karakter mi
        BoxCarrier carrier = other.GetComponent<BoxCarrier>();
        if (carrier == null) return;          // karakter değil
        if (!carrier.IsCarrying()) return;    // eli boş gelmiş

        while (carrier.IsCarrying()) Deliver(carrier.HandOver());
    }

    // oyuncu ya da depo görevlisi kutuyu rafa koyar: kutu gider, coin düşer
    public void Deliver(ProductBox box)
    {
        int count = box.Coins();
        if (raf != null) raf.Doldur(box.Products());
        Destroy(box.gameObject);
        if (coinPrefab == null || coinDropPoint == null) return;
        for (int i = 0; i < count; i++)
        {
            Vector3 offset = coinDropPoint.right * (i * 0.6f);
            CoinPickup coin = Instantiate(coinPrefab, coinDropPoint.position + offset, Quaternion.identity, coinDropPoint);
            coin.Value = coinValue;
        }
    }
}
