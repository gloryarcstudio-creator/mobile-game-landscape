// The fiery brook on the smoking hill (step U293), the prototype's updateLvr416 (LVR, lvrWalk, lvrPath, lvrLay, lvrOk): when land 7
// opens and every 4 s after (kept while the ground under it stays the same), of 12 starting points on the crater's rim (3.4 from its
// centre) the one whose walk downhill is the longest: steps of .18 down the steepest slope with a little wobble, ending past 8 from
// the centre, at water, off the warm land or after 40 steps. Each stretch is a dark crust ribbon with a glowing core over it whose
// colour pulses from deep orange to yellow in waves running downhill about once a second; the glow is faint by day and strong at
// dusk. At dusk sparks (up to 10, one every .15–.55 s) hop from the core. Shown while land 7 is open, the camera under 80 and the
// crater within 45 of the view; it fades in and out. The chronicle and a message when first seen near at dusk. Looks only.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace TerraMir.Core
{
    public sealed class FieryBrook
    {
        public const string CHRON = "lvr416";       // «В сумерках по склону дымной горы засветился огненный ручеёк»
        public const string SEEN_T = "По склону дымной горы бежит огненный ручеёк";
        public const int N = 40;                    // LVR_N
        public static readonly int CRUST = 0x4a3832, SPARK = 0xffd27a, COOL = 0xd2380e, HOT = 0xffc23a;   // lvrC's colour, lvrS, lvrA, lvrB
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve = () => 0;          // eve
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool ReducedMotion, Hold;            // Hold: frozen (G.lvrHold)
        public Func<string, bool> ChronOnce;
        public bool Front;                          // step U972: it runs over the rim on the side the player sees, and is wider
        public const double BROAD = 2.1;            // so much wider
        public event Action<string, float> Toast;

        public sealed class Spark { public double X, Z, Y, Vy, Vx, Vz, Age; }

        // LVR
        public double K, Chk, A, SpT = 1, Tt;
        public int Paths, Spawned;
        public bool Said;
        public string Key = "";
        public readonly List<double[]> Pts = new List<double[]>();
        public readonly List<Spark> Sp = new List<Spark>();
        // drawn while Visible: NSeg stretches, the crust at CrustAt and the glow at GlowAt [x, y, z, turn about y, then about x,
        // width, height, length] in GlowCol [r, g, b] (linear) at opacity GlowA; NSpark sparks at SparkAt [x, y, z, w, h, d]
        public bool Visible;
        public int NSeg, NSpark;
        public double GlowA;
        public readonly double[][] CrustAt = new double[N][], GlowAt = new double[N][], GlowCol = new double[N][], SparkAt = new double[10][];
        readonly LandShape land; readonly Lands lands;

        public FieryBrook(LandShape land, Lands lands, int seed = 416)
        {
            this.land = land; this.lands = lands;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) { CrustAt[k] = new double[8]; GlowAt[k] = new double[8]; GlowCol[k] = new double[3]; }
            for (int k = 0; k < 10; k++) SparkAt[k] = new double[6];
        }

        // lvrWalk(a): the walk down from the rim at angle a
        public List<double[]> Walk(double a)
        {
            double rim = Front ? 2.5 : 3.4, x = SmokingHill.X + Math.Sin(a) * rim, z = SmokingHill.Z + Math.Cos(a) * rim;
            var pts = new List<double[]> { new[] { x, z } };
            for (int q = 0; q < N; q++)
            {
                double gx = land.SampleY(x + .15, z) - land.SampleY(x - .15, z), gz = land.SampleY(x, z + .15) - land.SampleY(x, z - .15), L = TerraMath.JsHypot(gx, gz);
                double ox = Math.Sin(a), oz = Math.Cos(a), dx = -gx, dz = -gz;
                if (L < .02) { dx = ox; dz = oz; L = 1; } else { dx /= L; dz /= L; }
                dx = dx * .8 + ox * .2 + Math.Sin(q * 1.7 + a * 3) * .18; dz = dz * .8 + oz * .2 + Math.Cos(q * 1.3 + a * 5) * .18;
                double n = TerraMath.JsHypot(dx, dz); if (n == 0) n = 1;
                x += dx / n * .18; z += dz / n * .18;
                int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
                if (!land.Inb(i, j)) break;
                int c = land.Idx(i, j);
                if (Front && land.Bld[c] != 0 || land.Region[c] != 7 || land.Heights[c] < 2 || land.BridgeAt[c] != 0 || TerraMath.JsHypot(x - SmokingHill.X, z - SmokingHill.Z) > 8) break;
                pts.Add(new[] { x, z });
            }
            return pts;
        }

        // the ground under the points (LVR.key: sampleY to two places)
        string KeyOf()
        {
            var sb = new StringBuilder();
            for (int q = 0; q < Pts.Count; q++) { if (q > 0) sb.Append(','); sb.Append(land.SampleY(Pts[q][0], Pts[q][1]).ToString("F2", CultureInfo.InvariantCulture)); }
            return sb.ToString();
        }

        // lvrPath()
        List<double[]> Best(out double from)
        {
            List<double[]> best = null; from = A;
            for (int k = 0; k < 12; k++)
            {
                double a = k / 12.0 * 6.283 + .13; if (Front && Math.Cos(a - .5) < .7) continue; var p = Walk(a);
                if (best == null || p.Count > best.Count) { best = p; from = a; }
            }
            return best;
        }
        public void Path()
        {
            var best = Best(out A); Pts.Clear(); if (best != null && best.Count > 3) Pts.AddRange(best);
            Key = KeyOf(); Paths++; Lay(); if (Front) land.Lava = Volcano.Lies(land, Pts);
        }

        // lvrLay(): the ribbons between the points
        void Lay()
        {
            int n = 0, len = Pts.Count;
            for (int q = 1; q < len; q++)
            {
                double[] a = Pts[q - 1], b = Pts[q];
                double ya = land.SampleY(a[0], a[1]) + .02, yb = land.SampleY(b[0], b[1]) + .02, dx = b[0] - a[0], dz = b[1] - a[1], dy = yb - ya,
                       L = TerraMath.JsHypot(dx, dz), L3 = TerraMath.JsHypot(L, dy), rx = -Math.Atan2(dy, L), ry = Math.Atan2(dx, dz),
                       mx = (a[0] + b[0]) / 2, mz = (a[1] + b[1]) / 2, px = mx + TerraMath.Wdx(mx, mz), pz = mz + TerraMath.Wdz(mx, mz), w = 1 - .35 * q / len;
                var o = CrustAt[n]; o[0] = px; o[1] = (ya + yb) / 2; o[2] = pz; o[3] = ry; o[4] = rx; o[5] = .24 * w; o[6] = .035; o[7] = L3 + .04;
                o = GlowAt[n]; o[0] = px; o[1] = (ya + yb) / 2 + .022; o[2] = pz; o[3] = ry; o[4] = rx; o[5] = .11 * w; o[6] = .02; o[7] = L3 + .03;
                n++;
            }
            NSeg = n;
        }

        public bool Ok() => lands.LandOpen(7) && Pts.Count > 3 && CamDist() < 80 && TerraMath.JsHypot(SmokingHill.X - CamX(), SmokingHill.Z - CamZ()) < 45;   // lvrOk

        // updateLvr416(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(7))
            {
                if (Pts.Count > 0 || Visible) { Pts.Clear(); Key = ""; K = 0; Sp.Clear(); NSeg = NSpark = 0; Visible = false; }
                return;
            }
            if ((Chk -= d) <= 0) { Chk = 4; if (Pts.Count == 0 || KeyOf() != Key || Front && Best(out _).Count != Pts.Count) Path(); }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .6));
            Visible = K > 0 && Pts.Count > 3;
            if (!Visible) { NSpark = 0; return; }
            double kk = K, m = ReducedMotion ? 0 : 1, dusk = TerraMath.SStep(.2, .7, Eve()); int n = NSeg;
            if (!Hold) Tt += d * m;
            GlowA = kk * (.28 + .67 * dusk);
            for (int q = 0; q < n; q++)
            {
                double f = .5 + .5 * Math.Sin(Tt * 2.2 - q * .55); var c = Evening.Mix(COOL, HOT, f * (.45 + .4 * dusk));
                GlowCol[q][0] = c[0]; GlowCol[q][1] = c[1]; GlowCol[q][2] = c[2];
            }
            if (!Hold)
            {
                if (dusk > .3 && n > 2 && (SpT -= d) <= 0)
                {
                    SpT = .15 + Rand() * .4;
                    if (Sp.Count < 10)
                    {
                        Spawned++; var P = Pts[1 + (int)Math.Floor(Rand() * (Pts.Count - 1))];
                        var s = new Spark { X = P[0], Z = P[1], Y = 0 };
                        s.Vy = .5 + Rand() * .4; s.Vx = (Rand() - .5) * .3; s.Vz = (Rand() - .5) * .3; s.Age = 0;
                        Sp.Add(s);
                    }
                }
                for (int q = Sp.Count - 1; q >= 0; q--)
                {
                    var p = Sp[q]; p.Age += d; p.Vy -= 1.8 * d; p.Y += p.Vy * d; p.X += p.Vx * d; p.Z += p.Vz * d;
                    if (p.Age > .9 || p.Y < 0) Sp.RemoveAt(q);
                }
            }
            int k = 0;
            foreach (var p in Sp)
            {
                double sc = kk * dusk * (1 - p.Age / .9);
                if (sc < .05) continue;
                var o = SparkAt[k++]; o[0] = p.X + TerraMath.Wdx(p.X, p.Z); o[1] = land.SampleY(p.X, p.Z) + .05 + p.Y; o[2] = p.Z + TerraMath.Wdz(p.X, p.Z); o[3] = o[4] = o[5] = sc;
            }
            NSpark = k;
            if (!Said && Eve() > .5 && CamDist() < 40 && TerraMath.JsHypot(SmokingHill.X - CamX(), SmokingHill.Z - CamZ()) < 18)
            {
                Said = true;
                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
            }
        }
    }
}
