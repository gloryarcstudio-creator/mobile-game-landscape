// The turkey at each farm that keeps hens (step U47), the prototype's updateTurkey144 without its gobble (sound comes
// later): one a farm, walking like the rooster but slower (.32 a second, turning at 4, hopping .016), waiting 3..8 s and
// nodding while it stands. Its display (5 s): the fan rises from lying along the back to upright and opens, the body
// puffs up by a tenth, the wings droop and spread, the head goes down a little and the bird turns slowly one way. It
// shows off: by day (eve < .6) the one nearest the view when the cool-down runs out (first 15 s, then 12..25 s, or 6 s
// when none is near); when a walking resident comes within 1.2 of it (checked every 2 s, then not for 20 s); and as an
// answer 1.4..2.4 s after a rooster crows, if one is near the view. The first display seen near the view is told once
// a game (chronOnce turkey1). Drawn 1.3 times the size; fan and wings hang on the body as the prototype's matrices.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Turkey
    {
        public Building B;
        public double X, Z, Tx, Tz, Wait, Rot, Ph, K, Spin;
        public bool Ok;
        public double Pitch, Hop, Fan, Puff = 1, Wd;   // this frame's head pitch (rotation.x = .6 pitch), hop, fan and wing spread
    }

    public sealed class Turkeys : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U632
        public const int N = Roosters.N;
        public const double WALK = .32, SHOW = 5, SCALE = 1.3;
        public const string SHOW_TOAST = "Индюк распустил хвост веером";
        public readonly List<Turkey> List = new List<Turkey>();
        public int Display = -1, ShowN, Ro, Ak;   // TK.d, TK.n, TK.ro (the rooster's crows seen), TK.ak
        public double E, Cool = 15, Ans;          // TK.e, TK.cool, TK.ans
        public bool Said;                         // TK.said: told this session
        public bool Talks;                        // TK.gob: the turkeys gobble (its notes draw chances; off in the tests, as in the prototype's run)
        public Func<double, double, bool> Walker;  // a walking resident within 1.2 of x, z
        public Func<string, bool> ChronOnce;
        public event Action<string> Toast;
        readonly Hens hens;
        double tkT;

        public Turkeys(Hens hens)
        {
            this.hens = hens;
            for (int k = 0; k < N; k++) List.Add(new Turkey { Rot = k * 1.9 + 1, Ph = k * 2.3 });
        }

        static double Dist(Turkey h, double x, double z) => Math.Sqrt((h.X - x) * (h.X - x) + (h.Z - z) * (h.Z - z));

        // tkStart(k): it stops and will turn one way at .5..9 a second
        public bool Start(int k)
        {
            if (k < 0 || k >= N) return false;
            var h = List[k];
            if (h.B == null || !h.Ok || Display >= 0) return false;
            Display = k; E = 0; ShowN++;
            h.Tx = h.X; h.Tz = h.Z;
            h.Spin = (hens.Rand() < .5 ? 1 : -1) * (.5 + hens.Rand() * .4);
            return true;
        }

        // tkNear(any)
        public int Near(bool any, double camX, double camZ, double camDist)
        {
            int best = -1; double bd = 1e9;
            for (int k = 0; k < N; k++)
            {
                var h = List[k];
                if (h.B == null || !h.Ok) continue;
                double d = Dist(h, camX, camZ);
                if ((any || d < 14 && camDist < 45) && d < bd) { bd = d; best = k; }
            }
            return best;
        }

        // the display e seconds in: up over .5 s, down over the last .6 s, smoothstepped
        public static double FanAt(double e)
        {
            double up = Math.Min(1, e / .5) * Math.Min(1, Math.Max(0, (SHOW - e) / .6));
            return up * up * (3 - 2 * up);
        }

        // the fan's and the wings' places on the body (prototype coordinates, before the body's 1.3)
        public static double FanTilt(double fan) => -1.35 * (1 - fan) - .12 * fan;   // rotation.x at (0, .17, -.11)
        public static double FanWide(double fan) => .3 + .7 * fan;                    // scale x
        public static double FanTall(double fan) => .75 + .25 * fan;                  // scale y
        public static double WingX(double wd) => .09 + .015 * wd;                     // ± along x
        public static double WingY(double wd) => .19 - .03 * wd;
        public static double WingTurn(double wd) => .08 + .35 * wd;                   // rotation.z, ±
        public static double WingTilt(double wd) => -.25 * wd;                       // then rotation.x
        public static double WingLong(double wd) => 1 + .45 * wd;                     // then scale y

        public void Update(double dt, double t, double eve, double camX, double camZ, double camDist, int roosterCrows)
        {
            if ((tkT -= dt) <= 0)
            {
                tkT = 2;
                var farms = hens.Farms();
                for (int k = 0; k < N; k++)
                {
                    var fb = k < farms.Count ? farms[k] : null;
                    if (List[k].B != fb) { List[k].B = fb; List[k].Ok = false; if (Display == k) Display = -1; }
                }
                if (Display < 0 && eve < .6)
                    for (int k = 0; k < N; k++)
                    {
                        var h = List[k];
                        if (h.B == null || !h.Ok || h.K > 0) continue;
                        if (Walker != null && Walker(h.X, h.Z)) { h.K = 20; Start(k); break; }
                    }
            }
            if (roosterCrows != Ro)
            {
                Ro = roosterCrows;
                if (Display < 0) { int k = Near(false, camX, camZ, camDist); if (k >= 0) { Ans = 1.4 + hens.Rand(); Ak = k; } }
            }
            if (Ans > 0 && (Ans -= dt) <= 0 && Display < 0) Start(Ak);
            if (Display < 0 && eve < .6 && (Cool -= dt) <= 0)
            {
                int near = Near(false, camX, camZ, camDist);
                Cool = near >= 0 && Start(near) ? 12 + hens.Rand() * 13 : 6;
            }
            for (int k = 0; k < N; k++)
            {
                var h = List[k];
                h.Pitch = h.Hop = h.Fan = h.Wd = 0; h.Puff = 1;
                if (h.B == null) continue;
                if (h.K > 0) h.K -= dt;
                if (!h.Ok || !hens.Land(hens.CellAt(h.X, h.Z), h.B))
                {
                    if (!hens.Spot(h.B, out double ax, out double az)) { h.Ok = false; if (Display == k) Display = -1; continue; }
                    h.X = h.Tx = ax; h.Z = h.Tz = az; h.Ok = true; h.Wait = hens.Rand() * 3;
                }
                if (Display == k)
                {
                    E += dt;
                    double se = E, fan = FanAt(se);
                    h.Fan = fan; h.Puff = 1 + .1 * fan; h.Wd = fan; h.Pitch = -.12 * fan;
                    if (se > .6 && se < 4.3) h.Rot += h.Spin * dt * (.5 + .5 * Math.Sin(se * 2));
                    if (se - dt < .7 && se >= .7 && !Said && Dist(h, camX, camZ) < 18 && camDist < 50)
                    {
                        Said = true;
                        if (ChronOnce == null || ChronOnce("turkey1")) Toast?.Invoke(SHOW_TOAST);
                    }
                    if (Talks && (se - dt < .7 && se >= .7 || se - dt < 2.9 && se >= 2.9 && hens.Rand() < .6)) Gobble(h, camX, camZ, camDist);
                    if (se > SHOW) { Display = -1; h.Wait = 1 + hens.Rand() * 2; }
                    continue;
                }
                double dx = h.Tx - h.X, dz = h.Tz - h.Z, d = Math.Sqrt(dx * dx + dz * dz);
                if (d < Hens.NEAR)
                {
                    if ((h.Wait -= dt) <= 0)
                    {
                        if (hens.Spot(h.B, out double nx, out double nz) && hens.Land(hens.CellAt((h.X + nx) / 2, (h.Z + nz) / 2), h.B)) { h.Tx = nx; h.Tz = nz; }
                        h.Wait = 3 + hens.Rand() * 5;
                    }
                    else h.Pitch = .45 * Math.Max(0, Math.Sin(t * 3 + h.Ph)) * Math.Max(0, Math.Sin(t * .6 + h.Ph));
                }
                else
                {
                    double sp = Math.Min(d, WALK * dt);
                    h.X += dx / d * sp; h.Z += dz / d * sp;
                    double da = Math.Atan2(dx, dz) - h.Rot;
                    while (da > Math.PI) da -= 2 * Math.PI;
                    while (da < -Math.PI) da += 2 * Math.PI;
                    h.Rot += da * Math.Min(1, dt * 4);
                    h.Hop = Math.Abs(Math.Sin(t * 7 + h.Ph)) * .016;
                }
            }
        }

        // tkGobble(h)
        void Gobble(Turkey h, double camX, double camZ, double camDist)
        {
            if (Dist(h, camX, camZ) > 18 || camDist > 50) return;
            for (int q = 0; q < 7; q++) this.Beep(330 - q * 14 + hens.Rand() * 30, .055, .01 * (q < 5 ? 1 : .7), "sawtooth", 230 - q * 10, q * .065);
        }

        public void Pose(Turkey h, out double x, out double y, out double z) => hens.PoseAt(h.X, h.Z, h.Hop, out x, out y, out z);
    }
}
