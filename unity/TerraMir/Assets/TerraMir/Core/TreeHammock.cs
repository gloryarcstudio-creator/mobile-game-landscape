// A hammock between two trees (step U553), the prototype's updateGmk281 (GMK, gmkStart, gmkOk): in the summer, by day (eve under .45),
// not in rain or a storm over .2, the wind under 1.1, the camera within 44, a free resident (nearest within 25, a way of at most 40
// steps) goes to two trees (TreePairs) and hangs a striped hammock between them. The frame: d from tree 1 to 2, n across it toward the
// camera, M the middle. The cloth is .72 long at height .26 and sags .11; ropes run to it from the trunks at .36. States: go (walking;
// the scene starts when the resident arrives) → set 1.6 s (to M + .3 n, facing it; the hammock spreads from the middle) → sit 1 s
// (turns round, sits on the edge at M + .07 n) → lie 1.2 s (turns along d and leans back to −1.45) → swing 12 s (.2 rad; a creak at each
// turn, not ported, its random kept) → rise 1.2 → up .8 → fold 1.4 (the hammock rolls in) → the resident is free. The scene ends early
// when a tree is felled. Other scenes leave its two trees alone meanwhile (Holds). The first swing near the view goes in the chronicle,
// with a message. Looks only, nothing is saved. The decor hammock of step U49 is another thing. The cloth and the ropes are given as
// three.js matrices (16 numbers, column by column, prototype coordinates).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class TreeHammock : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U632
        public const string NEXT = "gmk281";           // f.next while walking there
        public const string CHRON = "gmk1";            // «Житель впервые качался в гамаке между деревьями»
        public const string SAY = "Житель качается в гамаке";
        const double H = .36, E = .26, HALF = .36, LIE = -1.45, SITY = .17, LIEY = .2;   // GMK_H, GMK_E, GMK_L
        public static readonly string[] STATES = { "off", "go", "set", "sit", "lie", "swing", "rise", "up", "fold" };
        public Func<double> Rand;                      // Math.random
        public Func<bool> Season;                      // late spring to early autumn (null: yes; the game keeps the summer)
        public Func<double> Eve, WetK, WindS;          // eve; weather.k in rain or a storm, else 0; wind.s
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 35;
        public Func<bool> Clear;                       // no tightrope is up (null: yes)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public bool Reduced;                           // reducedMotion

        // GMK
        public string St = "off";
        public double Cool = 140, U, Dur = 1, W, Gl, Sw, Sx, Sz, Mx, Mz, Nx, Nz = 1;
        public int K, Cr = -1;
        public bool Arr, Said;
        public Folk.Person F;
        public TreePairs.Pair P;
        // drawn
        public bool On;
        public readonly double[] Cloth = new double[16];
        public readonly double[][] Rope = { new double[16], new double[16] };

        readonly LandShape land; readonly Lands lands; readonly Construction sites; readonly Folk folk; readonly TreePairs pairs;

        public TreeHammock(LandShape land, Lands lands, Construction sites, Folk folk, TreePairs pairs, int seed = 281)
        {
            this.land = land; this.lands = lands; this.sites = sites; this.folk = folk; this.pairs = pairs;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        static double SStep(double a, double b, double v) { double k = Math.Max(0, Math.Min(1, (v - a) / (b - a))); return k * k * (3 - 2 * k); }
        static double Hyp(double a, double b) => TerraMath.JsHypot(a, b);
        static double Turn(double a, double b, double k) { double d = b - a; d = Math.Atan2(Math.Sin(d), Math.Cos(d)); return a + d * k; }   // gmkTurn
        bool NearCam(int c) => Hyp(c % land.W + .5 - CamX(), c / land.W + .5 - CamZ()) < 12 && CamDist() < 40;

        // a tree the hammock hangs on
        public bool Holds(int c) => St != "off" && P != null && (P.C1 == c || P.C2 == c);

        // gmkOk
        public bool Ok() => (Season == null || Season()) && (Eve != null ? Eve() : 0) < .45 && !((WetK != null ? WetK() : 0) > .2) && (WindS != null ? WindS() : 0) < 1.1 && CamDist() < 44 && (Clear == null || Clear());

        // the folk's arrival (Folk.SceneArrive): true when it was ours
        public bool Arrive(Folk.Person f)
        {
            if (f.Next != NEXT) return false;
            f.State = "idle"; f.Next = "idle"; f.Wait = 99; if (f == F) Arr = true;
            return true;
        }

        // gmkStart
        public bool Start(bool any)
        {
            if (St != "off") return false;
            if (!any && !Ok()) return false;
            var L = pairs.Find(any); if (L.Count == 0) return false;
            var u = pairs.U();
            for (int s = 0; s < Math.Min(5, L.Count); s++)
            {
                var S = L[s]; double cx = S.Cn % land.W + .5, cz = S.Cn / land.W + .5, nx = -S.Dz, nz = S.Dx;
                if (nx * u[0] + nz * u[1] < 0) { nx = -nx; nz = -nz; }
                double mx = (S.Ax + S.Bx) / 2, mz = (S.Az + S.Bz) / 2, sx = mx + nx * .3, sz = mz + nz * .3; int sc = pairs.CellAt(sx, sz);
                if (sc < 0 || land.Bld[sc] != 0 || land.Obj[sc] != 0 && sc != S.C1 && sc != S.C2 || land.Rock[sc] != 0 || sites.WaterAt(sc) || lands.Hidden(sc)
                    || Math.Abs(land.StandY(sx, sz) - S.Y0) > .06) continue;
                var fs = new List<Folk.Person>(); foreach (var f in folk.People) if (Hyp(f.X - cx, f.Z - cz) < 25 && !folk.CutOff(folk.CellOf(f), S.Cn) && folk.SceneFree(f)) fs.Add(f);
                if (fs.Count == 0) { if (folk.Zones) continue; return false; }
                var w = fs[0]; foreach (var f in fs) if (Hyp(f.X - cx, f.Z - cz) - Hyp(w.X - cx, w.Z - cz) < 0) w = f;   // the first of the nearest, as the stable sort gives
                int goal = S.Cn; var path = folk.PathTo(folk.CellOf(w), goal, 40);
                if (path == null || path.Count > 40) continue;
                St = "go"; F = w; Arr = false; P = S; Nx = nx; Nz = nz; Mx = mx; Mz = mz; U = 0; Dur = 1; W = 0; Gl = 0; Sw = 0; Said = false; Cr = -1; K++;
                folk.Send(w, path, NEXT);
                return true;
            }
            return false;
        }

        // gmkRelease, gmkEnd
        void End()
        {
            var f = F;
            if (f != null && folk.People.Contains(f))
            {
                f.RotX = 0; f.RotZ = 0; f.SitY = 0; f.Wait = Math.Min(f.Wait, .4 + Rand() * .5);
                if (f.Next == NEXT && f.State == "walk") f.Next = "idle";
            }
            F = null; St = "off"; Cool = 360 + Rand() * 180; Gl = 0; Sw = 0; On = false;
        }
        void Next(string st, double dur) { St = st; U = 0; Dur = dur; }
        bool Standing(int c) => land.Obj[c] == Flora.T_TREE && !lands.Hidden(c);

        public void Update(double dt, double t)
        {
            if (St == "off")
            {
                if ((Cool -= dt) <= 0) { Cool = 25; if (Ok() && Start(false)) Cool = 300; }
                return;
            }
            var f = F; double m = Reduced ? .4 : 1; bool near = NearCam(P.Cn) && CamDist() < 38 && !Reduced, gone = f == null || !folk.People.Contains(f);
            if (St == "go")
            {
                if (gone || (W += dt) > 60 || !Arr && f.Next != NEXT) { End(); return; }
                if (Arr) { W = 0; Sx = f.X; Sz = f.Z; Next("set", 1.6); }
            }
            else if (gone || f.State != "idle" || !Standing(P.C1) || !Standing(P.C2)) { End(); return; }
            else f.Wait = 99;
            U += dt;
            string st = St;
            double e = Math.Min(1, U / Dur), sk = SStep(0, 1, e), fd = Math.Atan2(P.Dx, P.Dz), fn = Math.Atan2(Nx, Nz);
            double hx = Mx + Nx * .3, hz = Mz + Nz * .3, ex = Mx + Nx * .07, ez = Mz + Nz * .07, fx = Mx + P.Dx * .24, fz = Mz + P.Dz * .24;
            double ry = 0, tilt = 0, sit = 0, px = 0, pz = 0; Sw = 0;
            if (st == "set")
            {
                double k = SStep(0, .45, e); px = Sx + (hx - Sx) * k; pz = Sz + (hz - Sz) * k;
                ry = e < .45 && Hyp(hx - Sx, hz - Sz) > .03 ? Math.Atan2(hx - Sx, hz - Sz) : fn + Math.PI;
                tilt = e > .45 ? .15 * m : 0; Gl = SStep(.45, 1, e);
                if (e >= 1) Next("sit", 1);
            }
            else if (st == "sit")
            {
                px = hx + (ex - hx) * sk; pz = hz + (ez - hz) * sk; ry = Turn(fn + Math.PI, fn, SStep(0, .5, e));
                sit = SITY * SStep(.4, 1, e); tilt = -.1 * SStep(.4, 1, e);
                if (e >= 1) Next("lie", 1.2);
            }
            else if (st == "lie" || st == "rise")
            {
                double k = st == "lie" ? sk : 1 - sk; px = ex + (fx - ex) * k; pz = ez + (fz - ez) * k; ry = Turn(fn, fd, k);
                sit = SITY + (LIEY - SITY) * k; tilt = -.1 + (LIE + .1) * k;
                if (e >= 1) { if (st == "lie") Next("swing", 12); else Next("up", .8); }
            }
            else if (st == "swing")
            {
                double a = .2 * m * Math.Min(1, U / 1.5) * (1 - SStep(.9, 1, e)), ph = U * 2.1; Sw = a * Math.Sin(ph);
                px = fx + Nx * Math.Sin(Sw) * .09; pz = fz + Nz * Math.Sin(Sw) * .09; ry = fd; sit = LIEY + (1 - Math.Cos(Sw)) * .09; tilt = LIE;
                int hc = (int)Math.Floor(ph / Math.PI + .5);
                if (hc != Cr) { Cr = hc; if (near && a > .05) this.Beep(150 + Rand() * 25, .14, .005, "triangle", 128); }   // the creak
                if (!Said && e > .2 && NearCam(P.Cn)) { Said = true; if (ChronOnce == null || ChronOnce(CHRON)) Toast?.Invoke(SAY, 3.2f); }
                if (e >= 1) Next("rise", 1.2);
            }
            else if (st == "up")
            {
                px = ex + (hx - ex) * sk; pz = ez + (hz - ez) * sk; ry = Turn(fn, fn + Math.PI, sk); sit = SITY * (1 - SStep(0, .5, e)); tilt = -.1 * (1 - sk);
                if (e >= 1) Next("fold", 1.4);
            }
            else if (st == "fold")
            {
                px = hx; pz = hz; ry = fn + Math.PI; tilt = .15 * m; Gl = 1 - SStep(0, .9, e);
                if (e >= 1) { End(); return; }
            }
            if (st != "go") { f.X = px; f.Z = pz; f.Rot = ry; f.SitY = sit; f.RotX = tilt; }
            On = false; if (st == "go" || Gl <= .01) return;
            On = true;
            double y = P.Y0 + E, sa = Math.Sin(Sw), ca = Math.Cos(Sw), b = Math.Atan2(-P.Dz, P.Dx), sb = Math.Sin(b), cb = Math.Cos(b);
            double[] c0 = Wl(Mx, Mz), M = Cloth;   // rotation (Sw, b, 0) in the order YXZ, scale (Gl, 1, 1)
            M[0] = cb * Gl; M[1] = 0; M[2] = -sb * Gl; M[3] = 0;
            M[4] = sb * sa; M[5] = ca; M[6] = cb * sa; M[7] = 0;
            M[8] = sb * ca; M[9] = -sa; M[10] = cb * ca; M[11] = 0;
            M[12] = c0[0]; M[13] = y; M[14] = c0[1]; M[15] = 1;
            for (int i = 0; i < 2; i++)
            {
                int k = i == 0 ? -1 : 1;
                var t1 = k < 0 ? Wl(P.Ax + P.Dx * P.R1, P.Az + P.Dz * P.R1) : Wl(P.Bx - P.Dx * P.R2, P.Bz - P.Dz * P.R2);
                if (land.Boles != null) { int c = k < 0 ? P.C1 : P.C2; var foot = k < 0 ? Wl(P.Ax, P.Az) : Wl(P.Bx, P.Bz); land.Boles.Cling(c, Flora.Place(land, c, 1).Scale, H, k < 0 ? P.R1 : P.R2, foot[0], foot[1], ref t1[0], ref t1[1]); }      // step U1009
                var p1 = Wl(Mx + k * P.Dx * HALF * Gl, Mz + k * P.Dz * HALF * Gl);
                MushroomString.Seg(Rope[i], new[] { t1[0], P.Y0 + H, t1[1] }, new[] { p1[0], y, p1[1] }, 1);
            }
        }

        static double[] Wl(double x, double z) => new[] { x + TerraMath.Wdx(x, z), z + TerraMath.Wdz(x, z) };
    }
}
