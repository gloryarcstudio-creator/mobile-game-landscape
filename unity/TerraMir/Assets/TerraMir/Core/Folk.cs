// The residents (step U9): a port of the prototype's spawnFolk, hallSpot, canStep, wander, go, arrive, rescue
// and the walking part of updateFolk. A new game has five residents without work; they stroll around the
// hall one cell at a time, as in the prototype.
// Step U10 adds clearing: the player marks trees, bushes and boulders (clearAt), free residents walk there by
// the cheapest route (bfsPath), work 2.2 s, carry wood, food or stone to the hall and put it in the store.
// Building, gathering for workplaces, resting and the many pastimes come in later steps.
using System;
using System.Collections.Generic;
using static TerraMir.Core.TerraMath;

namespace TerraMir.Core
{
    public sealed class Folk
    {
        public static readonly int[] Cols = { 0xd9694f, 0x4f86c6, 0xe0b24a, 0x7a5ea8, 0x4fa58c, 0xd98fb3, 0x6c8f3f, 0xc7773a };   // FOLK_COLS
        static readonly int[] DX = { 1, -1, 0, 0 }, DZ = { 0, 0, 1, -1 };                                                     // DIRS

        public sealed class Person
        {
            public double X, Z;          // position in cells
            public double OX, OZ;        // own small offset inside a cell, so people do not stand on one spot
            public double Rot;           // facing: atan2(dx, dz), three.js rotation.y
            public double Wait, Ph;
            public double Y;             // ground height + hop, set by Update
            public string State = "idle";
            public List<int> Path;
            public int Pi, Stuck;
            public bool SegOK;
            public int Col;              // body colour, 0xRRGGBB
            public string Next = "idle"; // what to do on arrival: idle, work, deposit
            public string JobKind;       // f.job.kind ("clear" or "build"), null without a job
            public int JobC = -1;        // f.job.c: the cell worked on
            public Building JobB;        // f.job.b: the building site for "build"
            public double Wt;            // work time left
            public string CarryR;        // f.carry.r: wood, stone or food; null when empty-handed
            public int CarryN;
        }

        // a tree, bush or boulder that was just removed and shrinks away (dying, t += dt * 5)
        public sealed class Dying { public int C, Type; public double T; }

        public const int GAIN_TREE = 2, GAIN_ROCK = 3, GAIN_BUSH = 2, MaxMarks = 60;
        public const double WORK_CLEAR = 2.2;
        public static readonly Dictionary<string, int> PackCol = new Dictionary<string, int>
            { { "wood", 0xa9825a }, { "stone", 0xa9aeab }, { "food", 0xd9455a }, { "planks", 0xe6ca93 } };   // PACK_COL

        public readonly List<Person> People = new List<Person>();
        public readonly byte[] Mark;                            // 1 on cells the player marked for clearing
        public readonly HashSet<int> Reserved = new HashSet<int>();
        public readonly List<Dying> DyingList = new List<Dying>();
        public readonly Stock Stock;
        public Construction Sites;                              // building sites to work on (step U11)
        public event Action<string, bool> Toast;
        public event Action<Person, string, int> Gained;       // a resident put n of r into the store (floatText)
        readonly LandShape land;
        readonly Lands lands;
        readonly Random rnd;
        public int HallI, HallJ;         // buildings[0], the hall

        public Folk(LandShape land, Lands lands, int hallI, int hallJ, int seed, Stock stock = null)
        {
            this.land = land; this.lands = lands; HallI = hallI; HallJ = hallJ; rnd = new Random(seed);
            Mark = new byte[land.N]; Stock = stock ?? new Stock();
        }

        double R() => rnd.NextDouble();

        public bool Walkable(int c) => land.Heights[c] >= 2;   // walkable(c,realH); bridges come later
        public bool CanStep(int a, int b) => Walkable(b) && land.Bld[b] == 0 && !lands.Hidden(b) && Math.Abs(land.Heights[b] - land.Heights[a]) <= 1.01;
        public int CellOf(Person f) => land.Idx(Math.Min(Math.Max((int)Math.Floor(f.X), 0), land.W - 1), Math.Min(Math.Max((int)Math.Floor(f.Z), 0), land.H - 1));

