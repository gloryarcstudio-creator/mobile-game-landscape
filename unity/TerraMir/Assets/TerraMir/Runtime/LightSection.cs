// Step U1195 (Core/Lightroom, Core/Keepers): the lighthouse cut open. A plane comes through the tower from its front (Shaders/Cutaway, 5) and stops before its middle; behind it stand the two rooms, the stair and the lens, which turns.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed partial class SiteView
    {
        public static bool High(Building b) => b != null && b.T == Rooms.BEACON || Grinds(b) || Gazes(b); const float OUTSIDE = .66f; static readonly float[] SIDES = { 0, 15, -15, 30, -30, 45, -45, 60, -60 }; static readonly Vector3[] SEEN = { new Vector3(0, .12f, 0), new Vector3(0, .50f, 0), new Vector3(0, 1.05f, 0), new Vector3(0, 1.70f, 0), new Vector3(.30f, .20f, 0), new Vector3(-.30f, .20f, 0) };
        public const double TOWERMID = .52, TOWERPITCH = .24;      // what the camera looks at, over the floor of the lower room, and from how high
        // the front of the cut looks where the tower is best seen from: not far from its door, where neither a tree nor a house stands before it, rather towards the camera
        Rooms.Plan Faced(Building b)
        {
            if (InsideOf(b) is Inside there) return there.P; if (Gazes(b)) return Rooms.Starry(); var at = Stand(b, out var way); var foot = Matrix4x4.TRS(at, way, Vector3.one); var open = Round(b); var mid = foot.MultiplyPoint3x4(new Vector3(0, .2f, 0)); bool grinds = Grinds(b); double far = TowerFar(b), best = 0, least = 1e9, from = Camera.main != null ? System.Math.Atan2(Camera.main.transform.position.x - mid.x, -(Camera.main.transform.position.z - mid.z)) : 0;
            foreach (float side in grinds ? MILLSIDES : SIDES)
            {
                var d = foot.MultiplyVector(Quaternion.Euler(0, -side, 0) * Vector3.back); double ex = mid.x + d.x * far * System.Math.Cos(TOWERPITCH), ey = mid.y + (grinds ? MILLMID : TOWERMID) + far * System.Math.Sin(TOWERPITCH), ez = -(mid.z + d.z * far * System.Math.Cos(TOWERPITCH)), cost = .004 * Mathf.Abs(side) + .12 * System.Math.Abs(Stroll.Wrap(System.Math.Atan2(d.x, -d.z) - from));
                foreach (var s in SEEN) { double dx = mid.x + s.x * -d.z - ex, dy = mid.y + s.y - ey, dz = -(mid.z + s.x * d.x) - ez, l = System.Math.Sqrt(dx * dx + dy * dy + dz * dz); if (open(ex, ey, ez, dx / l, dy / l, dz / l, l) < l - .01) cost += .5; } if (cost < least) { least = cost; best = side; }
            }
            return grinds ? Rooms.Grist(best * Mathf.Deg2Rad) : Rooms.Tower(best * Mathf.Deg2Rad);
        }
        static List<Sheet> Lighthouse(System.Func<string, System.Action<Sculpt>, Sheet> make, Rooms.Plan p) => new List<Sheet> { make("Tower floors", m => Herds.Lightfloors(m, p)), make("Tower things", m => Herds.Lightthings(m, p)), make("Tower walls", m => Herds.Lightwalls(m, p)), make("Lens", Herds.Lightlens), make("Crank", Herds.Lightcrank), make("Weight", Herds.Lightweight), make("Weight's rope", Herds.Lightline), make("Rope in the hands", Herds.Lightplait) };

        // the plane comes in, or goes out again; false: the tower is whole
        bool Sections(Inside o, float dt)
        {
            if (o.P.Mill) return Milling(o, dt); if (o.P.Stars) return Starlit(o, dt); float tall = (float)Rooms.TALL; if (o.Open) o.Roof = Mathf.Max(tall, o.Roof - dt * FALLS * Mathf.Clamp((o.Roof - tall) * 4 + .15f, .15f, 1)); else { o.Roof += dt * FALLS * 1.3f; if (o.Roof >= o.Top) return false; }
            float front = Mathf.Lerp((float)Rooms.LIGHTCUT, OUTSIDE, Mathf.Clamp01((o.Roof - tall) / Mathf.Max(.1f, o.Top - tall))); foreach (var m in new[] { o.House, o.Painted }) if (m != null) { m.SetVector(CutAt, new Vector4(o.Mid.x, o.Mid.y, o.Mid.z, 5)); m.SetVector(CutWay, new Vector4(o.U.x, o.U.z, o.W.x, o.W.z)); m.SetVector(CutHalf, new Vector4(front, 0, 0, 0)); m.SetVector(CutHigh, new Vector4((float)Rooms.LIGHTSTUB, 0, 0, 0)); }
            void Lay(Mesh m, Matrix4x4 at) => Draws.One(m, o.At * at, o.Things, 0, null, 0, null, ShadowCastingMode.On, true); Lay(o.Floor, Matrix4x4.identity); Lay(o.In, Matrix4x4.identity); Lay(o.Side[0], Matrix4x4.identity); if (o.Props == null) return true;
            var works = View.AtHome != null && View.AtHome.P == o.P ? View.AtHome.Works : null; double turned = works != null ? works.Turned : 0, crank = works != null ? works.Crank : 0, wound = works != null ? works.Wound : .5; double[] c = Rooms.CRANK, w = Rooms.WEIGHT; double low = w[1] + Rooms.HOISTS * wound;
            Lay(o.Props[0], Matrix4x4.TRS(LandView.ToWorld(0, Rooms.LIGHTTOP + .003, 0), Quaternion.AngleAxis(-(float)(turned * Mathf.Rad2Deg % 360), Vector3.up), Vector3.one)); Lay(o.Props[1], Matrix4x4.TRS(LandView.ToWorld(c[0], c[1], c[2]), Quaternion.AngleAxis(-(float)(crank * Mathf.Rad2Deg % 360), Vector3.right), Vector3.one));
            Lay(o.Props[2], Matrix4x4.Translate(LandView.ToWorld(w[0], low, w[2]))); Lay(o.Props[3], Matrix4x4.TRS(LandView.ToWorld(w[0], low + .115, w[2]), Quaternion.identity, new Vector3(1, (float)(c[1] - .02 - low - .115), 1))); if (works != null && View.AtHome.List.Exists(q => q.Place == "rope")) Lay(o.Props[4], Matrix4x4.identity); return true;
        }
    }
}
