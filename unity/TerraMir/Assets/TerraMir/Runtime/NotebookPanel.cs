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
            GUI.Label(new Rect(card.x + pad, card.y + pad, cw - 2 * pad, 26 * u), "Блокнот наблюдений. " + book.Summary(), titleStyle);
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
            book.Offer(false);
            float nowH = book.Offers.Count > 0 ? 34 * u + book.Offers.Count * (headH + 4 * u) : 0, total = nowH + book.Groups.Length * (headH + 6 * u);
            foreach (float h in bookH) total += h;
            Draw(view, ref bookScroll, 0, total);
            bookScroll = GUI.BeginScrollView(view, bookScroll, new Rect(0, 0, iw, total));
            float y = nowH; int open = bookGroup;
            if (nowH > 0)                                        // step U685: what goes on now; the button takes the camera there
            {
                string show = "Показать"; float bw = W(show);
                GUI.Label(new Rect(0, 2 * u, iw, 26 * u), Notebook.GOING, labelBold);
                for (int n = 0; n < book.Offers.Count; n++)
                {
                    int k = book.Offers[n]; float ry = 30 * u + n * (headH + 4 * u);
                    GUI.Label(new Rect(0, ry + 10 * u, iw - bw - 8 * u, headH - 10 * u), k < 0 ? Notebook.OVER : book.List[k].n, k < 0 ? bookNot : label);
                    if (k < 0 || !GUI.Button(new Rect(iw - bw, ry, bw, headH), show, btnOn)) continue;
                    GUI.EndScrollView(); bookOpen = journalOpen = false; GoSee(book, k); return;
                }
            }
            for (int g = 0; g < book.Groups.Length; g++)
            {
                bool now = g == bookGroup;
                if (GUI.Button(new Rect(0, y, iw, headH), (now ? "– " : "+ ") + book.Groups[g] + ": " + book.SeenIn(g) + " из " + book.SizeOf(g), now ? btnOn : btn))
                {
                    open = now ? -1 : g; bookScroll.y = open < 0 ? 0 : nowH + g * (headH + 6 * u);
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

        // the camera to an entry's place, so that a thing on a hill comes to the middle of the screen too
        void GoSee(Notebook book, int k)
        {
            book.Place(k, out double x, out double y, out double z); GoThere(book, k, x, y, z);
        }
        void GoThere(Notebook book, int k, double x, double y, double z, bool near = false)   // near: from where the camera is, if that is nearer
        {
            float up = ((float)y - 1.2f) / Mathf.Tan(Rig.pitch);
            Rig.FlyTo((float)x - up * Mathf.Sin(Rig.yaw), (float)z - up * Mathf.Cos(Rig.yaw), Mathf.Max(near ? Mathf.Clamp(Rig.dist, 12, book.List[k].f != 0 ? 20 : 14) : book.List[k].f != 0 ? 20 : 14, Passing.Flies(y, View.Land.StandY(x, z)) ? (float)Passing.Room(y, Rig.pitch) : 0), true);   // step U825: far enough to see a flier whole
        }

        static string BookText(Notebook book, int k) => "<b>" + book.List[k].n + "</b>\n" + book.Line(k);
    }
}
