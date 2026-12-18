using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class Campaign455Tests
    {
        Construction OpenTown()
        {
            var json = Resources.Load<TextAsset>("TerraMir/world-u455");
            Assert.IsNotNull(json);
            var world = JsonUtility.FromJson<WorldData>(json.text);
            var land = LandShape.FromWorld(world);
            var lands = Lands.FromWorld(world, land);
            var works = new Earthworks(land, lands, new LandSurface(land));
            return new Construction(land, lands, works);
        }

        [Test] public void OccupiedVenueSlotsIncludeUnfinishedBuildings()
        {
            var town = OpenTown();
            var campaign = town.Campaign;
            campaign.Stage = 1;
            var song = IslandCampaign.Venue("songcourt");
            town.List.Add(new Building { T = song.Key, Done = true });
            town.List.Add(new Building { T = "ringyard", Done = false });
            Assert.AreEqual(2, campaign.Used);
            Assert.IsNotEmpty(campaign.VenueLock(song));
            campaign.Stage = 2;
            Assert.IsEmpty(campaign.VenueLock(song));
            town.List.RemoveAt(1);
            Assert.AreEqual(1, campaign.Used);
        }

        [Test] public void OfflineVenueEarningsCapAndCanOnlyBeCollectedOnce()
        {
            var town = OpenTown();
            var building = new Building { T = "dyefair", Lvl = 2, VenueSince = 10000, Done = true };
            town.List.Add(building);
            town.NowSeconds = () => 20000;
            var before = town.Stock.Coins;
            Assert.AreEqual(54, town.Campaign.Collect(building));
            Assert.AreEqual(before + 54, town.Stock.Coins);
            Assert.AreEqual(6, town.Stock.Cloth);
            Assert.AreEqual(0, town.Campaign.Collect(building));
        }

        [Test] public void ReturnNoteSumsWhatTheTillsHold()
        {
            var town = OpenTown();
            town.List.Add(new Building { T = "dyefair", Lvl = 2, VenueSince = 10000, Done = true });
            town.NowSeconds = () => 20000;
            int held = town.Campaign.Waiting(20000);
            Assert.AreEqual(54, held);
            Assert.AreEqual("Пока вас не было, в кассах досуга набралось 54 монеты, одна касса полна. Заберите выручку во вкладке «Досуг»",
                IslandCampaign.AwayNote(held, town.Campaign.FullVenues(20000)));
            Assert.AreEqual("", IslandCampaign.AwayNote(0, 0));
            Assert.AreEqual("Пока вас не было, в кассах досуга набралось 54 монеты, одна касса полна, в банке марок: 2. Заберите выручку во вкладке «Досуг»",
                IslandCampaign.AwayNote(54, 1, 2));
            Assert.AreEqual("Пока вас не было, в портовом банке готово марок: 1. Заберите их у банка", IslandCampaign.AwayNote(0, 0, 1));
            Assert.AreEqual("", IslandCampaign.AwayNote(0, 0, 0));
            Assert.AreEqual("монета", IslandCampaign.CoinWord(21));
            Assert.AreEqual("монет", IslandCampaign.CoinWord(12));
            Assert.AreEqual("монет", IslandCampaign.CoinWord(115));
            town.Campaign.Collect(town.List[town.List.Count - 1]);
            Assert.AreEqual(0, town.Campaign.Waiting(20000));
        }

        [Test] public void CollectAllEmptiesEveryTill()
        {
            var town = OpenTown();
            town.List.Add(new Building { T = "dyefair", Lvl = 2, VenueSince = 10000, Done = true });
            town.List.Add(new Building { T = "dyefair", Lvl = 1, VenueSince = 10000, Done = true });
            town.NowSeconds = () => 20000;
            Assert.AreEqual(2, town.Campaign.Ready(20000));
            int held = town.Campaign.Waiting(20000), before = town.Stock.Coins;
            Assert.AreEqual(81, held);
            Assert.AreEqual(held, town.Campaign.CollectAll());
            Assert.AreEqual(before + held, town.Stock.Coins);
            Assert.AreEqual(0, town.Campaign.Ready(20000));
        }

        // U509: amber and the shop
        [Test] public void AmberBuysGoods()
        {
            var town = OpenTown();
            long now = 500000; town.NowSeconds = () => now;
            Assert.AreEqual(AmberShop.StartAmber, town.Stock.Amber);
            int coins = town.Stock.Coins;
            Assert.IsNotNull(AmberShop.Buy(town, "coins"));
            Assert.AreEqual(coins + 25, town.Stock.Coins);
            Assert.AreEqual(0, town.Stock.Amber);
            Assert.AreEqual("не хватает 6", AmberShop.Why(town, AmberShop.Good("crate")));
            Assert.IsNull(AmberShop.Buy(town, "crate"));
            Assert.IsTrue(AmberShop.AdAmberGift(town));
            Assert.AreEqual(AmberShop.AdAmber, town.Stock.Amber);
            AmberShop.TestPurchase(town);
            Assert.AreEqual("нет строек", AmberShop.Why(town, AmberShop.Good("finish")));
            var b = new Building { T = "school", I = 5, J = 5, BuildSince = now - 3600 };
            town.List.Add(b);
            Assert.AreEqual(6, AmberShop.Price(town, AmberShop.Good("finish")));   // 3 h left: 6 half-hours
            int amber = town.Stock.Amber;
            Assert.IsNotNull(AmberShop.Buy(town, "finish"));
            Assert.IsTrue(b.Done);
            Assert.AreEqual(amber - 6, town.Stock.Amber);
            Assert.IsNotNull(AmberShop.Buy(town, "boost"));
            Assert.AreEqual(4 * 3600, town.OutputBoostLeft);
            Assert.AreEqual("уже идёт", AmberShop.Why(town, AmberShop.Good("boost")));
            int wood = town.Stock.Wood;
            Assert.IsNotNull(AmberShop.Buy(town, "crate"));
            Assert.AreEqual(wood + 20, town.Stock.Wood);
            Assert.IsTrue(AmberShop.BuyStarter(town));
            Assert.IsFalse(AmberShop.BuyStarter(town), "once only");
            int am = town.Stock.Amber;   // U512: the daily gift
            Assert.IsTrue(AmberShop.TakeGift(town));
            Assert.IsFalse(AmberShop.TakeGift(town), "once a day");
            now += 86400;
            Assert.IsTrue(AmberShop.TakeGift(town));
            Assert.AreEqual(am + 2, town.Stock.Amber);
            Assert.AreEqual(wood + 40, town.Stock.Wood);
        }

        // U515: the hall's panel names the campaign stage
        [Test] public void HallNamesTheStage()
        {
            var town = OpenTown();
            town.Campaign.Stage = 2;
            StringAssert.StartsWith("Этап «Поселковая площадь», 2 из 4 · Склад ", town.Info(new Building { T = "hall", I = 5, J = 5, Done = true }));
            town.Stock.Wood = 34;   // U516: the store says what is in it
            StringAssert.Contains(". Сейчас: дерево 34, камень ", town.Info(new Building { T = "store", I = 5, J = 5, Done = true }));
        }

        // U508: an ad doubles the tills once and counts against the day's ads
        [Test] public void AnAdDoublesTheTills()
        {
            var town = OpenTown();
            town.List.Add(new Building { T = "dyefair", Lvl = 2, VenueSince = 10000, Done = true });
            town.List.Add(new Building { T = "dyefair", Lvl = 1, VenueSince = 10000, Done = true });
            town.NowSeconds = () => 20000;
            int before = town.Stock.Coins;
            Assert.AreEqual(162, town.Campaign.CollectAllDoubled());
            Assert.AreEqual(before + 162, town.Stock.Coins);
            Assert.AreEqual(Construction.AdsPerDay - 1, town.AdsLeft);
            Assert.AreEqual(0, town.Campaign.CollectAllDoubled(), "empty tills: no ad spent");
            Assert.AreEqual(Construction.AdsPerDay - 1, town.AdsLeft);
        }

        [Test] public void VenueSaysWhenTheNextFestivalComes()
        {
            var town = OpenTown();
            var v = IslandCampaign.Venue("dyefair");
            var b = new Building { T = "dyefair", Lvl = 1, VenueSince = 10000, Done = true };
            town.List.Add(b);
            long now = 10000 + v.Minutes * 60 + 61;
            Assert.AreEqual(v.Minutes - 1, town.Campaign.NextIn(b, now));
            Assert.AreEqual("Следующий праздник через " + (v.Minutes - 1) + " мин.", town.Campaign.NextText(b, now));
            Assert.AreEqual(0, town.Campaign.NextIn(b, 20000));
            Assert.AreEqual("Касса полна: доход стоит, заберите выручку.", town.Campaign.NextText(b, 20000));
        }

        [Test] public void LeisureListMarksUpgrades()
        {
            Assert.AreEqual(" · ×2", IslandCampaign.LevelTag(2, 0));
            Assert.AreEqual(" · можно улучшить", IslandCampaign.LevelTag(1, IslandCampaign.FestivalUpgrade));
            Assert.AreEqual("", IslandCampaign.LevelTag(1, IslandCampaign.FestivalUpgrade - 1));
        }

        [Test] public void MonumentTagsSayWhatCanBeStudied()
        {
            var town = OpenTown();
            var site = IslandCampaign.Wonders[0];
            town.Lands.Open[site.Region] = false;
            Assert.AreEqual("", town.Campaign.WonderTag(0));
            town.Lands.Open[site.Region] = true;
            town.Stock.Coins = site.Fee - 1;
            Assert.AreEqual(" · нужно " + site.Fee + " монет", town.Campaign.WonderTag(0));
            town.Stock.Coins = site.Fee;
            Assert.AreEqual(" · можно исследовать", town.Campaign.WonderTag(0));
            Assert.AreEqual(0, town.Campaign.KnownCount);
            Assert.IsTrue(town.Campaign.Study(0));
            Assert.AreEqual(" · изучено", town.Campaign.WonderTag(0));
            Assert.AreEqual(1, town.Campaign.KnownCount);
        }

        [Test] public void DemolishingAVenueEmptiesItsTillFirst()
        {
            var town = OpenTown();
            var b = new Building { T = "dyefair", Lvl = 2, VenueSince = 10000, Done = true };
            town.List.Add(b);
            town.NowSeconds = () => 20000;
            int before = town.Stock.Coins;
            Assert.IsTrue(town.Demolish(b));
            Assert.AreEqual(before + 54, town.Stock.Coins);
        }

        [Test] public void FestivalGoalCountsFoodAndSeals()
        {
            var town = OpenTown();
            town.Stock.Food = 5; town.Stock.Seals = 3;
            StringAssert.EndsWith("еда 5/12  ·  марки 2/2", town.Campaign.FestivalGoal());
        }

        // U471: a charter boat says exactly what is short
        [Test] public void CharterSaysWhatIsShort()
        {
            var town = OpenTown();
            town.Campaign.Stage = 2;
            int c = 0; while (town.Lands.Hidden(c)) c++;   // any cell out of the clouds
            town.List.Add(new Building { T = "pier", I = c % town.Land.W, J = c / town.Land.W, Done = true });
            var voyage = new Voyage(town.Land, town.Lands, town, town.Stock, null);
            int k = voyage.NextLand(), fare = voyage.Fare(k);
            town.Stock.Coins = fare - 3; town.Stock.Food = 4;
            Assert.AreEqual("Нужно " + fare + " монет и 4 еды · не хватает 3 монет", voyage.CharterReason(k));
            town.Stock.Coins = fare; town.Stock.Food = 1;
            Assert.AreEqual("Нужно " + fare + " монет и 4 еды · не хватает 3 еды", voyage.CharterReason(k));
            town.Stock.Coins = fare - 1;
            Assert.AreEqual("Нужно " + fare + " монет и 4 еды · не хватает 1 монеты и 3 еды", voyage.CharterReason(k));
            town.Stock.Food = 4; town.Stock.Coins = fare;
            Assert.AreEqual("", voyage.CharterReason(k));
        }

        [Test] public void IslandsTabCountsHousesPerLand()
        {
            var town = OpenTown();
            int c = 0; while (town.Land.Region[c] != 0) c++;
            town.List.Add(new Building { T = "house", I = c % town.Land.W, J = c / town.Land.W, Done = true });
            town.List.Add(new Building { T = "house", I = c % town.Land.W, J = c / town.Land.W, Done = false });
            Assert.AreEqual(1, town.Campaign.HousesOn(0));
            Assert.AreEqual(" · домов: 1 · строится: 1", town.Campaign.LandTag(0));
            Assert.AreSame(town.List[town.List.Count - 1], town.Campaign.FirstSite(0));
        }

        [Test] public void PlayTimeShowsHours()
        {
            Assert.AreEqual("59 мин", IslandCampaign.PlayTime(59 * 60 + 30));
            Assert.AreEqual("1 ч 25 мин", IslandCampaign.PlayTime(85 * 60));
        }

        // U499: campaign sites run on the clock and can be sped up
        [Test] public void CampaignSitesRunOnTheClockAndCanBeSpedUp()
        {
            var town = OpenTown();
            long now = 100000; town.NowSeconds = () => now;
            Assert.AreEqual(600, Construction.TimerSeconds("lumber"));
            Assert.AreEqual(14400, Construction.TimerSeconds("school"));
            var b = new Building { T = "school", I = 5, J = 5 };
            town.List.Add(b);
            Assert.IsFalse(town.AddWork(b, .1));
            Assert.AreEqual(now, b.BuildSince);
            now += 7200;
            town.TickClocks();
            Assert.AreEqual(.5, b.Prog, 1e-9);
            Assert.AreEqual(7200, town.LeftSeconds(b));
            Assert.AreEqual(12, town.SkipCost(b));
            Assert.AreEqual("2 ч", Construction.LeftText(7200));
            Assert.AreEqual("1 ч 30 мин", Construction.LeftText(5400));
            Assert.AreEqual("15 мин", Construction.LeftText(900));
            Assert.IsTrue(town.AdBoost(b));
            Assert.AreEqual(5400, town.LeftSeconds(b));
            Assert.AreEqual(Construction.AdsPerDay - 1, town.AdsLeft);
            now += 5400;
            town.TickClocks();
            Assert.IsTrue(b.Done);

            var c = new Building { T = "school", I = 9, J = 5 };
            town.List.Add(c);
            town.AddWork(c, .1);
            town.Stock.Coins = 23;
            Assert.AreEqual(24, town.SkipCost(c));
            Assert.IsFalse(town.Skip(c));
            town.Stock.Coins = 24;
            Assert.IsTrue(town.Skip(c));
            Assert.IsTrue(c.Done);
            Assert.AreEqual(0, town.Stock.Coins);
        }

        // U506: sites that finished while the game was closed share one toast
        [Test] public void SitesDoneTogetherShareOneToast()
        {
            var town = OpenTown();
            long now = 400000; town.NowSeconds = () => now;
            var said = new System.Collections.Generic.List<string>();
            town.Toast += (m, bad) => said.Add(m);
            town.List.Add(new Building { T = "lumber", I = 5, J = 5, BuildSince = now - 700 });
            town.List.Add(new Building { T = "lumber", I = 9, J = 5, BuildSince = now - 900 });
            town.TickClocks();
            Assert.IsTrue(town.List[0].Done && town.List[1].Done);
            Assert.AreEqual(1, said.Count);
            StringAssert.StartsWith("Достроено: ", said[0]);
        }

        // U501: an hour of double output for coins or an ad
        [Test] public void OutputBoostDoublesGatheringForAnHour()
        {
            var town = OpenTown();
            long now = 200000; town.NowSeconds = () => now;
            Assert.AreEqual(3, town.Boosted("wood", 3));
            town.Stock.Coins = 9;
            Assert.IsFalse(town.BuyOutputBoost());
            town.Stock.Coins = 10;
            Assert.IsTrue(town.BuyOutputBoost());
            Assert.AreEqual(0, town.Stock.Coins);
            Assert.AreEqual(6, town.Boosted("wood", 3));
            StringAssert.StartsWith("Добыча ×2 · Работники", town.Info(new Building { T = "lumber", I = 5, J = 5, Done = true }));   // U513
            Assert.AreEqual(1, town.Boosted("cloth", 1));
            Assert.IsTrue(town.AdOutputBoost());
            Assert.AreEqual(7200, town.OutputBoostLeft);
            Assert.AreEqual(Construction.AdsPerDay - 1, town.AdsLeft);
            Assert.IsTrue(town.AdOutputBoost()); Assert.IsTrue(town.AdOutputBoost());
            Assert.IsFalse(town.CanBoostOutput, "four hours at most");
            now += 4 * 3600;
            Assert.IsFalse(town.OutputBoosted);
            Assert.AreEqual(3, town.Boosted("food", 3));
        }

        [Test] public void OpeningAnIslandRevealsItsSingleReward()
        {
            var town = OpenTown();
            town.Stock.Coins = 20;
            var site = IslandCampaign.Wonders[0];
            Assert.AreEqual(site.Region, town.Land.Region[town.Land.Idx(site.X, site.Z)]);
            Assert.IsFalse(town.Campaign.Study(0));
            town.Lands.Open[site.Region] = true;
            Assert.IsTrue(town.Campaign.Study(0));
            Assert.AreEqual(20 - site.Fee + site.Prize, town.Stock.Coins);
            Assert.AreEqual(site.Marks, town.Stock.Seals);
            Assert.IsFalse(town.Campaign.Study(0));
        }

        [Test] public void FullDepthUnlocksOnThirdMilestone()
        {
            var town = OpenTown();
            var cell = System.Array.FindIndex(town.Lands.CoastDist, d => d == 4);
            Assert.GreaterOrEqual(cell, 0);
            town.Campaign.Stage = 2;
            Assert.IsNotEmpty(town.Campaign.EarthLock(cell, -3));
            town.Campaign.Stage = 3;
            Assert.IsEmpty(town.Campaign.EarthLock(cell, -3));
        }

        // U456: in a campaign world the panel of a building site says why it is or is not moving
        [Test] public void AStalledSiteSaysWhy()
        {
            var town = OpenTown();
            Assert.IsTrue(town.Campaign.Active);
            var b = new Building { T = "house", I = 10, J = 10, Prog = .4 };
            Assert.AreEqual("Строится: 40%", town.Info(b));   // no residents wired: nothing to say
            town.Folk = new Folk(town.Land, town.Lands, 30, 30, 7, town.Stock) { Sites = town };
            Assert.AreEqual("Строится: 40%" + Construction.WHY_NOFREE, town.Info(b));
            b.Nb = 1;
            Assert.AreEqual("Строится: 40% · строителей 1 из 2", town.Info(b));
            b.LocalCrew = true;
            Assert.AreEqual("Строится: 40%" + Construction.WHY_CREW, town.Info(b));
            b.Done = true;
            Assert.AreEqual("", town.SiteWhy(b));
        }

        // U457: the campaign panel lists what the next stage still lacks
        [Test] public void TheNextStageSaysWhatIsMissing()
        {
            var town = OpenTown();
            Assert.AreEqual("Ещё нужно: 1 дом", town.Campaign.Missing());
            town.Campaign.Stage = 1;
            Assert.AreEqual("Ещё нужно: 3 дома, готовый дом лесорубов, готовая хижина собирателя, 5 мин в поселении", town.Campaign.Missing());
            town.Campaign.Stage = 3;
            StringAssert.Contains("два готовых места досуга", town.Campaign.Missing());
            town.Campaign.Stage = 4;
            Assert.AreEqual("", town.Campaign.Missing());
        }

        // U458: a leisure place with a full till (three festivals) is counted, and the panel says what to do
        [Test] public void FullTillsAreCounted()
        {
            var town = OpenTown();
            town.List.Add(new Building { T = "songcourt", Done = true, VenueSince = 1000 });
            town.List.Add(new Building { T = "ringyard", Done = true, VenueSince = 1000 });
            town.NowSeconds = () => 1000 + 2 * 60 * 3;   // songcourt: 2 min a festival, so full; ringyard: 3 min, 2 of 3
            Assert.AreEqual(1, town.Campaign.FullVenues(town.NowSeconds()));
            StringAssert.StartsWith("Касса одного места досуга полна", IslandCampaign.FullNote(1));
            Assert.AreEqual("", IslandCampaign.FullNote(0));
        }

        // U459: a greyed-out campaign button says how many coins are missing
        [Test] public void ShortCoinsAreNamed()
        {
            var town = OpenTown();
            town.Stock.Coins = 9;
            Assert.AreEqual(" · не хватает 5", town.Campaign.CoinsShort(14));
            Assert.AreEqual("", town.Campaign.CoinsShort(9));
        }

        // U460: the next-step card says when the chapter's building site stands still
        [Test] public void TheCardSaysASiteStandsStill()
        {
            var town = OpenTown();
            var works = town.Works;
            town.Folk = new Folk(town.Land, town.Lands, 30, 30, 7, town.Stock) { Sites = town };
            town.List.Add(new Building { T = "house", I = 10, J = 10, Prog = .25 });
            Guide.Card(works, town, out string label, out string line);
            Assert.AreEqual("СТРОЙКА СТОИТ", label);
            StringAssert.EndsWith("25% · нет свободных жителей", line);
            town.List[0].Nb = 1;
            Guide.Card(works, town, out label, out line);
            Assert.AreEqual("ИДЁТ СТРОЙКА", label);
            long now = 300000; town.NowSeconds = () => now;   // U503: once the clock runs, the card says how long is left
            town.List[0].BuildSince = now - 60;
            Guide.Card(works, town, out label, out line);
            StringAssert.Contains(" · осталось ", line);
        }

        // U461: a finished workplace nobody works at says why
        [Test] public void AnIdleWorkplaceSaysWhy()
        {
            var town = OpenTown();
            var lumber = new Building { T = "lumber", I = 10, J = 10, Done = true, Prog = 1 };
            town.List.Add(lumber);
            Assert.AreEqual("", town.IdleWhy(lumber));   // no residents wired
            town.Folk = new Folk(town.Land, town.Lands, 30, 30, 7, town.Stock) { Sites = town };
            StringAssert.Contains(Construction.IDLE_NOFREE, town.Info(lumber));
        }

        // U462: reaching a stage says what it opens
        [Test] public void ANewStageSaysWhatItOpens()
        {
            var town = OpenTown();
            string said = null;
            town.Toast += (m, bad) => said = m;
            town.List.Add(new Building { T = "house", I = 10, J = 10, Done = true, Prog = 1 });
            town.Campaign.Advance();
            Assert.AreEqual(1, town.Campaign.Stage);
            Assert.AreEqual("Первые соседи · монеты +4, янтарь +3. Открыто: " + IslandCampaign.Unlocks(1), said);
            Assert.AreEqual("", IslandCampaign.Unlocks(5));
        }

        // U463: the build menu says what a kind still lacks
        [Test] public void TheMenuSaysWhatIsShort()
        {
            var town = OpenTown();
            town.Stock.Wood = 1;
            Assert.AreEqual("ещё 3 дерева", town.ShortText("house"));
            town.Stock.Wood = 4;
            Assert.AreEqual("", town.ShortText("house"));
        }
    }
}
