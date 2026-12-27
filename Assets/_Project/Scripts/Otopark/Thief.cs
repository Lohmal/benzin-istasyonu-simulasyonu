using UnityEngine;
using UnityEngine.AI;
using TMPro;
using BenzinIstasyonu;

// otoparkın coin alanındaki paraları çalıp kaçan hırsız
// oyuncu yaklaşınca kaçar. sopayı yerse ya da bekçi yakalarsa çaldığı geri gelir, kapıya ulaşırsa para gider
public class Thief : MonoBehaviour
{
    [SerializeField] private float fleeRange = 5f;
    [SerializeField] private float fleeSpeed = 1.15f;   // kaçarken hız çarpanı, oyuncu yetişebilsin
    [SerializeField] private int reward = 5;            // oyuncu vurunca çalınanın üstüne eklenen ödül
    [SerializeField] private int maxCoins = 3;          // en fazla kaç coin alır
    [SerializeField] private float lootDelay = 5f;      // önce biraz dolaşır, oyuncu fark etsin
    [SerializeField] protected TMP_Text label;

    private const float FallTime = 0.45f;
    private const float LieTime = 0.9f;
    private const float LieY = 0.45f;
    private const float LootRadius = 5f;

    protected NavMeshAgent agent;
    private Transform player;
    private Transform[] points;
    protected Transform[] exits;
    private Transform lootArea;
    protected float walkSpeed;
    private float lootTime;
    private float nextDecision;
    protected int stolenCoins;
    protected int stolenValue;
    protected bool escaping;

