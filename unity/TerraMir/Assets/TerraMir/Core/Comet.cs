// A comet (step U551), the prototype's updateComet178 (CM, cmStart, cmGaze): once a year of play (4 × 360 s of playT), late in the
// summer (season 1.6 to 2.5) when a clear night begins (eve over .55, no rain, storm or fog over .3), a comet is on for two nights.
// It hangs in the sky like the far hills: its place on the screen is x = nx0 − (az − yaw) × 1.3, y .64, drawn at half the camera's
// distance in front of it, over everything. A head (two glow points) and two tails up and to one side: the ion tail bluish, long and
// thin; the dust tail pale yellow, wider and shorter. Its brightness k eases in with the night ((eve − .6) × 4) and out with clouds.
// Each night at its first show it goes in the chronicle (and a message, at most every 300 s). Not ported: residents turning to look
// at it and leaning back, the chime. Looks only, nothing is saved. The view places it on the screen (Ray(nx, ny, d)).
using System;

namespace TerraMir.Core
{
    public sealed class Comet
    {
        public const double SEASON_LEN = 360;
        public const string CHRON = "comet1";         // «В небе над долиной впервые показалась комета»
        public const string SAY = "В небе комета! Жители смотрят на неё";
        public const int ION = 0x9fd8ff, DUST = 0xffe2a8, HEAD = 0xd8eeff;
        public Func<double> Rand;                     // Math.random
        public Func<double> Eve, SeasonPos, PlayT;    // eve; seasonPos(); playT
        public Func<bool> Cloudy;                     // rain, storm or fog over .3 (null: clear)
        public Func<double> CamYaw = () => .19, CamDist = () => 35;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        // CM
        public bool On, Night, Shown;
        public int Yr = -1, Nights, N, Sx = 1;
        public double Az, Nx0, K, ToastT;
        // drawn: the head's place on the screen (Nx, NY) and the glow points' opacities
        public const double NY = .64;
        public double Nx, HeadOp, CoreOp;
        public bool Vis;

        public Comet(int seed = 178) { var r = new Random(seed); Rand = r.NextDouble; }

        int Year() => (int)Math.Floor(Math.Max(0, PlayT != null ? PlayT() : 0) / (SEASON_LEN * 4));
        bool Clear() => !(Cloudy != null && Cloudy());

        // cmStart
        public void Start()
        {
            On = true; Yr = Year(); Nights = 2; Night = false; Az = CamYaw() + (Rand() - .5) * .5; Nx0 = (Rand() - .5) * .5; Sx = Rand() < .5 ? -1 : 1; N++;
        }

        public void Update(double dt, double t)
        {
            double sp = SeasonPos != null ? SeasonPos() : 1, eve = Eve != null ? Eve() : 0;
            if (!On && Yr != Year() && sp >= 1.6 && sp < 2.5 && eve > .55 && Clear()) Start();
            if (On)
            {
                bool nightNow = eve > .55;
                if (nightNow && !Night) { Night = true; Shown = false; }
                else if (!nightNow && Night) { Night = false; if (--Nights <= 0) On = false; }
            }
            double want = On && Night && Clear() ? TerraMath.Clamp((eve - .6) * 4, 0, 1) : 0; K += (want - K) * Math.Min(1, dt * .8);
            if (On && Night && !Shown && K > .5)
            {
                Shown = true;   // cmGaze: the residents' part is not ported
                if (CamDist() < 40 && ((ChronOnce == null || ChronOnce(CHRON)) || ToastT == 0 || t - ToastT > 300)) { ToastT = t; Toast?.Invoke(SAY, 3.6f); }
            }
            double dy = Az - CamYaw();
            while (dy > Math.PI) dy -= 2 * Math.PI;
            while (dy < -Math.PI) dy += 2 * Math.PI;
            Nx = Nx0 - dy * 1.3; Vis = K > .01 && Math.Abs(Nx) < 1.25;
            if (!Vis) return;
            double tw = 1 + .06 * Math.Sin(t * 3.1) + .04 * Math.Sin(t * 7.3);
            HeadOp = Math.Min(1, K * tw); CoreOp = K;
        }

        // glowTex: a radial gradient, alpha 1 at the centre, .6 at .3, 0 at the rim (r 0..1)
        public static double Glow(double r) => r >= 1 ? 0 : r < .3 ? 1 - .4 * r / .3 : .6 * (1 - (r - .3) / .7);
    }
}
