// The squirrels on the trees near the camera (step U150), the prototype's updateSquirrels in summer (one squirrel; three in
// autumn and none in winter, seasons the port has not): every 3 s, while fewer are out than wanted and before the evening,
// one comes out at the foot of a grown tree within 8 cells of where the camera looks (no resident within 2, no other squirrel
// on it). It looks about, scampers round the trunk, climbs it, clings there and comes down, or runs to another tree within 3;
// a resident within 1.2 sends it off to another tree (or away). After 30..55 s, or late in the evening, it fades away. The
// first squirrel clinging to a trunk goes into the chronicle. Nuts are autumn's. Mood only: not saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Squirrel
    {
        public bool On, Out, Nut;
        public int C;                         // its tree
        public double X, Z, Y, T, G, Rot, Life, Ph, Tx, Tz, A;
        public string St;                     // look, run, climb, cling, down
        public double Dx, Dz;                 // step U1009: how far the drawn bark is from the page's
        public double Pitch, Hop, By;         // this frame's rotation.x, hop and the ground under it (before it moved)
    }

    public sealed class Squirrels
    {
        public const int N = 4;               // SQ_N
        public const string CHRON = "sq1";    // «На деревьях у домов показались белки»
        public readonly List<Squirrel> List = new List<Squirrel>();
        public Func<double> Rand;             // Math.random
        public Func<double> Eve;              // eve
        public Func<double> CamX, CamZ;       // cam.tx, cam.tz
        public Func<string, bool> ChronOnce;
        public Func<int, bool> Skip;          // a tree another scene holds (the cat up a tree, U219)
        public int Shown;                     // sqMesh.count
        public double SqT = 2;                // sqT: seconds to the next look
        readonly LandShape land; readonly Lands lands; readonly Folk folk;

        public Squirrels(LandShape land, Lands lands, Folk folk, int seed = 150)
        {
            this.land = land; this.lands = lands; this.folk = folk;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) List.Add(new Squirrel());
        }

        double Grown(int c) => folk.GrowS != null && folk.GrowS[c] != 0 ? folk.GrowS[c] : 1;   // growS[c] || 1

        // trunkAt(c): the trunk's x, z and the tree's size
        public double[] TrunkAt(int c)
        {
            int i = c % land.W, j = c / land.W;
            double r1 = TerraMath.Hash(i * 1.7 + 2, j * 2.3 + 5), r2 = TerraMath.Hash(i * 3.1 + 7, j * 1.3 + 1), r3 = TerraMath.Hash(i + 13, j + 29);
            return new[] { land.StandX(i, j, r1), land.StandZ(i, j, r2), (.85 + r3 * .4) * Grown(c) };
        }

        // sqTrees(ci, cj, R): the grown trees out of the fog in the square round ci, cj
        public List<int> Trees(int ci, int cj, int R)
        {
            var L = new List<int>();
            for (int j = cj - R; j <= cj + R; j++)
                for (int i = ci - R; i <= ci + R; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    if (!land.Hot(c) && land.Obj[c] == Flora.T_TREE && Grown(c) > .85 && !lands.Hidden(c)) L.Add(c);
                }
            return L;
        }

        // step U1165: it does not run through the water to another tree
        bool Afoot(Squirrel q, int c) { if (land.ArtRevision < 455) return true; var p = TrunkAt(c); return land.DryWay(q.X, q.Z, p[0], p[1]); }

        // nor sits down in it beside its tree: it goes round the trunk to a dry side
        double Side(double[] p, double a) { for (int k = 0; k < 8 && land.Drowned(p[0] + Math.Sin(a) * .22, p[1] + Math.Cos(a) * .22); k++) a += Math.PI / 4; return a; }

        // sqGo(q, c)
        void Go(Squirrel q, int c)
        {
            var p = TrunkAt(c); double a = Side(p, Rand() * 6.283);
            q.C = c; q.Tx = p[0] + Math.Sin(a) * .2; q.Tz = p[1] + Math.Cos(a) * .2; q.St = "run";
        }

        bool Near(double x, double z, double r) => folk.People.Exists(f => Math.Abs(f.X - x) + Math.Abs(f.Z - z) < r);

        // updateSquirrels(dt, t): summer wants one
        public void Update(double dt, double t)
        {
            const int want = 1;
            double eve = Eve != null ? Eve() : 0;
            if ((SqT -= dt) <= 0)
            {
                SqT = 3;
                if (List.FindAll(o => o.On).Count < want && eve < .6)
                {
                    var q = List.Find(o => !o.On);
                    var L = Trees((int)Math.Floor(CamX != null ? CamX() : 0), (int)Math.Floor(CamZ != null ? CamZ() : 0), 8).FindAll(c =>
                    {
                        var p = TrunkAt(c);
                        return !Near(p[0], p[1], 2) && !List.Exists(o => o.On && o.C == c) && !(Skip != null && Skip(c));
                    });
                    if (q != null && L.Count > 0)
                    {
                        int c = L[(int)Math.Floor(Rand() * L.Count)]; var p = TrunkAt(c); double a = Side(p, Rand() * 6.283);
                        q.On = true; q.C = c; q.X = p[0] + Math.Sin(a) * .22; q.Z = p[1] + Math.Cos(a) * .22; q.Y = 0; q.St = "look"; q.T = 1 + Rand() * 2;
                        q.G = 0; q.Rot = a + Math.PI; q.Life = 30 + Rand() * 25; q.Nut = false; q.Out = false; q.Ph = Rand() * 6;
                    }
                }
            }
            int n = 0;
            foreach (var q in List)
            {
                if (!q.On) continue;
                var p = TrunkAt(q.C);
                if (land.Obj[q.C] != Flora.T_TREE || lands.Hidden(q.C)) q.Out = true;
                q.Life -= dt;
                if (q.Life < 0 || eve > .75) q.Out = true;
                if (!q.Out && Near(q.X, q.Z, 1.2) && q.St != "climb" && q.St != "cling")
                {
                    var L = Trees((int)Math.Floor(q.X), (int)Math.Floor(q.Z), 3).FindAll(c => c != q.C && Afoot(q, c));
                    if (L.Count > 0) Go(q, L[(int)Math.Floor(Rand() * L.Count)]); else q.Out = true;
                }
                q.G = q.Out ? q.G - dt * 1.5 : Math.Min(1, q.G + dt * 1.5);
                if (q.G <= 0 && q.Out) { q.On = false; continue; }
                double pitch = 0, hop = 0, by = land.StandY(q.X, q.Z);
                if (q.St == "look")
                {
                    pitch = -.45; q.Y = 0;
                    if ((q.T -= dt) <= 0)
                    {
                        double r = Rand();
                        if (r < .5) { q.St = "climb"; q.A = Math.Atan2(q.X - p[0], q.Z - p[1]); q.T = 0; }
                        else if (r < .8) { double a = Side(p, Rand() * 6.283); q.Tx = p[0] + Math.Sin(a) * .22; q.Tz = p[1] + Math.Cos(a) * .22; q.St = "run"; }
                        else
                        {
                            var L = Trees((int)Math.Floor(q.X), (int)Math.Floor(q.Z), 3).FindAll(c => c != q.C && Afoot(q, c));
                            if (L.Count > 0) Go(q, L[(int)Math.Floor(Rand() * L.Count)]); else q.T = 1;
                        }
                    }
                }
                else if (q.St == "run")
                {
                    double dx = q.Tx - q.X, dz = q.Tz - q.Z, d = Math.Sqrt(dx * dx + dz * dz), sp = 1.5 * dt;
                    if (d <= sp) { q.X = q.Tx; q.Z = q.Tz; q.St = "look"; q.T = .8 + Rand() * 2; }
                    else { q.X += dx / d * sp; q.Z += dz / d * sp; q.Rot = Math.Atan2(dx, dz); hop = Math.Abs(Math.Sin(t * 16 + q.Ph)) * .06; }
                }
                else if (q.St == "climb" || q.St == "down")
                {
                    q.T += dt;
                    double e = Math.Min(1, q.T / 1.1), h = .55 * p[2];
                    q.X = p[0] + Math.Sin(q.A) * .07 * p[2]; q.Z = p[1] + Math.Cos(q.A) * .07 * p[2]; q.Rot = q.A + Math.PI;
                    pitch = q.St == "climb" ? -Math.PI / 2 : Math.PI / 2; q.Y = q.St == "climb" ? h * e : h * (1 - e);
                    if (q.St == "down") q.Rot = q.A;
                    if (e >= 1)
                    {
                        if (q.St == "climb") { q.St = "cling"; q.T = 1.5 + Rand() * 2.5; }
                        else { q.St = "look"; q.T = .6 + Rand(); double a = q.A; q.X = p[0] + Math.Sin(a) * .22; q.Z = p[1] + Math.Cos(a) * .22; q.Rot = a; }
                    }
                }
                else if (q.St == "cling")
                {
                    q.X = p[0] + Math.Sin(q.A) * .07 * p[2]; q.Z = p[1] + Math.Cos(q.A) * .07 * p[2]; q.Y = .55 * p[2]; q.Rot = q.A + Math.PI;
                    pitch = -Math.PI / 2 + (Math.Sin(t * 3 + q.Ph) > .6 ? .25 : 0);
                    if ((q.T -= dt) <= 0) { q.St = "down"; q.T = 0; }
                }
                if (n >= N) continue;
                q.Pitch = pitch; q.Hop = hop; q.By = by; n++; q.Dx = q.Dz = 0; if (land.Boles != null) { p = TrunkAt(q.C); double x = q.X, z = q.Z; land.Boles.Cling(q.C, p[2], q.Y, .07 * p[2], p[0], p[1], ref x, ref z); q.Dx = x - q.X; q.Dz = z - q.Z; }
                if (q.G > .9 && q.St == "cling") ChronOnce?.Invoke(CHRON);
            }
            Shown = n;
        }

        // where the prototype places a squirrel (sqD, YXZ order: rot about y, then pitch about x; scale max(.001, g) × 1.6)
        public static void Pose(Squirrel q, out double x, out double y, out double z)
        {
            x = q.X + TerraMath.Wdx(q.X, q.Z) + q.Dx; y = q.By + q.Y + q.Hop; z = q.Z + TerraMath.Wdz(q.X, q.Z) + q.Dz;
        }

        public static double Size(Squirrel q) => Math.Max(.001, q.G) * 1.6;
    }
}
