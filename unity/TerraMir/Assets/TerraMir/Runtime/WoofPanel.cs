// Step U1276: the player plays with a dog of the village (scene: Core/Wooflife, rules: Core/Woofing). The finger takes the stick and throws it with a swing; six keys say the tricks, each with three little stars for how well the dog knows it; a stroke right after a trick is the praise.
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    sealed class Woofview : Yardview
    {
        public readonly Wooflife Life; readonly double[] at; readonly double turn; readonly bool shows;      // shows: the children look on (step U1288), one sees the whole lawn
        public Woofview(LandView view)
        {
            Life = view.Wooflife; shows = Life.Shows; At = new Building { T = "", I = Life.CellI, J = Life.CellJ, Done = true }; Hint = shows ? "" : "Возьмите палочку и взмахните пальцем вверх"; Times = shows ? "TerraMir.Circustimes" : "TerraMir.Dogtimes"; Names = Goes = new[] { "" }; All = ""; Sight = 0; var o = Evening.Origin(view.Land, At.I, At.J); double x, y, z, t; if (shows) Life.Middle(out x, out y, out z, out t); else Life.Look(out x, out y, out z, out t); at = new[] { x - o[0], y - o[1], z - o[2] };
            double up = Life.Tilt(0), far = Company.Far(Wide(0, false)) - Nigh(0), best = -9, lean = 0; foreach (double a in new[] { Life.Lean1(0), -Life.Lean1(0), .0, .32, -.32 }) { double s = t + a, open = System.Math.Min(far, view.Open(x, y + .10, z, System.Math.Sin(s) * System.Math.Cos(up), System.Math.Sin(up), System.Math.Cos(s) * System.Math.Cos(up), far)) - System.Math.Abs(a - Life.Lean1(0)) * .2; if (open > best) { best = open; lean = a; } }
            turn = System.Math.Abs(t) < 1e-3 ? 1e-3 : t; Sides = new[] { t + lean, t + lean }; Tilts = new[] { up, up };
        }
        public override System.Collections.Generic.IEnumerable<Folk.Person> People(int k) { yield break; } public override double Front(int k) => turn; public override bool Stays(int k) => true; public override double Nearest => .8; public override double[] Seen(int k) => at; public override float Wide(int k, bool upright) => shows ? upright ? .86f : .60f : .30f; public override double Nigh(int k) => .28;
        public override string Name(int k) => PetNames.Name(PetNames.DOG, Life.Dog); public override string Says(int k) => Life.On ? Life.Tells1(PetNames.Name(PetNames.DOG, Life.Dog)) : "";
        public override void Watched(bool on) { Life.Watched = on; }
    }

    public sealed partial class EarthTool
    {
        public const string DOGS = "TerraMir.Dogs"; bool woofHeld, woofAgain; int woofOn; float woofFrom; Vector2 woofAt; string woofShow = "";

        // dog: this one, −1: one the player has not met yet, or the next
        void PlayDog(int dog = -1)
        {
            var life = View.Wooflife; if (life == null) return; life.Book = Woofbook.Read(PlayerPrefs.GetString(DOGS, "")); bool back = freeBack; woofAgain = true; bool begun = life.Start(dog); woofAgain = false;
            if (!begun) { if (yard is Woofview) EndYard(); Toast(life.Lodgers == 0 ? "Поставьте собачью будку, и в ней поселится пёс" : "Рядом с будкой нужна ровная лужайка, чтобы было где побегать", false, 4); return; }
            SoundView.Now?.Sounds.Tap(); Played(Amusements.Do.Dog); ClosePlace(); CloseSight(); selB = null; woofHeld = false; woofOn = 0; woofShow = ""; woofFrom = Time.unscaledTime; yardNext = 0; for (int k = 0; k < pussHearts.Length; k++) pussHearts[k] = Vector4.zero; life.Praised = Woofpraised; life.Kept = () => { PlayerPrefs.SetString(DOGS, life.Book.Saved); PlayerPrefs.Save(); }; life.Voices = high => SoundView.Now?.Voice("bark", high);
            life.Brought = caught => { yardNext = 0; var mine = life.Play.Mine; if (caught) { SoundView.Now?.Sounds.Ok(); Pusslove(3); } if (caught && mine.Catches == 1) Toast("Поймал на лету!", false, 3); else if (mine.Throws == 1) Toast(Woofname(life) + " принёс палочку. Бросьте ещё или научите трюку", false, 4); }; woofAgain = true; Sit(new Woofview(View)); woofAgain = false; freeBack = back && freeBack; Rig.Sudden();
        }
        static string Woofname(Wooflife life) => PetNames.Name(PetNames.DOG, life.Dog);
        void LeaveDogs() { if (!(yard is Woofview y)) return; woofHeld = false; Rig.Scope = null; if (woofAgain) return; y.Life.Greet = null; y.Life.Ended = null; y.Life.Praised = null; y.Life.Brought = null; y.Life.Stop(); y.Life.Kept = null; }
        void Woofpraised(Woofing p)
        {
            int k = p.Last, stars = p.Mine.Know[k]; yardNext = 0; Pusslove(8); if (stars == Woofbook.STARS) SoundView.Now?.Sounds.Found(); else SoundView.Now?.Sounds.Ok(); string name = PetNames.Name(PetNames.DOG, p.Dog);
            Toast(stars < Woofbook.STARS ? "«" + Woofing.NAMES[k] + "»: " + name + " запоминает, " + stars + " из " + Woofbook.STARS : p.Mine.Learnt == Woofing.TRICKS ? name + " знает все шесть трюков!" : "Трюк «" + Woofing.NAMES[k] + "» выучен!" + (p.Mine.Learnt == Woofshow.LEAST && p.Mine.Shows == 0 ? " Теперь можно устроить цирк" : ""), false, 3);
        }
        int Wooftouch(Wooflife life, Vector2 at, bool first) { var r = cam.ScreenPointToRay(new Vector3(at.x, Screen.height - at.y, 0)); return life.Touch(r.origin.x, r.origin.y, -r.origin.z, r.direction.x, r.direction.y, -r.direction.z, Mathf.Clamp(Time.unscaledDeltaTime, .004f, .1f), first); }

        void DrawDog(float u, float left, float right, float top, float bottom)
        {
            var y = (Woofview)yard; var life = y.Life; var e = Event.current; bool lays = e.type == EventType.Layout; if (Key(new Rect(left, top, 128 * u, 38 * u), "home", "Закончить")) { EndYard(); return; } float s = 44 * u; if (Key(new Rect(right - s, bottom - s, s, s), "shutter", "", false, true, false, "Снимок")) { OpenSnap(); return; } if (!life.On) { if (lays) EndYard(); return; } if (life.Shows) { DrawCircus(u, left, right, top, bottom, y); return; } var p = life.Play; var mine = p.Mine;
            if (lays) { if (woofHeld) Wooftouch(life, woofAt, false); string now = y.Says(0); if (now != woofShow) { woofShow = now; yardNext = 0; } if (woofHeld && woofOn == 1 && p.Joy > .3f && Time.unscaledTime > pussBeat) { pussBeat = Time.unscaledTime + 1.1f; Pusslove(1); } }
            { float kw = 168 * u, ky = top + 52 * u; if (life.Lodgers > 1) { if (Key(new Rect(right - kw, ky, kw, s), "paw", "Другая собака")) { PlayDog(); return; } ky += s + 8 * u; } if (Woofshow.Able(mine) && Key(new Rect(right - kw, ky, kw, s), "people", "Устроить цирк", mine.Shows == 0, life.Ready && !woofHeld)) { PlayCircus(); return; } }
            {
                float w = 168 * u, h = 44 * u; var at = new Rect(right - w, top, w, h); GUI.Box(at, GUIContent.none, box); drawn.Add(at); if (e.type == EventType.Repaint) for (int q = 0; q < Woofing.TRICKS; q++) Glyph(new Rect(at.x + 12 * u + q * 24.5f * u, at.y + 11 * u, 22 * u, 22 * u), "paw", false, mine.Know[q] >= Woofbook.STARS ? 1 : .20f);
            }
            // the keys of the tricks, in two rows of three where there is no room for one
            float room = right - 8 * u - s - left, gap = 6 * u, kh = 50 * u; int row = room >= Woofing.TRICKS * 104 * u ? Woofing.TRICKS : 3, rows = Woofing.TRICKS / row; float each = Mathf.Min(122 * u, (room - (row - 1) * gap) / row); bool free = life.Ready && !woofHeld; for (int k = 0; k < Woofing.TRICKS; k++)
            {
                var at = new Rect(left + k % row * (each + gap), bottom - rows * kh - (rows - 1) * gap + k / row * (kh + gap), each, kh); drawn.Add(at); bool now = p.St == "trick" && p.Asked == k; if (Button(at, Woofing.NAMES[k] + "\n ", now, free || now) && free && p.Ask(k)) { SoundView.Now?.Sounds.Tap(); yardNext = 0; }
                if (e.type == EventType.Repaint) { var was = GUI.color; for (int q = 0; q < Woofbook.STARS; q++) { float d = 9 * u; GUI.color = q < mine.Know[k] ? new Color(.96f, .70f, .18f, was.a) : new Color(now ? 1 : .35f, now ? 1 : .30f, now ? 1 : .22f, .25f * was.a); GUI.DrawTexture(new Rect(at.center.x + (q - 1) * 15 * u - d / 2, at.yMax - 17 * u, d, d), Swatch()); } GUI.color = was; }
            }
            float low = bottom - rows * (kh + gap) - 10 * u; if (e.type == EventType.Repaint) { Wooflift(life, u); Woofhint(life, u); }
            float since = Time.unscaledTime - woofFrom; if (since < UNVEILS && e.type == EventType.Repaint) { var was = GUI.color; Veil(1 - since / UNVEILS); GUI.color = was; } YardWords(u, left, right - 180 * u, low, lays, y.Name(-1), -1);
            if (woofHeld && (e.type == EventType.MouseUp || e.rawType == EventType.MouseUp)) { woofHeld = false; Rig.Scope = null; life.Lift1(); yardNext = 0; return; }
            if (e.type == EventType.MouseDown) { foreach (var r in drawn) if (r.Contains(e.mousePosition)) return; int hit = Wooftouch(life, e.mousePosition, true); if (hit > 0) { woofHeld = true; woofOn = hit; woofAt = e.mousePosition; Rig.Scope = NOTURN; yardNext = 0; if (hit == 2) SoundView.Now?.Sounds.Cell(); e.Use(); } } else if (woofHeld && e.type == EventType.MouseDrag) { woofAt = e.mousePosition; e.Use(); }
        }
        // hearts rise from its head
        void Wooflift(Wooflife life, float u) { life.Brow(out double x, out double hy, out double z); var from = Wallpoint(x, hy, z); foreach (var h in pussHearts) { float t = Time.unscaledTime - h.x; if (h.w <= 0 || t < 0 || t > 1.7f) continue; float size = 20 * h.z * u * Mathf.Min(1, t * 5); Glyph(new Rect(from.x + h.y * (46 + 26 * t) * u + Mathf.Sin(t * 4 + h.y * 9) * 6 * u - size * .5f, from.y - t * 74 * u - size * .5f, size, size), "heart", false, Mathf.Clamp01((1.7f - t) * 2)); } }
        // a light spot: on the stick and up while nobody has thrown it, and on its head when it waits for praise
        void Woofhint(Wooflife life, float u)
        {
            var p = life.Play; if (woofHeld || !life.Ready) return; float t = Mathf.Repeat(Time.unscaledTime * .6f, 1.35f); if (t > 1) return; Vector2 at; if (p.Hope > 0) { life.Brow(out double x, out double hy, out double z); at = Wallpoint(x, hy, z) + new Vector2((t - .5f) * 44 * u, 10 * u); } else if (p.Mine.Throws == 0 && p.Idle > 2.5) { life.Stickpoint(out double x, out double hy, out double z); at = Wallpoint(x, hy, z) + new Vector2(0, -t * t * 120 * u); } else return;
            var was = GUI.color; float a = Mathf.Sin(Mathf.PI * t); foreach (var (wide, alpha) in new[] { (46f, .22f), (30f, .34f), (15f, .75f) }) { GUI.color = new Color(1, .97f, .84f, alpha * a * was.a); GUI.DrawTexture(new Rect(at.x - wide * u / 2, at.y - wide * u / 2, wide * u, wide * u), Swatch()); } GUI.color = was;
        }
    }
}
