// Step U944: those who go in a row over the open land of their own (Core/Dweller), a dog team before its sled or a caravan. The first looks for the way, eight steps or more over level ground, round trees, houses and
// boulders and round where the others of this land graze; everybody else goes where it went, so far behind. Where somebody stands in the way they wait; at the end of a few such ways they rest.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public abstract class Convoy : Dweller
    {
        // so many cells a second; how soon it goes as fast and stands again; how fast it turns; how wide a way it needs on either side; how far round its home it goes; how long it is; how far ahead it looks for
        // somebody in its way; how many cells its field has at least; how many ways it goes before it rests; so near a corner it turns to the next one; how
        // far aside it goes first where it has to turn back (0: it turns at once)
        protected struct Habit { public double Fast, Gain, Brake, Bend, Wide, Round, Long, Ahead, Cut, Loop; public int Field, Ways; }
        readonly Habit how; protected readonly List<double[]> trail = new List<double[]>(), way = new List<double[]>(); readonly double[] low;
        public double X, Z, A, V, Run; public int Trips, Legs, Astray; protected double rest, stuck; int left, fails; bool routing; protected bool there;
        public bool Runs => way.Count > 0; public Dweller[] Round = new Dweller[0];       // whom it goes round

        protected Convoy(LandShape land, Lands lands, Construction sites, Folk folk, int seed, byte look, int most, double apart, int parts, Habit how) : base(land, lands, sites, folk, seed, look, most, apart, 24) { this.how = how; low = new double[parts]; }

        protected virtual double Rest() => 6 + Rand() * 7;                // how long they rest
        protected virtual bool Ready() => true;                           // have they all got up
        protected virtual void Off() { }                                  // they start
        protected virtual void Begin() { }                                // they have just come
        protected abstract bool Ours(double wx, double wz);               // is it one of them that stands there
        protected override void Gone() { there = false; way.Clear(); trail.Clear(); V = 0; }

        // level ground only; when it looks for its way, none where the others of this land graze
        protected override bool Step(int a, int b) => land.Heights[a] == land.Heights[b];
        protected override bool Mine(int c)
        {
            if (!base.Mine(c)) return false; if (!routing) return true; double x = c % land.W + .5, z = c / land.W + .5; if (Hyp(x - Hx, z - Hz) > how.Round) return false; foreach (var d in Round) if (d.Fade > .05 && Hyp(x - d.Mx, z - d.Mz) < 3) return false; return true;
        }
        // there must be a wide field to go about
        protected override bool Fits(int c) { int n = 0; double hx = c % land.W, hz = c / land.W; foreach (int e in Around(c, 14)) if (Hyp(e % land.W - hx, e / land.W - hz) < how.Round) n++; return n >= how.Field; }
        // is there room for them along this line
        bool Broad(double x0, double z0, double x1, double z1)
        {
            double dx = x1 - x0, dz = z1 - z0, l = Hyp(dx, dz); if (l < 1e-6) return true; double sx = dz / l * how.Wide, sz = -dx / l * how.Wide; return Straight(x0, z0, x1, z1) && Straight(x0 + sx, z0 + sz, x1 + sx, z1 + sz) && Straight(x0 - sx, z0 - sz, x1 - sx, z1 - sz);
        }

        protected void Start()
        {
            for (int n = 0; n < 40 && !there; n++)
            {
                double a = Rand() * 2 * Math.PI, b = Rand() * 2 * Math.PI, r = Rand() * 4; X = Hx + Math.Sin(a) * r; Z = Hz + Math.Cos(a) * r; double bx = X - Math.Sin(b) * how.Long, bz = Z - Math.Cos(b) * how.Long; if (!land.Inb((int)Math.Floor(X), (int)Math.Floor(Z)) || !land.Inb((int)Math.Floor(bx), (int)Math.Floor(bz)) || !Life(CellAt(bx, bz)) || !Broad(bx, bz, X, Z)) continue;
                there = true; A = b; V = 0; rest = 1.5 + Rand() * 3; left = 0; trail.Clear(); for (int k = (int)(how.Long / .03); k >= 0; k--) trail.Add(new[] { X - Math.Sin(b) * k * .03, Z - Math.Cos(b) * k * .03 }); for (int k = 0; k < low.Length; k++) low[k] = -1; Begin();
            }
        }
        // a way of eight steps or more over the open ground, straight on rather than back, its corners cut where there is room
        bool Route()
        {
            routing = true; try
            {
                int c0 = CellAt(X, Z); if (!base.Mine(c0)) return false; var all = Around(c0, 18); goals.Clear();
                for (int q = 0; q < 14; q++) { int c = all[(int)(Rand() * all.Count)]; int n = Steps(c); if (n < 7) continue; double x = c % land.W + .5, z = c / land.W + .5, off = Math.Abs(Swing(Math.Atan2(x - X, z - Z) - A)); goals.Add((Math.Min(n, 14) * .25 - off * 1.4, c)); }
                if (goals.Count == 0) return false; if (how.Loop > 0) for (int q = 0; q < 10; q++) { int c = all[(int)(Rand() * all.Count)], n = Steps(c); if (n >= 4) goals.Add((n * .1 - 3, c)); }
                goals.Sort((a, b) => a.good != b.good ? b.good.CompareTo(a.good) : a.cell.CompareTo(b.cell)); Legs++; if (how.Loop <= 0) { Trace(c0, goals[0].cell); return true; }
                // a long row must have room for its bows: the first goal it comes to without walking through itself, straight on or in a bow to one side; where there is none it looks again a little later, and after a few times goes as it can
                foreach (bool open in new[] { true, false }) foreach (var (_, c) in goals)
                {
                    Trace(c0, c); if (Smooth(open)) return true; int first = Rand() < .5 ? -1 : 1;
                    for (int q = 0; q < 10; q++)
                    {
                        double s = (q % 2 == 0 ? first : -first) * how.Loop * (1 - .2 * (q / 2 % 3)), on = how.Loop * (q < 6 ? .35 + .4 * (q / 2) : -.1 * (q / 2 - 3)), x = X + Math.Sin(A) * on + Math.Cos(A) * s, z = Z + Math.Cos(A) * on - Math.Sin(A) * s; if (!land.Inb((int)Math.Floor(x), (int)Math.Floor(z)) || !Broad(X, Z, x, z)) continue;
                        way.Insert(0, new[] { x, z }); if (Smooth(open)) return true; way.RemoveAt(0);
                    }
                }
                if (fails < 4) return false; Astray++; Trace(c0, goals[0].cell); return true;
            }
            finally { routing = false; }
        }
        readonly List<(double good, int cell)> goals = new List<(double, int)>(); readonly List<double[]> ahead = new List<double[]>();
        // the way to a cell of the last search
        void Trace(int c0, int goal)
        {
            var cells = Way(goal); way.Clear(); double px = X, pz = Z; int at0 = 0;
            // close beside a tree: to the middle of its own cell first
            if (!Broad(X, Z, cells[0] % land.W + .5, cells[0] / land.W + .5)) { px = c0 % land.W + .5; pz = c0 / land.W + .5; way.Add(new[] { px, pz }); }
            while (at0 < cells.Count)
            {
                int to = at0; for (int k = at0; k < cells.Count; k++) { double x = cells[k] % land.W + .5, z = cells[k] / land.W + .5; if (Broad(px, pz, x, z)) to = k; } px = cells[to] % land.W + .5; pz = cells[to] / land.W + .5; way.Add(new[] { px, pz }); at0 = to + 1;
            }
        }
        // so it turns toward the next place of its way, in a step so long; in a bow the turn is as wide however slowly it goes
        double Bow(double da, double d, double on) { double most = how.Bend / how.Fast * on * (d < how.Loop * .8 ? 1.7 : 1); return Math.Max(-most, Math.Min(most, da)); }
        // so near a place of its way it goes on to the next one
        bool Done(double x, double z, int k) => Hyp(way[k][0] - x, way[k][1] - z) < (k + 1 < way.Count ? Broad(x, z, way[k + 1][0], way[k + 1][1]) ? how.Cut : .18 : .16);
        // is there room to turn round there, to that side: it will have to when it goes on
        bool Open(double x, double z, double a, int side)
        {
            for (int k = 0; k < 30; k++) { a += side * how.Bend / how.Fast * .05; double nx = x + Math.Sin(a) * .05, nz = z + Math.Cos(a) * .05; if (!land.Inb((int)Math.Floor(nx), (int)Math.Floor(nz)) || !Straight(x, z, nx, nz)) return false; x = nx; z = nz; } return true;
        }
        bool Clear(double x0, double z0, double x1, double z1) { if (!land.Inb((int)Math.Floor(x1), (int)Math.Floor(z1))) return false; int c = CellAt(x1, z1), was = CellAt(x0, z0); return c == was || Life(c) && Step(c, was); }
        // gone through beforehand: does it come to the end of this way with its turns, and nobody meets those behind
        bool Smooth(bool open)
        {
            const double ON = .04, LAG = .95; double x = X, z = Z, a = A; int i = 0; ahead.Clear(); var back = new double[4]; int lag = (int)(LAG / ON);
            for (int k = 0; k < 900; k++)
            {
                if (Done(x, z, i) && ++i >= way.Count) return !open || Open(x, z, a, 1) || Open(x, z, a, -1); double dx = way[i][0] - x, dz = way[i][1] - z; a += Bow(Swing(Math.Atan2(dx, dz) - a), Hyp(dx, dz), ON);
                double nx = x + Math.Sin(a) * ON, nz = z + Math.Cos(a) * ON; if (!Clear(x, z, nx, nz) || k > 3 && (!Clear(nx, nz, nx + Math.Cos(a) * .09, nz - Math.Sin(a) * .09) || !Clear(nx, nz, nx - Math.Cos(a) * .09, nz + Math.Sin(a) * .09))) return false;
                x = nx; z = nz; ahead.Add(new[] { x, z }); if (k >= lag) { back[0] = ahead[k - lag][0]; back[1] = ahead[k - lag][1]; } else Behind(LAG - (k + 1) * ON, back); if (Hyp(x - back[0], z - back[1]) < .56) return false;
            }
            return false;
        }

        // somebody stands so near before the first
        bool Held()
        {
            double x = X + Math.Sin(A) * how.Ahead, z = Z + Math.Cos(A) * how.Ahead, wx = x + TerraMath.Wdx(x, z), wz = z + TerraMath.Wdz(x, z), y = land.StandY(X, Z); var round = land.Around;
            for (int k = 0; k < round.Count; k++) { ref readonly var b = ref round[k]; if (ReferenceEquals(b.Whose, this) || Math.Abs(b.Y - y) > .3 || b.Thick < .06 || Ours(b.X, b.Z)) continue; if (Hyp(b.X - wx, b.Z - wz) < .30 + b.Half) return true; }
            return false;
        }
        protected void Go(double dt)
        {
            double far = 0, want = 0;
            if (way.Count == 0)
            {
                if ((rest -= dt) <= 0 && Ready())
                {
                    if (left <= 0) { left = how.Ways + (int)(Rand() * (how.Ways + 1)); Trips++; } if (Route()) { stuck = 0; left--; if (V < .1) Off(); } else { rest = 1.5; left = 0; if (++fails > 5) { fails = 0; Gone(); return; } return; }
                }
            }
            if (way.Count > 0)
            {
                double px = X, pz = Z; foreach (var w in way) { far += Hyp(w[0] - px, w[1] - pz); px = w[0]; pz = w[1]; }
                double dx = way[0][0] - X, dz = way[0][1] - Z, d = Hyp(dx, dz); if (Done(X, Z, 0)) { way.RemoveAt(0); fails = 0; if (way.Count == 0) { rest = left > 0 ? 0 : Rest(); if (left > 0) { Go(0); return; } } }
                double da = Swing(Math.Atan2(dx, dz) - A), bend = how.Bend * dt; A += how.Loop > 0 ? Bow(da, d, V * dt) : Math.Max(-bend, Math.Min(bend, da)); want = how.Fast * Math.Max(how.Loop > 0 ? .8 : .30, 1 - Math.Abs(da) * .5); if (left <= 0) want = Math.Min(want, how.Fast * .2 + far * .8); if (Held()) want = 0;
            }
            V += Math.Max(-how.Brake * dt, Math.Min(how.Gain * dt, want - V)); double s = V * dt; if (s <= 0) { if (way.Count > 0 && (stuck += dt) > 6) { way.Clear(); rest = 1; left = 0; } return; }
            double nx = X + Math.Sin(A) * s, nz = Z + Math.Cos(A) * s; if (!land.Inb((int)Math.Floor(nx), (int)Math.Floor(nz))) { way.Clear(); return; } int c = CellAt(nx, nz), was = CellAt(X, Z);
            if (c != was && (!Life(c) || !Step(c, was))) { V = Math.Min(V, .15); if ((stuck += dt) > 1.5) { way.Clear(); rest = .5; left = 0; } if (way.Count > 0) A += Math.Max(-5 * dt, Math.Min(5 * dt, Swing(Math.Atan2(way[0][0] - X, way[0][1] - Z) - A))); return; }
            stuck = 0; X = nx; Z = nz; Run += s; var last = trail[trail.Count - 1]; if (Hyp(X - last[0], Z - last[1]) >= .03) { trail.Add(new[] { X, Z }); if (trail.Count > how.Long / .03 + 24) trail.RemoveAt(0); }
        }
        // so far behind the first on the way it has gone, and where it leads there
        protected void Behind(double far, double[] r)
        {
            double sum = 0; double[] a = null; for (int k = trail.Count - 1; k >= 0; k--)
            {
                double ax = a == null ? X : a[0], az = a == null ? Z : a[1]; var b = trail[k]; double d = Hyp(ax - b[0], az - b[1]); if (d > 1e-6 && sum + d >= far) { double e = (far - sum) / d; r[0] = ax + (b[0] - ax) * e; r[1] = az + (b[1] - az) * e; r[2] = Math.Atan2(ax - b[0], az - b[1]); return; } sum += d; a = b;
            }
            r[0] = trail[0][0]; r[1] = trail[0][1]; r[2] = Math.Atan2(trail[1][0] - trail[0][0], trail[1][1] - trail[0][1]);
        }
        protected double Level(int k, double x, double z, double dt) { double y = land.StandY(x, z); return low[k] = low[k] < 0 || dt <= 0 ? y : low[k] + (y - low[k]) * Math.Min(1, dt * 9); }

    }
}
