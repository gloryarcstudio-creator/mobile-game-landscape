// The wagtail (step U189), the prototype's updateWagtail181 in summer: by day, not in heavy rain or a storm, with the camera
// within 42, a wagtail comes (40 s in, then 70 to 130 s after each visit; 12 s when there is no place) to a free cell of shore
// within 8 of the view (no resident near) that shows on the screen. It flies in bounding (2.4 s), then runs in short dashes
// over level ground (the shore first), stops wagging its tail; now and then a midge dances ahead of it, it turns to it and
// snaps it up with a little jump. After ten dashes and stops, when a resident comes within 1.2 or the conditions end, it
// flies off. The first midge near the view goes into the chronicle with a message (again at most every 240 s). Looks only:
// its calls are not ported (a stop's chance of a call still draws the page's Math.random), nothing is saved. Positions are on
// the grid; the drawing adds the ground's warp (wdx, wdz).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Wagtail : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U632
        public const string CHRON = "wagtail1";     // «У воды впервые видели трясогузку: она качала хвостом и ловила мошек»
        public const string MIDGE_T = "У воды бегает трясогузка и ловит мошек";
        public const double SCALE = 1.5;            // WG_SC
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve;                    // eve
        public Func<double> WetK;                   // weather.k in rain or a storm, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public bool ReducedMotion;                  // reducedMotion: no bounding, no wag, a still midge
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        // WG
        public bool On, Mid, Said;
        public string St = "off";                   // off, in, run, stop, snap, out
        public int Acts, Snaps, N;
        public double Cool = 40, U, Dur = 1, X, Y, Z, Sx, Sy, Sz, Tx, Ty, Tz, Rot, Mx, My, Mz, ToastT;
        // drawn: wgD (YXZ: pitch, the turn) at the warped place, 1.5; the tail on it at (0, .062, -.05) tipped by wag; the wings
        // while it flies or snaps, 1.5 × flick wide; the midge at Midge (warped)
        public bool Shown, Flap;
        public double Pitch, Wag, Flick;
        public double[] Midge = new double[3];
        readonly LandShape land; readonly Lands lands; readonly Folk folk;

        public Wagtail(LandShape land, Lands lands, Folk folk, int seed = 189)
        {
            this.land = land; this.lands = lands; this.folk = folk;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // wgWant(): by day, not in heavy rain or a storm, the camera within 42
        bool Want() => (Eve != null ? Eve() : 0) < .6 && !((WetK != null ? WetK() : 0) > .4) && CamDist() < 42;

        // freeGround58(c)
        bool Free(int c) => !land.Cold(c) && land.Heights[c] >= 2 && land.Obj[c] == 0 && !land.Thorny(c) && land.Bld[c] == 0 && land.BridgeAt[c] == 0 && land.StairCell[c] == 0
                            && land.Rock[c] == 0 && !lands.Hidden(c);

        // wgCell(c): free shore, no resident within 1.8
        bool Shore(int c)
        {
            if (!Free(c) || !folk.IsShore(c)) return false;
            int i = c % land.W, j = c / land.W;
            return !folk.People.Exists(f => Math.Abs(f.X - i - .5) + Math.Abs(f.Z - j - .5) < 1.8);
        }

        double[] Screen(double x, double y, double z) => Project != null ? Project(x, y, z) : new double[3];

        // wgStart(): up to 20 cells of shore tried at random until one shows on the screen
        bool Start()
        {
            int ci = (int)Math.Floor(CamX()), cj = (int)Math.Floor(CamZ());
            var L = new List<int>();
            for (int j = cj - 8; j <= cj + 8; j++)
                for (int i = ci - 8; i <= ci + 8; i++)
                    if (land.Inb(i, j) && Shore(land.Idx(i, j))) L.Add(land.Idx(i, j));
            for (int q = 0; q < 20 && L.Count > 0; q++)
            {
                int k = (int)Math.Floor(Rand() * L.Count), c = L[k];
                L.RemoveAt(k);
                double cx = c % land.W + .5, cz = c / land.W + .5;
                var v = Screen(cx + TerraMath.Wdx(cx, cz), land.StandY(cx, cz), cz + TerraMath.Wdz(cx, cz));
                if (v[2] >= 1 || Math.Abs(v[0]) > .75 || Math.Abs(v[1]) > .7) continue;
                double a = Rand() * 6.283;
                On = true; St = "in"; U = 0; Dur = 2.4;
                Sx = cx + Math.Sin(a) * 6; Sy = land.StandY(cx, cz) + 1.6; Sz = cz + Math.Cos(a) * 6; Tx = cx; Ty = land.StandY(cx, cz); Tz = cz;
                Acts = 0; Snaps = 0; Mid = false; Said = false;
                X = Sx; Y = Sy; Z = Sz; Rot = Math.Atan2(Tx - Sx, Tz - Sz); N++;
                return true;
            }
            return false;
        }

        // wgRun(): a dash of .3 to .6 over level free ground (ten tries; the shore ends the search), else a stop
        void Run()
        {
            int c0 = Guide.CellAt(land, X, Z);
            double y0 = land.StandY(X, Z);
            double[] best = null;
            for (int q = 0; q < 10; q++)
            {
                double a = Rand() * 6.283, d = .3 + Rand() * .3, nx = X + Math.Sin(a) * d, nz = Z + Math.Cos(a) * d;
                int c = Guide.CellAt(land, nx, nz);
                if (!Free(c) || land.Heights[c] != land.Heights[c0] || Math.Abs(land.StandY(nx, nz) - y0) > .05) continue;
                best = new[] { nx, nz, a };
                if (folk.IsShore(c)) break;
            }
            Acts++;
            if (best == null) { St = "stop"; U = 0; Dur = .8 + Rand(); return; }
            St = "run"; U = 0; Dur = TerraMath.JsHypot(best[0] - X, best[1] - Z) / .9; Sx = X; Sz = Z; Tx = best[0]; Tz = best[1]; Rot = best[2];
        }

        // wgOut(): off 7 away and 2 up
        void Out()
        {
            double a = Rand() * 6.283;
            St = "out"; U = 0; Dur = 2.6; Sx = X; Sy = Y; Sz = Z; Tx = X + Math.Sin(a) * 7; Tz = Z + Math.Cos(a) * 7; Ty = Y + 2; Rot = a; Mid = false;
            if (TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 12 && CamDist() < 40) { this.Beep(3600, .05, .006, "sine", 4400); this.Beep(3600, .05, .006, "sine", 4400, .14); }
        }

        // updateWagtail181(dt, t)
        public void Update(double dt, double t)
        {
            if (!On)
            {
                Shown = Flap = false;
                if (!Want() || (Cool -= dt) > 0) return;
                Cool = Start() ? 70 + Rand() * 60 : 12;
                return;
            }
            if (St != "in" && St != "out" && (!Want() || Acts >= 10 || folk.People.Exists(f => Math.Abs(f.X - X) + Math.Abs(f.Z - Z) < 1.2))) Out();
            U += dt;
            double e = Math.Min(1, U / Dur), m = ReducedMotion ? 0 : 1, pitch = 0, lift = 0, wag = 0;
            bool near = TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 12 && CamDist() < 38, wing = false;
            if (St == "in" || St == "out")
            {
                double s3 = e * e * (3 - 2 * e), b = Math.Sin(e * Math.PI * 5);
                X = Sx + (Tx - Sx) * s3; Z = Sz + (Tz - Sz) * s3; Y = Sy + (Ty - Sy) * s3 + (St == "in" ? 1 - e : e) * .12 * b * m;
                wing = (St == "out" || e < .9) && b > -.2; pitch = St == "in" && e > .85 ? -.3 : .05; wag = -.15;
                if (e >= 1)
                {
                    if (St == "in") Run();
                    else { On = false; St = "off"; Shown = Flap = false; return; }
                }
            }
            else if (St == "run")
            {
                X = Sx + (Tx - Sx) * e; Z = Sz + (Tz - Sz) * e; lift = Math.Abs(Math.Sin(U * 42)) * .006 * m; pitch = -.06; wag = .1 * Math.Sin(t * 20) * m;
                if (e >= 1)
                {
                    St = "stop"; U = 0; Dur = .8 + Rand();
                    if (Rand() < .45)
                    {
                        Mid = true;
                        Mx = X + Math.Sin(Rot) * .2 + (Rand() - .5) * .1; Mz = Z + Math.Cos(Rot) * .2 + (Rand() - .5) * .1; My = land.StandY(X, Z) + .13;
                    }
                }
            }
            else if (St == "stop")
            {
                wag = .42 * Math.Sin(t * 15) * m; pitch = .05 * Math.Sin(t * 15) * m;
                if (near && Math.Floor(t * 1.2) != Math.Floor((t - dt) * 1.2) && Rand() < .4) this.Beep(4200, .03, .004, "sine", 3600);
                if (Mid)
                {
                    double da = Math.Atan2(Mx - X, Mz - Z) - Rot;
                    while (da > Math.PI) da -= 2 * Math.PI;
                    while (da < -Math.PI) da += 2 * Math.PI;
                    Rot += da * Math.Min(1, dt * 6);
                }
                if (e >= 1)
                {
                    if (Mid) { St = "snap"; U = 0; Dur = .4; Acts++; }
                    else Run();
                }
            }
            else if (St == "snap")
            {
                lift = Math.Sin(Math.PI * e) * .09 * (m != 0 ? m : .3); wing = true; pitch = -.35 * Math.Sin(Math.PI * e); wag = -.2;
                if (e > .5 && Mid)
                {
                    Mid = false; Snaps++; if (near) { this.Beep(3400, .04, .007, "sine", 4300); this.Beep(4300, .05, .007, "sine", 3200, .08); }
                    if (near && !Said)
                    {
                        Said = true;
                        if ((ChronOnce != null && ChronOnce(CHRON)) || ToastT == 0 || t - ToastT > 240) { ToastT = t; Toast?.Invoke(MIDGE_T, 3f); }
                    }
                }
                if (e >= 1) Run();
            }
            if (St != "in" && St != "out") Y = land.StandY(X, Z) + lift;
            Shown = true; Pitch = pitch; Wag = wag; Flap = wing; Flick = wing ? .3 + .7 * Math.Abs(Math.Sin(t * 18)) : 0;
            if (Mid)
            {
                double x = Mx + .025 * Math.Sin(t * 11) * m, z = Mz + .025 * Math.Cos(t * 9) * m;
                Midge = new[] { x + TerraMath.Wdx(x, z), My + .02 * Math.Sin(t * 13) * m, z + TerraMath.Wdz(x, z) };
            }
        }
    }
}
