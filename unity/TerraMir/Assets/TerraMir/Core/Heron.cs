// The heron at the low shore (step U152), the prototype's updateHeron: by day, not in heavy rain, now and then (every 40..80 s)
// a heron flies in over 3 s to a free low shore cell (no resident within 2.5) within 9 × 7 of where the camera looks and
// stands in the shallows facing along the shore. It stands still, its head swaying, and every 5..11 s strikes at a fish (the
// first strike goes into the chronicle). After 30..55 s, or when a resident comes within 1.6 or the evening comes, it flies
// off. Its wings show, beating, while it flies. Looks only: nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Heron
    {
        public const string CHRON = "heron1";   // «У пруда впервые встала цапля и ловила рыбу»
        public const double SCALE = 1.4;
        public double Grown = SCALE;                 // step U1119 (Core/Stature): how large it is drawn
        public Func<double> Rand;               // Math.random
        public Func<double> Eve;                // eve
        public Func<double> RainK;              // weather.k while it rains, else 0
        public Func<double> CamX, CamZ;         // cam.tx, cam.tz
        public Func<int, bool> LowShore;        // lowShore(c)
        public Func<int, double> WaterRot;      // waterRot(c)
        public Func<string, bool> ChronOnce;
        public string St = "off";               // off, in, stand, strike, leave
        public double X, Z, Rot, U, Life, T, Sx, Sz, Hx, Hz;
        public double HeronT = 10;              // heronT: seconds to the next look
        public int Strikes;                     // heronStrikes
        public bool Shown, Fly;                 // heronMesh.count, heronWing.count
        public double Y, Pitch;                 // this frame's height and rotation.x
        readonly LandShape land; readonly Lands lands; readonly Folk folk;

        public Heron(LandShape land, Lands lands, Folk folk, int seed = 152)
        {
            this.land = land; this.lands = lands; this.folk = folk;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        bool Near(double x, double z, double r) => folk.People.Exists(f => Math.Abs(f.X - x) + Math.Abs(f.Z - z) < r);

        // step U981: nor where ibises or ducks stand already
        bool Alone(int c) { if (land.ArtRevision < 455) return true; double a = WaterRot != null ? WaterRot(c) : 0, u = c % land.W + .5 + Math.Sin(a) * .72, v = c / land.W + .5 + Math.Cos(a) * .72; return land.Around.Free(u + TerraMath.Wdx(u, v), v + TerraMath.Wdz(u, v), .3); }

        // heronSpot(): a free low shore cell round where the camera looks, the heron .72 out toward the water
        public bool Spot(out double x, out double z, out double a)
        {
            int ci = (int)Math.Floor(CamX != null ? CamX() : 0), cj = (int)Math.Floor(CamZ != null ? CamZ() : 0);
            var L = new List<int>();
            for (int j = cj - 7; j <= cj + 7; j++)
                for (int i = ci - 9; i <= ci + 9; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    if (LowShore != null && LowShore(c) && land.Obj[c] == 0 && land.Bld[c] == 0 && !lands.Hidden(c) && !Near(i + .5, j + .5, 2.5) && Alone(c)) L.Add(c);
                }
            x = z = a = 0;
            if (L.Count == 0) return false;
            int k = L[(int)Math.Floor(Rand() * L.Count)];
            a = WaterRot != null ? WaterRot(k) : 0;
            x = k % land.W + .5 + Math.Sin(a) * .72; z = k / land.W + .5 + Math.Cos(a) * .72;
            return true;
        }

        // updateHeron(dt, t): the seasons are always summer here
        public void Update(double dt, double t)
        {
            bool want = (Eve != null ? Eve() : 0) < .6 && !((RainK != null ? RainK() : 0) > .5);
            if (St == "off")
            {
                if (want && (HeronT -= dt) <= 0)
                {
                    HeronT = 40 + Rand() * 40;
                    if (Spot(out double px, out double pz, out double pa))
                    {
                        St = "in"; X = px; Z = pz; Rot = pa + Math.PI / 2 * (Rand() < .5 ? 1 : -1); U = 0; Life = 30 + Rand() * 25; T = 3;
                        Sx = px - Math.Sin(pa) * 6; Sz = pz - Math.Cos(pa) * 6; Hx = px; Hz = pz;
                    }
                }
                Shown = Fly = false;
                return;
            }
            double pitch = 0, y = LandShape.WATER - .16; bool fly = false;
            if (St == "in" || St == "leave")
            {
                U += dt / 3;
                double e = Math.Min(1, U), s3 = e * e * (3 - 2 * e), a = St == "in" ? s3 : 1 - s3;
                X = Sx + (Hx - Sx) * a; Z = Sz + (Hz - Sz) * a; y = LandShape.WATER - .16 + (1 - a) * 3 + Math.Sin(Math.PI * a) * .3;
                fly = e < .97 || St == "leave"; Rot = Math.Atan2(Hx - Sx, Hz - Sz) + (St == "leave" ? Math.PI : 0);
                if (e >= 1)
                {
                    if (St == "in") { St = "stand"; Rot = Math.Atan2(Sx - Hx, Sz - Hz) + Math.PI / 2; }
                    else { St = "off"; Shown = Fly = false; return; }
                }
            }
            else
            {
                Life -= dt;
                if (Life < 0 || !want || Near(X, Z, 1.6))
                {
                    St = "leave"; U = 0; Hx = X; Hz = Z;
                    double a = Rand() * 6.283;
                    Sx = X + Math.Sin(a) * 7; Sz = Z + Math.Cos(a) * 7;
                }
                else if (St == "stand")
                {
                    pitch = Math.Sin(t * .6) * .04;
                    if ((T -= dt) <= 0) { St = "strike"; T = .55; }
                }
                else if (St == "strike")
                {
                    double e = 1 - T / .55;
                    pitch = Math.Sin(Math.PI * e) * .95;
                    if ((T -= dt) <= 0) { St = "stand"; T = 5 + Rand() * 6; Strikes++; ChronOnce?.Invoke(CHRON); }
                }
            }
            Y = y; Pitch = pitch; Fly = fly; Shown = true;
        }

        // hrD (YXZ order: rot about y, then pitch about x), scale 1.4; the wings' scale x while flying
        public void Pose(out double x, out double y, out double z)
        {
            x = X + TerraMath.Wdx(X, Z); y = Y; z = Z + TerraMath.Wdz(X, Z);
        }

        public static double Wings(double t) => SCALE * (.4 + .6 * Math.Abs(Math.Sin(t * 7)));
    }
}
