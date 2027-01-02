// Step U1278: what is seen of hide-and-seek (rules: Core/Seeking, things: Core/Seekware, Runtime/SeekPanel). The children stand together in the village; while the player's eyes are shut each of them takes a place: a free level cell not far off that can be seen
// from some sides and not from all, near something that suits what it hides in. There they keep still and now and then cannot. Whoever has been found jumps out and waves. In the end all of them stand together again.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Seeklife : Gathering
    {
        public const int MANY = 5; public const double APART = 4, LEASTFAR = 3, JUMPS = .55, HIGHEYE = .74;      // so far apart (cells), so far from where they stood; the jump out; how steeply one looks down when it is asked what can be seen (radians)
        public sealed class Nest
        {
            public Seeking.Child Child; public Kids.Kid H; public Actor A; public int Cell; public double X, Z, Y, Wx, Wz, Yaw; public int Seen; public string By = "";      // X, Z: on the map, Wx, Wz: as drawn; Seen: from so many of eight sides; By: the building next to it
            internal double Step, Way = 1, Walks, Hop, Blink; internal Action<double> none;
        }
        public readonly List<Nest> Nests = new List<Nest>(); public Seeking Play { get; private set; } public Seekbook Book = new Seekbook(); public bool On => St == "on"; public Action<string, Nest> Heard; public Action Kept; public Func<double, double, double, double, double, double, double, double> Sees; public Action<double, double, double, double, double, double, bool> Flat; public Func<Building, string> Called;
        readonly Kids kids; readonly Part barrel, lid, bush, hay, pole, hat, line, sheet, crate, cap, boat, oar, boots, eyes; int from = -1; double near; bool together;

        protected override string Hook => "seek1"; public override string Title => "Прятки"; public override bool Arrive(Folk.Person f) => false;
        public Seeklife(LandShape land, Lands lands, Construction sites, Folk folk, Kids kids) : base(land, lands, sites, folk, 1278)
        {
            this.kids = kids; Invites(kids); barrel = NewPart("own_hs_barrel", 1, true); lid = NewPart("own_hs_lid", 1, true); bush = NewPart("own_hs_bush", 1, true); hay = NewPart("own_hs_hay", 1, true); pole = NewPart("own_hs_pole", 1, true); hat = NewPart("own_hs_hat", 1, true); line = NewPart("own_hs_line", 1, true); sheet = NewPart("own_hs_sheet", 1, true); crate = NewPart("own_hs_crate", 1, true); cap = NewPart("own_hs_cap", 1, true); boat = NewPart("own_hs_boat", 1, true); oar = NewPart("own_hs_oar", 1, true); boots = NewPart("own_hs_boots", 1, true); eyes = NewPart("own_hs_eyes", 4, false); X = Z = -1e3; C = -1;
        }

        // ---- who plays: the children who are not at a lesson nor asked elsewhere; those who are indoors come out
        bool Can(Kids.Kid h) => h.B != null && (!Kids.Asked(h) || h.St == Kids.GUEST && !(kids.Invited != null && kids.Invited(h)) && !(kids.Flown != null && kids.Flown(h))) && !((h.St == "play" || h.St == "walk" && h.Next == "play") && h.Pk == Kids.PK_SCHOOL) && !lands.Hidden(land.Idx(h.B.I, h.B.J));
        public int Players { get { if (On) return Nests.Count; int n = 0; if (kids != null) foreach (var h in kids.List) if (Can(h)) n++; return n; } }
        public int From => from;      // the cell where they stand together
        double[] Level(int c) { double x = c % land.W + .5, z = c / land.W + .5, y = land.StandY(x, z), far = 0; foreach (double a in new[] { -.3, .3 }) { far = Math.Max(far, Math.Abs(land.StandY(x + a, z) - y)); far = Math.Max(far, Math.Abs(land.StandY(x, z + a) - y)); } return new[] { y, far }; }
        bool Bare(int c) { int i = c % land.W, j = c / land.W; return Free(i, j, land.Heights[c]) && land.Path[c] == 0 && !Stone(i + .5, j + .5) && Level(c)[1] < .05; }
        // where they stand before and after: a lawn as large as possible, near the house of the first of them
        int Lawn(double x, double z)
        {
            int best = -1; double least = 1e9; for (int dj = -12; dj <= 12; dj++) for (int di = -12; di <= 12; di++) { int i = (int)x + di, j = (int)z + dj; if (!land.Inb(i, j)) continue; double d = Hyp(di, dj); if (d >= least || d > 12.5) continue; int c = land.Idx(i, j); if (!Bare(c)) continue; int high = land.Heights[c], room = 0; for (int q = 0; q < 8; q++) { int a = i + (q is 0 or 1 or 7 ? 1 : q is 3 or 4 or 5 ? -1 : 0), b = j + (q is 1 or 2 or 3 ? 1 : q is 5 or 6 or 7 ? -1 : 0); if (Free(a, b, high)) room++; } d += (8 - room) * 1.1; if (d >= least || room < 3) continue; if (Views(c, null) < 4) d += 5; if (d < least) { least = d; best = c; } } return best;
        }
        // from how many of eight sides one sees what stands there, as the map is looked at; to: which ones
        int Views(int c, bool[] to)
        {
            if (Sees == null) { if (to != null) for (int k = 0; k < 8; k++) to[k] = true; return 8; } double x = c % land.W + .5, z = c / land.W + .5, y = land.StandY(x, z) + .20, co = Math.Cos(HIGHEYE), si = Math.Sin(HIGHEYE); double wx = x + TerraMath.Wdx(x, z), wz = z + TerraMath.Wdz(x, z); int n = 0; for (int k = 0; k < 8; k++) { double a = k * Math.PI / 4; bool sees = Sees(wx, y, wz, Math.Sin(a) * co, si, Math.Cos(a) * co, 9) > 8.6; if (to != null) to[k] = sees; if (sees) n++; } return n;
        }
        // how well a place suits what one hides in there
        double Suits(int kind, int c)
        {
            int i0 = c % land.W, j0 = c / land.W; double house = 0, green = 0, water = 0, farm = 0, work = 0; for (int dj = -3; dj <= 3; dj++) for (int di = -3; di <= 3; di++) { int i = i0 + di, j = j0 + dj; if (!land.Inb(i, j)) continue; int q = land.Idx(i, j); double w = 1 / (.6 + Hyp(di, dj)); int b = land.Bld[q]; if (b > 0 && b <= sites.List.Count) { house += w; string t = sites.List[b - 1].T; if (t == "farm" || t == "stable") farm += w * 2; if (t is "market" or "fisher" or "pier" or "store" or "boats" or "bakery" or "sawmill") work += w * 2; } else if (land.Obj[q] != 0) { green += w; if (land.Obj[q] is 40 or 32 or 33) farm += w; } if (sites.WaterAt(q)) water += w; } double Most(double v) => Math.Min(2, v);
            return kind switch { 0 => Most(house), 1 => Most(green) * 1.2, 2 => Most(farm) + .4 * Most(green), 3 => Most(farm) + .3 * (2 - Most(house)), 4 => Most(house) * 1.1, 5 => Most(work) + .4 * Most(house), 6 => Most(green), _ => Most(water) * 1.5 };
        }

        public bool Start()
        {
            if (kids == null) return false; if (On) Stop(); Why = "no children"; var all = new List<Kids.Kid>(); foreach (var h in kids.List) if (Can(h)) all.Add(h); if (all.Count == 0) return false; double hx = CamX(), hz = CamZ(); all.Sort((a, b) => Hyp(a.B.I - hx, a.B.J - hz).CompareTo(Hyp(b.B.I - hx, b.B.J - hz))); Why = "no lawn"; from = -1; foreach (var h in all) { from = Lawn(h.B.I + 1, h.B.J + 1); if (from >= 0) break; } if (from < 0) return false; double x0 = from % land.W + .5, z0 = from / land.W + .5; all.Sort((a, b) => Hyp(a.B.I - x0, a.B.J - z0).CompareTo(Hyp(b.B.I - x0, b.B.J - z0))); int many = Math.Min(Math.Min(MANY, Book.Most), all.Count);
            Nests.Clear(); Why = "no places"; List<Nest> most = null; for (int k = 0; k < 6; k++) { if (Places(many, Book.Far + 2.5 * k, k < 3 ? APART : APART - 1)) { most = null; break; } if (most == null || Nests.Count > most.Count) most = new List<Nest>(Nests); }      /* in a narrow place some lie a little nearer or farther */ if (most != null) { Nests.Clear(); Nests.AddRange(most); } if (Nests.Count == 0) return false; while (all.Count > Nests.Count) all.RemoveAt(all.Count - 1); Why = ""; St = "on"; X = x0; Z = z0; C = from; Gy = land.StandY(x0, z0); K++; together = true; var c = ToCam(); double to = Math.Atan2(c[0], c[1]); var children = new List<Seeking.Child>(); for (int k = 0; k < Nests.Count; k++)
            {
                var h = all[k]; var n = Nests[k]; n.H = h; n.Child.K = h.K; children.Add(n.Child); h.Ok = true; h.St = Kids.GUEST; h.Next = null; h.Path = null; h.Play = -1; h.Grow = 1; h.Hop = 0; h.Rot = to; n.A = new Actor { H = h, K = k, St = "here", T = 9 }; Actors.Add(n.A);
            }
            near = to; Play = new Seeking(children, (int)(Rand() * 1e6)) { Heard = Happens }; clock = 0; Rings(); return true;
        }
        // one place for each, the first ones where nobody has been found yet
        bool Places(int many, double far, double apart)
        {
            Nests.Clear(); int i0 = from % land.W, j0 = from / land.W, r = (int)Math.Ceiling(far); var cells = new List<int>(); for (int j = j0 - r; j <= j0 + r; j++) for (int i = i0 - r; i <= i0 + r; i++) { double d = Hyp(i - i0, j - j0); if (d > far || d < LEASTFAR || !land.Inb(i, j)) continue; int c = land.Idx(i, j); if (Bare(c)) cells.Add(c); }
            var views = new Dictionary<int, int>(); foreach (int kind in Book.Order(() => Rand()))
            {
                if (Nests.Count == many) break; int best = -1; double most = -1e9; for (int q = 0; q < 46 && cells.Count > 0; q++)
                {
                    int c = cells[(int)(Rand() * cells.Count) % cells.Count]; double x = c % land.W + .5, z = c / land.W + .5; if (Nests.Exists(n => Hyp(n.X - x, n.Z - z) < apart)) continue; double good = Suits(kind, c) + Rand() * .5; if (good < most - .6) continue; if (!views.TryGetValue(c, out int seen)) views[c] = seen = Views(c, null); if (seen < 2) continue; good -= Math.Abs(seen - 5) * .22; if (good > most) { most = good; best = c; }
                }
                if (best < 0) continue; var side = new bool[8]; int n1 = Views(best, side); double bx = best % land.W + .5, bz = best / land.W + .5; double sx = 0, sz = 0; for (int k = 0; k < 8; k++) if (side[k]) { sx += Math.Sin(k * Math.PI / 4); sz += Math.Cos(k * Math.PI / 4); } int face = 0; double top = -9; for (int k = 0; k < 8; k++) { if (!side[k]) continue; double v = Math.Sin(k * Math.PI / 4) * sx + Math.Cos(k * Math.PI / 4) * sz + Rand() * .3; if (v > top) { top = v; face = k; } }
                Nests.Add(new Nest { Child = new Seeking.Child { Kind = kind }, Cell = best, X = bx, Z = bz, Y = land.StandY(bx, bz), Wx = bx + TerraMath.Wdx(bx, bz), Wz = bz + TerraMath.Wdz(bx, bz), Yaw = face * Math.PI / 4 + (Rand() - .5) * .5, Seen = n1, By = Near1(bx, bz), Blink = Rand() * 5 });
            }
            return Nests.Count == many;
        }
        string Near1(double x, double z) { Building best = null; double least = 7; foreach (var b in sites.List) { if (b.Ruin || !b.Done || lands.Hidden(land.Idx(b.I, b.J))) continue; double d = Hyp(b.I + 1 - x, b.J + 1 - z); if (d < least) { least = d; best = b; } } return best == null ? "" : Called != null ? Called(best) : Construction.DisplayName(best); }

        public void Stop() { if (!On) return; foreach (var a in Actors) Frees(a, .3, 1); Actors.Clear(); Nests.Clear(); Play = null; St = "off"; C = -1; X = Z = -1e3; Hide(); }
        public override bool Takes(int c) { if (!On || c < 0) return false; if (c == from) return true; foreach (var n in Nests) if (n.Cell == c) return true; return false; }
        void Happens(string what, Seeking.Child c)
        {
            var n = c == null ? null : Nests.Find(q => q.Child == c); if (what == "number" && Play.Said == 1) together = false; if (what == "found") { Book.Came(c.Kind); Kept?.Invoke(); Jumps(n); } else if (what == "over") { Book.Rounds++; Kept?.Invoke(); } Heard?.Invoke(what, n);
        }
        // after the last one: they stand where they began, the eyes of the player being shut for a moment
        public void Together() { if (!On || together) return; together = true; var c = ToCam(); near = Math.Atan2(c[0], c[1]); Rings(); }
        void Rings() { for (int k = 0; k < Nests.Count; k++) { double a = (k - (Nests.Count - 1) / 2.0) * .62, r = Nests.Count == 1 ? 0 : .42; var A = Nests[k].A; A.U = r * Math.Sin(a) * 1.25; A.V = -.12 + .24 * Math.Cos(a) * 1; } }
        void Jumps(Nest n) { var q = new Random(n.Cell); if (n.Child.Kind == 2) for (int k = 0; k < 16; k++) { double a = q.NextDouble() * 6.28, v = .25 + .5 * q.NextDouble(); Clod?.Invoke(n.Wx, n.Y + .20, n.Wz, Math.Cos(a) * v, .7 + .6 * q.NextDouble(), Math.Sin(a) * v, .9, .022, 0xd9a843); } if (n.Child.Kind == 1) for (int k = 0; k < 12; k++) { double a = q.NextDouble() * 6.28, v = .2 + .4 * q.NextDouble(); Clod?.Invoke(n.Wx, n.Y + .24, n.Wz, Math.Cos(a) * v, .5 + .5 * q.NextDouble(), Math.Sin(a) * v, .9, .022, 0x4f8a2c); } }

        // ---- what a finger looks for: where it is to be seen, and whether nothing stands before it; x, y, z: the eye
        public static double Middle1(int kind) => kind is 0 or 2 or 5 ? .15 : kind == 7 ? .09 : .20;
        public void At(Nest n, out double x, out double y, out double z) { double co = Math.Cos(n.Yaw), si = Math.Sin(n.Yaw); x = n.Wx + n.Step * co; y = n.Y + Middle1(n.Child.Kind); z = n.Wz - n.Step * si; }
        public bool Plain(Nest n, double ex, double ey, double ez) { if (Sees == null) return true; At(n, out double x, out double y, out double z); double dx = ex - x, dy = ey - y, dz = ez - z, l = Math.Sqrt(dx * dx + dy * dy + dz * dz); return l < .1 || Sees(x, y + .06, z, dx / l, dy / l, dz / l, l) > l - .6; }
        // who answers a call: the one nearest to where one looks
        public Nest Closest(double x, double z) { Nest best = null; double least = 1e9; foreach (var n in Nests) { if (n.Child.Found) continue; double d = Hyp(n.X - x, n.Z - z); if (d < least) { least = d; best = n; } } return best; }

        public override void Update(double dt, double t)
        {
            Hide(); if (!On) return; clock += dt; for (int k = Nests.Count - 1; k >= 0; k--) { var n = Nests[k]; if (n.H.Ok && Kids.Asked(n.H) && kids.List.Contains(n.H)) continue; if (!n.Child.Found && Play.Seeks) { n.Child.Found = true; n.Child.T = 9; } Actors.Remove(n.A); Play.Children.Remove(n.Child); Nests.RemoveAt(k); } if (Nests.Count == 0) { Stop(); return; } Play.Update(dt); if (!On) return;
            foreach (var n in Nests) { if (together) Waits(n, dt); else Hides(n, dt); if (St != "on") return; }
        }
        // together: they hop from one foot to the other and can hardly wait
        void Waits(Nest n, double dt)
        {
            cx = from % land.W + .5; cz = from / land.W + .5; double x = cx, z = cz; cx += TerraMath.Wdx(x, z); cz += TerraMath.Wdz(x, z); y0 = Gy; dir = near; steps = false; var a = n.A; Turned(a, a.K * .1 - .2, dt, 6); double hop = Reduced ? 0 : Play.Over ? Math.Abs(Math.Sin(clock * 7.5 + a.K * 1.3)) * .09 : Math.Sin(clock * 2.2 + a.K * 1.9) > .2 ? Math.Abs(Math.Sin(clock * 8 + a.K)) * .045 : 0; Stand(a, hop);
        }
        void Hides(Nest n, double dt)
        {
            var c = n.Child; var a = n.A; cx = n.Wx; cz = n.Wz; dir = n.Yaw; y0 = n.Y; steps = false; double k = Reduced ? Math.Min(c.Tell, .6) : c.Tell, out1 = c.Found ? Math.Min(1, c.T / JUMPS) : 0, fall = c.Found ? SStep(0, .75, c.T) : 0, shake = Reduced ? 0 : Math.Sin(clock * 23) * k; int kind = c.Kind; double u = 0, v = 0, hop = 0; bool walks = kind is 1 or 5 or 6 && !c.Found;
            if (walks && k > .5) { n.Step += n.Way * .16 * dt; if (Math.Abs(n.Step) > .17) { n.Step = .17 * Math.Sign(n.Step); n.Way = -Math.Sign(n.Step); } n.Walks += dt * 15; } double up = walks ? Math.Abs(Math.Sin(n.Walks)) * .010 * k : 0; M4.Into(home1, M4.T(n.Wx, n.Y, n.Wz), M4.RY(n.Yaw), M4.T(n.Step, 0, 0)); M4.Turn H = home1; n.Blink += dt; double lids = n.Blink % 3.7 < .14 || n.Blink % 9.1 < .12 ? .12 : 1, bow = Math.Sin(Math.PI * Math.Min(1, c.T / .75)) * (c.Found ? 1 : 0); void Eyes(double x, double y, double z, double lean = 0) { if (!c.Found) eyes.Put(H, M4.T(x, y, z), M4.RX(lean), M4.S(1, lids, 1)); }
            switch (kind)
            {
                case 0: barrel.Put(H, M4.RZ(shake * .025)); lid.Put(H, M4.T(-.30 * fall, (Herds.HSBARREL - .001 + .052 * k) * (1 - fall) + .005 * fall + .22 * bow, -.018 * k + .06 * fall), M4.RX(-.34 * k - 2 * Math.PI * fall), M4.RZ(shake * .05)); hop = -.118 + .075 * k; break;
                case 1: bush.Put(H, M4.T(0, .030 + .020 * k + up + .16 * bow - .035 * fall, -.27 * fall), M4.RX(-1.35 * fall), M4.RZ(shake * .05)); Eyes(.004, .205 + .02 * k + up, .158); hop = -.006 + up; break;
                case 2: hay.Put(H, M4.T(0, 0, -.16 * fall), M4.S(1 + .020 * shake + .12 * fall, 1 - .020 * shake - .34 * fall, 1 + .020 * shake + .12 * fall)); hop = -.105 + .085 * k; break;
                case 3: pole.Put(H, M4.RZ(shake * .02)); hop = .004 + .006 * k; break;
                case 4: line.Put(H, M4.RY(0)); sheet.Put(H, M4.T(-.155 * fall, Herds.HSLINE, 0), M4.RX((Reduced ? 0 : .045 * Math.Sin(clock * 1.7)) + shake * .05 - .5 * bow), M4.S(1 - .66 * fall, 1, 1 + 1.3 * fall));      /* drawn aside like a curtain */ v = -.085; u = .285 * k * n.Way; break;
                case 5: crate.Put(H, M4.T(0, .004 + .040 * k + up + .24 * bow + .105 * fall, -.30 * fall), M4.RX(-Math.PI / 2 * fall), M4.T(0, -.105 * fall, 0), M4.RZ(shake * .03)); Eyes(0, .112 + .04 * k + up, .1145); hop = -.112 + .040 * k + up; break;
                case 6: cap.Put(H, M4.T(0, Herds.HSCAP - .010 * (1 - k) + up + .10 * bow - .20 * fall, -.26 * fall), M4.RX(-1.9 * fall), M4.RY(.5 * Math.Sin(n.Walks * .25)), M4.RZ(shake * .04)); hop = -.012 * (1 - k) + up; break;
                default:
                    {
                        double lifts = .40 * k + .03 * shake + 3.02 * fall; M4.Turn B = M4.RY(Math.PI / 2); boat.Put(H, M4.T(0, .002 + .10 * bow + .135 * fall, -.130 - .02 * fall), M4.RX(-lifts), M4.T(0, 0, .130), B); oar.Put(H, M4.T(-.04, 0, .200), M4.RY(1.25)); if (!c.Found) boots.Put(H, M4.T(.225, 0, .135), M4.RY(.35), M4.RZ(shake * .12)); Eyes(-.02, .034 + .020 * k, .085 + .010 * k, -.15); hop = -.30; break;
                    }
            }
            if (c.Found) { double way = SStep(0, 1, out1), deep = kind is 4 ? .36 : .30; v += deep * way; u *= 1 - way; hop = hop * (1 - way) + .22 * Math.Sin(Math.PI * out1); if (out1 >= 1) hop = Reduced ? 0 : c.T < 3 ? Math.Abs(Math.Sin((c.T - JUMPS) * 8)) * .10 : Math.Sin(clock * .8 + a.K) > .75 ? Math.Abs(Math.Sin(clock * 7.5)) * .05 : 0; } a.U = n.Step + u; a.V = v; double face = kind == 4 && !c.Found ? 0 : 0; if (c.Found && c.T > .2) { double ex = CamPX() - n.Wx, ez = CamPZ() - n.Wz; face = Wrap(Math.Atan2(ex, ez) - n.Yaw); } else if (walks && k > .5) face = .9 * n.Way; Turned(a, face, dt, 9); Stand(a, hop); n.Hop = hop;
            if (kind == 3) { Out(a.U, a.V, out double x, out double z); double lift = .006 * k; hat.Put(M4.T(x, n.Y + Math.Max(hop, 0) + HATAT + lift, z), M4.RY(a.Rot), M4.RZ(shake * .06 + .05), M4.RX(.10)); }
            Out(1, 0, out double rx, out double rz); Out(0, 0, out double ox, out double oz); double wide = kind is 4 ? .40 : kind is 7 ? .32 : .20; Flat?.Invoke(ox, oz, rx - ox, rz - oz, wide, kind is 4 ? .12 : .20, true); land.Around.Tell(null, ox, n.Y, oz, rz - oz, rx - ox, kind is 4 ? .36 : .10, .20, false, 0, true);
        }
        public const double HATAT = .262; readonly double[] home1 = new double[16];

        public override void Pose(Kids.Kid h, ref Figure.Stance stance, ref Figure.Hands hands)
        {
            var n = Nests.Find(q => q.H == h); if (n == null) return; stance = Figure.Stance.Stand; hands = Figure.Hands.Down; if (together) { if (Play.Over) hands = n.A.K % 2 == 0 ? Figure.Hands.Up : Figure.Hands.Wave; return; } var c = n.Child; if (c.Found) { hands = c.T < 3 ? Figure.Hands.Up : Math.Sin(clock * .8 + n.A.K) > .3 ? Figure.Hands.Wave : Figure.Hands.Down; return; } if (c.Kind is 0 or 5) hands = Figure.Hands.Knees;
        }
        public override void Grasp(Kids.Kid h, out Grips.At? right, out Grips.At? left)
        {
            right = left = null; var n = Nests.Find(q => q.H == h); if (n == null || together || n.Child.Found) return; if (n.Child.Kind == 3) { right = new Grips.At(-.255, Grips.ARM_Y + .012, -.02); left = new Grips.At(.255, Grips.ARM_Y + .012, -.02); }
        }
        public override string Says(Kids.Kid h) { var n = Nests.Find(q => q.H == h); return n == null ? null : together ? "собирается играть в прятки" : n.Child.Found ? "в прятках уже не прячется" : "прячется"; }
        // the name of one of them as it is called
        public static string Name(Nest n) => Doings.KidName(n.H.K);
    }
}
