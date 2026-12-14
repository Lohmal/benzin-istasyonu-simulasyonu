using UnityEngine;

namespace BenzinIstasyonu
{
    /// <summary>
    /// Karakterin gövde animasyonunu sürer: yerdeki hızını Animator'daki MoveSpeed'e yazar,
    /// zıplayınca Jump tetiğini ateşler. Oyuncu, personel ve müşteriler ortak kullanır;
    /// hız konum farkından ölçülür, böylece hareket scripti ne olursa olsun çalışır.
    /// </summary>
    public class PlayerAnimator : MonoBehaviour
    {
        [Tooltip("Visual çocuğundaki Animator")]
        [SerializeField] Animator animator;

        Vector3 last;

        void OnEnable()
        {
            last = transform.position;
        }

        void Update()
        {
            if (Time.deltaTime <= 0f) return;
            Vector3 v = (transform.position - last) / Time.deltaTime;
            last = transform.position;
            v.y = 0f; // zıplama ve düşüş yürüme sayılmaz
            animator.SetFloat("MoveSpeed", v.magnitude, 0.08f, Time.deltaTime);
        }

        // PlayerMovement zıpladığı anda çağırır
        public void Jumped()
        {
            animator.SetTrigger("Jump");
        }
    }
}
