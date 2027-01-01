// Step U1252: the ways over the boards of a place for many (Core/Squarelife): points joined by lines. The first points are the gates, the last ones the places where somebody stands or sits; a way goes neither over another gate nor
// over somebody's place.
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Waymap
    {
        readonly List<double[]> at; readonly List<int[]> joined = new List<int[]>(); readonly int gates; int places = int.MaxValue;
        public Waymap(double[][] gates) { at = new List<double[]>(gates); this.gates = gates.Length; }
        // points one after another, each joined to the one before it; returns the first one's number
        public int Line(params double[][] points) { int from = at.Count; for (int k = 0; k < points.Length; k++) { at.Add(points[k]); if (k > 0) Join(from + k - 1, from + k); } return from; }
        public void Join(int a, int b) => joined.Add(new[] { a, b });
        // from here on come the places; each is joined to the point it is reached from
        public void Place(double[] where, int from) { if (places == int.MaxValue) places = at.Count; at.Add(where); Join(from, at.Count - 1); }
        // the shortest way from a gate to a place (the first is 0), its end included, and how long it is
        public double[][] Way(int gate, int place, out double far)
        {
            int n = at.Count, to = places + place; var d = new double[n]; var from = new int[n]; var done = new bool[n]; for (int k = 0; k < n; k++) { d[k] = 1e9; from[k] = -1; } d[gate] = 0; for (; ; )
            {
                int next = -1; for (int k = 0; k < n; k++) if (!done[k] && d[k] < 1e9 && (next < 0 || d[k] < d[next])) next = k; if (next < 0 || next == to) break; done[next] = true; if (next < gates && next != gate || next >= places) continue;
                foreach (var j in joined) { if (j[0] != next && j[1] != next) continue; int q = j[0] == next ? j[1] : j[0]; double x = at[next][0] - at[q][0], z = at[next][1] - at[q][1], l = d[next] + System.Math.Sqrt(x * x + z * z); if (l < d[q]) { d[q] = l; from[q] = next; } }
            }
            far = d[to]; var L = new List<double[]>(); for (int k = to; k >= 0; k = from[k]) L.Insert(0, at[k]); return L.ToArray();
        }
    }
}
