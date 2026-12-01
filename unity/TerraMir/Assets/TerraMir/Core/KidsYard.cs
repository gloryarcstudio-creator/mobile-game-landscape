// The children's yard games from step U120 on (the rest of Core/Kids).
// Step U120: «Море волнуется раз» (kidMor, morRoom, morPt, morCalc, morPose, updateMore246; the prototype's v246): one game at a
// time, the first child on a lawn cell (as the hoop takes) with room for it, up to three more joining. A round lasts 8 s and
// needs two: the leader stands .4 behind the middle (away from the camera) facing away while the others sway, turn and bob
// .15 towards the camera across a row (0-3.2 s); «замри!» and each figure freezes in a pose chosen by hash (its slot, the
// round); the leader turns round and walks along the row looking at each in turn (3.6-7 s); now and then (by hash) one figure
// wobbles at 5.2 s and is caught at 5.8 s, and leads the next round; 7-8 s they relax. The first game seen near the camera
// goes into the chronicle (more1) and is told. A fifth child stands in the middle; one alone waits at the leader's place.
// Step U121: «Резиночка» (kidRez, rezRoom, rezPlan, rezCalc, rezPose, updateRez248; the prototype's v248): one game at a
// time, three children on a lawn cell. Two hold the elastic round their legs .36 to either side of the middle (two strands
// .045 either way along the way to the camera), the third jumps a pattern of eight moves (.55 s each: in front, between,
// behind, onto the near or far strand, pressing it down) at ankle, knee and hip height (.7 s while it is raised). A turn
// ends with a miss (by hash, likelier higher up: the strand catches the foot and is dragged, it stumbles, the strand snaps
// back) or a win after hip height (a spin); then the jumper swaps with a holder in 1.4 s, that end lying on the ground. A
// fourth watches beside a holder. The first raise seen near the camera goes into the chronicle (rez1) and is told. The
// strands are drawn as four pieces (rezM), two per strand through the jumper's line.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed partial class Kids
    {
        public const int PK_MOR = 1018;                  // h.pk 'mor': «Море волнуется раз» (step U120)
        public const string MOR_CHRON = "more1";         // «Дети впервые играли в «Море волнуется раз»»
        public const string MOR_TOAST = "«Море волнуется раз… морская фигура, замри!»";

        // MOR_POSE: a figure's lean, lift and turn from facing the camera
        static readonly double[][] MOR_POSE = { new[] { -.18, 0, 0.0 }, new[] { .45, 0, .6 }, new[] { -.32, 0, -.5 }, new[] { .25, .035, 1.2 }, new[] { .1, .03, -1.1 }, new[] { -.05, 0, 2.4 } };

        // MOR: the game on its cell: the middle (Cx, Cz) and the way to the camera when it began (Ux, Uz), the round's start
        // (T0), the leader's slot (Lead), the round (Rd), the slot caught this round (Cut), rounds and catches, whether it is
        // on, told; worked out once a frame (Ct): each child's place (K), the stage (wait, sea, freeze, relax), the round's
        // time (Q) and who leads (LeadNow, -1 waiting)
        public sealed class MorGame
        {
            public double Cx, Cz, Ux, Uz, T0, Ct = -1, Q;
            public int Lead = -1, Rd, Cut = -1, Rounds, Caught, LeadNow = -1;
            public bool On, Said;
            public string Ph = "wait";
            public readonly Dictionary<Kid, BallPose> K = new Dictionary<Kid, BallPose>();
        }

        public readonly Dictionary<int, MorGame> MOR = new Dictionary<int, MorGame>();
        public int MorN;                                 // morN: figures caught
        public bool PlayMor;                             // «Море волнуется раз» is on (the view's children)
        public Func<double> CamYaw = () => 0, CamDist = () => 99;   // cam.yaw, cam.dist

        // nbU(): the way from the camera's target to the camera, on the ground
        void NbU(out double ux, out double uz) { double y = CamYaw(); ux = Math.Sin(y); uz = Math.Cos(y); }

        // zayFree(c, x, z): a point of the cell itself, or of a free neighbour as high (no shore, nothing on it)
        bool ZayFree(int c, double x, double z)
        {
            int q = CellAt(x, z);
            if (q == c) return true;
            return Hgt(q) == Hgt(c) && land.Obj[q] == 0 && land.Bld[q] == 0 && land.Rock[q] == 0 && !sites.WaterAt(q) && land.StairCell[q] == 0
                   && land.BridgeAt[q] == 0 && !lands.Hidden(q) && !folk.IsShore(q);
        }

        // morPt(S, k, n): the k-th of n figures' place
        static void MorPt(MorGame S, int k, int n, out double x, out double z)
        {
            double px = -S.Uz, pz = S.Ux, o = n <= 1 ? 0 : n == 2 ? (k != 0 ? .25 : -.25) : (k - 1) * .38;
            x = S.Cx + S.Ux * .15 + px * o; z = S.Cz + S.Uz * .15 + pz * o;
        }

        // morRoom(c): the leader's place, the way it walks and three figures' places free
        public bool MorRoom(int c)
        {
            NbU(out double ux, out double uz);
            var S = new MorGame { Cx = c % land.W + .5, Cz = c / land.W + .5, Ux = ux, Uz = uz };
            if (!ZayFree(c, S.Cx - ux * .4, S.Cz - uz * .4) || !ZayFree(c, S.Cx - ux * .1, S.Cz - uz * .1)) return false;
            for (int k = 0; k < 3; k++) { MorPt(S, k, 3, out double x, out double z); if (!ZayFree(c, x, z)) return false; }
            return true;
        }

        // kidMor(h): join the game with one to three on it, else start the one game on a free lawn cell
        public bool Mor(Kid h)
        {
            if (!HoopOk()) return false;
            bool Join(int x)
            {
                if (!MOR.ContainsKey(x)) return false;
                int n = At(x, h);
                return n >= 1 && n <= 3 && List.Exists(o => o != h && o.Pk == PK_MOR && o.Play == x);
            }
            if (!Go(h, Join, "play", 16) && (MOR.Count >= 1 || !Go(h, x => !MOR.ContainsKey(x) && HpCell(x, h) && MorRoom(x), "play", 14))) return false;
            int c = h.Path.Count > 0 ? h.Path[h.Path.Count - 1] : CellAt(h.X, h.Z);
            h.Play = c; h.Pk = PK_MOR;
            if (!MOR.ContainsKey(c)) { NbU(out double ux, out double uz); MOR[c] = new MorGame { Cx = c % land.W + .5, Cz = c / land.W + .5, Ux = ux, Uz = uz, T0 = Now }; }
            return true;
        }

        // morCalc(c, t): the game worked out once a frame
        MorGame MorCalc(int c, double t)
        {
            if (!MOR.TryGetValue(c, out var S)) return null;
            if (S.Ct == t) return S;
            var P = List.Where(o => o.Pk == PK_MOR && o.St == "play" && o.Play == c).OrderBy(o => o.Slot).ToList();
            S.K.Clear();
            double away = Math.Atan2(-S.Ux, -S.Uz), to = Math.Atan2(S.Ux, S.Uz), hx = S.Cx - S.Ux * .4, hz = S.Cz - S.Uz * .4;
            if (P.Count < 2)
            {
                S.On = false; S.T0 = t;
                foreach (var o in P) S.K[o] = new BallPose { X = hx, Z = hz, Rot = to, Tilt = 0, Hop = Math.Abs(Math.Sin(t * 5 + o.Ph)) * .03 };
                S.Ct = t; S.Ph = "wait"; S.Q = 0; S.LeadNow = -1;
                return S;
            }
            if (!S.On) { S.On = true; S.T0 = t; S.Rd = 0; if (!P.Exists(o => o.Slot == S.Lead)) S.Lead = P[0].Slot; }
            double u = t - S.T0;
            if (u >= 8)
            {
                S.T0 += 8 * Math.Floor(u / 8); u = t - S.T0; S.Rd++; S.Rounds++;
                if (S.Cut >= 0 && P.Exists(o => o.Slot == S.Cut)) S.Lead = S.Cut;
                S.Cut = -1;
                if (!P.Exists(o => o.Slot == S.Lead)) S.Lead = P[0].Slot;
            }
            var L = P.Find(o => o.Slot == S.Lead) ?? P[0];
            var F = P.FindAll(o => o != L); if (F.Count > 3) F.RemoveRange(3, F.Count - 3);
            int n = F.Count, wob = TerraMath.Hash(c + S.Rd * 3.1, 7.7) < .45 ? (int)Math.Floor(TerraMath.Hash(S.Rd + 1.3, c * .37) * n) : -1;
            var fx = new double[n]; var fz = new double[n];
            for (int k = 0; k < n; k++) MorPt(S, k, n, out fx[k], out fz[k]);
            string ph = "sea";
            if (u < 3.2)
            {
                for (int k = 0; k < n; k++)
                {
                    var f = F[k];
                    S.K[f] = new BallPose { X = fx[k] + Math.Sin(t * 2.1 + f.Ph) * .07, Z = fz[k] + Math.Cos(t * 1.7 + f.Ph) * .07, Rot = to + Math.Sin(t * 1.4 + f.Ph) * 1.6,
                                            Tilt = .22 * Math.Sin(t * 3.2 + f.Ph), Hop = Math.Abs(Math.Sin(t * 4.4 + f.Ph)) * .05 };
                }
                S.K[L] = new BallPose { X = hx, Z = hz, Rot = away, Tilt = .05 * Math.Sin(t * 3), Hop = 0 };
            }
            else
            {
                ph = u < 7 ? "freeze" : "relax";
                for (int k = 0; k < n; k++)
                {
                    var f = F[k]; var P0 = MOR_POSE[(int)Math.Floor(TerraMath.Hash(f.Slot * 2.3 + S.Rd, c * .11) * MOR_POSE.Length)];
                    double tilt = P0[0], hop = P0[1], rot = to + P0[2];
                    if (u >= 7) { double e = TerraMath.SStep(7, 7.6, u); tilt *= 1 - e; hop *= 1 - e; rot = to + P0[2] * (1 - e); }
                    else if (k == wob && u > 5.2)
                    {
                        tilt += u < 5.8 ? Math.Sin(t * 40) * .12 : 0;
                        if (u >= 5.8) { if (S.Cut != f.Slot) { S.Cut = f.Slot; S.Caught++; MorN++; } hop = Math.Abs(Math.Sin(t * 9)) * .06; tilt = .1; }
                    }
                    S.K[f] = new BallPose { X = fx[k], Z = fz[k], Rot = rot, Tilt = tilt, Hop = hop };
                }
                double look = u < 3.6 ? (u - 3.2) / .4 : 1, sv = Math.Max(0, u - 3.6) / ((7 - 3.6) / Math.Max(1, n));
                int kk = n > 0 ? Math.Min(n - 1, (int)Math.Floor(sv)) : 0;
                double ff = Math.Min(Math.Max(0, n - 1), kk + TerraMath.SStep(.7, 1, sv - kk)), wk = u < 7 ? TerraMath.SStep(3.6, 4.2, u) * (1 - TerraMath.SStep(6.4, 7, u)) : 0;
                double ok = (n <= 1 ? 0 : n == 2 ? -.25 + .5 * ff : (ff - 1) * .38) + .19, lx = hx + (S.Ux * .12 - S.Uz * ok) * wk, lz = hz + (S.Uz * .12 + S.Ux * ok) * wk;
                S.K[L] = new BallPose { X = lx, Z = lz, Rot = u < 3.6 ? away + Math.PI * look : n > 0 ? Math.Atan2(fx[kk] - lx, fz[kk] - lz) : to, Tilt = .08,
                                        Hop = wk > 0 && wk < 1 ? Math.Abs(Math.Sin(t * 10)) * .025 : 0 };
                if (!S.Said && u > 4 && NearCam != null && NearCam(c) && CamDist() < 38) { S.Said = true; if (folk.ChronOnce(MOR_CHRON)) Toast?.Invoke(MOR_TOAST, 3.4f); }
            }
            S.Ct = t; S.Ph = ph; S.Q = u; S.LeadNow = L.Slot;
            return S;
        }

        // morPose: where the game puts the child; one it leaves out stands in the middle
        void MorPose(Kid h, double t, int c, double cx, double cz, out double lift, out double hop)
        {
            lift = double.NaN; hop = 0;
            var S = MorCalc(c, t);
            if (S == null || !S.K.TryGetValue(h, out var q)) { h.X = cx; h.Z = cz; return; }
            h.X = q.X; h.Z = q.Z; h.Rot = q.Rot; h.Tilt = q.Tilt; hop = q.Hop;
        }

        public const int PK_REZ = 1019;                  // h.pk 'rez': «Резиночка» (step U121)
        public const string REZ_CHRON = "rez1";          // «Дети впервые прыгали в резиночку»
        public const string REZ_TOAST = "Резиночка: прыгают через резинку на уровне щиколоток, колен и бёдер";
        static readonly double[] REZ_H = { .03, .065, .1 };                 // the elastic's height at each level
        static readonly string[] REZ_SEQ = { "IBIFNIMF", "NFIIBMIF", "INMIBINF", "IIBIFNMF" };
        static double RezU(char m) => m == 'F' ? .13 : m == 'I' ? 0 : m == 'B' ? -.13 : m == 'N' ? .045 : -.045;   // REZ_U

        // rezPlan: how a turn ends: the level of the miss (3 none) and the move it comes on, and how long the turn lasts
        public sealed class RezPlan { public int Fl, Fk; public double Len; }

        // REZ: the game on its cell: the middle and the way to the camera when it began, the turn's start (T0), the turn, its
        // plan, a random offset for the hashes (Sd), the jumper's and the two holders' slots (Roles), wins, misses, levels
        // raised, hops; worked out once a frame (Ct): each child's place (K), what the jumper does (Mode: wait, jump, raise,
        // miss, win, swap), the turn's time (Q), the level and the elastic's height (Lv, Hy), how far each end is dropped
        // (Drop) and each strand pressed (Press), the strand caught on the foot and where (Pull), the one snapping back (Osc),
        // whether the elastic is up (Ends) and who jumps (Jumper)
        public sealed class RezGame
        {
            public double Cx, Cz, Ux, Uz, T0, Sd, Ct = -1;
            public int Turn, Wins, Fails, Levels, Hops, Lk = -1, Ck = -1, Fk = -1, Wk = -1;
            public bool On, Said;
            public RezPlan Plan;
            public List<int> Roles = new List<int>();
            public readonly Dictionary<Kid, BallPose> K = new Dictionary<Kid, BallPose>();
            public string Mode = "wait";
            public double Q, Hy, PullX, PullZ, PullY, OscA;
            public int Lv, PullS = -1, OscS = -1, Jumper = -1;
            public bool Ends;
            public readonly double[] Drop = new double[2], Press = new double[2];
        }

        public readonly Dictionary<int, RezGame> REZ = new Dictionary<int, RezGame>();
        public int RezN;                                 // rezN: wins
        public bool PlayRez;                             // «Резиночка» is on (the view's children)

        // rezRoom(c): the holders' places and the jumper's line free
        public bool RezRoom(int c)
        {
            NbU(out double ux, out double uz);
            double cx = c % land.W + .5, cz = c / land.W + .5, px = -uz, pz = ux;
            double[][] AB = { new[] { .42, 0.0 }, new[] { -.42, 0.0 }, new[] { 0.0, .17 }, new[] { 0.0, -.17 } };
            foreach (var q in AB) if (!ZayFree(c, cx + px * q[0] + ux * q[1], cz + pz * q[0] + uz * q[1])) return false;
            return true;
        }

        // rezPlan(c, turn): the miss's level (.15, .35, .55 at each by hash; 3 when it wins) and move
        public static RezPlan RezPlanOf(double c, int turn)
        {
            double[] pf = { .15, .35, .55 };
            int fl = 3, fk = (int)Math.Floor(TerraMath.Hash(turn * 2.9 + .7, c * .07) * 8);
            for (int l = 0; l < 3; l++) if (TerraMath.Hash(c * .13 + turn * 1.7, l * 3.3 + .5) < pf[l]) { fl = l; break; }
            return new RezPlan { Fl = fl, Fk = fk, Len = fl < 3 ? fl * 5.1 + fk * .55 + 3.05 : 14.6 + 1.8 + 1.4 };
        }

        // kidRez(h): join the game with one or two on it, else start the one game on a free lawn cell
        public bool Rez(Kid h)
        {
            if (!HoopOk()) return false;
            bool Join(int x)
            {
                if (!REZ.ContainsKey(x)) return false;
                int n = At(x, h);
                return n >= 1 && n <= 2 && List.Exists(o => o != h && o.Pk == PK_REZ && o.Play == x);
            }
            if (!Go(h, Join, "play", 16) && (REZ.Count >= 1 || !Go(h, x => !REZ.ContainsKey(x) && HpCell(x, h) && RezRoom(x), "play", 14))) return false;
            int c = h.Path.Count > 0 ? h.Path[h.Path.Count - 1] : CellAt(h.X, h.Z);
            h.Play = c; h.Pk = PK_REZ;
            if (!REZ.ContainsKey(c)) { NbU(out double ux, out double uz); REZ[c] = new RezGame { Cx = c % land.W + .5, Cz = c / land.W + .5, Ux = ux, Uz = uz, T0 = Now, Sd = Mr() * 50 }; }
            return true;
        }

        // rezCalc(c, t): the game worked out once a frame
        public RezGame RezCalc(int c, double t)
        {
            if (!REZ.TryGetValue(c, out var S)) return null;
            if (S.Ct == t) return S;
            var P = List.Where(o => o.Pk == PK_REZ && o.St == "play" && o.Play == c).OrderBy(o => o.Slot).ToList();
            S.K.Clear();
            double ux = S.Ux, uz = S.Uz, px = -uz, pz = ux, to = Math.Atan2(ux, uz);
            double[] spx = { 0, S.Cx - px * .36, S.Cx + px * .36 }, spz = { 0, S.Cz - pz * .36, S.Cz + pz * .36 }, RT = { 0, Math.Atan2(px, pz), Math.Atan2(-px, -pz) };
            S.Mode = "wait"; S.Q = 0; S.Lv = 0; S.Hy = REZ_H[0]; S.Drop[0] = S.Drop[1] = 0; S.Press[0] = S.Press[1] = 0; S.PullS = -1; S.OscS = -1; S.Ends = P.Count >= 2; S.Jumper = -1;
            if (P.Count < 3)
            {
                S.On = false;
                for (int k = 0; k < P.Count; k++)
                {
                    var o = P[k];
                    S.K[o] = new BallPose { X = k < 2 ? spx[k + 1] : S.Cx + ux * .3, Z = k < 2 ? spz[k + 1] : S.Cz + uz * .3, Rot = k < 2 ? RT[k + 1] : to,
                                            Tilt = .03 * Math.Sin(t * 2 + o.Ph), Hop = Math.Abs(Math.Sin(t * 4 + o.Ph)) * .02 };
                }
                S.Ct = t; return S;
            }
            if (!S.On || S.Roles.Exists(sl => !P.Exists(o => o.Slot == sl)))
            {
                S.On = true; S.T0 = t; S.Roles = P.Take(3).Select(o => o.Slot).ToList(); S.Plan = RezPlanOf(c + S.Sd, S.Turn);
            }
            double u = t - S.T0;
            while (u >= S.Plan.Len)
            {
                int ks = 1 + S.Turn % 2, j0 = S.Roles[0]; S.Roles[0] = S.Roles[ks]; S.Roles[ks] = j0;
                S.T0 += S.Plan.Len; S.Turn++; S.Plan = RezPlanOf(c + S.Sd, S.Turn); u = t - S.T0;
            }
            var pl = S.Plan;
            var J = P.Find(o => o.Slot == S.Roles[0]);
            var HH = new[] { null, P.Find(o => o.Slot == S.Roles[1]), P.Find(o => o.Slot == S.Roles[2]) };
            var rest = P.FindAll(o => o != J && o != HH[1] && o != HH[2]);
            for (int k = 0; k < rest.Count; k++)
            {
                var o = rest[k]; double oo = .62 + .16 * k, x = S.Cx + px * oo - ux * .08, z = S.Cz + pz * oo - uz * .08;
                S.K[o] = new BallPose { X = x, Z = z, Rot = Math.Atan2(S.Cx - x, S.Cz - z), Tilt = 0, Hop = Math.Abs(Math.Sin(t * 3 + o.Ph)) * .015 };
            }
            double ju = .13, jhop = 0, jtilt = 0, jrot = to, hy = REZ_H[0], hh = 0;
            int lv = 0; string mode = "jump";
            double hs = pl.Fl < 3 ? pl.Fl * 5.1 + pl.Fk * .55 : 14.6, sw = pl.Len - 1.4;
            string Seq(int l) => REZ_SEQ[(int)Math.Floor(TerraMath.Hash((c + S.Sd) * .31 + S.Turn * 1.3, l * 7.1) * REZ_SEQ.Length)];
            if (u < hs)
            {
                lv = Math.Min(2, (int)Math.Floor(u / 5.1)); double v = u - lv * 5.1; hy = REZ_H[lv];
                if (v < 4.4)
                {
                    int k = (int)Math.Floor(v / .55); double f = (v - k * .55) / .55; string sq = Seq(lv); char a = k != 0 ? sq[k - 1] : 'F', b = sq[k];
                    ju = TerraMath.Lerp(RezU(a), RezU(b), TerraMath.SStep(0, .7, f)); jhop = f < .7 ? Math.Sin(Math.PI * f / .7) * (hy + .05) : 0;
                    if (b == 'N' || b == 'M') { int i = b == 'N' ? 0 : 1; S.Press[i] = Math.Max(S.Press[i], TerraMath.SStep(.62, .72, f)); }
                    if (a == 'N' || a == 'M') { int i = a == 'N' ? 0 : 1; S.Press[i] = Math.Max(S.Press[i], 1 - TerraMath.SStep(0, .12, f)); }
                    int key = S.Turn * 100 + lv * 10 + k; if (f >= .7 && S.Lk != key) { S.Lk = key; S.Hops++; }
                }
                else
                {
                    mode = "raise"; hy = TerraMath.Lerp(REZ_H[lv], REZ_H[Math.Min(2, lv + 1)], TerraMath.SStep(4.5, 5, v)); hh = TerraMath.SStep(4.4, 4.6, v) * (1 - TerraMath.SStep(4.9, 5.1, v)) * .02;
                    int key = S.Turn * 10 + lv;
                    if (S.Ck != key)
                    {
                        S.Ck = key; S.Levels++;
                        if (!S.Said && NearCam != null && NearCam(c) && CamDist() < 38) { S.Said = true; if (folk.ChronOnce(REZ_CHRON)) Toast?.Invoke(REZ_TOAST, 3.4f); }
                    }
                }
            }
            else if (pl.Fl < 3 && u < sw)
            {
                mode = "miss"; lv = pl.Fl; hy = REZ_H[lv];
                string sq = Seq(lv); char a = pl.Fk != 0 ? sq[pl.Fk - 1] : 'F', b = sq[pl.Fk];
                double uc = TerraMath.Lerp(RezU(a), RezU(b), TerraMath.SStep(0, .7, .36)), hc = Math.Sin(Math.PI * .36 / .7) * (hy + .05), w = u - hs;
                int si = Math.Abs(uc - .045) <= Math.Abs(uc + .045) ? 0 : 1;
                if (w < .2) { double f = w / .55; ju = TerraMath.Lerp(RezU(a), RezU(b), TerraMath.SStep(0, .7, f)); jhop = Math.Sin(Math.PI * f / .7) * (hy + .05); }
                else if (w < .85)
                {
                    ju = uc; double e = TerraMath.SStep(.2, .5, w); jhop = hc * (1 - e); jtilt = .38 * e;
                    double x = S.Cx + ux * uc, z = S.Cz + uz * uc; S.PullS = si; S.PullX = x; S.PullZ = z; S.PullY = land.StandY(x, z) + jhop + .02;
                    if (S.Fk != S.Turn) { S.Fk = S.Turn; S.Fails++; }
                    hh = w > .5 ? Math.Abs(Math.Sin(t * 9)) * .025 : 0;
                }
                else
                {
                    double e = TerraMath.SStep(.85, 1.5, w); ju = TerraMath.Lerp(uc, .13, e); jtilt = .38 * (1 - e); jhop = e > 0 && e < 1 ? Math.Abs(Math.Sin(t * 10)) * .02 : 0;
                    S.OscS = si; S.OscA = Math.Sin((w - .85) * 26) * .03 * Math.Exp(-(w - .85) * 4); hh = Math.Abs(Math.Sin(t * 9)) * .025 * (1 - e);
                }
            }
            else if (u < sw)
            {
                mode = "win"; lv = 2; hy = REZ_H[2]; double w = u - 14.6;
                jhop = w < 1.6 ? Math.Abs(Math.Sin(w * Math.PI / .6)) * .08 : 0; jrot = to + 6.283 * TerraMath.SStep(.1, .9, w); hh = Math.Abs(Math.Sin(t * 8)) * .03;
                if (S.Wk != S.Turn) { S.Wk = S.Turn; S.Wins++; RezN++; }
            }
            else
            {
                mode = "swap";
                double w = TerraMath.SStep(0, 1, (u - sw) / 1.4); int ks = 1 + S.Turn % 2;
                double sx = spx[ks], sz = spz[ks], f0x = S.Cx + ux * .13, f0z = S.Cz + uz * .13, bb = Math.Sin(Math.PI * w) * .09;
                var NJ = HH[ks];
                hy = TerraMath.Lerp(pl.Fl < 3 ? REZ_H[pl.Fl] : REZ_H[2], REZ_H[0], w); S.Drop[ks - 1] = TerraMath.SStep(0, .2, w) * (1 - TerraMath.SStep(.8, 1, w));
                double ox = TerraMath.Lerp(f0x, sx, w) + ux * bb, oz = TerraMath.Lerp(f0z, sz, w) + uz * bb, nx = TerraMath.Lerp(sx, f0x, w) - ux * bb, nz = TerraMath.Lerp(sz, f0z, w) - uz * bb;
                double bob = Math.Abs(Math.Sin(t * 10)) * .02 * (w > 0 && w < 1 ? 1 : 0);
                S.K[J] = new BallPose { X = ox, Z = oz, Rot = w < .9 ? Math.Atan2(sx - f0x, sz - f0z) : RT[ks], Tilt = 0, Hop = bob };
                if (NJ != null) S.K[NJ] = new BallPose { X = nx, Z = nz, Rot = w < .9 ? Math.Atan2(f0x - sx, f0z - sz) : to, Tilt = 0, Hop = bob };
                var oh = HH[3 - ks];
                if (oh != null) S.K[oh] = new BallPose { X = spx[3 - ks], Z = spz[3 - ks], Rot = RT[3 - ks], Tilt = .03 * Math.Sin(t * 2 + oh.Ph), Hop = 0 };
            }
            if (mode != "swap")
            {
                S.K[J] = new BallPose { X = S.Cx + ux * ju, Z = S.Cz + uz * ju, Rot = jrot, Tilt = jtilt, Hop = jhop };
                for (int k = 1; k <= 2; k++) if (HH[k] != null) S.K[HH[k]] = new BallPose { X = spx[k], Z = spz[k], Rot = RT[k], Tilt = .03 * Math.Sin(t * 2 + HH[k].Ph), Hop = hh };
            }
            S.Mode = mode; S.Q = u; S.Lv = lv; S.Hy = hy; S.Jumper = J.Slot; S.Ends = true; S.Ct = t;
            return S;
        }

        // rezPose: where the game puts the child; one it leaves out stands in the middle
        void RezPose(Kid h, double t, int c, double cx, double cz, out double lift, out double hop)
        {
            lift = double.NaN; hop = 0;
            var S = RezCalc(c, t);
            if (S == null || !S.K.TryGetValue(h, out var q)) { h.X = cx; h.Z = cz; return; }
            h.X = q.X; h.Z = q.Z; h.Rot = q.Rot; h.Tilt = q.Tilt; hop = q.Hop;
        }

        // updateRez248's first half: a game no one plays or goes to is dropped
        public void DropRez()
        {
            List<int> gone = null;
            foreach (var c in REZ.Keys)
                if (!List.Exists(o => o.Pk == PK_REZ && o.Play == c && (o.St == "play" || o.St == "walk" && o.Next == "play"))) (gone ??= new List<int>()).Add(c);
            if (gone != null) foreach (var c in gone) REZ.Remove(c);
        }

        // updateRez248's second half: the elastic of the first game that has it up, as four pieces from (x, y, z) to (x, y, z)
        // (six numbers each in seg, warped by the cell); how many
        public int RezSegs(double t, double[] seg)
        {
            foreach (var kv in REZ)
            {
                int c = kv.Key; var S = RezCalc(c, t);
                if (S == null || !S.Ends) continue;
                double ox = TerraMath.Wdx(S.Cx, S.Cz), oz = TerraMath.Wdz(S.Cx, S.Cz), px = -S.Uz, pz = S.Ux;
                int n = 0;
                for (int s = 0; s < 2; s++)
                {
                    double su = s != 0 ? -.045 : .045, ax = S.Cx - px * .325 + S.Ux * su, az = S.Cz - pz * .325 + S.Uz * su, bx = S.Cx + px * .325 + S.Ux * su, bz = S.Cz + pz * .325 + S.Uz * su;
                    double ay = land.StandY(ax, az) + TerraMath.Lerp(S.Hy, .004, S.Drop[0]), by = land.StandY(bx, bz) + TerraMath.Lerp(S.Hy, .004, S.Drop[1]);
                    double mx = S.Cx + S.Ux * su, mz = S.Cz + S.Uz * su, my = (ay + by) / 2;
                    if (S.PullS == s) { mx = S.PullX; mz = S.PullZ; my = S.PullY; }
                    else { my = TerraMath.Lerp(my, land.StandY(mx, mz) + .006, S.Press[s]); if (S.OscS == s) my += S.OscA; }
                    double[] A = { ax, ay, az }, M = { mx, my, mz }, B = { bx, by, bz };
                    for (int e = 0; e < 2; e++)
                    {
                        var p0 = e == 0 ? A : M; var p1 = e == 0 ? M : B;
                        seg[n++] = p0[0] + ox; seg[n++] = p0[1]; seg[n++] = p0[2] + oz; seg[n++] = p1[0] + ox; seg[n++] = p1[1]; seg[n++] = p1[2] + oz;
                    }
                }
                return 4;
            }
            return 0;
        }

        // updateMore246(): a game no one plays or goes to is dropped
        public void DropMors()
        {
            List<int> gone = null;
            foreach (var c in MOR.Keys)
                if (!List.Exists(o => o.Pk == PK_MOR && o.Play == c && (o.St == "play" || o.St == "walk" && o.Next == "play"))) (gone ??= new List<int>()).Add(c);
            if (gone != null) foreach (var c in gone) MOR.Remove(c);
        }
    }
}
