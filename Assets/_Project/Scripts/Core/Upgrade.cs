using UnityEngine;

namespace BenzinIstasyonu
{
    /// <summary>
    /// Geliştirme ağacından alınan yükseltme. Açıldığında oyuncunun koşma hızını, taşıyabildiği
    /// koli sayısını ve oto yıkamanın hızını artırır; kapanınca geri alır.
    /// </summary>
    public class Upgrade : MonoBehaviour
    {
        [Tooltip("Oyuncunun koşma hızı çarpanı (1 = değişmez)")]
        [SerializeField] float playerSpeed = 1f;

        [Tooltip("Oto yıkama süresi bu sayıya bölünür (1 = değişmez)")]
        [SerializeField] float washSpeed = 1f;

        [Tooltip("Oyuncunun aynı anda taşıyabileceği fazladan koli")]
        [SerializeField] int carryBonus;

        PlayerMovement player;
        BoxCarrier carrier;
        ArabaSpawner wash;

        void OnEnable()
        {
            player = FindAnyObjectByType<PlayerMovement>();
            if (player != null) player.UpgradeMultiplier *= playerSpeed;
            carrier = FindAnyObjectByType<BoxCarrier>();
            if (carrier != null) carrier.Kapasite += carryBonus;
            wash = FindAnyObjectByType<ArabaSpawner>(FindObjectsInactive.Include);
            if (wash != null) wash.yikamaSuresi /= washSpeed;
        }

        void OnDisable()
        {
            if (player != null) player.UpgradeMultiplier /= playerSpeed;
            if (carrier != null) carrier.Kapasite -= carryBonus;
            if (wash != null) wash.yikamaSuresi *= washSpeed;
        }
    }
}
