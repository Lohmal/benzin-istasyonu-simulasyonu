using UnityEngine;
using UnityEngine.AI;

// depo faresi. elinde koli varsa peşine düşüyor, değerse koliyi düşürüyor
// koliyi düşürünce işi bitti, en yakın deliğe kaçıp kayboluyor
// elin boşsa seni umursamıyor, kendi kendine dolaşıyor
public class DepoRat : MonoBehaviour
{
    [SerializeField] private Transform[] patrolPoints;   // dolaştığı yerler, spawner veriyor
    [SerializeField] private float sightRange = 6f;      // bundan yakınsan görüyor, kovalamaya başlıyor
    [SerializeField] private float loseRange = 10f;      // bundan uzaklaşırsan vazgeçiyor
    [SerializeField] private float fleeSpeedBonus = 1.5f;  // kaçarken hızı bu kadar katlanıyor
    [SerializeField] private AudioClip biteSound;        // koliyi düşürünce çalan ses

    private NavMeshAgent agent;      // bacakları
    private AudioSource audioSource;
    private Transform player;
    private BoxCarrier carrier;      // oyuncunun elinde koli var mı buradan bakıyorum
    private Transform[] holes;       // kaçacağı delikler
    private bool chasing;            // false = dolaşıyor, true = kovalıyor
    private bool fleeing;            // koliyi düşürdü, deliğine dönüyor

    void Awake()
    {
        // Setup'tan önce lazım, o yüzden Start'ta değil burada
        agent = GetComponent<NavMeshAgent>();
        audioSource = GetComponent<AudioSource>();
    }

    void Start()
    {
        GameObject p = GameObject.FindWithTag("Player");
        if (p != null)
        {
            player = p.transform;
            carrier = p.GetComponent<BoxCarrier>();
        }
        GoToRandomPoint();
    }

    // spawner fareyi oluşturur oluşturmaz bunu çağırıyor
    public void Setup(Transform[] points, Transform[] holeList, float speed)
    {
        patrolPoints = points;
        holes = holeList;
        agent.speed = speed;
    }

    void Update()
    {
        if (player == null || !agent.isOnNavMesh) return;

        // kaçıyorsa: deliğe vardı mı, vardıysa yok ol
        if (fleeing)
        {
            if (Arrived()) Destroy(gameObject);
            return;
        }

        float distance = Vector3.Distance(transform.position, player.position);
        bool wants = carrier != null && carrier.IsCarrying();   // sadece koli taşıyanı istiyor

        // dolaşırken: istiyor ve yakın -> kovala
        if (!chasing && wants && distance < sightRange) chasing = true;

        // kovalarken: artık istemiyor ya da oyuncu kaçtı -> tekrar dolaş
        if (chasing && (!wants || distance > loseRange))
        {
            chasing = false;
            GoToRandomPoint();
        }

        if (chasing) agent.SetDestination(player.position);
        else if (Arrived()) GoToRandomPoint();
    }

    // oyuncuya değdi. elinde koli varsa düşür ve kaç
    void OnTriggerEnter(Collider other)
    {
        if (fleeing) return;
        BoxCarrier c = other.GetComponent<BoxCarrier>();
        if (c == null || !c.IsCarrying()) return;

        c.DropBox();
        if (audioSource != null && biteSound != null) audioSource.PlayOneShot(biteSound);
        Flee();
    }

    // en yakın deliği bul, oraya hızlıca koş
    void Flee()
    {
        fleeing = true;
        chasing = false;
        if (holes == null || holes.Length == 0) { Destroy(gameObject, 1f); return; }

        Transform nearest = holes[0];
        foreach (Transform h in holes)
        {
            if (Vector3.Distance(transform.position, h.position) < Vector3.Distance(transform.position, nearest.position))
                nearest = h;
        }
        agent.speed *= fleeSpeedBonus;
        agent.SetDestination(nearest.position);
        Destroy(gameObject, 6f);   // yolu kapalıysa (kepenk inikse) sonsuza kadar koşmasın
    }

    // devriye noktalarından rastgele birine git
    void GoToRandomPoint()
    {
        if (patrolPoints == null || patrolPoints.Length == 0 || !agent.isOnNavMesh) return;
        int i = Random.Range(0, patrolPoints.Length);
        agent.SetDestination(patrolPoints[i].position);
    }

    // gittiği noktaya vardı mı
    bool Arrived()
    {
        return !agent.pathPending && agent.remainingDistance < 0.5f;
    }
}
