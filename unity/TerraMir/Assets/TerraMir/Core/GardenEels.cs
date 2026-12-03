// Garden eels in the atoll's lagoon (step U315), the prototype's updateGel438 (GEL, gelSite, gelHide, gelDanger): whenever the coral
// reef rescans its lagoon and the colony is unset or its middle has left the lagoon, the colony's place is worked out again: of the
// lagoon points (3×3 to a cell) the one whose depth is nearest .65 (.4–1.4), 1.2 from the moray's rock, the clownfish's anemone and
// the dugong's seagrass, with the fewest parrotfish coral spots within .5; eleven burrows within .5 on lagoon points at least .35
// deep and .1 apart, each eel's length capped so its head stays .08 under the surface. Each eel (1.4 times; six segments, grey with
// spots or orange and white, and a head) rises out of its burrow, leans into a slow current, sways and now and then snaps at a
// plankton speck drifting by. When the reef shark or a parrotfish comes within .9 of the colony (or Hide()) they all drop into the
// sand, nearest first, stay hidden 3 s after it has gone and peek out again one by one. Shown with the reef fish (CoralReef.Ok); they
// fade in and out. The chronicle and a message on the first hiding seen near. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class GardenEels
    {
        public const string CHRON = "gel438";       // «В лагуне атолла садовые угри стоят столбиками из песка и прячутся, когда мимо плывёт акула»
        public const string SEEN_T = "Садовые угри спрятались в песок!";
        public const double SIZE = 1.4;             // GEL_S
        public const int N = 11, NK = 12;           // GEL_N, gelK's count
        public static readonly double[] ORANGE = Evening.Lin(0xff8a3a), WHITE = Evening.Lin(0xfaf6ee), DARK = Evening.Lin(0x8a8a80), LIGHT = Evening.Lin(0xd8d4c8);
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool ReducedMotion, Hold;            // Hold: frozen (G.gelHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        // an eel: its burrow, how far out (0..1), going out or in, its sway's phase, length, spotted, its snap and the snap's way, the
        // delay before it moves
        public sealed class Eel { public double X, Z, Out, Ph, Len, Snap, Dl, Sa; public bool Go = true; public int Sp; }
        public sealed class Speck { public double X, Y, Z, Vx, Vz, Age; }

        // GEL
        public double K, Cx, Cz, Dep, T, Tt, Cur;
        public int Hides, ByShark, Snaps;
        public bool Init, Said, Hid;                // Hid: GEL.st is 'hide'
        public readonly List<Eel> E = new List<Eel>();
        public readonly List<Speck> Pk = new List<Speck>();
        List<int> seen;                             // GEL.ref: the lagoon list the colony was placed from
        // the instance colours (linear) set when placed: each eel's six segments, and the heads by the order they are drawn in (as
        // the prototype: the k-th head drawn takes the k-th eel's colour)
        public readonly double[][] SegCol = new double[N * 6][], HeadCol = new double[N][];
        // drawn while Shown: each eel at EelAt [x, y, z, turn about y, size], then six segments, each but the first moved (0, .05, 0)
        // on from the one before, turned SegZ about z (the last one, while Snapping, also turned SnapY about y and SnapZ about z),
        // and while HeadOn its head moved (0, .05, 0) on from the last and turned HEAD_Z about z; NPk specks at PkAt [x, y, z] sized
        // PkS
        public const double HEAD_Z = Math.PI / 2 - .4;
        public bool Shown;
        public int NPk;
        public double PkS;
        public readonly double[][] EelAt = new double[N][], SegZ = new double[N][], PkAt = new double[NK][];
        public readonly bool[] Snapping = new bool[N], HeadOn = new bool[N];
        public readonly double[] SnapY = new double[N], SnapZ = new double[N];
        readonly LandShape land; readonly CoralReef reef; readonly ReefShark shark; readonly MorayEel mrn; readonly ClownFish amf; readonly Dugong dgn; readonly Parrotfish prf;

        public GardenEels(LandShape land, CoralReef reef, ReefShark shark, MorayEel mrn, ClownFish amf, Dugong dgn, Parrotfish prf, int seed = 438)
        {
            this.land = land; this.reef = reef; this.shark = shark; this.mrn = mrn; this.amf = amf; this.dgn = dgn; this.prf = prf;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) { EelAt[k] = new double[5]; SegZ[k] = new double[6]; HeadCol[k] = new double[3]; }
            for (int k = 0; k < N * 6; k++) SegCol[k] = new double[3];
            for (int k = 0; k < NK; k++) PkAt[k] = new double[3];
        }

        // gelSite()
        void Site()
        {
            int best = -1; double bd = 1e9, bx = 0, bz = 0;
            foreach (int c in reef.Cells)
                for (int sb = 0; sb < 9; sb++)
                {
                    int i = c % land.W, j = c / land.W;
                    double x = i + .17 + .33 * (sb % 3), z = j + .17 + .33 * (sb / 3), dp = LandShape.WATER - land.SampleY(x, z);
                    if (!shark.In(x, z)) continue;
                    int nc = 0;
                    foreach (var p in prf.C) if (TerraMath.JsHypot(p.X - x, p.Z - z) < .5) nc++;
                    double sc = (dp < .4 || dp > 1.4 ? 10 : 0) + Math.Abs(dp - .65) + (mrn.Init && TerraMath.JsHypot(x - mrn.Rx, z - mrn.Rz) < 1.2 ? 10 : 0)
                        + (amf.Init && TerraMath.JsHypot(x - amf.X, z - amf.Z) < 1.2 ? 10 : 0) + (dgn.Init && TerraMath.JsHypot(x - dgn.Cx, z - dgn.Cz) < 1.2 ? 10 : 0)
                        + nc * .3 + .002 * TerraMath.Hash(i * 1.3 + sb, j * 2.1);
                    if (sc < bd) { bd = sc; best = c; bx = x; bz = z; }
                }
            if (best < 0) { Init = false; return; }
            Cx = bx; Cz = bz; Dep = LandShape.WATER - land.SampleY(Cx, Cz); E.Clear();
            for (int q = 0; q < 200 && E.Count < N; q++)
            {
                double a = TerraMath.Hash(q * 1.9, 7.3) * 6.283, r = Math.Sqrt(TerraMath.Hash(q * 2.7, 1.1)) * .5, x = Cx + Math.Cos(a) * r, z = Cz + Math.Sin(a) * r;
                double dp = LandShape.WATER - land.SampleY(x, z);
                if (!shark.In(x, z) || dp < .35 || E.Exists(e => TerraMath.JsHypot(e.X - x, e.Z - z) < .1)) continue;
                E.Add(new Eel { X = x, Z = z, Out = Rand(), Go = true, Ph = q * 1.7, Len = Math.Min(.8 + .4 * TerraMath.Hash(q, 3.3), (dp - .08) / (.31 * SIZE)), Sp = TerraMath.Hash(q, 5.5) < .55 ? 0 : 1 });
            }
            for (int q = 0; q < E.Count; q++)
            {
                var e = E[q];
                for (int k = 0; k < 6; k++) Array.Copy(e.Sp == 1 ? (k % 2 == 1 ? ORANGE : WHITE) : (k == 2 || k == 4 ? DARK : LIGHT), SegCol[q * 6 + k], 3);
                Array.Copy(e.Sp == 1 ? ORANGE : LIGHT, HeadCol[q], 3);
            }
            Hid = false; Init = E.Count >= 6;
        }

        // gelHide(why): they all drop into the sand, nearest to why (or to the colony's east) first; false when there are none or
        // they are hidden already
        public bool Hide(double[] why = null)
        {
            if (!Init || Hid) return false;
            Hid = true; T = 3; Hides++; if (why != null) ByShark++;
            double fx = why != null ? why[0] : Cx + 1, fz = why != null ? why[1] : Cz;
            foreach (var e in E) { e.Go = false; e.Dl = TerraMath.JsHypot(e.X - fx, e.Z - fz) * .25; }
            if (!Said && CamDist() < 24 && TerraMath.JsHypot(Cx - CamX(), Cz - CamZ()) < 10 && K > .5)
            {
                Said = true;
                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
            }
            return true;
        }

        // gelDanger(): the shark or a parrotfish within .9 of the colony, or null
        public double[] Danger()
        {
            if (shark.Init && TerraMath.JsHypot(shark.X - Cx, shark.Z - Cz) < .9) return new[] { shark.X, shark.Z };
            if (prf.Init) foreach (var f in prf.F) if (TerraMath.JsHypot(f.X - Cx, f.Z - Cz) < .9) return new[] { f.X, f.Z };
            return null;
        }

        // updateGel438(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!ReferenceEquals(reef.Cells, seen))
            {
                seen = reef.Cells;
                if (reef.Cells.Count == 0) Init = false; else if (!Init || !shark.In(Cx, Cz)) Site();
            }
            bool on = Init && reef.Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Shown = false; NPk = 0; return; }
            double kk = K, m = ReducedMotion ? 0 : 1, S = SIZE * kk;
            if (!Hold)
            {
                double dd = d * m; Tt += dd; Cur = .35 * Math.Sin(Tt * .15);
                var dz = Danger(); if (dz != null && !Hid) Hide(dz);
                if (Hid)
                {
                    if (Danger() == null && (T -= d) <= 0) { Hid = false; for (int q = 0; q < E.Count; q++) { E[q].Go = true; E[q].Dl = .4 + q * .35 * Rand(); } }
                }
                foreach (var e in E)
                {
                    if (e.Dl > 0) { e.Dl -= dd; continue; }
                    e.Out = e.Go ? Math.Min(1, e.Out + dd * .6) : Math.Max(0, e.Out - dd * 5);
                    if (e.Snap > 0) e.Snap = Math.Max(0, e.Snap - dd * 3);
                }
                if (!Hid && Rand() < dd * 2 && Pk.Count < 12)
                {
                    double a = Cur + 3.14 + (Rand() - .5), y = land.SampleY(Cx, Cz) + .1 + Rand() * .3;
                    Pk.Add(new Speck { X = Cx - Math.Cos(a) * .7, Y = y, Z = Cz - Math.Sin(a) * .7, Vx = Math.Cos(a) * .12, Vz = Math.Sin(a) * .12 });
                }
                foreach (var p in Pk)
                {
                    p.Age += dd; p.X += p.Vx * dd; p.Z += p.Vz * dd; p.Y += .01 * Math.Sin(p.Age * 3) * dd;
                    if (!Hid)
                        foreach (var e in E)
                            if (e.Out > .8 && e.Snap <= 0 && TerraMath.JsHypot(p.X - e.X, p.Z - e.Z) < .08) { e.Snap = 1; e.Sa = Math.Atan2(p.Z - e.Z, p.X - e.X); p.Age = 99; Snaps++; break; }
                }
                Pk.RemoveAll(p => !(p.Age < 12 && TerraMath.JsHypot(p.X - Cx, p.Z - Cz) < 1));
            }
            Shown = true;
            for (int q = 0; q < E.Count; q++)
            {
                var e = E[q]; var u = EelAt[q];
                double fl = land.SampleY(e.X, e.Z), sw = .18 * Math.Sin(Tt * 1.4 + e.Ph), lean = .25 + .1 * Math.Sin(Tt * .6 + e.Ph * .3);
                u[0] = e.X; u[1] = fl - .01 - (1 - e.Out) * .31 * S * e.Len; u[2] = e.Z; u[3] = -(Cur + .3 * Math.Sin(e.Ph)); u[4] = S * e.Len;
                for (int k = 0; k < 6; k++) SegZ[q][k] = -((k < 3 ? lean * .35 : -lean * .25) + sw * (k / 6.0));
                Snapping[q] = e.Snap > 0; SnapY[q] = -e.Sa + Cur; SnapZ[q] = -.6 * e.Snap;
                HeadOn[q] = e.Out > .05;
            }
            int n = 0;
            foreach (var p in Pk) { var o = PkAt[n++]; o[0] = p.X; o[1] = p.Y; o[2] = p.Z; }
            NPk = n; PkS = kk;
        }
    }
}
