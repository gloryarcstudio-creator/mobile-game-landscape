// Drying mushrooms (step U552), the prototype's updateMush258 (GRB, grbStart, grbOk): late in the summer, by day (eve under .55), not
// in rain or a storm over .2, the camera within 44, a free resident (nearest within 25, a way of at most 40 steps) goes to a cell by
// a finished house near the view and on screen and threads mushrooms on a string. The site: a free cell in the house's ring (not the
// two in front of its door, 3.2 from the hall), scored by distance to the camera (×.3) and the view (×.6), +6 when something tall
// stands toward the camera, +1.5 a resident within 1.2, +2 a prop's spot off level by .03, +3 a tree round it, +8/+4 a building or
// an object on the line toward the camera; the best five are tried. The frame: the cell centre, ry = atan2 of the way to the camera,
// local z toward the camera, local x across the screen. Props: a stump with a basket of mushrooms at (.13, .1), two poles at x −.2
// and .22, z −.2, .34 high. States: go (walking; the scene starts when it arrives) → set .8 s (props grow, the resident steps to
// (−.17, 0) and faces +x) → thread 8 × 1.3 s (leans to the basket, a mushroom flies to the needle at the top of the string held at
// (−.05, .23, 0) and slides down to its place; a tick, not ported) → hang 2.2 s (steps beside the left pole, the string moves to sag
// between the pole tops) → show 1.2 s (faces the camera, two small hops) → the resident is free; the props and the garland stay 150 s
// or until the view is over 25 away, then shrink in .8 s. The first garland near the view goes in the chronicle, with a message.
// Looks only, nothing is saved. The props are given as three.js matrices (16 numbers, column by column, prototype coordinates).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class MushroomString : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U632
        public const int N = 8;                        // GRB_N
        public const string NEXT = "mushstr258";       // f.next while walking there
        public const string CHRON = "mushstr1";        // «Житель впервые повесил сушиться связку грибов»
        public const string SAY = "Житель нанизал грибы на нитку и повесил сушиться";
        public static readonly string[] STATES = { "off", "go", "set", "thread", "hang", "show", "left" };
        public Func<double> Rand;                      // Math.random
        public Func<bool> Season;                      // late summer or early autumn, no winter, not the snow look (null: yes)
        public Func<double> Eve, WetK;                 // eve; weather.k in rain or a storm, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 35, CamPX = () => 0, CamPZ = () => 30;
        public Func<double, double, double, double[]> Project;   // a point to the screen
        public Func<int, bool> Busy;                   // a cell another scene or the decor being placed holds (null: none)
        public Func<Folk.Person, bool> Taken;          // a resident another scene holds (null: none)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public bool Reduced;                           // reducedMotion

        // GRB
        public string St = "off";
        public double Cool = 90, X, Z, Gy, Ry, U, Dur = 1, W, Sx, Sz, Age, G = 1;
        public int C = -1, Th, K;
        public bool Arr, Said;
        public Folk.Person F;
        // drawn: the stump, the rack, Mush mushrooms, Line string segments, the needle
        public bool StumpOn, RackOn, NeedleOn;
        public int Mush, Line;
        public readonly double[] Stump = new double[16], Rack = new double[16], Needle = new double[16];
        public readonly double[][] MushM = new double[N][], LineM = new double[N + 1][];

        readonly LandShape land; readonly Lands lands; readonly Construction sites; readonly Folk folk;

        public MushroomString(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 258)
        {
            this.land = land; this.lands = lands; this.sites = sites; this.folk = folk;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) MushM[k] = new double[16];
            for (int k = 0; k <= N; k++) LineM[k] = new double[16];
        }

        static double SStep(double a, double b, double v) { double k = Math.Max(0, Math.Min(1, (v - a) / (b - a))); return k * k * (3 - 2 * k); }
        static double Hyp(double a, double b) => TerraMath.JsHypot(a, b);
        bool NearCam(int c) => Hyp(c % land.W + .5 - CamX(), c / land.W + .5 - CamZ()) < 12 && CamDist() < 40;
        int CellAt(double x, double z) { int i = (int)Math.Floor(x), j = (int)Math.Floor(z); return land.Inb(i, j) ? land.Idx(i, j) : -1; }

        // wdFree, as far as the game's residents go
        public bool Free(Folk.Person f) => folk.SceneFree(f) && f != F && !(Taken != null && Taken(f));

        // grbOk
        public bool Ok() => (Season == null || Season()) && (Eve != null ? Eve() : 0) < .55 && !((WetK != null ? WetK() : 0) > .2) && CamDist() < 44;

        // plCell
        bool PlCell(int c) => land.Heights[c] >= 2 && land.Bld[c] == 0 && land.Obj[c] == 0 && !land.Thorny(c) && land.Rock[c] == 0 && land.Path[c] == 0 && land.StairCell[c] == 0
            && land.BridgeAt[c] == 0 && !lands.Hidden(c) && !(Busy != null && Busy(c));

        // vkSeen: nothing tall between the cell and the camera
        bool Seen(int c, double ux, double uz)
        {
            int i = c % land.W, j = c / land.W;
            for (double st = .7; st <= 3.2; st += .5) { int q = CellAt(i + .5 + ux * st, j + .5 + uz * st); if (q >= 0 && (land.Bld[q] != 0 || land.Obj[q] == Flora.T_TREE)) return false; }
            return true;
        }

        double[] Pt(double lx, double lz) { double s = Math.Sin(Ry), c = Math.Cos(Ry); return new[] { X + lx * c + lz * s, Z - lx * s + lz * c }; }

        // the folk's arrival (Folk.SceneArrive): true when it was ours
        public bool Arrive(Folk.Person f)
        {
            if (f.Next != NEXT) return false;
            f.State = "idle"; f.Next = "idle"; f.Wait = 99; if (f == F) Arr = true;
            return true;
        }

        // grbStart
        public bool Start(bool any)
        {
            if (St != "off") return false;
            if (!any && !Ok()) return false;
            double px = CamPX(), pz = CamPZ(), dx0 = px - CamX(), dz0 = pz - CamZ(), l0 = Hyp(dx0, dz0); if (l0 == 0) l0 = 1;
            double ux = dx0 / l0, uz = dz0 / l0, ry0 = Math.Atan2(ux, uz), s0 = Math.Sin(ry0), c0 = Math.Cos(ry0);
            var halls = new List<double[]>();
            foreach (var h in sites.List) if ((h.T == "hall" || h.T == "nhall") && h.Done) { int g = Construction.Big(h.T) ? 2 : 1; halls.Add(new double[] { h.I + g, h.J + g }); }
            var L = new List<int>(); var LK = new List<double>();
            foreach (var b in sites.List)
            {
                if (!(b.T == "house" && b.Done && !b.Ruin && !lands.Hidden(land.Idx(b.I, b.J)) && Hyp(b.I + 1 - CamX(), b.J + 1 - CamZ()) < 12)) continue;
                if (!any)
                {
                    double hx = b.I + 1, hz = b.J + 1;
                    var v = Project != null ? Project(hx + TerraMath.Wdx(hx, hz), land.StandY(hx, hz), hz + TerraMath.Wdz(hx, hz)) : new double[] { 0, 0, 0 };
                    if (v[2] >= 1 || Math.Abs(v[0]) > .85 || Math.Abs(v[1]) > .85) continue;
                }
                for (int j = b.J - 1; j <= b.J + 2; j++)
                    for (int i = b.I - 1; i <= b.I + 2; i++)
                    {
                        if (!land.Inb(i, j)) continue;
                        int c = land.Idx(i, j);
                        if (!sites.InRing(c, b) || j == b.J + 2 && (i == b.I || i == b.I + 1) || !PlCell(c) || L.Contains(c)) continue;
                        double cx = i + .5, cz = j + .5; bool nearHall = false;
                        foreach (var h in halls) if (Hyp(cx - h[0], cz - h[1]) < 3.2) nearHall = true;
                        if (nearHall) continue;
                        double y0 = land.StandY(cx, cz), k = Hyp(cx - px, cz - pz) * .3 + Hyp(cx - CamX(), cz - CamZ()) * .6 + (Seen(c, ux, uz) ? 0 : 6);
                        int crowd = 0; foreach (var f in folk.People) if (Hyp(f.X - cx, f.Z - cz) < 1.2) crowd++;
                        k += crowd * 1.5;
                        foreach (var p in SPOTS) if (Math.Abs(land.StandY(cx + p[0] * c0 + p[1] * s0, cz - p[0] * s0 + p[1] * c0) - y0) > .03) k += 2;
                        for (int dj = -1; dj <= 1; dj++) for (int di = -1; di <= 1; di++) if (land.Inb(i + di, j + dj) && land.Obj[land.Idx(i + di, j + dj)] == Flora.T_TREE) k += 3;
                        for (double st = .7; st <= 3.2; st += .5) { int q = CellAt(cx + ux * st, cz + uz * st); if (q >= 0 && land.Bld[q] != 0) k += 8; else if (q >= 0 && land.Obj[q] != 0) k += 4; }
                        L.Add(c); LK.Add(k);
                    }
            }
            if (L.Count == 0) return false;
            var order = new List<int>(); for (int a = 0; a < L.Count; a++) order.Add(a);
            for (int a = 1; a < order.Count; a++) { int v = order[a], p = a - 1; while (p >= 0 && LK[order[p]] - LK[v] > 0) { order[p + 1] = order[p]; p--; } order[p + 1] = v; }   // stable, as JS sort
            for (int s = 0; s < Math.Min(5, order.Count); s++)
            {
                int c = L[order[s]]; double cx = c % land.W + .5, cz = c / land.W + .5;
                var fs = new List<Folk.Person>(); foreach (var f in folk.People) if (Free(f) && Hyp(f.X - cx, f.Z - cz) < 25 && !folk.CutOff(folk.CellOf(f), c)) fs.Add(f);
                for (int a = 1; a < fs.Count; a++) { var v = fs[a]; int p = a - 1; double dv = Hyp(v.X - cx, v.Z - cz); while (p >= 0 && Hyp(fs[p].X - cx, fs[p].Z - cz) - dv > 0) { fs[p + 1] = fs[p]; p--; } fs[p + 1] = v; }
                if (fs.Count == 0) { if (folk.Zones) continue; return false; }
                int goal = c; var path = folk.PathTo(folk.CellOf(fs[0]), goal, 40);
                if (path == null || path.Count > 40) continue;
                St = "go"; F = fs[0]; Arr = false; C = c; X = cx; Z = cz; Gy = land.StandY(cx, cz); Ry = ry0; U = 0; Dur = 1; W = 0; Th = 0; Age = 0; G = 1; Said = false; K++;
                folk.Send(fs[0], path, NEXT);
                return true;
            }
            return false;
        }
        static readonly double[][] SPOTS = { new[] { -.17, 0 }, new[] { -.3, 0 }, new[] { .13, .1 }, new[] { -.2, -.2 }, new[] { .22, -.2 }, new[] { 0, -.2 } };

        // grbRelease
        void Release()
        {
            var f = F;
            if (f != null && folk.People.Contains(f))
            {
                f.RotX = 0; f.SitY = 0; f.Wait = Math.Min(f.Wait, .6 + Rand());
                if (f.Next == NEXT && f.State == "walk") f.Next = "idle";
            }
            F = null;
        }
        void End() { Release(); St = "off"; Cool = 280 + Rand() * 120; Hide(); }
        void Hide() { StumpOn = RackOn = NeedleOn = false; Mush = Line = 0; }
        void Next(string st, double dur) { St = st; U = 0; Dur = dur; }

        // grbThr: a point on the thread, s 0 (top, needle end) .. 1 (bottom knot); h blends the held line into the sag between the poles
        static double[] Thr(double s, double h)
        {
            double hx = -.05, hy = .235 - .2 * s, hz = 0, gx = -.19 + .4 * s, gy = .335 - .06 * (1 - (2 * s - 1) * (2 * s - 1)), gz = -.2;
            return new[] { hx + (gx - hx) * h, hy + (gy - hy) * h, hz + (gz - hz) * h };
        }
        static double Slot(int k) => .95 - (k + .5) * (.88 / N);

        public void Update(double dt, double t)
        {
            if (St == "off")
            {
                if ((Cool -= dt) <= 0) { Cool = 25; if (Ok() && Start(false)) Cool = 280; }
                return;
            }
            var f = F; double m = Reduced ? .4 : 1; bool near = NearCam(C) && CamDist() < 38 && !Reduced;
            bool gone = f == null || !folk.People.Contains(f);
            if (St == "left")
            {
                Age += dt;
                if (Age > 150 || Hyp(CamX() - X, CamZ() - Z) > 25 || lands.Hidden(C) || land.Bld[C] != 0 || land.Obj[C] != 0) G -= dt * 1.25;
                if (G <= 0) { End(); return; }
            }
            else if (St == "go")
            {
                if (gone || (W += dt) > 60 || !Arr && f.Next != NEXT) { End(); return; }
                if (Arr) { W = 0; Sx = f.X; Sz = f.Z; Next("set", .8); }
            }
            else if (gone || f.State != "idle" || lands.Hidden(C) || land.Bld[C] != 0 || land.Obj[C] != 0) { End(); return; }
            U += dt;
            double e = Math.Min(1, U / Dur), fa = Ry + Math.PI / 2, tilt = 0, sit = 0, hb = 0, cp = 0; double? face = null;
            var R = Pt(-.17, 0); int cur = -1, done = 0; double pg = St == "go" ? 0 : St == "set" ? SStep(0, .7, e) : 1;
            if (St == "set")
            {
                double k = SStep(0, 1, e); f.X = Sx + (R[0] - Sx) * k; f.Z = Sz + (R[1] - Sz) * k; face = fa;
                if (e >= 1) { Next("thread", N * 1.3); Th = 0; }
            }
            else if (St == "thread")
            {
                f.X = R[0]; f.Z = R[1]; face = fa; double q = e * N; cur = Math.Min(N - 1, (int)Math.Floor(q)); cp = q - cur; done = cur;
                tilt = (cp < .4 ? .3 * Math.Sin(Math.PI * cp / .4) : 0) * m; if (cp > .4 && cp < .62) tilt = -.05 * m;
                if (Th <= cur && cp >= .62) { Th = cur + 1; if (near) this.Beep(880 + Rand() * 120, .03, .004, "sine", 700); }   // a tick
                if (e >= 1) { Next("hang", 2.2); done = N; cur = -1; }
            }
            else if (St == "hang")
            {
                done = N; double k = SStep(.15, .85, e); hb = k; var w = Pt(-.32, -.08);
                f.X = R[0] + (w[0] - R[0]) * SStep(0, .3, e); f.Z = R[1] + (w[1] - R[1]) * SStep(0, .3, e); face = Ry + 1.93; tilt = -.12 * Math.Sin(Math.PI * e) * m;
                if (e >= 1) { Next("show", 1.2); if (near) this.Beep(520, .08, .006, "sine", 780); }
            }
            else if (St == "show")
            {
                done = N; hb = 1; var w = Pt(-.32, -.08); f.X = w[0]; f.Z = w[1]; face = Ry; sit = -Math.Abs(Math.Sin(e * Math.PI * 2)) * .035 * m; tilt = -.06 * m;
                if (e >= 1)
                {
                    Release(); Next("left", 1); Age = 0; G = 1;
                    if (!Said && NearCam(C)) { Said = true; if (ChronOnce == null || ChronOnce(CHRON)) Toast?.Invoke(SAY, 3.2f); }
                }
            }
            else if (St == "left") { done = N; hb = 1; }
            if (f != null && face != null && St != "go" && St != "left")
            {
                double d = face.Value - f.Rot; d = Math.Atan2(Math.Sin(d), Math.Cos(d));
                f.Rot += d * Math.Min(1, dt * 8); f.SitY = sit; f.RotX += (tilt - f.RotX) * Math.Min(1, dt * 10);
            }
            // the stump with the basket, the poles, the string, the mushrooms on it and the one in flight
            double gg = (St == "left" ? Math.Max(0, G) : 1) * pg;
            if (gg > .01 && St != "go")
            {
                Put(Stump, .13, 0, .1, 0, 1, gg); StumpOn = true; Put(Rack, 0, 0, 0, 0, 1, gg); RackOn = true;
                bool thrOn = St != "set"; int n = 0;
                if (thrOn)
                    for (int q = 0; q < N; q++)
                    {
                        var a = Thr((double)q / N, hb); var b = Thr((double)(q + 1) / N, hb);
                        Seg(LineM[n++], W3(a[0], a[1], a[2], gg), W3(b[0], b[1], b[2], gg), gg);
                    }
                Line = n;
                if (thrOn && hb < .5) { var a = Thr(0, hb); Put(Needle, a[0], a[1], a[2], 0, 1, gg); NeedleOn = true; } else NeedleOn = false;
                int mN = 0;
                for (int q = 0; q < N; q++)
                {
                    double[] p = null; double sp = 0;
                    if (q < done) { p = Thr(Slot(q), hb); sp = hb * Math.PI / 2; }
                    else if (q == cur && cp > .3)
                    {
                        double[] s0 = { .13, .17, .1 }; var top = Thr(0, 0); var bot = Thr(Slot(q), 0);
                        if (cp < .62) { double k = SStep(.3, .62, cp); p = new[] { s0[0] + (top[0] - s0[0]) * k, s0[1] + (top[1] - s0[1]) * k + Math.Sin(Math.PI * k) * .05, s0[2] + (top[2] - s0[2]) * k }; }
                        else { double k = SStep(.62, .9, cp); p = new[] { top[0] + (bot[0] - top[0]) * k, top[1] + (bot[1] - top[1]) * k, top[2] + (bot[2] - top[2]) * k }; }
                    }
                    if (p != null) Put(MushM[mN++], p[0], p[1], p[2], sp + q * .7, 1, gg);
                }
                Mush = mN;
            }
            else Hide();
        }

        double[] W3(double lx, double ly, double lz, double gg) { var w = Pt(lx, lz); return new[] { w[0] + TerraMath.Wdx(w[0], w[1]), Gy + ly * gg, w[1] + TerraMath.Wdz(w[0], w[1]) }; }

        // put: at a local point, turned ry + r about y, scaled sc × G
        void Put(double[] m, double lx, double ly, double lz, double r, double sc, double gg)
        {
            var p = W3(lx, ly, lz, gg); double a = Ry + r, c = Math.Cos(a), s = Math.Sin(a), k = sc * gg;
            m[0] = c * k; m[1] = 0; m[2] = -s * k; m[3] = 0;
            m[4] = 0; m[5] = k; m[6] = 0; m[7] = 0;
            m[8] = s * k; m[9] = 0; m[10] = c * k; m[11] = 0;
            m[12] = p[0]; m[13] = p[1]; m[14] = p[2]; m[15] = 1;
        }

        // a string segment: at A, scaled (G, G, |AB|, or the length given), lookAt(B) (Object3D.lookAt: z toward the target)
        public static void Seg(double[] e, double[] a, double[] b, double gg, double fix = 0)
        {
            double dx = b[0] - a[0], dy = b[1] - a[1], dz = b[2] - a[2], len = fix > 0 ? fix : Math.Max(.001, Math.Sqrt(dx * dx + dy * dy + dz * dz));
            double zx = dx, zy = dy, zz = dz;
            if (zx * zx + zy * zy + zz * zz == 0) zz = 1;
            Norm(ref zx, ref zy, ref zz);
            double xx = zz, xy = 0, xz = -zx;   // up (0, 1, 0) × z
            if (xx * xx + xy * xy + xz * xz == 0) { zz += .0001; Norm(ref zx, ref zy, ref zz); xx = zz; xy = 0; xz = -zx; }
            Norm(ref xx, ref xy, ref xz);
            double yx = zy * xz - zz * xy, yy = zz * xx - zx * xz, yz = zx * xy - zy * xx;   // z × x
            double m11 = xx, m12 = yx, m13 = zx, m21 = xy, m22 = yy, m23 = zy, m31 = xz, m32 = yz, m33 = zz, tr = m11 + m22 + m33, qx, qy, qz, qw;
            if (tr > 0) { double s = .5 / Math.Sqrt(tr + 1.0); qw = .25 / s; qx = (m32 - m23) * s; qy = (m13 - m31) * s; qz = (m21 - m12) * s; }
            else if (m11 > m22 && m11 > m33) { double s = 2.0 * Math.Sqrt(1.0 + m11 - m22 - m33); qw = (m32 - m23) / s; qx = .25 * s; qy = (m12 + m21) / s; qz = (m13 + m31) / s; }
            else if (m22 > m33) { double s = 2.0 * Math.Sqrt(1.0 + m22 - m11 - m33); qw = (m13 - m31) / s; qx = (m12 + m21) / s; qy = .25 * s; qz = (m23 + m32) / s; }
            else { double s = 2.0 * Math.Sqrt(1.0 + m33 - m11 - m22); qw = (m21 - m12) / s; qx = (m13 + m31) / s; qy = (m23 + m32) / s; qz = .25 * s; }
            double x2 = qx + qx, y2 = qy + qy, z2 = qz + qz, wxx = qx * x2, wxy = qx * y2, wxz = qx * z2, wyy = qy * y2, wyz = qy * z2, wzz = qz * z2, wx = qw * x2, wy = qw * y2, wz = qw * z2;
            e[0] = (1 - (wyy + wzz)) * gg; e[1] = (wxy + wz) * gg; e[2] = (wxz - wy) * gg; e[3] = 0;
            e[4] = (wxy - wz) * gg; e[5] = (1 - (wxx + wzz)) * gg; e[6] = (wyz + wx) * gg; e[7] = 0;
            e[8] = (wxz + wy) * len; e[9] = (wyz - wx) * len; e[10] = (1 - (wxx + wyy)) * len; e[11] = 0;
            e[12] = a[0]; e[13] = a[1]; e[14] = a[2]; e[15] = 1;
        }
        static void Norm(ref double x, ref double y, ref double z) { double l = Math.Sqrt(x * x + y * y + z * z); if (l > 0) { x /= l; y /= l; z /= l; } }
    }
}
