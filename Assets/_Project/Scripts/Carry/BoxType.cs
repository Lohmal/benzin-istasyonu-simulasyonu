using UnityEngine;

// koli tipi: hafif mi ağır mı. sayılar kodda değil bu dosyada duruyor
// Create menüsüne "Benzin İstasyonu > Koli Tipi" ekliyor
[CreateAssetMenu(menuName = "Benzin İstasyonu/Koli Tipi")]
public class BoxType : ScriptableObject
{
    [SerializeField] private string label = "";             // ipucunda yazsın diye. hafifte boş
    [SerializeField] private float speedMultiplier = 1f;    // taşırken yürüme hızı çarpanı
    [SerializeField] private float jumpMultiplier = 1f;     // taşırken zıplama çarpanı
    [SerializeField] private int coins = 2;                 // rafa teslim edilince kaç coin düşer

    [SerializeField] private int products = 3;              // market rafına kaç ürün koyar

    // başka scriptler okuyabilir ama değiştiremez
    public string Label()
    {
        return label;
    }

    public float SpeedMultiplier()
    {
        return speedMultiplier;
    }

    public float JumpMultiplier()
    {
        return jumpMultiplier;
    }

    public int Coins()
    {
        return coins;
    }

    public int Products()
    {
        return products;
    }
}