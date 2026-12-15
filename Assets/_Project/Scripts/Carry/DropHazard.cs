using UnityEngine;

// yağ birikintisi gibi şeyler. kutu taşırken basarsan kutu düşüyor
public class DropHazard : MonoBehaviour
{
    [SerializeField] private AudioClip dropSound;   // kutuyu kaybetme sesi, oyuncu fark etsin

    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void OnTriggerEnter(Collider other)
    {
        // gelen kutu taşıyan karakter mi
        BoxCarrier carrier = other.GetComponent<BoxCarrier>();
        if (carrier == null) return;
        if (!carrier.IsCarrying()) return;

        // kutuyu düşür
        carrier.DropBox();

        // bu bir hata, büyük cevap: tam ses
        if (audioSource != null && dropSound != null) audioSource.PlayOneShot(dropSound);
    }
}