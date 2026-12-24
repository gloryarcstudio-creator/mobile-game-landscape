// The moon path (step U545), the prototype's updateMoon90: on clear evenings the moon's reflection lies on the sea about two
// thirds up the view, with a column of glints from it toward the viewer. The moon changes every evening (8 evenings from full
// to full; none at new moon). Its disc shows only while it lies wholly on water (it fades in at 2.5 a second, out at 4); the
// glints (up to 140, fewer at a thin moon) twinkle on water only, longer and dimmer toward the viewer. At full moon the
// chronicle notes it once, with a message. Looks only: nothing is saved.
using System;

namespace TerraMir.Core
{
    public sealed class MoonPath
    {
        public const int N = 140;                     // MG_N
        public const string CHRON = "moon1";          // «Над морем взошла полная луна, и на воде легла лунная дорожка»
        public const string SAY = "Полнолуние: на море лунная дорожка";

        public Func<double> Eve, WeatherK;            // eve; weather.k
        public Func<double> CamYaw = () => .19, CamPitch = () => .72;
        public Func<double> CamPX = () => 0, CamPY = () => 20, CamPZ = () => 30;   // the camera's place
        public Func<double> Cover;                    // ECL.cov: how far an eclipse covers the moon (null: none)
        public Func<int, bool> Ice;                   // iceMesh.visible && iceId[c] >= 0 (null: no ice)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public int Force = -1;                        // MOON.force
        public bool Reduced;                          // reducedMotion

        public int Ph = -1;                           // MOON.ph
        public double K, A;                           // MOON.k, MOON.a
        public bool Vis, On;                          // MOON.vis; moonSp.visible
        public readonly double[] At = new double[3];  // MOON.at
        public double SpX, SpY, SpZ, SpSx = 1, SpSy = 1, SpOp, GlSx = 1, GlSy = 1, GlOp;   // the moon's sprite and its glow
        public double GlR = 1, GlG = 1, GlB = 1;      // the glow's colour
        public int Count;                             // mgM.count
        public double Opacity;                        // mgM.material.opacity
        public readonly double[][] M = new double[N][], Col = new double[N][];   // the glints' three.js matrices and colours
        public readonly float[] Seed = new float[N * 5];   // mgSeed
        public bool Changed;                          // the phase changed: draw the picture again

        readonly LandShape land; readonly Lands lands;

        public MoonPath(LandShape land, Lands lands, int seed = 90)
        {
            this.land = land; this.lands = lands;
            for (int k = 0; k < N; k++) { M[k] = new double[16]; Col[k] = new double[3]; }
            var r = new Random(seed); Init(r.NextDouble);
        }

        // the glints' seeds, as the page makes them on load
        public void Init(Func<double> rand)
        {
            for (int q = 0; q < N; q++)
            {
                Seed[q * 5] = (float)Math.Pow(rand(), 1.9); Seed[q * 5 + 1] = (float)(rand() * 2 - 1); Seed[q * 5 + 2] = (float)(rand() * 6.283);
                Seed[q * 5 + 3] = (float)(2 + rand() * 4); Seed[q * 5 + 4] = (float)(.7 + rand() * .6);
            }
        }

        bool Water(int c) => lands.Hidden(c) || land.Heights[c] <= 1 && land.BridgeAt[c] == 0 && land.Bld[c] == 0 && !(Ice != null && Ice(c));
        bool Wet(double x, double z) => x < 0 || z < 0 || x >= land.W || z >= land.H || Water(land.Idx((int)Math.Floor(x), (int)Math.Floor(z)));

        // step U798: which way the eye looks over the sea (x, z), how high it is, how steep and how far it sees the moon, and how steep the lower end of the path (Core/Moonlight)
        public double WayX => gdx; public double WayZ => gdz; public double High => gh; public double Steep => gdm; public double Far => gsm; public double Low => CamPitch() + .3;
        double gdx, gdz, gpx, gpz, gh, gdm, gcx, gcz, gmx, gmz, gsm;

        // moonGeo: where the moon and its path lie for the camera
        void Geo()
        {
            double sy = Math.Sin(CamYaw()), cy = Math.Cos(CamYaw()), bm = .07, cb = Math.Cos(bm), sb = Math.Sin(bm);
            gdx = -sy * cb + cy * sb; gdz = -cy * cb - sy * sb; gpx = -gdz; gpz = gdx;
            gh = CamPY() - LandShape.WATER; gdm = Math.Max(.15, CamPitch() - .17);
            double gm = gh / Math.Tan(gdm);
            gcx = CamPX(); gcz = CamPZ(); gmx = gcx + gdx * gm; gmz = gcz + gdz * gm; gsm = gh / Math.Sin(gdm);
        }

        // moonWet: the whole disc lies on water
        bool DiscWet()
        {
            double r = gsm * .06;
            return Wet(gmx, gmz) && Wet(gmx + gpx * r, gmz + gpz * r) && Wet(gmx - gpx * r, gmz - gpz * r) && Wet(gmx + gdx * r * 1.6, gmz + gdz * r * 1.6) && Wet(gmx - gdx * r * 1.6, gmz - gdz * r * 1.6);
        }

