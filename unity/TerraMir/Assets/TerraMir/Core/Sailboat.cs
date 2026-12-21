// The sailing boat (step U544), the prototype's updateSail97: on breezy dry days (the wind over .3, the evening under .55, no
// rain over .2, the camera nearer than 50) every 150 to 270 s a little boat under a white sail runs along a long stretch (8 or
// more) of open water near the view, on screen, never straight into or away from the wind; at the end it turns about in 3 s
// and sails back, then slips away. Its sail swings out to the leeward side, wider the more the wind comes from behind, and the
// boat heels away from the wind; ripples trail it. The first time it passes near the view the chronicle notes it, with a
// message. Looks only: nothing is saved.
using System;

namespace TerraMir.Core
{
    public sealed class Sailboat
    {
        public const string CHRON = "sail1";          // «По открытой воде прошла лодка под белым парусом»
        public const string SAY = "По воде идёт лодка под парусом";

        public Func<double> Rand;                     // Math.random
        public Func<bool> Season;                     // late spring to early autumn (null: yes)
        public Func<bool> SnowLook;                   // biome === 'snow' (null: no)
        public Func<double> Eve, RainK;               // eve; weather.k while it rains, else 0
        public Wind Wind = new Wind();
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 35, WaterY = () => .93;
        public Func<double, double, double, double[]> Project;   // a point to the screen
        public Action<double, double> Ripple;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public bool Reduced;                          // reducedMotion

        public bool On;
        public double X, Z, X0, Z0, Dx, Dz = 1, L, S, Turn, Ry, K, Cool = 60, Rip, Boom, Heel;
        public int Leg, N, Tacks;
        public bool Shown;                            // sbM.count
        public readonly double[] M = new double[16], Sail = new double[16];   // three.js matrices: the hull, the sail

        readonly LandShape land; readonly Construction sites; readonly Dolphins dolphins;

