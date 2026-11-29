using UnityEngine;
using UnityEngine.InputSystem;
using Gidigbo.UI;
using UnityEngine.SceneManagement;

namespace Gidigbo.Interaction
{
    public class MapLevelSelector : InspectableObject
    {
        [System.Serializable]
        public struct LevelPin
        {
            public string levelName;
            public Transform pinTransform;
            public int levelNumber;

            [HideInInspector] public Vector3 originalScale;
            [HideInInspector] public MeshRenderer meshRenderer;
            [HideInInspector] public Material material;
            [HideInInspector] public Color originalColor;
        }

        [Header("Map & Level Pins")]
        [SerializeField] private LevelPin[] levelPins;
        [SerializeField] private float selectedScaleMultiplier = 1.3f;
        [SerializeField] private Color selectedPinColor = Color.green;

        private int _currentIndex = 0;
        private bool _isSelectorActive = false;
        private UIManager _uiManager;

        protected override void Awake()
        {
            base.Awake();
            _uiManager = FindFirstObjectByType<UIManager>();

            for (int i = 0; i < levelPins.Length; i++)
            {
                if (levelPins[i].pinTransform != null)
                {
                    levelPins[i].originalScale = levelPins[i].pinTransform.localScale;
                    levelPins[i].meshRenderer = levelPins[i].pinTransform.GetComponentInChildren<MeshRenderer>();
                    if (levelPins[i].meshRenderer != null)
                    {
                        levelPins[i].material = levelPins[i].meshRenderer.material;
                        if (levelPins[i].material.HasProperty("_Color"))
                            levelPins[i].originalColor = levelPins[i].material.color;
                        else if (levelPins[i].material.HasProperty("_BaseColor"))
                            levelPins[i].originalColor = levelPins[i].material.GetColor("_BaseColor");
                    }
                }
            }
        }

        public override void OnInspectEnter()
        {
            _isSelectorActive = true;
            _currentIndex = 0;
            UpdatePinVisuals();

            // Trigger Map UI elements
            string currentLevelName = levelPins.Length > 0 ? levelPins[_currentIndex].levelName : "No Levels";
            _uiManager?.ShowInspectionUI(true, currentLevelName);
        }

        public override void OnInspectExit()
        {
            _isSelectorActive = false;
            ResetPinVisuals();
            _uiManager?.HideInspectionUI();
        }

        public void HandleMapInput()
        {
            if (!_isSelectorActive || levelPins.Length == 0)
                return;

            int oldIndex = _currentIndex;

            if (Keyboard.current != null)
            {
                // Select previous level.
                if (Keyboard.current.aKey.wasPressedThisFrame ||
                    Keyboard.current.leftArrowKey.wasPressedThisFrame)
                {
                    _currentIndex--;

                    if (_currentIndex < 0)
                        _currentIndex = levelPins.Length - 1;
                }

                // Select next level.
                if (Keyboard.current.dKey.wasPressedThisFrame ||
                    Keyboard.current.rightArrowKey.wasPressedThisFrame)
                {
                    _currentIndex++;

                    if (_currentIndex >= levelPins.Length)
                        _currentIndex = 0;
                }
            }

            // Update selected pin.
            if (oldIndex != _currentIndex)
            {
                UpdatePinVisuals();

                string activeName = levelPins[_currentIndex].levelName;

                _uiManager?.UpdateLevelIndicator(activeName);

                Debug.Log($"Selected Level: {activeName}");
            }

            // Confirm level selection.
            if (Keyboard.current != null &&
                (Keyboard.current.enterKey.wasPressedThisFrame ||
                 Keyboard.current.numpadEnterKey.wasPressedThisFrame))
            {
                LoadSelectedLevel();
            }
        }

        private void UpdatePinVisuals()
        {
            for (int i = 0; i < levelPins.Length; i++)
            {
                if (levelPins[i].pinTransform == null) continue;

                if (i == _currentIndex)
                {
                    levelPins[i].pinTransform.localScale = levelPins[i].originalScale * selectedScaleMultiplier;
                    if (levelPins[i].material != null)
                    {
                        if (levelPins[i].material.HasProperty("_Color")) levelPins[i].material.color = selectedPinColor;
                        if (levelPins[i].material.HasProperty("_BaseColor")) levelPins[i].material.SetColor("_BaseColor", selectedPinColor);
                    }
                }
                else
                {
                    levelPins[i].pinTransform.localScale = levelPins[i].originalScale;
                    if (levelPins[i].material != null)
                    {
                        if (levelPins[i].material.HasProperty("_Color")) levelPins[i].material.color = levelPins[i].originalColor;
                        if (levelPins[i].material.HasProperty("_BaseColor")) levelPins[i].material.SetColor("_BaseColor", levelPins[i].originalColor);
                    }
                }
            }
        }

        private void ResetPinVisuals()
        {
            for (int i = 0; i < levelPins.Length; i++)
            {
                if (levelPins[i].pinTransform == null) continue;
                levelPins[i].pinTransform.localScale = levelPins[i].originalScale;
                if (levelPins[i].material != null)
                {
                    if (levelPins[i].material.HasProperty("_Color")) levelPins[i].material.color = levelPins[i].originalColor;
                    if (levelPins[i].material.HasProperty("_BaseColor")) levelPins[i].material.SetColor("_BaseColor", levelPins[i].originalColor);
                }
            }
        }

        private void LoadSelectedLevel()
        {
            int levelNumber = levelPins[_currentIndex].levelNumber;

            if (levelNumber < 0 ||
                levelNumber >= SceneManager.sceneCountInBuildSettings ||
                !Application.CanStreamedLevelBeLoaded(levelNumber))
            {
                Debug.LogError(
                    $"Cannot load level with build index {levelNumber}."
                );

                return;
            }

            Debug.Log(
                $"Loading {levelPins[_currentIndex].levelName} " +
                $"(Scene Index: {levelNumber})"
            );

            SceneManager.LoadScene(levelNumber);
        }
    }
}