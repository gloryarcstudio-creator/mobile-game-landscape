// Draws the residents' umbrellas (step U80) with Core/Umbrellas, from umbmesh.bytes: each open umbrella over its resident
// (where the figure stands, turned the way it faces), in its colour by the resident's place in the list, opening out wide
// and up as it unfolds. The umbrellas open and fold here each frame, by the weather.
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class UmbrellaView : MonoBehaviour
    {
        public LandView View;

        readonly Mesh[] umb = new Mesh[7];
        readonly Matrix4x4[][] umbM = new Matrix4x4[7][];
        readonly int[] umbN = new int[7];
        Material mat;

        void Start()
        {
            var bytes = Resources.Load<TextAsset>("TerraMir/umbmesh");
            var smooth = Shader.Find("TerraMir/Smooth");
            if (bytes == null || smooth == null) { Debug.LogError("TerraMir: umbmesh.bytes or the Smooth shader is missing"); enabled = false; return; }
            bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma;
            foreach (var b in BuildingMesh.Read(bytes.bytes))
                if (b.Type.Length == 4 && b.Type.StartsWith("umb")) { int k = b.Type[3] - '0'; if (k < 0 || k >= 7) continue; BuildingView.Living = true; umb[k] = BuildingView.ToMesh(b, gamma); BuildingView.Living = false; }      // step U1134 (Core/Brollies)
            for (int k = 0; k < 7; k++)
            {
                if (umb[k] == null) { Debug.LogError("TerraMir: umbmesh.bytes lacks an umbrella"); enabled = false; return; }
                umbM[k] = new Matrix4x4[Umbrellas.MAX];
            }
            mat = new Material(smooth) { enableInstancing = true };
        }

        void Over(Folk.Person f, int c)
        {
            Folk.Drawn(f, out double x, out double y, out double z); float u = (float)f.Umb;
            umbM[c][umbN[c]++] = Matrix4x4.TRS(LandView.ToWorld(x, y, z), Quaternion.AngleAxis(-(float)(f.Rot * Mathf.Rad2Deg), Vector3.up), new Vector3(u, (float)Umbrellas.Rise(f.Umb), u));
        }

        void LateUpdate()
        {
            var folk = View.Folk; var ub = View.Umbrellas; var w = View.Weather;
            if (folk == null || ub == null || w == null) return;
            ub.Update(Mathf.Min(Time.deltaTime, .1f), w.Rain(.3));
            for (int k = 0; k < 7; k++) umbN[k] = 0;
            int n = 0;
            for (int k = 0; k < folk.People.Count && n < Umbrellas.MAX; k++)
            {
                var f = folk.People[k];
                if (f.Umb <= .01) continue;
                Over(f, k % 7); n++;
            }
            if (View.Villagers != null) foreach (var m in View.Villagers.People) if (m.Here && m.F.Umb > .01 && umbN[(m.K * 2 + 1) % 7] < Umbrellas.MAX) Over(m.F, (m.K * 2 + 1) % 7);      // step U988
            for (int k = 0; k < 7; k++) if (umbN[k] > 0) Draws.Instanced(umb[k], 0, mat, umbM[k], umbN[k], null, View.Land.ArtRevision >= 455 ? ShadowCastingMode.On : ShadowCastingMode.Off, true);
        }
    }
}
