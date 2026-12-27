// Little lightnings in the smoking hill's smoke (step U296), the prototype's updateVlm419 (VLM, vlmBolt): while the hill breathes
// (SmokingHill.Breath > 0), it is dusk (eve over .35) and its plume is shown (its fade over .5), every .2–.5 s a bolt starts on the
// camera's side of a dark puff older than .5 s (the puffs hide what is inside them), or 1.2 over the crater when there is none: 5–7
// zigzag strokes of .15–.31, mostly sideways and down across the face it starts on, lilac-white, at most 3 bolts (21 strokes) at a
// time. A bolt shows .16 s with one flicker; a soft lilac flash ball, drawn over everything, fades from its start in .25 s. A faint
// crackle when near (the view under 40 and the crater within 20 of it); the chronicle and a message on the first bolt near. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class HillLightning
    {
        public const string CHRON = "vlm419";       // «В тёмном облаке над дымной горой проскочили маленькие сиреневые молнии»
        public const string SEEN_T = "В дыму над горой сверкнули маленькие молнии";
        public const int N = 21;                    // vlmL's strokes
        public static readonly int BOLT = 0xeadcff, FLASH = 0xcbb8ff;   // vlmL's and vlmF's colours
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve = () => 0;          // eve
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public Func<double> CamPX = () => 0, CamPY = () => 30, CamPZ = () => 1;   // camera.position (the page's z)
        public bool Hold;                           // frozen (G.vlmHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        // a bolt: its points [x, y, z] and age
        public sealed class Bolt { public readonly List<double[]> Pts = new List<double[]>(); public double Age; }

        // VLM
        public double T;
        public int Total;
        public bool Said;
        public readonly List<Bolt> B = new List<Bolt>();
        // drawn: NSeg strokes at SegAt [x, y, z (the middle), the way up the stroke (x, y, z, of length 1), width, length, depth];
        // the flash while FlashShown at FlashAt [x, y, z, size] with its opacity FlashA
        public int NSeg;
        public bool FlashShown;
        public double FlashA;
        public readonly double[][] SegAt = new double[N][];
        public readonly double[] FlashAt = new double[4];
        readonly LandShape land; readonly Lands lands; readonly SmokingHill hill;

        public HillLightning(LandShape land, Lands lands, SmokingHill hill, int seed = 419)
        {
            this.land = land; this.lands = lands; this.hill = hill;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) SegAt[k] = new double[9];
        }

        // three.js's Vector3.normalize (times 1 / length)
        static void Unit(double[] v)
        {
            double l = Math.Sqrt(v[0] * v[0] + v[1] * v[1] + v[2] * v[2]); if (l == 0) l = 1;
            double s = 1 / l; v[0] *= s; v[1] *= s; v[2] *= s;
        }

        // three.js's crossVectors(a, b)
        static double[] Cross(double[] a, double[] b) => new[] { a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0] };

        // vlmBolt()
        public bool Strike()
        {
            double y0 = hill.Lake != null && hill.Foot > 0 ? hill.Foot : land.SampleY(SmokingHill.X, SmokingHill.Z) + .25, x, y, z, r = .4;
            var big = hill.P.FindAll(u => u.Big && u.Age > .5);
            if (big.Count > 0)
            {
                var p = big[(int)Math.Floor(Rand() * big.Count)]; double f = p.Age / p.L;
                x = p.X; z = p.Z; y = y0 + p.Y; r = (p.R0 + (p.R1 - p.R0) * Math.Sqrt(f)) * (1 - TerraMath.SStep(.8, 1, f)) * hill.K;
            }
            else { x = SmokingHill.X; z = SmokingHill.Z; y = y0 + 1.2; }
            // start on the side of the puff that faces the camera, then zigzag across that face, down and sideways
            double cx = x + TerraMath.Wdx(x, z), cz = z + TerraMath.Wdz(x, z);
            var A = new[] { CamPX() - cx, CamPY() - y, CamPZ() - cz }; Unit(A);
            var Bv = Cross(A, new double[] { 0, 1, 0 }); Unit(Bv);
            if (Bv[0] * Bv[0] + Bv[1] * Bv[1] + Bv[2] * Bv[2] < .01) { Bv[0] = 1; Bv[1] = 0; Bv[2] = 0; }
            var up = Cross(Bv, A); Unit(up);
            double px = cx + A[0] * r * 1.08, py = y + A[1] * r * 1.08, pz = cz + A[2] * r * 1.08;
            var bolt = new Bolt(); bolt.Pts.Add(new[] { px, py, pz });
            int n = 5 + (int)Math.Floor(Rand() * 3); double sd = Rand() < .5 ? -1 : 1;
            for (int q = 0; q < n; q++)
            {
                double L = .15 + Rand() * .16, sx = (Rand() * .9 + .1) * sd * (Rand() < .25 ? -1 : 1), dn = -(.5 + Rand() * .6);
                px += (Bv[0] * sx + up[0] * dn) * L + A[0] * .03; py += (Bv[1] * sx + up[1] * dn) * L + A[1] * .03; pz += (Bv[2] * sx + up[2] * dn) * L + A[2] * .03;
                bolt.Pts.Add(new[] { px, py, pz });
            }
            if (B.Count >= 3) B.RemoveAt(0);
            B.Add(bolt); Total++;
            if (CamDist() < 40 && TerraMath.JsHypot(SmokingHill.X - CamX(), SmokingHill.Z - CamZ()) < 20)
            {
                Tone?.Invoke(1400, .05, .008, "square", -900, 0); Tone?.Invoke(700, .08, .006, "sawtooth", -400, .04);
                if (!Said)
                {
                    Said = true;
                    if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
                }
            }
            return true;
        }

        // updateVlm419(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!Hold)
            {
                if (hill.Breath > 0 && Eve() > .35 && hill.K > .5 && lands.LandOpen(7)) { if ((T -= d) <= 0) { T = .2 + Rand() * .3; Strike(); } }
                else T = .1;
                for (int q = B.Count - 1; q >= 0; q--) { B[q].Age += d; if (B[q].Age > .3) B.RemoveAt(q); }
            }
            if (B.Count == 0 || !(hill.K > 0)) { NSeg = 0; FlashShown = false; return; }
            int n = 0; double fa = 0; Bolt fb = null;
            foreach (var bt in B)
            {
                bool on = bt.Age < .16 && !(bt.Age > .06 && bt.Age < .09); double f = Math.Max(0, 1 - bt.Age / .25);
                if (f > fa) { fa = f; fb = bt; }
                if (!on) continue;
                for (int q = 1; q < bt.Pts.Count && n < N; q++)
                {
                    double[] a = bt.Pts[q - 1], b = bt.Pts[q];
                    double ex = a[0] - b[0], ey = a[1] - b[1], ez = a[2] - b[2], L = Math.Sqrt(ex * ex + ey * ey + ez * ez);
                    var dir = new[] { b[0] - a[0], b[1] - a[1], b[2] - a[2] }; Unit(dir);
                    var o = SegAt[n++]; o[0] = (a[0] + b[0]) * .5; o[1] = (a[1] + b[1]) * .5; o[2] = (a[2] + b[2]) * .5;
                    o[3] = dir[0]; o[4] = dir[1]; o[5] = dir[2]; o[6] = .028; o[7] = L + .012; o[8] = .028;
                }
            }
            NSeg = n;
            if (fb != null && fa > .01)
            {
                var m = fb.Pts[0]; FlashAt[0] = m[0]; FlashAt[1] = m[1]; FlashAt[2] = m[2]; FlashAt[3] = .45 + .2 * (1 - fa);
                FlashA = .32 * fa * hill.K; FlashShown = true;
            }
            else FlashShown = false;
        }
    }
}
