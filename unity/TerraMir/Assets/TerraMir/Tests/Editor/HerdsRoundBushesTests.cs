// Horses, wisents, moose and cranes of the campaign go round the bushes (step U867).
using System;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class HerdsRoundBushesTests
    {
        LandShape land; Lands lands; Construction town; Folk folk;

        [SetUp]
        public void World()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text); land = LandShape.FromWorld(w); lands = Lands.FromWorld(w, land); var works = new Earthworks(land, lands, new LandSurface(land)); town = new Construction(land, lands, works); for (int k = 0; k < lands.Open.Length; k++) lands.Open[k] = true; lands.Found = lands.FoundC = lands.FoundD = true;
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings448").bytes)) if (b.I >= 0) town.AddStart(b.Type, b.I, b.J, b.Ruin); town.IndexBuildings(); folk = town.Folk = new Folk(land, lands, town.Hall.I, town.Hall.J, 74, works.Stock) { Sites = town };
        }

        // the cells the animals stood on in ten minutes: how many frames there were animals, and how many of them on a bush
        (int seen, int onBush) Watch(WildScene s, double x, double z, Func<double[][]> where)
        {
            s.Eve = () => .1; s.CamX = () => x; s.CamZ = () => z; s.CamDist = () => 30; int seen = 0, on = 0;
            for (int q = 0; q < 12000; q++) { s.Update(.05, q * .05); foreach (var p in where()) { seen++; int o = land.Obj[land.Idx((int)Math.Floor(p[0]), (int)Math.Floor(p[1]))]; if (o == Flora.T_BUSH || o == Flora.T_BUSH_EMPTY) on++; } }
            return (seen, on);
        }

        [Test]
        public void TheWisents()
        {
            var s = new BisonHerd(land, lands, town, folk); var r = Watch(s, 35, 53.2, () => s.Herd.ConvertAll(m => new[] { m.X, m.Z }).ToArray()); Assert.Greater(r.seen, 30000, "the herd grazes"); Assert.AreEqual(0, r.onBush);
        }

        [Test]
        public void TheHorses()
        {
            var s = new HorseHerd(land, lands, town, folk); var r = Watch(s, 22, 33.6, () => s.Herd.ConvertAll(m => new[] { m.X, m.Z }).ToArray()); Assert.Greater(r.seen, 20000, "the herd grazes"); Assert.AreEqual(0, r.onBush);
        }
    }
}
