// Draws the smoke (step U65) with Core/Smoke, from ovenmesh.bytes' puff: pale see-through balls (smokeMesh: 0xf4f3ee at
// .6, no depth writes), each grown and faded by its age. It lets the puffs rise and drift on each frame, and runs the
// bath houses' chimneys (step U66) and the houses' and the bakery's (step U71) first.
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

        void Start()
        {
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
            int n = 0;
            foreach (var p in sm.List)
            {
                double s = Smoke.Scale(p);
                if (s <= 0) continue;
                puffM[n++] = Matrix4x4.TRS(LandView.ToWorld(p.X, p.Y, p.Z), Quaternion.identity, Vector3.one * (float)s);
            }
            if (n > 0) Graphics.DrawMeshInstanced(puff, 0, mat, puffM, n, null, ShadowCastingMode.Off, false);
        }
    }
}
