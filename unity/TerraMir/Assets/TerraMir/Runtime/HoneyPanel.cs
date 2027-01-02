// Step U1273: the player makes honey from a beehive with a neighbour (Core/Honeylife): the finger leads the smoke to the bees, then the knife along the comb, then the crank round and round, until the jar is full. What blooms near the hive
// makes the kind; eight kinds are kept on a shelf of the collections.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    sealed class Honeyview : Yardview
    {
        public readonly Honeylife Life; readonly double[][] at = new double[Honeylife.SIGHTS][]; readonly double turn; public string Next = "";
        public Honeyview(LandView view)
        {
            Life = view.Honeylife; int c = Life.From, w = view.Land.W; At = new Building { T = "", I = c % w, J = c / w, Done = true }; Hint = "Сначала дымок для пчёл, потом соты и медогонка"; Times = "TerraMir.Honeytimes"; Names = Goes = new[] { "", "", "", "" }; All = ""; Sight = 0; var o = Evening.Origin(view.Land, At.I, At.J); double t = 0; Sides = new double[Honeylife.SIGHTS + 1]; Tilts = new double[Honeylife.SIGHTS + 1];
            for (int k = 0; k < at.Length; k++)
            {
                Life.Look(k, out double x, out double y, out double z, out t); at[k] = new[] { x - o[0], y - o[1], z - o[2] }; double up = Life.Tilt(k), far = Company.Far(Wide(k, false)), best = -9, lean = 0; foreach (double a in new[] { 0, .2, -.2, .4, -.4 }) { double s = t + Life.Side(k) + a, open = System.Math.Min(far, view.Open(x, y + .05, z, System.Math.Sin(s) * System.Math.Cos(up), System.Math.Sin(up), System.Math.Cos(s) * System.Math.Cos(up), far)) - System.Math.Abs(a) * .5; if (open > best) { best = open; lean = a; } } Sides[k + 1] = t + Life.Side(k) + lean; Tilts[k + 1] = up;
            }
            turn = System.Math.Abs(t) < 1e-3 ? 1e-3 : t; Sides[0] = Sides[1]; Tilts[0] = Tilts[1];
        }
        public override double Front(int k) => turn; public override bool Stays(int k) => true; public override double Nearest => .46; public override double Nigh(int k) => k == 1 ? .17 : k == 3 ? .10 : 0;
        static readonly float[] WIDE = { .21f, .02f, .17f, .02f }, TALL = { .40f, .14f, .34f, .10f };
        public override double[] Seen(int k) => at[Mathf.Clamp(k, 0, at.Length - 1)]; public override float Wide(int k, bool upright) => (upright ? TALL : WIDE)[Mathf.Clamp(k, 0, at.Length - 1)];
        public override string Says(int k) => !Life.On ? "" : Life.Play.St == "done" && Life.Play.T > 5 && Next != "" ? Next : Life.Play.Tells(); public override string Name(int k) => Life.On ? Life.Play.Title : Life.Title;
        public override IEnumerable<Folk.Person> People(int k) { foreach (var a in Life.Actors) yield return a.F; }
        public override void Watched(bool on) { Life.Watched = on; }
    }

    // what of it is no model: the glass of the jar, the smoke
    sealed class HoneyView
    {
        readonly Jarglass jar = new Jarglass();
        public void Draw(Honeylife life)
        {
            if (!life.On) return; life.Jar(out double u, out double y, out double v); jar.Draw(Boatcloth.ThreeM(life.Home) * Matrix4x4.Translate(LandView.ToWorld(u, y, v))); if (Draws.Puffs != null) life.Fumes((x, h, z, r, part, thick, n) => Draws.Puffs.Soft((float)x, (float)h, (float)z, (float)r, (float)part, new Color(.93f, .94f, .95f), (float)thick, 1700 + n));
        }
        public void Destroy() => jar.Destroy();
    }

    public sealed partial class EarthTool
    {
        public const string HONEY = "TerraMir.Honey"; bool honeyAgain, honeyHeld; float honeyFrom; string honeyShow = "";

        // cell: this hive; −1: any, rather one that gives a kind which is not there yet
        void PlayHoney(int cell = -1)
        {
            var life = View.Honeylife; if (life == null) return; var book = Honeybook.Read(PlayerPrefs.GetString(HONEY, "")); var has = new bool[Honeying.KINDS]; for (int k = 0; k < has.Length; k++) has[k] = book.Of[k] > 0; bool again = yard is Honeyview && life.On, back = freeBack; double x = cell >= 0 ? cell % View.Land.W + .5 : Rig.tx, z = cell >= 0 ? cell / View.Land.W + .5 : Rig.tz;
            if (!life.Start(x, z, cell, has)) { if (again) { EndYard(); return; } Toast(life.Hives().Count == 0 ? "Нужен улей: он среди украшений" : life.Calls ? "Все жители сейчас заняты. Загляните чуть позже" : "Возле улья нужна ровная свободная клетка", false, 3); return; }
            SoundView.Now?.Sounds.Tap(); Played(Amusements.Do.Honey); ClosePlace(); selB = null; honeyHeld = false; honeyShow = ""; honeyFrom = Time.unscaledTime; yardNext = 0; life.Finished = Honeydone; honeyAgain = true; int missing = book.Of[life.Play.Kind] > 0 || book.Found + 1 < Honeying.KINDS ? book.Missing(life.Play.Kind) : -1; Sit(new Honeyview(View) { Next = missing < 0 ? "" : "Хотите другой мёд? " + Honeying.HINTS[missing] }); honeyAgain = false; freeBack = back && freeBack; Rig.Sudden();
        }
        void LeaveHoney() { if (!(yard is Honeyview y)) return; honeyHeld = false; Rig.Scope = null; giftOpen = false; giftTo = null; if (honeyAgain) return; y.Life.Finished = null; y.Life.Stop(); }
        void Honeydone(Honeying p)
        {
            var book = Honeybook.Read(PlayerPrefs.GetString(HONEY, "")); bool first = book.Add(p.Kind); PlayerPrefs.SetString(HONEY, book.Saved); PlayerPrefs.Save(); yardNext = 0; honeyHeld = false; if (first) SoundView.Now?.Sounds.Found(); else SoundView.Now?.Sounds.Ok(); int all = book.Jars; Toast(first ? book.Found == Honeying.KINDS ? "Все " + Honeying.KINDS + " сортов мёда собраны!" : "Новый сорт! Уже " + book.Found + " из " + Honeying.KINDS : "В кладовой уже " + all + " " + Chronicle.Plur(all, "баночка", "баночки", "баночек") + " мёда", false, 4);
        }
        void Honeysight(int k) { if (yard.Sight == k) return; yard.Sight = k; yardAims = 1.3; Tells(0); }
        // the finger: the smoke, the knife, the crank. first: it is set down
        bool Honeytouch(Honeylife life, Vector2 at, bool first)
        {
            var r = cam.ScreenPointToRay(new Vector3(at.x, Screen.height - at.y, 0)); double ox = r.origin.x, oy = r.origin.y, oz = -r.origin.z, dx = r.direction.x, dy = r.direction.y, dz = -r.direction.z; var p = life.Play; double x, y; switch (p.St)
            {
                case "smoke": if (!life.Air(ox, oy, oz, dx, dy, dz, out x, out y)) return false; p.Smoke(x, y); return true;
                case "uncap": if (!life.Comb(ox, oy, oz, dx, dy, dz, out x, out y) && first) return false; p.Slide(x, y, first || !p.Cutting); return true;
                case "spin": if (!life.Round(ox, oy, oz, dx, dy, dz, out double a, out double far) || first && far > .45) return false; p.Crank(a); return true;
            }
            return false;
        }

        void DrawHoney(float u, float left, float right, float top, float bottom)
        {
            var y = (Honeyview)yard; var life = y.Life; var e = Event.current; bool lays = e.type == EventType.Layout; if (Key(new Rect(left, top, 128 * u, 38 * u), "home", "Закончить")) { EndYard(); return; } float s = 44 * u, room = right - 8 * u - s; if (Key(new Rect(right - s, bottom - s, s, s), "shutter", "", false, true, false, "Снимок")) { OpenSnap(); return; } if (!life.On) { if (lays) EndYard(); return; } var p = life.Play;
            if (lays) { string now = p.Title + y.Says(0); if (now != honeyShow) { honeyShow = now; yardNext = 0; } Honeysight(p.St == "smoke" || p.St == "lift" && p.T < 1.45 ? 0 : p.St is "lift" or "uncap" || p.St == "carry" && p.T < .8 ? 1 : p.St is "carry" or "spin" ? 2 : 3); if (p.St != "done") Rig.Scope ??= NOTURN; else if (Rig.Scope == NOTURN) Rig.Scope = null; }
            if (p.St == "done") { float w = 158 * u, kx = right - s - 8 * u - w; if (Key(new Rect(kx, bottom - s, w, s), "gift", "Угостить", giftOpen)) { if (giftOpen) giftOpen = false; else OpenHoneytreat(life); SoundView.Now?.Sounds.Tap(); return; } if (Key(new Rect(kx, bottom - 2 * s - 8 * u, w, s), "again", "Ещё мёд")) { giftOpen = false; PlayHoney(); return; } if (Key(new Rect(kx, bottom - 3 * s - 16 * u, w, s), "chest", "Коллекции")) { freeBack = false; EndYard(); selB = null; OpenFreetime(); freeTab = Freetime.GROUPS; curioLooks = false; return; } room -= w + 8 * u; if (giftOpen) { DrawGift(null, u, left, room, bottom, null, -1, p.Kind); return; } }
            if (p.St is "smoke" or "uncap" or "spin" && e.type == EventType.Repaint) { float w = 190 * u, h = 12 * u; var at = new Rect(right - w - 8 * u, top + 8 * u, w, h); GUI.Box(new Rect(at.x - 8 * u, at.y - 8 * u, w + 16 * u, h + 16 * u), GUIContent.none, box); Bar(at, (float)p.Share); }
            if (p.Hints && !honeyHeld && e.type == EventType.Repaint) Honeyhint(life, u);
            float since = Time.unscaledTime - honeyFrom; if (since < UNVEILS && e.type == EventType.Repaint) { var was = GUI.color; Veil(1 - since / UNVEILS); GUI.color = was; } YardWords(u, left, room, bottom, lays, y.Name(-1), -1);
            if (honeyHeld && (e.type == EventType.MouseUp || e.rawType == EventType.MouseUp)) { honeyHeld = false; p.Smoke(null, null); p.Lift1(); p.Crank(null); return; }
            if (e.type == EventType.MouseDown) { foreach (var r in drawn) if (r.Contains(e.mousePosition)) return; if (Honeytouch(life, e.mousePosition, true)) { honeyHeld = true; yardNext = 0; e.Use(); } } else if (honeyHeld && e.type == EventType.MouseDrag) { Honeytouch(life, e.mousePosition, false); e.Use(); }
        }
        // a light spot that shows what to do: to the bees, over the wax, round the crank
        void Honeyhint(Honeylife life, float u)
        {
            var p = life.Play; float t = Mathf.Repeat(Time.unscaledTime * .55f, 1.3f); if (t > 1) return; Vector2 at; if (p.St == "uncap") { if (!p.Left(out double x, out double y)) return; life.Combpoint(x - .05 + .10 * t, y, out double cx, out double cy, out double cz); at = Wallpoint(cx, cy, cz); }
            else if (p.St == "spin") { life.Crankpoint(t * 4.2, out double kx, out double ky, out double kz); at = Wallpoint(kx, ky, kz); } else { Honeying.Bee bee = null; foreach (var b in p.Bees) if (!b.Sat) { bee = b; break; } if (bee == null) return; life.Spot(bee, out double bx, out double by, out double bz); at = Wallpoint(bx, by, bz); }
            var was = GUI.color; float a = Mathf.Sin(Mathf.PI * t); foreach (var (wide, alpha) in new[] { (46f, .22f), (30f, .34f), (15f, .75f) }) { GUI.color = new Color(1, .97f, .84f, alpha * a * was.a); GUI.DrawTexture(new Rect(at.x - wide * u / 2, at.y - wide * u / 2, wide * u, wide * u), Swatch()); } GUI.color = was;
        }
    }
}
