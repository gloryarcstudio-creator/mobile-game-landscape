// The woodpecker on a tree near the houses (step U154), the prototype's updateWoodpecker: by day, not in rain over .4, now and
// then (every 35..75 s of such weather) a woodpecker flies in over 2.2 s to the trunk of a grown tree within 8 cells of where
// the camera looks (no resident within 2, no squirrel on it), on the side toward the camera give or take .7. It clings there,
// looking about, and drums in bursts (the first drumming goes into the chronicle). After 25..45 s, when a resident comes
// within 1.4, or when the evening or the rain comes, it flies off. Its wings show, beating, while it flies. Its knocking is
// the prototype's sound, which the port has not. Looks only: nothing is saved.
using System;

namespace TerraMir.Core
{
    public sealed class Woodpecker : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U630
        public const string CHRON = "wp1";      // «У домов впервые застучал дятел»
        public const double SCALE = 1.5;
        public Func<double> Rand;               // Math.random
        public Func<double> Eve;                // eve
        public Func<double> RainK;              // weather.k while it rains, else 0
        public Func<double> CamDist;            // cam.dist, for the drumming
        public Func<double> CamX, CamZ, CamYaw; // cam.tx, cam.tz, cam.yaw
        public Func<string, bool> ChronOnce;
        public bool On;
        public int C = -1;                      // its tree
        public string St;                       // in, look, peck, out
        public double A, U, Life, T, Bx, Bz, By, Sx, Sz;
        public double WpT = 15;                 // wpT: seconds to the next look
        public int Drums;                       // wpDrums
        public bool Shown, Fly;                 // wpMesh.count, wpWing.count
        public double X, Y, Z, Rot, Pitch;      // this frame's place (with the wind) and rotation (y, then x)
        readonly LandShape land; readonly Lands lands; readonly Folk folk; readonly Squirrels sqs;

        public Woodpecker(LandShape land, Lands lands, Folk folk, Squirrels sqs, int seed = 154)
        {
            this.land = land; this.lands = lands; this.folk = folk; this.sqs = sqs;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        bool Near(double x, double z, double r) => folk.People.Exists(f => Math.Abs(f.X - x) + Math.Abs(f.Z - z) < r);

        public Func<int, bool> Skip;                   // a tree with a nest box (step U653; null: none)

        // updateWoodpecker(dt, t)
        public void Update(double dt, double t)
        {
            bool want = (Eve != null ? Eve() : 0) < .55 && !((RainK != null ? RainK() : 0) > .4);
            if (!On)
            {
                Shown = Fly = false;
                if (!want || (WpT -= dt) > 0) return;
                WpT = 35 + Rand() * 40;
                var L = sqs.Trees((int)Math.Floor(CamX != null ? CamX() : 0), (int)Math.Floor(CamZ != null ? CamZ() : 0), 8).FindAll(c =>
                {
                    var p = sqs.TrunkAt(c);
                    return !Near(p[0], p[1], 2) && !sqs.List.Exists(o => o.On && o.C == c) && !(Skip != null && Skip(c)) && !land.Needles(c);
                });
                if (L.Count == 0) return;
                int cc = L[(int)Math.Floor(Rand() * L.Count)]; var tp = sqs.TrunkAt(cc);
                double a = (CamYaw != null ? CamYaw() : 0) + (Rand() - .5) * 1.4;
                On = true; C = cc; A = a; St = "in"; U = 0; Life = 25 + Rand() * 20; T = 1;
                Bx = tp[0] + Math.Sin(a) * .075 * tp[2]; Bz = tp[1] + Math.Cos(a) * .075 * tp[2]; By = .33 * tp[2];
                Sx = tp[0] + Math.Sin(a) * 5; Sz = tp[1] + Math.Cos(a) * 5;
            }
            double x = Bx, z = Bz, y = By, pitch = 0, rot = A + Math.PI; bool fly = false;
            if (land.Obj[C] != Flora.T_TREE || lands.Hidden(C)) { On = false; return; }   // the prototype leaves it drawn this frame
            if (St == "in" || St == "out")
            {
                U += dt / 2.2;
                double e = Math.Min(1, U), s3 = e * e * (3 - 2 * e), k = St == "in" ? s3 : 1 - s3;
                x = Sx + (Bx - Sx) * k; z = Sz + (Bz - Sz) * k; y = By + (1 - k) * 1.6 + Math.Sin(Math.PI * k) * .3;
                fly = e < .97 || St == "out"; rot = Math.Atan2(Bx - Sx, Bz - Sz) + (St == "out" ? Math.PI : 0); pitch = fly ? 1.25 : 0;
                if (e >= 1)
                {
                    if (St == "in") { St = "look"; T = .8; }
                    else { On = false; Shown = Fly = false; return; }
                }
            }
            else
            {
                Life -= dt;
                if (Life < 0 || !want || Near(Bx, Bz, 1.4))
                {
                    St = "out"; U = 0;
                    double b = A + (Rand() - .5);
                    Sx = Bx + Math.Sin(b) * 6; Sz = Bz + Math.Cos(b) * 6;
                }
                else if (St == "look")
                {
                    rot += Math.Sin(t * 2 + A) * .35;
                    if ((T -= dt) <= 0) { St = "peck"; T = .9 + Rand() * .6; Drums++; if (TerraMath.JsHypot(Bx - CamX(), Bz - CamZ()) < 7 && (CamDist != null ? CamDist() : 99) < 30) for (int k = 0; k < 7; k++) this.Beep(1150, .018, .012, "square", 850, k * .065); ChronOnce?.Invoke(CHRON); }
                }
                else if (St == "peck")
                {
                    pitch = Math.Max(0, Math.Sin(t * 28)) * .35;
                    if ((T -= dt) <= 0) { St = "look"; T = 1.2 + Rand() * 2; }
                }
            }
            if (land.Boles != null) { var tp = sqs.TrunkAt(C); land.Boles.Cling(C, tp[2], y, .075 * tp[2], tp[0], tp[1], ref x, ref z); }
            X = x + TerraMath.Wdx(x, z); Y = land.CurY[C] + y; Z = z + TerraMath.Wdz(x, z);
            Rot = rot; Pitch = pitch; Fly = fly; Shown = true;
        }

        // wpD (YXZ order: rot about y, then pitch about x), scale 1.5; the wings' scale x while flying
        public static double Wings(double t) => SCALE * (.4 + .6 * Math.Abs(Math.Sin(t * 16)));
    }
}
