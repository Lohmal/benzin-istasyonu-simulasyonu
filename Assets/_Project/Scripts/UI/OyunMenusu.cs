using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace BenzinIstasyonu
{
    /// <summary>
    /// Açılıştaki ana menü (kendi kamerasıyla, karakter ve istasyon görünür) ve Esc ile gelen
    /// duraklatma penceresi. Ana menüdeyken oyun içi göstergeler gizlenir.
    /// İpuçları ilk oyunda kendiliğinden, bitiş ekranı ağaçtaki son şey alınınca açılır.
    /// </summary>
    [DefaultExecutionOrder(100)] // ayarlar ve ağaç kendi pencerelerini kapattıktan sonra açılsın
    public class OyunMenusu : MonoBehaviour
    {
        const string Pencere = "menu", IpucuPenceresi = "ipucu", BitisPenceresi = "bitis";
        const string IpucuGoruldu = "bi_ipucu";

        [SerializeField] GameObject anaMenu;
        [SerializeField] GameObject anaDugmeler;
        [SerializeField] GameObject kiyafetler;
        [SerializeField] GameObject duraklatma;
        [SerializeField] GameObject ipuclari;
        [SerializeField] GameObject bitis;
        [SerializeField] TMPro.TMP_Text bitisYazisi;
        [SerializeField] CanvasGroup oyunGostergeleri;
        [SerializeField] TMPro.TMP_Text yeniOyunYazisi;
        [SerializeField] TMPro.TMP_Text gunYazisi;
        [SerializeField] SettingsMenuController ayarlar;
        [SerializeField] GelistirmeAgaci agac;

        [Header("Ana menü sahnesi")]
        [SerializeField] Camera menuKamerasi;
        [Tooltip("Kamera duruşları: ana menü ve kıyafet yakın çekimi")]
        [SerializeField] Transform anaDurus;
        [SerializeField] Transform kiyafetDurusu;
        [SerializeField] Transform oyuncu;
        [SerializeField] Animator oyuncuAnimatoru;
        [Tooltip("Menü kadrajına giren karakterler, ana menüdeyken görünmez")]
        [SerializeField] GameObject[] menudeGizle;

        // yeni gün sahneyi yeniden yükler; ana menü sadece oyun açılırken gelsin
        static bool oyunBasladi;
        bool silmeOnayi;
        Quaternion oyuncuYonu;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Sifirla() => oyunBasladi = false;

        void Start()
        {
            duraklatma.SetActive(false);
            kiyafetler.SetActive(false);
            ipuclari.SetActive(false);
            bitis.SetActive(false);
            oyuncuYonu = oyuncu.rotation;
            AnaMenu(!oyunBasladi);
        }

        void OnEnable() => PurchasePad.Purchased += SatinAlindi;
        void OnDisable() => PurchasePad.Purchased -= SatinAlindi;

        void SatinAlindi(PurchasePad pad)
        {
            if (PurchasePad.Next == null) StartCoroutine(BitisiGoster());
        }

        IEnumerator BitisiGoster()
        {
            yield return new WaitForSecondsRealtime(2f); // önce "açıldı!" yazısı görünsün
            if (agac.Acik) agac.Degistir();
            bitisYazisi.text = PlayerPrefs.GetInt(DayTimer.DayKey, 1) + ". gün   ·   " + CoinWallet.Coins + " coin   ·   " + Memnuniyet.Yildiz.ToString("0.0") + " yıldız";
            Bitis(true);
        }

        void AnaMenu(bool ac)
        {
            anaMenu.SetActive(ac);
            menuKamerasi.gameObject.SetActive(ac);
            oyunGostergeleri.alpha = ac ? 0f : 1f;
            oyunGostergeleri.blocksRaycasts = !ac;
            // oyun duruyorken de karakter nefes alsın
            oyuncuAnimatoru.updateMode = ac ? AnimatorUpdateMode.UnscaledTime : AnimatorUpdateMode.Normal;
            Duraklatma.Ayarla(Pencere, ac);
            foreach (GameObject g in menudeGizle)
                foreach (Renderer r in g.GetComponentsInChildren<Renderer>()) r.enabled = !ac;
            silmeOnayi = false;
            yeniOyunYazisi.text = "Yeni Oyun";
            gunYazisi.text = PlayerPrefs.GetInt(DayTimer.DayKey, 1) + ". gün   ·   " + CoinWallet.Coins + " coin";

            if (!ac)
            {
                oyuncu.rotation = oyuncuYonu;
                if (!PlayerPrefs.HasKey(IpucuGoruldu)) Ipuclari(true);
                return;
            }
            menuKamerasi.transform.SetPositionAndRotation(anaDurus.position, anaDurus.rotation);
            Vector3 bak = anaDurus.position - oyuncu.position;
            bak.y = 0f;
            oyuncu.rotation = Quaternion.LookRotation(bak);
        }

        void Update()
        {
            if (anaMenu.activeSelf)
            {
                Transform hedef = kiyafetler.activeSelf ? kiyafetDurusu : anaDurus;
                float k = 1f - Mathf.Exp(-6f * Time.unscaledDeltaTime);
                Transform kamera = menuKamerasi.transform;
                kamera.SetPositionAndRotation(Vector3.Lerp(kamera.position, hedef.position, k),
                                              Quaternion.Slerp(kamera.rotation, hedef.rotation, k));
            }

            if (Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame) return;
            // en üstteki pencereyi kapat; hiçbiri açık değilse duraklat
            if (ayarlar.Acik) ayarlar.ToggleSettings();
            else if (ipuclari.activeSelf) Ipuclari(false);
            else if (bitis.activeSelf) Bitis(false);
            else if (kiyafetler.activeSelf) Kiyafetler(false);
            else if (anaMenu.activeSelf) return;
            else if (agac.Acik) agac.Degistir();
            else if (duraklatma.activeSelf) Duraklat(false);
            else if (Time.timeScale > 0f) Duraklat(true); // gün sonu ekranında açılmaz
        }

        void Duraklat(bool ac)
        {
            duraklatma.SetActive(ac);
            Duraklatma.Ayarla(Pencere, ac);
        }

        // ---- düğmeler ----

        public void Oyna()
        {
            oyunBasladi = true;
            AnaMenu(false);
        }

        public void Devam() => Duraklat(false);

        public void Ipuclari(bool ac)
        {
            ipuclari.SetActive(ac);
            Duraklatma.Ayarla(IpucuPenceresi, ac);
            PlayerPrefs.SetInt(IpucuGoruldu, 1);
        }

        public void Bitis(bool ac)
        {
            bitis.SetActive(ac);
            Duraklatma.Ayarla(BitisPenceresi, ac);
        }

        public void Kiyafetler(bool ac)
        {
            kiyafetler.SetActive(ac);
            anaDugmeler.SetActive(!ac);
        }

        public void AnaMenuyeDon()
        {
            PlayerPrefs.Save();
            oyunBasladi = false;
            Duraklatma.Sifirla();
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        public void YeniOyun()
        {
            if (!silmeOnayi)
            {
                silmeOnayi = true;
                yeniOyunYazisi.text = "Emin misin?";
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

        // Unity'nin ekran seçimini sakladığı anahtarlar; "Default" olanlar eksikse seçimi yok sayıp tam ekran açıyor
        static readonly string[] EkranAnahtarlari =
        {
            "Screenmanager Fullscreen mode", "Screenmanager Resolution Width", "Screenmanager Resolution Height",
            "Screenmanager Resolution Window Width", "Screenmanager Resolution Window Height", "Screenmanager Resolution Use Native",
            "Screenmanager Fullscreen mode Default", "Screenmanager Resolution Width Default",
            "Screenmanager Resolution Height Default", "Screenmanager Resolution Use Native Default"
        };

        // ses, grafik ve ekran ayarı kayıt değil, kalsın
        static void KaydiSil()
        {
            int[] ekran = System.Array.ConvertAll(EkranAnahtarlari, a => PlayerPrefs.GetInt(a, -1));
            float muzik = PlayerPrefs.GetFloat("music", 0.8f), efekt = PlayerPrefs.GetFloat("sfx", 0.8f), ortam = PlayerPrefs.GetFloat("ambient", 0.8f);
            int grafik = PlayerPrefs.GetInt("grafik", 1);
            PlayerPrefs.DeleteAll();
            for (int i = 0; i < ekran.Length; i++)
                if (ekran[i] >= 0) PlayerPrefs.SetInt(EkranAnahtarlari[i], ekran[i]);
            PlayerPrefs.SetInt("grafik", grafik);
            PlayerPrefs.SetFloat("music", muzik);
            PlayerPrefs.SetFloat("sfx", efekt);
            PlayerPrefs.SetFloat("ambient", ortam);
            CoinWallet.RestoreCoins(0);
            PlayerPrefs.Save();
        }
    }
}
