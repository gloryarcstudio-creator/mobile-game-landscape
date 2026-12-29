// The warm spring as it is drawn from step U1102 on: a bowl of sinter with a sheet of water in it, level wherever it lies.
using System;
using System.Collections.Generic;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class HotspringTests
    {
        static (List<double> pos, List<int> tri) Bowl() { var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); Assert.IsTrue(Herds.Shape("tkl_pool", pos, nor, col, tri)); return (pos, tri); }
        // the height of the model's topmost face over x, z; a very low number where there is none
        static double Top(List<double> p, List<int> tri, double x, double z)
        {
            double best = -9; for (int t = 0; t < tri.Count; t += 3)
            {
                int a = tri[t] * 3, b = tri[t + 1] * 3, c = tri[t + 2] * 3; double d = (p[b + 2] - p[c + 2]) * (p[a] - p[c]) + (p[c] - p[b]) * (p[a + 2] - p[c + 2]); if (Math.Abs(d) < 1e-12) continue;
                double u = ((p[b + 2] - p[c + 2]) * (x - p[c]) + (p[c] - p[b]) * (z - p[c + 2])) / d, v = ((p[c + 2] - p[a + 2]) * (x - p[c]) + (p[a] - p[c]) * (z - p[c + 2])) / d; if (u < 0 || v < 0 || u + v > 1) continue; best = Math.Max(best, u * p[a + 1] + v * p[b + 1] + (1 - u - v) * p[c + 1]);
            }
            return best;
        }

        [Test]
        public void TheRimHoldsTheWater()
        {
            var (pos, tri) = Bowl(); var (w, uv, _) = Herds.Springwater(); int edge = 0;
            for (int k = 0; k * 3 < w.Length; k++)
            {
                double x = w[k * 3], z = w[k * 3 + 2], far = Math.Sqrt(uv[k * 2] * uv[k * 2] + uv[k * 2 + 1] * uv[k * 2 + 1]), bed = Top(pos, tri, x, z); Assert.AreEqual(Herds.SPRINGLEVEL, w[k * 3 + 1], 1e-6);
                if (far > .995) { edge++; Assert.Greater(bed, Herds.SPRINGLEVEL, "it ends inside of the rim: no gap between them"); } else if (far < .7) Assert.Less(bed, Herds.SPRINGLEVEL - .003, "nothing but a stone stands out of it");
            }
            for (int k = 1; k * 3 < w.Length; k += 5) { Herds.Springspot(w[k * 3], w[k * 3 + 2], out double u, out double v); Assert.AreEqual(uv[k * 2], u, 1e-5); Assert.AreEqual(uv[k * 2 + 1], v, 1e-5); }
            Assert.AreEqual(72, edge);
            // the steps go down on the outside, and below the lowest the skirt goes into the ground
            int deep = 0; for (int k = 0; k < 24; k++) { double a = k * Math.PI / 12, low = 9; for (double r = .56; r < .70; r += .003) { double y = Top(pos, tri, r * Math.Cos(a), r * Math.Sin(a)); if (y > -5) low = Math.Min(low, y); } if (low < -.08) deep++; } Assert.Greater(deep, 12, "all round it but where a stone lies");
        }

        [Test]
        public void TheWaterLooksUp()
        {
            var (p, uv, tri) = Herds.Springwater(); foreach (int k in tri) Assert.Less(k, p.Length / 3); double area = 0;
            for (int t = 0; t < tri.Length; t += 3) { int a = tri[t] * 3, b = tri[t + 1] * 3, c = tri[t + 2] * 3; double up = (p[b + 2] - p[a + 2]) * (p[c] - p[a]) - (p[b] - p[a]) * (p[c + 2] - p[a + 2]); Assert.Greater(up, 0); area += up / 2; }
            Assert.AreEqual(Math.PI * Herds.SPRINGWIDE * Herds.SPRINGWIDE, area, .02); Assert.AreEqual(p.Length / 3, uv.Length / 2);
        }

        [Test]
        public void ItStandsAsHighAsTheGroundBesideIt([Values(1, 455)] int revision)
        {
            var rig = new SceneRig(); var land = rig.land; land.ArtRevision = revision; rig.lands.Open[7] = true; var tk = new WarmSpring(land, rig.lands) { Rand = () => .5, CamX = () => 36.5, CamZ = () => 115.5, CamDist = () => 20 }; tk.Update(.05, 1); Assert.IsTrue(tk.PoolShown);
            double x = tk.C[0], z = tk.C[1], over = tk.PoolAt[1] - .005 - land.StandY(x, z); if (revision < 455) { Assert.AreEqual(0, over, 1e-9); return; }
            Assert.GreaterOrEqual(over, 0); Assert.LessOrEqual(over, .07 + 1e-9); for (int k = 0; k < 12; k++) { double a = k * Math.PI / 6; Assert.Less(land.Below(tk.PoolAt[0] + .5 * Math.Cos(a), tk.PoolAt[2] + .5 * Math.Sin(a)), tk.PoolAt[1] + Herds.SPRINGLEVEL, "no ground in the water"); }
        }
    }
}
