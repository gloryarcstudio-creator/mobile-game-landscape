// A lilac-breasted roller on a warm-land bush (step U404), the prototype's updateRks528 (RKS, rksSite, rksOk, rksDrop, rksShow, rksArc):
// every 8 s while it perches and is unset or its bush went, the bushes of the warm land (open, step 2 or up, as the shrike's) that
// keep the pangolin's distances (pglFar; the prototype's agmFar test never fails, as it returns true or a word), 2.5 from the
// mongoose mound, the aardvark burrow, the lioness, the monitor, the cheetahs' rock, the gazelles, the guineafowl, the shrike, the
// baobab, the hyenas' lurk spot and the caracal's hide and 2 from the mousebirds' bushes, with at least 8 hunting points on a .25
// grid .5–1.6 out (open flat ground as the meerkats', within .25 of the bush's height); the most points (less a hash) win. The
// roller sits upright on the bush top. Every 7–11 s it drops (.7 s) to a hunting point, pecks .5 s and flies back (.8 s). Every
// 20–30 s (or on Show()) it displays: climbs 1.6 over the bush (1.6 s), then tumbles down 2 s rocking from side to side and lands
// (.6 s). Shown when the view is within 30 and 14 of the bush; fades. The chronicle and a message on the first tumble seen near.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Roller
    {
        public const string CHRON = "rks528";       // «На Тёплой земле сизоворонка взмыла в небо и, кувыркаясь с боку на бок, спикировала к своему кусту»
        public const string SEEN_T = "Сизоворонка кувыркается!";
        public const double SIZE = 1.6;             // RKS_S
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.rksHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public enum Doing { Perch, Down, Peck, Up, Climb, Tumble, Land }
        public sealed class Bird { public double X, Y, Z, H, Pitch = .6, Roll, Fl, Hd; }

        // RKS
        public double K, Chk, X, Z, T = 6, Ts = 22, U, T2, MaxAlt, MaxRoll, MinUp = 9, Tt;
        public int Sites, C = -1, Drops, Shows;
        public bool Init, Said;
        public Doing St = Doing.Perch;
        public double[] Top = { 0, 0, 0 }, Fr, To;
        public List<double[]> P = new List<double[]>();
        public readonly Bird B = new Bird();
        public readonly int[] Why = new int[3];     // RKS.why: bushes, far from the others, with hunting points
        // drawn while Shown: the body at BodyM, the tail at TailM and, while flying, the two wings at WingM (the three.js matrices, 16
        // numbers column by column)
        public bool Shown;
        public int NWing;
        public readonly double[] BodyM = new double[16], TailM = new double[16];
        public readonly double[][] WingM = new double[2][];
        readonly double[] m = new double[16], x4 = new double[16];
        readonly LandShape land; readonly Lands lands; readonly Meerkats srk; readonly Pangolin pgl; readonly Mongooses mng; readonly Aardvark ory; readonly Lioness lns;
        readonly NileMonitor vrn; readonly Cheetahs cht; readonly Gazelles gzl; readonly Guineafowl csr; readonly FiscalShrike srp; readonly Baobab bao;
        readonly Hyenas hyn; readonly Caracal krk; readonly Mousebirds msb;

        public Roller(LandShape land, Lands lands, Meerkats srk, Pangolin pgl, Mongooses mng, Aardvark ory, Lioness lns, NileMonitor vrn, Cheetahs cht, Gazelles gzl,
            Guineafowl csr, FiscalShrike srp, Baobab bao, Hyenas hyn, Caracal krk, Mousebirds msb, int seed = 528)
        {
            this.land = land; this.lands = lands; this.srk = srk; this.pgl = pgl; this.mng = mng; this.ory = ory; this.lns = lns; this.vrn = vrn; this.cht = cht; this.gzl = gzl;
            this.csr = csr; this.srp = srp; this.bao = bao; this.hyn = hyn; this.krk = krk; this.msb = msb;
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
        void TurnZ(double a) { double c = Math.Cos(a), s = Math.Sin(a); Set(x4, c, s, 0, -s, c, 0, 0, 0, 1, 0, 0, 0); Mul(m, x4); }

        // compose(position, the quaternion of Euler (ex, ey, ez, 'YZX'), (s, s, s)) into m
        void Compose(double px, double py, double pz, double ex, double ey, double ez, double s)
        {
            double c1 = Math.Cos(ex / 2), c2 = Math.Cos(ey / 2), c3 = Math.Cos(ez / 2), s1 = Math.Sin(ex / 2), s2 = Math.Sin(ey / 2), s3 = Math.Sin(ez / 2);
            double qx = s1 * c2 * c3 + c1 * s2 * s3, qy = c1 * s2 * c3 + s1 * c2 * s3, qz = c1 * c2 * s3 - s1 * s2 * c3, qw = c1 * c2 * c3 - s1 * s2 * s3;
            double x2 = qx + qx, y2 = qy + qy, z2 = qz + qz, xx = qx * x2, xy = qx * y2, xz = qx * z2, yy = qy * y2, yz = qy * z2, zz = qz * z2, wx = qw * x2, wy = qw * y2, wz = qw * z2;
            Set(m, (1 - (yy + zz)) * s, (xy + wz) * s, (xz - wy) * s, (xy - wz) * s, (1 - (xx + zz)) * s, (yz + wx) * s, (xz + wy) * s, (yz - wx) * s, (1 - (xx + yy)) * s, px, py, pz);
        }

        // rksSite(): false with no bush («Нет куста для сизоворонки»)
        public bool Site()
        {
            Sites++;
            Array.Clear(Why, 0, Why.Length);
            var F = new List<double[]>();
            if (mng.Init) F.Add(new[] { mng.X, mng.Z, 2.5 });
            if (ory.Init) F.Add(new[] { ory.X, ory.Z, 2.5 });
            if (lns.Init) F.Add(new[] { lns.X, lns.Z, 2.5 });
            if (vrn.Init) F.Add(new[] { vrn.X, vrn.Z, 2.5 });
            if (cht.Init) F.Add(new[] { cht.X, cht.Z, 2.5 });
            if (gzl.Init) F.Add(new[] { gzl.X, gzl.Z, 2.5 });
            if (csr.Init) F.Add(new[] { csr.X, csr.Z, 2.5 });
            if (srp.Init) F.Add(new[] { srp.X, srp.Z, 2.5 });
            if (bao.Init) F.Add(new[] { bao.X, bao.Z, 2.5 });
            if (hyn.Init) F.Add(new[] { hyn.L[0], hyn.L[1], 2.5 });
            if (krk.Init) F.Add(new[] { krk.Hx, krk.Hz, 2.5 });
            if (msb.Init) foreach (var b in msb.B) F.Add(new[] { b.X, b.Z, 2 });
            int bc = -1; double bx = 0, bz = 0, bs = 1e9; List<double[]> bp = null;
            for (int c = 0; c < land.N; c++)
            {
                if (land.Region[c] != 7 || !srp.BushOk(c)) continue;
                Why[0]++;
                int i = c % land.W, j = (c - i) / land.W; double x = i + .5, z = j + .5;
                if (!pgl.Far(x, z)) continue;   // !agmFar(x, z) is never true: agmFar gives true or a word
                bool near = false;
                foreach (var p in F) if (TerraMath.JsHypot(p[0] - x, p[1] - z) < p[2]) { near = true; break; }
                if (near) continue;
                Why[1]++;
                double y0 = land.CurY[c]; var pts = new List<double[]>();
                for (double a = -1.5; a <= 1.51; a += .25)
                    for (double b = -1.5; b <= 1.51; b += .25)
                    {
                        double px = x + a, pz = z + b, r = TerraMath.JsHypot(a, b);
                        if (r < .5 || r > 1.6 || !srk.Good(px, pz) || Math.Abs(land.Underfoot(px, pz) - y0) > .25) continue;
                        pts.Add(new[] { px, pz });
                    }
                if (pts.Count < 8) continue;
                Why[2]++;
                double sc = -pts.Count + TerraMath.Hash(i * .53, j * .91) * 4;
                if (sc < bs) { bs = sc; bc = c; bx = x; bz = z; bp = pts; }
            }
            if (bp == null) { Init = false; return false; }
            C = bc; X = bx; Z = bz; P = bp;
            var t = srp.BushTop(C); Top = new[] { t[0], t[1] + .02, t[2] }; St = Doing.Perch; T = 5 + Rand() * 4; Ts = 18 + Rand() * 8;
            B.X = Top[0]; B.Y = Top[1]; B.Z = Top[2]; B.H = TerraMath.Hash(X, Z) * 6.283; B.Pitch = .6; B.Roll = 0; B.Fl = 0; B.Hd = 0;
            Init = true;
            return true;
        }

        public bool Ok() => Init && lands.LandOpen(7) && CamDist() < 30 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 14;   // rksOk

        // rksDrop(): false with no roller («Нет сизоворонки») or when it is busy («Сизоворонка занята»)
        public bool Drop()
        {
            if (!Init) return false;
            if (St != Doing.Perch) return false;
            var p = P[(int)Math.Floor(Rand() * P.Count)];
            St = Doing.Down; U = 0; Drops++; Fr = new[] { B.X, B.Y, B.Z }; To = new[] { p[0], land.Underfoot(p[0], p[1]), p[1] };
            return true;
        }

        // rksShow() (G.rksShow): false with no roller or when it is busy
        public bool Show()
        {
            if (!Init) return false;
            if (St != Doing.Perch) return false;
            St = Doing.Climb; U = 0; Shows++; Fr = new[] { B.X, B.Y, B.Z };
            double a = Rand() * 6.283;
            To = new[] { Top[0] + Math.Cos(a) * .5, Top[1] + 1.6, Top[2] + Math.Sin(a) * .5 };
            return true;
        }

        // rksArc(lift)
        void Arc(double lift)
        {
            double e = U * U * (3 - 2 * U), px = B.X, pz = B.Z;
            B.X = Fr[0] + (To[0] - Fr[0]) * e; B.Z = Fr[2] + (To[2] - Fr[2]) * e; B.Y = Fr[1] + (To[1] - Fr[1]) * e + lift * Math.Sin(Math.PI * U);
            if (TerraMath.JsHypot(B.X - px, B.Z - pz) > 1e-4) B.H = Math.Atan2(B.Z - pz, B.X - px);
        }

        void Hide() { Shown = false; NWing = 0; }

        // updateRks528(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(7)) { if (Init) { Init = false; K = 0; } Hide(); return; }
            if ((Chk -= d) <= 0) { Chk = 8; if (St == Doing.Perch && (!Init || !srp.BushOk(C))) Site(); }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Hide(); return; }
            double S = SIZE * K;
            bool near = CamDist() < 24 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 10;
            if (!Hold)
            {
                Tt += d;
                if (St == Doing.Perch)
                {
                    B.Pitch = .6; B.Roll = 0; B.Fl = 0; B.H += Math.Sin(Tt * .7) * .5 * d; B.Hd = .2 * Math.Sin(Tt * 1.1);
                    if ((Ts -= d) <= 0) { Ts = 20 + Rand() * 10; Show(); }
                    else if ((T -= d) <= 0) { T = 7 + Rand() * 4; Drop(); }
                }
                else if (St == Doing.Down)
                {
                    U = Math.Min(1, U + d / .7); B.Pitch = -.25; B.Fl += d * 8; Arc(.1);
                    if (U >= 1) { St = Doing.Peck; T2 = .5; }
                }
                else if (St == Doing.Peck)
                {
                    B.Pitch = 0; B.Hd = -.9 * Math.Max(0, Math.Sin((.5 - T2) * Math.PI * 4));
                    if ((T2 -= d) <= 0) { St = Doing.Up; U = 0; Fr = new[] { B.X, B.Y, B.Z }; To = (double[])Top.Clone(); }
                }
                else if (St == Doing.Up)
                {
                    U = Math.Min(1, U + d / .8); B.Pitch = .2; B.Fl += d * 30; Arc(.15);
                    if (U >= 1) { St = Doing.Perch; B.X = Top[0]; B.Y = Top[1]; B.Z = Top[2]; }
                }
                else if (St == Doing.Climb)
                {
                    U = Math.Min(1, U + d / 1.6);
                    double e = 1 - (1 - U) * (1 - U), px = B.X, pz = B.Z;
                    B.X = Fr[0] + (To[0] - Fr[0]) * e; B.Z = Fr[2] + (To[2] - Fr[2]) * e; B.Y = Fr[1] + (To[1] - Fr[1]) * e;
                    if (TerraMath.JsHypot(B.X - px, B.Z - pz) > 1e-4) B.H = Math.Atan2(B.Z - pz, B.X - px);
                    B.Pitch = .9; B.Roll = 0; B.Fl += d * 34;
                    if (U >= 1) { St = Doing.Tumble; U = 0; Fr = new[] { B.X, B.Y, B.Z }; }
                }
                else if (St == Doing.Tumble)
                {
                    U = Math.Min(1, U + d / 2);
                    double u = U, ty = Top[1] + .25, side = Math.Sin(u * Math.PI * 8) * .15 * Math.Sin(Math.PI * u), c = Math.Cos(B.H), s2 = Math.Sin(B.H);
                    B.X = Fr[0] + (Top[0] - Fr[0]) * u - s2 * side; B.Z = Fr[2] + (Top[2] - Fr[2]) * u + c * side; B.Y = Fr[1] + (ty - Fr[1]) * u * u * (3 - 2 * u);
                    B.Pitch = -.5; B.Roll = 1.3 * Math.Sin(Tt * 4 * 6.283) * Math.Sin(Math.PI * u); B.Fl += d * 20;
                    MaxRoll = Math.Max(MaxRoll, Math.Abs(B.Roll));
                    if (!Said && near && u > .3)
                    {
                        Said = true;
                        if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
                    }
                    if (u >= 1) { St = Doing.Land; U = 0; Fr = new[] { B.X, B.Y, B.Z }; To = (double[])Top.Clone(); B.Roll = 0; }
                }
                else
                {
                    U = Math.Min(1, U + d / .6); B.Pitch = .3; B.Fl += d * 30; Arc(.02);
                    if (U >= 1) { St = Doing.Perch; B.X = Top[0]; B.Y = Top[1]; B.Z = Top[2]; T = Math.Max(T, 3); }
                }
                if (St == Doing.Climb || St == Doing.Tumble) MaxAlt = Math.Max(MaxAlt, B.Y - Top[1]);
                if (St != Doing.Perch && St != Doing.Peck) MinUp = Math.Min(MinUp, B.Y - land.Underfoot(B.X, B.Z));
            }
            bool fly = St != Doing.Perch && St != Doing.Peck;
            Compose(B.X, B.Y + .035 * S, B.Z, B.Roll, -B.H, B.Pitch, S); Array.Copy(m, BodyM, 16);
            Move(-.045, 0, 0); TurnZ(fly ? .05 : .3); Array.Copy(m, TailM, 16);
            if (fly)
            {
                double ph = .85 * Math.Sin(B.Fl) * (St == Doing.Down || St == Doing.Tumble ? .35 : 1);
                Array.Copy(BodyM, m, 16); Move(0, .02, .02); TurnX(-ph); Array.Copy(m, WingM[0], 16);
                Array.Copy(BodyM, m, 16); Move(0, .02, -.02); TurnX(Math.PI + ph); Array.Copy(m, WingM[1], 16);
                NWing = 2;
            }
            else NWing = 0;
            Shown = true;
        }
    }
}
