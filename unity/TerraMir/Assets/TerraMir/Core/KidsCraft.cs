// Step U134: «Мелки» (melOk, melCell, kidMel, melKid, updateMel320; the prototype's v320): children draw in chalk on a laid
// path, at most four drawings. A path cell high enough with nothing on it, no house in the eight cells round it, no resident
// on it, no child there and no other drawing within 1.5; up to three children (one joins an unfinished drawing with one or two
// at it within 12 steps, else starts one within 14; five at the drawings at most). A new drawing takes one of six designs
// (sun, house, flower, cat, fish, heart; not one already on the ground if it can), the camera's turn of the moment and a
// seed for the chalk grain (two draws). It grows while children squat round its far side, faster with more of them, and when
// it is done they stand and hop for 1.6 s. It stays 300 s after they leave, fading over 30 s, and washes away in 12 s of
// rain. MelView draws it.
// Step U135: «Шалаш» (hutOk, hutCell, kidHut, hutKid, updateHut328; the prototype's v328): children build a hut of sticks
// and leafy branches at a wood's edge, two huts at most. A cell of land with nothing on it and no path, no house within two,
// at least two trees among the eight round it, a tree behind it within 1.6 as seen from the camera of the moment and nothing
// tall in front within 2.6, no resident or child on it, no other hut within 6; up to three children (one joins an unfinished
// hut with one or two at it within 12 steps, else starts one within 16; four at the huts at most). It grows while children
// fetch sticks (out to 1.15 and back on their own 5.5 s round) and lean them in: nine sticks to .7 with a door toward the
// camera, eight leafy tufts to .95, a flag at the end; then they hop for 1.6 s and sit inside facing the door, one peeking out
// now and then. It stays 240 s after they leave, then sinks in 3 s (one barely begun goes after 20 s). No draws. NetView draws
// the sticks, tufts and flags (HutStk, HutLf, HutFl).
// Step U136: «Лошадки» (lshOk, lshCell, kidLsh, lshPose; the prototype's v331): up to three children gallop on hobby horses
// round a lawn cell (one joins a cell where one or two gallop, else takes a free one like the hoop's; four at most), on a circle
// of .4, a third of a turn apart, all by the one clock so they keep their spacing, bouncing and leaning forward; which way they
// go is the cell's hash. Each lap counts; with two or more on a cell the chronicle. No draws. NetView draws the sticks and the
// carved heads (a coat colour for each child).
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed partial class Kids
    {
        public const int PK_MEL = 1032;                  // h.pk 'mel': «Мелки» (step U134)
        public const string MEL_CHRON = "mel1";          // «Дети впервые рисовали мелом на дорожке»
        public const string MEL_TOAST = "Дети рисуют мелом на дорожке";
        public const int MEL_N = 4, MEL_DESIGNS = 6;     // drawings at most; designs (MelView has them)

        // MEL: a drawing on its cell (C): its design (D), how far it is drawn (G, 0-1) and when it was done (Done), the camera's
        // turn when it began (Ry), how long it has lain without children (Age) and in the rain (Wash), whether children are at
        // it (Act), its chalk grain's seed (Seed), told (Said); as updateMel320 last saw it: its 48th of drawing (Last; MelView
        // redraws when it changes) and its opacity (F)
        public sealed class MelGame
        {
            public int C, D, Seed, Last = -1;
            public double G, Ry, Age, Wash, Done = -1, F = 1;
            public bool Act = true, Said;
        }

        public readonly List<MelGame> MEL = new List<MelGame>();   // in the order begun, as the prototype's Map
        public int MelJL = 12, MelSL = 14;               // melJL, melSL: how far a child goes to join or to start one
        public bool PlayMel;                             // «Мелки» is on (the view's children)

        public MelGame MelAt(int c)
        {
            foreach (var S in MEL) if (S.C == c) return S;
            return null;
        }

        // melOk(): summer days without rain (the port's weather has no storms)
        public bool MelOk() => EveNow() < .6 && !(Rain != null && Rain(.1));

        // melCell(x, h): a laid path cell to draw on
        public bool MelCell(int x, Kid h)
        {
            if (land.Path[x] == 0 || Hgt(x) < 2 || land.Obj[x] != 0 || land.Bld[x] != 0 || land.StairCell[x] != 0 || land.BridgeAt[x] != 0 || lands.Hidden(x)
                || sites.WaterAt(x) || At(x, h) > 0) return false;
            int i = x % land.W, j = x / land.W;
            for (int dj = -1; dj <= 1; dj++)
                for (int di = -1; di <= 1; di++)
                    if (land.Inb(i + di, j + dj) && land.Bld[land.Idx(i + di, j + dj)] != 0 && !(folk.Climbs && di != 0 && dj != 0)) return false;      // step U901: in the campaign's close streets a house at the corner is no hindrance
            if (folk.People.Exists(f => Math.Abs(f.X - i - .5) < .7 && Math.Abs(f.Z - j - .5) < .7)) return false;
            foreach (var S in MEL)
            {
                int si = S.C % land.W, sj = S.C / land.W;
                if (S.C != x && Math.Sqrt((si - i) * (si - i) + (sj - j) * (sj - j)) < 1.5) return false;
            }
            return MEL.Count < MEL_N || MEL.Exists(S => !S.Act);
        }

        // kidMel(h): join an unfinished drawing with one or two at it, else start one (an idle one gives way when there are four)
        public bool Mel(Kid h)
        {
            if (!MelOk()) return false;
            if (List.Count(o => o != h && o.Pk == PK_MEL && (o.St == "play" || o.St == "walk" && o.Next == "play")) >= 5) return false;
            bool Join(int x)
            {
                var S = MelAt(x);
                if (S == null || S.G >= 1) return false;
                int n = At(x, h);
                return n >= 1 && n <= 2 && List.Exists(o => o != h && o.Pk == PK_MEL && o.Play == x);
            }
            if (!Go(h, Join, "play", MelJL) && !Go(h, x => MelCell(x, h), "play", MelSL)) return false;
            int c = h.Path.Count > 0 ? h.Path[h.Path.Count - 1] : CellAt(h.X, h.Z);
            h.Play = c; h.Pk = PK_MEL;
            if (MelAt(c) == null)
            {
                if (MEL.Count >= MEL_N) { int gi = MEL.FindIndex(S => !S.Act); if (gi >= 0) MEL.RemoveAt(gi); }
                int d = (int)Math.Floor(Mr() * MEL_DESIGNS);
                for (int k = 0; k < 6 && MEL.Exists(S => S.D == d); k++) d = (d + 1) % MEL_DESIGNS;
                MEL.Add(new MelGame { C = c, D = d, Ry = CamYaw(), Seed = 1 + (int)Math.Floor(Mr() * 9999) });
            }
            return true;
        }

        static readonly double[] MEL_SLOT = { 0, 1.15, -1.15 };

        // melKid: squatting round the drawing's far side (as seen when it began), drifting, the hand wobbling; when it is done,
        // standing and hopping for 1.6 s, then looking about
        void MelPose(Kid h, double t, int c, double cx, double cz, out double lift, out double hop)
        {
            lift = double.NaN; hop = 0;
            var S = MelAt(c);
            if (S == null) { h.X = cx; h.Z = cz; return; }
            int slot = h.Slot % 3; double a = S.Ry + Math.PI + MEL_SLOT[slot] + .22 * Math.Sin(t * .25 + h.Ph);
            bool done = S.G >= 1; double u = done ? t - S.Done : 9, r = done ? .5 : .4;
            double x = cx + Math.Sin(a) * r, z = cz + Math.Cos(a) * r; h.X = x; h.Z = z;
            if (done)
            {
                h.Rot = u < 1.6 ? a + Math.PI : a + Math.PI + .4 * Math.Sin(t * .7 + h.Ph); h.Tilt = 0;
                lift = land.StandY(x, z); hop = u < 1.6 ? Math.Abs(Math.Sin(u * 8 + h.Ph)) * .08 : 0;
                return;
            }
            h.Rot = a + Math.PI + .16 * Math.Sin(t * 5.5 + h.Ph * 3); h.Tilt = .5 + .08 * Math.Sin(t * 6 + h.Ph);
            lift = land.StandY(x, z) - .06;
        }

        // updateMel320(dt, t): drawing on, ageing, washing away; the chronicle when one is a third done near the view
        public void UpdateMel(double dt, double t)
        {
            bool wet = Rain != null && Rain(.3), near0 = CamDist() < 38;
            for (int k = 0; k < MEL.Count; k++)
            {
                var S = MEL[k]; int c = S.C, all = 0, n = 0;
                foreach (var h in List)
                    if (h.Pk == PK_MEL && h.Play == c && (h.St == "play" || h.St == "walk" && h.Next == "play")) { all++; if (h.St == "play" && h.Grow > .3) n++; }
                S.Act = all > 0;
                if (n > 0 && S.G < 1) { S.G = Math.Min(1, S.G + dt * (.6 + .4 * Math.Min(3, n)) / 16); if (S.G >= 1) S.Done = t; }
                if (!S.Act) S.Age += dt;
                if (wet) S.Wash += dt;
                S.F = Math.Min(1 - TerraMath.SStep(300, 330, S.Age), 1 - TerraMath.SStep(0, 12, S.Wash));
                if (S.F <= 0 || land.Obj[c] != 0 || land.Bld[c] != 0 || lands.Hidden(c) || !S.Act && S.G < .02) { MEL.RemoveAt(k); k--; continue; }
                S.Last = (int)Math.Floor(S.G * 48);
                if (!S.Said && S.G > .3 && near0 && NearCam != null && NearCam(c)) { S.Said = true; if (folk.ChronOnce(MEL_CHRON)) Toast?.Invoke(MEL_TOAST, 3.2f); }
            }
        }

        public const int PK_HUT = 1033;                  // h.pk 'hut': «Шалаш» (step U135)
        public const string HUT_CHRON = "hut1";          // «Дети впервые построили на опушке шалаш»
        public const string HUT_TOAST = "Дети строят на опушке шалаш из палок и веток";
        public const int HUT_N = 2;                      // huts at most

        // HUT: a hut on its cell (C): how far it is built (G, 0-1) and when it was done (Done), the camera's turn when it began
        // (the door, Ry), how long it has stood without children (Age), whether children are at it (Act), told (Said), how far
        // it has sunk (Sink, s)
        public sealed class HutGame
        {
            public int C;
            public double G, Ry, Age, Done = -1, Sink;
            public bool Act = true, Said;
        }

        public readonly List<HutGame> HUT = new List<HutGame>();   // in the order begun, as the prototype's Map
        public int HutJL = 12, HutSL = 16;               // hutJL, hutSL
        public bool PlayHut;                             // «Шалаш» is on (the view's children)

        // as updateHut328 last placed them, with the cells' warp: sticks (x, y, z of the foot; the way up x, y, z; length),
        // tufts (x, y, z; turn about y; size) and flags (x, y, z; turn about y; size); HutNs, HutNl, HutNf of each
        public readonly double[][] HutStk = NewRows(HUT_N * 11, 7), HutLf = NewRows(HUT_N * 8, 5), HutFl = NewRows(HUT_N, 5);
        public int HutNs, HutNl, HutNf;

        static double[][] NewRows(int n, int m)
        {
            var a = new double[n][];
            for (int k = 0; k < n; k++) a[k] = new double[m];
            return a;
        }

        public HutGame HutAt(int c)
        {
            foreach (var S in HUT) if (S.C == c) return S;
            return null;
        }

        // hutOk(): summer days without rain (the port's weather has no storms)
        public bool HutOk() => EveNow() < .6 && !(Rain != null && Rain(.2));

        // hutCell(x, h): a wood's edge seen clear from the camera (the prototype's bear is not in the port)
        public bool HutCell(int x, Kid h)
        {
            if (Hgt(x) < 2 || land.Obj[x] != 0 || land.Bld[x] != 0 || land.Path[x] != 0 || land.StairCell[x] != 0 || land.BridgeAt[x] != 0 || lands.Hidden(x)
                || sites.WaterAt(x) || At(x, h) > 0) return false;
            int i = x % land.W, j = x / land.W, tr = 0;
            for (int dj = -2; dj <= 2; dj++)
                for (int di = -2; di <= 2; di++)
                {
                    if (!land.Inb(i + di, j + dj)) continue;
                    int q = land.Idx(i + di, j + dj);
                    if (land.Bld[q] != 0) return false;
                    if (Math.Abs(di) <= 1 && Math.Abs(dj) <= 1 && land.Obj[q] == Flora.T_TREE) tr++;
                }
            if (tr < 2) return false;
            if (folk.People.Exists(f => Math.Abs(f.X - i - .5) < .7 && Math.Abs(f.Z - j - .5) < .7)) return false;
            double yaw = CamYaw(), vx = Math.Sin(yaw), vz = Math.Cos(yaw); int back = 0;
            for (int dj = -3; dj <= 3; dj++)
                for (int di = -3; di <= 3; di++)
                {
                    if (!land.Inb(i + di, j + dj)) continue;
                    int k = land.Obj[land.Idx(i + di, j + dj)];
                    if (k != Flora.T_TREE && k != Flora.T_ORCHARD && k != Flora.T_FRUIT && k != Flora.T_ARCH && k != Flora.T_BOULDER) continue;
                    double d = Math.Sqrt(di * di + dj * dj);
                    if (d > 2.6) continue;
                    double dot = (di * vx + dj * vz) / d;
                    if (dot > .45) return false;
                    if (d < 1.6 && dot < -.2 && k != Flora.T_BOULDER && k != Flora.T_ARCH) back++;
                }
            if (back < 1) return false;
            foreach (var S in HUT)
            {
                int si = S.C % land.W, sj = S.C / land.W;
                if (S.C != x && Math.Sqrt((si - i) * (si - i) + (sj - j) * (sj - j)) < 6) return false;
            }
            return HUT.Count < HUT_N || HUT.Exists(S => !S.Act && S.G >= 1);
        }

        // kidHut(h): join an unfinished hut with one or two at it, else start one (an idle finished one gives way when there are two)
        public bool Hut(Kid h)
        {
            if (!HutOk()) return false;
            if (List.Count(o => o != h && o.Pk == PK_HUT && (o.St == "play" || o.St == "walk" && o.Next == "play")) >= 4) return false;
            bool Join(int x)
            {
                var S = HutAt(x);
                if (S == null || S.G >= 1) return false;
                int n = At(x, h);
                return n >= 1 && n <= 2 && List.Exists(o => o != h && o.Pk == PK_HUT && o.Play == x);
            }
            if (!Go(h, Join, "play", HutJL) && !Go(h, x => HutCell(x, h), "play", HutSL)) return false;
            int c = h.Path.Count > 0 ? h.Path[h.Path.Count - 1] : CellAt(h.X, h.Z);
            h.Play = c; h.Pk = PK_HUT;
            if (HutAt(c) == null)
            {
                if (HUT.Count >= HUT_N) { int gi = HUT.FindIndex(S => !S.Act && S.G >= 1); if (gi >= 0) HUT.RemoveAt(gi); }
                HUT.Add(new HutGame { C = c, Ry = CamYaw() });
            }
            return true;
        }

        static readonly double[] HUT_IN = { 0, 1.6, -1.6 }, HUT_SLOT = { 0, 1.25, -1.25 };

        // hutKid: fetching and placing sticks round the back and sides; when it is done a hop, then inside facing the door
        void HutPose(Kid h, double t, int c, double cx, double cz, out double lift, out double hop)
        {
            lift = double.NaN; hop = 0;
            var S = HutAt(c);
            if (S == null) { h.X = cx; h.Z = cz; return; }
            int slot = h.Slot % 3; double door = S.Ry; bool done = S.G >= 1; double u = done ? t - S.Done : 9;
            if (done && u >= 1.6)
            {
                double a = door + HUT_IN[slot] + Math.PI, r = slot != 0 ? .13 : .06, pk = slot == 0 ? Math.Pow(Math.Max(0, Math.Sin(t * .45 + h.Ph)), 4) : 0;
                double x = cx + Math.Sin(a) * r + Math.Sin(door) * .2 * pk, z = cz + Math.Cos(a) * r + Math.Cos(door) * .2 * pk;
                h.X = x; h.Z = z; h.Rot = door + .3 * Math.Sin(t * .6 + h.Ph); h.Tilt = .12 + .1 * pk;
                lift = land.StandY(x, z) - .05;
                return;
            }
            double a0 = door + Math.PI + HUT_SLOT[slot] + .18 * Math.Sin(t * .2 + h.Ph);
            if (done)
            {
                double x = cx + Math.Sin(a0) * .72, z = cz + Math.Cos(a0) * .72;
                h.X = x; h.Z = z; h.Rot = a0 + Math.PI; h.Tilt = 0;
                lift = land.StandY(x, z); hop = Math.Abs(Math.Sin(u * 8 + h.Ph)) * .08;
                return;
            }
            double p = ((t + h.Ph * 7) / 5.5) % 1, o = p < .5 ? 0 : Math.Sin((p - .5) / .5 * Math.PI), rr = .72 + .5 * o;
            double px = cx + Math.Sin(a0) * rr, pz = cz + Math.Cos(a0) * rr; h.X = px; h.Z = pz;
            if (o > .02) { h.Rot = a0 + (p - .5 < .25 ? 0 : Math.PI); h.Tilt = 0; lift = land.StandY(px, pz); hop = Math.Abs(Math.Sin(t * 9 + h.Ph)) * .02; return; }
            h.Rot = a0 + Math.PI + .14 * Math.Sin(t * 5 + h.Ph * 3); h.Tilt = .32 + .08 * Math.Sin(t * 6 + h.Ph);
            lift = land.StandY(px, pz) - .02;
        }

        // hutStick: a stick from its foot at a (r out) leaning to the top of the middle, L of its length shown
        void HutStick(double cx, double cy, double cz, double a, double r, double top, double L)
        {
            double bx = cx + Math.Sin(a) * r, bz = cz + Math.Cos(a) * r, dx = cx - bx, dy = top, dz = cz - bz, len = Math.Sqrt(dx * dx + dy * dy + dz * dz);
            var s = HutStk[HutNs++];
            s[0] = bx + TerraMath.Wdx(bx, bz); s[1] = cy; s[2] = bz + TerraMath.Wdz(bx, bz);
            s[3] = dx / len; s[4] = dy / len; s[5] = dz / len; s[6] = (len + .1) * L;
        }

        // updateHut328(dt, t): building, standing idle, sinking; where its parts are; the chronicle when one is .4 built near the view
        public void UpdateHut(double dt, double t)
        {
            bool near0 = CamDist() < 38; HutNs = HutNl = HutNf = 0;
            for (int k = 0; k < HUT.Count; k++)
            {
                var S = HUT[k]; int c = S.C, all = 0, n = 0;
                foreach (var h in List)
                    if (h.Pk == PK_HUT && h.Play == c && (h.St == "play" || h.St == "walk" && h.Next == "play")) { all++; if (h.St == "play" && h.Grow > .3) n++; }
                S.Act = all > 0;
                if (n > 0 && S.G < 1) { S.G = Math.Min(1, S.G + dt * (.5 + .5 * Math.Min(3, n)) / 30); if (S.G >= 1) S.Done = t; }
                if (!S.Act) S.Age += dt;
                if (S.Age > 240 || land.Obj[c] != 0 || land.Bld[c] != 0 || lands.Hidden(c)) S.Sink += dt;
                if (!S.Act && S.G < .05 && S.Age > 20) S.Sink = 3;
                if (S.Sink >= 3) { HUT.RemoveAt(k); k--; continue; }
                double cx = c % land.W + .5, cz = c / land.W + .5, cy = land.StandY(cx, cz) - .8 * TerraMath.SStep(0, 3, S.Sink), door = S.Ry;
                for (int q = 0; q < 9; q++)
                {
                    double e = TerraMath.SStep(q / 9.0 * .7, (q + 1) / 9.0 * .7, S.G);
                    if (e <= .01 || HutNs >= HUT_N * 11) continue;
                    HutStick(cx, cy, cz, door + .42 + q * (2 * Math.PI - .84) / 8, .42, .78, e);
                }
                if (S.G >= .7 && HutNs <= HUT_N * 11 - 2) { HutStick(cx, cy, cz, door + .36, .38, .76, 1); HutStick(cx, cy, cz, door - .36, .38, .76, 1); }
                for (int q = 0; q < 8; q++)
                {
                    double e = TerraMath.SStep(.7 + q * .03, .73 + q * .03, S.G);
                    if (e <= .01) continue;
                    double a = door + .7 + q * (2 * Math.PI - 1.4) / 7, hgt = q % 2 != 0 ? .46 : .22, rr = .42 * (1 - hgt / .78) + .03, x = cx + Math.Sin(a) * rr, z = cz + Math.Cos(a) * rr;
                    var l = HutLf[HutNl++]; l[0] = x + TerraMath.Wdx(x, z); l[1] = cy + hgt; l[2] = z + TerraMath.Wdz(x, z); l[3] = a; l[4] = e;
                }
                if (S.G >= 1)
                {
                    double e = Math.Min(1, (t - S.Done) / .5);
                    var f = HutFl[HutNf++]; f[0] = cx + TerraMath.Wdx(cx, cz); f[1] = cy + .78; f[2] = cz + TerraMath.Wdz(cx, cz); f[3] = CamYaw() + Math.PI / 2 + .25 * Math.Sin(t * 2.2); f[4] = Math.Max(.01, e);
                }
                if (!S.Said && S.G > .4 && near0 && NearCam != null && NearCam(c)) { S.Said = true; if (folk.ChronOnce(HUT_CHRON)) Toast?.Invoke(HUT_TOAST, 3.4f); }
            }
        }

        public const int PK_LSH = 1034;                  // h.pk 'lsh': «Лошадки» (step U136)
        public const string LSH_CHRON = "lsh1";          // «Дети впервые скакали по кругу на лошадках на палочках»
        public const string LSH_TOAST = "Дети скачут на лошадках на палочках";
        public const int LSH_N = 6;                      // hobby horses drawn at most
        public static readonly int[] LSH_COL = { 0xffffff, 0x9a6238, 0xd8a060, 0x6a4a3a };   // the heads' coats, by the child

        public int LshN;                                 // lshN: laps all told
        public int LshJL = 14, LshSL = 14;               // lshJL, lshSL
        public bool PlayLsh;                             // «Лошадки» is on (the view's children)

        public bool LshOk() => HoopOk();

        // lshCell(x, h, join): level free lawn with free level neighbours (the prototype's seasonal piece by the hall, decC, is
        // not in the port)
        public bool LshCell(int x, Kid h, bool join)
        {
            if (Hgt(x) < 2 || land.Obj[x] != 0 || land.Bld[x] != 0 || land.StairCell[x] != 0 || land.BridgeAt[x] != 0 || land.Rock[x] != 0 || lands.Hidden(x)
                || folk.IsShore(x) || !join && At(x, h) > 0) return false;
            int i = x % land.W, j = x / land.W;
            for (int q = 0; q < 4; q++)
            {
                if (!land.Inb(i + HDX[q], j + HDZ[q])) return false;
                int n = land.Idx(i + HDX[q], j + HDZ[q]);
                if (land.Bld[n] != 0 || sites.WaterAt(n) || Hgt(n) != Hgt(x) || At(n, h) > 0) return false;
            }
            return true;
        }

        // kidLsh(h): join a cell where one or two gallop, else take a free one
        public bool Lsh(Kid h)
        {
            if (!LshOk()) return false;
            bool On(Kid o) => o != h && o.Pk == PK_LSH && (o.St == "play" || o.St == "walk" && o.Next == "play");
            if (List.Count(On) >= 4) return false;
            bool Join(int x)
            {
                int n = List.Count(o => On(o) && o.Play == x);
                return n >= 1 && n <= 2 && LshCell(x, h, true);
            }
            if (!Go(h, Join, "play", LshJL) && !Go(h, x => LshCell(x, h, false), "play", LshSL)) return false;
            h.Play = h.Path.Count > 0 ? h.Path[h.Path.Count - 1] : CellAt(h.X, h.Z); h.Pk = PK_LSH; h.Lc = 0;
            return true;
        }

        // lshPose: galloping round; a lap counted, and the chronicle with two or more on the cell
        void LshPose(Kid h, double t, int c, double cx, double cz, int i, int j, double u, out double lift, out double hop)
        {
            lift = double.NaN;
            double R = .4, dir = TerraMath.Hash(i + 3, j + 11) < .5 ? 1 : -1, w = 1.9, a = t * w * dir + (h.Slot % 3) * 2.094;
            h.X = cx + Math.Sin(a) * R; h.Z = cz + Math.Cos(a) * R; h.Rot = Math.Atan2(Math.Cos(a) * dir, -Math.Sin(a) * dir); h.Tilt = .12;
            double lap = Math.Floor(u * w / 6.283);   // h.lc: as the hoop's, its laps
            if (lap > h.Lc)
            {
                h.Lc = lap; LshN++;
                if (h.Slot % 3 == 0 && lap % 2 == 1 && NearCam != null && NearCam(c) && CamDist() < 36) { this.Beep(720, .12, .03, "sawtooth", 1250); this.Beep(1250, .32, .028, "sawtooth", 620, .1); }   // a neigh
                if (List.Count(o => o.Pk == PK_LSH && o.St == "play" && o.Play == c) >= 2 && NearCam != null && NearCam(c) && folk.ChronOnce(LSH_CHRON)) Toast?.Invoke(LSH_TOAST, 3f);
            }
            hop = Math.Abs(Math.Sin(t * 10 + h.Slot * 1.3)) * .05;
        }
    }
}
