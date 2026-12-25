// Math helpers ported one to one from the HTML5 prototype (prototype/landscape.html).
// The prototype computes in double precision, so this port does too; results are cast to float only where
// the prototype stores them in a Float32Array.
using System;

namespace TerraMir.Core
{
    public static class TerraMath
    {
        // step U863: two numbers packed into one long meet in the same place of a dictionary again and again (its two halves are laid over each other there): thousands of edges of a model took a second to
        // look up. Multiplied so, every number keeps its own value and they lie apart.
        public static long Apart(long k) => unchecked(k * -7046029254386353131L);

        public static double Clamp(double v, double a, double b) => v < a ? a : (v > b ? b : v);
        public static int Clamp(int v, int a, int b) => v < a ? a : (v > b ? b : v);
        public static double Lerp(double a, double b, double t) => a + (b - a) * t;

        // Math.hypot(a, b) to the last bit as V8 computes it (scaled by the larger, Kahan-summed squares): sqrt(a² + b²) can
        // differ in its last bit, and that flips a test like the boars' trail step (two steps of .015 against .03)
        public static double JsHypot(double a, double b)
        {
            double x = Math.Abs(a), y = Math.Abs(b), max = x > y ? x : y;
            if (double.IsInfinity(max)) return double.PositiveInfinity;
            if (double.IsNaN(x) || double.IsNaN(y)) return double.NaN;
            if (max == 0) return 0;
            double sum = 0, comp = 0;
            double n = x / max, s = n * n - comp, p = sum + s; comp = (p - sum) - s; sum = p;
            n = y / max; s = n * n - comp; p = sum + s; sum = p;
            return Math.Sqrt(sum) * max;
        }

        // Math.hypot(a, b, c), as V8 computes it (Kahan sum of the squares scaled by the largest)
        public static double JsHypot(double a, double b, double c)
        {
            double x = Math.Abs(a), y = Math.Abs(b), z = Math.Abs(c), max = Math.Max(x, Math.Max(y, z));
            if (double.IsInfinity(max)) return double.PositiveInfinity;
            if (double.IsNaN(x) || double.IsNaN(y) || double.IsNaN(z)) return double.NaN;
            if (max == 0) return 0;
            double sum = 0, comp = 0;
            double n = x / max, s = n * n - comp, p = sum + s; comp = (p - sum) - s; sum = p;   // step U832: one after another, without a list
            n = y / max; s = n * n - comp; p = sum + s; comp = (p - sum) - s; sum = p;
            n = z / max; s = n * n - comp; p = sum + s; sum = p;
            return Math.Sqrt(sum) * max;
        }

        // const sstep = (a,b,x) => { const t=clamp((x-a)/(b-a),0,1); return t*t*(3-2*t); };
        public static double SStep(double a, double b, double x)
        {
            double t = Clamp((x - a) / (b - a), 0, 1);
            return t * t * (3 - 2 * t);
        }

        // function hash(i,j){ const n=Math.sin(i*127.1+j*311.7)*43758.5453; return n-Math.floor(n); }
        public static double Hash(double i, double j)
        {
            double n = Math.Sin(i * 127.1 + j * 311.7) * 43758.5453;
            return n - Math.Floor(n);
        }

        // function vnoise(x,z) — smooth value noise
        public static double VNoise(double x, double z)
        {
            double i = Math.Floor(x), j = Math.Floor(z);
            double fx = x - i, fz = z - j;
            fx = fx * fx * (3 - 2 * fx);
            fz = fz * fz * (3 - 2 * fz);
            return Lerp(Lerp(Hash(i, j), Hash(i + 1, j), fx), Lerp(Hash(i, j + 1), Hash(i + 1, j + 1), fx), fz);
        }

        // function fbm(x,z)
        public static double Fbm(double x, double z) =>
            VNoise(x, z) * 0.6 + VNoise(x * 2.1 + 7, z * 2.1 + 3) * 0.3 + VNoise(x * 4.3 + 11, z * 4.3 + 5) * 0.1;

        // The ground mesh is drawn with a gentle domain warp so the grid never looks square (wdx/wdz in the prototype).
        public static double Wdx(double x, double z) => 0.27 * (Math.Sin(x * .61 + z * 1.17) + Math.Sin(z * .43 - x * .27 + 2.1)) * .5;
        public static double Wdz(double x, double z) => 0.27 * (Math.Sin(z * .57 + x * 1.09 + .7) + Math.Sin(x * .39 - z * .31 + 4.2)) * .5;

        // function unwarp(X,Z): from a point on the drawn (warped) ground back to grid coordinates.
        public static void Unwarp(double X, double Z, out double x, out double z)
        {
            x = X; z = Z;
            for (int k = 0; k < 2; k++)
            {
                double nx = X - Wdx(x, z), nz = Z - Wdz(x, z);
                x = nx; z = nz;
            }
        }

        // arr.sort(()=>Math.random()-.5) as the prototype's browser sorts a short list (Chromium 157, where the golden answers come
        // from: a binary insertion from the second item on, each comparison one draw of coin; node 22's V8 looks for a first run
        // instead and differs). Checked against Chromium up to 12 items; a longer list throws (step U246)
        public static void CoinSort<T>(System.Collections.Generic.IList<T> a, Func<double> coin)
        {
            int n = a.Count;
            if (n > 12) throw new NotSupportedException("CoinSort: more than 12 items");
            for (int start = 1; start < n; start++)
            {
                int left = 0, right = start;
                var pivot = a[start];
                while (left < right)
                {
                    int mid = left + ((right - left) >> 1);
                    if (coin() - .5 < 0) right = mid; else left = mid + 1;
                }
                for (int p = start; p > left; p--) a[p] = a[p - 1];
                a[left] = pivot;
            }
        }
    }
}
