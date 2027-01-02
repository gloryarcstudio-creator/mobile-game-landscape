// Saving and loading the game (step U14), in the prototype's save() format (v: 2) for the parts ported so far:
// h levels, r rock, o objects (cell, type pairs), mk marks, pa paths, sec caches, b buildings (t, i, j, style,
// done, prog, lvl, ruin, workers), the store (wood, stone, food, planks, and fu, cl: furniture and cloth), rg felled trees that will grow back,
// the open lands (found, fc, f4, fx), didEarth, pop (how many residents), and homes: which house each newcomer
// lives in (bay.homes in the prototype, "i,j" per resident, "" for none; kept at the top level here), lk, and
// bay: the crossing to the fishers (phase, route, leg, legTime, cargo, deliveries, nextTrip, the mended boardwalk),
// and the journal: gd reached goals, dd done deeds, pt seconds in the valley; br the bridges (ai, aj, di, dj, n, ha, hb),
// st the stairs (a, b: the lower cell and the higher one).
// The rules of load() are kept: a mark stays only on a cell that still holds something, picked bushes fill again
// in 10..30 s, felled trees come back in 12..32 s, every tree is grown, the residents start by the hall and take
// their old workplaces (spawnFolk), and pop is kept between START_FOLK and 60.
// A save is refused, with nothing changed, when it is not v 2, its map has another size, or its first buildings
// are not this world's hall and ruins.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    [Serializable]
    public sealed class SavedBuilding
    {
        public string t;
        public int i, j;
        public string style;
        public bool done;
        public double prog;
        public int gifts;      // step U1210
        public int lvl;
        public bool ruin;
        public int workers;
        public bool newTier;          // b.newTier (step U100)
        public long venueSince;       // after the prototype's fields, so the JSON starts as the prototype's does
        public bool localCrew;
        public int wall, roof, look;        // step U856: its paint
        public long buildSince;       // step U499
        public int taste;             // step U1222: how the player likes its rooms
        public int iron;              // step U1227: what the smith has put up on it
        public string pot;            // step U1235: the pot of the player that stands in the house (Core/Claypot)
        public string posy;           // step U1238: the nosegay from the player's flower bed (Core/Ownbed)
        public string loaf;           // step U1243: the player's own loaf on the table (Core/Treatloaf)
        public int pic;               // step U1284: the player's picture on its wall (Core/Artgift)
    }

    [Serializable]
    public sealed class SavedBay
    {
        public string phase;          // bay.phase; empty in a save made before step U20: home
        public int[] route;
        public int leg;
        public double legTime;
        public int cargo;             // with the baskets residents were carrying, as the prototype saves it
        public int deliveries;
        public double nextTrip;
        public bool stilt;            // bay.licensed.stiltPlan
        public bool project, projectDone;   // bay.project: the harbour office (step U21)
        public double ends;                 // when it opens, Date.now() milliseconds
        public bool stones;                 // bay.stones (step U42)
        public string[] licensed;           // bay.licensed: the house styles that may be built at level 2 (step U100)
    }

    [Serializable]
    public sealed class SavedBridge { public int ai, aj, di, dj, n, ha, hb; }   // step U32: the prototype's br entries

    [Serializable]
    public sealed class SavedStair { public int a, b; }   // step U33: the prototype's st entries

    [Serializable]
    public sealed class SaveData
    {
        public int v;
        public int[] h, r, o, mk, pa, sec;
        public SavedBuilding[] b;
        public int wood, stone, food, planks, seals;
        public long bankSince;
        public int adsDay, adsUsed;   // step U499: rewarded-ad stand-in count for the day
        public long boostUntil;       // step U501: double output until
        public int amber; public bool amberSet;   // step U509
        public bool starter;                       // step U510
        public int giftDay;                        // step U512
        public int campaignRevision, coins, chapter, wonders;
        public bool charter, festivalHeld;
        public int fu, cl;   // furniture and cloth (step U41)
        public bool found, fc, f4;
        public int fx;
        public int[] rg;
        public bool didEarth;
        public int pop;
        public string[] homes;
        public string[] lk;   // chronKeys: things that happen only once, such as the first housewarming's toast
        public SavedBay bay;  // the crossing to the fishers (step U20)
        public int[] gd, dd;  // the journal (step U22): reached goals and done deeds, 1 at their index (gDone, dDone)
        public int pt;        // seconds in the valley (playT)
        public int[] fd;      // the finds (step U29): a bit mask of four per collection, only once one is found
        public SavedBridge[] br;   // the bridges (step U32)
        public SavedStair[] st;    // the stairs (step U33)
        public int vy;             // the land of the shipyard's voyage under way (step U87), set by LandView
        public long seen;          // when the game was saved, unix seconds (step U710), set by LandView
        public long vyDue;         // when its shore is explored, unix seconds (step U700), 0 in older saves: when the ship arrives
        public string[] raK; public int[] raN;           // ra (step U91): rare decorations in the store, set by LandView
        public string soK; public string[] soR; public int[] soN;   // so: the trade ship's offer while it sails in or waits
        public int starN;          // wishes made on falling stars (step U626), set by LandView
        public string nm; public int[] chT; public string[] chK;   // the settlement's name and its chronicle (step U643), set by LandView
        public Wish[] wi; public int wn;   // the residents' wish, if there is one, and how many were fulfilled (step U644), set by LandView
        public int[] pk;           // of what the paths of pa are (step U857, Core/Lanes), none when all are flagstones
        public int[] tu;           // the decorations turned by the player (step U862): cell * 8 + how, none when there are none
        public int[] dy;           // the decorations painted by the player (step U867): cell * 16 + the colour, none when there are none
        public PetName[] pn;       // the names given to dogs, cats, cows and sheep (step U866), set by LandView
        public Suit[] wd;          // the names and clothes given to residents and children (step U854), set by LandView
        public int[] ms, mc; public long[] me;   // the old places (step U841): how far each is, its middle cell, when the work there ends
        public int[] nbS, nbW, nbF; public long[] nbU;           // the letters of the neighbours (step U896): how each stands, which letter it is, how many were answered, until when
        public string[] gb;        // the flower beds the player has planted (step U1238, Core/Ownbed), none when there are none, set by LandView
        public Calendar bd;        // whose birthday is when (step U1213, Core/Birthdays), set by LandView
        public Life[] lv;          // what is remembered of the residents and children (step U1212, Core/Lifestory), set by LandView
        public string[] ob; public int[] obT;   // the notebook of sightings (step U642): the keys noted and when (seconds in the valley), set by LandView
    }

    public static class SaveGame
    {
        public const int MaxPop = 60, MANY = 400;      // MANY: step U858. In the campaign more than 60 can live in the settlement, and whoever was over it was gone after each start of the game

        static int[] Turns(LandShape land) { List<int> l = null; for (int c = 0; c < land.N; c++) if (land.Turned[c] > 0 && land.Obj[c] >= 10) (l ??= new List<int>()).Add(c * 8 + land.Turned[c]); return l?.ToArray(); }

        public static SaveData Capture(LandShape land, Lands lands, Earthworks works, Construction sites, Folk folk)
        {
            int n = land.N;
            var o = new List<int>(); var mk = new List<int>(); var pa = new List<int>(); var pk = new List<int>(); var sec = new List<int>(); var rg = new List<int>();
            var r = new int[n];
            for (int c = 0; c < n; c++)
            {
                r[c] = land.Rock[c];
                if (land.Obj[c] != 0) { o.Add(c); o.Add(land.Obj[c]); }
                if (folk.Mark[c] != 0) mk.Add(c);
                if (land.Path[c] != 0) { pa.Add(c); pk.Add(land.Lane[c]); }
                if (land.Secret[c] != 0) sec.Add(c);
                if (folk.RegrowT[c] > 0) rg.Add(c);
            }
            var b = new SavedBuilding[sites.List.Count];
            for (int k = 0; k < b.Length; k++)
            {
                var x = sites.List[k];
                b[k] = new SavedBuilding { buildSince=x.BuildSince, venueSince=x.VenueSince, localCrew=x.LocalCrew, gifts = x.Gifts, taste = x.Taste, iron = x.Iron, pot = x.Pot, posy = x.Posy, loaf = x.Loaf, pic = x.Pic, wall = x.Wall, roof = x.Roof, look = x.Look, t = x.T, i = x.I, j = x.J, style = x.Style, done = x.Done, prog = x.Prog, lvl = Math.Max(1, x.Lvl), ruin = x.Ruin, workers = folk.WorkersOf(x), newTier = x.NewTier };
            }
            int fx = 0;
            for (int k = 1; k < lands.Open.Length; k++) if (lands.Open[k]) fx |= 1 << k;
            var homes = new string[folk.People.Count];
            for (int k = 0; k < homes.Length; k++) homes[k] = folk.Homes.TryGetValue(k, out string h) ? h : "";
            var s = works.Stock;
            var data = new SaveData
            {
                v = 2, h = (int[])land.Heights.Clone(), r = r, o = o.ToArray(), mk = mk.ToArray(), pa = pa.ToArray(), pk = pk.TrueForAll(q => q == 0) ? null : pk.ToArray(), tu = Turns(land), dy = Dyes.Save(land), sec = sec.ToArray(), b = b,
                festivalHeld=sites.Campaign.FestivalHeld, campaignRevision=land.ArtRevision, coins=s.Coins, chapter=sites.Campaign.Stage, wonders=sites.Campaign.Discoveries,
                seals = s.Seals, bankSince = sites.BankSince, adsDay = sites.AdsDay, adsUsed = sites.AdsUsed, boostUntil = sites.OutputBoostUntil, amber = s.Amber, amberSet = true, starter = s.StarterBought, giftDay = s.GiftDay,
                wood = s.Wood, stone = s.Stone, food = s.Food, planks = s.Planks, fu = s.Furn, cl = s.Cloth,
                found = lands.Found, fc = lands.FoundC, f4 = lands.FoundD, fx = fx, rg = rg.ToArray(),
                didEarth = works.DidEarth, pop = folk.People.Count > 0 ? folk.People.Count : Folk.START_FOLK, homes = homes,
                lk = new List<string>(folk.ChronKeys).ToArray(),
                bay = CaptureBay(folk),
                gd = Flags(folk.Journal?.GDone), dd = Flags(folk.Journal?.DDone),
                pt = folk.Journal != null ? (int)Math.Floor(folk.Journal.PlayT + .5) : 0,   // Math.round
                fd = folk.Journal != null && folk.Journal.FindsN() > 0 ? (int[])folk.Journal.Finds.Clone() : null,
                br = land.Bridges.ConvertAll(e => new SavedBridge { ai = e.Ai, aj = e.Aj, di = e.Di, dj = e.Dj, n = e.N, ha = e.Ha, hb = e.Hb }).ToArray(),
                st = land.Stairs.ConvertAll(e => new SavedStair { a = e.A, b = e.B }).ToArray(),
            };
            sites.Campaign.Places?.Save(data); sites.Campaign.Letters?.Save(data); return data;
        }

        static int[] Flags(bool[] a)
        {
            if (a == null) return new int[0];
            int n = a.Length;
            while (n > 0 && !a[n - 1]) n--;
            var r = new int[n];
            for (int k = 0; k < n; k++) r[k] = a[k] ? 1 : 0;
            return r;
        }

        static SavedBay CaptureBay(Folk folk)
        {
            var y = folk.Bay;
            if (y == null) return new SavedBay { phase = "home", route = new int[0] };
            int cargo = y.Cargo;
            foreach (var f in folk.People) if (f.BayParcel && f.CarryR != null) cargo += f.CarryN;
            return new SavedBay { phase = y.Phase, route = y.Route.ToArray(), leg = y.Leg, legTime = y.LegTime, cargo = cargo, deliveries = y.Deliveries, nextTrip = y.NextTrip, stilt = y.StiltPlan,
                                  project = y.HasProject, projectDone = y.ProjectDone, ends = y.ProjectEnds, stones = y.Stones, licensed = new List<string>(y.Licensed).ToArray() };
        }

        static void ApplyBay(SavedBay s, Bay y, int n)
        {
            y.Phase = "home"; y.Route = new List<int>(); y.Leg = 0; y.LegTime = 0; y.Cargo = 0; y.Deliveries = 0; y.NextTrip = 0; y.StiltPlan = false;
            y.HasProject = false; y.ProjectDone = false; y.ProjectEnds = 0;
            y.Stones = s != null && s.stones;
            y.Licensed.Clear();
            if (s != null && s.licensed != null) foreach (var st in s.licensed) if (st == "cottage" || st == "forest" || st == "stone" || st == "stilt") y.Licensed.Add(st);
            if (s == null || string.IsNullOrEmpty(s.phase)) return;
            if (s.phase != "home" && s.phase != "outbound" && s.phase != "visit" && s.phase != "inbound" && s.phase != "docked") return;
            y.Phase = s.phase;
            if (s.route != null) foreach (int c in s.route) if (c >= 0 && c < n) y.Route.Add(c);
            y.Leg = Math.Min(Math.Max(s.leg, 0), Math.Max(0, y.Route.Count - 1)); y.LegTime = Math.Min(Math.Max(s.legTime, 0), 1);
            y.Cargo = Math.Max(0, s.cargo); y.Deliveries = Math.Max(0, s.deliveries); y.NextTrip = s.nextTrip; y.StiltPlan = s.stilt;
            y.HasProject = s.project; y.ProjectDone = s.project && s.projectDone; y.ProjectEnds = s.ends;
        }

        // why a save cannot be loaded into this world, "" when it can
        public static string Refusal(SaveData s, LandShape land, Construction sites, int start = -1)      // start: how many of the buildings stood at the start, where more have been built since (step U840)
        {
            if (start < 0) start = sites.List.Count;
            if (s == null) return "no save";
            if (s.v != 2) return "version " + s.v;
            if (s.h == null || s.h.Length != land.N) return "the map has another size";
            if (s.r != null && s.r.Length != land.N) return "the rock has another size";
            if (s.b == null || s.b.Length < start) return "the hall and the ruins are missing";
            for (int k = 0; k < s.b.Length; k++)
            {
                var x = s.b[k];
                if (x == null || string.IsNullOrEmpty(x.t) || !land.Inb(x.i, x.j)) return "building " + k + " is broken";
                if (k < start && (x.t != sites.List[k].T || x.i != sites.List[k].I || x.j != sites.List[k].J)) return "building " + k + " is not " + sites.List[k].T;
            }
            if (s.b.Length > 254) return "too many buildings";
            return "";
        }

        // load(): false, with nothing changed, when Refusal says why
        public static bool Apply(SaveData s, LandShape land, Lands lands, Earthworks works, Construction sites, Folk folk)
        {
            if (Refusal(s, land, sites).Length > 0) return false;
            int n = land.N;
            for (int c = 0; c < n; c++)
            {
                int h = Math.Min(Math.Max(s.h[c], LandShape.MINL), LandShape.MAXL);
                land.Heights[c] = h; land.CurY[c] = land.TgtY[c] = (float)LandShape.LevelY(h);
                if (s.r != null) land.Rock[c] = (byte)Math.Min(Math.Max(s.r[c], 0), 255);
            }
            Array.Clear(land.Obj, 0, n);
            if (s.o != null) for (int k = 0; k + 1 < s.o.Length; k += 2) if (s.o[k] >= 0 && s.o[k] < n && s.o[k + 1] > 0 && s.o[k + 1] < 256) land.Obj[s.o[k]] = (byte)s.o[k + 1];
            Array.Clear(folk.Mark, 0, n);
            if (s.mk != null) foreach (int c in s.mk) if (c >= 0 && c < n && land.Obj[c] != 0) folk.Mark[c] = 1;
            Array.Clear(land.Turned, 0, n); if (s.tu != null) foreach (int q in s.tu) if (q >= 0 && q / 8 < n && q % 8 <= 4) land.Turned[q / 8] = (byte)(q % 8);
            Dyes.Load(land, s.dy);
            Cells(s.pa, land.Path); Array.Clear(land.Lane, 0, n); if (s.pk != null && s.pa != null && s.pk.Length == s.pa.Length) for (int k = 0; k < s.pa.Length; k++) if (s.pa[k] >= 0 && s.pa[k] < n) land.Lane[s.pa[k]] = (byte)Lanes.Known(s.pk[k]); land.LaneVersion++; Cells(s.sec, land.Secret);
            // bridges = s.br || []; indexBridges() (a bridge that would leave the map is dropped)
            land.Bridges.Clear();
            if (s.br != null)
                foreach (var x in s.br)
                {
                    if (x == null || x.n < 1 || Math.Abs(x.di) + Math.Abs(x.dj) != 1) continue;
                    int ei = x.ai + x.di * (x.n + 1), ej = x.aj + x.dj * (x.n + 1);
                    if (!land.Inb(x.ai, x.aj) || !land.Inb(ei, ej)) continue;
                    land.Bridges.Add(new Bridge { Ai = x.ai, Aj = x.aj, Di = x.di, Dj = x.dj, N = x.n, Ha = x.ha, Hb = x.hb });
                }
            land.IndexBridges();
            // stairs = s.st || []; indexStairs() (a stair off the map is dropped)
            land.Stairs.Clear();
            if (s.st != null)
                foreach (var x in s.st)
                    if (x != null && x.a >= 0 && x.a < n && x.b >= 0 && x.b < n && x.a != x.b) land.Stairs.Add(new Stair { A = x.a, B = x.b });
            land.IndexStairs();

            // buildings = s.b; indexBuildings()
            sites.List.Clear();
            foreach (var x in s.b)
                sites.List.Add(new Building
                {
                    BuildSince=x.buildSince, VenueSince=x.venueSince, LocalCrew=x.localCrew, Wall = Math.Max(0, x.wall), Roof = Math.Max(0, x.roof), Look = x.look is > 0 and < 4 ? x.look : 0, T = x.t, I = x.i, J = x.j, Style = string.IsNullOrEmpty(x.style) ? null : x.style, Lvl = Math.Max(1, x.lvl),
                    Done = x.done, Ruin = x.ruin, Gifts = x.gifts, Taste = Math.Max(0, x.taste), Iron = Math.Max(0, x.iron) & 7, Pot = Claypot.Read(x.pot) != null ? x.pot : null, Posy = Ownbed.Read(x.posy), Loaf = Treatloaf.Read(x.loaf) != null ? x.loaf : null, Pic = Math.Max(0, x.pic), Prog = x.done ? 1 : Math.Min(Math.Max(x.prog, 0), 1), NewTier = x.newTier && !x.done,
                });
            sites.IndexBuildings();
            foreach (var b in sites.List) if (b.T == "shipyard" || b.T == "boats") b.Rot = sites.YardRot(b.I, b.J);   // addBuildingMesh: b.rot = yardRot (steps U85, U98)

            var st = works.Stock;
            st.Wood = Math.Max(0, s.wood); st.Stone = Math.Max(0, s.stone); st.Food = Math.Max(0, s.food); st.Planks = Math.Max(0, s.planks);
            st.Coins=s.campaignRevision>=455 ? Math.Max(0,s.coins) : 18;
            st.Amber=s.amberSet ? Math.Max(0,s.amber) : AmberShop.StartAmber; st.StarterBought=s.starter; st.GiftDay=s.giftDay;   // step U509: older saves start with the new-game amount
            sites.Campaign.FestivalHeld=s.festivalHeld; sites.Campaign.Places?.Load(s); sites.Campaign.Letters?.Load(s);
            sites.Campaign.Stage=Math.Max(0,Math.Min(4,s.chapter)); sites.Campaign.Discoveries=s.wonders&7;
            if(land.ArtRevision>=455 && s.campaignRevision<455)
            {
                // Add new coastal cells only where an earlier save still has the original terrain and no player works.
                var edits = land.PreviousCells;
                var natural = land.CoastObjects;
                for (int k = 0; k + 1 < edits.Length; k += 2)
                {
                    int c = edits[k], props = 2*k;
                    if (props+3 >= natural.Length || land.Heights[c] != edits[k+1] ||
                        land.Obj[c] != natural[props] || land.Rock[c] != natural[props+2] ||
                        folk.Mark[c] != 0 || land.Secret[c] != 0 || land.Path[c] != 0 || land.Bld[c] != 0 ||
                        land.BridgeAt[c] != 0 || land.BridgeEnd[c] != 0 || land.StairCell[c] != 0) continue;
                    land.SetLevel(c, lands.BaseH[c]); land.CurY[c] = land.TgtY[c];
                    land.Obj[c] = (byte)natural[props+1];
                    land.Rock[c] = (byte)natural[props+3];
                }
            }
            st.Seals = Math.Max(0, s.seals);
            sites.AdsDay = s.adsDay; sites.AdsUsed = s.adsUsed; sites.OutputBoostUntil = s.boostUntil;   // steps U499, U501
            sites.BankSince = sites.WorksAs("portbank") ? (s.bankSince > 0 ? s.bankSince : sites.NowSeconds()) : 0;
            st.Furn = Math.Max(0, s.fu); st.Cloth = Math.Max(0, s.cl);
            lands.Found = s.found; lands.FoundC = s.fc; lands.FoundD = s.f4;
            int fx = s.fx & 510;
            for (int k = 1; k < lands.Open.Length; k++) lands.Open[k] = (fx >> k & 1) != 0;
            works.DidEarth = s.didEarth;

            var workers = new int[s.b.Length];
            for (int k = 0; k < workers.Length; k++) workers[k] = Math.Max(0, s.b[k].workers);
            folk.Restore(Math.Min(Math.Max(s.pop, Folk.START_FOLK), land.ArtRevision >= 455 ? MANY : MaxPop), s.rg, workers);
            folk.ChronKeys.Clear();
            if (s.lk != null) foreach (var k in s.lk) if (!string.IsNullOrEmpty(k)) folk.ChronKeys.Add(k);
            if (s.homes != null)
                for (int k = 0; k < s.homes.Length && k < folk.People.Count; k++)
                    if (!string.IsNullOrEmpty(s.homes[k])) folk.Homes[k] = s.homes[k];
            if (folk.Bay != null)
            {
                ApplyBay(s.bay, folk.Bay, n);
                if (sites.WorksAs("quarry") || st.Stone > 0) folk.Bay.Stones = true;   // load(): bay.stones
                foreach (var b in sites.List) if (b.T == "house" && b.Done && b.Lvl >= 2) folk.Bay.Licensed.Add(b.Style ?? "cottage");   // and bay.licensed (step U100)
            }
            var jr = folk.Journal;
            if (jr != null)
            {
                for (int k = 0; k < jr.GDone.Length; k++) jr.GDone[k] = s.gd != null && k < s.gd.Length && s.gd[k] != 0;
                for (int k = 0; k < jr.DDone.Length; k++) jr.DDone[k] = s.dd != null && k < s.dd.Length && s.dd[k] != 0;
                jr.PlayT = Math.Max(0, s.pt);
                for (int q = 0; q < 5; q++) { jr.Finds[q] = s.fd != null && q < s.fd.Length ? s.fd[q] & 15 : 0; jr.FindP[q] = 0; }
            }
            var rr = sites.Reach();
            foreach (var b in sites.List) if (Construction.Stilt(b)) b.Rot = sites.StiltRot(b.I, b.J, rr);   // addBuildingMesh: b.rot = stiltShore117(b).angle (step U101)
            land.ObjVersion++;
            return true;
        }

        static void Cells(int[] src, byte[] dst)
        {
            Array.Clear(dst, 0, dst.Length);
            if (src != null) foreach (int c in src) if (c >= 0 && c < dst.Length) dst[c] = 1;
        }
    }
}
