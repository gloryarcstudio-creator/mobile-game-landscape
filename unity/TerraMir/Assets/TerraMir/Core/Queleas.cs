// A flock of red-billed queleas on the warm land (step U412), the prototype's updateQla536 (QLA, qlaSite, qlaCome, qlaGround): every 8
// s while the flock is away and unset or its centre stopped being open ground, a warm-land cell centre on open ground (the meerkats')
// away from the other warm-land scenes (the agamas'; dropped in a second pass), 1.8 from the mongoose mound, the aardvark, the
// monitor, the cheetahs' rock, the gazelles, the guineafowl, the shrike, the baobab, the roller, the ground squirrels, the lioness, the
// hyenas' lurk spot, the caracal's hide, the sengis' home and the hamerkop's tree, with a feeding strip 2.4 long and 1 wide along one
// of 8 headings (at least 80 % of its .2 grid open, within .25 of the centre's height and 1.2 from those places); the largest share
// (less a hash) wins. 48 birds. Every 35–55 s (or Come()) the flock flies in from 9 away at 2.2 up (4 s), swirls over the strip (3
// s), drops onto its back end (1.5 s) and feeds 10–14 s as a rolling carpet: the front moves .09 a second and any bird more than 1
// behind it flies over (.6 s) to just ahead of it; then all lift (1 s) and fly off (4 s). Shown when the view is within 34 and 16 of
// the centre; fades. The chronicle and a message on the first rolling feed near. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Queleas
    {
        public const string CHRON = "qla536";       // «На Тёплой земле на луг опустилась туча ткачиков-квелеа: птички с задних рядов то и дело перелетали вперёд, и вся стая катилась по траве, как живой ковёр»
        public const string SEEN_T = "Стая катится по лугу!";
        public const double SIZE = 1.5;             // QLA_S
        public const int NB = 48;                   // QLA_N
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.qlaHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public enum Doing { Away, In, Swirl, Down, Feed, Up, Out }
        public enum Bird { Air, Feed, Hop }
        // a quelea: its number, its place in the cloud, where it is, its heading, its place on the strip (along, across), what it does,
        // its hop's clock, the wings' clock, where its flight started, where its hop lands
        public sealed class Quelea { public int Q; public double Ox, Oy, Oz, X, Y, Z, H, U, V, Hop, Fl, U1, V1; public Bird St; public double[] F0; }

        // QLA
        public double K, Chk, X, Z, Y, H, T = 6, U, Front, Cx, Cy, Cz, Dur, MaxBehind, MinUp = 9, Tt;
        public double[] From = { 0, 0 }, To = { 0, 0 }, C0 = { 0, 0 };
        public int Sites, Visits, Leaps;
        public bool Init, Said;
        public Doing St = Doing.Away;
        public List<Quelea> B = new List<Quelea>();
        public int[] Why;                           // QLA.why: warm-land cells, open, far, strips (null until searched)
        // drawn while Shown: the birds at BodyM and their wings at WingM (two each, the second mirrored; the three.js matrices, 16
        // numbers column by column)
        public bool Shown;
        public int NBody, NWing;
        public readonly double[][] BodyM = new double[NB][], WingM = new double[NB * 2][];
        readonly double[] m = new double[16], x4 = new double[16], w4 = new double[16], t4 = new double[16], g3 = new double[3];
        readonly LandShape land; readonly Lands lands; readonly Meerkats srk; readonly Agamas agm; readonly Mongooses mng; readonly Aardvark ory; readonly NileMonitor vrn;
        readonly Cheetahs cht; readonly Gazelles gzl; readonly Guineafowl csr; readonly FiscalShrike srp; readonly Baobab bao; readonly Roller rks; readonly GroundSquirrels xrs;
        readonly Lioness lns; readonly Hyenas hyn; readonly Caracal krk; readonly Sengis sng; readonly Hamerkop hmk;

        public Queleas(LandShape land, Lands lands, Meerkats srk, Agamas agm, Mongooses mng, Aardvark ory, NileMonitor vrn, Cheetahs cht, Gazelles gzl, Guineafowl csr,
            FiscalShrike srp, Baobab bao, Roller rks, GroundSquirrels xrs, Lioness lns, Hyenas hyn, Caracal krk, Sengis sng, Hamerkop hmk, int seed = 536)
        {
            this.land = land; this.lands = lands; this.srk = srk; this.agm = agm; this.mng = mng; this.ory = ory; this.vrn = vrn; this.cht = cht; this.gzl = gzl; this.csr = csr;
            this.srp = srp; this.bao = bao; this.rks = rks; this.xrs = xrs; this.lns = lns; this.hyn = hyn; this.krk = krk; this.sng = sng; this.hmk = hmk;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < NB; k++) BodyM[k] = new double[16];
            for (int k = 0; k < NB * 2; k++) WingM[k] = new double[16];
        }

        // three.js's Matrix4.multiply (a = a · b), column by column
        void Mul(double[] a, double[] b)
        {
            var c = t4; Array.Copy(a, c, 16);
            for (int j = 0; j < 4; j++)
                for (int r = 0; r < 4; r++)
                    a[j * 4 + r] = c[r] * b[j * 4] + c[4 + r] * b[j * 4 + 1] + c[8 + r] * b[j * 4 + 2] + c[12 + r] * b[j * 4 + 3];
        }

        static void Set(double[] e, double a0, double a1, double a2, double a4, double a5, double a6, double a8, double a9, double a10, double a12, double a13, double a14)
        {
            e[0] = a0; e[1] = a1; e[2] = a2; e[3] = 0; e[4] = a4; e[5] = a5; e[6] = a6; e[7] = 0; e[8] = a8; e[9] = a9; e[10] = a10; e[11] = 0; e[12] = a12; e[13] = a13; e[14] = a14; e[15] = 1;
        }

        // compose(position, the quaternion of Euler (0, ey, 0, 'YZX'), (s, s, s)) into m
        void Compose(double px, double py, double pz, double ey, double s)
        {
            double c1 = Math.Cos(0 / 2.0), c2 = Math.Cos(ey / 2), c3 = Math.Cos(0 / 2.0), s1 = Math.Sin(0 / 2.0), s2 = Math.Sin(ey / 2), s3 = Math.Sin(0 / 2.0);
            double qx = s1 * c2 * c3 + c1 * s2 * s3, qy = c1 * s2 * c3 + s1 * c2 * s3, qz = c1 * c2 * s3 - s1 * s2 * c3, qw = c1 * c2 * c3 - s1 * s2 * s3;
            double x2 = qx + qx, y2 = qy + qy, z2 = qz + qz, xx = qx * x2, xy = qx * y2, xz = qx * z2, yy = qy * y2, yz = qy * z2, zz = qz * z2, wx = qw * x2, wy = qw * y2, wz = qw * z2;
            Set(m, (1 - (yy + zz)) * s, (xy + wz) * s, (xz - wy) * s, (xy - wz) * s, (1 - (xx + zz)) * s, (yz + wx) * s, (xz + wy) * s, (yz - wx) * s, (1 - (xx + yy)) * s, px, py, pz);
        }

        static readonly bool[] PASSES = { true, false };
        const int STRIP = 78;               // so many points has a strip

        // qlaSite(): false with no place («Нет луга для ткачиков-квелеа»)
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
            if (lns.Init) F.Add(new[] { lns.X, lns.Z });
            if (hyn.Init) F.Add(new[] { hyn.L[0], hyn.L[1] });
            if (krk.Init) F.Add(new[] { krk.Hx, krk.Hz });
            if (sng.Init) F.Add(new[] { sng.B[0].X, sng.B[0].Z });
            if (hmk.Init) F.Add(new[] { hmk.Tx, hmk.Tz });
            bool found = false, page = !Handwork.On(land); double bx = 0, bz = 0, bh = 0, by = 0;
            foreach (var strict in PASSES)
            {
                double bs = 1e9;
                for (int c = 0; c < land.N; c++)
                {
                    if (land.Region[c] != 7) continue;
                    Y4[0]++;
                    int i = c % land.W, j = (c - i) / land.W; double x = i + .5, z = j + .5;
                    if (!srk.Good(x, z)) continue;
                    Y4[1]++;
                    if (strict && agm.Far(x, z) != 0 || Near(F, x, z, 1.8)) continue;
                    Y4[2]++;
                    double y0 = land.Underfoot(x, z);
                    for (int q = 0; q < 8; q++)
                    {
                        // step U1083: a strip that could not be the best if all of it were good, or that has lost too many of its points, is not looked at any further; the page counts them all (Why)
                        double luck = TerraMath.Hash(i * .61 + q, j * .47) * .3; if (!page && luck - 1 >= bs) continue;
                        double h = q * .7854, ux = Math.Cos(h), uz = Math.Sin(h); int n = 0, g = 0;
                        for (double a = -1.2; a <= 1.21 && n - g < STRIP * .2 + 1; a += .2)
                            for (double b = -.5; b <= .51; b += .2)
                            {
                                double px = x + ux * a - uz * b, pz = z + uz * a + ux * b; n++;
                                if (srk.Good(px, pz, y0, .25) && !Near(F, px, pz, 1.2)) g++;
                            }
                        if (g < n * .8) continue;
                        Y4[3]++;
                        double sc = -(double)g / n + luck;
                        if (sc < bs) { bs = sc; found = true; bx = x; bz = z; bh = h; by = y0; }
                    }
                }
                if (found) break;
            }
            if (!found) { Init = false; return false; }
            X = bx; Z = bz; H = bh; Y = by; St = Doing.Away; T = 5 + Rand() * 4;
            B = new List<Quelea>();
            for (int q = 0; q < NB; q++)
                B.Add(new Quelea { Q = q, Ox = (TerraMath.Hash(q * 1.3, 2.1) - .5) * 1.4, Oy = (TerraMath.Hash(q * 2.7, .3) - .5) * .5, Oz = (TerraMath.Hash(q * .7, 5.3) - .5) * 1.4,
                    X = 0, Y = 0, Z = 0, H = 0, U = 0, V = (TerraMath.Hash(q * 3.3, 1.7) - .5) * .9, St = Bird.Air, Hop = 0, Fl = TerraMath.Hash(q, 9) * 6, F0 = null });
            Init = true;
            return true;
        }

        static bool Near(List<double[]> F, double x, double z, double r)
        {
            foreach (var p in F) if (TerraMath.JsHypot(p[0] - x, p[1] - z) < r) return true;
            return false;
        }

        public bool Ok() => Init && lands.LandOpen(7) && CamDist() < 34 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 16;   // qlaOk

        // qlaCome() (G.qlaCome): false with no flock («Нет ткачиков-квелеа») or when it is already here («Стая уже здесь»)
        public bool Come()
        {
            if (!Init) return false;
            if (St != Doing.Away) return false;
            St = Doing.In; U = 0; Visits++;
            double a = H + Math.PI + (Rand() - .5) * 1.2;
            From = new[] { X + Math.Cos(a) * 9, Z + Math.Sin(a) * 9 };
            return true;
        }

        // qlaGround(u, v): the strip's point u along and v across [x, y, z]
        public double[] Ground(double u, double v) => (double[])GroundAt(u, v).Clone();

        double[] GroundAt(double u, double v)   // into g3, reused
        {
            double ux = Math.Cos(H), uz = Math.Sin(H), x = X + ux * u - uz * v, z = Z + uz * u + ux * v;
            g3[0] = x; g3[1] = land.Underfoot(x, z); g3[2] = z; return g3;
        }

        void Hide() { Shown = false; NBody = NWing = 0; }

        // the flock drifting as a cloud round (cx, cy, cz)
        void Cloud(double cx, double cy, double cz, double sp, double spin, double d)
        {
            foreach (var b in B)
            {
                double a = Tt * spin + b.Q, ox = b.Ox * Math.Cos(a * .3) - b.Oz * Math.Sin(a * .3) * .4, oz = b.Oz * Math.Cos(a * .3) + b.Ox * Math.Sin(a * .3) * .4;
                double tx = cx + ox * sp, ty = cy + b.Oy * sp + .08 * Math.Sin(Tt * 2 + b.Q), tz = cz + oz * sp, dx = tx - b.X, dz = tz - b.Z;
                b.X += dx * Math.Min(1, d * 3); b.Y += (ty - b.Y) * Math.Min(1, d * 3); b.Z += dz * Math.Min(1, d * 3);
                if (TerraMath.JsHypot(dx, dz) > .01) b.H = Math.Atan2(dz, dx);
                b.St = Bird.Air;
            }
        }

        // updateQla536(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(7)) { if (Init) { Init = false; K = 0; } Hide(); return; }
            if ((Chk -= d) <= 0)
            {
                Chk = 8;
                if (St == Doing.Away && (!Init || !srk.Good(X, Z))) Site();
            }
            bool on = Ok(); K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!Init) { Hide(); return; }
            double S = SIZE * K, ux = Math.Cos(H), uz = Math.Sin(H);
            bool near = CamDist() < 26 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 12;
            if (!Hold)
            {
                Tt += d;
                if (St == Doing.Away)
                {
                    if ((T -= d) <= 0) { T = 35 + Rand() * 20; Come(); }
                }
                else if (St == Doing.In)
                {
                    U += d; double f = Math.Min(1, U / 4), e = f * f * (3 - 2 * f);
                    Cx = From[0] + (X - From[0]) * e; Cz = From[1] + (Z - From[1]) * e; Cy = Y + 2.2 - 1.2 * e;
                    if (U < d * 1.5) foreach (var b in B) { b.X = Cx + b.Ox; b.Y = Cy + b.Oy; b.Z = Cz + b.Oz; }
                    Cloud(Cx, Cy, Cz, 1, .8, d);
                    if (U >= 4) { St = Doing.Swirl; U = 0; }
                }
                else if (St == Doing.Swirl)
                {
                    U += d; double a = U * 1.6;
                    Cx = X + Math.Cos(a) * .6; Cz = Z + Math.Sin(a) * .6; Cy = Y + 1 - .2 * U / 3;
                    Cloud(Cx, Cy, Cz, .9, 2.2, d);
                    if (U >= 3)
                    {
                        St = Doing.Down; U = 0; Front = -.2;
                        // a stable sort by ox
                        var o = new List<Quelea>(B); int[] ord = new int[o.Count];
                        for (int k = 0; k < ord.Length; k++) ord[k] = k;
                        Array.Sort(ord, (p, r) => { int c = o[p].Ox.CompareTo(o[r].Ox); return c != 0 ? c : p.CompareTo(r); });
                        for (int k = 0; k < ord.Length; k++) { var b = o[ord[k]]; b.U = -1.2 + ((double)k / NB) * 1; b.F0 = new[] { b.X, b.Y, b.Z }; }
                    }
                }
                else if (St == Doing.Down)
                {
                    U += d; double f = Math.Min(1, U / 1.5);
                    foreach (var b in B)
                    {
                        var G = GroundAt(b.U, b.V);
                        b.X = b.F0[0] + (G[0] - b.F0[0]) * f; b.Z = b.F0[2] + (G[2] - b.F0[2]) * f; b.Y = b.F0[1] + (G[1] - b.F0[1]) * f + .3 * Math.Sin(Math.PI * f) * (1 - f);
                        b.H = H; b.St = f < 1 ? Bird.Air : Bird.Feed;
                    }
                    if (U >= 1.5) { St = Doing.Feed; U = 0; Dur = 10 + Rand() * 4; }
                }
                else if (St == Doing.Feed)
                {
                    U += d; Front = Math.Min(1.2, Front + .09 * d); int lp = 0;
                    foreach (var b in B)
                    {
                        if (b.St == Bird.Feed)
                        {
                            if (b.U < Front - 1)
                            {
                                b.St = Bird.Hop; b.Hop = 0; b.F0 = new[] { b.U, b.V };
                                b.U1 = Front + .05 + Rand() * .12; b.V1 = Math.Max(-.48, Math.Min(.48, b.V + (Rand() - .5) * .2));
                                Leaps++; lp++;
                            }
                            else
                            {
                                var G = GroundAt(b.U, b.V);
                                b.X = G[0]; b.Y = G[1] + .005 * Math.Abs(Math.Sin(Tt * 9 + b.Q)); b.Z = G[2]; b.H = H + .4 * Math.Sin(Tt * 1.3 + b.Q);
                            }
                        }
                        if (b.St == Bird.Hop)
                        {
                            b.Hop += d / .6; double f = Math.Min(1, b.Hop);
                            b.U = b.F0[0] + (b.U1 - b.F0[0]) * f; b.V = b.F0[1] + (b.V1 - b.F0[1]) * f;
                            var G = GroundAt(b.U, b.V); b.X = G[0]; b.Z = G[2]; b.Y = G[1] + .35 * Math.Sin(Math.PI * f); b.H = H;
                            if (f >= 1) b.St = Bird.Feed;
                        }
                        MaxBehind = Math.Max(MaxBehind, b.St == Bird.Feed ? Front - b.U : 0);
                    }
                    if (lp > 0 && !Said && near && U > 2)
                    {
                        Said = true;
                        if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
                    }
                    if (U >= Dur || Front >= 1.2) { St = Doing.Up; U = 0; foreach (var b in B) b.F0 = new[] { b.X, b.Y, b.Z }; }
                }
                else if (St == Doing.Up)
                {
                    U += d; double f = Math.Min(1, U);
                    Cx = X + ux * .8; Cz = Z + uz * .8; Cy = Y + 1.2;
                    foreach (var b in B)
                    {
                        b.X = b.F0[0] + (Cx + b.Ox * .8 - b.F0[0]) * f * f; b.Y = b.F0[1] + (Cy + b.Oy - b.F0[1]) * f; b.Z = b.F0[2] + (Cz + b.Oz * .8 - b.F0[2]) * f * f;
                        b.St = Bird.Air;
                    }
                    if (U >= 1) { St = Doing.Out; U = 0; To = new[] { X + ux * 9, Z + uz * 9 }; C0 = new[] { Cx, Cz }; }
                }
                else
                {
                    U += d; double f = Math.Min(1, U / 4);
                    Cx = C0[0] + (To[0] - C0[0]) * f; Cz = C0[1] + (To[1] - C0[1]) * f; Cy = Y + 1.2 + 1.2 * f;
                    Cloud(Cx, Cy, Cz, 1, .8, d);
                    if (U >= 4) St = Doing.Away;
                }
                foreach (var b in B)
                {
                    b.Fl += d * (b.St == Bird.Feed ? 0 : 22);
                    if (b.St == Bird.Feed) MinUp = Math.Min(MinUp, b.Y - land.Underfoot(b.X, b.Z));
                }
            }
            if (!(K > 0) || St == Doing.Away) { Hide(); return; }
            int n = 0, nw = 0;
            double fade = St == Doing.In ? Math.Min(1, U / 1) : St == Doing.Out ? Math.Max(0, 1 - (U - 3)) : 1, sz = S * fade;
            foreach (var b in B)
            {
                Compose(b.X, b.Y + (b.St == Bird.Feed ? .01 * S : 0), b.Z, -b.H, sz); Array.Copy(m, BodyM[n++], 16);
                double w = b.St == Bird.Feed ? -1.35 : .9 * Math.Sin(b.Fl);
                for (int sd = 1; sd >= -1; sd -= 2)
                {
                    var wm = WingM[nw++]; Array.Copy(m, wm, 16);
                    Set(x4, 1, 0, 0, 0, 1, 0, 0, 0, 1, -.002, .006, .006 * sd); Mul(wm, x4);
                    double ang = sd > 0 ? -w : w, c = Math.Cos(ang), s = Math.Sin(ang);
                    Set(x4, 1, 0, 0, 0, c, s, 0, -s, c, 0, 0, 0); Mul(wm, x4);
                    if (sd < 0) { Set(w4, 1, 0, 0, 0, 1, 0, 0, 0, -1, 0, 0, 0); Mul(wm, w4); }   // makeScale(1, 1, -1)
                }
            }
            NBody = n; NWing = nw;
            Shown = true;
        }
    }
}
