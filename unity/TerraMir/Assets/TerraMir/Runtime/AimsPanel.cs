// Step U706: the «Поселение» tab. The aims of the stage are rows: a picture, the name, a bar that fills, a tick when it is done and a button that leads to
// what is still to do. Before, they were a sentence, and the same sentence again with what is missing.
using System;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        GUIStyle aimName, aimNote, aimTick, aimHead; float aimU;

        void AimsTab(float wide, float u, Action<string, bool> line, Func<string, bool, bool> action)
        {
            var town = View.Sites; var campaign = town.Campaign; int full = campaign.FullVenues(town.NowSeconds()); var aims = campaign.FestivalHeld ? CampaignAims.After(town, View.Folk.Journal, View.Notebook) : CampaignAims.Of(town);
            // step U1291: what is asked for now and, beside it, the medals of the way; one that has been reached shows its page again
            Stagestyles(u); var head = GUILayoutUtility.GetRect(wide, 40 * u, GUILayout.Width(wide)); int at = campaign.FestivalHeld ? Milestones.FEAST : campaign.Stage; float step = 42 * u, from = head.xMax - 24 * u - step * (Milestones.FEAST - 1); string asks = campaign.FestivalHeld ? "Впереди свободная игра" : campaign.Stage < 4 ? "До этапа «" + IslandCampaign.Chapters[campaign.Stage + 1] + "»" : "Праздник архипелага";
            var words = new Rect(head.x + 2 * u, head.y, from - 26 * u - head.x, head.height); aimHead ??= new GUIStyle(headStyle); aimHead.fontSize = headStyle.fontSize; aimHead.wordWrap = false; aimHead.alignment = TextAnchor.MiddleLeft; aimHead.margin = new RectOffset(0, 0, 0, 0); aimHead.padding = new RectOffset(0, 0, 0, 0); Lettering.Fit(aimHead, asks, words.width, .7f); GUI.Label(words, asks, aimHead); Stageway(from, head.center.y, step, u, at, 9);
            for (int k = 1; k <= Mathf.Min(at, Milestones.FEAST); k++) if (GUI.Button(new Rect(from + (k - 1.5f) * step, head.y, step, head.height), GUIContent.none, GUIStyle.none)) Stagelook(k); if (campaign.FestivalHeld) line(campaign.NextGoal, false);
            GUILayout.Space(4 * u);
            foreach (var a in aims) { AimRow(a, GUILayoutUtility.GetRect(wide, 50 * u, GUILayout.Width(wide)), u); GUILayout.Space(6 * u); }
            if (campaign.Stage < 4) line("Награда: " + (campaign.Stage + 1) * 4 + " монет и " + AmberShop.StageAmber + " янтаря. Откроется: " + IslandCampaign.Unlocks(campaign.Stage + 1) + ".", false);
            else if (!campaign.FestivalHeld && action("Устроить праздник · 12 еды и 2 марки", campaign.CanCelebrate) && campaign.Celebrate()) View.SaveNow();
            if (full > 0) line(IslandCampaign.FullNote(full), false);
            GUILayout.Space(8 * u); line("Поселение", true);
            line("Жителей: " + View.Folk.People.Count + "   ·   свободных: " + View.Folk.FreeFolk() + (campaign.Stage < 4 ? "" : "   ·   домов: " + town.HouseN() + "   ·   в поселении: " + IslandCampaign.PlayTime(View.Folk.Journal.PlayT)), false);   // steps U493, U494
            line("Земля: " + EARTH[Mathf.Min(3, campaign.Stage)], false);
        }
        static readonly string[] EARTH = { "можно менять кромку мелководья. Первый дом откроет низкие террасы.", "можно менять низкие террасы и ближайшую кромку воды.", "можно менять средние террасы и три клетки от естественного берега.", "можно менять все слои и до пяти клеток от берега." };

        Texture AimPicture(string kind)
        {
            if (decorView == null) decorView = View.GetComponent<DecorView>() ?? UnityEngine.Object.FindFirstObjectByType<DecorView>();
            switch (kind)
            {
                case "goals": return AnyPicture("house"); case "deeds": return AnyPicture("barrow"); case "finds": return AnyPicture("%13"); case "places": return AnyPicture("&0"); case "book": return AnyPicture("telescope");      // step U853
                case "lands": return decorView != null ? decorView.Preview("boat") : null;
                case "wonders": return decorView != null ? decorView.Preview("statue") : null;
                case "time": return decorView != null ? decorView.Preview("sundial") : null;
                case "food": return decorView != null ? decorView.Preview("basket") : null;
                case "seals": return sites != null ? sites.Preview("portbank") : null;
                case "venue": return sites != null ? sites.Preview("songcourt") : null;
                default: return sites != null ? sites.Preview(kind) : null;
            }
        }

        void OpenBook() { OpenJournal(); if (View.Notebook == null) return; bookOpen = true; View.Notebook.Offer(true); bookGroup = -1; bookScroll = Vector2.zero; }

        // step U1236: where the lines «Пока ждёте» and «На досуге» lead: a trip, a cast, a pot, a look through the telescope
        public const string PLAYS = "TerraMir.Amusements";
        void Played(Amusements.Do what) { if (LandView.Freeplay(what) is int free && free >= 0) DayBegan((Freetime.What)free); if (View.Plays != null && View.Plays.Done(what)) { PlayerPrefs.SetString(PLAYS, View.Plays.Saved); PlayerPrefs.Save(); } }
        void PlayAt(Amusements.Do what, Building at)
        {
            if (what == Amusements.Do.Clay) { int c = PotterWheel(); if (c >= 0) SitAtWheel(c); return; }
            if (what == Amusements.Do.Tale) { HearFable(at); return; } if (what == Amusements.Do.Rings) { PlayRings(at); return; } if (what == Amusements.Do.Dinner) { PlayGrove(at); return; } if (what == Amusements.Do.Scarf) { PlayVats(at); return; } if (what == Amusements.Do.Stall) { PlayStall(at); return; } if (what == Amusements.Do.Ship) { PlayShip(at); return; } if (what == Amusements.Do.Walls) { PlayWalls(at); return; } if (what == Amusements.Do.Berries) { PlayBerries(-1); return; } if (what == Amusements.Do.Jam) { PlayJam(); return; } if (what == Amusements.Do.Sand) { PlaySand(); return; } if (what == Amusements.Do.Garland) { PlayGarland(); return; } if (what == Amusements.Do.Skim) { PlaySkim(); return; } if (what == Amusements.Do.Mow) { PlayMowing(); return; } if (what == Amusements.Do.Stones) { PlayStones(); return; } if (what == Amusements.Do.Skyfire) { PlaySkyfire(); return; } if (what == Amusements.Do.Honey) { PlayHoney(); return; } if (what == Amusements.Do.Cat) { PlayCat(); return; } if (what == Amusements.Do.Paint) { PlayArt(); return; } if (what == Amusements.Do.Dog) { PlayDog(); return; } if (what == Amusements.Do.Beacon) { PlayBeacon(); return; } if (what == Amusements.Do.Seek) { PlaySeek(); return; } if (what == Amusements.Do.Boat) { PlayBoat(); return; } if (what == Amusements.Do.Regatta) { PlayRegatta(); return; } if (what == Amusements.Do.Freesail) { PlayFreesail(); return; } if (what == Amusements.Do.Harp) { PlayHarp(); return; } if (what == Amusements.Do.Kite) { FlyKite(null); return; } if (what == Amusements.Do.Bed) { if (View.Beds == null) return; View.Beds.Calls(out int bed); if (bed >= 0) { View.PickedCell = bed; TendBed(bed); } return; }
            if (what == Amusements.Do.Log) { GoAboard(View.Plays.Tried(what)); return; } if (at == null) return; if (what == Amusements.Do.Bake) { LookIn(at); bakeAsks = 8; return; } if (what == Amusements.Do.Sail) SetOff(at); else if (what == Amusements.Do.Fly) Ascend(at); else if (what == Amusements.Do.Fish) CastOff(at); else { SeeYard(at); if (yard == null) return; YardStep(Campview.TUBE); OpenAfar(); }
        }

        // step U853: the next-step card after the feast leads to a goal, an old place, a deed or the notebook
        void DoOnward()
        {
            var o = View.Onward; if (o.Now == Onward.What.Goal) ShowGoal(o.K); else if (o.Now == Onward.What.Place) ToPlace(o.K); else if (o.Now == Onward.What.Deed) ShowDeed(o.Way); else if (o.Now == Onward.What.Book) OpenBook(); else if (o.Now == Onward.What.Letter) OpenLetters(); else if (o.Now == Onward.What.Peek || o.Now == Onward.What.Treat) LookIn(o.At); else if (o.Now == Onward.What.Play) PlayAt((Amusements.Do)o.K, o.At); else OpenJournal();
        }

        void AimRow(CampaignAim a, Rect r, float u)
        {
            string act = a.Done ? "" : a.Kind == "goals" || a.Kind == "deeds" || a.Kind == "finds" || a.Kind == "book" ? "Открыть" : a.Kind == "places" ? "Показать" : a.Site != null && a.Underway ? "Показать" : a.Kind == "venue" ? "Выбрать" : a.Kind == "lands" || a.Kind == "wonders" ? "На карту" : a.Kind == "time" || a.Kind == "food" || a.Kind == "seals" ? "" : "Построить";
            if (!SheetRow(r, AimPicture(a.Kind), a.Name, a.Done ? "" : a.Count + (a.Note != "" ? (a.Count != "" ? " · " : "") + a.Note : ""), (float)a.Part, act, true, a.Done, u)) return;
            if (a.Site != null && a.Underway) { campaignOpen = false; selB = a.Site; Rig.FlyTo(selB.I + 1, selB.J + 1, 18); }
            else if (a.Kind == "goals" || a.Kind == "deeds" || a.Kind == "finds") { campaignOpen = false; OpenJournal(); jTab = a.Kind == "goals" ? 0 : a.Kind == "deeds" ? 1 : 2; }      // step U853
            else if (a.Kind == "book") { campaignOpen = false; OpenBook(); }
            else if (a.Kind == "places") { int k = View.Sites.Campaign.Places.Next(); if (k >= 0) ToPlace(k); else OpenCampaign(2); }
            else if (a.Kind == "venue") OpenCampaign(1);
            else if (a.Kind == "lands") OpenCampaign(2);
            else if (a.Kind == "wonders") { int k = 0; while (k < 2 && (View.Sites.Campaign.Known(k) || !View.Lands.LandOpen(IslandCampaign.Wonders[k].Region))) k++; OpenCampaign(2); selectedWonder = k; }
            else { campaignOpen = false; SetEarth(false); clearMode = false; selB = null; GoalPlace(a.Kind); }
        }
    }
}
