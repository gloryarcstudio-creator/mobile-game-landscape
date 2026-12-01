// The crossing of the Blue strait (step U20), the prototype's bay object: the fishers' boat at the home pier sails
// to Fishers' cape (baySail, bay.phase home -> outbound -> visit), the player mends the fishers' boardwalk for 4 wood
// and they sail back with fish (visit -> inbound -> docked, cargo 3); a free resident walks to the pier, takes the
// basket and carries it to the store (deliverBayFish, collectBayFish, deposit: deliveries + 1); while the pier stands
// the boat comes back with more fish two minutes after the last basket is in (nextTrip 120).
// bayWaterRoute(): from the pier's berth over the water to the cell nearest the cape's mooring, the least-cost way
// (deep water costs less than the shallows); updateBayBoat() moves the boat 1.65 cells a second along it.
// Step U21: the harbour office (bay.project: 10 stone, ten minutes of real time, also while the game is closed;
// it then stands at the pier's foot in the pier's place, showBayOffice) and the two fishers who walk up and
// down the cape's boardwalk.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Bay
    {
        public const double CapeX = 27.5, CapeZ = 18.5;   // capeMoor
        public const double SPEED = 1.65, NEXT_TRIP = 120;
        public const int CARGO = 3, REPAIR_WOOD = 4;
        static readonly int[] DX = { 1, -1, 0, 0 }, DZ = { 0, 0, 1, -1 };   // DIRS

        public string Phase = "home";       // home, outbound, visit, inbound, docked
        public List<int> Route = new List<int>();
        public int Leg; public double LegTime;
        public int Cargo, Deliveries;
        public double NextTrip;
        public bool StiltPlan;               // bay.licensed.stiltPlan: the boardwalk is mended
        public bool Stones;                  // bay.stones: stone is known (a quarry was finished; step U42)
        public readonly HashSet<string> Licensed = new HashSet<string>();   // bay.licensed[style]: a house of that style was upgraded on the map (step U100)
        double clock;                        // bayClock

        readonly LandShape land; readonly Construction sites; readonly Stock stock;
        public Folk Folk;
        public event Action<string, bool> Toast;
        public int Version;                  // goes up when the phase changes (a save is due)

        // bay.project: the harbour office, built in real time (Date.now() in milliseconds)
        public const int OFFICE_STONE = 10;
        public const double OFFICE_MS = 600000;
        public bool HasProject, ProjectDone;
        public double ProjectEnds;
        public Func<double> NowMs = () => (DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalMilliseconds;

        public Bay(LandShape land, Construction sites, Stock stock) { this.land = land; this.sites = sites; this.stock = stock; }

        // portBuilding()
        public Building Port()
        {
            foreach (var b in sites.List) if (b.T == "pier" && b.Done) return b;
            return null;
        }

        public bool Moving => Phase == "outbound" || Phase == "inbound";

        // demolish() of the pier: the boat is back at home, or at the cape once its boardwalk is mended (step U27)
        public void PierGone()
        {
            Phase = StiltPlan ? "visit" : "home"; Route = new List<int>(); Leg = 0; LegTime = 0; Cargo = 0;
            Version++;
        }

        // bayWaterRoute(pier): null when the cape cannot be reached by water
        public List<int> WaterRoute(Building pier)
        {
            int from = sites.PierBerth(pier.I, pier.J, out _);
            if (from < 0) return null;
            int N = land.N, W = land.W;
            var prev = new int[N];
            for (int k = 0; k < N; k++) prev[k] = -2;
            var q = new List<int> { from }; prev[from] = -1;
            int best = -1; double score = double.PositiveInfinity;
            for (int n = 0; n < q.Count; n++)
            {
                int c = q[n], x = c % W, z = c / W;
                double d = (x + .5 - CapeX) * (x + .5 - CapeX) + (z + .5 - CapeZ) * (z + .5 - CapeZ);
                if (d < score) { best = c; score = d; }
                for (int e = 0; e < 4; e++)
                {
                    int xx = x + DX[e], zz = z + DZ[e];
                    if (!land.Inb(xx, zz)) continue;
                    int v = land.Idx(xx, zz);
                    if (prev[v] == -2 && sites.WaterAt(v)) { prev[v] = c; q.Add(v); }
                }
            }
            if (best < 0 || score > 12) return null;
            // the least-cost fairway: deep water is cheaper, so the boat keeps off both shores at low tide
            var costs = new int[N];
            for (int k = 0; k < N; k++) { costs[k] = int.MaxValue; prev[k] = -1; }
            var buckets = new List<List<int>> { new List<int> { from } };
            costs[from] = 0;
            for (int t = 0; t < buckets.Count && costs[best] >= t; t++)
            {
                var band = buckets[t];
                if (band == null) continue;
                for (int bi = 0; bi < band.Count; bi++)
                {
                    int c = band[bi];
                    if (costs[c] != t || c == best) continue;
                    int x = c % W, z = c / W;
                    for (int e = 0; e < 4; e++)
                    {
                        int nx = x + DX[e], nz = z + DZ[e];
                        if (!land.Inb(nx, nz)) continue;
                        int v = land.Idx(nx, nz);
                        if (!sites.WaterAt(v)) continue;
                        int h = land.Heights[v], k = t + 6 + (h == 1 ? 14 : h == 0 ? 5 : 0);
                        if (k >= costs[v]) continue;
                        costs[v] = k; prev[v] = c;
                        while (buckets.Count <= k) buckets.Add(null);
                        (buckets[k] ?? (buckets[k] = new List<int>())).Add(v);
                    }
                }
            }
            var pts = new List<int>();
            for (int c = best; c >= 0; c = prev[c]) pts.Add(c);
            if (pts.Count < 2) return null;
            pts.Reverse();
            return pts;
        }

        // baySail(): set off for the cape, or mend the boardwalk there and bring the fishers back.
        // "pier" when there is no pier yet (the UI then chooses one), "" when nothing happened, "sail" when the boat set off
        public string Sail()
        {
            var p = Port();
            if (p == null) return "pier";
            var path = WaterRoute(p);
            if (path == null) { Toast?.Invoke("Откройте водный проход от причала к Рыбачьему мысу", true); return ""; }
            if (Phase == "home") { Phase = "outbound"; Route = path; }
            else if (Phase == "visit")
            {
                if (!StiltPlan)
                {
                    if (stock.Wood < REPAIR_WOOD) { Toast?.Invoke("Для ремонта нужно 4 бревна", true); return ""; }
                    stock.Wood -= REPAIR_WOOD;
                }
                Phase = "inbound"; StiltPlan = true; path.Reverse(); Route = path;
                Folk?.ChronOnce("bay-repair");
            }
            else return "";
            Leg = 0; LegTime = 0; Version++;
            return "sail";
        }

        // bayAction('office'): lay the harbour office for 10 stone
        public bool StartOffice()
        {
            if (stock.Stone < OFFICE_STONE) { Toast?.Invoke("Для портовой конторы нужно 10 камня. Каменоломню можно поставить у скал.", true); return false; }
            if (HasProject) return false;
            stock.Stone -= OFFICE_STONE;
            HasProject = true; ProjectDone = false; ProjectEnds = NowMs() + OFFICE_MS; Version++;
            return true;
        }

        // minutes left, as the guide shows them (at least 1)
        public int OfficeMinutes() => (int)Math.Max(1, Math.Ceiling((ProjectEnds - NowMs()) / 60000));

        // showBayOffice(): the office stands at the pier's foot, turned like the pier, at .74 of bay_stone2's size
        public bool OfficePose(out double x, out double y, out double z, out double angle)
        {
            x = y = z = angle = 0;
            var p = Port();
            if (p == null || !ProjectDone) return false;
            sites.PierBerth(p.I, p.J, out angle);
            double ox = -.42, oz = -.51, gx = p.I + 1, gz = p.J + 1;
            double cx = gx + TerraMath.Wdx(gx, gz), cz = gz + TerraMath.Wdz(gx, gz);
            x = cx + ox * Math.Cos(angle) + oz * Math.Sin(angle);
            y = land.SampleY(gx, gz) + .025;
            z = cz - ox * Math.Sin(angle) + oz * Math.Cos(angle);
            return true;
        }

        // the fishers on the cape: they walk along capeWalk (warped points of villageWorks) and turn at its ends
        public static readonly double[] CapeWalk = { 25.953396498603425, 1.24, 17.32403066832894, 30.824520188872803, 1.24, 18.083259635171036 };

        public static void FisherPose(int i, double t, out double x, out double y, out double z, out double rotY, out double rotZ)
        {
            double u = .24 + i * .47 + Math.Sin(t * .16 + i) * .09;
            x = CapeWalk[0] + (CapeWalk[3] - CapeWalk[0]) * u;
            y = CapeWalk[1] + (CapeWalk[4] - CapeWalk[1]) * u + .055;
            z = CapeWalk[2] + (CapeWalk[5] - CapeWalk[2]) * u;
            rotY = 1.11 + (Math.Cos(t * .16 + i) > 0 ? 0 : Math.PI);
            rotZ = Math.Sin(t * 3.2 + i) * .03;
        }

        // the moving part of updateBayBoat(dt): the legs of the way, the arrivals, the next trip, the basket
        public void Update(double dt)
        {
            if (HasProject && !ProjectDone && NowMs() >= ProjectEnds) { ProjectDone = true; Folk?.ChronOnce("bay-hall"); Version++; }
            var p = Port();
            if (Moving && Route.Count > 1)
            {
                LegTime += dt * SPEED;
                while (LegTime >= 1 && Leg < Route.Count - 1) { Leg++; LegTime--; }
                if (Leg >= Route.Count - 1)
                {
                    Phase = Phase == "outbound" ? "visit" : "docked";
                    if (Phase == "docked") { Cargo = CARGO; NextTrip = NEXT_TRIP; Toast?.Invoke("Рыбаки у причала. Житель заберёт корзину рыбы.", false); }
                    else Toast?.Invoke("Рыбачий мыс. Почините настил за 4 бревна.", false);
                    Folk?.ChronOnce("bay-" + Phase);
                    Version++;
                }
            }
            else if (Phase == "docked" && Route.Count > 0)
            {
                if (Cargo == 0 && (Folk == null || !Folk.HasBayParcel()))
                {
                    NextTrip -= dt;
                    if (NextTrip <= 0 && p != null)
                    {
                        var path = WaterRoute(p);
                        if (path != null) { Phase = "inbound"; path.Reverse(); Route = path; Leg = 0; LegTime = 0; Version++; }
                    }
                }
            }
            if ((clock += dt) > 1.5)
            {
                clock = 0;
                if (Cargo > 0 && p != null && Folk != null && !Folk.HasJob("bayCargo")) Folk.DeliverBayFish(p);
            }
        }

        // where updateBayBoat() puts the boat: cell coordinates (not warped) and rotation.y
        public void Pose(out double x, out double z, out double angle)
        {
            x = CapeX; z = CapeZ; angle = 1.11;
            int W = land.W;
            var p = Port();
            if (Phase == "visit" && Route.Count > 0) { int c = Route[Route.Count - 1]; x = c % W + .5; z = c / W + .5; }
            if (Moving && Route.Count > 1)
            {
                int a = Route[Math.Min(Leg, Route.Count - 1)], b = Route[Math.Min(Leg + 1, Route.Count - 1)];
                double u = Math.Min(1, LegTime);
                x = a % W + (b % W - a % W) * u + .5; z = a / W + (b / W - a / W) * u + .5;
                angle = Math.Atan2(b % W - a % W, b / W - a / W);
            }
            else if (Phase == "docked" && Route.Count > 0)
            {
                double rot = 0; int c = p != null ? sites.PierBerth(p.I, p.J, out rot) : -1;
                int stop = c >= 0 ? c : Route[Route.Count - 1];
                x = stop % W + .5; z = stop / W + .5; angle = p != null ? rot : 0;
            }
            else if (Phase == "home" && p != null)
            {
                int c = sites.PierBerth(p.I, p.J, out double rot);
                if (c >= 0) { x = c % W + .5; z = c / W + .5; angle = rot; }
            }
        }

        // fixBoards (the mended boardwalk) and fishCrates (the fish in the boat)
        public bool BoardsShown => Phase == "inbound" || Phase == "docked" || Phase == "trade";
        public bool CratesShown => Phase == "inbound" || Cargo > 0;
    }
}
