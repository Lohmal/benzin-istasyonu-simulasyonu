using UnityEngine;
using UnityEngine.InputSystem;
using BenzinIstasyonu;

// depodan markete giden yolda arada bir yağ birikintisi çıkarıyor
// koliyle basarsan DropHazard kolileri düşürüyor. etrafından geçebilir ya da E'ye basılı tutup temizleyebilirsin
// depo görevlisi BoxCarrier kullanmadığı için etkilenmiyor
public class OilSpawner : MonoBehaviour
{
    [SerializeField] private GameObject spill;          // birikinti + levha
    [SerializeField] private Transform[] points;        // çıkabileceği yerler
    [SerializeField] private float minWait = 25f;
    [SerializeField] private float maxWait = 45f;
    [SerializeField] private float cleanTime = 1.5f;    // E'ye kaç saniye basılı tutulacak
    [SerializeField] private float cleanDistance = 1.8f;
    [SerializeField] private int reward = 3;            // temizleyince kazanılan coin

    private const float GrowTime = 0.5f;
    private const float PlayerGap = 4f;                 // oyuncunun ayağının dibinde çıkmasın

    private BoxCarrier player;
    private InputAction cleanAction;
    private Vector3 fullSize;
    private float timer;
    private float age;
    private float cleaned;

    void Awake()
    {
        player = FindAnyObjectByType<BoxCarrier>();
        cleanAction = InputSystem.actions.FindAction("Interact");
        fullSize = spill.transform.localScale;
        Hide();
    }

    void Update()
    {
        if (!spill.activeSelf)
        {
            timer -= Time.deltaTime;
            if (timer <= 0f) Spawn();
            return;
        }

        age += Time.deltaTime;
        spill.transform.localScale = fullSize * Mathf.Clamp01(age / GrowTime);

        // elim doluyken temizleyemem, önce koliyi bırakmam lazım
        if (!PlayerNear() || player.IsCarrying() || !cleanAction.IsPressed())
        {
            cleaned = 0f;
            return;
        }

        cleaned += Time.deltaTime;
        if (cleaned < cleanTime) return;
        CoinWallet.Add(reward);
        Olaylar.Bildir(Olay.YagTemizlendi);
        Hide();
    }

    private void Spawn()
    {
        Transform point = points[Random.Range(0, points.Length)];
        if (Vector3.Distance(point.position, player.transform.position) < PlayerGap) return; // sonraki karede yine dener
        spill.transform.SetPositionAndRotation(point.position, point.rotation);
        spill.transform.localScale = Vector3.zero;
        spill.SetActive(true);
        age = 0f;
    }

    private void Hide()
    {
        spill.SetActive(false);
        timer = Random.Range(minWait, maxWait);
        cleaned = 0f;
    }

    private bool PlayerNear()
    {
        return Vector3.Distance(spill.transform.position, player.transform.position) < cleanDistance;
    }

    void OnGUI()
    {
        if (!spill.activeSelf || !PlayerNear()) return;
        Vector3 place = spill.transform.position + Vector3.up;
        if (cleaned > 0f) InteractHint.DrawProgress(place, cleaned / cleanTime, "Temizleniyor");
        else InteractHint.Draw(place, player.IsCarrying() ? "Kaygan! Etrafından geç" : "[E] Basılı tut: Temizle");
    }
}
