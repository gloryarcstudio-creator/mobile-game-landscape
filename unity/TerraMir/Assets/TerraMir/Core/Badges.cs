// Step U711: the signs over the buildings on the map in the campaign: the time left at a building site, the coins that wait in a till, the seals of the port
// bank. Before, only the next-step card told of a clock, and only of one; the rest had to be touched one after another. Step U717: the resident who asks for
// something looks out over the building it is for, and the trade ship at the pier shows what it brings; the page has a yellow pin over both.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Badge
    {
        public enum Of { Site, Waits, Coins, Seals, Wish, Ship }
        public Building B; public Of Kind; public string Text; public double Part;   // Part: how far the building or how full the till is, 0..1
        public int Who = -1; public string Pic = "";   // the resident who asks; or the picture: of the thing wished for, of the ship's rarity
    }

    public static class Badges
    {
        // coins and seals first: they are the ones to be touched, and what stands behind makes room for them
        public static void Fill(Construction town, List<Badge> to, Wish wish = null, Folk folk = null, TradeShip ship = null)
        {
            to.Clear(); if (!town.Campaign.Active) return; long now = town.NowSeconds(); int seals = town.ReadySeals(now), ready = 0;
            foreach (var b in town.List)
            {
                if (b.Ruin || town.Lands.Hidden(town.Land.Idx(b.I, b.J))) continue;
                if (!b.Done) { bool runs = b.BuildSince > 0; to.Add(new Badge { B = b, Kind = runs ? Badge.Of.Site : Badge.Of.Waits, Text = runs ? Construction.LeftText(Math.Max(1, town.LeftSeconds(b))) : b.Nb > 0 ? "строят" : "ждёт", Part = Math.Max(0, Math.Min(1, b.Prog)) }); continue; }
                int n = town.Campaign.Batches(b, now); Badge got = null;
                if (n > 0) got = new Badge { B = b, Kind = Badge.Of.Coins, Text = "+" + n * IslandCampaign.Venue(b.T).Coins * b.Lvl, Part = n / 3.0 };
                else if (b.T == "portbank" && seals > 0) got = new Badge { B = b, Kind = Badge.Of.Seals, Text = "+" + seals + (seals == 1 ? " марка" : " марки"), Part = seals / 2.0 };
                if (got != null) to.Insert(ready++, got);
            }
            var at = wish == null || wish.bt == "" ? null : town.List.Find(b => b.I == wish.i && b.J == wish.j && !b.Ruin);
            if (at != null)
            {
                int who = -1; for (int k = 0; folk != null && k < folk.People.Count && who < 0; k++) if (Folk.Name(k) == wish.who) who = k;
                to.Insert(ready++, new Badge { B = at, Kind = Badge.Of.Wish, Text = "", Who = who, Pic = wish.dk != "" ? wish.dk : "mailbox" });
            }
            if (ship != null && ship.St == "dock" && ship.Off != null && ship.Seen()) to.Insert(ready, new Badge { Kind = Badge.Of.Ship, Text = "", Pic = ship.Off.K });
        }
    }
}
