using System.Collections;
using UnityEngine;

public class AracSpawner : MonoBehaviour
{
    public GameObject aracPrefab;
    [Tooltip("Doluysa her araba bunlardan rastgele seçilir")]
    public GameObject[] aracPrefablari;
    public Transform[] yol;            // sırayla: kapı önü, kapıdan sonra, park yeri, çıkış
    [Tooltip("İkinci park yerinin rotası; yol ile aynı uzunlukta olmalı")]
    public Transform[] yol2;
    public Transform dogmaNoktasi;
    public float araliksn = 6f;
    public int maxAraba = 5;

    private int aktif;

    IEnumerator Start()
    {
        while (true)
        {
            yield return new WaitForSeconds(araliksn / BenzinIstasyonu.Memnuniyet.MusteriCarpani);
            if (aktif >= maxAraba) continue;
            while (!BenzinIstasyonu.TrafikAraci.YerBos(dogmaNoktasi.position)) yield return null;

            GameObject prefab = aracPrefablari != null && aracPrefablari.Length > 0
                ? aracPrefablari[Random.Range(0, aracPrefablari.Length)]
                : aracPrefab;
            GameObject arac = Instantiate(prefab, dogmaNoktasi.position, dogmaNoktasi.rotation);
            var oto = arac.GetComponent<OtoAraba>();
            oto.yol = yol;
            oto.yol2 = yol2;
            aktif++;
            StartCoroutine(Takip(arac));
        }
    }

    IEnumerator Takip(GameObject arac)
    {
        while (arac != null) yield return null;
        aktif--;
    }
}