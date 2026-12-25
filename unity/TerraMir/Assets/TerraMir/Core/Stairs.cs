// Stairs (step U33), the prototype's stairCheck, the 'stair' branch of confirmOp, indexStairs and stairGeo: a stair
// joins two cells next to each other, both on land and 2 or 3 levels apart (residents step only one level without
// one); it costs 2 wood a level. The residents walk up and down it (stairSet in reach and canStep), and its two cells
// cannot be dug or built on (stairCell). The mesh is stairGeo's: steps from the lower cell up to the higher one, in
// prototype coordinates (z not mirrored), one colour per triangle.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    [Serializable]
    public sealed class Stair { public int A, B; }   // {a, b}: the lower cell and the higher one

    public sealed class StairCheck
    {
        public bool Ok; public string Why = ""; public int Lo = -1, Hi = -1, Cost;
        public bool HasCells => Lo >= 0;   // res.lo !== undefined
    }

    public sealed class Stairs
    {
        public const int COST = 2;   // STAIR_COST: wood a level
        public const string Hint = "Ведите от нижней клетки к соседней верхней. Лестница поднимает на уступ в 2 или 3 уровня, каждый уровень стоит 2 доски.";
        public const string HintTap = "Коснитесь светлой клетки у уступа. Уровень подъёма стоит 2 дерева.";      // step U851
        public const string DragHint = "Ведите палец от нижней клетки к соседней верхней";

        readonly LandShape land; readonly Lands lands; readonly Stock stock;
        public event Action<string, bool> Toast;
        public Func<List<int>, string> GateLast;   // gateLast70 from Construction (step U92): the inn's last gate stays free

        public Stairs(LandShape land, Lands lands, Stock stock) { this.land = land; this.lands = lands; this.stock = stock; }

        // stairCheck(a, b)
        public StairCheck Check(int ai, int aj, int bi, int bj)
        {
            if (!land.Inb(ai, aj) || !land.Inb(bi, bj)) return new StairCheck { Why = "Здесь край карты" };
            int lo = land.Idx(ai, aj), hi = land.Idx(bi, bj);
            if (land.Heights[lo] > land.Heights[hi]) { int t = lo; lo = hi; hi = t; }
            int d = land.Heights[hi] - land.Heights[lo];
            var r = new StairCheck { Lo = lo, Hi = hi, Cost = d * COST };
            if (lands.Hidden(lo) || lands.Hidden(hi)) r.Why = "Эта земля ещё скрыта облаками";
            else if (land.Heights[lo] < 2) r.Why = "Лестницу ставят на суше";
            else if (d <= 1) r.Why = "Здесь и так можно пройти";
            else if (d > 3) r.Why = "Слишком высоко для лестницы";
            else if (land.NeighbourAt(lo) || land.NeighbourAt(hi) || land.Bld[lo] != 0 || land.Bld[hi] != 0) r.Why = "Здесь стоит постройка";
            else if (GateLast != null && GateLast(new List<int> { lo, hi }).Length > 0) r.Why = GateLast(new List<int> { lo, hi });
            else if (land.Obj[lo] != 0 || land.Obj[hi] != 0) r.Why = "Сначала уберите то, что мешает";
            else if (land.StairJoins(lo, hi)) r.Why = "Лестница здесь уже есть";
            else r.Ok = true;
            return r;
        }

        // toolMove 'stair': the start's neighbour towards the finger, along the longer of the two directions; null
        // while the finger is still on the start
        public StairCheck Toward(int ai, int aj, int pi, int pj)
        {
            int dx = pi - ai, dz = pj - aj;
            if (dx == 0 && dz == 0) return null;
            bool hz = Math.Abs(dx) >= Math.Abs(dz);
            return Check(ai, aj, ai + (hz ? Math.Sign(dx) : 0), aj + (hz ? 0 : Math.Sign(dz)));
        }

        // step U851: every stair that can join this cell to a neighbour, the lowest first
        public List<StairCheck> From(int i, int j)
        {
            var a = new List<StairCheck>(); if (!land.Inb(i, j) || land.Heights[land.Idx(i, j)] < 2) return a;
            for (int d = 0; d < 4; d++) { int ni = i + (d == 0 ? 1 : d == 1 ? -1 : 0), nj = j + (d == 2 ? 1 : d == 3 ? -1 : 0); if (!land.Inb(ni, nj) || Math.Abs(land.Heights[land.Idx(ni, nj)] - land.Heights[land.Idx(i, j)]) < 2) continue; var r = Check(i, j, ni, nj); if (r.Ok) a.Add(r); }
            a.Sort((p, q) => p.Cost.CompareTo(q.Cost)); return a;
        }

        // the operation bar: «Дерево N» and «Жители смогут подняться» or why not
        public static string CostText(StairCheck op) => "Дерево " + op.Cost;
        public bool Short(StairCheck op) => stock.Wood < op.Cost;
        public static string Note(StairCheck op) => op.Ok ? "Жители смогут подняться" : op.Why;

        // confirmOp 'stair': pay, add, index; the caller then runs afterChange (Discovery)
        public bool Build(StairCheck op)
        {
            if (op == null || !op.HasCells) return false;
            if (!op.Ok) { Toast?.Invoke(op.Why, true); return false; }
            if (stock.Wood < op.Cost) { Toast?.Invoke("Не хватает дерева: нужно " + op.Cost + ", есть " + stock.Wood, true); return false; }
            stock.Wood -= op.Cost;
            land.Stairs.Add(new Stair { A = op.Lo, B = op.Hi }); land.IndexStairs();
            Toast?.Invoke("Лестница построена", false);
            return true;
        }
    }

    // stairGeo(a, b): BoxGeometry steps merged, one colour per triangle, three.js winding
    public sealed class StairMesh
    {
        public readonly List<V3> Pos = new List<V3>();
        public readonly List<int> Col = new List<int>();
        public int Tris => Col.Count;

        public static StairMesh Build(LandShape land, IEnumerable<Stair> list)
        {
            var m = new StairMesh();
            foreach (var t in list) m.Add(land, t.A, t.B);
            return m;
        }

        public void Add(LandShape land, int a, int b)
        {
            int w = land.W, ai = a % w, aj = a / w, bi = b % w, bj = b / w, di = bi - ai, dj = bj - aj;
            double y0 = LandShape.LevelY(land.Heights[a]), y1 = LandShape.LevelY(land.Heights[b]);
            int n = Math.Max(4, (int)Math.Floor((y1 - y0) / .15 + .5));
            double bx = ai + .5 + di * .5, bz = aj + .5 + dj * .5, run = .78;
            for (int k = 0; k < n; k++)
            {
                double t = -.52 + run * (k + .5) / n, x = bx + di * t, z = bz + dj * t, top = y0 + (y1 - y0) * (k + 1) / n, h = top - y0 + .3;
                var c = new V3(x + TerraMath.Wdx(x, z), top - h / 2, z + TerraMath.Wdz(x, z));
                Box(di != 0 ? run / n + .02 : .56, h, dj != 0 ? run / n + .02 : .56, c, k % 2 != 0 ? 0xd8c39a : 0xc9b287);
            }
        }

        // BoxGeometry(w, h, d) moved to c, as BridgeMesh.Box
        void Box(double w, double h, double d, V3 c, int color)
        {
            double a = w / 2, b = h / 2, e = d / 2;
            void Face(V3 n, V3 u, V3 v)   // u × v = n
            {
                V3 p0 = n - u - v, p1 = n + u - v, p2 = n + u + v, p3 = n - u + v;
                Tri(p0 + c, p1 + c, p2 + c, color); Tri(p0 + c, p2 + c, p3 + c, color);
            }
            Face(new V3(a, 0, 0), new V3(0, 0, -e), new V3(0, b, 0));
            Face(new V3(-a, 0, 0), new V3(0, 0, e), new V3(0, b, 0));
            Face(new V3(0, b, 0), new V3(a, 0, 0), new V3(0, 0, -e));
            Face(new V3(0, -b, 0), new V3(a, 0, 0), new V3(0, 0, e));
            Face(new V3(0, 0, e), new V3(a, 0, 0), new V3(0, b, 0));
            Face(new V3(0, 0, -e), new V3(-a, 0, 0), new V3(0, b, 0));
        }

        void Tri(V3 p, V3 q, V3 r, int color) { Pos.Add(p); Pos.Add(q); Pos.Add(r); Col.Add(color); }
    }
}
