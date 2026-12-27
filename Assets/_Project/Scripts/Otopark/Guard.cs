using UnityEngine;
using UnityEngine.AI;

public class Guard : MonoBehaviour
{
    [SerializeField] private Transform[] points;
    [SerializeField] private float sightRange = 8f;
    [SerializeField] private float loseRange = 12f;
    private NavMeshAgent agent;
    private GameObject target;
    private int next;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Start()
    {
        agent.SetDestination(points[next].position);
    }

    public void Setup(Transform[] newPoints, float speed)
    {
        points = newPoints;
        next = Random.Range(0, points.Length);
        agent.speed = speed;
    }

    void Update()
    {
        // hedef yoksa yakında hırsız ara
        if (target == null)
        {
            foreach (GameObject thief in GameObject.FindGameObjectsWithTag("Thief"))
            {
                if (thief != gameObject && Vector3.Distance(transform.position, thief.transform.position) < sightRange)
                    target = thief;
            }
        }

        if (target != null)
        {
            float distance = Vector3.Distance(transform.position, target.transform.position);

            if (distance < 1.5f)                          // yakaladı
            {
                target.GetComponent<Thief>().Caught(transform.position);
                target = null;
            }
            else if (distance > loseRange) target = null;  // kaçırdı
            else agent.SetDestination(target.transform.position);
        }
        else if (!agent.pathPending && agent.remainingDistance < 0.5f)
        {
            next = (next + 1) % points.Length;
            agent.SetDestination(points[next].position);
        }
    }
}