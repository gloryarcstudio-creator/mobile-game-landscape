// African wild dogs on the warm land (step U416), the prototype's updateLcn540 (LCN, lcnSite, lcnRally, lcnTurn, lcnWalk): every 8 s
// until found, a warm-land cell centre on open ground (the meerkats') — first wide (the kudu's test at 1.9: far from the other
// warm-land scenes there and at 8 points round it, away from the elephants' route), then far there and clear of the elephants' route
// (4.1) and lake (6.1), then only clear of the elephants, then anything — 2.2 from the mongoose mound, the aardvark, the monitor, the
// cheetahs' rock, the gazelles, the guineafowl, the shrike, the baobab, the roller, the ground squirrels, the queleas' meadow, the
// kudu (and their bull's refuge), the lioness, the hyenas' lurk spot, the caracal's hide, the sengis' home and the hamerkop's tree,
// and 4 from the kudu; its run ring (radius 1.1, 24 points) and rest cluster (.35) on open ground and level within .2; the least
// unevenness of the ring plus .6 hash wins. Five painted dogs lie sphinx-like at rest spots round it. Every 18–26 s (or Rally()) they
// get up (.6 s), mill about for 4 s, nuzzling, tails up, twittering, then run one lap of the ring in single file (1.2 a second, .3
// apart) and trot back to lie down. Shown when the view is within 34 and 16 of it; fades. The chronicle and a message on the first
// rally near. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class WildDogs
    {
        public const string CHRON = "lcn540";       // «На лугу Тёплой земли отдыхала стая гиеновидных собак — пятнистых, будто раскрашенных кистью. Они вскочили, с щебетом обнюхались, задрав белые кончики хвостов, и всей стаей пробежали круг по лугу»
        public const string SEEN_T = "Гиеновидные собаки собрались на охоту!";
        public const double SIZE = 1.3, RING = 1.1; // LCN_S, LCN_R
        public const int ND = 5;                    // LCN_N
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.lcnHold)
        public Func<string, bool> ChronOnce;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)
        public event Action<string, float> Toast;

        public enum Pack { Rest, Up, Greet, Run, Back }
        public enum Doing { Lie, Up, Greet, ToRing, Lap, Home }
        // a dog: its number, where it is, its heading, what it does, its clock, where it heads, its angle round the ring and how far it
        // has run, how much it lies, its head and tail angles, its walk phase
        public sealed class Dog { public int Q; public double X, Z, H, T, Tx, Tz, Ang, Run, Lie = 1, Hd = -.5, Tail, Wph; public Doing St; }

        // LCN
        public double K, Chk, X, Z, Y, A0, T = 12, U, Tt;
        public int Sites, Pass, Rallies, Laps, Tw, Off;
        public bool Init, Said;
        public Pack St = Pack.Rest;
        public double[][] S = new double[0][];      // the rest spots [x, z, heading]
        public List<Dog> D = new List<Dog>();
        public int[] Why;                           // LCN.why: warm-land cells, open, far, rings (null until searched)
        // drawn while Shown: the bodies at BodyM, heads at HeadM, tails at TailM, legs at LegM (four each) (the three.js matrices, 16
        // numbers column by column)
        public bool Shown;
        public int NBody, NLeg;
        public readonly double[][] BodyM = new double[ND][], HeadM = new double[ND][], TailM = new double[ND][], LegM = new double[ND * 4][];
        readonly double[] w4 = new double[16], x4 = new double[16], t4 = new double[16];
        readonly LandShape land; readonly Lands lands; readonly Meerkats srk; readonly Agamas agm; readonly Elephants ele; readonly Mongooses mng; readonly Aardvark ory;
        readonly NileMonitor vrn; readonly Cheetahs cht; readonly Gazelles gzl; readonly Guineafowl csr; readonly FiscalShrike srp; readonly Baobab bao; readonly Roller rks;
        readonly GroundSquirrels xrs; readonly Lioness lns; readonly Hyenas hyn; readonly Caracal krk; readonly Sengis sng; readonly Hamerkop hmk; readonly Queleas qla;
        readonly Kudu kdu;

        public WildDogs(LandShape land, Lands lands, Meerkats srk, Agamas agm, Elephants ele, Mongooses mng, Aardvark ory, NileMonitor vrn, Cheetahs cht, Gazelles gzl,
            Guineafowl csr, FiscalShrike srp, Baobab bao, Roller rks, GroundSquirrels xrs, Lioness lns, Hyenas hyn, Caracal krk, Sengis sng, Hamerkop hmk, Queleas qla,
            Kudu kdu, int seed = 540)
        {
            this.land = land; this.lands = lands; this.srk = srk; this.agm = agm; this.ele = ele; this.mng = mng; this.ory = ory; this.vrn = vrn; this.cht = cht; this.gzl = gzl;
            this.csr = csr; this.srp = srp; this.bao = bao; this.rks = rks; this.xrs = xrs; this.lns = lns; this.hyn = hyn; this.krk = krk; this.sng = sng; this.hmk = hmk;
            this.qla = qla; this.kdu = kdu;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < ND; k++) { BodyM[k] = new double[16]; HeadM[k] = new double[16]; TailM[k] = new double[16]; }
            for (int k = 0; k < ND * 4; k++) LegM[k] = new double[16];
        }

        static void Set(double[] e, double a0, double a1, double a2, double a4, double a5, double a6, double a8, double a9, double a10, double a12, double a13, double a14)
        {
            e[0] = a0; e[1] = a1; e[2] = a2; e[3] = 0; e[4] = a4; e[5] = a5; e[6] = a6; e[7] = 0; e[8] = a8; e[9] = a9; e[10] = a10; e[11] = 0; e[12] = a12; e[13] = a13; e[14] = a14; e[15] = 1;
        }

        // compose(position, the quaternion of Euler (0, ey, 0, 'YZX'), (s, s, s)) into e
        static void Compose(double[] e, double px, double py, double pz, double ey, double s)
        {
            double c1 = Math.Cos(0 / 2.0), c2 = Math.Cos(ey / 2), c3 = Math.Cos(0 / 2.0), s1 = Math.Sin(0 / 2.0), s2 = Math.Sin(ey / 2), s3 = Math.Sin(0 / 2.0);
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

        // m = w · translation (tx, ty, tz) · rotation about z by az [· scale (1, sy, 1) when legs]
        void Part(double[] m, double tx, double ty, double tz, double az, bool leg, double sy)
        {
            Array.Copy(w4, m, 16);
            Set(x4, 1, 0, 0, 0, 1, 0, 0, 0, 1, tx, ty, tz); Mul(m, x4);
            double c = Math.Cos(az), s = Math.Sin(az);
            Set(x4, c, s, 0, -s, c, 0, 0, 0, 1, 0, 0, 0); Mul(m, x4);
            if (leg) { Set(x4, 1, 0, 0, 0, sy, 0, 0, 0, 1, 0, 0, 0); Mul(m, x4); }
        }

        // eleOk(x, z) in lcnSite: clear of the elephants' route (by 4.1) and their lake (by 6.1)
        bool EleOk(double x, double z)
        {
            if (!ele.Init) return true;
            double[] a = ele.Hp, b = ele.Sp; double vx = b[0] - a[0], vz = b[1] - a[1], L2 = vx * vx + vz * vz;
            if (L2 == 0) L2 = 1;
            double u = Math.Max(0, Math.Min(1, ((x - a[0]) * vx + (z - a[1]) * vz) / L2));
            return TerraMath.JsHypot(x - a[0] - vx * u, z - a[1] - vz * u) >= RING + 3 && TerraMath.JsHypot(x - Elephants.LX, z - Elephants.LZ) >= 5 + RING;
        }

        static readonly int[] PASSES = { 2, 1, 0, -1 };
        static readonly double[] RR = { RING, .35 };

        // lcnSite(): false with no place («Нет луга для гиеновидных собак»)
        public bool Site()
        {
            Sites++;
            var Y4 = Why = new int[4];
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
            if (qla.Init) F.Add(new[] { qla.X, qla.Z });
            if (kdu.Init) { F.Add(new[] { kdu.X, kdu.Z }); F.Add(new[] { kdu.X, kdu.Z }); F.Add(new[] { kdu.R[0][0], kdu.R[0][1] }); }
            if (lns.Init) F.Add(new[] { lns.X, lns.Z });
            if (hyn.Init) F.Add(new[] { hyn.L[0], hyn.L[1] });
            if (krk.Init) F.Add(new[] { krk.Hx, krk.Hz });
            if (sng.Init) F.Add(new[] { sng.B[0].X, sng.B[0].Z });
            if (hmk.Init) F.Add(new[] { hmk.Tx, hmk.Tz });
            bool found = false; double bx = 0, bz = 0, bY = 0; int bPass = 0;
            foreach (int strict in PASSES)
            {
                double bs = 1e9;
                for (int c = 0; c < land.N; c++)
                {
                    if (land.Region[c] != 7) continue;
                    Y4[0]++;
                    int i = c % land.W, j = (c - i) / land.W; double x = i + .5, z = j + .5;
                    if (!srk.Good(x, z)) continue;
                    Y4[1]++;
                    if (strict == 2 && !kdu.Wide(x, z, RING + .8) || strict == 1 && (agm.Far(x, z) != 0 || !EleOk(x, z)) || strict == 0 && !EleOk(x, z) || Near(F, x, z, 2.2)
                        || kdu.Init && TerraMath.JsHypot(kdu.X - x, kdu.Z - z) < 4) continue;
                    Y4[2]++;
                    double y0 = land.Underfoot(x, z);
                    bool ok = true;
                    for (int q = 0; q < 24 && ok; q++)
                    {
                        double a = q * .2618;
                        foreach (var r in RR)
                        {
                            double px = x + Math.Cos(a) * r, pz = z + Math.Sin(a) * r;
                            if (!srk.Good(px, pz) || Math.Abs(land.Underfoot(px, pz) - y0) > .2) ok = false;
                        }
                    }
                    if (!ok) continue;
                    Y4[3]++;
                    double lv = 0;
                    for (int q = 0; q < 24; q++) { double a = q * .2618; lv += Math.Abs(land.Underfoot(x + Math.Cos(a) * RING, z + Math.Sin(a) * RING) - y0); }
                    double sc = lv + TerraMath.Hash(i * .57, j * .83) * .6;
                    if (sc < bs) { bs = sc; found = true; bx = x; bz = z; bY = y0; bPass = strict; }
                }
                if (found) break;
            }
            if (!found) { Init = false; D = new List<Dog>(); return false; }
            X = bx; Z = bz; Y = bY; Pass = bPass; A0 = TerraMath.Hash(X * .7, Z * 1.3) * 6.283;
            S = new double[ND][];
            for (int q = 0; q < ND; q++)
            {
                double a = A0 + q * 1.2566 + .3 * TerraMath.Hash(q, 2), r = q == 0 ? 0 : .3;
                S[q] = new[] { X + Math.Cos(a) * r, Z + Math.Sin(a) * r, a + 1.2 + TerraMath.Hash(q, 5) };
            }
            D = new List<Dog>();
            for (int q = 0; q < ND; q++)
                D.Add(new Dog { Q = q, X = S[q][0], Z = S[q][1], H = S[q][2], St = Doing.Lie, T = 0, Tx = S[q][0], Tz = S[q][1], Ang = 0, Run = 0, Lie = 1, Hd = -.5, Tail = 0, Wph = q * 1.3 });
            St = Pack.Rest; T = 14 + Rand() * 6; Init = true;
            return true;
        }

        static bool Near(List<double[]> F, double x, double z, double r)
        {
            foreach (var p in F) if (TerraMath.JsHypot(p[0] - x, p[1] - z) < r) return true;
            return false;
        }

        public bool Ok() => Init && lands.LandOpen(7) && CamDist() < 34 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 16;   // lcnOk

        // lcnRally() (G.lcnRally): false with no dogs («Нет гиеновидных собак») or when they are already up («Стая уже на ногах»)
        public bool Rally()
        {
            if (!Init) return false;
            if (St != Pack.Rest) return false;
            St = Pack.Up; U = 0; Rallies++;
            foreach (var g in D) { g.St = Doing.Up; g.T = g.Q * .12; }
            return true;
        }

        // lcnTurn(D, h, r, d)
        static void Turn(Dog g, double h, double r, double d)
        {
            double dh = h - g.H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); g.H += dh * Math.Min(1, d * r);
        }

        // lcnWalk(D, tx, tz, sp, d): true on arrival (within .025)
        static bool Walk(Dog g, double tx, double tz, double sp, double d)
        {
            double dx = tx - g.X, dz = tz - g.Z, L = TerraMath.JsHypot(dx, dz);
            if (L < .025) return true;
            Turn(g, Math.Atan2(dz, dx), 9, d);
            double v = Math.Min(L, sp * d); g.X += dx / L * v; g.Z += dz / L * v; g.Wph += v * (sp > .8 ? 30 : 42);
            return false;
        }

        void Hide() { Shown = false; NBody = NLeg = 0; }
        Berths room;                                // step U1003: at the greeting they jostle, but not through one another

        static readonly double[][] LEGS = { new[] { .08, .03, 0, 1 }, new[] { .08, -.03, Math.PI, 1 }, new[] { -.08, .03, Math.PI, -1 }, new[] { -.08, -.03, 0, -1 } };

        // updateLcn540(dt, t)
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
                Tt += d; U += d;
                if (St == Pack.Rest && (T -= d) <= 0) Rally();
                if (St == Pack.Up && U >= 1.2)
                {
                    St = Pack.Greet; U = 0;
                    foreach (var g in D) { g.St = Doing.Greet; g.T = 0; }
                    if (!Said && near && K > .5)
                    {
                        Said = true;
                        if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
                    }
                }
                if (St == Pack.Greet)
                {
                    bool tick = Math.Floor((U - d) / .45) < Math.Floor(U / .45);
                    if (near && tick) { Tw++; Tone?.Invoke(1700 + Rand() * 500, .05, .018, "sine", 300, 0); }
                    else if (tick) Tw++;
                    if (U >= 4)
                    {
                        St = Pack.Run; U = 0; double ent = A0;
                        foreach (var g in D) { g.St = Doing.ToRing; g.Ang = ent - g.Q * .3 / RING; g.Run = 0; }
                    }
                }
                if (St == Pack.Run && D.TrueForAll(g => g.St == Doing.Home || g.St == Doing.Lie)) St = Pack.Back;
                if (St == Pack.Back && D.TrueForAll(g => g.St == Doing.Lie)) { St = Pack.Rest; T = 18 + Rand() * 8; }
                foreach (var g in D)
                {
                    double hd = -.5, tail = 0, lie = 0;
                    if (g.St == Doing.Lie) { lie = 1; hd = -.45 + .05 * Math.Sin(Tt * .7 + g.Q); Turn(g, S[g.Q][2], 2, d); }
                    else if (g.St == Doing.Up) { g.T -= d; lie = g.T > 0 ? 1 : 0; hd = .1; }
                    else if (g.St == Doing.Greet)
                    {
                        hd = -.25; tail = -1.9 + .3 * Math.Sin(Tt * 12 + g.Q); g.T -= d;
                        if (g.T <= 0)
                        {
                            double a = Rand() * 6.283, r = .1 + Rand() * .32;
                            g.Tx = X + Math.Cos(a) * r; g.Tz = Z + Math.Sin(a) * r; g.T = .6 + Rand() * .6;
                        }
                        Walk(g, g.Tx, g.Tz, .5, d);
                    }
                    else if (g.St == Doing.ToRing)
                    {
                        hd = 0; tail = -1.4;
                        double tx = X + Math.Cos(g.Ang) * RING, tz = Z + Math.Sin(g.Ang) * RING;
                        if (Walk(g, tx, tz, 1.2, d)) g.St = Doing.Lap;
                    }
                    else if (g.St == Doing.Lap)
                    {
                        hd = 0; tail = -1.4;
                        double w = 1.2 / RING * d; g.Ang += w; g.Run += w;
                        double tx = X + Math.Cos(g.Ang) * RING, tz = Z + Math.Sin(g.Ang) * RING;
                        g.X = tx; g.Z = tz; g.Wph += 1.2 * d * 30; Turn(g, g.Ang + Math.PI / 2, 12, d);
                        if (g.Run >= 6.283) { g.St = Doing.Home; Laps++; }
                    }
                    else
                    {
                        hd = -.2; tail = -.6; var p = S[g.Q];
                        if (Walk(g, p[0], p[1], .35, d)) g.St = Doing.Lie;
                    }
                    g.Hd += (hd - g.Hd) * Math.Min(1, d * 5); g.Tail += (tail - g.Tail) * Math.Min(1, d * 6); g.Lie += (lie - g.Lie) * Math.Min(1, d * 4);
                    if (!srk.Good(g.X, g.Z)) Off++;
                }
            }
            int n = 0, nl = 0; bool low = Handwork.On(land); room ??= new Berths(land, ND, .35, .11) { Seen = true };      // low: at rest they lie on the ground, and the head has room between the paws
            foreach (var g in D)
            {
                double s = SIZE * K; bool mv = g.St == Doing.Greet || g.St == Doing.ToRing || g.St == Doing.Lap || g.St == Doing.Home, fast = g.St == Doing.Lap || g.St == Doing.ToRing;
                double sw = mv ? (fast ? .75 : .4) * Math.Sin(g.Wph) : 0, L = g.Lie;
                double gx = g.X, gz = g.Z; room.At(n, ref gx, ref gz, Math.PI / 2 - g.H, true, mv);
                Compose(w4, gx, land.Underfoot(gx, gz) - (low ? .127 : .105) * L * s + (fast ? .012 * Math.Abs(Math.Sin(g.Wph)) * s : 0), gz, -g.H, s); Array.Copy(w4, BodyM[n], 16);
                Part(HeadM[n], .13, .22 - (low ? .006 : .03) * L, 0, g.Hd, false, 1);
                Part(TailM[n], -.11, .19, 0, g.Tail - .25 * L, false, 1);
                foreach (var lg in LEGS)
                {
                    double a = sw * Math.Cos(lg[2]) * (1 - L) + L * (lg[3] > 0 ? 1.45 : 1.3);
                    Part(LegM[nl++], lg[0], .16, lg[1] * (low && lg[3] > 0 ? 1 + .45 * L : 1), a, true, .16 * (1 - .4 * L * (lg[3] > 0 ? 0 : 1)));
                }
                n++;
            }
            NBody = n; NLeg = nl; room.Part(d);
            Shown = true;
        }
    }
}
