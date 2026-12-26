// Step U943: the dog sled of the snowy valley, the page's updateDogSled (v64) that never came to this game (Core/Dweller). Six huskies in three pairs draw a sled with its load and a musher on the runners
// behind. They run from one end of the open snow to the other, stop, get their breath with wagging tails and are off again, barking, with little bells on their harness; behind the sled lie its two tracks
// until the snow has covered them. The leaders look for the way: over level snow only, round trees, houses and boulders and round where the reindeer graze; everybody else runs where they ran. Where somebody
// stands in the way the team waits. The models are this game's own.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class DogTeam : Dweller
    {
        public static readonly string[] MADE = { "own_dsg_grey", "own_dsg_red", "own_dsg_tail", "own_dsg_redtail", "own_dsg_fore", "own_dsg_hind", "own_dsg_sled", "own_dsg_man", "own_dsg_line", "own_snow_puff" };
        public const int PAIRS = 3, DOGS = 2 * PAIRS, TRACKS = 200; const double SIZE = 1.22, ROUND = 9.5, FAST = 1.30, APART = .50, SIDE = .086, BACK = 1.95, LASTS = 40, WIDE = .20;     // BACK: how far the middle of the sled is behind the leaders
        static readonly double[][] HIP = { new[] { -.034, .125, .072 }, new[] { .034, .125, .072 }, new[] { -.034, .128, -.074 }, new[] { .034, .128, -.074 } };
        public struct Mark { public double X, Y, Z, A, L, T; }
        public readonly Part Grey, Red, Tails, RedTails, Fore, Hind, Sled, Man, Lines, Trail, Snow; public readonly List<Mark> Tracks = new List<Mark>(); public readonly List<Stable.Puff> Spray = new List<Stable.Puff>();
        readonly List<double[]> trail = new List<double[]>(), way = new List<double[]>(); readonly double[][] at = new double[PAIRS + 2][]; readonly double[] low = { -1, -1, -1, -1, -1 };
        public double X, Z, A, V, Run; public int Trips, Legs; double rest, stuck, bark, bell, puff, markX, markZ, phase; int left; bool routing, there;
        public bool Runs => way.Count > 0; public Dweller[] Round = new Dweller[0];       // whom it goes round

        public DogTeam(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 944) : base(land, lands, sites, folk, seed, SNOW, 3, 22, 24)
        {
            Grey = NewPart(MADE[0], DOGS, true); Red = NewPart(MADE[1], DOGS, true); Tails = NewPart(MADE[2], DOGS, true); RedTails = NewPart(MADE[3], DOGS, true); Fore = NewPart(MADE[4], 2 * DOGS, true); Hind = NewPart(MADE[5], 2 * DOGS, true); Sled = NewPart(MADE[6], 1, true); Man = NewPart(MADE[7], 1, true); Lines = NewPart(MADE[8], PAIRS + 2 * DOGS, false);
            Trail = NewPart("rs_ski_track", TRACKS, false); Snow = NewPart(MADE[9], 24, false, 0xf4f7fc, .38); for (int k = 0; k < at.Length; k++) at[k] = new double[4];
        }
        protected override void Gone() { there = false; way.Clear(); trail.Clear(); Tracks.Clear(); Spray.Clear(); V = 0; }

        // level snow only; when it looks for its way, none where the others of this land graze
        protected override bool Step(int a, int b) => land.Heights[a] == land.Heights[b];
        protected override bool Mine(int c)
        {
            if (!base.Mine(c)) return false; if (!routing) return true; double x = c % land.W + .5, z = c / land.W + .5; if (Hyp(x - Hx, z - Hz) > ROUND) return false; foreach (var d in Round) if (d.Fade > .05 && Hyp(x - d.Mx, z - d.Mz) < 3) return false; return true;
        }
        // there must be a wide field to run on
        protected override bool Fits(int c) { int n = 0; double hx = c % land.W, hz = c / land.W; foreach (int e in Around(c, 14)) if (Hyp(e % land.W - hx, e / land.W - hz) < ROUND) n++; return n >= 110; }
        // is there room for the team along this line
        bool Broad(double x0, double z0, double x1, double z1)
        {
            double dx = x1 - x0, dz = z1 - z0, l = Hyp(dx, dz); if (l < 1e-6) return true; double sx = dz / l * WIDE, sz = -dx / l * WIDE; return Straight(x0, z0, x1, z1) && Straight(x0 + sx, z0 + sz, x1 + sx, z1 + sz) && Straight(x0 - sx, z0 - sz, x1 - sx, z1 - sz);
        }

        void Start()
        {
            for (int n = 0; n < 40 && !there; n++)
            {
                double a = Rand() * 2 * Math.PI, b = Rand() * 2 * Math.PI, r = Rand() * 4; X = Hx + Math.Sin(a) * r; Z = Hz + Math.Cos(a) * r; double bx = X - Math.Sin(b) * 2.6, bz = Z - Math.Cos(b) * 2.6; if (!land.Inb((int)Math.Floor(X), (int)Math.Floor(Z)) || !land.Inb((int)Math.Floor(bx), (int)Math.Floor(bz)) || !Life(CellAt(bx, bz)) || !Broad(bx, bz, X, Z)) continue;
                there = true; A = b; V = 0; rest = 1.5 + Rand() * 3; left = 0; markX = markZ = double.NaN; trail.Clear(); for (int k = 86; k >= 0; k--) trail.Add(new[] { X - Math.Sin(b) * k * .03, Z - Math.Cos(b) * k * .03 }); for (int k = 0; k < low.Length; k++) low[k] = -1;
            }
        }
        // a way of eight steps or more over the open snow, straight on rather than back, its corners cut where there is room
        bool Route()
        {
            routing = true; try
            {
                int c0 = CellAt(X, Z); if (!base.Mine(c0)) return false; var all = Around(c0, 18); int goal = -1; double best = -1e9;
                for (int q = 0; q < 14; q++) { int c = all[(int)(Rand() * all.Count)]; int n = Steps(c); if (n < 7) continue; double x = c % land.W + .5, z = c / land.W + .5, off = Math.Abs(Swing(Math.Atan2(x - X, z - Z) - A)), good = Math.Min(n, 14) * .25 - off * 1.4; if (good > best) { best = good; goal = c; } }
                if (goal < 0) return false; var cells = Way(goal); way.Clear(); double px = X, pz = Z; int at0 = 0;
                // close beside a tree: to the middle of its own cell first
                if (!Broad(X, Z, cells[0] % land.W + .5, cells[0] / land.W + .5)) { px = c0 % land.W + .5; pz = c0 / land.W + .5; way.Add(new[] { px, pz }); }
                while (at0 < cells.Count)
                {
                    int to = at0; for (int k = at0; k < cells.Count; k++) { double x = cells[k] % land.W + .5, z = cells[k] / land.W + .5; if (Broad(px, pz, x, z)) to = k; } px = cells[to] % land.W + .5; pz = cells[to] / land.W + .5; way.Add(new[] { px, pz }); at0 = to + 1;
                }
                Legs++; return way.Count > 0;
            }
            finally { routing = false; }
        }

        // somebody stands so near before the leaders
        bool Held()
        {
            double x = X + Math.Sin(A) * .45, z = Z + Math.Cos(A) * .45, wx = x + TerraMath.Wdx(x, z), wz = z + TerraMath.Wdz(x, z), y = land.StandY(X, Z); var round = land.Around;
            for (int k = 0; k < round.Count; k++) { ref readonly var b = ref round[k]; if (ReferenceEquals(b.Whose, this) || Math.Abs(b.Y - y) > .3 || b.Thick < .06 || Ours(b.X, b.Z)) continue; if (Hyp(b.X - wx, b.Z - wz) < .30 + b.Half) return true; }
            return false;
        }
        // Runtime/Draws tells of the dogs themselves as of all animals
        bool Ours(double wx, double wz) { for (int k = 0; k < PAIRS; k++) if (Hyp(at[k][0] + TerraMath.Wdx(at[k][0], at[k][1]) - wx, at[k][1] + TerraMath.Wdz(at[k][0], at[k][1]) - wz) < .22) return true; return false; }

        void Go(double dt)
        {
            double far = 0, want = 0;
            if (way.Count == 0)
            {
                if ((rest -= dt) <= 0)
                {
                    if (left <= 0) { left = 2 + (int)(Rand() * 3); Trips++; } if (Route()) { stuck = 0; left--; if (V < .1 && NearBy(X, Z, 15)) Bark(3); } else { rest = 1.5; left = 0; if (++fails > 5) { fails = 0; Gone(); return; } return; }
                }
            }
            if (way.Count > 0)
            {
                double px = X, pz = Z; foreach (var w in way) { far += Hyp(w[0] - px, w[1] - pz); px = w[0]; pz = w[1]; }
                double dx = way[0][0] - X, dz = way[0][1] - Z, d = Hyp(dx, dz); if (d < (way.Count > 1 ? Broad(X, Z, way[1][0], way[1][1]) ? .75 : .18 : .16)) { way.RemoveAt(0); fails = 0; if (way.Count == 0) { rest = left > 0 ? 0 : 6 + Rand() * 7; if (left > 0) { Go(0); return; } } }
                double da = Swing(Math.Atan2(dx, dz) - A); A += Math.Max(-2.6 * dt, Math.Min(2.6 * dt, da)); want = FAST * Math.Max(.30, 1 - Math.Abs(da) * .5); if (left <= 0) want = Math.Min(want, .25 + far * .8); if (Held()) want = 0;
            }
            V += Math.Max(-2.4 * dt, Math.Min(1.1 * dt, want - V)); double s = V * dt; if (s <= 0) { if (way.Count > 0 && (stuck += dt) > 6) { way.Clear(); rest = 1; left = 0; } return; }
            double nx = X + Math.Sin(A) * s, nz = Z + Math.Cos(A) * s; if (!land.Inb((int)Math.Floor(nx), (int)Math.Floor(nz))) { way.Clear(); return; } int c = CellAt(nx, nz), was = CellAt(X, Z);
            if (c != was && (!Life(c) || !Step(c, was))) { V = Math.Min(V, .15); if ((stuck += dt) > 1.5) { way.Clear(); rest = .5; left = 0; } if (way.Count > 0) A += Math.Max(-5 * dt, Math.Min(5 * dt, Swing(Math.Atan2(way[0][0] - X, way[0][1] - Z) - A))); return; }
            stuck = 0; X = nx; Z = nz; Run += s; phase += s / .085; var last = trail[trail.Count - 1]; if (Hyp(X - last[0], Z - last[1]) >= .03) { trail.Add(new[] { X, Z }); if (trail.Count > 110) trail.RemoveAt(0); }
        }
        int fails;
        void Bark(int n) { for (int q = 0; q < n; q++) Beep(520 + 40 * (q % 2), .07, .010, "square", 410, q * .22 + Rand() * .05); }

        // so far behind the leaders on the way they have run, and where it leads there
        void Behind(double far, double[] r)
        {
            double sum = 0; double[] a = null; for (int k = trail.Count - 1; k >= 0; k--)
            {
                double ax = a == null ? X : a[0], az = a == null ? Z : a[1]; var b = trail[k]; double d = Hyp(ax - b[0], az - b[1]); if (d > 1e-6 && sum + d >= far) { double e = (far - sum) / d; r[0] = ax + (b[0] - ax) * e; r[1] = az + (b[1] - az) * e; r[2] = Math.Atan2(ax - b[0], az - b[1]); return; } sum += d; a = b;
            }
            r[0] = trail[0][0]; r[1] = trail[0][1]; r[2] = Math.Atan2(trail[1][0] - trail[0][0], trail[1][1] - trail[0][1]);
        }
        double Level(int k, double x, double z, double dt) { double y = land.StandY(x, z); return low[k] = low[k] < 0 || dt <= 0 ? y : low[k] + (y - low[k]) * Math.Min(1, dt * 9); }

        public override void Update(double dt, double t)
        {
            Hide(); bool on = Here(dt, 22, 46, .8); Fade += ((on ? 1 : 0) - Fade) * Math.Min(1, dt * .7); if (Fade < .02) { if (!on && there) Gone(); return; }
            if (!there) { if (on) Start(); if (!there) return; }
            Go(dt); if (!there) return; double go = Math.Min(1, V / .5);
            for (int k = 0; k < PAIRS; k++)
            {
                var p = at[k]; Behind(k * APART, p); double pull = k == 0 ? Swing(A - p[2]) : 0; p[2] += pull; p[3] = Level(k, p[0], p[1], dt);
                for (int s = -1; s <= 1; s += 2)
                {
                    // each in a stride of its own: a gallop, both fore legs and then both hind legs, the back going up and down with them
                    int n = k * 2 + (s > 0 ? 1 : 0); double q = phase + n * 1.9, x = p[0] + Math.Cos(p[2]) * SIDE * s, z = p[1] - Math.Sin(p[2]) * SIDE * s, lift = Math.Max(0, Math.Sin(q)) * .030 * go + (1 - go) * .003 * Math.Sin(t * 13 + n * 2), rock = Math.Cos(q) * .10 * go, size = SIZE * Fade * (1 - .03 * ((n * 7) % 3));
                    var dog = M4.Yxz(x + TerraMath.Wdx(x, z), p[3] + lift, z + TerraMath.Wdz(x, z), rock, p[2] + (1 - go) * .12 * Math.Sin(t * .7 + n * 2.3), 0, size); (n % 3 == 1 ? Red : Grey).Add(dog); (n % 3 == 1 ? RedTails : Tails).Put(dog, M4.T(0, .142, -.104), M4.RZ(Math.Sin(t * (3 + 9 * (1 - go)) + n) * (.10 + .22 * (1 - go))));
                    for (int l = 0; l < 4; l++) (l < 2 ? Fore : Hind).Put(dog, M4.T(HIP[l][0], HIP[l][1], HIP[l][2]), M4.RX((l < 2 ? Math.Sin(q + .25 * l) : -Math.Sin(q + .5 + .25 * l)) * .78 * go - rock));
                }
            }
            Pull(dt, t, go); if (dt > 0) { Leave(dt); Noise(dt, go); }
            if (Fade > .7 && Runs) Tell("dogsled1", "По снежной долине промчалась собачья упряжка");
        }

        void Pull(double dt, double t, double go)
        {
            var p = at[PAIRS]; Behind(BACK, p); p[3] = Level(PAIRS, p[0], p[1], dt); var f = at[PAIRS + 1]; Behind(BACK - .30, f); f[3] = Level(PAIRS + 1, f[0], f[1], dt); double turn = Math.Atan2(f[0] - p[0], f[1] - p[1]), slope = -Math.Atan2(f[3] - p[3], .30), size = 1.1 * Fade, shake = Math.Sin(phase * .7) * .012 * go;
            var sled = M4.Yxz(p[0] + TerraMath.Wdx(p[0], p[1]), p[3] + .004, p[1] + TerraMath.Wdz(p[0], p[1]), slope, turn, shake, size); Sled.Add(sled);
            // the musher stands on the runners, leans into the turns and with a foot helps along now and then
            double lean = Math.Max(-.25, Math.Min(.25, Swing(A - turn) * .25)); Man.Put(sled, M4.T(0, .024, -.372), M4.RZ(-lean), M4.RX(.05 + .05 * go + Math.Sin(phase * .35) * .025 * go + (1 - go) * .01 * Math.Sin(t * 1.3)));
            // the middle line goes from the front of the sled between the dogs to the leaders, and from it a tug to each harness
            var r = new double[3]; r[0] = sled[12] + sled[8] * .345 + sled[4] * .085; r[1] = sled[13] + sled[9] * .345 + sled[5] * .085; r[2] = sled[14] + sled[10] * .345 + sled[6] * .085;
            for (int k = PAIRS - 1; k >= 0; k--)
            {
                var q = at[k]; double wx = q[0] + TerraMath.Wdx(q[0], q[1]), wz = q[1] + TerraMath.Wdz(q[0], q[1]), y = q[3] + .135 * SIZE * Fade, fx = wx + Math.Sin(q[2]) * .02, fz = wz + Math.Cos(q[2]) * .02; if (Hyp(fx - r[0], fz - r[2]) > .02) M4.Stick(r[0], r[1], r[2], fx, y, fz, 0, Lines.Next());
                foreach (int s in new[] { -1, 1 }) M4.Stick(fx - Math.Sin(q[2]) * .16, y - .02, fz - Math.Cos(q[2]) * .16, wx + Math.Cos(q[2]) * SIDE * s + Math.Sin(q[2]) * .02, y + .035, wz - Math.Sin(q[2]) * SIDE * s + Math.Cos(q[2]) * .02, 0, Lines.Next()); r[0] = fx; r[1] = y; r[2] = fz;
            }
        }

        // the tracks of the runners and the snow they throw up
        void Leave(double dt)
        {
            for (int k = Tracks.Count - 1; k >= 0; k--) { var q = Tracks[k]; q.T += dt; if (q.T > LASTS) Tracks.RemoveAt(k); else Tracks[k] = q; }
            var p = at[PAIRS]; double x = p[0] - Math.Sin(p[2]) * .30, z = p[1] - Math.Cos(p[2]) * .30, wx = x + TerraMath.Wdx(x, z), wz = z + TerraMath.Wdz(x, z); if (double.IsNaN(markX)) { markX = wx; markZ = wz; } double l = Hyp(wx - markX, wz - markZ);
            if (l > .22)
            {
                double a = Math.Atan2(wx - markX, wz - markZ), mx = (wx + markX) / 2, mz = (wz + markZ) / 2; foreach (int s in new[] { -1, 1 }) Tracks.Add(new Mark { X = mx + Math.Cos(a) * .093 * s, Z = mz - Math.Sin(a) * .093 * s, Y = land.StandY(x, z) + .006, A = a, L = l + .02 }); if (Tracks.Count > TRACKS) Tracks.RemoveRange(0, Tracks.Count - TRACKS); markX = wx; markZ = wz;
            }
            foreach (var q in Tracks) Trail.Put(M4.T(q.X, q.Y, q.Z), M4.RY(q.A), M4.S(1.3 * Math.Min(1, (LASTS - q.T) / 10) * Fade, 1, q.L));
            if (V > .5 && (puff -= dt) <= 0 && NearBy(p[0], p[1], 16)) { puff = .09; if (Spray.Count >= 24) Spray.RemoveAt(0); int s = Rand() < .5 ? -1 : 1; double a = p[2] + Math.PI + s * (.4 + Rand() * .5); Spray.Add(new Stable.Puff { X = wx + Math.Cos(p[2]) * .10 * s, Y = p[3] + .015, Z = wz - Math.Sin(p[2]) * .10 * s, Vx = Math.Sin(a) * .22, Vz = Math.Cos(a) * .22, S = .030 + Rand() * .035 }); }
            for (int k = Spray.Count - 1; k >= 0; k--) { var f = Spray[k]; f.T += dt * 1.7; if (f.T > 1.3) { Spray.RemoveAt(k); continue; } f.X += f.Vx * dt; f.Z += f.Vz * dt; f.Y += (.22 - f.T * .36) * dt; double b = Stable.PuffSize(f) * .7; Snow.Put(M4.T(f.X, f.Y, f.Z), M4.S(b, b, b)); }
        }
        void Noise(double dt, double go)
        {
            if (!NearBy(X, Z, 14)) return; if (go > .5 && (bell -= dt) <= 0) { bell = .19 + Rand() * .12; Beep(2150 + Rand() * 650, .10, .0032, "sine"); if (Rand() < .3) Hiss(2600, 1500, .35, .005, .8); } if ((bark -= dt) <= 0) { bark = 5 + Rand() * 8; Bark(1 + (int)(Rand() * 2)); }
        }
    }

    public static partial class Herds
    {
        static readonly double[] HUSKYGREY = { .165, .172, .190 }, HUSKYRED = { .37, .185, .085 }, HUSKYWHITE = { .87, .87, .86 }, HARNESS = { .62, .060, .040 };
        static void Husky(Sculpt m, double[] coat)
        {
            var h = new Hide(new[,] { { -.118, .131, .014, .018, .018 }, { -.106, .130, .037, .037, .036 }, { -.070, .126, .0500, .047, .046 }, { -.020, .124, .0540, .047, .051 }, { .030, .126, .0550, .051, .057 }, { .070, .134, .0510, .053, .058 }, { .096, .142, .0390, .044, .046 }, { .110, .148, .0230, .026, .028 } });
            double[] In(double u, double w) => Mix(coat, HUSKYWHITE, Ease(-.02, -.42, Math.Sin(w) + .10 * Math.Sin(u * 3))); h.Draw(m, 18, 4, In); foreach (int s in new[] { -1, 1 }) { double W(double a) => s > 0 ? a : Math.PI - a; Fur(m, h, .5, 6.3, W(-.55), W(1.45), 74, .024, .0072, In, 9600 + s, 1.3); }
            var neck = new Hide(new[,] { { .050, .144, .044, .044, .052 }, { .076, .166, .0425, .040, .049 }, { .098, .183, .0380, .035, .040 }, { .112, .192, .0280, .025, .029 } }); double[] On(double u, double w) => Mix(coat, HUSKYWHITE, Ease(.25, -.25, Math.Sin(w))); neck.Draw(m, 16, 3, On);
            for (int k = 0; k < 46; k++) { double u = .3 + 2.3 * Sculpt.Dice(k, 9611), w = 2 * Math.PI * Sculpt.Dice(k, 9612); double[] p = neck.At(u, w), g = neck.Out(u, w); Lock(m, Plus(p, g, -.003), Sculpt.Unit(C(g[0] * .4, -.75, -.65)), g, .024 + .010 * Sculpt.Dice(k, 9613), .0080, On(u, w), .85 + .3 * Sculpt.Dice(k, 9614), 0); }
            var head = new Hide(new[,] { { .086, .194, .024, .021, .026 }, { .100, .197, .0420, .034, .038 }, { .126, .195, .0470, .036, .042 }, { .152, .186, .0380, .0285, .036 }, { .172, .176, .0260, .0190, .0255 }, { .194, .172, .0220, .0165, .0210 }, { .211, .171, .0185, .0140, .0165 }, { .220, .171, .0110, .0090, .0100 } });
            // a dark cap that comes down to a point between the eyes, white cheeks and brows
            head.Draw(m, 20, 4, (u, w) => { double s = Math.Sin(w); return Mix(HUSKYWHITE, coat, Math.Max(Ease(.30, .55, s) * Ease(3.1, 2.4, u), Ease(.90, .97, s) * Ease(5.2, 4.2, u))); });
            Ball(m, 0, .1830, .2165, .0112, .0088, .0082, NOSEY); foreach (int s in new[] { -1, 1 }) { Ball(m, .0300 * s, .2030, .1590, .0052, .0072, .0072, C(.26, .50, .70)); Ball(m, .0322 * s, .2030, .1618, .0036, .0040, .0044, C(.012, .010, .010)); Ball(m, .0330 * s, .2058, .1640, .0018, .0018, .0018, C(.9, .9, .9)); }
            Ears(m, C(.0270, .2240, .1120), C(.20, 1, -.02), C(.22, .05, 1), .0460, .0170, coat, C(.52, .42, .38));
            // the harness: round the chest, behind the fore legs and along the back
            foreach (double u in new[] { 5.15, 3.4 }) { var ring = new List<double[]>(); for (int k = 0; k <= 16; k++) { double w = 2 * Math.PI * k / 16; ring.Add(Plus(h.At(u, w), h.Out(u, w), .0075)); } m.Stick(ring, Even(17, .0050), HARNESS, t => 1.05, 6); }
            foreach (int s in new[] { -1, 1 }) { var line = new List<double[]>(); for (int k = 0; k <= 6; k++) { double u = 5.15 - 4.4 * k / 6, w = Math.PI / 2 - s * (.75 - .60 * k / 6); line.Add(Plus(h.At(u, w), h.Out(u, w), .0080)); } m.Stick(line, Even(7, .0042), HARNESS, t => 1.05, 5); } foreach (int s in new[] { -1, 1 }) Orb(m, Plus(h.At(5.15, Math.PI / 2 - s * .45), h.Out(5.15, Math.PI / 2 - s * .45), .0150), .0072, .0072, .0072, y => Lit(C(.86, .60, .12), .9 + .4 * y), 9, 6);
        }
        static void HuskyGrey(Sculpt m) => Husky(m, HUSKYGREY);
        static void HuskyRed(Sculpt m) => Husky(m, HUSKYRED);
        // a brush curled over the back
        static void HuskyTail(Sculpt m) => HuskyTail(m, HUSKYGREY);
        static void HuskyRedTail(Sculpt m) => HuskyTail(m, HUSKYRED);
        static void HuskyTail(Sculpt m, double[] coat)
        {
            var at = new[] { C(0, -.004, .010), C(0, .020, -.022), C(0, .054, -.034), C(0, .082, -.018), C(0, .088, .012), C(0, .074, .034) }; m.Stick(at, new[] { .0110, .0140, .0165, .0165, .0140, .0050 }, coat, t => 1, 9);
            for (int k = 0; k < 70; k++) { double t = (k + .5) / 70 * 4.7; int i = Math.Min(4, (int)t); double e = t - i, w = k * 2.4; var p = C(0, at[i][1] + (at[i + 1][1] - at[i][1]) * e, at[i][2] + (at[i + 1][2] - at[i][2]) * e); var d = Sculpt.Unit(Sculpt.Less(at[i + 1], at[i])); var g = Sculpt.Unit(C(Math.Cos(w), Math.Sin(w) * d[2], -Math.Sin(w) * d[1])); Lock(m, Plus(p, g, .009), Sculpt.Unit(C(g[0] * .55 + d[0], g[1] * .55 + d[1], g[2] * .55 + d[2])), g, .032 + .010 * Sculpt.Dice(k, 9621), .0078, t > 3.3 ? HUSKYWHITE : coat, .9 + .3 * Sculpt.Dice(k, 9622), 0, true); }
        }
        static double[,] Hung(double[,] row, double hip) { var r = (double[,])row.Clone(); for (int k = 0; k < r.GetLength(0); k++) r[k, 0] -= hip; return r; }
        static void HuskyFore(Sculpt m) => Leg(m, 0, 0, Hung(HPAW, .125), y => HUSKYWHITE, HUSKYWHITE);
        static void HuskyHind(Sculpt m) => Leg(m, 0, 0, Hung(HHOCK, .128), y => HUSKYWHITE, HUSKYWHITE);
        static void TugLine(Sculpt m) => m.Stick(new[] { C(0, 0, 0), C(0, .5, 0), C(0, 1, 0) }, Even(3, .0036), C(.085, .070, .060), t => 1, 5);

        static void SnowPuff(Sculpt m) => Orb(m, C(0, 0, 0), 1, 1, 1, y => C(1, 1, 1), 10, 7);

        static void DogSled(Sculpt m)
        {
            double[] ash = C(.52, .31, .125), dark = C(.33, .175, .066), hide = C(.60, .46, .30), cloth = C(.150, .240, .420), wool = C(.60, .075, .050), rope = C(.62, .52, .34);
            foreach (int s in new[] { -1, 1 })
            {
                m.Stick(new[] { C(.085 * s, .0100, -.4200), C(.085 * s, .0080, -.1000), C(.085 * s, .0080, .1800), C(.085 * s, .0200, .2600), C(.084 * s, .0520, .3200), C(.076 * s, .0860, .3480), C(.058 * s, .1050, .3380) }, new[] { .0075, .0080, .0085, .0085, .0080, .0075, .0065 }, ash, t => 1, 8);
                foreach (double z in new[] { -.2100, -.0300, .1500 }) m.Stick(new[] { C(.085 * s, .0100, z), C(.082 * s, .0800, z + .006) }, Even(2, .0068), dark, t => 1.05, 7);
                m.Stick(new[] { C(.0800 * s, .1800, -.2250), C(.0860 * s, .1480, -.0400), C(.0850 * s, .1220, .1600), C(.0720 * s, .1080, .3000), C(.0560 * s, .1050, .3420) }, new[] { .0062, .0066, .0066, .0062, .0058 }, ash, t => 1, 7);
                m.Stick(new[] { C(.0850 * s, .0140, -.2000), C(.0830 * s, .1400, -.2300), C(.0800 * s, .2500, -.2620) }, new[] { .0075, .0072, .0068 }, ash, t => 1, 7); foreach (double z in new[] { -.1200, .0600, .2200 }) m.Stick(new[] { C(.0830 * s, .0820, z), C(.0850 * s, .1380 - .0600 * (z + .12), z + .010) }, Even(2, .0048), dark, t => 1.1, 6);
                Beam(m, C(.0850 * s, .0195, -.3700), C(.0190, .0045, .0620), dark, 9630 + s, 2);
            }
            m.Stick(new[] { C(-.0800, .2500, -.2620), C(-.0600, .2640, -.2680), C(0, .2690, -.2700), C(.0600, .2640, -.2680), C(.0800, .2500, -.2620) }, Even(5, .0070), ash, t => t > .25 && t < .75 ? .55 : 1, 8); m.Stick(new[] { C(-.0570, .1050, .3400), C(0, .1030, .3500), C(.0570, .1050, .3400) }, Even(3, .0062), dark, t => 1, 7);
            foreach (double z in new[] { -.2050, -.0250, .1560 }) Beam(m, C(0, .0820, z), C(.0860, .0060, .0090), dark, 9640 + (int)(z * 100), 1); for (int k = 0; k < 5; k++) Beam(m, C(-.0640 + .0320 * k, .0920, .0150), C(.0125, .0042, .2350), Lit(ash, .92 + .05 * (k % 3)), 9650 + k, 2);
            // its load: a chest, two sacks and a rolled blanket under a rope
            Beam(m, C(0, .1370, .1500), C(.0600, .0400, .0560), C(.44, .245, .095), 9660, 2); foreach (double x in new[] { -.0360, .0360 }) Beam(m, C(x, .1370, .1500), C(.0070, .0418, .0578), Lit(WROUGHT, 1.8), 9661, 1); Orb(m, C(-.0250, .1450, .0100), .0520, .0520, .0620, y => Lit(hide, .82 + .24 * y), 16, 10); Orb(m, C(.0350, .1410, -.0950), .0480, .0470, .0580, y => Lit(cloth, .85 + .3 * y), 16, 10); m.Stick(new[] { C(-.0250, .1920, .0300), C(-.0240, .2060, .0360) }, new[] { .0130, .0190 }, hide, t => 1.1, 9); m.Stick(new[] { C(.0350, .1840, -.0800), C(.0350, .1960, -.0760) }, new[] { .0120, .0180 }, cloth, t => 1.2, 9);
            m.Stick(new[] { C(-.0760, .1960, .1500), C(0, .1980, .1500), C(.0760, .1960, .1500) }, Even(3, .0240), wool, t => 1, 12); foreach (double x in new[] { -.0480, 0, .0480 }) m.Stick(new[] { C(x - .0050, .1970, .1500), C(x + .0050, .1970, .1500) }, Even(2, .0247), C(.86, .80, .66), t => 1, 12);
            foreach (double z in new[] { .1100, .1900, -.0050, -.1000 }) m.Stick(new[] { C(-.0850, .1300, z), C(-.0640, .1760 + (z > .05 ? .028 : .010), z), C(0, z > .05 ? .2230 : .2010, z), C(.0640, .1760 + (z > .05 ? .028 : .010), z), C(.0850, .1300, z) }, Even(5, .0030), rope, t => 1, 5);
        }
        // the musher holds on to the bar: a red parka, a fur cap with its flaps down
        static void Musher(Sculpt m)
        {
            Somebody(m, 0, -1, C(.62, .105, .060), C(.115, .125, .170), C(.24, .12, .05), new Manner { ArmL = 1.42, ArmR = 1.42, OutL = -.10, OutR = -.10, Apart = .06, LegL = .05, LegR = -.05 }); double[] fur = C(.40, .255, .130), pale = C(.72, .60, .44);
            Turn(m, new[,] { { .0780, .4120 }, { .0810, .4300 }, { .0760, .4500 }, { .0580, .4680 }, { .0300, .4770 }, { 0, .4790 } }, 20, (k, w) => Lit(fur, .84 + .06 * k)); foreach (int s in new[] { -1, 1 }) Orb(m, C(.0800 * s, .3760, .0040), .0140, .0360, .0280, y => Lit(pale, .92 + .14 * y), 12, 8);
            // thick fur round the cap, the collar and the hem
            void Trim(double r, double y, double thick, double deep, int seed) => Turn(m, new[,] { { r - thick, y - thick * .4 }, { r, y - thick }, { r + thick * .85, y - thick * .45 }, { r + thick, y + thick * .15 }, { r + thick * .5, y + thick * .85 }, { r - thick * .6, y + thick } }, 26, (k, w) => Lit(pale, .80 + .06 * k + .22 * Sculpt.Dice(Math.Round(w * 26 / (2 * Math.PI)), seed + k)), (k, w) => 1 + .05 * (Sculpt.Dice(Math.Round(w * 26 / (2 * Math.PI)) % 26, seed + 7) - .5), deep);
            Trim(.0800, .4120, .0150, .98, 9671); Trim(.0560, .3020, .0150, .92, 9681);
        }
    }
}
