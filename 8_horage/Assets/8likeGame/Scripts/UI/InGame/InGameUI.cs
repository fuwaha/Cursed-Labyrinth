using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Cysharp.Threading.Tasks;
using _8likeGame.Scripts.Entity;
using _8likeGame.Scripts.Managers;

namespace _8likeGame.Scripts.UI
{
    public class InGameUI : MonoBehaviour
    {
        [SerializeField] private Image _backGroundImage;
        [SerializeField] private Image _pauseImage;
        [SerializeField] private Image _settingsImage;
        [SerializeField] private Image _gameOverImage;
        [SerializeField] private Image _gameClearImage;
        [SerializeField] private Slider _volumeSlider;
        [SerializeField] private Slider _xssSlider;//ScrollSensitivityの略
        [SerializeField] private Slider _yssSlider;
        [SerializeField] private AudioSource _bgmAudioSource;
        [SerializeField] private TextMeshProUGUI _bgmText;
        [SerializeField] private TextMeshProUGUI _xssSliderText;
        [SerializeField] private TextMeshProUGUI _yssSliderText;

        private bool _isPressing;

        void OnEnable()
        {
            GameManager.Instance.OnPausing += OnPausing;
            GameManager.Instance.OnExitPause += ExitPause;
            GameManager.Instance.OnGameOver += GameOverUIActive;
            GameManager.Instance.OnGameClear += GameClearUIActive;

            PlayerDetector.OnPlayerInSight += DetectedBGMPlay;
            PlayerDetector.OnPlayerOutOfSight += UnitaskBGMStop;
        }
        void OnDisable()
        {
            GameManager.Instance.OnPausing -= OnPausing;
            GameManager.Instance.OnExitPause -= ExitPause;
            GameManager.Instance.OnGameOver -= GameOverUIActive;
            GameManager.Instance.OnGameClear -= GameClearUIActive;

            PlayerDetector.OnPlayerInSight -= DetectedBGMPlay;
            PlayerDetector.OnPlayerOutOfSight -= UnitaskBGMStop;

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

            _isPressing = false;

            _volumeSlider.value = GameManager.Instance.AudioManager.Volume;
            _bgmAudioSource.volume = GameManager.Instance.AudioManager.Volume;
            _xssSlider.value = GameManager.Instance.UIManager.GetScrollSensitivity().x;
            _yssSlider.value = GameManager.Instance.UIManager.GetScrollSensitivity().y;

            TextUpdate(_volumeSlider.value);//引数は適当にいれてるだけ、意味ない

            _volumeSlider.onValueChanged.AddListener(TextUpdate);
            _xssSlider.onValueChanged.AddListener(TextUpdate);
            _yssSlider.onValueChanged.AddListener(TextUpdate);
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
            if (!_bgmAudioSource.isPlaying)
                _bgmAudioSource.Play();
        }

        private async void UnitaskBGMStop()
        {
            float startVolume = _bgmAudioSource.volume;
            float timer = 0f;
            float duration = 4f;

            while (timer < duration)
            {
                timer += Time.deltaTime;

                _bgmAudioSource.volume =
                    Mathf.Lerp(startVolume, 0f, timer / duration);

                await UniTask.Yield();
            }

            _bgmAudioSource.Stop();
            _bgmAudioSource.volume = startVolume;
        }

        //設定画面関連の関数
        private void TextUpdate(float value)
        {
            _bgmText.text = _volumeSlider.value.ToString("F1");
            _xssSliderText.text = _xssSlider.value.ToString("F1");
            _yssSliderText.text = _yssSlider.value.ToString("F1");
        }

        private void SSUpdate() =>
            GameManager.Instance.UIManager.
            SetScrollSensitivity(new Vector2(_xssSlider.value, _yssSlider.value));

        //ポーズイベントで実行
        private void OnPausing()
        {
            _backGroundImage.gameObject.SetActive(true);
            _pauseImage.gameObject.SetActive(true);
        }

        private void ExitPause()
        {
            _backGroundImage.gameObject.SetActive(false);
            _pauseImage.gameObject.SetActive(false);
            _settingsImage.gameObject.SetActive(false);
        }

        //  GameOver、GameClearイベントで実行
        private void GameOverUIActive() =>
        _gameOverImage.gameObject.SetActive(true);

        private void GameClearUIActive() =>
        _gameClearImage.gameObject.SetActive(true);

        //タイトルへボタン
        public void OnReturnTitleButtonClicked()
        {
            if (_isPressing) return;

            GameManager.Instance.AudioManager.SEPlay(AudioManager.SE.ButtonLong);

            GameManager.Instance.ReturnTitle();
            _isPressing = true;
        }

        //ポーズ解除ボタン
        public void OnReturnGameButtonClicked()
        {
            GameManager.Instance.AudioManager.SEPlay(AudioManager.SE.Button);
            GameManager.Instance.SwitchPausingFromUI();
        }
        //最初からボタン
        public void OnReStartGameClicked()
        {
            if (_isPressing) return;
            GameManager.Instance.AudioManager.SEPlay(AudioManager.SE.ButtonLong);

            GameManager.Instance.StartGame();
            _isPressing = true;
        }

        //復活ボタン
        public void OnReSpawnPlayerClicked()
        {
            if (_isPressing) return;
            GameManager.Instance.AudioManager.SEPlay(AudioManager.SE.ButtonLong);

            Action action = () =>
            {
                _gameOverImage.gameObject.SetActive(false);
                _bgmAudioSource.Stop();
                _isPressing = false;
            };

            GameManager.Instance.UIManager.OnFadeEnd += action;

            GameManager.Instance.ReSpawnPlayer();
            _isPressing = true;
        }

        //設定ボタン
        public void OnSettingsButtonClicked()
        {
            GameManager.Instance.AudioManager.SEPlay(AudioManager.SE.Button);
            _settingsImage.gameObject.SetActive(true);
            _pauseImage.gameObject.SetActive(false);
        }

        //戻るボタン
        public void OnBackButtonClicked()
        {
            GameManager.Instance.AudioManager.SEPlay(AudioManager.SE.Button);
            _settingsImage.gameObject.SetActive(false);
            _pauseImage.gameObject.SetActive(true);
            SSUpdate();
        }
    }
}
