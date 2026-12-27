// Step U965: the trees beside a building, a ruin or a decoration have crowns of boughs, branches and roots.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class BoughsTests
    {
        static IEnumerable<BuildingMesh> Models() => new[] { "buildings448", "restored", "decormesh" }.SelectMany(f => BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/" + f).bytes));
        static List<Sculpt.Part> Trees(List<Sculpt.Part> parts) => Boughs.Of(parts.FindAll(q => q.Faces == 80 && q.Col[1] > 1.35 * q.Col[0] && q.Col[1] > 1.6 * q.Col[2] && q.Half(1) > .5 * q.Half(0)));
        sealed class Made { public List<double> P = new List<double>(), N = new List<double>(), C = new List<double>(); public List<int> T = new List<int>(); public Sculpt M; public Made() { M = new Sculpt(P, N, C, T); } }

        [Test]
        public void TheManorTheTeremAndTheApiaryHaveTrees()
        {
            var with = Models().Where(b => Trees(Sculpt.Split(b.Pos, b.Col)).Count > 0).Select(b => b.Type).ToList(); foreach (string s in new[] { "manor", "terem", "apiary", "dec_48", "dec_52", "dec_56" }) Assert.Contains(s, with);
            foreach (string s in new[] { "garden", "tower", "fort", "dec_10", "dec_31" }) CollectionAssert.DoesNotContain(with, s);      // bushes are no trees
        }

        [Test]
        public void ACrownIsAsLargeAsTheBallAndLighterAbove()
        {
            foreach (var b in Models())
            {
                var parts = Sculpt.Split(b.Pos, b.Col); var trees = Trees(parts); if (trees.Count == 0) continue; var o = new Made(); Boughs.Grow(o.M, trees); int n = o.P.Count / 3; Assert.Greater(o.T.Count, 0); Assert.LessOrEqual(o.T.Count / 3, 1700 * trees.Count, b.Type);
                foreach (double v in o.P.Concat(o.N)) Assert.IsFalse(double.IsNaN(v), b.Type); foreach (double v in o.C) Assert.IsTrue(v >= 0 && v <= 1);
                for (int i = 0; i < 3; i++) { Assert.AreEqual(trees.Min(q => q.Lo[i]), Enumerable.Range(0, n).Min(k => o.P[k * 3 + i]), i == 1 ? .17 : .11, b.Type + " " + i); Assert.AreEqual(trees.Max(q => q.Hi[i]), Enumerable.Range(0, n).Max(k => o.P[k * 3 + i]), .11, b.Type + " " + i); }
                double low = trees.Min(q => q.Lo[1]), high = trees.Max(q => q.Hi[1]); double Green(Func<double, bool> at) => Enumerable.Range(0, n).Where(k => at((o.P[k * 3 + 1] - low) / (high - low))).Average(k => o.C[k * 3 + 1]); Assert.Greater(Green(u => u > .7), 1.25 * Green(u => u < .3), b.Type);
                Assert.IsTrue(Enumerable.Range(0, n).All(k => o.C[k * 3 + 1] > o.C[k * 3]), b.Type);
            }
        }

        // step U969: a camera learns where the crowns are; those of one tree are one, and all of the crown is in it
        [Test]
        public void WhereTheCrownsAre()
        {
            int own = 0; foreach (var b in Models())
            {
                var trees = Trees(Sculpt.Split(b.Pos, b.Col)); if (trees.Count == 0) continue; string name = "test_" + b.Type + own++; Assert.IsNull(Boughs.Tops(name)); Boughs.Note(name, trees); var tops = Boughs.Tops(name); Assert.That(tops.Count, Is.InRange(1, trees.Count), b.Type);
                foreach (var q in trees) Assert.IsTrue(tops.Any(t => TerraMath.JsHypot(q.Mid(0) - t[0], q.Mid(2) - t[1]) < t[2] && q.Lo[1] >= t[3] - 1e-6 && q.Hi[1] <= t[4] + 1e-6), b.Type); foreach (var t in tops) { Assert.That(t[2], Is.InRange(.2, 1.6), b.Type); Assert.Greater(t[4], t[3] + .3); }
            }
        }

        [Test]
        public void ACameraStaysOutOfThem()
        {
            var land = LandShape.FromWorld(JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text)); var sight = new ViewLine(land); sight.Clear(); var ball = Sculpt.Split(Models().First(b => b.Type == "dec_52").Pos, Models().First(b => b.Type == "dec_52").Col); Boughs.Note("test_seen", Trees(ball)); var t = Boughs.Tops("test_seen")[0];
            double x = 14, z = 13, y = 20, eye = y + (t[3] + t[4]) / 2; Assert.AreEqual(6, sight.Open(x - 4, eye, z, 1, 0, 0, 6, .2, c => 0), 1e-9); foreach (double rot in new[] { 0, 1.1, 2.7 })
            {
                sight.Clear(); sight.Crowns("test_seen", x, y, z, rot); Assert.AreEqual(1, sight.Count); double mx = x + Math.Cos(rot) * t[0] + Math.Sin(rot) * t[1], mz = z + Math.Cos(rot) * t[1] - Math.Sin(rot) * t[0];
                Assert.That(sight.Open(mx - 4, eye, mz, 1, 0, 0, 6, .2, c => 0), Is.InRange(4 - t[2] - .35, 4 - t[2] + .001), "it stops before the crown"); Assert.AreEqual(6, sight.Open(mx - 4, eye, mz + t[2] + .4, 1, 0, 0, 6, .2, c => 0), 1e-9, "and goes past it");
            }
            sight.Clear(); sight.Crowns("nothing", x, y, z); Assert.AreEqual(0, sight.Count);
        }

        // branches begin at the trunk and end within the crown, roots end at its foot
        [Test]
        public void TheTrunkHasRootsAndBranches()
        {
            int stems = 0; foreach (var b in Models())
            {
                var parts = Sculpt.Split(b.Pos, b.Col); foreach (var q in Trees(parts)) foreach (var s in parts.Where(x => Boughs.Stem(x, q)))
                {
                    stems++; var o = new Made(); Boughs.Wood(o.M, s, q, 1); double r = Math.Max(s.Half(0), s.Half(2)); for (int k = 0; k < o.P.Count / 3; k++)
                    {
                        double x = o.P[k * 3] - s.Mid(0), y = o.P[k * 3 + 1], z = o.P[k * 3 + 2] - s.Mid(2), far = Math.Sqrt(x * x + z * z); Assert.GreaterOrEqual(y, s.Lo[1] - .06, b.Type); Assert.LessOrEqual(y, q.Mid(1), b.Type); Assert.LessOrEqual(far, y < s.Lo[1] + r * 3 ? r * 3.4 : q.Half(0) * .9, b.Type);
                    }
                }
            }
            Assert.GreaterOrEqual(stems, 9);
        }

        // step U1007: the trunks are made anew with a coat of bark, and nothing of the old ones is left
        sealed class Coated { public List<int> Rest = new List<int>(); public Made O = new Made(); public Barks.Coat On = new Barks.Coat(); public BuildingMesh B; public bool Any; }
        static Coated Strip(BuildingMesh b) { var r = new Coated { B = b }; r.Any = Crowns.Strip(b.Type, b.Pos, b.Col, r.Rest, r.O.P, r.O.N, r.O.C, r.O.T, r.On); return r; }
        [Test]
        public void TrunksWearBarkAndTheBirchesOfTheTeremAreWhite()
        {
            var with = new List<string>(); foreach (var b in Models())
            {
                var s = Strip(b); if (s.On.At.Count == 0) continue; with.Add(b.Type); int n = s.O.P.Count / 3; Assert.AreEqual(s.On.At.Count, s.On.At.Distinct().Count(), b.Type); Assert.AreEqual(s.On.At.Count, s.On.U.Count); Assert.AreEqual(s.On.At.Count, s.On.V.Count); Assert.AreEqual(s.On.At.Count, s.On.Pale.Count);
                foreach (int k in s.On.At) { Assert.That(k, Is.InRange(0, n - 1)); Assert.GreaterOrEqual(s.O.P[k * 3 + 1], -.12, b.Type); Assert.LessOrEqual(s.O.C[k * 3 + 1], s.O.C[k * 3] + .02, b.Type + ": wood is brown or white"); } Assert.IsTrue(s.On.Pale.All(x => x == (b.Type == "terem")), b.Type);
                // round every tube the picture closes: the first and the last corner of a ring lie in one place and a whole number of pictures apart
                for (int k = 1; k < s.On.At.Count; k++) { int a = s.On.At[k - 1], c = s.On.At[k]; if (c != a + 1 || s.On.V[k] != s.On.V[k - 1]) continue; Assert.Less(Math.Abs(s.On.U[k] - s.On.U[k - 1]), .75, b.Type); }
                Assert.Less(s.On.At.Count, 1400, b.Type); foreach (var q in Sculpt.Split(b.Pos, b.Col)) if (Boughs.Bearer(b.Type) && Boughs.Timber(b.Type, q)) foreach (int k in q.At) Assert.IsFalse(s.Rest.Contains(k), b.Type + " keeps its old trunk");
            }
            foreach (string t in new[] { "manor", "terem", "apiary", "dec_48", "dec_52", "dec_56", "dec_89", "bare_89" }) Assert.Contains(t, with);
        }

        // the crown of the tree house hung in the air above its roof: now wood goes from the ground into it, through the roof and on both sides of the house, and none of it crosses the walls' outside
        [Test]
        public void TheTreeHouseIsHeldByItsTree()
        {
            var b = Models().First(x => x.Type == "dec_48"); var s = Strip(b); var wood = s.On.At.Select(k => (x: s.O.P[k * 3], y: s.O.P[k * 3 + 1], z: s.O.P[k * 3 + 2])).ToList(); var trees = Trees(Sculpt.Split(b.Pos, b.Col)); double low = trees.Min(q => q.Lo[1]);
            Assert.Greater(wood.Max(p => p.y), low + .25); Assert.Less(wood.Min(p => p.y), .0); Assert.IsTrue(wood.Any(p => p.x > .33 && p.y > .85 && p.y < 1.1)); Assert.IsTrue(wood.Any(p => p.x < -.33 && p.y > .85 && p.y < 1.1)); Assert.IsTrue(wood.Any(p => Math.Abs(p.x) < .1 && p.y > 1.25 && p.y < low + .3 && p.z > -.3));
            foreach (var p in wood) { Assert.Less(Math.Abs(p.x), .52); if (p.y > low + .22) Assert.IsTrue(trees.Any(q => Math.Pow((p.x - q.Mid(0)) / q.Half(0), 2) + Math.Pow((p.y - q.Mid(1)) / q.Half(1), 2) + Math.Pow((p.z - q.Mid(2)) / q.Half(2), 2) < 1.05), $"a bough ends in the air at {p.x:0.00} {p.y:0.00} {p.z:0.00}"); if (p.y > .84 && p.y < 1.08 && Math.Abs(p.x) > .16 && p.z > -.26) Assert.Greater(Math.Abs(p.x), .25, "within the house"); }
        }

        // the bough of the swing tree goes over the place where its rope hangs
        [Test]
        public void TheRopeOfTheSwingHangsFromABough()
        {
            foreach (var b in Models().Where(x => x.Type == "dec_89" || x.Type == "bare_89")) { var s = Strip(b); var near = s.On.At.Where(k => Math.Abs(s.O.P[k * 3 + 2] - .5) < .07 && Math.Abs(s.O.P[k * 3]) < .06).Select(k => s.O.P[k * 3 + 1]).ToList(); Assert.IsNotEmpty(near); Assert.That(near.Average(), Is.InRange(1.17, 1.31), b.Type); }
        }

        // the apples and berries that hung on a ball lie on the crown that has taken its place
        [Test]
        public void FruitHangsOnTheCrown()
        {
            var with = new List<string>(); foreach (var b in Models())
            {
                var parts = Sculpt.Split(b.Pos, b.Col); var trees = Trees(parts); if (trees.Count == 0) continue; var crown = new Made(); Boughs.Grow(crown.M, trees); foreach (var f in parts.Where(q => !trees.Contains(q) && Boughs.Fruit(q, trees)))
                {
                    if (!with.Contains(b.Type)) with.Add(b.Type); var o = new Made(); Boughs.Hang(o.M, f, trees); int n = o.P.Count / 3; double[] mid = { 0, 0, 0 }; for (int i = 0; i < 3; i++) mid[i] = (Enumerable.Range(0, n).Min(k => o.P[k * 3 + i]) + Enumerable.Range(0, n).Max(k => o.P[k * 3 + i])) / 2;
                    double near = Enumerable.Range(0, crown.P.Count / 3).Min(k => Math.Sqrt(Math.Pow(crown.P[k * 3] - mid[0], 2) + Math.Pow(crown.P[k * 3 + 1] - mid[1], 2) + Math.Pow(crown.P[k * 3 + 2] - mid[2], 2))); Assert.Less(near, .12, b.Type);
                    double moved = Math.Sqrt(Math.Pow(f.Mid(0) - mid[0], 2) + Math.Pow(f.Mid(1) - mid[1], 2) + Math.Pow(f.Mid(2) - mid[2], 2)); Assert.Less(moved, .55, b.Type);
                }
            }
            CollectionAssert.AreEquivalent(new[] { "apiary", "dec_52", "dec_56" }, with);
        }

        // in the snowy lands the tops of its boughs are white, what is under them is green, and a leaf is never half of each
        [Test]
        public void SnowLiesOnTheTopOfACrown()
        {
            foreach (string type in new[] { "dec_48", "dec_52", "dec_56", "manor" })
            {
                var b = Models().Last(x => x.Type == type); var o = new Made(); Boughs.Grow(o.M, Trees(Sculpt.Split(b.Pos, b.Col))); int n = o.P.Count / 3; var nor = o.N.Select(v => (float)v).ToArray(); var on = Snowcaps.Lie(o.P.Select(v => (float)v).ToArray(), nor, o.T.ToArray(), Snowcaps.BELOW, Enumerable.Repeat(true, n).ToArray()); Assert.IsNotNull(on, type);
                bool White(int k) => on[k] > Snowcaps.LEVEL; int white = Enumerable.Range(0, n).Count(White); Assert.Greater(white, n * .10, type); Assert.Less(white, n * .6, type); for (int k = 0; k < n; k++) if (White(k)) Assert.Greater(nor[k * 3 + 1], .2, type);
                double High(bool w) => Enumerable.Range(0, n).Where(k => White(k) == w).Average(k => o.P[k * 3 + 1]); Assert.Greater(High(true), High(false) + .1, type);
                var many = new int[n]; foreach (int k in o.T) many[k]++; for (int t = 0; t + 5 < o.T.Count; t += 3) if (o.T[t] == o.T[t + 3] && many[o.T[t]] == 2 && many[o.T[t + 1]] + many[o.T[t + 2]] == 3) Assert.AreEqual(1, new[] { t, t + 1, t + 2, t + 3, t + 4, t + 5 }.Select(k => White(o.T[k])).Distinct().Count(), type);
            }
        }
    }
}
