using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace BenzinIstasyonu
{
    /// <summary>
    /// Ayarlar'daki Ekran (tam ekran / pencere) ve Çözünürlük satırları.
    /// Seçimi Unity kendisi saklıyor, oyun aynı ekranla açılır. Editörde etkisi yoktur.
    /// </summary>
    public class EkranAyari : MonoBehaviour
    {
        const int EnKucukYukseklik = 720; // daha küçüğünde yazılar okunmuyor
        const int BaslikPayi = 40; // pencerenin başlık çubuğu

        [SerializeField] TMP_Text ekranYazisi;
        [SerializeField] TMP_Text cozunurlukYazisi;

        int genislik, yukseklik;
        bool tamEkran;

        // pencere elle büyütülebilir, Alt+Enter ile de değişebilir: yazı hep gerçek duruma uysun
        void Update()
        {
            if (Screen.width == genislik && Screen.height == yukseklik && Screen.fullScreen == tamEkran) return;

            genislik = Screen.width;
            yukseklik = Screen.height;
            tamEkran = Screen.fullScreen;
            ekranYazisi.text = tamEkran ? "Tam Ekran" : "Pencere";
            cozunurlukYazisi.text = genislik + " x " + yukseklik;
        }

        public void EkranDegistir()
        {
            List<Vector2Int> boylar = Boylar(!Screen.fullScreen);
            Uygula(boylar[boylar.Count - 1], !Screen.fullScreen);
        }

        /// <param name="yon">1: bir büyük, -1: bir küçük</param>
        public void CozunurlukDegistir(int yon)
        {
            List<Vector2Int> boylar = Boylar(Screen.fullScreen);
            int simdiki = Screen.width * Screen.height;
            Vector2Int yeni = yon > 0
                ? boylar.Find(b => b.x * b.y > simdiki)
                : boylar.FindLast(b => b.x * b.y < simdiki);
            if (yeni.x > 0) Uygula(yeni, Screen.fullScreen);
        }

        static void Uygula(Vector2Int boy, bool tam) =>
            Screen.SetResolution(boy.x, boy.y, tam ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed);

        // küçükten büyüğe; pencere, masaüstüne sığan boylarla sınırlı
        static List<Vector2Int> Boylar(bool tam)
        {
            DisplayInfo ekran = Screen.mainWindowDisplayInfo;
            var liste = new List<Vector2Int>();
            foreach (Resolution r in Screen.resolutions)
            {
                var boy = new Vector2Int(r.width, r.height);
                bool sigiyor = tam ? r.width <= ekran.width && r.height <= ekran.height
                                   : r.width < ekran.workArea.width && r.height + BaslikPayi <= ekran.workArea.height;
                if (sigiyor && r.height >= EnKucukYukseklik && !liste.Contains(boy)) liste.Add(boy);
            }
            if (liste.Count == 0) liste.Add(tam ? new Vector2Int(ekran.width, ekran.height) : new Vector2Int(1280, 720));
            liste.Sort((a, b) => (a.x * a.y).CompareTo(b.x * b.y));
            return liste;
        }
    }
}
