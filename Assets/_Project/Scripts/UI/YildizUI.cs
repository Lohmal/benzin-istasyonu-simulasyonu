using UnityEngine;
using UnityEngine.UI;

namespace BenzinIstasyonu
{
    /// <summary>Beş yıldızlık çubuk: dolu yıldızların görseli soldan sağa Memnuniyet.Yildiz kadar açılır.</summary>
    public class YildizUI : MonoBehaviour
    {
        [Tooltip("Dolu yıldızlar, soldan sağa (Image Type = Filled, Horizontal)")]
        [SerializeField] Image[] dolu;
        [SerializeField] TMPro.TMP_Text sayi;

        float gorunen;

        void OnEnable() => gorunen = Memnuniyet.Yildiz;

        void Update()
        {
            gorunen = Mathf.MoveTowards(gorunen, Memnuniyet.Yildiz, Time.unscaledDeltaTime * 0.4f);
            for (int i = 0; i < dolu.Length; i++) dolu[i].fillAmount = Mathf.Clamp01(gorunen - i);
            sayi.text = gorunen.ToString("0.0");
        }
    }
}
