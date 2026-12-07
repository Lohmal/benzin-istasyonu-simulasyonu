using UnityEngine;

namespace BenzinIstasyonu
{
    /// <summary>
    /// W09 slaytındaki PlayerAnimator'ın araba hali: arabanın yoldaki hızını ölçer ve
    /// Animator'ın "MoveSpeed" parametresine yazar. Araba ilerlerken Araba_Sur klibi
    /// oynar (gövde hafifçe genişleyip eski haline döner), durunca Araba_Dur'a geçer.
    /// </summary>
    public class CarAnimator : MonoBehaviour
    {
        // Araba_Sur klibini oynatan Animator (arabanın kökünde durur, sadece görsel çocukları ölçekler)
        [SerializeField] private Animator animator;

        private Vector3 lastPosition;

        void Start()
        {
            if (animator == null) animator = GetComponent<Animator>();
            lastPosition = transform.position;
        }

        void Update()
        {
            if (animator == null || Time.deltaTime <= 0f) return;

            // Araba Rigidbody hızıyla değil, CarPathFollower tarafından Transform ile taşınıyor;
            // bu yüzden hızı bir önceki kareden bu yana gidilen yoldan ölçüyoruz.
            Vector3 moved = transform.position - lastPosition;
            moved.y = 0f;
            lastPosition = transform.position;

            animator.SetFloat("MoveSpeed", moved.magnitude / Time.deltaTime);
        }
    }
}
