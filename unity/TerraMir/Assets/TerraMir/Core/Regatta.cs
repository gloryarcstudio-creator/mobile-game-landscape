// Step U1257: «Регата»: the player steers the own boat (Core/Ownboat, Core/Helm) in a race against two neighbours. The course leads from near the anchorage over open water to another shore (Core/Seaway); on it stand gates of two
// small buoys, and whoever sails between them gets a gust of wind; between the gates light breezes lie on the water that give one too. The neighbours' boats have sails of their own; they keep near the player, a little ahead or behind, so
// that it stays a race. Nothing is paid for it: the best time and the number of wins are kept (Racebook).
using System;
using System.Collections.Generic;
using System.Globalization;

namespace TerraMir.Core
{
    // what has been sailed so far
    public sealed class Racebook
    {
        public int Races, Wins; public double Best, Long;      // the best time in seconds, 0: none yet, and how long that course was: on another one it does not count
        public string Saved => Races + "," + Wins + "," + Best.ToString("0.0", CultureInfo.InvariantCulture) + "," + Long.ToString("0.0", CultureInfo.InvariantCulture);
        public static Racebook From(string s) { var b = new Racebook(); var q = (s ?? "").Split(','); if (q.Length == 4 && int.TryParse(q[0], out int r) && int.TryParse(q[1], out int w) && double.TryParse(q[2], NumberStyles.Float, CultureInfo.InvariantCulture, out double t) && double.TryParse(q[3], NumberStyles.Float, CultureInfo.InvariantCulture, out double l) && r >= w && w >= 0 && t >= 0) { b.Races = r; b.Wins = w; b.Best = t; b.Long = l; } return b; }
        // true: a new best time
        public bool Add(int place, double secs, double course) { if (Math.Abs(course - Long) > 1.5) { Best = 0; Long = course; } Races++; if (place == 1) Wins++; if (Best > 0 && secs >= Best) return false; Best = secs; return true; }
        public static string Clock(double secs) { int s = (int)Math.Round(Math.Max(0, secs)); return s / 60 + ":" + (s % 60).ToString("00"); }
    }

    public sealed class Regatta : ResidentScene
    {
        public sealed class Racer { public Helm Helm = new Helm(); public Ownboat Craft; public Folk.Person F; public int K = -1; public bool Mine; public double S, Lane, Side, Skill, Fin = -1, Bx, By, Bz; public Part Hull, Sail, Man; public readonly double[] M = new double[16]; }      // S: how far along the course; Lane: how far beside it; Fin: when it came in
        public sealed class Gate { public double X, Z, Yaw, S, Taken = -9; public bool Was; }      // Taken: when the player sailed through; Was: behind the player already
        public sealed class Breeze { public double X, Z, Yaw, S, Taken = -9; }

        public const double HALF = 1.05, LONGEST = 92, SHORTEST = 34, READY = 3.4, GATEWIND = 1.5, LIGHTWIND = 2.3, CATCH = .62; public const int GATES = 7;      // half a gate's width; what a course may cost (Seaway); the count-down; seconds of wind for a gate and for a breeze
        static readonly double[][] GRID = { new[] { 0, 0.0 }, new[] { -1.12, -.35 }, new[] { 1.12, -.35 } };
        public readonly Racer[] All = new Racer[3]; public Racer Me => All[0]; public readonly List<Gate> Gates = new List<Gate>(); public readonly List<Breeze> Breezes = new List<Breeze>(); public List<double[]> Line { get; private set; } public double Long { get; private set; }
        public Racebook Book = new Racebook(); public Func<List<double[]>> Posts; public Func<double, double, bool> Before; public Action<double, double> Ripple; public Action<string> Heard;      // what happens: count, start, gate, breeze, over, first, best
        public double Clock { get; private set; } public int Passed { get; private set; } public bool Record { get; private set; } public Building Quay { get; private set; } public bool Auto;      // Auto: it finds its way by itself, for the rehearsal and after the finish
        public bool On => St == "ready" || St == "race" || St == "over"; public bool Sailing => St == "race"; public bool Over => St == "over";
        readonly Part red, green, poles, garland, puff, arrow, lamps, flames, tops; readonly Light glow; readonly Light[] pools = new Light[3], halos = new Light[2]; /* in the evening: a lantern on every boat, a light on every buoy, the next gate's shine */ readonly List<double[]> moors = new List<double[]>(); Seaway sea; int told; double stray, rip; double[] start, finish;

