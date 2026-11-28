using UnityEngine;
using UnityEngine.UI;
using System;

namespace _8likeGame.Scripts.Managers
{
    public class UIManager : MonoBehaviour
    {
        [SerializeField] private Animator _fadeAnimator;
        [SerializeField] private Image _fadeImage;
        public event Action OnFadeEnd;
        public void ClearFadeEndEvent() => OnFadeEnd = null;
        public event Action OnUpdateScrollSensitivity;

        // マウス感度保存用の変数や関数
        private float _xScrollSensitivity = 1f;
        private float _yScrollSensitivity = 1f;

        public Vector2 GetScrollSensitivity() =>
               new Vector2(_xScrollSensitivity, _yScrollSensitivity);

        public void SetScrollSensitivity(Vector2 scrollSensitivity)
        {
            _xScrollSensitivity = scrollSensitivity.x;
            _yScrollSensitivity = scrollSensitivity.y;
            OnUpdateScrollSensitivity?.Invoke();
        }

        void Awake()
        {
            _fadeImage.gameObject.SetActive(true);
        }

        //UIをトリガーとすることが多いため、ボタン関係などで使用
        public void FadeOut()
        {
            _fadeAnimator.SetTrigger("FadeOut");
        }
        //シーンの始まりで使うことが多いため、GameManagerで使用
        public void FadeIn()
        {
            _fadeAnimator.SetTrigger("FadeIn");
        }

        public void OnFadeOutComplete()
        {
            OnFadeEnd?.Invoke();
        }
    }
}
