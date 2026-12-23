// The chronicle's sheet over the journal (step U643, openChron, openName): the newest entry first, a heading over every hour of the
// game; above them the settlement's name with «Дать имя». Only the rows in sight are drawn.
using System.Collections.Generic;
using UnityEngine;
using TerraMir.Core;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        bool chronOpen, naming; string nameIn = ""; Vector2 chronScroll;
        readonly List<float> chronH = new List<float>(); string chronKey;
        GUIStyle nameStyle;

        // the journal's row of buttons for the chronicle and the notebook: its height, 0 while there is neither
        float JournalButtons(float x, float y, float w, float u)
        {
            var book = View.Notebook; var ch = View.Chronicle;
            bool b = book != null && book.Open, c = ch != null && (ch.List.Count > 1 || View.Folk.Journal.GoalIdx() >= 2);
            if (!b && !c) return 0;
            float gap = 6 * u, bw = b && c ? (w - gap) * .5f : w;
            if (c && GUI.Button(new Rect(x, y, bw, 40 * u), "Летопись: " + ch.List.Count, btnOn)) { chronOpen = true; naming = false; chronScroll = Vector2.zero; }
            if (b && GUI.Button(new Rect(x + (c ? bw + gap : 0), y, bw, 40 * u), "Блокнот: " + book.Count + " из " + book.List.Length, btnOn)) { bookOpen = true; bookGroup = -1; bookScroll = Vector2.zero; }
            return 48 * u;
        }

        void DrawChronicle(float u, float left, float right, float top, float bottom)
        {
            var ch = View.Chronicle;
            var all = new Rect(0, 0, Screen.width, Screen.height);
            drawn.Add(all);
            var oldC = GUI.color;
            GUI.color = new Color(0, 0, 0, .45f); GUI.DrawTexture(all, Texture2D.whiteTexture); GUI.color = oldC;
            float pad = 12 * u, cw = Mathf.Min(right - left, 560 * u), sh = Mathf.Min(bottom - top - 34 * u, 720 * u), closeH = 40 * u, gap = 6 * u;
            var card = new Rect((Screen.width - cw) * .5f, top + 30 * u, cw, sh);
            GUI.Box(card, GUIContent.none, box); GUI.Box(card, GUIContent.none, box);
            labelBold.normal.textColor = IslandUI.Ink;
            GUI.Label(new Rect(card.x + pad, card.y + pad, cw - 2 * pad, 26 * u), ch.Title(), labelBold);
            float y0 = card.y + pad + 32 * u, x = card.x + pad, iwAll = cw - 2 * pad;
            if (naming)
            {
                if (nameStyle == null || nameStyle.fontSize != btn.fontSize) nameStyle = new GUIStyle(GUI.skin.textField) { fontSize = btn.fontSize, alignment = TextAnchor.MiddleLeft };
                float ok = W("Готово"), no = W("Отмена");
                nameIn = GUI.TextField(new Rect(x, y0, iwAll - ok - no - 2 * gap, 40 * u), nameIn, Chronicle.NAME_MAX, nameStyle);
                if (GUI.Button(new Rect(x + iwAll - ok - no - gap, y0, no, 40 * u), "Отмена", btn)) naming = false;
                if (GUI.Button(new Rect(x + iwAll - ok, y0, ok, 40 * u), "Готово", btnOn))
                {
                    naming = false; GUI.FocusControl(null);
                    string told = ch.SetTown(nameIn);
                    if (told != null) { Toast(told, false, 3.2f); View.SaveNow(); }
                }
            }
            else
            {
                string t = ch.Town != "" ? "Переименовать" : "Дать имя"; float tw = W(t);
                GUI.Label(new Rect(x, y0 + 8 * u, iwAll - tw - gap, 26 * u), ch.Town != "" ? ch.Count() : "У поселения пока нет имени", label);
                if (GUI.Button(new Rect(x + iwAll - tw, y0, tw, 40 * u), t, btn)) { naming = true; nameIn = ch.Town; }
            }
            var view = new Rect(x, y0 + 48 * u, iwAll, card.yMax - pad - closeH - 8 * u - (y0 + 48 * u));
            float iw = view.width - 20 * u, headH = 30 * u, total = 0;
            string key = ch.Version + "/" + ch.List.Count + "/" + iw + "/" + label.fontSize;
            if (chronKey != key)
            {
                chronKey = key; chronH.Clear();
                foreach (var e in ch.List) chronH.Add(label.CalcHeight(new GUIContent(Chronicle.Line(e)), iw) + 6 * u);
            }
            string head = null;
            for (int k = ch.List.Count - 1; k >= 0; k--) { string h = Chronicle.Heading(ch.List[k]); if (h != head) { head = h; total += headH; } total += chronH[k]; }
            var ev = Event.current;
            if (ev.type == EventType.MouseDrag && view.Contains(ev.mousePosition)) { chronScroll.y = Mathf.Clamp(chronScroll.y - ev.delta.y, 0, Mathf.Max(0, total - view.height)); ev.Use(); }
            chronScroll = GUI.BeginScrollView(view, chronScroll, new Rect(0, 0, iw, total));
            float y = 0; head = null;
            for (int k = ch.List.Count - 1; k >= 0; k--)
            {
                string h = Chronicle.Heading(ch.List[k]);
                if (h != head) { head = h; if (y + headH > chronScroll.y && y < chronScroll.y + view.height) GUI.Label(new Rect(0, y + 6 * u, iw, headH - 6 * u), h, headStyle); y += headH; }
                if (y + chronH[k] > chronScroll.y && y < chronScroll.y + view.height) GUI.Label(new Rect(0, y, iw, chronH[k]), Chronicle.Line(ch.List[k]), label);
                y += chronH[k];
            }
            GUI.EndScrollView();
            if (GUI.Button(new Rect(x, card.yMax - pad - closeH, iwAll, closeH), "Назад в журнал", btn)) { chronOpen = naming = false; }
        }
    }
}
