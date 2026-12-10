using UnityEngine;

namespace BenzinIstasyonu
{
    /// <summary>
    /// Satın alma kutucuğunun açtığı yükseltme. Açıldığında oyuncunun koşma hızını
    /// ve oto yıkamanın hızını çarpanlarla artırır; kapanınca geri alır.
    /// </summary>
    public class Upgrade : MonoBehaviour
    {
        [Tooltip("Oyuncunun koşma hızı çarpanı (1 = değişmez)")]
        [SerializeField] float playerSpeed = 1f;

        [Tooltip("Oto yıkama süresi bu sayıya bölünür (1 = değişmez)")]
        [SerializeField] float washSpeed = 1f;

        PlayerMovement player;
        ArabaSpawner wash;

        void OnEnable()
        {
            player = FindAnyObjectByType<PlayerMovement>();
            if (player != null) player.UpgradeMultiplier *= playerSpeed;
            wash = FindAnyObjectByType<ArabaSpawner>(FindObjectsInactive.Include);
            if (wash != null) wash.yikamaSuresi /= washSpeed;
        }

        void OnDisable()
        {
            if (player != null) player.UpgradeMultiplier /= playerSpeed;
            if (wash != null) wash.yikamaSuresi *= washSpeed;
        }
    }
}
