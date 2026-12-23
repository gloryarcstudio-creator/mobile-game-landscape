// Step U143: «Чижик» (czOk, czRoom, czAxis, kidChz, czCalc, czPose, updateChiz228; the prototype's v228): up to two games of
// one or two children on lawn cells with room along an axis (of eight, free level land from .6 behind to 2.05 ahead and .2
// across beyond .6; the one most side-on to the camera with the fewest houses and trees toward it). A child alone practises:
// every 1.6 s the stick taps the peg on its drawn ring and it pops up. Two play 5.6 s rounds: the batter taps the peg up and
// whacks it .75-1.35 ahead (hopping after a long one), the fielder runs to it, picks it up and throws it back to the ring,
// then walks back. Every whack counts; the second one seen near the camera goes into the chronicle and is told. The peg is
// drawn 1.6 times as big; the stick hangs from the batter's right hand.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed partial class Kids
    {
        public const int PK_CHZ = 1041;                  // h.pk 'chiz': «Чижик» (step U143)
        public const string CHZ_CHRON = "chiz1";         // «Дети впервые играли в чижика»
        public const string CHZ_TOAST = "Дети играют в чижика";
        public const int CHZ_N = 2;                      // games at most

        // CZ: the game on its cell: its axis (A), when the practice (T1) and the rounds (T2) began, how many play (M), the last
        // tap, whack, landing and return counted (Tk, Wk, Lk, Bk); worked out once a frame (Ct): each child's place (K), the peg
        // (x, y above the ground, z, turn, spin; null none), the stick (x, z, rot, phi, size) and the ring (x, z)
        public sealed class ChzGame
        {
            public double A, T1, T2, Ct = -1;
            public int M;
            public long Tk = -1, Wk = -1, Lk = -1, Bk = -1;
            public double[] Peg, Stk, Ring;
            public readonly Dictionary<Kid, BallPose> K = new Dictionary<Kid, BallPose>();
        }

        public readonly Dictionary<int, ChzGame> CZ = new Dictionary<int, ChzGame>();
        public int ChzN;                                 // czN: whacks
        public int ChzJL = 10;                           // czJL: how far a child goes to join
        public bool PlayChz;                             // «Чижик» is on (the view's children)
        // this frame's games as three.js draws them: the peg (x, y, z, turn, spin, size), the ring (x, y, z, size), the stick
        // (x, y, z, its tip down from the hand: phi, rot, size)
        public readonly double[][] ChzPegAt = NewRows(CHZ_N, 6), ChzRingAt = NewRows(CHZ_N, 4), ChzStkAt = NewRows(CHZ_N, 6);
        public int ChzNd;

        public bool ChzOk() => HoopOk();

        // czRoom(c, a): free level land from .6 behind to 2.05 ahead along a, and .2 to either side beyond .6
        public bool ChzRoom(int c, double a)
        {
            int i = c % land.W, j = c / land.W; double cx = i + .5, cz = j + .5, sa = Math.Sin(a), ca = Math.Cos(a); int hc = Hgt(c);
            bool Bad(int q) => q < 0 || Hgt(q) != hc || land.Obj[q] != 0 || land.Bld[q] != 0 || sites.WaterAt(q) || land.Rock[q] != 0 || land.StairCell[q] != 0
                || land.BridgeAt[q] != 0 || lands.Hidden(q) || folk.IsShore(q);
            for (double s = -.6; s <= 2.06; s += .15)
            {
                if (Bad(CellAt(cx + sa * s, cz + ca * s))) return false;
                if (s > .6) foreach (var o in new[] { -.2, .2 }) if (Bad(CellAt(cx + sa * s + ca * o, cz + ca * s - sa * o))) return false;
            }
            return true;
        }

        // czAxis(c): of eight axes with room, the most side-on to the camera, +1 for each house and +.4 for each tree toward it
        public double? ChzAxis(int c)
        {
            NbU(out double ux, out double uz);
            int i = c % land.W, j = c / land.W; double? best = null; double bk = 99;
            for (int k = 0; k < 8; k++)
            {
                double a = k * Math.PI / 4, sa = Math.Sin(a), ca = Math.Cos(a), sc = Math.Abs(sa * ux + ca * uz);
                for (double s = -.3; s <= 1.8; s += .5)
                    for (double st = .6; st <= 3.2; st += .65)
                    {
                        int q = CellAt(i + .5 + sa * s + ux * st, j + .5 + ca * s + uz * st);
                        if (q >= 0 && land.Bld[q] != 0) sc += 1; else if (q >= 0 && land.Obj[q] == Flora.T_TREE) sc += .4;
                    }
                if (sc < bk - .01 && ChzRoom(c, a)) { best = a; bk = sc; }
            }
            return best;
        }

        // kidChz(h): four children at the games at most; join a game with one on it, else start one (two at most)
        public bool Chz(Kid h)
        {
            if (!ChzOk()) return false;
            if (List.Count(o => o != h && o.Pk == PK_CHZ && (o.St == "play" || o.St == "walk" && o.Next == "play")) >= CHZ_N * 2) return false;
            bool Join(int x) => CZ.ContainsKey(x) && At(x, h) == 1 && List.Exists(o => o != h && o.Pk == PK_CHZ && o.Play == x);
            if (!Go(h, Join, "play", ChzJL) && (CZ.Count >= CHZ_N || !Go(h, x => !CZ.ContainsKey(x) && HpCell(x, h) && ChzAxis(x) != null, "play", 14))) return false;
            int c = h.Path.Count > 0 ? h.Path[h.Path.Count - 1] : CellAt(h.X, h.Z);
            h.Play = c; h.Pk = PK_CHZ;
            if (!CZ.ContainsKey(c)) CZ[c] = new ChzGame { A = ChzAxis(c) ?? 0, T1 = Now, T2 = Now };
            return true;
        }

        static double OrBack(double v, double back) => v != 0 && !double.IsNaN(v) ? v : back;   // Math.atan2(..) || back

        // czCalc(c, t): the game worked out once a frame
        public ChzGame ChzCalc(int c, double t)
        {
            if (!CZ.TryGetValue(c, out var S)) return null;
            if (S.Ct == t) return S;
            int i = c % land.W, j = c / land.W; double cx = i + .5, cz = j + .5;
            S.K.Clear(); S.Peg = null; S.Stk = null;
            var P = List.Where(o => o.Pk == PK_CHZ && o.St == "play" && o.Play == c).OrderBy(o => o.Slot).ToList();
            int m = Math.Min(2, P.Count); double sa = Math.Sin(S.A), ca = Math.Cos(S.A);
            double[] Pt(double s, double o) => new[] { cx + sa * s + ca * o, cz + ca * s - sa * o };
            double[] A = Pt(-.3, 0), C = Pt(-.16, 0); double fwd = S.A, back = S.A + Math.PI;
            double[] Hand(double[] p, double r, double g) => new[] { p[0] + Math.Cos(r) * .045 * g, .1 * g, p[1] - Math.Sin(r) * .045 * g };   // x, y, z
            double[] Lp(double[] p, double[] q, double k) => new[] { p[0] + (q[0] - p[0]) * k, p[1] + (q[1] - p[1]) * k };
            if (m != S.M) { S.M = m; if (m == 1) S.T1 = t; if (m == 2) S.T2 = t; S.Tk = S.Wk = S.Lk = S.Bk = -1; }
            if (m == 1)
            {
                var h = P[0]; double T = 1.6, uu = t - S.T1; long n = (long)Math.Floor(uu / T); double q = uu - n * T, k = TerraMath.Clamp((q - .5) / .9, 0, 1);
                double tilt = .35 * TerraMath.SStep(0, .3, q), phi = .95;
                if (q >= .45 && q < .55) phi = .95 - .3 * Math.Sin(Math.PI * (q - .45) / .1);
                else if (q >= .55) { tilt = .35 * (1 - TerraMath.SStep(.55, .9, q)) + .35 * TerraMath.SStep(1.3, 1.5, q); phi = .95 - .5 * Math.Sin(Math.PI * k); }
                S.K[h] = new BallPose { X = A[0], Z = A[1], Rot = fwd, Tilt = tilt, Hop = 0 }; S.Stk = new[] { A[0], A[1], fwd, phi, h.Grow };
                S.Peg = new[] { C[0], .013 + (q >= .5 ? .16 * 4 * k * (1 - k) : 0), C[1], fwd + Math.PI / 2, q >= .5 ? k * 9 : 0 };
                if (q >= .5 && n != S.Tk) { S.Tk = n; if (Loud(c)) this.Beep(1500, .03, .004, "triangle", 1200); }   // a tap
            }
            else if (m == 2)
            {
                double T = 5.6, uu = t - S.T2; long n = (long)Math.Floor(uu / T); double q = uu - n * T; var H = P[0]; var F = P[1];
                double Hs(double a, double b) => TerraMath.Hash(i * 3 + n * 7 + a, j * 5 + n * 3 + b);
                double Hp(double a, double b) => TerraMath.Hash(i * 3 + (n - 1) * 7 + a, j * 5 + (n - 1) * 3 + b);
                double Rr = .75 + .6 * Hs(1, 2);
                double[] L = Pt(Rr, (Hs(3, 4) - .5) * .3), Cn = Pt(-.16 + (Hs(5, 6) - .5) * .3, (Hs(7, 8) - .5) * .3), Cp = n > 0 ? Pt(-.16 + (Hp(5, 6) - .5) * .3, (Hp(7, 8) - .5) * .3) : C, B = Pt(.85, .15);
                // the batter
                double tilt = 0, phi = .95, hop = 0;
                if (q < .45) tilt = .35 * TerraMath.SStep(0, .3, q);
                else if (q < .55) { tilt = .35; phi = .95 - .3 * Math.Sin(Math.PI * (q - .45) / .1); }
                else if (q < .72) { tilt = .35 * (1 - TerraMath.SStep(.55, .7, q)) - .05 * TerraMath.SStep(.6, .72, q); phi = .95 - 2.55 * TerraMath.SStep(.55, .7, q); }
                else if (q < .8) { tilt = -.05 + .2 * TerraMath.SStep(.72, .8, q); phi = -1.6 + 3 * TerraMath.SStep(.72, .8, q); }
                else if (q < 1.4) { tilt = .15 * (1 - TerraMath.SStep(.8, 1.4, q)); phi = 1.4 - 1.1 * TerraMath.SStep(.9, 1.4, q); }
                else
                {
                    phi = .3; if (Rr > 1.15 && q > 1.72 && q < 2.3) hop = Math.Abs(Math.Sin((q - 1.72) / .58 * Math.PI * 2)) * .05;
                    if (q > 5.1) { tilt = .2 * TerraMath.SStep(5.1, 5.6, q); phi = .3 + .65 * TerraMath.SStep(5.1, 5.6, q); }
                }
                S.K[H] = new BallPose { X = A[0], Z = A[1], Rot = fwd, Tilt = tilt, Hop = hop }; S.Stk = new[] { A[0], A[1], fwd, phi, H.Grow };
                // the fielder
                double fx = B[0], fz = B[1], fr = back, ft = .08, fh = 0;
                if (q < 1.7)
                {
                    if (q > .72) { double k = TerraMath.Clamp((q - .72) / 1, 0, 1), px = C[0] + (L[0] - C[0]) * k, pz = C[1] + (L[1] - C[1]) * k; fr = OrBack(Math.Atan2(px - B[0], pz - B[1]), back); }
                }
                else if (q < 2.7)
                {
                    double k = TerraMath.SStep(1.7, 2.7, q); fx = B[0] + (L[0] - B[0]) * k; fz = B[1] + (L[1] - B[1]) * k;
                    if (Hypot(L[0] - B[0], L[1] - B[1]) > .05) fr = Math.Atan2(L[0] - B[0], L[1] - B[1]);
                    fh = Math.Abs(Math.Sin((q - 1.7) * Math.PI * 5)) * .045; ft = .15;
                }
                else
                {
                    fx = L[0]; fz = L[1]; double tc = Math.Atan2(Cn[0] - L[0], Cn[1] - L[1]);
                    if (q < 3.1) { ft = .45 * Math.Sin(Math.PI * (q - 2.7) / .4); fr = q < 2.9 ? OrBack(Math.Atan2(L[0] - B[0], L[1] - B[1]), back) : tc; }
                    else if (q < 3.6) { fr = tc; ft = -.15 * TerraMath.SStep(3.1, 3.5, q); }
                    else if (q < 3.8) { fr = tc; ft = -.15 + .35 * TerraMath.SStep(3.6, 3.7, q); }
                    else if (q < 4.6) { fr = tc; ft = .2 * (1 - TerraMath.SStep(3.8, 4.1, q)); }
                    else
                    {
                        double k = TerraMath.SStep(4.6, 5.6, q); fx = L[0] + (B[0] - L[0]) * k; fz = L[1] + (B[1] - L[1]) * k;
                        fr = k < .85 && Hypot(B[0] - L[0], B[1] - L[1]) > .05 ? Math.Atan2(B[0] - L[0], B[1] - L[1]) : back; ft = 0; fh = Math.Abs(Math.Sin((q - 4.6) * Math.PI * 3)) * .03;
                    }
                }
                S.K[F] = new BallPose { X = fx, Z = fz, Rot = fr, Tilt = ft, Hop = fh };
                // the peg
                if (q < .45) { var p = Lp(Cp, C, TerraMath.SStep(0, .4, q)); S.Peg = new[] { p[0], .013, p[1], fwd + Math.PI / 2, 0 }; }
                else if (q < .72) S.Peg = new[] { C[0], .013 + .16 * TerraMath.SStep(.5, .7, q), C[1], fwd + Math.PI / 2, TerraMath.SStep(.5, .72, q) * 5 };
                else if (q < 1.72) { double k = (q - .72) / 1; var p = Lp(C, L, k); S.Peg = new[] { p[0], .173 * (1 - k) + .013 * k + 4 * k * (1 - k) * .45, p[1], fwd + Math.PI / 2, 5 + k * 22 }; }
                else if (q < 2.9) S.Peg = new[] { L[0], .013, L[1], fwd + Math.PI / 2 + Hs(9, 1), 0 };
                else if (q < 3.6) { var h2 = Hand(new[] { fx, fz }, fr, F.Grow); S.Peg = new[] { h2[0], h2[1] + .01, h2[2], fr + Math.PI / 2, 0 }; }
                else if (q < 4.4)
                {
                    var h2 = Hand(L, Math.Atan2(Cn[0] - L[0], Cn[1] - L[1]), F.Grow); double k = (q - 3.6) / .8;
                    S.Peg = new[] { h2[0] + (Cn[0] - h2[0]) * k, h2[1] * (1 - k) + .013 * k + 4 * k * (1 - k) * .3, h2[2] + (Cn[1] - h2[2]) * k, fr + Math.PI / 2, k * 14 };
                }
                else S.Peg = new[] { Cn[0], .013, Cn[1], fwd + Math.PI / 2 + Hs(2, 9) * .6, 0 };
                if (q >= .72 && n != S.Wk)
                {
                    S.Wk = n; ChzN++; if (Loud(c)) { this.Beep(1100, .05, .008, "triangle", 700); this.Beep(1700, .02, .003, "square", 1400, .01); }
                    if (ChzN >= 2 && NearCam != null && NearCam(c) && folk.ChronOnce(CHZ_CHRON)) Toast?.Invoke(CHZ_TOAST, 3f);
                }
                if (q >= .5 && n != S.Tk) { S.Tk = n; if (Loud(c)) this.Beep(1500, .03, .004, "triangle", 1200); }
                if (q >= 1.72 && n != S.Lk) { S.Lk = n; if (Loud(c)) this.Beep(320, .03, .003, "triangle", 220); }
                if (q >= 4.4 && n != S.Bk) { S.Bk = n; if (Loud(c)) this.Beep(360, .03, .003, "triangle", 240); }
            }
            foreach (var h in P) if (!S.K.ContainsKey(h)) S.K[h] = new BallPose { X = cx + (h.Slot % 2 != 0 ? .3 : -.3), Z = cz + .35, Rot = 0, Tilt = 0, Hop = Math.Abs(Math.Sin(t * 6 + h.Ph)) * .03 };
            S.Ring = C; S.Ct = t;
            return S;
        }

        static double Hypot(double x, double y) => Math.Sqrt(x * x + y * y);

        // czPose: where the game puts the child; one it leaves out stands in the middle
        void ChzPose(Kid h, double t, int c, double cx, double cz, out double lift, out double hop)
        {
            lift = double.NaN; hop = 0;
            var S = ChzCalc(c, t);
            if (S == null || !S.K.TryGetValue(h, out var q)) { h.X = cx; h.Z = cz; return; }
            h.X = q.X; h.Z = q.Z; h.Rot = q.Rot; h.Tilt = q.Tilt; hop = q.Hop;
        }

        // updateChiz228(): a game no one plays or goes to is dropped; the first two drawn: the peg at the smallest child's size
        // (1.6 times), its ring, the batter's stick
        public void UpdateChz(double t)
        {
            int n = 0; List<int> gone = null;
            foreach (var kv in CZ)
            {
                int c = kv.Key;
                if (!List.Exists(o => o.Pk == PK_CHZ && o.Play == c && (o.St == "play" || o.St == "walk" && o.Next == "play"))) { (gone ??= new List<int>()).Add(c); continue; }
                if (n >= CHZ_N) continue;
                var P = List.FindAll(o => o.Pk == PK_CHZ && o.Play == c && o.St == "play"); if (P.Count == 0) continue;
                var S = ChzCalc(c, t); if (S == null || S.Peg == null) continue;
                int i = c % land.W, j = c / land.W; double wx = TerraMath.Wdx(i + .5, j + .5), wz = TerraMath.Wdz(i + .5, j + .5), g = P[0].Grow;
                foreach (var h in P) g = Math.Min(g, h.Grow);
                var b = S.Peg; double gy = land.StandY(b[0], b[2]);
                var E = ChzPegAt[n]; E[0] = b[0] + wx; E[1] = gy + b[1] * g + (b[1] < .02 ? .008 : 0); E[2] = b[2] + wz; E[3] = b[3]; E[4] = b[4]; E[5] = g * 1.6;
                var r = S.Ring; var Rg = ChzRingAt[n]; Rg[0] = r[0] + wx; Rg[1] = land.StandY(r[0], r[1]) + .006; Rg[2] = r[1] + wz; Rg[3] = g;
                var k = S.Stk; double kg = k[4], hx = k[0] + Math.Cos(k[2]) * .045 * kg, hz = k[1] - Math.Sin(k[2]) * .045 * kg;
                var St = ChzStkAt[n]; St[0] = hx + wx; St[1] = land.StandY(k[0], k[1]) + .1 * kg; St[2] = hz + wz; St[3] = k[3]; St[4] = k[2]; St[5] = kg;
                n++;
            }
            if (gone != null) foreach (var c in gone) CZ.Remove(c);
            ChzNd = n;
        }
    }
}
