// Catching crayfish by lantern (step U599), the prototype's updateCrayfish201 (CRF, crfStart, crfNext, crfHome): once a night (eve over .62), not in
// rain or a storm over .3, the camera within 40. The place: a low bank off the paths within 10 of the view, water at .6 and 1.2 straight out and to
// both sides, land beside for the bucket, nothing tall toward the camera from the bank and .7 out. The nearest of six free residents comes with a
// lantern and a bucket: go → set 1 s (puts the bucket down) → wade 2 s → peer 1..1.8 s → grab .55 s → miss .8 s, or lift 1.3 s → turn .7 s → toss
// .5 s (it flies into the bucket) → aim .6 s → move …; after 3 or 4 catches, or 55 s, or when the night or the weather ends it: back 2 s → pick
// 1.2 s (the bucket) → home, to a house within 14, with both → off. The lantern glows, lights the ground or the water under it and is mirrored
// toward the camera. The first catch near the view goes in the chronicle, with a message. The sounds are not ported. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class CrayfishCatcher : ResidentScene
    {
        public static readonly string[] STATES = { "off", "go", "set", "wade", "move", "peer", "grab", "miss", "lift", "turn", "toss", "aim", "back", "pick", "home" };
        static readonly double[][] WET = { new[] { .6, 0 }, new[] { 1.2, 0 }, new[] { .6, -.65 }, new[] { .6, .65 }, new[] { .85, -.5 }, new[] { .85, .5 } };   // what must be water: straight out, aside
        protected override string Hook => "crayfish201";
        public Action<double, double> Ripple;          // a ring on the water
        public double A, Yaw, Y0, Tx, Tz, Depth, Life, LampF, Hp, Rip, Kx, Kz;   // the way to the water; the resident's turn, and as the state began; where it wades; how deep it stands, 0..1; since it came; how bright and how low the lantern is; to the next ring; the bucket's place
        public int Catches, Tries, Goal = 4; public bool Hold, Stands, Night, Flies;   // a crayfish in the hand; the bucket stands on the bank; it has been this night; a crayfish on its way to the bucket
        public double Fx, Fy, Fz, Fu, Fr, Ball; bool wet;   // where that one was let go, its clock and spin; the glow's radius; the resident stands in the water
        public readonly Part Lamp, Core, Bucket, Cray; public readonly Light Glow, Pool, Streak;

        public CrayfishCatcher(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 201) : base(land, lands, sites, folk, seed)
        {
            Cool = 40; Lamp = NewPart("rs_wm_lamp", 1, false); Core = NewPart("rs_wm_core", 1, false, 0xffd27a); Bucket = NewPart("rs_crf_bucket", 1, true); Cray = NewPart("rs_crf_cray", 2, false);
            Glow = NewLight(0xffa840, false); Pool = NewLight(0xffb850, true); Streak = NewLight(0xffc060, true); Glow.Far = 2.2; Glow.Power = .9; Glow.Walks = true;
        }

        bool Ok() => EveNow > .62 && !(Wet > .3) && CamDist() < 40;   // crfOk
        bool Water(double x, double z) => sites.WaterAt(CellAt(x, z));
        double[] Out(double al, double sd) => new[] { X + Math.Sin(A) * al + Math.Cos(A) * sd, Z + Math.Cos(A) * al - Math.Sin(A) * sd };   // crfPt
        sealed class Spot { public int C; public double K, A; }

        public bool Start(bool any)
        {
            if (St != "off" || !any && !Ok()) return false;
            var u = ToCam(); double tx = CamX(), tz = CamZ(); var L = new List<Spot>();
            for (int j = (int)Math.Floor(tz) - 10; j <= tz + 10; j++)
                for (int i = (int)Math.Floor(tx) - 10; i <= tx + 10; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j); double bx = i + .5, bz = j + .5, d = Hyp(bx - tx, bz - tz); if (d > 10 || !Bank(c) || land.Path[c] != 0 || BankTaken != null && BankTaken(bx, bz)) continue;
                    double a = Sandpipers.WaterRot(land, sites, c), wx = Math.Sin(a), wz = Math.Cos(a), px = Math.Cos(a), pz = -Math.Sin(a);
                    if (Array.Exists(WET, q => !Water(bx + wx * q[0] + px * q[1], bz + wz * q[0] + pz * q[1])) || Water(bx - wx * .12 + px * .28, bz - wz * .12 + pz * .28)) continue;
                    if (InSight(bx, bz, u[0], u[1], 3.01) && InSight(bx + wx * .7, bz + wz * .7, u[0], u[1], 3.01)) L.Add(new Spot { C = c, K = d, A = a });
                }
            Sort(L, (p, q) => p.K - q.K);
            for (int n = 0; n < L.Count && n < 4; n++)
            {
                int c = L[n].C; double bx = c % land.W + .5, bz = c / land.W + .5; folk.Measure(c, f => Hyp(f.X - bx, f.Z - bz) < 25 && folk.SceneFree(f), 200);
                var fs = folk.People.FindAll(f => folk.SceneFree(f) && folk.Far(folk.CellOf(f)) <= 200 && Hyp(f.X - bx, f.Z - bz) < 25); Sort(fs, (p, q) => Hyp(p.X - bx, p.Z - bz) - Hyp(q.X - bx, q.Z - bz));
                for (int k = 0; k < fs.Count && k < 6; k++)
                {
                    var way = WayTo(fs[k], c); if (way == null) continue;
                    A = L[n].A; X = bx; Z = bz; Life = Depth = LampF = Hp = 0; Catches = Tries = 0; Hold = Stands = Flies = wet = false; Goal = 3 + (int)Math.Floor(Rand() * 2); Call(fs[k], way, c); return true;
                }
            }
            return false;
        }

        void Release()                                 // crfRelease: out of the water, and free
        {
            if (wet && folk.People.Contains(F)) { F.X = X - Math.Sin(A) * .05; F.Z = Z - Math.Cos(A) * .05; }
            wet = false; Free(.6, 1);
        }
        void End() { Release(); F = null; St = "off"; Flies = Hold = false; Hide(); Glow.On = Pool.On = Streak.On = false; }   // crfFinish
        bool Home()                                    // crfHome: to one of the three nearest houses
        {
            var f = F; Release(); var L = sites.List.FindAll(b => b.T == "house" && b.Done && !b.Ruin && Hyp(b.I + 1 - f.X, b.J + 1 - f.Z) < 14); Sort(L, (p, q) => Hyp(p.I + 1 - f.X, p.J + 1 - f.Z) - Hyp(q.I + 1 - f.X, q.J + 1 - f.Z));
            for (int n = 0; n < L.Count && n < 3; n++)
            {
                var b = L[n]; var way = folk.BfsPath(folk.CellOf(f), x => sites.InRing(x, b) && land.Obj[x] == 0 && land.Bld[x] == 0 && land.Heights[x] >= 2 && !sites.WaterAt(x), folk.Steps(40)); if (way == null || way.Count > 40) continue;
                St = "home"; W = 0; Arr = false; folk.Send(f, way, Hook); return true;
            }
            return false;
        }
        void Wade(string st, double[] to, double dur) { Sx = F.X; Sz = F.Z; Tx = to[0]; Tz = to[1]; Next(st, dur); }
        void Look()                                    // crfNext: to another place, or back
        {
            if (Catches >= Goal || Life > 55 || !Ok()) { Wade("back", Out(-.05, 0), 2); return; }
            for (int k = 0; k < 10; k++)
            {
                double al = .45 + Rand() * .4; var p = Out(al, (Rand() - .5) * 1.3); double d = Hyp(p[0] - F.X, p[1] - F.Z);
                if (!(d < .25) && Water(p[0], p[1])) { Wade("move", p, Math.Max(1.2, Math.Min(4, d / .22))); return; }
            }
            Next("peer", 1);
        }
        double ToBucket => Math.Atan2(Kx - F.X, Kz - F.Z);

        public override void Update(double dt, double t)
        {
            if (St == "off") { if (EveNow < .3) Night = false; if (!Night && Ok() && (Cool -= dt) <= 0) { Cool = 20; if (Start(false)) Night = true; } return; }
            var f = F; bool walks = St == "go" || St == "home"; if (walks) W += dt;
            if (Gone || St == "go" && (W > 60 || !Arr && f.Next != Hook) || St == "home" && (W > 45 || Arr || f.Next != Hook) || !walks && f.State != "idle") { End(); Cool = 200 + Rand() * 100; return; }
            var M = Body(f, true);                     // as last drawn
            if (St == "go" && Arr) { Next("set", 1); Yaw = A + .7; }
            double low = 0; if (!walks && !Act(dt, M, ref low)) return;
            LampF = Math.Max(0, LampF - dt * .6); Hp += (low - Hp) * Math.Min(1, dt * 4); Hide(); Draw(dt, t, M, walks);
        }

        bool Close => Hyp(F.X - CamX(), F.Z - CamZ()) < 14 && CamDist() < 38;

        // what it does now; false when the scene is over
        bool Act(double dt, double[] M, ref double low)
        {
            var f = F; U += dt; Life += dt; double e = Math.Min(1, U / Dur), k = e * e * (3 - 2 * e), bend = 0; string st = St;
            if (st == "set")
            {
                bend = .5 * Math.Sin(Math.PI * e); Depth = 0; if (e > .5 && !Stands) { Stands = true; if (Close) Beep(300, .05, .01, "square", 250); var p = Out(-.12, .28); Kx = p[0]; Kz = p[1]; }
                if (e >= 1) { Wade("wade", Out(.6, 0), 2); Yaw = A; }
            }
            else if (st == "wade" || st == "move" || st == "back")
            {
                f.X = Sx + (Tx - Sx) * k; f.Z = Sz + (Tz - Sz) * k; low = st == "move" ? 1 : st == "wade" ? k : 1 - k; bend = st == "move" ? .4 : .15; Depth = low;
                double dx = Tx - Sx, dz = Tz - Sz; if (Hyp(dx, dz) > .02) { double y = Math.Atan2(dx, dz); if (st == "move") y = A + Math.Max(-1.1, Math.Min(1.1, Wrap(y - A))); Yaw += Wrap(y - Yaw) * Math.Min(1, dt * 5); }
                if ((Rip -= dt) <= 0 && sites.WaterAt(folk.CellOf(f))) { Rip = .55; Ripple?.Invoke(f.X, f.Z); if (Close) Beep(220, .1, .004, "sawtooth", 120); }
                if (e >= 1) { if (st == "back") { Next("pick", 1.2); Y0 = Yaw; } else Next("peer", 1 + Rand() * .8); }
            }
            else if (st == "peer") { low = 1; bend = .62; LampF = Math.Min(1, LampF + dt * 2); if (e >= 1) { Next("grab", .55); Tries++; } }
            else if (st == "grab")
            {
                low = 1; bend = .62 + .25 * Math.Sin(Math.PI * Math.Min(1, e * 1.5)); if (e >= .4 && (U - dt) / Dur < .4) { Ripple?.Invoke(f.X + Math.Sin(Yaw) * .22, f.Z + Math.Cos(Yaw) * .22); if (Close) Beep(340, .08, .008, "sine", 160); }
                if (e >= 1) { if (Rand() < .62 || Tries >= 3 && Catches == 0) { Hold = true; Next("lift", 1.3); if (Close) Beep(660, .08, .01, "triangle", 880); } else Next("miss", .8); }
            }
            else if (st == "lift") { low = 1 - k; bend = .62 * (1 - k); if (e >= 1) { Next("turn", .7); Y0 = Yaw; } }
            else if (st == "turn") { Yaw = Y0 + Wrap(ToBucket - Y0) * k; if (e >= 1) Next("toss", .5); }
            else if (st == "toss")
            {
                bend = -.12 * Math.Sin(Math.PI * e); if (e >= .3 && Hold) { Hold = false; var p = At(M, .06, .27, .15); Flies = true; Fx = p[0]; Fy = p[1]; Fz = p[2]; Fu = 0; Fr = Rand() * 6; if (Close) Beep(500, .05, .008, "triangle", 380); }
                if (e >= 1) { Next("aim", .6); Y0 = Yaw; }
            }
            else if (st == "aim") { Yaw = Y0 + Wrap(A - Y0) * k; low = k; if (e >= 1) Look(); }
            else if (st == "miss") { low = 1; bend = .5; if (e >= 1) Look(); }
            else
            {
                Depth = 0; bend = .55 * Math.Sin(Math.PI * e); Yaw = Y0 + Wrap(ToBucket - Y0) * Math.Min(1, k * 2); if (e > .5 && Stands) { Stands = false; if (Close) Beep(280, .05, .01, "square", 240); }
                if (e >= 1) { if (!Home()) { End(); Cool = 200; return false; } return true; }
            }
            f.Rot = Yaw; wet = sites.WaterAt(folk.CellOf(f)); f.SitY = wet ? (WaterY() - .07 - land.StandY(f.X, f.Z)) * Depth : 0; f.RotX += (bend * (Reduced ? .6 : 1) - f.RotX) * Math.Min(1, dt * 6);
            return true;
        }

        void Draw(double dt, double t, double[] M, bool walks)
        {
            var f = F; bool m = !Reduced; double[] fly = null, at = land.ArtRevision >= 455 ? Wl(Kx, Kz) : new[] { Kx, Kz };   // step U760: the bucket stands where the ground is drawn, as the resident does
            if (Flies)
            {
                Fu += dt / .55; double e = Math.Min(1, Fu), by = land.StandY(Kx, Kz) + .075; fly = M4.Xyz(Fx + (at[0] - Fx) * e, Fy + (by - Fy) * e + Math.Sin(Math.PI * e) * .22, Fz + (at[1] - Fz) * e, Fr + e * 4, Fr + e * 7, 0, 1.6);
                if (e >= 1)
                {
                    Flies = false; fly = null; Catches++; if (Close) { Beep(950, .03, .012, "square", 700); Beep(760, .03, .01, "square", 600, .06); }
                    if (!Said && Close) { Said = true; Tell("crayfish1", "У берега с фонарём ловят раков — один уже в ведре"); }   // «Ночью у реки впервые ловили раков с фонарём»
                }
            }
            var lamp = M4.Mul(M, M4.T(-.135 + .055 * Hp, .16 + .04 * Hp, .04 + .1 * Hp), M4.RX(-f.RotX + (m && walks ? Math.Sin(t * 5) * .12 : 0))); Lamp.Add(lamp); Core.Add(lamp);
            // the page has a ball, a disc and a strip; here soft discs of that size
            var p = At(lamp, 0, -.052, 0); double ek = Math.Max(.35, EveNow), wl = WaterY(); bool over = Water(p[0], p[2]);
            Glow.On = Pool.On = true; Glow.X = Pool.X = Streak.X = p[0]; Glow.Y = p[1]; Glow.Z = Pool.Z = Streak.Z = p[2]; Ball = .085 + .02 * LampF + (m ? Math.Sin(t * 9) * .004 : 0); Glow.Size = Ball * 2 / .2867; Glow.Alpha = .3 * ek;
            Pool.Y = (over ? wl : land.Underfoot(p[0], p[2])) + .012; Pool.Wide = Pool.Long = 2 * (.3 + .12 * LampF); Pool.Alpha = .12 * ek * (1 + .5 * LampF);
            Streak.On = over; if (over)
            {
                double dx = CamPX() - p[0], dz = CamPZ() - p[2], l = Hyp(dx, dz); if (l == 0) l = 1; Streak.Ry = Math.Atan2(dx, dz); Streak.Wide = .07; Streak.Long = .4 + .2 * LampF; Streak.Alpha = .18 * ek * (m ? .85 + .15 * Math.Sin(t * 7) : 1);
                Streak.X += dx / l * Streak.Long / 2; Streak.Z += dz / l * Streak.Long / 2; Streak.Y = wl + .014;   // from the lantern toward the camera
            }
            Bucket.Add(Stands ? M4.Xyz(at[0], land.StandY(Kx, Kz), at[1], 0, A, 0) : M4.Mul(M, M4.T(.125, .03, .02), M4.RX(-f.RotX)));
            if (Hold || fly != null) Cray.Add(Hold ? M4.Mul(M, M4.T(.06, .27, .15), M4.RY(Math.PI / 2), M4.RZ(m ? Math.Sin(t * 12) * .25 : 0), M4.S(1.6, 1.6, 1.6)) : M4.S(0, 0, 0));
            if (fly != null) Cray.Add(fly);
        }
    }
}
