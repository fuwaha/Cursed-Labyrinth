using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Cysharp.Threading.Tasks;
using _8likeGame.Scripts.Entity;
using _8likeGame.Scripts.Managers;

public class InGameUI : MonoBehaviour
{
    [SerializeField] private Image BackGroundImage;
    [SerializeField] private Image PauseImage;
    [SerializeField] private Image SettingsImage;
    [SerializeField] private Image GameOverImage;
    [SerializeField] private Image GameClearImage;
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Slider XSSSlider;//ScrollSensitivityの略
    [SerializeField] private Slider YSSSlider;
    [SerializeField] private AudioSource BGMAudioSource;
    [SerializeField] private TextMeshProUGUI BGMText;
    [SerializeField] private TextMeshProUGUI XSSSliderText;
    [SerializeField] private TextMeshProUGUI YSSSliderText;

    private bool isPressing;

    void OnEnable()
    {
        GameManager.Instance.OnPausing += OnPausing;
        GameManager.Instance.ExitPause += ExitPause;
        GameManager.Instance.GameOver += GameOverUIActive;
        GameManager.Instance.GameClear += GameClearUIActive;

        PlayerDetector.PlayerInSight += DetectedBGMPlay;
        PlayerDetector.PlayerOutOfSight += UnitaskBGMStop;
    }
    void OnDisable()
    {
        GameManager.Instance.OnPausing -= OnPausing;
        GameManager.Instance.ExitPause -= ExitPause;
        GameManager.Instance.GameOver -= GameOverUIActive;
        GameManager.Instance.GameClear -= GameClearUIActive;

        PlayerDetector.PlayerInSight -= DetectedBGMPlay;
        PlayerDetector.PlayerOutOfSight -= UnitaskBGMStop;

        GameManager.Instance.
        _audioManager.SetVolume(volumeSlider.value);
        GameManager.Instance._uiManager.
        SetScrollSensitivity(new Vector2(XSSSlider.value, YSSSlider.value));

        volumeSlider.onValueChanged.RemoveListener(textUpdate);
        XSSSlider.onValueChanged.RemoveListener(textUpdate);
        YSSSlider.onValueChanged.RemoveListener(textUpdate);
    }

    void Start()
    {
        AllImageUnActive();

        isPressing = false;

        volumeSlider.value = GameManager.Instance._audioManager.volume;
        BGMAudioSource.volume = GameManager.Instance._audioManager.volume;
        XSSSlider.value = GameManager.Instance._uiManager.GetScrollSensitivity().x;
        YSSSlider.value = GameManager.Instance._uiManager.GetScrollSensitivity().y;

        textUpdate(volumeSlider.value);//引数は適当にいれてるだけ、意味ない

        volumeSlider.onValueChanged.AddListener(textUpdate);
        XSSSlider.onValueChanged.AddListener(textUpdate);
        YSSSlider.onValueChanged.AddListener(textUpdate);
    }

    //すべてのイメージをfalseにする、startで実行してIngameUIの状態を初期化
    private void AllImageUnActive()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).gameObject.SetActive(false);
        }
    }

    private void DetectedBGMPlay()
    {
        if (!BGMAudioSource.isPlaying)
            BGMAudioSource.Play();
    }

    private async void UnitaskBGMStop()
    {
        float startVolume = BGMAudioSource.volume;
        float timer = 0f;
        float duration = 4f;

        while (timer < duration)
        {
            timer += Time.deltaTime;

            BGMAudioSource.volume =
                Mathf.Lerp(startVolume, 0f, timer / duration);

            await UniTask.Yield();
        }

        BGMAudioSource.Stop();
        BGMAudioSource.volume = startVolume;
    }

    //設定画面関連の関数
    private void textUpdate(float value)
    {
        BGMText.text = volumeSlider.value.ToString("F1");
        XSSSliderText.text = XSSSlider.value.ToString("F1");
        YSSSliderText.text = YSSSlider.value.ToString("F1");
    }

    private void SSUpdate() =>
        GameManager.Instance._uiManager.
        SetScrollSensitivity(new Vector2(XSSSlider.value, YSSSlider.value));
        
    //ポーズイベントで実行
    private void OnPausing()
    {
        BackGroundImage.gameObject.SetActive(true);
        PauseImage.gameObject.SetActive(true);
    }

    private void ExitPause()
    {
        BackGroundImage.gameObject.SetActive(false);
        PauseImage.gameObject.SetActive(false);
        SettingsImage.gameObject.SetActive(false);
    }
    
    //  GameOver、GameClearイベントで実行
    private void GameOverUIActive() =>
    GameOverImage.gameObject.SetActive(true);

    private void GameClearUIActive() =>
    GameClearImage.gameObject.SetActive(true);

    //タイトルへボタン
    public void OnReturnTitleButtonClicked()
    {
        if (isPressing) return;

        GameManager.Instance._audioManager.SEPlay(AudioManager.SE.ButtonLong);

        GameManager.Instance.ReturnTitle();
        isPressing = true;
    }

    //ポーズ解除ボタン
    public void OnReturnGameButtonClicked()
    {
        GameManager.Instance._audioManager.SEPlay(AudioManager.SE.Button);
        GameManager.Instance.switchPausingFromUI();
    }
    //最初からボタン
    public void OnReStartGameClicked()
    {
        if (isPressing) return;
        GameManager.Instance._audioManager.SEPlay(AudioManager.SE.ButtonLong);

        GameManager.Instance.StartGame();
        isPressing = true;
    }

    //復活ボタン
    public void OnReSpawnPlayerClicked()
    {
        if (isPressing) return;
        GameManager.Instance._audioManager.SEPlay(AudioManager.SE.ButtonLong);

        Action action = () =>
        {
            GameOverImage.gameObject.SetActive(false);
            BGMAudioSource.Stop();
            isPressing = false;
        };

        GameManager.Instance._uiManager.fadeEndEvent += action;

        GameManager.Instance.ReSpawnPlayer();
        isPressing = true;
    }

    //設定ボタン
    public void OnSettingsButtonClicked()
    {
        GameManager.Instance._audioManager.SEPlay(AudioManager.SE.Button);
        SettingsImage.gameObject.SetActive(true);
        PauseImage.gameObject.SetActive(false);
    }

    //戻るボタン
    public void OnBackButtonClicked()
    {
        GameManager.Instance._audioManager.SEPlay(AudioManager.SE.Button);
        SettingsImage.gameObject.SetActive(false);
        PauseImage.gameObject.SetActive(true);
        SSUpdate();
    }
}
