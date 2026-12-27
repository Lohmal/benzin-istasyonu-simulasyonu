using UnityEngine;
using UnityEngine.Audio;

public class ArabaOnGuvenlik : MonoBehaviour
{
    public bool playerOnde = false;

    [Header("Korna")]
    public AudioClip kornaSesi;
    public AudioMixerGroup sesCikisi;    // SFX grubu (boş da kalabilir)
    public float sesSeviyesi = 0.25f;    // korna kaydı çok yüksek
    public float kornaAraligi = 1.5f;    // üst üste çalmasın

    private AudioSource korna;
    private float sonKornaZamani = -10f;

    void Start()
    {
        // Spawner bu objeyi kodla oluşturuyor: hoparlörü de kendimiz ekliyoruz
        korna = GetComponent<AudioSource>();
        if (korna == null)
            korna = gameObject.AddComponent<AudioSource>();

        korna.playOnAwake = false;
        korna.spatialBlend = 0f;          // 2D: kamera uzakta, 3D ses çok kısık olurdu
        if (sesCikisi != null)
            korna.outputAudioMixerGroup = sesCikisi;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        playerOnde = true;

        // Araba "önümdesin" diyor, ama en fazla 1.5 sn'de bir
        if (kornaSesi != null && Time.time - sonKornaZamani > kornaAraligi)
        {
            korna.PlayOneShot(kornaSesi, sesSeviyesi);
            sonKornaZamani = Time.time;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            playerOnde = false;
    }
}