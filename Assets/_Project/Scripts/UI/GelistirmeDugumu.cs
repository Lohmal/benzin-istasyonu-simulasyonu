using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BenzinIstasyonu
{
    /// <summary>Ağaçtaki tek bir düğme: basılı tutuldukça coin aktarır, durumunu renk ve ikonla gösterir.</summary>
    public class GelistirmeDugumu : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        [SerializeField] Image zemin;
        [SerializeField] Image ikon;
        [SerializeField] Image ikonZemini;
        [Tooltip("Köşedeki küçük işaret: kilit ya da tamam")]
        [SerializeField] Image isaret;
        [SerializeField] Sprite kilitIkonu;
        [SerializeField] Sprite tamamIkonu;
        [SerializeField] GameObject coinIkonu;
        [Tooltip("Soldan sağa dolan ödeme çubuğu ve arkası")]
        [SerializeField] RectTransform dolum;
        [SerializeField] GameObject cubuk;
        [SerializeField] TMPro.TMP_Text ad;
        [SerializeField] TMPro.TMP_Text alt;

        static readonly Color Alinabilir = new Color(1f, 0.98f, 0.94f), Kilitli = new Color(0.33f, 0.39f, 0.52f), Alindi = new Color(0.24f, 0.68f, 0.36f);
        static readonly Color KoyuYazi = new Color(0.13f, 0.18f, 0.3f), Vurgu = new Color(0.91f, 0.28f, 0.22f), Soluk = new Color(0.24f, 0.29f, 0.4f);

        PurchasePad pad;
        bool basili;

        public void Kur(PurchasePad hedef)
        {
            pad = hedef;
            ikon.sprite = pad.Icon;
            ad.text = pad.DisplayName;
        }

        public void OnPointerDown(PointerEventData e) => basili = true;
        public void OnPointerUp(PointerEventData e) => basili = false;
        public void OnPointerExit(PointerEventData e) => basili = false;
        void OnDisable() => basili = false;

        public void Yenile()
        {
            if (basili) pad.Pay(Time.unscaledDeltaTime); // ağaç açıkken oyun durur

            bool bought = pad.Bought, available = pad.Available;
            zemin.color = bought ? Alindi : available ? Alinabilir : Kilitli;
            ikonZemini.color = bought ? Color.white : available ? Vurgu : Soluk;
            ikon.color = bought ? Alindi : available ? Color.white : new Color(1f, 1f, 1f, 0.45f);
            ad.color = available ? KoyuYazi : Color.white;
            ad.alpha = bought || available ? 1f : 0.7f;
            alt.color = ad.color;
            alt.alpha = ad.alpha;
            alt.text = bought ? "Alındı" : available ? pad.Remaining.ToString() : "Önce " + pad.Previous.DisplayName;
            alt.margin = new Vector4(available ? 30f : 0f, 0f, 0f, 0f); // coin ikonuna yer
            coinIkonu.SetActive(available);
            isaret.gameObject.SetActive(!available);
            isaret.sprite = bought ? tamamIkonu : kilitIkonu;
            cubuk.SetActive(available && (basili || pad.Progress > 0f));
            dolum.anchorMax = new Vector2(pad.Progress, 1f);
            float hedefBoy = basili && available ? 0.95f : 1f;
            transform.localScale = Vector3.one * Mathf.MoveTowards(transform.localScale.x, hedefBoy, Time.unscaledDeltaTime);
        }
    }
}
