using UnityEngine;

// market rafındaki teslim noktası. kutuyu getirince alıp siliyor, rafa ürün koyuyor
public class ShelfDropZone : MonoBehaviour
{
    [SerializeField] private UrunSpawner raf;         // kolideki ürünlerin gideceği raf

    void OnTriggerEnter(Collider other)
    {
        // gelen kutu taşıyan karakter mi
        BoxCarrier carrier = other.GetComponent<BoxCarrier>();
        if (carrier == null) return;          // karakter değil
        if (!carrier.IsCarrying()) return;    // eli boş gelmiş

        while (carrier.IsCarrying())
        {
            Deliver(carrier.HandOver());
            BenzinIstasyonu.Olaylar.Bildir(BenzinIstasyonu.Olay.KoliTeslim);
        }
    }

    // oyuncu ya da depo görevlisi kutuyu rafa koyar. para burada değil, müşteri kasada ödeyince kazanılıyor
    public void Deliver(ProductBox box)
    {
        raf.Doldur(box.Products());
        Destroy(box.gameObject);
    }
}
