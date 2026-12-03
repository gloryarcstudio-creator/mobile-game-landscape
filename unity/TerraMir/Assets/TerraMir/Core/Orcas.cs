// Orcas off the southern lands (step U268), the prototype's updateKas367 (KAS, kasSpot, kasStart, kasEnd, kasBlow), looks and sound
// only: while the Far land or the Bird Island is open, the view south of row PH2 + 1, before the evening (eve under .75), no rain or
// storm over .3, the camera within 46 and no dolphins out. Every 80 to 140 s (the first after 30; another try 12 s after a failed one)
// it looks within 12 of the view, on the screen, for a straight run of open sea 10 to 16 long (the dolphins' sea along it and .9 to
// its left), the longest of 8 headings. A bull (1.6 times, the fin .5), a cow (1.45, the lower fin bent back) and a calf (.95) at her
// side swim .75 a second with their backs just under the water. Every 3.5 to 5.5 s each rolls up for 1.6 s (the calf just after its
// mother) and blows a spout. Once a pass the bull or the cow spy-hops: stops, rises nose up until its head is out (1.1 s), turns its
// white chin toward the view, holds 2.6 s and sinks back. They rise from the deep at the start of the run and sink at its end; they
// leave when the camera goes past 60 or the view 30 from the run's middle. The chronicle and a message on the first blow near the
// view. Nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Orcas
    {
        public const string CHRON = "kas367";       // «У южных земель проплыла семья касаток»
        public const string SEEN_T = "Мимо проплывают касатки: высокий плавник самца видно издалека";
        public const string SPY_T = "Касатка высунула голову из воды и огляделась";
        public const int N = 3;
        public const double V = .75;
        static readonly double[][] D = { new[] { 1.6, .31, .25, .25, 0 }, new[] { 1.45, .17, .55, -.35, .7 }, new[] { .95, .13, .3, -.75, 1.1 } };   // size, fin, lean, side, lag
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve = () => 0, WetK = () => 0, Winter = () => 0;   // eve; weather.k while it rains or storms, else 0; seasonK.winter
        public Func<double> WaterY = () => LandShape.WATER;   // water.position.y
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30, CamYaw = () => 0, CamPitch = () => .72;
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public Func<bool> DolphinsOut = () => false;   // dlpPod
        public Action<double, double> Ripple;       // ripple(x, z)
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public sealed class Run { public double X0, Z0, Dx, Dz, L; }
        public sealed class Orca
        {
            public int K; public double S, Fin, Lean, Lat, Sv, U = -1, Cyc, Sp = -1, X, Z, Y = -9, Ry, Pitch, Bx, Bz; public bool Wet = true;
            public bool Spy; public double SpyT, SpyA;
        }

        // KAS
        public string St = "off", Why = "";
        public double Cool = 30, T, SpyTop = -9, SpyK, SpyAt = -1;
        public int Count, Blows, Surf, Spies, Dry, SpyW;
        public bool Hold, Said;
        public Run P;
        public readonly List<Orca> O = new List<Orca>();
        // drawn while Drawn: orca k while Shown[k] at At[k] [x, y, z (warped), turn about y, then pitch about x, size, lean, fin] (its fin
        // on it at (0, .07, -.02), leaning back by the lean, its height times fin); its spout while SpoutShown[k] at SpoutAt[k] [x, y, z,
        // scale x, y, z]
        public bool Drawn;
        public readonly bool[] Shown = new bool[N], SpoutShown = new bool[N];
        public readonly double[][] At = new double[N][], SpoutAt = new double[N][];
        readonly LandShape land; readonly Lands lands; readonly Construction sites;

        public Orcas(LandShape land, Lands lands, Construction sites, int seed = 367)
        {
            this.land = land; this.lands = lands; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) { At[k] = new double[8]; SpoutAt[k] = new double[6]; }
        }

        bool Open() => lands.LandOpen(5) || lands.LandOpen(6);

        // kasOk()
        public bool Ok() => Open() && CamZ() > Albatross.PH2 + 1 && Eve() < .75 && Winter() < .3 && !(WetK() > .3) && CamDist() < 46 && !DolphinsOut();

        // dlpWet(x, z): the cell and the eight round it are water out of the fog, away from the map's edge
        public static bool Wet(LandShape land, Lands lands, Construction sites, double x, double z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            if (i < 1 || j < 1 || i > land.W - 2 || j > land.H - 2) return false;
            for (int b = -1; b <= 1; b++)
                for (int a = -1; a <= 1; a++)
                {
                    int c = land.Idx(i + a, j + b);
                    if (!sites.WaterAt(c) || lands.Hidden(c)) return false;
                }
            return true;
        }

        // kasSpot(): a straight run of open sea 10 to 16 long through a sea point within 12 of the view, on the screen (null when none)
        public static Run Spot(LandShape land, Lands lands, Construction sites, double cx, double cz, double wl, Func<double, double, double, double[]> project, Func<double> rand)
        {
            for (int q = 0; q < 50; q++)
            {
                double a = rand() * 6.283, d = rand() * 12, x = cx + Math.Sin(a) * d, z = cz + Math.Cos(a) * d;
                if (!Wet(land, lands, sites, x, z)) continue;
                if (project != null)
                {
                    var v = project(x, wl, z);
                    if (v[2] >= 1 || Math.Abs(v[0]) > .7 || Math.Abs(v[1]) > .6) continue;
                }
                if (!sites.OpenWater(land.Idx((int)Math.Floor(x), (int)Math.Floor(z)))) continue;
                Run best = null; double h0 = rand() * 6.283;
                for (int r = 0; r < 8; r++)
                {
                    double h = h0 + r * .785, dx = Math.Sin(h), dz = Math.Cos(h), f = 0, bk = 0;
                    bool Along(double t) => Wet(land, lands, sites, x + dx * t, z + dz * t) && Wet(land, lands, sites, x + dx * t + dz * .9, z + dz * t - dx * .9);
                    while (f < 8 && Along(f + .5)) f += .5;
                    while (bk < 8 && Along(-bk - .5)) bk += .5;
                    if (f + bk >= 10 && (best == null || f + bk > best.L)) best = new Run { X0 = x - dx * bk, Z0 = z - dz * bk, Dx = dx, Dz = dz, L = f + bk };
                }
                if (best != null) return best;
            }
            return null;
        }

        // kasStart()
        public bool Start()
        {
            Why = "";
            if (St != "off") { Why = "busy"; return false; }
            if (!Open()) { Why = "closed"; return false; }
            var p = Spot(land, lands, sites, CamX(), CamZ(), WaterY(), Project, Rand);
            if (p == null) { Why = "nosea"; return false; }
            St = "on"; T = 0; P = p; Said = false; SpyAt = p.L * (.35 + Rand() * .25); SpyW = Rand() < .6 ? 0 : 1;
            Count++; O.Clear();
            for (int k = 0; k < N; k++)
            {
                var g = D[k];
                O.Add(new Orca { K = k, S = g[0], Fin = g[1], Lean = g[2], Lat = g[3], Sv = -g[4], U = -1, Cyc = k == 2 ? 99 : 1.5 + k * 1.3 + Rand(), Sp = -1, Y = -9, Ry = Math.Atan2(p.Dx, p.Dz), Wet = true });
            }
            return true;
        }

        // kasEnd()
        public void End()
        {
            St = "off"; Cool = 80 + Rand() * 60; Hold = false; Drawn = false;
            for (int k = 0; k < N; k++) Shown[k] = SpoutShown[k] = false;
        }

        // kasBlow(q, near)
        void Blow(Orca q, bool near)
        {
            q.Sp = 0; Blows++; Ripple?.Invoke(q.X, q.Z);
            if (near)
            {
                Tone?.Invoke(150, .4, .012, "sawtooth", 70, 0); Tone?.Invoke(900, .25, .003, "triangle", 500, 0);
                if (!Said) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
            }
        }

        // updateKas367(dt, t)
        public void Update(double dt, double t)
        {
            if (St == "off") { if ((Cool -= dt) <= 0) { Cool = 12; if (Ok() && Start()) Cool = 0; } return; }
            var p = P; double mx = p.X0 + p.Dx * p.L * .5, mz = p.Z0 + p.Dz * p.L * .5;
            if (TerraMath.JsHypot(CamX() - mx, CamZ() - mz) > 30 || CamDist() > 60) { End(); return; }
            double h = Hold ? 0 : dt, wl = WaterY(), ry0 = Math.Atan2(p.Dx, p.Dz), m = ReducedMotion ? 0 : 1;
            bool near = TerraMath.JsHypot(CamX() - mx, CamZ() - mz) < 18 && CamDist() < 42;
            T += h;
            double cx = CamX() + Math.Sin(CamYaw()) * CamDist() * Math.Cos(CamPitch()), cz = CamZ() + Math.Cos(CamYaw()) * CamDist() * Math.Cos(CamPitch());
            bool all = true;
            for (int i = 0; i < O.Count; i++)
            {
                var q = O[i];
                if (!q.Spy && !(q.K == 2 && O[1].Spy)) q.Sv += h * V;
                if (q.Sv < p.L + .5) all = false;
                double sc = Math.Max(-1, Math.Min(p.L + 1, q.Sv));
                q.X = p.X0 + p.Dx * sc + p.Dz * q.Lat; q.Z = p.Z0 + p.Dz * sc - p.Dx * q.Lat;
                double e = Math.Max(0, Math.Min(Math.Min(1, q.Sv / 1.5), (p.L - q.Sv) / 1.5));
                double y = wl - .38 - (1 - e) * .7 + .012 * Math.Sin(t * 1.3 + i * 2) * m, pitch = 0, ry = ry0;
                int qi = (int)Math.Floor(q.X), qj = (int)Math.Floor(q.Z);
                q.Wet = land.Inb(qi, qj) && sites.WaterAt(land.Idx(qi, qj));
                if (!q.Wet && e > 0) Dry++;
                // the spy-hop (the bull or the cow, once a pass)
                if (!q.Spy && q.K == SpyW && SpyAt >= 0 && q.Sv >= SpyAt && q.U < 0 && e >= 1)
                {
                    SpyAt = -1; q.Spy = true; q.SpyT = 0; q.SpyA = Math.Atan2(cx - q.X, cz - q.Z); Spies++; Ripple?.Invoke(q.X, q.Z);
                    if (near) { Tone?.Invoke(1250, .45, .008, "sine", 2100, 0); Toast?.Invoke(SPY_T, 2.8f); }
                }
                if (q.Spy)
                {
                    double st = q.SpyT += h, k = st < 1.1 ? TerraMath.SStep(0, 1, st / 1.1) : st < 3.7 ? 1 : 1 - TerraMath.SStep(0, 1, (st - 3.7) / 1.1);
                    double da = q.SpyA - ry0;
                    while (da > Math.PI) da -= 2 * Math.PI;
                    while (da < -Math.PI) da += 2 * Math.PI;
                    pitch = -1.35 * k; y = wl - .38 + .237 * k + .015 * Math.Sin(st * 2.4) * k * m;
                    ry = ry0 + da * Math.Min(1, Math.Max(0, (st - .6) / 1.8)) * (st < 3.7 ? 1 : k); SpyK = k;
                    SpyTop = Math.Max(SpyTop, y + .36 * q.S * Math.Sin(-pitch) - wl);
                    if (st >= 4.8) { q.Spy = false; SpyK = 0; Ripple?.Invoke(q.X, q.Z); q.Cyc = 1.5; }
                }
                else
                {
                    if (q.U < 0 && e >= 1 && q.K != 2 && (q.Cyc -= h) <= 0)
                    {
                        q.U = 0;
                        if (q.K == 1 && O.Count > 2 && O[2].U < 0) O[2].Cyc = .35;
                    }
                    if (q.K == 2 && q.U < 0 && e >= 1 && (q.Cyc -= h) <= 0) { q.U = 0; q.Cyc = 99; }
                    if (q.U >= 0)
                    {
                        double u0 = q.U; q.U += h / 1.6;
                        if (u0 < .3 && q.U >= .3) Blow(q, near);
                        if (q.U >= 1) { q.U = -1; q.Cyc = q.K == 2 ? 99 : 3.5 + Rand() * 2; Surf++; }
                        else { y += Math.Sin(Math.PI * q.U) * .4; pitch = -Math.Atan2(.4 * Math.PI * Math.Cos(Math.PI * q.U) / 1.6, V) * .7; }
                    }
                }
                q.Y = y; q.Ry = ry; q.Pitch = pitch;
                if (!q.Wet || e <= 0 && !q.Spy) Shown[i] = false;
                else
                {
                    double wx = q.X + TerraMath.Wdx(q.X, q.Z), wz = q.Z + TerraMath.Wdz(q.X, q.Z);
                    var o = At[i]; o[0] = wx; o[1] = y; o[2] = wz; o[3] = ry; o[4] = pitch; o[5] = q.S; o[6] = q.Lean; o[7] = q.Fin;
                    Shown[i] = true;
                    // the blowhole, for the spout: (0, .09, .16) turned about x by the pitch, then about y, times the size
                    double bz = .09 * Math.Sin(pitch) + .16 * Math.Cos(pitch);
                    q.Bx = wx + bz * Math.Sin(ry) * q.S; q.Bz = wz + bz * Math.Cos(ry) * q.S;
                }
                if (q.Sp >= 0)
                {
                    q.Sp += h; double k = q.Sp / 1.3;
                    if (k >= 1) { q.Sp = -1; SpoutShown[i] = false; }
                    else
                    {
                        double hh = (.25 + .55 * Math.Sqrt(k)) * q.S / 1.6, r = (.05 + .13 * k) * q.S / 1.6, f = k < .7 ? 1 : (1 - k) / .3;
                        var s = SpoutAt[i]; s[0] = q.Bx; s[1] = wl + .05 + hh * .5 * f; s[2] = q.Bz; s[3] = r * f + .001; s[4] = hh * .5 * f + .001; s[5] = r * f + .001;
                        SpoutShown[i] = true;
                    }
                }
                else SpoutShown[i] = false;
            }
            Drawn = true;
            if (all) End();
        }
    }
}
