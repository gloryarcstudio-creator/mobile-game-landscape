// The valley as it is heard between the songs (step U926). The page's nature was one short noise through three filters, the same in both ears, and a chirp of
// one tone. In the campaign the sea comes in waves that swell, break and run back over the sand on the side where the water lies; gusts go through the
// leaves from one ear to the other; birds of five kinds sit somewhere, sing their own phrase some times and fly on; crickets take turns in the evening;
// rain falls in drops. The game only says how much of each there is (Core/Sound counts it round the view), the rest goes on by itself on the audio
// thread and makes no garbage.
using System;

namespace TerraMir.Core
{
    public sealed class Ambience
    {
        const int STEP = 64, WAVES = 3, CRICKETS = 3, PERCHES = 3, DROPS = 14, SYLLABLES = 24;
        public volatile float Surf, SurfSide, Leaves, Wind, Rain, Crickets, Birds, Level = 1;      // 0…1; SurfSide −1 left … 1 right
        public readonly double Rate; readonly Ensemble.Hall air; readonly float[] roomL = new float[STEP], roomR = new float[STEP], outL = new float[STEP], outR = new float[STEP];
        double surf, side, leaves, wind, rain, crickets, birds, level = 1; ulong seed;

        struct Wave { public double T, Fast, Strong, Side, L1, L2, R1, R2, FoamL, FoamR; }
        struct Gust { public double Now, From, To, T, Long; }
        struct Chirper { public double F, Side, Loud, T, Every, Song, Rest, Phase; public int Pulses; }
        struct Perch { public int Kind, Left, N, K; public double Wait, Side, Near, T, Phase, Dull; public readonly double[] At, Long, F0, F1, Loud; public Perch(int n) : this() { At = new double[n]; Long = new double[n]; F0 = new double[n]; F1 = new double[n]; Loud = new double[n]; } }
        struct Drop { public double C, D, Y1, Y2, L, R; public int Left; }
        readonly Wave[] waves = new Wave[WAVES]; readonly Gust[] gusts = new Gust[3]; readonly Chirper[] chirpers = new Chirper[CRICKETS]; readonly Perch[] perches = new Perch[PERCHES]; readonly Drop[] drops = new Drop[DROPS]; int drop;
        double bedL, bedR, leafL1, leafL2, leafR1, leafR2, flutter, windL1, windL2, windR1, windR2, rainL, rainR, rainL2, rainR2;

        public Ambience(double rate, int seed = 926)
        {
            Rate = rate; this.seed = (ulong)seed * 2654435761UL + 88172645463325252UL; air = new Ensemble.Hall(rate, 1.2);
            for (int k = 0; k < WAVES; k++) waves[k] = new Wave { T = -2.7 * k, Fast = 1, Strong = .8 }; for (int k = 0; k < 3; k++) gusts[k].Long = .01;
            for (int k = 0; k < CRICKETS; k++) chirpers[k] = new Chirper { F = 4150 + 420 * k + 150 * Any(), Side = -.8 + .8 * k + .2 * Any(), Loud = 1 - .25 * k, Every = .56 + .1 * k, Song = 3 + 5 * Any(), Pulses = 3 + k % 2 };
            for (int k = 0; k < PERCHES; k++) { perches[k] = new Perch(SYLLABLES) { Wait = 1 + 4 * k }; }
        }

        double Any() { seed ^= seed << 13; seed ^= seed >> 7; seed ^= seed << 17; return (seed >> 11) * (1.0 / (1UL << 53)); }
        double White() => Any() * 2 - 1;
        static double Soft(double k) { k = k < 0 ? 0 : k > 1 ? 1 : k; return k * k * (3 - 2 * k); }
        double Pass(double f) => 1 - Math.Exp(-2 * Math.PI * Math.Min(f, Rate * .4) / Rate);
        static double Ease(double now, double want, double most) => now + Math.Max(-most, Math.Min(most, want - now));

