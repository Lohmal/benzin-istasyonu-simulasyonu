using UnityEngine;

public class ArabaAnimator : MonoBehaviour
{
    // Animator kasada (Body) duruyor
    [SerializeField] private Animator animator;

    private Vector3 oncekiKonum;

    void Start()
    {
        // Spawner bu script'i kodla eklediği için slot boş gelebilir
        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        oncekiKonum = transform.position;
    }

    void Update()
    {
        if (animator == null) return;

        // Araba kinematic, transform ile gidiyor: linearVelocity hep 0
        // Bu yüzden hızı iki kare arasındaki konum farkından ölçüyoruz
        Vector3 fark = transform.position - oncekiKonum;
        fark.y = 0f;

        float hiz = 0f;
        if (Time.deltaTime > 0f)
            hiz = fark.magnitude / Time.deltaTime;

        animator.SetFloat("MoveSpeed", hiz);

        oncekiKonum = transform.position;
    }

    // ArabaHareket yıkama başlayınca çağırır
    public void YikamaBasladi()
    {
        if (animator == null) return;
        animator.SetBool("Yikaniyor", true);
    }

    // ArabaHareket yıkama bitince çağırır
    public void YikamaBitti()
    {
        if (animator == null) return;
        animator.SetBool("Yikaniyor", false);
        animator.SetTrigger("Temiz");
    }
}