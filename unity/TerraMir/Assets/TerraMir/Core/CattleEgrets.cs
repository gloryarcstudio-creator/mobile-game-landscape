// Cattle egrets with the elephants (step U377), the prototype's updateEgr495 (EGR, EGR_SL, egrPt, egrOkPt, egrSlot, egrBack, egrTgt,
// egrFly, egrInit, egrSwap): shown whenever the elephants are (their fade). Four egrets (white, buff on the crown, breast and back,
// an orange bill, yellow-olive legs): one rides on the cow's back (her body's point (-.04, .5, 0), following her tilt), three walk by
// her feet at slots in her frame (forward, side; each slot has options, kept while still good: the elephants' ground, above the
// water, .32 from the calf and .26 from the other egrets' spots). They walk (.3–.55 a second) to keep up, fly when more than 1
// behind or when the next step would be in the water, and peck every 1.2–3 s. Every 14–22 s (or on Swap()) the rider flies down to
// a ground slot and the egret nearest the cow flies up onto her back. When she showers, all flutter up for 1.8 s and land back.
// The chronicle and a message on the first flutter seen near. Looks only.
using System;

namespace TerraMir.Core
{
    public sealed class CattleEgrets
    {
        public const string CHRON = "egr495";       // «За слонихой на Тёплой земле ходили египетские цапли и ловили вспугнутых насекомых, а одна каталась у неё на спине; когда слониха окатила себя водой, все цапли разом вспорхнули»
        public const string SEEN_T = "Цапли вспорхнули со слонихи!";
        public const int N = 4;                     // EGR_N
        public const double SIZE = 1.7;             // EGR_S
        public const int BACK = -1;                 // the slot 'back'
        public static readonly double[][][] SL = {  // EGR_SL: each ground slot's options [forward, side]
            new[] { new[] { .52, -.4 }, new[] { .52, .4 }, new[] { .18, -.6 }, new[] { .18, .6 } },
            new[] { new[] { -.08, -.6 }, new[] { -.08, .6 }, new[] { -.34, -.66 } },
            new[] { new[] { -.6, -.45 }, new[] { -.6, .45 }, new[] { -.86, 0.0 } } };
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.egrHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public enum Doing { Ride, Walk, Fly, Flut }
        public sealed class Egret
        {
            public int Q, Slot, Oi; public double X, Y, Z, H, Rh, Rt = 3, U, Dur = 1, Pk, Pu, Wph, Tx, Tz, Ox, Oz; public bool Mv, HasT; public Doing St, Go; public bool HasGo; public double[] Fr;
        }

        // EGR
        public bool Init, Said;
        public int Site = -1, Lsp = -1, Swaps, Flutters, Pecks, Flights, Wet;
        public double Sw = 16, Bx, By, Bz, MaxRide, MaxD, Tt;
        public Egret[] F = new Egret[0];
        // drawn while Shown: the egrets at BirdAt [x, y, z, turn about y, about z, about x, size] (Euler YZX); NWing wings on egret
        // WingOf[k], moved (0, .085, WingZ[k]) and turned WingA[k] about x
        public bool Shown;
        public int NBird, NWing;
        public readonly double[][] BirdAt = new double[N][];
        public readonly int[] WingOf = new int[2 * N];
        public readonly double[] WingZ = new double[2 * N], WingA = new double[2 * N];
        readonly LandShape land; readonly Lands lands; readonly Elephants ele;

        public CattleEgrets(LandShape land, Lands lands, Elephants ele, int seed = 495)
        {
            this.land = land; this.lands = lands; this.ele = ele;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) BirdAt[k] = new double[7];
        }

        // egrPt(o): the cow's frame point o [forward, side] on the ground
        double[] Pt(double[] o)
        {
            var M = ele.M; double c = Math.Cos(M.H), sn = Math.Sin(M.H);
            return new[] { M.X + c * o[0] - sn * o[1], M.Z + sn * o[0] + c * o[1] };
        }

