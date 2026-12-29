// Sea turtle hatchlings on the atoll's beach (step U347), the prototype's updateHtc470 (HTC, htcDir, htcSite, htcOk, htcHatch):
// every 8 s, until found, the nest is looked for: five points in each free atoll ground cell (no object), .03–.25 over the water,
// 2 from the sea krait's rocks, the tropicbirds' nest and the coconut crab's palm and crevice, 1.5 from the fiddler crabs, the
// flying foxes' palm and the hermit crabs, 2.5 from the spinner dolphins and the squid; with a way to the sea (16 tried): the
// ground stays under .3 over the water (and on the atoll) to the water's edge .3–1.8 out, then the sea is .1 deep or more from .4
// past the edge to 2.2 out, never in the lagoon. More ways and an edge nearest .9 first. A mound over the nest; after a hatch a
// dimple. At dusk (the evening .3 or more) when ready (or on Hatch()): the mound shakes 2 s, eight hatchlings dig out .2 s apart and
// scramble down the beach (.22 a second, each a little faster or slower, fanned ±.3 round the way, wobbling) leaving tracks that
// fade in 25 s; in the water they swim at the surface .8 on (.35 a second) and dive. Then the nest rests 40 s. Shown while land 8
// is open, the view under 30 and within 14 of it; it fades in and out. The chronicle and a message on the first run seen near. Looks
// only, no Math.random.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class Hatchlings
    {
        public const string CHRON = "htc470";       // «На закате на берегу атолла из песка вылупились черепашата и наперегонки побежали к морю»
        public const string SEEN_T = "Черепашата бегут к морю";
        public const double SIZE = 1.6;             // HTC_S
        public const int N = 8, NT = 96, PH3 = 100; // HTC_N; tracks kept; the warm lands' first row
        static readonly double[][] PTS = { new[] { .5, .5 }, new[] { .25, .25 }, new[] { .75, .25 }, new[] { .25, .75 }, new[] { .75, .75 } };
        public Func<double> Eve = () => 0;          // eve
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.htcHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public enum Doing { Ready, Stir, Run, Rest }
        public enum Going { Dig, Crawl, Swim, Gone }
        public sealed class One { public double A, X, Y, Z, H, U, W, T, Ph, Sw, Tr; public Going St; }
        public sealed class Track { public double X, Z, Y, Age; }

        // HTC
        public double K, Chk, X, Z, Y, A, Edge, T, Cd, Sh, MinUp = 9, MaxOff, Tt;
        public int Sites, Rays, Hatches, Hatched, Reached, Dived;
        public bool Init, Said;
        public Doing St;
        public List<One> B = new List<One>();
        public List<Track> Tr = new List<Track>();   // HTC.T
        public readonly int[] Why = new int[4];     // HTC.why: atoll cells, good points, far, with a way to the sea
        // drawn while Shown: the mound at NestAt [x, y, z, turn about y, size xz, size y]; while DimpleShown the dimple at DimpleAt [x,
        // y, z, size]; NBody hatchlings at BodyAt [x, y, z, turn about y, about z, size] (Euler XYZ); NTrack tracks at TrackAt [x, y, z,
        // size xz]
        public bool Shown, DimpleShown;
        public int NBody, NTrack;
        public readonly double[] NestAt = new double[6], DimpleAt = new double[4];
        public readonly double[][] BodyAt = new double[N][], TrackAt = new double[NT][];
        readonly LandShape land; readonly Lands lands; readonly ReefShark akl; readonly SeaKrait plh; readonly Tropicbirds ftn; readonly CoconutCrab kkr;
        readonly FiddlerCrabs skr; readonly FlyingFoxes fbt; readonly HermitCrabs ots; readonly SpinnerDolphins vrt; readonly Squid sqd;

        public Hatchlings(LandShape land, Lands lands, ReefShark akl, SeaKrait plh, Tropicbirds ftn, CoconutCrab kkr, FiddlerCrabs skr, FlyingFoxes fbt, HermitCrabs ots, SpinnerDolphins vrt, Squid sqd)
        {
            this.land = land; this.lands = lands; this.akl = akl; this.plh = plh; this.ftn = ftn; this.kkr = kkr; this.skr = skr; this.fbt = fbt; this.ots = ots; this.vrt = vrt; this.sqd = sqd;
            for (int k = 0; k < N; k++) BodyAt[k] = new double[6];
            for (int k = 0; k < NT; k++) TrackAt[k] = new double[4];
        }

        // htcDir(x, z, a): how far along a the water's edge is (-1: no way to the sea)
        public double Dir(double x, double z, double a)
        {
            double c = Math.Cos(a), s = Math.Sin(a), edge = -1;
            for (double r = .1; r <= 2.21; r += .1)
            {
                double px = x + c * r, pz = z + s * r;
                int i = (int)Math.Floor(px), j = (int)Math.Floor(pz);
                if (!land.Inb(i, j) || akl.In(px, pz)) return -1;
                double g = land.Below(px, pz);
                if (edge < 0)
                {
                    if (g < LandShape.WATER - .01) { if (r < .3 || r > 1.8) return -1; edge = r; }
                    else if (g > LandShape.WATER + .3 || land.Region[land.Idx(i, j)] != 8) return -1;
                }
                else if (r >= edge + .4 && LandShape.WATER - g < .1) return -1;
            }
            return edge;
        }

        // step U1083: the same when only an edge from lo to hi is wanted (any other: -1). What lies before that stretch and in it is looked at first, and most ways to the sea are out of it
        static readonly double[] STEPS = Enumerable.Range(0, 22).Select(k => { double r = .1; for (int n = 0; n < k; n++) r += .1; return r; }).ToArray();
        internal double Dir(double x, double z, double a, double lo, double hi)
        {
            double c = Math.Cos(a), s = Math.Sin(a); int k = 0; while (k < STEPS.Length && STEPS[k] < lo) k++;
            bool In(double r) => land.Inb((int)Math.Floor(x + c * r), (int)Math.Floor(z + s * r)); bool Wet(double r) => land.Below(x + c * r, z + s * r) < LandShape.WATER - .01;
            if (k > 0 && (!In(STEPS[k - 1]) || Wet(STEPS[k - 1]))) return -1; while (k < STEPS.Length && STEPS[k] <= hi && In(STEPS[k]) && !Wet(STEPS[k])) k++; if (k == STEPS.Length || STEPS[k] > hi) return -1;
            double e = Dir(x, z, a); return e >= lo && e <= hi ? e : -1;
        }

        // htcSite()
        void Site()
        {
            Sites++;
            double[] best = null; double bs = 1e9;
            Array.Clear(Why, 0, Why.Length);
            var P = new List<double[]>();
            if (plh.Init) P.Add(new[] { plh.X, plh.Z, 2 });
            if (ftn.Init) P.Add(new[] { ftn.X, ftn.Z, 2 });
            if (kkr.Init) { P.Add(new[] { kkr.P[0], kkr.P[1], 2 }); P.Add(new[] { kkr.B[0], kkr.B[1], 2 }); }
            if (skr.Init) P.Add(new[] { skr.X, skr.Z, 1.5 });
            if (fbt.Init) P.Add(new[] { fbt.C.X, fbt.C.Z, 1.5 });
            if (ots.C != null) P.Add(new[] { ots.C[0], ots.C[1], 1.5 });
            if (vrt.Init) P.Add(new[] { vrt.X, vrt.Z, 2.5 });
            if (sqd.Init) P.Add(new[] { sqd.X, sqd.Z, 2.5 });
            for (int j = PH3; j < land.H - 1; j++)
                for (int i = 1; i < land.W - 1; i++)
                {
                    int c = land.Idx(i, j);
                    if (land.Region[c] != 8) continue;
                    Why[0]++;
                    if (!ftn.Good(i + .5, j + .5)) continue;   // lifeGround68(c, 8) with no object
                    foreach (var o in PTS)
                    {
                        double x = i + o[0], z = j + o[1], y = land.Underfoot(x, z);
                        if (y < LandShape.WATER + .03 || y > LandShape.WATER + .25) continue;
                        Why[1]++;
                        if (P.Any(p => TerraMath.JsHypot(x - p[0], z - p[1]) < p[2])) continue;
                        Why[2]++;
                        double ba = double.NaN, be = 9; int n = 0;
                        for (int q = 0; q < 16; q++)
                        {
                            double a = q * .3927, e = Dir(x, z, a);
                            if (e < 0) continue;
                            n++;
                            if (e < be) { be = e; ba = a; }
                        }
                        if (double.IsNaN(ba)) continue;
                        Why[3]++;
                        double sc = -n * .2 + Math.Abs(be - .9) + .01 * TerraMath.Hash(x * 3.1, z * 1.7);
                        if (sc < bs) { bs = sc; best = new[] { x, z, y, ba, be, n }; }
                    }
                }
            if (best == null) { Init = false; return; }   // «Нет пляжа для черепашат»
            X = best[0]; Z = best[1]; Y = best[2]; A = best[3]; Edge = best[4]; Rays = (int)best[5];
            St = Doing.Ready; Cd = 0; B = new List<One>(); Init = true;
        }

        public bool Ok() => lands.LandOpen(8) && Init && CamDist() < 30 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 14;   // htcOk

        // htcHatch() (G.htcHatch): false when there is no nest, it is not dusk yet or the nest is already empty
        public bool Hatch()
        {
            if (!Init) return false;                // «Нет гнезда»
            if (Eve() < .3) return false;           // «Черепашата вылупляются в сумерках»
            if (St != Doing.Ready) return false;    // «Гнездо уже пусто»
            St = Doing.Stir; T = 2; Hatches++;
            return true;
        }

        void Hide() { Shown = DimpleShown = false; NBody = NTrack = 0; }

        // updateHtc470(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(8)) { if (Init) { Init = false; K = 0; } Hide(); return; }
            if ((Chk -= d) <= 0) { Chk = 8; if (!Init) Site(); }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Hide(); return; }
            double S = SIZE * K;
            bool near = CamDist() < 22 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 9;
            if (!Hold)
            {
                Tt += d;
                if (St == Doing.Ready) { if (Eve() >= .3) Hatch(); }
                else if (St == Doing.Stir) { T -= d; Sh = 1; if (T <= 0) { St = Doing.Run; T = 0; B = new List<One>(); Sh = 0; } }
                else if (St == Doing.Run)
                {
                    T += d;
                    while (B.Count < N && T >= B.Count * .2)
                    {
                        int q = B.Count;
                        double a = A + (TerraMath.Hash(q * 2.7 + Hatches, 4.1) - .5) * .6;
                        B.Add(new One { A = a, X = X + Math.Cos(a) * .05, Z = Z + Math.Sin(a) * .05, Y = Y, H = a, U = 0, W = 0, St = Going.Dig, T = .5, Ph = q * 1.3, Sw = 0 });
                        Hatched++;
                    }
                    bool all = B.Count == N;
                    foreach (var b in B)
                    {
                        if (b.St == Going.Gone) continue;
                        all = false;
                        if (b.St == Going.Dig) { b.T -= d; b.Y = land.Underfoot(b.X, b.Z) - .02 * Math.Max(0, b.T / .5); if (b.T <= 0) b.St = Going.Crawl; }
                        else if (b.St == Going.Crawl)
                        {
                            double sp = .22 * (.85 + .3 * TerraMath.Hash(b.Ph, 1.1));
                            b.U += sp * d; b.H = b.A + .35 * Math.Sin(Tt * 9 + b.Ph);
                            b.X += Math.Cos(b.A) * sp * d; b.Z += Math.Sin(b.A) * sp * d;
                            double g = land.Below(b.X, b.Z);
                            b.Y = Math.Max(land.Underfoot(b.X, b.Z), g);
                            if ((b.Tr += sp * d) >= .05) { b.Tr = 0; Tr.Add(new Track { X = b.X, Z = b.Z, Y = b.Y, Age = 0 }); if (Tr.Count > NT) Tr.RemoveAt(0); }
                            if (!Said && near && K > .5) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                            MinUp = Math.Min(MinUp, b.Y - land.Underfoot(b.X, b.Z));
                            if (g < LandShape.WATER - .01) { b.St = Going.Swim; b.W = 0; Reached++; }
                        }
                        else if (b.St == Going.Swim)
                        {
                            b.W += .35 * d; b.H = b.A + .15 * Math.Sin(Tt * 6 + b.Ph);
                            b.X += Math.Cos(b.A) * .35 * d; b.Z += Math.Sin(b.A) * .35 * d;
                            b.Y = LandShape.WATER - .012 - Math.Max(0, b.W - .5) * .3;
                            if (b.W >= .8) { b.St = Going.Gone; Dived++; }
                        }
                        MaxOff = Math.Max(MaxOff, TerraMath.JsHypot(b.X - X, b.Z - Z));
                    }
                    if (all) { St = Doing.Rest; Cd = 40; }
                }
                else { Cd -= d; if (Cd <= 0) { St = Doing.Ready; B = new List<One>(); } }
                foreach (var k in Tr) k.Age += d;
                Tr.RemoveAll(k => !(k.Age < 25));
            }
            double sh = Sh != 0 ? .012 * Math.Sin(Tt * 40) : 0;
            bool full = St == Doing.Ready || St == Doing.Stir;
            Shown = true;
            NestAt[0] = X + sh; NestAt[1] = Y - .02; NestAt[2] = Z; NestAt[3] = A; NestAt[4] = K; NestAt[5] = K * (full ? 1 : .35);
            DimpleShown = !full;
            if (DimpleShown) { DimpleAt[0] = X; DimpleAt[1] = Y - .004; DimpleAt[2] = Z; DimpleAt[3] = K; }
            int n = 0;
            foreach (var b in B)
            {
                if (b.St == Going.Gone) continue;
                double f = b.St == Going.Swim ? Math.Max(0, 1 - Math.Max(0, b.W - .5) / .3) : 1, v = S * f;
                if (v <= .01) continue;
                var o = BodyAt[n++];
                o[0] = b.X; o[1] = b.Y; o[2] = b.Z; o[3] = -b.H; o[4] = b.St == Going.Dig ? .5 : 0; o[5] = v;
            }
            NBody = n;
            n = 0;
            foreach (var k in Tr)
            {
                double v = K * Math.Max(0, 1 - k.Age / 25);
                if (k.Y < LandShape.WATER) continue;
                var o = TrackAt[n++];
                o[0] = k.X; o[1] = k.Y + .002; o[2] = k.Z; o[3] = v;
            }
            NTrack = n;
        }
    }
}
