// A monk seal on the hatchlings' beach of the atoll (step U403), the prototype's updateMns527 (MNS, mnsPos, mnsWater, mnsInit, mnsOk,
// mnsGo): whenever the hatchlings' nest moves (its x, z to two decimals) while the seal rests, a rest spot B on a .25 grid within 4
// of the nest (free atoll ground .03–.3 above the water as the turtle's; 1.3 from the nest, 1 from the turtle's spot, 2 from the
// krait, the tropicbirds and the coconut crab's palm and crevice, 1.5 from the fiddlers, the flying foxes and the hermit crabs, 2.5
// from the dolphins and the squid), the nearest one (plus a little hash) with a way (16 tried) whose water's edge e is .3–1.8, over
// such ground all the way, and a swim circle (centre e + .8 out, radius .35, .25 or .15) whose 8 points are open sea .08 deep. The
// seal sleeps on its side along the shore, breathing, and every 3–5 s flicks sand onto its back. After 14–20 s (the first 10–16 s,
// or on Go()) it rolls onto its belly and turns (1 s), humps to the sea at .22/s, swims round the circle 9 s dipping under, swims
// back to the edge, humps up .18/s and lies down on its side again (1 s). Everything waits while it is out of view (land 8 open,
// the camera under 30 and B within 14 of the view); fades. The chronicle and a message on the first flick seen near. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class MonkSeal
    {
        public const string CHRON = "mns527";       // «На пляже атолла тюлень-монах подгрёб себе на спину песок и задремал»
        public const string SEEN_T = "Тюлень-монах на пляже!";
        public const double SIZE = 1.7;             // MNS_S
        public const int NS = 14;
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.mnsHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public enum Doing { Rest, Turn, Hump, Swim, Home, Back, Settle }
        public sealed class Grain { public double X, Y, Z, Vx, Vy, Vz, L; }

        // MNS
        public double K, A, E, Cr = .35, T = 12, U, Lat, Ca, X, Y, Z, H, Roll = .6, Pitch, Ph, Fl, Ft = 3, MinWet = 9, MaxDry = -9, OffB, Tt;
        public int Flicks, Swims;
        public bool Init, Said;
        public string Key = "";
        public Doing St = Doing.Rest;
        public double[] B = { 0, 0 };
        public readonly int[] Why = new int[5];     // MNS.why: points, ground, far, ways, swim circles
        public List<Grain> S = new List<Grain>();
        // drawn while Shown: the body at BodyM, the two front flippers at FinM, the NSand grains at SandM (the three.js matrices, 16
        // numbers column by column)
        public bool Shown;
        public int NSand;
        public readonly double[] BodyM = new double[16];
        public readonly double[][] FinM = new double[2][], SandM = new double[NS][];
        readonly double[] m = new double[16], x4 = new double[16];
        readonly LandShape land; readonly Lands lands; readonly ReefShark akl; readonly Hatchlings htc; readonly SeaTurtle trt; readonly SeaKrait plh;
        readonly Tropicbirds ftn; readonly CoconutCrab kkr; readonly FiddlerCrabs skr; readonly FlyingFoxes fbt; readonly SpinnerDolphins vrt; readonly Squid sqd;
        readonly HermitCrabs ots;

        public MonkSeal(LandShape land, Lands lands, ReefShark akl, Hatchlings htc, SeaTurtle trt, SeaKrait plh, Tropicbirds ftn, CoconutCrab kkr, FiddlerCrabs skr,
            FlyingFoxes fbt, SpinnerDolphins vrt, Squid sqd, HermitCrabs ots, int seed = 527)
        {
            this.land = land; this.lands = lands; this.akl = akl; this.htc = htc; this.trt = trt; this.plh = plh; this.ftn = ftn; this.kkr = kkr; this.skr = skr;
            this.fbt = fbt; this.vrt = vrt; this.sqd = sqd; this.ots = ots;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < 2; k++) FinM[k] = new double[16];
            for (int k = 0; k < NS; k++) SandM[k] = new double[16];
        }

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
        void TurnY(double a) { double c = Math.Cos(a), s = Math.Sin(a); Set(x4, c, 0, -s, 0, 1, 0, s, 0, c, 0, 0, 0); Mul(m, x4); }

        // compose(position, the quaternion of Euler (ex, ey, ez, 'YZX'), (sx, sy, sz)) into e
        static void Compose(double[] e, double px, double py, double pz, double ex, double ey, double ez, double sx, double sy, double sz)
        {
            double c1 = Math.Cos(ex / 2), c2 = Math.Cos(ey / 2), c3 = Math.Cos(ez / 2), s1 = Math.Sin(ex / 2), s2 = Math.Sin(ey / 2), s3 = Math.Sin(ez / 2);
            double qx = s1 * c2 * c3 + c1 * s2 * s3, qy = c1 * s2 * c3 + s1 * c2 * s3, qz = c1 * c2 * s3 - s1 * s2 * c3, qw = c1 * c2 * c3 - s1 * s2 * s3;
            double x2 = qx + qx, y2 = qy + qy, z2 = qz + qz, xx = qx * x2, xy = qx * y2, xz = qx * z2, yy = qy * y2, yz = qy * z2, zz = qz * z2, wx = qw * x2, wy = qw * y2, wz = qw * z2;
            Set(e, (1 - (yy + zz)) * sx, (xy + wz) * sx, (xz - wy) * sx, (xy - wz) * sy, (1 - (xx + zz)) * sy, (yz + wx) * sy, (xz + wy) * sz, (yz - wx) * sz, (1 - (xx + yy)) * sz, px, py, pz);
        }

        // toFixed(2) as the prototype writes it (C#'s "F2" rounds the double's exact value the same way)
        static string Fix2(double v) => v.ToString("F2", System.Globalization.CultureInfo.InvariantCulture);

        // trtGround(x, z): free atoll ground (ftnGood) .03–.3 above the water
        bool Ground(double x, double z)
        {
            if (!ftn.Good(x, z)) return false;
            double y = land.Underfoot(x, z);
            return y >= LandShape.WATER + .03 && y <= LandShape.WATER + .3;
        }

        // mnsPos(u, lat): u along the way from B, lat across it
        public double[] Pos(double u, double lat)
        {
            double c = Math.Cos(A), s = Math.Sin(A);
            return new[] { B[0] + c * u - s * lat, B[1] + s * u + c * lat };
        }

        // mnsWater(x, z, dp): open sea (not the lagoon) at least dp deep
        bool Water(double x, double z, double dp)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            return land.Inb(i, j) && !akl.In(x, z) && LandShape.WATER - land.Below(x, z) >= dp;
        }

        // mnsInit(): false with no place («Нет пляжа для тюленя»); B, A and E keep the last way tried, as in the prototype
        public bool Site()
        {
            Key = Fix2(htc.X) + "," + Fix2(htc.Z); Init = false;
            Array.Clear(Why, 0, Why.Length);
            var P = new List<double[]> { new[] { htc.X, htc.Z, 1.3 } };
            if (trt.Init) P.Add(new[] { trt.B[0], trt.B[1], 1 });
            if (plh.Init) P.Add(new[] { plh.X, plh.Z, 2 });
            if (ftn.Init) P.Add(new[] { ftn.X, ftn.Z, 2 });
            if (kkr.Init) { P.Add(new[] { kkr.P[0], kkr.P[1], 2 }); P.Add(new[] { kkr.B[0], kkr.B[1], 2 }); }
            if (skr.Init) P.Add(new[] { skr.X, skr.Z, 1.5 });
            if (fbt.Init && fbt.C != null) P.Add(new[] { fbt.C.X, fbt.C.Z, 1.5 });
            if (vrt.Init) P.Add(new[] { vrt.X, vrt.Z, 2.5 });
            if (sqd.Init) P.Add(new[] { sqd.X, sqd.Z, 2.5 });
            if (ots.C != null) P.Add(new[] { ots.C[0], ots.C[1], 1.5 });
            double[] best = null; double bs = 1e9;
            for (double b = -4; b <= 4.01; b += .25)
                for (double a0 = -4; a0 <= 4.01; a0 += .25)
                {
                    double x = htc.X + a0, z = htc.Z + b, r0 = TerraMath.JsHypot(a0, b);
                    if (r0 > 4) continue;
                    Why[0]++;
                    if (!Ground(x, z)) continue;
                    Why[1]++;
                    bool near = false;
                    foreach (var p in P) if (TerraMath.JsHypot(x - p[0], z - p[1]) < p[2]) { near = true; break; }
                    if (near) continue;
                    Why[2]++;
                    double sc0 = r0 + .3 * TerraMath.Hash(x * 3.7, z * 1.9);
                    if (sc0 >= bs) continue;
                    for (int q = 0; q < 16; q++)
                    {
                        double a = q * .3927, e = htc.Dir(x, z, a);
                        if (e < .3) continue;
                        bool ok = true;
                        for (double d = .1; d < e && ok; d += .1)
                        {
                            double qx = x + Math.Cos(a) * d, qz = z + Math.Sin(a) * d;
                            if (land.Underfoot(qx, qz) >= LandShape.WATER + .03 && !Ground(qx, qz)) ok = false;
                        }
                        if (!ok) continue;
                        Why[3]++;
                        B = new[] { x, z }; A = a; E = e;
                        double cr = 0;
                        foreach (double r in new[] { .35, .25, .15 })
                        {
                            bool w = true;
                            for (int k = 0; k < 8 && w; k++)
                            {
                                var p = Pos(e + .8 + Math.Cos(k * .785) * r, Math.Sin(k * .785) * r);
                                if (!Water(p[0], p[1], .08)) w = false;
                            }
                            if (w) { cr = r; break; }
                        }
                        if (cr == 0) continue;
                        Why[4]++;
                        bs = sc0; best = new[] { x, z, a, e, cr };
                        break;
                    }
                }
            if (best == null) return false;
            B = new[] { best[0], best[1] }; A = best[2]; E = best[3]; Cr = best[4];
            Init = true; St = Doing.Rest; T = 10 + Rand() * 6; U = 0; Lat = 0; Roll = .6; H = A + Math.PI / 2;
            return true;
        }

        public bool Ok() => Init && lands.LandOpen(8) && CamDist() < 30 && TerraMath.JsHypot(B[0] - CamX(), B[1] - CamZ()) < 14;   // mnsOk

        // mnsGo() (G.mnsGo): false with no seal («Нет тюленя») or when it is up already («Тюлень уже не спит»)
        public bool Go()
        {
            if (!Init) return false;
            if (St != Doing.Rest) return false;
            St = Doing.Turn; U = 0; T = 0; Swims++;
            return true;
        }

        void Hide() { Shown = false; NSand = 0; }

        void TurnTo(double h, double k, double d)
        {
            double dh = h - H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); H += dh * Math.Min(1, d * k);
        }

        // updateMns527(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!htc.Init || !lands.LandOpen(8)) { if (Init) { Init = false; K = 0; Key = ""; } Hide(); return; }
            string key = Fix2(htc.X) + "," + Fix2(htc.Z);
            if (St == Doing.Rest && Key != key) Site();
            if (!Init) { Hide(); return; }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0)) { Hide(); return; }
            double Kf = K, Sz = SIZE * Kf, a = A;
            if (!Hold)
            {
                Tt += d; Fl = Math.Max(0, Fl - d);
                if (St == Doing.Rest)
                {
                    U = 0; Lat = 0; Roll += (.6 - Roll) * Math.Min(1, d * 3); TurnTo(a + Math.PI / 2, 3, d);
                    if ((Ft -= d) <= 0)
                    {
                        Ft = 3 + Rand() * 2; Fl = .6; Flicks++;
                        double c = Math.Cos(H), s2 = Math.Sin(H), sx = X + c * .08 * Sz - s2 * .06 * Sz, sz = Z + s2 * .08 * Sz + c * .06 * Sz;
                        for (int q = 0; q < 6; q++)
                        {
                            if (S.Count >= NS) S.RemoveAt(0);
                            var g = new Grain { X = sx, Y = Y + .03, Z = sz };
                            g.Vx = (X - sx) * 2.2 + (Rand() - .5) * .2;
                            g.Vy = .45 + Rand() * .25;
                            g.Vz = (Z - sz) * 2.2 + (Rand() - .5) * .2;
                            g.L = .9;
                            S.Add(g);
                        }
                        if (!Said && CamDist() < 24 && TerraMath.JsHypot(B[0] - CamX(), B[1] - CamZ()) < 10)
                        {
                            Said = true;
                            if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
                        }
                    }
                    if ((T -= d) <= 0) Go();
                }
                else if (St == Doing.Turn)
                {
                    T += d; Roll = .6 * Math.Max(0, 1 - T / .6); TurnTo(a, 4, d);
                    if (T >= 1) { St = Doing.Hump; Roll = 0; H = a; }
                }
                else if (St == Doing.Hump)
                {
                    U += .22 * d; Ph += d * 7; TurnTo(a, 4, d);
                    if (U >= E + .25) { St = Doing.Swim; T = 0; Ca = Math.PI; }
                }
                else if (St == Doing.Swim)
                {
                    T += d;
                    double ce = E + .8, cr = Cr, w = Math.Min(1, T / 1.5);
                    Ca += d * .75;
                    double tu = ce + Math.Cos(Ca) * cr, tl = Math.Sin(Ca) * cr;
                    U += (tu * w + (E + .25) * (1 - w) - U) * Math.Min(1, d * 3); Lat += (tl * w - Lat) * Math.Min(1, d * 3);
                    var p0 = Pos(U, Lat); double to = Math.Atan2(p0[1] - Z, p0[0] - X);
                    TurnTo(to != 0 && !double.IsNaN(to) ? to : H, 3, d);   // atan2(…) || MNS.h
                    if (T >= 9) St = Doing.Home;
                }
                else if (St == Doing.Home)
                {
                    double tu = E + .25;
                    U += (tu - U) * Math.Min(1, d * 1.5); Lat += (0 - Lat) * Math.Min(1, d * 1.5); TurnTo(a + Math.PI, 3, d);
                    if (Math.Abs(U - tu) < .03 && Math.Abs(Lat) < .03) { St = Doing.Back; Lat = 0; }
                }
                else if (St == Doing.Back)
                {
                    U = Math.Max(0, U - .18 * d); Ph += d * 7; TurnTo(a + Math.PI, 4, d);
                    if (U <= 0) { St = Doing.Settle; T = 0; }
                }
                else
                {
                    T += d; Roll = .6 * Math.Min(1, T); TurnTo(a + Math.PI / 2, 3, d);
                    if (T >= 1) { St = Doing.Rest; T = 14 + Rand() * 6; Ft = 2; }
                }
                foreach (var g in S) { g.L -= d; g.X += g.Vx * d; g.Z += g.Vz * d; g.Y += g.Vy * d; g.Vy -= d * 1.6; }
                S.RemoveAll(g => !(g.L > 0));
            }
            var p = Pos(U, Lat);
            double gy = land.Underfoot(p[0], p[1]);
            bool wet = St == Doing.Swim || St == Doing.Home || (St == Doing.Hump || St == Doing.Back) && gy < LandShape.WATER - .02;
            double hum = St == Doing.Hump || St == Doing.Back ? Math.Abs(Math.Sin(Ph)) : 0;
            X = p[0]; Z = p[1];
            if (wet)
            {
                double dive = St == Doing.Swim ? Math.Max(0, Math.Sin(Tt * .8)) * .06 : 0;
                Y = Math.Max(gy, LandShape.WATER - .07 * Sz - dive); Pitch = St == Doing.Swim ? -.15 * Math.Max(0, Math.Cos(Tt * .8)) : 0;
                MinWet = Math.Min(MinWet, LandShape.WATER - Y);
            }
            else
            {
                Y = Math.Max(gy, LandShape.WATER - .05) + .02 * hum; Pitch = .12 * Math.Sin(Ph) * (hum != 0 ? 1 : 0);
                if (St == Doing.Rest) MaxDry = Math.Max(MaxDry, gy - LandShape.WATER);
            }
            if (St == Doing.Rest) OffB = TerraMath.JsHypot(X - B[0], Z - B[1]);
            double breath = St == Doing.Rest ? 1 + .03 * Math.Sin(Tt * 1.3) : 1;
            Compose(BodyM, X, Y, Z, Roll, -H, Pitch, Sz, Sz * breath, Sz * breath);
            double sw = St == Doing.Rest ? (Fl > 0 ? 1.2 * Math.Sin((.6 - Fl) / .6 * Math.PI) : 0) : hum != 0 ? .6 * Math.Sin(Ph) : St == Doing.Swim || St == Doing.Home ? .4 * Math.Sin(Tt * 3) : 0;
            int nf = 0;
            foreach (int sd in new[] { 1, -1 })
            {
                Array.Copy(BodyM, m, 16); Move(.08, .03, .06 * sd); TurnY(-sd * (.5 + (sd > 0 ? sw : sw * .3))); Array.Copy(m, FinM[nf++], 16);
            }
            int n = 0;
            foreach (var g in S)
            {
                double f = Kf * Math.Min(1, g.L / .3);
                Set(SandM[n++], f, 0, 0, 0, f, 0, 0, 0, f, g.X, g.Y, g.Z);
                if (n >= NS) break;
            }
            NSand = n; Shown = true;
        }
    }
}
