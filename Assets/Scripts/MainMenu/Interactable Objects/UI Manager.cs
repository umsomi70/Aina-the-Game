 using UnityEngine;
using TMPro;

namespace Gidigbo.UI
{
    public class UIManager : MonoBehaviour
    {
        [Header("TextMeshPro UI References")]
        [SerializeField] private TextMeshProUGUI lookPromptText;
        [SerializeField] private TextMeshProUGUI exitPromptText;
        [SerializeField] private TextMeshProUGUI scrollPromptText;
        [SerializeField] private TextMeshProUGUI levelIndicatorText;

        [Header("Inspection Action Bar (Z / R / E)")]
        [SerializeField] private GameObject inspectionActionBar;
        [SerializeField] private TextMeshProUGUI zoomPromptText;
        [SerializeField] private TextMeshProUGUI readPromptText;

        [Header("Inspection Prompt Labels")]
        [SerializeField] private string exitLabel = "Exit";
        [SerializeField] private string zoomLabel = "Zoom";
        [SerializeField] private string unzoomLabel = "Unzoom";
        [SerializeField] private string readLabel = "Read";
        [SerializeField] private string closeReadLabel = "Close";

        [Header("Item Description UI")]
        [SerializeField] private GameObject itemDescriptionPanel;
        [SerializeField] private TextMeshProUGUI itemNameText;
        [SerializeField] private TextMeshProUGUI itemDescriptionText;

        public bool IsDescriptionVisible { get; private set; }

        private void Awake()
        {
            HideAll();
        }

        public void HideAll()
        {
            if (lookPromptText) lookPromptText.gameObject.SetActive(false);
            if (exitPromptText) exitPromptText.gameObject.SetActive(false);
            if (scrollPromptText) scrollPromptText.gameObject.SetActive(false);
            if (levelIndicatorText) levelIndicatorText.gameObject.SetActive(false);

            HideInspectionUI();
        }

        public void ShowLookPrompt(string promptMessage)
        {
            if (lookPromptText != null)
            {
                lookPromptText.text = promptMessage;
                lookPromptText.gameObject.SetActive(true);
            }
        }

        public void HideLookPrompt()
        {
            if (lookPromptText)
                lookPromptText.gameObject.SetActive(false);
        }

        public void ShowInspectionUI(bool isMapSelector, string levelName = "")
        {
            HideLookPrompt();

            // Turn on the Z / R / E action bar.
            if (inspectionActionBar != null)
                inspectionActionBar.SetActive(true);

            if (zoomPromptText != null)
                zoomPromptText.text = zoomLabel;

            if (readPromptText != null)
                readPromptText.text = readLabel;

            if (exitPromptText != null)
            {
                exitPromptText.text = exitLabel;
                exitPromptText.gameObject.SetActive(true);
            }

            if (isMapSelector)
            {
                if (scrollPromptText != null)
                {
                    scrollPromptText.text =
                        "Use A / D to Cycle Levels\n" +
                        "Press Enter to Select Level";
                    scrollPromptText.gameObject.SetActive(true);
                }

                UpdateLevelIndicator(levelName);
            }

            HideItemDescription();
        }

        public void UpdateLevelIndicator(string levelName)
        {
            if (levelIndicatorText != null)
            {
                levelIndicatorText.text = levelName;
                levelIndicatorText.gameObject.SetActive(true);
            }
        }

        public void HideInspectionUI()
        {
            if (inspectionActionBar != null)
                inspectionActionBar.SetActive(false);

            if (exitPromptText)
                exitPromptText.gameObject.SetActive(false);

            if (scrollPromptText)
                scrollPromptText.gameObject.SetActive(false);

            if (levelIndicatorText)
                levelIndicatorText.gameObject.SetActive(false);

            HideItemDescription();
        }

        public void ShowItemDescription(string itemName, string description)
        {
            if (itemNameText != null) itemNameText.text = itemName;
            if (itemDescriptionText != null) itemDescriptionText.text = description;
            if (itemDescriptionPanel != null) itemDescriptionPanel.SetActive(true);

            IsDescriptionVisible = true;

            if (readPromptText != null)
                readPromptText.text = closeReadLabel;
        }

        public void HideItemDescription()
        {
            if (itemDescriptionPanel != null)
                itemDescriptionPanel.SetActive(false);

            IsDescriptionVisible = false;

            if (readPromptText != null)
                readPromptText.text = readLabel;
        }

        public void ToggleItemDescription(string itemName, string description)
        {
            if (IsDescriptionVisible)
                HideItemDescription();
            else
                ShowItemDescription(itemName, description);
        }

        public void UpdateZoomPrompt(bool isZoomed)
        {
            if (zoomPromptText != null)
                zoomPromptText.text = isZoomed ? unzoomLabel : zoomLabel;
        }
    }
}