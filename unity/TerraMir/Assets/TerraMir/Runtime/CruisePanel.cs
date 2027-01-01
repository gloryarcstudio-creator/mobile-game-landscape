// Step U1231: the trip under sail (Core/Cruise), begun with «Прокатиться» on the card of the boat station. The camera goes along behind the boat; when somebody tells of a place it swings round until that stands behind the
// boat. A finger turns it as in every walk, then it leaves the player the view for a while. Below stands who is aboard and what they tell; the boat can be stopped. The picture opens and closes under a veil.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    sealed class Cruiseview : Yardview
    {
        public int Met = -1;      // an entry of the notebook that is met on the way, −1: nobody
        readonly LandView view; public Cruiseview(LandView view, Building b) { this.view = view; At = b; Times = "TerraMir.Cruised"; Hint = "Проведите пальцем, чтобы осмотреться. Лодку можно остановить"; Names = Goes = new string[0]; All = ""; Sides = new[] { 0.0 }; Tilts = new[] { .2 }; }
        public override double[] Seen(int k) => new double[] { 0, .5, 0 };
        public override float Wide(int k, bool upright) => 1.7f;
        public override string Says(int k) { var c = view.Cruise; return c.Fishing != Angling.Bout.None ? c.Tells() : c.Now != null ? c.Now.Says : Met >= 0 ? SightTouch.Brief(view.Notebook.List[Met].h) : c.Over ? "Прогулка закончилась, лодка у станции" : c.Waits ? "Пропускаем другую лодку" : c.Halts ? "Лодка покачивается на волнах" : c.Guests.Count == 0 ? "Лодочник везёт вас вдоль берегов" : view.Folk.People.Count > 0 && c.Guests.Count == 1 ? "С вами плывёт " + Folk.Name(view.Folk.People.IndexOf(c.Guests[0])) : "С вами плывут " + Listed(); }
        string Listed() { var all = new List<string>(); foreach (var f in view.Cruise.Guests) all.Add(Folk.Name(view.Folk.People.IndexOf(f))); return string.Join(", ", all.GetRange(0, all.Count - 1)) + " и " + all[all.Count - 1]; }
        public override string Name(int k) { var c = view.Cruise; return c.Fishing != Angling.Bout.None ? c.Headline() : c.Now != null ? c.Now.Name : Met >= 0 ? view.Notebook.List[Met].n : "Прогулка под парусом"; }
        public override IEnumerable<Folk.Person> People(int k) { var c = view.Cruise; if (k >= 0 && c.Angler != null) yield return c.Angler; else if (c.Teller != null) yield return c.Teller; else foreach (var f in c.Guests) yield return f; }
        public override void Watched(bool on) { if (on) return; view.Cruise.End(); view.Touch?.Close(); NotebookView.Afar = false; }
    }

    public sealed partial class EarthTool
    {
        const float UNVEILS = 1.1f; float sailFrom, sailLooks, sailNext; double sailYaw; Company sailSeat; Cruise.Sight sailSight; float sailAsks, sailMeets, sailFinds; double sailGoal = double.NaN; Cruise.Sight sailOf; readonly HashSet<int> sailHad = new HashSet<int>();

        void SetOff(Building b)
        {
            var c = View.Cruise; HushStroll(); if (c == null || !c.Begin(b)) { Toast("Отсюда лодке не выйти в море", false, 3); return; } Played(Amusements.Do.Sail);
            walker = null; walkerKid = null; beast = null; Draws.Mate = null; var y = new Cruiseview(View, b); yard = y; yardNext = 0; campLand = 0; sailFrom = Time.unscaledTime; sailLooks = 0; sailNext = 0; sailSight = null; sailAsks = 3; sailHad.Clear(); BeginAngling(c); if (View.Peeks.Note(View.Peeks.Inside(b))) { PlayerPrefs.SetString(INSIDES, View.Peeks.Saved); PlayerPrefs.Save(); } View.Lantern?.With(null, null, null);
            sailYaw = sailGoal = c.From(c.Yaw + System.Math.PI - .42, 1.4, double.NaN); sailFinds = 0; sailSeat = new Company { Perched = true, Aside = 0, Least = .9, Closes = true }; yardSeat = sailSeat; Rig.WalkWith(SailAlong, View.Open, sailSeat); Rig.Sudden(); if (Rig.Walk != null) Rig.Walk.Turn(Stroll.Wrap(sailYaw - Rig.Walk.Yaw), .17 - Rig.Walk.Pitch);
            int n = PlayerPrefs.GetInt(y.Times, 0); if (n < 2) { PlayerPrefs.SetInt(y.Times, n + 1); Toast(y.Hint, false, 5); }
        }
        // each frame: where the boat is, and from which side one looks at it
        void SailAlong(double[] p)
        {
            var c = View.Cruise; if (c == null || !c.On) return; float dt = Mathf.Min(Time.deltaTime, .1f); Anglers(c, c.Bx, LandShape.WATER + .46, c.Bz, 1.62, dt, out double ax, out double ay, out double az, out double wide); sailSeat.Set(ax, ay, az, wide, LandShape.WATER - 1, c.Yaw + System.Math.PI, 0, dt); p[0] = sailSeat.X; p[1] = sailSeat.Y; p[2] = sailSeat.Z; p[3] = sailSeat.Turn; if (Rig.Walk == null) return;
            NotebookView.Afar = true; if (Rig.Pressed) sailLooks = 5; else sailLooks -= dt; c.Eye = Rig.Walk.Yaw; if (c.Fishing != Angling.Bout.None) { Watching(c, dt); return; } if (c.Now != sailSight) { sailSight = c.Now; if (sailSight != null) { SoundView.Now?.Sounds.Tap(); sailLooks = Mathf.Min(sailLooks, 1); } } if (sailLooks > 0) { sailYaw = Rig.Walk.Yaw; Meets(dt); return; }
            var met = Meets(dt);
            // behind the boat, a little on the side of the open sea; a sight stands beside the sail
            double goal = c.Yaw + System.Math.PI - .42, tilt = .17; if (sailSight != null) { double a = c.Bearing(sailSight); goal = a + System.Math.PI + (Stroll.Wrap(a - c.Yaw) > 0 ? -.24 : .24); tilt = .13; }
            else if (met != null) { double a = System.Math.Atan2(met.X - c.Bx, met.Z - c.Bz); goal = a + System.Math.PI + (Stroll.Wrap(a - c.Yaw) > 0 ? -.2 : .2); tilt = met.Y > LandShape.WATER + 1.2 ? .06 : .20; }
            if ((sailFinds -= dt) <= 0 || sailSight != sailOf) { sailFinds = .35f; sailOf = sailSight; sailGoal = c.From(goal, sailSight != null || met != null ? .53 : 1.4, sailGoal); }
            double turn = Stroll.Wrap(sailGoal - sailYaw), k = 1 - System.Math.Exp(-1.1 * dt), most = .75 * dt; sailYaw = Stroll.Wrap(sailYaw + System.Math.Max(-most, System.Math.Min(most, turn * k))); Rig.Walk.Turn(Stroll.Wrap(sailYaw - Rig.Walk.Yaw), (tilt - Rig.Walk.Pitch) * k);
        }

        // dolphins, pelicans, a raft: whoever is near the boat while nobody tells of a place; each of them once on a trip
        SightTouch Meets(float dt)
        {
            var c = View.Cruise; var t = View.Touch; if (t == null || !(yard is Cruiseview y)) return null;
            if (y.Met >= 0) { if (t.K == y.Met && !t.Lost && (sailMeets -= dt) > 0 && c.Now == null && TerraMath.JsHypot(t.X - c.Bx, t.Z - c.Bz) < 11) return t; y.Met = -1; yardNext = 0; if (t.K >= 0) t.Close(); sailAsks = 4; return null; }
            if (c.Idle && (sailAsks -= dt) <= 0) { sailAsks = 1.6f; t.Answer = SailMet; t.Another(k => !sailHad.Contains(k) && Cruise.LIFE.Contains(View.Notebook.List[k].k)); } return null;
        }
        void SailMet(bool found)
        {
            var c = View.Cruise; var t = View.Touch; if (!found || t == null || !(yard is Cruiseview y)) return; if (!c.Idle || TerraMath.JsHypot(t.X - c.Bx, t.Z - c.Bz) > 8.5) { t.Close(); return; } y.Met = t.K; sailHad.Add(t.K); sailMeets = 6; yardNext = 0;
            bool fresh = View.Notebook.When[t.K] < 0; View.Notebook.Mark(t.K, false); if (fresh) SoundView.Now?.Sounds.Found(); else SoundView.Now?.Sounds.Tap();
        }

        void DrawCruise(float u, float left, float right, float top, float bottom)
        {
            var c = View.Cruise; bool lays = Event.current.type == EventType.Layout; if (c == null || !c.On) { if (lays) EndYard(); return; } float now = Time.unscaledTime - sailFrom; if (now < UNVEILS && Event.current.type == EventType.Repaint) { var was = GUI.color; Veil(1 - now / UNVEILS); GUI.color = was; }
            if (c.Over) { if (sailNext == 0) sailNext = Time.unscaledTime + 3.5f; else if (lays && Time.unscaledTime > sailNext) { EndYard(); return; } } if (Key(new Rect(left, top, 128 * u, 38 * u), "home", "Закончить")) { EndYard(); return; }
            float s = 44 * u, w = 178 * u; if (c.Fishing != Angling.Bout.None) { AngleKeys(c, u, left, right, bottom, w, s, lays); return; } if (!c.Over && Key(new Rect(right - w, bottom - s, w, s), c.Halts ? "next" : "pause", c.Halts ? "Плыть дальше" : "Остановиться")) { c.Halts = !c.Halts; yardNext = 0; SoundView.Now?.Sounds.Tap(); } if (Key(new Rect(right - w - 8 * u - s, bottom - s, s, s), "shutter", "", false, true, false, "Снимок")) { OpenSnap(); return; } if (CastKeys(c, u, left, right, bottom, w, s)) return; if (sailSight != c.Now) yardNext = 0;
            YardWords(u, left, right - w - 24 * u - s, bottom, lays, yard.Name(-1), 0);
        }
    }
}
