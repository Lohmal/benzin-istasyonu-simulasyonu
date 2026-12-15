using UnityEngine;

namespace BenzinIstasyonu
{
    /// <summary>
    /// Müşteriye doğduğunda rastgele gömlek, pantolon, ten, saç modeli ve saç rengi verir.
    /// Malzemeleri kopyalamaz, MaterialPropertyBlock ile renk basar.
    /// </summary>
    public class CustomerLook : MonoBehaviour
    {
        [SerializeField] Renderer[] gomlek;
        [SerializeField] Renderer[] pantolon;
        [SerializeField] Renderer[] ten;
        [Tooltip("Saç modelleri; biri açılır")]
        [SerializeField] Renderer[] saclar;

        // GDD: karakterler sarı, yeşil, kırmızı ve griden kaçınır; mor personelin rengi
        static readonly Color[] GomlekRenk = { H("E06FA8"), H("2B3A67"), H("8B5A3C"), H("6FA8E0"), H("3E8FA8"), H("C0703A"), H("D9D4CC"), H("1F5FA8") };
        static readonly Color[] PantolonRenk = { H("263447"), H("3B3F4A"), H("4A5D7A"), H("5C4636"), H("1E1F24") };
        static readonly Color[] TenRenk = { H("F2CFA5"), H("E0AC7E"), H("B97E55"), H("7A4E32") };
        static readonly Color[] SacRenk = { H("2A1E17"), H("5A3A22"), H("C89A5A"), H("141414"), H("8A4B2A") };

        static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

        void Awake()
        {
            var block = new MaterialPropertyBlock();
            Paint(gomlek, 0, Pick(GomlekRenk), block);
            Paint(pantolon, 0, Pick(PantolonRenk), block);
            Paint(ten, -1, Pick(TenRenk), block);

            int s = Random.Range(0, saclar.Length);
            for (int i = 0; i < saclar.Length; i++) saclar[i].gameObject.SetActive(i == s);
            Paint(saclar, 0, Pick(SacRenk), block);
        }

        // slot < 0: Ten malzemesini taşıyan her slot (gövdedeki boyun, koldaki el, kafa)
        static void Paint(Renderer[] rs, int slot, Color c, MaterialPropertyBlock block)
        {
            foreach (var r in rs)
            {
                var mats = r.sharedMaterials;
                for (int i = 0; i < mats.Length; i++)
                {
                    bool hit = slot < 0 ? mats[i] != null && mats[i].name == "M_Karakter_Ten" : i == slot;
                    if (!hit) continue;
                    r.GetPropertyBlock(block, i);
                    block.SetColor(BaseColor, c);
                    r.SetPropertyBlock(block, i);
                }
            }
        }

        static Color Pick(Color[] a) => a[Random.Range(0, a.Length)];

        static Color H(string hex)
        {
            ColorUtility.TryParseHtmlString("#" + hex, out var c);
            return c;
        }
    }
}