        // egrOkPt(F, p)
        bool OkPt(Egret f, double[] p)
        {
            var C = ele.C;
            if (!ele.Ground(p[0], p[1]) || land.Underfoot(p[0], p[1]) < LandShape.WATER + .03 || TerraMath.JsHypot(p[0] - C.X, p[1] - C.Z) < .32) return false;
            foreach (var g in F) if (g != f && g.Slot != BACK && g.HasT && TerraMath.JsHypot(g.Tx - p[0], g.Tz - p[1]) < .26) return false;
            return true;
        }

        // egrSlot(F): keep the slot's option while good, else the first good one
        void Slot(Egret f)
        {
            var O = SL[f.Slot]; var p = Pt(O[f.Oi]);
            if (OkPt(f, p)) { f.Tx = p[0]; f.Tz = p[1]; f.HasT = true; return; }
            for (int i = 0; i < O.Length; i++) { p = Pt(O[i]); if (OkPt(f, p)) { f.Oi = i; f.Tx = p[0]; f.Tz = p[1]; f.HasT = true; return; } }
            if (!f.HasT) { f.Tx = f.X; f.Tz = f.Z; f.HasT = true; }
        }

        // egrBack(): the rider's spot, (-.04, .5, 0) through the cow's matrix (three.js's compose of Euler YXZ (0, -heading, -tilt))
        void BackSpot()
        {
            var M = ele.M; double s = M.S * ele.K, px = M.X + TerraMath.Wdx(M.X, M.Z) * .3, py = M.Y != 0 && !double.IsNaN(M.Y) ? M.Y : land.StandY(M.X, M.Z), pz = M.Z + TerraMath.Wdz(M.X, M.Z) * .3;
            var q = new double[4]; Glider.Euler(0, -M.H, -M.Tilt, q);
            double x = q[0], y = q[1], z = q[2], w = q[3], x2 = x + x, y2 = y + y, z2 = z + z, xx = x * x2, xy = x * y2, xz = x * z2, yy = y * y2, yz = y * z2, zz = z * z2, wx = w * x2, wy = w * y2, wz = w * z2;
            double e0 = (1 - (yy + zz)) * s, e1 = (xy + wz) * s, e2 = (xz - wy) * s, e4 = (xy - wz) * s, e5 = (1 - (xx + zz)) * s, e6 = (yz + wx) * s, e8 = (xz + wy) * s, e9 = (yz - wx) * s, e10 = (1 - (xx + yy)) * s;
            Bx = e0 * -.04 + e4 * .5 + e8 * 0 + px; By = e1 * -.04 + e5 * .5 + e9 * 0 + py; Bz = e2 * -.04 + e6 * .5 + e10 * 0 + pz;
        }

        // egrTgt(F)
        double[] Tgt(Egret f) => f.Slot == BACK ? new[] { Bx, By, Bz } : new[] { f.Tx, land.Underfoot(f.Tx, f.Tz), f.Tz };

        // egrFly(F, go)
        void Fly(Egret f, Doing go)
        {
            f.St = Doing.Fly; f.Go = go; f.HasGo = true; f.U = 0; f.Fr = new[] { f.X, f.Y, f.Z };
            var T = Tgt(f); f.Dur = Math.Max(.6, Math.Min(1.4, TerraMath.JsHypot(T[0] - f.X, T[2] - f.Z) / 1.2)); f.Pu = 0; Flights++;
        }

        // egrInit()
        void Start()
        {
            F = new Egret[N]; BackSpot();
            for (int q = 0; q < N; q++)
                F[q] = new Egret { Q = q, Slot = q != 0 ? q - 1 : BACK, Oi = 0, H = ele.M.H, Rh = 0, Rt = 3, St = q != 0 ? Doing.Walk : Doing.Ride, U = 0, Dur = 1, Pk = 1 + q * .7, Pu = 0, Wph = q };
            foreach (var f in F) { if (f.Slot != BACK) Slot(f); var T = Tgt(f); f.X = T[0]; f.Y = T[1]; f.Z = T[2]; }
            Init = true; Site = ele.Sites; Sw = 14 + Rand() * 8; Lsp = ele.Sprays;
        }

