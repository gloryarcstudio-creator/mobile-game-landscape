// A straw hat blown off by the wind (step U594), the prototype's updateHat121 (HT, htStart, htLine, htChase): by day (eve under .3), dry, in a
// wind over .5, the camera within 40. The place: a free cell within 5 of a point two steps toward the camera, with 2.8 of free level ground
// downwind (or up to .7 aside). The nearest free resident 3..20 away comes in a straw hat: go → stand 1.6 s against the wind → chase: the hat
// flies off end over end, rolls on its rim, falls and lies; the resident hops, runs after it from .6 s on, waits while it still rolls and goes
// again if it lies over .7 away → pick 3.2 s (bends, lifts it, puts it on) → tail: goes about in the hat for up to 40 s → off. The first one
// near the view goes in the chronicle, with a message. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class HatChase : ResidentScene
    {
        public static readonly string[] STATES = { "off", "go", "stand", "chase", "pick", "tail" }, HAT = { "none", "head", "fly", "roll", "fall", "lie", "hand" };
        static readonly double[] ASIDE = { 0, .35, -.35, .7, -.7 };
        protected override string Hook => "hat";
        public string Hs = "none";                     // where the hat is
        public double Dir, He, Hx, Hy, Hz, Vx, Vy, Vz, Fl, Rs, Rl; public int H0, Picks;   // the way downwind; the hat's clock, place, speed, tumble, roll speed and turn; the ground's height; hats picked up
        Folk.Person wearer; bool told;                 // the one who goes about in it afterwards
        public readonly Part Hat;

        public HatChase(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 121) : base(land, lands, sites, folk, seed) { Cool = 120; Hat = NewPart("rs_ht_hat", 1, true); }

        bool Want() => EveNow < .3 && Wind > .5 && !(Wet > .2);   // htWant
        bool Ground58(int c) => land.Heights[c] >= 2 && land.Obj[c] == 0 && land.Bld[c] == 0 && land.BridgeAt[c] == 0 && land.StairCell[c] == 0 && land.Rock[c] == 0 && !lands.Hidden(c);   // freeGround58
        bool Fits(double x, double z) { int c = CellAt(x, z); return Ground58(c) && land.Heights[c] == H0; }   // htOk
        bool Line(int c, double a)                     // htLine
        {
            double x0 = c % land.W + .5, z0 = c / land.W + .5;
            for (double s = .3; s <= 2.8; s += .25)
            {
                int i = (int)Math.Floor(x0 + Math.Sin(a) * s), j = (int)Math.Floor(z0 + Math.Cos(a) * s); if (!land.Inb(i, j)) return false;
                int k = land.Idx(i, j); if (!Ground58(k) || land.Heights[k] != land.Heights[c]) return false;
            }
            return true;
        }

        public bool Start(bool any)
        {
            if (St != "off" || !any && CamDist() > 40) return false;
            var u = ToCam(); double px = CamX() + u[0] * 2, pz = CamZ() + u[1] * 2; var L = new List<double[]>();   // score, cell, the way
            for (int j = (int)Math.Floor(pz) - 5; j <= (int)Math.Floor(pz) + 5; j++)
                for (int i = (int)Math.Floor(px) - 5; i <= (int)Math.Floor(px) + 5; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j); if (!Ground58(c) || Held(c)) continue;
                    foreach (double da in ASIDE) if (Line(c, WindA() + da)) { L.Add(new[] { Hyp(i + .5 - px, j + .5 - pz) + Math.Abs(da) * 2, c, WindA() + da }); break; }
                }
            Sort(L, (a, b) => a[0] - b[0]);
            for (int s = 0; s < L.Count && s < 4; s++)
            {
                int c = (int)L[s][1]; Folk.Person f = null; double fd = 20;
                foreach (var p in folk.People) { if (!folk.SceneFree(p)) continue; double d = Hyp(p.X - c % land.W - .5, p.Z - c / land.W - .5); if (d >= 3 && d < fd) { fd = d; f = p; } }
                if (f == null) return false;
                var way = WayTo(f, c); if (way == null) continue;
                Hs = "head"; wearer = null; H0 = land.Heights[c]; Dir = L[s][2]; Call(f, way, c); return true;
            }
            return false;
        }

        void Finish(bool keep)                         // htRelease, htFinish
        {
            var f = F; Free(.6, 1); F = null; U = 0;
            if (keep && f != null) { wearer = f; St = "tail"; Hs = "head"; } else { wearer = null; St = "off"; Hs = "none"; Hide(); }
        }
        bool Run()                                     // htChase: after the hat; false when there is no way to it
        {
            int c = CellAt(Hx, Hz); var way = folk.BfsPath(folk.CellOf(F), x => x == c); if (way == null || way.Count > 30) { Finish(false); return false; }
            Arr = false; folk.Send(F, way, Hook); return true;
        }
        static double Sm(double k) => SStep(0, 1, k);
        void Draw(double x, double y, double z, double rx, double ry, double rz, double roll = 0) { Hide(); var m = M4.Yxz(x, y, z, rx, ry, rz); Hat.Add(roll != 0 ? M4.Mul(m, M4.RY(roll)) : m); }

        public override void Update(double dt, double t)
        {
            if (St == "off") { Hide(); if (!Want() || (Cool -= dt) > 0) return; Cool = Start(false) ? 160 + Rand() * 100 : 25; return; }
            double bx, by, bz;                         // the resident as last drawn
            if (St == "tail")
            {
                U += dt; if (!folk.People.Contains(wearer) || U > 40 || U > 8 && !NearCam(folk.CellOf(wearer))) { wearer = null; St = "off"; Hs = "none"; Hide(); return; }
                Folk.Drawn(wearer, out bx, out by, out bz); Draw(bx, by + .44, bz, -.08, wearer.Rot, 0); return;
            }
            var f = F; W += dt;
            if (Gone || W > 90 || (St == "go" || St == "chase" && U > .7) && !Arr && f.Next != Hook || (St == "stand" || St == "pick") && f.State != "idle") { Finish(false); return; }
            Folk.Drawn(f, out bx, out by, out bz);
            if (St == "go") { if (Arr) { Arr = false; St = "stand"; U = 0; } }
            else if (St == "stand")
            {
                U += dt; f.Rot += Wrap(Dir + Math.PI - f.Rot) * Math.Min(1, dt * 4);
                if (U > 1.6) { St = "chase"; U = 0; Hs = "fly"; He = 0; double sp = 1 + .6 * Wind; Hx = bx; Hy = by + .44; Hz = bz; Vx = Math.Sin(Dir) * sp; Vz = Math.Cos(Dir) * sp; Vy = 1; Fl = 0; if (NearCam(C)) { Beep(520, .5, .006, "sine", 180); Beep(780, .12, .012, "triangle", 620, .15); } }
            }
            else if (St == "chase")
            {
                U += dt; f.SitY = U < .35 ? .05 * Math.Sin(Math.PI * U / .35) : 0;
                if (U > .6 && U - dt <= .6) { if (!Run()) return; }
                else if (U > .6 && Arr)
                {
                    if (Hs != "lie") f.Rot += Wrap(Math.Atan2(Hx - f.X, Hz - f.Z) - f.Rot) * Math.Min(1, dt * 5);
                    else if (Hyp(Hx - f.X, Hz - f.Z) > .7) { if (!Run()) return; }
                    else { St = "pick"; U = 0; Sx = f.X; Sz = f.Z; Arr = false; }
                }
                if (U > 25) { Finish(false); return; }
                if (!told && U > 1 && NearCam(C)) { told = true; Tell("hat1", "Ветер сорвал шляпу! Житель бежит за ней"); }   // «Ветер впервые сорвал шляпу с жителя»
            }
            else if (St == "pick")
            {
                U += dt; double e = U, ux = Hx - Sx, uz = Hz - Sz, ud = Hyp(ux, uz); if (ud == 0) ud = 1; double gx = Hx - ux / ud * .24, gz = Hz - uz / ud * .24, k = e < .4 ? Sm(e / .4) : 1;
                f.X = e < .4 ? Sx + (gx - Sx) * k : gx; f.Z = e < .4 ? Sz + (gz - Sz) * k : gz; f.Rot = Math.Atan2(ux, uz);
                f.RotX = e < .4 ? 0 : e < 1 ? .55 * Sm((e - .4) / .3) : e < 1.5 ? .55 * (1 - Sm((e - 1) / .5)) : 0;
                if (e >= 1 && Hs == "lie") { Hs = "hand"; Picks++; if (NearCam(C)) Beep(660, .08, .008, "triangle", 880); }
                if (e > 3.2) { Finish(true); return; }
            }
            Blow(dt, bx, by, bz);
        }

        // the hat on the head, in the air, on the ground or in the hand
        void Blow(double dt, double bx, double by, double bz)
        {
            double gy = land.StandY(Hx, Hz);
            if (Hs == "head") Draw(bx, by + .44, bz, -.08, F.Rot, 0);
            else if (Hs == "fly")
            {
                He += dt; Vy -= 3.2 * dt; double nx = Hx + Vx * dt, nz = Hz + Vz * dt; if (Fits(nx, nz)) { Hx = nx; Hz = nz; } else { Vx *= .3; Vz *= .3; }
                Hy += Vy * dt; Fl += dt * 7; double g = land.StandY(Hx, Hz); if (Hy <= g + .12 && Vy < 0) { Hs = "roll"; Hy = g + .12; Rs = .9; Rl = 0; }
                Draw(Hx, Hy, Hz, Fl, Dir, Math.Sin(Fl * .7) * .6);
            }
            else if (Hs == "roll")
            {
                Rs = Math.Max(0, Rs - .5 * dt); double nx = Hx + Math.Sin(Dir) * Rs * dt, nz = Hz + Math.Cos(Dir) * Rs * dt; if (Fits(nx, nz)) { Hx = nx; Hz = nz; Rl += Rs * dt / .12; } else Rs = 0;
                Hy = land.StandY(Hx, Hz) + .12; if (Rs < .06) { Hs = "fall"; He = 0; }
                Draw(Hx, Hy, Hz, 0, Dir, Math.PI / 2, Rl);
            }
            else if (Hs == "fall" || Hs == "lie")
            {
                He += dt; bool lies = Hs == "lie"; double k = lies ? 1 : Sm(He / .5), wob = lies ? Math.Max(0, .6 - He) * .25 * Math.Sin(He * 25) : 0; if (!lies && He > .5) { Hs = "lie"; He = 0; }
                Hy = gy + .12 + (.006 - .12) * k; Draw(Hx, Hy, Hz, wob, Dir, Math.PI / 2 * (1 - k), k < 1 ? Rl : 0);
            }
            else if (Hs == "hand")
            {
                double k = Sm((U - 1) / .5), hy = by + .44; Hy = gy + .006 + (hy - gy - .006) * k; Draw(Hx + (bx - Hx) * k, Hy, Hz + (bz - Hz) * k, -.08 * k, F.Rot, 0);
                if (U >= 1.5) Hs = "head";
            }
        }
    }
}
