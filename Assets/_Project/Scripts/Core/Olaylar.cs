namespace BenzinIstasyonu
{
    public enum Olay
    {
        BenzinDoldu, MarketSatisi, KafeSatisi, ArabaYikandi, ArabaSarjOldu,
        HirsizYakalandi, HirsizKacti, KoliTeslim, YagTemizlendi, MusteriKizdi,
        CakmakBekliyor
    }

    /// <summary>
    /// Oyunda olan biteni tek yerden duyurur: istasyonlar bildirir, memnuniyet ve görevler dinler.
    /// Dinleyenler sahne kapanırken kendini çıkarmalı (statik olay sahneden uzun yaşar).
    /// </summary>
    public static class Olaylar
    {
        public static event System.Action<Olay> Oldu;
        public static void Bildir(Olay olay) => Oldu?.Invoke(olay);
    }
}
