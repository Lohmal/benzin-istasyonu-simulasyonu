using UnityEngine;
using UnityEngine.InputSystem;

namespace BenzinIstasyonu
{
    public class SettingsMenuController : MonoBehaviour
    {
        [SerializeField] private GameObject settingsPanel;
        [SerializeField] private bool pauseGameWhenOpen = true;

        void Start()
        {
            if (settingsPanel != null)
            {
                settingsPanel.SetActive(false);
            }

            if (pauseGameWhenOpen)
            {
                Time.timeScale = 1f;
            }
        }

        void Update()
        {
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                ToggleSettings();
            }
        }

        public void ToggleSettings()
        {
            if (settingsPanel == null) return;

            bool nextState = !settingsPanel.activeSelf;
            settingsPanel.SetActive(nextState);

            if (pauseGameWhenOpen)
            {
                Time.timeScale = nextState ? 0f : 1f;
            }
        }
    }
}