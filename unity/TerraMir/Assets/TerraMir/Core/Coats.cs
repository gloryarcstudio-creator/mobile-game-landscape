// Step U768: the pattern of a coat. On the page a giraffe has fourteen flat brown discs, a lynx five square plates on her back, a jaguar and a leopard black balls stuck in, and a boar's piglet five thin
// shells in each other that show through as ragged stripes. Here those parts are left out and the pattern lies on the coat itself: the giraffe's patches fill the whole body and the neck with light lines
// between them, the big cats have rosettes, the lynx small spots, the piglet even stripes from the shoulders to the tail. The bodies stay as they are; lengths as in the models.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Coats
    {
        enum Kind { Net, Rose, Spot }
        // a pattern on a ball drawn long: its middle, its halves; how far its marks are from each other, how wide the line between them is, their widest half; where it goes (a place on the ball, each -1 to 1)
        sealed class Cover { public Kind What; public double[] O, H; public double Far, Gap, Most; public Func<double[], bool> On; public double[] Tone; }
        sealed class Coat
        {
            public Cover[] Covers = new Cover[0]; public Func<Sculpt.Part, bool> Gone = _ => false; public double[] From, To;      // which parts are left out; a colour of the fur and what it becomes
            public double[] O, H; public double[][] Stripes;                                                                     // stripes along z over the ball O, H: how far down the side (degrees), half the width, the colour
        }
        static double[] C(params double[] c) => c;
        static readonly double[] BROWN = { .30, .115, .03 }, BLACK = { .025, .014, .008 }, SAND = { .76, .46, .11 }, CREAM = { .84, .60, .27 };
        static bool Dark(Sculpt.Part q) => q.Col[0] < .05 && q.Col[1] < .03;
        static double Wide(Sculpt.Part q) => Math.Max(q.Half(0), Math.Max(q.Half(1), q.Half(2)));
        static readonly Dictionary<string, Coat> THESE = new Dictionary<string, Coat>
        {
            ["grf_body"] = new Coat { Gone = q => q.Col[0] > .2 && q.Col[0] < .3 && Math.Min(q.Half(1), q.Half(2)) < .008, From = SAND, To = CREAM, Covers = new[] { new Cover { What = Kind.Net, O = C(0, .68, 0), H = C(.198, .109, .1), Far = .056, Gap = .0085, Most = 9, On = u => u[1] > -.80 && u[0] > -.96, Tone = BROWN } } },
            ["grf_neck"] = new Coat { Gone = q => q.Col[0] > .2 && q.Col[0] < .3 && q.Half(2) < .008, From = SAND, To = CREAM, Covers = new[] { new Cover { What = Kind.Net, O = C(0, .3, 0), H = C(.05, .35, .045), Far = .040, Gap = .0065, Most = 9, On = u => u[1] > -.86 && u[1] < .76, Tone = BROWN } } },
            ["grf_leg"] = new Coat { From = SAND, To = CREAM },
            ["lynx"] = new Coat { Gone = q => q.Half(1) < .003 && q.Lo[1] > .11, Covers = new[] { new Cover { What = Kind.Spot, O = C(0, .085, 0), H = C(.036, .0335, .0785), Far = .0165, Most = .0052, On = u => u[1] > -.15 && u[2] < .50, Tone = C(.12, .07, .035) } } },
            ["jgr_body"] = new Coat { Gone = q => Dark(q) && Wide(q) < .03, Covers = new[] { new Cover { What = Kind.Rose, O = C(0, .3, 0), H = C(.15, .13, .37), Far = .064, Most = .027, On = u => u[1] > -.42, Tone = BLACK } } },
            ["leo_body"] = new Coat { Gone = q => Dark(q) && Wide(q) > .008 && q.Hi[0] < .13, Covers = new[] { new Cover { What = Kind.Rose, O = C(0, .07, 0), H = C(.15, .05, .055), Far = .026, Most = .0108, On = u => u[1] > -.35 && u[0] < .72, Tone = BLACK } } },
            ["brd_body"] = new Coat { Gone = q => q.Half(0) < .0045 && q.Half(2) > .03, O = C(0, .028, .035), H = C(.024, .024, .0405), Stripes = new[] { C(0, .0036, .05, .02, .01), C(20, .0022, .80, .60, .32), C(38, .0026, .05, .02, .01), C(55, .0022, .80, .60, .32) } },
        };
        public static bool Is(string type) => THESE.ContainsKey(type);

        // p, c: the model corner after corner; tint: its colours as they become; rest and the others: as in Fowl
        public static bool Dress(string type, float[] p, float[] c, float[] tint, List<int> rest, List<double> pos, List<double> nor, List<double> col, List<int> tri)
        {
            if (!THESE.TryGetValue(type, out var coat)) return false; var m = new Sculpt(pos, nor, col, tri); var parts = Sculpt.Split(p, c); foreach (var q in parts) if (!coat.Gone(q)) rest.AddRange(q.At); rest.Sort();
            for (int k = 0; k + 2 < c.Length; k += 3) { bool fur = coat.From != null; for (int i = 0; i < 3 && fur; i++) fur = Math.Abs(c[k + i] - coat.From[i]) < .02; for (int i = 0; i < 3; i++) tint[k + i] = fur ? (float)coat.To[i] : c[k + i]; }
            foreach (var v in coat.Covers) Lay(m, v, Find(p, parts, v.O, v.H)); if (coat.Stripes == null) return true; var ball = Find(p, parts, coat.O, coat.H); foreach (var s in coat.Stripes) foreach (int side in new[] { 1, -1 }) if (s[0] > 0 || side > 0) Stripe(m, ball, coat.H[0], s[0] * side * Math.PI / 180, s[1], C(s[2], s[3], s[4])); return true;
        }

        // the ball drawn long as it is in the model, also a slanting one: its corners o + L u, u a place on a plain ball; back: what undoes L
        sealed class Ball
        {
            public double[] O; public double[,] L, Back;
            public double[] At(double[] u) => C(O[0] + L[0, 0] * u[0] + L[0, 1] * u[1] + L[0, 2] * u[2], O[1] + L[1, 0] * u[0] + L[1, 1] * u[1] + L[1, 2] * u[2], O[2] + L[2, 0] * u[0] + L[2, 1] * u[1] + L[2, 2] * u[2]);
            double[] Undo(double x, double y, double z) => Sculpt.Unit(C(Back[0, 0] * x + Back[0, 1] * y + Back[0, 2] * z, Back[1, 0] * x + Back[1, 1] * y + Back[1, 2] * z, Back[2, 0] * x + Back[2, 1] * y + Back[2, 2] * z));
            public double[] Onto(double[] p) => Undo(p[0] - O[0], p[1] - O[1], p[2] - O[2]);           // the place nearest to p
            public double[] Way(double[] u) => Undo(u[0], u[1], u[2]);                                  // the way out there
        }
        // the part of the model that has this middle and these halves. Its corners lie evenly on a plain ball that was drawn long, so the mean of their squares tells how
        static Ball Find(float[] p, List<Sculpt.Part> all, double[] o, double[] h)
        {
            Sculpt.Part best = null; double least = 1e9; foreach (var q in all) { if (q.Faces < 20) continue; double off = 0; for (int i = 0; i < 3; i++) off += Math.Abs(q.Mid(i) - o[i]) + Math.Abs(q.Half(i) - h[i]); if (off < least) { least = off; best = q; } }
            var seen = new HashSet<(int, int, int)>(); var s = new double[3, 3]; var mid = C(best.Mid(0), best.Mid(1), best.Mid(2)); foreach (int k in best.At) { var d = C(p[k * 3] - mid[0], p[k * 3 + 1] - mid[1], p[k * 3 + 2] - mid[2]); if (!seen.Add(((int)Math.Round(d[0] * 1e4), (int)Math.Round(d[1] * 1e4), (int)Math.Round(d[2] * 1e4)))) continue; for (int i = 0; i < 3; i++) for (int j = 0; j < 3; j++) s[i, j] += 3 * d[i] * d[j]; }
            double big = (s[0, 0] + s[1, 1] + s[2, 2]) / 3, size = Math.Sqrt(big / seen.Count); double[,] y = new double[3, 3], z = { { 1, 0, 0 }, { 0, 1, 0 }, { 0, 0, 1 } }; for (int i = 0; i < 3; i++) for (int j = 0; j < 3; j++) y[i, j] = s[i, j] / big;
            for (int n = 0; n < 16; n++) { var a = Turned(y); var b = Turned(z); for (int i = 0; i < 3; i++) for (int j = 0; j < 3; j++) { y[i, j] = (y[i, j] + b[i, j]) / 2; z[i, j] = (z[i, j] + a[i, j]) / 2; } }      // the root of s and what undoes it, nearer at each step
            for (int i = 0; i < 3; i++) for (int j = 0; j < 3; j++) y[i, j] *= size; return new Ball { O = mid, L = y, Back = z };
        }
        static double[,] Turned(double[,] m)
        {
            var r = new double[3, 3]; for (int i = 0; i < 3; i++) for (int j = 0; j < 3; j++) { int a = (j + 1) % 3, b = (j + 2) % 3, c = (i + 1) % 3, d = (i + 2) % 3; r[i, j] = m[a, c] * m[b, d] - m[a, d] * m[b, c]; }
            double det = m[0, 0] * r[0, 0] + m[0, 1] * r[1, 0] + m[0, 2] * r[2, 0]; for (int i = 0; i < 3; i++) for (int j = 0; j < 3; j++) r[i, j] /= det; return r;
        }
        static double Off(double[] a, double[] b) { double x = a[0] - b[0], y = a[1] - b[1], z = a[2] - b[2]; return Math.Sqrt(x * x + y * y + z * z); }

        // the middles of the marks, thrown one after the other and kept where no other is near
        static List<double[]> Seeds(Cover v, Ball ball)
        {
            var r = new List<double[]>(); double most = Math.Max(v.H[0], Math.Max(v.H[1], v.H[2])); uint dice = 7681; double Next() { dice = dice * 1664525 + 1013904223; return (dice >> 8) / 16777216.0; }
            for (int k = 0; k < 6000; k++)
            {
                double y = 2 * Next() - 1, w = 2 * Math.PI * Next(), s = Math.Sqrt(1 - y * y), cs = s * Math.Cos(w), sn = s * Math.Sin(w); var u = v.H[0] == most ? C(y, cs, sn) : v.H[1] == most ? C(cs, y, sn) : C(cs, sn, y);
                var p = ball.At(u); bool free = true; foreach (var q in r) if (Off(p, q) < v.Far) { free = false; break; } if (free) r.Add(p);
            }
            return r;
        }

        static void Lay(Sculpt m, Cover v, Ball ball)
        {
            var all = Seeds(v, ball); double lift = Math.Min(v.H[0], Math.Min(v.H[1], v.H[2])) * .014; for (int n = 0; n < all.Count; n++)
            {
                var p = all[n]; var u = ball.Onto(p); if (!v.On(u)) continue; var up = ball.Way(u); var a = Sculpt.Unit(Rounding.Cross(Math.Abs(up[1]) < .8 ? C(0, 1, 0) : C(1, 0, 0), up)); var b = Rounding.Cross(up, a); double tone = .82 + .36 * Sculpt.Dice(n, 1.3), size = .75 + .25 * Sculpt.Dice(n, 5.9);
                double[] Spot(double w, double far, out double[] way) { double x = Math.Cos(w) * far, y = Math.Sin(w) * far; way = ball.Onto(C(p[0] + a[0] * x + b[0] * y, p[1] + a[1] * x + b[1] * y, p[2] + a[2] * x + b[2] * y)); return ball.At(way); }
                int Put(double w, double far, double high, double light, double[] color) { var q = Spot(w, far, out var on); var g = ball.Way(on); return m.Corner(C(q[0] + g[0] * high, q[1] + g[1] * high, q[2] + g[2] * high), g, color, light); }
                int N = v.What == Kind.Net ? 16 : v.What == Kind.Rose ? 12 : 8; var edge = new double[N]; for (int k = 0; k < N; k++)
                {
                    double w = 2 * Math.PI * k / N; if (v.What != Kind.Net) { edge[k] = v.Most * size * (.84 + .32 * Sculpt.Dice(n * 31 + k, 2.2)); continue; }
                    double far = 0, step = v.Far * .05; while (far < v.Far * 1.1) { var q = Spot(w, far + step, out _); double own = Off(q, p), next = 1e9; foreach (var o in all) if (o != p) next = Math.Min(next, Off(q, o)); if (next - own < v.Gap) break; far += step; } edge[k] = Math.Max(far, step);
                }
                var round = new double[N]; for (int k = 0; k < N; k++) round[k] = v.What == Kind.Net ? Math.Min(edge[k], .25 * edge[(k + N - 1) % N] + .5 * edge[k] + .25 * edge[(k + 1) % N]) * (.95 + .07 * Sculpt.Dice(n * 17 + k, 4.4)) : edge[k];
                if (v.What == Kind.Rose) Rose(m, Put, round, lift, n); else Patch(m, Put, round, lift, tone, v.Tone);
            }
        }
        // a mark with a soft edge that goes under the fur
        static void Patch(Sculpt m, Func<double, double, double, double, double[], int> put, double[] edge, double lift, double tone, double[] color)
        {
            int n = edge.Length, mid = put(0, 0, lift, tone, color), first = m.Count; double[] ring = { .6, .93, 1.02 }, high = { 1, .7, -.8 }, light = { 1, .9, .8 };
            for (int r = 0; r < 3; r++) for (int k = 0; k < n; k++) put(2 * Math.PI * k / n, edge[k] * ring[r], lift * high[r], tone * light[r], color);
            for (int k = 0; k < n; k++) { int o = (k + 1) % n; m.Face(mid, first + k, first + o); for (int r = 0; r < 2; r++) { int q = first + r * n; m.Face(q + k, q + n + k, q + n + o); m.Face(q + k, q + n + o, q + o); } }
        }
        // a ring of dark blots, open in two or three places, round a darker middle
        static void Rose(Sculpt m, Func<double, double, double, double, double[], int> put, double[] edge, double lift, int seed)
        {
            int n = edge.Length; var small = new double[8]; for (int k = 0; k < 8; k++) small[k] = edge[k * n / 8] * .60; Patch(m, put, small, lift * .6, 1, C(.42, .16, .025)); int gaps = 2 + (int)(Sculpt.Dice(seed, 9.1) * 2), from = (int)(Sculpt.Dice(seed, 6.3) * n); var open = new bool[n]; for (int g = 0; g < gaps; g++) open[(from + g * n / gaps + (int)(Sculpt.Dice(seed, g + .5) * 2)) % n] = true;
            for (int k = 0; k < n; k++)
            {
                if (!open[k]) continue; int run = 1; while (!open[(k + run) % n]) run++; int first = m.Count; for (int i = 0; i <= run; i++) { double w = 2 * Math.PI * (k + (i == 0 ? .35 : i == run ? run - .35 : i)) / n, far = edge[(k + i) % n], half = far * (i == 0 || i == run ? .05 : .20 + .10 * Sculpt.Dice(seed * 7 + k + i, 8.2)); put(w, far * .80 + half, -lift * .6, 1, BLACK); put(w, far * .80, lift, 1, BLACK); put(w, far * .80 - half, -lift * .1, 1, BLACK); }
                for (int i = 0; i < run; i++) for (int r = 0; r < 2; r++) { int q = first + i * 3 + r; m.Face(q, q + 3, q + 1); m.Face(q + 3, q + 4, q + 1); }
            }
        }
        // from the shoulders to the tail
        static void Stripe(Sculpt m, Ball ball, double thick, double down, double wide, double[] color)
        {
            const int ALONG = 12; double lift = thick * .02; double[] across = { -1.1, -.8, 0, .8, 1.1 }, high = { -1, .8, 1, .8, -1 }; int first = m.Count; for (int k = 0; k <= ALONG; k++)
            {
                double s = k / (double)ALONG, a = (-66 + 132 * s) * Math.PI / 180, w = wide * Math.Sqrt(Math.Max(.03, 1 - Math.Pow(2 * s - 1, 4))) * (.9 + .2 * Sculpt.Dice(k, down)); for (int e = 0; e < 5; e++) { double b = down + across[e] * w / (thick * Math.Cos(a)); double[] u = { Math.Sin(b) * Math.Cos(a), Math.Cos(b) * Math.Cos(a), Math.Sin(a) }, g = ball.Way(u), at = ball.At(u); m.Corner(C(at[0] + g[0] * lift * high[e], at[1] + g[1] * lift * high[e], at[2] + g[2] * lift * high[e]), g, color); }
            }
            for (int k = 0; k < ALONG; k++) for (int e = 0; e < 4; e++) { int q = first + k * 5 + e; m.Face(q, q + 5, q + 1); m.Face(q + 5, q + 6, q + 1); }
        }
    }
}
