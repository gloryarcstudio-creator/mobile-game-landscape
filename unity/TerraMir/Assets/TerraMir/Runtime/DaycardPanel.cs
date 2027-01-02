// Step U1279: «Приглашение дня» (Core/Daycard, its pictures: Core/Daycardart). At the head of the page «Занятия» stands who asks the player today, and to what. When the player comes back from there, a postcard is brought: first the picture, then it turns
// round, the stamp is stuck on and the postmark comes down. All of them hang on a line in «Коллекции»; a touch takes one down.
using System.Collections.Generic;
using System.Threading.Tasks;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    // the papers as textures, painted beside the game one after the other. "f12": the front of a card, "s12": its stamp, "b": the back, "p02.01/2027": a postmark
    public sealed class Daypapers
    {
        readonly Dictionary<string, Texture2D> has = new Dictionary<string, Texture2D>(); readonly List<string> asked = new List<string>(); Task<byte[]> work; string comes;
        public Texture Of(string key) { if (has.TryGetValue(key, out var t)) return t; if (key != comes && !asked.Contains(key)) asked.Add(key); if (!Distant.Beside) { Update(); return has.TryGetValue(key, out t) ? t : null; } return null; }
        static byte[] Paint(string key) => key[0] == 'f' ? Daycardart.Front(int.Parse(key.Substring(1))) : key[0] == 's' ? Daycardart.Stamp(int.Parse(key.Substring(1))) : key[0] == 'b' ? Daycardart.Back() : Daycardart.Postmark(key.Substring(1, key.IndexOf('/') - 1), key.Substring(key.IndexOf('/') + 1));
        public void Update()
        {
            do
            {
                if (work != null) { if (!work.IsCompleted) return; if (work.Status == TaskStatus.RanToCompletion) { int w = comes[0] == 's' ? Daycardart.STAMPW : comes[0] == 'p' ? Daycardart.POSTW : Daycardart.WIDE, h = comes[0] == 's' ? Daycardart.STAMPH : comes[0] == 'p' ? Daycardart.POSTH : Daycardart.HIGH; var t = new Texture2D(w, h, TextureFormat.RGBA32, false) { name = "Postcard " + comes, hideFlags = HideFlags.HideAndDontSave, wrapMode = TextureWrapMode.Clamp }; t.LoadRawTextureData(work.Result); t.Apply(false, true); has[comes] = t; } work = null; comes = null; if (Distant.Beside) return; }
                if (asked.Count == 0) return; comes = asked[0]; asked.RemoveAt(0); string key = comes; work = Distant.Beside ? Task.Run(() => Paint(key)) : Task.FromResult(Paint(key));
            } while (!Distant.Beside);
        }
        public void Destroy() { foreach (var t in has.Values) Object.Destroy(t); has.Clear(); asked.Clear(); work = null; comes = null; }
    }

    public sealed partial class EarthTool
    {
        public const string DAYCARD = "TerraMir.Daycard"; const float DAYTURNS = 1.55f, DAYSTAMP = 2.35f, DAYMARK = 3.05f, DAYWRITES = 3.45f, DAYFLIP = .42f; Daycard daycard; Daypapers papers; bool dayShow, dayGain, dayBack; int dayWhat = -1, dayHeard, dayCount; float dayFrom, dayFlipAt = -9, dayBusy, dayIdle, dayU; GUIStyle dayTitle, dayText, dayHand, daySign, dayNote;
        bool dayOn;      // the player has gone where one was asked to

        void DayKeep() { PlayerPrefs.SetString(DAYCARD, daycard.Saved); PlayerPrefs.Save(); }
        // with the rows of the page: a new day brings a new invitation
        void DayAsk(bool opens)
        {
            if (!Freely || freeRows == null) return; daycard ??= Daycard.Read(PlayerPrefs.GetString(DAYCARD, "")); var young = new List<int>(); if (View.Kids != null) foreach (var h in View.Kids.List) if (h.B != null) young.Add(h.K); if (!dayOn && daycard.Ask(Daynumber(), freeRows, View.Folk.People.Count, young, opens)) DayKeep();
        }
        bool Invited => daycard != null && daycard.What >= 0 && !daycard.Done;
        // step U1280: the line «Пока ждёте» and the next-step card after the feast name the invitation too
        int dayLineOf = -1; string dayLine = "";
        (Amusements.Do, string)? DayCalled()
        {
            if (!Invited || !(LandView.Playable(daycard.What) is Amusements.Do it)) return null; int now = daycard.What * 100000 + daycard.Who; if (now != dayLineOf) { dayLineOf = now; dayLine = Daycard.Name(daycard.Who) + " зовёт: " + Freetime.Name((Freetime.What)daycard.What); } return (it, dayLine);
        }
        void DayBegan(Freetime.What w) { if (!Invited || daycard.What != (int)w) return; dayOn = true; dayBusy = dayIdle = 0; dayCount = View.Freetime.Count(w); }
        // each frame: has the player been there, and is it over?
        void DayTurn()
        {
            papers?.Update(); if (!dayOn || daycard == null) return; if (!Invited) { dayOn = false; return; } float dt = Mathf.Min(.1f, Time.unscaledDeltaTime); if (Engaged || Rig.Walk != null) { dayBusy += dt; dayIdle = 0; return; } dayIdle += dt; if (dayIdle < .5f) return;
            if (dayBusy >= Daycard.LEAST || View.Freetime.Count((Freetime.What)daycard.What) > dayCount) { dayOn = false; int what = daycard.What; if (!daycard.Finish()) return; DayKeep(); DayOpen(what, true); } else if (dayIdle > 25) dayOn = false;
        }
        void DayOpen(int what, bool gain) { dayWhat = what; dayGain = gain; dayShow = true; dayBack = false; dayFrom = Time.unscaledTime; dayFlipAt = -9; dayHeard = 0; SoundView.Now?.Sounds.Tap(); }
        void DayClose() { dayShow = false; dayWhat = -1; SoundView.Now?.Sounds.Tap(); }

        void DayStyles(float u)
        {
            if (dayTitle != null && dayU == u) return; JournalStyles(u); dayU = u; dayTitle = new GUIStyle(GUI.skin.label) { font = Lettering.Title, alignment = TextAnchor.MiddleCenter, wordWrap = false, padding = new RectOffset(0, 0, 0, 0) }; dayText = new GUIStyle(rowSub) { fontSize = Mathf.RoundToInt(14 * u) }; dayHand = new GUIStyle(GUI.skin.label) { font = Lettering.Title, fontStyle = FontStyle.Italic, alignment = TextAnchor.UpperLeft, wordWrap = true, padding = new RectOffset(0, 0, 0, 0) }; daySign = new GUIStyle(dayHand) { alignment = TextAnchor.MiddleRight, wordWrap = false }; dayNote = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = Mathf.RoundToInt(14 * u), wordWrap = true };
            dayHand.normal.textColor = daySign.normal.textColor = new Color(.17f, .22f, .40f); dayNote.normal.textColor = Color.white;
        }

        // the front of a card in this place; wide: how much of its width is to be seen while it turns, 0 … 1
        void DayFront(Rect r, int what, float u, float wide = 1, bool words = true)
        {
            if (Event.current.type != EventType.Repaint) return; papers ??= new Daypapers(); toys ??= new Toyshelf(); var was = GUI.color; float s = r.height / Daycardart.HIGH, half = r.width * wide * .5f; var at = new Rect(r.center.x - half, r.y, half * 2, r.height); GUI.color = new Color(.10f, .06f, .03f, .26f * was.a); GUI.DrawTexture(new Rect(at.x + 2 * s, at.y + 5 * s, at.width, at.height), papers.Of("b") ?? Swatch());
            GUI.color = new Color(1, 1, 1, was.a); var tex = papers.Of("f" + what); GUI.DrawTexture(at, tex ?? papers.Of("b") ?? Swatch()); if (tex == null) { GUI.color = was; return; } float m = (float)Daycardart.MARGIN * r.height, band = (float)Daycardart.BAND * (r.height - 2 * m), pic = (r.height - 2 * m - band) * 1.04f; var toy = toys.Of(Freetime.Picture((Freetime.What)what)); if (toy != null) GUI.DrawTexture(new Rect(at.center.x - pic * wide * .5f, r.yMax - m - band - pic * .945f, pic * wide, pic), toy);
            if (wide > .9f && words) { DayStyles(u); dayTitle.fontSize = Mathf.Max(6, Mathf.RoundToInt(r.height * .118f)); string word = Daycard.ALL[what].Front; float most = r.width - 2 * m - 10 * s; Lettering.Fit(dayTitle, word, most, .5f); var t = new Rect(at.x + m, r.yMax - m - band + 1 * s, at.width - 2 * m, band); dayTitle.normal.textColor = new Color(.05f, .03f, .04f, .55f); GUI.Label(new Rect(t.x, t.y + 1.6f * s, t.width, t.height), word, dayTitle); dayTitle.normal.textColor = new Color(1, .965f, .86f); GUI.Label(t, word, dayTitle); } GUI.color = was;
        }
        // its back: stamp, mark: how far they have come down, writes: the words, 0 … 1
        void DayBack(Rect r, int what, float u, float wide, float stamp, float mark, float writes)
        {
            if (Event.current.type != EventType.Repaint) return; papers ??= new Daypapers(); toys ??= new Toyshelf(); DayStyles(u); var was = GUI.color; float H = r.height, s = H / Daycardart.HIGH, half = r.width * wide * .5f; var at = new Rect(r.center.x - half, r.y, half * 2, H); GUI.color = new Color(.10f, .06f, .03f, .26f); GUI.DrawTexture(new Rect(at.x + 2 * s, at.y + 5 * s, at.width, at.height), papers.Of("b") ?? Swatch()); GUI.color = Color.white; GUI.DrawTexture(at, papers.Of("b") ?? Swatch()); if (wide < .9f) { GUI.color = was; return; }
            int first = Mathf.Max(1, daycard.First[what]), from = daycard.From[what]; string town = View.Chronicle != null && View.Chronicle.Town != "" ? View.Chronicle.Town : "Дом управления"; float mid = r.x + H * 1.4f * .555f, x = r.x + H * .075f; dayHand.fontSize = Mathf.RoundToInt(H * .068f); GUI.color = new Color(1, 1, 1, writes); GUI.Label(new Rect(x, r.y + H * .12f, mid - x - H * .05f, H * .62f), Daycard.ALL[what].Note, dayHand);
            daySign.fontSize = Mathf.RoundToInt(H * .095f); GUI.Label(new Rect(x, r.y + H * .76f, mid - x - H * .07f, H * .13f), Daycard.Name(from), daySign); daySign.alignment = TextAnchor.MiddleLeft; daySign.fontSize = Mathf.RoundToInt(H * .060f); string[] lines = { town, "Синий пролив", Daycard.Written(first) }; for (int k = 0; k < 3; k++) { var q = new Rect(mid + H * .065f, r.y + H * (.512f + .115f * k), r.xMax - mid - H * .155f, H * .09f); int size = Lettering.Fit(daySign, lines[k], q.width, .6f); GUI.Label(q, lines[k], daySign); daySign.fontSize = size; } daySign.alignment = TextAnchor.MiddleRight;
            if (stamp > 0) { float big = 1 + .55f * (1 - stamp), sh = H * .385f * big, sw = sh * Daycardart.STAMPW / Daycardart.STAMPH; var c = new Vector2(r.xMax - H * .055f - H * .385f * Daycardart.STAMPW / Daycardart.STAMPH * .5f, r.y + H * .060f + H * .1925f); var t = new Rect(c.x - sw / 2, c.y - sh / 2, sw, sh); GUI.color = new Color(.12f, .07f, .03f, .30f * stamp); GUI.DrawTexture(new Rect(t.x + 1.2f * s, t.y + (1.6f + 9 * (1 - stamp)) * s, sw, sh), papers.Of("s" + what) ?? Swatch()); GUI.color = new Color(1, 1, 1, Mathf.Min(1, stamp * 2)); GUI.DrawTexture(t, papers.Of("s" + what) ?? Swatch()); float pic = sh * .64f; var toy = toys.Of(Freetime.Picture((Freetime.What)what)); if (toy != null) GUI.DrawTexture(new Rect(t.center.x - pic / 2, t.y + sh * .135f, pic, pic), toy); }
            if (mark > 0) { float ring = H * .40f * (1 + .35f * (1 - mark)), k = ring / Daycardart.RING, cx = r.xMax - H * .055f - H * .385f * Daycardart.STAMPW / Daycardart.STAMPH - H * .105f, cy = r.y + H * .275f; GUI.color = new Color(.20f, .17f, .30f, .84f * mark); var tex = papers.Of("p" + Daycard.Stamped(first) + "/" + Daycard.Year(first)); if (tex != null) { var on = new Rect(cx - Daycardart.RINGX * k, cy - (Daycardart.POSTH - Daycardart.RINGY) * k, Daycardart.POSTW * k, Daycardart.POSTH * k); float in1 = Mathf.Min(1, (r.xMax - on.x) / on.width); GUI.DrawTextureWithTexCoords(new Rect(on.x, on.y, on.width * in1, on.height), tex, new Rect(0, 0, in1, 1)); } } GUI.color = was;
        }

        // the card in the hand
        void DrawDaycard(float u, float left, float right, float top, float bottom)
        {
            DayStyles(u); CardStyles(u); ShownStyles(u); float t = Time.unscaledTime - dayFrom, room = bottom - top, H = Mathf.Min(room - 128 * u, Mathf.Min(340 * u, (right - left) / 1.4f)), W = H * 1.4f; var e = Event.current; var was = GUI.color; if (e.type == EventType.Repaint) { GUI.color = new Color(.05f, .10f, .13f, .66f * Mathf.Clamp01(t / .3f)); GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture); GUI.color = was; }
            if (dayGain && !dayBack && dayFlipAt < 0 && t > DAYTURNS) { dayBack = true; dayFlipAt = Time.unscaledTime; SoundView.Now?.Hiss(900, 1900, .22f, .016f, 1.2f); } float since = Time.unscaledTime - dayFlipAt, turn = Mathf.Clamp01(since / DAYFLIP), wide = Mathf.Abs(Mathf.Cos(turn * Mathf.PI)); bool back = turn < .5f ? !dayBack : dayBack; if (dayFlipAt < 0) { back = dayBack; wide = 1; }
            float stamp = !dayGain ? 1 : Mathf.Clamp01((t - DAYSTAMP) / .16f), mark = !dayGain ? 1 : Mathf.Clamp01((t - DAYMARK) / .09f), writes = !dayGain ? 1 : Mathf.Clamp01((t - DAYWRITES) / .6f); stamp = stamp * stamp * (3 - 2 * stamp); if (dayGain && dayHeard == 0 && t > DAYSTAMP + .1f) { dayHeard = 1; SoundView.Now?.Sounds.Cell(); } if (dayGain && dayHeard == 1 && t > DAYMARK + .05f) { dayHeard = 2; SoundView.Now?.Sounds.Set(); SoundView.Now?.Hiss(260, 90, .12f, .05f, 1.4f); }
            float come = 1 - Mathf.Pow(1 - Mathf.Clamp01(t / .5f), 3), shake = dayGain && t > DAYMARK ? 3 * u * Mathf.Exp(-(t - DAYMARK) * 14) * Mathf.Sin((t - DAYMARK) * 70) : 0; var r = new Rect((left + right - W) * .5f + shake, top + 46 * u + (room - 128 * u - H) * .5f + (1 - come) * (room * .8f), W, H);
            string head = dayGain ? "Вам открытка!" : Freetime.Name((Freetime.What)dayWhat); int size = landTitle.fontSize; landTitle.fontSize = Mathf.RoundToInt(30 * u); Written(new Rect(left, r.y - 48 * u, right - left, 42 * u), head, landTitle, come, 1.6f * u); landTitle.fontSize = size; GUI.color = was;
            if (back) DayBack(r, dayWhat, u, wide, stamp, mark, writes); else DayFront(r, dayWhat, u, wide); if (GUI.Button(r, GUIContent.none, GUIStyle.none) && (!dayGain || t > DAYWRITES)) { dayBack = !dayBack; dayFlipAt = Time.unscaledTime; dayGain = false; SoundView.Now?.Hiss(900, 1900, .22f, .016f, 1.2f); return; }
            float ky = bottom - 46 * u, kh = 44 * u; int n = daycard.Cards; string told = "Открыток: " + n + " из " + Freetime.ALL; if (dayGain && t < DAYWRITES) return; float w1 = 150 * u, w2 = 168 * u, w3 = 130 * u, gap = 10 * u, x = (left + right - w1 - w2 - w3 - 2 * gap) * .5f; GUI.Label(new Rect(left, r.yMax + 5 * u, right - left, 22 * u), told, dayNote);
            if (Key(new Rect(x, ky, w1, kh), "again", "Перевернуть")) { dayBack = !dayBack; dayFlipAt = Time.unscaledTime; dayGain = false; SoundView.Now?.Hiss(900, 1900, .22f, .016f, 1.2f); return; } if (Key(new Rect(x + w1 + gap, ky, w2, kh), "card", "Все открытки")) { DayClose(); bool keep = freeBack; freeTab = Freetime.GROUPS; curioLooks = false; OpenFreetime(); freeBack = keep; jScroll = Vector2.zero; return; } if (Button(new Rect(x + w1 + w2 + 2 * gap, ky, w3, kh), "Хорошо", true)) DayClose();
        }

        // at the head of the page: who asks, and to what
        bool DayOffer(Freetime.Row r, Rect at, float u)
        {
            DayStyles(u); GUI.Box(at, GUIContent.none, hintStyle); float ph = at.height - 20 * u, pw = ph * 1.4f, x = at.x + pw + 40 * u, bw = 148 * u, tw = at.xMax - 18 * u - bw - 14 * u - x; DayFront(new Rect(at.x + 13 * u, at.y + 10 * u, pw, ph), (int)r.What, u, 1, false); string name = Daycard.Name(daycard.Who); var face = daycard.Who >= 0 ? folkView != null || (folkView = Object.FindFirstObjectByType<FolkView>()) != null ? folkView.Face(daycard.Who % View.Folk.People.Count) : null : View.Kids?.List.Find(h => h.K == -1 - daycard.Who) is Kids.Kid kid ? Kidface(kid) : null;
            if (Event.current.type == EventType.Repaint) { var was = GUI.color; float d = 62 * u; var c = new Vector2(at.x + 13 * u + pw + 2 * u, at.y + 10 * u + ph - 26 * u); foreach (var (wide1, hex) in new[] { (d + 7 * u, 0xa5742a), (d + 4 * u, 0xfdf6e3), (d, 0xbfe0dc) }) { GUI.color = new Color((hex >> 16 & 255) / 255f, (hex >> 8 & 255) / 255f, (hex & 255) / 255f, was.a); GUI.DrawTexture(new Rect(c.x - wide1 / 2, c.y - wide1 / 2, wide1, wide1), Racedot, ScaleMode.StretchToFill, true); } GUI.color = was; if (face != null) GUI.DrawTexture(new Rect(c.x - d * .46f, c.y - d * .48f, d * .92f, d * .92f), face, ScaleMode.ScaleToFit, true); } x += 14 * u; tw -= 14 * u;
            GUI.Label(new Rect(x, at.y + 18 * u, tw, 18 * u), name.ToUpper() + " ЗОВЁТ СЕГОДНЯ", freeCaps); string what = Freetime.Name(r.What); int size = Lettering.Fit(freeHead, what, tw); GUI.Label(new Rect(x, at.y + 36 * u, tw, 32 * u), what, freeHead); freeHead.fontSize = size; GUI.Label(new Rect(x, at.y + 69 * u, tw, 40 * u), "«" + Daycard.ALL[(int)r.What].Call.TrimEnd('.') + "»", dayText);
            return Button(new Rect(at.xMax - 18 * u - bw, at.center.y - 21 * u, bw, 42 * u), Freetime.Act(r.What), true, true) || GUI.Button(at, GUIContent.none, GUIStyle.none);
        }

        // on the page «Коллекции»: the cards on a line between the planks of a wall; gives how high it is
        float DayAlbum(float w, float y, Rect view, float u)
        {
            if (daycard == null) return 0; DayStyles(u); var all = daycard.Album(); int across = Mathf.Clamp(Mathf.FloorToInt((w - 20 * u) / (128 * u)), 3, 6), rows = Mathf.Max(1, (all.Count + across) / across); if (rows * across - across >= Freetime.ALL) rows--; const float HEAD = 42; float cell = (w - 24 * u) / across, cw = cell - 14 * u, ch = cw / 1.4f, row = all.Count == 0 ? 62 * u : ch + 30 * u, high = rows * row + 12 * u, total = HEAD * u + high; if (y + total < jScroll.y || y > jScroll.y + view.height) return total;
            GUI.Label(new Rect(3 * u, y, w * .6f, (HEAD - 10) * u), "Открытки", curioName); TrophyChip(w, y, Trophies.CARDS, all.Count, Freetime.ALL, u); float cn = 110 * u; GUI.Label(new Rect(w - cn - 3 * u, y + 7 * u, cn, 20 * u), all.Count + " из " + Freetime.ALL, freeCount); Bar(new Rect(w - cn - 132 * u, y + 14 * u, 120 * u, 7 * u), all.Count / (float)Freetime.ALL); var at = new Rect(3 * u, y + HEAD * u, w - 6 * u, high); bool paints = Event.current.type == EventType.Repaint; var was = GUI.color;
            if (paints) { var wood = Curioboards(); GUI.color = new Color(.20f, .11f, .04f, .28f * was.a); GUI.DrawTexture(new Rect(at.x + 2 * u, at.y + 3 * u, at.width, at.height), Texture2D.whiteTexture); int planks = Mathf.Max(3, Mathf.RoundToInt(at.height / (34 * u))); float ph = at.height / planks; for (int k = 0; k < planks; k++) { float lit = .92f + .08f * Mathf.Sin(k * 2.7f); GUI.color = new Color(.52f * lit, .70f * lit, .74f * lit, was.a); GUI.DrawTexture(new Rect(at.x, at.y + k * ph, at.width, ph), Texture2D.whiteTexture); GUI.color = new Color(.72f, .95f, 1, .30f * was.a); GUI.DrawTextureWithTexCoords(new Rect(at.x, at.y + k * ph, at.width, ph), wood, new Rect(0, (k * .37f) % .8f, 1, .2f)); GUI.color = new Color(.06f, .10f, .12f, .42f * was.a); GUI.DrawTexture(new Rect(at.x, at.y + (k + 1) * ph - 1.3f * u, at.width, 1.3f * u), Texture2D.whiteTexture); GUI.color = new Color(1, 1, 1, .16f * was.a); GUI.DrawTexture(new Rect(at.x, at.y + k * ph, at.width, 1.1f * u), Texture2D.whiteTexture); } GUI.color = was; }
            for (int q = 0; q < rows; q++)
            {
                float line = at.y + 15 * u + q * row; float Sag(float s) => 5 * u * 4 * s * (1 - s); if (paints) { const int N = 60; for (int pass = 0; pass < 2; pass++) { GUI.color = pass == 0 ? new Color(.05f, .07f, .08f, .30f * was.a) : new Color(.86f, .74f, .52f, was.a); for (int k = 0; k < N; k++) GUI.DrawTexture(new Rect(at.x + at.width * k / N, line + Sag((k + .5f) / N) + (pass == 0 ? 3 * u : 0), at.width / N + .5f, 1.7f * u), Texture2D.whiteTexture); } GUI.color = was; }
                for (int k = 0; k < across; k++)
                {
                    int of = q * across + k; if (of >= Freetime.ALL) break; float mx = at.x + 9 * u + (k + .5f) * cell, sy = line + Sag((mx - at.x) / at.width); var r = new Rect(mx - cw / 2, sy + 1 * u, cw, ch); if (of < all.Count) { DayFront(r, all[of], u); if (GUI.Button(r, GUIContent.none, GUIStyle.none)) DayOpen(all[of], false); } else if (paints && all.Count > 0) { GUI.color = new Color(.05f, .14f, .17f, .26f * was.a); GUI.DrawTexture(r, (papers ??= new Daypapers()).Of("b") ?? Swatch()); GUI.color = was; { dayTitle.fontSize = Mathf.RoundToInt(ch * .34f); dayTitle.normal.textColor = new Color(.90f, .97f, .96f, .50f); GUI.Label(r, "?", dayTitle); } }
                    if (paints && of < all.Count) foreach (float side in new[] { -.30f, .30f }) { float bx = mx + cw * side, by = line + Sag((bx - at.x) / at.width); GUI.color = new Color(.30f, .18f, .08f, was.a); GUI.DrawTexture(new Rect(bx - 2.9f * u, by - 5.5f * u, 5.8f * u, 14 * u), Texture2D.whiteTexture); GUI.color = new Color(.87f, .68f, .42f, was.a); GUI.DrawTexture(new Rect(bx - 2.1f * u, by - 4.8f * u, 4.2f * u, 12.6f * u), Texture2D.whiteTexture); GUI.color = new Color(.50f, .32f, .16f, was.a); GUI.DrawTexture(new Rect(bx - .5f * u, by - 4.8f * u, 1 * u, 12.6f * u), Texture2D.whiteTexture); GUI.color = was; }
                }
            }
            if (all.Count == 0) Written(new Rect(at.x + 20 * u, at.y + 22 * u, at.width - 40 * u, at.height - 26 * u), "Каждый день кто-то из соседей зовёт на своё занятие.\nПосле него приходит открытка", dayNote, 1, 1.2f * u); GUI.color = was; return total;
        }
    }
}
