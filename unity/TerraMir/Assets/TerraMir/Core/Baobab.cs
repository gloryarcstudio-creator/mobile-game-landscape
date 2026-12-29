// A baobab on the warm land's meadow with fruit bats at dusk (step U398), the prototype's updateBao522 (BAO, baoFar, baoSite, baoGeom,
// baoOk, baoGood, baoVisit): every 8 s while it is unset, or its cell went bad while the bats circle, a land 7 cell with sunbird
// ground (nktGood) away from the mongooses' neighbours (mngFar), 3 from their mound and 2.5 from the shrike's bush, the aardvark,
// the lioness, the monitor, the cheetahs' rock, the gazelles, the guineafowl, the hyenas' lurk spot, the caracal, the warthogs'
// burrow and the dik-diks' thicket; 4 or more of its 8 neighbours good on the same level (the prototype's note says 7) and no tree
// within 1.4; the most open wins (with a little hash). The tree (turned by a hash of its place) carries nine flowers under its six
// branches: green buds by day, big white flowers opening at dusk (open = (evening - .3) / .15). From evening .42 three fruit bats
// circle the crown (r .75–.99, .9/s) and every 3–6 s the first circling one flies to an open flower (1.1 s) and hovers at it .9 s
// drinking, then goes back (1 s). The shared Euler of the prototype takes the bats' order 'YZX' once a bat is drawn, so the flowers
// turn in that order from then on. Shown when the view is within 30 and 14 of the tree; fades. A sip near gives a high squeak;
// the chronicle and a message on the first one seen near.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Baobab
    {
        public const string CHRON = "bao522";       // «На лугу Тёплой земли стоит старый баобаб…»
        public const string SEEN_T = "Крыланы прилетели к цветам баобаба!";
        public const double TOP = 1.0;              // BAO_TOP
        public const int PH3 = 100, NF = 10, NB = 3; // the warm lands' first row; flowers at most; bats
        public static readonly double[] BR = Branches();   // baoBr: the six branches' angles
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve = () => 0;          // eve
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.baoHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public enum Doing { Loop, Go, Sip, Back }
        public sealed class Bat { public int Q, F = -1; public double A, R, X, Y, Z, Hh, U, Fl; public Doing St; public double[] Fr; }

        // BAO
        public double K, Chk, X, Z, Y, H, Open, Bk, Vt = 4, MaxR, MinY = 9, Tt;
        public int Sites, Visits;
        public bool Init, Want, Said, EuYzx;
        public List<double[]> F = new List<double[]>();   // the flowers [x, y, z]
        public List<Bat> A = new List<Bat>();
        public readonly int[] Why = new int[5];     // BAO.why: land 7 cells, good, far, open, no tree near
        // drawn while Shown: the three.js matrices (16 numbers, column by column) of the tree, the NFlower open flowers, the NBud buds,
        // the NBat bats and their NWing wings
        public Func<double, double, bool> Room;     // step U1118: whether no other tree has that place already (null: not asked)
        public bool Shown;
        public int NFlower, NBud, NBat, NWing;
        public readonly double[] TreeM = new double[16];
        public readonly double[][] FlowerM = new double[NF][], BudM = new double[NF][], BatM = new double[NB][], WingM = new double[NB * 2][];
        readonly double[] m = new double[16], x4 = new double[16];
        readonly LandShape land; readonly Lands lands; readonly Sunbirds nkt; readonly Mongooses mng; readonly FiscalShrike srp; readonly Aardvark ory;
        readonly Lioness lns; readonly NileMonitor vrn; readonly Cheetahs cht; readonly Gazelles gzl; readonly Guineafowl csr; readonly Hyenas hyn;
        readonly Caracal krk; readonly Warthogs wtg; readonly DikDiks dkd;

        public Baobab(LandShape land, Lands lands, Sunbirds nkt, Mongooses mng, FiscalShrike srp, Aardvark ory, Lioness lns, NileMonitor vrn, Cheetahs cht,
            Gazelles gzl, Guineafowl csr, Hyenas hyn, Caracal krk, Warthogs wtg, DikDiks dkd, int seed = 522)
        {
            this.land = land; this.lands = lands; this.nkt = nkt; this.mng = mng; this.srp = srp; this.ory = ory; this.lns = lns; this.vrn = vrn; this.cht = cht;
            this.gzl = gzl; this.csr = csr; this.hyn = hyn; this.krk = krk; this.wtg = wtg; this.dkd = dkd;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < NF; k++) { FlowerM[k] = new double[16]; BudM[k] = new double[16]; }
            for (int k = 0; k < NB; k++) BatM[k] = new double[16];
            for (int k = 0; k < WingM.Length; k++) WingM[k] = new double[16];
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

        // compose(position, the quaternion of Euler (ex, ey, ez) in order 'YZX' (yzx) or 'XYZ', (sx, sy, sz)) into e
        static void Compose(double[] e, double px, double py, double pz, double ex, double ey, double ez, bool yzx, double sx, double sy, double sz)
        {
            double c1 = Math.Cos(ex / 2), c2 = Math.Cos(ey / 2), c3 = Math.Cos(ez / 2), s1 = Math.Sin(ex / 2), s2 = Math.Sin(ey / 2), s3 = Math.Sin(ez / 2);
            double qx = s1 * c2 * c3 + c1 * s2 * s3, qw = c1 * c2 * c3 - s1 * s2 * s3, qy, qz;
            if (yzx) { qy = c1 * s2 * c3 + s1 * c2 * s3; qz = c1 * c2 * s3 - s1 * s2 * c3; }
            else { qy = c1 * s2 * c3 - s1 * c2 * s3; qz = c1 * c2 * s3 + s1 * s2 * c3; }
            double x2 = qx + qx, y2 = qy + qy, z2 = qz + qz, xx = qx * x2, xy = qx * y2, xz = qx * z2, yy = qy * y2, yz = qy * z2, zz = qz * z2, wx = qw * x2, wy = qw * y2, wz = qw * z2;
            Set(e, (1 - (yy + zz)) * sx, (xy + wz) * sx, (xz - wy) * sx, (xy - wz) * sy, (1 - (xx + zz)) * sy, (yz + wx) * sy, (xz + wy) * sz, (yz - wx) * sz, (1 - (xx + yy)) * sz, px, py, pz);
        }

        // baoFar(x, z)
        bool Far(double x, double z)
        {
            var P = new List<double[]>();
            if (mng.Init) P.Add(new[] { mng.X, mng.Z, 3 });
            if (srp.Init) P.Add(new[] { srp.X, srp.Z, 2.5 });
            if (ory.Init) P.Add(new[] { ory.X, ory.Z, 2.5 });
            if (lns.Init) P.Add(new[] { lns.X, lns.Z, 2.5 });
            if (vrn.Init) P.Add(new[] { vrn.X, vrn.Z, 2.5 });
            if (cht.Init) P.Add(new[] { cht.X, cht.Z, 2.5 });
            if (gzl.Init) P.Add(new[] { gzl.X, gzl.Z, 2.5 });
            if (csr.Init) P.Add(new[] { csr.X, csr.Z, 2.5 });
            if (hyn.Init) P.Add(new[] { hyn.L[0], hyn.L[1], 2.5 });
            if (krk.Init) P.Add(new[] { krk.Hx, krk.Hz, 2.5 });
            if (wtg.Init) P.Add(new[] { wtg.N[0], wtg.N[1], 2.5 });
            if (dkd.Init) P.Add(new[] { dkd.Hd[0], dkd.Hd[1], 2.5 });
            foreach (var p in P) if (TerraMath.JsHypot(x - p[0], z - p[1]) < p[2]) return false;
            return true;
        }

        // baoSite(): false with no place («Нет места для баобаба»)
        public bool Site()
        {
            Sites++;
            double[] best = null; double bs = -1e9;
            Array.Clear(Why, 0, Why.Length);
            for (int j = PH3; j < land.H - 1; j++)
                for (int i = 1; i < land.W - 1; i++)
                {
                    if (land.Region[land.Idx(i, j)] != 7) continue;
                    Why[0]++;
                    double x = i + .5, z = j + .5;
                    if (!nkt.Good(x, z) || Room != null && !Room(x, z)) continue;
                    Why[1]++;
                    if (!mng.Far(x, z) || !Far(x, z)) continue;
                    Why[2]++;
                    int lv = land.Heights[land.Idx(i, j)], op = 0;
                    for (int b = -1; b <= 1; b++)
                        for (int a = -1; a <= 1; a++)
                            if ((a != 0 || b != 0) && nkt.Good(x + a, z + b) && land.Heights[land.Idx(i + a, j + b)] == lv) op++;
                    if (op < 4) continue;
                    Why[3]++;
                    if (nkt.Trees(x, z, 1.4).Count > 0) continue;
                    Why[4]++;
                    double sc = op + .5 * TerraMath.Hash(i * 1.9, j * 3.3);
                    if (sc > bs) { bs = sc; best = new[] { x, z }; }
                }
            if (best == null) { Init = false; return false; }
            X = best[0]; Z = best[1]; Y = land.Underfoot(X, Z); H = TerraMath.Hash(X * .7, Z * 1.9) * 6.283;
            Geom();
            A = new List<Bat>();
            for (int q = 0; q < NB; q++) A.Add(new Bat { Q = q, A = q * 2.094, R = .75 + .12 * q, St = Doing.Loop, Fl = q, F = -1 });
            Init = true;
            return true;
        }

        // baoGeom(): the flowers under the branches, turned with the tree
        void Geom()
        {
            double c = Math.Cos(H), s2 = Math.Sin(H);
            var Fs = new List<double[]>();
            for (int q = 0; q < BR.Length; q++)
            {
                double a0 = BR[q], t = .75 + .25 * (q % 2);
                foreach (double L in q % 2 != 0 ? new[] { .4 } : new[] { .4, .3 })
                {
                    double lx = Math.Cos(a0) * Math.Sin(t) * L, lz = Math.Sin(a0) * Math.Sin(t) * L, ly = TOP + Math.Cos(t) * L - .03;
                    Fs.Add(new[] { X + lx * c + lz * s2, Y + ly, Z - lx * s2 + lz * c });
                }
            }
            F = Fs.Count > NF ? Fs.GetRange(0, NF) : Fs;
        }

        public bool Ok() => Init && lands.LandOpen(7) && CamDist() < 30 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 14;   // baoOk
        bool Good() => nkt.Good(X, Z);   // baoGood

        // baoVisit() (G.baoVisit): false with no tree or before the bats come
        public bool Visit()
        {
            if (!Init) return false;                // «Нет баобаба»
            if (Bk < .5) return false;              // «Крыланы прилетают в сумерках»
            Want = true; Vt = 0;
            return true;
        }

        void Hide() { Shown = false; NFlower = NBud = NBat = NWing = 0; }

        // updateBao522(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(7)) { if (Init) { Init = false; K = 0; } Hide(); return; }
            if ((Chk -= d) <= 0)
            {
                Chk = 8;
                bool loops = true;
                foreach (var b in A) if (b.St != Doing.Loop) { loops = false; break; }
                if (!Init || !Good() && loops) Site();
            }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Hide(); return; }
            double kk = K, top = Y + TOP * kk;
            bool near = CamDist() < 24 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 10;
            Open = Math.Max(0, Math.Min(1, (Eve() - .3) / .15));
            if (!Hold)
            {
                Tt += d;
                bool want = Eve() >= .42;
                Bk = Math.Max(0, Math.Min(1, Bk + (want ? d : -d) * .5));
                if (Bk > 0)
                {
                    if ((Vt -= d) <= 0 && Open > .7)
                    {
                        Vt = 3 + Rand() * 3;
                        Bat pick = null;
                        foreach (var b in A) if (b.St == Doing.Loop) { pick = b; break; }
                        if (pick != null)
                        {
                            int f = (int)Math.Floor(Rand() * F.Count);
                            for (int q = 0; q < 10 && Used(f); q++) f = (f + 1) % F.Count;
                            pick.F = f; pick.St = Doing.Go; pick.U = 0; pick.Fr = new[] { pick.X, pick.Y, pick.Z };
                        }
                        Want = false;
                    }
                    foreach (var o in A)
                    {
                        o.Fl += d * (o.St == Doing.Sip ? 16 : 9);
                        if (o.St == Doing.Loop || o.St == Doing.Back)
                        {
                            o.A += d * .9 / o.R;
                            double lx = X + Math.Cos(o.A) * o.R, ly = top + .05 + .12 * Math.Sin(Tt * .9 + o.Q * 2), lz = Z + Math.Sin(o.A) * o.R;
                            if (o.St == Doing.Back)
                            {
                                o.U = Math.Min(1, o.U + d / 1);
                                double e = o.U * o.U * (3 - 2 * o.U);
                                o.X = o.Fr[0] + (lx - o.Fr[0]) * e; o.Y = o.Fr[1] + (ly - o.Fr[1]) * e; o.Z = o.Fr[2] + (lz - o.Fr[2]) * e;
                                if (o.U >= 1) o.St = Doing.Loop;
                            }
                            else { o.X = lx; o.Y = ly; o.Z = lz; }
                            o.Hh = o.A + Math.PI / 2;
                        }
                        else if (o.St == Doing.Go)
                        {
                            var fw = F[o.F];
                            double ox = fw[0] - X, oz = fw[2] - Z, oL = TerraMath.JsHypot(ox, oz);
                            if (oL == 0) oL = 1;
                            double tx = fw[0] + ox / oL * .09, ty = fw[1] - .13, tz = fw[2] + oz / oL * .09;
                            o.U = Math.Min(1, o.U + d / 1.1);
                            double e = o.U * o.U * (3 - 2 * o.U), px = o.X, pz = o.Z;
                            o.X = o.Fr[0] + (tx - o.Fr[0]) * e; o.Y = o.Fr[1] + (ty - o.Fr[1]) * e + .1 * Math.Sin(Math.PI * o.U); o.Z = o.Fr[2] + (tz - o.Fr[2]) * e;
                            if (TerraMath.JsHypot(o.X - px, o.Z - pz) > 1e-4) o.Hh = Math.Atan2(o.Z - pz, o.X - px);
                            if (o.U >= 1)
                            {
                                o.St = Doing.Sip; o.U = 0; o.Hh = Math.Atan2(-oz, -ox); Visits++;
                                if (near) Tone?.Invoke(3200, .03, .006, "sine", -900, 0);
                                if (!Said && near && kk > .5)
                                {
                                    Said = true;
                                    if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
                                }
                            }
                        }
                        else if (o.St == Doing.Sip)
                        {
                            o.U += d; o.Y += Math.Sin(Tt * 7) * .002;
                            if (o.U >= .9) { o.St = Doing.Back; o.U = 0; o.Fr = new[] { o.X, o.Y, o.Z }; o.F = -1; }
                        }
                        MaxR = Math.Max(MaxR, TerraMath.JsHypot(o.X - X, o.Z - Z)); MinY = Math.Min(MinY, o.Y - Y);
                    }
                }
            }
            Shown = true;
            Compose(TreeM, X, Y - .02, Z, 0, H, 0, EuYzx, kk, kk, kk);
            double fo = Open, fu = 1 - fo; int nf = 0, nu = 0;
            foreach (var fl in F)
            {
                double sw = .04 * Math.Sin(Tt * 1.3 + fl[0] * 3), fy = Y + (fl[1] - Y) * kk;
                if (fo > .02) Compose(FlowerM[nf++], fl[0], fy, fl[2], sw, 0, sw * .7, EuYzx, kk * fo, kk, kk * fo);
                if (fu > .02) Compose(BudM[nu++], fl[0], fy, fl[2], sw, 0, sw * .7, EuYzx, kk, kk * (.5 + .5 * fu), kk);
            }
            NFlower = nf; NBud = nu;
            int nb = 0, nw = 0; double bsz = 1.6 * kk * Bk;
            if (bsz > .02)
                foreach (var o in A)
                {
                    bool sip = o.St == Doing.Sip;
                    var M = BatM[nb++];
                    Compose(M, o.X, o.Y, o.Z, 0, -o.Hh, sip ? .6 : 0, true, bsz, bsz, bsz); EuYzx = true;
                    double ph = .8 * Math.Sin(o.Fl);
                    Array.Copy(M, m, 16); Move(0, .01, .02); TurnX(-ph); Array.Copy(m, WingM[nw++], 16);
                    Array.Copy(M, m, 16); Move(0, .01, -.02); TurnX(Math.PI + ph); Array.Copy(m, WingM[nw++], 16);
                }
            NBat = nb; NWing = nw;
        }

        bool Used(int f) { foreach (var b in A) if (b.F == f) return true; return false; }

        static double[] Branches() { var r = new double[6]; for (int q = 0; q < 6; q++) r[q] = q * 1.047 + .3; return r; }
    }
}
