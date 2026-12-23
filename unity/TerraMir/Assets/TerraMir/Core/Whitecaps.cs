// Whitecaps (step U222), the prototype's updateBrk323, a looks-only effect: in a wind over .62 (no ice, the camera within 44)
// every .05 to .12 s (faster in a stronger wind) a cap starts at a random open-water point within 13 of the view (the 3 × 3 cells
// round it all water, not hidden; 12 tries), up to 110 live, heading with the wind ± .17. A cap lives 2.2 to 3.6 s: a white crest
// (a soft quad across the wind, .55 to 1 long, .14 wide) grows over the first .3 of its life and runs downwind at .22 to .4 cells a
// second; at .55 to .8 it breaks: the crest shrinks away and a wider, fainter foam patch grows behind it and fades by the end. When
// the wind drops the caps age 1.6 times as fast. The quads lie .016 over the water. Ten caps live near the view the first time:
// the chronicle and a message (once); a soft wash every 3 to 5 s near the view is not ported (its timer and its draw are kept).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Whitecaps : IVoiced, IRustling
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U632
        public Action<double, double, double, double, double> Rustle { get; set; }
        public const string CHRON = "brk1";         // «В сильный ветер на воде впервые побежали белые барашки»
        public const string CAPS_T = "Сильный ветер: по воде бегут белые барашки";
        public const int MAX = 110;                 // BRK_N
        public Func<double> Rand;                   // Math.random
        public Func<double> WindS = () => 0, WindA = () => 0;
        public Func<bool> Iced = () => false;       // the ice shown and over .3
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double> WaterY = () => LandShape.WATER;   // water.position.y
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public sealed class Cap { public double X, Z, A, T, Life, Len, V; }
        // BRK
        public readonly List<Cap> L = new List<Cap>();
        public double Tm, Force, Snd = 2;           // t (the spawn timer), force, snd
        public int N;
        public bool Said;
        // drawn: NCrest crests at Crest [x, y, z (warped), turn, length, width]; NFoam foam patches at Foam (the same)
        public int NCrest, NFoam;
        public readonly double[][] Crest = new double[MAX][], Foam = new double[MAX][];
        readonly LandShape land; readonly Lands lands; readonly Construction sites;

        public Whitecaps(LandShape land, Lands lands, Construction sites, int seed = 222)
        {
            this.land = land; this.lands = lands; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < MAX; k++) { Crest[k] = new double[6]; Foam[k] = new double[6]; }
        }

        bool Ok() => WindS() > .62 && !Iced() && CamDist() < 44;   // brkOk()

        // brkOpen(x, z)
        bool Open(double x, double z)
        {
            int i0 = (int)Math.Floor(x), j0 = (int)Math.Floor(z);
            for (int j = j0 - 1; j <= j0 + 1; j++)
                for (int i = i0 - 1; i <= i0 + 1; i++)
                {
                    if (!land.Inb(i, j)) return false;
                    int c = land.Idx(i, j);
                    if (!sites.WaterAt(c) || lands.Hidden(c)) return false;
                }
            return true;
        }

        // brkSpawn()
        bool Spawn()
        {
            for (int tr = 0; tr < 12; tr++)
            {
                double a = Rand() * 6.283, r = Math.Sqrt(Rand()) * 13, x = CamX() + Math.Sin(a) * r, z = CamZ() + Math.Cos(a) * r;
                if (!Open(x, z)) continue;
                double sw = Math.Max(WindS(), Force > 0 ? .8 : 0);
                var p = new Cap { X = x, Z = z };
                p.A = WindA() + (Rand() - .5) * .35; p.Life = 2.2 + Rand() * 1.4; p.Len = .55 + Rand() * .45; p.V = (.22 + .18 * sw) * (.8 + Rand() * .4);
                L.Add(p); N++;
                return true;
            }
            return false;
        }

        // updateBrk323(dt, t)
        public void Update(double dt, double time)
        {
            if (Force > 0) Force -= dt;
            bool on = Ok() || Force > 0 && !Iced();
            if (on && dt > 0)
            {
                Tm -= dt;
                int q = 0;
                while (Tm <= 0 && q++ < 6)
                {
                    Tm += .12 - .07 * Math.Min(1, Math.Max(0, (Math.Max(WindS(), Force > 0 ? .85 : 0) - .62) / .38));
                    if (L.Count < MAX) Spawn();
                }
                if (Tm < 0) Tm = 0;
            }
            double WY = WaterY() + .016;
            int nc = 0, nf = 0, near = 0;
            for (int k = L.Count - 1; k >= 0; k--)
            {
                var p = L[k];
                p.T += dt * (on ? 1 : 1.6);
                if (p.T >= p.Life) L.RemoveAt(k);
            }
            foreach (var p in L)
            {
                double u = p.T / p.Life, dx = Math.Sin(p.A), dz = Math.Cos(p.A), run = p.V * Math.Min(p.T, p.Life * .7), x = p.X + dx * run, z = p.Z + dz * run;
                if (TerraMath.JsHypot(x - CamX(), z - CamZ()) < 12) near++;
                double cs = 1 - TerraMath.SStep(.55, .8, u), cl = p.Len * (.5 + .5 * TerraMath.SStep(0, .3, u)) * cs, cw = .14 * TerraMath.SStep(0, .25, u) * cs;
                if (cl > .005 && cw > .001)
                {
                    var o = Crest[nc++];
                    o[0] = x + TerraMath.Wdx(x, z); o[1] = WY; o[2] = z + TerraMath.Wdz(x, z); o[3] = p.A; o[4] = cl; o[5] = cw;
                }
                if (u > .42)
                {
                    double fu = TerraMath.SStep(.42, .65, u) * (1 - TerraMath.SStep(.75, 1, u)), fx = x - dx * .06, fz = z - dz * .06;
                    if (fu > .01)
                    {
                        var o = Foam[nf++];
                        o[0] = fx + TerraMath.Wdx(fx, fz); o[1] = WY - .002; o[2] = fz + TerraMath.Wdz(fx, fz); o[3] = p.A; o[4] = p.Len * 1.2 * (.7 + .3 * fu); o[5] = .32 * fu;
                    }
                }
            }
            NCrest = nc; NFoam = nf;
            if (near >= 10 && CamDist() < 40 && dt > 0)
            {
                if (!Said)
                {
                    Said = true;
                    if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(CAPS_T, 3.2f);
                }
                if ((Snd -= dt) <= 0) { Snd = 3 + Rand() * 2; this.Hiss(700, 240, 1.4, .01, .5); }
            }
        }
    }
}
