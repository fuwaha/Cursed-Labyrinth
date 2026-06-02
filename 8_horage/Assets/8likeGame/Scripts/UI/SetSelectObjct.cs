using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class SetSelectObject : MonoBehaviour
{
    [SerializeField] private GameObject firstSelectedButton;
    public void SetFirstSelectedButton(GameObject button) =>
        firstSelectedButton = button;
    
    private bool hasSelection = false;
    InputDevice device;

    private void OnEnable()
    {
        InputSystem.onActionChange += OnActionChange;
        if (device is Gamepad)
            EventSystem.current.SetSelectedGameObject(firstSelectedButton);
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

        device =
            action.activeControl?.device;

        if (device is Keyboard || device is Mouse && hasSelection)
        {
            EventSystem.current.SetSelectedGameObject(null);
            hasSelection = false;
            return;
        }
        
        if (device is Gamepad && !hasSelection)
        {
            EventSystem.current.SetSelectedGameObject(firstSelectedButton);
            hasSelection = true;
        }
    }
}