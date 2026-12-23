// A sea hare grazing on the atoll lagoon's floor (step U415), the prototype's updateApl539 (APL, aplFree, aplSite, aplPoke): each new
// set of reef cells or of parrotfish corals, a point on the .25 grid of the lagoon cells whose centre and ring (radius .3, then .22;
// 12 points and as many at half the radius) are free: first the sea cucumber's floor (sand .22–.9 deep, off the corals and the older
// floor scenes), then looser (corals .1 away, .25 from the other lagoon scenes, .35 from the lobsters' corals, .25 from the eagle
// ray's dig points); always .5 from the sea cucumber's strip; the least 2 |depth - .45| + 1 near another scene + .3 hash wins. Seven
// algae tufts round the centre. The sea hare crawls round the ring .03 a second, dipping its head to graze. Every 20–30 s (or Poke())
// a yellow wrasse swims in from 1.2 away (.5 a second), nips it (.5 s) and darts off; the hare squirts a purple ink cloud (12 puffs
// that swell, drift up and shrink in 5 s) and flaps up to .1 over the floor (kept .17 under the surface) 1.6 radians round the ring
// in 3 s, then settles and grazes. Shown with the reef; fades. The chronicle and a message on the first ink near. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class SeaHare
    {
        public const string CHRON = "apl539";       // «На дне лагуны атолла морской заяц щипал водоросли. Когда его ущипнул губан, он выпустил облако фиолетовых чернил и уплыл, взмахивая складками на спине, будто крыльями»
        public const string SEEN_T = "Морской заяц выпустил чернила!";
        public const double SIZE = 2.2;             // APL_S
        public const int NG = 7, NI = 12;           // algae tufts and ink puffs
        public const int INK = 0x7a2aa8;            // the ink's colour (at .6, see-through Lambert)
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.aplHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public enum Doing { Crawl, Swim }
        public enum Swim { Off, In, Nip, Away }    // the wrasse: away, swimming in, nipping, darting off
        // an ink puff: where it is, its drift, its age (below 0 before it shows) and size
        public sealed class Puff { public double X, Y, Z, Vx, Vz, Vy, Age, R; }
        // the wrasse: what it does, where it is, its heading, its clock, the way it came in (and leaves), its fade
        public sealed class Wrasse { public Swim St = Swim.Off; public double X, Y, Z, H, U, Dir, K; }

        // APL
        public double K, X, Z, R = .3, A, T = 22, U, Lift, Hx, Hy, Hz, H, MaxLift, MaxFloat, MinWet = 9, Tt;
        public int Sites, Lv, Pokes, Inks, Swims, MaxPuffs;
        public bool Init, Said;
        public Doing St = Doing.Crawl;
        public List<double[]> G = new List<double[]>();   // the algae tufts [x, z, angle]
        public List<Puff> I = new List<Puff>();
        public Wrasse F = new Wrasse();
        public int[] Why;                           // APL.why: grid points, free ones, free rings (null until searched)
        // drawn while Shown: the sea hare at BodyM, its two flaps at WingM, the tufts at AlgaM, with FishShown the wrasse at FishM, the
        // ink puffs at InkM (the three.js matrices, 16 numbers column by column)
        public bool Shown, FishShown;
        public int NWing, NAlga, NInk;
        public readonly double[] BodyM = new double[16], FishM = new double[16];
        public readonly double[][] WingM = new double[2][], AlgaM = new double[NG][], InkM = new double[NI][];
        readonly double[] x4 = new double[16], t4 = new double[16];
        object seen, cref;                          // APL.ref (the reef's cells), APL.cref (the parrotfish's corals)
        readonly LandShape land; readonly CoralReef reef; readonly ReefShark shark; readonly Parrotfish prf; readonly Cassiopea csp; readonly SpinyLobsters lng;
        readonly EagleRay aet; readonly SeaCucumber glt;

        public SeaHare(LandShape land, CoralReef reef, ReefShark shark, Parrotfish prf, Cassiopea csp, SpinyLobsters lng, EagleRay aet, SeaCucumber glt, int seed = 539)
        {
            this.land = land; this.reef = reef; this.shark = shark; this.prf = prf; this.csp = csp; this.lng = lng; this.aet = aet; this.glt = glt;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < 2; k++) WingM[k] = new double[16];
            for (int k = 0; k < NG; k++) AlgaM[k] = new double[16];
            for (int k = 0; k < NI; k++) InkM[k] = new double[16];
        }

        static void Set(double[] e, double a0, double a1, double a2, double a4, double a5, double a6, double a8, double a9, double a10, double a12, double a13, double a14)
        {
            e[0] = a0; e[1] = a1; e[2] = a2; e[3] = 0; e[4] = a4; e[5] = a5; e[6] = a6; e[7] = 0; e[8] = a8; e[9] = a9; e[10] = a10; e[11] = 0; e[12] = a12; e[13] = a13; e[14] = a14; e[15] = 1;
        }

        // compose(position, the quaternion of Euler (0, ey, ez, 'YZX'), (sx, sy, sz)) into e; with both angles 0 it is the identity, and
        // with ez 0 it is the rotation by ey about y (setFromAxisAngle)
        static void Compose(double[] e, double px, double py, double pz, double ey, double ez, double sx, double sy, double sz)
        {
            double c1 = Math.Cos(0 / 2.0), c2 = Math.Cos(ey / 2), c3 = Math.Cos(ez / 2), s1 = Math.Sin(0 / 2.0), s2 = Math.Sin(ey / 2), s3 = Math.Sin(ez / 2);
            double qx = s1 * c2 * c3 + c1 * s2 * s3, qy = c1 * s2 * c3 + s1 * c2 * s3, qz = c1 * c2 * s3 - s1 * s2 * c3, qw = c1 * c2 * c3 - s1 * s2 * s3;
            double x2 = qx + qx, y2 = qy + qy, z2 = qz + qz, xx = qx * x2, xy = qx * y2, xz = qx * z2, yy = qy * y2, yz = qy * z2, zz = qz * z2, wx = qw * x2, wy = qw * y2, wz = qw * z2;
            Set(e, (1 - (yy + zz)) * sx, (xy + wz) * sx, (xz - wy) * sx, (xy - wz) * sy, (1 - (xx + zz)) * sy, (yz + wx) * sy, (xz + wy) * sz, (yz - wx) * sz, (1 - (xx + yy)) * sz, px, py, pz);
        }

        // three.js's Matrix4.multiply (a = a · b), column by column
        void Mul(double[] a, double[] b)
        {
            var c = t4; Array.Copy(a, c, 16);
            for (int j = 0; j < 4; j++)
                for (int r = 0; r < 4; r++)
                    a[j * 4 + r] = c[r] * b[j * 4] + c[4 + r] * b[j * 4 + 1] + c[8 + r] * b[j * 4 + 2] + c[12 + r] * b[j * 4 + 3];
        }

        // aplFree(x, z, lv)
        public bool Free(double x, double z, int lv)
        {
            if (lv != 0)
            {
                if (!csp.Free(x, z, .1) || !lng.Far(x, z, .25)) return false;
                if (lng.Init) foreach (var c in lng.C) if (TerraMath.JsHypot(c.X - x, c.Z - z) < .35) return false;
                if (aet.Init) foreach (var p in aet.Sd) if (TerraMath.JsHypot(p[0] - x, p[1] - z) < .25) return false;
            }
            else if (!glt.Free(x, z)) return false;
            if (glt.Init)
            {
                double ax = glt.Pa[0], az = glt.Pa[1], vx = glt.Pb[0] - ax, vz = glt.Pb[1] - az, L2 = vx * vx + vz * vz;
                if (L2 == 0) L2 = 1;
                double u = Math.Max(0, Math.Min(1, ((x - ax) * vx + (z - az) * vz) / L2));
                if (TerraMath.JsHypot(x - ax - vx * u, z - az - vz * u) < .5) return false;
            }
            return true;
        }

        static readonly int[] LVS = { 0, 1, 1, 1 };
        static readonly double[] RS = { .3, .3, .22, .15 };
        public bool Narrow;   // step U672: a fourth look, for a ring of .15 (the cove's sand lies in small patches)

        // aplSite(): false with no place («Нет места для морского зайца»)
        public bool Site()
        {
            Sites++;
            var Y3 = Why = new int[3];
            bool found = false; double bs = 1e9, bx = 0, bz = 0, br = 0; int bl = 0;
            for (int pass = 0; pass < (Narrow ? 4 : 3); pass++)
            {
                int lv = LVS[pass]; double R0 = RS[pass];
                foreach (int c in reef.Cells)
                {
                    int i = c % land.W; double j = Math.Floor((double)c / land.W);
                    for (int b = 0; b < 4; b++)
                        for (int a = 0; a < 4; a++)
                        {
                            double x = i + .125 + a * .25, z = j + .125 + b * .25;
                            Y3[0]++;
                            if (!Free(x, z, lv)) continue;
                            Y3[1]++;
                            bool ok = true;
                            for (int q = 0; q < 12 && ok; q++)
                            {
                                double h = q * .5236;
                                if (!Free(x + Math.Cos(h) * R0, z + Math.Sin(h) * R0, lv) || !Free(x + Math.Cos(h) * R0 / 2, z + Math.Sin(h) * R0 / 2, lv)) ok = false;
                            }
                            if (!ok) continue;
                            Y3[2]++;
                            double sc = 2 * Math.Abs(LandShape.WATER - land.SampleY(x, z) - .45) + (lng.Far(x, z, .6) ? 0 : 1) + .3 * TerraMath.Hash(x * 1.3, z * 2.1);
                            if (sc < bs) { bs = sc; found = true; bx = x; bz = z; br = R0; bl = lv; }
                        }
                }
                if (found) break;
            }
            if (!found) { Init = false; return false; }
            X = bx; Z = bz; R = br; Lv = bl; A = TerraMath.Hash(bx, bz) * 6.283; St = Doing.Crawl; T = 14 + Rand() * 6; I = new List<Puff>(); F.St = Swim.Off; Lift = 0;
            G = new List<double[]>();
            for (int q = 0; q < NG; q++)
            {
                double a = q * .8976 + .3, r = q == 6 ? 0 : R * (.4 + .2 * (q % 2));
                G.Add(new[] { X + Math.Cos(a) * r, Z + Math.Sin(a) * r, TerraMath.Hash(q, X) * 6.283 });
            }
            Init = true;
            return true;
        }

        public bool Ok() => Init && reef.Ok();   // aplOk

        // aplPoke() (G.aplPoke): false with no sea hare («Нет морского зайца») or while it swims or the wrasse is about («Губан уже
        // здесь»)
        public bool Poke()
        {
            if (!Init) return false;
            if (St != Doing.Crawl || F.St != Swim.Off) return false;
            bool has = false; double dir = 0;
            for (int q = 0; q < 8 && !has; q++)
            {
                double a = H + Math.PI * .5 + q * .785, x = Hx + Math.Cos(a) * 1.2, z = Hz + Math.Sin(a) * 1.2;
                if (shark.In(x, z) && LandShape.WATER - land.SampleY(x, z) >= .25) { dir = a; has = true; }
            }
            if (!has) dir = H;
            F.Dir = dir; F.X = Hx + Math.Cos(dir) * 1.2; F.Z = Hz + Math.Sin(dir) * 1.2; F.St = Swim.In; F.U = 0; F.K = 0; Pokes++;
            return true;
        }

        void Hide() { Shown = false; FishShown = false; NWing = NAlga = NInk = 0; }

        // the wrasse's swimming height at (x, z)
        double Fy(double x, double z) => Math.Min(LandShape.WATER - .06, land.SampleY(x, z) + .1);

        // updateApl539(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            var pc = prf != null ? prf.C : null;
            if (!ReferenceEquals(reef.Cells, seen) || !ReferenceEquals(pc, cref))
            {
                bool moved = !ReferenceEquals(reef.Cells, seen); seen = reef.Cells; cref = pc;
                if (reef.Cells.Count == 0) Init = false;
                else if (!Init || !moved || !shark.In(X, Z)) Site();
            }
            bool on = Ok(); K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Hide(); return; }
            double S = SIZE * K;
            bool near = CamDist() < 24 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 10;
            if (!Hold)
            {
                Tt += d;
                if (St == Doing.Crawl)
                {
                    A += .03 / R * d * (.6 + .4 * Math.Max(0, Math.Sin(Tt * .8))); Lift += (0 - Lift) * Math.Min(1, d * 3);
                    if ((T -= d) <= 0) { T = 20 + Rand() * 10; Poke(); }
                }
                else
                {
                    U += d; double f = Math.Min(1, U / 3); A += 1.6 / 3 * d; Lift = .1 * Math.Sin(Math.PI * Math.Min(1, f * 1.15));
                    if (f >= 1) { St = Doing.Crawl; Lift = 0; }
                }
                Hx = X + Math.Cos(A) * R; Hz = Z + Math.Sin(A) * R;
                if (St == Doing.Swim) { Lift = Math.Min(Lift, Math.Max(0, LandShape.WATER - land.SampleY(Hx, Hz) - .17)); MaxLift = Math.Max(MaxLift, Lift); }
                H = A + Math.PI / 2; Hy = land.SampleY(Hx, Hz) + Lift;
                MinWet = Math.Min(MinWet, LandShape.WATER - (Hy + .05 * SIZE));
                if (St == Doing.Crawl) MaxFloat = Math.Max(MaxFloat, Lift);
                if (F.St == Swim.In)
                {
                    F.K = Math.Min(1, F.K + d * 2);
                    double tx = Hx + Math.Cos(H) * .14, tz = Hz + Math.Sin(H) * .14, dx = tx - F.X, dz = tz - F.Z, L = TerraMath.JsHypot(dx, dz);
                    F.H = Math.Atan2(dz, dx);
                    if (L < .04) { F.St = Swim.Nip; F.U = 0; }
                    else { double v = Math.Min(L, .5 * d); F.X += dx / L * v; F.Z += dz / L * v; }
                    F.Y = Fy(F.X, F.Z);
                }
                else if (F.St == Swim.Nip)
                {
                    F.U += d;
                    double tx = Hx + Math.Cos(H) * .14, tz = Hz + Math.Sin(H) * .14;
                    F.X = tx + Math.Cos(F.H) * .02 * Math.Sin(F.U * 30); F.Z = tz + Math.Sin(F.H) * .02 * Math.Sin(F.U * 30); F.Y = Fy(F.X, F.Z);
                    if (F.U >= .5)
                    {
                        F.St = Swim.Away; F.U = 0; F.H = F.Dir; St = Doing.Swim; U = 0; Inks++; Swims++;
                        for (int q = 0; q < 12; q++)
                        {
                            double a = q * .5236 + Rand() * .4;
                            var p = new Puff { X = Hx + Math.Cos(a) * .03 };
                            p.Y = Hy + .04 + Rand() * .03; p.Z = Hz + Math.Sin(a) * .03; p.Vx = Math.Cos(a) * .05; p.Vz = Math.Sin(a) * .05;
                            p.Vy = .02 + Rand() * .02; p.Age = -q * .05; p.R = .2 + Rand() * .1;
                            I.Add(p);
                        }
                        if (I.Count > NI) I.RemoveRange(0, I.Count - NI);
                        if (!Said && near)
                        {
                            Said = true;
                            if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
                        }
                    }
                }
                else if (F.St == Swim.Away)
                {
                    F.U += d; F.X += Math.Cos(F.H) * 1.6 * d; F.Z += Math.Sin(F.H) * 1.6 * d; F.Y = shark.In(F.X, F.Z) ? Fy(F.X, F.Z) : F.Y;
                    if (F.U > .6) F.K = Math.Max(0, F.K - d * 2.5);
                    if (F.K <= 0 || F.U > 1.5) F.St = Swim.Off;
                }
                foreach (var p in I)
                {
                    p.Age += d;
                    if (p.Age > 0) { p.X += p.Vx * d; p.Z += p.Vz * d; p.Y = Math.Min(LandShape.WATER - .05, p.Y + p.Vy * d); p.Vx *= 1 - d * .6; p.Vz *= 1 - d * .6; }
                }
                I.RemoveAll(p => !(p.Age < 5));
            }
            double wy = St == Doing.Swim ? .9 * Math.Sin(Tt * 7) : .12 * Math.Sin(Tt * 2), dip = St == Doing.Crawl ? .12 * Math.Max(0, Math.Sin(Tt * 1.3)) : -.1;
            Compose(BodyM, Hx, Hy, Hz, -H, -dip, S, S, S);
            int n = 0;
            for (int sd = 1; sd >= -1; sd -= 2)
            {
                var m = WingM[n++]; Array.Copy(BodyM, m, 16);
                Set(x4, 1, 0, 0, 0, 1, 0, 0, 0, 1, 0, .04, 0); Mul(m, x4);
                Set(x4, 1, 0, 0, 0, 1, 0, 0, 0, sd, 0, 0, 0); Mul(m, x4);
                double ax = -(.5 + wy), c = Math.Cos(ax), s = Math.Sin(ax);
                Set(x4, 1, 0, 0, 0, c, s, 0, -s, c, 0, 0, 0); Mul(m, x4);
            }
            NWing = n; n = 0;
            foreach (var g in G) Compose(AlgaM[n++], g[0], land.SampleY(g[0], g[1]), g[1], g[2], 0, K * 1.6, K * 1.6 * (1 + .06 * Math.Sin(Tt * 1.7 + g[2])), K * 1.6);
            NAlga = n;
            FishShown = F.St != Swim.Off && F.K > 0;
            if (FishShown) { double fs = SIZE * K * F.K; Compose(FishM, F.X, F.Y, F.Z, -F.H + .15 * Math.Sin(Tt * 14), 0, fs, fs, fs); }
            n = 0;
            foreach (var p in I)
            {
                if (p.Age < 0) continue;
                double g = K * p.R * Math.Min(1, p.Age / 1.5) * Math.Min(1, (5 - p.Age) / 1.5);
                Compose(InkM[n++], p.X, p.Y, p.Z, 0, 0, g, g * .8, g);
            }
            NInk = n; MaxPuffs = Math.Max(MaxPuffs, n);
            Shown = true;
        }
    }
}
