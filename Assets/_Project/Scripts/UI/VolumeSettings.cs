using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

namespace BenzinIstasyonu
{
    public class VolumeSettings : MonoBehaviour
    {
        [SerializeField] private AudioMixer mixer;
        [SerializeField] private Slider musicSlider;
        [SerializeField] private Slider ambientSlider;
        [SerializeField] private Slider sfxSlider;

        void Start()
        {
            // Kayıtlı değeri getir; ilk açılışta 0.8 olsun
            musicSlider.value = PlayerPrefs.GetFloat("music", 0.8f);
            ambientSlider.value = PlayerPrefs.GetFloat("ambient", 0.8f);
            sfxSlider.value = PlayerPrefs.GetFloat("sfx", 0.8f);

            SetMusic(musicSlider.value);
            SetAmbient(ambientSlider.value);
            SetSfx(sfxSlider.value);
        }

        public void SetMusic(float value) => Ayarla("MusicVolume", "music", value);
        public void SetAmbient(float value) => Ayarla("AmbientVolume", "ambient", value);
        public void SetSfx(float value) => Ayarla("SfxVolume", "sfx", value);

        void Ayarla(string parametre, string anahtar, float value)
        {
            // 0'ın logaritması sonsuz, o yüzden alt sınır 0.0001
            mixer.SetFloat(parametre, Mathf.Log10(Mathf.Max(value, 0.0001f)) * 20f);
            PlayerPrefs.SetFloat(anahtar, value);
        }
    }
}
