// Android build for GitHub Actions (game-ci/unity-builder calls TerraMir.Setup.CiBuild.Android).
// It prepares the project like the first open in Unity Hub, then builds a 64-bit APK
// to the path the builder passes in -customBuildPath. When the workflow has put the studio's
// signing key into Signing/ (from the ANDROID_* secrets), the APK is signed with it, so each
// new APK installs over the last one; otherwise Unity signs it with a debug key.
using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace TerraMir.Setup
{
    public static class CiBuild
    {
        const string AppId = "com.gloryarcstudio.terramir";

        public static void Android()
        {
            TerraMirSetup.Prepare();

            var android = NamedBuildTarget.Android;
            PlayerSettings.SetApplicationIdentifier(android, AppId);
            PlayerSettings.SetScriptingBackend(android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            EditorUserBuildSettings.buildAppBundle = false;

            var version = Arg("-buildVersion");
            if (!string.IsNullOrEmpty(version) && version != "none") PlayerSettings.bundleVersion = version;
            if (int.TryParse(Arg("-androidVersionCode"), out var code) && code > 0) PlayerSettings.Android.bundleVersionCode = code;

            Sign();

            Build(BuildTarget.Android, BuildTargetGroup.Android, "Builds/Android/TerraMir.apk");
        }

        // Step U866: the same game for Linux, on which the workflow «Проверка игры» opens it (Runtime/Rehearsal): with IL2CPP and as much taken out as for the phone, so that what fails there fails here too.
        public static void Linux()
        {
            TerraMirSetup.Prepare();
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone, ScriptingImplementation.IL2CPP);
            PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.Standalone, PlayerSettings.GetManagedStrippingLevel(NamedBuildTarget.Android));
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed; PlayerSettings.defaultScreenWidth = 1280; PlayerSettings.defaultScreenHeight = 576; PlayerSettings.runInBackground = true;
            Build(BuildTarget.StandaloneLinux64, BuildTargetGroup.Standalone, "Builds/Linux/TerraMir");
        }

        static void Build(BuildTarget target, BuildTargetGroup group, string usual)
        {
            var path = Arg("-customBuildPath");
            if (string.IsNullOrEmpty(path)) path = usual;

            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { TerraMirSetup.ScenePath },
                locationPathName = path,
                target = target,
                targetGroup = group,
                options = BuildOptions.None,
            });

            var summary = report.summary;
            Application.SetStackTraceLogType(LogType.Log, StackTraceLogType.None);
            // Lines starting with ::error:: become annotations on the GitHub check, which can be read without the full log.
            foreach (var step in report.steps)
                foreach (var m in step.messages)
                    if (m.type == LogType.Error || m.type == LogType.Exception)
                        Debug.Log("::error title=Unity build::" + OneLine(m.content));
            Debug.Log($"TerraMir build: {summary.result}, {summary.totalErrors} errors, {summary.totalSize / 1048576f:0.0} MB, {summary.totalTime.TotalMinutes:0.0} min -> {path}");
            if (summary.result != BuildResult.Succeeded)
            {
                Debug.Log($"::error title=Unity build::Build {summary.result} with {summary.totalErrors} errors");
                EditorApplication.Exit(1);
            }
        }

        // Signing/keystore, storepass, alias, keypass: written by the workflow just before the build and removed after it.
        static void Sign()
        {
            var dir = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Signing"));
            string Read(string f) { var p = Path.Combine(dir, f); return File.Exists(p) ? File.ReadAllText(p) : null; }
            var ks = Path.Combine(dir, "keystore");
            string storePass = Read("storepass"), alias = Read("alias"), keyPass = Read("keypass");
            bool own = File.Exists(ks) && new FileInfo(ks).Length > 0 && !string.IsNullOrEmpty(storePass) && !string.IsNullOrEmpty(alias) && !string.IsNullOrEmpty(keyPass);
            PlayerSettings.Android.useCustomKeystore = own;
            if (own)
            {
                PlayerSettings.Android.keystoreName = ks;
                PlayerSettings.Android.keystorePass = storePass;
                PlayerSettings.Android.keyaliasName = alias;
                PlayerSettings.Android.keyaliasPass = keyPass;
            }
            Debug.Log("TerraMir signing: " + (own ? "studio key" : "debug key"));
        }

        static string Arg(string name)
        {
            var args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
                if (args[i] == name) return args[i + 1];
            return null;
        }

        static string OneLine(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            s = s.Replace("\r", " ").Replace("\n", " | ");
            return s.Length > 600 ? s.Substring(0, 600) + "…" : s;
        }
    }
}
