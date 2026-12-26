using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

namespace Playground.Leora
{
    public class SettingsMenu : MonoBehaviour
    {
        [SerializeField] private AudioMixer _mixer;
        [SerializeField] private Slider _volumeLevelSlider;
        [SerializeField] private TMP_Dropdown _resolutionsDropdown;
        [SerializeField] private Toggle _fullscreenToggle;

        private readonly List<Resolution> _supportedResolutions = new ();

        private void OnEnable()
        {
            _volumeLevelSlider.onValueChanged.AddListener(OnVolumeLevelSliderChange);
            _resolutionsDropdown.onValueChanged.AddListener(OnResolutionDropdownChange);
            _fullscreenToggle.onValueChanged.AddListener(OnFullScreenToggleChange);
        }

        private void OnDisable()
        {
            _volumeLevelSlider.onValueChanged.RemoveListener(OnVolumeLevelSliderChange);
            _resolutionsDropdown.onValueChanged.RemoveListener(OnResolutionDropdownChange);
            _fullscreenToggle.onValueChanged.RemoveListener(OnFullScreenToggleChange);
        }

        private void Start()
        {
            LoadVolumeLevel();
            BuildResolutionsDropdown();
            var savedResolution = GameResolution.Load(_fullscreenToggle.isOn);
            _fullscreenToggle.SetIsOnWithoutNotify(savedResolution.Fullscreen);
            var savedResolutionIndex = FindResolutionIndex(savedResolution.Width, savedResolution.Height);
            if (savedResolutionIndex < 0)
            {
                savedResolutionIndex = _supportedResolutions.Count - 1;
            }
            SelectResolutionDropdownOnly(savedResolutionIndex);
        }

        private void LoadVolumeLevel()
        {
            var savedVolumeLevel = GameVolume.Load(_volumeLevelSlider.maxValue);
            _volumeLevelSlider.SetValueWithoutNotify(savedVolumeLevel);
        }

        private void OnVolumeLevelSliderChange(float volumeLevel)
        {
            GameVolume.Apply(_mixer, volumeLevel);
            GameVolume.Save(volumeLevel);
        }

        private void BuildResolutionsDropdown()
        {
            _supportedResolutions.Clear();
            var resolutionLabels = new List<string>();
            foreach (var resolution in Screen.resolutions)
            {
                if (FindResolutionIndex(resolution.width, resolution.height) >= 0)
                {
                    continue;
                }
                var resolutionLabel = $"{resolution.width} x {resolution.height}";
                resolutionLabels.Add(resolutionLabel);
                _supportedResolutions.Add(resolution);
            }
            _resolutionsDropdown.ClearOptions();
            _resolutionsDropdown.AddOptions(resolutionLabels);
        }

        private int FindResolutionIndex(int width, int height)
        {
            return _supportedResolutions.FindIndex(resolution => resolution.width == width && resolution.height == height);
        }

        private void SelectResolutionDropdownOnly(int index)
        {
            _resolutionsDropdown.SetValueWithoutNotify(index);
        }

        private void ApplyResolution(int index, bool isFullscreen)
        {
            var selectedResolution = _supportedResolutions[index];
            Screen.SetResolution(selectedResolution.width, selectedResolution.height, isFullscreen);
            GameResolution.Save(selectedResolution, isFullscreen);
        }

        private void OnResolutionDropdownChange(int index)
        {
            ApplyResolution(index, _fullscreenToggle.isOn);
        }

        private void OnFullScreenToggleChange(bool isFullscreen)
        {
            ApplyResolution(_resolutionsDropdown.value, isFullscreen);
        }
    }
}
