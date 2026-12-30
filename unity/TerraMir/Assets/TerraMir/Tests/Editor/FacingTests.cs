// Checks which way a decoration stands that nobody has turned (step U1176, Core/Decor.Quarter).
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class FacingTests
    {
        LandShape land;
        static readonly int[] DI = { 0, 1, 0, -1 }, DJ = { 1, 0, -1, 0 };
        const int CART = 75, BENCH = 12;

        [SetUp]
        public void World() { land = LandShape.FromWorld(JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text)); land.ArtRevision = 455; }

        // a dry flat place of 3 by 3 round each of forty cells
        int Flat(int k) { int i = 5 + k % 8 * 4, j = 40 + k / 8 * 4; for (int y = -1; y <= 1; y++) for (int x = -1; x <= 1; x++) { int c = land.Idx(i + x, j + y); land.Heights[c] = 3; land.BridgeAt[c] = 0; land.Obj[c] = 0; land.Turned[c] = 0; } return land.Idx(i, j); }
        int Beside(int c, int way) => c + DI[way % 4] + DJ[way % 4] * land.W;
        int Way(int c) => (int)land.DecorTurn(c) % 4;

        [Test]
        public void OnDryGroundItIsAsThePageHasIt()
        {
            for (int k = 0; k < 40; k++) { int c = Flat(k); land.Obj[c] = CART; Assert.AreEqual(Decor.QuarterTurns(c % land.W, c / land.W), land.DecorTurn(c)); }
        }

        [Test]
        public void NobodyIsServedInTheSea([Values(0, 1, 2, 3)] int sea)
        {
            for (int k = 0; k < 40; k++)
            {
                int c = Flat(k); land.Obj[c] = CART; land.Heights[Beside(c, sea)] = 1; int way = Way(c); Assert.AreNotEqual(sea, way, "the buyers"); Assert.AreNotEqual((sea + 2) % 4, way, "the seller");
                land.BridgeAt[Beside(c, sea)] = 1; Assert.AreEqual((int)Decor.QuarterTurns(c % land.W, c / land.W) % 4, Way(c), "one may stand on a bridge"); land.BridgeAt[Beside(c, sea)] = 0;
                land.ArtRevision = 0; Assert.AreEqual(Decor.QuarterTurns(c % land.W, c / land.W), land.DecorTurn(c), "on the page it is chance"); land.ArtRevision = 455;
                land.Turned[c] = (byte)(sea + 1); Assert.AreEqual(sea, Way(c), "whoever turns it has their way"); land.Turned[c] = 0;
            }
        }

        [Test]
        public void ABenchAtTheShoreLooksOutToSea([Values(0, 1, 2, 3)] int sea)
        {
            for (int k = 0; k < 40; k++) { int c = Flat(k); land.Obj[c] = BENCH; land.Heights[Beside(c, sea)] = 0; Assert.AreEqual(sea, Way(c)); }
        }

        [Test]
        public void NothingLooksAtAWallOfEarth()
        {
            for (int k = 0; k < 40; k++) { int c = Flat(k); land.Obj[c] = CART; int way = Way(c); land.Heights[Beside(c, way)] = 5; Assert.AreNotEqual(way, Way(c)); land.Heights[Beside(c, way)] = 4; Assert.AreEqual(way, Way(c), "one step is no wall"); }
        }

        [Test]
        public void OnACellWithWaterAllRoundItStaysAsItIs()
        {
            int c = Flat(3); land.Obj[c] = CART; int way = Way(c); for (int k = 0; k < 4; k++) land.Heights[Beside(c, k)] = 0; Assert.AreEqual(way, Way(c));
        }

        // residents in cells of the shore whose middle is dry and whose side is not
        [Test]
        public void NobodyStandsInTheSurf()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text); var lands = Lands.FromWorld(w, land); var works = new Earthworks(land, lands, new LandSurface(land)); var town = new Construction(land, lands, works);
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings448").bytes)) if (b.I >= 0) town.AddStart(b.Type, b.I, b.J, b.Ruin); town.IndexBuildings();
            var folk = new Folk(land, lands, town.Hall.I, town.Hall.J, 74, works.Stock) { Sites = town, Zones = true, Shifts = true }; town.Folk = folk; folk.Spawn(12);
            var shore = new List<(int c, double x, double z)>(); var reach = town.Reach();
            for (int c = 0; c < land.N && shore.Count < 6; c++)
            {
                if (reach[c] == 0 || land.Obj[c] != 0 || land.Drowned(c)) continue; double x = c % land.W + .5, z = c / land.W + .5;
                foreach (var (ox, oz) in new[] { (.17, 0.0), (-.17, 0.0), (0.0, .17), (0.0, -.17) }) if (land.Drowned(x + ox, z + oz)) { shore.Add((c, ox, oz)); break; }
            }
            Assert.AreEqual(6, shore.Count); int n = 0; foreach (var (c, ox, oz) in shore) for (int two = 0; two < 2; two++)
            {
                var f = folk.People[n++]; f.OX = ox; f.OZ = oz; folk.Foothold(f, c, out f.X, out f.Z); Assert.IsFalse(land.Drowned(f.X, f.Z)); Assert.AreEqual(c, folk.CellOf(f)); f.State = "idle"; f.JobKind = null; f.Role = null; f.Path = null; f.Wait = 30;
            }
            bool many = Folk.Many; Folk.Many = true; try {
            for (double t = 0; t < 20; t += .1) { folk.Update(.1, t); foreach (var f in folk.People.Take(12)) if (f.State == "idle" && land.Drowned(f.X, f.Z)) Assert.Fail($"pushed into the sea at {f.X:0.00} {f.Z:0.00}"); }
            Assert.Greater(TerraMath.JsHypot(folk.People[0].X - folk.People[1].X, folk.People[0].Z - folk.People[1].Z), .05, "they still make room"); } finally { Folk.Many = many; }
        }
    }
}
