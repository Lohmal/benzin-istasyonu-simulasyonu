using UnityEngine;

namespace BenzinIstasyonu
{
    /// <summary>
    /// Depo görevlisi: depodaki koli noktalarından koliyi alır, yol noktalarından geçerek
    /// marketteki rafa götürür ve geri döner. Geliştirme ağacından alınınca çalışmaya başlar.
    /// </summary>
    public class DepoWorker : MonoBehaviour
    {
        [Tooltip("Kolilerin çıktığı noktalar (BoxSpawner)")]
        [SerializeField] BoxSpawner[] boxPads;

        [Tooltip("Depodan rafa giden yol; ilk nokta depo tarafı, son nokta raf önü")]
        [SerializeField] Transform[] route;

        [SerializeField] ShelfDropZone shelf;
        [SerializeField] Transform carryPoint;
        [SerializeField] float speed = 3.5f;

        [Tooltip("Gövde animasyonu (yürürken MoveSpeed alır)")]
        [SerializeField] Animator animator;

        /// <summary>Geliştirme ağacından hızlanır.</summary>
        public float SpeedMultiplier { get; set; } = 1f;

        ProductBox carried;
        BoxSpawner targetPad;
        int index;     // route üzerindeki sıradaki nokta
        bool goingOut; // true: rafa gidiyor, false: depoya dönüyor

        void Update()
        {
            Vector3 target;
            if (carried == null && !goingOut)
            {
                // dönüş bitti: kolisi olan bir nokta seç ve yanına yürü
                if (index > 0) target = route[index].position;
                else
                {
                    if (targetPad == null || targetPad.GetComponentInChildren<ProductBox>() == null) targetPad = FindPadWithBox();
                    if (targetPad == null) { SetSpeed(0f); return; } // koli yok, bekle
                    target = targetPad.transform.position;
                    if (MoveTo(target)) PickUp(targetPad.GetComponentInChildren<ProductBox>());
                    return;
                }
            }
            else target = route[index].position;

            if (!MoveTo(target)) return;

            // bir yol noktasına vardı
            if (goingOut)
            {
                if (index < route.Length - 1) index++;
                else
                {
                    shelf.Deliver(carried);
                    carried = null;
                    goingOut = false;
                }
            }
            else if (index > 0) index--;
        }

        BoxSpawner FindPadWithBox()
        {
            foreach (BoxSpawner pad in boxPads)
                if (pad != null && pad.GetComponentInChildren<ProductBox>() != null) return pad;
            return null;
        }

        void PickUp(ProductBox box)
        {
            if (box == null) return;
            box.PickUp(carryPoint);
            carried = box;
            goingOut = true;
            index = 0;
        }

        // hedefe doğru yürür; vardıysa true
        bool MoveTo(Vector3 target)
        {
            target.y = transform.position.y;
            Vector3 to = target - transform.position;
            if (to.magnitude < 0.15f) { SetSpeed(0f); return true; }
            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(to), 720f * Time.deltaTime);
            transform.position = Vector3.MoveTowards(transform.position, target, speed * SpeedMultiplier * Time.deltaTime);
            SetSpeed(speed * SpeedMultiplier);
            return false;
        }

        void SetSpeed(float s)
        {
            if (animator != null) animator.SetFloat("MoveSpeed", s);
        }
    }
}
