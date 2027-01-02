// The decorations (step U42): the prototype's DECOR (exported into Resources/TerraMir/decor.json with DECOR_GROUPS and
// NEW_DEC), decorAt's rules for where one may stand, what it costs (lack, pay), clearAt's taking one away (wood and stone
// come back, planks do not), the catalogue's list (openCatalog: before the first delivery from the fishers only the
// one-resource ones without planks, and stone ones once stone is known), and where each one stands and faces (placeDecor,
// decRot, waterRot, lowShore), and moving one for free with the «Переставить» tool (step U43: dragStart, dragMove,
// dragEnd, decorWhy). The rare ones come with the trade ship (step U91): bought ones wait in the store (rareN) until
// they are placed, and one taken away goes back there.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    [Serializable] public sealed class DecorKind { public string k, name, desc; public int wood, planks, stone, t; public bool rare; }
    [Serializable] public sealed class DecorGroup { public string name; public string[] keys; }
    [Serializable] public sealed class DecorSet { public int version; public DecorKind[] kinds; public DecorGroup[] groups; public string[] fresh; }

    public sealed class Decor
    {
        public const string SHORE_WHY = "Мостки, лодку, водяное колесо и тарзанку ставят на низком берегу у самой воды";
        public const string HINT_TAIL = ". Нажмите на свободную клетку. Переставить можно бесплатно, а если убрать, ресурсы вернутся.";
        public const string HINT_RARE = "Нажмите на свободную клетку. Переставить можно бесплатно, а если убрать, вернётся в запас.";      // step U865: it has no price
        // step U43: the move tool's hint (HINTS.move), its tap without a drag, and the tip after the first decoration
        public const string MOVE_HINT = "Нажмите на украшение и ведите палец на новое место. Переставлять можно сколько угодно, это бесплатно.";
        public const string MOVE_TAP = "Нажмите на украшение и ведите палец на новое место";
        public const string MOVE_NONE = "Украшений пока нет: выберите их в списке «Украшения»";
        public const string MOVE_TIP = "Украшение можно бесплатно переставить: инструмент «Переставить»";
        public const string MOVE_BACK = ". Украшение вернулось на место";

        public readonly DecorSet Set;
        public readonly Dictionary<string, DecorKind> Kinds = new Dictionary<string, DecorKind>();
        public readonly Dictionary<string, int> RareN = new Dictionary<string, int>();   // rareN: rare decorations bought from the ship and not placed yet
        public int Rare(string k) => RareN.TryGetValue(k, out int n) ? n : 0;
        public const string RARE_BACK = "Убрано в запас: поставить снова можно из списка «Здания»", RARE_KEPT = "Убрано в запас: поставить снова можно в «Украшениях»";
        public readonly Dictionary<int, DecorKind> ByT = new Dictionary<int, DecorKind>();   // DECOR_BY_T
        readonly LandShape land; readonly Lands lands; readonly Construction sites; public LandShape Land => land;
        Stock Stock => sites.Stock;
        public event Action<string, bool> Toast;
        // dragD (step U43): the decoration being moved (its cell, -1 when none, and its type), the cell under the finger
        // and why it may not stand there ("" when it may)
        public int Lifted = -1, LiftedT, Over = -1;
        public Action<int> Unseat;   // unseat(c): whoever sits at it gets up (step U48)
        public string OverWhy = "";

        public Decor(DecorSet set, LandShape land, Lands lands, Construction sites)
        {
            Set = set; this.land = land; this.lands = lands; this.sites = sites;
            foreach (var d in set.kinds) { Kinds[d.k] = d; ByT[d.t] = d; }
            if (land.ArtRevision >= 455) { Statues.Join(this); Souvenirs.Join(this); Trophies.Join(this); SummerWords.Join(this); }   // steps U865, U896, U910
        }

        // the four that stand on the low shore and face the water: jetty, boat, water wheel, rope swing
        public static bool Shore(int t) => t == 32 || t == 33 || t == 86 || t == 89;

        // lowShore(c): a level-2 cell with no bridge, next to open water that is not under the clouds
        public bool LowShore(int c)
        {
            if (c < 0 || land.Heights[c] != 2 || land.BridgeAt[c] != 0) return false;
            int i = c % land.W, j = c / land.W;
            for (int q = 0; q < 4; q++)
            {
                int x = i + DI[q], y = j + DJ[q];
                if (land.Inb(x, y) && sites.WaterAt(land.Idx(x, y)) && !lands.Hidden(land.Idx(x, y))) return true;
            }
            return false;
        }
        static readonly int[] DI = { 1, -1, 0, 0 }, DJ = { 0, 0, 1, -1 };

        // waterRot(c): toward the first water below, right, above or left of it; otherwise as decRot turns the rest
        public double WaterRot(int c)
        {
            int i = c % land.W, j = c / land.W;
            int[] di = { 0, 1, 0, -1 }, dj = { 1, 0, -1, 0 };
            double[] a = { 0, Math.PI / 2, Math.PI, -Math.PI / 2 };
            for (int q = 0; q < 4; q++)
            {
                int x = i + di[q], y = j + dj[q];
                if (land.Inb(x, y) && sites.WaterAt(land.Idx(x, y))) return a[q];
            }
            return QuarterTurns(i, j) * Math.PI / 2;
        }

        // Math.round(hash(i + 5, j + 9) * 4): JS rounds halves up, C#'s Math.Round would round them to even
        public static double QuarterTurns(int i, int j) => Math.Floor(TerraMath.Hash(i + 5, j + 9) * 4 + .5);

        // Step U1176: which way a decoration stands that nobody has turned. The page leaves it to chance, and so the ice-cream cart sold to people who stood in the sea, and the telescope looked at a cliff.
        // Now a chance that puts the water before it or behind it, where those who use it stand, or a wall of earth before it, gives way to the next quarter turn that does not; a bench, a rocking chair
        // and a telescope at the shore look out to sea.
        const int BENCH = 12, ROCKER = 50, TELESCOPE = 67;
        public static int Quarter(LandShape land, int c, int t)
        {
            int way = (int)QuarterTurns(c % land.W, c / land.W), least = int.MaxValue, best = way; if (land.ArtRevision < 455 || !CanTurn(t)) return way; bool sea = t == BENCH || t == ROCKER || t == TELESCOPE;
            for (int q = 0; q < 4; q++)
            {
                int w = (way + q) % 4, before = Lies(land, c, w), behind = Lies(land, c, w + 2), bad = sea ? (before < 0 ? -4 : 0) + (behind < 0 ? 5 : 0) + (before > 1 ? 1 : 0) : (before < 0 ? 4 : 0) + (behind < 0 ? 3 : 0) + (before > 1 ? 1 : 0);
                if (bad < least) { least = bad; best = q == 0 ? way : w; }
            }
            return best;
        }
        // the cell beside it that way (0: +z, 1: +x, 2, 3): -1 water, else how much higher it lies
        static int Lies(LandShape land, int c, int way)
        {
            way %= 4; int i = c % land.W + (way == 1 ? 1 : way == 3 ? -1 : 0), j = c / land.W + (way == 0 ? 1 : way == 2 ? -1 : 0); if (!land.Inb(i, j)) return -1; int n = land.Idx(i, j);
            return land.Heights[n] < 2 && land.BridgeAt[n] == 0 ? -1 : Math.Max(0, land.Heights[n] - land.Heights[c]);
        }

        // decRot(c): the shore ones face the water, the easel stands at .45, the rest a quarter turn by the cell's hash
        public double Rot(int c)
        {
            int k = land.Obj[c];
            if (Shore(k)) return WaterRot(c);
            if (k == 57) return .45 + (land.Turned[c] > 0 ? (land.Turned[c] - 1) * Math.PI / 2 : 0);
            return land.DecorTurn(c) * Math.PI / 2;
        }

        // decorLack(k): a rare one waits for the ship; the others need their wood, planks and stone
        public string Lack(string key)
        {
            var d = Kinds[key];
            if (d.rare) return Rare(key) > 0 ? "" : Statues.Is(d.t) ? "Такая статуя одна: её дарит блокнот наблюдений" : Souvenirs.Is(d.t) ? "Такая вещь одна: её дарят соседи за дружбу" : Trophies.Is(d.t) ? "Такая награда одна: её дают за коллекцию" : "В запасе этого нет: диковины привозит торговый корабль";
            return sites.Lack(d.wood, d.planks, d.stone);
        }

        public static string CostText(DecorKind d) => Construction.CostText(d.wood, d.planks, d.stone);

        // decorWhy(c, from, k): where a decoration of type t may stand, in decorAt's order (the inn's and the stable's last
        // gate stays free: step U92); the cell it is being moved from is always fine
        public string Spot(int c, int t, int from = -1)
        {
            if (c == from) return "";
            if (lands.Hidden(c)) return "Эта земля ещё скрыта облаками";
            if (land.Heights[c] < 2) return "На воде украшения не ставят";
            if (land.NeighbourAt(c) || land.Bld[c] != 0) return "Место занято";
            if (land.Obj[c] != 0) return "Здесь уже что-то есть";
            if (land.BridgeAt[c] != 0) return "Здесь стоит мост";
            string gw = sites.GateLast(new List<int> { c });   // step U92: the inn's last gate stays free
            if (gw.Length > 0) return gw;
            if (Shore(t) && !LowShore(c)) return SHORE_WHY;
            if (t == SkiRack.T_SKIS && land.ArtRevision >= 455 && !SkiRack.Snowy(land, c)) return SkiRack.WHY;   // step U910
            return "";
        }

        // decorAt's checks: the place, then the cost
        public string Why(int c, string key)
        {
            string s = Spot(c, Kinds[key].t);
            return s.Length > 0 ? s : Lack(key);
        }

        public bool AnyPlaced()
        {
            for (int c = 0; c < land.N; c++) if (land.Obj[c] >= 10) return true;
            return false;
        }

        // nearestOnScreen's points for dragStart: every decoration not under the clouds, a quarter level above its cell
        public void Points(Action<int, double, double, double> put)
        {
            for (int c = 0; c < land.N; c++)
            {
                if (land.Obj[c] < 10 || lands.Hidden(c)) continue;
                double x = c % land.W + .5, z = c / land.W + .5;
                put(c, x + TerraMath.Wdx(x, z), land.CurY[c] + .25, z + TerraMath.Wdz(x, z));
            }
        }

        // dragStart once the decoration is found: it leaves its cell (refreshObjects skips it) and follows the finger
        public bool Lift(int c)
        {
            if (c < 0 || c >= land.N || land.Obj[c] < 10 || lands.Hidden(c)) return false;
            Unseat?.Invoke(c);
            Lifted = Over = c; LiftedT = land.Obj[c]; OverWhy = "";
            land.ObjVersion++;
            return true;
        }

        // dragMove: a new cell under the finger, and whether the decoration may stand there
        public void Hover(int c)
        {
            if (Lifted < 0 || c == Over) return;
            Over = c; OverWhy = Spot(c, LiftedT, Lifted);
        }

        // dragShow's turn: the shore ones face the water, the rest a quarter turn by the cell's hash
        public double HoverRot(int c) => Shore(LiftedT) ? WaterRot(c) : (Lifted >= 0 && land.Turned[Lifted] > 0 ? land.Turned[Lifted] - 1 : Statues.Single(LiftedT) ? 0 : Quarter(land, c, LiftedT)) * Math.PI / 2;

        // Step U862: a decoration stands turned as its cell has it, by chance; here the player turns it, a quarter at a time. It stays so when it is moved, and the next one put down after «Поставить ещё»
        // stands the same way. What lies on the shore looks at the water, a fence goes to its neighbours.
        public static bool CanTurn(int t) => t >= 10 && t != FENCE && !Shore(t);
        const int FENCE = 14;
        public byte Way, Dye; public string WayOf = "";    // the next one of that kind put down stands so and has that colour; 0: as the cell has it, its own
        public Action<int, int> Moved; public Action<int> Laid;      // step U1238: one was moved from a cell to another; a new one was laid down
        public bool Turn(int c)
        {
            if (c < 0 || c >= land.N || !CanTurn(land.Obj[c]) || lands.Hidden(c)) return false; Unseat?.Invoke(c);
            int now = land.Obj[c] == 57 ? Math.Max(0, land.Turned[c] - 1) : (int)land.DecorTurn(c); land.Turned[c] = (byte)((now + 1) % 4 + 1); land.ObjVersion++; return true;
        }

        // dragEnd(commit): on a new cell it may stand on, the decoration moves there; otherwise it goes back
        public bool Drop(bool commit)
        {
            if (Lifted < 0) return false;
            int from = Lifted, to = Over; string why = OverWhy;
            Lifted = Over = -1; OverWhy = "";
            land.ObjVersion++;
            if (!commit || to == from || to < 0) return false;
            if (why.Length > 0) { Toast?.Invoke(why + MOVE_BACK, true); return false; }
            land.Obj[from] = 0; land.Obj[to] = (byte)LiftedT; land.Turned[to] = land.Turned[from]; land.Turned[from] = 0; byte dye = land.Dye[from]; land.Dye[from] = 0; land.Dye[to] = dye; Moved?.Invoke(from, to);
            return true;
        }

        // decorAt(sx,sy) once the cell is known: pay and put it there
        public bool Place(int c, string key)
        {
            string why = Why(c, key);
            if (why.Length > 0) { Toast?.Invoke(why, true); return false; }
            var d = Kinds[key];
            if (d.rare) { int n = Rare(key) - 1; if (n <= 0) RareN.Remove(key); else RareN[key] = n; }   // decorPay: one less in the store
            else { Stock.Wood -= d.wood; Stock.Planks -= d.planks; Stock.Stone -= d.stone; }
            land.Obj[c] = (byte)d.t; land.Turned[c] = CanTurn(d.t) && WayOf == key ? Way : (byte)0; land.Dye[c] = !Dyes.Can(d.t) ? (byte)0 : d.t == FENCE ? Dyes.Beside(land, c) : WayOf == key ? Dye : (byte)0; land.ObjVersion++; Laid?.Invoke(c);
            return true;
        }

        // clearAt on a decoration: it goes, its wood and stone come back
        public bool Remove(int c)
        {
            int k = land.Obj[c];
            if (k < 10 || !ByT.TryGetValue(k, out var d)) return false;
            Unseat?.Invoke(c);
            land.Obj[c] = 0; land.Turned[c] = 0; land.Dye[c] = 0; land.ObjVersion++;
            Stock.Wood += d.wood; Stock.Stone += d.stone; if (land.ArtRevision >= 455) Stock.Planks += d.planks;   // step U722: the page forgets the planks
            if (d.rare) RareN[d.k] = Rare(d.k) + 1;   // a rare one goes back to the store
            Toast?.Invoke(d.rare ? land.ArtRevision >= 455 ? RARE_KEPT : RARE_BACK : "Убрано, ресурсы вернулись", false);
            return true;
        }

        // openCatalog's item(k): before the first basket of fish reaches the store only the decorations of one resource
        // show, without planks, and the stone ones once stone is known (bay.stones)
        public static bool Listed(DecorKind d, int deliveries, bool stones)
        {
            if (d.rare) return false;
            if (deliveries > 0) return true;
            int n = (d.wood > 0 ? 1 : 0) + (d.planks > 0 ? 1 : 0) + (d.stone > 0 ? 1 : 0);
            return !(n > 1 || d.planks > 0 || (d.stone > 0 && !stones));
        }

        public bool IsNew(string key) => Set.fresh != null && Array.IndexOf(Set.fresh, key) >= 0;

        // placeDecor(mesh, k, c): where a decoration stands, in prototype coordinates, and its turn
        public void Pose(int c, out double x, out double y, out double z, out double rot)
        {
            double cx = c % land.W + .5, cz = c / land.W + .5;
            x = cx + TerraMath.Wdx(cx, cz); y = land.CurY[c]; z = cz + TerraMath.Wdz(cx, cz);
            rot = Rot(c);
        }

        // decW55 / decW58: a point given on a decoration (across, up, along it, as it is turned) in prototype coordinates
        public void Local(int c, double lx, double ly, double lz, out double x, out double y, out double z)
        {
            Pose(c, out double px, out double py, out double pz, out double r);
            x = px + Math.Cos(r) * lx + Math.Sin(r) * lz; y = py + ly; z = pz - Math.Sin(r) * lx + Math.Cos(r) * lz;
        }

        // the fence (obj 14): a post on the cell and a rail to each neighbouring fence on the same level; a lone post gets
        // rails both ways along x. Each rail: from the post toward the half-way point, (angle, length scale) as refreshObjects
        public List<double[]> Rails(int c)
        {
            var r = new List<double[]>();
            int i = c % land.W, j = c / land.W;
            double x = i + .5, z = j + .5, ax = x + TerraMath.Wdx(x, z), az = z + TerraMath.Wdz(x, z);
            bool any = false;
            void Link(int di, int dj, bool force)
            {
                int ni = i + di, nj = j + dj;
                bool ok = land.Inb(ni, nj) && land.Obj[land.Idx(ni, nj)] == 14 && land.Heights[land.Idx(ni, nj)] == land.Heights[c] && land.Idx(ni, nj) != Lifted;
                if (!ok && !force) return;
                any = true;
                double mx = x + di * .5, mz = z + dj * .5, bx = mx + TerraMath.Wdx(mx, mz) - ax, bz = mz + TerraMath.Wdz(mx, mz) - az;
                r.Add(new[] { Math.Atan2(-bz, bx), Math.Sqrt(bx * bx + bz * bz) / .5 + .02 });
            }
            Link(1, 0, false); Link(-1, 0, false); Link(0, 1, false); Link(0, -1, false);
            if (!any) { Link(1, 0, true); Link(-1, 0, true); }
            return r;
        }

        public static bool ByHouse(int c, LandShape land, List<Building> list)   // step U722: whether it counts there
        {
            int i = c % land.W, j = c / land.W; foreach (var b in list) if (b.T == "house" && b.Done && i >= b.I - 3 && i <= b.I + 4 && j >= b.J - 3 && j <= b.J + 4) return true; return false;
        }

        // comfort(): every decoration within the box i-3..i+4, j-3..j+4 of a finished house counts once
        public static int NearHouses(LandShape land, List<Building> list)
        {
            var hs = list.FindAll(b => b.T == "house" && b.Done);
            if (hs.Count == 0) return 0;
            int n = 0;
            for (int c = 0; c < land.N; c++)
            {
                if (land.Obj[c] < 10) continue;
                int i = c % land.W, j = c / land.W;
                foreach (var b in hs) if (i >= b.I - 3 && i <= b.I + 4 && j >= b.J - 3 && j <= b.J + 4) { n++; break; }
            }
            return n;
        }
    }
}
