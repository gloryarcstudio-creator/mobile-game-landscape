// The rowing race (step U547), the prototype's updateRgt338: in the log raft's weather and with no raft out, every 300 to 480 s
// two rowing boats (red and blue) race along a stretch of water near the view: a point 1 to 7 from it, on screen; of eight
// headings, the line where both lanes (.7 to either side) and the middle are free water (no object on the ±.35 cross, no
// building within .9) for 5.5 cells or more (at most 9), the most side-on to the camera. The boats grow in over .8 s, a whistle
// at 1.6 s, off at 2. Each stroke takes 1.1 s (drive .45: blades in, sweep, the rower leans back, the boat surges; recovery
// .55); speed .5 to .55 × (.55 + .9 × surge), with a late kick past 60 %. The first to L − .6 wins and raises its oars; both
// drift, and fade 3 s after the second finishes. Ripples at each catch and a wake ring every .9 s. The first race near the view
// goes in the chronicle with a message naming the winner. Looks and sound only: nothing is saved.
using System;

namespace TerraMir.Core
{
    public sealed class RaceBoat
    {
        public double S, Ph, Sp, Kick, Fin, Dr, A, P, Lean, Sg, O;
    }

    public sealed class BoatRace : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U631
        public const double SC = 1.3, LANE = .7;       // RGT_S, RGT_O
        public const double BENCH = .145;             // step U823: the rower sits before the oarlocks towards the bow, so the handles are at the hands and not behind the back
        public const string CHRON = "rgt1";           // «На воде впервые прошли гонки на лодках»
        public static readonly int[] COL = { 0xc8403a, 0x3a62b0 };   // RGT_COL: red, blue

        public Func<double> Rand;                     // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 35, CamPX = () => 0, CamPZ = () => 30, WaterY = () => .93;
        public Func<double, double, double, double[]> Project;   // a point to the screen
        public Action<double, double> Ripple;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public bool Reduced;                          // reducedMotion

        public bool On, Said;
        public double Cool = 150, X0, Z0, Dx, Dz = 1, L, Ry, U, End, Wk;
        public int N, Win = -1;
        public readonly RaceBoat[] B = { new RaceBoat(), new RaceBoat() };
        public bool Shown;                            // rgtB.count
        public readonly double[][] Hull = { new double[16], new double[16] }, Rower = { new double[16], new double[16] };
        public readonly double[][] Oar = { new double[16], new double[16], new double[16], new double[16] };   // three.js matrices

        readonly LandShape land; readonly LogRaft raft;

