// A pied kingfisher at the warm land's lake (step U384), the prototype's updatePgz507 (PGZ, pgzAvoid, pgzDry, pgzSite, pgzTop,
// pgzOk, pgzHunt, pgzFly): every 8 s, until found or when its perch is taken, the place is looked for: the lake's water points (the
// elephants' lake: land 7 cells under height 2 within 4.6 of its middle, 4×4 a cell, .15 deep or more), 1.8 from the elephants'
// shore and home spots and 1.5 from the hippo, the jacanas, the black heron and the fish eagle's tree; the perch a free dry land 7
// point (2×2 a cell, standing .04 above the water, no object, building, path, rock, bridge or stair) with lake water .35 or .7 off,
// 2 from those same spots and with 6 or more of the water points .8–2.2 out (where it hovers); more of them first. A reed stick
// leaning to the water holds the bird (white with a black crest, back, breast bands and long black bill; wings while flying). It
// perches 3–6 s (tail flicks, head turns), flies out (1.2 s), hovers .45 over the water on whirring wings (1.5–3 s), plunges head
// first (.3 s, a splash ring), stays under .25 s and rises (.45 s) with a fish six times in ten: then it flies back, beats the fish
// on the stick three times (1 s) and swallows it (.5 s); after a miss it hovers again, after two it goes back. Shown while land 7
// is open, the view under 30 and the perch within 14 of it; it fades in and out. The chronicle and a message on the first catch seen
// near. Looks and sound.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class PiedKingfisher
    {
        public const string CHRON = "pgz507";       // «У озера на Тёплой земле пегий зимородок трепетал крыльями над водой, а потом камнем бросился вниз и вынырнул с рыбкой в клюве»
        public const string SEEN_T = "Пегий зимородок поймал рыбку";
        public const double SIZE = 2.0;             // PGZ_S
        public const int NR = 2, RING = 0xf4fbff;   // splash rings drawn; their colour (at .65, see-through)
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.pgzHold)
        public Func<string, bool> ChronOnce;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)
        public event Action<string, float> Toast;

        public enum Doing { Perch, Out, Hover, Dive, Under, Rise, Back, Whack, Gulp }
        public sealed class Splash { public double X, Z, T; }      // a splash ring

        // PGZ
        public double K, Chk, X, Z, Y, Ty, Wd, T = 3, U, Bx, By, Bz, Bh, Pitch, Wph, MinFly = 9, MaxOff, Tt;
        public int Sites, C = -1, Miss, Hovers, Dives, Catches, Misses, Whacks, Wk = -1;   // Wk: PGZ.wk (undefined at first, as -1)
        public bool Init, Said, Fish, Wing;
        public Doing St;
        public List<double[]> H = new List<double[]>();   // the hover points [x, z]
        public double[] Hp, Fr;                     // where it hovers [x, y, z]; where the flight began [x, y, z]
        public List<Splash> R = new List<Splash>();
        public readonly int[] Why = new int[5];     // PGZ.why: water points, dry points, near water, far, enough hover points
        // drawn while Shown: the stick at StickAt [x, y, z, turn about y, about z, about x, size] (Euler YZX); while BirdShown the bird
        // at BodyAt (as StickAt); NWing wings on it moved (0, .045, ±.014) (WingZ) and turned WingA about x; while FishShown the fish
        // on the bird moved (.09, .048, 0) and turned π/2 about y; NRing splash rings at RingAt [x, y, z, size, squashed size in y]
        public bool Shown, BirdShown, FishShown;
        public int NWing, NRing;
        public readonly double[] StickAt = new double[7], BodyAt = new double[7], WingZ = { .014, -.014 }, WingA = new double[2];
        public readonly double[][] RingAt = new double[NR][];
        readonly LandShape land; readonly Lands lands; readonly Elephants ele; readonly Hippo bgm; readonly Jacanas jcn; readonly BlackHeron cpl; readonly FishEagle orl;

        public PiedKingfisher(LandShape land, Lands lands, Elephants ele, Hippo bgm, Jacanas jcn, BlackHeron cpl, FishEagle orl, int seed = 507)
        {
            this.land = land; this.lands = lands; this.ele = ele; this.bgm = bgm; this.jcn = jcn; this.cpl = cpl; this.orl = orl;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < NR; k++) RingAt[k] = new double[5];
        }

        // pgzAvoid(): [x, z, how far] to keep off
        public List<double[]> Avoid()
        {
            var A = new List<double[]>();
            if (ele.Init) { A.Add(new[] { ele.Sp[0], ele.Sp[1], 1.8 }); A.Add(new[] { ele.Hp[0], ele.Hp[1], 1.8 }); }
            if (bgm.Init) A.Add(new[] { bgm.X, bgm.Z, 1.5 });
            if (jcn.Init) A.Add(new[] { jcn.X, jcn.Z, 1.5 });
            if (cpl.Init) A.Add(new[] { cpl.X, cpl.Z, 1.5 });
            if (orl.Init && orl.C >= 0) { var t = orl.TrunkAt(orl.C); A.Add(new[] { t[0], t[1], 1.5 }); }
            return A;
        }

        // pgzDry(x, z): a free dry land 7 point
        public bool Dry(double x, double z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            if (!land.Inb(i, j)) return false;
            int c = land.Idx(i, j);
            if (land.Region[c] != 7 || land.Obj[c] != 0 || land.Bld[c] != 0 || land.Path[c] != 0 || land.Rock[c] != 0 || land.BridgeAt[c] != 0 || land.StairCell[c] != 0 || lands.Hidden(c)) return false;
            return land.Underfoot(x, z) >= LandShape.WATER + .04;
        }

        // pgzSite()
        void Site()
        {
            Sites++;
            Array.Clear(Why, 0, Why.Length);
            var A = Avoid();
            bool Far(double x, double z, double m)
            {
                foreach (var p in A) if (!(TerraMath.JsHypot(x - p[0], z - p[1]) >= p[2] * m)) return false;
                return true;
            }
            double LX = Elephants.LX, LZ = Elephants.LZ, W = LandShape.WATER;
            var Wp = new List<double[]>();
            for (int j = (int)Math.Floor(LZ - 5); j <= (int)Math.Ceiling(LZ + 5); j++)
                for (int i = (int)Math.Floor(LX - 5); i <= (int)Math.Ceiling(LX + 5); i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    if (land.Region[c] != 7 || land.Heights[c] >= 2 || land.BridgeAt[c] != 0 || TerraMath.JsHypot(i + .5 - LX, j + .5 - LZ) >= 4.6) continue;
                    for (int b = 0; b < 4; b++)
                        for (int a = 0; a < 4; a++)
                        {
                            double x = i + .125 + a * .25, z = j + .125 + b * .25;
                            if (W - land.Below(x, z) < .15 || !Far(x, z, 1)) continue;
                            Wp.Add(new[] { x, z });
                        }
                }
            Why[0] = Wp.Count;
            double[] best = null; List<double[]> bH = null; double bs = -1e9;
            for (int j = (int)Math.Floor(LZ - 7); j <= (int)Math.Ceiling(LZ + 7); j++)
                for (int i = (int)Math.Floor(LX - 7); i <= (int)Math.Ceiling(LX + 7); i++)
                    for (int b = 0; b < 2; b++)
                        for (int a = 0; a < 2; a++)
                        {
                            double x = i + .25 + a * .5, z = j + .25 + b * .5;
                            if (!Dry(x, z)) continue;
                            Why[1]++;
                            bool sh = false;
                            for (int q = 0; q < 12 && !sh; q++)
                            {
                                double t = q * .5236;
                                foreach (double r in new[] { .35, .7 })
                                {
                                    double px = x + Math.Cos(t) * r, pz = z + Math.Sin(t) * r;
                                    if (land.Inb((int)Math.Floor(px), (int)Math.Floor(pz)) && W - land.Below(px, pz) >= .08) { sh = true; break; }
                                }
                            }
                            if (!sh) continue;
                            Why[2]++;
                            if (!Far(x, z, 2 / 1.8)) continue;
                            Why[3]++;
                            var Hs = Wp.FindAll(p => { double dd = TerraMath.JsHypot(p[0] - x, p[1] - z); return dd >= .8 && dd <= 2.2; });
                            if (Hs.Count < 6) continue;
                            Why[4]++;
                            double sc = Hs.Count + .01 * TerraMath.Hash(x * 1.3, z * 2.1);
                            if (sc > bs) { bs = sc; best = new[] { x, z }; bH = Hs; }
                        }
            if (best == null) { Init = false; return; }   // «Нет берега для зимородка»
            X = best[0]; Z = best[1]; H = bH; C = land.Idx((int)Math.Floor(X), (int)Math.Floor(Z)); Y = land.Underfoot(X, Z);
            double sx = 0, sz = 0;
            foreach (var p in H) { sx += p[0] - X; sz += p[1] - Z; }
            Wd = Math.Atan2(sz, sx); Ty = Y + .36 * Math.Cos(.25); St = Doing.Perch; T = 3; Fish = false; R = new List<Splash>();
            var tp = Top(); Bx = tp[0]; By = tp[1]; Bz = tp[2]; Bh = Wd; Init = true;
        }

        // pgzTop(): the stick's top, where it perches
        public double[] Top() => new[] { X + Math.Cos(Wd) * .36 * Math.Sin(.25), Y + .36 * Math.Cos(.25), Z + Math.Sin(Wd) * .36 * Math.Sin(.25) };

        public bool Ok() => Init && lands.LandOpen(7) && CamDist() < 30 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 14;   // pgzOk

        // pgzHunt() (G.pgzHunt): false when there is no kingfisher or it is already out
        public bool Hunt()
        {
            if (!Init) return false;                // «Нет зимородка»
            if (St != Doing.Perch) return false;    // «Зимородок уже охотится»
            var h = H[(int)Math.Floor(Rand() * H.Count)];
            Hp = new[] { h[0], LandShape.WATER + .45, h[1] }; Fr = new[] { Bx, By, Bz }; St = Doing.Out; U = 0; Miss = 0;
            return true;
        }

        // pgzFly(T, u, arc)
        void Fly(double[] to, double u, double arc)
        {
            double e = u * u * (3 - 2 * u); var F = Fr;
            Bx = F[0] + (to[0] - F[0]) * e; Bz = F[2] + (to[2] - F[2]) * e; By = F[1] + (to[1] - F[1]) * e + arc * Math.Sin(Math.PI * u);
        }

        // updatePgz507(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt), W = LandShape.WATER;
            if (!lands.LandOpen(7)) { if (Init) { Init = false; K = 0; } Shown = false; return; }
            if ((Chk -= d) <= 0) { Chk = 8; if (!Init || (St == Doing.Perch && !Dry(X, Z))) Site(); }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Shown = false; return; }
            double Kk = K, S = SIZE * Kk;
            bool near = CamDist() < 24 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 10;
            double pitch = 0; bool wing = false;
            if (!Hold)
            {
                Tt += d; U += d; var top = Top();
                if (St == Doing.Perch)
                {
                    Bx = top[0]; By = top[1]; Bz = top[2]; Bh = Wd + .5 * Math.Sin(Tt * .7);
                    pitch = .15 * Math.Max(0, Math.Sin(Tt * 5)) * (Math.Sin(Tt * .9) > .6 ? 1 : 0);
                    if ((T -= d) <= 0) { T = 3 + Rand() * 3; Hunt(); }
                }
                else if (St == Doing.Out)
                {
                    wing = true; double u = Math.Min(1, U / 1.2); Fly(Hp, u, .25); Bh = Math.Atan2(Hp[2] - Fr[2], Hp[0] - Fr[0]);
                    if (u >= 1) { St = Doing.Hover; U = 0; T = 1.5 + Rand() * 1.5; Hovers++; }
                }
                else if (St == Doing.Hover)
                {
                    wing = true; Bx = Hp[0]; Bz = Hp[2]; By = Hp[1] + .015 * Math.Sin(Tt * 9); pitch = -.25;
                    if (U >= T) { St = Doing.Dive; U = 0; }
                }
                else if (St == Doing.Dive)
                {
                    double e = Math.Min(1, U / .3); By = Hp[1] + (W - .02 - Hp[1]) * e * e; pitch = -1.45;
                    if (e >= 1)
                    {
                        St = Doing.Under; U = 0; Dives++; R.Add(new Splash { X = Bx, Z = Bz, T = 0 });
                        if (near) Tone?.Invoke(620, .07, .014, "sine", -260, 0);
                    }
                }
                else if (St == Doing.Under)
                {
                    By = W - .06; pitch = -1.45;
                    if (U >= .25)
                    {
                        St = Doing.Rise; U = 0;
                        if (Rand() < .6)
                        {
                            Fish = true; Catches++;
                            if (!Said && near && Kk > .5) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                        }
                        else { Misses++; Miss++; }
                    }
                }
                else if (St == Doing.Rise)
                {
                    wing = true; double e = Math.Min(1, U / .45); By = W - .06 + (.36) * e; pitch = .6 * (1 - e);
                    if (e >= 1)
                    {
                        U = 0; Fr = new[] { Bx, By, Bz };
                        if (Fish || Miss >= 2) St = Doing.Back;
                        else { var h = H[(int)Math.Floor(Rand() * H.Count)]; Hp = new[] { h[0], W + .45, h[1] }; St = Doing.Out; }
                    }
                }
                else if (St == Doing.Back)
                {
                    wing = true; double u = Math.Min(1, U / 1.2); Fly(top, u, .2); Bh = Math.Atan2(top[2] - Fr[2], top[0] - Fr[0]);
                    if (u >= 1)
                    {
                        U = 0; Bh = Wd;
                        if (Fish) St = Doing.Whack;
                        else { St = Doing.Perch; T = 2 + Rand() * 2; }
                    }
                }
                else if (St == Doing.Whack)
                {
                    Bx = top[0]; By = top[1]; Bz = top[2];
                    int k = (int)Math.Floor(U / .33); double ph = (U % .33) / .33;
                    Bh = Wd + .9 * Math.Sin(Math.PI * ph) * (k % 2 != 0 ? 1 : -1); pitch = -.35 * Math.Sin(Math.PI * ph);
                    if (Wk != k && ph > .5 && k < 3) { Wk = k; Whacks++; if (near) Tone?.Invoke(240, .03, .01, "square", -60, 0); }
                    if (U >= 1) { St = Doing.Gulp; U = 0; Wk = -1; }
                }
                else if (St == Doing.Gulp)
                {
                    Bx = top[0]; By = top[1]; Bz = top[2]; Bh = Wd; pitch = .6 * Math.Sin(Math.PI * Math.Min(1, U / .5));
                    if (U >= .3) Fish = false;
                    if (U >= .5) { St = Doing.Perch; T = 3 + Rand() * 3; }
                }
                if ((St == Doing.Out || St == Doing.Hover || St == Doing.Rise || St == Doing.Back) && U > .05)
                {
                    double gy = Math.Max(W, land.Underfoot(Bx, Bz));
                    MinFly = Math.Min(MinFly, By - gy + (St == Doing.Rise ? 1 : 0));
                }
                MaxOff = Math.Max(MaxOff, TerraMath.JsHypot(Bx - X, Bz - Z)); Pitch = pitch; Wing = wing;
                foreach (var r in R) r.T += d;
                R = R.FindAll(r => r.T < .9);
            }
            Shown = true;
            StickAt[0] = X; StickAt[1] = Y; StickAt[2] = Z; StickAt[3] = -Wd; StickAt[4] = -.25; StickAt[5] = 0; StickAt[6] = Kk;
            BirdShown = St != Doing.Under; NWing = 0;
            if (BirdShown)
            {
                BodyAt[0] = Bx; BodyAt[1] = By; BodyAt[2] = Bz; BodyAt[3] = -Bh; BodyAt[4] = Pitch; BodyAt[5] = 0; BodyAt[6] = S;
                if (Wing)
                {
                    double ph = St == Doing.Hover ? .2 + .6 * Math.Sin(Tt * 60) : .1 + .75 * Math.Sin(Tt * 26);
                    WingA[0] = -ph; WingA[1] = Math.PI + ph; NWing = 2;
                }
            }
            FishShown = Fish && St != Doing.Under;
            NRing = 0;
            foreach (var r in R)
            {
                if (NRing >= NR) break;
                double sc = (.04 + .22 * r.T) * Kk, th = Math.Max(.2, 1 - r.T);
                var m = RingAt[NRing++]; m[0] = r.X; m[1] = W + .004; m[2] = r.Z; m[3] = sc; m[4] = sc * th;
            }
        }
    }
}
