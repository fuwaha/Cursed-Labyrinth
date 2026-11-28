using UnityEngine;
using UnityEngine.InputSystem;
using _8likeGame.Scripts.Managers;

namespace _8likeGame.Scripts.Player
{
    public class PlayerInput : MonoBehaviour
    {
        private InputSystem_Actions _actions;
        private InputSystem_Actions.PlayerActions _playerInputAction;
        private InputSystem_Actions.GlobalActions _globalAction;

        /// <summary>
        ///     マウスを使用しているならtrue
        ///     移動量がマウス由来の際はdeltaTimeを乗算しないようにするために使用
        /// </summary>
        public bool IsUsingMouse => _playerInputAction.Look.activeControl?.device is Mouse;

        public Vector2 LookRotation { get; set; }
        public Vector2 MoveDirection { get; private set; }
        public bool IsMoving => MoveDirection.magnitude > 0;
        public bool IsPausePressed => _globalAction.Pause.triggered;
        private bool IsScrollUp => _playerInputAction.ScrollUp.triggered;
        private bool IsScrollDown => _playerInputAction.ScrollDown.triggered;
        public int Scroll
        {
            get
            {
                if (IsScrollUp)
                    return 1;
                if (IsScrollDown)
                    return -1;

                return 0;
            }
        }
        public bool IsInteract => _playerInputAction.Interact.triggered;
        public bool IsSprint => _playerInputAction.Sprint.IsPressed();

        private void Awake()
        {
            _actions = new InputSystem_Actions();
            _playerInputAction = _actions.Player;
            _globalAction = _actions.Global;
        }
        private void OnEnable()
        {
            PlayInputMode();
            GameManager.Instance.OnGameClear += InGameEndInputMode;
            GameManager.Instance.OnGameOver += InGameEndInputMode;

            GameManager.Instance.OnPausing += PauseInputMode;
            GameManager.Instance.OnExitPause += PlayInputMode;
        }

        private void OnDisable()
        {
            InGameEndInputMode();

            GameManager.Instance.OnGameClear -= InGameEndInputMode;
            GameManager.Instance.OnGameOver -= InGameEndInputMode;

            GameManager.Instance.OnPausing += PauseInputMode;
            GameManager.Instance.OnExitPause += PlayInputMode;
        }

        //InGameが終了したとき(ゲームオーバー、クリア状態)のインプット制御
        public void InGameEndInputMode()
        {
            _playerInputAction.Disable();
            _globalAction.Disable();
            _actions.UI.Enable();
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        //ポーズ中のインプット制御
        public void PauseInputMode()
        {
            _playerInputAction.Disable();
            _globalAction.Enable();
            _actions.UI.Enable();
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        //InGame中のインプット制御
        public void PlayInputMode()
        {
            _playerInputAction.Enable();
            _globalAction.Enable();
            _actions.UI.Disable();
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void Update()
        {
            MoveDirection = _playerInputAction.Move.ReadValue<Vector2>();
            LookRotation = _playerInputAction.Look.ReadValue<Vector2>();
        }
    }
}
