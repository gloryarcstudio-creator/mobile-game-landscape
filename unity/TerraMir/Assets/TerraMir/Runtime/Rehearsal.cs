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
        static string folder, since; static float budget = float.MaxValue; volatile string step = "start"; int bad, shots; readonly Dictionary<string, int> said = new Dictionary<string, int>(); float began; static long loaded; long moved;

        // «-seconds N»: after so long no new step is begun; «-from NAME» (step U1206): begins with the step of that name, and what comes before it, the sheets for the most part, follows as long as there is time
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Begin()
        {
            if (Application.platform != RuntimePlatform.LinuxPlayer && Application.platform != RuntimePlatform.LinuxEditor) return; var a = Environment.GetCommandLineArgs(); int k = Array.IndexOf(a, "-rehearse"); if (k < 0 || k + 1 >= a.Length) return;
            folder = a[k + 1]; k = Array.IndexOf(a, "-seconds"); if (k > 0 && k + 1 < a.Length && float.TryParse(a[k + 1], out float most)) budget = most; k = Array.IndexOf(a, "-from"); if (k > 0 && k + 1 < a.Length) since = a[k + 1]; Directory.CreateDirectory(folder); var go = new GameObject("Rehearsal"); DontDestroyOnLoad(go); go.AddComponent<Rehearsal>();
        }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)] static void Loaded() => loaded = System.Diagnostics.Stopwatch.GetTimestamp();

        void Awake()
        {
            began = Time.realtimeSinceStartup; moved = System.Diagnostics.Stopwatch.GetTimestamp(); Application.logMessageReceived += Hear; Application.runInBackground = true; Time.captureDeltaTime = .1f;
            new System.Threading.Thread(Guard) { IsBackground = true }.Start();
        }
        // a step that does not end: said, and after ten minutes the game is stopped
        void Guard()
        {
            int told = 0; while (true)
            {
                System.Threading.Thread.Sleep(5000); double still = Since(System.Threading.Interlocked.Read(ref moved)) / 1000; if (still < 60) { told = 0; continue; } if ((int)still / 60 == told) continue; told = (int)still / 60; Say("still at " + step + " after " + told + " min");
                if (told >= 10) { Say("MISTAKE in " + step + ": it does not end"); System.Diagnostics.Process.GetCurrentProcess().Kill(); }
            }
        }
        static double Since(long t) => (System.Diagnostics.Stopwatch.GetTimestamp() - t) * 1000.0 / System.Diagnostics.Stopwatch.Frequency;
        void Moves() => System.Threading.Interlocked.Exchange(ref moved, System.Diagnostics.Stopwatch.GetTimestamp());

        void Hear(string text, string trace, LogType type)
        {
            if (type == LogType.Log || type == LogType.Warning && !text.StartsWith("Property (")) return;      // step U897: an array cut short is told only as a warning
            string first = text.Split('\n')[0]; said.TryGetValue(first, out int n); said[first] = n + 1; bad++;
            if (n == 0) Say("MISTAKE in " + step + ": " + type + " " + first + "\n" + trace);
        }
        static void Say(string s) { Console.WriteLine("rehearsal: " + s); }

        // how much the process holds, and how much of it are the models (step U868)
        static void Memory(string when)
        {
            long chip = 0, more = 0, corners = 0; int n = 0; var kinds = new Dictionary<string, (int n, long b, long r)>(); foreach (var m in Resources.FindObjectsOfTypeAll<Mesh>()) { long b = 0; for (int k = 0; k < m.vertexBufferCount; k++) b += (long)m.GetVertexBufferStride(k) * m.vertexCount; for (int k = 0; k < m.subMeshCount; k++) b += m.GetIndexCount(k) * (m.indexFormat == UnityEngine.Rendering.IndexFormat.UInt16 ? 2 : 4); chip += b; if (m.isReadable) more += b; corners += m.vertexCount; n++; string kind = m.name.Split(' ', '_')[0].TrimEnd('0', '1', '2', '3', '4', '5', '6', '7', '8', '9'); kinds.TryGetValue(kind, out var q); kinds[kind] = (q.n + 1, q.b + b, q.r + (m.isReadable ? b : 0)); }
            string held = ""; try { held = string.Join(", ", File.ReadAllLines("/proc/self/status").Where(q => q.StartsWith("VmRSS") || q.StartsWith("VmHWM")).Select(q => string.Join(" ", q.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries)))); } catch (Exception) { }
            Say("memory " + when + ": " + n + " models, " + corners + " corners, " + (chip >> 20) + " MB for drawing, " + (more >> 20) + " MB more for reading; shaped " + Forge.Woken + ", never seen " + Forge.Asleep + "; " + held);
            Say("the largest: " + string.Join(", ", kinds.OrderByDescending(q => q.Value.b + q.Value.r).Take(24).Select(q => "«" + q.Key + "» " + q.Value.n + ": " + (q.Value.b / 1048576f).ToString("0.0") + " + " + (q.Value.r / 1048576f).ToString("0.0"))));
            long drawn = 0; var textures = new List<(string s, long b)>(); foreach (var t in Resources.FindObjectsOfTypeAll<Texture>()) { long b = UnityEngine.Profiling.Profiler.GetRuntimeMemorySizeLong(t); drawn += b; textures.Add((t.name + " " + t.width + "×" + t.height, b)); }
            Say("pictures: " + textures.Count + ", " + (drawn >> 20) + " MB; the largest: " + string.Join(", ", textures.OrderByDescending(q => q.b).Take(16).Select(q => q.s + " " + (q.b / 1048576f).ToString("0.0"))));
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

        // step U869: is there a shadow under what stands in the sun? Asked with a slab over a plain of Unity's own material and of the game's, and in the valley itself: how much of the picture changes when shadows are put out.
        // A card that owns up to less than 512 MB (Mesa may) gives the sun at most 2048 × 2048 points, so on these pictures shadows are softer than on a phone
        IEnumerator Shadowed(Camera cam)
        {
            var sun = Draws.Sun != null ? Draws.Sun.GetComponent<Light>() : null; Say("shadows: the card has " + SystemInfo.graphicsMemorySize + " MB and can " + SystemInfo.supportsShadows + ", settings " + QualitySettings.shadows + ", up to " + QualitySettings.shadowDistance + ", " + QualitySettings.shadowCascades + " cascades, " + QualitySettings.shadowResolution + ", " + QualitySettings.shadowProjection + "; the sun " + (sun == null ? "is not there" : sun.shadows + " " + sun.shadowStrength + ", bias " + sun.shadowBias + ", " + sun.renderMode + ", " + sun.intensity) + "; the camera " + cam.actualRenderingPath + ", " + cam.depthTextureMode + "; lights: " + string.Join(", ", FindObjectsByType<Light>(FindObjectsSortMode.None).Select(q => q.name + " " + q.type + " " + q.shadows + " " + q.intensity)));
            float flow = Time.timeScale; Time.timeScale = 0; Color32[] one = null; IEnumerator Take() { yield return null; yield return new WaitForEndOfFrame(); var t = ScreenCapture.CaptureScreenshotAsTexture(); one = t.GetPixels32(); Destroy(t); Moves(); }
            IEnumerator Compare(string what, float least) { yield return Take(); var with = one; QualitySettings.shadows = ShadowQuality.Disable; yield return Take(); QualitySettings.shadows = ShadowQuality.All; int n = 0; for (int k = 0; k < with.Length; k++) if (one[k].g - with[k].g > 8) n++; float part = 100f * n / with.Length; Say("shadows " + what + ": " + part.ToString("0.00") + " % of the picture"); if (part < least) Debug.LogError("No shadows " + what); }
            yield return Compare("in the valley", .3f);
            var rig = cam.GetComponent<CameraRig>(); if (rig != null) rig.enabled = false; var from = cam.transform.position; var turn = cam.transform.rotation; cam.transform.position = new Vector3(500, 14, 486); cam.transform.LookAt(new Vector3(500, 0, 500));
            Mesh Slab(float half, float y) { var m = new Mesh { name = "Slab" }; m.vertices = new[] { new Vector3(-half, y, -half), new Vector3(-half, y, half), new Vector3(half, y, half), new Vector3(half, y, -half) }; m.normals = new[] { Vector3.up, Vector3.up, Vector3.up, Vector3.up }; m.colors = new[] { Color.white, Color.white, Color.white, Color.white }; m.uv = new Vector2[4]; m.triangles = new[] { 0, 1, 2, 0, 2, 3 }; m.RecalculateBounds(); return m; }
            foreach (var name in new[] { "Legacy Shaders/Diffuse", "TerraMir/Smooth", "TerraMir/Land" })
            {
                var shader = Shader.Find(name); if (shader == null) { Say("shadows: no " + name + " in the build"); continue; } var mat = new Material(shader); var things = new List<GameObject>();
                foreach (var (half, y) in new[] { (12f, 0f), (2f, 3f) }) { var go = new GameObject("Slab"); go.transform.position = new Vector3(500, 0, 500); go.AddComponent<MeshFilter>().sharedMesh = Slab(half, y); go.AddComponent<MeshRenderer>().sharedMaterial = mat; things.Add(go); }
                yield return Compare("of a slab, " + name, 1);
                foreach (var go in things) { Destroy(go.GetComponent<MeshFilter>().sharedMesh); Destroy(go); } Destroy(mat); yield return null;
            }
            cam.transform.SetPositionAndRotation(from, turn); if (rig != null) rig.enabled = true; Time.timeScale = flow;
        }

        // step U1173: the notebook's photographs, taken while the game's own camera sees nothing; in the rest of the rehearsal there are none. Before, the lens too saw nothing, and every frame of the notebook stayed empty
        IEnumerator Album(int seen, Action<bool> blind)
        {
            var al = AlbumView.Now; if (al == null) { Say("photographs: no album"); yield break; } int had = al.Count; float from = Time.unscaledTime; AlbumView.Mask = AlbumView.Whole = seen; AlbumView.Hold = false; blind(true); int close = 0, last = -1;
            while (al.Count < had + 12 && Time.unscaledTime - from < 150) { yield return null; if (al.Taking >= 0 && al.Taking != last) { last = al.Taking; if (al.Close) close++; } Moves(); }
            for (int k = 0; k < 200 && al.Taking >= 0; k++) yield return null; AlbumView.Hold = true; AlbumView.Mask = 0; blind(false); Say("photographs: " + (al.Count - had) + " in " + (Time.unscaledTime - from).ToString("0") + " s, " + close + " from close by"); if (al.Count == had) Debug.LogError("No photograph was taken");
        }

        IEnumerator Start()
        {
            AlbumView.Hold = true;
            // the game itself is ready before anything is drawn: Mesa needs half a minute for the first picture alone
            double awake = Since(moved) - Since(loaded); long first = System.Diagnostics.Stopwatch.GetTimestamp(); var eye = Camera.main; if (eye != null) eye.enabled = false; yield return null; double update = Since(first); long second = System.Diagnostics.Stopwatch.GetTimestamp(); yield return null; double next = Since(second);
            QualitySettings.vSyncCount = 0; Application.targetFrameRate = -1; QualitySettings.antiAliasing = 0; second = System.Diagnostics.Stopwatch.GetTimestamp(); if (eye != null) eye.enabled = true; yield return null; yield return new WaitForEndOfFrame(); double drawn = Since(second);
            EarthTool tool = null; for (int k = 0; k < 600 && tool == null; k++) { yield return null; tool = FindFirstObjectByType<EarthTool>(); }
            if (tool == null) { Say("MISTAKE: the game has not started"); Application.Quit(1); yield break; }
            Say("started after " + (Time.realtimeSinceStartup - began).ToString("0.0") + " s (engine " + began.ToString("0.0") + " s before that; waking " + awake.ToString("0") + " ms, first frame " + update.ToString("0") + ", second " + next.ToString("0") + ", first picture " + drawn.ToString("0") + "); " + SystemInfo.graphicsDeviceName + ", " + SystemInfo.graphicsDeviceType + ", " + SystemInfo.processorCount + " cores, " + Screen.width + "×" + Screen.height + ", " + QualitySettings.names[QualitySettings.GetQualityLevel()] + ", saves in " + Application.persistentDataPath);
            Slimmed(); Memory("at the start"); var cam = Camera.main; var look = cam.GetComponent<IslandLook>(); var watch = new System.Diagnostics.Stopwatch();
            // what a frame costs, and which part of it (Mesa draws here, so the pictures' share says little of a phone; the frames without a picture do)
            IEnumerator Cost(string what, int frames) { watch.Restart(); for (int k = 0; k < frames; k++) yield return null; Say("a frame " + what + ": " + (watch.Elapsed.TotalMilliseconds / frames).ToString("0") + " ms"); Moves(); }
            yield return Cost("as it is", 2); cam.enabled = false; yield return null; yield return Cost("without a picture", 60); cam.enabled = true; if (look != null) { look.enabled = false; yield return null; yield return Cost("without the colour pass", 2); look.enabled = true; }
            var shade = QualitySettings.shadows; QualitySettings.shadows = ShadowQuality.Disable; yield return null; yield return Cost("without shadows", 2); QualitySettings.shadows = shade;      // edges stay rough from here on: smooth ones cost Mesa eight times as much
            int steps = 0; var late = new List<string>(); var all = tool.Rehearsal().GetEnumerator(); var passed = new HashSet<string>(); bool before = since != null, again = false; double Took() { double ms = watch.Elapsed.TotalMilliseconds; watch.Restart(); return ms; }
            // step U912: between the pictures the camera stays on and looks at nothing. Switched off it is no longer Camera.main, and the last picture was then laid out as if there were no camera: whoever stood before the lens of a walk was not sifted out
            int seen = cam.cullingMask; void Blind(bool on) { cam.cullingMask = on ? 0 : seen; if (look != null) look.enabled = !on; }
            while (true)
            {
                EarthTool.Trial t; watch.Restart(); Moves(); try { if (!all.MoveNext()) { if (passed.Count == 0) break; if (again) break; again = true; all = tool.Rehearsal().GetEnumerator(); continue; } t = all.Current; if (t.Name == since) before = false; if (again ? !passed.Remove(t.Name) : before && t.Name != "start" && t.Name != "valley" && passed.Add(t.Name)) continue; if (Time.realtimeSinceStartup - began > budget) { late.Add(t.Name); continue; } step = t.Name; steps++; t.Do(); } catch (Exception e) { Hear(e.GetType().Name + ": " + e.Message, e.StackTrace, LogType.Exception); continue; }
                double did = Took(); int blind = t.Blind || !t.Shot ? t.Frames : t.Frames - 1; Blind(true); float from = Time.unscaledTime; for (int k = 0; k < blind || t.Shot && !t.Blind && Time.unscaledTime - from < .5f; k++) { yield return null; if (t.Until != null && k > 10 && t.Until()) { blind = k + 1; break; } if (k == 1) from = Time.unscaledTime; if (k % 50 == 0) Moves(); if (k >= blind) blind++; } double each = Took() / Math.Max(1, blind); Blind(false);       // only the last frame is drawn; a sheet has slid in by then, its pictures are there
                if (t.Shot && !t.Blind) { yield return new WaitForEndOfFrame(); var shot = ScreenCapture.CaptureScreenshotAsTexture(); File.WriteAllBytes(Path.Combine(folder, (shots++).ToString("00") + "-" + t.Name + ".jpg"), shot.EncodeToJPG(82)); Destroy(shot); }
                Say(t.Name + ": begun in " + did.ToString("0") + " ms, " + blind + " frames of " + each.ToString("0.0") + " ms" + (t.Shot && !t.Blind ? ", picture " + Took().ToString("0") + " ms" : "") + (tool.WalkLine() is string beside ? "; " + beside : ""));
                if (t.Name == "valley") { step = "shadows"; yield return Shadowed(cam); step = "photographs"; yield return Album(seen, Blind); }
            }
            if (late.Count > 0) Say("no time left for " + late.Count + ": " + string.Join(", ", late));
            if (SoundView.Now != null) Say(SoundView.Now.Heard()); Memory("at the end"); foreach (var kv in said.OrderByDescending(q => q.Value)) Say("said " + kv.Value + " times: " + kv.Key);
            Say(steps + " steps, " + shots + " pictures, " + (Time.realtimeSinceStartup - began).ToString("0") + " s, mistakes: " + bad); step = "the end"; Application.Quit(bad > 0 ? 1 : 0);
        }
    }
}
#endif
