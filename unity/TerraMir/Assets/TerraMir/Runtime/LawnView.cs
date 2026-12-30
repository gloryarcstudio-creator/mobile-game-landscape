// Step U739: draws the blades of grass and the flowers of Core/Lawn: a mesh for every patch of six by six cells, made when the camera first comes near it, one a frame. Where something is built,
// felled or raised the grass is gone at once, and what is new grows up from the ground when that has come to rest. Far off the blades sink into the ground (Shaders/Lawn), farther still they are not drawn.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class LawnView : MonoBehaviour
    {
        const float GROWS = 1.1f, SETTLES = .6f;       // seconds: until it has grown, until the ground is taken to be at rest
        const float PARTS = 26;                        // how far from the camera tall plants give way
        const int CHECKS = 6;                          // patches looked at in a frame

        public LandView View;
        sealed class Patch { public Mesh Mesh; public Bounds Box; public bool Made, Near, Leafy; public float Grown = GROWS, Calm; public readonly int[] Now = new int[Lawn.SIDE * Lawn.SIDE], Drawn = new int[Lawn.SIDE * Lawn.SIDE]; }
        Lawn lawn; Patch[] patches; Material mat; MaterialPropertyBlock growing; int next;
        readonly List<Lawn.Sprig> sprigs = new List<Lawn.Sprig>();
        readonly List<Vector3> pos = new List<Vector3>(), nor = new List<Vector3>(); readonly List<Color> col = new List<Color>(); readonly List<Vector4> root = new List<Vector4>(); readonly List<int> tri = new List<int>(); readonly List<Vector4> card = new List<Vector4>(); Material leafy; bool carded;      // step U1016: a patch with the leaves of the jungle in it is drawn with their picture
        static readonly int SpreadsId = Shader.PropertyToID("_Spreads"), SpreadAtId = Shader.PropertyToID("_SpreadAt"), SpreadById = Shader.PropertyToID("_SpreadBy"); readonly Vector4[] spreadAt = new Vector4[Spreads.MOST], spreadBy = new Vector4[Spreads.MOST]; Spreads spreads;      // step U899
        static readonly int PartsId = Shader.PropertyToID("_Parts"), PartAtId = Shader.PropertyToID("_PartAt"), PartById = Shader.PropertyToID("_PartBy"); readonly Vector4[] partAt = new Vector4[Parting.MOST], partBy = new Vector4[Parting.MOST]; Parting parting;      // step U1012
        static readonly int GrowId = Shader.PropertyToID("_Grow"), NearId = Shader.PropertyToID("_Near");

        void Start()
        {
            var land = View != null ? View.Land : null; var shader = land != null && land.ArtRevision >= 455 && land.Turf != null ? Shader.Find("TerraMir/Lawn") : null; if (shader == null) { enabled = false; return; }
            mat = new Material(shader); var with = Shader.Find("TerraMir/LawnLeaves"); leafy = new Material(with != null ? with : shader); leafy.SetTexture("_Fronds", Paints.Of("Fronds")); growing = new MaterialPropertyBlock(); var climate = new Turf(land); lawn = new Lawn(land, land.Turf, View.Lands.Hidden) { Rim = new Verge(land, climate), Bare = new Strewn(land, land.Turf, View.Lands.Hidden) { Alps = climate }, Under = land.Under }; patches = new Patch[lawn.Wide * lawn.Deep]; spreads = Draws.Spread = new Spreads(); lie = Lie; parting = new Parting(land); part = Part; Shader.SetGlobalVectorArray(SpreadAtId, spreadAt); Shader.SetGlobalVectorArray(SpreadById, spreadBy);
            for (int k = 0; k < patches.Length; k++) patches[k] = new Patch { Box = new Bounds(LandView.ToWorld((k % lawn.Wide + .5) * Lawn.SIDE, 4, (k / lawn.Wide + .5) * Lawn.SIDE), new Vector3(Lawn.SIDE + 1, 8, Lawn.SIDE + 1)) };
        }

        // how far the grass is seen: a slow phone shows only what is near (step U736)
        static float Far => IslandQuality.High ? 46 : IslandQuality.Auto ? (IslandQuality.Keeper.Taken & Easing.Shadows) == 0 ? 40 : 27 : 22;

        void LateUpdate()
        {
            foreach (var m in gone) Destroy(m); gone.Clear();
            var cam = Camera.main; if (patches == null || cam == null) return; float far = Far, dt = Time.deltaTime, now = Time.time, nearest = far * far; Vector3 eye = cam.transform.position; var near = new Vector4(far * .62f, far, 0, 0); mat.SetVector(NearId, near); leafy.SetVector(NearId, near); Lie(eye, far, dt); Patch first = null; int which = -1;
            for (int k = 0; k < patches.Length; k++)
            {
                var p = patches[k]; float d = p.Box.SqrDistance(eye); p.Near = d < far * far; if (!p.Near) continue;
                if (d < nearest && (!p.Made || p.Calm > 0 && now >= p.Calm)) { nearest = d; first = p; which = k; }
                if (p.Mesh == null) continue;
                if (p.Grown < GROWS) { p.Grown += dt; float g = Mathf.Clamp01(p.Grown / GROWS); growing.SetFloat(GrowId, g * (2 - g)); }
                Draws.One(p.Mesh, Matrix4x4.identity, p.Leafy ? leafy : mat, 0, null, 0, p.Grown < GROWS ? growing : null, ShadowCastingMode.Off, true);
            }
            Close(eye, dt);
            if (first != null) { bool fresh = !first.Made; if (fresh) lawn.State(which, first.Now); first.Calm = 0; Make(first, which, true, fresh); }
            for (int k = 0, n = 0; k < patches.Length && n < CHECKS; k++)      // what has changed since
            {
                next = (next + 1) % patches.Length; var p = patches[next]; if (!p.Near || !p.Made) continue; n++;
                if (lawn.State(next, p.Now)) { Make(p, next, false, false); p.Calm = now + SETTLES; }
            }
        }

        // step U1148: right before the camera of a walk the flowers have the heads of Core/Flowerheads. They lie in one mesh of their own, with everything about them as in the patches, and are made anew, a few in a frame, when the
        // camera has gone on; the shader shows them within NEAR of it and the simple ones beyond
        const float ROOM = 1.1f, STEP = .7f, BLADES = 2.2f; const int A_FRAME = 16;      // BLADES: so far the grass is finer (step U1149)
        static readonly int CloseId = Shader.PropertyToID("_Close"); Mesh near_; Material closeMat; Vector3 around, asked = new Vector3(0, -99, 0); readonly List<Lawn.Sprig> beside = new List<Lawn.Sprig>(); int done = -1; bool shown; float again;
        readonly List<Vector3> cPos = new List<Vector3>(), cNor = new List<Vector3>(); readonly List<Color> cCol = new List<Color>(); readonly List<Vector4> cRoot = new List<Vector4>(); readonly List<int> cTri = new List<int>();
        void Close(Vector3 eye, float dt)
        {
            float ground = (float)View.Land.StandY(eye.x, -eye.z); bool low = eye.y - ground < Flowerheads.NEAR && IslandQuality.Fine; again -= dt;
            if (low && done < 0 && ((eye - asked).sqrMagnitude > STEP * STEP || again <= 0))
            {
                asked = eye; again = 4; beside.Clear(); float r = (float)Flowerheads.NEAR + ROOM, b = BLADES + ROOM; for (int k = 0; k < patches.Length; k++) if (patches[k].Made && patches[k].Grown >= GROWS && patches[k].Box.SqrDistance(eye) < r * r) { lawn.Fill(k, sprigs); foreach (var s in sprigs) if (s.Kind <= Lawn.CORNFLOWER) { float x = (float)s.X - eye.x, z = (float)-s.Z - eye.z, far = x * x + z * z; if (far < (s.Kind == Lawn.GRASS ? b * b : r * r)) beside.Add(s); } }
                cPos.Clear(); cNor.Clear(); cCol.Clear(); cRoot.Clear(); cTri.Clear(); done = 0;
            }
            if (done >= 0)
            {
                for (int k = shown ? 0 : -4 * A_FRAME; k < A_FRAME && done < beside.Count; k++, done++) { Tuft(beside[done], 0, true, cPos, cNor, cCol, cRoot, cTri); if (beside[done].Kind != Lawn.GRASS) Heads(beside[done], 0, true, cPos, cNor, cCol, cRoot, cTri); }
                if (done >= beside.Count)
                {
                    done = -1; around = asked; shown = cPos.Count > 0; if (shown) { if (near_ == null) { near_ = new Mesh { name = "Meadow flowers close by", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 }; near_.MarkDynamic(); } near_.Clear(); near_.SetVertices(cPos); near_.SetNormals(cNor); near_.SetColors(cCol); near_.SetUVs(0, cRoot); near_.SetTriangles(cTri, 0); near_.RecalculateBounds(); }
                }
            }
            float reach = low && shown ? Mathf.Min((float)Flowerheads.NEAR, (float)Flowerheads.NEAR + ROOM - (eye - around).magnitude) : 0; float grass = Mathf.Min(BLADES, reach); mat.SetVector(CloseId, new Vector4(reach, 0, grass, 0)); leafy.SetVector(CloseId, new Vector4(reach, 0, grass, 0)); if (reach <= 0) return;
            if (closeMat == null) closeMat = new Material(mat) { name = "Lawn close by" }; closeMat.SetVector(NearId, mat.GetVector(NearId)); closeMat.SetVector(CloseId, new Vector4(reach, 1, grass, 0)); Draws.One(near_, Matrix4x4.identity, closeMat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // step U899: no blade comes up through a cloth or a ploughed strip
        System.Action<int, Spreads.Place> lie;
        void Lie(int k, Spreads.Place p) { spreadAt[k] = new Vector4((float)p.X, -(float)p.Z, (float)p.Cos, -(float)p.Sin); spreadBy[k] = new Vector4((float)p.Long, (float)p.Wide, p.Round ? 1 : 0, (float)p.Part); }
        // step U1012: the tall plants give way to whoever is among them
        System.Action<int, Spreads.Place> part;
        void Part(int k, Spreads.Place p) { partAt[k] = new Vector4((float)p.X, -(float)p.Z, (float)p.Cos, -(float)p.Sin); partBy[k] = new Vector4((float)p.Long, (float)p.Wide, 0, (float)p.Part); }
        void Lie(Vector3 eye, float far, float dt)
        {
            int m = parting.Step(eye.x, -eye.z, Mathf.Min(far, PARTS), dt, part); Shader.SetGlobalFloat(PartsId, m); if (m > 0) { Shader.SetGlobalVectorArray(PartAtId, partAt); Shader.SetGlobalVectorArray(PartById, partBy); }
            spreads.Step(dt); int n = spreads.Nearest(eye.x, -eye.z, far, lie);
            Shader.SetGlobalFloat(SpreadsId, n); if (n == 0) return; Shader.SetGlobalVectorArray(SpreadAtId, spreadAt); Shader.SetGlobalVectorArray(SpreadById, spreadBy);
        }

        // all: also the cells that have changed since the mesh was made (they grow up), else these are left bare
        void Make(Patch p, int which, bool all, bool fresh)
        {
            p.Made = true; lawn.Fill(which, sprigs); pos.Clear(); nor.Clear(); col.Clear(); root.Clear(); tri.Clear(); card.Clear(); carded = false; bool grows = false;
            foreach (var s in sprigs) { bool same = fresh || p.Now[s.Cell] == p.Drawn[s.Cell]; if (!same && !all) continue; grows |= !same; Plant(s, same ? 0 : 2); }
            for (int k = 0; k < p.Now.Length; k++) if (all) p.Drawn[k] = p.Now[k]; else if (p.Drawn[k] != p.Now[k]) p.Drawn[k] = -1;
            Drop(p); if (pos.Count == 0) return;
            p.Mesh = new Mesh { name = "Meadow grass" };
            p.Mesh.SetVertices(pos); p.Mesh.SetNormals(nor); p.Mesh.SetColors(col); p.Mesh.SetUVs(0, root); p.Leafy = carded; if (carded) { while (card.Count < pos.Count) card.Add(default); p.Mesh.SetUVs(1, card); } p.Mesh.SetTriangles(tri, 0); p.Mesh.RecalculateBounds(); Slim.Down(p.Mesh); p.Mesh.UploadMeshData(true); if (grows) p.Grown = 0;
        }

        // step U864: a mesh only the graphics chip keeps is not written again but made anew. The old one may have been given to be drawn in this frame, and would be missing in it if it went at once
        readonly List<Mesh> gone = new List<Mesh>();
        void Drop(Patch p) { if (p.Mesh != null) gone.Add(p.Mesh); p.Mesh = null; }

        const float BLADE = .0035f, HEAD = .0125f;      // added to the last number of a root: this is a blade or stalk, this a flower's head, for which there is a finer one close by (Shaders/Lawn.cginc)
        void Plant(Lawn.Sprig s, float young)
        {
            if (s.Kind >= Strewn.MARRAM) { Lay(s, young); return; }
            Tuft(s, young, false, pos, nor, col, root, tri); if (s.Kind == Lawn.GRASS) return;
            Heads(s, young, false, pos, nor, col, root, tri);
        }

        // step U1076: a blade was one straight triangle, five of them a paper crown. It is narrow at its foot, widest a little under its middle, bent there and pointed; some stand, the others lean out, lower.
        // close (step U1149): right before the camera of a walk it bends all along, is hollow along its middle and has a rib there (Shaders/Lawn.shader)
        const int ROWS = 5; static readonly float[] WIDE = { .30f, .70f, .94f, .84f, .52f };
        static void Tuft(Lawn.Sprig s, float young, bool close, List<Vector3> pos, List<Vector3> nor, List<Color> col, List<Vector4> root, List<int> tri)
        {
            Vector3 at = LandView.ToWorld(s.X, s.Y, s.Z); float size = (float)s.Size, turn = (float)s.Turn; var here = new Vector4(at.x, at.y, at.z, young + (s.Crag ? .05f : 0) + BLADE); int blades = s.Kind == Lawn.GRASS ? 7 : 3; var c = new Color((float)s.Wood, 0, 0);
            void Corner(Vector3 p, float across, float up, Vector3 to) { c.b = across; c.a = up; pos.Add(p); nor.Add((Vector3.up + to).normalized); col.Add(c); root.Add(here); }
            for (int k = 0; k < blades; k++)
            {
                float a = turn + k * 2.4f, own = Mathf.Repeat(turn * 3.7f + k * .37f, 1); bool stands = k % 3 == 0; float h = (stands ? .17f + .10f * own : .11f + .09f * own) * size, lean = (stands ? .02f + .04f * own : .08f + .08f * own) * size, half = .0130f * (.8f + .4f * size); var dir = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)); var side = new Vector3(-dir.z, 0, dir.x);
                var foot = at + dir * (.022f * size); c.g = own; int t = pos.Count;
                if (!close)
                {
                    var mid = foot + dir * (lean * .34f) + Vector3.up * (h * .56f); Corner(foot, .5f, 0, dir * .30f); Corner(mid - side * half, 0, .52f, dir * .30f - side * .30f); Corner(mid + side * half, 1, .52f, dir * .30f + side * .30f); Corner(foot + dir * lean + Vector3.up * h, .5f, 1, dir * .30f);
                    tri.Add(t); tri.Add(t + 1); tri.Add(t + 2); tri.Add(t + 1); tri.Add(t + 3); tri.Add(t + 2); continue;
                }
                float arch = stands ? .22f : .62f + .3f * own, twist = (own - .5f) * .9f; for (int u = 0; u < ROWS; u++)
                {
                    float f = u / (float)ROWS, w = half * WIDE[u], up = f + arch * f * (1 - f); var across = side * Mathf.Cos(twist * f) + Vector3.up * Mathf.Sin(twist * f); var p = foot + dir * (lean * Mathf.Pow(f, 1.8f)) + Vector3.up * (h * up); var keel = (dir - Vector3.up * .4f) * (w * .42f);
                    Corner(p - across * w, 0, f, dir * .30f - side * .45f); Corner(p + keel, .5f, f, dir * .30f); Corner(p + across * w, 1, f, dir * .30f + side * .45f);
                    if (u > 0) { int q = t + u * 3 - 3; for (int e = 0; e < 2; e++) { tri.Add(q + e); tri.Add(q + e + 3); tri.Add(q + e + 1); tri.Add(q + e + 1); tri.Add(q + e + 3); tri.Add(q + e + 4); } }
                }
                int tip = pos.Count; Corner(foot + dir * lean + Vector3.up * h, .5f, 1, dir * .30f); tri.Add(tip - 3); tri.Add(tip); tri.Add(tip - 2); tri.Add(tip - 2); tri.Add(tip); tri.Add(tip - 1);
            }
        }

        // step U780: its head (Core/Wildflowers), nodding a little to one side, and the clover's leaves round its foot; every other one has a younger sister beside it. close: with the heads one sees from a step away (step U1148)
        static void Heads(Lawn.Sprig s, float young, bool close, List<Vector3> pos, List<Vector3> nor, List<Color> col, List<Vector4> root, List<int> tri)
        {
            Vector3 at = LandView.ToWorld(s.X, s.Y, s.Z); float size = (float)s.Size, turn = (float)s.Turn; var here = new Vector4(at.x, at.y, at.z, young + (s.Crag ? .05f : 0));
            void Corner(Vector3 p, Color c, float up, float own) { c.a = up; pos.Add(p); nor.Add(Vector3.up); col.Add(c); root.Add(new Vector4(here.x, here.y, here.z, here.w + own)); }
            float light = .92f + .14f * Mathf.Repeat(turn * 5.3f, 1);
            for (int h = 0; h < (Mathf.Repeat(turn * 7.1f, 1) > .45f ? 2 : 1); h++)
            {
                float a = turn + h * 2.3f, part = h == 0 ? 1 : .80f, tall = (.17f + .07f * Mathf.Repeat(turn * 1.9f, 1)) * size * (h == 0 ? 1 : .72f) * (s.Kind == Lawn.POPPY ? 1.25f : 1), r = (s.Kind == Lawn.CLOVER ? .042f : s.Kind == Lawn.BELL ? .046f : s.Kind == Lawn.DAISY ? .062f : s.Kind == Lawn.POPPY ? .072f : s.Kind == Lawn.CORNFLOWER ? .056f : .050f) * (.8f + .3f * size) * part; var way = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)); var foot = at + way * (h * .035f); var top = foot + Vector3.up * tall + way * (.02f + h * .05f);
                { var c = new Color((float)s.Wood, .2f, 0); int t = pos.Count; if (!close) { Corner(foot + new Vector3(.006f, 0, 0), c, 0, BLADE); Corner(foot - new Vector3(.006f, 0, 0), c, 0, BLADE); Corner(top, c, .8f, BLADE); tri.Add(t); tri.Add(t + 1); tri.Add(t + 2); }
                else for (int u = 0; u < 4; u++) for (int q = 0; q < 5; q++)
                {
                    // step U1149: round, thinner toward the flower and a little bent
                    float f = u / 3f, w = q * Mathf.PI * .4f, thick = (.0062f - .0022f * f) * (.7f + .4f * size) * part; var o = new Vector3(Mathf.Cos(w), 0, Mathf.Sin(w)); c.b = q < 2 ? 1 : 0; Corner(Vector3.Lerp(foot, top, f) + new Vector3(Mathf.Sin(a), 0, Mathf.Cos(a)) * (.014f * size * f * (1 - f) * 4) + o * thick, c, .8f * f, BLADE); nor[nor.Count - 1] = (o + Vector3.up).normalized;
                    if (u > 0) { int e = t + u * 5 - 5, n = (q + 1) % 5; tri.Add(e + q); tri.Add(e + q + 5); tri.Add(e + n); tri.Add(e + n); tri.Add(e + q + 5); tri.Add(e + n + 5); }
                } }
                Set(close ? Flowerheads.Head(s.Kind) : Wildflowers.Head(s.Kind), top, r, Quaternion.Euler(0, -a * Mathf.Rad2Deg, 0) * Quaternion.Euler(0, 0, s.Kind == Lawn.BELL ? 0 : -8 - 14 * Mathf.Repeat(turn * 2.7f + h * .4f, 1)), .85f);
            }
            if (s.Kind == Lawn.CLOVER) for (int h = 0; h < 2; h++) Set(close ? Flowerheads.Trefoil : Wildflowers.Trefoil, at + Vector3.up * (.045f + .02f * h) + new Vector3(Mathf.Cos(turn + 2 + h * 2), 0, Mathf.Sin(turn + 2 + h * 2)) * .055f, .058f * size, Quaternion.Euler(0, turn * 100 + h * 50, 0), .2f);
            void Set(Sculpt head, Vector3 to, float wide, Quaternion way, float up)
            {
                int t = pos.Count; var p = head.Pos; var g = head.Nor; var c = head.Col;
                for (int k = 0; k < p.Count; k += 3) { pos.Add(to + way * new Vector3((float)p[k], (float)p[k + 1], -(float)p[k + 2]) * wide); nor.Add(way * new Vector3((float)g[k], (float)g[k + 1], -(float)g[k + 2])); col.Add(new Color((float)c[k] * light, (float)c[k + 1] * light, (float)c[k + 2] * light, up)); root.Add(new Vector4(here.x, here.y, here.z, young + 1 + HEAD)); }
                foreach (int k in head.Tri) tri.Add(t + k);
            }
        }

        // step U783: what lies on sand and snow (Core/Strewn), and step U956: what grows in the warm lands (Core/Undergrowth). A model is turned round for the engine once (step U956): there are thousands of its corners in a patch of jungle
        sealed class Cast { public Vector3[] Pos, Nor; public Color[] Col; public int[] Tri; public Vector4[] Card; } static readonly Dictionary<int, Cast> casts = new Dictionary<int, Cast>();
        static Cast Of(int kind, int which)
        {
            int key = kind * 8 + which % Strewn.MODELS; if (casts.TryGetValue(key, out var a)) return a; bool own = kind >= Undergrowth.FERN; var m = own ? Undergrowth.Model(kind, which) : Strewn.Model(kind, which); int n = m.Count; var p = m.Pos; var g = m.Nor; var c = m.Col;
            a = new Cast { Pos = new Vector3[n], Nor = new Vector3[n], Col = new Color[n], Tri = m.Tri.ToArray() }; for (int k = 0; k < a.Tri.Length; k += 3) { int q = a.Tri[k + 1]; a.Tri[k + 1] = a.Tri[k + 2]; a.Tri[k + 2] = q; }
            for (int k = 0, q = 0; k < n; k++, q += 3) { a.Pos[k] = new Vector3((float)p[q], (float)p[q + 1], -(float)p[q + 2]); a.Nor[k] = new Vector3((float)g[q], (float)g[q + 1], -(float)g[q + 2]); a.Col[k] = new Color((float)c[q], (float)c[q + 1], (float)c[q + 2], (float)(own ? Undergrowth.Sway(kind, p[q + 1]) : Strewn.Sway(kind, p[q + 1]))); }
            if (own && Undergrowth.Cards(kind, which) is Barks.Coat on && on.At.Count > 0) { a.Card = new Vector4[n]; for (int k = 0; k < on.At.Count; k++) a.Card[on.At[k]] = new Vector4((float)on.U[k], (float)on.V[k], Fronds.CARD, 0); }
            return casts[key] = a;
        }
        void Lay(Lawn.Sprig s, float young)
        {
            var m = Of(s.Kind, (int)(s.Turn * 9)); Vector3 at = LandView.ToWorld(s.X, s.Y, s.Z); float turn = (float)s.Turn, co = Mathf.Cos(turn), si = Mathf.Sin(turn), size = (float)s.Size, light = .93f + .14f * Mathf.Repeat(turn * 5.3f, 1), ash = (float)s.Ash; int t = pos.Count; var here = new Vector4(at.x, at.y, at.z, young + (s.Kind >= Undergrowth.FERN ? 1.25f : 1));
            for (int k = 0; k < m.Pos.Length; k++) { var p = m.Pos[k]; var g = m.Nor[k]; var c = m.Col[k]; pos.Add(new Vector3(at.x + (p.x * co + p.z * si) * size, at.y + p.y * size, at.z + (p.z * co - p.x * si) * size)); nor.Add(new Vector3(g.x * co + g.z * si, g.y, g.z * co - g.x * si)); if (ash > 0) c = Color.Lerp(c, new Color(c.r * .30f + .02f, c.g * .24f + .012f, c.b * .22f + .012f, c.a), ash); col.Add(new Color(c.r * light, c.g * light, c.b * light, c.a)); root.Add(here); }
            foreach (int k in m.Tri) tri.Add(t + k); if (m.Card == null) return; carded = true; while (card.Count < t) card.Add(default); card.AddRange(m.Card);
        }
        void OnDestroy() { if (spreads != null && Draws.Spread == spreads) { Draws.Spread = null; Shader.SetGlobalFloat(SpreadsId, 0); Shader.SetGlobalFloat(PartsId, 0); } if (mat != null) Destroy(mat); if (leafy != null) Destroy(leafy); if (closeMat != null) Destroy(closeMat); if (near_ != null) Destroy(near_); if (patches != null) foreach (var p in patches) if (p.Mesh != null) Destroy(p.Mesh); }
    }
}
