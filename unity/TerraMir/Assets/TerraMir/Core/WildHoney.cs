// The wild-honey gatherer (step U600), the prototype's updateBort204 (BRTN, brtnPick, brtnHive, brtnHome): when the summer is past .45, by day (eve
// under .55), not in rain or a storm over .2, the camera within 44. The tree: a grown one within 7 of the view with a trunk thick enough, no hollow
// on it yet, best near the houses and with nothing tall toward the camera. The nearest free resident within 25 comes with a tub and a smoker: go →
// tie 1.6 s (stands by the trunk, a rope round both; a board with a hollow behind it is on the trunk) → climb 3.6 s, in three hitches → smoke 2.6 s
// (puffs drift to the hollow, bees come out) → open .9 s → take 1.6 s → put 1 s (the comb into the tub) → close .8 s → down 2.6 s → untie 1.2 s →
// home, to a house within 30, with both → off. The hollows stay (three at most), the bees fly on for a while. The first honey near the view goes
// in the chronicle, with a message. The sounds are not ported. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class WildHoney : ResidentScene
    {
        public static readonly string[] STATES = { "off", "go", "tie", "climb", "smoke", "open", "take", "put", "close", "down", "untie", "home" };
        protected override string Hook => "bort204";
        public Func<int, bool> TreeTaken;              // another scene or a bird has the tree (null: none)
        public double Size = 1, Up = .15, Hang = .45, Turn, Open, Climb, PuffT, Bees, Tx, Tz, Gx, Gz;   // the tree's size; how high the feet and the hollow are; the way the hollow faces; how far the board is open; how high it is, 0..1; to the next puff; the bees, 0..1; the trunk; the place beside it
        public bool Comb, Full, Tied;                  // a comb in the hand; the tub is full; the rope is round the trunk
        public sealed class Hollow { public int C; public double Grown, Y, Ry; }
        public readonly List<Hollow> Hollows = new List<Hollow>();
        sealed class Puff { public double X, Y, Z, Vx, Vy, Vz, T; }
        readonly List<Puff> puffs = new List<Puff>(); public int Puffs => puffs.Count;
        public readonly Part Tub, Honey, Smoker, Board, Hole, Comb1, Rope, Smoke, Bee;

        public WildHoney(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 204) : base(land, lands, sites, folk, seed)
        {
            Cool = 45; Tub = NewPart("rs_brt_tub", 1, true); Honey = NewPart("rs_brt_honey", 1, false); Smoker = NewPart("rs_brt_smoker", 1, false); Board = NewPart("rs_brt_board", 3, false); Hole = NewPart("rs_brt_hole", 3, false);
            Comb1 = NewPart("rs_brt_comb", 1, false); Rope = NewPart("rs_brt_rope", 1, false); Smoke = NewPart("rs_brt_puff", 8, false); Bee = NewPart("rs_brt_bee", 12, false);
        }

        bool Ok() => Summer > .45 && EveNow < .55 && !(Wet > .2) && CamDist() < 44;   // brtnOk
        static double Sm(double k) => SStep(0, 1, k);

        int Pick()                                     // brtnPick
        {
            var u = ToCam(); double tx = CamX(), tz = CamZ(); int best = -1; double bk = 1e9; var H = sites.List.FindAll(b => b.T == "house" && b.Done);
            foreach (int c in GrownTrees((int)Math.Floor(tx), (int)Math.Floor(tz), 7))
            {
                if ((folk.GrowS[c] != 0 ? folk.GrowS[c] : 1) <= .9 || Held(c) || Hollows.Exists(h => h.C == c) || TreeTaken != null && TreeTaken(c) || TrunkAt(c)[2] < .95) continue;
                int i = c % land.W, j = c / land.W;
                double k = Hyp(i + .5 - tx, j + .5 - tz) + (H.Exists(b => Math.Abs(i - b.I) <= 5 && Math.Abs(j - b.J) <= 5) ? 0 : 3) + (Seen(c, u[0], u[1]) ? 0 : 6) + TerraMath.Hash(i + 7, j + 3) * 2; if (land.Needles(c)) k += 15; if (k < bk && Hid(c)) k += 12; if (k < bk) { bk = k; best = c; }
            }
            return best;
        }

        public bool Start(bool any)
        {
            if (St != "off" || !any && !Ok()) return false;
            int c = Pick(); if (c < 0) return false;
            var f = Nearest(c % land.W + .5, c / land.W + .5); if (f == null) return false;
            var way = WayTo(f, c); if (way == null) return false;
            Open = Climb = PuffT = Bees = 0; Comb = Full = Tied = false; puffs.Clear(); Call(f, way, c); return true;
        }

        void End() { Free(.6, 1); F = null; St = "off"; Tied = false; puffs.Clear(); Tub.N = Honey.N = Smoker.N = Comb1.N = Rope.N = Smoke.N = 0; }   // brtnFinish
        bool Home()                                    // brtnHome: to one of the three nearest houses, else to a free cell 6 away
        {
            var f = F; Free(.6, 1); f.X = Sx; f.Z = Sz; var L = sites.List.FindAll(b => b.T == "house" && b.Done && !b.Ruin && Hyp(b.I + 1 - f.X, b.J + 1 - f.Z) < 30); Sort(L, (p, q) => Hyp(p.I + 1 - f.X, p.J + 1 - f.Z) - Hyp(q.I + 1 - f.X, q.J + 1 - f.Z));
            bool Dry(int x) => land.Obj[x] == 0 && !land.Thorny(x) && land.Bld[x] == 0 && land.Heights[x] >= 2 && !sites.WaterAt(x);
            for (int n = 0; n < L.Count && n < 3; n++) { var b = L[n]; if (Leave(folk.BfsPath(folk.CellOf(f), x => sites.InRing(x, b) && Dry(x)), 60)) return true; }
            return Leave(folk.BfsPath(folk.CellOf(f), x => Hyp(x % land.W + .5 - f.X, x / land.W + .5 - f.Z) >= 6 && Dry(x)), 20);
        }
        bool Leave(List<int> way, int most) { if (way == null || way.Count > most) return false; St = "home"; W = 0; Arr = false; folk.Send(F, way, Hook); return true; }

        public override void Update(double dt, double t)
        {
            bool gone = Gone, walks = St == "go" || St == "home"; var M = gone ? null : Body(F, true);   // as last drawn
            Hide(); Around(dt, t);
            if (St == "off") { if ((Cool -= dt) <= 0) { Cool = 25; if (Ok() && Start(false)) Cool = 240 + Rand() * 120; } return; }
            var f = F; if (walks) W += dt;
            if (gone || St == "go" && (W > 60 || !Arr && f.Next != Hook) || St == "home" && (W > 70 || Arr || f.Next != Hook) || !walks && (f.State != "idle" || land.Obj[C] != Flora.T_TREE)) { End(); return; }
            if (St == "go" && Arr) Reach();
            if (!walks && !Act(dt, M)) return;
            var back = M4.RX(-f.RotX); var tub = M4.Mul(M, M4.T(.125, .03, .02), back); Tub.Add(tub); if (Full) Honey.Put(tub, M4.T(0, .055, 0));
            Smoker.Put(M, M4.T(-.13, St == "smoke" ? .2 : .1, St == "smoke" ? .1 : .03), back); if (Comb) Comb1.Put(M, M4.T(.06, .3, .14), back);
            if (!Tied || walks) return;
            double x = Tx + TerraMath.Wdx(Tx, Tz), z = Tz + TerraMath.Wdz(Tx, Tz), fx = f.X + TerraMath.Wdx(f.X, f.Z), fz = f.Z + TerraMath.Wdz(f.X, f.Z), wide = Math.Max(.1 * Size, .085) + .012;
            if (land.Boles != null && land.Boles.Middle(C, Size, f.SitY + .2, out double mx, out double mz)) { x += mx; z += mz; }
            Rope.Put(M4.T((x + fx) / 2, land.StandY(f.X, f.Z) + f.SitY + .2, (z + fz) / 2), M4.RY(Math.Atan2(fx - x, fz - z)), M4.S(wide, .3, (Hyp(fx - x, fz - z) + .085 + .1 * Size) / 2 + .01));
        }

        // the tree is reached: where it stands beside the trunk, and the hollow
        void Reach()
        {
            var tt = TrunkAt(C); var u = ToCam(); double sg = TerraMath.Hash(C, 4) < .5 ? 1 : -1; Turn = Math.Atan2(u[0], u[1]) + (TerraMath.Hash(C, 9) - .5) * .6; Size = tt[2]; Tx = tt[0]; Tz = tt[1];
            Up = Math.Max(.08, Math.Min(.2, .42 * Size - .31)); Hang = Up + .27; double dx = Math.Sin(Turn) * .55 + Math.Cos(Turn) * sg * .85, dz = Math.Cos(Turn) * .55 - Math.Sin(Turn) * sg * .85, l = Hyp(dx, dz);
            Sx = F.X; Sz = F.Z; Gx = Tx + dx / l * (.1 * Size + .12); Gz = Tz + dz / l * (.1 * Size + .12); land.Boles?.Cling(C, Size, .15, .1 * Size, Tx, Tz, ref Gx, ref Gz); Next("tie", 1.6);
            if (Hollows.Count >= 3) Hollows.RemoveAt(0);
            Hollows.Add(new Hollow { C = C, Y = Hang, Ry = Turn });
        }

        // what it does now; false when the scene is over
        bool Act(double dt, double[] M)
        {
            bool near = NearCam(C) && CamDist() < 38; var f = F; U += dt; double e = Math.Min(1, U / Dur), k = e * e * (3 - 2 * e), lean = 0; f.Rot = Math.Atan2(Tx - f.X, Tz - f.Z);
            if (St == "tie") { f.X = Sx + (Gx - Sx) * k; f.Z = Sz + (Gz - Sz) * k; if (e > .6) Tied = true; if (e >= 1) { Next("climb", 3.6); if (near) Beep(300, .08, .008, "triangle", 240); } }
            else if (St == "climb")
            {
                double n = Math.Min(3, Math.Floor(e * 3)), r = Math.Min(1, (e * 3 - n) * 1.6); Climb = (n + Sm(r)) / 3; lean = -.18 - .08 * Math.Sin(Math.PI * r); if (near && (Due(Dur / 3, dt) || Due(Dur * 2 / 3, dt))) Beep(200, .06, .008, "square", 160);
                if (e >= 1) { Climb = 1; Next("smoke", 2.6); PuffT = 0; }
            }
            else if (St == "smoke")
            {
                lean = -.2; Bees = Math.Min(1, Bees + dt * .6);
                if ((PuffT -= dt) <= 0 && puffs.Count < 8)
                {
                    PuffT = .3; var p = At(M, -.11, .26, .12); double hx = Tx + TerraMath.Wdx(Tx, Tz) + Math.Sin(Turn) * .14, hz = Tz + TerraMath.Wdz(Tx, Tz) + Math.Cos(Turn) * .14, hy = land.StandY(Tx, Tz) + Hang;
                    puffs.Add(new Puff { X = p[0], Y = p[1], Z = p[2], Vx = (hx - p[0]) * .9, Vy = (hy - p[1]) * .9 + .05, Vz = (hz - p[2]) * .9 }); if (near) Beep(160, .12, .004, "sine", 110);
                }
                if (near && Due(.3 * Dur, dt)) Beep(230, .7, .004, "sawtooth", 236);   // the bees
                if (e >= 1) { Next("open", .9); if (near) Beep(480, .06, .008, "square", 380); }
            }
            else if (St == "open") { lean = -.2; Open = k; if (e >= 1) Next("take", 1.6); }
            else if (St == "take") { lean = -.2 + .12 * Math.Sin(Math.PI * e); if (e > .55) Comb = true; if (e >= 1) { Next("put", 1); if (near) Beep(660, .1, .01, "triangle", 880); } }
            else if (St == "put")
            {
                lean = -.1 + .25 * Math.Sin(Math.PI * e);
                if (e > .6 && Comb) { Comb = false; Full = true; if (near) Beep(300, .06, .008, "triangle", 240); if (!Said && NearCam(C) && CamDist() < 38) { Said = true; Tell("bort1", "Бортник достал из борти соты с мёдом"); } }   // «Бортник впервые достал из борти дикий мёд»
                if (e >= 1) Next("close", .8);
            }
            else if (St == "close") { lean = -.2; Open = 1 - k; if (e >= 1) { Open = 0; Next("down", 2.6); } }
            else if (St == "down") { Climb = 1 - k; lean = -.18; if (e >= 1) { Climb = 0; Next("untie", 1.2); } }
            else
            {
                f.X = Gx + (Sx - Gx) * k; f.Z = Gz + (Sz - Gz) * k; if (e > .3) Tied = false;
                if (e >= 1) { if (!Home()) { End(); return false; } return true; }
            }
            f.SitY = Up * Climb; f.RotX += ((Reduced ? lean * .5 : lean) - f.RotX) * Math.Min(1, dt * 6); return true;
        }

        // the hollows on the trunks, the bees and the smoke; they go on when the gatherer has left
        void Around(double dt, double t)
        {
            for (int q = Hollows.Count - 1; q >= 0; q--) { var h = Hollows[q]; if (land.Obj[h.C] != Flora.T_TREE || lands.Hidden(h.C)) Hollows.RemoveAt(q); else h.Grown = Math.Min(1, h.Grown + dt * 2); }
            foreach (var h in Hollows)
            {
                var tt = TrunkAt(h.C); double r = .1 * tt[2] - .06 * h.Y + .012, sn = Math.Sin(h.Ry), cs = Math.Cos(h.Ry), y = land.StandY(tt[0], tt[1]) + h.Y, x = tt[0] + TerraMath.Wdx(tt[0], tt[1]) + sn * r, z = tt[1] + TerraMath.Wdz(tt[0], tt[1]) + cs * r; land.Boles?.Cling(h.C, tt[2], h.Y, r - .012, x - sn * r, z - cs * r, ref x, ref z);
                double op = h.C == C && St != "off" && St != "home" ? Open : 0, size = Math.Max(.01, h.Grown); Hole.Add(M4.Xyz(x, y, z, 0, h.Ry, 0, size)); Board.Add(M4.Xyz(x + cs * .075 * op + sn * .004, y, z - sn * .075 * op + cs * .004, 0, h.Ry, 0, size));
            }
            if (Bees > 0 && C >= 0)
            {
                var tt = TrunkAt(C); var h = Hollows.Find(q => q.C == C); double y = land.StandY(tt[0], tt[1]) + (h != null ? h.Y : .45), ry = h != null ? h.Ry : 0, r = .1 * tt[2] + .05, x = tt[0] + TerraMath.Wdx(tt[0], tt[1]) + Math.Sin(ry) * r, z = tt[1] + TerraMath.Wdz(tt[0], tt[1]) + Math.Cos(ry) * r;
                if (!(St == "smoke" || St == "open" || St == "take" || St == "put")) Bees = Math.Max(0, Bees - dt * .08);
                int n = (int)Math.Floor(12 * Math.Min(1, Bees) + .5);
                for (int q = 0; q < n; q++)
                {
                    int s = q % 2 != 0 ? 1 : -1; double a = t * (1.6 + q * .23) * s + q * 1.9, rr = .12 + .1 * Math.Sin(t * .7 + q * 2.1) + .05 * q / 12;
                    Bee.Add(M4.Xyz(x + Math.Sin(a) * rr, y + .08 * Math.Sin(t * 2.3 + q) + q % 3 * .04, z + Math.Cos(a) * rr, 0, a + Math.PI / 2 * s, 0, 1.8));
                }
            }
            for (int q = puffs.Count - 1; q >= 0; q--) { var p = puffs[q]; p.T += dt; if (p.T > 1.6) { puffs.RemoveAt(q); continue; } p.X += p.Vx * dt; p.Y += p.Vy * dt; p.Z += p.Vz * dt; p.Vx *= .97; p.Vz *= .97; }
            foreach (var p in puffs) { double k = p.T / 1.6; Smoke.Add(M4.Xyz(p.X, p.Y, p.Z, 0, p.T * 2, 0, Math.Max(.01, (.6 + 1.6 * k) * (1 - k * k)))); }
        }
    }
}
