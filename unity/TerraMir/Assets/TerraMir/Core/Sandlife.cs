// Step U1285: the castle of sand as it stands on the beach (rules: Core/Sandwork, models: Core/Sandware, the look: Runtime/SandPanel). The place is a level strip of sand with the sea behind it; two children sit by it and pat what the player has
// put down; if there are none yet, a neighbour does. When it is finished a wave runs up and fills the ditch. The last three castles stay where they are until somebody builds there.
// The frame: u to the right, v from the sea toward whoever looks, 0 the middle of the mound (Core/Gathering).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Sandlife : Gathering
    {
        public const int KEEP = 3, FAR = 42; public const double DROP = .13, PATS = .48, LIFTS = .92, WAVE = .5, FILLS = 2.6, UP = .56, LEVEL = .085, SEEN = 46;      // so many castles stay; so far from the hall at most; how a piece is made: the mould comes down, is patted, is lifted; the wave; how steeply one looks; so uneven the sand may be
        // X, Z: on the map; Kind: Sandwork.PLANS, −1: one of its own
        public sealed class Castle { public double X, Z, Yaw, Y, Wx, Wz; public int Kind = -1; public Sandwork Work; public readonly List<int> Cells = new List<int>(); internal int High; internal double Water; public readonly Sandcrab Crab = new Sandcrab(); }
        public readonly List<Castle> Castles = new List<Castle>(); public Castle Mine { get; private set; } public Sandwork Work => Mine?.Work; public bool On => St == "on"; public bool Watched; public Action Changed; public string Old;
        public Func<double, double, double, double, double, double, double, double> Sees; public Func<double, double, double, double> Beach; public Action<double, double, double, double, double, double, bool> Flat; public int Hover = -1; public Sandwork.Is Tool; public bool Spade;      // Beach: how much of the ground is sand: x, z, how high; Hover: over this cell the finger holds the mould, or the spade
        readonly Kids kids; readonly Part[] moulds = new Part[Sandwork.MOULDS], sand = new Part[7]; readonly Part shell, lying, pebbles, ring, sprig, stick, cloth, ground, water, foam, bridge, pail, spade, dot, lamp, flame; readonly Light glow, halo; readonly Part[] lit = new Part[2]; readonly Part crab, claw; readonly double[] home = new double[16], one = new double[16]; double looks, glad, cheer, step; bool splashed; Sandwork.Piece last;
        const int HUB = 6, ARM = 7; readonly Part arm;
        static readonly double[][] PLACES = { new[] { -.60, .10 }, new[] { .60, .02 }, new[] { -.56, -.24 }, new[] { .57, -.28 }, new[] { -.46, .47 }, new[] { .46, .47 }, new[] { -.70, .30 }, new[] { .70, .30 } };
        internal static readonly double[][] FLAGS = { Evening.Lin(0xe2574c), Evening.Lin(0x2fa39a), Evening.Lin(0xf0b63c), Evening.Lin(0x9a6bc0), Evening.Lin(0xf4efe2) };

        protected override string Hook => "sand"; public override string Title => "Замок из песка";
        public Sandlife(LandShape land, Lands lands, Construction sites, Folk folk, Kids kids) : base(land, lands, sites, folk, 1285)
        {
            this.kids = kids; Invites(kids); string[] names = { "round", "square", "gate", "cone", "dome", "hub" }; for (int k = 0; k < names.Length; k++) sand[k] = Sandy("own_sd_" + names[k], k < 2 ? 160 : 80); arm = Sandy("own_sd_arm", 200); ground = Sandy("own_sd_base", KEEP + 1); for (int k = 0; k < moulds.Length; k++) moulds[k] = NewPart("own_sd_m" + k, 8, true);
            shell = NewPart("own_sd_shell", 80, true); lying = NewPart("own_sd_lying", 80, true); pebbles = NewPart("own_sd_pebbles", 80, true); ring = NewPart("own_sd_ring", 80, true); sprig = NewPart("own_sd_sprig", 80, true); stick = NewPart("own_sd_stick", 80, true); cloth = NewTinted("own_sd_cloth", 80, true); bridge = NewPart("own_sd_bridge", KEEP + 1, true); pail = NewPart("own_sd_pail", 1, true); spade = NewPart("own_sd_spade", 1, true); dot = NewPart("own_sd_dot", Sandwork.CELLS, false, 0xfff3d6, .55);
            water = NewPart("own_sd_water", KEEP + 1, false); water.Wet = true; foam = NewPart("own_sd_foam", 1, false); foam.Wet = true; lamp = NewPart("own_stl_lamp", 1, true); flame = NewPart("rs_wm_core", 1, false, 0xffd27a); for (int k = 0; k < 2; k++) lit[k] = NewPart(k == 0 ? "own_sd_lit0" : "own_sd_lit1", 160, false, 0xffc25e); crab = NewPart("own_sd_crab", KEEP + 1, true); claw = NewPart("own_sd_claw", 2 * KEEP + 2, true); glow = NewLight(0xffb45a, false); glow.Far = 2.4; glow.Walks = true; halo = NewLight(0xffb45a, false); X = Z = -1e3;
        }
        Part Sandy(string mesh, int most) { var p = NewPart(mesh, most, true); p.Sandy = true; return p; }
        bool Mine1(int c) { foreach (var k in Castles) if (k.Cells.Contains(c)) return true; return false; } public override bool Takes(int c) => c >= 0 && Mine1(c);

        // ---- where: level sand under all of the mound, dry, free; the sea behind it, room for at least one who helps; one sees it from the land
        public int Why { get; private set; } double Bad(int k) { Why = k; return 1e9; }
        bool Dry(int c, Castle but) => land.Heights[c] >= 2 && folk.Walkable(c) && land.Bld[c] == 0 && land.Obj[c] == 0 && land.Rock[c] == 0 && land.StairCell[c] == 0 && land.BridgeAt[c] == 0 && land.Path[c] == 0 && !land.Planked(c) && !sites.WaterAt(c) && !lands.Hidden(c) && !land.Drowned(c) && !land.Burns(c) && (but != null && but.Cells.Contains(c) || !Held(c) && !Mine1(c)) && !reeds.Contains(c);
        readonly HashSet<int> reeds = new HashSet<int>(); public Action<HashSet<int>> Growing;      // cells with something tall on them that stands in no list of the land
        double Worth(double x0, double z0, int w, Castle but)
        {
            double a = w * Math.PI / 8, s = Math.Sin(a), q = Math.Cos(a), y = land.StandY(x0, z0), worse = 0; if (y < LandShape.WATER + .05) return Bad(1); double X1(double u, double v) => x0 + u * q + v * s; double Z1(double u, double v) => z0 - u * s + v * q; bool Ok(double u, double v, double most, out double off) { double x = X1(u, v), z = Z1(u, v); int i = (int)Math.Floor(x), j = (int)Math.Floor(z); off = 9; if (!land.Inb(i, j) || !Dry(land.Idx(i, j), but)) return false; double h = land.StandY(x, z); off = Math.Abs(h - y); return off <= most && h > LandShape.WATER + .03 && (land.Scree == null || land.Scree.Up(x, z) < .03); }
            foreach (double u in new[] { -.42, 0, .42 }) foreach (double v in new[] { -.33, 0, .33 }) { if (!Ok(u, v, LEVEL, out double off)) return Bad(2); worse += off * 18; } int sits = 0; foreach (var p in PLACES) if (Ok(p[0], p[1], .16, out _)) sits++; if (sits < 2) return Bad(3); worse += Math.Max(0, 4 - sits) * 1.5;
            double edge = -1; for (double v = .45; v <= 2.6; v += .15) if (land.StandY(X1(0, -v), Z1(0, -v)) < LandShape.WATER - .05) { edge = v; break; } if (edge < 0) return Bad(4); worse += Math.Max(0, edge - .9) * 4; for (double v = edge + .5; v < edge + 3.1; v += .5) foreach (double u in new[] { -.8, 0, .8 }) if (land.StandY(X1(u, -v), Z1(u, -v)) > LandShape.WATER - .05) worse += .8;
            double dry = Beach != null ? Beach(X1(0, 0), Z1(0, 0), y) + Beach(X1(-.5, .2), Z1(-.5, .2), y) + Beach(X1(.5, .2), Z1(.5, .2), y) : y < 1.3 ? 3 : 1; worse += (3 - dry) * 4; foreach (double u in new[] { -.55, 0, .55 }) foreach (double v in new[] { .75, 1.25 }) { int i = (int)Math.Floor(X1(u, v)), j = (int)Math.Floor(Z1(u, v)); if (land.Inb(i, j) && (reeds.Contains(land.Idx(i, j)) || land.Obj[land.Idx(i, j)] != 0)) worse += 1; }
            if (Sees != null) { double wx = x0 + TerraMath.Wdx(x0, z0), wz = z0 + TerraMath.Wdz(x0, z0), open = 1; foreach (double u in new[] { -.4, 0, .4 }) open = Math.Min(open, Sees(wx + u * q, y + .15, wz - u * s, s * Math.Cos(UP), Math.Sin(UP), q * Math.Cos(UP), 1.9) / 1.9); if (open < .97) return Bad(5); }
            return worse;
        }
        // level cells next to the water, the nearest first
        List<(double, int)> Near(double x, double z)
        {
            reeds.Clear(); Growing?.Invoke(reeds); var near = new List<(double, int)>(); int ci = (int)x, cj = (int)z; for (int j = Math.Max(2, cj - FAR); j <= Math.Min(land.H - 3, cj + FAR); j++) for (int i = Math.Max(2, ci - FAR); i <= Math.Min(land.W - 3, ci + FAR); i++) { int c = land.Idx(i, j); if (land.Heights[c] != 2) continue; bool shore = false; for (int b = -2; b <= 2 && !shore; b++) for (int a = -2; a <= 2 && !shore; a++) shore = land.Heights[c + b * land.W + a] < 2; if (shore && Dry(c, null)) near.Add((Hyp(i + .5 - x, j + .5 - z) * .45, c)); } near.Sort(); return near;
        }
        void Try(int c, double d, ref double best, ref double[] spot) { for (int e = 0; e < 4; e++) for (int w = 0; w < 16; w++) { double px = c % land.W + .5 * (e % 2) + .02, pz = c / land.W + .5 * (e / 2) + .02, k = Worth(px, pz, w, null); if (k + d < best) { best = k + d; spot = new[] { px, pz, w }; } } }
        double[] Search(double x, double z) { double best = 1e8; double[] spot = null; foreach (var (d, c) in Near(x, z)) { if (d >= best) break; Try(c, d, ref best, ref spot); } return spot; }
        // the same by the village's hall, a little in each frame while somebody asks for it: on a phone all of it at once would be felt
        List<(double, int)> seeks; int seekAt; double seekBest, wanted = -99, looked; double[] spot, seekSpot; const int EACH = 3; const double AGAIN = 12;
        void Seek() { if (clock - wanted > 3 || spot != null || Mine != null || seeks == null && clock - looked < (looked > 0 ? AGAIN : 0)) return; if (seeks == null) { if (!Hall(out double x, out double z)) return; seeks = Near(x, z); seekAt = 0; seekBest = 1e8; seekSpot = null; return; } for (int n = 0; n < EACH; n++) { if (seekAt >= seeks.Count || seeks[seekAt].Item1 >= seekBest) { spot = seekSpot; seeks = null; looked = clock; return; } Try(seeks[seekAt].Item2, seeks[seekAt].Item1, ref seekBest, ref seekSpot); seekAt++; } }
        public bool Hall(out double x, out double z) { var hall = sites.Hall; x = z = 0; if (hall != null) { x = hall.I + 1; z = hall.J + 1; return true; } int n = 0; foreach (var f in folk.People) { x += f.X; z += f.Z; n++; } if (n == 0) return false; x /= n; z /= n; return true; }
        // whether there is such a place; the first answer takes a moment
        public bool Calls { get { if (On || Mine != null || Castles.Exists(k => k.Work.St == "build")) return true; wanted = clock; if (spot != null && clock - looked > 3) { looked = clock; if (Worth(spot[0], spot[1], (int)spot[2], null) > 1e8) spot = null; } return spot != null; } }

        // ---- the castles that stand there
        bool Set(Castle k, double x, double z, double yaw)
        {
            k.X = x; k.Z = z; k.Yaw = yaw; k.Wx = x + TerraMath.Wdx(x, z); k.Wz = z + TerraMath.Wdz(x, z); k.Y = land.StandY(x, z); k.Cells.Clear(); double s = Math.Sin(yaw), q = Math.Cos(yaw); foreach (double u in new[] { -.40, 0, .40 }) foreach (double v in new[] { -.31, 0, .31 }) { int i = (int)Math.Floor(x + u * q + v * s), j = (int)Math.Floor(z - u * s + v * q); if (!land.Inb(i, j)) return false; int c = land.Idx(i, j); if (!k.Cells.Contains(c)) k.Cells.Add(c); } k.High = High(k); return Stands(k);
        }
        int High(Castle k) { int h = 0; foreach (int c in k.Cells) h = h * 7 + land.Heights[c]; return h; }
        bool Stands(Castle k) { if (k.High != High(k)) return false; foreach (int c in k.Cells) if (land.Bld[c] != 0 || land.Obj[c] != 0 || land.Rock[c] != 0 || land.Path[c] != 0 || land.StairCell[c] != 0 || land.BridgeAt[c] != 0 || sites.WaterAt(c)) return false; return true; }
        public string Kept { get { var all = new List<string>(); foreach (var k in Castles) all.Add(FormattableString.Invariant($"{k.X:F3},{k.Z:F3},{k.Yaw:F4},{k.Kind},{(k.Work.St == "done" ? 1 : 0)},{k.Work.Wish},") + k.Work.Saved); return string.Join(";", all); } }
        void Read(string s)
        {
            Castles.Clear(); Mine = null; foreach (string part in (s ?? "").Split(';')) { var q = part.Split(','); if (q.Length != 7 || Castles.Count > KEEP) continue; var n = new double[6]; bool well = true; for (int k = 0; k < 6 && well; k++) well = double.TryParse(q[k], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out n[k]) && !double.IsNaN(n[k]) && Math.Abs(n[k]) < 1e4; if (!well) continue; var c = new Castle { Kind = Math.Max(-1, Math.Min(Sandwork.PLANS.Length - 1, (int)n[3])), Work = Sandwork.Read(q[6], n[4] > 0) }; c.Work.Wish = Math.Max(-1, Math.Min(Sandwork.PLANS.Length - 1, (int)n[5])); c.Water = n[4] > 0 ? 1 : 0; if (Set(c, n[0], n[1], n[2])) { Castles.Add(c); if (n[4] <= 0) Mine = c; } }
        }

        // ---- the player comes; x, z: near there; fresh: another one, not the one that is not finished yet
        public bool Start(double x, double z, int wish, bool fresh)
        {
            if (Old != null) { string was = Old; Old = null; Read(was); } bool again = On; if (again && !fresh) return true; if (again) Leave(); if (Mine != null && !Stands(Mine)) { Castles.Remove(Mine); Mine = null; } if (fresh && Mine != null && Mine.Work.St == "done") Mine = null; visits = false; Mine ??= Castles.Find(k => k.Work.St == "build" && Stands(k));
            if (Mine == null)
            {
                if (again) { land.Kept = land.Alone = null; } var found = !again && spot != null && Hall(out double hx, out double hz) && Hyp(hx - x, hz - z) < 1 && Worth(spot[0], spot[1], (int)spot[2], null) < 1e8 ? spot : Search(x, z); spot = null; if (found == null) return false; double px = found[0], pz = found[1], w = found[2]; var k = new Castle { Work = new Sandwork { Wish = wish } }; if (!Set(k, px, pz, w * Math.PI / 8)) return false; Castles.Add(k); Mine = k; while (Castles.Count > KEEP) Castles.RemoveAt(0);
            }
            return Begin();
        }
        // step U1286: one comes back to a castle that is finished; true: one stands before it
        bool visits; public bool Visit(Castle k) { if (On || k == null || !Castles.Contains(k) || k.Work.St != "done" || !Stands(k)) return false; Mine = k; visits = true; return Begin(); }
        bool Begin()
        {
            dir = Mine.Yaw; cx = Mine.Wx; cz = Mine.Wz; y0 = Mine.Y; Gy = y0; X = Mine.X; Z = Mine.Z; C = land.Idx((int)X, (int)Z); steps = false; St = "on"; splashed = Mine.Work.St == "done"; glad = cheer = 0; last = null; Hover = -1;
            var places = new List<double[]>(); foreach (var p in PLACES) { Out(p[0], p[1], out double wx, out double wz); TerraMath.Unwarp(wx, wz, out double a, out double b); int i = (int)Math.Floor(a), j = (int)Math.Floor(b); if (land.Inb(i, j) && Dry(land.Idx(i, j), Mine) && land.StandY(a, b) > LandShape.WATER + .03 && Math.Abs(land.StandY(a, b) - y0) < .17) places.Add(p); } if (places.Count == 0) places.Add(new[] { 0, .62 });
            if (kids != null) { var all = new List<(double d, Kids.Kid h)>(); foreach (var h in kids.List) if (kids.Idle(h)) all.Add((Hyp(h.X - X, h.Z - Z), h)); all.Sort((p, q) => p.d.CompareTo(q.d)); for (int k = 0; k < 2 && k < all.Count && places.Count > 0; k++) { var h = all[k].h; h.Ok = true; h.St = Kids.GUEST; h.Next = null; h.Path = null; h.Play = -1; h.Grow = 1; h.Hop = 0; Seat(new Actor { H = h }, places); } }
            if (Actors.Count == 0 && !visits) { var f = Somebody(null); if (f == null) { St = "off"; C = -1; X = Z = -1e3; if (Mine.Work.All.Count == 0) { Castles.Remove(Mine); Mine = null; } return false; } f.Path = null; f.State = "idle"; f.Next = "idle"; f.Wait = 99; f.Hw = true; Seat(new Actor { F = f }, places); }
            land.Kept = new[] { X, Z, 3.6 }; land.Alone = new[] { X, Z, 2.6 }; Aside(0, .1, 1.6); Changed?.Invoke(); return true;
        }
        void Seat(Actor a, List<double[]> places) { var p = places[0]; places.RemoveAt(0); for (int k = 0; k < places.Count; k++) if (p[0] * places[k][0] < 0) { var q = places[k]; places.RemoveAt(k); places.Insert(0, q); break; } a.U = p[0]; a.V = p[1]; a.K = Actors.Count; a.St = "here"; a.T = 9; Actors.Add(a); a.Rot = dir + Math.Atan2(-a.U, -a.V); low = 1; Stand(a, -LOW * (a.H != null ? CHILD : 1)); } const double LOW = .100; double low = 1;      // who sits on the ground is so much lower
        void Leave() { foreach (var a in Actors) { if (a.H == null) { a.F.RotX = 0; a.F.SitY = 0; } Frees(a, .3, 1.4); } Actors.Clear(); }
        public void Stop() { if (!On) return; land.Kept = land.Alone = null; Leave(); St = "off"; C = -1; X = Z = -1e3; Hover = -1; if (Mine != null && (Mine.Work.St == "done" || Mine.Work.All.Count == 0)) { if (Mine.Work.All.Count == 0) Castles.Remove(Mine); Mine = null; } Changed?.Invoke(); }

        // ---- what the player does
        public string Put(int cell, Sandwork.Is what) { if (!On) return ""; string why = Work.Refuses(cell, what); if (why != "") { Press(Sound.Feel.Bad); return why; } last = Work.Put(cell, what); foreach (var a in Actors) a.T = Math.Max(0, .10 * Rand()); Changed?.Invoke(); return ""; }
        public bool Take(int cell) { if (!On) return false; double top = Math.Max(.02, Work.Top(cell)); var p = Work.Take(cell); if (p == null) return false; Gone(p, top); return true; }
        public bool Undo() { if (!On) return false; var p = Work.Undo(); if (p == null) return false; Gone(p, p.Foot + Sandwork.Tall(p.What, p.Level)); return true; }
        void Gone(Sandwork.Piece p, double top) { if (last == p) last = null; Press(Sound.Feel.Tap); Hiss(1400, 500, .22, .018, .7); Crumbs(p.Cell, top * .7, Sandwork.Moulded(p.What) ? 16 : 5, 1); Changed?.Invoke(); }
        public int Finish(Func<int, bool> known) { if (!On || Work.St != "build" || !Work.Enough) return -2; Mine.Kind = Work.Finish(known); splashed = false; cheer = 6; double[] f = { 523, 659, 784, 1047 }; for (int k = 0; k < 4; k++) Beep(f[k], .26, .016, "triangle", 0, k * .11); Changed?.Invoke(); return Mine.Kind; }
        // the cell a finger points at: what stands in the way of the ray, or the sand; −1: none
        public int Touch(double x, double y, double z, double dx, double dy, double dz)
        {
            if (!On) return -1; double co = Math.Cos(dir), si = Math.Sin(dir), px = x - cx, pz = z - cz, ou = px * co - pz * si, ov = px * si + pz * co, oy = y - y0 - Herds.SDTOP, du = dx * co - dz * si, dv = dx * si + dz * co, best = 1e9; int at = -1; const double R = .5 * Sandwork.CELL;
            for (int c = 0; c < Sandwork.CELLS; c++) { double top = Work.Top(c); if (top <= 0) continue; Middle(c, out double mu, out double mv); double near = -1e9, far = 1e9; bool miss = false; void Slab(double o, double d, double a, double b) { if (Math.Abs(d) < 1e-9) { if (o < a || o > b) miss = true; return; } double t0 = (a - o) / d, t1 = (b - o) / d; near = Math.Max(near, Math.Min(t0, t1)); far = Math.Min(far, Math.Max(t0, t1)); } Slab(ou, du, mu - R * .94, mu + R * .94); Slab(ov, dv, mv - R * .94, mv + R * .94); Slab(oy, dy, 0, top); if (!miss && near <= far && near > 0 && near < best) { best = near; at = c; } }
            if (at >= 0 || dy > -1e-6) return at; double t = -oy / dy, u = ou + du * t, v = ov + dv * t; int iu = (int)Math.Floor(u / Sandwork.CELL + Sandwork.COLS / 2.0), iv = (int)Math.Floor(v / Sandwork.CELL + Sandwork.ROWS / 2.0); return iu < 0 || iv < 0 || iu >= Sandwork.COLS || iv >= Sandwork.ROWS ? -1 : iv * Sandwork.COLS + iu;
        }
        internal static void Middle(int c, out double u, out double v) { u = (c % Sandwork.COLS - (Sandwork.COLS - 1) / 2.0) * Sandwork.CELL; v = (c / Sandwork.COLS - (Sandwork.ROWS - 1) / 2.0) * Sandwork.CELL; }
        // a cell in the world, so high over the mound (for the rehearsal, and for what is said over it)
        public void Spot(int c, double up, out double x, out double y, out double z) { Middle(c, out double u, out double v); Out(u, v, out x, out z); y = y0 + Herds.SDTOP + up; }
        public void Look(out double x, out double y, out double z, out double turn) { Out(0, .06, out x, out z); y = y0 + .10; turn = dir; }
        public string Whom => Actors.Count == 0 ? "" : Actors[0].H != null ? Doings.KidName(Actors[0].H.K) : Folk.Name(folk.People.IndexOf(Actors[0].F));

        // ---- what one hears, what flies about
        void Crumbs(int cell, double up, int n, double far) { if (Clod == null) return; if (Reduced) n = Math.Min(4, n / 3); Spot(cell, up, out double x, out double y, out double z); for (int k = 0; k < n; k++) { double w = 6.28 * Rand(), v = (.10 + .22 * Rand()) * far; Clod(x + .04 * Math.Sin(w), y, z + .04 * Math.Cos(w), Math.Sin(w) * v, .18 + .34 * Rand(), Math.Cos(w) * v, .35 + .3 * Rand(), (.0035 + .0035 * Rand()) / Clods.SIZE, Rand() < .5 ? 0xc9a56b : 0xa98450); } }
        void Sounds1(Sandwork.Piece p, double was)
        {
            bool Now(double at) => was < at && p.T >= at; if (!Sandwork.Moulded(p.What)) { if (Now(.16)) { Press(Sound.Feel.Tap); if (p.What is Sandwork.Is.Shell or Sandwork.Is.Pebbles) { Beep(1500 + 300 * Rand(), .06, .016, "sine", 1100); Beep(2300, .04, .008, "sine", 1900, .05); } else Hiss(2600, 900, .10, .014, 1); Crumbs(p.Cell, p.What == Sandwork.Is.Flag ? Work.Top(p.Cell) : .005, 3, .6); } return; }
            if (Now(DROP)) { Press(Sound.Feel.Firm); Beep(120, .12, .040, "triangle", 62); Hiss(700, 260, .13, .024, .8); Crumbs(p.Cell, p.Foot + .004, 7, 1); } foreach (double at in new[] { .26, .38 }) if (Now(at)) { Press(Sound.Feel.Tap); Beep(300, .05, .022, "triangle", 190); Hiss(1100, 500, .06, .012, 1); } if (Now(PATS)) { Hiss(1900, 3100, .30, .010, .8); Crumbs(p.Cell, p.Foot + .02, 5, .8); }
        }

        public override void Update(double dt, double t)
        {
            Hide(); clock += dt; step = dt; glow.On = halo.On = false; if (Old != null && folk.People.Count > 0) { string was = Old; Old = null; Read(was); } if ((looks += dt) > 1) { looks = 0; if (Castles.RemoveAll(k => !(On && k == Mine) && !Stands(k)) > 0) { if (Mine != null && !Castles.Contains(Mine)) Mine = null; Changed?.Invoke(); } }
            foreach (var k in Castles) { if (!(On && k == Mine)) { land.Around.Tell(null, k.Wx, k.Y, k.Wz, Math.Sin(k.Yaw), Math.Cos(k.Yaw), .42, .36, thing: true); if (k.Work.St == "done") k.Water = 1; } kids?.ZC.RemoveAll(q => k.Cells.Contains(q.C)); double far = Hyp(CamX() - k.Wx, CamZ() - k.Wz); if (far < SEEN) Draws1(k); if (far < 16 && k.Work.St == "done" && (k != Mine || k.Work.T > WAVE + FILLS + 1)) Dwells(k, dt); }
            Seek(); if (!On) return; if (Mine == null || !Stands(Mine)) { Castles.Remove(Mine); Mine = null; Stop(); return; } for (int k = Actors.Count - 1; k >= 0; k--) if (!Stays(Actors[k])) Actors.RemoveAt(k); if (Actors.Count == 0 && !visits) { Stop(); return; }
            var work = Work; foreach (var p in work.All) if (p.T < 9) { double was = p.T; p.T += dt; Sounds1(p, was); } work.T += dt; cheer = Math.Max(0, cheer - dt); glad = Math.Max(0, glad - dt); if (work.St == "done") Wave(work, dt);
            foreach (var a in Actors) Works(a, dt); Things();
        }
        // the sea comes up once, fills the ditch and goes back
        void Wave(Sandwork w, double dt)
        {
            double k = (w.T - WAVE) / FILLS; if (k > 0 && k < .1 && w.T - dt <= WAVE) Hiss(420, 1500, 1.5, .050, .5); if (!splashed && k > .42) { splashed = true; Press(Sound.Feel.Firm); Hiss(2400, 700, .9, .040, .6); Spray(); } Mine.Water = Math.Max(Mine.Water, SStep(.40, .95, k)); if (k <= 0 || k >= 1) return; double run = Math.Sin(Math.PI * Math.Pow(k, .8)), v = -1.05 + .70 * run; Out(0, v, out double x, out double z); double low = Ground(0, v - .25), high = Ground(0, v); M4.Into(foam.Next(), M4.T(x, y0 + Math.Max(high, LandShape.WATER - y0) + .012, z), M4.RY(dir), M4.RX(Math.Max(-.5, Math.Min(0, -Math.Atan2(high - Math.Max(low, LandShape.WATER - y0), .25)))));
        }
        void Spray() { if (Clod == null || Reduced) return; for (int k = 0; k < 26; k++) { double u = -.4 + .8 * Rand(); Out(u, -.34 + .03 * Rand(), out double x, out double z); double f = .15 + .35 * Rand(), s = .4 * (Rand() - .5); Clod(x, y0 + .04, z, Math.Sin(dir) * f + s * Math.Cos(dir), .45 + .55 * Rand(), Math.Cos(dir) * f - s * Math.Sin(dir), .45 + .3 * Rand(), (.005 + .006 * Rand()) / Clods.SIZE, 0xe8f6f4); } }
        double Ground(double u, double v) { Out(u, v, out double x, out double z); TerraMath.Unwarp(x, z, out double a, out double b); return land.StandY(a, b) - y0; }

        // ---- step U1286: who lives there: the crab, and a light in the windows when it gets dark, one after the other
        void Dwells(Castle k, double dt)
        {
            var q = k.Crab; double was = q.T; string st = q.St; q.Update(k.Work, dt, Rand); M4.Into(home, M4.T(k.Wx, k.Y, k.Wz), M4.RY(k.Yaw)); if (q.Seen)
            {
                const double s = Sandcrab.SIZE; double y = Herds.SDTOP + q.Up; crab.Put(home, M4.T(q.U, y, q.V), M4.RY(q.Rot), M4.S(s, s, s)); foreach (int e in new[] { -1, 1 }) M4.Into(claw.Next(), home, M4.T(q.U, y, q.V), M4.RY(q.Rot), M4.S(s, s, s), M4.T(e * .030, .022, .022), TwoTurns(-e * .3, -q.Raise));
                if (On && k == Mine) { if (st == "in" || st == "rise" && was < .06 && q.T >= .06 || q.St == "dig" && (int)(was * 8) != (int)(q.T * 8)) Burrow(q); if (q.St == "walk" && !Reduced && (int)(was * 9) != (int)(q.T * 9)) Hiss(2600, 2200, .03, .004, 3); }
            }
        }
        readonly double[] turned = new double[16]; double[] TwoTurns(double a, double b) { M4.Into(turned, M4.RY(a), M4.RX(b)); return turned; }
        void Burrow(Sandcrab q) { Hiss(900, 500, .12, .012, .8); if (Clod == null || Reduced) return; Out(q.U, q.V, out double x, out double z); for (int k = 0; k < 4; k++) { double a = Rand() * 6.28, f = .10 + .10 * Rand(); Clod(x + Math.Cos(a) * .018, y0 + Herds.SDTOP + .004, z + Math.Sin(a) * .018, Math.Cos(a) * f, .28 + .2 * Rand(), Math.Sin(a) * f, .3, (.003 + .003 * Rand()) / Clods.SIZE, 0xcf9f52); } }
        public void Out1(Sandcrab q, out double x, out double y, out double z) { Out(q.U, q.V, out x, out z); y = y0 + Herds.SDTOP + .012; }      // where it is
        // a finger on the crab; ray as for Touch. What is known of it since then, null: it was not touched
        public string Poke(double x, double y, double z, double dx, double dy, double dz)
        {
            if (!On || Work.St != "done" || !Mine.Crab.Seen) return null; var q = Mine.Crab; Out(q.U, q.V, out double cx1, out double cz1); double px = cx1 - x, py = y0 + Herds.SDTOP + .012 - y, pz = cz1 - z, l = Math.Sqrt(dx * dx + dy * dy + dz * dz), t = (px * dx + py * dy + pz * dz) / (l * l); if (t < 0 || Hyp(Hyp(px - dx * t, py - dy * t), pz - dz * t) > .055) return null; if (!q.Poke()) return q.Line; Press(Sound.Feel.Tap); foreach (double at in new[] { 0, .09, .26, .35 }) Beep(1900 + 260 * (at > .2 ? 1 : 0), .035, .020, "triangle", 900, at); return q.Line;
        }

        // ---- who helps: kneels by the mound, leans over to what was put down; in the end jumps up
        void Works(Actor a, double dt)
        {
            a.T += dt; bool up = Work.St == "done" && cheer > 0; double tu = 0, tv = 0; if (last != null && last.T < 3) Middle(last.Cell, out tu, out tv); else if (Work.St == "done") { if (Mine.Crab.Seen) { tu = Mine.Crab.U; tv = Mine.Crab.V; } else { tu = a.U * .4; tv = a.V + 1.1; } } Turned(a, Math.Atan2(tu - a.U, tv - a.V) + .05 * Math.Sin(clock * .7 + a.Ph * 3), dt, 5); double hop = up && !Reduced ? Math.Abs(Math.Sin(clock * (a.H != null ? 8 : 6.5) + a.Ph)) * (a.H != null ? .065 : .045) : 0; low += ((up ? 0 : 1) - low) * Math.Min(1, dt * 7 / Actors.Count); Stand(a, hop - LOW * low * (a.H != null ? CHILD : 1));
            double lean = up ? 0 : .10 + (last != null && last.T < LIFTS && Pats(a) ? .20 + .07 * Math.Sin(last.T * 48) * (last.T < PATS ? 1 : 0) : 0); if (Reduced) lean *= .6; if (a.H == null) a.F.RotX += (lean - a.F.RotX) * Math.Min(1, dt * 9); else a.H.Tilt += (lean - a.H.Tilt) * Math.Min(1, dt * 9);
        }
        bool Pats(Actor a) { if (last == null) return false; Middle(last.Cell, out double u, out double v); double mine = Hyp(u - a.U, v - a.V); foreach (var o in Actors) if (o != a && Hyp(u - o.U, v - o.V) < mine) return false; return true; }
        void Poses(Actor a, ref Figure.Stance stance, ref Figure.Hands hands) { bool up = Work != null && Work.St == "done" && cheer > 0; stance = low < .5 ? Figure.Stance.Stand : Figure.Stance.Ground; hands = up ? Figure.Hands.Up : last != null && last.T < LIFTS && Pats(a) ? Figure.Hands.Work : Figure.Hands.Knees; }
        public void Pose(Folk.Person f, ref Figure.Stance stance, ref Figure.Hands hands) { var a = Of(f); if (a != null && On) Poses(a, ref stance, ref hands); } public override void Pose(Kids.Kid h, ref Figure.Stance stance, ref Figure.Hands hands) { var a = Of(h); if (a != null && On) Poses(a, ref stance, ref hands); }
        void Hands(Actor a, out Grips.At? right, out Grips.At? left1)
        {
            right = left1 = null; if (!On || last == null || last.T >= LIFTS || !Pats(a) || Work.St == "done") return; Drawn(a, out double ax, out double ay, out double az); Middle(last.Cell, out double u, out double v); double d = Hyp(u - a.U, v - a.V), on = Math.Min(d, a.H != null ? .27 : .42), side = Math.Atan2(u - a.U, v - a.V); foreach (int e in new[] { 1, -1 }) { double w = side - e * .16; Out(a.U + Math.Sin(w) * on, a.V + Math.Cos(w) * on, out double x, out double z); double beat = last.T < PATS ? .018 * Math.Abs(Math.Sin(last.T * 24 + (e > 0 ? 0 : 1.57))) : .02; Reach(a, ax, ay, az, x, y0 + Herds.SDTOP + Math.Min(.17, last.Foot + .05) + beat, z, ref right, ref left1, .2); }
        }
        public void Grasp(Folk.Person f, out Grips.At? right, out Grips.At? left1) { right = left1 = null; var a = Of(f); if (a != null) Hands(a, out right, out left1); } public override void Grasp(Kids.Kid h, out Grips.At? right, out Grips.At? left1) { right = left1 = null; var a = Of(h); if (a != null) Hands(a, out right, out left1); }
        public string Says(Folk.Person f) => Of(f) == null ? "" : "строит с вами замок из песка"; public override string Says(Kids.Kid h) => Of(h) == null ? null : "строит с вами замок из песка";

        // ---- what one sees
        void Draws1(Castle k)
        {
            var w = k.Work; bool mine = On && k == Mine; M4.Into(home, M4.T(k.Wx, k.Y, k.Wz), M4.RY(k.Yaw)); ground.Put(home, M4.T(0, 0, 0)); bridge.Put(home, M4.T(0, 0, 0)); Flat?.Invoke(k.Wx, k.Wz, Math.Cos(k.Yaw), -Math.Sin(k.Yaw), .44, .54, false); if (k.Water > .01) water.Put(home, M4.T(0, .009 + .019 * k.Water + .0012 * Math.Sin(clock * 1.3 + k.X), 0));
            double dusk = w.St == "done" ? EveNow : 0; foreach (var p in w.All)
            {
                Middle(p.Cell, out double u, out double v); double s = Sandwork.Size(p.Level), y = Herds.SDTOP + p.Foot - (p.Level > 0 ? .006 : .001), t = mine ? p.T : 99; if (!Sandwork.Moulded(p.What)) { Adorns(w, p, u, v, t); continue; }
                if (t >= DROP * .8) switch (p.What)
                {
                    case Sandwork.Is.Wall: int arms = w.Arms(p); sand[5].Put(home, M4.T(u, y, v)); for (int e = 0; e < 4; e++) if ((arms >> e & 1) != 0) arm.Put(home, M4.T(u, y, v), M4.RY(-e * Math.PI / 2)); break;
                    default: int of = p.What switch { Sandwork.Is.Round => 0, Sandwork.Is.Square => 1, Sandwork.Is.Gate => 2, Sandwork.Is.Cone => 3, _ => 4 }; double way = p.What == Sandwork.Is.Gate && w.Across(p) ? Math.PI / 2 : p.What == Sandwork.Is.Round ? .35 * (p.Cell % 5 - 2) * (p.Level % 2) : 0; sand[of].Put(home, M4.T(u, y, v), M4.RY(way), M4.S(s, s, s)); if (of < 2 && dusk > .30 + .30 * Sculpt.Dice(p.Cell, p.Level + 2)) lit[of].Put(home, M4.T(u, y, v), M4.RY(way), M4.S(s, s, s)); break;
                }
                if (t < LIFTS) { double down = t < DROP ? 1 - t / DROP : 0, up = t > PATS ? (t - PATS) / (LIFTS - PATS) : 0, high = .10 * down * down + .17 * up * up, flat = t > DROP && t < PATS ? 1 - .045 * Math.Abs(Math.Sin((t - DROP) * 25)) : 1, size = s * (1.01 - .96 * Math.Max(0, up - .55) / .45), turn = p.What == Sandwork.Is.Wall ? (w.Arms(p) & 5) != 0 ? 0 : Math.PI / 2 : p.What == Sandwork.Is.Gate && w.Across(p) ? Math.PI / 2 : 0; moulds[(int)p.What].Put(home, M4.T(u, y + high, v), M4.RY(turn), M4.RX(-.35 * up * up), M4.S(size, size * flat, size)); }
            }
        }
        internal static readonly double[] FRONTS = { .0395, .0395, .0165, .0215, .0400, .0440 }, HIGHS = { .008, .008, .012, .044, .008, .004 };
        void Adorns(Sandwork w, Sandwork.Piece p, double u, double v, double t)
        {
            double fall = t < .16 ? .07 * Math.Pow(1 - t / .16, 2) : 0, y = Herds.SDTOP + fall, grow = t < .16 ? .4 + .6 * t / .16 : 1; var first = w.First(p.Cell); switch (p.What)
            {
                case Sandwork.Is.Flag: { double top = w.Top(p.Cell), wind = .55 + .22 * Math.Sin(clock * 1.1 + p.Cell) + .08 * Math.Sin(clock * 3.7 + p.Cell * 2); if (Reduced) wind = .55; var on = w.Last(p.Cell); y += top - (on != null && on.What is Sandwork.Is.Round ? .009 : .001); stick.Put(home, M4.T(u, y, v), M4.S(grow, grow, grow)); cloth.In(FLAGS[p.Dye % FLAGS.Length]).Put(home, M4.T(u, y, v), M4.RY(wind), M4.S(grow * (1 - .05 * Math.Abs(Math.Sin(clock * 2.3 + p.Cell))), grow, grow)); break; }
                case Sandwork.Is.Shell: if (first == null) lying.Put(home, M4.T(u - .004, y, v + .006), M4.RY(.7 * Math.Sin(p.Cell * 2.1)), M4.S(grow, grow, grow)); else { int q = (int)first.What; bool side = first.What == Sandwork.Is.Gate && w.Across(first); double a = side ? Math.PI / 2 : 0, e = FRONTS[q] + fall, k = q is 2 or 3 ? .72 : 1; shell.Put(home, M4.T(u + Math.Sin(a) * e, Herds.SDTOP + HIGHS[q], v + Math.Cos(a) * e), M4.RY(a), M4.RX(q == 4 ? -.48 : q == 5 ? -.15 : -.04), M4.S(k * grow, k * grow, k * grow)); } break;
                case Sandwork.Is.Pebbles: if (first == null) pebbles.Put(home, M4.T(u, y, v), M4.RY(p.Cell * 1.3), M4.S(grow, grow, grow)); else if (first.What is Sandwork.Is.Wall or Sandwork.Is.Gate) { foreach (int e in new[] { -1, 1 }) pebbles.Put(home, M4.T(u + e * .022, y, v + .034), M4.RY(p.Cell + e), M4.S(.48 * grow, .48 * grow, .48 * grow)); } else ring.Put(home, M4.T(u, y, v), M4.RY(p.Cell * .7), M4.S(grow, grow, grow)); break;
                default: double sway = Reduced ? 0 : .05 * Math.Sin(clock * 1.4 + p.Cell * 1.7); sprig.Put(home, M4.T(u, y, v), M4.RY(p.Cell * 2.3), M4.RZ(sway), M4.S(grow, grow, grow)); break;
            }
        }
        void Things()
        {
            M4.Into(home, M4.T(cx, y0, cz), M4.RY(dir)); foreach (double u in new[] { .47, -.47 }) { double v = .36, g = Ground(u, v); if (Math.Abs(g) > .12 || Actors.Exists(a => Hyp(a.U - u, a.V - v) < .22)) continue; pail.Put(home, M4.T(u, g + .012, v), M4.RY(-.5), M4.S(1.05, 1.05, 1.05)); break; }
            if (Hover >= 0 && Work.St == "build")
            {
                Middle(Hover, out double hu, out double hv); double bob = Reduced ? 0 : .004 * Math.Sin(clock * 5), hy = Herds.SDTOP + Work.Top(Hover) + .030 + bob, s = Sandwork.Moulded(Tool) ? Sandwork.Size(Work.Count(Hover)) : 1; if (Spade) spade.Put(home, M4.T(hu, hy + .012, hv), M4.RY(.4), M4.RX(.25)); else if (Sandwork.Moulded(Tool)) moulds[(int)Tool].Put(home, M4.T(hu, hy, hv), M4.S(s, s, s)); else if (Tool == Sandwork.Is.Flag) { stick.Put(home, M4.T(hu, hy, hv)); cloth.In(FLAGS[Work.All.Count % FLAGS.Length]).Put(home, M4.T(hu, hy, hv), M4.RY(.5)); } else (Tool == Sandwork.Is.Shell ? shell : Tool == Sandwork.Is.Pebbles ? pebbles : sprig).Put(home, M4.T(hu, hy, hv));
                for (int c = 0; c < Sandwork.CELLS; c++) if (Work.Count(c) == 0) { Middle(c, out double u, out double v); double k = c == Hover ? 1.8 : 1; dot.Put(home, M4.T(u, Herds.SDTOP + .003, v), M4.S(k, 1, k)); }
            }
            double eve = EveNow; if (eve <= .25) return; double e1 = SStep(.25, .6, eve), lu = -.52, lv = -.42, gy = Ground(lu, lv); if (Math.Abs(gy) < .2) { lamp.Put(home, M4.T(lu, gy + .17, lv)); flame.Put(home, M4.T(lu, gy + .17, lv)); } Out(.1, .25, out double gx, out double gz); glow.On = true; glow.Meant = Watched; glow.X = gx; glow.Y = y0 + .62; glow.Z = gz; glow.Power = 1.9 * e1; glow.Alpha = 0; Out(lu, lv, out double qx, out double qz); halo.On = true; halo.X = qx; halo.Y = y0 + gy + .20; halo.Z = qz; halo.Size = .6; halo.Alpha = .44 * e1; halo.Power = .9 * e1; halo.Far = 1.6;
        }
    }
}
