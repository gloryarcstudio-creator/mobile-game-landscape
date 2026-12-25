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
            if (b && GUI.Button(new Rect(x + (c ? bw + gap : 0), y, bw, 40 * u), "Блокнот: " + book.Count + " из " + book.List.Length, btnOn)) { bookOpen = true; book.Offer(true); bookGroup = -1; bookScroll = Vector2.zero; }
            return 48 * u;
        }

        // step U719: the campaign's chronicle as cards: the settlement's own history, each event with its picture and a way to go there, and on the other tab
        // what was seen or done for the first time. The name stands above
        bool histFirsts; readonly List<Chronicle.Entry> hist = new List<Chronicle.Entry>(); readonly List<float> histH = new List<float>(); string histKey; float histHigh; GUIStyle histTime;

        void DrawHistory(float u, float left, float right, float top, float bottom)
        {
            var ch = View.Chronicle; bool stay = true; JournalStyles(u); float gap = 6 * u;
            if (!(SheetOf(ch.Title(), 650 * u, 560 * u, left, right, top, bottom, u, ref stay) is Rect view)) { chronOpen = naming = false; return; }
            if (histTime == null || histTime.fontSize != Mathf.RoundToInt(12 * u)) histTime = new GUIStyle(rowSub) { fontSize = Mathf.RoundToInt(12 * u), alignment = TextAnchor.UpperRight, wordWrap = false };
            float x = view.x, y = view.y, w = view.width;
            if (naming) Naming(ch, x, y, w, u);
            else
            {
                string t = ch.Town != "" ? "Переименовать" : "Дать имя"; float tw = W(t), half = (w - tw - 2 * gap) / 2; int own = 0; foreach (var e in ch.List) if (Chronicle.Own(e)) own++;
                for (int k = 0; k < 2; k++) if (GUI.Button(new Rect(x + k * (half + gap), y, half, 38 * u), k == 0 ? "История " + own : "Впервые в долине " + (ch.List.Count - own), histFirsts == (k == 1) ? tabOn : tabStyle) && histFirsts != (k == 1)) { histFirsts = k == 1; jScroll = Vector2.zero; }
                if (GUI.Button(new Rect(x + w - tw, y, tw, 38 * u), t, btn)) { naming = true; nameIn = ch.Town; }
            }
            view = new Rect(x, y + 46 * u, w, view.height - 46 * u); float wide = w - 20 * u, words = wide - 134 * u; string key = ch.Version + "/" + ch.List.Count + "/" + histFirsts + "/" + wide + "/" + u;
            if (histKey != key)
            {
                histKey = key; ch.Half(!histFirsts, hist); histH.Clear(); histHigh = 0;
                foreach (var e in hist) { float h = histFirsts ? rowSub.CalcHeight(new GUIContent(e.Text), words) + 14 * u : 0; histH.Add(h); histHigh += h + 4 * u; }
            }
            float high = histFirsts ? histHigh : jHigh; Draw(view, ref jScroll, 0, high); jScroll = GUI.BeginScrollView(view, jScroll, new Rect(0, 0, wide, high)); float at = 0;
            if (hist.Count == 0) { GUI.Label(new Rect(0, 8 * u, wide, 60 * u), "Пока здесь пусто. Приближайте камеру к жителям и зверям: то, что случится впервые, запишется сюда", rowSub); at = 70 * u; }
            for (int k = 0; k < hist.Count; k++)
            {
                var e = hist[k];
                if (!histFirsts) { bool there = ch.Place(e, out var b, out double px, out double pz); if (Card(ref at, wide, view.height, u, Chronicle.Picture(e), e.Text, Chronicle.When(e), -1, there ? "Показать" : "", false)) { journalOpen = chronOpen = false; selB = b; Rig.FlyTo((float)px, (float)pz, b != null ? 18 : 26); break; } continue; }
                var r = new Rect(0, at, wide, histH[k]); at += histH[k] + 4 * u; if (r.yMax < jScroll.y || r.y > jScroll.y + view.height) continue;
                GUI.Box(r, GUIContent.none, hintStyle); GUI.Label(new Rect(10 * u, r.y + 7 * u, words, r.height - 14 * u), e.Text, rowSub); GUI.Label(new Rect(r.xMax - 116 * u, r.y + 7 * u, 106 * u, 20 * u), e.T < 0 ? Chronicle.EARLIER : Notebook.Stamp(e.T), histTime);
            }
            jHigh = at; GUI.EndScrollView();
        }

        // the row where the name is written
        void Naming(Chronicle ch, float x, float y, float w, float u)
        {
            if (nameStyle == null || nameStyle.fontSize != btn.fontSize) nameStyle = new GUIStyle(GUI.skin.textField) { fontSize = btn.fontSize, alignment = TextAnchor.MiddleLeft };
            float ok = W("Готово"), no = W("Отмена"), gap = 6 * u; nameIn = GUI.TextField(new Rect(x, y, w - ok - no - 2 * gap, 40 * u), nameIn, Chronicle.NAME_MAX, nameStyle);
            if (GUI.Button(new Rect(x + w - ok - no - gap, y, no, 40 * u), "Отмена", btn)) naming = false;
            if (!GUI.Button(new Rect(x + w - ok, y, ok, 40 * u), "Готово", btnOn)) return;
            naming = false; GUI.FocusControl(null); string told = ch.SetTown(nameIn); if (told != null) { Toast(told, false, 3.2f); View.SaveNow(); }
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
            GUI.Label(new Rect(card.x + pad, card.y + pad, cw - 2 * pad, 26 * u), ch.Title(), titleStyle);
            float y0 = card.y + pad + 32 * u, x = card.x + pad, iwAll = cw - 2 * pad;
            if (naming)
            {
                Naming(ch, x, y0, iwAll, u);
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
            Draw(view, ref chronScroll, 0, total);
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
