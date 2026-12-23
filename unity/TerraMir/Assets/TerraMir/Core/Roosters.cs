// The rooster at each farm that keeps hens (step U46), the prototype's updateRooster102 without its sound and without
// the bird-in-the-hand scene: one a farm for the first four finished farms (the hens' farms), walking like the hens
// (henLand, henSpot) but slower (.4 a second, turning at 5, hopping .018) and waiting 2.5..7.5 s, nodding while it
// stands. When the calm evening ends (eve falls past .35) the four roosters nearest the view crow in turn, the first
// after .4 s and each next one 1.7..2.5 s later (roDawn); by day, while eve < .3 and no dawn queue waits, the one nearest
// the view (within 14 cells, the camera nearer than 45) crows when the cool-down runs out: first 40 s, then 60..120 s
// after a crow, or 10 s when none was near (roNear). A crow lasts 2.7 s: the rooster stops and turns toward the view, its
// head goes back .5 in .35 s and trembles until 2.2 s, then comes down by 2.7 s; its wings flap from .08 to 1.05 s with
// a small hop. The first crow of a game says so (chronOnce rooster1). Drawn 1.15 times the size, with two wings hinged
// at (±.08, .165, -.005), rotation.z ±wing.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class Rooster
    {
        public Building B;
        public double X, Z, Tx, Tz, Wait, Rot, Ph;
        public bool Ok;
        public double Pitch, Hop, Wing = .06;   // this frame's head pitch (rotation.x = .6 pitch), hop and wing angle
    }

    public sealed class Roosters : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U630
        public const int N = Hens.N / Hens.PER_FARM;   // RO_N
        public const double WALK = .4, CROW_LEN = 2.7, SCALE = 1.15, WING_REST = .06;
        public const string CROW_TOAST = "Петух кричит «ку-ка-ре-ку»";
        public readonly List<Rooster> List = new List<Rooster>();
        public int Crow = -1, CrowN;            // RO.crow (-1 when none crows), RO.n
        public double CrowE, Cool = 40, PrevEve; // RO.e, RO.cool, RO.pe
        public readonly List<double[]> Queue = new List<double[]>();   // RO.q: [rooster, seconds to wait]
        public Func<string, bool> ChronOnce;    // the journal's chronOnce; null: say it every time
        public event Action<string> Toast;
        public Func<int, bool> Fighting;        // step U524: rooster k is in the fight (PTB.k): it leaves its walk and does not crow
        readonly Hens hens;
        double roT;

        public Roosters(Hens hens)
        {
            this.hens = hens;
            for (int k = 0; k < N; k++) List.Add(new Rooster { Rot = k * 2.3, Ph = k * 1.7 });
        }

        static double Dist(Rooster h, double x, double z) => Math.Sqrt((h.X - x) * (h.X - x) + (h.Z - z) * (h.Z - z));

        // roCrowStart(k): it stops where it is and turns toward the view, give or take .7
        public bool CrowStart(int k, double camX, double camZ)
        {
            if (k < 0 || k >= N) return false;
            var h = List[k];
            if (h.B == null || !h.Ok || Crow >= 0 || Fighting != null && Fighting(k)) return false;
            Crow = k; CrowE = 0; CrowN++;
            h.Tx = h.X; h.Tz = h.Z;
            h.Rot = Math.Atan2(camX - h.X, camZ - h.Z) + (hens.Rand() - .5) * 1.4;
            return true;
        }

        // roNear(any): the rooster nearest the view; unless any, only within 14 cells with the camera nearer than 45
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

        // roDawn(): the four nearest the view, in order, each waiting .4 + n (1.7..2.5) s
        public int Dawn(double camX, double camZ)
        {
            var ks = Enumerable.Range(0, N).Where(k => List[k].B != null && List[k].Ok).OrderBy(k => Dist(List[k], camX, camZ)).ToList();
            Queue.Clear();
            for (int n = 0; n < ks.Count && n < 4; n++) Queue.Add(new double[] { ks[n], .4 + n * (1.7 + hens.Rand() * .8) });
            return Queue.Count;
        }

        // the crow's pose e seconds in: head pitch, wing angle, hop
        public static void CrowPose(double e, out double pitch, out double wing, out double hop)
        {
            if (e < .35) pitch = -.5 * e / .35;
            else if (e < 2.2) pitch = -.5 - Math.Sin(e * 26) * .04;
            else pitch = -.5 * Math.Max(0, 1 - (e - 2.2) / .5);
            wing = WING_REST; hop = 0;
            if (e > .08 && e < 1.05) { wing = .75 + .55 * Math.Sin((e - .08) * 32); hop = Math.Sin(Math.PI * (e - .08) / .97) * .035; }
        }

        public void Update(double dt, double t, double eve, double camX, double camZ, double camDist)
        {
            if ((roT -= dt) <= 0)
            {
                roT = 2;
                var farms = hens.Farms();
                for (int k = 0; k < N; k++)
                {
                    var fb = k < farms.Count ? farms[k] : null;
                    if (List[k].B != fb) { List[k].B = fb; List[k].Ok = false; if (Crow == k) Crow = -1; }
                }
            }
            // morning: the evening has just ended
            if (PrevEve > .35 && eve <= .35 && eve < PrevEve && Queue.Count == 0) Dawn(camX, camZ);
            PrevEve = eve;
            foreach (var q in Queue) q[1] -= dt;
            if (Crow < 0 && Queue.Count > 0 && Queue[0][1] <= 0) { int first = (int)Queue[0][0]; Queue.RemoveAt(0); CrowStart(first, camX, camZ); }
            if (Crow < 0 && Queue.Count == 0 && eve < .3 && (Cool -= dt) <= 0)
            {
                int near = Near(false, camX, camZ, camDist);
                Cool = near >= 0 && CrowStart(near, camX, camZ) ? 60 + hens.Rand() * 60 : 10;
            }
            for (int k = 0; k < N; k++)
            {
                var h = List[k];
                h.Pitch = 0; h.Hop = 0; h.Wing = WING_REST;
                if (h.B == null || Fighting != null && Fighting(k)) continue;
                if (!h.Ok || !hens.Land(hens.CellAt(h.X, h.Z), h.B))
                {
                    if (!hens.Spot(h.B, out double ax, out double az)) { h.Ok = false; if (Crow == k) Crow = -1; continue; }
                    h.X = h.Tx = ax; h.Z = h.Tz = az; h.Ok = true; h.Wait = hens.Rand() * 3;
                }
                if (Crow == k)
                {
                    CrowE += dt;
                    double ce = CrowE;
                    CrowPose(ce, out double cp, out double cw, out double ch);
                    h.Pitch = cp; h.Wing = cw; h.Hop = ch;
                    if (ce - dt < .35 && ce >= .35)
                    {
                        if (ChronOnce == null || ChronOnce("rooster1")) Toast?.Invoke(CROW_TOAST);
                        if (TerraMath.JsHypot(h.X - camX, h.Z - camZ) < 18 && camDist < 50)
                        {
                            const double v = .011;
                            this.Beep(560, .13, v, "sawtooth", 640); this.Beep(720, .13, v, "sawtooth", 780, .15); this.Beep(850, .2, v * 1.1, "sawtooth", 940, .3);
                            this.Beep(990, .75, v, "sawtooth", 600, .52); this.Beep(1980, .7, v * .25, "square", 1200, .54);
                        }
                    }
                    if (ce > CROW_LEN) { Crow = -1; h.Wait = 1 + hens.Rand() * 2; }
                    continue;
                }
                double dx = h.Tx - h.X, dz = h.Tz - h.Z, d = Math.Sqrt(dx * dx + dz * dz);
                if (d < Hens.NEAR)
                {
                    if ((h.Wait -= dt) <= 0)
                    {
                        if (hens.Spot(h.B, out double nx, out double nz) && hens.Land(hens.CellAt((h.X + nx) / 2, (h.Z + nz) / 2), h.B)) { h.Tx = nx; h.Tz = nz; }
                        h.Wait = 2.5 + hens.Rand() * 5;
                    }
                    else h.Pitch = .5 * Math.Max(0, Math.Sin(t * 4 + h.Ph)) * Math.Max(0, Math.Sin(t * .7 + h.Ph));
                }
                else
                {
                    double sp = Math.Min(d, WALK * dt);
                    h.X += dx / d * sp; h.Z += dz / d * sp;
                    double da = Math.Atan2(dx, dz) - h.Rot;
                    while (da > Math.PI) da -= 2 * Math.PI;
                    while (da < -Math.PI) da += 2 * Math.PI;
                    h.Rot += da * Math.Min(1, dt * 5);
                    h.Hop = Math.Abs(Math.Sin(t * 9 + h.Ph)) * .018;
                }
            }
        }

        public void Pose(Rooster h, out double x, out double y, out double z) => hens.PoseAt(h.X, h.Z, h.Hop, out x, out y, out z);
    }
}
