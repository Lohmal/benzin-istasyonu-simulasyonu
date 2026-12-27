using UnityEngine;

/// <summary>Rafın üstündeki küçük pano: kaç ürün kaldığını yazı ve renkli çubukla gösterir.</summary>
public class StokTabelasi : MonoBehaviour
{
    [SerializeField] private TMPro.TMP_Text yazi;
    [SerializeField] private SpriteRenderer dolum;

    private static readonly Color Cok = new Color(0.24f, 0.75f, 0.4f), Az = new Color(1f, 0.72f, 0.16f), Yok = new Color(0.92f, 0.3f, 0.25f);

    private float tamEn = -1f, solKenar;

    public void Goster(int stok, int enFazla)
    {
        if (tamEn < 0f)
        {
            tamEn = dolum.size.x;
            solKenar = dolum.transform.localPosition.x - tamEn / 2f;
        }
        float oran = enFazla == 0 ? 0f : (float)stok / enFazla;
        yazi.text = stok == 0 ? "Raf boş!" : stok + "/" + enFazla;
        yazi.color = stok == 0 ? Yok : Color.white;
        dolum.color = oran > 0.4f ? Cok : Az;
        dolum.enabled = stok > 0;
        // çubuk soldan dolsun; yuvarlak uçları bozulmasın diye boyundan kısa olmaz
        float en = Mathf.Max(tamEn * oran, dolum.size.y);
        dolum.size = new Vector2(en, dolum.size.y);
        Vector3 yer = dolum.transform.localPosition;
        yer.x = solKenar + en / 2f;
        dolum.transform.localPosition = yer;
    }
}
