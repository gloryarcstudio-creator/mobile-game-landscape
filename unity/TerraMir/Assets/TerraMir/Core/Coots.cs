// Coots fight by a bank (step U216), the prototype's updateLys326, in summer, before the night (eve under .7), not in heavy rain
// or a storm, the wind under .9, with the camera within 44: 200 s in (each try 40 to 70 s apart; 360 to 600 s after a visit)
// two hundred random points 1 to 8 from the view are tried: on open water (no bridge, not hidden), on the screen, a bank within
// 4 of it (sixteen rays); of sixteen headings, those whose lane (2 back to 5 ahead, .55 to each side) is all water with both
// ends on the screen; the heading most across the view, near the view and near the bank wins. One timeline of 13 s: A swims in
// from 1.6 back, B waits facing it; both show threat (heads down, wings raised over the back), A runs at B across the water
// (body up, wings beating, feet pattering, spray every .1 s, a ring every .3 s), B turns and runs too, dives (rings), stays
// under and surfaces further on (rings); A coasts, stretches its wings, turns and swims back; both fade at the end. The first
// rush near the view goes to the chronicle, with a message. Looks only: the calls are not ported, nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Coots : IVoiced, IRustling
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U631
        public Action<double, double, double, double, double> Rustle { get; set; }
        public const string CHRON = "lys1";         // «У берега впервые подрались лысухи: одна пробежала по воде и прогнала соперницу»
        public const string FIGHT_T = "Лысухи делят воду: одна бежит по воде и гонит соперницу";
        public const double TE = 13, S = 1.3;       // LYS_TE, LYS_S
        public static readonly string[] PH = { "off", "swim", "threat", "run", "stretch", "turn", "flee", "dive", "under", "surface" };
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve;                    // eve
        public Func<double> WetK;                   // weather.k while it rains or storms, else 0
        public Func<double> WindS = () => .5;       // wind.s
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double> CamPX = () => 0, CamPZ = () => 1;   // camera.position.x, .z (the page's z)
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public Func<int, bool> NearCam;             // nearCam(c)
        public Action<double, double> Ripple;       // ripple(x, z)
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        // LYS
        public string St = "off", Ph = "off", PhB = "off";
        public double Cool = 200, T, Px, Pz, A, Dx, Dz = 1, Sh;
        public bool Said;
        public int Visits;
        public readonly double[][] Q = { new double[3], new double[3] };   // each coot's x, y (-99 when not shown), z
        readonly List<double[]> sp = new List<double[]>();                 // the spray: x, z, born, angle, reach, lift
        // drawn: the first Shown of Bird [x, y, z (warped), pitch, turn, size, wings' lift (drawn over .02), run (feet over .05),
        // the swing of the foot at -x, then at +x]; the drops [x, y, z, size]
        public int Shown;
        public readonly double[][] Bird = { new double[10], new double[10] };
        public readonly List<double[]> DropAt = new List<double[]>();
        readonly LandShape land; readonly Lands lands; readonly Construction sites;

        public Coots(LandShape land, Lands lands, Construction sites, int seed = 216)
        {
            this.land = land; this.lands = lands; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        public int Spray => sp.Count;

        // lysOk() (summer: no ice, no snow look)
        bool Ok() => (Eve != null ? Eve() : 0) < .7 && !((WetK != null ? WetK() : 0) > .2) && WindS() < .9 && CamDist() < 44;

        // lysWet(x, z): open water, not hidden, no bridge
        bool Wet(double x, double z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            if (!land.Inb(i, j)) return false;
            int c = land.Idx(i, j);
            return sites.WaterAt(c) && !lands.Hidden(c) && land.BridgeAt[c] == 0;
        }

        double[] Screen(double x, double y, double z) => Project != null ? Project(x, y, z) : new double[3];

        // lysStart(false)
        bool Start()
        {
            double px = CamPX(), pz = CamPZ(), vx = CamX() - px, vz = CamZ() - pz, vl = TerraMath.JsHypot(vx, vz);
            if (vl == 0) vl = 1;
            bool found = false; double bk = 0, bx = 0, bz = 0, ba = 0, bsh = 0;
            for (int tr = 0; tr < 200; tr++)
            {
                double a0 = Rand() * 6.283, r0 = 1 + Rand() * 7, x = CamX() + Math.Sin(a0) * r0, z = CamZ() + Math.Cos(a0) * r0;
                if (!Wet(x, z)) continue;
                var v = Screen(x, LandShape.WATER, z);
                if (v[2] >= 1 || Math.Abs(v[0]) > .6 || Math.Abs(v[1]) > .6) continue;
                double sh = 9;
                for (int q = 0; q < 16; q++)
                {
                    double b = q * .3927, sx = Math.Sin(b), sz = Math.Cos(b), d = .5;
                    while (d <= 4 && Wet(x + sx * d, z + sz * d)) d += .25;
                    if (d <= 4) sh = Math.Min(sh, d);
                }
                if (sh > 4) continue;
                for (int hh = 0; hh < 16; hh++)
                {
                    double a = hh * .3927, dx = Math.Sin(a), dz = Math.Cos(a);
                    bool ok = true;
                    for (double u = -2; u <= 5 && ok; u += .25)
                        foreach (double w in new[] { -.55, 0, .55 })
                            if (!Wet(x + dx * u - dz * w, z + dz * u + dx * w)) { ok = false; break; }
                    if (!ok) continue;
                    bool vis = true;
                    foreach (double u in new[] { -1.6, 4.7 })
                    {
                        var e = Screen(x + dx * u, LandShape.WATER, z + dz * u);
                        if (e[2] >= 1 || Math.Abs(e[0]) > .85 || Math.Abs(e[1]) > .8) vis = false;
                    }
                    if (!vis) continue;
                    double k = Math.Abs((dx * vx + dz * vz) / vl) * 3 + TerraMath.JsHypot(x + dx * 1.2 - CamX(), z + dz * 1.2 - CamZ()) * .4 + sh * .3;
                    if (!found || k < bk) { found = true; bk = k; bx = x; bz = z; ba = a; bsh = sh; }
                }
            }
            if (!found) return false;
            St = "on"; T = 0; Px = bx; Pz = bz; A = ba; Dx = Math.Sin(ba); Dz = Math.Cos(ba); Sh = bsh; Ph = "swim"; PhB = "swim"; sp.Clear(); Visits++;
            return true;
        }

        static readonly double[] KEK = { 1.5, 3.6, 6.9, 10.4 };   // when they call
        static bool Cross(double t0, double t1, double te) => t0 < te && t1 >= te;   // lysX

        // lysPose(k, t): [u, w, turn, y, pitch, wings, run, fade]; ph its phase
        public double[] Pose(int k, double t, out string ph)
        {
            double m = ReducedMotion ? .4 : 1, g = TerraMath.SStep(0, 1, t) * (1 - TerraMath.SStep(12, 13, t)), u = 0, h = 0, y = .01 + Math.Sin(t * 2.3 + k * 1.7) * .01 * m, rx = 0, th = -1, run = 0;
            ph = "swim";
            if (k == 0)
            {
                if (t < 4.5)
                {
                    u = -1.6 + .4 * TerraMath.SStep(0, 4.5, t);
                    double d = TerraMath.SStep(1.2, 1.8, t) * (1 - TerraMath.SStep(4.2, 4.5, t));
                    if (d > 0) { rx = .3 * d; th = .7 * d; y -= .012 * d; ph = "threat"; }
                }
                else if (t < 6.2) { u = -1.2 + 3.2 * TerraMath.SStep(4.5, 6.2, t); run = Math.Min(1, Math.Min((t - 4.5) / .15, (6.2 - t) / .2)); ph = "run"; }
                else if (t < 7.2) { u = 2 + .25 * TerraMath.SStep(6.2, 7.2, t); if (t > 6.6) { th = 1.1 * Math.Sin(Math.PI * (t - 6.6) / .6); ph = "stretch"; } }
                else if (t < 8.4) { u = 2.25; h = Math.PI * TerraMath.SStep(7.2, 8.4, t); ph = "turn"; }
                else { u = 2.25 - .7 * (t - 8.4) / 4.6; h = Math.PI; }
            }
            else
            {
                h = Math.PI;
                if (t < 4.55)
                {
                    u = -.2 * TerraMath.SStep(0, 4.5, t);
                    double d = TerraMath.SStep(2.4, 2.9, t) * (1 - TerraMath.SStep(4.1, 4.5, t));
                    if (d > 0) { rx = .3 * d; th = .7 * d; y -= .012 * d; ph = "threat"; }
                }
                else if (t < 6.2)
                {
                    h = Math.PI * (1 + TerraMath.SStep(4.55, 4.8, t)); u = -.2 + 3.6 * (t < 4.75 ? 0 : TerraMath.SStep(4.75, 6.2, t));
                    run = t < 4.75 ? 0 : Math.Min(1, Math.Min((t - 4.75) / .12, (6.2 - t) / .1)); ph = run > 0 ? "flee" : "turn";
                }
                else if (t < 6.6) { h = 0; double q = (t - 6.2) / .4; u = 3.4 + .15 * q; y = .01 - .25 * q * q; rx = q; ph = "dive"; }
                else if (t < 8.3) { ph = "under"; return new[] { 3.55, .06, 0, -1, 0, -1, 0, 0 }; }
                else { h = 0; double q = Math.Min(1, (t - 8.3) / .3); u = 4.3 + .4 * (t - 8.3) / 4.7; y -= .12 * (1 - q); ph = t < 8.6 ? "surface" : "swim"; }
            }
            if (run > 0) { y = .01 + .05 * run + .012 * Math.Sin(t * 31 + k) * m; rx = -.18 * run; th = (.1 + .7 * (.5 + .5 * Math.Sin(t * 24 + k * 1.3))) * run; }
            return new[] { u, k != 0 ? .06 : -.06, h, y, rx, th, run, g };
        }

        // updateLys326(dt, time)
        public void Update(double dt, double time)
        {
            if (St == "off")
            {
                if (dt > 0 && (Cool -= dt) <= 0) { Cool = 40 + Rand() * 30; if (Ok() && Start()) Cool = 360 + Rand() * 240; }
                Shown = 0; DropAt.Clear();
                return;
            }
            double t0 = T, t = T += dt, WL = LandShape.WATER, dx = Dx, dz = Dz;
            if (t >= TE) { St = "off"; Ph = PhB = "off"; sp.Clear(); Shown = 0; DropAt.Clear(); return; }
            int nb = 0;
            for (int k = 0; k < 2; k++)
            {
                var p = Pose(k, t, out string ph);
                double x = Px + dx * p[0] - dz * p[1], z = Pz + dz * p[0] + dx * p[1];
                Q[k][0] = x; Q[k][2] = z; Q[k][1] = p[7] > .002 && p[3] > -1 ? WL + p[3] : -99;
                if (k != 0) PhB = ph; else Ph = ph;
                if (p[7] <= .002 || p[3] <= -1) continue;
                var bd = Bird[nb++];
                bd[0] = x + TerraMath.Wdx(x, z); bd[1] = WL + p[3]; bd[2] = z + TerraMath.Wdz(x, z); bd[3] = p[4]; bd[4] = A + p[2]; bd[5] = p[7] * S; bd[6] = p[5]; bd[7] = p[6];
                bd[8] = Math.Sin(t * 31 + k); bd[9] = Math.Sin(t * 31 + k + Math.PI);
                if (p[6] > .05)
                {
                    if (dt > 0 && Math.Floor(t / .1) != Math.Floor(t0 / .1))
                        for (int q = 0; q < 3; q++) sp.Add(new[] { x, z, t, Rand() * 6.283, .1 + Rand() * .25, .7 + Rand() * .6 });
                    if (dt > 0 && Math.Floor(t / .3) != Math.Floor(t0 / .3)) Ripple?.Invoke(x, z);
                }
            }
            Shown = nb;
            DropAt.Clear();
            int n = 0;
            for (int q = sp.Count - 1; q >= 0; q--)
            {
                var d = sp[q];
                double tau = t - d[2];
                if (tau > .45) { sp.RemoveAt(q); continue; }
                if (tau < 0 || n >= 40) continue;
                double r = d[4] * tau / .45, xx = d[0] + Math.Sin(d[3]) * r, zz = d[1] + Math.Cos(d[3]) * r, yy = WL + d[5] * tau - 3.6 * tau * tau;
                if (yy < WL - .01) continue;
                DropAt.Add(new[] { xx + TerraMath.Wdx(xx, zz), yy, zz + TerraMath.Wdz(xx, zz), 1 - tau / .6 });
                n++;
            }
            double bx = Px + dx * 3.5 + dz * .06, bz = Pz + dz * 3.5 - dx * .06, sx = Px + dx * 4.3 + dz * .06, sz = Pz + dz * 4.3 - dx * .06;
            if (NearCam != null && NearCam(Guide.CellAt(land, Px, Pz)))   // lysSnd
            {
                foreach (double at in KEK) if (Cross(t0, t, at)) { this.Beep(1180, .05, .04, "square", 980); this.Beep(1240, .045, .035, "square", 1000, .1); }
                if (Cross(t0, t, 2.4) || Cross(t0, t, 8.7)) this.Beep(1080, .06, .04, "square", 900);
                if (Cross(t0, t, 4.5)) this.Hiss(1500, 500, 1.6, .05, .6);
                if (Cross(t0, t, 6.25) && dt > 0) { this.Beep(320, .1, .03, "sine", 150); this.Hiss(2000, 600, .25, .04, .7); }
            }
            if (Cross(t0, t, 6.25) && dt > 0) Ripple?.Invoke(bx, bz);
            if (Cross(t0, t, 6.55) && dt > 0) Ripple?.Invoke(bx + dx * .1, bz + dz * .1);
            if (Cross(t0, t, 8.3) && dt > 0) Ripple?.Invoke(sx, sz);
            if (Cross(t0, t, 8.75) && dt > 0) Ripple?.Invoke(sx + dx * .05, sz + dz * .05);
            if (!Said && Cross(t0, t, 4.6) && NearCam != null && NearCam(Guide.CellAt(land, Px, Pz)) && CamDist() < 40)
            {
                Said = true;
                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(FIGHT_T, 3.4f);
            }
        }
    }
}
