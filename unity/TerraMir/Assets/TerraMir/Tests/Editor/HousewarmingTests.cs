// Step U1209 (Core/Housewarming, Core/Housegifts): a ribbon, presents, a kitten and a ring before a new house.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class HousewarmingTests
    {
        SceneRig rig; Folk folk; Housewarming feast; double t; List<string> said; int parties;
        [SetUp]
        public void Settlement()
        {
            rig = new SceneRig(); folk = rig.folk; folk.Stock.Food = 0; folk.Stock.Wood = 90; said = new List<string>(); parties = 0; feast = new Housewarming(rig.land, rig.lands, rig.sites, folk); rig.Wire(feast, 7); feast.Toast += (m, s) => said.Add(m); folk.PartyBegan += b => parties++; folk.Welcomes = feast.Welcome; folk.Sites = rig.sites; rig.sites.Folk = folk; t = 20;
        }
        void Frame(double dt = .05) { t += dt; folk.Update(dt, t); feast.Update(dt, t); }

        // a house of the player's that has just been finished, with room for a feast on the given side, everybody idle beside it
        Building Built(int side, int people = 9)
        {
            var land = rig.land; for (int c = 0; c < land.N; c++)
            {
                int i = c % land.W, j = c / land.W; if (Math.Abs(i - folk.HallI) + Math.Abs(j - folk.HallJ) > 16 || !land.Inb(i + 2, j + 2) || !land.Inb(i - 1, j)) continue; if (feast.Side(new Building { T = "house", I = i, J = j }) != side || rig.sites.PlaceCheck(i, j, "house").Length > 0) continue;
                var b = rig.sites.Place(i, j, "house"); if (b == null) continue; b.Prog = 1; Gather(b, people); rig.sites.Finish(b); Assert.IsTrue(b.Done); return b;
            }
            Assert.Inconclusive("no such place"); return null;
        }
        void Gather(Building b, int people)
        {
            while (folk.People.Count < people) folk.People.Add(new Folk.Person { Ph = folk.People.Count }); if (folk.People.Count > people) folk.People.RemoveRange(people, folk.People.Count - people); foreach (var f in folk.People) { f.X = b.I + 1.1; f.Z = b.J + 2.5; f.State = "idle"; f.Next = "idle"; f.Path = null; f.Wait = 1; f.JobKind = null; f.JobC = -1; f.JobB = null; f.Hw = false; f.Set = false; f.Away = false; }
        }

        [Test]
        public void ARibbonPresentsAndARing()
        {
            var b = Built(0); Assert.IsTrue(feast.Expects(b)); Assert.AreEqual(0, parties, "nobody hops yet"); var seen = new List<string>(); var says = new HashSet<string>(); var last = new Dictionary<Folk.Person, (double X, double Z)>(); double step = 0, apart = 0, high = 0; bool up = false, held = false, loose = false; int hands = 0, dancing = 0, most = 0; var people = new List<Folk.Person>(); double end = t + 160;
            while (t < end && feast.St != "after")
            {
                Frame(); if (seen.Count == 0 || seen[seen.Count - 1] != feast.St) seen.Add(feast.St); most = Math.Max(most, feast.Actors.Count); if (feast.Actors.Count > people.Count) people = feast.Actors.Select(a => a.F).ToList();
                foreach (var a in feast.Actors)
                {
                    Assert.IsTrue(feast.Holds(a.F)); if (feast.Says(a.F) is string s) says.Add(s); if (last.TryGetValue(a.F, out var q)) step = Math.Max(step, TerraMath.JsHypot(a.F.X - q.X, a.F.Z - q.Z)); last[a.F] = (a.F.X, a.F.Z); if (a.St == "way") continue;
                    var stance = Figure.Stance.Lie; var h = Figure.Hands.Work; feast.Pose(a.F, ref stance, ref h); Assert.AreEqual(Figure.Stance.Stand, stance); up |= h == Figure.Hands.Up; feast.Grasp(a.F, out var right, out var left);
                    if (a.St == "here" && feast.St == "go" && !a.Host) held |= right.HasValue && left.HasValue; if (feast.Dancing && feast.U > .5 && feast.U < Housewarming.DANCING - .5) { dancing++; if (right.HasValue && left.HasValue) hands++; }
                    if (a.Host && feast.St == "cut") { Folk.Drawn(a.F, out _, out double y, out _); high = Math.Max(high, y - rig.land.Heights[rig.land.Idx(b.I, b.J)] * LandShape.STEP); }
                }
                foreach (var p in feast.Presents) if (p.At == "hand" && p.By.St == "here") { Folk.Drawn(p.By.F, out double x, out _, out double z); apart = Math.Max(apart, TerraMath.JsHypot(p.X - x, p.Z - z)); }
                loose |= feast.Loose; if (feast.St == "cut" && feast.U > .8 && feast.U < Housewarming.CUTS) { Assert.AreEqual(2, feast.Blades.N); Assert.AreEqual(2, feast.Posts.N); Assert.AreEqual(2, feast.Ribbon.N); }
            }
            CollectionAssert.AreEqual(new[] { "off", "go", "cut", "gifts", "ring", "bow", "after" }, seen); Assert.AreEqual(1, feast.Count); Assert.AreEqual(1, parties, "the paper flies once, when the ribbon is cut"); Assert.IsTrue(folk.ChronKeys.Contains("hw1"), "the history tells of the first one"); Assert.AreEqual(1, said.Count(m => m == feast.Message)); StringAssert.StartsWith("Новоселье!", feast.Message);
            Assert.AreEqual(Housewarming.MOST + 1, most); Assert.Less(step, .2, "nobody jumps"); Assert.Less(apart, .2, "what they bring is in their hands"); Assert.IsTrue(up && held && loose); Assert.Greater(high, .05, "the host stands on the steps"); Assert.Greater(dancing, 100); Assert.Greater(hands, dancing * .95, "hand in hand");
            foreach (string s in new[] { "несёт на новоселье хлеб-соль", "несёт на новоселье котёнка", "разрезает ленту у нового дома", "дарит подарок на новоселье", "водит хоровод на новоселье" }) CollectionAssert.Contains(says, s);
            Assert.AreEqual(4, feast.Presents.Count); Assert.IsTrue(feast.Presents.All(p => p.At == "down")); Assert.AreEqual(15, b.Gifts, "they belong to the house now"); foreach (var f in people) { Assert.IsFalse(feast.Holds(f)); Assert.IsFalse(f.Hw); Assert.IsNull(feast.Says(f)); }
            Frame(); Assert.AreEqual(1, feast.Kitten.N); Assert.AreEqual(1, feast.Bread.N); Assert.AreEqual(0, feast.Loaf.N + feast.Blades.N); while (feast.St == "after" && t < end + 80) Frame(); Assert.AreEqual("off", feast.St); Frame(); Assert.AreEqual(0, feast.Posts.N + feast.Table.N + feast.Kitten.N + feast.Quilt.N + feast.Bread.N, "all is taken away"); Assert.IsFalse(feast.Expects(b)); Assert.IsFalse(feast.Takes(rig.land.Idx(b.I, b.J + 2)));
        }

        [Test]
        public void BesideTheHouseWhereThereIsNoRoomBeforeIt()
        {
            var b = Built(0); int c = rig.land.Idx(b.I, b.J + 2); rig.land.Rock[c] = 1; int side = feast.Side(b); Assert.AreNotEqual(0, side); if (side < 0) { rig.land.Rock[c] = 0; Assert.Inconclusive("no yard beside it"); }
            Gather(b, 9); foreach (var f in folk.People) { f.X = side == 1 ? b.I + 2.5 : b.I - .5; f.Z = b.J + .5; } while (feast.St != "ring" && t < 120) Frame(); Assert.AreEqual("ring", feast.St); foreach (var a in feast.Actors) if (side == 1) Assert.Greater(a.F.X, b.I + 1.6); else Assert.Less(a.F.X, b.I + .4);
        }

        [Test]
        public void WhoeverLooksInFindsThePresentsInside()
        {
            var b = Built(0); while (feast.St != "after" && t < 180) { feast.Inside(b); Frame(); } Assert.AreEqual("after", feast.St); feast.Inside(new Building { T = "house" }); for (int k = 0; k < 40; k++) Frame(); Assert.AreEqual("after", feast.St); Assert.AreEqual(1, feast.Kitten.N); feast.Inside(b); for (int k = 0; k < 40; k++) Frame(); Assert.AreEqual("off", feast.St); Assert.AreEqual(0, feast.Kitten.N + feast.Table.N);
        }

        [Test]
        public void InASmallSettlementHalfOfThemGoOnWithTheirWork()
        {
            Built(0, 5); while (feast.St != "ring" && t < 120) { Frame(); Assert.LessOrEqual(feast.Actors.Count, 3); } Assert.AreEqual("ring", feast.St); Assert.AreEqual(3, feast.Actors.Count); CollectionAssert.AreEqual(new[] { 0, 2 }, feast.Presents.Select(p => p.Kind)); while (feast.St != "after" && t < 160) Frame(); Assert.AreEqual("after", feast.St);
        }

        [Test]
        public void ChildrenComeTooAndDanceHandInHand()
        {
            var kids = new Kids(folk, rig.land, rig.lands, rig.sites) { Eve = () => 0, RainNow = () => false, Rain = over => false }; feast = new Housewarming(rig.land, rig.lands, rig.sites, folk, kids); rig.Wire(feast, 7); folk.Welcomes = feast.Welcome;
            void Step() { t += .05; folk.Update(.05, t); kids.Update(.05, t); feast.Update(.05, t); }
            var first = Built(1); first.Lvl = 3; for (int k = 0; k < 1200 && kids.List.Count(kids.Idle) < 2; k++) { t += .05; kids.Update(.05, t); } Assert.AreEqual(2, kids.List.Count(kids.Idle), "two children live there"); while (feast.St != "off" && t < 400) Step(); Assert.AreEqual("off", feast.St);
            var b = Built(0); foreach (var h in kids.List.Where(h => h.Ok && h.B != null)) { h.St = "home"; h.X = b.I + 1.6; h.Z = b.J + 2.6; h.Path = null; } double end = t + 160; int most = 0, joined = 0; var says = new HashSet<string>(); double apart = 0;
            while (feast.St != "after" && t < end)
            {
                Step(); var young = feast.Actors.Where(a => a.H != null).ToList(); most = Math.Max(most, young.Count); Assert.LessOrEqual(feast.Actors.Count(a => a.F != null), Housewarming.MOST + 1);
                foreach (var a in young)
                {
                    Assert.IsTrue(feast.Has(a.H)); Assert.IsTrue(Kids.Asked(a.H)); if (feast.Says(a.H) is string s) says.Add(s); if (feast.St != "ring" || feast.U < 4 || feast.U > 9) continue; feast.Grasp(a.H, out var right, out var left); if (right is Grips.At r && left is Grips.At l) joined++;
                    foreach (var o in feast.Actors) if (o != a && (o.H != null ? Math.Abs(o.H.X - a.H.X) + Math.Abs(o.H.Z - a.H.Z) : Math.Abs(o.F.X - a.H.X) + Math.Abs(o.F.Z - a.H.Z)) is double d) apart = apart == 0 ? d : Math.Min(apart, d);
                }
            }
            Assert.AreEqual("after", feast.St); Assert.GreaterOrEqual(most, 1); Assert.LessOrEqual(most, Housewarming.KIDS); Assert.Greater(joined, 20, "hand in hand"); Assert.Greater(apart, .2); CollectionAssert.Contains(says, "бежит на новоселье"); CollectionAssert.Contains(says, "водит хоровод на новоселье");
            for (int k = 0; k < 60; k++) Step(); Assert.IsFalse(kids.List.Exists(Kids.Asked), "they go on playing"); Assert.IsTrue(feast.Presents.All(p => p.By == null || p.By.H == null), "they bring nothing");
        }

        [Test]
        public void TooFewPeopleOrNoRoomAreAsOnThePage()
        {
            var b = Built(0, 2); while (parties == 0 && t < 90) Frame(); Assert.AreEqual("off", feast.St); Assert.AreEqual(0, feast.Count); Assert.IsFalse(feast.Expects(b)); Assert.IsTrue(folk.People.Any(f => f.Hw || f.Next == "hw"), "they walk there and hop");
            Assert.IsFalse(feast.Welcome(new Building { T = "farm", I = b.I, J = b.J }));
        }

        [Test]
        public void WhenTheHouseIsTakenAwayEverybodyIsFree()
        {
            var b = Built(0); while (feast.St != "gifts" && t < 120) Frame(); Assert.AreEqual("gifts", feast.St); b.Done = false; Frame(); Assert.AreEqual("off", feast.St); Assert.AreEqual(0, feast.Actors.Count); foreach (var f in folk.People) { Assert.IsFalse(feast.Holds(f)); Assert.IsFalse(f.Hw); }
        }

        [Test]
        public void TheirModelsAreMade()
        {
            foreach (string name in new[] { "own_hw_post", "own_hw_ribbon", "own_hw_bow", "own_hw_blade", "own_hw_table", "own_hw_loaf", "own_hw_bread", "own_hw_flowers", "own_hw_quilt", "own_hw_basket", "own_hw_kitten" }) { var p = new List<double>(); var tri = new List<int>(); Assert.IsTrue(Herds.Is(name), name); Assert.IsTrue(Herds.Shape(name, p, new List<double>(), new List<double>(), tri), name); Assert.Greater(tri.Count, 30, name); Assert.LessOrEqual(tri.Count / 3, 8000, name); }
        }
    }
}
