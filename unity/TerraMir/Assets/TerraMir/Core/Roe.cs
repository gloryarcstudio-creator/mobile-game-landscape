// The roe doe and her fawn (step U210), the prototype's updateRoe262, late spring and summer (seasonPos() .55 to 1.95) by day
// (eve under .8), not in heavy rain or a storm, with the camera within 42: 40 s in, then 150 to 240 s after each visit (15 s
// when there is no place), a doe walks out of the trees onto a free meadow cell within 8 of the view (not water, the shore or
// a path, no resident within 3, no bear within 7 or boars within 4) that shows on the screen and has a tree of the same height
// beside it (the far side and thick woods score best); her fawn lies curled in the grass 1.05 to 1.35 off across the screen.
// States: in (3.4 s, she walks out to her cell, head low) -> look (2 s: side-on to the camera, head up toward the bed, a thin
// call) -> rise (1 s: the fawn gets up hind first) -> run (it bounds to the nursing spot under her belly) -> nurse (5.5 s: it
// butts, its rump wiggles; she turns her head back and licks it) -> graze (4.5 s: her head down; the fawn springs two stiff
// hops ahead, spins, sniffs the grass) -> out (3.2 s: two barks, the rump patches flare, both bound away and fade; a lying
// fawn stays down and fades). A resident within 1.6 of the doe or 1.4 of the fawn, the conditions ending or a life over 55 s:
// out; the bear within 4.5 or boars within 2.5: out at once. The first time near the view the chronicle notes it, with a
// message. Looks only: the sounds are not ported (the page draws no chance for them), nothing is saved. The wild horses of the
// southern land are not ported, so they never scare her. Positions are on the grid; the drawing adds the ground's warp.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class Roe : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U632
        public const string CHRON = "roe1";         // «На опушке впервые показалась косуля с косулёнком»
        public const string FAWN_T = "Косуля вывела пятнистого косулёнка на опушку";
        public const double SC = .8, F = .62;       // KSL_SC, KSL_F (the fawn's size)
        public static readonly double[][] HIP = { new[] { -.045, .11 }, new[] { .045, .11 }, new[] { -.045, -.11 }, new[] { .045, -.11 } };   // KSL_HIP
        public static readonly string[] SEQ = { "in", "look", "rise", "run", "nurse", "graze", "out" };
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve;                    // eve
        public Func<double> WetK;                   // weather.k while it rains or storms, else 0
        public Func<double> Phase;                  // summerPhase325(): seasonPos() is 1 + it in summer
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double> CamPX = () => 0, CamPZ = () => 1;   // camera.position.x, .z (the page's z)
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public Func<double, double, double, bool> BearWithin;    // the bear about and within r of a point
        public Func<double, double, double, bool> BoarWithin;    // the boars about and within r of a point
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        // one of the two: KSL.A[0] the doe, KSL.A[1] the fawn
        public sealed class Animal
        {
            public double X, Z, Y, Rot, Pitch, S, Lie, Nk, Hd, Hy, Wig, Rf = 1, Sx, Sz;
            public readonly double[] Lg = new double[4];
        }

        // KSL
        public bool On, Said;
        public string St = "off";
        public int N, Calls, Feeds, Barks, Hops;
        public double Cool = 40, U, Dur = 1, Life, Max = 55, Dx, Dz, Gy, Ex, Ez, Bx, Bz, Nx, Nz, N2x, N2z, Hx, Hz, Frot, Side, Esc, Wp;
        public readonly Animal[] A = { new Animal(), new Animal() };
        // drawn: kslDraw for each while Shown
        public bool Shown;
        readonly LandShape land; readonly Lands lands; readonly Folk folk; readonly Construction sites;

        public Roe(LandShape land, Lands lands, Folk folk, Construction sites, int seed = 210)
        {
            this.land = land; this.lands = lands; this.folk = folk; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // kslOk(): late spring and summer, by day, not heavy rain or a storm, the camera within 42 (the meadow look)
        bool Ok()
        {
            double sp = 1 + (Phase != null ? Phase() : 0);
            return sp >= .55 && sp < 1.95 && (Eve != null ? Eve() : 0) < .8 && !((WetK != null ? WetK() : 0) > .3) && CamDist() < 42;
        }

        // freeGround58(c)
        bool Free(int c) => land.Heights[c] >= 2 && land.Obj[c] == 0 && !land.Thorny(c) && land.Bld[c] == 0 && land.BridgeAt[c] == 0 && land.StairCell[c] == 0
                            && land.Rock[c] == 0 && !lands.Hidden(c);

        // kslCell(c): free ground, not water, the shore or a path, no resident within 3
        bool Cell(int c)
        {
            if (c < 0 || !Free(c) || sites.WaterAt(c) || folk.IsShore(c) || land.Path[c] != 0 || !land.Green(c)) return false;
            int i = c % land.W, j = c / land.W;
            return !folk.People.Exists(f => Math.Abs(f.X - i - .5) + Math.Abs(f.Z - j - .5) < 3);
        }

        // lsyBeast(x, z, rb, rp, rh, 0): the bear, the boars (the wild horses are not ported)
        bool Beast(double x, double z, double rb, double rp) =>
            BearWithin != null && BearWithin(x, z, rb) || BoarWithin != null && BoarWithin(x, z, rp);

        // woodsN(c)
        int Woods(int c)
        {
            int i = c % land.W, j = c / land.W, n = 0;
            for (int y = j - 2; y <= j + 2; y++)
                for (int x = i - 2; x <= i + 2; x++)
                    if (land.Inb(x, y) && land.Obj[land.Idx(x, y)] == Flora.T_TREE) n++;
            return n;
        }

        // kslPen(x, z, u): what stands on the line to the camera
        double Pen(double x, double z, double u0, double u1)
        {
            double sc = 0;
            for (double st = .7; st <= 2.7; st += .5)
            {
                int q = Guide.CellAt(land, x + u0 * st, z + u1 * st);
                if (land.Bld[q] != 0) sc += 6;
                else if (land.Obj[q] == Flora.T_TREE) sc += 2.5;
                else if (land.Obj[q] != 0) sc += 1.5;
            }
            return sc;
        }

        double[] Screen(double x, double y, double z) => Project != null ? Project(x, y, z) : new double[3];

        // nbU(): the way from the camera's target to the camera, on the ground
        void NbU(out double ux, out double uz)
        {
            double dx = CamPX() - CamX(), dz = CamPZ() - CamZ(), l = TerraMath.JsHypot(dx, dz);
            if (l == 0) l = 1;
            ux = dx / l; uz = dz / l;
        }

        sealed class Site { public int C, Di, Dj, Sg; public double Cx, Cz, K, Bx, Bz, Sc; }

        // kslStart(false)
        bool Start()
        {
            int ci = (int)Math.Floor(CamX()), cj = (int)Math.Floor(CamZ());
            NbU(out double u0, out double u1);
            double px = -u1, pz = u0;
            var L = new List<Site>();
            double[] TW = { .3, 0, .6 }, RR = { 1.2, 1.05, 1.35 };
            for (int j = cj - 8; j <= cj + 8; j++)
                for (int i = ci - 8; i <= ci + 8; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    if (!Cell(c)) continue;
                    double cx = i + .5, cz = j + .5;
                    if (Beast(cx, cz, 7, 4)) continue;
                    var v = Screen(cx + TerraMath.Wdx(cx, cz), land.StandY(cx, cz), cz + TerraMath.Wdz(cx, cz));
                    if (v[2] >= 1 || Math.Abs(v[0]) > .6 || Math.Abs(v[1]) > .6) continue;
                    bool found = false; int bt = -1, bi = 0, bj = 0; double bk = 0;
                    for (int dj = -1; dj <= 1; dj++)
                        for (int di = -1; di <= 1; di++)
                        {
                            if (di == 0 && dj == 0 || !land.Inb(i + di, j + dj)) continue;
                            int tc = land.Idx(i + di, j + dj);
                            if (land.Obj[tc] != Flora.T_TREE || land.Heights[tc] != land.Heights[c] || lands.Hidden(tc)) continue;
                            double k = (di * u0 + dj * u1) / TerraMath.JsHypot(di, dj) - Math.Min(8, Woods(tc)) * .06;
                            if (!found || k < bk) { found = true; bk = k; bt = tc; bi = di; bj = dj; }
                        }
                    if (!found) continue;
                    bool bed = false; double bx = 0, bz = 0; int bsg = 0;
                    foreach (double tw in TW)
                        for (int sg = 1; sg >= -1 && !bed; sg -= 2)
                            foreach (double r in RR)
                            {
                                if (bed) break;
                                double vx = sg * px * Math.Cos(tw) + u0 * Math.Sin(tw), vz = sg * pz * Math.Cos(tw) + u1 * Math.Sin(tw), qx = cx + vx * r, qz = cz + vz * r;
                                int q = Guide.CellAt(land, qx, qz), mc = Guide.CellAt(land, cx + vx * r * .5, cz + vz * r * .5);
                                if (q == bt || !(q == c || Cell(q)) || !(mc == c || Cell(mc)) || land.Heights[q] != land.Heights[c] || land.Heights[mc] != land.Heights[c]
                                    || Math.Abs(land.StandY(qx, qz) - land.StandY(cx, cz)) > .05) continue;
                                var w = Screen(qx + TerraMath.Wdx(qx, qz), land.StandY(qx, qz), qz + TerraMath.Wdz(qx, qz));
                                if (w[2] >= 1 || Math.Abs(w[0]) > .75 || Math.Abs(w[1]) > .7) continue;
                                bed = true; bx = qx; bz = qz; bsg = sg;
                            }
                    if (!bed) continue;
                    double sc = bk * 2 + TerraMath.JsHypot(cx - CamX(), cz - CamZ()) * .25 + Rand() * 1.2 + Pen(cx, cz, u0, u1) + Pen(bx, bz, u0, u1) * .7;
                    L.Add(new Site { C = c, Cx = cx, Cz = cz, K = bk, Di = bi, Dj = bj, Bx = bx, Bz = bz, Sg = bsg, Sc = sc });
                }
            if (L.Count == 0) return false;
            var S = L.OrderBy(o => o.Sc).First();
            double fx = S.Sg * px, fz = S.Sg * pz, ux = u0, uz = u1, hx = S.Cx - fx * .072, hz = S.Cz - fz * .072, wx = -fx * .85 - ux * .53, wz = -fz * .85 - uz * .53,
                   wl = TerraMath.JsHypot(wx, wz);
            double ex = S.Cx + S.Di * .8, ez = S.Cz + S.Dj * .8, ax = S.Di - ux * .5, az = S.Dj - uz * .5, al = TerraMath.JsHypot(ax, az);
            if (al == 0) al = 1;
            On = true; St = "in"; U = 0; Dur = 3.4; Dx = S.Cx; Dz = S.Cz; Gy = land.StandY(S.Cx, S.Cz); Ex = ex; Ez = ez; Bx = S.Bx; Bz = S.Bz; Hx = hx; Hz = hz;
            Frot = Math.Atan2(wx / wl, wz / wl); Nx = hx - wx / wl * .225; Nz = hz - wz / wl * .225; N2x = S.Cx + fx * .45 + ux * .3; N2z = S.Cz + fz * .45 + uz * .3;
            Side = Math.Atan2(fx, fz); Esc = Math.Atan2(ax / al, az / al); Calls = Feeds = Barks = Hops = 0; Wp = 0; Life = 0; Max = 55; Said = false;
            double a0 = Math.Atan2(S.Cx - ex, S.Cz - ez);
            Set(A[0], ex, ez, a0, .3, 0, .75, -.45, ex, ez);
            Set(A[1], S.Bx, S.Bz, Math.Atan2(S.Cx - S.Bx, S.Cz - S.Bz) + .9, 0, 1, .45, -.55, 0, 0);
            N++;
            return true;
        }

        static void Set(Animal a, double x, double z, double rot, double s, double lie, double nk, double hd, double sx, double sz)
        {
            a.X = x; a.Z = z; a.Y = 0; a.Rot = rot; a.Pitch = 0; a.S = s; a.Lie = lie; a.Nk = nk; a.Hd = hd; a.Hy = 0; a.Wig = 0; a.Rf = 1; a.Sx = sx; a.Sz = sz;
            Array.Clear(a.Lg, 0, 4);
        }

        // kslWalk(a, ph, amp)
        static void Walk(Animal a, double ph, double amp)
        {
            for (int l = 0; l < 4; l++) a.Lg[l] = Math.Sin(ph + (l == 0 || l == 3 ? 0 : Math.PI)) * amp;
        }

        // kslBound(a, b, amp, stiff)
        static void Bound(Animal a, double b, double amp, bool stiff)
        {
            double s2 = Math.Sin(Math.PI * b);
            for (int l = 0; l < 4; l++) a.Lg[l] = stiff ? 0 : (l < 2 ? .35 - .95 * s2 : -.35 + .95 * s2) * amp;
            a.Pitch = stiff ? 0 : -.12 * Math.Cos(Math.PI * 2 * b) * amp;
        }

        // kslTurn(a, to, dt, k)
        static void Turn(Animal a, double to, double dt, double k)
        {
            double d = to - a.Rot;
            d = Math.Atan2(Math.Sin(d), Math.Cos(d));
            a.Rot += d * Math.Min(1, dt * k);
        }

        // the page's look(a, x, z): the head's turn toward a point, within 1.2
        static double Look(Animal a, double x, double z)
        {
            double d = Math.Atan2(x - a.X, z - a.Z) - a.Rot;
            d = Math.Atan2(Math.Sin(d), Math.Cos(d));
            return TerraMath.Clamp(d, -1.2, 1.2);
        }

        // kslOut(near)
        void Out()
        {
            St = "out"; U = 0; Dur = 3.2;
            A[0].Sx = A[0].X; A[0].Sz = A[0].Z; A[1].Sx = A[1].X; A[1].Sz = A[1].Z;
        }

        static double Sgn(double v) => v > 0 ? 1 : v < 0 ? -1 : 1;   // Math.sign(v) || 1

        // updateRoe262(dt, t)
        public void Update(double dt, double t)
        {
            if (!On)
            {
                Shown = false;
                if (!Ok() || (Cool -= dt) > 0) return;
                Cool = Start() ? 150 + Rand() * 90 : 15;
                return;
            }
            Animal D = A[0], Fw = A[1];
            NbU(out double u0, out double u1);
            bool near = TerraMath.JsHypot(Dx - CamX(), Dz - CamZ()) < 11 && CamDist() < 38;
            double m = ReducedMotion ? 0 : 1, m3 = m != 0 ? m : .3;
            Life += dt;
            if (St != "in" && St != "out" && (!Ok() || Life > Max
                || folk.People.Exists(f => TerraMath.JsHypot(f.X - D.X, f.Z - D.Z) < 1.6 || TerraMath.JsHypot(f.X - Fw.X, f.Z - Fw.Z) < 1.4))) Out();
            if (St != "out" && Beast(D.X, D.Z, 4.5, 2.5)) Out();
            U += dt;
            double e = Math.Min(1, U / Dur);
            foreach (var a in A) { a.Y = 0; a.Pitch = 0; a.Hy = 0; a.Wig = 0; a.Rf += (1 - a.Rf) * Math.Min(1, dt * 2); Array.Clear(a.Lg, 0, 4); }
            if (St == "in")
            {
                double k = e;
                D.X = D.Sx + (Dx - D.Sx) * k; D.Z = D.Sz + (Dz - D.Sz) * k; D.S = .3 + .7 * TerraMath.SStep(0, .3, e); Wp += dt * 7.5; Walk(D, Wp, .38 * m3);
                D.Y = Math.Abs(Math.Sin(Wp)) * .006 * m; D.Nk = .75 + .08 * Math.Sin(Wp * .5) * m; D.Hd = -.45;
                Fw.S = TerraMath.SStep(0, .3, e); Fw.Lie = 1; Fw.Nk = .45; Fw.Hd = -.55; Fw.Hy = 1.3;
                if (e >= 1) { St = "look"; U = 0; Dur = 2; }
            }
            else if (St == "look")
            {
                D.X = Dx; D.Z = Dz; D.S = 1; Turn(D, Side, dt, 3);
                double up = TerraMath.SStep(0, .25, e);
                D.Nk = .75 - .5 * up; D.Hd = -.45 + .3 * up; D.Hy = Look(D, Bx, Bz) * up;
                if (e >= .45 && e - dt / Dur < .45) { Calls++; if (near) { this.Beep(1350, .18, .005, "sine", 1120); this.Beep(1350, .18, .005, "sine", 1120, .3); } }
                double lift = TerraMath.SStep(.55, .95, e);
                Fw.Lie = 1; Fw.Nk = .45 - .1 * lift; Fw.Hd = -.55 + .15 * lift; Fw.Hy = 1.3 + (Look(Fw, D.X, D.Z) * .8 - 1.3) * lift;
                if (e >= 1) { St = "rise"; U = 0; Dur = 1; }
            }
            else if (St == "rise")
            {
                D.Rot = Side; D.Nk = .3; D.Hd = -.2; D.Hy = Look(D, Fw.X, Fw.Z);
                Fw.Lie = 1 - TerraMath.SStep(.15, .8, e); Fw.Pitch = .3 * TerraMath.SStep(.15, .4, e) * (1 - TerraMath.SStep(.55, .85, e));
                Fw.Nk = .4 + .2 * TerraMath.SStep(.3, .7, e); Fw.Hd = -.4;
                Turn(Fw, Math.Atan2(Nx - Fw.X, Nz - Fw.Z), dt, 4 * TerraMath.SStep(.6, 1, e)); if (near && e >= .5 && e - dt / Dur < .5) this.Beep(2100, .1, .004, "sine", 1800);
                if (e >= 1) { Fw.Lie = 0; Fw.Sx = Fw.X; Fw.Sz = Fw.Z; St = "run"; U = 0; Dur = Math.Max(.9, TerraMath.JsHypot(Nx - Fw.X, Nz - Fw.Z) / 1.2); }
            }
            else if (St == "run")
            {
                D.Rot = Side; D.Nk = .35; D.Hd = -.25; D.Hy = Look(D, Fw.X, Fw.Z);
                double k = TerraMath.SStep(0, 1, e), b = (U / .3) % 1;
                Fw.X = Fw.Sx + (Nx - Fw.Sx) * k; Fw.Z = Fw.Sz + (Nz - Fw.Sz) * k;
                Fw.Y = Math.Sin(Math.PI * b) * .05 * m3; Bound(Fw, b, m3, false);
                if (e < .8) Turn(Fw, Math.Atan2(Nx - Fw.Sx, Nz - Fw.Sz), dt, 8); else Turn(Fw, Frot, dt, 10);
                Fw.Nk = .5; Fw.Hd = -.35;
                if (e >= 1) { Fw.X = Nx; Fw.Z = Nz; St = "nurse"; U = 0; Dur = 5.5; }
            }
            else if (St == "nurse")
            {
                D.Rot = Side; Turn(Fw, Frot, dt, 10); Fw.X = Nx; Fw.Z = Nz;
                double bump = m != 0 ? Math.Max(0, Math.Sin(U * 9)) : 0;
                Fw.Nk = 1.25 + .1 * bump; Fw.Hd = -.35 - .12 * bump; Fw.Wig = Math.Sin(U * 16) * .06 * m;
                double lk = TerraMath.SStep(.22, .38, e) * (1 - TerraMath.SStep(.72, .86, e)), sd = Sgn(Math.Cos(D.Rot) * u0 - Math.Sin(D.Rot) * u1);
                D.Hy = sd * 1.25 * lk; D.Nk = .55 + .6 * lk; D.Hd = -.35 - .25 * lk + (lk > .9 && m != 0 ? .12 * Math.Sin(U * 11) : 0);
                if (Feeds == 0 && e > .15)
                {
                    Feeds = 1;
                    if (near && !Said)
                    {
                        Said = true;
                        if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(FAWN_T, 3.2f);
                    }
                }
                if (e >= 1) { Fw.Sx = Fw.X; Fw.Sz = Fw.Z; St = "graze"; U = 0; Dur = 4.5; }
            }
            else if (St == "graze")
            {
                D.Rot = Side;
                double dn = TerraMath.SStep(0, .15, e) * (1 - TerraMath.SStep(.9, 1, e));
                D.Nk = .55 + 1.9 * dn; D.Hd = -.35 - .6 * dn + (m != 0 ? .05 * Math.Sin(U * 9) * dn : 0);
                if (e < .45)
                {
                    double k = TerraMath.SStep(0, 1, e / .45), b = (e / .45 * 2) % 1;
                    Fw.X = Fw.Sx + (N2x - Fw.Sx) * k; Fw.Z = Fw.Sz + (N2z - Fw.Sz) * k; Fw.Y = Math.Sin(Math.PI * b) * .07 * m3; Bound(Fw, b, 1, true);
                    Turn(Fw, Math.Atan2(N2x - Fw.Sx, N2z - Fw.Sz), dt, 9); Fw.Nk = .4; Fw.Hd = -.3;
                    Hops = Math.Max(Hops, Math.Min(2, (int)Math.Floor(e / .45 * 2) + 1));
                }
                else if (e < .65)
                {
                    double k = (e - .45) / .2;
                    Fw.X = N2x; Fw.Z = N2z; Fw.Y = Math.Sin(Math.PI * k) * .06 * m3; Fw.Rot += dt * Math.PI / .8 * m; Fw.Nk = .4; Fw.Hd = -.3;
                    if (Hops < 3 && k > .1) Hops = 3;
                }
                else
                {
                    Fw.X = N2x; Fw.Z = N2z;
                    double sn = TerraMath.SStep(.65, .8, e);
                    Fw.Nk = .45 + 1.1 * sn; Fw.Hd = -.35 - .45 * sn; Fw.Hy = m != 0 ? Math.Sin(U * 2) * .3 * sn : 0;
                }
                if (e >= 1) Out();
            }
            else if (St == "out")
            {
                double al = TerraMath.SStep(0, .12, e);
                D.Nk = .55 - .35 * al; D.Hd = -.35 + .2 * al;
                if (e >= .04 && e - dt / Dur < .04 || e >= .3 && e - dt / Dur < .3) { Barks++; if (near) { this.Beep(380, .16, .012, "sawtooth", 190); this.Beep(260, .12, .006, "square", 150, .03); } }
                D.Rf = Math.Max(D.Rf, 1 + .8 * al); Fw.Rf = Math.Max(Fw.Rf, 1 + .8 * TerraMath.SStep(.05, .2, e));
                if (e > .12)
                {
                    double k = TerraMath.SStep(.12, 1, e), b = ((U - .38) / .36) % 1, ex = D.Sx + Math.Sin(Esc) * 7, ez = D.Sz + Math.Cos(Esc) * 7;
                    D.X = D.Sx + (ex - D.Sx) * k; D.Z = D.Sz + (ez - D.Sz) * k; Turn(D, Esc, dt, 7); D.Y = Math.Sin(Math.PI * b) * .1 * m3; Bound(D, b, m3, false); D.Nk = .3; D.Hd = -.2;
                }
                D.S = 1 - TerraMath.SStep(.78, 1, e);
                if (Fw.Lie > .5) { Fw.S = Math.Max(0, 1 - TerraMath.SStep(.5, 1, e)); Fw.Nk = .45; Fw.Hd = -.55; Fw.Hy = 1.3; }
                else if (e > .2)
                {
                    double k = TerraMath.SStep(.2, 1, e), b = ((U - .64) / .3) % 1, ex = Fw.Sx + Math.Sin(Esc + .25) * 6.5, ez = Fw.Sz + Math.Cos(Esc + .25) * 6.5;
                    Fw.X = Fw.Sx + (ex - Fw.Sx) * k; Fw.Z = Fw.Sz + (ez - Fw.Sz) * k; Turn(Fw, Esc + .25, dt, 7); Fw.Y = Math.Sin(Math.PI * b) * .07 * m3; Bound(Fw, b, m3, false);
                    Fw.Nk = .4; Fw.Hd = -.3; Fw.S = 1 - TerraMath.SStep(.8, 1, e);
                }
                if (e >= 1) { On = false; St = "off"; Shown = false; return; }
            }
            foreach (var a in A) a.Y += land.StandY(a.X, a.Z);
            Shown = true;
        }

        // kslDraw(k, a): the body's place (the warped spot), its turn (with the wiggle), pitch and size; the lying drop
        public double[] BodyAt(int k)
        {
            var a = A[k];
            return new[] { a.X + TerraMath.Wdx(a.X, a.Z), a.Y, a.Z + TerraMath.Wdz(a.X, a.Z), a.Rot + a.Wig, a.Pitch, SC * (k != 0 ? F : 1) * Math.Max(.001, a.S), a.Lie };
        }
    }
}
