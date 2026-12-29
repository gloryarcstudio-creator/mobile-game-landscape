// Step U138: «Брызгалки» (brzOk, brzCell, kidBrz, brzSpot, brzPose, updateSplash225; the prototype's v225): in the heat of
// summer (seasonPos .15-.85 of it, not late in the day, not in the rain) children wade in by a low shore and splash each other.
// A cell: a low shore free of things, paths, stairs and bridges, with no building, stair or bridge around; two children at
// most, a second one going first to a cell where one splashes alone; four splashers in all. Each stands .12 past where the
// water begins, along the way to it, the pair .17 to either side facing each other (alone: facing the water), in the water
// to the shins. A 2.4 s round, the second child half a round later: bend (.5 s), fling (at .55 a fan of 14 drops toward the
// other child, a ring on the water), hop, and when the other's drops come (1.85-2.35) turn away and hop. The drops fall
// (g 3.6) and leave rings now and then. The chronicle and a toast on the first fling near the view. No sounds in the port (the
// prototype's giggle draws Math.random for its pitch when the camera is near).
// Step U139: «Головастики» (tdpOk, tdpCell, kidTdp, tdpPose, updateTadp206; the prototype's v206): early in the summer
// (seasonPos under .25 of it) two children at most, one to a low shore cell, sit at the water's edge with a jar, each on a
// 7 s round from its own phase: scoop (crouched, the jar dipped and tipped, filling), lift, look (stands, half turned to the
// camera, the jar at the chest with water and three tadpoles wriggling in it), pour (the jar tips, a stream of drops back
// into the water), rest. Five tadpoles more swim in the shallows (two while the jar holds three). The chronicle and a toast
// on the first look near the view.
// Step U140: «Замок из песка» (castleOk, zcCell, kidCastle, zcPose, updateCastle141; the prototype's v141): in summer,
// not late in the day nor in the rain, three children at most, one to a low shore cell (tdpCell's rule), squat a little
// inland facing the water and pat, a red bucket at their side. The castle stands .2 toward the water and grows 1/16 a
// second while someone builds it: the mound, the keep, four towers one by one, the flag; done, it goes into the chronicle.
// Left alone it ages (four times as fast in a hard rain), sinks after 120 s and is gone at 130; three at most, the oldest
// going first.
// Step U141: «Блинчики» (kidSkip, the skip pose, throwStone, updateStones; the prototype's oldest water game): not late in the
// day nor in a hard rain, three children at most on low shore cells (several to a cell, side by side), each throwing a flat
// stone every 3.4 s a little to either side of the water's way. A stone hops three to five times, each hop shorter, and leaves
// a ring where it touches the water; one that lands on the shore is gone. Three hops or more go into the chronicle.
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
            if (folk.LowShore == null || !folk.LowShore(x) || land.Drowned(x) || land.Obj[x] != 0 || land.Bld[x] != 0 || land.StairCell[x] != 0 || land.Path[x] != 0 || land.BridgeAt[x] != 0) return false;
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
                    BrzN++; if (Loud(c)) { this.Beep(900, .09, .006, "triangle", 260); this.Beep(1400 + Voice.Luck() * 300, .07, .004, "sine", 1900, .1); }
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

        public const int PK_TDP = 1037;                  // h.pk 'tadp': «Головастики» (step U139)
        public const string TDP_CHRON = "tadp1";         // «Дети впервые ловили банкой головастиков»
        public const string TDP_TOAST = "Дети ловят у берега головастиков в банку";
        public const int TDP_N = 2, TDP_DROPS = 20;      // children at once; drops poured
        public const int TDP_SCOOP = 0, TDP_LIFT = 1, TDP_LOOK = 2, TDP_POUR = 3, TDP_REST = 4;   // h.tdp's phases

        // TDP: the drops poured back; each jar: x, y, z (in the world), turn, tip, how full, the water's height in it; each
        // tadpole: x, y, z (in the world), its jar's turn and tip (0 in the shallows), its own turn; how many of each this
        // frame; a jar was seen (TDP.n), looks into one near the view
        public readonly List<BrzDrop> TdpDr = new List<BrzDrop>();
        public readonly double[][] TdpJar = NewRows(TDP_N, 7), TdpTad = NewRows(TDP_N * 8, 6);
        public int TdpNj, TdpNt, TdpLooks;
        public bool TdpSeen;
        bool tdpSaid;
        public bool PlayTdp;                             // «Головастики» are on (the view's children)

        // tdpOk(): early summer (v540 has no spring), not late in the day, not in the rain
        public bool TdpOk() => SummerSp() < .25 && EveNow() < .6 && !(Rain != null && Rain(.3));

        // tdpCell(x, h): a low shore cell as brzCell's, no one else on it
        public bool TdpCell(int x, Kid h)
        {
            if (folk.LowShore == null || !folk.LowShore(x) || land.Drowned(x) || land.Obj[x] != 0 || land.Bld[x] != 0 || land.StairCell[x] != 0 || land.Path[x] != 0 || land.BridgeAt[x] != 0 || At(x, h) > 0) return false;
            int i = x % land.W, j = x / land.W;
            for (int y = j - 1; y <= j + 1; y++)
                for (int z = i - 1; z <= i + 1; z++)
                {
                    if (!land.Inb(z, y)) continue;
                    int n = land.Idx(z, y);
                    if (land.BridgeAt[n] != 0 || land.Bld[n] != 0 || land.StairCell[n] != 0) return false;
                }
            return true;
        }

        // kidTdp(h)
        public bool Tdp(Kid h)
        {
            if (!TdpOk() || Playing(h, PK_TDP) >= TDP_N) return false;
            if (!Go(h, x => TdpCell(x, h), "play", 16)) return false;
            h.Play = h.Path.Count > 0 ? h.Path[h.Path.Count - 1] : CellAt(h.X, h.Z); h.Pk = PK_TDP;
            return true;
        }

        // tdpPose: at the water's edge; keeps the phase and how far in it is for updateTadp206
        void TdpPose(Kid h, double t, int c, double cx, double cz, out double lift, out double hop)
        {
            double a = folk.ShoreRot != null ? folk.ShoreRot(c) : 0, u = (t - h.T0 + h.Ph * 2.1) % 7, sa = Math.Sin(a), ca = Math.Cos(a), se = .5;
            for (double s = 0; s <= .76; s += .04) if (sites.WaterAt(CellAt(cx + sa * s, cz + ca * s))) { se = s; break; }
            double ks = Math.Max(0, se - .17); if (land.ArtRevision >= 455) { ks = land.Brink(cx, cz, a, ks); se = Math.Min(se, ks + .17); }      // step U1107: on dry land, the jar in the first water
            h.X = cx + sa * ks; h.Z = cz + ca * ks; h.TdE = se - ks + .05;
            hop = 0;
            if (u < 2.2) { double e = u / 2.2; h.TdpPh = TDP_SCOOP; h.TdpE = e; h.Rot = a; h.Tilt = .42 + .1 * Math.Sin(Math.PI * e); lift = land.StandY(h.X, h.Z) - .05; return; }
            if (u < 2.8) { double e = (u - 2.2) / .6; h.TdpPh = TDP_LIFT; h.TdpE = e; h.Rot = a; h.Tilt = .42 * (1 - e); lift = land.StandY(h.X, h.Z) - .05 * (1 - e); return; }
            double d = Math.Atan2(CamPX() - h.X, CamPZ() - h.Z) - a; d = Math.Atan2(Math.Sin(d), Math.Cos(d));
            if (u < 5.2)
            {
                double e = (u - 2.8) / 2.4; h.TdpPh = TDP_LOOK; h.TdpE = e; h.Rot = a + d * .55 * Math.Min(1, e * 4) + Math.Sin(u * 1.3) * .1; h.Tilt = -.06;
                lift = double.NaN; hop = e < .15 ? Math.Sin(Math.PI * e / .15) * .03 : 0; return;
            }
            if (u < 6.4)
            {
                double e = (u - 5.2) / 1.2; h.TdpPh = TDP_POUR; h.TdpE = e; h.Rot = a + d * .55 * Math.Max(0, 1 - e * 3); h.Tilt = .3 * Math.Min(1, e * 3);
                lift = land.StandY(h.X, h.Z) - .03 * Math.Min(1, e * 3); return;
            }
            h.TdpPh = TDP_REST; h.TdpE = (u - 6.4) / .6; h.Rot = a; h.Tilt = .3; lift = land.StandY(h.X, h.Z) - .03;
        }

        // updateTadp206(dt, t): the drops; each jar where the child holds it in its phase, the tadpoles in it and in the
        // shallows (the jar's matrix is three.js's T * Ry * Rx, its points worked out as three.js does)
        public void UpdateTdp(double dt, double t)
        {
            double WL = WaterY(t);
            for (int q = TdpDr.Count - 1; q >= 0; q--)
            {
                var d = TdpDr[q];
                d.T += dt; d.Vy -= 3 * dt; d.X += d.Vx * dt; d.Z += d.Vz * dt; d.Y += d.Vy * dt;
                if (d.Y < WL || d.T > .8) { if (d.Y < WL && Mr() < .15) Ripple?.Invoke(d.X, d.Z); TdpDr.RemoveAt(q); }
            }
            int nj = 0, nt = 0;
            foreach (var h in List)
            {
                if (h.Pk != PK_TDP || h.St != "play" || h.Grow <= .3 || h.TdpPh < 0) continue;
                if (nj >= TDP_N) break;
                int c = h.Play, i = c % land.W, j = c / land.W, ph = h.TdpPh;
                double wx = TerraMath.Wdx(i + .5, j + .5), wz = TerraMath.Wdz(i + .5, j + .5), e = h.TdpE, a = folk.ShoreRot != null ? folk.ShoreRot(c) : 0;
                double fx = Math.Sin(h.Rot), fz = Math.Cos(h.Rot), gy = land.StandY(h.X, h.Z), fw, y, tilt, fill;
                double E = h.TdE != 0 ? h.TdE : .2, L0 = .11, L1 = h.Y + .15;
                if (ph == TDP_SCOOP) { fw = E; y = WL - .03 + .035 * Math.Max(0, (e - .6) / .4); tilt = .9 * (1 - Math.Max(0, (e - .55) / .45)); fill = e > .5 ? Math.Min(1, (e - .5) * 3) : 0; }
                else if (ph == TDP_LIFT) { double k = e * e * (3 - 2 * e); fw = E + (L0 - E) * k; y = WL + .005 + (L1 - WL - .005) * k; tilt = 0; fill = 1; }
                else if (ph == TDP_LOOK)
                {
                    fw = L0; y = L1 + Math.Sin(t * 2 + h.Ph) * .006; tilt = Math.Sin(t * 1.7 + h.Ph) * .12; fill = 1;
                    if (!tdpSaid && NearCam != null && NearCam(c) && e > .2) { tdpSaid = true; TdpLooks++; if (folk.ChronOnce(TDP_CHRON)) Toast?.Invoke(TDP_TOAST, 3.2f); }
                }
                else if (ph == TDP_POUR)
                {
                    double k = Math.Min(1, e * 2.5);
                    fw = L0 + (Math.Max(L0, E - .04) - L0) * k; y = h.Y + .15 - .07 * k; tilt = 1.9 * Math.Min(1, Math.Max(0, (e - .25) / .35)); fill = Math.Max(0, 1 - Math.Max(0, (e - .4) / .5));
                    if (fill > 0 && fill < 1 && TdpDr.Count < TDP_DROPS && Mr() < dt * 30)
                    {
                        double ox = h.X + wx + fx * fw, oz = h.Z + wz + fz * fw, st = Math.Sin(tilt);   // the jar's mouth: (0, .094, 0) in it
                        TdpDr.Add(new BrzDrop { X = fx * st * .094 + ox, Y = Math.Cos(tilt) * .094 + y, Z = fz * st * .094 + oz, Vx = fx * .25 + (Mr() - .5) * .08, Vz = fz * .25 + (Mr() - .5) * .08, Vy = -.1 });
                    }
                }
                else { fw = .1; y = gy + .03; tilt = .2; fill = 0; }
                double px = h.X + wx + fx * fw, pz = h.Z + wz + fz * fw;
                var J = TdpJar[nj];
                J[0] = px; J[1] = y; J[2] = pz; J[3] = h.Rot; J[4] = tilt; J[5] = fill; J[6] = Math.Max(.001, .07 * fill * (1 - Math.Min(.6, Math.Abs(tilt) * .3)));
                if (fill > .6)
                {
                    double S = Math.Sin(tilt), C = Math.Cos(tilt);
                    for (int q = 0; q < 3; q++)
                    {
                        double sg = q % 2 != 0 ? -1 : 1, an = t * (1.4 + q * .5) * sg + q * 2.1, r = .014 + .006 * q, lx = Math.Sin(an) * r, ly = .016 + .016 * q, lz = Math.Cos(an) * r;
                        var T = TdpTad[nt++];
                        T[0] = fz * lx + fx * S * ly + fx * C * lz + px;
                        T[1] = C * ly - S * lz + y;
                        T[2] = -fx * lx + fz * S * ly + fz * C * lz + pz;
                        T[3] = h.Rot; T[4] = tilt; T[5] = an + sg * Math.PI / 2 + Math.Sin(t * 14 + q) * .5;
                    }
                }
                double sx = h.X + fx * 0 + Math.Sin(a) * (E + .25), sz = h.Z + Math.Cos(a) * (E + .25);
                int nq = ph == TDP_SCOOP && e > .5 || ph == TDP_LOOK || ph == TDP_LIFT ? 2 : 4;
                for (int q = 0; q < nq; q++)
                {
                    double sg = q % 2 != 0 ? 1 : -1, an = t * (.6 + q * .17) * sg + q * 1.7 + h.Ph, r = .05 + .03 * Math.Sin(t * .4 + q);
                    double x = sx + Math.Sin(an) * r + Math.Cos(a) * (q - 1.5) * .06, z = sz + Math.Cos(an) * r - Math.Sin(a) * (q - 1.5) * .06;
                    if (!sites.WaterAt(CellAt(x, z))) continue;
                    var T = TdpTad[nt++];
                    T[0] = x + wx; T[1] = WL + .004; T[2] = z + wz; T[3] = 0; T[4] = 0; T[5] = an + Math.PI / 2 * sg + Math.Sin(t * 12 + q) * .6;
                }
                nj++;
            }
            if (nj > 0) TdpSeen = true;
            TdpNj = nj; TdpNt = nt;
        }

        public const int PK_CASTLE = 1038;               // h.pk 'castle': «Замок из песка» (step U140)
        public const string CASTLE_CHRON = "castle1";    // «Дети впервые построили на берегу замок из песка»
        public const string CASTLE_TOAST = "На берегу вырос замок из песка";
        public const int ZC_N = 3, ZC_BUCKETS = 4, ZC_PARTS = ZC_N * 7;
        public const int ZC_BASE = 0, ZC_KEEP = 1, ZC_TOWER = 2, ZC_FLAG = 3;
        static readonly int[] ZC_TX = { -1, 1, 1, -1 }, ZC_TZ = { -1, -1, 1, 1 };   // the towers' corners, in the order they rise

        // ZC: the castles (the cell, where it stands, its turn toward the water, how far built, how long left alone, done);
        // castles finished all told; this frame's parts (kind, x, y, z in the world, turn, height) and buckets (x, y, z, size)
        public sealed class SandCastle { public int C; public double X, Z, Ry, P, Age; public bool Done; }
        public readonly List<SandCastle> ZC = new List<SandCastle>();
        public int ZcN, ZcNp, ZcNb;
        public readonly double[][] ZcPart = NewRows(ZC_PARTS, 6), ZcBuck = NewRows(ZC_BUCKETS, 4);
        public bool PlayCastle;                          // «Замок из песка» is on (the view's children)
        public Func<double> RainK;                       // weather.cur === 'rain' ? weather.k : 0

        public bool CastleOk() => EveNow() < .6 && !(Rain != null && Rain(.3));

        // kidCastle(h): zcCell is tdpCell's rule
        public bool Castle(Kid h)
        {
            if (!CastleOk() || Playing(h, PK_CASTLE) >= 3) return false;
            if (!Go(h, x => TdpCell(x, h), "play", 16)) return false;
            h.Play = h.Path.Count > 0 ? h.Path[h.Path.Count - 1] : CellAt(h.X, h.Z); h.Pk = PK_CASTLE;
            return true;
        }

        // zcPose: a little inland of the middle, facing the water, patting
        void ZcPose(Kid h, double t, int c, double cx, double cz, out double lift, out double hop)
        {
            double a = folk.ShoreRot != null ? folk.ShoreRot(c) : 0, u = t - h.T0;
            double e = land.Brink(cx, cz, a, -.06, .02); h.X = cx + Math.Sin(a) * e; h.Z = cz + Math.Cos(a) * e; h.Rot = a + Math.Sin(u * .6 + h.Ph) * .3;
            h.Tilt = .28 + Math.Max(0, Math.Sin(u * 5.5 + h.Ph)) * .16;
            lift = land.StandY(h.X, h.Z) - .04; hop = 0;
        }

        bool ZcBuilds(int c) => List.Exists(o => o.Pk == PK_CASTLE && o.St == "play" && o.Grow > .3 && o.Play == c);

        // updateCastle141(dt, t): the castles grow while built and age when left; their parts and the buckets
        public void UpdateCastle(double dt, double t)
        {
            double rain = RainK != null ? 1 + 3 * RainK() : 1;
            int nb = 0, np = 0;
            foreach (var h in List)
            {
                if (h.Pk != PK_CASTLE || h.St != "play" || h.Grow <= .3) continue;
                int c = h.Play, i = c % land.W, j = c / land.W;
                var k = ZC.Find(o => o.C == c);
                if (k == null)
                {
                    double a = folk.ShoreRot != null ? folk.ShoreRot(c) : 0;
                    if (ZC.Count >= ZC_N) ZC.RemoveAt(0);
                    double e = land.Brink(i + .5, j + .5, a, -.06, .02) + .26; k = new SandCastle { C = c, X = i + .5 + Math.Sin(a) * e, Z = j + .5 + Math.Cos(a) * e, Ry = a };
                    ZC.Add(k);
                }
                k.Age = 0; k.P = Math.Min(1, k.P + dt / 16);
                if (k.P >= 1 && !k.Done) { k.Done = true; ZcN++; if (folk.ChronOnce(CASTLE_CHRON)) Toast?.Invoke(CASTLE_TOAST, 3.2f); }
                if (nb < ZC_BUCKETS)
                {
                    double bx = h.X + Math.Cos(h.Rot) * .1, bz = h.Z + -Math.Sin(h.Rot) * .1;
                    var B = ZcBuck[nb++];
                    B[0] = bx + TerraMath.Wdx(i + .5, j + .5); B[1] = land.StandY(bx, bz); B[2] = bz + TerraMath.Wdz(i + .5, j + .5); B[3] = h.Grow;
                }
            }
            for (int q = ZC.Count - 1; q >= 0; q--)
            {
                var k = ZC[q];
                if (!ZcBuilds(k.C)) k.Age += dt * rain;
                if (k.Age > 130 || land.Obj[k.C] != 0 || land.Bld[k.C] != 0 || lands.Hidden(k.C)) ZC.RemoveAt(q);
            }
            foreach (var k in ZC)
            {
                int i = k.C % land.W, j = k.C / land.W;
                double x = k.X + TerraMath.Wdx(i + .5, j + .5), z = k.Z + TerraMath.Wdz(i + .5, j + .5), y = land.StandY(k.X, k.Z) - .004;
                double sk = k.Age > 120 ? Math.Max(.02, 1 - (k.Age - 120) / 10) : 1, p = k.P, ca = Math.Cos(k.Ry), sa = Math.Sin(k.Ry);
                ZcPut(ref np, ZC_BASE, x, y, z, ca, sa, k.Ry, sk, 0, 0, 0, Math.Min(1, p / .2));
                if (p > .25) ZcPut(ref np, ZC_KEEP, x, y, z, ca, sa, k.Ry, sk, 0, .035, 0, Math.Min(1, (p - .25) / .15));
                for (int e = 0; e < 4; e++)
                {
                    double s0 = .4 + e * .1;
                    if (p > s0) ZcPut(ref np, ZC_TOWER, x, y, z, ca, sa, k.Ry, sk, ZC_TX[e] * .066, .03, ZC_TZ[e] * .066, Math.Min(1, (p - s0) / .15));
                }
                if (p > .9) ZcPut(ref np, ZC_FLAG, x, y, z, ca, sa, k.Ry, sk, 0, .035 + .0755, 0, Math.Min(1, (p - .9) / .08));
            }
            ZcNp = np; ZcNb = nb;
        }

        // the prototype's put(M, n, lx, ly, lz, sy, 1): turned with the castle, sunk as it ages
        void ZcPut(ref int np, int kind, double x, double y, double z, double ca, double sa, double ry, double sk, double lx, double ly, double lz, double sy)
        {
            var R = ZcPart[np++];
            R[0] = kind; R[1] = x + lx * ca + lz * sa; R[2] = y + ly * sk; R[3] = z - lx * sa + lz * ca; R[4] = ry; R[5] = Math.Max(.02, sy) * sk;
        }

        public const int PK_SKIP = 1039;                 // h.pk 'skip': «Блинчики» (step U141)
        public const string SKIP_CHRON = "skip1";        // «Дети впервые пускали блинчики по воде»
        public const int SKIP_N = 8;
        static readonly double[] SKIP_L = { .95, .7, .5, .36, .25 };   // the hops, each shorter

        // stones: where it hopped from last, its way, which hop of how many, how far into it, the throw's height; stones skipped
        // all told, the most hops; this frame's stones as three.js places them (x, y, z, turn)
        public sealed class SkipStone { public double Sx, Sz, A, T, Y0; public int K, N; }
        public readonly List<SkipStone> Stones = new List<SkipStone>();
        public int SkipN, SkipBest, StoneN;
        public readonly double[][] StoneAt = NewRows(SKIP_N, 4);
        public bool PlaySkip;                            // «Блинчики» is on (the view's children)

        // kidSkip(h): KID_CAP.skip 3; no kidAt rule, so several children share a cell
        public bool Skip(Kid h)
        {
            if (folk.LowShore == null || EveNow() > .6 || Rain != null && Rain(.4) || Playing(h, PK_SKIP) >= 3) return false;
            if (!Go(h, x => folk.LowShore(x) && !land.Drowned(x) && land.Obj[x] == 0 && land.Bld[x] == 0 && land.StairCell[x] == 0, "play", 16)) return false;
            h.Play = h.Path.Count > 0 ? h.Path[h.Path.Count - 1] : CellAt(h.X, h.Z); h.Pk = PK_SKIP;   // h.lc stays as the last game left it
            return true;
        }

        // the skip pose: .3 toward the water, side by side by slot; looking about, then a throw every 3.4 s
        void SkipPose(Kid h, double t, int c, double cx, double cz, out double lift, out double hop)
        {
            double a = folk.ShoreRot != null ? folk.ShoreRot(c) : 0, o = (h.Slot % 3 - 1) * .22, w = t - h.T0 + h.Slot * 1.1, v = w % 3.4;
            double cyc = Math.Floor(w / 3.4), e = land.Brink(cx + Math.Cos(a) * o, cz - Math.Sin(a) * o, a, .3);
            h.X = cx + Math.Sin(a) * e + Math.Cos(a) * o; h.Z = cz + Math.Cos(a) * e - Math.Sin(a) * o; h.Rot = a + (v < 1.2 ? Math.Sin(t * 2 + h.Ph) * .3 : 0);
            if (v > 1.2 && h.Lc != cyc) { h.Lc = cyc; ThrowStone(h.X, h.Z, a + (Mr() - .5) * .5); }
            lift = double.NaN; hop = v > 1.2 && v < 1.45 ? .05 : 0;
        }

        // throwStone(x, z, a): eight at most, the oldest going
        public void ThrowStone(double x, double z, double a)
        {
            if (Stones.Count >= SKIP_N) Stones.RemoveAt(0);
            int n = 3 + (int)Math.Floor(Mr() * 3);
            Stones.Add(new SkipStone { Sx = x, Sz = z, A = a, N = n, Y0 = land.StandY(x, z) + .32 });
        }

        // updateStones(dt): the hops, a ring at each touch, gone on the shore or after the last hop
        public void UpdateStones(double dt)
        {
            int n = 0;
            for (int q = Stones.Count - 1; q >= 0; q--)
            {
                var s = Stones[q];
                double L = SKIP_L[s.K], d = .22 + L * .3;
                s.T += dt;
                double e = Math.Min(1, s.T / d), x = s.Sx + Math.Sin(s.A) * L * e, z = s.Sz + Math.Cos(s.A) * L * e;
                double y = (s.K == 0 ? s.Y0 + (LandShape.WATER - s.Y0) * e : LandShape.WATER) + Math.Sin(Math.PI * e) * (s.K == 0 ? .18 : .3 * L);
                if (e >= 1)
                {
                    if (!sites.WaterAt(CellAt(x, z))) { Stones.RemoveAt(q); continue; }
                    Ripple?.Invoke(x, z); s.Sx = x; s.Sz = z; s.K++; s.T = 0;
                    if (s.K >= s.N) { SkipN++; SkipBest = Math.Max(SkipBest, s.K); if (s.K >= 3) folk.ChronOnce(SKIP_CHRON); Stones.RemoveAt(q); continue; }
                }
                if (n < SKIP_N) { var M = StoneAt[n++]; M[0] = x + TerraMath.Wdx(x, z); M[1] = y; M[2] = z + TerraMath.Wdz(x, z); M[3] = s.T * 20; }
            }
            StoneN = n;
        }
    }
}
