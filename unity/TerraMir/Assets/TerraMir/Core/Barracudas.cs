// Barracudas off the atoll's reef (step U339), the prototype's updateBrc462 (BRC, brcLand, brcSite, brcRing, brcOk, brcBait): each
// time the lagoon's cells change (and while there is none yet), the place is looked for: sea points on a .5 grid within 9 of the
// lagoon's middle that are open sea (as the tropicbirds', outside the lagoon and the atoll's ground), .9 deep or more, 1.2–2.6 from
// the nearest atoll ground over the water, 2.5 from the tropicbirds' dive point, with 8 points .9 out .7 deep or more; the sardines'
// ways in (12 directions) are those with open sea 1.2–3.2 out. Nearest to 1.8 from the ground first. 14 barracudas (silver, a dark
// back and bars, a pointed jaw) mill in a ring (.35–.55 across, at three depths, .4 a second round). Every 20–30 s (or on Bait())
// a ball of 24 sardines swims in .45/s from 3.2 out; within 1.5 of the ring the barracudas strike (1.5/s at the ball), the
// sardines scatter (1–1.6/s, fading in 1.6 s), and after 1.2 s the barracudas swim back (.8/s) and mill again. Shown with the reef;
// it fades in and out. The chronicle and a message on the first strike seen near. Looks and sound.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class Barracudas
    {
        public const string CHRON = "brc462";       // «У рифа атолла стая барракуд кружила в воде, а потом разом бросилась на косяк сардин»
        public const string SEEN_T = "Барракуды бросились на сардин";
        public const double SIZE = 1.6;             // BRC_S
        public const int NF = 14, NS = 24;          // barracudas, sardines
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.brcHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public enum Doing { Mill, Strike, Reform }
        public sealed class Fish { public double Th, R, Yl, Ph, X, Y, Z, H, Ox, Oz; }
        public sealed class Sardine { public double Ox, Oz, Oy, Vx, Vy, Vz, L = 1, H, X, Y, Z; public bool Free; }
        public sealed class Ball { public bool On; public double X, Z, Tx, Tz, H; }

        // BRC
        public double K, X, Z, Dep, Ml, T, Bt = 20, MinDep = 9, MaxTop = -9, Tt;
        public int Sites, Baits, Strikes;
        public bool Init, Said;
        public Doing St;
        public List<double> Ba = new List<double>();    // the sardines' ways in
        public List<Fish> F = new List<Fish>();
        public List<Sardine> S = new List<Sardine>();
        public readonly Ball C = new Ball();            // BRC.sc
        public readonly int[] Why = new int[7];     // BRC.why: points, sea, deep, by the ground, off the dive point, ring, ways in
        // drawn while Shown: NFish barracudas at FishAt [x, y, z, turn about y, size]; NSard sardines at SardAt [x, y, z, turn about
        // y, size]
        public bool Shown;
        public int NFish, NSard;
        public readonly double[][] FishAt = new double[NF][], SardAt = new double[NS][];
        List<int> seen;                             // BRC.ref
        readonly LandShape land; readonly CoralReef krl; readonly Tropicbirds ftn;

        public Barracudas(LandShape land, CoralReef krl, Tropicbirds ftn, int seed = 462)
        {
            this.land = land; this.krl = krl; this.ftn = ftn;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < NF; k++) FishAt[k] = new double[5];
            for (int k = 0; k < NS; k++) SardAt[k] = new double[5];
        }

        // brcLand(): the atoll's cells whose ground is over the water, within 11 of the lagoon's middle (the squid's too)
        public List<double[]> LandPts()
        {
            var c0 = krl.Lc; var L = new List<double[]>();
            for (int j = (int)Math.Floor(c0[1] - 11); j <= c0[1] + 11; j++)
                for (int i = (int)Math.Floor(c0[0] - 11); i <= c0[0] + 11; i++)
                    if (land.Inb(i, j) && land.SampleY(i + .5, j + .5) > LandShape.WATER) L.Add(new[] { i + .5, j + .5 });
            return L;
        }

        // brcSite()
        void Site()
        {
            Sites++;
            double bs = 1e9; double[] best = null; List<double> bestBa = null;
            Array.Clear(Why, 0, Why.Length);
            var c0 = krl.Lc; var LD = LandPts();
            for (int b = -18; b <= 18; b++)
                for (int a = -18; a <= 18; a++)
                {
                    double x = c0[0] + a * .5, z = c0[1] + b * .5;
                    Why[0]++;
                    if (!ftn.Sea(x, z)) continue;
                    Why[1]++;
                    double dp = LandShape.WATER - land.SampleY(x, z);
                    if (dp < .9) continue;
                    Why[2]++;
                    double ml = 99; foreach (var p in LD) ml = Math.Min(ml, TerraMath.JsHypot(p[0] - x, p[1] - z));
                    if (ml < 1.2 || ml > 2.6) continue;
                    Why[3]++;
                    if (ftn.Init && TerraMath.JsHypot(x - ftn.Sx, z - ftn.Sz) < 2.5) continue;
                    Why[4]++;
                    bool ok = true;
                    for (int q = 0; q < 8 && ok; q++)
                    {
                        double t = q * .785, px = x + Math.Cos(t) * .9, pz = z + Math.Sin(t) * .9;
                        if (!ftn.Sea(px, pz) || LandShape.WATER - land.SampleY(px, pz) < .7) ok = false;
                    }
                    if (!ok) continue;
                    Why[5]++;
                    var ba = new List<double>();
                    for (int q = 0; q < 12; q++)
                    {
                        double t = q * .5236; bool g = true;
                        foreach (double r in new[] { 1.2, 1.8, 2.5, 3.2 }) if (!ftn.Sea(x + Math.Cos(t) * r, z + Math.Sin(t) * r)) g = false;
                        if (g) ba.Add(t);
                    }
                    if (ba.Count == 0) continue;
                    Why[6]++;
                    double sc = Math.Abs(ml - 1.8) - .02 * ba.Count + .01 * TerraMath.Hash(x * 1.3, z * 2.1);
                    if (sc < bs) { bs = sc; best = new[] { x, z, dp, ml }; bestBa = ba; }
                }
            if (best == null) { Init = false; return; }   // «Нет места для барракуд»
            X = best[0]; Z = best[1]; Dep = best[2]; Ml = best[3]; Ba = bestBa;
            F = new List<Fish>();
            for (int i = 0; i < NF; i++) F.Add(new Fish { Th = i * .449 + (i % 3) * .3, R = .35 + .2 * ((i * .618) % 1), Yl = LandShape.WATER - .16 - .1 * (i % 3), Ph = i * 1.7 });
            foreach (var f in F) { var p = Ring(f); f.X = p[0]; f.Y = p[1]; f.Z = p[2]; f.H = f.Th + 1.571; }
            S = new List<Sardine>(); C.On = false; St = Doing.Mill; Bt = 20 + Rand() * 10; Init = true;
        }

        // brcRing(f): its place in the ring now
        double[] Ring(Fish f)
        {
            double r = f.R + .04 * Math.Sin(Tt * .7 + f.Ph);
            return new[] { X + Math.Cos(f.Th) * r, f.Yl + .02 * Math.Sin(Tt * 1.1 + f.Ph), Z + Math.Sin(f.Th) * r };
        }

        public bool Ok() => Init && krl.Ok();   // brcOk

        // brcBait() (G.brcBait): false when there are no barracudas or the sardines are already here
        public bool Bait()
        {
            if (!Init) return false;                // «Нет барракуд»
            if (C.On || St != Doing.Mill) return false;   // «Сардины уже здесь»
            double a = Ba[(int)Math.Floor(Rand() * Ba.Count)];
            C.On = true; C.X = X + Math.Cos(a) * 3.2; C.Z = Z + Math.Sin(a) * 3.2; C.Tx = X + Math.Cos(a) * 1; C.Tz = Z + Math.Sin(a) * 1; C.H = a + Math.PI;
            S = new List<Sardine>();
            for (int q = 0; q < NS; q++)
            {
                double u = Rand() * 6.283, v = Rand();
                var p = new Sardine { Ox = Math.Cos(u) * .18 * Math.Sqrt(v), Oz = Math.Sin(u) * .18 * Math.Sqrt(v) };
                p.Oy = (Rand() - .5) * .08; p.H = a + Math.PI; S.Add(p);
            }
            Baits++;
            return true;
        }

        // a fish's step toward (tx, ty, tz) at sp, turning to its way; true when there
        static bool Mv(Fish f, double tx, double ty, double tz, double sp, double d)
        {
            double dx = tx - f.X, dy = ty - f.Y, dz = tz - f.Z, L = TerraMath.JsHypot(dx, dy, dz);
            if (L < .02) return true;
            double v = Math.Min(L, sp * d); f.X += dx / L * v; f.Y += dy / L * v; f.Z += dz / L * v;
            if (TerraMath.JsHypot(dx, dz) > .005) { double dh = Math.Atan2(dz, dx) - f.H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); f.H += dh * Math.Min(1, d * 8); }
            return false;
        }

        // updateBrc462(dt, t)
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
            if (!(K > 0) || !Init) { Shown = false; NFish = NSard = 0; return; }
            double Sz = SIZE * K, by = LandShape.WATER - .22;
            bool near = CamDist() < 24 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 10;
            if (!Hold)
            {
                Tt += d;
                foreach (var f in F) f.Th += (.4 + .05 * (f.R < .45 ? 1 : 0)) * d;
                if (St == Doing.Mill)
                {
                    foreach (var f in F) { var p = Ring(f); f.X = p[0]; f.Y = p[1]; f.Z = p[2]; f.H = f.Th + 1.571; }
                    if (!C.On && (Bt -= d) <= 0) { Bt = 20 + Rand() * 10; Bait(); }
                }
                else if (St == Doing.Strike)
                {
                    T += d;
                    foreach (var f in F) Mv(f, C.X + f.Ox, by + (f.Yl - (LandShape.WATER - .26)) * .5, C.Z + f.Oz, 1.5, d);
                    if (T > 1.2) { St = Doing.Reform; T = 0; }
                }
                else
                {
                    T += d; bool done = true;
                    foreach (var f in F) { var p = Ring(f); if (!Mv(f, p[0], p[1], p[2], .8, d)) done = false; }
                    if (done || T > 8) St = Doing.Mill;
                }
                if (C.On)
                {
                    double dx = C.Tx - C.X, dz = C.Tz - C.Z, L = TerraMath.JsHypot(dx, dz);
                    if (St == Doing.Mill && L > .02) { double v = Math.Min(L, .45 * d); C.X += dx / L * v; C.Z += dz / L * v; }
                    if (St == Doing.Mill && TerraMath.JsHypot(C.X - X, C.Z - Z) < 1.5)
                    {
                        St = Doing.Strike; T = 0; Strikes++;
                        foreach (var f in F) { double u = Rand() * 6.283; f.Ox = Math.Cos(u) * .2; f.Oz = Math.Sin(u) * .2; }
                        foreach (var p in S)
                        {
                            double ux = p.Ox != 0 ? p.Ox : .01, uz = p.Oz, L2 = TerraMath.JsHypot(ux, uz), sp = 1 + Rand() * .6;
                            if (L2 == 0) L2 = 1;
                            p.Free = true; p.Vx = ux / L2 * sp; p.Vz = uz / L2 * sp; p.Vy = (Rand() - .3) * .15; p.X = C.X + p.Ox; p.Y = by + p.Oy; p.Z = C.Z + p.Oz; p.H = Math.Atan2(p.Vz, p.Vx);
                        }
                        if (near) Tone?.Invoke(700, .08, .015, "triangle", 400, 0);
                        if (!Said && near && K > .5) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                    }
                    foreach (var p in S) if (p.Free) { p.L -= d / 1.6; p.X += p.Vx * d; p.Y = Math.Min(LandShape.WATER - .08, p.Y + p.Vy * d); p.Z += p.Vz * d; }
                    if (S.Count > 0 && S.All(p => p.Free && p.L <= 0)) { S = new List<Sardine>(); C.On = false; }
                }
                foreach (var f in F) { MinDep = Math.Min(MinDep, f.Y - land.SampleY(f.X, f.Z)); MaxTop = Math.Max(MaxTop, f.Y - LandShape.WATER); }
            }
            Shown = true;
            int n = 0;
            foreach (var f in F)
            {
                if (n >= NF) break;
                double wag = .12 * Math.Sin(Tt * (St == Doing.Strike ? 14 : 5) + f.Ph); var o = FishAt[n++];
                o[0] = f.X; o[1] = f.Y; o[2] = f.Z; o[3] = -(f.H + wag); o[4] = Sz;
            }
            NFish = n; n = 0;
            if (C.On)
                foreach (var p in S)
                {
                    if (n >= NS) break;
                    double f = K * Math.Max(0, Math.Min(1, p.L * 1.5));
                    if (f <= 0) continue;
                    double sw = Math.Sin(Tt * 3 + p.Ox * 20); var o = SardAt[n++];
                    if (p.Free) { o[0] = p.X; o[1] = p.Y; o[2] = p.Z; }
                    else { o[0] = C.X + p.Ox + .03 * sw; o[1] = by + p.Oy; o[2] = C.Z + p.Oz + .03 * Math.Cos(Tt * 3 + p.Oz * 20); }
                    o[3] = -(p.Free ? p.H : C.H + .2 * sw); o[4] = SIZE * f;
                }
            NSard = n;
        }
    }
}
