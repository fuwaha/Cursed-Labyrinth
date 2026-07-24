using UnityEngine;
using UnityEngine.UI;
using System;

namespace _8likeGame.Scripts.Managers
{
    public class UIManager : MonoBehaviour
    {
        [SerializeField] private Animator fadeAnimator;
        [SerializeField] private Image fadeImage;
        public event Action fadeEndEvent;
        public void ClearFadeEndEvent() => fadeEndEvent = null;
        public event Action UpdateScrollSensitivity;

        // マウス感度保存用の変数や関数
        private float XScrollSensitivity = 1f;
        private float YScrollSensitivity = 1f;

        public Vector2 GetScrollSensitivity() =>
               new Vector2(XScrollSensitivity, YScrollSensitivity);

        public void SetScrollSensitivity(Vector2 scrollSensitivity)
        {
            XScrollSensitivity = scrollSensitivity.x;
            YScrollSensitivity = scrollSensitivity.y;
            UpdateScrollSensitivity?.Invoke();
        }

        void Awake()
        {
            fadeImage.gameObject.SetActive(true);
        }

        //UIをトリガーとすることが多いため、ボタン関係などで使用
        public void FadeOut()
        {
            fadeAnimator.SetTrigger("FadeOut");
        }
        //シーンの始まりで使うことが多いため、GameManagerで使用
        public void FadeIn()
        {
            fadeAnimator.SetTrigger("FadeIn");
        }

        public void OnFadeOutComplete()
        {
            fadeEndEvent?.Invoke();
        }
    }
}
