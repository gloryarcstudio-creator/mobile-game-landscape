// Draws the hopscotch chalk of step U103 (Core/Hops) as the prototype's hopM: a flat .36 × .9 card with the chalked squares
// (Textures/hop, the prototype's canvas: square 1 at the far end from the half-moon) on each chalked cell, turned as hopDraw
// turned it, as bright as its chalk is fresh (Shaders/Chalk). updateHops runs here each frame.
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class HopView : MonoBehaviour
    {
        public LandView View;

        Mesh card;
        Material mat;
        readonly Matrix4x4[] mats = new Matrix4x4[Hops.MAX];
        readonly Vector4[] cols = new Vector4[Hops.MAX];
        MaterialPropertyBlock props;
        static readonly int ColorId = Shader.PropertyToID("_Color");

        // Unity native objects must be allocated on the main thread, not in field initializers.
        void Awake()
        {
            props = new MaterialPropertyBlock();
        }

        void Start()
        {
            var sh = Shader.Find("TerraMir/Chalk");
            var tex = Resources.Load<Texture2D>("TerraMir/Textures/hop");
            if (sh == null || tex == null) { Debug.LogError("TerraMir: the Chalk shader or Textures/hop is missing"); enabled = false; return; }
            tex.wrapMode = TextureWrapMode.Clamp;
            mat = new Material(sh) { enableInstancing = true, mainTexture = tex };
            // PlaneGeometry(.36, .9).rotateX(-π/2): the canvas's top row (v 1) at prototype z -.45, which is +.45 here
            card = new Mesh { name = "Hopscotch" };
            card.vertices = new[] { new Vector3(-.18f, 0, .45f), new Vector3(.18f, 0, .45f), new Vector3(.18f, 0, -.45f), new Vector3(-.18f, 0, -.45f) };
            card.uv = new[] { new Vector2(0, 1), new Vector2(1, 1), new Vector2(1, 0), new Vector2(0, 0) };
            card.triangles = new[] { 0, 1, 2, 0, 2, 3 };
            card.normals = new[] { Vector3.up, Vector3.up, Vector3.up, Vector3.up };
            card.RecalculateBounds();
        }

        void LateUpdate()
        {
            var hops = View != null ? View.Hops : null;
            var kids = View != null ? View.Kids : null;
            if (hops == null || card == null) return;
            hops.Update(Mathf.Min(Time.deltaTime, .05f), kids != null ? (System.Func<int, bool>)kids.Hopping : null);
            int n = 0;
            foreach (var d in hops.List)
            {
                if (n >= Hops.MAX) break;
                if (!hops.Look(d, out double x, out double y, out double z, out double b)) continue;
                mats[n] = Matrix4x4.TRS(LandView.ToWorld(x, y, z), Quaternion.AngleAxis(-(float)(d.A * Mathf.Rad2Deg), Vector3.up), Vector3.one);
                cols[n] = new Color((float)b, (float)b, (float)(b * .98)).linear;
                n++;
            }
            if (n == 0) return;
            props.Clear(); props.SetVectorArray(ColorId, cols);
            Graphics.DrawMeshInstanced(card, 0, mat, mats, n, props, ShadowCastingMode.Off, false);
        }
    }
}
