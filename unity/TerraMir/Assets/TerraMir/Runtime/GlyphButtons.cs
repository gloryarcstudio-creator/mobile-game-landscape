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
        GUIStyle sideBtn, sideBtnOn, tallBtn, tallBtnOn, wideBtn, wideBtnOn, taskPic; GUIStyle glyphOf; readonly Dictionary<string, float> tallWide = new Dictionary<string, float>(), sideWide = new Dictionary<string, float>();
        bool Pictured => View.Land.ArtRevision >= 455;

        void GlyphStyles(float u)
        {
            if (glyphOf == btn) return; glyphOf = btn; tallWide.Clear(); sideWide.Clear(); int near = (int)(9 * u), beside = (int)((9 + SIDE + 6) * u);
            GUIStyle Of(GUIStyle from, TextAnchor at, int left, int right, float size, int low) { var s = new GUIStyle(from) { alignment = at, fontSize = Mathf.RoundToInt(size * u) }; s.padding = new RectOffset(left, right, (int)(5 * u), low); return s; }
            sideBtn = Of(btn, TextAnchor.MiddleLeft, beside, near, 15, (int)(5 * u)); sideBtnOn = Of(btnOn, TextAnchor.MiddleLeft, beside, near, 15, (int)(5 * u)); wideBtn = Of(btn, TextAnchor.MiddleCenter, beside, near, 15, (int)(5 * u)); wideBtnOn = Of(btnOn, TextAnchor.MiddleCenter, beside, near, 15, (int)(5 * u));
            tallBtn = Of(btn, TextAnchor.LowerCenter, (int)(4 * u), (int)(4 * u), 13, (int)(5 * u)); tallBtnOn = Of(btnOn, TextAnchor.LowerCenter, (int)(4 * u), (int)(4 * u), 13, (int)(5 * u)); taskPic = new GUIStyle(taskStyle); taskPic.padding = new RectOffset((int)(60 * u), (int)(10 * u), (int)(6 * u), (int)(6 * u));
        }

        // how wide a button of these words is with the picture beside or over them
        float SideW(string text) { if (!Pictured) return W(text); GlyphStyles(U); if (!sideWide.TryGetValue(text, out float w)) { if (sideWide.Count > 200) sideWide.Clear(); var t = new GUIContent(text); sideWide[text] = w = Mathf.Ceil(Mathf.Max(sideBtn.CalcSize(t).x, sideBtnOn.CalcSize(t).x)) + 2 * U; } return w; }
        float TallW(string text) { if (!Pictured) return W(text); GlyphStyles(U); if (!tallWide.TryGetValue(text, out float w)) { if (tallWide.Count > 200) tallWide.Clear(); var t = new GUIContent(text); tallWide[text] = w = Mathf.Max(64 * U, Mathf.Ceil(Mathf.Max(tallBtn.CalcSize(t).x, tallBtnOn.CalcSize(t).x)) + 6 * U); } return w; }

        // middle: the words stand in the middle of a wide button; tip: what the button is called where the picture says it
        bool Key(Rect r, string glyph, string text, bool on = false, bool enabled = true, bool middle = false, string tip = null)
        {
            if (!Pictured) return Button(r, text, on, enabled);
            float u = U; GlyphStyles(u); bool tall = text != "" && r.height > 50 * u; drawn.Add(r); bool was = GUI.enabled; GUI.enabled = was && enabled; var style = tall ? on ? tallBtnOn : tallBtn : middle ? on ? wideBtnOn : wideBtn : on ? sideBtnOn : sideBtn;
            bool hit = tip != null ? GUI.Button(r, new GUIContent(text, tip), style) : GUI.Button(r, text, style);
            if (Event.current.type == EventType.Repaint)
            {
                float s = (tall ? 28 : text == "" ? 26 : SIDE) * u; var at = tall ? new Rect(r.x + (r.width - s) * .5f, r.y + 5 * u, s, s) : text == "" ? new Rect(r.x + (r.width - s) * .5f, r.y + (r.height - s) * .5f, s, s) : new Rect(r.x + 9 * u, r.y + (r.height - s) * .5f, s, s);
                Glyph(at, glyph, on, GUI.enabled ? 1 : .45f);
            }
            GUI.enabled = was; if (hit) SoundView.Now?.Sounds.Tap(); return hit;
        }

        void Glyph(Rect at, string glyph, bool bright = false, float seen = 1)
        {
            at.x = Mathf.Round(at.x); at.y = Mathf.Round(at.y); var tex = IslandUI.Glyph(glyph, Mathf.RoundToInt(at.width), bright); if (tex == null) return;
            at.width = at.height = tex.width; if (seen >= 1) { GUI.DrawTexture(at, tex); return; } var was = GUI.color; GUI.color = new Color(1, 1, 1, seen); GUI.DrawTexture(at, tex); GUI.color = was;
        }

        // what the next-step card shows for what it asks (Guide.Phase's last word): a building or a decoration to be drawn, or a glyph after "@"; "": nothing
        string CardShows(string step)
        {
            if (cardAsked) return "@people"; if (Construction.Kinds.ContainsKey(step)) return step;
            switch (step)
            {
                case "earth": return "@land"; case "sail": case "boat": case "archipelago": return "boat"; case "port": return "pier"; case "office": return "port"; case "stonecircle": return "telescope"; case "journal": return "@look";
                case "campaign": foreach (var a in CampaignAims.Of(View.Sites)) if (!a.Done) return a.Kind == "lands" ? "boat" : a.Kind == "wonders" ? "statue" : a.Kind == "time" ? "sundial" : a.Kind == "food" ? "basket" : a.Kind == "seals" ? "portbank" : a.Kind == "venue" ? "songcourt" : a.Kind; return "songcourt";
                default: return "";
            }
        }
        void CardPicture(Rect card, string key)
        {
            float u = U, s = 44 * u; var at = new Rect(card.x + 9 * u, card.y + (Mathf.Min(card.height, 56 * u) - s) * .5f, s, s); if (key.StartsWith("@")) { at = new Rect(at.x + 5 * u, at.y + 5 * u, 34 * u, 34 * u); Glyph(at, key.Substring(1)); return; }
            var tex = AnyPicture(key); if (tex != null) GUI.DrawTexture(at, tex, ScaleMode.ScaleToFit, true);
        }
    }
}
