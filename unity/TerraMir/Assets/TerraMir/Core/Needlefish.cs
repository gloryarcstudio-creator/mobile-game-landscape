// Needlefish at the surface of the atoll lagoon (step U413), the prototype's updateSrg537 (SRG, srgSite, srgPos, srgSkip): each new
// set of reef cells or of parrotfish corals, a lagoon cell centre (or a quarter off it) whose circle (radius 1.3, then 1.1, .9, .75;
// 24 points) lies in the lagoon at least .22 deep; 1.5 from the eagle ray's loop and the lobsters' corals scores 5 worse; the least
// hash (plus 2 per lost radius) wins. Three needlefish cruise .18 a second round the circle in a loose line just under the surface.
// Every 12–18 s (or Skip()) one picks a heading near its own with 2 of deep lagoon ahead, speeds up (.8 a second for 1 s) and skips
// across the water: 3 leaps of .4 (.35 s each, up to .13 over the surface), a ring and droplets at each touchdown; then it swims back
// to its place in the line (.45 a second). Shown with the reef; fades. The chronicle and a message on the first leap near. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Needlefish
    {
        public const string CHRON = "srg537";       // «В лагуне атолла сарган погнался за рыбкой и поскакал по воде длинными прыжками, как плоский камешек»
        public const string SEEN_T = "Сарган скачет по воде!";
        public const double SIZE = 2.2;             // SRG_S
        public const int NF = 3, NR = 6, ND = 24;   // fish, rings and droplets drawn
        public const int RING = 0xf2fbff, DROP = 0xeaf8ff;   // the rings' colour (at .75, see-through Lambert) and the droplets'
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.srgHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public enum Doing { Cruise, Chase, Skip, Back }
        // a needlefish: its number, how far it lags in the line, where it is, its heading and pitch, what it does, its clock, leaps
        // made, where its leap started [x, z], its tail's clock
        public sealed class Fish { public int Q; public double Lag, X, Y, Z, H, Pitch, U, Sw; public int Sk; public Doing St; public double[] Fr; }
        public sealed class Ring { public double X, Z, A; }
        public sealed class Drop { public double X, Y, Z, Vx, Vz, Vy, L; }

        // SRG
        public double K, Cx, Cz, R = 1.3, A, T = 8, MaxUp, MinWet = 9, Tt;
        public int Sites, Skips, Splashes;
        public bool Init, Said;
        public List<Fish> F = new List<Fish>();
        public List<Ring> Rings = new List<Ring>();   // SRG.R
        public List<Drop> Drops = new List<Drop>();   // SRG.D
        public int[] Why;                           // SRG.why: centres tried, circles in the lagoon, far ones (null until searched)
        // drawn while Shown: the fish at BodyM, the rings at RingM, the droplets at DropM (the three.js matrices, 16 numbers column by
        // column)
        public bool Shown;
        public int NBody, NRing, NDrop;
        public readonly double[][] BodyM = new double[NF][], RingM = new double[NR][], DropM = new double[ND][];
        object seen, cref;                          // SRG.ref (the reef's cells), SRG.cref (the parrotfish's corals)
        readonly LandShape land; readonly CoralReef reef; readonly ReefShark shark; readonly Parrotfish prf; readonly SpinyLobsters lng; readonly EagleRay aet;

        public Needlefish(LandShape land, CoralReef reef, ReefShark shark, Parrotfish prf, SpinyLobsters lng, EagleRay aet, int seed = 537)
        {
            this.land = land; this.reef = reef; this.shark = shark; this.prf = prf; this.lng = lng; this.aet = aet;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < NF; k++) BodyM[k] = new double[16];
            for (int k = 0; k < NR; k++) RingM[k] = new double[16];
            for (int k = 0; k < ND; k++) DropM[k] = new double[16];
        }

        static void Set(double[] e, double a0, double a1, double a2, double a4, double a5, double a6, double a8, double a9, double a10, double a12, double a13, double a14)
        {
            e[0] = a0; e[1] = a1; e[2] = a2; e[3] = 0; e[4] = a4; e[5] = a5; e[6] = a6; e[7] = 0; e[8] = a8; e[9] = a9; e[10] = a10; e[11] = 0; e[12] = a12; e[13] = a13; e[14] = a14; e[15] = 1;
        }

        // compose(position, the quaternion of Euler (0, ey, ez, 'YZX'), (sx, sy, sz)) into e; with both angles 0 it is the identity
        static void Compose(double[] e, double px, double py, double pz, double ey, double ez, double sx, double sy, double sz)
        {
            double c1 = Math.Cos(0 / 2.0), c2 = Math.Cos(ey / 2), c3 = Math.Cos(ez / 2), s1 = Math.Sin(0 / 2.0), s2 = Math.Sin(ey / 2), s3 = Math.Sin(ez / 2);
            double qx = s1 * c2 * c3 + c1 * s2 * s3, qy = c1 * s2 * c3 + s1 * c2 * s3, qz = c1 * c2 * s3 - s1 * s2 * c3, qw = c1 * c2 * c3 - s1 * s2 * s3;
            double x2 = qx + qx, y2 = qy + qy, z2 = qz + qz, xx = qx * x2, xy = qx * y2, xz = qx * z2, yy = qy * y2, yz = qy * z2, zz = qz * z2, wx = qw * x2, wy = qw * y2, wz = qw * z2;
            Set(e, (1 - (yy + zz)) * sx, (xy + wz) * sx, (xz - wy) * sx, (xy - wz) * sy, (1 - (xx + zz)) * sy, (yz + wx) * sy, (xz + wy) * sz, (yz - wx) * sz, (1 - (xx + yy)) * sz, px, py, pz);
        }

        static readonly double[] RADII = { 1.3, 1.1, .9, .75 };
        static readonly double[][] OFFS = { new[] { 0.0, 0 }, new[] { .25, .25 }, new[] { -.25, .25 }, new[] { .25, -.25 }, new[] { -.25, -.25 } };
        static readonly double[] TURNS = { 0, .3, -.3, .6, -.6, .9, -.9, 1.2, -1.2, 1.5, -1.5, 1.8, -1.8 };

        // srgSite(): false with no place («Нет места для сарганов»)
        public bool Site()
        {
            Sites++;
            var Y3 = Why = new int[3];
            var P = new List<double[]>();
            if (aet.Init) P.Add(new[] { aet.Cx, aet.Cz });
            if (lng.Init) P.Add(new[] { (lng.C[0].X + lng.C[1].X) / 2, (lng.C[0].Z + lng.C[1].Z) / 2 });
            bool found = false; double bs = 1e9, bx = 0, bz = 0, br = 0;
            foreach (var r in RADII)
            {
                foreach (int c in reef.Cells)
                    foreach (var o in OFFS)
                    {
                        Y3[0]++;
                        double cx = c % land.W + .5 + o[0], cz = Math.Floor((double)c / land.W) + .5 + o[1]; bool ok = true;
                        for (int q = 0; q < 24 && ok; q++)
                        {
                            double a = q * .2618, x = cx + Math.Cos(a) * r, z = cz + Math.Sin(a) * r;
                            if (!shark.In(x, z) || LandShape.WATER - land.SampleY(x, z) < .22) ok = false;
                        }
                        if (!ok) continue;
                        Y3[1]++;
                        bool fr = false;
                        foreach (var p in P) if (TerraMath.JsHypot(p[0] - cx, p[1] - cz) < 1.5) { fr = true; break; }
                        if (!fr) Y3[2]++;
                        double sc = TerraMath.Hash(cx * 1.3, cz * .7) + (fr ? 5 : 0) + (1.3 - r) * 2;
                        if (sc < bs) { bs = sc; found = true; bx = cx; bz = cz; br = r; }
                    }
                if (found && bs < 5) break;
            }
            if (!found) { Init = false; F = new List<Fish>(); return false; }
            Cx = bx; Cz = bz; R = br; A = TerraMath.Hash(bx, bz) * 6.283; T = 8 + Rand() * 4; Rings = new List<Ring>(); Drops = new List<Drop>();
            F = new List<Fish>();
            for (int q = 0; q < NF; q++) F.Add(new Fish { Q = q, Lag = q * .32, X = 0, Y = LandShape.WATER - .035, Z = 0, H = 0, Pitch = 0, St = Doing.Cruise, U = 0, Sk = 0, Fr = null, Sw = q * 2 });
            foreach (var f in F) { var p = Pos(f); f.X = p[0]; f.Z = p[1]; f.H = p[2]; }
            Init = true;
            return true;
        }

        // srgPos(F): its place in the line [x, z, heading]
        public double[] Pos(Fish f)
        {
            double a = A - f.Lag + .03 * Math.Sin(Tt * .7 + f.Q), r = R + (f.Q - 1) * .08;
            return new[] { Cx + Math.Cos(a) * r, Cz + Math.Sin(a) * r, a + Math.PI / 2 };
        }

        public bool Ok() => Init && reef.Ok();   // srgOk

        // srgSkip() (G.srgSkip): false with no fish («Нет сарганов»), when one is already skipping («Сарган уже прыгает») or with no
        // room ahead («Сарганам тесно»)
        public bool Skip()
        {
            if (!Init) return false;
            foreach (var g in F) if (g.St != Doing.Cruise) return false;
            int o = (int)Math.Floor(Rand() * 3); var f = F[o]; bool has = false; double h = 0;
            foreach (var dh in TURNS)
            {
                double a = f.H + dh; bool ok = true;
                for (double r = .2; r <= 2.05 && ok; r += .2)
                {
                    double x = f.X + Math.Cos(a) * r, z = f.Z + Math.Sin(a) * r;
                    if (!shark.In(x, z) || LandShape.WATER - land.SampleY(x, z) < .15) ok = false;
                }
                if (ok) { h = a; has = true; break; }
            }
            if (!has) return false;
            f.H = h; f.St = Doing.Chase; f.U = 0; Skips++;
            return true;
        }

        void Hide() { Shown = false; NBody = NRing = NDrop = 0; }

        // a touchdown at (x, z): a ring and five droplets
        void Splash(double x, double z)
        {
            if (Rings.Count >= NR) Rings.RemoveAt(0);
            Rings.Add(new Ring { X = x, Z = z, A = 0 });
            for (int q = 0; q < 5; q++)
            {
                if (Drops.Count >= ND) Drops.RemoveAt(0);
                double a = Rand() * 6.283, v = .15 + Rand() * .15;
                Drops.Add(new Drop { X = x, Y = LandShape.WATER, Z = z, Vx = Math.Cos(a) * v, Vz = Math.Sin(a) * v, Vy = .35 + Rand() * .25, L = .8 });
            }
            Splashes++;
        }

        // updateSrg537(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            var pc = prf != null ? prf.C : null;
            if (!ReferenceEquals(reef.Cells, seen) || !ReferenceEquals(pc, cref))
            {
                bool moved = !ReferenceEquals(reef.Cells, seen); seen = reef.Cells; cref = pc;
                if (reef.Cells.Count == 0) { Init = false; F = new List<Fish>(); }
                else if (!Init || !moved || !shark.In(Cx, Cz)) Site();
            }
            bool on = Ok(); K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Hide(); return; }
            double S = SIZE * K, top = LandShape.WATER - .035;
            bool near = CamDist() < 24 && TerraMath.JsHypot(Cx - CamX(), Cz - CamZ()) < 10;
            if (!Hold)
            {
                Tt += d; A += .18 / R * d;
                if ((T -= d) <= 0) { T = 12 + Rand() * 6; Skip(); }
                foreach (var f in F)
                {
                    var P = Pos(f); f.Sw += d * (f.St == Doing.Cruise ? 8 : 16);
                    if (f.St == Doing.Cruise)
                    {
                        f.X += (P[0] - f.X) * Math.Min(1, d * 3); f.Z += (P[1] - f.Z) * Math.Min(1, d * 3);
                        double dh = P[2] - f.H; f.H += Math.Atan2(Math.Sin(dh), Math.Cos(dh)) * Math.Min(1, d * 3); f.Y = top; f.Pitch = 0;
                    }
                    else if (f.St == Doing.Chase)
                    {
                        f.U += d; f.X += Math.Cos(f.H) * .8 * d; f.Z += Math.Sin(f.H) * .8 * d; f.Y = top;
                        if (f.U >= 1) { f.St = Doing.Skip; f.U = 0; f.Sk = 0; f.Fr = new[] { f.X, f.Z }; }
                    }
                    else if (f.St == Doing.Skip)
                    {
                        f.U += d; double e = Math.Min(1, f.U / .35), ux = Math.Cos(f.H), uz = Math.Sin(f.H);
                        f.X = f.Fr[0] + ux * .4 * e; f.Z = f.Fr[1] + uz * .4 * e;
                        f.Y = LandShape.WATER + .13 * Math.Sin(Math.PI * e) - .02 * (1 - Math.Sin(Math.PI * e)); f.Pitch = .6 * Math.Cos(Math.PI * e);
                        MaxUp = Math.Max(MaxUp, f.Y - LandShape.WATER);
                        if (e >= 1)
                        {
                            Splash(f.X, f.Z); f.Sk++; f.U = 0; f.Fr = new[] { f.X, f.Z };
                            if (f.Sk == 1 && !Said && near)
                            {
                                Said = true;
                                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
                            }
                            if (f.Sk >= 3 || !shark.In(f.X + ux * .4, f.Z + uz * .4)) { f.St = Doing.Back; f.U = 0; f.Y = top; f.Pitch = 0; }
                        }
                    }
                    else
                    {
                        double dx = P[0] - f.X, dz = P[1] - f.Z, L = TerraMath.JsHypot(dx, dz);
                        if (L < .03) f.St = Doing.Cruise;
                        else
                        {
                            double v = Math.Min(L, .45 * d); f.X += dx / L * v; f.Z += dz / L * v;
                            double dh = Math.Atan2(dz, dx) - f.H; f.H += Math.Atan2(Math.Sin(dh), Math.Cos(dh)) * Math.Min(1, d * 5); f.Y = top;
                        }
                    }
                    if (f.St != Doing.Skip) MinWet = Math.Min(MinWet, LandShape.WATER - f.Y);
                }
                foreach (var g in Rings) g.A += d;
                Rings.RemoveAll(g => !(g.A < 1.2));
                foreach (var p in Drops) { p.L -= d; p.X += p.Vx * d; p.Z += p.Vz * d; p.Y += p.Vy * d; p.Vy -= d * 1.6; }
                Drops.RemoveAll(p => !(p.L > 0 && p.Y > LandShape.WATER - .02));
            }
            int n = 0;
            foreach (var f in F) Compose(BodyM[n++], f.X, f.Y, f.Z, -f.H + (f.St == Doing.Skip ? 0 : .12 * Math.Sin(f.Sw)), f.Pitch, S, S, S);
            NBody = n; n = 0;
            foreach (var g in Rings) { double s = K * (.6 + g.A * 2.2); Compose(RingM[n++], g.X, LandShape.WATER + .006, g.Z, 0, 0, s, 1, s); }
            NRing = n; n = 0;
            foreach (var p in Drops) { double s = K * Math.Min(1, p.L / .3); Compose(DropM[n++], p.X, p.Y, p.Z, 0, 0, s, s, s); }
            NDrop = n;
            Shown = true;
        }
    }
}
