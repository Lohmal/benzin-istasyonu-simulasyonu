using UnityEngine;
using UnityEngine.EventSystems;

namespace BenzinIstasyonu
{
    /// <summary>Düğme üstüne gelince hafif büyür, basınca küçülür (oyun duruyorken de).</summary>
    public class DugmeEfekti : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        const float Hiz = 14f;
        float hedef = 1f;

        void OnDisable()
        {
            hedef = 1f;
            transform.localScale = Vector3.one;
        }

        public void OnPointerEnter(PointerEventData e) => hedef = 1.05f;
        public void OnPointerExit(PointerEventData e) => hedef = 1f;
        public void OnPointerDown(PointerEventData e) => hedef = 0.94f;
        public void OnPointerUp(PointerEventData e) => hedef = 1.05f;

        void Update()
        {
            float s = Mathf.Lerp(transform.localScale.x, hedef, 1f - Mathf.Exp(-Hiz * Time.unscaledDeltaTime));
            transform.localScale = Vector3.one * s;
        }
    }
}
