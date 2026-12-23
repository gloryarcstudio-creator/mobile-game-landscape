// A geyser on the rocks of the Far land (step U262), the prototype's updateGey380 (GEY, geyPick, geySite, geySteam). One fixed vent:
// the rock cell of the Far land (not water, a building, a bridge or an object, 3+ cells from the mountain brook) with the most rock
// cells in its 5 × 5 (ties: higher, then a hash); checked again every 5 s, so a building on the vent moves it. Shown while the Far land
// is open, before late evening (eve < .85), the camera under 50 and the vent within 22 of the view, fading in and out (K, its
// size). The cycle: quiet 25–45 s (the first 6–10 s; small steam wisps over the sinter rim and its pool), rumble 2.5 s (the pool
// swells, small spurts, a low rumble), erupt 5 s: a column of 7 stretched puffs rises to 1.4–2 in .6 s, holds with a flicker and
// falls from 3.5 s; drops fly out (up to 44, falling until they reach the ground) and big steam puffs (up to 24) billow from the
// column, rise and drift with the wind. On the first eruption near the view (camera under 30, the vent within 14) the chronicle and a
// message. Looks and sound only, nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Geyser
    {
        public const string CHRON = "gey380";       // «На Дальней земле забил гейзер: столб горячей воды и пара»
        public const string SEEN_T = "Гейзер выбросил высокий столб горячей воды и облако пара";
        public const int ND = 44, NS = 24, NC = 7;  // GEY_ND, GEY_NS, the column's puffs
        public const int QUIET = 0, RUMBLE = 1, ERUPT = 2;
        public static readonly int[] COL = { 0xf0f7fa, 0xd6ebf5 };   // the column's puffs in turn (geyC.setColorAt)
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve = () => 0;
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public Func<List<int>> BrookCells = () => null;                          // BRK353.cells
        public Wind Wind;                           // wind.a, wind.s
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public sealed class Drop { public double X, Y, Z, Vx, Vy, Vz; }
        public sealed class Steam { public double X, Y, Z, R0, R1, V, T, Life; }

        // GEY
        public double K, Chk, T, Dur = 8, H = 1.6, E, Sp, MaxTop, MaxD, MaxS;
        public double[] S;                          // the vent [x, z, ground y], or null
        public int C = -1, St = QUIET, Erupts, Sites;
        public string Why = "";
        public bool Said;
        public readonly List<Drop> Drops = new List<Drop>();
        public readonly List<Steam> Smoke = new List<Steam>();
        // drawn while Shown: the rim [x, y, z, sx, sy, sz]; NCol puffs of the column at ColAt [x, y, z, sx, sy, sz]; NDrop drops at
        // DropAt [x, y, z, size] (stretched 1.5 up); NSteam puffs at SteamAt [x, y, z, size] (.85 as tall)
        public bool Shown;
        public readonly double[] RimAt = new double[6];
        public int NCol, NDrop, NSteam;
        public readonly double[][] ColAt = new double[NC][], DropAt = new double[ND][], SteamAt = new double[NS][];
        public readonly double[] Part = new double[NS], Whole = new double[NS];   // the steam's, as in SmokingHill (step U723)
        readonly LandShape land; readonly Lands lands;

        public Geyser(LandShape land, Lands lands, int seed = 380)
        {
            this.land = land; this.lands = lands;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < NC; k++) ColAt[k] = new double[6];
            for (int k = 0; k < ND; k++) DropAt[k] = new double[4];
            for (int k = 0; k < NS; k++) SteamAt[k] = new double[4];
        }

        public bool Ok() => lands.LandOpen(5) && Eve() < .85 && CamDist() < 50;   // geyOk

        // geyCell(c)
        public bool Cell(int c)
        {
            if (!(land.Region[c] == 5 && land.Rock[c] != 0 && !lands.Hidden(c) && !(land.Heights[c] <= 1 && land.BridgeAt[c] == 0 && land.Bld[c] == 0)
                  && land.Bld[c] == 0 && land.BridgeAt[c] == 0 && land.Obj[c] == 0)) return false;
            int w = land.W, i = c % w, j = c / w;
            var b = BrookCells();
            if (b != null) foreach (int e in b) if (TerraMath.JsHypot(e % w - i, e / w - j) < 3) return false;
            return true;
        }

        // geyPick()
        public int Pick()
        {
            int best = -1, w = land.W;
            double bs = -1e9;
            for (int c = 0; c < land.N; c++)
            {
                if (!Cell(c)) continue;
                int i = c % w, j = c / w, n = 0;
                for (int b = j - 2; b <= j + 2; b++)
                    for (int a = i - 2; a <= i + 2; a++)
                        if (land.Inb(a, b) && land.Region[land.Idx(a, b)] == 5 && land.Rock[land.Idx(a, b)] != 0) n++;
                double sc = n + land.Heights[c] * .05 + TerraMath.Hash(i + 380, j) * .01;
                if (sc > bs) { bs = sc; best = c; }
            }
            return best;
        }

        // geySite()
        public bool Site()
        {
            Why = "";
            if (!lands.LandOpen(5)) { Why = "closed"; return false; }
            int c = Pick();
            if (c < 0) { Why = "norock"; S = null; C = -1; return false; }
            if (c != C)
            {
                double x = c % land.W + .5, z = c / land.W + .5;
                C = c; S = new[] { x, z, land.SampleY(x, z) }; K = 0; St = QUIET; T = 0; Dur = 6 + Rand() * 4; Drops.Clear(); Smoke.Clear(); Sites++;
            }
            return true;
        }

        // geyErupt()
        public bool Erupt()
        {
            if (S == null) return false;
            St = RUMBLE; T = 0; Dur = 2.5;
            return true;
        }

        // geySteam(x, y, z, big)
        void AddSteam(double x, double y, double z, bool big)
        {
            if (Smoke.Count >= NS) Smoke.RemoveAt(0);
            double a = Rand() * 6.283, rr = big ? .08 + Rand() * .2 : .03;
            var p = new Steam { X = x + Math.Sin(a) * rr, Y = y, Z = z + Math.Cos(a) * rr };
            p.R0 = big ? .06 + Rand() * .04 : .03 + Rand() * .02;
            p.R1 = big ? .22 + Rand() * .18 : .07 + Rand() * .04;
            p.V = big ? .35 + Rand() * .25 : .22 + Rand() * .1;
            p.Life = big ? 3.5 + Rand() * 2 : 2.5 + Rand();
            Smoke.Add(p);
        }

        void Hide() { Shown = false; NCol = NDrop = NSteam = 0; }

        // updateGey380(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            bool want = Ok();
            if ((Chk -= d) <= 0) { Chk = 5; if (lands.LandOpen(5) && (S == null || !Cell(C))) Site(); }
            if (S == null) { K = 0; Hide(); return; }
            double dv = TerraMath.JsHypot(S[0] - CamX(), S[1] - CamZ());
            bool on = want && dv < 22;
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .8));
            if (!(K > 0)) { Hide(); return; }
            double k = K, m = ReducedMotion ? 0 : 1, wx = TerraMath.Wdx(S[0], S[1]), wz = TerraMath.Wdz(S[0], S[1]), vy = land.SampleY(S[0], S[1]) + .03 * k;
            bool near = CamDist() < 30 && dv < 14;
            T += d;
            if (St == QUIET) { if (T >= Dur) Erupt(); else if ((Sp -= d) <= 0) { Sp = .7 + Rand() * .5; AddSteam(S[0], vy, S[1], false); } }
            else if (St == RUMBLE)
            {
                if (T - d <= 0 && near) Tone?.Invoke(60, 2.2, .02, "sawtooth", 45, 0);
                if ((Sp -= d) <= 0) { Sp = .5; AddSteam(S[0], vy, S[1], false); }
                if (T >= Dur)
                {
                    St = ERUPT; T = 0; Dur = 5; H = 1.4 + Rand() * .6; Erupts++;
                    if (near)
                    {
                        Tone?.Invoke(170, 1.4, .014, "triangle", 80, 0); Tone?.Invoke(110, 3, .012, "sawtooth", 60, .25);
                        if (!Said) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.4f); }
                    }
                }
            }
            else if (St == ERUPT) { if (T >= Dur) { St = QUIET; T = 0; Dur = 25 + Rand() * 20; } }
            double et = T;
            E = St == ERUPT ? (et < .6 ? 1 - Math.Pow(1 - et / .6, 3) : et < 3.5 ? 1 + .06 * Math.Sin(et * 9) * m : 1 - Evening.Sstep(3.5, 5, et))
                : St == RUMBLE ? .12 * Math.Max(0, Math.Sin(et * 7)) * (et / 2.5) * m : 0;
            double top = vy + H * E * k;
            MaxTop = Math.Max(MaxTop, top - vy);
            if (St == ERUPT && et < 4.2)
            {
                if ((Sp -= d) <= 0) { Sp = .12; AddSteam(S[0], vy + (top - vy) * (.35 + Rand() * .65), S[1], true); }
                int nd = (int)Math.Floor(d * 34 + Rand());
                for (int q = 0; q < nd; q++)
                {
                    if (Drops.Count >= ND) Drops.RemoveAt(0);
                    double a = Rand() * 6.283, v = .3 + Rand() * .6;
                    var p = new Drop { X = S[0] + Math.Sin(a) * .05, Y = top - Rand() * .2, Z = S[1] + Math.Cos(a) * .05, Vx = Math.Sin(a) * v, Vz = Math.Cos(a) * v };
                    p.Vy = .2 + Rand() * 1;
                    Drops.Add(p);
                }
            }
            Shown = true;
            // the vent: rim and pool (the pool swells while it rumbles)
            double sw = St == RUMBLE ? 1 + .5 * Math.Abs(Math.Sin(t * 14)) * m : 1;
            RimAt[0] = S[0] + wx; RimAt[1] = vy - .03 * k; RimAt[2] = S[1] + wz; RimAt[3] = k * 1.6; RimAt[4] = k * 1.6 * sw; RimAt[5] = k * 1.6;
            // the column
            int n = 0;
            if (E > .01)
            {
                double hh = top - vy;
                for (int c = 0; c < NC; c++)
                {
                    double f = (c + .5) / 7, r = (.085 * (1 - .4 * f) + (c == 6 ? .05 : 0)) * (1 + .15 * Math.Sin(t * 19 + c * 1.7) * m) * k * Math.Min(1, E * 3);
                    var o = ColAt[n++];
                    o[0] = S[0] + wx + .02 * Math.Sin(t * 11 + c) * m; o[1] = vy + hh * f; o[2] = S[1] + wz + .02 * Math.Cos(t * 13 + c) * m;
                    o[3] = r; o[4] = Math.Max(r, hh / 7 * .75); o[5] = r;
                }
            }
            NCol = n;
            // the drops
            for (int q = Drops.Count - 1; q >= 0; q--)
            {
                var p = Drops[q];
                p.Vy -= 5 * d; p.X += p.Vx * d; p.Z += p.Vz * d; p.Y += p.Vy * d;
                if (p.Y < land.SampleY(p.X, p.Z)) Drops.RemoveAt(q);
            }
            n = 0;
            foreach (var p in Drops) { var o = DropAt[n++]; o[0] = p.X + wx; o[1] = p.Y; o[2] = p.Z + wz; o[3] = k * 1.4; }
            NDrop = n; MaxD = Math.Max(MaxD, n);
            // the steam
            double wdX = Wind != null ? Math.Sin(Wind.A) * Wind.S * .3 : 0, wdZ = Wind != null ? Math.Cos(Wind.A) * Wind.S * .3 : 0;
            for (int q = Smoke.Count - 1; q >= 0; q--)
            {
                var p = Smoke[q];
                p.T += d;
                if (p.T >= p.Life) { Smoke.RemoveAt(q); continue; }
                double sl = 1 / (1 + p.T * .4);
                p.Y += p.V * sl * d; p.X += wdX * d * Math.Min(1, p.T); p.Z += wdZ * d * Math.Min(1, p.T);
            }
            n = 0;
            foreach (var p in Smoke)
            {
                double u = p.T / p.Life, r = (p.R0 + (p.R1 - p.R0) * Math.Min(1, u * 1.6)) * Math.Min(1, (1 - u) / .35) * k;
                Part[n] = u; Whole[n] = p.R0 + (p.R1 - p.R0) * Math.Min(1, u * 1.6); var o = SteamAt[n++]; o[0] = p.X + wx; o[1] = p.Y; o[2] = p.Z + wz; o[3] = r;
            }
            NSteam = n; MaxS = Math.Max(MaxS, n);
        }
    }
}
