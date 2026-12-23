// The swifts (step U239), the prototype's updateSwifts189, looks and sound only: in summer at dusk (eve .12 to .6), no rain, storm
// or fog over .2, the camera within 40: 30 s in (then a try every 20 s; 60 to 120 s after a party) a party of 6 to 8 swifts races
// over the roofs of up to three finished houses within 8 of the view (the nearest; the centre is their mean, the height 1.4 over the
// highest ground under them) along one path of two Lissajous loops (2 to 2.6 across, 1.5 to 2 along, .3 up and down). Each bird is
// .16 s behind the one before, with a little offset of its own, headed along the path and banked by its turn (to 1.1); its wings
// flicker now and then; it keeps .7 over the ground. After 25 to 40 s the stream climbs 3 over 4 s, shrinking, and is gone. Near the
// view they scream in bursts of 2 to 4 every 1.4 to 3 s; the chronicle and a message at the first burst after 2 s (the message again
// only 300 s after the last). Nothing is saved.
using System;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class Swifts : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U635
        public const string CHRON = "swift1";       // «Над крышами впервые с визгом носились стрижи»
        public const string SWIFT_T = "Над крышами с визгом носятся стрижи";
        public const int N = 8;                     // SF_N
        public Func<double> Rand;                   // Math.random
        public Func<bool> Season = () => true;      // summer (or late spring), no winter, not the snow look
        public Func<double> Eve;                    // eve
        public Func<double> WetK;                   // weather.k while it rains, storms or fogs, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        // SF (Age is SF.t, T the path's time)
        public bool On, Said;
        public double Cool = 30, Age, T, Dur, Cx, Cz, By, Rx = 2.2, Rz = 1.7, W1 = .95, W2 = 1.7, Ph, Out, Scr, ToastT;
        public int Runs, K, Screams, Tones;
        public string Why = "";
        public readonly double[][] Off = new double[N][];   // each bird's own offset (x, y, z) and flicker phase
        // drawn: NBirds birds at BirdAt [x, y, z (warped), pitch, turn, roll (YXZ), the size across, the size]
        public int NBirds;
        public readonly double[][] BirdAt = new double[N][];
        readonly double[] pa = new double[3], pb = new double[3], pc = new double[3];   // sfA, sfB, sfC
        readonly LandShape land; readonly Lands lands; readonly Construction sites;

        public Swifts(LandShape land, Lands lands, Construction sites, int seed = 189)
        {
            this.land = land; this.lands = lands; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) { Off[k] = new double[4]; BirdAt[k] = new double[8]; }
        }

        // sfOk()
        bool Ok()
        {
            double eve = Eve != null ? Eve() : 0;
            return Season() && eve > .12 && eve < .6 && !((WetK != null ? WetK() : 0) > .2) && CamDist() < 40;
        }

        // sfStart(any)
        public bool Start(bool any)
        {
            Why = "";
            if (On) { Why = "busy"; return false; }
            if (!any && !Ok()) return false;
            double cx = CamX(), cz = CamZ();
            var H = sites.List.Where(b => b.T == "house" && b.Done && !lands.Hidden(land.Idx(b.I, b.J)) && TerraMath.JsHypot(b.I + 1 - cx, b.J + 1 - cz) < 8)
                .OrderBy(b => TerraMath.JsHypot(b.I + 1 - cx, b.J + 1 - cz)).Take(3).ToList();   // a stable sort, as the page's
            if (H.Count == 0) { Why = "nohouse"; return false; }
            double sx = 0, sz = 0, gy = 0;
            foreach (var b in H) { sx += b.I + 1; sz += b.J + 1; }
            foreach (var b in H) gy = Math.Max(gy, land.StandY(b.I + 1, b.J + 1));
            On = true; Age = 0; T = Rand() * 20; Dur = 25 + Rand() * 15; Cx = sx / H.Count; Cz = sz / H.Count; By = gy + 1.4;
            Rx = 2 + Rand() * .6; Rz = 1.5 + Rand() * .5; W1 = .85 + Rand() * .25; W2 = 1.55 + Rand() * .35; Ph = Rand() * 6.283;
            K = 6 + (int)Math.Floor(Rand() * 3); Out = 0; Scr = 1; Said = false;
            for (int k = 0; k < N; k++)
            {
                var o = Off[k];
                o[0] = (Rand() - .5) * .35; o[1] = (Rand() - .5) * .25; o[2] = (Rand() - .5) * .35; o[3] = Rand() * 6.283;
            }
            Runs++;
            return true;
        }

        // sfPath(T, o)
        void Path(double t, double[] o)
        {
            o[0] = Cx + Rx * Math.Sin(W1 * t); o[2] = Cz + Rz * Math.Sin(W2 * t + Ph); o[1] = By + .3 * Math.Sin(1.3 * t + Ph * .5);
        }

        // updateSwifts189(dt, t)
        public void Update(double dt, double t)
        {
            if (!On)
            {
                NBirds = 0;
                if ((Cool -= dt) <= 0) Cool = Start(false) ? 60 + Rand() * 60 : 20;
                return;
            }
            Age += dt; T += dt * (ReducedMotion ? .6 : 1);
            if (Age > Dur && Out == 0) Out = .001;
            if (Out != 0)
            {
                Out += dt;
                if (Out > 4) { On = false; NBirds = 0; Cool = 60 + Rand() * 60; return; }
            }
            bool near = TerraMath.JsHypot(Cx - CamX(), Cz - CamZ()) < 12 && CamDist() < 36;
            if (near && (Scr -= dt) <= 0)
            {
                Scr = 1.4 + Rand() * 1.6;
                int m = 2 + (int)Math.Floor(Rand() * 3);
                for (int e = 0; e < m; e++) { this.Beep(3900 + Rand() * 700, .09, .0035, "sawtooth", 3300, e * .11 + Rand() * .04); Tones++; }   // a high chirp
                Screams++;
                if (!Said && Age > 2)
                {
                    Said = true;
                    if ((ChronOnce != null && ChronOnce(CHRON)) || ToastT == 0 || t - ToastT > 300) { ToastT = t; Toast?.Invoke(SWIFT_T, 3f); }
                }
            }
            double up = Out != 0 ? 3 * Math.Pow(Math.Min(1, Out / 4), 1.6) : 0, fade = Out != 0 ? Math.Max(.05, 1 - Out / 4) : Math.Min(1, Age / 1.2);
            int n = 0;
            for (int k = 0; k < K; k++)
            {
                double tk = T - k * .16; var O = Off[k];
                Path(tk, pa); Path(tk + .05, pb); Path(tk + .1, pc);
                double x = pa[0] + O[0], z = pa[2] + O[2], y = pa[1] + O[1] + up;
                y = Math.Max(y, land.StandY(x, z) + .7);
                double h1 = Math.Atan2(pb[0] - pa[0], pb[2] - pa[2]), h2 = Math.Atan2(pc[0] - pb[0], pc[2] - pb[2]), dh = h2 - h1;
                dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh));
                double bank = TerraMath.Clamp(-dh * 9, -1.1, 1.1);
                double fl = Math.Sin(t * 38 + O[3]) > .2 && Math.Sin(t * 1.7 + O[3] * 2) > .4 ? .75 + .25 * Math.Sin(t * 60 + O[3]) : 1;
                var o = BirdAt[n++];
                o[0] = x + TerraMath.Wdx(x, z); o[1] = y; o[2] = z + TerraMath.Wdz(x, z); o[3] = -(pb[1] - pa[1]) * 2; o[4] = h1; o[5] = bank; o[6] = 1.5 * fl * fade; o[7] = 1.5 * fade;
            }
            NBirds = n;
        }
    }
}
