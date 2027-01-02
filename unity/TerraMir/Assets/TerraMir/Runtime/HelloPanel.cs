// Step U714: the first minutes of a new game. A sheet tells in four rows what the game is about and how the map is touched, and until the first house is begun
// a golden frame beats round the one thing to press: the next-step card, then the house in the menu, then «Готово».
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        bool helloOpen, helloAsked; Vector2 helloScroll; float helloFrom = -1;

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
            ("house", "Постройте поселение", "Начните с первого дома. Путь подскажет карточка «Следующий шаг»."),
            ("barrow", "Меняйте сам остров", "Поднимайте и опускайте землю, стройте мосты и лестницы."),
            ("boat", "Открывайте новые земли", "Стройки и экспедиции идут, даже когда игра закрыта."),
            ("telescope", "Осмотритесь", "Палец двигает карту, два поворачивают её. Коснитесь дома, жителя или зверя.")
        };

        // step U1293: the first day painted, five people on the sand before their island; what there is to do on four tiles, and one button
        void DrawHello(float u, float left, float right, float top, float bottom)
        {
            Stagestyles(u); if (helloFrom < 0) helloFrom = Time.unscaledTime; float t = Time.unscaledTime - helloFrom, wide = Mathf.Min(right - left, 660 * u), pad = 14 * u, gap = 8 * u, tile = 78 * u, pic = 168 * u, under = 32 * u, foot = 54 * u, room = bottom - top - 34 * u; int across = wide < 480 * u ? 1 : 2, lines = (HELLO.Length + across - 1) / across; float list = lines * (tile + gap) - gap, high = pic + under + list + foot + pad;
            if (high > room) { pic = Mathf.Max(100 * u, pic - (high - room)); high = Mathf.Min(room, pic + under + list + foot + pad); } var all = new Rect(0, 0, Screen.width, Screen.height); drawn.Add(all); Shade(all, .14f, .22f, .23f, .65f); var panel = new Rect((left + right - wide) / 2, SheetTop(top, bottom, high, u), wide, high); IslandUI.Lay(panel, box); var face = Stagehead(panel, pic, StageArt.HOME + Vista.DAY, false, t, u); Stageribbon(panel, face, "ДОБРО ПОЖАЛОВАТЬ", "Синий пролив", t, u);
            var view = new Rect(panel.x + pad, face.yMax + under, wide - 2 * pad, panel.yMax - pad - foot - face.yMax - under); bool slides = list > view.height + 3 * u; float inner = slides ? Inner(view, list, u) : view.width, tw = (inner - gap * (across - 1)) / across; if (slides) { Draw(view, ref helloScroll, 0, list); helloScroll = GUI.BeginScrollView(view, helloScroll, new Rect(0, 0, inner, list)); } else GUI.BeginGroup(new Rect(view.x, view.y, view.width, view.height + 20 * u)); var was = GUI.color;
            for (int k = 0; k < HELLO.Length; k++) { float q = Mathf.Clamp01((t - .45f - .1f * k) / .3f), up = (1 - q) * (1 - q) * 16 * u; GUI.color = new Color(1, 1, 1, q); Stagetile(new Rect(k % across * (tw + gap), k / across * (tile + gap) + up, tw, tile), AnyPicture(HELLO[k].pic), null, HELLO[k].name, HELLO[k].words, "", false, u); }
            GUI.color = was; if (slides) GUI.EndScrollView(); else GUI.EndGroup(); float bw = Mathf.Min(260 * u, wide - 2 * pad); if (GUI.Button(new Rect(panel.center.x - bw / 2, panel.yMax - pad - 42 * u, bw, 42 * u), "Начать", btnOn)) { helloOpen = false; SoundView.Now?.Sounds.Ok(); }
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
