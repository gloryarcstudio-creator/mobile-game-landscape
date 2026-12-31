// Step U1187 (Core/Rooms): a house with its roof off. The house itself is drawn with a material of its own that leaves out what lies over a cut (Shaders/Cutaway): the cut comes down through the roof to the
// walls, those towards the camera go low, and the room stands inside: its floor, four walls and what is in it. When the player goes, all of it goes up again.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed partial class SiteView
    {
        readonly Dictionary<Mesh, Rooms.Plan> rooms = new Dictionary<Mesh, Rooms.Plan>();
        public bool CanLook(Building b) => clads && b != null && b.T == "house" && b.Done && !b.Ruin && NameOf(b) is string n && !HutWindows.Is(n);      // the round huts of the warm land have no corners for a stove and a bed
        // null: it cannot be looked into
        public Rooms.Plan RoomOf(Building b)
        {
            if (!CanLook(b) || !(NameOf(b) is string called) || !(begun ? Ready(called, out var m) : Model(called, out m))) return null; if (rooms.TryGetValue(m, out var p)) return p;
            var w = Walls(b); return rooms[m] = w == null ? null : Rooms.Measure(Own(b) ?? new OwnHouse(called, w, null), called);
        }

        // one house that is open, or on its way there or back
        sealed class Inside
        {
            public Building B; public Rooms.Plan P; public Matrix4x4 At; public Vector3 Mid, U, W; public float Top, Roof; public readonly float[] High = new float[4]; public bool Open = true;
            public Material House, Painted, Things; public readonly Material[] Wall = new Material[4]; public Mesh Floor, In, Post, Shell, Bare, Quilt, Blanket; public Hands.Job Job; public List<Sheet> Made; public int[] Rest;      // Shell: the house as it is drawn; Bare: the same without the posts of its porch, Rest: its triangles
            public readonly Mesh[] Side = new Mesh[4], Cap = new Mesh[4];
        }
        readonly List<Inside> open = new List<Inside>(); static readonly int CutAt = Shader.PropertyToID("_CutAt"), CutWay = Shader.PropertyToID("_CutWay"), CutHalf = Shader.PropertyToID("_CutHalf"), CutHigh = Shader.PropertyToID("_CutHigh"), CutRoof = Shader.PropertyToID("_CutRoof");
        const float OUT = .29f, FALLS = 1.7f, TURNS = 1.5f;      // how high what is outside stays; how quickly the cut comes down and a wall goes up or down
        Inside InsideOf(Building b) { foreach (var o in open) if (o.B == b) return o; return null; }

        // the house whose roof is off: it is opened, and any other one closed; null: all of them are closed
        public Building Opened { get; private set; }
        public bool OpenUp(Building b)
        {
            var p = b == null ? null : RoomOf(b); foreach (var o in open) o.Open = o.B == b; Opened = p == null ? null : b; if (p == null || InsideOf(b) != null) return p != null;
            var at = Stand(b, out var way); var one = new Inside { B = b, P = p, At = Matrix4x4.TRS(at, way, Vector3.one) * Matrix4x4.Rotate(Quaternion.Euler(0, -(float)(p.Turn * Mathf.Rad2Deg), 0)) * Matrix4x4.Translate(LandView.ToWorld(p.Cu, p.Floor, p.Cw)) };
            one.Mid = one.At.MultiplyPoint3x4(Vector3.zero); one.U = one.At.MultiplyVector(Vector3.right); one.W = one.At.MultiplyVector(Vector3.back); one.Top = one.Roof = Mathf.Max((float)Rooms.TALL + .1f, (float)Tall(b) + .15f - (float)p.Floor); for (int k = 0; k < 4; k++) one.High[k] = one.Top;
            one.House = new Material(mat) { name = "Cut house" }; if (art != null && art.Surface != null) one.Painted = new Material(art.Surface) { name = "Cut painted house" }; one.Things = new Material(mat) { name = "Things in a house" }; for (int k = 0; k < 4; k++) one.Wall[k] = new Material(mat) { name = "Cut wall" };
            // the room and what is in it are shaped beside the game (Hands); until they are there the roof stays on
            var called = NameOf(b); Mesh shell = Ready(called, out var bare) ? Snowed(b, Coat(b, bare)) : null; var corners = shell != null && shell.isReadable ? shell.vertices : null; var faces = corners != null ? shell.triangles : null; one.Shell = shell; bool dim = gamma;
            one.Job = Hands.Begin("a room", () =>
            {
                Sheet Make(string name, System.Action<Sculpt> draw) { var s = Shaping(); draw(Into(s)); var sheet = new Sheet { name = name }; Leaf(sheet, Shaped(s)); return sheet; }
                var made = new List<Sheet> { Make("Room floor", m => Herds.Roomfloor(m, p)), Make("Room things", m => Herds.Roomthings(m, p)), Make("Room post", m => Herds.Roompost(m, p)) }; for (int k = 0; k < 4; k++) { int side = k; made.Add(Make("Room wall", m => Herds.Roomwall(m, p, side))); made.Add(Make("Room cap", m => Herds.Roomcap(m, p, side))); }
                made.Add(Make("Room quilt", m => Herds.Roomcover(m, p, true))); if (!p.Small) made.Add(Make("Room blanket", m => Herds.Roomcover(m, p, false))); if (catDrafts == null) { var cat = new Draft[CATS.Length]; for (int k = 0; k < cat.Length; k++) cat[k] = BuildingView.Own(CATS[k], dim); catDrafts = cat; }
                Kindle(made[1], dim, new List<Quayside.Light>()); Kindle(made[1], dim, new List<Quayside.Light>(), Herds.ROOMFIRE); one.Made = made; if (corners == null) return;
                var xyz = new float[corners.Length * 3]; for (int k = 0; k < corners.Length; k++) { xyz[k * 3] = corners[k].x; xyz[k * 3 + 1] = corners[k].y; xyz[k * 3 + 2] = -corners[k].z; } var post = Rooms.Posts(xyz, faces, p, OUT); var rest = new List<int>(); for (int t = 0; t < post.Length; t++) if (!post[t]) { rest.Add(faces[t * 3]); rest.Add(faces[t * 3 + 1]); rest.Add(faces[t * 3 + 2]); } if (rest.Count < faces.Length) one.Rest = rest.ToArray();
            });
            open.Add(one); return true;
        }
        // what was shaped beside the game becomes the room; false: not yet
        bool Furnished(Inside o)
        {
            if (o.Floor != null) return true; if (o.Job == null || Forge.Beside && !o.Job.Done) return false; bool well = Hands.Need(o.Job) && o.Made != null; o.Job = null; if (!well) return false; var made = o.Made; o.Made = null;
            o.Floor = made[0].Build(); o.In = made[1].Build(); o.Post = made[2].Build(); for (int k = 0; k < 4; k++) { o.Side[k] = made[3 + 2 * k].Build(); o.Cap[k] = made[4 + 2 * k].Build(); } o.Quilt = made[11].Build(); if (made.Count > 12) o.Blanket = made[12].Build(); if (catMesh == null && catDrafts != null) { catMesh = new Mesh[CATS.Length]; for (int k = 0; k < CATS.Length; k++) catMesh[k] = catDrafts[k].Build(); } if (o.Rest != null && o.Shell != null) { o.Bare = Copy(o.Shell, o.Shell.colors); o.Bare.triangles = o.Rest; o.Rest = null; } return true;
        }
        void Shut(Inside o)
        {
            open.Remove(o); if (o.Bare != null) Destroy(o.Bare); Destroy(o.House); if (o.Painted != null) Destroy(o.Painted); Destroy(o.Things); foreach (var w in o.Wall) Destroy(w); Destroy(o.Floor); Destroy(o.In); if (o.Post != null) Destroy(o.Post); foreach (var m in o.Side) Destroy(m); foreach (var m in o.Cap) Destroy(m);
        }

        // the walls that stand between the camera and the room go low
        void Cuts(float dt)
        {
            for (int q = open.Count - 1; q >= 0; q--)
            {
                var o = open[q]; if (!View.Sites.List.Contains(o.B) || !o.B.Done) { if (Opened == o.B) Opened = null; Shut(o); continue; } if (!Furnished(o)) { if (!o.Open) Shut(o); continue; }
                var eye = Camera.main != null ? Camera.main.transform.position - o.Mid : Vector3.back; eye.y = 0; eye = eye.normalized; float tall = (float)Rooms.TALL; bool whole = true; for (int k = 0; k < 4; k++) whole &= o.High[k] >= tall - .004f;
                if (o.Open) o.Roof = Mathf.Max(tall, o.Roof - dt * FALLS * Mathf.Clamp((o.Roof - tall) * 4 + .15f, .15f, 1)); else if (whole) { o.Roof += dt * FALLS * 1.3f; if (o.Roof >= o.Top) { Shut(o); continue; } }
                for (int k = 0; k < 4; k++)
                {
                    if (o.Roof > tall + .001f) { o.High[k] = o.Roof; continue; }      // the cut comes down over all of it; then those before the camera go lower, and first they come up again before the roof does
                    var n = k == 0 ? o.U : k == 1 ? -o.U : k == 2 ? o.W : -o.W; float to = o.Open && Vector3.Dot(n, eye) > (o.High[k] < tall * .6f ? .10f : .24f) ? (float)o.P.Low(k) : tall; o.High[k] = Mathf.MoveTowards(o.High[k], to, dt * TURNS * (o.Open ? Mathf.Clamp(Mathf.Abs(o.High[k] - to) * 5 + .1f, .1f, 1) : 1.4f));
                }
                float up = Mathf.Clamp01((o.Roof - tall) / Mathf.Max(.1f, o.Top - tall)); var mid = new Vector4(o.Mid.x, o.Mid.y, o.Mid.z, 1); var way = new Vector4(o.U.x, o.U.z, o.W.x, o.W.z); var half = new Vector4((float)o.P.Wide / 2, (float)o.P.Deep / 2, (float)Rooms.THICK, Mathf.Lerp(OUT, o.Top, up));
                foreach (var m in new[] { o.House, o.Painted }) if (m != null) { m.SetVector(CutAt, mid); m.SetVector(CutWay, way); m.SetVector(CutHalf, half); m.SetVector(CutHigh, new Vector4(o.High[0], o.High[1], o.High[2], o.High[3])); m.SetVector(CutRoof, new Vector4(o.Roof > tall + .02f ? o.Roof : -.02f, o.P.Logs ? .10f : .045f, Mathf.Lerp(.135f, o.Top, up), 0)); }
                mid.w = 2; for (int k = 0; k < 4; k++) { o.Wall[k].SetVector(CutAt, mid); o.Wall[k].SetVector(CutHigh, new Vector4(o.High[k], 0, 0, 0)); }
                // a post at each corner, as high as the higher of its walls: there the boards of the lower one end
                if (o.Post != null && o.Roof <= tall + .4f) for (int k = 0; k < 4; k++) { int a = k & 1, c = 2 + (k >> 1); float high = Mathf.Min(tall, Mathf.Max(o.High[a], o.High[c])); Draws.One(o.Post, o.At * Matrix4x4.TRS(LandView.ToWorld((a == 0 ? 1 : -1) * (o.P.A + Rooms.THICK / 2 + .010), 0, (c == 2 ? 1 : -1) * (o.P.B + Rooms.THICK / 2 + .010)), Quaternion.identity, new Vector3(1, high, 1)), o.Things, 0, null, 0, null, ShadowCastingMode.On, true); }
                void Lay(Mesh m, Material with, Matrix4x4 at) => Draws.One(m, at, with, 0, null, 0, null, ShadowCastingMode.On, true);
                Lay(o.Floor, o.Things, o.At); Lay(o.In, o.Things, o.At); for (int k = 0; k < 4; k++) { Lay(o.Side[k], o.Wall[k], o.At); if (o.High[k] < o.Top - .02f && o.Roof <= tall + .4f) Lay(o.Cap[k], o.Things, o.At * Matrix4x4.Translate(new Vector3(0, Mathf.Min(o.High[k], tall), 0))); }
            }
        }
        // the room of a house whose roof is off or on its way: from its own frame to the world
        public bool Within(Building b, out Matrix4x4 at, out Rooms.Plan p) { var o = InsideOf(b); at = o != null ? o.At : Matrix4x4.identity; p = o?.P; return o != null; }
        // step U1188: the cat in its ring, whose head rises when it is stroked, and the blankets over the children who sleep; under: how far a child lies under that of the bed and that of the stove
        static readonly string[] CATS = { "own_cat_curl", "own_cat_doze", "own_cat_wake" }; volatile Draft[] catDrafts; Mesh[] catMesh; Material catCoat;
        public void Asleep(Building b, HouseLife home)
        {
            var o = InsideOf(b); if (o == null || o.Quilt == null) return; float air = 1 + .022f * Mathf.Sin(Time.time * 1.7f);
            void Over(Mesh m, double u, double y, double w, double under) { if (m != null && under > .01) Draws.One(m, o.At * Matrix4x4.TRS(LandView.ToWorld(u, y + .0008, w), Quaternion.identity, new Vector3(1, (float)under * air, 1)), o.Things, 0, null, 0, null, ShadowCastingMode.On, true); }
            Over(o.Quilt, 0, Rooms.BED + .0215, 0, home.Under("bed")); Over(o.Blanket, 0, .3885, 0, home.Under("stove"));
            var c = home.Cat; if (c == null || catMesh == null) return; if (catCoat == null) { var s = Shader.Find("TerraMir/SmoothTint"); catCoat = new Material(s != null ? s : mat.shader) { name = "Cat in a house" }; } int coat = Cats.COL[c.Coat]; Color fur = new Color((coat >> 16 & 255) / 255f, (coat >> 8 & 255) / 255f, (coat & 255) / 255f).linear; catCoat.SetVector("_Color", new Vector4(fur.r, fur.g, fur.b, 1));
            var at = o.At * Matrix4x4.TRS(LandView.ToWorld(c.U, c.Lift, c.W), Quaternion.AngleAxis(-(float)c.Rot * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)HouseLife.CATSIZE); float up = Mathf.SmoothStep(0, 1, (float)c.Awake), breath = 1 + .025f * Mathf.Sin((float)c.Breath);
            Draws.One(catMesh[0], at * Matrix4x4.Scale(new Vector3(1, breath, 1)), catCoat, 0, null, 0, null, ShadowCastingMode.On, true); var nape = Herds.CATNAPE;
            Draws.One(catMesh[up > .3f ? 2 : 1], at * Matrix4x4.TRS(LandView.ToWorld(nape[0], nape[1] + .012 * up, nape[2]), Quaternion.AngleAxis(-(float)(Herds.CATLAID + (.5 + c.Look) * up) * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-Mathf.Lerp((float)Herds.CATDOWN, -.36f, up) * Mathf.Rad2Deg, Vector3.right), Vector3.one), catCoat, 0, null, 0, null, ShadowCastingMode.On, true);
        }
        // the point a look into the house goes to, a little over the middle of its floor, and which way the front looks; in the world's coordinates as Core has them
        public void RoomAt(Building b, double[] p)
        {
            var o = InsideOf(b); if (o == null) return; p[0] = o.Mid.x; p[1] = o.Mid.y + .07; p[2] = -o.Mid.z; p[3] = System.Math.Atan2(o.W.x, -o.W.z);
        }
        // how far the camera has room round the house: what stands on its own place is in nobody's way
        public System.Func<double, double, double, double, double, double, double, double> Round(Building b)
        {
            var at = Stand(b, out _); double cx = at.x, cz = -at.z, half = 1.02, top = at.y + Tall(b) + .1, low = at.y - .4;
            return (x, y, z, ux, uy, uz, far) =>
            {
                double from = 0, to = 1e9; void Slab(double p, double u, double a, double c) { if (System.Math.Abs(u) < 1e-9) { if (p < a || p > c) to = -1; return; } double s = (a - p) / u, e = (c - p) / u; if (s > e) { double k = s; s = e; e = k; } from = System.Math.Max(from, s); to = System.Math.Min(to, e); }
                Slab(x, ux, cx - half, cx + half); Slab(y, uy, low, top); Slab(z, uz, cz - half, cz + half); if (to <= from) return View.Open(x, y, z, ux, uy, uz, far); if (from > 1e-6) return View.Open(x, y, z, ux, uy, uz, System.Math.Min(far, from)) is double d && d < System.Math.Min(far, from) - 1e-3 ? d : far;
                return to >= far ? far : to + View.Open(x + ux * to, y + uy * to, z + uz * to, ux, uy, uz, far - to);
            };
        }
        // how much of the room a ledge, a tree or another house hides from an eye: the corners of its floor and its middle, with the weight that has among the reasons for a side (Stroll.Look)
        public System.Func<double, double, double, double, double, double, double> Hides(Building b)
        {
            var o = InsideOf(b); var open = Round(b); const double WEIGHT = 5; if (o == null) return (ex, ey, ez, x, y, z) => 0; var at = new double[5][]; for (int k = 0; k < 5; k++) { double u = k == 4 ? 0 : (k & 1) * 2 - 1, w = k == 4 ? 0 : (k >> 1) * 2 - 1; var p = o.At.MultiplyPoint3x4(LandView.ToWorld(u * o.P.A * .8, .05, w * o.P.B * .8)); at[k] = new double[] { p.x, p.y, -p.z }; }
            return (ex, ey, ez, x, y, z) => { double hid = 0; foreach (var p in at) { double dx = p[0] - ex, dy = p[1] - ey, dz = p[2] - ez, l = System.Math.Sqrt(dx * dx + dy * dy + dz * dz); if (open(ex, ey, ez, dx / l, dy / l, dz / l, l) < l - .01) hid++; } return WEIGHT * hid / at.Length; };
        }
        // and its mesh: once the roof is off, without the posts that carried the porch's
        Mesh Look(Building b, Mesh mesh) => open.Count > 0 && InsideOf(b) is Inside o && o.Bare != null && mesh == o.Shell && o.Roof <= (float)Rooms.TALL + .02f ? o.Bare : mesh;
        // the lamp on the chest, for the evening (LamplightView)
        readonly ResidentScene.Light roomLamp = new ResidentScene.Light { Far = 2.1, Power = .95 };
        public ResidentScene.Light RoomLamp()
        {
            if (Opened == null || !(InsideOf(Opened) is Inside o) || o.Floor == null || !(Rooms.Lamp(o.P) is double[] at)) return null; var p = o.At.MultiplyPoint3x4(LandView.ToWorld(at[0] * .7, at[1] + .16, at[2] * .7)); roomLamp.X = p.x; roomLamp.Y = p.y; roomLamp.Z = -p.z; roomLamp.On = true; return roomLamp;
        }
        // the material a building is drawn with
        Material Skin(Building b, bool paint) { if (open.Count > 0 && InsideOf(b) is Inside o) return paint && o.Painted != null ? o.Painted : o.House; return paint ? art.Surface : mat; }
    }
}
