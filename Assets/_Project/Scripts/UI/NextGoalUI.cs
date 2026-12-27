using UnityEngine;

namespace BenzinIstasyonu
{
    /// <summary>Ekranda sıradaki geliştirmeyi yazar: "Sıradaki: Market · 30".</summary>
    public class NextGoalUI : MonoBehaviour
    {
        [SerializeField] TMPro.TMP_Text label;

        void LateUpdate()
        {
            PurchasePad next = PurchasePad.Next;
            string text = next == null ? "Her şey alındı!"
                : CoinWallet.Coins >= next.Remaining ? next.DisplayName + " alınabilir!  [Tab]"
                : "Sıradaki: " + next.DisplayName + "  ·  " + next.Remaining;
            if (label.text != text) label.text = text;
        }
    }
}