        // hallSpot(k): the k-th free land cell in the ring around the hall
        public void HallSpot(int k, out double x, out double z)
        {
            var spots = new List<int>();
            for (int j = HallJ - 1; j <= HallJ + 2; j++)
                for (int i = HallI - 1; i <= HallI + 2; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    if (i >= HallI && i <= HallI + 1 && j >= HallJ && j <= HallJ + 1) continue;
                    int c = land.Idx(i, j);
                    if (Walkable(c) && land.Bld[c] == 0) spots.Add(c);
                }
            if (spots.Count == 0) { x = HallI + 1; z = HallJ + 2.6; return; }
            int s = spots[k % spots.Count];
            x = s % land.W + .5; z = s / land.W + .5;
        }

        public void Spawn(int n)
        {
            People.Clear();
            for (int k = 0; k < n; k++) { HallSpot(k * 3 + 5, out double x, out double z); Add(x, z); }
        }

        Person Add(double x, double z)
        {
            var f = new Person { X = x, Z = z, OX = (R() - .5) * .36, OZ = (R() - .5) * .36, Wait = R() * 1.5, Ph = R() * 6, Col = Cols[People.Count % Cols.Length] };
            People.Add(f);
            return f;
        }

        void Go(Person f, List<int> path, string next = "idle") { f.Path = path; f.Pi = 0; f.SegOK = false; f.Next = next; f.State = "walk"; if (path.Count == 0) Arrive(f); }

        void Arrive(Person f)
        {
            if (f.Next == "work")
            {
                f.State = "work"; f.Wt = WORK_CLEAR;   // a building site ignores wt: it is done when its progress is
                if (f.JobC >= 0) { int tc = f.JobC; f.Rot = Math.Atan2(tc % land.W + .5 - f.X, tc / land.W + .5 - f.Z); }
            }
            else if (f.Next == "deposit") { Deposit(f); f.State = "idle"; f.Wait = .25; }
            else f.State = "idle";
        }

        // abortJob(f)
        void Abort(Person f)
        {
            if (f.JobC >= 0) Reserved.Remove(f.JobC);
            if (f.JobKind == "build" && f.JobB != null) f.JobB.Nb = Math.Max(0, f.JobB.Nb - 1);
            f.JobKind = null; f.JobC = -1; f.JobB = null; f.Path = null; f.State = "idle"; f.Wait = .4;
        }

        // wakeFolk(): idle residents without a workplace look for work right away
        public void Wake() { foreach (var f in People) if (f.State == "idle") f.Wait = Math.Min(f.Wait, .15); }

        // ---------- clearing ----------

        public int FreeFolk() => People.Count;   // freeFolk(): residents without a workplace; workplaces come later
        public const int STORE_BASE = 40;
        readonly HashSet<string> fullSaid = new HashSet<string>();
        static readonly Dictionary<string, string> ResName = new Dictionary<string, string> { { "wood", "дерево" }, { "stone", "камень" }, { "food", "еда" }, { "planks", "доски" } };
        public int MarkCount() { int n = 0; for (int c = 0; c < Mark.Length; c++) n += Mark[c]; return n; }

        // clearAt, once the object nearest to the finger is known: mark it, or take the mark away
        public void ToggleMark(int c)
        {
            int k = land.Obj[c];
            if (k == Flora.T_ORCHARD || k == Flora.T_ARCH || k == Flora.T_FRUIT) { Toast?.Invoke("Старый сад лучше сохранить", false); return; }
            if (k == 0) { Toast?.Invoke("Здесь нечего убирать", false); return; }
            if (Mark[c] != 0) { Mark[c] = 0; Toast?.Invoke("Отметка снята", false); return; }
            if (MarkCount() >= MaxMarks) { Toast?.Invoke("Слишком много отметок: дайте жителям закончить", true); return; }
            Mark[c] = 1;
            if (FreeFolk() == 0) Toast?.Invoke("Свободных жителей нет: снимите работника со здания", true);
            Wake();
        }

        // inRing(c, hall) and nearStorage(c): the free cells right around the hall
        public bool NearStorage(int c)
        {
            int i = c % land.W, j = c / land.W;
            return i >= HallI - 1 && i <= HallI + 2 && j >= HallJ - 1 && j <= HallJ + 2 && land.Bld[c] == 0;
        }

        // bfsPath(s, goal): the cheapest route (a step costs 5, on a path 3), with the prototype's own heap so
        // ties break the same way; null when there is none, empty when s itself is a goal
        int[] parA; double[] distA;
        readonly List<double> heapD = new List<double>(); readonly List<int> heapC = new List<int>();

