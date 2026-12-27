// The lapwing (step U195), the prototype's updateLapwing196 in early summer: by day, not in heavy rain or a storm, with the camera
// within 42, a lapwing comes (25 s in, then 80 to 140 s after each visit; 12 s when there is no place) to a patch of free ground
// within 7 of the view (not water, the shore or a path, no resident within 2.5; cells with water within 3 preferred) that shows
// on the screen. It flies in (2.8 s), then stands, runs in quick steps (staying within 1.6 of its patch) and pecks. Every 10 to
// 18 s it flies a display round its patch (radius 1.8, 1.7 up, dives, side rolls and one full roll, calling); a resident within
// 2.2 of it on the ground is mobbed (it circles .85 round the resident's head, diving and calling fast, 5.5 s), at most four
// times a visit, 6 s apart. Back to the patch after each flight; it flies off when a resident stands on the patch, after 60 to
// 85 s, or when the conditions end. The first time near the view the chronicle notes it, with a message. Looks only: its calls
// are not ported, nothing is saved. Positions are on the grid; the drawing adds the ground's warp.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class Lapwing : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U630
        public const string CHRON = "lapwing1";     // «На лугу у домов поселился чибис»
        public const string DISPLAY_T = "Чибис: кувырки в небе и «чьи вы?»";
        public const double SCALE = 1.6;            // LPW_SC
        public Func<double> Rand;                   // Math.random
        public Func<double> Phase;                  // seasonPos() % 1 in summer: only before .3
        public Func<double> Eve;                    // eve
        public Func<double> RainK;                  // weather.k while it rains, else 0
        public Func<bool> Storm;                    // weather.cur === 'storm'
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public bool ReducedMotion;                  // reducedMotion: no bobbing, no rolls, still wings
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        // LPW
        public bool On, Said;
        public string St = "off";                   // off, fly, circle, stand, run, peck
        public string Mode = "";                    // a circle's kind: disp, mob
        public string Next = "";                    // where a flight ends: land, gone
        public Folk.Person Mf;                      // the resident it mobs
        public int Dir = 1, N, Steps, Displays, Mobs, Calls;
        public double Cool = 25, U, Dur = 1, X, Y, Z, Sx, Sy, Sz, Tx, Ty, Tz, Rot, Pitch, Roll, Ox, Oz, A, R0, Y0, Ct, Cdur = 1,
                      MobCool, CallT = 3, DispT = 12, Life, Max = 70, Flap;
        // drawn: lwD (YXZ: pitch, the turn, roll) at the warped place, hopY up, 1.6; the wings while it flies at (0, .07, .005),
        // the second mirrored in x, turned WingA about z
        public bool Shown, Wing;
        public double HopY, WingA;
        readonly LandShape land; readonly Lands lands; readonly Folk folk; readonly Construction sites;

        public Lapwing(LandShape land, Lands lands, Folk folk, Construction sites, int seed = 195)
        {
            this.land = land; this.lands = lands; this.folk = folk; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // lwOk(): early summer, by day, not in heavy rain or a storm, the camera within 42
        bool Ok() => (Phase != null ? Phase() : 0) < .3 && (Eve != null ? Eve() : 0) < .6 && !((RainK != null ? RainK() : 0) > .3) && !(Storm != null && Storm())
                     && CamDist() < 42;

        // freeGround58(c)
        bool Free(int c) => !land.Cold(c) && land.Heights[c] >= 2 && land.Obj[c] == 0 && !land.Thorny(c) && land.Bld[c] == 0 && land.BridgeAt[c] == 0 && land.StairCell[c] == 0
                            && land.Rock[c] == 0 && !lands.Hidden(c);

        // lwGround(c): free ground, not water or the shore
        bool Ground(int c) => c >= 0 && Free(c) && !sites.WaterAt(c) && !folk.IsShore(c);

        // lwCell(c): such ground, not a path, no resident within 2.5
        bool Cell(int c)
        {
            if (!Ground(c) || land.Path[c] != 0) return false;
            int i = c % land.W, j = c / land.W;
            return !folk.People.Exists(f => Math.Abs(f.X - i - .5) + Math.Abs(f.Z - j - .5) < 2.5);
        }

        double[] Screen(double x, double y, double z) => Project != null ? Project(x, y, z) : new double[3];

        static double Sm(double k) => k * k * (3 - 2 * k);

        // lwFlyTo(tx, ty, tz, dur, next)
        void FlyTo(double tx, double ty, double tz, double dur, string next)
        {
            St = "fly"; U = 0; Dur = dur; Sx = X; Sy = Y; Sz = Z; Tx = tx; Ty = ty; Tz = tz; Next = next;
        }

        // lwStart(): the patches round the view, scored by chance and water near, the best 24 tried until one shows on the screen
        bool Start()
        {
            int ci = (int)Math.Floor(CamX()), cj = (int)Math.Floor(CamZ());
            var L = new List<double[]>();   // cell, score
            for (int j = cj - 7; j <= cj + 7; j++)
                for (int i = ci - 7; i <= ci + 7; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    if (!Cell(c)) continue;
                    int wet = 0;
                    for (int b = -3; b <= 3 && wet == 0; b++)
                        for (int a = -3; a <= 3; a++)
                            if (land.Inb(i + a, j + b) && sites.WaterAt(land.Idx(i + a, j + b))) { wet = 1; break; }
                    L.Add(new double[] { c, Rand() + wet * .6 });
                }
            L = L.OrderByDescending(p => p[1]).ToList();   // a stable sort, as the page's
            foreach (var p in L.Take(24))
            {
                int c = (int)p[0];
                double cx = c % land.W + .5, cz = c / land.W + .5, gy = land.StandY(cx, cz);
                var v = Screen(cx + TerraMath.Wdx(cx, cz), gy, cz + TerraMath.Wdz(cx, cz));
                if (v[2] >= 1 || Math.Abs(v[0]) > .7 || Math.Abs(v[1]) > .65) continue;
                double a = Rand() * 6.283;
                On = true; Mode = ""; Ox = cx; Oz = cz; Steps = 0; Displays = 0; Mobs = 0; MobCool = 0; Calls = 0;
                CallT = 2 + Rand() * 3; DispT = 10 + Rand() * 8; Life = 0; Max = 60 + Rand() * 25; Said = false; Mf = null; Roll = 0; Pitch = 0;
                X = cx + Math.Sin(a) * 7; Z = cz + Math.Cos(a) * 7; Y = gy + 2.6;
                FlyTo(cx, gy, cz, 2.8, "land");
                N++;
                return true;
            }
            return false;
        }

        // lwStep(): a quick step of .13 onto ground at the same height (back toward the patch when farther than 1.6), else a peck
        void Step()
        {
            int h = land.Heights[Guide.CellAt(land, X, Z)];
            double home = Math.Atan2(Ox - X, Oz - Z);
            bool far = TerraMath.JsHypot(Ox - X, Oz - Z) > 1.6;
            for (int q = 0; q < 6; q++)
            {
                double a = far ? home + (Rand() - .5) * 1.2 : Rot + (Rand() - .5) * (q < 3 ? 1.8 : 6.28), nx = X + Math.Sin(a) * .13, nz = Z + Math.Cos(a) * .13;
                int c = Guide.CellAt(land, nx, nz);
                if (Ground(c) && land.Heights[c] == h) { St = "run"; U = 0; Dur = .12; Sx = X; Sz = Z; Tx = nx; Tz = nz; Rot = a; return; }
            }
            St = "peck"; U = 0; Dur = .55;
        }

        // lwCall(near): «чьи-вы»
        void Call(bool near) { Calls++; if (near) { this.Beep(1050, .08, .009, "sine", 1450); this.Beep(1500, .16, .009, "sine", 850, .11); } }

        // lwCircle(mode, cx, cz, f)
        void Circle(string mode, double cx, double cz, Folk.Person f)
        {
            double r = TerraMath.JsHypot(X - cx, Z - cz);
            St = "circle"; Mode = mode; Mf = f; Ct = 0; Cdur = mode == "disp" ? 10 : 5.5; A = Math.Atan2(X - cx, Z - cz); R0 = Math.Max(.05, r); Y0 = Y;
            Dir = Rand() < .5 ? -1 : 1; CallT = mode == "mob" ? 0 : .8;
        }

        // lwOut(): off 9 away and 3 up
        void Out()
        {
            double a = Rand() * 6.283;
            Mode = ""; Mf = null;
            FlyTo(X + Math.Sin(a) * 9, Y + 3, Z + Math.Cos(a) * 9, 3.2, "gone");
        }

        // lwLand(): back to the patch, unless a resident stands on it
        void Land()
        {
            double gy = land.StandY(Ox, Oz);
            if (folk.People.Exists(f => TerraMath.JsHypot(f.X - Ox, f.Z - Oz) < 1.5)) { Out(); return; }
            Mode = ""; Mf = null;
            double tx = Ox + (Rand() - .5) * .4, tz = Oz + (Rand() - .5) * .4;
            FlyTo(tx, gy, tz, 1.8, "land");
        }

        void Hide() { Shown = Wing = false; }

        // updateLapwing196(dt, t)
        public void Update(double dt, double t)
        {
            if (!On)
            {
                Hide();
                if (!Ok() || (Cool -= dt) > 0) return;
                Cool = Start() ? 80 + Rand() * 60 : 12;
                return;
            }
            bool near = TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 11 && CamDist() < 38, ground = St == "stand" || St == "run" || St == "peck", fly = false;
            double m = ReducedMotion ? 0 : 1;
            Life += dt; MobCool -= dt; U += dt;
            double e = Math.Min(1, U / Dur), px = X, pz = Z, py = Y, pitch = 0, roll = 0, hopY = 0, flapK = 9;
            if (ground)
            {
                DispT -= dt;
                if (!Ok() || Life > Max) { Out(); if (near) Call(true); }
                else if (MobCool <= 0 && Mobs < 4)
                {
                    Folk.Person best = null; double bd = 2.2;
                    foreach (var f in folk.People)
                    {
                        double d = TerraMath.JsHypot(f.X - X, f.Z - Z);
                        if (d < bd) { bd = d; best = f; }
                    }
                    if (best != null) { Mobs++; Circle("mob", best.X, best.Z, best); }
                }
                else if (Mobs >= 4 && folk.People.Exists(f => TerraMath.JsHypot(f.X - X, f.Z - Z) < 1.5)) Out();
            }
            if (St == "fly")
            {
                fly = true;
                double s3 = e < .5 ? 2 * e * e : 1 - 2 * (1 - e) * (1 - e);
                X = Sx + (Tx - Sx) * s3; Z = Sz + (Tz - Sz) * s3; Y = Sy + (Ty - Sy) * s3 + (Next == "land" ? Math.Sin(Math.PI * e) * .35 : 0);
                pitch = Next == "land" && e > .8 ? -.45 : .05; roll = Roll * (1 - Math.Min(1, U * 2));
                if (Next == "land" && e > .93) fly = false;
                if (e >= 1)
                {
                    if (Next == "land")
                    {
                        Y = Ty; St = "stand"; U = 0; Dur = .8 + Rand() * .8; MobCool = Math.Max(MobCool, Mobs != 0 ? 6 : 0); fly = false;
                        if (near && !Said)
                        {
                            Said = true;
                            if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(DISPLAY_T, 3.2f);
                        }
                    }
                    else { On = false; St = "off"; Hide(); return; }
                }
            }
            else if (St == "circle")
            {
                fly = true; Ct += dt;
                bool disp = Mode == "disp";
                var f = Mf;
                if (!disp && (f == null || !folk.People.Contains(f))) Land();
                else
                {
                    double cx = disp ? Ox : f.X, cz = disp ? Oz : f.Z, k0 = Math.Min(1, Ct / 1.4), k = Sm(k0), R = disp ? 1.8 : .85, r = R0 + (R - R0) * k, ct = Ct;
                    A += Dir * (disp ? 2.3 : 2.6) * dt / Math.Max(r, .5); X = cx + Math.Sin(A) * r; Z = cz + Math.Cos(A) * r;
                    double gy = land.StandY(cx, cz);
                    double H = disp ? gy + 1.7 + (m != 0 ? .55 * Math.Sin(ct * 1.9) + .25 * Math.Sin(ct * 4.3) : 0) : gy + 1.05 + (m != 0 ? .42 * Math.Sin(ct * 3.4) : 0);
                    Y = Y0 + (H - Y0) * k;
                    roll = -Dir * .45 + (disp && m != 0 ? 1.1 * Math.Sin(ct * 2.7) * k : 0);
                    if (disp && m != 0 && ct > 4 && ct < 4.8) { double q = (ct - 4) / .8; roll += 6.283 * q * q * (3 - 2 * q); }
                    flapK = disp ? 8 : 11;
                    if ((CallT -= dt) <= 0) { CallT = disp ? 1.5 + Rand() * 1.2 : .75 + Rand() * .45; Call(near); }
                    if (Ct >= Cdur) Land();
                }
            }
            else if (St == "stand")
            {
                pitch = m != 0 ? .04 * Math.Sin(U * 3) : 0;
                if (e >= 1)
                {
                    if (DispT <= 0) { DispT = 10 + Rand() * 8; Displays++; Circle("disp", Ox, Oz, null); }
                    else if (Rand() < .6) { Steps = 2 + (int)Math.Floor(Rand() * 3); Step(); }
                    else { St = "peck"; U = 0; Dur = .55; }
                }
            }
            else if (St == "run")
            {
                X = Sx + (Tx - Sx) * e; Z = Sz + (Tz - Sz) * e; hopY = Math.Abs(Math.Sin(Math.PI * e)) * .01 * (m != 0 ? m : .4); pitch = .1;
                if (e >= 1)
                {
                    if (--Steps > 0) Step();
                    else
                    {
                        string st = Rand() < .5 ? "peck" : "stand";
                        double dur = Rand() < .5 ? .55 : .5 + Rand();
                        St = st; U = 0; Dur = dur;
                    }
                }
            }
            else if (St == "peck")
            {
                pitch = .85 * Math.Sin(Math.PI * e); if (e >= .5 && e - dt / Dur < .5 && near) this.Beep(1500, .02, .003, "square", 1200);
                if (e >= 1) { St = "stand"; U = 0; Dur = .5 + Rand() * .9; }
            }
            if (St == "stand" || St == "run" || St == "peck") Y = land.StandY(X, Z);
            double dx = X - px, dz = Z - pz;
            if (TerraMath.JsHypot(dx, dz) > 1e-4 && St != "peck" && St != "stand") Rot = Math.Atan2(dx, dz);
            if (St == "circle") pitch = TerraMath.Clamp(-(Y - py) / Math.Max(dt, 1e-3) * .3, -.55, .55);
            Pitch = pitch; Roll = roll;
            Shown = true; HopY = hopY; Wing = fly;
            if (!fly) return;
            double f0 = Flap; Flap += dt * flapK; WingA = m != 0 ? Math.Sin(Flap) * .85 : .35;
            if (Mode == "disp" && near && Math.Sin(f0) > 0 && Math.Sin(Flap) <= 0) this.Beep(170, .07, .003, "sawtooth", 110);
        }
    }
}
