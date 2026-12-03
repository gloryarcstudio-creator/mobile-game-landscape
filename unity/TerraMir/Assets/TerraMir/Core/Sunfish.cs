// An ocean sunfish off the atoll (step U349), the prototype's updateMol472 (MOL, molSite, molOk, molGull): each time the lagoon's
// cells change (and while there is none yet), the place is looked for: sea points on a .5 grid within 12 of the lagoon's middle
// that are open sea (as the tropicbirds'), .8 deep or more, 2–6 from the nearest atoll ground over the water (as the barracudas'),
// 3.5 from the spinner dolphins, 3 from the squid, the barracudas and the tropicbirds' dive point, 2.5 from the hatchlings' nest and
// the sea krait's rocks, with 8 points 1 out .6 deep or more; nearest 3 from the ground first. The sunfish (a tall silver disc with
// long fins and a frilly tail) basks on its side at the surface, drifting round a slow circle (.4 across) and waving its fins; every
// 12–18 s (or on Gull()) a gull glides in, lands on it, pecks 3–5 times and flies off. After 25–35 s it rights itself (2 s), sinks
// .35 fading (3 s), stays deep 10 s, rises and tips over again, with a splash ring each time it tips. Shown with the reef, the view
// under 30 and the place within 14 of it; it fades in and out. The chronicle and a message on the first peck seen near. Looks and
// sound.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Sunfish
    {
        public const string CHRON = "mol472";       // «У атолла огромная рыба-луна грелась на боку у самой поверхности, а чайка склёвывала с неё паразитов»
        public const string SEEN_T = "Рыба-луна греется у поверхности";
        public const double SIZE = 1, SIDE = 1.571; // MOL_S; on its side
        public const int NR = 3, RING = 0xf4fbff;   // splash rings drawn; their colour (at .7, see-through)
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.molHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public enum Doing { Bask, Right, Sink, Deep, Rise, Tip }
        public enum Gulling { None, In, Peck, Out }
        public sealed class Gull { public bool On; public Gulling St; public double U, X, Y, Z, H, Pk, Pt; public int N; public double[] From; }
        public sealed class Ring { public double X, Z, T; }

        // MOL
        public double K, X, Z, Dep, Ml, A, Fx, Fz, Fy, Roll = SIDE, Vis = 1, T = 30, Gt = 8, U, MaxOff, Tt;
        public int Sites, Gulls, Pecks, Dives, Rises;
        public bool Init, Said;
        public Doing St;
        public readonly Gull G = new Gull();
        public List<Ring> R = new List<Ring>();
        public readonly int[] Why = new int[6];     // MOL.why: points, sea, deep, by the ground, off the other scenes, ring
        // drawn while Shown: while BodyShown the sunfish at BodyAt [x, y, z, turn about x, about y, about z, size] (Euler YXZ); while
        // GullShown the gull at GullAt [x, y, z, turn about y, about z, size] (Euler YZX) and its two wings at WingAt [turn about x,
        // length in z] on it, moved (-.01, .06, 0); NRing splash rings at RingAt [x, y, z, size xz, size y]
        public bool Shown, BodyShown, GullShown;
        public int NRing;
        public readonly double[] BodyAt = new double[7], GullAt = new double[6];
        public readonly double[][] WingAt = new double[2][], RingAt = new double[NR][];
        List<int> seen;                             // MOL.ref
        readonly LandShape land; readonly CoralReef krl; readonly Tropicbirds ftn; readonly Barracudas brc; readonly SpinnerDolphins vrt; readonly Squid sqd;
        readonly Hatchlings htc; readonly SeaKrait plh;

        public Sunfish(LandShape land, CoralReef krl, Tropicbirds ftn, Barracudas brc, SpinnerDolphins vrt, Squid sqd, Hatchlings htc, SeaKrait plh, int seed = 472)
        {
            this.land = land; this.krl = krl; this.ftn = ftn; this.brc = brc; this.vrt = vrt; this.sqd = sqd; this.htc = htc; this.plh = plh;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < 2; k++) WingAt[k] = new double[2];
            for (int k = 0; k < NR; k++) RingAt[k] = new double[5];
        }

        double Depth(double x, double z) => LandShape.WATER - land.SampleY(x, z);

        // molSite()
        void Site()
        {
            Sites++;
            double bs = 1e9; double[] best = null;
            Array.Clear(Why, 0, Why.Length);
            var c0 = krl.Lc; var LD = brc.LandPts();
            var P = new List<double[]>();
            if (vrt.Init) P.Add(new[] { vrt.X, vrt.Z, 3.5 });
            if (sqd.Init) P.Add(new[] { sqd.X, sqd.Z, 3 });
            if (brc.Init) P.Add(new[] { brc.X, brc.Z, 3 });
            if (ftn.Init) P.Add(new[] { ftn.Sx, ftn.Sz, 3 });
            if (htc.Init) P.Add(new[] { htc.X, htc.Z, 2.5 });
            if (plh.Init) P.Add(new[] { plh.X, plh.Z, 2.5 });
            for (int b = -24; b <= 24; b++)
                for (int a = -24; a <= 24; a++)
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
                    if (ml < 2 || ml > 6) continue;
                    Why[3]++;
                    bool crowd = false; foreach (var p in P) if (TerraMath.JsHypot(x - p[0], z - p[1]) < p[2]) { crowd = true; break; }
                    if (crowd) continue;
                    Why[4]++;
                    bool ok = true;
                    for (int q = 0; q < 8 && ok; q++)
                    {
                        double t = q * .785, px = x + Math.Cos(t), pz = z + Math.Sin(t);
                        if (!land.Inb((int)Math.Floor(px), (int)Math.Floor(pz)) || !ftn.Sea(px, pz) || Depth(px, pz) < .6) ok = false;
                    }
                    if (!ok) continue;
                    Why[5]++;
                    double sc = Math.Abs(ml - 3) + .01 * TerraMath.Hash(x * 1.3, z * 2.9);
                    if (sc < bs) { bs = sc; best = new[] { x, z, dp, ml }; }
                }
            if (best == null) { Init = false; return; }   // «Нет места для рыбы-луны»
            X = best[0]; Z = best[1]; Dep = best[2]; Ml = best[3];
            A = 0; St = Doing.Bask; T = 30; Roll = SIDE; Vis = 1; G.On = false; R = new List<Ring>(); Init = true;
        }

        public bool Ok() => Init && krl.Ok() && CamDist() < 30 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 14;   // molOk

        // molGull() (G.molGull): false when there is no sunfish, the gull is already here or the sunfish is down in the deep
        public bool CallGull()
        {
            if (!Init) return false;                // «Нет рыбы-луны»
            if (G.On) return false;                 // «Чайка уже здесь»
            if (St != Doing.Bask) return false;     // «Рыба-луна в глубине»
            double a = Rand() * 6.283;
            double fx = Fx + Math.Cos(a) * 3, fz = Fz + Math.Sin(a) * 3;
            G.On = true; G.St = Gulling.In; G.U = 0; G.From = new[] { fx, LandShape.WATER + 1.4, fz }; G.X = fx; G.Y = LandShape.WATER + 1.4; G.Z = fz; G.H = a + Math.PI;
            G.N = 3 + (int)Math.Floor(Rand() * 3); G.Pk = 0; G.Pt = .6;
            Gulls++;
            return true;
        }

        void Hide() { Shown = BodyShown = GullShown = false; NRing = 0; }

        // updateMol472(dt, t)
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
            double S = SIZE * K;
            bool near = CamDist() < 24 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 10;
            if (!Hold)
            {
                Tt += d;
                A += .05 / .4 * d * (St == Doing.Bask ? 1 : .4);
                Fx = X + Math.Cos(A) * .4; Fz = Z + Math.Sin(A) * .4;
                if (St == Doing.Bask)
                {
                    Roll = SIDE; Fy = LandShape.WATER - .01; Vis = 1; T -= d;
                    if (!G.On && (Gt -= d) <= 0) { Gt = 12 + Rand() * 6; CallGull(); }
                    if (T <= 0 && !G.On) { St = Doing.Right; U = 0; }
                }
                else if (St == Doing.Right)
                {
                    U = Math.Min(1, U + d / 2); Roll = SIDE * (1 - U); Fy = LandShape.WATER - .01 - .1 * U;
                    if (U >= 1) { St = Doing.Sink; U = 0; Dives++; R.Add(new Ring { X = Fx, Z = Fz, T = 0 }); }
                }
                else if (St == Doing.Sink)
                {
                    U = Math.Min(1, U + d / 3); Fy = LandShape.WATER - .11 - .35 * U; Vis = 1 - U;
                    if (U >= 1) { St = Doing.Deep; T = 10; }
                }
                else if (St == Doing.Deep) { Vis = 0; T -= d; if (T <= 0) { St = Doing.Rise; U = 0; } }
                else if (St == Doing.Rise)
                {
                    U = Math.Min(1, U + d / 3); Fy = LandShape.WATER - .46 + .35 * U; Vis = U;
                    if (U >= 1) { St = Doing.Tip; U = 0; }
                }
                else
                {
                    U = Math.Min(1, U + d / 2); Roll = SIDE * U; Fy = LandShape.WATER - .11 + .1 * U;
                    if (U >= 1) { St = Doing.Bask; T = 25 + Rand() * 10; Rises++; R.Add(new Ring { X = Fx, Z = Fz, T = 0 }); }
                }
                if (G.On)
                {
                    G.U += d;
                    double lx = Fx + .02, ly = LandShape.WATER + .035, lz = Fz;
                    if (G.St == Gulling.In)
                    {
                        double f = Math.Min(1, G.U / 2.2); var F = G.From;
                        G.X = F[0] + (lx - F[0]) * f; G.Z = F[2] + (lz - F[2]) * f; G.Y = F[1] + (ly - F[1]) * (1 - (1 - f) * (1 - f));
                        G.H = Math.Atan2(lz - F[2], lx - F[0]);
                        if (f >= 1) { G.St = Gulling.Peck; G.U = 0; }
                    }
                    else if (G.St == Gulling.Peck)
                    {
                        G.X = lx; G.Y = ly; G.Z = lz; G.H += .4 * d; G.Pt -= d;
                        if (G.Pt <= 0)
                        {
                            G.Pt = .7 + Rand() * .5; G.Pk = .25; G.N--; Pecks++;
                            if (near) Tone?.Invoke(1500, .03, .008, "sine", -300, 0);
                            if (!Said && near && K > .5) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                            if (G.N <= 0) { G.St = Gulling.Out; G.U = 0; G.From = new[] { G.X, G.Y, G.Z }; }
                        }
                        G.Pk = Math.Max(0, G.Pk - d);
                    }
                    else
                    {
                        double f = Math.Min(1, G.U / 2.5);
                        G.X += Math.Cos(G.H) * .9 * d; G.Z += Math.Sin(G.H) * .9 * d; G.Y = G.From[1] + 1.3 * f * f;
                        if (f >= 1) G.On = false;
                    }
                }
                foreach (var r in R) r.T += d;
                R.RemoveAll(r => !(r.T < 1.2));
                if (Vis > 0) MaxOff = Math.Max(MaxOff, TerraMath.JsHypot(Fx - X, Fz - Z));
            }
            Shown = true;
            BodyShown = Vis > .02;
            if (BodyShown)
            {
                double v = S * (.3 + .7 * Vis), fin = St == Doing.Bask ? .25 * Math.Sin(Tt * 1.4) : .15 * Math.Sin(Tt * 2.2);
                BodyAt[0] = Fx; BodyAt[1] = Fy; BodyAt[2] = Fz; BodyAt[3] = Roll; BodyAt[4] = -(A + Math.PI / 2); BodyAt[5] = fin * .3; BodyAt[6] = v;
            }
            GullShown = G.On;
            if (GullShown)
            {
                bool fly = G.St != Gulling.Peck; double fl = fly ? Math.Sin(Tt * 12) * .5 : -.1;
                GullAt[0] = G.X; GullAt[1] = G.Y; GullAt[2] = G.Z; GullAt[3] = -G.H; GullAt[4] = G.Pk > 0 ? -.5 : 0; GullAt[5] = 1.3 * K;
                WingAt[0][0] = -fl; WingAt[1][0] = Math.PI + fl; WingAt[0][1] = WingAt[1][1] = fly ? 1 : .45;
            }
            int n = 0;
            foreach (var r in R)
            {
                if (n >= NR) break;
                double sc = K * (.15 + .35 * r.T);
                var o = RingAt[n++];
                o[0] = r.X; o[1] = LandShape.WATER + .01; o[2] = r.Z; o[3] = sc; o[4] = Math.Max(.05, 1 - r.T / 1.2) * sc;
            }
            NRing = n;
        }
    }
}
