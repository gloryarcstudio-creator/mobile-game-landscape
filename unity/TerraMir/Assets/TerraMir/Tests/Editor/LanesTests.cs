// Checks the kinds of path (step U857): what a stroke lays, changes and takes away with each of them, that the prototype's rule holds where nothing is said, what the ground's shader
// is told of a path and of the cells beside it, which way the planks lie, and that the save brings the kinds back (and reads a save without them).
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class LanesTests
    {
        LandShape land; Lands lands; Earthworks works; Construction town; Folk folk; PathStroke paths; byte[] kind, across;

        [SetUp]
        public void SetUp()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world").text); land = LandShape.FromWorld(w); lands = Lands.FromWorld(w, land);
            var surface = new LandSurface(land); works = new Earthworks(land, lands, surface); town = new Construction(land, lands, works);
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings").bytes)) if (b.I >= 0) town.AddStart(b.Type, b.I, b.J, b.Ruin);
            folk = new Folk(land, lands, town.Hall.I, town.Hall.J, 7, works.Stock) { Sites = town }; town.Folk = folk; folk.Spawn(5);
            System.Array.Clear(land.Path, 0, land.N); paths = new PathStroke(land, lands, surface); kind = new byte[land.N]; across = new byte[land.N];
        }

        void Stroke(int ai, int aj, int bi, int bj, int of, bool? rub = false) { paths.Kind = of; paths.Rub = rub; paths.Begin(ai, aj); paths.Move(bi, bj, 10); paths.End(); }
        string Laid() => string.Join(" ", Enumerable.Range(0, land.N).Where(c => land.Path[c] != 0).Select(c => c + ":" + land.Lane[c]));

        [Test]
        public void AStrokeLaysTheChosenKind()
        {
            int v = land.LaneVersion; Stroke(13, 16, 24, 16, Lanes.PLANKS); Assert.AreEqual("1133:2 1134:2 1135:2 1136:2 1137:2 1138:2 1139:2", Laid(), "where the prototype lays its own"); Assert.Greater(land.LaneVersion, v);
        }

        [Test]
        public void AlongAPathItChangesItsKind()
        {
            Stroke(13, 16, 24, 16, Lanes.FLAGS); int n = paths.Changed; Stroke(14, 16, 16, 16, Lanes.BRICK); Assert.AreEqual("1133:0 1134:1 1135:1 1136:1 1137:0 1138:0 1139:0", Laid(), "three cells of it"); Assert.AreEqual(n + 3, paths.Changed);
            Stroke(14, 16, 16, 16, Lanes.BRICK); Assert.AreEqual(n + 3, paths.Changed, "the same once more changes nothing"); Stroke(14, 16, 14, 16, Lanes.GRAVEL); Assert.AreEqual(n + 4, paths.Changed, "one cell alone");
        }

        [Test]
        public void TheRubberTakesAwayWhereverItStarts()
        {
            Stroke(13, 16, 24, 16, Lanes.COBBLES); Stroke(13, 15, 16, 16, 0, true); Assert.IsFalse(Laid().Contains("1136:"), "it began beside the path"); Assert.IsTrue(Laid().Contains("1138:3")); Assert.IsFalse(Laid().Contains(":0"), "and lays nothing");
        }

        [Test]
        public void WithNothingSaidThePrototypesRuleHolds()
        {
            Stroke(13, 16, 24, 16, 0, null); Assert.AreEqual("1133:0 1134:0 1135:0 1136:0 1137:0 1138:0 1139:0", Laid()); Stroke(13, 16, 24, 16, 0, null); Assert.AreEqual("", Laid(), "a stroke that starts on a path takes it away");
        }

        [Test]
        public void UnderTheCloudsNothingChanges()
        {
            int c = Enumerable.Range(0, land.N).First(q => lands.Hidden(q)); land.Path[c] = 1; paths.Kind = 1; paths.Rub = false; paths.Cell(c); Assert.AreEqual(0, land.Lane[c]);
        }

        [Test]
        public void TheGroundBesideAPathIsOfItsKind()
        {
            Stroke(13, 16, 24, 16, Lanes.BRICK); Lanes.Fill(land, kind, across); foreach (int c in new[] { 1133, 1139, 1133 - 1, 1139 + 1, 1135 - land.W, 1135 + land.W, 1133 - 1 - land.W }) Assert.AreEqual(Lanes.BRICK, kind[c], "cell " + c);
            Assert.AreEqual(0, kind[1135 + 2 * land.W], "two cells away"); Assert.AreEqual(3 * 9, kind.Count(q => q != 0));
        }

        [Test]
        public void PlanksLieAcrossTheWay()
        {
            Stroke(13, 16, 24, 16, Lanes.PLANKS); Lanes.Fill(land, kind, across); Assert.AreEqual(1, across[1135], "the way goes along i"); Assert.AreEqual(1, across[1135 - land.W], "so does its edge");
            System.Array.Clear(land.Path, 0, land.N); Stroke(14, 10, 14, 16, Lanes.PLANKS); Lanes.Fill(land, kind, across); Assert.AreEqual(0, across[854], "the way goes along j"); Assert.AreEqual(0, across[855]);
            System.Array.Clear(land.Path, 0, land.N); Stroke(13, 16, 24, 16, Lanes.BRICK); Lanes.Fill(land, kind, across); Assert.IsTrue(across.All(q => q == 0), "only planks have a side");
        }

        [Test]
        public void TheSaveKeepsTheKinds()
        {
            Stroke(13, 16, 24, 16, Lanes.FLAGS); Assert.IsNull(SaveGame.Capture(land, lands, works, town, folk).pk, "flagstones alone say nothing"); Stroke(14, 16, 16, 16, Lanes.GRAVEL); string was = Laid();
            var s = JsonUtility.FromJson<SaveData>(JsonUtility.ToJson(SaveGame.Capture(land, lands, works, town, folk))); System.Array.Clear(land.Path, 0, land.N); System.Array.Clear(land.Lane, 0, land.N); int v = land.LaneVersion;
            Assert.IsTrue(SaveGame.Apply(s, land, lands, works, town, folk)); Assert.AreEqual(was, Laid()); Assert.Greater(land.LaneVersion, v, "and the ground is drawn anew");
            s.pk = null; Assert.IsTrue(SaveGame.Apply(s, land, lands, works, town, folk)); Assert.AreEqual(was.Replace(":4", ":0"), Laid(), "a save from before the kinds");
            s.pk = s.pa.Select(q => 77).ToArray(); Assert.IsTrue(SaveGame.Apply(s, land, lands, works, town, folk)); Assert.AreEqual(was.Replace(":4", ":0"), Laid(), "a kind this game does not know");
        }
    }
}
