using System.Collections.Generic;
using UnityEngine;

public class UrunSpawner : MonoBehaviour
{
    [SerializeField] private GameObject urunPrefab;
    [Header("Hazır raf ürünleri")]
    [SerializeField] private GameObject[] onYuzUrunleri;
    [SerializeField] private GameObject[] arkaYuzUrunleri;

    [Header("Stok")]
    [Tooltip("Yeni oyunda rafta kaç ürün olsun")]
    [SerializeField] private int baslangicStok = 5;
    [Tooltip("\"Raf 3/10\" yazan yazılar")]
    [SerializeField] private TMPro.TMP_Text[] stokYazilari;

    [Tooltip("Raftaki bütün ürünlerin kökü; stok sayılmayan dekor ürünler de stokla birlikte azalır")]
    [SerializeField] private Transform rafUrunKoku;

    private const string StokKey = "bi_stok";
    private readonly List<GameObject> hazirUrunler = new List<GameObject>();
    private readonly List<GameObject> dekorUrunler = new List<GameObject>();
    private GameObject kasaIcinSecilenUrun;
    public bool HazirUrunlerKullaniliyor =>
        (onYuzUrunleri != null && onYuzUrunleri.Length > 0) ||
        (arkaYuzUrunleri != null && arkaYuzUrunleri.Length > 0);

    private float timer;           // doğmasına kalan süre
    private bool dogabilir = true; // false iken yeni ürün üretilmez

    // raftaki ürün sayısı. koli gelmedikçe artmaz, 0 olunca müşteri kızıp gider
    public int Stok
    {
        get
        {
            int sayi = 0;
            foreach (GameObject urun in hazirUrunler) if (urun.activeSelf) sayi++;
            return sayi;
        }
    }

    void Awake()
    {
        foreach (GameObject urun in onYuzUrunleri) if (urun != null) hazirUrunler.Add(urun);
        foreach (GameObject urun in arkaYuzUrunleri) if (urun != null) hazirUrunler.Add(urun);
        if (rafUrunKoku != null)
            foreach (MeshRenderer r in rafUrunKoku.GetComponentsInChildren<MeshRenderer>(true))
                if (!hazirUrunler.Exists(u => r.transform.IsChildOf(u.transform))) dekorUrunler.Add(r.gameObject);
        foreach (GameObject urun in hazirUrunler) urun.SetActive(false);
        Doldur(PlayerPrefs.GetInt(StokKey, baslangicStok));
    }

    // kolideki ürünleri rafın boş yerlerine dizer
    public void Doldur(int adet)
    {
        while (adet-- > 0)
        {
            List<GameObject> bos = hazirUrunler.FindAll(u => !u.activeSelf);
            if (bos.Count == 0) break;
            bos[Random.Range(0, bos.Count)].SetActive(true);
        }
        StokDegisti();
    }

    private void StokDegisti()
    {
        PlayerPrefs.SetInt(StokKey, Stok);
        // 101 ile atlayarak seç: raf bir uçtan değil her yerinden seyrelsin
        int gorunen = hazirUrunler.Count == 0 ? 0 : dekorUrunler.Count * Stok / hazirUrunler.Count;
        for (int i = 0; i < dekorUrunler.Count; i++) dekorUrunler[i].SetActive(i * 101 % dekorUrunler.Count < gorunen);
        foreach (TMPro.TMP_Text yazi in stokYazilari)
        {
            if (yazi == null) continue;
            yazi.text = Stok == 0 ? "Raf boş!\n<size=70%>Depodan koli getir</size>" : "Raf " + Stok + "/" + hazirUrunler.Count;
        }
    }

    void Update()
    {
        if (HazirUrunlerKullaniliyor) return;
        // Pad'de ürün duruyorsa bir şey yapma
        if (GetComponentInChildren<Urun>() != null) return;

        // Müşteri henüz kasaya varmadıysa bekle
        if (!dogabilir) return;

        timer -= Time.deltaTime;
        if (timer > 0f) return;

        Instantiate(urunPrefab, transform.position, transform.rotation, transform);
    }

    // Müşteri rafa vardı: ürünü al, yenisi şimdilik doğmasın
    public void UrunuAl()
    {
        Urun urun = GetComponentInChildren<Urun>();
        if (urun != null) Destroy(urun.gameObject);
        dogabilir = false;
    }

    public bool YuzdeUrunVarMi(bool arkaYuz)
    {
        GameObject[] urunler = arkaYuz ? arkaYuzUrunleri : onYuzUrunleri;
        if (urunler == null) return false;
        foreach (GameObject urun in urunler)
            if (urun != null && urun.activeInHierarchy) return true;
        return false;
    }

    // raftan bir ürün alır; o yüz boşsa false
    public bool HazirUrunuAl(bool arkaYuz)
    {
        GameObject[] urunler = arkaYuz ? arkaYuzUrunleri : onYuzUrunleri;
        if (urunler == null) return false;

        int sayi = 0;
        foreach (GameObject urun in urunler)
            if (urun != null && urun.activeInHierarchy) sayi++;
        if (sayi == 0) return false;

        int secim = Random.Range(0, sayi);
        foreach (GameObject urun in urunler)
        {
            if (urun == null || !urun.activeInHierarchy) continue;
            if (secim-- != 0) continue;
            kasaIcinSecilenUrun = urun;
            urun.SetActive(false);
            StokDegisti();
            return true;
        }
        return false;
    }

    public GameObject KasadaUrunGoster(Transform nokta)
    {
        if (nokta == null || kasaIcinSecilenUrun == null) return null;

        GameObject kaynak = kasaIcinSecilenUrun;
        kasaIcinSecilenUrun = null;
        GameObject gorsel = Instantiate(kaynak, nokta.position, nokta.rotation);
        gorsel.transform.localScale = kaynak.transform.lossyScale;
        foreach (MonoBehaviour bilesen in gorsel.GetComponentsInChildren<MonoBehaviour>(true))
            bilesen.enabled = false;
        foreach (Collider carpisma in gorsel.GetComponentsInChildren<Collider>(true))
            carpisma.enabled = false;
        foreach (Rigidbody govde in gorsel.GetComponentsInChildren<Rigidbody>(true))
        {
            govde.isKinematic = true;
            govde.useGravity = false;
        }
        gorsel.SetActive(true);
        return gorsel;
    }

    // Müşteri kasaya vardı: verilen saniye sonra yeni ürün doğsun
    public void GeriGetir(float saniye)
    {
        if (HazirUrunlerKullaniliyor) return; // raf koliyle doluyor
        timer = saniye;
        dogabilir = true;
    }
}
