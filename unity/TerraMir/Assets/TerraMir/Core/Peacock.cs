// A peacock courts a peahen (step U218), the prototype's updatePvl330, in summer, by day (eve under .6), not in heavy rain or a
// storm, the wind under .9, with the camera within 44: 240 s in (each try 40 to 70 s apart; 480 to 780 s after a visit) two
// hundred random points 1 to 8 from the view are tried: free land of level 2 or more, the bear not within 8, nothing tall within
// 4 on the camera's side, on the screen; of eight headings, those whose lane (3.8 back to 3.4 ahead, .7 to each side) is free
// land of the same level with both ends on the screen; the heading most across the view and near it wins. A 30 s timeline:
// both walk in along the lane, the hen on the camera's side; he stops, turns to the camera and fans his tail (17 long and 12
// short feathers on a pivot at the rump, from a dragging train to an upright fan), shivers it, turns slowly to and fro, turns
// to the hen and shivers at her while she pecks on and turns her back; he folds the fan and both walk off, fading. The first
// display near the view gives a message (once) and goes to the chronicle. Looks only: the calls and the rustle are not ported,
// nothing is saved.
using System;

namespace TerraMir.Core
{
    public sealed class Peacock : IVoiced, IRustling
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U632
        public Action<double, double, double, double, double> Rustle { get; set; }
        public const string CHRON = "pvl1";         // «Павлин впервые распустил хвост веером перед павой»
        public const string FAN_T = "Павлин распустил хвост пёстрым веером";
        public const double S = 1.6, TE = 30;       // PVL_S, PVL_TE
        public static readonly double[] PV = { 0, .19, -.11 };   // PVL_PV: the fan's pivot
        public const int NF = 29;                   // 17 long feathers, then 12 short
        public static readonly string[] PH = { "off", "walk", "turn", "open", "show", "court", "fold", "leave", "peck" };
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve;                    // eve
        public Func<double> WetK;                   // weather.k while it rains or storms, else 0
        public Func<double> WindS = () => .5;       // wind.s
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30, CamYaw = () => 0;
        public Func<double> CamPX = () => 0, CamPZ = () => 1;   // camera.position.x, .z (the page's z)
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public Func<int, bool> NearCam;             // nearCam(c)
        public Func<double, double, double, bool> BearWithin;    // the bear about and within r of a point
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        // PVL
        public string St = "off", Ph = "off", Ph2 = "off";
        public double Cool = 240, T, Px, Pz, A, Dx, Dz = 1, Hc, Sw = 1, Op;
        public bool Said;
        public int Visits;
        public readonly double[][] Q = { new double[3], new double[3] };   // the peacock's and the hen's x, y, z
        // drawn while Shown: the peacock at Bird [x, y, z (warped), turn, size]; his fan tilted by Tilt about x at the pivot, each
        // feather turned about z by Th, pushed back by Dz0 (the short ones) and sized Ls, Ly, Ls; the hen at Hen [x, y, z (warped),
        // pitch, turn, size] (YXZ), her head at (0, .21, .05) on her pitched by 1.35 × Peck
        public bool Shown;
        public readonly double[] Bird = new double[5], Hen = new double[6];
        public double Tilt, Peck;
        public readonly double[] Th = new double[NF], Ls = new double[NF], Ly = new double[NF], Dz0 = new double[NF];
        readonly LandShape land; readonly Lands lands; readonly Construction sites;

        public Peacock(LandShape land, Lands lands, Construction sites, int seed = 218)
        {
            this.land = land; this.lands = lands; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // pvlOk() = crpOk() (summer: no ice, no snow look)
        bool Ok() => (Eve != null ? Eve() : 0) < .6 && !((WetK != null ? WetK() : 0) > .2) && WindS() < .9 && CamDist() < 44;

        static double Wrap(double a) { while (a > Math.PI) a -= 6.283; while (a < -Math.PI) a += 6.283; return a; }   // wrap70
        static double Turn(double a, double b, double q) => a + Wrap(b - a) * q;                                       // pvlTurn
        static bool Cross(double t0, double t1, double te) => t0 < te && t1 >= te;                                     // pvlX

        // crpClear(x, z): nothing tall within 4 of the spot on the camera's side
        bool Clear(double x, double z)
        {
            double vx = Math.Sin(CamYaw()), vz = Math.Cos(CamYaw());
            int i0 = (int)Math.Floor(x), j0 = (int)Math.Floor(z);
            for (int dj = -4; dj <= 4; dj++)
                for (int di = -4; di <= 4; di++)
                {
                    int i = i0 + di, j = j0 + dj;
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j), o = land.Obj[c];
                    if (land.Bld[c] == 0 && o != Flora.T_TREE && o != Flora.T_ORCHARD && o != Flora.T_FRUIT && o != Flora.T_ARCH && o != Flora.T_BOULDER) continue;
                    double ex = i + .5 - x, ez = j + .5 - z, d = TerraMath.JsHypot(ex, ez);
                    if (d > 4.2 || d < .01) continue;
                    if ((ex * vx + ez * vz) / d > .35) return false;
                }
            return true;
        }

