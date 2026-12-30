// Hammerhead sharks off the atoll (step U369), the prototype's updateHmr492 (HMR, hmrSite, hmrOk, hmrTurn): each time the lagoon's
// cells change and there is none yet, the place is looked for: points on a .5 grid within 15 of the lagoon's middle in the open sea
// (as the tropicbirds'), 1 deep or more, 3–8 from the nearest atoll ground over the water (as the barracudas'), 3.5 from the
// spinner dolphins and the sunfish, 4 from the tuna, the shearwaters, the sailfish and the men-of-war, 3 from the squid, the
// barracudas, the tropicbirds' dive point, the yellow tangs and every point of the wrasse's path; all 16 points 1.5 round it at sea
// .8 deep or more; nearer 5.5 from the ground first. Six hammerheads (a light grey back, a pale belly, a wide flat hammer with the
// eyes at its tips, a tall dorsal fin, the tail sweeping) circle 1.1 out (±.2 each) at .22 rad a second, .3 rad apart; three swim
// .08 under the surface with their tall fins out, leaving little rings, three .17 under. Every 14–20 s (or on Turn()) the school
// wheels round: the circling slows, stops and runs the other way (3 s) while each shark swings its heading round (1.6 rad a
// second). Shown with the reef, the view under 30 and the place within 14 of it; it fades in and out. The chronicle and a message
// on the first turn seen near. Looks only.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class HammerheadSharks
    {
        public const string CHRON = "hmr492";       // «У атолла под самой поверхностью кружила стая акул-молотов с широкими плоскими головами; их высокие плавники резали воду, а потом вся стая разом развернулась и поплыла в другую сторону»
        public const string SEEN_T = "Стая акул-молотов разворачивается";
        public const double SIZE = 1.5;             // HMR_S
        public const int N = 6, NR = 24;            // HMR_N; the rings at most
        public const int SPRAY = 0xf4fbff;          // the rings' colour (at .7, see-through)
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.hmrHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public sealed class Shark { public int Q; public double Da, Dr, Dy, Ph, X, Z, Y, H, Wt; }
        public sealed class Ring { public double X, Z, T; }

        // HMR
        public double K, X, Z, Dep, Ml, Th, W = .22, T = 12, U, MaxOff, MinDep = 9, Tt;
        public int Sites, Dir = 1, Turns, Laps, Wakes;
        public bool Init, Said, Turning;            // Turning: HMR.st is 'turn'
        public List<Shark> A = new List<Shark>();
        public List<Ring> R = new List<Ring>();
        public readonly int[] Why = new int[6];     // HMR.why: points, sea, deep, by the ground, off the other scenes, a ring at sea
        // drawn while Shown: NShark sharks at SharkAt [x, y, z, turn about y, size], each tail on its shark moved .25 back and turned
        // TailAt[k] about y; NRing rings at RingAt [x, y, z, size, size y], see-through
        public bool Shown;
        public double Spread = 1;                   // step U1138: how much further apart they swim round their circle than on the page, where one swam in another
        public int NShark, NRing;
        public readonly double[][] SharkAt = new double[N][], RingAt = new double[NR][];
        public readonly double[] TailAt = new double[N];
        List<int> seen;                             // HMR.ref
        readonly LandShape land; readonly CoralReef krl; readonly Tropicbirds ftn; readonly Barracudas brc; readonly SpinnerDolphins vrt; readonly Sunfish mol;
        readonly Tuna tun; readonly Shearwaters brv; readonly Sailfish slf; readonly ManOWars fzl; readonly Squid sqd; readonly YellowTangs tng; readonly HumpheadWrasse npl;

        public HammerheadSharks(LandShape land, CoralReef krl, Tropicbirds ftn, Barracudas brc, SpinnerDolphins vrt, Sunfish mol, Tuna tun, Shearwaters brv, Sailfish slf,
            ManOWars fzl, Squid sqd, YellowTangs tng, HumpheadWrasse npl, int seed = 492)
        {
            this.land = land; this.krl = krl; this.ftn = ftn; this.brc = brc; this.vrt = vrt; this.mol = mol; this.tun = tun; this.brv = brv; this.slf = slf;
            this.fzl = fzl; this.sqd = sqd; this.tng = tng; this.npl = npl;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) SharkAt[k] = new double[5];
            for (int k = 0; k < NR; k++) RingAt[k] = new double[5];
        }

        double Depth(double x, double z) => LandShape.WATER - land.Below(x, z);
        bool In(double x, double z) => land.Inb((int)Math.Floor(x), (int)Math.Floor(z));

        // hmrSite()
        public bool Site()
        {
            Sites++;
            double bs = 1e9; double[] best = null;
            Array.Clear(Why, 0, Why.Length);
            var c0 = krl.Lc;
            if (c0 == null) { Init = false; return false; }   // «Нет атолла»
            var LD = brc.LandPts();
            var P = new List<double[]>();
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
                    if (!In(x, z)) continue;
                    Why[0]++;
                    if (!ftn.Sea(x, z)) continue;
                    Why[1]++;
                    double dp = Depth(x, z);
                    if (dp < 1) continue;
                    Why[2]++;
                    double ml = 99; foreach (var p in LD) ml = Math.Min(ml, TerraMath.JsHypot(p[0] - x, p[1] - z));
                    if (ml < 3 || ml > 8) continue;
                    Why[3]++;
                    if (P.Any(p => TerraMath.JsHypot(x - p[0], z - p[1]) < p[2])) continue;
                    Why[4]++;
                    bool ok = true;
                    for (int q = 0; q < 16 && ok; q++)
                    {
                        double t = q * .3927, px = x + Math.Cos(t) * 1.5, pz = z + Math.Sin(t) * 1.5;
                        if (!In(px, pz) || !ftn.Sea(px, pz) || Depth(px, pz) < .8) ok = false;
                    }
                    if (!ok) continue;
                    Why[5]++;
                    double sc = Math.Abs(ml - 5.5) + .01 * TerraMath.Hash(x * 2.1, z * 1.3);
                    if (sc < bs) { bs = sc; best = new[] { x, z, dp, ml }; }
                }
            if (best == null) { Init = false; return false; }   // «Нет места для акул-молотов»
            X = best[0]; Z = best[1]; Dep = best[2]; Ml = best[3]; Th = 0; W = .22; Dir = 1;
            A = new List<Shark>();
            for (int q = 0; q < N; q++) A.Add(new Shark { Q = q, Da = -q * .3, Dr = (q % 3 - 1) * .2, Dy = q % 2 == 1 ? -.17 : -.08, Ph = q * 1.3, Wt = Rand() * .5 });
            foreach (var s in A) { double a = Th + s.Da * Spread, r = 1.1 + s.Dr; s.X = X + Math.Cos(a) * r; s.Z = Z + Math.Sin(a) * r; s.H = a + 1.571; }
            R = new List<Ring>(); Turning = false; T = 12; Init = true;
            return true;
        }

        public bool Ok() => Init && krl.Ok() && CamDist() < 30 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 14;   // hmrOk

        // hmrTurn() (G.hmrTurn): false with no sharks («Нет акул-молотов») or with the school already turning («Стая уже
        // разворачивается»)
        public bool Turn()
        {
            if (!Init || Turning) return false;
            Turning = true; U = 0; Turns++; Dir = -Dir;
            return true;
        }

        void Hide() { Shown = false; NShark = NRing = 0; }

        // updateHmr492(dt, t)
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
                Tt += d; double tt = Tt;
                if (!Turning) { W += (.22 * Dir - W) * Math.Min(1, d * 2); if ((T -= d) <= 0) { T = 14 + Rand() * 6; Turn(); } }
                else
                {
                    U += d; double tw = .22 * Dir; W += Math.Max(-.15 * d, Math.Min(.15 * d, tw - W));
                    if (!Said && near && K > .5 && U > 1) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                    if (U >= 3.2) { Turning = false; U = 0; }
                }
                double th0 = Th; Th += W * d;
                if (Math.Floor(Math.Abs(Th) / 6.283) > Math.Floor(Math.Abs(th0) / 6.283)) Laps++;
                foreach (var s in A)
                {
                    double a = Th + s.Da * Spread, r = 1.1 + s.Dr + .05 * Math.Sin(tt * .4 + s.Ph), nx = X + Math.Cos(a) * r, nz = Z + Math.Sin(a) * r, vx = nx - s.X, vz = nz - s.Z;
                    s.X = nx; s.Z = nz; s.Y = W0 + s.Dy + .008 * Math.Sin(tt * 1.5 + s.Ph);
                    double want = W >= 0 ? a + 1.571 : a - 1.571, dh = want - s.H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); s.H += Math.Max(-1.6 * d, Math.Min(1.6 * d, dh));
                    if (s.Dy > -.12 && TerraMath.JsHypot(vx, vz) > .002 && (s.Wt -= d) <= 0)
                    {
                        s.Wt = .45;
                        if (R.Count < NR) { R.Add(new Ring { X = s.X + Math.Cos(s.H) * .04, Z = s.Z + Math.Sin(s.H) * .04 }); Wakes++; }
                    }
                    MaxOff = Math.Max(MaxOff, TerraMath.JsHypot(s.X - X, s.Z - Z)); MinDep = Math.Min(MinDep, s.Y - .06 - land.Below(s.X, s.Z));
                }
                foreach (var g in R) g.T += d;
                R.RemoveAll(g => !(g.T < .8));
            }
            Shown = true;
            int n = 0; double t2 = Tt;
            foreach (var s in A)
            {
                double sw = .1 * Math.Sin(t2 * 2.2 + s.Ph);
                var o = SharkAt[n]; o[0] = s.X; o[1] = s.Y; o[2] = s.Z; o[3] = -(s.H + sw * .4); o[4] = S; TailAt[n] = sw * 3.5; n++;
            }
            NShark = n;
            n = 0;
            foreach (var g in R)
            {
                double sc = K * (.04 + .14 * g.T);
                var o = RingAt[n++]; o[0] = g.X; o[1] = W0 + .01; o[2] = g.Z; o[3] = sc; o[4] = Math.Max(.05, 1 - g.T / .8) * sc;
            }
            NRing = n;
        }
    }
}
