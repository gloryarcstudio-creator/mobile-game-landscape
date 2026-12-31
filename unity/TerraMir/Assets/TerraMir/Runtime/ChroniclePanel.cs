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
        bool histFirsts; readonly List<Chronicle.Entry> hist = new List<Chronicle.Entry>(); readonly List<float> histH = new List<float>(); string histKey; float histHigh; GUIStyle histTime; string histBig;      // histBig: the event whose photograph is seen large (step U1211)

        void DrawHistory(float u, float left, float right, float top, float bottom)
        {
            var ch = View.Chronicle; bool stay = true; JournalStyles(u); float gap = 6 * u;
            if (!(SheetOf(ch.Title(), 650 * u, ROOMY * u, left, right, top, bottom, u, ref stay) is Rect view)) { ShutHistory(); return; }
            if (histTime == null || histTime.fontSize != Mathf.RoundToInt(12 * u)) histTime = new GUIStyle(rowSub) { fontSize = Mathf.RoundToInt(12 * u), alignment = TextAnchor.UpperRight, wordWrap = false };
            float x = view.x, y = view.y, w = view.width; AlbumStyles(u); if (histBig != null && ch.List.Find(q => q.Key == histBig) is Chronicle.Entry big && AlbumView.Now != null && AlbumView.Now.Has(histBig)) { Memory(ch, big, view, u); return; } histBig = null;
            if (naming) Naming(ch, x, y, w, u);
            else
            {
                string t = ch.Town != "" ? "Переименовать" : "Дать имя"; float tw = W(t), half = (w - tw - 3 * gap) / 3; int own = 0; foreach (var e in ch.List) if (Chronicle.Own(e)) own++;
                for (int k = 0; k < 2; k++) if (GUI.Button(new Rect(x + k * (half + gap), y, half, 38 * u), k == 0 ? "История " + own : "Впервые " + (ch.List.Count - own), histFirsts == (k == 1) ? tabOn : tabStyle) && histFirsts != (k == 1)) { histFirsts = k == 1; jScroll = Vector2.zero; }
                if (GUI.Button(new Rect(x + 2 * (half + gap), y, half, 38 * u), "Мои снимки " + Snapshots.All.Count, tabStyle)) { OpenSnaps(); return; }      // step U1219
                if (GUI.Button(new Rect(x + w - tw, y, tw, 38 * u), t, btn)) { naming = true; nameIn = ch.Town; }
            }
            view = new Rect(x, y + 46 * u, w, view.height - 46 * u); float wide = Inner(view, histFirsts ? histHigh : jHigh, u), words = wide - 134 * u; string key = ch.Version + "/" + ch.List.Count + "/" + histFirsts + "/" + wide + "/" + u;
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
                if (!histFirsts && e.Key != null && AlbumView.Now != null && AlbumView.Now.Has(e.Key)) { if (Framed(ref at, wide, view.height, u, e)) break; continue; }
                if (!histFirsts) { bool there = ch.Place(e, out var b, out double px, out double pz); if (Card(ref at, wide, view.height, u, Chronicle.Picture(e), e.Text, Chronicle.When(e), -1, there ? "Показать" : "", false)) { journalOpen = chronOpen = false; selB = b; Rig.FlyTo((float)px, (float)pz, b != null ? 18 : 26); break; } continue; }
                var r = new Rect(0, at, wide, histH[k]); at += histH[k] + 4 * u; if (r.yMax < jScroll.y || r.y > jScroll.y + view.height) continue;
                GUI.Box(r, GUIContent.none, hintStyle); GUI.Label(new Rect(10 * u, r.y + 7 * u, words, r.height - 14 * u), e.Text, rowSub); GUI.Label(new Rect(r.xMax - 116 * u, r.y + 7 * u, 106 * u, 20 * u), e.T < 0 ? Chronicle.EARLIER : Notebook.Stamp(e.T), histTime);
            }
            jHigh = at; GUI.EndScrollView();
        }

        void ShutHistory() { ShutSnaps(); chronOpen = naming = false; histBig = null; if (AlbumView.Now != null) AlbumView.Now.Forget(); }

        // step U1211: an event with its photograph (Core/Townalbum): a print beside the words, a touch on it shows it large. True: the sheet is left
        const float PRINT = 104;
        bool Framed(ref float y, float wide, float view, float u, Chronicle.Entry e)
        {
            var r = new Rect(0, y, wide, (PRINT + 14) * u); y += r.height + 6 * u; if (r.yMax < jScroll.y || r.y > jScroll.y + view) return false; GUI.Box(r, GUIContent.none, hintStyle); var print = new Rect(r.x + 7 * u, r.y + 7 * u, PRINT * u, PRINT * u); Print(print, AlbumView.Now.Photo(e.Key), 5 * u, true);
            bool there = ShowsPlace(e, out var b, out double px, out double pz); float x = print.xMax + 14 * u, w = wide - x - (there ? 122 : 14) * u, th = rowText.CalcHeight(new GUIContent(e.Text), w); string when = Chronicle.When(e); float sh = rowSub.CalcHeight(new GUIContent(when), w), ty = r.y + (r.height - th - sh - 2 * u) / 2;
            GUI.Label(new Rect(x, ty, w, th), e.Text, rowText); GUI.Label(new Rect(x, ty + th + 2 * u, w, sh), when, rowSub); if (there && Act(new Rect(r.xMax - 110 * u, r.y + (r.height - 38 * u) / 2, 102 * u, 38 * u), "Показать")) { GoShow(b, px, pz); return true; }
            if (GUI.Button(print, GUIContent.none, GUIStyle.none)) histBig = e.Key; return false;
        }
        bool ShowsPlace(Chronicle.Entry e, out Building b, out double x, out double z) => View.Chronicle.Place(e, out b, out x, out z);
        void GoShow(Building b, double x, double z) { ShutHistory(); journalOpen = false; selB = b; Rig.FlyTo((float)x, (float)z, b != null ? 18 : 26); }

        // one photograph large; the arrows go on to the next one that there is
        void Memory(Chronicle ch, Chronicle.Entry e, Rect view, float u)
        {
            ch.Half(true, hist); histKey = null; hist.RemoveAll(q => q.Key == null || !AlbumView.Now.Has(q.Key)); int at = hist.IndexOf(e); float side = Mathf.Min(view.height - 6 * u, view.width * .60f), x = view.x + side + 18 * u, w = view.xMax - x; Print(new Rect(view.x, view.y, side, side), AlbumView.Now.Photo(e.Key), 9 * u, true);
            float h = rowText.CalcHeight(new GUIContent(e.Text), w), y = view.y + 4 * u; GUI.Label(new Rect(x, y, w, h), e.Text, rowText); y += h + 6 * u; GUI.Label(new Rect(x, y, w, 44 * u), Chronicle.When(e), rowSub);
            bool there = ShowsPlace(e, out var b, out double px, out double pz), was = GUI.enabled; float bw = (w - 8 * u) / 2, by = view.y + side - 84 * u; GUI.enabled = was && at >= 0 && at < hist.Count - 1; if (GUI.Button(new Rect(x, by, bw, 38 * u), "Раньше", btn)) histBig = hist[at + 1].Key; GUI.enabled = was && at > 0; if (GUI.Button(new Rect(x + bw + 8 * u, by, bw, 38 * u), "Позже", btn)) histBig = hist[at - 1].Key; GUI.enabled = was;
            if (GUI.Button(new Rect(x, by + 44 * u, there ? bw : w, 38 * u), "К летописи", btn)) { histBig = null; return; } if (there && GUI.Button(new Rect(x + bw + 8 * u, by + 44 * u, bw, 38 * u), "Показать", btn)) GoShow(b, px, pz);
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
            Shade(all, 0, 0, 0, .45f);
            float pad = 12 * u, cw = Mathf.Min(right - left, 560 * u), sh = Mathf.Min(bottom - top - 34 * u, 720 * u), closeH = 40 * u, gap = 6 * u;
            var card = new Rect((Screen.width - cw) * .5f, top + 30 * u, cw, sh);
            IslandUI.Lay(card, box);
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
