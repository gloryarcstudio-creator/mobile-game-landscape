// Draws the smoke (step U65) with Core/Smoke, from ovenmesh.bytes' puff: pale see-through balls (smokeMesh: 0xf4f3ee at
// .6, no depth writes), each grown and faded by its age. It lets the puffs rise and drift on each frame, and runs the
// bath houses' chimneys (step U66) and the houses' and the bakery's (step U71) first. From step U723 (ArtRevision 455) smoke and steam are soft
// puffs (Shaders/Puff) that thin away; the smoking hill, the warm spring and the geyser hand theirs in through Soft.
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class SmokeView : MonoBehaviour
    {
        public LandView View;

        Mesh puff;
        Material mat;
        readonly Matrix4x4[] puffM = new Matrix4x4[Smoke.SMOKE_N];

        // the soft puffs of one frame, from all views; drawn in LateUpdate
        const int MOST = 160; Mesh quad; Material soft; int softN; readonly Matrix4x4[] softM = new Matrix4x4[MOST]; readonly Vector4[] softC = new Vector4[MOST]; MaterialPropertyBlock softProps;
        public bool Softens => soft != null;

        // a puff at x, y, z, r its radius, part of its life behind it, in a linear colour, so thick; own: any number that stays its own
        public void Soft(double x, double y, double z, double r, double part, Color c, float thick, int own)
        {
            float a = (float)Smoke.Thin(part) * thick; var cam = Camera.main; if (soft == null || softN >= MOST || a < .01f || cam == null) return; float s = (float)r * 2.7f; var turn = cam.transform.rotation;
            softM[softN] = Matrix4x4.TRS(LandView.ToWorld(x, y, z) - turn * Vector3.forward * (float)r * .5f, turn, new Vector3(s, s, 1 + own % 23)); softC[softN++] = new Vector4(c.r, c.g, c.b, a);
        }

        void DrawSoft()
        {
            if (softN == 0) return; softProps.Clear(); softProps.SetVectorArray("_Color", softC); Draws.Instanced(quad, 0, soft, softM, softN, softProps, ShadowCastingMode.Off, false); softN = 0;
        }

        void Start()
        {
            var fluffy = View.Land.ArtRevision >= 455 ? Shader.Find("TerraMir/Puff") : null;
            if (fluffy != null)
            {
                soft = new Material(fluffy) { enableInstancing = true }; softProps = new MaterialPropertyBlock(); quad = new Mesh { name = "Puff quad" };
                quad.vertices = new[] { new Vector3(-.5f, -.5f, 0), new Vector3(.5f, -.5f, 0), new Vector3(-.5f, .5f, 0), new Vector3(.5f, .5f, 0) }; quad.uv = new[] { new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, 1), new Vector2(1, 1) };
                quad.triangles = new[] { 0, 2, 1, 2, 3, 1 }; quad.RecalculateBounds();
            }

            var bytes = Resources.Load<TextAsset>("TerraMir/ovenmesh");
            var blob = Shader.Find("TerraMir/Blob");
            if (bytes == null || blob == null) { Debug.LogError("TerraMir: ovenmesh.bytes or the Blob shader is missing"); enabled = false; return; }
            bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma;
            foreach (var b in BuildingMesh.Read(bytes.bytes))
                if (b.Type == "smoke") puff = BuildingView.ToMesh(b, gamma);
            if (puff == null) { Debug.LogError("TerraMir: ovenmesh.bytes lacks the smoke puff"); enabled = false; return; }
            mat = new Material(blob) { enableInstancing = true, renderQueue = 3004 };
            var l = Evening.Lin(0xf4f3ee);
            mat.SetVector("_Color", new Vector4((float)l[0], (float)l[1], (float)l[2], .6f));
        }

        void LateUpdate()
        {
            var sm = View.Smoke;
            if (sm == null) return;
            View.Banya?.Update(Mathf.Min(Time.deltaTime, .05f));
            View.Chimneys?.Update(Mathf.Min(Time.deltaTime, .05f));
            sm.Update(Mathf.Min(Time.deltaTime, .05f));
            if (soft != null)
            {
                var l = Evening.Lin(0xf4f3ee); var c = new Color((float)l[0], (float)l[1], (float)l[2]); float r = puff.bounds.extents.x;
                for (int k = 0; k < sm.List.Length; k++) { var p = sm.List[k]; if (p.A < p.L) Soft(p.X, p.Y, p.Z, r * Smoke.Wide(p.A / p.L), p.A / p.L, c, .75f, k); }
                DrawSoft(); return;
            }
            int n = 0;
            foreach (var p in sm.List)
            {
                double s = Smoke.Scale(p);
                if (s <= 0) continue;
                puffM[n++] = Matrix4x4.TRS(LandView.ToWorld(p.X, p.Y, p.Z), Quaternion.identity, Vector3.one * (float)s);
            }
            if (n > 0) Draws.Instanced(puff, 0, mat, puffM, n, null, ShadowCastingMode.Off, false);
        }
    }
}
