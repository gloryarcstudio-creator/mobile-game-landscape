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
            Shade(all, .14f, .22f, .23f, .65f);
            float w = Mathf.Min(right - left, 650 * u), h = Mathf.Min(bottom - top - 34 * u, ROOMY * u); var panel = new Rect((left + right - w) / 2, SheetTop(top, bottom, h, u), w, h); IslandUI.Lay(panel, box);
            float x = panel.x + 15 * u, y = panel.y + 10 * u, iw = w - 30 * u; labelBold.normal.textColor = IslandUI.Ink;
            GUI.Label(new Rect(x, y, iw - 98 * u, 34 * u), "Журнал поселения", titleBeside); if (GUI.Button(new Rect(panel.xMax - 102 * u, y, 87 * u, 36 * u), "Закрыть", btn)) { journalOpen = false; return; } y += 46 * u;
            if (jFinds) { jTab = 2; jFinds = false; jScroll = Vector2.zero; }
            bool b = book != null && book.Open, c = ch != null && ch.List.Count > 0; int tabs = 3 + (Post ? 1 : 0) + (c ? 1 : 0) + (b ? 1 : 0); float gap = 6 * u, tw = (iw - gap * (tabs - 1)) / tabs; int at = 0;
            bool Tabs(string text, bool on) { var r = new Rect(x + at++ * (tw + gap), y, tw, 38 * u); var s = on ? tabOn : tabStyle; int size = Lettering.Fit(s, text, r.width - 4 * u); bool hit = GUI.Button(r, text, s); s.fontSize = size; return hit; }
            string[] names = { "Цели " + jr.GoalsDone() + "/" + jr.Goals.Length, "Дела " + jr.DeedsDone() + "/" + jr.Deeds.Length, "Находки " + jr.FindsN() + "/20" };
            for (int k = 0; k < 3; k++) if (Tabs(names[k], jTab == k) && jTab != k) { jTab = k; jScroll = Vector2.zero; }
            if (Post && Tabs("Письма" + (Mail.Waiting() > 0 ? " " + Mail.Waiting() : ""), jTab == 3) && jTab != 3) { jTab = 3; jScroll = Vector2.zero; }      // step U896
            if (c && Tabs("Летопись " + ch.List.Count, false)) { chronOpen = true; naming = histFirsts = false; chronScroll = jScroll = Vector2.zero; return; }
            if (b && Tabs("Блокнот " + book.Count, false)) { bookOpen = true; book.Offer(true); bookGroup = -1; bookScroll = Vector2.zero; return; }
            y += 46 * u; var view = new Rect(x, y, iw, panel.yMax - y - 12 * u); float wide = Inner(view, jHigh, u); Draw(view, ref jScroll, 0, jHigh);
            jScroll = GUI.BeginScrollView(view, jScroll, new Rect(0, 0, wide, jHigh)); float low = 0; if (jTab == 0) GoalCards(jr, wide, view.height, u, ref low); else if (jTab == 1) DeedCards(jr, wide, view.height, u, ref low); else if (jTab == 3 && Post) LetterCards(wide, view.height, u, ref low); else FindCards(jr, wide, view.height, u, ref low);
            jHigh = low; GUI.EndScrollView();
        }
        float jHigh = 1;   // the height of the list as it was drawn last

        // one card as high as its words need: true when its button is pressed
        bool Card(ref float y, float wide, float view, float u, string pic, string text, string sub, float part, string act, bool tick, float least = 50, Texture face = null)      // face: a picture instead of pic
        {
            float x = 60 * u, tw = wide - x - (act != "" ? 124 : tick ? 60 : 14) * u, th = rowText.CalcHeight(new GUIContent(text), tw), sh = sub != "" ? rowSub.CalcHeight(new GUIContent(sub), tw) + 2 * u : 0, high = Mathf.Max(least * u, th + sh + (part >= 0 ? 26 : 14) * u);
            var r = new Rect(0, y, wide, high); y += high + 6 * u; if (r.yMax < jScroll.y || r.y > jScroll.y + view) return false;
            GUI.Box(r, GUIContent.none, hintStyle); var was = GUI.color; if (tick) GUI.color = Pale(.55f); var at = new Rect(r.x + 6 * u, r.y + (high - 46 * u) / 2, 46 * u, 46 * u); if (face != null) GUI.DrawTexture(at, face); else if (pic.StartsWith("@")) Glyph(new Rect(at.x + 4 * u, at.y + 4 * u, 38 * u, 38 * u), pic.Substring(1), false, tick ? .55f : 1); else if (pic.StartsWith("card:")) { float ph = at.width * Daycardart.HIGH / Daycardart.WIDE; DayFront(new Rect(at.x, at.center.y - ph * .5f, at.width, ph), int.Parse(pic.Substring(5)), u, 1, false); } else { var tex = AnyPicture(pic); if (tex != null) GUI.DrawTexture(at, tex); }
            float ty = r.y + (part >= 0 ? 7 * u : (high - th - sh) / 2); GUI.Label(new Rect(x, ty, tw, th), text, rowText); if (sub != "") GUI.Label(new Rect(x, ty + th, tw, sh), sub, rowSub); GUI.color = was;
            if (part >= 0) Bar(new Rect(x, r.yMax - 14 * u, tw, 7 * u), part); if (tick) GUI.Label(new Rect(r.xMax - 46 * u, r.y, 40 * u, high), "✓", AimTick(u));
            return act != "" && Act(new Rect(r.xMax - 108 * u, r.y + (least > 60 ? 7 * u : (high - 36 * u) / 2), 102 * u, 36 * u), act);
        }
        bool Act(Rect r, string words) { int size = Lettering.Fit(btn, words, r.width); bool hit = GUI.Button(r, words, btn); btn.fontSize = size; return hit; }      // a long word is set a little smaller

        Texture AnyPicture(string key) { if (Toyshelf.Has(key)) return (toys ??= new Toyshelf()).Of(key); if (key.StartsWith("&")) return OldPicture(key[1] - '0'); if (key.StartsWith("%")) { finds ??= new FindPictures(); return finds.Of(key[1] - '0', key[2] - '0'); } if (Construction.Kinds.ContainsKey(key)) return sites != null ? sites.Preview(key) : null; if (decorView == null) decorView = View.GetComponent<DecorView>() ?? UnityEngine.Object.FindFirstObjectByType<DecorView>(); return decorView != null ? decorView.Preview(key) : null; }

        void GoalCards(Journal jr, float wide, float view, float u, ref float y)
        {
            var wish = View.Wishes.Now;
            if (wish != null)   // step U644
            {
                float from = y; if (Card(ref y, wide, view, u, wish.dk != "" ? wish.dk : "mailbox", wish.t, "Просьба жителей · подарок: " + Journal.GiftText(wish.gr, wish.gn), -1, "Показать", false, 92, FaceOf(wish.who))) { ShowWish(); return; }
                if (GUI.Button(new Rect(wide - 108 * u, from + 49 * u, 102 * u, 36 * u), "Не сейчас", btn)) { journalOpen = false; View.Wishes.Skip(); return; }
            }
            if (jr.GoalsDone() == jr.Goals.Length && Card(ref y, wide, view, u, "@card", "Поселение расцвело", "Открытка на память и всё, чего вы добились", -1, "Открыть", false)) { OpenFinale(false); return; }      // step U852
            foreach (int k in jr.GoalOrder()) { bool ok = jr.GoalDone(k); string why = ok ? "" : jr.Why(k); if (Card(ref y, wide, view, u, Journal.GOAL_PIC[k], jr.Goals[k].T, why, -1, ok || why != "" ? "" : "Показать", ok)) { ShowGoal(k); return; } }
        }

        void DeedCards(Journal jr, float wide, float view, float u, ref float y)
        {
            if (ways == null || Time.unscaledTime - waysAt > .5f) { waysAt = Time.unscaledTime; ways ??= new DeedWays.Way[jr.Deeds.Length]; var reach = View.Sites.Reach(); for (int k = 0; k < ways.Length; k++) ways[k] = jr.DDone[k] ? default : DeedWays.Of(k, View.Sites, View.Lands, View.Land, View.Wishes.Now != null, View.Ship != null && View.Ship.St == "dock" && View.Ship.Off != null, reach); }
            foreach (int k in jr.DeedOrder())
            {
                var d = jr.Deeds[k]; bool ok = jr.DDone[k]; var way = ways[k].What;
                string act = ok || way == DeedWays.Do.None ? "" : way == DeedWays.Do.Chart ? "На карту" : way == DeedWays.Do.Place ? "Построить" : "Показать";
                if (Card(ref y, wide, view, u, Journal.DEED_PIC[k], d.T, ok ? "" : jr.DeedVals[k] + " из " + d.N + " · подарок: " + Journal.GiftText(d.R, d.RN) + (act == "" && !string.IsNullOrEmpty(ways[k].Why) ? "\n" + ways[k].Why : ""), ok ? -1 : jr.DeedVals[k] / (float)d.N, act, ok)) { ShowDeed(ways[k]); return; }
            }
        }

        // step U838: a deed's button leads to the building, the place, the tool or the land it asks for (Core/DeedWays)
        DeedWays.Way[] ways; float waysAt;
        void ShowDeed(DeedWays.Way way)
        {
            if (way.What == DeedWays.Do.Finds) { jTab = 2; jScroll = Vector2.zero; return; }
            if (way.What == DeedWays.Do.Wish) { ShowWish(); return; }
            if (way.What == DeedWays.Do.Chart) { OpenCampaign(2); selectedWonder = -1; chartLand = way.Land; return; }
            journalOpen = false; if (way.What == DeedWays.Do.Ship) { selB = null; shipOpen = true; return; }
            if (way.What == DeedWays.Do.Bridge && way.At != null) { BridgeTo(way.At); return; }      // step U858
            SetEarth(false); clearMode = false; SetBuild(false); selB = null; float near = Mathf.Min(Rig.dist, 20);
            if (way.At != null) { selB = way.At; Rig.FlyTo(way.At.I + 1, way.At.J + 1, Mathf.Min(near, 18)); }
            else if (way.What == DeedWays.Do.Place) GoalPlace(way.Kind, way.Land);
            else if (way.What == DeedWays.Do.Decorate) { SetBuild(true); buildTab = BuildTab.Paths; dScroll = Vector2.zero; decorOpen = true; }
            else if (way.What == DeedWays.Do.Path) { SetBuild(true); SetPath(true); }
            else if (way.What == DeedWays.Do.Bridge) { SetBuild(true); SetBridge(true); }
            else if (way.What != DeedWays.Do.None) { SetEarth(true); Works.Mode = way.What == DeedWays.Do.Extend ? EarthMode.Extend : way.What == DeedWays.Do.Raise ? EarthMode.Raise : EarthMode.Lower; }
            if (way.Cell >= 0) Lay(way.Cell % View.Land.W + .5f, way.Cell / View.Land.W + .5f, near);
            if (way.Say != "") Toast(way.Say, false, 5.2f);
        }

        // step U837: a collection as it lies in the cabinet: four places in a row, what is not found yet only as a shadow
        FindPictures finds; GUIStyle findName; float findU; void OnDestroy() { finds?.Destroy(); toys?.Destroy(); sandPics?.Destroy(); wreathPics?.Destroy(); skimPics?.Destroy(); stageArt.Close(); curioPics?.Destroy(); papers?.Destroy(); prints?.Destroy(); }
        DeedWays.Way[] findWays; float findWaysAt;      // step U884: where the missing pieces are to be had
        bool Collection(Journal jr, int s, ref float y, float whole, float view, float u)
        {
            var way = findWays[s].What; string act = way == DeedWays.Do.None ? "" : way == DeedWays.Do.Place ? "Построить" : "Показать"; float wide = whole - (act != "" ? 112 : 50) * u;
            const float PIC = 58; var f = Journal.FINDS[s]; int n = jr.FindCount(s); float words = Mathf.Min(220 * u, (whole - 112 * u) * .33f), each = (wide - words - 18 * u) / 4;
            if (findName == null || findU != u) { findU = u; findName = new GUIStyle(rowSub) { alignment = TextAnchor.UpperCenter }; }
            foreach (string item in f.Items) foreach (string word in item.Split(' ')) Lettering.Fit(findName, word, each - 5 * u);      // no word is broken in two (step U887)
            string sub = n == 4 ? "Коллекция собрана" : "Их " + f.Who + "\nПодарок: " + Journal.GiftText(f.R, f.RN); float th = rowText.CalcHeight(new GUIContent(f.Name), words), sh = rowSub.CalcHeight(new GUIContent(sub), words), low = 0;
            for (int i = 0; i < 4; i++) low = Mathf.Max(low, findName.CalcHeight(new GUIContent(f.Items[i]), each - 4 * u));
            float high = Mathf.Max(th + sh + 18 * u, (PIC + 10) * u + low + 4 * u); var r = new Rect(0, y, whole, high); y += high + 6 * u; if (r.yMax < jScroll.y || r.y > jScroll.y + view) return false;
            GUI.Box(r, GUIContent.none, hintStyle); float ty = r.y + (high - th - sh) / 2; GUI.Label(new Rect(12 * u, ty, words, th), f.Name, rowText); GUI.Label(new Rect(12 * u, ty + th, words, sh), sub, rowSub); if (finds == null) finds = new FindPictures();
            for (int i = 0; i < 4; i++)
            {
                bool got = (jr.Finds[s] >> i & 1) != 0; float x = r.x + words + 14 * u + each * i; var pic = finds.Of(s, i); var at = new Rect(x + (each - PIC * u) / 2, r.y + 6 * u, PIC * u, PIC * u); var was = GUI.color;
                if (!got) GUI.color = new Color(.13f, .25f, .26f, .17f * was.a); if (pic != null) GUI.DrawTexture(at, pic); GUI.color = was; GUI.Label(new Rect(x + 2 * u, r.y + (PIC + 8) * u, each - 4 * u, low), got ? f.Items[i] : "?", findName);
            }
            if (n == 4) GUI.Label(new Rect(r.xMax - 50 * u, r.y, 46 * u, high), "✓", AimTick(u));
            return act != "" && Act(new Rect(r.xMax - 108 * u, r.y + (high - 36 * u) / 2, 102 * u, 36 * u), act);
        }

        // under the message of a find: the thing itself
        string foundMsg; int foundAt;
        void FoundPrint(Rect plate, float u)
        {
            if (!ReferenceEquals(foundMsg, toastMsg))
            {
                foundMsg = toastMsg; foundAt = -1; if (toastMsg.Contains("оллекция «")) for (int k = 0; k < 20; k++) if (toastMsg.Contains(": " + Journal.FINDS[k / 4].Items[k % 4])) foundAt = k;
            }
            if (foundAt < 0 || buildMode) return; finds ??= new FindPictures(); var pic = finds.Of(foundAt / 4, foundAt % 4); if (pic == null) return; float side = 92 * u; var r = new Rect(plate.center.x - side / 2, plate.yMax + 8 * u, side, side); drawn.Add(r);
            GUI.Box(r, GUIContent.none, hintStyle); GUI.DrawTexture(new Rect(r.x + 7 * u, r.y + 7 * u, side - 14 * u, side - 14 * u), pic); if (GUI.Button(r, GUIContent.none, GUIStyle.none)) { OpenJournal(); jFinds = true; }
        }

        void FindCards(Journal jr, float wide, float view, float u, ref float y)
        {
            if (findWays == null || Time.unscaledTime - findWaysAt > .5f)
            {
                findWaysAt = Time.unscaledTime; findWays ??= new DeedWays.Way[Journal.FINDS.Length]; var reach = View.Sites.Reach();
                for (int s = 0; s < findWays.Length; s++) findWays[s] = jr.Finds[s] == 15 ? default : DeedWays.OfFinds(s, View.Sites, View.Lands, View.Land, reach);
            }
            for (int s = 0; s < Journal.FINDS.Length; s++) if (Collection(jr, s, ref y, wide, view, u)) { ShowDeed(findWays[s]); return; }
            if (View.Sites.List.Exists(b => b.T == "museum")) return; string lr = View.Sites.LockReason("museum");   // step U88
            if (Card(ref y, wide, view, u, "museum", "Кабинет находок", lr != "" ? lr : "Здесь находки можно рассмотреть. Уют +1 за каждую собранную коллекцию", -1, lr != "" ? "" : "Построить", false)) { journalOpen = false; SetEarth(false); clearMode = false; selB = null; GoalPlace("museum"); }
        }
    }
}