        // the phrases, in kilohertz and seconds: a tit see-saws, a finch runs down and turns up at the end, a blackbird flutes, a dove coos, a thrush says all twice or three times
        void Phrase(ref Perch p)
        {
            p.N = p.K = 0; p.T = 0; double t = 0; double high = .94 + .12 * Any();
            void Add(ref Perch q, double gap, double lasts, double from, double to, double loud) { if (q.N >= SYLLABLES) return; t += gap; q.At[q.N] = t; q.Long[q.N] = lasts; q.F0[q.N] = from * 1000 * high; q.F1[q.N] = to * 1000 * high; q.Loud[q.N++] = loud; t += lasts; }
            switch (p.Kind)
            {
                case 0: { int n = 3 + (int)(Any() * 3); for (int k = 0; k < n; k++) { Add(ref p, k == 0 ? 0 : .07, .10, 4.7, 4.5, .8); Add(ref p, .035, .15, 3.55, 3.4, 1); } break; }
                case 1: { for (int k = 0; k < 11; k++) Add(ref p, k == 0 ? 0 : .075 - .004 * k, .062, 5.0 - .17 * k, 4.5 - .19 * k, .55 + .04 * k); Add(ref p, .05, .11, 2.9, 4.9, 1); Add(ref p, .02, .16, 4.4, 2.5, .9); break; }
                case 2: { int n = 5 + (int)(Any() * 3); double f = 2.1; for (int k = 0; k < n; k++) { double to = 1.7 + 1.0 * Any(); Add(ref p, k == 0 ? 0 : .03 + .07 * Any(), .13 + .2 * Any(), f, to, .8 + .2 * Any()); f = to * (Any() < .4 ? 1 : .85 + .35 * Any()); } for (int k = 0; k < 4; k++) Add(ref p, .03, .05, 4.2 + Any(), 3.6 + Any(), .28); break; }
                case 3: { high = .97 + .06 * Any(); for (int k = 0; k < 2; k++) { Add(ref p, k == 0 ? 0 : .42, .24, .455, .47, .65); Add(ref p, .07, .52, .53, .50, 1); Add(ref p, .10, .30, .47, .455, .7); } break; }
                default: { for (int m = 0; m < 3; m++) { double a = 2.2 + 1.6 * Any(), b = 2.2 + 1.6 * Any(), c = 2.4 + 1.8 * Any(); int often = 2 + (int)(Any() * 2); for (int k = 0; k < often; k++) { Add(ref p, k == 0 && m == 0 ? 0 : k == 0 ? .34 : .08, .09, a, b, .9); Add(ref p, .025, .12, b, c, 1); } } break; }
            }
        }

        // adds to data
        public void Render(float[] data, int channels)
        {
            channels = Math.Max(1, channels); int all = data.Length / channels;
            for (int at = 0; at < all; at += STEP)
            {
                int n = Math.Min(STEP, all - at); double dt = n / Rate, slow = dt * .8; surf = Ease(surf, Surf, slow); side = Ease(side, SurfSide, slow); leaves = Ease(leaves, Leaves, slow); wind = Ease(wind, Wind, slow); rain = Ease(rain, Rain, slow); crickets = Ease(crickets, Crickets, slow * .5); birds = Ease(birds, Birds, slow * .5); level = Ease(level, Level, dt * 3);
                Array.Clear(outL, 0, n); Array.Clear(outR, 0, n); Array.Clear(roomL, 0, n); Array.Clear(roomR, 0, n);
                Gusts(dt); if (surf > .002) Sea(n, dt); if (leaves > .002 || wind > .002) Air(n); if (rain > .002) Drip(n); if (crickets > .002) Chirp(n); if (birds > .002) Sing(n, dt);
                air.Run(roomL, roomR, outL, outR, n);
                for (int i = 0; i < n; i++)
                {
                    float l = (float)(outL[i] * level), r = (float)(outR[i] * level); int o = (at + i) * channels; if (channels == 1) data[o] = Clip(data[o] + (l + r) * .7f); else { data[o] = Clip(data[o] + l); data[o + 1] = Clip(data[o + 1] + r); }
                }
            }
        }
        static float Clip(float x) => x > 1 ? 1 : x < -1 ? -1 : x;

        // three gusts that know nothing of one another: the left ear's, the right ear's and the wind's
        void Gusts(double dt) { for (int k = 0; k < 3; k++) { ref var g = ref gusts[k]; g.T += dt; if (g.T >= g.Long) { g.T = 0; g.Long = 1.3 + 3 * Any(); g.From = g.To; double a = Any(); g.To = a * a; } g.Now = g.From + (g.To - g.From) * Soft(g.T / g.Long); } }

