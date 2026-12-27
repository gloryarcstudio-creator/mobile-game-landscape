// The dipper on the mountain brook of the Far land (step U439), the prototype's updateOdp354 (ODP, odpAt, odpSpots, odpOk, odpNear,
// odpPh, odpTurn, odpStart, odpEnd, odpSplash, odpNext, odpPose) with the v280 dipper's looks (olpBody, olpLegs, olpWing, olpLarva,
// olpDrop, olpRing at OLP_SC) and song (olpSong). Stones sit at flat places of the brook (the height over four samples changes
// under .04), at least 9 samples apart, .04 to one side; laid out again with the brook. Every 200 s or so (the first after 20,
// tried every 20 s) while the Far land is open, the brook shown, eve under .62, no rain or storm over .2 and the camera under 40,
// it comes to the stone nearest the view (within 14): in 1.8 s low down the brook, bob 2.2 s (dips; a song on even cycles near the
// view), hop .3 s into the water 2 samples upstream, under 1.4 s (hidden, rings moving 3 samples upstream), surface .3 s (a
// larva on 2 of 3 dives), climb .35 s back onto the stone, shake .7 s (drops, swallowing) and bob again; every third cycle it
// flies to the next stone instead; after 36 s (or once the view leaves) it flies off downstream in 2 s and comes again after 150
// to 270 s. The chronicle once on a larva near the view. The winter dipper of v280 (OLP), which would send it away, never comes
// in the summer and is not ported. The stones' turn is the Euler order XYZ (the shared dummy's in the probe). Looks and sound
// only: nothing is saved. Drawn: the stones, the bird (legs unless flying, wings while flying, the larva), the drops and the rings,
// as three.js matrices.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Dipper
    {
        public const string CHRON = "olp2";         // «На горном ручье Дальней земли поселилась оляпка»
        public const string SEEN_T = "Оляпка вынырнула из горного ручья с личинкой";
        public const double SC = 2.5;               // OLP_SC
        public const int STONES = 12, DROPS = 20;
        public const int DROP_COL = 0xf2fbff, RING_COL = 0xf4fbff;   // olpDrop (unlit), olpRing (unlit, .6, no depth writes)
        const int LAND = 5;

        public Func<double> Rand;                   // Math.random
        public Func<double> Eve = () => 0, WetK = () => 0;   // eve; weather.k while it rains or storms, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;   // tone(f, dur, vol, type, end f, delay)
        public bool ReducedMotion;

        // a stone: its brook sample, where it is and the brook's way there (fx, fz)
        public sealed class Spot { public int K; public double X, Y, Z, Fx, Fz; }
        // a drop: where it is, the height it falls to, its speed and age
        public sealed class Drop { public double X, Y, Z, F, Vx, Vz, Vy, T; }
        // odpPose: where the bird is, its heading, pitch, roll and dip, flying, hidden, with a larva, and the rings' sample (-1 none)
        public sealed class Pose { public double X, Y, Z, Yaw, Pitch, Roll, Dip, Ring = -1; public int Fly, Hid, Larva; }

        // ODP: on (st 'on'), the phase (in, bob, hop, under, surf, climb, shake, fly, out), its clock and length, the heading at
        // its start (y0), the cool-down, the stone and the next, the visit's clock, visits, cycles, dives, larvae, flights, a larva
        // this dive, the held phase (debug), the brook laid out the stones were made for (key, pref), the stones, the drops, said,
        // why it did not come (busy, notok, nobrook, nosite, far) or left (away, late), and the last pose
        public bool On;
        public string Ph = "", Hold, Why = "";
        public double Y0, Cool = 20, U, Dur = 1, Life;
        public int S, S2, N, Cyc, Dives, Larvae, Flies, Larva, Key = -1;
        public List<double[]> Pref;
        public List<Spot> Sp = new List<Spot>();
        public readonly List<Drop> Dr = new List<Drop>();
        public bool Said;
        public Pose P;
        // drawn: NStone stones at StoneM, NDrop drops at DropM, NRing rings at RingM, and the bird: NBody at BodyM, NLegs at LegsM,
        // NWing wings at WingM, NLarva at LarvaM
        public int NStone, NDrop, NRing, NBody, NLegs, NWing, NLarva;
        public readonly double[][] StoneM = new double[STONES][], DropM = new double[DROPS][], RingM = new double[3][], WingM = { new double[16], new double[16] };
        public readonly double[] BodyM = new double[16], LegsM = new double[16], LarvaM = new double[16];
        readonly Lands lands; readonly Brook brook;
        readonly double[] w1 = new double[16], w2 = new double[16];

        public Dipper(Lands lands, Brook brook, int seed = 354)
        {
            this.lands = lands; this.brook = brook;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < STONES; k++) StoneM[k] = new double[16];
            for (int k = 0; k < DROPS; k++) DropM[k] = new double[16];
            for (int k = 0; k < 3; k++) RingM[k] = new double[16];
        }

        // odpAt(f): the brook's point at sample f
        public double[] At(double f)
        {
            var p = brook.Pts; int n = p.Count - 1;
            f = f < 0 ? 0 : (f > n ? n : f);
            int k = Math.Min(n - 1, (int)Math.Floor(f)); double u = f - k; var a = p[k]; var b = p[k + 1];
            return new[] { a[0] + (b[0] - a[0]) * u, a[1] + (b[1] - a[1]) * u, a[2] + (b[2] - a[2]) * u };
        }

        // odpSpots()
        public void Spots()
        {
            var p = brook.Pts; Sp = new List<Spot>(); Key = brook.Builds; Pref = p; int n = 0;
            if (p != null && p.Count >= 20)
            {
                int last = -99;
                for (int k = 6; k < p.Count - 6 && Sp.Count < STONES; k++)
                {
                    if (k - last < 9 || Math.Abs(p[k - 2][1] - p[k + 2][1]) > .04 || brook.Under(k)) continue;
                    double dx = p[k + 1][0] - p[k - 1][0], dz = p[k + 1][2] - p[k - 1][2], d = TerraMath.JsHypot(dx, dz);
                    if (d == 0) d = 1;
                    double sd = TerraMath.Hash(k, Key + 7) > .5 ? 1 : -1, fx = dx / d, fz = dz / d;
                    Sp.Add(new Spot { K = k, X = p[k][0] - fz * .04 * sd, Y = p[k][1], Z = p[k][2] + fx * .04 * sd, Fx = fx, Fz = fz }); last = k;
                }
            }
            foreach (var q in Sp) ComposeXyz(StoneM[n++], q.X, q.Y - .008, q.Z, .25, TerraMath.Hash(q.K, 3) * 6.28, .2, .066, .045, .056);
            NStone = n;
        }

        // odpOk()
        public bool Okay() => lands.LandOpen(LAND) && brook.Shown && Eve() < .62 && !(WetK() > .2) && CamDist() < 40;

        // odpNear(q)
        double Near(Spot q) => TerraMath.JsHypot(q.X - CamX(), q.Z - CamZ());

        // odpPh(ph, dur)
        void Phase(string ph, double dur) { Ph = ph; U = 0; Dur = dur; Y0 = P != null ? P.Yaw : 0; }

        // odpTurn(a, b, k)
        static double Turn(double a, double b, double k) => a + ((((b - a) % 6.2832) + 9.4248) % 6.2832 - 3.1416) * k;

        // odpStart(any): 1, or 0 with Why
        public int Start(bool any)
        {
            Why = "";
            if (On) { Why = "busy"; return 0; }
            if (!any && !Okay()) { Why = "notok"; return 0; }
            if (brook.Pts == null) { Why = "nobrook"; return 0; }
            if (Key != brook.Builds || !ReferenceEquals(Pref, brook.Pts)) Spots();
            if (Sp.Count < 2) { Why = "nosite"; return 0; }
            int s = 0;
            for (int k = 0; k < Sp.Count; k++) if (Near(Sp[k]) < Near(Sp[s])) s = k;
            if (!any && Near(Sp[s]) > 14) { Why = "far"; return 0; }
            On = true; S = s; Life = 0; Cyc = 0; Said = false; Dr.Clear(); N++; Phase("in", 1.8);
            return 1;
        }

        // G.odpNow(): a visit now, wherever the view is (busy while one is on); 1, or why not
        public string Now() { Cool = 0; return Start(true) != 0 ? "1" : Why; }

        // odpEnd()
        public void End() { On = false; Ph = ""; Cool = 150 + Rand() * 120; Hold = null; P = null; NBody = NLegs = NWing = NLarva = NRing = 0; }

        // odpSplash(E, n, near, f)
        void Splash(double[] e, int n, bool near, double f)
        {
            if (!ReducedMotion)
                for (int q = 0; q < n && Dr.Count < DROPS; q++)
                {
                    double a = Rand() * 6.283, r = .1 + Rand() * .2;
                    Dr.Add(new Drop { X = e[0], Y = e[1] + .02, Z = e[2], F = e[1] - .01, Vx = Math.Sin(a) * r, Vz = Math.Cos(a) * r, Vy = .35 + Rand() * .3 });
                }
            if (near) Tone?.Invoke(f, .05, .012, "sine", f * .5, 0);
        }

        // olpSong(): eleven quick notes (the random draws are made whether or not a sound is wired)
        void Song()
        {
            for (int k = 0; k < 11; k++)
            {
                double f = 2300 + Rand() * 1500, du = .05 + Rand() * .04, e = f * (Rand() < .5 ? 1.2 : .85), de = k * .085 + Rand() * .03;
                Tone?.Invoke(f, du, .006, k % 3 != 0 ? "sine" : "triangle", e, de);
            }
        }

        // odpNext(near)
        void Next(bool near)
        {
            string ph = Ph; var s0 = Sp[S];
            if (ph == "in" || ph == "shake" || ph == "fly")
            {
                if (ph == "fly") S = S2;
                Phase("bob", 2.2);
                if (near && Cyc % 2 == 0) Song();
                return;
            }
            if (ph == "bob")
            {
                Cyc++;
                if (Life > 36) { Phase("out", 2); return; }
                if (Cyc % 3 == 0)
                {
                    int L = Sp.Count, f = (N + Cyc / 3) % 2 != 0 ? 1 : -1, s2 = S + f;
                    if (s2 < 0 || s2 >= L) s2 = S - f;
                    if (s2 >= 0 && s2 < L) { S2 = s2; Flies++; Phase("fly", Math.Max(.9, Math.Abs(Sp[s2].K - s0.K) * .12 / 1.8)); return; }
                }
                Phase("hop", .3); return;
            }
            if (ph == "hop") { Phase("under", 1.4); Dives++; Larva = Dives % 3 != 0 ? 1 : 0; Splash(At(s0.K - 2), 4, near, 430); return; }
            if (ph == "under")
            {
                Phase("surf", .3);
                if (Larva != 0) Larvae++;
                Splash(At(s0.K - 5), 5, near, 520);
                if (!Said && Larva != 0 && near) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                return;
            }
            if (ph == "surf") { Phase("climb", .35); return; }
            if (ph == "climb") { Phase("shake", .7); return; }
            End();
        }

        double DirY(double f, double sg) { var a = At(f); var b = At(f + sg); return Math.Atan2(b[0] - a[0], b[2] - a[2]); }

        // odpPose(t)
        public Pose PoseAt(double t)
        {
            var s0 = Sp[S]; var pts = brook.Pts; double e = Math.Min(1, U / Dur), u = U; bool m = !ReducedMotion;
            double dn = Math.Atan2(s0.Fx, s0.Fz), up = dn + Math.PI, fy = s0.Y + .036;
            var p0 = pts[s0.K]; double ox = s0.X - p0[0], oz = s0.Z - p0[2]; int n = pts.Count - 1;
            var o = new Pose { X = s0.X, Y = fy, Z = s0.Z, Yaw = up };
            if (Ph == "bob")
            {
                o.Dip = m ? Math.Pow(Math.Max(0, Math.Sin(u * Math.PI * 2 * 1.4)), 2) : 0;
                o.Yaw = Turn(Y0, up + (Cyc % 2 != 0 ? .9 : -.9) + (m ? .25 * Math.Sin(u * 1.6 + Cyc) : 0), TerraMath.SStep(0, .45, u)); return o;
            }
            if (Ph == "hop")
            {
                var E = At(s0.K - 2); o.X = s0.X + (E[0] - s0.X) * e; o.Z = s0.Z + (E[2] - s0.Z) * e; o.Y = fy + (E[1] - .01 - fy) * e + .04 * Math.Sin(Math.PI * e);
                o.Pitch = .5 * e; o.Yaw = Turn(Y0, up, TerraMath.SStep(0, .6, e)); return o;
            }
            if (Ph == "under") { var E = At(s0.K - 2 - 3 * e); o.X = E[0]; o.Y = E[1] - .06; o.Z = E[2]; o.Hid = 1; o.Ring = s0.K - 2 - 3 * e; return o; }
            if (Ph == "surf" || Ph == "climb")
            {
                var E = At(s0.K - 5);
                if (Ph == "surf") { o.X = E[0]; o.Z = E[2]; o.Y = E[1] - .012 + (m ? .004 * Math.Sin(u * 14) : 0); o.Yaw = dn; o.Larva = Larva; return o; }
                o.X = E[0] + (s0.X - E[0]) * e; o.Z = E[2] + (s0.Z - E[2]) * e; o.Y = E[1] - .012 + (fy - E[1] + .012) * e + .04 * Math.Sin(Math.PI * e);
                o.Yaw = dn; o.Pitch = -.3 * Math.Sin(Math.PI * e); o.Larva = Larva; return o;
            }
            if (Ph == "shake")
            {
                o.Yaw = dn + Math.PI * TerraMath.SStep(.3, .7, u); o.Roll = m && u < .4 ? .3 * Math.Sin(u * 60) * (1 - u / .4) : 0;
                o.Larva = Larva != 0 && u < .5 ? 1 : 0; o.Pitch = Larva != 0 && u > .42 && u < .66 ? -.45 * Math.Sin((u - .42) / .24 * Math.PI) : 0; return o;
            }
            if (Ph == "fly")
            {
                var T = Sp[S2]; double k = TerraMath.SStep(0, 1, e), f = s0.K + (T.K - s0.K) * k; var E = At(f); var PT = pts[T.K];
                o.X = E[0] + ox * (1 - k) + (T.X - PT[0]) * k; o.Z = E[2] + oz * (1 - k) + (T.Z - PT[2]) * k; o.Y = E[1] + .036 + .12 * Math.Sin(Math.PI * e);
                o.Yaw = DirY(f, T.K > s0.K ? 1 : -1); o.Fly = e > .04 && e < .96 ? 1 : 0; return o;
            }
            if (Ph == "in")
            {
                double k0 = Math.Max(0, s0.K - 24), k = 1 - (1 - e) * (1 - e), f = k0 + (s0.K - k0) * k; var E = At(f);
                o.X = E[0] + ox * k; o.Z = E[2] + oz * k; o.Y = E[1] + .036 + .22 * (1 - TerraMath.SStep(.6, 1, e)); o.Yaw = DirY(Math.Min(f, n - 1), 1); o.Fly = e < .93 ? 1 : 0; return o;
            }
            {
                double k1 = Math.Min(n - 1, s0.K + 26), k = e * e, f = s0.K + (k1 - s0.K) * k; var E = At(f);
                o.X = E[0] + ox * (1 - k); o.Z = E[2] + oz * (1 - k); o.Y = E[1] + .036 + .4 * TerraMath.SStep(.1, 1, e); o.Yaw = DirY(Math.Min(f, n - 1), 1);
                o.Fly = e > .04 ? 1 : 0; o.Hid = e > .9 ? 1 : 0; return o;
            }
        }

        // three.js Matrix4 helpers (column-major): a = a · b as Matrix4.multiply; the make* setters; compose with an XYZ Euler
        static void Mul(double[] a, double[] b)
        {
            double a11 = a[0], a12 = a[4], a13 = a[8], a14 = a[12], a21 = a[1], a22 = a[5], a23 = a[9], a24 = a[13];
            double a31 = a[2], a32 = a[6], a33 = a[10], a34 = a[14], a41 = a[3], a42 = a[7], a43 = a[11], a44 = a[15];
            double b11 = b[0], b12 = b[4], b13 = b[8], b14 = b[12], b21 = b[1], b22 = b[5], b23 = b[9], b24 = b[13];
            double b31 = b[2], b32 = b[6], b33 = b[10], b34 = b[14], b41 = b[3], b42 = b[7], b43 = b[11], b44 = b[15];
            a[0] = a11 * b11 + a12 * b21 + a13 * b31 + a14 * b41; a[4] = a11 * b12 + a12 * b22 + a13 * b32 + a14 * b42;
            a[8] = a11 * b13 + a12 * b23 + a13 * b33 + a14 * b43; a[12] = a11 * b14 + a12 * b24 + a13 * b34 + a14 * b44;
            a[1] = a21 * b11 + a22 * b21 + a23 * b31 + a24 * b41; a[5] = a21 * b12 + a22 * b22 + a23 * b32 + a24 * b42;
            a[9] = a21 * b13 + a22 * b23 + a23 * b33 + a24 * b43; a[13] = a21 * b14 + a22 * b24 + a23 * b34 + a24 * b44;
            a[2] = a31 * b11 + a32 * b21 + a33 * b31 + a34 * b41; a[6] = a31 * b12 + a32 * b22 + a33 * b32 + a34 * b42;
            a[10] = a31 * b13 + a32 * b23 + a33 * b33 + a34 * b43; a[14] = a31 * b14 + a32 * b24 + a33 * b34 + a34 * b44;
            a[3] = a41 * b11 + a42 * b21 + a43 * b31 + a44 * b41; a[7] = a41 * b12 + a42 * b22 + a43 * b32 + a44 * b42;
            a[11] = a41 * b13 + a42 * b23 + a43 * b33 + a44 * b43; a[15] = a41 * b14 + a42 * b24 + a43 * b34 + a44 * b44;
        }
        static void Make(double[] e, double a0, double a1, double a2, double a4, double a5, double a6, double a8, double a9, double a10, double a12, double a13, double a14)
        {
            e[0] = a0; e[1] = a1; e[2] = a2; e[3] = 0; e[4] = a4; e[5] = a5; e[6] = a6; e[7] = 0;
            e[8] = a8; e[9] = a9; e[10] = a10; e[11] = 0; e[12] = a12; e[13] = a13; e[14] = a14; e[15] = 1;
        }
        static void Move(double[] e, double x, double y, double z) => Make(e, 1, 0, 0, 0, 1, 0, 0, 0, 1, x, y, z);
        static void Size(double[] e, double x, double y, double z) => Make(e, x, 0, 0, 0, y, 0, 0, 0, z, 0, 0, 0);
        static void RotY(double[] e, double a) { double c = Math.Cos(a), s = Math.Sin(a); Make(e, c, 0, -s, 0, 1, 0, s, 0, c, 0, 0, 0); }
        static void RotX(double[] e, double a) { double c = Math.Cos(a), s = Math.Sin(a); Make(e, 1, 0, 0, 0, c, s, 0, -s, c, 0, 0, 0); }
        static void RotZ(double[] e, double a) { double c = Math.Cos(a), s = Math.Sin(a); Make(e, c, s, 0, -s, c, 0, 0, 0, 1, 0, 0, 0); }
        // dummy.position, rotation (x, y, z in the order XYZ), scale, updateMatrix
        static void ComposeXyz(double[] e, double px, double py, double pz, double ex, double ey, double ez, double sx, double sy, double sz)
        {
            double c1 = Math.Cos(ex / 2), c2 = Math.Cos(ey / 2), c3 = Math.Cos(ez / 2), s1 = Math.Sin(ex / 2), s2 = Math.Sin(ey / 2), s3 = Math.Sin(ez / 2);
            double qx = s1 * c2 * c3 + c1 * s2 * s3, qy = c1 * s2 * c3 - s1 * c2 * s3, qz = c1 * c2 * s3 + s1 * s2 * c3, qw = c1 * c2 * c3 - s1 * s2 * s3;
            double x2 = qx + qx, y2 = qy + qy, z2 = qz + qz, xx = qx * x2, xy = qx * y2, xz = qx * z2, yy = qy * y2, yz = qy * z2, zz = qz * z2, wx = qw * x2, wy = qw * y2, wz = qw * z2;
            Make(e, (1 - (yy + zz)) * sx, (xy + wz) * sx, (xz - wy) * sx, (xy - wz) * sy, (1 - (xx + zz)) * sy, (yz + wx) * sy, (xz + wy) * sz, (yz - wx) * sz, (1 - (xx + yy)) * sz, px, py, pz);
        }

        // updateOdp354(dt, t)
        public void Update(double dt, double t)
        {
            if (!brook.Shown || brook.Pts == null) { if (NStone != 0) NStone = 0; Key = -1; Pref = null; if (On) End(); return; }
            if (Key != brook.Builds || !ReferenceEquals(Pref, brook.Pts)) { if (On) End(); Spots(); }
            string H = Hold; bool fz = H != null && Ph == H && U >= Dur * .5 - 1e-6, m = !ReducedMotion;
            int nd = 0;
            for (int q = Dr.Count - 1; q >= 0; q--)
            {
                var d = Dr[q];
                if (fz) continue;
                d.T += dt; d.Vy -= 3 * dt; d.X += d.Vx * dt; d.Z += d.Vz * dt; d.Y += d.Vy * dt;
                if (d.T > .6 || d.Y < d.F) Dr.RemoveAt(q);
            }
            foreach (var d in Dr) { double sc = 1 - d.T / .7; Make(DropM[nd++], sc, 0, 0, 0, sc, 0, 0, 0, sc, d.X, d.Y, d.Z); }
            NDrop = nd;
            if (!On)
            {
                if ((Cool -= dt) <= 0) { Cool = 20; if (Okay() && Start(false) != 0) Cool = 200; }
                return;
            }
            if (H == null) Life += dt;
            var s0 = Sp[S]; double dd = Near(s0); bool near = dd < 10 && CamDist() < 32;
            if (Ph == "bob" && Life > 8 && (!Okay() || dd > 22)) { Why = Okay() ? "away" : "late"; Phase("out", 2); }
            U += dt;
            if (H != null && Ph == H && U > Dur * .5) U = Dur * .5;
            if (U >= Dur) { Next(near); if (!On) return; }
            var p = PoseAt(t); P = p; bool sh = Ph == "shake" && U < .4;
            if (m && sh && !fz && Rand() < dt * 22 && Dr.Count < DROPS)
            {
                double vx = (Rand() - .5) * .5, vz = (Rand() - .5) * .5, vy = .25 + Rand() * .2;
                Dr.Add(new Drop { X = p.X, Y = p.Y + .05, Z = p.Z, F = p.Y - .03, Vx = vx, Vz = vz, Vy = vy });
            }
            int nr = 0;
            if (p.Ring >= 0)
                for (int r = 0; r < 3; r++)
                {
                    var E = At(p.Ring + r * .7); double sc = .8 + r * .4 + (m ? .1 * Math.Sin(t * 6 + r) : 0);
                    Make(RingM[nr++], sc, 0, 0, 0, sc, 0, 0, 0, sc, E[0], E[1] + .008, E[2]);
                }
            NRing = nr;
            if (p.Hid != 0) { NBody = NLegs = NWing = NLarva = 0; return; }
            Move(BodyM, p.X, p.Y, p.Z); RotY(w1, p.Yaw); Mul(BodyM, w1); RotZ(w1, p.Roll); Mul(BodyM, w1); Size(w1, SC, SC, SC); Mul(BodyM, w1);
            Array.Copy(BodyM, LegsM, 16); Size(w1, 1, 1 - .3 * p.Dip, 1); Mul(LegsM, w1); NLegs = p.Fly != 0 ? 0 : 1;
            Move(w1, 0, -.007 * p.Dip, 0); Mul(BodyM, w1); RotX(w1, p.Pitch + .15 * p.Dip); Mul(BodyM, w1); NBody = 1;
            int nw = 0;
            if (p.Fly != 0)
            {
                double fl = m ? Math.Sin(t * 34) : .3;
                for (int sd = -1; sd <= 1; sd += 2)
                {
                    var wm = WingM[nw++]; Array.Copy(BodyM, wm, 16);
                    Move(w2, sd * .016, .04, .004); Mul(wm, w2); RotY(w2, sd > 0 ? 0 : Math.PI); Mul(wm, w2); RotZ(w2, .15 + .75 * fl); Mul(wm, w2);
                }
            }
            NWing = nw;
            if (p.Larva != 0) { Array.Copy(BodyM, LarvaM, 16); Move(w2, 0, .05, .054); Mul(LarvaM, w2); RotY(w2, Math.PI / 2); Mul(LarvaM, w2); NLarva = 1; }
            else NLarva = 0;
        }
    }
}
