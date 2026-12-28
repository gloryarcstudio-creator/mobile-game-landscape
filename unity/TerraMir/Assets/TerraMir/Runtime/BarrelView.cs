// Draws the rain barrels (step U81) with Core/RainBarrel, from barrelmesh.bytes: the water's surface in each barrel at
// its level (CircleGeometry(.13, 14), 0x4f86a8) and the watering can, standing by the barrel or in the hand of the
// resident watering, tipped while it pours. The barrels fill here each frame; the drops fall and show with the sweep's.
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class BarrelView : MonoBehaviour
    {
        public LandView View;

        Mesh disc, can;
        Material discMat, canMat;
        MaterialPropertyBlock discProps;
        readonly Matrix4x4[] discM = new Matrix4x4[60], canM = new Matrix4x4[60];

        void Start()
        {
            var bytes = Resources.Load<TextAsset>("TerraMir/barrelmesh");
            var smooth = Shader.Find("TerraMir/Smooth");
            var tinted = Shader.Find("TerraMir/Tinted");
            if (bytes == null || smooth == null || tinted == null) { Debug.LogError("TerraMir: barrelmesh.bytes or the Smooth/Tinted shaders are missing"); enabled = false; return; }
            bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma;
            foreach (var b in BuildingMesh.Read(bytes.bytes)) if (b.Type == "wcan") can = BuildingView.ToMesh(b, gamma);
            if (can == null) { Debug.LogError("TerraMir: barrelmesh.bytes lacks the watering can"); enabled = false; return; }
            canMat = new Material(smooth) { enableInstancing = true };
            discMat = new Material(tinted) { enableInstancing = true };
            var lin = Evening.Lin(RainBarrel.WATER);
            var col = new Vector4[60];
            for (int k = 0; k < col.Length; k++) col[k] = new Vector4((float)lin[0], (float)lin[1], (float)lin[2], 1);   // already linear
            discProps = new MaterialPropertyBlock();
            discProps.SetVectorArray("_Color", col);
            disc = Disc(.13f, 14);
        }

        // CircleGeometry(r, n).rotateX(-PI/2): facing up
        internal static Mesh Disc(float r, int n)
        {
            var v = new Vector3[n + 2]; var nrm = new Vector3[n + 2]; var tri = new int[n * 3];
            v[0] = Vector3.zero; nrm[0] = Vector3.up;
            for (int k = 0; k <= n; k++)
            {
                float a = 2 * Mathf.PI * k / n;
                v[k + 1] = new Vector3(r * Mathf.Cos(a), 0, r * Mathf.Sin(a)); nrm[k + 1] = Vector3.up;
            }
            for (int k = 0; k < n; k++) { tri[k * 3] = 0; tri[k * 3 + 1] = k + 2; tri[k * 3 + 2] = k + 1; }
            var m = new Mesh { name = "Barrel water" };
            m.vertices = v; m.normals = nrm; m.triangles = tri;
            m.RecalculateBounds();
            return m;
        }

        static Quaternion Turn(double a) => Quaternion.AngleAxis(-(float)(a * Mathf.Rad2Deg), Vector3.up);        // three.js rotation.y
        static Quaternion AboutX(double a) => Quaternion.AngleAxis(-(float)(a * Mathf.Rad2Deg), Vector3.right);   // three.js rotation.x

        DecorView wares;
        void LateUpdate()
        {
            var folk = View.Folk; var rb = View.RainBarrel; var decor = View.Decor;
            if (folk == null || rb == null || decor == null) return;
            rb.Update(Mathf.Min(Time.deltaTime, .1f));
            int n = 0, w = 0; if (Handwork.On(View.Land) && wares == null) wares = View.GetComponent<DecorView>(); Mesh pool = null, tin = null; Material wood = null; bool made = wares != null && wares.Moving("barrelwater", out pool, out wood) && wares.Moving("gardencan", out tin, out _);      // step U1032: Core/Wellyard, and the can of the greenhouse
            foreach (int c in folk.CellsOf(Folk.T_BARREL))
            {
                if (n >= discM.Length) break;
                if (View.Lands.Hidden(c) || !rb.S.TryGetValue(c, out var B)) continue;
                decor.Pose(c, out double x0, out double y0, out double z0, out double rot);
                var W = Matrix4x4.TRS(LandView.ToWorld(x0, y0, z0), Turn(rot), Vector3.one);
                discM[n++] = W * Matrix4x4.Translate(new Vector3(0, (float)RainBarrel.SurfaceY(B.Lv), 0));
                Folk.Person F = null;
                foreach (var f in folk.People) if (f.Rest && f.Water && f.RestC == c) { F = f; break; }
                canM[w++] = F != null && Handwork.On(View.Land) ? (made ? FolkView.InHand(F, Handwork.WateringCan(F)) * Matrix4x4.Translate(new Vector3(0, .047f, 0)) : FolkView.InHand(F, Handwork.WateringCan(F))) : F != null ? FolkView.Body(F) * Matrix4x4.TRS(new Vector3(.11f, .2f, -.12f), AboutX(F.Pour ? .75 : 0), Vector3.one)
                                      : W * Matrix4x4.TRS(new Vector3(.25f, 0, -.16f), Turn(.6), Vector3.one);
            }
            if (made) { if (n > 0) Draws.Instanced(pool, 0, wood, discM, n, null, ShadowCastingMode.Off, true); if (w > 0) Draws.Instanced(tin, 0, wood, canM, w, null, ShadowCastingMode.On, true); return; }
            if (n > 0) Draws.Instanced(disc, 0, discMat, discM, n, discProps, ShadowCastingMode.Off, true);
            if (w > 0) Draws.Instanced(can, 0, canMat, canM, w, null, ShadowCastingMode.On, true);
        }
    }
}
