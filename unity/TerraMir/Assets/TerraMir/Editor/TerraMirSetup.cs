// Prepares the project the first time it is opened, so nothing has to be set up by hand:
// an empty main scene (the game builds itself in code, see Bootstrap.cs) added to the build list,
// linear colour space and landscape screen orientation. Menu: TerraMir > Подготовить проект runs it again.
// In batch mode (GitHub builds) it does not run by itself; CiBuild calls Prepare().
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace TerraMir.Setup
{
    [InitializeOnLoad]
    static class TerraMirSetup
    {
        const string SceneDir = "Assets/TerraMir/Scenes";
        internal const string ScenePath = SceneDir + "/Main.unity";

        static TerraMirSetup()
        {
            if (Application.isBatchMode) return;
            if (SessionState.GetBool("TerraMirSetupChecked", false)) return;
            SessionState.SetBool("TerraMirSetupChecked", true);
            EditorApplication.delayCall += () => Run(false);
        }

        [MenuItem("TerraMir/Подготовить проект")]
        static void RunFromMenu() => Run(true);

        internal static void Prepare() => Run(false);

        static void Run(bool verbose)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (!File.Exists(ScenePath))
            {
                Directory.CreateDirectory(SceneDir);
                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                EditorSceneManager.SaveScene(scene, ScenePath);
                AssetDatabase.Refresh();
            }
            var list = EditorBuildSettings.scenes;
            if (list.Length == 0 || list[0].path != ScenePath)
                EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            var active = EditorSceneManager.GetActiveScene();
            if (active.path != ScenePath && string.IsNullOrEmpty(active.path) && !active.isDirty)
                EditorSceneManager.OpenScene(ScenePath);

            if (PlayerSettings.colorSpace != ColorSpace.Linear) PlayerSettings.colorSpace = ColorSpace.Linear;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            if (PlayerSettings.productName == "TerraMir" || string.IsNullOrEmpty(PlayerSettings.productName)) PlayerSettings.productName = "Терра Мир";
            if (verbose) Debug.Log("TerraMir: проект подготовлен. Нажмите Play, чтобы запустить игру.");
        }
    }
}
