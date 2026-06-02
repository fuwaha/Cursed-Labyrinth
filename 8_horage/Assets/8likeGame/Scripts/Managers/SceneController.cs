using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    private bool isSceneLoading = false;
    public bool GetisSceneLoading() => isSceneLoading;
    void OnEnable()
    {
        SceneManager.sceneLoaded +=
        (Scene scene, LoadSceneMode mode) => isSceneLoading = false;
    }

    public async void LoadLoadingScene()
    {
        if (isSceneLoading) return;
        SceneManager.LoadScene("Loading");
        isSceneLoading = true;
    }

    public async void LoadInGameScene()
    {
        if (isSceneLoading) return;
        SceneManager.LoadScene("InGame");
        isSceneLoading = true;
    }

    public async void LoadTitleScene()
    {
        if (isSceneLoading) return;
        SceneManager.LoadScene("Title");
        isSceneLoading = true;
    }
}
