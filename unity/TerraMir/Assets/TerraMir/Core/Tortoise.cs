// A tortoise on a meadow of the Far land (step U264), the prototype's updateTts382 (TTS, ttsSite, ttsPick, ttsScare): while the Far
// land is open, before evening (eve < .8), without rain over .3 and the camera under 34. The place (looked for every 3 s when there is
// none or the view is 14 away and it has faded): a meadow cell within 12 of the view with 10+ of its 5 × 5 at the same height, on
// screen preferred (the bustards' search). It nibbles 3–5 s (the head dips), then walks .05 a second to a point .3–1 away within 1.4
// of the place, every cell on the way such a meadow, its legs stepping in diagonal pairs. When the view stays close (camera under 12,
// within 2.5) for 1.5 s it hides: head and legs pull into the shell in .5 s; 5–7 s later the head peeks out halfway, then all comes
// out and it goes on (not again for 25 s). Drawn 1.8 times its size, fading in and out. The chronicle and a message on the first hide
// near the view. Looks only, nothing is saved.
using System;

namespace TerraMir.Core
{
    public sealed class Tortoise
    {
        public const string CHRON = "tts382";       // «На лугу Дальней земли черепаха спряталась в панцирь»
        public const string SEEN_T = "Черепаха втянула голову и лапы в панцирь";
        public const int EAT = 0, WALK = 1, HIDE = 2, PEEK = 3;
        static readonly double[][] LP = { new[] { -.058, .06, 0 }, new[] { .058, .06, 1 }, new[] { -.058, -.055, 1 }, new[] { .058, -.055, 0 } };
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve = () => 0, WetK = () => 0;   // eve; weather.k while it rains or storms, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public sealed class Tort { public double X, Z, Yaw, T, Dur, Fx, Fz, Tx, Tz, Out, Wk, Ph; public int St; }

        // TTS
        public double K, Chk, Near, Cool;
        public double[] C;                          // the place [x, z, height], or null
        public int Sites, Hides;
        public string Why = "";
        public bool Said;
        public Tort O;
        // drawn while Shown: the shell at BodyAt [x, y, z, turn, size]; on it the head at HeadAt [y, z, pitch, size] and the legs at
        // LegAt [x, y, z, swing about x, splay about z, height]
        public bool Shown;
        public readonly double[] BodyAt = new double[5], HeadAt = new double[4];
        public readonly double[][] LegAt = new double[4][];
        readonly LandShape land; readonly Lands lands; readonly Bustards drf;

        public Tortoise(LandShape land, Lands lands, Bustards drf, int seed = 382)
        {
            this.land = land; this.lands = lands; this.drf = drf;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < 4; k++) LegAt[k] = new double[6];
        }

        public bool Ok() => lands.LandOpen(5) && Eve() < .8 && !(WetK() > .3) && CamDist() < 34;   // ttsOk

        // ttsSite()
        public bool Site()
        {
            Why = "";
            if (!lands.LandOpen(5)) { Why = "closed"; return false; }
            if (!drf.Search(CamX(), CamZ(), Project, 10, 382, false, 0, 0, out double bx, out double bz, out int bh)) { Why = "nomeadow"; return false; }
            if (C == null || TerraMath.JsHypot(bx - C[0], bz - C[1]) > .01)
            {
                C = new double[] { bx, bz, bh }; K = 0; Sites++; Near = 0;
                var o = new Tort { X = bx + (Rand() - .5) * .4 };
                o.Z = bz + (Rand() - .5) * .4; o.Yaw = Rand() * 6.283; o.St = EAT; o.T = 0; o.Dur = 2; o.Out = 1; o.Ph = Rand() * 6;
                if (!drf.Cell((int)Math.Floor(o.X), (int)Math.Floor(o.Z), bh)) { o.X = bx; o.Z = bz; }
                O = o;
            }
            return true;
        }

        // ttsPick(o)
        bool Pick(Tort o, out double px, out double pz)
        {
            int h = (int)C[2];
            for (int k = 0; k < 14; k++)
            {
                double a = Rand() * 6.283, r = Rand() * 1.4, x = C[0] + Math.Sin(a) * r, z = C[1] + Math.Cos(a) * r, l = TerraMath.JsHypot(x - o.X, z - o.Z);
                if (l < .3 || l > 1) continue;
                if (drf.Cell((int)Math.Floor(x), (int)Math.Floor(z), h) && drf.Line(o.X, o.Z, x, z, h)) { px = x; pz = z; return true; }
            }
            px = pz = 0;
            return false;
        }

