using NSC.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace NSC.UI
{
    /// <summary>
    /// Owns the MainScene pause overlay and its UI Toolkit controls.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class PauseMenuController : MonoBehaviour
    {
        private const string MasterVolumePreference = "NSC.MasterVolume";

        private UIDocument _document;
        private VisualElement _overlay;
        private VisualElement _pauseView;
        private VisualElement _settingsView;
        private Button _resumeButton;
        private Button _settingsButton;
        private Button _quitButton;
        private Button _settingsBackButton;
        private Slider _masterVolumeSlider;

        private bool _isBound;
        private bool _isPaused;
        private bool _isShowingSettings;
        private float _timeScaleBeforePause = 1f;

        private void Awake()
        {
            _document = GetComponent<UIDocument>();
        }

        private void Start()
        {
            BindUi();
        }

        private void Update()
        {
            if (!_isBound)
                BindUi();

            if (Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame)
                return;

            if (!_isPaused)
                PauseGame();
            else if (_isShowingSettings)
                ShowPauseView();
            else
                ResumeGame();
        }

        private void OnDisable()
        {
            UnbindUi();

            if (_isPaused)
                ResumeGame();
        }

        public void PauseGame()
        {
            if (_isPaused || !_isBound)
                return;

            _timeScaleBeforePause = Time.timeScale;
            Time.timeScale = 0f;
            _isPaused = true;
            GameStateManager.Instance?.SetPaused(true);

            ShowPauseView();
            _overlay.style.display = DisplayStyle.Flex;
            _resumeButton.schedule.Execute(_resumeButton.Focus);
            Debug.Log("[PauseMenuController] Game paused.");
        }

        public void ResumeGame()
        {
            if (!_isPaused)
                return;

            _overlay.style.display = DisplayStyle.None;
            _isPaused = false;
            _isShowingSettings = false;
            Time.timeScale = _timeScaleBeforePause;
            GameStateManager.Instance?.SetPaused(false);
            Debug.Log("[PauseMenuController] Game resumed.");
        }

        private void BindUi()
        {
            if (_isBound || _document == null || _document.rootVisualElement == null)
                return;

            VisualElement root = _document.rootVisualElement;
            _overlay = root.Q<VisualElement>("pause-overlay");
            _pauseView = root.Q<VisualElement>("pause-view");
            _settingsView = root.Q<VisualElement>("settings-view");
            _resumeButton = root.Q<Button>("resume-button");
            _settingsButton = root.Q<Button>("settings-button");
            _quitButton = root.Q<Button>("quit-button");
            _settingsBackButton = root.Q<Button>("settings-back-button");
            _masterVolumeSlider = root.Q<Slider>("master-volume-slider");

            if (_overlay == null || _pauseView == null || _settingsView == null
                || _resumeButton == null || _settingsButton == null || _quitButton == null
                || _settingsBackButton == null || _masterVolumeSlider == null)
            {
                Debug.LogError("[PauseMenuController] PauseMenu.uxml is missing one or more required named elements.");
                return;
            }

            _resumeButton.clicked += ResumeGame;
            _settingsButton.clicked += ShowSettingsView;
            _quitButton.clicked += QuitGame;
            _settingsBackButton.clicked += ShowPauseView;
            _masterVolumeSlider.RegisterValueChangedCallback(HandleMasterVolumeChanged);

            float savedVolume = PlayerPrefs.GetFloat(MasterVolumePreference, AudioListener.volume);
            _masterVolumeSlider.SetValueWithoutNotify(Mathf.Clamp01(savedVolume));
            ApplyMasterVolume(savedVolume);

            _overlay.style.display = DisplayStyle.None;
            _isBound = true;
        }

        private void UnbindUi()
        {
            if (!_isBound)
                return;

            _resumeButton.clicked -= ResumeGame;
            _settingsButton.clicked -= ShowSettingsView;
            _quitButton.clicked -= QuitGame;
            _settingsBackButton.clicked -= ShowPauseView;
            _masterVolumeSlider.UnregisterValueChangedCallback(HandleMasterVolumeChanged);
            _isBound = false;
        }

        private void ShowSettingsView()
        {
            _isShowingSettings = true;
            _pauseView.style.display = DisplayStyle.None;
            _settingsView.style.display = DisplayStyle.Flex;
            _settingsBackButton.schedule.Execute(_settingsBackButton.Focus);
        }

        private void ShowPauseView()
        {
            _isShowingSettings = false;
            _pauseView.style.display = DisplayStyle.Flex;
            _settingsView.style.display = DisplayStyle.None;
        }

        private void HandleMasterVolumeChanged(ChangeEvent<float> evt)
        {
            ApplyMasterVolume(evt.newValue);
        }

        private static void ApplyMasterVolume(float value)
        {
            float clampedValue = Mathf.Clamp01(value);
            AudioListener.volume = clampedValue;
            PlayerPrefs.SetFloat(MasterVolumePreference, clampedValue);
            PlayerPrefs.Save();
        }

        private static void QuitGame()
        {
            PlayerPrefs.Save();

#if UNITY_EDITOR
            Debug.Log("[PauseMenuController] Quit requested. Application.Quit only exits a built player.");
#else
            Application.Quit();
#endif
        }
    }
}
