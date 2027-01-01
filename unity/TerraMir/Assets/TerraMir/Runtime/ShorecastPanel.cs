// Step U1233: fishing on the shore (Core/Shorecast), begun with «Порыбачить» on the card of the fishers' hut. The picture and the buttons are those of the fishing from the boat (Runtime/AnglingPanel).
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    sealed class Castview : Yardview
    {
        readonly LandView view; public Castview(LandView view, Building b) { this.view = view; At = b; Times = "TerraMir.Casts"; Hint = "Когда поплавок нырнёт, нажмите «Подсекай!» или коснитесь экрана"; Names = Goes = new string[0]; All = ""; Sides = new[] { 0.0 }; Tilts = new[] { .2 }; }
        public override double[] Seen(int k) => new double[] { 0, .3, 0 };
        public override float Wide(int k, bool upright) => 1;
        public override string Says(int k) => view.Shorecast.Tells();
        public override string Name(int k) => view.Shorecast.Headline();
        public override IEnumerable<Folk.Person> People(int k) { var c = view.Shorecast; if (k >= 0 && c.Angler != null) yield return c.Angler; else foreach (var f in c.Guests) yield return f; }
        public override void Watched(bool on) { if (!on) view.Shorecast.End(); }
    }

    public sealed partial class EarthTool
    {
        void CastOff(Building b)
        {
            var c = View.Shorecast; HushStroll(); if (c == null || !c.Begin(b)) { Toast(c != null && c.Can(b) ? "Сейчас все заняты. Загляните чуть позже" : "У этой хижины негде закинуть удочку", false, 3); return; } Played(Amusements.Do.Fish);
            walker = null; walkerKid = null; beast = null; Draws.Mate = null; var y = new Castview(View, b); yard = y; yardNext = 0; campLand = 0; sailFrom = Time.unscaledTime; sailLooks = 0; sailSight = null; BeginAngling(c); angLast = Angling.Bout.None; angNear = 1; c.Aimed(out angX, out angY, out angZ, out angWide); if (View.Peeks.Note(View.Peeks.Inside(b))) { PlayerPrefs.SetString(INSIDES, View.Peeks.Saved); PlayerPrefs.Save(); } View.Lantern?.With(null, null, null);
            sailYaw = angGoal = c.Watches(double.NaN); sailSeat = new Company { Perched = true, Aside = 0, Least = .9, Closes = true }; yardSeat = sailSeat; Rig.WalkWith(CastAlong, View.Open, sailSeat); Rig.Sudden(); if (Rig.Walk != null) Rig.Walk.Turn(Stroll.Wrap(sailYaw - Rig.Walk.Yaw), .24 - Rig.Walk.Pitch);
            int n = PlayerPrefs.GetInt(y.Times, 0); if (n < 3) { PlayerPrefs.SetInt(y.Times, n + 1); Toast(y.Hint, false, 5); }
        }
        void CastAlong(double[] p)
        {
            var c = View.Shorecast; if (c == null || !c.On) return; float dt = Mathf.Min(Time.deltaTime, .1f); Anglers(c, angX, angY, angZ, angWide, dt, out double x, out double y, out double z, out double wide); sailSeat.Set(x, y, z, wide, LandShape.WATER - 1, c.Facing, 0, dt); p[0] = sailSeat.X; p[1] = sailSeat.Y; p[2] = sailSeat.Z; p[3] = 0; if (Rig.Walk == null) return; if (Rig.Pressed) sailLooks = 5; else sailLooks -= dt; c.Eye = Rig.Walk.Yaw; Watching(c, dt);
        }
        void DrawCasting(float u, float left, float right, float top, float bottom)
        {
            var c = View.Shorecast; bool lays = Event.current.type == EventType.Layout; if (c == null || !c.On || c.Fishing == Angling.Bout.None) { if (lays) EndYard(); return; } float now = Time.unscaledTime - sailFrom; if (now < UNVEILS && Event.current.type == EventType.Repaint) { var was = GUI.color; Veil(1 - now / UNVEILS); GUI.color = was; }
            if (Key(new Rect(left, top, 128 * u, 38 * u), "home", "Закончить")) { EndYard(); return; } AngleKeys(c, u, left, right, bottom, 178 * u, 44 * u, lays);
        }
    }
}
