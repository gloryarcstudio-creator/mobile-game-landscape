// Step U1227: what the smithy forges goes to the houses. A free grown-up fetches a thing there (what has been asked for in the smithy, else the kinds take turns), carries it to a house that has none yet and
// fits it: the horseshoe is nailed up over the entrance, the lantern hung under the edge of the roof, the weathercock carried up a ladder and over the roof to the ridge. From then on it belongs to the house
// (Building.Iron, saved). Where everything goes and how one gets there is found on the model of each house (Core/Ironfits). By day and in dry weather, one errand every few minutes. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Smithcall : ResidentScene
    {
        public const double FIRST = 45, REST = 170, MORE = 110, STEP = .42, RISE = .26, BLOW = .46; public const int BLOWS = 6;      // until the first errand, between two; how fast they walk at the house, how fast they climb; one blow of the hammer
        protected override string Hook => "smithcall"; protected override double Patience => 150;
        public Func<Building, OwnHouse> Own; public Func<Building, Ironfits.Fit[]> Fits;      // the house's own model and the places on it (null: they are not known yet)
        public Building B; public int Kind = -1; public double Along, Tall, Turned;    // for which house, what it is; how far along the way at the house; how far the ladder or the stool stands there; which way the cockerel looks
        public Ironfits.Fit To; public Ironfits.Climb By;
        readonly Part shoe, lamp, pole, cock, hammer, steps, stool; double[] m; Grips.At? right, left; double gx, gy, gz, speed; int last = -1, was = -1;

        public Smithcall(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 1227) : base(land, lands, sites, folk, seed)
        {
            Cool = FIRST; shoe = NewPart("own_if_shoe", 1, false); lamp = NewPart("own_if_lamp", 1, true); pole = NewPart("own_if_pole", 1, true); cock = NewPart("own_if_cock", 1, true); hammer = NewPart("own_if_hammer", 1, false); steps = NewPart("rs_cs_ladder", 1, true); stool = NewPart("own_bd_step", 1, true);
        }

        public Building Smithy => sites.List.Find(b => b.T == "tools" && b.Done && !b.Ruin && !lands.Hidden(land.Idx(b.I, b.J)));
        bool Fine => EveNow < .35 && Wet < .3;
        public static bool Has(Building b, int kind) => (b.Iron >> kind & 1) != 0;

        // the cell by a building from which one gets straight to a point beside it (from its origin): as high as it, not through the house nor another one; a flower bed is only better than nothing. −1: none
        int Spot(Building b, double x, double z)
        {
            int best = -1, high = land.Heights[land.Idx(b.I, b.J)]; double least = 1e9; for (int dj = -2; dj < 4; dj++) for (int di = -2; di < 4; di++)
            {
                int i = b.I + di, j = b.J + dj; if (!land.Inb(i, j) || di >= 0 && di < 2 && dj >= 0 && dj < 2) continue; int c = land.Idx(i, j), o = land.Obj[c]; if (land.Bld[c] != 0 || o != 0 && o < 10 || land.Heights[c] != high || lands.Hidden(c) || Held(c) || sites.WaterAt(c) || !folk.Walkable(c)) continue;
                double cx = di - .5, cz = dj - .5, l = Hyp(cx - x, cz - z), cost = l + (o != 0 ? 1.5 : 0); if (cost >= least) continue; bool open = true;
                for (double t = 0; open && t < 1; t += .1 / Math.Max(.1, l)) { double u = cx + (x - cx) * t, w = cz + (z - cz) * t; int q = land.Idx(b.I + 1 + (int)Math.Floor(u), b.J + 1 + (int)Math.Floor(w)); bool own = u >= -1 && u < 1 && w >= -1 && w < 1; open = own ? Math.Max(Math.Abs(u), Math.Abs(w)) > .70 : land.Bld[q] == 0 && land.Heights[q] == high; }
                if (open) { least = cost; best = c; }
            }
            return best;
        }
        int Spot(Building b, Ironfits.Climb c) => Spot(b, c.Way[0][0], c.Way[0][2]);

        // the way to a kind's place on a house, from where there is room for it; null: it cannot be brought there now
        public Ironfits.Climb Leads(Building b, int kind, out Ironfits.Fit fit)
        {
            var h = Own(b); var all = h == null ? null : Fits(b); fit = all?[kind]; if (fit == null) return null; int[] sides = { 0, 1, 2, 3 }; if (kind != Ironfits.VANE) sides = new[] { 0 }; else if (CamPX() > CamX()) { sides[0] = 1; sides[1] = 0; }      // on the side one looks from
            foreach (int side in sides) { var c = Ironfits.Reach(h, fit, side); if (c != null && Spot(b, c) >= 0) return c; } return null;
        }

        // may this house get such a thing from that smithy: people live there, it has none, it is not over the water and not too far away
        public bool Wants(Building h, int kind, Building from) => h.T == "house" && h.Done && !h.Ruin && !Has(h, kind) && !Construction.Stilt(h) && !lands.Hidden(land.Idx(h.I, h.J)) && Hyp(h.I - from.I, h.J - from.J) < 45;

        // b and kind: that house and that thing (the stand and the tests), else what is wanted most
        public bool Start(Building b = null, int kind = -1)
        {
            if (St != "off" || Own == null || Fits == null) return false; var from = Smithy; Why = "no smithy"; if (from == null) return false; int asked = Orders.Get(from.Taste, Orders.Iron); Building house = b; Ironfits.Climb way = null; Ironfits.Fit fit = null;
            for (int k = 0; k < Ironfits.KINDS && way == null; k++)
            {
                int n = kind >= 0 ? kind : asked > 0 ? asked - 1 : (last + 1 + k) % Ironfits.KINDS; if ((kind >= 0 || asked > 0) && k > 0) break; var L = new List<Building>(); foreach (var h in sites.List) if (b != null ? h == b : Wants(h, n, from)) L.Add(h);
                double Far(Building h) => Hyp(h.I + 1 - CamX(), h.J + 1 - CamZ()); Sort(L, (x, y) => Far(x) - Far(y)); for (int q = 0; q < L.Count && q < 5 && way == null; q++) { way = Leads(L[q], n, out fit); if (way != null) { house = L[q]; kind = n; } }
            }
            Why = "no house"; if (way == null) return false; var f = Nearest(from.I + 1, from.J + 1, 34, false); Why = "nobody free"; if (f == null) return false; Why = "no way"; int at = Spot(from, .1, .95), to = Spot(house, way); var path = at < 0 ? null : folk.PathTo(folk.CellOf(f), at, 90);
            if (path == null || folk.PathTo(at, to, 140) == null) return false; Why = ""; B = house; Kind = kind; To = fit; By = way; Along = Tall = 0; Turned = Rand() * 6; Call(f, path, at); return true;
        }

        bool Off => B == null || !sites.List.Contains(B) || !B.Done;
        void Finish()
        {
            if (F != null) { Free(.5, 1.5); F = null; } St = "off"; Kind = -1; B = null; To = null; By = null; right = left = null; Hide(); Cool = REST + Rand() * MORE;
        }
        // the house's own place in the world: a point given from its origin
        double[] World(double[] p) => new[] { m[0] + p[0], m[1] + p[1], m[2] + p[2] };
        void Stands(double[] at, double rot, double dt)
        {
            var g = FrontScene.Solve(at[0], at[2]); F.X = g[0]; F.Z = g[1]; F.SitY = at[1] - land.StandY(g[0], g[1]); F.Rot += Wrap(rot - F.Rot) * Math.Min(1, dt * 9); gx = at[0]; gy = at[1]; gz = at[2];
        }

        public override void Update(double dt, double t)
        {
            Hide(); right = left = null; if (St == "off") { if ((Cool -= dt) <= 0 && Fine) Cool = Start() ? 5 : 20; return; }
            if (Off || St != "down" && St != "look" && Has(B, Kind)) { Finish(); return; } if (F != null) Folk.Drawn(F, out gx, out gy, out gz);
            if (St == "go") { if (Arr) { Next("take", 1.6); Beep(620, .10, .010, "triangle", 540); } else if (Lost(dt)) { Finish(); return; } return; }
            if (St == "carry") { if (Arr) { St = "up"; U = 0; Sx = gx; Sz = gz; Along = 0; speed = 0; m = Evening.Origin(land, B.I, B.J); } else if (Lost(dt)) { Finish(); return; } }
            else if (Gone || F.State != "idle") { Finish(); return; }
            U += dt; if (St != "carry") F.Wait = 99; int k = Kind; double tilt = 0;
            if (St == "take")
            {
                var smithy = Smithy; if (smithy != null) Lean(F, Math.Atan2(smithy.I + 1 - F.X, smithy.J + 1 - F.Z), U < .8 ? .25 : 0, dt); if (U < .7) return;
                if (U >= Dur) { int to = Spot(B, By); var path = to < 0 ? null : folk.PathTo(folk.CellOf(F), to, 160); if (path == null) { Finish(); return; } F.RotX = 0; St = "carry"; F = Again(F, path, to); }
            }
            else if (St == "up" || St == "down")
            {
                // first to the beginning of the way, then along it; the same back again
                var first = World(By.Way[0]); double lead = Hyp(first[0] - Sx, first[2] - Sz); bool up = false; double yaw = By.Face, len = lead + By.Long; if (Along > lead) By.At(Along - lead, out up, out _); speed += ((up ? RISE : STEP) - speed) * Math.Min(1, dt * 6); Along = Math.Max(0, Math.Min(len, Along + (St == "up" ? 1 : -1) * speed * dt));
                double[] p; if (Along < lead) { double q = lead < 1e-6 ? 1 : Along / lead; p = new[] { Sx + (first[0] - Sx) * q, land.StandY(F.X, F.Z), Sz + (first[2] - Sz) * q }; double ground = m[1] + By.Way[0][1]; p[1] = p[1] + (ground - p[1]) * SStep(.5, 1, q); yaw = Math.Atan2(first[0] - Sx, first[2] - Sz); }
                else { p = World(By.At(Along - lead, out up, out yaw)); if (up) { yaw = By.Ladder != null ? By.Face : yaw; p[1] += Reduced ? 0 : Math.Abs(Math.Sin(Along * 26)) * .010; } }
                bool climbs = up && By.Ladder != null; if (St == "down" && !climbs) yaw += Math.PI; if (St == "up" && Along > len - .02) yaw = By.Face; Stands(p, yaw, dt); tilt = climbs ? .10 : 0; F.RotX += (tilt - F.RotX) * Math.Min(1, dt * 8); double near = lead + (By.Ladder != null ? .02 : 0); Tall = Math.Max(0, Math.Min(1, Tall + (St == "up" ? Along > near * .5 ? 1 : 0 : Along < near + .01 ? -1 : 0) * dt * 2.2));
                if (St == "up" && Along >= len) { Next("fix", Works(k)); was = -1; } if (St == "down" && Along <= 0 && Tall <= 0) { F.SitY = 0; F.RotX = 0; Next("look", 2.6); Beep(880, .16, .008, "triangle", 1170); }
            }
            else if (St == "fix")
            {
                Stands(World(By.Way[By.Way.Count - 1]), By.Face, dt); F.RotX += ((k == Ironfits.VANE ? .30 : 0) - F.RotX) * Math.Min(1, dt * 6);
                if (U >= Dur) { B.Iron |= 1 << k; last = k; St = "down"; U = 0; speed = 0; string[] says = { "Кузнец прибил над крыльцом подкову — на счастье!", "На крыше дома закружился кованый петушок", "У крыльца повесили фонарь: вечером он засветится" }; Tell("iron" + k, says[k]); Tools(dt); return; }
            }
            else if (St == "look") { Lean(F, Math.Atan2(m[0] - gx, m[2] - gz), 0, dt, 5); if (U >= Dur) { Finish(); return; } }
            Tools(dt); if (St == "fix") Fix(k, dt); else if (St != "look" && St != "down") Carried(k); else if (k == Ironfits.SHOE) Hammer(Mine(-.098, .150, .050), 1.35, false);
        }
        static double Works(int k) => k == Ironfits.SHOE ? .7 + BLOWS * BLOW + .4 : k == Ironfits.LAMP ? 2.6 : 3.6;
        Folk.Person Again(Folk.Person f, List<int> path, int c) { Arr = false; C = c; W = 0; folk.Send(f, path, Hook); return f; }

        void Tools(double dt)
        {
            if (Tall <= 0 || By == null || m == null) return; if (By.Stool != null) { var s = World(By.Stool); stool.Add(M4.Xyz(s[0], s[1], s[2], 0, By.Face, 0, 1)); double k = By.Lift / Herds.BDSTEP; var q = stool.M[0]; for (int i = 4; i < 7; i++) q[i] *= k; return; }
            if (By.Ladder == null) return; double[] a = World(new[] { By.Ladder[0], By.Ladder[1], By.Ladder[2] }), b = World(new[] { By.Ladder[3], By.Ladder[4], By.Ladder[5] }), y = { (b[0] - a[0]) * Tall, (b[1] - a[1]) * Tall, (b[2] - a[2]) * Tall }; double yaw = By.Face, l = Math.Sqrt(y[0] * y[0] + y[1] * y[1] + y[2] * y[2]);
            // its rungs lie across: x to the side, y along it (the page's ladder is a unit long), z off the wall. The page's own one lies the other way round (its rungs along z)
            double[] side = { Math.Cos(yaw), 0, -Math.Sin(yaw) }, up = { y[0] / l, y[1] / l, y[2] / l }, off = { side[1] * up[2] - side[2] * up[1], side[2] * up[0] - side[0] * up[2], side[0] * up[1] - side[1] * up[0] };
            steps.Add(new[] { off[0], off[1], off[2], 0, y[0], y[1], y[2], 0, -side[0], -side[1], -side[2], 0, a[0], a[1], a[2], 1 });
        }

        // the frame of the one who works: x to the left hand, y up, z ahead, from the feet
        double[] Mine(double x, double y, double z) { double s = Math.Sin(F.Rot), c = Math.Cos(F.Rot); return new[] { gx + x * c + z * s, gy + y, gz - x * s + z * c }; }
        Grips.At Hand(double[] p) { double s = Math.Sin(F.Rot), c = Math.Cos(F.Rot), x = p[0] - gx, z = p[2] - gz; return new Grips.At(x * c - z * s, p[1] - gy, x * s + z * c); }
        static double[] Frame(double[] o, double[] x, double[] y, double[] z) => new[] { x[0], x[1], x[2], 0, y[0], y[1], y[2], 0, z[0], z[1], z[2], 0, o[0], o[1], o[2], 1 };

        // on the way: the horseshoe in the left hand and the hammer in the right, the lantern by its ring, the weathercock upright before the chest
        void Carried(int k)
        {
            double sway = St == "carry" || St == "up" ? .05 * Math.Sin((W + U) * 7.3) : 0;
            if (k == Ironfits.SHOE)
            {
                var a = Mine(.098, .150, .050); left = Hand(a); shoe.Add(M4.Xyz(a[0], a[1] - .030, a[2], 0, F.Rot + Math.PI / 2, 0, 1)); Hammer(Mine(-.098, .150, .050), 1.35 + sway, false);
            }
            else if (k == Ironfits.LAMP) { var a = Mine(.112, .178, .058); left = Hand(a); lamp.Add(M4.Yxz(a[0], a[1], a[2], sway * 1.6, F.Rot, 0)); }
            else { var a = Mine(.026, .235, .128); left = Hand(new[] { a[0], a[1] + .020, a[2] }); right = Hand(new[] { a[0], a[1] - .035, a[2] }); Cockerel(new[] { a[0], a[1] - .060, a[2] }, F.Rot + .5 + sway); }
        }
        void Cockerel(double[] foot, double yaw) { pole.Add(M4.Xyz(foot[0], foot[1], foot[2], 0, To.Yaw, 0, 1)); cock.Add(M4.Xyz(foot[0], foot[1] + Ironfits.VANEPOLE, foot[2], 0, yaw, 0, 1)); }
        // the hammer in the right hand. At a wall: 0: its handle upright and its face to the wall, as it meets the nail; more: so far drawn back. Else: 0: upright, more: leaning ahead
        void Hammer(double[] hand, double back, bool wall)
        {
            double s = Math.Sin(F.Rot), c = Math.Cos(F.Rot), cb = Math.Cos(back), sb = Math.Sin(back), way = wall ? -1 : 1; double[] z = { way * s * sb, cb, way * c * sb }, y = { -s * cb, way * sb, -c * cb }, x = { y[1] * z[2] - y[2] * z[1], y[2] * z[0] - y[0] * z[2], y[0] * z[1] - y[1] * z[0] };
            hammer.Add(Frame(hand, x, y, z)); right = Hand(hand);
        }

        void Fix(int k, double dt)
        {
            var at = World(To.At); double s = Math.Sin(To.Yaw), c = Math.Cos(To.Yaw), into = SStep(0, .6, U);
            if (k == Ironfits.SHOE)
            {
                var from = Mine(.060, .300, .110); double[] p = Lerp(from, at, into); shoe.Add(M4.Xyz(p[0], p[1], p[2], 0, To.Yaw, 0, 1)); left = Hand(new[] { p[0] - c * .012, p[1] - .036, p[2] + s * .012 });
                double now = (U - .7) / BLOW; int n = (int)Math.Floor(now); int nail = n < BLOWS / 2 ? 1 : -1; var d = Herds.Shoenail(nail); double[] head = { at[0] + c * d[0] + s * (d[2] + Herds.HAMMERFACE), at[1] + d[1], at[2] - s * d[0] + c * (d[2] + Herds.HAMMERFACE) };
                double q = now - n, back = now < 0 ? .9 * SStep(.2, .7, U) : now >= BLOWS ? .9 * SStep(0, .3, U - .7 - BLOWS * BLOW) : q < .16 ? .9 * (1 - q / .16) : .9 * SStep(.30, .95, q); if (now >= 0 && n < BLOWS && q >= .16 && was != n) { was = n; Beep(1500 + 90 * (n % 3), .07, .013, "square", 900); }
                // the hand stays where the handle ends when the face is on the nail, and comes back a little with the swing
                double[] hand = { head[0] + s * .045 * back, head[1] - Herds.HAMMERLONG, head[2] + c * .045 * back }; var rest = Mine(-.098, .200, .080); hand = Lerp(rest, hand, SStep(.1, .65, U)); Hammer(hand, back, true); return;
            }
            if (k == Ironfits.LAMP)
            {
                var from = Mine(.060, .250, .110); double[] p = Lerp(from, at, into); double after = Math.Max(0, U - 1.1), swing = U < 1.1 ? 0 : .24 * Math.Exp(-after * 2.4) * Math.Sin(after * 8.5) * (1 - SStep(1.1, 1.5, after)); lamp.Add(M4.Yxz(p[0], p[1], p[2], swing, To.Yaw, 0));
                if (U < 1.1) { left = Hand(new[] { p[0], p[1] - .006, p[2] }); right = Hand(new[] { p[0], p[1] - .040, p[2] }); } if (U >= 1.1 && was != 1) { was = 1; Beep(1250, .12, .010, "triangle", 1600); } return;
            }
            {
                var from = Mine(.026, .235, .128); double[] foot = Lerp(new[] { from[0], from[1] - .060, from[2] }, at, SStep(0, .9, U)); double turn = U < 1 ? 0 : 6.6 * SStep(1.7, 3.4, U), wind = WindA() + Math.PI, start = F.Rot + .5, yaw = start + turn + Wrap(wind - start - 6.6) * SStep(2.2, 3.5, U); Turned = yaw; Cockerel(foot, yaw);
                if (U < 1.7) { double w = U < 1 ? 0 : .012 * Math.Sin((U - 1) * 14); left = Hand(new[] { foot[0] + w, foot[1] + .078, foot[2] }); right = Hand(new[] { foot[0] - w, foot[1] + .036, foot[2] }); } if (U >= 1.7 && was != 1) { was = 1; Beep(980, .18, .009, "triangle", 1480); }
            }
        }

        public void Grasp(out Grips.At? r, out Grips.At? l) { r = right; l = left; }
        // the card of a resident
        public string Says(Folk.Person f)
        {
            if (f != F || Kind < 0) return null; string[] what = { "подкову", "флюгер", "фонарь" }, does = { "прибивает подкову над крыльцом", "ставит на крышу кованого петушка", "вешает фонарь у крыльца" };
            return St == "go" ? "идёт в кузницу за обновкой" : St == "take" ? "забирает в кузнице " + what[Kind] : St == "carry" ? "несёт из кузницы " + what[Kind] : St == "look" ? "любуется работой" : does[Kind];
        }
    }
}
