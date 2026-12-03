// A banded sea krait at the atoll's shore (step U341), the prototype's updatePlh464 (PLH, plhWet, plhRay, plhY, plhSite, plhOk,
// plhGo, plhCome, plhSeg): every 8 s, until found or (while it is away) when its cell went bad, the place is looked for: open atoll
// ground cells (no object) .03–.3 over the water with a way to the sea (water .6 out, then .05 deep or more outside the lagoon and
// the atoll's ground to 3.2, .6 deep or more from 1.5 on), 2 from the tropicbirds' nest and the coconut crab's palm and crevice, 1.5
// from the fiddler crabs, the flying foxes' palm and the hermit crabs, 2.5 from the barracudas; ground .12 over the water and more
// ways first. Its own rocks on the cell. The krait: 16 segments (black and pale blue bands, a paddle tail) follow the head's trail
// (.05 apart), a head and a flicking tongue. Every 15–25 s away (or on Come()) it surfaces 2.4 out on a way and swims in (.3/s,
// waving .05 side to side), crawls up onto the rocks (.1/s), coils (1.2 s), rests 8–12 s flicking its tongue, slides back, swims
// out and dives (1.5 s). Shown with the reef; it fades in and out. The chronicle and a message on the first rest seen near.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class SeaKrait
    {
        public const string CHRON = "plh464";       // «На берегу атолла из моря выползла полосатая морская змея и свернулась на тёплых камнях»
        public const string SEEN_T = "Морская змея греется на камнях";
        public const double SIZE = 1.5, SP = .05;   // PLH_S, PLH_SP
        public const int N = 16, PH3 = 100;         // PLH_N; the warm lands' first row
        public static readonly int[] BANDS = { 0x15171c, 0xa4cce6 };   // the segments' colours, even and odd
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.plhHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public enum Doing { Away, SwimIn, Climb, Coil, Rest, Slide, SwimOut, Dive }
        public sealed class Route { public double Ax, Az, Bx, Bz, L, Sp, Amp, U, Ph; }

        // PLH
        public double K, Chk, X, Z, Y, A, T = 4, Coil, Dv, Tg, Tgt = 2, H, MinUp = 9, LandMax, Tt;
        public int Sites, Visits, Rests, Flicks;
        public bool Init, Said;
        public Doing St;
        public Route R;                             // PLH.R (null: none)
        public List<double> Rays = new List<double>();
        public List<double[]> Tr = new List<double[]>(), CoilPts = new List<double[]>();   // PLH.tr, PLH.C
        public readonly int[] Why = new int[4];     // PLH.why: atoll cells, good ground, far, with a way to the sea
        // drawn while Shown: the rocks at RockAt [x, y, z, turn about y, size]; while BodyShown the 16 segments at SegAt [x, y, z,
        // turn about y, about z, size x, y, z] (Euler YZX) in BANDS[q % 2], the head at HeadAt [x, y, z, turn about y, about z, size]
        // (Euler YZX) and, while TongueShown, the tongue on it moved (.03, -.004, 0) and stretched TongueX in x
        public bool Shown, BodyShown, TongueShown;
        public double TongueX;
        public readonly double[] RockAt = new double[5], HeadAt = new double[6];
        public readonly double[][] SegAt = new double[N][];
        readonly LandShape land; readonly Lands lands; readonly CoralReef krl; readonly ReefShark akl; readonly CoconutCrab kkr; readonly FiddlerCrabs skr; readonly FlyingFoxes fbt;
        readonly HermitCrabs ots; readonly Tropicbirds ftn; readonly Barracudas brc;

        public SeaKrait(LandShape land, Lands lands, CoralReef krl, ReefShark akl, CoconutCrab kkr, FiddlerCrabs skr, FlyingFoxes fbt, HermitCrabs ots, Tropicbirds ftn, Barracudas brc, int seed = 464)
        {
            this.land = land; this.lands = lands; this.krl = krl; this.akl = akl; this.kkr = kkr; this.skr = skr; this.fbt = fbt; this.ots = ots; this.ftn = ftn; this.brc = brc;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) SegAt[k] = new double[8];
        }

        // plhWet(x, z, dmin): sea outside the lagoon and the atoll's ground, deeper than dmin
        public bool Wet(double x, double z, double dmin)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            if (!land.Inb(i, j) || akl.In(x, z)) return false;
            int c = land.Idx(i, j);
            if (land.Region[c] == 8 && land.Heights[c] >= 2) return false;
            return LandShape.WATER - land.SampleY(x, z) > dmin;
        }

        // plhRay(x, z, a): a way from the shore out to the sea
        public bool Ray(double x, double z, double a)
        {
            if (!(land.SampleY(x + Math.Cos(a) * .6, z + Math.Sin(a) * .6) < LandShape.WATER - .02)) return false;
            for (double r = 1; r <= 3.21; r += .37) if (!Wet(x + Math.Cos(a) * r, z + Math.Sin(a) * r, r >= 1.5 ? .6 : .05)) return false;
            return true;
        }

        // plhY(x, z): the krait's height there (on the ground, the rocks or the water)
        double Yat(double x, double z)
        {
            double g = land.SampleY(x, z), d = TerraMath.JsHypot(x - X, z - Z), rk = d < .24 ? Y + .09 * (1 - (d / .24) * (d / .24)) : -9;
            return Math.Max(Math.Max(g + .018, rk + .018), LandShape.WATER - .004);
        }

        // plhSite()
        void Site()
        {
            Sites++;
            double[] best = null; List<double> bestRays = null; double bs = 1e9;
            Array.Clear(Why, 0, Why.Length);
            var P = new List<double[]>();
            if (ftn.Init) P.Add(new[] { ftn.X, ftn.Z, 2 });
            if (kkr.Init) { P.Add(new[] { kkr.P[0], kkr.P[1], 2 }); P.Add(new[] { kkr.B[0], kkr.B[1], 2 }); }
            if (skr.Init) P.Add(new[] { skr.X, skr.Z, 1.5 });
            if (fbt.Init) P.Add(new[] { fbt.C.X, fbt.C.Z, 1.5 });
            if (ots.C != null) P.Add(new[] { ots.C[0], ots.C[1], 1.5 });
            if (brc.Init) P.Add(new[] { brc.X, brc.Z, 2.5 });
            for (int j = PH3; j < land.H - 1; j++)
                for (int i = 1; i < land.W - 1; i++)
                {
                    int c = land.Idx(i, j);
                    if (land.Region[c] != 8) continue;
                    Why[0]++;
                    double x = i + .5, z = j + .5;
                    if (!ftn.Good(x, z)) continue;   // lifeGround68(c, 8) with no object
                    double y = land.StandY(x, z);
                    if (y < LandShape.WATER + .03 || y > LandShape.WATER + .3) continue;
                    Why[1]++;
                    if (P.Any(p => TerraMath.JsHypot(x - p[0], z - p[1]) < p[2])) continue;
                    Why[2]++;
                    var rays = new List<double>();
                    for (int q = 0; q < 16; q++) { double a = q * .3927; if (Ray(x, z, a)) rays.Add(a); }
                    if (rays.Count == 0) continue;
                    Why[3]++;
                    double sc = Math.Abs(y - LandShape.WATER - .12) * 5 - .15 * Math.Min(rays.Count, 5) + .01 * TerraMath.Hash(i * 1.7, j * 2.9);
                    if (sc < bs) { bs = sc; best = new[] { x, z, y }; bestRays = rays; }
                }
            if (best == null) { Init = false; return; }   // «Нет берега для морской змеи»
            X = best[0]; Z = best[1]; Y = best[2]; Rays = bestRays; A = Rays[Rays.Count / 2];
            St = Doing.Away; T = 4; Tr = new List<double[]>(); Coil = 0; Dv = 0; R = null; Init = true;
        }

        public bool Ok() => Init && krl.Ok();   // plhOk

        // plhGo(ax, az, bx, bz, sp, amp, ph)
        void Go(double ax, double az, double bx, double bz, double sp, double amp, double ph = 0)
        {
            R = new Route { Ax = ax, Az = az, Bx = bx, Bz = bz, L = TerraMath.JsHypot(bx - ax, bz - az), Sp = sp, Amp = amp, U = 0, Ph = ph };
        }

        // plhCome() (G.plhCome): false when there is no krait or it is already here
        public bool Come()
        {
            if (!Init) return false;                // «Нет змеи»
            if (St != Doing.Away) return false;     // «Змея уже здесь»
            T = 0;
            return true;
        }

        // plhSeg(i): the i-th segment's place, i·.05 back along the trail
        public double[] Seg(int i)
        {
            double D = i * SP, acc = 0;
            for (int q = Tr.Count - 1; q > 0; q--)
            {
                var a = Tr[q]; var b = Tr[q - 1]; double L = TerraMath.JsHypot(a[0] - b[0], a[1] - b[1], a[2] - b[2]);
                if (acc + L >= D) { double f = L > 0 ? (D - acc) / L : 0; return new[] { a[0] + (b[0] - a[0]) * f, a[1] + (b[1] - a[1]) * f, a[2] + (b[2] - a[2]) * f }; }
                acc += L;
            }
            var e = Tr.Count > 0 ? Tr[0] : new[] { X, Y, Z };
            return new[] { e[0], e[1], e[2] };
        }

        // the head's step along the route (waving), laying the trail; true when there
        bool Step(double d)
        {
            var R0 = R;
            if (R0 == null) return true;
            R0.U = Math.Min(R0.L, R0.U + R0.Sp * d);
            double f = R0.L > 0 ? R0.U / R0.L : 1, Ld = R0.L != 0 ? R0.L : 1, dx = (R0.Bx - R0.Ax) / Ld, dz = (R0.Bz - R0.Az) / Ld;
            double env = Math.Min(1, Math.Min(R0.U / .25, (R0.L - R0.U) / .25)), w = R0.Amp * env * Math.Sin(R0.U * 17.95 + R0.Ph);
            double hx = R0.Ax + (R0.Bx - R0.Ax) * f - dz * w, hz = R0.Az + (R0.Bz - R0.Az) * f + dx * w, hy = Yat(hx, hz);
            int n = Tr.Count;
            if (n < 2 || TerraMath.JsHypot(hx - Tr[n - 2][0], hz - Tr[n - 2][2]) >= .012) Tr.Add(new[] { hx, hy, hz });
            else { var l = Tr[n - 1]; l[0] = hx; l[1] = hy; l[2] = hz; }
            double acc = 0;
            for (int q = Tr.Count - 1; q > 0; q--)
            {
                acc += TerraMath.JsHypot(Tr[q][0] - Tr[q - 1][0], Tr[q][2] - Tr[q - 1][2]);
                if (acc > N * SP + .3) { Tr.RemoveRange(0, q - 1); break; }
            }
            return R0.U >= R0.L;
        }

        void Blank() { Shown = BodyShown = TongueShown = false; }

        // updatePlh464(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(8)) { if (Init) { Init = false; K = 0; } Blank(); return; }
            if ((Chk -= d) <= 0) { Chk = 8; if (!Init || St == Doing.Away && !ftn.Good(Math.Floor(X) + .5, Math.Floor(Z) + .5)) Site(); }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Blank(); return; }
            double S = SIZE * K, ca = Math.Cos(A), sa = Math.Sin(A), Ex = X + ca * .5, Ez = Z + sa * .5;
            bool near = CamDist() < 24 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 10;
            if (!Hold)
            {
                Tt += d;
                switch (St)
                {
                    case Doing.Away:
                        if ((T -= d) <= 0)
                        {
                            A = Rays[(int)Math.Floor(Rand() * Rays.Count)];
                            double c2 = Math.Cos(A), s2 = Math.Sin(A);
                            Tr = new List<double[]>();
                            for (int q = 0; q <= 24; q++) { double r = 3.24 - q * .035; Tr.Add(new[] { X + c2 * r, LandShape.WATER - .004, Z + s2 * r }); }
                            Go(X + c2 * 2.4, Z + s2 * 2.4, X + c2 * .5, Z + s2 * .5, .3, .05); St = Doing.SwimIn; Dv = 0; Coil = 0; Visits++;
                        }
                        break;
                    case Doing.SwimIn:
                        if (Step(d)) { Go(Ex, Ez, X, Z, .1, .02, R.U * 17.95 + R.Ph); St = Doing.Climb; }
                        break;
                    case Doing.Climb:
                        if (Step(d))
                        {
                            var h = Tr[Tr.Count - 1]; var p = Tr[Math.Max(0, Tr.Count - 4)];
                            double th = Math.Atan2(h[2] - p[2], h[0] - p[0]) + 1.571, r = .15;
                            CoilPts = new List<double[]>();
                            for (int q = 0; q < N; q++)
                            {
                                double yy = Yat(X + Math.Cos(th) * r, Z + Math.Sin(th) * r) + (q < 3 ? .03 * (3 - q) : 0);
                                CoilPts.Add(new[] { X + Math.Cos(th) * r, yy, Z + Math.Sin(th) * r }); th -= SP / r; r = Math.Max(.06, r - .0055);
                            }
                            St = Doing.Coil; Coil = 0;
                        }
                        break;
                    case Doing.Coil:
                        Coil = Math.Min(1, Coil + d / 1.2);
                        if (Coil >= 1)
                        {
                            St = Doing.Rest; T = 8 + Rand() * 4; Rests++; Tgt = 1;
                            if (!Said && near && K > .5) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                        }
                        break;
                    case Doing.Rest:
                        T -= d;
                        if ((Tgt -= d) <= 0) { Tgt = 1.5 + Rand() * 1.5; Tg = .5; Flicks++; }
                        if (T <= 0)
                        {
                            Tr = Enumerable.Reverse(CoilPts).Select(p => p.ToArray()).ToList(); Coil = 0;
                            var h = Tr[Tr.Count - 1]; Go(h[0], h[2], Ex, Ez, .1, .02); St = Doing.Slide;
                        }
                        break;
                    case Doing.Slide:
                        if (Step(d)) { double b = Rays[(int)Math.Floor(Rand() * Rays.Count)]; Go(Ex, Ez, X + Math.Cos(b) * 3.2, Z + Math.Sin(b) * 3.2, .3, .05, R.U * 17.95); St = Doing.SwimOut; }
                        break;
                    case Doing.SwimOut:
                        if (Step(d)) { St = Doing.Dive; T = 1.5; }
                        break;
                    case Doing.Dive:
                        T -= d; Dv = Math.Min(1, 1 - T / 1.5);
                        if (T <= 0) { St = Doing.Away; T = 15 + Rand() * 10; Tr = new List<double[]>(); Dv = 0; }
                        break;
                }
                Tg = Math.Max(0, Tg - d);
                if (Tr.Count > 0)
                {
                    for (int q = 0; q < N; q += 3) { var p = Seg(q); MinUp = Math.Min(MinUp, p[1] - land.SampleY(p[0], p[2])); }
                    var h = Tr[Tr.Count - 1];
                    if (land.SampleY(h[0], h[2]) > LandShape.WATER) LandMax = Math.Max(LandMax, TerraMath.JsHypot(h[0] - X, h[2] - Z));
                }
            }
            Shown = true;
            RockAt[0] = X; RockAt[1] = Y - .03; RockAt[2] = Z; RockAt[3] = TerraMath.Hash(X, Z) * 6.283; RockAt[4] = K;
            BodyShown = !(St == Doing.Away || Tr.Count == 0); TongueShown = false;
            if (!BodyShown) return;
            var pts = new double[N][];
            for (int q = 0; q < N; q++)
            {
                var p = Seg(q);
                if (Coil > 0 && CoilPts.Count > 0)
                {
                    var c = CoilPts[q]; double f = Coil * Coil * (3 - 2 * Coil);
                    p = new[] { p[0] + (c[0] - p[0]) * f, p[1] + (c[1] - p[1]) * f, p[2] + (c[2] - p[2]) * f };
                }
                p[1] -= .3 * Dv; pts[q] = p;
            }
            double sw = S * (1 - .7 * Dv);
            for (int q = 0; q < N; q++)
            {
                var p = pts[q]; double dx, dy, dz;
                if (q > 0) { var o = pts[q - 1]; dx = o[0] - p[0]; dy = o[1] - p[1]; dz = o[2] - p[2]; }
                else { var n = pts[q + 1]; dx = p[0] - n[0]; dy = p[1] - n[1]; dz = p[2] - n[2]; }
                double hh = Math.Atan2(dz, dx), hz = TerraMath.JsHypot(dx, dz), pt = Math.Atan2(dy, hz != 0 ? hz : 1e-6);
                double w = 1 - .35 * Math.Abs(q - 6) / 10; bool tl = q >= N - 2;
                var s = SegAt[q];
                s[0] = p[0]; s[1] = p[1]; s[2] = p[2]; s[3] = -hh; s[4] = pt; s[5] = sw; s[6] = sw * (tl ? 1.7 : w); s[7] = sw * (tl ? .45 : w);
                if (q == 0)
                {
                    H = hh;
                    HeadAt[0] = p[0] + Math.Cos(hh) * .04 * sw; HeadAt[1] = p[1] + .004; HeadAt[2] = p[2] + Math.Sin(hh) * .04 * sw; HeadAt[3] = -hh;
                    HeadAt[4] = pt + (St == Doing.Rest ? .15 * Math.Sin(Tt * 1.3) : 0); HeadAt[5] = sw;
                    TongueShown = Tg > 0; if (TongueShown) TongueX = Math.Sin(Tg / .5 * Math.PI) + .01;
                }
            }
        }
    }
}
