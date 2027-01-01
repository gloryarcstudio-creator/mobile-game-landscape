// Step U1242 (Core/Ownbread, Core/Bakehour): the player's own loaf in the bakery that is looked into: the dough under the finger, the loaf with its ornaments, in the oven turning brown. What lies on it for good is one mesh, shaped beside
// the game (Hands) after every change; what is still under the finger, or not in that mesh yet, is drawn piece by piece.
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed partial class SiteView
    {
        static readonly double[] OBSTOPS = { 0, .35, .72, 1.0, 1.4 }; Mesh[] obBits; Mesh obCloth, obLoaf; Hands.Job obKit, obJob; Sheet[] obMade; Sheet obNext; int obKey = -1, obNextKey, obKnown, obNextKnown; Ownbread.Base obKind, obNextKind; Color[][] obTones, obNextTones; Color[] obNow; float obShown = -1; bool obThere;

        bool Ownkit()
        {
            if (obBits != null) return true; if (obKit == null) { obKit = Hands.Begin("ornaments of dough", () => { var all = new Sheet[Ownbread.BITS + 1]; for (int k = 0; k < Ownbread.BITS; k++) { int what = k; all[k] = Forged("Ornament of dough", m => Herds.Obbit(m, what, 0)); } all[Ownbread.BITS] = Forged("Cloth under the loaf", Herds.Obcloth); obMade = all; }); }
            if (Forge.Beside && !obKit.Done) return false; Hands.Need(obKit); obKit = null; if (obMade == null) return false; obBits = new Mesh[Ownbread.BITS]; for (int k = 0; k < obBits.Length; k++) obBits[k] = obMade[k].Build(); obCloth = obMade[Ownbread.BITS].Build(); obMade = null; return true;
        }
        // the loaf as it is now, or as it was a moment ago; false: there is none yet
        bool Ownform(Bakehour h)
        {
            if (obJob != null && (!Forge.Beside || obJob.Done)) { Hands.Need(obJob); obJob = null; if (obNext != null) { if (obLoaf == null) obLoaf = new Mesh { name = "Own loaf" }; obNext.Into(obLoaf); obKey = obNextKey; obKnown = obNextKnown; obKind = obNextKind; obTones = obNextTones; obShown = -1; obThere = true; obNext = null; } }
            bool hot = h.St == Bakehour.Stage.Oven || h.St == Bakehour.Stage.Done; int key = h.Shape * 2 + (hot ? 1 : 0); if (obJob == null && obKey != key)
            {
                var copy = Ownbread.Read(h.Now.Saved); obNextKey = key; obNextKnown = copy.Rounds.Count; obNextKind = copy.Kind; obNextTones = null; obJob = Hands.Begin("a loaf", () =>
                {
                    obNext = Forged("Own loaf", m => Herds.Ownloaf(m, copy, 0)); if (!hot) return; var all = new Color[OBSTOPS.Length][]; for (int k = 0; k < all.Length; k++) all[k] = k == 0 ? obNext.colors : Forged("Own loaf", m => Herds.Ownloaf(m, copy, OBSTOPS[k])).colors; obNextTones = all;
                });
                if (!Forge.Beside) return Ownform(h);
            }
            return obThere && (obKind == h.Now.Kind || h.Since > .4);
        }
        void Browned(double baked)
        {
            if (obTones == null || Mathf.Abs((float)baked - obShown) < .006f) return; obShown = (float)baked; int k = 0; while (k < OBSTOPS.Length - 2 && baked > OBSTOPS[k + 1]) k++; float t = Mathf.Clamp01((float)((baked - OBSTOPS[k]) / (OBSTOPS[k + 1] - OBSTOPS[k]))); var a = obTones[k]; var b = obTones[k + 1]; if (a.Length != b.Length || a.Length != obLoaf.vertexCount) { obTones = null; return; }
            if (obNow == null || obNow.Length != a.Length) obNow = new Color[a.Length]; for (int q = 0; q < a.Length; q++) { var c = a[q]; var d = b[q]; c.r += (d.r - c.r) * t; c.g += (d.g - c.g) * t; c.b += (d.b - c.b) * t; obNow[q] = c; } obLoaf.colors = obNow;
        }
        // one of those that are done, for its picture
        public static Mesh Ownshape(Ownbread b) => Forged("Own loaf", m => Herds.Ownloaf(m, b, b.Baked)).Build();
        // its roof is off, and what is in it can be seen
        public bool Bared(Building b) { var o = InsideOf(b); return o != null && o.Floor != null && o.Roof <= (float)Rooms.TALL + .03f; }
        public void Unbake() { foreach (var m in new[] { obLoaf, obCloth }) if (m != null) Object.Destroy(m); if (obBits != null) foreach (var m in obBits) if (m != null) Object.Destroy(m); obLoaf = obCloth = null; obBits = null; obTones = obNextTones = null; obNow = null; obNext = null; obMade = null; if (obJob != null) Hands.Need(obJob); if (obKit != null) Hands.Need(obKit); obJob = obKit = null; obNext = null; obMade = null; obKey = -1; obKnown = 0; obShown = -1; obThere = false; }

        static readonly double[] obAt = new double[16];
        static Matrix4x4 Corewise(double[] s) { var m = Matrix4x4.identity; m.m00 = (float)s[0]; m.m10 = (float)s[1]; m.m20 = -(float)s[2]; m.m01 = (float)s[4]; m.m11 = (float)s[5]; m.m21 = -(float)s[6]; m.m02 = -(float)s[8]; m.m12 = -(float)s[9]; m.m22 = (float)s[10]; m.m03 = (float)s[12]; m.m13 = (float)s[13]; m.m23 = -(float)s[14]; return m; }
        // in the room's own frame; dough: the mesh of the lump
        void Ownbake(Inside o, Bakehour h, Mesh dough)
        {
            void Lay(Mesh m, Matrix4x4 at) => Draws.One(m, o.At * at, o.Things, 0, null, 0, null, ShadowCastingMode.On, true); var p = h.Place(); var at0 = Matrix4x4.Translate(LandView.ToWorld(p[0], p[1], p[2])); bool kit = Ownkit();
            bool form1 = kit && Ownform(h); if (h.St == Bakehour.Stage.Knead || !form1)
            {
                float press = (float)h.Press, soft = (float)h.Kneaded, way = (float)h.Way * Mathf.Rad2Deg; var turn = Quaternion.AngleAxis(-way, Vector3.up); Lay(dough, at0 * Matrix4x4.Rotate(turn) * Matrix4x4.Scale(new Vector3(1.26f - .05f * press, (.84f + .22f * soft) * (1 - .36f * press), 1.26f + .36f * press)) * Matrix4x4.Rotate(Quaternion.Inverse(turn)) * Matrix4x4.Rotate(Quaternion.AngleAxis((float)h.Turned * 22, Vector3.up))); return;
            }
            float up = 1, wide = 1; if (h.St == Bakehour.Stage.Deck) { float r = (float)h.Risen; wide = .84f + .16f * r; up = .46f + .46f * r; } else { float b = Mathf.Min(1, (float)h.Now.Baked); wide = 1 + .03f * b; up = .92f + .14f * b; Browned(h.Now.Baked); }
            var form = at0 * Matrix4x4.Scale(new Vector3(wide, up, wide)); if (h.St == Bakehour.Stage.Done && obCloth != null) { Lay(obCloth, at0); form = at0 * Matrix4x4.TRS(new Vector3(0, .0014f, 0), Quaternion.identity, new Vector3(wide, up, wide)); } Lay(obLoaf, form);
            void Ring(Ownbread.Round q) { for (int k = 0; k < q.N; k++) { h.Now.Stand(q, k, obAt); Lay(obBits[(int)q.What], form * Corewise(obAt)); } } for (int k = obKnown; k < h.Now.Rounds.Count; k++) Ring(h.Now.Rounds[k]); if (h.Held != null) Ring(h.Held);
            if (h.St == Bakehour.Stage.Done && h.Since < 14 && Draws.Puffs != null) for (int k = 0; k < 7; k++) { float t = Mathf.Repeat((float)h.Since * .42f + k / 7f, 1), fade = Mathf.Clamp01((14 - (float)h.Since) / 5); var s = o.At.MultiplyPoint3x4(LandView.ToWorld(p[0] + .050 * (Unrest(k, 71) - .5) + .010 * t * Mathf.Sin(k * 2.3f + (float)h.Since), p[1] + .036 + .15 * t, p[2] + .050 * (Unrest(k, 72) - .5))); Draws.Puffs.Soft(s.x, s.y, -s.z, .008f + .020f * t, t, new Color(.97f, .97f, .98f), .26f * fade * Mathf.Min(1, t * 6) * (1 - t), 7200 + k); }
        }
    }
}
