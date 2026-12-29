// Tarring a boat on the shore (step U662), the prototype's updateTar212 (SMB, smbOk, smbStart, smbPuff): by day (eve under .55), not in rain over .2, the
// camera within 44 (on the page in spring, which this game does not have). The place: a low bank cell within 12 of the view, its frame turned to the water
// (x along the shore, z toward it); the upturned boat lies on two trestles .12 behind the middle of the cell, the fire with its tripod and tar pot .56
// along the shore from it, on the side that is free; the ends of the boat, the fire and where the resident stands (z −.27) are dry level ground. Scored by
// the distance to the view, +3 seen from the land, +4 with something tall toward the camera. The nearest free resident within 25 with a way of at most
// 40 steps comes: to the pot 1 s → light 2 s (kneels, the flame grows) → heat 3 s → for each of the five parts of the hull, from the fire on: dip .8 s →
// walk .5 s → paint 2.4 s (it darkens) → back .5 s → … → done 2 s (steps back and looks) → left: the resident is free, the fire goes out in 8 s, the boat
// stays 240 s or until the view is over 25 away, then shrinks in .8 s → off. The first time goes in the chronicle, with a message. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class BoatTarring : ResidentScene
    {
        public static readonly string[] STATES = { "off", "go", "to", "light", "heat", "dip", "walk", "paint", "back", "done", "left" };
        const int PUFFS = 24; const double FIRE = .56, BEHIND = -.27, STEP = .135, UP = .111;   // the fire along the shore, the painter behind the boat, the parts of the hull, the top of the trestles
        static readonly double[] WIDE = { .12, .2, .25, .2, .12 }, HIGH = { .075, .09, .095, .09, .075 };   // SMB_W, SMB_H
        static readonly double[] WOOD = Evening.Lin(0xa9875c), TAR = Evening.Lin(0x2a231d);
        protected override string Hook => "tar212";
        public double Age, G, Fl; public int Side = 1, Done;   // the boat's time and size, the flame; the fire's side; how many parts are done
        public readonly double[] Tarred = new double[5];
        sealed class Smoke { public double A = 9, L = 1, X, Y, Z; }
        readonly Smoke[] smoke = new Smoke[PUFFS]; int last; double puff, crackle, stroke;
        public readonly Part Hull, Trestles, Fire, Flame, Brush, Fumes; public readonly Part[] Bottom; public readonly Part Rim;      // step U1095: the boat of Core/Upturned instead of the boxes

        public BoatTarring(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 212) : base(land, lands, sites, folk, seed)
        {
            Cool = 70; for (int k = 0; k < PUFFS; k++) smoke[k] = new Smoke();
            Hull = NewTinted("rs_smb_box", 8, true); Trestles = NewPart("rs_smb_trestle", 1, true); Fire = NewPart("rs_smb_fire", 1, true); Flame = NewPart("rs_smb_flame", 2, false, 0xff9a2e);
            Brush = NewPart("rs_smb_brush", 1, false); Fumes = NewPart("rs_smb_smoke", PUFFS, false, 0x4a4640, .42);
            if (land.ArtRevision < 455) return; Bottom = new Part[Skiffs.HULLPARTS]; for (int k = 0; k < Bottom.Length; k++) Bottom[k] = NewTinted("own_smb_hull" + k, 1, true); Rim = NewPart("own_smb_rim", 1, true);
        }

        public bool Ok() => EveNow < .55 && !(Wet > .2) && CamDist() < 44;   // smbOk
        sealed class Spot { public int C, Side; public double K, A, X, Z; }

        bool LowBank(int c)                            // wsBank and lowShore
        {
            if (!Bank(c) || land.Heights[c] != 2) return false;
            foreach (var d in DIRS) { int i = c % land.W + d[0], j = c / land.W + d[1]; if (land.Inb(i, j) && sites.WaterAt(land.Idx(i, j)) && !lands.Hidden(land.Idx(i, j))) return true; }
            return false;
        }
        bool Dry(double x, double z, double y0, double low)   // smbFree
        {
            int c = CellAt(x, z); if (c < 0 || sites.WaterAt(c) || land.Obj[c] != 0 || land.Bld[c] != 0 || land.BridgeAt[c] != 0 || lands.Hidden(c)) return false;
            double y = land.StandY(x, z); return Math.Abs(y - y0) < .07 && y >= low;
        }

        public bool Start(bool any)
        {
            if (St != "off" || !any && !Ok()) return false;
            var u = ToCam(); double tx = CamX(), tz = CamZ(), low = WaterY() + .04; int ci = (int)Math.Floor(tx), cj = (int)Math.Floor(tz); var L = new List<Spot>();
            for (int j = cj - 12; j <= cj + 12; j++)
                for (int i = ci - 12; i <= ci + 12; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j); double d = Hyp(i + .5 - tx, j + .5 - tz); if (!LowBank(c) || d > 12 || BankTaken != null && BankTaken(i + .5, j + .5)) continue;
                    double a = Sandpipers.WaterRot(land, sites, c), sn = Math.Sin(a), cs = Math.Cos(a), bx = i + .5 - sn * .12, bz = j + .5 - cs * .12, y0 = land.StandY(bx, bz); if (y0 < low) continue;
                    bool On(double lx, double lz) => Dry(bx + lx * cs + lz * sn, bz - lx * sn + lz * cs, y0, low);
                    if (!On(0, 0) || !On(.33, 0) || !On(-.33, 0) || !On(0, BEHIND) || !On(.27, BEHIND) || !On(-.27, BEHIND)) continue;
                    int side = On(FIRE, 0) && On(FIRE, -.2) ? 1 : On(-FIRE, 0) && On(-FIRE, -.2) ? -1 : 0; if (side == 0) continue;
                    L.Add(new Spot { C = c, Side = side, A = a, X = bx, Z = bz, K = d + (sn * u[0] + cs * u[1] < 0 ? 3 : 0) + (Seen(c, u[0], u[1]) ? 0 : 4) });
                }
            Sort(L, (p, q) => p.K - q.K); SeenFirst(L, 8, s => s.C);
            for (int n = 0; n < L.Count && n < 8; n++)
            {
                var S = L[n]; var f = Nearest(S.X, S.Z); if (f == null) { if (folk.Zones) continue; return false; }
                var way = WayTo(f, S.C); if (way == null) continue;
                X = S.X; Z = S.Z; Gy = land.StandY(X, Z); Ry = S.A; Side = S.Side; G = Age = Fl = puff = 0; Done = 0; Array.Clear(Tarred, 0, 5); Call(f, way, S.C); return true;
            }
            return false;
        }
        public override bool Takes(int c) { if (c == C) return true; var p = Pt(Side * FIRE, 0); return c == CellAt(p[0], p[1]); }   // the boat's cell and the fire's

        void End() { Free(.6, 1); F = null; St = "left"; Age = 0; Cool = 200 + Rand() * 100; }

        void Puff()                                    // smbPuff
        {
            var p = smoke[last = (last + 1) % PUFFS]; var w = Ground(Pt(Side * FIRE, 0)); p.A = 0; p.L = 2.2 + Rand() * .8; p.X = w[0] + (Rand() - .5) * .03; p.Z = w[2] + (Rand() - .5) * .03; p.Y = w[1] + .16;
        }

        public override void Update(double dt, double t)
        {
            Hide();
            if (St == "left")
            {
                Age += dt; if (Age > 240 || lands.Hidden(C) || land.Obj[C] != 0 || land.Bld[C] != 0 || Hyp(X - CamX(), Z - CamZ()) > 25) { G -= dt / .8; if (G <= 0) { G = 0; St = "off"; } }
            }
            if (St == "off") { if ((Cool -= dt) <= 0) { Cool = 20; if (Ok() && Start(false)) Cool = 200; } }
            else if (St != "left")
            {
                G = Math.Min(1, G + dt / .8);
                if (St == "go" ? Lost(dt) : Gone || F.State != "idle" || land.Obj[C] != 0 || land.Bld[C] != 0) End();
                else
                {
                    bool near = NearCam(C) && CamDist() < 38;
                    if (St == "go" && Arr) { Next("to", 1); Sx = F.X; Sz = F.Z; }
                    if (St != "go") Work(F, dt, t, near);
                    if (St != "go" && St != "left" && St != "to" && St != "light") Fl = 1;
                    if (near && Fl > .3 && (crackle -= dt) <= 0)
                    {
                        crackle = .1 + Rand() * .25; double tone = 1800 + Rand() * 2400; Beep(tone, .015, .0025 * Fl, "square");
                        if (Rand() < .25) { tone = 140 + Rand() * 60; Beep(tone, .06, .004, "sine", 90); }
                    }
                }
            }
            if (St == "left" || St == "done") Fl = Math.Max(0, Fl - dt / 8);
            if (St != "off" && St != "go" && Fl > .4 && (puff -= dt) <= 0) { puff = .14 + Rand() * .08; Puff(); }
            Draw(dt, t);
        }

        void Work(Folk.Person f, double dt, double t, bool near)
        {
            U += dt; double e = Math.Min(1, U / Dur), k = e * e * (3 - 2 * e), bend = 0, fx = Side * FIRE; int part = Side > 0 ? 4 - Math.Min(4, Done) : Math.Min(4, Done); double px = (part - 2) * STEP;
            double[] stand = null, tip = null, face = Pt(fx, 0), pot = Pt(fx, -.2);
            void To(double[] p, double q) { f.X = Sx + (p[0] - Sx) * q; f.Z = Sz + (p[1] - Sz) * q; }
            void Go(string next, double dur) { Next(next, dur); Sx = f.X; Sz = f.Z; }
            switch (St)
            {
                case "to": To(pot, k); if (e >= 1) Next("light", 2); break;
                case "light": stand = pot; bend = .5; Fl = e; if (near && e > .3 && e - dt / 2 <= .3) Beep(900, .25, .006, "sawtooth", 300); if (e >= 1) Next("heat", 3); break;
                case "heat": stand = pot; bend = .12; tip = new[] { fx, 0, .14 + .012 * Math.Sin(t * 6) }; if (e >= 1) Next("dip", .8); break;
                case "dip": stand = pot; bend = .2; tip = new[] { fx + .012 * Math.Sin(U * 9), 0, .135 }; if (e >= 1) Go("walk", .5); break;
                case "walk": To(Pt(px, BEHIND), k); face = Pt(px, 0); if (e >= 1) Next("paint", 2.4); break;
                case "paint":
                    stand = Pt(px, BEHIND); face = Pt(px, 0); bend = .32; tip = new[] { px + .045 * Math.Sin(U * 3.1), WIDE[part] * .42 * Math.Sin(U * 7.5), UP + HIGH[part] + .006 }; if (Bottom != null) tip[2] = Skiffs.Belly(tip[0], tip[1]) + .006;
                    Tarred[part] = Math.Min(1, e * 1.05); if (near && (stroke -= dt) <= 0) { stroke = .42; double tone = 240 + Rand() * 80; Beep(tone, .16, .003, "triangle", 170); }
                    if (e < 1) break;
                    Tarred[part] = 1; if (!Said && near) { Said = true; Tell("tar1", "Житель смолит лодку на берегу"); }   // «Житель впервые смолил лодку на берегу»
                    if (++Done < 5) Go("back", .5); else Go("done", 2);
                    break;
                case "back": To(pot, k); if (e >= 1) Next("dip", .8); break;
                default: To(Pt(0, -.42), Math.Min(1, k * 1.6)); face = Pt(0, 0); bend = -.05; if (e >= 1) { End(); return; } break;   // done
            }
            if (stand != null) { f.X += (stand[0] - f.X) * Math.Min(1, dt * 8); f.Z += (stand[1] - f.Z) * Math.Min(1, dt * 8); }
            f.Rot = Math.Atan2(face[0] - f.X, face[1] - f.Z); f.RotX += ((Reduced ? bend * .6 : bend) - f.RotX) * Math.Min(1, dt * 6);
            if (St == "light" || St == "done") return;
            double sn = Math.Sin(f.Rot), cs = Math.Cos(f.Rot); var h = Ground(new[] { f.X, f.Z }); var hand = new[] { h[0] + sn * .09, h[1] + .22 - .04 * Math.Max(0, bend), h[2] + cs * .09 };
            double[] to; if (tip == null) to = new[] { hand[0] + sn * .1, hand[1] - .2, hand[2] + cs * .1 }; else { var w = Pt(tip[0], tip[1]); w = Wl(w[0], w[1]); to = new[] { w[0], Gy + tip[2], w[1] }; }
            double dx = to[0] - hand[0], dy = to[1] - hand[1], dz = to[2] - hand[2]; Brush.Put(M4.Look(hand, to), M4.S(1, 1, Math.Max(.3, Math.Sqrt(dx * dx + dy * dy + dz * dz) / .29)));
        }

        void Draw(double dt, double t)
        {
            double a = WindA(), wx = Math.Sin(a) * Wind * .12, wz = Math.Cos(a) * Wind * .12; bool live = false; foreach (var p in smoke) live |= p.A < p.L;
            if (live)
                foreach (var p in smoke)
                {
                    double s = 0; if (p.A < p.L) { p.A += dt; double e = p.A / p.L; p.Y += dt * .22; p.X += dt * wx; p.Z += dt * wz; s = (.45 + 1.6 * e) * Math.Min(Math.Min(1, (1 - e) * 2.5), p.A * 6); }
                    s = Math.Max(s, .0001); Fumes.Put(M4.T(p.X, p.Y, p.Z), M4.S(s, s, s));
                }
            if (St == "off") return;
            double g = Math.Max(.01, G), mean = 0; var q = Wl(X, Z); var at = M4.Mul(M4.T(q[0], Gy, q[1]), M4.RY(Ry), M4.S(g, g, g));
            if (Bottom != null) { for (int k = 0; k < Bottom.Length; k++) Bottom[k].In(Lerp(WOOD, TAR, Tarred[k] * .94)).Add(at); Rim.Add(at); }
            else for (int k = 0; k < 6; k++)
            {
                bool keel = k == 5; double[] box = keel ? M4.S(.64, .014, .026) : M4.S(.137, HIGH[k], WIDE[k]); if (!keel) mean += Tarred[k];
                Hull.In(Lerp(WOOD, TAR, (keel ? mean / 5 : Tarred[k]) * .94)).Put(at, M4.T(keel ? 0 : (k - 2) * STEP, keel ? UP + .095 + .007 : UP + HIGH[k] / 2, 0), box);
            }
            if (Bottom == null) for (int end = -1; end <= 1; end += 2) Hull.In(Lerp(WOOD, TAR, Tarred[end < 0 ? 0 : 4] * .94)).Put(at, M4.T(end * .3, UP + .032, 0), M4.RY(Math.PI / 4), M4.S(.085, .064, .085));
            Trestles.Add(at);
            var w = Ground(Pt(Side * FIRE, 0)); Fire.Put(M4.T(w[0], w[1], w[2]), M4.RY(Ry), M4.S(g, g, g)); if (Fl <= .02) return;
            for (int n = 0; n < 2; n++)
            {
                double s = Fl * g * (n > 0 ? .6 : 1), up = Reduced ? 1 : 1 + .25 * Math.Sin(t * (17 + n * 6) + n * 2) + .12 * Math.Sin(t * 31);
                Flame.Put(M4.T(w[0] + (n > 0 ? .02 : 0), w[1] + .025, w[2]), M4.RY(t * (n > 0 ? -2 : 3)), M4.S(s, s * up, s));
            }
        }
    }
}
