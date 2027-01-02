// Step U1260: a look at the shipyard (Core/Shipwrights), where a ship grows on the slip: every touch is a stroke of the hammer or the brush; its colours and its name are chosen; «На воду!» sends it down the slip, and the camera goes with it
// until it is far out.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    sealed class Slipview : Yardview
    {
        public const int WHOLE = 0, HANDS = 1, BOW = 2; public readonly Shipwrights Life; public bool Aside; /* the sheet of colours lies over the left part of the picture */ readonly LandView view; readonly double turn; bool comes = true;
        public Slipview(LandView view, Building b)
        {
            this.view = view; At = b; Life = view.Shipwrights; turn = double.IsNaN(b.Rot) ? view.Sites.YardRot(b.I, b.J) : b.Rot; if (System.Math.Abs(turn) < 1e-3) turn = 1e-3; Hint = "Касайтесь корабля: каждое касание как удар молотка"; Times = "TerraMir.Sliptimes"; Names = new[] { "Корабль", "Мастера", "С носа" }; Goes = new[] { "К кораблю", "К мастерам", "С носа" }; All = "Вся верфь";
            // from the front, over the quay on the left: on the right the crane stands before the ship. Where a slope or a tree is too close there, more from the front
            var o = Evening.Origin(view.Land, b.I, b.J); double lean = -.58; foreach (double a in new[] { -.58, -.34, -.10, .30 }) { double s = turn + a, far = Company.Far(1.25f); lean = a; if (view.Open(o[0] + .7 * System.Math.Sin(turn) + 1.6 * System.Math.Sin(s), o[1] + .9, o[2] + .7 * System.Math.Cos(turn) + 1.6 * System.Math.Cos(s), System.Math.Sin(s) * System.Math.Cos(.30), System.Math.Sin(.30), System.Math.Cos(s) * System.Math.Cos(.30), far - 1.6) > (far - 1.6) * .9) break; }
            Sides = new[] { turn + lean, turn + lean, turn + lean - .14, turn + lean * .4 }; Tilts = new[] { .40, .30, .20, .24 };
        }
        public override double Front(int k) => turn;
        public override double[] Seen(int k) { var p = Life.Look(k, out _); var o = Evening.Origin(view.Land, At.I, At.J); double low = k == HANDS ? .12 : Life.Show is "work" or "knock" or "keel" ? .24 : .34; return p == null ? new[] { 0, .3, .7 } : new[] { p[0] - o[0], p[1] - o[1] - low, p[2] - o[2] } is var at && Aside && k < HANDS ? new[] { at[0] - .80 * System.Math.Cos(Sides[k + 1]), at[1] - .12, at[2] + .80 * System.Math.Sin(Sides[k + 1]) } : at; }      // the card lies over the lower part of the picture
        public override bool Stays(int k) => true;
        public override float Wide(int k, bool upright) { Life.Look(k, out double wide); return (float)wide * (upright ? 1.2f : 1); }
        static readonly double[] YARD = { -2.1, 2.9, -2.1, 2.1, 2.1 }; public override double[] Opens(int k) => Life.Show is "away" ? null : YARD;
        public override string Says(int k) => Life.Tells(); public override string Name(int k) => "Корабль " + Life.Leaving;
        public override IEnumerable<Folk.Person> People(int k) { foreach (var a in Life.Actors) if (a.H == null && a.St != "way") yield return a.F; }
        public override void Watched(bool on) { Life.Watched = on; if (!on || !comes) return; comes = false; Life.Start(true, At); }
    }

    public sealed partial class EarthTool
    {
        public const string SHIPS = "TerraMir.Ships"; string slipShow = ""; bool slipHues; int[] slipSides, slipBands;

        // the shipyard nearest to what the player looks at
        void PlayShip(Building at)
        {
            if (at == null) { float least = 1e9f; foreach (var b in View.Sites.List) { if (b.T != Shipwrights.KIND || YardOf(b) == null || View.Lands.Hidden(View.Land.Idx(b.I, b.J))) continue; float d = Vector2.Distance(new Vector2(b.I + 1, b.J + 1), new Vector2(Rig.tx, Rig.tz)); if (d < least) { least = d; at = b; } } } if (at == null) { Toast("Нужна готовая верфь", false, 3); return; } SeeYard(at);
        }
        void SeeSlip(Slipview y) { slipShow = ""; slipHues = false; Played(Amusements.Do.Ship); y.Sight = Slipview.WHOLE; y.Life.Launched += SlipLaunched; }
        void LeaveSlip() { if (!(yard is Slipview y)) return; y.Life.Launched -= SlipLaunched; slipHues = false; }
        void SlipLaunched() { SoundView.Now?.Sounds.Fanfare(); yardNext = 0; }

        // the keys, the colours, the finger. True: something was pressed
        bool DrawSlip(float u, float left, float right, float bottom, float w, float s)
        {
            var life = ((Slipview)yard).Life; var ship = life.Ship; bool stands = life.Working || life.Ready; if (Event.current.type == EventType.Layout)
            {
                string now = life.Show + ship.Step; if (now != slipShow) { if (life.Show == "away" && !slipShow.StartsWith("away")) Toast("Корабль " + life.Leaving + " ушёл к дальним соседям. Спущено кораблей: " + ship.Gone, false, 5); slipShow = now; yardNext = 0; } if (!stands) slipHues = false; ((Slipview)yard).Aside = slipHues && Screen.width > Screen.height;
            }
            var key = new Rect(right - w, bottom - 2 * s - 8 * u, w, s); if (life.Ready) { if (Key(key, "boat", "На воду!", true)) { slipHues = false; if (life.Launch()) { if (yard.Sight != Slipview.WHOLE) YardStep(Slipview.WHOLE); SoundView.Now?.Sounds.Ok(); } yardNext = 0; return true; } key.y -= s + 8 * u; }
            if (stands && Key(key, "brush", "Цвет и имя", slipHues)) { slipHues = !slipHues; SoundView.Now?.Sounds.Tap(); return true; } if (slipHues) Sliphues(ship, u, left, right - w - 16 * u - s, bottom - 74 * u); var e = Event.current; if (e.type != EventType.MouseDown || !life.Working) return false; foreach (var r in drawn) if (r.Contains(e.mousePosition)) return false; if (life.Strike()) { slipHues = false; yardNext = 0; } return false;
        }
        // the side, the band on top with the stripes of the sail, the name
        void Sliphues(Shipbook ship, float u, float left, float right, float bottom)
        {
            CardStyles(u); Aim(u); float pad = 9 * u, row = 38 * u, gap = 4 * u, lw = 66 * u, bw = Mathf.Min(right - left, 2 * pad + lw + 8 * 46 * u), bh = 2 * pad + 3 * row + 2 * gap; var bar = new Rect(left, bottom - bh, bw, bh); drawn.Add(bar); IslandUI.Lay(bar, box); slipSides ??= System.Array.ConvertAll(Shipbook.SIDES, d => d.Rgb); slipBands ??= System.Array.ConvertAll(Shipbook.BANDS, d => d.Rgb);
            float x = bar.x + pad, y = bar.y + pad; void Label(string text, float at) => GUI.Label(new Rect(x, at + (row - Lettering.High(aimName, 20 * u)) * .5f, lw, Lettering.High(aimName, 20 * u)), text, aimName); void Kept() { ship.Own = true; View.Shipwrights.Kept?.Invoke(); yardNext = 0; SoundView.Now?.Sounds.Tap(); }
            Label("Борт", y); int hit = Swatches(new Rect(x + lw, y, bw - 2 * pad - lw, row), slipSides, slipSides[ship.Side], u); if (hit >= 0 && hit != slipSides[ship.Side]) { ship.Side = System.Array.IndexOf(slipSides, hit); Kept(); } y += row + gap; Label("Полоса", y); hit = Swatches(new Rect(x + lw, y, bw - 2 * pad - lw, row), slipBands, slipBands[ship.Band], u); if (hit >= 0 && hit != slipBands[ship.Band]) { ship.Band = System.Array.IndexOf(slipBands, hit); Kept(); } y += row + gap;
            float kw = 150 * u; Label("Имя", y); GUI.Label(new Rect(x + lw, y + (row - Lettering.High(aimName, 20 * u)) * .5f, bw - 2 * pad - lw - kw - gap, Lettering.High(aimName, 20 * u)), ship.Called, aimName); if (Key(new Rect(bar.xMax - pad - kw, y, kw, row), "dice", "Другое имя")) { ship.Rename(() => Random.value * .9999f); Kept(); }
        }
    }
}
