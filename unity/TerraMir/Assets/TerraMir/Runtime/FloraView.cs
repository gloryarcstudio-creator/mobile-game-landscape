// Draws the trees, bushes, boulders and the old orchard (step U5). The meshes are the prototype's own, exported
// into Resources/TerraMir/meshes.json; where each one stands comes from TerraMir.Core.Flora (placeInst).
// Trees use the foliage shader (leafy sprig cards, leaf surface texture, a light breeze like forestMat118),
// bushes and boulders a plain lit vertex-colour shader (matSmooth). All are drawn with GPU instancing.
// Step U10: when residents clear a tree, bush or boulder it shrinks away in 0.2 s, then is gone.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class FloraView : MonoBehaviour
    {
        public LandView View;

        sealed class Kind { public Mesh Mesh; public Material Mat; public Matrix4x4[] Mats = new Matrix4x4[0]; }
        readonly Dictionary<string, Kind> kinds = new Dictionary<string, Kind>();
        readonly Matrix4x4[] batch = new Matrix4x4[1023];
        int groundSeen = -1, openSeen = -1, objSeen = -1;
        static readonly int BreezeId = Shader.PropertyToID("_Breeze");

        void Start()
        {
            var json = Resources.Load<TextAsset>("TerraMir/meshes");
            if (json == null) { Debug.LogError("TerraMir: Resources/TerraMir/meshes.json is missing"); enabled = false; return; }
            var set = JsonUtility.FromJson<MeshSet>(json.text);
            var foliageShader = Shader.Find("TerraMir/Foliage");
            var smoothShader = Shader.Find("TerraMir/Smooth");
            if (foliageShader == null || smoothShader == null) { Debug.LogError("TerraMir: shaders TerraMir/Foliage or TerraMir/Smooth not found"); enabled = false; return; }
            var foliage = new Material(foliageShader) { enableInstancing = true };
            foliage.SetTexture("_TwigTex", Resources.Load<Texture2D>("TerraMir/Textures/twig"));
            foliage.SetTexture("_LeafTex", Resources.Load<Texture2D>("TerraMir/Textures/leaf"));
            var smooth = new Material(smoothShader) { enableInstancing = true };
            bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma;
            foreach (var d in set.meshes)
                if (System.Array.IndexOf(Flora.Kinds, d.name) >= 0)
                    kinds[d.name] = new Kind { Mesh = ToMesh(d, gamma), Mat = d.name == "boulder" || d.name == "bush" || d.name == "bushEmpty" ? smooth : foliage };
            foreach (var k in Flora.Kinds) if (!kinds.ContainsKey(k)) Debug.LogError("TerraMir: meshes.json has no mesh " + k);
        }

        // three.js geometry -> Unity mesh: z is mirrored (see LandView.ToWorld), so the triangle order turns round
        public static Mesh ToMesh(MeshData d, bool gamma)
        {
            int n = d.n;
            var v = new Vector3[n]; var nr = new Vector3[n]; var col = new Color[n]; var tw = new List<Vector4>(n);
            bool hasNor = d.nor != null && d.nor.Length == n * 3, hasCol = d.col != null && d.col.Length == n * 3, hasTwig = d.twig != null && d.twig.Length == n * 3;
            for (int k = 0; k < n; k++)
            {
                v[k] = new Vector3(d.pos[k * 3], d.pos[k * 3 + 1], -d.pos[k * 3 + 2]);
                if (hasNor) nr[k] = new Vector3(d.nor[k * 3], d.nor[k * 3 + 1], -d.nor[k * 3 + 2]);
                var c = hasCol ? new Color(d.col[k * 3], d.col[k * 3 + 1], d.col[k * 3 + 2], 1) : Color.white;
                col[k] = gamma ? c.gamma : c;
                tw.Add(hasTwig ? new Vector4(d.twig[k * 3], d.twig[k * 3 + 1], d.twig[k * 3 + 2], 0) : Vector4.zero);
            }
            var tri = new int[d.idx.Length];
            for (int t = 0; t + 2 < d.idx.Length; t += 3) { tri[t] = d.idx[t]; tri[t + 1] = d.idx[t + 2]; tri[t + 2] = d.idx[t + 1]; }
            var m = new Mesh { name = "Flora " + d.name };
            if (n > 65535) m.indexFormat = IndexFormat.UInt32;
            m.vertices = v; m.colors = col; m.SetUVs(1, tw); m.triangles = tri;
            if (hasNor) m.normals = nr; else m.RecalculateNormals();
            m.RecalculateBounds();
            return m;
        }

        // Unity matrix for a placed object: the prototype's rotation.y turns the other way once z is mirrored
        public static Matrix4x4 ToMatrix(Flora.Inst p) =>
            Matrix4x4.TRS(LandView.ToWorld(p.X, p.Y, p.Z), Quaternion.Euler(0, -(float)(p.Rot * Mathf.Rad2Deg), 0), Vector3.one * (float)p.Scale);

        int OpenMask()
        {
            int m = 0;
            for (int k = 0; k < 9; k++) if (View.Lands.LandOpen(k)) m |= 1 << k;
            return m;
        }

        void Place()
        {
            var all = Flora.Build(View.Land, View.Lands, View.Folk.DyingList, View.Folk.GrowS);
            foreach (var kv in all)
            {
                if (!kinds.TryGetValue(kv.Key, out var k)) continue;
                if (k.Mats.Length != kv.Value.Count) k.Mats = new Matrix4x4[kv.Value.Count];
                for (int q = 0; q < kv.Value.Count; q++) k.Mats[q] = ToMatrix(kv.Value[q]);
            }
        }

        void LateUpdate()
        {
            int open = OpenMask();
            bool shrinking = View.Folk.DyingList.Count > 0;
            if (View.GroundVersion != groundSeen || open != openSeen || View.Land.ObjVersion != objSeen || shrinking)
            { groundSeen = View.GroundVersion; openSeen = open; objSeen = View.Land.ObjVersion; Place(); }
            Shader.SetGlobalFloat(BreezeId, Time.time * .9f);   // breeze118 = waterTime * .9
            foreach (var k in kinds.Values)
                for (int a = 0; a < k.Mats.Length; a += batch.Length)
                {
                    int m = Mathf.Min(batch.Length, k.Mats.Length - a);
                    System.Array.Copy(k.Mats, a, batch, 0, m);
                    Graphics.DrawMeshInstanced(k.Mesh, 0, k.Mat, batch, m, null, ShadowCastingMode.On, true);
                }
        }
    }
}