        protected override string Hook => "regatta";
        public Regatta(LandShape land, Lands lands, Construction sites, Folk folk) : base(land, lands, sites, folk, 1257)
        {
            for (int k = 0; k < 3; k++) All[k] = new Racer { Mine = k == 0, Hull = NewPart("own_boat_hull0", 1, true), Sail = NewPart(Ownboat.BOOM, 1, true), Man = NewPart("own_ferry_man", 1, true) };
            red = NewPart("own_rg_left", GATES, true); green = NewPart("own_rg_right", GATES, true); poles = NewPart("own_rg_pole", 2, true); garland = NewPart("own_rg_garland", 1, true); puff = NewPart("own_rg_breeze", GATES + 1, false); arrow = NewPart("own_rg_arrow", 1, false); lamps = NewPart("own_stl_lamp", 3, true); flames = NewPart("rs_wm_core", 3, false, 0xffd27a); tops = NewPart("rs_wm_core", 2 * GATES, false, 0xffd27a); glow = NewLight(0xffa840, false); glow.Far = 3.6; glow.Walks = true; for (int k = 0; k < 3; k++) pools[k] = NewLight(0xffb850, true); for (int k = 0; k < 2; k++) halos[k] = NewLight(0xffc060, false); X = Z = -1e3;
        }
        public override bool Takes(int c) => false; public override bool Holds(Folk.Person f) { if (f != null) foreach (var r in All) if (r.F == f) return true; return false; }

        // ---- the course
        bool Open(int c)
        {
            if (!sites.Navigable(c) || land.Obj[c] != 0 || land.Planked(c) || lands.Hidden(c)) return false; double x = c % land.W + .5, z = c / land.W + .5; foreach (var q in moors) if (Hyp(x - q[0], z - q[1]) < q[2]) return false; return true;
        }
        bool Watery(double x, double z) { int i = (int)Math.Floor(x), j = (int)Math.Floor(z); return land.Inb(i, j) && sites.Navigable(land.Idx(i, j)); }
        public bool Free(double x, double z) => sea != null && sea.Free(x, z) && !(Before != null && Before(x, z));
        bool Lay(double x, double z)
        {
            moors.Clear(); foreach (var b in sites.List) if (b.T == "pier") { int q = sites.PierBerth(b.I, b.J, out _); if (q >= 0) moors.Add(new[] { q % land.W + .5, q / land.W + .5, 1.7 }); } sea = new Seaway(land, Open, Posts?.Invoke()); Line = sea.Course(x, z, SHORTEST, LONGEST); if (Line == null) return false;
            // the start is where three boats lie side by side, the finish where both poles stand in the water
            bool Broad(int k, double half) { var a = Line[Math.Max(0, k - 2)]; var b = Line[Math.Min(Line.Count - 1, k + 2)]; double yaw = Math.Atan2(b[0] - a[0], b[1] - a[1]); foreach (double q in new[] { -half, half }) if (!sea.Free(Line[k][0] + Math.Cos(yaw) * q, Line[k][1] - Math.Sin(yaw) * q)) return false; return true; }
            int from = 0, till = Line.Count - 1; for (int k = 2; k < 40 && k < Line.Count / 4; k++) if (Broad(k, 1.15) && Broad(k + 4, 1.15)) { from = k - 2; break; } for (int k = Line.Count - 6; k > Line.Count * 3 / 4; k--) if (Broad(k, POLES)) { till = Math.Min(Line.Count - 1, k + 5); break; } var cut = new List<double[]>(); for (int k = from; k <= till; k++) cut.Add(new[] { Line[k][0], Line[k][1], (k - from) * Seaway.STEP }); Line = cut;
            Long = Line[Line.Count - 1][2]; Gates.Clear(); Breezes.Clear(); int n = Math.Max(3, Math.Min(GATES, (int)(Long / 10))); double first = 9, last = Long - 6; for (int k = 0; k < n; k++)
            {
                double want = first + (last - first) * k / (n - 1), best = 1e9, at = -1; for (double s = want - 3; s <= want + 3; s += .25) { if (s < 6 || s > Long - 4 || Gates.Count > 0 && s < Gates[Gates.Count - 1].S + 4) continue; var p = Point(s); double yaw = Way(s), cx = Math.Cos(yaw), cz = -Math.Sin(yaw), cost = Math.Abs(s - want) * .1; foreach (double q in new[] { -HALF - .25, -.6, 0, .6, HALF + .25 }) if (!sea.Free(p[0] + cx * q, p[1] + cz * q)) cost += 1; if (cost < best) { best = cost; at = s; } } if (at < 0 || best >= 1) continue; var g = Point(at); Gates.Add(new Gate { X = g[0], Z = g[1], Yaw = Way(at), S = at });
            }
            // a breeze between two gates, now on this side and now on that, where there is room for it
            for (int k = 0; k <= Gates.Count; k++) { double a = k == 0 ? 2.5 : Gates[k - 1].S, b = k == Gates.Count ? Long - 2 : Gates[k].S, s = (a + b) / 2; if (b - a < 5 || s > Long - 4.5) continue; var p = Point(s); double yaw = Way(s); int side = k % 2 == 0 ? 1 : -1; foreach (double q in new[] { .95 * side, -.95 * side, .5 * side, 0 }) { double bx = p[0] + Math.Cos(yaw) * q, bz = p[1] - Math.Sin(yaw) * q; if (!sea.Free(bx, bz)) continue; Breezes.Add(new Breeze { X = bx, Z = bz, Yaw = yaw, S = s }); break; } }
            start = At3(2.1); finish = At3(Long - 1.2); return Gates.Count >= 2;
        }
        double[] At3(double s) { var p = Point(s); return new[] { p[0], p[1], Way(s) }; }
        public double[] Point(double s) { double q = Math.Max(0, Math.Min(Line.Count - 1.001, s / Seaway.STEP)); int k = (int)q; double t = q - k; return new[] { Line[k][0] + (Line[k + 1][0] - Line[k][0]) * t, Line[k][1] + (Line[k + 1][1] - Line[k][1]) * t }; }
        public double Way(double s) { var a = Point(Math.Max(0, s - .5)); var b = Point(Math.Min(Long, s + .7)); return Math.Atan2(b[0] - a[0], b[1] - a[1]); }
        static double[] Drawn(double x, double z) => new[] { x + TerraMath.Wdx(x, z), z + TerraMath.Wdz(x, z) };

