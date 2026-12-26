using UnityEngine;

namespace Playground.Leora
{
    public class OpenCloseGameMenu : MonoBehaviour
    {
        [SerializeField] private GameObject _gameMenu;
        
        public void ToggleGameMenu()
        {
            _gameMenu.SetActive(!_gameMenu.activeSelf);
        }
    }
}