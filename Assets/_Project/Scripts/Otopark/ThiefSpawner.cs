using UnityEngine;

public class ThiefSpawner : MonoBehaviour
{
    [System.Serializable]
    public class Wave
    {
        public float startTime;
        public int count;
        public float speed;
    }

    [SerializeField] private Thief thiefPrefab;
    [SerializeField] private Transform[] gates;         // hem girdikleri hem kaçtıkları yerler
    [SerializeField] private Transform coinArea;        // çalacakları coinlerin düştüğü yer
    [SerializeField] private Transform[] patrolPoints;
    [SerializeField] private Wave[] waves;
    [SerializeField] private float repeatEvery = 45f;   // dalgalar bitince sonuncusu bu arayla tekrarlar
    [SerializeField] private AudioClip warnSound;
    private float clock;
    private int next;

    void Update()
    {
        clock += Time.deltaTime;
        if (clock < waves[next].startTime) return;

        for (int i = 0; i < waves[next].count; i++)
        {
            Transform gate = gates[i % gates.Length];
            Thief thief = Instantiate(thiefPrefab, gate.position, gate.rotation);
            thief.Setup(patrolPoints, gates, coinArea, waves[next].speed);
        }

        if (next < waves.Length - 1) next++;
        else clock = waves[next].startTime - repeatEvery;
        GetComponent<AudioSource>().PlayOneShot(warnSound);
    }
}