// Step U840: the menu under its button. Above, the two things to do; then the switches, which show their state, and how the picture is drawn; below, the help, the game for another phone
// (Runtime/MovePanel), what a report needs (Runtime/Faults), and a new start. Before, it was one pile of buttons whose words said «вкл» and «выкл».
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        static readonly string[] GRAPHICS = { "Экономная", "Авто", "Высокая" };
        bool howOpen; Vector2 settingsScroll; GUIStyle settingsHead, settingsName, settingsSmall; float settingsU;

        // a button that carries its state: the picture, the name and a small switch
        bool Switch(Rect r, string glyph, string name, bool on, bool enabled = true)
        {
            bool hit = Key(r, glyph, name, false, enabled); float s = 38 * U; if (Event.current.type == EventType.Repaint) Glyph(new Rect(r.xMax - s - 7 * U, r.y + (r.height - s) / 2, s, s), on ? "on" : "off", false, enabled ? 1 : .45f); return hit;
        }

        // Step U929: how loud, in five bars; a touch or a slide along them, and the picture before them silences it. The answer is the new level or -1
        string levelHeld;
        int LevelBars(Rect r, string glyph, string name, int now, bool enabled)
        {
            float u = U, wide = 16 * u, from = r.xMax - Core.Sound.LEVELS * wide - 6 * u; var e = Event.current; GUI.Box(r, GUIContent.none, hintStyle);
            if (e.type == EventType.Repaint)
            {
                Glyph(new Rect(r.x + 9 * u, r.y + (r.height - 22 * u) / 2, 22 * u, 22 * u), glyph, false, enabled && now > 0 ? 1 : .4f); int size = Lettering.Fit(settingsName, name, from - r.x - 41 * u, .7f); GUI.Label(new Rect(r.x + 38 * u, r.y, from - r.x - 38 * u, r.height), name, settingsName); settingsName.fontSize = size;
                var was = GUI.color; if (!enabled) GUI.color = Pale(.45f); for (int k = 1; k <= Core.Sound.LEVELS; k++) { float high = (8 + 3.4f * k) * u; GUI.Box(new Rect(from + (k - 1) * wide + 2.5f * u, r.y + r.height / 2 + 12.5f * u - high, 11 * u, high), GUIContent.none, k <= now ? filled : trough); } GUI.color = was;
            }
            if (!enabled) return -1; int At() => Mathf.Clamp(Mathf.FloorToInt((e.mousePosition.x - from) / wide) + 1, 0, Core.Sound.LEVELS);
            if (e.type == EventType.MouseDown && r.Contains(e.mousePosition)) { drawing = false; levelHeld = null; if (e.mousePosition.x >= from - 8 * u) levelHeld = name; int to = levelHeld != null ? At() : now > 0 ? 0 : Core.Sound.LEVELS; e.Use(); return to != now ? to : -1; }
            if (levelHeld != name) return -1; if (e.type == EventType.MouseDrag) { int to = At(); e.Use(); return to != now ? to : -1; } if (e.rawType == EventType.MouseUp) levelHeld = null; return -1;
        }

        void DrawSettings(float u, float left, float right, float top, float bottom)
        {
            if (settingsHead == null || settingsU != u)
            {
                settingsU = u; settingsName = new GUIStyle(label) { fontSize = Mathf.RoundToInt(15 * u), alignment = TextAnchor.MiddleLeft, wordWrap = false }; settingsHead = new GUIStyle(label) { fontSize = Mathf.RoundToInt(13 * u), alignment = TextAnchor.LowerLeft, wordWrap = false };
                settingsHead.normal.textColor = new Color(.42f, .33f, .22f); settingsSmall = new GUIStyle(settingsHead) { fontSize = Mathf.RoundToInt(12 * u), alignment = TextAnchor.MiddleRight };
            }
            var sound = SoundView.Now; bool campaign = View.Sites.Campaign.Active, phone = Phone.Tells && campaign, light = Look != null && Look.Available; float row = 44 * u, high = 38 * u, head = 24 * u;
            int switches = (sound == null ? 0 : sound.Mixes ? 4 : 2) + 2 + (campaign ? 1 : 0) + (phone ? 1 : 0) + (sound != null && Phone.Feels ? 1 : 0); bool free = View.Freetime != null && Pictured; float inside = (free ? 2 : 1) * row + head + ((switches + 1) / 2 + 1) * row + head + 2 * row;
            float wide = Mathf.Min(440 * u, right - left), tall = Mathf.Min(inside + 104 * u, bottom - top - 58 * u); var panel = new Rect(right - wide, top + 50 * u, wide, tall); IslandUI.Lay(panel, box);   // step U671: under its own button
            GUI.Label(new Rect(panel.x + 18 * u, panel.y + 13 * u, wide - 36 * u, 28 * u), "Синий пролив", titleStyle); GUI.Label(new Rect(panel.xMax - 218 * u, panel.y + 9 * u, 200 * u, 34 * u), Pacing, settingsSmall);
            var view = new Rect(panel.x + 15 * u, panel.y + 47 * u, wide - 30 * u, tall - 100 * u); float w = Inner(view, inside, u), half = (w - 8 * u) / 2, y = 0; int put = 0; Draw(view, ref settingsScroll, 0, inside);
            settingsScroll = GUI.BeginScrollView(view, settingsScroll, new Rect(0, 0, w, inside));
            Rect Next() { var r = new Rect(put % 2 * (half + 8 * u), y, half, high); if (put++ % 2 == 1) y += row; return r; }
            void Head(string words) { if (put % 2 == 1) y += row; put = 0; if (words == "") return; GUI.Label(new Rect(3 * u, y - 4 * u, w, head), words, settingsHead); y += head; }

            float third = (w - 16 * u) / 3; Rect Third(int k) => free ? Next() : new Rect(k * (third + 8 * u), y, third, high);      // step U875: three in the first row; step U1241: or two rows of two
            bool home = Key(Third(0), "home", "Домой"), photo = Key(Third(1), "camera", "Снимок"), stroll = Key(Third(2), "people", "Прогулка"), plays = free && Key(Third(3), "kite", "Занятия"); if (!free) y += row; Head("Настройки");
            if (sound != null)   // step U628
            {
                if (Switch(Next(), "sound", "Звук", sound.On)) { sound.On = !sound.On; sound.Sounds.Tap(); }
                void Level(SoundView.Part part, string glyph, string name) { int to = LevelBars(Next(), glyph, name, sound.Step(part), sound.On); if (to >= 0) { sound.Step(part, to); sound.Sounds.Tap(); } }
                if (sound.Mixes) { Level(SoundView.Part.Music, "music", "Музыка"); Level(SoundView.Part.Nature, "leaf", "Природа"); Level(SoundView.Part.Effects, "build", "Эффекты"); }
                else if (Switch(Next(), "music", "Музыка", sound.On && sound.Music, sound.On)) sound.Music = !sound.Music;
            }
            if (Switch(Next(), "sun", "Цвет и свет", light && Look.IsEnhanced, light)) Look.Toggle();
            if (campaign && Switch(Next(), "pin", "Значки", BadgesOn)) BadgesOn = !BadgesOn;                    // step U711
            if (phone && Switch(Next(), "bell", "Напоминания", Remind == 1)) RemindSwitch();                    // step U720
            if (sound != null && Phone.Feels && Switch(Next(), "feel", "Отклик", sound.Feels)) { sound.Feels = !sound.Feels; sound.Sounds.Tap(); }      // step U844
            if (Switch(Next(), "large", "Крупный вид", Large)) Large = !Large;      // step U848
            Head("");
            GUI.Box(new Rect(0, y, w, high), GUIContent.none, hintStyle); if (Pictured && Event.current.type == EventType.Repaint) Glyph(new Rect(9 * u, y + 7 * u, 24 * u, 24 * u), "screen");
            GUI.Label(new Rect(39 * u, y, 76 * u, high), "Графика", settingsName); int now = IslandQuality.High ? 2 : IslandQuality.Auto ? 1 : 0, many = Application.isMobilePlatform ? 3 : 2; float from = 112 * u, each = (w - from) / many;
            for (int k = 0, at = 0; k < 3; k++)
            {
                if (k == 1 && many == 2) continue; var style = now == k ? btnOn : btn; int size = Lettering.Fit(style, GRAPHICS[k], each - 5 * u, .7f);
                bool hit = GUI.Button(new Rect(from + at++ * each, y + 4 * u, each - 5 * u, 29 * u), GRAPHICS[k], style); style.fontSize = size; if (hit && now != k) IslandQuality.Choose(k);
            }
            y += row; Head("Игра");
            if (Key(Next(), "help", "Как играть")) { howOpen = true; howNew = settingsOpen = false; jScroll = Vector2.zero; }
            if (Key(Next(), "carry", "Перенести мир")) OpenMove();
            if (Key(Next(), "letter", "Для отзыва")) { GUIUtility.systemCopyBuffer = Faults.Report(View); Toast("Сведения об игре и телефоне скопированы. Вставьте их в сообщение с отзывом", false, 4.5f); }
            bool armed = Time.unscaledTime < resetArm, again = Key(Next(), "again", armed ? "Точно заново?" : "Начать заново", armed);
            GUI.EndScrollView(); if (Key(new Rect(panel.x + 15 * u, panel.yMax - 47 * u, 160 * u, 36 * u), "news", "Что нового")) OpenUpdates(0, 99);
            if (GUI.Button(new Rect(panel.xMax - 106 * u, panel.yMax - 47 * u, 91 * u, 36 * u), "Закрыть", btn)) { settingsOpen = false; resetArm = -1; }

            if (home) { Rig.FlyTo(Guide.HallI + .5f, Guide.HallJ + .5f, 28, false, true); settingsOpen = false; } if (plays) OpenFreetime(); if (photo) OpenSnap(); if (stroll) { settingsOpen = false; StrollNear(); }   // step U646, step U842
            if (again && !armed) resetArm = Time.unscaledTime + 3.5f; else if (again) { resetArm = -1; settingsOpen = false; SetEarth(false); SetBuild(false); View.NewWorld(); }
        }

        // «Как играть» (Core/HowTo)
        void DrawHow(float u, float left, float right, float top, float bottom)
        {
            JournalStyles(u); if (!(SheetOf("Как играть", 640 * u, ROOMY * u, left, right, top, bottom, u, ref howOpen) is Rect view)) return;
            float w = Inner(view, jHigh, u), y = 0; Draw(view, ref jScroll, 0, jHigh); jScroll = GUI.BeginScrollView(view, jScroll, new Rect(0, 0, w, jHigh));
            foreach (var (pic, name, words) in HowTo.Rows) Card(ref y, w, view.height, u, pic, name, words, -1, "", false); jHigh = y; GUI.EndScrollView();
        }
    }
}
