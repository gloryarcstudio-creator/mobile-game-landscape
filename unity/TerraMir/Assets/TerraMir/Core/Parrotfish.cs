// Parrotfish in the atoll's lagoon (step U311), the prototype's updatePrf434 (PRF, prfCorals, prfPath, prfPickC, prfPoop): whenever
// the coral reef rescans its lagoon the coral spots are worked out again (the reef's clumps, by the same hashes, with at least .22
// of water above the floor); the fish are placed again only when first placed, their coral gone or they are out of the lagoon. Two
// parrotfish (1.3 times true size, the tail fin beating) swim .3 a second to a coral by a straight way through lagoon water, hold
// the beak at its top and bite three times over 3 s (head jabs, a crunch, white chips), then pick another coral away from the other
// fish. Every 20–30 s (or Poop()) a swimming fish trails a cloud of white sand from its tail that drifts down and settles. Shown
// with the reef fish (CoralReef.Ok); they fade in and out. The chronicle and a message on the first bite seen near. Looks and sound
// only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Parrotfish
    {
        public const string CHRON = "prf434";       // «В лагуне атолла рыбы-попугаи грызут кораллы и сыплют белый песок»
        public const string SEEN_T = "Рыба-попугай грызёт коралл!";
        public const double SIZE = 1.3;             // PRF_S
        public const int NC = 20, NS = 40;          // prfC's and prfS's counts
        static readonly double[] TOP = { .17, .07, .2 };   // the corals' heights by kind
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool ReducedMotion, Hold;            // Hold: frozen (G.prfHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public enum Doing { Swim, Bite }
        public sealed class Coral { public double X, Z, Y, Top; }
        // a fish: its place, heading, pitch, target, coral, what it does and its time, the head's jab, the fin's phase, the time to
        // the next sand cloud, the cloud's time left, the bites taken at this coral, and the height it was drawn at
        public sealed class Fish { public double X, Y, Z, H, Pitch, Tx, Ty, Tz, T, Jab, Ph, Pt, Poop, Ry; public int C = -1; public Doing St; public readonly bool[] Bit = new bool[3]; }
        public sealed class Chip { public double X, Y, Z, Vx, Vy, Vz, Age; }
        public sealed class Sand { public double X, Y, Z, Age; }

        // PRF
        public double K;
        public bool Init, Said;
        public int Bites, Poops;
        public List<Coral> C = new List<Coral>();
        public readonly Fish[] F = { new Fish { H = 0, Ph = 0, Pt = 12 }, new Fish { H = 3, Ph = 2, Pt = 21 } };
        public List<Chip> Ch = new List<Chip>();
        public List<Sand> Sd = new List<Sand>();
        List<int> seen;                             // PRF.ref: the lagoon list the corals were worked out from
        // drawn while Shown: the two fish at FishAt [x, y, z, turn about y, 0, pitch about z, size] (Euler YXZ), each with its tail
        // fin moved (-.095, 0, 0) and turned FinA about y; NChip chips at ChipAt [x, y, z] sized ChipS; NSand sand at SandAt [x, y,
        // z, size] (flattened to .7 high)
        public bool Shown;
        public int NChip, NSand;
        public double ChipS;
        public readonly double[][] FishAt = { new double[7], new double[7] }, ChipAt = new double[NC][], SandAt = new double[NS][];
        public readonly double[] FinA = new double[2];
        readonly LandShape land; readonly CoralReef reef; readonly ReefShark shark;

        public Parrotfish(LandShape land, CoralReef reef, ReefShark shark, int seed = 434)
        {
            this.land = land; this.reef = reef; this.shark = shark;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < NC; k++) ChipAt[k] = new double[3];
            for (int k = 0; k < NS; k++) SandAt[k] = new double[4];
        }

        // prfCorals()
        void Corals()
        {
            var L = new List<Coral>(); int w = land.W;
            if (reef.Beds) foreach (var o in reef.Young) { if (o[2] <= LandShape.WATER - .22) L.Add(new Coral { X = o[0], Z = o[1], Y = o[2], Top = o[2] + TOP[(int)o[3]] * o[4] }); }      // step U1105
            else foreach (int c in reef.Cells)
            {
                int i = c % w, j = c / w;
                for (int q = 0; q < 3; q++)
                {
                    double r = TerraMath.Hash(i * 3.1 + q * 7.7, j * 2.3 + q * 1.9);
                    if (q == 2 && r < .4) continue;
                    double x = i + .2 + .6 * TerraMath.Hash(i + q * 5.3, j * 1.7 + 3), z = j + .2 + .6 * TerraMath.Hash(i * 1.3 + 2, j + q * 4.1), y = land.SampleY(x, z);
                    if (y > LandShape.WATER - .22) continue;
                    int kind = r < .45 ? 0 : r < .75 ? 1 : 2; double sc = .8 + .5 * TerraMath.Hash(i + q, j * 3.3);
                    L.Add(new Coral { X = x, Z = z, Y = y, Top = y + TOP[kind] * sc });
                }
            }
            bool was = Init; C = L; Init = L.Count >= 4;
            if (!Init) return;
            for (int q = 0; q < 2; q++)
            {
                var f = F[q];
                if (was && f.C >= 0 && f.C < L.Count && shark.In(f.X, f.Z)) continue;
                var o = L[(int)Math.Floor(TerraMath.Hash(q * 5.1, L.Count) * L.Count)];
                f.X = o.X + .3; f.Z = o.Z; f.Y = Math.Min(LandShape.WATER - .06, o.Top + .08); f.C = -1; f.St = Doing.Swim; Pick(f);
            }
        }

        // prfPath(x0, z0, x1, z1): a straight way through lagoon water at least .15 deep, in steps of .15
        public bool Path(double x0, double z0, double x1, double z1)
        {
            int n = (int)Math.Ceiling(TerraMath.JsHypot(x1 - x0, z1 - z0) / .15);
            for (int q = 1; q <= n; q++)
            {
                double x = x0 + (x1 - x0) * q / n, z = z0 + (z1 - z0) * q / n;
                if (!shark.In(x, z) || LandShape.WATER - land.SampleY(x, z) < .15) return false;
            }
            return true;
        }

        // prfPickC(f): another coral, away from the other fish's
        void Pick(Fish f)
        {
            var o = F[0] == f ? F[1] : F[0]; int best = -1;
            for (int n = 0; n < 16; n++)
            {
                int k = (int)Math.Floor(Rand() * C.Count); var c = C[k];
                if (k == f.C || (o.C >= 0 && o.C < C.Count && TerraMath.JsHypot(c.X - C[o.C].X, c.Z - C[o.C].Z) < .8)) continue;
                double a = Math.Atan2(f.Z - c.Z, f.X - c.X), ax = c.X + Math.Cos(a) * .12 * SIZE, az = c.Z + Math.Sin(a) * .12 * SIZE;
                if (shark.In(ax, az) && Path(f.X, f.Z, ax, az)) { best = k; f.Tx = ax; f.Tz = az; break; }
            }
            if (best < 0)
            {
                double bd = 1e9;
                for (int k = 0; k < C.Count; k++)
                {
                    var c = C[k]; double dd = TerraMath.JsHypot(c.X - f.X, c.Z - f.Z);
                    if (k != f.C && dd < bd && Path(f.X, f.Z, c.X, c.Z)) { bd = dd; best = k; }
                }
                if (best < 0) best = Math.Max(0, f.C);
                var b = C[best]; f.Tx = b.X + .12 * SIZE; f.Tz = b.Z;
            }
            f.C = best; f.Ty = Math.Min(LandShape.WATER - .05, Math.Max(C[best].Top + .03, land.SampleY(f.Tx, f.Tz) + .07)); f.St = Doing.Swim;
        }

        // prfPoop(q): fish q trails a sand cloud
        public bool Poop(int q = 0)
        {
            if (!Init) return false;
            var f = F[q]; if (f.Poop > 0) return false;
            f.Poop = 1.5; f.Pt = 20 + Rand() * 10; Poops++;
            return true;
        }

        void Hide() { Shown = false; NChip = NSand = 0; }

        // updatePrf434(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!ReferenceEquals(reef.Cells, seen)) { seen = reef.Cells; Corals(); }
            bool on = Init && reef.Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Hide(); return; }
            double kk = K, m = ReducedMotion ? 0 : 1, S = SIZE * kk;
            bool near = CamDist() < 24 && TerraMath.JsHypot(F[0].X - CamX(), F[0].Z - CamZ()) < 10;
            if (!Hold)
            {
                double dd = d * m;
                for (int q = 0; q < 2; q++)
                {
                    var f = F[q];
                    f.Ph += dd * (f.St == Doing.Swim ? 9 : 4);
                    if (f.St == Doing.Swim)
                    {
                        double dx = f.Tx - f.X, dz = f.Tz - f.Z, L = TerraMath.JsHypot(dx, dz), dh = Math.Atan2(dz, dx) - f.H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh));
                        if (L > .03)
                        {
                            f.H += dh * Math.Min(1, dd * 2.5);
                            if (Math.Abs(dh) < .9) { double v = Math.Min(L, .3 * dd); f.X += dx / L * v; f.Z += dz / L * v; }
                        }
                        f.Y += (f.Ty - f.Y) * Math.Min(1, dd * 1.5); f.Pitch += ((L > .2 ? (f.Ty - f.Y) * 1.5 : 0) - f.Pitch) * Math.Min(1, dd * 3);
                        if (L <= .03 && Math.Abs(f.Y - f.Ty) < .03)
                        {
                            var c = C[f.C]; double ah = Math.Atan2(c.Z - f.Z, c.X - f.X) - f.H; ah = Math.Atan2(Math.Sin(ah), Math.Cos(ah)); f.H += ah * Math.Min(1, dd * 4);
                            if (Math.Abs(ah) < .15) { f.St = Doing.Bite; f.T = 3; f.Jab = 0; f.Bit[0] = f.Bit[1] = f.Bit[2] = false; }
                        }
                        if ((f.Pt -= d) <= 0 && f.Poop <= 0) Poop(q);
                    }
                    else
                    {
                        double u = 3 - f.T, b = Math.Floor(u), e = u - b;
                        f.Jab = e < .25 ? Math.Sin(e / .25 * Math.PI) : 0; f.Pitch += (-.35 - f.Pitch) * Math.Min(1, dd * 4);
                        if (b < 3 && e >= .12 && !f.Bit[(int)b])
                        {
                            f.Bit[(int)b] = true; Bites++; var c = C[f.C];
                            for (int k = 0; k < 5; k++)
                                if (Ch.Count < NC)
                                {
                                    var p = new Chip { X = c.X + (Rand() - .5) * .05, Y = c.Top };
                                    p.Z = c.Z + (Rand() - .5) * .05; p.Vx = (Rand() - .5) * .3; p.Vy = .1 + Rand() * .15; p.Vz = (Rand() - .5) * .3; Ch.Add(p);
                                }
                            if (near)
                            {
                                double fr = 700 + Rand() * 300; Tone?.Invoke(fr, .05, .02, "square", -300, 0);
                                if (!Said) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                            }
                        }
                        if ((f.T -= dd) <= 0) { f.Bit[0] = f.Bit[1] = f.Bit[2] = false; f.Jab = 0; Pick(f); }
                    }
                    if (f.Poop > 0)
                    {
                        f.Poop -= dd;
                        if (Rand() < dd * 14 && Sd.Count < NS) { double c = Math.Cos(f.H), s = Math.Sin(f.H); Sd.Add(new Sand { X = f.X - c * .13 * S, Y = f.Y, Z = f.Z - s * .13 * S }); }
                    }
                }
                foreach (var p in Ch) { p.Age += dd; p.Vy -= .4 * dd; p.X += p.Vx * dd; p.Y += p.Vy * dd; p.Z += p.Vz * dd; }
                Ch.RemoveAll(p => !(p.Age < 1.4 && p.Y > land.SampleY(p.X, p.Z)));
                foreach (var p in Sd)
                {
                    p.Age += dd; double fl = land.SampleY(p.X, p.Z) + .01;
                    if (p.Y > fl) { p.Y = Math.Max(fl, p.Y - .07 * dd); p.X += .02 * dd * Math.Sin(p.Age * 2); }
                }
                Sd.RemoveAll(p => !(p.Age < 9));
            }
            Shown = true;
            for (int q = 0; q < 2; q++)
            {
                var f = F[q];
                double fl = land.SampleY(f.X, f.Z), y = Math.Max(fl + .05 * S, Math.Min(LandShape.WATER - .04, f.Y)), c = Math.Cos(f.H), s = Math.Sin(f.H), j = f.Jab * .04 * S;
                var o = FishAt[q]; o[0] = f.X + c * j + TerraMath.Wdx(f.X, f.Z); o[1] = y; o[2] = f.Z + s * j + TerraMath.Wdz(f.X, f.Z);
                o[3] = -f.H + .12 * Math.Sin(f.Ph) * (f.St == Doing.Swim ? 1 : .3); o[4] = 0; o[5] = f.Pitch; o[6] = S;
                FinA[q] = .5 * Math.Sin(f.Ph + 1); f.Ry = y;
            }
            int n = 0;
            foreach (var p in Ch) { var o = ChipAt[n++]; o[0] = p.X; o[1] = p.Y; o[2] = p.Z; }
            NChip = n; ChipS = kk; n = 0;
            foreach (var p in Sd)
            {
                double a = p.Age, sc = kk * (a < 1 ? .6 + .6 * a : 1.2) * (a > 7 ? Math.Max(0, (9 - a) / 2) : 1);
                var o = SandAt[n++]; o[0] = p.X; o[1] = p.Y; o[2] = p.Z; o[3] = sc;
            }
            NSand = n;
        }
    }
}
