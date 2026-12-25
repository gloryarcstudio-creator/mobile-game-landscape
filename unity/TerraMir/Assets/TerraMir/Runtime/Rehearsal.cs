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

        // how much the process holds, and how much of it are the models (step U868)
        static void Memory(string when)
        {
            long chip = 0, more = 0, corners = 0; int n = 0; foreach (var m in Resources.FindObjectsOfTypeAll<Mesh>()) { long b = 0; for (int k = 0; k < m.vertexBufferCount; k++) b += (long)m.GetVertexBufferStride(k) * m.vertexCount; for (int k = 0; k < m.subMeshCount; k++) b += m.GetIndexCount(k) * (m.indexFormat == UnityEngine.Rendering.IndexFormat.UInt16 ? 2 : 4); chip += b; if (m.isReadable) more += b; corners += m.vertexCount; n++; }
            string held = ""; try { held = string.Join(", ", File.ReadAllLines("/proc/self/status").Where(q => q.StartsWith("VmRSS") || q.StartsWith("VmHWM")).Select(q => string.Join(" ", q.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries)))); } catch (Exception) { }
            Say("memory " + when + ": " + n + " models, " + corners + " corners, " + (chip >> 20) + " MB for drawing, " + (more >> 20) + " MB more for reading; " + held);
        }
        // a model laid out anew says the same as before (Runtime/Slim)
        static void Slimmed()
        {
            var m = new Mesh { name = "Slim trial" }; m.vertices = new[] { new Vector3(1.5f, -2, 3), new Vector3(0, 4, 0), new Vector3(7, 0, .25f) }; m.normals = new[] { Vector3.up, Vector3.left, new Vector3(.6f, 0, -.8f) }; m.colors = new[] { new Color(.01f, .2f, 1, 1), new Color(.5f, .003f, .7f, 0), Color.white }; m.uv = new[] { new Vector2(0, 1), new Vector2(.25f, .5f), new Vector2(.9f, .1f) };
            m.SetUVs(1, new List<Vector4> { new Vector4(12.5f, -3, 2, 1), Vector4.zero, new Vector4(.1f, .2f, .3f, .4f) }); m.triangles = new[] { 0, 1, 2 }; m.RecalculateBounds(); var v = m.vertices; var n = m.normals; var c = m.colors; var u = m.uv; var on = new List<Vector4>(); m.GetUVs(1, on); var b = m.bounds; int was = m.GetVertexBufferStride(0);
            if (!Slim.Down(m)) { Debug.LogError("Slim: nothing was done"); return; } var on2 = new List<Vector4>(); m.GetUVs(1, on2); var v2 = m.vertices; var n2 = m.normals; var c2 = m.colors; var u2 = m.uv; var t2 = m.triangles; bool same = v2.Length == 3 && n2.Length == 3 && c2.Length == 3 && u2.Length == 3 && on2.Count == 3 && t2.Length == 3 && m.bounds == b;
            for (int k = 0; k < 3 && same; k++) same = v2[k] == v[k] && (n2[k] - n[k]).magnitude < .02f && Mathf.Abs(c2[k].r - c[k].r) + Mathf.Abs(c2[k].g - c[k].g) + Mathf.Abs(c2[k].b - c[k].b) + Mathf.Abs(c2[k].a - c[k].a) < .002f && (u2[k] - u[k]).magnitude < .0001f && (on2[k] - on[k]).magnitude < .001f && t2[k] == k;
            if (!same) Debug.LogError("Slim: the trial model came back changed: " + string.Join(" ", v2) + " | " + string.Join(" ", n2) + " | " + string.Join(" ", c2) + " | " + string.Join(" ", u2) + " | " + string.Join(" ", on2) + " | " + string.Join(" ", t2)); else Say("a corner of the trial model takes " + m.GetVertexBufferStride(0) + " bytes instead of " + was); Destroy(m);
        }

        IEnumerator Start()
        {
            EarthTool tool = null; for (int k = 0; k < 600 && tool == null; k++) { yield return null; tool = FindFirstObjectByType<EarthTool>(); }
            if (tool == null) { Say("MISTAKE: the game has not started"); Application.Quit(1); yield break; }
            Say("started after " + (Time.realtimeSinceStartup - began).ToString("0.0") + " s; " + SystemInfo.graphicsDeviceName + ", " + SystemInfo.graphicsDeviceType + ", " + Screen.width + "×" + Screen.height + ", " + QualitySettings.names[QualitySettings.GetQualityLevel()] + ", saves in " + Application.persistentDataPath);
            Slimmed(); Memory("at the start");
            var cam = Camera.main; int steps = 0; var watch = new System.Diagnostics.Stopwatch(); var all = tool.Rehearsal().GetEnumerator();
            while (true)
            {
                EarthTool.Trial t; try { if (!all.MoveNext()) break; t = all.Current; step = t.Name; steps++; t.Do(); } catch (Exception e) { Hear(e.GetType().Name + ": " + e.Message, e.StackTrace, LogType.Exception); continue; }
                cam.enabled = !t.Blind; watch.Restart(); for (int k = 0; k < t.Frames; k++) yield return null; watch.Stop(); cam.enabled = true;
                if (t.Blind) Say(t.Name + ": " + t.Frames + " frames without a picture, " + (watch.Elapsed.TotalMilliseconds / t.Frames).ToString("0.0") + " ms each");
                if (!t.Shot) continue; yield return new WaitForEndOfFrame(); var shot = ScreenCapture.CaptureScreenshotAsTexture(); File.WriteAllBytes(Path.Combine(folder, (shots++).ToString("00") + "-" + t.Name + ".jpg"), shot.EncodeToJPG(82)); Destroy(shot);
            }
            Memory("at the end"); foreach (var kv in said.OrderByDescending(q => q.Value)) Say("said " + kv.Value + " times: " + kv.Key);
            Say(steps + " steps, " + shots + " pictures, " + (Time.realtimeSinceStartup - began).ToString("0") + " s, mistakes: " + bad); step = "the end"; Application.Quit(bad > 0 ? 1 : 0);
        }
    }
}
#endif
