// Step U708: the journal for the campaign's sheet of cards. In the campaign the lands are opened by boat and the goals are reached in any order, but the page
// counts them one after another: whoever had not bridged the strait to the island behind the clouds stood at «4 из 14» for ever, and with it the
// notebook of sightings and the residents' wishes stayed closed. Here every goal counts when it is reached, and those two open with the second stage.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed partial class Journal
    {
        bool InCampaign => sites != null && sites.Campaign.Active;

        // the notebook and the wishes are open: the page's seventh goal, or the campaign's second stage
        public bool Settled => GoalIdx() >= WISH_FROM || InCampaign && sites.Campaign.Stage >= 2;

        public bool GoalDone(int k) => GDone[k] || Goals[k].D();
        public int GoalsDone() { int gi = GoalIdx(); if (!InCampaign) return gi; int n = 0; for (int k = 0; k < Goals.Length; k++) if (GoalDone(k)) n++; return n; }

        // the campaign's part of Check(): a goal reached out of turn is kept and told as well
        void Reached(bool tell)
        {
            for (int k = 0; k < Goals.Length; k++) if (!GDone[k] && Goals[k].D()) { GDone[k] = true; Version++; if (tell) GoalReached?.Invoke("Цель выполнена: «" + Goals[k].T + "»"); }
        }

        // why a goal cannot be worked at yet, "" when it can
        public string Why(int k)
        {
            switch (k)
            {
                case 0: case 1: return Low(sites.LockReason("house"));
                case 2: return Low(sites.LockReason("lumber"));
                case 3: return Low(sites.LockReason("gather"));
                case 6: return Low(sites.LockReason("sawmill"));
                case 7: return Better(b => b.T == "house" && b.Lvl < 2, "сначала постройте жилой дом");
                case 8: return Better(b => b.T != "house", "сначала постройте дом лесорубов");
                case 9: return lands.Found ? "" : "сначала проложите путь к острову за облаками";
                case 10: return Low(sites.LockReason("explorer"));
                case 11: return HasB("explorer") ? "" : "сначала постройте дом исследователей";
                case 12: return lands.FoundC ? "" : "сначала откройте землю на востоке";
                default: return "";
            }
        }
        static string Low(string s) => string.IsNullOrEmpty(s) ? "" : char.ToLowerInvariant(s[0]) + s.Substring(1);
        // a building that can be made better and paid for; or what the cheapest lacks
        string Better(Predicate<Building> fits, string none)
        {
            string lack = null; foreach (var b in sites.List) { if (b.Ruin || !b.Done || !fits(b)) continue; var up = Construction.UpCost(b); if (up == null) continue; string s = sites.Lack(up[0], up[1], up[2]); if (s == "") return ""; if (lack == null || s.Length < lack.Length) lack = s; }
            return lack == null ? none : Low(lack);
        }

        // what can be done now, then what must wait, then what is done
        public List<int> GoalOrder() { var L = new List<int>(); for (int k = 0; k < Goals.Length; k++) L.Add(k); int R(int k) => GoalDone(k) ? 2 : Why(k) == "" ? 0 : 1; var r = L.ConvertAll(R); L.Sort((a, b) => r[a] != r[b] ? r[a] - r[b] : a - b); return L; }
        // the deeds nearest to their end first, the done ones last
        public List<int> DeedOrder()
        {
            CheckDeeds(); var L = new List<int>(); for (int k = 0; k < Deeds.Length; k++) L.Add(k); double P(int k) => DDone[k] ? -1 : DeedVals[k] / (double)Deeds[k].N;
            L.Sort((a, b) => { int c = P(b).CompareTo(P(a)); return c != 0 ? c : a - b; }); return L;
        }

        // the next goal after the one before that can be worked at, for the line «Пока ждёте»; the first four are the guide's own
        public int GoalAfter(int before) { for (int n = 1; n <= Goals.Length; n++) { int k = (Math.Max(0, before) + n) % Goals.Length; if (k >= 4 && !GoalDone(k) && Why(k) == "") return k; } return -1; }

        // the pictures of the rows: a building of Construction.Kinds or a decoration; after «@» a sign of Core/Glyphs, after «%» a find (its set and place)
        public static readonly string[] GOAL_PIC = { "house", "house", "lumber", "gather", "jetty", "lantern", "sawmill", "house", "lumber", "mill", "explorer", "jetty", "oldq", "fountain" };
        public static readonly string[] DEED_PIC =
        {
            "house", "fountain", "lantern", "jetty", "barrel", "lumber", "bayAttic", "tools", "@people", "barrow", "shadoof", "rowan", "mailbox", "light", "carousel", "sundial", "%13", "%42", "obs", "shipyard", "boat", "@land1", "manor",
            "school", "stable", "@land4", "terem", "nhall", "boats", "bench", "flower", "@build", "@land6", "@land5", "apiary", "@land8", "@land7"
        };
        public static readonly string[] FIND_PIC = { "portbank", "vase", "fishrack", "birdhouse", "quarry" };
        // «медная монета, ?, монета с короной, ?»
        public string FindItems(int s) { var got = new string[4]; for (int i = 0; i < 4; i++) got[i] = (Finds[s] >> i & 1) != 0 ? FINDS[s].Items[i] : "?"; return string.Join(", ", got); }
        public int FindCount(int s) => Bits(Finds[s]);
    }
}
