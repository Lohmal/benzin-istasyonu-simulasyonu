using UnityEngine;
using TMPro;

public class ThiefSpawner : MonoBehaviour
{
    [System.Serializable]
    public class Wave
    {
        public float startTime;
        public int count;
        public float speed;
    }

    [SerializeField] private Guard thiefPrefab;
    [SerializeField] private Transform[] gates;
    [SerializeField] private Transform[] patrolPoints;
    [SerializeField] private Wave[] waves;
    [SerializeField] private AudioClip warnSound;
    private float clock;
    private int next;

    void Update()
    {
        clock += Time.deltaTime;
        if (next >= waves.Length || clock < waves[next].startTime) return;

        for (int i = 0; i < waves[next].count; i++)
        {
            Transform gate = gates[i % gates.Length];
            Guard thief = Instantiate(thiefPrefab, gate.position, gate.rotation);
            thief.Setup(patrolPoints, waves[next].speed);
        }

        next++;
        GetComponent<AudioSource>().PlayOneShot(warnSound);
    }
}