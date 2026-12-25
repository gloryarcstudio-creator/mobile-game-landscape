// Step U866: the game tries itself out in the real Unity. A Linux build started as «TerraMir -rehearse FOLDER» (the workflow «Проверка игры», unity/tools/rehearsal) goes through the steps of
// Runtime/RehearsalPanel, takes pictures into the folder, says what went wrong and in which step, how long the start and a frame took, and leaves with the number of mistakes. A phone never does any of it.
#if !TERRAMIR_STAND
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace TerraMir
{
    public sealed class Rehearsal : MonoBehaviour
    {
        static string folder; string step = "start"; int bad, shots; readonly Dictionary<string, int> said = new Dictionary<string, int>(); float began;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Begin()
        {
            if (Application.platform != RuntimePlatform.LinuxPlayer && Application.platform != RuntimePlatform.LinuxEditor) return; var a = Environment.GetCommandLineArgs(); int k = Array.IndexOf(a, "-rehearse"); if (k < 0 || k + 1 >= a.Length) return;
            folder = a[k + 1]; Directory.CreateDirectory(folder); var go = new GameObject("Rehearsal"); DontDestroyOnLoad(go); go.AddComponent<Rehearsal>();
        }

        void Awake() { began = Time.realtimeSinceStartup; Application.logMessageReceived += Hear; Application.runInBackground = true; Time.captureDeltaTime = .1f; }

        void Hear(string text, string trace, LogType type)
        {
            if (type == LogType.Log || type == LogType.Warning) return; string first = text.Split('\n')[0]; said.TryGetValue(first, out int n); said[first] = n + 1; bad++;
            if (n == 0) Say("MISTAKE in " + step + ": " + type + " " + first + "\n" + trace);
        }
        static void Say(string s) { Console.WriteLine("rehearsal: " + s); }

        IEnumerator Start()
        {
            EarthTool tool = null; for (int k = 0; k < 600 && tool == null; k++) { yield return null; tool = FindFirstObjectByType<EarthTool>(); }
            if (tool == null) { Say("MISTAKE: the game has not started"); Application.Quit(1); yield break; }
            Say("started after " + (Time.realtimeSinceStartup - began).ToString("0.0") + " s; " + SystemInfo.graphicsDeviceName + ", " + SystemInfo.graphicsDeviceType + ", " + Screen.width + "×" + Screen.height + ", " + QualitySettings.names[QualitySettings.GetQualityLevel()] + ", saves in " + Application.persistentDataPath);
            var cam = Camera.main; int steps = 0; var watch = new System.Diagnostics.Stopwatch(); var all = tool.Rehearsal().GetEnumerator();
            while (true)
            {
                EarthTool.Trial t; try { if (!all.MoveNext()) break; t = all.Current; step = t.Name; steps++; t.Do(); } catch (Exception e) { Hear(e.GetType().Name + ": " + e.Message, e.StackTrace, LogType.Exception); continue; }
                cam.enabled = !t.Blind; watch.Restart(); for (int k = 0; k < t.Frames; k++) yield return null; watch.Stop(); cam.enabled = true;
                if (t.Blind) Say(t.Name + ": " + t.Frames + " frames without a picture, " + (watch.Elapsed.TotalMilliseconds / t.Frames).ToString("0.0") + " ms each");
                if (!t.Shot) continue; yield return new WaitForEndOfFrame(); var shot = ScreenCapture.CaptureScreenshotAsTexture(); File.WriteAllBytes(Path.Combine(folder, (shots++).ToString("00") + "-" + t.Name + ".jpg"), shot.EncodeToJPG(82)); Destroy(shot);
            }
            foreach (var kv in said.OrderByDescending(q => q.Value)) Say("said " + kv.Value + " times: " + kv.Key);
            Say(steps + " steps, " + shots + " pictures, " + (Time.realtimeSinceStartup - began).ToString("0") + " s, mistakes: " + bad); step = "the end"; Application.Quit(bad > 0 ? 1 : 0);
        }
    }
}
#endif