        // pvlLane(x, z, dx, dz, c0): free land of c0's level along the lane
        bool Lane(double x, double z, double dx, double dz, int c0)
        {
            for (double u = -3.8; u <= 3.41; u += .4)
                foreach (double w in new[] { -.7, 0, .7 })
                {
                    int i = (int)Math.Floor(x + dx * u - dz * w), j = (int)Math.Floor(z + dz * u + dx * w);
                    if (!land.Inb(i, j)) return false;
                    int c = land.Idx(i, j);
                    if (land.Heights[c] != land.Heights[c0] || land.Heights[c] < 2 || land.Obj[c] != 0 || land.Bld[c] != 0 || land.StairCell[c] != 0 || sites.WaterAt(c) || lands.Hidden(c)) return false;
                }
            return true;
        }

        double[] Screen(double x, double y, double z) => Project != null ? Project(x, y, z) : new double[3];

        // pvlStart(false)
        bool Start()
        {
            double px = CamPX(), pz = CamPZ(), vx = CamX() - px, vz = CamZ() - pz, vl = TerraMath.JsHypot(vx, vz);
            if (vl == 0) vl = 1;
            bool found = false; double bk = 0, bx = 0, bz = 0, ba = 0;
            for (int tr = 0; tr < 200; tr++)
            {
                double a0 = Rand() * 6.283, r0 = 1 + Rand() * 7, x = CamX() + Math.Sin(a0) * r0, z = CamZ() + Math.Cos(a0) * r0;
                int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
                if (!land.Inb(i, j)) continue;
                int c0 = land.Idx(i, j);
                if (land.Heights[c0] < 2 || land.Obj[c0] != 0 || land.Bld[c0] != 0 || sites.WaterAt(c0) || lands.Hidden(c0)) continue;
                if (BearWithin != null && BearWithin(x, z, 8)) continue;
                if (!Clear(x, z)) continue;
                double y0 = land.StandY(x, z);
                var v = Screen(x, y0, z);
                if (v[2] >= 1 || Math.Abs(v[0]) > .6 || Math.Abs(v[1]) > .6) continue;
                for (int hh = 0; hh < 8; hh++)
                {
                    double a = hh * .3927, dx = Math.Sin(a), dz = Math.Cos(a);
                    if (!Lane(x, z, dx, dz, c0)) continue;
                    bool vis = true;
                    foreach (double u in new[] { -2.6, 3 })
                    {
                        var e = Screen(x + dx * u, y0 + .3, z + dz * u);
                        if (e[2] >= 1 || Math.Abs(e[0]) > .85 || Math.Abs(e[1]) > .8) vis = false;
                    }
                    if (!vis) continue;
                    double k = Math.Abs((dx * vx + dz * vz) / vl) * 3 + TerraMath.JsHypot(x - CamX(), z - CamZ()) * .4;
                    if (!found || k < bk) { found = true; bk = k; bx = x; bz = z; ba = a; }
                }
            }
            if (!found) return false;
            double sx = Math.Sin(ba), sz = Math.Cos(ba), cx = CamPX() - bx, cz = CamPZ() - bz;
            St = "on"; T = 0; Px = bx; Pz = bz; A = ba; Dx = sx; Dz = sz; Hc = Wrap(Math.Atan2(cx, cz) - ba); Sw = -sz * cx + sx * cz >= 0 ? 1 : -1;
            Ph = "walk"; Ph2 = "walk"; Op = 0; Visits++;
            return true;
        }

        // pvlPose(t): [u, w, turn, open, shiver, walk, fade, u2, w2, turn2, peck, walk2]; ph and ph2 the phases
        public double[] Pose(double t, out string ph, out string ph2)
        {
            double m = ReducedMotion ? .4 : 1, hc = Hc, sw = Sw, g = TerraMath.SStep(0, 1, t) * (1 - TerraMath.SStep(28.5, 30, t));
            double hw = .5 * sw, hu0 = -1.1, hHen = Math.Atan2(-hw, hu0), hTo = Math.Atan2(hw, -hu0);
            double u = 0, h = 0, op = 0, sh = 0, wk = 0;
            ph = "walk";
            if (t < 6) { u = -2.6 + 2.6 * TerraMath.SStep(0, 6, t); wk = 1; }
            else if (t < 7.5) { h = Turn(0, hc, TerraMath.SStep(6, 7.5, t)); ph = "turn"; }
            else if (t < 17) { op = TerraMath.SStep(7.5, 9, t); h = hc + (t > 10.6 ? .55 * Math.Sin((t - 10.6) * .9) * TerraMath.SStep(10.6, 11.5, t) * m : 0); ph = op < 1 ? "open" : "show"; }
            else if (t < 19.5) { double h17 = hc + .55 * Math.Sin(6.4 * .9) * m; h = Turn(h17, hHen, TerraMath.SStep(17, 18, t)); op = 1; ph = "court"; }
            else if (t < 22.5) { op = 1 - TerraMath.SStep(19.5, 21.5, t); h = Turn(hHen, 0, TerraMath.SStep(20, 22, t)); ph = "fold"; }
            else { u = (t - 22.5) * .38; wk = 1; ph = "leave"; }
            if (t > 9 && t < 10.6 || t > 14.5 && t < 15.4 || t > 18 && t < 19.5) sh = (t > 14.5 && t < 15.4 ? .7 : 1) * m;
            double u2 = hu0, h2 = 0, pk = 0, wk2 = 0;
            ph2 = "peck";
            if (t < 6.5) { u2 = -3.4 + 2.3 * TerraMath.SStep(0, 6.5, t); wk2 = 1; ph2 = "walk"; }
            else if (t < 22.5)
            {
                double a = Math.Sin(t * 2.6), b = Math.Sin(t * .7 + 1);
                pk = b > -.3 ? Math.Pow(Math.Max(0, a), 1.5) : 0; h2 = .35 * Math.Sin(t * .3) * m;
                if (t > 16.8) h2 = Turn(h2, hTo + Math.PI, TerraMath.SStep(16.8, 17.6, t));
                if (t > 21.5) h2 = Turn(hTo + Math.PI, 0, TerraMath.SStep(21.5, 22.5, t));
            }
            else if (t < 23.5) { h2 = 0; ph2 = "turn"; }
            else { u2 = hu0 + (t - 23.5) * .42; wk2 = 1; ph2 = "walk"; }
            return new[] { u, 0, h, op, sh, wk, g, u2, hw, h2, pk, wk2 };
        }

