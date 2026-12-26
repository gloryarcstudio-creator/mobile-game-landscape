// Step U826: the game's own letters. Everything was written in whatever font the phone has; the page's storybook look (v410, Glory's choice) had Nunito for the text and Lora for the titles. They are here now
// as Resources/TerraMir/Fonts (made by unity/tools/fonts/make.py), with lines as high as before, so every panel keeps its measures. The bold letters are drawn as such: a phone makes bold by smearing.
using UnityEngine;

namespace TerraMir
{
    public static class Lettering
    {
        public static Font Text { get; private set; }
        public static Font Strong { get; private set; }
        public static Font Title { get; private set; }
        public static FontStyle Fat => Strong != null ? FontStyle.Normal : FontStyle.Bold;      // without the font: the phone's bold
        static bool asked;

        // before any style is made
        public static void Dress()
        {
            if (!asked) { asked = true; Text = Load("Text"); Strong = Load("Strong"); Title = Load("Title"); } if (Text != null && GUI.skin.font != Text) GUI.skin.font = Text;
        }
        static Font Load(string name) => Resources.Load<Font>("TerraMir/Fonts/" + name);

        // step U888: how high the place of a line must be for whole letters: Unity shows nothing below it, nor in the padding of its style, and in the
        // names of the cards «Дом управления» had lost its feet on a small screen
        public static float High(GUIStyle style, float line) => Mathf.Max(line, style.fontSize * 1.15f) + style.padding.vertical;

        // a line that has to stand in `wide`: a word longer than its place is set a little smaller. Returns the size to give back afterwards
        public static int Fit(GUIStyle style, string text, float wide, float smallest = .8f)
        {
            int was = style.fontSize, least = Mathf.CeilToInt(was * smallest); while (style.fontSize > least && style.CalcSize(new GUIContent(text)).x > wide) style.fontSize--; return was;
        }

        // step U899: words that take several lines in `wide` stand in the narrowest place with as many: no last word alone on its line
        static string evenOf; static GUIStyle evenIn; static float evenFrom, evenWide; static int evenSize;
        public static float Even(GUIStyle style, string text, float wide)
        {
            if (evenOf == text && evenIn == style && evenFrom == wide && evenSize == style.fontSize) return evenWide; var words = new GUIContent(text); float high = style.CalcHeight(words, wide), least = wide * .5f, most = wide;
            if (style.CalcSize(words).x > wide) for (int k = 0; k < 8; k++) { float mid = (least + most) / 2; if (style.CalcHeight(words, mid) > high + .5f) least = mid; else most = mid; }
            evenOf = text; evenIn = style; evenFrom = wide; evenSize = style.fontSize; return evenWide = Mathf.Ceil(most);
        }

        // the title of a panel: `size` points high
        public static GUIStyle Head(GUIStyle from, int size) => new GUIStyle(from) { fontSize = size, font = Title != null ? Title : from.font, fontStyle = Title != null ? FontStyle.Normal : FontStyle.Bold };
    }
}
