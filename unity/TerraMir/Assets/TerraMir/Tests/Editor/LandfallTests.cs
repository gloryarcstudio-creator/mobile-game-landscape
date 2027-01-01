// Step U1202 (Core/Landfall, Core/Ferryboat): a boat brings the newcomers.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class LandfallTests
    {
        SceneRig rig; Folk folk; Landfall boat; double t; List<string> said;
        [SetUp]
        public void Settlement()
        {
            rig = new SceneRig(); folk = rig.folk; folk.Stock.Food = 0; said = new List<string>(); boat = new Landfall(rig.land, rig.lands, rig.sites, folk); rig.Wire(boat, 7); boat.Toast += (m, s) => said.Add(m); folk.Ferried = boat.Expect; t = 20;
        }
        void Frame(double dt = .05) { t += dt; folk.Update(dt, t); boat.Update(dt, t); }
        Folk.Person Join(double x, double z) { var f = new Folk.Person { X = x, Z = z, Wait = 1 }; folk.People.Add(f); return f; }
        Folk.Person Newcomer() { folk.HallSpot(1, out double x, out double z); var f = Join(x, z); Assert.IsTrue(folk.Ferried(f)); return f; }
        double ToHall(Folk.Person f) => TerraMath.JsHypot(f.X - folk.HallI - 1, f.Z - folk.HallJ - 1);

        [Test]
        public void ThreeComeTogetherAndWalkToTheHall()
        {
            var came = Enumerable.Range(0, 3).Select(_ => Newcomer()).ToList(); foreach (var f in came) { Assert.IsTrue(f.Away); Assert.IsTrue(boat.Holds(f)); Assert.AreEqual("ждёт лодку, чтобы приплыть на остров", boat.Says(f)); }
            var says = came.ToDictionary(f => f, f => new HashSet<string>()); var last = came.ToDictionary(f => f, f => (f.X, f.Z)); double far = 0, step = 0; bool met = false, waved = false, sat = false; double end = t + 90;
            while (t < end && (boat.Boat != "" || came.Any(boat.Holds) || boat.Trips == 0))
            {
                Frame(); if (boat.Trips > 0) foreach (var f in came)
                {
                    Assert.IsFalse(f.Away); if (boat.Says(f) is string s) says[f].Add(s); if (last[f].X != 0 && says[f].Count > 0 && boat.Riders.Count > 0 && t > 21) step = Math.Max(step, TerraMath.JsHypot(f.X - last[f].X, f.Z - last[f].Z)); last[f] = (f.X, f.Z);
                    var stance = Figure.Stance.Lie; var hands = Figure.Hands.Work; if (boat.Holds(f)) boat.Pose(f, ref stance, ref hands); sat |= stance == Figure.Stance.Sit; waved |= hands == Figure.Hands.Wave;
                    if (f.State == "idle" && !f.Set && boat.Holds(f)) Assert.IsFalse(rig.land.Drowned(folk.CellOf(f)), "on dry land");
                }
                if (boat.Boat != "") far = Math.Max(far, boat.S); met |= boat.F != null;
            }
            Assert.AreEqual(1, boat.Trips); Assert.AreEqual("", boat.Boat); Assert.Greater(far, 5); Assert.IsTrue(sat && waved && met); Assert.Less(step, .4, "nobody jumps from place to place"); Assert.AreEqual(1, said.Count(m => m == boat.Message)); StringAssert.StartsWith("К острову плывут новые жители: ", boat.Message);
            foreach (var f in came) { Assert.IsFalse(boat.Holds(f)); Assert.IsFalse(f.Set); Assert.IsNull(boat.Says(f)); foreach (string s in new[] { "плывёт к острову", "сходит на берег", "идёт с вещами в поселение", "здоровается с соседями" }) Assert.IsTrue(says[f].Contains(s), s); }
            Assert.IsNull(boat.F); for (int k = 0; k < 40; k++) Frame(); Assert.AreEqual(0, boat.Hull.N + boat.Sail.N + boat.Man.N + boat.Case.N + boat.Carpet.N, "the boat is gone");
        }

        [Test]
        public void TheFourthWaitsForTheNextTrip()
        {
            for (int k = 0; k < 4; k++) Newcomer(); while (boat.Trips == 0 && t < 40) Frame(); Assert.AreEqual(3, boat.Riders.Count); Assert.AreEqual(1, boat.Waiting.Count); var late = boat.Waiting[0]; Assert.IsTrue(late.Away); Assert.IsFalse(boat.Riders.Any(r => r.F == late));
            while (boat.Trips == 1 && t < 120) { Frame(); Assert.IsTrue(late.Away || boat.Trips == 2); } Assert.AreEqual(2, boat.Trips); Assert.IsFalse(late.Away); Assert.AreEqual("К острову плывёт новый житель: " + Folk.Name(folk.People.IndexOf(late)), boat.Message); while (boat.Holds(late) && t < 200) Frame(); Assert.Less(ToHall(late), 4, "by the hall");
        }

        // step U1257: the player sails a race with the same boat
        [Test]
        public void WhoeverComesWaitsWhileTheBoatIsOut()
        {
            bool outside = true; boat.Taken = () => outside; var f = Newcomer(); for (int k = 0; k < 400; k++) Frame(); Assert.AreEqual(0, boat.Trips); Assert.AreEqual("", boat.Boat); Assert.IsTrue(f.Away); Assert.IsTrue(boat.Holds(f)); outside = false; for (int k = 0; k < 40; k++) Frame(); Assert.AreEqual(1, boat.Trips); Assert.AreNotEqual("", boat.Boat);
        }

        [Test]
        public void EachBringsItsLuggageAsFarAsTheHall()
        {
            for (int k = 0; k < 3; k++) Newcomer(); int most = 0; bool walked = false; while (t < 100 && (boat.Trips == 0 || boat.Riders.Count > 0)) { Frame(); int bags = boat.Case.N + boat.Carpet.N; most = Math.Max(most, bags); Assert.LessOrEqual(bags, 3); if (boat.Riders.Any(r => r.St == "walk")) { walked = true; Assert.AreEqual(boat.Riders.Count(r => r.St != "there") <= bags, true); } }
            Assert.AreEqual(3, most); Assert.IsTrue(walked); Assert.AreEqual(0, boat.Riders.Count);
        }

        // the way of the boat: open water, off the pier and whatever floats there, and the shore is one from which the hall can be reached
        [Test]
        public void TheLandingIsFreeOfOthers()
        {
            Assert.IsTrue(boat.Berth()); boat.Afloat = null; Newcomer(); while (boat.Trips == 0 && t < 40) Frame(); Assert.Less(TerraMath.JsHypot(boat.X - folk.HallI, boat.Z - folk.HallJ), Landfall.REACH + 1); double x0 = boat.X, z0 = boat.Z; int c0 = rig.land.Idx((int)x0, (int)z0); Assert.IsTrue(boat.Takes(c0), "nothing is built there meanwhile");
            while (boat.Boat != "" && t < 90) { Frame(); foreach (var b in rig.sites.List) if (b.T == "pier") Assert.Greater(TerraMath.JsHypot(boat.Bx - b.I - 1, boat.Bz - b.J - 1), 2.0); } Assert.IsFalse(boat.Takes(c0));
            var other = new Landfall(rig.land, rig.lands, rig.sites, folk) { Afloat = (x, z) => TerraMath.JsHypot(x - x0, z - z0) < 5 }; if (other.Berth()) { rig.Wire(other, 7); other.Expect(Join(14.5, 14.5)); for (int k = 0; k < 20 && other.Trips == 0; k++) other.Update(.05, t += .05); Assert.Greater(TerraMath.JsHypot(other.X - x0, other.Z - z0), 3); }
        }

        [Test]
        public void WithoutAShoreTheyStandByTheHallAsBefore()
        {
            boat.Afloat = (x, z) => true; Assert.IsFalse(boat.Berth()); var toasts = new List<string>(); folk.Toast += (m, bad) => toasts.Add(m); folk.HallSpot(1, out double hx, out double hz); var f = Join(hx, hz); Assert.IsFalse(folk.Ferried(f)); Assert.IsFalse(f.Away); Assert.IsFalse(boat.Holds(f));
            for (int k = 0; k < 40; k++) Frame(); Assert.AreEqual("off", boat.St); Assert.AreEqual(0, boat.Hull.N);
            // the water is taken while somebody waits for the boat
            boat.Afloat = null; var late = Newcomer(); boat.Afloat = (x, z) => true; for (int k = 0; k < 40; k++) Frame(); Assert.IsFalse(late.Away); Assert.IsFalse(boat.Holds(late)); Assert.AreEqual(0, boat.Trips); Assert.Less(ToHall(late), 4);
        }

        [Test]
        public void ItSailsBowFirstAndTurnsSmoothly()
        {
            Newcomer(); double was = 0, turn = 0, size = 0, x = 0, z = 0; bool any = false, astern = false; var state = new List<string>(); while (t < 100 && (boat.Trips == 0 || boat.Boat != ""))
            {
                Frame(); if (boat.Boat == "") continue; if (state.Count == 0 || state[state.Count - 1] != boat.Boat) state.Add(boat.Boat); if (any)
                {
                    double d = boat.Yaw - was; turn = Math.Max(turn, Math.Abs(Math.Atan2(Math.Sin(d), Math.Cos(d)))); double go = (boat.Bx - x) * Math.Sin(boat.Yaw) + (boat.Bz - z) * Math.Cos(boat.Yaw); if (boat.Boat == "come" || boat.Boat == "leave") Assert.GreaterOrEqual(go, -1e-9, boat.Boat); if (boat.Boat == "back") astern |= go < -1e-4;
                }
                any = true; was = boat.Yaw; x = boat.Bx; z = boat.Bz; size = Math.Max(size, boat.K); if (boat.Boat == "land") Assert.AreEqual(1, boat.K, 1e-9);
            }
            CollectionAssert.AreEqual(new[] { "come", "land", "back", "turn", "leave" }, state); Assert.IsTrue(astern, "it backs off the shore"); Assert.Less(turn, .08); Assert.AreEqual(1, size, 1e-9); Assert.Less(boat.K, .2, "it grows small far out");
        }

        [Test]
        public void WhoLeavesTheListLeavesTheBoat()
        {
            var a = Newcomer(); var b = Newcomer(); while (boat.Trips == 0 && t < 40) Frame(); folk.People.Remove(a); Frame(); Assert.AreEqual(1, boat.Riders.Count); while (t < 100 && boat.Holds(b)) Frame(); Assert.Less(ToHall(b), 4);
        }

        // step U1204: a level free place for a house, four to eight cells from the hall, with room before its door
        static int[] Plot()
        {
            var r = new SceneRig(); for (int j = 8; j < 24; j++) for (int i = 6; i < 24; i++)
            {
                double d = TerraMath.JsHypot(i - r.folk.HallI, j - r.folk.HallJ); if (d < 4 || d > 8) continue; bool free = true; double y = r.land.StandY(i + 1, j + 1); for (int b = j - 1; b <= j + 3 && free; b++) for (int a = i - 1; a <= i + 2 && free; a++) { int c = r.land.Idx(a, b); free = r.folk.Walkable(c) && r.land.Bld[c] == 0 && r.land.Obj[c] == 0 && Math.Abs(r.land.StandY(a + .5, b + .5) - y) < .1; } if (free) return new[] { i, j };
            }
            return null;
        }

        [Test]
        public void WhoHasAHomeGoesStraightThere()
        {
            var at = Plot(); Assert.IsNotNull(at); rig = new SceneRig(at); folk = rig.folk; folk.Stock.Food = 0; boat = new Landfall(rig.land, rig.lands, rig.sites, folk); rig.Wire(boat, 7); folk.Ferried = boat.Expect; var house = rig.sites.List.Find(b => b.I == at[0] && b.J == at[1]); Assert.IsNotNull(house);
            var a = Newcomer(); var b2 = Newcomer(); var c2 = Newcomer(); boat.Home = f => f == c2 ? null : house; var says = new HashSet<string>(); bool admired = false; double nearest = 99;
            while (t < 120 && (boat.Trips == 0 || boat.Riders.Count > 0)) { Frame(); foreach (var f in new[] { a, b2 }) if (boat.Says(f) is string s && says.Add(s) | true && s == "любуется новым домом") { admired = true; nearest = Math.Min(nearest, TerraMath.JsHypot(f.X - at[0] - 1, f.Z - at[1] - 1)); Assert.Less(TerraMath.JsHypot(f.X - at[0] - 1, f.Z - at[1] - 1), 3.6, "by the house"); var stance = Figure.Stance.Lie; var hands = Figure.Hands.Work; boat.Pose(f, ref stance, ref hands); Assert.AreEqual(Figure.Stance.Stand, stance); } if (boat.Riders.Count > 1) Assert.AreEqual(boat.Riders.Count(r => r.Goal >= 0), boat.Riders.Where(r => r.Goal >= 0).Select(r => r.Goal).Distinct().Count(), "each at a place of its own"); }
            Assert.IsTrue(admired); Assert.IsTrue(says.Contains("несёт вещи в новый дом")); Assert.Less(ToHall(c2), 4, "who has none goes to the hall"); Assert.IsFalse(boat.Holds(a)); Assert.IsFalse(boat.Holds(b2)); for (int k = 0; k < 100 && boat.F != null; k++) Frame(); Assert.IsNull(boat.F, "their guide is free again");
        }

        [Test]
        public void InTheEveningALanternBurnsAtTheStern()
        {
            double eve = .1; boat.Eve = () => eve; Newcomer(); while (boat.Trips == 0 && t < 40) Frame(); for (int k = 0; k < 60; k++) Frame(); Assert.AreEqual(1, boat.Lamp.N); Assert.AreEqual(0, boat.Flame.N); Assert.IsFalse(boat.Glow.On); eve = .9; Frame(); Assert.AreEqual(1, boat.Flame.N); Assert.IsTrue(boat.Glow.On && boat.Pool.On); Assert.Greater(boat.Glow.Power, 1);
            Assert.Less(TerraMath.JsHypot(boat.Glow.X - boat.Bx, boat.Glow.Z - boat.Bz), .85); Assert.Greater(boat.Glow.Y, boat.By + .35); double aft = (boat.Glow.X - boat.Bx) * Math.Sin(boat.Yaw) + (boat.Glow.Z - boat.Bz) * Math.Cos(boat.Yaw); Assert.Less(aft, -.5, "behind the helmsman"); while (t < 100 && boat.Boat != "") Frame(); Frame(); Assert.IsFalse(boat.Glow.On); Assert.IsFalse(boat.Pool.On); Assert.AreEqual(0, boat.Lamp.N);
        }

        // step U1203: a new game: all five are aboard, nobody meets them, and they stand together before the hall
        [Test]
        public void TheFirstFiveComeInOneBoat()
        {
            var five = folk.People.ToList(); Assert.AreEqual(Landfall.CREW, five.Count); Assert.IsTrue(boat.Begin(7.5)); Assert.IsFalse(boat.Begin(7.5), "only once"); Assert.IsTrue(boat.First); Assert.AreEqual(5, boat.Riders.Count); Assert.LessOrEqual(boat.S, 7.5); Assert.AreEqual(1, boat.K); Assert.IsNull(boat.F);
            foreach (var f in five) { Assert.IsFalse(f.Away); Assert.IsTrue(f.Set, "aboard at once"); Assert.Less(TerraMath.JsHypot(f.X - boat.Bx, f.Z - boat.Bz), 1); } for (int a = 0; a < 5; a++) for (int b = 0; b < a; b++) Assert.Greater(TerraMath.JsHypot(five[a].X - five[b].X, five[a].Z - five[b].Z), .14, "nobody sits on another");
            int bags = 0; bool cheer = false; double together = 0; while (t < 90 && boat.First) { Frame(); bags = Math.Max(bags, boat.Case.N + boat.Carpet.N); if (boat.Gathered > together) together = boat.Gathered; if (boat.Gathered > .5) { foreach (var f in five) { var stance = Figure.Stance.Lie; var hands = Figure.Hands.Work; boat.Pose(f, ref stance, ref hands); cheer |= hands == Figure.Hands.Up; Assert.Less(ToHall(f), 5); } for (int a = 0; a < 5; a++) for (int b = 0; b < a; b++) Assert.AreNotEqual(folk.CellOf(five[a]), folk.CellOf(five[b]), "each at a place of its own"); } }
            Assert.IsFalse(boat.First); Assert.AreEqual(5, bags); Assert.IsTrue(cheer); Assert.GreaterOrEqual(together, Landfall.CHEER - .1); Assert.IsEmpty(said, "the camera shows it, no message does"); while (t < 100 && five.Any(boat.Holds)) Frame(); foreach (var f in five) { Assert.IsFalse(boat.Holds(f)); Assert.IsFalse(f.Set); }
            Newcomer(); while (boat.Trips == 1 && t < 130) Frame(); Assert.AreEqual(1, boat.Riders.Count(r => r.St == "aboard")); Assert.AreEqual(1, said.Count, "the next one is told of");
        }

        [Test]
        public void WithoutAShoreAGameBeginsByTheHall()
        {
            boat.Afloat = (x, z) => true; var at = folk.People.Select(f => (f.X, f.Z)).ToList(); Assert.IsFalse(boat.Begin(7.5)); Assert.IsFalse(boat.First); CollectionAssert.AreEqual(at, folk.People.Select(f => (f.X, f.Z)).ToList()); Assert.IsFalse(folk.People.Any(boat.Holds));
            boat.Afloat = null; for (int k = 0; k < 3; k++) Join(14.5, 14.5); Assert.IsFalse(boat.Begin(7.5), "a town of eight is no beginning");
        }

        [TestCase("own_ferry_hull")] [TestCase("own_ferry_sail")] [TestCase("own_ferry_man")] [TestCase("own_suitcase")] [TestCase("own_carpetbag")]
        public void TheModelsAreWhole(string type)
        {
            var p = new List<double>(); var n = new List<double>(); var c = new List<double>(); var tri = new List<int>(); Assert.IsTrue(Herds.Is(type)); Assert.IsTrue(Herds.Shape(type, p, n, c, tri)); Assert.LessOrEqual(tri.Count / 3, 8000); Assert.AreEqual(p.Count, n.Count); Assert.AreEqual(p.Count, c.Count);
            foreach (double v in p) Assert.IsFalse(double.IsNaN(v)); foreach (double v in n) Assert.IsFalse(double.IsNaN(v)); foreach (double v in c) Assert.IsTrue(v >= 0 && v <= 1, "colour " + v); foreach (int k in tri) Assert.IsTrue(k >= 0 && k < p.Count / 3); if (type.Contains("suitcase") || type.Contains("carpetbag")) Assert.IsTrue(Grips.OF.ContainsKey(type));
        }
    }
}
