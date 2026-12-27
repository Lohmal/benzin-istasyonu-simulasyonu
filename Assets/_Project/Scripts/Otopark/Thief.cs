using UnityEngine;
using UnityEngine.AI;
using BenzinIstasyonu;

// otoparkta dolaşan hırsız. oyuncu yaklaşınca kaçar, sopayı yiyince devrilip kaybolur
public class Thief : MonoBehaviour
{
    [SerializeField] private float fleeRange = 5f;
    [SerializeField] private float fleeSpeed = 1.15f;   // kaçarken hız çarpanı, oyuncu yetişebilsin
    [SerializeField] private int reward = 5;            // vurunca düşürdüğü coin

    private const float FallTime = 0.45f;
    private const float LieTime = 0.9f;

    private NavMeshAgent agent;
    private Transform player;
    private Transform[] points;
    private float walkSpeed;
    private float nextDecision;
    private Vector3 pushDirection;
    private float hitTime = -1f;
    private float standY;                 // pivot gövdenin ortasında, yatarken yere iner
    private const float LieY = 0.45f;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        player = GameObject.FindWithTag("Player").transform;
    }

    public void Setup(Transform[] newPoints, float speed)
    {
        points = newPoints;
        walkSpeed = speed;
        agent.speed = speed;
        agent.SetDestination(points[Random.Range(0, points.Length)].position);
    }

    void Update()
    {
        if (hitTime >= 0f)
        {
            Fall();
            return;
        }

        bool fleeing = Vector3.Distance(transform.position, player.position) < fleeRange;
        agent.speed = fleeing ? walkSpeed * fleeSpeed : walkSpeed;

        if (fleeing && Time.time >= nextDecision)
        {
            nextDecision = Time.time + 0.5f;
            agent.SetDestination(SafestPoint());
        }
        else if (!agent.pathPending && agent.remainingDistance < 0.5f)
        {
            agent.SetDestination(points[Random.Range(0, points.Length)].position);
        }
    }

    // oyuncuya uzak olan ama yolu oyuncunun üstünden geçmeyen nokta
    private Vector3 SafestPoint()
    {
        Vector3 away = (transform.position - player.position).normalized;
        Vector3 best = points[0].position;
        float bestScore = float.MinValue;
        foreach (Transform point in points)
        {
            Vector3 way = point.position - transform.position;
            if (way.magnitude < 2f) continue;   // zaten oradayım
            float score = Vector3.Distance(point.position, player.position) + Vector3.Dot(way.normalized, away) * 15f;
            if (score <= bestScore) continue;
            bestScore = score;
            best = point.position;
        }
        return best;
    }

    // sopa yedi
    public void Hit()
    {
        if (hitTime >= 0f) return;
        hitTime = Time.time;
        gameObject.tag = "Untagged";   // bekçi ve oyuncu artık peşine düşmesin
        agent.enabled = false;
        standY = transform.position.y;
        pushDirection = transform.position - player.position;
        pushDirection.y = 0f;
        pushDirection.Normalize();
        transform.rotation = Quaternion.LookRotation(-pushDirection);
        CoinWallet.Add(reward);
    }

    // geriye doğru savrulup sırtüstü düşer, sonra küçülüp kaybolur
    private void Fall()
    {
        float t = Time.time - hitTime;
        float fall = Mathf.Clamp01(t / FallTime);
        Vector3 p = transform.position + pushDirection * ((1f - fall) * 5f * Time.deltaTime);
        p.y = Mathf.Lerp(standY, LieY, fall * fall);
        transform.position = p;
        transform.rotation = Quaternion.LookRotation(-pushDirection) * Quaternion.Euler(-85f * fall * fall, 0f, 0f);

        float shrink = (t - FallTime - LieTime) / 0.25f;
        if (shrink > 0f) transform.localScale = Vector3.one * Mathf.Clamp01(1f - shrink);
        if (shrink >= 1f) Destroy(gameObject);
    }
}
