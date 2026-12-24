using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    // Step U800 (Core/Gait): the models that walk, and how far each animal drawn with them has gone. An animal is known by its turn among those drawn with its model in a frame; when another one has that
    // turn (one went away, say), it is too far from the last place and nothing is counted as a step.
    public static class Gaits
    {
        public static bool Works = true;                       // false: they glide, for a picture before and after
        public static readonly int StepId = Shader.PropertyToID("_Step");
        internal static readonly Dictionary<Mesh, Kept> known = new Dictionary<Mesh, Kept>(); static readonly List<Vector4> marks = new List<Vector4>(); static readonly List<Mesh> gone = new List<Mesh>();

        public sealed class Kept
        {
            internal Gait G; internal readonly List<Gait.Walker> all = new List<Gait.Walker>(); int frame = -1, used; MaterialPropertyBlock one, many; readonly Vector4[] steps = new Vector4[128];
            Vector4 Next(in Matrix4x4 m)
            {
                if (frame != Time.frameCount) { frame = Time.frameCount; used = 0; } if (used == all.Count) all.Add(new Gait.Walker()); var w = all[used++];
                float size = Mathf.Sqrt(m.m01 * m.m01 + m.m11 * m.m11 + m.m21 * m.m21); w.Step(m.m03, m.m23, G.Side ? m.m00 : -m.m02, G.Side ? m.m20 : -m.m22, size, G.Long, Time.deltaTime); return new Vector4((float)w.Turn, (float)w.Reach, (float)w.Lift, 0);
            }
            // the block to draw these places with: the drawing's own one, with the steps put in, or one of the steps alone (an array in a block keeps the length it first had: always the same one)
            public MaterialPropertyBlock Step(Matrix4x4[] at, int n, MaterialPropertyBlock props) { if (n > steps.Length) return props; for (int k = 0; k < n; k++) steps[k] = Next(at[k]); return Told(props); }
            public MaterialPropertyBlock Step(List<Matrix4x4> at, MaterialPropertyBlock props) { if (at.Count > steps.Length) return props; for (int k = 0; k < at.Count; k++) steps[k] = Next(at[k]); return Told(props); }
            public MaterialPropertyBlock Step(in Matrix4x4 at, MaterialPropertyBlock props) { if (props == null) props = one ??= new MaterialPropertyBlock(); props.SetVector(StepId, Next(at)); return props; }
            MaterialPropertyBlock Told(MaterialPropertyBlock props) { if (props == null) props = many ??= new MaterialPropertyBlock(); props.SetVectorArray(StepId, steps); return props; }
        }

        public static Kept Of(Mesh m) => Works && m != null && known.TryGetValue(m, out var k) ? k : null;
        public static void Learn(Mesh m, BuildingMesh b)
        {
            if (known.ContainsKey(m)) return; var p = new float[b.N * 3]; for (int k = 0; k < b.N; k++) { b.World(k, out double x, out double y, out double z); p[k * 3] = (float)x; p[k * 3 + 1] = (float)y; p[k * 3 + 2] = (float)z; }
            var g = Gait.Of(b.Type, p); if (g == null) return; known[m] = new Kept { G = g }; Mark(m);
        }
        // the corners of a model that was made or made anew get to know their legs (z mirrored, as everywhere)
        public static void Mark(Mesh m)
        {
            if (!known.TryGetValue(m, out var k)) return; var v = m.vertices; marks.Clear(); float ax = k.G.Side ? 1 : 0, az = k.G.Side ? 0 : -1;
            foreach (var p in v) { double w = k.G.Mark(p.x, p.y, -p.z, out double turn); marks.Add(w > 0 ? new Vector4((float)w, (float)turn, ax, az) : Vector4.zero); } m.SetUVs(1, marks);
        }
        public static void Forget() { gone.Clear(); foreach (var m in known.Keys) if (m == null) gone.Add(m); foreach (var m in gone) known.Remove(m); }
    }
}
