// What the views draw goes through here (step U642), so that the notebook of sightings can see it: on the frames it looks
// (Watching), the places of the meshes it wants are handed to Core/Notebook. On all others this is Graphics alone.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using TerraMir.Core;

namespace TerraMir
{
    public static partial class Draws
    {
        public static Notebook Book { get; private set; }
        public static bool Watching;
        public static SightTouch Touch;                        // step U721: looks for what is under the finger, or goes with it; null on all other frames
        public static FlameView Flames;                       // step U724: draws the flames in place of their meshes, or null
        public static SmokeView Puffs;                       // step U725: the same for smoke, steam, dust, ink and spray (Core/Hazes.cs)
        public static DropletView Drops;                     // step U729: the same for drops of water and glints (Core/Droplets.cs)
        public static RippleView Ripples;                     // step U742: the same for the rings on the water (Core/WaterRings.cs)
        public static Material Rock;                           // step U755: the hewn rocks of the scenes (Core/Outcrops) are of the same stone as the boulders, or null
        static readonly Dictionary<Mesh, bool> hewn = new Dictionary<Mesh, bool>();
        static Material Of(Mesh mesh, Material mat)
        {
            if (mesh == null) return mat; if (Rock != null) { if (!hewn.TryGetValue(mesh, out bool one)) { string n = mesh.name; hewn[mesh] = one = n.StartsWith(FROM[0], System.StringComparison.Ordinal) && Outcrops.Hewn(n.Substring(FROM[0].Length)); } if (one) return Rock; }
            if (!fine || mat == null) return mat; if (!sheets.TryGetValue(mesh, out bool open)) { string n = mesh.name; sheets[mesh] = open = n.StartsWith(FROM[0], System.StringComparison.Ordinal) && Undersides.Seen(n.Substring(FROM[0].Length)); } return open ? Both(mat) : mat;
        }
        // step U1181: from close by feathers, locks of hair and blades of grass are drawn from both sides (Core/Undersides)
        static bool fine; static readonly Dictionary<Mesh, bool> sheets = new Dictionary<Mesh, bool>(); static readonly Dictionary<Material, Material> both = new Dictionary<Material, Material>(); static readonly int CullId = Shader.PropertyToID("_Cull");
        static Material Both(Material mat)
        {
            if (both.TryGetValue(mat, out var t) && (t == null || t.shader != null)) { if (t == null) return mat; if (t.shader.name != "TerraMir/Smooth") { t.CopyPropertiesFromMaterial(mat); t.SetFloat(CullId, 0); } return t; }
            string n = mat.shader.name; both[mat] = t = n == "TerraMir/Smooth" || n == "TerraMir/SmoothTint" ? new Material(mat) { name = mat.name + " both sides", hideFlags = HideFlags.HideAndDontSave } : null; if (t != null) t.SetFloat(CullId, 0); return t != null ? t : mat;
        }
        static readonly string[] FROM = { "Building ", "Site " };   // what BuildingView.ToMesh and SiteView.Flat put before a mesh's name
        static readonly Dictionary<Mesh, List<int>> wanted = new Dictionary<Mesh, List<int>>();

        public static void Tell(Notebook book) { Book = book; Watching = false; Touch = null; wanted.Clear(); hewn.Clear(); winged.Clear(); shapes.Clear(); if (book == null) { Around = null; opened.Clear(); } foreach (var t in thin.Values) if (t != null) Object.Destroy(t); thin.Clear(); foreach (var t in both.Values) if (t != null) Object.Destroy(t); both.Clear(); sheets.Clear(); Distant.Forget(); Gaits.Forget(); Carpets.Clear(); }

        // step U864: what is remembered of meshes that are gone (grass made anew, painted walls, pictures) is let go once a minute, and their coarse copies with it (PaceView)
        static readonly List<Mesh> gone = new List<Mesh>();
        internal static void Sweep<T>(Dictionary<Mesh, T> of) { gone.Clear(); foreach (var m in of.Keys) if (m == null) gone.Add(m); foreach (var m in gone) of.Remove(m); gone.Clear(); }
        public static void Sweep()
        {
            Sweep(wanted); Sweep(shady); Sweep(hewn); Sweep(winged); Sweep(shapes); Prune(); Distant.Sweep(); Gaits.Forget();
            if (Flames != null) Flames.Sweep(); if (Puffs != null) Puffs.Sweep(); if (Drops != null) Drops.Sweep(); if (Ripples != null) Ripples.Sweep();
        }

        // the entries the mesh is drawn for that are not noted yet, or null
        static List<int> Wanted(Mesh mesh)
        {
            var l = Entries(mesh);
            return l != null && Book.Wanted(l) ? l : null;
        }

        static List<int> Entries(Mesh mesh)
        {
            if (Book == null || mesh == null) return null;
            if (!wanted.TryGetValue(mesh, out var l))
            {
                string n = mesh.name;
                foreach (var f in FROM) if (n.StartsWith(f, System.StringComparison.Ordinal)) { l = Book.Of(n.Substring(f.Length)); break; }
                wanted[mesh] = l;
            }
            return l;
        }

