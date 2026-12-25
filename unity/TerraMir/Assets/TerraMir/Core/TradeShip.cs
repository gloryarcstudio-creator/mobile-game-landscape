// The trade ship (step U91), the prototype's ship, shipRoute, boatDock, shipBerth, shipAnchor, makeOffer, updateShip,
// shipLack, shipLeave and shipBuy: once the pier is finished and the island found, a merchant ship sails in from the
// edge of the map (the first after 90 s, then every 150..210 s, half as long once the mountain fort is restored) over
// the open water to a berth two cells off the pier, or, when a bridge or a dam closes the bay, to an anchorage in the
// open water at most 9 cells from it. It brings a rare decoration (one not yet owned or placed, when there is one) for
// two of wood 20, stone 20, food 25 and planks 12, waits as long as it takes, and sails back out the way it came once
// it is paid or the pier is gone. A bought decoration goes to the store (Decor.RareN) until it is placed.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class TradeShip
    {
        // ship.offer {k, p}: the decoration and its price, the two resources in the order makeOffer sets them
        public sealed class Offer { public string K; public string[] R; public int[] N; }

        public static readonly string[] RARE = { "statue", "sundial", "birdhouse", "vane", "vase" };
        static readonly string[] PRICE_R = { "wood", "stone", "food", "planks" };   // SHIP_PRICE
        static readonly int[] PRICE_N = { 20, 20, 25, 12 };
        static readonly Dictionary<string, string> NOM = new Dictionary<string, string> { { "wood", "дерево" }, { "stone", "камень" }, { "food", "еда" }, { "planks", "доски" } };   // RES_NOM
        static readonly Dictionary<string, string> GEN = new Dictionary<string, string> { { "wood", "дерева" }, { "stone", "камня" }, { "food", "еды" }, { "planks", "досок" } };     // NAMES
        static readonly int[] DX = { 1, -1, 0, 0 }, DZ = { 0, 0, 1, -1 };
        public const double SPEED = .7, SCALE = 1.25;
        public const string DOCKED = "К причалу пришёл торговый корабль с диковиной. Нажмите на корабль или на причал";
        public const string AT_PIER = ". У причала ждёт торговый корабль";

        public string St = "away";       // away, in, dock, out
        public double T = 90, X, Z, Rot;
        public List<int> Path; public int Pi;
        public Offer Off;
        public Func<double> Rand;        // Math.random; a seeded one by default
        public event Action<string, bool> Toast;
        readonly LandShape land; readonly Lands lands; readonly Construction sites; readonly Stock stock; readonly Decor decor; readonly Folk folk;
        readonly Random rnd = new Random(91);

        public TradeShip(LandShape land, Lands lands, Construction sites, Stock stock, Decor decor, Folk folk)
        {
            this.land = land; this.lands = lands; this.sites = sites; this.stock = stock; this.decor = decor; this.folk = folk;
        }

        double R() => Rand != null ? Rand() : rnd.NextDouble();
        Building Pier() => sites.List.Find(x => x.T == "pier" && x.Done);
        static bool Edge(int i, int j, int w, int h) => i <= 1 || j <= 1 || i >= w - 2 || j >= h - 2;

        // step U517: the market's panel line about the ship
        public string MarketLine() => St == "dock" ? "Торговый корабль у причала" : St == "in" ? "Торговый корабль подходит к причалу" : St == "out" ? "Торговый корабль уходит"
            : Pier() == null ? "Торговый корабль придёт, когда будет готов причал" : !lands.Found ? "Торговый корабль придёт, когда откроется пролив"
            : "Торговый корабль придёт через " + Construction.LeftText((int)Math.Ceiling(Math.Max(1, T)));

        // boatDock(): the navigable cell round the pier nearest its front, open water first, the bay's berth last
        public int Dock()
        {
            var b = Pier();
            if (b == null) return -1;
            int quay = sites.PierBerth(b.I, b.J, out _);
            int best = -1; double bd = 99;
            for (int j = b.J - 1; j <= b.J + 2; j++)
                for (int i = b.I - 1; i <= b.I + 2; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    if (!sites.Navigable(c)) continue;
                    double d = Math.Abs(i - b.I - .5) + Math.Abs(j - b.J - 1.5) + (sites.OpenWater(c) ? 0 : 50) + (c == quay ? 5 : 0);
                    if (d < bd) { bd = d; best = c; }
                }
            return best;
        }

        // shipRoute(): to the berth, or to the anchorage
        public List<int> Route()
        {
            int d = Dock();
            return d < 0 ? null : Berth(d) ?? Anchor();
        }

        // shipBerth(d): open water from the edge of the map to a berth two cells off the pier
        public List<int> Berth(int d)
        {
            int w = land.W, h = land.H;
            var dist = new int[land.N]; var prev = new int[land.N];
            for (int c = 0; c < land.N; c++) dist[c] = -1;
            var q = new List<int> { d }; dist[d] = 0; prev[d] = -1; int edge = -1;
            for (int k = 0; k < q.Count && edge < 0; k++)
            {
                int c = q[k], i = c % w, j = c / w;
                if (Edge(i, j, w, h)) { edge = c; break; }
                for (int s = 0; s < 4; s++)
                {
                    int ni = i + DX[s], nj = j + DZ[s];
                    if (!land.Inb(ni, nj)) continue;
                    int nc = land.Idx(ni, nj);
                    if (dist[nc] >= 0 || !sites.Navigable(nc)) continue;
                    dist[nc] = dist[c] + 1; prev[nc] = c; q.Add(nc);
                }
            }
            if (edge < 0 || dist[edge] < 4) return null;
            var p = new List<int>();
            for (int c = edge; c >= 0 && dist[c] >= 2; c = prev[c]) p.Add(c);
            return p;
        }

        // shipAnchor(): a bridge or a dam closes the bay: the open water nearest the pier, at least 4 cells in from the edge
        public List<int> Anchor()
        {
            var b = Pier();
            if (b == null) return null;
            int w = land.W, h = land.H;
            var dist = new int[land.N]; var prev = new int[land.N];
            for (int c = 0; c < land.N; c++) dist[c] = -1;
            var q = new List<int>();
            for (int c = 0; c < land.N; c++) if (Edge(c % w, c / w, w, h) && sites.Navigable(c)) { dist[c] = 0; prev[c] = -1; q.Add(c); }
            int best = -1; double bd = 1e9;
            for (int k = 0; k < q.Count; k++)
            {
                int c = q[k], i = c % w, j = c / w;
                double e = Math.Abs(i - b.I - .5) + Math.Abs(j - b.J - .5);
                if (dist[c] >= 4 && e < bd) { bd = e; best = c; }
                for (int s = 0; s < 4; s++)
                {
                    int ni = i + DX[s], nj = j + DZ[s];
                    if (!land.Inb(ni, nj)) continue;
                    int nc = land.Idx(ni, nj);
                    if (dist[nc] >= 0 || !sites.Navigable(nc)) continue;
                    dist[nc] = dist[c] + 1; prev[nc] = c; q.Add(nc);
                }
            }
            if (best < 0 || bd > 9) return null;
            var p = new List<int>();
            for (int c = best; c >= 0; c = prev[c]) p.Add(c);
            p.Reverse();
            return p.Count >= 2 ? p : null;
        }

        // makeOffer(): a decoration not yet owned or standing anywhere, if there is one, for two different resources
        public Offer MakeOffer()
        {
            var fresh = new List<string>();
            foreach (var k in RARE) if (decor.Rare(k) <= 0 && !Placed(k)) fresh.Add(k);
            var pool = fresh.Count > 0 ? fresh : new List<string>(RARE);
            string key = pool[(int)Math.Floor(R() * pool.Count)];
            int a = (int)Math.Floor(R() * 4), b = (a + 1 + (int)Math.Floor(R() * 3)) % 4;
            return new Offer { K = key, R = new[] { PRICE_R[a], PRICE_R[b] }, N = new[] { PRICE_N[a], PRICE_N[b] } };
        }

        bool Placed(string k)
        {
            int t = decor.Kinds[k].t;
            for (int c = 0; c < land.N; c++) if (land.Obj[c] == t) return true;
            return false;
        }

        // offerOk(o): a saved offer worth keeping
        public static bool OfferOk(Offer o)
        {
            if (o == null || o.K == null || Array.IndexOf(RARE, o.K) < 0 || o.R == null || o.N == null || o.R.Length == 0 || o.R.Length != o.N.Length) return false;
            for (int q = 0; q < o.R.Length; q++) if (o.R[q] == null || !NOM.ContainsKey(o.R[q]) || o.N[q] <= 0 || o.N[q] > 40) return false;
            return true;
        }

        // priceText(p): «дерево 20 и камень 20»
        public static string PriceText(Offer o)
        {
            var a = new List<string>();
            for (int q = 0; q < o.R.Length; q++) a.Add(NOM[o.R[q]] + " " + o.N[q]);
            return string.Join(" и ", a);
        }

        // what the store has of the price's resources: «дерево 12 и камень 30»
        public string HaveText()
        {
            var a = new List<string>();
            for (int q = 0; q < Off.R.Length; q++) a.Add(NOM[Off.R[q]] + " " + stock.Get(Off.R[q]));
            return string.Join(" и ", a);
        }

        // shipLack(): what the store is short of
        public string Lack()
        {
            for (int q = 0; q < Off.R.Length; q++)
            {
                int have = stock.Get(Off.R[q]);
                if (have < Off.N[q]) return "Не хватает " + GEN[Off.R[q]] + ": нужно " + Off.N[q] + ", есть " + have;
            }
            return "";
        }

        // openShip's text
        public static string OfferText(string name, string desc) => "Купец привёз диковину: «" + name + "». " + desc + " В поселении таких не делают. Корабль подождёт, сколько нужно.";
        public static string BoughtText(string name) => "Диковина ваша: «" + name + "». Нажмите на свободное место, чтобы поставить её. Она есть и в списке «Здания»";

        // shipLeave(): back the way it came
        public void Leave()
        {
            if (St != "dock" && St != "in") return;
            var back = new List<int>();
            if (Path != null) back.AddRange(Path.GetRange(0, Math.Min(Path.Count, Math.Max(1, Pi))));
            back.Reverse();
            Path = back.Count > 0 ? back : new List<int> { land.Idx((int)Math.Floor(X), (int)Math.Floor(Z)) };
            Pi = 0; St = "out"; Off = null;
        }

        // shipBuy(): pay, the decoration to the store, and the ship sails; the decoration bought, or null
        public string Buy()
        {
            if (St != "dock" || Off == null || Lack().Length > 0) return null;
            for (int q = 0; q < Off.R.Length; q++) stock.Add(Off.R[q], -Off.N[q]);
            string k = Off.K;
            decor.RareN[k] = decor.Rare(k) + 1;
            folk?.ChronOnce("rare1");
            Leave();
            return k;
        }

        // updateShip(dt): waiting away, sailing in or out, docked
        public void Update(double dt)
        {
            int w = land.W;
            bool pierOk = Pier() != null;
            if (St == "away")
            {
                if (!pierOk || !lands.Found || (T -= dt) > 0) return;   // it waits for the island: before that its clouds hang over the strait
                var p = Route();
                if (p == null || p.Count < 2) { T = 45; return; }
                Path = p; Pi = 1; X = p[0] % w + .5; Z = p[0] / w + .5;
                Rot = Math.Atan2(p[1] % w - p[0] % w, p[1] / w - p[0] / w);
                St = "in";
                if (Off == null) Off = MakeOffer();
            }
            if (St == "dock") { if (!pierOk) Leave(); return; }
            int c = Path[Math.Min(Pi, Path.Count - 1)];
            double tx = c % w + .5, tz = c / w + .5, dx = tx - X, dz = tz - Z, d = Math.Sqrt(dx * dx + dz * dz), sp = SPEED * dt;
            if (d <= sp || Pi >= Path.Count)
            {
                X = tx; Z = tz;
                if (++Pi >= Path.Count)
                {
                    if (St == "in") { St = "dock"; folk?.ChronOnce("ship"); Toast?.Invoke(DOCKED, false); }
                    else { St = "away"; T = (150 + R() * 60) * (sites.WorksAs("fort") ? .5 : 1); Path = null; }
                }
            }
            else
            {
                X += dx / d * sp; Z += dz / d * sp;
                double da = Math.Atan2(dx, dz) - Rot;
                while (da > Math.PI) da -= 2 * Math.PI;
                while (da < -Math.PI) da += 2 * Math.PI;
                Rot += da * Math.Min(1, dt * 2);
            }
        }

        // step U882: in the ship's own measure where the merchant stands on deck and where the rarity he brought is shown, how large that may be
        public static readonly double[] STANDS = { -.115, .065 }, SHOWS = { .070, -.125 }; public const double TALL = .36, BROAD = .25;
        // the middle of the pier the ship lies at
        public bool PierSpot(out double x, out double z) { var b = Pier(); x = b == null ? 0 : b.I + 1; z = b == null ? 0 : b.J + 1; return b != null; }
        // how high he lifts his arm to greet, 0..1: every nine seconds, for two and a half of them
        public static double Hail(double t) { double w = t % 9; return w > 2.5 ? 0 : Math.Min(1, Math.Min(w, 2.5 - w) / .35); }

        // shipMesh.visible: not under the clouds
        public bool Seen() => St != "away" && !lands.Hidden(land.Idx((int)Math.Floor(X), (int)Math.Floor(Z)));

        // shipMesh's bob and rock: y WATER − .03 + sin(1.5t)·.016, rotation (sin(1.1t)·.03, rot, sin(1.4t)·.04)
        public static double Bob(double t) => LandShape.WATER - .03 + Math.Sin(t * 1.5) * .016;
        public static double Roll(double t) => Math.Sin(t * 1.1) * .03;
        public static double Pitch(double t) => Math.Sin(t * 1.4) * .04;
    }
}
