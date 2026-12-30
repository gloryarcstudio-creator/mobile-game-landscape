// Step U887: ground shaped round a house cuts it and the residents there off from the hall. The residents climb out (Core/Homeward), the building
// gets a way that spoils no other (Core/Approach), its card and the line «Пока ждёте» lead to it, and the earth tool says it beforehand.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class HomewardTests
    {
        LandShape land; Construction town; Folk folk; Earthworks works; double t; readonly List<string> told = new List<string>();

        [SetUp]
        public void Town()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text);
            land = LandShape.FromWorld(w); var lands = Lands.FromWorld(w, land); works = new Earthworks(land, lands, new LandSurface(land)); town = new Construction(land, lands, works);
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings448").bytes)) if (b.I >= 0) town.AddStart(b.Type, b.I, b.J, b.Ruin);
            town.IndexBuildings(); t = 0; told.Clear();
            folk = new Folk(land, lands, town.Hall.I, town.Hall.J, 74, works.Stock) { Sites = town, Zones = true, Shifts = true, Climbs = true }; town.Folk = folk; folk.Spawn(3); town.Stock.Wood = town.Stock.Stone = town.Stock.Planks = 60;
            town.Access = new Approach(town, land, works, new Stairs(land, lands, town.Stock)) { Toast = (m, bad) => told.Add(m) };
        }
        void Run(double seconds) { for (double s = 0; s < seconds; s += .1) { t += .1; folk.Update(.1, t); } }

        // a finished house near the hall with a wall round it, up to that many levels high
        Building Walled(int up, string kind = "house")
        {
            var hall = town.Hall; var spots = new List<(int d, int i, int j)>();
            for (int j = hall.J - 14; j <= hall.J + 14; j++) for (int i = hall.I - 14; i <= hall.I + 14; i++) if (land.Inb(i - 3, j - 3) && land.Inb(i + 4, j + 4) && Free(i, j)) spots.Add((Math.Abs(i - hall.I) + Math.Abs(j - hall.J), i, j));
            Assert.IsNotEmpty(spots); var (_, x, y) = spots.Min(); for (int j = y - 1; j <= y + 2; j++) for (int i = x - 1; i <= x + 2; i++) { land.Heights[land.Idx(i, j)] = land.Heights[land.Idx(x, y)]; land.Obj[land.Idx(i, j)] = 0; }
            var b = new Building { T = kind, I = x, J = y, Done = true, Lvl = 1 }; town.List.Add(b); town.IndexBuildings(); town.Version++; Assert.IsFalse(town.Access.Cut(b)); foreach (int c in Ring(b)) { land.Obj[c] = 0; land.Heights[c] = land.Heights[land.Idx(x, y)] + up; } town.Version++; return b;
        }
        bool Free(int x, int y) { for (int j = y - 2; j <= y + 3; j++) for (int i = x - 2; i <= x + 3; i++) { int c = land.Idx(i, j); if (land.Bld[c] != 0 || land.Rock[c] != 0 || land.Heights[c] < 2 || land.Heights[c] > 5 || land.Obj[c] >= 10 || land.BridgeEnd[c] != 0 || land.Protected[c] != 0) return false; } return true; }
        IEnumerable<int> Ring(Building b) { for (int j = b.J - 2; j <= b.J + 3; j++) for (int i = b.I - 2; i <= b.I + 3; i++) if (i == b.I - 2 || i == b.I + 3 || j == b.J - 2 || j == b.J + 3) yield return land.Idx(i, j); }
        void Put(Folk.Person f, int i, int j) { f.X = i + .5 + f.OX; f.Z = j + .5 + f.OZ; f.State = "idle"; f.JobKind = null; f.Path = null; f.Wait = 0; }

        [Test]
        public void ResidentsBehindALedgeClimbOut()
        {
            var b = Walled(5); var f = folk.People[0]; Put(f, b.I - 1, b.J - 1); Assert.IsFalse(folk.Reaches(folk.CellOf(f), folk.CellOf(folk.People[1])));
            folk.Climbs = false; Run(40); Assert.AreEqual(0, town.Reach()[folk.CellOf(f)], "on the page it stays there"); folk.Climbs = true; Run(60); Assert.AreEqual(1, town.Reach()[folk.CellOf(f)]);
        }

        [Test]
        public void AWorkerClimbsToItsWorkplace()
        {
            var b = Walled(5, "farm"); var f = folk.People[0]; Assert.IsTrue(folk.AddWorker(b, 2)); f = folk.People.First(q => q.Role == b); Assert.AreEqual(1, town.Reach()[folk.CellOf(f)]); bool there = false;
            for (int k = 0; k < 90 && !there; k++) { Run(1); int c = folk.CellOf(f); there = c % land.W >= b.I - 1 && c % land.W <= b.I + 2 && c / land.W >= b.J - 1 && c / land.W <= b.J + 2; } Assert.IsTrue(there);
        }

        [Test]
        public void ABoatBringsOneOverWhenNobodyLooks()
        {
            var b = Walled(2); foreach (int c in Ring(b)) land.Heights[c] = 0; town.Version++; var f = folk.People[0]; Put(f, b.I - 1, b.J - 1); int near = land.Idx(b.I, b.J); folk.Eye = () => near;
            Run(30); Assert.AreEqual(0, town.Reach()[folk.CellOf(f)], "in full view nobody vanishes"); folk.Eye = () => land.Idx(60, 100); Run(15); Assert.AreEqual(1, town.Reach()[folk.CellOf(f)]);
        }

        [Test]
        public void TheNearestWhoCanWalkThereIsHired()
        {
            var b = Walled(5); var hut = town.List.First(q => q.Done && q != b && q != town.Hall && !q.Ruin || q == town.Hall); Put(folk.People[0], b.I - 1, b.J - 1); Put(folk.People[1], town.Hall.I - 1, town.Hall.J - 1); Put(folk.People[2], town.Hall.I - 1, town.Hall.J);
            Assert.IsTrue(folk.AddWorker(hut, 9)); Assert.IsNull(folk.People[0].Role, "it could not walk there");
        }

        [Test]
        public void AWayIsMadeAndTheRestStaysReachable([Values(2, 3, 6)] int up)
        {
            var b = Walled(up); var heights = (int[])land.Heights.Clone(); int version = land.StairVersion, stairs = land.Stairs.Count; var before = town.List.Where(q => town.Reached(q, town.Reach())).ToList();
            Assert.IsTrue(town.Access.Cut(b)); var p = town.Access.To(b); Assert.IsNotNull(p); CollectionAssert.AreEqual(heights, land.Heights, "only looked at"); Assert.AreEqual(stairs, land.Stairs.Count); Assert.AreEqual(version, land.StairVersion); Assert.AreSame(p, town.Access.To(b));
            Assert.LessOrEqual(p.Levels.Count, 8); Assert.AreSame(b, town.Access.Next(true)); int wood = town.Stock.Wood, stone = town.Stock.Stone; Assert.IsTrue(town.Access.Make(b)); Assert.AreEqual((wood - p.Wood, stone - p.Stone), (town.Stock.Wood, town.Stock.Stone));
            Assert.IsFalse(town.Access.Cut(b)); var reach = town.Reach(); foreach (var q in before) Assert.IsTrue(town.Reached(q, reach), q.T); Assert.IsNull(town.Access.To(b)); StringAssert.StartsWith("Подход готов", told.Last());
        }

        [Test]
        public void ItsCardAndTheLineLeadThere()
        {
            var b = Walled(6); var p = town.Access.To(b); var c = BuildingCard.Of(b, town); Assert.AreEqual(BuildingCard.Do.Way, c.Acts[0].What); Assert.IsTrue(c.Acts[0].Can); Assert.IsTrue(c.Acts[0].First); StringAssert.Contains("не дойти", c.Note);
            var m = new Meanwhile(town); m.Update(0, "campaign"); Assert.AreEqual(Meanwhile.What.Way, m.Now); Assert.AreSame(b, m.At);
            town.Stock.Wood = town.Stock.Stone = 0; c = BuildingCard.Of(b, town); if (p.Wood + p.Stone > 0) { Assert.IsFalse(c.Acts[0].Can); Assert.AreEqual(1, c.Acts.Count(a => a.What == BuildingCard.Do.Buy)); m.Update(200, "campaign"); Assert.AreNotEqual(Meanwhile.What.Way, m.Now); Assert.IsFalse(town.Access.Make(b)); }
            town.Stock.Wood = town.Stock.Stone = 60; Assert.IsTrue(town.Access.Make(b)); c = BuildingCard.Of(b, town); Assert.IsFalse(c.Acts.Exists(a => a.What == BuildingCard.Do.Way)); StringAssert.DoesNotContain("не дойти", c.Note);
        }

        // step U1175: a house on an islet of its own, as a canal and the sea leave it
        Building Islet(int deep) { var b = Walled(2); foreach (int c in Ring(b)) { land.Heights[c] = deep; town.Lands.BaseH[c] = deep; } town.Version++; Assert.IsTrue(town.Access.Cut(b)); return b; }

        [Test]
        public void ShallowsAreFilledWhereABridgeIsNoHelp([Values(1, 0, -1)] int deep)
        {
            var b = Islet(deep); Assert.IsNull(town.Access.To(b), "a bridge, as before"); int bridge = 0; var before = town.List.Where(q => town.Reached(q, town.Reach())).ToList();
            town.Access = new Approach(town, land, works, new Stairs(land, town.Lands, town.Stock)) { Toast = (m, bad) => told.Add(m), Bridge = q => bridge }; var heights = (int[])land.Heights.Clone(); var p = town.Access.To(b);
            Assert.IsNotNull(p); Assert.IsTrue(p.Wet); Assert.Greater(p.Stone, 0); CollectionAssert.AreEqual(heights, land.Heights, "only looked at"); Assert.AreSame(b, town.Access.Next(true));
            var c = BuildingCard.Of(b, town); Assert.AreEqual(BuildingCard.Do.Way, c.Acts[0].What); StringAssert.Contains("вода отрезала берег", c.Note);
            bridge = p.Stone + p.Wood; town.Version++; Assert.IsNull(town.Access.To(b), "a bridge that takes no more is better"); bridge++; town.Version++; Assert.IsNotNull(town.Access.To(b));
            int at = land.Idx(b.I, b.J); byte own = land.Region[at]; land.Region[at] = (byte)(own + 1); town.Version++; Assert.IsNull(town.Access.To(b), "no strait between two lands is filled up"); land.Region[at] = own; town.Version++; p = town.Access.To(b);
            int stone = town.Stock.Stone; Assert.IsTrue(town.Access.Make(b)); Assert.AreEqual(stone - p.Stone, town.Stock.Stone); Assert.IsFalse(town.Access.Cut(b)); var reach = town.Reach(); foreach (var q in before) Assert.IsTrue(town.Reached(q, reach), q.T);
        }

        [Test]
        public void NothingIsFilledUpBesideAPier()
        {
            var b = Islet(0); town.Access = new Approach(town, land, works, new Stairs(land, town.Lands, town.Stock)) { Bridge = q => 0 }; Assert.IsNotNull(town.Access.To(b)); b.T = "pier"; town.Version++; Assert.IsTrue(town.Access.Cut(b)); Assert.IsNull(town.Access.To(b), "the pier's own water");
        }
    }
}
