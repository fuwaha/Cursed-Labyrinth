using System;
using System.Threading.Tasks;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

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
    }
    void OnDisable()
    {
        GameManager.Instance.OnPausing -= OnPausing;
        GameManager.Instance.ExitPause -= ExitPause;
        GameManager.Instance.GameOver -= GameOverUIActive;
        GameManager.Instance.GameClear -= GameClearUIActive;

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

        volumeSlider.value = GameManager.Instance._audioManager.GetVolume();
        BGMAudioSource.volume = GameManager.Instance._audioManager.GetVolume();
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

        GameManager.Instance.ReturnTitle();
        isPressing = true;
    }

    //ポーズ解除ボタン
    public void OnReturnGameButtonClicked() =>
        GameManager.Instance.switchPausingFromUI();

    //最初からボタン
    public void OnReStartGameClicked()
    {
        if (isPressing) return;

        GameManager.Instance.StartGame();
        isPressing = true;
    }

        //復活ボタン
    public void OnReSpawnPlayerClicked()
    {
        if (isPressing) return;

        Action action = () =>
        {
            GameOverImage.gameObject.SetActive(false);
            isPressing = false;
        };

        GameManager.Instance.ReSpawnPlayer(action);
        isPressing = true;
    }

    //設定ボタン
    public void OnSettingsButtonClicked()
    {
        SettingsImage.gameObject.SetActive(true);
        PauseImage.gameObject.SetActive(false);
    }

    //戻るボタン
    public void OnBackButtonClicked()
    {
        SettingsImage.gameObject.SetActive(false);
        PauseImage.gameObject.SetActive(true);
        SSUpdate();
    }
}
