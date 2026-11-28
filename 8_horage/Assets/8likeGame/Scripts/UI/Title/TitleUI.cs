using TMPro;
using UnityEngine;
using UnityEngine.UI;
using _8likeGame.Scripts.Managers;

namespace _8likeGame.Scripts.UI
{
    public class TitleUI : MonoBehaviour
    {
        [SerializeField] private Image _startImage;
        [SerializeField] private Image _settingsImage;
        [SerializeField] private Image _howToPlayImage;
        [SerializeField] private Image _controlInfoImage;
        [SerializeField] private Slider _volumeSlider;
        [SerializeField] private Slider _xssSlider;//ScrollSensitivityの略
        [SerializeField] private Slider _yssSlider;
        [SerializeField] private AudioSource _bgmAudioSource;
        [SerializeField] private TextMeshProUGUI _bgmText;
        [SerializeField] private TextMeshProUGUI _xsSliderText;
        [SerializeField] private TextMeshProUGUI _ysSliderText;

        void OnDisable()
        {
            GameManager.Instance.
            AudioManager.SetVolume(_volumeSlider.value);
            GameManager.Instance.UIManager.
            SetScrollSensitivity(new Vector2(_xssSlider.value, _yssSlider.value));

            _volumeSlider.onValueChanged.RemoveListener(TextUpdate);
            _xssSlider.onValueChanged.RemoveListener(TextUpdate);
            _yssSlider.onValueChanged.RemoveListener(TextUpdate);
        }

        void Start()
        {
            AllImageUnActive();
            _volumeSlider.value = GameManager.Instance.AudioManager.Volume;
            _bgmAudioSource.volume = GameManager.Instance.AudioManager.Volume;
            _xssSlider.value = GameManager.Instance.UIManager.GetScrollSensitivity().x;
            _yssSlider.value = GameManager.Instance.UIManager.GetScrollSensitivity().y;

            TextUpdate(_volumeSlider.value);//引数は適当にいれてるだけ、意味ない

            _volumeSlider.onValueChanged.AddListener(TextUpdate);
            _xssSlider.onValueChanged.AddListener(TextUpdate);
            _yssSlider.onValueChanged.AddListener(TextUpdate);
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

        private void TextUpdate(float value)
        {
            _bgmText.text = _volumeSlider.value.ToString("F1");
            _xsSliderText.text = _xssSlider.value.ToString("F1");
            _ysSliderText.text = _yssSlider.value.ToString("F1");
        }

        public void OnStartButtonClicked()
        {
            GameManager.Instance.AudioManager.SEPlay(AudioManager.SE.ButtonLong);
            GameManager.Instance.StartGame();
        }


        public void OnSettingsButtonClicked()
        {
            GameManager.Instance.AudioManager.SEPlay(AudioManager.SE.Button);
            _startImage.gameObject.SetActive(false);
            _settingsImage.gameObject.SetActive(true);
            _controlInfoImage.gameObject.SetActive(false);
        }

        public void OnHowToPlayButtonClicked()
        {
            GameManager.Instance.AudioManager.SEPlay(AudioManager.SE.Button);
            _startImage.gameObject.SetActive(false);
            _howToPlayImage.gameObject.SetActive(true);
        }

        public void OnControlInfoButtonClicked()
        {
            GameManager.Instance.AudioManager.SEPlay(AudioManager.SE.Button);
            _startImage.gameObject.SetActive(false);
            _settingsImage.gameObject.SetActive(false);
            _controlInfoImage.gameObject.SetActive(true);
        }

        public void OnBackButtonClicked()
        {
            GameManager.Instance.AudioManager.SEPlay(AudioManager.SE.Button);
            _startImage.gameObject.SetActive(true);
            _settingsImage.gameObject.SetActive(false);
            _controlInfoImage.gameObject.SetActive(false);
            _howToPlayImage.gameObject.SetActive(false);
        }
    }
}
