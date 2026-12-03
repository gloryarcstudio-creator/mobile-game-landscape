// Cloud shadows (step U249), the prototype's updateCloudSh245, looks only: by day (eve under .5), no rain, storm or fog over .15, a
// wind over .22 (or forced). Their strength ramps .25 a second. Up to 3 soft lumpy shadows (three alpha maps of nine overlapping
// radial blobs each, drawn once from their own seeds as the page's canvases) 8 to 13 long and .7 to .95 of that wide drift downwind
// at .45 + .8 × the wind's strength; each is born 14 upwind of the view, up to 6 to either side, and goes 16 downwind (or 24 away);
// a new one every 5 to 11 s. They lie flat, dark (0x0c1824), at the view's ground height (smoothed), over everything on the screen
// (no depth test), opacity .44 × strength × its fade (in over 2 s, out over its last 3 cells, gone in the evening). The chronicle and
// a message when one passes over the view. Nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class CloudShadows
    {
        public const string CHRON = "cloudsh1";     // «В ясный ветреный день по земле бежали тени облаков»
        public const string SEEN_T = "По земле бегут тени облаков";
        public const int N = 3, TEX = 128, COLOR = 0x0c1824;   // CSH_N; the canvases' size; the shadows' colour
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve;                    // eve
        public Func<double> Murk;                   // weather.k while the weather is not clear, else 0
        public Func<double> WindA = () => 0, WindS = () => .5;   // wind.a, wind.s
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public bool ReducedMotion, Force;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public sealed class Shade { public int M; public double X, Z, S, W, Ry, F; }

        // CSH
        public double K, Y, T = 2;
        public int Count;                           // CSH.n
        public bool Said;
        public readonly List<Shade> List = new List<Shade>();
        // drawn: shadow k (its alpha map k) while Shown[k], at At[k] [x, y, z (not warped), turn, length (x), width (z), opacity]
        public readonly bool[] Shown = new bool[N];
        public readonly double[][] At = new double[N][];
        readonly LandShape land;

        public CloudShadows(LandShape land, int seed = 245)
        {
            this.land = land;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) At[k] = new double[7];
        }

        // cshTex[v]: the canvas (black, then nine white radial gradients, .55 at the centre, .35 at .6 of the radius, 0 at the rim)
        // as its alpha, row by row from the top, 0..1. The page's canvas rounds to 8 bits after each blob; this does not (within 3/255)
        public static float[] Alpha(int v)
        {
            var img = new double[TEX * TEX];
            double sd = v * 7.3 + 1;
            Func<double> rn = () => { sd = (sd * 9301 + 49297) % 233280; return sd / 233280; };
            for (int k = 0; k < 9; k++)
            {
                double a = rn() * 6.283, r = rn() * 20, x = 64 + Math.Cos(a) * r * 1.1, y = 64 + Math.Sin(a) * r * .8, R = 18 + rn() * 16;
                for (int py = 0; py < TEX; py++)
                    for (int px = 0; px < TEX; px++)
                    {
                        double t = TerraMath.JsHypot(px + .5 - x, py + .5 - y) / R;
                        double al = t < .6 ? .55 - .2 * t / .6 : t < 1 ? .35 * (1 - (t - .6) / .4) : 0;
                        int i = py * TEX + px;
                        img[i] = img[i] * (1 - al) + al;
                    }
            }
            var o = new float[TEX * TEX];
            for (int i = 0; i < o.Length; i++) o[i] = (float)img[i];
            return o;
        }

        // cshOk()
        bool Ok() => (Eve != null ? Eve() : 0) < .5 && !((Murk != null ? Murk() : 0) > .15) && (WindS() > .22 || Force);

        // cshSpawn(at): over the view (at) or upwind
        public bool Spawn(bool at)
        {
            if (List.Count >= N) return false;
            double wa = WindA(), dx = Math.Sin(wa), dz = Math.Cos(wa), back = at ? 3 : 14, side = at ? (Rand() - .5) * 2 : (Rand() - .5) * 12;
            int m = 0;
            while (List.Exists(q => q.M == m)) m++;
            double s = 8 + Rand() * 5;
            var sh = new Shade { M = m, X = CamX() - dx * back - dz * side, Z = CamZ() - dz * back + dx * side, S = s };
            sh.W = s * (.7 + Rand() * .25); sh.Ry = Rand() * 6.283;
            List.Add(sh); Count++;
            return true;
        }

        // updateCloudSh245(dt, t)
        public void Update(double dt, double t)
        {
            bool ok = Ok();
            K = TerraMath.Clamp(K + (ok ? dt : -dt) * .25, 0, 1);
            for (int k = 0; k < N; k++) Shown[k] = false;
            if (K == 0 && List.Count == 0) return;
            if (ok && (T -= dt) <= 0) { T = 5 + Rand() * 6; Spawn(false); }
            double wa = WindA(), dx = Math.Sin(wa), dz = Math.Cos(wa), v = (.45 + .8 * WindS()) * (ReducedMotion ? .4 : 1), cx = CamX(), cz = CamZ(), gy = land.StandY(cx, cz);
            Y += (gy - Y) * Math.Min(1, dt * 1.5);
            double eve = Eve != null ? Eve() : 0, dusk = 1 - eve * 1.6 > 0 ? 1 - eve * 1.6 : 0;
            for (int k = List.Count - 1; k >= 0; k--)
            {
                var q = List[k];
                q.X += dx * v * dt; q.Z += dz * v * dt;
                double ah = (q.X - cx) * dx + (q.Z - cz) * dz;
                q.F = Math.Min(1, q.F + dt * .5);
                if (ah > 16 || TerraMath.JsHypot(q.X - cx, q.Z - cz) > 24) { List.RemoveAt(k); continue; }
                double fade = q.F * TerraMath.Clamp((16 - ah) / 3, 0, 1);
                var a = At[q.M]; Shown[q.M] = true;
                a[0] = q.X; a[1] = Y + .05; a[2] = q.Z; a[3] = q.Ry; a[4] = q.S; a[5] = q.W; a[6] = .44 * K * fade * dusk;
            }
            if (!Said && K > .8 && CamDist() < 40 && List.Exists(q => TerraMath.JsHypot(q.X - cx, q.Z - cz) < q.S * .4))
            {
                Said = true;
                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
            }
        }
    }
}
