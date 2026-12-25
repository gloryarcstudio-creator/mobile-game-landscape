// The bees of the restored apiary on the Far land (step U420), the prototype's updateApb348 (APB, apbTargets): while the old
// apiary is restored and finished and not under the clouds, by day (eve under .55), not in rain over .4, with the camera within 34
// and the view within 16 of the building, 36 bees fly from the landing boards of its six hives (in the building's frame, which
// never turns) to a flower of its bed, the linden's crown or a spot of the meadow round it and back, each on its own clock and
// speed, wobbling and hovering at the flower; the place a bee goes moves on by three with each trip. A soft two-tone hum every
// 2.5 to 5 s when the view is within 5 and the camera within 16. Looks and sound only: nothing is saved. Unity is always summer
// with full graphics, so the page's winter and fast-graphics terms drop out. Drawn: the bees as three.js matrices.
using System;
using System.Collections.Generic;
using System.Globalization;

namespace TerraMir.Core
{
    public sealed class ApiaryBees
    {
        public const int N = 36;                    // APB_N
        // APB_HV: the hives' landing boards; APB_FL: the flowers of the bed (both in the building's frame)
        public static readonly double[][] HV = { new[] { .25, -1.2 }, new[] { .95, -1.2 }, new[] { 1.6, -1.2 }, new[] { .25, -.15 }, new[] { .95, -.15 }, new[] { 1.6, -.15 } };
        static readonly double[][] FLW = { new[] { 0, .62 }, new[] { .35, .92 }, new[] { .7, .56 }, new[] { 1.05, .95 }, new[] { 1.4, .6 }, new[] { 1.72, 1.0 },
            new[] { .2, 1.3 }, new[] { .6, 1.45 }, new[] { 1.0, 1.3 }, new[] { 1.45, 1.45 }, new[] { -.1, 1.02 } };
        static readonly double[][] LIME = { new[] { -1.1, 1.3 }, new[] { -1.45, 1.05 }, new[] { -1.2, .75 }, new[] { -1.35, 1.5 } };   // the linden's crown
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve = () => 0, RainK = () => 0;   // eve; weather.k while it rains (not a storm), else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        // APB
        public double Bz = 2;
        public int Buzzes;
        public string Key = "";
        public readonly List<double[]> Fl = new List<double[]>();
        // drawn while Shown: NB bees at BeeM (at the bee, turned about y to where it flies next, size .8)
        public bool Shown;
        public int NB;
        public readonly double[][] BeeM = new double[N][];
        readonly LandShape land; readonly Lands lands; readonly Construction sites;

        public ApiaryBees(LandShape land, Lands lands, Construction sites, int seed = 348)
        {
            this.land = land; this.lands = lands; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) BeeM[k] = new double[16];
        }

        // apbTargets(P): the bed, then the linden's crown, then up to ten spots of the meadow round it
        public void Targets(double[] P)
        {
            Fl.Clear();
            foreach (var f in FLW) Fl.Add(new[] { P[0] + f[0], P[1] + .16, P[2] + f[1] });
            foreach (var f in LIME) Fl.Add(new[] { P[0] + f[0], P[1] + 1.55, P[2] + f[1] });
            for (int q = 0; q < 10; q++)
            {
                double a = q * .628 + .3, r = 2.7 + (q % 3) * .55, x = P[0] + Math.Cos(a) * r, z = P[2] + Math.Sin(a) * r;
                int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
                if (!land.Inb(i, j)) continue;
                int c = land.Idx(i, j);
                if (land.Heights[c] < 2 || land.Bld[c] != 0 || lands.Hidden(c)) continue;
                int o = land.Obj[c];
                Fl.Add(new[] { x, land.StandY(x, z) + (o == Flora.T_BUSH || o == Flora.T_TREE ? .4 : .14), z });
            }
        }

        static void Set(double[] e, double a0, double a1, double a2, double a4, double a5, double a6, double a8, double a9, double a10, double a12, double a13, double a14)
        {
            e[0] = a0; e[1] = a1; e[2] = a2; e[3] = 0; e[4] = a4; e[5] = a5; e[6] = a6; e[7] = 0;
            e[8] = a8; e[9] = a9; e[10] = a10; e[11] = 0; e[12] = a12; e[13] = a13; e[14] = a14; e[15] = 1;
        }

