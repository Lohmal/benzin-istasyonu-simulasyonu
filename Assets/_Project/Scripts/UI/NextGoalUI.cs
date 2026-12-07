using UnityEngine;

namespace BenzinIstasyonu
{
    /// <summary>
    /// Ekranda "Sıradaki: Market · 30" yazar ve yerdeki oku sıradaki satın alma kutucuğuna çevirir.
    /// </summary>
    public class NextGoalUI : MonoBehaviour
    {
        [SerializeField] TMPro.TMP_Text label;

        [Tooltip("Oyuncunun ayağının dibinde hedefi gösteren ok (isteğe bağlı)")]
        [SerializeField] Transform arrow;

        [SerializeField] Transform player;

        [Tooltip("Hedefe bu kadar yaklaşınca ok kaybolur")]
        [SerializeField] float hideDistance = 4f;

        void LateUpdate()
        {
            PurchasePad next = PurchasePad.Next;
            string text = next == null ? "" : "Sıradaki: " + next.DisplayName + "  ·  " + next.Remaining;
            if (label.text != text) label.text = text;

            if (arrow == null || player == null) return;
            Vector3 toGoal = next == null ? Vector3.zero : next.transform.position - player.position;
            toGoal.y = 0f;
            bool show = toGoal.magnitude > hideDistance;
            if (arrow.gameObject.activeSelf != show) arrow.gameObject.SetActive(show);
            if (!show) return;
            Vector3 dir = toGoal.normalized;
            arrow.SetPositionAndRotation(player.position + dir * 1.6f + Vector3.up * 0.1f, Quaternion.LookRotation(dir));
        }
    }
}
