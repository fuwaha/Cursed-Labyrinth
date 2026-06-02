using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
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
    [SerializeField] private State startState;
    private State currentState;
    private void SetState(State state) => currentState = state;

    [SerializeField] private GameMode gameMode;
    public GameMode GetGameMode() => gameMode;

    //--------------ゲームイベント----------//
    public event Action GameClear;
    public event Action GameOver;
    //リスポーンの発火等の処理だけはゲームの状態遷移用の関数をまとめているところにある
    public event Action ReSpawn;
    public void OnGameClear()
    {
        GameClear?.Invoke();
    }
    public void OnGameOver()
    {
        GameOver?.Invoke();
    }

    //--------------ポーズ関連の関数、変数---------------//
    private bool isPause;
    public event Action OnPausing;
    public event Action ExitPause;
    //PlayerLogicで実行
    public void SwitchPausingFromKey(bool Pause)
    {
        if (!Pause) return;

        if (!isPause)
        {
            OnPausing?.Invoke();
            isPause = true;
            Time.timeScale = 0;
            return;
        }

        if (isPause)
        {
            ExitPause?.Invoke();
            isPause = false;
            Time.timeScale = 1;
        }
    }

    //UIからもポーズ状態から抜けられるように
    public void switchPausingFromUI()
    {
        if (isPause)
        {
            ExitPause?.Invoke();
            isPause = false;
            Time.timeScale = 1;
        }
    }

    //--------Managers-----------//
    [SerializeField] private SceneController sceneContoller;
    [SerializeField] private StageManager stageManager;
    [SerializeField] private PlayerManager playerManager;
    [SerializeField] private InputController inputController;
    [SerializeField] private UIManager uiManager;
    [SerializeField] private AudioManager audioManager;
    public static GameManager Instance { get; private set; }
    public SceneController _sceneContoller { get; private set; }
    public StageManager _stageManager { get; private set; }
    public PlayerManager _playerManager { get; private set; }
    public InputController _inputController { get; private set; }
    public UIManager _uiManager { get; private set; }
    public AudioManager _audioManager { get; private set; }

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

        _sceneContoller = sceneContoller;
        _stageManager = stageManager;
        _playerManager = playerManager;
        _inputController = inputController;
        _uiManager = uiManager;
        _audioManager = audioManager;
        currentState = startState;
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
        _uiManager.fadeEndEvent += _sceneContoller.LoadLoadingScene;
        _uiManager.FadeOut();
        SetState(State.Load);
    }

    public void ReStartGame()
    {
        _uiManager.fadeEndEvent += _sceneContoller.LoadInGameScene;
        _uiManager.FadeOut();
        SetState(State.Main);
    }

    private Action action;

    public void ReSpawnPlayer(Action UISwitch)
    {
        action = UISwitch;
        _uiManager.FadeOut();
        _uiManager.fadeEndEvent += HandleFadeEnd;
        _uiManager.fadeEndEvent += action;
    }

    private void HandleFadeEnd()
    {
        _uiManager.fadeEndEvent -= HandleFadeEnd;
        _uiManager.fadeEndEvent -= action;

        action = null;

        ReSpawn?.Invoke();

        _uiManager.FadeIn();
    }

    public void ReturnTitle()
    {
        isPause = false;
        Time.timeScale = 1;
        _uiManager.fadeEndEvent += _sceneContoller.LoadTitleScene;
        _uiManager.FadeOut();
        SetState(State.Title);
    }

    public void StageGenerateCompleted()
    {
        _sceneContoller.LoadInGameScene();
        SetState(State.Main);
    }

    //------------------シーン読み込みごとの初期化、開放------------------//
    private async void GameSetup(Scene scene, LoadSceneMode mode)
    {
        if (GetGameMode() == GameMode.Release)
        {
            switch (currentState)
            {
                case State.Title:
                    _stageManager.ResetStageData();
                    //ReturnTitleでfadeEndEventに登録したのを解除
                    _uiManager.fadeEndEvent -= _sceneContoller.LoadTitleScene;
                    _uiManager.FadeIn();
                    break;
                case State.Load:
                    //StartGameでfadeEndEventに登録したのを解除
                    _uiManager.fadeEndEvent -= _sceneContoller.LoadLoadingScene;
                    break;
                case State.Main:
                    //ReStartGameでfadeEndEventに登録したのを解除
                    _uiManager.fadeEndEvent -= _sceneContoller.LoadInGameScene;
                    _uiManager.FadeIn();
                    break;
            }
        }
    }

    private async void GameRefresh(Scene scene)
    {
        // if (GetGameMode() == GameMode.Debug) return;

        // switch (currentState)
        // {
        //     case State.Title:
        //         _stageManager.ResetStageData();
        //         break;
        //     case State.Load:
        //         break;
        //     case State.Main:
        //         break;
        // }
    }


}