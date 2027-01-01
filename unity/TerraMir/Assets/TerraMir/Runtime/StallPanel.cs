// Step U1255: behind the counter of the market (Core/Marketlife): the camera stands where the seller stands and looks at whoever buys. A touch on the goods sends a piece into the pan, a touch on the pan takes the last one back; little
// signs tell what each weighs. Another look goes along those who wait, a third shows the whole market.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    sealed class Marketview : Yardview
    {
        public const int SCALES = 0, QUEUE = 1; public readonly Marketlife Life; readonly bool behind; public bool Behind => behind; bool comes = true;
        public Marketview(LandView view, Building b)
        {
            At = b; Life = view.Stallkeepers[0].At(b) ? view.Stallkeepers[0] : view.Stallkeepers[1].At(b) ? view.Stallkeepers[1] : view.Stallkeepers[0].On ? view.Stallkeepers[1] : view.Stallkeepers[0]; Hint = "На одной чаше гирьки. Положите на другую товар, чтобы они сошлись вровень"; Times = "TerraMir.Stalltimes"; Names = new[] { "За прилавком", "Очередь" }; Goes = new[] { "К весам", "К очереди" }; All = "Весь рынок";
            // from behind the counter one sees the faces of those who buy; where a wall or a slope is close behind it, one looks over their heads
            var o = Evening.Origin(view.Land, b.I, b.J); var at = Seen(SCALES); double far = Company.Far(Wide(SCALES, false)), side = System.Math.PI - .08 + Marketstall.SLANT; behind = view.Open(o[0] + at[0], o[1] + at[1], o[2] + at[2], System.Math.Sin(side) * System.Math.Cos(.46), System.Math.Sin(.46), System.Math.Cos(side) * System.Math.Cos(.46), far) > far * .9;
            Sides = new[] { .50, behind ? side : .24, behind ? side + .38 : -.40 }; Tilts = new[] { .36, behind ? .46 : .42, .30 };
        }
        public static double[] Turned(double u, double y, double v) { double c = System.Math.Cos(Marketstall.SLANT), s = System.Math.Sin(Marketstall.SLANT); return new[] { u * c + v * s, y, v * c - u * s }; }
        public override double[] Seen(int k) => k < 0 ? Turned(0, .46, .10) : k == SCALES ? Turned(.01, .53, .16) : Turned(.06, .46, .56);
        public override float Wide(int k, bool upright) => k < 0 ? upright ? 1.10f : .88f : k == SCALES ? upright ? .70f : .44f : upright ? .74f : .52f;
        static readonly double[] WHOLE = { -.9, 2.9, -.85, .9, .95 }; public override double[] Opens(int k) => WHOLE;      // the awning hangs high enough: nothing of the market is sifted out
        public override bool Stays(int k) => k == SCALES; public override double Front(int k) => behind && k >= 0 ? System.Math.PI : 0;
        public override string Says(int k) { string s = Life.Tells(k == QUEUE ? 1 : 0); return k != QUEUE && Life.Mine && Life.Show == "over" && Life.Book.Best > 0 ? s + ". Лучшее: " + Life.Book.Best : s; }
        public override string Name(int k) => k == QUEUE ? Names[1] : Life.Mine && Life.Wishes ? Life.Scale.Wish : Life.Mine && Life.Show is "right" or "pack" ? "Покупка взвешена" : Construction.DisplayName(At);
        public override IEnumerable<Folk.Person> People(int k) { if (k != QUEUE && Life.Who != null) { if (Life.Who.H == null) yield return Life.Who.F; if (k == SCALES) yield break; } if (k != QUEUE && Life.Lead != null && Life.Lead.St != "way") yield return Life.Lead.F; if (k != SCALES) foreach (var a in Life.Actors) if (a.H == null && !a.Host && a != Life.Who && a.St != "way") yield return a.F; }
        public override void Watched(bool on) { Life.Watched = on; if (!on) { Life.Quit(); return; } if (!comes) return; comes = false; if (Life.Start(true, At)) Life.Play(true); }
    }

    public sealed partial class EarthTool
    {
        public const string STALL = "TerraMir.Stall"; string stallShow = ""; float stallBegan; static readonly string[] STALLNAMES = { "1 фунт", "2 фунта", "3 фунта", "5 фунтов" };

        // the market nearest to what the player looks at
        void PlayStall(Building at)
        {
            if (at == null) { float least = 1e9f; foreach (var b in View.Sites.List) { if (b.T != Marketstall.KIND || YardOf(b) == null || View.Lands.Hidden(View.Land.Idx(b.I, b.J))) continue; float d = Vector2.Distance(new Vector2(b.I + 1, b.J + 1), new Vector2(Rig.tx, Rig.tz)); if (d < least) { least = d; at = b; } } } if (at == null) { Toast("Нужен готовый рынок", false, 3); return; } SeeYard(at);
        }
        void SeeStall(Marketview y) { stallShow = ""; stallBegan = Time.unscaledTime; Played(Amusements.Do.Stall); y.Sight = Marketview.SCALES; y.Life.Served += StallServed; y.Life.Ended += StallOver; }
        void LeaveStall() { if (!(yard is Marketview y)) return; y.Life.Served -= StallServed; y.Life.Ended -= StallOver; Rig.Scope = null; }
        void StallKeeps() { PlayerPrefs.SetString(STALL, View.Stallkeepers[0].Book.Saved); PlayerPrefs.Save(); yardNext = 0; }
        void StallServed(bool neat) { StallKeeps(); SoundView.Now?.Sounds.Ok(); }
        void StallOver(int neat, int done) { var book = View.Stallkeepers[0].Book; bool first = book.Turns == 0, best = book.Note(neat); StallKeeps(); if (neat * 2 >= done) SoundView.Now?.Sounds.Fanfare(); else SoundView.Now?.Sounds.Done(); if (best && !first) Toast("С первого раза: " + neat + " из " + done + ". Это лучшее за всё время", false, 4); }

        Vector2 Stallpoint(double u, double y, double v) { var p = Marketview.Turned(u, y, v); return Ringpoint(p[0], p[1], p[2]); }
        // the finger, the signs, the keys. True: something was pressed
        bool DrawStall(float u, Rect key)
        {
            var life = ((Marketview)yard).Life; bool plays = life.Mine && yard.Sight == Marketview.SCALES; if (Event.current.type == EventType.Layout) { string now = life.Show + life.Done + "," + life.Scale.Pan.Count + "," + life.Scale.Coming.Count + life.Scale.Level; if (now != stallShow) { stallShow = now; yardNext = 0; } if (plays) Rig.Scope ??= NOTURN; else if (Rig.Scope == NOTURN) Rig.Scope = null; }
            if (life.Hosted && life.Actors.Count > 1 && (!life.Mine || life.Show == "over") && Key(key, "again", life.Mine ? "Ещё раз" : "За прилавок", true)) { if (yard.Sight != Marketview.SCALES) YardStep(Marketview.SCALES); life.Play(); yardNext = 0; SoundView.Now?.Sounds.Tap(); return true; }
            if (plays && life.Serves && life.Scale.Pan.Count > 0 && Key(key, "undo", "Снять", false, life.Takes1)) { life.Return(); yardNext = 0; return true; }
            if (plays) { if (Event.current.type == EventType.Repaint) Stallsigns(life, u); Stallhand(life, u); } float since = Time.unscaledTime - stallBegan; if (since < UNVEILS && Event.current.type == EventType.Repaint) { var was = GUI.color; Veil(1 - since / UNVEILS); GUI.color = was; } return false;
        }
        static readonly double[] TAGS = { .01, -.01, .025, -.02 };      // so far beside the goods
        void Stallsigns(Marketlife life, float u)
        {
            if (life.Show is not ("ask" or "weigh")) return; CardStyles(u); for (int k = 0; k < Weighing.ALL; k++) { double x = 0; int n = 0; foreach (double c in Marketstall.COLUMNS) if (Marketstall.Kind(c) == k) { x += c; n++; } Grovetag(Stallpoint(x / n + TAGS[k], Marketstall.TOP, ((Marketview)yard).Behind ? -.055 : .300), STALLNAMES[k], u); }
        }
        // the goods nearest to the finger, or the pan
        void Stallhand(Marketlife life, float u)
        {
            var e = Event.current; if (e.type != EventType.MouseDown) return; foreach (var r in drawn) if (r.Contains(e.mousePosition)) return; var at = e.mousePosition; e.Use(); if (!life.Serves) return; float best = 58 * u; int kind = -1, row = 0; double x = 0; foreach (double c in Marketstall.COLUMNS) for (int q = 0; q < 2; q++) { float d = Vector2.Distance(at, Stallpoint(c, Marketstall.TOP + .03, Marketstall.ROWS[q])); if (d < best) { best = d; kind = Marketstall.Kind(c); x = c; row = q; } }
            var dish = life.Dish(1); float pan = Mathf.Min(Vector2.Distance(at, Stallpoint(dish[0], dish[1] + .02, dish[2])), Vector2.Distance(at, Stallpoint(dish[0], dish[1] + .08, dish[2]))); if (life.Scale.Pan.Count > 0 && pan < best) { if (life.Return()) { Buzz1(); yardNext = 0; } return; } if (kind < 0) return; if (life.Send(kind, x, row)) Buzz1(); else Toast("На чаше больше нет места", false, 2); yardNext = 0;
        }
        static void Buzz1() => SoundView.Now?.Sounds.Tap();
    }
}
