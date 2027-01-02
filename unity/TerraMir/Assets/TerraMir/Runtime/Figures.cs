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
            static readonly Dictionary<string, Mesh> all = new Dictionary<string, Mesh>();      // step U1083: the residents, the players, the guests of the inn and the others have the same limbs: each is made once
            readonly Mesh mesh; readonly Material mat; readonly Matrix4x4[] at; readonly Vector4[] col; readonly ShadowCastingMode cast; int n;
            public Many(string name, System.Func<MeshData> make, Material mat, int max, ShadowCastingMode cast) { if (!all.TryGetValue(name, out mesh) || mesh == null) all[name] = mesh = FloraView.ToMesh(make(), false); this.mat = mat; at = new Matrix4x4[max]; col = new Vector4[max]; this.cast = cast; }
            public void Add(in Matrix4x4 m, in Vector4 c) { if (n < at.Length) { at[n] = m; col[n] = c; col[n++].w = share; } }
            public void Draw() { if (n == 0) return; Draws.Coloured(mesh, mat, at, col, n, ColorId, cast, true); n = 0; }
        }
        static readonly int ColorId = Shader.PropertyToID("_Color");
        readonly Many leg, arm, hand, head, asleep; readonly Many[] hair = new Many[FigureShape.HAIRS], body = new Many[FigureShape.BODIES]; static readonly Vector4 BLOUSE = new Vector4(.86f, .80f, .66f, 1);
        readonly List<Figure> all = new List<Figure>(); readonly List<Vector4[]> looks = new List<Vector4[]>(); readonly List<Figure.Look> kinds = new List<Figure.Look>(); readonly bool children;

        readonly Material mat; readonly Shader whole, sifted;
        readonly System.Func<int, Figure.Look> others;      // step U988: they are none of the residents, and the wardrobe is not theirs: what each of them looks like
        public Figures(int max, bool children, System.Func<int, Figure.Look> others = null)
        {
            this.others = others; this.children = children; whole = Shader.Find("TerraMir/Person"); sifted = Shader.Find("TerraMir/PersonPassing"); mat = new Material(whole) { enableInstancing = true }; const ShadowCastingMode ON = ShadowCastingMode.On, OFF = ShadowCastingMode.Off;
            for (int k = 0; k < body.Length; k++) { int o = k; body[k] = new Many("body" + k, () => FigureShape.Body(o), mat, max, ON); } leg = new Many("leg", FigureShape.Leg, mat, max * 2, ON); arm = new Many("arm", FigureShape.Arm, mat, max * 2, ON);
            hand = new Many("hand", FigureShape.Hand, mat, max * 2, OFF); head = new Many("head", () => FigureShape.Head(), mat, max, ON); asleep = new Many("asleep", () => FigureShape.Head(true), mat, max, ON); for (int k = 0; k < hair.Length; k++) { int o = k; hair[k] = new Many("hair" + k, () => FigureShape.Hair(o), mat, max, OFF); }
        }

        static Vector4 Lin(int h) => new Color(((h >> 16) & 255) / 255f, ((h >> 8) & 255) / 255f, (h & 255) / 255f).linear;

        // step U854: somebody has been given other clothes
        int worn = Wardrobe.Version; void Renew() { worn = Wardrobe.Version; for (int k = 0; k < kinds.Count; k++) { var o = Looks(k); kinds[k] = o; looks[k] = Skins(o); } }
        Figure.Look Looks(int k) { return others != null ? others(k) : Figure.Of(k, children); }
        static Vector4[] Skins(Figure.Look o) => new[] { Lin(o.Skin), Lin(o.HairCol), Lin(o.Legs) };

        // the k-th person's limbs
        public Figure this[int k]
        {
            get { while (all.Count <= k) { var o = Looks(all.Count); all.Add(new Figure()); kinds.Add(o); looks.Add(Skins(o)); } return all[k]; }
        }

        // step U726: a hand that holds a thing goes to it and stays there; the arm is stretched a little, or shortened, to reach it
        sealed class Grasp { public float K; public Vector3 At; }
        readonly List<Grasp> grasps = new List<Grasp>();
        // the right hand's and the left hand's places of the k-th person, from the feet, turned as they are (null: that hand is free); before Add
        public void Hold(int k, Grips.At? right, Grips.At? left, float dt, bool tool = false)      // tool: a hammer or an axe is quick, the hand stays on it
        {
            while (grasps.Count < k * 2 + 2) grasps.Add(new Grasp());
            for (int q = 0; q < 2; q++)
            {
                var g = grasps[k * 2 + q]; var to = q == 0 ? right : left; if (!(to is Grips.At p)) { g.K = Mathf.Max(0, g.K - dt * 5); continue; }
                var at = new Vector3((float)p.X, (float)p.Y, -(float)p.Z); g.At = g.K <= 0 ? at : Vector3.Lerp(g.At, at, Mathf.Min(1, dt * (tool ? 34 : 16))); g.K = Mathf.Min(1, g.K + dt * 5);
            }
        }

        // the arm a (from the shoulder s of the body) turned and stretched to the hand's place
        static Matrix4x4 Reach(in Matrix4x4 a, Vector3 s, Grasp g, out Matrix4x4 end)
        {
            const float LONG = (float)FigureShape.ARM; Vector3 free = a.MultiplyPoint3x4(new Vector3(0, -LONG, 0)), to = Vector3.Lerp(free, g.At, g.K * g.K * (3 - 2 * g.K)), way = to - s; float far = Mathf.Max(way.magnitude, .02f), size = Mathf.Max(far, LONG * .72f) / LONG;
            Vector3 y = way * (-1 / far), x = Vector3.right - y * y.x; x = x.sqrMagnitude > .01f ? x.normalized : Vector3.Cross(y, Vector3.forward).normalized; var z = Vector3.Cross(x, y); var m = Matrix4x4.identity;
            m.m00 = x.x; m.m10 = x.y; m.m20 = x.z; m.m01 = y.x; m.m11 = y.y; m.m21 = y.z; m.m02 = z.x; m.m12 = z.y; m.m22 = z.z; m.m03 = s.x; m.m13 = s.y; m.m23 = s.z;
            end = m * Matrix4x4.Translate(new Vector3(0, -LONG * (size - 1), 0)); m.m01 *= size; m.m11 *= size; m.m21 *= size; return m;
        }

        // step U894: on a walk whoever comes before the camera, nearer than a little over half the way to the companion, goes out of the picture within a moment and comes back when there is room again (Shaders/PersonPassing)
        public bool Mate;      // step U1093: the next one added is the companion of the walk
        static float share = 1; readonly List<float> there = new List<float>();
        float There(int k, in Matrix4x4 body)
        {
            while (there.Count <= k) there.Add(1); if (Draws.Beside <= 0) return there[k] = 1; if (Mate) return there[k] = Mathf.MoveTowards(there[k], 1, Time.deltaTime * 4); float part = Draws.Part(new Vector3(body.m03, body.m13 + .25f, body.m23));
            return there[k] = Mathf.MoveTowards(there[k], part < (there[k] > .5f ? .56f : .64f) ? 0 : 1, Time.deltaTime * 4);
        }

        public Matrix4x4 Palm { get; private set; }      // step U843: the right hand of the last one added
        // body, top: where the page draws the body and the head
        // hatted: the scene puts a hat of its own on the head
        public void Add(int k, Matrix4x4 body, Matrix4x4 top, int colour, bool hatted = false)
        {
            var f = this[k]; if (worn != Wardrobe.Version) Renew(); var o = kinds[k]; var c = looks[k]; var cloth = Lin(others != null ? colour : Wardrobe.Cloth(k, children, colour)); share = There(k, body); bool bare = others == null && Wardrobe.Bare(k, children); string wreath = others != null || hatted || bare ? null : Wardrobe.Crown(k, children); if (hatted || bare || wreath != null) o.Hair = FigureShape.Bare(o.Hair);
            if (f.Drop > .0005) { var down = Matrix4x4.Translate(new Vector3(0, -(float)f.Drop, 0)); body *= down; top *= down; }
            this.body[o.Garb].Add(body, cloth); (f.Shut ? asleep : head).Add(top, c[0]); if (others == null && share > .5f && Wardrobe.Scarf(k, children) is string tied) Scarves.Tied(tied, body); if (wreath != null && share > .5f) Garlands.Worn(wreath, top);      /* step U1289 */ var sleeve = o.Garb == FigureShape.SARAFAN ? BLOUSE : cloth; hair[o.Hair].Add(top, c[1]);
            for (int q = -1; q <= 1; q += 2)
            {
                leg.Add(body * At(q * FigureShape.HIP_X, FigureShape.HIP_Y + f.Hip, q < 0 ? f.LegL : f.LegR, 0), c[2]);
                var a = At(q * FigureShape.ARM_X, FigureShape.ARM_Y, q < 0 ? f.ArmL : f.ArmR, q * f.Out + (q > 0 ? f.Swing : 0)); var g = grasps.Count > k * 2 + 1 ? grasps[k * 2 + (q < 0 ? 0 : 1)] : null; var end = a;
                if (g != null && g.K > 0) a = Reach(a, new Vector3(q * (float)FigureShape.ARM_X, (float)FigureShape.ARM_Y, 0), g, out end); arm.Add(body * a, sleeve); hand.Add(body * end, c[0]); if (q > 0) Palm = body * end * Matrix4x4.Translate(new Vector3(0, -(float)FigureShape.ARM, 0));
            }
        }
        // a limb hanging from a point of the body, swung forward and out to the side (z is mirrored, see LandView.ToWorld)
        static Matrix4x4 At(double x, double y, double forward, double side)
        {
            float cf = Mathf.Cos((float)forward), sf = Mathf.Sin((float)forward), cs = Mathf.Cos((float)side), ss = Mathf.Sin((float)side); var m = Matrix4x4.identity;
            m.m00 = cs; m.m01 = -ss; m.m10 = cf * ss; m.m11 = cf * cs; m.m12 = -sf; m.m20 = sf * ss; m.m21 = sf * cs; m.m22 = cf; m.m03 = (float)x; m.m13 = (float)y; return m;
        }

        // step U716: a resident from the head to the belt, standing, as one mesh in linear colours for a small picture (Pictures); its bounds hold only what is to be seen
        public static Mesh Bust(int k, bool child, int colour) => Whole(k, child, colour, false);
        // the same with legs, for a look at them all (the stand's zoo=folk)
        public static Mesh Whole(int k, bool child, int colour, bool legs = true)
        {
            var o = Figure.Of(k, child); string wreath = Wardrobe.Crown(k, child); if (wreath != null) o.Hair = FigureShape.Bare(o.Hair); Vector4 cloth = Lin(colour), skin = Lin(o.Skin), sleeve = o.Garb == FigureShape.SARAFAN ? BLOUSE : cloth; var v = new List<Vector3>(); var nr = new List<Vector3>(); var col = new List<Color>(); var tri = new List<int>();
            void Put(MeshData d, Matrix4x4 m, Vector4 c)
            {
                int at = v.Count; for (int q = 0; q < d.n; q++) { v.Add(m.MultiplyPoint3x4(new Vector3(d.pos[q * 3], d.pos[q * 3 + 1], -d.pos[q * 3 + 2]))); nr.Add(m.MultiplyVector(new Vector3(d.nor[q * 3], d.nor[q * 3 + 1], -d.nor[q * 3 + 2]))); float w = d.own[q]; col.Add(new Color(d.col[q * 3] * Mathf.Lerp(c.x, 1, w), d.col[q * 3 + 1] * Mathf.Lerp(c.y, 1, w), d.col[q * 3 + 2] * Mathf.Lerp(c.z, 1, w), 1)); }
                for (int q = 0; q + 2 < d.idx.Length; q += 3) { tri.Add(at + d.idx[q]); tri.Add(at + d.idx[q + 2]); tri.Add(at + d.idx[q + 1]); }
            }
            var one = Matrix4x4.identity; var top = child && legs ? Matrix4x4.TRS(new Vector3(0, -.05f / .6f, 0), Quaternion.identity, Vector3.one * (.76f / .6f)) : one /* a child's head is larger, see KidView */; Put(FigureShape.Body(o.Garb), one, cloth); Put(FigureShape.Head(), top, skin); Put(FigureShape.Hair(o.Hair), top, Lin(o.HairCol));
            for (int q = -1; q <= 1; q += 2) { var a = At(q * FigureShape.ARM_X, FigureShape.ARM_Y, 0, q * .12); Put(FigureShape.Arm(), a, sleeve); Put(FigureShape.Hand(), a, skin); if (legs) Put(FigureShape.Leg(), At(q * FigureShape.HIP_X, FigureShape.HIP_Y, 0, 0), Lin(o.Legs)); }
            if (Wardrobe.Scarf(k, child) is string tied) Scarves.Add(tied, v, nr, col, tri); if (wreath != null) Garlands.Add(wreath, top, v, nr, col, tri); var mesh = new Mesh { name = "Bust " + k }; mesh.SetVertices(v); mesh.SetNormals(nr); mesh.SetColors(col); mesh.SetTriangles(tri, 0); if (legs) mesh.RecalculateBounds(); else mesh.bounds = o.Hair == FigureShape.HAT || o.Hair == FigureShape.SUNHAT ? new Bounds(new Vector3(0, .350f, 0), new Vector3(.25f, .26f, .02f)) : new Bounds(new Vector3(0, .345f, 0), new Vector3(.24f, .25f, .02f)); return mesh;
        }

        public void Draw()
        {
            var want = Draws.Beside > 0 && sifted != null ? sifted : whole; if (mat.shader != want) mat.shader = want;      // step U894: on a walk nobody stands before the camera
            foreach (var b in body) b.Draw(); leg.Draw(); arm.Draw(); hand.Draw(); head.Draw(); asleep.Draw(); foreach (var h in hair) h.Draw();
        }
    }
}
