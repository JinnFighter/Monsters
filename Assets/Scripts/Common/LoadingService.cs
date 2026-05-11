using UnityEngine;
using UnityEngine.SceneManagement;
using SceneManager = UnityEngine.SceneManagement.SceneManager;

namespace Common
{
    public class LoadingService : MonoBehaviour
    {
        private readonly string _loadingSceneName = "Loading";
        private string _currentSceneName;

        public async void LoadScene(string sceneName)
        {
            await SceneManager.LoadSceneAsync(_loadingSceneName, LoadSceneMode.Additive);
            if (!string.IsNullOrEmpty(_currentSceneName))
            {
                await SceneManager.UnloadSceneAsync(_currentSceneName);
                _currentSceneName = "";
            }
            await SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
            _currentSceneName = sceneName;
            await SceneManager.UnloadSceneAsync(_loadingSceneName);
        }
    }
}