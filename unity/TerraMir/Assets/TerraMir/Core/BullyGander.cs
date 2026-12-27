// The bully gander (step U614), the prototype's updateZbk313 (ZBK, zbkStart, zbkLand, zbkQ): by day (eve under .6), not in rain or a storm over .3, the
// camera within 44, while the farm's geese graze at home (FarmGeese) a resident comes up to a resting goose near the view and stops 1.15 or 1.4 from it
// on flat free land. The goose raises its head and turns (1.6 s), hisses with its neck low (1.5 s) and charges with its wings half spread (1.3 s): the
// resident hops and runs off by a short way, every cell of it farther from the goose. The gander stands tall and flaps (2 s) while the resident looks
// back and shakes its head, then waddles to its place and is one of the flock again (2.6 s). The first time goes in the chronicle, with a message.
// The honking and the hissing are not ported (the honks' random is drawn). Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class BullyGander : ResidentScene
    {
        public static readonly string[] STATES = { "off", "go", "set", "look", "hiss", "charge", "win", "back" };
        protected override string Hook => "zbk313";
        public double Dx = 1, Dz, Sl = 1.2, Ql, R0, Gx, Gz, Rot, Neck = 2.2;   // the way to the resident, how far it stands, how far it runs, the goose's own look; the gander now
        public List<double[]> Q = new List<double[]> { new double[] { 0, 0 } };   // the way the resident runs
        readonly HashSet<string> done = new HashSet<string>();
        readonly FarmGeese geese; public readonly Part Trunk, Necks, Head, Wings;

        public BullyGander(LandShape land, Lands lands, Construction sites, Folk folk, FarmGeese geese, int seed = 313) : base(land, lands, sites, folk, seed)
        {
            this.geese = geese; Cool = 200; Trunk = NewPart("rs_zbk_body", 1, true); Necks = NewPart("rs_zbk_neck", 1, true); Head = NewPart("rs_zbk_head", 1, true); Wings = NewPart("rs_zbk_wing", 2, true);
        }

        public bool Ok() => EveNow < .6 && !(Wet > .3) && CamDist() < 44;   // zbkOk

        bool Flat(double x, double z, double y0)   // zbkLand
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z); if (!land.Inb(i, j)) return false;
            int q = land.Idx(i, j);
            return land.Heights[q] >= 2 && !sites.WaterAt(q) && land.Bld[q] == 0 && (land.Obj[q] == 0 || land.Obj[q] == 10) && land.Rock[q] == 0 && land.StairCell[q] == 0 && land.BridgeAt[q] == 0 && !lands.Hidden(q)
                && !Held(q) && Math.Abs(land.StandY(x, z) - y0) <= .06;
        }

        sealed class Site { public FarmGeese.Goose G; public double K, Dx, Dz, Y0, Sx, Sz, Sl, Ql; public List<double[]> Q; }

        // the resident's way off from its place: up to five cells to one sl + 1.1 from the goose, never nearer to it than sl − .15; null: none
        List<double[]> WayOff(FarmGeese.Goose g, double sx, double sz, double sl)
        {
            double Far(int c) => Hyp(c % land.W + .5 - g.X, c / land.W + .5 - g.Z);
            var way = folk.BfsPath(CellAt(sx, sz), c => land.Bld[c] == 0 && Far(c) >= sl + 1.1);
            if (way == null || way.Count == 0 || way.Count > 5 || way.Exists(c => Far(c) < sl - .15 || sites.WaterAt(c))) return null;
            var L = new List<double[]> { new[] { sx, sz } }; foreach (int c in way) L.Add(new[] { c % land.W + .5, c / land.W + .5 });
            return L;
        }

        List<Site> Places(bool any)
        {
            var L = new List<Site>(); var u = ToCam();
            foreach (var g in geese.List)
            {
                if (!g.Ok || Hyp(g.Tx - g.X, g.Tz - g.Z) > .03 || land.ArtRevision >= 455 && Hyp(g.Px - g.X, g.Pz - g.Z) > .02) continue;      // (step U978: nor one that has just been moved aside)
                double y0 = land.StandY(g.X, g.Z);
                if (!any && (Hyp(g.X - CamX(), g.Z - CamZ()) > 12 || !OnView(g.X, y0, g.Z, .7, .7))) continue;
                for (int q = 0; q < 12; q++)
                    foreach (double sl in new[] { 1.15, 1.4 })
                    {
                        double an = q * Math.PI / 6, dx = Math.Sin(an), dz = Math.Cos(an); bool flat = true;
                        for (double st = .2; st <= sl + .17 && flat; st += .12) flat = Flat(g.X + dx * st, g.Z + dz * st, y0);
                        if (!flat) continue;
                        double sx = g.X + dx * sl, sz = g.Z + dz * sl; var way = WayOff(g, sx, sz, sl); if (way == null) continue;
                        double ql = 0; for (int k = 1; k < way.Count; k++) ql += Hyp(way[k][0] - way[k - 1][0], way[k][1] - way[k - 1][1]);
                        double cost = Math.Abs(dx * u[0] + dz * u[1]) * 2.5 + Hyp(sx - CamX(), sz - CamZ()) * .5 + ql * .3 + Crowd(sx, sz, 1.5) * 2
                            + (KidsNear != null ? KidsNear(sx, sz, 2) : 0) * 2 + (DogsNear != null ? DogsNear(sx, sz, 2.5) : 0) * 3;
                        L.Add(new Site { G = g, K = cost, Dx = dx, Dz = dz, Y0 = y0, Sx = sx, Sz = sz, Sl = sl, Ql = ql, Q = way });
                    }
            }
            return L;
        }

        public bool Start(bool any)   // zbkStart
        {
            if (St != "off" || !any && !Ok() || !geese.Home) return false;
            var L = Places(any);
            for (int n = 0; n < 5 && L.Count > 0; n++)
            {
                var s = L[0]; foreach (var o in L) if (o.K < s.K) s = o;   // the cheapest, the first of equals
                L.Remove(s); var f = Nearest(s.Sx, s.Sz); if (f == null) { if (folk.Zones) continue; return false; }
                int cell = CellAt(s.Sx, s.Sz); var way = WayTo(f, cell); if (way == null) continue;
                geese.Bully = s.G; Gx = X = s.G.X; Gz = Z = s.G.Z; Gy = s.Y0; Dx = s.Dx; Dz = s.Dz; Sl = s.Sl; Q = s.Q; Ql = s.Ql; R0 = Rot = s.G.Rot; Neck = 2.2; done.Clear();
                Call(f, way, cell); return true;
            }
            return false;
        }

        void Flock()   // zbkGoose: it is one of the geese again, where it stands
        {
            var g = geese.Bully; geese.Bully = null; if (g == null) return;
            g.X = g.Tx = X; g.Z = g.Tz = Z; g.Rot = Rot; g.Wait = 1 + Rand() * 2; g.Ok = geese.Good(X, Z);
        }
        void Rest() { St = "off"; Cool = 360 + Rand() * 160; Hide(); }
        void End() { Free(.4, .5); F = null; Arr = false; Flock(); Rest(); }

        double[] Along(double s)   // zbkQ: a point of the resident's way, and which way it runs there
        {
            for (int k = 1; k < Q.Count; k++)
            {
                double[] a = Q[k - 1], b = Q[k]; double l = Hyp(b[0] - a[0], b[1] - a[1]);
                if (s <= l || k == Q.Count - 1) { double v = l > 1e-6 ? Math.Min(1, s / l) : 1; return new[] { a[0] + (b[0] - a[0]) * v, a[1] + (b[1] - a[1]) * v, Math.Atan2(b[0] - a[0], b[1] - a[1]) }; }
                s -= l;
            }
            return new[] { Q[0][0], Q[0][1], 0 };
        }

        public override void Update(double dt, double t)
        {
            if (St == "off") { if ((Cool -= dt) <= 0) { Cool = 30; if (Ok() && Start(false)) Cool = 300; } return; }
            if (geese.Bully == null || !geese.Home) { End(); return; }
            var f = F;
            if (St == "go") { if (Lost(dt)) { End(); return; } if (Arr) { W = 0; Sx = f.X; Sz = f.Z; Next("set", .7); } }
            else if (St != "back") { if (Gone || f.State != "idle") { End(); return; } f.Wait = 99; }
            U += dt; string st = St; double u = U, e = Math.Min(1, u / Dur), m = Reduced ? .4 : 1, fw = Math.Atan2(Dx, Dz), bk = fw + Math.PI, near = .12, far = Sl - .32, px = Gx + Dx * Sl, pz = Gz + Dz * Sl;
            bool hear = Hyp(Gx - CamX(), Gz - CamZ()) < 15 && CamDist() < 40 && !Reduced;
            void Honk(string id, double x, double z, int n) { if (done.Add(id) && hear) geese.Honks(x, z, n, Rand); }
            // the gander: how far it has come toward the resident, its look, pitch and waddle, the neck, the head, the wings' spread and flap, its hop
            double gp = 0, rot = R0, pit = 0, roll = 0, a = 2.12 + .14 * Math.Sin(t * 3.3) * m, hb = -.75, wg = 0, fl = 0, hop = 0;
            // the resident: its place (none: it stays), its look, lean, shaking head, hop
            double[] r = null; double rr = bk, tilt = 0, shake = 0, ry = 0;
            if (st == "set") { double k = SStep(0, 1, e); r = new[] { Sx + (px - Sx) * k, Sz + (pz - Sz) * k }; ry = e < .9 ? Math.Abs(Math.Sin(u * 11)) * .03 * m : 0; if (e >= 1) Next("look", 1.6); }
            else if (st == "look")
            {
                r = new[] { px, pz }; tilt = .14 * SStep(0, .3, e); double k = SStep(.3, .65, e); a += (.15 - a) * k; hb = -.75 + .7 * k; rot = Turn(R0, fw, SStep(.45, .85, e));
                if (e > .72) Honk("q", Gx, Gz, 1); if (e >= 1) Next("hiss", 1.5);
            }
            else if (st == "hiss")
            {
                rot = fw; double k = SStep(0, .25, e); a = .15 + 1.35 * k + .07 * Math.Sin(u * 14) * k * m; hb = -.05 - 1.3 * k; wg = .3 * k; pit = .12 * k; gp = near * SStep(.3, .8, e);
                r = new[] { px, pz }; tilt = .14 - .3 * SStep(.1, .4, e); if (hear && Due(.05 * Dur, dt)) Hiss(5200, 3600, 1.2, .05, 1.2); if (e >= 1) Next("charge", 1.3);
            }
            else if (st == "charge")
            {
                rot = fw; gp = near + (far - near) * SStep(0, .85, e); hop = e < .85 ? Math.Abs(Math.Sin(u * 18)) * .022 * m : 0; a = 1.55; hb = -1.4; wg = .65; fl = .35 * Math.Sin(u * 24) * m; pit = .22;
                if (e > .3) Honk("c", Gx + Dx * gp, Gz + Dz * gp, 2);
                r = Along(Ql * SStep(.12, 1, e)); rr = e < .06 ? bk : r[2]; tilt = e < .15 ? -.16 : .18 * (1 - SStep(.85, 1, e));
                ry = e < .15 ? .08 * Math.Sin(Math.PI * e / .15) * m : e < .97 ? Math.Abs(Math.Sin(u * 15)) * .045 * m : 0;
                if (!Said && e > .3 && NearCam(CellAt(Gx, Gz))) { Said = true; Tell("zbk1", "Гусь-забияка прогнал жителя от фермы"); }   // «Гусак впервые прогнал жителя от фермы»
                if (e >= 1) Next("win", 2);
            }
            else if (st == "win")
            {
                rot = fw; gp = far; double k = SStep(0, .2, e); a = 1.55 + (-.15 - 1.55) * k; hb = -1.4 + 1.1 * k; pit = .22 - .4 * k; wg = .65 + .35 * k - SStep(.8, 1, e); fl = (.25 + .2 * k) * Math.Sin(u * 15) * m * (1 - SStep(.75, .95, e));
                if (e > .15) Honk("w1", X, Z, 2); if (e > .55) Honk("w2", X, Z, 3);
                r = Along(Ql); rr = Turn(r[2], Math.Atan2(X - r[0], Z - r[1]), SStep(.1, .45, e)); shake = .14 * Math.Sin(u * 22) * (SStep(.5, .6, e) - SStep(.85, .95, e)) * m;
                if (e >= 1) { Next("back", 2.6); Free(.4, .5); F = null; }
            }
            else if (st == "back")
            {
                double k = SStep(0, .2, e); rot = Turn(fw, bk, k); gp = far * (1 - SStep(.15, 1, e)); bool w = e > .15 && e < .98; hop = w ? Math.Abs(Math.Sin(u * 10)) * .012 * m : 0; roll = w ? Math.Sin(u * 10) * .08 * m : 0; a = .25; hb = -.15;
                if (e >= 1) { X = Gx; Z = Gz; Rot = rot; Flock(); Rest(); return; }
            }
            if (r != null) { f.X = r[0]; f.Z = r[1]; f.Rot += Wrap(rr - f.Rot) * Math.Min(1, dt * 10); f.RotX += (tilt - f.RotX) * Math.Min(1, dt * 10); f.RotZ = shake; f.SitY = ry; }
            X = Gx + Dx * gp; Z = Gz + Dz * gp; Rot = rot; Neck = a; Hide();
            var body = M4.Yxz(X + TerraMath.Wdx(X, Z), land.StandY(X, Z) + hop, Z + TerraMath.Wdz(X, Z), pit, rot, roll, 1.1); Trunk.Add(body);
            var neck = M4.Mul(body, M4.T(0, .15, .075), M4.RX(a)); Necks.Add(neck); Head.Put(neck, M4.T(0, .13, 0), M4.RX(hb));
            foreach (int sd in new[] { 1, -1 })
            {
                var w = M4.Mul(body, M4.T(sd * .02, .155, 0)); if (sd < 0) w = M4.Mul(w, M4.RY(Math.PI));
                Wings.Put(w, M4.RZ(-.5 + wg * 1.35 + fl), M4.S(1 + .6 * wg, 1, 1));
            }
        }
    }
}
