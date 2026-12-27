using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Marketin ortak stoğu. Bütün raflardaki ürünler stokla birlikte azalır: müşteri hangi raftan
/// alırsa o raf seyrelir, koli gelince boş yerler yeniden dolar.
/// </summary>
public class UrunSpawner : MonoBehaviour
{
    [Tooltip("Rafların ürün dizili yüzleri; her ürün bu objelerin çocuğu")]
    [SerializeField] private Transform[] rafYuzleri;
    [Tooltip("Raflar tamamen doluyken kaç müşteriye yeter")]
    [SerializeField] private int kapasite = 24;
    [Tooltip("Yeni oyunda rafta kaç ürün olsun")]
    [SerializeField] private int baslangicStok = 10;
    [SerializeField] private StokTabelasi[] stokTabelalari;

    private const string StokKey = "bi_stok";
    private const float DurmaMesafesi = 1.25f;

    private readonly List<GameObject> urunler = new List<GameObject>();

    // koli gelmedikçe artmaz, 0 olunca müşteri kızıp gider
    public int Stok { get; private set; }

    void Awake()
    {
        foreach (Transform yuz in rafYuzleri)
            foreach (Transform urun in yuz)
            {
                urun.gameObject.SetActive(false);
                urunler.Add(urun.gameObject);
            }
        Doldur(PlayerPrefs.GetInt(StokKey, baslangicStok));
    }

    // kolideki ürünleri rafların boş yerlerine dizer
    public void Doldur(int adet)
    {
        Stok = Mathf.Min(Stok + adet, kapasite);
        Esitle(null);
    }

    // müşterinin gideceği raf yüzü: ürünü olanlardan rastgele biri, mümkünse önü boş olan; hepsi boşsa null
    public Transform DoluYuz(List<Transform> mesgul)
    {
        var dolu = new List<Transform>();
        foreach (Transform yuz in rafYuzleri)
            if (UrunVar(yuz)) dolu.Add(yuz);
        List<Transform> onuBos = dolu.FindAll(y => !mesgul.Contains(y));
        if (onuBos.Count > 0) dolu = onuBos;
        return dolu.Count == 0 ? null : dolu[Random.Range(0, dolu.Count)];
    }

    // yüzün önünde, raf boyunca rastgele bir yer
    public Vector3 DurmaNoktasi(Transform yuz)
    {
        Vector3 orta = Vector3.zero;
        foreach (Transform urun in yuz) orta += urun.position / yuz.childCount;
        Vector3 raf = yuz.parent.parent.position;
        Vector3 disari = orta - raf;
        disari.y = 0f;
        disari.Normalize();
        Vector3 nokta = raf + disari * DurmaMesafesi + Vector3.Cross(Vector3.up, disari) * Random.Range(-0.8f, 0.8f);
        nokta.y = 0f;
        return nokta;
    }

    // o yüzden bir ürün alır; bu arada başkası bitirdiyse null
    public GameObject UrunAl(Transform yuz)
    {
        if (yuz == null || !UrunVar(yuz)) return null;
        GameObject alinan = null;
        foreach (Transform urun in yuz)
            if (urun.gameObject.activeSelf) alinan = urun.gameObject;
        Stok--;
        Esitle(yuz);
        return alinan;
    }

    // müşterinin raftan aldığı ürünün kopyasını kasaya koyar
    public GameObject KasadaUrunGoster(GameObject kaynak, Transform nokta)
    {
        if (nokta == null || kaynak == null) return null;
        GameObject gorsel = Instantiate(kaynak, nokta.position, nokta.rotation);
        gorsel.transform.localScale = kaynak.transform.lossyScale;
        foreach (Collider carpisma in gorsel.GetComponentsInChildren<Collider>(true)) carpisma.enabled = false;
        gorsel.SetActive(true);
        return gorsel;
    }

    private static bool UrunVar(Transform yuz)
    {
        foreach (Transform urun in yuz)
            if (urun.gameObject.activeSelf) return true;
        return false;
    }

    // görünen ürün sayısını stokla eşitler; azalırken önce verilen yüz boşalır
    private void Esitle(Transform oncelikli)
    {
        PlayerPrefs.SetInt(StokKey, Stok);
        int hedef = urunler.Count * Stok / kapasite;
        var gorunen = new List<GameObject>();
        var gizli = new List<GameObject>();
        foreach (GameObject urun in urunler)
        {
            List<GameObject> liste = urun.activeSelf ? gorunen : gizli;
            liste.Insert(Random.Range(0, liste.Count + 1), urun); // karışık sırada
        }
        // öncelikli yüzdekiler sona, yani ilk alınacak yere
        gorunen.Sort((x, y) => (x.transform.parent == oncelikli).CompareTo(y.transform.parent == oncelikli));
        for (int i = gorunen.Count - 1; i >= hedef; i--) gorunen[i].SetActive(false);
        for (int i = 0; i < hedef - gorunen.Count; i++) gizli[i].SetActive(true);
        foreach (StokTabelasi tabela in stokTabelalari) tabela.Goster(Stok, kapasite);
    }
}
