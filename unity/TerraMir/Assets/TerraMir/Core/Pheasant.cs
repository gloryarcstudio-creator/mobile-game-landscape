// The pheasant (step U196), the prototype's updatePheasant227, all year: by day, not in heavy rain or a storm, with the camera
// within 42, a pheasant comes (35 s in, then 80 to 150 s after each visit; 14 s when there is no place) out of a tree onto a
// free cell of ground within 8 of the view (not water, the shore or a path, no resident within 2.5) that shows on the screen
// and has a tree beside it at the same height: the tree on the far side from the camera, the cell near the view with nothing
// on the line to the camera scoring best. It walks out of the tree (3.2 s, growing in, the head bobbing), stands tall and
// looks (1 s), walks in short steps of .07 (kept within 1.6 of its cell) and pecks three times; every 9 to 14 s it rises and
// crows «кох-кох» with a whirr of its wings against the body. After 45 to 60 s, when a resident comes within 1.3 or the
// conditions end, it flushes: a short run, a steep climb away from the camera with fast wing beats, a low glide, gone 9 away.
// The first time near the view the chronicle notes it, with a message. Looks only: its calls are not ported, nothing is
// saved. Positions are on the grid; the drawing adds the ground's warp (wdx, wdz).
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class Pheasant : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U630
        public const string CHRON = "pheasant1";    // «У опушки впервые показался фазан»
        public const string KOK_T = "Фазан у опушки: «кох-кох» и шумный взлёт";
        public const double SCALE = 2.4;            // FZN_SC
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve;                    // eve
        public Func<double> RainK;                  // weather.k while it rains, else 0
        public Func<bool> Storm;                    // weather.cur === 'storm'
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double> CamPX = () => 0, CamPZ = () => 1;   // camera.position.x, .z (the page's z)
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public bool ReducedMotion;                  // reducedMotion: no bobbing, still wings
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        // FZN
        public bool On, Said;
        public string St = "off";                   // off, in, look, walk, peck, crow, out
        public int N, Steps, Pecks, Calls, Flush;
        public double Cool = 35, U, Dur = 1, X, Y, Z, Sx, Sy, Sz, Tx, Ty, Tz, Hx, Hz, Rot, CallT = 9, Life, Max = 50;
        // drawn: fzD (YXZ: pitch, the turn) at the warped place, HopY up, 2.4 × Sc; the two wings on it at (0, .07, .005), the
        // right one mirrored, turned WingA about z, while it beats or glides
        public bool Shown, Wing;
        public double Pitch, HopY, Sc, WingA;
        readonly LandShape land; readonly Lands lands; readonly Folk folk; readonly Construction sites;

        public Pheasant(LandShape land, Lands lands, Folk folk, Construction sites, int seed = 196)
        {
            this.land = land; this.lands = lands; this.folk = folk; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // fzOk(): by day, not in a storm or heavy rain, the camera within 42 (the meadow: not the jungle or sand)
        bool Ok() => (Eve != null ? Eve() : 0) < .55 && !(Storm != null && Storm()) && !((RainK != null ? RainK() : 0) > .3) && CamDist() < 42;

        // freeGround58(c)
        bool Free(int c) => !land.Hot(c) && land.Heights[c] >= 2 && land.Obj[c] == 0 && !land.Thorny(c) && land.Bld[c] == 0 && land.BridgeAt[c] == 0 && land.StairCell[c] == 0
                            && land.Rock[c] == 0 && !lands.Hidden(c);

        // fzCell(c): free ground, not water, the shore or a path, no resident within 2.5
        bool Ground(int c)
        {
            if (!Free(c) || sites.WaterAt(c) || folk.IsShore(c) || land.Path[c] != 0) return false;
            int i = c % land.W, j = c / land.W;
            return !folk.People.Exists(f => Math.Abs(f.X - i - .5) + Math.Abs(f.Z - j - .5) < 2.5);
        }

        double[] Screen(double x, double y, double z) => Project != null ? Project(x, y, z) : new double[3];

        // nbU(): the way from the camera's target to the camera, on the ground
        void NbU(out double ux, out double uz)
        {
            double dx = CamPX() - CamX(), dz = CamPZ() - CamZ(), l = TerraMath.JsHypot(dx, dz);
            if (l == 0) l = 1;
            ux = dx / l; uz = dz / l;
        }

        // fzStart(): every cell within 8 scored, the lowest taken (a stable sort, as the page's)
        bool Start()
        {
            int ci = (int)Math.Floor(CamX()), cj = (int)Math.Floor(CamZ());
            NbU(out double u0, out double u1);
            var L = new List<double[]>();   // score, cell, di, dj
            for (int j = cj - 8; j <= cj + 8; j++)
                for (int i = ci - 8; i <= ci + 8; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    if (!Ground(c)) continue;
                    double cx = i + .5, cz = j + .5;
                    var v = Screen(cx + TerraMath.Wdx(cx, cz), land.StandY(cx, cz), cz + TerraMath.Wdz(cx, cz));
                    if (v[2] >= 1 || Math.Abs(v[0]) > .72 || Math.Abs(v[1]) > .68) continue;
                    bool found = false; int bi = 0, bj = 0; double bk = 0;
                    for (int dj = -1; dj <= 1; dj++)
                        for (int di = -1; di <= 1; di++)
                        {
                            if (di == 0 && dj == 0 || !land.Inb(i + di, j + dj)) continue;
                            int tc = land.Idx(i + di, j + dj);
                            if (land.Obj[tc] != Flora.T_TREE || land.Heights[tc] != land.Heights[c] || lands.Hidden(tc)) continue;
                            double k = (di * u0 + dj * u1) / TerraMath.JsHypot(di, dj);
                            if (!found || k < bk) { found = true; bk = k; bi = di; bj = dj; }
                        }
                    if (!found) continue;
                    double sc = bk * 2 + TerraMath.JsHypot(cx - CamX(), cz - CamZ()) * .25 + Rand() * 1.5;
                    for (double st = .7; st <= 2.7; st += .5)
                    {
                        int q = Guide.CellAt(land, cx + u0 * st, cz + u1 * st);
                        if (land.Bld[q] != 0) sc += 6;
                        else if (land.Obj[q] == Flora.T_TREE) sc += 2.5;
                        else if (land.Obj[q] != 0) sc += 1.5;
                    }
                    L.Add(new double[] { sc, c, bi, bj });
                }
            if (L.Count == 0) return false;
            var b = L.OrderBy(o => o[0]).First();
            int s = (int)b[1];
            double tx = s % land.W + .5, tz = s / land.W + .5, sx = tx + b[2] * .75, sz = tz + b[3] * .75, y = land.StandY(tx, tz);
            On = true; St = "in"; U = 0; Dur = 3.2; Sx = sx; Sy = y; Sz = sz; Tx = tx; Ty = y; Tz = tz; Hx = tx; Hz = tz; X = sx; Y = y; Z = sz;
            Rot = Math.Atan2(tx - sx, tz - sz); Steps = 0; Pecks = 0; Calls = 0; Flush = 0; CallT = 5 + Rand() * 4; Life = 0; Max = 45 + Rand() * 15; Said = false;
            N++;
            return true;
        }

        // fzStep(): a step of .07 onto free ground at the same height within 1.6 of its cell (four tries ahead, four anywhere),
        // else a peck
        void Step()
        {
            for (int q = 0; q < 8; q++)
            {
                double a = Rot + (Rand() - .5) * (q < 4 ? 1.4 : 6.28), nx = X + Math.Sin(a) * .07, nz = Z + Math.Cos(a) * .07;
                int c = Guide.CellAt(land, nx, nz);
                if (TerraMath.JsHypot(nx - Hx, nz - Hz) < 1.6 && Free(c) && !sites.WaterAt(c) && !folk.IsShore(c)
                    && land.Heights[c] == land.Heights[Guide.CellAt(land, X, Z)])
                {
                    St = "walk"; U = 0; Dur = .22; Sx = X; Sz = Z; Tx = nx; Tz = nz; Rot = a;
                    return;
                }
            }
            St = "peck"; U = 0; Dur = 1.1;
        }

        // fzWhirr(near, n): the page draws a random pitch for each of the n wing notes when near (and not reducedMotion)
        void Whirr(bool near, int n, double at)
        {
            if (!near || ReducedMotion) return;
            for (int q = 0; q < n; q++) this.Beep(70 + Rand() * 25, .022, .009, "square", 55, at + q * .034);
        }

        // fzKok(near, n): «ко-кок»
        void Kok(bool near, int n) { if (near) for (int q = 0; q < n; q++) this.Beep(1050 - q * 40, .08, .013, "sawtooth", 760, q * .13); }

        // fzOut(near): away from the camera, 9 off and 1.6 up
        void Out(bool near)
        {
            NbU(out double u0, out double u1);
            double a = Math.Atan2(-u0, -u1) + (Rand() - .5) * 1.2;
            St = "out"; U = 0; Dur = 3.4; Sx = X; Sy = Y; Sz = Z; Tx = X + Math.Sin(a) * 9; Tz = Z + Math.Cos(a) * 9; Ty = Y + 1.6; Rot = a;
            Flush++;
            Kok(near, 3); Whirr(near, 14, .05);
        }

        void Hide() { Shown = Wing = false; }

        // updatePheasant227(dt, t)
        public void Update(double dt, double t)
        {
            if (!On)
            {
                Hide();
                if (!Ok() || (Cool -= dt) > 0) return;
                Cool = Start() ? 80 + Rand() * 70 : 14;
                return;
            }
            bool near = TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 11 && CamDist() < 38;
            Life += dt;
            if (St != "in" && St != "out" && (!Ok() || Life > Max || folk.People.Exists(f => Math.Abs(f.X - X) + Math.Abs(f.Z - Z) < 1.3))) Out(near);
            U += dt;
            double e = Math.Min(1, U / Dur), m = ReducedMotion ? 0 : 1, pitch = 0, wing = 0, hop = 0, sc = 1;
            bool winged = false;
            if (St == "in")
            {
                X = Sx + (Tx - Sx) * e; Z = Sz + (Tz - Sz) * e; Y = land.StandY(X, Z); sc = .35 + .65 * TerraMath.SStep(0, .3, e);
                double ph = U * 4.4;
                hop = Math.Abs(Math.Sin(ph * Math.PI)) * .008 * (m != 0 ? m : .4); pitch = .06 + .07 * Math.Sin(ph * Math.PI * 2) * m;
                if (e >= 1)
                {
                    St = "look"; U = 0; Dur = 1;
                    if (near && !Said)
                    {
                        Said = true;
                        if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(KOK_T, 3.2f);
                    }
                }
            }
            else if (St == "look")
            {
                pitch = -.22 * Math.Sin(Math.PI * e);
                if (e >= 1) { Steps = 3 + (int)Math.Floor(Rand() * 3); Step(); }
            }
            else if (St == "walk")
            {
                X = Sx + (Tx - Sx) * e; Z = Sz + (Tz - Sz) * e; hop = Math.Abs(Math.Sin(Math.PI * e)) * .008 * (m != 0 ? m : .4); pitch = .08 + .08 * Math.Sin(Math.PI * e) * m;
                if (e >= 1)
                {
                    if (--Steps > 0) Step();
                    else { St = "peck"; U = 0; Dur = 1.1; }
                }
            }
            else if (St == "peck")
            {
                double ph = (e * 3) % 1;
                pitch = .5 * (m != 0 ? Math.Sin(Math.PI * Math.Min(1, ph * 1.5)) * .6 + .4 : 1);
                if (Math.Floor(e * 3) != Math.Floor(Math.Max(0, U - dt) / Dur * 3)) { Pecks++; if (near) this.Beep(1500, .02, .003, "square", 1200); }
                if (e >= 1)
                {
                    if (Rand() < .3) { St = "look"; U = 0; Dur = 1; }
                    else { Steps = 3 + (int)Math.Floor(Rand() * 3); Step(); }
                }
            }
            else if (St == "crow")
            {
                double up = TerraMath.SStep(0, .2, e) * (1 - TerraMath.SStep(.75, 1, e));
                pitch = -.38 * up; hop = .012 * up;
                if (e >= .22 && e - dt / Dur < .22) { Calls++; Kok(near, 2); Whirr(near, 10, .2); }
                if (e > .3 && e < .62) { winged = true; wing = m != 0 ? Math.Sin(U * 42) * .55 + .35 : .4; }
                if (e >= 1) { Steps = 2 + (int)Math.Floor(Rand() * 3); Step(); }
            }
            else if (St == "out")
            {
                double r = e < .12 ? e / .12 : 1, g = e < .12 ? .03 * r : .03 + .97 * TerraMath.SStep(.12, 1, e);
                X = Sx + (Tx - Sx) * g; Z = Sz + (Tz - Sz) * g;
                Y = Sy + (Ty - Sy) * (TerraMath.SStep(.1, .5, e) * .8 + TerraMath.SStep(.5, 1, e) * .2);
                pitch = e < .12 ? .2 : e < .5 ? -.35 : .05; sc = 1 - TerraMath.SStep(.9, 1, e);
                if (e >= .1)
                {
                    winged = true;
                    wing = e < .55 ? (m != 0 ? Math.Sin(U * 38) * .8 + .2 : .3)
                                   : (m != 0 ? .15 + .1 * Math.Sin(U * 3) + (Math.Sin(U * 1.7) > .85 ? Math.Sin(U * 30) * .5 : 0) : .15);
                }
                if (e >= 1) { On = false; St = "off"; Hide(); return; }
            }
            if (St == "walk" || St == "peck")
            {
                if ((CallT -= dt) <= 0 && St == "walk" && Steps <= 1) { CallT = 9 + Rand() * 5; St = "crow"; U = 0; Dur = 1.4; }
            }
            if (St != "in" && St != "out") Y = land.StandY(X, Z);
            Pitch = pitch; HopY = hop * SCALE; Sc = sc;
            Shown = sc > .01; Wing = winged && sc > .01; WingA = wing;
        }
    }
}
