// Step U1289: the player weaves a wreath for a neighbour (Core/Garlandlife): the finger goes round the willow ring and leaves a flower of the chosen kind in each place. Afterwards the neighbour wears it.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    sealed class Garlandview : Yardview
    {
        public readonly Garlandlife Life; readonly double[] o, seen = new double[3]; readonly double turn;
        public Garlandview(LandView view)
        {
            Life = view.Garlandlife; At = new Building { T = "", I = Life.CellI, J = Life.CellJ, Done = true }; Hint = ""; Times = "TerraMir.Garlandtimes"; Names = Goes = new[] { "" }; All = ""; o = Evening.Origin(view.Land, At.I, At.J); Life.Look(false, out double x, out double y, out double z, out double t); turn = System.Math.Abs(t) < 1e-3 ? 1e-3 : t;
            double best = -1, lean = 0; foreach (double a in new[] { 0, .14, -.14, .28, -.28 }) { double s = turn + a, open = view.Open(x, y + .05, z, System.Math.Sin(s) * System.Math.Cos(Garlandlife.UP), System.Math.Sin(Garlandlife.UP), System.Math.Cos(s) * System.Math.Cos(Garlandlife.UP), 1.3) - System.Math.Abs(a) * .6; if (open > best + .02) { best = open; lean = a; } } Sides = new[] { turn + lean, turn + lean }; Tilts = new[] { Garlandlife.UP, .20 };
        }
        // −1: the ring before the chest; 0: afterwards, all of them
        public override double Front(int k) => turn; public override bool Stays(int k) => true; public override double Nearest => .40; public override double Nigh(int k) => k < 0 ? Life.Small1 ? .19 : .03 : 0;
        public override double[] Seen(int k) { Life.Look(k >= 0, out double x, out double y, out double z, out _); seen[0] = x - o[0]; seen[1] = y - o[1]; seen[2] = z - o[2]; return seen; } public override float Wide(int k, bool upright) => k < 0 ? upright ? .16f : .035f : upright ? .34f : .17f;
        public override string Name(int k) => Life.Name >= 0 ? Garland.NAMES[Life.Name] : Life.Title; public override string Says(int k) => Life.Name >= 0 ? Garland.SAYS[Life.Name] : "";
        public override IEnumerable<Folk.Person> People(int k) { foreach (var a in Life.Actors) if (a.H == null) yield return a.F; }
        public override void Watched(bool on) { Life.Watched = on; }
    }

    public sealed partial class EarthTool
    {
        public const string GARLANDS = "TerraMir.Garlands"; static readonly string[] WREATHPICS = { "own_wr_f0", "own_wr_f1", "own_wr_f2", "own_wr_f3", "own_wr_f4", "own_wr_f5", "own_wr_f6", "own_wr_f7", "own_wr_f8" };
        bool wreathHeld, wreathAgain, wreathMet; float wreathFrom, wreathMetAt, wreathSince, wreathU; string wreathLine = ""; Toyshelf wreathPics; GUIStyle wreathSmall;

        void PlayGarland()
        {
            var life = View.Garlandlife; if (life == null) return; var book = Garlandbook.Read(PlayerPrefs.GetString(GARLANDS, "")); bool again = yard is Garlandview && life.On; var hall = View.Sites.Hall; double x = hall != null ? hall.I + 1 : Rig.tx, z = hall != null ? hall.J + 1 : Rig.tz;
            life.Greet = a => SoundView.Now?.Greet(a.H != null ? a.H.K : View.Folk.People.IndexOf(a.F), a.H != null); life.Finished = Garlanded;
            if (!life.Start(x, z, book.Woven)) { Toast(again ? "Больше никто не свободен. Загляните чуть позже" : life.Calls ? "Все сейчас заняты. Загляните чуть позже" : "Для этого нужна свободная лужайка", false, 3); if (again) EndYard(); return; }
            SoundView.Now?.Sounds.Tap(); Played(Amusements.Do.Garland); wreathHeld = wreathMet = false; wreathLine = ""; wreathPics ??= new Toyshelf(0, 66); yardNext = 0; if (again) return; ClosePlace(); selB = null; View.Picked = null; View.PickedKid = null; wreathFrom = Time.unscaledTime; Sit(new Garlandview(View)); Rig.Sudden();
        }
        void LeaveGarland() { if (!(yard is Garlandview y)) return; if (Rig.Scope == NOTURN) Rig.Scope = null; wreathHeld = false; y.Life.Finished = null; y.Life.Stop(); }
        // it is on the head: what it is called, and whether it is a new one
        void Garlanded(Garland g)
        {
            var book = Garlandbook.Read(PlayerPrefs.GetString(GARLANDS, "")); int name = g.Name; bool first = book.Add(name); PlayerPrefs.SetString(GARLANDS, book.Saved); PlayerPrefs.Save(); yardNext = 0; wreathSince = Time.unscaledTime; View.SaveNow(); if (first) SoundView.Now?.Sounds.Found(); else SoundView.Now?.Sounds.Ok();
            Toast(first ? book.Kinds == Garland.NAMED ? "Сплетены все " + Garland.NAMED + " венков!" : "Новый венок в коллекции: уже " + book.Kinds + " из " + Garland.NAMED : "Это уже ваш " + book.Woven + "-й венок", false, 4);
        }
        int Wreathplace(Garlandlife life, Vector2 at, bool drags) { var ray = cam.ScreenPointToRay(new Vector3(at.x, Screen.height - at.y, 0)); return life.Touch(ray.origin.x, ray.origin.y, -ray.origin.z, ray.direction.x, ray.direction.y, -ray.direction.z, drags); }
        void Wreathed(Garlandlife life, int place) { if (life.Draw(place) == 0) return; bool now = life.Play.Pleased; if (now && !wreathMet) { wreathMetAt = Time.unscaledTime; SoundView.Now?.Sounds.Wish(); } wreathMet = now; }
        void Wreathstyles(float u) { if (wreathSmall != null && wreathU == u) return; wreathU = u; CardStyles(u); wreathSmall = new GUIStyle(bcardLine) { alignment = TextAnchor.MiddleCenter, wordWrap = false }; }

        void DrawGarland(float u, float left, float right, float top, float bottom)
        {
            var y = (Garlandview)yard; var life = y.Life; var e = Event.current; bool lays = e.type == EventType.Layout; Wreathstyles(u); Vernstyles(u); if (Key(new Rect(left, top, 128 * u, 38 * u), "home", "Закончить")) { EndYard(); return; } float s = 44 * u; if (Key(new Rect(right - s, bottom - s, s, s), "shutter", "", false, true, false, "Снимок")) { OpenSnap(); return; } if (!life.On) { if (lays) EndYard(); return; }
            float since = Time.unscaledTime - wreathFrom; if (since < UNVEILS && e.type == EventType.Repaint) { var was = GUI.color; Veil(1 - since / UNVEILS); GUI.color = was; } if (lays) { int sight = life.Name >= 0 && life.Stage != "weave" && life.Stage != "come" ? 0 : -1; if (yard.Sight != sight) { yard.Sight = sight; yardAims = 1.3; } } var g = life.Play;
            if (life.Stage is "lift" or "glad" or "over")
            {
                if (Rig.Scope == NOTURN) Rig.Scope = null; wreathHeld = false; float w = 148 * u, x = right - s - 8 * u - w; if (life.Stage == "over" && Key(new Rect(x, bottom - s, w, s), "again", "Ещё венок")) { PlayGarland(); return; } if (life.Stage == "lift") return; YardWords(u, left, x - 8 * u, bottom, lays, y.Name(-1), -1); if (life.Line != wreathLine) { wreathLine = life.Line; vernSince = Time.unscaledTime; yardNext = 0; } if (life.Line != "" && life.Who != null) Vernwords(u, left, right, top, life.Who, life.Line); return;
            }
            Wreathwish(u, left + 136 * u, right, top, life);
            // below: one step back, a flower out again, taking turns, the nine, and «Надеть»
            float pad = 5 * u, done = 124 * u, tx = left + 3 * (s + 6 * u) + 4 * u, tw = right - s - 8 * u - done - 10 * u - tx, each = Mathf.Min(62 * u, (tw - 2 * pad) / Garland.KINDS), high = each + 2 * pad; if (Key(new Rect(right - s - 8 * u - done, bottom - s, done, s), "tick", "Надеть", g.Count == Garland.PLACES, g.Enough && life.Stage == "weave")) { life.Wear(); yardNext = 0; return; }
            if (Key(new Rect(left, bottom - s, s, s), "undo", "", false, g.Undoes, false, "Шаг назад")) { life.Undo(); wreathMet = g.Pleased; return; } if (Key(new Rect(left + s + 6 * u, bottom - s, s, s), "rub", "", g.Clears, g.Count > 0 || g.Clears, false, "Вынуть цветок")) { g.Clears = !g.Clears; SoundView.Now?.Sounds.Tap(); return; }
            var two = new Rect(left + 2 * (s + 6 * u), bottom - s, s, s); if (Button(two, "", g.Mixed)) { g.Mix(!g.Mixed); SoundView.Now?.Sounds.Tap(); return; } if (e.type == EventType.Repaint) for (int k = 0; k < 2; k++) if (wreathPics.Of(WREATHPICS[k == 0 ? Garland.DAISY : Garland.CORNFLOWER]) is Texture half) GUI.DrawTexture(new Rect(two.x + (k == 0 ? 2 : 17) * u, two.y + (k == 0 ? 3 : 16) * u, 25 * u, 25 * u), half, ScaleMode.ScaleToFit, true);      // two that take turns
            var bar = new Rect(tx, bottom - high, each * Garland.KINDS + 2 * pad, high); drawn.Add(bar); IslandUI.Lay(bar, box); for (int k = 0; k < Garland.KINDS; k++)
            {
                var r = new Rect(bar.x + pad + k * each, bar.y + pad, each, each); int turn = g.Clears ? -1 : g.Bunch.IndexOf(k); bool on = turn >= 0; if (e.type == EventType.Repaint)
                {
                    if (on) { var was = GUI.color; GUI.color = new Color(1, .80f, .36f, .62f); GUI.DrawTexture(new Rect(r.x + 1 * u, r.y + 1 * u, r.width - 2 * u, r.height - 2 * u), Swatch(), ScaleMode.StretchToFill, true); GUI.color = was; } float big = on ? each * 1.10f : each * .96f; if (wreathPics.Of(WREATHPICS[k]) is Texture pic) GUI.DrawTexture(new Rect(r.center.x - big / 2, r.center.y - big / 2, big, big), pic, ScaleMode.ScaleToFit, true);
                    if (on && g.Bunch.Count > 1) { float d = 17 * u; var at = new Rect(r.xMax - d, r.y - 2 * u, d, d); var was = GUI.color; GUI.color = new Color(.42f, .26f, .13f); GUI.DrawTexture(at, Racedot, ScaleMode.StretchToFill, true); GUI.color = was; var ink = wreathSmall.normal.textColor; wreathSmall.normal.textColor = new Color(1, .96f, .86f); int size = Lettering.Fit(wreathSmall, "3", 9 * u, .6f); GUI.Label(at, (turn + 1).ToString(), wreathSmall); wreathSmall.fontSize = size; wreathSmall.normal.textColor = ink; }
                }
                if (e.type == EventType.MouseDown && r.Contains(e.mousePosition)) { g.Choose(k); SoundView.Now?.Sounds.Tap(); e.Use(); return; }
            }
            if (e.type == EventType.Repaint && life.Stage == "weave")
            {
                int left1 = Garland.LEAST - g.Count; string kind = g.Clears ? "Ведите пальцем: цветы выйдут из венка" : g.Mixed && g.Bunch.Count == 1 ? "Выберите ещё один или два цветка: они пойдут по очереди" : g.Bunch.Count > 1 ? "Цветы идут по очереди" : Garland.FLOWERS[g.Bunch[0]], line = g.Clears || g.Mixed && g.Bunch.Count == 1 ? kind : g.Count == 0 ? kind + ": ведите пальцем по обручу" : left1 > 0 ? kind + ": ещё " + left1 + " до венка" : g.Count < Garland.PLACES ? kind + ": " + g.Count + " из " + Garland.PLACES : "Круг замкнулся. Можно надевать!";
                float lw = Mathf.Min(bar.width, wreathSmall.CalcSize(new GUIContent(line)).x + 22 * u), lh = 26 * u; var at = new Rect(bar.x, bar.y - lh - 5 * u, lw, lh); IslandUI.Lay(at, box); int size = Lettering.Fit(wreathSmall, line, lw - 14 * u, .7f); GUI.Label(at, line, wreathSmall); wreathSmall.fontSize = size;
            }
            if (wreathHeld && (e.type == EventType.MouseUp || e.rawType == EventType.MouseUp)) { wreathHeld = life.Fingered = false; Rig.Scope = null; g.Begin(); return; }
            if (e.type == EventType.MouseDown) { foreach (var r in drawn) if (r.Contains(e.mousePosition)) return; int place = Wreathplace(life, e.mousePosition, false); if (place >= 0) { wreathHeld = life.Fingered = true; Rig.Scope = NOTURN; g.Begin(); Wreathed(life, place); e.Use(); } } else if (wreathHeld && e.type == EventType.MouseDrag) { Wreathed(life, Wreathplace(life, e.mousePosition, true)); e.Use(); }
        }
        // what the neighbour would like: the face, the words, the flower and how many of it there are
        void Wreathwish(float u, float left, float right, float top, Garlandlife life)
        {
            var g = life.Play; if (g.Wish < 0 || life.Who == null) return; bool met = g.Pleased; int have = Mathf.Min(Garland.ENOUGH, g.Of(g.Wish)); string says = met ? "Да, вот так! Спасибо!" : Garland.WISHES[g.Wish]; float pad = 8 * u, face = 46 * u, pic = 40 * u, tw = Mathf.Min(Mathf.Min(right - left, 430 * u) - face - pic - 4 * pad, Mathf.Max(bcardLine.CalcSize(new GUIContent(says)).x, 150 * u) + 2 * u), lh = bcardLine.CalcHeight(new GUIContent(says), tw), h = Mathf.Max(face, lh + 33 * u) + 2 * pad, w = tw + face + pic + 4 * pad, beat = Time.unscaledTime - wreathMetAt < .6f && met ? 1 + .05f * Mathf.Sin(Mathf.PI * (Time.unscaledTime - wreathMetAt) / .6f) : 1;
            var bar = new Rect(right - w, top, w, h); drawn.Add(bar); if (Event.current.type != EventType.Repaint) return; IslandUI.Lay(new Rect(bar.center.x - w * beat / 2, bar.center.y - h * beat / 2, w * beat, h * beat), box); var a = life.Who; Texture head = a.H != null ? Kidface(a.H) : folkView != null ? folkView.Face(View.Folk.People.IndexOf(a.F)) : null; if (head != null) GUI.DrawTexture(new Rect(bar.x + pad, bar.y + (h - face) / 2, face, face), head, ScaleMode.ScaleToFit, true);
            float x = bar.x + 2 * pad + face, by = bar.yMax - pad - 12 * u; GUI.Label(new Rect(x, bar.y + pad - 3 * u, tw, 14 * u), life.Whom.ToUpper(), vernCaps); GUI.Label(new Rect(x, bar.y + pad + 11 * u, tw, lh), says, bcardLine); string much = have + " из " + Garland.ENOUGH; float mw = wreathSmall.CalcSize(new GUIContent(much)).x + 6 * u, bw = Mathf.Min(tw - mw, 150 * u); Bar(new Rect(x, by + 1 * u, bw, 10 * u), have / (float)Garland.ENOUGH); GUI.Label(new Rect(x + bw + 2 * u, by - 4 * u, mw, 18 * u), much, wreathSmall);
            var flower = new Rect(bar.xMax - pad - pic, bar.y + (h - pic) / 2, pic, pic); if (wreathPics.Of(WREATHPICS[g.Wish]) is Texture t) GUI.DrawTexture(flower, t, ScaleMode.ScaleToFit, true); if (met) Glyph(new Rect(flower.xMax - 15 * u, flower.yMax - 15 * u, 18 * u, 18 * u), "tick");
        }
    }
}
