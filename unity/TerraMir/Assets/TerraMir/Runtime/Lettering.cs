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
        public static int Fit(GUIStyle style, string text, float wide)
        {
            int was = style.fontSize, least = Mathf.CeilToInt(was * .8f); while (style.fontSize > least && style.CalcSize(new GUIContent(text)).x > wide) style.fontSize--; return was;
        }

        // the title of a panel: `size` points high
        public static GUIStyle Head(GUIStyle from, int size) => new GUIStyle(from) { fontSize = size, font = Title != null ? Title : from.font, fontStyle = Title != null ? FontStyle.Normal : FontStyle.Bold };
    }
}
