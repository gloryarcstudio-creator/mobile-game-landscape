// Step U708: the journal as cards, in the campaign's worlds. Tabs for the goals, the settlement's deeds and the finds, and next to them the chronicle and the
// notebook; what can be done now stands first, each with its picture, its bar and a way to go there. The page's list (DrawJournal) stays for older worlds.
using System;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        int jTab; GUIStyle rowText, rowSub, tabStyle, tabOn; float rowU;

        void JournalStyles(float u)
        {
            if (rowText != null && rowU == u) return;
            rowU = u; rowText = new GUIStyle(label) { fontSize = Mathf.RoundToInt(15 * u), font = Lettering.Strong, fontStyle = Lettering.Fat, alignment = TextAnchor.UpperLeft, wordWrap = true }; rowSub = new GUIStyle(rowText) { fontSize = Mathf.RoundToInt(13 * u), font = null, fontStyle = FontStyle.Normal };
            GUIStyle Tab(GUIStyle s) { var t = new GUIStyle(s) { fontSize = Mathf.RoundToInt(14 * u) }; t.padding = new RectOffset(2, 2, t.padding.top, t.padding.bottom); return t; } tabStyle = Tab(btn); tabOn = Tab(btnOn);
        }

        void DrawJournalCards(float u, float left, float right, float top, float bottom)
        {
            var jr = View.Folk.Journal; var book = View.Notebook; var ch = View.Chronicle; var all = new Rect(0, 0, Screen.width, Screen.height); drawn.Add(all);
            JournalStyles(u);
            var was = GUI.color; GUI.color = new Color(.14f, .22f, .23f, .65f); GUI.DrawTexture(all, Texture2D.whiteTexture); GUI.color = was;
            float w = Mathf.Min(right - left, 650 * u), h = Mathf.Min(bottom - top - 34 * u, 560 * u); var panel = new Rect((left + right - w) / 2, top + 30 * u, w, h); GUI.Box(panel, GUIContent.none, box);
            float x = panel.x + 15 * u, y = panel.y + 10 * u, iw = w - 30 * u; labelBold.normal.textColor = IslandUI.Ink;
            GUI.Label(new Rect(x, y, iw - 98 * u, 34 * u), "Журнал поселения", titleBeside); if (GUI.Button(new Rect(panel.xMax - 102 * u, y, 87 * u, 36 * u), "Закрыть", btn)) { journalOpen = false; return; } y += 46 * u;
            if (jFinds) { jTab = 2; jFinds = false; jScroll = Vector2.zero; }
            bool b = book != null && book.Open, c = ch != null && ch.List.Count > 0; int tabs = 3 + (c ? 1 : 0) + (b ? 1 : 0); float gap = 6 * u, tw = (iw - gap * (tabs - 1)) / tabs; int at = 0;
            bool Tabs(string text, bool on) { var r = new Rect(x + at++ * (tw + gap), y, tw, 38 * u); return GUI.Button(r, text, on ? tabOn : tabStyle); }
            string[] names = { "Цели " + jr.GoalsDone() + "/" + jr.Goals.Length, "Дела " + jr.DeedsDone() + "/" + jr.Deeds.Length, "Находки " + jr.FindsN() + "/20" };
            for (int k = 0; k < 3; k++) if (Tabs(names[k], jTab == k) && jTab != k) { jTab = k; jScroll = Vector2.zero; }
            if (c && Tabs("Летопись " + ch.List.Count, false)) { chronOpen = true; naming = histFirsts = false; chronScroll = jScroll = Vector2.zero; return; }
            if (b && Tabs("Блокнот " + book.Count, false)) { bookOpen = true; book.Offer(true); bookGroup = -1; bookScroll = Vector2.zero; return; }
            y += 46 * u; var view = new Rect(x, y, iw, panel.yMax - y - 12 * u); float wide = view.width - 20 * u; Draw(view, ref jScroll, 0, jHigh);
            jScroll = GUI.BeginScrollView(view, jScroll, new Rect(0, 0, wide, jHigh)); float low = 0; if (jTab == 0) GoalCards(jr, wide, view.height, u, ref low); else if (jTab == 1) DeedCards(jr, wide, view.height, u, ref low); else FindCards(jr, wide, view.height, u, ref low);
            jHigh = low; GUI.EndScrollView();
        }
        float jHigh = 1;   // the height of the list as it was drawn last

        // one card as high as its words need: true when its button is pressed
        bool Card(ref float y, float wide, float view, float u, string pic, string text, string sub, float part, string act, bool tick, float least = 50)
        {
            float x = 60 * u, tw = wide - x - (act != "" ? 124 : tick ? 60 : 14) * u, th = rowText.CalcHeight(new GUIContent(text), tw), sh = sub != "" ? rowSub.CalcHeight(new GUIContent(sub), tw) + 2 * u : 0, high = Mathf.Max(least * u, th + sh + (part >= 0 ? 26 : 14) * u);
            var r = new Rect(0, y, wide, high); y += high + 6 * u; if (r.yMax < jScroll.y || r.y > jScroll.y + view) return false;
            GUI.Box(r, GUIContent.none, hintStyle); var was = GUI.color; if (tick) GUI.color = new Color(1, 1, 1, .55f); var tex = AnyPicture(pic); if (tex != null) GUI.DrawTexture(new Rect(r.x + 6 * u, r.y + (high - 46 * u) / 2, 46 * u, 46 * u), tex);
            float ty = r.y + (part >= 0 ? 7 * u : (high - th - sh) / 2); GUI.Label(new Rect(x, ty, tw, th), text, rowText); if (sub != "") GUI.Label(new Rect(x, ty + th, tw, sh), sub, rowSub); GUI.color = was;
            if (part >= 0) Bar(new Rect(x, r.yMax - 14 * u, tw, 7 * u), part); if (tick) GUI.Label(new Rect(r.xMax - 46 * u, r.y, 40 * u, high), "✓", AimTick(u));
            return act != "" && GUI.Button(new Rect(r.xMax - 108 * u, r.y + (least > 60 ? 7 * u : (high - 36 * u) / 2), 102 * u, 36 * u), act, btn);
        }

        Texture AnyPicture(string key) { if (Construction.Kinds.ContainsKey(key)) return sites != null ? sites.Preview(key) : null; if (decorView == null) decorView = View.GetComponent<DecorView>() ?? UnityEngine.Object.FindFirstObjectByType<DecorView>(); return decorView != null ? decorView.Preview(key) : null; }

        void GoalCards(Journal jr, float wide, float view, float u, ref float y)
        {
            var wish = View.Wishes.Now;
            if (wish != null)   // step U644
            {
                float from = y; if (Card(ref y, wide, view, u, wish.dk != "" ? wish.dk : "mailbox", wish.t, "Просьба жителей · подарок: " + Journal.GiftText(wish.gr, wish.gn), -1, "Показать", false, 92)) { ShowWish(); return; }
                if (GUI.Button(new Rect(wide - 108 * u, from + 49 * u, 102 * u, 36 * u), "Не сейчас", btn)) { journalOpen = false; View.Wishes.Skip(); return; }
            }
            foreach (int k in jr.GoalOrder()) { bool ok = jr.GoalDone(k); string why = ok ? "" : jr.Why(k); if (Card(ref y, wide, view, u, Journal.GOAL_PIC[k], jr.Goals[k].T, why, -1, ok || why != "" ? "" : "Показать", ok)) { ShowGoal(k); return; } }
        }

        void DeedCards(Journal jr, float wide, float view, float u, ref float y)
        {
            foreach (int k in jr.DeedOrder())
            {
                var d = jr.Deeds[k]; bool ok = jr.DDone[k];
                Card(ref y, wide, view, u, Journal.DEED_PIC[k], d.T, ok ? "" : jr.DeedVals[k] + " из " + d.N + " · подарок: " + Journal.GiftText(d.R, d.RN), ok ? -1 : jr.DeedVals[k] / (float)d.N, "", ok);
            }
        }

        void FindCards(Journal jr, float wide, float view, float u, ref float y)
        {
            for (int s = 0; s < Journal.FINDS.Length; s++)
            {
                var f = Journal.FINDS[s]; int n = jr.FindCount(s); bool ok = n == 4;
                Card(ref y, wide, view, u, Journal.FIND_PIC[s], f.Name + ": " + jr.FindItems(s), ok ? "" : "Их " + f.Who + " · подарок: " + Journal.GiftText(f.R, f.RN), ok ? -1 : n / 4f, "", ok);
            }
            if (View.Sites.List.Exists(b => b.T == "museum")) return; string lr = View.Sites.LockReason("museum");   // step U88
            if (Card(ref y, wide, view, u, "museum", "Кабинет находок", lr != "" ? lr : "Здесь находки можно рассмотреть. Уют +1 за каждую собранную коллекцию", -1, lr != "" ? "" : "Построить", false)) { journalOpen = false; SetEarth(false); clearMode = false; selB = null; GoalPlace("museum"); }
        }
    }
}
