// The fish racks and the wind chimes (step U53), the prototype's rackNeed, rackFolk, updateRacks and updateChimes without
// their sound. A resident comes to a rack that has an empty pole or a dried fish (one at a time, not in the rain when
// the weather comes), stands before it and every 2.2 s takes down a dried fish or hangs up a fresh one (four at most a
// visit), reaching up for a moment each time. The fish dry in 260 s from silver to golden and sway on their strings with
// the wind; the first fish hung is told once (chronOnce rack1), and near the camera now and then. The wind chimes' five
// tubes swing more the stronger the wind. The residents' place is in Core/Folk.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class FishRacks : IHeard
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U633
        public Func<double, double, double> Far { get; set; }
        public Func<double> Zoom { get; set; }
        public const string RACK_TOAST = "На вешалах сушится рыба";
        public const double DRY_T = 260;                 // FISH_DRY_T: seconds to dry
        public const int MAX_FISH = 240, MAX_TUBES = 320;
        public const int FRESH = 0xc8d2d8, DRY = 0xb07a40;   // FISH_FRESH, FISH_DRY

        // RACK_SLOT: eight hooks, four on each pole, .575 up
        public static readonly double[][] SLOT = Slots();
        static double[][] Slots()
        {
            var s = new List<double[]>();
            foreach (int q in new[] { -1, 1 })
                foreach (double x in new[] { -.25, -.09, .07, .23 })
                    s.Add(new[] { x + (q > 0 ? .04 : 0), .575, q * .07 });
            return s.ToArray();
        }

        // CHM_TUBE: the chimes' five tubes round a ring (x, y, z, length)
        public static readonly double[][] TUBE = Tubes();
        static double[][] Tubes()
        {
            var t = new double[5][];
            for (int k = 0; k < 5; k++) { double a = k * 1.2566; t[k] = new[] { .17 + Math.Cos(a) * .028, .549, Math.Sin(a) * .028, .09 + k * .02 }; }
            return t;
        }

        public readonly Dictionary<int, double[]> S = new Dictionary<int, double[]>();   // rackS: each hook's fish age, -1 when empty
        public int RackN, RackDry;                       // fish hung, dried fish taken down
        public Wind Wind = new Wind();
        public Func<bool> Rain;   // it rains enough that the fish stop drying (Core/Weather, step U79)
        public Func<int, bool> NearCam;                  // nearCam(c)
        public event Action<string, float> Toast;
        readonly Folk folk; readonly Lands lands; readonly Decor decor; readonly Random rnd;

        public FishRacks(Folk folk, Lands lands, Decor decor, int seed = 9)
        {
            this.folk = folk; this.lands = lands; this.decor = decor; rnd = new Random(seed);
            folk.RackNeed = Need; folk.RackSat = Sat; folk.RackFolk = Tend;
        }

        // rackNeed(c): a rack never used, or one with an empty hook or a dried fish
        public bool Need(int c) => !S.TryGetValue(c, out var R) || Array.Exists(R, a => a < 0 || a > DRY_T);

        // sit(f) at a rack: its hooks, all empty, the first time someone comes
        void Sat(int c) { if (!S.ContainsKey(c)) S[c] = new double[] { -1, -1, -1, -1, -1, -1, -1, -1 }; }

        // rackFolk(f): every 2.2 s (the first after 1.2 s) while more than 1.5 s are left, a dried fish down or a fresh
        // one up (four at most); reaching up for the last .35 s before each
        public void Tend(Folk.Person f, double dt)
        {
            int c = f.RestC;
            if (!S.TryGetValue(c, out var R)) { f.Wait = Math.Min(f.Wait, .2); return; }
            f.Rk -= dt; f.RotX = f.Rk < .35 && f.Rk > 0 ? -.18 : 0;
            if (f.Rk <= 0 && f.Wait > 1.5)
            {
                f.Rk = 2.2;
                int q = Array.FindIndex(R, a => a > DRY_T);
                if (q >= 0) { R[q] = -1; RackDry++; }
                else if (f.RkN < 4 && (q = Array.IndexOf(R, -1.0)) >= 0) { R[q] = 0; f.RkN++; RackN++; if (NearCam != null && NearCam(c)) this.Beep(520, .06, .008, "triangle"); }
            }
            if (f.Wait < 1.2 && f.RkN > 0 && !f.RkDone)
            {
                f.RkDone = true;   // once for each resident, as the prototype does
                if (folk.ChronOnce("rack1") || NearCam != null && NearCam(c) && rnd.NextDouble() < .3) Toast?.Invoke(RACK_TOAST, 3.2f);
            }
        }

        static readonly int[] NOTES = { 1319, 1568, 1760, 2093, 2349, 2637 };
        double ring;                                     // chmT: till the wind next rings the chimes

        // the chimes ring in a fair wind, the softer the further the nearest is from the view's centre
        void Ring(double dt)
        {
            if (Tone == null || Far == null || Zoom == null || (ring -= dt) > 0) return;
            ring = .6 + Voice.Luck() * (2.6 - 1.8 * Wind.S);
            if (Wind.S <= .22 || Zoom() >= 36) return;
            double best = 99;
            foreach (int c in folk.CellsOf(Folk.T_CHIMES)) if (!lands.Hidden(c)) { decor.Pose(c, out double x, out _, out double z, out _); best = Math.Min(best, Far(x, z)); }
            if (best >= 10) return;
            double v = .012 * (1 - best / 12);
            this.Beep(NOTES[(int)(Voice.Luck() * 6)], 1.8, v); if (Voice.Luck() < .35) this.Beep(NOTES[(int)(Voice.Luck() * 6)], 1.6, v * .8, "sine", 0, .14);
        }

        // updateRacks: the fish on racks not under the clouds dry (240 at most, as many as are drawn), but not in the
        // rain (step U79: weather.cur === 'rain' && weather.k >= .3)
        public void Update(double dt)
        {
            Ring(dt);
            int n = 0; bool wet = Rain != null && Rain();
            foreach (int c in folk.CellsOf(Folk.T_RACK))
            {
                if (lands.Hidden(c) || !S.TryGetValue(c, out var R)) continue;
                for (int q = 0; q < R.Length; q++)
                {
                    if (R[q] < 0 || n >= MAX_FISH) continue;
                    if (!wet) R[q] += dt;   // counted all the same, as the prototype does
                    n++;
                }
            }
        }

        // a fish's hook in prototype coordinates and its sway about x on the string
        public void Fish(int c, int q, double t, out double x, out double y, out double z, out double swing)
        {
            var P = SLOT[q];
            decor.Local(c, P[0], P[1], P[2], out x, out y, out z);
            swing = Math.Sin(t * 1.7 + q * 1.3 + c) * .13 * (.25 + Wind.S);
        }

        // how far a fish of this age has dried: 0 silver .. 1 golden
        public static double Dried(double age) => Math.Max(0, Math.Min(1, age / DRY_T));

        // the chimes: how far the tubes swing in this wind, and tube k's swing about x and z
        public static double ChimeAmp(double s) => .04 + .38 * s * s;
        public static void Chime(int c, int k, double t, double amp, out double ax, out double az)
        {
            ax = amp * Math.Sin(t * (2.1 + k * .37) + c + k);
            az = amp * Math.Cos(t * (1.7 + k * .29) + c * 1.3 + k * 2);
        }
    }
}
