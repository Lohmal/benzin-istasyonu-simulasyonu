using System.Collections.Generic;
using UnityEngine;

namespace BenzinIstasyonu
{
    /// <summary>
    /// Oyunu durduran pencereler (menü, ayarlar, geliştirme ağacı, gün sonu) burada toplanır.
    /// Biri kapanınca başka biri hâlâ açıksa zaman akmaya başlamaz.
    /// </summary>
    public static class Duraklatma
    {
        static readonly HashSet<string> acik = new HashSet<string>();

        public static void Ayarla(string pencere, bool durdur)
        {
            if (durdur) acik.Add(pencere); else acik.Remove(pencere);
            Time.timeScale = acik.Count > 0 ? 0f : 1f;
            AudioListener.pause = acik.Count > 0; // dolum, fırça gibi dünya sesleri de dursun
        }

        public static bool AcikMi(string pencere) => acik.Contains(pencere);

        // statik alanlar ve timeScale sahne yüklense de kalır
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Sifirla()
        {
            acik.Clear();
            Time.timeScale = 1f;
            AudioListener.pause = false;
        }
    }
}
