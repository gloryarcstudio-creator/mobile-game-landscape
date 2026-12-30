// The salute of this game's own picture (step U1175). The page's burst is a scatter of 44 round dots of one size, lost among the lanterns and the paper petals. Here a rocket climbs on a golden
// tail that sheds embers, and opens as one of five shells, never the same twice running: a ball within a ball, a golden willow whose branches hang down, a ring round a heart of
// another colour, a ball that ends in crackling, a palm of a dozen thick branches. A spark slows in the air by its own Drag, sinks by its own Fall and draws a tail as long as the way it has
// flown in the last Tail seconds; it goes out slowly, twinkling at the end. Each burst also lights up what lies under it (Flare), and that fades within a second.
// When a rocket goes up, from where and in which weather is as in Core/Salute. Only with Grand; without it everything is the page's.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed partial class Salute
    {
        public enum Shell { None, Ember, Ball, Willow, Ring, Crackle, Palm, Crumb }
        public const int MANY = 900;                   // the most lights in the air
        public const double AIR = 1.4, FLASH = .22, LIT = 1.1;   // the page's drag; how long a burst itself is seen, and its light on the roofs
        public bool Grand;                             // this game's own shells

        // a burst just opened: where, its age, how bright, its colour (of Cols)
        public struct Flare { public double X, Y, Z, L, K; public int C; }
        public readonly List<Flare> Flares = new List<Flare>();
        Shell last; double shed;

        void Glow(double dt) { for (int k = Flares.Count - 1; k >= 0; k--) { var f = Flares[k]; f.L += dt; if (f.L >= LIT) Flares.RemoveAt(k); else Flares[k] = f; } }

        double Among(double a, double b) => a + (b - a) * Rand();
        void Send(Light q, double vx, double vy, double vz, Shell kind, int c, double life, double drag, double fall, double tail, double wide)
        {
            if (Lights.Count < MANY) Lights.Add(new Light { X = q.X, Y = q.Y, Z = q.Z, VX = vx, VY = vy, VZ = vz, M = life, C = c, Drag = drag, Fall = fall, Tail = tail, Wide = wide, Kind = kind });
        }

        void Rise(double x, double y, double z)
        {
            Lights.Add(new Light { X = x + Among(-.5, .5), Y = y, Z = z + Among(-.5, .5), VX = Among(-.35, .35), VY = Among(4.0, 4.9), VZ = Among(-.35, .35), M = Among(.85, 1.1), R = true, C = 1, Fall = 2.6, Tail = .34, Wide = .030 });
            this.Beep(520, .35, .01, "sine", 900);
        }

        // moves a light by dt; false: it is gone
        bool Fly(ref Light q, int k, double dt)
        {
            if (q.R)
            {
                if (q.L >= q.M) { Lights.RemoveAt(k); Open(q); return false; }
                if ((shed += dt) > .035) { shed = 0; Send(q, q.VX * .2 + Among(-.25, .25), q.VY * .12, q.VZ * .2 + Among(-.25, .25), Shell.Ember, 1, Among(.3, .6), 2, 1.2, .05, .012); }
            }
            else if (q.L >= q.M)
            {
                Lights.RemoveAt(k);
                if (q.Kind == Shell.Crackle)
                {
                    for (int n = 0; n < 4; n++) { Way(out double cx, out double cy, out double cz); Send(q, cx * .9, cy * .9, cz * .9, Shell.Crumb, 1, Among(.14, .34), 2, .6, .06, .016); }
                    if (k % 9 == 0) this.Beep(2200 + Rand() * 1200, .02, .006, "square");
                }
                return false;
            }
            double slow = Math.Exp(-q.Drag * dt); q.VX *= slow; q.VZ *= slow; q.VY = q.VY * slow - q.Fall * dt; q.X += q.VX * dt; q.Y += q.VY * dt; q.Z += q.VZ * dt; return true;
        }

        void Way(out double x, out double y, out double z) { y = Rand() * 2 - 1; double ph = Rand() * 6.283, w = Math.Sqrt(1 - y * y); x = Math.Cos(ph) * w; z = Math.Sin(ph) * w; }
        // the k-th of n ways that are spread evenly over a ball, a little shaken
        void Even(int k, int n, double turn, out double x, out double y, out double z)
        {
            y = 1 - 2 * (k + .5) / n + Among(-.05, .05); y = Math.Max(-1, Math.Min(1, y)); double ph = k * 2.39996 + turn + Among(-.12, .12), w = Math.Sqrt(1 - y * y); x = Math.Cos(ph) * w; z = Math.Sin(ph) * w;
        }

        void Open(Light q)
        {
            Shell kind; do kind = Shell.Ball + (int)(Rand() * 5) % 5; while (kind == last); last = kind; Burst(q, kind);
        }

        // opens a shell of this kind where the rocket q is
        public void Burst(Light q, Shell kind)
        {
            int a = (int)(Rand() * 6), b = (a + 1 + (int)(Rand() * 5)) % 6; double turn = Rand() * 6.283, vx, vy, vz; Bursts++; if (kind == Shell.Willow) a = 1;
            if (kind == Shell.Ball || kind == Shell.Crackle)
            {
                int n = kind == Shell.Ball ? 64 : 46; double out_ = Among(3.3, 3.8);
                for (int k = 0; k < n; k++) { Even(k, n, turn, out vx, out vy, out vz); double sp = out_ * Among(.94, 1.04); Send(q, vx * sp, vy * sp + .3, vz * sp, kind, a, kind == Shell.Ball ? Among(1.3, 1.8) : Among(.85, 1.25), 2.0, .75, .26, .026); }
                if (kind == Shell.Ball) for (int k = 0; k < 26; k++) { Even(k, 26, turn, out vx, out vy, out vz); double sp = out_ * .48; Send(q, vx * sp, vy * sp + .3, vz * sp, kind, b, Among(1.1, 1.5), 2.0, .75, .20, .026); }
            }
            else if (kind == Shell.Willow)
                for (int k = 0; k < 52; k++) { Even(k, 52, turn, out vx, out vy, out vz); double sp = Among(2.5, 3.0); Send(q, vx * sp, vy * sp + .7, vz * sp, kind, a, Among(2.1, 2.8), 1.7, 1.25, .85, .019); }
            else if (kind == Shell.Palm)
                for (int k = 0; k < 14; k++) { double ph = turn + k * 6.283 / 14, up = Among(.25, .75), w = Math.Sqrt(1 - up * up), sp = Among(3.2, 3.7); Send(q, Math.Cos(ph) * w * sp, up * sp, Math.Sin(ph) * w * sp, kind, a, Among(1.6, 2.0), 1.6, 1.7, .60, .050); }
            else
            {
                double tip = Among(.3, .9), ct = Math.Cos(tip), st = Math.Sin(tip), cy = Math.Cos(turn), sy = Math.Sin(turn), sp = Among(3.4, 3.8);
                for (int k = 0; k < 40; k++) { double ph = k * 6.283 / 40, x = Math.Cos(ph), z = Math.Sin(ph), y = z * st; z *= ct; Send(q, (x * cy - z * sy) * sp, y * sp + .3, (x * sy + z * cy) * sp, kind, a, Among(1.4, 1.7), 2.0, .7, .22, .030); }
                for (int k = 0; k < 24; k++) { Even(k, 24, turn, out vx, out vy, out vz); Send(q, vx * 1.6, vy * 1.6 + .3, vz * 1.6, kind, b, Among(1.1, 1.5), 2.0, .7, .18, .026); }
            }
            Flares.Add(new Flare { X = q.X, Y = q.Y, Z = q.Z, K = kind == Shell.Willow ? .8 : 1, C = a });
            this.Beep(80 + Rand() * 30, .3, .05, "sine", 40);
            for (int k = 0; k < 4; k++) { double f = 1800 + Rand() * 900; this.Beep(f, .03, .008, "square", 0, .25 + k * .07 + Rand() * .05); }
            if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SAY, 3.2f);
        }

        // how bright a light is: it burns steadily, then goes out slowly, and twinkles while it does
        double Shine(Light q, int n, double t)
        {
            if (q.R) return 1; double left = (q.M - q.L) / q.M, end = Math.Min(1, left * 2.2), wink = Math.Max(0, 1 - left * 2.4);
            return end * (1 - wink * (.35 + .35 * Math.Sin(t * 27 + q.VX * 40 + q.VZ * 31)));
        }

        // how bright the flares are over the village now, and which is the brightest of them (-1: none)
        public int Brightest(out double k)
        {
            k = 0; int which = -1; for (int n = 0; n < Flares.Count; n++) { double l = Lit(Flares[n]); if (l > k) { k = l; which = n; } }
            return which;
        }
        public static double Lit(Flare f) { double u = f.L / LIT; return f.K * Math.Min(1, f.L / .05) * (1 - u) * (1 - u); }
    }
}
