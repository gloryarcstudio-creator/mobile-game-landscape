// Step U1252: the weavers' fair as a place to visit (Runtime/YardPanel): the player dyes a scarf (Core/Vatlife, Core/Knotdye). A way to fold the cloth is chosen by its picture, the bundle is carried to the vats with the finger and
// held there as long as the dye shall climb (a touch on a vat does it by itself), then the cloth is opened and hung on the rail. Here also: how bundles and scarves are drawn, in every fair, whoever looks.
using System.Collections.Generic;
using System.Threading.Tasks;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    sealed class Vatview : Yardview
    {
        public const int VATS = 0, RAIL = 1; public readonly Vatlife Life; bool comes = true;
        public Vatview(LandView view, Building b)
        {
            At = b; Life = view.Vats[0].At(b) ? view.Vats[0] : view.Vats[1].At(b) ? view.Vats[1] : view.Vats[0].On ? view.Vats[1] : view.Vats[0]; Hint = "Выберите, как сложить платок, и ведите свёрток в чан"; Times = "TerraMir.Vattimes"; Names = new[] { "Чаны", "Платки" }; Goes = new[] { "К чанам", "К платкам" }; All = "Вся ярмарка"; Sides = new[] { .46, .0, .0 }; Tilts = new[] { .42, .74, .20 };
        }
        public override double[] Seen(int k) => k < 0 ? new[] { .0, .42, .0 } : k == RAIL ? new[] { .0, .76, -.50 } : Life.Gives ? Life.Own.St == "given" && Life.Glad != null ? Life.Glad.H != null ? new[] { Life.Glad.U * .85, .28, Life.Glad.V + .06 } : new[] { Life.Glad.U * .85, .36, Life.Glad.V * .9 } : new[] { .0, .36, .14 } : Life.Shown ? new[] { Vatyard.SHOWN[0], Vatyard.SHOWN[1] - .012, Vatyard.SHOWN[2] } : new[] { .0, .25, .47 };
        public override float Wide(int k, bool upright) => k < 0 ? upright ? 1.10f : .92f : k == RAIL ? upright ? .80f : .44f : Life.Gives ? Life.Own.St == "given" ? upright ? .58f : .40f : upright ? 1.05f : .60f : Life.Shown ? upright ? .30f : .215f : upright ? .72f : .44f;
        public override double[] Opens(int k) => k < 0 ? null : new[] { -.71, .70, -.505, .71, .29 };      // the awnings are drawn back to the posts behind: the vats, the faces and the scarves are seen
        public override bool Stays(int k) => k == VATS;
        public override string Says(int k) => Life.Tells(k == RAIL ? 1 : 0);
        public override string Name(int k) => k == RAIL ? Names[1] : Life.Mine && (Life.Own.Cloth.Set != 0 && !Life.Folds) ? Life.Own.Cloth.Name : Life.Title;
        public override IEnumerable<Folk.Person> People(int k) { if (k == VATS && Life.Mine) { if (Life.Own.St == "given" && Life.Glad != null && Life.Glad.H == null) yield return Life.Glad.F; yield break; } foreach (var a in Life.Actors) if (a.H == null && a.St != "way" && (k < 0 || a.K < Vatyard.BUYER)) yield return a.F; }
        public override void Watched(bool on) { Life.Watched = on; if (!on) { Life.Quit(); return; } if (!comes) return; comes = false; if (Life.Start(true, At)) Life.Play(true); }
    }

    // the bundles and the scarves: each has a picture of its own, painted beside the game
    sealed class Vatcloths
    {
        internal sealed class Skin { public Texture2D Picture; public Material Mat; public string Has = "", Comes = ""; public Task<byte[]> Work; public void Destroy() { if (Picture != null) Object.Destroy(Picture); if (Mat != null) Object.Destroy(Mat); } }
        static Shader canvas; static Shader shader => canvas != null ? canvas : canvas = Shader.Find("TerraMir/Canvas"); readonly Skin[] rail = new Skin[Dyebook.RAIL], jobs = new Skin[3]; readonly Mesh[] bundles = new Mesh[Knotdye.FOLDS], open = new Mesh[3]; Mesh hung; readonly Dictionary<string, Texture2D> small = new Dictionary<string, Texture2D>(); float fresh;

        // true: there is something to draw with
        internal static bool Paint(ref Skin s, Knotdye c)
        {
            s ??= new Skin(); string now = c.Saved; if (s.Work != null && s.Work.IsCompleted) { if (s.Work.Status == TaskStatus.RanToCompletion) Lay(s, s.Work.Result); else Debug.LogError("TerraMir: a scarf was not painted: " + s.Work.Exception?.InnerException?.Message); s.Has = s.Comes; s.Work = null; }
            if (s.Work == null && now != s.Has) { s.Comes = now; var copy = Knotdye.From(now); if (s.Picture == null || !Distant.Beside) { Lay(s, copy.Picture(Knotdye.SIZE, true)); s.Has = now; } else s.Work = Task.Run(() => copy.Picture(Knotdye.SIZE, true)); } return s.Picture != null;
        }
        static void Lay(Skin s, byte[] from)
        {
            int n = Knotdye.SIZE; if (s.Picture == null) { s.Picture = new Texture2D(n, n, TextureFormat.RGBA32, true, true) { name = "Scarf", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear, hideFlags = HideFlags.HideAndDontSave }; s.Mat = new Material(shader) { mainTexture = s.Picture, hideFlags = HideFlags.HideAndDontSave }; } s.Picture.SetPixels32(Pixels(from)); s.Picture.Apply(true, false);
        }
        static Color32[] Pixels(byte[] from) { var px = new Color32[from.Length / 4]; for (int k = 0; k < px.Length; k++) px[k] = new Color32(from[k * 4], from[k * 4 + 1], from[k * 4 + 2], from[k * 4 + 3]); return px; }
        // a small picture for a button
        public Texture Small(int fold, int vat) => Small(fold + ";" + vat + "," + (fold == 0 ? 58 : 55));
        public Texture Small(string key)
        {
            if (small.TryGetValue(key, out var t)) return t; var c = Knotdye.From(key) ?? new Knotdye(); if (small.Count > 60) { foreach (var q in small.Values) Object.Destroy(q); small.Clear(); } const int N = 72; t = new Texture2D(N, N, TextureFormat.RGBA32, false) { name = "Fold " + key, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave }; t.SetPixels32(Pixels(c.Picture(N, false))); t.Apply(false, true); small[key] = t; return t;
        }

        internal static Mesh Shaped(string name, List<double> p, List<double> n, List<double> w, List<int> t)
        {
            var pos = new List<Vector3>(); var nor = new List<Vector3>(); var uv = new List<Vector2>(); for (int k = 0; k < p.Count / 3; k++) { pos.Add(new Vector3((float)p[k * 3], (float)p[k * 3 + 1], -(float)p[k * 3 + 2])); nor.Add(new Vector3((float)n[k * 3], (float)n[k * 3 + 1], -(float)n[k * 3 + 2])); uv.Add(new Vector2((float)w[k * 2], (float)w[k * 2 + 1])); }
            for (int k = 0; k < t.Count; k += 3) { int a = t[k + 1]; t[k + 1] = t[k + 2]; t[k + 2] = a; } var m = new Mesh { name = name, hideFlags = HideFlags.HideAndDontSave }; m.SetVertices(pos); m.SetNormals(nor); m.SetUVs(0, uv); m.SetTriangles(t, 0); m.RecalculateBounds(); return m;
        }
        static Mesh Bundle(int fold) { var p = new List<double>(); var n = new List<double>(); var w = new List<double>(); var t = new List<int>(); Knotdye.Bundle(fold, p, n, w, t); return Shaped("Bundle " + fold, p, n, w, t); }
        // a sheet of cloth of N × N pieces, seen from both sides, in Unity's own axes; at(u, v): u to the right, v upwards, 0 to 1
        const float NEARER = 1.55f;      // so much larger the player's own is while it is shown
        const int N = 18; static readonly Vector3[] grid = new Vector3[(N + 1) * (N + 1)], corners = new Vector3[2 * (N + 1) * (N + 1)], normals = new Vector3[2 * (N + 1) * (N + 1)];
        static void Sheet(ref Mesh m, System.Func<float, float, Vector3> at)
        {
            int w = N + 1, n = w * w; for (int j = 0; j < w; j++) for (int i = 0; i < w; i++) grid[j * w + i] = at((float)i / N, (float)j / N); for (int j = 0; j < w; j++) for (int i = 0; i < w; i++) { int k = j * w + i; var a = grid[j * w + Mathf.Min(N, i + 1)] - grid[j * w + Mathf.Max(0, i - 1)]; var b = grid[Mathf.Min(N, j + 1) * w + i] - grid[Mathf.Max(0, j - 1) * w + i]; var q = Vector3.Cross(b, a); q = q.sqrMagnitude < 1e-14f ? Vector3.back : q.normalized; corners[k] = grid[k] + q * .0006f; normals[k] = q; corners[n + k] = grid[k] - q * .0006f; normals[n + k] = -q; }
            if (m == null)
            {
                m = new Mesh { name = "Scarf", hideFlags = HideFlags.HideAndDontSave }; var uv = new Vector2[2 * n]; var t = new int[N * N * 12]; int c = 0; for (int j = 0; j < w; j++) for (int i = 0; i < w; i++) uv[j * w + i] = uv[n + j * w + i] = new Vector2((float)i / N, (float)j / N); for (int j = 0; j < N; j++) for (int i = 0; i < N; i++) { int a = j * w + i, b = a + 1, d = a + w, e = d + 1; foreach (int q in new[] { a, d, b, b, d, e, n + a, n + b, n + d, n + b, n + e, n + d }) t[c++] = q; }
                m.vertices = corners; m.normals = normals; m.uv = uv; m.triangles = t;
            }
            else { m.vertices = corners; m.normals = normals; } m.RecalculateBounds();
        }
        // over the rail and down: a little of it hangs behind
        static Vector3 Hung(float u, float v)
        {
            const float R = (float)Vatyard.HOLDS, LONG = .212f, OVER = .020f; float s = (1 - v) * LONG, x = (u * 2 - 1) * (float)Vatyard.HALF, arc = Mathf.PI * R, y, z; if (s < OVER) { y = s - OVER; z = R; } else if (s < OVER + arc) { float a = (s - OVER) / R; y = Mathf.Sin(a) * R; z = Mathf.Cos(a) * R; } else { y = -(s - OVER - arc); z = -R; } float down = Mathf.Max(0, -y) / LONG; z -= y < 0 && s > OVER ? down * (.007f * Mathf.Sin(u * 11 + 1) + .004f * Mathf.Sin(u * 5 + y * 20)) : 0; return new Vector3(x * (1 - .035f * down), y, z);
        }

        public void Draw(LandView view, Vatlife life, Camera cam)
        {
            if (shader == null || cam == null) return; float glows = Mathf.Lerp(.16f, .09f, (float)EveningView.Eve); if (life.Nth == 0) foreach (var b in life.Fairs)
            {
                var o = Evening.Origin(view.Land, b.I, b.J); if ((LandView.ToWorld(o[0], o[1], o[2]) - cam.transform.position).sqrMagnitude > 900) continue; if (hung == null) Sheet(ref hung, Hung); int waits = -1; if (view.Vats != null) foreach (var l in view.Vats) if (l.At(b) && l.Waits >= 0) waits = l.Waits;
                for (int k = 0; k < Dyebook.RAIL; k++) { if (k == waits || !Paint(ref rail[k], life.Book.Rail(k))) continue; rail[k].Mat.SetVector("_Color", new Vector4(1, glows, 0, 0)); float t = Time.time, sway = 2.6f * Mathf.Sin(t * 1.15f + k * 1.3f) + 1.3f * Mathf.Sin(t * 2.3f + k * 2.1f); if (k == life.Book.Newest && fresh > 0) sway += 16 * fresh * Mathf.Sin(t * 7); Draws.One(hung, Matrix4x4.TRS(LandView.ToWorld(o[0] + Vatyard.PLACES[k], o[1] + Vatyard.RAIL, o[2] + Vatyard.BACK), Quaternion.AngleAxis(sway, Vector3.right), Vector3.one), rail[k].Mat, 0, null, 0, null, ShadowCastingMode.On, true); }
            }
            if (fresh > 0) fresh -= Time.deltaTime * .5f; if (!life.On) return; if (life.Hangs && life.Own.St == "rail" && life.Own.T < .1) fresh = 1; for (int k = 0; k < 3; k++)
            {
                var j = k < 2 ? life.Jobs[k] : life.Own; if (!j.Bundled && !j.Open || k < 2 && life.Nth != 0 && !life.Watched) continue; int at = life.Nth == 0 || k == 2 ? k : k; if (!Paint(ref jobs[at], j.Cloth)) continue; var mat = jobs[at].Mat; mat.SetVector("_Color", new Vector4(1, k == 2 && j.Open ? Mathf.Lerp(glows, .34f, (float)EveningView.Eve) : glows, 0, 0)); life.At(j, out double x, out double y, out double z); var p = LandView.ToWorld(x, y, z); float size = (float)j.Size;
                if (j.Bundled) { int f = j.Cloth.Fold; if (bundles[f] == null) bundles[f] = Bundle(f); float h = (float)Knotdye.High(f) / 2, pop = k == 2 && j.St == "fold" && j.T < .35 && j.Cloth.Dips.Count == 0 ? .8f + .2f * Mathf.Sin((float)j.T / .35f * Mathf.PI * .5f) + .12f * Mathf.Sin((float)j.T / .35f * Mathf.PI) : 1; Draws.One(bundles[f], Matrix4x4.TRS(p + Vector3.up * h, Quaternion.AngleAxis((float)j.Turn * Mathf.Rad2Deg, Vector3.forward), Vector3.one * (size * pop)) * Matrix4x4.Translate(new Vector3(0, -h, 0)), mat, 0, null, 0, null, ShadowCastingMode.On, true); continue; }
                float half = (float)Vatyard.HALF, t = (float)j.T, now = Time.time; if (k < 2) { Sheet(ref open[k], (u, v) => { float s = u * 2 - 1, w = v * 2 - 1; return new Vector3(s * half, w * half - .010f * (1 - s * s) * v, (1 - v) * (.007f * Mathf.Sin(now * 1.7f + s * 3) + .004f * Mathf.Sin(s * 9 + now))); }); Draws.One(open[k], Matrix4x4.TRS(p, Quaternion.AngleAxis((float)life.Yaw(k) * -Mathf.Rad2Deg, Vector3.up), Vector3.one * size), mat, 0, null, 0, null, ShadowCastingMode.On, true); continue; }
                // the player's own opens before the camera, and goes to the rail
                float o1 = j.St == "open" ? Mathf.Clamp01((t - .12f) / 1.0f) : 1, spring = j.St == "open" ? 1 + .10f * Mathf.Sin(o1 * Mathf.PI * 2.4f) * (1 - o1) : 1, to = j.St == "hang" ? Mathf.SmoothStep(0, 1, t / (float)Vatlife.HANGS) : 0, wide = Mathf.SmoothStep(.16f, 1, o1) * spring * (j.St == "gift" ? Mathf.Lerp(NEARER, 1, Mathf.Clamp01(t * 2)) : j.St == "give" ? Mathf.Lerp(1, .42f, t / (float)Vatlife.FLIGHT) : Mathf.Lerp(NEARER, 1, to)); Sheet(ref open[2], (u, v) =>
                {
                    float s = u * 2 - 1, w = v * 2 - 1, r = Mathf.Sqrt(s * s + w * w), a = (1 - o1) * 2.2f * (1.2f - r * .5f), c = Mathf.Cos(a), d = Mathf.Sin(a), x1 = (s * c - w * d) * half * wide, y1 = (s * d + w * c) * half * wide; return new Vector3(x1, y1, ((.009f + .030f * (1 - o1)) * Mathf.Sin(s * 4.1f + now * 2.1f + w * 1.7f) + .004f * Mathf.Sin(s * 9.3f - now * 1.3f + w * 2.3f)) * (.4f + .6f * r) + .05f * (1 - o1) * (r - .7f));
                });
                var faces = Quaternion.LookRotation(cam.transform.forward, Vector3.up); Draws.One(open[2], Matrix4x4.TRS(p, Quaternion.Slerp(faces, Quaternion.identity, to) * (j.St == "give" ? Quaternion.AngleAxis(300 * Mathf.SmoothStep(0, 1, t / (float)Vatlife.FLIGHT), Vector3.forward) : Quaternion.identity), Vector3.one), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            }
        }
        public void Destroy() { foreach (var s in rail) s?.Destroy(); foreach (var s in jobs) s?.Destroy(); foreach (var m in bundles) if (m != null) Object.Destroy(m); foreach (var m in open) if (m != null) Object.Destroy(m); if (hung != null) Object.Destroy(hung); foreach (var t in small.Values) Object.Destroy(t); small.Clear(); }
    }

    public sealed partial class EarthTool
    {
        public const string SCARVES = "TerraMir.Scarves"; bool vatHeld; Vector2 vatAt; float vatMoved, vatBegan; int vatTouched = -1; string vatShow = "";

        // the fair nearest to what the player looks at
        void PlayVats(Building at)
        {
            if (at == null) { float least = 1e9f; foreach (var b in View.Sites.List) { if (b.T != Vatyard.KIND || YardOf(b) == null || View.Lands.Hidden(View.Land.Idx(b.I, b.J))) continue; float d = Vector2.Distance(new Vector2(b.I + 1, b.J + 1), new Vector2(Rig.tx, Rig.tz)); if (d < least) { least = d; at = b; } } } if (at == null) { Toast("Нужна готовая ярмарка ткачей", false, 3); return; } SeeYard(at);
        }
        void SeeVats(Vatview y) { vatHeld = false; vatTouched = -1; vatShow = ""; vatBegan = Time.unscaledTime; Played(Amusements.Do.Scarf); y.Sight = Vatview.VATS; y.Life.Hung += VatHung; y.Life.Gave += VatGiven; }
        void LeaveVats() { if (!(yard is Vatview y)) return; y.Life.Quit(); y.Life.Hung -= VatHung; y.Life.Gave -= VatGiven; vatHeld = false; Rig.Scope = null; }
        void VatHung(Knotdye c, bool first) { PlayerPrefs.SetString(SCARVES, View.Vats[0].Book.Saved); PlayerPrefs.Save(); yardNext = 0; if (!first) return; SoundView.Now?.Sounds.Done(); Toast("Новый узор: " + c.Name.ToLowerInvariant(), false, 3.5f); }

        // step U1253: somebody wears it from now on
        void VatGiven(Gathering.Actor a, Knotdye c, bool first)
        {
            bool kid = a.H != null; int k = kid ? a.H.K : View.Folk.People.IndexOf(a.F); if (k < 0) return; Wardrobe.Tie(k, kid, c.Saved); View.Lives?.Scarved(k, kid, c); PlayerPrefs.SetString(SCARVES, View.Vats[0].Book.Saved); PlayerPrefs.Save(); View.SaveNow(); yardNext = 0; Toast((kid ? Doings.KidName(k) : Folk.Name(k)) + " носит ваш платок: " + c.Name.ToLowerInvariant(), false, 3.5f);
        }
        // who may be given the scarf: their names over them; a touch on one of them
        bool Vatgifts(Vatlife life, float u)
        {
            CardStyles(u); var e = Event.current; Gathering.Actor near = null; float least = 78 * u; foreach (var a in life.Actors)
            {
                if (!life.Takes2(a)) continue; var n = life.Neck(a); float tall = a.H != null ? .6f : 1; Vector2 head = Ringpoint(n[0], n[1] + .19 * tall, n[2]), chest = Ringpoint(n[0], n[1] + .02 * tall, n[2]); if (e.type == EventType.Repaint) { float bob = 2 * Mathf.Sin(Time.unscaledTime * 3 + a.K) * u; Grovetag(head - new Vector2(0, 13 * u - bob), a.H != null ? Doings.KidName(a.H.K) : Folk.Name(View.Folk.People.IndexOf(a.F)), u); }
                float d = Mathf.Min((e.mousePosition - head).magnitude, (e.mousePosition - chest).magnitude); if (d < least) { least = d; near = a; }
            }
            if (e.type != EventType.MouseDown) return false; foreach (var r in drawn) if (r.Contains(e.mousePosition)) return false; e.Use(); if (near == null || !life.Give(near)) return false; yardNext = 0; return true;
        }

        // the ways to fold, the keys, the finger. True: something was pressed
        bool DrawVats(float u, float right, float bottom, float w, float s)
        {
            var life = ((Vatview)yard).Life; var j = life.Own; bool plays = life.Mine && yard.Sight == Vatview.VATS; if (Event.current.type == EventType.Layout) { string now = j.St + j.Cloth.Dips.Count + j.Cloth.Fold + life.Ready; if (now != vatShow) { vatShow = now; yardNext = 0; } if (plays) Rig.Scope ??= NOTURN; else if (Rig.Scope == NOTURN) Rig.Scope = null; if (!plays && vatHeld) { vatHeld = false; life.Drop1(); } }
            var key = new Rect(right - w, bottom - 2 * s - 8 * u, w, s); if (life.Hosted && plays && life.Shown) { if (j.St == "show" && Key(key, "rise", "Повесить", true)) { life.Hang(); YardStep(Vatview.RAIL); return true; } if (j.St == "show" && Key(new Rect(key.x, key.y - s - 8 * u, w, s), "gift", "Подарить")) { life.Offer(); yardNext = 0; return true; } }
            else if (life.Hosted && life.Offers && plays) { if (Key(key, "prev", "Назад")) { life.Keeps(); yardNext = 0; return true; } if (Vatgifts(life, u)) return true; }
            else if (life.Hosted && (!life.Mine || (life.Hangs && j.St == "rail" || j.St == "given" && j.T > 1))) { if (Key(key, life.Mine ? "again" : "cloth", life.Mine ? "Ещё платок" : "Покрасить", true)) { life.Play(); YardStep(Vatview.VATS); yardNext = 0; SoundView.Now?.Sounds.Tap(); return true; } }
            else if (plays && j.Cloth.Dips.Count > 0 && !life.Hangs && !life.Gives) { if (Key(key, "cloth", "Развернуть", true, life.Ready)) { life.Unfold(); vatHeld = false; yardNext = 0; return true; } }
            else if (plays && life.Folds && Folding(life, new Rect(right - w, bottom - s - 8 * u, w, 0), u)) return true;
            if (plays && !life.Shown && !life.Gives) Vathand(life, u); float since = Time.unscaledTime - vatBegan; if (since < UNVEILS && Event.current.type == EventType.Repaint) { var was = GUI.color; Veil(1 - since / UNVEILS); GUI.color = was; } return false;
        }
        // six pictures, what becomes of each fold; they stand over `under`
        bool Folding(Vatlife life, Rect under, float u)
        {
            float pad = 7 * u, gap = 5 * u, cell = (under.width - 2 * pad - 2 * gap) / 3, high = 2 * cell + gap + 2 * pad; var bar = new Rect(under.x, under.y - high, under.width, high); drawn.Add(bar); IslandUI.Lay(bar, box); for (int k = 0; k < Knotdye.FOLDS; k++)
            {
                var at = new Rect(bar.x + pad + k % 3 * (cell + gap), bar.y + pad + k / 3 * (cell + gap), cell, cell); bool on = k == life.Own.Cloth.Fold; if (GUI.Button(at, new GUIContent("", Knotdye.FOLDNAMES[k]), on ? btnOn : btn)) { life.Fold(k); yardNext = 0; SoundView.Now?.Sounds.Tap(); return true; } float e = (on ? 4.5f : 5.5f) * u; GUI.DrawTexture(new Rect(at.x + e, at.y + e, cell - 2 * e, cell - 2 * e), View.Vatcloths.Small(k, on ? 0 : 1), ScaleMode.ScaleToFit, true);
            }
            return false;
        }
        // the finger's point on the plane a little over the vats
        bool Vatpoint(Vector2 at, float u, float lift, out double x, out double z)
        {
            x = z = 0; var o = Evening.Origin(View.Land, yard.At.I, yard.At.J); var ray = cam.ScreenPointToRay(new Vector3(at.x, Screen.height - at.y + lift * u, 0)); if (Mathf.Abs(ray.direction.y) < 1e-4f) return false; double t = (o[1] + Vatyard.RIM - ray.origin.y) / ray.direction.y; if (t <= 0) return false; var p = ray.origin + ray.direction * (float)t; x = p.x - o[0]; z = -p.z - o[2]; return true;
        }
        void Vathand(Vatlife life, float u)
        {
            var e = Event.current; if (e.type == EventType.MouseDown && !vatHeld) { foreach (var r in drawn) if (r.Contains(e.mousePosition)) return; e.Use(); if (!life.Takes1) return; vatAt = e.mousePosition; vatMoved = 0; vatHeld = true; vatTouched = Vatpoint(vatAt, u, 0, out double tx, out double tz) ? Vatyard.Over(tx, tz, .16) : -1; if (vatTouched < 0) Vatcarry(life, u); return; }
            if (!vatHeld) return; if (e.type == EventType.MouseDrag) { vatMoved += (e.mousePosition - vatAt).magnitude; vatAt = e.mousePosition; if (vatTouched >= 0 && vatMoved > 14 * u) vatTouched = -1; e.Use(); } else if (e.type == EventType.MouseUp || e.rawType == EventType.MouseUp) { vatHeld = false; if (vatTouched >= 0) { if (life.Full) Toast("Ткань уже напиталась. Разверните её", false, 2.5f); else life.Dips(vatTouched); } life.Drop1(); vatTouched = -1; yardNext = 0; return; }
            if (e.type == EventType.Repaint && vatTouched < 0) Vatcarry(life, u);
        }
        void Vatcarry(Vatlife life, float u) { if (Vatpoint(vatAt, u, 26, out double x, out double z)) life.Hold(x, z); }
    }
}