        static void Ask(List<int> l, Mesh mesh, in Matrix4x4 m)
        {
            float size2 = m.m00 * m.m00 + m.m10 * m.m10 + m.m20 * m.m20; if (size2 < 1e-4f || size2 < .04f && mesh.bounds.size.sqrMagnitude > .06f) return;      // step U1178: a horse that is only just coming up or going is not there to walk beside
            var b = mesh.bounds; double size = b.size.magnitude * Mathf.Sqrt(size2), turn = System.Math.Atan2(-m.m02, m.m22); if (size > Album.HUGE) { Touch.Thing(l, m.m03, m.m13, -m.m23, 0, turn); return; }      // step U877: every animal's model looks along −z
            var c = m.MultiplyPoint3x4(b.center); Touch.Thing(l, c.x, c.y, -c.z, size, turn);
        }

        static bool Look(List<int> l, Mesh mesh, in Matrix4x4 m)
        {
            float size2 = m.m00 * m.m00 + m.m10 * m.m10 + m.m20 * m.m20;
            if (Book.Bare != null) { var b = mesh.bounds; var c = m.MultiplyPoint3x4(b.center); Book.Middle(c.x, c.y, -c.z, b.size.magnitude * Mathf.Sqrt(size2), System.Math.Atan2(-m.m02, m.m22)); }   // step U715: where to point the album's camera
            return Book.Look(l, m.m03, m.m13, -m.m23, size2);
        }

        static void Note(Mesh mesh, Matrix4x4[] at, int n)
        {
            var l = Wanted(mesh);
            if (l == null) return;
            for (int k = 0; k < n && k < Notebook.LOOK; k++) if (Look(l, mesh, at[k])) return;
        }

        // step U890 (Core/Bystanders): the animals drawn this frame stand where they are drawn, and those that can go round them. A body is as long and as thick as the model, along its longer side
        public static Bystanders Around;                        // set with the notebook, which knows which models are animals; null in the world of the page's tests
        public static Spreads Spread;                          // step U899: what lies on the grass; set by Runtime/LawnView
        struct Shape { public Vector3 Mid, Along; public float Half, Thick; public bool Flat, Round, Lies, Thing; }
        static readonly Dictionary<Mesh, Shape?> shapes = new Dictionary<Mesh, Shape?>();
        static bool Stands(Mesh mesh, out Shape shape)
        {
            shape = default; if (mesh == null || Forge.Sleeps(mesh)) return false; if (shapes.TryGetValue(mesh, out var known)) { if (known == null) return false; shape = known.Value; return true; }
            string n = mesh.name; foreach (var f in FROM) if (n.StartsWith(f, System.StringComparison.Ordinal)) { n = n.Substring(f.Length); break; }
            if (Spreads.Is(n, out bool round)) { var f = mesh.bounds; bool along = f.size.x > f.size.z; shape = new Shape { Flat = true, Lies = Spreads.Lies(n), Round = round, Mid = f.center, Along = along ? Vector3.right : Vector3.forward, Half = Mathf.Max(f.extents.x, f.extents.z), Thick = Mathf.Min(f.extents.x, f.extents.z) }; shapes[mesh] = shape; return true; }
            if (Spreads.Hearth(n)) { var f = mesh.bounds; float reach = Mathf.Max(f.extents.x, f.extents.z); shape = new Shape { Flat = true, Round = true, Thing = Bystanders.Laid(n), Mid = new Vector3(f.center.x, 0, f.center.z), Along = Vector3.forward, Half = reach * (float)Spreads.PAST, Thick = reach * (float)Spreads.PAST }; shapes[mesh] = shape; return true; }      // step U1174
            bool thing = Bystanders.Laid(n), animal = thing || n.EndsWith("_body", System.StringComparison.Ordinal); if (!animal) { var l = Book.Of(n); if (l != null) foreach (int k in l) animal |= Calls.Has(Book.List[k].k); }
            if (!animal || Bystanders.Told(n)) { shapes[mesh] = null; return false; } var b = mesh.bounds; bool wide = b.size.x > b.size.z; float thick = Mathf.Min(b.size.x, b.size.z);
            shape = new Shape { Mid = b.center, Along = wide ? Vector3.right : Vector3.forward, Half = (Mathf.Max(b.size.x, b.size.z) - thick) / 2, Thick = thick, Thing = thing }; shapes[mesh] = shape; return true;
        }
        const float LOW = .25f, SMALL = .05f;                   // higher over the ground it flies, sits in a tree or on a roof; thinner than SMALL nobody goes round it
        static void Stand(in Shape s, in Matrix4x4 m)
        {
            if (s.Flat)
            {
                Vector3 a = m.MultiplyVector(s.Along), b = m.MultiplyVector(new Vector3(s.Along.z, 0, s.Along.x)), o = m.MultiplyPoint3x4(s.Mid); float l = a.magnitude; if (l < 1e-4f || Ground != null && System.Math.Abs(o.y - Ground(o.x, -o.z)) > LOW) return;
                if (Spread != null) Spread.Tell(o.x, o.y, -o.z, a.x / l, -a.z / l, s.Half * l, s.Thick * b.magnitude, s.Round); if (s.Thing) Around.Tell(null, o.x, Ground != null ? Ground(o.x, -o.z) : o.y, -o.z, 0, 1, 0, s.Half * l * 2 / (float)Spreads.PAST, thing: true); return;
            }
            var way = m.MultiplyVector(s.Along); float size = way.magnitude, flat = Mathf.Sqrt(way.x * way.x + way.z * way.z); if (s.Thick * size < SMALL || flat < size * .7f) return;
            var at = m.MultiplyPoint3x4(s.Mid); double y = m.m13; if (s.Thing && Ground != null) { double floor = Ground(at.x, -at.z); if (y - floor < LOW + .05) y = floor; }      // step U1143: a log lies on its trestle
            if (Ground != null && System.Math.Abs(y - System.Math.Max(LandShape.WATER, Ground(at.x, -at.z))) > LOW) return;
            Around.Tell(null, at.x, y, -at.z, way.x / flat, -way.z / flat, s.Half * size, s.Thick * size, thing: s.Thing);
        }

