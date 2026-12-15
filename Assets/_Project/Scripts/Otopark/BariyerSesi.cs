using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class BariyerSesi : MonoBehaviour
{
    [SerializeField] private AudioClip ses;
    [SerializeField] private Renderer lamba;

    private AudioSource hoparlor;
    private Quaternion kapaliAci;
    private bool acik;

    void Start()
    {
        hoparlor = GetComponent<AudioSource>();
        kapaliAci = transform.localRotation;
    }

    void Update()
    {
        bool simdiAcik = Quaternion.Angle(kapaliAci, transform.localRotation) > 2f;
        if (simdiAcik != acik && ses != null) hoparlor.PlayOneShot(ses);
        acik = simdiAcik;

        if (lamba != null) lamba.material.color = acik ? Color.green : Color.red;
    }
}