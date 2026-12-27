using UnityEngine;

public class FircaDondur : MonoBehaviour
{
    public float donusHizi = 120f;
    public bool donuyor = false;
    [Tooltip("Yıkarken araba boyunca ileri geri kaç metre gezsin")]
    public float gezinme = 1.6f;

    private AudioSource ses;   // fırçanın hoparlörü (sadece sağ fırçada var)
    private float sesSeviyesi;
    private Vector3 baslangic;
    private float gezinmeZamani;
    private float hiz;         // 0 duruyor, 1 tam hız

    void Awake()
    {
        // Awake: YikamaKontrol.Start daha en başta Durdur'u çağırıyor, ses hazır olmalı
        ses = GetComponent<AudioSource>();
        if (ses != null) sesSeviyesi = ses.volume;
        baslangic = transform.localPosition;
    }

    void Update()
    {
        // fırça ve sesi birden değil, yavaşça açılıp kapansın
        hiz = Mathf.MoveTowards(hiz, donuyor ? 1f : 0f, Time.deltaTime * 2f);
        if (ses != null)
        {
            ses.volume = sesSeviyesi * hiz;
            if (hiz <= 0f && ses.isPlaying) ses.Stop();
        }
        if (hiz <= 0f) return;

        transform.Rotate(0f, donusHizi * hiz * Time.deltaTime, 0f);
        gezinmeZamani += Time.deltaTime * hiz;
        transform.localPosition = baslangic + Vector3.forward * (Mathf.Sin(gezinmeZamani * 1.6f) * gezinme);
    }

    public void Baslat()
    {
        donuyor = true;
        if (ses != null && !ses.isPlaying) ses.Play();
    }

    public void Durdur()
    {
        donuyor = false;
    }
}
