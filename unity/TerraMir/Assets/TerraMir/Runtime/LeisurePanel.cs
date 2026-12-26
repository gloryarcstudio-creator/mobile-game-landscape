// Step U705: the «Досуг» tab. Each venue is a card with its picture, its till of three festivals filling up, and one button: the coins that are ready,
// or the better venue they can pay for. Below them what can still be built. It was a list of lines and like buttons, two touches from any coin.
using System;
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        GUIStyle venueName, venueNote, venueCost; float venueU;

        void LeisureTab(float wide, float u, Action<string, bool> line, Func<string, bool, bool> action)
        {
            if (venueName == null || venueU != u)
            {
                venueU = u; venueName = new GUIStyle(label) { fontSize = Mathf.RoundToInt(13 * u), font = Lettering.Strong, fontStyle = Lettering.Fat, alignment = TextAnchor.MiddleCenter, wordWrap = false };
                venueNote = new GUIStyle(venueName) { font = null, fontStyle = FontStyle.Normal }; venueCost = new GUIStyle(btn) { fontSize = Mathf.RoundToInt(13 * u) }; venueCost.padding = new RectOffset(2, 2, venueCost.padding.top, venueCost.padding.bottom);
            }
            var town = View.Sites; var campaign = town.Campaign; long now = town.NowSeconds(); int ready = campaign.Ready(now), coins = campaign.Waiting(now), free = campaign.Slots - campaign.Used;
            // step U879: before the first house «0 из 0» and an empty sheet said nothing: what will stand here is shown at once
            bool any = campaign.Slots > 0; line(any ? "Места досуга: " + campaign.Used + " из " + campaign.Slots : "Что здесь появится", true);
            line(any ? "Касса копит три праздника, даже когда игра закрыта." + (coins > 0 ? " Роликов на сегодня: " + town.AdsLeft + "." : "") : "Здесь отдыхают и платят монетами. Начните с первого дома.", false);
            if (coins > 0)      // step U932: side by side, the one that is always there in the colour of what is to be pressed
            {
                GUILayout.Space(5 * u); var row = GUILayoutUtility.GetRect(wide, 42 * u, GUILayout.Width(wide)); bool every = ready >= 2; float half = (wide - 8 * u) / 2, x = row.x;
                if (every) { bool all = Key(new Rect(x, row.y, half, row.height), "coin", "Забрать всё · " + coins, true, true, true); x += half + 8 * u; if (all) { int got = campaign.CollectAll(); View.SaveNow(); Toast("Выручка собрана: +" + got + " " + IslandCampaign.CoinWord(got), false, 2.6f); } }   // step U465
                if (Key(new Rect(x, row.y, every ? half : wide, row.height), "news", "×2 за рекламу · " + 2 * coins, false, town.AdsLeft > 0, true)) { int got = campaign.CollectAllDoubled(); if (got > 0) { View.SaveNow(); Toast("Выручка удвоена: +" + got + " " + IslandCampaign.CoinWord(got), false, 2.6f); } }
            }
            GUILayout.Space(8 * u);
            var built = town.List.FindAll(b => IslandCampaign.Venue(b.T) != null && !b.Ruin); Cards(built.Count, wide, u, (k, r) => VenueCard(built[k], r, u, now));
            if (free > 0 || !any)
            {
                if (any) line(built.Count > 0 ? "Можно построить ещё: " + free : "Что построить", true); GUILayout.Space(4 * u);
                Cards(IslandCampaign.Venues.Length, wide, u, (k, r) => OfferCard(IslandCampaign.Venues[k], r, u));
            }
            else if (campaign.Stage < 4) line("На следующем этапе откроются ещё два места.", false);
        }

        // so many cards in rows as wide as the sheet
        void Cards(int n, float wide, float u, Action<int, Rect> card)
        {
            float gap = 8 * u, high = 146 * u; int across = Mathf.Max(2, Mathf.FloorToInt((wide + gap) / (138 * u + gap))); float w = (wide - gap * (across - 1)) / across;
            for (int k = 0; k < n; k += across)
            {
                var row = GUILayoutUtility.GetRect(wide, high, GUILayout.Width(wide)); for (int q = 0; q < across && k + q < n; q++) card(k + q, new Rect(row.x + q * (w + gap), row.y, w, high)); GUILayout.Space(gap);
            }
        }

        // the paper, the picture and the name: true when they are touched
        bool CardTop(string kind, string name, Rect r, float u, bool faint)
        {
            GUI.Box(r, GUIContent.none, hintStyle); var was = GUI.color; if (faint) GUI.color = Pale(.45f);
            var pic = sites != null ? sites.Preview(kind) : null; if (pic != null) GUI.DrawTexture(new Rect(r.center.x - 41 * u, r.y - 5 * u, 82 * u, 82 * u), pic);       // the picture has air around the model
            int size = Lettering.Fit(venueName, name, r.width - 10 * u, .8f); GUI.Label(new Rect(r.x, r.y + 68 * u, r.width, 20 * u), name, venueName); venueName.fontSize = size; GUI.color = was;
            return GUI.Button(new Rect(r.x, r.y, r.width, 88 * u), GUIContent.none, GUIStyle.none);
        }

        void Bar(Rect r, float part) { GUI.Box(r, GUIContent.none, trough); if (part > 0) GUI.Box(new Rect(r.x, r.y, Mathf.Max(r.height, r.width * Mathf.Min(1, part)), r.height), GUIContent.none, part >= 1 ? whole : filled); }

        void VenueCard(Building b, Rect r, float u, long now)
        {
            var town = View.Sites; var campaign = town.Campaign; var v = IslandCampaign.Venue(b.T);
            if (CardTop(b.T, v.Name, r, u, !b.Done)) { campaignOpen = false; selB = b; Rig.FlyTo(b.I + 1, b.J + 1, 18); return; }
            var low = new Rect(r.x + 6 * u, r.yMax - 42 * u, r.width - 12 * u, 36 * u); var bar = new Rect(r.x + 12 * u, r.y + 91 * u, r.width - 24 * u, 7 * u);
            if (!b.Done) { Bar(bar, (float)b.Prog); GUI.Label(low, b.BuildSince > 0 ? "осталось " + Construction.LeftText(town.LeftSeconds(b)) : "ждёт строителей", venueNote); return; }
            if (b.Lvl >= 2) GUI.Label(new Rect(r.xMax - 36 * u, r.y + 4 * u, 32 * u, 20 * u), "×2", venueName);
            double full = campaign.Filled(b, now); float seg = (bar.width - 8 * u) / 3; for (int q = 0; q < 3; q++) Bar(new Rect(bar.x + q * (seg + 4 * u), bar.y, seg, bar.height), (float)Math.Max(0, Math.Min(1, full - q)));
            int n = campaign.Batches(b, now), coins = n * v.Coins * b.Lvl;
            if (n > 0)
            {
                if (GUI.Button(low, "+" + coins + " " + IslandCampaign.CoinWord(coins), btnOn)) { int got = campaign.Collect(b); View.SaveNow(); if (got > 0) Toast("Выручка: +" + got + " " + IslandCampaign.CoinWord(got), false, 2.6f); }   // step U479
            }
            else if (b.Lvl == 1 && town.Stock.Coins >= IslandCampaign.FestivalUpgrade)
            {
                if (GUI.Button(low, "×2 · " + IslandCampaign.FestivalUpgrade + " монет", btn) && campaign.Improve(b)) { View.SaveNow(); Toast(v.Name + ": доход удвоен", false, 3f); }
            }
            else GUI.Label(low, "через " + Math.Max(1, campaign.NextIn(b, now)) + " мин", venueNote);
        }

        void OfferCard(FestivalVenue v, Rect r, float u)
        {
            var town = View.Sites; bool open = town.Campaign.VenueLock(v).Length == 0; string lack = open ? town.ShortText(v.Key) : "";
            bool hit = CardTop(v.Key, v.Name, r, u, !open); GUI.Label(new Rect(r.x, r.y + 86 * u, r.width, 18 * u), open ? v.Coins + " " + IslandCampaign.CoinWord(v.Coins) + (v.Goods == "" ? " за " : " и " + v.GoodsName + ", ") + v.Minutes + " мин" : "Откроется на этапе", venueNote);
            var low = new Rect(r.x + 6 * u, r.yMax - 42 * u, r.width - 12 * u, 36 * u);
            if (!open) { string stage = "«" + IslandCampaign.Chapters[v.Stage] + "»"; int size = Lettering.Fit(venueNote, stage, low.width); GUI.Label(low, stage, venueNote); venueNote.fontSize = size; return; }
            bool was = GUI.enabled; GUI.enabled = was && lack.Length == 0; hit = (Pictured ? GUI.Button(low, new GUIContent("", v.Name), venueCost) : GUI.Button(low, Construction.CostText(v.Key), venueCost)) || hit && lack.Length == 0; GUI.enabled = was; if (Pictured) { Ask(v.Key); Prices(low, true, lack.Length == 0 ? 1 : .6f); }
            if (hit) { campaignOpen = false; SetEarth(false); clearMode = false; SetBuild(true); buildTab = BuildTab.Town; ChooseKind(v.Key); }
        }
    }
}
