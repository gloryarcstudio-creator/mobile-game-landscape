// Step U1285: the player builds a castle of sand on the beach (Core/Sandlife, rules: Core/Sandwork): below lie the moulds and what adorns a castle, a finger on the sand sets down what was chosen, and a child says what castle it would like.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    sealed class Sandview : Yardview
    {
        public readonly Sandlife Life; readonly double[] at; readonly double turn;
        public Sandview(LandView view)
        {
            Life = view.Sandlife; At = new Building { T = "", I = (int)Life.X, J = (int)Life.Z, Done = true }; Hint = ""; Times = "TerraMir.Sandtimes"; Names = Goes = new string[0]; All = ""; var o = Evening.Origin(view.Land, At.I, At.J); Life.Look(out double x, out double y, out double z, out double t); turn = System.Math.Abs(t) < 1e-3 ? 1e-3 : t; at = new[] { x - o[0], y - o[1], z - o[2] };
            double far = Company.Far(Wide(-1, false)), best = -1, lean = 0; foreach (double a in new[] { .18, -.18, 0, .36, -.36 }) { double s = turn + a, open = view.Open(x, y + .05, z, System.Math.Sin(s) * System.Math.Cos(Sandlife.UP), System.Math.Sin(Sandlife.UP), System.Math.Cos(s) * System.Math.Cos(Sandlife.UP), far) - System.Math.Abs(a) * .1; if (open > best + .02) { best = open; lean = a; } } Sides = new[] { turn + lean }; Tilts = new[] { Sandlife.UP };
        }
        public override double Front(int k) => turn; public override bool Stays(int k) => true; public override double Nearest => .74;
        public override double[] Seen(int k) => at; public override float Wide(int k, bool upright) => upright ? .56f : .31f;
        public string Crab = ""; public float CrabAt = -99; bool Told => Crab != "" && Time.unscaledTime - CrabAt < 6; bool Peeps => Life.Mine != null && Life.Mine.Crab.Seen && Life.Mine.Crab.Met == 0;      // what one has just learnt of the crab
        public override string Name(int k) => Told ? "Краб-комендант" : Life.On && Life.Work.St == "done" ? Peeps ? "Кто там живёт?" : Life.Mine.Kind >= 0 ? Sandwork.PLANS[Life.Mine.Kind].Name : "Ваш замок" : Life.Title;
        public override string Says(int k) => !Life.On || Life.Work.St != "done" ? "" : Told ? Crab : Peeps ? "Из песка вылез краб. Коснитесь его." : Life.Mine.Kind >= 0 ? Sandwork.PLANS[Life.Mine.Kind].Says : "Такого замка не было ещё ни на одном берегу.";
        public override IEnumerable<Folk.Person> People(int k) { foreach (var a in Life.Actors) if (a.H == null) yield return a.F; }
        public override void Watched(bool on) { Life.Watched = on; }
    }

    public sealed partial class EarthTool
    {
        public const string SAND = "TerraMir.Sand", SANDS = "TerraMir.Sands";      // SAND: which castles were built, SANDS: those that stand on the beach
        static readonly string[] SANDPICS = { "own_sd_round", "own_sd_square", "own_sd_wall", "own_sd_gate", "own_sd_cone", "own_sd_dome", "own_sd_flag", "own_sd_lying", "own_sd_pebbles", "own_sd_sprig" };
        bool sandHeld, sandAgain, sandSpade, sandMet; int sandTool; float sandFrom, sandSaid, sandMetAt; string sandWord = ""; Toyshelf sandPics; GUIStyle sandSmall; float sandU; readonly System.Random sandDice = new System.Random();

        void PlaySand() => PlaySand(double.NaN, 0, false);
        // by: near this place, NaN: near the hall; fresh: another castle
        void PlaySand(double byX, double byZ, bool fresh)
        {
            var life = View.Sandlife; if (life == null) return; var book = Sandbook.Read(PlayerPrefs.GetString(SAND, "")); bool again = yard is Sandview && life.On, back = freeBack; double x = byX, z = byZ; if (double.IsNaN(x) && !life.Hall(out x, out z)) { x = Rig.tx; z = Rig.tz; }
            if (!life.Start(x, z, book.Next(sandDice.NextDouble), fresh)) { Toast(again ? "Другого ровного пляжа рядом нет" : life.Calls ? "Все сейчас заняты. Загляните чуть позже" : "Для замка нужен ровный песок у самой воды", false, 3); if (again) EndYard(); return; }
            SoundView.Now?.Sounds.Tap(); Played(Amusements.Do.Sand); ClosePlace(); selB = null; sandHeld = sandSpade = sandMet = false; sandWord = ""; sandFrom = Time.unscaledTime; sandPics ??= new Toyshelf(24, 24); sandMet = life.Work.Meets(life.Work.Wish); if (again) sandAgain = true; Sit(new Sandview(View)); sandAgain = false; if (again) freeBack = back; Rig.Sudden();
        }
        // step U1286: a castle on the map is touched: back to it, or on with it
        bool SandTap(Vector2 at, float other)
        {
            var life = View.Sandlife; if (life == null || life.On || cam == null) return false; Sandlife.Castle best = null; float least = other; foreach (var k in life.Castles) { if (View.Lands.Hidden(View.Land.Idx((int)k.X, (int)k.Z))) continue; var p = cam.WorldToScreenPoint(LandView.ToWorld(k.Wx, k.Y + .08, k.Wz)); var q = cam.WorldToScreenPoint(LandView.ToWorld(k.Wx, k.Y + .08, k.Wz) + cam.transform.right * .46f); if (p.z <= 0) continue; float r = Mathf.Max(18 * U, Mathf.Abs(q.x - p.x)), d = (new Vector2(p.x, p.y) - at).sqrMagnitude; if (d < r * r && d < least) { least = d; best = k; } }
            return best != null && VisitSand(best);
        }
        bool VisitSand(Sandlife.Castle k)
        {
            var life = View.Sandlife; if (k.Work.St != "done") { PlaySand(k.X, k.Z, false); return yard is Sandview; } if (!life.Visit(k)) return false; SoundView.Now?.Sounds.Tap(); ClosePlace(); selB = null; View.Picked = null; View.PickedKid = null; sandHeld = sandSpade = false; sandWord = ""; sandFrom = Time.unscaledTime; Sit(new Sandview(View)); Rig.Sudden(); return yard is Sandview;
        }
        void LeaveSand() { if (!(yard is Sandview y)) return; sandHeld = false; Rig.Scope = null; if (sandAgain) return; y.Life.Stop(); }
        void Sandsay(string words, bool bad = true) { sandWord = words; sandSaid = Time.unscaledTime; if (bad) SoundView.Now?.Sounds.Bad(); }
        int Sandcell(Sandlife life, Vector2 at) { var ray = cam.ScreenPointToRay(new Vector3(at.x, Screen.height - at.y, 0)); return life.Touch(ray.origin.x, ray.origin.y, -ray.origin.z, ray.direction.x, ray.direction.y, -ray.direction.z); }
        // the finger lets go of what it held over this cell
        void Sandput(Sandlife life, int cell)
        {
            if (cell < 0) return; yardNext = 0; if (sandSpade) { if (!life.Take(cell)) Sandsay("Здесь пока нечего убирать", false); return; } string why = life.Put(cell, (Sandwork.Is)sandTool); if (why != "") { Sandsay(why); return; } sandWord = ""; bool now = life.Work.Meets(life.Work.Wish); if (now && !sandMet) { sandMetAt = Time.unscaledTime; SoundView.Now?.Sounds.Wish(); } sandMet = now;
        }
        void Sandfinish(Sandlife life)
        {
            var book = Sandbook.Read(PlayerPrefs.GetString(SAND, "")); int kind = life.Finish(k => book.Times[k] > 0); if (kind < -1) return; bool first = book.Built(kind); PlayerPrefs.SetString(SAND, book.Saved); PlayerPrefs.Save(); yardNext = 0; sandHeld = false; life.Hover = -1; Rig.Scope = null;
            if (first) SoundView.Now?.Sounds.Found(); else SoundView.Now?.Sounds.Ok(); Toast(first ? book.Kinds == Sandwork.PLANS.Length ? "Построены все " + Sandwork.PLANS.Length + " замков из песка!" : "Новый замок в коллекции: уже " + book.Kinds + " из " + Sandwork.PLANS.Length : book.Castles == 1 ? "Ваш первый замок! Он останется на берегу: заглядывайте" : "Это уже ваш " + book.Castles + "-й замок из песка", false, 4);
        }
        void Sandstyles(float u) { if (sandSmall != null && sandU == u) return; sandU = u; CardStyles(u); sandSmall = new GUIStyle(bcardLine) { alignment = TextAnchor.MiddleCenter, wordWrap = false }; }

        void DrawSand(float u, float left, float right, float top, float bottom)
        {
            var y = (Sandview)yard; var life = y.Life; var e = Event.current; bool lays = e.type == EventType.Layout; Sandstyles(u); if (Key(new Rect(left, top, 128 * u, 38 * u), "home", "Закончить")) { EndYard(); return; } float s = 44 * u; if (Key(new Rect(right - s, bottom - s, s, s), "shutter", "", false, true, false, "Снимок")) { OpenSnap(); return; } if (!life.On) { if (lays) EndYard(); return; } var work = life.Work;
            float since = Time.unscaledTime - sandFrom; if (since < UNVEILS && e.type == EventType.Repaint) { var was = GUI.color; Veil(1 - since / UNVEILS); GUI.color = was; }
            if (work.St == "done")
            {
                if (Rig.Scope == NOTURN) Rig.Scope = null; float w = 148 * u, x = right - s - 8 * u - w; if (Key(new Rect(x, bottom - s, w, s), "again", "Ещё замок")) { PlaySand(life.X, life.Z, true); return; } YardWords(u, left, x - 8 * u, bottom, lays, y.Name(-1), -1); if (e.type == EventType.MouseDown) { foreach (var r in drawn) if (r.Contains(e.mousePosition)) return; var ray = cam.ScreenPointToRay(new Vector3(e.mousePosition.x, Screen.height - e.mousePosition.y, 0)); string known = life.Poke(ray.origin.x, ray.origin.y, -ray.origin.z, ray.direction.x, ray.direction.y, -ray.direction.z); if (known != null) { y.Crab = known; y.CrabAt = Time.unscaledTime; yardNext = 0; e.Use(); } } return;
            }
            Sandwish(u, left + 136 * u, right, top, life);
            // below: the spade, one step back, what one can set down, and «Готово»
            float pad = 5 * u, done = 112 * u, tx = left + 2 * (s + 6 * u) + 4 * u, tw = right - s - 8 * u - done - 10 * u - tx, each = Mathf.Min(62 * u, (tw - 2 * pad) / Sandwork.KINDS), high = each + 2 * pad; if (Key(new Rect(right - s - 8 * u - done, bottom - s, done, s), "tick", "Готово", false, work.Enough)) { Sandfinish(life); return; }
            if (Key(new Rect(left, bottom - s, s, s), "spade", "", sandSpade, true, false, "Убрать лопаткой")) { sandSpade = !sandSpade; SoundView.Now?.Sounds.Tap(); return; } if (Key(new Rect(left + s + 6 * u, bottom - s, s, s), "undo", "", false, work.All.Count > 0, false, "Шаг назад")) { life.Undo(); sandMet = work.Meets(work.Wish); return; }
            var bar = new Rect(tx, bottom - high, each * Sandwork.KINDS + 2 * pad, high); drawn.Add(bar); IslandUI.Lay(bar, box); for (int k = 0; k < Sandwork.KINDS; k++)
            {
                var r = new Rect(bar.x + pad + k * each, bar.y + pad, each, each); bool on = !sandSpade && sandTool == k; if (e.type == EventType.Repaint) { if (on) { var was = GUI.color; GUI.color = new Color(1, .80f, .36f, .62f); GUI.DrawTexture(new Rect(r.x + 1 * u, r.y + 1 * u, r.width - 2 * u, r.height - 2 * u), Swatch(), ScaleMode.StretchToFill, true); GUI.color = was; } float big = on ? each * 1.02f : each * .88f; if (sandPics.Of(SANDPICS[k]) is Texture pic) GUI.DrawTexture(new Rect(r.center.x - big / 2, r.center.y - big / 2, big, big), pic, ScaleMode.ScaleToFit, true); }
                if (k == Sandwork.MOULDS && e.type == EventType.Repaint) { var was = GUI.color; GUI.color = new Color(.45f, .30f, .16f, .30f); GUI.DrawTexture(new Rect(r.x - .6f * u, r.y + 7 * u, 1.2f * u, r.height - 14 * u), Texture2D.whiteTexture); GUI.color = was; }
                if (e.type == EventType.MouseDown && r.Contains(e.mousePosition)) { sandTool = k; sandSpade = false; sandWord = ""; SoundView.Now?.Sounds.Tap(); e.Use(); return; }
            }
            // over it: what was chosen, or why it cannot stand there
            bool told = sandWord != "" && Time.unscaledTime - sandSaid < 2.6f; string line = told ? sandWord : sandSpade ? "Лопатка: коснитесь того, что хотите убрать" : Sandwork.NAMES[sandTool] + (work.All.Count == 0 ? ": коснитесь песка, и " + (Sandwork.Moulded((Sandwork.Is)sandTool) ? "ведёрко сделает своё дело" : "украшение ляжет на место") : work.Enough ? "" : ": ещё " + (Sandwork.LEAST - work.All.Count) + " до готового замка"); if (e.type == EventType.Repaint)
            {
                float lw = Mathf.Min(bar.width, sandSmall.CalcSize(new GUIContent(line)).x + 22 * u), lh = 26 * u; var at = new Rect(bar.x, bar.y - lh - 5 * u, lw, lh); IslandUI.Lay(at, box); int size = Lettering.Fit(sandSmall, line, lw - 14 * u, .7f); var ink = sandSmall.normal.textColor; if (told) sandSmall.normal.textColor = new Color(.62f, .16f, .10f); GUI.Label(at, line, sandSmall); sandSmall.normal.textColor = ink; sandSmall.fontSize = size;
            }
            if (sandHeld && (e.type == EventType.MouseUp || e.rawType == EventType.MouseUp)) { sandHeld = false; Rig.Scope = null; int cell = Sandcell(life, e.mousePosition); life.Hover = -1; Sandput(life, cell); return; }
            if (e.type == EventType.MouseDown) { foreach (var r in drawn) if (r.Contains(e.mousePosition)) return; int cell = Sandcell(life, e.mousePosition); if (cell >= 0) { sandHeld = true; Rig.Scope = NOTURN; life.Tool = (Sandwork.Is)sandTool; life.Spade = sandSpade; life.Hover = cell; SoundView.Now?.Sounds.Cell(); e.Use(); } } else if (sandHeld && e.type == EventType.MouseDrag) { int cell = Sandcell(life, e.mousePosition); if (cell != life.Hover) { life.Hover = cell; if (cell >= 0) SoundView.Now?.Sounds.Cell(); } e.Use(); }
        }
        // the child's wish: a face, the words, how much of it is there; a touch asks for another one
        void Sandwish(float u, float left, float right, float top, Sandlife life)
        {
            var work = life.Work; if (work.Wish < 0) return; var plan = Sandwork.PLANS[work.Wish]; bool met = work.Meets(work.Wish); int have = Mathf.Min(plan.Need, work.Have(work.Wish)); string says = met ? "Ура! Это он: «" + plan.Name + "»" : plan.Wish, name = life.Whom; float pad = 8 * u, face = 42 * u, tw = Mathf.Min(right - left - face - 4 * pad - 26 * u, Mathf.Max(bcardLine.CalcSize(new GUIContent(says)).x, 150 * u) + 2 * u), lh = bcardLine.CalcHeight(new GUIContent(says), tw), h = Mathf.Max(face, lh + 17 * u) + 2 * pad, w = tw + face + 3 * pad + 24 * u, beat = Time.unscaledTime - sandMetAt < .6f && met ? 1 + .05f * Mathf.Sin(Mathf.PI * (Time.unscaledTime - sandMetAt) / .6f) : 1;
            var bar = new Rect(right - w, top, w, h); drawn.Add(bar); var e = Event.current; if (e.type == EventType.MouseDown && bar.Contains(e.mousePosition)) { var book = Sandbook.Read(PlayerPrefs.GetString(SAND, "")); work.Wish = book.Next(sandDice.NextDouble, work.Wish); sandMet = work.Meets(work.Wish); life.Changed?.Invoke(); SoundView.Now?.Sounds.Tap(); e.Use(); return; }
            if (e.type != EventType.Repaint) return; var big = new Rect(bar.center.x - w * beat / 2, bar.center.y - h * beat / 2, w * beat, h * beat); IslandUI.Lay(big, box); var a = life.Actors.Count > 0 ? life.Actors[0] : null; Texture pic = a == null ? null : a.H != null ? Kidface(a.H) : folkView != null ? folkView.Face(View.Folk.People.IndexOf(a.F)) : null; if (pic != null) GUI.DrawTexture(new Rect(bar.x + pad, bar.y + (h - face) / 2, face, face), pic, ScaleMode.ScaleToFit, true);
            float x = bar.x + 2 * pad + face, by = bar.yMax - pad - 12 * u; GUI.Label(new Rect(x, bar.y + pad - 2 * u, tw, lh), says, bcardLine); string much = (met ? plan.Need : have) + " из " + plan.Need; float mw = sandSmall.CalcSize(new GUIContent(much)).x + 6 * u; Bar(new Rect(x, by + 1 * u, Mathf.Min(tw - mw, 170 * u), 10 * u), have / (float)plan.Need); GUI.Label(new Rect(x + Mathf.Min(tw - mw, 170 * u) + 2 * u, by - 4 * u, mw, 18 * u), much, sandSmall); Glyph(new Rect(bar.xMax - pad - 18 * u, bar.y + (h - 18 * u) / 2, 18 * u, 18 * u), met ? "tick" : "dice");
        }
    }
}
