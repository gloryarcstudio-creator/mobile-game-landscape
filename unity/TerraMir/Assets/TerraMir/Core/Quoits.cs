// Step U1250: the yard for rings as those who play there see it (Core/Ringlife): three posts on painted stands, a throwing line, five rings for each of the two who throw by turns. Where everybody stands and how one gets there, how a
// thrown ring flies, drops over a post, knocks against it or lies down on the sand. In the model's own frame, as it is built: x to the right, z to the front, from the middle of the building.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Ringyard
    {
        public const string KIND = "ringyard"; public const double DECK = .080, FLOOR = .119, LINE = .235, TOP = .562, KNOB = .029, SHAFT = .0225, STAND = .241, STANDR = .108, SIDE = .525, BACK = .545;      // the boards, the sand; the throwing line; a post: its knob, how thick both are, the stand under it; how far to the sides and to the back a ring may roll
        // the posts: where they stand, what a ring on them counts, from where the rings lie on them (a small one lies on the middle one for good)
        public static readonly double[][] POSTS = { new[] { .0, -.10 }, new[] { -.36, -.34 }, new[] { .36, -.34 } }; public static readonly int[] COUNTS = { 1, 2, 2 }; public static double Foot(int post) => post == 0 ? .286 : STAND;
        // those who throw: on the left, on the right; where their rings lie; then the places of those who look on: behind the sand, where the children stand too, and beside it
        public const int THROWERS = 2, KIDS = 3; public static readonly double[][] PLACES = { new[] { -.30, .470 }, new[] { .215, .470 }, new[] { -.14, -.715 }, new[] { .14, -.715 }, new[] { .42, -.715 }, new[] { -.42, -.715 }, new[] { -.755, -.36 }, new[] { .755, -.36 }, new[] { .755, .40 }, new[] { -.755, .30 } }; public static readonly int SEATS = PLACES.Length;
        public static readonly double[][] PILES = { new[] { -.155, .475, .2240 }, new[] { .425, .435, .232 } };
        public static double Facing(int k) { var p = PLACES[k]; return k < THROWERS ? Math.PI : Math.Atan2(0 - p[0], (k < 6 ? .25 : -.05) - p[1]); }
        // where one comes up on the boards: from the front, from the left, from the right, from behind
        public static readonly double[][] GATES = { new[] { .250, 1.120 }, new[] { -1.120, .0 }, new[] { 1.120, .0 }, new[] { .0, -1.120 } };
        // (a fence runs along both sides of the sand: one comes to it from the front and from behind; tubs with flowers stand at the corners in front)
        const int G = 4, N0 = 29; static readonly double[][] P = Points(); static double[][] Points()
        {
            var L = new List<double[]>(GATES) { new[] { .250, .745 }, new[] { .190, .585 }, new[] { -.170, .550 }, new[] { -.755, .0 }, new[] { .755, .0 }, new[] { -.755, -.775 }, new[] { .755, -.775 }, new[] { -.530, .0 }, new[] { -.530, .250 }, new[] { .530, .0 }, new[] { .530, .288 }, new[] { .330, .290 }, new[] { -.030, .545 }, new[] { .0, -.775 }, new[] { -.14, -.775 }, new[] { .14, -.775 }, new[] { .42, -.775 }, new[] { -.42, -.775 }, new[] { -.755, -.36 }, new[] { .755, -.36 }, new[] { -.420, .560 }, new[] { -.530, .420 }, new[] { -.530, -.600 }, new[] { .530, -.600 }, new[] { .060, .380 } }; L.AddRange(PLACES); return L.ToArray();
        }
        static readonly int[,] JOINED = { { 0, 4 }, { 4, 5 }, { 5, N0 + 1 }, { 6, N0 }, { 1, 7 }, { 2, 8 }, { 3, 17 }, { 7, 22 }, { 22, 9 }, { 8, 23 }, { 23, 10 }, { 6, 24 }, { 24, 25 }, { 25, N0 }, { 25, 12 }, { 12, 11 }, { 11, 26 }, { 26, 21 }, { 20, 27 }, { 27, 13 }, { 13, 14 }, { 14, 15 }, { 15, N0 + 1 }, { 8, N0 + 8 }, { 5, 16 }, { 16, 6 }, { 16, 28 }, { 28, 15 }, { 7, N0 + 9 }, { 9, 21 }, { 21, 18 }, { 18, 17 }, { 17, 19 }, { 19, 20 }, { 20, 10 }, { 18, N0 + 2 }, { 19, N0 + 3 }, { 20, N0 + 4 }, { 21, N0 + 5 }, { 22, N0 + 6 }, { 23, N0 + 7 } };
        // the shortest way from a gate to a place, and how long it is
        public static double[][] Way(int gate, int place, out double far)
        {
            int n = P.Length, to = N0 + place; var d = new double[n]; var from = new int[n]; var done = new bool[n]; for (int k = 0; k < n; k++) { d[k] = 1e9; from[k] = -1; } d[gate] = 0; for (; ; )
            {
                int at = -1; for (int k = 0; k < n; k++) if (!done[k] && d[k] < 1e9 && (at < 0 || d[k] < d[at])) at = k; if (at < 0 || at == to) break; done[at] = true; if (at < G && at != gate) continue;      // not down and up again
                for (int k = 0; k < JOINED.GetLength(0); k++) { int a = JOINED[k, 0], b = JOINED[k, 1]; if (a != at && b != at) continue; int q = a == at ? b : a; double l = d[at] + Quoit.Hyp(P[a][0] - P[b][0], P[a][1] - P[b][1]); if (l < d[q]) { d[q] = l; from[q] = at; } }
            }
            far = d[to]; var L = new List<double[]>(); for (int k = to; k >= 0; k = from[k]) L.Insert(0, P[k]); return L.ToArray();
        }
        static double Soft(double a, double b, double v) { double k = Math.Max(0, Math.Min(1, (v - a) / (b - a))); return k * k * (3 - 2 * k); }
        // how high the floor is there
        public static double Lift(double u, double v) { double au = Math.Abs(u), av = Math.Abs(v), far = Math.Max(au, av), deck = DECK * (1 - Soft(.84, 1.0, far)); return deck + (FLOOR - DECK) * (1 - Soft(-.030, .030, Math.Max(au - .685, av - .660))) * (far < .84 ? 1 : 0); }
        // round the posts to gather the rings: for who stands on the left, on the right; at which post one is there (−1: none)
        public static readonly (double u, double v, int post)[][] ROUND =
        {
            new[] { (-.50, .360, -1), (-.530, .235, -1), (-.530, .020, -1), (-.370, -.140, 1), (-.110, .090, 0), (.170, .060, -1), (.365, -.140, 2), (.530, .020, -1), (.530, .288, -1), (.330, .290, -1), (.060, .380, -1), (-.030, .545, -1), (-.170, .550, -1) },
            new[] { (.330, .290, -1), (.530, .288, -1), (.530, .020, -1), (.365, -.140, 2), (.170, .060, -1), (-.110, .090, 0), (-.370, -.140, 1), (-.530, .020, -1), (-.530, .235, -1), (-.50, .360, -1), (-.170, .550, -1), (.100, .560, -1) }
        };
    }

    // one ring of rope
    public sealed class Quoit
    {
        public const double R = .090, THICK = .0125, PULL = 3.2, FLIES = .86, CLEAN = R - Ringyard.KNOB - THICK + .002, SWAYS = CLEAN + .024, NEAR = R + THICK + Ringyard.SHAFT;      // its size; how it falls, how long it is under way to the height of the posts; so near to a post its middle must be to drop over it: cleanly, by a hair
        // pile, hand, fly, over (it runs down a post), post (it lies there), sand
        public string St = "pile"; public readonly int Whose, Nth; public double X, Y, Z, VX, VY, VZ, Lean, Way, Turn, Spin, T, Calm; public int Post = -1, Hit; double lean1;      // Lean, Way: how far it leans, which side of it is up; Hit: 1 a post, 2 a stand, 3 the sand, just now
        public Quoit(int whose, int nth) { Whose = whose; Nth = nth; Way = nth * 2.1; Turn = nth * 1.3; }
        public static double Hyp(double a, double b) => Math.Sqrt(a * a + b * b);
        public bool Moves => St is "fly" or "over"; public int Counts => St == "post" ? Ringyard.COUNTS[Post] : 0;

        // thrown so that its middle comes down to the height of the posts at x, z
        public void Throw(double x, double z) { double t = FLIES; VX = (x - X) / t; VZ = (z - Z) / t; VY = (Ringyard.TOP - Y) / t + PULL * t / 2; Spin = (X > 0 ? -1 : 1) * 7.5; St = "fly"; T = 0; Calm = 0; Post = -1; lean1 = 0; Way = Math.Atan2(VX, VZ); }
        // where it will be after so long
        public static double[] Along(double[] from, double x, double z, double t) { double f = FLIES; return new[] { from[0] + (x - from[0]) * t / f, from[1] + ((Ringyard.TOP - from[1]) / f + PULL * f / 2) * t - PULL * t * t / 2, from[2] + (z - from[2]) * t / f }; }

        public void Update(double dt, List<Quoit> all) { Hit = 0; if (!Moves) return; for (double left = dt; left > 1e-9 && Moves;) { double s = Math.Min(left, 1 / 240.0); left -= s; Step(s, all); } }
        // the rings that lie on that post
        static int Lying(List<Quoit> all, int post) { int n = 0; foreach (var q in all) if (q.St == "post" && q.Post == post) n++; return n; }
        // the sand, or a ring that lies there already
        double Ground(List<Quoit> all) { double y = Ringyard.FLOOR + THICK * .8; foreach (var q in all) if (q != this && q.St == "sand" && Hyp(q.X - X, q.Z - Z) < 2 * R) y = Math.Max(y, q.Y + 2 * THICK * .9); return y; }
        void Knock(int what) { if (Hit == 0 || what < Hit) Hit = what; }
        void Step(double dt, List<Quoit> all)
        {
            T += dt; double was = Y; VY -= PULL * dt; X += VX * dt; Y += VY * dt; Z += VZ * dt; Turn += Spin * dt;
            if (St == "over")
            {
                var p = Ringyard.POSTS[Post]; double ex = X - p[0], ez = Z - p[1], e = Hyp(ex, ez), most = Y > Ringyard.TOP - .03 ? Math.Max(CLEAN, e - dt * .3) : R - THICK - Ringyard.SHAFT; if (e > most) { double nx = ex / e, nz = ez / e, v = VX * nx + VZ * nz; if (v > 0) { VX -= 1.35 * v * nx; VZ -= 1.35 * v * nz; lean1 = Math.Min(.5, lean1 + v * .25); } X = p[0] + nx * most; Z = p[1] + nz * most; }
                double foot = Ringyard.Foot(Post) + THICK + Lying(all, Post) * 2 * THICK * .96; double rub = Math.Exp(-2.2 * dt); VX *= rub; VZ *= rub; Spin *= Math.Exp(-1.6 * dt); double wob = lean1 * Math.Exp(-2.5 * Calm); Lean = wob * Math.Abs(Math.Cos(T * 19)); Way += 9 * dt * wob; if (Y <= foot) { Y = foot; if (VY < -.25) { Knock(2); lean1 = Math.Min(lean1 + .06, .4); } VY = VY < -.25 ? -.22 * VY : 0; Calm += dt; double still = Math.Exp(-7 * dt); VX *= still; VZ *= still; Spin *= still; if (Calm > .8) { St = "post"; Lean = 0; VX = VZ = VY = Spin = 0; } } else if (Calm > 0) Calm += dt; return;
            }
            // over a post, against it
            for (int k = 0; k < Ringyard.POSTS.Length; k++)
            {
                var p = Ringyard.POSTS[k]; double ex = X - p[0], ez = Z - p[1], e = Hyp(ex, ez); if (e > .30) continue; double nx = e > 1e-6 ? ex / e : 1, nz = e > 1e-6 ? ez / e : 0, v = VX * nx + VZ * nz;
                if (was > Ringyard.TOP && Y <= Ringyard.TOP && e < NEAR + .004)
                {
                    if (e < CLEAN || e < SWAYS && v < 0) { St = "over"; Post = k; lean1 = e < CLEAN ? .10 : .42; Calm = 0; if (e >= CLEAN) Knock(1); double slow = e < CLEAN ? .45 : .7; VX *= slow; VZ *= slow; VY = Math.Max(VY, -.9); Way = Math.Atan2(-nx, -nz); return; }
                    // it knocks against the knob and springs off
                    Knock(1); double off = .34 + .25 * Math.Abs(v); VX = VX * .25 + nx * off; VZ = VZ * .25 + nz * off; VY = .30; Y = Ringyard.TOP + .001; lean1 = .5; Way = Math.Atan2(-nx, -nz); Spin *= .6; return;
                }
                if (Y < Ringyard.TOP && e < NEAR) { X = p[0] + nx * NEAR; Z = p[1] + nz * NEAR; if (v < 0) { if (v < -.12) Knock(1); VX -= 1.4 * v * nx; VZ -= 1.4 * v * nz; lean1 = Math.Max(lean1, .3); Way = Math.Atan2(-nx, -nz); } }
                double rim = Ringyard.STANDR + R + THICK; if (Y < Ringyard.STAND + THICK && e < rim) { if (was >= Ringyard.STAND + THICK - .001) { if (VY < -.3) Knock(2); Y = Ringyard.STAND + THICK; VY = 0; } double push = Math.Max(.42, VX * nx + VZ * nz), old = VX * nx + VZ * nz; VX += (push - old) * nx; VZ += (push - old) * nz; lean1 = Math.Max(lean1, .25); if (e < rim - .03) Y = Math.Max(Y, Ringyard.STAND + THICK); }
            }
            if (Math.Abs(X) > Ringyard.SIDE) { X = Math.Sign(X) * Ringyard.SIDE; if (VX * X > 0) { if (Math.Abs(VX) > .2) Knock(1); VX *= -.35; } } if (Z < -Ringyard.BACK) { Z = -Ringyard.BACK; if (VZ < 0) VZ *= -.2; } if (Z > .30 && VZ > 0) VZ *= Math.Exp(-9 * dt);
            double floor = Ground(all); Lean = Calm > 0 ? lean1 * Math.Exp(-6 * Calm) * Math.Abs(Math.Cos(Calm * 15)) : Math.Min(.5, .10 + .05 * Math.Sin(T * 9) + lean1 * Math.Min(1, T)); double edge = floor + Math.Sin(Lean) * R * .7;
            if (Y < edge) { Y = edge; if (VY < -.3) { Knock(3); VY *= -.26; VX *= .55; VZ *= .55; Spin *= .5; lean1 = Math.Max(lean1, .22); } else VY = 0; if (VY < .12) { if (Calm <= 0) Calm = 1e-6; double rub = Math.Exp(-7 * dt); VX *= rub; VZ *= rub; Spin *= rub; } } if (Calm > 0) { Calm += dt; if (Calm > .75) { Y = floor; Lean = 0; St = "sand"; VX = VY = VZ = Spin = 0; } }
        }
    }

    // who throws, what it counts, when it is over
    public sealed class Ringmatch
    {
        public const int EACH = 5; public readonly List<Quoit> Rings = new List<Quoit>(); public int Turn { get; private set; } public readonly int[] Score = new int[2]; public int Thrown { get; private set; } public int First;
        public Ringmatch() { for (int k = 0; k < 2 * EACH; k++) Rings.Add(new Quoit(k % 2, k / 2)); Begin(0); }
        public void Begin(int first) { First = first; Turn = first; Thrown = 0; Score[0] = Score[1] = 0; foreach (var q in Rings) { q.St = "pile"; q.Post = -1; q.Lean = 0; q.Hit = 0; } }
        public bool Over => Thrown >= 2 * EACH; public int Left(int who) { int n = 0; foreach (var q in Rings) if (q.Whose == who && q.St == "pile") n++; return n; }
        // the top one of the pile
        public Quoit Next() { Quoit best = null; foreach (var q in Rings) if (q.Whose == Turn && q.St == "pile" && (best == null || q.Nth > best.Nth)) best = q; return best; }
        // that ring lies still: what it counts
        public int Counted(Quoit q) { int n = q.Counts; Score[q.Whose] += n; Thrown++; Turn = 1 - q.Whose; return n; }
        public int Winner => Score[0] == Score[1] ? -1 : Score[0] > Score[1] ? 0 : 1;
    }

    // what the phone remembers of the player's games: the best score, games won, games played
    public sealed class Ringbook
    {
        public int Best, Won, Played; public const int MOST = 2 * Ringmatch.EACH; public string Saved => Best + "," + Won + "," + Played;
        public static Ringbook From(string s) { var b = new Ringbook(); var p = (s ?? "").Split(','); int N(int k, int most) => k < p.Length && int.TryParse(p[k], out int v) ? Math.Max(0, Math.Min(most, v)) : 0; b.Best = N(0, MOST); b.Played = N(2, 1 << 30); b.Won = Math.Min(N(1, 1 << 30), b.Played); return b; }
        // true: better than ever
        public bool Note(int mine, int theirs) { Played++; if (mine > theirs) Won++; if (mine <= Best) return false; Best = Math.Min(MOST, mine); return true; }
    }
}
