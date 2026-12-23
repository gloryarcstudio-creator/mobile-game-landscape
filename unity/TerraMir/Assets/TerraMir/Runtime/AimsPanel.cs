// Step U706: the «Поселение» tab. The aims of the stage are rows: a picture, the name, a bar that fills, a tick when it is done and a button that leads to
// what is still to do. Before, they were a sentence, and the same sentence again with what is missing.
using System;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        GUIStyle aimName, aimNote, aimTick; float aimU;

        void AimsTab(float wide, float u, Action<string, bool> line, Func<string, bool, bool> action)
        {
            var town = View.Sites; var campaign = town.Campaign; int full = campaign.FullVenues(town.NowSeconds()); var aims = CampaignAims.Of(town);
            if (campaign.FestivalHeld) line(campaign.NextGoal, false);
            else line(campaign.Stage < 4 ? "До этапа «" + IslandCampaign.Chapters[campaign.Stage + 1] + "»" : "Праздник архипелага", true);
            GUILayout.Space(4 * u);
            foreach (var a in aims) { AimRow(a, GUILayoutUtility.GetRect(wide, 50 * u, GUILayout.Width(wide)), u); GUILayout.Space(6 * u); }
            if (campaign.Stage < 4) line("Награда: " + (campaign.Stage + 1) * 4 + " монет и " + AmberShop.StageAmber + " янтаря. Откроется: " + IslandCampaign.Unlocks(campaign.Stage + 1) + ".", false);
            else if (!campaign.FestivalHeld && action("Устроить праздник · 12 еды и 2 марки", campaign.CanCelebrate) && campaign.Celebrate()) View.SaveNow();
            if (full > 0) line(IslandCampaign.FullNote(full), false);
            GUILayout.Space(8 * u); line("Поселение", true);
            line("Жителей: " + View.Folk.People.Count + "   ·   свободных: " + View.Folk.FreeFolk() + (campaign.Stage < 4 ? "" : "   ·   домов: " + town.HouseN() + "   ·   в поселении: " + IslandCampaign.PlayTime(View.Folk.Journal.PlayT)), false);   // steps U493, U494
            line("Земля: " + EARTH[Mathf.Min(3, campaign.Stage)], false);
            if (action("Открыть журнал заданий", true)) { campaignOpen = false; OpenJournal(); }
        }
        static readonly string[] EARTH = { "можно менять кромку мелководья. Первый дом откроет низкие террасы.", "можно менять низкие террасы и ближайшую кромку воды.", "можно менять средние террасы и три клетки от естественного берега.", "можно менять все слои и до пяти клеток от берега." };

        Texture AimPicture(string kind)
        {
            if (decorView == null) decorView = View.GetComponent<DecorView>() ?? UnityEngine.Object.FindFirstObjectByType<DecorView>();
            switch (kind)
            {
                case "lands": return decorView != null ? decorView.Preview("boat") : null;
                case "wonders": return decorView != null ? decorView.Preview("statue") : null;
                case "time": return decorView != null ? decorView.Preview("sundial") : null;
                case "food": return decorView != null ? decorView.Preview("basket") : null;
                case "seals": return sites != null ? sites.Preview("portbank") : null;
                case "venue": return sites != null ? sites.Preview("songcourt") : null;
                default: return sites != null ? sites.Preview(kind) : null;
            }
        }

        void AimRow(CampaignAim a, Rect r, float u)
        {
            string act = a.Done ? "" : a.Site != null && a.Underway ? "Показать" : a.Kind == "venue" ? "Выбрать" : a.Kind == "lands" || a.Kind == "wonders" ? "На карту" : a.Kind == "time" || a.Kind == "food" || a.Kind == "seals" ? "" : "Построить";
            if (!SheetRow(r, AimPicture(a.Kind), a.Name, a.Done ? "" : a.Count + (a.Note != "" ? (a.Count != "" ? " · " : "") + a.Note : ""), (float)a.Part, act, true, a.Done, u)) return;
            if (a.Site != null && a.Underway) { campaignOpen = false; selB = a.Site; Rig.FlyTo(selB.I + 1, selB.J + 1, 18); }
            else if (a.Kind == "venue") OpenCampaign(1);
            else if (a.Kind == "lands") OpenCampaign(2);
            else if (a.Kind == "wonders") { int k = 0; while (k < 2 && (View.Sites.Campaign.Known(k) || !View.Lands.LandOpen(IslandCampaign.Wonders[k].Region))) k++; OpenCampaign(2); selectedWonder = k; }
            else { campaignOpen = false; SetEarth(false); clearMode = false; selB = null; GoalPlace(a.Kind); }
        }
    }
}
