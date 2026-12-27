using UnityEngine;

public class OtoYikamaCoin : MonoBehaviour
{
    [SerializeField] private int arabaBasinaUcret = 10;
    [Tooltip("Kasanın üstündeki tabelada biriken para")]
    [SerializeField] private TMPro.TMP_Text tutarYazisi;

    private int birikenPara = 0;

    public void ParaEkle()
    {
        // soldaki "toplamayı unutma" listesinde bir satır
        if (birikenPara == 0 && BenzinIstasyonu.CoinAlertUI.Instance != null)
            BenzinIstasyonu.CoinAlertUI.Instance.NotifyCoinSpawned("yikama", "Yıkama kasasında coin var", null);

        birikenPara += arabaBasinaUcret;
        tutarYazisi.text = birikenPara.ToString();

        // Bekleyen para olduğu için coin görünür
        gameObject.SetActive(true);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (birikenPara <= 0)
            return;

        // Biriken paranın tamamını oyuncuya ver
        BenzinIstasyonu.CoinWallet.Add(birikenPara);

        Debug.Log("Oto yıkamadan " + birikenPara + " coin alındı.");

        // Para toplandı
        birikenPara = 0;
        if (BenzinIstasyonu.CoinAlertUI.Instance != null) BenzinIstasyonu.CoinAlertUI.Instance.NotifyCoinCollected("yikama");
        tutarYazisi.text = "0";

        // Coin'i yok etme, sonraki ödeme için gizle
        gameObject.SetActive(false);
    }
}