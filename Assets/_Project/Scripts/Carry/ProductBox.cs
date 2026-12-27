using UnityEngine;

// ürün kutusu. karakter alınca kafasına çıkıyor, düşünce yere geri dönüyor
public class ProductBox : MonoBehaviour
{
    [SerializeField] private BoxType type;   // hafif mi ağır mı, veri dosyasından geliyor
    [SerializeField] private Animator animator;   // Pivot'taki animator, düşünce basıklaşsın diye
    [SerializeField] private AudioClip pickUpSound;   // alınca kısa blip
    [SerializeField] private AudioClip landSound;     // yere çarpınca tok ses

    private Rigidbody rb;
    private Collider box;        // kutunun gövdesi
    private Collider range;      // alma alanı (sphere, trigger)
    private float canPickUpAt;   // düştükten sonra hemen alınmasın diye
    private AudioSource audioSource;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        box = GetComponent<BoxCollider>();
        range = GetComponent<SphereCollider>();
        audioSource = GetComponent<AudioSource>();

        // tip seçmeyi unuttuysam kırmızıyla söylesin
        if (type == null) Debug.LogError(name + ": koli tipi seçilmemiş");
    }

    // taşıyan karakter bunlara bakıp yavaşlıyor. tip yoksa normal say
    public float SpeedMultiplier()
    {
        return type != null ? type.SpeedMultiplier() : 1f;
    }

    public float JumpMultiplier()
    {
        return type != null ? type.JumpMultiplier() : 1f;
    }

    public int Coins()
    {
        return type != null ? type.Coins() : 1;
    }

    public int Products()
    {
        return type != null ? type.Products() : 1;
    }

    public string Label()
    {
        return type != null ? type.Label() : "";
    }
        // kolinin yarı boyu. normal koli 0.8 m, ağır koli 1.2 kat büyük
    public float HalfHeight()
    {
        return 0.4f * transform.lossyScale.y;
    }

    // düşeli yarım saniye geçtiyse tekrar alınabilir
    public bool CanBePickedUp()
    {
        return Time.time >= canPickUpAt;
    }

    public void PickUp(Transform carryPoint)
    {
        rb.isKinematic = true;   // bunu yapmazsam kutu yerden düşüp gidiyor
        box.enabled = false;     // taşırken karaktere çarpmasın
        range.enabled = false;   // elimdeyken tekrar alınmasın

        // carry point'in altına girsin ki karakterle beraber gelsin
        transform.SetParent(carryPoint);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;

    }
        // alma sesi ayrı, çünkü depo görevlisi de PickUp çağırıyor. ses sadece oyuncu alınca çalsın
    public void PlayPickUpSound()
    {
        // kısa ve yumuşak, oyunda çok sık duyulacak. her seferinde biraz farklı tonda çalsın
        PlaySound(pickUpSound, 0.6f, Random.Range(0.95f, 1.1f));
    }

    public void Drop()
    {
        transform.SetParent(null);
        box.enabled = true;
        range.enabled = true;
        rb.isKinematic = false;  // fizik geri gelsin

        // biraz geriye ve yukarı fırlasın
        Vector3 push = -transform.forward + Vector3.up;
        rb.AddForce(push * 3f, ForceMode.Impulse);

        canPickUpAt = Time.time + 0.5f;
    }

    // G ile bırakınca fırlatmıyorum, verilen yere koyuyorum
    public void PutDown(Vector3 position, Quaternion rotation)
    {
        transform.SetParent(null);
        transform.position = position;
        transform.rotation = rotation;

        box.enabled = true;
        range.enabled = true;
        rb.isKinematic = false;
        rb.linearVelocity = Vector3.zero;     // önceden kalan hız varsa sıfırla
        rb.angularVelocity = Vector3.zero;

        canPickUpAt = Time.time + 0.5f;
    }

    // yere sertçe düşünce basıklaşma animasyonu
    void OnCollisionEnter(Collision collision)
    {
        // oyun başında raftaki koliler yerine otururken oynamasın
        if (Time.timeSinceLevelLoad < 1f) return;

        // hafif değmelerde değil, gerçekten düşünce
        if (collision.relativeVelocity.magnitude < 1.5f) return;

        if (animator != null) animator.SetTrigger("Land");

        // ne kadar sert düştüyse o kadar yüksek. ağır koli büyük olduğu için daha kalın ses
        float volume = Mathf.Clamp01(collision.relativeVelocity.magnitude / 6f);
        float pitch = Random.Range(0.9f, 1.1f) / transform.lossyScale.y;
        PlaySound(landSound, volume, pitch);
    }

    private void PlaySound(AudioClip clip, float volume, float pitch)
    {
        if (clip == null || audioSource == null) return;
        audioSource.pitch = pitch;
        audioSource.PlayOneShot(clip, volume);
    }
}