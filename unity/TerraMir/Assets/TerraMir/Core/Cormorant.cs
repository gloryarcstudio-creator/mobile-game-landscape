// The cormorant (step U193), the prototype's updateCormorant199 in summer: by day, not in a heavy storm, with the camera within
// 42, a cormorant comes (40 s in, then 100 to 180 s after each visit; 20 s when there is no bank) to the best low bank within 8
// of a point 2 from the view toward the camera: free shore ground less than .5 above the water, with three or more cells of
// open water straight out from it, on the screen, no boulder on it, no path on it or beside it, nothing tall toward the camera,
// no resident within 2.5 (the nearest, with more water and a little chance, wins). It flies in over the water (2.8 s) and
// stands drying its wings, spread and slowly lifting; folds them, hops in, swims low, dives (3 to 5 s under), comes up (55%
// with a fish it swallows, head back), two or three times, then swims back, climbs out and dries again. After 60 to 85 s, when
// the conditions end, its bank goes or a resident comes within .9 of its perch, it flies off. The first time near the view the
// chronicle notes it, with a message. Looks only: its sounds are not ported, nothing is saved. On the bank the drawing adds the
// ground's warp; in the water and in the air it does not.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class Cormorant : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U631
        public const string CHRON = "cormorant1";   // «На берегу у домов сушил крылья баклан»
        public const string DRY_T = "Баклан сушит крылья и ныряет за рыбой";
        public const double SCALE = 1.7;            // BKL_SC
        static readonly int[][] DIRS = { new[] { 1, 0 }, new[] { -1, 0 }, new[] { 0, 1 }, new[] { 0, -1 } };
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve;                    // eve
        public Func<double> StormK;                 // weather.k in a storm, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double> CamPX = () => 0, CamPZ = () => 1;   // camera.position.x, .z (the page's z)
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public Action<double, double> Ripple;       // ripple(x, z): rings on the water
        public bool ReducedMotion;                  // reducedMotion: no bobbing, still wings, no lift
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        // BKL
        public bool On, Said;
        public string St = "off";                   // off, fly, dry, fold, enter, swim, dive, under, up, gulp, climb
        public string Next = "";                    // where a flight ends: land, gone
        public int S = -1, Qx, Qz = 1, Nw = 3, Dives, Fishes, Goal = 2, N;   // q: turned to doubles before it is negated (the page's -0)
        public double Cool = 40, U, Dur = 1, Gy, X, Y, Z, Sx, Sy, Sz, Tx, Ty, Tz, Rot, Flap, Fish, Life, Max = 70, Rip, WingK;
        public double[] Pe = new double[2];
        // drawn: bkD (YXZ: pitch, the turn) at its place (warped on the bank), 1.7; the wings at (0, .095, 0), the second
        // mirrored in x, turned WingA about z (Wing 1: flapping); or at (0, .1, -.005) turned Lift × Spread about z and
        // -1.25 × Spread about x, .25 + .75 × Spread wide (Wing 2: spread to dry); the fish at (0, .158, .16), turned π/2 about y,
        // scaled by Fish
        public bool Shown, Warped;
        public int Wing;
        public double Pitch, WingA, Spread, Lift;
        readonly LandShape land; readonly Lands lands; readonly Folk folk; readonly Construction sites;

        public Cormorant(LandShape land, Lands lands, Folk folk, Construction sites, int seed = 193)
        {
            this.land = land; this.lands = lands; this.folk = folk; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // bkOk(): by day, not in a heavy storm, the camera within 42
        bool Ok() => (Eve != null ? Eve() : 0) < .6 && !((StormK != null ? StormK() : 0) > .3) && CamDist() < 42;

        // wsBank(c): free land by the water, less than .5 above it
        bool Bank(int c, double wy)
        {
            if (land.Obj[c] != 0 || land.Bld[c] != 0 || land.StairCell[c] != 0 || land.BridgeAt[c] != 0 || lands.Hidden(c) || !folk.IsShore(c)) return false;
            return land.StandY(c % land.W + .5, c / land.W + .5) - wy < .5;
        }

        // bkSeen(c, ux, uz): nothing tall (a building, a tree, a boulder) between the cell and the camera
        bool Seen(int c, double ux, double uz)
        {
            int i = c % land.W, j = c / land.W;
            for (double st = .7; st <= 3.2; st += .5)
            {
                int q = Guide.CellAt(land, i + .5 + ux * st, j + .5 + uz * st);
                if (land.Bld[q] != 0 || land.Obj[q] == Flora.T_TREE || land.Rock[q] != 0) return false;
            }
            return true;
        }

        bool PathBeside(int i, int j)
        {
            foreach (var q in DIRS) if (land.Inb(i + q[0], j + q[1]) && land.Path[land.Idx(i + q[0], j + q[1])] != 0) return true;
            return false;
        }

        double[] Screen(double x, double y, double z) => Project != null ? Project(x, y, z) : new double[3];

        static double Sm(double k) { k = TerraMath.Clamp(k, 0, 1); return k * k * (3 - 2 * k); }

        void Rings(double x, double z) => Ripple?.Invoke(x, z);

        // bkFly(tx, ty, tz, dur, next)
        void Fly(double tx, double ty, double tz, double dur, string next)
        {
            St = "fly"; U = 0; Dur = dur; Sx = X; Sy = Y; Sz = Z; Tx = tx; Ty = ty; Tz = tz; Next = next;
        }

        // bkWpt(along, side): a point out over the water from the perch
        double[] Wpt(double along, double side)
        {
            double a = TerraMath.Clamp(along, .55, Nw - .6);
            return new[] { Pe[0] + Qx * a + Qz * side, Pe[1] + Qz * a + Qx * side };
        }

        // bkStart(wy)
        bool Start(double wy)
        {
            double tx = CamX(), tz = CamZ(), dx = CamPX() - tx, dz = CamPZ() - tz, dd = TerraMath.JsHypot(dx, dz);
            if (dd == 0) dd = 1;
            double px = tx + dx / dd * 2, pz = tz + dz / dd * 2;
            var L = new List<double[]>();   // score, bank, direction, depth
            for (int j = (int)Math.Floor(pz) - 8; j <= (int)Math.Floor(pz) + 8; j++)
                for (int i = (int)Math.Floor(px) - 8; i <= (int)Math.Floor(px) + 8; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    if (!Bank(c, wy) || land.Rock[c] != 0 || !Seen(c, dx / dd, dz / dd) || folk.People.Exists(f => TerraMath.JsHypot(f.X - i - .5, f.Z - j - .5) < 2.5)
                        || PathBeside(i, j) || land.Path[c] != 0) continue;
                    for (int d = 0; d < 4; d++)
                    {
                        int qi = DIRS[d][0], qj = DIRS[d][1], wi = i + qi, wj = j + qj;
                        if (!land.Inb(wi, wj) || !sites.WaterAt(land.Idx(wi, wj))) continue;
                        int n = 1;
                        while (n < 5 && land.Inb(wi + qi * n, wj + qj * n) && sites.WaterAt(land.Idx(wi + qi * n, wj + qj * n))) n++;
                        if (n < 3) continue;
                        var v = Screen(i + .5 + TerraMath.Wdx(i + .5, j + .5), land.StandY(i + .5, j + .5), j + .5 + TerraMath.Wdz(i + .5, j + .5));
                        if (v[2] >= 1 || Math.Abs(v[0]) > .75 || Math.Abs(v[1]) > .7) continue;
                        L.Add(new double[] { TerraMath.JsHypot(i + .5 - px, j + .5 - pz) - n * .5 + Rand(), c, d, n });
                    }
                }
            if (L.Count == 0) return false;
            L = L.OrderBy(e => e[0]).ToList();   // a stable sort, as the page's
            var b = L[0];
            int s = (int)b[1], si = s % land.W, sj = s / land.W;
            Qx = DIRS[(int)b[2]][0]; Qz = DIRS[(int)b[2]][1];
            double pex = si + .5 + Qx * .32, pez = sj + .5 + Qz * .32, gy = land.StandY(pex, pez), side = Rand() < .5 ? 1 : -1;
            On = true; S = s; Nw = (int)b[3]; Pe = new[] { pex, pez }; Gy = gy; Dives = 0; Fishes = 0; Goal = 2 + (int)Math.Floor(Rand() * 2); Life = 0;
            Max = 60 + Rand() * 25; Said = false; Fish = 0; WingK = 0; Rot = Math.Atan2(-(double)Qx, -(double)Qz);
            X = pex + Qx * 6 + Qz * side * 2; Z = pez + Qz * 6 + Qx * side * 2; Y = wy + .7;
            Fly(pex, gy, pez, 2.8, "land");
            N++;
            return true;
        }

        // bkOut(wy): off over the water, 9 away and 2.6 above it
        void Out(double wy)
        {
            double a = (Rand() - .5) * 1.4, ang = Math.Atan2(Qx, Qz) + a;
            Fish = 0;
            Fly(X + Math.Sin(ang) * 9, wy + 2.6, Z + Math.Cos(ang) * 9, 3.4, "gone");
        }

        // bkSwimTo(p, dur)
        void SwimTo(double[] p, double dur) { St = "swim"; U = 0; Dur = dur; Sx = X; Sz = Z; Tx = p[0]; Tz = p[1]; }

        void Hide() { Shown = false; Wing = 0; }

        // updateCormorant199(dt, t), wy the water's height
        public void Update(double dt, double t, double wy)
        {
            if (!On)
            {
                Hide();
                if (!Ok() || (Cool -= dt) > 0) return;
                Cool = Start(wy) ? 100 + Rand() * 80 : 20;
                return;
            }
            bool near = TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 13 && CamDist() < 40, show = true, rip = false;
            double m = ReducedMotion ? 0 : 1;
            Life += dt; U += dt;
            double e = Math.Min(1, U / Dur), px = X, pz = Z, pitch = 0;
            int wing = 0;
            if (St != "fly" && (!sites.WaterAt(land.Idx(S % land.W + Qx, S / land.W + Qz)) || !Bank(S, wy))) Out(wy);
            if (St == "fly")
            {
                double s3 = e < .5 ? 2 * e * e : 1 - 2 * (1 - e) * (1 - e);
                X = Sx + (Tx - Sx) * s3; Z = Sz + (Tz - Sz) * s3; Y = Sy + (Ty - Sy) * s3 + (Next == "land" ? Math.Sin(Math.PI * e) * .25 : 0);
                wing = 1; pitch = Next == "land" && e > .82 ? -.45 : .05;
                if (e >= 1)
                {
                    if (Next == "land")
                    {
                        Y = Gy; St = "dry"; U = 0; Dur = 7 + Rand() * 3; Rot = Math.Atan2(-(double)Qx, -(double)Qz) + (Rand() - .5) * .8;
                        if (near) this.Beep(140, .22, .008, "sawtooth", 100);
                        if (near && !Said)
                        {
                            Said = true;
                            if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(DRY_T, 3.2f);
                        }
                    }
                    else { On = false; St = "off"; Hide(); return; }
                }
            }
            else if (St == "dry")
            {
                X = Pe[0]; Z = Pe[1]; Y = Gy; pitch = -.55; wing = 2; WingK = Math.Min(1, WingK + dt / .6);
                if (folk.People.Exists(f => TerraMath.JsHypot(f.X - Pe[0], f.Z - Pe[1]) < .9)) { WingK = 0; Out(wy); }
                else if (e >= 1) { St = "fold"; U = 0; Dur = .5; }
            }
            else if (St == "fold")
            {
                pitch = -.55 + .2 * e; wing = 2; WingK = Math.Max(0, 1 - e);
                if (e >= 1)
                {
                    WingK = 0;
                    if (Life > Max || !Ok()) Out(wy);
                    else
                    {
                        var p = Wpt(.55, 0);
                        St = "enter"; U = 0; Dur = .9; Sx = X; Sy = Y; Sz = Z; Tx = p[0]; Tz = p[1];
                        Rot = Math.Atan2(Qx, Qz);
                    }
                }
            }
            else if (St == "enter")
            {
                X = Sx + (Tx - Sx) * e; Z = Sz + (Tz - Sz) * e; Y = Sy + (wy - .09 - Sy) * e + Math.Sin(Math.PI * e) * .12; pitch = -.35 + .45 * e;
                if (e >= 1)
                {
                    Rings(X, Z); if (near) this.Beep(220, .12, .007, "sine", 120);
                    double along = 1 + Rand() * 1.5, side = (Rand() - .5) * 1.2;
                    SwimTo(Wpt(along, side), 2 + Rand() * 1.5);
                }
            }
            else if (St == "swim")
            {
                double k = Sm(e);
                X = Sx + (Tx - Sx) * k; Z = Sz + (Tz - Sz) * k; Y = wy - .09 + (m != 0 ? Math.Sin(t * 2.6) * .006 : 0); pitch = -.12; rip = true;
                if (e >= 1)
                {
                    if (Dives >= Goal)
                    {
                        double d = TerraMath.JsHypot(X - Pe[0], Z - Pe[1]);
                        if (d < .75) { St = "climb"; U = 0; Dur = .8; Sx = X; Sy = Y; Sz = Z; Rot = Math.Atan2(Pe[0] - X, Pe[1] - Z); }
                        else SwimTo(Wpt(.55, 0), 2.2);
                    }
                    else { St = "dive"; U = 0; Dur = .55; Sx = X; Sz = Z; Rings(X, Z); }
                }
            }
            else if (St == "dive")
            {
                X = Sx + Math.Sin(Rot) * .18 * e; Z = Sz + Math.Cos(Rot) * .18 * e;
                Y = wy - .09 + .09 * Math.Sin(Math.PI * Math.Min(1, e * 1.6)) - .22 * Sm((e - .45) / .55); pitch = -.4 + 1.7 * Sm(e);
                if (e >= 1)
                {
                    Rings(X, Z); if (near) this.Beep(260, .08, .006, "sine", 140);
                    double along = .8 + Rand() * (Nw - 1.4), side = (Rand() - .5) * 1.4;
                    var p = Wpt(along, side);
                    St = "under"; U = 0; Dur = 3 + Rand() * 2; Sx = X; Sz = Z; Tx = p[0]; Tz = p[1];
                }
            }
            else if (St == "under")
            {
                show = false; X = Sx + (Tx - Sx) * e; Z = Sz + (Tz - Sz) * e; Y = wy - .3;
                if (e >= 1)
                {
                    St = "up"; U = 0; Dur = .45; Dives++; Fish = Rand() < .55 ? 1 : 0;
                    if (Fish != 0) Fishes++;
                    Rings(X, Z); Rot = Rand() * 6.283; if (near) this.Beep(320, .06, .005, "sine", 220);
                }
            }
            else if (St == "up")
            {
                Y = wy - .3 + .21 * Sm(e); pitch = 1 - 1.2 * Sm(e);
                if (e >= 1)
                {
                    if (Fish > 0) { St = "gulp"; U = 0; Dur = 1.7; }
                    else { double along = .8 + Rand() * (Nw - 1.4), side = (Rand() - .5) * 1.2; SwimTo(Wpt(along, side), 1.5 + Rand()); }
                }
            }
            else if (St == "gulp")
            {
                Y = wy - .09; pitch = -.75 * Sm(e / .3) * (1 - Sm((e - .85) / .15)); Fish = e < .3 ? 1 : Math.Max(0, 1 - (e - .3) / .5);
                if (near && e > .3 && e - dt / Dur <= .3) this.Beep(180, .1, .006, "triangle", 120);
                if (near && e > .8 && e - dt / Dur <= .8) this.Beep(120, .08, .006, "sine", 90);
                if (e >= 1) { Fish = 0; double along = .8 + Rand() * (Nw - 1.4), side = (Rand() - .5) * 1.2; SwimTo(Wpt(along, side), 1.5 + Rand()); }
            }
            else if (St == "climb")
            {
                double k = Sm(e);
                X = Sx + (Pe[0] - Sx) * k; Z = Sz + (Pe[1] - Sz) * k; Y = Sy + (Gy - Sy) * k + Math.Sin(Math.PI * e) * .1; pitch = -.6 * Math.Sin(Math.PI * e); wing = e < .7 ? 1 : 0;
                if (e >= 1) { St = "dry"; U = 0; Dur = 5 + Rand() * 3; Dives = 0; Goal = 2 + (int)Math.Floor(Rand() * 2); Rot = Math.Atan2(-(double)Qx, -(double)Qz) + (Rand() - .5) * .8; }
            }
            if (St == "fly" || St == "swim" || St == "enter")
            {
                double mx = X - px, mz = Z - pz;
                if (TerraMath.JsHypot(mx, mz) > 1e-4) Rot = Math.Atan2(mx, mz);
            }
            if (rip && (Rip -= dt) <= 0) { Rip = 1.1; Rings(X, Z); }
            if (!show) { Hide(); return; }
            Shown = true; Warped = St == "dry" || St == "fold"; Pitch = pitch; Wing = 0;
            if (wing == 1) { Flap += dt * 9; Wing = 1; WingA = m != 0 ? Math.Sin(Flap) * .85 : .3; }
            else if (wing == 2 && WingK > .02) { Wing = 2; Spread = Sm(WingK); Lift = .22 + (m != 0 ? .07 * Math.Sin(t * 1.7) : 0); }
        }
    }
}
