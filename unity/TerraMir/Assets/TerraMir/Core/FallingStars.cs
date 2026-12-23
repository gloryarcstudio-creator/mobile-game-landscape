// Falling stars on clear evenings (step U626), the prototype's updateShootingStars, spawnStar and starTap: once in 16–38 s after dark a star with a tail
// of light falls across the sky for 1.3 s, always high in the view. A tap on it makes a wish: the star fades, coloured paper scatters from it and the wishes
// are counted; the first goes in the chronicle. The first star of a game says that it can be tapped. The count is kept in the save. The sound is not ported.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class FallingStars : ResidentScene
    {
        public const int TAIL = 16, PAPER = 14, COLOUR = 0xfff9e7;   // SS_N; the petals of a wish; 1, .95, .8 of the light
        const double LIFE = 1.3;                       // SS_LIFE
        protected override string Hook => "fallingstars";
        public sealed class Star { public double[] P, V; public double T; public bool Wished; }   // ss
        public Star S;
        public double Till = 14;                       // ssT
        public int Wishes;                             // starN
        bool told;                                     // starHint
        public Func<double> CamPY = () => 24;          // camera.position.y
        public Func<double> Tan = () => Math.Tan(16 * Math.PI / 180), Aspect = () => 1.6;   // of half the camera's angle; the view's width over its height
        public List<Petals.Petal> Paper;               // petals (null: none are thrown)

        public FallingStars(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 627) : base(land, lands, sites, folk, seed)
        {
            X = Z = -1e3; for (int k = 0; k < TAIL; k++) NewLight(COLOUR, false).Size = .42;
        }

        public static double[] Head(Star s, double u) => new[] { s.P[0] + s.V[0] * u, s.P[1] + s.V[1] * u, s.P[2] + s.V[2] * u };   // ssHead

        // unproject: the point `d` from the camera that is seen at a, b of the view
        double[] Ray(double a, double b, double d)
        {
            double x = a * Tan() * Aspect(), y = b * Tan(), l = Math.Sqrt(x * x + y * y + 1); var m = M4.Bill(0, 0, 0, CamQ(), 0, 1); x /= l; y /= l; double z = -1 / l;
            return new[] { CamPX() + (m[0] * x + m[4] * y + m[8] * z) * d, CamPY() + (m[1] * x + m[5] * y + m[9] * z) * d, CamPZ() + (m[2] * x + m[6] * y + m[10] * z) * d };
        }

        void Fall()   // spawnStar
        {
            double nx = (Rand() - .5) * 1.1, ny = .25 + Rand() * .45, sx = Rand() < .5 ? -1 : 1, d = CamDist() * .5; var a = Ray(nx, ny, d); var b = Ray(nx + sx * .45, ny - .22, d);
            S = new Star { P = a, V = new[] { b[0] - a[0], b[1] - a[1], b[2] - a[2] } };
            if (!told && Wishes == 0) { told = true; Say("Падающая звезда! Нажмите на неё, чтобы загадать желание"); }
        }

        public override void Update(double dt, double t)
        {
            foreach (var l in Lights) l.On = false;
            if (S == null)
            {
                if (EveNow <= .6 || Wet > 0) { Till = Math.Max(Till, 5); return; }
                if ((Till -= dt) > 0) return;
                Till = 16 + Rand() * 22; Fall();
            }
            S.T += dt / LIFE; if (S.T > 1.5) { S = null; return; }
            if (S.T >= 1) return;
            double glow = Math.Min(1, S.T * 6) * Math.Min(1, (1 - S.T) * 4 + .0001) * (S.Wished ? .4 : 1);
            for (int k = 0; k < TAIL; k++)
            {
                var p = Head(S, Math.Max(0, S.T - k * .018)); var l = Lights[k]; l.On = true; l.X = p[0]; l.Y = p[1]; l.Z = p[2]; l.Alpha = Math.Max(0, glow * Math.Pow(1 - k / (double)TAIL, 1.6));
            }
        }

        // starTap: a tap at x, y of a view w by h (y down, in the prototype's pixels) within 56 of the star or its tail
        public bool Tap(double x, double y, double w, double h)
        {
            if (S == null || S.Wished || Project == null) return false;
            double best = 1e9;
            for (int k = 0; k < 6; k++)
            {
                var p = Head(S, Math.Max(0, Math.Min(1, S.T) - k * .04)); var v = Project(p[0], p[1], p[2]); best = Math.Min(best, Hyp((v[0] * .5 + .5) * w - x, (-v[1] * .5 + .5) * h - y));
            }
            if (best > 56) return false;
            S.Wished = true; Wishes++; var at = Head(S, Math.Min(1, S.T)); int most = sites.WorksAs("nhall") ? Petals.MAX : Petals.CAP;
            for (int k = 0; k < PAPER && Paper != null && Paper.Count < most; k++)
            {
                double a = Rand() * 6.283, r = .4 + Rand() * .9;
                Paper.Add(new Petals.Petal { X = at[0], Y = at[1], Z = at[2], VX = Math.Cos(a) * r, VY = .6 + Rand(), VZ = Math.Sin(a) * r, Ph = Rand() * 6.283, Sp = 3 + Rand() * 4, Life = 3.5 }); Rand();   // its colour
            }
            ChronOnce?.Invoke("star1"); Say("Вы загадали желание. Загадано желаний: " + Wishes); return true;
        }
    }
}