        // step U743: what is drawn in another way still stands at these places for the notebook and the finger
        public static void Seen(Mesh mesh, Matrix4x4[] at, int n)
        {
            if (Watching) Note(mesh, at, n); if (Around != null && Stands(mesh, out var b)) for (int k = 0; k < n; k++) Stand(b, at[k]);
            if (Touch != null) { var l = Entries(mesh); if (Touch.Cares(l)) for (int k = 0; k < n; k++) Ask(l, mesh, at[k]); }
        }

        // step U769 (Core/InSight): only what is in the picture, or throws its shadow there, goes to the graphics card
        public static bool Sparing = true;                      // false: everything, for a picture before and after
        public static Transform Sun;
        static readonly InSight eye = new InSight(); static int looked = -1; static bool all; static readonly Matrix4x4[] kept = new Matrix4x4[1023];
        // step U1173: in the frame in which the notebook takes a photograph what its lens sees is drawn too, and as fine as that lens needs it. Before, everything there is on the land was drawn in that frame: over five
        // million triangles, and every model nobody had ever seen was shaped for it, so the game stuck each time something was noted. urgent: a part of what was asked about last is in that lens
        static readonly InSight lens = new InSight(); static bool two, urgent;
        static void Lensed()
        {
            two = !all && Forge.Lens; if (!two) return; var c = AlbumView.Now.Lens; var t = c.transform; Vector3 p = t.position, f = t.forward, r = t.right, u = t.up; double up = System.Math.Tan(c.fieldOfView * .5 * System.Math.PI / 180); lens.Set(p.x, p.y, p.z, f.x, f.y, f.z, r.x, r.y, r.z, u.x, u.y, u.z, up, up, c.farClipPlane);
            var s = Sun != null ? Sun.forward : new Vector3(-.44f, -.83f, -.33f); lens.Sun(s.x, s.y, s.z); lens.Reach = QualitySettings.shadowDistance; lens.Most = 2 / InSight.GRAIN * Coarse.Cube / AlbumView.SIZE;
        }
        // whether a sleeping model has to be there at once and not a moment later
        public static bool Pressing => Forge.Lens && (!two || urgent);
        static void Aim()
        {
            looked = Time.frameCount; close = false; var cam = Camera.main; all = !Sparing || cam == null; Lensed(); left = 0; if (cam == null) return; var t = cam.transform; Vector3 p = t.position, f = t.forward; aimedAt = p; aimed = f; Between(p, f); if (all) return; Vector3 r = t.right, u = t.up; double up = System.Math.Tan(cam.fieldOfView * .5 * System.Math.PI / 180);
            eye.Set(p.x, p.y, p.z, f.x, f.y, f.z, r.x, r.y, r.z, u.x, u.y, u.z, up, up * cam.aspect, cam.farClipPlane); var s = Sun != null ? Sun.forward : new Vector3(-.44f, -.83f, -.33f); eye.Sun(s.x, s.y, s.z); eye.Reach = QualitySettings.shadowDistance; eye.Most = 2 / InSight.GRAIN * Coarse.Cube / Screen.height;
        }
        // step U964: the views draw first and the camera moves after them. When it has turned far or gone elsewhere in one step, what was left out is asked for once more, so that no house is missing in that frame
        struct Later { public Mesh Mesh; public Matrix4x4 At; public Material Mat; public int Layer, Part; public ShadowCastingMode Cast; public bool Receive; }
        static readonly Later[] later = new Later[1024]; static int left; static Vector3 aimedAt, aimed; public static int Late { get; private set; }
        public static void Rest()
        {
            int n = left; var cam = Camera.main; if (n > 0 && looked == Time.frameCount && cam != null && (cam.transform.position != aimedAt || cam.transform.forward != aimed))
            {
                Aim(); for (int k = 0; k < n; k++)
                {
                    ref var l = ref later[k]; if (l.Mesh == null) continue; var b = l.Mesh.bounds; float round = b.extents.magnitude; if (!all && !Seen(l.At, b.center, round, l.Cast != ShadowCastingMode.Off) || Forge.Sleeps(l.Mesh) && !Forge.Up(l.Mesh)) continue;
                    Late++; Graphics.DrawMesh(all ? l.Mesh : Distant.Of(l.Mesh, Points(l.At, b)), l.At, l.Mat, l.Layer, null, l.Part, null, l.Cast, l.Receive);
                }
            }
            left = 0;
        }
        // step U1197: beasts walk through the page's houses, and nobody saw it. Where one looks into a room, none of them is drawn that would be in it
        public static bool Wild; static readonly List<Pads.Cellar> opened = new List<Pads.Cellar>();
        public static void Open(Pads.Cellar room, bool on) { if (room == null) return; opened.Remove(room); if (on) opened.Add(room); }
        static bool Indoors(in Matrix4x4 m) { if (Wild) foreach (var r in opened) if (r.Keeps(m.m03, m.m13, -m.m23)) return true; return false; }
        static bool Seen(in Matrix4x4 m, in Vector3 mid, float round, bool shadow)
        {
            if (Wild && opened.Count > 0 && Indoors(m)) return false;
            float a = m.m00 * m.m00 + m.m10 * m.m10 + m.m20 * m.m20, b = m.m01 * m.m01 + m.m11 * m.m11 + m.m21 * m.m21, c = m.m02 * m.m02 + m.m12 * m.m12 + m.m22 * m.m22, big = Mathf.Max(a, Mathf.Max(b, c)); if (big < 1e-8f) return false;
            double x = m.m00 * mid.x + m.m01 * mid.y + m.m02 * mid.z + m.m03, y = m.m10 * mid.x + m.m11 * mid.y + m.m12 * mid.z + m.m13, z = m.m20 * mid.x + m.m21 * mid.y + m.m22 * mid.z + m.m23, large = round * Mathf.Sqrt(big);
            if (two && lens.Sees(x, y, z, large, shadow)) return urgent = true; return eye.Sees(x, y, z, large, shadow);
        }
        // step U825 (Core/Passing): a flier between the camera and the place it looks at is drawn with a material that is see-through near the camera
        public static System.Func<double, double, double> Ground;      // how high the land is at a place of the page, or null
        static readonly Dictionary<Mesh, bool> winged = new Dictionary<Mesh, bool>(); static readonly Dictionary<Material, Material> thin = new Dictionary<Material, Material>(); static readonly int PassingId = Shader.PropertyToID("_Passing");
        static bool close; static Vector3 from, along; static float near; public static float Beside;      // step U875: how far the companion of a walk is, 0: no walk
        public static Vector4 Sight; static readonly int SightId = Shader.PropertyToID("_PassingSight"); static Vector3 toward; static float upTo;      // step U1005: the companion's middle and how wide the sight on them is, 0: none
        static void Between(Vector3 p, Vector3 f)
        {
            double way = Ground == null ? 0 : Beside > 0 ? Beside : Passing.Way(p.y, f.y); close = way > 0 && way < Passing.FAR; fine = two || way > 0 && way < Undersides.NEAR; if (!close) return; from = p; along = f; near = (float)(way * Passing.WHOLE);
            var q = Passing.Plane(p.x, p.y, p.z, f.x, f.y, f.z, way); Shader.SetGlobalVector(PassingId, new Vector4((float)q[0], (float)q[1], (float)q[2], (float)q[3]));
            if (Beside <= 0) Sight = Vector4.zero; Shader.SetGlobalVector(SightId, Sight); toward = new Vector3(Sight.x, Sight.y, Sight.z) - p; upTo = toward.magnitude; if (upTo > 1e-4f) toward /= upTo;
        }
        static bool Passes(in Matrix4x4 m, in Vector3 mid, float round)
        {
            float x = m.m00 * mid.x + m.m01 * mid.y + m.m02 * mid.z + m.m03 - from.x, y = m.m10 * mid.x + m.m11 * mid.y + m.m12 * mid.z + m.m13 - from.y, z = m.m20 * mid.x + m.m21 * mid.y + m.m22 * mid.z + m.m23 - from.z;
            float a = m.m00 * m.m00 + m.m10 * m.m10 + m.m20 * m.m20; float deep = x * along.x + y * along.y + z * along.z; round *= Mathf.Sqrt(a); if (Sight.w > 0) { float on = x * toward.x + y * toward.y + z * toward.z, sx = x - toward.x * on, sy = y - toward.y * on, sz = z - toward.z * on; if (Passing.Hides(upTo, on, Mathf.Sqrt(sx * sx + sy * sy + sz * sz), round, Sight.w, Clear)) return true; } if (deep - round > near || deep + round < 0) return false; return Beside > 0 || Passing.Flies(m.m13, Ground(m.m03, -m.m23));      // step U894: on a walk whoever stands there as well
        }
        public static object Mate;                               // step U1093: with whom the walk is, a resident or a child: nothing of them ever goes out of the picture, however near they come
        // step U894: at which part of the way from the camera to the companion of a walk somebody is; no walk: far
        public static float Part(in Vector3 at) => Beside <= 0 || !close ? 9 : Vector3.Dot(at - from, along) / Beside;
        static bool Winged(Mesh mesh) { if (!winged.TryGetValue(mesh, out bool one)) { string n = mesh.name; winged[mesh] = one = n.StartsWith(FROM[0], System.StringComparison.Ordinal) && Passing.Meant(n.Substring(FROM[0].Length)); } return one; }
        const int LAST = 3050;                                  // after the water, the smoke and the light
        // step U1005: what is drawn now belongs to a scene without a resident: the companion of a walk holds nothing of it, so it may be seen through right up to them
        public static bool Alien; static readonly Dictionary<Material, Material> thinner = new Dictionary<Material, Material>(); static readonly int ClearId = Shader.PropertyToID("_Clear"); static float Clear => (float)(Alien ? Passing.CLOSE : Passing.CLEAR);
        static Material Thin(Material mat)
        {
            var thin = Alien ? thinner : Draws.thin; if (thin.TryGetValue(mat, out var t) && (t == null || t.shader != null)) { if (t != null) { t.CopyPropertiesFromMaterial(mat); t.renderQueue = LAST; t.SetFloat(ClearId, Clear); } return t != null ? t : mat; }
            string n = mat.shader.name; var s = n == "TerraMir/Smooth" || n == "TerraMir/SmoothTint" ? Shader.Find(n + "Passing") : null; thin[mat] = t = s == null ? null : new Material(mat) { shader = s, name = mat.name + " passing", hideFlags = HideFlags.HideAndDontSave, renderQueue = LAST }; if (t != null) t.SetFloat(ClearId, Clear); return t != null ? t : mat;
        }
        static Material Near(Mesh mesh, Material mat, Matrix4x4[] at, int n, in Vector3 mid, float round)
        {
            if (!close || mat == null || !Winged(mesh)) return mat; for (int k = 0; k < n; k++) if (Passes(at[k], mid, round)) return Thin(mat); return mat;
        }
        static Material Near(Mesh mesh, Material mat, Matrix4x4[] at, int n) { if (!close || mesh == null) return mat; var b = mesh.bounds; return Near(mesh, mat, at, n, b.center, b.extents.magnitude); }
        static Material Near(Mesh mesh, Material mat, List<Matrix4x4> at)
        {
            if (!close || mesh == null || mat == null || !Winged(mesh)) return mat; var b = mesh.bounds; Vector3 mid = b.center; float round = b.extents.magnitude; for (int k = 0; k < at.Count; k++) if (Passes(at[k], mid, round)) return Thin(mat); return mat;
        }

