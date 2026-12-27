// Step U951: the morpho butterflies of the jungle, the page's updateMorpho (v66) that never came to this game (Core/Dweller). There six blue butterflies of flat boxes drift about the view. Here seven of them live
// where a ripe papaya has fallen among the trees: they fly slowly, a few strokes and a glide, and the wings flash blue and go out again; one after another comes down to the fruit and folds its wings, and then it is
// a brown leaf with eyes on it; now and then it opens them. When somebody walks by they all go up together. They sleep in the evening and in the rain. The models are this game's own.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Morphos : Dweller
    {
        public static readonly string[] MADE = { "own_mph_body", "own_mph_right", "own_mph_left", "own_mph_fruit" };
        public const int N = 7, SEATS = 7, MOST = 5; public const double ROUND = 2.6, PACE = .62, SCARED = .95, SHUT = 1.42, WIDE = .105; const double KNEE = .013;      // so many sit at once at most; how far they fly from the fruit; the angle of folded wings; the length of a wing
        // the places at the fruit: to the right of its middle, over the ground, before it; which way one looks there
        public static readonly double[][] SEAT = { new[] { .035, .050, .010, 2.2 }, new[] { -.075, .066, -.035, .6 }, new[] { .215, 0, .040, -1.5 }, new[] { .080, 0, .215, 3.3 }, new[] { -.165, 0, .155, 2.3 }, new[] { -.235, 0, -.090, 1.1 }, new[] { .110, 0, -.200, -.4 } };
        public enum Does { Flies, Comes, Sits }
        public sealed class One { public int K, Seat = -1; public Does Does; public double X, Y, Z, A, Turn, Tx, Ty, Tz, T, Ph, Beat, Glide, Wing, Open, Pitch, Bank, Size, Bob; }
        public readonly List<One> All = new List<One>(); public int Landings, Frights, Opens; double calm, look; int asks;
        public readonly Part Bodies, Rights, Lefts, Fruit; readonly double[] body = new double[16], glow = new double[3]; double ground;

        public Morphos(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 951) : base(land, lands, sites, folk, seed, JUNGLE, 9, 10)
        {
            Bodies = NewPart(MADE[0], N, true); Rights = NewTinted(MADE[1], N, true); Lefts = NewTinted(MADE[2], N, true); Fruit = NewPart(MADE[3], 1, true);
        }
        protected override void Gone() { All.Clear(); calm = 0; }

        // a clearing up in the green, not on the beach: open and level where the fruit lies, trees behind it and to its sides, and no crown or bank before it (+z) that would hide it from the player
        protected override bool Mine(int c) => land.Heights[c] >= 3 && base.Mine(c);
        protected override List<(double good, int cell)> Found()
        {
            var all = new List<(double good, int cell)>(); for (int c = 0; c < land.N; c++)
            {
                if (!Life(c)) continue; int i = c % land.W, j = c / land.W, free = 0, trees = 0, uneven = 0, stones = 0; bool level = true;
                for (int y = j - 3; y <= j + 3; y++) for (int x = i - 3; x <= i + 3; x++) { if (!land.Inb(x, y)) continue; int o = land.Idx(x, y); bool near = Math.Abs(x - i) <= 1 && Math.Abs(y - j) <= 1; bool tree = land.Obj[o] == Flora.T_TREE; if (tree && land.Climate[o] == JUNGLE) trees++; if (y > j && y <= j + 2 && Math.Abs(x - i) <= 1) { if (tree || land.Bld[o] != 0 || land.Heights[o] > land.Heights[c]) level = false; else if (land.Rock[o] != 0 || land.Obj[o] == Flora.T_BOULDER) stones++; } if (!near) continue; if (Life(o)) free++; if (land.Heights[o] != land.Heights[c]) uneven++; }
                if (free >= 5 && level && uneven <= 2 && trees >= 2) all.Add((free - 1.5 * uneven - 4 * stones + 1.6 * Math.Min(6, trees) + 5 * Sculpt.Dice(c, 951), c));
            }
            return all;
        }

        double Floor(double x, double z) => Math.Max(LandShape.WATER, land.StandY(x, z));
        bool Barred(double x, double z) { int i = (int)Math.Floor(x), j = (int)Math.Floor(z); if (!land.Inb(i, j)) return true; int c = land.Idx(i, j); return land.Obj[c] == Flora.T_TREE || land.Bld[c] != 0; }
        bool Somebody(double x, double z, double r) { foreach (var f in folk.People) if (Math.Abs(f.X - x) < r && Math.Abs(f.Z - z) < r && Hyp(f.X - x, f.Z - z) < r) return true; return KidsNear != null && KidsNear(x, z, r) > 0; }
        void Way(One o)      // where it drifts next: not through a tree
        {
            for (int n = 0; n < 14; n++)
            {
                double a = Rand() * 2 * Math.PI, r = ROUND * Math.Sqrt(Rand()), x = Hx + Math.Sin(a) * r, z = Hz + Math.Cos(a) * r; bool open = Hyp(x - o.X, z - o.Z) > .7; for (int q = 1; q <= 6 && open; q++) open = !Barred(o.X + (x - o.X) * q / 6, o.Z + (z - o.Z) * q / 6);
                if (!open && n < 13) continue; if (!open) { x = Hx; z = Hz; } o.Tx = x; o.Tz = z; o.Ty = Floor(x, z) + .34 + .62 * Rand(); return;
            }
        }

        public override void Update(double dt, double t)
        {
            Hide(); bool on = Here(dt, 18, 38, .55); Fade += ((on ? 1 : 0) - Fade) * Math.Min(1, dt * .8); if (Fade < .02) { if (!on && All.Count > 0) Gone(); return; }
            ground = land.StandY(Hx, Hz);
            if (All.Count == 0) { if (!on) return; for (int k = 0; k < N; k++) { var o = new One { K = k, X = Hx + (Rand() - .5) * 2, Z = Hz + (Rand() - .5) * 2, A = Rand() * 2 * Math.PI, T = 3 + 3 * k + 4 * Rand(), Ph = Rand() * 6, Size = .88 + .24 * Rand(), Beat = 1 }; o.Y = Floor(o.X, o.Z) + .4 + .4 * Rand(); if (k < 3) { o.Does = Does.Sits; o.Seat = k * 2; o.Open = SHUT; Settle(o, 1); } else Way(o); All.Add(o); } }
            if ((look -= dt) <= 0) { look = .15; if (calm <= 0 && Somebody(Hx, Hz, SCARED)) { calm = 7; bool sat = false; foreach (var o in All) if (o.Does != Does.Flies) { sat = true; o.T = Math.Min(o.T, .25 * Rand()); if (o.Does == Does.Comes) Up(o); } if (sat) Frights++; } } calm = Math.Max(0, calm - dt);
            Fruit.Put(M4.T(Hx + TerraMath.Wdx(Hx, Hz), ground, Hz + TerraMath.Wdz(Hx, Hz)), M4.S(Fade, Fade, Fade));
            foreach (var o in All) { Go(o, dt, t); Draw(o, t); } if (Fade > .7) Tell("morpho1", "В джунглях порхают большие синие бабочки морфо");
        }

        void Up(One o) { o.Does = Does.Flies; o.Seat = -1; o.T = 6 + Rand() * 10; o.Beat = 1; o.Glide = 0; Way(o); o.Ty = Math.Max(o.Ty, ground + .55); }
        // on its place at the fruit: near is how much of the way to it is done in this frame
        void Settle(One o, double near, double most = 9)
        {
            var s = SEAT[o.Seat]; double x = Hx + s[0], z = Hz + s[2], y = (s[1] > 0 ? ground : land.StandY(x, z)) + s[1] + KNEE, far = Math.Sqrt((x - o.X) * (x - o.X) + (y - o.Y) * (y - o.Y) + (z - o.Z) * (z - o.Z)); if (near < 1 && near * far > most) near = most / far; o.X += (x - o.X) * near; o.Y += (y - o.Y) * near; o.Z += (z - o.Z) * near; o.A += Swing(s[3] + .3 * Math.Sin(o.K * 5) - o.A) * near; o.Pitch *= 1 - near; o.Bank *= 1 - near;
        }

        void Go(One o, double dt, double t)
        {
            if (o.Does == Does.Sits)
            {
                Settle(o, Math.Min(1, dt * 6), .8 * dt); if ((o.T -= dt) <= 0) { Up(o); return; }
                // folded; now and then they open slowly and shut again, not into those of a neighbour
                if (o.Glide > 0) o.Glide -= dt; else if (o.Glide > -9 && (o.Glide -= dt) < -3 - 2 * Sculpt.Dice(o.K, Math.Floor(t / 5)) && o.T > 3.5 && All.TrueForAll(q => q == o || q.Does != Does.Sits || q.Glide <= 0 || Hyp(q.X - o.X, q.Z - o.Z) > .24)) { o.Glide = 2.6; Opens++; }
                double want = o.Glide > .9 ? .22 : SHUT; o.Open += (want - o.Open) * Math.Min(1, dt * (o.Glide > 0 ? 2.6 : 4)); o.Wing += (o.Open - o.Wing) * Math.Min(1, dt * 9); return;
            }
            double dx = o.Tx - o.X, dz = o.Tz - o.Z, d = Hyp(dx, dz); bool comes = o.Does == Does.Comes;
            if (!comes)
            {
                o.T -= dt; if (d < .22) Way(o);
                if (o.T <= 0 && calm <= 0) { int sit = 0; foreach (var q in All) if (q.Does != Does.Flies) sit++; int seat = (int)(Rand() * SEATS); if (sit < MOST && All.TrueForAll(q => q.Seat != seat)) { o.Does = Does.Comes; o.Seat = seat; o.Tx = Hx + SEAT[seat][0]; o.Tz = Hz + SEAT[seat][2]; comes = true; } else o.T = 1; }
            }
            // the strokes: a few, then a glide with the wings a little up
            double hurry = Reduced ? .35 : 1; if (o.Glide > 0) o.Glide -= dt; else if ((o.Beat -= dt) <= 0 && !comes) { o.Glide = .35 + .5 * Rand(); o.Beat = .7 + 1.1 * Rand(); } bool glides = o.Glide > 0 && !comes; if (!glides) o.Ph += dt * 2 * Math.PI * 3.1 * hurry; double wing = glides ? .30 : .28 + .98 * Math.Sin(o.Ph); o.Wing += (wing - o.Wing) * Math.Min(1, dt * (glides ? 7 : 26));
            double near = comes ? Math.Min(1, .22 + d / .7) : 1, a = Math.Atan2(dx, dz) + (comes ? .5 * Math.Min(1, d / .6) : .85) * Math.Sin(t * 1.9 + o.K * 2.1) * hurry, turn = Swing(a - o.A), step = turn * Math.Min(1, dt * (comes ? 5 : 2.4)); o.A += step; o.Turn += ((dt > 0 ? step / dt : 0) - o.Turn) * Math.Min(1, dt * 5);
            double pace = PACE * near * (glides ? 1.12 : 1) * (Reduced ? .6 : 1) * Math.Max(.25, 1 - .45 * Math.Abs(turn)); if (!comes && o.Y < Floor(o.X + Math.Sin(o.A) * .22, o.Z + Math.Cos(o.A) * .22) + .06) pace *= .25; double go = pace * dt; o.X += Math.Sin(o.A) * go; o.Z += Math.Cos(o.A) * go;
            double low = Floor(o.X, o.Z), next = low; for (int q = 1; q < 4 && !comes; q++) next = Math.Max(next, Floor(o.X + Math.Sin(o.A) * .25 * q, o.Z + Math.Cos(o.A) * .25 * q)); double want2 = comes ? (SEAT[o.Seat][1] > 0 ? ground : low) + SEAT[o.Seat][1] + KNEE + Math.Min(.45, .8 * Math.Max(0, d - .03)) : Math.Max(o.Ty, next + .26), was = o.Y; o.Y += Math.Max(-1.1 * dt, Math.Min(1.1 * dt, (want2 - o.Y) * Math.Min(1, dt * (comes ? 3.2 : o.Y < next + .16 ? 4 : 1.1)))) - (glides ? .05 * dt : 0); o.Y = Math.Max(o.Y, low + KNEE);
            double bob = glides ? 0 : .030 * Math.Cos(o.Ph) * near; o.Bob += (bob - o.Bob) * Math.Min(1, dt * 16); double rise = dt > 0 ? (o.Y - was) / dt : 0; o.Pitch += (Math.Max(-.5, Math.Min(.35, -.16 - rise * .7)) - o.Pitch) * Math.Min(1, dt * 5); o.Bank += (Math.Max(-.5, Math.Min(.5, -.22 * o.Turn)) - o.Bank) * Math.Min(1, dt * 5);
            if (comes && d < .055) { o.Does = Does.Sits; o.T = 7 + Rand() * 11; o.Open = SHUT; o.Glide = 0; o.Bob = 0; Landings++; }
        }

        void Draw(One o, double t)
        {
            double s = o.Size * Fade; M4.Yxz(o.X + TerraMath.Wdx(o.X, o.Z), o.Y + o.Bob, o.Z + TerraMath.Wdz(o.X, o.Z), o.Pitch, o.A, o.Bank, s, body); Array.Copy(body, Bodies.Next(), 16);
            // the blue is no paint but light on tiny scales: it flashes when the wings lie flat under the sky and goes out when they stand
            for (int side = -1; side < 2; side += 2) { double flat = Math.Max(0, Math.Cos(o.Wing + side * o.Bank)), k = .62 + .75 * flat * flat; glow[0] = .80 + .25 * flat; glow[1] = k; glow[2] = .75 + .50 * flat; (side > 0 ? Rights : Lefts).In(glow).Put(body, M4.T(.0030 * side, .0045, .002), M4.RZ(side * o.Wing)); }
        }
    }

    public static partial class Herds
    {
        static readonly double[] MPHDARK = C(.030, .020, .016), MPHDEEP = C(.004, .060, .420), MPHBLUE = C(.012, .235, .880), MPHPALE = C(.080, .480, .960), MPHBLACK = C(.010, .010, .016), MPHWHITE = C(.86, .90, .95), MPHBROWN = C(.150, .080, .036), MPHTAN = C(.330, .215, .115), MPHRUST = C(.560, .330, .075);
        // the outline of the right wings from the front of the root round to its back, the hindwing from the tenth corner on
        static readonly double[][] MPHRIM = { new[] { .03, .17 }, new[] { .30, .41 }, new[] { .60, .60 }, new[] { .86, .69 }, new[] { 1.0, .63 }, new[] { .985, .48 }, new[] { .915, .30 }, new[] { .87, .13 }, new[] { .83, -.02 }, new[] { .80, -.17 }, new[] { .80, -.33 }, new[] { .72, -.52 }, new[] { .58, -.67 }, new[] { .42, -.73 }, new[] { .28, -.67 }, new[] { .16, -.50 }, new[] { .05, -.30 } };
        static double MorphoArch(double x, double z) { double r = Math.Min(1, Math.Sqrt(x * x + z * z)); return .16 * r * (1 - .8 * r); }
        static void MorphoWing(Sculpt m, int s)
        {
            const int FINE = 4; var rim = new List<double[]>(); int n = MPHRIM.Length; double P(int k, int i) => MPHRIM[Math.Max(0, Math.Min(n - 1, k))][i];
            for (int k = 0; k + 1 < n; k++) for (int q = 0; q < FINE || k + 2 == n && q == FINE; q++) { double t = q / (double)FINE; var p = new double[2]; for (int i = 0; i < 2; i++) p[i] = .5 * (2 * P(k, i) + (P(k + 1, i) - P(k - 1, i)) * t + (2 * P(k - 1, i) - 5 * P(k, i) + 4 * P(k + 1, i) - P(k + 2, i)) * t * t + (3 * P(k, i) - P(k - 1, i) - 3 * P(k + 1, i) + P(k + 2, i)) * t * t * t); rim.Add(p); }
            int rays = rim.Count; for (int k = 0; k < rays; k++) { double wave = k > 5 * FINE ? 1 - .022 * Math.Abs(Math.Sin(Math.PI * k / FINE)) : 1; rim[k][0] *= wave; rim[k][1] *= wave; }
            double[] At(double x, double z, double up) => C(s * x * Morphos.WIDE, (MorphoArch(x, z) + up) * Morphos.WIDE, z * Morphos.WIDE);
            foreach (int side in new[] { 1, -1 })
            {
                int from = m.Count, rings = 0; for (int k = 0; k < rays; k++)
                {
                    double at = k / (double)(rays - 1), tip = Ease(.36, .10, Math.Abs(at - .27)), edge = .83 - .15 * tip; bool vein = k % FINE == 0 && k > 0 && k < rays - 1; double[] u = side > 0 ? new[] { .03, .15, .30, .56, edge, edge + .012, 1.0 } : new[] { .03, .28, .30, .55, .57, .90, .94, 1.0 }; rings = u.Length;
                    for (int q = 0; q < rings; q++)
                    {
                        double[] c; if (side > 0) { c = q == 0 ? MPHDARK : q == 1 ? Mix(MPHDARK, MPHDEEP, .55) : q == 2 ? MPHDEEP : q == 3 ? MPHBLUE : q == 4 ? Mix(MPHBLUE, MPHPALE, .55) : MPHBLACK; if (vein && q > 1 && q < 5) c = Mix(c, MPHBLACK, .42); }
                        else { c = q == 1 || q == 4 ? Mix(MPHBROWN, MPHTAN, .10) : q == 2 || q == 3 ? Mix(MPHBROWN, MPHTAN, .55) : q == 5 ? MPHBROWN : q == 6 ? MPHTAN : Mix(MPHBROWN, MPHBLACK, .5); if (vein && q < 7) c = Mix(c, MPHBLACK, .30); }
                        m.Corner(At(rim[k][0] * u[q], rim[k][1] * u[q], .004 * side), C(0, side, 0), c);
                    }
                }
                for (int k = 0; k + 1 < rays; k++) for (int q = 0; q + 1 < rings; q++) { int a = from + k * rings + q, b = a + rings; m.Face(a, a + 1, b); m.Face(a + 1, b + 1, b); }
                void Disc(double x, double z, double r, double up, double[] c, int round) { int o = m.Corner(At(x, z, up * side), C(0, side, 0), c); for (int q = 0; q < round; q++) { double w = 2 * Math.PI * q / round; m.Corner(At(x + r * Math.Cos(w), z + r * Math.Sin(w), up * side), C(0, side, 0), c); } for (int q = 0; q < round; q++) m.Face(o, o + 1 + q, o + 1 + (q + 1) % round); }
                if (side > 0) { for (int k = 2; k < rays - 5; k += FINE) { double[] p = rim[k]; double f = k < 5 * FINE ? .88 : .925; Disc(p[0] * f, p[1] * f, k < 5 * FINE ? .020 : .015, .012, MPHWHITE, 6); } Disc(.80, .53, .026, .012, MPHWHITE, 7); }
                else foreach (var e in new[] { new[] { .70, .37, .062 }, new[] { .70, .16, .048 }, new[] { .60, -.15, .050 }, new[] { .58, -.35, .074 }, new[] { .40, -.51, .058 } }) { Disc(e[0], e[1], e[2] * 1.18, .010, MPHTAN, 12); Disc(e[0], e[1], e[2], .014, MPHRUST, 12); Disc(e[0], e[1], e[2] * .74, .018, MPHBLACK, 12); Disc(e[0] + e[2] * .1, e[1], e[2] * .24, .022, MPHWHITE, 6); }
            }
        }
        static void MorphoRight(Sculpt m) => MorphoWing(m, 1);
        static void MorphoLeft(Sculpt m) => MorphoWing(m, -1);
        static void MorphoBody(Sculpt m)
        {
            Ball(m, 0, .0005, .0020, .0066, .0068, .0125, MPHDARK); Ball(m, 0, .0010, .0165, .0044, .0042, .0044, Lit(MPHDARK, 1.4)); foreach (int s in new[] { -1, 1 }) Ball(m, .0031 * s, .0022, .0180, .0020, .0023, .0021, C(.110, .050, .024));
            m.Stick(new[] { C(0, 0, -.0060), C(0, -.0004, -.0180), C(0, -.0022, -.0310), C(0, -.0042, -.0400) }, new[] { .0050, .0050, .0040, .0016 }, Lit(MPHDARK, 1.25), t => 1 + .25 * Math.Sin(t * 26), 8);
            foreach (int s in new[] { -1, 1 })
            {
                m.Stick(new[] { C(.0014 * s, .0040, .0195), C(.0100 * s, .0135, .0350), C(.0200 * s, .0180, .0490) }, new[] { .00060, .00050, .00055 }, MPHBLACK, t => 1, 4); Ball(m, .0206 * s, .0182, .0500, .0011, .0011, .0022, C(.20, .09, .03));
                for (int k = 0; k < 2; k++) m.Stick(new[] { C(.0032 * s, -.0040, .0060 - .008 * k), C(.0105 * s, -.0030, .0090 - .016 * k), C(.0130 * s, -.0128, .0100 - .019 * k) }, new[] { .00075, .00065, .00045 }, MPHBLACK, t => 1, 4);
            }
            m.Stick(new[] { C(0, -.0020, .0195), C(0, -.0050, .0225), C(0, -.0080, .0215), C(0, -.0080, .0190) }, new[] { .0005, .0005, .0005, .0004 }, MPHBLACK, t => 1, 4);      // the tongue, rolled up
        }
        // a ripe papaya burst in two on the ground: one half with its seeds up, the other one on its cut side, a piece, some seeds beside them
        static readonly double[] PAPFLESH = C(.900, .230, .030), PAPSKIN = C(.780, .400, .040), PAPGREEN = C(.270, .330, .050), PAPSEED = C(.016, .016, .018);
        static void PapayaHalf(Sculpt m, double x, double y, double z, double turn, double tilt, bool open, double size)
        {
            const int A = 20, U = 6; double sn = Math.Sin(turn), cs = Math.Cos(turn), st = Math.Sin(tilt), ct = Math.Cos(tilt); double[] Set(double px, double py, double pz, bool way = false) { double qy = py * ct - px * st, qx = px * ct + py * st; double wx = qx * cs + pz * sn, wz = pz * cs - qx * sn; return way ? C(wx, qy, wz) : C(x + wx * size, y + qy * size, z + wz * size); }
            // pear-shaped: narrower at the stalk; w round the rim, half its width there
            double Long(double w) => .066 * Math.Cos(w); double Broad(double w) => .038 * Math.Sin(w) * (1 - .24 * Math.Cos(w)); double down = open ? -1 : 1;
            int from = m.Count, first = m.Tri.Count; for (int u = 0; u <= U; u++) for (int k = 0; k < A; k++) { double w = 2 * Math.PI * k / A, v = .5 * Math.PI * u / U, r = Math.Cos(v); var c = Mix(PAPSKIN, PAPGREEN, .75 * Ease(.25, .95, Math.Cos(w) * r) + .22 * Sculpt.Dice(k, u)); m.Corner(Set(Broad(w) * r, down * .036 * Math.Sin(v), Long(w) * r), Set(Broad(w) * r / .0015, down * Math.Sin(v) / .036, Long(w) * r / .0044, true), c); }
            for (int u = 0; u < U; u++) for (int k = 0; k < A; k++) { int a = from + u * A + k, b = from + u * A + (k + 1) % A; m.Face(a, b, a + A); m.Face(b, b + A, a + A); } if (!open) return;
            // the cut: a rim of skin, the flesh, the hollow with its seeds
            double[] R = { 1, .93, .60, .48, .22, .02 }, H = { 0, .0012, .0008, -.0060, -.0125, -.0135 }; from = m.Count; for (int u = 0; u < R.Length; u++) for (int k = 0; k < A; k++) { double w = 2 * Math.PI * k / A; var c = u == 0 ? PAPSKIN : u < 3 ? Mix(PAPFLESH, C(1, .42, .09), u == 1 ? .5 : 0) : Lit(PAPFLESH, u == 3 ? .72 : .5); m.Corner(Set(Broad(w) * R[u], H[u], Long(w) * R[u]), Set(u == 3 || u == 4 ? -Math.Sin(w) * .8 : 0, 1, u == 3 || u == 4 ? -Math.Cos(w) * .8 : 0, true), c); }
            for (int u = 0; u + 1 < R.Length; u++) for (int k = 0; k < A; k++) { int a = from + u * A + k, b = from + u * A + (k + 1) % A; m.Face(a, b, a + A); m.Face(b, b + A, a + A); }
            for (int k = 0; k < 26; k++) { double w = k * 2.39996, r = .47 * Math.Sqrt((k + .5) / 26); var p = Set(Broad(w) * r, -.0125 + .014 * r * r + .0028, Long(w) * r); double q = (.0030 + .0009 * Sculpt.Dice(k, 951)) * size; Ball(m, p[0], p[1], p[2], q, q, q * 1.15, Lit(PAPSEED, .8 + 1.6 * Sculpt.Dice(k, 952))); }
        }
        static void MorphoFruit(Sculpt m)
        {
            PapayaHalf(m, .035, .036, .012, .55, .10, true, 1.12); PapayaHalf(m, -.075, .002, -.035, -1.0, 0, false, 1.20);
            for (int k = 0; k < 9; k++) { double a = k * 2.4 + .3, r = .085 + .05 * Sculpt.Dice(k, 953); Ball(m, Math.Sin(a) * r, .0020, Math.Cos(a) * r, .0030, .0026, .0034, PAPSEED); }
        }
    }
}