        void HPush(double d, int c)
        {
            heapD.Add(d); heapC.Add(c);
            int i = heapD.Count - 1;
            while (i > 0) { int q = (i - 1) >> 1; if (heapD[q] <= heapD[i]) break; Swap(q, i); i = q; }
        }

        void HPop(out double d, out int c)
        {
            d = heapD[0]; c = heapC[0];
            int last = heapD.Count - 1;
            double ld = heapD[last]; int lc = heapC[last];
            heapD.RemoveAt(last); heapC.RemoveAt(last);
            if (heapD.Count > 0)
            {
                heapD[0] = ld; heapC[0] = lc;
                int i = 0;
                for (;;)
                {
                    int l = 2 * i + 1, r = l + 1, m = i;
                    if (l < heapD.Count && heapD[l] < heapD[m]) m = l;
                    if (r < heapD.Count && heapD[r] < heapD[m]) m = r;
                    if (m == i) break;
                    Swap(m, i); i = m;
                }
            }
        }

        void Swap(int a, int b) { double td = heapD[a]; heapD[a] = heapD[b]; heapD[b] = td; int tc = heapC[a]; heapC[a] = heapC[b]; heapC[b] = tc; }

        public List<int> BfsPath(int s, Func<int, bool> goal)
        {
            int n = land.N;
            if (parA == null || parA.Length != n) { parA = new int[n]; distA = new double[n]; }
            for (int c = 0; c < n; c++) { parA[c] = -2; distA[c] = 1e9; }
            heapD.Clear(); heapC.Clear();
            parA[s] = -1; distA[s] = 0; HPush(0, s);
            int g = -1;
            while (heapD.Count > 0)
            {
                HPop(out double d, out int c);
                if (d > distA[c]) continue;
                if (goal(c)) { g = c; break; }
                int i = c % land.W, j = c / land.W;
                for (int q = 0; q < 4; q++)
                {
                    int ni = i + DX[q], nj = j + DZ[q];
                    if (!land.Inb(ni, nj)) continue;
                    int nc = land.Idx(ni, nj);
                    if (!CanStep(c, nc)) continue;
                    double nd = d + (land.Path[nc] != 0 ? 3 : 5);
                    if (nd < distA[nc]) { distA[nc] = nd; parA[nc] = c; HPush(nd, nc); }
                }
            }
            if (g < 0) return null;
            var p = new List<int>();
            for (int c = g; c != s; c = parA[c]) p.Add(c);
            p.Reverse();
            return p;
        }

        // takeTarget(f,p,kind,stand): reserve the goal cell and stop next to it
        void TakeTarget(Person f, List<int> p, string kind)
        {
            int c = CellOf(f), t = p.Count > 0 ? p[p.Count - 1] : c;
            Reserved.Add(t);
            if (p.Count > 0) p.RemoveAt(p.Count - 1);
            f.JobKind = kind; f.JobC = t;
            Go(f, p, "work");
        }

        // assignWork(f) for residents without a workplace: bring home what they carry, else clear a mark
        public bool AssignWork(Person f)
        {
            int c = CellOf(f);
            if (f.CarryR != null)
            {
                var p = BfsPath(c, NearStorage);
                if (p != null) Go(f, p, "deposit"); else { Deposit(f); f.Wait = .3; }
                return true;
            }
            if (Sites != null)   // building sites first, at most two builders each
                foreach (var b in Sites.List)
                {
                    if (b.Done || b.Nb >= 2) continue;
                    var p = BfsPath(c, x => Sites.InRing(x, b));
                    if (p != null) { b.Nb++; f.JobKind = "build"; f.JobB = b; f.JobC = -1; Go(f, p, "work"); return true; }
                }
            var m = BfsPath(c, x => Mark[x] == 1 && !Reserved.Contains(x));
            if (m != null) { TakeTarget(f, m, "clear"); return true; }
            return false;
        }

        // removeObj(c)
        int RemoveObj(int c)
        {
            int k = land.Obj[c];
            land.Obj[c] = 0; Mark[c] = 0; land.ObjVersion++;
            DyingList.Add(new Dying { C = c, Type = k, T = 0 });
            return k;
        }