        // updatePvl330(dt, time)
        public void Update(double dt, double time)
        {
            if (St == "off")
            {
                if (dt > 0 && (Cool -= dt) <= 0) { Cool = 40 + Rand() * 30; if (Ok() && Start()) Cool = 480 + Rand() * 300; }
                Shown = false;
                return;
            }
            double t0 = T, t = T += dt, dx = Dx, dz = Dz;
            if (t >= TE) { St = "off"; Ph = Ph2 = "off"; Shown = false; return; }
            var p = Pose(t, out string ph, out string ph2);
            Ph = ph; Ph2 = ph2; Op = p[3];
            if (p[6] <= .002) { Shown = false; return; }
            double sc = S * p[6];
            {
                double x = Px + dx * p[0] - dz * p[1], z = Pz + dz * p[0] + dx * p[1], y = land.StandY(x, z) + (p[5] != 0 ? Math.Abs(Math.Sin(t * 7)) * .012 : 0);
                Bird[0] = x + TerraMath.Wdx(x, z); Bird[1] = y; Bird[2] = z + TerraMath.Wdz(x, z); Bird[3] = A + p[2] + (p[5] != 0 ? .05 * Math.Sin(t * 7) : 0); Bird[4] = sc;
                Q[0][0] = x; Q[0][1] = y; Q[0][2] = z;
                double sh = p[4], spr = .22 + (2.9 - .22) * p[3];
                Tilt = -1.87 + (1.87 - .18) * p[3] + (sh != 0 ? .035 * Math.Sin(t * 37) * sh : 0);
                int n = 0;
                for (int r = 0; r < 2; r++)
                {
                    int N = r != 0 ? 12 : 17;
                    double ls = r != 0 ? .72 : 1 + .04 * p[3], dz0 = r != 0 ? .012 : 0;
                    for (int q = 0; q < N; q++)
                    {
                        double th = (r != 0 ? (q + .5) / N - .5 : q / (N - 1.0) - .5) * spr * (r != 0 ? .92 : 1) + (sh != 0 ? .045 * Math.Sin(t * 41 + q * 1.7) * sh : 0);
                        Th[n] = th; Ls[n] = ls; Ly[n] = ls * (1 - .06 * Math.Abs(th) / 1.45); Dz0[n] = dz0; n++;
                    }
                }
            }
            {
                double x = Px + dx * p[7] - dz * p[8], z = Pz + dz * p[7] + dx * p[8], y = land.StandY(x, z) + (p[11] != 0 ? Math.Abs(Math.Sin(t * 8)) * .01 : 0);
                Hen[0] = x + TerraMath.Wdx(x, z); Hen[1] = y; Hen[2] = z + TerraMath.Wdz(x, z); Hen[3] = .3 * p[10]; Hen[4] = A + p[9]; Hen[5] = sc * .92;
                Peck = p[10];
                Q[1][0] = x; Q[1][1] = y; Q[1][2] = z;
            }
            Shown = true;
            if (dt > 0 && NearCam != null && NearCam(Guide.CellAt(land, Px, Pz)))   // pvlSnd
            {
                if (Cross(t0, t, 3.2) || Cross(t0, t, 22.8)) { this.Beep(1150, .38, .028, "sawtooth", 700); this.Beep(1180, .42, .028, "sawtooth", 720, .5); }
                if (Cross(t0, t, 9) || Cross(t0, t, 14.5) || Cross(t0, t, 18)) this.Hiss(4200, 2600, 1.4, .03, .4);
            }
            if (!Said && Cross(t0, t, 8.2) && NearCam != null && NearCam(Guide.CellAt(land, Px, Pz)) && CamDist() < 40)
            {
                Said = true;
                if (ChronOnce != null) ChronOnce(CHRON);
                Toast?.Invoke(FAN_T, 3.2f);
            }
        }
    }
}
