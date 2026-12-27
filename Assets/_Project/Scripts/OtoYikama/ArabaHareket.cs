using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArabaHareket : MonoBehaviour
{
    [Header("On Guvenlik")]
    public ArabaOnGuvenlik onGuvenlik;

    [Header("Noktalar")]
    public Transform yikamaHedefi;
    public Transform cikisHedefi;
    public Transform[] girisYolu;
    public Transform[] cikisYolu;

    [Header("Yikama")]
    public YikamaKontrol yikamaKontrol;

    [Header("Ayarlar")]
    public float hiz = 2f;
    public float yolHizi = 10f;     // yıkamanın dışındaki hız
    public float yikamaSuresi = 8f;

    [HideInInspector]
    public ArabaSpawner spawner;

    private readonly List<Transform> rota = new List<Transform>();
    private int sira;
    private int yikamaSirasi;
    private bool hareketEdiyor = true;
    private BenzinIstasyonu.TrafikAraci trafik;

    private ArabaAnimator anim;

    void Start()
    {
        rota.AddRange(girisYolu);
        yikamaSirasi = rota.Count;
        rota.Add(yikamaHedefi);
        rota.AddRange(cikisYolu);
        rota.Add(cikisHedefi);
        trafik = gameObject.AddComponent<BenzinIstasyonu.TrafikAraci>();
        anim = GetComponent<ArabaAnimator>();

        if (spawner == null)
        {
            spawner = GetComponentInParent<ArabaSpawner>();

            if (spawner == null)
            {
                spawner = FindFirstObjectByType<ArabaSpawner>();
            }
        }
    }

    void Update()
    {
        if (!hareketEdiyor || trafik.OnuKapali())
            return;

        // Player arabanin onundeyse hareket etme
        if (onGuvenlik != null && onGuvenlik.playerOnde)
            return;

        Transform aktifHedef = rota[sira];
        Vector3 hedefKonum = new Vector3(
            aktifHedef.position.x,
            transform.position.y,
            aktifHedef.position.z
        );

        Vector3 yon = hedefKonum - transform.position;

        if (yon.sqrMagnitude > 0.001f)
        {
            Quaternion hedefRotasyon = Quaternion.LookRotation(yon);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                hedefRotasyon,
                5f * Time.deltaTime
            );
        }

        transform.position = Vector3.MoveTowards(
            transform.position,
            hedefKonum,
            (sira == yikamaSirasi || sira == yikamaSirasi + 1 ? hiz : yolHizi) * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, hedefKonum) < 0.05f)
        {
            if (sira == yikamaSirasi)
            {
                StartCoroutine(YikamaBekle());
                return;
            }

            // Araba yıkamadan çıkınca parayı göster, yeni arabayı çağır
            if (sira == yikamaSirasi + 1 && spawner != null)
            {
                spawner.CoinGoster();
                spawner.YeniArabaIste();
            }

            sira++;
            if (sira >= rota.Count) Destroy(gameObject);
        }
    }

    IEnumerator YikamaBekle()
    {
        hareketEdiyor = false;

        if (yikamaKontrol != null)
        {
            yikamaKontrol.YikamayiBaslat();
        }

        if (anim != null) anim.YikamaBasladi();    // YENİ

        float kalanSure = yikamaSuresi;

        while (kalanSure > 0f)
        {
            // Player içeride değilken yıkama süresi ilerler
            if (yikamaKontrol == null || !yikamaKontrol.PlayerIceride)
            {
                kalanSure -= Time.deltaTime;
            }

            yield return null;
        }

        if (yikamaKontrol != null)
        {
            yikamaKontrol.YikamayiDurdur();
        }

        if (anim != null) anim.YikamaBitti();      // YENİ

        sira++;
        hareketEdiyor = true;
    }
}