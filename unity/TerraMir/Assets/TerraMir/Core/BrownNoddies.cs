// Five brown noddies with the tuna boil (step U383), the prototype's updateNod506 (NOD, nodSlot, nodInit, nodBoil): shown with the
// tuna (their Ok(), their own fade). Their raft (placed again when the tuna's site changes): the tuna site pushed .7 across the
// boil lane if that is open sea (the tropicbirds' Sea), else the site itself; five slots .32 apart, slowly turning. Calm: they float
// there bobbing, drifting about their slots and preening. When a boil starts (or on Boil(), the tuna's) each takes off in turn
// (.6 s), flies to the boil and flutters round it (r .3–.7, .3–.4 above the water); every .8–1.6 s a bird dips to the surface (.5 s)
// and catches a little fish half the time (held 1 s). When the boil ends they glide home and land on the water (.5 s). The
// chronicle and a message on the first catch seen near. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class BrownNoddies
    {
        public const string CHRON = "nod506";       // «Над стаей тунцов у атолла закружили бурые глупые крачки: они пикировали к самой воде и выхватывали выпрыгнувших рыбёшек»
        public const string SEEN_T = "Глупые крачки ловят рыбёшку";
        public const double SIZE = 2.0;             // NOD_S
        public const int N = 5;
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.nodHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public enum Doing { Sit, Up, Go, Hover, Home, Land }
        public sealed class Bird
        {
            public int I, Dc; public Doing St; public double X, Y = LandShape.WATER, Z, H, U, T, A, R, Fy = .35, Dip, Fish, Wph, Pr; public double[] Fr;
        }

        // NOD
        public double K, Rx, Rz, MinFly = 9, MaxOff, Tt;
        public int Seen, Ups, Dips, Catches, Lands;
        public bool Init, Said, HasKey;
        public double KeyX, KeyZ;                   // NOD.key: the tuna site they were placed by
        public readonly List<Bird> B = new List<Bird>();
        // drawn while Shown: NBird noddies at BodyAt [x, y, z, turn about y, about z, about x, size] (Euler YZX); NWing wings on bird
        // WingOf[k] at (0, .038, WingZ[k]) turned WingA[k] about x; NFish fish in the bills of birds FishOf[k] at (.082, .038, 0)
        public bool Shown;
        public int NBird, NWing, NFish;
        public readonly double[][] BodyAt = new double[N][];
        public readonly int[] WingOf = new int[2 * N], FishOf = new int[N];
        public readonly double[] WingZ = new double[2 * N], WingA = new double[2 * N];
        readonly Tuna tun; readonly Tropicbirds ftn;

        public BrownNoddies(Tuna tun, Tropicbirds ftn, int seed = 506)
        {
            this.tun = tun; this.ftn = ftn;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) BodyAt[k] = new double[7];
        }

        bool KeyIs() => HasKey && KeyX == tun.X && KeyZ == tun.Z;

        // nodSlot(b): where a bird floats on the raft
        public double SlotX(Bird b) { double a = b.I * 1.257 + Tt * .05; return Rx + Math.Cos(a) * .32 * (b.I != 0 ? 1 : 0) + .04 * Math.Sin(Tt * .3 + b.I); }
        public double SlotZ(Bird b) { double a = b.I * 1.257 + Tt * .05; return Rz + Math.Sin(a) * .32 * (b.I != 0 ? 1 : 0) + .04 * Math.Cos(Tt * .27 + b.I * 2); }

        // nodInit()
        public void Site()
        {
            KeyX = tun.X; KeyZ = tun.Z; HasKey = true;
            double px = -Math.Sin(tun.La), pz = Math.Cos(tun.La);
            Rx = tun.X + px * .7; Rz = tun.Z + pz * .7;
            if (!ftn.Sea(Rx, Rz)) { Rx = tun.X; Rz = tun.Z; }
            B.Clear();
            for (int i = 0; i < N; i++)
                B.Add(new Bird { I = i, X = 0, Y = LandShape.WATER, Z = 0, H = i * 1.3, St = Doing.Sit, U = 0, T = .8 + Rand() * .8, A = i * 1.257, R = .3 + .1 * i, Fy = .35, Dip = 0, Fish = 0, Wph = i, Fr = null, Pr = 0 });
            foreach (var b in B) { double sx = SlotX(b), sz = SlotZ(b); b.X = sx; b.Z = sz; }
            Init = true;
        }

        // nodBoil() (G.nodBoil): the tuna's tunBoil()
        public bool Boil() => tun.Boil();

        void Catch(bool near, double Kk)
        {
            if (!Said && near && Kk > .5) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
        }

        // updateNod506(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt), W = LandShape.WATER;
            if (!tun.Init) { if (Init) Init = false; K = 0; Shown = false; return; }
            if (!Init || !KeyIs()) Site();
            bool on = tun.Ok(); K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0)) { Shown = false; return; }
            double Kk = K, S = SIZE * Kk;
            bool near = CamDist() < 24 && TerraMath.JsHypot(tun.X - CamX(), tun.Z - CamZ()) < 10, boil = tun.St == Tuna.Doing.Boil && tun.U < 5.6;
            if (!Hold)
            {
                Tt += d;
                foreach (var b in B)
                {
                    b.U += d;
                    if (b.St == Doing.Sit)
                    {
                        double sx = SlotX(b), sz = SlotZ(b);
                        b.X += (sx - b.X) * Math.Min(1, d * .8); b.Z += (sz - b.Z) * Math.Min(1, d * .8); b.Y = W - .012 + .008 * Math.Sin(Tt * 1.7 + b.I);
                        b.H += Math.Sin(Tt * .5 + b.I * 1.9) * .3 * d; b.Pr = Math.Max(0, Math.Sin(Tt * .7 + b.I * 2.3)) > .93 ? 1 : 0;
                        if (boil && tun.U > .3 + b.I * .25) { b.St = Doing.Up; b.U = 0; b.Fr = new[] { b.X, b.Y, b.Z }; Ups++; if (b.I == 0) Seen++; }
                    }
                    else if (b.St == Doing.Up)
                    {
                        double e = Math.Min(1, b.U / .6); b.Y = b.Fr[1] + .4 * e * e; b.Wph += d * 34;
                        if (e >= 1) { b.St = Doing.Go; b.U = 0; b.Fr = new[] { b.X, b.Y, b.Z }; b.A = Math.Atan2(b.Z - tun.Cz, b.X - tun.Cx); }
                    }
                    else if (b.St == Doing.Go || b.St == Doing.Hover)
                    {
                        b.Wph += d * (b.St == Doing.Go ? 20 : 30); b.A += d * (.8 + .15 * b.I) * (b.I % 2 != 0 ? 1 : -1);
                        double tx = tun.Cx + Math.Cos(b.A) * b.R, tz = tun.Cz + Math.Sin(b.A) * b.R, ty = W + b.Fy + .04 * Math.Sin(Tt * 3 + b.I);
                        if (b.St == Doing.Hover)
                        {
                            if (b.Dip > 0)
                            {
                                b.Dip = Math.Max(0, b.Dip - d); double g = 1 - b.Dip / .5; ty = W + .035 + (b.Fy - .035) * (1 - Math.Sin(Math.PI * g));
                                if (g >= .5 && b.Dc == 0) { b.Dc = 1; Dips++; if (Rand() < .5) { b.Fish = 1; Catches++; Catch(near, Kk); } }
                            }
                            else if ((b.T -= d) <= 0) { b.T = .8 + Rand() * .8; b.Dip = .5; b.Dc = 0; }
                        }
                        double L = TerraMath.JsHypot(tx - b.X, tz - b.Z), v = (b.St == Doing.Go ? 1.6 : 2.2) * d;
                        if (L > v) { b.X += (tx - b.X) / L * v; b.Z += (tz - b.Z) / L * v; } else { b.X = tx; b.Z = tz; if (b.St == Doing.Go) b.St = Doing.Hover; }
                        b.Y += (ty - b.Y) * Math.Min(1, d * (b.Dip > 0 ? 14 : 4));
                        double nh = Math.Atan2(tz - b.Z, tx - b.X);
                        if (L > .01) { double dh = nh - b.H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); b.H += dh * Math.Min(1, d * 8); } else b.H = b.A + (b.I % 2 != 0 ? 1.571 : -1.571);
                        if (b.Fish > 0) b.Fish = Math.Max(0, b.Fish - d);
                        if (!boil && b.Dip <= 0) { b.St = Doing.Home; b.U = 0; b.Fr = new[] { b.X, b.Y, b.Z }; }
                    }
                    else if (b.St == Doing.Home)
                    {
                        b.Wph += d * 18;
                        double sx = SlotX(b), sz = SlotZ(b), dx = sx - b.X, dz = sz - b.Z, L = TerraMath.JsHypot(dx, dz), v = 1.4 * d;
                        if (L > v) { b.X += dx / L * v; b.Z += dz / L * v; b.H = Math.Atan2(dz, dx); } else { b.X = sx; b.Z = sz; }
                        b.Y += (W + Math.Min(.35, L * .5) - b.Y) * Math.Min(1, d * 3);
                        if (L < .05) { b.St = Doing.Land; b.U = 0; b.Fr = new[] { b.X, b.Y, b.Z }; }
                    }
                    else if (b.St == Doing.Land)
                    {
                        double e = Math.Min(1, b.U / .5); b.Y = b.Fr[1] + (W - .012 - b.Fr[1]) * e; b.Wph += d * 14;
                        if (e >= 1) { b.St = Doing.Sit; b.Fish = 0; Lands++; }
                    }
                    if (b.St != Doing.Sit && b.St != Doing.Land && b.St != Doing.Up) MinFly = Math.Min(MinFly, b.Y - W);
                    MaxOff = Math.Max(MaxOff, TerraMath.JsHypot(b.X - tun.X, b.Z - tun.Z));
                }
            }
            Shown = true; NBird = 0; NWing = 0; NFish = 0;
            foreach (var b in B)
            {
                bool fl = b.St != Doing.Sit;
                var o = BodyAt[NBird]; o[0] = b.X; o[1] = b.Y; o[2] = b.Z; o[3] = -b.H; o[4] = fl ? (b.Dip > 0 ? -.5 * Math.Sin(Math.PI * (1 - b.Dip / .5)) : .08) : 0;
                o[5] = b.Pr != 0 && !fl ? .4 : 0; o[6] = S;
                if (fl)
                {
                    double ph = .1 + .8 * Math.Sin(b.Wph);
                    WingOf[NWing] = NBird; WingZ[NWing] = .012; WingA[NWing++] = -ph;
                    WingOf[NWing] = NBird; WingZ[NWing] = -.012; WingA[NWing++] = Math.PI + ph;
                }
                if (b.Fish > 0) FishOf[NFish++] = NBird;
                NBird++;
            }
        }
    }
}
