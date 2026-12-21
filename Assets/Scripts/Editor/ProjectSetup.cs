using UnityEditor;
using UnityEditor.SceneManagement;

namespace Tofools.EditorTools
{
    /// <summary>On first open, creates Assets/Scenes/Main.unity and adds it to Build Settings.</summary>
    [InitializeOnLoad]
    public static class ProjectSetup
    {
        static ProjectSetup() { EditorApplication.delayCall += Setup; }

        [MenuItem("Tofools/Create Main Scene")]
        static void Setup()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (EditorBuildSettings.scenes.Length > 0) return;
            if (!AssetDatabase.IsValidFolder("Assets/Scenes")) AssetDatabase.CreateFolder("Assets", "Scenes");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            EditorSceneManager.SaveScene(scene, "Assets/Scenes/Main.unity");
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene("Assets/Scenes/Main.unity", true) };
            AssetDatabase.SaveAssets();
        }
    }
}
