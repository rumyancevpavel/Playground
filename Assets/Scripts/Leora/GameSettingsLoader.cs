using UnityEngine;
using UnityEngine.Audio;

namespace Playground.Leora
{
    public class GameSettingsLoader : MonoBehaviour
    {
        [SerializeField] private AudioMixer _mixer;

        private void Start()
        {
            ApplySavedResolution();
            ApplySavedVolumeLevel();
        }

        private void ApplySavedResolution()
        {
            var savedResolution = GameResolution.Load();
            Screen.SetResolution(savedResolution.Width, savedResolution.Height, savedResolution.Fullscreen);
        }

        private void ApplySavedVolumeLevel()
        {
            GameVolume.Apply(_mixer, GameVolume.Load());
        }
    }
}
