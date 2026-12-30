// A family of pilot whales in the open sea off the atoll (step U389), the prototype's updateGrn512 (GRN, grnSite, grnOk, grnPuff,
// grnBreach): with the atoll open and none placed yet, every 8 s the place is looked for: points on a .5 grid within 15 of the
// lagoon's middle that are open sea (as the tropicbirds'), 1.2 deep or more, 3–9 from the nearest atoll ground over the water (as
// the barracudas'), 4.5 from the hammerheads, 4 from the tuna, the shearwaters, the sailfish and the man o' war, 3.5 from the
// spinner dolphins and the sunfish, 3 from the squid, the barracudas, the tropicbirds' dive point, the yellow tangs and every point
// of the humphead wrasse's path, with 24 points on a ring 2.5 out all open sea 1 deep or more; nearest 6 from the ground first.
// Three pilot whales (charcoal, a round melon head, a grey throat patch and saddle; the male with a broad hooked fin, the female,
// a calf at .62) swim one after another round a circle 2 (±.2) across at .45 a second. Each surfaces every 4.6–6 s: rises nose up,
// its back and fin roll through the surface (1.8 s) with a puff of spray when the head comes up, and sinks back .32 under. Every
// 22–32 s (or on Breach()) the male or the female leaps clear (1.6 s, nose up, twisting onto its side) with splashes and a ring
// where it leaves the water and where it falls back. Shown with the view under 30 and the place within 14 of it; it fades in and
// out. The chronicle and a message on the first breach seen near. Looks and sound.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class PilotWhales
    {
        public const string CHRON = "grn512";       // «В открытом море у атолла кружила семья гринд: чёрные спины с низкими загнутыми плавниками, круглые лбы, фонтанчики выдохов, а одна гринда выпрыгнула из воды целиком и с плеском упала на бок»
        public const string SEEN_T = "Гринда выпрыгнула из воды!";
        public const double SIZE = 1;               // GRN_S
        public const int N = 3, NS = 48, NR = 4;    // GRN_N whales, GRN_NS splashes, grnR's rings
        public const int SPRAY = 0xf4fbfc, RING = 0xf0fafc;   // the splashes' colour (at .85, see-through) and the rings' (at .6, unlit)
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.grnHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public enum Doing { Swim, Breach }
        public sealed class Whale
        {
            public int Q; public Doing St; public bool Blown, Splashed;
            public double S, Fin, Da, Dr, P, U, Bu, X, Z, Y, H, Pitch, Roll, Tb;
        }
        public sealed class Splash { public double X, Y, Z, Vx, Vy, Vz, Age, Life, Sz; }
        public sealed class Ring { public double X, Z, Age; }

        // GRN
        public double K, Chk, X, Z, Dep, Ml, Th, Bt = 26, MaxY = -9, MinDep = 9, MaxOff, Tt;
        public int Sites, Blows, Breaches, Splashes, Surf;
        public bool Init, Said;
        public List<Whale> A = new List<Whale>();
        public List<Splash> S = new List<Splash>();
        public List<Ring> R = new List<Ring>();
        public readonly int[] Why = new int[6];     // GRN.why: points, sea, deep, by the ground, off the other scenes, ring
        // drawn while Shown: NWhale whales at the three.js matrices M[k * 3 + part] (16 numbers, column by column) of the body, the
        // dorsal fin and the tail; NSplash splashes at SplashAt [x, y, z, size]; NRing rings at RingAt [x, y, z, size in x and z]
        public bool Shown;
        public double Spread = 1;                   // step U1138: how much further apart they swim round their circle than on the page
        public int NWhale, NSplash, NRing;
        public readonly double[][] M = new double[N * 3][], SplashAt = new double[NS][], RingAt = new double[NR][];
        readonly double[] m = new double[16], x4 = new double[16];
        readonly LandShape land; readonly Lands lands; readonly CoralReef krl; readonly Barracudas brc; readonly Tropicbirds ftn; readonly HammerheadSharks hmr;
        readonly SpinnerDolphins vrt; readonly Sunfish mol; readonly Tuna tun; readonly Shearwaters brv; readonly Sailfish slf; readonly ManOWars fzl;
        readonly Squid sqd; readonly YellowTangs tng; readonly HumpheadWrasse npl;

        public PilotWhales(LandShape land, Lands lands, CoralReef krl, Barracudas brc, Tropicbirds ftn, HammerheadSharks hmr, SpinnerDolphins vrt, Sunfish mol,
            Tuna tun, Shearwaters brv, Sailfish slf, ManOWars fzl, Squid sqd, YellowTangs tng, HumpheadWrasse npl, int seed = 512)
        {
            this.land = land; this.lands = lands; this.krl = krl; this.brc = brc; this.ftn = ftn; this.hmr = hmr; this.vrt = vrt; this.mol = mol;
            this.tun = tun; this.brv = brv; this.slf = slf; this.fzl = fzl; this.sqd = sqd; this.tng = tng; this.npl = npl;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < M.Length; k++) M[k] = new double[16];
            for (int k = 0; k < NS; k++) SplashAt[k] = new double[4];
            for (int k = 0; k < NR; k++) RingAt[k] = new double[4];
        }

        double Depth(double x, double z) => LandShape.WATER - land.Below(x, z);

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
        void TurnZ(double a) { double c = Math.Cos(a), s = Math.Sin(a); Set(x4, c, s, 0, -s, c, 0, 0, 0, 1, 0, 0, 0); Mul(m, x4); }
        void Scale(double x, double y, double z) { Set(x4, x, 0, 0, 0, y, 0, 0, 0, z, 0, 0, 0); Mul(m, x4); }

        // compose(position, setFromEuler((ex, ey, ez), 'YZX'), (s, s, s)) into m
        void Compose(double px, double py, double pz, double ex, double ey, double ez, double s)
        {
            double c1 = Math.Cos(ex / 2), c2 = Math.Cos(ey / 2), c3 = Math.Cos(ez / 2), s1 = Math.Sin(ex / 2), s2 = Math.Sin(ey / 2), s3 = Math.Sin(ez / 2);
            double qx = s1 * c2 * c3 + c1 * s2 * s3, qy = c1 * s2 * c3 + s1 * c2 * s3, qz = c1 * c2 * s3 - s1 * s2 * c3, qw = c1 * c2 * c3 - s1 * s2 * s3;
            double x2 = qx + qx, y2 = qy + qy, z2 = qz + qz, xx = qx * x2, xy = qx * y2, xz = qx * z2, yy = qy * y2, yz = qy * z2, zz = qz * z2, wx = qw * x2, wy = qw * y2, wz = qw * z2;
            Set(m, (1 - (yy + zz)) * s, (xy + wz) * s, (xz - wy) * s, (xy - wz) * s, (1 - (xx + zz)) * s, (yz + wx) * s, (xz + wy) * s, (yz - wx) * s, (1 - (xx + yy)) * s, px, py, pz);
        }

        // grnSite(): false when there is no atoll («Нет атолла») or no room («Нет места для косаток»)
        public bool Site()
        {
            Sites++;
            double bs = 1e9; double[] best = null;
            Array.Clear(Why, 0, Why.Length);
            if (krl.Lc == null) { Init = false; return false; }
            var c0 = krl.Lc; var LD = brc.LandPts();
            var P = new List<double[]>();
            if (hmr.Init) P.Add(new[] { hmr.X, hmr.Z, 4.5 });
            if (vrt.Init) P.Add(new[] { vrt.X, vrt.Z, 3.5 });
            if (mol.Init) P.Add(new[] { mol.X, mol.Z, 3.5 });
            if (tun.Init) P.Add(new[] { tun.X, tun.Z, 4 });
            if (brv.Init) P.Add(new[] { brv.X, brv.Z, 4 });
            if (slf.Init) P.Add(new[] { slf.X, slf.Z, 4 });
            if (fzl.Init) P.Add(new[] { fzl.X, fzl.Z, 4 });
            if (sqd.Init) P.Add(new[] { sqd.X, sqd.Z, 3 });
            if (brc.Init) P.Add(new[] { brc.X, brc.Z, 3 });
            if (ftn.Init) P.Add(new[] { ftn.Sx, ftn.Sz, 3 });
            if (tng.Init) P.Add(new[] { tng.X, tng.Z, 3 });
            if (npl.Init) foreach (var p in npl.L) P.Add(new[] { p[0], p[1], 3 });
            for (int b = -30; b <= 30; b++)
                for (int a = -30; a <= 30; a++)
                {
                    double x = c0[0] + a * .5, z = c0[1] + b * .5;
                    if (!land.Inb((int)Math.Floor(x), (int)Math.Floor(z))) continue;
                    Why[0]++;
                    if (!ftn.Sea(x, z)) continue;
                    Why[1]++;
                    double dp = Depth(x, z);
                    if (dp < 1.2) continue;
                    Why[2]++;
                    double ml = 99; foreach (var p in LD) ml = Math.Min(ml, TerraMath.JsHypot(p[0] - x, p[1] - z));
                    if (ml < 3 || ml > 9) continue;
                    Why[3]++;
                    bool crowd = false; foreach (var p in P) if (TerraMath.JsHypot(x - p[0], z - p[1]) < p[2]) { crowd = true; break; }
                    if (crowd) continue;
                    Why[4]++;
                    bool ok = true;
                    for (int q = 0; q < 24 && ok; q++)
                    {
                        double t = q * .2618, px = x + Math.Cos(t) * 2.5, pz = z + Math.Sin(t) * 2.5;
                        if (!land.Inb((int)Math.Floor(px), (int)Math.Floor(pz)) || !ftn.Sea(px, pz) || Depth(px, pz) < 1) ok = false;
                    }
                    if (!ok) continue;
                    Why[5]++;
                    double sc = Math.Abs(ml - 6) + .01 * TerraMath.Hash(x * 1.9, z * 2.3);
                    if (sc < bs) { bs = sc; best = new[] { x, z, dp, ml }; }
                }
            if (best == null) { Init = false; return false; }
            X = best[0]; Z = best[1]; Dep = best[2]; Ml = best[3]; Th = 0;
            A = new List<Whale>();
            for (int q = 0; q < N; q++)
                A.Add(new Whale { Q = q, S = q == 2 ? .62 : 1, Fin = q == 0 ? 1.3 : 1, Da = -q * .42, Dr = (q - 1) * .2, P = q == 0 ? 6 : q == 1 ? 5.2 : 4.6, U = 1.3 * q, St = Doing.Swim,
                                  Bu = 0, X = 0, Z = 0, Y = LandShape.WATER - .32, H = 0, Pitch = 0, Roll = 0, Tb = q, Blown = false });
            S = new List<Splash>(); R = new List<Ring>(); Bt = 12 + Rand() * 6; Init = true;
            return true;
        }

        // grnOk()
        public bool Ok() => Init && lands.LandOpen(8) && CamDist() < 30 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 14;

        // grnPuff(x, y, z, n, sp, up)
        void Puff(double x, double y, double z, int n, double sp, double up)
        {
            for (int i = 0; i < n; i++)
            {
                if (S.Count >= NS) S.RemoveAt(0);
                double a = Rand() * 6.283, v = sp * (.4 + Rand() * .6);
                var p = new Splash { X = x, Y = y, Z = z, Vx = Math.Cos(a) * v, Vz = Math.Sin(a) * v };
                p.Vy = up * (.6 + Rand() * .6); p.Age = 0; p.Life = .9 + Rand() * .5; p.Sz = .7 + Rand() * .7;
                S.Add(p);
            }
        }

        // grnBreach() (G.grnBreach): false when there are no whales («Нет гринд») or one is already leaping («Гринда уже прыгает»)
        public bool Breach()
        {
            if (!Init) return false;
            foreach (var w in A) if (w.St == Doing.Breach) return false;
            var L = A.FindAll(w => w.Q < 2);
            var e = L[(int)Math.Floor(Rand() * L.Count)];
            e.St = Doing.Breach; e.Bu = 0; e.Splashed = false; Breaches++; Bt = 22 + Rand() * 10;
            Puff(e.X, LandShape.WATER + .02, e.Z, 10, .5, 1.1); R.Add(new Ring { X = e.X, Z = e.Z, Age = 0 }); Splashes++;
            return true;
        }

        void Hide() { Shown = false; NWhale = NSplash = NRing = 0; }

        // updateGrn512(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt), W = LandShape.WATER;
            if (!lands.LandOpen(8)) { if (Init) { Init = false; K = 0; } Hide(); return; }
            if ((Chk -= d) <= 0) { Chk = 8; if (!Init) Site(); }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Hide(); return; }
            double kk = K;
            bool near = CamDist() < 24 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 10;
            if (!Hold)
            {
                Tt += d; Th += d * .45 / 2;
                if ((Bt -= d) <= 0) Breach();
                foreach (var w in A)
                {
                    double a = Th + w.Da * Spread, r = 2 + w.Dr;
                    w.X = X + Math.Cos(a) * r; w.Z = Z + Math.Sin(a) * r; w.H = a + 1.571; w.Tb += d * (w.St == Doing.Breach ? 2 : 4.5);
                    if (w.St == Doing.Breach)
                    {
                        w.Bu += d;
                        double q = Math.Min(1, w.Bu / 1.6), up = Math.Sin(Math.PI * q);
                        w.Y = W - .35 + .95 * up; w.Pitch = 1.25 - 2.1 * q; w.Roll = 1.4 * Math.Max(0, q - .45) / .55;
                        if (q > .85 && !w.Splashed)
                        {
                            w.Splashed = true; Puff(w.X, W + .02, w.Z, 16, .8, 1.4); R.Add(new Ring { X = w.X, Z = w.Z, Age = 0 }); Splashes++;
                            if (near) Tone?.Invoke(90, .35, .05, "sine", -40, 0);
                            if (!Said && near && kk > .5)
                            {
                                Said = true;
                                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
                            }
                        }
                        MaxY = Math.Max(MaxY, w.Y - W);
                        if (w.Bu >= 1.6) { w.St = Doing.Swim; w.U = 0; w.Roll = 0; }
                    }
                    else
                    {
                        w.U += d;
                        if (w.U >= w.P) { w.U = 0; w.Blown = false; }
                        double sw = w.U < 1.8 ? w.U / 1.8 : -1;
                        if (sw >= 0)
                        {
                            w.Y = W - .32 + .3 * Math.Sin(Math.PI * sw) * w.S; w.Pitch = .35 * Math.Cos(Math.PI * sw);
                            if (sw > .3 && !w.Blown)
                            {
                                w.Blown = true; Blows++;
                                double hx = w.X + Math.Cos(w.H) * .32 * w.S, hz = w.Z + Math.Sin(w.H) * .32 * w.S;
                                Puff(hx, W + .05, hz, 7, .08, .9);
                            }
                            if (sw > .4 && sw < .6) Surf++;
                        }
                        else { w.Y += (W - .32 - w.Y) * Math.Min(1, d * 3); w.Pitch *= Math.Max(0, 1 - d * 3); }
                    }
                    MinDep = Math.Min(MinDep, W - land.Below(w.X, w.Z)); MaxOff = Math.Max(MaxOff, TerraMath.JsHypot(w.X - X, w.Z - Z));
                }
                foreach (var p in S) { p.Age += d; p.X += p.Vx * d; p.Z += p.Vz * d; p.Y += p.Vy * d; p.Vy -= 1.6 * d; }
                S = S.FindAll(p => p.Age < p.Life && p.Y > W - .05);
                foreach (var g in R) g.Age += d;
                R = R.FindAll(g => g.Age < 1.6);
            }
            Shown = true;
            int n = 0;
            foreach (var w in A)
            {
                double sc = SIZE * w.S * kk;
                Compose(w.X, w.Y, w.Z, w.Roll, -w.H, w.Pitch, sc); var body = m.Clone() as double[];
                Array.Copy(m, M[n * 3], 16);
                Move(.06, .11, 0); Scale(1, w.Fin, 1); Array.Copy(m, M[n * 3 + 1], 16);
                Array.Copy(body, m, 16); Move(-.6, 0, 0); TurnZ(.25 * Math.Sin(w.Tb)); Array.Copy(m, M[n * 3 + 2], 16);
                n++;
            }
            NWhale = n;
            int ns = 0;
            foreach (var p in S)
            {
                if (ns >= NS) break;
                double f = 1 - p.Age / p.Life, sz = p.Sz * kk * (.6 + .6 * (1 - f));
                var o = SplashAt[ns++]; o[0] = p.X; o[1] = p.Y; o[2] = p.Z; o[3] = sz;
            }
            NSplash = ns;
            int nr = 0;
            foreach (var g in R)
            {
                if (nr >= NR) break;
                double gs = .15 + .5 * g.Age;
                var o = RingAt[nr++]; o[0] = g.X; o[1] = W + .012; o[2] = g.Z; o[3] = gs * kk;
            }
            NRing = nr;
        }
    }
}
