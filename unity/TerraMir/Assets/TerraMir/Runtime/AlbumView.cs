// Step U715: the notebook's photographs. When a sight is noted, a second camera looks at it for one frame (Core/Album says from where) and draws into a small
// picture, in the very frame the thing was seen in; two frames later the picture is read and kept as a file next to the save. One photograph a second at
// most: what else is on the screen waits for the next look, and so does what was noted before there were photographs.
using System;
using System.Collections.Generic;
using System.IO;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed class AlbumView : MonoBehaviour
    {
        public const int SIZE = 256;
        const int WAIT = 3, TRIES = 3, KEEP = 40;      // frames until the picture is read; so many flat pictures and the sight goes without; so many are held for the sheet
        const float GAP = 1;                           // seconds between two photographs

        public static AlbumView Now { get; private set; }
        public int Taking { get; private set; } = -1;  // the entry being photographed
        public Camera Lens { get; private set; }

        Notebook book; RenderTexture film; Texture2D paper; int asked, loaded = -1; float rest; int[] failed; string folder;
        readonly HashSet<string> have = new HashSet<string>(); readonly Dictionary<int, Texture2D> held = new Dictionary<int, Texture2D>(); readonly List<int> order = new List<int>();

        public void Open(Notebook b)
        {
            Now = this; book = b; have.Clear(); Forget(); failed = new int[b.List.Length]; folder = SaveStore.AlbumPath; Taking = -1; if (Lens != null) Lens.enabled = false;
            try { Directory.CreateDirectory(folder); foreach (var f in Directory.GetFiles(folder, "*.jpg")) have.Add(Path.GetFileNameWithoutExtension(f)); }
            catch (Exception e) { Debug.LogWarning("TerraMir: the album: " + e.Message); return; }   // no album then: Bare stays null
            var bare = new bool[b.List.Length]; for (int k = 0; k < bare.Length; k++) bare[k] = b.When[k] < 0 || !have.Contains(b.List[k].k); b.Bare = bare;
        }

        public bool Opens => Taking >= 0 && Time.frameCount == asked + 1;       // step U769: on this frame the lens looks too, so everything is drawn
        public bool Has(int k) => book != null && book.When[k] >= 0 && have.Contains(book.List[k].k);

        public void Take(int k, double x, double y, double z, double size)
        {
            var main = Camera.main; if (Taking >= 0 || Time.unscaledTime < rest || main == null) return;
            if (Lens == null)
            {
                Lens = new GameObject("Album camera").AddComponent<Camera>(); Lens.enabled = false;
                film = new RenderTexture(SIZE, SIZE, 24) { antiAliasing = 4 };
            }
            var p = book.Pose(k, x, y, z, size);
            Lens.CopyFrom(main); Lens.targetTexture = film; Lens.depthTextureMode = main.depthTextureMode; Lens.depth = main.depth - 1; Lens.fieldOfView = (float)p.Angle; Lens.nearClipPlane = .3f; Lens.farClipPlane = (float)p.Far;
            Lens.transform.position = LandView.ToWorld(p.X, p.Y, p.Z); Lens.transform.LookAt(LandView.ToWorld(x, y, z));
            Taking = k; asked = Time.frameCount;       // it opens on the next frame: until then only what the main camera sees was drawn (step U769)
        }

        void LateUpdate()
        {
            if (Taking < 0) return;
            int age = Time.frameCount - asked; if (age <= 2) Lens.enabled = age == 1;
            if (age <= WAIT) return;
            int k = Taking; Taking = -1; rest = Time.unscaledTime + GAP; string key = book.List[k].k;
            try
            {
                if (paper == null) paper = new Texture2D(SIZE, SIZE, TextureFormat.RGB24, false);
                var was = RenderTexture.active; RenderTexture.active = film; paper.ReadPixels(new Rect(0, 0, SIZE, SIZE), 0, 0, false); RenderTexture.active = was;
                if (Flat(paper.GetPixels32())) { if (++failed[k] >= TRIES) book.Bare[k] = false; return; }
                File.WriteAllBytes(Path.Combine(folder, key + ".jpg"), paper.EncodeToJPG(86));
                have.Add(key); book.Bare[k] = false; Drop(k);
            }
            catch (Exception e) { Debug.LogWarning("TerraMir: the album: " + e.Message); book.Bare[k] = false; }
        }

        // a picture of one colour: nothing was drawn, or it is too dark to see anything
        static bool Flat(Color32[] c)
        {
            int low = 765, high = 0; for (int k = 0; k < c.Length; k += 97) { int v = c[k].r + c[k].g + c[k].b; low = Math.Min(low, v); high = Math.Max(high, v); }
            return high - low < 24;
        }

        // the photograph for the sheet, or null; one file a frame is read
        public Texture Photo(int k)
        {
            if (held.TryGetValue(k, out var t)) return t;
            if (!Has(k) || loaded == Time.frameCount) return null;
            loaded = Time.frameCount; t = new Texture2D(2, 2, TextureFormat.RGB24, false) { wrapMode = TextureWrapMode.Clamp };
            try { if (!t.LoadImage(File.ReadAllBytes(Path.Combine(folder, book.List[k].k + ".jpg")), true)) throw new IOException("not a picture"); }
            catch (Exception e) { Debug.LogWarning("TerraMir: the album: " + e.Message); Destroy(t); have.Remove(book.List[k].k); book.Bare[k] = true; return null; }
            if (order.Count >= KEEP) Drop(order[0]);
            held[k] = t; order.Add(k); return t;
        }

        void Drop(int k) { if (held.TryGetValue(k, out var t)) { Destroy(t); held.Remove(k); order.Remove(k); } }
        public void Forget() { foreach (var t in held.Values) Destroy(t); held.Clear(); order.Clear(); }   // the sheet is closed

        void OnDestroy() { Forget(); if (film != null) film.Release(); if (Lens != null) Destroy(Lens.gameObject); if (Now == this) Now = null; }
    }
}
