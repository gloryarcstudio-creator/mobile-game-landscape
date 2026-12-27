// The smoking hill of the warm land (step U289), the prototype's updateVlk412 (VLK, vlkOk, vlkPuff, vlkBreath): the crater of land
// 7's volcano (the cone's centre VLK_X, VLK_Z) smokes. A puff every .5 s rises from the crater floor (.25 over the ground at the
// centre), climbing .42–.52 a second and slowing to a third, growing from .2 to about 1.1 over its 10–12.5 s life, drifting with the
// wind (.25 + .35 of its strength a second) and shrinking away in its last fifth; up to 30 puffs, grey turning paler as they age.
// Every 45–75 s the hill breathes: for 1.6 s bigger, darker puffs every .22 s and a low rumble when near. At dusk an orange glow
// lies in the crater. Shown while land 7 is open, the camera under 80 and the crater within 45 of the view; it fades in and out.
// The chronicle and a message on the first breath near. Looks and sound only, nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class SmokingHill
    {
        public const string CHRON = "vlk412";       // «Дымная гора на Тёплой земле глухо вздохнула и выпустила облако дыма»
        public const string SEEN_T = "Дымная гора глухо вздохнула: над кратером поднялось тёмное облако";
        public const int N = 30;
        public const double X = 44.6, Z = 115.4;    // VLK_X, VLK_Z
        public static readonly int GLOW = 0xff7a2e;
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve = () => 0, WindA = () => 0, WindS = () => .5;   // eve; wind.a, wind.s
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool ReducedMotion, Hold;            // Hold: frozen (G.vlkHold)
        public Func<string, bool> ChronOnce;
        public Func<double> Lake;                   // step U972: how high the lava stands in the crater: the smoke rises from it and is lit by it in the evening; null or not a number: there is none
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        // a puff: place, height over the crater, age, life, size from and to, speed up, grey, phase, a breath's
        public sealed class Puff { public double X, Z, Y, Age, L, R0, R1, V, G, Ph; public bool Big; }

        // VLK
        public double K, Sp, Bt = 50, Breath, MaxH;
        public int Breaths, Dark;
        public bool Said;
        public readonly List<Puff> P = new List<Puff>();
        // drawn: NPuff puffs at At [x, y, z, width, height, depth] in their colours Col [r, g, b] (linear); the glow while GlowShown
        // at GlowAt [x, y, z, width, height, depth] with its opacity GlowA
        public double Foot;                         // step U972: from how high the smoke rises
        public int NPuff; public bool GlowShown; public double GlowA;
        public readonly double[][] At = new double[N][], Col = new double[N][];
        public readonly double[] Part = new double[N], Whole = new double[N];   // step U723: which part of its life a drawn puff has behind it; its size before it shrinks away
        public readonly double[] GlowAt = new double[6];
        readonly LandShape land; readonly Lands lands;

        public SmokingHill(LandShape land, Lands lands, int seed = 412)
        {
            this.land = land; this.lands = lands;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) { At[k] = new double[6]; Col[k] = new double[3]; }
        }

        public bool Ok() => lands.LandOpen(7) && CamDist() < 80 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 45;   // vlkOk

        // vlkPuff(big)
        void Blow(bool big)
        {
            if (P.Count >= N) P.RemoveAt(0);
            double a = Rand() * 6.283, rr = Rand() * .35;
            var p = new Puff { X = X + Math.Sin(a) * rr, Z = Z + Math.Cos(a) * rr, Y = 0, Age = 0, Big = big };
            p.L = big ? 8 + Rand() * 2 : 10 + Rand() * 2.5;
            p.R0 = big ? .35 : .2 + Rand() * .08;
            p.R1 = big ? 1.45 + Rand() * .3 : .95 + Rand() * .3;
            p.V = big ? .66 : .42 + Rand() * .1;
            p.G = big ? .4 + Rand() * .08 : .64 + Rand() * .14;
            p.Ph = Rand() * 6.28;
            P.Add(p);
        }

        // vlkBreath(): the hill breathes
        public bool Breathe() { Breath = 1.6; Bt = 45 + Rand() * 30; Breaths++; return true; }

        // step U974: somebody touches the crater: the hill draws its next breath now, if it is not breathing already
        public bool Rouse() { if (!(K > .5) || Hold || Breath > 0) return false; Bt = 0; return true; }

        // updateVlk412(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt); bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .6));
            if (!(K > 0)) { NPuff = 0; GlowShown = false; if (!lands.LandOpen(7)) P.Clear(); return; }
            double kk = K, m = ReducedMotion ? 0 : 1, lava = Lake != null ? Lake() : double.NaN, y0 = Lake != null && !double.IsNaN(lava) ? lava + .22 : land.SampleY(X, Z) + .25, warm = double.IsNaN(lava) ? 0 : TerraMath.SStep(.15, .6, Eve());
            Foot = y0; bool near = CamDist() < 40 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 20;
            if (!Hold)
            {
                if ((Bt -= d) <= 0)
                {
                    Breathe();
                    if (near)
                    {
                        Tone?.Invoke(48, 2.4, .022, "sawtooth", 36, 0); Tone?.Invoke(75, 1.6, .012, "triangle", 50, .2);
                        if (!Said) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.4f); }
                    }
                }
                if (Breath > 0) { Breath -= d; if ((Sp -= d) <= 0) { Sp = .22; Blow(true); } }
                else if ((Sp -= d) <= 0) { Sp = .5; Blow(false); }
                double ws = (.25 + .35 * WindS()) * m, wx = Math.Cos(WindA()) * ws, wz = Math.Sin(WindA()) * ws;
                for (int q = P.Count - 1; q >= 0; q--)
                {
                    var p = P[q]; p.Age += d;
                    if (p.Age >= p.L) { P.RemoveAt(q); continue; }
                    double f = p.Age / p.L, dr = TerraMath.SStep(.05, .4, f);
                    p.Y += p.V * (1 - .65 * f) * d; p.X += wx * dr * d; p.Z += wz * dr * d;
                }
            }
            int n = 0, dk = 0; double mh = 0;
            foreach (var p in P)
            {
                double f = p.Age / p.L, r = (p.R0 + (p.R1 - p.R0) * Math.Sqrt(f)) * (1 - TerraMath.SStep(.8, 1, f)) * kk;
                if (r < .01) continue;
                double y = y0 + p.Y + .08 * Math.Sin(t * .9 + p.Ph) * m;
                var o = At[n]; o[0] = p.X + TerraMath.Wdx(p.X, p.Z); o[1] = y; o[2] = p.Z + TerraMath.Wdz(p.X, p.Z); o[3] = r; o[4] = r * .82; o[5] = r;
                double gr = Math.Min(.86, p.G + .2 * f); var c = Col[n]; c[0] = gr; c[1] = gr * .985; c[2] = gr * .965;
                if (warm > 0) { double w = warm * .85 * (1 - TerraMath.SStep(.05, .55, f)); c[0] += (1 - c[0]) * w; c[1] += (.36 - c[1]) * w; c[2] += (.10 - c[2]) * w; }
                Part[n] = f; Whole[n] = p.R0 + (p.R1 - p.R0) * Math.Sqrt(f); n++; mh = Math.Max(mh, p.Y); if (p.Big) dk++;
            }
            NPuff = n; MaxH = Math.Max(MaxH, mh); Dark = dk;
            double gl = TerraMath.SStep(.25, .75, Eve()) * kk;
            GlowShown = gl > .01;
            if (GlowShown)
            {
                GlowAt[0] = X + TerraMath.Wdx(X, Z); GlowAt[1] = y0 - .18; GlowAt[2] = Z + TerraMath.Wdz(X, Z); GlowAt[3] = 1.05; GlowAt[4] = .22; GlowAt[5] = 1.05;
                GlowA = gl * (.55 + .15 * Math.Sin(t * 2.3) * m);
            }
        }
    }
}
