// Step U910: decorations that waited for another season have something to do in the summer that never ends: the cabbage tub, the ski rack on the mountain's snow, the pumpkin bed; and nobody promises winter or spring any more.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class OtherSeasonsTests
    {
        static readonly Regex SEASON = new Regex(@"(^|[^а-яё])(весн|весен|осен|зим(?!ород)|снегир)", RegexOptions.IgnoreCase);

        [Test]
        public void CabbageIsChoppedInTheTroughAndGoesIntoTheTub()
        {
            var rig = new SceneRig(); const int C = 927; rig.land.Obj[C] = CabbageTub.T_CABBAGE; rig.land.ObjVersion++; var s = new CabbageTub(rig.land, rig.lands, rig.sites, rig.folk); rig.Wire(s, 93); int bits = 0; s.Clod = (x, y, z, vx, vy, vz, life, size, col) => bits++;
            Assert.IsTrue(Folk.RestKind(CabbageTub.T_CABBAGE)); Assert.IsTrue(rig.folk.CabFine()); var f = rig.folk.People[0]; f.RestC = C; rig.folk.Resting[C] = 1; rig.folk.Sit(f); Assert.IsTrue(f.Rest && f.Cab); Assert.That(f.Wait, Is.InRange(14.0, 19.0));
            var other = rig.folk.People[1]; other.RestC = C; rig.folk.Resting[C] = 2; rig.folk.Sit(other); Assert.IsFalse(other.Rest, "one at a time");
            double t = 20, cut = 0; for (; f.Wait > 0; t += .05) { f.Wait -= .05; rig.folk.CabFolk(f, .05, t); s.Update(.05, t); cut = Math.Max(cut, s.Get(C).Cut); if (f.Wait > 1.6) { Assert.AreEqual(0, s.Get(C).Fill); Assert.AreEqual(1, s.Knife.N); } }
            Assert.That(s.Chops, Is.InRange(30, 46)); Assert.AreEqual(1, cut); Assert.AreEqual(s.Chops * 3, bits); Assert.AreEqual(1, s.Made); Assert.That(s.Get(C).Fill, Is.InRange(.42, .45)); Assert.AreEqual(0, s.Get(C).Cut); Assert.AreEqual(1, rig.says);
            rig.folk.EndRest(f); Assert.IsFalse(f.Cab); s.Update(.05, t); Assert.AreEqual(3, s.Head.N); Assert.AreEqual(1, s.In.N); Assert.AreEqual(0, s.Knife.N); for (int k = 0; k < 6000; k++) s.Update(.05, t); Assert.AreEqual(0, s.Get(C).Fill, "eaten in the end"); Assert.AreEqual(0, s.In.N);
        }

        static void Island(out LandShape land, out Lands lands, out Construction town, out Folk folk)
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text); land = LandShape.FromWorld(w); lands = Lands.FromWorld(w, land); for (int k = 0; k < lands.Open.Length; k++) lands.Open[k] = true; lands.Found = lands.FoundC = lands.FoundD = true;
            var works = new Earthworks(land, lands, new LandSurface(land)); town = new Construction(land, lands, works); foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings448").bytes)) if (b.I >= 0) town.AddStart(b.Type, b.I, b.J, b.Ruin);
            town.IndexBuildings(); folk = new Folk(land, lands, town.Hall.I, town.Hall.J, 74, works.Stock) { Sites = town, Zones = true, Shifts = true, Climbs = true }; town.Folk = folk; folk.Spawn(3);
        }

        [Test]
        public void SkisAreForTheSnowOnTheMountain()
        {
            Island(out var land, out var lands, out var town, out var folk); var decor = new Decor(JsonUtility.FromJson<DecorSet>(Resources.Load<TextAsset>("TerraMir/decor").text), land, lands, town); int far = 0, snow = 0;
            for (int c = 0; c < land.N; c++) if (decor.Spot(c, 11) == "") { bool here = decor.Spot(c, SkiRack.T_SKIS) == ""; Assert.AreEqual(SkiRack.Snowy(land, c), here); if (here) snow++; else { far++; Assert.AreEqual(SkiRack.WHY, decor.Spot(c, SkiRack.T_SKIS)); } }
            Assert.Greater(far, 1000); Assert.Greater(snow, 12, "room for a rack on the mountain");
        }

        [Test]
        public void ASkierGoesOutAndComesBackAndTheTracksFade()
        {
            Island(out var land, out var lands, out var town, out var folk); var s = new SkiRack(land, lands, town, folk) { Eve = () => .1, WetK = () => 0 }; var dice = new System.Random(5); s.Rand = dice.NextDouble; int fine = 0, places = 0;
            for (int c = 0; c < land.N; c++) if (land.Obj[c] == 0 && land.Rock[c] == 0 && SkiRack.Snowy(land, c)) { places++; if (folk.SkiFine(c)) fine++; } Assert.Greater(fine, 12, "of " + places); Assert.IsFalse(folk.SkiFine(folk.CellOf(folk.People[0])), "no snow in the village");
            int rack = Enumerable.Range(0, land.N).First(c => land.Obj[c] == 0 && land.Rock[c] == 0 && folk.SkiFine(c)); land.Obj[rack] = SkiRack.T_SKIS; land.ObjVersion++; s.Eve = () => .7; Assert.IsFalse(folk.SkiFine(rack), "not at night"); s.Eve = () => .1; s.WetK = () => .5; Assert.IsFalse(folk.SkiFine(rack), "nor in the rain"); s.WetK = () => 0;
            var f = folk.People[0]; f.RestC = rack; folk.Resting[rack] = 1; folk.Sit(f); Assert.IsTrue(f.Rest && f.Ski != null); Assert.That(f.Wait, Is.InRange(20.0, 28.0)); double x0 = rack % land.W + .5, z0 = rack / land.W + .5, away = 0, t = 0; int h = land.Heights[rack];
            for (; f.Wait > 0 && t < 60; t += .05) { f.Wait -= .05; folk.SkiFolk(f, .05, t); s.Update(.05, t); away = Math.Max(away, TerraMath.JsHypot(f.X - x0, f.Z - z0)); int c = folk.CellOf(f); Assert.AreEqual(h, land.Heights[c]); Assert.IsTrue(SkiRack.Snowy(land, c)); Assert.AreEqual(2, s.Red.N + s.Blue.N); Assert.AreEqual(2, s.Pole.N); }
            Assert.That(t, Is.InRange(20, 36)); Assert.That(away, Is.InRange(SkiRack.LEAST - .3, SkiRack.LONG)); Assert.Less(TerraMath.JsHypot(f.X - x0, f.Z - z0), .5, "back at the rack"); Assert.AreEqual(0, f.Ski.D); Assert.Greater(s.Tracks.Count, 20); Assert.AreEqual(s.Tracks.Count, s.Trail.N);
            folk.EndRest(f); Assert.IsNull(f.Ski); for (int k = 0; k < 1500; k++) s.Update(.05, t); Assert.AreEqual(0, s.Tracks.Count); Assert.AreEqual(0, s.Red.N + s.Blue.N + s.Pole.N);
        }

        [Test]
        public void SomebodyFreeWalksToTheSnowHoweverFar()
        {
            Island(out var land, out var lands, out var town, out var folk); var s = new SkiRack(land, lands, town, folk) { Eve = () => .1, WetK = () => 0 }; var f = folk.People[0]; Assert.IsFalse(folk.SkiWish(), "no rack"); Assert.IsFalse(folk.SeekSki(f));
            var snow = Enumerable.Range(0, land.N).Where(c => land.Obj[c] == 0 && land.Rock[c] == 0 && folk.SkiFine(c)).ToList(); int rack = -1, from = -1;
            foreach (int c in snow) { from = Enumerable.Range(0, land.N).FirstOrDefault(q => land.Obj[q] == 0 && land.Bld[q] == 0 && Math.Abs(q % land.W - c % land.W) > 10 && folk.Walkable(q) && folk.Reaches(q, c) && folk.PathTo(q, c, 80) != null); if (from > 0) { rack = c; break; } }
            Assert.GreaterOrEqual(rack, 0, "some snow one can walk to from farther than a rest is looked for"); land.Obj[rack] = SkiRack.T_SKIS; land.ObjVersion++; f.X = from % land.W + .5; f.Z = from / land.W + .5; f.State = "idle"; f.Path = null;
            Assert.IsTrue(folk.SeekSki(f)); Assert.AreEqual(rack, f.RestC); Assert.AreEqual("walk", f.State); Assert.AreEqual(1, folk.Resting[rack]); Assert.That(folk.SkiRoom(rack), Is.InRange(1, 2)); folk.Resting[rack] = folk.SkiRoom(rack); var late = folk.People[1]; late.X = from % land.W + .5; late.Z = from / land.W + .5; Assert.IsFalse(folk.SeekSki(late), "no line left for another"); s.Rand = () => .01; Assert.IsTrue(folk.SkiWish()); s.Rand = () => .5; Assert.IsFalse(folk.SkiWish()); s.Eve = () => .8; s.Rand = () => .01; Assert.IsFalse(folk.SkiWish(), "not in the evening");
        }

        [Test]
        public void PumpkinsGrowTurnOrangeAndArePicked()
        {
            for (int k = 0; k < PumpkinPatch.SPOTS.Length; k++)
            {
                double last = 0; bool was = false; for (double r = 0; r < PumpkinPatch.PICKED; r += .005) { double g = PumpkinPatch.Large(r, k, out bool ripe); Assert.GreaterOrEqual(g, last - 1e-9); if (was) Assert.IsTrue(ripe); if (ripe) Assert.AreEqual(1, g, 1e-6, "orange only when it is large"); last = g; was = ripe; }
                Assert.IsTrue(was); Assert.AreEqual(0, PumpkinPatch.Large(0, k, out _)); Assert.AreEqual(0, PumpkinPatch.Large(.97, k, out _));
            }
            Assert.AreEqual(PumpkinPatch.At(40, 100), PumpkinPatch.At(40, 100 + PumpkinPatch.ROUND), 1e-9); Assert.Greater(Math.Abs(PumpkinPatch.At(40, 100) - PumpkinPatch.At(41, 100)), .2, "beds side by side differ");
            var rig = new SceneRig(); int[] beds = { 927, 928, 929 }; foreach (int c in beds) rig.land.Obj[c] = PumpkinPatch.T_PUMPKINS; rig.land.ObjVersion++; var s = new PumpkinPatch(rig.land, rig.lands, rig.sites, rig.folk); int green = 0, orange = 0, none = 0; for (double t = 0; t < PumpkinPatch.ROUND; t += 20) { s.Update(.05, t); Assert.LessOrEqual(s.Green.N + s.Orange.N, 15); green += s.Green.N; orange += s.Orange.N; if (s.Green.N + s.Orange.N < 15) none++; } Assert.Greater(green, 100); Assert.Greater(orange, 60); Assert.Greater(none, 5);
        }

        [Test]
        public void NoDecorationPromisesAnotherSeason()
        {
            var set = JsonUtility.FromJson<DecorSet>(Resources.Load<TextAsset>("TerraMir/decor").text); Island(out var land, out var lands, out var town, out _); var page = set.kinds.ToDictionary(d => d.k, d => d.desc); var decor = new Decor(set, land, lands, town);
            foreach (var o in SummerWords.OF) { Assert.IsTrue(page.ContainsKey(o.Key), o.Key); Assert.AreNotEqual(page[o.Key], o.Value); Assert.That(o.Value, Does.EndWith(".")); Assert.LessOrEqual(o.Value.Length, page[o.Key].Length + 14, "as long as its card has room for: " + o.Key); }
            foreach (var d in decor.Kinds.Values) { Assert.IsFalse(SEASON.IsMatch(d.desc), d.k + ": " + d.desc); Assert.AreSame(d, decor.ByT[d.t]); } Assert.IsTrue(set.kinds.Any(d => SEASON.IsMatch(d.desc)), "the page's own stay");
            foreach (var x in JsonUtility.FromJson<ChronicleTexts>(Resources.Load<TextAsset>("TerraMir/chronicle").text).t) Assert.IsFalse(SEASON.IsMatch(x), x);
        }

        [Test]
        public void TheThingsAreThere()
        {
            foreach (string name in Larder.MADE.Concat(Larder.FILLS))
            {
                Assert.IsTrue(Herds.Is(name), name); var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); Assert.IsTrue(Herds.Shape(name, pos, nor, col, tri)); Assert.LessOrEqual(tri.Count / 3, 7000, name); Assert.IsTrue(pos.All(v => !double.IsNaN(v))); Assert.IsTrue(nor.All(v => !double.IsNaN(v))); Assert.IsTrue(tri.All(q => q >= 0 && q * 3 < pos.Count));
                if (Larder.FILLS.Contains(name)) for (int k = 0; k < pos.Count; k += 3) if (pos[k + 1] < .16) Assert.Less(TerraMath.JsHypot(pos[k], pos[k + 2]), .092, name + " fits the basket");
            }
        }
    }
}
