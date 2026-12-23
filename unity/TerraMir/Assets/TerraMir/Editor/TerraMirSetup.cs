// Prepares the project the first time it is opened, so nothing has to be set up by hand:
// an empty main scene (the game builds itself in code, see Bootstrap.cs) added to the build list,
// linear colour space, landscape screen orientation and the GPU instancing shader variants kept in builds.
// Menu: TerraMir > Подготовить проект runs it again.
// In batch mode (GitHub builds) it does not run by itself; CiBuild calls Prepare().
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir.Setup
{
    [InitializeOnLoad]
    static class TerraMirSetup
    {
        const string SceneDir = "Assets/TerraMir/Scenes";
        const string ResDir = "Assets/TerraMir/Resources/TerraMir", ShaderDir = ResDir + "/Shaders", InstDir = ResDir + "/Instancing";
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
            if (!PlayerSettings.gcIncremental) PlayerSettings.gcIncremental = true;   // memory is tidied up a little every frame, not all at once (step U698)
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            if (PlayerSettings.productName == "TerraMir" || string.IsNullOrEmpty(PlayerSettings.productName)) PlayerSettings.productName = "Терра Мир";
            KeepInstancing();
            Brand.Apply();
            if (verbose) Debug.Log("TerraMir: проект подготовлен. Нажмите Play, чтобы запустить игру.");
        }

        // Graphics.DrawMeshInstanced draws only with the shader's instancing variants, and a build keeps them ("Strip Unused",
        // Unity's default) only for shaders that some material asset in the build has GPU instancing on. The game makes all
        // its materials in code, so a phone build had none of these variants: the trees, residents, animals and everything
        // else drawn instanced did not show (APK 305, step U442), while the editor showed them. So: keep all instancing
        // variants (Graphics settings, Instancing Variants: Keep All), and give each of the game's shaders an instanced
        // material in Resources/TerraMir/Instancing besides, which keeps them under Strip Unused too. The linear fog that
        // Bootstrap turns on in code is kept the same way (Fog Modes: Custom, Linear): the empty main scene has no fog.
        static void KeepInstancing()
        {
            var gs = new SerializedObject(GraphicsSettings.GetGraphicsSettings());
            string said = Keep(gs, "m_InstancingStripping", 2) + ", " + Keep(gs, "m_FogStripping", 1) + ", " + Keep(gs, "m_FogKeepLinear", 1)
                         + ", " + Keep(gs, "m_FogKeepExp", 0) + ", " + Keep(gs, "m_FogKeepExp2", 0);
            if (gs.ApplyModifiedPropertiesWithoutUndo()) AssetDatabase.SaveAssets();
            if (!AssetDatabase.IsValidFolder(InstDir)) AssetDatabase.CreateFolder(ResDir, "Instancing");
            int made = 0, n = 0;
            foreach (var guid in AssetDatabase.FindAssets("t:Shader", new[] { ShaderDir }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var shader = AssetDatabase.LoadAssetAtPath<Shader>(path);
                if (shader == null) continue;
                n++;
                var matPath = InstDir + "/" + Path.GetFileNameWithoutExtension(path) + ".mat";
                var m = AssetDatabase.LoadAssetAtPath<Material>(matPath);
                if (m == null) { AssetDatabase.CreateAsset(new Material(shader) { enableInstancing = true }, matPath); made++; }
                else if (m.shader != shader || !m.enableInstancing) { m.shader = shader; m.enableInstancing = true; EditorUtility.SetDirty(m); made++; }
            }
            if (made > 0) AssetDatabase.SaveAssets();
            Debug.Log("TerraMir variants: " + said + "; " + n + " shaders, " + made + " instanced materials made");
        }

        // sets one Graphics settings value (an int, or a bool as 0/1) and says what it is now
        static string Keep(SerializedObject so, string name, int v)
        {
            var p = so.FindProperty(name);
            if (p == null) return name + " not found";
            if (p.propertyType == SerializedPropertyType.Boolean) p.boolValue = v != 0;
            else p.intValue = v;
            return name + " = " + v;
        }
    }
}
