// Step U1265: the player cooks jam with a neighbour (Core/Jamlife): a touch tips the berries into the pan, three touches strew the sugar, the finger leads the spoon round, a touch takes the foam off; then the jars are filled as long as the
// finger lies on them, and each gets a cloth. Of every berry that the player has picked there is a jam.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    sealed class Jamview : Yardview
    {
        public const int PAN = 0, TABLE = 1; public readonly Jamlife Life; readonly double[][] at = new double[2][]; readonly double turn;
        public Jamview(LandView view)
        {
            Life = view.Jamlife; At = new Building { T = "", I = Life.CellI, J = Life.CellJ, Done = true }; Hint = "Ягоды, сахар и ложка: мешайте по кругу, чтобы варенье не убежало"; Times = "TerraMir.Jamtimes"; Names = Goes = new[] { "", "" }; All = ""; Sight = PAN; var o = Evening.Origin(view.Land, At.I, At.J); double t = 0; double[] m = null; for (int k = 0; k < 2; k++) { Life.Look(k, out double x, out double y, out double z, out t); at[k] = new[] { x - o[0], y - o[1], z - o[2] }; if (k == 0) m = new[] { x, y, z }; }
            turn = System.Math.Abs(t) < 1e-3 ? 1e-3 : t; const double UP = .78; double far = Company.Far(Wide(PAN, false)), best = -1, lean = 0; foreach (double a in new[] { 0, .2, -.2, .4, -.4 }) { double s = turn + a, open = view.Open(m[0], m[1] + .05, m[2], System.Math.Sin(s) * System.Math.Cos(UP), System.Math.Sin(UP), System.Math.Cos(s) * System.Math.Cos(UP), far) - System.Math.Abs(a) * .5; if (open > best) { best = open; lean = a; } } Sides = new[] { turn + lean, turn + lean, turn + lean * .5 }; Tilts = new[] { UP, UP, .34 };
        }
        public override double Front(int k) => turn; public override bool Stays(int k) => true; public override double Nearest => .74;
        public override double[] Seen(int k) => at[k == TABLE ? TABLE : PAN]; public override float Wide(int k, bool upright) => k == TABLE ? upright ? .24f : .10f : upright ? .34f : .15f;
        public override string Says(int k) => !Life.On ? "" : Life.Play.Tells(); public override string Name(int k) => Life.On ? Jamming.NAMES[Life.Play.Kind] : Life.Title;
        public override IEnumerable<Folk.Person> People(int k) { foreach (var a in Life.Actors) yield return a.F; }
        public override void Watched(bool on) { Life.Watched = on; }
    }

    public sealed partial class EarthTool
    {
        public const string JAMS = "TerraMir.Jams"; static readonly int[] JAMCLOTHS = { 0xda463c, 0x4273b0, 0xf9cb55, 0x3c9e95, 0xa25dae, 0x84b24b }; static readonly int[] JAMDYES = { 0xd2342c, 0xf59a2a, 0xa31f35, 0x4f5aa8 }; static readonly string[] JAMKINDS = { "Калиновое", "Облепиховое", "Барбарисовое", "Голубичное" };
        int jamKind = -1, jamFinger; float jamFrom; string jamShow = ""; bool[] jamHas = new bool[Jamming.KINDS];      // jamFinger: 1 it leads the spoon, 2 it lies on a jar

        // the kinds that have been in the player's basket, at least one; −1: none yet
        int Jamkinds() { var book = Berrybook.Read(PlayerPrefs.GetString(BERRIES, "")); int last = -1; for (int k = 0; k < jamHas.Length; k++) if (jamHas[k] = book.Of[k] > 0) last = last < 0 || book.Of[k] > 0 && k == jamKind ? k : last; return last; }
        void PlayJam(int kind = -1)
        {
            var life = View.Jamlife; if (life == null) return; if (kind >= 0) jamKind = kind; int k = Jamkinds(); if (k < 0) { Toast("Сначала наберите корзину ягод, а потом сварим варенье", false, 4); PlayBerries(-1); return; }
            if (!life.Start(Rig.tx, Rig.tz, k)) { Toast(life.Calls ? "Все жители сейчас заняты. Загляните чуть позже" : "Для очага нужна ровная лужайка", false, 3); return; }
            SoundView.Now?.Sounds.Tap(); Played(Amusements.Do.Jam); ClosePlace(); selB = null; jamKind = k; jamFinger = 0; jamShow = ""; jamFrom = Time.unscaledTime; life.Finished = Jamdone; bool again = yard is Jamview, back = freeBack; if (again) { jamAgain = true; } Sit(new Jamview(View)); jamAgain = false; if (again) freeBack = back; else Rig.Sudden();
        }
        bool jamAgain;
        void LeaveJam() { if (!(yard is Jamview y)) return; jamFinger = 0; Rig.Scope = null; giftOpen = false; giftTo = null; if (jamAgain) return; y.Life.Finished = null; y.Life.Stop(); }
        void Jamdone(Jamming p)
        {
            var book = Jambook.Read(PlayerPrefs.GetString(JAMS, "")); bool first = book.Add(p.Kind); PlayerPrefs.SetString(JAMS, book.Saved); PlayerPrefs.Save(); SoundView.Now?.Sounds.Ok(); yardNext = 0; jamFinger = 0; int all = book.Jars; Toast(first ? Jamming.NAMES[p.Kind] + ": такого у вас ещё не было!" : "Сварено уже " + all + " " + Chronicle.Plur(all, "банка", "банки", "банок") + " варенья", false, 4);
        }
        // what the finger points at in the pan: 1 = at its rim
        bool Jampoint(Jamlife life, Vector2 at, out double x, out double z) { var ray = cam.ScreenPointToRay(new Vector3(at.x, Screen.height - at.y, 0)); life.Inpan(ray.origin.x, ray.origin.y, -ray.origin.z, ray.direction.x, ray.direction.y, -ray.direction.z, out x, out z); return x * x + z * z < 1.5 * 1.5; }
        void Jamsight(int k) { if (yard.Sight == k) return; yard.Sight = k; yardAims = 1.3; Tells(0); }

        void DrawJam(float u, float left, float right, float top, float bottom)
        {
            var y = (Jamview)yard; var life = y.Life; var e = Event.current; bool lays = e.type == EventType.Layout; if (Key(new Rect(left, top, 128 * u, 38 * u), "home", "Закончить")) { EndYard(); return; } float s = 44 * u, room = right - 8 * u - s; if (Key(new Rect(right - s, bottom - s, s, s), "shutter", "", false, true, false, "Снимок")) { OpenSnap(); return; } if (!life.On) { if (lays) EndYard(); return; } var p = life.Play;
            if (lays) { string now = p.Tells() + p.Kind; if (now != jamShow) { jamShow = now; yardNext = 0; } bool table = p.St is "fill" or "cloth" or "done"; Jamsight(table ? Jamview.TABLE : Jamview.PAN); if (p.St != "done") Rig.Scope ??= NOTURN; else if (Rig.Scope == NOTURN) Rig.Scope = null; }
            if (p.St == "pour" && !p.Poured) { int many = 0; foreach (bool b in jamHas) if (b) many++; if (many > 1) { float w = 164 * u, h = 38 * u, gap = 6 * u, x = right - w, ky = top + h + 10 * u; for (int k = 0; k < jamHas.Length; k++) { if (!jamHas[k]) continue; bool taken = Key(new Rect(x, ky, w, h), "", JAMKINDS[k], k == p.Kind); if (e.type == EventType.Repaint) { var was1 = GUI.color; foreach (var (wide, hex) in new[] { (21, 0xfbf3e0), (17, JAMDYES[k]) }) { GUI.color = new Color((hex >> 16 & 255) / 255f, (hex >> 8 & 255) / 255f, (hex & 255) / 255f, was1.a); GUI.DrawTexture(new Rect(x + 22 * u - wide * u / 2, ky + h / 2 - wide * u / 2, wide * u, wide * u), Swatch()); } GUI.color = was1; } if (taken) { if (k != p.Kind) { jamKind = k; life.Change(k); SoundView.Now?.Sounds.Tap(); yardNext = 0; } return; } ky += h + gap; } } }
            if (p.St == "cloth") { float pad = 9 * u, row = 42 * u, bw = 2 * pad + JAMCLOTHS.Length * 46 * u; var bar = new Rect(left, bottom - row - 2 * pad - 62 * u, bw, row + 2 * pad); drawn.Add(bar); IslandUI.Lay(bar, box); int hit = Swatches(new Rect(bar.x + pad, bar.y + pad, bw - 2 * pad, row), JAMCLOTHS, JAMCLOTHS[0], u, false); if (hit >= 0) { p.Cover(System.Array.IndexOf(JAMCLOTHS, hit)); SoundView.Now?.Sounds.Tap(); } }
            if (p.St == "done") { float w = 158 * u, kx = right - s - 8 * u - w; if (Key(new Rect(kx, bottom - s, w, s), "gift", "Угостить", giftOpen)) { if (giftOpen) giftOpen = false; else OpenJamtreat(life); SoundView.Now?.Sounds.Tap(); return; } if (Key(new Rect(kx, bottom - 2 * s - 8 * u, w, s), "again", "Ещё варенье")) { giftOpen = false; PlayJam(); return; } room -= w + 8 * u; if (giftOpen) { DrawGift(null, u, left, room, bottom, null, p.Kind); return; } }
            float since = Time.unscaledTime - jamFrom; if (since < UNVEILS && e.type == EventType.Repaint) { var was = GUI.color; Veil(1 - since / UNVEILS); GUI.color = was; } YardWords(u, left, room, bottom, lays, y.Name(-1), -1);
            if (jamFinger > 0 && (e.type == EventType.MouseUp || e.rawType == EventType.MouseUp)) { jamFinger = 0; p.Leave(); return; }
            if (e.type == EventType.MouseDown) { foreach (var r in drawn) if (r.Contains(e.mousePosition)) return; if (Jamtouch(life, e.mousePosition, u)) e.Use(); } else if (jamFinger == 1 && e.type == EventType.MouseDrag) { if (Jampoint(life, e.mousePosition, out double x, out double z)) p.Stir(x, z); e.Use(); } else if (jamFinger == 2 && e.type == EventType.MouseDrag) e.Use();
        }
        bool Jamtouch(Jamlife life, Vector2 at, float u)
        {
            var p = life.Play; float Far(string what, int k) { life.Spot(what, k, out double x, out double y, out double z); return Vector2.Distance(Wallpoint(x, y, z), at); }
            switch (p.St)
            {
                case "pour": if (Far("basket", 0) > 96 * u && !(Jampoint(life, at, out double bx, out double bz) && bx * bx + bz * bz < 1)) return false; if (life.Tip()) yardNext = 0; return true;
                case "sugar": if (Far("bowl", 0) > 80 * u && !(Jampoint(life, at, out double sx, out double sz) && sx * sx + sz * sz < 1)) return false; if (life.Strew()) yardNext = 0; return true;
                case "cook":
                    int near = -1; float best = 1e9f; for (int k = 0; k < p.Foams.Count; k++) { var f = p.Foams[k]; if (f.St != 0) continue; life.Panpoint(f.X, f.Z, out double x, out double y, out double z); life.Panpoint(f.X + f.Size, f.Z, out double x1, out double y1, out double z1); var c = Wallpoint(x, y, z); float d = Vector2.Distance(c, at), own = Mathf.Max(20 * u, Vector2.Distance(c, Wallpoint(x1, y1, z1)) * 1.05f); if (d < own && d < best) { best = d; near = k; } }
                    if (near >= 0 && life.Skim(near)) { yardNext = 0; return true; } if (!Jampoint(life, at, out double tx, out double tz)) return false; jamFinger = 1; p.Stir(tx, tz); return true;
                case "fill": int jar = -1; float close = 64 * u; for (int k = 0; k < Jamming.JARS; k++) { float d = Far("jar", k); if (d < close && p.Jars[k] < 1) { close = d; jar = k; } } if (jar < 0 || !p.Fill(jar)) return false; jamFinger = 2; return true;
            }
            return false;
        }
    }
}
