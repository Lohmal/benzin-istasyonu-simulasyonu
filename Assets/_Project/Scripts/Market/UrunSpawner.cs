using UnityEngine;
using System.Collections;

public class UrunSpawner : MonoBehaviour
{
    [SerializeField] private GameObject urunPrefab;
    [Header("Hazır raf ürünleri")]
    [SerializeField] private GameObject[] onYuzUrunleri;
    [SerializeField] private GameObject[] arkaYuzUrunleri;

    private GameObject alinanHazirUrun;
    private GameObject kasaIcinSecilenUrun;
    public bool HazirUrunlerKullaniliyor =>
        (onYuzUrunleri != null && onYuzUrunleri.Length > 0) ||
        (arkaYuzUrunleri != null && arkaYuzUrunleri.Length > 0);

    private float timer;           // doğmasına kalan süre
    private bool dogabilir = true; // false iken yeni ürün üretilmez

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

    public void HazirUrunuAl(bool arkaYuz)
    {
        GameObject[] urunler = arkaYuz ? arkaYuzUrunleri : onYuzUrunleri;
        if (urunler == null) return;

        int sayi = 0;
        foreach (GameObject urun in urunler)
            if (urun != null && urun.activeInHierarchy) sayi++;
        if (sayi == 0) return;

        int secim = Random.Range(0, sayi);
        foreach (GameObject urun in urunler)
        {
            if (urun == null || !urun.activeInHierarchy) continue;
            if (secim-- != 0) continue;
            alinanHazirUrun = urun;
            kasaIcinSecilenUrun = urun;
            urun.SetActive(false);
            return;
        }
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
        if (HazirUrunlerKullaniliyor)
        {
            if (alinanHazirUrun != null)
            {
                StartCoroutine(HazirUrunuGeriGetir(alinanHazirUrun, saniye));
                alinanHazirUrun = null;
            }
            return;
        }
        timer = saniye;
        dogabilir = true;
    }

    private IEnumerator HazirUrunuGeriGetir(GameObject urun, float saniye)
    {
        if (saniye > 0f) yield return new WaitForSeconds(saniye);
        if (urun != null) urun.SetActive(true);
    }
}
