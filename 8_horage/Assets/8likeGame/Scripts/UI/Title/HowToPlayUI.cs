using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using _8likeGame.Scripts.Managers;

public class HowToPlayUI : MonoBehaviour
{
    private int pageNum;
    private SetSelectObject setSelectObject;
    [SerializeField] private List<Button> BackButtons;

    void Awake()
    {
        setSelectObject = GetComponent<SetSelectObject>();
        setSelectObject.SetFirstSelectedButton(BackButtons[0].gameObject);
    }

    void OnEnable()
    {
        AllImageUnActive();
        pageNum = 1;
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
        if (pageNum >= transform.childCount - 1)
            return;

        GameManager.Instance._audioManager.SEPlay(AudioManager.SE.Button);

        transform.GetChild(pageNum).gameObject.SetActive(false);
        pageNum++;
        pageNum = Mathf.Clamp(pageNum, 0, transform.childCount - 1);
        transform.GetChild(pageNum).gameObject.SetActive(true);
        setSelectObject.SetFirstSelectedButton(BackButtons[pageNum - 1].gameObject);
    }

    // ひとつ前のページに戻る
    public void BackPage()
    {
        if (pageNum <= 0)
            return;

        GameManager.Instance._audioManager.SEPlay(AudioManager.SE.Button);

        transform.GetChild(pageNum).gameObject.SetActive(false);
        pageNum--;
        pageNum = Mathf.Clamp(pageNum, 0, transform.childCount - 1);
        transform.GetChild(pageNum).gameObject.SetActive(true);
        setSelectObject.SetFirstSelectedButton(BackButtons[pageNum].gameObject);
    }
}