        public Sailboat(LandShape land, Construction sites, Dolphins dolphins, int seed = 97)
        {
            this.land = land; this.sites = sites; this.dolphins = dolphins;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        public bool Ok() => !(SnowLook != null && SnowLook()) && (Season == null || Season()) && (Eve != null ? Eve() : 0) < .55
                            && !((RainK != null ? RainK() : 0) > .2) && Wind.S > .3 && CamDist() < 50;

        // sbSpot
        bool Spot(out double x0, out double z0, out double sdx, out double sdz, out double sl)
        {
            x0 = z0 = sdx = sdz = sl = 0;
            double wa = Wind.A;
            for (int q = 0; q < 50; q++)
            {
                double a = Rand() * 6.283, d = 2 + Rand() * 13, x = CamX() + Math.Sin(a) * d, z = CamZ() + Math.Cos(a) * d;
                if (!dolphins.Wet(x, z)) continue;
                var v = Project != null ? Project(x, WaterY(), z) : new double[] { 0, 0, 0 };
                if (v[2] >= 1 || Math.Abs(v[0]) > .7 || Math.Abs(v[1]) > .6) continue;
                if (!sites.OpenWater(land.Idx((int)Math.Floor(x), (int)Math.Floor(z)))) continue;
                bool found = false; double h0 = Rand() * 6.283;
                for (int r = 0; r < 8; r++)
                {
                    double h = h0 + r * .785, dx = Math.Sin(h), dz = Math.Cos(h), off = Math.PI - Math.Abs(Math.Atan2(Math.Sin(wa - h), Math.Cos(wa - h))), back = Math.PI - off;
                    if (off < .7 || back < .7) continue;
                    double f = 0, bk = 0;
                    while (f < 9 && dolphins.Wet(x + dx * (f + .5), z + dz * (f + .5))) f += .5;
                    while (bk < 9 && dolphins.Wet(x - dx * (bk + .5), z - dz * (bk + .5))) bk += .5;
                    if (f + bk >= 8 && (!found || f + bk > sl)) { found = true; x0 = x - dx * bk; z0 = z - dz * bk; sdx = dx; sdz = dz; sl = f + bk; }
                }
                if (found) return true;
            }
            return false;
        }

        // sbLaunch
        public bool Launch()
        {
            if (!Spot(out double x0, out double z0, out double dx, out double dz, out double l)) return false;
            X0 = x0; Z0 = z0; Dx = dx; Dz = dz; L = l;
            On = true; S = 0; Leg = 0; Turn = 0; K = 0; Ry = Math.Atan2(dx, dz); X = x0; Z = z0; N++; Boom = 0; Heel = 0;
            return true;
        }

        // Object3D.updateMatrix with Euler (rx, ry, rz, 'YXZ') and a uniform scale
        static void PutYXZ(double[] m, double px, double py, double pz, double rx, double ry, double rz, double s)
        {
            double a = Math.Cos(rx), b = Math.Sin(rx), c = Math.Cos(ry), d = Math.Sin(ry), e = Math.Cos(rz), f = Math.Sin(rz);
            double ce = c * e, cf = c * f, de = d * e, df = d * f;
            m[0] = (ce + df * b) * s; m[1] = a * f * s; m[2] = (cf * b - de) * s; m[3] = 0;
            m[4] = (de * b - cf) * s; m[5] = a * e * s; m[6] = (df + ce * b) * s; m[7] = 0;
            m[8] = a * d * s; m[9] = -b * s; m[10] = a * c * s; m[11] = 0;
            m[12] = px; m[13] = py; m[14] = pz; m[15] = 1;
        }

        public void Update(double dt, double t)
        {
            if (!On)
            {
                if (Shown) Shown = false;
                if (Ok() && (Cool -= dt) <= 0) Cool = Launch() ? 150 + Rand() * 120 : 12;
                return;
            }
            double sp = (.55 + Wind.S * .35) * (Reduced ? .7 : 1);
            if (Turn > 0)
            {
                Turn -= dt; Ry += Math.PI / 3 * dt * (Tacks % 2 != 0 ? -1 : 1);
                if (Turn <= 0) { Leg = 1; Ry = Math.Atan2(-Dx, -Dz); }
            }
            else
            {
                S += sp * dt; double along = Leg != 0 ? L - S : S;
                X = X0 + Dx * along; Z = Z0 + Dz * along;
                if (S >= L)
                {
                    if (Leg != 0) { On = false; Shown = false; return; }
                    S = 0; Turn = 3; Tacks++;
                }
            }
            K = Turn > 0 ? 1 : Leg != 0 ? Math.Min(1, (L - S) / 1.2) : Math.Min(1, S / 1.2);
            double rel = Math.Atan2(Math.Sin(Wind.A - Ry), Math.Cos(Wind.A - Ry)), off = Math.PI - Math.Abs(rel), sd = rel >= 0 ? 1 : -1;
            double boom = -sd * (.2 + off * .36), heel = -sd * Math.Sin(Math.Min(off, Math.PI - .3)) * (.05 + Wind.S * .12);
            Boom += (boom - Boom) * Math.Min(1, dt * 1.5); Heel += (heel - Heel) * Math.Min(1, dt * 1.2);
            double wl = WaterY(), bob = Reduced ? 0 : Math.Sin(t * 1.7 + N) * .012;
            PutYXZ(M, X, wl - .035 + bob, Z, Reduced ? 0 : Math.Sin(t * 1.3) * .025, Ry, Heel, Math.Max(.001, K));
            // the sail: the hull's matrix × translate(0, 0, .1) × rotateY(boom)
            double br = Boom + (Reduced ? 0 : Math.Sin(t * 2.3) * .03), cb = Math.Cos(br), sb = Math.Sin(br);
            for (int i = 0; i < 16; i++) Sail[i] = M[i];
            for (int i = 0; i < 3; i++) Sail[12 + i] = M[12 + i] + M[8 + i] * .1;
            for (int i = 0; i < 3; i++)
            {
                double c0 = Sail[i], c2 = Sail[8 + i];
                Sail[i] = c0 * cb - c2 * sb; Sail[8 + i] = c0 * sb + c2 * cb;
            }
            Shown = true;
            if ((Rip -= dt) <= 0 && K > .5) { Rip = .45; Ripple?.Invoke(X - Math.Sin(Ry) * .3, Z - Math.Cos(Ry) * .3); }
            if (K > .9 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 14 && ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SAY, 3f);
        }
    }
}