        // Object3D.updateMatrix with rotation (0, ry, 0) and scale sc: compose with the quaternion (0, sin ry/2, 0, cos ry/2)
        static void PutY(double[] e, double x, double y, double z, double ry, double sc)
        {
            double qy = Math.Sin(ry / 2), qw = Math.Cos(ry / 2), y2 = qy + qy, yy = qy * y2, wy = qw * y2;
            Set(e, (1 - (yy + 0)) * sc, 0, (0 - wy) * sc, 0, (1 - (0 + 0)) * sc, 0, (0 + wy) * sc, 0, (1 - (0 + yy)) * sc, x, y, z);
        }

        readonly double[] now = new double[3], soon = new double[3], hive = new double[3]; int hiveK = -1;   // step U832: the key is written only when the hives have moved
        // the bee q at time tt: from its hive's board (hx, hy, hz) out to its flower and back, once every 2π / sp s
        double[] Pos(int q, double tt, double hx, double hy, double hz, double ph, double sp, double[] o)
        {
            double a = tt * sp + ph; int cyc = (int)Math.Floor(a / 6.2832);
            var f = Fl[(q * 7 + cyc * 3) % Fl.Count];
            double u = .5 - .5 * Math.Cos(a), hov = TerraMath.SStep(.85, 1, u);
            o[0] = hx + (f[0] - hx) * u + Math.Sin(tt * 5.3 + ph) * (.04 + .05 * u) + Math.Cos(tt * 9 + q) * .06 * hov;
            o[1] = hy + (f[1] - hy) * u + Math.Sin(u * Math.PI) * .45 + Math.Sin(tt * 7 + ph) * .03;
            o[2] = hz + (f[2] - hz) * u + Math.Cos(tt * 4.7 + ph) * (.04 + .05 * u) + Math.Sin(tt * 9 + q) * .06 * hov;
            return o;
        }

        static string F2(double v) => v.ToString("F2", CultureInfo.InvariantCulture);

        // updateApb348(dt, t)
        public void Update(double dt, double t)
        {
            int k = sites.List.FindIndex(x => x.T == "apiary" && x.Done && !x.Ruin);
            var b = k >= 0 ? sites.List[k] : null;
            double[] P = b != null ? Evening.Origin(land, b, out _) : null;
            bool on = b != null && !lands.Hidden(land.Idx(b.I, b.J)) && Eve() < .55 && !(RainK() > .4) && CamDist() < 34
                && TerraMath.JsHypot(P[0] - CamX(), P[2] - CamZ()) < 16;
            if (!on) { Shown = false; NB = 0; return; }
            if (Key == null || k != hiveK || P[0] != hive[0] || P[1] != hive[1] || P[2] != hive[2])
            {
                hiveK = k; for (int q = 0; q < 3; q++) hive[q] = P[q];
                string key = k + "," + F2(P[0]) + "," + F2(P[1]) + "," + F2(P[2]);
                if (key != Key) { Key = key; Targets(P); }
            }
            int n = 0;
            for (int q = 0; q < N; q++)
            {
                var h = HV[q % 6]; double hx = P[0] + h[0], hy = P[1] + .2, hz = P[2] + h[1] + .22, ph = q * 1.37, sp = .36 + (q % 5) * .07;
                double[] p = Pos(q, t, hx, hy, hz, ph, sp, now), p2 = Pos(q, t + .05, hx, hy, hz, ph, sp, soon);
                PutY(BeeM[n++], p[0], p[1], p[2], Math.Atan2(p2[0] - p[0], p2[2] - p[2]), .8);
            }
            NB = n; Shown = n > 0;
            if ((Bz -= dt) <= 0)
            {
                Bz = 2.5 + Rand() * 2.5;
                if (TerraMath.JsHypot(P[0] - CamX(), P[2] - CamZ()) < 5 && CamDist() < 45 && CamDist() < 16)
                {
                    Buzzes++; double f = 205 + Rand() * 30;
                    Tone?.Invoke(f, .8, .006, "sawtooth", f * 1.06, 0); Tone?.Invoke(f * 1.5, .6, .003, "sawtooth", f * 1.42, .3);
                }
            }
        }
    }
}
