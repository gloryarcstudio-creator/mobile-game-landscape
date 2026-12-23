// The notebook's sheet over the journal (step U642, openObs): the eight groups, one of them unfolded; ✓ and when it was noted, or ?
// and only the hint. The rows' heights are kept while nothing changes, and only the rows in sight are drawn.
using UnityEngine;
using TerraMir.Core;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        bool bookOpen; int bookGroup = -1; Vector2 bookScroll;
        float[] bookH; string bookKey;
        GUIStyle bookSeen, bookNot;

        // the journal's row that opens it: its height, 0 while there is no notebook yet
        float BookRow(float x, float y, float w, float u)
        {
            var book = View.Notebook;
            if (book == null || !book.Open) return 0;
            if (GUI.Button(new Rect(x, y, w, 40 * u), "Блокнот наблюдений: замечено " + book.Count + " из " + book.List.Length, btnOn)) { bookOpen = true; bookGroup = -1; bookScroll = Vector2.zero; }
            return 48 * u;
        }

        void DrawBook(float u, float left, float right, float top, float bottom)
        {
            var book = View.Notebook;
            var all = new Rect(0, 0, Screen.width, Screen.height);
            drawn.Add(all);
            var oldC = GUI.color;
            GUI.color = new Color(0, 0, 0, .45f); GUI.DrawTexture(all, Texture2D.whiteTexture); GUI.color = oldC;
            if (bookSeen == null || bookSeen.fontSize != label.fontSize)
            {
                bookSeen = new GUIStyle(label) { richText = true };
                bookNot = new GUIStyle(rowDone) { richText = true, fontSize = label.fontSize };
            }
            float pad = 12 * u, cw = Mathf.Min(right - left, 560 * u), ch = Mathf.Min(bottom - top - 34 * u, 720 * u), closeH = 40 * u, headH = 40 * u, markW = 20 * u;
            var card = new Rect((Screen.width - cw) * .5f, top + 30 * u, cw, ch);
            GUI.Box(card, GUIContent.none, box); GUI.Box(card, GUIContent.none, box);
            labelBold.normal.textColor = IslandUI.Ink;
            GUI.Label(new Rect(card.x + pad, card.y + pad, cw - 2 * pad, 26 * u), "Блокнот наблюдений. " + book.Summary(), labelBold);
            float helpH = label.CalcHeight(new GUIContent(Notebook.HELP), cw - 2 * pad);
            GUI.Label(new Rect(card.x + pad, card.y + pad + 28 * u, cw - 2 * pad, helpH), Notebook.HELP, label);
            float from = pad + 36 * u + helpH;
            var view = new Rect(card.x + pad, card.y + from, cw - 2 * pad, ch - from - pad - closeH - 8 * u);
            float iw = view.width - 20 * u, tw = iw - markW;
            string key = bookGroup + "/" + book.Count + "/" + iw + "/" + label.fontSize;
            if (bookH == null || bookKey != key)
            {
                bookH = new float[book.List.Length]; bookKey = key;
                for (int k = 0; k < bookH.Length; k++) if (book.List[k].g == bookGroup) bookH[k] = bookSeen.CalcHeight(new GUIContent(BookText(book, k)), tw) + 8 * u;
            }
            float total = book.Groups.Length * (headH + 6 * u);
            foreach (float h in bookH) total += h;
            var e = Event.current;
            if (e.type == EventType.MouseDrag && view.Contains(e.mousePosition)) { bookScroll.y = Mathf.Clamp(bookScroll.y - e.delta.y, 0, Mathf.Max(0, total - view.height)); e.Use(); }
            bookScroll = GUI.BeginScrollView(view, bookScroll, new Rect(0, 0, iw, total));
            float y = 0; int open = bookGroup;
            for (int g = 0; g < book.Groups.Length; g++)
            {
                bool now = g == bookGroup;
                if (GUI.Button(new Rect(0, y, iw, headH), (now ? "– " : "+ ") + book.Groups[g] + ": " + book.SeenIn(g) + " из " + book.SizeOf(g), now ? btnOn : btn))
                {
                    open = now ? -1 : g; bookScroll.y = open < 0 ? 0 : g * (headH + 6 * u);
                }
                y += headH + 6 * u;
                if (!now) continue;
                for (int k = 0; k < bookH.Length; k++)
                {
                    if (bookH[k] <= 0) continue;
                    if (y + bookH[k] > bookScroll.y && y < bookScroll.y + view.height)
                    {
                        var st = book.When[k] >= 0 ? bookSeen : bookNot;
                        GUI.Label(new Rect(0, y, markW, 24 * u), book.When[k] >= 0 ? "✓" : "?", st);
                        GUI.Label(new Rect(markW, y, tw, bookH[k]), BookText(book, k), st);
                    }
                    y += bookH[k];
                }
            }
            GUI.EndScrollView();
            bookGroup = open;
            if (GUI.Button(new Rect(card.x + pad, card.yMax - pad - closeH, cw - 2 * pad, closeH), "Назад в журнал", btn)) bookOpen = false;
        }

        static string BookText(Notebook book, int k) => "<b>" + book.List[k].n + "</b>\n" + book.Line(k);
    }
}
