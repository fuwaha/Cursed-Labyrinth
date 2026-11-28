using UnityEngine;
using UnityEngine.SceneManagement;
using System;

namespace _8likeGame.Scripts.Managers
{
    public class GameManager : MonoBehaviour
    {
        public enum GameMode
        {
            Release,
            Debug
        }

        public enum State
        {
            Title,
            Main,
            GameOver,
            GameClear,
            Load,
        }

        //------------state用の関数、変数--------------//
        [SerializeField] private State _startState;
        private State _currentState;
        private void SetState(State state) => _currentState = state;

        [SerializeField] private GameMode _gameMode;
        public GameMode GetGameMode() => _gameMode;

        //--------------ゲームイベント----------//
        public event Action OnGameClear;
        public event Action OnGameOver;
        //リスポーンの発火等の処理だけはゲームの状態遷移用の関数をまとめているところにある
        public event Action OnReSpawn;
        public void ClearGame()
        {
            OnGameClear?.Invoke();
        }
        public void EndGame()
        {
            OnGameOver?.Invoke();
        }

        //--------------ポーズ関連の関数、変数---------------//
        private bool _isPause;
        public event Action OnPausing;
        public event Action OnExitPause;
        //PlayerLogicで実行
        public void SwitchPausingFromKey(bool isPausePressed)
        {
            if (!isPausePressed) return;

            if (!_isPause)
            {
                OnPausing?.Invoke();
                _isPause = true;
                Time.timeScale = 0;
                return;
            }

            if (_isPause)
            {
                OnExitPause?.Invoke();
                _isPause = false;
                Time.timeScale = 1;
            }
        }

        //UIからもポーズ状態から抜けられるように
        public void SwitchPausingFromUI()
        {
            if (_isPause)
            {
                OnExitPause?.Invoke();
                _isPause = false;
                Time.timeScale = 1;
            }
        }

        //--------Managers-----------//
        [SerializeField] private SceneController _sceneController;
        [SerializeField] private StageManager _stageManager;
        [SerializeField] private InputController _inputController;
        [SerializeField] private UIManager _uiManager;
        [SerializeField] private AudioManager _audioManager;
        public static GameManager Instance { get; private set; }
        public SceneController SceneController { get; private set; }
        public StageManager StageManager { get; private set; }
        public InputController InputController { get; private set; }
        public UIManager UIManager { get; private set; }
        public AudioManager AudioManager { get; private set; }

        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }

            SceneController = _sceneController;
            StageManager = _stageManager;
            InputController = _inputController;
            UIManager = _uiManager;
            AudioManager = _audioManager;
            _currentState = _startState;
        }

        void OnEnable()
        {
            SceneManager.sceneLoaded += GameSetup;
            SceneManager.sceneUnloaded += GameRefresh;
        }

        void OnDisable()
        {
            SceneManager.sceneLoaded -= GameSetup;
            SceneManager.sceneUnloaded -= GameRefresh;
        }

        //-------------ゲームの状態遷移用の関数-------------//
        public void StartGame()
        {
            UIManager.OnFadeEnd += SceneController.LoadLoadingScene;
            UIManager.FadeOut();
            SetState(State.Load);
        }

        public void ReStartGame()
        {
            UIManager.OnFadeEnd += SceneController.LoadInGameScene;
            UIManager.FadeOut();
            SetState(State.Main);
        }

        public void ReSpawnPlayer()
        {
            UIManager.FadeOut();
            UIManager.OnFadeEnd += HandleFadeEnd;
        }

        private void HandleFadeEnd()
        {
            UIManager.ClearFadeEndEvent();

            OnReSpawn?.Invoke();

            UIManager.FadeIn();
        }

        public void ReturnTitle()
        {
            _isPause = false;
            Time.timeScale = 1;
            UIManager.OnFadeEnd += SceneController.LoadTitleScene;
            UIManager.FadeOut();
            SetState(State.Title);
        }

        public void StageGenerateCompleted()
        {
            SceneController.LoadInGameScene();
            SetState(State.Main);
        }

        //------------------シーン読み込みごとの初期化、開放------------------//
        private void GameSetup(Scene scene, LoadSceneMode mode)
        {
            if (GetGameMode() == GameMode.Release)
            {
                switch (_currentState)
                {
                    case State.Title:
                        StageManager.ResetStageData();
                        //ReturnTitleでOnFadeEndに登録したのを解除
                        UIManager.OnFadeEnd -= SceneController.LoadTitleScene;
                        UIManager.FadeIn();
                        break;
                    case State.Load:
                        //StartGameでOnFadeEndに登録したのを解除
                        UIManager.OnFadeEnd -= SceneController.LoadLoadingScene;
                        break;
                    case State.Main:
                        //ReStartGameでOnFadeEndに登録したのを解除
                        UIManager.OnFadeEnd -= SceneController.LoadInGameScene;
                        UIManager.FadeIn();
                        break;
                }
            }
        }

        private void GameRefresh(Scene scene)
        {
            // if (GetGameMode() == GameMode.Debug) return;

            // switch (_currentState)
            // {
            //     case State.Title:
            //         StageManager.ResetStageData();
            //         break;
            //     case State.Load:
            //         break;
            //     case State.Main:
            //         break;
            // }
        }


    }
}
