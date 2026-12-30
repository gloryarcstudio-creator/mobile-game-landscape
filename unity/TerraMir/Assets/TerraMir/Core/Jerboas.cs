// Step U946: the jerboas of the warm sands, the page's updateJerboas (v64) that never came to this game (Core/Dweller). Five of them live round a hole in the sand: they sit and nibble, stand up on their long hind
// legs and look about, and bound away in a zigzag, the tail with its black and white brush streaming behind and balancing every leap. Where one comes down beside another, that one jumps straight up. When somebody
// walks by they all make for the hole and are gone; after a while one looks out, and if it is quiet they come out again one after another. They are about in the evening too. The models are this game's own.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Jerboas : Dweller
    {
        public static readonly string[] MADE = { "own_jrb_body", "own_jrb_head", "own_jrb_haunch", "own_jrb_shin", "own_jrb_foot", "own_jrb_tail", "own_jrb_brush", "own_jrb_hole" };
        public const int N = 5, LINKS = 6; public const double SIZE = 1.45, HAUNCH = .030, SHIN = .043, FOOT = .046, ROUND = 2.7, SCARED = 1.25; const double SEAT = .046, LINK = .026;
        public enum Does { Hides, Peeps, Sits, Stands, Leaps }
        public sealed class One { public Does Does; public double X, Z, A, T, X0, Z0, X1, Z1, E, Dur, High, Ph, Up, Look; public int Left, Zig = 1; public bool Home, Pop; public readonly double[] Pose = new double[5]; public bool Posed; }
        public readonly List<One> All = new List<One>(); public int Leaps, Pops, Frights; double calm, look, squeak; int asks;
        public readonly Part Bodies, Heads, Haunches, Shins, Feet, Tails, Brushes, Hole; readonly double[] body = new double[16], link = new double[16];

        public Jerboas(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 947) : base(land, lands, sites, folk, seed, SAND, 8, 11, 20)
        {
            Bodies = NewPart(MADE[0], N, true); Heads = NewPart(MADE[1], N, true); Haunches = NewPart(MADE[2], 2 * N, true); Shins = NewPart(MADE[3], 2 * N, true); Feet = NewPart(MADE[4], 2 * N, true); Tails = NewPart(MADE[5], N * LINKS, true); Brushes = NewPart(MADE[6], N, true); Hole = NewPart(MADE[7], 1, false);
        }
        protected override void Gone() { All.Clear(); calm = 0; }

        // the haunch, the shin and the foot (0: straight down, forward is more), how the body lies and how high its hips are: as it sits, stands up, pushes off, flies, comes down
        static readonly double[] SITS = { 1.25, -.75, 1.57, -.28, .0430 }, STANDS = { .55, -.42, 1.45, -1.02, .0660 }, PUSHES = { -.25, -.70, -.35, -.62, .0980 }, FLIES = { 1.35, -.55, .75, -.10, .0600 }, LANDS = { 1.15, .10, 1.35, .22, .0700 };

        bool Same(double x, double z) { int i = (int)Math.Floor(x), j = (int)Math.Floor(z); if (!land.Inb(i, j)) return false; int c = land.Idx(i, j); return Life(c) && land.Heights[c] == land.Heights[Home] && !land.Drowned(x, z); }
        bool Clear(double x0, double z0, double x1, double z1) { for (int q = 1; q <= 8; q++) if (!Same(x0 + (x1 - x0) * q / 8, z0 + (z1 - z0) * q / 8)) return false; return Straight(x0, z0, x1, z1); }
        bool Free(One me, double x, double z) => All.TrueForAll(o => o == me || o.Does == Does.Hides || Hyp(o.X1 - x, o.Z1 - z) > .20);
        bool Somebody(double x, double z, double r) { foreach (var f in folk.People) if (Math.Abs(f.X - x) < r && Math.Abs(f.Z - z) < r && Hyp(f.X - x, f.Z - z) < r) return true; return KidsNear != null && KidsNear(x, z, r) > 0; }

        public override void Update(double dt, double t)
        {
            Hide(); bool on = Here(dt, 18, 38, 1.2); Fade += ((on ? 1 : 0) - Fade) * Math.Min(1, dt * .8); if (Fade < .02) { if (!on && All.Count > 0) Gone(); return; }
            if (All.Count == 0) { if (!on) return; for (int k = 0; k < N; k++) All.Add(new One { X = Hx, Z = Hz, X1 = Hx, Z1 = Hz, A = Rand() * 2 * Math.PI, T = .3 + k * .5 + Rand() * .4, Ph = Rand() * 2 * Math.PI }); }
            // one of them after another looks round; when one is frightened all are off
            if ((look -= dt) <= 0) { look = .12; var o = All[asks++ % N]; if (o.Does != Does.Hides && Somebody(o.X, o.Z, SCARED)) Fright(); }
            Hole.Put(M4.T(Hx + TerraMath.Wdx(Hx, Hz), land.StandY(Hx, Hz), Hz + TerraMath.Wdz(Hx, Hz)), M4.S(SIZE * Fade, SIZE * Fade, SIZE * Fade)); calm = Math.Max(0, calm - dt); squeak -= dt;
            foreach (var o in All) { Go(o, dt, t); if (o.Does != Does.Hides) Draw(o, dt, t); }
            if (Fade > .7 && All.Exists(o => o.Does != Does.Hides)) Tell("jerboa1", "По тёплым пескам прыгают тушканчики");
        }
        void Fright()
        {
            if (calm < 6) { Frights++; if (NearBy(Hx, Hz, 11) && squeak <= 0) { squeak = 3; Beep(2350, .06, .006, "sine", 2700); Beep(2500, .06, .005, "sine", 2850, .1); } }
            calm = 11; foreach (var o in All) { o.Home = o.Does != Does.Hides; if (o.Does == Does.Sits || o.Does == Does.Stands) o.T = Math.Min(o.T, .05 + Rand() * .25); }
        }

        void Go(One o, double dt, double t)
        {
            if (o.Does == Does.Leaps)
            {
                o.E += dt / o.Dur; double e = Math.Min(1, o.E); o.X = o.X0 + (o.X1 - o.X0) * e; o.Z = o.Z0 + (o.Z1 - o.Z0) * e; if (e < 1) return; Leaps++; o.X = o.X1; o.Z = o.Z1; bool pop = o.Pop; o.Pop = false;
                if (o.Home && Hyp(o.X - Hx, o.Z - Hz) < .02) { o.Does = Does.Hides; o.Home = false; o.T = 5 + Rand() * 7; return; }
                // whoever it comes down beside jumps up
                if (!pop && !o.Home) foreach (var q in All) if (q != o && (q.Does == Does.Sits || q.Does == Does.Stands) && !q.Home && Hyp(q.X - o.X, q.Z - o.Z) < .42 && Rand() < .7) { Pops++; Leap(q, q.X, q.Z, .52, .30); q.Pop = true; break; }
                if (o.Home || --o.Left > 0 && !pop) { if (Next(o)) return; } o.Does = Does.Sits; o.T = 1 + Rand() * 3; return;
            }
            if ((o.T -= dt) > 0) return;
            switch (o.Does)
            {
                // it looks out first, and comes out if all is quiet and no other is just looking out
                case Does.Hides: if (calm > 0 || All.Exists(q => q.Does == Does.Peeps) || Somebody(Hx, Hz, SCARED + .5)) { o.T = .6 + Rand(); return; } o.Does = Does.Peeps; o.T = 1.2 + Rand() * 1.6; o.A = Rand() * 2 * Math.PI; o.X = o.X1 = Hx; o.Z = o.Z1 = Hz; o.Up = 0; o.Posed = false; return;
                case Does.Peeps: if (calm > 0) { o.Does = Does.Hides; o.T = 4 + Rand() * 5; return; } o.Left = 1 + (int)(Rand() * 3); if (!Next(o)) { o.A += 1.7; o.T = .3; } return;
                case Does.Stands: if (o.Home) break; o.Does = Does.Sits; o.T = .5 + Rand() * 2; return;
            }
            if (o.Home) { if (!Next(o)) { o.Home = false; o.Does = Does.Hides; o.T = 6; } return; }
            if (Rand() < .34) { o.Does = Does.Stands; o.T = 1.4 + Rand() * 2; return; }
            o.Left = 3 + (int)(Rand() * 5); if (!Next(o)) { o.Does = Does.Sits; o.A += Math.PI * (.5 + Rand()); o.T = .5; }
        }
        // the next leap: homeward straight to the hole, else on, now a little to the left, now to the right
        bool Next(One o)
        {
            if (o.Home)
            {
                double dx = Hx - o.X, dz = Hz - o.Z, d = Hyp(dx, dz), l = d < .62 ? d : .42; o.A = d > .01 ? Math.Atan2(dx, dz) : o.A; Leap(o, l == d ? Hx : o.X + dx / d * l, l == d ? Hz : o.Z + dz / d * l, .27, .10 + .12 * l); return true;
            }
            o.Zig = -o.Zig; for (int k = 0; k < 9; k++)
            {
                double a = o.A + o.Zig * (.25 + Rand() * .5) + (k > 1 ? (Rand() - .5) * .9 * k : 0), l = .30 + Rand() * .18, x = o.X + Math.Sin(a) * l, z = o.Z + Math.Cos(a) * l, home = Hyp(x - Hx, z - Hz);
                if (home > ROUND || home < .26 || !Clear(o.X, o.Z, x, z) || !Free(o, x, z)) continue; o.A = a; Leap(o, x, z, .36 + Rand() * .06, .12 + Rand() * .06); return true;
            }
            return false;
        }
        void Leap(One o, double x, double z, double dur, double high) { o.Does = Does.Leaps; o.E = 0; o.X0 = o.X; o.Z0 = o.Z; o.X1 = x; o.Z1 = z; o.Dur = dur; o.High = high; }

        static double Soft(double a, double b, double x) { double t = Math.Max(0, Math.Min(1, (x - a) / (b - a))); return t * t * (3 - 2 * t); }
        void Draw(One o, double dt, double t)
        {
            double e = o.Does == Does.Leaps ? Math.Max(0, Math.Min(1, o.E)) : 0, size = SIZE * Fade; var p = o.Pose; var want = o.Does == Does.Leaps ? e < .22 ? PUSHES : e < .60 ? FLIES : e < .92 ? LANDS : SITS : o.Does == Does.Sits ? SITS : STANDS; double k = o.Posed ? Math.Min(1, dt * (o.Does == Does.Leaps ? 1.0 / o.Dur * 6.5 : 7)) : 1; o.Posed = true; for (int i = 0; i < 5; i++) p[i] += (want[i] - p[i]) * k;
            double x = o.X + TerraMath.Wdx(o.X, o.Z), z = o.Z + TerraMath.Wdz(o.X, o.Z), ground = land.StandY(o.X, o.Z), lift = o.High * 4 * e * (1 - e), spin = o.Pop ? 1.9 * o.Zig * Soft(.1, .9, e) : 0; if (o.Does == Does.Leaps) { double g0 = land.StandY(o.X0, o.Z0), g1 = land.StandY(o.X1, o.Z1); ground = Math.Max(ground, g0 + (g1 - g0) * e); }
            o.Up += ((o.Does == Does.Peeps ? 1 : 0) - o.Up) * Math.Min(1, dt * 5); double under = o.Does == Does.Peeps ? -.100 + .055 * o.Up : o.Home && Hyp(o.X1 - Hx, o.Z1 - Hz) < .02 ? -.10 * Soft(.72, 1, e) : 0;
            // the paws hold something it nibbles at; a peeping or standing one turns its head
            double nib = o.Does == Does.Sits && Math.Sin(t * .9 + o.Ph) > -.2 ? .10 * Math.Sin(t * 21 + o.Ph) : 0; o.Look += ((o.Does == Does.Stands || o.Does == Does.Peeps ? .85 * Math.Sin(t * 1.1 + o.Ph) : .25 * Math.Sin(t * .5 + o.Ph)) - o.Look) * Math.Min(1, dt * 6);
            double hip = p[4] + .0015 * Math.Sin(t * 6 + o.Ph); M4.Yxz(x, ground + (lift + under + hip * (e > 0 ? Math.Max(Soft(1.05, .75, e), SEAT / Math.Max(SEAT, hip)) : 1)) * size, z, p[3], o.A + spin, 0, size, body); Array.Copy(body, Bodies.Next(), 16);
            Heads.Put(body, M4.T(0, .0190, .0420), M4.RY(o.Look), M4.RX(-p[3] * .92 + .05 + nib));
            foreach (int s in new[] { -1, 1 })
            {
                // (the angles are the ground's: the body's lean is taken off)
                double a = p[0] + p[3], b = p[1] + p[3], c = p[2] + p[3], y1 = -HAUNCH * Math.Cos(a), z1 = HAUNCH * Math.Sin(a), y2 = y1 - SHIN * Math.Cos(b), z2 = z1 + SHIN * Math.Sin(b); Haunches.Put(body, M4.T(.0185 * s, 0, 0), M4.RX(-a)); Shins.Put(body, M4.T(.0200 * s, y1, z1), M4.RX(-b)); Feet.Put(body, M4.T(.0200 * s, y2, z2), M4.RX(-c));
            }
            Tail(o, e, t, ground + under * size);
        }
        // the tail: a prop on the sand while it sits, up as it leaps and down as it lands
        void Tail(One o, double e, double t, double ground)
        {
            bool leaps = o.Does == Does.Leaps; double x = body[8] * -.030 + body[4] * .004 + body[12], y = body[9] * -.030 + body[5] * .004 + body[13], z = body[10] * -.030 + body[6] * .004 + body[14], sn = Math.Sin(o.A), cs = Math.Cos(o.A), size = SIZE * Fade, way = .30 * Math.Sin(t * 1.3 + o.Ph), first = leaps ? .75 * Math.Cos(Math.PI * e) : -.55, bend = leaps ? -.16 * Math.Cos(Math.PI * Math.Min(1, e * 1.3)) : .20;
            for (int k = 0; k <= LINKS; k++)
            {
                double up = first + bend * k, turn = o.A + Math.PI + (leaps ? .08 * Math.Sin(t * 20 + k) : way * k / LINKS), l = (k == LINKS ? .040 : LINK) * size, dx = Math.Sin(turn) * Math.Cos(up) * l, dz = Math.Cos(turn) * Math.Cos(up) * l, y1 = Math.Max(ground + .005 * size, y + Math.Sin(up) * l);
                M4.Stick(x, y, z, x + dx, y1, z + dz, k == 0 ? 0 : .002 * size, link); M4.Scaled(link, size, 1, size, (k == LINKS ? Brushes : Tails).Next()); x += dx; y = y1; z += dz;
            }
        }
    }

    public static partial class Herds
    {
        static readonly double[] JRBSAND = { .60, .365, .150 }, JRBDARK = { .36, .200, .080 }, JRBWHITE = { .92, .87, .78 }, JRBPINK = { .82, .46, .36 };
        static double[] JerboaCoat(double w) => Mix(JRBWHITE, JRBSAND, Ease(-.42, -.05, Math.Sin(w)));
        // the body from the tail to the neck, its hips at the origin; the small fore paws are held before the breast
        static void JerboaBody(Sculpt m)
        {
            var h = new Hide(new[,] { { -.0330, .0040, .0060, .0060, .0060 }, { -.0240, .0050, .0190, .0180, .0170 }, { -.0060, .0080, .0275, .0260, .0245 }, { .0140, .0110, .0265, .0240, .0240 }, { .0310, .0150, .0200, .0180, .0190 }, { .0440, .0180, .0120, .0110, .0120 } }); h.Draw(m, 14, 3, (u, w) => JerboaCoat(w));
            Fur(m, h, .2, 4.6, .15, Math.PI - .15, 150, .0140, .0030, (u, w) => Mix(JRBSAND, JRBDARK, .55 * Ease(.75, 1, Math.Sin(w))), 2601); Fur(m, h, .4, 4.6, Math.PI + .3, 2 * Math.PI - .3, 60, .0110, .0030, (u, w) => JRBWHITE, 2603);
            foreach (int s in new[] { -1, 1 }) { m.Stick(new[] { C(.0120 * s, .0040, .0330), C(.0130 * s, -.0060, .0410), C(.0070 * s, -.0050, .0510) }, new[] { .0056, .0040, .0028 }, JRBSAND, t => 1, 7); Ball(m, .0055 * s, -.0040, .0535, .0034, .0030, .0040, JRBPINK); }
            Ball(m, 0, -.0020, .0560, .0046, .0036, .0050, C(.42, .27, .06));      // a seed
        }
        // a round head with large eyes far to the sides, a short nose, very long ears
        static void JerboaHead(Sculpt m)
        {
            var h = new Hide(new[,] { { -.0170, .0050, .0090, .0085, .0090 }, { -.0080, .0070, .0195, .0185, .0180 }, { .0060, .0070, .0225, .0205, .0195 }, { .0200, .0030, .0165, .0150, .0145 }, { .0300, -.0010, .0095, .0085, .0085 }, { .0360, -.0025, .0045, .0042, .0045 } }); h.Draw(m, 15, 3, (u, w) => Mix(JerboaCoat(w), JRBWHITE, .7 * Ease(2.6, 3.3, u) * Ease(.35, 0, Math.Sin(w))));
            Fur(m, h, .3, 3.2, .2, Math.PI - .2, 60, .0085, .0024, (u, w) => Mix(JRBSAND, JRBDARK, .4 * Ease(.8, 1, Math.Sin(w))), 2605); Gem(m, .0178, .0105, .0140, .0062, C(.88, .74, .52)); Ball(m, 0, -.0005, .0385, .0034, .0028, .0024, JRBPINK);
            Ears(m, C(.0110, .0220, -.0040), C(.30, 1, -.22), C(.45, 0, 1), .0600, .0110, JRBSAND, JRBPINK);
            foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 4; k++) m.Stick(new[] { C(.0060 * s, -.0010, .0320), C((.0200 + .003 * k) * s, .0030 - .0042 * k, .0300), C((.0330 + .003 * k) * s, .0010 - .0075 * k, .0240) }, new[] { .00055, .00045, .00015 }, C(.16, .12, .09), t => 1, 3);
        }
        static void JerboaHaunch(Sculpt m) { double l = Jerboas.HAUNCH; m.Stick(new[] { C(0, .0080, 0), C(0, 0, 0), C(0, -l * .5, .0010), C(0, -l, 0), C(0, -l - .0045, 0) }, new[] { .0095, .0150, .0135, .0078, .0030 }, JRBSAND, t => 1.02 - .1 * t, 10); }
        static void JerboaShin(Sculpt m) { double l = Jerboas.SHIN; m.Stick(new[] { C(0, .0040, 0), C(0, -.0060, 0), C(0, -l * .55, 0), C(0, -l, 0), C(0, -l - .0025, 0) }, new[] { .0068, .0072, .0042, .0036, .0020 }, Mix(JRBSAND, JRBWHITE, .35), t => 1, 8); }
        // the long narrow foot, from the heel to three toes with stiff hair under them
        static void JerboaFoot(Sculpt m) { double l = Jerboas.FOOT; m.Stick(new[] { C(0, .0035, 0), C(0, -.0040, 0), C(0, -l * .6, 0), C(0, -l * .74, 0) }, new[] { .0034, .0040, .0036, .0044 }, JRBWHITE, t => 1, 7); foreach (int s in new[] { -1, 0, 1 }) m.Stick(new[] { C(.0020 * s, -l * .70, 0), C(.0044 * s, -l * .88, .0008), C(.0056 * s, -l - .0020, 0) }, new[] { .0030, .0026, .0012 }, JRBWHITE, t => .96, 5); for (int k = 0; k < 9; k++) Lock(m, C((k - 4) * .0011, -l * (.74 + .04 * (k % 3)), -.0010), Sculpt.Unit(C((k - 4) * .12, -1, -.45)), C(0, 0, -1), .0100, .0014, Mix(JRBWHITE, JRBSAND, .5), 1, .1, true); }
        // a link of the tail and the brush at its end, one long along y
        static void JerboaTail(Sculpt m) => m.Stick(new[] { C(0, 0, 0), C(0, .5, 0), C(0, 1, 0) }, Even(3, .0030), Mix(JRBSAND, JRBDARK, .25), t => 1, 7);
        static void JerboaBrush(Sculpt m) { m.Stick(new[] { C(0, 0, 0), C(0, .18, 0), C(0, .40, 0), C(0, .52, 0) }, new[] { .0032, .0066, .0086, .0088 }, C(.035, .028, .026), t => 1, 9); m.Stick(new[] { C(0, .50, 0), C(0, .62, 0), C(0, .84, 0), C(0, 1, 0) }, new[] { .0089, .0088, .0060, .0008 }, C(.95, .93, .88), t => 1.02, 9); }
        // the hole: a ring of sand thrown out of it, more on one side, and the dark inside
        static void JerboaHole(Sculpt m)
        {
            double[] sand = C(.80, .545, .270), wet = C(.52, .325, .145); Turn(m, new[,] { { .2050, -.0100 }, { .1720, .0060 }, { .1300, .0230 }, { .0960, .0290 }, { .0740, .0230 }, { .0610, .0070 }, { .0520, .0035 }, { 0, .0025 } }, 30, (k, w) => k >= 5 ? C(.050, .030, .016) : Lit(Mix(sand, wet, k == 4 ? .8 : k == 3 ? .35 : 0), .92 + .14 * Sculpt.Dice(Math.Round(w * 4), k + 2611)), (k, w) => 1 + (k < 4 ? .13 * Math.Cos(w) + .05 * Math.Sin(w * 5 + k) : 0));
            for (int k = 0; k < 16; k++) { double a = k * 2.39996, r = .100 + .085 * Sculpt.Dice(k, 2613); Orb(m, C(r * Math.Cos(a), .026 - .16 * (r - .100), r * Math.Sin(a)), .0055 + .0050 * Sculpt.Dice(k, 2615), .0048, .0060, y => Lit(Mix(sand, wet, Sculpt.Dice(k, 2617)), 1), 6, 4); }
        }
    }
}
