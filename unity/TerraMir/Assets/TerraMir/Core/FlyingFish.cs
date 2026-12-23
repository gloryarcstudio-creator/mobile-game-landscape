// Flying fish off the southern shores (step U254), the prototype's updateLrb373, looks and sound only: while the Far land or the Bird
// Island is open, the view south of row PH2 + 1, before the evening (eve under .85), no rain or storm over .3, the camera within 42
// (the page also waits out the winter; the port has summer only). Every 25 to 45 s (the first after 15; another try 6 s after a
// failed one) it takes a point within 12 of the view, on the screen, in open sea, and a heading across the view (± 1 rad, either way)
// whose run from 3.5 back to 8 on, 1.2 to each side, is all open sea. A school of 7 (starting up to .7 s apart, ± .7 to the side
// and fanning out, 1.8 to 2.2 a second): .45 s taxiing (coming up, nose up, tail beating, a wake of drops), a glide of 1.1 to 1.6 s
// (.28 to .45 high, fins spread); half touch the water with the tail for .3 s and glide again .6 to 1 s (.14 to .24 high); then
// they splash in (drops, a ripple, a soft note near the view). Drawn 1.8 times their size. They leave when the lands close, the
// camera goes past 60 or the view 25 from their point. The chronicle and a message once the school flies near the view. Nothing is
// saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class FlyingFish : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U635
        public const string CHRON = "lrb373";       // «У южных берегов из воды выпрыгнула стайка летучих рыб и пролетела над волнами»
        public const string SEEN_T = "Летучие рыбы расправили плавники, как крылья, и пролетели над волнами";
        public const int FISH = 7, MAX_DROPS = 48;
        public const double S = 1.8;                // the fish's size
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve;                    // eve
        public Func<double> WetK;                   // weather.k while it rains or storms, else 0
        public Func<double> WaterY = () => LandShape.WATER;   // water.position.y
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30, CamYaw = () => 0;
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public Action<double, double> Ripple;       // ripple(x, z)
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public sealed class Fish { public double D, O, A, Dr, V, G1, G2, H1, H2, End, Wk, Ry; public bool Two; public int Ph; }
        public sealed class Drop { public double X, Y, Z, Vx, Vy, Vz, T; }

        // LRB
        public string St = "off", Why = "";
        public double Cool = 15, T, Px, Pz, Sx, Sz, H, Dx, Dz, MaxH, MaxS, End;
        public int N, Dry, Splash, Tones;
        public bool Hold, Said;
        public readonly List<Fish> F = new List<Fish>();
        public readonly List<Drop> Dr = new List<Drop>();
        // drawn while Drawn: fish k while Shown[k] at At[k] [x, y, z (warped), turn about y, pitch about x, bank about z (YXZ), fins
        // spread]: each fin on it at (± .014, 0, .025), turned about y by the sweep (the left by π minus it), then about z by .12 × the
        // spread; NDrop drops at DropAt [x, y, z (warped)]
        public bool Drawn;
        public readonly bool[] Shown = new bool[FISH];
        public readonly double[][] At = new double[FISH][];
        public int NDrop;
        public readonly double[][] DropAt = new double[MAX_DROPS][];
        readonly LandShape land; readonly Lands lands; readonly Construction sites;

        public FlyingFish(LandShape land, Lands lands, Construction sites, int seed = 373)
        {
            this.land = land; this.lands = lands; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < FISH; k++) At[k] = new double[7];
            for (int k = 0; k < MAX_DROPS; k++) DropAt[k] = new double[3];
        }

        bool Open() => lands.LandOpen(5) || lands.LandOpen(6);

        // lrbOk()
        bool Ok() => Open() && CamZ() > Albatross.PH2 + 1 && (Eve != null ? Eve() : 0) < .85 && !((WetK != null ? WetK() : 0) > .3) && CamDist() < 42;

        // dlpWet(x, z)
        bool Wet(double x, double z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            if (i < 1 || j < 1 || i > land.W - 2 || j > land.H - 2) return false;
            for (int b = -1; b <= 1; b++)
                for (int a = -1; a <= 1; a++)
                {
                    int c = land.Idx(i + a, j + b);
                    if (!sites.WaterAt(c) || lands.Hidden(c)) return false;
                }
            return true;
        }

        static readonly double[] SIDES = { -1.2, 0, 1.2 };
        static readonly double[] TURNS = { 0, .35, -.35, .7, -.7, 1, -1 };

        // lrbRun(x, z, dx, dz)
        bool Run(double x, double z, double dx, double dz)
        {
            for (double t = -.5; t <= 8; t += .5)
                foreach (double o in SIDES)
                    if (!Wet(x + dx * t + dz * o, z + dz * t - dx * o)) return false;
            return true;
        }

        // lrbStart()
        public bool Start()
        {
            Why = "";
            if (St != "off") { Why = "busy"; return false; }
            if (!Open()) { Why = "closed"; return false; }
            for (int q = 0; q < 80; q++)
            {
                double a = Rand() * 6.283, d = Rand() * 12, x = CamX() + Math.Sin(a) * d, z = CamZ() + Math.Cos(a) * d;
                if (!Wet(x, z)) continue;
                if (Project != null)
                {
                    var v = Project(x + TerraMath.Wdx(x, z), WaterY(), z + TerraMath.Wdz(x, z));
                    if (v[2] >= 1 || Math.Abs(v[0]) > .75 || Math.Abs(v[1]) > .65) continue;
                }
                if (!sites.OpenWater(Guide.CellAt(land, x, z))) continue;
                int sg0 = Rand() < .5 ? 1 : -1;
                foreach (double da in TURNS)
                    for (int w = 0; w < 2; w++)
                    {
                        int sg = w == 0 ? sg0 : -sg0;
                        double h = CamYaw() + sg * Math.PI / 2 + da, dx = Math.Sin(h), dz = Math.Cos(h), sx = x - dx * 3.5, sz = z - dz * 3.5;
                        if (!Run(sx, sz, dx, dz)) continue;
                        F.Clear();
                        double end = double.NegativeInfinity;
                        for (int i = 0; i < FISH; i++)
                        {
                            var f = new Fish { G1 = 1.1 + Rand() * .5 };
                            f.Two = Rand() < .5; f.G2 = f.Two ? .6 + Rand() * .4 : 0;
                            f.D = i == 0 ? 0 : Rand() * .7; f.O = (Rand() - .5) * 1.4; f.A = (Rand() - .5) * .8; f.Dr = (Rand() - .5) * .1; f.V = 1.8 + Rand() * .4;
                            f.H1 = .28 + Rand() * .17; f.H2 = .14 + Rand() * .1; f.End = .45 + f.G1 + (f.Two ? .3 + f.G2 : 0); f.Ph = 0; f.Wk = 0; f.Ry = Rand() * 6;
                            F.Add(f);
                            end = Math.Max(end, f.D + f.End);
                        }
                        St = "on"; T = 0; Px = x; Pz = z; Sx = sx; Sz = sz; H = h; Dx = dx; Dz = dz; Said = false; MaxH = 0; MaxS = 0; Dry = 0; Splash = 0; End = end + 1.2;
                        N++;
                        return true;
                    }
            }
            Why = "nosea";
            return false;
        }

        // lrbEnd()
        void Stop()
        {
            St = "off"; Cool = 25 + Rand() * 20; Hold = false; Dr.Clear(); NDrop = 0; Drawn = false;
            for (int k = 0; k < FISH; k++) Shown[k] = false;
        }

        // lrbFish(f, t): [run, y, pitch, fins, tail, in the air, phase] or null
        double[] At1(Fish f, double t)
        {
            double wl = WaterY();
            if (t < 0 || t >= f.End) return null;
            double s = f.V * t, y, p, fin, tail = 0, air = 0, ph;
            if (t < .45) { double k = Math.Min(1, t / .15); y = wl - .1 + .12 * k; p = -.35 * k; fin = Math.Min(1, t / .4) * .8; tail = 1; ph = 1; }
            else if (t < .45 + f.G1) { double u = (t - .45) / f.G1; y = wl + .02 + f.H1 * Math.Sin(Math.PI * u); p = -Math.Atan(f.H1 * Math.PI * Math.Cos(Math.PI * u) / (f.G1 * f.V)) * .8; fin = 1; air = 1; ph = 2; }
            else if (t < .75 + f.G1) { y = wl + .02; p = -.3; fin = .85; tail = 1; ph = 3; }
            else { double u = (t - .75 - f.G1) / f.G2; y = wl + .02 + f.H2 * Math.Sin(Math.PI * u); p = -Math.Atan(f.H2 * Math.PI * Math.Cos(Math.PI * u) / (f.G2 * f.V)) * .8; fin = 1; air = 1; ph = 4; }
            return new[] { s, y, p, fin, tail, air, ph };
        }

        // lrbXZ(f, s)
        void XZ(Fish f, double s, out double x, out double z)
        {
            double u = s + f.A, o = f.O + f.Dr * s;
            x = Sx + Dx * u + Dz * o; z = Sz + Dz * u - Dx * o;
        }

        // lrbDrops(x, y, z, n, up)
        void Drops(double x, double y, double z, int n, double up)
        {
            if (ReducedMotion) return;
            for (int k = 0; k < n && Dr.Count < MAX_DROPS; k++)
            {
                double a = Rand() * 6.283, r = .08 + Rand() * .18;
                Dr.Add(new Drop { X = x, Y = y, Z = z, Vx = Math.Sin(a) * r, Vz = Math.Cos(a) * r, Vy = up * (.6 + Rand() * .5), T = 0 });
            }
        }

        // updateLrb373(dt, t)
        public void Update(double dt, double t)
        {
            if (St == "off")
            {
                if ((Cool -= dt) <= 0) { Cool = 6; if (Ok() && Start()) Cool = 0; }
                return;
            }
            double cx = CamX(), cz = CamZ();
            if (!Open() || CamDist() > 60 || TerraMath.JsHypot(cx - Px, cz - Pz) > 25) { Stop(); return; }
            double h = Hold ? 0 : dt;
            T += h;
            double wl = WaterY(), m = ReducedMotion ? 0 : 1;
            bool near = CamDist() < 36 && TerraMath.JsHypot(cx - Px, cz - Pz) < 14;
            if (T >= End) { Stop(); return; }
            for (int i = 0; i < F.Count; i++)
            {
                var f = F[i];
                var q = At1(f, T - f.D);
                int ph = q != null ? (int)q[6] : (T - f.D < 0 ? 0 : 5);
                if (ph != f.Ph)
                {
                    XZ(f, q != null ? q[0] : f.V * f.End, out double ex, out double ez);
                    if (ph == 1) { Ripple?.Invoke(ex, ez); if (near) { Tones++; this.Beep(900, .05, .004, "sine", 500); } }
                    else if (ph == 3) { Drops(ex, wl, ez, 3, .7); Ripple?.Invoke(ex, ez); }
                    else if (ph == 5) { Drops(ex, wl, ez, 6, 1); Ripple?.Invoke(ex, ez); Splash++; if (near) { this.Beep(520 + Rand() * 120, .07, .006, "sine", 180); Tones++; } }
                    f.Ph = ph;
                }
                if (q == null) { Shown[i] = false; continue; }
                double sx = q[0], y = q[1], p = q[2], fin = q[3], tail = q[4], air = q[5];
                XZ(f, sx, out double x, out double z);
                if (air != 0) { MaxH = Math.Max(MaxH, y - wl); if (!Wet(x, z)) Dry++; }
                MaxS = Math.Max(MaxS, sx + f.A);
                if (tail != 0 && (f.Wk -= h) <= 0) { f.Wk = .06; Drops(x - Dx * .12, wl, z - Dz * .12, 1, .6); }
                double wag = tail != 0 ? .18 * Math.Sin(t * 38 + f.Ry) * m : 0, roll = air != 0 ? .08 * Math.Sin(t * 3 + f.Ry) * m : 0;
                var o = At[i];
                o[0] = x + TerraMath.Wdx(x, z); o[1] = y; o[2] = z + TerraMath.Wdz(x, z); o[3] = H + wag; o[4] = p; o[5] = roll; o[6] = fin;
                Shown[i] = true;
            }
            Drawn = true;
            if (!Said && near && T > .8)
            {
                Said = true;
                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.4f);
            }
            for (int j = Dr.Count - 1; j >= 0; j--)
            {
                var d = Dr[j];
                d.T += h; d.X += d.Vx * h; d.Z += d.Vz * h; d.Y += d.Vy * h; d.Vy -= 4 * h;
                if (d.Y < wl - .02 || d.T > 1.2) Dr.RemoveAt(j);
            }
            int n = 0;
            foreach (var d in Dr) { var a = DropAt[n++]; a[0] = d.X + TerraMath.Wdx(d.X, d.Z); a[1] = d.Y; a[2] = d.Z + TerraMath.Wdz(d.X, d.Z); }
            NDrop = n;
        }
    }
}
