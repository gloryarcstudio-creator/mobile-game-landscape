// Whetting the scythe (step U556), the prototype's updateScythe278 (SCY, scyStart, scyOk): in the summer, by day (eve under .65), not in
// rain or a storm over .2, the camera within 44, a free resident comes to an open cell within 12 of the view and on screen. The frame
// faces F, the way to the camera turned a radian either way, local x R = (Fz, −Fx); points x −.35…+.35, z −.25…+.9 must be open level
// grass (within .05). Scored by distance to the view (×.6) and the camera (×.3), +6 when something tall stands before it, +2.5 a resident
// within 1.6, +2 a child within 2, +8 a building, +4 an object on the line toward the camera (none right before it); the best five are
// tried. States: go → set .6 s (the scythe appears) → whet 5.6 s (eight strokes of .7 s, the faces in turn) → test 1.2 s (leans to the
// edge, nods) → ready .5 s → mow 3.6 s (three swings right to left, a step each, cut grass flies) → shoulder .7 s → home (the resident is
// free, the scythe rides on the shoulder for up to 10 s, then shrinks). The first time near the view goes in the chronicle, with a
// message. The sounds are not ported. Looks only, nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Scythe : ResidentScene
    {
        public const int NB = 24;                      // scyBit
        public static readonly string[] STATES = { "off", "go", "set", "whet", "test", "ready", "mow", "shoulder", "home" };
        protected override string Hook => "scythe278";
        public double Fx, Fz = 1, Rx = 1, Rz, Age, G = 1, Sg;
        public int Bs = 1, Zh = -1, Sw = -1;
        public readonly Part Blade, Stone, Bits;
        sealed class Bit { public double X, Y, Z, Gy, Vx, Vy, Vz, T, R; }
        readonly List<Bit> bits = new List<Bit>();

        public Scythe(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 278) : base(land, lands, sites, folk, seed)
        {
            Cool = 160; Blade = NewPart("rs_scy", 1, true); Stone = NewPart("rs_scy_stone", 1, false); Bits = NewPart("rs_scy_bit", NB, false);
        }

        public bool Ok() => EveNow < .65 && !(Wet > .2) && CamDist() < 44;   // scyOk

        sealed class Site { public int C; public double K, Fx, Fz, Rx, Rz; }

        public bool Start(bool any)
        {
            if (St != "off" || !any && !Ok()) return false;
            var u = ToCam(); double px = CamPX(), pz = CamPZ(), tx = CamX(), tz = CamZ(); int R = any ? 18 : 12; var L = new List<Site>();
            for (int j = (int)Math.Floor(tz) - R; j <= tz + R; j++)
                for (int i = (int)Math.Floor(tx) - R; i <= tx + R; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j); if (!PlCell(c)) continue;
                    double cx = i + .5, cz = j + .5, d = Hyp(cx - tx, cz - tz); if (d > R) continue;
                    double y0 = land.StandY(cx, cz); if (!any && !OnView(cx, y0, cz, .8, .8)) continue;
                    for (int sg = 1; sg >= -1; sg -= 2)
                    {
                        double ca = Math.Cos(sg), sa = Math.Sin(sg), fx = u[0] * ca - u[1] * sa, fz = u[0] * sa + u[1] * ca, rx = fz, rz = -fx; bool good = true;
                        foreach (double lx in LX) foreach (double lz in LZ) if (good && !Open(cx + rx * lx + fx * lz, cz + rz * lx + fz * lz, y0)) good = false;
                        if (!good) continue;
                        double k = d * .6 + Hyp(cx - px, cz - pz) * .3 + (Seen(c, u[0], u[1]) ? 0 : 6) + Crowd(cx, cz, 1.6) * 2.5 + (KidsNear != null ? KidsNear(cx, cz, 2) : 0) * 2;
                        bool blk = false;
                        for (double st = .7; st <= 3.2; st += .5)
                        {
                            int q = CellAt(cx + u[0] * st, cz + u[1] * st);
                            if (land.Bld[q] != 0 && st < 2.8 || land.Obj[q] == Flora.T_TREE && st < 1.8) blk = true; else if (land.Bld[q] != 0) k += 8; else if (land.Obj[q] != 0) k += 4;
                        }
                        if (!blk) L.Add(new Site { C = c, K = k, Fx = fx, Fz = fz, Rx = rx, Rz = rz });
                    }
                }
            Sort(L, (a, b) => a.K - b.K);
            for (int s = 0; s < Math.Min(5, L.Count); s++)
            {
                var S = L[s]; double cx = S.C % land.W + .5, cz = S.C / land.W + .5;
                var f = Nearest(cx, cz); if (f == null) return false;
                var way = WayTo(f, S.C); if (way == null) continue;
                X = cx; Z = cz; Gy = land.StandY(cx, cz); Fx = S.Fx; Fz = S.Fz; Rx = S.Rx; Rz = S.Rz; Bs = S.Rx * u[0] + S.Rz * u[1] < 0 ? -1 : 1;
                Age = 0; G = 1; Sg = 0; Zh = -1; Sw = -1; bits.Clear();
                Call(f, way, S.C); return true;
            }
            return false;
        }
        static readonly double[] LX = { -.35, 0, .35 }, LZ = { -.25, 0, .3, .6, .9 };
        bool Open(double x, double z, double y0)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z); if (!land.Inb(i, j)) return false;
            return PlCell(land.Idx(i, j)) && Math.Abs(land.StandY(x, z) - y0) <= .05;
        }

        void End() { if (St != "home") Free(.4, .5); F = null; St = "off"; Cool = 340 + Rand() * 140; Blade.N = Stone.N = 0; }

        public override void Update(double dt, double t)
        {
            for (int q = bits.Count - 1; q >= 0; q--)
            {
                var p = bits[q]; p.T += dt; p.Vy += -3.2 * dt; p.X += p.Vx * dt; p.Z += p.Vz * dt; p.Y += p.Vy * dt;
                if (p.T > .9 || p.Y < p.Gy) bits.RemoveAt(q);
            }
            Bits.N = 0; foreach (var p in bits) Bits.Add(M4.Xyz(p.X, p.Y, p.Z, p.T * 9 + p.R, p.R, p.T * 7));
            if (St == "off") { if ((Cool -= dt) <= 0) { Cool = 25; if (Ok() && Start(false)) Cool = 300; } return; }
            var f = F; double m = Reduced ? .4 : 1;
            if (St == "home")
            {
                Age += dt; if (Gone || f.Rest || f.JobKind != null || f.CarryR != null || f.Load || f.State == "work" || Age > 10) G -= dt * 2;
                if (G <= 0) { End(); return; }
            }
            else if (St == "go") { if (Lost(dt)) { End(); return; } if (Arr) { W = 0; Sx = f.X; Sz = f.Z; Next("set", .6); } }
            else if (Gone || f.State != "idle" || lands.Hidden(C) || land.Bld[C] != 0 || land.Obj[C] != 0) { End(); return; }
            else f.Wait = 99;
            U += dt;
            double e = Math.Min(1, U / Dur), faceF = Math.Atan2(Fx, Fz), tilt = 0, phi = 0, lift = 0; var u = ToCam(); double faceW = Math.Atan2(u[0] + Fx * .7, u[1] + Fz * .7);
            string st = St, mode = "whet"; double? face = null; double[] stone = null;
            if (st == "set") { double k = SStep(0, 1, e); f.X = Sx + (X - Sx) * k; f.Z = Sz + (Z - Sz) * k; face = faceW; Sg = k; if (e >= 1) Next("whet", 5.6); }
            else if (st == "whet")
            {
                f.X = X; f.Z = Z; face = faceW; Sg = 1; double v = U / .7, w = v - Math.Floor(v), s = SStep(.1, .8, w); int ks = Math.Min(7, (int)Math.Floor(v)), side = ks % 2 != 0 ? -1 : 1; tilt = .06 * m;
                stone = new[] { -.02 - .25 * s, .005 + side * .014 + side * .004 * Math.Sin(Math.PI * Math.Min(1, w * 1.2)), .01 + .04 * s * s };
                if (ks != Zh && w > .1) Zh = ks;
                if (e >= 1) Next("test", 1.2);
            }
            else if (st == "test")
            {
                face = faceW; tilt = (.16 * SStep(0, .3, e) * (1 - SStep(.55, .7, e)) + (e > .7 ? Math.Max(0, Math.Sin((e - .7) / .3 * Math.PI * 2)) * .15 : 0)) * m;
                if (!Said && e > .75 && NearCam(C)) { Said = true; Tell("scy1", "Житель правит косу: вжик-вжик"); }   // «Житель впервые правил косу бруском»
                if (e >= 1) Next("ready", .5);
            }
            else if (st == "ready") { face = faceF; mode = "mow"; phi = .85 * SStep(0, 1, e); lift = .06 * (1 - e); if (e >= 1) { Next("mow", 3.6); Sx = f.X; Sz = f.Z; Sw = -1; } }
            else if (st == "mow")
            {
                face = faceF; mode = "mow"; double v = U / 1.2; int ks = Math.Min(2, (int)Math.Floor(v)); double w = Math.Min(1, v - ks), sw = SStep(0, .55, w), back = SStep(.62, 1, w);
                phi = .85 - 1.75 * sw + 1.75 * back; lift = back > 0 && back < 1 ? .05 * Math.Sin(Math.PI * back) : 0; tilt = .12 * Math.Sin(Math.PI * sw) * m;
                double stp = .08 * (ks + SStep(.6, 1, w)); f.X = Sx + Fx * stp; f.Z = Sz + Fz * stp;
                if (ks != Sw && w > .15) Sw = ks;
                if (!Reduced && w > .2 && w < .5 && Rand() < dt * 40 && bits.Count < NB)
                {
                    double a = faceF + phi, sa = Math.Sin(a), ca = Math.Cos(a), bx = f.X + sa * .3 - ca * .15, bz = f.Z + ca * .3 + sa * .15, gy = land.StandY(bx, bz);
                    var p = new Bit { X = bx + TerraMath.Wdx(bx, bz), Y = gy + .02, Z = bz + TerraMath.Wdz(bx, bz), Gy = gy - .01 };
                    p.Vx = -ca * (.4 + Rand() * .4) + (Rand() - .5) * .3; p.Vz = sa * (.4 + Rand() * .4) + (Rand() - .5) * .3; p.Vy = .5 + Rand() * .5; p.R = Rand() * 6; bits.Add(p);
                }
                if (e >= 1) Next("shoulder", .7);
            }
            else if (st == "shoulder") { face = faceF; mode = e < .5 ? "mow" : "carry"; lift = .1 * SStep(0, .5, e); if (e >= 1) { Free(.4, .5); St = "home"; Age = 0; G = 1; } }
            if (st == "home") mode = "carry";
            if (f != null && st != "go" && st != "home") Lean(f, face, tilt, dt);
            Blade.N = Stone.N = 0; if (f == null || st == "go") return;
            double g = (st == "home" ? Math.Max(0, G) : 1) * SStep(0, 1, Sg), x, y, z;
            if (st == "home") Folk.Drawn(f, out x, out y, out z); else { x = f.X + TerraMath.Wdx(f.X, f.Z); y = land.StandY(f.X, f.Z) + f.SitY; z = f.Z + TerraMath.Wdz(f.X, f.Z); }
            var A = M4.Mul(M4.T(x, y, z), M4.RY(f.Rot));
            if (mode == "whet") A = M4.Mul(A, M4.T(Bs * .12, .62, .15), M4.RY(Bs > 0 ? 0 : Math.PI), M4.RZ(Math.PI));
            else if (mode == "mow") A = M4.Mul(A, M4.RY(phi), M4.T(.06, .015 + lift, .32), M4.RX(-1.15));
            else A = M4.Mul(A, M4.T(Bs * .08, .5, -.3), M4.RX(1.9), M4.RY(Bs > 0 ? Math.PI : 0));
            double gs = Math.Max(.001, g); Blade.Add(g < .999 ? M4.Mul(A, M4.S(gs, gs, gs)) : A);
            if (stone != null && g > .5) Stone.Add(M4.Mul(A, M4.T(stone[0], stone[1], stone[2]), M4.RY(.35)));
        }
    }
}