        public BoatRace(LandShape land, LogRaft raft, int seed = 338)
        {
            this.land = land; this.raft = raft;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        public bool Ok() => raft.Ok() && !raft.On;    // rgtOk

        int CellAt(double x, double z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            return land.Inb(i, j) ? land.Idx(i, j) : -1;
        }

        static readonly double[][] RING = { new[] { 0.0, 0 }, new[] { .35, 0 }, new[] { -.35, 0 }, new[] { 0, .35 }, new[] { 0, -.35 }, new[] { .9, 0 }, new[] { -.9, 0 }, new[] { 0, .9 }, new[] { 0, -.9 },
                                            new[] { .7, .7 }, new[] { -.7, .7 }, new[] { .7, -.7 }, new[] { -.7, -.7 } };

        bool Free(double x, double z)
        {
            if (!raft.Wet(x, z)) return false;
            foreach (var o in RING)
            {
                int c = CellAt(x + o[0], z + o[1]);
                if (c >= 0 && (land.Bld[c] != 0 || land.Obj[c] != 0 && Math.Abs(o[0]) + Math.Abs(o[1]) < .5)) return false;
            }
            return true;
        }
        bool Lanes(double x, double z, double px, double pz) => Free(x + px * LANE, z + pz * LANE) && Free(x - px * LANE, z - pz * LANE) && Free(x, z);

        // rgtSpot
        bool Spot(out double x0, out double z0, out double sdx, out double sdz, out double sl)
        {
            x0 = z0 = sdx = sdz = sl = 0;
            double ux = CamPX() - CamX(), uz = CamPZ() - CamZ(), ul = TerraMath.JsHypot(ux, uz); if (ul == 0) ul = 1; ux /= ul; uz /= ul;
            bool found = false; double bestSc = 0;
            for (int q = 0; q < 90 && !found; q++)
            {
                double a = Rand() * 6.283, d = 1 + Rand() * 6, x = CamX() + Math.Sin(a) * d, z = CamZ() + Math.Cos(a) * d;
                if (!raft.Wet(x, z)) continue;
                var v = Project != null ? Project(x + TerraMath.Wdx(x, z), WaterY(), z + TerraMath.Wdz(x, z)) : new double[] { 0, 0, 0 };
                if (v[2] >= 1 || Math.Abs(v[0]) > .6 || Math.Abs(v[1]) > .6) continue;
                for (int r = 0; r < 8; r++)
                {
                    double h = r * .785, dx = Math.Sin(h), dz = Math.Cos(h), px = dz, pz = -dx, f = 0, bk = 0;
                    while (f < 7 && Lanes(x + dx * (f + .5), z + dz * (f + .5), px, pz)) f += .5;
                    while (bk < 7 && Lanes(x - dx * (bk + .5), z - dz * (bk + .5), px, pz)) bk += .5;
                    if (f + bk < 5.5) continue;
                    double l = Math.Min(9, f + bk), sc = Math.Abs(dx * ux + dz * uz) * 3 - l * .15;
                    if (!found || sc < bestSc) { found = true; bestSc = sc; x0 = x - dx * bk + dx * (f + bk - l) / 2; z0 = z - dz * bk + dz * (f + bk - l) / 2; sdx = dx; sdz = dz; sl = l; }
                }
            }
            return found;
        }

        // rgtStart
        public bool Start(bool any)
        {
            if (On || !any && !Ok()) return false;
            if (!Spot(out double x0, out double z0, out double dx, out double dz, out double l)) return false;
            On = true; X0 = x0; Z0 = z0; Dx = dx; Dz = dz; L = l; Ry = Math.Atan2(dx, dz); U = 0; End = 0; Win = -1; Said = false; Wk = 0;
            for (int i = 0; i < 2; i++)
            {
                var b = B[i] = new RaceBoat { S = .45 };
                b.Ph = Rand() * .2; b.Sp = .5 + Rand() * .05; b.Kick = Rand() * .12; b.Fin = -1; b.Dr = 0; b.A = .5; b.P = .05; b.Lean = -.2; b.Sg = 0;
            }
            N++;
            return true;
        }

        // rgtStroke(f): oar sweep A (+ toward the bow), blade dip P (+ down), rower lean (+ back toward the bow), surge
        static void Stroke(double f, out double a, out double p, out double lean, out double sg)
        {
            if (f < .45)
            {
                double e = f / .45;
                a = .55 - TerraMath.SStep(0, 1, e); p = .28 * Math.Min(1, e * 6) * (1 - TerraMath.SStep(.85, 1, e)); lean = -.25 + .45 * TerraMath.SStep(0, 1, e); sg = Math.Sin(Math.PI * e);
                return;
            }
            double e2 = (f - .45) / .55;
            a = -.45 + TerraMath.SStep(0, 1, e2); p = 0; lean = .2 - .45 * TerraMath.SStep(0, 1, e2); sg = 0;
        }

        // rgtW: a point of the boat (local x, z) on the water
        void W(RaceBoat b, double lx, double lz, out double x, out double z)
        {
            double c = Math.Cos(Ry), sn = Math.Sin(Ry), bx = X0 + Dx * b.S + Dz * b.O, bz = Z0 + Dz * b.S - Dx * b.O;
            x = bx + (lx * c + lz * sn) * SC; z = bz + (-lx * sn + lz * c) * SC;
        }

        static void PutYXZ(double[] m, double px, double py, double pz, double rx, double ry, double rz, double s)
        {
            double a = Math.Cos(rx), b = Math.Sin(rx), c = Math.Cos(ry), d = Math.Sin(ry), e = Math.Cos(rz), f = Math.Sin(rz);
            double ce = c * e, cf = c * f, de = d * e, df = d * f;
            m[0] = (ce + df * b) * s; m[1] = a * f * s; m[2] = (cf * b - de) * s; m[3] = 0;
            m[4] = (de * b - cf) * s; m[5] = a * e * s; m[6] = (df + ce * b) * s; m[7] = 0;
            m[8] = a * d * s; m[9] = -b * s; m[10] = a * c * s; m[11] = 0;
            m[12] = px; m[13] = py; m[14] = pz; m[15] = 1;
        }
        static void Move(double[] m, double x, double y, double z) { for (int i = 0; i < 3; i++) m[12 + i] += m[i] * x + m[4 + i] * y + m[8 + i] * z; }
        static void TurnX(double[] m, double a)
        {
            double c = Math.Cos(a), s = Math.Sin(a);
            for (int i = 0; i < 3; i++) { double m1 = m[4 + i], m2 = m[8 + i]; m[4 + i] = m1 * c + m2 * s; m[8 + i] = m2 * c - m1 * s; }
        }
        static void TurnY(double[] m, double a)
        {
            double c = Math.Cos(a), s = Math.Sin(a);
            for (int i = 0; i < 3; i++) { double m0 = m[i], m2 = m[8 + i]; m[i] = m0 * c - m2 * s; m[8 + i] = m0 * s + m2 * c; }
        }
        static void TurnZ(double[] m, double a)
        {
            double c = Math.Cos(a), s = Math.Sin(a);
            for (int i = 0; i < 3; i++) { double m0 = m[i], m1 = m[4 + i]; m[i] = m0 * c + m1 * s; m[4 + i] = m1 * c - m0 * s; }
        }

        public void Update(double dt, double t)
        {
            if (!On)
            {
                if ((Cool -= dt) <= 0) { Cool = 30; if (Ok() && Start(false)) Cool = 999; }
                if (Shown) Shown = false;
                return;
            }
            double u0 = U; U += dt; double u = U;
            bool near = TerraMath.JsHypot(X0 + Dx * L / 2 - CamX(), Z0 + Dz * L / 2 - CamZ()) < 14 && CamDist() < 45 && CamDist() < 42;
            double m = Reduced ? .4 : 1;
            if (u0 < 1.6 && u >= 1.6 && near) this.Beep(2300, .32, .025, "sine", 2100);
            bool go = u >= 2; int fins = 0;
            for (int i = 0; i < 2; i++)
            {
                var b = B[i]; b.O = i != 0 ? -LANE : LANE;
                if (go && b.Fin < 0)
                {
                    double f0 = b.Ph % 1; b.Ph += dt / 1.1; double f = b.Ph % 1;
                    Stroke(f, out b.A, out b.P, out b.Lean, out b.Sg);
                    b.S += b.Sp * (.55 + .9 * b.Sg) * (1 + (b.S > L * .6 ? b.Kick : 0)) * dt;
                    if (f < f0 && near)
                        foreach (int sd in new[] { 1, -1 }) { W(b, sd * (.13 + .42 * Math.Cos(b.A)), .04 + .42 * Math.Sin(b.A), out double rx, out double rz); Ripple?.Invoke(rx, rz); }
                    if (b.S >= L - .6)
                    {
                        b.Fin = u; b.Dr = .35;
                        if (Win < 0)
                        {
                            Win = i;
                            if (near) { this.Beep(660, .12, .03, "triangle"); this.Beep(880, .2, .03, "triangle", 0, .13); }
                            if (near && !Said) { Said = true; if (ChronOnce == null || ChronOnce(CHRON)) Toast?.Invoke("Гонки на лодках: первой пришла " + (i != 0 ? "синяя" : "красная") + " лодка", 3.2f); }
                        }
                    }
                }
                else if (b.Fin >= 0)
                {
                    fins++; b.S += b.Dr * dt; b.Dr = Math.Max(0, b.Dr - dt * .2); bool w = i == Win;
                    b.A += ((w ? 0 : .05) - b.A) * Math.Min(1, dt * 4); b.P += ((w ? -.55 : .12) - b.P) * Math.Min(1, dt * 4); b.Lean += ((w ? .1 : .05) - b.Lean) * Math.Min(1, dt * 4); b.Sg = 0;
                }
                else { b.A = .5; b.P = .06; b.Lean = -.15; b.Sg = 0; }
            }
            if (go && near && (Wk -= dt) <= 0)
            {
                Wk = .9;
                foreach (var b in B) if (b.Fin < 0) { W(b, 0, -.36, out double rx, out double rz); Ripple?.Invoke(rx, rz); }
            }
            if (End == 0 && (fins == 2 && u > Math.Max(B[0].Fin, B[1].Fin) + 3 || u > 70)) End = u;
            if (End != 0 && u > End + .8) { On = false; Cool = 300 + Rand() * 180; Shown = false; return; }
            double g = Math.Max(.001, TerraMath.SStep(0, .8, u) * (End != 0 ? 1 - TerraMath.SStep(0, .8, u - End) : 1)) * SC, wy = WaterY();
            int no = 0;
            for (int i = 0; i < 2; i++)
            {
                var b = B[i]; double bx = X0 + Dx * b.S + Dz * b.O, bz = Z0 + Dz * b.S - Dx * b.O;
                var h = Hull[i];
                PutYXZ(h, bx + TerraMath.Wdx(bx, bz), wy - .022 * g / SC + .006 * Math.Sin(t * 2.1 + i) * m, bz + TerraMath.Wdz(bx, bz),
                       -.035 * b.Sg * m + .01 * Math.Sin(t * 1.7 + i * 2) * m, Ry, .012 * Math.Sin(t * 1.3 + i) * m, g);
                var r = Rower[i]; Array.Copy(h, r, 16); Move(r, 0, .075, land.Canopy != null ? BENCH : -.04); TurnY(r, Math.PI); TurnX(r, -b.Lean * m);
                foreach (int sd in new[] { 1, -1 })
                {
                    var o = Oar[no++]; Array.Copy(h, o, 16); Move(o, sd * .13, .1, .04); TurnY(o, -sd * b.A); TurnZ(o, -sd * b.P);
                    for (int k = 0; k < 3; k++) o[k] *= sd;
                }
            }
            Shown = true;
        }
    }
}