        // egrSwap() (G.egrSwap): false with no egrets («Нет цапель»), some in the air («Цапли в полёте») or no rider («Никто не едет»)
        public bool Swap()
        {
            if (!Init) return false;
            foreach (var f in F) if (f.St != Doing.Walk && f.St != Doing.Ride) return false;
            Egret R = null; foreach (var f in F) if (f.Slot == BACK) { R = f; break; }
            if (R == null) return false;
            var M = ele.M; Egret G = null; double gd = 1e9;
            foreach (var f in F) { if (f == R) continue; double dd = TerraMath.JsHypot(f.X - M.X, f.Z - M.Z); if (dd < gd) { gd = dd; G = f; } }
            R.Slot = G.Slot; R.Oi = G.Oi; R.Tx = G.Tx; R.Tz = G.Tz; R.HasT = G.HasT; G.Slot = BACK; G.HasT = false;
            Fly(R, Doing.Walk); Fly(G, Doing.Ride); Swaps++; Sw = 14 + Rand() * 8;
            return true;
        }

        static double Wrap(double a) => Math.Atan2(Math.Sin(a), Math.Cos(a));

        void Blank() { Shown = false; NBird = NWing = 0; }

        // updateEgr495(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(7) || !ele.Init) { if (Init) Init = false; Blank(); return; }
            if (!(ele.K > 0)) { Blank(); return; }
            if (!Init || Site != ele.Sites) Start();
            double K = ele.K; var M = ele.M;
            bool near = CamDist() < 24 && TerraMath.JsHypot(M.X - CamX(), M.Z - CamZ()) < 10;
            BackSpot();
            if (!Hold)
            {
                Tt += d;
                if (ele.St == Elephants.Doing.Spray && ele.T < 2.2 && Lsp != ele.Sprays)
                {
                    Lsp = ele.Sprays; int n = 0;
                    foreach (var f in F)
                    {
                        if (f.St == Doing.Fly || f.St == Doing.Flut) continue;
                        f.Go = f.St; f.HasGo = true; f.St = Doing.Flut; f.U = 0; f.Fr = new[] { f.X, f.Y, f.Z };
                        double dx = f.X - M.X, dz = f.Z - M.Z, L = TerraMath.JsHypot(dx, dz);
                        if (f.Slot == BACK || L < .05) { f.Ox = -Math.Sin(M.H); f.Oz = Math.Cos(M.H); } else { f.Ox = dx / L; f.Oz = dz / L; }
                        n++;
                    }
                    if (n != 0)
                    {
                        Flutters++;
                        if (!Said && near && K > .5) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                    }
                }
                if (ele.St != Elephants.Doing.Spray && Array.TrueForAll(F, f => f.St == Doing.Walk || f.St == Doing.Ride) && (Sw -= d) <= 0) Swap();
                foreach (var f in F)
                {
                    if (f.Slot != BACK && f.St != Doing.Fly) Slot(f);
                    else if (f.Slot != BACK && f.St == Doing.Fly && !f.HasT) Slot(f);
                    if (f.Pu > 0) f.Pu = Math.Max(0, f.Pu - d);
                    if (f.St == Doing.Ride)
                    {
                        f.X = Bx; f.Y = By; f.Z = Bz;
                        if ((f.Rt -= d) <= 0) { f.Rt = 2 + Rand() * 3; f.Rh = (Rand() - .5) * 2.4; }
                        double dh = Wrap(M.H + f.Rh - f.H); f.H += dh * Math.Min(1, d * 3);
                        if ((f.Pk -= d) <= 0) { f.Pk = 1.5 + Rand() * 2.5; f.Pu = .3; Pecks++; }
                    }
                    else if (f.St == Doing.Walk)
                    {
                        var T = Tgt(f); double dx = T[0] - f.X, dz = T[2] - f.Z, L = TerraMath.JsHypot(dx, dz);
                        if (L > 1) Fly(f, Doing.Walk);
                        else
                        {
                            if (L > .04)
                            {
                                double v = Math.Min(L, (L > .3 ? .55 : .3) * d), nx = f.X + dx / L * v, nz = f.Z + dz / L * v;
                                if (land.Underfoot(nx, nz) < LandShape.WATER + .03) { Fly(f, Doing.Walk); continue; }
                                f.X = nx; f.Z = nz; double dh = Wrap(Math.Atan2(dz, dx) - f.H); f.H += dh * Math.Min(1, d * 8); f.Wph += v * 40; f.Mv = true;
                            }
                            else { f.Mv = false; double dh = Wrap(M.H - f.H); f.H += dh * Math.Min(1, d * 1.5); }
                            f.Y = land.Underfoot(f.X, f.Z); if (f.Y < LandShape.WATER + .01) Wet++;
                            if (L < .3 && (f.Pk -= d) <= 0) { f.Pk = 1.2 + Rand() * 1.8; f.Pu = .3; Pecks++; }
                            MaxD = Math.Max(MaxD, TerraMath.JsHypot(f.X - M.X, f.Z - M.Z));
                        }
                    }
                    else if (f.St == Doing.Fly)
                    {
                        f.U = Math.Min(1, f.U + d / f.Dur); double g = f.U, e = g * g * (3 - 2 * g); var T = Tgt(f);
                        f.X = f.Fr[0] + (T[0] - f.Fr[0]) * e; f.Z = f.Fr[2] + (T[2] - f.Fr[2]) * e; f.Y = f.Fr[1] + (T[1] - f.Fr[1]) * e + .3 * 4 * g * (1 - g); f.Wph += d * 18;
                        double hx = T[0] - f.Fr[0], hz = T[2] - f.Fr[2]; if (TerraMath.JsHypot(hx, hz) > .05) f.H = Math.Atan2(hz, hx);
                        if (g >= 1) { f.X = T[0]; f.Y = T[1]; f.Z = T[2]; f.St = f.Go; f.HasGo = false; f.Pk = .8 + Rand(); }
                    }
                    else if (f.St == Doing.Flut)
                    {
                        f.U = Math.Min(1, f.U + d / 1.8); double g = f.U, e = g * g * (3 - 2 * g), w = Math.Sin(Math.PI * g); var T = Tgt(f);
                        f.X = f.Fr[0] + (T[0] - f.Fr[0]) * e + f.Ox * .25 * w; f.Z = f.Fr[2] + (T[2] - f.Fr[2]) * e + f.Oz * .25 * w; f.Y = f.Fr[1] + (T[1] - f.Fr[1]) * e + .32 * w; f.Wph += d * 20;
                        if (g >= 1) { f.X = T[0]; f.Y = T[1]; f.Z = T[2]; f.St = f.Go; f.HasGo = false; }
                    }
                    if (f.St == Doing.Ride) MaxRide = Math.Max(MaxRide, TerraMath.JsHypot(f.X - Bx, f.Y - By, f.Z - Bz));
                }
            }
            Shown = true;
            int nb = 0, nw = 0;
            foreach (var f in F)
            {
                bool fl = f.St == Doing.Fly || f.St == Doing.Flut;
                double pitch = f.Pu > 0 ? .7 * Math.Sin(Math.PI * (1 - f.Pu / .3)) : (fl ? -.12 : (f.Mv ? .06 * Math.Sin(f.Wph * 2) : 0));
                var o = BirdAt[nb]; o[0] = f.X; o[1] = f.Y; o[2] = f.Z; o[3] = -f.H; o[4] = -pitch; o[5] = 0; o[6] = K * SIZE;
                if (fl)
                {
                    double ph = .45 + .65 * Math.Sin(f.Wph);
                    WingOf[nw] = nb; WingZ[nw] = .018; WingA[nw] = -ph; nw++;
                    WingOf[nw] = nb; WingZ[nw] = -.018; WingA[nw] = Math.PI + ph; nw++;
                }
                nb++;
            }
            NBird = nb; NWing = nw;
        }
    }
}