        // step U796: how many points long it is in the picture
        static float Points(in Matrix4x4 m, in Vector3 mid, float round)
        {
            float a = m.m00 * m.m00 + m.m10 * m.m10 + m.m20 * m.m20, b = m.m01 * m.m01 + m.m11 * m.m11 + m.m21 * m.m21, c = m.m02 * m.m02 + m.m12 * m.m12 + m.m22 * m.m22;
            double x = m.m00 * mid.x + m.m01 * mid.y + m.m02 * mid.z + m.m03, y = m.m10 * mid.x + m.m11 * mid.y + m.m12 * mid.z + m.m13, z = m.m20 * mid.x + m.m21 * mid.y + m.m22 * mid.z + m.m23, large = round * Mathf.Sqrt(Mathf.Max(a, Mathf.Max(b, c))), points = eye.Large(x, y, z, large) * Screen.height;
            return (float)(two ? System.Math.Max(points, lens.Large(x, y, z, large) * AlbumView.SIZE) : points);
        }
        // step U1151: the same for a house, whose ball reaches into the picture long before it does itself
        static float Points(in Matrix4x4 m, in Bounds b)
        {
            Vector3 c = m.MultiplyPoint3x4(b.center), h = b.extents; float round = h.magnitude; if (two || eye.Holds(c.x, c.y, c.z, Mathf.Abs(m.m00) * h.x + Mathf.Abs(m.m01) * h.y + Mathf.Abs(m.m02) * h.z, Mathf.Abs(m.m10) * h.x + Mathf.Abs(m.m11) * h.y + Mathf.Abs(m.m12) * h.z, Mathf.Abs(m.m20) * h.x + Mathf.Abs(m.m21) * h.y + Mathf.Abs(m.m22) * h.z)) return Points(m, b.center, round);
            float size = Mathf.Max(m.MultiplyVector(Vector3.right).magnitude, Mathf.Max(m.MultiplyVector(Vector3.up).magnitude, m.MultiplyVector(Vector3.forward).magnitude)); return (float)eye.Shade(c.x, c.y, c.z, round * size) * Screen.height;
        }
        // these places, each with the copy of the mesh that is fine enough for it (Runtime/Distant); without props only
        static readonly int GROUPS = Coarse.CELLS.Length + 1; const int WORTH = 800;                      // the model and its copies; so many triangles must be saved to be worth a call of their own
        static readonly Matrix4x4[][] shelf = new Matrix4x4[GROUPS][]; static readonly int[] held = new int[GROUPS];
        static void Sorted(Mesh mesh, int part, Material mat, Matrix4x4[] at, int n, in Vector3 mid, float round, ShadowCastingMode cast, bool receive)
        {
            float least = float.MaxValue; for (int i = 0; i < n; i++) least = Mathf.Min(least, Points(at[i], mid, round)); var c = Distant.Find(mesh, Coarse.Level(least)); if (c == null) { Graphics.DrawMeshInstanced(mesh, part, mat, at, n, null, cast, receive); return; }
            for (int k = 0; k < GROUPS; k++) { held[k] = 0; if (shelf[k] == null) shelf[k] = new Matrix4x4[1023]; } for (int i = 0; i < n; i++) { int k = c.Real(Coarse.Level(Points(at[i], mid, round))) + 1; shelf[k][held[k]++] = at[i]; }
            int fine = -1; for (int k = 0; k < GROUPS; k++)
            {
                if (held[k] == 0) continue; if (fine >= 0 && held[k] * (c.Triangles(fine - 1) - c.Triangles(k - 1)) < WORTH) { System.Array.Copy(shelf[k], 0, shelf[fine], held[fine], held[k]); held[fine] += held[k]; held[k] = 0; } else fine = k;
            }
            for (int k = 0; k < GROUPS; k++) if (held[k] > 0) Graphics.DrawMeshInstanced(c.At(k - 1), part, mat, shelf[k], held[k], null, cast, receive);
        }