        // ---- the race
        // from this anchorage, with this boat; false: there is no water for it
        public bool Begin(Building quay, double x, double z, Ownboat mine)
        {
            if (On) End(); if (!Lay(x, z)) { St = "off"; return false; } Quay = quay; Clock = 0; Passed = 0; looks = false; Record = false; Auto = false; told = 4; stray = 0; foreach (var g in Gates) { g.Was = false; g.Taken = -9; } Call(x, z); int hue = (mine.Hue + 2 + (int)(Rand() * 3)) % Ownboat.CLOTHS.Length, name = (int)(Rand() * Ownboat.NAMES.Length);
            for (int k = 0; k < 3; k++)
            {
                var r = All[k]; double s = Math.Max(.3, .9 + GRID[k][1]), lane = GRID[k][0]; var p = Point(s); double yaw = Way(s); while (Math.Abs(lane) > .05 && !sea.Free(p[0] + Math.Cos(yaw) * lane, p[1] - Math.Sin(yaw) * lane)) lane *= .8; r.S = s; r.Lane = r.Side = lane; r.Fin = -1; r.Skill = k == 0 ? 1 : (k == 1 ? .980 : .955) * (Book.Wins == 0 ? .97 : 1);      // until the first win they take it easy
                 r.Helm = new Helm { X = p[0] + Math.Cos(yaw) * lane, Z = p[1] - Math.Sin(yaw) * lane, Yaw = yaw }; if (k == 0) { r.Craft = mine; continue; }
                var c = new Ownboat { Hue = (hue + 3 * k) % Ownboat.CLOTHS.Length, Motif = (mine.Motif + 2 * k + (int)(Rand() * 2)) % Ownboat.MOTIFS.Length, Hull = (mine.Hull + k * 2 - 1) % Ownboat.SIDES.Length }; if (c.Hue == mine.Hue) c.Hue = (c.Hue + 1) % Ownboat.CLOTHS.Length; do c.Name = Ownboat.NAMES[name++ % Ownboat.NAMES.Length]; while (c.Name == mine.Name); r.Craft = c;
            }
            X = x; Z = z; Next("ready", READY); foreach (var r in All) { Afloat(r, 0); Seat(r); } return true;
        }
        // those who are nearest and have time; where nobody has, the boatman steers
        void Call(double x, double z)
        {
            var free = new List<(double d, Folk.Person f)>(); foreach (var f in folk.People) { double d = Hyp(f.X - x, f.Z - z); if (d < Cruise.AROUND && Comes(f, x, z, false) && folk.SceneFree(f)) free.Add((d, f)); } free.Sort((p, q) => p.d != q.d ? p.d.CompareTo(q.d) : folk.People.IndexOf(p.f).CompareTo(folk.People.IndexOf(q.f)));
            for (int k = 0; k < 3; k++) { var r = All[(k + 1) % 3]; r.F = k < free.Count ? free[k].f : null; r.K = r.F == null ? -1 : folk.People.IndexOf(r.F); if (r.F == null) continue; r.F.Path = null; r.F.State = "idle"; r.F.Next = "idle"; r.F.Wait = 99; }
        }
        public string Who(Racer r) => r.Mine ? "вы" : r.F != null ? Folk.Name(folk.People.IndexOf(r.F)) : "лодочник";
        // who is before whom: those who are in by their time, then the others by how far they are
        public int Place(Racer r) { int n = 1; foreach (var o in All) if (o != r && (o.Fin >= 0 ? r.Fin < 0 || o.Fin < r.Fin : r.Fin < 0 && o.S > r.S)) n++; return n; }
        public Gate Ahead { get { foreach (var g in Gates) if (!g.Was) return g; return null; } }
        // the player steers: the course from the boat to where the finger is on the water; null: straight on
        public void Steer(double? x, double? z) { if (Auto || !On) return; if (x == null || z == null || Hyp(x.Value - Me.Bx, z.Value - Me.Bz) < .3) { Me.Helm.Goal = double.NaN; return; } Me.Helm.Goal = Math.Atan2(x.Value - Me.Bx, z.Value - Me.Bz); }

