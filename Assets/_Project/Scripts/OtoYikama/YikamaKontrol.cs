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
        sagFirca.Durdur();
        solFirca.Durdur();
    }

    public void YikamayiBaslat()
    {
        yikamaAktif = true;
        yikamaAlani.material = doluMaterial;

        if (!playerIceride)
        {
            sagFirca.Baslat();
            solFirca.Baslat();
        }
    }

    public void YikamayiDurdur()
    {
        yikamaAktif = false;
        sagFirca.Durdur();
        solFirca.Durdur();
        yikamaAlani.material = bosMaterial;

        // Büyük an, büyük cevap: çan + köpük
        if (hoparlor != null && bitisSesi != null)
            hoparlor.PlayOneShot(bitisSesi);

        if (kopukPrefab != null)
            Instantiate(kopukPrefab,
                        yikamaAlani.transform.position + Vector3.up * 1.5f,
                        Quaternion.identity);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (player != null && other.transform.root.gameObject == player)
        {
            playerIceride = true;
            sagFirca.Durdur();   // fırça sesi de burada susuyor
            solFirca.Durdur();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (player != null && other.transform.root.gameObject == player)
        {
            playerIceride = false;
            if (yikamaAktif)
            {
                sagFirca.Baslat();
                solFirca.Baslat();
            }
        }
    }
}