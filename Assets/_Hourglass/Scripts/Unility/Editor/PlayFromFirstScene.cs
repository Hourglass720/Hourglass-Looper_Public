#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;

namespace _Hourglass.Scripts.Unility.Editor
{
    [InitializeOnLoad]
    public static class PlayFromFirstScene
    {
        static PlayFromFirstScene()
        {
            if (EditorBuildSettings.scenes.Length > 0)
            {
                var firstScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(EditorBuildSettings.scenes[0].path);
                EditorSceneManager.playModeStartScene = firstScene;
            }
        }
    }
}
#endif