        public override void Update(double dt, double t)
        {
            Hide(); glow.On = false; foreach (var l in pools) l.On = false; foreach (var l in halos) l.On = false; if (!On) return; U += dt; double wind = WindA(), breeze = Wind; if (St == "ready")
            {
                int left = (int)Math.Ceiling(READY - .4 - U); if (left < told && left > 0) { told = left; Heard?.Invoke("count"); } if (U >= READY) { Next("race", 999); Heard?.Invoke("start"); }
            }
            else Clock += St == "race" ? dt : 0;
            if (St != "ready") { Mine(dt, wind, breeze); for (int k = 1; k < 3; k++) Rival(All[k], dt, breeze, wind); Clear(dt); if (St == "over" && U > 1.5 && Me.Helm.V < .05 && All[1].Helm.V < .05 && All[2].Helm.V < .05) U = 1.6; }
            foreach (var r in All) { r.Helm.Trim(dt, wind, breeze, t + r.Skill * 30); Afloat(r, t); Seat(r); Shows(r, t); } if ((rip -= dt) <= 0) { rip = .30; foreach (var r in All) if (r.Helm.V > .2) Ripple?.Invoke(r.Bx - Math.Sin(r.Helm.Yaw) * .7, r.Bz - Math.Cos(r.Helm.Yaw) * .7); } Marks(t);
        }
        void Mine(double dt, double wind, double breeze)
        {
            var h = Me.Helm; if (Auto || St == "over") { double to = Math.Min(Long, Me.S + 2.0); var p = Point(to); var g = Ahead; if (g != null && g.S - Me.S < 2.4 && g.S > Me.S) p = new[] { g.X + Math.Sin(g.Yaw) * .6, g.Z + Math.Cos(g.Yaw) * .6 }; h.Goal = Math.Atan2(p[0] - h.X, p[1] - h.Z); } double x = h.X, z = h.Z; h.Sail(dt, wind, breeze, Free, St == "over" ? Math.Max(0, Math.Min(1, (Long - .2 - Me.S) / 2)) : 1, Watery); if (h.Bumped && h.V > .5 && Rand() < dt * 3) Hiss(300, 180, .25, .010, .9);
            // how far along: the nearest point of the course, not far from the last one
            int from = Math.Max(0, (int)((Me.S - 1.5) / Seaway.STEP)), till = Math.Min(Line.Count - 1, (int)((Me.S + 4) / Seaway.STEP)), best = from; double least = 1e9; for (int k = from; k <= till; k++) { double d = Hyp(Line[k][0] - h.X, Line[k][1] - h.Z); if (d < least - 1e-9) { least = d; best = k; } } if (least < 5) Me.S = Line[best][2];
            { var at = Point(Me.S); double w = Way(Me.S); Me.Lane = (h.X - at[0]) * Math.Cos(w) - (h.Z - at[1]) * Math.Sin(w); }
            foreach (var g in Gates) { if (g.Was) continue; double a0 = (x - g.X) * Math.Sin(g.Yaw) + (z - g.Z) * Math.Cos(g.Yaw), a1 = (h.X - g.X) * Math.Sin(g.Yaw) + (h.Z - g.Z) * Math.Cos(g.Yaw), across = (h.X - g.X) * Math.Cos(g.Yaw) - (h.Z - g.Z) * Math.Sin(g.Yaw); if (a0 < 0 && a1 >= 0 && Math.Abs(across) < HALF + .12 && Math.Abs(g.S - Me.S) < 5) { g.Was = true; g.Taken = Clock; Passed++; h.Boost = Math.Max(h.Boost, GATEWIND); Heard?.Invoke("gate"); } else if (Me.S > g.S + 1.6) g.Was = true; }
            foreach (var b in Breezes) if (Clock - b.Taken > 8 && Hyp(b.X - h.X, b.Z - h.Z) < CATCH) { b.Taken = Clock; h.Boost = Math.Max(h.Boost, LIGHTWIND); Heard?.Invoke("breeze"); }
            double off = Math.Abs(Wrap(Way(Math.Min(Long, Me.S + 2)) - h.Yaw)); stray = off > 1.2 || least > 3 ? stray + dt : Math.Max(0, stray - 3 * dt); if (St == "race" && Me.S >= Long - 1.3) { Me.Fin = Clock; int place = Place(Me); bool had = Book.Best > 0 && Math.Abs(Book.Long - Long) <= 1.5; Record = Book.Add(place, Clock, Long) && had; Next("over", 999); Heard?.Invoke(place == 1 ? "first" : Record ? "best" : "over"); }
        }
        // a neighbour's boat keeps to the course, a little beside it, and not far from the player
        void Rival(Racer r, double dt, double breeze, double wind)
        {
            double gap = Me.S - r.S, s1 = r.S + .9, near = 9; foreach (var o in All) if (o != r && o.S > r.S - .2) near = Math.Min(near, Hyp(o.Helm.X - r.Helm.X, o.Helm.Z - r.Helm.Z)); double yaw = Way(r.S + .3), most = Helm.FULL * Helm.Pull(Math.PI - Math.Abs(Wrap(wind - yaw))) * (.90 + .10 * Math.Min(1, breeze)) * r.Skill * 1.12 * (1 + Math.Max(-.13, Math.Min(.15, (gap + (r == All[1] ? 1.3 : -.4)) * .035))); if (near < 1.1) most *= .82; if (r.S > Long - 2.4) most *= Math.Max(0, (Long - .5 - (r == All[1] ? 0 : .7) - r.S) / 2);
            r.Helm.V += (most - r.Helm.V) * Math.Min(1, dt * .9); r.S = Math.Min(Long, r.S + r.Helm.V * dt); double want = .62 * (r == All[1] ? -1 : 1) + .30 * Math.Sin(r.S * .35 + r.Skill * 40); foreach (var o in All) if (o != r && Math.Abs(o.S - r.S) < 1.9 && Math.Abs(o.Lane - want) < ABREAST) want = o.Lane + (r.Lane >= o.Lane ? ABREAST : -ABREAST); // a boat that falls behind does not sail between the player and the boat they look at: it keeps to the side
            if (gap > .9 && gap < 3.8 && Math.Abs(want - Me.Lane) < 1.9) want = Me.Lane + (r.Lane >= Me.Lane ? 1.9 : -1.9); if (Before != null && Before(r.Helm.X + Math.Sin(r.Helm.Yaw) * 1.4, r.Helm.Z + Math.Cos(r.Helm.Yaw) * 1.4)) most *= .25; double to = want; var p = Point(s1); double way = Way(s1); for (int k = 0; k < 4 && !sea.Free(p[0] + Math.Cos(way) * to, p[1] - Math.Sin(way) * to); k++) to *= .55; r.Lane += Math.Max(-.60 * dt, Math.Min(.60 * dt, to - r.Lane)); var at = Point(r.S); double w0 = Way(r.S), x = at[0] + Math.Cos(w0) * r.Lane, z = at[1] - Math.Sin(w0) * r.Lane, dx, dz; for (int k = 0; k < 6 && Math.Abs(r.Lane) > .1 && !sea.Free(x, z); k++) { r.Lane *= .85; x = at[0] + Math.Cos(w0) * r.Lane; z = at[1] - Math.Sin(w0) * r.Lane; } dx = x - r.Helm.X; dz = z - r.Helm.Z;
            double turn = Wrap((Hyp(dx, dz) > .004 * dt * 60 ? Math.Atan2(dx, dz) : w0) - r.Helm.Yaw); r.Helm.Spin = turn * 1.5; r.Helm.Yaw = Wrap(r.Helm.Yaw + turn * Math.Min(1, dt * 3.2)); r.Helm.X = x; r.Helm.Z = z; if (r.Fin < 0 && r.S >= Long - 1.3) { r.Fin = St == "race" ? Clock : Me.Fin + U; }
        }

