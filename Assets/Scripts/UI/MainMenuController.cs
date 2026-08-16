using UnityEngine;
using UnityEngine.UI;

namespace NSC.UI
{
    /// <summary>
    /// Owns the authored MainMenu settings card. The UI itself is scene content;
    /// this component only connects its controls to the application's settings.
    /// </summary>
    public sealed class MainMenuController : MonoBehaviour
    {
        private const string MasterVolumePreference = "NSC.MasterVolume";

        [Header("Main Menu Buttons")]
        [SerializeField] private Button _settingsButton;
        [SerializeField] private Button _quitButton;

        [Header("Settings Card")]
        [SerializeField] private GameObject _settingsPanel;
        [SerializeField] private Scrollbar _masterVolumeScrollbar;
        [SerializeField] private Button _backButton;

        private void Awake()
        {
            _settingsButton?.onClick.AddListener(OpenSettings);
            _quitButton?.onClick.AddListener(QuitGame);
            _backButton?.onClick.AddListener(CloseSettings);

            if (_masterVolumeScrollbar != null)
            {
                _masterVolumeScrollbar.onValueChanged.AddListener(ApplyMasterVolume);
                _masterVolumeScrollbar.SetValueWithoutNotify(PlayerPrefs.GetFloat(MasterVolumePreference, 1f));
                ApplyMasterVolume(_masterVolumeScrollbar.value);
            }

            CloseSettings();
        }

        private void OnDestroy()
        {
            _settingsButton?.onClick.RemoveListener(OpenSettings);
            _quitButton?.onClick.RemoveListener(QuitGame);
            _backButton?.onClick.RemoveListener(CloseSettings);
            _masterVolumeScrollbar?.onValueChanged.RemoveListener(ApplyMasterVolume);
        }

        public void OpenSettings()
        {
            if (_settingsPanel != null)
                _settingsPanel.SetActive(true);
        }

        public void CloseSettings()
        {
            if (_settingsPanel != null)
                _settingsPanel.SetActive(false);
        }

        public void ApplyMasterVolume(float value)
        {
            float clampedValue = Mathf.Clamp01(value);
            AudioListener.volume = clampedValue;
            PlayerPrefs.SetFloat(MasterVolumePreference, clampedValue);
            PlayerPrefs.Save();
        }

        public void QuitGame()
        {
            PlayerPrefs.Save();

#if UNITY_EDITOR
            Debug.Log("[MainMenuController] Quit requested. Application.Quit only exits a built player.");
#else
            Application.Quit();
#endif
        }
    }
}
