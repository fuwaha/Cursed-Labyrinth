using UnityEngine;
using UnityEngine.InputSystem;

namespace _8likeGame.Scripts.Managers
{
    public class InputController : MonoBehaviour
    {
        public InputSystem_Actions _actions { get; private set; }
        private InputSystem_Actions.UIActions _UIAction;

        void Awake()
        {
            _actions = new InputSystem_Actions();
            _UIAction = _actions.UI;
            _UIAction.Enable();
        }

        void OnDestroy()
        {
            _UIAction.Disable();
        }

        public bool GetIsGamePadUsed() => _UIAction.Navigate.activeControl?.device is Gamepad;
        public void UIActionEnable() => _UIAction.Enable();
        public void UIActionDisable() => _UIAction.Disable();
    }
}
