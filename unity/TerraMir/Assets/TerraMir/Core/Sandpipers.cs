// The sandpipers (step U235), the prototype's updateSandpiper214, looks only: in late summer (the summer phase over .5) by day (eve
// under .65), not in heavy rain or a storm (over .4), the camera within 42: 40 s in (counted only while they may; 150 to 230 s after
// a visit, 20 after a failed try) a low bank cell within 8 of the view (free ground of level 2 by open water, the shore, nobody within
// 1.8), on the screen: from it along the shore both ways (.1 steps while the cell is free land) the water's edge is found on the way
// to the water; 9 to 27 points are needed, and the bank must face the camera. Nine little birds (at 1.4) come in over the water
// (2.5 s), then feed: a little wave laps the bank every 3.5 s (a foam line rolls in from .32 out and slides back), the birds step up
// the bank as it comes and follow it down, run along the shore in bursts and probe when still. A resident within 1 of the flock or 22
// to 35 s: they fly a 6 s loop out over the water (banking, peeping) and land at a new place; after 3 flights or when the time ends
// they fly off (3 s). The first time near the view the chronicle notes it, with a message (again after 300 s). The peeps and the
// twitter are not ported (their chances are drawn). Nothing is saved. Positions are on the grid; the drawing adds the ground's warp.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Sandpipers : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U632
        public const string CHRON = "sdp1";         // «У самой воды впервые кормилась стайка куликов»
        public const string FEED_T = "Стайка куликов бегает у самой воды";
        public const int N_BIRDS = 9;               // SDP_N
        static readonly int[][] DIRS = { new[] { 1, 0 }, new[] { -1, 0 }, new[] { 0, 1 }, new[] { 0, -1 } };
        public Func<double> Rand;                   // Math.random
        public Func<bool> Season = () => true;      // late summer or early autumn, no winter, not the snow look, no ice
        public Func<double> Eve;                    // eve
        public Func<double> WetK;                   // weather.k while it rains or storms, else 0
        public Func<double> WaterY = () => LandShape.WATER;   // water.position.y
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double> CamPX = () => 0, CamPZ = () => 1;   // camera.position.x, .z (the page's z)
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        // one of sdpB: where it is along the edge (u) and up the bank (d), its own lift, phase and slot, its turn, the probing timer
        public sealed class Bird
        {
            public double U, D = .04, Dd, Ph, Sl, Rot, Pk, X, Y, Z;
            public bool Air;
        }

        // SDP.L: the water's edge, the way to the water (wx, wz) and along the shore (ax, az)
        public sealed class Line
        {
            public readonly List<double[]> P = new List<double[]>();
            public double Wx, Wz, Ax, Az;
        }

        // SDP
        public bool On, Said;
        public string St = "off", Why = "";
        public double Cool = 40, U, Dur = 1, Uc, Wt, ToastT, Ft = 30, Sx, Sz, Nu;
        public int Dir = 1, N, Flights, Peeps, Chirps;
        public Line L;
        public readonly Bird[] B = new Bird[N_BIRDS];
        // drawn: NBodies birds at BodyAt [x, y, z (warped), pitch, turn, roll (YXZ), size]; NWings wings at WingAt [x, y, z, pitch,
        // turn, roll, width, size]; NFoam bits of the wave's foam at FoamAt [x, y, z (warped), turn, length]
        public int NBodies, NWings, NFoam;
        public readonly double[][] BodyAt = new double[N_BIRDS][], WingAt = new double[N_BIRDS][], FoamAt = new double[28][];
        readonly LandShape land; readonly Lands lands; readonly Folk folk; readonly Construction sites;

        public Sandpipers(LandShape land, Lands lands, Folk folk, Construction sites, int seed = 214)
        {
            this.land = land; this.lands = lands; this.folk = folk; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N_BIRDS; k++)
            {
                var b = new Bird { Dd = r.NextDouble() * .04 }; b.Ph = r.NextDouble() * 6.283; b.Sl = (k - 4) * .62 + (r.NextDouble() - .5) * .3;
                B[k] = b; BodyAt[k] = new double[7]; WingAt[k] = new double[8];
            }
            for (int k = 0; k < FoamAt.Length; k++) FoamAt[k] = new double[5];
        }

        // sdpWant()
        public bool Want() => Season() && (Eve != null ? Eve() : 0) < .65 && !((WetK != null ? WetK() : 0) > .4) && CamDist() < 42;

        int CellAt(double x, double z) => land.Idx((int)TerraMath.Clamp(Math.Floor(x), 0, land.W - 1), (int)TerraMath.Clamp(Math.Floor(z), 0, land.H - 1));

        // lowShore(c): a level-2 cell with no bridge by open water that is not hidden
        bool LowShore(int c) => LowShore(land, lands, sites, c);
        internal static bool LowShore(LandShape land, Lands lands, Construction sites, int c)
        {
            if (c < 0 || land.Heights[c] != 2 || land.BridgeAt[c] != 0) return false;
            int i = c % land.W, j = c / land.W;
            foreach (var d in DIRS)
            {
                int x = i + d[0], y = j + d[1];
                if (land.Inb(x, y) && sites.WaterAt(land.Idx(x, y)) && !lands.Hidden(land.Idx(x, y))) return true;
            }
            return false;
        }

        // sdpCell(c): freeGround58, not water, the low shore, nobody within 1.8
        bool Cell(int c)
        {
            if (!(land.Heights[c] >= 2 && land.Obj[c] == 0 && land.Bld[c] == 0 && land.BridgeAt[c] == 0 && land.StairCell[c] == 0 && land.Rock[c] == 0 && !lands.Hidden(c))) return false;
            if (sites.WaterAt(c) || !LowShore(c) || !folk.IsShore(c)) return false;
            int i = c % land.W, j = c / land.W;
            return !folk.People.Exists(f => Math.Abs(f.X - i - .5) + Math.Abs(f.Z - j - .5) < 1.8);
        }

        // waterRot(c): toward the first water below, right, above or left of it; else a quarter turn from the cell's hash
        double WaterRot(int c) => WaterRot(land, sites, c);
        public static double WaterRot(LandShape land, Construction sites, int c)
        {
            int i = c % land.W, j = c / land.W;
            int[] di = { 0, 1, 0, -1 }, dj = { 1, 0, -1, 0 };
            double[] a = { 0, Math.PI / 2, Math.PI, -Math.PI / 2 };
            for (int q = 0; q < 4; q++)
            {
                int x = i + di[q], y = j + dj[q];
                if (land.Inb(x, y) && sites.WaterAt(land.Idx(x, y))) return a[q];
            }
            return Math.Floor(TerraMath.Hash(i + 5, j + 9) * 4 + .5) * Math.PI / 2;
        }

        // sdpLine's edge(s): from the bank s along the shore toward the water until the ground drops under the water
        double[] Edge(double cx, double cz, double ax, double az, double wx, double wz, double wl, double s)
        {
            double bx = cx + ax * s, bz = cz + az * s; int c0 = CellAt(bx, bz);
            if (sites.WaterAt(c0) || land.Obj[c0] != 0 || land.Bld[c0] != 0 || land.BridgeAt[c0] != 0 || lands.Hidden(c0)) return null;
            bool beach = land.ArtRevision >= 455;                // step U761: there the sand runs on into the cells of the water, to where the ground does go under it
            for (double d = -.3; d <= (beach ? 1.9 : .9); d += .015)
            {
                double x = bx + wx * d, z = bz + wz * d; int q = CellAt(x, z);
                if (!beach && sites.WaterAt(q) || land.StandY(x, z) < wl + .012) return d > -.25 ? new[] { x - wx * .012, z - wz * .012 } : null;
                if (land.Obj[q] != 0 || land.Bld[q] != 0 || land.BridgeAt[q] != 0) return null;
            }
            return null;
        }

        // sdpLine(c)
        Line MakeLine(int c)
        {
            double a = WaterRot(c), wx = Math.Sin(a), wz = Math.Cos(a), ax = Math.Cos(a), az = -Math.Sin(a), cx = c % land.W + .5, cz = c / land.W + .5, wl = WaterY();
            var L0 = new Line { Wx = wx, Wz = wz, Ax = ax, Az = az };
            for (double s = 0; s <= 1.3; s += .1) { var e = Edge(cx, cz, ax, az, wx, wz, wl, s); if (e == null) break; L0.P.Add(e); }
            for (double s = -.1; s >= -1.3; s -= .1) { var e = Edge(cx, cz, ax, az, wx, wz, wl, s); if (e == null) break; L0.P.Insert(0, e); }
            return L0.P.Count >= 9 ? L0 : null;
        }

        // sdpAt(u, d): along the edge, d up the bank
        public void At(double u, double d, out double x, out double z)
        {
            var P = L.P; int n = P.Count;
            u = TerraMath.Clamp(u, 0, n - 1.001);
            int i = (int)Math.Floor(u); double f = u - i;
            x = P[i][0] + (P[i + 1][0] - P[i][0]) * f - L.Wx * d;
            z = P[i][1] + (P[i + 1][1] - P[i][1]) * f - L.Wz * d;
        }

        // sdpStart(false)
        bool Start()
        {
            Why = "";
            if (On) { Why = "busy"; return false; }
            int ci = (int)Math.Floor(CamX()), cj = (int)Math.Floor(CamZ());
            var C = new List<int>();
            for (int j = cj - 8; j <= cj + 8; j++)
                for (int i = ci - 8; i <= ci + 8; i++)
                    if (land.Inb(i, j) && Cell(land.Idx(i, j))) C.Add(land.Idx(i, j));
            if (C.Count == 0) { Why = "noshore"; return false; }
            for (int q = 0; q < 24 && C.Count > 0; q++)
            {
                int r = (int)Math.Floor(Rand() * C.Count), c = C[r]; C.RemoveAt(r);
                double cx = c % land.W + .5, cz = c / land.W + .5;
                if (Project != null)
                {
                    var v = Project(cx + TerraMath.Wdx(cx, cz), land.StandY(cx, cz), cz + TerraMath.Wdz(cx, cz));
                    if (v[2] >= 1 || Math.Abs(v[0]) > .75 || Math.Abs(v[1]) > .7) continue;
                }
                var ln = MakeLine(c);
                if (ln == null) { Why = "noline"; continue; }
                double dx = CamPX() - CamX(), dz = CamPZ() - CamZ(), l = TerraMath.JsHypot(dx, dz);
                if (l == 0) l = 1;
                if (dx / l * ln.Wx + dz / l * ln.Wz < .2) { Why = "back"; continue; }
                if (ln.P.Count > 27) ln.P.RemoveRange(27, ln.P.Count - 27);
                On = true; Why = ""; St = "in"; U = 0; Dur = 2.5; L = ln; Uc = (ln.P.Count - 1) / 2.0; Dir = Rand() < .5 ? -1 : 1; Wt = 0; Flights = 0; Said = false; Ft = 22 + Rand() * 13; Nu = 0;
                N++;
                foreach (var b in B) { b.U = TerraMath.Clamp(Uc + b.Sl * Wide, 0, ln.P.Count - 1.001); b.D = .01 + b.Dd * .5; b.Air = true; }
                return true;
            }
            if (Why == "") Why = "offscreen";
            return false;
        }

        // sdpPeep(x, z, v)
        void Peep(double x, double z, double v) { if (TerraMath.JsHypot(x - CamX(), z - CamZ()) < 14 && CamDist() < 40) { this.Beep(3200 + Rand() * 700, .05, v, "sine", 3700); Peeps++; } }

        // sdpFly(next)
        void Fly(bool next)
        {
            St = "fly"; U = 0; Dur = 6; Flights++;
            int n = L.P.Count;
            Nu = next ? TerraMath.Clamp(Uc + (Rand() - .5) * 6, Last + 1, n - 2 - Last) : Uc;
            At(Uc, 0, out Sx, out Sz);
        }

        // updateSandpiper214(dt, t)
        Berths room;
        // step U889: in Glory's valley they keep further apart along the beach, as far as it is long enough (Wide), and turn back before the last of them is at its end (Last)
        double Wide => land.ArtRevision >= 455 ? TerraMath.Clamp((L.P.Count - 1) / 7.5, 1, 1.9) : 1;
        double Last => land.ArtRevision >= 455 ? Math.Min(2.65 * Wide, (L.P.Count - 2) / 2.0) : 2;
        public void Update(double dt, double t)
        {
            if (!On)
            {
                NBodies = NWings = NFoam = 0;
                if (!Want() || (Cool -= dt) > 0) return;
                Cool = Start() ? 150 + Rand() * 80 : 20;
                return;
            }
            var ln = L; var P = ln.P; int n = P.Count; double m = ReducedMotion ? 0 : 1, wl = WaterY();
            U += dt; double e = Math.Min(1, U / Dur);
            At(Uc, 0, out double cp0, out double cp1);
            bool near = TerraMath.JsHypot(cp0 - CamX(), cp1 - CamZ()) < 14 && CamDist() < 40;
            if (St != "out" && !Want()) { St = "out"; U = 0; Dur = 3; Sx = cp0; Sz = cp1; }
            // the wave: comes up .4 of the cycle, holds .15, recedes
            Wt += dt;
            double wv = (Wt % 3.5) / 3.5, off = wv < .4 ? .32 * (1 - Math.Sin(wv / .4 * Math.PI / 2)) : wv < .55 ? 0 : .16 * (wv - .55) / .45,
                   wk = wv < .4 ? TerraMath.SStep(.15, .4, wv) : wv < .55 ? 1 : 1 - TerraMath.SStep(.55, .8, wv);
            if (St == "feed")
            {
                double bu = Math.Sin(Wt * 1.7);
                Uc = TerraMath.Clamp(Uc + Dir * dt * (.3 + 2.4 * (bu > 0 ? bu * bu : 0)), Last, n - 1 - Last);
                if (Uc <= Last || Uc >= n - 1 - Last) Dir *= -1;
                bool scare = folk.People.Exists(f => TerraMath.JsHypot(f.X - cp0, f.Z - cp1) < 1);
                if (scare || U > Ft) { if (Flights >= 3 && !scare) { St = "out"; U = 0; Dur = 3; Sx = cp0; Sz = cp1; } else Fly(true); }
                if (!Said && near)
                {
                    Said = true;
                    if (ChronOnce != null && ChronOnce(CHRON) || ToastT == 0 || t - ToastT > 300) { ToastT = t; Toast?.Invoke(FEED_T, 3.2f); }
                }
                if (near && Rand() < dt * .6) { this.Beep(2700 + Rand() * 400, .04, .0025, "sine", 3000); Chirps++; }
            }
            else if (St == "fly")
            {
                if (near && Rand() < dt * 5) Peep(cp0, cp1, .004);
                if (e >= 1) { St = "feed"; U = 0; Ft = 22 + Rand() * 13; Uc = Nu; }
            }
            else if (St == "in")
            {
                if (e >= 1) { St = "feed"; U = 0; foreach (var b in B) b.Air = false; }
            }
            else if (St == "out")
            {
                if (near && Rand() < dt * 4) Peep(cp0, cp1, .003);
                if (e >= 1) { On = false; St = "off"; NBodies = NWings = NFoam = 0; return; }
            }
            int nb = 0, nw = 0; room ??= new Berths(land, N_BIRDS, .18, .085, false, .12);   // step U889
            for (int k = 0; k < N_BIRDS; k++)
            {
                var b = B[k];
                double x, y, z, rot = b.Rot, pitch = 0, roll = 0, sc = 1.4; bool air = false;
                if (St == "feed")
                {
                    double tu = TerraMath.Clamp(Uc + b.Sl * Wide, 0, n - 1.001), du = tu - b.U;
                    b.U += TerraMath.Clamp(du, -dt * 4, dt * 4) + (m != 0 ? Math.Sin(t * .7 + b.Ph) * dt * .15 : 0); b.U = TerraMath.Clamp(b.U, 0, n - 1.001);
                    double td = .004 + .06 * wk + b.Dd * .5, dd = td - b.D, md = TerraMath.Clamp(dd, -dt * .5, dt * .5); b.D += md;
                    At(b.U, b.D, out x, out z);
                    double vu = TerraMath.Clamp(du, -dt * 4, dt * 4) / Math.Max(dt, 1e-4) * .1, vx = ln.Ax * vu - ln.Wx * md / Math.Max(dt, 1e-4), vz = ln.Az * vu - ln.Wz * md / Math.Max(dt, 1e-4);
                    if (TerraMath.JsHypot(vx, vz) > .08) rot = Math.Atan2(vx, vz);
                    else { if ((b.Pk -= dt) <= 0) b.Pk = .6 + Rand() * 1.6; if (b.Pk < .25 && m != 0) pitch = .55 * Math.Sin(b.Pk / .25 * Math.PI); }
                    room.At(k, ref x, ref z, rot, true, TerraMath.JsHypot(vx, vz) > .08); y = land.StandY(x, z); if (TerraMath.JsHypot(vx, vz) > .3 && m != 0) y += Math.Abs(Math.Sin(t * 28 + b.Ph)) * .006;
                }
                else
                {
                    air = true;
                    if (St == "fly")
                    {
                        const double R = .9;
                        double phi = TerraMath.Clamp(e * 6.283 - k * .1, 0, 6.283), lu = Uc + (Nu - Uc) * (phi / 6.283);
                        At(lu, 0, out double b0, out double b1);
                        x = b0 + ln.Wx * R * (1 - Math.Cos(phi)) + ln.Ax * R * 1.2 * Math.Sin(phi) * Dir; z = b1 + ln.Wz * R * (1 - Math.Cos(phi)) + ln.Az * R * 1.2 * Math.Sin(phi) * Dir;
                        y = wl + .06 + .38 * Math.Sin(phi / 2) + (Wide > 1 ? ((k * 5) % 7) * .06 : ((k * 5) % 3) * .045);
                        x += (ln.Ax * ((k % 3) - 1) * .12 + ln.Wx * ((k % 2) - .5) * .1) * Wide; z += (ln.Az * ((k % 3) - 1) * .12 + ln.Wz * ((k % 2) - .5) * .1) * Wide;
                        double tx = ln.Wx * R * Math.Sin(phi) + ln.Ax * R * 1.2 * Math.Cos(phi) * Dir, tz = ln.Wz * R * Math.Sin(phi) + ln.Az * R * 1.2 * Math.Cos(phi) * Dir;
                        rot = Math.Atan2(tx, tz); roll = .75 * Math.Sin(phi * 2) * m; pitch = -.1;
                        if (phi >= 6.2) { b.U = TerraMath.Clamp(Nu + b.Sl * Wide, 0, n - 1.001); b.D = .01 + b.Dd * .5; }
                    }
                    else if (St == "in")
                    {
                        At(TerraMath.Clamp(Uc + b.Sl * Wide, 0, n - 1.001), .01 + b.Dd * .5, out double p0, out double p1);
                        double s0x = p0 + ln.Wx * 3.2 + ln.Ax * 1.5, s0z = p1 + ln.Wz * 3.2 + ln.Az * 1.5, ee = TerraMath.Clamp(e * 1.1 - k * .012, 0, 1), q = 1 - (1 - ee) * (1 - ee);
                        x = s0x + (p0 - s0x) * q; z = s0z + (p1 - s0z) * q; y = land.StandY(p0, p1) + (1 - q) * 1.1; rot = Math.Atan2(p0 - s0x, p1 - s0z);
                        if (ee >= 1) { air = false; b.U = TerraMath.Clamp(Uc + b.Sl * Wide, 0, n - 1.001); b.D = .01 + b.Dd * .5; }
                    }
                    else
                    {
                        At(TerraMath.Clamp(Uc + b.Sl * Wide, 0, n - 1.001), b.D, out double p0, out double p1);
                        double ee = TerraMath.Clamp(e * 1.1 - k * .012, 0, 1), q = ee * ee;
                        x = p0 + ln.Wx * 4 * q - ln.Ax * 2 * q; z = p1 + ln.Wz * 4 * q - ln.Az * 2 * q; y = land.StandY(p0, p1) + 1.5 * q;
                        rot = Math.Atan2(ln.Wx * 4 - ln.Ax * 2, ln.Wz * 4 - ln.Az * 2); sc = 1.4 * (1 - Math.Max(0, ee - .8) / .2); roll = .5 * Math.Sin(t * 3 + k) * m;
                    }
                }
                b.Rot = rot; b.X = x; b.Y = y; b.Z = z; b.Air = air;
                double s = Math.Max(.01, sc), px = x + TerraMath.Wdx(x, z), pz = z + TerraMath.Wdz(x, z);
                var o = BodyAt[nb++]; o[0] = px; o[1] = y; o[2] = pz; o[3] = pitch; o[4] = rot; o[5] = roll; o[6] = s;
                if (air)
                {
                    var w = WingAt[nw++]; w[0] = px; w[1] = y; w[2] = pz; w[3] = pitch; w[4] = rot; w[5] = roll;
                    w[6] = Math.Max(.01, sc * (m != 0 ? .3 + .7 * Math.Abs(Math.Sin(t * 34 + b.Ph)) : 1)); w[7] = sc;
                }
            }
            NBodies = nb; NWings = nw; room.Part(dt);
            // the foam line of the little wave
            int nf = 0; double op = wv < .1 ? wv / .1 : wv < .55 ? 1 : 1 - TerraMath.SStep(.55, .95, wv);
            if (St != "out" && op > .03)
                for (int i = 0; i < n; i++)
                {
                    double oo = off + .014 + .03 * Math.Sin(i * 1.9 + Wt * .4) * (off > .02 ? 1 : .3), x = P[i][0] + ln.Wx * oo, z = P[i][1] + ln.Wz * oo;
                    var f = FoamAt[nf++]; f[0] = x + TerraMath.Wdx(x, z); f[1] = Math.Max(wl, land.StandY(x, z)) + .004; f[2] = z + TerraMath.Wdz(x, z);
                    f[3] = Math.Atan2(ln.Ax, ln.Az) + Math.PI / 2; f[4] = Math.Max(.05, op);
                }
            NFoam = nf;
        }
    }
}