        // no hull goes through another: the two slide off each other, whoever has room gives way
        const double ABREAST = 1.38, HULL = 1.06;
        void Clear(double dt)
        {
            for (int a = 0; a < 3; a++) for (int b = a + 1; b < 3; b++)
            {
                var p = All[a]; var q = All[b]; double dx = q.Helm.X - p.Helm.X, dz = q.Helm.Z - p.Helm.Z, d = Hyp(dx, dz); if (d > 1.7 || d < 1e-6) continue; double yaw = p.Helm.Yaw, side = dx * Math.Cos(yaw) - dz * Math.Sin(yaw), along = dx * Math.Sin(yaw) + dz * Math.Cos(yaw), lack = HULL - Math.Sqrt(side * side + along * along * .36); if (lack <= 0) continue; double push = Math.Min(lack, 1.6 * dt) * (side >= 0 ? 1 : -1); q.Lane += push * .5; if (a > 0) { p.Lane -= push * .5; continue; } double x = p.Helm.X - Math.Cos(yaw) * push * .7, z = p.Helm.Z + Math.Sin(yaw) * push * .7; if (sea.Free(x, z)) { p.Helm.X = x; p.Helm.Z = z; } else q.Lane += push * .7; if (along > .5) p.Helm.V *= 1 - .8 * dt;
            }
        }

