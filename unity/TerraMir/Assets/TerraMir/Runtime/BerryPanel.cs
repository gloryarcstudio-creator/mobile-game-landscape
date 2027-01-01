// Step U1264: the player picks berries (Core/Berrylife): a finger that goes over the bush takes every ripe berry it meets, the green ones stay. When the basket is full, there is another bush to go to. What has been picked is kept
// by kinds; the food is what a gatherer would have brought from that bush.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    sealed class Berryview : Yardview
    {
        public readonly Berrylife Life; readonly double[] at; readonly double turn; public bool New;      // New: the first basket of this kind
        public Berryview(LandView view, int c)
        {
            At = new Building { T = "", I = c % view.Land.W, J = c / view.Land.W, Done = true }; Life = view.Berrylife; Hint = "Ведите пальцем по спелым ягодам, они сами прыгают в корзину"; Times = "TerraMir.Berrytimes"; Names = Goes = new string[0]; All = ""; var o = Evening.Origin(view.Land, At.I, At.J); Life.Look(out double x, out double y, out double z, out double t); turn = System.Math.Abs(t) < 1e-3 ? 1e-3 : t; at = new[] { x - o[0], y - o[1], z - o[2] };
            double far = Company.Far(Wide(-1, false)), best = -1, lean = 0; foreach (double a in new[] { 0, .2, -.2, .4, -.4 }) { double s = turn + a, open = view.Open(x, y + .05, z, System.Math.Sin(s) * System.Math.Cos(.34), System.Math.Sin(.34), System.Math.Cos(s) * System.Math.Cos(.34), far) - System.Math.Abs(a) * .5; if (open > best) { best = open; lean = a; } } Sides = new[] { turn + lean }; Tilts = new[] { .34 };
        }
        public override double Front(int k) => turn; public override bool Stays(int k) => true; public override double Nearest => .60;
        public override double[] Seen(int k) => at; public override float Wide(int k, bool upright) => upright ? .46f : .24f;
        public override string Says(int k) => !Life.On ? "" : Life.Tells(); public override string Name(int k) => !Life.On ? "По ягоды" : Berrying.NAMES[Life.Play.Kind] + (Life.Show == "full" ? "" : " · " + Life.Play.Picked + " из " + Life.Play.Ripe);
        public override IEnumerable<Folk.Person> People(int k) { foreach (var a in Life.Actors) yield return a.F; }
        public override void Watched(bool on) { Life.Watched = on; }
    }

    public sealed partial class EarthTool
    {
        public const string BERRIES = "TerraMir.Berries"; bool berryHeld, berryStays; Vector2 berryAt; float berryFrom, berryNo; string berryShow = ""; int berryNext = -1;

        // the bush on this cell, or the nearest that can be got at
        void PlayBerries(int c, Building by = null)
        {
            var life = View.Berrylife; if (life == null) return; if (c < 0 || double.IsNaN(life.Side(c))) c = by != null ? life.Find(by.I + 1, by.J + 1, out _) : life.Find(Rig.tx, Rig.tz, out _); if (c < 0) { Toast("Ягоды ещё не поспели. Загляните чуть позже", false, 3); return; } Visit(c);
        }
        void Visit(int c)
        {
            var life = View.Berrylife; bool next = yard is Berryview && life.On, back = freeBack; if (!life.Start(c)) { if (yard is Berryview) EndYard(); Toast("Все жители сейчас заняты. Загляните чуть позже", false, 3); return; }
            SoundView.Now?.Sounds.Tap(); Played(Amusements.Do.Berries); ClosePlace(); selB = null; berryHeld = false; berryShow = ""; berryNext = -1; berryFrom = Time.unscaledTime; life.Full = Basketful; berryStays = true; Sit(new Berryview(View, c)); berryStays = false; if (next) freeBack = back; Rig.Sudden();      // Sit leaves the bush before this one, the neighbour comes along
        }
        void LeaveBerries() { if (!(yard is Berryview y)) return; berryHeld = false; Rig.Scope = null; if (berryStays) return; y.Life.Full = null; y.Life.Stop(); }
        void Basketful(Berrying p)
        {
            var book = Berrybook.Read(PlayerPrefs.GetString(BERRIES, "")); bool first = book.Add(p.Kind, p.Picked); PlayerPrefs.SetString(BERRIES, book.Saved); PlayerPrefs.Save(); int cap = View.Sites.StoreCap(), by = Mathf.Min(Folk.GAIN_BUSH, cap - View.Stock.Food); if (by > 0) { View.Stock.Add("food", by); View.SaveNow(); } if (yard is Berryview y) { y.New = first; berryNext = y.Life.Find(y.At.I, y.At.J, out _, y.Life.Bush); } SoundView.Now?.Sounds.Ok(); yardNext = 0; berryHeld = false;
            Toast((first ? "Новая ягода в корзине: " + Berrying.NAMES[p.Kind].ToLowerInvariant() + ", растёт " + Berrying.PLACES[p.Kind] + "." : "Ягоды отнесут на склад.") + (by > 0 ? " Еда +" + by : ""), false, 4);
        }

        void DrawBerries(float u, float left, float right, float top, float bottom)
        {
            var y = (Berryview)yard; var life = y.Life; var e = Event.current; bool lays = e.type == EventType.Layout; if (Key(new Rect(left, top, 128 * u, 38 * u), "home", "Закончить")) { EndYard(); return; } float s = 44 * u, room = right - 8 * u - s; if (Key(new Rect(right - s, bottom - s, s, s), "shutter", "", false, true, false, "Снимок")) { OpenSnap(); return; }
            if (lays) { if (!life.On) { EndYard(); return; } string now = life.Show + life.Play.Picked; if (now != berryShow) { berryShow = now; yardNext = 0; } if (life.Picks) Rig.Scope ??= NOTURN; else if (Rig.Scope == NOTURN) Rig.Scope = null; }
            if (life.On && life.Show == "full" && berryNext >= 0) { float w = 132 * u; if (Key(new Rect(right - s - 8 * u - w, bottom - s, w, s), "next", "Ещё куст")) { Visit(berryNext); return; } room -= w + 8 * u; }
            if (life.On && life.Show == "full" && life.Play.Kind < Jamming.KINDS && View.Jamlife != null && View.Jamlife.Calls) { float w = 176 * u; if (Key(new Rect(room - w + 8 * u, bottom - s, w, s), "pot", "Сварить варенье")) { int kind = life.Play.Kind; EndYard(); PlayJam(kind); return; } room -= w + 8 * u; }      // step U1265
            float since = Time.unscaledTime - berryFrom; if (since < UNVEILS && e.type == EventType.Repaint) { var was = GUI.color; Veil(1 - since / UNVEILS); GUI.color = was; } YardWords(u, left, room, bottom, lays, y.Name(-1), -1); if (!life.On) return;
            if (berryHeld && (e.type == EventType.MouseUp || e.rawType == EventType.MouseUp)) { berryHeld = false; return; } if (!life.Picks) { berryHeld = false; return; }
            if (e.type == EventType.MouseDown) { foreach (var r in drawn) if (r.Contains(e.mousePosition)) return; berryHeld = true; berryAt = e.mousePosition; if (life.Sits(out double x, out double h, out double z) && Vector2.Distance(Wallpoint(x, h, z), berryAt) < 24 * u && life.Shoo()) Toast("Божья коровка улетела: быть хорошей погоде", false, 3); Pluckall(life, berryAt, berryAt, u); e.Use(); }
            else if (berryHeld && e.type == EventType.MouseDrag) { Pluckall(life, berryAt, e.mousePosition, u); berryAt = e.mousePosition; e.Use(); }
        }
        // every berry along the finger's way
        void Pluckall(Berrylife life, Vector2 a, Vector2 b, float u)
        {
            var d = b - a; float l = Mathf.Max(1e-3f, d.sqrMagnitude); for (int k = 0; k < life.Play.All.Count; k++)
            {
                if (life.Play.All[k].St != 0 && life.Play.All[k].St != 3) continue; life.Where(k, out double x, out double y, out double z, out double r); var p = Wallpoint(x, y, z); float near = Vector2.Distance(p, a + d * Mathf.Clamp01(Vector2.Dot(p - a, d) / l)), own = Vector2.Distance(p, Wallpoint(x, y + r, z)); if (near > Mathf.Max(15 * u, own * 1.25f)) continue;
                if (life.Play.All[k].Ripe || near < own * 1.1f) { int got = life.Take(k); if (got == 1) yardNext = 0; else if (got == 0 && Time.unscaledTime - berryNo > 6) { berryNo = Time.unscaledTime; Toast("Эта ещё зелёная, пусть дозреет", false, 2.5f); } }
            }
        }
    }
}
