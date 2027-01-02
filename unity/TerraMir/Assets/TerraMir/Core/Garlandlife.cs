// Step U1289: a neighbour on a meadow holds a willow ring before the chest and the player weaves flowers into it (rules: Core/Garland, models: Core/Garlandware, the look: Runtime/GarlandPanel). When it is done the wreath is put on and stays
// on that head (Core/Wardrobe); then the next neighbour comes, every other one a child, and those who have theirs stand by and watch.
// The frame is the yard's (Core/Gathering): u to the right, v toward whoever looks.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Garlandlife : Gathering
    {
        public const double UP = .24, WU = MIDDLE, WV = 1.46, RAISE = 1.7, GLAD = 2.2, YOUNG = .76, LARGE = 1.28, MOTHS = 10; const int FAR = 14, WATCH = 3;      // how steeply one looks; where the neighbour stands; seconds: the wreath goes up to the head, they are glad; a child's wreath by a resident's; so much larger it is while one weaves, for the finger; from so many flowers on a butterfly comes
        static readonly double[][] BESIDE = { new[] { -.50, 1.02 }, new[] { .70, 1.00 }, new[] { -.86, 1.24 }, new[] { 1.02, 1.28 }, new[] { -.30, .78 }, new[] { .44, .76 } };
        readonly Kids kids; readonly Part[] flower = new Part[Garland.KINDS], wing = new Part[2]; readonly Part hoop, basket, jug, block, moth, lamp, flame; readonly Light glow, halo; readonly double[] home = new double[16], ring = new double[16];
        readonly double[] grown = new double[Garland.PLACES], turn1 = new double[Garland.PLACES]; readonly HashSet<object> served = new HashSet<object>(); double stage, sway, lean = Herds.WRHELD; int spot = -1, seen;
        public Garland Play { get; private set; } public string Stage { get; private set; } = ""; public Actor Who { get; private set; } public bool Watched, Fingered; public double T => stage; public int Name { get; private set; } = -1; public string Line { get; private set; } = "";
        public Func<double, double, double, double, double, double, double, double> Sees; public Action<double, double, double, double, double, double, bool> Flat; public Action<Garland> Finished; public Action<Actor> Greet; bool quick;
        // petals that fall as a flower is woven in, and the note of each place: the two halves of the ring go up alike
        static readonly int[] PETAL = { 0xfdf6e0, 0x4a68e8, 0xe8432c, 0xf7c93a, 0xe88ab4, 0x7a70e0, 0x8f66d6, 0xd9a94e, 0x6fa33a }; static readonly double[] NOTES = { 392, 440, 523.25, 587.33, 659.25, 783.99, 880, 1046.5, 1174.66, 1318.5 };

        protected override string Hook => "garland"; public override string Title => "Сплести венок"; public bool On => St == "on"; public double Turn => dir; public int CellI { get; private set; } public int CellJ { get; private set; } public override bool Takes(int c) => On && c >= 0 && (c == C || c == left);
        public Garlandlife(LandShape land, Lands lands, Construction sites, Folk folk, Kids kids) : base(land, lands, sites, folk, 12890)
        {
            this.kids = kids; for (int k = 0; k < flower.Length; k++) flower[k] = NewPart("own_wr_f" + k, Garland.PLACES + 2, true); hoop = NewPart("own_wr_ring", 1, true); basket = NewPart("own_wr_basket", 1, true); jug = NewPart("own_wr_jug", 1, true); block = NewPart("own_gd_block", 2, true); moth = NewPart("own_wr_moth", 1, false); wing[0] = NewPart("own_wr_wing", 1, false); wing[1] = NewPart("own_wr_wingl", 1, false);
            lamp = NewPart("own_stl_lamp", 1, true); flame = NewPart("rs_wm_core", 1, false, 0xffd27a); glow = NewLight(0xffb45a, false); glow.Far = 2.4; glow.Walks = true; halo = NewLight(0xffb45a, false); X = Z = -1e3; Invites(kids);
        }

        // ---- where: a green lawn that one sees well
        protected override double Blind(int i, int j, int side, int high)
        {
            if (quick || On) return 0; double o = land.Green(land.Idx(i, j + 2)) && land.Green(land.Idx(i + 1, j + 2)) ? 0 : 24; for (int b = -2; b <= 3; b++) for (int a = -2; a <= 3; a++) if (!land.Inb(i + a, j + b)) o += .4; else { int c = land.Idx(i + a, j + b); if (land.Bld[c] != 0) o += 1.8; else if (!land.Green(c)) o += 1; else if (land.Path[c] != 0) o += .8; else if (land.Obj[c] != 0 || land.Rock[c] != 0) o += .4; } if (Sees == null) return o; Settle(i, j, side, high, false, 0); Out(WU, WV, out double x, out double z); double y = y0 + .30, free = 0; const double LONG = 1.1; foreach (double a in new[] { 0, .2, -.2 }) free = Math.Max(free, Sees(x, y, z, Math.Sin(dir + a) * Math.Cos(UP), Math.Sin(UP), Math.Cos(dir + a) * Math.Cos(UP), LONG) / LONG); C = left = -1; X = Z = -1e3; return o + (free > .97 ? 0 : 8 + 24 * (1 - free));
        }
        bool Place1(double x, double z, out int i, out int j) { if (Clearing(x, z, FAR, out i, out j)) return true; var hall = sites.Hall; return hall != null && Clearing(hall.I + 1, hall.J + 1, FAR, out i, out j); }
        bool any; double asks1 = -1e9; public bool Calls { get { if (clock - asks1 > 4 || clock < asks1) { asks1 = clock; quick = true; var hall = sites.Hall; any = On || Place1(hall != null ? hall.I + 1 : land.W / 2, hall != null ? hall.J + 1 : 20, out _, out _); quick = false; } return any; } }
        bool Level(double u, double v) { Out(u, v, out double wx, out double wz); TerraMath.Unwarp(wx, wz, out double a, out double b); int i = (int)Math.Floor(a), j = (int)Math.Floor(b); if (!land.Inb(i, j)) return false; int c = land.Idx(i, j); return folk.Walkable(c) && land.Bld[c] == 0 && land.Obj[c] == 0 && land.Rock[c] == 0 && land.StairCell[c] == 0 && !sites.WaterAt(c) && !lands.Hidden(c) && !land.Drowned(c) && Math.Abs(land.StandY(a, b) - y0) < .12 && !Stone(a, b); }

        // ---- who: whoever has no wreath of the player's yet, the nearest; every other time a child
        int Index(Actor a) => a.H != null ? a.H.K : folk.People.IndexOf(a.F);
        public string Whom => Who == null ? "" : Who.H != null ? Doings.KidName(Who.H.K) : Folk.Name(Index(Who));
        Kids.Kid Small() { if (kids == null) return null; Kids.Kid best = null; double least = 1e9; foreach (var h in kids.List) { if (!kids.Idle(h) || Of(h) != null) continue; double d = Hyp(h.X - X, h.Z - Z) + (Wardrobe.Crown(h.K, true) != null ? 40 : 0) + (served.Contains(h) ? 400 : 0); if (d < least) { least = d; best = h; } } return least < 400 ? best : null; }
        Folk.Person Tall()
        {
            Folk.Person best = null; double least = 1e9; for (int k = 0; k < folk.People.Count; k++) { var f = folk.People[k]; if (Of(f) != null || f.Away || f.CarryR != null || f.Load || f.Rest || f.Hw || f.Ham || f.Builds != 0) continue; bool strolls = f.State == "walk" && f.Next == "idle" && f.Path != null; if (!strolls && !folk.SceneFree(f)) continue; double d = Hyp(f.X - X, f.Z - Z) + (strolls ? 4 : 0) + (Wardrobe.Crown(k, false) != null ? 40 : 0) + (served.Contains(f) ? 400 : 0); if (d < least) { least = d; best = f; } } return best ?? Somebody(null);
        }
        bool Another(int woven, bool walks)
        {
            Actor a = null; if (woven % 2 == 1 && Small() is Kids.Kid h) { h.Ok = true; h.St = Kids.GUEST; h.Next = null; h.Path = null; h.Play = -1; h.Grow = 1; h.Hop = 0; a = new Actor { H = h }; served.Add(h); }
            if (a == null) { var f = Tall(); if (f == null) return false; f.Path = null; f.State = "idle"; f.Next = "idle"; f.Wait = 99; f.Hw = true; a = new Actor { F = f }; served.Add(f); }
            a.U = walks ? WU + .62 : WU; a.V = walks ? WV - .22 : WV; a.Rot = dir + (walks ? -1.2 : 0); a.St = "here"; Actors.Insert(0, a); Who = a; Stand(a); Wardrobe.Uncover(Index(a), a.H != null); Play = new Garland { Wish = (int)(Rand() * .999 * Garland.KINDS) }; for (int k = 0; k < grown.Length; k++) grown[k] = 0; Stage = walks ? "come" : "weave"; stage = 0; lean = Herds.WRHELD; spot = -1; seen = 0; Name = -1; Line = ""; mothT = 9; return true;
        }
        // woven: how many the player has woven so far; where nobody can come: false
        public bool Start(double x, double z, int woven)
        {
            if (On && Stage == "over") { Past(); return Another(woven, true); } if (On) return false; if (!Place1(x, z, out int i, out int j)) return false; CellI = i; CellJ = j; Settle(i, j, 0, land.Heights[land.Idx(i, j + 2)], false, 0); St = "on"; served.Clear(); if (!Another(woven, false)) { St = "off"; C = left = -1; X = Z = -1e3; return false; }
            land.Kept = new[] { X, Z, 3.0 }; Out(WU, WV + .1, out double qx, out double qz); land.Alone = new[] { qx, qz, 1.5 }; Aside(WU, WV + .35, 1.25); Aside(WU, WV - .9, .9); return true;
        }
        // whoever has the wreath steps back and looks on; the fourth goes home with it
        void Past() { var was = Who; Who = null; if (was == null) return; was.St = "past"; was.T = 0; was.K = -1; for (int k = 0; k < BESIDE.Length; k++) if (!Actors.Exists(o => o != was && o.St == "past" && o.K == k) && Level(BESIDE[k][0], BESIDE[k][1])) { was.K = k; break; } int n = 0; for (int k = 0; k < Actors.Count; k++) if (Actors[k].St == "past" && (++n > WATCH || Actors[k].K < 0)) { Gone(Actors[k]); Actors.RemoveAt(k--); } }
        void Gone(Actor a) { if (a.H == null) a.F.RotX = 0; else a.H.Tilt = 0; Frees(a, .3, 2.0); }
        public void Stop() { if (!On) return; land.Kept = land.Alone = null; Wardrobe.Uncover(-1, false); foreach (var a in Actors) Gone(a); Actors.Clear(); Who = null; St = "off"; Stage = ""; C = left = -1; X = Z = -1e3; Play = null; Fingered = false; Hide(); glow.On = halo.On = false; }

        // ---- the finger on the ring
        double Size => (Who?.H != null ? YOUNG : 1) * large; double large = LARGE;
        // where the way of sight meets the ring: the place, −1: beside it; drags: a finger that is on its way may be further off
        public int Touch(double x, double y, double z, double dx, double dy, double dz, bool drags = false)
        {
            if (!On || Stage != "weave") return -1; double co = Math.Cos(dir), si = Math.Sin(dir), ox = x - cx, oz = z - cz, u = ox * co - oz * si, v = ox * si + oz * co, w = y - y0, du = dx * co - dz * si, dv = dx * si + dz * co, s = Size, nx = ring[4] / s, ny = ring[5] / s, nz = ring[6] / s, fall = du * nx + dy * ny + dv * nz; if (Math.Abs(fall) < 1e-6) return -1;
            double far = ((ring[12] - u) * nx + (ring[13] - w) * ny + (ring[14] - v) * nz) / fall; if (far <= 0) return -1; double px = u + du * far - ring[12], py = w + dy * far - ring[13], pz = v + dv * far - ring[14], a = (px * ring[0] + py * ring[1] + pz * ring[2]) / (s * s), b = (px * ring[8] + py * ring[9] + pz * ring[10]) / (s * s), r = Hyp(a, b) / Herds.WRRING; if (r < (drags ? .30 : .58) || r > (drags ? 2.6 : 1.55)) return -1;
            double w1 = Math.Atan2(a, -b) / (2 * Math.PI) * Garland.PLACES; return ((int)Math.Round(w1) % Garland.PLACES + Garland.PLACES) % Garland.PLACES;
        }
        public void Spot(int place, out double wx, out double wy, out double wz) { var p = Herds.Wrplace(place, lean, 1); Point(p[12], p[13], p[14], out double u, out double v, out double y); Out(u, v, out wx, out wz); wy = y0 + y; }
        void Point(double a, double b, double c, out double u, out double v, out double y) { u = ring[0] * a + ring[4] * b + ring[8] * c + ring[12]; y = ring[1] * a + ring[5] * b + ring[9] * c + ring[13]; v = ring[2] * a + ring[6] * b + ring[10] * c + ring[14]; }
        public int Draw(int place) { if (Stage != "weave" || place < 0) return 0; return Play.Draw(place, Set); }
        public bool Undo() => Stage == "weave" && Play.Undo((p, k) => { grown[p] = k < 0 ? 0 : .6; seen = Math.Min(seen, Play.Count); });
        void Set(int p, int kind)
        {
            grown[p] = 0; turn1[p] = (Rand() - .5) * .8; int high = p <= Garland.PLACES / 2 ? Garland.PLACES / 2 - p : p - Garland.PLACES / 2; if (kind < 0) { Press(Sound.Feel.Tap); Hiss(900, 400, .07, .016, .9); Falls(p, Garland.LEAVES, 2); return; }
            Press(Sound.Feel.Cell); double f = NOTES[Math.Min(NOTES.Length - 1, high)]; Beep(f, .34, .017, "triangle"); Beep(f * 2, .22, .005, "sine"); Falls(p, kind, Rand() < .5 ? 2 : 1); if (spot >= 0 && Math.Abs((p - spot + 27) % 18 - 9) <= 2) Shoo();
        }
        void Falls(int p, int kind, int n) { if (Clod == null || Reduced) return; Spot(p, out double x, out double y, out double z); for (int k = 0; k < n; k++) { double w = 6.28 * Rand(); Clod(x + .01 * Math.Sin(w), y - .004, z + .01 * Math.Cos(w), .10 * Math.Sin(w) + .12 * Math.Sin(dir), .15 + .25 * Rand(), .10 * Math.Cos(w) + .12 * Math.Cos(dir), .8, (.0032 + .0020 * Rand()) / Clods.SIZE, PETAL[kind]); } }
        // it is done: up to the head
        public bool Wear() { if (Stage != "weave" || !Play.Enough) return false; Stage = "lift"; stage = 0; Name = Play.Name; Fingered = false; Press(Sound.Feel.Firm); double[] f = { 392, 523.25, 659.25, 784 }; for (int k = 0; k < 4; k++) Beep(f[k], .5, .014, "triangle", 0, .12 + k * .16); return true; }

        // ---- each frame
        static double Ease(double k) { k = Math.Max(0, Math.Min(1, k)); return k * k * (3 - 2 * k); }
        static double Springs(double k) => k >= 1 ? 1 : k <= 0 ? 0 : 1 + 2.4 * Math.Pow(k - 1, 3) + 1.4 * Math.Pow(k - 1, 2);
        public override void Update(double dt, double t)
        {
            Hide(); clock += dt; glow.On = halo.On = false; if (!On) return; for (int k = Actors.Count - 1; k >= 0; k--) if (!Stays(Actors[k])) { if (Actors[k] == Who) { Stop(); return; } Actors.RemoveAt(k); } if (Who == null) { Stop(); return; }
            stage += dt; var a = Who; a.T += dt; double hop = 0, bow = 0; switch (Stage)
            {
                case "come": if (Go(a, WU, WV, dt, a.H != null ? .85 : .66)) { Stage = "weave"; stage = 0; Greet?.Invoke(a); } hop = Hop(a) * .35; break;
                case "weave": Turned(a, .05 * Math.Sin(clock * .5), dt, 5); break;
                case "lift": Turned(a, 0, dt, 5); bow = .10 * Math.Sin(Math.PI * Ease((stage - .45) / (RAISE - .45))); if (stage >= RAISE) { Stage = "glad"; stage = 0; Worn(); } break;
                case "glad": Turned(a, Reduced ? 0 : .9 * Math.Sin(stage * 4.2) * (1 - stage / GLAD), dt, 9); hop = Hop(a) * .6; if (stage > GLAD) { Stage = "over"; stage = 0; } break;
                default: Turned(a, .12 * Math.Sin(clock * .7), dt, 4); break;
            }
            if (a.H == null) a.F.RotX += (bow - a.F.RotX) * Math.Min(1, dt * 8); Stand(a, hop); foreach (var o in Actors) if (o != a) Watches(o, dt); for (int k = 0; k < grown.Length; k++) grown[k] = Math.Min(1, grown[k] + dt / .34); sway += ((Fingered || Reduced ? 0 : 1) - sway) * Math.Min(1, dt * 5); Ring1(a); Things(); Moth1(dt);
        }
        void Watches(Actor o, double dt) { o.T += dt; if (o.K >= 0 && Go(o, BESIDE[o.K][0], BESIDE[o.K][1], dt, .6)) Turned(o, Math.Atan2(WU - o.U, WV - o.V) * .55 + .10 * Math.Sin(clock * .6 + o.Ph * 3), dt, 5); Stand(o, Stage == "glad" ? Hop(o) * .4 : 0); }
        void Worn()
        {
            Wardrobe.Uncover(-1, false); Wardrobe.Crown(Index(Who), Who.H != null, Play.Saved); Line = Play.Worn(); Press(Sound.Feel.Firm); Greet?.Invoke(Who); if (Clod != null && !Reduced) { Spot(9, out double x, out double y, out double z); for (int k = 0; k < 18; k++) { int kind = Play.At[(int)(Rand() * .999 * Garland.PLACES)]; double w = 6.28 * Rand(), v = .2 + .3 * Rand(); Clod(x, y + .02, z, Math.Sin(w) * v, .7 + .5 * Rand(), Math.Cos(w) * v, .9 + .4 * Rand(), (.0036 + .0024 * Rand()) / Clods.SIZE, PETAL[kind < 0 ? Garland.LEAVES : kind]); } } Finished?.Invoke(Play);
        }
        // the ring: before the chest it looks at whoever looks; then up before the face and over the head, lying flat at last
        void Ring1(Actor a)
        {
            bool small = a.H != null; double r = a.Rot - dir, q = Stage == "lift" ? stage / RAISE : Stage == "glad" || Stage == "over" ? 1 : 0, up = Ease(q / .78), over = Ease((q - .30) / .62), high = small ? .108 : .192, far = small ? .086 : .122, top = small ? .2755 : .4300; large = LARGE + (1 - LARGE) * over; double s = Size; double y = high + (top + (small ? .03 : .045) * Math.Sin(Math.PI * Math.Min(1, q * 1.02)) - high) * up, f = far * (1 - over) + .003 * over + .030 * Math.Sin(Math.PI * up) * s, tilt = (Math.PI / 2 - UP) * (1 - over) + .055 * over;
            double w = sway * (1 - up); y += w * .0016 * Math.Sin(clock * 1.3); double side = w * .030 * Math.Sin(clock * .8), roll = w * .018 * Math.Sin(clock * 1.07 + 1); lean = Herds.WRHELD + (Herds.WRWORN - Herds.WRHELD) * over; M4.Into(ring, M4.T(a.U + Math.Sin(r) * f, y, a.V + Math.Cos(r) * f), M4.RY(r + side), M4.RX(tilt), M4.RY(roll), M4.S(s, s, s));
        }
        void Things()
        {
            M4.Into(home, M4.T(cx, y0, cz), M4.RY(dir)); if (Stage != "glad" && Stage != "over") { hoop.Put(home, ring); for (int k = 0; k < Garland.PLACES; k++) if (Play.At[k] is int kind && kind >= 0) { double g = Springs(grown[k]); flower[kind].Put(home, ring, Herds.Wrplace(k, lean, Herds.WRHEAD * Math.Max(.01, g)), M4.RY(kind >= Garland.LAVENDER && kind != Garland.LEAVES ? turn1[k] * .25 : turn1[k] + (1 - Math.Min(1, grown[k])) * 1.4)); } }
            const double BU = -.235, JU = .405, V1 = 1.30; block.Put(home, M4.T(BU, 0, V1), M4.S(.66, .66, .66)); basket.Put(home, M4.T(BU, .070, V1), M4.RY(.35), M4.S(.80, .80, .80)); block.Put(home, M4.T(JU, 0, V1 - .02), M4.RY(1.9), M4.S(.46, .62, .46)); jug.Put(home, M4.T(JU, .066, V1 - .02), M4.RY(-.5), M4.S(.86, .86, .86));
            Out(WU, V1, out double fx, out double fz); Flat?.Invoke(fx, fz, Math.Cos(dir), Math.Sin(dir), .46, .22, true); double eve = EveNow; if (eve <= .25) return; double e1 = Math.Min(1, (eve - .25) / .35); const double LU = .30, LV = 1.56; lamp.Put(home, M4.T(LU, .17, LV)); flame.Put(home, M4.T(LU, .17, LV)); Out(WU - .10, WV + .35, out double gx, out double gz); glow.On = true; glow.Meant = Watched; glow.X = gx; glow.Y = y0 + .55; glow.Z = gz; glow.Alpha = 0; glow.Power = 1.9 * e1; Out(LU, LV, out double ax, out double az); halo.On = true; halo.X = ax; halo.Y = y0 + .12; halo.Z = az; halo.Size = .5; halo.Alpha = .42 * e1; halo.Power = .9 * e1; halo.Far = 1.6;
        }

        // ---- a butterfly: it comes when there is something to look at, sits on one flower after the other and moves off before a finger
        readonly double[] fly = { 0, 0, 0 }, from = { 0, 0, 0 }; double mothT = 9, stays1, flaps; bool sits; public bool Mothy => spot >= 0;
        void Shoo() { Choose(); } void Choose() { int at = -1; for (int k = 0; k < 12 && at < 0; k++) { int p = (int)(Rand() * .999 * Garland.PLACES); if (p != spot && Play.At[p] >= 0 && Play.At[p] != Garland.LEAVES) at = p; } if (at < 0) { spot = -1; return; } for (int k = 0; k < 3; k++) from[k] = fly[k]; spot = at; mothT = 0; sits = false; stays1 = 4 + 5 * Rand(); }
        void Moth1(double dt)
        {
            if (spot < 0) { if (Stage == "weave" && Play.Count >= MOTHS && seen < MOTHS) { seen = Play.Count; fly[0] = WU + .55; fly[1] = .62; fly[2] = WV - .30; Choose(); } return; } if (Stage == "weave" && Play.At[spot] < 0) { Shoo(); if (spot < 0) { seen = 0; return; } }
            mothT += dt; const double LONG = 1.5; var p = Herds.Wrplace(spot, lean, 1); double lift = .0105; Point(p[12] + p[4] * lift, p[13] + p[5] * lift, p[14] + p[6] * lift, out double u, out double v, out double y); double q = Ease(mothT / LONG), turn = 0, open; if (Stage is "glad" or "over") y += .004;
            if (q < 1) { double w = 1 - q, a = mothT * 7; fly[0] = from[0] + (u - from[0]) * q + .05 * w * Math.Sin(a) * Math.Min(1, mothT * 3); fly[1] = from[1] + (y - from[1]) * q + .07 * Math.Sin(Math.PI * q) + .018 * w * Math.Sin(a * 1.7); fly[2] = from[2] + (v - from[2]) * q + .06 * Math.Sin(Math.PI * q); flaps += dt * 42; open = .15 + .95 * Math.Abs(Math.Sin(flaps * .5)); turn = Math.Atan2(u - from[0], .2) + .5 * Math.Sin(a * .6); }
            else { if (!sits) { sits = true; flaps = 0; } fly[0] = u; fly[1] = y; fly[2] = v; flaps += dt; open = Reduced ? .5 : .22 + .62 * Math.Pow(.5 + .5 * Math.Sin(flaps * 1.9), 2); turn = spot * 1.3; if (mothT > stays1 + LONG && Stage == "weave") { Choose(); if (spot < 0) return; } }
            // sitting it lies on the flower, flying it is level
            double k1 = Ease((q - .7) / .3); var n = new[] { p[4], p[5], p[6] }; Point(p[12] + n[0], p[13] + n[1], p[14] + n[2], out double u1, out double v1, out double y1); Point(p[12], p[13], p[14], out double u2, out double v2, out double y2); double nu = (u1 - u2) * k1, ny = (y1 - y2) * k1 + 1 - k1, nv = (v1 - v2) * k1, yaw = Math.Atan2(nu, nv), pitch = Math.Atan2(Hyp(nu, nv), ny), size = (Who?.H != null ? .85 : 1) * 1.15; M4.Turn[] At(double roll) => new M4.Turn[] { M4.T(fly[0], fly[1], fly[2]), M4.RY(yaw), M4.RX(pitch), M4.RY(turn - yaw), M4.RZ(roll), M4.S(size, size, size) };
            void Put(Part part, double roll) { var m = At(roll); part.Put(home, M4.Mul(m[0], m[1], m[2], m[3]), m[4], m[5]); } Put(moth, 0); Put(wing[0], open); Put(wing[1], -open);
        }

        // ---- hands and words
        void Hands(Actor a, out Grips.At? right, out Grips.At? left1)
        {
            right = left1 = null; if (a != Who || Stage is "glad" or "over") return; foreach (int s in new[] { -1, 1 }) { double w = 1.45 * s, r = Herds.WRRING; Point(r * Math.Sin(w), -.005, -r * Math.Cos(w), out double u, out double v, out double y); Out(u, v, out double wx, out double wz); Drawn(a, out double ax, out double ay, out double az); Reach(a, ax, ay, az, wx, y0 + y, wz, ref right, ref left1, .24); }
        }
        public void Grasp(Folk.Person f, out Grips.At? right, out Grips.At? left1) { right = left1 = null; var a = Of(f); if (a != null) Hands(a, out right, out left1); }
        public override void Grasp(Kids.Kid h, out Grips.At? right, out Grips.At? left1) { right = left1 = null; var a = Of(h); if (a != null) Hands(a, out right, out left1); }
        void Posed(Actor a, ref Figure.Stance stance, ref Figure.Hands hands) { if (a == null) return; stance = Figure.Stance.Stand; hands = a == Who ? Stage == "glad" ? Figure.Hands.Up : Stage == "over" && stage < 2.4 ? Figure.Hands.Wave : Figure.Hands.Down : Stage == "glad" ? Figure.Hands.Up : a.T % 7 < 2.2 ? Figure.Hands.Talk : Figure.Hands.Down; }
        public void Pose(Folk.Person f, ref Figure.Stance stance, ref Figure.Hands hands) => Posed(Of(f), ref stance, ref hands); public override void Pose(Kids.Kid h, ref Figure.Stance stance, ref Figure.Hands hands) => Posed(Of(h), ref stance, ref hands);
        static string Does(bool mine) => mine ? "ждёт свой венок" : "любуется венками"; public string Says(Folk.Person f) => Of(f) is Actor a ? Does(a == Who) : null; public override string Says(Kids.Kid h) => Of(h) is Actor a ? Does(a == Who) : null;
        // what one looks at: the ring and the face over it; afterwards all of them with the wreath on
        public void Look(bool all, out double x, out double y, out double z, out double turn) { bool small = Who?.H != null; Out(WU, WV + (all ? 0 : .05), out x, out z); y = y0 + (all ? small ? .22 : .30 : small ? .074 : .170); turn = dir; }
        public bool Small1 => Who?.H != null;
    }
}
