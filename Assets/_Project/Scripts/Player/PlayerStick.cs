using UnityEngine;
using UnityEngine.InputSystem;

namespace BenzinIstasyonu
{
    /// <summary>
    /// Yakında hırsız varken oyuncu eline sopa alır; F ile sallar, menzildeki hırsızı devirir.
    /// Hırsız yokken de boşa sallanabilir.
    /// Elinde koli varken sopa çıkmaz.
    /// </summary>
    public class PlayerStick : MonoBehaviour
    {
        [Tooltip("Sağ kol; sopa tutarken animasyonun üstüne yazılır")]
        [SerializeField] Transform arm;
        [Tooltip("Omuz hizasındaki pivot, sopa bunun çocuğu")]
        [SerializeField] Transform stickPivot;
        [SerializeField] AudioSource speaker;
        [SerializeField] AudioClip hitSound;
        [SerializeField] AudioClip swingSound;

        [Tooltip("Hırsız bu kadar yakındayken sopa ele gelir")]
        [SerializeField] float drawRange = 9f;
        [SerializeField] float hitRange = 2.4f;
        [SerializeField] float swingTime = 0.35f;

        // kolun omuzdan açısı: -90 öne uzanır, -170 başın üstü
        const float HoldAngle = -55f, RaisedAngle = -165f, StruckAngle = -30f;

        /// <summary>Kıyafet penceresinde sopa denenirken elde görünsün.</summary>
        public bool Goster { get; set; }

        BoxCarrier carrier;
        Thief target;
        float swing = 1f; // 0..1 sallama, 1 = bitti

        void Awake()
        {
            carrier = GetComponent<BoxCarrier>();
            stickPivot.gameObject.SetActive(false);
        }

        void Update()
        {
            target = NearestThief();
            if (swing < 1f) swing += Time.deltaTime / swingTime;
            bool swingNow = Time.timeScale > 0f && !Goster && !carrier.IsCarrying() && swing >= 1f
                && Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame;
            if (swingNow) swing = 0f;
            bool draw = Goster || !carrier.IsCarrying() && (target != null || swing < 1f);
            if (stickPivot.gameObject.activeSelf != draw) stickPivot.gameObject.SetActive(draw);
            if (!swingNow) return;

            speaker.PlayOneShot(swingSound);
            if (!InRange()) return;
            Vector3 look = target.transform.position - transform.position;
            look.y = 0f;
            transform.rotation = Quaternion.LookRotation(look);
            target.Hit();
            speaker.PlayOneShot(hitSound);
        }

        // Animator'dan sonra: sopa tutan kol yürüme sallanmasına uymasın
        void LateUpdate()
        {
            if (!stickPivot.gameObject.activeSelf) return;
            float angle = Goster ? StruckAngle : swing >= 1f ? HoldAngle
                : swing < 0.25f ? Mathf.Lerp(HoldAngle, RaisedAngle, swing / 0.25f)
                : swing < 0.55f ? Mathf.Lerp(RaisedAngle, StruckAngle, (swing - 0.25f) / 0.3f)
                : Mathf.Lerp(StruckAngle, HoldAngle, (swing - 0.55f) / 0.45f);
            arm.localRotation = stickPivot.localRotation = Quaternion.Euler(angle, 0f, 0f);
        }

        Thief NearestThief()
        {
            Thief best = null;
            float bestDistance = drawRange;
            foreach (GameObject go in GameObject.FindGameObjectsWithTag("Thief"))
            {
                float d = Vector3.Distance(transform.position, go.transform.position);
                if (d >= bestDistance) continue;
                bestDistance = d;
                best = go.GetComponent<Thief>();
            }
            return best;
        }

        bool InRange() => target != null && Vector3.Distance(transform.position, target.transform.position) < hitRange;

        void OnGUI()
        {
            if (!InRange()) return;
            InteractHint.Draw(target.transform.position + Vector3.up * 1.2f, carrier.IsCarrying() ? "Önce koliyi bırak" : "[F] Vur");
        }
    }
}
