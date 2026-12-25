// Step U874 (Core/Answer, Core/Calls, Core/Shedding): the valley answers the finger. Draws moves whatever stands at the touched place for a second, a tree lets some leaves fall, an animal
// gives its voice, a resident greets. A tree or an animal is drawn in many ways in many views, so the movement is laid over all of them in the one place they go through.
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    [DefaultExecutionOrder(-40)]
    public sealed class AnswerView : MonoBehaviour
    {
        public static AnswerView Now { get; private set; }
        public LandView View;
        readonly Answer answer = new Answer(); readonly Shedding leaves = new Shedding(); bool follows; double foot;
        Mesh leaf; Material mat; readonly Matrix4x4[] at = new Matrix4x4[Shedding.MAX]; readonly Vector4[] tint = new Vector4[Shedding.MAX]; static readonly int ColorId = Shader.PropertyToID("_Color");

        void Awake() => Now = this;
        void OnDestroy() { if (Now == this) Now = null; Draws.Stir(null); }

        static double Ground(LandShape land, double x, double z) => System.Math.Max(land.StandY(x, z), LandShape.WATER);
        static SoundView Heard => SoundView.Now != null && SoundView.Now.On ? SoundView.Now : null;

        // what stands on a cell: a tree, a bush, a stone, a decoration
        public void Place(int c)
        {
            var land = View.Land; if (land.ArtRevision < 455) return; double px = c % land.W + .5, pz = c / land.W + .5, x = px + TerraMath.Wdx(px, pz), z = pz + TerraMath.Wdz(px, pz), y = land.CurY[c]; int t = land.Obj[c]; follows = false;
            bool tree = t == Flora.T_TREE || t == Flora.T_ORCHARD, bush = t == Flora.T_BUSH || t == Flora.T_BUSH_EMPTY || t == Flora.T_FRUIT;
            if (t == Flora.T_BOULDER) { Heard?.Voice("Stone"); return; }
            answer.Begin(tree ? Answer.How.Sway : bush ? Answer.How.Shiver : Answer.How.Give, x, y, z, tree ? 1.1 : .9); if (!tree && !bush) return;
            string kind = t == Flora.T_ORCHARD ? "blossom" : Flora.TreeZone(c, land.W, land.ArtRevision); if (tree && View.Folk.GrowS[c] < .6) return; leaves.Shed(kind, x, z, y, tree ? 1.45 : .45, tree ? 9 : 4); Heard?.Voice("Tree", tree ? 1 : 1.25);
        }

        // an animal, or whatever else the notebook knows: only animals have a voice, and only they hop
        public void Sight()
        {
            var t = View.Touch; if (t == null || t.K < 0 || View.Land.ArtRevision < 455) return; string key = View.Notebook.List[t.K].k; if (!Calls.Has(key)) return; if (Heard != null) Heard.Call(key);
            double size = System.Math.Max(.1, t.Size); foot = size * .4; follows = true; answer.Begin(Answer.How.Hop, t.X, t.Y - foot, t.Z, size);
        }

        public void House(Building b) { if (View.Land.ArtRevision >= 455 && b.Done && !b.Ruin && b.Pop < 0) b.Pop = .55; }
        public void Greet(int who, bool child) { if (View.Land.ArtRevision >= 455) Heard?.Greet(who, child); }

        void Update()
        {
            float dt = Mathf.Min(Time.deltaTime, .1f); if (answer.On) { answer.Update(dt); if (follows) { var t = View.Touch; if (t == null || t.K < 0) answer.Stop(); else { answer.X = t.X; answer.Y = t.Y - foot; answer.Z = t.Z; } } } Draws.Stir(answer.On ? answer : null);
            if (leaves.List.Count == 0) return; leaves.Update(dt, View.Land.StandY); if (leaf == null) Make(); int n = 0;
            foreach (var q in leaves.List)
            {
                float a = (float)(q.Turn + (q.Down < 0 ? q.T * 1.7 : 0)) * Mathf.Rad2Deg, tilt = q.Down < 0 ? 38 * Mathf.Sin((float)(q.T * 2.6 + q.Phase)) : 5; at[n] = Matrix4x4.TRS(LandView.ToWorld(q.X, q.Y, q.Z), Quaternion.Euler(tilt, a, tilt * .6f), Vector3.one * (float)System.Math.Max(.001, q.Size * q.Scale)); tint[n++] = new Vector4(q.R, q.G, q.B, 1);
            }
            if (mat != null && n > 0) Draws.Coloured(leaf, mat, at, tint, n, ColorId, ShadowCastingMode.Off, true);
        }

        // a leaf: two halves a little raised, seen from both sides
        void Make()
        {
            var s = Shader.Find("TerraMir/SmoothTint"); if (s != null) mat = new Material(s) { enableInstancing = true }; const float L = .055f, W = .026f, H = .010f;
            var v = new[] { new Vector3(0, 0, -L), new Vector3(W, H, -.1f * L), new Vector3(0, 0, L), new Vector3(-W, H, -.1f * L) }; var all = new Vector3[8]; var nor = new Vector3[8]; var col = new Color[8];
            for (int k = 0; k < 8; k++) { all[k] = v[k % 4]; nor[k] = Vector3.up; col[k] = Color.white; }
            leaf = new Mesh { name = "Leaf", vertices = all, normals = nor, colors = col, triangles = new[] { 0, 2, 1, 0, 3, 2, 4, 5, 6, 4, 6, 7 } }; leaf.RecalculateBounds();
        }
    }
}
