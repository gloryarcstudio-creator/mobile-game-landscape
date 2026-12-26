// Changing the land, ported from the prototype (versions 59, 73, 74): the tools «Протянуть», «Поднять» and
// «Опустить», the 1×1 and 3×3 brush, the preview (the ground moves to the new levels before anything is paid),
// the stone cost (earthCost73), «↶ Назад» for up to 20 strokes, «Готово» and «Отмена».
// A touch is a transaction: SaveCheckpoint() when the finger goes down, Rollback() on a second finger or a
// cancelled touch, Finish() when the finger lifts (that is what «↶ Назад» undoes).
// Not here yet, because the things they protect are not in Unity yet: trees, bushes, boulders, decorations,
// buildings, bridges, stairs and fishing decks (earthReason), the residents' paths (reach, op.bad/lost/blocked).
// Step U29: lowering a cell opens a buried cache there (openCache: 6 planks, 8 stone or 10 food, by the cell), a
// path under water goes, and Dug tells the journal how many cells were dug (a coin of the first collection may
// turn up, see Journal.RollFind).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public enum EarthMode { Extend, Raise, Lower }

    public sealed class EarthOp
    {
        public readonly Dictionary<int, int> Cells = new Dictionary<int, int>(); // cell -> new level
        public int Labor, Stone;

        public EarthOp Clone()
        {
            var o = new EarthOp { Labor = Labor, Stone = Stone };
            foreach (var kv in Cells) o.Cells[kv.Key] = kv.Value;
            return o;
        }
    }

    public sealed class Earthworks
    {
        public const int UndoMax = 20;

        public readonly LandShape Land;
        public readonly Lands Lands;
        public readonly LandSurface Surface;
        public Stock Stock = new Stock();   // the village store, shared with the residents
        public int Stone { get => Stock.Stone; set => Stock.Stone = value; }   // 0 in a new game
        public bool DidEarth;           // set by the first confirmed change
        public Func<int,int,string> LayerLock;
        public Func<List<int>, string> GateLast;   // gateLast70 from Construction (step U92): the inn's last gate stays free
        public EarthMode Mode = EarthMode.Extend;
        public int Brush = 1;           // 1 or 3
        public int Version;             // goes up each time new levels are made real (part of the prototype's wv)
        public EarthOp Op { get; private set; }
        public event Action<string, bool> Toast;  // message, bad
        public event Action<int, string> Dug;     // confirmOp('earth'): cells lowered, the cache's gift or ""
        public Clods Clods;                       // the clods flying as the new ground settles (step U84)

        sealed class Thump { public int C; public double T; }
        readonly List<Thump> thumps = new List<Thump>();   // thumps: the cells still to settle after «Готово»
        public int ThumpsLeft => thumps.Count;

        readonly List<EarthOp> undo = new List<EarthOp>(); // earthUndo: the change before each stroke, newest last
        public int UndoCount => undo.Count;

        sealed class Stroke { public readonly HashSet<int> Visited = new HashSet<int>(); public int Src, Li, Lj, First = -1; }
        Stroke stroke;
        bool hasCheckpoint; EarthOp checkpoint;

        public Earthworks(LandShape land, Lands lands, LandSurface surface)
        {
            Land = land; Lands = lands; Surface = surface;
        }

        public bool StrokeActive => stroke != null;

        // const previewH=c=>(op&&op.type==='earth'&&op.cells.has(c))?op.cells.get(c):heights[c];
        public int PreviewH(int c) => Op != null && Op.Cells.TryGetValue(c, out int h) ? h : Land.Heights[c];

        // function earthCost73(a,b): stone for changing a cell from level a to b: free between -1, 0 and +1
        // (internal 1..3), except water to land
        public static int Cost73(int a, int b)
        {
            int cost = 0;
            for (int h = Math.Min(a, b); h < Math.Max(a, b); h++)
            {
                if (h < 1 || h >= 3) cost += 1 + (int)Math.Floor(Math.Max(0, Math.Max(1 - h, h - 3)) / 3.0);
                if (b > a && h == 1) cost++; // creating dry land always needs stone
            }
            return cost;
        }

        // const fmtL74 = h => { const v=h-2; return v>0?'+'+v:v<0?'−'+(-v):'0'; };
        public static string FmtL74(int h) { int v = h - 2; return v > 0 ? "+" + v : v < 0 ? "−" + (-v) : "0"; }

        public static string CellsWord(int n) =>
            n % 10 == 1 && n % 100 != 11 ? "клетка" : n % 10 >= 2 && n % 10 <= 4 && (n % 100 < 12 || n % 100 > 14) ? "клетки" : "клеток";

        // function earthReason(c,base,nh), the rules that apply to what Unity already has
        readonly List<int> asked = new List<int>();
        // forHouse: step U885, the ground under a building is made level on layers too that the earth tool gets only with a later chapter
        public string EarthReason(int c, int nh, bool forHouse = false)
        {
            int W = Land.W, H = Land.H, i = c % W, j = (c - i) / W;
            if (i == 0 || j == 0 || i == W - 1 || j == H - 1) return "Это край карты";
            if (Lands.Hidden(c)) return "Эта земля ещё скрыта облаками";
            if (VillageCell(c)) return "На этом месте стоит настил или дом";
            if (Land.NeighbourAt(c)) return "Здесь стоит дом соседнего поселения";
            if (Land.Protected[c] != 0) return "Это природный памятник. Меняйте землю вокруг его основания";
            if (Land.ArtRevision < 445 && Land.Rock[c] != 0) return "Скала защищена, её нельзя менять";
            if (Land.Bld[c] != 0) return "Здесь стоит постройка";
            if (Land.BridgeAt[c] != 0 || Land.BridgeEnd[c] != 0) return "Здесь стоит мост";   // step U32
            if (Land.StairCell[c] != 0) return "Здесь стоит лестница";   // step U33
            if (GateLast != null)   // step U92: gateLast70([c, ...op.cells.keys()])
            {
                var gc = asked; gc.Clear(); gc.Add(c);
                if (Op != null) gc.AddRange(Op.Cells.Keys);
                string gw = GateLast(gc);
                if (gw.Length > 0) return gw;
            }
            int o = Land.Obj[c];
            if (o == Flora.T_TREE) return "Сначала расчистите дерево: Стройка, затем Убрать";
            if (o == Flora.T_BOULDER) return "Сначала расчистите валун: Стройка, затем Убрать";
            if (o == Flora.T_BUSH || o == Flora.T_BUSH_EMPTY) return "Сначала расчистите куст: Стройка, затем Убрать";
            if (o >= 10) return "Сначала уберите украшение: Стройка, затем Убрать";
            if (o != 0) return "Старый сад трогать нельзя";
            if (Lands.BaseH[c] < 2 && !Lands.NearCoast(c)) return "Создавать острова можно в бирюзовой полосе: до 5 клеток от открытого природного берега";
            var reason=forHouse ? null : LayerLock?.Invoke(c,nh); if(!string.IsNullOrEmpty(reason)) return reason;
            if (nh > LandShape.MAXL) return "Достигнута вершина: уровень +12";
            if (nh < LandShape.MINL) return "Достигнуто дно: уровень −6";
            return "";
        }

        // villageCell(c): the fishing village on the cape and its three huts (the harbour itself is drawn later)
        static readonly double[,] fishingHuts = { { 26.15, 16.11 }, { 29.63, 15.15 }, { 30.38, 16.98 } };
        public bool VillageCell(int c)
        {
            if (Land.Bld[c] != 0) return false;
            double x = c % Land.W + .5, z = c / Land.W + .5;
            if (x > 25.4 && x < 31.0 && z > 16.6 && z < 18.95) return true;
            for (int k = 0; k < 3; k++) if (Math.Abs(fishingHuts[k, 0] - x) < .91 && Math.Abs(fishingHuts[k, 1] - z) < .93) return true;
            return false;
        }

        // toolDown in earth mode: the finger touched cell c
        public void BeginStroke(int c)
        {
            int src = PreviewH(c);
            if (Mode == EarthMode.Extend && src < 1) { Toast?.Invoke("Начните движение с суши или с мелководья", true); return; }
            stroke = new Stroke { Src = src, Li = c % Land.W, Lj = c / Land.W };
            if (Mode != EarthMode.Extend) stroke.First = c; else stroke.Visited.Add(c);
        }

        // toolMove: walk the grid line so fast swipes leave no gaps. moved is how far the finger went, in pixels.
        public void MoveStroke(int i, int j, double moved)
        {
            if (stroke == null) return;
            if (stroke.First >= 0) { if (moved < 6) return; PaintCell(stroke.First); stroke.First = -1; }
            int li = stroke.Li, lj = stroke.Lj, n = Math.Max(Math.Abs(i - li), Math.Abs(j - lj));
            for (int k = 1; k <= n; k++)
            {
                int ci = JsRound(TerraMath.Lerp(li, i, (double)k / n)), cj = JsRound(TerraMath.Lerp(lj, j, (double)k / n));
                if (Land.Inb(ci, cj)) PaintCell(Land.Idx(ci, cj));
            }
            stroke.Li = i; stroke.Lj = j;
        }

        static int JsRound(double v) => (int)Math.Floor(v + .5); // Math.round in JavaScript

        // The finger lifted normally: a tap still changes the touched cell, then the stroke goes to «↶ Назад».
        public void EndStroke()
        {
            if (stroke != null && stroke.First >= 0) { PaintCell(stroke.First); stroke.First = -1; }
            stroke = null;
            Finish();
        }

        // function paintCell(c)
        public void PaintCell(int c)
        {
            int i = c % Land.W, j = (c - i) / Land.W, r = Brush == 3 ? 1 : 0;
            ApplyCell(c, false);
            for (int dz = -r; dz <= r; dz++)
                for (int dx = -r; dx <= r; dx++)
                    if ((dx != 0 || dz != 0) && Land.Inb(i + dx, j + dz)) ApplyCell(Land.Idx(i + dx, j + dz), true);
        }

        // function applyCell(c,quiet)
        void ApplyCell(int c, bool quiet)
        {
            if (stroke == null || !stroke.Visited.Add(c)) return;
            int bas = Land.Heights[c], cur = PreviewH(c);
            int nh = Mode == EarthMode.Extend ? stroke.Src : (Mode == EarthMode.Raise ? cur + 1 : cur - 1);
            if (Mode == EarthMode.Extend && nh == cur) return;
            string why = EarthReason(c, nh);
            if (why.Length > 0) { Surface.Flash[c] = 1; Surface.Activate(c); if (!quiet) Toast?.Invoke(why, true); return; }
            if (Op == null) Op = new EarthOp();
            if (nh == bas) Op.Cells.Remove(c); else Op.Cells[c] = nh;
            Land.SetTarget(c, nh); Surface.Activate(c);
            Recompute();
        }

        // function recomputeEarth()
        public void Recompute()
        {
            if (Op == null) return;
            if (Op.Cells.Count == 0) { ClearSel(); Op = null; return; }
            int labor = 0, st = 0;
            foreach (var kv in Op.Cells) { int b = Land.Heights[kv.Key]; labor += Math.Abs(kv.Value - b); st += Cost73(b, kv.Value); }
            if (!DidEarth && Op.Cells.Count <= 4)
            {
                bool shore = true; // the very first change may turn up to 4 shallow cells into land for free
                foreach (var kv in Op.Cells) if (Land.Heights[kv.Key] != 1 || kv.Value != 2) { shore = false; break; }
                if (shore) st = 0;
            }
            Array.Clear(Surface.SelOK, 0, Surface.SelOK.Length); Array.Clear(Surface.SelBad, 0, Surface.SelBad.Length);
            foreach (var kv in Op.Cells) { Surface.SelOK[kv.Key] = 1; Surface.Activate(kv.Key); }
            Op.Labor = labor; Op.Stone = st;
        }

        void ClearSel()
        {
            for (int c = 0; c < Land.N; c++)
                if (Surface.SelOK[c] != 0 || Surface.SelBad[c] != 0) { Surface.SelOK[c] = 0; Surface.SelBad[c] = 0; Surface.Activate(c); }
        }

        // nextStep122 in the first chapter: cancelOp, the extend tool with the small brush, and one stroke from a
        // level 2 shore that changes only cell c, so it can be undone with «↶ Назад» like any other stroke
        public void Demo(int c)
        {
            Cancel();
            Mode = EarthMode.Extend; Brush = 1;
            SaveCheckpoint();
            stroke = new Stroke { Src = 2 };
            ApplyCell(c, false);
            stroke = null;
            Finish();
        }

        // function saveEarthStroke(): remember the change before this touch
        public void SaveCheckpoint() { hasCheckpoint = true; checkpoint = Op?.Clone(); }

        // function rollbackEarthStroke(): a second finger or a cancelled touch undoes the stroke in progress
        public void Rollback()
        {
            if (!hasCheckpoint) return;
            var previous = checkpoint;
            var cells = new HashSet<int>();
            if (Op != null) cells.UnionWith(Op.Cells.Keys);
            if (previous != null) cells.UnionWith(previous.Cells.Keys);
            ClearSel(); Op = previous;
            foreach (int c in cells)
            {
                Land.SetTarget(c, previous != null && previous.Cells.TryGetValue(c, out int h) ? h : Land.Heights[c]);
                Surface.Activate(c);
            }
            hasCheckpoint = false; checkpoint = null; stroke = null;
            if (Op != null) Recompute();
        }

        // function finishEarthStroke(): a stroke that changed something can be undone with «↶ Назад»
        public void Finish()
        {
            if (!hasCheckpoint) return;
            EarthOp before = checkpoint, after = Op;
            int na = before != null ? before.Cells.Count : 0, nb = after != null ? after.Cells.Count : 0;
            bool changed = na != nb;
            if (!changed && before != null)
                foreach (var kv in before.Cells)
                    if (after == null || !after.Cells.TryGetValue(kv.Key, out int h) || h != kv.Value) { changed = true; break; }
            if (changed) { undo.Add(before); if (undo.Count > UndoMax) undo.RemoveAt(0); }
            hasCheckpoint = false; checkpoint = null;
        }

        // function undoEarthStroke()
        public bool Undo()
        {
            if (undo.Count == 0) return false;
            hasCheckpoint = true; checkpoint = undo[undo.Count - 1]; undo.RemoveAt(undo.Count - 1);
            Rollback();
            Toast?.Invoke("Последний мазок отменён", false);
            return true;
        }

        public bool Short => Op != null && Op.Stone > Stone;

        // «Готово» (confirmOp for earth): pay the stone and make the new levels real
        public bool Confirm()
        {
            if (Op == null) return false;
            if (Op.Stone > Stone) { Toast?.Invoke("Не хватает камня: нужно " + Op.Stone + ", есть " + Stone + ". Расчистите валуны", true); return false; }
            foreach (var cell in Op.Cells)
            {
                string reason = EarthReason(cell.Key, cell.Value);
                if (reason.Length > 0) { Toast?.Invoke(reason, true); return false; }
            }
            undo.Clear(); Stone -= Op.Stone; Shape(Op.Cells, out string loot, out int dug);
            ClearSel(); Op = null; DidEarth = true; stroke = null; hasCheckpoint = false; checkpoint = null; Version++;
            Dug?.Invoke(dug, loot);
            return true;
        }

        // step U885: the ground under a building made level at once; false when some cell must stay as it is or the stone is short
        public bool Even(Dictionary<int, int> cells)
        {
            if (Op != null) return false; int stone = 0; foreach (var kv in cells) { string why = EarthReason(kv.Key, kv.Value, true); if (why.Length > 0) { Toast?.Invoke(why, true); return false; } stone += Cost73(Land.Heights[kv.Key], kv.Value); }
            if (stone > Stone) return false; Stone -= stone; Shape(cells, out string loot, out int dug); Version++; Dug?.Invoke(dug, loot); return true;
        }

        void Shape(Dictionary<int, int> cells, out string loot, out int dug)
        {
            loot = ""; dug = 0; int k = 0;
            foreach (var kv in cells)
            {
                int c = kv.Key, nh = kv.Value;
                if (nh < Land.Heights[c]) { string q = OpenCache(c); if (q.Length > 0) loot = q; dug++; }
                Land.Heights[c] = nh; if (nh < 2) Land.Path[c] = 0;
                Land.SetTarget(c, nh); Surface.Activate(c);
                thumps.Add(new Thump { C = c, T = (k++) * .035 });
            }
            if (loot.Length > 0) Toast?.Invoke("Под землёй нашёлся старый тайник: " + loot, false);
        }

        // the thumps in the prototype's frame: one cell after another (.035 s apart) the new ground drops .11 and springs
        // back, the clods flying up from it
        public void UpdateThumps(double dt)
        {
            for (int k = thumps.Count - 1; k >= 0; k--)
            {
                var h = thumps[k];
                if ((h.T -= dt) > 0) continue;
                Land.CurY[h.C] -= .11f; Land.SetTarget(h.C, Land.Heights[h.C]); Surface.Activate(h.C);
                Clods?.Spawn(Land, h.C);
                thumps.RemoveAt(k);
            }
        }

        // openCache(c): a buried cache is found by digging there or by building on top of it; "" when there is none
        public string OpenCache(int c)
        {
            if (Land.Secret[c] == 0) return "";
            Land.Secret[c] = 0; Surface?.Activate(c);
            int pick = (int)Math.Floor(TerraMath.Hash(c, 7) * 3);
            if (pick == 0) { Stock.Planks += 6; return "6 досок"; }
            if (pick == 1) { Stock.Stone += 8; return "8 камня"; }
            Stock.Food += 10; return "10 еды";
        }

        // «Отмена» (cancelOp): the ground goes back, nothing is paid
        public void Cancel()
        {
            undo.Clear();
            if (Op != null)
            {
                foreach (var kv in Op.Cells) { Land.SetTarget(kv.Key, Land.Heights[kv.Key]); Surface.Activate(kv.Key); }
                ClearSel();
            }
            Op = null; stroke = null; hasCheckpoint = false; checkpoint = null;
        }

        // The confirm bar: «Камень: N / есть» or «Бесплатно», and what changes
        public string CostText => Op == null ? "" : Op.Stone > 0 ? "Камень: " + Op.Stone + " / " + Stone : "Бесплатно";

        public string NoteText
        {
            get
            {
                if (Op == null) return "";
                int lo = 99, hi = -99, n = Op.Cells.Count;
                foreach (var kv in Op.Cells) { if (kv.Value < lo) lo = kv.Value; if (kv.Value > hi) hi = kv.Value; }
                if (n == 1) foreach (var kv in Op.Cells) return "Слой " + FmtL74(Land.Heights[kv.Key]) + " → " + FmtL74(kv.Value);
                return n + " " + CellsWord(n) + " · уровень " + (lo == hi ? FmtL74(lo) : FmtL74(lo) + "…" + FmtL74(hi));
            }
        }

        public string Hint =>
            Op != null ? "" :
            Mode == EarthMode.Extend ? "Зажмите край слоя и потяните в сторону. Отпустите, чтобы увидеть результат." :
            Mode == EarthMode.Raise ? "Коснитесь земли, чтобы поднять её на один слой." : "Коснитесь земли, чтобы снять один слой.";

        public string ToggleBrush()
        {
            Brush = Brush == 1 ? 3 : 1;
            return Brush == 3 ? "Широкая кисть: меняется полоса 3×3 клетки" : "Точная кисть: одна клетка";
        }
    }
}
