// Step U1112: a lawn that belongs to a model, the ground of the apiary. It was one pale sheet of green amid the living grass of the island. Whoever shapes it tells here which of its corners are sod; over them lies
// a thin sheet of its own that is drawn with the land itself (Runtime/Greens), and so has the grass that grows round it: the jungle's in the jungle, the meadow's in the meadow.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Sods
    {
        public const double OVER = .005;            // so far above the lawn of the model
        [ThreadStatic] static List<(List<double> pos, int from, int to)> heard;
        internal static void Listen() => heard = null;
        // the corners from this one on, all there are
        internal static void Heard(Sculpt m, int from) => (heard ??= new List<(List<double>, int, int)>()).Add((m.Pos, from, m.Count));

        // the sod among these corners: its places, three corners a triangle; null: there is none
        public static List<double> Cut(List<double> pos, List<int> tri)
        {
            var all = heard; heard = null; if (all == null) return null; var r = new List<double>();
            foreach (var (of, from, to) in all) if (ReferenceEquals(of, pos)) for (int t = 0; t + 2 < tri.Count; t += 3) if (tri[t] >= from && tri[t] < to && tri[t + 1] >= from && tri[t + 1] < to && tri[t + 2] >= from && tri[t + 2] < to) for (int q = 0; q < 3; q++) { int k = tri[t + q]; r.Add(pos[k * 3]); r.Add(pos[k * 3 + 1] + OVER); r.Add(pos[k * 3 + 2]); }
            return r.Count == 0 ? null : r;
        }
    }
}