        // step U874 (Core/Answer, Runtime/AnswerView): whatever stands at the touched place moves for a second. The places given are left as they are
        static bool stirs; static Vector3 stirAt; static float stirR; static Matrix4x4 stir; static readonly Matrix4x4[] stirred = new Matrix4x4[1023]; static readonly List<Matrix4x4> stirredToo = new List<Matrix4x4>();
        public static void Stir(Answer a)
        {
            stirs = a != null; if (!stirs) return; stirAt = LandView.ToWorld(a.X, a.Y, a.Z); stirR = Mathf.Clamp((float)a.Size * .5f, .12f, .6f); var cam = Camera.main; var over = cam != null ? cam.transform.forward : Vector3.forward; over.y = 0;
            stir = Matrix4x4.Translate(stirAt + new Vector3(0, (float)a.Lift, 0)) * Matrix4x4.TRS(Vector3.zero, Quaternion.AngleAxis((float)a.Lean * Mathf.Rad2Deg, over.sqrMagnitude > 1e-6f ? over : Vector3.forward), new Vector3((float)a.Wide, (float)a.Tall, (float)a.Wide)) * Matrix4x4.Translate(-stirAt);
        }
        static bool Stirred(in Matrix4x4 m) { float x = m.m03 - stirAt.x, z = m.m23 - stirAt.z; return x * x + z * z < stirR * stirR; }

