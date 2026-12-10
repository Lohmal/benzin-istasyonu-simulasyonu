using UnityEngine;

namespace BenzinIstasyonu
{
    /// <summary>
    /// Oyuncunun gövde animasyonunu sürer: hızını Animator'daki MoveSpeed'e yazar,
    /// zıplayınca Jump tetiğini ateşler. Animator, ayak hizasındaki Visual çocuğunda durur.
    /// </summary>
    public class PlayerAnimator : MonoBehaviour
    {
        [Tooltip("Visual çocuğundaki Animator")]
        [SerializeField] Animator animator;

        CharacterController controller;

        void Awake()
        {
            controller = GetComponent<CharacterController>();
        }

        void Update()
        {
            // yerdeki hız: zıplama ve düşüş yürüme sayılmaz
            Vector3 v = controller.velocity;
            v.y = 0f;
            animator.SetFloat("MoveSpeed", v.magnitude);
        }

        // PlayerMovement zıpladığı anda çağırır
        public void Jumped()
        {
            animator.SetTrigger("Jump");
        }
    }
}