        // a wave swells with a dull roar, breaks, and its foam hisses back over the sand
        void Sea(int n, double dt)
        {
            double bed = Pass(240); for (int i = 0; i < n; i++) { bedL += bed * (White() - bedL); bedR += bed * (White() - bedR); outL[i] += (float)(bedL * .10 * surf); outR[i] += (float)(bedR * .10 * surf); }
            for (int k = 0; k < WAVES; k++)
            {
                ref var w = ref waves[k]; w.T += dt * w.Fast; if (w.T < 0) continue;
                if (w.T > 8.5) { w.T = -2.2 * Any(); w.Fast = .85 + .4 * Any(); w.Strong = .5 + .5 * Any(); w.Side = (Any() - .5) * .9; continue; }
                double b = w.T - 2.4, swell = b < 0 ? Soft(w.T / 2.4) : Math.Exp(-b / 1.4), crash = b < 0 ? 0 : (1 - Math.Exp(-b / .20)) * Math.Exp(-b / .85) * 1.3, foam = b < .1 ? 0 : (1 - Math.Exp(-(b - .1) / .35)) * Math.Exp(-(b - .1) / 1.7);
                double body = (.13 * swell + .20 * crash) * w.Strong * surf, froth = .030 * foam * w.Strong * surf, pan = Math.Max(-1, Math.Min(1, side * .75 + w.Side)), l = Math.Sqrt(.5 - .42 * pan), r = Math.Sqrt(.5 + .42 * pan), f = Pass(230 + 260 * swell + 2100 * crash), h = Pass(2300 + 1500 * foam);
                for (int i = 0; i < n; i++)
                {
                    double x = White(), y = White(), both = White() * .6; x = x * .8 + both; y = y * .8 + both; w.L1 += f * (x - w.L1); w.L2 += f * (w.L1 - w.L2); w.R1 += f * (y - w.R1); w.R2 += f * (w.R1 - w.R2); w.FoamL += h * (x - w.FoamL); w.FoamR += h * (y - w.FoamR);
                    outL[i] += (float)((w.L2 * body + (x - w.FoamL) * froth) * l); outR[i] += (float)((w.R2 * body + (y - w.FoamR) * froth) * r);
                }
            }
        }

        // the leaves of each ear stir when its gust is there; the wind is the same air higher up
        void Air(int n)
        {
            flutter += .3 * (White() - flutter); double shake = 1 + .5 * flutter, gl = gusts[0].Now, gr = gusts[1].Now, gw = gusts[2].Now, al = leaves * (.10 + .9 * gl) * .040 * shake, ar = leaves * (.10 + .9 * gr) * .040 * shake, low = Pass(900), hl = Pass(2300 + 2200 * gl), hr = Pass(2300 + 2200 * gr), aw = wind * (.35 + .65 * gw) * .16, w = Pass(170 + 300 * gw);
            for (int i = 0; i < n; i++)
            {
                double x = White(), y = White(); leafL1 += hl * (x - leafL1); leafL2 += low * (leafL1 - leafL2); leafR1 += hr * (y - leafR1); leafR2 += low * (leafR1 - leafR2); windL1 += w * (x * .7 + y * .4 - windL1); windL2 += w * (windL1 - windL2); windR1 += w * (y * .7 + x * .4 - windR1); windR2 += w * (windR1 - windR2);
                outL[i] += (float)((leafL1 - leafL2) * al + windL2 * aw); outR[i] += (float)((leafR1 - leafR2) * ar + windR2 * aw);
            }
        }

