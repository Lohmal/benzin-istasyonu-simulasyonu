using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class ParkYeri : MonoBehaviour
{
    [SerializeField] private AudioClip ses;
    [SerializeField] private GameObject yesilZemin;

    private AudioSource hoparlor;
    private HashSet<Collider> arabalar = new HashSet<Collider>();

    void Start()
    {
        hoparlor = GetComponent<AudioSource>();
        yesilZemin.GetComponent<Renderer>().material.color = Color.green;
    }

    void Update()
    {
        arabalar.RemoveWhere(c => c == null || !c.gameObject.activeInHierarchy);
        yesilZemin.SetActive(arabalar.Count > 0);
    }

    void OnTriggerEnter(Collider other)
    {
        for (Transform t = other.transform; t != null; t = t.parent)
        {
            if (!t.CompareTag("Car") && !t.CompareTag("Player")) continue;
            if (arabalar.Count == 0 && ses != null && Time.timeSinceLevelLoad > 1f)
                hoparlor.PlayOneShot(ses);
            arabalar.Add(other);
            return;
        }
    }

    void OnTriggerExit(Collider other)
    {
        arabalar.Remove(other);
    }
}