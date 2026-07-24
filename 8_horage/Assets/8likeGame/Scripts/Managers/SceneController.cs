using UnityEngine;
using UnityEngine.SceneManagement;

namespace _8likeGame.Scripts.Managers
{
    public class SceneController : MonoBehaviour
    {
        private bool isSceneLoading = false;
        public bool GetisSceneLoading() => isSceneLoading;
        void OnEnable()
        {
            SceneManager.sceneLoaded +=
            (Scene scene, LoadSceneMode mode) => isSceneLoading = false;
        }

        public void LoadLoadingScene()
        {
            if (isSceneLoading) return;
            SceneManager.LoadScene("Loading");
            isSceneLoading = true;
        }

        public void LoadInGameScene()
        {
            if (isSceneLoading) return;
            SceneManager.LoadScene("InGame");
            isSceneLoading = true;
        }

        public void LoadTitleScene()
        {
            if (isSceneLoading) return;
            SceneManager.LoadScene("Title");
            isSceneLoading = true;
        }
    }
}
