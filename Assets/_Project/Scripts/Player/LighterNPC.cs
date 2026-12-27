using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using TMPro;

/// <summary>
/// Çakmaklı adam: günün ortasında benzinliğe gelir ve çakmağını yakar. Oyuncu yanına gidip E ile
/// uzaklaştırır; kenardan dolaşıp çıkışa yürür ve gider. Günde bir kez gelir.
/// </summary>
public class LighterNPC : MonoBehaviour
{
    [Header("Geliş")]
    [SerializeField] private Transform stationEntryPoint;      // benzinlikte duracağı nokta
    [SerializeField] private float entrySpeed = 2.2f;
    [Tooltip("Gün başladıktan kaç saniye sonra gelir")]
    [SerializeField] private float arriveDelay = 40f;

    [Tooltip("Çakmağı yanarken her bu kadar saniyede bir yıldız düşer")]
    [SerializeField] private float penaltyInterval = 10f;

    [Header("Çakmak ve uyarı")]
    [SerializeField] private GameObject warningIconObj;        // başının üstündeki rozet
    [SerializeField] private GameObject lighterObj;            // elindeki yanan çakmak
    [SerializeField] private GameObject body;                  // gelene kadar görünmeyen gövde

    [Header("UI bildirimi")]
    [SerializeField] private GameObject warningBannerObj;
    [SerializeField] private TMP_Text warningBannerText;
    [SerializeField] private string enterWarningMessage = "Benzinliğe çakmak giremez! Uzaklaştırmazsan yıldızın düşer.";

    [Header("Uzaklaştırma rotası (kenardan dolaşma)")]
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private Transform[] exitWaypoints;
    [SerializeField] private Transform safeExitPoint;
    [SerializeField] private float escortSpeed = 3.5f;
    [SerializeField] private float waypointReachDistance = 0.9f;
    [SerializeField] private float interactDistance = 4.5f;

    private Transform player;
    private bool hasLighter;

    private IEnumerator Start()
    {
        player = GameObject.FindWithTag("Player").transform;
        SetLighter(false);
        SetBanner(false, "");
        SetVisible(false);
        yield return new WaitForSeconds(arriveDelay);

        // yoldan gelir, benzinlikte durup çakmağını yakar
        agent.Warp(safeExitPoint.position);
        SetVisible(true);
        yield return WalkTo(stationEntryPoint.position, entrySpeed);
        SetLighter(true);
        SetBanner(true, enterWarningMessage);

        float penaltyTimer = penaltyInterval;
        while (Time.timeScale == 0f || !PlayerNear() || Keyboard.current == null || !Keyboard.current.eKey.wasPressedThisFrame)
        {
            penaltyTimer -= Time.deltaTime;
            if (penaltyTimer <= 0f)
            {
                penaltyTimer = penaltyInterval;
                BenzinIstasyonu.Olaylar.Bildir(BenzinIstasyonu.Olay.CakmakBekliyor);
            }
            yield return null;
        }

        SetLighter(false);
        SetBanner(true, "Teşekkürler, çakmaklı kişi gidiyor.");
        StartCoroutine(HideBanner(2.5f));
        foreach (Transform point in exitWaypoints)
            if (point != null) yield return WalkTo(point.position, escortSpeed);
        yield return WalkTo(safeExitPoint.position, escortSpeed);
        SetVisible(false);
    }

    private IEnumerator WalkTo(Vector3 target, float speed)
    {
        agent.speed = speed;
        agent.SetDestination(target);
        while (agent.pathPending || agent.remainingDistance > waypointReachDistance) yield return null;
        agent.ResetPath();
    }

    private bool PlayerNear()
    {
        return Vector3.Distance(transform.position, player.position) <= interactDistance;
    }

    private void SetVisible(bool visible)
    {
        body.SetActive(visible);
        GetComponent<Collider>().enabled = visible;
    }

    private void SetLighter(bool lit)
    {
        hasLighter = lit;
        warningIconObj.SetActive(lit);
        lighterObj.SetActive(lit);
    }

    private void SetBanner(bool active, string message)
    {
        warningBannerObj.SetActive(active);
        warningBannerText.text = message;
    }

    private IEnumerator HideBanner(float delay)
    {
        yield return new WaitForSeconds(delay);
        SetBanner(false, "");
    }

    private void OnGUI()
    {
        if (hasLighter && PlayerNear()) InteractHint.Draw(transform.position + Vector3.up * 1.4f, "[E] Uzaklaştır");
    }
}
