// The letters of the neighbouring islands and their presents (step U896).
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class NeighboursTests
    {
        LandShape land; Lands lands; Earthworks works; Construction town; Folk folk; Decor decor; Neighbours mail; long now; List<int> came;

        [SetUp]
        public void World()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text); land = LandShape.FromWorld(w); lands = Lands.FromWorld(w, land); works = new Earthworks(land, lands, new LandSurface(land)); now = 1000000; town = new Construction(land, lands, works) { NowSeconds = () => now };
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings448").bytes)) if (b.I >= 0) town.AddStart(b.Type, b.I, b.J, b.Ruin); town.IndexBuildings(); folk = town.Folk = new Folk(land, lands, town.Hall.I, town.Hall.J, 74, works.Stock) { Sites = town }; folk.Spawn(5);
            decor = new Decor(JsonUtility.FromJson<DecorSet>(Resources.Load<TextAsset>("TerraMir/decor").text), land, lands, town); town.Campaign.Letters = mail = new Neighbours(town) { Decor = decor }; came = new List<int>(); mail.Came += came.Add; town.Campaign.Stage = Neighbours.STAGE; Full();
        }
        [TearDown] public void SwitchBack() { Neighbours.ON = true; }
        void Full() { var s = town.Stock; s.Wood = s.Stone = s.Food = s.Planks = 90; town.Stock.Add("furn", 40 - town.Stock.Get("furn")); town.Stock.Add("cloth", 40 - town.Stock.Get("cloth")); }
        // one letter from the asking to the answer
        List<int> Answer(int k) { while (mail.State[k] != Neighbours.ASKS) { now += 600; mail.Update(); } Full(); Assert.AreEqual("", mail.Lack(k)); Assert.IsTrue(mail.Send(k)); now += Pace.LetterTrip[k]; mail.Update(); Assert.IsNotNull(mail.Take(k, out var gifts)); return gifts; }

        [Test]
        public void TheyWriteOnceTheIslandsAreUnited()
        {
            town.Campaign.Stage = Neighbours.STAGE - 1; mail.Update(); Assert.IsFalse(mail.Open); Assert.IsEmpty(came); Assert.AreEqual(0, mail.Until[1]); town.Campaign.Stage = Neighbours.STAGE; mail.Update();
            CollectionAssert.AreEqual(new[] { 0 }, came, "the first at once"); Assert.AreEqual(1, mail.Waiting()); now += Pace.LetterFirst[1]; mail.Update(); now += Pace.LetterFirst[2]; mail.Update(); CollectionAssert.AreEqual(new[] { 0, 1, 2 }, came, "the others by and by"); Assert.AreEqual(3, mail.Waiting());
            Assert.AreEqual("Тихая Гавань просит доски и дерево", mail.Wants(0)); Assert.AreEqual("доски 12 и дерево 8", mail.Goods(0));
        }

        [Test]
        public void GoodsGoOverAndTheAnswerComesBackWithAPresent()
        {
            mail.Update(); var s = town.Stock; s.Planks = 5; Assert.AreEqual("доски 7", mail.Lack(0)); Assert.IsFalse(mail.Send(0)); Assert.AreEqual(0, mail.Waiting()); Full(); int coins = s.Coins, seals = s.Seals; Assert.IsTrue(mail.Send(0)); Assert.AreEqual((78, 82), (s.Planks, s.Wood)); Assert.IsFalse(mail.Send(0), "it has gone");
            Assert.IsNull(mail.Take(0, out _), "it is under way"); Assert.AreEqual(Pace.LetterTrip[0], mail.Left(0)); now += Pace.LetterTrip[0] - 1; mail.Update(); Assert.AreEqual(Neighbours.AWAY, mail.State[0]); came.Clear(); now++; mail.Update(); CollectionAssert.AreEqual(new[] { 0 }, came.Where(k => k == 0).ToArray()); Assert.AreEqual(Neighbours.BACK, mail.State[0]);
            Assert.AreEqual(Neighbours.LIST[0].Thanks[0], mail.Take(0, out var gifts)); CollectionAssert.AreEqual(new[] { 0 }, gifts); Assert.AreEqual(1, decor.Rare("ks_anchor")); Assert.AreEqual(1, mail.Friendship[0]); Assert.AreEqual(Pace.LetterRest, mail.Left(0)); Assert.AreEqual((coins, seals), (s.Coins, s.Seals), "no coins and no seals for it");
            StringAssert.StartsWith("до подарка 2 ", mail.Ahead(0)); Assert.AreEqual(0, mail.Part(0), 1e-9); Assert.IsFalse(mail.Gift(0)); Assert.IsNull(Answer(0)); Assert.IsTrue(mail.Gift(0)); Assert.AreEqual(.5, mail.Part(0), 1e-9); Assert.AreEqual("подарок придёт с ответом", mail.Ahead(0)); CollectionAssert.AreEqual(new[] { 1 }, Answer(0));
        }

        [Test]
        public void TenLettersBringAllTheyHave()
        {
            for (int k = 0; k < 3; k++) { var got = new List<int>(); for (int n = 0; n < 10; n++) got.AddRange(Answer(k) ?? new List<int>()); CollectionAssert.AreEqual(Enumerable.Range(k * 4, 4).ToArray(), got); Assert.AreEqual("", mail.Ahead(k)); Assert.AreEqual(1, mail.Part(k), 1e-9); Assert.IsNull(Answer(k), "they go on writing"); }
            Assert.AreEqual(12, Souvenirs.LIST.Count(q => decor.Rare(q.Key) == 1)); var l = mail.Of(0); for (int g = 0; g < l.Goods.Length; g++) Assert.LessOrEqual(mail.Asks(0, g), l.N[g] * 2, "twice as much at most");
        }

        [Test]
        public void NobodyAsksForWhatCannotBeHad()
        {
            foreach (string r in new[] { "furn", "cloth", "planks" }) town.Stock.Add(r, -town.Stock.Get(r)); foreach (var b in town.List) if (new[] { "furn", "cloth", "planks" }.Contains(Supplies.From(b.T))) b.Ruin = true;
            for (int n = 0; n < 30; n++) { now += 3600; mail.Update(); for (int k = 0; k < 3; k++) if (mail.State[k] == Neighbours.ASKS) { foreach (string r in mail.Of(k).Goods) CollectionAssert.DoesNotContain(new[] { "furn", "cloth", "planks" }, r); var s = town.Stock; s.Wood = s.Stone = s.Food = 90; Assert.IsTrue(mail.Send(k)); } else if (mail.State[k] == Neighbours.BACK) mail.Take(k, out _); }
            Assert.Greater(mail.Friendship.Min(), 1);
        }

        [Test]
        public void EveryLetterReadsWell()
        {
            foreach (var w in Neighbours.LIST) { Assert.AreEqual(6, w.Letters.Length); Assert.GreaterOrEqual(w.Thanks.Length, 3); Assert.IsTrue(Souvenirs.Of(w.Pic) >= 0); foreach (var l in w.Letters) { Assert.Less(l.Says.Length, 80); Assert.IsTrue(".!?".Contains(l.Says.Last())); Assert.AreEqual(l.Goods.Length, l.N.Length); for (int g = 0; g < l.Goods.Length; g++) Assert.IsTrue(l.N[g] > 0 && l.N[g] <= 36); } foreach (string t in w.Thanks) Assert.IsTrue(".!".Contains(t.Last()), t); }
        }

        [Test]
        public void OneSwitchTakesThemOut()
        {
            Answer(0); mail.Update(); Neighbours.ON = false; Assert.IsFalse(mail.Open); Assert.AreEqual(0, mail.Waiting()); came.Clear(); now += 999999; mail.Update(); Assert.IsEmpty(came); town.Campaign.FestivalHeld = true; folk.Journal = new Journal(land, lands, works, town, folk); var on = new Onward(town, lands, land) { Journal = folk.Journal }; for (int n = 0; n < 40; n++) { on.Update(n * (Onward.STAY + 1)); Assert.AreNotEqual(Onward.What.Letter, on.Now); }
            mail.State[1] = Neighbours.AWAY; mail.Until[1] = now + 9000; Assert.IsEmpty(Reminders.Of(town, 0, 0, now, 0)); mail.Until[1] = now; Assert.IsNull(Away.Of(town, 0, 99999)); Assert.AreEqual(1, decor.Rare("ks_anchor"), "a present stays"); Assert.IsTrue(Shelves.Of(decor, 1, true).Any(q => q.Name == Souvenirs.SHELF));
        }

        [Test]
        public void TheCardsThePhoneAndTheGreetingTellOfThem()
        {
            mail.Update(); town.Campaign.FestivalHeld = true; folk.Journal = new Journal(land, lands, works, town, folk); var on = new Onward(town, lands, land) { Journal = folk.Journal }; bool seen = false; for (int n = 0; n < 40; n++) { on.Update(n * (Onward.STAY + 1)); if (on.Now != Onward.What.Letter) continue; seen = true; Assert.AreEqual(mail.Wants(0), on.Line); Assert.AreEqual("ks_anchor", on.Picture); } Assert.IsTrue(seen);
            Assert.IsTrue(mail.Send(0)); foreach (var b in town.List) if (!b.Ruin) b.Done = true; var told = Reminders.Of(town, 0, 0, now, 12 * 3600 - now % 86400); Assert.AreEqual("Лодка вернулась из Тихой Гавани с ответом.", told.Single().Text); Assert.AreEqual(now + Pace.LetterTrip[0], told[0].At);
            now += Pace.LetterTrip[0]; CollectionAssert.AreEqual(new[] { 0 }, Away.Of(town, 0, 9999).Boats, "before the clocks are settled"); mail.Update(); on = new Onward(town, lands, land) { Journal = folk.Journal }; on.Update(0); Assert.AreEqual((Onward.What.Letter, "Лодка вернулась из Тихой Гавани"), (on.Now, on.Line), "before anything else");
            var m = new Meanwhile(town); town.TripInfo = () => "Лесной остров"; m.Update(0, "archipelago"); Assert.AreEqual((Meanwhile.What.Letter, 0), (m.Now, m.K));
        }

        [Test]
        public void ASaveKeepsThem()
        {
            Answer(0); Answer(1); mail.Update(); while (mail.State[0] != Neighbours.ASKS) { now += 600; mail.Update(); } Full(); Assert.IsTrue(mail.Send(0)); var s = JsonUtility.FromJson<SaveData>(JsonUtility.ToJson(SaveGame.Capture(land, lands, works, town, folk)));
            var was = (mail.State.ToArray(), mail.Which.ToArray(), mail.Friendship.ToArray(), mail.Until.ToArray()); for (int k = 0; k < 3; k++) { mail.State[k] = mail.Which[k] = mail.Friendship[k] = 0; mail.Until[k] = 0; } mail.Load(s);
            CollectionAssert.AreEqual(was.Item1, mail.State); CollectionAssert.AreEqual(was.Item2, mail.Which); CollectionAssert.AreEqual(was.Item3, mail.Friendship); CollectionAssert.AreEqual(was.Item4, mail.Until);
            s.nbS = new[] { 99, -4 }; s.nbW = new[] { 77, 0, 1, 2, 3 }; s.nbU = new[] { long.MaxValue, -5 }; mail.Load(s); for (int k = 0; k < 3; k++) { Assert.IsTrue(mail.State[k] >= 0 && mail.State[k] <= Neighbours.BACK && mail.Which[k] < 6 && mail.Until[k] >= 0 && mail.Until[k] < now + 100000); }
            s.nbS = s.nbW = s.nbF = null; s.nbU = null; mail.Load(s); Assert.IsTrue(mail.State.All(q => q == 0) && mail.Friendship.All(q => q == 0), "an older save"); mail.Until[2] = now + 5000; now -= 700000; ClockBack.Shift(town, null, 700000); Assert.AreEqual(now + 5000, mail.Until[2], "the phone's clock was set back");
        }

        [Test]
        public void EveryPresentIsWholeAndStaysInItsCell([NUnit.Framework.Range(0, 11)] int k)
        {
            var s = Souvenirs.LIST[k]; var p = new List<double>(); var n = new List<double>(); var c = new List<double>(); var t = new List<int>(); Souvenirs.Model(k, p, n, c, t); Assert.AreEqual(p.Count, n.Count); Assert.AreEqual(p.Count, c.Count); Assert.AreEqual(0, t.Count % 3); Assert.Less(p.Count / 3, 20000, s.Key); Assert.Less(t.Max(), p.Count / 3);
            double low = 9, high = -9; for (int i = 0; i < p.Count; i += 3)
            {
                Assert.LessOrEqual(Math.Abs(p[i]), .5, s.Key + " x"); Assert.LessOrEqual(Math.Abs(p[i + 2]), .5, s.Key + " z"); low = Math.Min(low, p[i + 1]); high = Math.Max(high, p[i + 1]); Assert.AreEqual(1, Math.Sqrt(n[i] * n[i] + n[i + 1] * n[i + 1] + n[i + 2] * n[i + 2]), 1e-3, s.Key + " normal"); for (int q = 0; q < 3; q++) Assert.IsTrue(c[i + q] >= 0 && c[i + q] <= 1, s.Key + " colour");
            }
            // step U1070: whoever put a present on a slope sees it stand in the ground, and its picture in the catalogue has just as many corners
            var deep = new List<double>(); Souvenirs.Model(k, deep, new List<double>(), new List<double>(), new List<int>(), Souvenirs.DEEP_IN); Assert.AreEqual(p.Count, deep.Count, s.Key); double under = 9; for (int i = 1; i < deep.Count; i += 3) under = Math.Min(under, deep[i]); Assert.Less(under, -.30, s.Key + " reaches deep enough"); Assert.Less(t.Count / 3, 24000, s.Key);
            Assert.Less(low, 0, "it stands in the ground, not on it"); Assert.Greater(high, .35, s.Key); Assert.Less(high, 1.3, s.Key); Assert.Less(s.Says.Length, 62); Assert.IsTrue(s.Says.EndsWith(".")); Assert.IsTrue(s.T <= byte.MaxValue && Souvenirs.Is(s.T) && !Statues.Is(s.T)); Assert.AreEqual(k, Souvenirs.Of(s.Key)); Assert.IsFalse(decor.Set.kinds.Any(d => d.t == s.T || d.k == s.Key));
        }

        [Test]
        public void APresentIsPutDownTurnedAndTakenBack()
        {
            Assert.IsFalse(Shelves.Of(decor, 1, true).Any(q => q.Name == Souvenirs.SHELF), "nothing was given yet"); Answer(2); Answer(2); Answer(2); Assert.AreEqual(1, decor.Rare("ks_globes")); Assert.AreEqual(1, decor.Rare("ks_lamp")); var shelf = Shelves.Of(decor, 1, true)[0]; Assert.AreEqual(Souvenirs.SHELF, shelf.Name); Assert.IsTrue(shelf.Fresh); Assert.AreEqual(2, shelf.Things.Count);
            int lamps = Evening.Lamps(land, -1).Count, c = Enumerable.Range(0, land.N).First(q => decor.Spot(q, 10) == ""); Assert.IsTrue(decor.Place(c, "ks_lamp")); Assert.AreEqual(0, decor.Rare("ks_lamp")); Assert.AreEqual(lamps + 1, Evening.Lamps(land, -1).Count, "it shines in the evening"); var one = Evening.Lamps(land, -1).Single(q => q[4] == c); Assert.IsTrue(decor.Turn(c)); var two = Evening.Lamps(land, -1).Single(q => q[4] == c);
            Assert.Greater(Math.Abs(one[0] - two[0]) + Math.Abs(one[2] - two[2]), .1, "its light hangs beside the post and turns with it"); StringAssert.Contains("соседи", decor.Lack("ks_lamp")); Assert.IsNull(Souvenirs.Give(decor, land, mail.Friendship), "there is one of each"); Assert.IsTrue(decor.Remove(c)); Assert.AreEqual(1, decor.Rare("ks_lamp"));
        }

        [Test]
        public void TheWorldsOfThePageKnowNothingOfThem()
        {
            var old = LandShape.FromWorld(JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world").text)); Assert.Less(old.ArtRevision, 455); var theirs = new Decor(JsonUtility.FromJson<DecorSet>(Resources.Load<TextAsset>("TerraMir/decor").text), old, lands, town);
            Assert.IsFalse(theirs.Kinds.ContainsKey("ks_anchor")); Assert.IsNull(Souvenirs.Give(theirs, old, new[] { 10, 10, 10 })); Assert.IsFalse(Shelves.Of(theirs, 1, true).Any(q => q.Name == Souvenirs.SHELF));
        }
    }
}
