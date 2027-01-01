// Step U1258 «Под своим парусом»: with the own boat (Core/Ownboat) to wherever one likes. It sails to where the finger lies on the water, or by itself to a place that is chosen on the sea chart; where nobody steers, the boatman keeps it off
// the shore. Up to three neighbours come along and tell of what one passes (the tales of Core/Cruise); what has been seen from the boat is drawn on the player's sea chart (Core/Seachart). One stops and looks about. Nothing is paid for it.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed partial class Freesail : Undersail
    {
        public const double SEEN = 9, WITHIN = 7.5, TELLS = 7.5, GAP = 2.4; public const int SEATS = 3;      // as far as one sees from the boat; how far off something is told of; for how long; the silence between two tales
        internal static readonly double[][] SEAT = { new[] { -.115, .075, -.110 }, new[] { .115, .075, -.110 }, new[] { 0, .075, .150 } };
        public readonly Vessel Me; public readonly List<Folk.Person> Guests = new List<Folk.Person>(); public readonly List<Cruise.Sight> Spots = new List<Cruise.Sight>(); public readonly List<double[]> Track = new List<double[]>();      // what there is to see; where one has been on this trip
        public Seachart Chart; public Func<Folk.Person, Building> Home; public Cruise.Sight Now { get; private set; } public bool Halts; public List<double[]> Way { get; private set; } public double Along { get; private set; }
        public int Found { get; private set; } public double Sailed { get; private set; } public bool Steered { get; private set; }      // new places of this trip; how far; the player has steered
        public bool On => St == "sail"; bool[] goal = new bool[0]; int goals, known; double since, eyes, keeps, laps, strays; bool full, held; readonly double[] turns = new double[SEATS];

        protected override string Hook => "freesail";
        public Freesail(LandShape land, Lands lands, Construction sites, Folk folk) : base(land, lands, sites, folk, 1258, 1) { Me = Launch<Vessel>(true); Ware(); Chart = new Seachart(land.W, land.H); }
        public override bool Holds(Folk.Person f) => f != null && Guests.Contains(f);

        // ---- the sea and what one sees from it
        // from this anchorage, with this boat; false: there is no water for it
        public bool Begin(Building quay, double x, double z, Ownboat mine)
        {
            if (On) End(); Survey(); int berth = sea.Berth(x, z); if (berth < 0) return false; if (!sea.Free(x, z)) { x = berth % land.W + .5; z = berth / land.W + .5; } Quay = quay; Me.Craft = mine; Me.Helm = new Helm { X = x, Z = z, Yaw = Outwards(berth, x, z) };
            Settle(); Guests.Clear(); Guests.AddRange(Call(x, z, SEATS)); if (Guests.Count == 0) Guests.AddRange(Called(x, z)); Track.Clear(); Track.Add(new[] { x, z }); Now = null; Way = null; Halts = Steered = held = looks = false; Found = 0; Sailed = since = eyes = keeps = strays = 0; Array.Clear(turns, 0, SEATS); Survey(berth); Look(); full = Share >= 1 && Charted == Count; X = x; Z = z; C = -1; Next("sail", 999); Afloat(Me, 0); Seat(0, 0); return true;
        }
        // the bow points to where it goes out to the far waters
        double Outwards(int berth, double x, double z)
        {
            var prev = new int[land.N]; var cost = sea.From(berth, null, prev); int end = berth; for (int c = 0; c < land.N; c++) if (cost[c] < 1e8 && cost[c] > cost[end]) end = c; var way = new List<int>(); for (int c = end; c >= 0; c = prev[c]) way.Add(c); int at = way[Math.Max(0, way.Count - 6)]; double want = Math.Atan2(at % land.W + .5 - x, at / land.W + .5 - z), yaw = want, top = -1e9; for (int k = -5; k <= 5; k++) { double good = Math.Min(3, Room(x, z, want + k * .2, 3)) - Math.Abs(k) * .12; if (good > top) { top = good; yaw = want + k * .2; } } return Wrap(yaw);
        }
        double Room(double x, double z, double yaw, double most) { double l = .4; while (l < most && sea.Free(x + Math.Sin(yaw) * l, z + Math.Cos(yaw) * l)) l += .4; return l; }
        void Survey(int berth)
        {
            var cost = sea.From(berth, null, null); int w = land.W, h = land.H; var near = new List<int>(); for (int c = 0; c < land.N; c++) if (cost[c] < 1e8 && sea.Near[c] >= 2) near.Add(c); bool Reach(int c) => cost[c] < 1e8 && sea.Near[c] >= 2;
            goal = new bool[land.N]; var disc = Seachart.Disc(SEEN); foreach (int c in near) { int i = c % w, j = c / w; foreach (var (a, b) in disc) if (land.Inb(i + a, j + b)) goal[(j + b) * w + i + a] = true; } goals = known = 0; for (int c = 0; c < land.N; c++) { if (goal[c] && lands.Hidden(c)) goal[c] = false; if (!goal[c]) continue; goals++; if (Chart.Has(c)) known++; }
            Hoards.Rand = Rand; Hoards.Bury(land, lands, sites, folk, cost, (x, z) => land.Inb((int)Math.Floor(x), (int)Math.Floor(z)) && Open(land.Idx((int)Math.Floor(x), (int)Math.Floor(z))));
            Seethe(near);
            // what is seen from some place where the boat gets to, of every kind only the one that is nearest to the water
            Spots.Clear(); var best = new Dictionary<string, (double d, Cruise.Sight p)>(); void Add(Cruise.Sight p)
            {
                int r = (int)p.Far + 1, i0 = (int)p.X, j0 = (int)p.Z; double least = best.TryGetValue(p.Key, out var had) ? had.d : p.Far, had0 = least; for (int j = Math.Max(0, j0 - r); j <= Math.Min(h - 1, j0 + r); j++) for (int i = Math.Max(0, i0 - r); i <= Math.Min(w - 1, i0 + r); i++) { double d = Hyp(i + .5 - p.X, j + .5 - p.Z); if (d < least - 1e-9 && Reach(j * w + i) && Cruise.Clear(land, i + .5, j + .5, p)) least = d; } if (least < had0) best[p.Key] = (least, p);
            }
            foreach (var b in sites.List) if (b.Done && !b.Ruin && Cruise.Tells(b.T) && !lands.Hidden(land.Idx(b.I, b.J))) Add(new Cruise.Sight { Key = b.T, Name = Construction.DisplayName(b), Says = Cruise.Tale(b.T), X = b.I + 1, Y = Evening.Origin(land, b.I, b.J)[1] + .5, Z = b.J + 1, Far = WITHIN, Who = -1 });
            if (land.ArtRevision >= 455) foreach (var m in IslandCampaign.Wonders) if (land.Inb(m.X, m.Z) && !lands.Hidden(land.Idx(m.X, m.Z))) Add(new Cruise.Sight { Key = m.Key, Name = m.Name, Says = sites.Campaign != null && sites.Campaign.Known(Array.IndexOf(IslandCampaign.Wonders, m)) ? m.Story : "Древний памятник. Исследователи ещё не разгадали его.", X = m.X + .5, Y = land.StandY(m.X + .5, m.Z + .5) + .6, Z = m.Z + .5, Far = WITHIN + 1, Who = -1 });
            if (Volcano.On(land) && !lands.Hidden(land.Idx((int)Volcano.X0, (int)Volcano.Z0))) { double top = 0; for (int k = 0; k < 48; k++) top = Math.Max(top, land.StandY(Volcano.X0 + (1 + k % 4) * Math.Sin(k * .7), Volcano.Z0 + (1 + k % 4) * Math.Cos(k * .7))); Add(new Cruise.Sight { Key = "volcano", Name = "Вулкан", Says = "Над кратером курится дымок. Вечером видно, как светится лава.", X = Volcano.X0, Y = top + 1.5, Z = Volcano.Z0, Far = 13, Who = -1 }); }
            foreach (var q in best.Values) Spots.Add(q.p); for (int k = 1; k < Voyage.LANDS.Length; k++) if (lands.LandOpen(k)) foreach (int c in near) if (Coast(k, c % w + .5, c / w + .5) >= 0) { Spots.Add(new Cruise.Sight { Key = "land" + k, Name = Voyage.LANDS[k].Name, Says = Cruise.Shores(k), X = ArchipelagoMap.X(k), Z = ArchipelagoMap.Z(k), Far = WITHIN, Who = -1 }); break; }
            for (int k = 0; k < Guests.Count; k++) if (Home?.Invoke(Guests[k]) is Building own && !Spots.Exists(p => p.Key.StartsWith("home") && p.X == own.I + 1 && p.Z == own.J + 1)) Spots.Add(new Cruise.Sight { Key = "home" + k, Name = "Наш дом", Says = Cruise.HOMELY, X = own.I + 1, Y = Evening.Origin(land, own.I, own.J)[1] + .5, Z = own.J + 1, Far = WITHIN, Who = k });
        }
        // the cell of this land that is nearest to the boat; −1: it is too far
        int Coast(int k, double x, double z) { int best = -1, r = (int)WITHIN; double least = WITHIN - 2; for (int j = Math.Max(0, (int)z - r); j <= Math.Min(land.H - 1, (int)z + r); j++) for (int i = Math.Max(0, (int)x - r); i <= Math.Min(land.W - 1, (int)x + r); i++) { int c = land.Idx(i, j); if (land.Region[c] != k || land.Heights[c] < 2) continue; double d = Hyp(i + .5 - x, j + .5 - z); if (d < least) { least = d; best = c; } } return best; }
        public static bool Charts(Cruise.Sight p) => !p.Key.StartsWith("home");
        public double Share => goals == 0 ? 0 : Math.Min(1, known / (double)goals); public int Count => Spots.FindAll(Charts).Count; public int Charted => Spots.FindAll(p => Charts(p) && Chart.Knows(p.Key)).Count;
        void Look() { foreach (int c in Chart.Look(Me.Helm.X, Me.Helm.Z, SEEN, lands.Hidden)) if (goal[c]) known++; }

        // ---- who steers
        // the player: to where the finger is on the water; null: nobody
        public void Steer(double? x, double? z) { if (!On || Ph != "" || Angled1) return; held = x != null; if (!held) return; Steered = true; bound = null; Way = null; Halts = false; To(Me, x, z); }
        // by itself to this place of the chart; false: no way leads there
        public bool Sails(double x, double z) { if (!On || Ph != "" || Angled1) return false; bound = null; var way = sea.Passage(Me.Helm.X, Me.Helm.Z, x, z); if (way == null || way.Count < 8) return false; Way = way; Along = 0; Halts = false; strays = 0; return true; }
        public double[] Goal => Way?[Way.Count - 1];
        void Follows(double dt)
        {
            var h = Me.Helm; int from = (int)(Along / Seaway.STEP), till = Math.Min(Way.Count - 1, from + 14), best = from; double least = 1e9; for (int k = from; k <= till; k++) { double d = Hyp(Way[k][0] - h.X, Way[k][1] - h.Z); if (d < least - 1e-9) { least = d; best = k; } } Along = best * Seaway.STEP; var p = Way[Math.Min(Way.Count - 1, best + 7)]; h.Goal = Math.Atan2(p[0] - h.X, p[1] - h.Z);
            if (Way.Count - 1 - best < 4) { Way = null; Halts = true; h.Goal = double.NaN; if (bound != null && Slides(bound) && Lands(bound)) return; bound = null; Heard?.Invoke("there"); return; } strays = least > 1.6 || h.V < .15 ? strays + dt : 0; if (strays > 5) { var end = Goal; var b0 = bound; bool goes = Sails(end[0], end[1]); bound = goes ? b0 : null; if (!goes) { Way = null; h.Goal = double.NaN; } }
        }
        // nobody steers: straight on, and round before the shore
        void Keeps(double dt)
        {
            if ((keeps -= dt) > 0) return; keeps = .2; var h = Me.Helm; if (Room(h.X, h.Z, h.Yaw, 3.6) >= 3.4) { h.Goal = double.NaN; return; } double top = -9, to = h.Yaw; for (int k = -8; k <= 8; k++) { double a = h.Yaw + k * .36, good = Room(h.X, h.Z, a, 6) - Math.Abs(k) * .30 + (Math.Abs(Wrap(a - h.Goal)) < .2 ? .5 : 0); if (good > top) { top = good; to = a; } } h.Goal = Wrap(to);
        }

        public override void Update(double dt, double t)
        {
            Hide(); Dark(); if (!On) return; Guests.RemoveAll(f => !folk.People.Contains(f)); U += dt; motes.N = 0; if (Ph != "") { since = 0; Unearths(dt, t); return; } Marks(); since += dt; if (Angled1) { Now = null; since = Math.Min(since, 1); Halts = true; } Seethes(dt); var h = Me.Helm; double wind = WindA(), x = h.X, z = h.Z; if (Halts) h.Goal = double.NaN; else if (Way != null) Follows(dt); else if (!held) Keeps(dt);
            h.Sail(dt, wind, Wind, Free, Halts ? 0 : 1, Watery); h.Trim(dt, wind, Wind, t); double far = Hyp(h.X - x, h.Z - z); Sailed += far; if (Hyp(h.X - Track[Track.Count - 1][0], h.Z - Track[Track.Count - 1][1]) > .7) { Track.Add(new[] { h.X, h.Z }); if (Track.Count > 900) Track.RemoveAt(0); }
            if ((eyes -= dt) <= 0) { eyes = .3; Look(); if (!Angled1) { Hints(); if (!Seen1()) Tells(); } if (!full && Share >= 1 && Charted == Count) { full = true; Heard?.Invoke("full"); } } if (Now != null && (since > TELLS || since > 2 && Hyp(Now.X - h.X, Now.Z - h.Z) > Now.Far + 3)) { Now = null; since = 0; }
            if ((laps -= dt) <= 0) { laps = 1.9 + Rand() * 1.3; Hiss(420 + 160 * Rand(), 260, .8, .004 + .005 * Math.Min(1, h.V), 1.1); } Afloat(Me, t); Seat(dt, t); Shows(Me, true, t); Wakes(dt);
        }
        // one of them has seen something: first what is not on the chart yet, then the nearest
        void Tells()
        {
            if (Now != null || since < (Sailed < 1 ? 5 : GAP)) return; var h = Me.Helm; Cruise.Sight best = null; double least = 1e9; foreach (var p in Spots)
            {
                if (p.Told) continue; double d; if (p.Key.StartsWith("land")) { int c = Coast(p.Key[4] - '0', h.X, h.Z); if (c < 0) continue; d = Hyp(c % land.W + .5 - h.X, c / land.W + .5 - h.Z); } else { d = Hyp(p.X - h.X, p.Z - h.Z); if (d > p.Far || !Cruise.Clear(land, h.X, h.Z, p)) continue; } if (Charts(p) && !Chart.Knows(p.Key)) d -= 20; if (d < least) { least = d; best = p; }
            }
            if (best == null) return; if (best.Key.StartsWith("land")) { int c = Coast(best.Key[4] - '0', h.X, h.Z); best.X = c % land.W + .5; best.Z = c / land.W + .5; best.Y = land.StandY(best.X, best.Z) + .5; } best.Told = true; Now = best; since = 0; if (best.Who < 0) best.Who = Guests.Count == 0 ? -1 : (int)(Rand() * Guests.Count) % Guests.Count; if (Charts(best) && Chart.Enter(best.Key)) { Found++; Heard?.Invoke("place"); } else Heard?.Invoke("sight");
        }
        // enough of a shore is on the chart: a cross appears there
        void Hints() { if (Sailed < 2 || Hoards.Crosses(land, Chart, goal) is not Hoards.Hoard h) return; Now = new Cruise.Sight { Key = "hoard", Name = "Крестик на карте", Says = "Там что-то закопано! Откройте карту и коснитесь крестика", X = h.X, Y = land.StandY(h.X, h.Z), Z = h.Z, Far = 99, Told = true, Who = Guests.Count == 0 ? -1 : (int)(Rand() * Guests.Count) % Guests.Count }; since = 0; Heard?.Invoke("cross"); }
        // everybody is at work: one of them leaves it for the trip
        List<Folk.Person> Called(double x, double z)
        {
            var who = new List<Folk.Person>(); Folk.Person best = null; double least = 1e9; foreach (var f in folk.People) { double d = Hyp(f.X - x, f.Z - z); if (d < least && folk.Spares(f)) { least = d; best = f; } } if (best == null || !folk.Leaves(best)) return who; best.Path = null; best.State = "idle"; best.Next = "idle"; best.Wait = 99; who.Add(best); return who;
        }
        public bool Idle => On && Ph == "" && !Angled1 && Now == null && since > 1.5;      // there is time for somebody else
        public double Bearing(Cruise.Sight p) => Math.Atan2(p.X + TerraMath.Wdx(p.X, p.Z) - Me.Bx, p.Z + TerraMath.Wdz(p.X, p.Z) - Me.Bz);

        // ---- the neighbours on their benches: whoever tells turns to what they tell of, the others look there too
        void Seat(double dt, double t) { for (int k = 0; k < Guests.Count; k++) { if (Angled1 && Guests[k] == Rod.Angler) continue; double look = Angled1 ? Math.Max(-1.25, Math.Min(1.25, Wrap(Rod.Facing - Me.Helm.Yaw))) : Now != null ? Math.Max(-1.15, Math.Min(1.15, Wrap(Bearing(Now) - Me.Helm.Yaw))) * (k == Now.Who ? 1 : .7) : .16 * Math.Sin(t * .31 + k * 2.2); turns[k] += (look - turns[k]) * Math.Min(1, dt * 2.6); Sits(Guests[k], Me, SEAT[k], turns[k]); } }
        public Folk.Person Teller => Now != null && Now.Who >= 0 && Now.Who < Guests.Count ? Guests[Now.Who] : null;
        public string Says(Folk.Person f) => !Guests.Contains(f) ? null : Angled1 ? f == Rod.Angler ? "рыбачит с вашей лодки" : "смотрит на поплавок" : Ph != "" ? f == Guests[0] && Ph == "dig" ? "откапывает клад" : "ищет клад на берегу" : f == Teller ? "рассказывает, что видно с воды" : "плывёт с вами под парусом";
        public void Pose(Folk.Person f, ref Figure.Stance stance, ref Figure.Hands hands)
        {
            if (Rod != null && Rod.Poses(f, ref stance, ref hands)) return; int k = Guests.IndexOf(f); if (Ph != "" && k >= 0 && gs[k] != "aboard") { stance = Figure.Stance.Stand; hands = gs[k] == "there" && (Ph is "figure" or "show" || Ph == "fly" && k != 1) ? Figure.Hands.Up : gs[k] == "there" && k > 0 && Ph == "dig" && Math.Sin(PhT * .9 + k * 2.4) > .3 ? Figure.Hands.Talk : Figure.Hands.Down; return; }
            stance = Figure.Stance.Sit; hands = f == Teller ? since < 1.4 ? Figure.Hands.Wave : Figure.Hands.Talk : Figure.Hands.Knees; }

        // over the stern; where nobody steers, a little towards what is told of; about: how far the player has turned the view while the boat lies still
        public void Eye(double dt, float[] g, double about)
        {
            double on = 0; if (Way != null) { var p = Way[Math.Min(Way.Count - 1, (int)(Along / Seaway.STEP) + 11)]; on = Wrap(Math.Atan2(p[0] - Me.Helm.X, p[1] - Me.Helm.Z) - Me.Helm.Yaw); } double to = about; if (!held && Now != null && Math.Abs(about) < .01) to = Math.Max(-.75, Math.Min(.75, Wrap(Bearing(Now) - Me.Helm.Yaw) * .6)); Stern(Me, on, false, dt, g, to); Beholds(dt, g);
        }

        public void End() { if (!On) return; Rod?.Stop(); Settle(); Ashore(Guests); Guests.Clear(); St = "off"; Quay = null; Now = null; Way = null; Spots.Clear(); Hide(); Dark(); X = Z = -1e3; C = -1; }
    }
}
