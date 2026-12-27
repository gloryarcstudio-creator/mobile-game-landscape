// Draws the lake of lava in the crater of the Warm land's volcano (step U972: Core/Volcano, Shaders/Lava) and tells the ground and the stones where its ash lies (Shaders/Cinder.cginc). Its sparks, its drops and
// its light in the evening are a scene like the others and are drawn by HenView and LamplightView.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class VolcanoView : MonoBehaviour
    {
        public LandView View; static readonly int PlaceId = Shader.PropertyToID("_Volcano"), GlowId = Shader.PropertyToID("_VolcanoGlow");
        Mesh lake; Material mat; Volcano scene; float flow;

        void OnDisable() { Shader.SetGlobalVector(PlaceId, Vector4.zero); Shader.SetGlobalVector(GlowId, Vector4.zero); }
        void OnDestroy() { if (lake != null) Destroy(lake); if (mat != null) Destroy(mat); }

        void LateUpdate()
        {
            if (View == null || View.Land == null || View.Scenes == null) return; if (!Volcano.On(View.Land)) { Shader.SetGlobalVector(PlaceId, Vector4.zero); return; }
            double x = Volcano.X0, z = Volcano.Z0, y = View.Land.SampleY(x, z); var mid = LandView.ToWorld(x + TerraMath.Wdx(x, z), y, z + TerraMath.Wdz(x, z)); Shader.SetGlobalVector(PlaceId, new Vector4(mid.x, mid.z, (float)Volcano.FOOT, 1));
            if (scene == null) foreach (var s in View.Scenes) if (s is Volcano v) scene = v; if (scene == null || scene.Fade <= 0 || double.IsNaN(scene.Top)) { Shader.SetGlobalVector(GlowId, Vector4.zero); return; }
            mid.y = (float)scene.Top; if (mat == null)
            {
                var lava = Shader.Find("TerraMir/Lava"); if (lava == null) { enabled = false; return; } mat = new Material(lava) { renderQueue = 3001 }; mat.SetFloat("_Pool", (float)Volcano.LAKE);
                var pos = new List<double>(); var uv = new List<double>(); var tri = new List<int>(); LavaBed.Pool(0, 0, 0, Volcano.LAKE, pos, uv, tri); int n = pos.Count / 3; var at = new Vector3[n]; var t = new Vector2[n];
                for (int k = 0; k < n; k++) { at[k] = LandView.ToWorld(pos[k * 3], pos[k * 3 + 1], pos[k * 3 + 2]); t[k] = new Vector2((float)uv[k * 2], (float)uv[k * 2 + 1]); }
                for (int k = 0; k + 2 < tri.Count; k += 3) (tri[k + 1], tri[k + 2]) = (tri[k + 2], tri[k + 1]);      // the space is mirrored
                lake = new Mesh { name = "lava lake" }; lake.vertices = at; lake.uv = t; lake.triangles = tri.ToArray(); lake.RecalculateNormals(); lake.RecalculateBounds();
            }
            float eve = (float)EveningView.Eve, heat = (float)scene.Heat, whole = (float)scene.Fade; if (!scene.Reduced) flow += Mathf.Min(Time.deltaTime, .1f) * (.6f + .8f * heat);
            Shader.SetGlobalVector(GlowId, new Vector4(whole * heat * (.16f + 1.1f * Mathf.Min(1, eve * 1.4f)), mid.y, 0, 0));
            mat.SetFloat("_Flow", flow); mat.SetFloat("_Glow", Mathf.Min(1.2f, .62f * heat + .3f * eve)); mat.SetFloat("_Dusk", eve); mat.SetFloat("_Whole", whole);
            Draws.One(lake, Matrix4x4.Translate(mid), mat, 0, null, 0, null, ShadowCastingMode.Off, false);
        }
    }
}
