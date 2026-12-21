using UnityEngine;
using BenzinIstasyonu;   // Juice bu namespace'te

// gün içinde fareleri dalga dalga deliklerden çıkarıyor. her dalga bir öncekinden zor
public class RatSpawner : MonoBehaviour
{
    [SerializeField] private DepoRat ratPrefab;
    [SerializeField] private Transform[] holes;          // fare delikleri, sırayla kullanılıyor
    [SerializeField] private Transform[] patrolPoints;   // her fareye veriliyor
    [SerializeField] private RatWave[] waves;            // zorluk eğrisi, Inspector'dan ayarlanıyor
    [SerializeField] private AudioClip warnSound;        // dalga gelince uyarı sesi

    private AudioSource audioSource;
    private Juice juice;    // ekranın ortasındaki büyük yazı Volkan'ın Juice'unda var, onu kullanıyorum
    private float clock;    // gün başladığından beri geçen süre
    private int next;       // sıradaki dalga, 0 = ilk
    private int spawned;    // şimdiye kadar çıkan fare sayısı, delikleri sırayla dağıtmak için

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        juice = FindFirstObjectByType<Juice>();
    }

    void Update()
    {
        clock += Time.deltaTime;   // gün bitince timeScale 0 oluyor, saat de duruyor

        if (next >= waves.Length) return;              // bütün dalgalar çıktı
        if (clock < waves[next].startTime) return;     // daha vakti gelmedi

        SpawnWave(waves[next]);
        next++;

        // oyuncuya haber ver: yazı + ses
        if (juice != null) juice.ShowBanner("Depoda fare var! " + next + "/" + waves.Length);
        if (audioSource != null && warnSound != null) audioSource.PlayOneShot(warnSound);
    }

    void SpawnWave(RatWave wave)
    {
        for (int i = 0; i < wave.count; i++)
        {
            // delik 0, 1, 2, 0, 1 ... diye dönüyor
            Transform hole = holes[spawned % holes.Length];
            spawned++;

            DepoRat rat = Instantiate(ratPrefab, hole.position, hole.rotation, transform);
            rat.Setup(patrolPoints, holes, wave.speed);
        }
    }
}
