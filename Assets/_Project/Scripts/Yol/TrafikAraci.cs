using System.Collections.Generic;
using UnityEngine;

namespace BenzinIstasyonu
{
    /// <summary>
    /// Hareket eden bütün arabaların ortak listesi: araba önündekini görüp bekler, doğacağı yer
    /// doluysa spawner bekler. Hareket scriptleri kendisi ekler, prefab'a koymak gerekmez.
    /// </summary>
    public class TrafikAraci : MonoBehaviour
    {
        const float YariBoy = 2.3f, YariEn = 0.95f; // arabaların yaklaşık ölçüsü
        const float TakipBoslugu = 1.2f;
        const float YolKenariZ = -21.5f; // ana yol bunun güneyinde, doğu-batı uzanır
        const float BeklemeZ = -19.6f;   // yol verirken burnu yola taşmadan burada durur; taşarsa iki araba birbirini kilitler

        static readonly List<TrafikAraci> hepsi = new List<TrafikAraci>();

        void OnEnable() => hepsi.Add(this);
        void OnDisable() => hepsi.Remove(this);

        public static bool YerBos(Vector3 yer)
        {
            foreach (TrafikAraci o in hepsi)
                if ((o.transform.position - yer).sqrMagnitude < 8f * 8f) return false;
            return true;
        }

        public bool OnuKapali()
        {
            // istasyondan ana yola çıkan araba, yoldaki arabalara yol verir
            float z = transform.position.z;
            bool yolaCikiyor = transform.forward.z < -0.9f && z > BeklemeZ && z < BeklemeZ + 1.5f;

            foreach (TrafikAraci o in hepsi)
            {
                if (o == this) continue;
                Vector3 d = o.transform.position - transform.position;
                if (yolaCikiyor && o.transform.position.z < BeklemeZ)
                {
                    // yandaki çıkıştan şu an yola giren varsa önce o geçsin
                    if (Mathf.Abs(o.transform.forward.x) < 0.5f && Mathf.Abs(d.x) < 10f) return true;
                    float kalan = -d.x * Mathf.Sign(o.transform.forward.x); // karşıma gelmesine kaç metre var
                    if (kalan > -6f && kalan < 18f) return true;
                }
                if (!Yolumda(o)) continue;
                // aynı yöne giden öndekini bekler; yolları kesişen iki araba birbirini görüyorsa sadece biri bekler
                if (Vector3.Dot(transform.forward, o.transform.forward) > 0.5f || !o.Yolumda(this) || GetInstanceID() > o.GetInstanceID()) return true;
            }
            return false;
        }

        // o araba, benim genişliğimdeki yolun hemen önünde mi? (yan dönmüşse boyu yolumu kapatır)
        bool Yolumda(TrafikAraci o)
        {
            Vector3 d = o.transform.position - transform.position;
            Vector3 yon = o.transform.forward;
            float boyuna = Mathf.Abs(Vector3.Dot(transform.forward, yon)), enine = Mathf.Abs(Vector3.Dot(transform.right, yon));
            float ileri = Vector3.Dot(transform.forward, d), yan = Mathf.Abs(Vector3.Dot(transform.right, d));
            return ileri > 0f
                && ileri < YariBoy + TakipBoslugu + YariBoy * boyuna + YariEn * enine
                && yan < YariEn + YariEn * boyuna + YariBoy * enine;
        }
    }
}
