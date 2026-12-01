// Step U138: «Брызгалки» (brzOk, brzCell, kidBrz, brzSpot, brzPose, updateSplash225; the prototype's v225): in the heat of
// summer (seasonPos .15-.85 of it, not late in the day, not in the rain) children wade in by a low shore and splash each other.
// A cell: a low shore free of things, paths, stairs and bridges, with no building, stair or bridge around; two children at
// most, a second one going first to a cell where one splashes alone; four splashers in all. Each stands .12 past where the
// water begins, along the way to it, the pair .17 to either side facing each other (alone: facing the water), in the water
// to the shins. A 2.4 s round, the second child half a round later: bend (.5 s), fling (at .55 a fan of 14 drops toward the
// other child, a ring on the water), hop, and when the other's drops come (1.85-2.35) turn away and hop. The drops fall
// (g 3.6) and leave rings now and then. The chronicle and a toast on the first fling near the view. No sounds in the port (the
// prototype's giggle draws Math.random for its pitch when the camera is near).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed partial class Kids
    {
        public const int PK_BRZ = 1036;                  // h.pk 'brz': «Брызгалки» (step U138)
        public const string BRZ_CHRON = "splash1";       // «Дети впервые брызгались водой на мелководье»
        public const string BRZ_TOAST = "В жару дети брызгаются водой у берега";
        public const int BRZ_N = 4, BRZ_DROPS = 100;     // splashers at once; drops in the air

        public sealed class BrzDrop { public double X, Y, Z, Vx, Vy, Vz, T; }

        // BRZ: the drops in the air (in the world: their x and z have the land's wobble in them), flings all told
        public readonly List<BrzDrop> BrzDr = new List<BrzDrop>();
        public int BrzN;
        bool brzSaid;
        public bool PlayBrz;                             // «Брызгалки» are on (the view's children)
        public Func<double> SummerSp = () => .5;         // seasonPos() % 1 in summer (Weather.SummerPhase)
        public Func<double, double> WaterY = Waterwheel.WaterY;   // water.position.y at t
        public Action<double, double> Ripple;            // ripple(x, z) (FishJumps.Ripple)

        public bool BrzOk() { double sp = SummerSp(); return sp > .15 && sp < .85 && EveNow() < .6 && !(Rain != null && Rain(.2)); }

        // brzCell(x, h, join)
        public bool BrzCell(int x, Kid h, bool join)
        {
            if (folk.LowShore == null || !folk.LowShore(x) || land.Obj[x] != 0 || land.Bld[x] != 0 || land.StairCell[x] != 0 || land.Path[x] != 0 || land.BridgeAt[x] != 0) return false;
            int n = At(x, h);
            if (n > 1) return false;
            if (n == 1 && Playing(h, PK_BRZ, x) == 0) return false;
            if (join && n != 1) return false;
            int i = x % land.W, j = x / land.W;
            for (int y = j - 1; y <= j + 1; y++)
                for (int z = i - 1; z <= i + 1; z++)
                {
                    if (!land.Inb(z, y)) continue;
                    int q = land.Idx(z, y);
                    if (land.BridgeAt[q] != 0 || land.Bld[q] != 0 || land.StairCell[q] != 0) return false;
                }
            return true;
        }

        // kidBrz(h): a cell where one splashes alone first, else a free one
        public bool Brz(Kid h)
        {
            if (!BrzOk() || Playing(h, PK_BRZ) >= BRZ_N) return false;
            if (!Go(h, x => BrzCell(x, h, true), "play", 16) && !Go(h, x => BrzCell(x, h, false), "play", 16)) return false;
            h.Play = h.Path.Count > 0 ? h.Path[h.Path.Count - 1] : CellAt(h.X, h.Z); h.Pk = PK_BRZ; h.Lc = -1;   // h.brzK: the round flung last
            return true;
        }

        // brzSpot(c, slot): where the child wades in, the way to the water and the side it stands on
        public void BrzSpot(int c, int slot, out double x, out double z, out double a, out double sd)
        {
            int i = c % land.W, j = c / land.W;
            double cx = i + .5, cz = j + .5;
            a = folk.ShoreRot != null ? folk.ShoreRot(c) : 0;
            double sa = Math.Sin(a), ca = Math.Cos(a), se = .5;
            for (double s = 0; s <= .76; s += .04) if (sites.WaterAt(CellAt(cx + sa * s, cz + ca * s))) { se = s; break; }
            double wx = cx + sa * (se + .12), wz = cz + ca * (se + .12);
            sd = slot % 2 != 0 ? 1 : -1;
            x = wx + ca * .17 * sd; z = wz - sa * .17 * sd;
        }

        // brzPose: bend, fling, hop, turn away from the other's drops; in the water to the shins
        void BrzPose(Kid h, double t, int c, double cx, double cz, out double lift, out double hop)
        {
            double WL = WaterY(t);
            BrzSpot(c, h.Slot, out double x, out double z, out double a, out double sd);
            Kid P = List.Find(o => o != h && o.Pk == PK_BRZ && o.St == "play" && o.Play == c && o.Slot % 2 != h.Slot % 2);
            h.X = x; h.Z = z;
            bool wet = sites.WaterAt(CellAt(x, z));
            lift = wet ? WL - .04 : double.NaN;
            double face = P != null ? Math.Atan2(-Math.Cos(a) * sd, Math.Sin(a) * sd) : a;
            double w = t - h.T0 + (h.Slot % 2) * 1.2, u = w % 2.4, cyc = Math.Floor(w / 2.4);
            double rot = face; hop = 0; h.Tilt = 0;
            if (u < .5) h.Tilt = .5 * TerraMath.SStep(0, .5, u);
            else if (u < .8)
            {
                h.Tilt = .5 * (1 - TerraMath.SStep(.5, .8, u)) - .1 * TerraMath.SStep(.6, .8, u);
                if (u >= .55 && h.Lc != cyc && h.Grow > .5)
                {
                    h.Lc = cyc;
                    double fx = Math.Sin(face), fz = Math.Cos(face), wx = TerraMath.Wdx(cx, cz), wz = TerraMath.Wdz(cx, cz), g = h.Grow, k = P != null ? 1 : .7;
                    if (wet) Ripple?.Invoke(x + fx * .08 * g, z + fz * .08 * g);
                    for (int q = 0; q < 14 && BrzDr.Count < BRZ_DROPS; q++)
                    {
                        double sp = (q - 6.5) / 6.5 * .5 + (Mr() - .5) * .12, dx = Math.Sin(face + sp), dz = Math.Cos(face + sp), v = .85 + Mr() * .45;
                        BrzDr.Add(new BrzDrop { X = x + fx * .07 * g + wx, Y = (wet ? WL : land.StandY(x, z)) + .05, Z = z + fz * .07 * g + wz, Vx = dx * v * k, Vz = dz * v * k, Vy = .9 + Mr() * .55 });
                    }
                    BrzN++;
                    if (!brzSaid && NearCam != null && NearCam(c)) { brzSaid = true; if (folk.ChronOnce(BRZ_CHRON)) Toast?.Invoke(BRZ_TOAST, 3.2f); }
                }
            }
            else if (u < 1.4) { h.Tilt = -.1 * (1 - TerraMath.SStep(.8, 1.1, u)); hop = Math.Abs(Math.Sin((u - .8) / .6 * Math.PI * 2)) * .04; }
            else if (P != null && u > 1.85 && u < 2.35) { double k = Math.Sin(Math.PI * (u - 1.85) / .5); rot = face + .6 * sd * k; h.Tilt = -.15 * k; hop = k * .06; }
            h.Rot = rot;
        }

        // updateSplash225(dt, t): the drops fly and fall; one that drops into the water leaves a ring now and then
        public void UpdateBrz(double dt, double t)
        {
            double WL = WaterY(t);
            for (int q = BrzDr.Count - 1; q >= 0; q--)
            {
                var d = BrzDr[q];
                d.T += dt; d.Vy -= 3.6 * dt; d.X += d.Vx * dt; d.Z += d.Vz * dt; d.Y += d.Vy * dt;
                if (d.Y < WL - .01 || d.T > 1.2) { if (d.Y < WL && Mr() < .25) Ripple?.Invoke(d.X, d.Z); BrzDr.RemoveAt(q); }
            }
        }
    }
}
