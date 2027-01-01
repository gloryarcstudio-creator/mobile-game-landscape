// Step U1251: the festive grove as a place to visit (Runtime/YardPanel): the player is the host of the dinner (Core/Grovelife). Whoever wishes for something says it in a riddle on the card below; the player takes what fits from the
// tables with the finger and gives it to them (a tap on it gives it at once). The longest row of wishes guessed at the first try is kept on the phone (Core/Grovetable.Hostbook). Seen from nearer the guests eat and talk.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    sealed class Groveview : Yardview
    {
        public const int TABLES = 0, GUESTS = 1; public readonly Grovelife Life; readonly Hostbook book; bool comes = true;
        public Groveview(LandView view, Building b)
        {
            At = b; book = view.Hosting; Life = view.Dinners[0].At(b) ? view.Dinners[0] : view.Dinners[1].At(b) ? view.Dinners[1] : view.Dinners[0].On ? view.Dinners[1] : view.Dinners[0]; Hint = "Возьмите угощение со стола и отдайте тому, кто просит"; Times = "TerraMir.Grovetimes"; Names = new[] { "Столы", "Гости" }; Goes = new[] { "К столам", "К гостям" }; All = "Вся роща"; Sides = new[] { .50, .0, -.34 }; Tilts = new[] { .42, .56, .30 };
        }
        public override double[] Seen(int k) => k < 0 ? new[] { .0, .42, .0 } : k == TABLES ? new[] { .0, .31, .02 } : new[] { .0, .42, -.12 };
        public override float Wide(int k, bool upright) => k < 0 ? upright ? 1.10f : .92f : k == TABLES ? upright ? .80f : .58f : upright ? .70f : .48f;
        public override double[] Opens(int k) => k < 0 ? null : new[] { -.632, .62, -.33, .632, .72 };      // the awning is drawn back to the poles behind: nobody's face is hidden
        public override bool Stays(int k) => k == TABLES;
        public override string Says(int k) { string s = Life.Tells(k == GUESTS ? 1 : 0); return k != GUESTS && Life.Mine && Life.Show == "over" && book.Best > 1 ? s + (s.EndsWith("!") ? " Подряд: " : ". Подряд: ") + book.Row + ", лучшее: " + book.Best : s; }
        public override string Name(int k) => k == GUESTS ? Names[1] : Life.Score;
        public override IEnumerable<Folk.Person> People(int k) { if (k != GUESTS && Life.Who != null) { if (Life.Who.H == null) yield return Life.Who.F; if (k == TABLES) yield break; } if (k != GUESTS && Life.Lead != null && Life.Lead.St != "way") yield return Life.Lead.F; if (k != TABLES) foreach (var a in Life.Actors) if (a.H == null && !a.Host && a != Life.Who && a.St != "way") yield return a.F; }
        public override void Watched(bool on) { Life.Watched = on; if (!on) { Life.Quit(); return; } if (!comes) return; comes = false; if (Life.Start(true, At)) Life.Play(true); }
    }

    public sealed partial class EarthTool
    {
        public const string DINNERS = "TerraMir.Dinners"; int groveKind = -1; Vector2 groveAt; float groveMoved, groveBegan; string groveShow = ""; bool groveLate;

        // the grove nearest to what the player looks at
        void PlayGrove(Building at)
        {
            if (at == null) { float least = 1e9f; foreach (var b in View.Sites.List) { if (b.T != Grovetable.KIND || YardOf(b) == null || View.Lands.Hidden(View.Land.Idx(b.I, b.J))) continue; float d = Vector2.Distance(new Vector2(b.I + 1, b.J + 1), new Vector2(Rig.tx, Rig.tz)); if (d < least) { least = d; at = b; } } } if (at == null) { Toast("Нужна готовая праздничная роща", false, 3); return; } SeeYard(at);
        }
        void SeeGrove(Groveview y) { groveKind = -1; groveShow = ""; groveBegan = Time.unscaledTime; Played(Amusements.Do.Dinner); y.Sight = Groveview.TABLES; y.Life.Gave += GroveGave; y.Life.Ended += GroveOver; }
        void LeaveGrove() { if (!(yard is Groveview y)) return; y.Life.Gave -= GroveGave; y.Life.Ended -= GroveOver; groveKind = -1; Rig.Scope = null; }
        void GroveKeeps() { PlayerPrefs.SetString(DINNERS, View.Hosting.Saved); PlayerPrefs.Save(); yardNext = 0; }
        void GroveGave(bool atonce) { groveLate = View.Hosting.Served(atonce) && View.Hosting.Best > 3; GroveKeeps(); }
        void GroveOver(int guessed, int asked) { View.Hosting.Dinners++; GroveKeeps(); if (guessed * 2 >= asked) SoundView.Now?.Sounds.Fanfare(); else SoundView.Now?.Sounds.Done(); if (groveLate) Toast("Угадано подряд: " + View.Hosting.Best + ". Это лучшее за всё время", false, 4); groveLate = false; }

        // the finger, the names of the dishes, the sign over whoever asks, the key for another dinner. True: something was pressed
        bool DrawGrove(float u, Rect again)
        {
            var life = ((Groveview)yard).Life; bool plays = life.Mine && yard.Sight == Groveview.TABLES; if (Event.current.type == EventType.Layout) { string now = life.Show + life.Asked + "," + life.Missed + life.Asks; if (now != groveShow) { groveShow = now; yardNext = 0; } if (plays) Rig.Scope ??= NOTURN; else if (Rig.Scope == NOTURN) Rig.Scope = null; if (!plays && groveKind >= 0) groveKind = -1; }
            if (life.Hosted && life.Dining > 0 && (!life.Mine || life.Show == "over") && Key(again, "again", life.Mine ? "Ещё раз" : "Угощать", true)) { groveKind = -1; if (yard.Sight != Groveview.TABLES) YardStep(Groveview.TABLES); life.Play(); yardNext = 0; SoundView.Now?.Sounds.Tap(); return true; }
            if (plays) { if (Event.current.type == EventType.Repaint) Grovesigns(life, u); Grovehand(life, u); } float since = Time.unscaledTime - groveBegan; if (since < UNVEILS && Event.current.type == EventType.Repaint) { var was = GUI.color; Veil(1 - since / UNVEILS); GUI.color = was; } return false;
        }
        // what is held goes with the finger, a little over it, above the tables
        void Grovecarry(Grovelife life, Vector2 at, float u)
        {
            var o = Evening.Origin(View.Land, yard.At.I, yard.At.J); var ray = cam.ScreenPointToRay(new Vector3(at.x, Screen.height - at.y + 20 * u, 0)); double high = Grovetable.CLOTH + .085, y = o[1] + high; if (Mathf.Abs(ray.direction.y) < 1e-4f) return; double t = (y - ray.origin.y) / ray.direction.y; if (t <= 0) return; var p = ray.origin + ray.direction * (float)t; life.Carry(groveKind, System.Math.Max(-.72, System.Math.Min(.72, p.x - o[0])), high, System.Math.Max(-.40, System.Math.Min(.66, -p.z - o[2])));
        }
        int Grovedish(Vector2 at, float u) { int best = -1; float least = 46 * u; for (int k = 0; k < Grovefare.ALL; k++) { var d = Grovefare.DISH[k]; float r = Vector2.Distance(at, Ringpoint(d[0], d[1] + .02, d[2])); if (r < least) { least = r; best = k; } } return best; }
        int Groveguest(Grovelife life, Vector2 at, float u)
        {
            int best = -1; float least = 1; for (int k = 0; k < Grovetable.SEATS; k++) { if (life.Guest(k) is not Gathering.Actor a) continue; var h = life.Head(a); var p = Grovetable.PLATES[k]; float d = Mathf.Min(Vector2.Distance(at, Ringpoint(h[0], h[1] - .12, h[2])), Vector2.Distance(at, Ringpoint(p[0], Grovetable.PLATE, p[1]))) / ((a == life.Who ? 84 : 52) * u); if (d < least) { least = d; best = k; } } return best;
        }
        void Grovehand(Grovelife life, float u)
        {
            var e = Event.current; if (e.type == EventType.MouseDown && groveKind < 0) { foreach (var r in drawn) if (r.Contains(e.mousePosition)) return; if (!life.Asks) { e.Use(); return; } groveKind = Grovedish(e.mousePosition, u); groveAt = e.mousePosition; groveMoved = 0; if (groveKind >= 0) { SoundView.Now?.Sounds.Tap(); Grovecarry(life, groveAt, u); } e.Use(); return; }
            if (groveKind < 0) return; if (e.type == EventType.MouseDrag) { groveMoved += (e.mousePosition - groveAt).magnitude; groveAt = e.mousePosition; Grovecarry(life, groveAt, u); e.Use(); return; }
            if (e.type == EventType.MouseUp || e.rawType == EventType.MouseUp)
            {
                int kind = groveKind, seat = groveMoved < 14 * u && life.Who != null ? life.Who.K : Groveguest(life, groveAt, u); groveKind = -1; if (seat < 0) { life.Drop(); return; } int was = life.Give(kind, seat); yardNext = 0; if (was < 0 && life.Who != null && life.Who.K != seat) Toast("Сейчас просит не этот гость: его знак над головой", false, 2.5f);
            }
        }
        // (the names of the dishes: in the first dinner, and when the player is at a loss)
        void Grovesigns(Grovelife life, float u)
        {
            CardStyles(u); if (life.Asks && life.ShowT > 1.4 && (View.Hosting.Dinners == 0 || life.Missed > 0 || life.ShowT > 7)) for (int k = 0; k < Grovefare.ALL; k++) { if (k == groveKind) continue; var d = Grovefare.DISH[k]; Grovetag(Ringpoint(d[0], Grovetable.CLOTH, d[2] + .058), Grovefare.NAMES[k], u); } if (groveKind >= 0) Grovetag(groveAt - new Vector2(0, 74 * u), Grovefare.NAMES[groveKind], u);
            if (life.Who != null && life.Show == "ask") { var h = life.Head(life.Who); float s = (36 + (life.Asks ? 3 * Mathf.Sin(Time.unscaledTime * 4) : 0)) * u; var p = Ringpoint(h[0], h[1] + .02, h[2]); var r = new Rect(p.x - s * .5f, p.y - s - 2 * u, s, s); IslandUI.Lay(r, box); float q = s * .66f; Glyph(new Rect(r.center.x - q * .5f, r.center.y - q * .5f, q, q), "help", false, life.Asks ? 1 : .45f); }
        }
        GUIStyle groveTag; float groveTagU;      // small letters on a strip of parchment
        void Grovetag(Vector2 at, string words, float u)
        {
            if (groveTag == null || groveTagU != u) { groveTagU = u; groveTag = new GUIStyle(label) { alignment = TextAnchor.MiddleCenter, fontSize = Mathf.RoundToInt(12.5f * u), wordWrap = false, padding = new RectOffset(Mathf.RoundToInt(7 * u), Mathf.RoundToInt(7 * u), Mathf.RoundToInt(1 * u), Mathf.RoundToInt(2 * u)) }; IslandUI.Card(groveTag); } var c = new GUIContent(words); var z = groveTag.CalcSize(c); GUI.Label(new Rect(at.x - z.x * .5f - 1, at.y - z.y * .5f, z.x + 2, z.y), c, groveTag);
        }
    }
}
