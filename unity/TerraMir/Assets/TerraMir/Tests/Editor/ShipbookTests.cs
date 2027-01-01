// Step U1260: the ship on the slip (Core/Shipbook: what is done when; Core/Shipwrights: the yard at work, the launch, the way out to sea).
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class ShipbookTests
    {
        [Test]
        public void EveryPlankLiesOnWhatStandsAlready()
        {
            CollectionAssert.AreEquivalent(Enumerable.Range(0, Skiffs.STRAKES * Skiffs.LENGTHS), Shipbook.Order); var done = new HashSet<int>(); foreach (int q in Shipbook.Order)
            {
                int strake = q / Skiffs.LENGTHS, along = q % Skiffs.LENGTHS; if (strake > 0) Assert.IsTrue(done.Contains(q - Skiffs.LENGTHS), "plank " + q + " has one below it"); if (along > 0) Assert.IsTrue(done.Contains(q - 1), "plank " + q + " begins where another ends"); done.Add(q);
            }
        }

        [Test]
        public void StrokesBuildItPieceByPiece()
        {
            var b = new Shipbook { Step = 0 }; var kinds = new List<int>(); int strokes = 0; while (!b.Ready) { int kind = b.Kind, nth = b.Nth, step = b.Step; Assert.Less(nth, Shipbook.Many(kind)); bool whole = b.Strike(); strokes++; Assert.AreEqual(whole ? step + 1 : step, b.Step); if (kinds.Count == 0 || kinds[kinds.Count - 1] != kind) kinds.Add(kind); }
            Assert.AreEqual(Shipbook.ALL * Shipbook.STROKES, strokes); CollectionAssert.AreEqual(new[] { Shipbook.FRAME, Shipbook.PLANK, Shipbook.DECK, Shipbook.PAINT }, kinds); Assert.IsFalse(b.Strike(), "nothing is left to do"); Assert.AreEqual(-1, b.Kind);
            Assert.AreEqual(Skiffs.STRAKES * Skiffs.LENGTHS, Shipbook.Of(Shipbook.ALL, Shipbook.PLANK)); Assert.AreEqual(0, Shipbook.Of(Skiffs.FRAMES, Shipbook.PLANK));
        }

        [Test]
        public void ItIsRememberedAndRubbishIsNot()
        {
            Assert.AreEqual("", new Shipbook().Saved, "nobody has been here"); var b = new Shipbook { Step = 50, Side = 3, Band = 2, Name = 5, Own = true }; var rnd = new Random(7); b.Leaves(rnd.NextDouble); b.Strike(); b.Strike(); var r = Shipbook.Read(b.Saved);
            Assert.AreEqual((1, b.Side, b.Band, b.Name, 1), (r.Step, r.Side, r.Band, r.Name, r.Gone)); CollectionAssert.AreEqual(new[] { "5.3.2" }, r.Log); Assert.AreEqual(b.Saved, r.Saved);
            foreach (string s in new[] { null, "", "x", "1,2,3", "99,0,0,0,0,", "5,0,0,99,0,", "-1,0,0,0,0,", "a,b,c,d,e,f" }) { var d = Shipbook.Read(s); Assert.AreEqual((Shipbook.BEGUN, 0, false), (d.Step, d.Gone, d.Own), "" + s); }
            CollectionAssert.IsEmpty(Shipbook.Read("5,0,0,0,3,1.99.0;zz;").Log);
        }

        [Test]
        public void NoTwoShipsAfterAnotherLookOrSoundAlike()
        {
            var b = new Shipbook(); var rnd = new Random(3); for (int k = 0; k < 60; k++)
            {
                int name = b.Name, side = b.Side; b.Step = Shipbook.ALL; b.Leaves(rnd.NextDouble); Assert.AreEqual(k + 1, b.Gone); Assert.AreEqual(0, b.Step); Assert.AreNotEqual(name, b.Name); Assert.AreNotEqual(side, b.Side); Assert.AreNotEqual(b.Rgb(Skiffs.STRAKES - 1), b.Rgb(Skiffs.STRAKES - 2), "the band is seen on the side");
                Assert.LessOrEqual(b.Log.Count, Shipbook.KEPT); Assert.IsFalse(b.Log.Any(s => s.StartsWith(b.Name + ".", StringComparison.Ordinal)), "a name of its own");
            }
            CollectionAssert.AllItemsAreUnique(Shipbook.NAMES); foreach (string n in Shipbook.NAMES) Assert.LessOrEqual(n.Length, 16);
        }

        [Test]
        public void EveryStateHasAModel()
        {
            int was = 0; foreach (int step in new[] { 0, 3, Skiffs.FRAMES, Shipbook.BEGUN, Skiffs.FRAMES + Skiffs.STRAKES * Skiffs.LENGTHS, Shipbook.ALL - Skiffs.STRAKES })
            {
                var b = new Shipbook { Step = step }; Assert.IsTrue(Shipbook.Is(b.Model)); var m = Shipbook.Modelled(b.Model); Assert.AreEqual(step, m.Step); var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); Herds.Shape(b.Model, pos, nor, col, tri); Assert.Greater(tri.Count, was, "more of it stands at " + step); was = tri.Count;
            }
            Assert.AreEqual(new Shipbook { Step = 20, Side = 1, Band = 1 }.Model, new Shipbook { Step = 20, Side = 4, Band = 0 }.Model, "colours count only when there is paint"); Assert.AreNotEqual(new Shipbook { Step = Shipbook.ALL, Side = 1 }.Model, new Shipbook { Step = Shipbook.ALL, Side = 4 }.Model);
        }

        static Shipwrights Yard(SceneRig rig, out Building b)
        {
            rig.land.ArtRevision = 455; for (int k = 1; k < rig.lands.Open.Length; k++) rig.lands.Open[k] = true; Assert.IsTrue(rig.sites.SuggestSpot("shipyard", out int i, out int j), "there is a place for the yard"); b = new Building { T = "shipyard", I = i, J = j, Done = true, Prog = 1, Lvl = 1, Rot = rig.sites.YardRot(i, j) }; rig.sites.List.Add(b); rig.sites.IndexBuildings();
            var s = new Shipwrights(rig.land, rig.lands, rig.sites, rig.folk, null); rig.Wire(s, 1260); foreach (var f in rig.folk.People) { f.State = "idle"; f.Path = null; f.CarryR = null; f.Wait = 1; } s.Watched = true; Assert.IsTrue(s.Start(true, b), "people come: " + s.Why); return s;
        }
        static void Runs(SceneRig rig, Shipwrights s, double seconds, Func<bool> till = null) { for (double t = 0; t < seconds && (till == null || !till()); t += .05) { rig.folk.Update(.05, t); s.Update(.05, t); } }

        [Test]
        public void TheShipGrowsWhileTheyWorkAndWithEveryTouch()
        {
            var rig = new SceneRig(); var s = Yard(rig, out _); int kept = 0; s.Kept = () => kept++; Assert.AreEqual(Shipbook.BEGUN, s.Ship.Step); Runs(rig, s, 12); int alone = s.Ship.Step; Assert.Greater(alone, Shipbook.BEGUN + 2, "they work by themselves: " + s.Why); Assert.AreEqual(alone - Shipbook.BEGUN, kept);
            for (int k = 0; k < 40 && !s.Ship.Ready; k++) { s.Strike(); Runs(rig, s, .15); } Assert.Greater(s.Ship.Step, alone + 12, "a touch is a stroke"); Assert.IsFalse(s.Strike() && s.Strike(), "not two at once"); Assert.IsFalse(s.Launch(), "it is not ready");
            foreach (var a in s.Actors.Where(a => a.St == "there")) { double most = Math.Max(Math.Abs(a.U), Math.Abs(a.V)); Assert.Less(most, 2, "on the quay"); Assert.IsFalse(Math.Abs(a.U) < .2 && a.V > -.1 && a.V < 1.6, "not in the ship: " + a.U + "," + a.V); }
        }

        [Test]
        public void ItGoesDownTheSlipAndOutToSea()
        {
            var rig = new SceneRig(); var s = Yard(rig, out var b); int launched = 0, sailed = 0; s.Launched += () => launched++; s.Sailed += () => sailed++; string name = s.Ship.Called; s.Ship.Step = Shipbook.ALL; Runs(rig, s, 1); Assert.IsTrue(s.Ready); Assert.IsTrue(s.Launch()); Assert.IsFalse(s.Launch(), "only once");
            var shows = new List<string>(); double x0 = double.NaN, z0 = 0; Runs(rig, s, 400, () =>
            {
                if (shows.Count == 0 || shows[shows.Count - 1] != s.Show) shows.Add(s.Show); if (s.Sails(out double x, out double z))
                {
                    if (!double.IsNaN(x0)) Assert.Less(Math.Sqrt((x - x0) * (x - x0) + (z - z0) * (z - z0)), .09, "without a leap"); x0 = x; z0 = z; TerraMath.Unwarp(x, z, out double u, out double v); int i = (int)Math.Floor(u), j = (int)Math.Floor(v); if (rig.land.Inb(i, j)) Assert.IsTrue(rig.sites.Navigable(rig.land.Idx(i, j)), "over the water: " + i + "," + j);
                }
                return sailed > 0;
            });
            CollectionAssert.AreEqual(new[] { "knock", "slide", "mast", "sail", "away", "keel", "work" }, shows); Assert.AreEqual((1, 1), (launched, sailed)); Assert.AreEqual(1, s.Ship.Gone); Assert.AreNotEqual(name, s.Ship.Called); Assert.Less(s.Ship.Step, Shipbook.ALL); TerraMath.Unwarp(x0, z0, out double eu, out double ev); Assert.IsTrue(eu < 1 || ev < 1 || eu > rig.land.W - 1 || ev > rig.land.H - 1, "where the map ends: " + eu + "," + ev);
        }

        [Test]
        public void ItWaitsUntilTheWaterIsFree()
        {
            var rig = new SceneRig(); var s = Yard(rig, out _); bool there = true; s.Before = (x, z) => there; s.Ship.Step = Shipbook.ALL; Runs(rig, s, 1); Assert.IsTrue(s.Launch()); Runs(rig, s, Shipwrights.KNOCKS + 3); Assert.AreEqual("knock", s.Show); StringAssert.Contains("чужой", s.Tells()); there = false; Runs(rig, s, .5); Assert.AreEqual("slide", s.Show);
            there = true; Runs(rig, s, 60, () => s.Show == "away"); Runs(rig, s, 3); Assert.IsTrue(s.Sails(out double x, out double z)); Runs(rig, s, 2); s.Sails(out double x1, out double z1); Assert.Less(Math.Abs(x1 - x) + Math.Abs(z1 - z), .02, "it lies still"); Runs(rig, s, 12); s.Sails(out x1, out z1); Assert.Greater(Math.Abs(x1 - x) + Math.Abs(z1 - z), .5, "but not for ever");
        }

        [Test]
        public void NoBuoyIsLaidBeforeTheSlip()
        {
            var rig = new SceneRig(); var s = Yard(rig, out var b); double si = Math.Sin(b.Rot), co = Math.Cos(b.Rot); int At(double ahead, double beside) => rig.land.Idx((int)Math.Floor(b.I + 1 + si * ahead + co * beside), (int)Math.Floor(b.J + 1 + co * ahead - si * beside));
            foreach (double w in new[] { 2.5, 3.5, 4.5, 5.5 }) foreach (double u in new[] { -.5, .5 }) Assert.IsTrue(Shipwrights.Lane(rig.sites, rig.land, At(w, u)), w + " ahead"); Assert.IsFalse(Shipwrights.Lane(rig.sites, rig.land, At(3.5, 2.5))); Assert.IsFalse(Shipwrights.Lane(rig.sites, rig.land, At(-3.5, .5))); Assert.IsNotNull(s);
        }

        [Test]
        public void ItSailsRoundWhatLiesAtAnchor()
        {
            var rig = new SceneRig(); var s = Yard(rig, out _); s.Ship.Step = Shipbook.ALL; Runs(rig, s, 1); s.Launch(); var line = new List<double[]>(); double was = 0; Runs(rig, s, 400, () => { if (s.Sails(out double x, out double z)) { was += .05; line.Add(new[] { x, z }); } return was > 12; }); var at = line[line.Count / 2];
            var rig2 = new SceneRig(); var r = Yard(rig2, out _); r.Posts = () => new List<double[]> { new[] { at[0], at[1], .72 } }; r.Ship.Step = Shipbook.ALL; Runs(rig2, r, 1); r.Launch(); double least = 9; Runs(rig2, r, 60, () => { if (r.Sails(out double x, out double z)) least = Math.Min(least, Math.Sqrt((x - at[0]) * (x - at[0]) + (z - at[1]) * (z - at[1]))); return false; }); Assert.Greater(least, .70, "not over the buoy");
        }
    }
}
