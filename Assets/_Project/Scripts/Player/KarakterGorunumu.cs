using UnityEngine;

namespace BenzinIstasyonu
{
    /// <summary>Oyuncunun seçili kozmetiklerini giydirir: şapka, tişört rengi ve sopa modeli.</summary>
    public class KarakterGorunumu : MonoBehaviour
    {
        [Tooltip("Kozmetik.Sapkalar ile aynı sırada; ilki boş (saç)")]
        [SerializeField] GameObject[] sapkalar;
        [Tooltip("Kozmetik.Sopalar ile aynı sırada")]
        [SerializeField] GameObject[] sopalar;
        [Tooltip("Tişört rengi alan parçalar (ilk malzemeleri boyanır)")]
        [SerializeField] Renderer[] tisort;

        static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

        void Start() => Giydir();

        // kayıtlı seçimler
        public void Giydir()
        {
            foreach (Kozmetik.Tur tur in System.Enum.GetValues(typeof(Kozmetik.Tur)))
                Dene(tur, Kozmetik.Secili(tur));
        }

        public void Dene(Kozmetik.Tur tur, int no)
        {
            switch (tur)
            {
                case Kozmetik.Tur.Sapka: Ac(sapkalar, no); break;
                case Kozmetik.Tur.Sopa: Ac(sopalar, no); break;
                default:
                    var block = new MaterialPropertyBlock();
                    foreach (Renderer r in tisort)
                    {
                        r.GetPropertyBlock(block, 0);
                        block.SetColor(BaseColor, Kozmetik.Liste(tur)[no].renk);
                        r.SetPropertyBlock(block, 0);
                    }
                    break;
            }
        }

        static void Ac(GameObject[] liste, int no)
        {
            for (int i = 0; i < liste.Length; i++)
                if (liste[i] != null) liste[i].SetActive(i == no);
        }
    }
}
