// Step U715: the notebook's photographs. When a sight is noted, a second camera looks at it for one frame (Core/Album says from where) and draws into a small
// picture, in the very frame the thing was seen in; two frames later the picture is read and kept as a file next to the save. One photograph a second at
// most: what else is on the screen waits for the next look, and so does what was noted before there were photographs.
// Step U1173: twice as many points each way, from the height of somebody who stands there and before the face (Album.Close), and what flies is still in the middle (Notebook.Follow). The photographs from before
// that step stay until the thing is met again. The file is written beside the game.
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed class AlbumView : MonoBehaviour
    {
        public const int SIZE = 512;
        const int WAIT = 3, TRIES = 3, KEEP = 30;      // frames until the picture is read; so many flat pictures and the sight goes without; so many are held for the sheet
        const float GAP = 1, AGAIN = 4, START = 4, IDLE = 12;      // seconds between two photographs, and before one that takes the place of an old one; none while the game is still beginning; after so long without any the film is given back
        const string MARK = "~2"; const int FINE = 82;   // the photographs of step U1173 have it after the key

        public static AlbumView Now { get; private set; }
        public static bool Hold; public static int Mask, Whole = ~0;   // the rehearsal: no photographs just now; what the lens sees where the game's own camera sees nothing
        public int Taking { get; private set; } = -1;  // the entry being photographed
        public string Taken => taken;                  // its key, or the file of an event of the history
        public Camera Lens { get; private set; }
        public int Count => have.Count;

        public LandView View; Stroll eyes; bool near; float dist; Vector3 at, was; float sight;
        Notebook book; RenderTexture film; Texture2D paper; int asked, loaded = -1; float rest; int[] failed; string folder; Task<bool> work; int kept = -1; string keptAs, taken;      // taken: what is being photographed, a sight of the notebook by its key or an event of the history (step U1211, Core/Townalbum: TOWN is its number)
        public const int TOWN = 1 << 20; readonly Dictionary<string, int> dull = new Dictionary<string, int>();
        readonly HashSet<string> have = new HashSet<string>(), fresh = new HashSet<string>(); readonly Dictionary<string, Texture2D> held = new Dictionary<string, Texture2D>(); readonly List<string> order = new List<string>();

        public void Open(Notebook b)
        {
            Now = this; book = b; have.Clear(); fresh.Clear(); Forget(); failed = new int[b.List.Length]; folder = SaveStore.AlbumPath; Taking = kept = -1; dull.Clear(); work = null; rest = Time.unscaledTime + START; if (Lens != null) Lens.enabled = false;
            try { Directory.CreateDirectory(folder); foreach (var f in Directory.GetFiles(folder, "*.jpg")) { string n = Path.GetFileNameWithoutExtension(f); if (n.EndsWith(MARK, StringComparison.Ordinal)) fresh.Add(n = n.Substring(0, n.Length - MARK.Length)); have.Add(n); } }
            catch (Exception e) { Debug.LogWarning("TerraMir: the album: " + e.Message); return; }   // no album then: Bare stays null
            var bare = new bool[b.List.Length]; for (int k = 0; k < bare.Length; k++) bare[k] = b.When[k] < 0 || !fresh.Contains(b.List[k].k); b.Bare = bare;
        }

        public bool Opens => Taking >= 0 && Time.frameCount == asked + 1;       // step U769: on this frame the lens looks too, so everything is drawn
        public bool Close => near;                     // from close by, not as the player sees it
        public bool Begun => Taking >= 0 && Time.frameCount == asked;           // it opens on the next one
        public bool Has(int k) => book != null && book.When[k] >= 0 && have.Contains(book.List[k].k);
        public bool Has(string town) => have.Contains(Townalbum.File(town));
        public bool Gives(string town) => dull.TryGetValue(town, out int n) && n >= TRIES;      // it did not come out several times
        string FileOf(string key, bool now) => Path.Combine(folder, key + (now ? MARK : "") + ".jpg");

        public void Take(int k, double x, double y, double z, double size, double turn = double.NaN)
        {
            if (Busy(have.Contains(book.List[k].k) ? AGAIN - GAP : 0)) return; double tx = x, ty = y, tz = z; var p = From(k, ref tx, ref ty, ref tz, size, turn); low = size > 0 && size < Company.LOW ? Mathf.Max(.04f, (float)size * .5f) : 0;
            Set(p, tx, ty, tz); was = LandView.ToWorld(x, y, z); Taking = k; taken = book.List[k].k; book.Follow(k, x, y, z);       // it opens on the next frame: until then only what the main camera sees was drawn (step U769)
        }
        // step U1211: an event of the settlement's history; false: not just now
        public bool Take(Townalbum.Shot s)
        {
            if (View == null || Busy(0)) return false; low = 0; Set(Townalbum.From(s, View.Open, View.Floor), s.X, s.Y, s.Z); was = at; Taking = TOWN; taken = Townalbum.File(s.Key); town = s.Key; return true;
        }
        string town;
        // step U1212: a resident or a child for their own page (LifePanel): file is where it is kept, the next one takes its place
        public bool Take(string file, double x, double feet, double z, double high, double turn)
        {
            if (View == null || Busy(0)) return false; if (!Album.Likeness(Eyes(), x, feet, z, high, turn, out var p)) { dull[file] = TRIES; return false; }
            low = 0; Set(p, x, feet + high * .66, z); was = at; Taking = TOWN; taken = town = file; return true;
        }
        public Texture Likeness(string file) => have.Contains(file) ? Print(file, -1) : null;
        public bool Failed(string file) => dull.TryGetValue(file, out int n) && n > 0;
        Stroll Eyes() => eyes ??= new Stroll { Open = View.Open, Barred = View.Barred, Ground = View.Floor, Hidden = (ex, ey, ez, px, py, pz) => Draws.Around == null ? 0 : Draws.Around.Hide(ex, ey, ez, px, py, pz) };

        bool Busy(float more) { var main = Camera.main; return Hold || Taking >= 0 || work != null || Time.unscaledTime < rest + more || main == null || main.cullingMask == 0 && Mask == 0; }
        void Set(Album.Pose p, double tx, double ty, double tz)
        {
            var main = Camera.main; if (Lens == null)
            {
                Lens = new GameObject("Album camera").AddComponent<Camera>(); Lens.enabled = false; Lens.gameObject.AddComponent<AlbumSight>().Album = this;
                film = new RenderTexture(SIZE, SIZE, 24) { antiAliasing = 4 };
            }
            Lens.CopyFrom(main); Lens.targetTexture = film; Lens.aspect = 1; Lens.depthTextureMode = main.depthTextureMode; Lens.depth = main.depth - 1; Lens.fieldOfView = (float)p.Angle; Lens.nearClipPlane = p.Near ? .12f : .3f; Lens.farClipPlane = (float)p.Far; if (Mask != 0) Lens.cullingMask = Mask;
            at = LandView.ToWorld(tx, ty, tz); Lens.transform.position = LandView.ToWorld(p.X, p.Y, p.Z); Lens.transform.LookAt(at); near = p.Near; dist = (at - Lens.transform.position).magnitude; sight = (float)p.Wide * .24f; asked = Time.frameCount;
        }

        // from close by where there is room, else as the player sees it. Of a resident at work both they and their work are in the middle
        Album.Pose From(int k, ref double x, ref double y, ref double z, double size, double turn)
        {
            var s = book.List[k]; if (View == null || !Album.Near(s.k, s.f != 0, size)) return book.Pose(k, x, y, z, size);
            double yaw = Math.Atan2(book.CamX - x, book.CamZ - z), feet = double.NaN, ax = x, ay = y, az = z, floor = View.Floor(x, z); if (double.IsNaN(floor)) return book.Pose(k, x, y, z, size);
            if (s.g == 1) { if (book.Whom(x, y, z, out double px, out double fy, out double pz, out double rot)) { ax = (x + px) / 2; az = (z + pz) / 2; feet = fy; ay = fy + .28; turn = rot; } else turn = double.NaN; }
            if (!Album.Close(Eyes(), yaw, ax, ay, az, size, turn, floor, feet, out var p)) return book.Pose(k, x, y, z, size);
            x = ax; y = ay; z = az; return p;
        }

        // the frame in which the lens opens, after everything has been drawn: where the thing is by now
        public void Aim() { if (!Opens || Taking == TOWN) return; var now = LandView.ToWorld(book.NowX, book.NowY, book.NowZ); if (now == was) return; at += now - was; was = now; Lens.transform.LookAt(at); }

        // step U1173: leaves before the thing are sifted out as on a walk (Shaders/Beside), for this camera only
        static readonly int LeafLens = Shader.PropertyToID("_LeafLens"), LeafSight = Shader.PropertyToID("_LeafSight"), LeafLow = Shader.PropertyToID("_LeafLow"); float lensWas, low, lowWas; Vector4 sightWas;
        public void Sift(bool on)
        {
            if (!near) return; if (on) { lensWas = Shader.GetGlobalFloat(LeafLens); sightWas = Shader.GetGlobalVector(LeafSight); lowWas = Shader.GetGlobalFloat(LeafLow); Shader.SetGlobalFloat(LeafLow, low); Shader.SetGlobalFloat(LeafLens, Mathf.Min(.8f, dist * .45f)); Shader.SetGlobalVector(LeafSight, new Vector4(at.x, at.y, at.z, sight)); }
            else { Shader.SetGlobalFloat(LeafLens, lensWas); Shader.SetGlobalVector(LeafSight, sightWas); Shader.SetGlobalFloat(LeafLow, lowWas); }
        }

        void LateUpdate()
        {
            if (work != null && work.IsCompleted)
            {
                int n = kept; kept = -1; string name = keptAs; bool ok = !work.IsFaulted && work.Result; if (work.IsFaulted) Debug.LogWarning("TerraMir: the album: " + work.Exception?.GetBaseException().Message); work = null; if (n >= 0 && ok) { have.Add(name); fresh.Add(name); Drop(name); } if (n >= 0 && n < book.List.Length) book.Bare[n] = false;
            }
            if (Taking < 0) { if (film != null && film.IsCreated() && Time.unscaledTime > rest + IDLE) film.Release(); return; }
            int age = Time.frameCount - asked; if (age <= 2) Lens.enabled = age == 1;
            if (age <= WAIT) return;
            int k = Taking; Taking = -1; rest = Time.unscaledTime + GAP; string key = taken;
            try
            {
                if (paper == null) paper = new Texture2D(SIZE, SIZE, TextureFormat.RGB24, false);
                var active = RenderTexture.active; RenderTexture.active = film; paper.ReadPixels(new Rect(0, 0, SIZE, SIZE), 0, 0, false); RenderTexture.active = active; var raw = paper.GetRawTextureData();
                if (Flat(raw)) { if (k == TOWN) Dull(TRIES); else if (++failed[k] >= TRIES) book.Bare[k] = false; return; }
                string to = FileOf(key, true), old = FileOf(key, false); var form = paper.graphicsFormat; kept = k; keptAs = key; bool Write() { File.WriteAllBytes(to, ImageConversion.EncodeArrayToJPG(raw, form, SIZE, SIZE, 0, FINE)); if (File.Exists(old)) File.Delete(old); return true; }
                if (Distant.Beside) work = Task.Run(Write); else work = Task.FromResult(Write());
            }
            catch (Exception e) { Debug.LogWarning("TerraMir: the album: " + e.Message); work = null; kept = -1; if (k == TOWN) Dull(TRIES); else book.Bare[k] = false; }
        }
        void Dull(int most) { dull.TryGetValue(town, out int n); dull[town] = Math.Min(most, n + 1); }

        // a picture of one colour: nothing was drawn, or it is too dark to see anything
        static bool Flat(byte[] c)
        {
            int low = 765, high = 0; for (int k = 0; k + 2 < c.Length; k += 97 * 3) { int v = c[k] + c[k + 1] + c[k + 2]; low = Math.Min(low, v); high = Math.Max(high, v); }
            return high - low < 24;
        }

        // the photograph for the sheet, or null; one file a frame is read
        public Texture Photo(int k) => Has(k) ? Print(book.List[k].k, k) : null;
        public Texture Photo(string town) => Has(town) ? Print(Townalbum.File(town), -1) : null;
        Texture Print(string key, int k)
        {
            if (held.TryGetValue(key, out var t)) return t;
            if (loaded == Time.frameCount) return null; bool now = fresh.Contains(key);
            loaded = Time.frameCount; t = new Texture2D(2, 2, TextureFormat.RGB24, false) { wrapMode = TextureWrapMode.Clamp };
            try { if (!t.LoadImage(File.ReadAllBytes(FileOf(key, now)), true)) throw new IOException("not a picture"); }
            catch (Exception e) { Debug.LogWarning("TerraMir: the album: " + e.Message); Destroy(t); have.Remove(key); fresh.Remove(key); if (k >= 0) book.Bare[k] = true; return null; }
            if (order.Count >= KEEP) Drop(order[0]);
            held[key] = t; order.Add(key); return t;
        }

        void Drop(string key) { if (held.TryGetValue(key, out var t)) { Destroy(t); held.Remove(key); order.Remove(key); } }
        public void Forget() { foreach (var t in held.Values) Destroy(t); held.Clear(); order.Clear(); }   // the sheet is closed

        void OnDestroy() { Forget(); if (film != null) film.Release(); if (Lens != null) Destroy(Lens.gameObject); if (Now == this) Now = null; }
    }

    // on the camera itself: what is set for its picture alone
    public sealed class AlbumSight : MonoBehaviour
    {
        public AlbumView Album;
        void OnPreRender() { if (Album != null) Album.Sift(true); }
        void OnPostRender() { if (Album != null) Album.Sift(false); }
    }
}