        public void Update(double dt, double t)
        {
            int ph = Force >= 0 ? Force : ((int)Math.Floor(t / Evening.DAY_LEN) + 4) % 8;
            if (ph != Ph) { Ph = ph; if (ph != 0) Changed = true; }
            double pb = .5 - .5 * Math.Cos(ph / 8.0 * 6.283), cov = Cover != null ? Cover() : 0;
            double k = ph != 0 ? TerraMath.Clamp(((Eve != null ? Eve() : 0) - .45) * 2.5, 0, 1) * TerraMath.Clamp(1 - (WeatherK != null ? WeatherK() : 0) * 1.6, 0, 1) : 0;
            K = k;
            if (k < .01) { Count = 0; On = false; Vis = false; A = 0; return; }
            Geo();
            double dia = gsm * .064, w = Reduced ? 0 : 1;
            A = TerraMath.Clamp(A + (DiscWet() ? dt * 2.5 : -dt * 4), 0, 1);
            On = A > .01; Vis = A > .5 && k > .3; At[0] = gmx; At[1] = LandShape.WATER + .05; At[2] = gmz;
            if (On)
            {
                SpX = gmx; SpY = LandShape.WATER + .05; SpZ = gmz;
                SpSx = dia * (1 + .05 * w * Math.Sin(t * 1.7)); SpSy = dia * .72 * (1 + .07 * w * Math.Sin(t * 2.3 + 1)); SpOp = k * A * (.4 + .5 * pb);
                GlSx = dia * 3.2; GlSy = dia * 2.2; GlOp = k * A * .22 * pb * (1 - .55 * cov); GlR = 1; GlG = 1 - .45 * cov; GlB = 1 - .6 * cov;
            }
            double aTop = gdm - .025, aBot = CamPitch() + .3, rot = Math.Atan2(-gdx, -gdz), cr = Math.Cos(rot), sr = Math.Sin(rot);
            int n = (int)Math.Floor(N * (.35 + .65 * pb) + .5), c = 0;
            for (int q = 0; q < n; q++)
            {
                double u = Seed[q * 5], a = aTop + u * (aBot - aTop), sl = gh / Math.Sin(a), g = gh / Math.Tan(a), b = Seed[q * 5 + 1] * (.022 + .06 * (1 - u)) * (.6 + .4 * pb);
                double x = gcx + gdx * g + gpx * sl * b, z = gcz + gdz * g + gpz * sl * b;
                if (!Wet(x, z)) continue;
                double fl = w != 0 ? Math.Max(0, Math.Sin(t * Seed[q * 5 + 3] + Seed[q * 5 + 2])) : .6;
                if (fl < .05) continue;
                double len = sl * .013 * Seed[q * 5 + 4] * (1.4 - .6 * u) * fl;
                var m = M[c];
                m[0] = cr * len; m[1] = 0; m[2] = -sr * len; m[3] = 0;
                m[4] = 0; m[5] = 1; m[6] = 0; m[7] = 0;
                m[8] = sr * len; m[9] = 0; m[10] = cr * len; m[11] = 0;
                m[12] = x; m[13] = LandShape.WATER + .04; m[14] = z; m[15] = 1;
                double br = (1 - .55 * u) * (.5 + .5 * pb) * (1 - .78 * cov);
                Col[c][0] = br; Col[c][1] = br * (.92 - .5 * cov); Col[c][2] = br * (.7 - .5 * cov);
                c++;
            }
            Count = c; Opacity = k * .95;
            if (Vis && ph == 4 && k > .6 && ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SAY, 3.6f);
        }

        // moonDraw: the moon picture at phase p (0..1, .5 full) as RGBA 0..1 at pixel (i, y) of 64 × 64; waxing lights the right
        // side, the dark part keeps a faint earthshine, a few grey seas
        public static void Pixel(double p, double i, double y, double[] o)
        {
            double a = Math.Cos(p * 6.283), nx = (i - 31.5) / 30, ny = (y - 31.5) / 30, r = Math.Sqrt(nx * nx + ny * ny);
            if (r > 1.02) { o[0] = o[1] = o[2] = o[3] = 0; return; }
            double s = Math.Sqrt(Math.Max(0, 1 - ny * ny)), e = p < .5 ? nx - a * s : -a * s - nx;
            double lit = TerraMath.Clamp(e / .1 + .5, 0, 1), edge = TerraMath.Clamp((1.02 - r) * 14, 0, 1), m = 1;
            foreach (var q in MARIA) if (Math.Sqrt((nx - q[0]) * (nx - q[0]) + (ny - q[1]) * (ny - q[1])) < q[2]) m *= .86;
            o[0] = (110 + (255 * m - 110) * lit) / 255; o[1] = (128 + (246 * m - 128) * lit) / 255; o[2] = (160 + (214 * m - 160) * lit) / 255; o[3] = edge * (.16 + .84 * lit);
        }
        static readonly double[][] MARIA = { new[] { -.3, -.22, .3 }, new[] { .22, .05, .26 }, new[] { -.05, .38, .2 }, new[] { .35, -.35, .14 } };

        // the glow picture: a radial gradient (.6 → .25 at .4 → 0 at the rim) of warm white; colour × alpha (it is added)
        public static double Glow(double r)
        {
            if (r >= 1) return 0;
            return r < .4 ? .6 + (.25 - .6) * r / .4 : .25 * (1 - (r - .4) / .6);
        }
    }
}
