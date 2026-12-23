// The balloon seller (step U612), the prototype's updateBln218 (BLN, blnStart, kidBln, blnGive, blnPose, blnFly): in the summer by day (eve under .5),
// not in rain or a storm over .2, the view within 44. A lawn cell within 7 of the view and on screen, not within 3.2 of a hall, level, with children
// within 10; the nearest free resident comes with seven balloons over his hand and faces the view. Every 1.3 s one of the children at home within 10
// may be called, three at a time; the seller turns to it and bends, the balloon flies to its hand, the child hops and goes on with it for 50..80 s;
// three in ten slip away and float up into the sky. He leaves when all are given or after 75 s, with what is left. The first time near the view goes
// in the chronicle, with a message, and so does the first balloon that is lost. The sounds are not ported (their random is drawn). Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class BalloonSeller : ResidentScene
    {
        public static readonly string[] STATES = { "off", "go", "sell", "leave" };
        public const int MANY = 7, MAX = 20;           // how many he brings; how many are drawn
        static readonly int[] COL = { 0xe8403a, 0xf4c430, 0x3d7fe0, 0x4cbf5a, 0xf08a2c, 0xee6fae, 0x9a5ad8 };   // BLN_C
        static readonly double[] ROUND = { .8, -.8, 1.45, -1.45, 2.2, -2.2 };
        protected override string Hook => "bln218";
        // a child's balloon (h.bln): its colour, how far it is on the way to the hand, how long it is kept, when it slips away (-1: it does not)
        public sealed class Balloon { public int Col; public double Tr, Life, Slip, Sx, Sy, Sz, Hx, Hy, Hz, Ph, X, Y, Z; public bool Go; }
        public sealed class Stray { public int Col; public double X, Y, Z, Age, Ph, Y0; }
        public readonly List<Stray> Fly = new List<Stray>();   // BLN.fly: those floating away, four at most
        public double Face, Kt, Served, Leaving;       // BLN.face, kt, svT, lt
        public int Left, Given, Carried;               // BLN.left, given; how many the children have
        public Kids.Kid To;                            // BLN.sv: who gets one now
        readonly Kids kids; public readonly Part Ball, Line;

        public BalloonSeller(LandShape land, Lands lands, Construction sites, Folk folk, Kids kids, int seed = 218) : base(land, lands, sites, folk, seed)
        {
            this.kids = kids; Cool = 60; Ball = NewTinted("rs_bln_ball", MAX, false); Line = NewPart("rs_bln_line", MAX, false, 0xf2f2ea);
        }

        public bool Ok() => EveNow < .5 && !(Wet > .2) && CamDist() < 44;   // blnOk

        double[] Hand()   // blnHand: his right hand, where the last frame has drawn him
        {
            Folk.Drawn(F, out double x, out double y, out double z); double s = Math.Sin(F.Rot), c = Math.Cos(F.Rot); return new[] { x + s * .06 + c * .1, y + .32, z + c * .06 - s * .1 };
        }
        double[] Drift(double t, double ph) { double s = .03 + Wind * .05, a = WindA(); return new[] { Math.Sin(a) * s + Math.Sin(t * 1.5 + ph) * .012, Math.Cos(a) * s + Math.Cos(t * 1.2 + ph * 1.7) * .012 }; }
        double[] Slot(double[] h, int k, double t)   // blnSlot: the k-th of the bunch
        {
            var d = Drift(t, k * 1.3); if (k == 0) return new[] { h[0] + d[0] * 1.3, h[1] + .53, h[2] + d[1] * 1.3 };
            double a = k * 1.047 + .4; return new[] { h[0] + Math.Sin(a) * .085 + d[0], h[1] + .44 + k % 2 * .035, h[2] + Math.Cos(a) * .085 + d[1] };
        }

        sealed class Site { public int C; public double K; }
        public bool Start(bool any)   // blnStart
        {
            if (St != "off" || !any && !Ok()) return false;
            var K0 = kids.List.FindAll(h => h.B != null && h.Ok && h.Grow > .9); if (K0.Count == 0) return false;
            var u = ToCam(); double px = CamPX(), pz = CamPZ(), tx = CamX(), tz = CamZ(); int ci = (int)Math.Floor(tx), cj = (int)Math.Floor(tz); var L = new List<Site>();
            var halls = sites.List.FindAll(b => (b.T == "hall" || b.T == "nhall") && b.Done);
            for (int j = cj - 7; j <= cj + 7; j++)
                for (int i = ci - 7; i <= ci + 7; i++)
                {
                    if (!land.Inb(i, j)) continue; int c = land.Idx(i, j); if (!PlCell(c)) continue; double cx = i + .5, cz = j + .5, y0 = land.StandY(cx, cz);
                    if (halls.Exists(h => { int g = Construction.Big(h.T) ? 2 : 1; return Hyp(cx - h.I - g, cz - h.J - g) < 3.2; })) continue;
                    if (!any && !OnView(cx, y0 + .45, cz, .75, .7)) continue;
                    int near = K0.FindAll(h => Hyp(h.X - cx, h.Z - cz) < 10).Count, bad = 0; if (near == 0) continue;
                    for (int q = 0; q < 8; q++) { double a = q * Math.PI / 4; if (Math.Abs(land.StandY(cx + Math.Sin(a) * .42, cz + Math.Cos(a) * .42) - y0) > .03) bad++; }
                    if (bad > 2) continue;
                    double k = Hyp(cx - px, cz - pz) * .3 + Hyp(cx - tx, cz - tz) * .6 + (Seen(c, u[0], u[1]) ? 0 : 6) + Crowd(cx, cz, 1.2) * 1.5 + bad * 2 - Math.Min(3, near * .6);
                    for (int dj = -1; dj <= 1; dj++) for (int di = -1; di <= 1; di++) if (land.Inb(i + di, j + dj) && land.Obj[land.Idx(i + di, j + dj)] == Flora.T_TREE) k += 2;
                    k = Toward(cx, cz, u, k); if (!sites.List.Exists(b => b.T == "house" && b.Done && Hyp(b.I + 1 - cx, b.J + 1 - cz) < 5)) k += 3;
                    L.Add(new Site { C = c, K = k });
                }
            Sort(L, (a, b) => a.K - b.K); SeenFirst(L, 5, s => s.C);
            for (int s = 0; s < Math.Min(5, L.Count); s++)
            {
                int c = L[s].C; double cx = c % land.W + .5, cz = c / land.W + .5; var f = Nearest(cx, cz); if (f == null) { if (folk.Zones) continue; return false; }
                var way = WayTo(f, c); if (way == null) continue;
                X = cx; Z = cz; Face = Math.Atan2(u[0], u[1]); Left = MANY; Given = 0; Kt = 1; To = null; Served = 0; Leaving = 0; Call(f, way, c); return true;
            }
            return false;
        }

        void Give(Kids.Kid h, double u, double t)   // blnGive
        {
            var H = Hand(); var s = Slot(H, Left - 1, t); h.BlnG = true; h.BlnU = u; h.Pt = Math.Min(h.Pt, 3.2 + Rand());
            double life = 50 + Rand() * 30, slip = Rand() < .3 ? 6 + Rand() * 14 : -1;
            h.Bln = new Balloon { Col = COL[Left - 1], Life = life, Slip = slip, Sx = s[0], Sy = s[1], Sz = s[2], Hx = H[0], Hy = H[1], Hz = H[2], Ph = Rand() * 6, X = s[0], Y = s[1], Z = s[2] };
            Left--; Given++; To = h; Served = 0; if (NearCam(C) && CamDist() < 36) Beep(1150 + Rand() * 200, .06, .006, "sine", 1500);
            if (!Said && NearCam(C)) { Said = true; Tell("bln1", "Пришёл продавец шариков, дети бегут за шариками"); }   // «К домам впервые пришёл продавец воздушных шариков»
        }

        // whether a child may stay by him, and blnPose: it waits facing him, gets its balloon after 1.2 s, turns to the view and hops
        public bool Stays(Kids.Kid h) => (St == "sell" || h.BlnG) && h.Play == C;
        public void Pose(Kids.Kid h, double t, double cx, double cz, out double hop)
        {
            double a = Face + ROUND[h.Slot % 6], u = t - h.T0, inw = a + Math.PI; h.X = cx + Math.Sin(a) * .4; h.Z = cz + Math.Cos(a) * .4; h.Tilt = 0; hop = 0;
            if (!h.BlnG)
            {
                h.Rot = inw; if (u < 12) h.Pt = Math.Max(h.Pt, 2.5);
                if (u > 1.2 && To == null && Left > 0 && St == "sell" && !Gone && Arr) Give(h, u, t);
                return;
            }
            double e = u - h.BlnU; if (e < .9) { h.Rot = inw; return; }
            h.Rot = inw + Wrap(Math.Atan2(CamPX() - h.X, CamPZ() - h.Z) - inw) * .7 * Math.Min(1, (e - .9) / .6);
            hop = e < 2.6 ? Math.Abs(Math.Sin((e - .9) * 7)) * .05 * (Reduced ? .4 : 1) : 0;
        }

        void Leave()   // blnLeave
        {
            Free(.6, 1); bool there = !Gone; St = there && Left > 0 ? "leave" : "off"; Leaving = 0; To = null; Cool = 300 + Rand() * 120; if (St == "off") F = null;
        }

        public override void Update(double dt, double t)
        {
            Hide(); if (St == "off" && (Cool -= dt) <= 0) { Cool = 25; if (Ok() && Start(false)) Cool = 300; }
            double[] drawn = null; if (!Gone) { Folk.Drawn(F, out double x, out double y, out double z); drawn = new[] { x, y, z }; }   // as the last frame drew him
            if (St == "go") { if (Lost(dt)) { Left = 0; Leave(); } else if (Arr) { St = "sell"; W = 0; } }
            else if (St == "sell") { if (Gone || F.State != "idle") Leave(); else Sell(dt); }
            else if (St == "leave" && ((Leaving += dt) > 9 || Gone)) { St = "off"; F = null; }
            if (St != "off" && Left > 0 && drawn != null)   // the bunch
            {
                double sc = St == "leave" ? Math.Max(0, Math.Min(1, (9 - Leaving) / 1.5)) : 1, s = Math.Sin(F.Rot), c = Math.Cos(F.Rot); var h = new[] { drawn[0] + s * .06 + c * .1, drawn[1] + .32, drawn[2] + c * .06 - s * .1 };
                if (sc > .01) for (int k = 0; k < Left; k++) { var p = Slot(h, k, t); Blob(p[0], p[1], p[2], COL[k], sc); Thread(h, new[] { p[0], p[1] - .06 * sc, p[2] }); }
            }
            Carried = 0; foreach (var h in kids.List) if (h.Bln != null) Carry(h, dt, t);
            for (int q = Fly.Count - 1; q >= 0; q--) Float(q, dt, t);
        }

        void Sell(double dt)
        {
            var f = F; f.Wait = 99; W += dt; f.X += (X - f.X) * Math.Min(1, dt * 6); f.Z += (Z - f.Z) * Math.Min(1, dt * 6);
            if (To != null) { Served += dt; if (Served > 1 || !kids.List.Contains(To)) To = null; }
            f.Rot += Wrap((To != null ? Math.Atan2(To.X - f.X, To.Z - f.Z) : Face) - f.Rot) * Math.Min(1, dt * 6);
            f.RotX += ((To != null && Served < .7 ? .16 * (Reduced ? .4 : 1) : 0) - f.RotX) * Math.Min(1, dt * 8);
            if ((Kt -= dt) <= 0)
            {
                Kt = 1.3; int waiting = kids.List.FindAll(h => h.Pk == Kids.PK_BALLOON && h.Play == C && !h.BlnG && (h.St == "play" || h.St == "walk" && h.Next == "play")).Count;
                if (waiting < Left && waiting < 3)
                {
                    var L = kids.List.FindAll(h => h.B != null && h.Ok && h.St == "home" && h.Grow > .9 && h.Bln == null && Hyp(h.X - X, h.Z - Z) < 10);
                    if (L.Count > 0 && Rand() < .7) kids.Balloon(L[(int)Math.Floor(Rand() * L.Count)]);
                }
            }
            if (Left <= 0 && To == null || W > 75 || !Ok() && W > 3) Leave();
        }

        void Blob(double x, double y, double z, int col, double sc) { if (Ball.N < MAX) Ball.Add(M4.Xyz(x, y, z, 0, 0, 0, sc), Evening.Lin(col)); }
        void Thread(double[] a, double[] b) { double l = Math.Sqrt((b[0] - a[0]) * (b[0] - a[0]) + (b[1] - a[1]) * (b[1] - a[1]) + (b[2] - a[2]) * (b[2] - a[2])); if (Line.N < MAX && l >= .01) Line.Add(M4.Mul(M4.Look(a, b), M4.S(1, 1, l))); }

        // a child's balloon: on its way to the hand, over the hand, or slipping away
        void Carry(Kids.Kid h, double dt, double t)
        {
            var b = h.Bln; if (h.St == "in" && h.Grow < .05) { h.Bln = null; return; }
            Carried++; double g = Math.Max(.01, h.Grow), wx = h.X, wz = h.Z; if (h.St == "play" && h.Play >= 0) { wx = h.Play % land.W + .5; wz = h.Play / land.W + .5; }
            double fx = Math.Sin(h.Rot), fz = Math.Cos(h.Rot), hx = h.X + TerraMath.Wdx(wx, wz) + fx * .04 + fz * .05, hz = h.Z + TerraMath.Wdz(wx, wz) + fz * .04 - fx * .05, hy = h.Y + .17 * g; var d = Drift(t, b.Ph);
            double x = hx + d[0], y = hy + .36 * g, z = hz + d[1], ax = hx, ay = hy, az = hz;
            if (b.Tr < 1)
            {
                b.Tr = Math.Min(1, b.Tr + dt / .7); double e = SStep(0, 1, b.Tr); x = b.Sx + (x - b.Sx) * e; y = b.Sy + (y - b.Sy) * e + Math.Sin(Math.PI * e) * .06; z = b.Sz + (z - b.Sz) * e;
                ax = b.Hx + (hx - b.Hx) * e; ay = b.Hy + (hy - b.Hy) * e; az = b.Hz + (hz - b.Hz) * e;
            }
            else { b.Life -= dt; if (b.Slip > 0 && (b.Slip -= dt) <= 0) b.Go = true; }
            b.X = x; b.Y = y; b.Z = z;
            if (b.Tr >= 1 && (b.Go || b.Life <= 0))
            {
                if ((b.Go || NearCam(CellAt(h.X, h.Z)) && h.St != "in") && Fly.Count < 4)   // blnFly
                {
                    Fly.Add(new Stray { X = x, Y = y, Z = z, Col = b.Col, Ph = b.Ph, Y0 = y }); if (NearCam(CellAt(x, z)) && CamDist() < 36 && !Reduced) Beep(620, .5, .008, "sine", 1250);
                    if (NearCam(CellAt(x, z))) Tell("bln2", "Шарик вырвался и улетел в небо");   // «У ребёнка впервые улетел воздушный шарик»
                }
                h.Bln = null; Carried--; return;
            }
            Blob(x, y, z, b.Col, g); Thread(new[] { ax, ay, az }, new[] { x, y - .06 * g, z });
        }

        void Float(int q, double dt, double t)   // up and away with the wind, the string trailing
        {
            var o = Fly[q]; o.Age += dt; double a = WindA(), vx = Math.Sin(a) * (.06 + Wind * .18), vz = Math.Cos(a) * (.06 + Wind * .18), vy = .22 + .12 * Math.Min(1, o.Age / 2);
            o.X += (vx + Math.Sin(t * 1.1 + o.Ph) * .04) * dt; o.Z += (vz + Math.Cos(t * .9 + o.Ph) * .04) * dt; o.Y += vy * dt; if (o.Age > 40 || o.Y - o.Y0 > 11) { Fly.RemoveAt(q); return; }
            double sc = Math.Min(1, (40 - o.Age) / 3), sw = Math.Sin(t * 2.3 + o.Ph) * .03, l = .3 * sc, n = Math.Sqrt(vx * vx + vy * vy + vz * vz); Blob(o.X, o.Y, o.Z, o.Col, sc);
            Thread(new[] { o.X, o.Y - .06 * sc, o.Z }, new[] { o.X - vx / n * l * .6 + sw, o.Y - .06 * sc - l * .8, o.Z - vz / n * l * .6 });
        }
    }
}
