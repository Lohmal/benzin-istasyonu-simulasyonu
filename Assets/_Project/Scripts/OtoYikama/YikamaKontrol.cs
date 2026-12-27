using UnityEngine;

public class YikamaKontrol : MonoBehaviour
{
    [Header("Alan")]
    public Renderer yikamaAlani;
    public Material bosMaterial;
    public Material doluMaterial;

    [Header("Fircalar")]
    public FircaDondur sagFirca;
    public FircaDondur solFirca;

    [Header("Su ve köpük")]
    public ParticleSystem[] yikamaEfektleri;   // yıkama sürdükçe çalışır

    [Header("Karakter")]
    public GameObject player;

    [Header("Kutlama")]
    public AudioClip bitisSesi;          // deliver.wav
    public ParticleSystem kopukPrefab;   // Kopuk prefab'ı

    private bool yikamaAktif = false;
    private bool playerIceride = false;
    private AudioSource hoparlor;         // bu objedeki Audio Source

    public bool PlayerIceride
    {
        get { return playerIceride; }
    }

    private void Start()
    {
        hoparlor = GetComponent<AudioSource>();
        yikamaAlani.material = bosMaterial;
        Calistir(false);
    }

    public void YikamayiBaslat()
    {
        yikamaAktif = true;
        yikamaAlani.material = doluMaterial;

        if (!playerIceride)
        {
            Calistir(true);
        }
    }

    public void YikamayiDurdur()
    {
        yikamaAktif = false;
        BenzinIstasyonu.Olaylar.Bildir(BenzinIstasyonu.Olay.ArabaYikandi);
        Calistir(false);
        yikamaAlani.material = bosMaterial;

        // Büyük an, büyük cevap: çan + köpük
        if (hoparlor != null && bitisSesi != null)
            hoparlor.PlayOneShot(bitisSesi);

        if (kopukPrefab != null)
            Instantiate(kopukPrefab,
                        yikamaAlani.transform.position + Vector3.up * 1.5f,
                        Quaternion.identity);
    }

    // fırçalar, ses, su ve köpük hep birlikte açılıp kapanır
    private void Calistir(bool ac)
    {
        foreach (FircaDondur firca in new[] { sagFirca, solFirca })
        {
            if (ac) firca.Baslat(); else firca.Durdur();
        }
        foreach (ParticleSystem efekt in yikamaEfektleri)
        {
            if (ac) efekt.Play(); else efekt.Stop();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (player != null && other.transform.root.gameObject == player)
        {
            playerIceride = true;
            Calistir(false);   // fırça sesi de burada susuyor
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (player != null && other.transform.root.gameObject == player)
        {
            playerIceride = false;
            if (yikamaAktif)
            {
                Calistir(true);
            }
        }
    }
}