// fare dalgasının bir satırı: ne zaman geliyor, kaç tane, ne kadar hızlı
[System.Serializable]
public class RatWave
{
    public float startTime = 20f;   // gün başladıktan kaç saniye sonra
    public int count = 1;           // kaç fare çıkacak
    public float speed = 2.5f;      // yürüme hızı m/s. oyuncu 6, ağır koliyle 3.3
}
