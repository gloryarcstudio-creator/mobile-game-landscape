// Maple seeds (step U537), the prototype's updateMaple150 (KL, klWant, klDrop, klGust): on windy days (wind over .25; autumn in the
// prototype, no seasons in the game: any time), not in rain over .3 or a storm, before evening (eve under .6), in the meadow look,
// the camera within 40, winged seeds come off the crowns of grown trees within 7 of the view: a trickle (one every .5 to 1.2 s) and
// gusts (every 7 to 14 s, 8 to 13 seeds from one or two trees, edge trees with three tree neighbours or fewer first). A seed leaves
// from under the crown edge on the downwind side (toward the camera when a tree stands downwind), spins like a little helicopter
// (12 to 16 a second, wing tilted .3), sinks .22 to .32 a second, drifts downwind at .45 of the wind on a small circle, lies on the
// ground 6 to 10 s and shrinks away; 48 at most. The first gust with the camera within 32 goes into the chronicle, with a message.
// Looks only, nothing is saved. The seeds are given as three.js matrices (16 numbers, column by column, prototype coordinates).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class MapleSeed
    {
        public double X, Z, Y, Vy, Spin, Ws, Ph, Life, S = 1;
        public int St;
    }

    public sealed class MapleSeeds
    {
        public const int N = 48;                     // KL_N
        public const string CHRON = "maple1";        // «Осенний ветер впервые закружил над деревьями крылатки»
        public const string SAY = "С деревьев слетают крылатки и кружатся, как вертолётики";
        public Func<double> Rand;                    // Math.random
        public Func<bool> Season;                    // autumn, winter under .3, the meadow look (null: yes)
        public Func<double> Eve, RainK;              // eve; weather.k while it rains, else 0
        public Func<bool> Storm;                     // a storm
        public Wind Wind = new Wind();
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30, CamPX = () => 0, CamPZ = () => 0;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        // KL
        public double T = 2, G = 6;
        public int Gusts, Total;
        public readonly List<MapleSeed> List = new List<MapleSeed>();   // kls
        public int Count;                            // klM.count
        public readonly double[][] M = new double[N][];
        readonly LandShape land; readonly Lands lands; readonly Squirrels sq;

        public MapleSeeds(LandShape land, Lands lands, Squirrels sq, int seed = 150)
        {
            this.land = land; this.lands = lands; this.sq = sq;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) M[k] = new double[16];
        }

        int CellAt(double x, double z) => Guide.CellAt(land, x, z);

        // klWant()
        public bool Want() => (Season == null || Season()) && Wind.S > .25 && !((RainK != null ? RainK() : 0) > .3) && !(Storm != null && Storm())
                              && (Eve != null ? Eve() : 0) < .6 && CamDist() < 40;

        // brTreeN(c): trees round the cell
        int TreeN(int c)
        {
            int i = c % land.W, j = c / land.W, n = 0;
            for (int y = j - 1; y <= j + 1; y++)
                for (int x = i - 1; x <= i + 1; x++)
                    if ((x != i || y != j) && land.Inb(x, y) && land.Obj[land.Idx(x, y)] == Flora.T_TREE) n++;
            return n;
        }

        // klDrop(c)
        bool Drop(int c)
        {
            if (List.Count >= N) return false;
            var p = sq.TrunkAt(c);
            int dc = CellAt(p[0] + Math.Sin(Wind.A), p[1] + Math.Cos(Wind.A));
            double a0 = land.Obj[dc] == Flora.T_TREE ? Math.Atan2(CamPX() - p[0], CamPZ() - p[1]) : Wind.A, a = a0 + (Rand() - .5) * 2, r = (.3 + Rand() * .15) * p[2];
            var q = new MapleSeed { X = p[0] + Math.Sin(a) * r, Z = p[1] + Math.Cos(a) * r };
            q.Y = land.CurY[c] + (.45 + Rand() * .2) * p[2]; q.Vy = .22 + Rand() * .1; q.Spin = Rand() * 6.28;
            double ws = 12 + Rand() * 4; q.Ws = ws * (Rand() < .5 ? 1 : -1); q.Ph = Rand() * 6.28; q.Life = 6 + Rand() * 4;
            List.Add(q); Total++; return true;
        }

        // klGust()
        int Gust()
        {
            var L = sq.Trees((int)Math.Floor(CamX()), (int)Math.Floor(CamZ()), 7);
            if (L.Count == 0) return 0;
            var E = L.FindAll(c => TreeN(c) <= 3);
            if (E.Count > 0) L = E;
            int n = 1 + (Rand() < .4 ? 1 : 0), k = 0;
            for (int q = 0; q < n; q++)
            {
                int c = L[(int)Math.Floor(Rand() * L.Count)], m = 8 + (int)Math.Floor(Rand() * 6);
                for (int i = 0; i < m; i++) if (Drop(c)) k++;
            }
            if (k > 0)
            {
                Gusts++;
                if (CamDist() < 32 && (ChronOnce == null || ChronOnce(CHRON))) Toast?.Invoke(SAY, 3.2f);
            }
            return k;
        }

        // updateMaple150(dt, t)
        public void Update(double dt, double t)
        {
            if (Want())
            {
                if ((T -= dt) <= 0)
                {
                    T = .5 + Rand() * .7;
                    var L = sq.Trees((int)Math.Floor(CamX()), (int)Math.Floor(CamZ()), 7);
                    if (L.Count > 0) Drop(L[(int)Math.Floor(Rand() * L.Count)]);
                }
                if ((G -= dt) <= 0) { G = 7 + Rand() * 7; Gust(); }
            }
            if (List.Count == 0) { Count = 0; return; }
            double wx = Math.Sin(Wind.A) * Wind.S * .45, wz = Math.Cos(Wind.A) * Wind.S * .45;
            for (int i = List.Count - 1; i >= 0; i--)
            {
                var q = List[i];
                if (q.St == 0)
                {
                    q.Spin += q.Ws * dt; q.X += wx * dt + Math.Cos(q.Spin * .25 + q.Ph) * .06 * dt; q.Z += wz * dt + Math.Sin(q.Spin * .25 + q.Ph) * .06 * dt; q.Y -= q.Vy * dt;
                    if (!land.Inb((int)Math.Floor(q.X), (int)Math.Floor(q.Z)) || lands.Hidden(CellAt(q.X, q.Z))) { List.RemoveAt(i); continue; }
                    double gy = land.StandY(q.X, q.Z);
                    if (q.Y <= gy + .012) { q.Y = gy + .006; q.St = 1; }
                }
                else
                {
                    q.Life -= dt; q.S = Math.Min(1, q.Life / 1.2);
                    if (q.Life <= 0) { List.RemoveAt(i); continue; }
                }
            }
            int n = 0;
            foreach (var q in List)
            {
                // klD: position (warped), rotation (0, spin, tilt) in YXZ order, scale 1.8 s
                double c = Math.Cos(q.Spin), d = Math.Sin(q.Spin), rz = q.St == 0 ? .3 : .05, e = Math.Cos(rz), f = Math.Sin(rz), sc = 1.8 * q.S;
                var m = M[n++];
                m[0] = c * e * sc; m[1] = f * sc; m[2] = -d * e * sc; m[3] = 0;
                m[4] = -c * f * sc; m[5] = e * sc; m[6] = d * f * sc; m[7] = 0;
                m[8] = d * sc; m[9] = 0; m[10] = c * sc; m[11] = 0;
                m[12] = q.X + TerraMath.Wdx(q.X, q.Z); m[13] = q.Y; m[14] = q.Z + TerraMath.Wdz(q.X, q.Z); m[15] = 1;
            }
            Count = n;
        }
    }
}
