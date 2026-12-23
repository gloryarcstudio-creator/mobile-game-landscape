// Step U137: «Тачка» (whbOk, whbMate, whbStay, kidWhb, whbCalc, whbPose, updateWhb340; the prototype's v340): one pair of
// children on a level lawn cell (lshCell). The first makes the game, its line across the view (nbU, either way: one draw), and
// waits at the start; a second joins it (more likely while someone waits). Both on the cell's clock, in legs of 10 s that turn
// about and swap roles (the barrow is the one by slot k % 2): get down (0-1, the driver lifting the feet to .11 and the barrow
// lying out like a plank), walk on the hands (1-7, two steps a second; in some legs a flop on the nose midway), collapse at the
// end (7-8.4), get up and walk to the next start (8.4-10). A child coming in slides from where it stood over a second. When
// they have played and one leaves, the other leaves too. No sounds in the port (the prototype's giggles draw Math.random).
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed partial class Kids
    {
        public const int PK_WHB = 1035;                  // h.pk 'whb': «Тачка» (step U137)
        public const string WHB_CHRON = "whb1";          // «Дети впервые играли в тачку: один шёл на руках, другой держал его за ноги»
        public const string WHB_TOAST = "Дети играют в тачку";
        public const double WHB_T = 10;                  // a leg, s

        public sealed class LiftPose { public double X, Z, Rot, Tilt, Lift, Hop; }

        // WHB: the game on its cell: the middle (Cx, Cz) and the line (Fx, Fz), playing (On), played (Was), when the first leg
        // began (T0), the leg counted (Lk) and its events (Ev: 1 the flop, 2 the collapse); where each child came in from and
        // when (P: x, z, t); worked out once a frame (Ct): each child's place (K)
        public sealed class WhbGame
        {
            public double Cx, Cz, Fx, Fz, T0, Ct = -1;
            public bool On, Was;
            public long Lk = -1;
            public int Ev;
            public readonly Dictionary<Kid, double[]> P = new Dictionary<Kid, double[]>();
            public readonly Dictionary<Kid, LiftPose> K = new Dictionary<Kid, LiftPose>();
        }

        public readonly Dictionary<int, WhbGame> WHB = new Dictionary<int, WhbGame>();
        public int WhbN, WhbL = 14;                      // whbN: legs played; whbL: how far a child goes
        public bool PlayWhb;                             // «Тачка» is on (the view's children)

        public bool WhbOk() => HoopOk();

        static double WhbSm(double x) => x <= 0 ? 0 : x >= 1 ? 1 : x * x * (3 - 2 * x);

        // whbMate(h): another child at the game or going to it
        bool WhbMate(Kid h) => List.Exists(o => o != h && o.Pk == PK_WHB && o.Play == h.Play && (o.St == "play" || o.St == "walk" && o.Next == "play"));

        // whbStay(h): the game is there, and it has not been played or the mate is still there
        public bool WhbStay(Kid h) => WHB.TryGetValue(h.Play, out var S) && (!S.Was || WhbMate(h));

        // kidWhb(h): join the one child waiting, else make a game on a free level cell
        public bool Whb(Kid h)
        {
            if (!WhbOk()) return false;
            var G = List.FindAll(o => o != h && o.Pk == PK_WHB && (o.St == "play" || o.St == "walk" && o.Next == "play"));
            if (G.Count >= 2) return false;
            if (G.Count == 1)
            {
                int g0 = G[0].Play;
                if (!WHB.TryGetValue(g0, out var S0) || S0.Was || !Go(h, x => x == g0, "play", WhbL)) return false;
            }
            else if (!Go(h, x => LshCell(x, h, false), "play", WhbL)) return false;
            int c = h.Path.Count > 0 ? h.Path[h.Path.Count - 1] : CellAt(h.X, h.Z);
            h.Play = c; h.Pk = PK_WHB;
            if (!WHB.ContainsKey(c))
            {
                NbU(out double ux, out double uz); double sd = Mr() < .5 ? 1 : -1;
                WHB[c] = new WhbGame { Cx = c % land.W + .5, Cz = c / land.W + .5, Fx = -uz * sd, Fz = ux * sd };
            }
            return true;
        }

        void Giggle() { for (int q = 0; q < 3; q++) this.Beep(860 + Voice.Luck() * 260, .09, .008, "triangle", 1250, q * .13); }   // whbGig

        // whbCalc(c, t): the pair's places worked out once a frame
        public WhbGame WhbCalc(int c, double t)
        {
            if (!WHB.TryGetValue(c, out var S)) return null;
            if (S.Ct == t) return S;
            var P = List.Where(o => o.Pk == PK_WHB && o.St == "play" && o.Play == c).OrderBy(o => o.Slot).ToList();
            S.K.Clear();
            bool near = NearCam != null && NearCam(c) && CamDist() < 36;
            foreach (var h in P) if (!S.P.ContainsKey(h)) S.P[h] = new[] { h.X, h.Z, t };
            double[] Pt(double o) => new[] { S.Cx + S.Fx * o, S.Cz + S.Fz * o };
            double Hd(double f) => Math.Atan2(S.Fx * f, S.Fz * f);
            if (P.Count < 2)
            {
                S.On = false;
                if (P.Count == 1)
                {
                    var h = P[0]; var p = Pt(-.5);
                    S.K[h] = new LiftPose { X = p[0], Z = p[1], Rot = Hd(1) + Math.Sin(t * .9 + h.Ph) * .6, Tilt = 0, Lift = 0, Hop = Math.Max(0, Math.Sin(t * 5 + h.Ph)) * .04 };
                }
            }
            else
            {
                if (!S.On) { S.On = true; S.Was = true; S.T0 = t + 1; S.Lk = -1; }
                double v = t - S.T0; long k = v < 0 ? 0 : (long)Math.Floor(v / WHB_T); double w = v < 0 ? v : v - k * WHB_T, f = k % 2 != 0 ? -1 : 1;
                var B = P[(int)(k % 2)]; var D = P[(int)(1 - k % 2)]; double hB = Hd(f);
                if (k != S.Lk)
                {
                    if (S.Lk >= 0) { WhbN++; if (near && folk.ChronOnce(WHB_CHRON)) Toast?.Invoke(WHB_TOAST, 3f); }
                    S.Lk = k; S.Ev = 0;
                }
                bool flop = TerraMath.Hash(c * .137 + k * 1.71, 5.3) < .45; double st = (w - 1) * Math.PI * 4;
                double q = -.5, bt = 0, bl = 0, bhop = 0, brot = hB, dhop = 0, dtl = 0, drot = hB; double? dq = null;
                if (w < 1)
                {
                    double e = WhbSm(w); bt = 1.58 * e; bl = .11 * e; dtl = .12 * e;
                    dhop = w < 0 ? Math.Max(0, Math.Sin(t * 5 + D.Ph)) * .03 : 0; bhop = w < 0 ? Math.Max(0, Math.Sin(t * 5 + B.Ph)) * .03 : 0;
                }
                else if (w < 7)
                {
                    double x = (w - 1) / 6, sp = x, fl = 0;
                    if (flop)
                    {
                        sp = x < .42 ? x * .5 / .42 : x < .62 ? .5 : .5 + (x - .62) * .5 / .38;
                        if (x >= .42 && x < .62) fl = Math.Min(1, Math.Min((x - .42) / .035, (.62 - x) / .05));
                    }
                    double go = 1 - fl;
                    q = -.5 + .8 * sp + .012 * Math.Sin(st) * go; bt = 1.58 + .05 * Math.Sin(st) * go + .3 * fl; bl = .11 + .012 * Math.Abs(Math.Sin(st)) * go - .05 * fl;
                    brot = hB + .07 * Math.Sin(st * .5) * go;
                    dtl = .12 * go - .14 * fl; dhop = fl != 0 ? Math.Abs(Math.Sin(t * 11 + D.Ph)) * .05 : Math.Abs(Math.Sin(st + 1)) * .02;
                    if (fl > .5 && (S.Ev & 1) == 0) { S.Ev |= 1; if (near) { this.Beep(520, .14, .02, "sine", 330); Giggle(); } }   // the flop
                }
                else if (w < 8.4)
                {
                    double e = WhbSm((w - 7) / .35); q = .3; bt = 1.58 - .13 * e; bl = .11 - .05 * e; dtl = .12 * (1 - e);
                    dhop = e > .5 ? Math.Abs(Math.Sin(t * 9 + D.Ph)) * .07 : 0; drot = hB + Math.Sin(t * 3 + D.Ph) * .3 * e;
                    if (e > .5 && (S.Ev & 2) == 0) { S.Ev |= 2; if (near) { this.Beep(140, .09, .012, "triangle", 80); Giggle(); } }   // the collapse
                }
                else
                {
                    double e1 = WhbSm((w - 8.4) / .5), e2 = WhbSm((w - 8.9) / 1.1), tr = hB + Math.PI * WhbSm((e2 - .55) / .45), wk = e2 > 0 && e2 < .95 ? Math.Abs(Math.Sin(t * 12 + B.Ph)) * .04 : 0;
                    q = .3 + .3 * e2; dq = .2 + .3 * e2; bt = 1.45 * (1 - e1); bl = .06 * (1 - e1); brot = e2 > 0 ? tr : hB; drot = e2 > 0 ? tr : hB; bhop = wk;
                    dhop = e2 > 0 && e2 < .95 ? Math.Abs(Math.Sin(t * 12 + D.Ph)) * .04 : Math.Abs(Math.Sin(t * 9 + D.Ph)) * .03 * (1 - e2);
                }
                double dqv = dq ?? q - .1;
                var pb = Pt(q * f); var pd = Pt(dqv * f);
                S.K[B] = new LiftPose { X = pb[0], Z = pb[1], Rot = brot, Tilt = bt, Lift = bl, Hop = bhop };
                S.K[D] = new LiftPose { X = pd[0], Z = pd[1], Rot = drot, Tilt = dtl, Lift = 0, Hop = dhop };
            }
            foreach (var kv in S.K)
            {
                var h = kv.Key; var R = kv.Value; var E = S.P[h]; double e = WhbSm((t - E[2]) / 1);
                if (e >= 1) continue;
                double ox = R.X - E[0], oz = R.Z - E[1];
                R.X = E[0] + ox * e; R.Z = E[1] + oz * e;
                if (Math.Sqrt(ox * ox + oz * oz) * (1 - e) > .03) { R.Rot = Math.Atan2(ox, oz); R.Hop = Math.Abs(Math.Sin(t * 12 + h.Ph)) * .04; }
                R.Tilt *= e; R.Lift *= e;
            }
            S.Ct = t;
            return S;
        }

        // whbPose: where the game puts the child; lifted when it is the barrow
        void WhbPose(Kid h, double t, int c, double cx, double cz, out double lift, out double hop)
        {
            lift = double.NaN; hop = 0;
            var S = WhbCalc(c, t);
            if (S == null || !S.K.TryGetValue(h, out var q)) { h.X = cx; h.Z = cz; return; }
            h.X = q.X; h.Z = q.Z; h.Rot = q.Rot; h.Tilt = q.Tilt;
            if (q.Lift > 0) lift = land.StandY(q.X, q.Z) + q.Lift;
            hop = q.Hop;
        }

        // updateWhb340(): a game no one plays or goes to is dropped; children who left are forgotten
        public void UpdateWhb()
        {
            List<int> gone = null;
            foreach (var kv in WHB)
            {
                int c = kv.Key;
                if (!List.Exists(o => o.Pk == PK_WHB && o.Play == c && (o.St == "play" || o.St == "walk" && o.Next == "play"))) { (gone ??= new List<int>()).Add(c); continue; }
                List<Kid> left = null;
                foreach (var h in kv.Value.P.Keys) if (h.St != "play" || h.Play != c || h.Pk != PK_WHB) (left ??= new List<Kid>()).Add(h);
                if (left != null) foreach (var h in left) kv.Value.P.Remove(h);
            }
            if (gone != null) foreach (var c in gone) WHB.Remove(c);
        }
    }
}
