using UnityEngine;

public class FircaDondur : MonoBehaviour
{
    public float donusHizi = 120f;
    public bool donuyor = false;

    private AudioSource ses;   // fırçanın hoparlörü (sadece sağ fırçada var)

    void Awake()
    {
        // Awake: YikamaKontrol.Start daha en başta Durdur'u çağırıyor, ses hazır olmalı
        ses = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (donuyor)
            transform.Rotate(0f, donusHizi * Time.deltaTime, 0f);
    }

    public void Baslat()
    {
        donuyor = true;
        if (ses != null && !ses.isPlaying) ses.Play();
    }

    public void Durdur()
    {
        donuyor = false;
        if (ses != null) ses.Stop();
    }
}