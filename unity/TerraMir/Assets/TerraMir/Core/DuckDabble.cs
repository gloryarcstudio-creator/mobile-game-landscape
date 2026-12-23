// A duck up-ends to feed (step U212), the prototype's updateDtp310, from spring to autumn by day (eve under .75), not in a storm
// or heavy rain, with the camera within 40: 200 s in (each try 20 s apart; 260 to 420 s after a visit) one of the ducks by the
// shore near the view is taken over (Ducks skips it): one that rests on its spot with no other duck within .6, within 11 of the
// view and on the screen, the nearest. It slows and turns away from the camera (slow .8 s), tips forward about its waterline
// (tip .45 s, pitch 1.8: the head goes under, the tail and two orange feet stick up, a ripple), feeds with the tail waggling and
// the feet paddling (feed 2.8 s, a second ripple), rights itself (up .4 s, a ripple), shakes with a burst of ten drops (shake
// 1.1 s) and quacks (.9 s), then is handed back to the ducks, resting 1 to 3 s. If the duck goes off the water the scene ends.
// The first feed near the view goes to the chronicle, with a message. Looks only: the sounds are not ported (they draw no
// chances), nothing is saved. Positions are on the grid; the drawing adds the ground's warp.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class DuckDabble : IVoiced, IRustling
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U631
        public Action<double, double, double, double, double> Rustle { get; set; }
        public const string CHRON = "dtp1";         // «Утка впервые ныряла за кормом хвостиком вверх»
        public const string FEED_T = "Утка ныряет за кормом: из воды торчит только хвостик";
        public static readonly string[] SEQ = { "slow", "tip", "feed", "up", "shake", "quack" };   // DTP_SEQ
        static readonly double[] DUR = { .8, .45, 2.8, .4, 1.1, .9 };
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve;                    // eve
        public Func<double> RainK;                  // weather.k while it rains, else 0
        public Func<bool> Storm;                    // weather.cur === 'storm'
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double> CamPX = () => 0, CamPZ = () => 1;   // camera.position.x, .z (the page's z)
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public Func<int, bool> NearCam;             // nearCam(c)
        public Action<double, double> Ripple;       // ripple(x, z)
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        sealed class Drop { public double X, Y, Z, Vx, Vy, Vz; }

        // DTP
        public string St = "off";
        public int K = -1, Visits, Rp, Qk, LastK = -1;
        public double Cool = 200, U, Dur = 1, X, Z, Rot, R0, R1, Ph;
        public bool Said;
        readonly List<Drop> dr = new List<Drop>();
        // drawn: the taken duck while Shown at DuckAt [x, y, z, pitch, turn, roll] (YXZ; kept after the end for the last frame),
        // its feet while Feet (Pad: their paddle) and the drops [x, y, z]
        public bool Shown, Feet;
        public double Pad;
        public double[] DuckAt = new double[6];
        public readonly List<double[]> DropAt = new List<double[]>();
        readonly Ducks ducks; readonly LandShape land;

        public DuckDabble(Ducks ducks, LandShape land, int seed = 212)
        {
            this.ducks = ducks; this.land = land;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        public int Drops => dr.Count;

        // dtpOk(): by day, no storm or heavy rain, the camera within 40 (not in winter)
        bool Ok() => (Eve != null ? Eve() : 0) < .75 && !(Storm != null && Storm()) && !((RainK != null ? RainK() : 0) > .5) && CamDist() < 40;

        double[] Screen(double x, double y, double z) => Project != null ? Project(x, y, z) : new double[3];

        // dtpStart(false): the nearest duck at rest, alone, within 11 and on the screen
        bool Start()
        {
            int best = -1; double bd = 1e9;
            for (int k = 0; k < Ducks.N; k++)
            {
                var d = ducks.List[k];
                if (!d.Ok || TerraMath.JsHypot(d.Tx - d.X, d.Tz - d.Z) > .05
                    || ducks.List.Exists(o => o != d && o.Ok && (TerraMath.JsHypot(o.X - d.X, o.Z - d.Z) < .6 || TerraMath.JsHypot(o.Tx - d.X, o.Tz - d.Z) < .6))) continue;
                double dd = TerraMath.JsHypot(d.X - CamX(), d.Z - CamZ());
                if (dd > 11) continue;
                var v = Screen(d.X + TerraMath.Wdx(d.X, d.Z), LandShape.WATER, d.Z + TerraMath.Wdz(d.X, d.Z));
                if (v[2] >= 1 || Math.Abs(v[0]) > .75 || Math.Abs(v[1]) > .75) continue;
                if (dd < bd) { bd = dd; best = k; }
            }
            if (best < 0) return false;
            var w = ducks.List[best];
            double ux = CamPX() - CamX(), uz = CamPZ() - CamZ(), l = TerraMath.JsHypot(ux, uz);
            if (l == 0) l = 1;
            ux /= l; uz /= l;
            w.Tx = w.X; w.Tz = w.Z;
            St = "slow"; K = best; LastK = best; U = 0; Dur = .8; Said = false; Visits++; X = w.X; Z = w.Z; Rot = w.Rot; R0 = w.Rot;
            R1 = Math.Atan2(-ux, -uz) + (Rand() - .5) * .6; Ph = w.Ph; Rp = 0; Qk = 0; dr.Clear();
            return true;
        }

        // dtpEnd(): the duck goes back to the others, resting 1 to 3 s
        void End()
        {
            if (K >= 0) { var d = ducks.List[K]; d.Tx = d.X; d.Tz = d.Z; d.Rot = Rot; d.Wait = 1 + Rand() * 2; }
            St = "off"; K = -1; Cool = 260 + Rand() * 160; Feet = false; Shown = false;
        }

        // the taken duck: Ducks skips it while the scene runs
        public bool Taken(int k) => St != "off" && K == k;

        // updateDtp310(dt, t)
        public void Update(double dt, double t)
        {
            for (int q = dr.Count - 1; q >= 0; q--)
            {
                var p = dr[q];
                p.Vy -= 3.4 * dt; p.X += p.Vx * dt; p.Y += p.Vy * dt; p.Z += p.Vz * dt;
                if (p.Y < LandShape.WATER) dr.RemoveAt(q);
            }
            DropAt.Clear();
            foreach (var p in dr) DropAt.Add(new[] { p.X, p.Y, p.Z });
            if (St == "off")
            {
                Shown = false;
                if ((Cool -= dt) <= 0) { Cool = 20; if (Ok() && Start()) Cool = 300; }
                return;
            }
            var duck = ducks.List[K];
            int c = Guide.CellAt(land, X, Z);
            double m = ReducedMotion ? .4 : 1;
            if (!duck.Ok || !ducks.Water(c)) { End(); return; }
            U += dt;
            string st = St;
            double e = Math.Min(1, U / Dur), wx = X + TerraMath.Wdx(X, Z), wz = Z + TerraMath.Wdz(X, Z);
            Rot = st == "slow" ? R0 + Math.Atan2(Math.Sin(R1 - R0), Math.Cos(R1 - R0)) * TerraMath.SStep(0, 1, e) : R1;
            double pitch = Math.Sin(t * 1.7 + Ph) * .05, roll = 0, lift = 0, pad = 0;
            bool feet = false, near = NearCam != null && NearCam(c) && CamDist() < 38 && !ReducedMotion;
            if (st == "tip")
            {
                double k = TerraMath.SStep(0, 1, e);
                pitch = pitch * (1 - k) + 1.8 * k; lift = .02 * k; feet = e > .5;
                if (Rp < 1) { Rp = 1; Ripple?.Invoke(X, Z); if (near) this.Hiss(900, 500, .25, .025, 1.5); }
            }
            else if (st == "feed")
            {
                pitch = 1.8 + .12 * Math.Sin(U * 5) * m; roll = Math.Sin(U * 7) * .09 * m; lift = .02; feet = true; pad = Math.Sin(U * 18) * .7 * m;
                if (Rp < 2 && e > .45) { Rp = 2; Ripple?.Invoke(X + Math.Sin(Rot) * .05, Z + Math.Cos(Rot) * .05); }
                if (!Said && e > .25 && NearCam != null && NearCam(c))
                {
                    Said = true;
                    if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(FEED_T, 3.2f);
                }
            }
            else if (st == "up")
            {
                double k = 1 - TerraMath.SStep(0, 1, e);
                pitch = 1.8 * k - .12 * (1 - k); lift = .02 * k; feet = e < .5;
                if (Rp < 3 && e > .6) { Rp = 3; Ripple?.Invoke(X, Z); }
            }
            else if (st == "shake")
            {
                pitch = -.12 * (1 - TerraMath.SStep(.6, 1, e)); roll = .28 * Math.Sin(e * Math.PI * 9) * (1 - e) * m;
                if (Rp < 4 && e > .05)
                {
                    Rp = 4; if (near) this.Hiss(1800, 900, .35, .03, 1.2);
                    if (!ReducedMotion)
                        for (int q = 0; q < 10; q++)
                        {
                            double a = q / 10.0 * Math.PI * 2 + Rand() * .4, v = .35 + Rand() * .35;
                            dr.Add(new Drop { X = wx, Y = LandShape.WATER + .09, Z = wz, Vx = Math.Cos(a) * v, Vz = Math.Sin(a) * v, Vy = .5 + Rand() * .4 });
                        }
                }
            }
            else if (st == "quack")
            {
                double b = Math.Max(0, Math.Sin(e * Math.PI * 4));
                pitch = -.18 * b;
                if (Qk < 1 && e > .08) { Qk = 1; if (near) { this.Beep(470, .11, .03, "sawtooth", 360); this.Beep(455, .11, .03, "sawtooth", 345, .2); } }
            }
            if (e >= 1)
            {
                int i = Array.IndexOf(SEQ, st);
                if (i == SEQ.Length - 1) { End(); return; }
                St = SEQ[i + 1]; U = 0; Dur = DUR[i + 1];
            }
            DuckAt = new[] { wx, LandShape.WATER + .01 + Math.Sin(t * 2.3 + Ph) * .012 * (1 - lift * 40) + lift, wz, pitch, Rot, roll };
            Feet = feet; Pad = pad; Shown = true;
        }
    }
}
