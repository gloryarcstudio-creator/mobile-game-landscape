// Dwarf mongooses at an old termite mound (step U356), the prototype's updateMng479 (MNG, mngFar, mngGood, mngSite, mngHole, mngTo,
// mngOk, mngAlarm): every 8 s until found, the place is looked for: warm-land cells on good ground (as the sunbirds'), away from the
// other scenes (as the pangolin's) and 2.5 from the pangolin, the okapi's browse, the galago's middle, the leopard, the hyraxes,
// the klipspringers, the warthogs' burrow and the elephants' walk; with 6 or more of its 8 neighbours good ground on its step and
// no tree within 1.2; the most open first. An old termite mound (red-brown, a chimney, three dark holes) stands on the cell's
// middle. Six mongooses (grizzled brown, short legs, a long tail) forage round it .55–1.4 out on good ground of its step in quick
// dashes, stopping to dig (their heads bobbing); one guards upright on top. After 15–25 s (or on Alarm()) the guard squeaks and all
// dash back into the holes (1.6 a second); 4–6 s later they come out one by one (peeking .6 s) and forage again. Shown while land 7
// is open, the view under 30 and the place within 14 of it; it fades in and out. The chronicle and a message on the first alarm
// seen near. Looks and sound.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class Mongooses
    {
        public const string CHRON = "mng479";       // «У старого термитника на тёплой земле карликовые мангусты рылись в земле, а сторож на верхушке пискнул, и все мигом нырнули в норы»
        public const string SEEN_T = "Мангусты прячутся в термитник";
        public const double SIZE = 1.2;             // MNG_S
        public const int N = 6, PH3 = 100;          // MNG_N; the warm lands' first row
        static readonly double[] HOLES = { 0, 2.1, 4.2 };
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.mngHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, slide, delay)

        public enum Phase { Forage, Alarm, Hidden, Emerge }
        public enum Doing { Guard, Forage, Dig, Dash, Run, In, Peek, Climb }
        public sealed class Mongoose { public int I, Hole; public Doing St; public double X, Y, Z, H, P, Tx, Tz, T, Dl; public double[] Fr; }

        // MNG
        public double K, Chk, X, Z, Y, H, T = 18, MaxOff, MaxGap, Tt;
        public int Sites, Lv, Alarms, Outs, Digs, Dashes;
        public bool Init, Said;
        public Phase St;
        public List<Mongoose> A = new List<Mongoose>();
        public readonly int[] Why = new int[5];     // MNG.why: warm land, good, far, open, no trees
        // drawn while Shown: the mound at MoundAt [x, y, z, turn about y, size]; NBody mongooses at BodyAt [x, y, z, turn about y, about
        // z, size] (Euler YZX)
        public bool Shown;
        public int NBody;
        public readonly double[] MoundAt = new double[5];
        public readonly double[][] BodyAt = new double[N][];
        readonly LandShape land; readonly Lands lands; readonly Sunbirds nkt; readonly Pangolin pgl; readonly Okapi okp; readonly Galago glg; readonly Leopard leo; readonly Hyraxes dmn; readonly Klipspringers klp; readonly Warthogs wtg; readonly Elephants ele;

        public Mongooses(LandShape land, Lands lands, Sunbirds nkt, Pangolin pgl, Okapi okp, Galago glg, Leopard leo, Hyraxes dmn, Klipspringers klp, Warthogs wtg, Elephants ele, int seed = 479)
        {
            this.land = land; this.lands = lands; this.nkt = nkt; this.pgl = pgl; this.okp = okp; this.glg = glg; this.leo = leo; this.dmn = dmn; this.klp = klp; this.wtg = wtg; this.ele = ele;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) BodyAt[k] = new double[6];
        }

        // mngFar(x, z)
        public bool Far(double x, double z)
        {
            if (!pgl.Far(x, z)) return false;
            var P = new List<double[]>();
            if (pgl.Init) P.Add(new[] { pgl.X, pgl.Z });
            if (okp.Init && okp.B != null) P.Add(okp.B);
            if (glg.Init) P.Add(new[] { glg.Mx, glg.Mz });
            if (leo.Init) P.Add(new[] { leo.X, leo.Z });
            if (dmn.Init) P.Add(new[] { dmn.X, dmn.Z });
            if (klp.Init) P.Add(new[] { klp.X, klp.Z });
            if (wtg.Init) P.Add(wtg.N);
            if (ele.Init) { P.Add(ele.Hp); P.Add(ele.Sp); }
            foreach (var p in P) if (TerraMath.JsHypot(x - p[0], z - p[1]) < 2.5) return false;
            if (ele.Init)
            {
                var a = ele.Hp; var b = ele.Sp; double dx = b[0] - a[0], dz = b[1] - a[1], L2 = dx * dx + dz * dz;
                if (L2 == 0) L2 = 1e-6;
                double u = Math.Max(0, Math.Min(1, ((x - a[0]) * dx + (z - a[1]) * dz) / L2));
                if (TerraMath.JsHypot(a[0] + dx * u - x, a[1] + dz * u - z) < 2.5) return false;
            }
            return true;
        }

        // mngGood(x, z): good ground of the mound's step, no tree within .35
        public bool Good(double x, double z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            return land.Inb(i, j) && land.Region[land.Idx(i, j)] == 7 && nkt.Good(x, z) && land.Heights[land.Idx(i, j)] == Lv && nkt.Trees(x, z, .35).Count == 0;
        }

        // mngSite()
        void Site()
        {
            Sites++;
            double bs = -1e9; double[] best = null;
            Array.Clear(Why, 0, Why.Length);
            for (int j = PH3; j < land.H - 1; j++)
                for (int i = 1; i < land.W - 1; i++)
                {
                    if (land.Region[land.Idx(i, j)] != 7) continue;
                    Why[0]++;
                    double x = i + .5, z = j + .5;
                    if (!nkt.Good(x, z)) continue;
                    Why[1]++;
                    if (!Far(x, z)) continue;
                    Why[2]++;
                    int lv = land.Heights[land.Idx(i, j)], op = 0;
                    for (int b = -1; b <= 1; b++)
                        for (int a = -1; a <= 1; a++)
                            if ((a != 0 || b != 0) && nkt.Good(x + a, z + b) && land.Heights[land.Idx(i + a, j + b)] == lv) op++;
                    if (op < 6) continue;
                    Why[3]++;
                    if (nkt.Trees(x, z, 1.2).Count > 0) continue;
                    Why[4]++;
                    double sc = op + .01 * TerraMath.Hash(i * 2.7, j * 1.3);
                    if (sc > bs) { bs = sc; best = new[] { x, z }; }
                }
            if (best == null) { Init = false; return; }   // «Нет места для мангустов»
            X = best[0]; Z = best[1]; Lv = land.Heights[land.Idx((int)Math.Floor(X), (int)Math.Floor(Z))]; Y = land.Underfoot(X, Z); H = TerraMath.Hash(X * 1.3, Z * 2.1) * 6.283;
            A = new List<Mongoose>();
            for (int i = 0; i < N; i++)
                A.Add(new Mongoose { I = i, St = i == 0 ? Doing.Guard : Doing.Forage, X = X, Y = Y, Z = Z, H = i * 1.05, P = 0, Tx = X, Tz = Z, T = Rand() * 2, Hole = i % 3 });
            foreach (var m in A)
                if (m.I > 0) { To(m); m.X = m.Tx; m.Z = m.Tz; m.Y = land.Underfoot(m.X, m.Z); m.St = Doing.Dig; m.T = 1 + Rand() * 2; }
            St = Phase.Forage; T = 18; Init = true;
        }

        // mngHole(a): its hole's mouth [x, z, the way out]
        public double[] HoleAt(Mongoose m)
        {
            double q = HOLES[m.Hole] + H, r = .4;
            return new[] { X + Math.Cos(q) * r, Z + Math.Sin(q) * r, q };
        }

        // mngTo(a): somewhere new to forage
        bool To(Mongoose m)
        {
            for (int q = 0; q < 16; q++)
            {
                double ang = Rand() * 6.283, r = .55 + Rand() * .85, x = X + Math.Cos(ang) * r, z = Z + Math.Sin(ang) * r;
                if (!Good(x, z)) continue;
                if (TerraMath.JsHypot(x - m.X, z - m.Z) < .2) continue;
                m.Tx = x; m.Tz = z; return true;
            }
            m.Tx = X + Math.Cos(m.H) * .6; m.Tz = Z + Math.Sin(m.H) * .6;
            return false;
        }

        public bool Ok() => Init && lands.LandOpen(7) && CamDist() < 30 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 14;   // mngOk

        // mngAlarm() (G.mngAlarm): false when there are no mongooses or they are not foraging
        public bool Alarm()
        {
            if (!Init) return false;                // «Нет мангустов»
            if (St != Phase.Forage) return false;   // «Мангусты уже в норе»
            St = Phase.Alarm; T = 0; Alarms++;
            foreach (var m in A)
            {
                if (m.St == Doing.In) continue;
                m.St = Doing.Run; var h = HoleAt(m); m.Tx = h[0]; m.Tz = h[1];
            }
            if (CamDist() < 24 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 10)
            {
                Tone?.Invoke(1800, .06, .012, "square", 300, 0); Tone?.Invoke(1900, .06, .012, "square", 300, .1);
                if (!Said && K > .5) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
            }
            return true;
        }

        void Hide() { Shown = false; NBody = 0; }

        // updateMng479(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(7)) { if (Init) { Init = false; K = 0; } Hide(); return; }
            if ((Chk -= d) <= 0) { Chk = 8; if (!Init) Site(); }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Hide(); return; }
            double S = SIZE * K, top = Y + .56;
            if (!Hold)
            {
                Tt += d; double tt = Tt;
                if (St == Phase.Forage) { if ((T -= d) <= 0) Alarm(); }
                else if (St == Phase.Alarm) { T += d; if (A.All(o => o.St == Doing.In)) { St = Phase.Hidden; T = 4 + Rand() * 2; } }
                else if (St == Phase.Hidden) { if ((T -= d) <= 0) { St = Phase.Emerge; T = 0; foreach (var o in A) o.Dl = .3 + o.I * .45; } }
                else { T += d; if (A.All(o => o.St != Doing.In && o.St != Doing.Peek)) { St = Phase.Forage; T = 15 + Rand() * 10; Outs++; } }
                foreach (var m in A)
                {
                    if (m.St == Doing.Guard) { m.X = X + .02; m.Z = Z; m.Y = top; m.P = 1.15; m.H += Math.Sin(tt * .8 + m.I) * .6 * d; }
                    else if (m.St == Doing.Dig)
                    {
                        m.P = -.35 + .12 * Math.Sin(tt * 14 + m.I);
                        if ((m.T -= d) <= 0) { To(m); m.St = Doing.Dash; Dashes++; }
                    }
                    else if (m.St == Doing.Dash)
                    {
                        double dx = m.Tx - m.X, dz = m.Tz - m.Z, L = TerraMath.JsHypot(dx, dz), v = .7 * d;
                        m.H = Math.Atan2(dz, dx); m.P = 0;
                        if (L <= v) { m.X = m.Tx; m.Z = m.Tz; m.St = Doing.Dig; m.T = 1 + Rand() * 1.5; Digs++; } else { m.X += dx / L * v; m.Z += dz / L * v; }
                        m.Y = land.Underfoot(m.X, m.Z) + .012 * Math.Abs(Math.Sin(tt * 18 + m.I));
                    }
                    else if (m.St == Doing.Run)
                    {
                        if (m.I == 0 && m.Y > Y + .05)
                        {
                            m.P = 0; m.Y = Math.Max(Y, m.Y - 1.6 * d); var hh = HoleAt(m);
                            m.X += (hh[0] - m.X) * Math.Min(1, d * 4); m.Z += (hh[1] - m.Z) * Math.Min(1, d * 4); m.H = hh[2] + 3.14;
                            if (m.Y <= Y + .05) m.Y = land.Underfoot(m.X, m.Z);
                            continue;
                        }
                        double dx = m.Tx - m.X, dz = m.Tz - m.Z, L = TerraMath.JsHypot(dx, dz), v = 1.6 * d;
                        m.H = Math.Atan2(dz, dx); m.P = -.05;
                        if (L <= v) { m.X = m.Tx; m.Z = m.Tz; m.St = Doing.In; } else { m.X += dx / L * v; m.Z += dz / L * v; }
                        m.Y = land.Underfoot(m.X, m.Z) + .02 * Math.Abs(Math.Sin(tt * 24 + m.I));
                    }
                    else if (m.St == Doing.In)
                    {
                        if (St == Phase.Emerge && (m.Dl -= d) <= 0) { var hh = HoleAt(m); m.X = hh[0]; m.Z = hh[1]; m.Y = land.Underfoot(m.X, m.Z); m.H = hh[2]; m.St = Doing.Peek; m.T = .6; }
                    }
                    else if (m.St == Doing.Peek)
                    {
                        m.P = .5;
                        if ((m.T -= d) <= 0)
                        {
                            if (m.I == 0) { m.St = Doing.Climb; m.T = .5; m.Fr = new[] { m.X, m.Y, m.Z }; }
                            else { To(m); m.St = Doing.Dash; Dashes++; }
                        }
                    }
                    else if (m.St == Doing.Climb)
                    {
                        m.T -= d; double g = 1 - Math.Max(0, m.T) / .5;
                        m.X = m.Fr[0] + (X + .02 - m.Fr[0]) * g; m.Z = m.Fr[2] + (Z - m.Fr[2]) * g; m.Y = m.Fr[1] + (top - m.Fr[1]) * g; m.P = .6;
                        if (m.T <= 0) m.St = Doing.Guard;
                    }
                    if (m.St != Doing.In)
                    {
                        MaxOff = Math.Max(MaxOff, TerraMath.JsHypot(m.X - X, m.Z - Z));
                        MaxGap = Math.Max(MaxGap, m.St == Doing.Guard || m.St == Doing.Climb || m.St == Doing.Run && m.I == 0 ? 0 : Math.Abs(m.Y - land.Underfoot(m.X, m.Z)));
                    }
                }
            }
            Shown = true;
            MoundAt[0] = X; MoundAt[1] = Y - .02; MoundAt[2] = Z; MoundAt[3] = -H; MoundAt[4] = K;
            int n = 0;
            foreach (var m in A)
            {
                if (m.St == Doing.In) continue;
                var o = BodyAt[n++];
                o[0] = m.X; o[1] = m.Y; o[2] = m.Z; o[3] = -m.H; o[4] = m.P; o[5] = m.St == Doing.Peek ? S * .85 : S;
            }
            NBody = n;
        }
    }
}
