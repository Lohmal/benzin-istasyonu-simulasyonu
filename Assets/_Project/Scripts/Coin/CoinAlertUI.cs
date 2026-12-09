using System.Collections.Generic;
using System.Text;
using UnityEngine;
using TMPro;

namespace BenzinIstasyonu
{
    [RequireComponent(typeof(CanvasGroup))]
    public class CoinAlertUI : MonoBehaviour
    {
        public static CoinAlertUI Instance { get; private set; }

        [Header("UI Referanslarý")]
        [SerializeField] private TMP_Text headerText;
        [SerializeField] private TMP_Text listText;
        [SerializeField] private Animator panelAnimator;

        [Header("Ayarlar")]
        [SerializeField] private string title = "Coinleri toplamayý unutma!";
        [SerializeField] private int maxVisibleLines = 5;
        [SerializeField] private string visibleBoolParam = "IsVisible";

        private CanvasGroup canvasGroup;
        private int visibleHash;

        private class AlertEntry
        {
            public string id;
            public string label;
            public int count;
        }

        // En yeni oluþan coin her zaman index 0'da (listenin en baþýnda) tutulur
        private readonly List<AlertEntry> entries = new List<AlertEntry>();

        private void Awake()
        {
            Instance = this;
            canvasGroup = GetComponent<CanvasGroup>();
            visibleHash = Animator.StringToHash(visibleBoolParam);

            if (headerText != null) headerText.text = title;

            SetVisibleState(false, instant: true);
            RefreshContent();
        }

        public void NotifyCoinSpawned(string locationId, string locationLabel, GameObject spawnedCoin)
        {
            int existingIndex = entries.FindIndex(e => e.id == locationId);
            AlertEntry entry;

            if (existingIndex >= 0)
            {
                entry = entries[existingIndex];
                entries.RemoveAt(existingIndex);
            }
            else
            {
                entry = new AlertEntry { id = locationId, label = locationLabel, count = 0 };
            }

            entry.count++;
            // Her yeni coin oluþtuðunda ilgili konum satýrý listenin en baþýna geçer
            entries.Insert(0, entry);

            if (spawnedCoin != null)
            {
                var tracker = spawnedCoin.AddComponent<SpawnedCoinTracker>();
                tracker.Init(locationId);
            }

            RefreshContent();
            SetVisibleState(true, instant: false);
        }

        public void NotifyCoinCollected(string locationId)
        {
            int index = entries.FindIndex(e => e.id == locationId);
            if (index < 0) return;

            entries[index].count--;
            if (entries[index].count <= 0)
            {
                entries.RemoveAt(index);
            }

            RefreshContent();
            if (entries.Count == 0)
            {
                SetVisibleState(false, instant: false);
            }
        }

        private void RefreshContent()
        {
            if (listText == null) return;

            if (entries.Count == 0)
            {
                listText.text = string.Empty;
                return;
            }

            StringBuilder sb = new StringBuilder();
            int limit = Mathf.Min(entries.Count, maxVisibleLines);

            for (int i = 0; i < limit; i++)
            {
                AlertEntry e = entries[i];
                sb.AppendLine(e.count > 1 ? $"• {e.label} ({e.count} coin)" : $"• {e.label}");
            }

            listText.text = sb.ToString().TrimEnd();
        }

        private void SetVisibleState(bool show, bool instant)
        {
            if (canvasGroup != null)
            {
                canvasGroup.interactable = show;
                canvasGroup.blocksRaycasts = show;
                if (instant)
                {
                    canvasGroup.alpha = show ? 1f : 0f;
                    transform.localScale = show ? Vector3.one : new Vector3(0.9f, 0.9f, 1f);
                }
            }

            if (panelAnimator != null)
            {
                if (panelAnimator.updateMode != AnimatorUpdateMode.UnscaledTime)
                {
                    panelAnimator.updateMode = AnimatorUpdateMode.UnscaledTime;
                }
                panelAnimator.SetBool(visibleHash, show);
            }
        }
    }

    public class SpawnedCoinTracker : MonoBehaviour
    {
        private string locationId;
        private bool initialized;

        public void Init(string id)
        {
            locationId = id;
            initialized = true;
        }

        private void OnDestroy()
        {
            if (initialized && CoinAlertUI.Instance != null)
            {
                CoinAlertUI.Instance.NotifyCoinCollected(locationId);
            }
        }
    }
}