// Draws the loom and the basket maker's bench (step U57) with Core/Weaving, from weavemesh.bytes: on each loom the beater
// (loomBeatM) at the cloth's edge, swinging forward as it packs a row, the shuttle (loomShM) running across the warp
// while someone weaves and lying on the beam otherwise, the woven rows in three stripes of the runner's palette
// (loomStM), squeezed into a roll at the end, and the runners laid by (loomRollM); on each basket maker's bench the
// stakes (bskStakeM) and the rows of willow, wider as they rise (bskRowM), the rod going round them (bskRodM), the basket
// lifted off when done and the baskets set beside the bench (bskDoneM). It updates them on each frame; the residents'
// work is in Weaving.LoomFolk and BaskFolk.
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class WeaveView : MonoBehaviour
    {
        public LandView View;

        Mesh beater, shuttle, strip, roll, stakes, row, rod, basket; readonly Mesh[] fills = new Mesh[Larder.FILLS.Length]; readonly Matrix4x4[][] fillM = { new Matrix4x4[80], new Matrix4x4[80], new Matrix4x4[80] }; readonly int[] fillN = new int[3];   // step U910: what a basket is filled with
        Material mat, stripMat, rollMat, rowMat;
        Vector4[][] pal; Vector4[] rowCol;
        readonly Matrix4x4[] beatM = new Matrix4x4[60], shutM = new Matrix4x4[60], stripM = new Matrix4x4[240], rollM = new Matrix4x4[120],
                             stakeM = new Matrix4x4[60], rowM = new Matrix4x4[600], rodM = new Matrix4x4[60], doneM = new Matrix4x4[240];
        readonly Vector4[] stripC = new Vector4[240], rollC = new Vector4[120], rowC = new Vector4[600];
        MaterialPropertyBlock stripProps, rollProps, rowProps;   // one array length each
        static readonly int ColorId = Shader.PropertyToID("_Color");

        // Unity native objects must be allocated on the main thread, not in field initializers.
        void Awake()
        {
            stripProps = new MaterialPropertyBlock();
            rollProps = new MaterialPropertyBlock();
            rowProps = new MaterialPropertyBlock();
        }

        void Start()
        {
            var bytes = Resources.Load<TextAsset>("TerraMir/weavemesh");
            var smooth = Shader.Find("TerraMir/Smooth"); var tinted = Shader.Find("TerraMir/Tinted");
            if (bytes == null || smooth == null || tinted == null) { Debug.LogError("TerraMir: weavemesh.bytes or the Smooth/Tinted shaders are missing"); enabled = false; return; }
            bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma;
            foreach (var b in BuildingMesh.Read(bytes.bytes))
            {
                var m = BuildingView.ToMesh(b, gamma);
                if (b.Type == "beater") beater = m; else if (b.Type == "shuttle") shuttle = m; else if (b.Type == "strip") strip = m; else if (b.Type == "roll") roll = m;
                else if (b.Type == "stakes") stakes = m; else if (b.Type == "row") row = m; else if (b.Type == "rod") rod = m; else if (b.Type == "basket") basket = m;
            }
            if (beater == null || shuttle == null || strip == null || roll == null || stakes == null || row == null || rod == null || basket == null)
            { Debug.LogError("TerraMir: weavemesh.bytes lacks a part of the loom or the basket"); enabled = false; return; }
            if (View.Land.ArtRevision >= 455) for (int k = 0; k < fills.Length; k++) fills[k] = BuildingView.Figure(Larder.FILLS[k], gamma);
            mat = new Material(smooth) { enableInstancing = true };
            stripMat = new Material(tinted) { enableInstancing = true };
            rollMat = new Material(tinted) { enableInstancing = true };
            rowMat = new Material(tinted) { enableInstancing = true };
            pal = new Vector4[Weaving.LOOM_PAL.Length][];
            for (int k = 0; k < pal.Length; k++) pal[k] = Lin(Weaving.LOOM_PAL[k]);
            rowCol = Lin(Weaving.BSK_ROW_COL); rugs = new Vector4[Herds.RUGS.Length][]; for (int k = 0; k < rugs.Length; k++) rugs[k] = Lin(Herds.RUGS[k]);
        }

        static Vector4[] Lin(int[] hex)
        {
            var v = new Vector4[hex.Length];
            for (int k = 0; k < hex.Length; k++) { var l = Evening.Lin(hex[k]); v[k] = new Vector4((float)l[0], (float)l[1], (float)l[2], 1); }
            return v;
        }

        static Quaternion Turn(double rot) => Quaternion.AngleAxis(-(float)(rot * Mathf.Rad2Deg), Vector3.up);
        static Quaternion AboutX(double a) => Quaternion.AngleAxis(-(float)(a * Mathf.Rad2Deg), Vector3.right);   // three.js rotation.x
        static Quaternion AboutZ(double a) => Quaternion.AngleAxis((float)(a * Mathf.Rad2Deg), Vector3.forward);  // three.js rotation.z

        // put61: a part at (x, y, z) on the decoration, turned (yaw, pitch, roll in the order YXZ), scaled
        Matrix4x4 Put(Decor decor, int c, double rot, double x, double y, double z, Quaternion q, Vector3 s)
        {
            decor.Local(c, x, y, z, out double wx, out double wy, out double wz);
            return Matrix4x4.TRS(LandView.ToWorld(wx, wy, wz), Turn(rot) * q, s);
        }

        DecorView wares; bool told; Material weft; Vector4[][] rugs; readonly Matrix4x4[][] rugM = { new Matrix4x4[60], new Matrix4x4[60], new Matrix4x4[60], new Matrix4x4[60] }; readonly int[] rugN = new int[4];
        void LateUpdate()
        {
            var folk = View.Folk; var wv = View.Weaving; var decor = View.Decor;
            if (folk == null || wv == null || decor == null) return;
            wv.Update(Mathf.Min(Time.deltaTime, .05f));

            int nb = 0, ns = 0, nr = 0; System.Array.Clear(rugN, 0, rugN.Length); if (Handwork.On(View.Land) && wares == null) wares = View.GetComponent<DecorView>(); Mesh reed = null, boat = null, woven = null; Material wood = null; bool made = wares != null && wares.Moving("loombeater", out reed, out wood) && wares.Moving("loomshuttle", out boat, out _) && wares.Moving("loomstrip", out woven, out _);      // step U1031: Core/Distaff
            if (made && !told) { told = true; weft = new Material(Shader.Find("TerraMir/SmoothTint")) { enableInstancing = true }; reed.name = beater.name; boat.name = shuttle.name; woven.name = strip.name; }      // the notebook knows them by the page's names
            foreach (int c in folk.CellsOf(Folk.T_LOOM))
            {
                if (View.Lands.Hidden(c) || nb >= beatM.Length || !wv.LoomS.TryGetValue(c, out var S)) continue;
                decor.Pose(c, out _, out _, out _, out double rot);
                double bz = Weaving.BeaterZ(S), sz = Weaving.ShuttleZ(S);
                beatM[nb] = Put(decor, c, rot, 0, Weaving.LoomY(bz), bz, Quaternion.identity, Vector3.one);
                shutM[nb++] = S.Held && S.Done <= 0 ? Put(decor, c, rot, S.Sh, Weaving.LoomY(sz) + .014, sz, Quaternion.identity, Vector3.one)
                                                    : Put(decor, c, rot, .18, made ? .442 : .457, .12, Quaternion.identity, Vector3.one);
                double k0 = Weaving.RollK(S);
                var sc = k0 > 0 ? new Vector3(1, (float)(1 + k0 * 2), (float)(1 - k0 * .9)) : Vector3.one;
                double edge = Weaving.Edge(S); if (made && k0 > 0)      // step U1031: the rug is rolled up from its far edge
                {
                    if (rugN[S.Pal] < rugM[S.Pal].Length) { float s = Mathf.Sqrt(.10f + .90f * (float)k0); rugM[S.Pal][rugN[S.Pal]++] = Put(decor, c, rot, 0, Weaving.LoomY(edge) + .008 + .033 * s, edge, Turn(System.Math.PI / 2), new Vector3(s, s, 1.19f)); } sc = Vector3.one;
                }
                for (int k = 0; k < S.N && ns < stripM.Length; k++)
                {
                    if (made && k0 > 0) { double at = Weaving.RowZ(k, 0); if (at < edge || at > Weaving.Hem(S)) continue; stripM[ns] = Put(decor, c, rot, 0, Weaving.LoomY(at) + .006, at, AboutX(.284), sc); stripC[ns++] = rugs[S.Pal][(k / 2) % 3]; continue; }
                    double z = Weaving.RowZ(k, k0);
                    stripM[ns] = Put(decor, c, rot, 0, Weaving.LoomY(z) + .006 + k0 * .02, z, AboutX(.284), sc);
                    stripC[ns++] = made ? rugs[S.Pal][(k / 2) % 3] : pal[S.Pal][(k / 2) % 3];
                }
                for (int q = 0; q < S.Rolls.Count && nr < rollM.Length; q++)
                {
                    rollM[nr] = Put(decor, c, rot, .41, .035 + .066 * q, -.04 + .03 * q, Quaternion.identity, Vector3.one); int own = S.Rolls[q].P; if (made && rugN[own] < rugM[own].Length) { rugM[own][rugN[own]++] = rollM[nr]; continue; }
                    rollC[nr++] = pal[S.Rolls[q].P][0];
                }
            }
            if (nb > 0)
            {
                Draws.Instanced(made ? reed : beater, 0, made ? wood : mat, beatM, nb, null, ShadowCastingMode.On, true);
                Draws.Instanced(made ? boat : shuttle, 0, made ? wood : mat, shutM, nb, null, ShadowCastingMode.Off, true);
            }
            if (ns > 0) { stripProps.Clear(); stripProps.SetVectorArray(ColorId, stripC); Draws.Instanced(made ? woven : strip, 0, made ? weft : stripMat, stripM, ns, stripProps, ShadowCastingMode.Off, true); }
            for (int q = 0; q < rugN.Length; q++) if (rugN[q] > 0 && wares.Moving("loomroll" + q, out var rug, out var dyed)) Draws.Instanced(rug, 0, dyed, rugM[q], rugN[q], null, ShadowCastingMode.On, true);
            if (nr > 0) { rollProps.Clear(); rollProps.SetVectorArray(ColorId, rollC); Draws.Instanced(roll, 0, rollMat, rollM, nr, rollProps, ShadowCastingMode.On, true); }

            int nk = 0, nw = 0, nd = 0, nrod = 0; for (int k = 0; k < fillN.Length; k++) fillN[k] = 0; double table = Handwork.On(View.Land) ? Handwork.STAND : 0;      // step U1027
            foreach (int c in folk.CellsOf(Folk.T_BASKET))
            {
                if (View.Lands.Hidden(c) || !wv.BskS.TryGetValue(c, out var S)) continue;
                decor.Pose(c, out _, out _, out _, out double rot);
                if (S.Done > 0) { if (nd < doneM.Length) doneM[nd++] = Put(decor, c, rot, 0, table + Weaving.LiftY(S), 0, Turn(S.Ang * .05), Vector3.one); }
                else
                {
                    if (nk < stakeM.Length) stakeM[nk++] = Put(decor, c, rot, 0, table, 0, Quaternion.identity, Vector3.one);
                    for (int k = 0; k < S.N && nw < rowM.Length; k++)
                    {
                        float s = (float)(1 + k * .022);
                        rowM[nw] = Put(decor, c, rot, 0, table + .038 + k * .014, 0, Quaternion.identity, new Vector3(s, 1, s));
                        rowC[nw++] = rowCol[k % 2];
                    }
                    if (S.Held && S.Weave && nrod < rodM.Length)
                    {
                        double y = table + .038 + S.N * .014, r = .078 + S.N * .0017;
                        rodM[nrod++] = Put(decor, c, rot, System.Math.Sin(S.Ang) * r, y, System.Math.Cos(S.Ang) * r, Turn(S.Ang + System.Math.PI / 2) * AboutZ(.15), Vector3.one);
                    }
                }
                for (int q = 0; q < S.Made.Count && nd < doneM.Length; q++)
                {
                    var P = Weaving.BSK_SPOT[q];
                    doneM[nd++] = Put(decor, c, rot, P[0], 0, P[1], Turn(S.Made[q].Yw), Vector3.one); int fill = S.Made[q].F; if (fill >= 0 && fill < fills.Length && fills[fill] != null && fillN[fill] < fillM[fill].Length) fillM[fill][fillN[fill]++] = doneM[nd - 1];
                }
            }
            if (nk > 0) Draws.Instanced(stakes, 0, mat, stakeM, nk, null, ShadowCastingMode.Off, true);
            if (nw > 0) { rowProps.Clear(); rowProps.SetVectorArray(ColorId, rowC); Draws.Instanced(row, 0, rowMat, rowM, nw, rowProps, ShadowCastingMode.On, true); }
            if (nrod > 0) Draws.Instanced(rod, 0, mat, rodM, nrod, null, ShadowCastingMode.Off, true);
            if (nd > 0) Draws.Instanced(basket, 0, mat, doneM, nd, null, ShadowCastingMode.On, true);
            for (int k = 0; k < fills.Length; k++) if (fillN[k] > 0) Draws.Instanced(fills[k], 0, mat, fillM[k], fillN[k], null, ShadowCastingMode.On, true);
        }
    }
}
