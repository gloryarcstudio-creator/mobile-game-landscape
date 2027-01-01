// Step U1263: the player helps beside a building site (Core/Wallcrew): a touch on one of the three boards, and the neighbours carry it to the wall; then the finger down raises the hammer, the finger up lets it fall. Every wall brings the
// site's end a little nearer. When the building is finished meanwhile, one sees it, and the look is over.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    sealed class Wallview : Yardview
    {
        public readonly Wallcrew Life; readonly LandView view; readonly double[] at; readonly double turn; public bool Ready;      // Ready: the building is finished
        public Wallview(LandView view, Building b)
        {
            this.view = view; At = b; Life = view.Wallcrew; Hint = "Сначала доска по длине просвета, потом гвозди. Каждая стена ускоряет стройку"; Times = "TerraMir.Walltimes"; Names = Goes = new string[0]; All = ""; var o = Evening.Origin(view.Land, b.I, b.J); Life.Look(out double x, out double y, out double z, out double t); turn = System.Math.Abs(t) < 1e-3 ? 1e-3 : t; at = new[] { x - o[0], y - o[1], z - o[2] };
            // from the front, or a little from the side where something stands close before it
            double far = Company.Far(Wide(-1, false)), best = -1, lean = 0; foreach (double a in new[] { 0, .24, -.24, .48, -.48 }) { double s = turn + a, open = view.Open(x, y + .1, z, System.Math.Sin(s) * System.Math.Cos(.38), System.Math.Sin(.38), System.Math.Cos(s) * System.Math.Cos(.38), far) - System.Math.Abs(a) * .4; if (open > best) { best = open; lean = a; } } Sides = new[] { turn + lean }; Tilts = new[] { .38 };
        }
        public override double Front(int k) => turn; public override bool Stays(int k) => true; public override double Nearest => .80;
        public override double[] Seen(int k) => at; public override float Wide(int k, bool upright) => upright ? .80f : .50f;
        public override string Says(int k) => Ready ? "Стройка закончена. Спасибо за помощь!" : Life.Tells(); public override string Name(int k) => Ready ? Construction.DisplayName(At) : Life.Wall.Now.Name + " · " + Life.Wall.Done + " из " + Life.Wall.Now.Gaps.Length;
        public override IEnumerable<Folk.Person> People(int k) { foreach (var a in Life.Actors) if (a.St != "way") yield return a.F; }
        public override void Watched(bool on) { Life.Watched = on; if (!on) Life.Release(); }
    }

    public sealed partial class EarthTool
    {
        public const string WALLED = "TerraMir.Walled"; string wallShow = ""; bool wallHeld; float wallOver, wallFrom;

        // the site that is meant, or the one nearest to what the player looks at
        void PlayWalls(Building at)
        {
            var life = View.Wallcrew; if (life == null) return; if (at == null || !life.Fits(at)) at = life.Site(Rig.tx, Rig.tz); if (at == null) { Toast("Сейчас ничего не строится", false, 3); return; } if (!life.Start(at, true)) { Toast("Все жители сейчас заняты. Загляните чуть позже", false, 3); return; }
            SoundView.Now?.Sounds.Tap(); Played(Amusements.Do.Walls); selB = null; wallShow = ""; wallHeld = false; wallOver = 0; wallFrom = Time.unscaledTime; life.Raised = WallRaised; life.Struck = WallStruck; Sit(new Wallview(View, at));
        }
        void LeaveWalls() { if (!(yard is Wallview y)) return; y.Life.Raised = null; y.Life.Struck = null; wallHeld = false; Rig.Scope = null; }
        void WallStruck(bool home) { if (home) yardNext = 0; }
        void WallRaised(Building b)
        {
            PlayerPrefs.SetInt(WALLED, PlayerPrefs.GetInt(WALLED, 0) + 1); PlayerPrefs.Save(); int by = View.Sites.Quicken(b); SoundView.Now?.Sounds.Ok(); yardNext = 0; if (by > 0) View.SaveNow(); Toast(by <= 0 ? "Стена готова! Строители говорят спасибо" : "Стена готова: стройка закончится на " + (by == 60 ? "минуту" : by + " " + Chronicle.Plur(by, "секунду", "секунды", "секунд")) + " раньше", false, 4);
        }

        void DrawWalls(float u, float left, float right, float top, float bottom)
        {
            var y = (Wallview)yard; var life = y.Life; var e = Event.current; bool lays = e.type == EventType.Layout; if (Key(new Rect(left, top, 128 * u, 38 * u), "home", "Закончить")) { EndYard(); return; } float s = 44 * u; if (Key(new Rect(right - s, bottom - s, s, s), "shutter", "", false, true, false, "Снимок")) { OpenSnap(); return; }
            if (lays)
            {
                string now = life.Show + life.Wall.Done + life.Wall.Hand; if (now != wallShow) { wallShow = now; yardNext = 0; } if (life.Nails || life.Picks) Rig.Scope ??= NOTURN; else if (Rig.Scope == NOTURN) Rig.Scope = null;
                if (!life.At(y.At)) { if (!View.Sites.List.Contains(y.At) || !y.At.Done) { EndYard(); return; } if (wallOver == 0) { wallOver = Time.unscaledTime; y.Ready = true; yardNext = 0; } else if (Time.unscaledTime - wallOver > 3.6f) { EndYard(); return; } }
            }
            if (e.type == EventType.Repaint && life.At(y.At)) Wallsign(y, u); float since = Time.unscaledTime - wallFrom; if (since < UNVEILS && e.type == EventType.Repaint) { var was = GUI.color; Veil(1 - since / UNVEILS); GUI.color = was; }
            YardWords(u, left, right - 8 * u - s, bottom, lays, y.Name(-1), -1); if (!life.At(y.At)) return;
            if (wallHeld && (e.type == EventType.MouseUp || e.rawType == EventType.MouseUp)) { wallHeld = false; life.Release(); return; } if (e.type != EventType.MouseDown) return; foreach (var r in drawn) if (r.Contains(e.mousePosition)) return;
            if (life.Nails) { if (life.Raise()) { wallHeld = true; e.Use(); } return; } if (!life.Picks) return; int k = Wallboard1(life, e.mousePosition, 46 * u); if (k >= 0 && life.Take1(k)) { yardNext = 0; e.Use(); }
        }
        Vector2 Wallpoint(double x, double y, double z) { var p = cam.WorldToScreenPoint(LandView.ToWorld(x, y, z)); return new Vector2(p.x, Screen.height - p.y); }
        // the board on the bench that lies nearest to the finger
        int Wallboard1(Wallcrew life, Vector2 at, float most)
        {
            int best = -1; for (int k = 0; k < Boardwall.CHOICE; k++) { life.Lying(k, out double ax, out double ay, out double az, out double bx, out double by, out double bz); var a = Wallpoint(ax, ay, az); var b = Wallpoint(bx, by, bz); float d = Vector2.Distance(at, a + (b - a) * Mathf.Clamp01(Vector2.Dot(at - a, b - a) / Mathf.Max(1, (b - a).sqrMagnitude))); if (d < most) { most = d; best = k; } } return best;
        }
        // round the nail whose turn it is: how high the hammer is
        void Wallsign(Wallview y, float u)
        {
            var life = y.Life; if (!life.Nails) return; life.Nail1(out double x, out double h, out double z); var p = Wallpoint(x, h, z); float w = (float)life.Swing, r = (15 + 15 * w) * u; var was = GUI.color; GUI.color = new Color(1, .80f, .34f, .30f + .25f * w); GUI.DrawTexture(new Rect(p.x - r, p.y - r, 2 * r, 2 * r), Racedot); GUI.color = was;
        }
    }
}