        // ---- what is drawn
        void Afloat(Racer r, double t)
        {
            var h = r.Helm; var p = Drawn(h.X, h.Z); double k = r.Skill * 20; r.Bx = p[0]; r.Bz = p[1]; r.By = WaterY() - .035 + (Reduced ? 0 : Math.Sin(t * 1.7 + k) * .014); M4.Yxz(r.Bx, r.By, r.Bz, (Reduced ? 0 : Math.Sin(t * 1.3 + k) * .018) - .035 * Math.Min(1, h.V / Helm.FULL) - (h.Boost > 0 ? .03 : 0), h.Yaw, h.Heel, 1, r.M);
        }
        static readonly double[] STERN = { 0, .075, -.420 }, BENCH = { .060, .075, .150 };      // at the helm, and the player's companion
        void Seat(Racer r)
        {
            var f = r.F; if (f == null) return; var s = r.Mine ? BENCH : STERN; var p = At(r.M, s[0], s[1], s[2]); f.State = "idle"; f.Next = "idle"; f.Wait = 99; f.Set = true; f.SetX = f.SetZ = 0; f.DX = f.DZ = f.DY = 0; f.X = p[0]; f.Z = p[2]; f.SitY = p[1] - land.StandY(f.X, f.Z); f.Y = p[1]; f.Rot = r.Helm.Yaw + (r.Mine && Clock % 9 > 7 ? .7 : 0); f.RotX = 0; f.RotZ = r.Helm.Heel;
        }
        void Shows(Racer r, double t)
        {
            r.Hull.Mesh = r.Craft.Hullmodel; r.Hull.Add(r.M); r.Sail.Put(r.M, M4.T(0, 0, Skiffs.FERRYMAST - .008), M4.RY(r.Helm.Boom + (Reduced ? 0 : Math.Sin(t * 2.3) * .02))); if (r.Mine || r.F == null) r.Man.Put(r.M, M4.T(Skiffs.FERRYMANS[0], Skiffs.FERRYMANS[1], Skiffs.FERRYMANS[2]));
            double lx = Skiffs.FERRYLAMP[0], lz = Skiffs.FERRYLAMP[2]; var at = At(r.M, lx, Skiffs.FERRYLAMP[1], lz); int n = lamps.N; M4.Yxz(at[0], at[1], at[2], 0, r.Helm.Yaw, Reduced ? 0 : Math.Sin(t * 2.6 + r.Skill * 9) * .10, 1.15, lamps.Next()); if (EveNow <= .30) return; flames.Add(lamps.M[n]); double e = Evening.Sstep(.30, .55, EveNow); var over = At(r.M, lx, 0, lz - .20); var p = pools[Array.IndexOf(All, r)]; p.On = true; p.X = over[0]; p.Y = WaterY() + .012; p.Z = over[2]; p.Ry = r.Helm.Yaw; p.Wide = .8; p.Long = 1.5; p.Alpha = .32 * e;
            if (r.Mine) { glow.On = true; glow.X = at[0]; glow.Y = at[1] - .06; glow.Z = at[2]; glow.Size = .85; glow.Alpha = .45 * e; glow.Power = 1.5 * e; }
        }
        void Marks(double t)
        {
            double y = WaterY(), rock = Reduced ? 0 : 1, lit = Evening.Sstep(.30, .55, EveNow); var next = Ahead; for (int k = 0; k < Gates.Count; k++)
            {
                var g = Gates[k]; double since = Clock - g.Taken, hop = since >= 0 && since < 1.2 ? Math.Sin(since / 1.2 * Math.PI) * .10 : 0; foreach (int s in new[] { -1, 1 }) { var p = Drawn(g.X + Math.Cos(g.Yaw) * HALF * s, g.Z - Math.Sin(g.Yaw) * HALF * s); var part = s > 0 ? red : green; M4.Yxz(p[0], y + hop + rock * .012 * Math.Sin(t * 1.9 + k * 2 + s), p[1], rock * .06 * Math.Sin(t * 1.3 + k + s), g.Yaw, rock * .07 * Math.Sin(t * 1.6 + k * 1.7 + s), 1, part.Next()); if (EveNow <= .30) continue; var top = At(part.M[part.N - 1], 0, .655, 0); tops.Put(M4.T(top[0], top[1], top[2]), M4.S(1.5, 1.5, 1.5)); if (g != next) continue; var h = halos[(s + 1) / 2]; h.On = true; h.X = top[0]; h.Y = top[1]; h.Z = top[2]; h.Size = .9; h.Alpha = .5 * lit; }
            }
            foreach (var b in Breezes) { double since = Clock - b.Taken, size = since >= 0 && since < 8 ? Math.Max(0, 1 - since * 3) + Math.Max(0, since - 7) : 1; if (size < .02) continue; var p = Drawn(b.X, b.Z); M4.Yxz(p[0], y + .020 + rock * .012 * Math.Sin(t * 2 + b.S), p[1], 0, b.Yaw, 0, size * (1 + rock * .05 * Math.Sin(t * 2.6 + b.S)), puff.Next()); }
            // the two poles with the garland: first at the start, then, when half of the course is behind, at the finish
            bool early = Me.S < Long * .45; var at = early ? start : finish; double up = early ? 1 - Ease01((Me.S - 5) / 3) : Ease01((Me.S - Long * .5) / 4); if (up > .01) { foreach (int s in new[] { -1, 1 }) { var p = Drawn(at[0] + Math.Cos(at[2]) * POLES * s, at[1] - Math.Sin(at[2]) * POLES * s); poles.Put(M4.T(p[0], y - 2.3 * (1 - up), p[1]), M4.RY(at[2])); } var m = Drawn(at[0], at[1]); garland.Put(M4.T(m[0], y - 2.3 * (1 - up), m[1]), M4.RY(at[2])); }
            if (stray > .7 && St == "race") { var p = Point(Math.Min(Long, Me.S + 3)); var q = Drawn(p[0], p[1]); double yaw = Math.Atan2(q[0] - Me.Bx, q[1] - Me.Bz); arrow.Put(M4.T(Me.Bx, Me.By + 2.0 + rock * .05 * Math.Sin(t * 4), Me.Bz), M4.RY(yaw)); }
        }
        static double Ease01(double t) { t = Math.Max(0, Math.Min(1, t)); return t * t * (3 - 2 * t); }
        public const double POLES = 1.75;      // from the middle of the line to a pole

