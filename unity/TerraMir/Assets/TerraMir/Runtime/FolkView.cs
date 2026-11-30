// Draws and moves the residents (step U9). The figures are the prototype's own (a capsule body, a round
// head, a soft shadow disc), exported into meshes.json; the walking rules live in TerraMir.Core.Folk.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class FolkView : MonoBehaviour
    {
        public const int StartFolk = 5;   // startWorld: spawnFolk(5)

        public LandView View;
        public Folk Folk { get; private set; }
        Mesh body, head, blob;
        Material bodyMat, headMat, blobMat;
        Matrix4x4[] mats = new Matrix4x4[0];
        Vector4[] cols = new Vector4[0];
        readonly MaterialPropertyBlock props = new MaterialPropertyBlock();
        static readonly int ColorId = Shader.PropertyToID("_Color");

        void Start()
        {
            var json = Resources.Load<TextAsset>("TerraMir/meshes");
            var tinted = Shader.Find("TerraMir/Tinted");
            var blobShader = Shader.Find("TerraMir/Blob");
            if (json == null || tinted == null || blobShader == null) { Debug.LogError("TerraMir: meshes.json or the Tinted/Blob shaders are missing"); enabled = false; return; }
            var set = JsonUtility.FromJson<MeshSet>(json.text);
            foreach (var d in set.meshes)
            {
                if (d.name == "folkBody") body = FloraView.ToMesh(d, false);
                else if (d.name == "folkHead") head = FloraView.ToMesh(d, false);
                else if (d.name == "folkBlob") blob = FloraView.ToMesh(d, false);
            }
            if (body == null || head == null || blob == null) { Debug.LogError("TerraMir: meshes.json has no resident meshes"); enabled = false; return; }
            bodyMat = new Material(tinted) { enableInstancing = true };
            headMat = new Material(tinted) { enableInstancing = true };
            headMat.SetColor(ColorId, Lin(0xf0c9a0));
            blobMat = new Material(blobShader) { enableInstancing = true };
            var b = Lin(0x10201c); b.a = .2f; blobMat.SetColor(ColorId, b);

            var hall = View.Land;
            Folk = new Folk(View.Land, View.Lands, 12, 13, 74);
            // the hall is buildings[0]; take its corner from the bld cells
            for (int c = 0; c < hall.N; c++) if (hall.Bld[c] == 1) { Folk.HallI = c % hall.W; Folk.HallJ = c / hall.W; break; }
            Folk.Spawn(StartFolk);
        }

        // three.js colours are linear; Unity's Color fields are used as they are by these shaders
        static Color Lin(int h) => new Color(((h >> 16) & 255) / 255f, ((h >> 8) & 255) / 255f, (h & 255) / 255f).linear;

        void Update()
        {
            Folk.Update(Mathf.Min(Time.deltaTime, .05f), Time.time);
            int n = Folk.People.Count;
            if (mats.Length != n) { mats = new Matrix4x4[n]; cols = new Vector4[n]; }
            for (int k = 0; k < n; k++)
            {
                var f = Folk.People[k];
                Folk.Drawn(f, out double x, out double y, out double z);
                mats[k] = Matrix4x4.TRS(LandView.ToWorld(x, y, z), Quaternion.Euler(0, -(float)(f.Rot * Mathf.Rad2Deg), 0), Vector3.one);
                cols[k] = Lin(f.Col);
            }
            if (n == 0) return;
            props.Clear(); props.SetVectorArray(ColorId, cols);
            Graphics.DrawMeshInstanced(body, 0, bodyMat, mats, n, props, ShadowCastingMode.On, true);
            Graphics.DrawMeshInstanced(head, 0, headMat, mats, n, null, ShadowCastingMode.On, true);
            Graphics.DrawMeshInstanced(blob, 0, blobMat, mats, n, null, ShadowCastingMode.Off, false);
        }
    }
}
