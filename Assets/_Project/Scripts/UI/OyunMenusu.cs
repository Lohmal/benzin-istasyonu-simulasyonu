using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace BenzinIstasyonu
{
    /// <summary>
    /// Açılıştaki ana menü ve Esc ile gelen duraklatma menüsü (aynı pencere, başlığı değişir).
    /// </summary>
    [DefaultExecutionOrder(100)] // ayarlar ve ağaç kendi pencerelerini kapattıktan sonra açılsın
    public class OyunMenusu : MonoBehaviour
    {
        const string Pencere = "menu";

        [SerializeField] GameObject panel;
        [SerializeField] TMPro.TMP_Text baslik;
        [SerializeField] TMPro.TMP_Text devamYazisi;
        [SerializeField] TMPro.TMP_Text yeniOyunYazisi;
        [SerializeField] SettingsMenuController ayarlar;
        [SerializeField] GelistirmeAgaci agac;

        // yeni gün sahneyi yeniden yükler; ana menü sadece oyun açılırken gelsin
        static bool oyunBasladi;
        bool silmeOnayi;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Sifirla() => oyunBasladi = false;

        void Start() => Goster(!oyunBasladi);

        void Update()
        {
            if (Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame) return;
            // en üstteki pencereyi kapat; hiçbiri açık değilse duraklat
            if (ayarlar.Acik) ayarlar.ToggleSettings();
            else if (agac.Acik) agac.Degistir();
            else if (panel.activeSelf) { if (oyunBasladi) Goster(false); }
            else if (Time.timeScale > 0f) Goster(true); // gün sonu ekranında açılmaz
        }

        void Goster(bool ac)
        {
            silmeOnayi = false;
            baslik.text = oyunBasladi ? "Duraklatıldı" : "Benzin İstasyonu";
            devamYazisi.text = oyunBasladi ? "Devam Et" : "Oyna";
            yeniOyunYazisi.text = "Yeni Oyun";
            panel.SetActive(ac);
            Duraklatma.Ayarla(Pencere, ac);
        }

        // ---- düğmeler ----

        public void Devam()
        {
            oyunBasladi = true;
            Goster(false);
        }

        public void YeniOyun()
        {
            if (!silmeOnayi)
            {
                silmeOnayi = true;
                yeniOyunYazisi.text = "Kayıt silinsin mi?";
                return;
            }
            KaydiSil();
            oyunBasladi = true;
            Duraklatma.Sifirla();
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        public void Cikis()
        {
            PlayerPrefs.Save();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        // ses ayarı kayıt değil, kalsın
        static void KaydiSil()
        {
            float muzik = PlayerPrefs.GetFloat("music", 0.8f), efekt = PlayerPrefs.GetFloat("sfx", 0.8f);
            PlayerPrefs.DeleteAll();
            PlayerPrefs.SetFloat("music", muzik);
            PlayerPrefs.SetFloat("sfx", efekt);
            CoinWallet.RestoreCoins(0);
            PlayerPrefs.Save();
        }
    }
}
