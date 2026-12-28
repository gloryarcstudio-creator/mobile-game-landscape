using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U1057: the ruins of the mill, the lighthouse, the garden house and the observatory (Core/Tumbledown); step U1058: of the watchtower, the pavilion and the quarry (Core/Remnants); step U1059: of the fort, the manor and the lodge (Core/Overgrown)
    public class TumbledownTests
    {
        static readonly BuildingMesh[] ALL = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings448").bytes).ToArray();
        static BuildingMesh Ruin(string type) => ALL.Single(b => b.Ruin && b.Type == type);
        sealed class Shape { public readonly List<double> P = new List<double>(), N = new List<double>(), C = new List<double>(); public readonly List<int> T = new List<int>(), Rest = new List<int>(); public int Count => P.Count / 3; }
        static readonly Dictionary<string, Shape> MADE = new Dictionary<string, Shape>();
        static Shape Of(string type) { if (MADE.TryGetValue(type, out var s)) return s; s = new Shape(); Assert.IsTrue(Tumbledown.Strip(Ruin(type), s.Rest, s.P, s.N, s.C, s.T)); return MADE[type] = s; }
        // a corner in the ruin's own space
        static double[] Home(string type, int k) { var t = Ruin(type).Matrix; var s = Of(type); double q = t[0] * t[0] + t[1] * t[1] + t[2] * t[2]; var d = new[] { s.P[k * 3] - t[12], s.P[k * 3 + 1] - t[13], s.P[k * 3 + 2] - t[14] }; return new[] { 0, 1, 2 }.Select(i => (d[0] * t[i * 4] + d[1] * t[i * 4 + 1] + d[2] * t[i * 4 + 2]) / q).ToArray(); }
        static List<double[]> Own(string type) => Enumerable.Range(0, Of(type).Count).Select(k => Home(type, k)).ToList();

        static readonly string[] large = { "fort", "manor", "lodge", "terem", "birdst", "apiary" };

        [Test]
        public void OnlyRuins()
        {
            foreach (var b in ALL) Assert.AreEqual(b.Ruin && Tumbledown.TYPES.Contains(b.Type), Tumbledown.Has(b), b.Type); foreach (string type in Tumbledown.TYPES) Assert.IsNotNull(Ruin(type), type);
            var other = ALL.First(b => !Tumbledown.Has(b)); var s = new Shape(); Assert.IsFalse(Tumbledown.Strip(other, s.Rest, s.P, s.N, s.C, s.T)); Assert.AreEqual(0, s.Count + s.Rest.Count);
        }

        [TestCase("mill")] [TestCase("light")] [TestCase("garden")] [TestCase("obs")] [TestCase("tower")] [TestCase("pavil")] [TestCase("oldq")] [TestCase("fort")] [TestCase("manor")] [TestCase("lodge")] [TestCase("terem")] [TestCase("birdst")] [TestCase("apiary")]
        public void Shapes(string type)
        {
            var s = Of(type); int n = s.Count; Assert.AreEqual(s.P.Count, s.N.Count); Assert.AreEqual(s.P.Count, s.C.Count); Assert.IsTrue(s.T.All(k => k >= 0 && k < n)); Assert.That(s.T.Count / 3, Is.InRange(6000, large.Contains(type) ? 42000 : 24000)); Assert.IsFalse(s.P.Concat(s.N).Concat(s.C).Any(double.IsNaN)); Assert.That(s.C.Min(), Is.GreaterThanOrEqualTo(0)); Assert.That(s.C.Max(), Is.LessThan(1.6));
            for (int k = 0; k < s.N.Count; k += 3) Assert.AreEqual(1, Math.Sqrt(s.N[k] * s.N[k] + s.N[k + 1] * s.N[k + 1] + s.N[k + 2] * s.N[k + 2]), .02);
        }

        // it lies on the ground where the page's ruin lay: nothing deep in the earth, nothing beyond its field
        [TestCase("mill", 1.30)] [TestCase("light", 1.40)] [TestCase("garden", 1.25)] [TestCase("obs", 1.75)] [TestCase("tower", 1.45)] [TestCase("pavil", 1.05)] [TestCase("oldq", 1.25)] [TestCase("fort", 1.90)] [TestCase("manor", 1.60)] [TestCase("lodge", 1.45)] [TestCase("terem", 2.20)] [TestCase("birdst", 1.20)] [TestCase("apiary", 1.05)]
        public void OnItsField(string type, double most)
        {
            var own = Own(type); foreach (int i in new[] { 0, 2 }) Assert.Less(own.Max(p => Math.Abs(p[i])), large.Contains(type) ? 2.10 : 1.02, "xz"[i / 2] + " " + own.Min(p => p[i]) + " to " + own.Max(p => p[i])); Assert.Greater(own.Min(p => p[1]), -.09); Assert.That(own.Max(p => p[1]), Is.InRange(.85, most));
        }

        // the page's bushes stay for Core/Crowns, all else of it goes
        [TestCase("mill", 0)] [TestCase("light", 0)] [TestCase("garden", 3)] [TestCase("obs", 0)] [TestCase("tower", 2)] [TestCase("pavil", 3)] [TestCase("oldq", 2)] [TestCase("fort", 4)] [TestCase("manor", 8)] [TestCase("lodge", 3)] [TestCase("terem", 7)] [TestCase("birdst", 12)] [TestCase("apiary", 8)]
        public void TheBushesStay(string type, int bushes) => Assert.AreEqual(bushes, Sculpt.Split(Ruin(type).Pos, Ruin(type).Col).Count(q => q.Faces == 80 && Of(type).Rest.Contains(q.At[0])));

        // the pavilion and the fort keep the floor on which one stands, the manor its path, its round bed and the trunks of its trees, the terem and the bird station their paving, the terem a sapling, the apiary its tree; nothing else of the page is left anywhere
        [Test]
        public void WhatStaysOfThePage()
        {
            foreach (string type in Tumbledown.TYPES)
            {
                var b = Ruin(type); var stays = Sculpt.Split(b.Pos, b.Col).Where(q => q.Faces != 80 && Of(type).Rest.Contains(q.At[0])).ToList(); Assert.AreEqual(type == "pavil" || type == "fort" ? 1 : type == "manor" ? 4 : type == "terem" ? 2 : type == "birdst" || type == "apiary" ? 1 : 0, stays.Count, type);
                if (type == "pavil") Assert.AreEqual(.10, stays[0].Hi[1], .01); if (type == "fort") Assert.AreEqual(.08, stays[0].Hi[1], .01);
            }
        }

        // the walls of the large ones stand over what the page had: a corner of the keep, the back of the manor, the chimney of the lodge
        [TestCase("fort", -.86, -.90, 1.45)] [TestCase("manor", -1.25, -1.43, 1.05)] [TestCase("lodge", .66, -.86, 1.10)] [TestCase("terem", 1.40, -.40, 1.70)] [TestCase("birdst", -1.35, -.45, .85)] [TestCase("birdst", .04, -1.51, .72)]
        public void HighestWhereItStillStands(string type, double x, double z, double high) => Assert.Greater(Own(type).Where(p => Math.Abs(p[0] - x) < .16 && Math.Abs(p[2] - z) < .16).Max(p => p[1]), high);

        // the fort lies in the snowy land: there is snow on its walls' crowns, none under the leaning beam
        [Test]
        public void SnowOnTheFort()
        {
            var own = Own("fort"); var s = Of("fort"); var pos = own.SelectMany(p => p.Select(v => (float)v)).ToArray(); var on = Snowcaps.Lie(pos, s.N.Select(v => (float)v).ToArray(), s.T.ToArray(), .04); Assert.IsNotNull(on);
            int crown = Enumerable.Range(0, own.Count).Count(k => own[k][1] > .4 && s.N[k * 3 + 1] > .8 && on[k] >= Snowcaps.LEVEL); Assert.Greater(crown, 200); Assert.IsFalse(Enumerable.Range(0, own.Count).Any(k => s.N[k * 3 + 1] < -.5 && on[k] > Snowcaps.LEVEL && on[k] < Snowcaps.BURIED));
        }

        // the crown is broken: higher at the back than in front, where one can look in; and one can walk in at the door
        [TestCase("mill", .610, .11)] [TestCase("light", .450, .10)] [TestCase("obs", .600, .11)]
        public void BrokenWallsWithADoor(string type, double r, double thick)
        {
            var wall = Own(type).Where(p => { double d = Math.Sqrt(p[0] * p[0] + p[2] * p[2]); return d < r + .02 && d > r - thick - .10; }).ToList(); double Top(double deg) => wall.Where(p => { double d = Math.Atan2(p[0], p[2]) * 180 / Math.PI - deg; while (d > 180) d -= 360; while (d < -180) d += 360; return Math.Abs(d) < 14; }).Select(p => p[1]).DefaultIfEmpty(0).Max();
            Assert.Greater(Math.Max(Top(160), Top(-160)), Top(35) + .18); Assert.IsFalse(Own(type).Any(p => Math.Abs(p[0]) < .06 && p[2] > r - thick && p[2] < r - .01 && p[1] > .12 && p[1] < .40), "the door is open");
        }

        // what one knows them by: the telescope's lens, the red band and hood of the lighthouse, the tiles of the garden house
        [Test]
        public void TheirSigns()
        {
            bool Any(string type, Func<double, double, double, bool> such) { var c = Of(type).C; return Enumerable.Range(0, c.Count / 3).Any(k => such(c[k * 3], c[k * 3 + 1], c[k * 3 + 2])); }
            Assert.IsTrue(Any("obs", (r, g, b) => b > r * 2.5 && b > .08), "lens"); Assert.IsTrue(Any("light", (r, g, b) => r > .25 && r > g * 3.2 && r > b * 5), "red"); Assert.IsTrue(Any("garden", (r, g, b) => g > r * 1.5 && g > b * 1.5 && g > .15), "tiles"); Assert.IsFalse(Any("mill", (r, g, b) => r > .5 && r > g * 4 && r > b * 8), "no red on the mill's stones");
            Assert.IsTrue(Any("pavil", (r, g, b) => r > .7 && r > g * 1.5 && b > .2), "roses"); Assert.IsTrue(Any("oldq", (r, g, b) => r > .24 && r > g * 2 && r > b * 4), "rusted iron"); Assert.IsTrue(Any("tower", (r, g, b) => r > .45 && r > g * 1.6 && r > b * 4), "its flag");
        }

        // what the last three left lying about: the terem's gilded cock and painted gable, the station's nests with eggs and its windsock, the apiary's honeycombs
        [Test]
        public void WhatLiesInTheGrass()
        {
            int Near(string type, double x, double z, double wide, double high, Func<double, double, double, bool> such) { var own = Own(type); var c = Of(type).C; return Enumerable.Range(0, own.Count).Count(k => Math.Abs(own[k][0] - x) < wide && Math.Abs(own[k][2] - z) < wide && own[k][1] < high && such(c[k * 3], c[k * 3 + 1], c[k * 3 + 2])); }
            Assert.Greater(Near("terem", 1.60, .80, .30, .40, (r, g, b) => r > .5 && g > .25 && b < .12), 60, "cock"); Assert.Greater(Near("terem", -.06, .19, .30, .40, (r, g, b) => r > g * 1.8 && r > b * 2), 5, "gable");
            foreach (var (x, z) in new[] { (.78, .82), (-.78, 1.62), (1.56, -.16), (-.28, -1.05) }) Assert.Greater(Near("birdst", x, z, .16, .16, (r, g, b) => g > r && r > .38 && b > .32), 40, "eggs at " + x + ", " + z); Assert.Greater(Near("birdst", 1.55, .94, .30, 1.2, (r, g, b) => r > .5 && r > g * 1.8 && r > b * 4), 40, "windsock");
            Assert.Greater(Near("apiary", .72, .13, .16, .08, (r, g, b) => r > .5 && r > g * 1.5 && b < .10), 200, "honeycomb");
        }

        // the straw roof has sunk in the middle, and one can look in over the fallen door
        [Test]
        public void TheApiarysRoofSags()
        {
            var own = Own("apiary"); double Ridge(double x) => own.Where(p => Math.Abs(p[0] - x) < .08 && Math.Abs(p[2] + 1.15) < .14).Max(p => p[1]); Assert.Less(Ridge(-1.00), (Ridge(-1.55) + Ridge(-.62)) / 2 - .02); Assert.IsFalse(own.Any(p => p[0] > -1.18 && p[0] < -.98 && Math.Abs(p[2] + .78) < .05 && p[1] > .19 && p[1] < .30));
        }

        // the broken end of a timber: splinters stand out of it, thin, no farther than three times its thickness
        [TestCase("tower")] [TestCase("oldq")]
        public void TimbersEndInSplinters(string type)
        {
            var own = Own(type); double top = own.Max(p => p[1]); var tip = own.Where(p => p[1] > top - .012).ToList(); Assert.Less(tip.Max(p => p[0]) - tip.Min(p => p[0]), .16); Assert.Less(tip.Max(p => p[2]) - tip.Min(p => p[2]), .16);
        }
    }
}