        static readonly Matrix4x4[] single = new Matrix4x4[1], herd = new Matrix4x4[128];
        public static void Instanced(Mesh mesh, int part, Material mat, Matrix4x4[] at, int n, MaterialPropertyBlock props, ShadowCastingMode cast, bool receive)
        {
            cast = Shade(mesh, mat, at, n, cast, receive); if (Twigged(mesh, mat) is Mesh green) Instanced(green, 0, Twigs, at, n, null, cast, receive);      // step U1111
            urgent = false; Seen(mesh, at, n);
            if (n > 0 && Around != null && Carpets.Ground != null && Stands(mesh, out var body) && body.Lies)      // step U1101: each of them lies on ground of its own
            {
                if (n == 1) mesh = Carpets.Of(mesh, at[0]);
                else if (props == null) { for (int k = 0; k < n; k++) { var laid = Carpets.Of(mesh, at[k]); single[0] = at[k]; if (looked != Time.frameCount) Aim(); if ((all || Seen(at[k], mesh.bounds.center, mesh.bounds.extents.magnitude, cast != ShadowCastingMode.Off)) && Forge.Up(laid)) Graphics.DrawMeshInstanced(laid, part, Of(mesh, mat), single, 1, null, cast, receive); } return; }
            }
            if (stirs && at != stirred && n <= stirred.Length) for (int k = 0; k < n; k++) if (Stirred(at[k])) { System.Array.Copy(at, stirred, n); for (; k < n; k++) if (Stirred(at[k])) stirred[k] = stir * at[k]; at = stirred; }
            if (Flames != null && Flames.Takes(mesh)) { for (int k = 0; k < n; k++) Flames.Add(mesh, at[k]); return; }
            if (Puffs != null && props == null && Puffs.Takes(mesh, mat)) { for (int k = 0; k < n; k++) Puffs.Add(at[k]); return; }
            if (Drops != null && props == null && Drops.Takes(mesh, mat)) { for (int k = 0; k < n; k++) Drops.Add(at[k]); return; }
            if (Ripples != null && Ripples.Takes(mesh, mat, props)) { for (int k = 0; k < n; k++) Ripples.Add(at[k]); return; }
            if (looked != Time.frameCount) Aim(); if (Gaits.Of(mesh) is Gaits.Kept legs)      // step U800: an animal on its way
            {
                // step U1151: each as fine as it is large, and none that is beside the picture. Before, the nearest sheep had the whole flock drawn as finely as itself
                if (props == null && !all && legs.Steps(at, n) is Vector4[] steps) { if (Forge.Up(mesh)) { var b = mesh.bounds; Each(mesh, part, Near(mesh, Of(mesh, mat), at, n, b.center, b.extents.magnitude), at, steps, n, Gaits.StepId, cast, receive); } return; }
                props = legs.Step(at, n, props);
            }
            if (!all && mesh != null && n <= kept.Length)
            {
                var b = mesh.bounds; Vector3 mid = b.center; float round = b.extents.magnitude; bool shadow = cast != ShadowCastingMode.Off; int k = 0;
                if (props != null) { while (k < n && !Seen(at[k], mid, round, shadow)) k++; if (k == n) return; }      // its colours go by the places' order: all or none
                else { for (int i = 0; i < n; i++) if (Seen(at[i], mid, round, shadow)) kept[k++] = at[i]; if (k == 0) return; if (k < n) { at = kept; n = k; } }
                if (!Forge.Up(mesh)) return;      // step U876: it has never been seen before and is being shaped
                if (props == null) { Sorted(mesh, part, Near(mesh, Of(mesh, mat), at, n, mid, round), at, n, mid, round, cast, receive); return; }
                float most = 0; for (int i = 0; i < n; i++) most = Mathf.Max(most, Points(at[i], mid, round)); Graphics.DrawMeshInstanced(Distant.Of(mesh, most), part, Near(mesh, Of(mesh, mat), at, n, mid, round), at, n, props, cast, receive); return;
            }
            if (Forge.Up(mesh)) Graphics.DrawMeshInstanced(mesh, part, Near(mesh, Of(mesh, mat), at, n), at, n, props, cast, receive);
        }