        // finishGather(f) for clearing
        void FinishGather(Person f)
        {
            int c = f.JobC, k = c >= 0 ? land.Obj[c] : 0;
            if (c >= 0) Reserved.Remove(c);
            string kind = f.JobKind;
            f.JobKind = null; f.JobC = -1; f.State = "idle"; f.Wait = 0;
            if (kind != "clear" || c < 0 || Mark[c] == 0 || k == 0) return;
            RemoveObj(c);
            if (k == Flora.T_TREE) { f.CarryR = "wood"; f.CarryN = GAIN_TREE; }
            else if (k == Flora.T_BOULDER) { f.CarryR = "stone"; f.CarryN = GAIN_ROCK; }
            else { f.CarryR = "food"; f.CarryN = k == Flora.T_BUSH ? GAIN_BUSH : 1; }
        }

        // deposit(f)
        void Deposit(Person f)
        {
            if (f.CarryR == null) return;
            Stock.Add(f.CarryR, f.CarryN);
            Gained?.Invoke(f, f.CarryR, f.CarryN);
            if (Stock.Get(f.CarryR) >= STORE_BASE && fullSaid.Add(f.CarryR))
                Toast?.Invoke("Склад полон: " + ResName[f.CarryR] + ". Добытчики отдыхают. Постройте или улучшите склад", false);
            f.CarryR = null; f.CarryN = 0;
        }

        public void Rescue(Person f)
        {
            Abort(f);
            HallSpot((int)Math.Floor(R() * 12), out f.X, out f.Z);
            f.Stuck = 0;
        }

        // wander(f): one step to a random neighbouring cell that can be walked to, then a pause
        public void Wander(Person f)
        {
            int c = CellOf(f), i = c % land.W, j = c / land.W;
            var opts = new List<int>(4);
            for (int d = 0; d < 4; d++)
            {
                int ni = i + DX[d], nj = j + DZ[d];
                if (land.Inb(ni, nj) && CanStep(c, land.Idx(ni, nj))) opts.Add(land.Idx(ni, nj));
            }
            if (opts.Count == 0) { if (++f.Stuck > 3) Rescue(f); f.Wait = 1; return; }
            f.Stuck = 0; f.Wait = .5 + R() * 2.6;
            Go(f, new List<int> { opts[(int)Math.Floor(R() * opts.Count)] });
        }

        // updateFolk(dt,t), the parts a new game uses
        public void Update(double dt, double t)
        {
            for (int k = DyingList.Count - 1; k >= 0; k--) { DyingList[k].T += dt * 5; if (DyingList[k].T >= 1) { DyingList.RemoveAt(k); land.ObjVersion++; } }
            foreach (var f in People)
            {
                int c = CellOf(f);
                if (!Walkable(c) && land.Bld[c] == 0) { Rescue(f); c = CellOf(f); }
                if (f.State == "idle") { if ((f.Wait -= dt) <= 0 && !AssignWork(f)) Wander(f); }
                else if (f.State == "walk")
                {
                    int tc = f.Path[f.Pi];
                    if (c != tc && !f.SegOK) { if (!CanStep(c, tc)) { Abort(f); continue; } f.SegOK = true; }
                    double tx = tc % land.W + .5 + f.OX, tz = tc / land.W + .5 + f.OZ, dx = tx - f.X, dz = tz - f.Z, d = Math.Sqrt(dx * dx + dz * dz);
                    double sp = (f.CarryR != null ? 2.0 : 2.6) * (land.Path[c] != 0 ? 1.5 : 1) * dt;
                    if (d <= sp) { f.X = tx; f.Z = tz; f.SegOK = false; if (++f.Pi >= f.Path.Count) Arrive(f); }
                    else { f.X += dx / d * sp; f.Z += dz / d * sp; f.Rot = Math.Atan2(dx, dz); }
                }
                else if (f.State == "work")
                {
                    if (f.JobKind == "build")
                    {
                        var b = f.JobB;
                        if (b == null || b.Done || Sites.AddWork(b, dt)) { f.JobKind = null; f.JobB = null; f.State = "idle"; f.Wait = .2; }
                    }
                    else if ((f.Wt -= dt) <= 0) FinishGather(f);
                }
                double hop = f.State == "walk" ? Math.Abs(Math.Sin(t * 11 + f.Ph)) * .035 : f.State == "work" ? Math.Abs(Math.Sin(t * 9 + f.Ph)) * .06 : 0;
                f.Y = land.StandY(f.X, f.Z) + hop;
            }
        }

        // where the figure stands on the drawn ground (the ground mesh is warped like this)
        public static void Drawn(Person f, out double x, out double y, out double z)
        {
            x = f.X + Wdx(f.X, f.Z); y = f.Y; z = f.Z + Wdz(f.X, f.Z);
        }
    }
}
