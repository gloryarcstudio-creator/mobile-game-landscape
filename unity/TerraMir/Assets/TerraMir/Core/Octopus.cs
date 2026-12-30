// An octopus in the southern shallows (step U260), the prototype's updateOsm379, looks and sound only: while the Far land or the
// Bird Island is open, the view south of row PH2 + 1, the camera zoomed in (under 26), before the night (eve under .9), no rain or
// storm over .3. Its place (sought every 2 s while there is none, or once it has faded with the view 9 away): a shallow point near
// the view like the starfish's (U255), 1.4 or more from theirs when it can. It crawls (.08 a second, head first) to points within .9
// where the water is .08 deep or more (the way checked every .05), rests 4 to 7 s flattening and fading to the sand's colour; every
// 35 to 60 s, and once 3 s after the camera comes close (under 13, within 3), it blanches, puffs 14 ink balls and jets .6 to 1.4
// away mantle first, arms trailing (away from the camera if the shallow allows), then settles and reddens again. A body and 8 arms
// of 3 tapering segments, all in its colour; the ink as dark puffs kept under the surface. It grows in over 1.2 s while the view is
// within 10 and shrinks away otherwise. The chronicle and a message on the first jet near the view. Nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Octopus : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U635
        public const string CHRON = "osm379";       // «На мелководье у южного берега осьминог выпустил чернила и умчался»
        public const string SEEN_T = "Осьминог выпустил облачко чернил и умчался прочь";
        public const int NI = 14, ARMS = 24;        // OSM_NI; 8 arms of 3 segments
        public const int REST = 0, CRAWL = 1, JET = 2, SETTLE = 3;
        public static readonly double[] RED = Evening.Lin(0xc4482e), ORG = Evening.Lin(0xe08a40), SAND = Evening.Lin(0xd9c7a0), PALE = Evening.Lin(0xead2c2);   // linear
        static readonly double[] SG = { 1, .78, .6 };
        static readonly double[] OFFS = { 0, .5, -.5, 1, -1, 1.5, -1.5, 2, -2, 2.6, -2.6, 3.14 };
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve;                    // eve
        public Func<double> WetK;                   // weather.k while it rains or storms, else 0
        public Func<double> WaterY = () => LandShape.WATER;   // water.position.y
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<int, bool> Salt;                // whether a cell is the sea (step U1139, Core/Brine); null: any water, as on the page
        public Func<double> CamPX = () => 0, CamPZ = () => 0;   // camera.position x, z (the prototype's frame)
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public sealed class Body { public double X, Z, Yaw, T, Dur, Tx, Tz, J, Cm, Hb, Ph, Fx, Fz, Ja, Jl, Y0; public int St; }
        public sealed class Ink { public double X, Z, Y, Vx, Vz, R, T, Life; }

        // OSM
        public double K, Chk, Cool, Next = 30, Near;
        public bool Has; public double Px, Pz;      // OSM.P
        public int Sites, Jets, InkMax, Tones;
        public bool Said, CloseDone;
        public string Why = "";
        public Body O;
        public readonly List<Ink> Inks = new List<Ink>();
        public readonly double[] Col = (double[])RED.Clone();   // its colour now (linear)
        // drawn while Shown: the body at BodyAt [x, y, z (warped), turn about y, width (x and z), height]; arm segment n at ArmAt[n]
        // [x, y, z, turn about y, then about x, size]; both in Col; NInk puffs at InkAt [x, y, z, size] (squashed .75 high)
        public bool Shown;
        public int NInk;
        public readonly double[] BodyAt = new double[6];
        public readonly double[][] ArmAt = new double[ARMS][], InkAt = new double[NI][];
        readonly LandShape land; readonly Lands lands; readonly Construction sites; readonly Starfish stars;

        public Octopus(LandShape land, Lands lands, Construction sites, Starfish starfish = null, int seed = 379)
        {
            this.land = land; this.lands = lands; this.sites = sites; stars = starfish;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < ARMS; k++) ArmAt[k] = new double[6];
            for (int k = 0; k < NI; k++) InkAt[k] = new double[4];
        }

        bool Open() => lands.LandOpen(5) || lands.LandOpen(6);

        // osmOk()
        bool Ok() => Open() && CamZ() > Albatross.PH2 + 1 && CamDist() < 26 && (Eve != null ? Eve() : 0) < .9 && !((WetK != null ? WetK() : 0) > .3);

        // mzvDepth(x, z)
        double Depth(double x, double z) => WaterY() - land.SampleY(x, z);

        // mzvOkCell(x, z): water out of the fog, no bridge, .04 to .32 deep
        bool Shallow(double x, double z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            if (!land.Inb(i, j)) return false;
            int c = land.Idx(i, j);
            if (!sites.WaterAt(c) || lands.Hidden(c) || land.BridgeAt[c] != 0 || Salt != null && !Salt(c)) return false;
            double d = Depth(x, z);
            return d > .04 && d < .32;
        }

        // osmCell(x, z)
        public bool Cell(double x, double z) => Shallow(x, z) && Depth(x, z) > .08;

        // mzvSpot(): a shallow spot by the shore, on the screen if it can
        bool Spot(out double px, out double pz)
        {
            bool fb = false; px = pz = 0;
            for (int q = 0; q < 140; q++)
            {
                double a = Rand() * 6.283, r = Rand() * 7, x = CamX() + Math.Sin(a) * r, z = CamZ() + Math.Cos(a) * r;
                if (!Shallow(x, z)) continue;
                int dry = 0, ok = 0;
                for (int k = 0; k < 8; k++)
                {
                    int i = (int)Math.Floor(x + Math.Sin(k * .785) * .9), j = (int)Math.Floor(z + Math.Cos(k * .785) * .9);
                    if (land.Inb(i, j) && !sites.WaterAt(land.Idx(i, j))) dry++;
                }
                for (int k = 0; k < 12; k++) if (Shallow(x + Math.Sin(k * .5236) * .45, z + Math.Cos(k * .5236) * .45)) ok++;
                if (dry == 0 || ok < 8) continue;
                if (Project != null)
                {
                    var v = Project(x, WaterY(), z);
                    if (v[2] < 1 && Math.Abs(v[0]) < .6 && Math.Abs(v[1]) < .5) { px = x; pz = z; return true; }
                }
                if (!fb) { fb = true; px = x; pz = z; }
            }
            return fb;
        }

        // osmSite()
        public bool Site()
        {
            Why = "";
            if (!Open()) { Why = "closed"; return false; }
            bool got = false; double gx = 0, gz = 0;
            for (int q = 0; q < 6; q++)
            {
                if (!Spot(out double x, out double z)) continue;
                if (!got) { got = true; gx = x; gz = z; }
                if (stars == null || !stars.Has || TerraMath.JsHypot(x - stars.Px, z - stars.Pz) > 1.4) { gx = x; gz = z; break; }
            }
            if (!got) { Why = "noshallow"; return false; }
            double sx = gx, sz = gz;
            if (!Cell(sx, sz))
                for (int q = 0; q < 40; q++)
                {
                    double a = Rand() * 6.283, r = Rand() * .9, x = gx + Math.Sin(a) * r, z = gz + Math.Cos(a) * r;
                    if (Cell(x, z)) { sx = x; sz = z; break; }
                }
            Has = true; Px = gx; Pz = gz; K = 0; Sites++; Inks.Clear(); Near = 0; CloseDone = false;
            Array.Copy(RED, Col, 3);
            O = new Body { X = sx, Z = sz, Yaw = Rand() * 6.283, St = REST, T = 0, Dur = 1.5, Tx = sx, Tz = sz, J = 0, Cm = 0, Hb = .016 };
            O.Ph = Rand() * 6;
            return true;
        }

        // osmPick(o)
        bool Pick(Body o, out double px, out double pz)
        {
            for (int q = 0; q < 20; q++)
            {
                double a = Rand() * 6.283, r = Math.Sqrt(Rand()) * .9, x = Px + Math.Sin(a) * r, z = Pz + Math.Cos(a) * r;
                if (!Cell(x, z)) continue;
                double l = TerraMath.JsHypot(x - o.X, z - o.Z);
                bool ok = l > .15;
                for (double u = .05; ok && u < l; u += .05) if (!Cell(o.X + (x - o.X) * u / l, o.Z + (z - o.Z) * u / l)) ok = false;
                if (ok) { px = x; pz = z; return true; }
            }
            px = pz = 0; return false;
        }

        // osmJetGo()
        public bool JetGo()
        {
            var o = O;
            if (o == null || o.St == JET || !(K > .5)) return false;
            double a0 = Math.Atan2(o.X - CamPX(), o.Z - CamPZ()), bs = -1e9, ba = 0, bl = 0;
            bool found = false;
            foreach (double off in OFFS)
            {
                double a = a0 + off, l = 0;
                for (double r = .1; r <= 1.4 + 1e-6; r += .1)
                {
                    if (!Cell(o.X + Math.Sin(a) * r, o.Z + Math.Cos(a) * r)) break;
                    l = r;
                }
                if (l < .6) continue;
                double sc = l * 2 - Math.Abs(off) * .4;
                if (sc > bs) { bs = sc; found = true; ba = a; bl = l; }
            }
            if (!found) { Cool = 4; return false; }
            o.St = JET; o.T = 0; o.Dur = .9; o.Fx = o.X; o.Fz = o.Z; o.Ja = ba; o.Jl = bl * .95; o.Y0 = o.Yaw; Jets++; Cool = 20; Next = 35 + Rand() * 25;
            double gy = land.SampleY(o.X, o.Z);
            Inks.Clear();
            for (int n = 0; n < NI; n++)
            {
                double a = Rand() * 6.283, v = .1 + Rand() * .18;
                var p = new Ink { X = o.X + Math.Sin(a) * .04, Z = o.Z + Math.Cos(a) * .04 };
                p.Y = gy + .03 + Rand() * .04; p.Vx = Math.Sin(a) * v - Math.Sin(ba) * .06; p.Vz = Math.Cos(a) * v - Math.Cos(ba) * .06; p.R = .5 + Rand() * .7; p.T = -n * .025; p.Life = 2.2 + Rand() * 1;
                Inks.Add(p);
            }
            bool near = CamDist() < 20 && TerraMath.JsHypot(CamX() - o.X, CamZ() - o.Z) < 8;
            if (near)
            {
                Tones += 2; this.Beep(300, .25, .012, "sine", 140); this.Beep(220, .3, .01, "sine", 110, .08);
                if (!Said)
                {
                    Said = true;
                    if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
                }
            }
            return true;
        }

        static void Lerp(double[] a, double[] b, double f) { for (int k = 0; k < 3; k++) a[k] += (b[k] - a[k]) * f; }

        // updateOsm379(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt), m = ReducedMotion ? 0 : 1;
            bool want = Ok();
            if (!Has) { Shown = false; if (want && (Chk -= d) <= 0) { Chk = 2; Site(); } return; }
            double dv = TerraMath.JsHypot(Px - CamX(), Pz - CamZ());
            bool on = want && dv < 10;
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) / 1.2));
            if (!(K > 0)) { Shown = false; if (want && dv > 9 && (Chk -= d) <= 0) { Chk = 2; Site(); } return; }
            var o = O;
            double kk = K;
            o.T += d; Cool -= d; if (kk > .9) Next -= d;
            bool close = CamDist() < 13 && TerraMath.JsHypot(CamX() - o.X, CamZ() - o.Z) < 3;
            Near = close ? Near + d : 0;
            if (o.St != JET && o.St != SETTLE && kk > .9 && ((Near > 3 && !CloseDone && Cool <= 0) || Next <= 0))
            {
                if (Near > 3) CloseDone = true;
                if (!JetGo()) Next = 5;
            }
            if (o.St == CRAWL)
            {
                double dx = o.Tx - o.X, dz = o.Tz - o.Z, l = TerraMath.JsHypot(dx, dz);
                if (l < .02)
                {
                    if (Rand() < .35) { o.St = REST; o.T = 0; o.Dur = 4 + Rand() * 3; }
                    else if (Pick(o, out double px, out double pz)) { o.Tx = px; o.Tz = pz; }
                    else { o.St = REST; o.T = 0; o.Dur = 2; }
                }
                else
                {
                    double st = Math.Min(l, .08 * d), nx = o.X + dx / l * st, nz = o.Z + dz / l * st;
                    if (Cell(nx, nz)) { o.X = nx; o.Z = nz; } else { o.Tx = o.X; o.Tz = o.Z; }
                    double da = Math.Atan2(dx, dz) - o.Yaw;
                    da = Math.Atan2(Math.Sin(da), Math.Cos(da));
                    o.Yaw += da * Math.Min(1, d * 3);
                }
            }
            else if (o.St == REST) { if (o.T >= o.Dur) { o.St = CRAWL; o.T = 0; o.Tx = o.X; o.Tz = o.Z; } }
            else if (o.St == JET)
            {
                double u = Math.Min(1, o.T / o.Dur), e = 1 - Math.Pow(1 - u, 2.5);
                o.X = o.Fx + Math.Sin(o.Ja) * o.Jl * e; o.Z = o.Fz + Math.Cos(o.Ja) * o.Jl * e;
                double da = o.Ja + Math.PI - o.Y0;
                da = Math.Atan2(Math.Sin(da), Math.Cos(da));
                o.Yaw = o.Y0 + da * Math.Min(1, o.T / .15);
                if (u >= 1) { o.St = SETTLE; o.T = 0; o.Dur = 1.2; }
            }
            else if (o.T >= o.Dur) { o.St = CRAWL; o.T = 0; o.Tx = o.X; o.Tz = o.Z; }
            o.J = o.St == JET ? Math.Min(1, o.J + d / .12) : Math.Max(0, o.J - d / .8);
            o.Cm = o.St == REST ? Math.Min(1, o.Cm + d * .5) : Math.Max(0, o.Cm - d * 1.5);
            var tc = new double[3];
            if (o.St == JET || (o.St == SETTLE && o.T < .5)) Array.Copy(PALE, tc, 3);
            else { Array.Copy(RED, tc, 3); Lerp(tc, ORG, .5 + .5 * Math.Sin(t * .5 + o.Ph)); Lerp(tc, SAND, o.Cm); }
            Lerp(Col, tc, Math.Min(1, d * 3));
            double hb = o.St == JET ? .04 : o.St == REST ? .006 : .016;
            o.Hb += (hb - o.Hb) * Math.Min(1, d * 5);
            double sc = 1.7 * kk, wx = TerraMath.Wdx(o.X, o.Z), wz = TerraMath.Wdz(o.X, o.Z), gy = land.SampleY(o.X, o.Z), sy = (1 - .22 * o.Cm) * (1 + .05 * Math.Sin(t * 2.2 + o.Ph) * m), by = gy + o.Hb * 1.7 * kk, cy = Math.Cos(o.Yaw), syw = Math.Sin(o.Yaw);
            BodyAt[0] = o.X + wx; BodyAt[1] = by; BodyAt[2] = o.Z + wz; BodyAt[3] = o.Yaw; BodyAt[4] = sc; BodyAt[5] = sc * sy;
            double amp = o.St == REST ? .1 : o.St == JET ? .04 : .3, sp = o.St == REST ? .8 : 2.4;
            int n = 0;
            for (int a = 0; a < 8; a++)
            {
                double tn = (a + .5) * Math.PI / 4, tt = (tn > Math.PI ? 2 * Math.PI : 0) + (a - 3.5) * .09, th = tn + (tt - tn) * o.J, lx = Math.Sin(th) * .02 * sc, lz = (.008 + Math.Cos(th) * .02) * sc;
                double px = o.X + lx * cy + lz * syw, pz = o.Z - lx * syw + lz * cy, py = by + .012 * sc * sy, ben = 0;
                for (int k = 0; k < 3; k++)
                {
                    ben += amp * Math.Sin(t * sp + a * .8 + k * 1.1 + o.Ph) * m * (1 - o.J * .8);
                    double len = Math.Max(.001, .05 * SG[k] * sc), ps = o.Yaw + th + ben, gE = land.SampleY(px + Math.Sin(ps) * len, pz + Math.Cos(ps) * len);
                    double rg = Math.Asin(Math.Max(-.8, Math.Min(.9, (py - gE - .006) / len))), cu = k < 2 ? 0 : -.35 + .2 * Math.Sin(t * sp * .7 + a) * m - (o.St == REST ? .3 : 0), rx = (rg + cu) * (1 - o.J) + Math.Min(0, rg) * o.J;
                    var w = ArmAt[n++];
                    w[0] = px + wx; w[1] = py; w[2] = pz + wz; w[3] = ps; w[4] = rx; w[5] = sc * SG[k];
                    px += Math.Sin(ps) * Math.Cos(rx) * len; pz += Math.Cos(ps) * Math.Cos(rx) * len; py = Math.Max(land.SampleY(px, pz) + .003, py - Math.Sin(rx) * len);
                }
            }
            Shown = true;
            n = 0;
            double wl = WaterY();
            for (int i = Inks.Count - 1; i >= 0; i--) { Inks[i].T += d; if (Inks[i].T >= Inks[i].Life) Inks.RemoveAt(i); }
            foreach (var p in Inks)
            {
                if (p.T < 0) continue;
                double sl = Math.Max(0, 1 - p.T / 1.5);
                p.X += p.Vx * sl * d; p.Z += p.Vz * sl * d; p.Y += .008 * d;
                double s = p.R * (.4 + .8 * Math.Min(1, p.T / .5) + .25 * p.T) * Math.Min(1, (p.Life - p.T) / 1.2) * 1.7 * kk, y = Math.Max(land.SampleY(p.X, p.Z) + s * .03, Math.Min(p.Y, wl - s * .045));
                var g = InkAt[n++];
                g[0] = p.X + wx; g[1] = y; g[2] = p.Z + wz; g[3] = s;
            }
            NInk = n; InkMax = Math.Max(InkMax, n);
        }
    }
}
