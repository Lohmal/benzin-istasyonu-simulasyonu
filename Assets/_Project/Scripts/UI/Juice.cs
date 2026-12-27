using System.Collections;
using UnityEngine;
using UnityEngine.Audio; // AudioMixerGroup kullanabilmek için gerekli

namespace BenzinIstasyonu
{
    /// <summary>
    /// Oyunun geri bildirimi: para gelince "bling" sesi ve oyuncunun üstünde "+10",
    /// bir alan ya da personel alınınca müzik, ortada büyüyen yazı ve konfeti, arkada hafif ortam sesi.
    /// </summary>
    public class Juice : MonoBehaviour
    {
        [SerializeField] AudioClip coinClip;
        [SerializeField] AudioClip buyClip;
        [SerializeField] AudioClip ambientClip;
        [SerializeField] AudioClip musicClip;
        [Range(0f, 1f)][SerializeField] float sfxVolume = 0.6f;
        [Range(0f, 1f)][SerializeField] float ambientVolume = 0.15f;
        [Range(0f, 1f)][SerializeField] float musicVolume = 0.4f;

        // AudioMixer üzerinden ses seviyelerini kontrol etmek için hedef gruplar
        [Header("Audio Mixer")]
        [SerializeField] AudioMixerGroup musicGroup;
        [SerializeField] AudioMixerGroup ambientGroup; // rüzgâr ve kuş sesleri
        [SerializeField] AudioMixerGroup sfxGroup;   // Coin ve satın alma efektleri için SFX grubu

        [SerializeField] Transform player;

        [Tooltip("Ekranın ortasındaki büyük yazı (\"Market açıldı!\")")]
        [SerializeField] TMPro.TMP_Text banner;

        [Tooltip("Satın alınca patlayan konfeti")]
        [SerializeField] ParticleSystem confetti;

        [Tooltip("\"+10\" yazısının malzemesi (dış çizgili)")]
        [SerializeField] Material floatTextMaterial;

        [Tooltip("\"+10\" yazısının yanındaki coin")]
        [SerializeField] Sprite coinIcon;

        [SerializeField] Color floatTextColor = new Color(1f, 0.83f, 0.2f);

        AudioSource sfx;
        int lastCoins;
        Coroutine bannerRoutine;

        void Awake()
        {
            // Efekt sesleri (coin, satın alma) için AudioSource oluştur ve SFX mixer grubuna bağla
            sfx = gameObject.AddComponent<AudioSource>();
            sfx.playOnAwake = false;
            sfx.ignoreListenerPause = true; // ağaç açıkken de satın alma sesi duyulsun
            if (sfxGroup != null) sfx.outputAudioMixerGroup = sfxGroup;

            Dongu(musicClip, musicVolume, musicGroup);
            Dongu(ambientClip, ambientVolume, ambientGroup);

            if (banner != null) banner.transform.localScale = Vector3.zero;
        }

        // sürekli çalan arka plan sesi
        void Dongu(AudioClip clip, float volume, AudioMixerGroup group)
        {
            AudioSource source = gameObject.AddComponent<AudioSource>();
            source.clip = clip;
            source.loop = true;
            source.ignoreListenerPause = true;
            source.volume = volume;
            source.outputAudioMixerGroup = group;
            source.Play();
        }

        void OnEnable()
        {
            lastCoins = CoinWallet.Coins;
            CoinWallet.Changed += OnCoinsChanged;
            PurchasePad.Purchased += OnPurchased;
        }

        void OnDisable()
        {
            CoinWallet.Changed -= OnCoinsChanged;
            PurchasePad.Purchased -= OnPurchased;
        }

        void OnCoinsChanged(int coins)
        {
            int gained = coins - lastCoins;
            lastCoins = coins;
            if (gained <= 0) return; // harcama sessiz
            sfx.pitch = Random.Range(0.92f, 1.08f); // tekrarlar kulak tırmalamasın
            sfx.PlayOneShot(coinClip, sfxVolume);
            if (player != null) StartCoroutine(FloatText("+" + gained, player.position + Vector3.up * 2.6f));
        }

        void OnPurchased(PurchasePad pad)
        {
            sfx.pitch = 1f;
            sfx.PlayOneShot(buyClip, sfxVolume);
            if (confetti != null)
            {
                confetti.transform.position = pad.transform.position + Vector3.up * 0.5f;
                confetti.Play();
            }
            ShowBanner(pad.DisplayName + " açıldı!");
        }

        public void ShowBanner(string text)
        {
            if (banner == null) return;
            if (bannerRoutine != null) StopCoroutine(bannerRoutine);
            bannerRoutine = StartCoroutine(Banner(text));
        }

        // 0 → 1 OutBack ile büyür, biraz bekler, küçülüp kaybolur (gerçek zamanla: gün sonunda da çalışır)
        IEnumerator Banner(string text)
        {
            banner.text = text;
            Transform t = banner.transform;
            yield return Tween(0.35f, e => t.localScale = Vector3.one * OutBack(e));
            for (float w = 0f; w < 1.3f; w += Time.unscaledDeltaTime) yield return null;
            yield return Tween(0.2f, e => t.localScale = Vector3.one * (1f - e));
        }

        // "+10" yükselip solar
        IEnumerator FloatText(string text, Vector3 position)
        {
            var go = new GameObject("ArtiCoin");
            var tmp = go.AddComponent<TMPro.TextMeshPro>();
            tmp.text = text;
            tmp.fontSize = 7f;
            tmp.alignment = TMPro.TextAlignmentOptions.Center;
            if (floatTextMaterial != null) tmp.fontSharedMaterial = floatTextMaterial;
            var icon = new GameObject("Coin").AddComponent<SpriteRenderer>();
            icon.sprite = coinIcon;
            icon.transform.SetParent(go.transform, false);
            icon.transform.localPosition = Vector3.left * (tmp.GetPreferredValues().x / 2f + 0.35f);
            icon.transform.localScale = Vector3.one * 0.6f / coinIcon.bounds.size.y;
            Camera cam = Camera.main;
            yield return Tween(0.8f, e =>
            {
                go.transform.position = position + Vector3.up * (0.8f * e);
                if (cam != null) go.transform.rotation = cam.transform.rotation;
                Color c = floatTextColor;
                c.a = 1f - e * e;
                tmp.color = c;
                icon.color = new Color(1f, 1f, 1f, c.a);
            });
            Destroy(go);
        }

        static IEnumerator Tween(float duration, System.Action<float> apply)
        {
            for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / duration)
            {
                apply(t);
                yield return null;
            }
            apply(1f);
        }

        static float OutBack(float t)
        {
            const float c1 = 1.70158f, c3 = c1 + 1f;
            return 1f + c3 * Mathf.Pow(t - 1f, 3f) + c1 * Mathf.Pow(t - 1f, 2f);
        }
    }
}