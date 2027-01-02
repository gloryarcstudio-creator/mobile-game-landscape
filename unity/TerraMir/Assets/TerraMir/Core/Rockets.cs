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
        public enum Shell { None, Ember, Ball, Willow, Ring, Crackle, Palm, Crumb, Heart, Star, Flower, Butterfly, Fish }      // from Heart on: pictures (step U1271)
        public const int MANY = 900;                   // the most lights in the air
        public const double AIR = 1.4, FLASH = .22, LIT = 1.1;   // the page's drag; how long a burst itself is seen, and its light on the roofs
        public bool Grand;                             // this game's own shells

        // a burst just opened: where, its age, how bright, its colour (of Cols)
        public struct Flare { public double X, Y, Z, L, K; public int C; }
        public readonly List<Flare> Flares = new List<Flare>();
        Shell last; double shed; public int Most = MANY;       // step U1271: over the bay there may be more
        // step U1271: a rocket that climbs from one point to another in so many seconds and is just gone there: what opens is told by Open1
        public void Launch(double x0, double y0, double z0, double x1, double y1, double z1, double life)
        {
            double fall = 1.7 * (y1 - y0) / (life * life); Lights.Add(new Light { X = x0, Y = y0, Z = z0, VX = (x1 - x0) / life, VY = (y1 - y0) / life + .5 * fall * life, VZ = (z1 - z0) / life, M = life, R = true, Mute = true, C = 1, Fall = fall, Tail = .30, Wide = .034 }); this.Beep(480 + 80 * Rand(), life * .5, .010, "sine", 950);
        }
        // opens this shell there in these colours (of Cols); yaw: which way those look who see it, for the pictures; size: how much larger than over the hall
        public void Open1(double x, double y, double z, Shell kind, int a, int b, double yaw, double size = 1) { dyeA = a; dyeB = b; facing = yaw; large = size; Burst(new Light { X = x, Y = y, Z = z }, kind); dyeA = dyeB = -1; large = 1; }
        // one spark of a golden fountain that stands over a tube
        public void Spout(double x, double y, double z, double power) { double a = Rand() * 6.283, r = Among(0, .42); Send(new Light { X = x, Y = y, Z = z }, Math.Cos(a) * r, Among(3.0, 4.1) * power, Math.Sin(a) * r, Shell.Ember, 1, Among(.8, 1.25) * (.5 + .5 * power), .5, 3.4, .11, .016); }
        int dyeA = -1, dyeB = -1; double facing, large = 1;

        void Glow(double dt) { for (int k = Flares.Count - 1; k >= 0; k--) { var f = Flares[k]; f.L += dt; if (f.L >= LIT) Flares.RemoveAt(k); else Flares[k] = f; } }

        double Among(double a, double b) => a + (b - a) * Rand();
        void Send(Light q, double vx, double vy, double vz, Shell kind, int c, double life, double drag, double fall, double tail, double wide)
        {
            if (Lights.Count < Most) Lights.Add(new Light { X = q.X, Y = q.Y, Z = q.Z, VX = vx * large, VY = vy * large, VZ = vz * large, M = life, C = c, Drag = drag, Fall = fall, Tail = tail, Wide = wide * (.35 + .65 * large), Kind = kind });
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
                if (q.L >= q.M) { Lights.RemoveAt(k); if (!q.Mute) Open(q); return false; }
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
            int a = (int)(Rand() * 6), b = (a + 1 + (int)(Rand() * 5)) % 6; double turn = Rand() * 6.283, vx, vy, vz; Bursts++; if (kind == Shell.Willow) a = 1; if (dyeA >= 0) { a = dyeA; b = dyeB; }
            if (kind >= Shell.Heart) foreach (var p in Drawn(kind)) { double c = Math.Cos(facing), s = Math.Sin(facing), k = 2.35 * Among(.99, 1.01); Send(q, p[0] * c * k + Among(-.02, .02), p[1] * k + .12, -p[0] * s * k + Among(-.02, .02), kind, p[2] > 0 ? b : a, Among(1.75, 2.15), PICTURE, .16, .11, .030); }
            else if (kind == Shell.Ball || kind == Shell.Crackle)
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

        // ---- step U1271: pictures of lights: every spark flies as far as its point lies from the middle, slows down and hangs there. A point: to the side, up, and 1 for the second colour
        const double PICTURE = 1.5; static readonly Dictionary<Shell, List<double[]>> pictures = new Dictionary<Shell, List<double[]>>();
        public static List<double[]> Drawn(Shell kind)
        {
            if (pictures.TryGetValue(kind, out var p)) return p; p = new List<double[]>(); void Dot(double x, double y, int c = 0) => p.Add(new[] { x, y, c });
            // along a closed line, n points at even distances
            void Line(Func<double, double[]> at, int n, int c = 0, bool open = false) { const int FINE = 400; var way = new double[FINE + 1]; var was = at(0); for (int k = 1; k <= FINE; k++) { var q = at((double)k / FINE); way[k] = way[k - 1] + Math.Sqrt((q[0] - was[0]) * (q[0] - was[0]) + (q[1] - was[1]) * (q[1] - was[1])); was = q; } int i = 0; for (int k = 0; k < n; k++) { double to = way[FINE] * k / (open ? n - 1 : n); while (i < FINE && way[i] < to) i++; var q = at((double)i / FINE); Dot(q[0], q[1], c); } }
            if (kind == Shell.Heart) { double[] H(double t, double k) { double w = 6.28319 * t, s = Math.Sin(w); return new[] { k * 1.06 * s * s * s, k * (13 * Math.Cos(w) - 5 * Math.Cos(2 * w) - 2 * Math.Cos(3 * w) - Math.Cos(4 * w)) / 15.5 + .10 }; } Line(t => H(t, 1), 54); Line(t => H(t, .52), 24, 1); }
            else if (kind == Shell.Star) { double[] S(double t, double k) { double w = 10 * t; int n = (int)w; double f = w - n; double[] P(int q) { double r = q % 2 == 0 ? 1.12 : .46, v = Math.PI * q / 5; return new[] { k * r * Math.Sin(v), k * r * Math.Cos(v) }; } var g = P(n); var h = P(n + 1); return new[] { g[0] + (h[0] - g[0]) * f, g[1] + (h[1] - g[1]) * f }; } Line(t => S(t, 1), 60); Line(t => S(t, .42), 20, 1); }
            else if (kind == Shell.Flower) { Line(t => { double w = 6.28319 * t, r = .48 + .62 * Math.Pow(Math.Abs(Math.Cos(2.5 * w)), .75); return new[] { r * Math.Sin(w), r * Math.Cos(w) }; }, 76); Line(t => new[] { .24 * Math.Sin(6.28319 * t), .24 * Math.Cos(6.28319 * t) }, 14, 1); }
            else if (kind == Shell.Butterfly)
                foreach (int s in new[] { -1, 1 })
                {
                    double[] Wing(double t, double ax, double ay, double along, double lx, double ly) { double w = 6.28319 * t, e = ly * Math.Sin(w) * (.72 + .28 * -Math.Cos(w)), r = lx * (1 - Math.Cos(w)) * .5; return new[] { s * (ax + r * Math.Cos(along) - e * Math.Sin(along)), ay + r * Math.Sin(along) + e * Math.Cos(along) }; }
                    Line(t => Wing(t, .07, .10, .62, 1.28, .46), 30); Line(t => Wing(t, .07, -.06, -.72, .98, .36), 22); Line(t => Wing(t, .34, .30, .62, .56, .19), 9, 1); Line(t => new[] { s * (.03 + .26 * t * t), .42 + .42 * t }, 5, 1, true); if (s > 0) Line(t => new[] { 0, -.52 + .92 * t }, 11, 1, true);
                }
            else if (kind == Shell.Fish) { Line(t => { double w = 6.28319 * t; return new[] { .18 + .88 * Math.Cos(w), .50 * Math.Sin(w) * (1 - .18 * Math.Cos(w)) }; }, 42); Line(t => t < .34 ? new[] { -.68 - .50 * t / .34, .06 + .40 * t / .34 } : t < .66 ? new[] { -1.18 + .22 * (1 - Math.Abs(t - .5) / .16), .46 - .92 * (t - .34) / .32 } : new[] { -1.18 + .50 * (t - .66) / .34, -.46 + .40 * (t - .66) / .34 }, 22, 0, true); Line(t => new[] { .66 + .07 * Math.Sin(6.28319 * t), .13 + .07 * Math.Cos(6.28319 * t) }, 5, 1); Line(t => new[] { .30 - .16 * Math.Sin(3.14159 * t), -.30 + .60 * t }, 9, 1, true); Dot(1.28, .30, 1); Dot(1.40, .52, 1); Dot(1.34, .78, 1); }
            pictures[kind] = p; return p;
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
