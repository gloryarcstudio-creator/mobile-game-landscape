// Step U1216 (Core/Gristroom, Core/Millers): the great windmill cut open. The same plane as in the lighthouse goes through its tower, but only so far from its middle that the store beside it stays; the cap and the sails, which turn on
// their own, are cut as well. While one looks the cap turns so that the sails are seen behind the tower and the brake wheel from the side. All the wheels turn with the sails: Windmill.Spin.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed partial class SiteView
    {
        public static bool Grinds(Building b) => b != null && b.T == "windmill"; const float MILLOUT = .95f; const double BESIDE = .95, MILLMID = .72, MILLSEEN = 4.0; static readonly float[] MILLSIDES = { -35, -50, -20, -65, -5, -80 };      // which sides of the mill are free of its store
        static double TowerMid(Rooms.Plan p) => p.Stars ? SKYMID : p.Mill ? MILLMID : TOWERMID; public static double TowerFar(Building b) => Gazes(b) ? SKYSEEN : Grinds(b) ? MILLSEEN : EarthTool.TowerFar;
        static List<Sheet> Gristsheets(System.Func<string, System.Action<Sculpt>, Sheet> make, Rooms.Plan p) => new List<Sheet> { make("Mill floors", m => Herds.Gristfloors(m, p)), make("Mill things", m => Herds.Gristthings(m, p)), make("Mill walls", m => Herds.Gristwalls(m, p)), make("Upright shaft", Herds.Uprightshaft), make("Runner stone", Herds.Runnerstone), make("Shaft of the sails", Herds.Sailshaft), make("Cap from within", Herds.Capinside),
            make("Sack of flour", Herds.Mealsack), make("Sack of grain", Herds.Grainsack), make("Sack that fills", Herds.Fillsack), make("Grain in the hopper", Herds.Hoppergrain), make("Falling flour", Herds.Flourfall), make("Rope of the hoist", Herds.Hoistline), make("Hook of the hoist", Herds.Hoisthook), make("Sieve", Herds.Floursieve), make("Mill pick", Herds.Millpick) };

        // the cap and the sails of a mill that is cut open
        Material millcap;
        Material Capped(Building b) { if (open.Count == 0 || !(InsideOf(b) is Inside o) || !o.P.Mill) return mat; return millcap != null ? millcap : mat; }

        bool Milling(Inside o, float dt)
        {
            float tall = (float)Rooms.TALL; if (o.Open) o.Roof = Mathf.Max(tall, o.Roof - dt * FALLS * Mathf.Clamp((o.Roof - tall) * 4 + .15f, .15f, 1)); else o.Roof += dt * FALLS * 1.3f;
            var wind = View.Windmill; if (!o.Open && o.Roof >= o.Top) { if (wind != null) wind.Faces = double.NaN; if (millcap != null) Object.Destroy(millcap, .5f); millcap = null; return false; } if (millcap == null) millcap = new Material(mat) { name = "Cut cap of the mill" };
            float front = Mathf.Lerp((float)Rooms.MILLCUT, MILLOUT, Mathf.Clamp01((o.Roof - tall) / Mathf.Max(.1f, o.Top - tall))); foreach (var m in new[] { o.House, o.Painted, millcap }) if (m != null) { m.SetVector(CutAt, new Vector4(o.Mid.x, o.Mid.y, o.Mid.z, 5)); m.SetVector(CutWay, new Vector4(o.U.x, o.U.z, o.W.x, o.W.z)); m.SetVector(CutHalf, new Vector4(front, m == millcap ? 0 : (float)Rooms.MILLYARD, 0, 0)); m.SetVector(CutHigh, new Vector4((float)Rooms.MILLSTUB, 0, 0, 0)); }
            double ahead = System.Math.Atan2(o.W.x, -o.W.z), yaw = wind != null ? wind.Yaw : 0, spin = wind != null ? wind.Spin : 0; if (double.IsNaN(yaw)) yaw = 0;
            if (wind != null) { if (!o.Open) wind.Faces = double.NaN; else if (double.IsNaN(wind.Faces)) { double one = ahead + System.Math.PI - BESIDE, two = ahead + System.Math.PI + BESIDE; wind.Faces = System.Math.Abs(Stroll.Wrap(one - yaw)) < System.Math.Abs(Stroll.Wrap(two - yaw)) ? one : two; } }
            void Lay(Mesh m, Matrix4x4 at) => Draws.One(m, o.At * at, o.Things, 0, null, 0, null, ShadowCastingMode.On, true); Vector3 To(double[] q) => LandView.ToWorld(q[0], q[1], q[2]); Quaternion Up(double a) => Quaternion.AngleAxis((float)(a * Mathf.Rad2Deg % 360), Vector3.up);
            Lay(o.Floor, Matrix4x4.identity); Lay(o.In, Matrix4x4.identity); Lay(o.Side[0], Matrix4x4.identity); if (o.Props == null) return true;
            // the wheels: the lowest cog of the brake wheel goes the way of the wallower's nearest stave, and the pinion against the spur wheel
            double turn = -spin * Rooms.BRAKE / Rooms.STAVES; Lay(o.Props[0], Matrix4x4.Rotate(Up(turn))); Lay(o.Props[1], Matrix4x4.TRS(LandView.ToWorld(Rooms.STONES[0], 0, Rooms.STONES[1]), Up(-turn * Rooms.SPUR / Rooms.PINION), Vector3.one));
            var level = Quaternion.AngleAxis(-(float)(yaw * Mathf.Rad2Deg), Vector3.up); var axis = new Vector3(o.Mid.x, o.Mid.y - (float)Rooms.MILLFLOOR + (float)Core.Windmill.CAP_Y, o.Mid.z); var hub = axis + level * new Vector3(0, (float)Core.Windmill.SAIL_UP, -(float)Core.Windmill.SAIL_OUT);
            Draws.One(o.Props[2], Matrix4x4.TRS(hub, level * Quaternion.AngleAxis((float)(spin * Mathf.Rad2Deg), Vector3.forward), Vector3.one), o.Things, 0, null, 0, null, ShadowCastingMode.On, true); Draws.One(o.Props[3], Matrix4x4.TRS(axis, level, Vector3.one), millcap, 0, null, 0, null, ShadowCastingMode.On, true);
            // the sacks, the grain, the flour, the rope
            var life = View.AtHome != null && View.AtHome.P == o.P ? View.AtHome : null; var mill = life?.Mill; int full = mill != null ? mill.Full : 3, above = mill != null ? mill.Above : 1; double grain = mill != null ? mill.Grain : .7, meal = mill != null ? mill.Meal : .4, height = mill != null ? mill.Height : 0; bool grinds = mill != null ? mill.Grinds : true, hooked = mill != null && mill.Hooked; float t = Time.time;
            for (int k = 0; k < full; k++) Lay(o.Props[4], Matrix4x4.TRS(LandView.ToWorld(Rooms.FULLSACKS[k][0], .004, Rooms.FULLSACKS[k][1]), Up(k * 1.9), Vector3.one)); for (int k = 0; k < above; k++) Lay(o.Props[5], Matrix4x4.TRS(LandView.ToWorld(Rooms.GRAINSACKS[k][0], Rooms.MILLUP, Rooms.GRAINSACKS[k][1]), Up(k * 2.3), Vector3.one));
            double high = HouseLife.Sackhigh(meal), slack = 1.06 - .06 * meal; Lay(o.Props[6], Matrix4x4.TRS(LandView.ToWorld(Rooms.SPOUT[0], .024, Rooms.SPOUT[1]), Quaternion.identity, new Vector3((float)slack, (float)high, (float)slack))); if (grinds) { double top = .3020, low = .024 + .200 * high; Lay(o.Props[8], Matrix4x4.TRS(LandView.ToWorld(Rooms.SPOUT[0], top, Rooms.SPOUT[1]), Up(t * 5), new Vector3(1, (float)(top - low), 1))); }
            if (grain > .02) { double y = .235 + .130 * grain, wide = .026 + .064 * (y - .215) / .175 - .006; Lay(o.Props[7], Matrix4x4.TRS(LandView.ToWorld(Rooms.STONES[0], Rooms.MILLUP + y, Rooms.STONES[1]), Quaternion.identity, new Vector3((float)wide, .10f, (float)wide))); }
            var hook = HouseLife.Hookat(height); double roof = Rooms.MILLCAP - .0920; Lay(o.Props[9], Matrix4x4.TRS(LandView.ToWorld(hook[0], roof, hook[2]), Quaternion.identity, new Vector3(1, (float)(roof - hook[1]), 1))); Lay(o.Props[10], Matrix4x4.Translate(To(hook))); if (hooked) Lay(o.Props[5], Matrix4x4.TRS(LandView.ToWorld(hook[0], hook[1] - .182, hook[2]), Up(.3 * System.Math.Sin(t * 1.3)), Vector3.one));
            var sieve = life != null && life.List.Exists(q => q.Place == "sift") ? HouseLife.Sieveat(t) : new[] { Rooms.SIFTER[0] + .050, .176, Rooms.SIFTER[1] }; Lay(o.Props[11], Matrix4x4.Translate(To(sieve))); if (life != null && life.List.Exists(q => q.Place == "dress")) Lay(o.Props[12], Matrix4x4.TRS(To(HouseLife.Pickat(t)), Quaternion.LookRotation(new Vector3(Mathf.Cos(.9f - 1.0f * (float)HouseLife.Picking(t)), Mathf.Sin(.9f - 1.0f * (float)HouseLife.Picking(t)), 0), Vector3.up), Vector3.one));
            if (mill != null && mill.Pours) Lay(o.Props[5], Matrix4x4.TRS(LandView.ToWorld(Rooms.STONES[0] + .118, Rooms.MILLUP + .432, 0), Quaternion.AngleAxis(98, Vector3.forward), Vector3.one)); return true;
        }

        public static readonly string[] MILLNAMES = { "Колёса под крышей", "Жернова", "Мучной лоток" };
        public static string Milled(HouseLife home, int k) => k == 0 ? "Крылья вращают большое колесо, его зубья ведут шестерню на стоячем валу" : k == 1 ? home?.Mill != null && home.Mill.Pours ? "Зерно сыплется в ковш, а из ковша между жерновами" : "Верхний жёрнов делает шесть оборотов, пока крылья делают один" : home?.Mill != null && home.Mill.Meal >= 1 ? "Мешок полон, пора завязывать" : "Мука сыплется сверху прямо в мешок";
    }
}
