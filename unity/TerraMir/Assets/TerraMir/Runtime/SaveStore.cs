// Keeps the game on the device (step U14). The prototype kept its save() snapshot in localStorage, wrote it every
// 5 s when something had changed and when the page was hidden; here the same snapshot (SaveGame) is a JSON file
// in Application.persistentDataPath, written through a temporary file so a cut-off write cannot spoil it.
using System;
using System.IO;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public static class SaveStore
    {
        static string path;                            // asked from Unity once, on the main thread, by Read: Write may run beside the game (step U675)
        public static string FilePath => path ??= Path.Combine(Application.persistentDataPath, "terramir-u449-save.json");

        public static string AlbumPath => Path.Combine(Path.GetDirectoryName(FilePath), "album");   // step U715: the notebook's photographs

        // the saved game: null with ok = true when there is none, null with ok = false when it cannot be read
        public static SaveData Read(out bool ok) => Read(FilePath, out ok);
        static SaveData Read(string file, out bool ok)
        {
            ok = true;
            try
            {
                if (!File.Exists(file)) return null;
                var s = JsonUtility.FromJson<SaveData>(File.ReadAllText(file));
                if (s == null) ok = false;
                return s;
            }
            catch (Exception e) { Debug.LogWarning("TerraMir: the save could not be read: " + e.Message); ok = false; return null; }
        }

        // a save that does not load is kept next to the new one, not lost
        public static void PutAside()
        {
            try { if (File.Exists(FilePath)) File.Copy(FilePath, FilePath + ".bad", true); }
            catch (Exception e) { Debug.LogWarning("TerraMir: " + e.Message); }
        }

        // step U737: the game as it was at the last start that went well; it is taken when the save cannot be read
        static string SparePath => FilePath + ".good";
        public static SaveData Spare() => Read(SparePath, out _);
        public static void KeepSpare()
        {
            try { if (File.Exists(FilePath)) File.Copy(FilePath, SparePath, true); }
            catch (Exception e) { Debug.LogWarning("TerraMir: " + e.Message); }
        }

        // step U840: the game that was there before another one took its place, by a new start or by one that was sent; it can be taken back
        static string BeforePath => FilePath + ".before";
        public static string Before() { try { return File.Exists(BeforePath) ? File.ReadAllText(BeforePath) : null; } catch (Exception e) { Debug.LogWarning("TerraMir: " + e.Message); return null; } }
        public static string Current() { try { return File.Exists(FilePath) ? File.ReadAllText(FilePath) : null; } catch (Exception e) { Debug.LogWarning("TerraMir: " + e.Message); return null; } }
        public static void KeepBefore()
        {
            try { if (File.Exists(FilePath)) File.Copy(FilePath, BeforePath, true); }
            catch (Exception e) { Debug.LogWarning("TerraMir: " + e.Message); }
        }

        public static bool Write(string json)
        {
            string tmp = FilePath + ".tmp";
            try
            {
                File.WriteAllText(tmp, json);
                if (!File.Exists(FilePath)) File.Move(tmp, FilePath);
                else
                {
                    try { File.Replace(tmp, FilePath, null); }
                    catch (Exception) { File.Copy(tmp, FilePath, true); File.Delete(tmp); }
                }
                return true;
            }
            catch (Exception e) { Debug.LogWarning("TerraMir: the game could not be saved: " + e.Message); return false; }
        }

        public static void Delete()
        {
            try { File.Delete(FilePath); File.Delete(FilePath + ".tmp"); File.Delete(SparePath); }
            catch (Exception e) { Debug.LogWarning("TerraMir: " + e.Message); }
            try { if (Directory.Exists(AlbumPath)) foreach (var f in Directory.GetFiles(AlbumPath, "*.jpg")) File.Delete(f); }
            catch (Exception e) { Debug.LogWarning("TerraMir: " + e.Message); }
        }
    }
}
