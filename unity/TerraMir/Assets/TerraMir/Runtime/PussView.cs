// Step U1275: the cat that is stroked, with its coat (scene: Core/Pusslife, hair: Core/Pussfur, shader TerraMir/Fur): the skin and, over it, shells of it cut up into hairs, which a finger presses down and combs. What has no hair, the eyes, the nose, the whiskers, is the scene's own.
using System.Collections.Generic;
using System.Threading.Tasks;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    sealed class PussView
    {
        const int SHELLS = 15, FEW = 10, SIDE = 512, MANY = 120; const float TILE = .150f, PALM = .025f;
        sealed class Coat { public Task<Pussskin[]> Work; public readonly Mesh[] Pieces = new Mesh[Herds.PUSSPIECES]; public Mesh Tail; public double[] Comb; public Vector3[] V, N; public readonly List<Vector4> Lies = new List<Vector4>(); public bool Ready => Tail != null; }
        static readonly int ColorId = Shader.PropertyToID("_Color"), HandId = Shader.PropertyToID("_Hand"), StrokeId = Shader.PropertyToID("_Stroke"), WakeId = Shader.PropertyToID("_Wake"), WakewayId = Shader.PropertyToID("_Wakeway");
        readonly Coat[] coats = new Coat[Purring.CATS]; Task<byte[]> strands; Texture2D hairs; Material mat; MaterialPropertyBlock props, outer; bool none; readonly Matrix4x4[] one = new Matrix4x4[1], many = new Matrix4x4[SHELLS]; Vector4[] shells; readonly Vector4[] skin = { Vector4.zero }; readonly double[] pos = new double[(Herds.TAILS * Herds.TAILW + 1) * 3], nor = new double[(Herds.TAILS * Herds.TAILW + 1) * 3];

        static Mesh Made(string name, Pussskin s, List<Vector4> lies)
        {
            int n = s.Comb.Length / 4; var v = new Vector3[n]; var up = new Vector3[n]; var col = new Color[n]; lies.Clear(); for (int k = 0; k < n; k++) { v[k] = new Vector3((float)s.Pos[k * 3], (float)s.Pos[k * 3 + 1], -(float)s.Pos[k * 3 + 2]); up[k] = new Vector3((float)s.Nor[k * 3], (float)s.Nor[k * 3 + 1], -(float)s.Nor[k * 3 + 2]); col[k] = new Color((float)s.Col[k * 3], (float)s.Col[k * 3 + 1], (float)s.Col[k * 3 + 2], 1); lies.Add(new Vector4((float)s.Comb[k * 4], (float)s.Comb[k * 4 + 1], -(float)s.Comb[k * 4 + 2], (float)s.Comb[k * 4 + 3])); }
            var t = new int[s.Tri.Count]; for (int k = 0; k < t.Length; k += 3) { t[k] = s.Tri[k]; t[k + 1] = s.Tri[k + 2]; t[k + 2] = s.Tri[k + 1]; } var m = new Mesh { name = name, hideFlags = HideFlags.HideAndDontSave }; if (n > 65000) m.indexFormat = IndexFormat.UInt32; m.vertices = v; m.normals = up; m.colors = col; m.uv = new Vector2[n]; m.SetUVs(1, lies); m.triangles = t; m.bounds = new Bounds(new Vector3(0, .08f, 0), new Vector3(.4f, .4f, .4f)); return m;
        }
        // the coat of this cat, shaped on another thread; false: not there yet
        public bool Ready(int cat)
        {
            if (none) return false; if (mat == null) { var fur = Shader.Find("TerraMir/Fur"); if (fur == null) { none = true; return false; } strands = Distant.Beside ? Task.Run(() => Herds.Pussstrands(SIDE, MANY)) : Task.FromResult(Herds.Pussstrands(SIDE, MANY)); mat = new Material(fur) { hideFlags = HideFlags.HideAndDontSave, enableInstancing = true }; mat.SetFloat("_Tiles", 1 / TILE); props = new MaterialPropertyBlock(); outer = new MaterialPropertyBlock();      /* an array in such a block keeps its first length */ int n = Application.isMobilePlatform ? FEW : SHELLS; shells = new Vector4[n]; for (int k = 0; k < n; k++) shells[k] = new Vector4((k + 1f) / n, 0, 0, 0); }
            if (hairs == null) { if (!strands.IsCompleted) return false; if (strands.Status != TaskStatus.RanToCompletion) { none = true; Debug.LogError("TerraMir: the hairs were not painted: " + strands.Exception?.InnerException?.Message); return false; } var from = strands.Result; var px = new Color32[from.Length / 4]; for (int k = 0; k < px.Length; k++) px[k] = new Color32(from[k * 4], from[k * 4 + 1], from[k * 4 + 2], from[k * 4 + 3]); hairs = new Texture2D(SIDE, SIDE, TextureFormat.RGBA32, true, true) { name = "Hairs", hideFlags = HideFlags.HideAndDontSave, wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Trilinear }; hairs.SetPixels32(px); hairs.Apply(true, true); mat.mainTexture = hairs; }
            var c = coats[cat] ??= new Coat(); if (c.Ready) return true; if (c.Work == null) { System.Func<Pussskin[]> make = () => { var all = new Pussskin[Herds.PUSSPIECES + 1]; for (int k = 0; k < Herds.PUSSPIECES; k++) all[k] = Herds.Pusscoat(k, cat); all[Herds.PUSSPIECES] = Herds.Pusstail(cat); return all; }; c.Work = Distant.Beside ? Task.Run(make) : Task.FromResult(make()); }
            if (!c.Work.IsCompleted) return false; if (c.Work.Status != TaskStatus.RanToCompletion) { none = true; Debug.LogError("TerraMir: the cat was not shaped: " + c.Work.Exception?.InnerException?.Message); return false; } var done = c.Work.Result; for (int k = 0; k < Herds.PUSSPIECES; k++) c.Pieces[k] = Made("Cat " + cat + " " + k, done[k], c.Lies); var tail = done[Herds.PUSSPIECES]; c.Comb = tail.Comb; c.V = new Vector3[c.Comb.Length / 4]; c.N = new Vector3[c.V.Length]; c.Tail = Made("Cat's tail " + cat, tail, c.Lies); c.Tail.MarkDynamic(); c.Work = null; return true;
        }

        public void Draw(Pusslife life)
        {
            if (!life.On || !Ready(life.Cat)) return; var c = coats[life.Cat]; var home = Boatcloth.ThreeM(life.Home); mat.SetFloat("_Sheen", life.Cat == 2 ? 1.5f : 1); Herds.Pussbend(life.Tail, pos, nor, c.Comb); for (int k = 0; k < c.V.Length; k++) { c.V[k] = new Vector3((float)pos[k * 3], (float)pos[k * 3 + 1], -(float)pos[k * 3 + 2]); c.N[k] = new Vector3((float)nor[k * 3], (float)nor[k * 3 + 1], -(float)nor[k * 3 + 2]); c.Lies[k] = new Vector4((float)c.Comb[k * 4], (float)c.Comb[k * 4 + 1], -(float)c.Comb[k * 4 + 2], (float)c.Comb[k * 4 + 3]); } c.Tail.vertices = c.V; c.Tail.normals = c.N; c.Tail.SetUVs(1, c.Lies);
            One(life, home, home, c.Tail); One(life, home, Boatcloth.ThreeM(life.Body), c.Pieces[Herds.PUSSBODY]); for (int k = 0; k < 2; k++) { One(life, home, Boatcloth.ThreeM(life.Leg(k)), c.Pieces[Herds.PUSSLEG]); One(life, home, Boatcloth.ThreeM(life.Ear(k)), c.Pieces[k == 0 ? Herds.PUSSEARL : Herds.PUSSEARR]); One(life, home, Boatcloth.ThreeM(life.Lid(k)), c.Pieces[Herds.PUSSLIDU]); One(life, home, Boatcloth.ThreeM(life.Lid(k + 2)), c.Pieces[Herds.PUSSLIDD]); } One(life, home, Boatcloth.ThreeM(life.Head), c.Pieces[Herds.PUSSHEAD]);
        }
        void One(Pusslife life, in Matrix4x4 home, Matrix4x4 at, Mesh piece)
        {
            var to = at.inverse * home; Vector4 Place(double[] p) { var q = to.MultiplyPoint3x4(new Vector3((float)p[0], (float)p[1], -(float)p[2])); return new Vector4(q.x, q.y, q.z, PALM); } Vector4 Way(double[] w, double hard) { var q = to.MultiplyVector(new Vector3((float)w[0], (float)w[1], -(float)w[2])); return new Vector4(q.x, q.y, q.z, (float)hard); }
            Vector4 hand = Place(life.At1), stroke = Way(life.Way, life.Hand), wake = Place(life.WakeAt), wakeway = Way(life.WakeWay, life.Wake); foreach (var b in new[] { props, outer }) { b.Clear(); b.SetVector(HandId, hand); b.SetVector(StrokeId, stroke); b.SetVector(WakeId, wake); b.SetVector(WakewayId, wakeway); } one[0] = at; props.SetVectorArray(ColorId, skin); Graphics.DrawMeshInstanced(piece, 0, mat, one, 1, props, ShadowCastingMode.On, true);
            for (int k = 0; k < shells.Length; k++) many[k] = at; outer.SetVectorArray(ColorId, shells); Graphics.DrawMeshInstanced(piece, 0, mat, many, shells.Length, outer, ShadowCastingMode.Off, true);
        }
        public void Destroy() { foreach (var c in coats) if (c != null) { foreach (var m in c.Pieces) if (m != null) Object.Destroy(m); if (c.Tail != null) Object.Destroy(c.Tail); } foreach (var o in new Object[] { hairs, mat }) if (o != null) Object.Destroy(o); }
    }
}
