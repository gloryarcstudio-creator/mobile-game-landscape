// Step U1290: a flat stone hops over the water of the bay (rules: Core/Skimming, models: Core/Skimware, the look: Runtime/SkimPanel). A child stands at the edge of the water, a neighbour and another child beside it; they count aloud and wish for
// something. The shore is the one from which one sees the fireworks (Core/Skyfirelife). The frame: v out over the water, u to the left of whoever looks
// that way, 0 that spot of the shore (Core/Gathering).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Skimlife : Gathering
    {
        public const double HEIGHT = .78, BEHIND = 1.72, TILT = .30, FOLLOWS = 1.9, ANGLE = 52;      // the eye over the ground, behind whoever throws; how steeply it looks down; so far at most it goes out after the stone; its angle
        // who throws: so far to the side if there is room, so far from the edge of the water; who watches: so far from there
        static readonly double[] HERE = { .30, .15, .45, 0, .60, -.20, -.45, .80 }, BESIDE = { -.80, .62, -1.10, .95, -.58, 1.25, -1.40, .46 }; const double BACK = .24;
        public Skimming Play { get; private set; } public Actor Who { get; private set; } public bool Watched; public Action<bool> Ended; public Action<Actor> Greet; public Action<int> Counted; public Action<double, double, double, double, double, double, bool> Flat; readonly Func<Skyfirelife> shores; readonly Kids kids;
        readonly Part[] stone = new Part[Skimming.KINDS]; readonly Part pile, bell, ding, hoop, cask, flag, ripple, lamp, flame; readonly Light glow, halo; readonly double[] home = new double[16], float1 = new double[16], held = new double[16]; double edge, swing, swings, joy, follow, sinks, sinkU, sinkV, glad, turns; int spot, wishes = -1, teller; double wishT;
        public sealed class Ring1 { public double U, V, T, R, K; } readonly List<Ring1> rings = new List<Ring1>();

        protected override string Hook => "skim"; public override string Title => "Пускать блинчики"; public bool On => St == "on"; public double Turn => dir; public int Spot => spot; public double Yard => y0;
        public Skimlife(LandShape land, Lands lands, Construction sites, Folk folk, Kids kids, Func<Skyfirelife> shores) : base(land, lands, sites, folk, 1290)
        {
            this.kids = kids; this.shores = shores; for (int k = 0; k < stone.Length; k++) stone[k] = NewPart("own_sk_p" + k, 3, true); pile = NewPart("own_sk_pile", 1, true); bell = NewPart("own_sk_bell", 1, true); ding = NewPart("own_sk_ding", 1, true); hoop = NewPart("own_sk_hoop", 1, false); cask = NewPart("own_sk_cask", 2, true); flag = NewPart("own_sk_flag", 1, true); ripple = NewPart("rs_dk_ring", 48, false, 0xeef6f8, .75);
            lamp = NewPart("own_stl_lamp", 1, true); flame = NewPart("rs_wm_core", 1, false, 0xffd27a); glow = NewLight(0xffb45a, false); glow.Far = 2.6; glow.Walks = true; halo = NewLight(0xffb45a, false); X = Z = -1e3; Invites(kids);
        }

        // ---- where: the edge of the water before a place of the shore; water that stays water for the stone
        bool Sea(double u, double v) { Out(u, v, out double wx, out double wz); TerraMath.Unwarp(wx, wz, out double x, out double z); int i = (int)Math.Floor(x), j = (int)Math.Floor(z); if (!land.Inb(i, j)) return true; int c = land.Idx(i, j); return land.Heights[c] < 2 && land.BridgeAt[c] == 0 && land.Bld[c] == 0 && land.Rock[c] == 0 && !land.Planked(c) && land.StandY(x, z) < LandShape.WATER - .03; }
        bool Dry(double u, double v) { Out(u, v, out double wx, out double wz); TerraMath.Unwarp(wx, wz, out double x, out double z); int i = (int)Math.Floor(x), j = (int)Math.Floor(z); if (!land.Inb(i, j)) return false; int c = land.Idx(i, j); double h = land.StandY(x, z); return folk.Walkable(c) && land.Bld[c] == 0 && land.Obj[c] == 0 && land.Rock[c] == 0 && !land.Planked(c) && !sites.WaterAt(c) && !lands.Hidden(c) && !land.Burns(c) && h > LandShape.WATER + .015 && Math.Abs(h - y0) < .34 && !Stone(x, z); }
        double Edge(double u) { for (double v = -1.2; v < 2.6; v += .05) if (Sea(u, v)) return v; return 9; }
        double Ground(double u, double v) { Out(u, v, out double x, out double z); TerraMath.Unwarp(x, z, out double a, out double b); return land.StandY(a, b) - y0; }
        bool Stands(double u, out double v) { double e = Edge(u); for (double back = BACK; back < BACK + .5; back += .08) { v = e - back; if (Dry(u, v)) return true; } v = 0; return false; }
        // a place at the water: where nobody stands, and not far before or behind whoever throws
        bool Place(out double u, out double v) { for (int again = 0; again < 2; again++) foreach (double k in Who == null ? HERE : BESIDE) { u = Who == null ? k : Who.U + k; double x = u; if (Stands(u, out v) && (again > 0 || !Litter(u, v, .30)) && (Who == null ? Sea(u - .2, v + 1.2) : Math.Abs(v - Who.V) < .55 && !Actors.Exists(a => Math.Abs(a.U - x) < .30))) return true; } u = v = 0; return false; }
        // shells, driftwood and heaps of pebbles that lie about here (Core/Strewn): nobody stands in them
        readonly List<Lawn.Sprig> about = new List<Lawn.Sprig>(); void About() { about.Clear(); var lies = new Strewn(land, land.Green, lands.Hidden); int i = spot % land.W, j = spot / land.W; for (int dj = -2; dj <= 2; dj++) for (int di = -2; di <= 2; di++) if (land.Inb(i + di, j + dj)) lies.Fill(land.Idx(i + di, j + dj), 0, about); about.RemoveAll(s => s.Kind != Strewn.SHELL && s.Kind != Strewn.WHELK && s.Kind != Strewn.DRIFT && s.Kind != Strewn.PEBBLES); }
        bool Litter(double u, double v, double r) { Out(u, v, out double x, out double z); foreach (var s in about) if (Hyp(s.X - x, s.Z - z) < (s.Kind == Strewn.DRIFT ? r + .1 : r)) return true; return false; }
        // the lamp of the evening: beside whoever throws, where nobody stands
        void Lamps() { lampU = Who.U + .36; lampV = Who.V; foreach (double r in new[] { .24, .10 }) foreach (double back in new[] { .02, -.12, -.26 }) foreach (double k in new[] { -.36, .36, -.48, .48, -.28, .28 }) { double u = Who.U + k, v = Who.V + back; if (Dry(u, v) && !Litter(u, v, r) && !Actors.Exists(a => Math.Abs(a.U - u) < .24)) { lampU = u; lampV = v; return; } } }
        double lampU, lampV;
        public bool Calls => On || shores() is Skyfirelife s && !s.On && s.Calls;

        // ---- who
        Kids.Kid Small() { if (kids == null) return null; Kids.Kid best = null; double least = 1e9; foreach (var h in kids.List) { if (!kids.Idle(h) || Of(h) != null) continue; double d = Hyp(h.X - X, h.Z - Z); if (d < least) { least = d; best = h; } } return best; }
        Folk.Person Tall() { Folk.Person best = null; double least = 1e9; foreach (var f in folk.People) { if (Of(f) != null || f.Away || f.CarryR != null || f.Load || f.Rest || f.Hw || f.Ham || f.Builds != 0) continue; bool strolls = f.State == "walk" && f.Next == "idle" && f.Path != null; if (!strolls && !folk.SceneFree(f)) continue; double d = Hyp(f.X - X, f.Z - Z) + (strolls ? 4 : 0); if (d < least) { least = d; best = f; } } return best ?? (Actors.Count == 0 ? Somebody(null) : null); }
        Actor Comes(int k, bool young)
        {
            if (!Place(out double u, out double v)) return null; Actor a; if (young && Small() is Kids.Kid h) { h.Ok = true; h.St = Kids.GUEST; h.Next = null; h.Path = null; h.Play = -1; h.Grow = 1; h.Hop = 0; a = new Actor { H = h }; } else { if (young && k > 0) return null; var f = Tall(); if (f == null) return null; f.Path = null; f.State = "idle"; f.Next = "idle"; f.Wait = 99; f.Hw = true; a = new Actor { F = f }; }
            double x = a.H != null ? a.H.X : a.F.X, z = a.H != null ? a.H.Z : a.F.Z; int c = land.Inb((int)x, (int)z) ? land.Idx((int)x, (int)z) : -1; a.From = c >= 0 && c != C && folk.PathTo(C, c, 200) == null ? c : -1; a.K = k; a.U = u; a.V = v; a.St = "here"; a.T = 9; a.Rot = dir; Actors.Add(a); Stand(a); return a;
        }
        public string Called(Actor a) => a == null ? "" : a.H != null ? Doings.KidName(a.H.K) : Folk.Name(folk.People.IndexOf(a.F)); public Actor Teller => teller < Actors.Count ? Actors[teller] : Who;
        // met, best: what the player has done so far
        public bool Start(int met, int best)
        {
            if (On) return true; if (!Calls || !shores().Shore(out double x, out double z, out int cell, out double yaw)) return false; if (Crowd != null && Crowd(x, z)) return false; spot = cell; dir = yaw; cx = x + TerraMath.Wdx(x, z); cz = z + TerraMath.Wdz(x, z); y0 = land.StandY(x, z); Gy = y0; X = x; Z = z; C = cell; steps = false; St = "on"; Actors.Clear(); rings.Clear(); About(); Who = Comes(0, true); if (Who == null) { Leave(); return false; }
            Comes(1, false); Comes(2, true); Comes(3, true); Lamps(); edge = Edge(Who.U); double s = Size(Who); Play = new Skimming(met, best, () => Rand() * .9999, g => g.Kind == Skimming.COUNT || Afloat(g)) { U0 = Who.U - .17 * s, V0 = Who.V + .24 * s, Y0 = y0 + Ground(Who.U, Who.V) + .30 * s - LandShape.WATER, Wet = Sea }; Play.Again();
            Play.Hops = Hops1; Play.Sinks = Sinks1; Play.Bells = Bells1; Play.Lets = () => { Hiss(500, 1500, .22, .020, 1.1); Press(Sound.Feel.Tap); }; Play.Ends = Ends1; swing = swings = joy = follow = glad = 0; sinks = 9; wishes = -1; teller = Actors.Count > 1 ? 1 : 0; wishT = 0; land.Kept = new[] { X, Z, 3.6 }; land.Alone = new[] { X, Z, 2.6 }; Aside(Who.U, Who.V - .9, 1.5); Aside(Who.U - .2, Who.V - BEHIND, .9); return true;
        }
        bool Afloat(Skimming.Goal g) { double r = g.Kind == Skimming.HOOP || g.Kind == Skimming.GATE ? .75 : .3; foreach (double a in new[] { -r, 0, r }) foreach (double b in new[] { -r, 0, r }) if (!Sea(g.U + a, g.V + b)) return false; return true; }
        static double Size(Actor a) => a.H != null ? CHILD : 1;
        void Leave() { foreach (var a in Actors) { if (a.From >= 0) { double x = a.From % land.W + .5, z = a.From / land.W + .5; if (a.H != null) { a.H.X = x; a.H.Z = z; } else { a.F.X = x; a.F.Z = z; } } if (a.H == null) a.F.RotX = 0; Frees(a, .3, 2.2); } Actors.Clear(); Who = null; St = "off"; C = -1; X = Z = -1e3; }
        public void Stop() { if (!On) return; land.Kept = land.Alone = null; Leave(); Play = null; rings.Clear(); Hide(); glow.On = halo.On = false; }
        public override bool Takes(int c) { if (!On || c < 0) return false; double x = c % land.W + .5, z = c / land.W + .5; return Hyp(x - X, z - Z) < 1.3; }

        // ---- what the stone does: each hop a note higher, rings, drops
        static readonly double[] NOTES = { 392, 440, 523.25, 587.33, 659.25, 783.99, 880, 1046.5, 1174.66, 1318.5, 1567.98, 1760, 2093, 2349.3 };
        void Hops1(Skimming.Hop h)
        {
            double k = Math.Min(1, .35 + h.Long * .4); rings.Add(new Ring1 { U = h.U, V = h.V, R = .10 + .26 * k, K = k }); if (rings.Count > 44) rings.RemoveAt(0); double f = NOTES[Math.Min(NOTES.Length - 1, h.Nth - 1)], far = 1 / (1 + .05 * h.V); Beep(f, .22, .022 * far, "triangle"); Beep(f * 2.01, .10, .007 * far, "sine"); Hiss(1800, 3600, .07, .014 * far, 1.4); Press(Sound.Feel.Cell); Counted?.Invoke(h.Nth);
            if (Play.Kind == Skimming.HOLED) Beep(1400 + 60 * h.Nth, .16, .004, "sine", 1750); Splash(h.U, h.V, 3 + (int)(5 * k), .45 + .65 * k); if (h.Inside) for (int n = 0; n < 3; n++) Beep(1046.5 * (1 + .25 * n), .18, .010, "triangle", 0, .05 + .07 * n);
        }
        void Sinks1(Skimming.Hop h) { sinks = 0; sinkU = h.U; sinkV = h.V; rings.Add(new Ring1 { U = h.U, V = h.V, R = .34, K = .8 }); Splash(h.U, h.V, 6, .9); Beep(300, .20, .030, "sine", 110); Hiss(900, 300, .14, .016, .9); }
        void Bells1(Skimming.Hop h) { swings = 1; Press(Sound.Feel.Firm); foreach (var (f, v, l) in new[] { (1318.5, .030, 1.6), (1975.5, .014, 1.2), (2637.0, .008, .9), (3322.0, .005, .5) }) Beep(f, l, v, "sine"); Splash(h.U, h.V, 3, .5); }
        void Splash(double u, double v, int n, double far) { if (Clod == null || Reduced) return; Out(u, v, out double x, out double z); double s = Math.Sin(dir), c = Math.Cos(dir); for (int k = 0; k < n; k++) { double w = 6.28 * Rand(), r = (.10 + .30 * Rand()) * far, on = .35 * far; Clod(x + .02 * Math.Cos(w), LandShape.WATER + .01, z + .02 * Math.Sin(w), r * Math.Cos(w) + on * s, (.5 + .8 * Rand()) * far, r * Math.Sin(w) + on * c, .45 + .25 * Rand(), (.010 + .009 * Rand()) / Clods.SIZE, 0xdff4f7); } }
        void Ends1(bool met) { joy = met ? 2.6 : Play.Now.Count >= 5 ? 1.5 : 0; if (met) { double[] f = { 659.25, 783.99, 987.77, 1318.5 }; for (int k = 0; k < 4; k++) Beep(f[k], .22, .014, "triangle", 0, .10 + k * .09); } glad = 0; Ended?.Invoke(met); }

        // ---- the finger
        public bool Wind() { if (!On || !Play.Wind()) return false; Press(Sound.Feel.Tap); return true; }
        public bool Loose() => On && Play.Loose();

        // ---- each frame
        static double Ease(double k) { k = Math.Max(0, Math.Min(1, k)); return k * k * (3 - 2 * k); }
        public override void Update(double dt, double t)
        {
            Hide(); clock += dt; glow.On = halo.On = false; if (!On) return; for (int k = Actors.Count - 1; k >= 0; k--) { var a = Actors[k]; if (Stays(a)) continue; if (a == Who) { Stop(); return; } Actors.RemoveAt(k); } Play.Update(dt); if (!On) return;
            if (wishes != Play.Asks) { bool first = wishes < 0; wishes = Play.Asks; wishT = 0; if (Actors.Count > 1) teller = first ? 1 : 1 + teller % (Actors.Count - 1); if (!first || Watched) Greet?.Invoke(Teller); } wishT += dt; joy = Math.Max(0, joy - dt); swings *= Math.Exp(-.9 * dt); sinks += dt; turns += dt * (Play.St == "fly" ? 26 : 0);
            double to = Play.St == "wind" ? -.25 - .75 * Play.Power : Play.St == "swing" ? 1 : Play.St == "fly" && Play.T < .5 ? 1 : 0; swing += (to - swing) * Math.Min(1, dt * (Play.St == "swing" ? 16 : Play.St == "wind" ? 9 : 5)); Where(out double su, out double sv, out _, out bool up); double goes = Play.St == "fly" || Play.St == "rest" && Play.T < 1.1 ? Math.Min(FOLLOWS, .34 * Math.Max(0, sv - Play.V0)) : 0; follow += (goes - follow) * Math.Min(1, dt * (goes > follow ? 2.4 : 1.7));
            foreach (var a in Actors) Acts(a, dt); for (int k = rings.Count - 1; k >= 0; k--) if ((rings[k].T += dt) > 1.0) rings.RemoveAt(k); Things();
        }
        // where the stone is: in the hand, in the air, or last seen
        void Where(out double u, out double v, out double y, out bool flies) { flies = false; u = Play.U0; v = Play.V0; y = Play.Y0; if (Play.Now == null) return; if (Play.St == "fly") { flies = Play.Now.At(Play.T, out u, out v, out y); return; } if (Play.St == "rest") { u = sinkU; v = sinkV; y = 0; } }
        void Acts(Actor a, double dt)
        {
            a.T += dt; double yaw, hop = 0; Where(out double su, out double sv, out _, out _); bool after = Play.St == "fly" || Play.St == "rest"; double look = after ? Math.Atan2(su - a.U, Math.Max(.4, sv - a.V)) : .05 * Math.Sin(clock * .6 + a.Ph * 3); if (a == Who) { yaw = Play.St == "wind" ? -.95 * Math.Min(1, -swing * 1.3) + Play.Aim : Play.St == "swing" ? .35 * swing + Play.Aim : look * .8 - (Play.St == "hold" ? .22 : 0); } else { bool tells = a == Teller && Play.St == "hold" && wishT < 3.2; yaw = tells ? Math.Atan2(Who.U - a.U, Who.V - a.V) * .55 : after ? look * .9 : Math.Atan2(Play.U0 - a.U, 1.1) * .8 + look; }
            Turned(a, yaw, dt, a == Who && Play.St == "swing" ? 18 : 6); if (joy > 0 && !Reduced && (Play.Granted || a.H != null)) hop = Math.Abs(Math.Sin(clock * (a.H != null ? 8 : 6.5) + a.Ph)) * .07 * Math.Min(1, joy); Stand(a, hop); double bow = a == Who && Play.St == "take" ? .5 * Math.Sin(Math.PI * Ease(Play.T / Skimming.TAKES)) : 0; if (a.H == null) a.F.RotX += (bow - a.F.RotX) * Math.Min(1, dt * 9); else a.H.Tilt += (bow - a.H.Tilt) * Math.Min(1, dt * 9);
        }
        // the hand with the stone, in the frame: before the chest, drawn back beside the hip, then low forward and across
        void Hand(out double u, out double v, out double y)
        {
            double s = Size(Who), k = swing, back = Math.Max(0, -k), on = Math.Max(0, k); double pu = .085 + .10 * back + .06 * Math.Sin(Math.PI * on), pv = .155 - .25 * back + .09 * on, py = .245 - .035 * back + .05 * on; if (Play.St == "take") py -= .12 * Math.Sin(Math.PI * Ease(Play.T / Skimming.TAKES)); double a = Play.St == "wind" || Play.St == "swing" ? Play.Aim : 0; u = Who.U + (-pu * Math.Cos(a) + pv * Math.Sin(a)) * s; v = Who.V + (pv * Math.Cos(a) + pu * Math.Sin(a)) * s; y = Ground(Who.U, Who.V) + py * s;
        }
        void Things()
        {
            M4.Into(home, M4.T(cx, y0, cz), M4.RY(dir)); double sea = LandShape.WATER - y0, calm = Reduced ? .3 : 1; int kind = Play.Kind; double size = Who.H != null ? .90 : 1.05;
            if (Play.St == "fly" && Play.Now.At(Play.T, out double fu, out double fv, out double fy)) { double big = size * (1.25 + .22 * Math.Max(0, fv - Play.V0)); M4.Into(held, M4.T(fu, sea + fy + .012 * big, fv), M4.RY(Play.Now.Aim), M4.RX(-.10 - .25 * Math.Max(-.5, Math.Min(1, Play.Now.Tilt)))); stone[kind].Put(home, held, M4.RY(turns), M4.S(big, big, big)); }
            else if (Play.St is "hold" or "wind" or "swing" || Play.St == "take" && Play.T > .4) { Hand(out double u, out double v, out double y); double rock = Play.Rock; stone[kind].Put(home, M4.T(u, y, v), M4.RY(Play.Aim), M4.RX(-.62 * rock - .08), M4.S(size, size, size)); }
            if (kind == Skimming.AMBER && Play.St == "rest" && sinks > .7) { double q = Ease((sinks - .7) / .5), back = .25 * Math.Min(2, sinks - .7); stone[kind].Put(home, M4.T(sinkU, sea - .05 * (1 - q) + .006 * Math.Sin(clock * 3), sinkV - back), M4.RY(clock * .4), M4.S(1.8, 1.8, 1.8)); }
            pile.Put(home, M4.T(Who.U + .25, Ground(Who.U + .25, Who.V - .02) + .002, Who.V - .02), M4.RY(.6)); Goal1(sea, calm);
            foreach (var r in rings) foreach (double late in new[] { 0, .22 }) { double q = r.T - late; if (q <= .02 || q > .78) continue; double w = (.04 + r.R * 1.5 * q) * (late > 0 ? .8 : 1); Out(r.U, r.V, out double x, out double z); ripple.Put(M4.T(x, LandShape.WATER + .006, z), M4.S(w, 1, w)); }
            double eve = SStep(.25, .6, EveNow); if (eve <= 0) return; double lu = lampU, lv = lampV, lg = Ground(lu, lv); lamp.Put(home, M4.T(lu, lg + .17, lv)); flame.Put(home, M4.T(lu, lg + .17, lv)); Out(Who.U - .2, Who.V - .55, out double gx, out double gz); glow.On = true; glow.Meant = Watched; glow.X = gx; glow.Y = y0 + .62; glow.Z = gz; glow.Alpha = 0; glow.Power = 1.3 * eve; Out(lu, lv, out double hx, out double hz); halo.On = true; halo.X = hx; halo.Y = y0 + lg + .17; halo.Z = hz; halo.Size = .5; halo.Alpha = .45 * eve; halo.Power = .8 * eve; halo.Far = 1.7;
        }
        // what floats out there for this wish
        void Goal1(double sea, double calm)
        {
            var g = Play.Wish; if (g == null || g.Kind == Skimming.COUNT) return; double rise = Ease(wishT / .9), y = sea - .55 * (1 - rise), bob = (.014 * Math.Sin(clock * 1.5) + .007 * Math.Sin(clock * 2.3 + 1)) * calm, nod = .045 * Math.Sin(clock * 1.25 + .5) * calm, roll = .040 * Math.Sin(clock * 1.05) * calm; void Floats(double u, double v, double ph, double size = 1) => M4.Into(float1, M4.T(u, y + bob + .006 * Math.Sin(clock * 1.9 + ph), v), M4.RY(.5 + ph), M4.RX(nod * Math.Cos(ph) + .12 * swings * Math.Sin(clock * 5)), M4.RZ(roll), M4.S(size, size, size));
            if (g.Kind == Skimming.BELL) { Floats(g.U, g.V, 0); bell.Put(home, float1); ding.Put(home, float1, M4.T(0, Herds.SKHANG, 0), M4.RX(.75 * swings * Math.Sin(clock * 11) - nod * 1.5), M4.RZ(-roll)); }
            else if (g.Kind == Skimming.HOOP) hoop.Put(home, M4.T(g.U, y + .004 + bob * .5, g.V), M4.RY(clock * .03), M4.RX(nod * .25), M4.RZ(roll * .25)); else if (g.Kind == Skimming.GATE) foreach (int s in new[] { -1, 1 }) { Floats(g.U + s * (Skimming.GATEWIDE + .17), g.V, s * .9); cask.Put(home, float1); } else { Floats(g.U, g.V, 0, 1.1); flag.Put(home, float1); }
        }

        // ---- the eye; where the finger's preview lies in the world; where somebody's head is
        public void Eye(out double x, out double y, out double z, out double far, out double tilt, out double yaw)
        {
            double back = Who.V - BEHIND + follow, u = Who.U - .36 + .10 * follow, h = HEIGHT; double g = Ground(u, back); if (follow < .3) h = Math.Max(HEIGHT, g + .50); far = 1.6; tilt = TILT + .06 * (h - HEIGHT) - .04 * follow; yaw = dir; Out(u, back + far * Math.Cos(tilt), out x, out z); y = y0 + h - far * Math.Sin(tilt);
        }
        public void World(double u, double v, double y, out double x, out double yw, out double z) { Out(u, v, out x, out z); yw = LandShape.WATER + y; }
        public bool Stone1(out double x, out double y, out double z) { x = y = z = 0; if (!On) return false; if (Play.St == "fly" && Play.Now.At(Play.T, out double u, out double v, out double h)) { Out(u, v, out x, out z); y = LandShape.WATER + h; return true; } Hand(out u, out v, out h); Out(u, v, out x, out z); y = y0 + h; return Play.St is "hold" or "wind" or "swing"; }

        // ---- hands and words
        void Hands(Actor a, out Grips.At? right, out Grips.At? left1) { right = left1 = null; if (a != Who || Play.St == "fly" && Play.T > .35 || Play.St == "rest") return; Hand(out double u, out double v, out double y); Out(u, v, out double wx, out double wz); Drawn(a, out double ax, out double ay, out double az); Grips.At? other = null; Reach(a, ax, ay, az, wx, y0 + y, wz, ref right, ref other, .26); left1 = null; }
        public void Grasp(Folk.Person f, out Grips.At? right, out Grips.At? left1) { right = left1 = null; var a = Of(f); if (a != null) Hands(a, out right, out left1); }
        public override void Grasp(Kids.Kid h, out Grips.At? right, out Grips.At? left1) { right = left1 = null; var a = Of(h); if (a != null) Hands(a, out right, out left1); }
        void Posed(Actor a, ref Figure.Stance stance, ref Figure.Hands hands) { if (a == null) return; stance = Figure.Stance.Stand; hands = joy > 0 && (Play.Granted || a.H != null) && (a != Who || Play.St == "rest") ? Figure.Hands.Up : a == Teller && a != Who && Play.St == "hold" && wishT < 3.2 ? Figure.Hands.Talk : Figure.Hands.Down; }
        public void Pose(Folk.Person f, ref Figure.Stance stance, ref Figure.Hands hands) => Posed(Of(f), ref stance, ref hands); public override void Pose(Kids.Kid h, ref Figure.Stance stance, ref Figure.Hands hands) => Posed(Of(h), ref stance, ref hands);
        static string Does(bool mine) => mine ? "пускает блинчики по воде" : "считает, сколько раз прыгнет камешек"; public string Says(Folk.Person f) => Of(f) is Actor a ? Does(a == Who) : null; public override string Says(Kids.Kid h) => Of(h) is Actor a ? Does(a == Who) : null;
    }
}
