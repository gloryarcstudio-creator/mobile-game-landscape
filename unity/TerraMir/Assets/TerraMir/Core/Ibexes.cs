// Step U947: the mountain goats of the rocks, the page's updateIbex (v61) that never came to this game (Core/Dweller). Two billies with great ringed horns, two nannies and two kids live where the rock rises in
// ledges: they graze, look out from an edge, walk along a ledge and leap to the next one, up or down two ledges at once: they crouch, the hind feet push off from where they stood, the fore feet reach for the place
// where they come down. Now and then the billies measure their strength: they rise on their hind legs, come down and their horns clash. The kids keep to their mothers. The models are this game's own.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Ibexes : Dweller
    {
        public static readonly string[] MADE = { "own_ibx_body", "own_ibx_billy", "own_ibx_nanny", "own_ibx_kid", "own_ibx_upfore", "own_ibx_lowfore", "own_ibx_uphind", "own_ibx_lowhind" };
        public const int N = 6, BILLIES = 2, KIDS = 4;                                                       // 0 and 1 are the billies, 2 and 3 the nannies, 4 and 5 their kids
        // the joints of the legs: how high over the feet, how far to the side, before and behind the middle; how long the parts are; a stride and how much of it a foot is on the ground
        public const double HIP = .176, UPPER = .090, LOWER = .099; const double SIDE = .034, FORE = .086, STRIDE = .21, STANCE = .60, STEP = STRIDE * STANCE / 2, APART = .60; public const double ROUND = 5;
        public static readonly double[] LARGE = { 1.22, 1.12, 1.0, .96, .60, .56 }, NECK = { 0, .046, .112 };
        static readonly double[][] TINTS = { new[] { .50, .46, .44 }, new[] { .60, .56, .52 }, new[] { 1.0, 1, 1 }, new[] { 1.10, 1.08, 1.04 }, new[] { 1.05, 1.0, .92 }, new[] { .92, .88, .82 } };
        static readonly double[] OFF = { 0, .5, .54, .04 };
        public enum Does { Stands, Grazes, Looks, Walks, Crouches, Leaps, Spars }
        public sealed class Goat
        {
            public int K, Cell; public Does Does; public double X, Z, A, T, Tx, Tz, Run, Go, Ph, Nod = .1, Turn, Dip, Lean, Y = -9;
            public double X0, Z0, Y0, Y1, E, Dur, Lift, Face, S; public int Blows;                       // its leap; the fight: how far, how many blows more
        }
        public readonly List<Goat> Herd = new List<Goat>(); public int Leaps, Ups, Fights, Clashes; double bleat = 5, fight; Berths room;
        public readonly Part Bodies, Billies, Nannies, Kids, UpFore, LowFore, UpHind, LowHind; readonly double[] body = new double[16], foot = new double[3];

        public Ibexes(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 948) : base(land, lands, sites, folk, seed, ROCK, 6, 14)
        {
            Bodies = NewTinted(MADE[0], N, true); Billies = NewPart(MADE[1], BILLIES, true); Nannies = NewPart(MADE[2], KIDS - BILLIES, true); Kids = NewPart(MADE[3], N - KIDS, true); UpFore = NewTinted(MADE[4], 2 * N, true); LowFore = NewTinted(MADE[5], 2 * N, true); UpHind = NewTinted(MADE[6], 2 * N, true); LowHind = NewTinted(MADE[7], 2 * N, true);
        }
        protected override void Gone() { Herd.Clear(); fight = 18 + Rand() * 14; }

        public Climbers Guests;                                                                              // who climbs the same rocks: their way is left free, and nobody leaps over them
        protected override bool Mine(int c) => land.Heights[c] >= 3 && High(c) && !(Guests != null && Guests.Theirs(c));                         // up on the rock, not on the beach under it
        // where the rock rises in ledges with room to stand on them
        protected override List<(double good, int cell)> Found()
        {
            var all = new List<(double good, int cell)>(); for (int c = 0; c < land.N; c++)
            {
                if (!Life(c)) continue; int i = c % land.W, j = c / land.W, n = 0, low = 99, high = 0; for (int y = j - 3; y <= j + 3; y++) for (int x = i - 3; x <= i + 3; x++) { if (!land.Inb(x, y)) continue; int o = land.Idx(x, y); if (!Life(o)) continue; n++; low = Math.Min(low, land.Heights[o]); high = Math.Max(high, land.Heights[o]); }
                if (n >= 16 && high - low >= 2) all.Add((n * .5 + 4 * Math.Min(4, high - low) + 4 * Sculpt.Dice(c, 948), c));
            }
            return all;
        }
        bool Taken(Goat me, int c) => Herd.Exists(o => o != me && o.Cell == c);
        // where in a cell it is most level
        void Spot(int c, out double x, out double z)
        {
            double best = 9; x = c % land.W + .5; z = c / land.W + .5; double x0 = x, z0 = z; for (int q = 0; q < 9; q++)
            {
                double px = x0 + (Rand() - .5) * .46, pz = z0 + (Rand() - .5) * .46, y = land.StandY(px, pz), off = 0; for (int k = 0; k < 4; k++) off = Math.Max(off, Math.Abs(land.StandY(px + (k == 0 ? .13 : k == 1 ? -.13 : 0), pz + (k == 2 ? .13 : k == 3 ? -.13 : 0)) - y));
                if (off < best - .01) { best = off; x = px; z = pz; }
            }
        }

        public override void Update(double dt, double t)
        {
            Hide(); bool on = Here(dt, 20, 44, .8); Fade += ((on ? 1 : 0) - Fade) * Math.Min(1, dt * .8); if (Fade < .02) { if (!on && Herd.Count > 0) Gone(); return; }
            if (Herd.Count == 0) { if (!on) return; Come(); if (Herd.Count == 0) return; }
            if (dt > 0 && (fight -= dt) <= 0) fight = Challenge() ? 34 + Rand() * 24 : 1.5;
            room ??= new Berths(land, N, .42, .17); foreach (var g in Herd) { Go(g, dt, t); Draw(g, dt, t); } room.Part(dt); if (Fade < .7) return; Tell("ibex1", "По уступам высоких скал скачут горные козлы");
            if ((bleat -= dt) <= 0) { bleat = 9 + Rand() * 13; var g = Herd[Math.Min(Herd.Count - 1, (int)(Rand() * Herd.Count))]; double up = g.K >= KIDS ? 1.4 : g.K < BILLIES ? .8 : 1; if (NearBy(g.X, g.Z, 13)) { Beep(560 * up, .32, .009, "sawtooth", 500 * up); Beep(540 * up, .2, .006, "sawtooth", 480 * up, .36); } }
        }
        void Come()
        {
            var near = new List<(double far, int cell)>(); int i = Home % land.W, j = Home / land.W; for (int y = j - 3; y <= j + 3; y++) for (int x = i - 3; x <= i + 3; x++) if (land.Inb(x, y) && Life(land.Idx(x, y))) near.Add((Hyp(x - i, y - j) + 1.5 * Rand(), land.Idx(x, y)));
            near.Sort((a, b) => a.far != b.far ? a.far.CompareTo(b.far) : a.cell.CompareTo(b.cell)); for (int k = 0; k < N && k < near.Count; k++) { int c = near[k].cell; Spot(c, out double x, out double z); Herd.Add(new Goat { K = k, Cell = c, X = x, Z = z, A = Rand() * 2 * Math.PI, T = Rand() * 3, Ph = Rand() * 2 * Math.PI }); }
        }

        // a place to go to: along the ledge, or a leap away. The billy goes first, the others keep within a few steps of him, a kid near its mother
        bool Next(Goat g)
        {
            int i = g.Cell % land.W, j = g.Cell / land.W; var lead = g.K >= KIDS ? Herd.Find(o => o.K == g.K - 2) : g.K > 0 ? Herd[0] : null; double most = g.K >= KIDS ? 2.3 : 3.5, now = lead == null ? 0 : Hyp(i - lead.Cell % land.W, j - lead.Cell / land.W); var all = new List<(double good, int cell, bool walk)>();
            for (int y = j - 2; y <= j + 2; y++) for (int x = i - 2; x <= i + 2; x++)
            {
                if (x == i && y == j || !land.Inb(x, y)) continue; int c = land.Idx(x, y), up = land.Heights[c] - land.Heights[g.Cell]; if (!Life(c) || Math.Abs(up) > 2 || Hyp(x + .5 - Hx, y + .5 - Hz) > ROUND || Taken(g, c)) continue;
                double far = lead == null ? 0 : Hyp(x - lead.Cell % land.W, y - lead.Cell / land.W); if (far > most && far >= now) continue; bool walk = up == 0 && Straight(g.X, g.Z, x + .5, y + .5) && Clear(g, x + .5, y + .5); if (!walk && (up == 0 && Hyp(x - i, y - j) < 1.5 || !Open(g, x + .5, y + .5))) continue;
                all.Add((up * .8 + (walk ? .6 : 1) + 2.4 * Rand() - (now > most ? far : 0), c, walk));
            }
            if (all.Count == 0) return false; var best = all[0]; foreach (var a in all) if (a.good > best.good) best = a; g.Cell = best.cell; Spot(best.cell, out g.Tx, out g.Tz);
            if (best.walk) { g.Does = Does.Walks; return true; } g.Does = Does.Crouches; g.T = .42; return true;
        }
        // nobody stands in its way; nor a tree or a house under its leap
        // where another goat is going it is as good as there already
        bool Bound(Goat g, Goat but, double x, double z, double near) { foreach (var o in Herd) if (o != g && o != but && (o.Does > Does.Looks && Hyp(x - o.Tx, z - o.Tz) < near || Hyp(x - o.X, z - o.Z) < near)) return true; return false; }
        bool Clear(Goat g, double x, double z) { if (Bound(g, null, x, z, .46)) return false; foreach (var o in Herd) if (o != g) { double dx = x - g.X, dz = z - g.Z, l = dx * dx + dz * dz, k = Math.Max(0, Math.Min(1, ((o.X - g.X) * dx + (o.Z - g.Z) * dz) / Math.Max(1e-9, l))); if (Hyp(g.X + dx * k - o.X, g.Z + dz * k - o.Z) < .34) return false; } return true; }
        bool Open(Goat g, double x, double z) { if (!Clear(g, x, z)) return false; for (int q = 1; q < 8; q++) { int c = CellAt(g.X + (x - g.X) * q / 8, g.Z + (z - g.Z) * q / 8); if (land.Bld[c] != 0 || land.Obj[c] == Flora.T_TREE || land.Rock[c] != 0 || land.BridgeAt[c] != 0 || Guests != null && Guests.Close(g.X + (x - g.X) * q / 8, g.Z + (z - g.Z) * q / 8, .9)) return false; } return true; }
        void Leap(Goat g)
        {
            g.Does = Does.Leaps; g.E = 0; g.X0 = g.X; g.Z0 = g.Z; g.Y0 = land.StandY(g.X, g.Z); g.Y1 = land.StandY(g.Tx, g.Tz); g.Dur = .46 + .10 * Hyp(g.Tx - g.X, g.Tz - g.Z) + .10 * Math.Abs(g.Y1 - g.Y0); g.Lift = .16 + .22 * Math.Abs(g.Y1 - g.Y0);
            // high enough for the edge under it
            for (int q = 1; q < 12; q++) { double e = q / 12.0, y = land.StandY(g.X + (g.Tx - g.X) * e, g.Z + (g.Tz - g.Z) * e) - (g.Y0 + (g.Y1 - g.Y0) * e); g.Lift = Math.Max(g.Lift, (y + .05) / (4 * e * (1 - e))); }
            Leaps++; if (g.Y1 > g.Y0 + .3) Ups++;
        }

        void Go(Goat g, double dt, double t)
        {
            g.Dip = Math.Max(0, g.Dip - dt * .16); double on = 0;
            if (g.Does == Does.Walks)
            {
                double dx = g.Tx - g.X, dz = g.Tz - g.Z, d = Hyp(dx, dz); if (d < .02) { g.Does = Does.Stands; g.T = .4 + Rand() * 2; }
                else { double da = Swing(Math.Atan2(dx, dz) - g.A); g.A += da * Math.Min(1, dt * 4.5); on = Math.Min(d, (g.K >= KIDS ? .42 : .34) * dt * Math.Max(0, Math.Min(1, 1.35 - 1.2 * Math.Abs(da)))); g.X += dx / d * on; g.Z += dz / d * on; }
            }
            else if (g.Does == Does.Crouches) { g.A += Swing(Math.Atan2(g.Tx - g.X, g.Tz - g.Z) - g.A) * Math.Min(1, dt * 9); if ((g.T -= dt) <= 0) Leap(g); }
            else if (g.Does == Does.Leaps)
            {
                g.E += dt / g.Dur; double e = Math.Min(1, g.E); g.X = g.X0 + (g.Tx - g.X0) * e; g.Z = g.Z0 + (g.Tz - g.Z0) * e; g.A += Swing(Math.Atan2(g.Tx - g.X0, g.Tz - g.Z0) - g.A) * Math.Min(1, dt * 12);
                if (e >= 1) { g.Does = Does.Stands; g.Dip = .040; g.T = .8 + Rand() * 3; if (g.K >= KIDS && Rand() < .4) g.T = .1; if (NearBy(g.X, g.Z, 14)) { Beep(180, .05, .01, "triangle", 120, .02); Beep(230, .04, .006, "triangle", 150, .07); } }
            }
            else if (g.Does == Does.Spars) Spar(g, dt);
            else if ((g.T -= dt) <= 0)
            {
                double r = Rand(); if (r < .30) { g.Does = Does.Grazes; g.T = 2.5 + Rand() * 4; } else if (r < .44) { g.Does = Does.Looks; g.T = 2 + Rand() * 3; } else if (!Next(g)) { g.Does = Does.Stands; g.T = 1; g.A += Math.PI * .3 * (Rand() - .5); }
            }
            g.Run += on; g.Go += ((on > 0 ? 1 : 0) - g.Go) * Math.Min(1, dt * 6);
        }

        // the billies: the second comes to the first along the ledge, and they stand face to face
        bool Challenge()
        {
            if (Herd.Count < 2) return true; Goat a = Herd[0], b = Herd[1]; if (a.Does > Does.Looks || b.Does > Does.Looks || land.Heights[a.Cell] != land.Heights[b.Cell]) return false; double d = Hyp(a.X - b.X, a.Z - b.Z); if (d > 2.6 || !Straight(b.X, b.Z, a.X, a.Z) || !Clear2(b, a)) return false;
            double bx = a.X + (b.X - a.X) / d * APART, bz = a.Z + (b.Z - a.Z) / d * APART; if (Bound(b, a, bx, bz, .5)) return false; a.S = b.S = -(d - APART) / .40 - .7; a.Does = b.Does = Does.Spars; a.Blows = b.Blows = 2 + (int)(Rand() * 2); a.Tx = a.X; a.Tz = a.Z; b.Tx = bx; b.Tz = bz; b.Cell = CellAt(bx, bz); Fights++; return true;
        }
        bool Clear2(Goat from, Goat to) { foreach (var o in Herd) if (o != from && o != to) { double dx = to.X - from.X, dz = to.Z - from.Z, k = Math.Max(0, Math.Min(1, ((o.X - from.X) * dx + (o.Z - from.Z) * dz) / (dx * dx + dz * dz))); if (Hyp(from.X + dx * k - o.X, from.Z + dz * k - o.Z) < .5) return false; } return true; }
        public const double RISE = .95, HIT = 1.22, ROUNDS = 2.1;                                         // a blow: up, down together, then a breath
        void Spar(Goat g, double dt)
        {
            var o = Herd[1 - g.K]; if (o.Does != Does.Spars) { g.Does = Does.Stands; g.T = 1; return; } g.A += Swing(Math.Atan2(o.X - g.X, o.Z - g.Z) - g.A) * Math.Min(1, dt * 5); double was = g.S; g.S += dt; double dx = g.Tx - g.X, dz = g.Tz - g.Z, d = Hyp(dx, dz), on = Math.Min(d, .40 * dt); if (d > 1e-6) { g.X += dx / d * on; g.Z += dz / d * on; g.Run += on; g.Go = 1; }
            if (was < HIT && g.S >= HIT && g.K == 0) { Clashes++; if (NearBy(g.X, g.Z, 16)) { Beep(760, .05, .030, "square", 520); Beep(1240, .04, .016, "triangle", 900); Beep(310, .07, .014, "triangle", 200); } }
            if (g.S >= ROUNDS) { g.S = 0; if (--g.Blows <= 0) { g.Does = Does.Stands; g.T = 1 + Rand() * 2; g.S = 0; } }
        }

        static void Tread(double c, out double z, out double up) { c -= Math.Floor(c); if (c < STANCE) { z = STEP * (1 - 2 * c / STANCE); up = 0; return; } double u = (c - STANCE) / (1 - STANCE); z = STEP * (2 * u * u * (3 - 2 * u) - 1); up = .030 * Math.Sin(Math.PI * u); }
        static double Soft(double a, double b, double x) { double t = Math.Max(0, Math.Min(1, (x - a) / (b - a))); return t * t * (3 - 2 * t); }
        // the angles of a leg whose foot stands z before its hip and y below it; the knee of a fore leg goes forward, the hock of a hind leg back
        public static void Bend(double y, double z, bool hind, out double upper, out double lower)
        {
            double d = Math.Min(UPPER + LOWER - .0005, Math.Max(LOWER - UPPER + .002, Hyp(y, z))), on = Math.Atan2(z, y), s = hind ? -1 : 1; upper = on + s * Math.Acos(Math.Max(-1, Math.Min(1, (UPPER * UPPER + d * d - LOWER * LOWER) / (2 * UPPER * d))));
            lower = on - s * Math.Acos(Math.Max(-1, Math.Min(1, (LOWER * LOWER + d * d - UPPER * UPPER) / (2 * LOWER * d))));
        }

        void Draw(Goat g, double dt, double t)
        {
            double size = LARGE[g.K] * Fade, cs = Math.Cos(g.A), sn = Math.Sin(g.A), e = g.Does == Does.Leaps ? Math.Max(0, Math.Min(1, g.E)) : 0; bool air = g.Does == Does.Leaps; double gx = g.X, gz = g.Z; room.At(g.K, ref gx, ref gz, g.A, !air, g.Go > .3, LARGE[g.K]); double ox = gx - g.X, oz = gz - g.Z; double Ground(double x, double z) => land.StandY(x, z);
            double front = Ground(gx + sn * FORE * size, gz + cs * FORE * size), back = Ground(gx - sn * FORE * size, gz - cs * FORE * size), rear = 0, push = 0;
            if (g.Does == Does.Spars && g.S > 0) { rear = Soft(0, RISE * .75, g.S) * (1 - Soft(RISE, HIT, g.S)); push = .075 * Soft(RISE, HIT, g.S) * (1 - Soft(HIT + .10, ROUNDS - .25, g.S)); }
            double lean = air ? (g.Y1 - g.Y0 > .1 ? -.55 : g.Y1 - g.Y0 < -.1 ? .30 : -.05) * Math.Sin(Math.PI * Math.Min(1, e * 1.1)) - .20 * Math.Cos(Math.PI * e) : Math.Max(-.45, Math.Min(.45, Math.Atan2(back - front, 2 * FORE * size))) * .8 - .92 * rear + (g.Does == Does.Crouches ? -.12 : g.Does == Does.Grazes ? .10 : 0); g.Lean += (lean - g.Lean) * Math.Min(1, dt * (air ? 16 : rear > 0 ? 14 : 8)); lean = g.Lean;
            double low = air ? g.Y0 + (g.Y1 - g.Y0) * e + g.Lift * 4 * e * (1 - e) : Math.Min((front + back) / 2, Ground(gx, gz) + .02), crouch = g.Does == Does.Crouches ? .050 * Soft(.42, .12, g.T) : 0; g.Y = g.Y < -8 || air ? low : g.Y + (low - g.Y) * Math.Min(1, dt * 12);
            // when it rears its hind feet stay where they are
            double breath = .0015 * Math.Sin(t * 1.9 + g.Ph), slip = rear > 0 ? (-FORE + FORE * Math.Cos(lean)) * size : 0, x0 = gx + sn * (slip + push), z0 = gz + cs * (slip + push), up = rear > 0 ? -Math.Sin(lean) * FORE * Soft(0, .3, rear) : 0; double wx = TerraMath.Wdx(gx, gz), wz = TerraMath.Wdz(gx, gz);
            M4.Yxz(x0 + wx, g.Y + (HIP - .004 + up + breath - g.Dip - crouch + .006 * Math.Abs(Math.Sin(2 * Math.PI * g.Run / (STRIDE * LARGE[g.K]))) * g.Go) * size, z0 + wz, lean, g.A, 0, size, body); Array.Copy(body, Bodies.In(TINTS[g.K]).Next(), 16);

            // the head keeps level whatever the body does; it grazes, looks about, tucks its chin in for a blow
            bool fights = g.Does == Does.Spars; double nod = g.Does == Does.Grazes ? 1.50 + .10 * Math.Sin(t * 5 + g.Ph) : fights ? .25 + .55 * rear + .75 * Soft(RISE - .15, HIT, g.S) * (1 - Soft(HIT + .1, ROUNDS - .3, g.S)) : g.Does == Does.Crouches ? -.10 : air ? .10 : g.Go * .06 * Math.Sin(4 * Math.PI * g.Run / STRIDE); g.Nod += (nod - g.Nod) * Math.Min(1, dt * (fights ? 12 : 4));
            double turn = g.Does == Does.Looks ? .95 * Math.Sin(t * .7 + g.Ph) : g.Does == Does.Stands ? .35 * Math.Sin(t * .5 + g.Ph) : 0; g.Turn += (turn - g.Turn) * Math.Min(1, dt * 4); (g.K < BILLIES ? Billies : g.K < KIDS ? Nannies : Kids).Put(body, M4.T(NECK[0], NECK[1], NECK[2]), M4.RX(-lean * (.85 - .55 * rear)), M4.RY(g.Turn), M4.RX(g.Nod));

            for (int l = 0; l < 4; l++)
            {
                bool hind = l > 1; double s = l % 2 == 0 ? -1 : 1, jz = hind ? -FORE : FORE; Tread(g.Run / (STRIDE * LARGE[g.K]) + OFF[l], out double fz, out double lift); fz *= g.Go; lift *= g.Go; double ty, tz;
                if (!air) { On(gx, gz, s, jz + fz, lift, wx, wz, size, sn, cs); Local(s, jz, size, out ty, out tz); if (!hind && rear > 0) { ty += (.105 - ty) * rear; tz += (.052 - tz) * rear; } }
                else if (!hind) { On(g.X0 + ox, g.Z0 + oz, s, jz, 0, wx, wz, size, sn, cs); Local(s, jz, size, out double ay, out double az); On(g.Tx, g.Tz, s, jz, 0, wx, wz, size, sn, cs); Local(s, jz, size, out double by, out double bz); double a = Soft(.16, .02, e), b = Soft(.80, .97, e), reach = Soft(.35, .75, e), py = .092 + .068 * reach, pz = .050 + .020 * reach; ty = py * (1 - a - b) + ay * a + by * b; tz = pz * (1 - a - b) + az * a + bz * b; }
                else { On(g.X0 + ox, g.Z0 + oz, s, jz, 0, wx, wz, size, sn, cs); Local(s, jz, size, out double ay, out double az); On(g.Tx, g.Tz, s, jz, 0, wx, wz, size, sn, cs); Local(s, jz, size, out double by, out double bz); double a = Soft(.24, .08, e), b = Soft(.86, 1, e), tuck = Soft(.35, .80, e), py = .160 - .050 * tuck, pz = -.088 + .100 * tuck; ty = py * (1 - a - b) + ay * a + by * b; tz = pz * (1 - a - b) + az * a + bz * b; }
                Bend(ty, tz, hind, out double u, out double v); var c = TINTS[g.K]; double y1 = -UPPER * Math.Cos(u), z1 = UPPER * Math.Sin(u); (hind ? UpHind : UpFore).In(c).Put(body, M4.T(SIDE * s, 0, jz), M4.RX(-u)); (hind ? LowHind : LowFore).In(c).Put(body, M4.T(SIDE * s, y1, jz + z1), M4.RX(-v));
            }
        }
        // where a foot stands in the world, and where that is from its hip, seen by the body
        void On(double x, double z, double s, double fz, double lift, double wx, double wz, double size, double sn, double cs) { double gx = x + (cs * SIDE * s + sn * fz) * size, gz = z + (-sn * SIDE * s + cs * fz) * size; foot[0] = gx + wx; foot[1] = land.StandY(gx, gz) + lift * size; foot[2] = gz + wz; }
        void Local(double s, double jz, double size, out double down, out double fore)
        {
            double dx = foot[0] - (body[0] * SIDE * s + body[8] * jz + body[12]), dy = foot[1] - (body[1] * SIDE * s + body[9] * jz + body[13]), dz = foot[2] - (body[2] * SIDE * s + body[10] * jz + body[14]), q = 1 / (size * size); down = -(dx * body[4] + dy * body[5] + dz * body[6]) * q; fore = (dx * body[8] + dy * body[9] + dz * body[10]) * q;
        }
    }

    public static partial class Herds
    {
        static readonly double[] IBXCOAT = { .43, .295, .175 }, IBXPALE = { .74, .62, .46 }, IBXDARK = { .135, .085, .052 }, IBXBILLY = { .215, .136, .077 }, IBXHORN = { .200, .150, .105 };
        // step U1169: body, head and legs each of one skin (Core/Flesh): the legs come out of the shoulders and the hams, the face is broad and straight with lips and nostrils, the hoofs are cloven. The joints and the horns stay
        internal static Func<double, double, double, double> IbexField()
        {
            var trunk = Along(new[,] { { -.130, .038, .024, .026, .030 }, { -.108, .036, .043, .041, .045 }, { -.070, .032, .052, .044, .051 }, { -.010, .030, .055, .044, .056 }, { .050, .032, .054, .047, .060 }, { .090, .038, .048, .050, .064 }, { .118, .044, .037, .042, .056 } });
            Sinew haunch = new Sinew(.0250, .0380, -.0900, .0390, .0340, -.0060, -.0860, .0265), blade = new Sinew(.0250, .0400, .0800, .0350, .0340, -.0080, .0860, .0205), root = new Sinew(0, .0400, .0880, .0500, 0, .0520, .1200, .0440);
            return (x, y, z) => { x = Math.Abs(x); double d = Melted(trunk(x, y, z), (z < 0 ? haunch : blade).Far(x, y, z), .022); return z < 0 ? d : Melted(d, root.Far(x, y, z), .020); };
        }
        internal static Func<double, double, double, double> IbexHeadField()
        {
            var neck = Sinews(C2(0, -.0190, -.0200, .0320), C2(0, .0000, -.0040, .0410), C2(0, .0420, .0260, .0345), C2(0, .0820, .0460, .0285), C2(0, .1080, .0570, .0245));
            Sinew skull = new Sinew(0, .1190, .0520, .0235, 0, .1120, .0800, .0258), face = new Sinew(0, .1070, .0860, .0236, 0, .0760, .1270, .0168), jowl = new Sinew(.0095, .1000, .0620, .0180, .0070, .0820, .0980, .0150), jaw = new Sinew(0, .0860, .0920, .0140, 0, .0615, .1340, .0108), muzzle = new Sinew(0, .0670, .1370, .0145, .0050, .0625, .1440, .0136), chin = new Sinew(0, .0535, .1330, .0100, 0, .0515, .1405, .0094), brow = new Sinew(.0205, .1250, .0700, .0098, .0230, .1190, .0860, .0080), stub = new Sinew(.0110, .1270, .0600, .0120, .0110, .1370, .0610, .0112);
            return (x, y, z) => { x = Math.Abs(x); double d = Far(neck, x, y, z, .010); if (y < .028) return d; double h = Melted(Melted(skull.Far(x, y, z), face.Far(x, y, z), .012), Melted(jowl.Far(x, y, z), jaw.Far(x, y, z), .014), .014); h = Melted(h, muzzle.Far(x, y, z), .012); h = Melted(h, chin.Far(x, y, z), .007); return Melted(d, Melted(h, Math.Min(brow.Far(x, y, z), stub.Far(x, y, z)), .009), .018); };
        }
        static void IbexThigh(Sculpt m, Sinew[] bone, double wide) => Flesh(m, (x, y, z) => Far(bone, x, y, z, .004), C(-wide, -.104, -wide), C(wide, .078, wide), .0074, (p, n) => Mix(IBXCOAT, IBXPALE, .14 * Dusty(p)), (p, n) => .88 + .12 * Ease(-.08, .01, p[1]));
        // the body, its joints at the height of the origin
        static void IbexBody(Sculpt m)
        {
            var field = IbexField(); double[] Coat(double[] p, double[] n)
            {
                double high = (p[1] - .034) / .055, s = n[1]; var c = Mix(Mix(IBXCOAT, IBXPALE, .16 * Dusty(p)), IBXDARK, .75 * Ease(.012, .005, Math.Abs(p[0])) * Ease(.3, .8, s)); c = Mix(c, IBXDARK, .55 * Math.Exp(-Math.Pow((high + .42) / .20, 2)) * Ease(-.110, -.070, p[2]) * Ease(.120, .085, p[2])); return Mix(Mix(c, IBXPALE, .9 * Ease(.55, .85, -s) * Ease(.040, .020, Math.Abs(p[0]))), IBXPALE, .7 * Ease(-.118, -.134, p[2]) * Ease(.6, 0, s));
            }
            Flesh(m, field, C(-.076, -.050, -.162), C(.076, .108, .184), .0102, Coat, (p, n) => Open(field, p, n, .026, .74));
            Shag(m, field, -.080, .030, .110, .036, -1.45, -.95, 40, .026, .0060, p => Coat(p, Slope(field, p)), 9813, .35, .20);
            m.Stick(new[] { C(0, .066, -.134), C(0, .074, -.152), C(0, .062, -.166) }, new[] { .0090, .0095, .0030 }, IBXDARK, t => 1, 7);
        }
        // neck, head and horns, turning about the withers; long: of the horns, 0 the kid's buds
        static void IbexHead(Sculpt m, double[] coat, double horns, bool beard)
        {
            var field = IbexHeadField(); double[] Coat(double[] p, double[] n)
            {
                double head = Ease(.100, .114, p[1] + .8 * Math.Max(0, p[2] - .06)); var c = Mix(Mix(coat, IBXPALE, .12 * Dusty(p)), IBXDARK, .50 * Ease(.55, .95, head > .5 ? n[1] : -n[2]) * Ease(.020, .010, Math.Abs(p[0]))); c = Mix(c, IBXPALE, .70 * head * Ease(.35, .85, -n[1])); return Mix(c, C(.52, .42, .33), .80 * Ease(.128, .142, p[2] - .3 * (p[1] - .066)));
            }
            Flesh(m, field, C(-.050, -.070, -.066), C(.050, .158, .164), .0080, Coat, (p, n) => Open(field, p, n, .016, .76)); double[] Tone(double[] p) => Coat(p, Slope(field, p));
            for (int k = 0; k < (beard ? 78 : 46); k++) { double t = (k * .7548777 + .3) % 1, w = k * 2.39996, y = -.010 + .096 * t; var g = C(Math.Cos(w), 0, Math.Sin(w)); var p = Skin(field, C(0, y, -.006 + .56 * Math.Max(0, y)), g); if (Math.Abs(field(p[0], p[1], p[2])) > .002) continue; g = Slope(field, p); Lock(m, Plus(p, g, -.0020), Sculpt.Unit(C(g[0] * .30, -1, g[2] * .30 - .10)), g, (beard ? .030 : .020) * (.8 + .4 * Sculpt.Dice(k, 9821)), .0056, Tone(p), .84 + .3 * Sculpt.Dice(k, 9822), .06); }
            Peepers(m, field, C(.0205, .1125, .0820), C(1, .12, .34), .0066, C(.58, .34, .070), .92, Mix(IBXDARK, coat, .3), .42); Dish(m, C(.0205, .1230, .0500), C(1, .10, -.35), C(.1, .15, 1), .0460, .0130, .0055, coat, C(.70, .52, .42)); Lips(m, field, .0565, .1400, .026, .003, .0060, .0011, C(.055, .042, .034));
            foreach (int s in new[] { -1, 1 }) { var from = new double[6][]; var way = new double[6][]; var wide = new double[6]; for (int k = 0; k < 6; k++) { double t = k / 5.0; from[k] = C(0, .0690 - .005 * t, .1380 + .004 * t); way[k] = C(s * (.86 - .40 * t), .36 - .36 * t * t, .62 + .3 * t); wide[k] = .0021 * Math.Sin(Math.PI * (.12 + .80 * t)); } Ribbon(m, field, from, way, wide, INK, .0006); }
            foreach (int s in new[] { -1, 1 })
            {
                if (horns <= 0) { m.Stick(new[] { C(.0105 * s, .1330, .0600), C(.0125 * s, .1480, .0560), C(.0135 * s, .1580, .0500) }, new[] { .0050, .0040, .0012 }, IBXHORN, t => 1, 7); continue; }
                // up and back in a great bow, with a knob at the front for every year
                double[] H(double q) { double a = .30 + 2.25 * q, r = .118 * horns; return C((.0110 + .040 * horns * q) * s, .1310 + r * (Math.Sin(a) - Math.Sin(.30)) * 1.02 + .030 * horns * q, .0640 + r * (Math.Cos(a) - Math.Cos(.30))); }
                const int L = 12; var at = new double[L + 1][]; var wide = new double[L + 1]; for (int k = 0; k <= L; k++) { double q = k / (double)L; at[k] = H(q); wide[k] = (.0040 + .0100 * horns) * (1 - Math.Pow(q, 1.7) * .92); } m.Stick(at, wide, IBXHORN, t => .85 + .4 * t, 10);
                if (horns > .6) for (int k = 0; k < 11; k++) { double q = .04 + .068 * k; var p = H(q); var d = Sculpt.Unit(Sculpt.Less(H(q + .03), H(q - .03))); double r = (.0040 + .0100 * horns) * (1 - Math.Pow(q, 1.7) * .92); var g = C(0, d[2] < 0 ? -d[2] : d[2], d[1]); m.Stick(new[] { Plus(Plus(p, g, r * .72), C(1, 0, 0), -r * .85), Plus(p, g, r * 1.10), Plus(Plus(p, g, r * .72), C(1, 0, 0), r * .85) }, new[] { r * .20, r * .34, r * .20 }, Lit(IBXHORN, 1.35), t => 1, 6); }
            }
            if (beard) for (int k = 0; k < 16; k++) { double w = k * 2.4; var g = C(Math.Cos(w), 0, Math.Sin(w)); Lock(m, C(g[0] * .006, .062, .110 + g[2] * .010), Sculpt.Unit(C(g[0] * .12, -1, -.22)), g, .046 + .016 * Sculpt.Dice(k, 9831), .0056, IBXDARK, .9 + .3 * Sculpt.Dice(k, 9832), 0, true); }
        }
        static void IbexBilly(Sculpt m) => IbexHead(m, IBXBILLY, 1.12, true);
        static void IbexNanny(Sculpt m) => IbexHead(m, IBXCOAT, .42, false);
        static void IbexKid(Sculpt m) => IbexHead(m, Mix(IBXCOAT, IBXPALE, .15), 0, false);
        static double[] IbexShank(double y) => Mix(IBXCOAT, IBXDARK, .75 * Ease(-.01, -.05, y));
        static void IbexUpFore(Sculpt m) => IbexThigh(m, Sinews(C2(0, .040, -.004, .0190), C2(0, .014, 0, .0235), C2(0, -.030, .002, .0180), C2(0, -.060, .002, .0130), C2(0, -.086, 0, .0112)), .032);
        static void IbexUpHind(Sculpt m) => IbexThigh(m, Sinews(C2(0, .040, .006, .0240), C2(0, .010, .004, .0310), C2(0, -.026, .005, .0250), C2(0, -.060, .003, .0160), C2(0, -.086, 0, .0122)), .042);
        static void IbexLowFore(Sculpt m) => Stride(m, new[,] { { .008, 0, .0098 }, { -.004, .001, .0112 }, { -.020, 0, .0092 }, { -.045, 0, .0078 }, { -.068, 0, .0080 }, { -.076, .001, .0094 }, { -.099, .004, .0100 } }, IbexShank, INK, true, .56);
        static void IbexLowHind(Sculpt m) => Stride(m, new[,] { { .010, -.002, .0094 }, { .000, -.003, .0110 }, { -.018, -.001, .0094 }, { -.045, 0, .0080 }, { -.068, 0, .0080 }, { -.076, .001, .0094 }, { -.099, .004, .0100 } }, IbexShank, INK, true, .56);
    }
}
