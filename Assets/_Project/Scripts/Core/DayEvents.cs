using UnityEngine;

namespace BenzinIstasyonu
{
    /// <summary>
    /// Günün sürpriz olayı. Her gün başında DayTimer birini seçer:
    /// yoğun saat (arabalar iki kat sık), benzin zammı (benzin coinleri iki kat), VIP araç (ilk benzin beş kat).
    /// </summary>
    public static class DayEvents
    {
        public static float SpawnSpeed { get; private set; } = 1f;
        static int fuelMultiplier = 1;
        static int vipLeft;

        /// <summary>Bugünün olayının adı; olay yoksa boş.</summary>
        public static string Name { get; private set; } = "";

        // 1. gün sakin geçer; sonra her gün yarı ihtimalle bir olay olur
        public static void Pick(int day)
        {
            SpawnSpeed = 1f; fuelMultiplier = 1; vipLeft = 0; Name = "";
            if (day <= 1 || Random.value < 0.5f) return;
            switch (Random.Range(0, 3))
            {
                case 0: SpawnSpeed = 2f; Name = "Yoğun saat! Arabalar iki kat sık"; break;
                case 1: fuelMultiplier = 2; Name = "Benzin zammı! Benzin iki kat para"; break;
                default: vipLeft = 1; Name = "VIP araç geliyor! İlk benzin beş kat"; break;
            }
        }

        /// <summary>Bir benzin coin'inin çarpanı; VIP hakkı varsa onu harcar.</summary>
        public static int TakeFuelMultiplier()
        {
            if (vipLeft > 0) { vipLeft--; return 5 * fuelMultiplier; }
            return fuelMultiplier;
        }
    }
}
