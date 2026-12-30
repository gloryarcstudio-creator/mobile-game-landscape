// Step U1135: draws the fog of a foggy spell (Core/Weather) as one sheet over the sea and the lowest terraces (Shaders/Fog). Before, only what was far away grew paler: from near nobody noticed that it was foggy.
// On a walk the eye itself would stand in the sheet: there the mist of the distance does it alone.
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class FogView : MonoBehaviour
    {
        public const float TOP = 2.15f, OVER = 6.5f, HILLY = 1.05f, HALF = 110;      // how high its hills reach; the sheet itself, over the houses; how deep its valleys are; half the sheet
        public LandView View; public CameraRig Rig;

        Mesh mesh; Material mat; Vector2 drift;
        static readonly int DriftId = Shader.PropertyToID("_Drift"), ColorId = Shader.PropertyToID("_Color"), ThickId = Shader.PropertyToID("_Thick"), MiddleId = Shader.PropertyToID("_Middle");

        bool Make()
        {
            var sh = Shader.Find("TerraMir/Fog"); if (sh == null) { Debug.LogError("TerraMir: the Fog shader is missing"); enabled = false; return false; }
            mat = new Material(sh); mat.SetTexture("_MainTex", MistView.Picture()); mesh = new Mesh { name = "Fog sheet", vertices = new[] { new Vector3(-HALF, 0, -HALF), new Vector3(-HALF, 0, HALF), new Vector3(HALF, 0, HALF), new Vector3(HALF, 0, -HALF) }, triangles = new[] { 0, 1, 2, 0, 2, 3 }, bounds = new Bounds(Vector3.zero, new Vector3(2 * HALF, 1, 2 * HALF)) }; return true;
        }

        void LateUpdate()
        {
            var w = View != null ? View.Weather : null; if (w == null || Rig == null || w.Cur != "fog" || w.K < .01 || View.Land.ArtRevision < 455) return; float much = (float)w.K * (1 - Rig.WalkK); if (much < .01f || mat == null && !Make()) return;
            var wind = View.Tables != null ? View.Tables.Wind : null; float dir = wind != null ? (float)wind.A : 0, blows = wind != null ? (float)wind.S : .4f; var way = new Vector2(Mathf.Sin(dir), -Mathf.Cos(dir)); drift += way * ((.10f + .22f * blows) * Mathf.Min(Time.deltaTime, .1f));
            double e = EveningView.Eve; var h = Dusk.Hemi(e); float light = (float)(Dusk.HemiK(e) * .97); var c = new Color((float)h[0] * light * .97f, (float)h[1] * light * .985f, (float)h[2] * light, 1); if (QualitySettings.activeColorSpace != ColorSpace.Gamma) c = c.linear; c.a = Mathf.SmoothStep(0, 1, much);
            var middle = LandView.ToWorld(Rig.tx, 0, Rig.tz); mat.SetVector(ColorId, c); mat.SetVector(ThickId, new Vector4(.55f + .45f * much, HILLY * (1.5f - .5f * much), (float)LandShape.WATER, Mathf.Clamp(Rig.dist * 3.2f, 40, HALF))); mat.SetVector(DriftId, new Vector4(drift.x, drift.y, way.x, way.y)); mat.SetVector(MiddleId, new Vector4(middle.x, 0, middle.z, TOP)); float over = Mathf.Min(OVER, Rig.transform.position.y - .5f); if (over < TOP) return;
            Draws.One(mesh, Matrix4x4.Translate(new Vector3(middle.x, over, middle.z)), mat, 0, null, 0, null, ShadowCastingMode.Off, false);
        }
    }
}
