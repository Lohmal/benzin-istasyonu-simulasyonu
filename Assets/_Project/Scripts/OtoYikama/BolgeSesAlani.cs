using UnityEngine;

public class BolgeSesAlani : MonoBehaviour
{
    // Sadece oyuncu bu alandayken duyulacak sesler
    [SerializeField] private AudioSource[] sesler;

    void Start()
    {
        // Oyun başında sessiz; oyuncu alandaysa OnTriggerEnter hemen açar
        SesleriAyarla(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            SesleriAyarla(true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            SesleriAyarla(false);
    }

    void SesleriAyarla(bool duyulsun)
    {
        foreach (AudioSource ses in sesler)
        {
            if (ses != null)
                ses.mute = !duyulsun;
        }
    }
}