        // step U861: the same for the residents' heads, limbs and clothes, each with a colour of its own (id: the shader's). Before, one of them in the picture had all of them drawn, whole: with a hundred
        // residents they were more than a third of all the triangles. The colours go along with their places
        static readonly Vector4[][] tints = new Vector4[GROUPS][]; static readonly float[] size = new float[1023]; static readonly Vector4[] keptTint = new Vector4[1023];
        static readonly int[] ROOMS = { 32, 128, 512, 1023 }; static readonly Vector4[][] room = new Vector4[ROOMS.Length][]; static readonly Dictionary<int, MaterialPropertyBlock[]> blocks = new Dictionary<int, MaterialPropertyBlock[]>();      // the length of a block's array cannot be changed: one for each, and others for another property
        public static void Coloured(Mesh mesh, Material mat, Matrix4x4[] at, Vector4[] tint, int n, int id, ShadowCastingMode cast, bool receive)
        {
            cast = Shade(mesh, mat, at, n, cast, receive); urgent = false; Seen(mesh, at, n); if (looked != Time.frameCount) Aim(); if (all || mesh == null) { if (Forge.Up(mesh)) Painted(mesh, 0, mat, at, tint, n, id, cast, receive); return; }
            Each(mesh, 0, mat, at, tint, n, id, cast, receive);
        }
        // each of these places with the copy that is fine enough for it and with its own vector; what is not in the picture is left out
        static void Each(Mesh mesh, int part, Material mat, Matrix4x4[] at, Vector4[] tint, int n, int id, ShadowCastingMode cast, bool receive)
        {
            var b = mesh.bounds; Vector3 mid = b.center; float round = b.extents.magnitude, least = float.MaxValue; bool shadow = cast != ShadowCastingMode.Off; int k = 0;
            for (int i = 0; i < n; i++) if (Seen(at[i], mid, round, shadow)) { kept[k] = at[i]; keptTint[k] = tint[i]; least = Mathf.Min(least, size[k] = Points(at[i], mid, round)); k++; }
            if (k == 0 || !Forge.Up(mesh)) return; var c = Distant.Find(mesh, Coarse.Level(least)); if (c == null) { Painted(mesh, part, mat, kept, keptTint, k, id, cast, receive); return; }
            for (int g = 0; g < GROUPS; g++) { held[g] = 0; if (shelf[g] == null) shelf[g] = new Matrix4x4[1023]; if (tints[g] == null) tints[g] = new Vector4[1023]; }
            for (int i = 0; i < k; i++) { int g = c.Real(Coarse.Level(size[i])) + 1; tints[g][held[g]] = keptTint[i]; shelf[g][held[g]++] = kept[i]; }
            int fine = -1; for (int g = 0; g < GROUPS; g++)      // few of a coarser copy are drawn along with the finer one
            {
                if (held[g] == 0) continue; if (fine >= 0 && held[g] * (c.Triangles(fine - 1) - c.Triangles(g - 1)) < WORTH) { System.Array.Copy(shelf[g], 0, shelf[fine], held[fine], held[g]); System.Array.Copy(tints[g], 0, tints[fine], held[fine], held[g]); held[fine] += held[g]; held[g] = 0; } else fine = g;
            }
            for (int g = 0; g < GROUPS; g++) if (held[g] > 0) Painted(c.At(g - 1), part, mat, shelf[g], tints[g], held[g], id, cast, receive);
        }
        static void Painted(Mesh mesh, int part, Material mat, Matrix4x4[] at, Vector4[] tint, int n, int id, ShadowCastingMode cast, bool receive)
        {
            int q = 0; while (ROOMS[q] < n) q++; if (room[q] == null) { room[q] = new Vector4[ROOMS[q]]; } System.Array.Copy(tint, room[q], n); if (!blocks.TryGetValue(id, out var own)) blocks[id] = own = new MaterialPropertyBlock[ROOMS.Length]; var block = own[q] ??= new MaterialPropertyBlock(); block.SetVectorArray(id, room[q]); Graphics.DrawMeshInstanced(mesh, part, mat, at, n, block, cast, receive);
        }

