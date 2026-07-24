using UnityEngine;
using UnityEngine.InputSystem;
using _8likeGame.Scripts.Managers;

namespace _8likeGame.Scripts.Player
{
    public class PlayerInput : MonoBehaviour
    {
        private InputController inputController;
        private InputSystem_Actions _actions;
        private InputSystem_Actions.PlayerActions _PlayerinputAction;
        private InputSystem_Actions.GlobalActions _GlobalAction;

        /// <summary>
        ///     マウスを使用しているならtrue
        ///     移動量がマウス由来の際はdeltaTimeを乗算しないようにするために使用
        /// </summary>
        public bool IsUsingMouse => _PlayerinputAction.Look.activeControl?.device is Mouse;

        public Vector2 LookRotation { get; set; }
        public Vector2 MoveDirection { get; private set; }
        public bool ismoving => MoveDirection.magnitude > 0;
        public bool Pause => _GlobalAction.Pause.triggered; 
        private bool ScrollUp => _PlayerinputAction.ScrollUp.triggered;
        private bool ScrollDown => _PlayerinputAction.ScrollDown.triggered;
        public int Scroll
        {
            get
            {
                if (ScrollUp)
                    return 1;
                if (ScrollDown)
                    return -1;

                return 0;
            }
        }
        public bool Interact => _PlayerinputAction.Interact.triggered;
        public bool Sprint => _PlayerinputAction.Sprint.IsPressed();

        private void Awake()
        {
            inputController = GameManager.Instance._inputController;
            _actions = inputController._actions;
            _PlayerinputAction = _actions.Player;
            _GlobalAction = _actions.Global;
        }
        private void OnEnable()
        {
            PlayInputMode();
            GameManager.Instance.GameClear += InGameEndInputMode;
            GameManager.Instance.GameOver += InGameEndInputMode;

            GameManager.Instance.OnPausing += PauseInputMode;
            GameManager.Instance.ExitPause += PlayInputMode;
        }

        private void OnDisable()
        {
            InGameEndInputMode();

            GameManager.Instance.GameClear -= InGameEndInputMode;
            GameManager.Instance.GameOver -= InGameEndInputMode;

            GameManager.Instance.OnPausing += PauseInputMode;
            GameManager.Instance.ExitPause += PlayInputMode;
        }

        //InGameが終了したとき(ゲームオーバー、クリア状態)のインプット制御
        public void InGameEndInputMode()
        {
            _PlayerinputAction.Disable();
            _GlobalAction.Disable();
            inputController.UIActionEnable();
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        //ポーズ中のインプット制御
        public void PauseInputMode()
        {
            _PlayerinputAction.Disable();
            _GlobalAction.Enable();
            inputController.UIActionEnable();
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        //InGame中のインプット制御
        public void PlayInputMode()
        {
            _PlayerinputAction.Enable();
            _GlobalAction.Enable();
            inputController.UIActionDisable();
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void Update()
        {
            MoveDirection = _PlayerinputAction.Move.ReadValue<Vector2>();
            LookRotation = _PlayerinputAction.Look.ReadValue<Vector2>();
        }
    }
}