    private Vector3 pushDirection;
    private float hitTime = -1f;
    private float standY;       // pivot gövdenin ortasında, yatarken yere iner

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        player = GameObject.FindWithTag("Player").transform;
    }

    public void Setup(Transform[] newPoints, Transform[] newExits, Transform newLootArea, float speed)
    {
        points = newPoints;
        exits = newExits;
        lootArea = newLootArea;
        walkSpeed = speed;
        lootTime = Time.time + lootDelay;
        agent.SetDestination(RandomPoint());
    }

    void Update()
    {
        if (hitTime >= 0f)
        {
            Fall();
            return;
        }
        Think();
    }

    protected virtual void Think()
    {
        bool chased = Vector3.Distance(transform.position, player.position) < fleeRange;
        agent.speed = chased || escaping ? walkSpeed * fleeSpeed : walkSpeed;
        if (Time.time < nextDecision || agent.pathPending) return;
        nextDecision = Time.time + 0.4f;

        if (escaping)
        {
            if (Arrived()) Escape();
            else if (chased) agent.SetDestination(Safest(exits));
            return;
        }
        if (chased)
        {
            // cebi doluyken kovalanırsa kalan parayı bırakıp kaçar
            if (stolenCoins > 0) RunAway();
            else agent.SetDestination(Safest(points));
            return;
        }

        CoinPickup coin = Time.time < lootTime ? null : NearestCoin();
        if (coin != null)
        {
            agent.SetDestination(coin.transform.position);
            if (FlatDistance(coin.transform.position) < 1f) Take(coin);
        }
        else if (stolenCoins > 0) RunAway();
        else if (Arrived()) agent.SetDestination(RandomPoint());
    }

    private void Take(CoinPickup coin)
    {
        stolenCoins++;
        stolenValue += coin.Value;
        Destroy(coin.gameObject);
        label.text = stolenValue + " coin";
        if (stolenCoins == 1) Say("Hırsız para çalıyor!");
        if (stolenCoins >= maxCoins) RunAway();
    }

    protected void RunAway()
    {
        escaping = true;
        agent.SetDestination(Safest(exits));
    }

    protected virtual string EscapeText => "Hırsız " + stolenValue + " coin çaldı!";

    private void Escape()
    {
        Say(EscapeText);
        Olaylar.Bildir(Olay.HirsizKacti);
        Destroy(gameObject);
    }

    // sopa yedi
    public void Hit()
    {
        if (hitTime < 0f) Olaylar.Bildir(Olay.HirsizYakalandi);
        KnockDown(player.position, reward, "Hırsızı yakaladın!  +" + (stolenValue + reward));
    }

    // bekçi yakaladı: ödül yok, sadece çalınan geri gelir
    public void Caught(Vector3 guard)
    {
        KnockDown(guard, 0, stolenValue > 0 ? "Bekçi " + stolenValue + " coin'i kurtardı" : "");
    }

    private void KnockDown(Vector3 attacker, int bonus, string message)
    {
        if (hitTime >= 0f) return;
        hitTime = Time.time;
        gameObject.tag = "Untagged";   // bekçi ve oyuncu artık peşine düşmesin
        pushDirection = transform.position - attacker;
        pushDirection.y = 0f;
        pushDirection.Normalize();
        agent.enabled = false;
        standY = transform.position.y;
        label.text = "";
        if (stolenValue + bonus > 0) CoinWallet.Add(stolenValue + bonus);
        if (message != "") Say(message);
    }

    // geriye doğru savrulup sırtüstü düşer, sonra küçülüp kaybolur
    private void Fall()
    {
        float t = Time.time - hitTime;
        float fall = Mathf.Clamp01(t / FallTime);
        Vector3 p = transform.position;
        Vector3 ground = new Vector3(p.x, 0.1f, p.z);
        Vector3 push = pushDirection * ((1f - fall) * 5f * Time.deltaTime);
        // arkasında araba ya da duvar varsa savrulmadan olduğu yere düşer
        if (!NavMesh.Raycast(ground, ground + push, out _, NavMesh.AllAreas)) p += push;
        p.y = Mathf.Lerp(standY, LieY, fall * fall);
        transform.position = p;
        transform.rotation = Quaternion.LookRotation(-pushDirection) * Quaternion.Euler(-85f * fall * fall, 0f, 0f);

        float shrink = (t - FallTime - LieTime) / 0.25f;
        if (shrink > 0f) transform.localScale = Vector3.one * Mathf.Clamp01(1f - shrink);
        if (shrink >= 1f) Destroy(gameObject);
    }

    private CoinPickup NearestCoin()
    {
        CoinPickup best = null;
        float bestDistance = float.MaxValue;
        foreach (CoinPickup coin in FindObjectsByType<CoinPickup>(FindObjectsSortMode.None))
        {
            if (!coin.GetComponent<Collider>().enabled) continue;   // oyuncu toplamış, ona uçuyor
            if (Vector3.Distance(coin.transform.position, lootArea.position) > LootRadius) continue;
            float d = FlatDistance(coin.transform.position);
            if (d >= bestDistance) continue;
            bestDistance = d;
            best = coin;
        }
        return best;
    }

    // oyuncuya uzak olan ama yolu oyuncunun üstünden geçmeyen nokta
    private Vector3 Safest(Transform[] options)
    {
        Vector3 away = (transform.position - player.position).normalized;
        Vector3 best = options[0].position;
        float bestScore = float.MinValue;
        foreach (Transform option in options)
        {
            Vector3 way = option.position - transform.position;
            float score = Vector3.Distance(option.position, player.position) + Vector3.Dot(way.normalized, away) * 15f;
            if (score <= bestScore) continue;
            bestScore = score;
            best = option.position;
        }
        return best;
    }

    private Vector3 RandomPoint()
    {
        return points[Random.Range(0, points.Length)].position;
    }

    private bool Arrived()
    {
        return agent.remainingDistance < 0.6f;
    }

    protected float FlatDistance(Vector3 p)
    {
        p.y = transform.position.y;
        return Vector3.Distance(transform.position, p);
    }

    protected static void Say(string text)
    {
        Juice juice = FindAnyObjectByType<Juice>();
        if (juice != null) juice.ShowBanner(text);
    }
}
