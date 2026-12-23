// The stable's cart (step U95), the prototype's version 70: crt, crtGates70, gateLead70, crtSteps70, crtPath70,
// crtPut70, crtFollow70, crtRoom70, crtPivot70, crtRec70, crtRev70, crtPlan70, crtBack70, the cart part of
// updateStable70 and info70('stable'). A horse pulls a two-wheeled cart: at home it stands by the barn, sideways; every
// 3 s, standing still, it looks for the nearest building site (a way of at most 60 cells without staircases, out
// through one of the stable's two gates) and drives there with logs and stone; it unloads for 9..14 s and drives back
// through a gate into the yard and up to the barn, where it turns sideways again. With no sites it now and then (every
// 50..90 s) takes hay to a market or a store. The axle trails one hitch length behind the horse; a sharp turn is made
// on the spot round the rig's middle, and where there is no room for that it backs up along its own track, or turns
// while faded out. Not in the late evening (eve > .72) nor in heavy rain. A cart that loses its way fades out and
// comes back home.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Cart
    {
        // a step of the cart's queue: a map cell (C, which must still be open ground), a point in the stable's own
        // coordinates (L: from its origin, unwarped) or a point on the map (X, Z; C2 the cell it lies in, which must stay open)
        public sealed class Step
        {
            public int C = -1, C2 = -1; public bool L, Turn; public double LX, LZ, X, Z;
        }

        public static readonly double[] PARK = { .55, 1.05 };                   // PARK70: where it stands at home
        public const double CL = .744;                                         // CL70: the hitch, from the horse to the axle
        public static readonly double[] PM = { PARK[0] + CL / 2, PARK[1] };     // PM70: the rig's middle at home
        public static readonly double[] WHEEL = { .25, .17 };                   // the wheels on the axle: kid68(crtWM, n, cb, [∓.25, .17, 0], spin)
        public const double HORSE = .62;                                       // the horse in the shafts, in front of the axle
        // PIV70: points of the rig round its middle (sideways, along): the horse's nose, its flanks, the cart's corners
        static readonly double[][] PIV = { new[] { 0, .8 }, new[] { .15, .55 }, new[] { -.15, .55 }, new[] { .27, -.72 }, new[] { -.27, -.72 }, new[] { .3, -.4 }, new[] { -.3, -.4 } };

        public bool NoPlan;   // for tests of the paddock horse alone: crtPlan70 = function(){} as in the prototype probes
        public string St = "home", Next = "", Kind = "";   // st: home, go, site, lost; next: site, home; kind: site, trip
        public double X, Z, Ax, Az, A = Math.PI / 2, Wa = Math.PI / 2, Ps, Mx, Mz, K = 1, Wait, W0, Spin, Think = 4, Idle = 25, Rvd, Hf;
        public readonly List<Step> Q = new List<Step>();
        public readonly List<double[]> Tr = new List<double[]>();   // the track since its last turn on the spot: horse, axle, heading
        public bool Pv, Hide, Turn, Rv, Ok, Mv, Load;
        public int Nrv, Gate = -1, Trips;
        public Building Tgt;
        readonly LandShape land; readonly Lands lands; readonly Construction sites; readonly Stable stable;

        public Cart(LandShape land, Lands lands, Construction sites, Stable stable) { this.land = land; this.lands = lands; this.sites = sites; this.stable = stable; }

        Folk Folk => sites.Folk;
        static double Hyp(double x, double z) => Math.Sqrt(x * x + z * z);
        static double Wrap(double a) { while (a > Math.PI) a -= 6.283; while (a < -Math.PI) a += 6.283; return a; }
        int CellAt(double x, double z) => land.Idx(Math.Max(0, Math.Min(land.W - 1, (int)Math.Floor(x))), Math.Max(0, Math.Min(land.H - 1, (int)Math.Floor(z))));
        static void Loc(double[] p, double lx, double lz, out double x, out double z) => TerraMath.Unwarp(p[0] + lx, p[2] + lz, out x, out z);
        bool Open(int c) => c >= 0 && c < land.N && Folk.Walkable(c) && land.Bld[c] == 0 && !lands.Hidden(c) && land.StairCell[c] == 0;
        double GateX(int c, Building s) => c % land.W + .5 - (s.I + 1);   // gateX70: the gate's x in the stable's frame

        // crtGates70: the gates it can drive through
        public List<int> Gates(Building s) => sites.Gate(s.I, s.J, "stable").FindAll(c => sites.GateOk(c, s));

        // gateLead70: where it drives through a gate (in the stable's frame): to the far edge of the gate cell when its way
        // goes on straight ahead (nb, the next or the previous cell of the route), else to its middle; leaving by the gate
        // next to the paddock it turns there on the spot, so that the cart does not drag over the paddock's corner post
        Step GateLead(int g, Building s, double[] p, bool outw, int nb)
        {
            int o = g + land.W;
            bool ok = nb == o && g / land.W + 1 < land.H && Folk.Walkable(o) && land.Bld[o] == 0 && !lands.Hidden(o) && land.StairCell[o] == 0 && Math.Abs(land.Lvl(o) - land.Lvl(g)) <= 1.01;
            double ex = g % land.W + .5, ez = g / land.W + .45, gx = GateX(g, s);
            bool wf = outw && gx < 1 && nb == g - 1 && Open(o) && Open(o - 1);
            Loc(p, gx, ok ? 2.95 : wf ? 2.58 : Math.Min(2.5, ez + TerraMath.Wdz(ex, ez) - p[2]), out double x, out double z);
            return new Step { X = x, Z = z, C2 = g, Turn = !ok && outw && gx < 1 };
        }

        // crtSteps70: route cells as queue steps; where the route turns at the cell off the paddock's outer front corner, the
        // horse goes out toward that cell's far corner (only toward open neighbours) instead of cutting it
        List<Step> Steps(List<int> a, int pr, Building s)
        {
            var r = new List<Step>();
            int corner = land.Idx(s.I - 2, s.J + 3);
            for (int k = 0; k < a.Count; k++)
            {
                int c = a[k], b = k > 0 ? a[k - 1] : pr;
                bool hasN = k + 1 < a.Count;
                if (c == corner && hasN && c - b != a[k + 1] - c)
                    r.Add(new Step { X = s.I - 1.5 - (Open(c - 1) && s.I - 3 >= 0 ? .3 : .05), Z = s.J + 3.5 + (Open(c + land.W) ? .3 : .05), C2 = c });
                else r.Add(new Step { C = c });
            }
            return r;
        }

        // crtPath70: bfsPath without staircases
        List<int> Path(int s, Func<int, bool> goal)
        {
            Folk.NoStair = true;
            try { return Folk.BfsPath(s, goal); }
            finally { Folk.NoStair = false; }
        }

        // crtPut70: the whole rig with its middle at (mx, mz), heading a
        void Put(double mx, double mz, double a)
        {
            double hx = Math.Sin(a) * CL / 2, hz = Math.Cos(a) * CL / 2;
            X = mx + hx; Z = mz + hz; Ax = mx - hx; Az = mz - hz; A = a;
        }

        // crtFollow70: the axle is drawn toward the horse and stays one hitch length behind it; returns how far it moved
        double Follow()
        {
            double dx = X - Ax, dz = Z - Az, d = Hyp(dx, dz);
            if (d < 1e-4) return 0;
            double nx = X - dx / d * CL, nz = Z - dz / d * CL, m = Hyp(nx - Ax, nz - Az);
            Ax = nx; Az = nz; A = Math.Atan2(dx, dz);
            return m;
        }

        static double DIn(double x, double z) => Math.Min(Math.Min(x - Math.Floor(x), Math.Ceiling(x) - x), Math.Min(z - Math.Floor(z), Math.Ceiling(z) - z));

        // what a point of the rig may not cross: a neighbour's building always; on the stable's own model its frame
        // decides (the barn behind, the paddock on the left), whatever the sim cell under the warp is
        bool Blk(double x, double z, double[] p, int own)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            if (!land.Inb(i, j)) return true;
            int c = land.Idx(i, j);
            if (!Folk.Walkable(c) || lands.Hidden(c) || land.StairCell[c] != 0) return true;
            if (land.Bld[c] != 0 && land.Bld[c] != own) return true;
            double lx = x + TerraMath.Wdx(x, z) - p[0], lz = z + TerraMath.Wdz(x, z) - p[2];
            if (Math.Abs(lx) < 1.95 && lz > -1.95 && lz < 1.9) return lz < -.4 || lx < -.05;
            if (land.Bld[c] == 0) return false;
            return lz < -.4 || lx < -.05 && lz < 1.95;
        }

        // crtRoom70: is there room to turn round toward T: the rig's points swept over the whole arc round its middle; a
        // point that already stands at the edge of a building's cell may stay there, but must not go deeper
        bool Room(double[] t, double[] p, int own)
        {
            double mx = (X + Ax) / 2, mz = (Z + Az) / 2, d0 = Wrap(Math.Atan2(t[0] - mx, t[1] - mz) - A), s0 = Math.Sin(A), c0 = Math.Cos(A);
            var c0s = new int[PIV.Length]; var d0s = new double[PIV.Length];
            for (int n = 0; n < PIV.Length; n++)
            {
                double u = PIV[n][0], v = PIV[n][1], x = mx + v * s0 + u * c0, z = mz + v * c0 - u * s0;
                c0s[n] = CellAt(x, z); d0s[n] = DIn(x, z);
            }
            int nA = Math.Max(2, (int)Math.Ceiling(Math.Abs(d0) / .2));
            bool room = true;
            for (int q = 0; q <= nA && room; q++)
            {
                double b = A + d0 * q / nA, sb = Math.Sin(b), cb = Math.Cos(b);
                for (int n = 0; n < PIV.Length; n++)
                {
                    double u = PIV[n][0], v = PIV[n][1], x = mx + v * sb + u * cb, z = mz + v * cb - u * sb;
                    int c = CellAt(x, z);
                    if (c == c0s[n] && land.Bld[c] != 0 && land.Bld[c] != own && DIn(x, z) <= d0s[n] + .02) continue;
                    if (Blk(x, z, p, own)) { room = false; break; }
                }
            }
            return room;
        }

        // crtPivot70: a sharp turn round the rig's middle; with no room it first backs up along its own track, and only when
        // that does not help it turns while faded out (at its own gate on the way home it goes straight into the yard)
        double Pivot(double[] t, double dt, double[] p, int own)
        {
            if (!Pv)
            {
                Mx = (X + Ax) / 2; Mz = (Z + Az) / 2; Hide = false;
                double d0 = Wrap(Math.Atan2(t[0] - Mx, t[1] - Mz) - A);
                if (!Room(t, p, own))
                {
                    if (Tr.Count > 1 && Nrv < 4 && Rvd < 6) { Rv = true; Nrv++; return 0; }
                    double lx = Mx + TerraMath.Wdx(Mx, Mz) - p[0], lz = Mz + TerraMath.Wdz(Mx, Mz) - p[2];
                    if (Next == "home" && lx > -.05 && lx < 2.2 && lz > -.4 && lz < 3.1) { Q.Clear(); St = "home"; Ok = true; Think = 6; return 0; }
                    Hide = true;
                }
                Pv = true; Ps = d0 < 0 ? -1 : 1; Tr.Clear();
            }
            if (Hide)
            {
                K = Math.Max(0, K - dt * 3);
                if (K <= 0) { Put(Mx, Mz, Math.Atan2(t[0] - Mx, t[1] - Mz)); Hide = false; Pv = false; }
                return 0;
            }
            double d = Wrap(Math.Atan2(t[0] - Mx, t[1] - Mz) - A);
            if ((d < 0 ? -1 : 1) != Ps && Math.Abs(d) > 1.2) d += Ps * 6.283;
            double st = (d < 0 ? -1 : 1) * Math.Min(Math.Abs(d), dt * 1.5);
            Put(Mx, Mz, A + st);
            if (Math.Abs(d) - Math.Abs(st) < .03) Pv = false;
            return Math.Abs(st) * CL / 2;
        }

        // crtRec70
        void Rec()
        {
            var l = Tr.Count > 0 ? Tr[Tr.Count - 1] : null;
            if (l == null || Hyp(X - l[0], Z - l[1]) >= .04) { Tr.Add(new[] { X, Z, Ax, Az, A }); if (Tr.Count > 240) Tr.RemoveAt(0); }
        }

        // crtT70: where a queue step lies
        double[] Target(Step s, double[] p)
        {
            if (s.C >= 0) return new[] { s.C % land.W + .5, s.C / land.W + .5 };
            if (s.L) { Loc(p, s.LX, s.LZ, out double x, out double z); return new[] { x, z }; }
            return new[] { s.X, s.Z };
        }

        bool Ahead(double[] t) => Math.Abs(Wrap(Math.Atan2(t[0] - X, t[1] - Z) - A)) <= 1.75;
        bool RevOk(double x, double z, int own) { int c = CellAt(x, z); return Folk.Walkable(c) && !lands.Hidden(c) && (land.Bld[c] == 0 || land.Bld[c] == own); }

        // crtRev70: backing up along its own track (at most 6 units a leg); the steps it has backed past are done, and it
        // stops once the next step lies ahead or there is room to turn round toward it
        double Rev(double dt, double[] p, int own)
        {
            double b = .55 * dt, m = 0;
            while (b > 1e-6 && Tr.Count > 0)
            {
                var P = Tr[Tr.Count - 1];
                double d = Hyp(P[0] - X, P[1] - Z);
                if (!RevOk(P[0], P[1], own) || !RevOk(P[2], P[3], own)) { Tr.Clear(); break; }
                if (d <= b) { X = P[0]; Z = P[1]; Ax = P[2]; Az = P[3]; A = P[4]; Tr.RemoveAt(Tr.Count - 1); b -= d; m += d; }
                else { double f = b / d; X += (P[0] - X) * f; Z += (P[1] - Z) * f; Ax += (P[2] - Ax) * f; Az += (P[3] - Az) * f; A += Wrap(P[4] - A) * f; m += b; b = 0; }
            }
            Rvd += m;
            while (Q.Count > 1)
            {
                var t = Target(Q[0], p);
                double dT = Hyp(t[0] - X, t[1] - Z);
                if (dT < .4 || dT < .5 && !Ahead(t)) Q.RemoveAt(0); else break;
            }
            var s = Q.Count > 0 ? Q[0] : null;
            if (s == null || Tr.Count == 0 || Rvd >= 6) { Rv = false; return m; }
            var T = Target(s, p);
            if (Ahead(T) && (Q.Count < 2 || Ahead(Target(Q[1], p))) || Room(T, p, own)) Rv = false;
            return m;
        }

        // crtPlan70: it sets off to the nearest building site, or now and then with hay to a market or a store
        void Plan(Building s, double[] p)
        {
            if ((stable.Eve != null ? stable.Eve() : 0) > .72 || (stable.Rain != null && stable.Rain())) return;
            var gs = Gates(s);
            if (gs.Count == 0) return;
            var to = sites.List.FindAll(b => !b.Done && !b.Ruin && b != s && !lands.Hidden(land.Idx(b.I, b.J)));
            string kind = "site";
            if (to.Count == 0)
            {
                if ((Idle -= 3) > 0) return;
                Idle = 50 + stable.Rnd() * 40;
                var m = sites.List.FindAll(b => b.Done && !b.Ruin && (b.T == "market" || b.T == "store") && !lands.Hidden(land.Idx(b.I, b.J)));
                if (m.Count == 0) return;
                to = new List<Building> { m[(int)Math.Floor(stable.Rnd() * m.Count)] }; kind = "trip";
            }
            List<int> best = null; int gate = -1;
            foreach (int g in gs)
            {
                var q = Path(g, c => to.Exists(b => sites.InRing(c, b)));
                if (q != null && q.Count <= 60 && (best == null || q.Count < best.Count)) { best = q; gate = g; }
            }
            if (best == null) return;
            int end = best.Count > 0 ? best[best.Count - 1] : gate;
            Tgt = to.Find(b => sites.InRing(end, b)) ?? to[0]; Kind = kind; Gate = gate; Load = true;
            Q.Clear();
            Q.Add(new Step { L = true, LX = GateX(gate, s), LZ = 2.05 });
            Q.Add(GateLead(gate, s, p, true, best.Count > 0 ? best[0] : -1));
            Q.AddRange(Steps(best, gate, s));
            if (best.Count > 0)
            {
                int pr = best.Count > 1 ? best[best.Count - 2] : gate, w = land.W;
                Q[Q.Count - 1] = new Step { X = end % w + .5 - .25 * (end % w - pr % w), Z = end / w + .5 - .25 * (end / w - pr / w), C2 = end };
            }
            Turn = false; Rv = false; Tr.Clear(); Nrv = 0; Rvd = 0; St = "go"; Next = "site";
        }

        // crtBack70: back to the stable through a gate, straight into the yard and up to the barn; the track of the way out
        // is kept, so that from the site it may back up along it
        void Back(Building s, double[] p)
        {
            var gs = Gates(s);
            int cc = CellAt(X, Z);
            Load = false;
            var q = gs.Count > 0 ? (gs.Contains(cc) ? new List<int>() : Path(cc, c => gs.Contains(c))) : null;
            if (q == null || q.Count > 80) { St = "lost"; return; }
            int gate = q.Count > 0 ? q[q.Count - 1] : cc;
            double ex = GateX(gate, s);
            Q.Clear();
            if (q.Count != 1)
            {
                var st = Steps(q, cc, s);
                for (int k = 0; k < st.Count; k++) Q.Add(q[k] == gate ? GateLead(gate, s, p, false, q[q.Count - 2]) : st[k]);
            }
            Q.Add(new Step { L = true, LX = ex, LZ = 1.75 });
            Q.Add(new Step { L = true, LX = PM[0], LZ = 1.45 });
            Q.Add(new Step { L = true, LX = PM[0], LZ = PM[1] - CL / 2 });
            Turn = false; Rv = false; Nrv = 0; Rvd = 0; St = "go"; Next = "home";
        }

        // step70 for the cart: one step of the horse along the queue; the distance moved, or -1 when the way is blocked
        double Walk(double[] p, double sp, double dt, int own)
        {
            int cc = CellAt(X, Z);
            if (land.Bld[cc] != 0 && land.Bld[cc] != own) return -1;
            if (Q.Count == 0) return 0;
            var s = Q[0];
            double tx, tz;
            if (s.C >= 0)
            {
                int c = s.C;
                if (!Folk.Walkable(c) || land.Bld[c] != 0 || lands.Hidden(c)) return -1;
                tx = c % land.W + .5; tz = c / land.W + .5;
                if (land.Path[c] != 0) sp *= 1.25;
            }
            else if (s.L) Loc(p, s.LX, s.LZ, out tx, out tz);
            else
            {
                int c = s.C2;
                if (c >= 0 && (!Folk.Walkable(c) || land.Bld[c] != 0 || lands.Hidden(c))) return -1;
                tx = s.X; tz = s.Z;
            }
            double dx = tx - X, dz = tz - Z, d = Hyp(dx, dz), st = sp * dt;
            if (d > .001) Wa = Math.Atan2(dx, dz);
            if (d <= st) { X = tx; Z = tz; Q.RemoveAt(0); return d; }
            X += dx / d * st; Z += dz / d * st;
            return st;
        }

        // when there is no stable to draw
        public void Reset()
        {
            St = "home"; Q.Clear(); Tgt = null; K = 1; Load = false; Ok = false; Pv = false; Hide = false; Turn = false; Rv = false; Tr.Clear();
        }

        // the cart part of updateStable70
        public void Update(double dt, Building s, double[] p, int own)
        {
            double mvd = 0;
            Mv = false;
            if (St == "home")
            {
                Loc(p, PM[0], PM[1], out double hx, out double hz);
                if (!Ok) { Put(hx, hz, Math.PI / 2); Ok = true; Pv = false; Rv = false; Tr.Clear(); }
                else
                {
                    double mx = (X + Ax) / 2, mz = (Z + Az) / 2, d = Wrap(Math.PI / 2 - A), e = Math.Min(1, dt * 2), dm = Hyp(hx - mx, hz - mz);
                    if (dm > .08)   // into the middle of the yard first
                    {
                        double st = Math.Min(dm, .6 * dt), ux = (hx - mx) / dm, uz = (hz - mz) / dm;
                        Put(mx + ux * st, mz + uz * st, A); mvd = st * (ux * Math.Sin(A) + uz * Math.Cos(A)); Mv = true;
                    }
                    else if (Math.Abs(d) > .002 || dm > .002)
                    {
                        double st = (d < 0 ? -1 : 1) * Math.Min(Math.Abs(d), dt * 1.2);
                        Put(mx + (hx - mx) * e, mz + (hz - mz) * e, A + st); mvd = Math.Abs(st) * CL / 2; Mv = true;
                    }
                }
                K = Math.Min(1, K + dt * 1.5);
                if (!Mv && (Think -= dt) <= 0) { Think = 3; if (!NoPlan) Plan(s, p); }   // it sets off only once it stands still at the barn
            }
            else if (St == "go")
            {
                double r = 0;
                if (Rv) { r = Rev(dt, p, own); mvd = -r; }   // backing up along its own track
                else
                {
                    var s0 = Q.Count > 0 ? Q[0] : null;
                    if (s0 != null && s0.C >= 0 && Q.Count > 1 && !Pv && Hyp(s0.C % land.W + .5 - X, s0.C / land.W + .5 - Z) < .35) Q.RemoveAt(0);
                    var q = Q.Count > 0 ? Q[0] : null;
                    if (q != null)
                    {
                        var t = Target(q, p);
                        double dT = Hyp(t[0] - X, t[1] - Z), ang = Math.Abs(Wrap(Math.Atan2(t[0] - X, t[1] - Z) - A));
                        bool back = dT > .05 && ang > 1.75;
                        if (!Pv && back && dT < .5) Q.RemoveAt(0);   // a point just behind the horse: skip it rather than back up
                        else if (Pv || back || Turn && dT > .05 && ang > .25) { Turn = false; r = Pivot(t, dt, p, own); mvd = r; }
                        else
                        {
                            Turn = false; r = Walk(p, 1.0, dt, own);
                            if (r > 0) { mvd = Follow(); Rec(); }
                            if (q.Turn && (Q.Count == 0 || Q[0] != q)) Turn = true;
                        }
                    }
                }
                if (!Hide) K = Math.Min(1, K + dt * 3);
                if (r < 0) St = "lost";
                else
                {
                    Mv = r > 0;
                    if ((Hf -= dt) <= 0) { Hf = .27; if (r > 0 && stable.NearBy != null && stable.NearBy(X, Z, 12)) stable.Beep(86 + stable.Rnd() * 30, .05, .01, "triangle", 60); }   // a hoof beat
                    if (Q.Count == 0 && !Pv && !Rv)
                    {
                        if (Next == "site")
                        {
                            St = "site"; W0 = Wait = Kind == "site" ? 9 + stable.Rnd() * 5 : 6 + stable.Rnd() * 3; Trips++;
                            if (Kind == "site") stable.ChronOnce?.Invoke("cart70");   // «Телега с конюшни впервые привезла брёвна и камень на стройку»
                        }
                        else { St = "home"; Think = 6; }
                    }
                }
            }
            else if (St == "site")
            {
                Wait -= dt;
                if (W0 - Wait > 2.5) Load = false;
                var g = Tgt;
                int cc = CellAt(X, Z), ca = CellAt(Ax, Az);
                if (land.Bld[cc] != 0 || lands.Hidden(cc) || land.Bld[ca] != 0 && land.Bld[ca] != own) St = "lost";
                else if (Wait <= 0 || !sites.List.Contains(g) || Kind == "site" && g.Done && W0 - Wait > 3) Back(s, p);
            }
            else if (St == "lost")
            {
                K = Math.Max(0, K - dt * 1.5);
                if (K <= 0) { St = "home"; Q.Clear(); Tgt = null; Load = false; Ok = false; Pv = false; Hide = false; Turn = false; Rv = false; Tr.Clear(); Think = 8; }
            }
            Spin += mvd / (.17 * 1.2);
        }

        // the ground under the rig (surf70 without the gallery): the yard inside the stable's footprint, the land outside it
        double Surf(double x, double z, double[] p, int own)
        {
            int c = CellAt(x, z);
            double y = land.StandY(x, z);
            return land.Bld[c] != own ? y : Math.Max(y, p[1] + .02);
        }

        // the rig as drawn: the cart from its axle (tilted up or down a slope, scale sc), the horse in the shafts in front of it
        public void Rig(double[] p, int own, out double cx, out double cy, out double cz, out double pit, out double hx, out double hy, out double hz, out double sc)
        {
            sc = 1.2 * Math.Max(.001, K);
            double fx = Math.Sin(A), fz = Math.Cos(A);
            cx = Ax + TerraMath.Wdx(Ax, Az); cz = Az + TerraMath.Wdz(Ax, Az); cy = Surf(Ax, Az, p, own);
            hx = cx + fx * HORSE * sc; hz = cz + fz * HORSE * sc;
            TerraMath.Unwarp(hx, hz, out double ux, out double uz);
            hy = Surf(ux, uz, p, own);
            pit = -Math.Max(-.4, Math.Min(.4, Math.Atan2(hy - cy, CL)));
        }

        public bool Hay => Load && Kind == "trip";   // hay to the market, logs and stone to a site

        // info70('stable')
        public string Info(bool shut)
        {
            if (shut && St == "home") return ". Телега стоит у конюшни: выезд перед ней занят";
            return ". Телега " + (St == "home" ? "стоит у конюшни" : St == "site" ? (Kind == "site" ? "разгружается на стройке" : "отвозит сено")
                                  : St == "go" && Next == "site" ? (Kind == "site" ? "везёт брёвна и камень на стройку" : "везёт сено") : "возвращается в конюшню");
        }
    }
}
