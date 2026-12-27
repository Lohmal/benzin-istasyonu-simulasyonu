using UnityEngine;

namespace Market
{
    /// <summary>
    /// Market girişindeki güvenlik kapısı: parası ödenmemiş ürün geçince öter ve kırmızı yanıp söner.
    /// Hırsız yakalanınca ya da süre dolunca susar.
    /// </summary>
    public class GuvenlikKapisi : MonoBehaviour
    {
        [SerializeField] Renderer[] isiklar;
        [SerializeField] Light parlama;
        [SerializeField] AudioSource alarm;
        [SerializeField] float enUzunSure = 8f;

        static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");
        static readonly Color Yanik = new Color(4f, 0.25f, 0.15f);

        Thief kacan;
        MaterialPropertyBlock block;
        float sure;

        void Awake() => block = new MaterialPropertyBlock();
        void Start() => Goster(false);

        public void Ot(Thief hirsiz)
        {
            kacan = hirsiz;
            sure = 0f;
            alarm.Play();
        }

        void Update()
        {
            if (!alarm.isPlaying) return;
            sure += Time.deltaTime;
            bool sus = kacan == null || !kacan.CompareTag("Thief") || sure > enUzunSure;
            if (sus) alarm.Stop();
            Goster(!sus && Mathf.Repeat(sure, 0.3f) < 0.18f);
        }

        void Goster(bool yaniyor)
        {
            block.SetColor(EmissionColor, yaniyor ? Yanik : Color.black);
            foreach (Renderer r in isiklar) r.SetPropertyBlock(block);
            parlama.enabled = yaniyor;
        }
    }
}
