// Step U1219 (Core/Snaps): the player's own photographs on the phone's disk. They are written beside the game, read one a frame, and a new game leaves them where they are.
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public static class Snapshots
    {
        const int KEEP = 40, FINE = 86; static readonly List<string> names = new List<string>(), order = new List<string>(); static readonly Dictionary<string, Texture2D> held = new Dictionary<string, Texture2D>(); static bool read; static int loaded = -1; static Task<string> work;
        static string Folder => Path.Combine(Path.GetDirectoryName(SaveStore.FilePath), Snaps.FOLDER);
        static string FileOf(string name, bool small, string end = ".jpg") => Path.Combine(Folder, name + (small ? Snaps.LESS : "") + end);

        public static bool Busy => work != null;
        public static List<string> All
        {
            get
            {
                if (!read) { read = true; names.Clear(); try { if (Directory.Exists(Folder)) foreach (var f in Directory.GetFiles(Folder, "*.jpg")) { string n = Path.GetFileNameWithoutExtension(f); if (!n.EndsWith(Snaps.LESS, StringComparison.Ordinal)) names.Add(n); } } catch (Exception e) { Debug.LogWarning("TerraMir: the photographs: " + e.Message); } Snaps.Order(names); }
                if (work != null && work.IsCompleted) { if (work.IsFaulted) Debug.LogWarning("TerraMir: the photographs: " + work.Exception?.GetBaseException().Message); else if (!names.Contains(work.Result)) { names.Add(work.Result); Snaps.Order(names); while (names.Count > Snaps.MOST) Remove(names[names.Count - 1]); } work = null; }
                return names;
            }
        }
        // another folder of saves (the stand), or the game begins anew in the same run
        public static void Again() { Forget(); read = false; }

        // place: where the phone's gallery has it, "" if nowhere
        public static bool Keep(Texture2D print, Postcard.Of kind, DateTime now, string place)
        {
            if (print == null || work != null) return false; try
            {
                var all = All; var raw = print.GetRawTextureData(); var form = print.graphicsFormat; int w = print.width, h = print.height; string name = Snaps.Name(now, kind), folder = Folder, large = FileOf(name, false), small = FileOf(name, true), note = FileOf(name, false, ".txt");
                string Write()
                {
                    Directory.CreateDirectory(folder); void One(int most, string to) { var (w2, h2) = Snaps.Fit(w, h, most); File.WriteAllBytes(to, ImageConversion.EncodeArrayToJPG(Snaps.Smaller(raw, w, h, w2, h2), form, (uint)w2, (uint)h2, 0, FINE)); } One(Snaps.SMALL, small); if (!string.IsNullOrEmpty(place)) File.WriteAllText(note, place); One(Snaps.LARGE, large); return name;
                }
                work = Distant.Beside ? Task.Run(Write) : Task.FromResult(Write()); return true;
            }
            catch (Exception e) { Debug.LogWarning("TerraMir: the photographs: " + e.Message); return false; }
        }
        public static string Place(string name) { try { string f = FileOf(name, false, ".txt"); return File.Exists(f) ? File.ReadAllText(f) : ""; } catch (Exception) { return ""; } }
        public static byte[] Bytes(string name) { try { return File.ReadAllBytes(FileOf(name, false)); } catch (Exception e) { Debug.LogWarning("TerraMir: the photographs: " + e.Message); return null; } }
        public static void Note(string name, string place) { try { File.WriteAllText(FileOf(name, false, ".txt"), place); } catch (Exception e) { Debug.LogWarning("TerraMir: the photographs: " + e.Message); } }

        public static void Remove(string name)
        {
            names.Remove(name); Drop(name); Drop(name + Snaps.LESS); foreach (var f in new[] { FileOf(name, false), FileOf(name, true), FileOf(name, false, ".txt") }) try { if (File.Exists(f)) File.Delete(f); } catch (Exception e) { Debug.LogWarning("TerraMir: the photographs: " + e.Message); }
        }

        // null: it is still to be read, one a frame
        public static Texture2D Photo(string name, bool small)
        {
            string key = small ? name + Snaps.LESS : name; if (held.TryGetValue(key, out var t)) return t; if (loaded == Time.frameCount) return null; loaded = Time.frameCount; t = new Texture2D(2, 2, TextureFormat.RGB24, false) { wrapMode = TextureWrapMode.Clamp }; string file = FileOf(name, small);
            try { if (small && !File.Exists(file)) file = FileOf(name, false); if (!t.LoadImage(File.ReadAllBytes(file), true)) throw new IOException("not a picture"); } catch (Exception e) { Debug.LogWarning("TerraMir: the photographs: " + e.Message); UnityEngine.Object.Destroy(t); if (!small) names.Remove(name); else held[key] = null; return null; }
            if (order.Count >= KEEP) Drop(order[0]); if (!small) foreach (var k in order.FindAll(q => !q.EndsWith(Snaps.LESS, StringComparison.Ordinal))) Drop(k); held[key] = t; order.Add(key); return t;      // one large one is enough
        }
        static void Drop(string key) { if (held.TryGetValue(key, out var t)) { if (t != null) UnityEngine.Object.Destroy(t, .2f); held.Remove(key); order.Remove(key); } }
        public static void Forget() { foreach (var k in new List<string>(held.Keys)) Drop(k); }
    }
}
