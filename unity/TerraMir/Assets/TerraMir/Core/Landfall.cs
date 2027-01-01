// Step U1202: how newcomers arrive. On the page a new resident stands by the hall all of a sudden. Here a boat under sail (Core/Ferryboat) brings them: up to three at a time, each with a suitcase or a bag. It runs
// up on the shore nearest to the hall by foot, they step over the bow and leap ashore, somebody who is free comes to the beach and waves, then all walk to the hall together. The boat backs off, turns about and
// sails away; whoever is to come meanwhile waits for its next trip. A newcomer belongs to the settlement from the moment the boat is announced (Folk.Arrivals); only the place where it first stands is another.
// Where there is no shore a boat can reach (a pond, a wall of rock round the land) it is as before.
// Step U1203: a new game begins with it. Until now its first five stood about the hall as if they had always been there; now they come over the sea, all five in one boat, and walk up to it with their things
// (Runtime/LandingPanel shows it).
// Step U1204: whoever has a room in a house carries the things straight there, looks at the new home and waves; only who has none goes to the hall. In the evening a lantern burns at the stern.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Landfall : ResidentScene
    {
        public const int SEATS = 3, CREW = 5;                                                   // who comes with it, and the first of all
        public const double SPEED = 1.25, LANE = 12, LEAST = 5.5, REACH = 24, PREEN = 2.4;       // cells a second; the longest and the shortest way over the water; how far from the hall it lands; how long they stand by the hall
        const double DRAUGHT = .060, NOSE = .840, BAG = .90;                                   // how deep the model's origin lies in the water; from the boat's middle to where it touches the ground; the size of the luggage
        static readonly double[][] SEAT = { new[] { -.115, .075, -.110 }, new[] { .115, .075, -.110 }, new[] { 0, .075, .150 } }, STOWED = { new[] { -.130, .176, .285 }, new[] { .130, .176, .285 }, new[] { 0, .176, -.265 } };
        // the first five: two on each bench, the last stands by the mast and looks out; their things in two heaps
        static readonly double[][] FIVE = { new[] { -.115, .075, -.110 }, new[] { .115, .075, -.110 }, new[] { -.108, .075, .150 }, new[] { .108, .075, .150 }, new[] { -.095, .062, .300 } }, HEAPS = { new[] { .125, .176, .285 }, new[] { .010, .176, -.265 }, new[] { .120, .300, .287 }, new[] { -.005, .300, -.262 }, new[] { 0, .176, .285 } };
        double[] Seat(int k) => First ? FIVE[k] : SEAT[k]; double[] Stow(int k) => First ? HEAPS[k] : STOWED[k];

        public sealed class Rider { public Folk.Person F; public string Bag, St = "aboard"; public double T, X0, Y0, Z0; public int Seat, Goal = -1; public Building House; }
        public readonly List<Rider> Riders = new List<Rider>();                                 // aboard, stepping out, walking to the hall
        public readonly List<Folk.Person> Waiting = new List<Folk.Person>();                    // for the next trip
        public readonly Part Hull, Prow, Sail, Man, Case, Carpet, Lamp, Flame; public readonly Light Glow, Pool;
        public Func<Folk.Person, Building> Home;                                                 // where somebody lives (Core/HomeWalks), null: nobody asks
        public string Message = "";                                                              // what was said of the last boat
        public Action<double, double> Ripple;
        public double Bx, By, Bz, Yaw, Boom, Heel, K, S, Far;                                    // the boat; how far it is from its landing, how far it goes out
        public Func<bool> Taken;                                                                 // step U1257: the player is out with the boat; whoever wants to come waits for it
        public string Boat = "";                                                                 // "", come, land, back, turn, leave
        public int Trips;
        double dx, dz, wx, wz, gx, gz, rip, turnT, out0, metT, ready; bool met; List<int> way; readonly double[] M = new double[16];

        public Ownboat Craft;                                                                    // step U1256: the player's boat; null on the page
        protected override string Hook => "landfall";
        public Landfall(LandShape land, Lands lands, Construction sites, Folk folk) : base(land, lands, sites, folk, 1202)
        {
            Hull = NewPart("own_ferry_hull", 1, true); Prow = NewPart(Figureheads.Model(0), 1, true); Sail = NewPart("own_ferry_sail", 1, true); Man = NewPart("own_ferry_man", 1, true); Case = NewPart("own_suitcase", SEATS + CREW, true); Carpet = NewPart("own_carpetbag", SEATS + CREW, true); Lamp = NewPart("own_stl_lamp", 1, true); Flame = NewPart("rs_wm_core", 1, false, 0xffd27a); Glow = NewLight(0xffa840, false); Glow.Far = 3.6; Glow.Walks = true; Pool = NewLight(0xffb850, true); X = Z = -1e3;
        }

        // Folk.Arrivals: somebody has just joined; false: no boat can come, it stands by the hall as before
        public bool Expect(Folk.Person f)
        {
            if (Boat == "" && !Berth()) return false; Waiting.Add(f); f.Away = true; f.State = "idle"; f.Next = "idle"; f.Wait = 99; f.Set = true; f.SetX = f.SetZ = 0; if (Boat == "" && Waiting.Count == 1) ready = .4; return true;
        }
        // a new game: its first are aboard, so far from the shore; false: no boat can come, they are by the hall already
        public bool First { get; private set; }
        public bool Begin(double from)
        {
            if (Boat != "" || Riders.Count > 0 || folk.People.Count == 0 || folk.People.Count > CREW || !Berth()) return false; First = true; Waiting.Clear(); Waiting.AddRange(folk.People); SetSail(); S = Math.Min(Far, from); K = 1; gathered = 0; Place(0); foreach (var r in Riders) Steps(r, 0, 0); return true;
        }
        Rider Of(Folk.Person f) { foreach (var r in Riders) if (r.F == f) return r; return null; }
        public override bool Holds(Folk.Person f) => f != null && (f == F || Waiting.Contains(f) || Of(f) != null);
        public override bool Takes(int c) => Boat != "" && c == C;
        public bool Aboard(Folk.Person f) => Waiting.Contains(f) || Of(f) is Rider r && r.St != "walk" && r.St != "there";

        // ---- where the boat lands
        // the ground of a point as it is drawn
        double[] Drawn(double x, double z) => new[] { x + TerraMath.Wdx(x, z), land.StandY(x, z), z + TerraMath.Wdz(x, z) };
        bool Sea(double x, double z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z); if (i < 1 || j < 1 || i > land.W - 2 || j > land.H - 2) return false; int c = land.Idx(i, j);
            return sites.WaterAt(c) && land.Bld[c] == 0 && land.BridgeAt[c] == 0 && land.Obj[c] == 0 && !land.Planked(c) && !lands.Hidden(c) && !Moors(x, z);
        }
        public const double OFFING = 2.6; public Func<double, double, bool> Afloat;            // so far from the middle of a pier and a shipyard, and from where the fishers' boat lies; what else floats at a place (null: nothing)
        bool Moors(double x, double z) { foreach (var q in moors) if (Hyp(x - q[0], z - q[1]) < OFFING) return true; return Afloat != null && Afloat(x, z); }
        readonly List<double[]> moors = new List<double[]>();
        void Look()
        {
            moors.Clear(); foreach (var b in sites.List) if ((b.T == "pier" || b.T == "shipyard") && !b.Ruin) { moors.Add(new[] { b.I + 1.0, b.J + 1.0 }); int q = b.T == "pier" ? sites.PierBerth(b.I, b.J, out _) : -1; if (q >= 0) moors.Add(new[] { q % land.W + .5, q / land.W + .5 }); }
        }
        // from the middle of a cell of the shore in a direction: where the ground goes under water, how far the water is open
        bool Lane(int c, double ux, double uz, out double edge, out double far)
        {
            double x = c % land.W + .5, z = c / land.W + .5; edge = -1; far = 0; for (double s = .10; s <= 1.10; s += .05) if (land.StandY(x + ux * s, z + uz * s) < LandShape.WATER - .035) { edge = s; break; }
            if (edge < 0) return false; double keel = land.StandY(x + ux * (edge + .75), z + uz * (edge + .75)); if (keel > LandShape.WATER - .09) return false;
            for (double s = edge + .35; s <= edge + LANE + 1; s += .5) { double wide = s < edge + .8 ? .30 : .55; if (!Sea(x + ux * s, z + uz * s) || !Sea(x + ux * s - uz * wide, z + uz * s + ux * wide) || !Sea(x + ux * s + uz * wide, z + uz * s - ux * wide)) break; far = s - edge; }
            return far >= LEAST;
        }
        bool Beach(int c) => land.Obj[c] == 0 && land.Bld[c] == 0 && land.Rock[c] == 0 && land.BridgeAt[c] == 0 && land.StairCell[c] == 0 && !lands.Hidden(c) && !land.Planked(c) && folk.Walkable(c) && folk.IsShore(c) && !land.Drowned(c) && land.StandY(c % land.W + .5, c / land.W + .5) < LandShape.WATER + .55;

        int berth = -1; double bux, buz, bedge, bfar;
        // the landing: the one that is nearest to the hall for those who walk, among the first few in a straight line
        public bool Berth()
        {
            Look(); if (berth >= 0 && Beach(berth) && Lane(berth, bux, buz, out double e0, out double f0)) { bedge = e0; bfar = f0; way = folk.PathTo(berth, Door()); if (way != null) return true; }
            berth = -1; int hi = folk.HallI, hj = folk.HallJ, goal = Door(); if (goal < 0) return false; var shore = new List<(double d, int c)>(); int R = (int)REACH;
            for (int j = Math.Max(1, hj - R); j <= Math.Min(land.H - 2, hj + 1 + R); j++) for (int i = Math.Max(1, hi - R); i <= Math.Min(land.W - 2, hi + 1 + R); i++) { int c = land.Idx(i, j); double d = Hyp(i - hi - .5, j - hj - .5); if (d <= REACH && Beach(c)) shore.Add((d, c)); }
            shore.Sort((a, b) => a.d != b.d ? a.d.CompareTo(b.d) : a.c.CompareTo(b.c)); double best = 1e9; int tried = 0;
            foreach (var (d, c) in shore)
            {
                if (d > best || tried >= 10) break; double long_ = 0, ux = 0, uz = 0, edge = 0; for (int k = 0; k < 24; k++) { double a = k * Math.PI / 12; if (Lane(c, Math.Sin(a), Math.Cos(a), out double e, out double f) && f > long_) { long_ = f; ux = Math.Sin(a); uz = Math.Cos(a); edge = e; } }
                if (long_ == 0) continue; var p = folk.PathTo(c, goal); if (p == null) continue; tried++; double cost = p.Count - .4 * long_ + Clutter(c, p); if (cost >= best) continue; best = cost; berth = c; bux = ux; buz = uz; bedge = edge; bfar = long_; way = p;
            }
            return berth >= 0;
        }
        // stones, trees and bushes about the landing and on the first steps from it
        double Clutter(int c, List<int> path)
        {
            double sum = 0; int i0 = c % land.W, j0 = c / land.W; for (int j = j0 - 1; j <= j0 + 1; j++) for (int i = i0 - 1; i <= i0 + 1; i++) if (land.Inb(i, j) && land.Obj[land.Idx(i, j)] != 0) sum += 2; for (int k = 0; k < path.Count && k < 5; k++) if (land.Obj[path[k]] != 0) sum += 2; return sum;
        }
        // a free cell by the hall
        int Door() { folk.HallSpot(1, out double x, out double z); return CellAt(x, z); }
        // where somebody goes from the shore: home, or to the hall
        List<int> Way(Rider r)
        {
            int from = folk.CellOf(r.F); r.House = First ? null : Home?.Invoke(r.F); if (r.House != null && Porch(r.House, from, FARHOME) is List<int> home) { r.Goal = home[home.Count - 1]; return home; }
            r.House = null; r.Goal = First ? Round(CREW - 1 - r.Seat) : Door(); return folk.PathTo(from, r.Goal) ?? folk.PathTo(from, Door());
        }
        // to the free cell nearest to the door of a house that can be reached, not where another of them goes
        const int FARHOME = 70; List<int> Porch(Building b, int from, int most)
        {
            var all = new List<(double d, int c)>(); for (int j = b.J - 1; j <= b.J + 3; j++) for (int i = b.I - 1; i <= b.I + 2; i++)
            {
                if (!land.Inb(i, j)) continue; int c = land.Idx(i, j); if (!folk.Walkable(c) || land.Bld[c] != 0 || land.Obj[c] != 0 || land.Rock[c] != 0 || lands.Hidden(c) || Riders.Exists(r => r.Goal == c) || Math.Abs(land.StandY(i + .5, j + .5) - land.StandY(b.I + 1, b.J + 1)) > .5) continue; all.Add((Hyp(i + .5 - b.I - 1, j + .5 - b.J - 2.6), c));
            }
            all.Sort((q, r) => q.d != r.d ? q.d.CompareTo(r.d) : q.c.CompareTo(r.c)); for (int k = 0; k < all.Count && k < 4; k++) if (folk.PathTo(from, all[k].c, most) is List<int> p && p.Count > 0 && p[p.Count - 1] == all[k].c) return p; return null;
        }

        // the k-th of the free cells before the hall, where its fire burns: there the first five stand together
        int Round(int k)
        {
            var all = new List<(double d, int c)>(); double y0 = land.StandY(folk.HallI + 1, folk.HallJ + 1), x0 = folk.HallI + 3.1, z0 = folk.HallJ + 2.3;
            for (int j = folk.HallJ; j <= folk.HallJ + 5; j++) for (int i = folk.HallI - 1; i <= folk.HallI + 6; i++) { if (!land.Inb(i, j)) continue; int c = land.Idx(i, j); if (folk.Walkable(c) && land.Bld[c] == 0 && land.Obj[c] == 0 && land.Rock[c] == 0 && Math.Abs(land.StandY(i + .5, j + .5) - y0) < .2) all.Add((Hyp(i + .5 - x0, j + .5 - z0), c)); }
            if (all.Count < CREW) return Door(); all.Sort((q, r) => q.d != r.d ? q.d.CompareTo(r.d) : q.c.CompareTo(r.c)); return all[k].c;
        }

        // ---- the boat
        void SetSail()
        {
            Boat = "come"; Trips++; int n = Math.Min(First ? CREW : SEATS, Waiting.Count); C = berth; dx = bux; dz = buz; Far = bfar; S = Far; double x = berth % land.W + .5, z = berth / land.W + .5; var w = Drawn(x + dx * bedge, z + dz * bedge); wx = w[0]; wz = w[2]; double g = Math.Max(0, bedge - .50); gx = x + dx * g; gz = z + dz * g;
            X = x; Z = z; Yaw = Math.Atan2(-dx, -dz); K = 0; Boom = .3; Heel = 0; U = 0; met = false; metT = 0; Place(0);
            if (Home != null) sites.Settle(); var names = new List<string>(); for (int k = 0; k < n; k++) { var f = Waiting[k]; f.Away = false; int who = folk.People.IndexOf(f); Riders.Add(new Rider { F = f, Seat = k, Bag = who % 2 == 0 ? "case" : "carpet" }); names.Add(Folk.Name(who)); }
            Waiting.RemoveRange(0, n); Message = n == 1 ? "К острову плывёт новый житель: " + names[0] : "К острову плывут новые жители: " + string.Join(", ", names); if (Craft != null && Craft.Own) Message = "На лодке " + Craft.Called + (n == 1 ? " плывёт новый житель: " + names[0] : " плывут новые жители: " + string.Join(", ", names)); if (First) Message = ""; else Say(Message);
            // who meets them
            F = null; Arr = false; W = 0; if (!First && Nearest(X, Z, 16, false) is Folk.Person host && Stand() is int at && at >= 0 && WayTo(host, at) is List<int> path) { F = host; folk.Send(host, path, Hook); }
        }
        // beside the landing, for whoever meets them
        int Stand()
        {
            int best = -1; double least = 1e9; int i0 = C % land.W, j0 = C / land.W; for (int j = j0 - 1; j <= j0 + 1; j++) for (int i = i0 - 1; i <= i0 + 1; i++) { if (!land.Inb(i, j)) continue; int c = land.Idx(i, j); if (c == C || !folk.Walkable(c) || land.Bld[c] != 0 || land.Obj[c] != 0 || land.Rock[c] != 0 || land.Drowned(c) || !folk.CanStep(C, c)) continue; double q = (i - i0) * dx + (j - j0) * dz; if (q < least) { least = q; best = c; } }
            return best;
        }
        // the frame of the boat S from its landing
        void Place(double t)
        {
            double bob = Reduced || Boat == "land" ? 0 : Math.Sin(t * 1.7 + Trips) * .014 * Math.Min(1, S), up = .040 * SStep(.35, 0, S) * (Boat == "come" || Boat == "land" || Boat == "back" ? 1 : 0), roll = Boat == "land" ? 0 : Heel + (Reduced ? 0 : Math.Sin(t * 1.1) * .018);
            Bx = wx + dx * (NOSE + S); Bz = wz + dz * (NOSE + S); By = WaterY() - DRAUGHT + bob + up * .5; M4.Yxz(Bx, By, Bz, -up + (Reduced ? 0 : Math.Sin(t * 1.3) * .018 * Math.Min(1, S)), Yaw, roll, Math.Max(.001, K), M);
        }
        static readonly double[] LANTERN = { Skiffs.FERRYLAMP[0], Skiffs.FERRYLAMP[1], Skiffs.FERRYLAMP[2] };
        double[] On(double x, double y, double z) => At(M, x, y, z);

        public override void Update(double dt, double t)
        {
            Hide(); U += dt; if (First) gathered = Riders.Count > 0 && Riders.TrueForAll(r => r.St == "there") ? gathered + dt : 0; foreach (var f in Waiting) { f.Wait = 99; f.Away = true; if (Boat != "") { f.X = Bx; f.Z = Bz; } }
            Waiting.RemoveAll(f => !folk.People.Contains(f)); Riders.RemoveAll(r => !folk.People.Contains(r.F));
            if (Boat == "")
            {
                if (Waiting.Count > 0 && !(Taken != null && Taken()) && (ready -= dt) <= 0) { if (Berth()) SetSail(); else { foreach (var f in Waiting) Beside(f); Waiting.Clear(); } }
                if (Boat == "" && Riders.Count == 0 && F == null) { St = "off"; First = false; return; }
            }
            if (Boat != "") Sails(dt, t); Meets(dt, t); foreach (var r in Riders) Steps(r, dt, t); Riders.RemoveAll(r => r.St == "home"); St = Boat != "" ? Boat : "walk"; Shows(t);
        }
        // the shore is gone while they waited: by the hall, as on the page
        void Beside(Folk.Person f) { folk.HallSpot(folk.People.IndexOf(f) * 3 + 1, out double x, out double z); f.X = x; f.Z = z; f.Away = f.Set = false; f.SitY = 0; f.Wait = .3; }

        void Sails(double dt, double t)
        {
            double v = SPEED * (Reduced ? .8 : 1), wind = WindA() - Yaw, rel = Math.Atan2(Math.Sin(wind), Math.Cos(wind)), off = Math.PI - Math.Abs(rel), side = rel >= 0 ? 1 : -1; bool slack = Boat == "land" || Boat == "back" || Boat == "come" && S < 1.2;
            double boom = slack ? -side * (.95 + .16 * Math.Sin(t * 2.1)) : -side * (.25 + off * .30), heel = slack ? 0 : -side * Math.Sin(Math.Min(off, Math.PI - .3)) * (.030 + Wind * .070); Boom += (boom - Boom) * Math.Min(1, dt * 1.6); Heel += (heel - Heel) * Math.Min(1, dt * 1.4);
            switch (Boat)
            {
                case "come": S -= v * Math.Min(1, .16 + S / 1.7) * dt; K = Math.Min(1, K + dt / 1.1); Yaw = Math.Atan2(-dx, -dz) + (Reduced ? 0 : .05 * Math.Sin(t * .6) * Math.Min(1, S / 3)); if (S <= .01) { S = 0; Boat = "land"; U = 0; Hiss(900, 300, .7, .012, 1.2); Beep(1318, .7, .012, "sine"); Beep(1318, .7, .010, "sine", 0, .32); } break;
                case "land": if (Riders.TrueForAll(r => r.St == "walk" || r.St == "there") && (out0 += dt) > .9) { out0 = 0; Boat = "back"; U = 0; Hiss(400, 800, .6, .008, 1.2); } break;
                case "back": S += Math.Min(.75, .15 + U * .5) * dt; if (S >= 1.35) { Boat = "turn"; turnT = 0; } break;
                case "turn": { double was = SStep(0, 1, turnT / 3.4); turnT += dt; double now = SStep(0, 1, turnT / 3.4); Yaw += Math.PI * (now - was); S += .30 * dt; if (turnT >= 3.4) { Boat = "leave"; Yaw = Math.Atan2(dx, dz); U = 0; } break; }
                case "leave": S += v * Math.Min(1, .25 + U / 1.8) * dt; if (S > Far - 1.6) K = Math.Max(0, (Far + .2 - S) / 1.8); if (S >= Far) { Boat = ""; ready = .5; First = false; } break;
            }
            Place(t); if (K > .5 && Boat != "land" && (rip -= dt) <= 0) { rip = .42; double aft = Boat == "back" ? .7 : -.7; Ripple?.Invoke(Bx + Math.Sin(Yaw) * aft, Bz + Math.Cos(Yaw) * aft); }
        }

        // ---- those who came
        void Set(Folk.Person f, double[] p, double yaw) { f.State = "idle"; f.Next = "idle"; f.Wait = 99; f.Set = true; f.SetX = f.SetZ = 0; f.DX = f.DZ = f.DY = 0; f.X = p[0]; f.Z = p[2]; f.SitY = p[1] - land.StandY(f.X, f.Z); f.Y = p[1]; f.Rot = yaw; }
        void Steps(Rider r, double dt, double t)
        {
            var f = r.F; r.T += dt; double[] seat = Seat(r.Seat), floor = { seat[0] * 1.1, .062, seat[2] + .06 }, deck = { 0, .278, .700 };
            switch (r.St)
            {
                case "aboard": Set(f, On(seat[0], seat[1], seat[2]), Yaw); f.RotX = 0; f.RotZ = Heel; if (Boat == "land" && U > (First ? .45 + (CREW - 1 - r.Seat) * .95 : .5 + r.Seat * 1.15)) { r.St = "up"; r.T = 0; } break;
                case "up":
                {
                    double u = r.T / 1.25, a = SStep(0, .25, u), b = SStep(.25, 1, u), hop = Math.Abs(Math.Sin(b * Math.PI * 3)) * .022; f.RotZ = 0; var p = Lerp(Lerp(seat, floor, a), deck, b); p[1] += hop + .05 * Math.Sin(Math.PI * b); Set(f, On(p[0], p[1], p[2]), Yaw); if (u >= 1) { r.St = "leap"; r.T = 0; r.X0 = f.X; r.Z0 = f.Z; r.Y0 = f.SitY + land.StandY(f.X, f.Z); } break;
                }
                case "leap":
                {
                    double u = Math.Min(1, r.T / .48), side = (r.Seat % 3 - 1) * .20; double tx = gx - dz * side, tz = gz + dx * side; if (CellAt(tx, tz) != C) { tx = gx; tz = gz; } var g = Drawn(tx, tz); var p = Lerp(new[] { r.X0, r.Y0, r.Z0 }, g, u); p[1] += .13 * Math.Sin(Math.PI * u); Set(f, p, Yaw);
                    if (u >= 1) { f.Set = false; f.X = tx; f.Z = tz; f.SitY = 0; Hiss(1400, 500, .16, .010, 1.5); r.St = "ashore"; r.T = 0; } break;
                }
                case "ashore": f.Wait = 99; if (r.T > .55) { r.St = "walk"; r.T = 0; var path = Way(r); if (path == null || path.Count == 0) { r.St = "there"; } else folk.Send(f, path, Hook); } break;
                case "walk": if (f.Next != Hook) { r.St = "there"; r.T = PREEN - .4; } break;
                case "there": f.Wait = 99; if (First) { Gather(f, dt); if (gathered < CHEER && r.T < 12) break; } if (r.House != null) { double to = Math.Atan2(r.House.I + 1 - f.X, r.House.J + 1 - f.Z); if (r.T > ADMIRES) to = Math.Atan2(F != null && Arr ? F.X - f.X : -Math.Sin(to), F != null && Arr ? F.Z - f.Z : -Math.Cos(to)); f.Rot += Wrap(to - f.Rot) * Math.Min(1, dt * 6); if (r.T < HOMED) break; } if (First || r.T > PREEN) { r.St = "home"; f.Wait = .2; f.Next = "idle"; } break;
            }
        }
        // the first five wait for each other by the hall and turn to one another; gathered: how long all of them are there
        public const double CHEER = 2.6, ADMIRES = 1.9, HOMED = 4.2; double gathered; public double Gathered => gathered;
        void Gather(Folk.Person f, double dt)
        {
            double x = 0, z = 0; int n = 0; foreach (var r in Riders) if (r.F != f) { x += r.F.X; z += r.F.Z; n++; } if (n > 0 && Hyp(x / n - f.X, z / n - f.Z) > .2) f.Rot += Wrap(Math.Atan2(x / n - f.X, z / n - f.Z) - f.Rot) * Math.Min(1, dt * 5);
        }
        public override bool Arrive(Folk.Person f)
        {
            if (f.Next != Hook) return false; f.State = "idle"; f.Next = "idle"; f.Wait = 99; if (Of(f) is Rider r) { r.St = "there"; r.T = 0; } else if (f == F) Arr = true; return true;
        }

        // whoever meets them stands on the beach and waves, then goes with them
        void Meets(double dt, double t)
        {
            if (F == null) return; if (Gone) { F = null; return; } W += dt; bool all = Riders.TrueForAll(r => r.St == "walk" || r.St == "there") && Boat != "come";
            if (!Arr) { if (F.Next != Hook || W > 40 || all && !met) { if (F.Next == Hook) Free(.2, .6); F = null; } return; }
            F.Wait = 99; double x = Bx, z = Bz; if (Boat != "come") foreach (var r in Riders) if (r.St == "ashore" || r.St == "leap" || r.St == "up") { x = r.F.X; z = r.F.Z; } if (!met) { F.Rot += Wrap(Math.Atan2(x - F.X, z - F.Z) - F.Rot) * Math.Min(1, dt * 6); if (all && (metT += dt) > .7) { met = true; Arr = false; W = 0; var path = Riders.Find(r => r.House != null) is Rider lead ? Porch(lead.House, folk.CellOf(F), FARHOME) : folk.PathTo(folk.CellOf(F), Door()); if (path == null || path.Count == 0) { Free(.2, .6); F = null; } else folk.Send(F, path, Hook); } return; }
            // before the new home with them, until they have looked at it
            if (W < 30 && Riders.Find(r => r.House != null && (r.St == "walk" || r.St == "there")) is Rider last) { F.Rot += Wrap(Math.Atan2(last.F.X - F.X, last.F.Z - F.Z) - F.Rot) * Math.Min(1, dt * 5); return; }
            Free(.4, 1); F = null;
        }

        // the card of a resident
        public string Says(Folk.Person f)
        {
            if (Waiting.Contains(f)) return "ждёт лодку, чтобы приплыть на остров"; if (f == F) return met ? "провожает новосёлов" : f.State == "walk" ? "идёт встречать лодку" : "встречает новосёлов";
            var r = Of(f); return r == null ? null : r.St == "aboard" ? Boat == "land" ? "собирается сойти на берег" : "плывёт к острову" : r.St == "up" || r.St == "leap" ? "сходит на берег" : r.St == "there" ? r.House != null ? "любуется новым домом" : "здоровается с соседями" : r.House != null ? "несёт вещи в новый дом" : "идёт с вещами в поселение";
        }

        // Runtime/FolkView: how they sit, stand and wave
        public void Pose(Folk.Person f, ref Figure.Stance stance, ref Figure.Hands hands)
        {
            if (f.State == "walk") return; stance = Figure.Stance.Stand; hands = Figure.Hands.Down;
            if (f == F) { if (Arr && !met && (Boat == "land" || S < 7) || Arr && met && Riders.Exists(r => r.St == "there" && r.T > ADMIRES * .5)) hands = Figure.Hands.Wave; return; }
            if (Of(f) is Rider r) { if (r.St == "aboard") { bool stands = First && r.Seat == CREW - 1; stance = stands ? Figure.Stance.Stand : Figure.Stance.Sit; hands = r.Seat == 0 && S < 4 && S > .3 ? Figure.Hands.Wave : stands ? S < 6 && S > .3 ? Figure.Hands.Up : Figure.Hands.Down : Figure.Hands.Knees; } else if (r.St == "there" && r.T > .4) hands = r.House != null ? r.T < ADMIRES ? Figure.Hands.Up : Figure.Hands.Wave : First ? gathered <= 0 ? r.T < 2 ? Figure.Hands.Wave : Figure.Hands.Down : Figure.Hands.Up : Figure.Hands.Wave; }
        }
        public bool Carries(Folk.Person f) => Of(f) is Rider r && (r.St == "up" || r.St == "leap" || r.St == "ashore" || r.St == "walk");

        void Shows(double t)
        {
            if (Craft != null) { Hull.Mesh = Craft.Dressed ? Craft.Hullmodel : "own_ferry_hull"; Sail.Mesh = Craft.Dressed ? Ownboat.BOOM : "own_ferry_sail"; } if (Boat != "") { Hull.Add(M); if (Craft != null && Craft.Dressed && Craft.Prow >= 0) { Prow.Mesh = Figureheads.Model(Craft.Prow); Prow.Add(M); } Man.Put(M, M4.T(Skiffs.FERRYMANS[0], Skiffs.FERRYMANS[1], Skiffs.FERRYMANS[2])); Sail.Put(M, M4.T(0, 0, Skiffs.FERRYMAST - .008), M4.RY(Boom + (Reduced ? 0 : Math.Sin(t * 2.3) * .02))); }
            bool lit = Boat != "" && EveNow > .30 && K > .5; Glow.On = Pool.On = lit; if (Boat != "")
            {
                var at = On(LANTERN[0], LANTERN[1], LANTERN[2]); double swing = Reduced ? 0 : Math.Sin(t * 2.6) * .10; Lamp.Add(M4.Yxz(at[0], at[1], at[2], 0, Yaw, swing, Math.Max(.001, K * 1.15), Lamp.Next())); if (lit) { Flame.Add(Lamp.M[0]); double e = Evening.Sstep(.30, .55, EveNow); var over = On(LANTERN[0], 0, LANTERN[2] - .20); Glow.X = at[0]; Glow.Y = at[1] - .06; Glow.Z = at[2]; Glow.Size = .85; Glow.Alpha = .45 * e; Glow.Power = 1.5 * e; Pool.X = over[0]; Pool.Y = WaterY() + .012; Pool.Z = over[2]; Pool.Ry = Yaw; Pool.Wide = .8; Pool.Long = 1.5; Pool.Alpha = .32 * e; }
            }
            foreach (var r in Riders)
            {
                var part = r.Bag == "case" ? Case : Carpet; if (r.St == "aboard") { var s = Stow(r.Seat); part.Put(M, M4.T(s[0], s[1], s[2]), M4.S(BAG, BAG, BAG)); continue; }
                Folk.Drawn(r.F, out double x, out double y, out double z); bool down = r.St == "there"; double k = down ? BAG * Math.Min(1, ((First ? CHEER - gathered : r.House != null ? HOMED - r.T : PREEN - r.T)) / .5) : BAG; if (k <= .01) continue;
                part.Put(M4.T(x, y, z), M4.RY(r.F.Rot), M4.T(-.128, down ? .136 * k : .150, .012), M4.RY(Math.PI / 2), M4.S(k, k, k));
            }
        }
    }
}
