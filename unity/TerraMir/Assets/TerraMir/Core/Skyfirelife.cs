// Step U1271: an evening with fireworks over the bay (rules: Core/Skyfire, models: Core/Skyfireware, the look: Runtime/SkyfirePanel). Neighbours and children sit at the shore nearest to the hall from which one sees far over open water; out
// there lies a raft with tubes. They wish for something, throw up their arms, hop. The frame: u to one side, v to the sea, 0 where they sit (Core/Gathering).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Skyfirelife : Gathering
    {
        public const int FAR = 46; public const double FURTHER1 = 5.7, NEARER = 4.7, RANGE = 10.5, CLEAR = 7.2, LEAST = 6.0, MOST = 13.5, BACK = 2.65, CLOSER = 1.85, EYE = .80, TILT = -.205;      // so far from the hall at most; from where they sit to the raft, to where the shells open, to where there must be water and where it is best; the eye behind them
        public Skyfire Play { get; private set; } public Salute Salute; public bool Watched; public Action<double, double, double, double, double, double, bool> Flat; public Func<double, double, double, double, double, double, double, double> Sees; public Action<Skyfire.Shot> Opened, Left;
        // what shines over the water: where, how old, its colour (of Salute.Cols), how bright it was
        public sealed class Glow { public double X, Y, Z, T, Long, K; public int Tint; public double Now => K * Math.Min(1, T / .07) * Math.Pow(Math.Max(0, 1 - T / Long), 1.25); } public readonly List<Glow> Glows = new List<Glow>();
        readonly Kids kids; readonly Part raft, log, rug, basket, lamp, flame; readonly Light glow, halo, buoy; readonly double[] home = new double[16]; double spout, kick, cheer, calls, asked = -1e9; int spot = -1, way; double sx, sz, RAFT = FURTHER1; bool found; Actor glad;
        // where they sit and stand: to the side, to the sea, how (0 on the log, 1 on the rug, 2 upright), for a child
        public static readonly double[][] PLACES = { new[] { .30, -.02, 0, 0 }, new[] { .74, -.02, 0, 0 }, new[] { -.78, -.06, 1, 0 }, new[] { 1.30, -.10, 2, 0 }, new[] { -1.28, .02, 2, 0 }, new[] { -.12, .46, 2, 1 }, new[] { .44, .50, 2, 1 }, new[] { -.52, .10, 1, 1 } }; // where the shore is narrow: only the log, and who stands beside it
        public static readonly double[][] SLIM = { new[] { -.23, -.02, 0, 0 }, new[] { .23, -.02, 0, 0 }, new[] { .66, -.22, 2, 0 }, new[] { -.68, -.18, 2, 0 }, null, new[] { -.30, .40, 2, 1 }, new[] { .28, .44, 2, 1 }, new[] { -.01, .56, 2, 1 } }; bool slim; double[][] Places => slim ? SLIM : PLACES; double LOGU => slim ? 0 : .52;
        const double LOGV = .01, RUGU = -.62, RUGV = .03;

        protected override string Hook => "skyfire"; public override string Title => "Салют над заливом"; public bool On => St == "on"; public double Yard => y0;
        public Skyfirelife(LandShape land, Lands lands, Construction sites, Folk folk, Kids kids) : base(land, lands, sites, folk, 1271)
        {
            this.kids = kids; Invites(kids); raft = NewPart("own_sf_raft", 1, true); log = NewPart("own_sf_log", 1, true); rug = NewPart("rs_pn_blanket", 1, false); basket = NewPart("rs_pn_basket", 1, true); lamp = NewPart("own_stl_lamp", 4, true); flame = NewPart("rs_wm_core", 4, false, 0xffd27a); glow = NewLight(0xffb45a, false); glow.Far = 2.6; glow.Walks = true; halo = NewLight(0xffb45a, false); buoy = NewLight(0xffb45a, false); X = Z = -1e3;
        }

        // ---- where: a dry strip at the water, from which the sea is open for a good way, and behind which the eye has room
        bool Dry(int c) => land.Heights[c] >= 2 && folk.Walkable(c) && land.Bld[c] == 0 && land.Obj[c] == 0 && land.Rock[c] == 0 && land.StairCell[c] == 0 && land.BridgeAt[c] == 0 && !land.Planked(c) && !sites.WaterAt(c) && !lands.Hidden(c) && !Held(c) && !land.Drowned(c) && !land.Burns(c);
        bool Sea(double x, double z) { int i = (int)Math.Floor(x), j = (int)Math.Floor(z); if (!land.Inb(i, j)) return true; int c = land.Idx(i, j); return land.Heights[c] < 2 && land.BridgeAt[c] == 0 && land.Bld[c] == 0 && land.Rock[c] == 0 && !land.Planked(c) && (land.StandY(x, z) < LandShape.WATER - .05); }
        static double Yaw(int w) => w * Math.PI / 8;
        // how well one sits at this point and looks that way, in cells of way; over 1e8: not at all
        public int Why { get; private set; } double Bad(int k) { Why = k; return 1e9; }      // (Why: for the stand)
        double Worth(double x0, double z0, int w, bool tight)
        {
            double a = Yaw(w), s = Math.Sin(a), q = Math.Cos(a), y = land.StandY(x0, z0), worse = 0, rear = tight ? CLOSER : BACK; double X1(double u, double v) => x0 + u * q + v * s; double Z1(double u, double v) => z0 - u * s + v * q;
            double edge = -1; for (double v = .3; v <= 2.4; v += .15) if (Sea(X1(0, v), Z1(0, v))) { edge = v; break; } if (edge < .55) return Bad(1); for (double v = edge + .5; v <= LEAST; v += .6) foreach (double k in new[] { -1, -.5, 0, .5, 1 }) { double u = k * (.5 + .22 * v); if (!Sea(X1(u, v), Z1(u, v))) return Bad(2); }
            if (tight) worse += 5; foreach (var p in tight ? SLIM : PLACES)      /* who sits needs a place, who stands may be missing */ { if (p == null) continue; double x = X1(p[0], p[1]), z = Z1(p[0], p[1]); int i = (int)Math.Floor(x), j = (int)Math.Floor(z); double h = land.StandY(x, z); if (!land.Inb(i, j) || !Dry(land.Idx(i, j)) || h < LandShape.WATER + .03 || Math.Abs(h - y) > (p[3] > 0 ? .30 : .20) || land.Scree != null && land.Scree.Up(x, z) > .04) { if (p[2] != 2) return Bad(3); worse += p[3] > 0 ? 2 : 3; continue; } worse += 4 * Math.Abs(h - y); }
            for (double v = LEAST + .6; v <= MOST; v += .8) foreach (double k in new[] { -1, 0, 1 }) { double u = k * (.5 + .30 * v); if (!Sea(X1(u, v), Z1(u, v))) worse += k == 0 ? 1.2 : .7; }
            double back = 0; for (double v = -.7; v >= -rear; v -= .4) back = Math.Max(back, land.StandY(X1(0, v), Z1(0, v)) - y); if (back > .75) return Bad(4); worse += 8 * Math.Max(0, back - .30);
            if (land.Scree != null) for (double v = -.35; v >= -rear; v -= .25) for (double u = -1; u <= 1.01; u += .25) if (land.Scree.Up(X1(u, v), Z1(u, v)) > .07) { if (Math.Abs(u) < .6 - .3 * v) return Bad(9); worse += 1; }      // a stone before the eye
            if (Sees != null) foreach (double u in new[] { -.5, 0, .5 }) { double x = X1(u, 0), z = Z1(u, 0), wx = x + TerraMath.Wdx(x, z), wz = z + TerraMath.Wdz(x, z), up = .14, f = Math.Sqrt(1 - up * up); double open = Sees(wx, y + .48, wz, -s * f, up, -q * f, rear + .2) / (rear + .2); if (open < .97) return Bad(5); }
            // what stands between them and the sea, or right beside that: a tree, a lamp, a house; in the middle of the picture it may not be, at its edge it is a pity
            if (Sees != null) { double cx1 = X1(0, -rear), cz1 = Z1(0, -rear), wx = cx1 + TerraMath.Wdx(cx1, cz1), wz = cz1 + TerraMath.Wdz(cx1, cz1), far = rear + 5; for (int k = -5; k <= 5; k++) { double b = a + .15 * k; if (Sees(wx, y + EYE + .05, wz, Math.Sin(b), 0, Math.Cos(b), far) > far * .97) continue; if (Math.Abs(k) < 4) return Bad(6); worse += 10; } }
            double ex = X1(0, -rear), ez = Z1(0, -rear); for (int j = (int)ez - 7; j <= (int)ez + 7; j++) for (int i = (int)ex - 7; i <= (int)ex + 7; i++)
            {
                if (!land.Inb(i, j)) continue; int o = land.Idx(i, j), what = land.Obj[o]; double wide = land.Bld[o] != 0 ? .8 : land.BridgeAt[o] != 0 ? .7 : what is Flora.T_TREE or Flora.T_ORCHARD or Flora.T_FRUIT ? 1.05 : what is Flora.T_ARCH or >= 10 ? .6 : 0; if (wide == 0) continue; double dx = i + .5 - ex, dz = j + .5 - ez, d = Hyp(dx, dz); if (d > 7.5) continue; if (d < wide + .25) return Bad(7);
                double off = Math.Abs(Wrap(Math.Atan2(dx, dz) - a)) - Math.Atan(wide / d); if (off < .38) return Bad(8); if (off < .84) worse += 14 * (.9 - off);      // the picture reaches .85 to each side
            }
            return worse;
        }
        // whether somebody can stand or sit at this place
        bool Room1(double[] p) { if (p == null) return false; Out(p[0], p[1], out double wx, out double wz); TerraMath.Unwarp(wx, wz, out double x, out double z); int i = (int)Math.Floor(x), j = (int)Math.Floor(z); double h = land.StandY(x, z); return land.Inb(i, j) && Dry(land.Idx(i, j)) && h >= LandShape.WATER + .03 && Math.Abs(h - y0) <= .30; }
        bool Near1(out double x, out double z) { var hall = sites.Hall; x = z = 0; if (hall != null) { x = hall.I + 1; z = hall.J + 1; return true; } int n = 0; foreach (var b in sites.List) if (b.Done && !b.Ruin) { x += b.I + 1; z += b.J + 1; n++; } if (n == 0) foreach (var f in folk.People) { x += f.X; z += f.Z; n++; } if (n == 0) return false; x /= n; z /= n; return true; }
        bool Search()
        {
            spot = -1; if (!Near1(out double x, out double z)) return false; double best = 1e8; var near = new List<(double, int)>(); int ci = (int)x, cj = (int)z; for (int j = Math.Max(0, cj - FAR); j <= Math.Min(land.H - 1, cj + FAR); j++) for (int i = Math.Max(0, ci - FAR); i <= Math.Min(land.W - 1, ci + FAR); i++) { int c = land.Idx(i, j); if (!Dry(c) || land.StandY(i + .5, j + .5) > LandShape.WATER + 1.1) continue; bool shore = false; for (int b = -2; b <= 2 && !shore; b++) for (int a = -2; a <= 2 && !shore; a++) shore = Sea(i + a + .5, j + b + .5); if (shore) near.Add((Hyp(i + .5 - x, j + .5 - z) * .5, c)); }
            near.Sort(); foreach (var (d, c) in near) { if (d >= best) break; for (int e = 0; e < 4; e++) for (int w = 0; w < 16; w++) { double px = c % land.W + .5 * (1 + e % 2) - .1 * (e % 2), pz = c / land.W + .5 * (1 + e / 2) - .1 * (e / 2), k = Worth(px, pz, w, false); bool tight = k > 1e8 && Why > 2; if (tight) k = Worth(px, pz, w, true); if (k < 1e8 && k + d < best) { best = k + d; spot = c; way = w; sx = px; sz = pz; slim = tight; } } } return spot >= 0;
        }
        // whether there is such a place: what was found holds as long as nobody builds there
        public bool Calls { get { if (On) return true; if (clock - asked > 5 || clock < asked) { asked = clock; if (spot < 0 || Worth(sx, sz, way, slim) > 1e8) { if (spot >= 0 || clock - calls > 25 || calls == 0) { calls = clock + .001; found = Search(); } else found = false; } else found = true; } return found; } }
        public bool Shore(out double x, out double z, out int cell, out double yaw) { x = sx; z = sz; cell = spot; yaw = Yaw(way); return spot >= 0; }      // step U1290: for Core/Skimlife, once Calls is true
        public int Spot => spot; public double Heading => Yaw(way);

        // ---- the player comes: whoever has time is there already
        public bool Start(int evenings)
        {
            if (On) { Play = New1(evenings); return true; } if (spot < 0 || Worth(sx, sz, way, slim) > 1e8) { calls = clock + .001; if (!Search()) return false; } double x = sx, z = sz; if (Crowd != null && Crowd(x, z)) return false; dir = Yaw(way); cx = x + TerraMath.Wdx(x, z); cz = z + TerraMath.Wdz(x, z); y0 = land.StandY(x, z); Gy = y0; X = x; Z = z; C = spot; steps = false; RAFT = Clear() ? FURTHER1 : NEARER; St = "on";
            var first = Somebody(null); if (first == null) { St = "off"; C = -1; X = Z = -1e3; return false; } Seat(new Actor { F = first, K = 0 }); var near = new List<(double d, Folk.Person f)>(); foreach (var f in folk.People) { if (Of(f) != null || f.Away || f.CarryR != null || f.Load || f.Rest || f.Hw || f.Ham || f.Builds != 0) continue; bool idle = folk.SceneFree(f); if (!idle && (folk.SceneHolds != null && folk.SceneHolds(f) || !folk.Spares(f))) continue; near.Add((Hyp(f.X - X, f.Z - Z) + (idle ? 0 : 30), f)); } near.Sort((p, q) => p.d.CompareTo(q.d));
            for (int k = 1, n = 0; k < 5 && n < near.Count; n++) { while (k < 5 && !Room1(Places[k])) k++; if (k > 4) break; var f = near[n].f; if (!folk.SceneFree(f) && (k >= 3 || !folk.Leaves(f))) continue; Seat(new Actor { F = f, K = k++ }); }
            if (kids != null) { var all = new List<(double d, Kids.Kid h)>(); foreach (var h in kids.List) if (kids.Idle(h)) all.Add((Hyp(h.X - X, h.Z - Z), h)); all.Sort((p, q) => p.d.CompareTo(q.d)); for (int k = 0, n = 0; k < 3 && n < all.Count; k++) { if (!Room1(Places[5 + k])) continue; var h = all[n++].h; h.Ok = true; h.St = Kids.GUEST; h.Next = null; h.Path = null; h.Play = -1; h.Grow = 1; h.Hop = 0; Seat(new Actor { H = h, K = 5 + k }); } }
            foreach (var a in Actors) a.Rot = dir + .25 * (Rand() - .5); Play = New1(evenings); Glows.Clear(); cheer = kick = 0; glad = null; land.Kept = new[] { X, Z, 4.2 }; land.Alone = new[] { X, Z, 3.0 }; Aside(0, -.3, 2.0); foreach (var a in Actors) Sits(a, 0); return true;
        }
        Skyfire New1(int evenings) { var p = new Skyfire(evenings, () => Rand() * .9999) { Crowd = () => Actors.Count }; p.Leaves = Leaves1; p.Opens = Opens1; p.Grants = () => { cheer = 1.9; glad = p.Who < Actors.Count ? Actors[p.Who] : null; double[] f = { 659, 784, 988 }; for (int k = 0; k < 3; k++) Beep(f[k], .20, .016, "triangle", 0, .15 + k * .09); }; p.Ends = () => { cheer = 5; double[] f = { 523, 659, 784, 1047, 1319 }; for (int k = 0; k < 5; k++) Beep(f[k], .34, .018, "triangle", 0, k * .12); }; return p; }
        // whoever has come over the map (from where no way leads back) goes back to where it was
        void Seat(Actor a) { double x = a.H != null ? a.H.X : a.F.X, z = a.H != null ? a.H.Z : a.F.Z; int c = land.Inb((int)x, (int)z) ? land.Idx((int)x, (int)z) : -1; var p = Places[a.K]; a.U = p[0]; a.V = p[1]; a.St = "here"; a.T = 9; a.From = c >= 0 && c != C && folk.PathTo(C, c, 200) == null ? c : -1; if (a.H == null) { var f = a.F; f.Path = null; f.State = "idle"; f.Next = "idle"; f.Wait = 99; f.Hw = true; } Actors.Add(a); }
        public void Stop()
        {
            if (!On) return; land.Kept = land.Alone = null; foreach (var a in Actors) { if (a.From >= 0) { double x = a.From % land.W + .5, z = a.From / land.W + .5; if (a.H != null) { a.H.X = x; a.H.Z = z; } else { a.F.X = x; a.F.Z = z; } } if (a.H == null) a.F.RotX = 0; Frees(a, .3, 2.2); } Actors.Clear(); Glows.Clear(); St = "off"; C = -1; X = Z = -1e3; Play = null; glad = null; Hide(); glow.On = halo.On = buoy.On = false; if (Salute != null) Salute.Most = Salute.MANY;
        }
        public override bool Takes(int c) { if (!On || c < 0) return false; double x = c % land.W + .5, z = c / land.W + .5; return Hyp(x - X, z - Z) < 1.6; }

        // whether the raft can lie further out
        bool Clear() { for (double v = LEAST; v <= CLEAR; v += .6) for (double u = -1.2; u <= 1.3; u += .6) { Out(u, v, out double wx, out double wz); TerraMath.Unwarp(wx, wz, out double x, out double z); if (!Sea(x, z)) return false; } return true; }

        // ---- the rockets
        void Tube(int k, out double x, out double y, out double z) { var t = Herds.SFTUBES[k]; Out(t[0], RAFT - t[2], out x, out z); y = LandShape.WATER + t[1]; }
        void Leaves1(Skyfire.Shot s) { kick = 1; Press(Sound.Feel.Tap); Tube(s.Tube, out double x0, out double y0, out double z0); Out(s.U, RANGE, out double x, out double z); if (Salute != null) { Salute.Most = 1900; Salute.Launch(x0, y0, z0, x, LandShape.WATER + s.Y, z, Skyfire.FLIES); } Beep(150, .10, .030, "sine", 60); Hiss(700, 2600, .55, .008, 1.2); Left?.Invoke(s); }
        void Opens1(Skyfire.Shot s)
        {
            Out(s.U, RANGE, out double x, out double z); double y = LandShape.WATER + s.Y; var shell = Skyfire.SHELLS[s.Kind]; Salute?.Open1(x, y, z, shell, s.Tint, s.Other, dir, s.Finale ? 1.70 : 1.60); Glows.Add(new Glow { X = x, Y = y, Z = z, Long = s.Kind == 1 ? 3.1 : 2.2, K = s.Kind == 1 ? .85 : s.Kind is 3 or 4 ? .8 : 1, Tint = s.Tint }); Hiss(260, 60, .60, s.Finale ? .030 : .046, .8); Press(s.Finale ? Sound.Feel.Cell : Sound.Feel.Firm); if (s.Kind == 1) Hiss(5200, 2600, 1.6, .006, .7); cheer = Math.Max(cheer, s.Finale ? 1.4 : .9); foreach (var a in Actors) if (Rand() < (s.Finale ? .7 : .45)) a.T = -.25 * Rand(); Opened?.Invoke(s);
        }

        public override void Update(double dt, double t)
        {
            Hide(); clock += dt; glow.On = halo.On = buoy.On = false; if (!On) return; if (Play.St == "finale" && Play.T < Skyfire.GRAND - .6 && Salute != null) { spout += dt; while (spout > .016) { spout -= .016; int k = (int)(Rand() * 5) % 5; Tube(k, out double fx, out double fy, out double fz); Salute.Spout(fx, fy, fz, .55 + .45 * Math.Min(1, Play.T / 5)); } } for (int k = Actors.Count - 1; k >= 0; k--) { var a = Actors[k]; if (a.H == null ? !folk.People.Contains(a.F) || a.F.State != "idle" : !a.H.Ok || !Kids.Asked(a.H)) { if (a.H == null) Frees(a, .3, 1); Actors.RemoveAt(k); } } if (Actors.Count == 0) { Stop(); return; }
            for (int k = Glows.Count - 1; k >= 0; k--) if ((Glows[k].T += dt) > Glows[k].Long) Glows.RemoveAt(k); Play.Update(dt); if (!On) return; cheer = Math.Max(0, cheer - dt); kick *= Math.Exp(-7 * dt); foreach (var a in Actors) Sits(a, dt); Things();
        }
        // which way the brightest light lies, from a place on the shore
        double Toward(Actor a) { Glow best = null; foreach (var g in Glows) if (best == null || g.Now > best.Now) best = g; if (best == null || best.Now < .12) return 0; Out(a.U, a.V, out double x, out double z); return Math.Max(-.5, Math.Min(.5, Wrap(Math.Atan2(best.X - x, best.Z - z) - dir))) * .8; }
        void Sits(Actor a, double dt)
        {
            a.T += dt; var p = Places[a.K]; bool wishes = Play.Asking && Play.Who < Actors.Count && Actors[Play.Who] == a; Turned(a, Toward(a) + .05 * Math.Sin(clock * .5 + a.Ph * 3), dt, 3.5); double hop = 0; if (!Reduced && (cheer > 0 && p[2] == 2 && (a.T < 1.2 || a == glad || Play.St == "done") || wishes && p[2] == 2 && Math.Sin(clock * 1.3) > .5)) hop = Math.Abs(Math.Sin(clock * (a.H != null ? 8 : 6.5) + a.Ph)) * (a.H != null ? .065 : .045);
            double seat = p[2] == 0 ? Log(a.U) + Herds.SFSEAT * .80 - Ground(a.U, a.V) : 0; Stand(a, seat + hop); if (a.H == null) a.F.RotX += ((p[2] == 2 ? -.07 : -.10) * (Glows.Count > 0 || Play.Air.Count > 0 ? 1 : .3) - a.F.RotX) * Math.Min(1, dt * 4);
        }
        double Ground(double u, double v) { Out(u, v, out double x, out double z); TerraMath.Unwarp(x, z, out double a, out double b); return land.StandY(a, b) - y0; }
        double Log(double u) { double l = Ground(LOGU - .4, LOGV), r = Ground(LOGU + .4, LOGV); return l + (r - l) * (u - LOGU + .4) / .8; }
        void Things()
        {
            M4.Into(home, M4.T(cx, y0, cz), M4.RY(dir)); double l = Ground(LOGU - .4, LOGV), r = Ground(LOGU + .4, LOGV); log.Put(home, M4.T(LOGU, (l + r) / 2 - .012, LOGV), M4.RZ(Math.Atan2(r - l, .8)));
            Out(LOGU, LOGV, out double rx, out double rz); Flat?.Invoke(rx, rz, Math.Cos(dir), -Math.Sin(dir), .6, .2, false); if (slim) basket.Put(home, M4.T(.50, Ground(.50, .16) + .002, .16), M4.RY(.5)); else Rug(); Raft1();
        }
        void Rug()
        {
            double a = Ground(RUGU - .4, RUGV), b = Ground(RUGU + .4, RUGV), e = Ground(RUGU, RUGV - .3), f = Ground(RUGU, RUGV + .3), mid = Ground(RUGU, RUGV); rug.Put(home, M4.T(RUGU, Math.Max(mid, (a + b + e + f) / 4) + .006, RUGV), M4.RZ(Math.Atan2(b - a, .8)), M4.RX(-Math.Atan2(f - e, .6))); basket.Put(home, M4.T(RUGU + .29, Ground(RUGU + .29, RUGV - .17) + .008, RUGV - .17), M4.RY(.5)); Out(RUGU, RUGV, out double rx, out double rz); Flat?.Invoke(rx, rz, Math.Cos(dir), -Math.Sin(dir), .5, .4, false);
        }
        void Raft1()
        {
            double calm = Reduced ? .3 : 1, bob = (.018 * Math.Sin(clock * 1.25) + .010 * Math.Sin(clock * 2.1 + 1)) * calm, roll = .022 * Math.Sin(clock * 1.05 + .6) * calm, nod = .018 * Math.Sin(clock * 1.45) * calm; Out(0, RAFT, out double x, out double z); var at = new double[16]; M4.Into(at, M4.T(x, LandShape.WATER + bob - .05 * kick, z), M4.RY(dir + Math.PI + .03 * Math.Sin(clock * .4)), M4.RZ(roll), M4.RX(nod)); raft.Put(at, M4.T(0, 0, 0)); land.Around.Tell(null, x, LandShape.WATER, z, Math.Sin(dir), Math.Cos(dir), .6, 1.3, thing: true);
            // two lanterns on the raft, two on the sand
            foreach (int s in new[] { -1, 1 }) { var m = M4.T(s * .56, .104 + .17 * .8, .50); lamp.Put(at, m, M4.S(.8, .8, .8)); flame.Put(at, m, M4.S(.8, .8, .8)); double lu = slim ? .92 : 1.05, g = Ground(s * lu, .22); if (g < -.45 || y0 + g < LandShape.WATER + .02) continue; var n = M4.T(s * lu, g + .17, .22); lamp.Put(home, n, M4.S(1, 1, 1)); flame.Put(home, n, M4.S(1, 1, 1)); }
            double eve = SStep(.25, .6, EveNow); if (eve <= 0) return; Out(0, -.55, out double gx, out double gz); glow.On = true; glow.Meant = Watched; glow.X = gx; glow.Y = y0 + .75; glow.Z = gz; glow.Alpha = 0; glow.Power = 1.0 * eve; double hu = slim ? .92 : 1.05; Out(hu, .22, out double hx, out double hz); halo.On = true; halo.X = hx; halo.Y = y0 + Ground(hu, .22) + .17; halo.Z = hz; halo.Size = .55; halo.Alpha = .40 * eve; buoy.On = true; buoy.X = x; buoy.Y = LandShape.WATER + .30; buoy.Z = z; buoy.Size = 1.5; buoy.Alpha = .34 * eve;
        }

        // ---- how they stand, what they do with their hands, what they say
        public void Pose(Folk.Person f, ref Figure.Stance stance, ref Figure.Hands hands) { var a = Of(f); if (a != null) Poses(a, ref stance, ref hands); } public override void Pose(Kids.Kid h, ref Figure.Stance stance, ref Figure.Hands hands) { var a = Of(h); if (a != null) Poses(a, ref stance, ref hands); }
        void Poses(Actor a, ref Figure.Stance stance, ref Figure.Hands hands)
        {
            var p = Places[a.K]; stance = p[2] == 0 ? Figure.Stance.Sit : p[2] == 1 ? Figure.Stance.Ground : Figure.Stance.Stand; bool wishes = Play != null && Play.Asking && Play.Who < Actors.Count && Actors[Play.Who] == a; hands = a.T >= 0 && a.T < 1.0 || cheer > 0 && (a == glad || Play != null && Play.St == "done" && Math.Sin(clock * 1.7 + a.Ph * 5) > -.2) ? Figure.Hands.Up : wishes && Play.Since < 3 ? Figure.Hands.Wave : p[2] == 2 ? Figure.Hands.Down : Figure.Hands.Knees;
        }
        string Called(Actor a) => a.H != null ? Doings.KidName(a.H.K) : Folk.Name(folk.People.IndexOf(a.F)); public string Wisher => Play != null && Play.Asking && Play.Who < Actors.Count ? Called(Actors[Play.Who]) : "";
        public string Says(Folk.Person f) => Of(f) == null ? "" : "смотрит салют над заливом"; public override string Says(Kids.Kid h) => Of(h) == null ? null : "смотрит салют над заливом";

        // ---- the eye: what it looks at, how far off, how it is tilted (below 0: upwards), which way; then where the ray of a finger meets the sky in which the shells open
        public void Eye(out double x, out double y, out double z, out double far, out double tilt, out double yaw) { double rear = slim ? CLOSER : BACK, h = Math.Max(EYE, Ground(0, -rear) + .42); tilt = TILT + (slim ? .05 : 0) + .22 * (h - EYE); far = rear; yaw = dir; Out(0, -rear + far * Math.Cos(tilt), out x, out z); y = y0 + h - far * Math.Sin(tilt); }
        public bool Aim(double ox, double oy, double oz, double dx, double dy, double dz, out double u, out double y)
        {
            double s = Math.Sin(dir), c = Math.Cos(dir), v0 = (ox - cx) * s + (oz - cz) * c, dv = dx * s + dz * c; u = y = 0; if (!On || dv < 1e-4) return false; double k = (RANGE - v0) / dv; double x = ox + dx * k, z = oz + dz * k; y = oy + dy * k - LandShape.WATER; u = (x - cx) * c - (z - cz) * s; return y > .9;
        }
    }
}