        public static void Instanced(Mesh mesh, int part, Material mat, List<Matrix4x4> at, MaterialPropertyBlock props, ShadowCastingMode cast, bool receive)
        {
            cast = Shade(mesh, mat, at, cast, receive); if (Twigged(mesh, mat) is Mesh green) Instanced(green, 0, Twigs, at, null, cast, receive);      // step U1111
            urgent = false; var l = Watching ? Wanted(mesh) : null;
            if (l != null) for (int k = 0; k < at.Count && k < Notebook.LOOK; k++) if (Look(l, mesh, at[k])) break; if (Around != null && Stands(mesh, out var body)) for (int k = 0; k < at.Count; k++) Stand(body, at[k]);
            if (Touch != null) { l = Entries(mesh); if (Touch.Cares(l)) for (int k = 0; k < at.Count; k++) Ask(l, mesh, at[k]); }
            if (stirs) for (int k = 0; k < at.Count; k++) if (Stirred(at[k])) { stirredToo.Clear(); stirredToo.AddRange(at); for (; k < at.Count; k++) if (Stirred(at[k])) stirredToo[k] = stir * at[k]; at = stirredToo; }
            if (Flames != null && Flames.Takes(mesh)) { for (int k = 0; k < at.Count; k++) Flames.Add(mesh, at[k]); return; }
            if (Puffs != null && props == null && Puffs.Takes(mesh, mat)) { for (int k = 0; k < at.Count; k++) Puffs.Add(at[k]); return; }
            if (Drops != null && props == null && Drops.Takes(mesh, mat)) { for (int k = 0; k < at.Count; k++) Drops.Add(at[k]); return; }
            if (Ripples != null && Ripples.Takes(mesh, mat, props)) { for (int k = 0; k < at.Count; k++) Ripples.Add(at[k]); return; }
            if (looked != Time.frameCount) Aim(); if (Gaits.Of(mesh) is Gaits.Kept legs)
            {
                if (props == null && !all && at.Count <= herd.Length) { at.CopyTo(herd); if (legs.Steps(herd, at.Count) is Vector4[] steps) { if (Forge.Up(mesh)) { var b = mesh.bounds; Each(mesh, part, Near(mesh, Of(mesh, mat), herd, at.Count, b.center, b.extents.magnitude), herd, steps, at.Count, Gaits.StepId, cast, receive); } return; } }
                props = legs.Step(at, props);
            }
            if (!all && mesh != null && props == null && at.Count <= kept.Length)
            {
                var b = mesh.bounds; Vector3 mid = b.center; float round = b.extents.magnitude; bool shadow = cast != ShadowCastingMode.Off; int k = 0; for (int i = 0; i < at.Count; i++) if (Seen(at[i], mid, round, shadow)) kept[k++] = at[i];
                if (k > 0 && Forge.Up(mesh)) Sorted(mesh, part, Near(mesh, Of(mesh, mat), kept, k, mid, round), kept, k, mid, round, cast, receive); return;
            }
            if (Forge.Up(mesh)) Graphics.DrawMeshInstanced(mesh, part, Near(mesh, Of(mesh, mat), at), at, props, cast, receive);
        }

        public static void One(Mesh mesh, Matrix4x4 at, Material mat, int layer) => One(mesh, at, mat, layer, null, 0, null, ShadowCastingMode.On, true);
        public static void One(Mesh mesh, Matrix4x4 at, Material mat, int layer, Camera cam, int part, MaterialPropertyBlock props, bool cast, bool receive) =>
            One(mesh, at, mat, layer, cam, part, props, cast ? ShadowCastingMode.On : ShadowCastingMode.Off, receive);

        public static void One(Mesh mesh, Matrix4x4 at, Material mat, int layer, Camera cam, int part, MaterialPropertyBlock props, ShadowCastingMode cast, bool receive)
        {
            if (cam == null) cast = Shade(mesh, mat, at, cast, receive); if (Twigged(mesh, mat) is Mesh green) One(green, at, Twigs, layer, cam, 0, null, cast, receive);      // step U1111
            if (Turfed(mesh, mat) is Mesh lawn) One(lawn, at, Turf, layer, cam, 0, null, ShadowCastingMode.Off, receive);      // step U1112
            urgent = false; if (Watching) { var l = Wanted(mesh); if (l != null) Look(l, mesh, at); } if (Around != null && cam == null && Stands(mesh, out var body)) { Stand(body, at); if (body.Lies) mesh = Carpets.Of(mesh, at); }      // step U1101
            if (Touch != null) { var l = Entries(mesh); if (Touch.Cares(l)) Ask(l, mesh, at); }
            if (stirs && cam == null && Stirred(at)) at = stir * at;
            if (Flames != null && Flames.Takes(mesh)) { Flames.Add(mesh, at); return; }
            if (Puffs != null && props == null && Puffs.Takes(mesh, mat)) { Puffs.Add(at); return; }
            if (Drops != null && props == null && Drops.Takes(mesh, mat)) { Drops.Add(at); return; }
            if (Ripples != null && Ripples.Takes(mesh, mat, props)) { Ripples.Add(at); return; }
            if (Wild && opened.Count > 0 && cam == null && Indoors(at)) return;
            if (looked != Time.frameCount) Aim(); if (Gaits.Of(mesh) is Gaits.Kept legs) props = legs.Step(at, props); var fit = mesh; var stone = Of(mesh, mat);
            if (!all && mesh != null)
            {
                // step U964: two hundred buildings and more went to the engine in every frame, which then left out nearly all of them; what is not in the picture is no longer sent there
                var b = mesh.bounds; float round = b.extents.magnitude; if (cam == null && !Seen(at, b.center, round, cast != ShadowCastingMode.Off)) { if (props == null && left < later.Length) later[left++] = new Later { Mesh = mesh, At = at, Mat = stone, Layer = layer, Part = part, Cast = cast, Receive = receive }; return; }
                if (Forge.Sleeps(mesh) && !Forge.Up(mesh)) return; fit = Distant.Of(mesh, round < 1 || cam != null ? Points(at, b.center, round) : Points(at, b));
            }
            else if (Forge.Sleeps(mesh) && !Forge.Up(mesh)) return;
            if (close && mesh != null && Winged(mesh)) { var b = mesh.bounds; if (Passes(at, b.center, b.extents.magnitude)) stone = Thin(stone); }
            Graphics.DrawMesh(fit, at, stone, layer, cam, part, props, cast, receive);
        }
    }
}
