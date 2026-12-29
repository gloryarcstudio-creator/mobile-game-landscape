// A hamerkop on the warm land (step U408), the prototype's updateHmk532 (HMK, hmkSite, hmkOk, hmkNestTop, hmkFly, hmkStick): with
// land 7 open, every 8 s while it wades and it is unset or its tree went, a land 7 tree (as the fish eagle's, not the fish eagle's
// own) is looked for with 6 or more shallow points (.02–.09 deep, a .25 grid, 1–4.5 from the trunk; kept: those within 1.2 of the
// densest one) and 4 or more dry stick points (the pied kingfisher's dry test) .6–3 out; the shallow points keep off the kingfisher's
// list, the kingfisher, the warm spring and the fiery brook. The nest, a stick dome with its door to the water, sits at the crown's
// edge toward the water and grows from 6 to 24 sticks. The bird wades .1 a second between shallow points, stopping to stab; every
// 12–18 s of wading (or on Stick()) it flies to a stick point, picks a stick, flies to the nest, works it in (1.6 s, one more stick)
// and flies back to the water. Seen when the view is within 30 and 14 of the tree; it fades in and out. The chronicle and a message
// on the first stick added near. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Hamerkop
    {
        public const string CHRON = "hmk532";       // «На Тёплой земле молотоглав принёс в клюве ветку и вплёл её в своё огромное гнездо на дереве»
        public const string SEEN_T = "Молотоглав строит гнездо!";
        public const double SIZE = 2;               // HMK_S
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.hmkHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public enum Doing { Wade, Fly, Pick, Add }
        public enum Next { None, Pick, Nest, Wade }  // HMK.nx (unset at first)
        public sealed class Bird { public double X, Y, Z, H, Pitch, Fl; public bool Wing; }   // HMK.b
        public sealed class Aim { public double[] P; public double U; public bool Stab; }     // HMK.tw: where it wades to, the stop, a stab

        // HMK
        public double K, Chk, Tx, Tz, Sc = 1, T = 10, U, Arc, Dur = 1, MaxDepth, MaxAlt, Tt;
        public int Sites, C = -1, Sticks = 6, Stabs, Trips, Added;   // Sticks: HMK.n
        public bool Init, Stick, Said;
        public Doing St = Doing.Wade;
        public Next Nx = Next.None;
        public List<double[]> W = new List<double[]>(), D = new List<double[]>();   // the shallow points, the stick points [x, z]
        public double[] Nest = new double[4];       // HMK.N: x, y, z, heading
        public readonly Bird B = new Bird();
        public double[] Fr, To;                     // the flight's ends [x, y, z]
        public Aim Tw;
        public int[] Why;                           // HMK.why: trees, with shallows, with sticks, open (null until searched)
        // drawn while Shown: the bird at BodyM, NWing wings at WingM (the second mirrored), NStick sticks in the bill at StickM, the nest
        // at NestM (the three.js matrices, 16 numbers column by column)
        public bool Shown;
        public int NWing, NStick;
        public readonly double[] BodyM = new double[16], StickM = new double[16], NestM = new double[16];
        public readonly double[][] WingM = new double[2][];
        readonly double[] m = new double[16], x4 = new double[16];
        readonly LandShape land; readonly Lands lands; readonly PiedKingfisher pgz; readonly WarmSpring tkl; readonly FieryBrook lvr; readonly FishEagle orl;

        public Hamerkop(LandShape land, Lands lands, PiedKingfisher pgz, WarmSpring tkl, FieryBrook lvr, FishEagle orl, int seed = 532)
        {
            this.land = land; this.lands = lands; this.pgz = pgz; this.tkl = tkl; this.lvr = lvr; this.orl = orl;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < 2; k++) WingM[k] = new double[16];
        }

        // three.js's Matrix4.multiply (a = a · b), column by column
        static void Mul(double[] a, double[] b)
        {
            var c = (double[])a.Clone();
            for (int j = 0; j < 4; j++)
                for (int r = 0; r < 4; r++)
                    a[j * 4 + r] = c[r] * b[j * 4] + c[4 + r] * b[j * 4 + 1] + c[8 + r] * b[j * 4 + 2] + c[12 + r] * b[j * 4 + 3];
        }

        static void Set(double[] e, double a0, double a1, double a2, double a4, double a5, double a6, double a8, double a9, double a10, double a12, double a13, double a14)
        {
            e[0] = a0; e[1] = a1; e[2] = a2; e[3] = 0; e[4] = a4; e[5] = a5; e[6] = a6; e[7] = 0; e[8] = a8; e[9] = a9; e[10] = a10; e[11] = 0; e[12] = a12; e[13] = a13; e[14] = a14; e[15] = 1;
        }
        void Move(double x, double y, double z) { Set(x4, 1, 0, 0, 0, 1, 0, 0, 0, 1, x, y, z); Mul(m, x4); }
        void TurnX(double a) { double c = Math.Cos(a), s = Math.Sin(a); Set(x4, 1, 0, 0, 0, c, s, 0, -s, c, 0, 0, 0); Mul(m, x4); }
        void TurnY(double a) { double c = Math.Cos(a), s = Math.Sin(a); Set(x4, c, 0, -s, 0, 1, 0, s, 0, c, 0, 0, 0); Mul(m, x4); }
        void TurnZ(double a) { double c = Math.Cos(a), s = Math.Sin(a); Set(x4, c, s, 0, -s, c, 0, 0, 0, 1, 0, 0, 0); Mul(m, x4); }
        void Mirror() { Set(x4, 1, 0, 0, 0, 1, 0, 0, 0, -1, 0, 0, 0); Mul(m, x4); }   // makeScale(1, 1, -1)

        // compose(position, the quaternion of Euler (0, ey, 0, 'YZX'), (s, s, s)) into e
        static void Compose(double[] e, double px, double py, double pz, double ey, double s)
        {
            double c1 = Math.Cos(0 / 2.0), c2 = Math.Cos(ey / 2), c3 = Math.Cos(0 / 2.0), s1 = Math.Sin(0 / 2.0), s2 = Math.Sin(ey / 2), s3 = Math.Sin(0 / 2.0);
            double qx = s1 * c2 * c3 + c1 * s2 * s3, qy = c1 * s2 * c3 + s1 * c2 * s3, qz = c1 * c2 * s3 - s1 * s2 * c3, qw = c1 * c2 * c3 - s1 * s2 * s3;
            double x2 = qx + qx, y2 = qy + qy, z2 = qz + qz, xx = qx * x2, xy = qx * y2, xz = qx * z2, yy = qy * y2, yz = qy * z2, zz = qz * z2, wx = qw * x2, wy = qw * y2, wz = qw * z2;
            Set(e, (1 - (yy + zz)) * s, (xy + wz) * s, (xz - wy) * s, (xy - wz) * s, (1 - (xx + zz)) * s, (yz + wx) * s, (xz + wy) * s, (yz - wx) * s, (1 - (xx + yy)) * s, px, py, pz);
        }

        // hmkSite(): false with no tree («Нет дерева у воды для молотоглава»)
        public bool Site()
        {
            Sites++;
            Why = new int[4];
            var A = pgz.Avoid();
            if (pgz.Init) A.Add(new[] { pgz.X, pgz.Z, 1.5 });
            var tk = tkl.C ?? new[] { 36.5, 115.5 };
            A.Add(new[] { tk[0], tk[1], 2.5 });
            foreach (var p in lvr.Pts) A.Add(new[] { p[0], p[1], 1.5 });
            int ex = orl.Init && orl.C >= 0 ? orl.C : -1;
            bool page = !Handwork.On(land); int bc = -1; double[] bt = null; List<double[]> bw = null, bd = null; double bh = 0, bs = 1e9;
            for (int c = 0; c < land.N; c++)
            {
                if (land.Region[c] != 7 || c == ex || !orl.TreeOk(c)) continue;
                Why[0]++;
                int ci = c % land.W, cj = (c - ci) / land.W, tn = 0;
                for (int b = -1; b <= 1; b++)
                    for (int a = -1; a <= 1; a++)
                        if ((a != 0 || b != 0) && land.Inb(ci + a, cj + b) && land.Obj[land.Idx(ci + a, cj + b)] == Flora.T_TREE) tn++;
                double luck = TerraMath.Hash(c * .37, 1.3); if (!page && (tn > 4 || .5 * tn + luck - 3 >= bs)) continue;      // step U1083: could not be the best with the best of shallows round it; the page counts them all (Why)
                var t = orl.TrunkAt(c);
                var Wp = new List<double[]>(); var Dp = new List<double[]>();
                for (int b = -18; b <= 18; b++)
                    for (int a = -18; a <= 18; a++)
                    {
                        double x = t[0] + a * .25, z = t[1] + b * .25, r = TerraMath.JsHypot(a, b) * .25;
                        if (r < .6 || r > 4.5) continue;
                        int gi = (int)Math.Floor(x), gj = (int)Math.Floor(z);
                        if (!land.Inb(gi, gj)) continue;
                        double dp = LandShape.WATER - land.Below(x, z);
                        bool wet = r >= 1 && dp >= .02 && dp <= .09 && land.BridgeAt[land.Idx(gi, gj)] == 0;
                        if (wet) foreach (var p in A) if (!(TerraMath.JsHypot(x - p[0], z - p[1]) >= p[2])) { wet = false; break; }
                        if (wet) Wp.Add(new[] { x, z });
                        else if (r <= 3 && pgz.Dry(x, z)) Dp.Add(new[] { x, z });
                    }
                if (Wp.Count < 6) continue;
                double[] wc = null; int wn = 0;
                foreach (var p in Wp)
                {
                    int k = 0;
                    foreach (var q in Wp) if (TerraMath.JsHypot(p[0] - q[0], p[1] - q[1]) < 1) k++;
                    if (k > wn) { wn = k; wc = p; }
                }
                var Wk = Wp.FindAll(p => TerraMath.JsHypot(p[0] - wc[0], p[1] - wc[1]) < 1.2);
                if (Wk.Count < 6) continue;
                Wp = Wk;
                Why[1]++;
                if (Dp.Count < 4) continue;
                Why[2]++;
                double mm = 0, sx = 0, sz = 0;
                foreach (var p in Wp) { mm += TerraMath.JsHypot(p[0] - t[0], p[1] - t[1]); sx += p[0] - t[0]; sz += p[1] - t[1]; }
                mm /= Wp.Count;
                double h = Math.Atan2(sz, sx);
                if (tn > 4) continue;
                int fi = (int)Math.Floor(t[0] + Math.Cos(h)), fj = (int)Math.Floor(t[1] + Math.Sin(h));
                if (land.Inb(fi, fj) && land.Obj[land.Idx(fi, fj)] == Flora.T_TREE) continue;
                Why[3]++;
                double sc = Math.Abs(mm - 2.2) - Math.Min(30, Wp.Count) / 10.0 + .5 * tn + luck;
                if (sc < bs) { bs = sc; bc = c; bt = t; bw = Wp; bd = Dp; bh = h; }
            }
            if (bc < 0) { Init = false; return false; }
            C = bc; Tx = bt[0]; Tz = bt[1]; Sc = bt[2]; W = bw; D = bd;
            var tp = orl.TreeTop(bc);
            double nx = tp[0] + Math.Cos(bh) * .5 * bt[2], nz = tp[2] + Math.Sin(bh) * .5 * bt[2]; Nest = new[] { nx, land.Perch(bc, bt[2], nx, nz, -.05, tp[1] - .62 * bt[2]), nz, bh };
            Sticks = 6;
            var w = W[(int)Math.Floor(TerraMath.Hash(bc, 2.2) * W.Count)];
            B.X = w[0]; B.Y = land.Below(w[0], w[1]); B.Z = w[1]; B.H = bh + Math.PI; B.Pitch = 0; B.Fl = 0;
            St = Doing.Wade; T = 6 + Rand() * 4; Tw = null; Stick = false; Init = true;
            return true;
        }

        // hmkOk()
        public bool Ok() => Init && lands.LandOpen(7) && CamDist() < 30 && TerraMath.JsHypot(Tx - CamX(), Tz - CamZ()) < 14;

        // hmkNestTop(): where the stick goes in
        double[] NestTop()
        {
            double g = .55 + .45 * Math.Min(1, (Sticks - 6) / 18.0);
            return new[] { Nest[0] - Math.Cos(Nest[3]) * .04, Nest[1] + .12 * g, Nest[2] - Math.Sin(Nest[3]) * .04 };
        }

        // hmkFly(to, nx)
        void Fly(double[] to, Next nx)
        {
            Fr = new[] { B.X, B.Y, B.Z }; To = to;
            double L = TerraMath.JsHypot(to[0] - B.X, to[2] - B.Z);
            Dur = .6 + L / 1.1; Arc = .25 + L * .12; St = Doing.Fly; Nx = nx; U = 0;
        }

        // hmkStick() (G.hmkStick): false with no bird («Нет молотоглава») or when it is busy («Молотоглав занят»)
        public bool Fetch()
        {
            if (!Init) return false;
            if (St != Doing.Wade) return false;
            double[] s = null; double bd = 1e9;
            foreach (var p in D)
            {
                double dd = TerraMath.JsHypot(p[0] - B.X, p[1] - B.Z) + Rand() * .8;
                if (dd < bd) { bd = dd; s = p; }
            }
            Trips++;
            Fly(new[] { s[0], land.Underfoot(s[0], s[1]), s[1] }, Next.Pick);
            return true;
        }

        void Hide() { Shown = false; NWing = 0; NStick = 0; }

        void Turn(double h, double k, double d)
        {
            double dh = h - B.H;
            dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh));
            B.H += dh * Math.Min(1, d * k);
        }

        // the wade's way to p stays shallow (sh)
        bool Shallow(double[] p)
        {
            double dd = TerraMath.JsHypot(p[0] - B.X, p[1] - B.Z); int n = (int)Math.Ceiling(dd / .08);
            for (int q = 1; q < n; q++)
            {
                double x = B.X + (p[0] - B.X) * q / n, z = B.Z + (p[1] - B.Z) * q / n, dp = LandShape.WATER - land.Below(x, z);
                if (dp > .09 || dp < -.02) return false;
            }
            return true;
        }

        // updateHmk532(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(7)) { if (Init) { Init = false; K = 0; } Hide(); return; }
            if ((Chk -= d) <= 0) { Chk = 8; if (St == Doing.Wade && (!Init || !orl.TreeOk(C))) Site(); }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Hide(); return; }
            double S = SIZE * K;
            bool near = CamDist() < 24 && TerraMath.JsHypot(Tx - CamX(), Tz - CamZ()) < 10;
            if (!Hold)
            {
                Tt += d;
                bool fl = false; double pt = 0;
                if (St == Doing.Wade)
                {
                    if ((T -= d) <= 0) { T = 12 + Rand() * 6; Fetch(); }
                    else
                    {
                        if (Tw == null || Tw.U <= 0 && TerraMath.JsHypot(Tw.P[0] - B.X, Tw.P[1] - B.Z) < .02)
                        {
                            var c = W.FindAll(p => { double dd = TerraMath.JsHypot(p[0] - B.X, p[1] - B.Z); return dd > .2 && dd < 1.2 && Shallow(p); });
                            var aim = new Aim();
                            aim.P = c.Count > 0 ? c[(int)Math.Floor(Rand() * c.Count)] : new[] { B.X, B.Z };
                            aim.U = c.Count > 0 ? 0 : .8;
                            aim.Stab = Rand() < .7;
                            Tw = aim;
                        }
                        double dx = Tw.P[0] - B.X, dz = Tw.P[1] - B.Z, L = TerraMath.JsHypot(dx, dz);
                        if (L >= .02)
                        {
                            double v = Math.Min(L, .1 * d);
                            B.X += dx / L * v; B.Z += dz / L * v; Turn(Math.Atan2(dz, dx), 3, d); B.Fl += d * 6;
                            if (L - v < .02) { Tw.U = Tw.Stab ? 1.4 : .6; if (Tw.Stab) Stabs++; }
                        }
                        else if (Tw.U > 0)
                        {
                            Tw.U -= d;
                            if (Tw.Stab) pt = Tw.U > .9 ? .35 * Math.Min(1, (1.4 - Tw.U) / .25) : Tw.U > .5 ? .9 : .2;
                        }
                    }
                    B.Y = land.Below(B.X, B.Z); MaxDepth = Math.Max(MaxDepth, LandShape.WATER - B.Y);
                }
                else if (St == Doing.Fly)
                {
                    U += d;
                    double f = Math.Min(1, U / Dur);
                    B.X = Fr[0] + (To[0] - Fr[0]) * f; B.Z = Fr[2] + (To[2] - Fr[2]) * f; B.Y = Fr[1] + (To[1] - Fr[1]) * f + Arc * Math.Sin(Math.PI * f);
                    if (TerraMath.JsHypot(To[0] - Fr[0], To[2] - Fr[2]) > .05) Turn(Math.Atan2(To[2] - Fr[2], To[0] - Fr[0]), 6, d);
                    fl = true; MaxAlt = Math.Max(MaxAlt, B.Y - Math.Max(LandShape.WATER, land.Below(B.X, B.Z)));
                    if (f >= 1)
                    {
                        U = 0;
                        if (Nx == Next.Pick) St = Doing.Pick;
                        else if (Nx == Next.Nest) St = Doing.Add;
                        else { St = Doing.Wade; Tw = null; }
                    }
                }
                else if (St == Doing.Pick)
                {
                    U += d; pt = U < .5 ? .8 : 0;
                    if (U >= .5) Stick = true;
                    if (U >= .8) Fly(NestTop(), Next.Nest);
                }
                else
                {
                    U += d; Turn(Nest[3] + Math.PI * .15, 3, d); pt = .5 * Math.Max(0, Math.Sin(U * 7));
                    if (U >= 1.2 && Stick)
                    {
                        Stick = false; Sticks = Math.Min(24, Sticks + 1); Added++;
                        if (!Said && near)
                        {
                            Said = true;
                            if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
                        }
                    }
                    if (U >= 1.6)
                    {
                        var w = W[(int)Math.Floor(Rand() * W.Count)];
                        Fly(new[] { w[0], land.Below(w[0], w[1]), w[1] }, Next.Wade);
                    }
                }
                B.Pitch += (pt - B.Pitch) * Math.Min(1, d * 8); B.Wing = fl; if (fl) B.Fl += d * 7;
            }
            Compose(m, B.X, B.Y, B.Z, -B.H, S);
            var M = (double[])m.Clone();
            Move(-.02, .068, 0); TurnZ(-B.Pitch); Move(.02, -.068, 0); Array.Copy(m, BodyM, 16);
            double wf = .7 * Math.Sin(B.Fl * Math.PI * 2 * .6);
            for (int k = 0; k < 2; k++)
            {
                int sd = k == 0 ? 1 : -1;
                Array.Copy(M, m, 16); Move(0, .078, .018 * sd); TurnX(sd > 0 ? -wf : wf);
                if (sd < 0) Mirror();
                Array.Copy(m, WingM[k], 16);
            }
            NWing = B.Wing ? 2 : 0;
            if (Stick)
            {
                Array.Copy(M, m, 16); Move(-.02, .068, 0); TurnZ(-B.Pitch); Move(.1, .04, 0); TurnY(1.3); Array.Copy(m, StickM, 16); NStick = 1;
            }
            else NStick = 0;
            double g = (.55 + .45 * Math.Min(1, (Sticks - 6) / 18.0)) * K;
            Compose(NestM, Nest[0], Nest[1], Nest[2], -Nest[3], g);
            Array.Copy(M, m, 16);
            Shown = true;
        }
    }
}
