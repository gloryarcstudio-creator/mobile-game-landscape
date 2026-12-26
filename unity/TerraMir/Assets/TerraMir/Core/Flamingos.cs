// Step U945: the flamingos of the warm shallows, the page's updateFlamingos (v63) that never came to this game (Core/Dweller). Eight of them wade where the sea before the sands is shallow and stand on its bottom:
// they sweep the water with their heads upside down, sleep on one leg with the head on the back, preen. Now and then the whole flock marches off, close together, all heads turning left and right at once, or they
// open their wings one after another, crimson and black, or rise and fly over the bay, necks stretched out and legs behind, and come down in another of their shallows; so they do when a raft comes. The models are this game's own: the neck
// is a chain that bends as they like, a leg has two parts and its foot stays where it stepped.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Flamingos : Dweller
    {
        public static readonly string[] MADE = { "own_flm_body", "own_flm_fly", "own_flm_neck", "own_flm_head", "own_flm_thigh", "own_flm_shank", "own_flm_wing", "own_flm_hand" };
        public const int N = 8, LINKS = 12; public const double LEAST = .03, MOST = .30;                    // so deep is the water they stand in
        public const double SIZE = 1, UPPER = .162, LOWER = .193, HIP = .318, SEAT = .030, SIDE = .017, ELBOW = .125; const double STRIDE = .23, STANCE = .62, STEP = STRIDE * STANCE / 2, ROUND = 3.6;
        public enum Does { Stands, Walks, Flies }
        public enum Way { Looks, Feeds, Sleeps, Preens, Marches, Soars }
        public sealed class Bird
        {
            public Does Does; public Way Way; public double X, Z, Y = -9, A, Tx, Tz, T, Run, Go, Open, Salute, Wait, Ph, Sleep; public int Leg; public readonly double[] Pose = new double[11]; public bool Posed; public double[] Tint;
            public double X0, Z0, Y0, E, Dur, Up, B1x, B1z, B2x, B2z;                                     // its flight: from there, how far, how long, how high, and the bends of its way
        }
        public readonly List<Bird> Flock = new List<Bird>(); public int Flights, Marches, Salutes; double march, act, call = 4, ring; int next, tried, to = -1;
        public Action<double, double> Ripple; public Func<double, double, double, double> Over;            // rings on the water; how high whatever stands near a point of the view is (null: worked out from the map)
        public Func<double, double, double, bool> Comes;                                                   // does a raft come that near to a point (null: never)
        public readonly Part Bodies, Flying, Necks, Heads, Thighs, Shanks, Wings, Hands; readonly double[] body = new double[16], link = new double[16], a0 = new double[3], a1 = new double[3];

        // how the neck lies: the two bends and the end of its curve, how the head is turned, how the body leans: c1 y, z; c2 y, z; end x, y, z; yaw, pitch of the head; pitch of the body; how thick the curve's bends go aside
        static readonly double[] LOOKS = { .150, .230, .190, -.040, 0, .285, .088, 0, .12, 0, 0 }, SLEEPS = { .150, .190, .165, .030, .016, .066, -.004, 2.75, .20, -.04, .030 }, PREENS = { .140, .190, .150, .110, .052, .040, .012, 2.45, .95, .02, .050 },
            MARCHES = { .150, .170, .230, .030, 0, .325, .080, 0, .05, -.05, 0 }, SOARS = { .012, .140, -.004, .210, 0, .004, .290, 0, .06, 0, 0 };
        static readonly double[][] TINTS = { new[] { 1.0, 1, 1 }, new[] { 1.03, .84, .86 }, new[] { .97, 1.22, 1.18 }, new[] { 1.0, .92, .95 }, new[] { .98, 1.36, 1.30 }, new[] { 1.02, .78, .80 }, new[] { .99, 1.10, 1.08 }, new[] { .64, 1.24, 1.06 } };

        public Flamingos(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 946) : base(land, lands, sites, folk, seed, SAND, 9, 6)
        {
            Bodies = NewTinted(MADE[0], N, true); Flying = NewTinted(MADE[1], N, true); Necks = NewTinted(MADE[2], N * LINKS, true); Heads = NewTinted(MADE[3], N, true); Thighs = NewTinted(MADE[4], 2 * N, true); Shanks = NewTinted(MADE[5], 2 * N, true); Wings = NewTinted(MADE[6], 2 * N, true); Hands = NewTinted(MADE[7], 2 * N, true);
        }
        protected override void Gone() { Flock.Clear(); march = 0; act = 14 + Rand() * 8; to = -1; }

        // where they can stand: in the shallows, on their own bottom
        public bool Wet(double x, double z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z); if (!land.Inb(i, j)) return false; int c = land.Idx(i, j); if (land.Heights[c] > 1 || land.Obj[c] != 0 || land.Bld[c] != 0 || land.BridgeAt[c] != 0 || land.Rock[c] != 0 || lands.Hidden(c)) return false;
            double d = LandShape.WATER - land.SampleY(x, z); return d >= LEAST && d <= MOST;
        }
        bool Wade(double x0, double z0, double x1, double z1) { int n = (int)Math.Ceiling(Hyp(x1 - x0, z1 - z0) / .1); for (int q = 1; q <= n; q++) if (!Wet(x0 + (x1 - x0) * q / n, z0 + (z1 - z0) * q / n)) return false; return true; }
        int Room(int c) { int n = 0; for (int q = 0; q < 49; q++) if (Wet(c % land.W + .5 + (q % 7 - 3) * .4, c / land.W + .5 + (q / 7 - 3) * .4)) n++; return n; }
        protected override bool Fits(int c) => Room(c) >= 14;
        protected override bool Stands(int home) => Room(home) >= 9;
        protected override List<(double good, int cell)> Found()
        {
            var all = new List<(double good, int cell)>();
            for (int c = 0; c < land.N; c++)
            {
                if (land.Heights[c] != 1 || lands.Hidden(c)) continue; int i = c % land.W, j = c / land.W, low = 0, sand = 0;
                for (int y = j - 2; y <= j + 2; y++) for (int x = i - 2; x <= i + 2; x++) { if (!land.Inb(x, y)) continue; int o = land.Idx(x, y); if (land.Heights[o] == 1) low++; else if (land.Heights[o] == 2 && land.Climate[o] == SAND) sand++; }
                if (low >= 5 && sand >= 3) all.Add((low + 3 * Sculpt.Dice(c, 946), c));
            }
            return all;
        }

        bool Free(Bird me, double x, double z, double far = .27) => Flock.TrueForAll(o => o == me || Hyp(o.X - x, o.Z - z) > far && (o.Does == Does.Stands || Hyp(o.Tx - x, o.Tz - z) > far));
        // a place for one of them within so far of the middle of the flock; wade: it walks there
        bool Near(Bird me, double round, bool wade, out double x, out double z)
        {
            for (int q = 0; q < 24; q++) { double a = Rand() * 2 * Math.PI, r = Math.Sqrt(Rand()) * round; x = Mx + Math.Sin(a) * r; z = Mz + Math.Cos(a) * r; if (Wet(x, z) && Free(me, x, z) && (!wade || Wade(me.X, me.Z, x, z))) return true; }
            x = Mx; z = Mz; return false;
        }

        public override void Update(double dt, double t)
        {
            Hide(); bool on = Here(dt, 20, 44, .8); Fade += ((on ? 1 : 0) - Fade) * Math.Min(1, dt * .8); if (Fade < .02) { if (!on && Flock.Count > 0) Gone(); return; }
            if (Flock.Count == 0) { if (!on) return; Mx = Hx; Mz = Hz; act = 14 + Rand() * 8; for (int k = 0; k < N; k++) if (Near(null, 1.4, false, out double x, out double z)) Flock.Add(new Bird { X = x, Z = z, Tx = x, Tz = z, A = Rand() * 2 * Math.PI, T = Rand() * 3, Ph = Rand() * 2 * Math.PI, Leg = Rand() < .5 ? 0 : 1, Tint = TINTS[k] }); if (Flock.Count == 0) return; }
            bool air = Flock.Exists(b => b.Does == Does.Flies); if (!air && to >= 0) { Moved(to); to = -1; }
            if (!air && Comes != null && Flock.Exists(b => Comes(b.X, b.Z, 2.2))) { foreach (var b in Flock) if (b.Does == Does.Walks) Rests(b); march = 0; Rise(); air = true; }
            if (!air && march <= 0 && dt > 0 && (act -= dt) <= 0) { int what = next % 3; if (what == 0 ? Together() : what == 1 ? Greet() : Rise()) { act = 20 + Rand() * 14; next++; tried = 0; } else { act = 1; if (++tried > 12) { next++; tried = 0; } } }
            if (march > 0 && ((march -= dt) <= 0 || !Flock.Exists(b => b.Does == Does.Walks) && march < 20)) { march = 0; foreach (var b in Flock) if (b.Way == Way.Marches) { b.Way = Way.Looks; b.T = .5 + Rand() * 3; } }
            foreach (var b in Flock) { if (b.Does == Does.Flies) Fly(b, dt, t); else Go(b, dt, t); Draw(b, dt, t); }
            if ((ring -= dt) <= 0 && Ripple != null && dt > 0) { ring = .5 + Rand() * .8; var b = Flock[Math.Min(Flock.Count - 1, (int)(Rand() * Flock.Count))]; if (b.Does != Does.Flies && (b.Way == Way.Feeds || b.Does == Does.Walks) && NearBy(b.X, b.Z, 16)) { double f = b.Way == Way.Feeds ? .11 : 0; Ripple(b.X + Math.Sin(b.A) * f, b.Z + Math.Cos(b.A) * f); } }
            if (Fade < .7) return; Tell("flamingo1", "На мелководье у тёплых песков бродят розовые фламинго");
            if ((call -= dt) <= 0) { call = air ? 1.2 + Rand() * 1.5 : 8 + Rand() * 10; var b = Flock[Math.Min(Flock.Count - 1, (int)(Rand() * Flock.Count))]; if (NearBy(b.X, b.Z, 13)) { Beep(520, .1, .007, "sawtooth", 450); Beep(560, .1, .006, "sawtooth", 470, .14); } }
        }

        // the whole flock goes to another place of these shallows, all at once; those with no way there stay
        bool Together()
        {
            double ox = Mx, oz = Mz; for (int q = 0; q < 14; q++)
            {
                double a = Rand() * 2 * Math.PI, r = 1 + Rand() * 1.8; Mx = ox + Math.Sin(a) * r; Mz = oz + Math.Cos(a) * r; if (Hyp(Mx - Hx, Mz - Hz) > ROUND || !Wet(Mx, Mz)) continue; int n = 0; var way = new double[Flock.Count, 2]; var had = Flock.ConvertAll(b => (b.Tx, b.Tz, b.Does));
                for (int k = 0; k < Flock.Count; k++) { var b = Flock[k]; if (!Near(b, 1.2, true, out double x, out double z)) continue; way[k, 0] = x; way[k, 1] = z; b.Tx = x; b.Tz = z; b.Does = Does.Walks; n++; }
                if (n < 5) { for (int k = 0; k < Flock.Count; k++) (Flock[k].Tx, Flock[k].Tz, Flock[k].Does) = had[k]; continue; }
                foreach (var b in Flock) { b.Way = Way.Marches; b.Wait = 0; } march = 24; Marches++; return true;
            }
            Mx = ox; Mz = oz; return false;
        }
        // one after another they open their wings
        bool Greet() { if (Flock.Exists(b => b.Does == Does.Walks)) return false; double wait = 0; foreach (var b in Flock) { b.Way = Way.Looks; b.T = 6; b.Salute = -wait; wait += .18 + Rand() * .2; } Salutes++; return true; }

        // they rise and fly to another of their homes that is not too far, or round over the sea and back
        bool Rise()
        {
            if (Flock.Exists(b => b.Does == Does.Walks)) return false; double best = 24; int there = -1; foreach (int h in Homes) { double d = Away(h, Home); if (d > 4 && d + 8 * Rand() < best) { best = d; there = h; } }
            double ox = Mx, oz = Mz; if (there >= 0) { Mx = there % land.W + .5; Mz = there / land.W + .5; }
            double dx = Mx - ox, dz = Mz - oz, far = Hyp(dx, dz), side = Rand() < .5 ? -1 : 1, b1x, b1z, b2x, b2z;
            if (there >= 0) { double bow = side * Math.Min(3, .30 * far); b1x = dx * .33 - dz / far * bow; b1z = dz * .33 + dx / far * bow; b2x = -dx * .33 - dz / far * bow; b2z = -dz * .33 + dx / far * bow; }
            else { double a = Out(ox, oz), sx = Math.Sin(a), sz = Math.Cos(a); b1x = sx * 7 + sz * 5 * side; b1z = sz * 7 - sx * 5 * side; b2x = sx * 7 - sz * 5 * side; b2z = sz * 7 + sx * 5 * side; }
            double wait = 0, up = 0; foreach (var b in Flock)
            {
                Near(b, 1.4, false, out double x, out double z); b.X0 = b.X; b.Z0 = b.Z; b.Y0 = b.Y; b.Tx = x; b.Tz = z; b.B1x = b1x; b.B1z = b1z; b.B2x = b2x; b.B2z = b2z; double l = 0, px = b.X0, pz = b.Z0;
                for (int q = 1; q <= 24; q++) { On(b, q / 24.0, out double qx, out double qz); l += Hyp(qx - px, qz - pz); px = qx; pz = qz; up = Math.Max(up, Top(qx, qz)); }
                b.Dur = Math.Max(3, l / 1.35); b.E = -wait / b.Dur; wait += .16 + Rand() * .26; b.Does = Does.Flies; b.Way = Way.Marches; b.Salute = 0; b.Wait = 0;
            }
            foreach (var b in Flock) b.Up = Math.Max(LandShape.WATER + 1.5, up + .55) + .10 * Math.Sin(b.Ph); to = there; Flights++; call = .3; return true;
        }
        // where the sea is widest
        double Out(double x, double z) { double best = -1, way = 0; for (int q = 0; q < 12; q++) { double a = q * Math.PI / 6, n = 0; for (double r = 1; r < 9; r++) { int i = (int)Math.Floor(x + Math.Sin(a) * r), j = (int)Math.Floor(z + Math.Cos(a) * r); if (land.Inb(i, j) && land.Heights[land.Idx(i, j)] <= 1) n++; } if (n > best) { best = n; way = a; } } return way; }
        double Top(double x, double z)
        {
            int i = Math.Max(0, Math.Min(land.W - 1, (int)Math.Floor(x))), j = Math.Max(0, Math.Min(land.H - 1, (int)Math.Floor(z))); double y = Math.Max(LandShape.WATER, land.StandY(i + .5, j + .5)); int c = land.Idx(i, j);
            if (Over != null) return Math.Max(y, Over(x + TerraMath.Wdx(x, z), z + TerraMath.Wdz(x, z), .3)); return y + (land.Bld[c] != 0 ? 2 : land.Obj[c] == Flora.T_TREE ? 1.35 : 0);
        }
        static void On(Bird b, double e, out double x, out double z) { double u = 1 - e, k0 = u * u * u, k1 = 3 * u * u * e, k2 = 3 * u * e * e, k3 = e * e * e; x = k0 * b.X0 + k1 * (b.X0 + b.B1x) + k2 * (b.Tx + b.B2x) + k3 * b.Tx; z = k0 * b.Z0 + k1 * (b.Z0 + b.B1z) + k2 * (b.Tz + b.B2z) + k3 * b.Tz; }
        static double Soft(double a, double b, double x) { double t = Math.Max(0, Math.Min(1, (x - a) / (b - a))); return t * t * (3 - 2 * t); }
        static double Seat(double bottom) => bottom + (HIP + SEAT) * SIZE;

        void Fly(Bird b, double dt, double t)
        {
            double was = b.E; b.E += dt / b.Dur; if (b.E <= 0) { b.Open = 0; return; } double e = Math.Min(1, b.E), k = e - .7 * Math.Sin(2 * Math.PI * e) / (2 * Math.PI); double ox = b.X, oz = b.Z; On(b, k, out b.X, out b.Z);
            if (Hyp(b.X - ox, b.Z - oz) > 1e-6) b.A += Swing(Math.Atan2(b.X - ox, b.Z - oz) - b.A) * Math.Min(1, dt * 5); double y1 = Seat(land.SampleY(b.Tx, b.Tz)), low = b.Y0 + (y1 - b.Y0) * e; b.Y = low + (b.Up - low) * Soft(.05, .36, e) * (1 - Soft(.62, .96, e));
            b.Run += Hyp(b.X - ox, b.Z - oz); b.Way = e < .88 ? Way.Soars : Way.Marches; b.Go = e < .12 || e > .94 ? 1 : 0; if ((was <= .02 && e > .02 || was < .95 && e >= .95) && NearBy(b.X, b.Z, 18)) Ripple?.Invoke(b.X, b.Z);
            if (e >= 1) { b.Does = Does.Stands; b.Way = Way.Looks; b.T = .6 + Rand() * 3; b.Go = 0; }
        }

        void Go(Bird b, double dt, double t)
        {
            double step = 0; if (b.Salute != 0 || b.Way == Way.Looks && b.T > 5) { b.Salute += dt; if (b.Salute > 2.6) b.Salute = 0; }
            if (b.Does == Does.Walks)
            {
                double dx = b.Tx - b.X, dz = b.Tz - b.Z, d = Hyp(dx, dz); if (d < .03) Rests(b);
                else
                {
                    double da = Swing(Math.Atan2(dx, dz) - b.A); b.A += da * Math.Min(1, dt * 3); step = Math.Min(d, (march > 0 ? .30 : .20) * dt * Math.Max(0, Math.Min(1, 1.3 - Math.Abs(da)))); double nx = b.X + dx / d * step, nz = b.Z + dz / d * step, had = Hyp(b.X - nx, b.Z - nz);
                    if (Flock.Exists(o => o != b && Hyp(o.X - nx, o.Z - nz) < .21 && Hyp(o.X - nx, o.Z - nz) < Hyp(o.X - b.X, o.Z - b.Z))) { step = 0; if ((b.Wait += dt) > 3) Rests(b); } else { b.X = nx; b.Z = nz; b.Wait = Math.Max(0, b.Wait - dt); }
                }
            }
            else if (march <= 0 && (b.T -= dt) <= 0)
            {
                double r = Rand(); if (r < .42) { b.Way = Way.Feeds; b.T = 4 + Rand() * 6; }
                else if (r < .60) { b.Way = Way.Sleeps; b.T = 9 + Rand() * 10; double c = b.Run / (STRIDE * SIZE); b.Leg = c - Math.Floor(c) > STANCE ? 0 : 1; }      // the foot that is just in the air stays there
                else if (r < .72) { b.Way = Way.Preens; b.T = 3 + Rand() * 4; }
                else if (r < .88 && Near(b, 1.5, true, out double x, out double z)) { b.Tx = x; b.Tz = z; b.Does = Does.Walks; b.Way = Way.Looks; b.Wait = 0; }
                else { b.Way = Way.Looks; b.T = 1.5 + Rand() * 3; }
            }
            // it feeds as it goes, slowly on
            else if (b.Way == Way.Feeds) { double on = .035 * dt * Math.Max(0, Math.Sin(t * .7 + b.Ph)), nx = b.X + Math.Sin(b.A) * on, nz = b.Z + Math.Cos(b.A) * on; if (on > 0 && Wet(nx + Math.Sin(b.A) * .12, nz + Math.Cos(b.A) * .12) && Free(b, nx, nz, .26)) { b.X = nx; b.Z = nz; step = on; } }
            b.Run += step; b.Go += ((step > 0 ? 1 : 0) - b.Go) * Math.Min(1, dt * 5); double fx = Math.Sin(b.A) * STEP * b.Go, fz = Math.Cos(b.A) * STEP * b.Go, y = Seat(Math.Min(land.SampleY(b.X, b.Z), Math.Min(land.SampleY(b.X + fx, b.Z + fz), land.SampleY(b.X - fx, b.Z - fz)))); b.Y = b.Y < -8 ? y : b.Y + (y - b.Y) * Math.Min(1, dt * 9);
        }
        void Rests(Bird b) { b.Does = Does.Stands; b.Tx = b.X; b.Tz = b.Z; if (march <= 0) b.Way = Way.Looks; b.T = .5 + Rand() * 3; }

        // the way of a foot in a stride, and the angles of a leg whose foot stands z before its hip and y below it: what looks like its knee goes back
        static void Tread(double c, out double z, out double up) { c -= Math.Floor(c); if (c < STANCE) { z = STEP * (1 - 2 * c / STANCE); up = 0; return; } double u = (c - STANCE) / (1 - STANCE); z = STEP * (2 * u * u * (3 - 2 * u) - 1); up = .060 * Math.Sin(Math.PI * u); }
        public static void Bend(double y, double z, out double upper, out double lower)
        {
            double d = Math.Min(UPPER + LOWER - .0005, Math.Max(LOWER - UPPER + .002, Hyp(y, z))), on = Math.Atan2(z, y); upper = on - Math.Acos(Math.Max(-1, Math.Min(1, (UPPER * UPPER + d * d - LOWER * LOWER) / (2 * UPPER * d))));
            lower = on + Math.Acos(Math.Max(-1, Math.Min(1, (LOWER * LOWER + d * d - UPPER * UPPER) / (2 * LOWER * d))));
        }
        static void At(double[] m, double x, double y, double z, double[] r) { for (int i = 0; i < 3; i++) r[i] = m[i] * x + m[4 + i] * y + m[8 + i] * z + m[12 + i]; }

        void Draw(Bird b, double dt, double t)
        {
            double fly = b.Does == Does.Flies ? Math.Max(0, Math.Min(1, b.E)) : 0, air = fly > 0 ? Soft(.08, .22, fly) * (1 - Soft(.82, .93, fly)) : 0, size = SIZE * Fade; var c = b.Tint; bool salute = b.Salute > 0 && b.Salute < 2.6;
            var want = b.Way == Way.Sleeps ? SLEEPS : b.Way == Way.Preens ? PREENS : b.Way == Way.Marches || salute ? MARCHES : b.Way == Way.Soars ? SOARS : LOOKS; var p = b.Pose; double k = b.Posed ? Math.Min(1, dt * (fly > 0 ? 5 : 2.4)) : 1; b.Posed = true;
            if (b.Way == Way.Feeds)
            {
                // the head hangs upside down with its bill in the water, however deep it is there
                double deep = Math.Max(-.310, Math.Min(-.06, (LandShape.WATER - b.Y) / SIZE + .040)); double[] f = { .085, .185, deep * .45, .235, .030 * Math.Sin(t * 1.5 + b.Ph), deep, .128 + .012 * Math.Sin(t * .9 + b.Ph), .12 * Math.Sin(t * 1.5 + b.Ph + 1), 2.55, .16, 0 }; for (int i = 0; i < 11; i++) p[i] += (f[i] - p[i]) * k;
            }
            else for (int i = 0; i < 11; i++) p[i] += (want[i] - p[i]) * k;
            // all heads turn at once while they march; one that only looks turns its head now and then
            double turn = march > 0 && b.Way == Way.Marches ? 1.05 * Math.Tanh(3.2 * Math.Sin(t * 2.9 + .02 * Hyp(b.X, b.Z))) : b.Way == Way.Looks ? .55 * Math.Sin(t * .43 + b.Ph) * Math.Sin(t * .17 + 2 * b.Ph) : 0, sleep = b.Sleep += ((b.Way == Way.Sleeps ? 1 : 0) - b.Sleep) * Math.Min(1, dt * 2);
            b.Open += ((fly > 0 || salute && b.Salute < 2.1 ? 1 : 0) - b.Open) * Math.Min(1, dt * 7); if (fly <= 0 && !salute && b.Open < .04) b.Open = 0; double bob = Math.Abs(Math.Sin(2 * Math.PI * b.Run / (STRIDE * SIZE))) * .006 * b.Go * (1 - air), breath = .0022 * Math.Sin(t * 1.5 + b.Ph), flap = t * (fly > .90 ? 19 : 15) + b.Ph;
            double lean = p[9] + (fly > 0 ? -.34 * Soft(.03, .10, fly) * (1 - Soft(.20, .38, fly)) + .10 * Soft(.60, .72, fly) * (1 - Soft(.78, .86, fly)) - .55 * Soft(.84, .92, fly) * (1 - Soft(.96, 1, fly)) : 0), shift = SIDE * (b.Leg == 0 ? -1 : 1) * sleep, roll = .04 * sleep * (b.Leg == 0 ? 1 : -1), cs = Math.Cos(b.A), sn = Math.Sin(b.A);
            double x = b.X + TerraMath.Wdx(b.X, b.Z), z = b.Z + TerraMath.Wdz(b.X, b.Z), y = b.Y + (bob + breath + .012 * air * Math.Sin(flap + 2.4)) * SIZE;
            M4.Yxz(x + cs * shift * size, fly > 0 ? y : y - (HIP + SEAT) * SIZE * (1 - Fade), z - sn * shift * size, lean, b.A, roll, size, body); Array.Copy(body, (b.Open > 0 ? Flying : Bodies).In(c).Next(), 16);
            Neck(p, turn, c); Legs(b, lean, sleep, shift + roll * (HIP + SEAT), air, fly, y, c); if (b.Open <= 0) return;
            // the wings: up and down from the shoulder, the hand a little later; while it greets they stand open, only trembling
            double beat = salute ? .42 + .04 * Math.Sin(t * 9 + b.Ph) : (.10 + .62 * Math.Sin(flap)) * (fly > .70 && fly < .84 ? .25 : 1), hand = salute ? .10 : -.12 + .42 * Math.Sin(flap - 1.0) * (fly > .70 && fly < .84 ? .2 : 1);
            foreach (int s in new[] { -1, 1 }) { double o = .25 + .75 * b.Open; Wings.In(c).Put(body, M4.T(.030 * s, .026, .030), M4.S(s * o, 1, 1), M4.RZ(beat)); Hands.In(c).Put(body, M4.T(.030 * s, .026, .030), M4.S(s * o, 1, 1), M4.RZ(beat), M4.T(ELBOW, 0, 0), M4.RZ(hand)); }
        }

        void Neck(double[] p, double turn, double[] c)
        {
            const double Y0 = .022, Z0 = .066; for (int i = 0; i <= LINKS; i++)
            {
                double e = (double)i / LINKS, u = 1 - e, k0 = u * u * u, k1 = 3 * u * u * e, k2 = 3 * u * e * e, k3 = e * e * e; At(body, k1 * p[10] + k2 * (p[10] + .5 * p[4]) + k3 * p[4], k0 * Y0 + k1 * p[0] + k2 * p[2] + k3 * p[5], k0 * Z0 + k1 * p[1] + k2 * p[3] + k3 * p[6], a1);
                if (i > 0) { M4.Stick(a0[0], a0[1], a0[2], a1[0], a1[1], a1[2], .0040, link); double w = (1.42 - .72 * Math.Pow(e, .55)) * Fade * SIZE; Necks.In(c); M4.Scaled(link, w, 1, w, Necks.Next()); } (a0[0], a0[1], a0[2]) = (a1[0], a1[1], a1[2]);
            }
            Heads.In(c).Put(body, M4.T(p[4], p[5], p[6]), M4.RY(p[7] + turn), M4.RX(p[8]));
        }

        void Legs(Bird b, double lean, double sleep, double aside, double air, double fly, double y, double[] c)
        {
            double cs = Math.Cos(b.A), sn = Math.Sin(b.A); for (int l = 0; l < 2; l++)
            {
                double s = l == 0 ? -1 : 1, held = l == b.Leg ? sleep : 0; Tread(b.Run / (STRIDE * SIZE) + .5 * l, out double fz, out double up); double hip = HIP; if (fly <= 0) { double go = SIZE * fz * b.Go * (1 - held), side = SIZE * (SIDE * s + aside); hip = (y - land.SampleY(b.X + cs * side + sn * go, b.Z - sn * side + cs * go)) / SIZE - SEAT; }
                Bend((hip - up * b.Go) * (1 - held) + .066 * held, fz * b.Go * (1 - held) + .030 * held, out double a, out double d); double back = fly > .5 ? -1.42 : -1.50, fore = fly > .84 ? .75 * Soft(.86, .92, fly) * (1 - Soft(.95, 1, fly)) : 0; a += (back - a) * air + fore; d += (back - .06 - d) * air + fore;
                // (the legs hang straight down, however the body leans)
                a += lean; d += lean; Thighs.In(c).Put(body, M4.T(SIDE * s, -SEAT, 0), M4.RX(-a)); Shanks.In(c).Put(body, M4.T(SIDE * s, -SEAT - UPPER * Math.Cos(a), UPPER * Math.Sin(a)), M4.RX(-d));
            }
        }
    }

    public static partial class Herds
    {
        static readonly double[] FLMPINK = { .88, .36, .37 }, FLMPALE = { .92, .45, .45 }, FLMDEEP = { .80, .115, .120 }, FLMLEG = { .74, .22, .24 }, FLMBILL = { .86, .62, .56 };
        static Bird Flamingo(bool folded) => new Bird
        {
            Headless = true, Y = 0, W = .0445, H = .0430, Back = -.088, Front = .082, Rise = .016, Top = FLMPALE, Under = FLMPINK, Breast = FLMPINK, Crown = FLMPINK, Wing = FLMPINK, Edge = C(.95, .56, .53), Barred = u => Mix(FLMDEEP, INK, Ease(.62, .80, u)), Tail = FLMPALE, TailLong = .036, TailWide = .0095, TailLift = -.12, Folded = folded
        };
        static void FlamingoBody(Sculpt m) => Songbird(m, Flamingo(true));
        static void FlamingoFly(Sculpt m) => Songbird(m, Flamingo(false));
        // a link of the neck: one long along y
        static void FlamingoNeck(Sculpt m) => m.Stick(new[] { C(0, 0, 0), C(0, .5, 0), C(0, 1, 0) }, Even(3, .0125), FLMPINK, t => 1, 10);
        // the head, looking along z from where the neck ends: a big bill, bent down in its middle, with a black end
        static void FlamingoHead(Sculpt m)
        {
            var h = new Hide(new[,] { { -.0125, -.002, .0050, .0050, .0055 }, { -.004, .000, .0115, .0110, .0115 }, { .010, .003, .0170, .0160, .0160 }, { .024, .003, .0165, .0150, .0155 }, { .036, -.001, .0120, .0110, .0125 }, { .044, -.004, .0092, .0085, .0100 } }); h.Draw(m, 14, 2, (u, w) => Mix(FLMPINK, FLMPALE, Ease(2.6, 4.2, u)));
            m.Stick(new[] { C(0, -.0040, .038), C(0, -.0045, .050), C(0, -.0100, .063), C(0, -.0170, .070) }, new[] { .0098, .0092, .0088, .0080 }, FLMBILL, t => 1.03, 9); m.Stick(new[] { C(0, -.0150, .0685), C(0, -.0235, .0745), C(0, -.0320, .0765), C(0, -.0390, .0750) }, new[] { .0083, .0072, .0050, .0010 }, INK, t => 1.1, 9);
            Gem(m, .0148, .0070, .0240, .0036, C(.90, .72, .20));
        }
        // the leg above what looks like a knee: short feathers, then bare
        static void FlamingoThigh(Sculpt m)
        {
            double l = Flamingos.UPPER; m.Stick(new[] { C(0, .016, 0), C(0, -.012, 0), C(0, -.040, 0), C(0, -.054, 0) }, new[] { .0150, .0135, .0078, .0046 }, FLMPINK, t => 1 - .1 * t, 9); m.Stick(new[] { C(0, -.046, 0), C(0, -l * .86, 0), C(0, -l, 0), C(0, -l - .004, 0) }, new[] { .0042, .0040, .0066, .0030 }, FLMLEG, t => 1, 7);
        }
        static void FlamingoShank(Sculpt m)
        {
            double l = Flamingos.LOWER; m.Stick(new[] { C(0, .003, 0), C(0, -.012, 0), C(0, -l * .5, 0), C(0, -l + .003, 0) }, new[] { .0052, .0044, .0038, .0044 }, FLMLEG, t => 1, 7);
            foreach (double a in new[] { -.52, 0, .52 }) m.Stick(new[] { C(0, -l + .004, 0), C(Math.Sin(a) * .017, -l + .0035, Math.Cos(a) * .017), C(Math.Sin(a) * .032, -l + .0015, Math.Cos(a) * .032) }, new[] { .0042, .0034, .0016 }, FLMLEG, t => 1.04, 5); Ball(m, 0, -l + .0022, .0135, .0115, .0016, .0135, Mix(FLMLEG, INK, .15));
        }
        // a row of feathers side by side: from `a` to `b`, turned from `ta` (0: straight back) to `tb`, so long, so wide
        static void Fan(Sculpt m, int n, double[] a, double[] b, double ta, double tb, Func<double, double> length, double wide, Func<double, double, double[]> paint)
        {
            for (int k = 0; k < n; k++) { double q = n == 1 ? 0 : k / (n - 1.0), w = ta + (tb - ta) * q, l = length(q); var o = Mix(a, b, q); var d = C(Math.Sin(w), 0, -Math.Cos(w)); Quill(m, new[] { o, Plus(o, d, l * .5), Plus(Plus(o, d, l), C(0, 1, 0), -.03 * l) }, C(-d[2], 0, d[0]), wide, u => paint(q, u)); }
        }
        // the right wing from the shoulder to the elbow, and from there on: black below, crimson and pink over it
        static void FlamingoWing(Sculpt m)
        {
            double l = Flamingos.ELBOW; Fan(m, 11, C(.004, 0, .004), C(l, 0, .004), 0, .10, q => .100 - .008 * q, .0098, (q, u) => Mix(q < .12 ? FLMPINK : INK, INKEDGE, .5 * u)); foreach (int s in new[] { 1, -1 }) { Fan(m, 11, C(.002, .0032 * s, .008), C(l, .0032 * s, .008), 0, .10, q => .062, .0098, (q, u) => Mix(FLMDEEP, C(.90, .22, .20), u)); Fan(m, 11, C(0, .0060 * s, .012), C(l, .0060 * s, .012), 0, .08, q => .038, .0094, (q, u) => Mix(FLMPINK, FLMPALE, u)); }
            m.Stick(new[] { C(-.012, 0, .006), C(.03, 0, .013), C(.08, 0, .015), C(l + .003, 0, .012) }, new[] { .0130, .0120, .0100, .0080 }, FLMPINK, t => 1, 9);
        }
        static void FlamingoHand(Sculpt m)
        {
            Fan(m, 12, C(.002, 0, .004), C(.060, 0, .006), .10, 1.46, q => .092 + .036 * Math.Sin(Math.PI * (.12 + .72 * q)), .0098, (q, u) => Mix(INK, INKEDGE, .5 * u)); foreach (int s in new[] { 1, -1 }) { Fan(m, 10, C(.002, .0030 * s, .008), C(.054, .0030 * s, .008), .10, 1.38, q => .056 - .010 * q, .0094, (q, u) => Mix(FLMDEEP, C(.90, .22, .20), u)); Fan(m, 9, C(0, .0055 * s, .011), C(.048, .0055 * s, .010), .08, 1.30, q => .034 - .008 * q, .0086, (q, u) => Mix(FLMPINK, FLMPALE, u)); }
            m.Stick(new[] { C(-.002, 0, .012), C(.030, 0, .012), C(.062, 0, .007) }, new[] { .0080, .0066, .0030 }, FLMPINK, t => 1, 8);
        }
    }
}