        // ---- from where one looks: over the stern, a little towards where the course goes on; higher where something on the shore would stand before the boat (CameraRig.Glass)
        public const double BACK = 4.3, WIDE = 50; static readonly double[] TILTS = { .36, .48, .62, .78, .96, 1.18 }, LOW = { .24, .36, .48, .62, .78, .96, 1.18 }; double gaze, tilt, seek, aside; bool looks;
        public void Eye(double dt, float[] g)
        {
            var h = Me.Helm; double on = Wrap(Way(Math.Min(Long, Me.S + 2.5)) - h.Yaw), want = Over ? Wrap(h.Yaw + 2.55) : Wrap(h.Yaw + (Math.Abs(on) < 1.4 ? .30 * on : 0)); bool fresh = !looks; looks = true; if (fresh) { gaze = want; seek = 0; } gaze = Wrap(gaze + Wrap(want - gaze) * (1 - Math.Exp(-1.7 * dt))); // when it is over: round to the bows, to see who sits in the boats; they lie in the left half of the picture, the places stand in the right one
            if (Over) { aside += (1 - aside) * (1 - Math.Exp(-1.3 * dt)); } else aside = 0; double ahead = 1.15 * (1 - aside), right = 1.25 * aside, tx = Me.Bx + Math.Sin(gaze) * ahead - Math.Cos(gaze) * right, tz = Me.Bz + Math.Cos(gaze) * ahead + Math.Sin(gaze) * right, ty = WaterY() + .62 - .08 * aside;
            if ((seek -= dt) <= 0) { seek = .2; rise = TILTS[TILTS.Length - 1]; foreach (double a in Over ? LOW : TILTS) if (Clear(tx, ty, tz, gaze, a)) { rise = a; break; } } tilt = fresh ? rise : tilt + (rise - tilt) * (1 - Math.Exp(-(rise > tilt ? 3.2 : 1.1) * dt)); g[0] = (float)tx; g[1] = (float)ty; g[2] = (float)tz; double far = BACK - .75 * aside; g[3] = (float)far; g[4] = (float)tilt; g[5] = (float)gaze; g[6] = (float)WIDE; g[7] = (float)far - .55f;
        }
        double rise;
        bool Clear(double tx, double ty, double tz, double yaw, double pitch)
        {
            double c = Math.Cos(pitch), s = Math.Sin(pitch); for (double d = 1.2; d <= BACK + .3; d += .35) { double x = tx - Math.Sin(yaw) * c * d, z = tz - Math.Cos(yaw) * c * d, y = ty + s * d; int i = (int)Math.Floor(x), j = (int)Math.Floor(z); if (i < 0 || j < 0 || i >= land.W || j >= land.H) continue; int q = land.Idx(i, j); if (sites.Navigable(q)) continue; if (land.StandY(x, z) + (land.Bld[q] != 0 ? 1.9 : land.Obj[q] != 0 ? 1.5 : .25) > y) return false; } return true;
        }

