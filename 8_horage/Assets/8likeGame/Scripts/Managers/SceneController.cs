using UnityEngine;
using UnityEngine.SceneManagement;

namespace _8likeGame.Scripts.Managers
{
    public class SceneController : MonoBehaviour
    {
        private bool _isSceneLoading = false;
        public bool GetIsSceneLoading() => _isSceneLoading;
        void OnEnable()
        {
            SceneManager.sceneLoaded +=
            (Scene scene, LoadSceneMode mode) => _isSceneLoading = false;
        }

        public void LoadLoadingScene()
        {
            if (_isSceneLoading) return;
            SceneManager.LoadScene("Loading");
            _isSceneLoading = true;
        }

        public void LoadInGameScene()
        {
            if (_isSceneLoading) return;
            SceneManager.LoadScene("InGame");
            _isSceneLoading = true;
        }

        public void LoadTitleScene()
        {
            if (_isSceneLoading) return;
            SceneManager.LoadScene("Title");
            _isSceneLoading = true;
        }
    }
}
