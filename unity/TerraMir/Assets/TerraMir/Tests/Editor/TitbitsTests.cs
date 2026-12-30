using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U977: the small things that scenes show close by (Core/Titbits), and the wolf that keeps to its hilltop
    public class TitbitsTests
    {
        static double[] Bounds(IReadOnlyList<double> p) { var r = new double[6]; for (int i = 0; i < 3; i++) { r[i] = double.MaxValue; r[i + 3] = double.MinValue; for (int k = i; k < p.Count; k += 3) { r[i] = Math.Min(r[i], p[k]); r[i + 3] = Math.Max(r[i + 3], p[k]); } } return r; }
        static double[] Page(string type) { var b = BuildingMesh.Heads(Resources.Load<TextAsset>("TerraMir/critters").bytes).First(x => x.Type == type); var p = new List<double>(); for (int k = 0; k < b.N; k++) { b.World(k, out double x, out double y, out double z); p.Add(x); p.Add(y); p.Add(z); } return Bounds(p); }
        static double[] Made(string type) { var p = new List<double>(); Assert.IsTrue(Herds.Is(type), type); Assert.IsTrue(Herds.Shape(type, p, new List<double>(), new List<double>(), new List<int>()), type); return Bounds(p); }

        // claws, bills and hands hold them where the page's were: as large as those, give or take a fifth of the largest side
        [TestCase("kkr_nut")] [TestCase("kkr_half")] [TestCase("klo_fig")] [TestCase("rs_ml_mole")] [TestCase("rs_ls_chick")] [TestCase("pka_hay")] [TestCase("rs_zbk_body")] [TestCase("rs_zbk_head")] [TestCase("wf_body")] [TestCase("wf_head")]
        public void AsLargeAsThePages(string type)
        {
            double[] was = Page(type), now = Made(type); double most = Math.Max(was[3] - was[0], Math.Max(was[4] - was[1], was[5] - was[2])); for (int i = 0; i < 6; i++) Assert.AreEqual(was[i], now[i], (type == "wf_head" ? .27 : .22) * most, type + " " + i);      // (the wolf's nape reaches into its neck)
        }

        // the gander and the wolf are put together of parts that turn: the neck begins inside the body and ends inside the head
        [Test]
        public void ThePartsMeet()
        {
            double[] body = Made("rs_zbk_body"), neck = Made("rs_zbk_neck"), head = Made("rs_zbk_head"); Assert.Greater(.075 + .02, body[2]); Assert.Less(.075, body[5]); Assert.Less(.15 + neck[1], body[4] - .02); Assert.Greater(neck[4], .13 + head[1] + .01); Assert.Less(neck[4], .13 + head[4]);
            double[] wolf = Made("wf_body"), face = Made("wf_head"); Assert.Greater(wolf[5], .17 + face[2]); Assert.Greater(wolf[4], .26); Assert.AreEqual(0, wolf[1], .01);
        }

        // on the present map the wolf comes up and goes off on dry ground, without a jump
        [Test]
        public void TheWolfKeepsToItsHill()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text); var land = LandShape.FromWorld(w); var lands = Lands.FromWorld(w, land); for (int k = 0; k < lands.Open.Length; k++) lands.Open[k] = true; int seen = 0; var where = new List<string>();
            foreach (var at in new[] { new[] { 14.0, 40 }, new[] { 40.0, 52 }, new[] { 20.0, 60 }, new[] { 50.0, 60 }, new[] { 58.0, 88 }, new[] { 58.0, 145 }, new[] { 62.0, 24 }, new[] { 57.0, 66 }, new[] { 30.0, 45 } }) for (int side = 0; side < 4; side++)
            {
                double a = side * Math.PI / 2; var wolf = new HillWolf(land, lands, 86 + side) { Eve = () => 1, Summer = () => true, CamX = () => at[0], CamZ = () => at[1], CamPX = () => at[0] + 25 * Math.Sin(a), CamPZ = () => at[1] + 25 * Math.Cos(a), T = 0 }; double last = double.NaN;
                for (int k = 0; k < 900; k++)
                {
                    wolf.Update(.05, k * .05); if (!wolf.On) { last = double.NaN; continue; } seen++; int c = land.Idx((int)Math.Floor(wolf.X), (int)Math.Floor(wolf.Z)); Assert.GreaterOrEqual((int)land.Heights[c], 2, $"in the sea at {wolf.X:F1}, {wolf.Z:F1}"); Assert.IsFalse(land.Drowned(wolf.X, wolf.Z), $"up to its belly in the sea at {wolf.X:F1}, {wolf.Z:F1}"); if (wolf.St == "howl") Assert.IsTrue(wolf.Hill(wolf.C % land.W, wolf.C / land.W), "no hill");
                    double y = land.Underfoot(wolf.X, wolf.Z); if (!double.IsNaN(last)) Assert.Less(Math.Abs(y - last), .30, $"a jump at {wolf.X:F2}, {wolf.Z:F2}"); last = y;
                }
                where.Add($"{at[0]},{at[1]}:{seen}");
            }
            Assert.Greater(seen, 3000, string.Join(" ", where));
        }
    }
}
