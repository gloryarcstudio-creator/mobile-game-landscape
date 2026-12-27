// The children's races from step U119 on (the rest of Core/Kids).
// Step U119: the sack race (kidSack, skAxis, skStay, skPose, updateSack207; the prototype's v207): in the day without rain a
// child at home with friends at home within 5 picks a lawn cell (as the hoop takes, no other race on it, with a clear track:
// skAxis) and takes one or two of them along; another child may join a race with fewer than three. Each cell's race (SK) is
// stepped once a frame by the first child posed there: on the line 1.6 s at the start end, then each hops along its lane .17
// apart at its own pace (some fall flat once and get up), the winner jumps when all are in (or after 14 s), they turn round
// in 1.2 s and line up at the other end. The first race seen near the camera goes into the chronicle (sack1) and is told.
// Each child wears a sack (skSack, the body's matrix) and the track has a chalk line at either end (skLine).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed partial class Kids
    {
        public const int PK_SACK = 1017;                 // h.pk 'sack': the sack race (step U119)
        public const string SACK_CHRON = "sack1";        // «Дети впервые бегали наперегонки в мешках»
        public const string SACK_TOAST = "Дети бегают наперегонки в мешках";
        public const int SK_N = 6;                       // sacks drawn at most, and chalk lines

        // SK: the race on each cell: its track (angle A, half length L), which way it runs (Dir), the stage (line, race, fin,
        // turn) and how long it has gone on (E), the races run (N); the children on it by number (Ids), each one's place along
        // its lane (S), its hop's phase (Ph) and pace (Sp, seconds a hop), where along the track it will fall (Fp, -1 never)
        // and how long it has lain (Fl); who is in, first first (Done); stepped once a frame (Lt); Idle: how long no one has
        // played or gone there (Going: someone has, this frame)
        public sealed class SackGame
        {
            public double A, L, Dir = 1, E, Lt = -1, Idle;
            public string St = "line";
            public int N;
            public bool Going = true;
            public List<int> Ids = new List<int>(), Done = new List<int>();
            public readonly Dictionary<int, double> S = new Dictionary<int, double>(), Ph = new Dictionary<int, double>(), Sp = new Dictionary<int, double>(),
                                                    Fp = new Dictionary<int, double>(), Fl = new Dictionary<int, double>();
        }

        public readonly Dictionary<int, SackGame> SK = new Dictionary<int, SackGame>();
        public int SkRaces;                              // skRaces: races run
        public bool PlaySack;                            // the sack race is on (the view's children)
        bool skSaid;                                     // skSaid: the chronicle was tried

        static readonly double[] SK_W = { -.22, 0, .22 };

        // sackOk(): summer (v540 is always summer), not late in the day nor in the rain
        public bool SackOk() => EveNow() < .62 && !(Rain != null && Rain(.3));

        bool SkFree(int c, int y) => c >= 0 && Hgt(c) == y && land.Obj[c] == 0 && !land.Thorny(c) && land.Bld[c] == 0 && land.StairCell[c] == 0 && land.BridgeAt[c] == 0
                                     && land.Rock[c] == 0 && !sites.WaterAt(c) && !lands.Hidden(c);

        // skAxis(c): the track through the cell's middle, its angle and half length (.62, else .42), the first of eight
        // angles from the cell's hash with free cells as high under it and a little to either side; null when none
        public double[] SkAxis(int c)
        {
            int i = c % land.W, j = c / land.W, y = Hgt(c);
            double a0 = TerraMath.Hash(i + 5, j + 9) * 6.283;
            foreach (var L in new[] { .62, .42 })
                for (int k = 0; k < 8; k++)
                {
                    double a = a0 + k * Math.PI / 4, sa = Math.Sin(a), ca = Math.Cos(a);
                    bool ok = true;
                    foreach (var q in new[] { -L - .1, -L / 2, 0.0, L / 2, L + .1 })
                    {
                        foreach (var w in SK_W) if (!SkFree(CellAt(i + .5 + sa * q + ca * w, j + .5 + ca * q - sa * w), y)) { ok = false; break; }
                        if (!ok) break;
                    }
                    if (ok) return new[] { a, L };
                }
            return null;
        }

        bool SkGoing(Kid o, int c) => o.Pk == PK_SACK && o.Play == c && (o.St == "play" || o.St == "walk" && o.Next == "play");

        // kidSack(h): join a race with fewer than three, else (when none is on) start one and take one or two friends
        public bool Sack(Kid h)
        {
            if (!SackOk()) return false;
            var going = List.FindAll(o => o != h && o.Play >= 0 && SkGoing(o, o.Play));
            var mate = going.Find(o => At(o.Play, h) < 3);
            if (mate != null)
            {
                if (!Go(h, x => x == mate.Play, "play", 14)) return false;
                h.Play = mate.Play; h.Pk = PK_SACK; return true;
            }
            if (going.Count > 0) return false;
            var M = List.FindAll(o => o != h && o.B != null && o.Ok && o.St == "home" && o.Grow > .9 && Hyp(o.X - h.X, o.Z - h.Z) < 5);
            if (M.Count == 0) return false;
            if (!Go(h, x => HpCell(x, h) && !SK.ContainsKey(x) && SkAxis(x) != null, "play", 14)) return false;
            int c = h.Path.Count > 0 ? h.Path[h.Path.Count - 1] : CellAt(h.X, h.Z);
            h.Play = c; h.Pk = PK_SACK; SK.Remove(c);
            int take = Math.Min(Mr() < .6 ? 2 : 1, M.Count);
            for (int k = 0; k < take; k++) { var m = M[k]; if (Go(m, x => x == c, "play", 16)) { m.Play = c; m.Pk = PK_SACK; } }
            return true;
        }

        // skStay(h, t): another child on the race (or the first 8 s), the cell still clear
        bool SkStay(Kid h, double t)
        {
            if (!SackOk() || land.Obj[h.Play] != 0 || land.Bld[h.Play] != 0) return false;
            return List.Exists(o => o != h && o.Ok && SkGoing(o, h.Play)) || t - h.T0 < 8;
        }

        static double Gv(Dictionary<int, double> d, int k, double v) => d.TryGetValue(k, out var x) ? x : v;

        // skPose: the race stepped once a frame, then the child on its lane
        void SackPose(Kid h, double t, double dt, int c, double cx, double cz, out double lift, out double hop)
        {
            if (!SK.TryGetValue(c, out var S))
            {
                var ax = SkAxis(c) ?? new[] { TerraMath.Hash(c, 3) * 6.283, .3 };
                S = new SackGame { A = ax[0], L = ax[1] }; SK[c] = S;
            }
            bool near = NearCam != null && NearCam(c);
            if (S.Lt != t)
            {
                S.Lt = t; S.Idle = 0;
                S.Ids = List.FindAll(o => o.Pk == PK_SACK && o.St == "play" && o.Play == c && o.Ok).ConvertAll(o => o.K); S.Ids.Sort();
                int n = S.Ids.Count;
                if (n < 2) { if (S.St != "line") { S.St = "line"; S.E = 0; } }
                else
                {
                    S.E += dt;
                    if (S.St == "line" && S.E > 1.6)
                    {
                        if (near) { this.Beep(660, .08, .012, "square", 660); this.Beep(880, .14, .012, "square", 880, .18); }
                        S.St = "race"; S.E = 0; S.Done = new List<int>();
                        foreach (var k in S.Ids) { S.S[k] = -S.Dir * S.L; S.Ph[k] = Mr() * .2; S.Sp[k] = .4 + Mr() * .14; S.Fp[k] = Mr() < .3 ? .25 + Mr() * .5 : -1; S.Fl[k] = 0; }
                    }
                    else if (S.St == "race")
                    {
                        foreach (var k in S.Ids)
                        {
                            if (S.Done.Contains(k)) continue;
                            if (!S.S.ContainsKey(k)) { S.S[k] = -S.Dir * S.L; S.Ph[k] = 0; S.Sp[k] = .46; S.Fp[k] = -1; S.Fl[k] = 0; }
                            if (S.Fl[k] > 0) { S.Fl[k] += dt; if (S.Fl[k] > 1.9) S.Fl[k] = 0; continue; }
                            double p0 = S.Ph[k]; S.Ph[k] += dt / S.Sp[k];
                            if (near && Math.Floor(S.Ph[k]) > Math.Floor(p0) && Mr() < .5) this.Beep(150 + Mr() * 40, .05, .004, "triangle", 110);   // the hop's thud
                            S.S[k] += S.Dir * .085 / S.Sp[k] * dt;
                            double fr = (S.S[k] * S.Dir + S.L) / (2 * S.L);
                            if (S.Fp[k] >= 0 && fr >= S.Fp[k]) { S.Fp[k] = -1; S.Fl[k] = .001; if (near) this.Beep(110, .12, .012, "triangle", 70); }
                            if (fr >= 1) { S.S[k] = S.Dir * S.L; S.Done.Add(k); if (near && S.Done.Count == 1) { this.Beep(523, .1, .012, "triangle", 523); this.Beep(659, .1, .012, "triangle", 659, .12); this.Beep(784, .18, .012, "triangle", 784, .24); } }
                        }
                        if (S.Done.Count >= n || S.E > 14)
                        {
                            S.St = "fin"; S.E = 0; SkRaces++; S.N++;
                            if (near && !skSaid) { skSaid = true; if (folk.ChronOnce(SACK_CHRON)) Toast?.Invoke(SACK_TOAST, 3.2f); }
                        }
                    }
                    else if (S.St == "fin" && S.E > 1.8) { S.St = "turn"; S.E = 0; }
                    else if (S.St == "turn" && S.E > 1.2) { S.Dir = -S.Dir; S.St = "line"; S.E = 0; foreach (var k in S.Ids) S.S[k] = -S.Dir * S.L; }
                }
            }
            int cnt = Math.Max(1, S.Ids.Count), qi = Math.Max(0, S.Ids.IndexOf(h.K));
            double w = (qi - (cnt - 1) / 2.0) * .17, sa = Math.Sin(S.A), ca = Math.Cos(S.A), face = S.Dir > 0 ? S.A : S.A + Math.PI;
            double s = Gv(S.S, h.K, -S.Dir * S.L), rot = face, tilt = 0;
            bool first = S.Done.Count > 0 && S.Done[0] == h.K;
            lift = double.NaN; hop = 0;
            if (S.St == "line") hop = Math.Sin(t * 1.5 + h.Ph) > .4 ? Math.Abs(Math.Sin(t * 7 + h.Ph)) * .03 : 0;
            else if (S.St == "race")
            {
                double f = Gv(S.Fl, h.K, 0);
                if (S.Done.Contains(h.K)) hop = first ? Math.Abs(Math.Sin(t * 8 + h.Ph)) * .1 : 0;
                else if (f > 0)
                {
                    tilt = f < .25 ? 1.35 * f / .25 : f < 1.2 ? 1.35 : 1.35 * Math.Max(0, 1 - (f - 1.2) / .7);
                    if (f > .15 && f < 1.4) lift = land.StandY(cx + sa * s + ca * w, cz + ca * s - sa * w) - .015;
                }
                else { hop = Math.Abs(Math.Sin(Math.PI * Gv(S.Ph, h.K, 0))) * .075; tilt = .1; }
            }
            else if (S.St == "fin") { hop = first ? Math.Abs(Math.Sin(t * 8 + h.Ph)) * .1 : 0; if (!first) rot = face + Math.Sin(t * 2 + h.Ph) * .3; }
            else if (S.St == "turn") { double k = Math.Min(1, S.E / 1.2); rot = face + Math.PI * k * k * (3 - 2 * k); hop = Math.Abs(Math.Sin(t * 9 + h.Ph)) * .03; }
            h.X = cx + sa * s + ca * w; h.Z = cz + ca * s - sa * w; h.Rot = rot; h.Tilt = tilt;
        }

        // updateSack207's bookkeeping, after the children are posed: a race no one plays or goes to is dropped after 5 s
        public void UpdateSacks(double dt)
        {
            List<int> gone = null;
            foreach (var kv in SK)
            {
                var S = kv.Value; int c = kv.Key;
                S.Going = List.Exists(o => SkGoing(o, c));
                if (!S.Going && (S.Idle += dt) > 5) (gone ??= new List<int>()).Add(c);
            }
            if (gone != null) foreach (var c in gone) SK.Remove(c);
        }

        // the chalk line at one end of a race's track (sg -1 or 1): where skLine draws it (warped by the cell), turned across
        // the track, as wide as the lanes; false when the race is not drawn (no one going, fewer than two on it)
        public bool SackLine(int c, int sg, out double x, out double y, out double z, out double ry, out double wd)
        {
            x = y = z = ry = wd = 0;
            if (!SK.TryGetValue(c, out var S) || !S.Going || S.Ids.Count < 2) return false;
            int i = c % land.W, j = c / land.W;
            double cx = i + .5, cz = j + .5, sa = Math.Sin(S.A), ca = Math.Cos(S.A), lx = cx + sa * sg * (S.L + .09), lz = cz + ca * sg * (S.L + .09);
            x = lx + TerraMath.Wdx(cx, cz); y = land.StandY(lx, lz) + .004; z = lz + TerraMath.Wdz(cx, cz);
            ry = S.A + Math.PI / 2; wd = (S.Ids.Count - 1) * .17 + .24;
            return true;
        }
    }
}
