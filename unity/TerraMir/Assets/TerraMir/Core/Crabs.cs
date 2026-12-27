// The crabs (step U192), the prototype's updateCrab182 in summer: by day, not in heavy rain or a storm, with the camera within
// 40, three crabs come out of the sand (45 s in, then 90 to 150 s after each visit; 15 s when there is no place) on a low bank
// within 8 of the view: free shore ground standing less than .35 above the water, two more such cells round it, nothing built
// or growing in its 3×3, seven or more water cells in its 5×5, no resident near, nothing tall between it and the camera, on the
// screen. Their home is .2 from the cell's centre toward the water. Each crab pauses waving its claws, scuttles sideways (it
// stays within .5 of home), and now and then two near each other spar, claws up and shaking. After 50 to 70 s, when a resident
// comes within 1.3 or the conditions end, they flee sideways to the water and sink under it. The first time near the view the
// chronicle notes it, with a message (again at most every 240 s). Looks only: their clicks are not ported (a spar's chance of
// a click still draws the page's Math.random), nothing is saved. Positions are on the grid; the drawing adds the ground's warp.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Crabs : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U631
        public const string CHRON = "crab1";        // «Летом у воды впервые вылезли из песка крабы»
        public const string CRAB_T = "У воды бегают крабы";
        public const double SCALE = 1.3;
        public const int COUNT = 3;                 // KR_N

        // a crab: its state (gone, emerge, pause, scuttle, spar, flee, sink), place, heading, clock, the scuttle's ends, the
        // depth it sinks from, how high its claws are, its sparring partner; drawn: krD (YXZ: the turn, then Rz) at the warped
        // place, 1.3, casting shadows; its claws on it at (±.03, .022, .022), turned ∓.3 about y and raised -raise about x
        public sealed class Crab
        {
            public string St = "gone";
            public int Mate = -1;
            public double X, Z, Y, Rot, U, Dur = 1, Sx, Sz, Tx, Tz, Y0, Raise;
            public bool Shown;
            public double Dx, Dz;                // step U889: how far beside its place it is drawn
            public double Rz;
        }

        public Func<double> Rand;                   // Math.random
        public Func<double> Eve;                    // eve
        public Func<double> WetK;                   // weather.k in rain or a storm, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double> CamPX = () => 0, CamPZ = () => 1;   // camera.position.x, .z (the page's z)
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public Func<int, double> WaterRot;          // waterRot(c)
        public bool ReducedMotion;                  // reducedMotion: still claws and legs
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        // KR
        public bool On, Said;
        public int C = -1, N, Spars;
        public double Cool = 45, T, Life = 60, Hx, Hz, Hy, Wa, ToastT;
        public readonly Crab[] List = new Crab[COUNT];
        readonly LandShape land; readonly Lands lands; readonly Folk folk; readonly Construction sites;

        public Crabs(LandShape land, Lands lands, Folk folk, Construction sites, int seed = 192)
        {
            this.land = land; this.lands = lands; this.folk = folk; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < COUNT; k++) List[k] = new Crab();
        }

        // krWant(): by day, not in heavy rain or a storm, the camera within 40
        bool Want() => (Eve != null ? Eve() : 0) < .65 && !((WetK != null ? WetK() : 0) > .4) && CamDist() < 40;

        // freeGround58(c)
        bool Free(int c) => land.Heights[c] >= 2 && land.Obj[c] == 0 && !land.Thorny(c) && land.Bld[c] == 0 && land.BridgeAt[c] == 0 && land.StairCell[c] == 0
                            && land.Rock[c] == 0 && !lands.Hidden(c);

        // krCell(c): free shore ground, not water, less than .35 above the water
        bool Bank(int c, double wy) => Free(c) && folk.IsShore(c) && !sites.WaterAt(c) && land.StandY(c % land.W + .5, c / land.W + .5) - wy < .35;

        // krOk(x, z): on such a bank, level with home
        bool Ok(double x, double z, double wy) => Bank(Guide.CellAt(land, x, z), wy) && Math.Abs(land.StandY(x, z) - Hy) < .05;

        // vkSeen(c, ux, uz): nothing tall between the cell and the camera (ux, uz: from the view centre toward the camera)
        bool Seen(int c, double ux, double uz)
        {
            int i = c % land.W, j = c / land.W;
            for (double st = .7; st <= 3.2; st += .5)
            {
                int q = Guide.CellAt(land, i + .5 + ux * st, j + .5 + uz * st);
                if (land.Bld[q] != 0 || land.Obj[q] == Flora.T_TREE) return false;
            }
            return true;
        }

        double[] Screen(double x, double y, double z) => Project != null ? Project(x, y, z) : new double[3];

        bool Near(Crab b, double x, double z)
        {
            foreach (var o in List) if (o != b && o.St != "gone" && TerraMath.JsHypot(o.X - x, o.Z - z) < .12) return true;
            return false;
        }

        // krStart(): the banks round the view, then up to 20 tried at random until one shows on the screen and two crabs fit
        bool Start(double wy)
        {
            int ci = (int)Math.Floor(CamX()), cj = (int)Math.Floor(CamZ());
            double tx = CamX(), tz = CamZ(), px = CamPX(), pz = CamPZ(), vl = TerraMath.JsHypot(px - tx, pz - tz);
            if (vl == 0) vl = 1;
            double vx = (px - tx) / vl, vz = (pz - tz) / vl;
            var L = new List<int>();
            for (int j = cj - 8; j <= cj + 8; j++)
                for (int i = ci - 8; i <= ci + 8; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    if (!Bank(c, wy) || folk.People.Exists(f => Math.Abs(f.X - i - .5) + Math.Abs(f.Z - j - .5) < 2) || !Seen(c, vx, vz)) continue;
                    int k = 0, wt = 0; bool bad = false;
                    for (int jj = j - 2; jj <= j + 2; jj++)
                        for (int ii = i - 2; ii <= i + 2; ii++)
                        {
                            if (!land.Inb(ii, jj)) continue;
                            int cq = land.Idx(ii, jj);
                            if (sites.WaterAt(cq)) wt++;
                            if (Math.Abs(ii - i) <= 1 && Math.Abs(jj - j) <= 1)
                            {
                                if (land.Bld[cq] != 0 || land.Obj[cq] != 0) bad = true;
                                if ((ii != i || jj != j) && Bank(cq, wy)) k++;
                            }
                        }
                    if (k >= 2 && wt >= 7 && !bad) L.Add(c);
                }
            for (int q = 0; q < 20 && L.Count > 0; q++)
            {
                int pick = (int)Math.Floor(Rand() * L.Count), c = L[pick];
                L.RemoveAt(pick);
                double wa = WaterRot != null ? WaterRot(c) : 0, hx = c % land.W + .5 + Math.Sin(wa) * .2, hz = c / land.W + .5 + Math.Cos(wa) * .2;
                var v = Screen(hx + TerraMath.Wdx(hx, hz), land.StandY(hx, hz), hz + TerraMath.Wdz(hx, hz));
                if (v[2] >= 1 || Math.Abs(v[0]) > .75 || Math.Abs(v[1]) > .7) continue;
                On = true; T = 0; Life = 50 + Rand() * 20; Hx = hx; Hz = hz; Hy = land.StandY(hx, hz); Wa = wa; C = c; Said = false;
                int m = 0;
                foreach (var b in List)
                {
                    b.St = "gone";
                    for (int e = 0; e < 12; e++)
                    {
                        double a = Rand() * 6.283, r = Rand() * .35, x = hx + Math.Sin(a) * r, z = hz + Math.Cos(a) * r;
                        if (Ok(x, z, wy) && !Near(b, x, z))
                        {
                            b.X = x; b.Z = z; b.Y = land.StandY(x, z); b.Rot = Rand() * 6.283; b.St = "emerge"; b.U = -Rand() * 1.5; b.Dur = .6; b.Mate = -1; b.Raise = 0;
                            m++;
                            break;
                        }
                    }
                }
                if (m < 2) { On = false; foreach (var b in List) b.St = "gone"; continue; }
                N++;
                return true;
            }
            return false;
        }

        // krPause(b): a pause of .6 to 1.8 s; at 35%, with another crab pausing or scuttling within .3, the two spar 1.6 s
        void Pause(Crab b)
        {
            b.St = "pause"; b.U = 0; b.Dur = .6 + Rand() * 1.2; b.Mate = -1;
            if (Rand() < .35)
            {
                int k = Array.IndexOf(List, b), o = -1; double od = .3;
                for (int i = 0; i < COUNT; i++)
                {
                    var p = List[i];
                    if (i == k || (p.St != "pause" && p.St != "scuttle")) continue;
                    double d = TerraMath.JsHypot(p.X - b.X, p.Z - b.Z);
                    if (d < od) { od = d; o = i; }
                }
                if (o >= 0)
                {
                    var p = List[o];
                    b.St = p.St = "spar"; b.U = p.U = 0; b.Dur = p.Dur = 1.6; b.Mate = o; p.Mate = k;
                    b.Rot = Math.Atan2(p.X - b.X, p.Z - b.Z); p.Rot = b.Rot + Math.PI; Spars++;
                }
            }
        }

        // krScuttle(b): sideways .12 to .3 (eight tries, sometimes turning a little first), on the bank within .5 of home; else a pause
        void Scuttle(Crab b, double wy)
        {
            for (int q = 0; q < 8; q++)
            {
                double rot = b.Rot + (Rand() < .3 ? (Rand() - .5) * .9 : 0), dir = Rand() < .5 ? -1 : 1, d = .12 + Rand() * .18;
                double nx = b.X + Math.Cos(rot) * dir * d, nz = b.Z - Math.Sin(rot) * dir * d;
                if (!Ok(nx, nz, wy) || TerraMath.JsHypot(nx - Hx, nz - Hz) > .5) continue;
                b.Rot = rot; b.St = "scuttle"; b.U = 0; b.Dur = d / .5; b.Sx = b.X; b.Sz = b.Z; b.Tx = nx; b.Tz = nz;
                return;
            }
            Pause(b);
        }

        // krFlee(): all sideways toward the water; those still under the sand stay there
        void Flee()
        {
            foreach (var b in List)
            {
                if (b.St == "gone" || b.St == "flee" || b.St == "sink") continue;
                if (b.St == "emerge" && b.U < 0) { b.St = "gone"; continue; }
                b.St = "flee"; b.U = 0; b.Rot = Wa - Math.PI / 2; b.Sx = b.X; b.Sz = b.Z; b.Mate = -1;
            }
        }

        bool Busy(Crab b)
        {
            if (b.St == "gone" || b.St == "flee" || b.St == "sink") return false;
            return folk.People.Exists(f => Math.Abs(f.X - b.X) + Math.Abs(f.Z - b.Z) < 1.3);
        }

        void Hide() { foreach (var b in List) b.Shown = false; }

        Berths room;                             // step U889
        // updateCrab182(dt, t), wy the water's height
        public void Update(double dt, double t, double wy)
        {
            if (!On)
            {
                Hide();
                if (!Want() || (Cool -= dt) > 0) return;
                Cool = Start(wy) ? 90 + Rand() * 60 : 15;
                return;
            }
            T += dt;
            bool near = TerraMath.JsHypot(Hx - CamX(), Hz - CamZ()) < 12 && CamDist() < 36;
            double m = ReducedMotion ? 0 : 1;
            if (T > Life || !Want() || lands.Hidden(C) || Array.Exists(List, Busy)) Flee();
            room ??= new Berths(land, COUNT, .16, .10);
            foreach (var b in List)
            {
                b.Shown = false;
                if (b.St == "gone") continue;
                b.U += dt;
                double e = b.Dur > 0 ? Math.Min(1, Math.Max(0, b.U) / b.Dur) : 1, lift = 0, rz = 0;
                if (b.St == "emerge")
                {
                    if (b.U < 0) continue;
                    b.Y = land.StandY(b.X, b.Z) - .045 * (1 - e); b.Raise = .2;
                    if (e >= 1)
                    {
                        Pause(b);
                        if (near && !Said)
                        {
                            Said = true;
                            if ((ChronOnce != null && ChronOnce(CHRON)) || ToastT == 0 || t - ToastT > 240) { ToastT = t; Toast?.Invoke(CRAB_T, 3f); }
                        }
                    }
                }
                else if (b.St == "pause")
                {
                    b.Raise = .25 + .25 * Math.Sin(t * 5 + b.Rot * 3) * m;
                    if (e >= 1) Scuttle(b, wy);
                }
                else if (b.St == "scuttle")
                {
                    b.X = b.Sx + (b.Tx - b.Sx) * e; b.Z = b.Sz + (b.Tz - b.Sz) * e;
                    lift = Math.Abs(Math.Sin(b.U * 38)) * .004 * m; rz = Math.Sin(b.U * 38) * .08 * m; b.Raise = .15;
                    if (e >= 1) Pause(b);
                }
                else if (b.St == "spar")
                {
                    b.Raise = .85 + .25 * Math.Sin(t * 14 + b.Rot) * m; lift = Math.Abs(Math.Sin(t * 9)) * .004 * m;
                    if (near && Math.Floor(t * 5) != Math.Floor((t - dt) * 5) && Rand() < .5) this.Beep(2800 + Rand() * 600, .02, .004, "square", 2000);   // a click
                    if (e >= 1) { b.Mate = -1; Scuttle(b, wy); }
                }
                else if (b.St == "flee")
                {
                    double sp = .7 * dt;
                    b.X += Math.Cos(b.Rot) * sp; b.Z -= Math.Sin(b.Rot) * sp; b.Raise = .5;
                    lift = Math.Abs(Math.Sin(b.U * 44)) * .004 * m; rz = Math.Sin(b.U * 44) * .1 * m;
                    if (sites.WaterAt(Guide.CellAt(land, b.X, b.Z)) || TerraMath.JsHypot(b.X - b.Sx, b.Z - b.Sz) > 1.2) { b.St = "sink"; b.U = 0; b.Dur = .45; b.Y0 = b.Y; if (near) this.Beep(700, .06, .005, "sine", 300); }
                }
                else if (b.St == "sink")
                {
                    b.Y = b.Y0 + (wy - .08 - b.Y0) * e;
                    if (e >= 1) { b.St = "gone"; continue; }
                }
                if (b.St != "emerge" && b.St != "sink") b.Y = land.StandY(b.X, b.Z) + lift;
                b.Shown = true; b.Rz = rz; double sx = b.X, sz = b.Z; b.Y += room.At(Array.IndexOf(List, b), ref sx, ref sz, b.Rot + Math.PI / 2, b.St != "sink", b.St == "scuttle" || b.St == "flee"); b.Dx = sx - b.X; b.Dz = sz - b.Z;
            }
            room.Part(dt);
            if (Array.TrueForAll(List, o => o.St == "gone")) { On = false; Hide(); }
        }
    }
}
