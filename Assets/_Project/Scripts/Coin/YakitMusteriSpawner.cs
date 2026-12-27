using System.Collections.Generic;
using UnityEngine;

namespace BenzinIstasyonu
{
    /// <summary>
    /// Benzinliğe gelen müşteri arabalarını üretir ve her birini boş bir pompaya yollar.
    /// Arabalar şeritte doğudan batıya akar; önünde dolu pompa olan araba (gelirken de giderken de)
    /// dış şeritten yanından geçer, kimse diğerinin içinden geçmez.
    /// Satın alınmamış (kapalı) pompalara araba gelmez.
    /// </summary>
    public class YakitMusteriSpawner : MonoBehaviour
    {
        [SerializeField] GameObject carPrefab;
        [SerializeField] FuelStation[] pompalar;

        [Tooltip("Yoldan istasyon girişine kadar (şeride girmeden önceki son nokta dahil)")]
        [SerializeField] Transform[] giris;

        [Tooltip("Şeridin batı ucundan yola ve harita dışına")]
        [SerializeField] Transform[] cikis;

        [Tooltip("Şeridin doğu ucu ve batı ucu x'i; şeridin z'si pompanın z'sinden gelir")]
        [SerializeField] float seritDoguX = 10f, seritBatiX = -27f;

        [SerializeField] float delay = 3f;

        readonly Dictionary<FuelStation, CarPathFollower> dolu = new Dictionary<FuelStation, CarPathFollower>();
        readonly List<Transform> geciciNoktalar = new List<Transform>();
        float timer;

        void Update()
        {
            // gitmiş arabaların pompasını boşalt
            var bitti = new List<FuelStation>();
            foreach (var kv in dolu) if (kv.Value == null) bitti.Add(kv.Key);
            foreach (var p in bitti) dolu.Remove(p);

            // dolumu biten araba, şeritte önünde (batısında) duran araba varsa dış şeritten yanından geçer
            foreach (var kv in dolu)
            {
                var car = kv.Value;
                if (car == null) continue;
                var h = car.GetComponent<YakitHedefi>();
                if (!h.durdu && !car.enabled && !h.yolBekle) h.durdu = true; // pompaya vardı, dolum başladı
                if (!h.durdu || !car.enabled || h.dolasiyor) continue;

                foreach (var diger in dolu)
                {
                    var o = diger.Value;
                    if (o == null || o == car || o.enabled || !AyniSerit(diger.Key, kv.Key)) continue;
                    float ox = o.transform.position.x;
                    if (ox < car.transform.position.x && ox > seritBatiX + 1f)
                    {
                        h.dolasiyor = true;
                        car.SetWaypoints(DisSeritRota(kv.Key, car.transform.position.x));
                        break;
                    }
                }
            }

            // arabalar önündekine çok yaklaşmasın
            foreach (var kv in dolu)
            {
                var car = kv.Value;
                if (car == null) continue;
                var h = car.GetComponent<YakitHedefi>();
                if (h.yolBekle) { if (!OnuKapali(car)) { car.enabled = true; h.yolBekle = false; } }
                else if (car.enabled && OnuKapali(car)) { car.enabled = false; h.yolBekle = true; }
            }

            timer -= Time.deltaTime * DayEvents.SpawnSpeed; // yoğun saatte daha sık
            if (timer > 0f) return;

            FuelStation hedef = BosPompa();
            if (hedef == null) return;
            timer = delay;

            GameObject araba = Instantiate(carPrefab, giris[0].position, giris[0].rotation, transform);
            araba.AddComponent<YakitHedefi>().hedef = hedef;
            var follower = araba.GetComponent<CarPathFollower>();
            follower.SetWaypoints(Rota(hedef));
            dolu[hedef] = follower;
        }

        FuelStation BosPompa()
        {
            var adaylar = new List<FuelStation>();
            foreach (var p in pompalar)
                if (p != null && p.gameObject.activeInHierarchy && !dolu.ContainsKey(p)) adaylar.Add(p);
            return adaylar.Count == 0 ? null : adaylar[Random.Range(0, adaylar.Count)];
        }

        bool OnuKapali(CarPathFollower car)
        {
            foreach (var o in dolu.Values)
            {
                if (o == null || o == car) continue;
                Vector3 d = o.transform.position - car.transform.position;
                d.y = 0f;
                // arabanın kendi genişliğindeki yolun önü; yan şeritteki araba engel sayılmaz
                float ileri = Vector3.Dot(car.transform.forward, d), yan = Vector3.Dot(car.transform.right, d);
                if (ileri > 0f && ileri < 5.5f && Mathf.Abs(yan) < 1.8f) return true;
            }
            return false;
        }

        static bool AyniSerit(FuelStation a, FuelStation b) => Mathf.Abs(a.transform.position.z - b.transform.position.z) < 1f;

        Transform[] Rota(FuelStation p)
        {
            float z = SeritZ(p);
            var rota = new List<Transform>();
            for (int i = 1; i < giris.Length; i++) rota.Add(giris[i]);
            float x = p.transform.position.x;
            bool yoldaDoluPompa = false;
            foreach (var d in dolu.Keys)
                if (AyniSerit(d, p) && d.transform.position.x > x) yoldaDoluPompa = true;
            if (yoldaDoluPompa)
            {
                // dolu pompanın yanından dış şeritle geç, boş pompadan önce şeride gir
                rota.Add(Nokta(new Vector3(seritDoguX, 0f, DisSeritZ(p))));
                rota.Add(Nokta(new Vector3(x + 7f, 0f, DisSeritZ(p))));
                rota.Add(Nokta(new Vector3(x + 3f, 0f, z)));
            }
            else rota.Add(Nokta(new Vector3(seritDoguX, 0f, z)));
            rota.Add(Nokta(new Vector3(seritBatiX, 0f, z)));
            rota.AddRange(cikis);
            return rota.ToArray();
        }

        // pompa adasından uzaktaki dış şerit
        static float DisSeritZ(FuelStation p) => p.transform.position.z < -8f ? -13.4f : -2.6f;

        Transform[] DisSeritRota(FuelStation p, float x)
        {
            float z = DisSeritZ(p);
            var rota = new List<Transform> { Nokta(new Vector3(x - 3f, 0f, z)), Nokta(new Vector3(seritBatiX, 0f, z)) };
            rota.AddRange(cikis);
            return rota.ToArray();
        }

        // şerit pompa adasının dışında, yakıt alanının ortasından geçer
        static float SeritZ(FuelStation p) => p.transform.position.z + (p.transform.position.z < -8f ? 0.5f : -0.5f);

        Transform Nokta(Vector3 konum)
        {
            foreach (var t in geciciNoktalar)
                if ((t.position - konum).sqrMagnitude < 0.01f) return t;
            var n = new GameObject("RotaNoktasi").transform;
            n.SetParent(transform, true);
            n.position = konum;
            geciciNoktalar.Add(n);
            return n;
        }
    }

    /// <summary>Arabanın hangi pompaya gittiği; FuelStation başka pompanın arabasını durdurmaz.</summary>
    public class YakitHedefi : MonoBehaviour
    {
        public FuelStation hedef;
        [HideInInspector] public bool durdu, dolasiyor, yolBekle;
    }
}
