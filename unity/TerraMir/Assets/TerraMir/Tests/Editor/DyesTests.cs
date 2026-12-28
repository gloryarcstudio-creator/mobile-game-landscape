// The player paints a decoration (step U867): what of a model takes the colour, and that the colour stays with it when it is moved, saved and put down once more; a fence is painted as long as it is.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class DyesTests
    {
        LandShape land; Lands lands; Earthworks works; Construction town; Folk folk; Decor decor; List<int> free;

        [SetUp]
        public void World()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text); land = LandShape.FromWorld(w); lands = Lands.FromWorld(w, land); works = new Earthworks(land, lands, new LandSurface(land)); town = new Construction(land, lands, works);
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings448").bytes)) if (b.I >= 0) town.AddStart(b.Type, b.I, b.J, b.Ruin); town.IndexBuildings(); folk = town.Folk = new Folk(land, lands, town.Hall.I, town.Hall.J, 74, works.Stock) { Sites = town }; folk.Spawn(5);
            decor = new Decor(JsonUtility.FromJson<DecorSet>(Resources.Load<TextAsset>("TerraMir/decor").text), land, lands, town); decor.Unseat = folk.Unseat; folk.ShoreRot = decor.WaterRot; var s = town.Stock; s.Wood = s.Planks = s.Stone = 500;
            free = Enumerable.Range(0, land.N).Where(c => decor.Spot(c, 10) == "").ToList(); Assert.Greater(free.Count, 40);
        }
        static float Srgb(float c) => (float)(c <= .0031308 ? c * 12.92 : 1.055 * Math.Pow(c, 1 / 2.4) - .055);

        [Test]
        public void EveryKindHasSomethingToPaint()
        {
            var models = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/decormesh").bytes).Concat(BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/raremesh").bytes)).ToDictionary(b => b.Type, b => b); Assert.AreEqual(20, Dyes.KINDS.Count, "as «Что нового» says");
            foreach (var kv in Dyes.KINDS)
            {
                Assert.IsTrue(decor.ByT.ContainsKey(kv.Key)); string name = decor.ByT[kv.Key].name; var m = models["dec_" + kv.Key]; if (kv.Key == 85) { var c = new List<double>(); Ornaments.Strip(m.Type, m.Pos, m.Col, new List<int>(), new List<double>(), new List<double>(), c, new List<int>()); m = new BuildingMesh { Type = m.Type, Col = c.Select(v => (float)v).ToArray() }; }      // step U1038: its curtain is no longer the page's
                int n = m.Col.Length / 3, goes = 0; double near = 1e9;
                for (int k = 0; k < n; k++)
                {
                    float r = Srgb(m.Col[k * 3]), g = Srgb(m.Col[k * 3 + 1]), b = Srgb(m.Col[k * 3 + 2]), x = r, y = g, z = b; int was = (int)Math.Round(r * 255) << 16 | (int)Math.Round(g * 255) << 8 | (int)Math.Round(b * 255);
                    if (!Dyes.New(kv.Key, 4, ref x, ref y, ref z)) { Assert.AreEqual((r, g, b), (x, y, z)); continue; } goes++; foreach (float q in new[] { x, y, z }) Assert.IsTrue(q >= 0 && q <= 1, name); near = Math.Min(near, Paintwork.Apart(was, kv.Value.Own)); Assert.Greater(x, Math.Max(y, z), name + ": red now");
                }
                Assert.Greater(goes, n * .01, name); if (kv.Key != 12 && kv.Key != Dyes.FENCE) Assert.Less(goes, n * .95, name + ": the rest keeps its colour"); Assert.Less(near, 90, name + ": the colour it came with is on it");
                var all = Dyes.Choice(kv.Key); Assert.AreEqual(kv.Value.Own, all[0]); Assert.GreaterOrEqual(all.Length, 9, name);
            }
            Assert.IsFalse(Dyes.Can(11)); Assert.IsNull(Dyes.Choice(11)); for (int t = Statues.FIRST; t < Statues.FIRST + Statues.LIST.Length; t++) Assert.IsFalse(Dyes.Can(t), "a statue stays as it was carved");
        }

        [Test]
        public void TheShadesGoAlong()
        {
            int own = Dyes.KINDS[12].Own, c = Dyes.COLOURS[6]; float r = (own >> 16) / 255f, g = (own >> 8 & 255) / 255f, b = (own & 255) / 255f; Assert.IsTrue(Dyes.New(12, 7, ref r, ref g, ref b)); Assert.AreEqual(c >> 16, r * 255, 1); Assert.AreEqual(c >> 8 & 255, g * 255, 1); Assert.AreEqual(c & 255, b * 255, 1);
            r = (own >> 16) / 510f; g = (own >> 8 & 255) / 510f; b = (own & 255) / 510f; Assert.IsTrue(Dyes.New(12, 7, ref r, ref g, ref b)); Assert.AreEqual((c >> 16) / 2.0, r * 255, 1, "half as light");
            r = g = b = .5f; Assert.IsFalse(Dyes.New(12, 7, ref r, ref g, ref b), "stone has no hue"); r = g = b = 0; Assert.IsFalse(Dyes.New(12, 7, ref r, ref g, ref b)); r = .7f; g = .5f; b = .3f; Assert.IsFalse(Dyes.New(12, 0, ref r, ref g, ref b)); Assert.IsFalse(Dyes.New(12, 99, ref r, ref g, ref b), "a colour of a later version"); Assert.IsFalse(Dyes.New(11, 3, ref r, ref g, ref b));
        }

        [Test]
        public void TheColourStaysWithIt()
        {
            int a = free[0], b = free[20], plain = free[30]; Assert.IsTrue(decor.Place(a, "bench")); Assert.IsTrue(decor.Place(plain, "bench")); Assert.AreEqual(0, land.Dye[a]); int v = land.ObjVersion; Assert.IsTrue(Dyes.Paint(land, a, 5)); Assert.Greater(land.ObjVersion, v, "it is drawn again"); Assert.IsFalse(Dyes.Paint(land, a, 5)); Assert.IsFalse(Dyes.Paint(land, a, 99)); Assert.IsFalse(Dyes.Paint(land, free[31], 3), "nothing there");
            Assert.IsTrue(decor.Lift(a)); decor.Hover(b); Assert.IsTrue(decor.Drop(true)); Assert.AreEqual((0, 5), ((int)land.Dye[a], (int)land.Dye[b])); Assert.IsTrue(decor.Lift(b)); decor.Hover(b); decor.Drop(true); Assert.AreEqual(5, land.Dye[b], "put back where it was");
            var s = JsonUtility.FromJson<SaveData>(JsonUtility.ToJson(SaveGame.Capture(land, lands, works, town, folk))); CollectionAssert.AreEqual(new[] { b * 16 + 5 }, s.dy); Array.Clear(land.Dye, 0, land.N); land.Dye[plain] = 3;
            Assert.IsTrue(SaveGame.Apply(s, land, lands, works, town, folk)); Assert.AreEqual((5, 0), ((int)land.Dye[b], (int)land.Dye[plain])); s.dy = new[] { -5, land.N * 16 + 1, free[35] * 16 + 4 }; Assert.IsTrue(SaveGame.Apply(s, land, lands, works, town, folk), "a save gone bad"); Assert.IsTrue(land.Dye.All(q => q == 0)); s.dy = null; Assert.IsTrue(SaveGame.Apply(s, land, lands, works, town, folk), "an older one");
            Dyes.Paint(land, b, 5); Assert.IsTrue(decor.Remove(b)); Assert.AreEqual(0, land.Dye[b]); decor.Dye = 7; decor.WayOf = "bench"; Assert.IsTrue(decor.Place(b, "bench")); Assert.IsTrue(decor.Place(a, "well")); Assert.AreEqual((7, 0), ((int)land.Dye[b], (int)land.Dye[a]), "«Поставить ещё»");
        }

        [Test]
        public void AFenceIsPaintedAllAlong()
        {
            int c = free.First(q => Enumerable.Range(0, 5).All(k => decor.Spot(q + k, Dyes.FENCE) == "")); foreach (int k in new[] { 0, 1, 2, 4 }) Assert.IsTrue(decor.Place(c + k, "fence")); Assert.IsTrue(Dyes.Paint(land, c + 1, 1));
            CollectionAssert.AreEqual(new byte[] { 1, 1, 1, 0, 0 }, Enumerable.Range(0, 5).Select(k => land.Dye[c + k])); Assert.IsTrue(decor.Place(c + 3, "fence")); Assert.AreEqual(1, land.Dye[c + 3], "like the one beside it"); Assert.IsTrue(Dyes.Paint(land, c + 4, 2)); Assert.IsTrue(Enumerable.Range(0, 5).All(k => land.Dye[c + k] == 2));
        }

        [Test]
        public void TheCardOffersIt()
        {
            bool Offers(string key) { int c = free.First(q => decor.Spot(q, decor.Kinds[key].t) == ""); Assert.IsTrue(decor.Place(c, key)); bool on = PlaceCard.Of(c, land, folk, decor, town).Acts.Any(q => q.What == PlaceCard.Do.Dye); decor.Remove(c); return on; } Assert.IsTrue(Offers("bench")); Assert.IsTrue(Offers("fence")); Assert.IsFalse(Offers("well"));
        }
    }
}
