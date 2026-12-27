using System.Collections.Generic;
using UnityEngine;

namespace BenzinIstasyonu
{
    /// <summary>
    /// Gün ilerledikçe öğleden akşama geçer: güneş alçalıp kızarır, gökyüzü koyulaşır,
    /// ışıklı malzemeler (lambalar, çatı, ampuller) ve gerçek ışıklar yanar.
    /// </summary>
    public class AksamIsigi : MonoBehaviour
    {
        [SerializeField] DayTimer gun;
        [SerializeField] Light gunes;
        [Tooltip("Akşam yanan ışıklar; sahnedeki parlaklıkları en yüksek değerdir")]
        [SerializeField] Light[] lambalar;
        [Tooltip("Gündüz sönük, akşam parlak görünecek malzemeler")]
        [SerializeField] Material[] isikliMalzemeler;

        // günün dört anı: öğle, ikindi, gün batımı, akşam
        static readonly float[] An = { 0f, 0.5f, 0.76f, 0.94f };
        static readonly Color[] Gunes = { H("FFF2DC"), H("FFEBCB"), H("FF9A5A"), H("8FA6E8") };
        static readonly float[] GunesGucu = { 1.3f, 1.25f, 1.1f, 0.42f };
        static readonly float[] GunesAcisi = { 45f, 38f, 17f, 32f };
        static readonly Color[] Gok = { H("9DB8D6"), H("9DB4D0"), H("B58A93"), H("46558A") };
        static readonly Color[] Ufuk = { H("8E8A80"), H("908577"), H("8F6A5C"), H("3A4268") };
        static readonly Color[] Yer = { H("4E4238"), H("4E4238"), H("44352F"), H("23253A") };
        static readonly float[] GokIsigi = { 1.15f, 1.1f, 0.8f, 0.28f };

        static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");
        static readonly int Exposure = Shader.PropertyToID("_Exposure");

        struct Parlak { public Renderer renderer; public int slot; public Color renk; }

        readonly List<Parlak> parlaklar = new List<Parlak>();
        MaterialPropertyBlock block;
        float[] lambaGucu;
        Material gokyuzu;
        float yon, sonYanma = -1f;

        void Start()
        {
            block = new MaterialPropertyBlock();
            yon = gunes.transform.eulerAngles.y;
            RenderSettings.skybox = gokyuzu = new Material(RenderSettings.skybox); // asset değişmesin
            lambaGucu = System.Array.ConvertAll(lambalar, l => l.intensity);

            foreach (Renderer r in FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                Material[] mats = r.sharedMaterials;
                for (int i = 0; i < mats.Length; i++)
                    if (mats[i] != null && System.Array.IndexOf(isikliMalzemeler, mats[i]) >= 0)
                        parlaklar.Add(new Parlak { renderer = r, slot = i, renk = mats[i].GetColor(EmissionColor) });
            }
        }

        void Update()
        {
            float t = gun.Ilerleme;
            int i = 0;
            while (i < An.Length - 2 && t >= An[i + 1]) i++;
            float k = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(An[i], An[i + 1], t));

            gunes.color = Color.Lerp(Gunes[i], Gunes[i + 1], k);
            gunes.intensity = Mathf.Lerp(GunesGucu[i], GunesGucu[i + 1], k);
            gunes.transform.rotation = Quaternion.Euler(Mathf.Lerp(GunesAcisi[i], GunesAcisi[i + 1], k), yon + 50f * t, 0f);
            RenderSettings.ambientSkyColor = Color.Lerp(Gok[i], Gok[i + 1], k);
            RenderSettings.ambientEquatorColor = Color.Lerp(Ufuk[i], Ufuk[i + 1], k);
            RenderSettings.ambientGroundColor = Color.Lerp(Yer[i], Yer[i + 1], k);
            gokyuzu.SetFloat(Exposure, Mathf.Lerp(GokIsigi[i], GokIsigi[i + 1], k));

            Yak(Mathf.InverseLerp(0.64f, 0.82f, t));
        }

        void Yak(float yanma)
        {
            if (Mathf.Approximately(yanma, sonYanma)) return;
            sonYanma = yanma;
            for (int i = 0; i < lambalar.Length; i++)
            {
                lambalar[i].enabled = yanma > 0f;
                lambalar[i].intensity = lambaGucu[i] * yanma;
            }
            foreach (Parlak p in parlaklar)
            {
                if (p.renderer == null) continue;
                p.renderer.GetPropertyBlock(block, p.slot);
                block.SetColor(EmissionColor, p.renk * Mathf.Lerp(0.35f, 2.2f, yanma));
                p.renderer.SetPropertyBlock(block, p.slot);
            }
        }

        static Color H(string hex)
        {
            ColorUtility.TryParseHtmlString("#" + hex, out Color c);
            return c;
        }
    }
}