        // ttsScare()
        public bool Scare()
        {
            var o = O;
            if (o == null || o.St == HIDE || o.St == PEEK) return false;
            o.St = HIDE; o.T = 0; o.Dur = 5 + Rand() * 2; Hides++; Cool = 25;
            if (CamDist() < 20 && TerraMath.JsHypot(CamX() - o.X, CamZ() - o.Z) < 8 && !Said)
            {
                Said = true;
                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3f);
            }
            return true;
        }

        // updateTts382(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if ((Chk -= d) <= 0)
            {
                Chk = 3;
                if (Ok())
                {
                    bool far = C == null || TerraMath.JsHypot(CamX() - C[0], CamZ() - C[1]) > 14;
                    if (far && K < .01) Site();
                }
            }
            bool show = Ok() && C != null && TerraMath.JsHypot(CamX() - C[0], CamZ() - C[1]) < 14 && drf.Cell((int)Math.Floor(C[0]), (int)Math.Floor(C[1]), (int)C[2]);
            K = C == null ? 0 : Math.Max(0, Math.Min(1, K + (show ? 1 : -1) * d));
            if (!(K > 0)) { Shown = false; return; }
            var o = O;
            double m = ReducedMotion ? 0 : 1, k = K;
            o.T += d; Cool -= d;
            bool close = CamDist() < 12 && TerraMath.JsHypot(CamX() - o.X, CamZ() - o.Z) < 2.5;
            Near = close ? Near + d : 0;
            if (Near > 1.5 && Cool <= 0 && k > .9) Scare();
            double outT = 1, pitch = 0;
            if (o.St == WALK)
            {
                double u = Math.Min(1, o.T / o.Dur);
                o.X = o.Fx + (o.Tx - o.Fx) * u; o.Z = o.Fz + (o.Tz - o.Fz) * u; o.Wk += d * 5 * m;
                if (u >= 1) { o.St = EAT; o.T = 0; o.Dur = 3 + Rand() * 2; }
            }
            else if (o.St == EAT)
            {
                pitch = .25 + .2 * Math.Max(0, Math.Sin(o.T * 2.4 + o.Ph)) * m;
                if (o.T >= o.Dur)
                {
                    if (Pick(o, out double px, out double pz))
                    {
                        o.St = WALK; o.T = 0; o.Fx = o.X; o.Fz = o.Z; o.Tx = px; o.Tz = pz;
                        o.Dur = TerraMath.JsHypot(px - o.X, pz - o.Z) / .05; o.Yaw = Math.Atan2(px - o.X, pz - o.Z);
                    }
                    else { o.T = 0; o.Dur = 2; }
                }
            }
            else if (o.St == HIDE) { outT = 0; if (o.T >= o.Dur) { o.St = PEEK; o.T = 0; o.Dur = 3.2; } }
            else if (o.St == PEEK)
            {
                outT = o.T < 1.2 ? .55 * o.T / 1.2 : o.T < 2.2 ? .55 : Math.Min(1, .55 + .45 * (o.T - 2.2));
                if (o.T >= o.Dur) { o.St = EAT; o.T = 0; o.Dur = 1.5; }
            }
            o.Out = o.St == HIDE ? Math.Max(0, o.Out - d / .5) : o.St == PEEK ? outT : Math.Min(1, o.Out + d / .8);
            double s = 1.8 * k, g = land.SampleY(o.X, o.Z), lift = (.006 + .03 * o.Out) * s, bob = o.St == WALK ? Math.Abs(Math.Sin(o.Wk)) * .003 * s : 0;
            Shown = true;
            BodyAt[0] = o.X + TerraMath.Wdx(o.X, o.Z); BodyAt[1] = g + lift + bob; BodyAt[2] = o.Z + TerraMath.Wdz(o.X, o.Z); BodyAt[3] = o.Yaw; BodyAt[4] = s;
            double ho = o.Out;
            HeadAt[0] = .022; HeadAt[1] = -.01 + .07 * ho; HeadAt[2] = pitch * ho; HeadAt[3] = .9 + .1 * ho;
            for (int n = 0; n < 4; n++)
            {
                var q = LP[n]; var l = LegAt[n];
                double sw = o.St == WALK ? .4 * Math.Sin(o.Wk + (q[2] != 0 ? Math.PI : 0)) * m : 0, lo = o.Out;
                l[0] = q[0] * (.75 + .25 * lo); l[1] = .03; l[2] = q[1] * (.8 + .2 * lo); l[3] = sw; l[4] = (q[0] < 0 ? -.25 : .25) * lo; l[5] = .15 + .85 * lo;
            }
        }
    }
}
