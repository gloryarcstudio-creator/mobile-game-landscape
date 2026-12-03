// Shearwaters off the atoll (step U353), the prototype's updateBrv476 (BRV, brvSite, brvPath, brvOk, brvSplash, brvRaft): each time
// the lagoon's cells change (and while there is none yet), the place is looked for: sea points on a .5 grid within 14 of the
// lagoon's middle that are open sea (as the tropicbirds'), .8 deep or more, 3–7 from the nearest atoll ground over the water (as
// the barracudas'), 3.5 from the spinner dolphins and the sunfish, 4 from the tuna, 3 from the squid, the barracudas and the
// tropicbirds' dive point, with 8 points 2 out .6 deep or more; nearest 4.5 from the ground first. Seven shearwaters (dark
// grey-brown above, white below, long narrow stiff wings) skim in a line round an oval (1.7 by 1, turned along its lane) .15–.35
// over the water, tilting wing to wing (a roll up to .75), gliding with short flap bursts. Every 14–20 s (or on Raft()) they settle
// one by one on the sea (a 1 s glide down), bob in a raft 7–10 s, then patter off the water one by one (1.4 s, small splashes)
// back into the line. Shown with the reef, the view under 30 and the place within 14 of it; it fades in and out. The chronicle and
// a message on the first landing seen near. Looks only.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class Shearwaters
    {
        public const string CHRON = "brv476";       // «У атолла стая буревестников неслась над самыми волнами, почти касаясь воды кончиками крыльев, а потом вся опустилась на море отдохнуть»
        public const string SEEN_T = "Буревестники летят над волнами";
        public const double SIZE = 1.3;             // BRV_S
        public const int N = 7, NR = 14, ND = 40;   // BRV_N; rings, drops
        public const int SPRAY = 0xf4fbff;          // the rings' (at .75, see-through) and drops' colour (unlit)
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.brvHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public enum Mode { Skim, Raft }
        public enum Doing { Skim, Wait, Land, Float, Rest, Take }
        public sealed class Bird { public int I; public Doing St; public double X, Y, Z, H, P, Rl, Sw, Fl, Ws = 1, U, Dl, Fh, Ph; public double[] Fp; }
        public sealed class Ring { public double X, Z, T; public bool Big; }
        public sealed class Drop { public double X, Y, Z, Vx, Vy, Vz; }

        // BRV
        public double K, X, Z, Dep, Ml, La, Th, T = 10, MinAir = 9, MaxAir, MaxOff, MaxRoll, Tt;
        public int Sites, Rafts, Lands, Takeoffs, Splashes;
        public bool Init, Said;
        public Mode Md;
        public List<Bird> B = new List<Bird>();
        public List<Ring> R = new List<Ring>();
        public List<Drop> D = new List<Drop>();
        public readonly int[] Why = new int[6];     // BRV.why: points, sea, deep, by the ground, off the other scenes, ring
        // drawn while Shown: NBody shearwaters at BodyAt [x, y, z, turn about y, about z, about x, size] (Euler YZX); their wings at
        // WingAt [about x, about y, length] on the body, moved (-.005, .012, 0) (Euler XYZ), right then left for each; NRing splash
        // rings at RingAt [x, y, z, size xz, size y]; NDrop drops at DropAt [x, y, z, size]
        public bool Shown;
        public int NBody, NWing, NRing, NDrop;
        public readonly double[][] BodyAt = new double[N][], WingAt = new double[N * 2][], RingAt = new double[NR][], DropAt = new double[ND][];
        List<int> seen;                             // BRV.ref
        readonly LandShape land; readonly CoralReef krl; readonly Tropicbirds ftn; readonly Barracudas brc; readonly SpinnerDolphins vrt; readonly Sunfish mol; readonly Tuna tun; readonly Squid sqd;

        public Shearwaters(LandShape land, CoralReef krl, Tropicbirds ftn, Barracudas brc, SpinnerDolphins vrt, Sunfish mol, Tuna tun, Squid sqd, int seed = 476)
        {
            this.land = land; this.krl = krl; this.ftn = ftn; this.brc = brc; this.vrt = vrt; this.mol = mol; this.tun = tun; this.sqd = sqd;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) BodyAt[k] = new double[7];
            for (int k = 0; k < N * 2; k++) WingAt[k] = new double[3];
            for (int k = 0; k < NR; k++) RingAt[k] = new double[5];
            for (int k = 0; k < ND; k++) DropAt[k] = new double[4];
        }

        double Depth(double x, double z) => LandShape.WATER - land.SampleY(x, z);

        // brvSite()
        void Site()
        {
            Sites++;
            double bs = 1e9; double[] best = null;
            Array.Clear(Why, 0, Why.Length);
            var c0 = krl.Lc; var LD = brc.LandPts();
            var P = new List<double[]>();
            if (vrt.Init) P.Add(new[] { vrt.X, vrt.Z, 3.5 });
            if (mol.Init) P.Add(new[] { mol.X, mol.Z, 3.5 });
            if (tun.Init) P.Add(new[] { tun.X, tun.Z, 4 });
            if (sqd.Init) P.Add(new[] { sqd.X, sqd.Z, 3 });
            if (brc.Init) P.Add(new[] { brc.X, brc.Z, 3 });
            if (ftn.Init) P.Add(new[] { ftn.Sx, ftn.Sz, 3 });
            for (int b = -28; b <= 28; b++)
                for (int a = -28; a <= 28; a++)
                {
                    double x = c0[0] + a * .5, z = c0[1] + b * .5;
                    if (!land.Inb((int)Math.Floor(x), (int)Math.Floor(z))) continue;
                    Why[0]++;
                    if (!ftn.Sea(x, z)) continue;
                    Why[1]++;
                    double dp = Depth(x, z);
                    if (dp < .8) continue;
                    Why[2]++;
                    double ml = 99; foreach (var p in LD) ml = Math.Min(ml, TerraMath.JsHypot(p[0] - x, p[1] - z));
                    if (ml < 3 || ml > 7) continue;
                    Why[3]++;
                    bool crowd = false; foreach (var p in P) if (TerraMath.JsHypot(x - p[0], z - p[1]) < p[2]) { crowd = true; break; }
                    if (crowd) continue;
                    Why[4]++;
                    bool ok = true;
                    for (int q = 0; q < 8 && ok; q++)
                    {
                        double t = q * .785, px = x + Math.Cos(t) * 2, pz = z + Math.Sin(t) * 2;
                        if (!land.Inb((int)Math.Floor(px), (int)Math.Floor(pz)) || !ftn.Sea(px, pz) || Depth(px, pz) < .6) ok = false;
                    }
                    if (!ok) continue;
                    Why[5]++;
                    double sc = Math.Abs(ml - 4.5) + .01 * TerraMath.Hash(x * 1.9, z * 2.3);
                    if (sc < bs) { bs = sc; best = new[] { x, z, dp, ml }; }
                }
            if (best == null) { Init = false; return; }   // «Нет места для буревестников»
            X = best[0]; Z = best[1]; Dep = best[2]; Ml = best[3];
            La = TerraMath.Hash(X * .9, Z * .4) * 3.14; R = new List<Ring>(); D = new List<Drop>(); Md = Mode.Skim; T = 10;
            B = new List<Bird>();
            for (int i = 0; i < N; i++) B.Add(new Bird { I = i, St = Doing.Skim, Ws = 1, Ph = i * .9 });
            Init = true;
        }

        // brvPath(th, y): a point on the oval
        public double[] Path(double th, double y)
        {
            double c = Math.Cos(La), s = Math.Sin(La), a = Math.Cos(th) * 1.7, b = Math.Sin(th) * 1.0;
            return new[] { X + a * c - b * s, y, Z + a * s + b * c };
        }

        public bool Ok() => Init && krl.Ok() && CamDist() < 30 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 14;   // brvOk

        // brvSplash(x, z, big): a ring and drops (4 for a big one, 1 else)
        void Splash(double x, double z, bool big)
        {
            if (R.Count < NR) R.Add(new Ring { X = x, Z = z, T = 0, Big = big });
            for (int q = 0; q < (big ? 4 : 1) && D.Count < ND; q++)
            {
                double a = Rand() * 6.283, v = .1 + Rand() * .25;
                var p = new Drop { X = x, Y = LandShape.WATER + .01, Z = z, Vx = Math.Cos(a) * v };
                p.Vy = .4 + Rand() * .4; p.Vz = Math.Sin(a) * v;
                D.Add(p);
            }
            Splashes++;
        }

        // brvRaft() (G.brvRaft): false when there are no shearwaters or they are not all skimming
        public bool Raft()
        {
            if (!Init) return false;                // «Нет буревестников»
            if (Md != Mode.Skim || B.Any(o => o.St != Doing.Skim)) return false;   // «Буревестники заняты»
            Md = Mode.Raft; T = 7 + Rand() * 3; Rafts++;
            foreach (var o in B) { o.St = Doing.Wait; o.Dl = o.I * .3; }
            return true;
        }

        // the skim: on the oval, tilting, gliding with short flap bursts
        static void Sk(Bird b, double[] tp, double[] tn, double tt)
        {
            b.X = tp[0]; b.Y = tp[1]; b.Z = tp[2]; b.H = Math.Atan2(tn[2] - tp[2], tn[0] - tp[0]); b.P = 0; b.Rl = .75 * Math.Sin(tt * 1.5 + b.I * .7); b.Sw = 0; b.Ws = 1;
            b.Fl = ((tt + b.Ph) % 2.8) < .45 ? Math.Sin(tt * 16) * .5 : .04;
        }

        void Hide() { Shown = false; NBody = NWing = NRing = NDrop = 0; }

        // updateBrv476(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!ReferenceEquals(krl.Cells, seen))
            {
                seen = krl.Cells;
                if (krl.Cells.Count == 0) Init = false; else if (!Init) Site();
            }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Hide(); return; }
            double S = SIZE * K, W0 = LandShape.WATER;
            bool near = CamDist() < 24 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 10;
            if (!Hold)
            {
                Tt += d; double tt = Tt; Th += .42 * d;
                if (Md == Mode.Skim) { if ((T -= d) <= 0) { if (!Raft()) T = 1; } }
                else if ((T -= d) <= 0 && B.All(o => o.St == Doing.Float))
                {
                    Md = Mode.Skim; T = 14 + Rand() * 6;
                    foreach (var o in B) { o.St = Doing.Rest; o.Dl = o.I * .4 + Rand() * .2; }
                }
                foreach (var b in B)
                {
                    double th = Th - b.I * .33, sy = W0 + .25 + .1 * Math.Sin(tt * 1.1 + b.Ph);
                    var tp = Path(th, sy); var tn = Path(th + .02, sy);
                    if (b.St == Doing.Skim)
                    {
                        Sk(b, tp, tn, tt);
                        MinAir = Math.Min(MinAir, b.Y - W0); MaxAir = Math.Max(MaxAir, b.Y - W0); MaxRoll = Math.Max(MaxRoll, Math.Abs(b.Rl));
                    }
                    else if (b.St == Doing.Wait)
                    {
                        Sk(b, tp, tn, tt);
                        if ((b.Dl -= d) <= 0)
                        {
                            b.St = Doing.Land; b.U = 0; var f = Path(th + .35, W0 + .03);
                            double fx = f[0] + (Rand() - .5) * .2; b.Fp = new[] { fx, f[1], f[2] + (Rand() - .5) * .2 };
                        }
                    }
                    else if (b.St == Doing.Land)
                    {
                        b.U = Math.Min(1, b.U + d);
                        double g = b.U * b.U * (3 - 2 * b.U); var A = b.Fp; double nx = tp[0] + (A[0] - tp[0]) * g, nz = tp[2] + (A[2] - tp[2]) * g;
                        if (TerraMath.JsHypot(nx - b.X, nz - b.Z) > 1e-4) b.H = Math.Atan2(nz - b.Z, nx - b.X);
                        b.X = nx; b.Z = nz; b.Y = tp[1] + (A[1] - tp[1]) * g; b.Rl = .3 * (1 - b.U) * Math.Sin(tt * 1.5 + b.I * .7); b.P = .25 * b.U;
                        b.Sw = 1.35 * Math.Max(0, (b.U - .75) * 4); b.Ws = 1 - .5 * Math.Max(0, (b.U - .75) * 4); b.Fl = b.U > .6 && b.U < .85 ? Math.Sin(tt * 14) * .5 : .05;
                        if (b.U >= 1)
                        {
                            b.St = Doing.Float; b.Fh = b.H; Lands++; Splash(b.X, b.Z, false);
                            if (!Said && near && K > .5) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                        }
                    }
                    else if (b.St == Doing.Float || b.St == Doing.Rest)
                    {
                        b.Y = W0 + .03 + .008 * Math.Sin(tt * 2.6 + b.Ph); b.P = .05 * Math.Sin(tt * 2.6 + b.Ph); b.Rl = .05 * Math.Cos(tt * 2.2 + b.Ph); b.Sw = 1.35; b.Ws = .5; b.Fl = .05;
                        b.H = b.Fh + .3 * Math.Sin(tt * .3 + b.Ph);
                        b.X += Math.Cos(b.H) * .02 * d; b.Z += Math.Sin(b.H) * .02 * d;
                        if (b.St == Doing.Rest && (b.Dl -= d) <= 0) { b.St = Doing.Take; b.U = 0; b.Fp = new[] { b.X, b.Y, b.Z }; }
                    }
                    else
                    {
                        b.U = Math.Min(1, b.U + d / 1.4);
                        double g = b.U * b.U * (3 - 2 * b.U); var A = b.Fp; double nx = A[0] + (tp[0] - A[0]) * g, nz = A[2] + (tp[2] - A[2]) * g;
                        if (TerraMath.JsHypot(nx - b.X, nz - b.Z) > 1e-4) b.H = Math.Atan2(nz - b.Z, nx - b.X);
                        b.X = nx; b.Z = nz; b.Y = A[1] + (tp[1] - A[1]) * Math.Pow(g, 1.5); b.P = .2 * (1 - b.U); b.Rl = 0;
                        b.Sw = 1.35 * Math.Max(0, 1 - b.U * 5); b.Ws = .5 + .5 * Math.Min(1, b.U * 5); b.Fl = Math.Sin(tt * 18 + b.Ph) * .6;
                        if (b.U < .45 && Rand() < d * 6) Splash(b.X, b.Z, b.U < .1);
                        if (b.U >= 1) { b.St = Doing.Skim; Takeoffs++; }
                    }
                    MaxOff = Math.Max(MaxOff, TerraMath.JsHypot(b.X - X, b.Z - Z));
                }
                foreach (var r in R) r.T += d;
                R.RemoveAll(r => !(r.T < .8));
                foreach (var p in D) { p.Vy -= 3 * d; p.X += p.Vx * d; p.Y += p.Vy * d; p.Z += p.Vz * d; }
                D.RemoveAll(p => !(p.Y > W0 - .02));
            }
            Shown = true;
            int n = 0, nw = 0;
            foreach (var b in B)
            {
                var o = BodyAt[n++];
                o[0] = b.X; o[1] = b.Y; o[2] = b.Z; o[3] = -b.H; o[4] = b.P; o[5] = b.Rl; o[6] = S;
                for (int sd = 0; sd < 2; sd++)
                {
                    var w = WingAt[nw++];
                    w[0] = sd == 0 ? -b.Fl : Math.PI + b.Fl; w[1] = -b.Sw; w[2] = b.Ws;
                }
            }
            NBody = n; NWing = nw;
            n = 0;
            foreach (var r in R)
            {
                double sc = K * (r.Big ? .06 + .16 * r.T : .03 + .09 * r.T);
                var o = RingAt[n++];
                o[0] = r.X; o[1] = W0 + .01; o[2] = r.Z; o[3] = sc; o[4] = Math.Max(.05, 1 - r.T) * sc;
            }
            NRing = n;
            n = 0;
            foreach (var p in D) { var o = DropAt[n++]; o[0] = p.X; o[1] = p.Y; o[2] = p.Z; o[3] = K; }
            NDrop = n;
        }
    }
}
