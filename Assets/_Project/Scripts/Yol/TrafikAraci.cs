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

        /// <summary>Yan şeride çıkmak için sırasını bekliyor.</summary>
        public bool Bekle { get; set; }

        public static bool YerBos(Vector3 yer)
        {
            foreach (TrafikAraci o in hepsi)
                if ((o.transform.position - yer).sqrMagnitude < 8f * 8f) return false;
            return true;
        }

        public bool OnuKapali()
        {
            if (Bekle) return true;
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
                // iki araba birbirini görüyorsa sadece biri bekler, yoksa ikisi de kilitlenir:
                // aynı yöne gidiyorlarsa arkadaki, yolları kesişiyorsa kimliği büyük olan
                if (!o.Yolumda(this)) return true;
                bool ayniYon = Vector3.Dot(transform.forward, o.transform.forward) > 0.5f;
                if (ayniYon ? Vector3.Dot(transform.forward + o.transform.forward, d) > 0f : GetInstanceID() > o.GetInstanceID()) return true;
            }
            return false;
        }

        /// <summary>z'deki şeritte, x'in yanında ya da ona yaklaşan başka araba yok mu? (şerit batıya akar)</summary>
        public bool SeritBos(float x, float z)
        {
            foreach (TrafikAraci o in hepsi)
            {
                Vector3 p = o.transform.position;
                if (o != this && Mathf.Abs(p.z - z) < 1.5f && p.x > x - 7f && p.x < x + 10f) return false;
            }
            return true;
        }

        // o araba, benim genişliğimdeki yolun hemen önünde mi? (yan dönmüşse boyu yolumu kapatır)
        bool Yolumda(TrafikAraci o)
        {
            if (Vector3.Dot(transform.forward, o.transform.position - transform.position) <= 0f) return false;
            float yariYol = (YariBoy + TakipBoslugu) / 2f; // ortamdan burnumun önündeki boşluğa kadar
            Vector3 d = o.transform.position - (transform.position + transform.forward * yariYol);
            // iki dikdörtgen, dört kenar yönünden birinde bile ayrıysa kesişmez
            return Ust(transform.forward) && Ust(transform.right) && Ust(o.transform.forward) && Ust(o.transform.right);

            bool Ust(Vector3 e) => Mathf.Abs(Vector3.Dot(d, e)) <
                yariYol * Mathf.Abs(Vector3.Dot(transform.forward, e)) + YariEn * Mathf.Abs(Vector3.Dot(transform.right, e)) +
                YariBoy * Mathf.Abs(Vector3.Dot(o.transform.forward, e)) + YariEn * Mathf.Abs(Vector3.Dot(o.transform.right, e));
        }
    }
}
