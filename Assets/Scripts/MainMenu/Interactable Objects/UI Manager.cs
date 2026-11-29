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

        [Header("Item Description UI")]
        [SerializeField] private GameObject itemDescriptionPanel;
        [SerializeField] private TextMeshProUGUI itemNameText;
        [SerializeField] private TextMeshProUGUI itemDescriptionText;

        private void Awake()
        {
            HideAll();
        }

        public void HideAll()
        {
            if (lookPromptText)
                lookPromptText.gameObject.SetActive(false);

            if (exitPromptText)
                exitPromptText.gameObject.SetActive(false);

            if (scrollPromptText)
                scrollPromptText.gameObject.SetActive(false);

            if (levelIndicatorText)
                levelIndicatorText.gameObject.SetActive(false);

            HideItemDescription();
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

        public void ShowInspectionUI(
            bool isMapSelector,
            string levelName = "")
        {
            HideLookPrompt();

            if (exitPromptText != null)
            {
                exitPromptText.text =
                    "Press E / Right Click to Exit";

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
            if (exitPromptText)
                exitPromptText.gameObject.SetActive(false);

            if (scrollPromptText)
                scrollPromptText.gameObject.SetActive(false);

            if (levelIndicatorText)
                levelIndicatorText.gameObject.SetActive(false);

            HideItemDescription();
        }

        // Display the inspected artefact's information.
        public void ShowItemDescription(
            string itemName,
            string description)
        {
            if (itemNameText != null)
            {
                itemNameText.text = itemName;
            }

            if (itemDescriptionText != null)
            {
                itemDescriptionText.text = description;
            }

            if (itemDescriptionPanel != null)
            {
                itemDescriptionPanel.SetActive(true);
            }
        }

        // Hide the artefact information panel.
        public void HideItemDescription()
        {
            if (itemDescriptionPanel != null)
            {
                itemDescriptionPanel.SetActive(false);
            }
        }
    }
}