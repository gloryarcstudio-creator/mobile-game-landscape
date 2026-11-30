// Draws and moves the residents (step U9). The figures are the prototype's own (a capsule body, a round
// head, a soft shadow disc, the pack on the back while carrying), exported into meshes.json; the walking and
// working rules live in TerraMir.Core.Folk. Step U10 adds the pack and the yellow marks over cells to clear.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class FolkView : MonoBehaviour
    {
        public LandView View;
        Folk Folk => View.Folk;
        Mesh body, head, blob, pack, mark;
        Material bodyMat, headMat, blobMat, packMat, markMat;
        Matrix4x4[] mats = new Matrix4x4[0], packs = new Matrix4x4[0];
        Vector4[] cols = new Vector4[0], packCols = new Vector4[0];
        readonly Matrix4x4[] marks = new Matrix4x4[64];   // markMesh holds 64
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
                else if (d.name == "folkPack") pack = FloraView.ToMesh(d, false);
                else if (d.name == "mark") mark = FloraView.ToMesh(d, false);
            }
            var unlit = Shader.Find("TerraMir/Unlit");
            if (body == null || head == null || blob == null || pack == null || mark == null || unlit == null) { Debug.LogError("TerraMir: meshes.json has no resident meshes, or TerraMir/Unlit is missing"); enabled = false; return; }
            bodyMat = new Material(tinted) { enableInstancing = true };
            headMat = new Material(tinted) { enableInstancing = true };
            headMat.SetVector(ColorId, Lin(0xf0c9a0));   // SetVector: the value is already linear, SetColor would convert it again
            blobMat = new Material(blobShader) { enableInstancing = true };
            var b = Lin(0x10201c); b.a = .2f; blobMat.SetVector(ColorId, b);
            packMat = new Material(tinted) { enableInstancing = true };
            markMat = new Material(unlit) { enableInstancing = true };   // MeshBasicMaterial 0xffd866
            markMat.SetVector(ColorId, Lin(0xffd866));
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
            DrawMarks(Time.time);
            if (n == 0) return;
            props.Clear(); props.SetVectorArray(ColorId, cols);
            Graphics.DrawMeshInstanced(body, 0, bodyMat, mats, n, props, ShadowCastingMode.On, true);
            Graphics.DrawMeshInstanced(head, 0, headMat, mats, n, null, ShadowCastingMode.On, true);
            Graphics.DrawMeshInstanced(blob, 0, blobMat, mats, n, null, ShadowCastingMode.Off, false);

            // packs on the backs of those who carry something, coloured by what it is (PACK_COL)
            if (packs.Length != n) { packs = new Matrix4x4[n]; packCols = new Vector4[n]; }
            int pn = 0;
            for (int k = 0; k < n; k++)
            {
                var f = Folk.People[k];
                if (f.CarryR == null) continue;
                packs[pn] = mats[k]; packCols[pn] = Lin(Folk.PackCol.TryGetValue(f.CarryR, out int pc) ? pc : 0xffffff); pn++;
            }
            if (pn > 0)
            {
                props.Clear(); props.SetVectorArray(ColorId, packCols);
                Graphics.DrawMeshInstanced(pack, 0, packMat, packs, pn, props, ShadowCastingMode.On, true);
            }
        }

        // updateMarks(t): a turning yellow gem over every marked cell, bobbing a little
        void DrawMarks(float t)
        {
            var land = View.Land; int n = 0;
            for (int c = 0; c < land.N && n < marks.Length; c++)
            {
                if (Folk.Mark[c] == 0) continue;
                double x = c % land.W + .5, z = c / land.W + .5, top = land.Obj[c] == Flora.T_TREE ? 1.55 : .75;
                double y = land.CurY[c] + top + System.Math.Sin(t * 4 + c) * .06;
                marks[n++] = Matrix4x4.TRS(LandView.ToWorld(x + TerraMath.Wdx(x, z), y, z + TerraMath.Wdz(x, z)), Quaternion.Euler(0, -t * 2 * Mathf.Rad2Deg, 0), Vector3.one);
            }
            if (n > 0) Graphics.DrawMeshInstanced(mark, 0, markMat, marks, n, null, ShadowCastingMode.Off, false);
        }
    }
}
