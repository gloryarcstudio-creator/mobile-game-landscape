// Step U1260: the shipyard at work (what is done when: Core/Shipbook, the pieces of the ship: Core/Shipware). Two or three shipwrights raise frames, nail planks and paint, another planes the next plank, neighbours and children look on. When the
// player looks on (Runtime/SlipPanel) the ship grows with every stroke, and a touch is a stroke of the hammer too. When all is done the props are knocked away, the ship slides into the water, its mast is raised, the sail comes down from its yard,
// and it sails away to neighbours far off, out of the picture of the map; a new keel is laid. Nothing is paid for it.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Shipwrights : Squarelife
    {
        public const string KIND = "shipyard"; public const int ADULTS = 6, KIDS = 3, HANDS = 4, SEATS = ADULTS + KIDS; public const double FLOOR = .060, PACE1 = 1.05, FALLS = .34, KNOCKS = 3.0, SLIDES = 4.6, RAISES = 2.8, SPREADS = 2.6, FOLLOWS = 13, LAYS = 1.5, CRUISES = 1.05, DRAUGHT = .385;      // seconds, but for the last two: how fast it sails, how deep it lies
        static readonly double[] MIDDLE1 = { 0, .40, .70 }, WOOD = { .40, .235, .100 }, TRESTLE = { 1.02, .35 };
        public Shipbook Ship = new Shipbook(); public Func<List<double[]>> Posts; public Func<double, double, bool> Before; public Action<double, double> Ripple; public Action Kept;      // what lies at anchor: x, z, how far a boat keeps off it; does something sail there just now?; rings on the water; something has changed that is worth keeping
        // work (also: all is done, it waits), knock (the props), slide, mast, sail, away, keel
        public string Show { get; private set; } = "work"; public double ShowT { get; private set; } public event Action<bool> Struck; public event Action Launched, Sailed;      // a stroke (with it a piece is done?); it goes down the slip; it is out of sight
        sealed class Yard { public Building B; public double X, Y, Z, Rot; public readonly double[] M = new double[16]; } readonly List<Yard> yards = new List<Yard>(); Yard slip; double counts, done = -1, enter, beat = 9, pace = PACE1, near, began, rip, splash; int strikes, lastpiece = -1;
        // the ship that leaves: its colours, the way it takes, how far it has come
        Shipbook leaves; readonly List<double[]> way = new List<double[]>(); double gone, speed, runs; bool sails; double floats, rolls, held, lets; readonly double[] hull = new double[16], launched = new double[4];
        readonly Part keel, rail, mast, ropes, sail, stripes, pennant, prop, wedge, trestle, plane, mallet, brush, man, mate, lamp, flame; readonly Part[] frames = new Part[Skiffs.FRAMES], planks = new Part[Skiffs.STRAKES * Skiffs.LENGTHS], decks = new Part[Skiffs.DECKS], coats = new Part[Skiffs.STRAKES], wholes = new Part[1]; readonly Light glow, pool;

        public Shipwrights(LandShape land, Lands lands, Construction sites, Folk folk, Kids kids) : base(land, lands, sites, folk, kids, 0, SEATS, Ways.Length, 1283)
        {
            Cool = 26; keel = NewPart("own_sy_keel", 1, true); for (int k = 0; k < frames.Length; k++) frames[k] = NewPart("own_sy_f" + k, 1, true); for (int k = 0; k < planks.Length; k++) planks[k] = NewPart("own_sy_p" + k, 1, true); for (int k = 0; k < decks.Length; k++) decks[k] = NewPart("own_sy_d" + k, 1, true); rail = NewPart("own_sy_d3", 1, true); for (int k = 0; k < coats.Length; k++) coats[k] = NewTinted("own_sy_c" + k, 1, true);
            wholes[0] = NewPart(Ship.Model, 4, true); mast = NewPart("own_sy_mast", 1, true); ropes = NewPart("own_sy_ropes", 1, false); sail = NewTinted("own_sy_sail", 1, true); stripes = NewTinted("own_sy_stripes", 1, true); pennant = NewTinted("own_sy_pennant", 1, true); prop = NewPart("own_sy_prop", 4 * Skiffs.PROPS, true); wedge = NewPart("own_sy_wedge", 4 * Skiffs.PROPS, true);
            trestle = NewPart("own_sy_trestle", 4, true); plane = NewPart("own_sy_plane", 4, true); mallet = NewPart("rs_wt_mallet", 4, true); brush = NewPart("rs_lw_brush", 4, true); man = NewPart("own_ferry_man", 1, true); mate = NewPart("own_sy_mate", 1, true); lamp = NewPart("own_stl_lamp", 1, true); flame = NewPart("rs_wm_core", 1, false, 0xffd27a); glow = NewLight(0xffb45a, false); pool = NewLight(0xffb850, true);
        }
        protected override string Hook => "shipwright"; public override string Title => "Верфь"; protected override string Kind => KIND; protected override int Youngest => KIDS; protected override double Opens => 190; protected override double Aslant => House == null ? 0 : Turned(House); protected override double Lift(double u, double v) => Math.Abs(u) < 1.99 && Math.Abs(v) < 1.99 ? FLOOR : 0; protected override int Wanted(int free) => Math.Max(3, Math.Min(ADULTS, free / 2));
        double Turned(Building b) => double.IsNaN(b.Rot) ? sites.YardRot(b.I, b.J) : b.Rot;

        // the water before the slips, where a new ship comes down: no buoy is laid there
        public static bool Lane(Construction sites, LandShape land, int c)
        {
            foreach (var b in sites.List) { if (b.T != KIND || b.Ruin) continue; double r = double.IsNaN(b.Rot) ? sites.YardRot(b.I, b.J) : b.Rot, si = Math.Sin(r), co = Math.Cos(r), x = c % land.W + .5 - b.I - 1, z = c / land.W + .5 - b.J - 1, ahead = x * si + z * co, beside = x * co - z * si; if (ahead > 1.4 && ahead < 6.8 && Math.Abs(beside) < 1.1) return true; } return false;
        }

        // ---- the yard: the cells round it from which one comes (left, right, behind), where everybody stands while they work and while the ship is launched
        static readonly double[][] Ways = Gated(); static double[][] Gated() { var L = new List<double[]>(); foreach (double a in new[] { -.5, .5, -1.5, 1.5 }) L.Add(new[] { -2.5, a }); foreach (double a in new[] { -.5, .5, -1.5, 1.5 }) L.Add(new[] { 2.5, a }); foreach (double a in new[] { -.5, .5, -1.5, 1.5 }) L.Add(new[] { a, -2.5 }); return L.ToArray(); }
        protected override double[][] Ins => Ways;
        // the shipyard takes four by four cells: one of those beside it, or none
        protected override int Gate(Building b, double[] at)
        {
            double r = Turned(b), co = Math.Round(Math.Cos(r)), si = Math.Round(Math.Sin(r)), x = at[0] * co + at[1] * si, z = -at[0] * si + at[1] * co; int i = b.I + 1 + (int)Math.Floor(x), j = b.J + 1 + (int)Math.Floor(z); if (!land.Inb(i, j)) return -1; int c = land.Idx(i, j), o = land.Obj[c]; return land.Bld[c] != 0 || o != 0 && o < 10 || Math.Abs(land.Heights[c] - land.Heights[land.Idx(b.I, b.J)]) > 1 || lands.Hidden(c) || land.Taken(c) || sites.WaterAt(c) || !folk.Walkable(c) ? -1 : c;
        }
        static readonly double[][] STANDS = { new[] { -.60, .38 }, new[] { .60, .38 }, new[] { 1.185, .35 }, new[] { -.60, .87 }, new[] { .96, 1.40 }, new[] { -1.13, .74 }, new[] { .80, 1.66 }, new[] { 1.06, 1.66 }, new[] { -1.02, 1.30 } },
            CHEERS = { new[] { -.86, 1.24 }, new[] { .86, 1.20 }, new[] { .98, .92 }, new[] { -.80, 1.70 }, new[] { .96, 1.46 }, new[] { -1.10, .98 }, new[] { .80, 1.74 }, new[] { 1.04, 1.72 }, new[] { -1.04, 1.50 } };
        protected override double[][] Road(int gate, int place, out double far)
        {
            var at = STANDS[Math.Max(0, place)]; var g = Ways[gate]; var p = new List<double[]>(); int side = gate < 4 ? -1 : gate < 8 ? 1 : g[0] < 0 ? -1 : 1, its = at[0] < 0 ? -1 : 1; if (gate >= 8) p.Add(new[] { side * 1.80, -2.20 }); else if (side > 0 || g[1] < .3) p.Add(new[] { side * 1.80, Math.Min(.22, g[1]) }); else p.Add(new[] { -1.87, g[1] });
            if (side < 0) { p.Add(new[] { -1.84, .22 }); p.Add(new[] { -.80, .22 }); } else { p.Add(new[] { 1.78, -.16 }); p.Add(new[] { .82, -.16 }); } if (its != side) { p.Add(new[] { side * .80, 1.72 }); p.Add(new[] { 0, 1.87 }); p.Add(new[] { its * .78, 1.74 }); } if (place == 2) { if (its != side) { p.Add(new[] { .80, -.12 }); } p.Add(new[] { 1.22, -.14 }); } p.Add(at); far = 0; for (int k = 1; k < p.Count; k++) far += Hyp(p[k][0] - p[k - 1][0], p[k][1] - p[k - 1][1]); return p.ToArray();
        }
        protected override int Vacant(bool kid) { for (int k = kid ? ADULTS : 0; k < (kid ? SEATS : ADULTS); k++) if (seats[k] == null) return k; return -1; }
        protected override void Put(Actor a) { var p = Cheers ? CHEERS[a.K] : STANDS[a.K]; a.U = p[0]; a.V = p[1]; a.Rise = 0; a.Rot = dir + (a.K == 2 ? -Math.PI / 2 : Math.Atan2(-a.U, .7 - a.V)); a.St = "there"; }
        protected override void Begins() { } protected override void Ends() { if (!sails) glow.On = false; }
        int Hands1 { get { int n = 0; foreach (var a in Actors) if (a.St == "there" && a.K < HANDS && a.K != 2 && a.H == null) n++; return n; } }

        // ---- what the player does
        public bool Ready => Show == "work" && Ship.Ready; public bool Working => Show == "work" && !Ship.Ready; public bool Cheers => Show is "knock" or "slide" or "mast" or "sail" || Show == "away" && ShowT < 7;
        // a stroke; false: there is nothing to strike just now
        public bool Strike() { if (!Working || beat < .10 || began < .8) return false; pace = PACE1; Hits(true); return true; }
        void Hits(bool counts1)
        {
            int kind = Ship.Kind; beat = 0; strikes++; bool whole = counts1 && Ship.Strike(); if (kind == Shipbook.PAINT) Hiss(1500, 700, .24, .020, .6); else { double f = (kind == Shipbook.FRAME ? 190 : kind == Shipbook.DECK ? 300 : 380) * (1 + .12 * Rand()); Beep(f, .07, .030, "triangle", f * .7); Hiss(1500, 600, .035, .034, 1.1); }
            if (!counts1) return; if (whole) { Beep(660, .07, .010, "sine", 880); Kept?.Invoke(); if (Ship.Ready) { Beep(523, .20, .014, "triangle"); Beep(659, .20, .014, "triangle", 0, .12); Beep(784, .42, .014, "triangle", 0, .24); } } Struck?.Invoke(whole);
        }
        // down the slip; false: it is not ready
        public bool Launch() { if (!Ready || slip == null) return false; Course(); Turn("knock"); return true; }
        void Turn(string to) { Show = to; ShowT = 0; }

        // ---- the way over the water: down from the slip, then out to where the map ends
        void Course()
        {
            way.Clear(); double si = Math.Sin(slip.Rot), co = Math.Cos(slip.Rot), x0 = slip.X + si * MIDDLE1[2], z0 = slip.Z + co * MIDDLE1[2]; bool Wet1(double x, double z) { int i = (int)Math.Floor(x), j = (int)Math.Floor(z); return !land.Inb(i, j) || sites.Navigable(land.Idx(i, j)); } double ahead = slip.B.I + 1, beside = slip.B.J + 1; var posts = new List<double[]>(); if (Posts != null) foreach (var p in Posts()) posts.Add(new[] { p[0], p[1], p[2] + .40 }); runs = 2.7; double best = -1; for (double r = 2.7; r < 3.55 && (r < 2.75 || Wet1(ahead + si * (1.7 + r), beside + co * (1.7 + r))); r += .1) { double free = 1.3; foreach (var p in posts) for (double e = -.8; e <= .9; e += .4) free = Math.Min(free, Hyp(x0 + si * (r + e) - p[0], z0 + co * (r + e) - p[1])); if (free + .01 * r > best) { best = free + .01 * r; runs = r; } }
            double x1 = x0 + si * runs, z1 = z0 + co * runs; way.Add(new[] { x0, z0, 0 }); way.Add(new[] { x1, z1, runs }); launched[0] = x1; launched[1] = z1; launched[2] = slip.Rot;
            var sea = new Seaway(land, c => sites.Navigable(c) && land.Obj[c] == 0 && !land.Planked(c), posts); var line = sea.Away(ahead + si * (MIDDLE1[2] + runs), beside + co * (MIDDLE1[2] + runs)); if (line != null) foreach (var q in line) Goes1(q[0] + TerraMath.Wdx(q[0], q[1]), q[1] + TerraMath.Wdz(q[0], q[1])); { var a = way[way.Count - 2]; var b = way[way.Count - 1]; double l = Math.Max(1e-6, Hyp(b[0] - a[0], b[1] - a[1])); if (line != null) Goes1(b[0] + (b[0] - a[0]) / l * 9, b[1] + (b[1] - a[1]) / l * 9); }
            // round what lies at anchor beside it: the line bends aside, and back again
            foreach (var o in posts) { int near1 = -1; double least = o[2]; for (int k = 1; k < way.Count; k++) { double d = Hyp(way[k][0] - o[0], way[k][1] - o[1]); if (d < least) { least = d; near1 = k; } } if (near1 < 0) continue; var c = way[near1]; double dx = least < .05 ? co : (c[0] - o[0]) / least, dz = least < .05 ? -si : (c[1] - o[1]) / least; if (!Wet1(c[0] + dx * (o[2] - least), c[1] + dz * (o[2] - least))) { dx = -dx; dz = -dz; least = -least; } foreach (var p in way) { double e = Math.Abs(p[2] - c[2]) / 3.2; if (e < 1 && p[2] > runs) { e = (1 - e * e) * (1 - e * e); p[0] += dx * (o[2] - least) * e; p[1] += dz * (o[2] - least) * e; } } }
            void Goes1(double x, double z) { var b = way[way.Count - 1]; double l = Hyp(x - b[0], z - b[1]); if (l > .2) way.Add(new[] { x, z, b[2] + l }); }
        }
        double Long => way.Count == 0 ? 0 : way[way.Count - 1][2];
        double[] On1(double s) { s = Math.Max(0, Math.Min(Long, s)); int a = 0, b = way.Count - 1; while (b - a > 1) { int m = (a + b) / 2; if (way[m][2] <= s) a = m; else b = m; } var p = way[a]; var q = way[b]; double t = (s - p[2]) / Math.Max(1e-9, q[2] - p[2]); return new[] { p[0] + (q[0] - p[0]) * t, p[1] + (q[1] - p[1]) * t }; }
        double[] Mean(double s) { double x = 0, z = 0; for (int k = -4; k <= 4; k++) { var p = On1(s + k * .32); x += p[0] / 9; z += p[1] / 9; } return new[] { x, z }; }

        void Shows(double dt)
        {
            ShowT += dt; beat += dt; began = Watched ? began + dt : 0; near = Watched || Show != "work" ? 2.5 : Math.Max(0, near - dt); switch (Show)
            {
                case "work": if (Ship.Ready || !On || Hands1 == 0 && !Watched || Hands1 == 0) break; if (began < 1.5 && Watched) break; if ((pace -= dt) <= 0) { pace = Ship.Kind == Shipbook.PAINT ? PACE1 * .8 : PACE1; Hits(Watched); } break;
                case "knock": { int n = (int)((ShowT - .5) / FALLS), was = (int)((ShowT - dt - .5) / FALLS); if (ShowT >= .5 && n != was && n <= Skiffs.PROPS) { Beep(240, .08, .034, "triangle", 150); Hiss(1200, 500, .05, .030, 1); beat = 0; strikes++; } if (ShowT >= KNOCKS && (held += dt) < 16 && !Clear1()) ShowT = KNOCKS; else if (ShowT >= KNOCKS) { held = 0; Turn("slide"); splash = 0; Launched?.Invoke(); Hiss(260, 180, 1.6, .050, .9); Beep(98, 1.2, .022, "triangle", 74); } } break;
                case "slide": { double s = Slid(ShowT) * runs; if (splash == 0 && s > 1.55) { splash = 1; Hiss(900, 240, 1.5, .085, .5); Hiss(420, 160, 1.1, .060, .7); Splash(46); } else if (splash == 1 && s > 2.25) { splash = 2; Splash(30); } if (splash > 0) Rings(dt, .12); if (ShowT >= SLIDES) { Turn("mast"); rolls = 1; Hiss(700, 300, .30, .030, .8); Beep(523, .20, .014, "triangle"); Beep(659, .20, .014, "triangle", 0, .14); Beep(784, .20, .014, "triangle", 0, .28); Beep(1046, .50, .014, "triangle", 0, .42); } } break;
                case "mast": if (ShowT - dt < RAISES * .8 && ShowT >= RAISES * .8) { Beep(150, .12, .034, "triangle", 110); Hiss(800, 300, .06, .030, 1); } if (ShowT >= RAISES) { Turn("sail"); Hiss(1700, 500, 1.3, .034, .5); } break;
                case "sail": if (ShowT >= SPREADS) { leaves = new Shipbook { Step = Shipbook.ALL, Side = Ship.Side, Band = Ship.Band, Name = Ship.Name }; Ship.Leaves(Rand); done = 0; lastpiece = -1; Kept?.Invoke(); sails = true; gone = runs; speed = 0; Turn("away"); } break;
                case "away": if (ShowT >= FOLLOWS || !sails) { Turn("keel"); Hiss(500, 260, .5, .020, .8); } break;
                case "keel": if (ShowT - dt < LAYS * .8 && ShowT >= LAYS * .8) { Beep(130, .16, .040, "triangle", 90); Hiss(700, 260, .08, .030, 1); } if (ShowT >= LAYS) { Turn("work"); enter = 0; pace = PACE1; } break;
            }
            if (Show is "slide" or "mast" or "sail" || sails) { floats += dt; rolls *= Math.Exp(-.55 * dt); } else floats = 0; if (sails) { bool way1 = true; if (Before != null && (lets -= dt) <= 0) foreach (double d in new[] { 1.4, 2.0, 2.6 }) { var q = On1(gone + d); if (Before(q[0], q[1])) way1 = false; } held = way1 ? Math.Max(0, held - dt) : held + dt; if (held > 7) { held = 0; lets = 8; } speed = way1 ? Math.Min(CRUISES, speed + .28 * dt) : Math.Max(0, speed - .9 * dt); gone += speed * dt; if (gone >= Long - .1) { sails = false; Sailed?.Invoke(); } else if (speed > .3) Rings(dt, .30); }
            // how far the pieces have come: after the strokes, quickly
            double to = Ship.Step * Shipbook.STROKES + Ship.Stroke; if (done < 0 || Math.Abs(to - done) > 2.5) done = to; else done = Math.Min(to, done + dt / .13); enter = Math.Min(1, enter + dt / .22); int piece = (int)(done / Shipbook.STROKES + 1e-6); if (piece != lastpiece) { lastpiece = piece; enter = 0; }
        }
        // nothing sails before the slip: else they wait until it has passed
        bool Clear1() { if (Before == null || way.Count < 2) return true; double si = Math.Sin(slip.Rot), co = Math.Cos(slip.Rot); for (double e = -1.2; e <= 2.4; e += .6) if (Before(launched[0] + si * e, launched[1] + co * e)) return false; return true; }
        // where the ship that sails away is; false: none does
        public bool Sails(out double x, out double z) { x = hull[12]; z = hull[14]; if (!sails) return false; var p = At(hull, 0, 0, MIDDLE1[2]); x = p[0]; z = p[2]; return true; }
        static double Slid(double t) { double k = Math.Max(0, Math.Min(1, t / SLIDES)); return k * k * (3 - 2 * k) * .55 + k * k * k * .45 + .45 * k * k * k * (1 - k) * 1.2; }
        void Splash(int many) { if (Clod == null) return; for (int k = 0; k < many; k++) { double s = Slid(ShowT) * runs + .95, side = Rand() < .5 ? -1 : 1, u = side * (.12 + .30 * Rand()), a = side * (.3 + .5 * Rand()), up = .7 + 1.1 * Rand(); double si = Math.Sin(slip.Rot), co = Math.Cos(slip.Rot), w = MIDDLE1[2] + s - .5 * Rand(), v = .2 + .5 * Rand(); Clod(slip.X + u * co + w * si, WaterY() + .02, slip.Z - u * si + w * co, a * co + v * si, up, -a * si + v * co, .7 + .5 * Rand(), .010 + .016 * Rand(), 0xe9f7f5); } }
        void Rings(double dt, double each) { if ((rip -= dt) > 0) return; rip = each; var p = At(hull, (Rand() - .5) * .5, .385, .2 + 1.2 * Rand()); Ripple?.Invoke(p[0], p[2]); }

        // ---- what is drawn: on the slip, under way, afloat
        protected override void Always(double dt)
        {
            if ((counts -= dt) <= 0 || On && slip == null) { counts = 1; yards.RemoveAll(y => !sites.List.Contains(y.B)); foreach (var b in Courts()) { var y = yards.Find(q => q.B == b); if (y == null) yards.Add(y = new Yard { B = b }); var o = Evening.Origin(land, b.I, b.J); y.X = o[0]; y.Y = o[1]; y.Z = o[2]; y.Rot = Turned(b); M4.Yxz(y.X, y.Y, y.Z, 0, y.Rot, 0, 1, y.M); } yards.RemoveAll(y => y.B.Ruin || lands.Hidden(land.Idx(y.B.I, y.B.J))); }
            pool.On = false; if (!On && !sails) glow.On = false; if (yards.Count == 0) { slip = null; if (Show != "work") Turn("work"); sails = false; return; } if (Show == "work") slip = On ? yards.Find(y => y.B == House) ?? yards[0] : yards[0]; else if (!yards.Contains(slip)) { slip = yards[0]; if (Show is "knock" or "slide" or "mast" or "sail") Turn("work"); } Shows(dt);
            foreach (var y in yards) { trestle.Put(y.M, M4.T(TRESTLE[0], FLOOR, TRESTLE[1])); if (!(y == slip && On)) plane.Put(y.M, M4.T(TRESTLE[0], FLOOR + .235, TRESTLE[1] + .10), M4.RY(-Math.PI / 2)); for (int k = 0; k < Skiffs.PROPS; k++) Props(y, k, y == slip ? Fallen(k) : 0); }
            bool moves = Show is "slide" or "mast" or "sail", empty = Show == "away"; foreach (var y in yards) if (y != slip || near < 2.5 - 1e-9 && near <= 0 || y == slip && Show == "work" && (near < 2.5 - 1e-9 || began < 2.5)) Wholly(y); if (near > 0 || Show != "work") { if (!empty) { if (moves) Slides(); else if (Show == "keel") M4.Into(hull, slip.M, M4.T(0, .9 * (1 - SStep(0, .8, ShowT / LAYS)), 0)); else for (int k = 0; k < 16; k++) hull[k] = slip.M[k]; Pieces(Ship, done, hull); if (moves) Rigged(Ship, Show == "slide" ? 0 : Show == "mast" ? ShowT / RAISES : 1, Show == "sail" ? ShowT / SPREADS : 0); else if (Show == "knock") Crew(Math.Min(1, ShowT / 1.2)); } }
            if (sails) { Sailing(); Pieces(leaves, Shipbook.ALL * Shipbook.STROKES, hull); Rigged(leaves, 1, 1); }
        }
        // the ship as it stands, in one piece. A new model takes a moment to be shaped: the one before stays so long
        void Wholly(Yard y) { string m = Ship.Model; if (wholes[0].Mesh != m && wholes[0].N == 0) { wholes[0].Mesh = m; } wholes[0].Add(y.M); }
        double Fallen(int k) => Show switch { "knock" => Math.Max(0, Math.Min(1, (ShowT - .5 - k * FALLS) / .55)), "slide" or "mast" or "sail" or "away" => 1, "keel" => 1 - SStep(.1, .95, ShowT / LAYS), _ => 0 };
        void Props(Yard y, int k, double fallen)
        {
            var o = Skiffs.Propfoot(k); var h = Skiffs.Prophead(k); double dx = h[0] - o[0], dy = h[1] - o[1], dz = h[2] - o[2], l = Math.Sqrt(dx * dx + dy * dy + dz * dz), side = o[0] < 0 ? -1 : 1, lean = -Math.Asin(dx / l), e = fallen * fallen; lean += (-side * 1.50 - lean) * e; prop.Put(y.M, M4.T(o[0] + side * .10 * e, o[1] + .012 * e, o[2]), M4.RX(Math.Atan2(dz, dy) * (1 - e) + (k - 2.5) * .10 * e), M4.RZ(lean), M4.S(1, l, 1)); wedge.Put(y.M, M4.T(o[0] + side * .14 * e, FLOOR, o[2] + .05 * e), M4.RY(.8 * e * side));
        }
        // down the slip and over the edge of the quay: the bow dips, then it lies on the water
        void Slides()
        {
            // while the stern is still on the slip the bow goes down to the water, then all of it lies there
            double s = (Show == "slide" ? Slid(ShowT) : 1) * runs, sinks = SStep(OFF1 - .15, OFF1 + .55, s), t = floats, dip = TIPS * SStep(.80, OFF1, s) * (1 - sinks), y = -.85 * Math.Sin(TIPS * SStep(.80, OFF1, s)) * (1 - sinks) + (WaterY() - DRAUGHT - slip.Y) * sinks, rock = Reduced ? 0 : rolls * sinks; if (Show == "slide") rock *= .6;
            M4.Into(hull, slip.M, M4.T(0, MIDDLE1[1] + y + (Show == "slide" ? 0 : .030 * rock * Math.Sin(t * 3.4)), MIDDLE1[2] + s), M4.RX(dip + .05 * rock * Math.Sin(t * 2.6)), M4.RZ(.085 * rock * Math.Sin(t * 2.1) + Swell(.012, 1.3)), M4.T(0, -MIDDLE1[1], -MIDDLE1[2]));
        }
        const double OFF1 = 2.10, TIPS = .33;      // where the stern leaves the slip; how steeply it goes down
        double Swell(double a, double w) => Reduced ? 0 : a * Math.Sin(floats * w);
        void Sailing()
        {
            var p = Mean(gone); var a = Mean(gone - .5); var b = Mean(gone + .5); double yaw = Math.Atan2(b[0] - a[0], b[1] - a[1]), k = 1 - SStep(0, 3.2, gone - runs); var was = Mean(runs); p[0] += (launched[0] - was[0]) * k; p[1] += (launched[1] - was[1]) * k; if (k > 0) yaw += Wrap(launched[2] - yaw) * k; double heel = Math.Max(-.08, Math.Min(.08, Wrap(Headed(gone + 1.2) - yaw) * -.16));
            M4.Into(hull, M4.T(p[0], WaterY() - DRAUGHT + MIDDLE1[1] + Swell(.012, 1.5), p[1]), M4.RY(yaw), M4.RX(Swell(.016, 1.2)), M4.RZ(heel + Swell(.014, .9)), M4.T(0, -MIDDLE1[1], -MIDDLE1[2]));
        }
        double Headed(double s) { var a = Mean(s - .5); var b = Mean(s + .5); return Math.Atan2(b[0] - a[0], b[1] - a[1]); }

        void Pieces(Shipbook ship, double at, double[] h)
        {
            int i = (int)(at / Shipbook.STROKES + 1e-6), kind = Shipbook.Kindof(i); double p = Math.Min(1, at / Shipbook.STROKES - i), e = SStep(0, 1, p), pops = .35 + .65 * SStep(0, 1, enter), off = 1 - e; keel.Add(h); int n = Shipbook.Of(i, Shipbook.FRAME), painted = Shipbook.Of(i, Shipbook.PAINT); bool shows = Show == "work" || i >= Shipbook.ALL; for (int k = 0; k < n; k++) frames[k].Add(h);
            if (kind == Shipbook.FRAME && shows) { var o = Skiffs.Frameheel(n); frames[n].Put(h, M4.T(o[0], o[1], o[2]), M4.RX(1.42 * off), M4.S(pops, pops, pops), M4.T(-o[0], -o[1], -o[2])); }
            n = Shipbook.Of(i, Shipbook.PLANK); for (int k = 0; k < n; k++) { int q = Shipbook.Order[k], strake = q / Skiffs.LENGTHS; if (strake < painted && strake < 7) continue; planks[q].Add(h); } if (kind == Shipbook.PLANK && shows) planks[Shipbook.Order[n]].Put(h, M4.T(0, .035 * off, 0), M4.S(1 + .30 * off, 1, 1));
            n = Shipbook.Of(i, Shipbook.DECK); for (int k = 0; k < n; k++) (k < Skiffs.DECKS ? decks[k] : rail).Add(h); if (kind == Shipbook.DECK && shows) (n < Skiffs.DECKS ? decks[n] : rail).Put(h, M4.T(0, .24 * off, 0));
            for (int k = 0; k < painted; k++) coats[k].Add(h, ship.Paint(k)); if (kind == Shipbook.PAINT && e > .02) { var c = ship.Paint(painted); coats[painted].Add(h, new[] { WOOD[0] + (c[0] - WOOD[0]) * e, WOOD[1] + (c[1] - WOOD[1]) * e, WOOD[2] + (c[2] - WOOD[2]) * e }); }
        }
        // those who sail it: one at the tiller, one on the hatch; up: they come up from below
        void Crew(double up) { double e = SStep(0, 1, up); if (e <= 0) return; man.Put(hull, M4.T(.105, Skiffs.Deckat(.1) + .045 - .36 * (1 - e), .090), M4.S(.95, .95, .95)); mate.Put(hull, M4.T(0, Skiffs.Deckat(.56) + .047 - .40 * (1 - e), Skiffs.Along(.56) + .07), M4.RY(.35), M4.S(1.2, 1.2, 1.2), M4.T(-.105, 0, -.408)); }
        // its lantern stands on the deck before the sail; in the evening it lights the sail, those on board and the water beside it
        void Lantern()
        {
            const double S = 1.45; double e = SStep(.30, .55, EveNow), z = Skiffs.Along(.63); lamp.Put(hull, M4.T(.17, Skiffs.Deckat(.63) + .089 * S, z), M4.S(S, S, S)); if (e <= 0) return; flame.Put(hull, M4.T(.17, Skiffs.Deckat(.63) + .089 * S, z), M4.S(S, S, S)); if (Show is "work" or "keel") return;
            var at = At(hull, .17, Skiffs.Deckat(.63) + .16, z + .06); glow.On = true; glow.Walks = true; glow.Far = 3.2; glow.X = at[0]; glow.Y = at[1]; glow.Z = at[2]; glow.Power = 1.5 * e; var by = At(hull, .30, 0, z); pool.On = true; pool.X = by[0]; pool.Y = WaterY() + .012; pool.Z = by[2]; pool.Ry = Math.Atan2(hull[8], hull[10]); pool.Wide = 1.1; pool.Long = 1.7; pool.Alpha = .30 * e;
        }
        void Rigged(Shipbook ship, double raised, double spread)
        {
            Crew(1); Lantern(); if (raised <= 0) return; double z = Skiffs.Along(Skiffs.MASTAT), foot = Skiffs.Deckat(Skiffs.MASTAT), up = SStep(.06, .80, raised), a = -1.50 * (1 - up), size = SStep(0, .10, raised); mast.Put(hull, M4.T(0, foot, z), M4.RX(a), M4.S(size, size, size), M4.T(0, -foot, -z)); double k = SStep(.80, 1, raised); if (k > .02) ropes.Put(hull, M4.T(0, .70, 0), M4.S(1, k, 1), M4.T(0, -.70, 0));
            double w = raised < 1 ? 0 : .05 + .95 * SStep(.05, .75, spread), sway = Reduced ? 0 : .03 * Math.Sin(floats * 1.7); if (w > 0) { var c = Evening.Lin(0xf7efdc); sail.In(c).Put(hull, M4.T(0, Skiffs.YARDAT, z + .036), M4.S(1, w, Math.Max(.1, (w + sway) * w))); stripes.In(ship.Paint(Skiffs.STRAKES - 1)).Put(hull, M4.T(0, Skiffs.YARDAT, z + .036), M4.S(1, w, Math.Max(.1, (w + sway) * w))); }
            if (k > .5) pennant.In(ship.Paint(Skiffs.STRAKES - 2)).Put(hull, M4.T(0, Skiffs.MASTTOP - .050, z), M4.RY(-1.05 + (Reduced ? 0 : .16 * Math.Sin(floats * 2.3))));
        }

        // ---- who does what
        protected override void Goes(double dt) { }
        // what the hammer strikes: on the piece that comes next, on a side, as near as somebody can stand to it between the props
        double[] Aim(int side, bool second)
        {
            int kind = Ship.Kind, n = Ship.Nth; double[] p; if (kind == Shipbook.FRAME) { p = Skiffs.Frameheel(n); p[0] = side * .10; p[1] += .03; } else if (kind == Shipbook.PLANK) { int q = Shipbook.Order[n]; p = Skiffs.Plankat(q / Skiffs.LENGTHS, q % Skiffs.LENGTHS, side); } else if (kind == Shipbook.PAINT) p = Skiffs.Strakeat(n, .46 + .16 * Math.Sin(clock * .8 + side), side); else p = Skiffs.Strakeat(Skiffs.STRAKES - 1, n >= Skiffs.DECKS ? .35 : .18 + .25 * n, side);
            double v = Between(p[2], second); double t = Math.Max(.02, Math.Min(.98, (v + .15) / 1.71)); if (kind is Shipbook.PLANK or Shipbook.PAINT) p = Skiffs.Strakeat(kind == Shipbook.PLANK ? Shipbook.Order[n] / Skiffs.LENGTHS : n, t, side); else if (kind == Shipbook.DECK) p = Skiffs.Strakeat(Skiffs.STRAKES - 1, t, side); else p[2] += Math.Max(-.12, Math.Min(.12, v - p[2])); return p;
        }
        static readonly double[][] GAPS = { new[] { .21, .55 }, new[] { .73, 1.01 }, new[] { 1.20, 1.42 } };
        static double Between(double z, bool second) { int best = 0; double least = 9; for (int k = 0; k < GAPS.Length; k++) { double d = Math.Abs(Math.Max(GAPS[k][0], Math.Min(GAPS[k][1], z)) - z); if (d < least) { least = d; best = k; } } if (second) { best = best == 0 ? 1 : best - 1; return (GAPS[best][0] + GAPS[best][1]) / 2; } return Math.Max(GAPS[best][0], Math.Min(GAPS[best][1], z)); }
        double[] Place(Actor a, out double[] aim)
        {
            aim = null; if (Cheers) return CHEERS[a.K]; if (a.H != null || a.K >= HANDS || a.K == 2 || !Working) return Working || a.K == 2 || a.H != null || a.K >= HANDS ? STANDS[a.K] : new[] { a.K == 1 ? .80 : -.80, a.K == 3 ? .98 : .34 };
            int side = a.K == 1 ? 1 : -1; aim = Aim(side, a.K == 3); double t = Math.Max(.02, Math.Min(.98, (aim[2] + .15) / 1.71)); bool clad = Shipbook.Of(Ship.Step, Shipbook.PLANK) > 12 || Ship.Kind != Shipbook.FRAME; double over = clad ? Math.Abs(Skiffs.Strakeat(5, t, side)[0]) + .125 : .40; return new[] { side * Math.Max(over, Math.Abs(aim[0]) + .15), aim[2] };
        }
        // round the props: out, along, in again
        bool Steps(Actor a, double u, double v, double dt) { double s = u < 0 ? -1 : 1, pace1 = WALKS * (a.H != null ? 1.1 : 1); if (Math.Abs(v - a.V) < .10 || Math.Abs(a.U) > .95 && Math.Abs(u) > .95) return Go(a, u, v, dt, pace1); if (Math.Abs(a.U) < .765) { Go(a, s * .77, a.V, dt, pace1); return false; } Go(a, Math.Abs(a.U) * s, v, dt, pace1); return false; }
        protected override void Acts(Actor a, double dt)
        {
            double hop = 0; switch (a.St)
            {
                case "come": if (Along(a, dt, false)) { a.St = "there"; a.T = 0; } break;
                case "there":
                    { var p = Place(a, out var aim); if (!Steps(a, p[0], p[1], dt)) break; if (a.K == 2 && !Cheers) { a.V = p[1] + .05 * Math.Sin(Planes); Turned(a, -Math.PI / 2, dt, 8); } else if (aim != null) Turned(a, Math.Atan2(aim[0] - a.U, aim[2] - a.V), dt, 9); else { double tx = 0, tz = .7; if (Show is "slide" or "mast" or "sail" or "away") tz = .7 + runs * (Show == "slide" ? Slid(ShowT) : 1); Turned(a, Math.Atan2(tx - a.U, tz - a.V) + .12 * Math.Sin(clock * .6 + a.Ph * 3), dt, 4); }
                      if (!Reduced && Cheers && Show != "knock" && ShowT > .2 * a.K) hop = Math.Abs(Math.Sin(clock * 7.2 + a.Ph * 2)) * (a.H != null ? .045 : .016); if (!Watched && !Cheers && (Left <= 0 || Wet > .5) && a.T > 2) Leaves(a); } break;
                case "out": if (Along(a, dt, true)) { Frees(a); return; } break;
            }
            Rise(a, hop); if (a.H == null) a.F.RotX = a.St == "there" && Working && a.K < HANDS && a.K != 2 && Ship.Kind == Shipbook.FRAME ? .28 : 0;
        }
        double Planes => clock * 3.1; double Planed => TRESTLE[1] + .17 * Math.Sin(Planes);

        // ---- tools and hands. swing: 1 the hammer is on the wood, 0 it is raised
        bool Mine(Actor a) => a.K == 3 ? (strikes & 1) == 1 : (strikes & 1) == 0 || !seats3; bool seats3 => seats[3] != null && seats[3].St == "there";
        double Swing(Actor a) { double w = Mine(a) ? 1 - SStep(.02, .40, beat) : 0; bool next1 = !Mine(a) || !seats3; if (next1 && pace < .13 && Watched) w = Math.Max(w, 1 - pace / .13); return w; }
        bool Busy(Actor a, out double[] aim) { aim = null; if (a.St != "there" || a.H != null || a.K >= HANDS || a.K == 2 || !Working) return false; var p = Place(a, out aim); return aim != null && Hyp(p[0] - a.U, p[1] - a.V) < .04; }
        // the hammer's hand and how far it leans, in the figure's own frame
        void Held1(Actor a, double[] aim, out double x, out double y, out double z, out double tilt)
        {
            double far = Hyp(aim[0] - a.U, aim[2] - a.V), w = Swing(a); const double L = .150; double z1 = Math.Min(.150, Math.Max(.05, far - .045)), s = Math.Max(0, Math.Min(.95, (far - .030 - z1) / L)), t1 = Math.Asin(s), y1 = Math.Max(.13, Math.Min(.440, aim[1] - FLOOR - L * Math.Cos(t1))); x = -.050 - .020 * (1 - w); y = y1 + .030 * (1 - w); z = z1 - .055 * (1 - w); tilt = t1 - 1.05 * (1 - w); Reaches(ref x, ref y, ref z, -1);
        }
        static void Reaches(ref double x, ref double y, ref double z, int side) { double dx = x - side * Grips.ARM_X, dy = y - Grips.ARM_Y, l = Math.Sqrt(dx * dx + dy * dy + z * z), most = Grips.REACH - .004; if (l <= most) return; double k = most / l; x = side * Grips.ARM_X + dx * k; y = Grips.ARM_Y + dy * k; z *= k; }
        protected override void Things(double dt)
        {
            if (slip == null) return; foreach (var a in Actors)
            {
                if (a.St != "there" || a.H != null) continue; if (a.K == 2 && !Cheers) { plane.Put(slip.M, M4.T(TRESTLE[0], FLOOR + .235, Planed), M4.RY(-Math.PI / 2)); if (Watched && Clod != null && Math.Cos(Planes) > .9 && Rand() < dt * 9) { Out(TRESTLE[0], Planed + .05, out double cx1, out double cz1); Clod(cx1, y0 + FLOOR + .28, cz1, (Rand() - .5) * .3, .35, (Rand() - .5) * .3, .5, .006, 0xd9b17a); } continue; }
                if (a.K >= HANDS || a.K == 2 || !Working && Show != "knock") continue; Out(a.U, a.V, out double x, out double z); double yaw = a.Rot, y = y0 + FLOOR; if (!Busy(a, out var aim)) { (Ship.Kind == Shipbook.PAINT ? brush : mallet).Put(M4.T(x, y, z), M4.RY(yaw), M4.T(CARRIED[0], CARRIED[1], CARRIED[2]), Ship.Kind == Shipbook.PAINT ? M4.RY(Math.PI) : M4.RX(1.45), Ship.Kind == Shipbook.PAINT ? M4.RX(.15) : M4.RY(Math.PI / 2), Ship.Kind == Shipbook.PAINT ? M4.S(1, 1, 1) : M4.S(1.15, 1.15, 1.15)); continue; } if (Ship.Kind == Shipbook.PAINT) { Brushes(a, aim, out double bx, out double by, out double bz); brush.Put(M4.T(x, y, z), M4.RY(yaw), M4.T(bx, by, bz), M4.RY(Math.PI), M4.RX(.15)); } else { Held1(a, aim, out double hx, out double hy, out double hz, out double tilt); mallet.Put(M4.T(x, y, z), M4.RY(yaw), M4.T(hx, hy, hz), M4.RX(tilt), M4.RY(Math.PI / 2), M4.S(1.15, 1.15, 1.15)); }
            }
            double eve = EveNow; if (Show is "slide" or "mast" or "sail" or "away") return; if (eve > .35) { glow.On = true; glow.Walks = Watched; glow.Far = Watched ? 3.0 : 1.8; Out(-.95, .55, out double lx, out double lz); glow.X = lx; glow.Y = y0 + .72; glow.Z = lz; glow.Power = SStep(.35, .75, eve) * (Watched ? 1.6 : 1.0); } else glow.On = false;
        }
        static readonly double[] CARRIED = { -.088, .118, .040 };      // the tool in the hand that hangs down, from one piece to the next
        void Brushes(Actor a, double[] aim, out double x, out double y, out double z) { double far = Hyp(aim[0] - a.U, aim[2] - a.V); x = -.045; y = Math.Max(.12, Math.Min(.44, aim[1] - FLOOR + .018 * Math.Sin(clock * 6 + a.Ph))); z = Math.Max(.02, far - .185); Reaches(ref x, ref y, ref z, -1); }

        public override void Pose(Folk.Person f, ref Figure.Stance stance, ref Figure.Hands hands) { var a = Of(f); if (a == null || a.St == "way") return; stance = Figure.Stance.Stand; hands = a.St == "there" && Cheers && Show != "knock" && a.K % 2 == 0 ? Figure.Hands.Wave : Figure.Hands.Down; }
        public override void Pose(Kids.Kid h, ref Figure.Stance stance, ref Figure.Hands hands) { var a = Of(h); if (a == null || a.St == "way") return; stance = Figure.Stance.Stand; hands = a.St == "there" && Cheers && Show != "knock" ? Figure.Hands.Up : Figure.Hands.Down; }
        public override void Grasp(Kids.Kid h, out Grips.At? right, out Grips.At? left) { right = left = null; }
        public override void Grasp(Folk.Person f, out Grips.At? right, out Grips.At? left)
        {
            right = left = null; var a = Of(f); if (a == null || a.St != "there") return; if (a.K == 2 && !Cheers) { right = Local(a, TRESTLE[0], FLOOR + .300, Planed - .045, -1); left = Local(a, TRESTLE[0], FLOOR + .285, Planed + .045, 1); return; }
            if (Busy(a, out var aim)) { double x, y, z; if (Ship.Kind == Shipbook.PAINT) Brushes(a, aim, out x, out y, out z); else Held1(a, aim, out x, out y, out z, out _); right = new Grips.At(x, y, z); if (Ship.Kind != Shipbook.PAINT) { double far = Hyp(aim[0] - a.U, aim[2] - a.V), lx = .070, ly = Math.Min(.43, aim[1] - FLOOR - .01), lz = far - .035; if (Hyp(Hyp(lx - Grips.ARM_X, ly - Grips.ARM_Y), lz) < Grips.REACH) left = new Grips.At(lx, ly, lz); } return; }
            if (a.K < HANDS && (Working || Show == "knock")) { right = new Grips.At(CARRIED[0], CARRIED[1], CARRIED[2]); return; } if (Cheers && Show != "knock" && a.K % 2 == 1) { double c = .012 + .040 * Math.Abs(Math.Sin(clock * 8.3 + a.Ph * 5)); right = new Grips.At(-c, .262, .118); left = new Grips.At(c, .262, .118); }
        }
        Grips.At Local(Actor a, double px, double py, double pz, int side) { double yaw = a.Rot - dir, s = Math.Sin(yaw), c = Math.Cos(yaw), dx = px - a.U, dz = pz - a.V, x = dx * c - dz * s, y = py - FLOOR, z = dx * s + dz * c; Reaches(ref x, ref y, ref z, side); return new Grips.At(x, y, z); }

        // ---- what is said, and where one looks
        public override string Says(Folk.Person f) { var a = Of(f); return a == null ? null : Words4(a); }
        public override string Says(Kids.Kid h) { var a = Of(h); return a == null ? null : Words4(a); }
        string Words4(Actor a) => a.St == "out" ? "идёт с верфи домой" : a.St is "way" or "come" ? a.H == null && a.K < HANDS ? "идёт на верфь работать" : "идёт смотреть на корабль" : Cheers ? "провожает новый корабль" : a.K == 2 && a.H == null ? "строгает доску для корабля" : a.K < HANDS && a.H == null ? Working ? Ship.Kind == Shipbook.PAINT ? "красит новый корабль" : "строит новый корабль" : "любуется готовым кораблём" : "смотрит, как строят корабль";
        static readonly string[] WORKS = { "Шпангоуты", "Обшивка", "Палуба", "Покраска" }; public string Stage => Ready ? "Корабль готов" : Working ? WORKS[Ship.Kind] + ": " + (Ship.Nth + 1) + " из " + Shipbook.Many(Ship.Kind) : "";
        public string Tells()
        {
            switch (Show)
            {
                case "knock": return held > .3 ? "Пропускают чужой корабль" : "Выбивают подпорки"; case "slide": return "Пошёл! Корабль сходит на воду"; case "mast": return "Ставят мачту"; case "sail": return "Поднимают парус"; case "away": return "Уходит к дальним соседям. Счастливого пути!"; case "keel": return "Закладывают новый киль"; default: return Ready ? "Можно спускать на воду" : Stage + ". Касайтесь, чтобы помочь";
            }
        }
        public string Leaving => leaves == null || Show != "away" ? Ship.Called : leaves.Called;
        // all of the ship (−1, 0), the hands of those who work (1), from the bow (2): a point of the world and how wide it is
        public double[] Look(int k, out double wide)
        {
            wide = 1.15; if (slip == null) return null; bool under = Show is "slide" or "mast" or "sail"; if (under || Show == "away" && sails) { var p = At(hull, 0, Show is "mast" or "sail" or "away" ? .95 : .55, .70); wide = Show == "slide" ? 1.35 : Show == "away" ? 1.55 + .6 * SStep(0, 4, ShowT) : 1.55; if (Show == "slide") { var o = At(slip.M, 0, .5, .9); double e = SStep(0, .5, ShowT / SLIDES); p = new[] { o[0] + (p[0] - o[0]) * e, o[1] + (p[1] - o[1]) * e, o[2] + (p[2] - o[2]) * e }; } return p; }
            if (k < 0) { wide = 1.55; return At(slip.M, 0, .55, .45); } if (k == 1 && Working) { var q = Aim(-1, false); wide = .46; return At(slip.M, -.34, Math.Max(.34, Math.Min(.52, q[1])), q[2]); } wide = 1.05; return At(slip.M, 0, .50, .72);
        }
        public double Facing => slip == null ? 0 : slip.Rot;
    }
}
