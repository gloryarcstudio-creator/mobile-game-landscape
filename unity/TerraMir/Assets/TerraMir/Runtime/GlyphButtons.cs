// Buttons with a little picture (step U730, Core/Glyphs): beside the words, over them on a tall button, or alone. On the page's own worlds (ArtRevision under 455) they stay words.
// The next-step card shows what it asks for: the building, the boat, the shovel.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        const float SIDE = 24, TALL = 56;              // a picture beside the words; how high a button with the picture over them is
        GUIStyle sideBtn, sideBtnOn, tallBtn, tallBtnOn, wideBtn, wideBtnOn, wordBtn, wordBtnOn, taskPic; GUIStyle glyphOf; readonly Dictionary<string, float> tallWide = new Dictionary<string, float>(), sideWide = new Dictionary<string, float>();
        bool Pictured => View.Land.ArtRevision >= 455;

        void GlyphStyles(float u)
        {
            if (glyphOf == btn) return; glyphOf = btn; tallWide.Clear(); sideWide.Clear(); int near = (int)(9 * u), beside = (int)((9 + SIDE + 6) * u);
            GUIStyle Of(GUIStyle from, TextAnchor at, int left, int right, float size, int low) { var s = new GUIStyle(from) { alignment = at, fontSize = Mathf.RoundToInt(size * u) }; s.padding = new RectOffset(left, right, (int)(5 * u), low); return s; }
            sideBtn = Of(btn, TextAnchor.MiddleLeft, beside, near, 15, (int)(5 * u)); sideBtnOn = Of(btnOn, TextAnchor.MiddleLeft, beside, near, 15, (int)(5 * u)); wideBtn = Of(btn, TextAnchor.MiddleCenter, beside, near, 15, (int)(5 * u)); wideBtnOn = Of(btnOn, TextAnchor.MiddleCenter, beside, near, 15, (int)(5 * u));
            wordBtn = Of(btn, TextAnchor.MiddleLeft, (int)(12 * u), 2, 15, (int)(5 * u)); wordBtnOn = Of(btnOn, TextAnchor.MiddleLeft, (int)(12 * u), 2, 15, (int)(5 * u)); wordWide.Clear();
            tallBtn = Of(btn, TextAnchor.LowerCenter, (int)(4 * u), (int)(4 * u), 13, (int)(5 * u)); tallBtnOn = Of(btnOn, TextAnchor.LowerCenter, (int)(4 * u), (int)(4 * u), 13, (int)(5 * u)); taskPic = new GUIStyle(taskStyle); taskPic.padding = new RectOffset((int)(60 * u), (int)(10 * u), (int)(6 * u), (int)(6 * u));
        }

        // how wide a button of these words is with the picture beside or over them
        float SideW(string text) { if (!Pictured) return W(text); GlyphStyles(U); if (!sideWide.TryGetValue(text, out float w)) { if (sideWide.Count > 200) sideWide.Clear(); var t = new GUIContent(text); sideWide[text] = w = Mathf.Ceil(Mathf.Max(sideBtn.CalcSize(t).x, sideBtnOn.CalcSize(t).x)) + 2 * U; } return w; }
        float TallW(string text) { if (!Pictured) return W(text); GlyphStyles(U); if (!tallWide.TryGetValue(text, out float w)) { if (tallWide.Count > 200) tallWide.Clear(); var t = new GUIContent(text); tallWide[text] = w = Mathf.Max(64 * U, Mathf.Ceil(Mathf.Max(tallBtn.CalcSize(t).x, tallBtnOn.CalcSize(t).x)) + 6 * U); } return w; }

        readonly Dictionary<string, float> wordWide = new Dictionary<string, float>();
        float WordW(string text) { GlyphStyles(U); if (!wordWide.TryGetValue(text, out float w)) { var t = new GUIContent(text); wordWide[text] = w = Mathf.Ceil(Mathf.Max(wordBtn.CalcSize(t).x, wordBtnOn.CalcSize(t).x)) - (int)(12 * U) - 2; } return w; }

        // middle: the words stand in the middle of a wide button; tip: what the button is called where the picture says it
        bool Key(Rect r, string glyph, string text, bool on = false, bool enabled = true, bool middle = false, string tip = null)
        {
            if (!Pictured) return Button(r, text, on, enabled);
            float u = U; GlyphStyles(u); bool tall = text != "" && r.height > 50 * u; drawn.Add(r); bool was = GUI.enabled; GUI.enabled = was && enabled; var style = tall ? on ? tallBtnOn : tallBtn : middle ? on ? wideBtnOn : wideBtn : on ? sideBtnOn : sideBtn;
            int size = !tall && text.Length > 16 ? Lettering.Fit(style, text, r.width) : style.fontSize; bool hit = tip != null ? GUI.Button(r, new GUIContent(text, tip), style) : GUI.Button(r, text, style); style.fontSize = size;      // step U899: the long names of the works at an old place on a tablet
            if (Event.current.type == EventType.Repaint)
            {
                float s = (tall ? 28 : text == "" ? 26 : SIDE) * u; var at = tall ? new Rect(r.x + (r.width - s) * .5f, r.y + 5 * u, s, s) : text == "" ? new Rect(r.x + (r.width - s) * .5f, r.y + (r.height - s) * .5f, s, s) : new Rect(r.x + 9 * u, r.y + (r.height - s) * .5f, s, s);
                Glyph(at, glyph, on, GUI.enabled ? 1 : .45f);
            }
            GUI.enabled = was; if (hit) SoundView.Now?.Sounds.Tap(); return hit;
        }

        void Glyph(Rect at, string glyph, bool bright = false, float seen = 1, float big = 1)
        {
            at.x = Mathf.Round(at.x); at.y = Mathf.Round(at.y); var tex = IslandUI.Glyph(glyph, Mathf.RoundToInt(at.width), bright); if (tex == null) return;
            at.width = at.height = tex.width; if (big != 1) { float more = tex.width * (big - 1) * .5f; at = new Rect(at.x - more, at.y - more, tex.width * big, tex.width * big); } if (seen >= 1) { GUI.DrawTexture(at, tex); return; } var was = GUI.color; GUI.color = Pale(seen); GUI.DrawTexture(at, tex); GUI.color = was;
        }

        // Step U731: what something costs as pictures with numbers, red where the store has not got so much. Fill the list with Ask (or by hand), then draw it.
        struct Cost { public string Glyph, Text; public int Tone; }              // Tone: 0 there is enough, 1 there is not (red), 2 the store is full
        readonly List<Cost> price = new List<Cost>(); readonly GUIStyle[] tones = new GUIStyle[4]; readonly GUIContent priceText = new GUIContent(); readonly Dictionary<string, float> textWide = new Dictionary<string, float>(); const float COIN = 20;
        static readonly string[] NUMS = new string[1000]; static string Num(int n) => n < 0 || n >= NUMS.Length ? n.ToString() : NUMS[n] ??= n.ToString();   // so that the row on top makes no garbage
        void Pay(string glyph, int n, int have) { if (n > 0) price.Add(new Cost { Glyph = glyph, Text = Num(n), Tone = n > have ? 1 : 0 }); }
        List<Cost> Ask(int wood, int planks, int stone, bool back = false) { var st = View.Stock; price.Clear(); Pay("wood", wood, back ? wood : st.Wood); Pay("planks", planks, back ? planks : st.Planks); Pay("stone", stone, back ? stone : st.Stone); return price; }
        List<Cost> Ask(string kind) { var d = Construction.Kinds[kind]; return Ask(d.Wood, d.Planks, d.Stone); }
        void TimeToo(string kind) { price.Add(new Cost { Glyph = "clock", Text = Construction.LeftText(View.Sites.NextTimer(kind)) }); }
        float PriceW(string t) { if (!textWide.TryGetValue(t, out float w)) { if (textWide.Count > 600) textWide.Clear(); priceText.text = t; textWide[t] = w = Mathf.Ceil(tones[0].CalcSize(priceText).x); } return w; }
        void Tones(float u)
        {
            int size = Mathf.RoundToInt(15 * u); if (tones[0] != null && tones[0].fontSize == size) return; textWide.Clear();
            for (int k = 0; k < tones.Length; k++) { tones[k] = new GUIStyle(labelBold) { fontSize = size, alignment = TextAnchor.MiddleLeft, wordWrap = false }; tones[k].normal.textColor = k == 0 ? IslandUI.Ink : k == 1 ? new Color(.72f, .24f, .17f) : k == 2 ? new Color(.68f, .42f, .05f) : Color.white; }
        }
        float PricesW(float far) { Tones(U); float wide = -far; foreach (var q in price) wide += (COIN + 4) * U + PriceW(q.Text) + far; return wide; }
        // middle: in the middle of the place, otherwise at its left; bright: on a pressed button
        void Prices(Rect r, bool middle = false, float seen = 1, bool bright = false, float apart = 9, bool jump = false)
        {
            float u = U, s = COIN * u, near = 4 * u, far = apart * u, wide = PricesW(far); if (wide > r.width && price.Count > 1) { far = Mathf.Max(3 * u, far - (wide - r.width) / (price.Count - 1)); wide = PricesW(far); }
            if (wide > r.width && price.Count > 0) { float less = Mathf.Min(3 * u, (wide - r.width) / price.Count); near -= less; wide -= less * price.Count; }     // three prices on a narrow card
            float x = middle ? r.x + Mathf.Max(0, (r.width - wide) * .5f) : r.x; foreach (var q in price) { float w = PriceW(q.Text); if (Event.current.type == EventType.Repaint) { Glyph(new Rect(x, r.y + (r.height - s) * .5f, s, s), q.Glyph, false, seen, jump && jumps.TryGetValue(q.Glyph, out float from) && Time.unscaledTime - from < .45f ? 1 + .35f * Mathf.Sin((Time.unscaledTime - from) / .45f * Mathf.PI) : 1); GUI.Label(new Rect(x + s + near, r.y, w + 2 * u, r.height), q.Text, tones[bright ? 3 : q.Tone]); } x += s + near + w + far; }
        }

        // the purse on top: coins and what is in the store, always in sight (planks once there is a sawmill or a plank)
        const float APART = 12;
        void Stores()
        {
            var st = View.Stock; int cap = View.Sites.StoreCap(); price.Clear(); price.Add(new Cost { Glyph = "coin", Text = Num(Mathf.Max(0, st.Coins - Aloft)) }); void In(string glyph, int n) => price.Add(new Cost { Glyph = glyph, Text = Num(n), Tone = n >= cap ? 2 : 0 });
            In("wood", st.Wood); In("stone", st.Stone); if (st.Planks > 0 || View.Sites.List.Exists(Saws)) In("planks", st.Planks); In("food", st.Food);
        }
        static readonly System.Predicate<Building> Saws = b => b.T == "sawmill" && b.Done;
        bool Purse(Rect r, bool on)
        {
            float u = U; GlyphStyles(u); drawn.Add(r); bool hit = GUI.Button(r, PURSE, on ? sideBtnOn : sideBtn); Stores(); Prices(new Rect(r.x + 9 * u, r.y, r.width - 28 * u, r.height), false, 1, on, APART, true);
            if (Event.current.type == EventType.Repaint) { GUI.Label(new Rect(r.xMax - 21 * u, r.y, 16 * u, r.height), "▾", tones[on ? 3 : 0]); purseAt = new Vector2(r.x + (9 + COIN * .5f) * u, r.center.y); purseSeen = Time.unscaledTime; } if (hit) SoundView.Now?.Sounds.Tap(); return hit;
        }
        static readonly GUIContent PURSE = new GUIContent("", "Монеты");

        // what the next-step card shows for what it asks (Guide.Phase's last word): a building or a decoration to be drawn, or a glyph after "@"; "": nothing
        // what a resident asks for, as in the journal (step U924)
        static string AskShows(Wish w) => w.dk != "" ? w.dk : w.ty == "path" ? "@path" : "@land";
        string CardShows(string step)
        {
            if (cardAsked) return AskShows(View.Wishes.Now); if (Construction.Kinds.ContainsKey(step)) return step;
            switch (step)
            {
                case "earth": return "@land"; case "sail": case "boat": case "archipelago": return "boat"; case "port": return "pier"; case "office": return "port"; case "stonecircle": return "telescope"; case "journal": return "@look";
                case "campaign": foreach (var a in CampaignAims.Of(View.Sites)) if (!a.Done) return a.Kind == "lands" ? "boat" : a.Kind == "wonders" ? "statue" : a.Kind == "time" ? "sundial" : a.Kind == "food" ? "basket" : a.Kind == "seals" ? "portbank" : a.Kind == "venue" ? "songcourt" : a.Kind; return "songcourt";
                default: return "";
            }
        }
        // step U924: a long request took two thirds of the view's width: in the campaign a card on the map is no wider than CARD, and longer words stand in even lines
        const float CARD = 400;
        float CardWide(GUIStyle style, string words, float more, float u) { float w = style.CalcSize(new GUIContent(words)).x + more; return !Pictured || w <= CARD * u ? w : Lettering.Even(style, words, CARD * u); }
        void CardPicture(Rect card, string key)
        {
            float u = U, s = Mathf.Min(44 * u, card.height - 10 * u); var at = new Rect(card.x + 9 * u + (44 * u - s) * .5f, card.y + (Mathf.Min(card.height, 56 * u) - s) * .5f, s, s); if (key.StartsWith("@wonder")) { var wonder = sites != null ? sites.Wonder(key[7] - '0') : null; if (wonder != null) GUI.DrawTexture(at, wonder, ScaleMode.ScaleToFit, true); return; } if (key.StartsWith("@")) { at = new Rect(at.x + 5 * u, at.y + 5 * u, 34 * u, 34 * u); Glyph(at, key.Substring(1)); return; }
            var tex = AnyPicture(key); if (tex != null) GUI.DrawTexture(at, tex, ScaleMode.ScaleToFit, true);
        }
    }
}
