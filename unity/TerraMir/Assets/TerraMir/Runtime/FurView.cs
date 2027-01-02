// Step U1276: how a fur is drawn (shader TerraMir/Fur): the skin and, over it, shells of it cut up into hairs, which a hand presses down and combs (Core/Furhand). Shared by the cat that is stroked (PussView) and the dog one plays with (WoofView).
using System.Collections.Generic;
using System.Threading.Tasks;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    sealed class Furs
    {
        const int SHELLS = 15, FEW = 10, SIDE = 512, MANY = 120; const float PALM = .025f; readonly float tile, palm; readonly bool bends;
        static readonly int ColorId = Shader.PropertyToID("_Color"), HandId = Shader.PropertyToID("_Hand"), StrokeId = Shader.PropertyToID("_Stroke"), WakeId = Shader.PropertyToID("_Wake"), WakewayId = Shader.PropertyToID("_Wakeway");
        static Task<byte[]> strands; static Texture2D hairs; Material mat, still; MaterialPropertyBlock props, outer, thin; bool none; readonly Matrix4x4[] one = new Matrix4x4[1], many = new Matrix4x4[SHELLS]; Vector4[] shells, half; readonly Vector4[] skin = { Vector4.zero };
        // tile: how wide the sheet of hairs is laid; wide: how broad the hand is; bends: some of its skins bend (Bent)
        public Furs(float tile, float wide = PALM, bool bends = false) { this.tile = tile; palm = wide; this.bends = bends; }

        // false: not there yet
        public bool Ready()
        {
            if (none) return false; if (mat == null) { var fur = Shader.Find("TerraMir/Fur"); if (fur == null) { none = true; return false; } Material Of(float rest) { var m = new Material(fur) { hideFlags = HideFlags.HideAndDontSave, enableInstancing = true }; m.SetFloat("_Tiles", 1 / tile); m.SetFloat("_Rest", rest); return m; } mat = Of(0); if (bends) still = Of(1); props = new MaterialPropertyBlock(); outer = new MaterialPropertyBlock(); thin = new MaterialPropertyBlock();      /* an array in such a block keeps its first length */ int n = Application.isMobilePlatform ? FEW : SHELLS; shells = new Vector4[n]; for (int k = 0; k < n; k++) shells[k] = new Vector4((k + 1f) / n, 0, 0, 0); half = new Vector4[(n + 1) / 2]; for (int k = 0; k < half.Length; k++) half[k] = new Vector4((k + 1f) / half.Length, 0, 0, 0); }
            if (hairs == null) { strands ??= Distant.Beside ? Task.Run(() => Herds.Pussstrands(SIDE, MANY)) : Task.FromResult(Herds.Pussstrands(SIDE, MANY)); if (!strands.IsCompleted) return false; if (strands.Status != TaskStatus.RanToCompletion) { none = true; Debug.LogError("TerraMir: the hairs were not painted: " + strands.Exception?.InnerException?.Message); return false; } var from = strands.Result; var px = new Color32[from.Length / 4]; for (int k = 0; k < px.Length; k++) px[k] = new Color32(from[k * 4], from[k * 4 + 1], from[k * 4 + 2], from[k * 4 + 3]); hairs = new Texture2D(SIDE, SIDE, TextureFormat.RGBA32, true, true) { name = "Hairs", hideFlags = HideFlags.HideAndDontSave, wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Trilinear }; hairs.SetPixels32(px); hairs.Apply(true, true); strands = null; }
            if (mat.mainTexture == null) { mat.mainTexture = hairs; if (still != null) still.mainTexture = hairs; } return true;
        }
        public float Sheen { set { mat.SetFloat("_Sheen", value); if (still != null) still.SetFloat("_Sheen", value); } }

        // a piece of skin as a mesh; lies: the way its hair lies, for a piece that is bent later. rest: its corners also say where they are at rest, for the sheet of hairs
        public static Mesh Made(string name, Pussskin s, List<Vector4> lies, bool rest = false)
        {
            int n = s.Comb.Length / 4; var v = new Vector3[n]; var up = new Vector3[n]; var col = new Color[n]; var at = new Vector2[n]; lies.Clear(); for (int k = 0; k < n; k++) { v[k] = new Vector3((float)s.Pos[k * 3], (float)s.Pos[k * 3 + 1], -(float)s.Pos[k * 3 + 2]); up[k] = new Vector3((float)s.Nor[k * 3], (float)s.Nor[k * 3 + 1], -(float)s.Nor[k * 3 + 2]); col[k] = new Color((float)s.Col[k * 3], (float)s.Col[k * 3 + 1], (float)s.Col[k * 3 + 2], 1); lies.Add(new Vector4((float)s.Comb[k * 4], (float)s.Comb[k * 4 + 1], -(float)s.Comb[k * 4 + 2], (float)s.Comb[k * 4 + 3])); if (rest) at[k] = new Vector2(v[k].x, Mathf.Round((v[k].z + .25f) / .00025f) + v[k].y + .25f); }
            var t = new int[s.Tri.Count]; for (int k = 0; k < t.Length; k += 3) { t[k] = s.Tri[k]; t[k + 1] = s.Tri[k + 2]; t[k + 2] = s.Tri[k + 1]; } var m = new Mesh { name = name, hideFlags = HideFlags.HideAndDontSave }; if (n > 65000) m.indexFormat = IndexFormat.UInt32; m.vertices = v; m.normals = up; m.colors = col; m.uv = at; m.SetUVs(1, lies); m.triangles = t; m.bounds = new Bounds(new Vector3(0, .12f, 0), new Vector3(.7f, .7f, .7f)); return m;
        }
        // home: the frame in which the hand is; at: where this piece is; bent: a skin with its rest in it; small: short hair, half as many shells will do
        public void Draw(in Matrix4x4 home, Matrix4x4 at, Mesh piece, Furhand h, bool bent = false, bool small = false)
        {
            var to = at.inverse * home; Vector4 Place(double[] p) { var q = to.MultiplyPoint3x4(new Vector3((float)p[0], (float)p[1], -(float)p[2])); return new Vector4(q.x, q.y, q.z, palm); } Vector4 Way(double[] w, double hard) { var q = to.MultiplyVector(new Vector3((float)w[0], (float)w[1], -(float)w[2])); return new Vector4(q.x, q.y, q.z, (float)hard); }
            var over = small ? thin : outer; var list = small ? half : shells; var m = bent ? still : mat; Vector4 hand = Place(h.At), stroke = Way(h.Way, h.Hand), wake = Place(h.WakeAt), wakeway = Way(h.WakeWay, h.Wake); void Fill(MaterialPropertyBlock b) { b.Clear(); b.SetVector(HandId, hand); b.SetVector(StrokeId, stroke); b.SetVector(WakeId, wake); b.SetVector(WakewayId, wakeway); } Fill(props); Fill(over);
            one[0] = at; props.SetVectorArray(ColorId, skin); Graphics.DrawMeshInstanced(piece, 0, m, one, 1, props, ShadowCastingMode.On, true); for (int k = 0; k < list.Length; k++) many[k] = at; over.SetVectorArray(ColorId, list); Graphics.DrawMeshInstanced(piece, 0, m, many, list.Length, over, ShadowCastingMode.Off, true);
        }
        public void Destroy() { foreach (var o in new Object[] { mat, still }) if (o != null) Object.Destroy(o); mat = still = null; }
    }
}
