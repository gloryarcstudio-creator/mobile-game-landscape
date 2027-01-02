// The salute over the hall (step U636), the prototype's updateFireworks (fwSalvo, fwRocket, fwBurst). There it rises from the New Year tree, and this game
// has summer all year; here it belongs to the festivals. While a festival by the hall lasts (Folk.FestT) and it is dusk (eve over .4) without a heavy rain, a
// rocket goes up from the hall's roof every 1.2 to 2.5 s, the first one a second after the festival begins; the great festival of the archipelago (longer
// than 14 s) has its salute at any hour, two rockets at a time. A rocket climbs .8 to 1.05 s and bursts into 44 sparks of one colour or two, out of six,
// which fly out at 1.9 to 2.4 a second, slow down, sink and die after 1.3 to 2 s, twinkling. At most 420 lights are in the air. The first burst is noted in the
// chronicle, with a message. Looks and sound only: nothing is saved. The rockets of this game's own picture are in Core/Rockets (step U1175).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed partial class Salute : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }
        public const int N = 420;                      // FW_N
        public const double SIZE = .42, GREAT = 14;    // a light's size on the page (PointsMaterial); a longer festival is the great one
        public const string CHRON = "fw1";             // «Над ёлкой у ратуши впервые взлетел салют»
        public const string SAY = "Над ратушей взлетел салют!";
        public static readonly int[] Cols = { 0xff6b6b, 0xffd166, 0x7bdff2, 0xb8f27c, 0xf28ab0, 0xc3a6ff };   // FW_COL

        public struct Light { public double X, Y, Z, VX, VY, VZ, L, M; public bool R; public int C; public double Drag, Fall, Tail, Wide; public Shell Kind; public bool Mute; }   // R: a rocket; L, M: its age and its span; C: its colour

        public Func<double> Rand;                      // Math.random
        public Func<double> Eve, Fest, RainK;          // eve; festT; weather.k while it rains, else 0
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public readonly List<Light> Lights = new List<Light>();   // fws
        public double T = 1, Qt;                       // fwT, fwQT
        public int Q, Bursts;                          // fwQ, fwBursts
        bool great;

        public Salute(int seed = 636) { Rand = new Random(seed).NextDouble; }

        // fwOk
        public bool Ok()
        {
            double fest = Fest != null ? Fest() : 0;
            if (fest <= 0) great = false; else if (fest > GREAT) great = true;
            return fest > 0 && (great || (Eve != null ? Eve() : 0) > .4) && !(RainK != null && RainK() > .5);
        }

        public void Salvo(int n) { Q = Math.Min(8, Q + n); Qt = 0; }

        // x, y, z: where the rockets start from, over the hall's roof; up: there is a hall and it is not hidden
        public void Update(double dt, bool up, double x, double y, double z)
        {
            Glow(dt);
            if (up && Ok()) { if ((T -= dt) <= 0) { T = 1.2 + Rand() * 1.3; Salvo(great ? 2 : 1); } } else T = 1;
            if (!up) Q = 0; else if (Q > 0 && (Qt -= dt) <= 0) { Q--; Qt = .35 + Rand() * .3; Rocket(x, y, z); }
            for (int k = Lights.Count - 1; k >= 0; k--)
            {
                var q = Lights[k]; q.L += dt; if (Grand) { if (!Fly(ref q, k, dt)) continue; Lights[k] = q; continue; }
                if (q.R) { q.VY -= 2.6 * dt; if (q.L >= q.M) { Lights.RemoveAt(k); Burst(q); continue; } }
                else { double d = Math.Max(0, 1 - dt * 1.4); q.VX *= d; q.VZ *= d; q.VY = q.VY * d - 1.1 * dt; if (q.L >= q.M) { Lights.RemoveAt(k); continue; } }
                q.X += q.VX * dt; q.Y += q.VY * dt; q.Z += q.VZ * dt; Lights[k] = q;
            }
        }

        // how bright the n-th light is at the moment t
        public double Bright(int n, double t)
        {
            var q = Lights[n]; if (Grand) return Shine(q, n, t); if (q.R) return 1;
            return Math.Min(1, (q.M - q.L) / q.M * 1.6) * (q.L < .08 ? q.L / .08 : 1) * (.7 + .3 * Math.Sin(t * 30 + n));
        }

        void Rocket(double x, double y, double z)
        {
            if (Grand) { Rise(x, y, z); return; }
            double px = x + (Rand() - .5) * .6, pz = z + (Rand() - .5) * .6, vx = (Rand() - .5) * .5, vy = 3.8 + Rand() * 1.1, vz = (Rand() - .5) * .5, m = .8 + Rand() * .25;
            Lights.Add(new Light { X = px, Y = y, Z = pz, VX = vx, VY = vy, VZ = vz, M = m, R = true, C = (int)(Rand() * 6) });
            this.Beep(520, .35, .01, "sine", 900);
        }

        void Burst(Light q)
        {
            if (Grand) { Open(q); return; }
            int a = (int)(Rand() * 6), b = Rand() < .5 ? a : (int)(Rand() * 6); Bursts++;
            for (int k = 0; k < 44 && Lights.Count < N; k++)
            {
                double u = Rand() * 2 - 1, ph = Rand() * 6.283, w = Math.Sqrt(1 - u * u), sp = 1.9 + Rand() * .5;
                Lights.Add(new Light { X = q.X, Y = q.Y, Z = q.Z, VX = Math.Cos(ph) * w * sp, VY = u * sp + .3, VZ = Math.Sin(ph) * w * sp, M = 1.3 + Rand() * .7, C = k % 2 != 0 ? a : b });
            }
            this.Beep(80 + Rand() * 30, .3, .05, "sine", 40);
            for (int k = 0; k < 4; k++) { double f = 1800 + Rand() * 900; this.Beep(f, .03, .008, "square", 0, .25 + k * .07 + Rand() * .05); }
            if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SAY, 3.2f);
        }
    }
}
