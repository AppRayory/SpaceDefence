using UnityEditor;
using UnityEditor.SceneManagement;

namespace SpaceDefence.Editor
{
    [InitializeOnLoad]
    public static class PlayFromBootstrap
    {
        private const string BootstrapScenePath = "Assets/Scenes/BootstrapScene.unity";

        static PlayFromBootstrap()
        {
            EditorApplication.delayCall += Apply;
        }

        private static void Apply()
        {
            EditorSceneManager.playModeStartScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(BootstrapScenePath);
        }
    }
}
