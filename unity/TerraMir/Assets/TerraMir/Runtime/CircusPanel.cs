// Step U1288: a dog of the village shows its tricks to the children (Core/Woofshow): they ask in riddles, the player says the trick that is meant; then it leaps through a hoop, and the player gives the sign in time.
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        float circusFrom;

        void PlayCircus()
        {
            var life = View.Wooflife; if (life == null || !life.On) return; if (!life.Begins()) { Toast(Woofshow.Able(life.Play.Mine) ? "Все сейчас заняты. Загляните чуть позже" : "Сначала научите двум трюкам: зрителям нужно что показать", false, 3); return; }
            SoundView.Now?.Sounds.Tap(); woofHeld = false; yardNext = 0; vernLine = ""; vernSince = circusFrom = Time.unscaledTime; life.Greet = a => SoundView.Now?.Greet(a.H != null ? a.H.K : View.Folk.People.IndexOf(a.F), a.H != null);
            life.Ended = first => { Pusslove(8); SoundView.Now?.Sounds.Fanfare(); if (first) Toast(Woofname(life) + " получает в подарок бант. Его видно и на карте", false, 4); }; bool back = freeBack; woofAgain = true; Sit(new Woofview(View)); woofAgain = false; freeBack = back; Rig.Sudden();
        }
        // back to the stick and the tricks
        void Endcircus() { var life = View.Wooflife; life.Ends(); life.Greet = null; life.Ended = null; SoundView.Now?.Sounds.Tap(); yardNext = 0; woofFrom = Time.unscaledTime; bool back = freeBack; woofAgain = true; Sit(new Woofview(View)); woofAgain = false; freeBack = back; Rig.Sudden(); }

        void DrawCircus(float u, float left, float right, float top, float bottom, Woofview y)
        {
            var life = y.Life; var e = Event.current; bool lays = e.type == EventType.Layout; var p = life.Play; var show = life.Circus; float s = 44 * u, gap = 6 * u, kh = 50 * u; Vernstyles(u); if (lays) { string now = y.Says(0); if (now != woofShow) { woofShow = now; yardNext = 0; } if (woofHeld) Wooftouch(life, woofAt, false); }
            // how far the show is: four riddles, three leaps
            {
                float w = 214 * u, h = 44 * u, x = right - w; var at = new Rect(x, top, w, h); GUI.Box(at, GUIContent.none, box); drawn.Add(at); if (e.type == EventType.Repaint) { for (int k = 0; k < Woofshow.ASKS; k++) Glyph(new Rect(x + 13 * u + k * 27 * u, at.y + 10 * u, 24 * u, 24 * u), "paw", false, k < show.At ? 1 : .22f); var was = GUI.color; for (int k = 0; k < Woofshow.HOOPS; k++) { float d = 20 * u; var o = new Rect(x + 130 * u + k * 25 * u, at.y + 12 * u, d, d); GUI.color = k < show.Hoops ? new Color(.93f, .52f, .16f, was.a) : new Color(.45f, .36f, .26f, .28f * was.a); GUI.DrawTexture(o, Racedot, ScaleMode.StretchToFill, true); GUI.color = new Color(.99f, .96f, .88f, was.a); float q = 11 * u; GUI.DrawTexture(new Rect(o.center.x - q / 2, o.center.y - q / 2, q, q), Racedot, ScaleMode.StretchToFill, true); } GUI.color = was; }
            }
            float low = bottom; if (life.Show == "over")
            {
                float w = 168 * u, x = right - s - 8 * u - w; if (Key(new Rect(x, bottom - s, w, s), "play", "Ещё раз", true)) { PlayCircus(); return; } x -= w + 8 * u; if (Key(new Rect(x, bottom - s, w, s), "paw", "К палочке")) { Endcircus(); return; } YardWords(u, left, x - 8 * u, bottom, lays, y.Name(-1), -1);
            }
            else if (life.Show is "hoop" or "bow")
            {
                float w = 196 * u, x = right - s - 8 * u - w; bool now = life.Runs1, due = life.Nearing <= Wooflife.WINDOW && life.Nearing > 0; if (life.Show == "hoop" && Key(new Rect(x, bottom - s - 6 * u, w, s + 6 * u), "paw", "Ап!", due, now, true)) Hupped(life); YardWords(u, left, x - 8 * u, bottom, lays, y.Name(-1), -1);
            }
            else
            {
                float room = right - 8 * u - s - left; int row = room >= Woofing.TRICKS * 104 * u ? Woofing.TRICKS : 3, rows = Woofing.TRICKS / row; float each = Mathf.Min(122 * u, (room - (row - 1) * gap) / row); bool free = life.Answers && !woofHeld; for (int k = 0; k < Woofing.TRICKS; k++)
                {
                    bool knows = p.Mine.Know[k] >= Woofbook.STARS, now = life.Show == "does" && p.Does == k; var at = new Rect(left + k % row * (each + gap), bottom - rows * kh - (rows - 1) * gap + k / row * (kh + gap), each, kh); drawn.Add(at); if (Button(at, Woofing.NAMES[k], now, knows && (free || now)) && free && life.Answer(k)) { SoundView.Now?.Sounds.Tap(); yardNext = 0; }
                }
                low = bottom - rows * (kh + gap) - 10 * u; YardWords(u, left, right - 180 * u, low, lays, y.Name(-1), -1);
            }
            if (e.type == EventType.Repaint) Wooflift(life, u); float since = Time.unscaledTime - circusFrom; if (since < UNVEILS && e.type == EventType.Repaint) { var was = GUI.color; Veil(1 - since / UNVEILS); GUI.color = was; }
            if (life.Line != vernLine) { vernLine = life.Line; vernSince = Time.unscaledTime; yardNext = 0; } if (life.Who != null && life.Line != "") Vernwords(u, left, right, top, life.Who, life.Line);
            if (woofHeld && (e.type == EventType.MouseUp || e.rawType == EventType.MouseUp)) { woofHeld = false; Rig.Scope = null; life.Lift1(); return; }
            if (e.type == EventType.MouseDown) { foreach (var r in drawn) if (r.Contains(e.mousePosition)) return; if (life.Runs1) { Hupped(life); e.Use(); return; } int hit = Wooftouch(life, e.mousePosition, true); if (hit > 0) { woofHeld = true; woofOn = hit; woofAt = e.mousePosition; Rig.Scope = NOTURN; e.Use(); } } else if (woofHeld && e.type == EventType.MouseDrag) { woofAt = e.mousePosition; e.Use(); }
        }
        void Hupped(Wooflife life) { if (life.Hup() > 0) SoundView.Now?.Sounds.Pop(); yardNext = 0; }
    }
}
