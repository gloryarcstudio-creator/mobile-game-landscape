// Step U855: the «Жители» tab of the settlement's sheet (Core/Roster): a face, a name and what they are doing; a touch goes to them. Those without work have buttons that send them where hands are wanted.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        Roster.Who rosterWho, rosterOf; List<Roster.Row> roster; float rosterNext; readonly int[] rosterN = new int[3]; static readonly string[] ROSTER = { "Все", "Без работы", "Дети", "Дни рождения" };

        void RosterTab(float wide, float u)
        {
            JournalStyles(u); Aim(u); if (folkView == null) folkView = Object.FindFirstObjectByType<FolkView>();
            if (roster == null || Event.current.type == EventType.Layout && Time.unscaledTime >= rosterNext)      // rows change only before a new layout
            {
                rosterNext = Time.unscaledTime + .5f; for (int k = 0; k < 3; k++) rosterN[k] = Roster.Count((Roster.Who)k, View.Folk, View.Kids); rosterOf = rosterWho; roster = Roster.Of(rosterOf, View.Sites, View.Kids, View.Doings.Now, View.Doings.Kid, View.Wishes?.Now, View.Birthdays);
            }
            var bar = GUILayoutUtility.GetRect(wide, 36 * u, GUILayout.Width(wide)); int tabs = View.Birthdays != null ? 4 : 3; float w = (wide - 6 * u * (tabs - 1)) / tabs, spare = wide - 6 * u * (tabs - 1), at = bar.x; string Tab(int k) => k < 3 ? ROSTER[k] + " · " + rosterN[k] : ROSTER[k];
            if (tabs == 4) { for (int k = 0; k < 4; k++) spare -= tabStyle.CalcSize(new GUIContent(Tab(k))).x; spare /= 4; }      // step U1215: four of them share the room by their words
            for (int k = 0; k < tabs; k++) { if (tabs == 4) w = tabStyle.CalcSize(new GUIContent(Tab(k))).x + spare; if (GUI.Button(new Rect(at, bar.y, w, bar.height), Tab(k), k == (int)rosterWho ? tabOn : tabStyle) && k != (int)rosterWho) { rosterWho = (Roster.Who)k; rosterNext = 0; campaignScroll = Vector2.zero; } at += w + 6 * u; }
            GUILayout.Space(8 * u);
            if (roster.Count == 0) GUILayout.Label(rosterOf == Roster.Who.Free ? "Все при деле. Снять работника с места можно в карточке здания или самого жителя." : rosterOf == Roster.Who.Children ? "Дети появляются в домах второго уровня." : rosterOf == Roster.Who.Days ? "Дни рождения появятся чуть позже, когда все освоятся." : "Здесь пока никого нет.", label, GUILayout.Width(wide - label.margin.horizontal));
            bool jobs = roster.Exists(o => o.Jobs != null && o.Jobs.Count > 0); if (rosterOf == Roster.Who.Free && roster.Count > 0 && !jobs) GUILayout.Label("Свободные жители строят, расчищают и носят землю. Все места в мастерских сейчас заняты или их склады полны.", rowSub, GUILayout.Width(wide)); if (rosterOf == Roster.Who.Free && !jobs) GUILayout.Space(8 * u);
            int cols = jobs ? 1 : 2; float cw = (wide - (cols - 1) * 6 * u) / cols;
            for (int k = 0; k < roster.Count; k += cols)
            {
                var line = GUILayoutUtility.GetRect(wide, 58 * u, GUILayout.Width(wide)); GUILayout.Space(6 * u);
                for (int c = 0; c < cols && k + c < roster.Count; c++) if (Resident(new Rect(line.x + c * (cw + 6 * u), line.y, cw, line.height), roster[k + c], u)) { rosterNext = 0; return; }
            }
        }

        // true: something was done and the rows are out of date
        bool Resident(Rect r, Roster.Row o, float u)
        {
            float right = r.xMax - (o.Jobs != null && o.Jobs.Count > 0 ? 1 : 8) * u; Building sent = null;
            if (o.Jobs != null) for (int k = o.Jobs.Count - 1; k >= 0; k--) { string job = ResidentCard.Job(o.Jobs[k]); float w = Mathf.Min(150 * u, W(job)); right -= w; if (Act(new Rect(right, r.y + 10 * u, w, 38 * u), job)) sent = o.Jobs[k]; right -= 6 * u; }
            bool hit = GUI.Button(new Rect(r.x, r.y, right - r.x + (o.Jobs != null && o.Jobs.Count > 0 ? 0 : 8 * u), r.height), GUIContent.none, btn); var face = folkView == null ? null : o.Kid != null ? folkView.Face(o.Kid) : folkView.Face(o.K);
            if (face != null) GUI.DrawTexture(new Rect(r.x + 6 * u, r.y + 5 * u, 46 * u, 46 * u), face);
            if (o.Until == 0) { var cake = AnyPicture("bunting"); right -= 44 * u; if (cake != null) GUI.DrawTexture(new Rect(right, r.y + 7 * u, 42 * u, 42 * u), cake); }
            if (o.Work != null) { var at = AnyPicture(o.Work.T); right -= 44 * u; if (at != null) GUI.DrawTexture(new Rect(right, r.y + 7 * u, 42 * u, 42 * u), at); }
            float x = r.x + 58 * u, tw = right - x - 4 * u; string now = o.Asks ? "Просит о помощи" : o.Now; float h = Mathf.Min(Lettering.High(rowSub, 34 * u), rowSub.CalcHeight(new GUIContent(now), tw)), y = r.y + (r.height - 3 * u - 19 * u - h) / 2;
            GUI.Label(new Rect(x, y, tw, 20 * u), o.Name, aimName); GUI.Label(new Rect(x, y + 19 * u, tw, h), now, rowSub);
            if (sent != null) { Employ(o.K, sent); return true; } if (!hit) return false;
            campaignOpen = false; SetEarth(false); clearMode = false; SetBuild(false); if (o.Until >= 0) { OpenLife(o.K, o.Kid); return true; } selB = o.Kid?.B; Visit(o.K, o.Kid); return true;
        }
    }
}
