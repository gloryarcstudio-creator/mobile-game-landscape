// Draws the puddles after the rain (step U83) with Core/Puddles: flat discs (CircleGeometry(.5, 16), 0x6d9fb8, opacity
// .72, no depth writes, over the ground) at each puddle's size and turn, widening as they fill and rippling in the rain.
// The puddles fill and dry here each frame.
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class PuddleView : MonoBehaviour
    {
        public LandView View;

        Mesh disc;
        Material mat;
        readonly Matrix4x4[] m = new Matrix4x4[Puddles.PUD_N];

        void Start()
        {
            var shader = Shader.Find("TerraMir/Puddle");
            if (shader == null) { Debug.LogError("TerraMir: the Puddle shader is missing"); enabled = false; return; }
            var lin = Evening.Lin(Puddles.COLOR);
            mat = new Material(shader) { enableInstancing = true, renderQueue = 3001 };
            mat.SetVector("_Color", new Vector4((float)lin[0], (float)lin[1], (float)lin[2], .72f));   // already linear
            var pool = View.Land.ArtRevision >= 455 ? Shader.Find("TerraMir/Pool") : null; if (pool != null) { mat = new Material(pool) { enableInstancing = true, renderQueue = 3001 }; mat.SetVector("_Color", new Vector4(1, 1, 1, 1)); mat.SetFloat("_Rim", .5f); }      // step U1134
            disc = BarrelView.Disc(.5f, 16);
        }

        static Quaternion Turn(double a) => Quaternion.AngleAxis(-(float)(a * Mathf.Rad2Deg), Vector3.up);   // three.js rotation.y

        void LateUpdate()
        {
            var pd = View.Puddles; var land = View.Land;
            if (pd == null || land == null) return;
            pd.Update(Mathf.Min(Time.deltaTime, .1f));
            bool wet = pd.Wet; double t = Time.time;
            int n = 0;
            foreach (var p in pd.List)
            {
                if (n >= m.Length) break;
                double g = Puddles.Grow(p.S), rip = Puddles.Ripple(wet, t, p.R);
                double x = p.X + TerraMath.Wdx(p.X, p.Z), z = p.Z + TerraMath.Wdz(p.X, p.Z);
                m[n++] = Matrix4x4.TRS(LandView.ToWorld(x, land.StandY(p.X, p.Z) + .014, z), Turn(p.R), new Vector3((float)(p.Sx * g * rip), 1, (float)(p.Sz * g * rip)));
            }
            if (n > 0) Draws.Instanced(disc, 0, mat, m, n, null, ShadowCastingMode.Off, true);
        }
    }
}
