// Houses and workshops painted (step U856): what of a model is wall and roof, on the island's own houses themselves (village455.bytes); and that the paint stays with the building.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class PaintworkTests
    {
        sealed class Model { public float[] Rgb; public int[] Tri; public Paintwork.Stuff[] Stuff; public double[] Area; public int[] Cell; public Paintwork.Plan Plan => Paintwork.Of(Rgb, Tri, Stuff, Area, true); public int Colour(int k) => (int)(Rgb[k * 3] * 255 + .5f) << 16 | (int)(Rgb[k * 3 + 1] * 255 + .5f) << 8 | (int)(Rgb[k * 3 + 2] * 255 + .5f); }
        static Dictionary<string, Model> models;
        static Dictionary<string, Model> Models()
        {
            if (models != null) return models; models = new Dictionary<string, Model>(); using var rd = new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("TerraMir/village455").bytes));
            bool indexed = Encoding.ASCII.GetString(rd.ReadBytes(4)) == "V451"; int all = rd.ReadInt32();
            for (int k = 0; k < all; k++)
            {
                string key = Encoding.UTF8.GetString(rd.ReadBytes(rd.ReadInt32())); int n = rd.ReadInt32(), m = indexed ? rd.ReadInt32() : n; var v = new float[n][]; for (int j = 0; j < n; j++) { v[j] = new float[11]; for (int q = 0; q < 11; q++) v[j][q] = rd.ReadSingle(); }
                var o = new Model { Rgb = v.SelectMany(p => p.Skip(8)).ToArray(), Tri = new int[m], Stuff = new Paintwork.Stuff[m / 3], Area = new double[m / 3], Cell = new int[n] }; for (int j = 0; j < m; j++) o.Tri[j] = indexed ? rd.ReadUInt16() : j; for (int j = 0; j < n; j++) o.Cell[j] = -1;
                for (int t = 0; t < m / 3; t++)
                {
                    float[] a = v[o.Tri[t * 3]], b = v[o.Tri[t * 3 + 1]], c = v[o.Tri[t * 3 + 2]]; double x = (b[1] - a[1]) * (c[2] - a[2]) - (b[2] - a[2]) * (c[1] - a[1]), y = (b[2] - a[2]) * (c[0] - a[0]) - (b[0] - a[0]) * (c[2] - a[2]), z = (b[0] - a[0]) * (c[1] - a[1]) - (b[1] - a[1]) * (c[0] - a[0]);
                    o.Area[t] = System.Math.Sqrt(x * x + y * y + z * z) / 2; int col = (int)((a[6] + b[6] + c[6]) / 3 * 8), row = (int)((1 - (a[7] + b[7] + c[7]) / 3) * 4); o.Stuff[t] = Paintwork.Tile(col, row); for (int q = 0; q < 3; q++) o.Cell[o.Tri[t * 3 + q]] = row * 8 + col;
                }
                models[key] = o;
            }
            return models;
        }
        static readonly string[] OTHERS = { "bld_lumber", "bld_lumber2", "bld_gather", "bld_gather2", "bld_store", "bld_store2", "bld_fisher", "bld_fisher2", "bld_portbank", "bld_teahouse", "bld_teahouse2", "palm_small", "palm_large", "pass_small", "pass_large", "snow_small", "snow_large" };
        static IEnumerable<string> Kinds() => Models().Keys.Where(k => k.StartsWith("bld_house")).Concat(OTHERS);

        [Test]
        public void EveryHouseHasWallsAndARoof()
        {
            Assert.AreEqual(24, Models().Keys.Count(k => k.StartsWith("bld_house"))); foreach (string key in Kinds())
            {
                var m = Models()[key]; var p = m.Plan; Assert.GreaterOrEqual(p.Wall, 0, key); Assert.GreaterOrEqual(p.Roof, 0, key); Assert.AreNotEqual(p.Wall, p.Roof, key); Assert.AreEqual(key.StartsWith("bld_house") && key.EndsWith("_v2"), p.Trim, key + ": a flat roof");
                Assert.Greater(p.Corners(1), 20, key); Assert.Greater(p.Corners(2), 16, key);
            }
        }

        [Test]
        public void TheRestKeepsItsColour()
        {
            foreach (string key in Kinds())
            {
                var m = Models()[key]; var p = m.Plan; int glass = 0; for (int k = 0; k < m.Cell.Length; k++)
                {
                    bool goes = Paintwork.New(p, k, 1, 1, out float r, out float g, out float b); if (m.Colour(k) == p.Wall && m.Cell[k] == 0 || m.Colour(k) == p.Roof && m.Cell[k] == 6) Assert.IsTrue(goes, key);
                    if (m.Cell[k] == 1 || Evening.Glass(m.Rgb[k * 3], m.Rgb[k * 3 + 1], m.Rgb[k * 3 + 2])) { glass++; Assert.IsFalse(goes, key + ": the planks of the floor and the windows"); } if (m.Colour(k) == 0xb37a4e || m.Colour(k) == 0xfff2cf) Assert.IsFalse(goes, key + ": posts and frames");
                    if (goes) foreach (float q in new[] { r, g, b }) Assert.IsTrue(q >= 0 && q <= 1, key);
                }
                Assert.Greater(glass, 0, key);
            }
        }

        [Test]
        public void TheShadesGoAlong()
        {
            var m = Models()["bld_house_v0"]; var p = m.Plan; Assert.AreEqual((0x16c9be, 0xf45f43), (p.Wall, p.Roof)); int k = Enumerable.Range(0, m.Cell.Length).First(q => m.Colour(q) == 0x0e847d); Assert.IsTrue(Paintwork.New(p, k, 3, 0, out float r, out float g, out float b)); int c = Paintwork.WALLS[2];
            Assert.AreEqual((c >> 16 & 255) * .656, r * 255, 1.5); Assert.AreEqual((c >> 8 & 255) * .656, g * 255, 1.5); Assert.AreEqual((c & 255) * .656, b * 255, 1.5); k = Enumerable.Range(0, m.Cell.Length).First(q => m.Colour(q) == 0xf45f43); Assert.IsFalse(Paintwork.New(p, k, 3, 0, out _, out _, out _), "its roof was not chosen");
            Assert.IsFalse(Paintwork.New(p, k, 3, 99, out _, out _, out _), "a colour of a later version");
        }

        [Test]
        public void AWorkshopOfOneShade()
        {
            // two boarded walls, a tiled roof, a plank of nearly the wall's colour; without shades only the very colour goes
            var rgb = new List<float>(); void Face(int c) { for (int k = 0; k < 3; k++) { rgb.Add((c >> 16 & 255) / 255f); rgb.Add((c >> 8 & 255) / 255f); rgb.Add((c & 255) / 255f); } } Face(0xa07a55); Face(0x7a5137); Face(0x50392a); Face(0xa07a55); Face(0x503d2b);
            var p = Paintwork.Of(rgb, Enumerable.Range(0, 15).ToArray(), new[] { Paintwork.Faced(Cladding.BOARDS), Paintwork.Faced(Cladding.TILES), Paintwork.Faced(Cladding.BOARDS), Paintwork.Faced(Cladding.NONE), Paintwork.Faced(Cladding.NONE) }, new double[] { 4, 3, 1, .1, 1 }, false);
            Assert.AreEqual((0xa07a55, 0x7a5137, false), (p.Wall, p.Roof, p.Trim)); Assert.AreEqual((6, 3), (p.Corners(1), p.Corners(2)));
        }

        [Test]
        public void WhatCanBePainted()
        {
            foreach (string t in new[] { "house", "lumber", "sawmill", "bakery", "museum" }) { Assert.IsTrue(Paintwork.Can(new Building { T = t, Done = true }), t); Assert.IsFalse(Paintwork.Can(new Building { T = t, Prog = .5 }), t); }
            foreach (string t in new[] { "hall", "pier", "farm", "quarry", "market", "tower", "songcourt" }) Assert.IsFalse(Paintwork.Can(new Building { T = t, Done = true }), t); Assert.IsFalse(Paintwork.Can(null)); Assert.IsFalse(Paintwork.Can(new Building { T = "house", Ruin = true }));
        }

        [Test]
        public void TheColoursToChooseFrom()
        {
            foreach (var all in new[] { Paintwork.WALLS, Paintwork.ROOFS }) for (int a = 0; a < all.Length; a++) for (int b = 0; b < a; b++) Assert.Greater(Paintwork.Apart(all[a], all[b]), 60, a + " and " + b);
            Assert.IsNull(Paintwork.Choice(-1, Paintwork.WALLS)); foreach (string key in Kinds()) { var p = Models()[key].Plan; foreach (var (own, all) in new[] { (p.Wall, Paintwork.WALLS), (p.Roof, Paintwork.ROOFS) }) { var c = Paintwork.Choice(own, all); Assert.AreEqual(own, c[0], key); Assert.IsTrue(c.Length >= all.Length - 1 && c.Length <= all.Length + 1, key); CollectionAssert.AllItemsAreUnique(c); } }
        }

        [Test]
        public void ByChance()
        {
            var luck = new System.Random(5); var b = new Building { T = "house", Done = true }; foreach (string key in new[] { "bld_house_v0", "bld_house_v2", "palm_small" }) for (int n = 0; n < 60; n++)
            {
                int wall = b.Wall, roof = b.Roof; Paintwork.Chance(Models()[key].Plan, b, luck); Assert.IsTrue(b.Wall != wall && b.Roof != roof, "always another"); Assert.IsTrue(Paintwork.Painted(b)); Assert.Greater(Paintwork.Apart(Paintwork.WALLS[b.Wall - 1], Paintwork.ROOFS[b.Roof - 1]), 150);
            }
        }

        [Test]
        public void ItStaysWithTheHouse()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text); var land = LandShape.FromWorld(w); var lands = Lands.FromWorld(w, land); var works = new Earthworks(land, lands, new LandSurface(land)); var town = new Construction(land, lands, works) { NowSeconds = () => 1000000 }; town.Campaign.Stage = 2;
            foreach (var q in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings448").bytes)) if (q.I >= 0) town.AddStart(q.Type, q.I, q.J, q.Ruin); town.IndexBuildings(); var folk = town.Folk = new Folk(land, lands, town.Hall.I, town.Hall.J, 74, works.Stock) { Sites = town }; folk.Spawn(3); town.Stock.Wood = town.Stock.Stone = town.Stock.Planks = 500;
            Assert.IsTrue(town.SuggestSpot("house", out int i, out int j)); var b = town.Place(i, j, "house"); b.Done = true; b.Prog = 1; Assert.AreEqual(1, BuildingCard.Of(b, town).Acts.Count(a => a.What == BuildingCard.Do.Paint)); Assert.AreEqual(0, BuildingCard.Of(town.Hall, town).Acts.Count(a => a.What == BuildingCard.Do.Paint)); b.Wall = 4; b.Roof = 7; b.Gifts = 13; b.Iron = 5; var wheel = new Pottery(); wheel.Begin(0, null); string pot = b.Pot = wheel.Now.Saved;
            var s = JsonUtility.FromJson<SaveData>(JsonUtility.ToJson(SaveGame.Capture(land, lands, works, town, folk))); b.Wall = b.Roof = b.Gifts = b.Iron = 0; b.Pot = null; Assert.IsTrue(SaveGame.Apply(s, land, lands, works, town, folk)); b = town.List.Single(q => q.T == "house"); Assert.AreEqual((4, 7, 13, 5), (b.Wall, b.Roof, b.Gifts, b.Iron)); Assert.AreEqual(pot, b.Pot, "U1235: the player's pot stays");
            var bad = JsonUtility.FromJson<SaveData>(JsonUtility.ToJson(s)); bad.b.Single(q => q.t == "house").wall = -3; Assert.IsTrue(SaveGame.Apply(bad, land, lands, works, town, folk)); Assert.AreEqual(0, town.List.Single(q => q.T == "house").Wall); Assert.IsTrue(SaveGame.Apply(s, land, lands, works, town, folk)); b = town.List.Single(q => q.T == "house");
            Building other = null; for (int r = 3; r < 30 && other == null; r++) for (int x = i - r; x <= i + r && other == null; x++) if (town.MoveCheck(b, x, j + r) == "") other = town.Move(b, x, j + r); Assert.IsNotNull(other); Assert.AreEqual((4, 7, 13, 5), (other.Wall, other.Roof, other.Gifts, other.Iron)); Assert.AreEqual(pot, other.Pot); town.Upgrade(other); Assert.AreEqual((4, 7, 5), (other.Wall, other.Roof, other.Iron));
        }
    }
}
