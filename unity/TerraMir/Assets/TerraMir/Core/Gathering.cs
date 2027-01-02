// Step U1213: what a housewarming (Core/Housewarming, step U1209) and a birthday (Core/BirthdayFeast) have in common: a yard of two free level cells before a house, or beside it, whose points are
// told in the house's own frame (u to its right, v to its front), and those who walk there, stand and go in it: residents, and children too (Core/KidGuests).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public abstract class Gathering : ResidentScene
    {
        public const double MIDDLE = .09, RV = 1.46, PACE = .72;                                // the middle of a house's steps, the middle of the yard before it, how fast they go there
        // St: way (over the map), come (to its place), and what the scene calls the rest; U, V: where it is in the frame
        public sealed class Actor
        {
            public Folk.Person F; public Kids.Kid H; public string St = "way"; public double T, U, V; public int K; public bool Host; public int Gate, At, Stays; public int From = -1; public double Rise, High = double.NaN; public double[][] Via;      // (Gate … Via: step U1249, Core/Fablelife)
           
            public double Rot { get => H != null ? H.Rot : F.Rot; set { if (H != null) H.Rot = value; else F.Rot = value; } } public double Ph => H != null ? H.Ph : F.Ph;
        }
        public const double CHILD = .6;                                                          // a child's body by a resident's
        public readonly List<Actor> Actors = new List<Actor>(); public Building House { get; protected set; }
        protected bool steps; protected double dir, clock, cx, cz, y0, deck; protected int left = -1;
        protected Gathering(LandShape land, Lands lands, Construction sites, Folk folk, int seed) : base(land, lands, sites, folk, seed) { }

        // ---- the yard
        // the two cells before the steps (0), on the right (1) or on the left (2) of a house at i, j: free, level with it. a: the one to the left of somebody who comes out there, e: the one to the right
        protected static void Yards(int i, int j, int side, out int ai, out int aj, out int ei, out int ej) { if (side == 0) { ai = i; ei = i + 1; aj = ej = j + 2; } else if (side == 1) { ai = ei = i + 2; aj = j + 1; ej = j; } else { ai = ei = i - 1; aj = j; ej = j + 1; } }
        protected bool Free(int i, int j, int high) { if (!land.Inb(i, j)) return false; int c = land.Idx(i, j); return land.Heights[c] == high && folk.Walkable(c) && land.Bld[c] == 0 && land.Obj[c] == 0 && land.Rock[c] == 0 && land.StairCell[c] == 0 && land.BridgeAt[c] == 0 && !sites.WaterAt(c) && !lands.Hidden(c) && !Held(c) && !land.Drowned(c) && (Crowd == null || !Crowd(i + .5, j + .5)); }
        public Func<double, double, bool> Crowd;                  // step U1265: other people are busy with something there just now; null: it does not matter
        bool Room(int i, int j, int side, int high) { Yards(i, j, side, out int ai, out int aj, out int ei, out int ej); return Free(ai, aj, high) && Free(ei, ej, high); }
        // level: only a yard whose ground does not fall away
        public int Side(Building b, bool level = false)
        {
            int high = land.Heights[land.Idx(b.I, b.J)], second = -1; for (int side = 0; side < 3; side++) if (Room(b.I, b.J, side, high)) { if (Even(b.I, b.J, side, high)) return side; if (second < 0) second = side; } return level ? -1 : second;
        }
        // step U1265: how much worse a yard is because one does not see well what goes on there, in cells of way; the yard on the right or on the left of a building, level; −1: neither
        protected virtual double Blind(int i, int j, int side, int high) => 0;
        protected int Flank(Building b, out double worse) { int high = land.Heights[land.Idx(b.I, b.J)], best = -1; worse = 1e9; for (int side = 1; side < 3; side++) if (Room(b.I, b.J, side, high) && Even(b.I, b.J, side, high)) { double w = Blind(b.I, b.J, side, high); if (w < worse) { worse = w; best = side; } } return best; }
        // whether the ground does not fall away under the ring: a terrace is rounded at its edge
        static readonly double[][] RIM = { new[] { -.36, 1.46 }, new[] { -.25, 1.75 }, new[] { .09, 1.88 }, new[] { .42, 1.75 }, new[] { .52, 1.46 } };
        bool Even(int i, int j, int side, int high) { double y = high * LandShape.STEP; foreach (var q in RIM) { double x = i + 1 + (side == 0 ? q[0] : side == 1 ? q[1] : -q[1]), z = j + 1 + (side == 0 ? q[1] : side == 1 ? -q[0] : q[0]); if (Math.Abs(land.StandY(x, z) - y) > .12 || Stone(x, z)) return false; } return true; }
        // step U1216: a large stone of the shore or of the garden lies there, or leans into it
        protected bool Stone(double x, double z) => land.Scree != null && land.Scree.Up(x, z) > .04;
        // where there is no house with a yard: the nearest two free level cells; i, j: as if a house stood behind them
        // a lawn right under a bank swallows the posts: rather one some steps further off
        const double FURTHER = 5;
        bool Upright(int i, int j, int high) { foreach (int s in new[] { -1, 1 }) if (Math.Abs(land.StandY(i + 1 + MIDDLE + s * .5, j + 2.02) - high * LandShape.STEP) > .07) return false; return true; }
        // step U1216: how much rather one goes further than to this lawn: a bank at the posts, a stone among them or before them, something that stands right behind the table or hides it from the front
        double Spoilt(int i, int j, int high)
        {
            double o = Upright(i, j, high) ? 0 : FURTHER; for (int side = 0; side < 2; side++) { if (!Bare(i + side, j + 3, high)) o += HIDDEN; if (!Bare(i + side, j + 1, high)) o += CLOSE; int e = side == 0 ? i - 1 : i + 2; if (!Bare(e, j + 2, high) || land.Heights[land.Idx(e, j + 2)] != high) o += 1; }
            foreach (var q in ABOUT) if (Stone(i + 1 + q[0], j + 1 + q[1])) return o + FURTHER; return o;
        }
        const double HIDDEN = 2, CLOSE = 1.5; static readonly double[][] ABOUT = { new[] { MIDDLE - .5, 1.02 }, new[] { MIDDLE + .5, 1.02 }, new[] { MIDDLE - .35, 2.2 }, new[] { MIDDLE, 2.35 }, new[] { MIDDLE + .35, 2.2 } };
        bool Bare(int i, int j, int high) { if (!land.Inb(i, j)) return false; int c = land.Idx(i, j); return land.Heights[c] <= high && land.Bld[c] == 0 && land.Obj[c] == 0 && land.Rock[c] == 0 && !Held(c); }
        protected bool Clearing(double x, double z, int far, out int i, out int j)
        {
            i = j = -1; double best = double.PositiveInfinity; int ci = (int)Math.Floor(x), cj = (int)Math.Floor(z); for (int di = -far; di <= far; di++) for (int dj = -far; dj <= far; dj++)
            {
                int a = ci + di, b = cj + dj; double d = Hyp(di + .5, dj); if (d >= best || !land.Inb(a, b)) continue; int high = land.Heights[land.Idx(a, b)]; if (high < 2 || !Room(a, b - 2, 0, high) || !Even(a, b - 2, 0, high) || land.Path[land.Idx(a, b)] != 0) continue; if ((d += Spoilt(a, b - 2, high)) >= best || (d += Blind(a, b - 2, 0, high)) >= best) continue; best = d; i = a; j = b - 2;
            }
            return i >= 0;
        }
        // the frame of the yard at that side of a house at i, j; steps: there are a house's steps in it, so high
        protected void Settle(int i, int j, int side, int high, bool stepped, double up)
        {
            Yards(i, j, side, out int ai, out int aj, out int ei, out int ej); C = land.Idx(ei, ej); left = land.Idx(ai, aj); X = (ai + ei + 1) / 2.0; Z = (aj + ej + 1) / 2.0; steps = stepped && side == 0; deck = up; dir = side == 0 ? 0 : side == 1 ? Math.PI / 2 : -Math.PI / 2;
            cx = i + 1 + TerraMath.Wdx(i + 1, j + 1); cz = j + 1 + TerraMath.Wdz(i + 1, j + 1); y0 = high * LandShape.STEP; Gy = y0;
        }
        protected static double Deck(Building b) => b.Style == "palm" ? .190 : b.Style == "snow" || b.Style == "pass" ? .110 : .085;
        // the table in the world, for those who walk past (Core/Bystanders); null: none stands
        public double[] Board { get; protected set; } public const double BOARDWIDE = .40;
        // whoever is not of the party and stands about where it is held goes a little further off (Folk.Festive)
        double asks; protected void Clear(double dt) { if ((asks -= dt) > 0) return; asks = .5; foreach (var f in folk.People) if (f.State == "idle" && f.Wait > .3 && Takes(folk.CellOf(f)) && !Holds(f) && folk.SceneFree(f)) f.Wait = .3; }
        public override bool Takes(int c) => St != "off" && (c == C || c == left);

        // where one looks to see all of them: the point, which way the house looks there, how wide it is (Runtime/FeastPanel); what is said over it, the words of a song that is sung just now
        public virtual void Middle(out double x, out double y, out double z, out double turn) { Out(MIDDLE + .06, 1.22, out x, out z); y = y0 + .42; turn = dir; }
        public virtual double Broad => .92; public string Whose { get; protected set; } = ""; public string Message = ""; public abstract string Title { get; } public virtual string Words => "";

        // step U1263: who can come at once: whoever has time, then a builder of this site, then one of another (in the first minutes of a game everybody builds), then somebody who can leave the work for a while
        protected Folk.Person Somebody(Building own1)
        {
            Folk.Person best = null; double least = 1e9; foreach (var f in folk.People) { if (Of(f) != null || f.Away || f.CarryR != null || f.Load || f.Rest || f.Hw || f.Ham) continue; bool free = f.Builds == 0 && folk.SceneFree(f), builds = f.JobKind == "build" && f.State == "work", own = builds && own1 != null && f.JobB == own1; if (!builds && f.Builds != 0) continue; if (!free && !builds && !folk.Spares(f) || !free && folk.SceneHolds != null && folk.SceneHolds(f)) continue; double d = Hyp(f.X - X, f.Z - Z) + (free ? 0 : own ? 10 : builds ? 18 : 30); if (d < least) { least = d; best = f; } }
            if (best == null) return folk.Yields?.Invoke(); if (!folk.SceneFree(best)) { if (best.JobKind == "build") folk.Callsaway(best); else if (!folk.Leaves(best)) return null; } return best;
        }

        // step U1269: who stands about just there with nothing to do steps aside; called as somebody comes to look, nobody sees them do it
        protected void Aside(double u, double v, double r)
        {
            Out(u, v, out double mx, out double mz); int ground = land.Heights[land.Idx((int)mx, (int)mz)]; foreach (var f in folk.People)
            {
                bool strolls = f.State == "walk" && f.Next == "idle" && f.Path != null; if (Of(f) != null || f.Hw || f.Away || f.Builds != 0 || !strolls && f.State != "idle") continue; if (Hyp(f.X - mx, f.Z - mz) >= r) { if (strolls && f.Path.Count > 0) { int end = f.Path[f.Path.Count - 1]; if (Hyp(end % land.W + .5 - mx, end / land.W + .5 - mz) < r) { f.Path = null; f.State = "idle"; f.Wait = .5; } } continue; } double at = Math.Atan2(f.X - mx, f.Z - mz); for (int k = 0; k < 84; k++)
                {
                    double w = at + (k % 12 + 1) / 2 * (k % 2 == 0 ? 1 : -1) * Math.PI / 6, d = r + .15 + .45 * (k / 12), x = mx + d * Math.Sin(w), z = mz + d * Math.Cos(w); int i = (int)Math.Floor(x), j = (int)Math.Floor(z); if (!land.Inb(i, j)) continue; int c = land.Idx(i, j); if (land.Heights[c] != ground || !folk.CanStep(c, c) || land.Obj[c] != 0 || land.Kept != null && Hyp(x - land.Kept[0], z - land.Kept[1]) < land.Kept[2] || folk.People.Exists(o => o != f && Hyp(o.X - x, o.Z - z) < .3)) continue;
                    f.X = x; f.Z = z; f.Path = null; f.State = "idle"; f.Wait = Math.Max(f.Wait, 3); break;
                }
            }
            TerraMath.Unwarp(mx, mz, out double hx, out double hz); Hush(hx, hz, r);
        }

        // steps U1290–U1291: who is on the way goes round this place while somebody looks at it from close by, and so does whoever sets out later: until land.Kept is let go
        void Hush(double mx, double mz, double r)
        {
            if (folk.Ways == null || land.Kept == null) return; folk.Ways.Hush(mx, mz, r); foreach (var f in folk.People) if (Of(f) == null && f.State == "walk" && f.Path != null && folk.Ways.Disturbs(f.X, f.Z, f.Path, f.Pi)) folk.Rounds(f); guests?.Rounds();
        }

        // ---- those who are there
        protected Actor Of(Folk.Person f) { foreach (var a in Actors) if (a.H == null && a.F == f) return a; return null; }
        protected Actor Of(Kids.Kid h) { foreach (var a in Actors) if (a.H == h) return a; return null; }
        public override bool Holds(Folk.Person f) => f != null && Of(f) != null;
        // from the end of its way over the map into the frame
        protected void Come(Actor a)
        {
            double x, z; if (a.H != null) { x = a.H.X; z = a.H.Z; a.H.Hop = 0; } else { var f = a.F; f.State = "idle"; f.Next = "idle"; f.Wait = 99; f.Hw = true; x = f.X; z = f.Z; }
            a.St = "come"; a.T = 0; double wx = x + TerraMath.Wdx(x, z) - cx, wz = z + TerraMath.Wdz(x, z) - cz, co = Math.Cos(dir), si = Math.Sin(dir); a.U = wx * co - wz * si; a.V = wx * si + wz * co;
        }

        // the steps are a slope from the ground to the boards
        protected virtual double Lift(double u, double v) => !steps || Math.Abs(u - MIDDLE) > .30 ? 0 : v < .72 ? deck : v > .97 ? 0 : (deck - .007) * Math.Min(1, (.97 - v) / .22);
        // a point of the house's frame, turned to the side where they are, in the world
        protected void Out(double u, double v, out double x, out double z) { double co = Math.Cos(dir), si = Math.Sin(dir); x = cx + u * co + v * si; z = cz - u * si + v * co; }
        protected void Stand(Actor a, double hop = 0)
        {
            Out(a.U, a.V, out double wx, out double wz); double x = wx, z = wz; for (int k = 0; k < 4; k++) { double nx = wx - TerraMath.Wdx(x, z); z = wz - TerraMath.Wdz(x, z); x = nx; } double lift = Lift(a.U, a.V), up = (lift > .001 ? y0 + lift - land.StandY(x, z) : 0) + hop;
            if (a.H != null) { a.H.X = x; a.H.Z = z; a.H.Hop = up; return; } var f = a.F; f.X = x; f.Z = z; f.Wait = 99; f.Set = false; f.DX = f.DZ = f.DY = 0; f.SitY = up;
        }
        protected void Turned(Actor a, double yaw, double dt, double quick = 8) => a.Rot += Wrap(yaw + dir - a.Rot) * Math.Min(1, dt * quick);
        protected void Look(Actor a, double u, double v, double dt) { if (Hyp(u - a.U, v - a.V) > .02) Turned(a, Math.Atan2(u - a.U, v - a.V), dt); }
        // a step towards a place: true when it is there
        protected bool Go(Actor a, double u, double v, double dt, double pace = PACE)
        {
            double du = u - a.U, dv = v - a.V, d = Hyp(du, dv), s = pace * dt; if (d > .03) Turned(a, Math.Atan2(du, dv), dt, 10); if (d <= s || d < 1e-6) { a.U = u; a.V = v; return true; } a.U += du / d * s; a.V += dv / d * s; return false;
        }
        protected double Hop(Actor a) => Reduced ? 0 : Math.Abs(Math.Sin(clock * 6.5 + a.Ph)) * .06;

        // ---- children may be asked too: what they say, how they stand, where their hands are (step U1215)
        public virtual string Says(Kids.Kid h) => null;
        public virtual void Pose(Kids.Kid h, ref Figure.Stance stance, ref Figure.Hands hands) { }
        public virtual void Grasp(Kids.Kid h, out Grips.At? right, out Grips.At? left) { right = left = null; }
        public bool Has(Kids.Kid h) => h != null && Of(h) != null;
        Kids guests; protected void Invites(Kids kids) { if (kids == null) return; guests = kids; var was = kids.Invited; kids.Invited = h => was != null && was(h) || St != "off" && St != "after" && Of(h) != null; }
        // it is over for somebody; a child goes home by itself: it is asked no longer
        protected void Frees(Actor a, double from, double to) { if (a.H != null) { a.H.Hop = 0; return; } a.F.Hw = false; a.F.SitY = 0; Free(a.F, from, to); }
        // still of the party, or on the way to it; a child that has just come takes its place
        protected bool Stays(Actor a) { if (a.H == null) return folk.People.Contains(a.F) && (a.St == "way" ? a.F.Next == Hook : a.F.State == "idle"); if (a.St == "way" && a.H.St == Kids.GUEST) Come(a); return a.H.Ok && Kids.Asked(a.H); }
        // hand in hand with a neighbour of the ring, so high over the ground: between them, nearer to whoever has the shorter arms
        protected static void Joins(Actor a, Actor o, double x, double y, double z, double high, double far, ref Grips.At? right, ref Grips.At? left)
        {
            Drawn(o, out double ox, out double oy, out double oz); double mine = a.H != null ? CHILD : 1, its = o.H != null ? CHILD : 1, k = mine / (mine + its); Reach(a, x, y, z, x + (ox - x) * k, y + (oy - y) * k + high * (.35 + .65 * Math.Min(mine, its)), z + (oz - z) * k, ref right, ref left, far);
        }
        // where somebody stands as it is drawn
        public static void Drawn(Actor a, out double x, out double y, out double z) { if (a.H == null) { Folk.Drawn(a.F, out x, out y, out z); return; } x = a.H.X + a.H.Wx; y = a.H.Y; z = a.H.Z + a.H.Wz; }
        // a hand to a point of the world, if it reaches so far; from the feet, turned as they are, a child's by the size of its body
        protected static void Reach(Actor a, double x, double y, double z, double px, double py, double pz, ref Grips.At? right, ref Grips.At? left, double far)
        {
            double size = a.H != null ? CHILD : 1, s = Math.Sin(a.Rot), c = Math.Cos(a.Rot), dx = (px - x) / size, dz = (pz - z) / size, u = dx * c - dz * s, w = dx * s + dz * c, v = (py - y) / size; double Off(int e) { double p = u - e * Grips.ARM_X, q = v - Grips.ARM_Y; return Math.Sqrt(p * p + q * q + w * w); }
            bool l = left.HasValue ? false : right.HasValue || u > 0; if (Off(l ? 1 : -1) > far) return; if (l) left = new Grips.At(u, v, w); else right = new Grips.At(u, v, w);
        }
    }
}
