using UnityEngine;
using UnityEngine.SceneManagement;

namespace SpaceDefence.Scenes
{
    public sealed class SceneLoadingService : ISceneLoadingService
    {
        public bool IsLoading { get; private set; }

        public void LoadScene(ScenesTypes scene)
        {
            if (IsLoading)
            {
                Debug.LogError($"SceneLoadingService: cannot load {scene}, another scene is still loading.");
                return;
            }

            IsLoading = true;
            SceneManager.LoadSceneAsync(scene.ToString(), LoadSceneMode.Single).completed += _ => IsLoading = false;
        }
    }
}
