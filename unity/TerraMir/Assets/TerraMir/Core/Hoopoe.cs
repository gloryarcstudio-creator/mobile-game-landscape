// The hoopoe (step U191), the prototype's updateHoopoe194 in summer: by day, not in heavy rain or a storm, with the camera
// within 42, a hoopoe comes (30 s in, then 70 to 130 s after each visit; 12 s when there is no place) to a free cell of
// ground within 7 of the view (not the shore, no resident near) that shows on the screen. It flies in with an undulating
// flight (2.6 s), fans its crest, runs in quick little steps, probes the ground with its long bill (40% a grub, tossed up and
// swallowed; 25% of the probes fan the crest again), and every 8 to 14 s calls «уп-уп-уп» with its neck puffed. After 40 to
// 55 s, when a resident comes within 1.2 or the conditions end, it flies off, crest up. The first time near the view the
// chronicle notes it, with a message. Looks only: its calls are not ported, nothing is saved. Positions are on the grid; the
// drawing adds the ground's warp (wdx, wdz).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Hoopoe : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U630
        public const string CHRON = "hoopoe1";      // «К домам впервые прилетел удод»
        public const string CREST_T = "Удод: хохолок веером и «уп-уп-уп»";
        public const double SCALE = 1.6;            // UD_SC
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve;                    // eve
        public Func<double> RainK;                  // weather.k while it rains, else 0
        public Func<bool> Storm;                    // weather.cur === 'storm'
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public bool ReducedMotion;                  // reducedMotion: no bounding, still wings and bill
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        // UD
        public bool On, Said;
        public string St = "off";                   // off, in, crest, run, probe, toss, call, out
        public int Steps, Grubs, Calls, N;
        public double Cool = 30, U, Dur = 1, X, Y, Z, Sx, Sy, Sz, Tx, Ty, Tz, Rot, Crest, Cw, CallT = 9, Life, Max = 50;
        // drawn: udD (YXZ: pitch, the turn) at the warped place, hopY up, 1.6; the crest on it at (0, .1, .054), folded back by
        // -(1 - crest) × 1.05 and flattened to .45 + .55 × crest; the two wings at (0, .068, 0), the right one mirrored, turned
        // WingA about z, while it flies; the grub at GrubAt, turned (0, the turn, GrubUp × 6) (XYZ), 1.6
        public bool Shown, Wing, Grub;
        public double Pitch, HopY, WingA, GrubUp;
        public double[] GrubAt = new double[3];
        readonly LandShape land; readonly Lands lands; readonly Folk folk; readonly Construction sites;

        public Hoopoe(LandShape land, Lands lands, Folk folk, Construction sites, int seed = 191)
        {
            this.land = land; this.lands = lands; this.folk = folk; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // udOk(): by day, not in heavy rain or a storm, the camera within 42
        bool Ok() => (Eve != null ? Eve() : 0) < .5 && !((RainK != null ? RainK() : 0) > .3) && !(Storm != null && Storm()) && CamDist() < 42;

        // freeGround58(c)
        bool Free(int c) => !land.Cold(c) && !land.Thorny(c) && land.Heights[c] >= 2 && land.Obj[c] == 0 && land.Bld[c] == 0 && land.BridgeAt[c] == 0 && land.StairCell[c] == 0
                            && land.Rock[c] == 0 && !lands.Hidden(c);

        // udCell(c): free ground, not water or the shore, no resident within 2
        bool Ground(int c)
        {
            if (!Free(c) || sites.WaterAt(c) || folk.IsShore(c)) return false;
            int i = c % land.W, j = c / land.W;
            return !folk.People.Exists(f => Math.Abs(f.X - i - .5) + Math.Abs(f.Z - j - .5) < 2);
        }

        double[] Screen(double x, double y, double z) => Project != null ? Project(x, y, z) : new double[3];

        // udStart(): up to 20 cells tried at random until one shows on the screen
        bool Start()
        {
            int ci = (int)Math.Floor(CamX()), cj = (int)Math.Floor(CamZ());
            var L = new List<int>();
            for (int j = cj - 7; j <= cj + 7; j++)
                for (int i = ci - 7; i <= ci + 7; i++)
                    if (land.Inb(i, j) && Ground(land.Idx(i, j))) L.Add(land.Idx(i, j));
            for (int q = 0; q < 20 && L.Count > 0; q++)
            {
                int k = (int)Math.Floor(Rand() * L.Count), c = L[k];
                L.RemoveAt(k);
                double cx = c % land.W + .5, cz = c / land.W + .5;
                var v = Screen(cx + TerraMath.Wdx(cx, cz), land.StandY(cx, cz), cz + TerraMath.Wdz(cx, cz));
                if (v[2] >= 1 || Math.Abs(v[0]) > .75 || Math.Abs(v[1]) > .7) continue;
                double a = Rand() * 6.283;
                On = true; St = "in"; U = 0; Dur = 2.6;
                Sx = cx + Math.Sin(a) * 6; Sy = land.StandY(cx, cz) + 2; Sz = cz + Math.Cos(a) * 6; Tx = cx; Ty = land.StandY(cx, cz); Tz = cz;
                Steps = 0; Grubs = 0; Calls = 0; Crest = 0; Cw = 0; CallT = 6 + Rand() * 5; Life = 0; Max = 40 + Rand() * 15; Said = false;
                X = Sx; Y = Sy; Z = Sz; Rot = Math.Atan2(Tx - Sx, Tz - Sz); N++;
                return true;
            }
            return false;
        }

        // udStep(): a step of .1 onto free ground at the same height (three tries ahead, three anywhere), else a probe
        void Step()
        {
            for (int q = 0; q < 6; q++)
            {
                double a = Rot + (Rand() - .5) * (q < 3 ? 1.6 : 6.28), nx = X + Math.Sin(a) * .1, nz = Z + Math.Cos(a) * .1;
                int c = Guide.CellAt(land, nx, nz);
                if (Free(c) && !sites.WaterAt(c) && !folk.IsShore(c) && land.Heights[c] == land.Heights[Guide.CellAt(land, X, Z)])
                {
                    St = "run"; U = 0; Dur = .13; Sx = X; Sz = Z; Tx = nx; Tz = nz; Rot = a;
                    return;
                }
            }
            St = "probe"; U = 0; Dur = .75 + Rand() * .4;
        }

        // udOut(): off 8 away and 2.4 up, crest up
        void Out()
        {
            double a = Rand() * 6.283;
            St = "out"; U = 0; Dur = 3; Sx = X; Sy = Y; Sz = Z; Tx = X + Math.Sin(a) * 8; Tz = Z + Math.Cos(a) * 8; Ty = Y + 2.4; Rot = a; Cw = 1;
        }

        void Hide() { Shown = Wing = Grub = false; }

        // updateHoopoe194(dt, t)
        public void Update(double dt, double t)
        {
            if (!On)
            {
                Hide();
                if (!Ok() || (Cool -= dt) > 0) return;
                Cool = Start() ? 70 + Rand() * 60 : 12;
                return;
            }
            bool near = TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 11 && CamDist() < 38;
            Life += dt;
            if (St != "in" && St != "out" && (!Ok() || Life > Max || folk.People.Exists(f => Math.Abs(f.X - X) + Math.Abs(f.Z - Z) < 1.2)))
            {
                Out();
                if (near) { this.Beep(900, .06, .006, "square", 700); this.Beep(900, .06, .006, "square", 700, .1); }
            }
            U += dt;
            double e = Math.Min(1, U / Dur), m = ReducedMotion ? 0 : 1, pitch = 0, wing = -1, hopY = 0, grub = -1;
            if (St == "in" || St == "out")
            {
                double s3 = St == "in" ? 1 - (1 - e) * (1 - e) : e * e;
                X = Sx + (Tx - Sx) * s3; Z = Sz + (Tz - Sz) * s3;
                Y = Sy + (Ty - Sy) * s3 + (m != 0 ? Math.Abs(Math.Sin(U * 5)) * .12 * (1 - (St == "in" ? e : 0)) : 0);
                wing = St == "out" || e < .93 ? U * 11 : -1; pitch = St == "in" && e > .85 ? -.25 : .05;
                if (e >= 1)
                {
                    if (St == "in")
                    {
                        Y = Ty; St = "crest"; U = 0; Dur = 1.2; Cw = 1;
                        if (near && !Said)
                        {
                            Said = true;
                            if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(CREST_T, 3.2f);
                        }
                    }
                    else { On = false; St = "off"; Hide(); return; }
                }
            }
            else if (St == "crest")
            {
                pitch = -.1;
                if (e >= 1) { Cw = 0; Steps = 3 + (int)Math.Floor(Rand() * 3); Step(); }
            }
            else if (St == "run")
            {
                X = Sx + (Tx - Sx) * e; Z = Sz + (Tz - Sz) * e; hopY = Math.Abs(Math.Sin(Math.PI * e)) * .012 * (m != 0 ? m : .4); pitch = .12;
                if (e >= 1)
                {
                    if (--Steps > 0) Step();
                    else { St = "probe"; U = 0; Dur = .75 + Rand() * .4; }
                }
            }
            else if (St == "probe")
            {
                double ph = (e * 3) % 1;
                pitch = .95 * (m != 0 ? Math.Sin(Math.PI * Math.Min(1, ph * 1.6)) * .55 + .45 : 1);
                if (Math.Floor(e * 3) != Math.Floor(Math.Max(0, U - dt) / Dur * 3) && near) this.Beep(1600, .02, .003, "square", 1300);
                if (e >= 1)
                {
                    if (Rand() < .4) { St = "toss"; U = 0; Dur = 1; Grubs++; }
                    else if (Rand() < .25) { St = "crest"; U = 0; Dur = 1.1; Cw = 1; }
                    else { Steps = 3 + (int)Math.Floor(Rand() * 3); Step(); }
                }
            }
            else if (St == "toss")
            {
                pitch = e < .3 ? .8 - 2.6 * e : -.35 + .35 * Math.Max(0, (e - .7) / .3); grub = e;
                if (e >= 1) { Steps = 2 + (int)Math.Floor(Rand() * 3); Step(); }
            }
            else if (St == "call")
            {
                double ph = e * 3 % 1;
                pitch = .35 + (m != 0 ? .06 * Math.Sin(Math.PI * Math.Min(1, ph * 2)) : 0);
                if (e >= 1) { Steps = 3; Step(); }
            }
            if (St == "run" || St == "probe")
            {
                if ((CallT -= dt) <= 0 && St == "run" && Steps <= 1) { CallT = 8 + Rand() * 6; Calls++; St = "call"; U = 0; Dur = 1.5; if (near) for (int q = 0; q < 3; q++) this.Beep(500, .13, .011, "sine", 470, q * .45); }
            }
            if (St != "in" && St != "out") Y = land.StandY(X, Z);
            Crest = TerraMath.Clamp(Crest + TerraMath.Clamp(Cw - Crest, -dt * 2.5, dt * 5), 0, 1);
            Shown = true; Pitch = pitch; HopY = hopY;
            Wing = wing >= 0; WingA = Wing ? (m != 0 ? Math.Sin(wing) * .95 : .3) : 0;
            Grub = grub >= 0 && grub < .8;
            if (Grub)
            {
                double up = grub < .3 ? 0 : (grub - .3) / .5;
                GrubUp = up;
                GrubAt = Body(pitch, 0, .07 + .11 * up, .14 - .04 * up);
            }
            if (grub >= .75 && grub - dt < .75 && near) this.Beep(700, .05, .005, "triangle", 500);
        }

        // a point (px, py, pz) on the body at this pitch: udV.set(...).applyMatrix4(udD.matrix)
        double[] Body(double pitch, double px, double py, double pz)
        {
            double s = SCALE, vx = px * s, vy = py * s, vz = pz * s;
            double cp = Math.Cos(pitch), sp = Math.Sin(pitch), by = vy * cp - vz * sp, bz = vy * sp + vz * cp;
            double cy = Math.Cos(Rot), sy = Math.Sin(Rot);
            return new[] { X + TerraMath.Wdx(X, Z) + vx * cy + bz * sy, Y + HopY + by, Z + TerraMath.Wdz(X, Z) - vx * sy + bz * cy };
        }
    }
}
