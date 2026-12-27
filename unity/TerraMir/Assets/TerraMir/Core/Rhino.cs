// A rhinoceros on the warm land's meadow (step U307), the prototype's updateRhn430 (RHN, rhnFar, rhnSite, rhnOk, rhnGo, rhnStep,
// rhnSpot, mo430): every 6 s while it grazes its spots are checked: home is the open flat cell of the warm land (as the meerkats'
// srkGood) with the most such cells around it (at least 6 of 9), kept 3 from the zebras', elephants', giraffes' and meerkats' spots,
// 2.5 from the warm spring, 6 from the smoking hill and 5 from the lake; the mud wallow is 2–3.2 from it (nearest 2.5) with clear
// walks both ways. The rhino (1.3 times true size) grazes 25–40 s (18 s at first) turning slowly, head down, then walks .18 a
// second to the wallow, rolls 7 s (lies down, rolls from side to side, mud splashing, its hide browning), gets up and shakes 1.5 s,
// and walks home; the mud dries off over 90 s. Two oxpeckers ride its back, hopping between three spots and pecking; while it
// rolls and shakes they fly up and circle over it, then land again. Shown while land 7 is open, the view under 30 and the rhino
// within 14 of it; it fades in and out. The chronicle and a message on the first roll seen near. Looks only.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class Rhino
    {
        public const string CHRON = "rhn430";       // «На лугу Тёплой земли носорог валяется в грязевой луже»
        public const string SEEN_T = "Носорог валяется в грязи!";
        public const double SIZE = 1.3;             // RHN_S
        public const int ND = 30, PH3 = 100;        // rhnD's count; the warm lands' first row
        // RHN_SP: the oxpeckers' three spots on its back
        public static readonly double[][] SPOTS = { new[] { -.1, .44, .04 }, new[] { .07, .445, -.04 }, new[] { -.2, .42, 0.0 } };
        // the legs' places on the body [x, z] and which way each swings
        public static readonly double[][] LEGS = { new[] { .13, .08, 1 }, new[] { .13, -.08, -1 }, new[] { -.13, .08, -1 }, new[] { -.13, -.08, 1 } };
        public static readonly double[] MUD = { .66, .5, .38 };   // the full mud tint (linear)
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool ReducedMotion, Hold;            // Hold: frozen (G.rhnHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public enum Doing { Graze, Walk, Roll, Shake }
        public enum Perch { Sit, Hop, Fly, Land }
        // an oxpecker: what it does, its spot, its time, the hop's progress, the spot it hops from, where (while flying or landing),
        // its angle round the rhino while circling, and the height it was drawn at
        public sealed class Bird { public Perch St; public int Sp, From; public double T, Hop, X, Y, Z, A, Wy; }
        public sealed class Drop { public double X, Y, Z, Vx, Vy, Vz, Age; }
        static readonly double[][] NEAR4 = { new[] { .3, 0 }, new[] { -.3, 0 }, new[] { 0, .3 }, new[] { 0, -.3 } };

        // RHN
        public double K, Chk, T = 10, Mud, X, Z, H, Wph, Lie, Roll, Hd, Tt, Em;
        public int Sites, Rolls;
        public bool Init, Said, ToHome;             // ToHome: RHN.to is 'home' (else 'pool')
        public Doing St;
        public double[] Hm = { 0, 0 }, P = { 0, 0 };   // RHN.H (home) and RHN.P (the wallow)
        public readonly Bird[] Birds = { new Bird { St = Perch.Sit, Sp = 0, T = 2, From = 0, A = 0 }, new Bird { St = Perch.Sit, Sp = 1, T = 3.5, From = 1, A = 3 } };
        public readonly List<Drop> Dr = new List<Drop>();
        // drawn while Shown: the wallow at PoolAt [x, y, z, size]; the body at BodyAt [x, y, z, turn, 0, size], then (when Roll is not
        // 0) moved up .22, rolled Roll about x and moved back; on it the head moved (.22, .32, 0) and turned Hd about z, each leg moved
        // (LEGS x, .2, z) and turned LegA about z; body, head and legs tinted Tint (linear); the two oxpeckers at BirdAt [x, y, z, turn
        // about y, 0, tilt about z, size]; NDrop mud drops at DropAt [x, y, z, size]
        public bool Shown;
        public int NDrop;
        public readonly double[] PoolAt = new double[4], BodyAt = new double[6], LegA = new double[4], Tint = { 1, 1, 1 };
        public readonly double[][] BirdAt = { new double[7], new double[7] }, DropAt = new double[ND][];
        double by0;                                 // the body's height this frame (for the oxpeckers' spots)
        readonly LandShape land; readonly Lands lands; readonly Elephants ele; readonly Zebras zbr; readonly Giraffes grf; readonly Meerkats srk; readonly WarmSpring spring;

        public Rhino(LandShape land, Lands lands, Elephants ele, Zebras zbr, Giraffes grf, Meerkats srk, WarmSpring spring, int seed = 430)
        {
            this.land = land; this.lands = lands; this.ele = ele; this.zbr = zbr; this.grf = grf; this.srk = srk; this.spring = spring;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < ND; k++) DropAt[k] = new double[4];
        }

        // lifeGround68(c, 7)
        bool Life(int c)
        {
            int o = land.Obj[c];
            return !land.Thorny(c) && land.Region[c] == 7 && land.Heights[c] >= 2 && land.Bld[c] == 0 && land.BridgeAt[c] == 0 && land.StairCell[c] == 0 && land.Rock[c] == 0 && land.Path[c] == 0
                && (o == 0 || o == Flora.T_BUSH || o == Flora.T_BUSH_EMPTY) && !lands.Hidden(c);
        }

        // srkGood(x, z): open ground, flat within .06
        public bool Good(double x, double z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            if (!land.Inb(i, j)) return false;
            int c = land.Idx(i, j);
            if (!Life(c) || land.Obj[c] != 0) return false;
            double y = land.Underfoot(x, z);
            foreach (var o in NEAR4) if (Math.Abs(land.Underfoot(x + o[0], z + o[1]) - y) > .06) return false;
            return true;
        }

        // rhnFar(x, z)
        public bool Far(double x, double z)
        {
            var L = new List<double[]>();
            if (zbr.Init) { L.Add(zbr.A); L.Add(zbr.B); }
            if (ele.Init) { L.Add(ele.Hp); L.Add(ele.Sp); }
            if (grf.Init) L.AddRange(grf.S);
            if (srk.Init) L.AddRange(srk.M);
            foreach (var p in L) if (TerraMath.JsHypot(x - p[0], z - p[1]) < 3) return false;
            double tx = spring.C != null ? spring.C[0] : 36.5, tz = spring.C != null ? spring.C[1] : 115.5;
            return TerraMath.JsHypot(x - tx, z - tz) > 2.5 && TerraMath.JsHypot(x - SmokingHill.X, z - SmokingHill.Z) > 6 && TerraMath.JsHypot(x - Elephants.LX, z - Elephants.LZ) > 5;
        }

        // grfPath(x0, z0, x1, z1): a clear walk in steps of .12
        bool Path(double x0, double z0, double x1, double z1)
        {
            double d = TerraMath.JsHypot(x1 - x0, z1 - z0); int n = (int)Math.Ceiling(d / .12), pc = Guide.CellAt(land, x0, z0);
            for (int q = 1; q <= n; q++)
            {
                int c = Guide.CellAt(land, x0 + (x1 - x0) * q / n, z0 + (z1 - z0) * q / n);
                if (!Life(c) || Math.Abs(land.Heights[c] - land.Heights[pc]) > 1) return false;
                pc = c;
            }
            return true;
        }

        // rhnSite()
        public bool Site()
        {
            Sites++;
            var C = new List<double[]>();
            for (int j = PH3; j < land.H - 1; j++)
                for (int i = 1; i < land.W - 1; i++)
                {
                    if (land.Region[land.Idx(i, j)] != 7) continue;
                    double x = i + .5, z = j + .5;
                    if (!Good(x, z) || !Far(x, z)) continue;
                    double n = .01 * TerraMath.Hash(i * 2.1, j * 1.7);
                    for (int b = -1; b <= 1; b++) for (int a = -1; a <= 1; a++) if (Good(x + a, z + b)) n++;
                    C.Add(new[] { x, z, n });
                }
            foreach (var A in C.OrderByDescending(p => p[2]))
            {
                if (A[2] < 6) break;
                double[] best = null; double bs = 1e9;
                for (int b = -3; b <= 3; b++)
                    for (int a = -3; a <= 3; a++)
                    {
                        double dd = TerraMath.JsHypot(a, b);
                        if (dd < 2 || dd > 3.2) continue;
                        double x = A[0] + a, z = A[1] + b;
                        if (!Good(x, z) || !Far(x, z)) continue;
                        double q = Math.Abs(dd - 2.5) + .01 * TerraMath.Hash(a + 3.3, b + 7.1);
                        if (q >= bs || !Path(A[0], A[1], x, z) || !Path(x, z, A[0], A[1])) continue;
                        bs = q; best = new[] { x, z };
                    }
                if (best != null)
                {
                    Hm = new[] { A[0], A[1] }; P = best; X = A[0]; Z = A[1]; H = Math.Atan2(best[1] - A[1], best[0] - A[0]) + 2;
                    St = Doing.Graze; T = 18; Lie = 0; Roll = 0; Init = true;
                    return true;
                }
            }
            Init = false;
            return false;
        }

        public bool Ok() => lands.LandOpen(7) && Init && CamDist() < 30 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 14;   // rhnOk

        // rhnGo(): off to the wallow, while grazing
        public bool Go()
        {
            if (!Init || St != Doing.Graze) return false;
            St = Doing.Walk; ToHome = false;
            return true;
        }

        // rhnStep(tx, tz, sp, d): turn towards the spot and walk once facing it; true when there
        bool Step(double tx, double tz, double sp, double d)
        {
            double dx = tx - X, dz = tz - Z, L = TerraMath.JsHypot(dx, dz);
            if (L < .05) return true;
            double dh = Math.Atan2(dz, dx) - H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); H += dh * Math.Min(1, d * 2);
            if (Math.Abs(dh) < .6) { double v = Math.Min(L, sp * d); X += dx / L * v; Z += dz / L * v; Wph += v * 14; }
            return false;
        }

        // mo430(p)
        bool Emit(double p)
        {
            Em += p * 8;
            if (Em >= 1) { Em -= 1; return true; }
            return false;
        }

        // rhnSpot(q): the oxpecker spot q on the body as drawn this frame
        double[] Spot(int q)
        {
            double px = SPOTS[q][0], py = SPOTS[q][1], pz = SPOTS[q][2], s = SIZE * K;
            if (Roll != 0) { double cr = Math.Cos(Roll), sr = Math.Sin(Roll), y1 = py - .22; py = cr * y1 - sr * pz + .22; pz = sr * y1 + cr * pz; }
            double c = Math.Cos(-H), sn = Math.Sin(-H);
            return new[] { X + (c * px + sn * pz) * s, by0 + py * s, Z + (-sn * px + c * pz) * s };
        }

        void Hide() { Shown = false; NDrop = 0; }

        // updateRhn430(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(7)) { if (Init) { Init = false; K = 0; Dr.Clear(); } Hide(); return; }
            if ((Chk -= d) <= 0)
            {
                Chk = 6;
                if (!Init || (St == Doing.Graze && (!Good(Hm[0], Hm[1]) || !Good(P[0], P[1])))) Site();
            }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Hide(); return; }
            double kk = K, m = ReducedMotion ? 0 : 1, S = SIZE * kk, hd = -.1; bool walking = false;
            if (!Hold)
            {
                double dd = d * m; Tt += dd;
                if (St == Doing.Graze) { hd = -.5 + .08 * Math.Sin(Tt * 2.3); H += Math.Sin(Tt * .3) * dd * .15; Mud = Math.Max(0, Mud - d / 90); if ((T -= d) <= 0) Go(); }
                else if (St == Doing.Walk)
                {
                    walking = true; var to = ToHome ? Hm : P; Mud = Math.Max(0, Mud - d / 90);
                    if (Step(to[0], to[1], .18, dd))
                    {
                        if (!ToHome) { St = Doing.Roll; T = 7; Rolls++; }
                        else { St = Doing.Graze; T = 25 + Rand() * 15; }
                    }
                }
                else if (St == Doing.Roll)
                {
                    double u = 7 - T; Lie = Math.Min(1, u) * Math.Min(1, Math.Max(0, T)); Roll = Lie * .85 * Math.Sin(Math.Max(0, u - 1) * 1.8); Mud = Math.Min(1, Mud + dd * .3);
                    if (Lie > .5 && Emit(dd))
                    {
                        double a = H + (Rand() < .5 ? 1.57 : -1.57); a += Rand() - .5;
                        double vx = Math.Cos(a) * (.3 + Rand() * .4), vy = .8 + Rand() * .6, vz = Math.Sin(a) * (.3 + Rand() * .4);
                        Dr.Add(new Drop { X = X + Math.Cos(a) * .25, Y = land.Underfoot(X, Z) + .05, Z = Z + Math.Sin(a) * .25, Vx = vx, Vy = vy, Vz = vz, Age = 0 });
                    }
                    if (!Said && CamDist() < 24 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 10)
                    {
                        Said = true;
                        if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
                    }
                    if ((T -= d) <= 0) { St = Doing.Shake; T = 1.5; Lie = 0; Roll = 0; }
                }
                else
                {
                    Roll = .12 * Math.Sin(Tt * 25) * Math.Min(1, T);
                    if (Emit(dd * 2))
                    {
                        double a = Rand() * 6.283;
                        Dr.Add(new Drop { X = X + Math.Cos(a) * .2, Y = land.Underfoot(X, Z) + .35, Z = Z + Math.Sin(a) * .2, Vx = Math.Cos(a) * .6, Vy = .5, Vz = Math.Sin(a) * .6, Age = 0 });
                    }
                    if ((T -= d) <= 0) { St = Doing.Walk; ToHome = true; Roll = 0; }
                }
                while (Dr.Count > ND) Dr.RemoveAt(0);
                foreach (var p in Dr) { p.Age += dd; p.Vy -= 3 * dd; p.X += p.Vx * dd; p.Y += p.Vy * dd; p.Z += p.Vz * dd; }
                Dr.RemoveAll(p => !(p.Age < 1.2 && p.Y > land.Underfoot(p.X, p.Z) - .02));
            }
            else { walking = St == Doing.Walk; hd = St == Doing.Graze ? -.5 : -.1; }
            Hd += (hd - Hd) * Math.Min(1, d * 3);
            // the wallow, body, head and legs
            PoolAt[0] = P[0]; PoolAt[1] = land.Underfoot(P[0], P[1]) + .005; PoolAt[2] = P[1]; PoolAt[3] = kk;
            double y = land.Underfoot(X, Z) - Lie * .13 * S + (walking ? .008 * S * Math.Abs(Math.Sin(Wph)) : 0); by0 = y;
            BodyAt[0] = X; BodyAt[1] = y; BodyAt[2] = Z; BodyAt[3] = -H; BodyAt[4] = 0; BodyAt[5] = S;
            double sw = walking ? Math.Sin(Wph) * .3 : 0, fold = Lie * 1.2;
            for (int q = 0; q < 4; q++) LegA[q] = LEGS[q][2] * sw + (LEGS[q][0] > 0 ? -fold : fold);
            for (int q = 0; q < 3; q++) Tint[q] = 1 + (MUD[q] - 1) * Mud;
            // the oxpeckers
            bool flying = St == Doing.Roll || St == Doing.Shake; int n = 0;
            foreach (var B in Birds)
            {
                if (!Hold)
                {
                    double dd = d * m;
                    if (flying)
                    {
                        if (B.St != Perch.Fly) { B.St = Perch.Fly; var v = Spot(B.Sp); B.X = v[0]; B.Y = v[1]; B.Z = v[2]; }
                        B.A += dd * 2.2;
                        double tx = X + Math.Cos(B.A) * .35, tz = Z + Math.Sin(B.A) * .35, ty = land.Underfoot(X, Z) + .85 * kk + .06 * Math.Sin(B.A * 2);
                        B.X += (tx - B.X) * Math.Min(1, dd * 3); B.Y += (ty - B.Y) * Math.Min(1, dd * 3); B.Z += (tz - B.Z) * Math.Min(1, dd * 3);
                    }
                    else
                    {
                        if (B.St == Perch.Fly) { B.St = Perch.Land; B.T = .8; }
                        if (B.St == Perch.Land)
                        {
                            var v = Spot(B.Sp); B.X += (v[0] - B.X) * Math.Min(1, dd * 5); B.Y += (v[1] - B.Y) * Math.Min(1, dd * 5); B.Z += (v[2] - B.Z) * Math.Min(1, dd * 5);
                            if ((B.T -= d) <= 0) { B.St = Perch.Sit; B.T = 2 + Rand() * 3; }
                        }
                        else if (B.St == Perch.Sit)
                        {
                            if ((B.T -= d) <= 0)
                            {
                                var o = ReferenceEquals(B, Birds[0]) ? Birds[1] : Birds[0];
                                int ns = (B.Sp + 1 + (int)Math.Floor(Rand() * 2)) % 3;
                                if (o.Sp == ns) ns = (ns + 1) % 3;
                                if (o.Sp == ns) ns = B.Sp;
                                B.From = B.Sp; B.Sp = ns; B.St = Perch.Hop; B.Hop = 0;
                            }
                        }
                        else if (B.St == Perch.Hop) { B.Hop = Math.Min(1, B.Hop + dd * 2.5); if (B.Hop >= 1) { B.St = Perch.Sit; B.T = 2 + Rand() * 3; } }
                    }
                }
                double bx, by, bz, ry = -H, pk = 0;
                if (B.St == Perch.Fly || B.St == Perch.Land) { bx = B.X; by = B.Y; bz = B.Z; if (B.St == Perch.Fly) ry = -(B.A + Math.PI / 2); }
                else if (B.St == Perch.Hop)
                {
                    var a = Spot(B.From); var b = Spot(B.Sp);
                    bx = a[0] + (b[0] - a[0]) * B.Hop; by = a[1] + (b[1] - a[1]) * B.Hop + .08 * kk * Math.Sin(Math.PI * B.Hop); bz = a[2] + (b[2] - a[2]) * B.Hop;
                }
                else { var v = Spot(B.Sp); bx = v[0]; by = v[1]; bz = v[2]; pk = Math.Max(0, Math.Sin(Tt * 3 + n * 2)) * .6; }
                var o2 = BirdAt[n++]; o2[0] = bx; o2[1] = by; o2[2] = bz; o2[3] = ry; o2[4] = 0; o2[5] = -pk; o2[6] = SIZE * kk;
                B.Wy = by;
            }
            n = 0;
            foreach (var p in Dr) { var o = DropAt[n++]; o[0] = p.X; o[1] = p.Y; o[2] = p.Z; o[3] = kk; }
            NDrop = n;
            Shown = true;
        }
    }
}