        // rain: far drops that run together, and near ones that can be told apart
        void Drip(int n)
        {
            double low = Pass(700), high = Pass(5200), often = 55 * rain / Rate;
            for (int i = 0; i < n; i++)
            {
                double x = White(), y = White(); rainL += high * (x - rainL); rainL2 += low * (rainL - rainL2); rainR += high * (y - rainR); rainR2 += low * (rainR - rainR2); outL[i] += (float)((rainL - rainL2) * .050 * rain); outR[i] += (float)((rainR - rainR2) * .050 * rain);
                if (Any() < often) { ref var d = ref drops[drop]; if (++drop == DROPS) drop = 0; double f = 700 + 2600 * Any() * Any(), w = 2 * Math.PI * f / Rate, r = Math.Exp(-1 / ((.003 + .006 * Any()) * Rate)), a = (.02 + .07 * Any() * Any() * Any()) * rain, p = Any(); d.C = 2 * r * Math.Cos(w); d.D = r * r; d.Y1 = 0; d.Y2 = -Math.Sin(w) / r; d.L = a * Math.Sqrt(p); d.R = a * Math.Sqrt(1 - p); d.Left = (int)(Rate * .05); }
            }
            for (int k = 0; k < DROPS; k++) { ref var d = ref drops[k]; for (int i = 0; i < n && d.Left > 0; i++, d.Left--) { double y = d.C * d.Y1 - d.D * d.Y2; d.Y2 = d.Y1; d.Y1 = y; outL[i] += (float)(y * d.L); outR[i] += (float)(y * d.R); } }
        }

        void Chirp(int n)
        {
            for (int k = 0; k < CRICKETS; k++)
            {
                ref var c = ref chirpers[k]; double l = Math.Sqrt(.5 - .45 * c.Side) * .028 * c.Loud * crickets, r = Math.Sqrt(.5 + .45 * c.Side) * .028 * c.Loud * crickets, step = 1 / Rate;
                for (int i = 0; i < n; i++)
                {
                    c.T += step; if (c.Rest > 0) { c.Rest -= step; if (c.Rest <= 0) { c.Song = 4 + 7 * Any(); c.T = 0; } continue; }
                    if (c.T >= c.Every) { c.T = 0; c.Song -= c.Every; if (c.Song <= 0) { c.Rest = .8 + 3.5 * Any(); continue; } }
                    double p = c.T * 27; if (p >= c.Pulses) continue; double u = (p - Math.Floor(p)) / .62; c.Phase += c.F * step; c.Phase -= Math.Floor(c.Phase); if (u >= 1) continue; double e = Math.Sin(Math.PI * u), y = (Math.Sin(2 * Math.PI * c.Phase) + .12 * Math.Sin(4 * Math.PI * c.Phase)) * e * e * (.6 + .4 * Math.Floor(p) / c.Pulses);
                    outL[i] += (float)(y * l); outR[i] += (float)(y * r);
                }
            }
        }

        // a bird on its perch: some phrases with a rest after each, then another one somewhere else
        void Sing(int n, double dt)
        {
            for (int k = 0; k < PERCHES; k++)
            {
                ref var p = ref perches[k]; if (p.Wait > 0) { p.Wait -= dt; continue; }
                if (p.Left <= 0) { p.Kind = (int)(Any() * 5); p.Side = Any() * 1.8 - .9; p.Near = .35 + .65 * Any(); p.Left = 2 + (int)(Any() * 4); p.K = p.N = 0; }
                if (p.K >= p.N) { if (p.N > 0) { p.N = p.K = 0; p.Left--; p.Wait = p.Left > 0 ? 2 + 4.5 * Any() : 6 + 20 * Any(); continue; } Phrase(ref p); }
                bool dove = p.Kind == 3; double loud = birds * p.Near * (dove ? .050 : .026), l = Math.Sqrt(.5 - .45 * p.Side), r = Math.Sqrt(.5 + .45 * p.Side), dull = Pass(2500 + 7000 * p.Near), step = 1 / Rate, wet = 1.15 - .6 * p.Near;
                for (int i = 0; i < n && p.K < p.N; i++, p.T += step)
                {
                    double u = (p.T - p.At[p.K]) / p.Long[p.K]; if (u < 0) continue; if (u >= 1) { p.K++; p.Phase = 0; continue; }
                    double f = p.F0[p.K] + (p.F1[p.K] - p.F0[p.K]) * u, e = Math.Sin(Math.PI * Math.Pow(u, .8)); p.Phase += f * step; p.Phase -= Math.Floor(p.Phase); double y = (Math.Sin(2 * Math.PI * p.Phase) + (dove ? .10 : .06) * Math.Sin(4 * Math.PI * p.Phase)) * e * p.Loud[p.K] * loud;
                    p.Dull += dull * (y - p.Dull); double a = p.Dull * l, b = p.Dull * r; outL[i] += (float)a; outR[i] += (float)b; roomL[i] += (float)(a * wet); roomR[i] += (float)(b * wet);
                }
            }
        }
    }
}