        public void Pose(Folk.Person f, ref Figure.Stance stance, ref Figure.Hands hands) { stance = Figure.Stance.Sit; hands = Figure.Hands.Knees;      // on the bench and at the helm; they wave before the start, and whoever has won is glad
            foreach (var r in All) if (r.F == f) { bool glad = St == "over" && (r.Fin >= 0 && Place(r) == 1 || r.Mine && Place(Me) == 1); hands = glad ? Figure.Hands.Up : St == "ready" && !r.Mine || St == "over" && r.Fin >= 0 ? Figure.Hands.Wave : r.Mine ? Me.Helm.Boost > .4 ? Figure.Hands.Up : Figure.Hands.Knees : Figure.Hands.Hold; } }

        public void End()
        {
            if (St == "off" || St == "") return; var b = Quay; int c = -1; if (b != null && sites.List.Contains(b)) { double r = Rowing.Rot0(b); c = Spot(b, -1.4 * Math.Sin(r), -1.4 * Math.Cos(r)); if (c < 0) c = Spot(b, 1.4 * Math.Cos(r), -1.4 * Math.Sin(r)); } int n = 0;
            foreach (var r in All) { var f = r.F; r.F = null; if (f == null) continue; if (c >= 0) { f.X = c % land.W + .5 + (n % 2 == 0 ? -.2 : .2); f.Z = c / land.W + .5 + (n - 1) * .22; } else { folk.HallSpot(folk.People.IndexOf(f) * 3 + 1, out double x, out double z); f.X = x; f.Z = z; } f.SitY = 0; f.Set = false; f.RotZ = 0; f.State = "idle"; f.Next = "idle"; f.Wait = .4 + .5 * n; n++; }
            St = "off"; Quay = null; Line = null; Gates.Clear(); Breezes.Clear(); Hide(); glow.On = false; foreach (var l in pools) l.On = false; foreach (var l in halos) l.On = false; X = Z = -1e3; C = -1;
        }
    }
}
