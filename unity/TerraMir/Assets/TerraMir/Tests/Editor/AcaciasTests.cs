// Checks the umbrella acacias of the plains (step U1163, Core/Acacias): they stand on the sands away from water and nowhere else, the palms keep the shores; the crown is flat, high and wide and its boughs lead to
// it; their card says what they are; the giraffes stand at them with their lips in the leaves; the page's world has none.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class AcaciasTests
    {
        static WorldData world; static WorldData World => world ??= JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text);
        static LandShape Land() { var land = LandShape.FromWorld(World); land.ArtRevision = 455; return land; }

        [Test]
        public void TheyStandOnTheSandsAwayFromTheWater()
        {
            var land = Land(); int here = 0, palms = 0; var looks = new int[Acacias.LOOKS]; for (int c = 0; c < land.N; c++)
            {
                if (land.Obj[c] != Flora.T_TREE || land.Climate[c] != Dweller.SAND || Flora.TreeZone(c, land.W, 455) != Palms.TREE) { Assert.IsNull(land.Obj[c] == Flora.T_TREE ? Acacias.Kind(land, c) : null); continue; } int i = c % land.W, j = c / land.W; double near = 99;
                for (int b = 0; b < land.H; b++) for (int a = 0; a < land.W; a++) if (land.Heights[land.Idx(a, b)] < 1) near = Math.Min(near, Math.Max(Math.Abs(a - i), Math.Abs(b - j))); string name = TreeNames.Of(land, c);
                if (near > Acacias.WATER) { here++; looks[Acacias.Look(i, j)]++; Assert.AreEqual(Acacias.NAME, name); Assert.AreEqual(Acacias.Key(Acacias.Look(i, j)), Acacias.Kind(land, c)); Assert.AreEqual(Acacias.Kind(land, c), Boles.Kind(land, c)); } else { palms++; StringAssert.EndsWith("пальма", name); Assert.IsNull(Acacias.Kind(land, c)); Assert.AreEqual(Palms.TREE, Boles.Kind(land, c)); }
            }
            Assert.Greater(here, 15); Assert.Greater(palms, 25); foreach (int k in looks) Assert.Greater(k, here * .2); Assert.IsTrue(TreeNames.She(Acacias.NAME)); Assert.AreEqual(Acacias.LOOKS, Enumerable.Range(0, Acacias.LOOKS).Select(Acacias.Key).Distinct().Count());
            var old = LandShape.FromWorld(JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world").text)); for (int c = 0; c < old.N; c++) Assert.IsFalse(Acacias.On(old, c));
        }

        [Test]
        public void TheCrownIsAFlatRoofOverForkedBoughs()
        {
            for (int look = 0; look < Acacias.LOOKS; look++) foreach (bool far in new[] { false, true })
            {
                string what = look + (far ? " far" : ""); var g = Acacias.Make(look, far); int n = g.Pos.Count / 3; Assert.AreEqual(g.Pos.Count, g.Nor.Count, what); Assert.AreEqual(g.Pos.Count, g.Col.Count, what); Assert.IsTrue(g.Tri.All(k => k >= 0 && k < n), what); Assert.IsTrue(g.Pos.Concat(g.Nor).All(v => !double.IsNaN(v)), what); Assert.IsTrue(g.Col.All(v => v >= 0 && v <= 1.35), what);
                Assert.Less(g.Tri.Count / 3, far ? 1500 : 4400, what); var twig = Acacias.Twig(g); Assert.AreEqual(g.Pos.Count, twig.Count, what); var wood = new List<int>(); var leaf = new List<int>(); for (int k = 0; k < n; k++) { if (twig[k * 3 + 2] == Barks.CARD) wood.Add(k); else leaf.Add(k); } Assert.Greater(wood.Count, 100, what); Assert.Greater(leaf.Count, 400, what);
                double Far(int k) => TerraMath.JsHypot(g.Pos[k * 3], g.Pos[k * 3 + 2]); double top = leaf.Max(k => g.Pos[k * 3 + 1]), low = leaf.Min(k => g.Pos[k * 3 + 1]); Assert.That(top, Is.InRange(1.4, 1.85), what); Assert.Greater(low, .85, what + ": nothing hangs low"); Assert.That(leaf.Max(Far), Is.InRange(.80, 1.12), what); Assert.Less(wood.Min(k => g.Pos[k * 3 + 1]), -.02, what + ": it stands in the ground"); Assert.Less(wood.Max(k => g.Pos[k * 3 + 1]), top, what);
                // four fifths of its leaves lie in the topmost quarter of the tree: a roof, not a ball
                Assert.Greater(leaf.Count(k => g.Pos[k * 3 + 1] > top - .36), leaf.Count * .78, what); for (int side = 0; side < 6; side++) { double a = Math.PI / 3 * side; Assert.IsTrue(leaf.Any(k => g.Pos[k * 3] * Math.Cos(a) + g.Pos[k * 3 + 2] * Math.Sin(a) > .55), what + ": all round, " + side); }
                // the end of every bough is among leaves
                foreach (int k in wood) if (g.Pos[k * 3 + 1] > (look == 0 ? 1.27 : 1.50)) Assert.Less(leaf.Min(q => Math.Pow(g.Pos[k * 3] - g.Pos[q * 3], 2) + Math.Pow(g.Pos[k * 3 + 1] - g.Pos[q * 3 + 1], 2) + Math.Pow(g.Pos[k * 3 + 2] - g.Pos[q * 3 + 2], 2)), .03, what);
            }
        }

        [Test]
        public void TheGiraffesBrowseOnThem([Values(false, true)] bool drawn)
        {
            var land = Land(); var lands = Lands.FromWorld(World, land); for (int k = 1; k < lands.Open.Length; k++) lands.Open[k] = true;
            if (drawn) { land.Canopy = new Canopy(land); for (int look = 0; look < Acacias.LOOKS; look++) { var g = Acacias.Make(look, false); land.Canopy.Add(Acacias.Key(look), g.Pos.Select(v => (float)v).ToArray(), g.Tri); } }
            var el = new Elephants(land, lands) { CamX = () => 27, CamZ = () => 118, CamDist = () => 14 }; var spring = new WarmSpring(land, lands); var zb = new Zebras(land, lands, el, spring) { CamX = () => 27, CamZ = () => 118, CamDist = () => 14 }; var gf = new Giraffes(land, lands, el, zb, spring) { CamX = () => 27, CamZ = () => 118, CamDist = () => 14 };
            for (int k = 0; k < 20; k++) { el.Update(.1, k * .1); zb.Update(.1, k * .1); gf.Update(.1, k * .1); } Assert.IsTrue(gf.Init); Assert.GreaterOrEqual(gf.S.Count, 2);
            foreach (var e in gf.S)
            {
                int c = land.Idx((int)Math.Floor(e[0]) + (int)Math.Round(Math.Cos(e[2])), (int)Math.Floor(e[1]) + (int)Math.Round(Math.Sin(e[2]))); Assert.IsNotNull(Acacias.Kind(land, c)); Assert.IsTrue(gf.Good(e[0], e[1])); Assert.Less(Math.Sin(e[2]), .5, "not behind the tree"); if (!drawn) continue;
                double s = Giraffes.SIZE, lean = e[3], on = s * (.19 * Math.Cos(lean) + .62 * Math.Sin(lean) + .16), up = land.Underfoot(e[0], e[1]) + s * (.74 + .62 * Math.Cos(lean) - .19 * Math.Sin(lean)), x = e[0] + Math.Cos(e[2]) * on, z = e[1] + Math.Sin(e[2]) * on; var rim = land.Canopy.Rim(c, 1, e[2] + Math.PI, .86);
                Assert.Less(TerraMath.JsHypot(x - rim[0], z - rim[2]), .30, "her lips are at the rim"); Assert.Less(Math.Abs(up - rim[1]), .30, "as high as its leaves");
            }
        }
    }
}
