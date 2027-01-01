// Step U1256: where the player's boat (Core/Ownboat) lies between its trips: at anchor on open water near the pier, or else near the boat station or the shipyard, off the ways of the ships and away from the buoys and the rowing boats. It
// rocks, the wind plays with the sail, in the evening its lantern burns. When the newcomers are on their way (Core/Landfall) or neighbours go for a trip (Core/Cruise), it is this boat that sails, and the anchorage is empty. The side from
// which there is water under the eye is the one it turns its sail to. When the player gives it another sail, the old one comes down and the new one goes up.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Boatberth : ResidentScene
    {
        public static readonly string[] KINDS = { "pier", "boats", "shipyard" };
        public readonly Ownboat Craft; public readonly Part Hull, Prow, Sail, Rope, Lamp, Flame; public readonly Light Glow, Pool;
        public Func<bool> Away = () => false;                        // it is under way
        public Func<IEnumerable<List<int>>> Ways = () => null;       // where the ships go: cells
        public Func<List<double[]>> Posts = () => null;              // what else floats at anchor: x, z, how far one keeps off
        public Func<string, bool> Ready = cloth => true;             // the painting of a new sail is done
        public Action<double, double> Ripple;

        public Building Quay { get; private set; }                   // by what it lies; null: there is no place for it
        public double Px { get; private set; } public double Pz { get; private set; }      // the anchorage, not warped
        public double Bx, By, Bz, Yaw, Boom, Side, K; public bool Watched;      // Side: from there one looks at it best; K: 0 … 1, it is there
        public double Hoist { get; private set; } = 1; public string Cloth { get; private set; }      // how far the sail is up; which one hangs there
        double turn, rocks, rip, look, wx, wz; string has = null; bool moves, seen; readonly double[] M = new double[16];

        public const double KEEP = 1.15, REACH = 9.5, QUAY = 2.7, WAY = 1.55, DRAUGHT = .035; const double LOWERS = .32, HOISTS = .75, LEAST = .10;

        protected override string Hook => "boatberth";
        public Boatberth(LandShape land, Lands lands, Construction sites, Folk folk, Ownboat craft) : base(land, lands, sites, folk, 1256)
        {
            Craft = craft; Cloth = craft.Sailcloth; Hull = NewPart(craft.Hullmodel, 1, true); Prow = NewPart(Figureheads.Model(0), 1, true); Sail = NewPart(Ownboat.BOOM, 1, true); Rope = NewPart("own_boat_rope", 1, false); Lamp = NewPart("own_stl_lamp", 1, true); Flame = NewPart("rs_wm_core", 1, false, 0xffd27a); Glow = NewLight(0xffa840, false); Glow.Far = 3.2; Pool = NewLight(0xffb850, true); X = Z = -1e3;
        }
        public override bool Takes(int c) => false;
        public override bool Holds(Folk.Person f) => false;
        public bool Here => Quay != null && K > .5;
        // nobody rows over that cell
        public bool Kept(int c) => Quay != null && Hyp(c % land.W + .5 - Px, c / land.W + .5 - Pz) < KEEP + .35;

        // ---- the anchorage
        bool Open(double x, double z) { int i = (int)Math.Floor(x), j = (int)Math.Floor(z); return land.Inb(i, j) && Open(land.Idx(i, j)); }
        bool Open(int c) => sites.Navigable(c) && land.Obj[c] == 0 && !land.Planked(c);
        // open and deep enough all round
        bool Lies(double x, double z)
        {
            if (!Open(x, z) || land.StandY(x, z) > WaterY() - .09) return false; for (int k = 0; k < 12; k++) { double a = k * Math.PI / 6, sx = Math.Sin(a), cz = Math.Cos(a); if (!Open(x + sx * KEEP, z + cz * KEEP) || land.StandY(x + sx * .8, z + cz * .8) > WaterY() - .07) return false; } return true;
        }
        static readonly double[] EYES = { 1.6, 2.4, 3.2, 4.0, 4.8 };
        // from which side there is the most water under the eye; what it costs there. South, where the map is seen from, before the others
        double Looks(double x, double z, out double side)
        {
            double least = 1e9; side = 0; for (int k = 0; k < 16; k++) { double a = (k % 2 == 0 ? k / 2 : -(k + 1) / 2) * Math.PI / 8, cost = .16 * Math.Abs(a); foreach (double d in EYES) if (!Open(x + Math.Sin(a) * d, z + Math.Cos(a) * d)) cost += .5; if (cost < least - 1e-9) { least = cost; side = a; } } return least;
        }
        string Signature() { int n = 0; foreach (var b in sites.List) if (Array.IndexOf(KINDS, b.T) >= 0 && b.Done && !b.Ruin) n = n * 31 + b.I * 7 + b.J; int open = 0; foreach (bool o in lands.Open) open = open * 2 + (o ? 1 : 0); return n + "," + open; }
        // the best place by one of these buildings; null: none
        public Building Find(out double x, out double z, out double side)
        {
            x = z = side = 0; var busy = new List<double[]>(); foreach (var b in sites.List) if ((b.T == "pier" || b.T == "shipyard") && !b.Ruin) { busy.Add(new[] { b.I + 1.0, b.J + 1.0, QUAY }); int q = b.T == "pier" ? sites.PierBerth(b.I, b.J, out _) : -1; if (q >= 0) busy.Add(new[] { q % land.W + .5, q / land.W + .5, QUAY }); } if (Posts() is List<double[]> posts) foreach (var p in posts) busy.Add(new[] { p[0], p[1], p[2] + KEEP });
            var ways = new List<int>(); if (Ways() is IEnumerable<List<int>> all) foreach (var w in all) if (w != null) ways.AddRange(w);
            foreach (string kind in KINDS) foreach (var b in sites.List)
            {
                if (b.T != kind || !b.Done || b.Ruin) continue; double r = Rowing.Rot0(b), fx = b.I + 1 + 2.6 * Math.Sin(r), fz = b.J + 1 + 2.6 * Math.Cos(r), best = 1e9; if (kind == "pier" && sites.PierBerth(b.I, b.J, out _) is int berth && berth >= 0) { fx = berth % land.W + .5; fz = berth / land.W + .5; }
                var near = ways.FindAll(c => Hyp(c % land.W + .5 - fx, c / land.W + .5 - fz) < REACH + 3); for (double dz = -REACH; dz <= REACH; dz += .5) for (double dx = -REACH; dx <= REACH; dx += .5)
                {
                    double d = Hyp(dx, dz), cost = Math.Abs(d - 3) * .30; if (d > REACH || cost >= best) continue; double px = fx + dx, pz = fz + dz; if (!Lies(px, pz) || busy.Exists(q => Hyp(px - q[0], pz - q[1]) < q[2]) || near.Exists(c => Hyp(c % land.W + .5 - px, c / land.W + .5 - pz) < WAY)) continue;
                    cost += Looks(px, pz, out double a); if (cost < best) { best = cost; x = px; z = pz; side = a; }
                }
                if (best < 1e9) return b;
            }
            return null;
        }
        void Look()
        {
            string now = Signature(); if (Quay != null && now == has && sites.List.Contains(Quay) && Lies(Px, Pz)) return; has = now; var b = Find(out double x, out double z, out double side); if (b == null) { moves = Quay != null; if (!moves) return; wx = double.NaN; return; }
            if (Quay != null && Math.Abs(x - Px) + Math.Abs(z - Pz) < .01) { Quay = b; return; } wx = x; wz = z; turn = side; if (Quay == null) { Quay = b; Moor(); if (!seen) K = Away() ? 0 : 1; seen = true; } else { Quay = b; moves = true; }
        }
        void Moor() { Px = wx; Pz = wz; Side = turn; moves = false; X = Px; Z = Pz; Rests(0); }
        // at once, for the tests, the stand and a start of the game
        public bool Settle() { Look(); if (moves) { if (double.IsNaN(wx)) Quay = null; else Moor(); moves = false; } K = Quay != null && !Away() ? 1 : 0; Place(0); return Quay != null; }

        // ---- how it lies
        double Turned => Side - Math.PI / 2 + .20;      // broadside to who looks, the bow a little towards them
        void Rests(double t) { Yaw = Turned + (Reduced ? 0 : .060 * Math.Sin(t * .23) + .025 * Math.Sin(t * .61)); Boom = -.16 + (Reduced ? 0 : .050 * Math.Sin(t * .9) + .020 * Math.Sin(t * 2.3)); }
        void Place(double t)
        {
            Rests(t); Bx = Px + TerraMath.Wdx(Px, Pz); Bz = Pz + TerraMath.Wdz(Px, Pz); double still = Reduced ? 0 : 1, rock = rocks * rocks * Math.Sin(rocks * 9) * .14; By = WaterY() - DRAUGHT + still * Math.Sin(t * 1.7) * .014; M4.Yxz(Bx, By, Bz, still * Math.Sin(t * 1.3) * .018, Yaw, still * Math.Sin(t * 1.1) * .024 + rock, Math.Max(.001, K), M);
        }
        // it rocks: a touch, a new coat
        public void Rock() { rocks = 1; }

        public override void Update(double dt, double t)
        {
            Hide(); Glow.On = Pool.On = false; if ((look -= dt) <= 0) { look = 3; Look(); } if (Quay == null) return; bool there = Watched || !Away() && !moves; K = Math.Max(0, Math.Min(1, K + (there ? dt / .8 : -dt / .5))); rocks = Math.Max(0, rocks - dt / 2.6);
            if (moves && K <= 0) { moves = false; if (double.IsNaN(wx)) { Quay = null; return; } Moor(); }
            if (Cloth != Craft.Sailcloth) { Hoist = Math.Max(LEAST, Hoist - dt / LOWERS); if (Hoist <= LEAST && Ready(Craft.Sailcloth)) { Cloth = Craft.Sailcloth; if (Watched) Hiss(900, 2100, .5, .020, .8); } } else if (Hoist < 1) Hoist = Math.Min(1, Hoist + dt / HOISTS);
            if (K <= 0) return; Place(t); if ((rip -= dt) <= 0) { rip = 2.4 + Rand() * 1.2; Ripple?.Invoke(Bx + Math.Sin(Yaw) * .5, Bz + Math.Cos(Yaw) * .5); } Shows(t);
        }
        void Shows(double t)
        {
            Hull.Mesh = Craft.Hullmodel; Hull.Add(M); if (Craft.Prow >= 0) { Prow.Mesh = Figureheads.Model(Craft.Prow); Prow.Add(M); } Rope.Add(M); Sail.Put(M, M4.T(0, 0, Skiffs.FERRYMAST - .008), M4.RY(Boom)); bool lit = EveNow > .30; double lx = Skiffs.FERRYLAMP[0], ly = Skiffs.FERRYLAMP[1], lz = Skiffs.FERRYLAMP[2]; var at = At(M, lx, ly, lz); Lamp.Add(M4.Yxz(at[0], at[1], at[2], 0, Yaw, Reduced ? 0 : Math.Sin(t * 2.6) * .10, 1.15 * K, Lamp.Next())); if (!lit || K < .5) return;
            Flame.Add(Lamp.M[0]); Glow.On = Pool.On = true; double e = Evening.Sstep(.30, .55, EveNow); var over = At(M, lx, 0, lz - .20); Glow.X = at[0]; Glow.Y = at[1] - .06; Glow.Z = at[2]; Glow.Size = .80; Glow.Alpha = .42 * e; Glow.Power = 1.3 * e; Pool.X = over[0]; Pool.Y = WaterY() + .012; Pool.Z = over[2]; Pool.Ry = Yaw; Pool.Wide = .8; Pool.Long = 1.4; Pool.Alpha = .30 * e;
        }
        // a point of the boat (Ownboat's frame) in the world; of the sail when it hangs there
        public double[] Of(double x, double y, double z) => At(M, x, y, z);
    }
}
