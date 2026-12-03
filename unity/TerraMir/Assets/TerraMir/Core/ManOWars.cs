// Portuguese man o' war off the atoll (step U365), the prototype's updateFzl488 (FZL, fzlLoop, fzlSite, fzlOk, fzlGust): each time
// the lagoon's cells change (and while there is none yet), the place is looked for: sea points on a .5 grid within 15 of the
// lagoon's middle that are open sea (as the tropicbirds'), .8 deep or more, 2.5–7 from the nearest atoll ground over the water (as
// the barracudas'), 3.5 from the spinner dolphins and the sunfish, 4 from the tuna, the shearwaters and the sailfish, 3 from the
// squid, the barracudas, the tropicbirds' dive point and the yellow tangs, with all 16 points of the drift loop (an ellipse 1.3 by
// .7, turned) in the sea .6 deep or more; the nearest 4.5 from the ground first. Seven floats (a pale blue bladder with a pink-violet
// crest and a blue frill, four dark blue tentacles under the water) ride round the loop (.05 a second), each with its own offset,
// bobbing and rocking. Every 10–15 s (or on Gust()) a gust heels them all over (up to .5) and swings them .4 round with little
// rings; every third gust one float rolls right over (1 s) and rights itself. Shown with the reef, the view under 30 and the place
// within 14 of it; it fades in and out. The chronicle and a message on the first gust seen near. Looks only.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class ManOWars
    {
        public const string CHRON = "fzl488";       // «У атолла по морю плыла целая флотилия физалий — голубых пузырей с розовыми гребнями; налетел ветер, и они разом накренились и развернулись, а одна перекатилась через бок»
        public const string SEEN_T = "Флотилия физалий у атолла";
        public const double SIZE = 1.3;             // FZL_S
        public const int N = 7, NR = 14;            // FZL_N; rings
        public const int SPRAY = 0xf4fbff;          // the rings' colour (unlit, at .7, see-through)
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.fzlHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public sealed class Float { public int Q; public double Ph, Ox, Oz, H, Hl, Roll = -1, X, Z; }
        public sealed class Ring { public double X, Z, T; }

        // FZL
        public double K, X, Z, Dep, Ml, La, Th, T = 8, U, MaxOff, MinDep = 9, MaxHeel, Tt;
        public int Sites, Gn, Rq = -1, Gusts, Rolls, Laps;
        public bool Init, Said, Gusting;            // Gusting: FZL.st is 'gust'
        public List<Float> F = new List<Float>();
        public List<Ring> R = new List<Ring>();
        public readonly int[] Why = new int[6];     // FZL.why: points, sea, deep, by the ground, off the other scenes, loop
        // drawn while Shown: NFloat floats at FloatAt [x, y, z, turn about y, about z, about x, size] (Euler YZX), each bladder with
        // its crest; its tentacles at TentAt (the same layout); NRing rings at RingAt [x, y, z, size xz, size y]
        public bool Shown;
        public int NFloat, NRing;
        public readonly double[][] FloatAt = new double[N][], TentAt = new double[N][], RingAt = new double[NR][];
        List<int> seen;                             // FZL.ref
        readonly LandShape land; readonly CoralReef krl; readonly Tropicbirds ftn; readonly Barracudas brc; readonly SpinnerDolphins vrt; readonly Sunfish mol; readonly Tuna tun;
        readonly Shearwaters brv; readonly Sailfish slf; readonly Squid sqd; readonly YellowTangs tng;

        public ManOWars(LandShape land, CoralReef krl, Tropicbirds ftn, Barracudas brc, SpinnerDolphins vrt, Sunfish mol, Tuna tun, Shearwaters brv, Sailfish slf, Squid sqd, YellowTangs tng, int seed = 488)
        {
            this.land = land; this.krl = krl; this.ftn = ftn; this.brc = brc; this.vrt = vrt; this.mol = mol; this.tun = tun; this.brv = brv; this.slf = slf; this.sqd = sqd; this.tng = tng;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) { FloatAt[k] = new double[7]; TentAt[k] = new double[7]; }
            for (int k = 0; k < NR; k++) RingAt[k] = new double[5];
        }

        double Depth(double x, double z) => LandShape.WATER - land.SampleY(x, z);

        // fzlLoop(th, la, x, z): a point on the drift loop [x, z]
        public static double[] Loop(double th, double la, double x, double z)
        {
            double c = Math.Cos(la), s = Math.Sin(la), a = Math.Cos(th) * 1.3, b = Math.Sin(th) * .7;
            return new[] { x + a * c - b * s, z + a * s + b * c };
        }

        bool Wet(double x, double z, double dp) => land.Inb((int)Math.Floor(x), (int)Math.Floor(z)) && ftn.Sea(x, z) && Depth(x, z) >= dp;

        // fzlSite()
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
            if (sqd.Init) P.Add(new[] { sqd.X, sqd.Z, 3 });
            if (brc.Init) P.Add(new[] { brc.X, brc.Z, 3 });
            if (ftn.Init) P.Add(new[] { ftn.Sx, ftn.Sz, 3 });
            if (tng.Init) P.Add(new[] { tng.X, tng.Z, 3 });
            for (int b = -30; b <= 30; b++)
                for (int a = -30; a <= 30; a++)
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
                    if (ml < 2.5 || ml > 7) continue;
                    Why[3]++;
                    if (P.Any(p => TerraMath.JsHypot(x - p[0], z - p[1]) < p[2])) continue;
                    Why[4]++;
                    double la = TerraMath.Hash(x * .6, z * .8) * 3.14; bool ok = true;
                    for (int q = 0; q < 16 && ok; q++) { var p = Loop(q * .3927, la, x, z); if (!Wet(p[0], p[1], .6)) ok = false; }
                    if (!ok) continue;
                    Why[5]++;
                    double sc = Math.Abs(ml - 4.5) + .01 * TerraMath.Hash(x * 2.3, z * 1.7);
                    if (sc < bs) { bs = sc; best = new[] { x, z, dp, ml, la }; }
                }
            if (best == null) { Init = false; return false; }   // «Нет места для физалий»
            X = best[0]; Z = best[1]; Dep = best[2]; Ml = best[3]; La = best[4]; Th = 0;
            F = Enumerable.Range(0, N).Select(q => new Float { Q = q, Ph = q * .9, Ox = Math.Cos(q * 2.4) * (.12 + .05 * q), Oz = Math.Sin(q * 2.4) * (.1 + .04 * q), H = TerraMath.Hash(q, 1.7) * 6.283 }).ToList();
            R = new List<Ring>(); Gusting = false; T = 8; Gn = 0; Init = true;
            return true;
        }

        public bool Ok() => Init && krl.Ok() && CamDist() < 30 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 14;   // fzlOk

        // fzlGust() (G.fzlGust): false with no floats («Нет физалий») or with a gust already blowing («Ветер уже дует»)
        public bool Gust()
        {
            if (!Init || Gusting) return false;
            Gusting = true; U = 0; Gusts++; Gn++;
            Rq = Gn % 3 == 0 ? (int)Math.Floor(Rand() * N) : -1;
            foreach (var f in F) if (R.Count < NR) R.Add(new Ring { X = f.X, Z = f.Z, T = 0 });
            return true;
        }

        void Hide() { Shown = false; NFloat = NRing = 0; }

        // updateFzl488(dt, t)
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
                Tt += d; double tt = Tt, th0 = Th; Th += .05 * d;
                if (Math.Floor(Th / 6.283) > Math.Floor(th0 / 6.283)) Laps++;
                double g = 0;
                if (!Gusting) { if ((T -= d) <= 0) { T = 10 + Rand() * 5; Gust(); } }
                else
                {
                    U += d; g = U < .4 ? U / .4 : Math.Max(0, 1 - (U - .4) / 1.4);
                    if (!Said && near && K > .5 && U > .3) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                    if (U >= 1.8) { Gusting = false; U = 0; }
                }
                var c = Loop(Th, La, X, Z);
                foreach (var f in F)
                {
                    f.X = c[0] + f.Ox + Math.Sin(tt * .3 + f.Ph) * .04; f.Z = c[1] + f.Oz + Math.Cos(tt * .27 + f.Ph) * .04;
                    f.Hl = .5 * g * (.8 + .2 * Math.Sin(f.Ph)); if (Gusting && U < 1.2) f.H += .4 / 1.2 * d;
                    if (Gusting && f.Q == Rq && f.Roll < 0 && U > .3) { f.Roll = 0; Rq = -1; }
                    if (f.Roll >= 0)
                    {
                        f.Roll += d;
                        if (f.Roll >= 1) { f.Roll = -1; Rolls++; if (R.Count < NR) R.Add(new Ring { X = f.X, Z = f.Z, T = 0 }); }
                    }
                    MaxHeel = Math.Max(MaxHeel, f.Hl); MaxOff = Math.Max(MaxOff, TerraMath.JsHypot(f.X - X, f.Z - Z)); MinDep = Math.Min(MinDep, Depth(f.X, f.Z));
                }
                foreach (var r in R) r.T += d;
                R.RemoveAll(r => !(r.T < 1));
            }
            Shown = true;
            int n = 0; double t2 = Tt;
            foreach (var f in F)
            {
                double rl = (f.Roll >= 0 ? f.Roll * 6.283 : 0) + f.Hl + .08 * Math.Sin(t2 * 1.6 + f.Ph), y = W0 + .03 + .01 * Math.Sin(t2 * 2 + f.Ph);
                var o = FloatAt[n]; o[0] = f.X; o[1] = y; o[2] = f.Z; o[3] = -f.H; o[4] = .05 * Math.Sin(t2 * 1.3 + f.Ph); o[5] = rl; o[6] = S;
                var p = TentAt[n]; p[0] = f.X; p[1] = y; p[2] = f.Z; p[3] = -f.H; p[4] = .12 * Math.Sin(t2 * .7 + f.Ph); p[5] = .15 * Math.Sin(t2 * .8 + f.Ph); p[6] = S;
                n++;
            }
            NFloat = n;
            n = 0;
            foreach (var r in R)
            {
                double sc = K * (.06 + .2 * r.T);
                var o = RingAt[n++]; o[0] = r.X; o[1] = W0 + .01; o[2] = r.Z; o[3] = sc; o[4] = Math.Max(.05, 1 - r.T) * sc;
            }
            NRing = n;
        }
    }
}
