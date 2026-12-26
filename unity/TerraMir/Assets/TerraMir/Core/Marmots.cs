// Step U948: the marmots of the rocks, the page's updateMarmots (v63) that never came to this game (Core/Dweller). Four grown ones and two young live round a few holes on a level place among the rocks, with a
// flat stone in the middle: they graze, sit up and look about, one keeps watch on the stone or lies there in the sun with its legs stretched out, the young ones wrestle standing up. When somebody comes near, or an
// eagle is seen far away, whoever stands up whistles and all make for the nearest hole; after a while one after another looks out and comes back. The models are this game's own.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Marmots : Dweller
    {
        public static readonly string[] MADE = { "own_mrm_body", "own_mrm_head", "own_mrm_arm", "own_mrm_leg", "own_mrm_tail", "own_mrm_hole", "own_mrm_stone" };
        public const int N = 6, YOUNG = 4, HOLES = 3; public const double SIZE = 1.12, SMALL = .66, HIP = .046, TOP = .090, ROUND = 2.5, SCARED = 1.4, BOULDER = .25, DEEP = .17; const double PACE = .26, RUN = .95;
        static readonly double[][] TINTS = { new[] { 1.0, 1, 1 }, new[] { .86, .84, .84 }, new[] { 1.08, 1.02, .94 }, new[] { .94, .96, 1.0 }, new[] { 1.12, 1.08, 1.0 }, new[] { 1.02, .98, .94 } };
        public enum Does { Hides, Peeps, Stands, Grazes, Goes, Hops, Basks, Whistles, Wrestles, Dives }
        public sealed class One
        {
            public int K, Hole; public Does Does, Then; public double X, Z, A, T, Tx, Tz, E, X0, Z0, Ph, Run, Go, Up, S; public bool Home, Fast, High, Set;      // High: it is on the stone
            public double Lean, Seat = HIP, Nod, Look, Arm, Leg, Y = -9;
        }
        public readonly List<One> All = new List<One>(); public readonly List<(double x, double z)> Holes = new List<(double, double)>(); public bool Boulder; public double Bx, Bz;
        public int Whistles, Bouts, Basks, Dived; double calm, look, alarm, bout; int asks; Berths room;
        public readonly Part Bodies, Heads, Arms, Legs, Tails, Mouths, Stone; readonly double[] body = new double[16];

        public Marmots(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 949) : base(land, lands, sites, folk, seed, ROCK, 6, 9, 6)
        {
            Bodies = NewTinted(MADE[0], N, true); Heads = NewTinted(MADE[1], N, true); Arms = NewTinted(MADE[2], 2 * N, true); Legs = NewTinted(MADE[3], 2 * N, true); Tails = NewTinted(MADE[4], N, true); Mouths = NewPart(MADE[5], HOLES, true); Stone = NewPart(MADE[6], 1, true);
        }
        protected override bool Mine(int c) => land.Heights[c] >= 3 && base.Mine(c);                         // up among the rocks, not on the beach under them
        // room enough on one level round the middle
        protected override bool Fits(int c) { int i = c % land.W, j = c / land.W, n = 0; for (int y = j - 2; y <= j + 2; y++) for (int x = i - 2; x <= i + 2; x++) if (land.Inb(x, y) && Life(land.Idx(x, y)) && land.Heights[land.Idx(x, y)] == land.Heights[c]) n++; return n >= 6; }
        protected override void Gone() { All.Clear(); Holes.Clear(); Boulder = false; calm = 0; alarm = 26 + Rand() * 16; bout = 9; }

        bool Same(double x, double z) { int i = (int)Math.Floor(x), j = (int)Math.Floor(z); if (!land.Inb(i, j)) return false; int c = land.Idx(i, j); return Life(c) && land.Heights[c] == land.Heights[Home] && Math.Abs(land.StandY(x, z) - land.StandY(Hx, Hz)) < .11; }      // on the level, not on the wall over it
        bool Level(double x, double z, double r, double most = .05) { double y = land.StandY(x, z); for (int k = 0; k < 8; k++) { double a = k * Math.PI / 4, px = x + r * Math.Sin(a), pz = z + r * Math.Cos(a); if (!Same(px, pz) || Math.Abs(land.StandY(px, pz) - y) > most) return false; } return true; }
        bool Clear(double x0, double z0, double x1, double z1) { for (int q = 0; q <= 8; q++) if (!Same(x0 + (x1 - x0) * q / 8, z0 + (z1 - z0) * q / 8)) return false; return Straight(x0, z0, x1, z1); }
        bool Somebody(double x, double z, double r) { foreach (var f in folk.People) if (Math.Abs(f.X - x) < r && Math.Abs(f.Z - z) < r && Hyp(f.X - x, f.Z - z) < r) return true; return KidsNear != null && KidsNear(x, z, r) > 0; }
        static bool Out(One o) => o.Does != Does.Hides && o.Does != Does.Peeps && o.Does != Does.Dives;
        double Large(One o) => o.K >= YOUNG ? SMALL : 1;

        // the holes and the stone: each on level ground, with a clear way from the middle, so far from one another
        void Dig()
        {
            // the first where it is most level near the middle
            double fx = Hx, fz = Hz; for (int n = 0; n < 40; n++) { double a = Rand() * 2 * Math.PI, r = n * .016, x = Hx + r * Math.Sin(a), z = Hz + r * Math.Cos(a); if (Level(x, z, .11, .012 + .0008 * n)) { fx = x; fz = z; break; } }
            Holes.Add((fx, fz)); for (int n = 0; n < 90 && Holes.Count < HOLES; n++) { double a = Rand() * 2 * Math.PI, r = .8 + Rand() * 1.1, x = Hx + r * Math.Sin(a), z = Hz + r * Math.Cos(a); if (Level(x, z, .11, .018) && Level(x, z, .20) && Clear(Hx, Hz, x, z) && Holes.TrueForAll(h => Hyp(h.x - x, h.z - z) > .8)) Holes.Add((x, z)); }
            for (int n = 0; n < 60 && !Boulder; n++) { double a = Rand() * 2 * Math.PI, r = .5 + Rand() * .9, x = Hx + r * Math.Sin(a), z = Hz + r * Math.Cos(a); if (Level(x, z, .24) && Clear(Hx, Hz, x, z) && Holes.TrueForAll(h => Hyp(h.x - x, h.z - z) > .48)) { Boulder = true; Bx = x; Bz = z; } }
        }

        public override void Update(double dt, double t)
        {
            Hide(); bool on = Here(dt, 18, 38, .8); Fade += ((on ? 1 : 0) - Fade) * Math.Min(1, dt * .8); if (Fade < .02) { if (!on && All.Count > 0) Gone(); return; }
            if (All.Count == 0) { if (!on) return; Dig(); for (int k = 0; k < N; k++) All.Add(new One { K = k, Hole = k % Holes.Count, T = .3 + k * .7 + Rand() * .5, Ph = Rand() * 2 * Math.PI }); }
            calm = Math.Max(0, calm - dt); if ((look -= dt) <= 0) { look = .15; var o = All[asks++ % N]; if (Out(o) && calm <= 0 && Somebody(o.X, o.Z, SCARED)) Alarm(); }
            if (dt > 0 && (alarm -= dt) <= 0) { alarm = 1; if (calm <= 0 && Alarm()) alarm = 34 + Rand() * 28; } if (dt > 0 && (bout -= dt) <= 0) bout = Bout() ? 22 + Rand() * 16 : 1.5;
            foreach (var h in Holes) Mouths.Put(M4.T(h.x + TerraMath.Wdx(h.x, h.z), land.StandY(h.x, h.z), h.z + TerraMath.Wdz(h.x, h.z)), M4.RY(h.x * 7), M4.S(SIZE * Fade, SIZE * Fade, SIZE * Fade)); if (Boulder) Stone.Put(M4.T(Bx + TerraMath.Wdx(Bx, Bz), land.StandY(Bx, Bz), Bz + TerraMath.Wdz(Bx, Bz)), M4.RY(Bx * 5), M4.S(Fade, Fade, Fade));
            room ??= new Berths(land, N, .24, .11); foreach (var o in All) { Go(o, dt); if (o.Does != Does.Hides) Draw(o, dt, t); } room.Part(dt);
            if (Fade > .7 && All.Exists(Out)) Tell("marmot0", "На скалистом краю из нор выглядывают сурки");
        }

        // whoever stands up and looks about whistles, the one on the stone before the others; all the others run
        bool Alarm()
        {
            One w = null; foreach (var o in All) if (Out(o) && o.Does == Does.Stands && (w == null || o.High)) w = o; if (w == null) foreach (var o in All) if (o.Does == Does.Grazes) { w = o; break; }
            if (w == null) return false; w.Does = Does.Whistles; w.T = 1.3; w.Home = false; Whistles++; calm = 10; Tell("marmot1", "На скалистом краю сурки свистом предупреждают друг друга");
            if (NearBy(w.X, w.Z, 14)) { Beep(2300, .12, .008, "sine", 2700); Beep(2250, .14, .007, "sine", 2650, .45); } foreach (var o in All) if (o != w && Out(o)) { o.Home = true; o.T = Math.Min(o.T, .12 + Rand() * .5); if (o.Does == Does.Goes && !o.High) Homeward(o); }
            return true;
        }
        void Homeward(One o) { int best = 0; double near = 1e9; for (int k = 0; k < Holes.Count; k++) { double d = Hyp(Holes[k].x - o.X, Holes[k].z - o.Z); if (d < near && Clear(o.X, o.Z, Holes[k].x, Holes[k].z)) { near = d; best = k; } } o.Hole = best; To(o, Holes[best].x, Holes[best].z, Does.Dives, true); }
        static void To(One o, double x, double z, Does then, bool fast = false) { o.Does = Does.Goes; o.Tx = x; o.Tz = z; o.Then = then; o.Fast = fast; }
        void Hop(One o, double x, double z, bool up) { o.Does = Does.Hops; o.E = 0; o.X0 = o.X; o.Z0 = o.Z; o.Tx = x; o.Tz = z; o.High = up; if (up) o.Then = Rand() < .5 ? Does.Basks : Does.Stands; else o.Then = Does.Stands; }

        // the two young ones meet, stand up and push each other
        bool Bout()
        {
            One a = All[YOUNG], b = All[YOUNG + 1]; bool Idle(One o) => !o.High && !o.Home && (o.Does == Does.Stands || o.Does == Does.Grazes || o.Does == Does.Goes && o.Then == Does.Grazes); if (calm > 0 || !Idle(a) || !Idle(b)) return false; double d = Hyp(a.X - b.X, a.Z - b.Z), near = .125 * SIZE * SMALL * 1.35; if (d > 1.8 || d < near || !Clear(a.X, a.Z, b.X, b.Z)) return false;
            a.Does = Does.Stands; a.T = d / RUN + 3; To(b, a.X + (b.X - a.X) / d * near, a.Z + (b.Z - a.Z) / d * near, Does.Wrestles, true); return true;
        }

        void Go(One o, double dt)
        {
            double on = 0; if (o.Does == Does.Goes)
            {
                double dx = o.Tx - o.X, dz = o.Tz - o.Z, d = Hyp(dx, dz), pace = (o.Fast ? RUN : PACE) * (o.K >= YOUNG ? .9 : 1);
                if (d < .02) Arrive(o);
                else
                {
                    double da = Swing(Math.Atan2(dx, dz) - o.A); o.A += da * Math.Min(1, dt * (o.Fast ? 11 : 6)); on = Math.Min(d, pace * dt * Math.Max(0, Math.Min(1, 1.4 - 1.1 * Math.Abs(da)))); o.X += dx / d * on; o.Z += dz / d * on;
                    // round the stone, not through it
                    if (Boulder && on > 0) { double bx = o.X - Bx, bz = o.Z - Bz, r = Hyp(bx, bz); if (r < BOULDER) { if (r < 1e-6) { bx = 1; r = 1; } double side = bx * dz - bz * dx >= 0 ? 1 : -1; o.X = Bx + bx / r * BOULDER + side * -bz / r * on * .7; o.Z = Bz + bz / r * BOULDER + side * bx / r * on * .7; } }
                }
            }
            else if (o.Does == Does.Hops) { o.E += dt / .42; double e = Math.Min(1, o.E); o.A += Swing(Math.Atan2(o.Tx - o.X0, o.Tz - o.Z0) - o.A) * Math.Min(1, dt * 12); o.X = o.X0 + (o.Tx - o.X0) * e; o.Z = o.Z0 + (o.Tz - o.Z0) * e; if (e >= 1) { o.Does = o.High && !o.Home ? o.Then : Does.Stands; o.T = o.Home ? .1 : o.Does == Does.Basks ? 9 + Rand() * 8 : o.High ? 6 + Rand() * 6 : 1 + Rand() * 2; if (o.Does == Does.Basks) { Basks++; o.A += Rand() * 2 - 1; } } }
            else if (o.Does == Does.Wrestles) { o.S += dt; var q = All[YOUNG + YOUNG + 1 - o.K]; if (q.Does != Does.Wrestles) { o.Does = Does.Stands; o.T = .5; } else { o.A += Swing(Math.Atan2(q.X - o.X, q.Z - o.Z) - o.A) * Math.Min(1, dt * 9); if ((o.T -= dt) <= 0 || o.Home || q.Home) Loose(o, q); } }
            else if ((o.T -= dt) <= 0) Next(o);
            o.Run += on; o.Go += ((on > 0 ? o.Fast ? 1.6 : 1 : 0) - o.Go) * Math.Min(1, dt * 8); o.Up += ((o.Does == Does.Peeps ? 1 : 0) - o.Up) * Math.Min(1, dt * 4);
        }
        void Arrive(One o)
        {
            if (o.Then == Does.Dives) { o.Does = Does.Dives; o.T = .32; o.Home = false; Dived++; return; }
            if (o.Then == Does.Wrestles) { var q = All[YOUNG + YOUNG + 1 - o.K]; if (q.Does == Does.Stands && !q.High && !q.Home && calm <= 0 && Hyp(q.X - o.X, q.Z - o.Z) < .2) { q.Does = o.Does = Does.Wrestles; q.T = o.T = 5 + Rand() * 3; q.S = o.S = 0; Bouts++; } else { o.Does = Does.Stands; o.T = 1; } return; }
            if (o.Then == Does.Hops) { if (Boulder && All.TrueForAll(q => q == o || !q.High)) Hop(o, Bx, Bz, true); else { o.Does = Does.Stands; o.T = 1.5; } return; } o.Does = o.Then; o.T = 3 + Rand() * 4;
        }
        // one runs away and the other after it
        void Loose(One a, One b)
        {
            a.T = b.T = .2; a.Does = b.Does = Does.Stands; if (a.Home || b.Home) return; if (!Place(a.X, a.Z, .5, 1.3, ROUND, (x, z) => Free(a, x, z) && Clear(a.X, a.Z, x, z), out double px, out double pz)) return; To(a, px, pz, Does.Grazes, true); double d = Hyp(px - b.X, pz - b.Z); if (d > .4) To(b, px + (b.X - px) / d * .24, pz + (b.Z - pz) / d * .24, Does.Stands, true);
        }
        bool Free(One me, double x, double z) => (!Boulder || Hyp(x - Bx, z - Bz) > BOULDER + .06) && Holes.TrueForAll(h => Hyp(h.x - x, h.z - z) > .24) && All.TrueForAll(o => o == me || o.Does == Does.Hides || Hyp(o.X - x, o.Z - z) > .26 && (o.Does != Does.Goes || Hyp(o.Tx - x, o.Tz - z) > .26));
        void Next(One o)
        {
            var h = Holes[o.Hole]; switch (o.Does)
            {
                case Does.Hides: if (calm > 0 || All.Exists(q => q.Does == Does.Peeps && q.Hole == o.Hole) || Somebody(h.x, h.z, SCARED + .5)) { o.T = .6 + Rand() * 1.2; return; } o.Does = Does.Peeps; o.T = 1.8 + Rand() * 2.4; o.X = h.x; o.Z = h.z; o.A = Rand() * 2 * Math.PI; o.Up = 0; o.Set = false; o.Y = -9; return;
                case Does.Dives: o.Does = Does.Hides; o.T = 2.5 + Rand() * 4; return;
                case Does.Whistles: o.Home = true; o.Does = Does.Stands; o.T = .1; return;
                case Does.Peeps: if (calm > 0) { o.Does = Does.Dives; o.T = .3; return; } if (Graze(o)) return; o.T = 1; return;
            }
            // down from the stone, on the side where it is free
            if (o.High) { for (int n = 0; n < 12; n++) { double a = Rand() * 2 * Math.PI, x = Bx + (BOULDER + .05) * Math.Sin(a), z = Bz + (BOULDER + .05) * Math.Cos(a); if (o.Home && n < 8 && Hyp(x - Holes[0].x, z - Holes[0].z) > Hyp(Bx - Holes[0].x, Bz - Holes[0].z) || !Same(x, z) || All.Exists(q => q != o && Out(q) && Hyp(q.X - x, q.Z - z) < .22)) continue; Hop(o, x, z, false); return; } o.T = .3; return; }
            if (o.Home) { Homeward(o); return; }
            double r = Rand(); if (r < .24 && Boulder && o.K < YOUNG && calm <= 0 && All.TrueForAll(q => !q.High && q.Then != Does.Hops) && Clear(o.X, o.Z, Bx, Bz)) { double d = Hyp(o.X - Bx, o.Z - Bz); if (d > .05) { To(o, Bx + (o.X - Bx) / d * (BOULDER + .02), Bz + (o.Z - Bz) / d * (BOULDER + .02), Does.Hops); return; } }
            if (r < .55 && o.Does != Does.Stands) { o.Does = Does.Stands; o.T = 2 + Rand() * 3; return; } if (r < .92 && Graze(o)) return; o.Does = Does.Grazes; o.T = 2 + Rand() * 3;
        }
        bool Graze(One o) { if (!Place(o.X, o.Z, .30, 1.1, ROUND, (x, z) => Free(o, x, z) && Clear(o.X, o.Z, x, z), out double px, out double pz)) return false; To(o, px, pz, Does.Grazes); return true; }

        static double Soft(double a, double b, double x) { double t = Math.Max(0, Math.Min(1, (x - a) / (b - a))); return t * t * (3 - 2 * t); }
        void Draw(One o, double dt, double t)
        {
            double large = SIZE * Large(o), size = large * Fade, e = o.Does == Does.Hops ? Math.Min(1, o.E) : 0, step = 2 * Math.PI * o.Run / (.115 * large), breath = Math.Sin(t * 2.6 + o.Ph), go = Math.Min(1, o.Go); bool tall = o.Does == Does.Stands || o.Does == Does.Whistles || o.Does == Does.Peeps || o.Does == Does.Wrestles, bask = o.Does == Does.Basks, runs = o.Go > 1.1;
            // how it holds itself: the lean of the body (up is less than nothing), how high the hips are, the head, the arms and the hind legs as the ground sees them
            double push = o.Does == Does.Wrestles ? .16 * Math.Sin(o.S * 5.2) * (o.K == YOUNG ? 1 : -1) : 0, lean = tall ? o.Does == Does.Wrestles ? -1.05 + push : o.Does == Does.Whistles ? -1.34 - .05 * Math.Sin(o.T * 28) * Soft(1.3, .9, o.T) : -1.22 : bask ? .02 : o.Does == Does.Grazes ? .20 : e > 0 ? -.55 * Math.Cos(Math.PI * e) : o.Does == Does.Dives ? 1.15 : runs ? .16 * Math.Sin(step) : .03,
                seat = tall ? .040 : bask ? .037 : e > 0 ? .056 : HIP, nod = o.Does == Does.Grazes ? .72 + .07 * Math.Sin(t * 9 + o.Ph) : o.Does == Does.Whistles ? -.22 : bask ? .16 : tall ? .04 : o.Does == Does.Dives ? .5 : -.10, arm = o.Does == Does.Wrestles ? 1.45 + .25 * Math.Sin(o.S * 9 + o.K) : tall ? .62 : bask ? 1.38 : e > 0 ? .9 * Math.Cos(Math.PI * e) : 0, leg = bask ? -1.35 : e > 0 ? -.8 * Math.Cos(Math.PI * e) : 0, k = o.Set ? Math.Min(1, dt * (e > 0 || o.Does == Does.Dives ? 16 : 8)) : 1;
            o.Lean += (lean - o.Lean) * k; o.Seat += (seat - o.Seat) * k; o.Nod += (nod - o.Nod) * k; o.Arm += (arm - o.Arm) * k; o.Leg += (leg - o.Leg) * k; o.Set = true; double turn = o.Does == Does.Stands || o.Does == Does.Peeps ? .95 * Math.Sin(t * .8 + o.Ph) + .2 * Math.Sin(t * 2.1 + o.Ph) : bask ? .3 * Math.Sin(t * .3 + o.Ph) : 0; o.Look += (turn - o.Look) * Math.Min(1, dt * 5);
            double gx = o.X, gz = o.Z; bool alone = o.High || e > 0 || o.Does == Does.Peeps || o.Does == Does.Dives || o.Does == Does.Wrestles || o.Then == Does.Dives && o.Does == Does.Goes && Hyp(o.X - o.Tx, o.Z - o.Tz) < .16; room.At(o.K, ref gx, ref gz, o.A, !alone, go > .3, Large(o));
            // on the ground, on the stone, between them, in the hole
            double ground = land.StandY(gx, gz), y = ground; if (Boulder) { double top = land.StandY(Bx, Bz) + TOP * Fade; if (e > 0) { double up = Soft(0, 1, e); y = o.High ? ground + (top - ground) * up : top + (ground - top) * up; y += .10 * 4 * e * (1 - e) * Fade; if (o.High ? e > .45 : e < .55) y = Math.Max(y, top); } else if (o.High) y = top; }
            if (o.Does == Does.Peeps) y -= (DEEP - .085 * o.Up) * size; else if (o.Does == Does.Dives) y -= DEEP * Soft(.32, 0, o.T) * size; o.Y = y;
            M4.Yxz(gx + TerraMath.Wdx(gx, gz), y + (o.Seat + .0012 * breath + (runs ? .014 * Math.Abs(Math.Sin(step * .5)) : .004 * Math.Abs(Math.Sin(step)) * go)) * size, gz + TerraMath.Wdz(gx, gz), o.Lean, o.A + push * .5, go * .05 * Math.Sin(step) * (runs ? 0 : 1), size, body); var c = TINTS[o.K]; Array.Copy(body, Bodies.In(c).Next(), 16);
            Heads.In(c).Put(body, M4.T(0, .0200, .1220), M4.RX(-o.Lean * .92), M4.RY(o.Look), M4.RX(o.Nod)); Tails.In(c).Put(body, M4.T(0, .0060, -.0440), M4.RX(-o.Lean + (tall ? -.42 : bask ? -.10 : runs ? .30 + .25 * Math.Sin(step) : -.18) + (o.Does == Does.Whistles ? .5 * Math.Abs(Math.Sin(o.T * 9)) : 0)));
            for (int l = 0; l < 4; l++)
            {
                bool hind = l > 1; double s = l % 2 == 0 ? -1 : 1, swing = go * (runs ? .85 * Math.Sin(step + (hind ? Math.PI * .8 : 0) + s * .25) : .50 * Math.Sin(step + (l == 0 || l == 3 ? 0 : Math.PI))) * (tall ? 0 : 1);
                if (hind) Legs.In(c).Put(body, M4.T(.0290 * s, 0, 0), M4.RX(-o.Lean - o.Leg - swing)); else Arms.In(c).Put(body, M4.T(.0265 * s, .0040, .0930), M4.RX(-o.Lean - o.Arm - swing), M4.RZ(tall && o.Does != Does.Wrestles ? -.30 * s : 0));
            }
        }
    }

    public static partial class Herds
    {
        static readonly double[] MRMFUR = { .340, .210, .105 }, MRMGREY = { .185, .145, .108 }, MRMWARM = { .600, .350, .150 }, MRMDARK = { .085, .060, .045 }, MRMPALE = { .720, .610, .460 };
        static double[] MarmotCoat(double w) { double s = Math.Sin(w); return Mix(Mix(MRMWARM, MRMFUR, Ease(-.45, .15, s)), MRMGREY, .75 * Ease(.35, .95, s)); }
        // a stout body, widest at its hips, which are at the origin
        static void MarmotBody(Sculpt m)
        {
            var h = new Hide(new[,] { { -.0520, .0020, .0100, .0100, .0110 }, { -.0430, .0030, .0300, .0260, .0280 }, { -.0180, .0050, .0430, .0370, .0370 }, { .0200, .0070, .0455, .0385, .0390 }, { .0600, .0100, .0400, .0360, .0360 }, { .0950, .0140, .0330, .0310, .0320 }, { .1200, .0180, .0250, .0250, .0250 }, { .1320, .0200, .0130, .0140, .0140 } }); h.Draw(m, 16, 3, (u, w) => MarmotCoat(w));
            Fur(m, h, .4, 6.6, .05, Math.PI - .05, 190, .0230, .0052, (u, w) => Lit(MarmotCoat(w), .92), 3101); Fur(m, h, .6, 6.4, Math.PI + .2, 2 * Math.PI - .2, 90, .0190, .0052, (u, w) => Lit(MRMWARM, .95), 3103, .5);
        }
        // a broad blunt head, dark on the crown, pale round the mouth, small round ears, two orange teeth
        static void MarmotHead(Sculpt m)
        {
            double[] Paint(double u, double w) { double s = Math.Sin(w); return Mix(Mix(MarmotCoat(w), MRMDARK, .70 * Ease(.25, .8, s) * Ease(4.6, 3.2, u)), MRMPALE, .85 * Ease(3.4, 4.3, u) * Ease(.75, .2, s)); }
            var h = new Hide(new[,] { { -.0260, -.0040, .0160, .0160, .0170 }, { -.0120, .0010, .0275, .0245, .0250 }, { .0080, .0040, .0300, .0245, .0245 }, { .0280, .0020, .0255, .0205, .0215 }, { .0430, -.0020, .0190, .0150, .0165 }, { .0530, -.0040, .0110, .0090, .0100 }, { .0570, -.0050, .0040, .0040, .0040 } }); h.Draw(m, 16, 3, Paint); Fur(m, h, .3, 3.6, -Math.PI, Math.PI, 110, .0120, .0038, (u, w) => Lit(Paint(u, w), .94), 3107);
            Gem(m, .0225, .0125, .0270, .0056, C(.30, .20, .12)); Ball(m, 0, .0030, .0550, .0052, .0040, .0036, C(.055, .040, .036)); foreach (int s in new[] { -1, 1 }) m.Stick(new[] { C(.0024 * s, -.0120, .0520), C(.0024 * s, -.0190, .0530) }, new[] { .0022, .0019 }, C(.86, .50, .13), t => 1, 5);
            Ears(m, C(.0190, .0190, -.0030), C(.60, 1, -.15), C(.35, 0, 1), .0150, .0085, MRMFUR, C(.45, .28, .20)); foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 4; k++) m.Stick(new[] { C(.0100 * s, -.0040, .0480), C((.0240 + .003 * k) * s, .0010 - .0050 * k, .0460), C((.0360 + .003 * k) * s, -.0010 - .0085 * k, .0400) }, new[] { .0006, .0005, .0002 }, C(.12, .09, .07), t => 1, 3);
        }
        // four dark fingers with claws at the end of a short arm, straight down to the ground
        static void MarmotArm(Sculpt m) { m.Stick(new[] { C(0, .0120, -.0020), C(0, 0, 0), C(0, -.0220, .0010), C(0, -.0400, .0010), C(0, -.0470, .0030) }, new[] { .0110, .0155, .0120, .0086, .0070 }, MRMFUR, t => 1.05 - .1 * t, 9); for (int k = 0; k < 4; k++) m.Stick(new[] { C((k - 1.5) * .0036, -.0460, .0040), C((k - 1.5) * .0048, -.0485, .0110), C((k - 1.5) * .0052, -.0500, .0160) }, new[] { .0030, .0026, .0009 }, MRMDARK, t => 1, 5); }
        // a haunch and the long foot before it
        static void MarmotLeg(Sculpt m) { m.Stick(new[] { C(0, .0200, .0020), C(.0000, .0040, .0060), C(0, -.0180, .0060), C(0, -.0340, -.0020), C(0, -.0400, -.0040) }, new[] { .0150, .0265, .0230, .0120, .0080 }, Mix(MRMFUR, MRMWARM, .35), t => 1, 11); m.Stick(new[] { C(0, -.0390, -.0080), C(0, -.0400, .0080), C(0, -.0415, .0240) }, new[] { .0070, .0082, .0070 }, MRMDARK, t => 1.1, 8); for (int k = 0; k < 5; k++) m.Stick(new[] { C((k - 2) * .0034, -.0415, .0240), C((k - 2) * .0046, -.0430, .0330), C((k - 2) * .0050, -.0445, .0380) }, new[] { .0030, .0026, .0009 }, MRMDARK, t => 1, 5); }
        // a bushy tail, darker to its end, along -z
        static void MarmotTail(Sculpt m)
        {
            var h = new Hide(new[,] { { -.0760, .0010, .0020, .0020, .0020 }, { -.0680, .0010, .0110, .0085, .0085 }, { -.0450, .0010, .0150, .0110, .0110 }, { -.0180, 0, .0120, .0100, .0100 }, { .0040, 0, .0090, .0090, .0090 } }); double[] Paint(double u, double w) => Mix(MRMDARK, MRMFUR, Ease(1, 3.4, u)); h.Draw(m, 10, 2, Paint); Fur(m, h, .3, 3.8, -Math.PI, Math.PI, 90, .0190, .0046, Paint, 3111, 1.4);
        }
        // a heap of earth and pebbles thrown out before the hole, the dark inside
        static void MarmotHole(Sculpt m)
        {
            double[] soil = C(.46, .325, .200), wet = C(.27, .180, .110); Turn(m, new[,] { { .2300, -.0140 }, { .1950, .0040 }, { .1500, .0250 }, { .1120, .0330 }, { .0900, .0260 }, { .0780, .0140 }, { .0680, .0100 }, { 0, .0095 } }, 30, (k, w) => k >= 5 ? C(.034, .024, .018) : Lit(Mix(soil, wet, k == 4 ? .85 : k == 3 ? .4 : 0), .90 + .18 * Sculpt.Dice(Math.Round(w * 4), k + 3121)), (k, w) => 1 + (k < 4 ? .16 * Math.Cos(w) + .06 * Math.Sin(w * 5 + k) : 0));
            for (int k = 0; k < 22; k++) { double a = k * 2.39996, r = .118 + .100 * Sculpt.Dice(k, 3123), b = .0060 + .0095 * Sculpt.Dice(k, 3125); Orb(m, C(r * Math.Cos(a), .030 - .20 * (r - .110), r * Math.Sin(a)), b * 1.2, b * .75, b, y => Lit(Mix(C(.50, .46, .40), soil, .7 * Sculpt.Dice(k, 3127)), .8 + .35 * Ease(-1, 1, y)), 7, 5); }
        }
        // a flat hewn stone, high enough to look out from; in the game it is of the same rock as the slopes (Core/Outcrops)
        static void MarmotStone(Sculpt m)
        {
            double top = Marmots.TOP; double[] c = Outcrops.Painted ? C(.78, .76, .73) : C(.47, .43, .385);
            double Edge(int k, double w) { double r = 0; for (int q = 0; q < 7; q++) { double a = q * 2 * Math.PI / 7 + .5 * Sculpt.Dice(q, 3131) + .10 * k * (Sculpt.Dice(q, 3133) - .5), d = .84 + .26 * Sculpt.Dice(q, 3135); r += Math.Pow(Math.Max(0, Math.Cos(w - a)) / d, 14); } return Math.Pow(r, -1.0 / 14); }
            Turn(m, new[,] { { .2050, -.0400 }, { .2120, .0100 }, { .2080, .0440 }, { .1930, top - .0140 }, { .1760, top - .0020 }, { .1000, top + .0010 }, { 0, top + .0010 } }, 48, (k, w) => Lit(c, (k < 1 ? .62 : k < 2 ? .74 : k == 3 ? 1.12 : 1) * (.93 + .12 * Sculpt.Dice(Math.Round(w * 7), 3137 + k))), (k, w) => k > 5 ? 1 : Edge(k, w));
        }
    }
}
