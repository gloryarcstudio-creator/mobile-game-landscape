// Ploughing with a horse (step U665), the prototype's updatePlough159 (PG, pgOk, pgStart, pgRooks, pgDrawFur): early in the summer (seasonPos() under .5; on
// the page in spring, which this game does not have) by day (eve under .5), not in rain or a storm over .2, the camera within 44. The field: two rows of
// 5, else 4, else 3 free level cells off the shore, along x or z, within 8 of the view, its middle on screen with nothing tall toward the camera, no
// bear within 8; the nearest to the view, +.4 of the distance to a farm (12 at most). The nearest of four free residents within 25 with a way of at most
// 40 steps comes to its corner → hitch 1.2 s (the horse and the plough grow in) → five furrows .35 apart, .33 a second, the team turning in 2 s at the ends
// → unhitch 1.2 s → left: the resident is free. The team is one stiff frame at the share: the horse .62 ahead, the ploughman .32 behind. Three rooks fly in,
// hop and walk behind the plough, caw and fly off at the end. The page keeps the field until the spring ends or it ploughs anew; here one field stays until
// the second half of the summer or for 420 s, and goes when the view is over 22 away or something is built on it. The first time goes in the chronicle,
// with a message. Looks only.
// Step U900: from ArtRevision 455 (Tilled) the furrows are trenches with sods beside them (Core/Tilth), what was sown grows into rye and stays until it is reaped (Core/Reaping); no other field is ploughed meanwhile.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Ploughing : ResidentScene
    {
        public static readonly string[] STATES = { "off", "go", "hitch", "plough", "turn", "unhitch", "left" };
        public const int PASSES = 5; const double EDGE = .85;   // PG_PASS; the headland where the team turns
        protected override string Hook => "plough159";
        protected override double Patience => 70;
        public sealed class Furrow { public double O, A0, A1, S0, S1, Ts, Cut; public bool Sown; }   // across, from, to; what of it is sown and since when (Core/Sower); how far it is reaped (Core/Reaping)
        public readonly List<Furrow> Furrows = new List<Furrow>();
        public sealed class Rook { public int K; public string St = "in"; public double U, X, Y, Z, P, Ry; public double[] From, To; }
        public readonly List<Rook> Rooks = new List<Rook>();
        public Func<double, double, double, bool> BearNear;   // the bear within a distance of a point (null: none)
        public Func<bool> Sowing, Taken;               // the sower walks a furrow: the rooks hop after it; the sower has the field (null: no)
        public readonly List<int> Cells = new List<int>();
        public double X0, Z0, Ax = 1, Az, Cx, Cz = 1, Px, Pz, Yaw, A, Vis, Ph, Age; public int L = 4, H, Pass;   // the corner, along and across; the share, its heading; how far along, how large, the step; PG.k
        public bool Tilled; bool begun; public double Fallow;     // step U900: a field that lives on; how far it has gone back to grass, 0..1
        double y0, turn, clod, snort = 3;
        public readonly Part Strip, Ridge, Plough, Horse, Leg, Bird, Wing;

        public Ploughing(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 159) : base(land, lands, sites, folk, seed)
        {
            Cool = 60; Strip = NewPart("rs_pg_strip", PASSES, false); Ridge = NewPart("rs_pg_ridge", PASSES, false); Plough = NewPart("rs_pg_plough", 1, true); Horse = NewPart("rs_pg_horse", 1, true);
            Leg = NewPart("rs_bh_leg", 4, true); Bird = NewPart("rs_pg_rook", 3, true); Wing = NewPart("rs_pg_rookwing", 6, false);
        }

        public bool Ok() => Summer < .5 && EveNow < .5 && !(Wet > .2) && CamDist() < 44;   // pgOk
        public bool Idle => St == "off" || St == "left";
        public double[] On(double a, double o) => new[] { X0 + Ax * a + Cx * o, Z0 + Az * a + Cz * o };   // pgW
        public static double Across(int k) => .25 + .35 * k;                                              // pgO
        public double From(int k) => k % 2 != 0 ? L - EDGE : EDGE;                                       // pgEnds
        public double To(int k) => k % 2 != 0 ? EDGE : L - EDGE;
        bool Soft(int c, int h) => Yard(c, h) && land.Rock[c] == 0 && land.Path[c] == 0 && !folk.IsShore(c) && land.Green(c);   // pgCell

        public bool Start(bool any)
        {
            if (!Idle || Taken != null && Taken() || Tilled && Furrows.Count > 0 || !any && !Ok()) return false; if (!Find(CamX(), CamZ(), true)) return false;
            var p = On(EDGE, Across(0)); int c = CellAt(p[0], p[1]); Gy = land.StandY(p[0], p[1]);
            if (!Caller(p, c, out var f, out var way)) return false;
            Furrows.Clear(); Pass = 0; A = EDGE; Vis = Age = Fallow = 0; Px = X = p[0]; Pz = Z = p[1]; Yaw = Math.Atan2(Ax, Az); Call(f, way, c); return true;
        }

        // the place of the field nearest to a point; view: in the middle of the picture, with nothing tall before it and no bear by it
        bool Find(double tx, double tz, bool view)
        {
            int ci = (int)Math.Floor(tx), cj = (int)Math.Floor(tz); var u = ToCam(); var farms = sites.List.FindAll(b => b.T == "farm" && b.Done && !b.Ruin && !lands.Hidden(land.Idx(b.I, b.J)));
            for (int len = 5; len >= 3; len--)
            {
                double least = 1e9; bool found = false; var cells = new List<int>();
                for (int dir = 0; dir < 2; dir++)
                {
                    int ax = 1 - dir, az = dir;
                    for (int j0 = cj - 8; j0 <= cj + 8; j0++)
                        for (int i0 = ci - 8; i0 <= ci + 8; i0++)
                        {
                            if (!land.Inb(i0, j0)) continue;
                            int h = land.Heights[land.Idx(i0, j0)]; if (h < 2) continue;
                            bool ok = true; cells.Clear();
                            for (int a = 0; a < len && ok; a++) for (int o = 0; o < 2; o++) { int i = i0 + a * ax + o * az, j = j0 + a * az + o * ax; if (!land.Inb(i, j) || !Soft(land.Idx(i, j), h)) { ok = false; break; } cells.Add(land.Idx(i, j)); }
                            if (!ok) continue;
                            double mx = i0 + ax * len / 2.0 + az, mz = j0 + az * len / 2.0 + ax; if (view && !Seen(CellAt(mx, mz), u[0], u[1])) continue;
                            if (view && Project != null) { var v = Project(mx, land.StandY(mx, mz), mz); if (Math.Abs(v[0]) > .8 || Math.Abs(v[1]) > .8) continue; }
                            if (view && BearNear != null && BearNear(mx, mz, 8)) continue;
                            if (Tilled && Grazed(i0, j0, i0 + ax * len + 2 * az, j0 + az * len + 2 * ax)) continue;
                            double df = 12; foreach (var b in farms) df = Math.Min(df, Hyp(mx - b.I - 1, mz - b.J - 1));
                            double k = Hyp(mx - tx, mz - tz) + .4 * df; if (Tilled && land.Under != null && land.Under.Jungle(CellAt(mx, mz))) k += WILD; if (k >= least) continue;
                            least = k; found = true; X0 = i0; Z0 = j0; Ax = ax; Az = az; Cx = az; Cz = ax; L = len; H = h; Cells.Clear(); Cells.AddRange(cells);
                        }
                }
                if (found) return true;
            }
            return false;
        }

        // step U968: a horse or a cow that grazes on it or right beside it would stand in the rye afterwards; what is no larger than a hen flies up or runs off
        const double WILD = 7, BEAST = .4, ROUND = 1.2;      // how much further a field may lie for not being in the jungle, where its plants would have to go
        bool Grazed(double x0, double z0, double x1, double z1)
        {
            var all = land.Around; for (int k = 0; k < all.Count; k++) { ref readonly var b = ref all[k]; if (!b.Person && 2 * b.Half + b.Thick > BEAST && b.X > x0 - ROUND && b.X < x1 + ROUND && b.Z > z0 - ROUND && b.Z < z1 + ROUND) return true; }
            return false;
        }

        // step U900: a field near a point that was ploughed and sown while nobody looked, the first row `ago` seconds before the time t
        public bool Sown(double x, double z, double ago, double t)
        {
            if (!Tilled || !Idle || Furrows.Count > 0 || !Find(x, z, false)) return false; var m = On(L / 2.0, 1); Gy = land.StandY(m[0], m[1]); X = Px = m[0]; Z = Pz = m[1]; Pass = PASSES - 1; Vis = Age = Fallow = 0; St = "left"; C = CellAt(m[0], m[1]);
            for (int k = 0; k < PASSES; k++) Furrows.Add(new Furrow { O = Across(k), A0 = From(k), A1 = To(k), S0 = From(k), S1 = To(k), Ts = t - ago + k * 12.5, Sown = true }); return true;
        }
        // the nearest of four free residents within 25 with a way of at most 40 steps
        public bool Caller(double[] p, int c, out Folk.Person who, out List<int> way)
        {
            var fs = folk.People.FindAll(f => Hyp(f.X - p[0], f.Z - p[1]) < 25 && Comes(f, p[0], p[1]) && folk.SceneFree(f)); Sort(fs, (a, b) => Hyp(a.X - p[0], a.Z - p[1]) - Hyp(b.X - p[0], b.Z - p[1]));
            for (int k = 0; k < fs.Count && k < 4; k++) { way = WayTo(fs[k], c); if (way != null) { who = fs[k]; return true; } }
            who = null; way = null; return false;
        }
        public override bool Takes(int c) => Cells.Contains(c);

        // three rooks from 7 away (step U666: for the sower too), each a little later than the one before
        public void Flock(double wait)
        {
            for (int k = 0; k < 3; k++)
            {
                double a = Rand() * 6.28, x = Px + Math.Sin(a) * 7, z = Pz + Math.Cos(a) * 7, behind = .6 + .32 * k;
                Rooks.Add(new Rook { K = k, U = -k * wait, X = x, Y = Gy + 4, Z = z, Ry = a + Math.PI, From = new[] { x, Gy + 4, z }, To = new[] { Px - Math.Sin(Yaw) * behind, 0, Pz - Math.Cos(Yaw) * behind } });
            }
        }
        public void Scare()                            // pgRooksOut
        {
            foreach (var r in Rooks) if (r.St != "out") { double a = Rand() * 6.28; r.St = "out"; r.U = 0; r.From = new[] { r.X, r.Y, r.Z }; r.To = new[] { r.X + Math.Sin(a) * 8, r.Y + 4, r.Z + Math.Cos(a) * 8 }; r.Ry = a; }
        }
        void End() { Free(.6, 1); F = null; St = Furrows.Count > 0 ? "left" : "off"; Scare(); }

        void Caw(double x, double z)
        {
            if (Hyp(x - CamX(), z - CamZ()) > 14 || CamDist() > 45) return;
            double f = 560 + Rand() * 80; Beep(f, .13, .022, "sawtooth", f * .72); if (Rand() < .5) Beep(f * .95, .12, .018, "sawtooth", f * .7, .2);
        }

        void Follow(double dt, double t)               // pgRooks
        {
            bool work = St == "plough" || St == "turn" || Sowing != null && Sowing(); double hx = Math.Sin(Yaw), hz = Math.Cos(Yaw);
            for (int n = Rooks.Count - 1; n >= 0; n--)
            {
                var r = Rooks[n]; r.U += dt;
                if (r.St == "out")
                {
                    double e = Math.Min(1, r.U / 3); r.X = r.From[0] + (r.To[0] - r.From[0]) * e; r.Y = r.From[1] + (r.To[1] - r.From[1]) * e * e; r.Z = r.From[2] + (r.To[2] - r.From[2]) * e; if (e >= 1) { Rooks.RemoveAt(n); continue; }
                }
                else
                {
                    double back = .6 + .32 * r.K, side = (r.K - 1) * .12, tx = Px - hx * back + hz * side, tz = Pz - hz * back - hx * side, d = Hyp(tx - r.X, tz - r.Z);
                    if (r.St == "in" || r.St == "hop")
                    {
                        bool lands = r.St == "in"; double e = Math.Max(0, Math.Min(1, r.U / (lands ? 2.6 : .5))); r.X = r.From[0] + (r.To[0] - r.From[0]) * e; r.Z = r.From[2] + (r.To[2] - r.From[2]) * e;
                        double gy = land.StandY(r.X, r.Z); r.Y = lands ? r.From[1] + (gy - r.From[1]) * (1 - (1 - e) * (1 - e)) : gy + Math.Sin(e * Math.PI) * .18; if (e >= 1) { r.St = "walk"; r.U = 0; }
                    }
                    else if (work && d > .45)
                    {
                        r.St = "hop"; r.U = 0; r.From = new[] { r.X, r.Y, r.Z }; double x = tx + (Rand() - .5) * .1, z = tz + (Rand() - .5) * .1; r.To = new[] { x, 0, z }; r.Ry = Math.Atan2(x - r.X, z - r.Z);
                    }
                    else { if (d > .08) { double s = Math.Min(d, .2 * dt); r.X += (tx - r.X) / d * s; r.Z += (tz - r.Z) / d * s; r.Ry = Math.Atan2(tx - r.X, tz - r.Z); } r.Y = land.StandY(r.X, r.Z); }
                }
                bool fly = r.St != "walk"; r.P += ((fly ? 0 : .3 + Math.Max(0, Math.Sin(t * 5 + r.K * 2)) * .4) - r.P) * Math.Min(1, dt * 10); if (!fly && Rand() < dt * .05) Caw(r.X, r.Z);
                var w = Wl(r.X, r.Z); var m = M4.Yxz(w[0], r.Y, w[1], r.P, r.Ry, 0, 1.6); Bird.Add(m); double flap = fly ? Reduced ? .3 : Math.Sin(t * 14 + r.K) * .7 : 0;
                for (int s = 0; s < 2; s++) Wing.Add(fly ? M4.Mul(m, M4.T(s > 0 ? -.03 : .03, .075, 0), M4.RZ(s > 0 ? Math.PI - flap : flap)) : M4.S(0, 0, 0));
            }
        }

        void Draw()                                    // pgDrawFur
        {
            if (Tilled) return; double yaw = Math.Atan2(Ax, Az);
            foreach (var q in Furrows)
            {
                double len = Math.Abs(q.A1 - q.A0), mid = (q.A0 + q.A1) / 2; if (len < .02) continue;
                var p = On(mid, q.O); var w = Wl(p[0], p[1]); Strip.Put(M4.T(w[0], Gy + .004, w[1]), M4.RY(yaw), M4.S(.34, 1, len));
                p = On(mid, q.O + .1); w = Wl(p[0], p[1]); Ridge.Put(M4.T(w[0], Gy + .006, w[1]), M4.RY(yaw), M4.S(.06, 1, len));
            }
        }

        bool Spoilt()                                  // something is built or laid on the field, or its time is out and nobody looks
        {
            if (Cells.Exists(c => land.Bld[c] != 0 || land.Obj[c] != 0 || sites.WaterAt(c) || land.Heights[c] != H)) return true;
            if (St != "left" || Taken != null && Taken() || (Tilled ? Age < (Furrows.Exists(q => q.Sown) ? 1800 : 420) : Summer < .5 && Age < 420)) return false;
            var m = On(L / 2.0, 1); return Hyp(m[0] - CamX(), m[1] - CamZ()) > 22;
        }

        public override void Update(double dt, double t)
        {
            Hide(); if (Tilled && !begun)              // by the farm rye grows already when the game begins, each time at another point of its life
            {
                begun = true; var farm = sites.List.Find(b => b.T == "farm" && b.Done && !b.Ruin && !lands.Hidden(land.Idx(b.I, b.J))); if (farm != null) Sown(farm.I + 1, farm.J + 1, 70 + Rand() * 170, t);
            }
            if (St == "left") Age += dt; if (Tilled) { if (Furrows.Count == 0) land.Acre = null; else if (land.Acre == null) land.Acre = new HashSet<int>(Cells); }
            if (Furrows.Count > 0 && Spoilt()) { Furrows.Clear(); if (St == "left") St = "off"; else End(); }
            Follow(dt, t);
            if (Idle) { if (Ok() && (Cool -= dt) <= 0) Cool = St == "off" && Start(false) ? 220 + Rand() * 120 : 20; }
            else if (St == "go" ? Lost(dt) : Gone || F.State != "idle") End();
            else { if (St == "go" && Arr) Next("hitch", 1.2); if (St != "go") Work(F, dt); }
            Draw();
        }

        // step U900: the field has been reaped and is grass again
        public void Leave() { Furrows.Clear(); Fallow = 0; if (St == "left") St = "off"; Cool = Math.Max(Cool, 90 + Rand() * 60); }

        void Work(Folk.Person f, double dt)
        {
            U += dt; double go = 0; bool near = Hyp(Px - CamX(), Pz - CamZ()) < 13 && CamDist() < 40;
            if (St == "hitch")
            {
                Vis = Math.Min(1, U / 1.2); if (U >= 1.2) { Next("plough", 1); Furrows.Add(new Furrow { O = Across(0), A0 = EDGE, A1 = EDGE }); Flock(.4); }
            }
            else if (St == "plough")
            {
                double to = To(Pass), d = Math.Sign(to - From(Pass)), sp = .33 * (Reduced ? .7 : 1) * Math.Min(1, U / .6); A += d * sp * dt; go = sp * dt; var q = Furrows[Furrows.Count - 1]; q.A1 = A;
                if ((clod -= dt) <= 0) { clod = .45 + Rand() * .3; if (near) { var c = On(A, Across(Pass) + .12); var w = Wl(c[0], c[1]); Soil(w[0], Gy + .02, w[1], 5, .25, .35, .8, .7, .4, .2, .3, .3); } }
                if (!Said && near && U > 2) { Said = true; Tell("plough1", "Пашут землю, а за плугом скачут грачи"); }   // «У деревни впервые вспахали полосу на лошади»
                if ((A - to) * d >= 0)
                {
                    A = q.A1 = to; if (Pass >= PASSES - 1) { Next("unhitch", 1.2); Scare(); } else { Next("turn", 2); y0 = Yaw; turn = Yaw + 2 * Wrap(Math.Atan2(Cx, Cz) - Yaw); }
                }
            }
            else if (St == "turn")
            {
                double e = Math.Min(1, U / 2), s = e * e * (3 - 2 * e); Yaw = y0 + (turn - y0) * s; go = dt * .12; var p = On(A, Across(Pass) + .35 * s); Px = p[0]; Pz = p[1];
                if (e >= 1) { Pass++; Next("plough", 1); int back = Pass % 2 != 0 ? -1 : 1; Yaw = Math.Atan2(Ax * back, Az * back); Furrows.Add(new Furrow { O = Across(Pass), A0 = A, A1 = A }); }
            }
            else { Vis = Math.Max(0, 1 - U / 1.2); if (U >= 1.2) { End(); Done?.Invoke(); return; } }   // unhitch
            if (St != "turn") { var p = On(A, Across(Pass)); Px = p[0]; Pz = p[1]; }
            if (near && (snort -= dt) <= 0) { snort = 5 + Rand() * 5; Beep(150, .32, .009, "sawtooth", 95); }
            Ph += go / .06 * (Reduced ? .5 : 1);
            var at = Wl(Px, Pz); double v = Math.Max(.001, Vis); var m = M4.Mul(M4.T(at[0], Gy, at[1]), M4.RY(Yaw), M4.S(v, v, v)); Plough.Add(m); m = M4.Mul(m, M4.T(0, 0, .62)); Horse.Add(m);
            for (int l = 0; l < 4; l++) Leg.Put(m, M4.T(HorseBath.HIP[l][0], .245, HorseBath.HIP[l][1]), M4.RX(Math.Sin(Ph + (l == 0 || l == 3 ? 0 : Math.PI)) * .5 * (go > 0 ? 1 : 0)));
            double k = Math.Min(1, dt * 8); f.X += (Px - Math.Sin(Yaw) * .32 - f.X) * k; f.Z += (Pz - Math.Cos(Yaw) * .32 - f.Z) * k; f.Rot = Yaw; f.RotX = Reduced ? 0 : .14 * Vis; f.SitY = go > 0 && !Reduced ? Math.Abs(Math.Sin(Ph * .5)) * .03 : 0;
        }
        public Action Done;                            // the field is ploughed (Core/Sower)
    }
}
