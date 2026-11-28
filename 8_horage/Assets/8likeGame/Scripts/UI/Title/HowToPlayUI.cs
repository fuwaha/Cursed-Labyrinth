using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using _8likeGame.Scripts.Managers;

namespace _8likeGame.Scripts.UI
{
    public class HowToPlayUI : MonoBehaviour
    {
        private int _pageNum;
        private SetSelectObject _setSelectObject;
        [SerializeField] private List<Button> _backButtons;

        void Awake()
        {
            _setSelectObject = GetComponent<SetSelectObject>();
            _setSelectObject.SetFirstSelectedButton(_backButtons[0].gameObject);
        }

        void OnEnable()
        {
            AllImageUnActive();
            _pageNum = 1;
        }

        private void AllImageUnActive()
        {
            for (int i = 1; i < transform.childCount; i++)
            {
                //HowToPlayUIの子オブジェクトのうち、FirstPageImageだけは最初からアクティブにしておくため
                if (i == 1)
                {
                    transform.GetChild(i).gameObject.SetActive(true);
                    continue;
                }

                transform.GetChild(i).gameObject.SetActive(false);
            }
        }

        //ページを進ませる
        public void NextPage()
        {
            if (_pageNum >= transform.childCount - 1)
                return;

            GameManager.Instance.AudioManager.SEPlay(AudioManager.SE.Button);

            transform.GetChild(_pageNum).gameObject.SetActive(false);
            _pageNum++;
            _pageNum = Mathf.Clamp(_pageNum, 0, transform.childCount - 1);
            transform.GetChild(_pageNum).gameObject.SetActive(true);
            _setSelectObject.SetFirstSelectedButton(_backButtons[_pageNum - 1].gameObject);
        }

        // ひとつ前のページに戻る
        public void BackPage()
        {
            if (_pageNum <= 0)
                return;

            GameManager.Instance.AudioManager.SEPlay(AudioManager.SE.Button);

            transform.GetChild(_pageNum).gameObject.SetActive(false);
            _pageNum--;
            _pageNum = Mathf.Clamp(_pageNum, 0, transform.childCount - 1);
            transform.GetChild(_pageNum).gameObject.SetActive(true);
            _setSelectObject.SetFirstSelectedButton(_backButtons[_pageNum].gameObject);
        }
    }
}
