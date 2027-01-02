// Draws the decorations (step U42) as refreshObjects places them: each one's whole look from decormesh.bytes (exported from
// the prototype's DECOR_MESH; the parts that move there stand still here for now) on its cell at the ground's height,
// turned by decRot; a fence is a post with a rail to each neighbouring fence. Flat shaded like matFlat, GPU instanced.
// The kinds whose moving parts their own views draw (steps U51-U59) stand without those parts, as refreshObjects places
// them (bare_<t>, step U60); the one being moved floats whole.
// While one is being moved (step U43) it leaves its cell and floats over the cell under the finger (ghostDecor) above a
// green or red ring (ghostTile). A rocking chair (step U49) is drawn every frame, rocking as updateRockers turns it.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class DecorView : MonoBehaviour
    {
        public LandView View;

        sealed class Kind { public Mesh Mesh, Whole; public bool Raw; public Sheet Bare, All, White; public bool Snowy; public Hands.Job Job; public readonly List<Matrix4x4> Mats = new List<Matrix4x4>(), Cold = new List<Matrix4x4>(); }   // Cold: those in the snow (step U962); placed (bare where there is one), whole
        readonly Dictionary<int, Kind> kinds = new Dictionary<int, Kind>();   // by obj type, and -1 for the fence's rail
        readonly Matrix4x4[] batch = new Matrix4x4[1023];
        Material mat, ringMat; bool clads;
        const int BEDS = -10;                         // step U1066: the second and third planting of the flower bed
        const int SLIDE = 28;                         // its red slope is no roof
        const int SWING_STILL = 180;                  // step U1024: the corners of the swing without its board and ropes
        const double FINE = .5;                       // how much smaller their boards and stones are than a building's
        Mesh ring;
        int objSeen = -1, groundSeen = -1;
        static readonly int ColorId = Shader.PropertyToID("_Color");

        void Start()
        {
            var shader = Shader.Find("TerraMir/Smooth");
            var bytes = Resources.Load<TextAsset>("TerraMir/decormesh");
            if (shader == null || bytes == null) { Debug.LogError("TerraMir: shader TerraMir/Smooth or Resources/TerraMir/decormesh.bytes is missing"); enabled = false; return; }
            mat = new Material(shader) { enableInstancing = true };
            var blob = Shader.Find("TerraMir/Blob");
            if (blob != null) { ringMat = new Material(blob); ring = Ring(.3f, .47f, 24); }
            bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma;
            var bare = new Dictionary<int, Mesh>(); BuildingMesh bed = null;
            var all = new List<BuildingMesh>(BuildingMesh.Read(bytes.bytes)); var rares = Resources.Load<TextAsset>("TerraMir/raremesh");
            if (rares != null) all.AddRange(BuildingMesh.Read(rares.bytes)); else Debug.LogError("TerraMir: Resources/TerraMir/raremesh.bytes is missing");   // step U697: what the trade ship sells
            foreach (var b in all)
            {
                if (b.Type.StartsWith("bare_")) { if (int.TryParse(b.Type.Substring(5), out int u) && !(u == AppleTrees.T_APPLE && View.Land.ArtRevision >= 455)) bare[u] = BuildingView.ToMesh(b, gamma); continue; }
                int t = b.Type == "dec_rail" ? -1 : int.TryParse(b.Type.Substring(4), out int v) ? v : 0;
                if (t != 0) { var m = BuildingView.ToMesh(b, gamma); kinds[t] = new Kind { Mesh = m, Whole = m }; }
                if (t == Flowerbeds.KIND && View.Land.ArtRevision >= 455) bed = b;
                if (Ornaments.Still(t, out int still) || t == Folk.T_SWING && View.Land.ArtRevision >= 455 && (still = SWING_STILL) > 0 || t == Folk.T_SAMOVAR && View.Land.ArtRevision >= 455 && (still = b.Pos.Length / 3) > 0 || t == AppleTrees.T_APPLE && View.Land.ArtRevision >= 455 && (still = Fruitwood.STILL) > 0)      // U1036: TableView draws its cups
                    { var on = new List<int>(still); for (int k = 0; k < still; k++) on.Add(k); bare[t] = BuildingView.ToMesh(BuildingView.Part(b, on, "bare_" + t), gamma); }   // step U778: its moving parts were drawn twice
            }
            foreach (var kv in bare) if (kinds.TryGetValue(kv.Key, out var k)) k.Mesh = kv.Value;
            var art = View.GetComponent<HeadlandArt>(); var clad = View.Land.ArtRevision >= 455 && art != null && art.Surface != null ? Shader.Find("TerraMir/Cladding") : null;   // step U695: boards, thatch and stone on them too
            if (clad == null) return; clads = true;
            mat = new Material(clad) { mainTexture = HeadlandArt.Woven, enableInstancing = true };
            // step U1066: a flower bed has three plantings; the other two are drawn like kinds of their own
            if (bed != null) { var on = new List<int>(); for (int k = 0; k < bed.Pos.Length / 3; k++) on.Add(k); for (int s = 1; s < Flowerbeds.SORTS; s++) { var m = BuildingView.ToMesh(BuildingView.Part(bed, on, Flowerbeds.Name(s)), gamma); kinds[BEDS - s] = new Kind { Mesh = m, Whole = m }; } }
            bedding = bed; houses = View.GetComponent<SiteView>(); foreach (var k in kinds.Values) { k.Raw = true; houses.Raw.Add(k.Mesh); houses.Raw.Add(k.Whole); } Order();
        }

        // step U1082: the kinds that stand somewhere, at the start: made beside the game (Hands) while everything else begins
        void Order()
        {
            var land = View.Land; if (!clads || land == null) return; var all = new HashSet<int>(); void One(int t, bool cold) { if (kinds.TryGetValue(t, out var k) && k.Raw) { all.Add(t); k.Snowy |= cold; } }
            for (int c = 0; c < land.N; c++) { int t = land.Obj[c]; if (t < 10) continue; bool cold = land.Cold(c) && Snowcaps.Carries(t); if (t == Flowerbeds.KIND && Flowerbeds.At(c, land.W) is int sort && sort > 0) t = BEDS - sort; One(t, cold); if (t == 14) One(-1, cold); }
            foreach (int t in all) Ask(t, kinds[t]);
        }
        void Ask(int t, Kind k)
        {
            if (!k.Raw || k.Job != null) return; bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma, roof = t != SLIDE, snowy = k.Snowy; var a = k.Bare = Sheet.Of(k.Mesh); var b = k.All = k.Whole != k.Mesh ? Sheet.Of(k.Whole) : null;
            k.Job = Hands.Begin("decoration " + t, () => { Dress(a, roof, gamma); if (snowy) k.White = SiteView.Whitened(a, Snowcaps.SMALL, false); if (b != null) Dress(b, roof, gamma); });
        }
        void Land(int t, Kind k)
        {
            if (!k.Raw) return; Ask(t, k); k.Raw = false; if (Hands.Need(k.Job)) { Put(k.Bare, k.Mesh); if (k.All != null) Put(k.All, k.Whole); if (k.White != null) houses.Cap(k.Mesh, k.White); } k.Bare = k.All = k.White = null; k.Job = null;
        }
        void Put(Sheet made, Mesh m) { houses.Raw.Remove(m); houses.Thaw(m); Distant.Forget(m); made.Into(m); }
        // whether it can be drawn; if not, it is being made, and nothing waits for it: one in a frame is ready
        bool begun; int landed = -1; bool Ready(int t)
        {
            if (!kinds.TryGetValue(t, out var k) || !k.Raw) return true; Ask(t, k); if (begun && Forge.Beside) { if (landed == Time.frameCount || !k.Job.Done) return false; landed = Time.frameCount; } Land(t, k); return true;
        }

        // step U863: a decoration gets its boards, leaves and round edges when it is first asked for
        bool Of(int t, out Kind k)
        {
            if (!kinds.TryGetValue(t, out k))
            {
                bool kept = Souvenirs.Is(t), won = Trophies.Is(t); if (!Statues.Is(t) && !kept && !won) return false; Mesh Cast(double under) { var b = new SiteView.Bushes(); if (won) Herds.Trophy(t - Trophies.FIRST, b.Pos, b.Nor, b.Col, b.Tri, under); else if (kept) Souvenirs.Model(t - Souvenirs.FIRST, b.Pos, b.Nor, b.Col, b.Tri, under); else Statues.Model(t - Statues.FIRST, b.Pos, b.Nor, b.Col, b.Tri, under); var m = new Sheet { name = "Building dec_" + t }; SiteView.Leaf(m, b); return m.Build(); } kinds[t] = k = new Kind { Mesh = Cast(Statues.DEEP_IN), Whole = Cast(.06) }; return true;      // step U865
            }
            Land(t, k); return true;
        }
        Kind Of(int t) => Of(t, out var k) ? k : null;
        // step U882: a decoration to be shown somewhere else, on the deck of the trade ship: its whole model and what it is drawn with (false: not there yet)
        public bool Show(int t, out Mesh mesh, out Material with) { with = mat; if (!begun && kinds.TryGetValue(t, out var k) && k.Raw) { Ask(t, k); mesh = k.Whole; } else mesh = Ready(t) ? Of(t)?.Whole : null; return mesh != null && mat != null; }
        readonly Dictionary<int, double> tall = new Dictionary<int, double>();
        public double Tall(int t) => tall.TryGetValue(t, out double h) ? h : begun && !Ready(t) ? kinds[t].Mesh.bounds.max.y : tall[t] = Of(t) is Kind k && k.Mesh != null ? k.Mesh.bounds.max.y : .55;      // how high a decoration stands (step U875)

        // step U867: painted by the player (Core/Dyes): a copy of the model with the part that gives it its colour in the new one. Those nobody has any more go once there are many
        readonly Dictionary<(int t, int dye), Kind> dyed = new Dictionary<(int, int), Kind>(); const int DYED = 40;
        Kind Of(int t, int dye)
        {
            var k = Of(t); if (k == null || dye <= 0 || Dyes.Colour(dye) < 0) return k; if (dyed.TryGetValue((t, dye), out var had)) return had;
            if (dyed.Count >= DYED) { var idle = new List<(int, int)>(); foreach (var kv in dyed) if (kv.Value.Mats.Count == 0 && kv.Value.Cold.Count == 0) idle.Add(kv.Key); foreach (var key in idle) { Drop(dyed[key]); dyed.Remove(key); } }
            int like = t == -1 ? Dyes.FENCE : t; var m = Dye(k.Mesh, like, dye); return dyed[(t, dye)] = new Kind { Mesh = m, Whole = k.Whole == k.Mesh ? m : Dye(k.Whole, like, dye) };
        }
        static Mesh Dye(Mesh from, int t, int dye)
        {
            bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma; var c = from.colors;
            for (int q = 0; q < c.Length; q++) { var o = gamma ? c[q] : c[q].gamma; float r = o.r, g = o.g, b = o.b; if (Dyes.New(t, dye, ref r, ref g, ref b)) { var n = new Color(r, g, b, c[q].a); c[q] = gamma ? n : n.linear; } }
            return SiteView.Copy(from, c);
        }
        void Drop(Kind k) { if (houses != null) houses.Thaw(k.Mesh); Distant.Forget(k.Mesh); if (k.Whole != k.Mesh) { Distant.Forget(k.Whole); Destroy(k.Whole); } Destroy(k.Mesh); }
        // step U1027 (Core/Handwork): what somebody works at is within their reach
        static void Fit(Sheet m)
        {
            string type = m.name.Replace("Building ", ""); if (!Handwork.Fits(type)) return; var v = m.vertices;
            for (int k = 0; k < v.Length; k++) { double x = v[k].x, y = v[k].y, z = -v[k].z; Handwork.Fit(type, ref x, ref y, ref z); v[k] = new Vector3((float)x, (float)y, -(float)z); }
            m.vertices = v;
        }
        // on any thread
        static void Dress(Sheet m, bool roof, bool gamma)
        {
            SiteView.Straighten(m); Fit(m); var made = SiteView.Take(m, Ornaments.Strip) ?? SiteView.Take(m, Trinkets.Strip) ?? SiteView.Take(m, Skiffs.Strip);
            var bushes = SiteView.Plant(m); SiteView.Clad(m, gamma, FINE, roof); BuildingView.Round(m);   // step U728: round after that
            SiteView.Leaf(m, bushes); SiteView.Leaf(m, made, Dooryard.Sway);
        }

        // step U1238: the player's own flower beds (Core/Ownbed): the frame with its earth and up to nine plants, each of these pieces a kind like the others that all the beds share
        const int PIECE = -20; BuildingMesh bedding; float bedsNext; int bedsSeen;
        int Piece(int k)
        {
            int t = PIECE - k; if (kinds.ContainsKey(t)) return t; var on = new List<int>(); for (int q = 0; q < bedding.Pos.Length / 3; q++) on.Add(q); var m = BuildingView.ToMesh(BuildingView.Part(bedding, on, Flowerbeds.Piece(k)), QualitySettings.activeColorSpace == ColorSpace.Gamma); kinds[t] = new Kind { Mesh = m, Whole = m, Raw = true }; houses.Raw.Add(m); return t;
        }
        // where a plant stands in its bed, which way it is turned, how large it is
        static Matrix4x4 Stands(int c, int plot, int sort, double size)
        {
            Ownbed.Plot(plot, out double x, out double z); x += .016 * (Sculpt.Dice(c * 9 + plot, 7461) - .5); z += .016 * (Sculpt.Dice(c * 9 + plot, 7462) - .5); double turn = (sort == 7 ? .9 : 6.28) * (Sculpt.Dice(c * 9 + plot, 7463) - .5), s = size * (.94 + .12 * Sculpt.Dice(c * 9 + plot, 7464)); return At(x, Herds.Obearth(x, z) - .003, z, turn, Vector3.one * (float)s);
        }
        void Bedded(Ownbed.Bed b, in Matrix4x4 at)
        {
            void Put(int piece, Matrix4x4 how) { int t = Piece(piece); if (!Ready(t)) waits.Add(t); else kinds[t].Mats.Add(how); }
            int stage = View.Beds.Stage(b); Put(View.Beds.Thirsty(b) ? 0 : 1, at); for (int k = 0; k < Ownbed.PLOTS; k++) if (b.Kinds[k] != Ownbed.BARE) Put(Flowerbeds.Plant(b.Kinds[k], stage), at * Stands(b.C, k, b.Kinds[k], 1));
        }
        // the one the player stands at: its plants come up and go (Bedplay)
        void Beside()
        {
            var p = View.Bedside; if (p == null || bedding == null || View.Land.Obj[p.C] != Flowerbeds.KIND) return; View.Decor.Pose(p.C, out double x, out double y, out double z, out double rot); var at = At(x, y, z, rot, Vector3.one); void Put(int piece, Matrix4x4 how) { int t = Piece(piece); if (Ready(t)) Draws.One(kinds[t].Mesh, how, mat, 0); }
            Put(p.Wet ? 1 : 0, at); for (int k = 0; k < Ownbed.PLOTS; k++) { double s = p.Size(k); if (s > .02) Put(Flowerbeds.Plant(p.Kind[k], p.Stage[k]), at * Stands(p.C, k, p.Kind[k], s)); }
        }
        // the rain waters them; whether they have to be drawn anew
        bool Growing()
        {
            if (bedding == null || View.Beds == null || Time.unscaledTime < bedsNext) return false; bedsNext = Time.unscaledTime + 1; if ((View.Weather.IsRain || View.Weather.Cur == "storm") && View.Weather.K > .6) View.Beds.Rain(); int now = View.Beds.Seen() * 31 + (View.Bedside?.C ?? -1); if (now == bedsSeen) return false; bedsSeen = now; return true;
        }

        static Matrix4x4 At(double x, double y, double z, double rot, Vector3 scale) =>
            Matrix4x4.TRS(LandView.ToWorld(x, y, z), Quaternion.Euler(0, -(float)(rot * Mathf.Rad2Deg), 0), scale);

        // step U969: the crowns of the tree houses and of the trees with a swing, for ViewLine
        public int Placed { get; private set; }
        public void Into(ViewLine sight)
        {
            void Put(int t, List<Matrix4x4> all) { string name = "dec_" + t; if (Boughs.Tops(name) == null) return; foreach (var m in all) { Vector3 at = m.GetColumn(3), way = m.GetColumn(0); sight.Crowns(name, at.x, at.y, -at.z, System.Math.Atan2(way.z, way.x), way.magnitude); } }
            foreach (var kv in kinds) { Put(kv.Key, kv.Value.Mats); Put(kv.Key, kv.Value.Cold); } foreach (var kv in dyed) { Put(kv.Key.t, kv.Value.Mats); Put(kv.Key.t, kv.Value.Cold); }
        }

        readonly HashSet<int> waits = new HashSet<int>();      // step U1082: the kinds that stand there and are still being made
        void Place()
        {
            Placed++;
            foreach (var k in kinds.Values) { k.Mats.Clear(); k.Cold.Clear(); } foreach (var k in dyed.Values) { k.Mats.Clear(); k.Cold.Clear(); }
            var land = View.Land; var decor = View.Decor;
            int hive = View.Honeylife?.Hive ?? -1;      // step U1273: a beehive whose honey is just being taken is drawn by the scene
            for (int c = 0; c < land.N; c++)
            {
                int t = land.Obj[c];
                if (t < 10 || t == Folk.T_ROCKER || c == decor.Lifted || c == hive) continue; if (clads && t == Flowerbeds.KIND && bedding != null && (View.Bedside?.C == c || View.Beds?.At(c) != null)) { if (View.Bedside?.C != c) { decor.Pose(c, out double bx, out double by, out double bz, out double br); Bedded(View.Beds.At(c), At(bx, by, bz, br, Vector3.one)); } continue; } int dye = land.Dye[c], sort = clads && t == Flowerbeds.KIND ? Flowerbeds.At(c, land.W) : 0; if (sort > 0) t = BEDS - sort; if (!Ready(t)) { waits.Add(t); continue; } if (t == 14 && !Ready(-1)) { waits.Add(-1); continue; } var k = Of(t, dye); if (k == null) continue;
                decor.Pose(c, out double x, out double y, out double z, out double rot); bool cold = clads && land.Cold(c) && Snowcaps.Carries(land.Obj[c]); var mats = cold ? k.Cold : k.Mats;
                if (t == 14)
                {
                    mats.Add(At(x, y, z, 0, Vector3.one));
                    if (Of(-1, dye) is Kind rail) foreach (var r in decor.Rails(c)) (cold ? rail.Cold : rail.Mats).Add(At(x, y, z, r[0], new Vector3((float)r[1], 1, 1)));
                }
                else mats.Add(At(x, y, z, rot, Vector3.one));
            }
        }

        // step U697: a picture of each decoration for the catalogue
        Pictures pictures; Material paint;
        public Texture Preview(string key) => (pictures ??= new Pictures(Picture, 330, side: 192) { Ready = Drawable }).Get(key);
        bool Drawable(string key) { int at = key.IndexOf('#'); return !View.Decor.Kinds.TryGetValue(at > 0 ? key.Substring(0, at) : key, out var d) || Ready(d.t) && (d.t != 14 || Ready(-1)); }
        (Mesh, Material) Picture(string key)
        {
            int at = key.IndexOf('#'), dye = at > 0 ? int.Parse(key.Substring(at + 1)) : 0; if (at > 0) key = key.Substring(0, at); if (!View.Decor.Kinds.TryGetValue(key, out var d) || !(Of(d.t, dye) is Kind k)) return (null, null);
            if (paint == null) { var art = View.GetComponent<HeadlandArt>(); paint = Pictures.Paint(clads ? HeadlandArt.Woven : null, true); }
            return (Composed(d.t, k.Whole, dye), paint);
        }
        // what their own views draw on some of them, at rest: a fence is two posts and the rail, a pinwheel has its wheel, a carousel its roof …
        readonly Dictionary<int, Mesh> composed = new Dictionary<int, Mesh>();
        Mesh Composed(int t, Mesh whole, int dye)
        {
            int id = t + dye * 1000; if (composed.TryGetValue(id, out var done)) return done;
            var hen = View.GetComponent<HenView>(); var play = View.GetComponent<PlaygroundView>(); var L = new List<(Mesh m, Matrix4x4 at)> { (whole, Matrix4x4.identity) };
            void Put(Mesh m, float x, float y, float z, float turn = 0, float wide = 1, float high = 1, float lean = 0) { if (m != null) L.Add((m, Matrix4x4.TRS(new Vector3(x, y, z), Quaternion.Euler(lean, turn, 0), new Vector3(wide, high, 1)))); }
            // step U778: the live parts in place of the exported ones, once their views have them
            bool Bare(bool ready) { if (ready && clads) L[0] = (Of(t, dye).Mesh, Matrix4x4.identity); return ready && clads; }
            Mesh Part(string name) => hen != null ? hen.SceneMesh(name) : null;
            if (t == 14 && Of(-1, dye) is Kind rail) { Put(whole, .9f, 0, 0); Put(rail.Mesh, 0, 0, 0, 0, 1.8f); }
            else if (t == WindDecor.T_VANE) Put(Part("rs_wnd_vane"), 0, .95f, 0, 20);
            else if (t == WindDecor.T_PINWHEEL) Put(Part("rs_wnd_pin"), 0, .64f, -.03f);
            else if (t == WindDecor.T_BELL) { Bare(Part("rs_wnd_bell") != null); Put(Part("rs_wnd_bell"), 0, WindDecor.BELL_UP, 0); }
            else if (t == Rides.T_HORSE) { var rides = View.GetComponent<RidesView>(); if (Bare(rides != null && rides.Horse != null)) Put(rides.Horse, 0, 0, 0); }
            else if (t == Pens.T_GOAT) { var pens = View.GetComponent<PenView>(); if (Bare(pens != null && pens.Goat != null)) { Put(pens.Goat, .3f, 0, 0); Put(pens.Head, .3f, .2f, -.1f, 0, 1, 1, -28.6f); } }
            else if (t == Pens.T_HUTCH) { var pens = View.GetComponent<PenView>(); if (Bare(pens != null && pens.Rabbit(0) != null)) { Put(pens.Rabbit(0), .12f, 0, -.16f, 150); Put(pens.Rabbit(2), -.14f, 0, -.22f, 205); Put(pens.Rabbit(3), .10f, 0, .16f, 60); } }      // step U1037
            else if (t == Folk.T_TELESCOPE) { var tube = View.GetComponent<PastimeView>(); if (Bare(tube != null && tube.Tube != null)) { Mesh yoke = null; bool made = Moving("spyglass", out var glass, out _) && Moving("scopeyoke", out yoke, out _); if (made) Put(yoke, 0, .37f, 0); Put(made ? glass : tube.Tube, 0, .37f, 0, 0, 1, 1, 28.6f); } }
            else if (t == WindDecor.T_SUNFLOWERS) foreach (var b in WindDecor.BED) { Put(Part("rs_wnd_stem"), (float)b[0], .06f, -(float)b[1], 0, 1, .85f); Put(Part("rs_wnd_head"), (float)b[0], .91f, -(float)b[1], -30); }
            else if (t == PumpkinPatch.T_PUMPKINS) for (int k = 0; k < PumpkinPatch.SPOTS.Length; k++) { var s = PumpkinPatch.SPOTS[k]; Put(Part("rs_pmk_ripe"), (float)s[0], .092f, -(float)s[1], k * 130, (float)s[2], (float)s[2]); }      // step U1067
            else if (t == Kids.T_CAROUSEL && play != null) Put(play.Top, 0, 0, 0);
            else if (t == Kids.T_SEESAW && play != null) Put(Moving("sawplank", out var plank, out _) ? plank : play.Beam, 0, .22f, 0);
            var o = L.Count > 1 ? Join(L) : whole; if (o != whole || dye == 0) composed[id] = o; return o;
        }

        // one mesh of several; those Core/Cladding has not seen are marked plain (the colour's alpha 0)
        internal static Mesh Join(List<(Mesh m, Matrix4x4 at)> parts)
        {
            var v = new List<Vector3>(); var n = new List<Vector3>(); var c = new List<Color>(); var uv = new List<Vector2>(); var on = new List<Vector4>(); var t = new List<int>(); var its = new List<Vector4>();
            foreach (var (m, at) in parts)
            {
                Forge.Wake(m); int from = v.Count; its.Clear(); m.GetUVs(1, its); var flat = m.uv; bool clad = its.Count == m.vertexCount && flat != null && flat.Length == its.Count;      // an animal has the marks of its legs there and no uv (step U865: the picture of the goat's pen)
                foreach (var p in m.vertices) v.Add(at.MultiplyPoint3x4(p)); foreach (var p in m.normals) n.Add(at.MultiplyVector(p).normalized); foreach (var q in m.colors) c.Add(new Color(q.r, q.g, q.b, clad ? q.a : 0));
                for (int k = 0; k < m.vertexCount; k++) { on.Add(clad ? its[k] : new Vector4(0, 0, 0, 1)); uv.Add(clad ? flat[k] : Vector2.zero); } foreach (int k in m.triangles) t.Add(k + from);
            }
            var o = new Mesh { name = "Decoration picture" }; o.SetVertices(v); o.SetNormals(n); o.SetColors(c); o.SetUVs(0, uv); o.SetUVs(1, on); o.triangles = t.ToArray(); o.RecalculateBounds(); return o;
        }
        void OnDestroy() { pictures?.Destroy(); foreach (var m in moving.Values) if (m != null) Destroy(m); if (paint != null) Destroy(paint); foreach (var kv in composed) if (kv.Value != null && kv.Value.name == "Decoration picture") Destroy(kv.Value); }

        void LateUpdate()
        {
            pictures?.Update();
            if (!begun) { Order(); foreach (var kv in kinds) if (kv.Value.Job != null) Land(kv.Key, kv.Value); } bool come = waits.Count > 0; if (come) { waits.RemoveWhere(t => Ready(t)); come = waits.Count == 0; }      // all are asked for before the first one is waited for
            int opened = View.Honeylife?.Hive ?? -1; if (View.Land.SetVersion != objSeen || View.GroundVersion != groundSeen || come || Growing() || opened != hiveSeen)
            { hiveSeen = opened; objSeen = View.Land.SetVersion; groundSeen = View.GroundVersion; Place(); }
            begun = true;
            foreach (var k in kinds.Values) Draw(k); foreach (var k in dyed.Values) Draw(k);
            Rockers(); Swings(); Beside();
            Ghost();
        }
        SiteView houses; int hiveSeen = -1;
        void Draw(Kind k)
        {
            Draw(k.Mesh, k.Mats); if (k.Cold.Count > 0) Draw(houses != null ? houses.Capped(k.Mesh, Snowcaps.SMALL) : k.Mesh, k.Cold);
        }
        void Draw(Mesh mesh, List<Matrix4x4> at)
        {
            for (int a = 0; a < at.Count; a += batch.Length)
            {
                int m = Mathf.Min(batch.Length, at.Count - a);
                at.CopyTo(a, batch, 0, m);
                Draws.Instanced(mesh, 0, mat, batch, m, null, ShadowCastingMode.On, true);
            }
        }

        // updateRockers' matrices: on its cell, raised .6 (1 - cos a) and tipped by a about its own x (rotation order YXZ)
        void Rockers()
        {
            var folk = View.Folk; int left = 1;      // the colours they have been given (step U867), one bit each
            for (int dye = 0; left >> dye != 0; dye++)
            {
                int m = 0; if ((left >> dye & 1) == 0) continue;
                foreach (int c in folk.RockCells())
                {
                    int own = Dyes.Colour(View.Land.Dye[c]) < 0 ? 0 : View.Land.Dye[c]; left |= 1 << own; if (own != dye || m >= batch.Length) continue;
                    View.Decor.Pose(c, out double x, out double y, out double z, out double rot);
                    double a = folk.RockA.TryGetValue(c, out double v) ? v : 0;
                    var q = Quaternion.AngleAxis(-(float)(rot * Mathf.Rad2Deg), Vector3.up) * Quaternion.AngleAxis(-(float)(a * Mathf.Rad2Deg), Vector3.right);
                    batch[m++] = Matrix4x4.TRS(LandView.ToWorld(x, y + .6 * (1 - System.Math.Cos(a)), z), q, Vector3.one);
                }
                if (m > 0 && Of(Folk.T_ROCKER, dye) is Kind k) Draws.Instanced(k.Mesh, 0, mat, batch, m, null, ShadowCastingMode.On, true);
            }
        }

        // step U1024: what moves on a decoration, made like the rest of it; false: the page's own is drawn
        readonly Dictionary<string, Mesh> moving = new Dictionary<string, Mesh>();
        public bool Moving(string name, out Mesh mesh, out Material with) { mesh = null; with = mat; if (!clads) return false; if (!moving.TryGetValue(name, out mesh)) moving[name] = mesh = SiteView.Make(name); return mesh != null; }
        // the boards of the swings (Core/Swings), turned about their bar
        void Swings()
        {
            int m = 0; var folk = View.Folk; if (!clads) return;
            foreach (int c in folk.CellsOf(Folk.T_SWING))
            {
                if (m >= batch.Length || c == View.Decor.Lifted || View.Lands.Hidden(c)) continue; View.Decor.Pose(c, out double x, out double y, out double z, out double rot); double a = folk.SwingA.TryGetValue(c, out var s) ? s.Ang : 0; const float BAR = (float)Herds.SWING_BAR;
                batch[m++] = Matrix4x4.TRS(LandView.ToWorld(x, y, z), Quaternion.AngleAxis(-(float)(rot * Mathf.Rad2Deg), Vector3.up), Vector3.one) * Matrix4x4.TRS(new Vector3(0, BAR, 0), Quaternion.AngleAxis(-(float)(a * Mathf.Rad2Deg), Vector3.right), Vector3.one) * Matrix4x4.Translate(new Vector3(0, -BAR, 0));
            }
            if (m > 0 && Moving("swingboard", out var mesh, out var with)) Draws.Instanced(mesh, 0, with, batch, m, null, ShadowCastingMode.On, true);
        }

        // dragShow: the decoration over the cell under the finger, .32 above the ground (or the water), and the ring
        void Ghost()
        {
            var decor = View.Decor; var land = View.Land;
            int c = decor.Over;
            if (decor.Lifted < 0 || c < 0 || !(Of(decor.LiftedT, land.Dye[decor.Lifted]) is Kind k)) return;
            decor.Pose(c, out double x, out _, out double z, out _);
            double y = System.Math.Max(land.CurY[c], LandShape.WATER);
            Draws.One(k.Whole, At(x, y + .32, z, decor.HoverRot(c), Vector3.one), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            if (ring == null) return;
            var col = Lin(decor.OverWhy.Length > 0 ? 0xff7d63 : 0x8be28a); col.a = .9f;
            ringMat.SetVector(ColorId, col);
            Draws.One(ring, At(x, y + .06, z, 0, Vector3.one), ringMat, 0, null, 0, null, ShadowCastingMode.Off, false);
        }

        // THREE.RingGeometry(inner, outer, segments).rotateX(-PI/2): a flat ring facing up
        internal static Mesh Ring(float a, float b, int n)
        {
            var v = new Vector3[2 * (n + 1)]; var t = new int[6 * n];
            for (int q = 0; q <= n; q++)
            {
                float ang = q * 2 * Mathf.PI / n, cs = Mathf.Cos(ang), sn = Mathf.Sin(ang);
                v[2 * q] = new Vector3(a * cs, 0, a * sn); v[2 * q + 1] = new Vector3(b * cs, 0, b * sn);
            }
            for (int q = 0; q < n; q++)
            {
                int o = 2 * q;
                t[6 * q] = o; t[6 * q + 1] = o + 2; t[6 * q + 2] = o + 1;
                t[6 * q + 3] = o + 1; t[6 * q + 4] = o + 2; t[6 * q + 5] = o + 3;
            }
            var m = new Mesh { vertices = v, triangles = t };
            m.RecalculateBounds();
            return m;
        }

        static Color Lin(int h) => new Color(((h >> 16) & 255) / 255f, ((h >> 8) & 255) / 255f, (h & 255) / 255f).linear;
    }
}
