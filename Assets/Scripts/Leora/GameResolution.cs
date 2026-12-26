using UnityEngine;

namespace Playground.Leora
{
    public static class GameResolution
    {
        private const string CURRENT_RESOLUTION_KEY = "current_resolution";
        public static void Save(Resolution resolution, bool fullscreen)
        {
            var gameResolution = new GameResolutionData(resolution.width, resolution.height, fullscreen);
            var gameResolutionJson = JsonUtility.ToJson(gameResolution);
            PlayerPrefs.SetString(CURRENT_RESOLUTION_KEY, gameResolutionJson);
        }

        public static GameResolutionData Load(bool fullscreen = true)
        {
            var gameResolutionJson = PlayerPrefs.GetString(CURRENT_RESOLUTION_KEY, string.Empty);
            if (string.IsNullOrWhiteSpace(gameResolutionJson))
            {
                Save(Screen.currentResolution, fullscreen);
                gameResolutionJson = PlayerPrefs.GetString(CURRENT_RESOLUTION_KEY);
            }
            return JsonUtility.FromJson<GameResolutionData>(gameResolutionJson);
        }
    }
}