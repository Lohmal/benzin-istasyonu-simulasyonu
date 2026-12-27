using System.Collections.Generic;
using UnityEngine;

namespace BenzinIstasyonu
{
    /// <summary>
    /// Şarj alanına elektrikli araç gönderir: boş yer varsa yoldan gelir, yerine girer,
    /// şarjı bitince (ya da sabrı taşınca) çıkıp gider. Girişle çıkışın koridoru ayrıdır.
    /// </summary>
    public class SarjMusteriSpawner : MonoBehaviour
    {
        [SerializeField] GameObject carPrefab;
        [SerializeField] FuelStation[] yerler;
        [Tooltip("Harita dışından giriş koridoruna kadar")]
        [SerializeField] Transform[] giris;
        [Tooltip("Çıkış koridorunun ucundan harita dışına")]
        [SerializeField] Transform[] cikis;
        [SerializeField] float girisKoridoruZ, cikisKoridoruZ, yerZ;
        [SerializeField] float delay = 7f;
        [SerializeField] MusteriRozetleri rozetler;

        readonly Dictionary<FuelStation, CarPathFollower> dolu = new Dictionary<FuelStation, CarPathFollower>();
        float timer;

        void Update()
        {
            timer -= Time.deltaTime * Memnuniyet.MusteriCarpani;
            if (timer > 0f || !TrafikAraci.YerBos(giris[0].position)) return;

            foreach (FuelStation yer in yerler)
            {
                if (dolu.TryGetValue(yer, out CarPathFollower eski) && eski != null) continue;
                timer = delay;
                dolu[yer] = Gonder(yer);
                return;
            }
        }

        CarPathFollower Gonder(FuelStation yer)
        {
            GameObject araba = Instantiate(carPrefab, giris[0].position, giris[0].rotation, transform);
            if (araba.TryGetComponent(out CarExhaust egzoz)) Destroy(egzoz); // elektrikli
            araba.AddComponent<YakitHedefi>().hedef = yer;
            OzelMusteri.Ekle(araba, yer, rozetler);

            float x = yer.transform.position.x;
            var rota = new List<Transform>();
            for (int i = 1; i < giris.Length; i++) rota.Add(giris[i]);
            rota.Add(Nokta(yer, "Giris", new Vector3(x, 0f, girisKoridoruZ)));
            rota.Add(Nokta(yer, "Yer", new Vector3(x, 0f, yerZ)));
            rota.Add(Nokta(yer, "Cikis", new Vector3(x, 0f, cikisKoridoruZ)));
            rota.AddRange(cikis);

            var follower = araba.GetComponent<CarPathFollower>();
            follower.SetWaypoints(rota.ToArray());
            return follower;
        }

        static Transform Nokta(FuelStation yer, string ad, Vector3 konum)
        {
            Transform t = yer.transform.Find("Rota_" + ad);
            if (t == null)
            {
                t = new GameObject("Rota_" + ad).transform;
                t.SetParent(yer.transform);
            }
            t.position = konum;
            return t;
        }
    }
}
