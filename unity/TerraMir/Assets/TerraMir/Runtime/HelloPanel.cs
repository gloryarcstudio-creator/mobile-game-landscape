// Step U714: the first minutes of a new game. A sheet tells in four rows what the game is about and how the map is touched, and until the first house is begun
// a golden frame beats round the one thing to press: the next-step card, then the house in the menu, then «Готово».
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        bool helloOpen, helloAsked; Vector2 helloScroll; GUIStyle helloWords; float helloU;

        public static bool Greets = true;   // the headless stand opens its made-up towns without the sheet
        void HelloTurn()
        {
            if (helloAsked) return; helloAsked = true;
            helloOpen = Greets && !View.Loaded && !View.IsArtPreview && Novice; if (helloOpen && View.Land.ArtRevision >= 455 && BeginLanding()) helloOpen = false;      // step U1203: first they come over the sea
        }

        // the campaign has begun and no house stands or is being built yet
        bool Novice { get { if (View.Sites == null || !View.Sites.Campaign.Active || View.Sites.Campaign.Stage > 0) return false; foreach (var b in View.Sites.List) if (b.T == "house" && !b.Ruin) return false; return true; } }

        static readonly (string pic, string name, string words)[] HELLO =
        {
            ("house", "Постройте поселение", "Пять жителей высадились на берег и ждут первый дом. Что делать дальше, подскажет карточка «Следующий шаг»."),
            ("barrow", "Меняйте сам остров", "Землю можно поднимать и опускать, через воду прокладывать мосты, по склонам ставить лестницы."),
            ("boat", "Открывайте новые земли", "Стройки и экспедиции идут по часам, даже когда игра закрыта."),
            ("telescope", "Осмотритесь", "Один палец двигает карту, два меняют масштаб и поворачивают вид. Коснитесь дома, жителя или зверя, чтобы узнать о нём.")
        };

        void DrawHello(float u, float left, float right, float top, float bottom)
        {
            if (helloWords == null || helloU != u) { helloU = u; helloWords = new GUIStyle(label) { fontSize = Mathf.RoundToInt(13 * u), wordWrap = true }; helloWords.padding = new RectOffset(0, 0, 0, 0); }
            float foot = 50 * u, row = Mathf.Clamp((bottom - top - 118 * u - foot) / HELLO.Length - 6 * u, 62 * u, 72 * u), total = HELLO.Length * (row + 6 * u);      // step U848: the button stays in sight on a low screen too
            if (!(SheetOf("Синий пролив", 600 * u, total + foot, left, right, top, bottom, u, ref helloOpen, "Пять жителей и целый архипелаг") is Rect view)) return; var start = new Rect(view.x, view.yMax - 44 * u, view.width, 42 * u); view.height -= foot; float wide = Inner(view, total, u), y = 0; Draw(view, ref helloScroll, 0, total); helloScroll = GUI.BeginScrollView(view, helloScroll, new Rect(0, 0, wide, total));
            foreach (var (pic, name, words) in HELLO)
            {
                var r = new Rect(0, y, wide, row); GUI.Box(r, GUIContent.none, hintStyle); var tex = AnyPicture(pic); if (tex != null) GUI.DrawTexture(new Rect(8 * u, y + (row - 58 * u) / 2, 58 * u, 58 * u), tex);
                GUI.Label(new Rect(76 * u, y + (row > 68 * u ? 6 : 3) * u, wide - 88 * u, 22 * u), name, aimName); GUI.Label(new Rect(76 * u, y + (row > 68 * u ? 30 : 25) * u, wide - 88 * u, row - (row > 68 * u ? 34 : 27) * u), words, helloWords); y += row + 6 * u;
            }
            GUI.EndScrollView(); if (GUI.Button(start, "Начать", btnOn)) helloOpen = false;
        }

        // light that beats round what is to be pressed next, only until the first house is begun
        bool noviceNow; float noviceNext, haloUnit; GUIStyle halo;
        void Nudge(Rect r, float u)
        {
            if (Event.current.type != EventType.Repaint) return; if (Time.unscaledTime >= noviceNext) { noviceNext = Time.unscaledTime + .3f; noviceNow = Novice; } if (!noviceNow) return;
            if (halo == null || haloUnit != u) { haloUnit = u; IslandUI.Halo(halo = new GUIStyle()); }
            float beat = .5f + .5f * Mathf.Sin(Time.unscaledTime * 4.2f), wide = (1 + 2 * beat) * u; var was = GUI.color; GUI.color = new Color(1, 1, 1, (.7f + .3f * beat) * comes);
            halo.Draw(new Rect(r.x - wide, r.y - wide, r.width + 2 * wide, r.height + 2 * wide), GUIContent.none, false, false, false, false); GUI.color = was;
        }
    }
}
