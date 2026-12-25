// Bridges (step U32), the prototype's bridgeCheck, the 'bridge' branch of confirmOp and bridgeGeo: a bridge starts on
// land and runs straight (along the longer of the two directions) over the water to the first land on the far
// side; at most 10 water cells, shores at most one level apart, nothing built in the way; each water cell costs 2
// wood. Its cells (LandShape.BridgeAt) can be walked at a deck level going evenly from one shore to the other
// (BridgeLvl), they keep the clouds of the east and of the observatory's islet away, boats cannot pass under, and
// the land at both ends cannot be dug or built on. The mesh is bridgeGeo's: planks, posts down to the deep floor
// and two rails, in prototype coordinates (z not mirrored), one colour per triangle.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    [Serializable]
    public sealed class Bridge { public int Ai, Aj, Di, Dj, N, Ha, Hb; }   // {ai, aj, di, dj, n, ha, hb}

    public sealed class BridgeCheck
    {
        public bool Ok; public string Why = ""; public Bridge Br;
    }

    public sealed class Bridges
    {
        public const int COST = 2, MAX = 10;   // COST_BRIDGE, MAX_BRIDGE
        public const string Hint = "Ведите от берега через воду до другого берега. Клетка моста стоит 2 дерева.";
        public const string HintTap = "Коснитесь светлой клетки или ведите от неё через воду. Клетка моста стоит 2 дерева.";      // step U851
        public const string StartOnLand = "Начните мост на суше";
        public const string DragHint = "Ведите палец от берега через воду до другого берега";

        readonly LandShape land; readonly Lands lands; readonly Stock stock;
        public event Action<string, bool> Toast;

        public Bridges(LandShape land, Lands lands, Stock stock) { this.land = land; this.lands = lands; this.stock = stock; }

        // bridgeCheck(a, b)
        public BridgeCheck Check(int ai, int aj, int bi, int bj)
        {
            int dx = bi - ai, dz = bj - aj;
            bool horiz = Math.Abs(dx) >= Math.Abs(dz);
            int len = horiz ? Math.Abs(dx) : Math.Abs(dz);
            int di = horiz ? Math.Sign(dx) : 0, dj = horiz ? 0 : Math.Sign(dz), ha = land.Heights[land.Idx(ai, aj)];
            var br = new Bridge { Ai = ai, Aj = aj, Di = di, Dj = dj, N = Math.Max(1, len - 1), Ha = ha, Hb = ha };
            if (land.NeighbourAt(land.Idx(ai, aj))) return No("Здесь стоит постройка", null);
            if (ha < 2) return No(StartOnLand, null);
            if (len < 2) return No("Ведите мост через воду до другого берега", len > 0 ? br : null);
            for (int k = 1; k < len; k++)
            {
                int c = land.Idx(ai + di * k, aj + dj * k);
                if (land.NeighbourAt(c) || land.Bld[c] != 0) return No("Здесь стоит постройка", br);
                if (land.Heights[c] >= 2)
                {
                    br.N = k - 1;
                    if (k < 2) return No("Между берегами нет воды", null);
                    return Finish(br, c);
                }
                if (land.BridgeAt[c] != 0) return No("Здесь уже есть мост", br);
            }
            int e = land.Idx(ai + di * len, aj + dj * len);
            if (land.Heights[e] < 2) return No(len - 1 >= MAX ? "Слишком длинный мост: максимум " + MAX + " клеток воды" : "Доведите мост до другого берега", br);
            return Finish(br, e);
        }

        BridgeCheck Finish(Bridge br, int e)
        {
            br.Hb = land.Heights[e];
            int ka = land.Region[land.Idx(br.Ai, br.Aj)], ke = land.Region[e];
            if ((ke != 0 && !lands.LandOpen(ke)) || (ka != 0 && !lands.LandOpen(ka))) return No("Эта земля ещё скрыта облаками: туда сначала должен доплыть корабль с верфи", br);
            if (br.N > MAX) return No("Слишком длинный мост: максимум " + MAX + " клеток воды", br);
            if (Math.Abs(br.Hb - br.Ha) > 1) return No("Берега слишком разной высоты", br);
            if (land.NeighbourAt(e) || land.Bld[e] != 0) return No("На том берегу стоит постройка", br);
            return new BridgeCheck { Ok = true, Br = br };
        }

        // step U851: every bridge that can begin on this cell, one for each direction in which there is a shore near enough, the shortest first
        public List<BridgeCheck> From(int i, int j)
        {
            var a = new List<BridgeCheck>(); if (!land.Inb(i, j) || land.Heights[land.Idx(i, j)] < 2 || lands.Hidden(land.Idx(i, j))) return a;
            for (int d = 0; d < 4; d++)
            {
                int di = d == 0 ? 1 : d == 1 ? -1 : 0, dj = d == 2 ? 1 : d == 3 ? -1 : 0, n = MAX + 1; while (n > 1 && !land.Inb(i + di * n, j + dj * n)) n--; if (n < 2 || !land.Inb(i + di * n, j + dj * n) || land.Heights[land.Idx(i + di, j + dj)] >= 2) continue;
                var r = Check(i, j, i + di * n, j + dj * n); if (r.Ok) a.Add(r);      // step U853: the other shore may lie behind the clouds: the bridge is what opens the island there (Discovery)
            }
            a.Sort((p, q) => p.Br.N.CompareTo(q.Br.N)); return a;
        }
        // the cell on the other shore
        public int End(Bridge b) => land.Idx(b.Ai + b.Di * (b.N + 1), b.Aj + b.Dj * (b.N + 1));

        static BridgeCheck No(string why, Bridge br) => new BridgeCheck { Ok = false, Why = why, Br = br };

        public static int Cost(Bridge br) => br.N * COST;

        // the operation bar: «Дерево N» and «Мост соединит берега» or why not
        public string CostText(BridgeCheck op) => "Дерево " + Cost(op.Br);
        public bool Short(BridgeCheck op) => stock.Wood < Cost(op.Br);
        public static string Note(BridgeCheck op) => op.Ok ? "Мост соединит берега" : op.Why;

        // confirmOp 'bridge': pay, add, index; the caller then runs afterChange (Discovery)
        public bool Build(BridgeCheck op)
        {
            if (op == null || op.Br == null) return false;
            if (!op.Ok) { Toast?.Invoke(op.Why, true); return false; }
            int cost = Cost(op.Br);
            if (stock.Wood < cost) { Toast?.Invoke("Не хватает дерева: нужно " + cost + ", есть " + stock.Wood, true); return false; }
            stock.Wood -= cost;
            land.Bridges.Add(op.Br); land.IndexBridges();
            Toast?.Invoke("Мост построен", false);
            return true;
        }
    }

    // bridgeGeo(b): BoxGeometry parts merged, one colour per triangle, three.js winding
    public sealed class BridgeMesh
    {
        public readonly List<V3> Pos = new List<V3>();
        public readonly List<int> Col = new List<int>();
        public int Tris => Col.Count;

        public static BridgeMesh Build(IEnumerable<Bridge> list)
        {
            var m = new BridgeMesh();
            foreach (var b in list) m.Add(b);
            return m;
        }

        public void Add(Bridge b)
        {
            int L = b.N + 1; bool horiz = b.Di != 0; double ry = horiz ? 0 : Math.PI / 2;
            V3 P(double t)
            {
                double x = b.Ai + .5 + b.Di * t, z = b.Aj + .5 + b.Dj * t;
                double y = (b.Ha + (b.Hb - b.Ha) * TerraMath.Clamp((t - .5) / (L - 1), 0, 1)) * LandShape.STEP + .06;
                return new V3(x + TerraMath.Wdx(x, z), y, z + TerraMath.Wdz(x, z));
            }
            double Lerp(double a0, double a1, double u) => a0 + (a1 - a0) * u;
            double t0 = .3, t1 = L - .3;
            int m = Math.Max(2, (int)Math.Floor((t1 - t0) / .24 + .5));
            for (int k = 0; k <= m; k++)
            {
                var p = P(Lerp(t0, t1, (double)k / m));
                Box(.19, .06, .72, v => RotY(v, ry) + p, k % 2 != 0 ? 0xb48a5c : 0xa67c50);
            }
            int posts = Math.Max(2, (int)Math.Floor(L + .5) + 1);
            double bot = LandShape.ShoreLevel119(LandShape.DEEP_Y);
            for (int k = 0; k < posts; k++)
            {
                var p = P(Lerp(t0 + .05, t1 - .05, (double)k / (posts - 1)));
                foreach (int s in new[] { -1, 1 })
                {
                    double ox = horiz ? 0 : s * .36, oz = horiz ? s * .36 : 0, top = p.Y + .32;
                    var c = new V3(p.X + ox, (top + bot) / 2, p.Z + oz);
                    Box(.08, top - bot, .08, v => v + c, 0x7c5c3c);
                }
            }
            const int seg = 10;
            for (int k = 0; k < seg; k++)
            {
                V3 pa = P(Lerp(t0, t1, (double)k / seg)), pb = P(Lerp(t0, t1, (double)(k + 1) / seg));
                var d = pb - pa;
                double dl = Math.Sqrt(d.X * d.X + d.Y * d.Y + d.Z * d.Z), len = dl + .02;
                var dir = d * (1 / dl);
                foreach (int s in new[] { -1, 1 })
                {
                    double ox = horiz ? 0 : s * .36, oz = horiz ? s * .36 : 0;
                    var c = new V3((pa.X + pb.X) / 2 + ox, (pa.Y + pb.Y) / 2 + .3, (pa.Z + pb.Z) / 2 + oz);
                    Box(len, .05, .05, v => FromX(v, dir) + c, 0x8d6a45);
                }
            }
        }

        // BoxGeometry(w, h, d) under a transform, as DockMesh.Box
        void Box(double w, double h, double d, Func<V3, V3> to, int color)
        {
            double a = w / 2, b = h / 2, e = d / 2;
            void Face(V3 n, V3 u, V3 v)   // u × v = n
            {
                V3 p0 = n - u - v, p1 = n + u - v, p2 = n + u + v, p3 = n - u + v;
                Tri(to(p0), to(p1), to(p2), color); Tri(to(p0), to(p2), to(p3), color);
            }
            Face(new V3(a, 0, 0), new V3(0, 0, -e), new V3(0, b, 0));
            Face(new V3(-a, 0, 0), new V3(0, 0, e), new V3(0, b, 0));
            Face(new V3(0, b, 0), new V3(a, 0, 0), new V3(0, 0, -e));
            Face(new V3(0, -b, 0), new V3(a, 0, 0), new V3(0, 0, e));
            Face(new V3(0, 0, e), new V3(a, 0, 0), new V3(0, b, 0));
            Face(new V3(0, 0, -e), new V3(-a, 0, 0), new V3(0, b, 0));
        }

        void Tri(V3 a, V3 b, V3 c, int color) { Pos.Add(a); Pos.Add(b); Pos.Add(c); Col.Add(color); }

        static V3 RotY(V3 p, double a) { double c = Math.Cos(a), s = Math.Sin(a); return new V3(p.X * c + p.Z * s, p.Y, -p.X * s + p.Z * c); }

        // Quaternion.setFromUnitVectors((1, 0, 0), dir) applied to p
        static V3 FromX(V3 p, V3 dir)
        {
            double r = dir.X + 1;
            double qx, qy, qz, qw;
            if (r < 1e-6) { qx = 0; qy = 1; qz = 0; qw = 0; }   // the opposite way: half a turn (three.js: -from.y, from.x, 0)
            else { qx = 0; qy = -dir.Z; qz = dir.Y; qw = r; }
            double l = Math.Sqrt(qx * qx + qy * qy + qz * qz + qw * qw);
            qx /= l; qy /= l; qz /= l; qw /= l;
            // v' = v + w·t + q × t with t = 2 q × v
            double tx = 2 * (qy * p.Z - qz * p.Y), ty = 2 * (qz * p.X - qx * p.Z), tz = 2 * (qx * p.Y - qy * p.X);
            return new V3(p.X + qw * tx + (qy * tz - qz * ty), p.Y + qw * ty + (qz * tx - qx * tz), p.Z + qw * tz + (qx * ty - qy * tx));
        }
    }
}
