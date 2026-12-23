// The cat and the butterfly (step U523), the prototype's updateCatfly167 in summer: by day (the evening short of .5), not in
// rain or a storm, with the camera closer than 36, every 40-80 s (15 s when no cat is free) the cat by the houses nearest the
// view (within 9) that stands still gets a brimstone butterfly. It flies in (2.6 s from 3 away), hovers round a point .6 in
// front of the cat, comes down and sits on the grass, its wings slowly opening and closing, and goes up when a pounce scares it
// or after 4-6 s, to hover again (up to two more tries, three in four times) or fly away. The cat (ctHunt) watches with its
// nose up, crouches while the butterfly sits (lower, the tail twitching, a wiggle in the last .6 s), pounces up to .9 onto its
// own ground, then sits and looks up. The first pounce near the view goes into the chronicle, with a message. Looks only: the
// chatter and the thump are not ported, nothing is saved. The butterfly lives in world coordinates (the cat's warped place).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class CbHunt
    {
        public string St = "watch";              // watch, crouch, pounce, look
        public double T, Dur, X0, Z0, Tx, Tz;
        public bool Chat;
    }

    public sealed class CatButterfly : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U631
        public const string CHRON = "catfly1";       // «Кошка впервые охотилась на бабочку»
        public const string SAY = "Кошка охотится на бабочку";
        public const double SCALE = 1.4;
        public Func<double> Rand;                    // Math.random
        public Func<double> Eve;                     // eve
        public Func<double> WetK;                    // weather.k in rain or a storm, else 0
        public Func<double> CamX, CamZ, CamDist;     // cam.tx, cam.tz, cam.dist
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        // CB
        public bool On, Said, Shown;
        public string St = "off", Why = "";
        public Cat Hunter;                  // CB.cat
        public double Cool = 30, T, U, Dur = 1, X, Y, Z, X0, Y0, Z0, Sx, Sy, Sz, Hx, Hz, Ex, Ey, Ez, Scare = -1, Ph, Yaw;
        public int Tries, N, Pounces, Says;
        public double DrawYaw, Wa;                   // this frame: the butterfly's turn and its wings' angle

        readonly LandShape land; readonly Lands lands; readonly Construction sites; readonly Cats cats;

        public CatButterfly(LandShape land, Lands lands, Construction sites, Cats cats, int seed = 167)
        {
            this.land = land; this.lands = lands; this.sites = sites; this.cats = cats;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        double Cx() => CamX != null ? CamX() : 0;
        double Cz() => CamZ != null ? CamZ() : 0;
        double Cd() => CamDist != null ? CamDist() : 99;
        int CellAt(double x, double z) => Guide.CellAt(land, x, z);
        bool NearCam(int c) => TerraMath.JsHypot(c % land.W + .5 - Cx(), c / land.W + .5 - Cz()) < 12 && Cd() < 40;

        // cbWant(), summer
        public bool Want() => (Eve != null ? Eve() : 0) < .5 && !((WetK != null ? WetK() : 0) > .2) && Cd() < 36;

        // cbLand(x, z)
        public bool Ground(double x, double z)
        {
            int c = CellAt(x, z);
            return land.Heights[c] >= 2 && land.Bld[c] == 0 && !sites.WaterAt(c) && !lands.Hidden(c);
        }

        // cbStart()
        public bool Start()
        {
            Why = "";
            double tx = Cx(), tz = Cz();
            var L = new List<Cat>();
            foreach (var c in cats.List)
                if (c.B != null && c.Ok && c.Grow > .9 && c.Hunt == null && !c.Yarn && TerraMath.JsHypot(c.Tx - c.X, c.Tz - c.Z) < .03 && TerraMath.JsHypot(c.X - tx, c.Z - tz) < 9)
                {
                    // a stable insertion by the distance to the view
                    double d = TerraMath.JsHypot(c.X - tx, c.Z - tz); int at = L.Count;
                    while (at > 0 && TerraMath.JsHypot(L[at - 1].X - tx, L[at - 1].Z - tz) > d) at--;
                    L.Insert(at, c);
                }
            if (L.Count == 0) { Why = "nocat"; return false; }
            var h = L[0];
            double cx = h.X + TerraMath.Wdx(h.X, h.Z), cz = h.Z + TerraMath.Wdz(h.X, h.Z), a = Rand() * 6.28;
            double hx = cx + Math.Sin(h.Rot) * .6, hz = cz + Math.Cos(h.Rot) * .6;
            if (!Ground(hx, hz))
            {
                hx = cx + Math.Sin(h.Rot + Math.PI) * .5; hz = cz + Math.Cos(h.Rot + Math.PI) * .5;
                if (!Ground(hx, hz)) { hx = cx; hz = cz; }
            }
            On = true; St = "in"; Hunter = h; T = 0; U = 0; Dur = 2.6;
            Sx = cx + Math.Sin(a) * 3; Sy = land.StandY(h.X, h.Z) + 1.1; Sz = cz + Math.Cos(a) * 3;
            Hx = hx; Hz = hz; Tries = 0; Scare = -1; Ph = Rand() * 6.28; Said = false;
            X = Sx; Y = Sy; Z = Sz; h.Hunt = new CbHunt(); N++;
            return true;
        }

        // cbHp(t): the point it hovers round
        void Hp(double t, out double x, out double y, out double z)
        {
            x = Hx + Math.Sin(t * 1.3 + Ph) * .18; z = Hz + Math.Cos(t * 1.1 + Ph) * .18;
            y = land.StandY(x, z) + .17 + .07 * Math.Sin(t * 2.1);
        }

        void Go(string st, double ex, double ey, double ez, double dur)
        {
            St = st; X0 = X; Y0 = Y; Z0 = Z; Ex = ex; Ey = ey; Ez = ez; U = 0; Dur = dur; T = 0;
        }

        void Away()
        {
            double a = Rand() * 6.28;
            Go("away", X + Math.Sin(a) * 4, Y + 1.4, Z + Math.Cos(a) * 4, 3);
        }

        // ctHunt(h, dt, t): the hunting cat's pose (lift, pitch, height, tail x, tail y, turn), null when it stops
        public double[] Hunt(Cat h, double dt, double t)
        {
            var q = h.Hunt;
            if (q == null || Hunter != h || !On) { h.Hunt = null; return null; }
            q.T += dt;
            double cx = h.X + TerraMath.Wdx(h.X, h.Z), cz = h.Z + TerraMath.Wdz(h.X, h.Z), bx = X - cx, bz = Z - cz;
            double up = Math.Min(1, Math.Max(0, Y - land.StandY(h.X, h.Z)) * 2.5);
            if (q.St == "watch")
            {
                Cats.TurnTo(h, bx, bz, dt * 4);
                if (St == "sit" && q.T > .8) { q.St = "crouch"; q.T = 0; q.Dur = 1.4 + Rand() * .8; q.Chat = false; }
                return new[] { 0, -.22 * up, 1, -.25, Math.Sin(t * 5 + h.Ph) * .5, 0 };
            }
            if (q.St == "crouch")
            {
                Cats.TurnTo(h, bx, bz, dt * 4);
                double k = Math.Min(1, q.T / .4), wig = q.T > q.Dur - .6 && !ReducedMotion ? Math.Sin(t * 26) * .07 : 0;
                if (!q.Chat && q.T > .5) { q.Chat = true; if (NearCam(CellAt(h.X, h.Z))) for (int i = 0; i < 3; i++) this.Beep(2600, .02, .002, "square", 2200, i * .07); }
                if (St != "sit") { q.St = "watch"; q.T = .5; }
                else if (q.T >= q.Dur)
                {
                    double wx = TerraMath.Wdx(h.X, h.Z), wz = TerraMath.Wdz(h.X, h.Z), tx = X - wx, tz = Z - wz;
                    double d = TerraMath.JsHypot(tx - h.X, tz - h.Z);
                    if (d > .9) { tx = h.X + (tx - h.X) / d * .9; tz = h.Z + (tz - h.Z) / d * .9; }
                    if (!cats.Land(CellAt(tx, tz), h.B))
                    {
                        tx = h.X + (tx - h.X) * .4; tz = h.Z + (tz - h.Z) * .4;
                        if (!cats.Land(CellAt(tx, tz), h.B)) { tx = h.X; tz = h.Z; }
                    }
                    q.St = "pounce"; q.T = 0; q.X0 = h.X; q.Z0 = h.Z; q.Tx = tx; q.Tz = tz; Scare = .12; Pounces++;
                    if (!Said && NearCam(CellAt(h.X, h.Z)))
                    {
                        Said = true;
                        if (ChronOnce == null || ChronOnce(CHRON)) { Says++; Toast?.Invoke(SAY, 3f); }
                    }
                }
                return new[] { 0, .06 * k, 1 - .22 * k, .15, Math.Sin(t * 15 + h.Ph) * .7 * (ReducedMotion ? .3 : 1), wig };
            }
            if (q.St == "pounce")
            {
                double e = Math.Min(1, q.T / .45), s3 = e * e * (3 - 2 * e);
                h.X = q.X0 + (q.Tx - q.X0) * s3; h.Z = q.Z0 + (q.Tz - q.Z0) * s3;
                if (e >= 1) { h.Tx = h.X; h.Tz = h.Z; q.St = "look"; q.T = 0; if (NearCam(CellAt(h.X, h.Z))) this.Beep(150, .07, .01, "sine", 90); }
                return new[] { Math.Sin(Math.PI * e) * .13, -.35 * (1 - e) + .12 * e, 1 - .1 * Math.Sin(Math.PI * e), .9, 0, 0 };
            }
            if (q.St == "look")
            {
                Cats.TurnTo(h, bx, bz, dt * 3);
                if (q.T > 1.6)
                {
                    if ((St == "hover" || St == "up") && Tries < 2) { q.St = "watch"; q.T = 0; }
                    else
                    {
                        h.Hunt = null; h.Wait = 3 + Rand() * 3;
                        if (St != "away") Away();
                        Hunter = null;
                        return new[] { 0, 0, 1, -.35, .7, 0 };
                    }
                }
                return new[] { 0, -.25 * up, 1, -.3, Math.Sin(t * 3 + h.Ph) * .5, 0 };
            }
            return null;
        }

        // updateCatfly167(dt, t), after the cats
        public void Update(double dt, double t)
        {
            if (!On)
            {
                Shown = false;
                if (Want() && (Cool -= dt) <= 0) Cool = Start() ? 40 + Rand() * 40 : 15;
                return;
            }
            var h = Hunter;
            if (h != null && (!h.Ok || h.B == null || !cats.List.Contains(h))) { h.Hunt = null; Hunter = null; if (St != "away") Away(); }
            if (!Want() && St != "away") { if (Hunter != null) { Hunter.Hunt = null; Hunter = null; } Away(); }
            T += dt;
            double px = X, pz = Z, wa = .4 + .9 * Math.Abs(Math.Sin(t * 22 + Ph));
            if (St == "in")
            {
                U += dt / Dur;
                double e = Math.Min(1, U), s3 = e * e * (3 - 2 * e);
                Hp(t, out double hx, out double hy, out double hz);
                X = Sx + (hx - Sx) * s3; Y = Sy + (hy - Sy) * s3 + Math.Sin(t * 9) * .04 * (1 - e); Z = Sz + (hz - Sz) * s3;
                if (e >= 1) { St = "hover"; T = 0; Dur = 2.5 + Rand() * 1.5; }
            }
            else if (St == "hover")
            {
                Hp(t, out X, out Y, out Z);
                if (T > Dur)
                {
                    double lx = Hx + (Rand() - .5) * .3, lz = Hz + (Rand() - .5) * .3;
                    if (!Ground(lx, lz)) { lx = Hx; lz = Hz; }
                    Go("down", lx, land.StandY(lx, lz) + .02, lz, .7);
                }
            }
            else if (St == "down" || St == "up" || St == "away")
            {
                U += dt / Dur;
                double e = Math.Min(1, U), s3 = e * e * (3 - 2 * e);
                X = X0 + (Ex - X0) * s3; Y = Y0 + (Ey - Y0) * s3 + Math.Sin(t * 10) * .02 * (1 - e); Z = Z0 + (Ez - Z0) * s3;
                if (e >= 1)
                {
                    if (St == "down") { St = "sit"; T = 0; Dur = 4 + Rand() * 2; Scare = -1; }
                    else if (St == "up")
                    {
                        if (Hunter != null && Tries < 2 && Rand() < .75) { Tries++; Hx = X; Hz = Z; St = "hover"; T = 0; Dur = 2 + Rand() * 1.5; }
                        else Away();
                    }
                    else
                    {
                        On = false; St = "off"; Cool = 40 + Rand() * 40;
                        if (Hunter != null) { Hunter.Hunt = null; Hunter = null; }
                        Shown = false;
                        return;
                    }
                }
            }
            else if (St == "sit")
            {
                wa = .15 + 1.15 * (.5 + .5 * Math.Sin(t * 2.4 + Ph));
                bool off = false;
                if (Scare >= 0) { Scare -= dt; if (Scare <= 0) off = true; }
                if (off || T > Dur && !(Hunter != null && Hunter.Hunt != null && Hunter.Hunt.St == "crouch"))
                {
                    double a = Rand() * 6.28, ux = X + Math.Sin(a) * .3, uz = Z + Math.Cos(a) * .3;
                    if (!Ground(ux, uz)) { ux = X; uz = Z; }
                    Go("up", ux, land.StandY(ux, uz) + .5, uz, .6);
                    Scare = -1;
                }
            }
            double mx = X - px, mz = Z - pz;
            if (TerraMath.JsHypot(mx, mz) > 1e-4) Yaw = Math.Atan2(mx, mz);
            DrawYaw = Yaw + (St == "sit" ? 0 : Math.Sin(t * 3 + Ph) * .4);
            Wa = wa; Shown = true;
        }
    }
}
