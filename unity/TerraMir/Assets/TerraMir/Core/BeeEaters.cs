// Carmine bee-eaters on a dead tree on the warm land's meadow (step U322), the prototype's updateShk445 (SHK, shkFar, shkSite,
// shkOk, shkFly, shkSally): every 8 s while all five perch the place is checked: the open flat cell of the warm land (as the
// meerkats' srkGood) with the most such points in its 5×5 (9 or more), 3 from the zebras', elephants', giraffes', meerkats',
// rhino's, warthogs', dung pat's, lioness's, weavers', impalas', hornbill's and secretary bird's spots, 2.5 from the warm spring, 6
// from the smoking hill and 5 from the lake. A grey dead tree (1.2 times) with three bare branches, five perches on them; five
// birds (1.4 times) look about; six bees drift round the tree 1–1.6 out. Every 3–7 s (or Sally()) a perched bird (at most two
// out) chases a bee at 1.6 a second, snaps it, flies back, beats it on the branch (three knocks, taps) and swallows it; the bee
// comes back 5 s later. Shown while land 7 is open, the view under 30 and the tree within 14 of it; it fades in and out. The
// chronicle and a message on the first catch seen near. Looks and sound only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class BeeEaters
    {
        public const string CHRON = "shk445";       // «На Тёплой земле щурки ловят на лету пчёл и колотят их о сухую ветку»
        public const string SEEN_T = "Щурки охотятся на пчёл";
        public const double SIZE = 1.4, TREE = 1.2; // SHK_S, SHK_TS
        public const int NB = 5, NY = 6, PH3 = 100; // birds, bees; the warm lands' first row
        // SHK_BR: the branches [height, turn, length]
        static readonly double[][] BR = { new[] { .42, 0, .32 }, new[] { .56, 2.2, .28 }, new[] { .68, 4.1, .24 } };
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.shkHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public enum Doing { Perch, Chase, Fly, Beat }
        public sealed class Perch { public double X, Y, Z, A; }
        public sealed class Bird { public int P, Bee = -1, Knock; public double X, Y, Z, H, T, U, Dur = 1, Look; public double[] F, To; public bool Carry; public Doing St, Next; }
        public sealed class Bee { public double A, R = 1.2, H = .6, Back, Ph, X, Y, Z; public bool On = true; }

        // SHK
        public double K, Chk, X, Z, Y, T = 2, Tt, MaxD;
        public int Sites, Sallies, Catches, Beats;
        public bool Init, Said;
        public readonly List<Perch> P = new List<Perch>();
        public readonly Bird[] B = new Bird[NB];
        public readonly Bee[] Y0 = new Bee[NY];
        // drawn while Shown: the tree at TreeAt [x, y, z, size]; each bird at BodyAt[q] [x, y, z, turn about y, 0, tilt about z, size]
        // (Euler YXZ) with two wings moved (0, .012, ±.015), turned ±WingA[q] about x while Flying[q] or ∓1.35 about y while not (the
        // left one then half round about y); NBee bees at BeeAt [x, y, z, turn about y, size, carried] (a carried one then moved
        // (.11, .01, 0))
        public bool Shown;
        public int NBee;
        public readonly bool[] Flying = new bool[NB];
        public readonly double[] TreeAt = new double[4], WingA = new double[NB];
        public readonly double[][] BodyAt = new double[NB][], BeeAt = new double[NY][];
        readonly LandShape land; readonly Lands lands; readonly Meerkats srk; readonly SecretaryBird skt;

        public BeeEaters(LandShape land, Lands lands, Meerkats srk, SecretaryBird skt, int seed = 445)
        {
            this.land = land; this.lands = lands; this.srk = srk; this.skt = skt;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int q = 0; q < NB; q++) { B[q] = new Bird { P = q, T = 2 + q * 1.3 }; BodyAt[q] = new double[7]; }
            for (int q = 0; q < NY; q++) { Y0[q] = new Bee { A = q * 1.05, Ph = q * 1.7 }; BeeAt[q] = new double[6]; }
        }

        // shkFar(x, z): the secretary bird's sktFar and 3 from its ground
        public bool Far(double x, double z) => skt.Far(x, z) && !(skt.Init && TerraMath.JsHypot(x - skt.C[0], z - skt.C[1]) < 3);

        // impOpen(x, z): open points in the 5×5 round it
        int Open(double x, double z)
        {
            int n = 0;
            for (int b = -2; b <= 2; b++) for (int a = -2; a <= 2; a++) if (srk.Good(x + a, z + b)) n++;
            return n;
        }

        // shkSite()
        public bool Site()
        {
            Sites++;
            double[] best = null; double bs = 0;
            for (int j = PH3; j < land.H - 1; j++)
                for (int i = 1; i < land.W - 1; i++)
                {
                    if (land.Region[land.Idx(i, j)] != 7) continue;
                    double x = i + .5, z = j + .5;
                    if (!srk.Good(x, z) || !Far(x, z)) continue;
                    double n = Open(x, z) + .01 * TerraMath.Hash(i * 2.3, j * 1.1);
                    if (n >= 9 && n > bs) { bs = n; best = new[] { x, z }; }
                }
            if (best == null) { Init = false; return false; }
            X = best[0]; Z = best[1]; Y = land.Underfoot(best[0], best[1]);
            P.Clear();
            foreach (var b in BR)
            {
                double dx = Math.Cos(b[1]), dz = Math.Sin(b[1]);
                foreach (double f in new[] { .95, .55 })
                {
                    double r = Math.Sin(1.2) * b[2] * f, up = Math.Cos(1.2) * b[2] * f;
                    P.Add(new Perch { X = X + dx * r * TREE, Y = Y + (b[0] + up) * TREE + .012, Z = Z + dz * r * TREE, A = b[1] });
                }
            }
            P.RemoveRange(5, P.Count - 5);
            for (int q = 0; q < NB; q++) { var o = B[q]; var p = P[q]; o.P = q; o.X = p.X; o.Y = p.Y; o.Z = p.Z; o.H = p.A + Math.PI / 2; o.St = Doing.Perch; o.T = 2 + q * 1.3; o.Carry = false; o.Bee = -1; }
            for (int q = 0; q < NY; q++) { var y = Y0[q]; y.A = q * 1.05; y.R = 1 + .6 * ((q * 7) % 5) / 4; y.H = .4 + .5 * ((q * 3) % 4) / 3; y.On = true; }
            Init = true;
            return true;
        }

        public bool Ok() => lands.LandOpen(7) && Init && CamDist() < 30 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 14;   // shkOk

        // shkFly(B, to, st)
        static void Fly(Bird b, double[] to, Doing st)
        {
            b.F = new[] { b.X, b.Y, b.Z }; b.To = to; b.U = 0;
            b.Dur = Math.Max(.35, TerraMath.JsHypot(to[0] - b.X, to[1] - b.Y, to[2] - b.Z) / 1.6); b.St = Doing.Fly; b.Next = st;
        }

        // shkSally(): a perched bird chases a free bee; false when there are no birds, two are out already or there is nobody to catch
        public bool Sally()
        {
            if (!Init) return false;
            int outN = 0; foreach (var b in B) if (b.St == Doing.Fly || b.St == Doing.Chase) outN++;
            if (outN >= 2) return false;
            var ps = new List<Bird>(); foreach (var b in B) if (b.St == Doing.Perch) ps.Add(b);
            var ys = new List<int>();
            for (int q = 0; q < NY; q++)
            {
                if (!Y0[q].On) continue;
                bool taken = false; foreach (var b in B) if (b.Bee == q) taken = true;
                if (!taken) ys.Add(q);
            }
            if (ps.Count == 0 || ys.Count == 0) return false;
            var o = ps[(int)Math.Floor(Rand() * ps.Count)]; int k = ys[(int)Math.Floor(Rand() * ys.Count)];
            o.Bee = k; o.St = Doing.Chase; o.F = new[] { o.X, o.Y, o.Z }; o.U = 0; Sallies++;
            return true;
        }

        void Blank() { Shown = false; NBee = 0; }

        bool Near(double r, double dist) => CamDist() < dist && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < r;

        // updateShk445(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(7)) { if (Init) { Init = false; K = 0; } Blank(); return; }
            if ((Chk -= d) <= 0)
            {
                Chk = 8;
                bool all = true; foreach (var b in B) if (b.St != Doing.Perch) all = false;
                if (!Init || (all && !srk.Good(X, Z))) Site();
            }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Blank(); return; }
            double kk = K, S = SIZE * kk;
            if (!Hold)
            {
                double dd = d; Tt += dd;
                foreach (var y in Y0)
                {
                    if (!y.On) { if ((y.Back -= dd) <= 0) y.On = true; continue; }
                    y.Ph += dd; y.A += dd * (.25 + .1 * Math.Sin(y.Ph * .7));
                    double r = y.R + .15 * Math.Sin(y.Ph * 1.3);
                    y.X = X + Math.Cos(y.A) * r; y.Z = Z + Math.Sin(y.A) * r; y.Y = Y + y.H + .08 * Math.Sin(y.Ph * 2.1);
                }
                if ((T -= dd) <= 0) { T = 3 + Rand() * 4; Sally(); }
                for (int q = 0; q < NB; q++)
                {
                    var o = B[q]; var p = P[o.P];
                    if (o.St == Doing.Perch)
                    {
                        o.Look -= dd;
                        if (o.Look <= 0) { o.Look = 1 + Rand() * 2; o.H = p.A + Math.PI / 2 + (Rand() - .5) * 1.6; }
                    }
                    else if (o.St == Doing.Chase)
                    {
                        var y = Y0[o.Bee]; double dx = y.X - o.X, dy = y.Y - o.Y, dz = y.Z - o.Z, L = TerraMath.JsHypot(dx, dy, dz);
                        if (!y.On) { Fly(o, new[] { p.X, p.Y, p.Z }, Doing.Perch); continue; }
                        double v = Math.Min(L, 1.6 * dd); o.X += dx / L * v; o.Y += dy / L * v; o.Z += dz / L * v; o.H = Math.Atan2(dz, dx);
                        MaxD = Math.Max(MaxD, TerraMath.JsHypot(o.X - X, o.Z - Z));
                        if (L < .05) { y.On = false; y.Back = 5; o.Carry = true; o.Bee = -1; Fly(o, new[] { p.X, p.Y, p.Z }, Doing.Beat); }
                    }
                    else if (o.St == Doing.Fly)
                    {
                        o.U = Math.Min(1, o.U + dd / o.Dur);
                        double u = o.U, e = u * u * (3 - 2 * u); var f = o.F; var to = o.To;
                        double nx = f[0] + (to[0] - f[0]) * e, nz = f[2] + (to[2] - f[2]) * e, ny = f[1] + (to[1] - f[1]) * e + Math.Sin(Math.PI * u) * .12;
                        if (TerraMath.JsHypot(nx - o.X, nz - o.Z) > 1e-4) o.H = Math.Atan2(nz - o.Z, nx - o.X);
                        o.X = nx; o.Y = ny; o.Z = nz;
                        if (u >= 1) { o.St = o.Next; o.T = o.Next == Doing.Beat ? 1.2 : 0; o.Knock = 0; if (o.Next == Doing.Perch) o.T = 0; }
                    }
                    else if (o.St == Doing.Beat)
                    {
                        o.T -= dd; double k = Math.Floor((1.2 - o.T) / .3);
                        if (k > o.Knock && k <= 3)
                        {
                            o.Knock = (int)k; Beats++;
                            if (kk > .5 && Near(8, 20)) Tone?.Invoke(1400, .02, .02, "square", 0, 0);
                        }
                        if (o.T <= 0)
                        {
                            o.St = Doing.Perch; o.Carry = false; Catches++;
                            if (!Said && kk > .5 && Near(9, 22))
                            {
                                Said = true;
                                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
                            }
                        }
                    }
                }
            }
            Shown = true;
            TreeAt[0] = X; TreeAt[1] = Y; TreeAt[2] = Z; TreeAt[3] = TREE * kk;
            for (int q = 0; q < NB; q++)
            {
                var o = B[q]; bool fl = o.St == Doing.Fly || o.St == Doing.Chase; double sw = o.St == Doing.Beat ? .6 * Math.Sin((1.2 - o.T) / .3 * Math.PI * 2) : 0;
                var w = BodyAt[q]; w[0] = o.X; w[1] = o.Y + (fl ? 0 : .022 * S); w[2] = o.Z; w[3] = -o.H + sw; w[4] = 0; w[5] = fl ? 0 : .15; w[6] = S;
                Flying[q] = fl; WingA[q] = fl ? Math.Sin(Tt * 30 + q) * .9 : 0;
            }
            int n = 0;
            foreach (var y in Y0)
            {
                if (!y.On) continue;
                var c = BeeAt[n++]; c[0] = y.X; c[1] = y.Y; c[2] = y.Z; c[3] = -y.A - Math.PI / 2; c[4] = kk * 1.5; c[5] = 0;
            }
            foreach (var o in B)
            {
                if (!o.Carry || n >= NY) continue;
                var c = BeeAt[n++]; c[0] = o.X; c[1] = o.Y + .022 * S; c[2] = o.Z; c[3] = -o.H; c[4] = S; c[5] = 1;
            }
            NBee = n;
        }
    }
}
