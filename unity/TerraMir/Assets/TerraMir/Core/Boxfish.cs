// Yellow boxfish at a coral head in the atoll's lagoon (step U401), the prototype's updateKzv525 (KZV, kzvFar, kzvSite, kzvOk,
// kzvBlow): each time the reef looks at the lagoon again or the parrotfish's coral list changes (and the boxfish's coral is gone or,
// with new reef cells, out of the lagoon) the coral is looked for among the parrotfish's corals: .25 or more of water over its top,
// the floor .4–1.4 deep, .5 from the centres of the lagoon floor's other scenes (the jellyfish too), at least 2 sand points (free
// as the jellyfish's sand within .15, .2 deep, a straight way of water to them) .4, .55 or .7 out in 12 directions; the most sand
// points (up to 6) and the depth nearest .8 first. Two boxfish circle the coral .22 and .28 out, .06–.14 over its top, .08 a second.
// Every 9–15 s (or on Blow()) one swims .15 a second to a sand point, tips head down (.6 s), blows three jets (1.2 s; sand puffs
// rise and settle), pecks (.8 s) and swims back to its circle. Shown with the reef; it fades in and out. The chronicle and a message
// on the first blow seen near. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Boxfish
    {
        public const string CHRON = "kzv525";       // «В лагуне атолла кузовок выдул струёй воды песок со дна и подобрал, что там пряталось»
        public const string SEEN_T = "Кузовок роется в песке!";
        public const double SIZE = 3.2;             // KZV_S
        public const int NP = 18;
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.kzvHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public enum Doing { Hover, Go, Tilt, Blow, Peck, Back }
        public sealed class Fish { public int Q, Jet; public double A, R, Dir, Dy, X, Y, Z, H, Pitch, U, Fin, Tail, Ox; public double[] S; public Doing St; }
        public sealed class Puff { public double X, Y, Z, Vx, Vy, Vz, L; }

        // KZV
        public double K, X, Z, Top, Dep, T = 6, MaxDip = 9, MinWet = 9, Tt;
        public int Sites, Blows, Puffs;
        public bool Init, Said;
        public List<double[]> Sd = new List<double[]>();
        public List<Fish> F = new List<Fish>();
        public List<Puff> P = new List<Puff>();
        public readonly int[] Why = new int[4];     // KZV.why: corals, water enough, far from the others, sand enough
        List<int> seen;                             // KZV.ref
        List<Parrotfish.Coral> cref;                // KZV.cref
        // drawn while Shown: NFish bodies at BodyM and their tails at TailM, the NFin fins at FinM, the NPuff sand puffs at PuffM (the
        // three.js matrices, 16 numbers column by column)
        public bool Shown;
        public int NFish, NFin, NPuff;
        public readonly double[][] BodyM = new double[2][], TailM = new double[2][], FinM = new double[4][], PuffM = new double[NP][];
        readonly double[] m = new double[16], x4 = new double[16], body = new double[16];
        readonly LandShape land; readonly CoralReef reef; readonly ReefShark shark; readonly Parrotfish prf; readonly Cassiopea csp;
        readonly GardenEels gel; readonly GobyShrimp gby; readonly Lionfish lnf; readonly MorayEel mrn; readonly ClownFish amf; readonly MantisShrimp rkb;
        readonly Triggerfish spn; readonly CleanerStation chs; readonly Seahorses kon; readonly GiantClam trd; readonly CoralSpawning knr; readonly Dugong dgn;

        public Boxfish(LandShape land, CoralReef reef, ReefShark shark, Parrotfish prf, Cassiopea csp, GardenEels gel, GobyShrimp gby, Lionfish lnf, MorayEel mrn,
            ClownFish amf, MantisShrimp rkb, Triggerfish spn, CleanerStation chs, Seahorses kon, GiantClam trd, CoralSpawning knr, Dugong dgn, int seed = 525)
        {
            this.land = land; this.reef = reef; this.shark = shark; this.prf = prf; this.csp = csp; this.gel = gel; this.gby = gby; this.lnf = lnf; this.mrn = mrn;
            this.amf = amf; this.rkb = rkb; this.spn = spn; this.chs = chs; this.kon = kon; this.trd = trd; this.knr = knr; this.dgn = dgn;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < 2; k++) { BodyM[k] = new double[16]; TailM[k] = new double[16]; }
            for (int k = 0; k < 4; k++) FinM[k] = new double[16];
            for (int k = 0; k < NP; k++) PuffM[k] = new double[16];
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
        void TurnX(double a) { double c = Math.Cos(a), s = Math.Sin(a); Set(x4, 1, 0, 0, 0, c, s, 0, -s, c, 0, 0, 0); Mul(m, x4); }
        void TurnY(double a) { double c = Math.Cos(a), s = Math.Sin(a); Set(x4, c, 0, -s, 0, 1, 0, s, 0, c, 0, 0, 0); Mul(m, x4); }

        // compose(position, the quaternion of Euler (ex, ey, ez, 'YZX'), (s, s, s)) into m
        void Compose(double px, double py, double pz, double ex, double ey, double ez, double s)
        {
            double c1 = Math.Cos(ex / 2), c2 = Math.Cos(ey / 2), c3 = Math.Cos(ez / 2), s1 = Math.Sin(ex / 2), s2 = Math.Sin(ey / 2), s3 = Math.Sin(ez / 2);
            double qx = s1 * c2 * c3 + c1 * s2 * s3, qy = c1 * s2 * c3 + s1 * c2 * s3, qz = c1 * c2 * s3 - s1 * s2 * c3, qw = c1 * c2 * c3 - s1 * s2 * s3;
            double x2 = qx + qx, y2 = qy + qy, z2 = qz + qz, xx = qx * x2, xy = qx * y2, xz = qx * z2, yy = qy * y2, yz = qy * z2, zz = qz * z2, wx = qw * x2, wy = qw * y2, wz = qw * z2;
            Set(m, (1 - (yy + zz)) * s, (xy + wz) * s, (xz - wy) * s, (xy - wz) * s, (1 - (xx + zz)) * s, (yz + wx) * s, (xz + wy) * s, (yz - wx) * s, (1 - (xx + yy)) * s, px, py, pz);
        }

        List<Parrotfish.Coral> Corals() => prf != null ? prf.C : new List<Parrotfish.Coral>();

        // kzvFar(x, z): .5 from the lagoon floor's other scenes
        public bool Far(double x, double z)
        {
            var Q = new List<double[]>();
            if (gel != null && gel.Init) Q.Add(new[] { gel.Cx, gel.Cz });
            if (gby != null && gby.Init) Q.Add(new[] { gby.X, gby.Z });
            if (lnf != null && lnf.Init) Q.Add(new[] { lnf.Cx, lnf.Cz });
            if (mrn != null && mrn.Init) Q.Add(new[] { mrn.Rx, mrn.Rz });
            if (amf != null && amf.Init) Q.Add(new[] { amf.X, amf.Z });
            if (rkb != null && rkb.Init) Q.Add(new[] { rkb.X, rkb.Z });
            if (spn != null && spn.Init) Q.Add(new[] { spn.X, spn.Z });
            if (chs != null && chs.Init) Q.Add(new[] { chs.X, chs.Z });
            if (kon != null && kon.Init) Q.Add(new[] { kon.X, kon.Z });
            if (trd != null && trd.Init) Q.Add(new[] { trd.X, trd.Z });
            if (knr != null && knr.Init) Q.Add(new[] { knr.X, knr.Z });
            if (csp != null && csp.Init) Q.Add(new[] { csp.X, csp.Z });
            if (dgn != null && dgn.Init) Q.Add(new[] { dgn.Cx, dgn.Cz });
            foreach (var p in Q) if (TerraMath.JsHypot(x - p[0], z - p[1]) < .5) return false;
            return true;
        }

        // kzvSite()
        void Site()
        {
            Sites++;
            Parrotfish.Coral best = null; List<double[]> bsd = null; double bs = 1e9;
            Array.Clear(Why, 0, Why.Length);
            foreach (var C in Corals())
            {
                Why[0]++;
                double dp = LandShape.WATER - C.Y;
                if (LandShape.WATER - C.Top < .25 || dp < .4 || dp > 1.4) continue;
                Why[1]++;
                if (!Far(C.X, C.Z)) continue;
                Why[2]++;
                var sd = new List<double[]>();
                for (int q = 0; q < 12; q++)
                {
                    double a = q * .5236;
                    foreach (double r in new[] { .4, .55, .7 })
                    {
                        double x = C.X + Math.Cos(a) * r, z = C.Z + Math.Sin(a) * r;
                        if (csp.Free(x, z, .15) && LandShape.WATER - land.SampleY(x, z) >= .2 && prf.Path(C.X, C.Z, x, z)) { sd.Add(new[] { x, z }); break; }
                    }
                }
                if (sd.Count < 2) continue;
                Why[3]++;
                double sc = -Math.Min(6, sd.Count) + Math.Abs(dp - .8) + .01 * TerraMath.Hash(C.X * 2.3, C.Z * 1.1);
                if (sc < bs) { bs = sc; best = C; bsd = sd; }
            }
            if (best == null) { Init = false; F = new List<Fish>(); return; }   // «Нет коралла для кузовков»
            X = best.X; Z = best.Z; Top = best.Top; Dep = LandShape.WATER - best.Y; Sd = bsd;
            double hy = Math.Min(LandShape.WATER - .08, best.Top + .08);
            F = new List<Fish>();
            for (int q = 0; q < 2; q++) F.Add(new Fish { Q = q, A = q * 3.1416, R = .22 + .06 * q, Dir = q != 0 ? -1 : 1, Dy = q != 0 ? .04 : -.02, X = best.X, Y = hy, Z = best.Z, St = Doing.Hover, Fin = q * 2 });
            foreach (var f in F) { f.X = best.X + Math.Cos(f.A) * f.R; f.Z = best.Z + Math.Sin(f.A) * f.R; f.H = f.A + f.Dir * Math.PI / 2; }
            P = new List<Puff>(); T = 6 + Rand() * 4; Init = true;
        }

        public bool Ok() => Init && reef.Ok();   // kzvOk

        // kzvBlow() (G.kzvBlow): false with no boxfish («Нет кузовков») or one already at the sand («Кузовок уже копает»)
        public bool Blow()
        {
            if (!Init) return false;
            foreach (var f in F) if (f.St != Doing.Hover) return false;
            var g = F[Rand() < .5 ? 0 : 1]; var s = Sd[(int)Math.Floor(Rand() * Sd.Count)];
            g.St = Doing.Go; g.U = 0; g.S = s; Blows++;
            return true;
        }

        void Hide() { Shown = false; NFish = NFin = NPuff = 0; }

        bool OnCoral()
        {
            foreach (var C in Corals()) if (Math.Abs(C.X - X) < 1e-6 && Math.Abs(C.Z - Z) < 1e-6) return true;
            return false;
        }

        // face(F, tx, tz, k)
        static void Face(Fish f, double tx, double tz, double k, double d)
        {
            double dh = Math.Atan2(tz - f.Z, tx - f.X) - f.H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); f.H += dh * Math.Min(1, d * k);
        }

        // mv(F, tx, ty, tz, sp): true when there
        static bool Mv(Fish f, double tx, double ty, double tz, double sp, double d)
        {
            double dx = tx - f.X, dy = ty - f.Y, dz = tz - f.Z, L = TerraMath.JsHypot(dx, dy, dz);
            if (L < .004) return true;
            double v = Math.Min(L, sp * d); f.X += dx / L * v; f.Y += dy / L * v; f.Z += dz / L * v;
            if (TerraMath.JsHypot(dx, dz) > .01) Face(f, tx, tz, 3, d);
            return false;
        }

        // puff(s): six sand puffs at s
        void Blowout(double[] s)
        {
            for (int q = 0; q < 6; q++)
            {
                if (P.Count >= NP) P.RemoveAt(0);
                double a = Rand() * 6.283, v = .05 + Rand() * .08;
                var p = new Puff { X = s[0], Y = land.SampleY(s[0], s[1]) + .01, Z = s[1], Vx = Math.Cos(a) * v, Vz = Math.Sin(a) * v };
                p.Vy = .1 + Rand() * .08; p.L = 1.6;
                P.Add(p);
            }
            Puffs++;
        }

        // updateKzv525(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            var pc = prf != null ? prf.C : null;
            if (!ReferenceEquals(reef.Cells, seen) || !ReferenceEquals(pc, cref))
            {
                bool moved = !ReferenceEquals(reef.Cells, seen); seen = reef.Cells; cref = pc;
                if (reef.Cells.Count == 0) { Init = false; F = new List<Fish>(); }
                else if (!Init || moved && !shark.In(X, Z) || !OnCoral()) Site();
            }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Hide(); return; }
            double S = SIZE * K, top = LandShape.WATER - .07;
            bool near = CamDist() < 24 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 10;
            if (!Hold)
            {
                Tt += d;
                if ((T -= d) <= 0) { T = 9 + Rand() * 6; Blow(); }
                foreach (var f in F)
                {
                    double hy = Math.Min(top, Top + .08 + f.Dy + .012 * Math.Sin(Tt * .9 + f.Q * 2));
                    if (f.St == Doing.Hover)
                    {
                        f.A += f.Dir * .08 / f.R * d;
                        double tx = X + Math.Cos(f.A) * f.R, tz = Z + Math.Sin(f.A) * f.R;
                        Mv(f, tx, hy, tz, .14, d);
                        Face(f, tx + Math.Cos(f.A + f.Dir * 1.57) * .2, tz + Math.Sin(f.A + f.Dir * 1.57) * .2, 2, d);
                        f.Pitch += (0 - f.Pitch) * Math.Min(1, d * 3);
                    }
                    else if (f.St == Doing.Go)
                    {
                        double sy = land.SampleY(f.S[0], f.S[1]) + .075;
                        if (Mv(f, f.S[0] - Math.Cos(f.H) * .05, Math.Min(top, sy), f.S[1] - Math.Sin(f.H) * .05, .15, d)) { f.St = Doing.Tilt; f.U = 0; }
                        f.Pitch += (0 - f.Pitch) * Math.Min(1, d * 3);
                    }
                    else if (f.St == Doing.Tilt)
                    {
                        f.U += d; Face(f, f.S[0], f.S[1], 4, d); f.Pitch = -.7 * Math.Min(1, f.U / .6);
                        if (f.U >= .6) { f.St = Doing.Blow; f.U = 0; f.Jet = 0; }
                    }
                    else if (f.St == Doing.Blow)
                    {
                        f.U += d; int j = (int)Math.Floor(f.U / .4);
                        if (j > f.Jet - 1 && f.Jet < 3 && f.U >= f.Jet * .4) { f.Jet++; Blowout(f.S); }
                        f.Ox = -.012 * Math.Max(0, Math.Sin((f.U % .4) / .4 * Math.PI));
                        if (f.U >= 1.2)
                        {
                            f.St = Doing.Peck; f.U = 0; f.Ox = 0;
                            if (!Said && near) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                        }
                    }
                    else if (f.St == Doing.Peck)
                    {
                        f.U += d; double sy = land.SampleY(f.S[0], f.S[1]); f.Y = Math.Max(sy + .045, f.Y - d * .06); MaxDip = Math.Min(MaxDip, f.Y - sy);
                        if (f.U >= .8) { f.St = Doing.Back; f.U = 0; }
                    }
                    else
                    {
                        f.Pitch += (0 - f.Pitch) * Math.Min(1, d * 3);
                        double tx = X + Math.Cos(f.A) * f.R, tz = Z + Math.Sin(f.A) * f.R;
                        if (Mv(f, tx, hy, tz, .15, d)) f.St = Doing.Hover;
                    }
                    f.Fin += d * (f.St == Doing.Hover ? 9 : 14); f.Tail += d * (f.St == Doing.Go || f.St == Doing.Back ? 6 : 2); MinWet = Math.Min(MinWet, LandShape.WATER - f.Y);
                }
                foreach (var p in P)
                {
                    p.L -= d; p.X += p.Vx * d; p.Z += p.Vz * d; p.Y += p.Vy * d; p.Vy -= d * .18; p.Vx *= 1 - d * 1.5; p.Vz *= 1 - d * 1.5;
                    double g = land.SampleY(p.X, p.Z) + .008;
                    if (p.Y < g) { p.Y = g; p.Vy = 0; }
                }
                P.RemoveAll(p => !(p.L > 0));
            }
            int n = 0, nf = 0;
            foreach (var f in F)
            {
                if (n >= 2) break;
                Compose(f.X + Math.Cos(f.H) * f.Ox, f.Y + .004 * Math.Sin(Tt * 2 + f.Q), f.Z + Math.Sin(f.H) * f.Ox, 0, -f.H, f.Pitch, S); Array.Copy(m, body, 16); Array.Copy(m, BodyM[n], 16);
                Move(-.022, 0, 0); TurnY(.35 * Math.Sin(f.Tail * 3)); Move(.022, 0, 0); Array.Copy(m, TailM[n], 16);
                foreach (int sd in new[] { 1, -1 })
                {
                    Array.Copy(body, m, 16); Move(.008, -.004, .0145 * sd); TurnX(sd > 0 ? .5 * Math.Sin(f.Fin) : Math.PI - .5 * Math.Sin(f.Fin)); Array.Copy(m, FinM[nf++], 16);
                }
                n++;
            }
            NFish = n; NFin = nf; n = 0;
            foreach (var p in P)
            {
                if (n >= NP) break;
                double fs = K * Math.Min(1, p.L / .6) * (1 + 1.2 * (1.6 - p.L));
                Set(PuffM[n++], fs, 0, 0, 0, fs * .7, 0, 0, 0, fs, p.X, p.Y, p.Z);
            }
            NPuff = n; Shown = true;
        }
    }
}
