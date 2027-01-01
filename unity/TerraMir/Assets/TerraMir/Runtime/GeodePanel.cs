// Step U1269: the player opens stones at the quarry with a neighbour (Core/Geodelife): a touch on the light vein, and the chisel stands there. What was found is kept: twelve kinds, the page shows those that are still missing as dark shapes.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    sealed class Geodeview : Yardview
    {
        public const int STONE = 0, OPENED = 1; public readonly Geodelife Life; readonly double[] at; readonly double turn;
        public Geodeview(LandView view)
        {
            Life = view.Geodelife; At = new Building { T = "", I = Life.CellI, J = Life.CellJ, Done = true }; Hint = "Ищите светлую жилку на камне и касайтесь её"; Times = "TerraMir.Stonetimes"; Names = Goes = new[] { "", "" }; All = ""; Sight = STONE; var o = Evening.Origin(view.Land, At.I, At.J); Life.Look(out double x, out double y, out double z, out double t); at = new[] { x - o[0], y - o[1], z - o[2] };
            turn = System.Math.Abs(t) < 1e-3 ? 1e-3 : t; const double UP = .66; double far = Company.Far(Wide(STONE, false)), best = -1, lean = 0; foreach (double a in new[] { 0, .2, -.2, .4, -.4 }) { double s = turn + a, open = view.Open(x, y + .05, z, System.Math.Sin(s) * System.Math.Cos(UP), System.Math.Sin(UP), System.Math.Cos(s) * System.Math.Cos(UP), far) - System.Math.Abs(a) * .5; if (open > best) { best = open; lean = a; } } Sides = new[] { turn + lean, turn + lean, turn + lean * .6 }; Tilts = new[] { UP, UP, .74 };
        }
        public override double Front(int k) => turn; public override bool Stays(int k) => true; public override double Nearest => .70;
        public override double[] Seen(int k) => at; public override float Wide(int k, bool upright) => k == OPENED ? upright ? .24f : .11f : upright ? .26f : .13f;
        public override string Says(int k) => !Life.On ? "" : Life.Play.Tells(); public override string Name(int k) => Life.On ? Life.Play.Title : Life.Title;
        public override IEnumerable<Folk.Person> People(int k) { foreach (var a in Life.Actors) yield return a.F; }
        public override void Watched(bool on) { Life.Watched = on; }
    }

    public sealed partial class EarthTool
    {
        public const string STONES = "TerraMir.Stones"; bool stoneAgain, stoneOpen; float stoneFrom; string stoneShow = ""; Geodepics stonePics; readonly System.Random stoneDice = new System.Random();

        void PlayStones(Building by = null)
        {
            var life = View.Geodelife; if (life == null) return; var book = Geodebook.Read(PlayerPrefs.GetString(STONES, "")); bool again = yard is Geodeview && life.On, back = freeBack; double x = by != null ? by.I + 1 : Rig.tx, z = by != null ? by.J + 1 : Rig.tz;
            if (!life.Start(x, z, book.Next(stoneDice.NextDouble))) { if (!again) Toast(life.Calls ? "Все жители сейчас заняты. Загляните чуть позже" : View.Sites.List.Exists(b => b.T == "quarry" && b.Done && !b.Ruin) ? "Возле каменоломни нужно свободное место" : "Камни привозят из каменоломни: сначала постройте её", false, 3); return; }
            SoundView.Now?.Sounds.Tap(); stoneOpen = false; stoneShow = ""; yardNext = 0; if (again) return; Played(Amusements.Do.Stones); ClosePlace(); selB = null; stoneFrom = Time.unscaledTime; life.Finished = Stonedone; stoneAgain = true; Sit(new Geodeview(View)); stoneAgain = false; freeBack = back && freeBack; Rig.Sudden();
        }
        void LeaveStones() { if (!(yard is Geodeview y)) return; stoneOpen = false; Rig.Scope = null; y.Life.Finished = null; y.Life.Stop(); }
        void Stonedone(Geode p) { var book = Geodebook.Read(PlayerPrefs.GetString(STONES, "")); bool first = book.Add(p.Kind); PlayerPrefs.SetString(STONES, book.Saved); PlayerPrefs.Save(); yardNext = 0; if (first) SoundView.Now?.Sounds.Found(); else SoundView.Now?.Sounds.Ok(); Toast(first ? book.Found == Geode.KINDS ? "Все " + Geode.KINDS + " находок собраны!" : "Новая находка! Уже " + book.Found + " из " + Geode.KINDS : Geode.NAMES[p.Kind] + ": теперь их " + book.Of[p.Kind], false, 4); }
        void Stonesight(int k) { if (yard.Sight == k) return; yard.Sight = k; yardAims = 1.3; Tells(0); }
        // the finger on the stone: there the chisel goes
        bool Stonetouch(Geodelife life, Vector2 at) { var ray = cam.ScreenPointToRay(new Vector3(at.x, Screen.height - at.y, 0)); return life.Touch(ray.origin.x, ray.origin.y, -ray.origin.z, ray.direction.x, ray.direction.y, -ray.direction.z, out double psi, out double off) && life.Strike(psi, off); }

        void DrawStones(float u, float left, float right, float top, float bottom)
        {
            var y = (Geodeview)yard; var life = y.Life; var e = Event.current; bool lays = e.type == EventType.Layout; if (Key(new Rect(left, top, 128 * u, 38 * u), "home", "Закончить")) { EndYard(); return; } float s = 44 * u, room = right - 8 * u - s; if (Key(new Rect(right - s, bottom - s, s, s), "shutter", "", false, true, false, "Снимок")) { OpenSnap(); return; } if (!life.On) { if (lays) EndYard(); return; } var p = life.Play;
            if (lays) { string now = p.Title + p.Tells(); if (now != stoneShow) { stoneShow = now; yardNext = 0; } Stonesight(p.St == "done" || p.St == "open" && p.T > .5 ? Geodeview.OPENED : Geodeview.STONE); if (p.St != "done") Rig.Scope ??= NOTURN; else if (Rig.Scope == NOTURN) Rig.Scope = null; }
            if (p.St == "done") { float w = 158 * u, kx = right - s - 8 * u - w; if (Key(new Rect(kx, bottom - s, w, s), "again", "Ещё камень")) { PlayStones(); return; } if (Key(new Rect(kx, bottom - 2 * s - 8 * u, w, s), "chest", "Находки", stoneOpen)) { stoneOpen = !stoneOpen; SoundView.Now?.Sounds.Tap(); return; } room -= w + 8 * u; }
            if (p.St == "find" && p.Count > 0 && e.type == EventType.Repaint) { float w = 190 * u, h = 12 * u; var at = new Rect(right - w - 8 * u, top + 8 * u, w, h); GUI.Box(new Rect(at.x - 8 * u, at.y - 8 * u, w + 16 * u, h + 16 * u), GUIContent.none, box); Bar(at, (float)p.Share); }
            float since = Time.unscaledTime - stoneFrom; if (since < UNVEILS && e.type == EventType.Repaint) { var was = GUI.color; Veil(1 - since / UNVEILS); GUI.color = was; } if (stoneOpen && p.St == "done") DrawFinds(u, left, room, bottom); else YardWords(u, left, room, bottom, lays, y.Name(-1), -1);
            if (e.type == EventType.MouseDown && p.St == "find") { foreach (var r in drawn) if (r.Contains(e.mousePosition)) return; if (Stonetouch(life, e.mousePosition)) { yardNext = 0; e.Use(); } }
        }
        // all there is to find, two rows of six
        void DrawFinds(float u, float left, float right, float bottom)
        {
            const int EACH = 6, ROWS = 2; (stonePics ??= new Geodepics()).Update(); CardStyles(u); JournalStyles(u); Aim(u); var book = Geodebook.Read(PlayerPrefs.GetString(STONES, "")); float pad = 9 * u, head = 24 * u, bw = Mathf.Min(right - left, 660 * u), cell = (bw - 2 * pad) / EACH, pic = Mathf.Min(cell - 8 * u, 96 * u), ph = pic * Geodepics.HIGH, name = 18 * u, high = ph + name + 6 * u, bh = 2 * pad + head + ROWS * high;
            var bar = new Rect(left, bottom - bh, bw, bh); drawn.Add(bar); IslandUI.Lay(bar, box); GUI.Label(new Rect(bar.x + pad + 2 * u, bar.y + pad - 3 * u, bw - 2 * pad, head), book.Found == Geode.KINDS ? "Находки: все " + Geode.KINDS + "!" : "Находки: " + book.Found + " из " + Geode.KINDS, aimName);
            for (int k = 0; k < Geode.KINDS; k++)
            {
                bool met = book.Of[k] > 0; var at = new Rect(bar.x + pad + k % EACH * cell, bar.y + pad + head + k / EACH * high, cell, high); if (stonePics.Of(k, met) is Texture t) GUI.DrawTextureWithTexCoords(new Rect(at.x + (cell - pic) * .5f, at.y, pic, ph), t, new Rect(0, (1 - Geodepics.HIGH) * .5f, 1, Geodepics.HIGH));
                var was = bcardLine.alignment; bcardLine.alignment = TextAnchor.MiddleCenter; bool wrap = bcardLine.wordWrap; bcardLine.wordWrap = false; string word = met ? Geode.NAMES[k] + (book.Of[k] > 1 ? " ×" + book.Of[k] : "") : "?"; int size = Lettering.Fit(bcardLine, word, cell - 4 * u, .6f); GUI.Label(new Rect(at.x, at.y + ph, cell, name), word, bcardLine); bcardLine.fontSize = size; bcardLine.alignment = was; bcardLine.wordWrap = wrap;
            }
        }
    }

    // the pictures of the finds: those found in their colours, the others as dark shapes
    public sealed class Geodepics
    {
        public const float HIGH = .76f; readonly Pictures pictures; Material plain, dark; Mesh last;
        public Geodepics() { pictures = new Pictures(key => { if (plain == null) plain = Pictures.Paint(null, false); if (dark == null && plain != null) { dark = new Material(plain); dark.SetFloat("_Shade", .16f); } if (last != null) Object.Destroy(last); string type = "own_gd_h" + key.Substring(1) + "a"; last = HeadlandArt.Shape(type, QualitySettings.activeColorSpace == ColorSpace.Gamma, (p, n, c, t) => Herds.Shape(type, p, n, c, t)); return (last, key[0] == '+' ? plain : dark); }, -14, 12, 192, false); }
        public Texture Of(int k, bool met) => pictures.Get((met ? "+" : "-") + k);
        public void Update() { pictures.Update(); if (last != null) { Object.Destroy(last); last = null; } }
        public void Destroy() { pictures.Destroy(); if (last != null) Object.Destroy(last); if (plain != null) Object.Destroy(plain); if (dark != null) Object.Destroy(dark); }
    }
}
