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
        public static bool Long(Building b) => b.T == "school" || b.T == "inn" || b.T == "nhall" || b.T == "stable";      // a room twice as long as those of the houses
        public bool CanLook(Building b) => clads && b != null && (b.T == "house" || b.T == "school" || b.T == "museum" || b.T == "inn" || b.T == "hall" || b.T == "nhall" || Crafts(b) || High(b)) && b.Done && !b.Ruin && Called(b) != null;
        public bool Yards(Building b) => clads && b != null && b.Done && !b.Ruin && (b.T == Teahouse.KIND && View.Tealife != null || b.T == Wayboard.KIND && View.Camplife != null || b.T == Fableyard.KIND && View.Fables != null || b.T == Ringyard.KIND && View.Rings != null || b.T == Grovetable.KIND && View.Dinners != null || b.T == Vatyard.KIND && View.Vats != null || b.T == Marketstall.KIND && View.Stallkeepers != null || b.T == Shipwrights.KIND && View.Shipwrights != null || b.T == Cruise.KIND && View.Cruise != null || b.T == Shorecast.KIND && View.Shorecast != null);      // steps U1228, U1229 (Runtime/YardPanel)
        public string RoomKind(Building b) => (CanLook(b) || Yards(b)) && !View.Lands.Hidden(View.Land.Idx(b.I, b.J)) ? Peeks.Kind(b, b.T == "house" && HutWindows.Is(Called(b))) : null;      // step U1199 (Core/Peeks)
        // step U1193: the hall is drawn by BuildingView with a model of its own; looked into, that takes the material and the mesh of the house that is cut
        const string HALL = "bld_hall"; string Called(Building b) => b.T == "hall" ? hall != null ? HALL : null : NameOf(b); BuildingView stood;
        bool Whole(string called, out Mesh m) { if (called != HALL) return begun ? Ready(called, out m) : Model(called, out m); m = hall; if (!Raw.Contains(hall)) return true; var k = Ask(HALL, hall); if (begun && Forge.Beside && !k.Job.Done) return false; Land(k); return true; }
        // null: it cannot be looked into
        public Rooms.Plan RoomOf(Building b)
        {
            if (!CanLook(b) || !(Called(b) is string called) || !Whole(called, out var m)) return null; if (High(b)) return Faced(b); if (rooms.TryGetValue(m, out var p)) return p;
            if (called == HALL) return rooms[m] = Rooms.Sample(called); var w = Walls(b); return rooms[m] = w == null ? null : Rooms.Measure(Own(b) ?? new OwnHouse(called, w, null), called);
        }

        // one house that is open, or on its way there or back
        sealed class Inside
        {
            public Building B; public Rooms.Plan P; public Matrix4x4 At; public Vector3 Mid, U, W; public float Top, Roof; public readonly float[] High; public bool Open = true;
            public Material House, Painted, Things; public readonly Material[] Wall = new Material[4]; public Mesh Floor, In, Post, Shell, Bare, Quilt, Blanket, Swing, Hand; public Mesh[] Props; public Pads.Cellar Cellar; public Hands.Job Job, Anew; public List<Sheet> Made, Next; public int Wants = -1; public int[] Rest;      // Shell: the house as it is drawn; Bare: the same without the posts of its porch, Rest: its triangles
            public readonly Mesh[] Side = new Mesh[4], Cap = new Mesh[4]; public Inside(Rooms.Plan p) { P = p; High = new float[p.Round ? Rooms.SIDES : 4]; }      // a round hut: ten walls of one mesh, Side[0], and one cap for each
        }
        readonly List<Inside> open = new List<Inside>(); static readonly int CutYard = Shader.PropertyToID("_CutYard"), CutAt = Shader.PropertyToID("_CutAt"), CutWay = Shader.PropertyToID("_CutWay"), CutHalf = Shader.PropertyToID("_CutHalf"), CutHigh = Shader.PropertyToID("_CutHigh"), CutRoof = Shader.PropertyToID("_CutRoof");
        const float OUT = .29f, FALLS = 1.7f, TURNS = 1.5f;      // how high what is outside stays; how quickly the cut comes down and a wall goes up or down
        Inside InsideOf(Building b) { foreach (var o in open) if (o.B == b) return o; return null; }

        // the house whose roof is off: it is opened, and any other one closed; null: all of them are closed
        public Building Opened { get; private set; }
        public bool OpenUp(Building b)
        {
            var p = b == null ? null : Rooms.Furnished(RoomOf(b), View.Sites, b); if (b != null && InsideOf(b) is Inside stale && stale.P.Pic != (b.Pic > 0)) Shut(stale); foreach (var o in open) o.Open = o.B == b; Opened = p == null ? null : b; if (p == null || InsideOf(b) != null) return p != null; if (p.Show && View.Folk.Journal != null) p.Finds = (int[])View.Folk.Journal.Finds.Clone(); if (p.Show) p.Stones = Geodebook.Read(PlayerPrefs.GetString(EarthTool.STONES, "")).Mask; if (p.Rule) { p.Land = Rooms.Relief.Take(View.Land, View.Lands, View.Sites.List, b.I, b.J); p.Coins = View.Sites.Campaign.Active ? View.Sites.Campaign.Waiting(View.Sites.NowSeconds()) : 0; }      // step U1191: the cases show what was found until now
           
            var at = Stand(b, out var way); var one = new Inside(p) { B = b, At = Matrix4x4.TRS(at, way, Vector3.one) * Matrix4x4.Rotate(Quaternion.Euler(0, -(float)(p.Turn * Mathf.Rad2Deg), 0)) * Matrix4x4.Translate(LandView.ToWorld(p.Cu, p.Floor, p.Cw)) };
            one.Mid = one.At.MultiplyPoint3x4(Vector3.zero); { var right = one.At.MultiplyVector(Vector3.right); double half = (p.Round ? Rooms.HUTR : 0) + Rooms.THICK; if (!p.Tower) View.Dig(one.Cellar = new Pads.Cellar { X = one.Mid.x, Z = -one.Mid.z, Cos = right.x, Sin = -right.z, A = p.Round ? half : p.A + half, B = p.Round ? half : p.B + half, Y = one.Mid.y }, true); Draws.Open(one.Cellar, true); } one.U = one.At.MultiplyVector(Vector3.right); one.W = one.At.MultiplyVector(Vector3.back); one.Top = one.Roof = Mathf.Max((float)Rooms.TALL + .1f, (float)Tall(b) + .15f - (float)p.Floor); for (int k = 0; k < one.High.Length; k++) one.High[k] = one.Top;
            one.House = new Material(mat) { name = "Cut house" }; if (art != null && art.Surface != null) one.Painted = new Material(art.Surface) { name = "Cut painted house" }; one.Things = new Material(mat) { name = "Things in a house" }; if (p.Class) foreach (var m in new[] { one.House, one.Painted }) if (m != null) m.SetVector(CutYard, new Vector4((float)Rooms.YARD, 0, 0, 0)); if (p.Tap || p.Plays || p.Bakes || p.Weaves || p.Carves || p.Horses || p.Irons || p.Boards) foreach (var m in new[] { one.House, one.Painted }) if (m != null) m.SetVector(CutYard, p.Boards ? new Vector4(0, 0, (float)Rooms.SAWYARD, 0) : new Vector4(0, (float)(p.Irons ? Rooms.SMITHYARD : p.Horses ? Rooms.BARNYARD : p.Carves ? Rooms.TIMBERYARD : p.Weaves ? Rooms.WOOLYARD : p.Bakes ? Rooms.BREADYARD : p.Plays ? Rooms.SQUAREFAR : Rooms.YARDFAR), 0, 0)); for (int k = 0; k < 4; k++) one.Wall[k] = new Material(mat) { name = "Cut wall" };
            // the room and what is in it are shaped beside the game (Hands); until they are there the roof stays on
            var called = Called(b); Mesh shell = !Whole(called, out var bare) ? null : called == HALL ? bare : Snowed(b, Coat(b, bare)); var corners = shell != null && shell.isReadable ? shell.vertices : null; var faces = corners != null ? shell.triangles : null; one.Shell = shell; bool dim = gamma;
            one.Job = Hands.Begin("a room", () =>
            {
                Sheet Make(string name, System.Action<Sculpt> draw) { var s = Shaping(); draw(Into(s)); var sheet = new Sheet { name = name }; Leaf(sheet, Shaped(s)); return sheet; }
                if (p.Tower) { var all = p.Stars ? Starsheets(Make, p) : p.Mill ? Gristsheets(Make, p) : Lighthouse(Make, p); foreach (int k in new[] { 1, 3 }) Kindle(all[k], dim, new List<Quayside.Light>()); Kindle(all[1], dim, new List<Quayside.Light>(), Herds.ROOMFIRE); Curls(dim); Bared(); one.Made = all; return; }
                var made = new List<Sheet> { Make("Room floor", m => Herds.Roomfloor(m, p)), Make("Room things", m => Herds.Roomthings(m, p)), Make("Room post", m => { if (p.Round) Herds.Hutpole(m); else Herds.Roompost(m, p); }) }; if (p.Round) { made.Add(Make("Room wall", m => Herds.Hutwalls(m, p))); made.Add(Make("Room cap", m => Herds.Hutcap(m))); } else for (int k = 0; k < 4; k++) { int side = k; made.Add(Make("Room wall", m => Herds.Roomwall(m, p, side))); made.Add(Make("Room cap", m => Herds.Roomcap(m, p, side))); }
                if (p.Rule) { made.Add(Make("Clock pendulum", Herds.Clockbob)); made.Add(Make("Clock hand", Herds.Clockhand)); } if (p.Plays) { foreach (int e in new[] { -1, 1 }) made.Add(Make("Curtain", m => Herds.Curtainhalf(m, e))); for (int k = 0; k < Rooms.ROLLS.Length; k++) { int row = k; made.Add(Make("Stage waves", m => Herds.Stagewaves(m, row))); } made.Add(Make("Paper moon", Herds.Papermoon)); made.Add(Make("Stage fence", Herds.Stagefence)); made.Add(Make("Stage ship", Herds.Stageship)); } if (p.Bakes) Breadforms(Make, made); if (p.Weaves) Loomforms(Make, made); if (p.Carves) Joinforms(Make, made); if (p.Horses) Barnforms(Make, made); if (p.Irons) Ironforms(Make, made, dim); if (p.Boards) Sawforms(Make, made); if (p.Stores) Depotforms(Make, made); if (p.Tills) Bankforms(Make, made); bool lived = p.Lived; if (lived) made.Add(Make("Room quilt", m => Herds.Roomcover(m, p, true))); if (!p.Small && lived) made.Add(Make("Room blanket", m => Herds.Roomcover(m, p, false))); if (p.Round) { if (pollyDrafts == null) { var bird = new Draft[POLLY.Length]; for (int k = 0; k < bird.Length; k++) bird[k] = BuildingView.Own(POLLY[k], dim); pollyDrafts = bird; } } else Curls(dim);
                Kindle(made[1], dim, new List<Quayside.Light>()); Kindle(made[1], dim, new List<Quayside.Light>(), Herds.ROOMFIRE); one.Made = made; Bared();
            void Bared()
            {
                if (corners == null) return; var xyz = new float[corners.Length * 3]; for (int k = 0; k < corners.Length; k++) { xyz[k * 3] = corners[k].x; xyz[k * 3 + 1] = corners[k].y; xyz[k * 3 + 2] = -corners[k].z; } var post = Rooms.Posts(xyz, faces, p, p.Tower ? Rooms.LIGHTSTUB + .02 : OUT); var rest = new List<int>(); for (int t = 0; t < post.Length; t++) if (!post[t]) { rest.Add(faces[t * 3]); rest.Add(faces[t * 3 + 1]); rest.Add(faces[t * 3 + 2]); } if (rest.Count < faces.Length) one.Rest = rest.ToArray();
            }
            });
            open.Add(one); return true;
        }
        void Curls(bool dim) { if (catDrafts != null) return; var cat = new Draft[CATS.Length]; for (int k = 0; k < cat.Length; k++) cat[k] = BuildingView.Own(CATS[k], dim); catDrafts = cat; }
        // what was shaped beside the game becomes the room; false: not yet
        bool Furnished(Inside o)
        {
            if (o.Floor != null) { Redressed(o); return true; } if (o.Job == null || Forge.Beside && !o.Job.Done) return false; bool well = Hands.Need(o.Job) && o.Made != null; o.Job = null; if (!well) return false; var made = o.Made; o.Made = null;
            o.Floor = made[0].Build(); o.In = made[1].Build(); if (o.P.Tower) { o.Side[0] = made[2].Build(); o.Props = new Mesh[made.Count - 3]; for (int k = 0; k < o.Props.Length; k++) o.Props[k] = made[3 + k].Build(); } else o.Post = made[2].Build(); for (int k = 0; k < (o.P.Tower ? 0 : o.P.Round ? 1 : 4); k++) { o.Side[k] = made[3 + 2 * k].Build(); o.Cap[k] = made[4 + 2 * k].Build(); } if (o.P.Rule) { o.Swing = made[11].Build(); o.Hand = made[12].Build(); } else if (o.P.Tower) { } else if (o.P.Plays || o.P.Bakes || o.P.Weaves || o.P.Carves || o.P.Horses || o.P.Irons || o.P.Boards || o.P.Stores || o.P.Tills) { o.Props = new Mesh[made.Count - 11]; for (int k = 0; k < o.Props.Length; k++) o.Props[k] = made[11 + k].Build(); } else { if (made.Count > 11) o.Quilt = made[11].Build(); if (made.Count > 12) o.Blanket = made[12].Build(); } if (catMesh == null && catDrafts != null) { catMesh = new Mesh[CATS.Length]; for (int k = 0; k < CATS.Length; k++) catMesh[k] = catDrafts[k].Build(); } if (pollyMesh == null && pollyDrafts != null) { pollyMesh = new Mesh[POLLY.Length]; for (int k = 0; k < POLLY.Length; k++) pollyMesh[k] = pollyDrafts[k].Build(); } if (o.Rest != null && o.Shell != null) { o.Bare = Copy(o.Shell, o.Shell.colors); o.Bare.triangles = o.Rest; o.Rest = null; } return true;
        }
        // step U1222: the same room as the player likes it now (Core/Homestyle): its walls and things are shaped anew beside the game, and then they change places with the old ones
        public void Redress(Building b) { var o = InsideOf(b); if (o == null || !Homestyle.Goes(o.P) && !o.P.Class || o.Floor == null) return; o.Wants = b.Taste; Redressed(o); }
        void Redressed(Inside o)
        {
            if (o.Anew != null)
            {
                if (Forge.Beside && !o.Anew.Done) return; bool well = Hands.Need(o.Anew) && o.Next != null; o.Anew = null; var next = o.Next; o.Next = null; if (!well) return; int q = 0; Mesh Swap(Mesh old) { if (old != null) Destroy(old, LAST); return next[q++].Build(); }
                o.In = Swap(o.In); for (int k = 0; k < (o.P.Round ? 1 : 4); k++) o.Side[k] = Swap(o.Side[k]); if (o.Quilt != null) o.Quilt = Swap(o.Quilt); if (o.Blanket != null) o.Blanket = Swap(o.Blanket);
            }
            if (o.Wants < 0) return; o.P.Taste = o.Wants; o.Wants = -1; var p = o.P.With(o.P.Furn, o.P.Cloth, o.P.Gifts); bool dim = gamma, quilt = o.Quilt != null, blanket = o.Blanket != null; o.Anew = Hands.Begin("a room anew", () =>
            {
                Sheet Make(string name, System.Action<Sculpt> draw) { var s = Shaping(); draw(Into(s)); var sheet = new Sheet { name = name }; Leaf(sheet, Shaped(s)); return sheet; }
                var made = new List<Sheet> { Make("Room things", m => Herds.Roomthings(m, p)) }; if (p.Round) made.Add(Make("Room wall", m => Herds.Hutwalls(m, p))); else for (int k = 0; k < 4; k++) { int side = k; made.Add(Make("Room wall", m => Herds.Roomwall(m, p, side))); } if (quilt) made.Add(Make("Room quilt", m => Herds.Roomcover(m, p, true))); if (blanket) made.Add(Make("Room blanket", m => Herds.Roomcover(m, p, false)));
                Kindle(made[0], dim, new List<Quayside.Light>()); Kindle(made[0], dim, new List<Quayside.Light>(), Herds.ROOMFIRE); o.Next = made;
            });
        }
        const float LAST = .5f;      // step U1212: the house has been drawn for this frame with the material of the cut, and it was gone before the picture was: for one frame the whole house was pink
        void Shut(Inside o)
        {
            Unhang(o); open.Remove(o); View.Dig(o.Cellar, false); Draws.Open(o.Cellar, false); if (o.P.Rule) Stood()?.Cut(null, null); if (o.Props != null) foreach (var m in o.Props) Destroy(m); if (o.Swing != null) Destroy(o.Swing); if (o.Hand != null) Destroy(o.Hand); if (o.Bare != null) Destroy(o.Bare, LAST); Destroy(o.House, LAST); if (o.Painted != null) Destroy(o.Painted, LAST); Destroy(o.Things, LAST); foreach (var w in o.Wall) Destroy(w); Destroy(o.Floor); Destroy(o.In); if (o.Post != null) Destroy(o.Post); foreach (var m in o.Side) Destroy(m); foreach (var m in o.Cap) Destroy(m);
        }

        BuildingView Stood() => stood != null ? stood : stood = View.GetComponent<BuildingView>();
        // step U1193: the tower's clock goes: its pendulum swings once in two seconds, its hands show the hour of the day
        void Ticks(Inside o)
        {
            if (o.Swing == null) return; void Lay(Mesh m, Matrix4x4 at) => Draws.One(m, at, o.Things, 0, null, 0, null, ShadowCastingMode.On, true); var from = Rooms.Pendulum(); var dial = Rooms.Dial(); var now = System.DateTime.Now; float minutes = now.Minute + now.Second / 60f, hours = now.Hour % 12 + minutes / 60;
            Lay(o.Swing, o.At * Matrix4x4.TRS(LandView.ToWorld(from[0], from[1], from[2]), Quaternion.AngleAxis(5.6f * Mathf.Sin(Time.time * Mathf.PI), Vector3.forward), Vector3.one));
            Lay(o.Hand, o.At * Matrix4x4.TRS(LandView.ToWorld(dial[0], dial[1], dial[2]), Quaternion.AngleAxis(-6 * minutes, Vector3.forward), Vector3.one)); Lay(o.Hand, o.At * Matrix4x4.TRS(LandView.ToWorld(dial[0], dial[1], dial[2] - .0010), Quaternion.AngleAxis(-30 * hours, Vector3.forward), new Vector3(1.35f, .66f, 1)));
        }

        // step U1194: the curtain as far as it is drawn, and the things of the number that is played: the waves roll to and fro, the ship rocks, the moon swings on its threads
        void Stages(Inside o)
        {
            var show = View.AtHome != null && View.AtHome.P == o.P ? View.AtHome.Show : null; if (o.Props == null) return; void Lay(Mesh m, Matrix4x4 at) => Draws.One(m, o.At * at, o.Things, 0, null, 0, null, ShadowCastingMode.On, true); double t = Time.time;
            float drawn = Mathf.SmoothStep(0, 1, show != null ? (float)show.Curtain : 0), wide = Mathf.Lerp((float)Rooms.POSTU - .004f, .165f, drawn), sway = .10f * Mathf.Sin(Time.time * 1.3f) * (1 - drawn); for (int k = 0; k < 2; k++) Lay(o.Props[k], Matrix4x4.TRS(LandView.ToWorld((k == 0 ? -1 : 1) * (Rooms.POSTU - .006) - (k == 0 ? -1 : 1) * wide, 0, Rooms.STAGEFRONT), Quaternion.identity, new Vector3(wide, 1, 1 + sway)));
            if (show == null || drawn < .001f) return; if (show.Act == Rooms.SHIP)
            {
                for (int k = 0; k < Rooms.ROLLS.Length; k++) Lay(o.Props[2 + k], Matrix4x4.Translate(LandView.ToWorld(.052 * System.Math.Sin(t * (1.05 + .17 * k) + k * 2.1), Rooms.DECK + .006 * System.Math.Sin(t * 1.7 + k), Rooms.ROLLS[k])) * Matrix4x4.Scale(new Vector3(.915f, 1, 1)));
                double roll = HouseLife.Rolling(show.T); Lay(o.Props[7], Matrix4x4.TRS(LandView.ToWorld(.020 * System.Math.Sin(t * .8), Rooms.DECK + .009 + .009 * roll, Rooms.SHIPW), Quaternion.AngleAxis(2.6f * (float)HouseLife.Rolling(show.T + .5), Vector3.forward), Vector3.one));
            }
            else if (show.Act == Rooms.FENCE) Lay(o.Props[6], Matrix4x4.Translate(LandView.ToWorld(0, Rooms.DECK, -.590))); else Lay(o.Props[5], Matrix4x4.TRS(LandView.ToWorld(.010 * System.Math.Sin(t * .9), Rooms.DECK, -.470), Quaternion.AngleAxis(.8f * Mathf.Sin(Time.time * .9f), Vector3.forward), Vector3.one));
        }

        // the walls that stand between the camera and the room go low
        static readonly int RoomSight = Shader.PropertyToID("_RoomSight"), RoomSide = Shader.PropertyToID("_RoomSide"); bool roomy;      // step U1225
        void Cuts(float dt)
        {
            float most = 0; Inside bare = null; foreach (var o in open) if (!o.P.Tower && o.U != Vector3.zero) { float free = 1 - Mathf.Clamp01((o.Roof - (float)Rooms.TALL) / Mathf.Max(.1f, o.Top - (float)Rooms.TALL)); if (free > most) { most = free; bare = o; } }
            if (bare != null || roomy) { Shader.SetGlobalVector(RoomSide, bare == null ? Vector4.zero : new Vector4(bare.U.x, bare.U.z, most, 0)); if (bare != null) Shader.SetGlobalVector(RoomSight, new Vector4(bare.Mid.x, bare.Mid.z, (float)bare.P.Wide / 2, (float)bare.P.Deep / 2)); roomy = bare != null; }
            for (int q = open.Count - 1; q >= 0; q--)
            {
                var o = open[q]; if (!View.Sites.List.Contains(o.B) || !o.B.Done) { if (Opened == o.B) Opened = null; Shut(o); continue; } if (!Furnished(o)) { if (!o.Open) Shut(o); continue; }
                if (o.P.Tower) { if (!Sections(o, dt)) Shut(o); continue; }
                var eye = Camera.main != null ? Camera.main.transform.position - o.Mid : Vector3.back; eye.y = 0; eye = eye.normalized; float tall = (float)Rooms.TALL; bool whole = true; for (int k = 0; k < o.High.Length; k++) whole &= o.High[k] >= tall - .004f;
                if (o.Open) o.Roof = Mathf.Max(tall, o.Roof - dt * FALLS * Mathf.Clamp((o.Roof - tall) * 4 + .15f, .15f, 1)); else if (whole) { o.Roof += dt * FALLS * 1.3f; if (o.Roof >= o.Top) { Shut(o); continue; } }
                for (int k = 0; k < o.High.Length; k++)
                {
                    if (o.Roof > tall + .001f) { o.High[k] = o.Roof; continue; }      // the cut comes down over all of it; then those before the camera go lower, and first they come up again before the roof does
                    var n = o.P.Round ? Mathf.Sin((float)Rooms.Facing(k)) * o.U + Mathf.Cos((float)Rooms.Facing(k)) * o.W : k == 0 ? o.U : k == 1 ? -o.U : k == 2 ? o.W : -o.W; float to = o.Open && !(Hung && k == (o.P.Show ? 1 : Picside(o))) && Vector3.Dot(n, eye) > (o.High[k] < tall * .6f ? .10f : .24f) ? (float)o.P.Low(k) : tall; o.High[k] = Mathf.MoveTowards(o.High[k], to, dt * TURNS * (o.Open ? Mathf.Clamp(Mathf.Abs(o.High[k] - to) * 5 + .1f, .1f, 1) : 1.4f));
                }
                float up = Mathf.Clamp01((o.Roof - tall) / Mathf.Max(.1f, o.Top - tall)); var mid = new Vector4(o.Mid.x, o.Mid.y, o.Mid.z, 1); var way = new Vector4(o.U.x, o.U.z, o.W.x, o.W.z); var half = new Vector4((float)o.P.Wide / 2, (float)o.P.Deep / 2, (float)(Rooms.THICK - Rooms.SKIN), Mathf.Lerp(OUT, o.Top, up));
                foreach (var m in new[] { o.House, o.Painted }) if (m != null) { m.SetVector(CutAt, mid); m.SetVector(CutWay, way); m.SetVector(CutHalf, half); m.SetVector(CutHigh, new Vector4(o.High[0], o.High[1], o.High[2], o.High[3])); m.SetVector(CutRoof, new Vector4(o.Roof > tall + .02f ? o.Roof : -.02f, o.P.Logs ? .10f : .045f, Mathf.Lerp(.135f, o.Top, up), 0)); }
                if (o.P.Round) { Encircle(o, mid, way, half); continue; } mid.w = 2; for (int k = 0; k < 4; k++) { o.Wall[k].SetVector(CutAt, mid); o.Wall[k].SetVector(CutHigh, new Vector4(o.High[k], 0, 0, 0)); }
                // a post at each corner, as high as the higher of its walls: there the boards of the lower one end
                if (o.Post != null && o.Roof <= tall + .4f) for (int k = 0; k < 4; k++) { int a = k & 1, c = 2 + (k >> 1); float high = Mathf.Min(tall, Mathf.Max(o.High[a], o.High[c])); Draws.One(o.Post, o.At * Matrix4x4.TRS(LandView.ToWorld((a == 0 ? 1 : -1) * (o.P.A + Rooms.THICK / 2 + .010), 0, (c == 2 ? 1 : -1) * (o.P.B + Rooms.THICK / 2 + .010)), Quaternion.identity, new Vector3(1, high, 1)), o.Things, 0, null, 0, null, ShadowCastingMode.On, true); }
                if (o.P.Rule) { Stood()?.Cut(o.Bare != null && o.Roof <= tall + .02f ? o.Bare : o.Shell, o.Painted != null ? o.Painted : o.House); Ticks(o); }
                if (o.P.Plays) Stages(o); if (o.P.Bakes) Breads(o); if (o.P.Weaves) Looms(o); if (o.P.Carves) Joins(o); if (o.P.Horses) Barns(o); if (o.P.Irons) Irons(o); if (o.P.Boards) Gangs(o); if (o.P.Stores) Depots(o); if (o.P.Tills) Banks1(o);
                void Lay(Mesh m, Material with, Matrix4x4 at) => Draws.One(m, at, with, 0, null, 0, null, ShadowCastingMode.On, true);
                Lay(o.Floor, o.Things, o.At); Lay(o.In, o.Things, o.At); if (o.P.Pot != null && View.Potware != null && View.Potware.Fired(o.P.Pot, out var pot, out var fired)) { var stands = Rooms.Potplace(o.P); Lay(pot, fired, o.At * Matrix4x4.TRS(LandView.ToWorld(stands[0], stands[1], stands[2]), Quaternion.AngleAxis(25, Vector3.up), Vector3.one * (float)Rooms.Potsize(o.P.Pot))); }      // step U1235
                if (o.P.Pic) Hang(o); if (o.B.Loaf != null) Treated(o);      // step U1243
                if (o.P.Tap && Draws.Flames != null) Draws.Flames.Burn(o.At.MultiplyPoint3x4(LandView.ToWorld(Rooms.FIREAT[0], Rooms.FIREAT[1], Rooms.FIREAT[2])), .21f, .16f); for (int k = 0; k < 4; k++) { Lay(o.Side[k], o.Wall[k], o.At); if (o.High[k] < o.Top - .02f && o.Roof <= tall + .4f) Lay(o.Cap[k], o.Things, o.At * Matrix4x4.Translate(new Vector3(0, Mathf.Min(o.High[k], tall), 0))); }
            }
        }
        // step U1189: the same for a hut with ten walls
        static readonly int CutRing = Shader.PropertyToID("_CutRing"), CutRing2 = Shader.PropertyToID("_CutRing2");
        void Encircle(Inside o, Vector4 mid, Vector4 way, Vector4 half)
        {
            float tall = (float)Rooms.TALL; bool down = o.Roof <= tall + .4f; var h = o.High; mid.w = 3; half.x = (float)Rooms.HUTR - .012f; half.y = (float)Rooms.HUTWALL + .012f;
            foreach (var m in new[] { o.House, o.Painted, o.Wall[0] }) { if (m == null) continue; if (m == o.Wall[0]) mid.w = 4; m.SetVector(CutAt, mid); m.SetVector(CutWay, way); m.SetVector(CutHalf, half); m.SetVector(CutHigh, new Vector4(h[0], h[1], h[2], h[3])); m.SetVector(CutRing, new Vector4(h[4], h[5], h[6], h[7])); m.SetVector(CutRing2, new Vector4(h[8], h[9], 0, 0)); }
            void Lay(Mesh m, Material with, Matrix4x4 at) => Draws.One(m, at, with, 0, null, 0, null, ShadowCastingMode.On, true); Lay(o.Floor, o.Things, o.At); Lay(o.In, o.Things, o.At); Lay(o.Side[0], o.Wall[0], o.At); if (!down) return;
            for (int k = 0; k < h.Length; k++)
            {
                float joint = 36 * k * Mathf.Deg2Rad, r = (float)(Rooms.HUTR + Rooms.HUTWALL) / 2 / .951f + .004f; Lay(o.Post, o.Things, o.At * Matrix4x4.TRS(LandView.ToWorld(r * Mathf.Sin(joint), 0, r * Mathf.Cos(joint)), Quaternion.identity, new Vector3(1, Mathf.Min(tall + .02f, Mathf.Max(h[k], h[(k + 9) % 10]) + .012f), 1)));
                if (h[k] < o.Top - .02f) Lay(o.Cap[0], o.Things, o.At * Matrix4x4.Translate(new Vector3(0, Mathf.Min(h[k], tall), 0)) * Matrix4x4.Rotate(Quaternion.AngleAxis(-(float)Rooms.Facing(k) * Mathf.Rad2Deg, Vector3.up)));
            }
        }
        // the room of a house whose roof is off or on its way: from its own frame to the world
        public bool Within(Building b, out Matrix4x4 at, out Rooms.Plan p) { var o = InsideOf(b); at = o != null ? o.At : Matrix4x4.identity; p = o?.P; return o != null; }
        // step U1188: the cat in its ring, whose head rises when it is stroked, and the blankets over the children who sleep; under: how far a child lies under that of the bed and that of the stove
        static readonly string[] CATS = { "own_cat_curl", "own_cat_doze", "own_cat_wake" }; volatile Draft[] catDrafts, pollyDrafts; Mesh[] catMesh, pollyMesh; Material catCoat, pollyCoat;
        static readonly string[] POLLY = { "own_polly_0", "own_polly_1", "own_polly_2", "own_pollybare_0", "own_pollybare_1", "own_pollybare_2", "own_pollywings_0", "own_pollywings_1", "own_pollywings_2" };      // step U1189 (Core/Polly)
        public void Asleep(Building b, HouseLife home)
        {
            var o = InsideOf(b); if (o == null || o.Floor == null) return; float air = 1 + .022f * Mathf.Sin(Time.time * 1.7f);
            void Over(Mesh m, double u, double y, double w, double under) { if (m != null && under > .01) Draws.One(m, o.At * Matrix4x4.TRS(LandView.ToWorld(u, y + .0008, w), Quaternion.identity, new Vector3(1, (float)under * air, 1)), o.Things, 0, null, 0, null, ShadowCastingMode.On, true); }
            Over(o.Quilt, 0, Rooms.BED + .0215, 0, home.Under("bed")); Over(o.Blanket, 0, .3885, 0, home.Under("stove"));
            var c = home.Cat; if (c != null && c.Bird) { Chirps(o, c); return; } if (c == null || catMesh == null) return; if (catCoat == null) { var s = Shader.Find("TerraMir/SmoothTint"); catCoat = new Material(s != null ? s : mat.shader) { name = "Cat in a house" }; } int coat = Cats.COL[c.Coat]; Color fur = new Color((coat >> 16 & 255) / 255f, (coat >> 8 & 255) / 255f, (coat & 255) / 255f).linear; catCoat.SetVector("_Color", new Vector4(fur.r, fur.g, fur.b, 1));
            var at = o.At * Matrix4x4.TRS(LandView.ToWorld(c.U, c.Lift, c.W), Quaternion.AngleAxis(-(float)c.Rot * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)c.Size); float up = Mathf.SmoothStep(0, 1, (float)c.Awake), breath = 1 + .025f * Mathf.Sin((float)c.Breath);
            Draws.One(catMesh[0], at * Matrix4x4.Scale(new Vector3(1, breath, 1)), catCoat, 0, null, 0, null, ShadowCastingMode.On, true); var nape = Herds.CATNAPE;
            Draws.One(catMesh[up > .3f ? 2 : 1], at * Matrix4x4.TRS(LandView.ToWorld(nape[0], nape[1] + .012 * up, nape[2]), Quaternion.AngleAxis(-(float)(Herds.CATLAID + (.5 + c.Look) * up) * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-Mathf.Lerp((float)Herds.CATDOWN, -.36f, up) * Mathf.Rad2Deg, Vector3.right), Vector3.one), catCoat, 0, null, 0, null, ShadowCastingMode.On, true);
        }
        // the parrot on its perch: it turns from side to side, asleep it is a little lower and rounder; touched it beats its wings
        void Chirps(Inside o, HouseLife.Puss c)
        {
            if (pollyMesh == null) return; if (pollyCoat == null) { var s = Shader.Find("TerraMir/SmoothTint"); pollyCoat = new Material(s != null ? s : mat.shader) { name = "Parrot in a house" }; pollyCoat.SetVector("_Color", Vector4.one); pollyCoat.SetFloat("_Cull", 0); }
            float puff = 1 + (1 - (float)c.Awake) * .07f + .012f * Mathf.Sin((float)c.Breath), open = (float)c.Wings; var at = o.At * Matrix4x4.TRS(LandView.ToWorld(c.U, c.Lift, c.W), Quaternion.AngleAxis(-(float)(c.Rot + c.Look) * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(open * .22f + (1 - (float)c.Awake) * .10f) * Mathf.Rad2Deg, Vector3.right), new Vector3(puff, 2 - puff, puff) * (float)HouseLife.POLLYSIZE);
            Draws.One(pollyMesh[open > .12f ? 3 + c.Coat : c.Coat], at, pollyCoat, 0, null, 0, null, ShadowCastingMode.On, true); if (open > .12f) Draws.One(pollyMesh[6 + c.Coat], at * Matrix4x4.TRS(LandView.ToWorld(0, Herds.WINGED, 0), Quaternion.identity, new Vector3(.55f + .45f * open, open * (.80f + .62f * (float)c.Flap), 1)), pollyCoat, 0, null, 0, null, ShadowCastingMode.On, true);
        }
        // the point a look into the house goes to, a little over the middle of its floor, and which way the front looks; in the world's coordinates as Core has them
        public void RoomAt(Building b, double[] p)
        {
            var o = InsideOf(b); if (o == null) return; bool wide = o.P.Class || o.P.Tap || o.P.Plays || o.P.Tower || o.P.Horses, along = wide && !o.P.Tower && Screen.height > Screen.width; var to = !wide || o.P.Tower ? o.Mid : along ? o.Mid + o.U * .12f : o.Mid + o.W * .16f; var ahead = along ? o.U : o.W; p[0] = to.x; p[1] = to.y + (o.P.Tower ? TowerMid(o.P) : .07); p[2] = -to.z; p[3] = System.Math.Atan2(ahead.x, -ahead.z);      // the class is long: on an upright screen one looks along it, to the blackboard
        }
        // step U1235: where the player's own pot stands in the house (its middle); null: none
        public double[] PotAt(Building b) { if (b == null || b.Pot == null && b.Posy == null || !(InsideOf(b) is Inside o) || o.P.Pot == null && o.P.Posy == null) return null; var at = Rooms.Potplace(o.P); if (o.P.Pot == null) { at[1] += .125; return at; } at[1] += o.P.Pot.H * Rooms.Potsize(o.P.Pot) * .6 + .012; return at; }
        internal bool Hung;      // step U1272: one looks at what hangs on the left wall, which stays up then
        // step U1191: the same for one of the cases of the museum; false: it has none
        public bool CaseAt(Building b, int set, double[] p)
        {
            var o = InsideOf(b); var given = GiftsAt(b); var gift = given == null ? null : given[System.Math.Max(0, System.Math.Min(given.Length - 1, set))]; if (o == null || gift == null && !o.P.Show && !o.P.Rule && !o.P.Plays && !o.P.Tower && !o.P.Bakes && !o.P.Weaves && !o.P.Carves && !o.P.Horses && !o.P.Irons && !o.P.Boards && !o.P.Stores && !o.P.Tills || set < 0) return false; var c = gift != null ? gift : o.P.Tills ? Rooms.BANKSIGHTS[set] : o.P.Stores ? Rooms.STORESIGHTS[set] : o.P.Boards ? Rooms.SAWSIGHTS[set] : o.P.Irons ? Rooms.IRONSIGHTS[set] : o.P.Horses ? Rooms.BARNSIGHTS[set] : o.P.Carves ? Rooms.JOINSIGHTS[set] : o.P.Weaves ? Rooms.LOOMSIGHTS[set] : o.P.Bakes ? Rooms.BREADSIGHTS[set] : o.P.Stars ? Rooms.SKYSIGHTS[set] : o.P.Mill ? Rooms.MILLSIGHTS[set] : o.P.Tower ? Rooms.TOWERSIGHTS[set] : o.P.Plays ? Rooms.STAGESIGHTS[set] : o.P.Rule ? Rooms.SIGHTS[set] : Rooms.Case(set); var to = o.At.MultiplyPoint3x4(LandView.ToWorld(c[0], c[1], c[2])); p[0] = to.x; p[1] = to.y; p[2] = -to.z; var ahead = o.P.Pic && set == Picsight(b) ? o.U * (o.P.X > 0 ? -.96f : .96f) + o.W * .27f : o.P.Show && set == Rooms.STONECASE ? o.U * .94f + o.W * .34f : o.W; p[3] = System.Math.Atan2(ahead.x, -ahead.z); return true;
        }
        // how far the camera has room round the house: what stands on its own place is in nobody's way
        public System.Func<double, double, double, double, double, double, double, double> Round(Building b)
        {
            var at = Stand(b, out _); double cx = at.x, cz = -at.z, half = Grinds(b) ? 2.5 : Long(b) ? 2.24 : 1.02, top = at.y + Tall(b) + .1, low = at.y - .4;
            return (x, y, z, ux, uy, uz, far) =>
            {
                double from = 0, to = 1e9; void Slab(double p, double u, double a, double c) { if (System.Math.Abs(u) < 1e-9) { if (p < a || p > c) to = -1; return; } double s = (a - p) / u, e = (c - p) / u; if (s > e) { double k = s; s = e; e = k; } from = System.Math.Max(from, s); to = System.Math.Min(to, e); }
                Slab(x, ux, cx - half, cx + half); Slab(y, uy, low, top); Slab(z, uz, cz - half, cz + half); if (to <= from) return View.Open(x, y, z, ux, uy, uz, far); if (from > 1e-6) return View.Open(x, y, z, ux, uy, uz, System.Math.Min(far, from)) is double d && d < System.Math.Min(far, from) - 1e-3 ? d : far;
                return to >= far ? far : to + View.Open(x + ux * to, y + uy * to, z + uz * to, ux, uy, uz, far - to);
            };
        }
        // step U1191: a trunk before the lens; the posts of its own porch are cut down
        public System.Func<double, double, double, double, double, bool> Before(Building b) { var at = Stand(b, out _); double cx = at.x, cz = -at.z, half = Grinds(b) ? 2.5 : Long(b) ? 2.24 : 1.02; return (x, y, z, ux, uz) => (System.Math.Abs(x - cx) > half || System.Math.Abs(z - cz) > half) && View.Barred(x, y, z, ux, uz); }
        // how much of the room a ledge, a tree or another house hides from an eye: the corners of its floor and its middle, with the weight that has among the reasons for a side (Stroll.Look)
        public System.Func<double, double, double, double, double, double, double> Hides(Building b)
        {
            var o = InsideOf(b); var open = Round(b); const double WEIGHT = 5; if (o == null) return (ex, ey, ez, x, y, z) => 0; var at = new double[5][]; if (o.P.Tower) for (int k = 0; k < 5; k++) { var p = o.At.MultiplyPoint3x4(LandView.ToWorld(k > 2 ? k * .6 - 2.1 : 0, k > 2 ? .2 : .1 + .75 * k, .05)); at[k] = new double[] { p.x, p.y, -p.z }; } else for (int k = 0; k < 5; k++) { double u = k == 4 ? 0 : (k & 1) * 2 - 1, w = k == 4 ? 0 : (k >> 1) * 2 - 1; var p = o.At.MultiplyPoint3x4(LandView.ToWorld(u * o.P.A * .8, .05, w * o.P.B * .8)); at[k] = new double[] { p.x, p.y, -p.z }; }
            return (ex, ey, ez, x, y, z) => { double hid = 0; foreach (var p in at) { double dx = p[0] - ex, dy = p[1] - ey, dz = p[2] - ez, l = System.Math.Sqrt(dx * dx + dy * dy + dz * dz); if (open(ex, ey, ez, dx / l, dy / l, dz / l, l) < l - .01) hid++; } return WEIGHT * hid / at.Length; };
        }
        // and its mesh: once the roof is off, without the posts that carried the porch's
        Mesh Look(Building b, Mesh mesh) => open.Count > 0 && InsideOf(b) is Inside o && o.Bare != null && mesh == o.Shell && o.Roof <= (float)Rooms.TALL + .02f ? o.Bare : mesh;
        // 1: whole; 0: its roof is off
        internal float Standing(Building b) { if (open.Count == 0 || !(InsideOf(b) is Inside o)) return 1; float tall = (float)Rooms.TALL; return Mathf.SmoothStep(0, 1, Mathf.Clamp01((o.Roof - tall - .02f) / Mathf.Max(.1f, (o.Top - tall) * .8f))); }
        // the lamp on the chest, for the evening (LamplightView)
        readonly ResidentScene.Light roomLamp = new ResidentScene.Light { Far = 2.1, Power = .95 };
        public ResidentScene.Light RoomLamp()
        {
            if (Opened == null || !(InsideOf(Opened) is Inside o) || o.Floor == null || !(Rooms.Lamp(o.P) is double[] at)) return null; var p = o.At.MultiplyPoint3x4(LandView.ToWorld(at[0] * (o.P.Tap ? .25 : .7), at[1] + (o.P.Tap ? .30 : .16), at[2] * .7)); roomLamp.X = p.x; roomLamp.Y = p.y; roomLamp.Z = -p.z; roomLamp.Far = o.P.Class ? 2.9 : o.P.Tap || o.P.Plays ? 3.6 : 2.1; roomLamp.Power = o.P.Tap || o.P.Plays ? 2.2 : 2.1; roomLamp.On = true; return roomLamp;
        }
        // the material a building is drawn with
        Material Skin(Building b, bool paint) { if (open.Count > 0 && InsideOf(b) is Inside o) return paint && o.Painted != null ? o.Painted : o.House; return paint ? art.Surface : mat; }
    }
}
