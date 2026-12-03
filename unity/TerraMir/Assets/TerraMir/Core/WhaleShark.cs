// A whale shark off the southern lands (step U269), the prototype's updateWsh387 (WSH, wshStart, wshEnd), looks and sound only: while
// the Far land or the Bird Island is open, the view south of row PH2 + 1, before the evening (eve under .8), no rain or storm over .3,
// the camera within 46, no dolphins and no orcas out. Every 90 to 150 s (the first after 40; another try 12 s after a failed one) it
// takes a run of open sea as the orcas do and swims along it at .5 a second with its back at the surface, so the tall first dorsal
// fin and the upper tail lobe cut the water; it rises from the deep over the first 1.5 and sinks over the last 1.5. Its body in three
// hinged parts (front, rear with the dorsal fins, tail) sways side to side. Half way a patch of 40 plankton specks floats on the
// water: when its head comes near it slows, lifts its head and opens its wide mouth (eased 1.6 a second), the specks ahead of the mouth
// drift into it and vanish; then it closes the mouth and swims on. Six small striped pilot fish swim before its snout and spread
// aside while the mouth is open. Ripples at the fin every .9 s and at the mouth while feeding, a low gulp near the view. It leaves at
// the run's end, or when the camera goes past 60 or the view 30 from the run's middle. The chronicle and a message on the first
// feeding near the view. Nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class WhaleShark
    {
        public const string CHRON = "wsh387";       // «У южных земель проплыла китовая акула»
        public const string SEEN_T = "Китовая акула подняла голову и процеживает воду огромной пастью";
        public const double V = .5;
        public const int PILOTS = 6, SPECKS = 40;
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve = () => 0, WetK = () => 0;   // eve; weather.k while it rains or storms, else 0
        public Func<double> WaterY = () => LandShape.WATER;   // water.position.y
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public Func<bool> DolphinsOut = () => false, OrcasOut = () => false;   // dlpPod; KAS.st !== 'off'
        public Action<double, double> Ripple;       // ripple(x, z)
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public sealed class Speck { public double X, Z, Ph, R; public bool On; }

        // WSH
        public string St = "off", Why = "";
        public double Cool = 40, T, S, SK, X, Z, Y = -9, Ry, Gape, MaxGape, Rip = .4, Gulp, FinTop = -9;
        public int Count, Eaten, Feeds, Ripples, Dry;
        public bool Fed, Hold, Said;
        public Orcas.Run P;
        public readonly List<Speck> Ks = new List<Speck>();
        // drawn while Shown: the front at BodyAt [x, y, z (warped), turn about y, then pitch about x]; the jaw on it at (0, -.04, 1.01),
        // its height times JawS; the rear on it at (0, 0, -.12) turned RearA about y; the tail on the rear at (0, 0, -.74) turned TailA
        // about y; the pilot fish at PilotAt [x, y, z, turn about y]. NK specks at KAt [x, y, z, turn about y, size] (also when not Shown)
        public bool Shown;
        public double JawS, RearA, TailA;
        public readonly double[] BodyAt = new double[5];
        public readonly double[][] PilotAt = new double[PILOTS][], KAt = new double[SPECKS][];
        public int NK;
        readonly LandShape land; readonly Lands lands; readonly Construction sites;

        public WhaleShark(LandShape land, Lands lands, Construction sites, int seed = 387)
        {
            this.land = land; this.lands = lands; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < PILOTS; k++) PilotAt[k] = new double[4];
            for (int k = 0; k < SPECKS; k++) KAt[k] = new double[5];
        }

        bool Open() => lands.LandOpen(5) || lands.LandOpen(6);

        // wshOk()
        public bool Ok() => Open() && CamZ() > Albatross.PH2 + 1 && Eve() < .8 && !(WetK() > .3) && CamDist() < 46 && !DolphinsOut() && !OrcasOut();

        // wshStart()
        public bool Start()
        {
            Why = "";
            if (St != "off") { Why = "busy"; return false; }
            if (!Open()) { Why = "closed"; return false; }
            var p = Orcas.Spot(land, lands, sites, CamX(), CamZ(), WaterY(), Project, Rand);
            if (p == null) { Why = "nosea"; return false; }
            double sk = p.L * (.45 + Rand() * .1);
            St = "on"; T = 0; P = p; S = 0; SK = sk; Gape = 0; Said = false; Fed = false; Rip = .4; Gulp = 0; FinTop = -9;
            Count++; Ks.Clear();
            for (int k = 0; k < SPECKS; k++)
            {
                double a = sk + (Rand() - .5) * 2.4, l = (Rand() - .5) * 1.1;
                var o = new Speck { X = p.X0 + p.Dx * a + p.Dz * l, Z = p.Z0 + p.Dz * a - p.Dx * l, On = true };
                o.Ph = Rand() * 6.283; o.R = .8 + Rand() * .5;
                Ks.Add(o);
            }
            return true;
        }

        // wshEnd()
        public void End() { St = "off"; Cool = 90 + Rand() * 60; Hold = false; Ks.Clear(); Shown = false; NK = 0; }

        // a point given in the front's frame (turned yaw about y after pitch about x) put in the world, less the warp
        static void Apply(double yaw, double pitch, double px, double py, double pz, out double ox, out double oy, out double oz)
        {
            double cp = Math.Cos(pitch), sp = Math.Sin(pitch), y1 = py * cp - pz * sp, z1 = py * sp + pz * cp, cy = Math.Cos(yaw), sy = Math.Sin(yaw);
            ox = px * cy + z1 * sy; oy = y1; oz = -px * sy + z1 * cy;
        }

        // updateWsh387(dt, t)
        public void Update(double dt, double t)
        {
            if (St == "off") { if ((Cool -= Math.Max(0, dt)) <= 0) { Cool = 12; if (Ok() && Start()) Cool = 0; } return; }
            var p = P; double mx = p.X0 + p.Dx * p.L * .5, mz = p.Z0 + p.Dz * p.L * .5;
            if (TerraMath.JsHypot(CamX() - mx, CamZ() - mz) > 30 || CamDist() > 60) { End(); return; }
            double h = Hold ? 0 : Math.Max(0, dt), wl = WaterY(), m = ReducedMotion ? 0 : 1, ry = Math.Atan2(p.Dx, p.Dz);
            T += h;
            double hs = S + 1;
            bool fd = hs > SK - 2.2 && hs < SK + 1.6 && Ks.Exists(k => k.On);
            Gape += ((fd ? 1 : 0) - Gape) * Math.Min(1, h * 1.6);
            double g = Gape; MaxGape = Math.Max(MaxGape, g);
            S += h * V * (1 - .45 * g);
            double s = S;
            if (s >= p.L) { End(); return; }
            double e = Math.Max(0, Math.Min(Math.Min(1, s / 1.5), (p.L - s) / 1.5)), x = p.X0 + p.Dx * s, z = p.Z0 + p.Dz * s;
            int xi = (int)Math.Floor(x), zj = (int)Math.Floor(z);
            bool wet = land.Inb(xi, zj) && sites.WaterAt(land.Idx(xi, zj));
            if (!wet && e > 0) Dry++;
            double y = wl - .14 - (1 - e) * .8 + .12 * g + .01 * Math.Sin(T * 1.1) * m, pitch = -.18 * g, sw = Math.Sin(T * 2.2) * m;
            double bx = x + TerraMath.Wdx(x, z), bz = z + TerraMath.Wdz(x, z);
            bool near = TerraMath.JsHypot(CamX() - x, CamZ() - z) < 18 && CamDist() < 42;
            X = x; Z = z; Y = y; Ry = ry;
            double mX = x, mZ = z;
            if (!wet || e <= 0) Shown = false;
            else
            {
                double yaw = ry - .05 * sw;
                BodyAt[0] = bx; BodyAt[1] = y; BodyAt[2] = bz; BodyAt[3] = yaw; BodyAt[4] = pitch;
                JawS = .1 + .9 * g; RearA = .2 * sw; TailA = .35 * Math.Sin(T * 2.2 - 1.1) * m;
                Apply(yaw, pitch, 0, -.06, 1.06, out double ax, out _, out double az);
                mX = x + (bx + ax) - bx; mZ = z + (bz + az) - bz;
                Apply(yaw, pitch, 0, .1 + .36 * Math.Cos(.5), -.2 - .36 * Math.Sin(.5), out _, out double fy, out _);
                FinTop = y + fy - wl;
                for (int k = 0; k < PILOTS; k++)
                {
                    double lat = (k % 3 - 1) * .13 * (1 + .9 * g) + .03 * Math.Sin(T * 3 + k) * m + (k > 2 ? .06 : -.06), fw = 1.22 + (k > 2 ? .16 : 0) + .25 * g + .05 * Math.Sin(T * 2 + k * 1.7) * m;
                    Apply(yaw, pitch, lat, -.07, fw, out double px, out double py, out double pz);
                    var o = PilotAt[k]; o[0] = bx + px; o[1] = Math.Min(y + py, wl - .03); o[2] = bz + pz; o[3] = ry + .25 * Math.Sin(T * 4 + k) * m;
                }
                Shown = true;
                if ((Rip -= h) <= 0 && e >= 1) { Rip = .9; Ripple?.Invoke(x - p.Dx * .25, z - p.Dz * .25); Ripples++; if (g > .5) Ripple?.Invoke(mX, mZ); }
                if (g > .6)
                {
                    if (!Fed) { Fed = true; Feeds++; }
                    if (near && (Gulp -= h) <= 0) { Gulp = 1.4; Tone?.Invoke(85, .5, .012, "sine", 55, 0); }
                    if (!Said && near) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.4f); }
                }
                else if (g < .2) Fed = false;
            }
            int n = 0;
            foreach (var k in Ks)
            {
                if (!k.On) continue;
                if (wet && g > .35 && (k.X - mX) * p.Dx + (k.Z - mZ) * p.Dz > -.15)
                {
                    double dx = mX - k.X, dz = mZ - k.Z, d = TerraMath.JsHypot(dx, dz);
                    if (d < .15) { k.On = false; Eaten++; continue; }
                    if (d < .9) { double v = Math.Min(d, h * (1.2 + 1.5 * g)); k.X += dx / d * v; k.Z += dz / d * v; }
                }
                var o = KAt[n++]; o[0] = k.X + TerraMath.Wdx(k.X, k.Z); o[1] = wl + .006 + .004 * Math.Sin(T * 2 + k.Ph) * m; o[2] = k.Z + TerraMath.Wdz(k.X, k.Z); o[3] = k.Ph; o[4] = k.R;
            }
            NK = n;
        }
    }
}
