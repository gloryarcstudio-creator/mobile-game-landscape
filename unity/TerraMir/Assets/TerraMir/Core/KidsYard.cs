// The children's yard games from step U120 on (the rest of Core/Kids).
// Step U120: «Море волнуется раз» (kidMor, morRoom, morPt, morCalc, morPose, updateMore246; the prototype's v246): one game at a
// time, the first child on a lawn cell (as the hoop takes) with room for it, up to three more joining. A round lasts 8 s and
// needs two: the leader stands .4 behind the middle (away from the camera) facing away while the others sway, turn and bob
// .15 towards the camera across a row (0-3.2 s); «замри!» and each figure freezes in a pose chosen by hash (its slot, the
// round); the leader turns round and walks along the row looking at each in turn (3.6-7 s); now and then (by hash) one figure
// wobbles at 5.2 s and is caught at 5.8 s, and leads the next round; 7-8 s they relax. The first game seen near the camera
// goes into the chronicle (more1) and is told. A fifth child stands in the middle; one alone waits at the leader's place.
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
