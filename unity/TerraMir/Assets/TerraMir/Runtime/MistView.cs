// Step U919: draws the evening's mist over the water as one sheet (Core/MistSheet, Shaders/Mist) in place of the page's balls of light. Core/PondMist says how thick it is; it takes the colour of the dusk's sky.
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class MistView : MonoBehaviour
    {
        public LandView View;

        MistSheet sheet; PondMist mist; Mesh mesh; Material mat; Color[] much; Vector3[] at; int ground = -1; Vector2 drift;
        static readonly int DriftId = Shader.PropertyToID("_Drift"), ColorId = Shader.PropertyToID("_Color"), ThickId = Shader.PropertyToID("_Thick");

        void Start()
        {
            if (View.Land.ArtRevision < 455) { enabled = false; return; }
            var sh = Shader.Find("TerraMir/Mist"); mist = View.Scenes.Find(s => s is PondMist) as PondMist; if (sh == null || mist == null) { Debug.LogError("TerraMir: the Mist shader or the mist is missing"); enabled = false; return; }
            mat = new Material(sh); mist.Haze.Off = true; sheet = new MistSheet(View.Land);
        }

        // the picture its wisps are cut from; the fog's as well (step U1135)
        static Texture2D picture;
        internal static Texture2D Picture()
        {
            if (picture != null) return picture;
            var w = MistSheet.Wisps(); var px = new Color32[w.Length]; for (int k = 0; k < px.Length; k++) { byte q = (byte)(w[k] * 255); px[k] = new Color32(q, q, q, 255); }
            picture = new Texture2D(MistSheet.SIDE, MistSheet.SIDE, TextureFormat.RGBA32, true, true) { name = "Wisps", wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Bilinear }; picture.SetPixels32(px); picture.Apply(true, false); return picture;
        }

        // the picture and the net are made on the first misty evening
        void Make()
        {
            mat.SetTexture("_MainTex", Picture());
            at = new Vector3[MistSheet.WIDE * MistSheet.LONG]; much = new Color[at.Length]; var tri = new int[(MistSheet.WIDE - 1) * (MistSheet.LONG - 1) * 6]; int t = 0;
            for (int b = 0, k = 0; b < MistSheet.LONG; b++) for (int a = 0; a < MistSheet.WIDE; a++, k++)
            {
                at[k] = new Vector3((float)a / MistSheet.PER - MistSheet.HX, 0, MistSheet.HZ - (float)b / MistSheet.PER); if (a == MistSheet.WIDE - 1 || b == MistSheet.LONG - 1) continue;
                tri[t++] = k; tri[t++] = k + 1; tri[t++] = k + MistSheet.WIDE; tri[t++] = k + 1; tri[t++] = k + MistSheet.WIDE + 1; tri[t++] = k + MistSheet.WIDE;
            }
            mesh = new Mesh { name = "Mist sheet" }; mesh.MarkDynamic(); mesh.vertices = at; mesh.colors = much; mesh.triangles = tri; mesh.bounds = new Bounds(Vector3.zero, new Vector3(2 * MistSheet.HX, 1, 2 * MistSheet.HZ));
        }

        void LateUpdate()
        {
            if (mist == null || mist.Thick < .01) return; if (mesh == null) Make();
            if (ground != View.GroundVersion) { ground = View.GroundVersion; sheet.Forget(); }
            if (sheet.Lay(mist.CamX(), mist.CamZ())) { for (int k = 0; k < much.Length; k++) much[k] = new Color(1, 1, 1, sheet.Alpha[k]); mesh.colors = much; }
            double wind = .05 + mist.Blows * .1; float dir = (float)mist.WindA(); var way = new Vector2(Mathf.Sin(dir), -Mathf.Cos(dir)); drift += way * (float)(wind * Mathf.Min(Time.deltaTime, .1f));
            double e = EveningView.Eve; var h = Dusk.Hemi(e); float light = (float)(1.02 - .12 * e); var c = new Color((float)h[0] * light, (float)h[1] * light, (float)h[2] * light, 1);
            mat.SetVector(ColorId, QualitySettings.activeColorSpace == ColorSpace.Gamma ? c : c.linear); mat.SetFloat(ThickId, (float)mist.Thick); mat.SetVector(DriftId, new Vector4(drift.x, drift.y, way.x, way.y));
            Draws.One(mesh, Matrix4x4.Translate(LandView.ToWorld(sheet.I, LandShape.WATER + MistSheet.RISE, sheet.J)), mat, 0, null, 0, null, ShadowCastingMode.Off, false);
        }
    }
}
