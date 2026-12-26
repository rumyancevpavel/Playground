using UnityEngine;
using UnityEngine.Audio;

namespace Playground.Leora
{
    public static class GameVolume
    {
        private const string VOLUME_LEVEL_KEY = "volume_level";
        private const string MIXER_VOLUME_PARAMETER = "MasterVolume";
        private const float MIN_VOLUME_LEVEL = 0.0001f;

        public static void Apply(AudioMixer mixer, float volumeLevel)
        {
            // The volume level is linear (0..1), the mixer expects decibels (-80..0).
            var decibels = Mathf.Log10(Mathf.Max(volumeLevel, MIN_VOLUME_LEVEL)) * 20f;
            mixer.SetFloat(MIXER_VOLUME_PARAMETER, decibels);
        }

        public static void Save(float volumeLevel)
        {
            PlayerPrefs.SetFloat(VOLUME_LEVEL_KEY, volumeLevel);
        }

        public static float Load(float defaultVolumeLevel = 1f)
        {
            return PlayerPrefs.GetFloat(VOLUME_LEVEL_KEY, defaultVolumeLevel);
        }
    }
}
