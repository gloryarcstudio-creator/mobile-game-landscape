// Step U1233 «Рыбалка с берега»: the same as from the boat (Core/Angling), but on the shore by the fishers' hut, which stands early in the game. Whoever of the residents is nearest and has time casts from the water's edge, where
// there is the most open water; another one sits beside them on a log and looks on, with a basket, the kitten and, in the evening, a lantern on the ground.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Shorecast : Angling
    {
        public const string KIND = "fisher"; const int AWAY = 9, FARTHER = 15; const double LOG = .084;      // how high one sits on the log
        const double AROUND = 45, STANDS = .17, CASTS = 1.5, TALLEST = .62;      // how far from the hut, cells; from how far they are called; so far from the water they stand; so much water there must be before them; how high the shore may be
        readonly Part basket, kitten, lamp, flame, log; readonly Light glow, pool;
        public Func<List<double[]>> Posts; public Building Hut { get; private set; } double px, pz, face; double[] at = { 0, 0 };
        List<double[]> posts = new List<double[]>();

        protected override string Hook => "shorecast";
        public Shorecast(LandShape land, Lands lands, Construction sites, Folk folk) : base(land, lands, sites, folk, 1233)
        {
            basket = NewPart("rs_fkl_basket", 1, true); kitten = NewPart("own_hw_kitten", 1, true); log = NewPart("rs_uha_seat", 1, true); lamp = NewPart("own_stl_lamp", 1, true); flame = NewPart("rs_wm_core", 1, false, 0xffd27a); glow = NewLight(0xffa840, false); glow.Far = 3; glow.Walks = true; pool = NewLight(0xffb850, true); X = Z = -1e3; Tackle();
        }
        public override bool Holds(Folk.Person f) => f != null && Guests.Contains(f);
        public override bool Takes(int c) => false;
        public bool On => St == "on";
        public override bool Crewed => On && Guests.Count > 0; protected override string Called => "Рыбалка с берега"; protected override double[] Base => new[] { px, pz }; protected override double[] Seat => at; protected override double[] Sides() => new[] { face }; protected override Folk.Person Whom(double yaw) => Guests[0]; protected override int Near => 2;
        protected override bool Wets(double x, double z) { int i = (int)Math.Floor(x), j = (int)Math.Floor(z); return land.Inb(i, j) && Sea(land.Idx(i, j)); }
        bool Sea(int c) => sites.Navigable(c) && land.Obj[c] == 0 && !land.Planked(c);
        // an eye is over the water, and not in the rigging of what lies at anchor
        protected override bool Opens(double x, double z) { foreach (var q in posts) if (Hyp(x - q[0], z - q[1]) < q[2]) return false; return Wets(x, z) || LowGround(x, z); }
        bool LowGround(double x, double z) { int i = (int)Math.Floor(x), j = (int)Math.Floor(z); if (!land.Inb(i, j)) return false; int c = land.Idx(i, j); return land.Obj[c] == 0 && land.Bld[c] == 0 && land.StandY(x, z) < LandShape.WATER + .5; }

        // ---- the place: at the water's edge near the hut, with open water before it
        // (who: and they can walk there)
        bool Find(Building b, Folk.Person who) => Find(b, who, AWAY) || Find(b, who, FARTHER);
        bool Find(Building b, Folk.Person who, int most)
        {
            posts = Posts?.Invoke() ?? new List<double[]>(); double best = -1e9; int from = who == null ? -1 : folk.CellOf(who), i0 = b.I + 1, j0 = b.J + 1; for (int j = Math.Max(1, j0 - most); j <= Math.Min(land.H - 2, j0 + most); j++) for (int i = Math.Max(1, i0 - most); i <= Math.Min(land.W - 2, i0 + most); i++)
            {
                int c = land.Idx(i, j); double far = Hyp(i + .5 - b.I - 1, j + .5 - b.J - 1); if (far > most || land.Obj[c] != 0 || land.Rock[c] != 0 || land.Bld[c] != 0 || land.BridgeAt[c] != 0 || lands.Hidden(c) || !folk.Walkable(c)) continue; int way = from < 0 ? 1 : 0;      // 0: not asked yet whether one gets there
                for (int k = 0; k < 16; k++)
                {
                    double a = k * Math.PI / 8, s = Math.Sin(a), q = Math.Cos(a), edge = -1; for (double d = 0; d < 1.1; d += .05) if (Wets(i + .5 + s * d, j + .5 + q * d)) { edge = d; break; } if (edge < .2) continue; double x = i + .5 + s * (edge - STANDS), z = j + .5 + q * (edge - STANDS), y = land.StandY(x, z) - LandShape.WATER; if (y < .03 || y > TALLEST) continue;
                    int open = 0; bool free = true; foreach (double w in new[] { -.5, 0, .5 }) for (double d = .55; d < 5; d += .5) { bool wet = Wets(x + Math.Sin(a + w) * d, z + Math.Cos(a + w) * d); if (wet) open++; else if (d <= CASTS) free = false; } if (!free) continue; foreach (var p in posts) if (Hyp(x + s - p[0], z + q - p[1]) < p[2] + .5) free = false; if (!free || !Flat(x - q * .42, z + s * .42, y) || !Flat(x + q * .30, z - s * .30, y)) continue;
                    double score = open * .12 - far * .30 - y * 2; if (score <= best || way < 0) continue; if (way == 0) way = folk.CutOff(from, c) ? -1 : 1; if (way > 0) { best = score; px = x; pz = z; face = a; }
                }
            }
            return best > -1e8;
        }
        // beside them too there is ground, and about as high
        bool Flat(double x, double z, double y) { int i = (int)Math.Floor(x), j = (int)Math.Floor(z); if (!land.Inb(i, j)) return false; int c = land.Idx(i, j); return land.Obj[c] == 0 && land.Rock[c] == 0 && land.Bld[c] == 0 && Math.Abs(land.StandY(x, z) - LandShape.WATER - y) < .14; }
        static double Hyp(double x, double z) => Math.Sqrt(x * x + z * z);
        public bool Can(Building b)
        {
            if (b == null || b.T != KIND || !b.Done || b.Ruin) return false; double x = px, z = pz, a = face; bool can = Find(b, null); px = x; pz = z; face = a; return can;      // who is fishing already stays where they are
        }

        // whom one may call: with empty hands, and in no other scene; a fisher of this hut also from the work
        bool Asked(Folk.Person f, Building b) => folk.SceneFree(f) || !f.Away && f.CarryR == null && !f.Load && !f.Rest && !f.Hw && !f.Ham && (f.Role == b ? f.JobKind != "build" : f.State == "idle" && f.JobKind == null) && !(folk.SceneHolds != null && folk.SceneHolds(f));
        public bool Begin(Building b)
        {
            if (On) End(); if (b == null || b.T != KIND || !b.Done || b.Ruin) return false; var able = new List<(int rank, double d, Folk.Person f)>();
            foreach (var f in folk.People) { double d = Hyp(f.X - b.I - 1, f.Z - b.J - 1); if (d < AROUND && Asked(f, b)) able.Add((f.Role == b ? 0 : f.Role == null ? 1 : 2, d, f)); }
            if (able.Count == 0 || !Find(b, null)) return false;
            // first the fishers of this hut, then who has nothing to do, then who works elsewhere and stands idle
            able.Sort((p, q) => p.rank != q.rank ? p.rank.CompareTo(q.rank) : p.d != q.d ? p.d.CompareTo(q.d) : folk.People.IndexOf(p.f).CompareTo(folk.People.IndexOf(q.f))); Guests.Clear(); bool found = false;
            foreach (var (_, _, f) in able)
            {
                if (Guests.Count == 2) break; if (!found ? !Find(b, f) : !Comes(f, px, pz, false)) continue; if (f.Role == b && !folk.Leaves(f)) continue; found = true; f.Path = null; f.State = "idle"; f.Next = "idle"; f.Wait = 99; f.Rot = face; Guests.Add(f);
            }
            if (!found) return false;
            Hut = b; St = "on"; U = 0; X = px; Z = pz; C = land.Idx((int)px, (int)pz); at = new[] { px + TerraMath.Wdx(px, pz), pz + TerraMath.Wdz(px, pz) }; Places(0, 0); if (Angle()) return true; End(); return false;
        }
        public void End() { if (St == "off") return; Stow(); int n = 0; foreach (var f in Guests) { var p = Spot1(n); f.X = p[0]; f.Z = p[1]; f.Set = false; f.SitY = 0; f.RotX = f.RotZ = 0; f.State = "idle"; f.Next = "idle"; f.Wait = .4 + .6 * n++; } Guests.Clear(); St = "off"; Hut = null; Hide(); glow.On = pool.On = false; X = Z = -1e3; C = -1; }
        // where the one who casts stands, and where the other sits; not warped
        double[] Spot1(int k) { double s = Math.Sin(face), c = Math.Cos(face); return k == 0 ? new[] { px, pz } : new[] { px - c * .42 - s * .08, pz + s * .42 - c * .08 }; }

        public override void Update(double dt, double t)
        {
            Hide(); glow.On = pool.On = false; if (St == "off") return; Guests.RemoveAll(f => !folk.People.Contains(f)); if (!sites.List.Contains(Hut) || !Hut.Done || Guests.Count == 0) { End(); return; } U += dt; Angles(dt, t); Places(dt, t); Shows(t); Rigs(t); Spray(dt);
        }
        void Places(double dt, double t)
        {
            for (int k = 0; k < Guests.Count; k++)
            {
                var f = Guests[k]; var p = Spot1(k); f.State = "idle"; f.Next = "idle"; f.Wait = 99; f.Set = true; f.SetX = f.SetZ = 0; f.DX = f.DZ = f.DY = 0; f.X = p[0] + TerraMath.Wdx(p[0], p[1]); f.Z = p[1] + TerraMath.Wdz(p[0], p[1]); f.Y = land.StandY(p[0], p[1]) + (k == 0 ? 0 : LOG); f.SitY = f.Y - land.StandY(f.X, f.Z); f.RotZ = 0;
                if (k == 0) { f.RotX = Leans; f.Rot = Wrap(f.Rot + Wrap(Aims(f.X, f.Z) - f.Rot) * Math.Min(1, dt * 5)); } else { f.RotX = 0; double to = Fishing == Bout.Show || Fishing == Bout.Pull ? Math.Atan2(at[0] - f.X, at[1] - f.Z) - .7 : face + .12 * Math.Sin(t * .5); f.Rot = Wrap(f.Rot + Wrap(to - f.Rot) * Math.Min(1, dt * 2.5)); }
            }
        }
        protected override void Stands(Folk.Person f, double dt) { }
        public string Says(Folk.Person f) => !Guests.Contains(f) ? null : f == Angler ? "ловит рыбу с берега" : "смотрит, как клюёт рыба";
        public void Pose(Folk.Person f, ref Figure.Stance stance, ref Figure.Hands hands) { if (Angled(f, ref stance, ref hands) && f == Angler) return; stance = f == Guests[0] ? Figure.Stance.Stand : Figure.Stance.Sit; if (f == Guests[0]) hands = Figure.Hands.Down; }

        // what stands round them: a point to the right of the one who casts (negative: to the left) and so far before them
        double[] Beside(double right, double ahead, double up, double turn, double size, Part p) { double s = Math.Sin(face), c = Math.Cos(face), x = px - c * right + s * ahead, z = pz + s * right + c * ahead, y = land.StandY(x, z); var m = M4.Yxz(x + TerraMath.Wdx(x, z), y + up, z + TerraMath.Wdz(x, z), 0, face + turn, 0, size, p.Next()); return m; }
        void Shows(double t)
        {
            if (Guests.Count > 1) Beside(.42, -.10, 0, 0, 1, log); Beside(-.27, -.04, 0, .5, 1, basket); Beside(-.40, .06, 0, Fishing == Bout.Show ? 1.0 : .1 * Math.Sin(t * .7), 1, kitten); bool lit = EveNow > .30; if (!lit) return; var m = Beside(-.25, -.24, .17, .3, 1.1, lamp); flame.Add(m); double e = Evening.Sstep(.30, .55, EveNow); glow.On = pool.On = true; glow.X = m[12]; glow.Y = m[13] - .06; glow.Z = m[14]; glow.Size = .7; glow.Alpha = .45 * e; glow.Power = 1.4 * e; pool.X = m[12]; pool.Y = m[13] - .165; pool.Z = m[14]; pool.Ry = 0; pool.Wide = pool.Long = 1.1; pool.Alpha = .32 * e;
        }
    }
}
