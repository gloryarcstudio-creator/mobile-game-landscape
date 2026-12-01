// Step U134: «Мелки» (melOk, melCell, kidMel, melKid, updateMel320; the prototype's v320): children draw in chalk on a laid
// path, at most four drawings. A path cell high enough with nothing on it, no house in the eight cells round it, no resident
// on it, no child there and no other drawing within 1.5; up to three children (one joins an unfinished drawing with one or two
// at it within 12 steps, else starts one within 14; five at the drawings at most). A new drawing takes one of six designs
// (sun, house, flower, cat, fish, heart; not one already on the ground if it can), the camera's turn of the moment and a
// seed for the chalk grain (two draws). It grows while children squat round its far side, faster with more of them, and when
// it is done they stand and hop for 1.6 s. It stays 300 s after they leave, fading over 30 s, and washes away in 12 s of
// rain. MelView draws it.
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
                    if (land.Inb(i + di, j + dj) && land.Bld[land.Idx(i + di, j + dj)] != 0) return false;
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
    }
}
