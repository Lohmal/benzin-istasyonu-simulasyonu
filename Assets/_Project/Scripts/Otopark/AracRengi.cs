using UnityEngine;

namespace BenzinIstasyonu
{
    /// <summary>
    /// Araç doğduğunda boyasına (ilk malzeme slotu) rastgele renk verir.
    /// Malzemeyi kopyalamaz, MaterialPropertyBlock ile basar.
    /// </summary>
    public class AracRengi : MonoBehaviour
    {
        [SerializeField] Renderer govde;

        // GDD: yeşil ve sarı etkileşime ayrılmış; araç boyaları bunlardan uzak, canlı ama yumuşak
        static readonly Color[] Renkler =
        {
            H("2F6FD6"), H("E06FA8"), H("F2F2EE"), H("2B3A67"), H("C0703A"),
            H("6FA8E0"), H("8E5BD9"), H("3A3D44"), H("B0413E"), H("3E8FA8")
        };

        static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

        void Awake()
        {
            if (govde == null) govde = GetComponentInChildren<Renderer>();
            Boya(Renkler[Random.Range(0, Renkler.Length)]);
        }

        public void Boya(Color renk)
        {
            var block = new MaterialPropertyBlock();
            govde.GetPropertyBlock(block, 0);
            block.SetColor(BaseColor, renk);
            govde.SetPropertyBlock(block, 0);
        }

        static Color H(string hex)
        {
            ColorUtility.TryParseHtmlString("#" + hex, out var c);
            return c;
        }
    }
}
