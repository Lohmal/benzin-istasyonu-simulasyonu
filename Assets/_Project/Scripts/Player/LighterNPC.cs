using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using TMPro; // TextMeshPro kullanýyorsan

public class LighterNPC : MonoBehaviour
{
    [Header("Giriþ & Benzinlik Alaný")]
    [SerializeField] private Transform stationEntryPoint;      // NPC'nin benzinliðe gireceði nokta (opsiyonel)
    [SerializeField] private float entrySpeed = 2.2f;
    [SerializeField] private string stationZoneTag = "StationZone";

    [Header("Çakmak & Uyarý Ýkonu")]
    [SerializeField] private bool startWithLighter = false;    // Benzinliðe girince açýlacaksa false kalsýn
    [SerializeField] private GameObject warningIconObj;        // WarningAnchor / Square

    [Header("UI Bildirimi")]
    [SerializeField] private GameObject warningBannerObj;      // Ekrandaki bildiri paneli/yazýsý
    [SerializeField] private TMP_Text warningBannerText;
    [SerializeField] private string enterWarningMessage = "Benzinliðe çakmak giremez! Hemen uzaklaþtýr [E]";
    [SerializeField] private string nearPromptMessage = "Çakmaklý kiþiyi uzaklaþtýrmak için [E] bas";

    [Header("Uzaklaþtýrma Rotasý (Kenardan Dolaþma)")]
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private Transform[] exitWaypoints;        // Örn: Kenar 1, Kenar 2, en son SafeExitPoint
    [SerializeField] private Transform safeExitPoint;
    [SerializeField] private float escortSpeed = 3.5f;
    [SerializeField] private float waypointReachDistance = 0.9f;
    [SerializeField] private float interactDistance = 4.5f;

    private Transform player;
    private bool hasLighter;
    private bool insideStation;
    private bool beingEscorted;
    private int waypointIndex;

    void Awake()
    {
        if (agent == null) agent = GetComponent<NavMeshAgent>();
    }

    void Start()
    {
        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null) player = playerObj.transform;

        hasLighter = startWithLighter;
        UpdateWarningVisual();
        SetBanner(false, "");

        if (agent != null && agent.isOnNavMesh && stationEntryPoint != null)
        {
            agent.speed = entrySpeed;
            agent.SetDestination(stationEntryPoint.position);
        }
    }

    void Update()
    {
        if (agent == null || !agent.isOnNavMesh) return;

        // Uzaklaþtýrma sýrasýndaki ara noktalarý takip et
        if (beingEscorted)
        {
            FollowExitRoute();
            return;
        }

        // Uyarý ve oyuncu bildirimi
        if (hasLighter && insideStation)
        {
            float dist = player != null ? Vector3.Distance(transform.position, player.position) : Mathf.Infinity;

            if (dist <= interactDistance)
            {
                SetBanner(true, nearPromptMessage);

                if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
                {
                    StartEscortToExit();
                }
            }
            else
            {
                SetBanner(true, enterWarningMessage);
            }
        }
    }

    public void StartEscortToExit()
    {
        if (agent == null || !agent.isOnNavMesh) return;

        beingEscorted = true;
        insideStation = false;
        waypointIndex = 0;
        agent.speed = escortSpeed;

        SetBanner(true, "Çakmaklý kiþi güvenli alana yönlendiriliyor...");
        MoveToCurrentWaypoint();
    }

    private void FollowExitRoute()
    {
        if (agent.pathPending) return;

        if (agent.remainingDistance <= waypointReachDistance)
        {
            if (exitWaypoints != null && waypointIndex < exitWaypoints.Length - 1)
            {
                waypointIndex++;
                MoveToCurrentWaypoint();
            }
            else if (safeExitPoint != null && Vector3.Distance(transform.position, safeExitPoint.position) > waypointReachDistance)
            {
                agent.SetDestination(safeExitPoint.position);
            }
            else
            {
                CompleteEscort();
            }
        }
    }

    private void MoveToCurrentWaypoint()
    {
        if (exitWaypoints != null && exitWaypoints.Length > 0 && exitWaypoints[waypointIndex] != null)
        {
            agent.SetDestination(exitWaypoints[waypointIndex].position);
        }
        else if (safeExitPoint != null)
        {
            agent.SetDestination(safeExitPoint.position);
        }
    }

    private void CompleteEscort()
    {
        beingEscorted = false;
        hasLighter = false;
        UpdateWarningVisual();
        agent.ResetPath();
        StartCoroutine(HideBannerAfterDelay(2f, "Güvenli alana çýkarýldý."));
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!beingEscorted && other.CompareTag(stationZoneTag))
        {
            insideStation = true;
            hasLighter = true;
            UpdateWarningVisual();
            SetBanner(true, enterWarningMessage);

            // Benzinliðe girince ortada durmasýn diye istersen rotayý durdur
            if (agent != null && agent.isOnNavMesh)
            {
                agent.ResetPath();
            }
        }

        if (beingEscorted && (other.transform == safeExitPoint || other.CompareTag("SafeExit")))
        {
            CompleteEscort();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(stationZoneTag))
        {
            insideStation = false;
        }
    }

    private void UpdateWarningVisual()
    {
        if (warningIconObj != null) warningIconObj.SetActive(hasLighter);
    }

    private void SetBanner(bool active, string message)
    {
        if (warningBannerObj != null) warningBannerObj.SetActive(active);
        if (warningBannerText != null && !string.IsNullOrEmpty(message))
        {
            warningBannerText.text = message;
        }
    }

    private IEnumerator HideBannerAfterDelay(float delay, string finalMessage)
    {
        SetBanner(true, finalMessage);
        yield return new WaitForSeconds(delay);
        if (!hasLighter && !beingEscorted)
        {
            SetBanner(false, "");
        }
    }
}