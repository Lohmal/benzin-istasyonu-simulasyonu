using UnityEngine;

namespace BenzinIstasyonu
{
    // Esc tuşunu OyunMenusu yönetir
    public class SettingsMenuController : MonoBehaviour
    {
        const string Pencere = "ayarlar";

        [SerializeField] private GameObject settingsPanel;
        [SerializeField] private bool pauseGameWhenOpen = true;

        public bool Acik => settingsPanel != null && settingsPanel.activeSelf;

        void Start()
        {
            if (settingsPanel != null)
            {
                settingsPanel.SetActive(false);
            }
        }

        public void ToggleSettings()
        {
            if (settingsPanel == null) return;

            settingsPanel.SetActive(!settingsPanel.activeSelf);

            if (pauseGameWhenOpen)
            {
                Duraklatma.Ayarla(Pencere, settingsPanel.activeSelf);
            }
        }
    }
}
