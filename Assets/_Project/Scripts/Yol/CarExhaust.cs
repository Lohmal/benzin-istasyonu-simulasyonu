using UnityEngine;

namespace BenzinIstasyonu
{
    /// <summary>
    /// W10 slaytındaki Burst gibi: arabanın kendi asset paketindeki duman parçacık sistemini
    /// (TireSmoke_PS) arabanın arka tamponuna kopyalar ve egzoz dumanı olarak sürekli tüttürür.
    /// </summary>
    public class CarExhaust : MonoBehaviour
    {
        // Prometeo paketindeki duman prefabı — Project penceresinden sürüklenir
        [SerializeField] private ParticleSystem smokePrefab;

        // Egzozun arabaya göre yeri: x sağ/sol, y yükseklik, z ileri/geri (eksi = arka)
        [SerializeField] private Vector3 exhaustOffset = new Vector3(0.45f, 0.3f, -2.3f);

        // Saniyede kaç duman parçacığı, ne kadar büyük, kaç saniye yaşasın
        [SerializeField] private float puffsPerSecond = 20f;
        [SerializeField] private float puffSize = 0.4f;
        [SerializeField] private float puffLifetime = 0.8f;
        [SerializeField] private Color puffColor = new Color(0.55f, 0.55f, 0.55f, 0.7f);

        void Start()
        {
            if (smokePrefab == null) return;

            // Dumanın bir kopyasını arabanın çocuğu yap: araba nereye giderse egzoz da oraya gider
            ParticleSystem smoke = Instantiate(smokePrefab, transform);
            smoke.name = "EgzozDumani";
            smoke.transform.localPosition = exhaustOffset;
            smoke.transform.localRotation = Quaternion.LookRotation(Vector3.back);

            // Main modülü: lastik dumanından daha küçük, daha kısa ömürlü, gri bir duman
            ParticleSystem.MainModule main = smoke.main;
            main.loop = true;
            main.startSize = puffSize;
            main.startLifetime = puffLifetime;
            main.startColor = puffColor;
            main.simulationSpace = ParticleSystemSimulationSpace.World; // dumanlar arkada iz bırakır

            // Emission modülü: tek seferlik patlama (Burst) yerine sürekli akış
            ParticleSystem.EmissionModule emission = smoke.emission;
            emission.burstCount = 0;
            emission.rateOverTime = puffsPerSecond;

            smoke.Play();
        }
    }
}
