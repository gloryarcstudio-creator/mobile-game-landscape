// Step U1197 (Core/Loomroom, Core/Loomfolk): what moves in the weaver's house that is looked into: the rows of the runner on the loom, its beater and shuttle, the rolls and the balls, the wheel with its bobbin, the swift with its skein, the threads.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed partial class SiteView
    {
        static readonly int DYES = Herds.RUGS.Length; static int ROLLED1 => DYES * 3; static int CLEWED => ROLLED1 + DYES; static int SKEINED => CLEWED + DYES; static int SWUNG => SKEINED + DYES;
        static void Loomforms(System.Func<string, System.Action<Sculpt>, Sheet> make, List<Sheet> made)
        {
            for (int r = 0; r < DYES; r++) for (int d = 0; d < 3; d++) { int rug = r, dye = d; made.Add(make("Row of a runner", m => Herds.Rugrow(m, rug, dye))); } for (int r = 0; r < DYES; r++) { int rug = r; made.Add(make("Runner rolled up", m => Herds.Rugroll(m, rug))); } for (int r = 0; r < DYES; r++) { int dye = r; made.Add(make("Ball of yarn", m => Herds.Woolclew(m, dye))); } for (int r = 0; r < DYES; r++) { int dye = r; made.Add(make("Skein", m => Herds.Skeinring(m, dye))); }
            made.Add(make("Beater", Herds.Loomswing)); made.Add(make("Shuttle", Herds.Loomboat)); made.Add(make("Spinning wheel", Herds.Wheelspin)); made.Add(make("Yarn on the bobbin", Herds.Wheelyarn)); made.Add(make("Thread", Herds.Yarnline)); made.Add(make("Swift", Herds.Swifttop));
        }
        void Looms(Inside o)
        {
            var c = View.AtHome != null && View.AtHome.P == o.P ? View.AtHome.Web : null; if (o.Props == null || c == null) return; void Lay(int prop, Matrix4x4 at) => Draws.One(o.Props[prop], o.At * at, o.Things, 0, null, 0, null, ShadowCastingMode.On, true);
            Quaternion Turned(double yaw) => Quaternion.AngleAxis(-(float)yaw * Mathf.Rad2Deg, Vector3.up); Vector3 P(double[] v) => LandView.ToWorld(v[0], v[1], v[2]);
            void Thread(Vector3 a, Vector3 b) { float l = (b - a).magnitude; if (l > .004f) Lay(SWUNG + 4, Matrix4x4.TRS((a + b) / 2, Quaternion.LookRotation(b - a), new Vector3(.75f, .75f, l))); }
            // the loom
            var loom = Turned(Rooms.LOOMTURN); float s = (float)Rooms.LOOMSIZE; double roll = c.Rolled, edge = c.Fell; Matrix4x4 On(double x, double y, double z, Quaternion q, Vector3 k) => Matrix4x4.TRS(P(Rooms.Loomspot(x, y, z)), loom * q, k * s);
            for (int k = 0; k < Herds.WEFT.Length; k++)
            {
                float whole = Mathf.Clamp01((float)(c.Rows - k)); if (whole < .02f) break; double z = .12 - (k + whole / 2) * .019; z += (Weaving.ROLLED - z) * roll; float deep = whole * (float)(1 - roll * .96); if (deep < .03f) continue; Lay(c.Dye * 3 + Herds.WEFT[k], On(0, Weaving.LoomY(z) + .006, z, Quaternion.AngleAxis(-.284f * Mathf.Rad2Deg, Vector3.right), new Vector3(1, 1, deep)));
            }
            if (roll > .03) { float fat = Mathf.Sqrt((float)roll); Lay(ROLLED1 + c.Dye, Matrix4x4.TRS(P(Rooms.Loomspot(0, Weaving.LoomY(Weaving.ROLLED) + .010 + .026 * fat, Weaving.ROLLED)), Quaternion.AngleAxis((float)roll * 640, Vector3.forward), new Vector3(s * fat, s * fat, s))); }
            Lay(SWUNG, On(0, Weaving.LoomY(c.BeaterZ), c.BeaterZ, Quaternion.identity, Vector3.one)); double shed = edge - .040, side = c.Boat * .215; Lay(SWUNG + 1, On(side, Weaving.LoomY(shed) + .010, shed, Quaternion.AngleAxis(-.284f * Mathf.Rad2Deg, Vector3.right), Vector3.one));
            if (c.Now == HouseLife.Webs.Weave && c.T > 0) Thread(P(Rooms.Loomspot(-c.Side * .200, Weaving.LoomY(edge) + .008, edge)), P(Rooms.Loomspot(side, Weaving.LoomY(shed) + .016, shed)));
            // the rolls and the balls
            foreach (var r in c.Rugs) Lay(ROLLED1 + r.Dye, Matrix4x4.TRS(LandView.ToWorld(r.U, r.Y, r.W), Turned(r.Rot), Vector3.one * s)); foreach (var b in c.Balls) if (b.Size > .02) Lay(CLEWED + b.Dye, Matrix4x4.TRS(LandView.ToWorld(b.U, b.Y, b.W), Turned(b.Rot), Vector3.one * (float)b.Size));
            Lay(CLEWED + 3, Matrix4x4.TRS(LandView.ToWorld(c.ToyU, Rooms.CLEWR + .002, c.ToyW), Quaternion.AngleAxis((float)c.ToyTurn * Mathf.Rad2Deg, Vector3.forward) * Quaternion.Euler(20, 0, 0), Vector3.one)); if (c.Plays) Thread(LandView.ToWorld(c.ToyU, .003, c.ToyW), LandView.ToWorld(Rooms.ROLLFROM[0] + .040, .004, Rooms.ROLLFROM[1] + .010));
            // the wheel, its axle across; the yarn on the bobbin; the thread from the wool over the hand to the bobbin
            var wheel = Turned(Rooms.WHEELTURN); float w = (float)Rooms.WHEELSIZE; Lay(SWUNG + 2, Matrix4x4.TRS(P(Rooms.Wheelspot(Herds.WHEEL_X, Herds.WHEEL_Y, Herds.WHEEL_Z)), wheel * Quaternion.AngleAxis(-(float)c.Spun * Mathf.Rad2Deg, Vector3.right), Vector3.one * w));
            float full = .52f + .48f * (float)c.Bobbin; Lay(SWUNG + 3, Matrix4x4.TRS(P(Rooms.Wheelspot(Herds.BOBBIN_X, Herds.BOBBIN_Y, Herds.BOBBIN_Z)), wheel * Quaternion.AngleAxis(-(float)c.Spun * 3 * Mathf.Rad2Deg, Vector3.right), new Vector3(w, w * full, w * full))); if (c.Spins) { var hand = P(c.Hand); Thread(P(Rooms.Wheelspot(Herds.WOOL_X, Herds.WOOL_Y, Herds.WOOL_Z)), hand); Thread(hand, P(Rooms.Wheelspot(Herds.BOBBIN_X, Herds.BOBBIN_Y + .012, Herds.BOBBIN_Z))); }
            // the swift
            var pole = LandView.ToWorld(Rooms.SWIFTAT[0], Rooms.SWIFTY, Rooms.SWIFTAT[1]); var round = Quaternion.AngleAxis((float)c.Swung * Mathf.Rad2Deg, Vector3.up); Lay(SWUNG + 5, Matrix4x4.TRS(pole, round, Vector3.one)); if (c.Skein > .03) Lay(SKEINED + c.SkeinDye, Matrix4x4.TRS(pole, round, new Vector3(1, .35f + .85f * (float)c.Skein, 1)));
            if (c.Held != null) { var at = LandView.ToWorld(c.Held.U, c.Held.Y, c.Held.W); Lay(CLEWED + c.Held.Dye, Matrix4x4.TRS(at, Turned(c.Held.Rot) * Quaternion.Euler(0, 0, 40), Vector3.one * (float)c.Held.Size)); var from = pole + new Vector3(0, 0, -(float)Rooms.SWIFTR * .98f); if (c.Winds) Thread(from, at); }
        }
    }
}
