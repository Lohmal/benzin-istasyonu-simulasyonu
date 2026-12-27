using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class OtoAraba : MonoBehaviour
{
    [HideInInspector] public Transform[] yol;
    [HideInInspector] public Transform[] yol2;  // ikinci park yerine giden rota (aynı uzunlukta)

    public float hiz = 5f;
    public float yolHizi = 10f;
    public float donusHizi = 120f;
    public int kapiOnuIndex = 0;       // bariyer trigger'ının içindeki nokta
    public float kapiBeklemeSuresi = 1.5f;
    public int parkIndex = 2;          // park yerindeki nokta
    public float parkSuresi = 10f;
    [Tooltip("Park yeri doluyken bu noktada bekler")]
    public int bekleIndex = 0;

    // her park yerine aynı anda tek araba girsin
    static readonly OtoAraba[] parktaki = new OtoAraba[2];
    int yerim = -1;

    // giriş ve çıkış yolları kesişiyor: park koridorunda aynı anda tek araba hareket eder
    static OtoAraba koridordaki;

    BenzinIstasyonu.TrafikAraci trafik;

    void Awake()
    {
        trafik = gameObject.AddComponent<BenzinIstasyonu.TrafikAraci>();
        var rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
        // yürüme haritasında yer kaplar: hırsız ve bekçi içinden geçmesin
        var kutu = GetComponent<BoxCollider>();
        var engel = gameObject.AddComponent<UnityEngine.AI.NavMeshObstacle>();
        engel.center = kutu.center;
        engel.size = kutu.size;
        engel.carving = true;
        engel.carveOnlyStationary = false;
    }

    void Start()
    {
        StartCoroutine(Git());
    }

    IEnumerator Git()
    {
        for (int i = 0; i < yol.Length; i++)
        {
            Vector3 hedef = yol[i].position;
            hedef.y = transform.position.y;
            float h = i == 0 || i == yol.Length - 1 ? yolHizi : hiz; // ilk ve son parça büyük yol

            while (Vector3.Distance(transform.position, hedef) > 0.3f)
            {
                if (trafik.OnuKapali()) { yield return null; continue; }

                Vector3 yon = hedef - transform.position;
                Quaternion bakis = Quaternion.LookRotation(yon);
                transform.rotation = Quaternion.RotateTowards(
                    transform.rotation, bakis, donusHizi * Time.deltaTime);
                transform.position = Vector3.MoveTowards(
                    transform.position, hedef, h * Time.deltaTime);
                yield return null;
            }

            if (i == bekleIndex)
            {
                int yerSayisi = yol2 != null && yol2.Length == yol.Length ? 2 : 1;
                while (yerim < 0)
                {
                    for (int y = 0; y < yerSayisi && yerim < 0; y++)
                        if (parktaki[y] == null) { parktaki[y] = this; yerim = y; }
                    if (yerim < 0) yield return null;
                }
                if (yerim == 1) yol = yol2;
                while (koridordaki != null) yield return null;
                koridordaki = this;
            }
            if (i == kapiOnuIndex) yield return new WaitForSeconds(kapiBeklemeSuresi);
            if (i == parkIndex)
            {
                koridordaki = null;
                yield return new WaitForSeconds(parkSuresi);
                while (koridordaki != null) yield return null;
                koridordaki = this;
                parktaki[yerim] = null;
            }
            if (i == parkIndex + 3) koridordaki = null; // çıkış şeridine vardı, sıradaki girebilir
        }

        Destroy(gameObject);
    }
}
