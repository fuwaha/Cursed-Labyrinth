using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace _8likeGame.Scripts.UI
{
    public class SetSelectObject : MonoBehaviour
    {
        [SerializeField] private GameObject _firstSelectedButton;
        public void SetFirstSelectedButton(GameObject button) =>
            _firstSelectedButton = button;

        private bool _hasSelection = false;
        InputDevice _device;

        private void OnEnable()
        {
            InputSystem.onActionChange += OnActionChange;
            if (_device is Gamepad)
                EventSystem.current.SetSelectedGameObject(_firstSelectedButton);
        }

        private void OnDisable()
        {
            InputSystem.onActionChange -= OnActionChange;
        }

        private void OnActionChange(
            object obj,
            InputActionChange change)
        {
            if (change != InputActionChange.ActionPerformed)
                return;

            if (obj is not InputAction action)
                return;

            _device =
                action.activeControl?.device;

            if (_device is Keyboard || _device is Mouse && _hasSelection)
            {
                EventSystem.current.SetSelectedGameObject(null);
                _hasSelection = false;
                return;
            }

            if (_device is Gamepad && !_hasSelection)
            {
                EventSystem.current.SetSelectedGameObject(_firstSelectedButton);
                _hasSelection = true;
            }
        }
    }
}
