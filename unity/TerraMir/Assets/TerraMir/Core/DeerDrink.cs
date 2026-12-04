// Red deer drinking at the mountain brook (step U424), the prototype's updateDrk356 and derDrink (DRK): when the stag (step U419)
// picks his next idle action, the cool-down is over (80 to 140 s, the first 25 s) and the brook (step U261) is shown, he may (one
// in two) lead the herd to drink: to the flat brook sample (its height within .05 of the samples 4 before and 4 after, above the
// sea) nearest him within 6, taken in grid coordinates (the brook's points less the warp); the deer take the samples 0, -5 and +5
// along the brook (the stag and the hinds) and -9 (the fawn), or 2 either way or 4 on, wherever walk68 reaches, .38 out on the
// stag's side. There they drink 7 to 11 s, plus the walk time left for the others (at most 12), turning to face the water; one
// stopped more than .6 short of its point gives up and grazes; a fright clears it all. Two rings pulse on the water at each
// drinking muzzle. The chronicle once, when they drink near the view. Looks and sound only: nothing is saved. The constructor
// gives the deer their hooks (CanDrink, LeadToDrink). Drawn: the rings as three.js matrices.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class DeerDrink
    {
        public const string CHRON = "drk356";       // «Олени Дальней земли приходят на водопой к горному ручью»
        public const string SEEN_T = "Олени спустились к горному ручью на водопой";
        public const int RINGS = 8;                 // drkRing
        public const int RING_COL = 0xf4fbff;       // drkRing (MeshBasicMaterial at .55, see-through)
        static readonly int[] OFF = { 0, -5, 5, -9 };
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public bool ReducedMotion;

        // DRK
        public double Cool = 25;
        public int N;
        public string Why = "";
        // drawn: NR rings at RingM (drkRing.count)
        public int NR;
        public readonly double[][] RingM = new double[RINGS][];
        readonly RedDeer deer; readonly Brook brook;

        public DeerDrink(RedDeer deer, Brook brook, int seed = 356)
        {
            this.deer = deer; this.brook = brook;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < RINGS; k++) RingM[k] = new double[16];
            deer.CanDrink = () => Cool <= 0 && brook.Shown;
            deer.LeadToDrink = Lead;
        }

        // drkFlat(q)
        bool Flat(int q)
        {
            var P = brook.Pts;
            return q >= 4 && q < P.Count - 4 && Math.Abs(P[q - 4][1] - P[q + 4][1]) < .05 && P[q][1] > LandShape.WATER + .05;
        }

        // drkU(q): the sample in grid coordinates
        double[] U(int q)
        {
            var P = brook.Pts; var p = P[Math.Max(0, Math.Min(P.Count - 1, q))];
            return new[] { p[0] - TerraMath.Wdx(p[0], p[2]), p[2] - TerraMath.Wdz(p[0], p[2]) };
        }

        sealed class Goal { public double Tx, Tz, X, Z; public int Q; }

        // derDrink(): the number of deer sent to drink (0: none, Why says why)
        public int Lead()
        {
            Why = ""; var P = brook.Pts;
            if (P == null || !brook.Shown) { Why = "nobrook"; return 0; }
            var D = deer.D;
            if (D.Count < RedDeer.N || deer.RunT > 0) { Why = "busy"; return 0; }
            var s = D[0]; int best = -1; double bd = 6;
            for (int q = 4; q < P.Count - 4; q++)
            {
                if (!Flat(q)) continue;
                var u = U(q); double d = TerraMath.JsHypot(u[0] - s.X, u[1] - s.Z);
                if (d < bd) { bd = d; best = q; }
            }
            if (best < 0) { Why = "far"; return 0; }
            double[] a = U(best - 2), b = U(best + 2), c = U(best);
            double fx = b[0] - a[0], fz = b[1] - a[1], side = ((s.X - c[0]) * -fz + (s.Z - c[1]) * fx) >= 0 ? 1 : -1;
            var T = new List<Goal>();
            for (int k = 0; k < D.Count; k++)
            {
                var m = D[k]; Goal g = null;
                foreach (int dq in new[] { OFF[k], OFF[k] + 2, OFF[k] - 2, OFF[k] + 4 })
                {
                    int q = best + dq;
                    if (!Flat(q)) continue;
                    double[] p = U(q), a2 = U(q - 2), b2 = U(q + 2);
                    double gx = b2[0] - a2[0], gz = b2[1] - a2[1], gl = TerraMath.JsHypot(gx, gz);
                    if (gl == 0) gl = 1;
                    double tx = p[0] - gz / gl * side * .38, tz = p[1] + gx / gl * side * .38;
                    if (deer.Walk(m.X, m.Z, tx, tz)) { g = new Goal { Tx = tx, Tz = tz, X = p[0], Z = p[1], Q = q }; break; }
                }
                if (k == 0 && g == null) { Why = "noway"; return 0; }
                T.Add(g);
            }
            int n = 0;
            for (int k = 0; k < T.Count; k++)
            {
                var g = T[k]; var m = D[k];
                m.Drink = null;
                if (g == null) continue;
                m.Tx = g.Tx; m.Tz = g.Tz; m.Br = 0; m.Drink = new RedDeer.DrinkAt { X = g.X, Z = g.Z, Q = g.Q }; n++;
            }
            N++; Cool = 80 + Rand() * 60;
            return n;
        }

        static void Set(double[] e, double a0, double a1, double a2, double a4, double a5, double a6, double a8, double a9, double a10, double a12, double a13, double a14)
        {
            e[0] = a0; e[1] = a1; e[2] = a2; e[3] = 0; e[4] = a4; e[5] = a5; e[6] = a6; e[7] = 0;
            e[8] = a8; e[9] = a9; e[10] = a10; e[11] = 0; e[12] = a12; e[13] = a13; e[14] = a14; e[15] = 1;
        }

        // updateDrk356(dt, t)
        public void Update(double dt, double t)
        {
            if (deer.K < .02 || deer.D.Count == 0 || brook.Pts == null) { NR = 0; return; }
            Cool -= dt;
            var P = brook.Pts; bool m0 = !ReducedMotion, near = false; int n = 0;
            foreach (var m in deer.D)
            {
                if (m.Br != 4 || m.Drink == null || n >= RINGS) continue;
                var p = P[Math.Max(0, Math.Min(P.Count - 1, m.Drink.Q))];
                if (TerraMath.JsHypot(p[0] - CamX(), p[2] - CamZ()) < 9 && CamDist() < 34) near = true;
                for (int r = 0; r < 2; r++)
                {
                    double k = m0 ? (t * .9 + r * .5 + m.Ph) % 1 : .5, sc = .6 + k * 2.2;
                    Set(RingM[n++], sc, 0, 0, 0, sc, 0, 0, 0, sc, p[0], p[1] + .008, p[2]);
                }
            }
            NR = n;
            if (near && deer.K > .7 && ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
        }
    }
}
