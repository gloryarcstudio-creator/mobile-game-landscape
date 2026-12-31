// Step U1222 (Core/Homestyle): the rooms of a house as the player likes them.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class HomestyleTests
    {
        static readonly string[] MODELS = { "bld_house_v0", "bld_house_v1", "bld_house_forest_v0", "bld_house_snow_small_v0", "bld_snow_small", "bld_house_stone1_v2" }; static IEnumerable<Homestyle.Part> Parts => Enum.GetValues(typeof(Homestyle.Part)).Cast<Homestyle.Part>();

        // what is drawn: its corners and its colours
        static (List<double> pos, List<double> col, int faces) Drawn(Rooms.Plan p)
        {
            var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); var m = new Sculpt(pos, nor, col, tri); Herds.Roomthings(m, p); for (int side = 0; side < 4; side++) Herds.Roomwall(m, p, side); Assert.IsTrue(pos.Concat(nor).All(q => !double.IsNaN(q)) && col.TrueForAll(q => q >= 0 && q < 4), p.Model); int n = pos.Count / 3; Assert.IsTrue(tri.TrueForAll(q => q >= 0 && q < n));
            for (int k = 0; k < pos.Count; k += 3) { Assert.LessOrEqual(Math.Abs(pos[k]), p.A + Rooms.THICK + .015, p.Model); Assert.LessOrEqual(Math.Abs(pos[k + 2]), p.B + Rooms.THICK + .015, p.Model); } return (pos, col, tri.Count / 3);
        }
        static Rooms.Plan Room(string model, int taste, int furn = 2, int cloth = 2) { var p = Rooms.Sample(model).With(furn, cloth); p.Taste = taste; return p; }

        [Test]
        public void EachPartHasItsOwnDigit()
        {
            int taste = 0; foreach (var part in Parts) taste = Homestyle.With(taste, part, Homestyle.Choices(part)); foreach (var part in Parts) { Assert.AreEqual(Homestyle.Choices(part), Homestyle.Get(taste, part)); Assert.That(Homestyle.Choices(part), Is.InRange(2, 7)); int without = Homestyle.With(taste, part, 0); foreach (var other in Parts) Assert.AreEqual(other == part ? 0 : Homestyle.Choices(other), Homestyle.Get(without, other)); Assert.AreEqual(0, Homestyle.Get(Homestyle.With(taste, part, 99), part)); Assert.AreEqual(0, Homestyle.Get(Homestyle.With(taste, part, -3), part)); }
            Assert.AreEqual(Homestyle.PARTS, Homestyle.NAMES.Length); Assert.AreEqual(Homestyle.PARTS, Parts.Count()); foreach (int odd in new[] { -1, int.MaxValue, 0x3ffff, 123456789 }) foreach (var part in Parts) Assert.That(Homestyle.Get(odd, part), Is.InRange(0, Homestyle.Choices(part)), "an odd number does no harm");
        }

        [Test]
        public void EveryChoiceIsSeenAndNothingElseMoves()
        {
            foreach (string model in MODELS)
            {
                var bare = Room(model, 0); var was = Drawn(bare); foreach (var part in Parts)
                {
                    if (!Homestyle.Has(bare, part)) { var same = Drawn(Room(model, Homestyle.With(0, part, 1))); CollectionAssert.AreEqual(was.col, same.col, model + " has no " + part); continue; }
                    var looks = new HashSet<string>(); for (int k = 1; k <= Homestyle.Choices(part); k++)
                    {
                        var p = Room(model, Homestyle.With(0, part, k)); var now = Drawn(p); if (part == Homestyle.Part.Pattern) Assert.Greater(now.faces, was.faces, model); else CollectionAssert.AreEqual(was.pos, now.pos, model + ": only the colour of " + part); looks.Add(string.Join(",", now.col.Where((_, q) => q % 5 == 0).Select(q => (int)(q * 999)))); Assert.Less(now.faces, 64000, model); if (part != Homestyle.Part.Pattern) Assert.AreEqual(Homestyle.Colours(part)[k - 1], Homestyle.Now(p, part));
                    }
                    Assert.AreEqual(Homestyle.Choices(part), looks.Count, model + ": every " + part + " looks another way");
                }
            }
        }

        [Test]
        public void TheRowsOfColours()
        {
            var luck = new System.Random(3); foreach (string model in MODELS)
            {
                var p = Room(model, 0); foreach (var part in Parts)
                {
                    if (part == Homestyle.Part.Pattern || !Homestyle.Has(p, part)) continue; p.Taste = 0; var row = Homestyle.Row(p, part); Assert.AreEqual(Homestyle.Own(p, part), row[0]); Assert.AreEqual(row.Length, row.Distinct().Count()); Assert.Greater(row.Length, 3); foreach (int c in row) { p.Taste = Homestyle.With(0, part, Homestyle.Pick(p, part, c)); Assert.AreEqual(c, Homestyle.Now(p, part), model + " " + part); }
                }
                var seen = new HashSet<int>(); for (int n = 0; n < 40; n++) { int taste = Homestyle.Chance(p, luck); seen.Add(taste); foreach (var part in Parts) if (!Homestyle.Has(p, part)) Assert.AreEqual(0, Homestyle.Get(taste, part)); } Assert.Greater(seen.Count, 20);
            }
            var log = Rooms.Sample("bld_house_forest_v0"); Assert.IsFalse(Homestyle.Has(log, Homestyle.Part.Panels)); Assert.IsFalse(Homestyle.Has(log, Homestyle.Part.Chairs), "none came yet"); Assert.IsFalse(Homestyle.Has(log, Homestyle.Part.Runner)); Assert.IsTrue(Homestyle.Has(log, Homestyle.Part.Walls)); Assert.IsFalse(Homestyle.Has(null, Homestyle.Part.Walls)); Assert.IsFalse(Homestyle.Has(Rooms.Sample(Rooms.JOINERS), Homestyle.Part.Walls), "only homes");
        }

        // it is the building's own: saved, moved with it, and other rooms do not mind it
        [Test]
        public void TheHouseKeepsIt()
        {
            var rig = new SceneRig(); var town = rig.sites; rig.folk.Sites = town; town.Folk = rig.folk; rig.folk.Stock.Wood = 90; int taste = Homestyle.With(Homestyle.With(0, Homestyle.Part.Walls, 3), Homestyle.Part.Runner, 2); Building b = null;
            for (int c = 0; c < rig.land.N && b == null; c++) if (town.PlaceCheck(c % rig.land.W, c / rig.land.W, "house") == "") b = town.Place(c % rig.land.W, c / rig.land.W, "house"); Assert.NotNull(b); b.Prog = 1; town.Finish(b); Assert.IsTrue(b.Done); Assert.AreEqual(0, b.Taste); b.Taste = taste;
            Assert.AreEqual(taste, Rooms.Furnished(Rooms.Sample(MODELS[0]), town, b).Taste); Assert.AreEqual(0, Rooms.Sample(MODELS[0]).Taste, "another plan"); Building moved = null; for (int c = rig.land.N - 1; c >= 0 && moved == null; c--) if (town.MoveCheck(b, c % rig.land.W, c / rig.land.W) == "") moved = town.Move(b, c % rig.land.W, c / rig.land.W); if (moved != null) { Assert.AreEqual(taste, moved.Taste, "moved with it"); b = moved; }
            var s = JsonUtility.FromJson<SaveData>(JsonUtility.ToJson(SaveGame.Capture(rig.land, rig.lands, new Earthworks(rig.land, rig.lands, new LandSurface(rig.land)), town, rig.folk))); Assert.AreEqual(taste, s.b[town.List.IndexOf(b)].taste);
            var inn = Rooms.Sample(Rooms.JOINERS); int before = Walls(inn, 0), after = Walls(inn, taste); Assert.AreEqual(before, after);
        }
        static int Walls(Rooms.Plan p, int taste) { var q = p.With(0, 0); q.Taste = taste; var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); Herds.Roomwall(new Sculpt(pos, nor, col, tri), q, 3); int h = 17; foreach (double c in col) h = unchecked(h * 31 + (int)(c * 10000)); return h; }
    }
}
