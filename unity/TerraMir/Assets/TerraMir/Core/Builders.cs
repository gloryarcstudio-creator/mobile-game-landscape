// Step U915: who builds a house works on it. The page's builder stands on the grass beside the site and hops on the spot. From ArtRevision 455 a builder fetches a board from the stack and knocks it to a post,
// knocks at the walls from outside while they are low, and climbs the scaffold once it stands (Core/Worksite): round the site to the ladder, up from floor to floor, along the boards from place to place and down
// again. As Core/Elbows does, this only moves where a resident is drawn (Folk.Person.DX, DZ, DY and the way they look); where they are, for the ways and the shifts, stays. Nobody goes off shift from up there.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Builders
    {
        // a site in the picture: its origin, and how it is turned; In and Out: from the picture to the place in the site's own measures (Worksite) and back
        public struct Place
        {
            public Worksite Of; public Worksite.Stage Now; public double X, Y, Z, Cos, Sin;
            public void Out(double x, double z, out double px, out double pz) { px = X + x * Cos - z * Sin; pz = Z + z * Cos + x * Sin; }
            public void In(double px, double pz, out double x, out double z) { px -= X; pz -= Z; x = px * Cos + pz * Sin; z = pz * Cos - px * Sin; }
        }
        public delegate bool Finds(Building b, out Place p);

        const double PACE = 1.15, LADEN = .75, CLIMB = .42, DOWN = 1.7, NEAR = .14;      // cells a second: on the ground, with a board, on a ladder, home when the work is over; so far from a wall one stands
        internal struct Leg { public double X, Y, Z, Stay, Fx, Fz; public bool High, Rungs; public string Tool, Does; }      // High: Y is given, else it is the ground's; Tool: on the way there; Does: what is in the hand while staying
        public sealed class Hand
        {
            internal Building At; internal readonly List<Leg> Way = new List<Leg>(); internal int Next; internal double Wait = -1, X, Y, Z, Turn; internal bool Climbs; internal int Round, Nth;
            public string Tool = ""; public Figure.Hands Hands; public double Beat; public bool Aloft => Climbs && Next > 0 && Next < Way.Count;
        }

        readonly LandShape land; readonly Finds finds; readonly Dictionary<Folk.Person, Hand> hands = new Dictionary<Folk.Person, Hand>(); readonly List<Folk.Person> gone = new List<Folk.Person>();
        public Builders(LandShape land, Finds finds) { this.land = land; this.finds = finds; }
        public Hand Of(Folk.Person f) => hands.TryGetValue(f, out var h) ? h : null;
        public bool Aloft(Folk.Person f) => hands.TryGetValue(f, out var h) && h.Aloft;

        public void Update(double dt, double t, List<Folk.Person> people)
        {
            foreach (var f in people)
            {
                hands.TryGetValue(f, out var h); Place p = default; bool works = f.State == "work" && f.JobKind == "build" && f.JobB != null && !f.JobB.Done && finds(f.JobB, out p); if (!works && h == null) continue;
                if (h == null || works && h.At != f.JobB) { if (h == null) hands[f] = h = new Hand(); Folk.Drawn(f, out h.X, out h.Y, out h.Z); h.Turn = f.Rot; h.At = f.JobB; h.Nth = h.Round = Free(h); h.Way.Clear(); h.Next = 0; h.Wait = -1; h.Climbs = false; }
                double hx = f.X + TerraMath.Wdx(f.X, f.Z), hz = f.Z + TerraMath.Wdz(f.X, f.Z);
                if (works) { if (h.Next >= h.Way.Count) Plan(h, f, p, hx, hz); Step(h, f, p, dt, t); }
                else if (f.Hw) { f.Builds = 0; gone.Add(f); continue; }      // step U1263: a scene has taken them at once, it is for the scene to say where they stand
                else
                {
                    h.Tool = ""; h.Hands = Figure.Hands.Down; h.Beat = t * 11 + f.Ph; double x = hx - h.X, z = hz - h.Z, y = f.Y - h.Y, far = Math.Sqrt(x * x + z * z), go = DOWN * dt; if (f.State == "walk") go += 2.6 * dt;      // it goes after the one who has left
                    if (far <= go && Math.Abs(y) <= go || far > 4) { f.DX = f.DZ = f.DY = 0; f.Builds = 0; gone.Add(f); continue; }
                    if (far > 1e-6) { double k = Math.Min(1, go / far); h.X += x * k; h.Z += z * k; if (far > .1 && f.State != "walk") h.Turn = Math.Atan2(x, z); } h.Y += Math.Sign(y) * Math.Min(Math.Abs(y), go * 1.2); if (f.State != "walk") f.Rot = h.Turn; f.Builds = 1;
                }
                TerraMath.Unwarp(h.X, h.Z, out double gx, out double gz); f.DX = gx - f.X; f.DZ = gz - f.Z; f.DY = h.Y - f.Y;
            }
            foreach (var kv in hands) if (!people.Contains(kv.Key)) gone.Add(kv.Key); foreach (var f in gone) hands.Remove(f); gone.Clear();
        }

        // several work at one house: each has a number, begins at a post of their own, and one at a time is on the scaffold
        int Free(Hand h)
        {
            for (int n = 0; ; n++) { bool taken = false; foreach (var o in hands.Values) taken |= o != h && o.At == h.At && o.Nth == n; if (!taken) return n; }
        }
        bool Clear(Hand h) { foreach (var o in hands.Values) if (o != h && o.At == h.At && o.Climbs) return false; return true; }

        void Step(Hand h, Folk.Person f, in Place p, double dt, double t)
        {
            if (h.Next >= h.Way.Count) return; var leg = h.Way[h.Next]; f.Builds = 1; double turn = h.Turn;
            if (h.Wait < 0)
            {
                double y = leg.High ? leg.Y : Ground(p, h.X, h.Z), x = leg.X - h.X, z = leg.Z - h.Z, far = Math.Sqrt(x * x + z * z), all = leg.High ? Math.Sqrt(far * far + (y - h.Y) * (y - h.Y)) : far, go = dt * (leg.Rungs ? CLIMB : leg.Tool == "board" ? LADEN : PACE);
                h.Tool = leg.Tool ?? ""; h.Hands = leg.Rungs || h.Tool == "board" ? Figure.Hands.Hold : Figure.Hands.Down; h.Beat = t * 11 + f.Ph; if (leg.Rungs) turn = Math.Atan2(leg.Fx, leg.Fz); else if (far > .02) turn = Math.Atan2(x, z);
                if (all <= go) { h.X = leg.X; h.Z = leg.Z; if (leg.High) h.Y = y; h.Wait = leg.Stay; } else { h.X += x * go / all; h.Z += z * go / all; if (leg.High) h.Y += (y - h.Y) * go / all; }
                if (!leg.High) { y = Ground(p, h.X, h.Z); h.Y += Math.Max(-dt * 1.4, Math.Min(dt * 1.4, y - h.Y)); }
            }
            else
            {
                if (leg.Stay > 0) { turn = Math.Atan2(leg.Fx, leg.Fz); h.Tool = leg.Does ?? ""; bool rest = leg.Stay - h.Wait > 3.2 && leg.Stay - h.Wait < 4.1; h.Hands = h.Tool == "hammer" ? rest ? Figure.Hands.Down : Figure.Hands.Work : Figure.Hands.Hold; h.Beat = t * 9 + f.Ph; if (h.Hands == Figure.Hands.Work) f.Builds = 2; }
                if ((h.Wait -= dt) < 0) { h.Wait = -1; h.Next++; }
            }
            double d = Math.IEEERemainder(turn - h.Turn, 2 * Math.PI); h.Turn += d * Math.Min(1, dt * 9); f.Rot = h.Turn;
        }

        // the floor of the house once it is laid, else the ground
        double Ground(in Place p, double px, double pz)
        {
            p.In(px, pz, out double x, out double z); double y = land.Underfoot(px, pz); var w = p.Of; if (w.Walled && (p.Now.Old || p.Now.Whole || p.Now.Course * Worksite.COURSE >= w.Floor) && x > w.X0 && x < w.X1 && z > w.Z0 && z < w.Z1) return Math.Max(y, p.Y + w.Floor); return y;
        }

        // ---- what to do next
        void Plan(Hand h, Folk.Person f, in Place p, double hx, double hz)
        {
            h.Way.Clear(); h.Next = 0; h.Wait = -1; h.Climbs = false; h.Round++; if (f.Role == null && p.Now.Decks > 0 && Clear(h) && Up(h, p, Sculpt.Dice(h.Round, f.Ph))) { h.Climbs = true; return; }
            if (p.Now.Course * Worksite.COURSE < .22 && !p.Now.Old && !p.Now.Whole) Within(h, p); else Outside(h, p, hx, hz);
        }
        static Leg To(in Place p, double x, double z, double stay = 0, double fx = 0, double fz = 0, string does = null, string tool = null) { p.Out(x, z, out double px, out double pz); return new Leg { X = px, Z = pz, Stay = stay, Fx = fx * p.Cos - fz * p.Sin, Fz = fz * p.Cos + fx * p.Sin, Does = does, Tool = tool }; }
        static Leg High(in Place p, double x, double y, double z, double stay = 0, double fx = 0, double fz = 0) { var l = To(p, x, z, stay, fx, fz, stay > 0 ? "hammer" : null); l.High = true; l.Y = p.Y + y; return l; }

        // from the stack to a post and back, to another each time
        void Within(Hand h, in Place p)
        {
            var w = p.Of; w.Pile(out double x, out double z); bool posts = w.Walled && p.Now.Posts > 0; double a = posts ? w.Wx0 + .28 : w.X0 + .26, b = posts ? w.Wx1 - .28 : w.X1 - .26, c = posts ? w.Wz0 + .28 : w.Z0 + .26, d = posts ? w.Wz1 - .28 : w.Z1 - .26;
            for (int k = 0; k < 2; k++) { int q = (h.Round + k * 2 + 2) % 4; double px = q == 0 || q == 3 ? a : b, pz = q < 2 ? c : d; h.Way.Add(To(p, x + (px < x ? -.12 : .12), z + .30, 1.1, 0, -1)); h.Way.Add(To(p, px, pz, 5.5 + 2 * Sculpt.Dice(h.Round, k), px < x ? -1 : 1, pz < z ? -1 : 1, "hammer", "board")); }
        }

        // the line round the site on which one walks: left, right, back, front
        static void Line(in Place p, out double a, out double b, out double c, out double d) { var w = p.Of; double off = Worksite.WIDE + .05 + Worksite.LEAN; bool high = w.Floors > 0; a = w.X0 - NEAR; b = w.X1 + NEAR; c = w.Z0 - NEAR; d = w.Z1 + NEAR; if (high) { a = Math.Min(a, w.Left - off); b = Math.Max(b, w.Right + off); c = Math.Min(c, w.Back - Worksite.WIDE - NEAR); } }
        // a place on it, by how far round from the left back corner, to the right first; and the nearest one to a place
        static void On(in Place p, double s, out double x, out double z) { Line(p, out double a, out double b, out double c, out double d); double u = b - a, v = d - c, all = 2 * (u + v); s = (s % all + all) % all; if (s < u) { x = a + s; z = c; } else if (s < u + v) { x = b; z = c + s - u; } else if (s < 2 * u + v) { x = b - (s - u - v); z = d; } else { x = a; z = d - (s - 2 * u - v); } }
        static double Nearest(in Place p, double x, double z, out double all)
        {
            Line(p, out double a, out double b, out double c, out double d); double u = b - a, v = d - c, qx = Math.Max(a, Math.Min(b, x)), qz = Math.Max(c, Math.Min(d, z)); all = 2 * (u + v); double l = qx - a, r = b - qx, k = qz - c, f = d - qz, m = Math.Min(Math.Min(l, r), Math.Min(k, f));
            return m == k ? qx - a : m == r ? u + qz - c : m == f ? u + v + b - qx : 2 * u + v + d - qz;
        }
        // nothing else stands there, and it is about as high as the site
        bool Free(in Place p, double s)
        {
            On(p, s, out double x, out double z); p.Out(x, z, out double px, out double pz); TerraMath.Unwarp(px, pz, out double gx, out double gz); int i = (int)Math.Floor(gx), j = (int)Math.Floor(gz); if (!land.Inb(i, j)) return false; int c = land.Idx(i, j);
            TerraMath.Unwarp(p.X, p.Z, out gx, out gz); int own = land.Bld[land.Idx((int)Math.Floor(gx), (int)Math.Floor(gz))]; if (land.Bld[c] != 0 && land.Bld[c] != own || land.Bld[c] == 0 && land.Obj[c] != 0) return false; double y = land.Underfoot(px, pz); return y > LandShape.WATER + .02 && Math.Abs(y - p.Y) < .42;
        }
        // the way along it from s to e, the shorter one if both are free
        bool Along(Hand h, in Place p, double s, double e, double all, string tool)
        {
            double right = ((e - s) % all + all) % all; for (int k = 0; k < 2; k++)
            {
                double far = (k == 0) == (right <= all / 2) ? right : right - all; bool free = true; int n = (int)Math.Ceiling(Math.Abs(far) / .12); for (int q = 0; q <= n && free; q++) free = Free(p, s + far * q / Math.Max(1, n)); if (!free) continue;
                Line(p, out double a, out double b, out double c, out double d); double u = b - a, v = d - c; var at = new List<double>(); foreach (double corner in new[] { 0, u, u + v, 2 * u + v }) for (int o = -1; o <= 1; o++) { double t = (corner + o * all - s) / (far == 0 ? 1 : far); if (t > 0 && t < 1) at.Add(t); } at.Sort(); at.Insert(0, 0); at.Add(1);
                foreach (double t in at) { On(p, s + far * t, out double x, out double z); h.Way.Add(To(p, x, z, tool: tool)); } return true;
            }
            return false;
        }

        // to the ladder with a board, up to the top floor of the scaffold, three places to work at, and the same way back
        bool Up(Hand h, in Place p, double dice)
        {
            var w = p.Of; var at = p; double Rise(double x, double z) { at.Out(x, z, out double px, out double pz); return land.Below(px, pz) - at.Y; } if (!w.Ladders(Rise, out int turn)) return false; int decks = p.Now.Decks; double side = turn > 0 ? w.Right + Worksite.WIDE + .05 : w.Left - Worksite.WIDE - .05, mid = turn > 0 ? w.Right + Worksite.WIDE / 2 : w.Left - Worksite.WIDE / 2;
            p.In(h.X, h.Z, out double lx, out double lz); double from = Nearest(p, lx, lz, out double all), to = Nearest(p, side + Worksite.LEAN * turn, w.Rung(0), out _); if (!Along(h, p, from, to, all, "board")) { h.Way.Clear(); return false; } int ground = h.Way.Count;
            var foot = To(p, side + Worksite.LEAN * turn, w.Rung(0)); h.Way.Add(foot); for (int f = 0; f < decks; f++)
            {
                double z = w.Rung(f), y = (f + 1) * Worksite.STOREY + .012; if (f > 0) h.Way.Add(High(p, mid, f * Worksite.STOREY + .012, z)); var up = High(p, f == 0 ? side + .05 * turn : mid + .04 * turn, y, z, 0, -turn, 0); up.Rungs = true; h.Way.Add(up); h.Way.Add(High(p, mid, y, z));
            }
            int top = h.Way.Count; double floor = decks * Worksite.STOREY + .012, last = w.Rung(decks - 1); bool back = !w.Hill(0, Rise); double z1 = w.Back + (w.Front - w.Back) * (last > (w.Back + w.Front) / 2 ? .18 + .2 * dice : .70 + .2 * dice); h.Way.Add(High(p, mid, floor, z1, 7 + 3 * dice, -turn, 0));
            if (back)
            {
                double line = w.Back - Worksite.WIDE / 2, near = turn > 0 ? w.Right : w.Left, far = turn > 0 ? w.Left : w.Right; h.Way.Add(High(p, mid, floor, line)); h.Way.Add(High(p, near + (far - near) * (.25 + .2 * dice), floor, line, 7, 0, 1)); h.Way.Add(High(p, near + (far - near) * (.62 + .25 * dice), floor, line, 6, 0, 1)); h.Way.Add(High(p, mid, floor, line));
            }
            else h.Way.Add(High(p, mid, floor, w.Back + (w.Front - w.Back) * .5, 6, -turn, 0));
            for (int k = top - 1; k >= ground; k--) { var leg = h.Way[k]; leg.Rungs = k > ground && h.Way[k].High && k + 1 < top && h.Way[k + 1].Rungs; if (leg.Rungs) { leg.Fx = h.Way[k + 1].Fx; leg.Fz = h.Way[k + 1].Fz; } leg.Stay = 0; leg.Tool = null; if (k == ground) { p.Out(side + Worksite.LEAN * turn, w.Rung(0), out double px, out double pz); leg.High = true; leg.Y = land.Underfoot(px, pz); leg.Rungs = true; leg.Fx = h.Way[ground + 1].Fx; leg.Fz = h.Way[ground + 1].Fz; } h.Way.Add(leg); }
            for (int k = ground - 1; k >= 0; k--) { var leg = h.Way[k]; leg.Tool = null; h.Way.Add(leg); } return true;
        }

        // at the walls from outside, near where one has come to; no room there: from the grass, as before
        void Outside(Hand h, in Place p, double hx, double hz)
        {
            p.In(hx, hz, out double x, out double z); double s = Nearest(p, x, z, out double all) + h.Nth * .8; bool any = false; for (int k = 0; k < 3; k++)
            {
                double o = s + (k == 0 ? 0 : (k == 1 ? .55 : -.55) * (h.Round % 2 == 0 ? 1 : -1)); if (!Free(p, o) || !Free(p, (s + o) / 2)) continue; On(p, o, out double px, out double pz); Line(p, out double a, out double b, out double c, out double d); bool lies = pz <= c + 1e-6 || pz >= d - 1e-6; any = true;
                h.Way.Add(To(p, px, pz, 6 + 2 * Sculpt.Dice(h.Round, k), lies ? 0 : px <= a + 1e-6 ? 1 : -1, lies ? pz <= c + 1e-6 ? 1 : -1 : 0, "hammer", k == 1 ? "board" : null));
            }
            if (!any) h.Way.Add(new Leg { X = hx, Z = hz, Stay = 6, Fx = p.X - hx, Fz = p.Z - hz, Does = "hammer" });
        }
    }
}
