using UnityEngine;
using UnityEngine.InputSystem;

namespace _8likeGame.Scripts.Managers
{
    public class InputController : MonoBehaviour
    {
        public InputSystem_Actions Actions { get; private set; }
        private InputSystem_Actions.UIActions _uiActions;

        void Awake()
        {
            Actions = new InputSystem_Actions();
            _uiActions = Actions.UI;
            _uiActions.Enable();
        }

        void OnDestroy()
        {
            _uiActions.Disable();
        }

        public bool GetIsGamePadUsed() => _uiActions.Navigate.activeControl?.device is Gamepad;
        public void UIActionEnable() => _uiActions.Enable();
        public void UIActionDisable() => _uiActions.Disable();
    }
}
