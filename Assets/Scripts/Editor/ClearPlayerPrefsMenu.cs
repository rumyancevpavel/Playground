using UnityEditor;
using UnityEngine;

namespace Playground.EditorTools
{
    public static class ClearPlayerPrefsMenu
    {
        private const string MENU_PATH = "IAC/Leora/Clear PlayerPrefs";

        [MenuItem(MENU_PATH)]
        private static void ClearPlayerPrefs()
        {
            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();
            Debug.Log("All PlayerPrefs data has been deleted.");
        }
    }
}