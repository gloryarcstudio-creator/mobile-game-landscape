// Draws the giant strides and the stilts (step U77) with Core/Strides, from stridemesh.bytes: the cap turning on top of
// the pole, its four ropes (each to its child's hands, or hanging down to the pole), and the pair of stilts under each
// child on them. Each rope and stilt is a unit box stretched from one end to the other (seg64). Kids.Update moves them.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class StridesView : MonoBehaviour
    {
        public LandView View;

        Mesh cap, rope, stilt, rounds; Material earth; int objSeen = -1, groundSeen = -1, liftedSeen = -1; readonly List<int> trodden = new List<int>();
        Material mat; DecorView wares; bool told; readonly Matrix4x4[][] poles = new Matrix4x4[Stiltwalk.KINDS][]; readonly int[] poleN = new int[Stiltwalk.KINDS];   // step U1034
        readonly Matrix4x4[] capM = new Matrix4x4[60], ropeM = new Matrix4x4[240], stiltM = new Matrix4x4[96];

        void Start()
        {
            var bytes = Resources.Load<TextAsset>("TerraMir/stridemesh");
            var smooth = Shader.Find("TerraMir/Smooth");
            if (bytes == null || smooth == null) { Debug.LogError("TerraMir: stridemesh.bytes or the Smooth shader is missing"); enabled = false; return; }
            bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma;
            foreach (var b in BuildingMesh.Read(bytes.bytes))
            {
                if (b.Type == "gscap") cap = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "gsrope") rope = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "stilt") stilt = BuildingView.ToMesh(b, gamma);
            }
            if (cap == null || rope == null || stilt == null) { Debug.LogError("TerraMir: stridemesh.bytes lacks the cap, the rope or the stilt"); enabled = false; return; }
            mat = new Material(smooth) { enableInstancing = true };
            var bare = View.Land.ArtRevision >= 455 ? Shader.Find("TerraMir/Trodden") : null; if (bare != null) { earth = new Material(bare); earth.SetTexture("_Seabed", Resources.Load<Texture2D>("TerraMir/Textures/LivingSand")); }
        }

        static Quaternion Turn(double a) => Quaternion.AngleAxis(-(float)(a * Mathf.Rad2Deg), Vector3.up);   // three.js rotation.y

        // seg64: a unit box (y 0..1) from a to b, given in the prototype's coordinates
        static Matrix4x4 Seg(double ax, double ay, double az, double bx, double by, double bz)
        {
            Vector3 a = LandView.ToWorld(ax, ay, az), d = LandView.ToWorld(bx, by, bz) - a;
            float l = d.magnitude;
            var q = l < 1e-4f ? Quaternion.identity : Quaternion.FromToRotation(Vector3.up, d / l);
            return Matrix4x4.TRS(a, q, new Vector3(1, Mathf.Max(l, 1e-4f), 1));
        }

        // step U913: the rounds the children tread, on the ground as it is
        void Rounds()
        {
            if (earth == null) return; var land = View.Land;
            if (land.SetVersion != objSeen || View.GroundVersion != groundSeen || View.Decor.Lifted != liftedSeen)
            {
                objSeen = land.SetVersion; groundSeen = View.GroundVersion; liftedSeen = View.Decor.Lifted; trodden.Clear(); for (int c = 0; c < land.N; c++) if (Trodden.Radius(land.Obj[c]) > 0 && c != liftedSeen && !View.Lands.Hidden(c)) trodden.Add(c);
                var pos = new List<double>(); var there = new List<double>(); var tri = new List<int>(); foreach (int c in trodden) Trodden.Ring(land, c, pos, there, tri); var v = new Vector3[there.Count]; var col = new Color[v.Length];
                for (int k = 0; k < v.Length; k++) { v[k] = LandView.ToWorld(pos[k * 3], pos[k * 3 + 1], pos[k * 3 + 2]); int at = trodden[k / (Trodden.ROUND * Trodden.ACROSS)]; col[k] = new Color(Flora.TreeZone(at, land.W, land.ArtRevision) == "snow" ? 1 : 0, LandSurface.BayRegion(at % land.W, at / land.W, land.ArtRevision) == "rock" ? 1 : 0, 0, (float)there[k]); }      // step U1191: on rock no earth comes to light, only its dust
                if (rounds == null) { rounds = new Mesh { name = "Trodden rounds" }; rounds.MarkDynamic(); } rounds.Clear(); if (v.Length > 0) { if (v.Length > 65000) rounds.indexFormat = IndexFormat.UInt32; rounds.vertices = v; rounds.colors = col; rounds.triangles = tri.ToArray(); rounds.RecalculateNormals(); rounds.RecalculateBounds(); }
            }
            if (trodden.Count > 0) Draws.One(rounds, Matrix4x4.identity, earth, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        void LateUpdate()
        {
            var folk = View.Folk; var kids = View.Kids; var st = View.Strides;
            if (folk == null || kids == null || st == null) return; Rounds();
            int n = 0, nr = 0;
            // step U1038: the painted cap and the ropes with handles (Core/Stagecraft), under the page's names for the notebook
            Mesh roof = null, cord = null; Material wood = null; bool made = View.Land.ArtRevision >= 455 && (wares ??= View.GetComponent<DecorView>()) != null && wares.Moving("stridecap", out roof, out wood) && wares.Moving("striderope", out cord, out wood); if (made && !told) { told = true; roof.name = cap.name; cord.name = rope.name; }
            foreach (int c in folk.CellsOf(Strides.T_GIANT))
            {
                if (n >= capM.Length) break;
                if (View.Lands.Hidden(c)) continue;
                st.Cap(c, out double x, out double y, out double z);
                capM[n++] = Matrix4x4.TRS(LandView.ToWorld(x, y, z), Turn(st.GiantAt(c).Ang), Vector3.one);
                for (int q = 0; q < 4 && nr < ropeM.Length; q++)
                {
                    Kids.Kid h = null;
                    foreach (var o in kids.List) if (o.St == "play" && o.Pk == Strides.T_GIANT && o.Play == c && o.Slot == q) { h = o; break; }
                    st.Rope(c, q, h, out double x0, out double y0, out double z0, out double x1, out double y1, out double z1);
                    if (!made) { ropeM[nr++] = Seg(x0, y0, z0, x1, y1, z1); continue; }
                    if (h != null) Stiltwalk.World(h, Stagecraft.Handle, out x1, out y1, out z1);      // to the handle in the child's hands, which lies across its way
                    var from = LandView.ToWorld(x0, y0, z0); var way = LandView.ToWorld(x1, y1, z1) - from; float l = Mathf.Max(way.magnitude, 1e-4f); ropeM[nr++] = Matrix4x4.TRS(from, Quaternion.FromToRotation(Vector3.up, way / l) * Turn(h != null ? h.Rot : st.GiantAt(c).Ang), new Vector3(1, l, 1));
                }
            }
            if (n > 0) Draws.Instanced(made ? roof : cap, 0, made ? wood : mat, capM, n, null, ShadowCastingMode.On, true);
            if (nr > 0) Draws.Instanced(made ? cord : rope, 0, made ? wood : mat, ropeM, nr, null, ShadowCastingMode.On, true);
            if (Held(kids)) return;
            int ns = 0;
            foreach (var h in kids.List)
            {
                if (h.St != "play" || h.Pk != Strides.T_STILTS || ns + 2 > stiltM.Length) continue;
                for (int k = 0; k < 2; k++)
                {
                    st.Stilt(h, k, out double x0, out double y0, out double z0, out double x1, out double y1, out double z1);
                    stiltM[ns++] = Seg(x0, y0, z0, x1, y1, z1);
                }
            }
            if (ns > 0) Draws.Instanced(stilt, 0, mat, stiltM, ns, null, ShadowCastingMode.On, true);
        }

        // step U1034: the stilts in the children's hands, with steps under their shoes (Core/Stiltwalk); false: the page's sticks
        bool Held(Kids kids)
        {
            if (View.Land.ArtRevision < 455 || (wares ??= View.GetComponent<DecorView>()) == null || !wares.Moving("stiltstep", out var step, out var wood)) return false;
            int n = 0; System.Array.Clear(poleN, 0, poleN.Length);
            foreach (var h in kids.List)
            {
                if (!Stiltwalk.On(h) || n + 2 > stiltM.Length) continue; int kind = h.Slot % Stiltwalk.KINDS; float size = (float)h.Grow;
                for (int k = 0; k < 2; k++)
                {
                    Stiltwalk.World(h, Stiltwalk.Top(h.StlPh, k), out double x1, out double y1, out double z1); double down = (h.Y - View.Land.StandY(h.X, h.Z)) / (Stiltwalk.SIZE * h.Grow);
                    Stiltwalk.World(h, Stiltwalk.Foot(h.StlPh, k, down), out double x0, out double y0, out double z0); Stiltwalk.World(h, Stiltwalk.Step(h.StlPh, k), out double x, out double y, out double z);
                    var from = LandView.ToWorld(x0, y0, z0); var way = LandView.ToWorld(x1, y1, z1) - from; float l = Mathf.Max(way.magnitude, 1e-4f); var turn = Quaternion.FromToRotation(Vector3.up, way / l) * Turn(h.Rot);
                    (poles[kind] ??= new Matrix4x4[stiltM.Length])[poleN[kind]++] = Matrix4x4.TRS(from, turn, new Vector3(size * .8f, l / (float)Stiltwalk.LONG, size * .8f));
                    stiltM[n++] = Matrix4x4.TRS(LandView.ToWorld(x, y, z), k == 0 ? turn * Turn(System.Math.PI) : turn, Vector3.one * size);
                }
            }
            if (n > 0) Draws.Instanced(step, 0, wood, stiltM, n, null, ShadowCastingMode.On, true);
            for (int k = 0; k < poleN.Length; k++) if (poleN[k] > 0 && wares.Moving(POLES[k], out var pole, out wood)) Draws.Instanced(pole, 0, wood, poles[k], poleN[k], null, ShadowCastingMode.On, true);
            return true;
        }
        static readonly string[] POLES = { "stiltpole0", "stiltpole1", "stiltpole2" };
    }
}
