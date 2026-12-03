// A giant clam in the atoll's lagoon (step U337), the prototype's updateTrd460 (TRD, trdPaths, trdSite, trdOk, trdFish, trdJet): each
// time the reef looks at the lagoon again (and kept while in the lagoon) the place is looked for: lagoon points (4×4 per reef cell)
// .45–.85 deep with no coral within .25 (as the seahorses), away from the lagoon's other scenes (as the cleaner station), .8 from
// the station and the seahorses, 3 or more of 8 points .3 out free and 2 or more fish paths (rays 1 long at the clam + .36, in the
// lagoon, .08 over the sand and under the surface, no coral top near); fewest land points 1.2 round, depth nearest .6 and most paths
// first. The clam: two ribbed valves with a scalloped rim, hinged at the bottom, open .45; the blue spotted mantle swells between
// them. Every 12–20 s (or on Fish()) a butterflyfish swims in along a path, hovers, turns and swims out; within .28 of the open
// clam it snaps shut (.25 s), squirts a jet of bubbles from the siphon, waits 2.5 s and opens again over 4 s; idle bubbles now and
// then. Shown with the reef; it fades in and out. The chronicle and a message on the first squirt seen near. Looks and sound.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class GiantClam
    {
        public const string CHRON = "trd460";       // «В лагуне атолла гигантская тридакна захлопнула створки, когда над ней проплыла рыбка, и выпустила струю воды»
        public const string SEEN_T = "Тридакна захлопнулась";
        public const double SIZE = 2;               // TRD_S
        public const int NJ = 18;                   // trdJ's count
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.trdHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public enum Doing { Open, Snap, Shut, Reopen }
        public sealed class Butterfly { public bool On, Back; public double A, U, X, Y, Z, H, Tu; }
        public sealed class Bubble { public double X, Y, Z, Vx, Vy, Vz, L; }

        // TRD
        public double K, X, Z, Y, Dep, Ry, Open = 1, T, Ft = 12, FMin = 9, FTop = -9, Tt;
        public int Sites, Fishes, Snaps, Squirts, Opens;
        public bool Init, Said;
        public Doing St;
        public List<double> Paths = new List<double>();
        public readonly Butterfly F = new Butterfly();
        public List<Bubble> Jet = new List<Bubble>();
        public readonly int[] Why = new int[6];     // TRD.why: points, free, deep enough, far from the others, free round, paths
        List<int> seen;                             // TRD.ref
        // drawn while Shown: the two valves at (X, ValveY, Z) turned Ry + q π about y, sized S, then turned ValveX about x; while
        // MantleShown the mantle at MantleAt [x, y, z, turn about y, size x, y, z]; while FishShown the fish at FishAt [x, y, z, turn
        // about y, size]; NJet bubbles at JetAt [x, y, z, size]
        public bool Shown, MantleShown, FishShown;
        public int NJet;
        public double ValveY, ValveX, S;
        public readonly double[] MantleAt = new double[7], FishAt = new double[5];
        public readonly double[][] JetAt = new double[NJ][];
        readonly LandShape land; readonly CoralReef reef; readonly ReefShark shark; readonly Parrotfish prf; readonly CleanerStation chs; readonly Seahorses kon;

        public GiantClam(LandShape land, CoralReef reef, ReefShark shark, Parrotfish prf, CleanerStation chs, Seahorses kon, int seed = 460)
        {
            this.land = land; this.reef = reef; this.shark = shark; this.prf = prf; this.chs = chs; this.kon = kon;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < NJ; k++) JetAt[k] = new double[4];
        }

        // trdPaths(x, z): the headings of the fish's free paths
        public List<double> FishPaths(double x, double z)
        {
            double cy = land.SampleY(x, z), fy = cy + .36; var o = new List<double>();
            if (LandShape.WATER - fy < .08) return o;
            for (int q = 0; q < 12; q++)
            {
                double a = q * .5236; bool ok = true;
                for (double r = 0; r <= 1.01 && ok; r += .2)
                {
                    double px = x + Math.Cos(a) * r, pz = z + Math.Sin(a) * r;
                    if (!shark.In(px, pz) || land.SampleY(px, pz) > fy - .08) ok = false;
                    else foreach (var p in prf.C) if (TerraMath.JsHypot(p.X - px, p.Z - pz) < .25 && p.Top > fy - .08) { ok = false; break; }
                }
                if (ok) o.Add(a);
            }
            return o;
        }

        // trdSite()
        void Site()
        {
            Sites++;
            double bx = 0, bz = 0, bs = 1e9; List<double> bp = null;
            Array.Clear(Why, 0, Why.Length);
            foreach (int c in reef.Cells)
                for (int sb = 0; sb < 16; sb++)
                {
                    int i = c % land.W, j = c / land.W;
                    double x = i + .125 + .25 * (sb % 4), z = j + .125 + .25 * (sb / 4);
                    Why[0]++;
                    if (!kon.Free(x, z, .25)) continue;
                    Why[1]++;
                    double dp = LandShape.WATER - land.SampleY(x, z);
                    if (dp < .45 || dp > .85) continue;
                    Why[2]++;
                    if (!chs.Far(x, z) || chs.Init && TerraMath.JsHypot(x - chs.X, z - chs.Z) < .8 || kon.Init && TerraMath.JsHypot(x - kon.X, z - kon.Z) < .8) continue;
                    Why[3]++;
                    int fr = 0;
                    for (int q = 0; q < 8; q++) { double a = q * .785; if (kon.Free(x + Math.Cos(a) * .3, z + Math.Sin(a) * .3, .2)) fr++; }
                    if (fr < 3) continue;
                    Why[4]++;
                    var pa = FishPaths(x, z);
                    if (pa.Count < 2) continue;
                    Why[5]++;
                    int ln = 0;
                    for (int q = 0; q < 8; q++) { double a = q * .785; if (!shark.In(x + Math.Cos(a) * 1.2, z + Math.Sin(a) * 1.2)) ln++; }
                    double sc = ln + Math.Abs(dp - .6) - .1 * pa.Count + .01 * TerraMath.Hash(x * 1.7, z * 2.3);
                    if (sc < bs) { bs = sc; bx = x; bz = z; bp = pa; }
                }
            if (bp == null) { Init = false; return; }   // «Нет места для тридакны»
            X = bx; Z = bz; Y = land.SampleY(bx, bz); Dep = LandShape.WATER - Y; Paths = bp; Ry = TerraMath.Hash(bx * 3.1, bz * 1.9) * 3.1416;
            Open = 1; St = Doing.Open; F.On = false; Ft = 12 + Rand() * 8; Jet = new List<Bubble>(); Init = true;
        }

        public bool Ok() => Init && reef.Ok();   // trdOk

        // trdFish() (G.trdFish): false when there is no clam, the fish is already swimming or it has no path
        public bool Fish()
        {
            if (!Init) return false;                // «Нет тридакны»
            if (F.On) return false;                 // «Рыбка уже плывёт»
            if (Paths.Count == 0) return false;     // «Рыбке негде плыть»
            F.A = Paths[(int)Math.Floor(Rand() * Paths.Count)]; F.U = 1; F.On = true; F.Back = false; F.Tu = 0; F.H = F.A + Math.PI; Fishes++;
            return true;
        }

        // trdJet(n, sp): bubbles out of the siphon
        void Squirt(int n, double sp)
        {
            double sx = X, sz = Z, sy = Y + .14 * SIZE;
            for (int q = 0; q < n; q++)
            {
                double a = Rand() * 6.283, r = Rand() * .04;
                var p = new Bubble { X = sx + Math.Cos(a) * r, Y = sy, Z = sz + Math.Sin(a) * r, Vx = Math.Cos(a) * .04 };
                p.Vy = sp * (.7 + Rand() * .5); p.Vz = Math.Sin(a) * .04; p.L = .9 + Rand() * .5;
                Jet.Add(p);
            }
        }

        // updateTrd460(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!ReferenceEquals(reef.Cells, seen))
            {
                seen = reef.Cells;
                if (reef.Cells.Count == 0) Init = false; else if (!Init || !shark.In(X, Z)) Site();
            }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Shown = MantleShown = FishShown = false; NJet = 0; return; }
            S = SIZE * K;
            bool near = CamDist() < 24 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 10;
            if (!Hold)
            {
                Tt += d;
                if (F.On)
                {
                    if (!F.Back) { F.U = Math.Max(0, F.U - .3 * d); if (F.U <= 0) { F.Tu += d; if (F.Tu > 1.2) F.Back = true; } }
                    else F.U += .32 * d;
                    double w = .03 * Math.Sin(Tt * 2.2) * Math.Min(1, F.U * 4);
                    F.X = X + Math.Cos(F.A) * F.U - Math.Sin(F.A) * w; F.Z = Z + Math.Sin(F.A) * F.U + Math.Cos(F.A) * w; F.Y = Y + .36 + .015 * Math.Sin(Tt * 1.7);
                    double fh = F.Back ? F.A : F.U > 0 ? F.A + Math.PI : F.A + Math.PI + Math.PI * Math.Min(1, F.Tu / 1.2);
                    F.H = fh + (F.U > .05 ? .25 * Math.Cos(Tt * 2.2) : 0);
                    FMin = Math.Min(FMin, F.Y - land.SampleY(F.X, F.Z)); FTop = Math.Max(FTop, F.Y - LandShape.WATER);
                    if (!F.Back && F.U < .28 && St == Doing.Open && Open > .8) { St = Doing.Snap; Snaps++; }
                    if (F.Back && F.U >= 1) { F.On = false; Ft = 12 + Rand() * 8; }
                }
                else if ((Ft -= d) <= 0) { if (!Fish()) Ft = 6; }
                if (St == Doing.Open) { Open = Math.Min(1, Open + d * .3); if (Rand() < d * .25) Squirt(1, .12); }
                else if (St == Doing.Snap)
                {
                    Open = Math.Max(0, Open - d * 4);
                    if (Open == 0)
                    {
                        St = Doing.Shut; T = 2.5; Squirts++; Squirt(14, .7);
                        if (near) Tone?.Invoke(220, .12, .03, "triangle", -90, 0);
                        if (!Said && near && K > .5) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                    }
                }
                else if (St == Doing.Shut) { if ((T -= d) <= 0) St = Doing.Reopen; }
                else { Open = Math.Min(1, Open + d * .25); if (Open >= 1) { St = Doing.Open; Opens++; } }
                foreach (var p in Jet) { p.L -= d; p.X += p.Vx * d; p.Z += p.Vz * d; p.Y = Math.Min(LandShape.WATER - .02, p.Y + p.Vy * d); p.Vy = Math.Max(.12, p.Vy - d * .5); }
                Jet.RemoveAll(p => !(p.L > 0));
                if (Jet.Count > NJ) Jet.RemoveRange(0, Jet.Count - NJ);
            }
            Shown = true;
            ValveX = .45 * Open; ValveY = Y - .02;
            MantleShown = Open > .05;
            if (MantleShown)
            {
                double m = Open, sh = 1 + .04 * Math.Sin(Tt * 1.4);
                MantleAt[0] = X; MantleAt[1] = ValveY - (1 - m) * .05 * S; MantleAt[2] = Z; MantleAt[3] = Ry;
                MantleAt[4] = S * (.85 + .15 * m); MantleAt[5] = S * (.2 + .8 * m) * sh; MantleAt[6] = S * (.3 + .7 * m);
            }
            FishShown = F.On;
            if (F.On) { FishAt[0] = F.X; FishAt[1] = F.Y; FishAt[2] = F.Z; FishAt[3] = -F.H; FishAt[4] = S; }
            int n = 0;
            foreach (var p in Jet)
            {
                if (n >= NJ) break;
                double f = K * Math.Min(1, p.L * 1.5); var o = JetAt[n++];
                o[0] = p.X; o[1] = p.Y; o[2] = p.Z; o[3] = f;
            }
            NJet = n;
        }
    }
}
