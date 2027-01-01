// Step U1196 (Core/Breadroom, Core/Bakers): what moves in the bakery that is looked into: the loaves on the board, on the peel, in the oven, on the shelves and in somebody's hands, the dough that is kneaded, the fire.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed partial class SiteView
    {
        // the workshops that are looked into: two at work, a customer, children
        public static bool Crafts(Building b) => b.T == "bakery" || b.T == "weaver" || b.T == "carpenter" || b.T == "stable" || b.T == "tools" || b.T == "sawmill" || b.T == "store" || b.T == "portbank";
        const int BOARDED = Herds.LOAVESHAPES * Herds.BAKES, PEELED = BOARDED + 1, DOUGHED = BOARDED + 2, BUNNED = BOARDED + 3;
        static void Breadforms(System.Func<string, System.Action<Sculpt>, Sheet> make, List<Sheet> made)
        {
            for (int s = 0; s < Herds.LOAVESHAPES; s++) for (int b = 0; b < Herds.BAKES; b++) { int shape = s, baked = b; made.Add(make("Loaf", m => Herds.Breadloaf(m, shape, baked))); }
            made.Add(make("Board of the baker", Herds.Breadboard)); made.Add(make("Peel", Herds.Bakepeel)); made.Add(make("Dough", Herds.Breaddough)); made.Add(make("Bun", Herds.Warmbun));
        }
        // Core's directions in Unity: the depth is turned round
        static Vector3 Flip(double[] v) => new Vector3((float)v[0], (float)v[1], -(float)v[2]);
        void Breads(Inside o)
        {
            var c = View.AtHome != null && View.AtHome.P == o.P ? View.AtHome.Bakes : null; if (o.Props == null) return; void Lay(int prop, Matrix4x4 at) => Draws.One(o.Props[prop], o.At * at, o.Things, 0, null, 0, null, ShadowCastingMode.On, true);
            if (Draws.Flames != null) { var f = Rooms.Ovenpoint(-.030, Rooms.HEARTHAT + .010, -.060); Draws.Flames.Burn(o.At.MultiplyPoint3x4(LandView.ToWorld(f[0], f[1], f[2])), .080f, .070f); } if (c == null) return;
            foreach (var b in c.Loaves) Lay(b.Shape * Herds.BAKES + b.Look, Matrix4x4.TRS(LandView.ToWorld(b.U, b.Y, b.W), Quaternion.AngleAxis(-(float)b.Rot * Mathf.Rad2Deg, Vector3.up), Vector3.one));
            Lay(BOARDED, Matrix4x4.TRS(LandView.ToWorld(c.BoardU, c.BoardY, c.BoardW), Quaternion.AngleAxis(-(float)c.BoardRot * Mathf.Rad2Deg, Vector3.up), Vector3.one));
            Lay(PEELED, Matrix4x4.TRS(Flip(c.Blade), Quaternion.LookRotation(-Flip(c.Along), Flip(c.Face)), Vector3.one));
            if (View.Bakehour != null && View.Bakehour.On && View.Bakehour.At == o.B) { Ownbake(o, View.Bakehour, o.Props[DOUGHED]); return; }      // step U1242
            float press = Mathf.Sin((float)c.Kneaded * 5.2f), size = c.Now == HouseLife.Batch.Shape ? Mathf.Lerp(.78f, 1, Mathf.Clamp01((float)c.T / 2)) : 1; Lay(DOUGHED, Matrix4x4.TRS(LandView.ToWorld(Rooms.DOUGHAT[0], Rooms.KNEADTOP, Rooms.DOUGHAT[1]), Quaternion.AngleAxis((float)c.Kneaded * 14, Vector3.up), new Vector3(size * (1 + .07f * press), size * (1 - .15f * press), size * (1 + .07f * press))));
        }
        // the bun in the hands of the child on the stool; at: the child's own frame, drop: how far it sits lower than it stands
        public void Bun(Building b, Matrix4x4 at, double drop, Grips.At hand) { var o = InsideOf(b); if (o?.Props == null || o.Props.Length <= BUNNED) return; Draws.One(o.Props[BUNNED], at * Matrix4x4.TRS(LandView.ToWorld(0, hand.Y - drop - .010, hand.Z + .006), Quaternion.identity, Vector3.one * 1.35f), o.Things, 0, null, 0, null, ShadowCastingMode.On, true); }
    }
}
