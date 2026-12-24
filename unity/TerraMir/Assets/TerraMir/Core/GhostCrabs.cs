// Ghost crabs on the atoll's beach (step U357), the prototype's updateGhc480 (GHC, ghcBeach, ghcSite, ghcOk, ghcScare): every 8 s
// until found, the place is looked for: beach points .25 apart on the atoll (sand of height 1 or less, free ground, standing .03–.3
// over the water), 2.5 from the hatchlings' nest, 2 from the sea krait, the tropicbirds' nest, the coconut crab's palm and burrow
// and the fiddler crabs, 1.5 from the flying foxes' palm, with at least 5 beach points within 1 of it; most points. Four burrows
// (a dark hole with a sandy rim) on points .25–1 out, .3 apart. Four ghost crabs (pale sandy shells, white claws, tall eyestalks)
// stand, then dash sideways (2.4 a second) to another beach point, stop, dig (flicking sand) or stand again; every 12–18 s (or on
// Scare()) they all race home (2.8 a second) and vanish; 3–5 s later each peeps out (.8 s) and climbs out. Shown while land 8 is
// open, the view under 30 and the place within 14 of it; they fade in and out. The chronicle and a message on the first scare
// seen near. Looks only.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class GhostCrabs
    {
        public const string CHRON = "ghc480";       // «На пляже атолла крабы-привидения носились боком по песку так быстро, что их едва было видно, и вдруг все разом исчезли в норках»
        public const string SEEN_T = "Крабы-привидения прячутся в норки";
        public const double SIZE = 1.4;             // GHC_S
        public const int NC = 4, NS = 30, PH3 = 100;   // crabs (and burrows); sand grains drawn; the warm lands' first row
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.ghcHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public enum Mood { Out, Scare, Hidden }
        public enum Doing { Stand, Dig, Dash, Home, In, Peep }
        public sealed class Crab { public int Q; public double X, Z, Y, H, Tx, Tz, T, Eye = 1, Dl, Sd = 1; public Doing St; }
        public sealed class Grain { public double X, Y, Z, Vx, Vy, Vz; }

        // GHC
        public double K, Chk, X, Z, Y, T = 14, MaxOff, MaxGap, MaxV, Tt;
        public int Sites, N, Scares, Outs, Dashes, Digs;
        public bool Init, Said;
        public Mood St;
        public List<double[]> Pts = new List<double[]>(), H = new List<double[]>();
        public List<Crab> C = new List<Crab>();
        public List<Grain> Sand = new List<Grain>();
        public readonly int[] Why = new int[3];     // GHC.why: beach points, away from the other scenes, room (5 points within 1)
        // drawn while Shown: NHole burrows at HoleAt [x, y, z, k] (sized 1.3k, k, 1.3k); NBody crabs at BodyAt [x, y, z, turn about y,
        // size]; NSand grains at SandAt [x, y, z, size]
        public bool Shown;
        public int NHole, NBody, NSand;
        public readonly double[][] HoleAt = new double[NC][], BodyAt = new double[NC][], SandAt = new double[NS][];
        readonly LandShape land; readonly Lands lands; readonly Hatchlings htc; readonly SeaKrait plh; readonly Tropicbirds ftn;
        readonly CoconutCrab kkr; readonly FiddlerCrabs skr; readonly FlyingFoxes fbt;

        public GhostCrabs(LandShape land, Lands lands, Hatchlings htc, SeaKrait plh, Tropicbirds ftn, CoconutCrab kkr, FiddlerCrabs skr, FlyingFoxes fbt, int seed = 480)
        {
            this.land = land; this.lands = lands; this.htc = htc; this.plh = plh; this.ftn = ftn; this.kkr = kkr; this.skr = skr; this.fbt = fbt;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int q = 0; q < NC; q++) { HoleAt[q] = new double[4]; BodyAt[q] = new double[5]; }
            for (int q = 0; q < NS; q++) SandAt[q] = new double[4];
        }

        // ghcBeach(x, z): atoll sand, free, just over the water
        public bool Beach(double x, double z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            if (!land.Inb(i, j)) return false;
            int c = land.Idx(i, j);
            if (land.Region[c] != 8 || land.Heights[c] > 1 || land.Bld[c] != 0 || land.BridgeAt[c] != 0 || land.StairCell[c] != 0 || land.Rock[c] != 0
                || land.Path[c] != 0 || land.Obj[c] != 0 || lands.Hidden(c)) return false;
            double y = land.Underfoot(x, z);
            return y >= LandShape.WATER + .03 && y <= LandShape.WATER + .3;
        }

        // ghcSite()
        public bool Site()
        {
            Sites++;
            Array.Clear(Why, 0, Why.Length);
            var P = new List<double[]>();
            if (htc.Init) P.Add(new[] { htc.X, htc.Z, 2.5 });
            if (plh.Init) P.Add(new[] { plh.X, plh.Z, 2 });
            if (ftn.Init) P.Add(new[] { ftn.X, ftn.Z, 2 });
            if (kkr.Init) { P.Add(new[] { kkr.P[0], kkr.P[1], 2 }); P.Add(new[] { kkr.B[0], kkr.B[1], 2 }); }
            if (skr.Init) P.Add(new[] { skr.X, skr.Z, 2 });
            if (fbt.Init) P.Add(new[] { fbt.C.X, fbt.C.Z, 1.5 });
            var L = new List<double[]>();
            for (int j = PH3; j < land.H - 1; j++)
                for (int i = 1; i < land.W - 1; i++)
                {
                    if (land.Region[land.Idx(i, j)] != 8) continue;
                    for (int b = 0; b < 4; b++)
                        for (int a = 0; a < 4; a++)
                        {
                            double x = i + .125 + a * .25, z = j + .125 + b * .25;
                            if (Beach(x, z)) L.Add(new[] { x, z });
                        }
                }
            Why[0] = L.Count;
            double bs = 1e9; double[] bp = null; List<double[]> bN = null;
            foreach (var p in L)
            {
                if (P.Any(q => TerraMath.JsHypot(p[0] - q[0], p[1] - q[1]) < q[2])) continue;
                Why[1]++;
                var near = L.Where(q => TerraMath.JsHypot(q[0] - p[0], q[1] - p[1]) <= 1).ToList();
                if (near.Count < 5) continue;
                Why[2]++;
                double sc = -near.Count + .01 * TerraMath.Hash(p[0] * 2.3, p[1] * 1.9);
                if (sc < bs) { bs = sc; bp = p; bN = near; }
            }
            if (bp == null) { Init = false; return false; }   // «Нет пляжа для крабов-привидений»
            X = bp[0]; Z = bp[1]; Y = land.Underfoot(X, Z); N = bN.Count;
            Pts = bN.Select(q => new[] { q[0], q[1] }).ToList();
            var far = bN.Where(q => TerraMath.JsHypot(q[0] - X, q[1] - Z) >= .25).ToList();
            H = new List<double[]>();
            foreach (var q in far.Count >= NC ? far : bN)
            {
                if (H.Count >= NC) break;
                if (H.All(h => TerraMath.JsHypot(h[0] - q[0], h[1] - q[1]) >= .3)) H.Add(new[] { q[0], q[1] });
            }
            while (H.Count < NC) { var q = bN[H.Count % bN.Count]; H.Add(new[] { q[0], q[1] }); }
            C = new List<Crab>();
            for (int k = 0; k < NC; k++)
                C.Add(new Crab { Q = k, St = Doing.Stand, X = H[k][0], Z = H[k][1], H = TerraMath.Hash(k * 3.1, X) * 6.283, T = .5 + Rand() * 2, Eye = 1, Dl = 0, Sd = 1 });
            foreach (var c in C) c.Y = land.Underfoot(c.X, c.Z);
            Sand = new List<Grain>(); St = Mood.Out; T = 14; Init = true;
            return true;
        }

        public bool Ok() => Init && lands.LandOpen(8) && CamDist() < 30 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 14;   // ghcOk

        // ghcScare() (G.ghcScare): false when there are no crabs («Нет крабов») or they are not all out («Крабы уже в норах»)
        public bool Scare()
        {
            if (!Init || St != Mood.Out) return false;
            St = Mood.Scare; Scares++;
            foreach (var c in C) { c.St = Doing.Home; c.Tx = H[c.Q][0]; c.Tz = H[c.Q][1]; }
            if (CamDist() < 24 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 10 && !Said && K > .5)
            {
                Said = true;
                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
            }
            return true;
        }

        void Hide() { Shown = false; NHole = NBody = NSand = 0; }

        // updateGhc480(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(8)) { if (Init) { Init = false; K = 0; } Hide(); return; }
            if ((Chk -= d) <= 0) { Chk = 8; if (!Init) Site(); }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Hide(); return; }
            double S = SIZE * K;
            if (!Hold)
            {
                Tt += d; double tt = Tt;
                if (St == Mood.Out) { if ((T -= d) <= 0) Scare(); }
                else if (St == Mood.Scare) { if (C.All(c => c.St == Doing.In)) { St = Mood.Hidden; T = 0; foreach (var c in C) c.Dl = 3 + Rand() * 2; } }
                else if (St == Mood.Hidden) { if (C.All(c => c.St != Doing.In && c.St != Doing.Peep)) { St = Mood.Out; T = 12 + Rand() * 6; Outs++; } }
                foreach (var c in C)
                {
                    if (c.St == Doing.Stand)
                    {
                        c.Eye = 1;
                        if ((c.T -= d) <= 0)
                        {
                            double r = Rand();
                            if (r < .3) { c.St = Doing.Dig; c.T = 1 + Rand(); }
                            else
                            {
                                var q = Pts[(int)Math.Floor(Rand() * Pts.Count)];
                                if (TerraMath.JsHypot(q[0] - c.X, q[1] - c.Z) > .2) { c.Tx = q[0]; c.Tz = q[1]; c.St = Doing.Dash; c.Sd = Rand() < .5 ? 1 : -1; Dashes++; }
                                else c.T = .5;
                            }
                        }
                    }
                    else if (c.St == Doing.Dig)
                    {
                        if (Rand() < d * 10 && Sand.Count < 30)
                        {
                            double a = c.H + 3.14 + (Rand() - .5);
                            Sand.Add(new Grain { X = c.X, Y = c.Y + .03, Z = c.Z, Vx = Math.Cos(a) * .5, Vy = .6 + Rand() * .4, Vz = Math.Sin(a) * .5 });
                        }
                        if ((c.T -= d) <= 0) { c.St = Doing.Stand; c.T = .6 + Rand() * 1.6; Digs++; }
                    }
                    else if (c.St == Doing.Dash || c.St == Doing.Home)
                    {
                        double dx = c.Tx - c.X, dz = c.Tz - c.Z, len = TerraMath.JsHypot(dx, dz), v = (c.St == Doing.Home ? 2.8 : 2.4) * d;
                        double mv = Math.Atan2(dz, dx); c.H = mv + c.Sd * 1.571;
                        if (len <= v)
                        {
                            c.X = c.Tx; c.Z = c.Tz;
                            if (c.St == Doing.Home) c.St = Doing.In;
                            else { c.St = Doing.Stand; c.T = .8 + Rand() * 2; }
                        }
                        else { MaxV = Math.Max(MaxV, v / Math.Max(d, 1e-6)); c.X += dx / len * v; c.Z += dz / len * v; }
                        c.Y = land.Underfoot(c.X, c.Z) + .008 * Math.Abs(Math.Sin(tt * 40 + c.Q));
                    }
                    else if (c.St == Doing.In)
                    {
                        if (St == Mood.Hidden && (c.Dl -= d) <= 0) { c.St = Doing.Peep; c.T = .8; c.X = H[c.Q][0]; c.Z = H[c.Q][1]; c.Y = land.Underfoot(c.X, c.Z); }
                    }
                    else if (c.St == Doing.Peep)
                    {
                        c.Eye = Math.Min(1, c.Eye + d * 3);
                        if ((c.T -= d) <= 0) { c.St = Doing.Stand; c.T = .5 + Rand() * 1.5; }
                    }
                    if (c.St != Doing.In)
                    {
                        MaxOff = Math.Max(MaxOff, TerraMath.JsHypot(c.X - X, c.Z - Z));
                        if (c.St != Doing.Peep) MaxGap = Math.Max(MaxGap, Math.Abs(c.Y - land.Underfoot(c.X, c.Z)));
                    }
                }
                foreach (var g in Sand) { g.Vy -= 3 * d; g.X += g.Vx * d; g.Y += g.Vy * d; g.Z += g.Vz * d; }
                Sand.RemoveAll(g => !(g.Y > land.Underfoot(g.X, g.Z)));
            }
            Shown = true;
            int n = 0;
            foreach (var h in H) { var o = HoleAt[n++]; o[0] = h[0]; o[1] = land.Underfoot(h[0], h[1]) - .004; o[2] = h[1]; o[3] = K; }
            NHole = n;
            n = 0;
            foreach (var c in C)
            {
                if (c.St == Doing.In) continue;
                double sink = c.St == Doing.Peep ? .1 * S * (1 - Math.Min(1, (.8 - c.T) * 1.5)) + .02 : 0;
                var o = BodyAt[n++]; o[0] = c.X; o[1] = c.Y - sink; o[2] = c.Z; o[3] = -c.H; o[4] = S;
            }
            NBody = n;
            n = 0;
            foreach (var g in Sand) { var o = SandAt[n++]; o[0] = g.X; o[1] = g.Y; o[2] = g.Z; o[3] = K; }
            NSand = n;
        }
    }
}
