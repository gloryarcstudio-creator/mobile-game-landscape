// The blackbird (step U187), the prototype's updateBlackbird149 in summer: by day, not in heavy rain or a storm, with the camera
// within 42, a blackbird comes (25 s in, then 60 to 110 s after each visit; 12 s when there is no place) to a free cell of
// lawn within 7 of the view (no path, water or shore, no resident near) that shows on the screen. It flies in low from 6 away
// (2.2 s), hops three times (only onto free ground at the same height), listens with its head tilted, then pecks (or hops
// and listens again), pulls a worm out of the ground in three jerks stepping back (2.4 s; the worm runs from its hole to the
// beak) and eats it (it hangs and shrinks); after two worms, when a resident comes within 1.1 or the conditions end, it flies
// off. The first worm goes into the chronicle, and near the view a message says so. Looks only: its calls are not ported,
// nothing is saved. Positions are on the grid; the drawing adds the ground's warp (wdx, wdz).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Blackbird : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U630
        public const string CHRON = "blackbird1";   // «На лужайке дрозд впервые вытянул из земли червяка»
        public const string WORM_T = "Дрозд вытянул из земли червяка";
        public const double SCALE = 1.6;            // DR_SC
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve;                    // eve
        public Func<double> RainK;                  // weather.k while it rains, else 0
        public Func<bool> Storm;                    // weather.cur === 'storm'
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public bool ReducedMotion;                  // reducedMotion: low hops, a still worm
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        // DR
        public bool On;
        public string St = "off";                   // off, in, hop, listen, peck, pull, eat, out
        public int C = -1, Hn, Lis, Worms, Pulls, N;
        public double Cool = 25, U, Dur = 1, X, Y, Z, Sx, Sy, Sz, Tx, Ty, Tz, Bx, Bz, Rot, Wx, Wy, Wz;
        // drawn: drD (YXZ: pitch, the turn, roll) at the warped place, 1.6; the wings while it flies, 1.6 × flick wide; the worm
        // from Hole to the beak's tip Tip (a unit cylinder along z, Len long, turned to look at the tip)
        public bool Shown, Flap, Worm;
        public double Pitch, Roll, Flick, Len;
        public double[] Hole = new double[3], Tip = new double[3];
        readonly LandShape land; readonly Lands lands; readonly Folk folk;

        public Blackbird(LandShape land, Lands lands, Folk folk, int seed = 187)
        {
            this.land = land; this.lands = lands; this.folk = folk;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // drWant(): by day, not in heavy rain or a storm, the camera within 42
        bool Want() => (Eve != null ? Eve() : 0) < .55 && !((RainK != null ? RainK() : 0) > .4) && !(Storm != null && Storm()) && CamDist() < 42;

        // freeGround58(c)
        bool Free(int c) => land.Heights[c] >= 2 && land.Obj[c] == 0 && !land.Thorny(c) && land.Bld[c] == 0 && land.BridgeAt[c] == 0 && land.StairCell[c] == 0
                            && land.Rock[c] == 0 && !lands.Hidden(c);

        // drCell(c): free lawn, no path, water or shore, no resident within 2
        bool Lawn(int c)
        {
            if (!Free(c) || land.Path[c] != 0 || folk.IsShore(c) || !land.Green(c)) return false;
            int i = c % land.W, j = c / land.W;
            return !folk.People.Exists(f => Math.Abs(f.X - i - .5) + Math.Abs(f.Z - j - .5) < 2);
        }

        bool Near(double d) => folk.People.Exists(f => Math.Abs(f.X - X) + Math.Abs(f.Z - Z) < d);

        double[] Screen(double x, double y, double z) => Project != null ? Project(x, y, z) : new double[3];

        // the beak's tip (0, .085, .098 on the body) with the body at pitch p and roll r: drV.set(...).applyMatrix4(drD.matrix)
        double[] Beak(double p, double r)
        {
            double vy = .085 * SCALE, vz = .098 * SCALE;
            double cr = Math.Cos(r), sr = Math.Sin(r), ax = -vy * sr, ay = vy * cr;
            double cp = Math.Cos(p), sp = Math.Sin(p), by = ay * cp - vz * sp, bz = ay * sp + vz * cp;
            double cy = Math.Cos(Rot), sy = Math.Sin(Rot);
            return new[] { X + TerraMath.Wdx(X, Z) + ax * cy + bz * sy, Y + by, Z + TerraMath.Wdz(X, Z) - ax * sy + bz * cy };
        }

        // drStart(): up to 20 cells of lawn tried at random until one shows on the screen
        bool Start()
        {
            int ci = (int)Math.Floor(CamX()), cj = (int)Math.Floor(CamZ());
            var L = new List<int>();
            for (int j = cj - 7; j <= cj + 7; j++)
                for (int i = ci - 7; i <= ci + 7; i++)
                    if (land.Inb(i, j) && Lawn(land.Idx(i, j))) L.Add(land.Idx(i, j));
            for (int q = 0; q < 20 && L.Count > 0; q++)
            {
                int k = (int)Math.Floor(Rand() * L.Count), c = L[k];
                L.RemoveAt(k);
                double cx = c % land.W + .5, cz = c / land.W + .5;
                var v = Screen(cx + TerraMath.Wdx(cx, cz), land.StandY(cx, cz), cz + TerraMath.Wdz(cx, cz));
                if (v[2] >= 1 || Math.Abs(v[0]) > .75 || Math.Abs(v[1]) > .7) continue;
                double a = Rand() * 6.283;
                On = true; St = "in"; U = 0; Dur = 2.2; C = c;
                Sx = cx + Math.Sin(a) * 6; Sy = land.StandY(cx, cz) + 2; Sz = cz + Math.Cos(a) * 6; Tx = cx; Ty = land.StandY(cx, cz); Tz = cz;
                Hn = 0; Lis = 0; Worms = 0;
                X = Sx; Y = Sy; Z = Sz; Rot = Math.Atan2(Tx - Sx, Tz - Sz); N++;
                return true;
            }
            return false;
        }

        // drHop(): a hop of .26 onto free ground at the same height (six tries), else listen
        void Hop()
        {
            for (int q = 0; q < 6; q++)
            {
                double a = Rand() * 6.283, nx = X + Math.Sin(a) * .26, nz = Z + Math.Cos(a) * .26;
                int c = Guide.CellAt(land, nx, nz);
                if (Free(c) && !folk.IsShore(c) && land.Heights[c] == land.Heights[Guide.CellAt(land, X, Z)])
                {
                    St = "hop"; U = 0; Dur = .32; Sx = X; Sz = Z; Tx = nx; Tz = nz; Rot = a;
                    return;
                }
            }
            St = "listen"; U = 0; Dur = 1.2; Lis++;
        }

        // drOut(): off 7 away and 2.2 up
        void Out()
        {
            double a = Rand() * 6.283;
            St = "out"; U = 0; Dur = 2.4; Sx = X; Sy = Y; Sz = Z; Tx = X + Math.Sin(a) * 7; Tz = Z + Math.Cos(a) * 7; Ty = Y + 2.2; Rot = a; Worm = false;
        }

        // updateBlackbird149(dt, t)
        public void Update(double dt, double t)
        {
            if (!On)
            {
                Shown = Flap = Worm = false;
                if (!Want() || (Cool -= dt) > 0) return;
                Cool = Start() ? 60 + Rand() * 50 : 12;
                return;
            }
            if (St != "in" && St != "out" && (!Want() || Near(1.1)))
            {
                Out();
                if (TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 12 && CamDist() < 40) { this.Beep(1900, .04, .008, "square", 1500); this.Beep(1900, .04, .008, "square", 1500, .12); }
            }
            U += dt;
            double e = Math.Min(1, U / Dur), m = ReducedMotion ? 0 : 1, pitch = 0, roll = 0, hopY = 0; bool wing = false;
            if (St == "in" || St == "out")
            {
                double s3 = e * e * (3 - 2 * e);
                X = Sx + (Tx - Sx) * s3; Z = Sz + (Tz - Sz) * s3; Y = Sy + (Ty - Sy) * s3;
                wing = St == "out" || e < .92; pitch = St == "in" && e > .8 ? -.3 : .1;
                if (e >= 1)
                {
                    if (St == "in") { Hn = 3; Hop(); }
                    else { On = false; St = "off"; Shown = Flap = Worm = false; return; }
                }
            }
            else if (St == "hop")
            {
                X = Sx + (Tx - Sx) * e; Z = Sz + (Tz - Sz) * e; hopY = Math.Sin(Math.PI * e) * .05 * (m != 0 ? m : .4); pitch = -.1;
                if (e >= 1)
                {
                    if (--Hn > 0) Hop();
                    else { St = "listen"; U = 0; Dur = 1.1 + Rand() * .5; Lis++; }
                }
            }
            else if (St == "listen")
            {
                roll = Math.Min(1, Math.Min(e * 4, (1 - e) * 4)) * .38; pitch = .1;
                if (e >= 1)
                {
                    if (Lis >= 2 || Rand() < .55) { St = "peck"; U = 0; Dur = .35; }
                    else { Hn = 2; Hop(); }
                }
            }
            else if (St == "peck")
            {
                pitch = .75 * Math.Sin(Math.PI / 2 * e);
                if (e >= 1)
                {
                    Y = land.StandY(X, Z);
                    var b = Beak(.75, 0);
                    Wx = b[0]; Wz = b[2]; Wy = Y + .004; St = "pull"; U = 0; Dur = 2.4; Pulls++; Bx = X; Bz = Z;
                }
            }
            else if (St == "pull")
            {
                int k = Math.Min(2, (int)Math.Floor(e * 3));
                double v = e * 3 - k, j = (k + Math.Min(1, v / .3)) / 3;
                pitch = .75 - 1.05 * j; X = Bx - Math.Sin(Rot) * .06 * j; Z = Bz - Math.Cos(Rot) * .06 * j;
                if (Math.Floor(e * 3) != Math.Floor(Math.Max(0, U - dt) / Dur * 3) && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 10 && CamDist() < 36) this.Beep(300 + k * 60, .05, .006, "triangle", 220);
                if (e >= 1)
                {
                    St = "eat"; U = 0; Dur = 1.6; Worms++;
                    if (ChronOnce != null && ChronOnce(CHRON) && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 16) Toast?.Invoke(WORM_T, 3.2f);
                }
            }
            else if (St == "eat")
            {
                pitch = -.25 - ((e > .35 && e < .5) || (e > .7 && e < .85) ? .2 : 0);
                if (e >= 1)
                {
                    if (Worms >= 2) Out();
                    else { Lis = 0; Hn = 2 + (int)Math.Floor(Rand() * 2); Hop(); }
                }
            }
            if (St != "in" && St != "out") Y = land.StandY(X, Z) + hopY;
            Shown = true; Pitch = pitch; Roll = roll;
            Worm = false;
            if (St == "pull" || St == "eat")
            {
                Tip = Beak(pitch, roll);
                if (St == "pull") Hole = new[] { Wx, Wy, Wz };
                else Hole = new[] { Tip[0] + Math.Sin(t * 9) * .01 * m, Tip[1] - .075 * (1 - e), Tip[2] + Math.Cos(t * 7) * .01 * m };
                double dx = Hole[0] - Tip[0], dy = Hole[1] - Tip[1], dz = Hole[2] - Tip[2];
                Len = Math.Sqrt(dx * dx + dy * dy + dz * dz);
                Worm = Len > .004;
            }
            Flap = wing; Flick = wing ? .3 + .7 * Math.Abs(Math.Sin(t * 16)) : 0;
        }
    }
}
