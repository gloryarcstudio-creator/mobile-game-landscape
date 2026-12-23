// Step U690: draws the residents and children of the U455 island as small people (Core/FigureShape), their arms and legs as Core/Figure holds them.
// FolkView and KidView each have one: Add for each person, then Draw.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class Figures
    {
        // one shape in many places, each with its colour
        sealed class Many
        {
            readonly Mesh mesh; readonly Material mat; readonly Matrix4x4[] at; readonly Vector4[] col; readonly MaterialPropertyBlock props = new MaterialPropertyBlock(); readonly ShadowCastingMode cast; int n;
            public Many(MeshData d, Material mat, int max, ShadowCastingMode cast) { mesh = FloraView.ToMesh(d, false); this.mat = mat; at = new Matrix4x4[max]; col = new Vector4[max]; this.cast = cast; }
            public void Add(in Matrix4x4 m, in Vector4 c) { if (n < at.Length) { at[n] = m; col[n++] = c; } }
            public void Draw() { if (n == 0) return; props.SetVectorArray(ColorId, col); Draws.Instanced(mesh, 0, mat, at, n, props, cast, true); n = 0; }
        }
        static readonly int ColorId = Shader.PropertyToID("_Color");
        readonly Many shirt, dress, leg, arm, hand, head; readonly Many[] hair = new Many[FigureShape.HAIRS];
        readonly List<Figure> all = new List<Figure>(); readonly List<Vector4[]> looks = new List<Vector4[]>(); readonly List<Figure.Look> kinds = new List<Figure.Look>(); readonly bool children;

        public Figures(int max, bool children)
        {
            this.children = children; var mat = new Material(Shader.Find("TerraMir/SmoothTint")) { enableInstancing = true }; const ShadowCastingMode ON = ShadowCastingMode.On, OFF = ShadowCastingMode.Off;
            shirt = new Many(FigureShape.Shirt(), mat, max, ON); dress = new Many(FigureShape.Dress(), mat, max, ON); leg = new Many(FigureShape.Leg(), mat, max * 2, ON); arm = new Many(FigureShape.Arm(), mat, max * 2, ON);
            hand = new Many(FigureShape.Hand(), mat, max * 2, OFF); head = new Many(FigureShape.Head(), mat, max, ON); for (int k = 0; k < hair.Length; k++) hair[k] = new Many(FigureShape.Hair(k), mat, max, OFF);
        }

        static Vector4 Lin(int h) => new Color(((h >> 16) & 255) / 255f, ((h >> 8) & 255) / 255f, (h & 255) / 255f).linear;

        // the k-th person's limbs
        public Figure this[int k]
        {
            get { while (all.Count <= k) { var o = Figure.Of(all.Count, children); all.Add(new Figure()); kinds.Add(o); looks.Add(new[] { Lin(o.Skin), Lin(o.HairCol), Lin(o.Legs) }); } return all[k]; }
        }

        // body, top: where the page draws the body and the head
        public void Add(int k, Matrix4x4 body, Matrix4x4 top, int colour)
        {
            var f = this[k]; var o = kinds[k]; var c = looks[k]; var cloth = Lin(colour);
            if (f.Drop > .0005) { var down = Matrix4x4.Translate(new Vector3(0, -(float)f.Drop, 0)); body *= down; top *= down; }
            (o.Dress ? dress : shirt).Add(body, cloth); head.Add(top, c[0]); hair[o.Hair].Add(top, c[1]);
            for (int q = -1; q <= 1; q += 2)
            {
                leg.Add(body * At(q * FigureShape.HIP_X, FigureShape.HIP_Y + f.Hip, q < 0 ? f.LegL : f.LegR, 0), c[2]);
                var a = body * At(q * FigureShape.ARM_X, FigureShape.ARM_Y, q < 0 ? f.ArmL : f.ArmR, q * f.Out + (q > 0 ? f.Swing : 0)); arm.Add(a, cloth); hand.Add(a, c[0]);
            }
        }
        // a limb hanging from a point of the body, swung forward and out to the side (z is mirrored, see LandView.ToWorld)
        static Matrix4x4 At(double x, double y, double forward, double side)
        {
            float cf = Mathf.Cos((float)forward), sf = Mathf.Sin((float)forward), cs = Mathf.Cos((float)side), ss = Mathf.Sin((float)side); var m = Matrix4x4.identity;
            m.m00 = cs; m.m01 = -ss; m.m10 = cf * ss; m.m11 = cf * cs; m.m12 = -sf; m.m20 = sf * ss; m.m21 = sf * cs; m.m22 = cf; m.m03 = (float)x; m.m13 = (float)y; return m;
        }

        public void Draw() { shirt.Draw(); dress.Draw(); leg.Draw(); arm.Draw(); hand.Draw(); head.Draw(); foreach (var h in hair) h.Draw(); }
    }
}
