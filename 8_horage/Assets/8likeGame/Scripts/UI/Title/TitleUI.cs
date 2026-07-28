using TMPro;
using UnityEngine;
using UnityEngine.UI;
using _8likeGame.Scripts.Managers;

public class TitleUI : MonoBehaviour
{
    [SerializeField] private Image StartImage;
    [SerializeField] private Image SettingsImage;
    [SerializeField] private Image HowToPlayImage;
    [SerializeField] private Image ControlInfoImage;
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Slider XSSSlider;//ScrollSensitivityの略
    [SerializeField] private Slider YSSSlider;
    [SerializeField] private AudioSource BGMAudioSource;
    [SerializeField] private TextMeshProUGUI BGMText;
    [SerializeField] private TextMeshProUGUI XSSliderText;
    [SerializeField] private TextMeshProUGUI YSSliderText;

    void OnDisable()
    {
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
        volumeSlider.value = GameManager.Instance._audioManager.volume;
        BGMAudioSource.volume = GameManager.Instance._audioManager.volume;
        XSSSlider.value = GameManager.Instance._uiManager.GetScrollSensitivity().x;
        YSSSlider.value = GameManager.Instance._uiManager.GetScrollSensitivity().y;

        textUpdate(volumeSlider.value);//引数は適当にいれてるだけ、意味ない

        volumeSlider.onValueChanged.AddListener(textUpdate);
        XSSSlider.onValueChanged.AddListener(textUpdate);
        YSSSlider.onValueChanged.AddListener(textUpdate);
    }

    private void AllImageUnActive()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            //TitleUIの子オブジェクトのうち、StartImageだけは最初からアクティブにしておくため
            if (i == 0)
            {
                transform.GetChild(i).gameObject.SetActive(true);
                continue;
            }

            transform.GetChild(i).gameObject.SetActive(false);
        }
    }

    private void textUpdate(float value)
    {
        BGMText.text = volumeSlider.value.ToString("F1");
        XSSliderText.text = XSSSlider.value.ToString("F1");
        YSSliderText.text = YSSSlider.value.ToString("F1");
    }

    public void OnStartButtonClicked()
    {
        GameManager.Instance._audioManager.SEPlay(AudioManager.SE.ButtonLong);
        GameManager.Instance.StartGame();
    }
        

    public void OnSettingsButtonClicked()
    {
        GameManager.Instance._audioManager.SEPlay(AudioManager.SE.Button);
        StartImage.gameObject.SetActive(false);
        SettingsImage.gameObject.SetActive(true);
        ControlInfoImage.gameObject.SetActive(false);
    }

    public void OnHowToPlayButtonClicked()
    {
        GameManager.Instance._audioManager.SEPlay(AudioManager.SE.Button);
        StartImage.gameObject.SetActive(false);
        HowToPlayImage.gameObject.SetActive(true);
    }

    public void OnControlInfoButtonClicked()
    {
        GameManager.Instance._audioManager.SEPlay(AudioManager.SE.Button);
        StartImage.gameObject.SetActive(false);
        SettingsImage.gameObject.SetActive(false);
        ControlInfoImage.gameObject.SetActive(true);
    }

    public void OnBackButtonClicked()
    {
        GameManager.Instance._audioManager.SEPlay(AudioManager.SE.Button);
        StartImage.gameObject.SetActive(true);
        SettingsImage.gameObject.SetActive(false);
        ControlInfoImage.gameObject.SetActive(false);
        HowToPlayImage.gameObject.SetActive(false);
    }
}
