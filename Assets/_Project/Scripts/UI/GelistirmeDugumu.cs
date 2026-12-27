using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BenzinIstasyonu
{
    /// <summary>Ağaçtaki tek bir düğme: basılı tutuldukça coin aktarır, durumunu renkle gösterir.</summary>
    public class GelistirmeDugumu : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        [SerializeField] Image zemin;
        [Tooltip("Soldan sağa dolan ödeme çubuğu")]
        [SerializeField] RectTransform dolum;
        [SerializeField] TMPro.TMP_Text yazi;

        [SerializeField] Color alinabilir = new Color(0.16f, 0.36f, 0.62f);
        [SerializeField] Color parasiYok = new Color(0.24f, 0.29f, 0.36f);
        [SerializeField] Color kilitli = new Color(0.17f, 0.18f, 0.2f);
        [SerializeField] Color alindi = new Color(0.15f, 0.48f, 0.27f);

        PurchasePad pad;
        bool basili;

        public void Kur(PurchasePad hedef) => pad = hedef;

        public void OnPointerDown(PointerEventData e) => basili = true;
        public void OnPointerUp(PointerEventData e) => basili = false;
        public void OnPointerExit(PointerEventData e) => basili = false;
        void OnDisable() => basili = false;

        public void Yenile()
        {
            if (basili) pad.Pay(Time.unscaledDeltaTime); // ağaç açıkken oyun durur

            bool bought = pad.Bought, available = pad.Available;
            string alt = bought ? "Alındı" : available ? pad.Remaining + " coin" : "Önce " + pad.Previous.DisplayName;
            yazi.text = pad.DisplayName + "\n<size=75%>" + alt + "</size>";
            yazi.alpha = bought || available ? 1f : 0.55f;
            zemin.color = bought ? alindi : !available ? kilitli : CoinWallet.Coins > 0 ? alinabilir : parasiYok;
            dolum.anchorMax = new Vector2(bought ? 0f : pad.Progress, 1f);
        }
    }
}
