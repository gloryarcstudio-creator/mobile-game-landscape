// Greater kudu at a warm-land forest edge (step U414), the prototype's updateKdu538 (KDU, kduWide, kduTr, kduSite, kduAlarm, kduTurn,
// kduWalk): every 8 s until found, a warm-land cell centre on open ground (the meerkats') — first wide (far from the other warm-land
// scenes there and at 8 points 1.6 round it, and 4.6 from the elephants' route), then only far there (the agamas'), then not at all
// — 2.2 from the mongoose mound, the aardvark, the monitor, the cheetahs' rock, the gazelles, the guineafowl, the shrike, the baobab,
// the roller, the ground squirrels, the lioness, the hyenas' lurk spot, the caracal's hide, the sengis' home, the hamerkop's tree and
// the queleas' meadow, with 2 trees within 4 cells; one of 8 headings towards the trees with 2 trunks within 1 of the edge point
// (refuge distance 1.3, 1.1 or .9), three refuge points on open ground .35 from every trunk, three browse spots and a leafy shrub by
// each, level within .15, and open paths .3 from the trunks; the most trunks and the farthest refuge (less a hash) win. A bull and
// two cows browse their shrubs, shuffling about their spots. Every 18–28 s (or Alarm()) they lift their heads, the bull barks twice
// and all bound 1.3 a second to the refuge in high leaps (.4 long, up to .12), turn and look back 3–5 s, then walk back .22 a second
// and browse again. Shown when the view is within 34 and 16 of it; fades. The chronicle and a message on the first flight near.
// Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Kudu
    {
        public const string CHRON = "kdu538";       // «На опушке Тёплой земли паслись антилопы куду. Самец с длинными винтовыми рогами хрипло гавкнул — и всё стадо высокими прыжками унеслось к деревьям, а потом осторожно вернулось к кустам»
        public const string SEEN_T = "Куду: тревожный лай!";
        public const double SIZE = 1.6;             // KDU_S
        public const int NA = 3;                    // a bull and two cows
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.kduHold)
        public Func<string, bool> ChronOnce;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)
        public event Action<string, float> Toast;

        public enum Herd { Browse, Alert, Flee, Look, Back }
        public enum Doing { Browse, Shuffle, Alert, Flee, Look, Back }
        // a kudu: its number (0 the bull), where it is, its heading and its browsing heading, what it does, its clock, its head's and
        // tail's angles, its walk phase, its leaps so far, its jump height and pitch, where it walks to
        public sealed class Animal { public int Q; public double X, Z, H, Hb, T, Hd = -1.1, Wph, Lp, Jy, Pitch, Tail, Tx, Tz; public Doing St; }

        // KDU
        public double K, Chk, X, Z, Y, U, DR = 1, T = 20, U2, MaxUp, MinTrunk = 9, MaxOff, Tt;
        public int Sites, Pass, Flees, Barks, Leaps, Off;
        public const double ROOM = .85;             // so far from the burrows, mounds and stumps of the others (step U1159)
        public Func<double, double, double> Crowd;  // how far the nearest of these is from x, z; null = the page's choice of a place
        public bool Init, Said;
        public Herd St = Herd.Browse;
        public double[][] S = new double[0][], R = new double[0][], Fp = new double[0][];   // browse spots, refuges, shrubs [x, z]
        public List<double[]> Tr = new List<double[]>();   // KDU.T: the trunks near [x, z, size]
        public List<Animal> A = new List<Animal>();
        public int[] Why;                           // KDU.why: warm-land cells, open, far, edges, refuges, spots (null until searched)
        // drawn while Shown: the bodies at BodyM, heads at HeadM, tails at TailM, legs at LegM (four each), the bull's horns at HornM
        // when HornShown, the shrubs at ShrubM (the three.js matrices, 16 numbers column by column)
        public bool Shown, HornShown;
        public int NBody, NLeg, NShrub;
        public readonly double[][] BodyM = new double[NA][], HeadM = new double[NA][], TailM = new double[NA][], LegM = new double[NA * 4][], ShrubM = new double[NA][];
        public readonly double[] HornM = new double[16];
        readonly double[] w4 = new double[16], x4 = new double[16], t4 = new double[16];
        readonly LandShape land; readonly Lands lands; readonly Meerkats srk; readonly Agamas agm; readonly Elephants ele; readonly FishEagle orl; readonly Mongooses mng;
        readonly Aardvark ory; readonly NileMonitor vrn; readonly Cheetahs cht; readonly Gazelles gzl; readonly Guineafowl csr; readonly FiscalShrike srp; readonly Baobab bao;
        readonly Roller rks; readonly GroundSquirrels xrs; readonly Lioness lns; readonly Hyenas hyn; readonly Caracal krk; readonly Sengis sng; readonly Hamerkop hmk; readonly Queleas qla;

        public Kudu(LandShape land, Lands lands, Meerkats srk, Agamas agm, Elephants ele, FishEagle orl, Mongooses mng, Aardvark ory, NileMonitor vrn, Cheetahs cht,
            Gazelles gzl, Guineafowl csr, FiscalShrike srp, Baobab bao, Roller rks, GroundSquirrels xrs, Lioness lns, Hyenas hyn, Caracal krk, Sengis sng, Hamerkop hmk,
            Queleas qla, int seed = 538)
        {
            this.land = land; this.lands = lands; this.srk = srk; this.agm = agm; this.ele = ele; this.orl = orl; this.mng = mng; this.ory = ory; this.vrn = vrn; this.cht = cht;
            this.gzl = gzl; this.csr = csr; this.srp = srp; this.bao = bao; this.rks = rks; this.xrs = xrs; this.lns = lns; this.hyn = hyn; this.krk = krk; this.sng = sng;
            this.hmk = hmk; this.qla = qla;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < NA; k++) { BodyM[k] = new double[16]; HeadM[k] = new double[16]; TailM[k] = new double[16]; ShrubM[k] = new double[16]; }
            for (int k = 0; k < NA * 4; k++) LegM[k] = new double[16];
        }

        static void Set(double[] e, double a0, double a1, double a2, double a4, double a5, double a6, double a8, double a9, double a10, double a12, double a13, double a14)
        {
            e[0] = a0; e[1] = a1; e[2] = a2; e[3] = 0; e[4] = a4; e[5] = a5; e[6] = a6; e[7] = 0; e[8] = a8; e[9] = a9; e[10] = a10; e[11] = 0; e[12] = a12; e[13] = a13; e[14] = a14; e[15] = 1;
        }

        // compose(position, the quaternion of Euler (0, ey, ez, 'YZX'), (s, s, s)) into e; with both angles 0 it is the identity
        static void Compose(double[] e, double px, double py, double pz, double ey, double ez, double s)
        {
            double c1 = Math.Cos(0 / 2.0), c2 = Math.Cos(ey / 2), c3 = Math.Cos(ez / 2), s1 = Math.Sin(0 / 2.0), s2 = Math.Sin(ey / 2), s3 = Math.Sin(ez / 2);
            double qx = s1 * c2 * c3 + c1 * s2 * s3, qy = c1 * s2 * c3 + s1 * c2 * s3, qz = c1 * c2 * s3 - s1 * s2 * c3, qw = c1 * c2 * c3 - s1 * s2 * s3;
            double x2 = qx + qx, y2 = qy + qy, z2 = qz + qz, xx = qx * x2, xy = qx * y2, xz = qx * z2, yy = qy * y2, yz = qy * z2, zz = qz * z2, wx = qw * x2, wy = qw * y2, wz = qw * z2;
            Set(e, (1 - (yy + zz)) * s, (xy + wz) * s, (xz - wy) * s, (xy - wz) * s, (1 - (xx + zz)) * s, (yz + wx) * s, (xz + wy) * s, (yz - wx) * s, (1 - (xx + yy)) * s, px, py, pz);
        }

        // three.js's Matrix4.multiply (a = a · b), column by column
        void Mul(double[] a, double[] b)
        {
            var c = t4; Array.Copy(a, c, 16);
            for (int j = 0; j < 4; j++)
                for (int r = 0; r < 4; r++)
                    a[j * 4 + r] = c[r] * b[j * 4] + c[4 + r] * b[j * 4 + 1] + c[8 + r] * b[j * 4 + 2] + c[12 + r] * b[j * 4 + 3];
        }

        // m = w · translation (tx, ty, tz) · rotation about z by az [· scale (1, sy, 1) when sy is not 1]
        void Part(double[] m, double tx, double ty, double tz, double az, double sy)
        {
            Array.Copy(w4, m, 16);
            Set(x4, 1, 0, 0, 0, 1, 0, 0, 0, 1, tx, ty, tz); Mul(m, x4);
            double c = Math.Cos(az), s = Math.Sin(az);
            Set(x4, c, s, 0, -s, c, 0, 0, 0, 1, 0, 0, 0); Mul(m, x4);
            if (sy != 1) { Set(x4, 1, 0, 0, 0, sy, 0, 0, 0, 1, 0, 0, 0); Mul(m, x4); }
        }

        // kduWide(x, z, r)
        public bool Wide(double x, double z, double r)
        {
            if (agm.Far(x, z) != 0) return false;
            for (int q = 0; q < 8; q++) { double a = q * .7854; if (agm.Far(x + Math.Cos(a) * r, z + Math.Sin(a) * r) != 0) return false; }
            if (ele.Init)
            {
                double[] a = ele.Hp, b = ele.Sp; double vx = b[0] - a[0], vz = b[1] - a[1], L2 = vx * vx + vz * vz;
                if (L2 == 0) L2 = 1;
                double u = Math.Max(0, Math.Min(1, ((x - a[0]) * vx + (z - a[1]) * vz) / L2));
                if (TerraMath.JsHypot(x - a[0] - vx * u, z - a[1] - vz * u) < 3 + r) return false;
            }
            return true;
        }

        // kduTr(T, x, z): the nearest trunk's distance (9 at most)
        public static double TrunkDist(List<double[]> T, double x, double z)
        {
            double m = 9;
            foreach (var t in T) m = Math.Min(m, TerraMath.JsHypot(t[0] - x, t[1] - z));
            return m;
        }

        static readonly int[] PASSES = { 2, 1, 0 };
        static readonly double[] DRS = { 1.3, 1.1, .9 };

        bool Level(double[] p, double y0) => srk.Good(p[0], p[1]) && Math.Abs(land.Underfoot(p[0], p[1]) - y0) <= .15;

        // kduSite(): false with no place («Нет опушки для куду»)
        public bool Site()
        {
            Sites++;
            var Y6 = Why = new int[6];
            var F = new List<double[]>();
            if (mng.Init) F.Add(new[] { mng.X, mng.Z });
            if (ory.Init) F.Add(new[] { ory.X, ory.Z });
            if (vrn.Init) F.Add(new[] { vrn.X, vrn.Z });
            if (cht.Init) F.Add(new[] { cht.X, cht.Z });
            if (gzl.Init) F.Add(new[] { gzl.X, gzl.Z });
            if (csr.Init) F.Add(new[] { csr.X, csr.Z });
            if (srp.Init) F.Add(new[] { srp.X, srp.Z });
            if (bao.Init) F.Add(new[] { bao.X, bao.Z });
            if (rks.Init) F.Add(new[] { rks.X, rks.Z });
            if (xrs.Init) F.Add(new[] { xrs.X, xrs.Z });
            if (lns.Init) F.Add(new[] { lns.X, lns.Z });
            if (hyn.Init) F.Add(new[] { hyn.L[0], hyn.L[1] });
            if (krk.Init) F.Add(new[] { krk.Hx, krk.Hz });
            if (sng.Init) F.Add(new[] { sng.B[0].X, sng.B[0].Z });
            if (hmk.Init) F.Add(new[] { hmk.Tx, hmk.Tz });
            if (qla.Init) F.Add(new[] { qla.X, qla.Z });
            bool found = false; double bx = 0, bz = 0, bY = 0, bu = 0, bdR = 0; int bPass = 0; double[][] bS = null, bR = null, bF = null; List<double[]> bT = null;
            double bs = 1e9;
            foreach (int strict in PASSES)
            {
                for (int c = 0; c < land.N; c++)
                {
                    if (land.Region[c] != 7) continue;
                    Y6[0]++;
                    int i = c % land.W, j = (c - i) / land.W; double x = i + .5, z = j + .5;
                    if (!srk.Good(x, z)) continue;
                    Y6[1]++;
                    if (strict == 2 && !Wide(x, z, 1.6) || strict == 1 && agm.Far(x, z) != 0 || Near(F, x, z, 2.2)) continue;
                    Y6[2]++;
                    double y0 = land.Underfoot(x, z);
                    var trs = new List<double[]>();
                    for (int b = -4; b <= 4; b++)
                        for (int a = -4; a <= 4; a++)
                        {
                            int ii = i + a, jj = j + b;
                            if (!land.Inb(ii, jj)) continue;
                            int cc = land.Idx(ii, jj);
                            if (land.Obj[cc] == Flora.T_TREE) trs.Add(orl.TrunkAt(cc));
                        }
                    if (trs.Count < 2) continue;
                    for (int q = 0; q < 8; q++)
                    {
                        double h = q * .7854, ux = Math.Cos(h), uz = Math.Sin(h), vx = -uz, vz = ux;
                        Func<double, double, double[]> at = (fa, sa) => new[] { x + ux * fa + vx * sa, z + uz * fa + vz * sa };
                        foreach (var dR in DRS)
                        {
                            var E = at(dR + .9, 0); int nt = 0;
                            foreach (var tr in trs) if (TerraMath.JsHypot(tr[0] - E[0], tr[1] - E[1]) < 1) nt++;
                            if (nt < 2) continue;
                            Y6[3]++;
                            var R3 = new[] { at(dR, 0), at(dR, .45), at(dR, -.45) };
                            bool rok = true;
                            foreach (var p in R3) if (!(srk.Good(p[0], p[1]) && TrunkDist(trs, p[0], p[1]) >= .35)) { rok = false; break; }
                            if (!rok) continue;
                            Y6[4]++;
                            var S3 = new[] { at(0, 0), at(-.55, .7), at(-.5, -.65) };
                            var F3 = new[] { at(0, .5), at(-1.05, .7), at(-.5, -1.15) };
                            bool lok = true;
                            foreach (var p in S3) if (!Level(p, y0)) { lok = false; break; }
                            if (lok) foreach (var p in F3) if (!Level(p, y0)) { lok = false; break; }
                            if (!lok) continue;
                            bool ok = true;
                            for (int k = 0; k < 3 && ok; k++)
                            {
                                double[] pa = S3[k], pb = R3[k]; double L = TerraMath.JsHypot(pb[0] - pa[0], pb[1] - pa[1]);
                                for (double f = 0; f <= L + .01 && ok; f += .15)
                                {
                                    double px = pa[0] + (pb[0] - pa[0]) * f / L, pz = pa[1] + (pb[1] - pa[1]) * f / L;
                                    if (!srk.Good(px, pz) || TrunkDist(trs, px, pz) < .3) ok = false;
                                }
                            }
                            if (!ok) continue;
                            Y6[5]++;
                            double sc = -nt - dR + TerraMath.Hash(i * .53 + q, j * .71) * 1.5;
                            if (Crowd != null) { double near = Crowd(x, z); foreach (var p in S3) near = Math.Min(near, Crowd(p[0], p[1])); foreach (var p in F3) near = Math.Min(near, Crowd(p[0], p[1])); if (near < ROOM) sc += 40 + 20 * (ROOM - near); }
                            if (sc < bs) { bs = sc; found = true; bx = x; bz = z; bY = y0; bu = h; bdR = dR; bS = S3; bR = R3; bF = F3; bT = trs; bPass = strict; }
                            break;
                        }
                    }
                }
                if (found && bs < 20) break;      // a place among other animals' things is taken only when there is no other
            }
            if (!found) { Init = false; A = new List<Animal>(); return false; }
            X = bx; Z = bz; Y = bY; U = bu; DR = bdR; S = bS; R = bR; Fp = bF; Tr = bT; Pass = bPass;
            double[] hs = { U + Math.PI / 2, U + Math.PI, U - Math.PI / 2 };
            A = new List<Animal>();
            for (int q = 0; q < NA; q++)
                A.Add(new Animal { Q = q, X = S[q][0], Z = S[q][1], H = hs[q], Hb = hs[q], St = Doing.Browse, T = 1 + q * 1.3, Hd = -1.1, Wph = q * 1.9, Lp = 0, Jy = 0, Pitch = 0, Tail = 0, Tx = 0, Tz = 0 });
            St = Herd.Browse; T = 16 + Rand() * 6; Init = true;
            return true;
        }

        static bool Near(List<double[]> F, double x, double z, double r)
        {
            foreach (var p in F) if (TerraMath.JsHypot(p[0] - x, p[1] - z) < r) return true;
            return false;
        }

        public bool Ok() => Init && lands.LandOpen(7) && CamDist() < 34 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 16;   // kduOk

        // kduAlarm() (G.kduAlarm): false with no kudu («Нет куду») or when they are already alarmed («Куду уже насторожились»)
        public bool Alarm()
        {
            if (!Init) return false;
            if (St != Herd.Browse) return false;
            St = Herd.Alert; U2 = 0;
            foreach (var a in A) a.St = Doing.Alert;
            return true;
        }

        // kduTurn(A, h, r, d)
        static void Turn(Animal a, double h, double r, double d)
        {
            double dh = h - a.H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); a.H += dh * Math.Min(1, d * r);
        }

        // kduWalk(A, tx, tz, sp, d): true when there (within .025); else the step taken in v
        static bool Walk(Animal a, double tx, double tz, double sp, double d, out double v)
        {
            double dx = tx - a.X, dz = tz - a.Z, L = TerraMath.JsHypot(dx, dz);
            v = 0;
            if (L < .025) return true;
            Turn(a, Math.Atan2(dz, dx), 8, d);
            v = Math.Min(L, sp * d); a.X += dx / L * v; a.Z += dz / L * v;
            return false;
        }

        void Hide() { Shown = false; HornShown = false; NBody = NLeg = NShrub = 0; }

        static readonly double[][] LEGS = { new[] { .11, .045, 0, 1 }, new[] { .11, -.045, Math.PI, 1 }, new[] { -.11, .045, Math.PI, -1 }, new[] { -.11, -.045, 0, -1 } };

        // updateKdu538(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(7)) { if (Init) { Init = false; K = 0; } Hide(); return; }
            if (!Init)
            {
                if ((Chk -= d) <= 0) { Chk = 8; Site(); }
                if (!Init) { Hide(); return; }
            }
            bool on = Ok(); K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0)) { Hide(); return; }
            bool near = CamDist() < 24 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 10;
            if (!Hold)
            {
                Tt += d;
                if (St == Herd.Browse && (T -= d) <= 0) Alarm();
                if (St == Herd.Alert)
                {
                    U2 += d;
                    if (U2 >= .35 && Barks % 2 == 0 && U2 < .5 || U2 >= .75 && Barks % 2 == 1) { Barks++; if (near) Tone?.Invoke(260, .16, .05, "sawtooth", -90, 0); }
                    if (U2 >= 1.2)
                    {
                        St = Herd.Flee; Flees++;
                        foreach (var a in A) { a.St = Doing.Flee; a.Lp = 0; a.Tx = R[a.Q][0]; a.Tz = R[a.Q][1]; }
                        if (!Said && near && K > .5)
                        {
                            Said = true;
                            if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
                        }
                    }
                }
                if (St == Herd.Flee && A.TrueForAll(a => a.St == Doing.Look)) { St = Herd.Look; U2 = 3 + Rand() * 2; }
                if (St == Herd.Look && (U2 -= d) <= 0) { St = Herd.Back; foreach (var a in A) { a.St = Doing.Back; a.T = a.Q * .6; } }
                if (St == Herd.Back && A.TrueForAll(a => a.St == Doing.Browse)) { St = Herd.Browse; T = 18 + Rand() * 10; }
                foreach (var a in A)
                {
                    double hd = -1.1, tail = 0; a.Jy = 0; a.Pitch = 0; double v;
                    if (a.St == Doing.Browse)
                    {
                        hd = -1.15 + .1 * Math.Sin(Tt * 4 + a.Q * 2); Turn(a, a.Hb, 3, d);
                        if ((a.T -= d) <= 0)
                        {
                            a.St = Doing.Shuffle; var p = S[a.Q];
                            a.Tx = p[0] + (Rand() - .5) * .14; a.Tz = p[1] + (Rand() - .5) * .14;
                            if (!srk.Good(a.Tx, a.Tz)) { a.Tx = p[0]; a.Tz = p[1]; }
                        }
                    }
                    else if (a.St == Doing.Shuffle)
                    {
                        hd = -.8;
                        if (Walk(a, a.Tx, a.Tz, .06, d, out v)) { a.St = Doing.Browse; a.T = 3 + Rand() * 4; }
                        else a.Wph += v * 40;
                    }
                    else if (a.St == Doing.Alert) { hd = .1; Turn(a, U + Math.PI + (a.Q - 1) * .4, 3, d); }
                    else if (a.St == Doing.Flee)
                    {
                        hd = .05; tail = -2.6;
                        if (Walk(a, a.Tx, a.Tz, 1.3, d, out v)) { a.St = Doing.Look; a.Lp = 0; }
                        else
                        {
                            double l0 = a.Lp; a.Lp += v / .4;
                            if (Math.Floor(a.Lp) > Math.Floor(l0)) Leaps++;
                            double f = a.Lp % 1; a.Jy = .12 * Math.Sin(Math.PI * f); a.Pitch = .35 * Math.Cos(Math.PI * f); a.Wph = f; MaxUp = Math.Max(MaxUp, a.Jy);
                        }
                    }
                    else if (a.St == Doing.Look)
                    {
                        hd = .15 + .08 * Math.Sin(Tt * 1.5 + a.Q); tail = -2.6 * Math.Max(0, Math.Min(1, (U2 - 1) / 2)); Turn(a, U + Math.PI + (a.Q - 1) * .3, 3, d);
                    }
                    else
                    {
                        hd = -.2;
                        if ((a.T -= d) <= 0)
                        {
                            var p = S[a.Q];
                            if (Walk(a, p[0], p[1], .22, d, out v)) { a.St = Doing.Browse; a.T = 2 + Rand() * 3; }
                            else a.Wph += v * 26;
                        }
                    }
                    a.Hd += (hd - a.Hd) * Math.Min(1, d * 5); a.Tail += (tail - a.Tail) * Math.Min(1, d * 6);
                    MinTrunk = Math.Min(MinTrunk, TrunkDist(Tr, a.X, a.Z));
                    if (!srk.Good(a.X, a.Z)) Off++;
                    if (a.St == Doing.Browse || a.St == Doing.Shuffle) { var p = S[a.Q]; MaxOff = Math.Max(MaxOff, TerraMath.JsHypot(a.X - p[0], a.Z - p[1])); }
                }
            }
            int n = 0, nl = 0;
            foreach (var a in A)
            {
                double s = SIZE * K * (a.Q != 0 ? .88 : 1), sw = a.St == Doing.Shuffle || a.St == Doing.Back ? .35 * Math.Sin(a.Wph) : 0, gy = land.Underfoot(a.X, a.Z) + a.Jy * K;
                bool fl = a.St == Doing.Flee;
                Compose(w4, a.X, gy, a.Z, -a.H, a.Pitch, s); Array.Copy(w4, BodyM[n], 16);
                Part(HeadM[n], .15, .36, 0, a.Hd, 1); if (a.Q == 0) Array.Copy(HeadM[n], HornM, 16);
                Part(TailM[n], -.18, .35, 0, a.Tail, 1);
                double air = fl ? Math.Sin(Math.PI * a.Wph) : 0;
                foreach (var g in LEGS)
                {
                    double ang = fl ? g[3] * (.75 * air - .25) : sw * Math.Cos(g[2]);
                    Part(LegM[nl++], g[0], .28, g[1], ang, .28);
                }
                n++;
            }
            NBody = n; NLeg = nl; HornShown = A.Count > 0;
            int nf = 0;
            foreach (var p in Fp) Compose(ShrubM[nf++], p[0], land.Underfoot(p[0], p[1]), p[1], 0, 0, K);
            NShrub = nf;
            Shown = true;
        }
    }
}
