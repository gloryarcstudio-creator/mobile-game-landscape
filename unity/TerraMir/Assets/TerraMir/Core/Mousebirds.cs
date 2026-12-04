// Speckled mousebirds on three warm-land bushes (step U400), the prototype's updateMsb524 (MSB, msbSlot, msbSite, msbOk, msbFly):
// every 8 s while they sit and are unset, a bush went or the shrike came within 2 of one of their bushes, the bushes of the warm
// land (open, step 2 or up, as the shrike's) that keep the pangolin's distances (pglFar; the prototype's agmFar test never fails,
// as it returns true or a word) and 2.5 from the mongoose mound, the aardvark burrow, the lioness, the monitor, the cheetahs' rock,
// the gazelles, the guineafowl, the shrike, the baobab, the hyenas' lurk spot and the caracal's hide; a trio is a bush with two
// others 1.2–3.5 from it and 1.2–4.5 from each other; the lowest hash less .3 for each such neighbour (up to 4) wins. Five birds sit
// huddled in a row across the bush top (slots .05 apart), tails hanging; every 2–4.5 s two neighbours swap places with a little
// hop. Every 8–14 s (or on Fly()) they fly in single file (.3 s apart, in a shuffled order) to one of the other two bushes: whirring
// wings, then a glide, an arc .12 + .08 × the distance high, 1.6 a second. Shown when the view is within 30 and 14 of the flock's
// bush; fades. The chronicle and a message on the first flight seen near. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Mousebirds
    {
        public const string CHRON = "msb524";       // «На Тёплой земле стайка птиц-мышей цепочкой перелетела с куста на куст»
        public const string SEEN_T = "Птицы-мыши!";
        public const double SIZE = 1.6;             // MSB_S
        public const int NB = 5;
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.msbHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public enum Doing { Sit, Wait, Fly }
        public sealed class Bush { public int C; public double X, Z, Sb, A0; public double[] Top; }
        public sealed class Bird { public int Q, B, Slot; public double X, Y, Z, H, Pitch = .6, Fl, Hop, U, Dur = 1, Wait; public Doing St; public double[] Fr, To; }

        // MSB
        public double K, Chk, X, Z, T = 8, Sw = 3, MaxAlt, Tt;
        public int Sites, Cur, Nx, Flights, Landed, Swaps;
        public bool Init, Said, Flying;             // Flying: MSB.st is 'fly'
        public List<Bush> B = new List<Bush>();
        public List<Bird> A = new List<Bird>();
        public readonly int[] Why = new int[3];     // MSB.why: bushes, far from the others, trios
        // drawn while Shown: NBird bodies at BodyM and their tails at TailM, the NWing wings at WingM (the three.js matrices, 16
        // numbers column by column)
        public bool Shown;
        public int NBird, NWing;
        public readonly double[][] BodyM = new double[NB][], TailM = new double[NB][], WingM = new double[NB * 2][];
        readonly double[] m = new double[16], x4 = new double[16], body = new double[16];
        readonly LandShape land; readonly Lands lands; readonly Pangolin pgl; readonly Mongooses mng; readonly Aardvark ory; readonly Lioness lns;
        readonly NileMonitor vrn; readonly Cheetahs cht; readonly Gazelles gzl; readonly Guineafowl csr; readonly FiscalShrike srp; readonly Baobab bao;
        readonly Hyenas hyn; readonly Caracal krk;

        public Mousebirds(LandShape land, Lands lands, Pangolin pgl, Mongooses mng, Aardvark ory, Lioness lns, NileMonitor vrn, Cheetahs cht, Gazelles gzl,
            Guineafowl csr, FiscalShrike srp, Baobab bao, Hyenas hyn, Caracal krk, int seed = 524)
        {
            this.land = land; this.lands = lands; this.pgl = pgl; this.mng = mng; this.ory = ory; this.lns = lns; this.vrn = vrn; this.cht = cht; this.gzl = gzl;
            this.csr = csr; this.srp = srp; this.bao = bao; this.hyn = hyn; this.krk = krk;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < NB; k++) { BodyM[k] = new double[16]; TailM[k] = new double[16]; }
            for (int k = 0; k < NB * 2; k++) WingM[k] = new double[16];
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

        // msbSlot(b, q): the place [x, y, z, heading] of slot q on bush b
        public double[] Slot(int b, int q)
        {
            var o = B[b]; double off = (q - 2) * .05 * o.Sb, dx = Math.Cos(o.A0), dz = Math.Sin(o.A0);
            return new[] { o.Top[0] + dx * off, o.Top[1] - .016 * Math.Abs(q - 2) * o.Sb, o.Top[2] + dz * off, o.A0 + Math.PI / 2 };
        }

        sealed class Spot { public int C; public double X, Z; }

        // msbSite(): false with no bushes («Нет кустов для птиц-мышей»)
        public bool Site()
        {
            Sites++;
            Array.Clear(Why, 0, Why.Length);
            var F = new List<double[]>();
            if (mng.Init) F.Add(new[] { mng.X, mng.Z });
            if (ory.Init) F.Add(new[] { ory.X, ory.Z });
            if (lns.Init) F.Add(new[] { lns.X, lns.Z });
            if (vrn.Init) F.Add(new[] { vrn.X, vrn.Z });
            if (cht.Init) F.Add(new[] { cht.X, cht.Z });
            if (gzl.Init) F.Add(new[] { gzl.X, gzl.Z });
            if (csr.Init) F.Add(new[] { csr.X, csr.Z });
            if (srp.Init) F.Add(new[] { srp.X, srp.Z });
            if (bao.Init) F.Add(new[] { bao.X, bao.Z });
            if (hyn.Init) F.Add(hyn.L);
            if (krk.Init) F.Add(new[] { krk.Hx, krk.Hz });
            var C = new List<Spot>();
            for (int c = 0; c < land.N; c++)
            {
                if (land.Region[c] != 7 || !srp.BushOk(c)) continue;
                Why[0]++;
                int i = c % land.W, j = c / land.W; double x = i + .5, z = j + .5;
                if (!pgl.Far(x, z)) continue;   // !agmFar(x, z) is never true: agmFar gives true or a word
                bool near = false;
                foreach (var p in F) if (TerraMath.JsHypot(p[0] - x, p[1] - z) < 2.5) { near = true; break; }
                if (near) continue;
                Why[1]++;
                C.Add(new Spot { C = c, X = x, Z = z });
            }
            Spot[] best = null; double bs = 1e9;
            foreach (var a in C)
            {
                var nb = new List<Spot>();
                foreach (var b in C)
                {
                    if (b == a) continue;
                    double dd = TerraMath.JsHypot(b.X - a.X, b.Z - a.Z);
                    if (dd >= 1.2 && dd <= 3.5) nb.Add(b);
                }
                if (nb.Count < 2) continue;
                Spot p0 = null, p1 = null;
                for (int p = 0; p < nb.Count && p0 == null; p++)
                    for (int q = p + 1; q < nb.Count; q++)
                    {
                        double dd = TerraMath.JsHypot(nb[p].X - nb[q].X, nb[p].Z - nb[q].Z);
                        if (dd >= 1.2 && dd <= 4.5) { p0 = nb[p]; p1 = nb[q]; break; }
                    }
                if (p0 == null) continue;
                Why[2]++;
                double sc = TerraMath.Hash(a.X * .71, a.Z * .37) * 4 - Math.Min(4, nb.Count) * .3;
                if (sc < bs) { bs = sc; best = new[] { a, p0, p1 }; }
            }
            if (best == null) { Init = false; A = new List<Bird>(); return false; }
            B = new List<Bush>();
            foreach (var b in best)
            {
                var t = srp.BushTop(b.C); double sb = Math.Max(.8, (t[1] - land.CurY[b.C]) / .3);
                B.Add(new Bush { C = b.C, X = b.X, Z = b.Z, Top = new[] { t[0], t[1] + .02, t[2] }, Sb = sb, A0 = TerraMath.Hash(b.Z * 1.3, b.X * .7) * 3.1416 });
            }
            X = B[0].X; Z = B[0].Z; Cur = 0; Flying = false; T = 6 + Rand() * 4; Sw = 2 + Rand() * 2;
            A = new List<Bird>();
            for (int q = 0; q < NB; q++)
            {
                var p = Slot(0, q);
                A.Add(new Bird { Q = q, B = 0, Slot = q, X = p[0], Y = p[1], Z = p[2], H = p[3], Pitch = .6, St = Doing.Sit, Dur = 1 });
            }
            Init = true;
            return true;
        }

        public bool Ok()   // msbOk
        {
            if (!Init || !lands.LandOpen(7) || CamDist() >= 30) return false;
            var o = B[Cur];
            return TerraMath.JsHypot(o.X - CamX(), o.Z - CamZ()) < 14;
        }

        // msbFly() (G.msbFly): false with no birds («Нет птиц-мышей») or already flying («Уже летят»)
        public bool Fly()
        {
            if (!Init) return false;
            if (Flying) return false;
            Nx = (Cur + (Rand() < .5 ? 1 : 2)) % 3; Flying = true;
            var ord = new List<Bird>(A);
            TerraMath.CoinSort(ord, Rand);
            for (int k = 0; k < ord.Count; k++) { ord[k].St = Doing.Wait; ord[k].Wait = .05 + k * .3; }
            return true;
        }

        void Hide() { Shown = false; NBird = NWing = 0; }

        bool BushGone() { foreach (var o in B) if (!srp.BushOk(o.C)) return true; return false; }
        bool ShrikeNear() { foreach (var o in B) if (TerraMath.JsHypot(o.X - srp.X, o.Z - srp.Z) < 2) return true; return false; }

        // updateMsb524(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(7)) { if (Init) { Init = false; K = 0; } Hide(); return; }
            if ((Chk -= d) <= 0) { Chk = 8; if (!Flying && (!Init || BushGone() || srp.Init && ShrikeNear())) Site(); }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Hide(); return; }
            double S = SIZE * K;
            if (!Hold)
            {
                Tt += d;
                if (!Flying)
                {
                    if ((Sw -= d) <= 0)
                    {
                        Sw = 2 + Rand() * 2.5; int q = (int)Math.Floor(Rand() * 4);
                        var a = A.Find(o => o.Slot == q); var b = A.Find(o => o.Slot == q + 1);
                        if (a != null && b != null) { a.Slot = q + 1; b.Slot = q; Swaps++; }
                    }
                    if ((T -= d) <= 0) Fly();
                }
                foreach (var o in A)
                {
                    if (o.St == Doing.Sit)
                    {
                        var p = Slot(o.B, o.Slot); double dx = p[0] - o.X, dy = p[1] - o.Y, dz = p[2] - o.Z, L = TerraMath.JsHypot(dx, dy, dz);
                        if (L > .002) { double v = Math.Min(L, .3 * d); o.X += dx / L * v; o.Y += dy / L * v; o.Z += dz / L * v; o.Hop = Math.Min(1, L / .04); }
                        else o.Hop = 0;
                        double dh = p[3] + .25 * Math.Sin(Tt * .7 + o.Q * 1.9) - o.H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); o.H += dh * Math.Min(1, d * 3);
                        o.Pitch += (.6 - o.Pitch) * Math.Min(1, d * 4);
                    }
                    else if (o.St == Doing.Wait)
                    {
                        if ((o.Wait -= d) <= 0)
                        {
                            o.St = Doing.Fly; o.U = 0; o.B = Nx; o.Fr = new[] { o.X, o.Y, o.Z }; o.To = Slot(Nx, o.Slot);
                            o.Dur = Math.Max(.6, TerraMath.JsHypot(o.To[0] - o.X, o.To[2] - o.Z) / 1.6);
                        }
                    }
                    else
                    {
                        o.U = Math.Min(1, o.U + d / o.Dur);
                        double u = o.U, e = u * u * (3 - 2 * u), D = TerraMath.JsHypot(o.To[0] - o.Fr[0], o.To[2] - o.Fr[2]), px = o.X, pz = o.Z, arc = (.12 + .08 * D) * Math.Sin(Math.PI * u);
                        o.X = o.Fr[0] + (o.To[0] - o.Fr[0]) * e; o.Z = o.Fr[2] + (o.To[2] - o.Fr[2]) * e;
                        o.Y = o.Fr[1] + (o.To[1] - o.Fr[1]) * e + arc + .02 * Math.Sin(u * Math.PI * 6) * Math.Sin(Math.PI * u);
                        MaxAlt = Math.Max(MaxAlt, arc);
                        if (TerraMath.JsHypot(o.X - px, o.Z - pz) > 1e-4) o.H = Math.Atan2(o.Z - pz, o.X - px);
                        o.Pitch += (.05 - o.Pitch) * Math.Min(1, d * 8); o.Fl += d * 42;
                        if (u >= 1) { o.St = Doing.Sit; o.Fl = 0; Landed++; }
                    }
                }
                if (Flying && A.TrueForAll(o => o.St == Doing.Sit))
                {
                    Flying = false; Cur = Nx; T = 8 + Rand() * 6; Sw = 1.5 + Rand() * 2; Flights++;
                    var o = B[Cur];
                    if (!Said && CamDist() < 24 && TerraMath.JsHypot(o.X - CamX(), o.Z - CamZ()) < 10)
                    {
                        Said = true;
                        if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
                    }
                }
            }
            int n = 0, nw = 0;
            foreach (var o in A)
            {
                if (n >= NB) break;
                bool fly = o.St == Doing.Fly; double hy = o.St == Doing.Sit ? .012 * o.Hop * Math.Abs(Math.Sin(Tt * 14 + o.Q)) : 0;
                Compose(o.X, o.Y + .03 * S + hy, o.Z, 0, -o.H, o.Pitch, S); Array.Copy(m, body, 16); Array.Copy(m, BodyM[n], 16);
                Move(-.04, -.006, 0); TurnZ(fly ? .05 : .85 + .06 * Math.Sin(Tt * 1.3 + o.Q)); Array.Copy(m, TailM[n], 16);
                if (fly)
                {
                    double ph = o.U < .8 ? .9 * Math.Sin(o.Fl) : .12;
                    Array.Copy(body, m, 16); Move(0, .02, .02); TurnX(-ph); Array.Copy(m, WingM[nw++], 16);
                    Array.Copy(body, m, 16); Move(0, .02, -.02); TurnX(Math.PI + ph); Array.Copy(m, WingM[nw++], 16);
                }
                n++;
            }
            NBird = n; NWing = nw; Shown = true;
        }
    }
}
