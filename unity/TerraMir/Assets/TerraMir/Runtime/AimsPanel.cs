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
            if (aimName == null || aimU != u)
            {
                aimU = u; aimName = new GUIStyle(label) { fontSize = Mathf.RoundToInt(15 * u), fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft, wordWrap = false };
                aimNote = new GUIStyle(aimName) { fontSize = Mathf.RoundToInt(13 * u), fontStyle = FontStyle.Normal, alignment = TextAnchor.MiddleRight }; aimTick = new GUIStyle(aimName) { fontSize = Mathf.RoundToInt(20 * u), alignment = TextAnchor.MiddleCenter }; aimTick.normal.textColor = new Color(.12f, .40f, .43f);
            }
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
            GUI.Box(r, GUIContent.none, hintStyle); var pic = AimPicture(a.Kind); if (pic != null) GUI.DrawTexture(new Rect(r.x + 6 * u, r.y + 2 * u, 46 * u, 46 * u), pic);
            string act = a.Done ? "" : a.Site != null && a.Underway ? "Показать" : a.Kind == "venue" ? "Выбрать" : a.Kind == "lands" || a.Kind == "wonders" ? "На карту" : a.Kind == "time" || a.Kind == "food" || a.Kind == "seals" ? "" : "Построить";
            float x = r.x + 60 * u, right = r.xMax - (act != "" ? 116 : 52) * u; string more = a.Done ? "" : a.Count + (a.Note != "" ? (a.Count != "" ? " · " : "") + a.Note : "");
            GUI.Label(new Rect(x, r.y + 4 * u, right - x, 22 * u), a.Name, aimName); if (a.Done) GUI.Label(new Rect(r.xMax - 46 * u, r.y, 40 * u, r.height), "✓", aimTick);
            if (more != "") GUI.Label(new Rect(x, r.y + 4 * u, right - x - 8 * u, 22 * u), more, aimNote);
            Bar(new Rect(x, r.y + 32 * u, right - x - 8 * u, 7 * u), (float)a.Part);
            if (act == "" || !GUI.Button(new Rect(r.xMax - 108 * u, r.y + 7 * u, 102 * u, 36 * u), act, btn)) return;
            if (a.Site != null && a.Underway) { campaignOpen = false; selB = a.Site; Rig.FlyTo(selB.I + 1, selB.J + 1, 18); }
            else if (a.Kind == "venue") OpenCampaign(1);
            else if (a.Kind == "lands") OpenCampaign(2);
            else if (a.Kind == "wonders") { int k = 0; while (k < 2 && (View.Sites.Campaign.Known(k) || !View.Lands.LandOpen(IslandCampaign.Wonders[k].Region))) k++; OpenCampaign(2); selectedWonder = k; }
            else { campaignOpen = false; SetEarth(false); clearMode = false; selB = null; GoalPlace(a.Kind); }
        }
    }
}
