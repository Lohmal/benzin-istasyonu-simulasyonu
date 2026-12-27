using UnityEngine;

// "[E] Al" gibi etkileşim yazıları. köşeli parantez içindeki tuş, küçük bir tuş kutusu olarak çiziliyor
// bütün istasyonlar bunu kullanıyor ki her yerde aynı görünsün
public static class InteractHint
{
    private static readonly Color Dark = new Color(0.11f, 0.16f, 0.28f, 0.94f);
    private static readonly Color Cream = new Color(1f, 0.97f, 0.9f);
    private static readonly Color Yellow = new Color(1f, 0.77f, 0.18f);

    private static GUIStyle style;

    private static float Unit => Screen.height / 1080f;

    // sadece OnGUI'nin içinden çağrılmalı
    public static void Draw(Vector3 worldPos, string text)
    {
        if (Time.timeScale == 0f) return; // pencere açıkken arkadan görünmesin
        if (ToScreen(worldPos, out Vector2 center)) DrawPill(center, text, false);
    }

    // aynı yazının altında dolan çubuk (benzin doldurma, temizleme)
    public static void DrawProgress(Vector3 worldPos, float amount, string text)
    {
        if (Time.timeScale == 0f || !ToScreen(worldPos, out Vector2 center)) return;
        float u = Unit;
        Rect pill = DrawPill(center, text, false);
        Rect bar = new Rect(pill.x + 14f * u, pill.yMax + 6f * u, pill.width - 28f * u, 12f * u);
        Box(bar, Dark, bar.height / 2f);
        bar = new Rect(bar.x + 2f * u, bar.y + 2f * u, (bar.width - 4f * u) * Mathf.Clamp01(amount), bar.height - 4f * u);
        if (bar.width > bar.height) Box(bar, Yellow, bar.height / 2f);
    }

    // ekranın sol altında sabit yazı: elde bir şey varken ne yapabileceğini gösterir
    public static void DrawCorner(string text)
    {
        if (Time.timeScale == 0f) return;
        DrawPill(new Vector2(28f * Unit, Screen.height - 52f * Unit), text, true);
    }

    private static bool ToScreen(Vector3 worldPos, out Vector2 point)
    {
        point = default;
        Camera cam = Camera.main;
        if (cam == null) return false;
        Vector3 s = cam.WorldToScreenPoint(worldPos);
        point = new Vector2(s.x, Screen.height - s.y);   // GUI'de y yukarıdan başlıyor
        return s.z > 0f;
    }

    private static Rect DrawPill(Vector2 anchor, string text, bool fromLeft)
    {
        float u = Unit;
        if (style == null)
        {
            style = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, wordWrap = false };
            style.font = Resources.Load<Font>("UI/OyunYazi_Black");
        }
        style.fontSize = Mathf.RoundToInt(23f * u);

        string key = "";
        if (text.StartsWith("[") && text.IndexOf(']') > 0)
        {
            key = text.Substring(1, text.IndexOf(']') - 1);
            text = text.Substring(text.IndexOf(']') + 1).Trim();
        }

        float height = 46f * u, pad = 18f * u;
        float textWidth = style.CalcSize(new GUIContent(text)).x;
        float keyWidth = key == "" ? 0f : Mathf.Max(34f * u, style.CalcSize(new GUIContent(key)).x + 16f * u);
        float width = textWidth + pad * 2f + (key == "" ? 0f : keyWidth);
        Rect pill = new Rect(fromLeft ? anchor.x : anchor.x - width / 2f, anchor.y - height / 2f, width, height);
        Box(pill, Dark, height / 2f);

        float x = pill.x + pad;
        if (key != "")
        {
            Rect box = new Rect(pill.x + 7f * u, pill.y + 7f * u, keyWidth, height - 14f * u);
            Box(new Rect(box.x, box.y + 3f * u, box.width, box.height), new Color(0.75f, 0.68f, 0.55f), 9f * u);
            Box(box, Cream, 9f * u);
            Text(box, key, new Color(0.13f, 0.18f, 0.3f));
            x = box.xMax + 10f * u;
        }
        Text(new Rect(x, pill.y, textWidth, height), text, Color.white);
        return pill;
    }

    private static void Box(Rect rect, Color color, float radius)
    {
        GUI.DrawTexture(rect, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, color, 0f, radius);
    }

    private static void Text(Rect rect, string text, Color color)
    {
        style.normal.textColor = color;
        GUI.Label(rect, text, style);
    }
}
