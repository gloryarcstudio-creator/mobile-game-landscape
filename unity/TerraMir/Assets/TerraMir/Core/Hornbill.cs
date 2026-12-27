// A hornbill feeding his mate walled up in a tree hollow on the warm land (step U318), the prototype's updateKlo441 (KLO, kloFar,
// kloTreeOk, kloSpot, kloPerch, kloSite, kloOk, kloFly): every 8 s while he perches the place is checked: the nest tree is a grown
// tree of the warm land (not the weavers' or the lioness's) 3 from the zebras', elephants', giraffes', meerkats', rhino's, warthogs',
// dung pat's, lioness's, weavers' and impalas' spots, 2.5 from the warm spring, 6 from the smoking hill and 5 from the lake, with 4
// or more open flat neighbours (as the meerkats' srkGood), scored by them less 3 for each tree beside it; the hollow faces the open
// side, low on the trunk. The fruit tree is the nearest other such tree 1.8–5 away; seven red figs hang on the side of its crown
// facing the nest (a picked one grows back in 25 s). He clings by the mud wall, passes a fig into the female's bill poking out of the
// slit, flies off in an arc, picks a fig (2–3 s, hopping) and flies back; every third visit he booms a call, bill up. Shown while
// land 7 is open, the view under 30 and the fruit tree within 14 of it; they fade in and out. The chronicle and a message on the
// first fig passed near. Looks and sound only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Hornbill
    {
        public const string CHRON = "klo441";       // «На Тёплой земле калао носит плоды подруге, замурованной в дупле»
        public const string SEEN_T = "Калао кормит подругу";
        public const double SIZE = 1.3;             // KLO_S
        public const int NF = 7, PH3 = 100;         // the figs; the warm lands' first row
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.kloHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public enum Doing { Perch, Feed, Fly, Pick, None }
        public sealed class Fig { public double X, Y, Z, Back; public bool On; }

        // KLO
        public double K, Chk, Tx, Tz, Ty, Sc = 1, Oa, X, Y, Z, H, Pitch, T = 2, U, Dur = 1, Poke, Call, MaxD, Tt;
        public int Sites, C = -1, Fc = -1, Fi = -1, Calls, Feeds, Picks, Trips, Visits;
        public bool Init, Said, Carry;
        public Doing St, Next = Doing.None;
        public double[] F, To;                      // the flight: from, to
        public Fig[] Figs = new Fig[0];
        // drawn while Shown: the mud wall at WallAt [x, y, z, turn about y, size]; while BillShown the female's bill moved (BillX, .005,
        // 0) on from it; the male at BodyAt [x, y, z, turn about y, 0, pitch about z, size] (Euler YXZ); his two wings moved (0, .02,
        // ±.025), in flight turned ±WingA about x, perched turned ∓1.4 about y, the left one then half round about y; NFig figs at
        // FigAt [x, y, z] sized K, and while Carry one more moved (.2, -.005, 0) on from him
        public bool Shown, BillShown, Flying;
        public int NFig;
        public double BillX, WingA;
        public readonly double[] WallAt = new double[5], BodyAt = new double[7];
        public readonly double[][] FigAt = new double[NF][];
        readonly LandShape land; readonly Lands lands; readonly Folk folk; readonly Elephants ele; readonly Zebras zbr; readonly Giraffes grf; readonly Meerkats srk; readonly Rhino rhn;
        readonly Warthogs wtg; readonly Weavers wvr; readonly Scarab scb; readonly Lioness lns; readonly Impalas imp; readonly WarmSpring spring;

        public Hornbill(LandShape land, Lands lands, Folk folk, Elephants ele, Zebras zbr, Giraffes grf, Meerkats srk, Rhino rhn, Warthogs wtg, Weavers wvr, Scarab scb, Lioness lns, Impalas imp, WarmSpring spring, int seed = 441)
        {
            this.land = land; this.lands = lands; this.folk = folk; this.ele = ele; this.zbr = zbr; this.grf = grf; this.srk = srk; this.rhn = rhn; this.wtg = wtg; this.wvr = wvr; this.scb = scb; this.lns = lns; this.imp = imp; this.spring = spring;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int q = 0; q < NF; q++) FigAt[q] = new double[3];
        }

        double Grown(int c) => folk.GrowS != null && folk.GrowS[c] != 0 ? folk.GrowS[c] : 1;   // growS[c] || 1

        // kloFar(x, z)
        public bool Far(double x, double z)
        {
            var P = new List<double[]>();
            if (zbr.Init) { P.Add(zbr.A); P.Add(zbr.B); }
            if (ele.Init) { P.Add(ele.Hp); P.Add(ele.Sp); }
            if (grf.Init) P.AddRange(grf.S);
            if (srk.Init) P.AddRange(srk.M);
            if (rhn.Init) { P.Add(rhn.Hm); P.Add(rhn.P); }
            if (wtg.Init) P.Add(wtg.N);
            if (scb.Init) P.Add(scb.C);
            if (lns.Init) { P.Add(new[] { lns.X, lns.Z }); P.Add(lns.C); }
            if (wvr.Init) P.Add(new[] { wvr.Tx, wvr.Tz });
            if (imp.Init) P.AddRange(imp.G);
            foreach (var p in P) if (TerraMath.JsHypot(x - p[0], z - p[1]) < 3) return false;
            double tx = spring.C != null ? spring.C[0] : 36.5, tz = spring.C != null ? spring.C[1] : 115.5;
            return TerraMath.JsHypot(x - tx, z - tz) > 2.5 && TerraMath.JsHypot(x - SmokingHill.X, z - SmokingHill.Z) > 6 && TerraMath.JsHypot(x - Elephants.LX, z - Elephants.LZ) > 5;
        }

        // kloTreeOk(c)
        public bool TreeOk(int c) => land.Obj[c] == Flora.T_TREE && !lands.Hidden(c) && Grown(c) > .9 && !(wvr.Init && wvr.C == c) && !(lns.Init && Guide.CellAt(land, lns.Tree[0], lns.Tree[1]) == c);

        // trunkAt(c): the trunk's foot [x, z, size]
        public double[] TrunkAt(int c)
        {
            int i = c % land.W, j = c / land.W;
            double r1 = TerraMath.Hash(i * 1.7 + 2, j * 2.3 + 5), r2 = TerraMath.Hash(i * 3.1 + 7, j * 1.3 + 1), r3 = TerraMath.Hash(i + 13, j + 29);
            return new[] { land.StandX(i, j, r1), land.StandZ(i, j, r2), (.85 + r3 * .4) * Grown(c) };
        }

        // treeTop(c): the top of the crown, swayed by the wind
        double[] TreeTop(int c)
        {
            var tr = TrunkAt(c); double x = tr[0], z = tr[1];
            return new[] { x + TerraMath.Wdx(x, z), land.Treetop(c, tr[2]), z + TerraMath.Wdz(x, z) };
        }

        // kloSpot(): the hollow, low on the trunk on the open side
        public double[] Spot()
        {
            var tr = TrunkAt(C); double h = .22 * tr[2], f = h / (1.31 * tr[2]), r = .085 * tr[2] + .008, x = tr[0] + TerraMath.Wdx(tr[0], tr[1]) * f, z = tr[1] + TerraMath.Wdz(tr[0], tr[1]) * f;
            double hx = x + Math.Cos(Oa) * r, hz = z + Math.Sin(Oa) * r; land.Boles?.Cling(C, tr[2], h, r - .008, x, z, ref hx, ref hz); return new[] { hx, land.CurY[C] + h, hz };
        }

        // kloPerch(): where he clings by the wall
        public double[] Perch()
        {
            var n = Spot(); double a = Oa + .55;
            return new[] { n[0] + Math.Cos(a) * .07 * SIZE, n[1] - .02, n[2] + Math.Sin(a) * .07 * SIZE };
        }

        // kloSite()
        public bool Site()
        {
            Sites++;
            int best = -1; double bs = -1e9, ba = 0;
            for (int j = PH3; j < land.H - 1; j++)
                for (int i = 1; i < land.W - 1; i++)
                {
                    int c = land.Idx(i, j);
                    if (land.Region[c] != 7 || !TreeOk(c)) continue;
                    double x = i + .5, z = j + .5;
                    if (!Far(x, z)) continue;
                    int n = 0, tr = 0; double ax = 0, az = 0;
                    for (int b = -1; b <= 1; b++)
                        for (int a = -1; a <= 1; a++)
                        {
                            if (a == 0 && b == 0) continue;
                            if (srk.Good(x + a, z + b)) { n++; ax += a; az += b; }
                            else if (land.Inb(i + a, j + b) && land.Obj[land.Idx(i + a, j + b)] == Flora.T_TREE) tr++;
                        }
                    if (n < 4) continue;
                    int fc = -1; double fd = 9;
                    for (int b = -5; b <= 5; b++)
                        for (int a = -5; a <= 5; a++)
                        {
                            int q = Guide.CellAt(land, x + a, z + b); double d = TerraMath.JsHypot(a, b);
                            if (q == c || d < 1.8 || d > 5 || d >= fd || land.Region[q] != 7 || !TreeOk(q)) continue;
                            fd = d; fc = q;
                        }
                    if (fc < 0) continue;
                    double sc = n - 3 * tr - fd * .3 + .01 * TerraMath.Hash(i * 1.3, j * 2.9);
                    if (sc > bs) { bs = sc; best = c; ba = Math.Atan2(az, ax); Fc = fc; }
                }
            if (best < 0) { Init = false; return false; }
            C = best; Oa = ba;
            double[] tt = TreeTop(Fc), ft = TrunkAt(Fc), nt = TrunkAt(best);
            double toN = Math.Atan2(nt[1] - ft[1], nt[0] - ft[0]);
            Tx = tt[0]; Ty = tt[1]; Tz = tt[2]; Sc = ft[2];
            Figs = new Fig[NF];
            for (int q = 0; q < NF; q++)
            {
                double a = toN + (q - 3) * .28, r = .5 * ft[2] + .04 * (q % 2), y = tt[1] - (.62 + .12 * ((q * 3) % 4) / 3) * ft[2];
                if (land.Canopy != null && land.Canopy.Skin(Fc, ft[2], Math.Cos(a), .04 + .30 * ((q * 3) % 4) / 3, Math.Sin(a)) is double[] skin) { Figs[q] = new Fig { X = skin[0], Y = skin[1], Z = skin[2], On = true }; continue; }     // step U770
                Figs[q] = new Fig { X = tt[0] + Math.Cos(a) * r, Y = y, Z = tt[2] + Math.Sin(a) * r, On = true };
            }
            var p = Perch(); X = p[0]; Y = p[1]; Z = p[2]; St = Doing.Perch; T = 2; Carry = false; Init = true;
            return true;
        }

        public bool Ok() => lands.LandOpen(7) && Init && CamDist() < 30 && TerraMath.JsHypot(Tx - CamX(), Tz - CamZ()) < 14;   // kloOk

        // kloFly(to, next)
        void Fly(double[] to, Doing next)
        {
            F = new[] { X, Y, Z }; To = to; U = 0; Dur = Math.Max(.6, TerraMath.JsHypot(to[0] - X, to[1] - Y, to[2] - Z) / 1.4); St = Doing.Fly; Next = next; Trips++;
        }

        bool Near() => K > .5 && CamDist() < 22 && TerraMath.JsHypot(Tx - CamX(), Tz - CamZ()) < 9;

        // updateKlo441(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(7)) { if (Init) { Init = false; K = 0; } Shown = false; return; }
            if ((Chk -= d) <= 0) { Chk = 8; if (!Init || (St == Doing.Perch && (!TreeOk(C) || !TreeOk(Fc)))) Site(); }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Shown = false; return; }
            double kk = K, S = SIZE * kk; var N = Spot();
            if (!Hold)
            {
                double dd = d; Tt += dd;
                foreach (var f in Figs) if (!f.On && (f.Back -= dd) <= 0) f.On = true;
                Call = Math.Max(0, Call - dd);
                if (St == Doing.Perch)
                {
                    H = Oa + Math.PI + .5; Pitch = 1.1; Poke = Math.Max(0, Poke - dd * 2);
                    if ((T -= dd) <= 0)
                    {
                        if (Carry) { St = Doing.Feed; T = 1.6; }
                        else
                        {
                            var L = new List<int>(); for (int q = 0; q < Figs.Length; q++) if (Figs[q].On) L.Add(q);
                            if (L.Count > 0)
                            {
                                Fi = L[(int)Math.Floor(Rand() * L.Count)]; var f = Figs[Fi];
                                Fly(new[] { f.X + (f.X - Tx) * .25, f.Y - .02, f.Z + (f.Z - Tz) * .25 }, Doing.Pick);
                            }
                            else T = 2;
                        }
                    }
                }
                else if (St == Doing.Feed)
                {
                    T -= dd; Poke = Math.Min(1, Poke + dd * 3); H = Oa + Math.PI + .25; Pitch = .6;
                    if (T < .6 && Carry)
                    {
                        Carry = false; Feeds++; Visits++;
                        if (!Said && Near()) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                    }
                    if (T <= 0)
                    {
                        St = Doing.Perch; T = 1.5 + Rand() * 2;
                        if (Visits % 3 == 0) { Call = 1.4; Calls++; if (Near()) { Tone?.Invoke(180, .22, .035, "sine", -40, 0); Tone?.Invoke(170, .22, .03, "sine", -40, .35); } }
                    }
                }
                else if (St == Doing.Fly)
                {
                    U = Math.Min(1, U + dd / Dur);
                    double u = U, e = u * u * (3 - 2 * u), L = TerraMath.JsHypot(To[0] - F[0], To[2] - F[2]);
                    double nx = F[0] + (To[0] - F[0]) * e, nz = F[2] + (To[2] - F[2]) * e, ny = F[1] + (To[1] - F[1]) * e + Math.Sin(Math.PI * u) * Math.Min(.5, .15 + L * .1);
                    if (TerraMath.JsHypot(nx - X, nz - Z) > 1e-4) H = Math.Atan2(nz - Z, nx - X);
                    Pitch = (ny - Y) / Math.Max(1e-3, dd) * .05; X = nx; Y = ny; Z = nz; MaxD = Math.Max(MaxD, TerraMath.JsHypot(nx - N[0], nz - N[2]));
                    if (u >= 1) { St = Next; T = Next == Doing.Pick ? 2 + Rand() : 1.2; Pitch = 0; if (Next == Doing.Perch) T = .5; }
                }
                else if (St == Doing.Pick)
                {
                    T -= dd; H = Math.Atan2(Tz - Z, Tx - X); Pitch = -.3 * Math.Abs(Math.Sin(Tt * 6));
                    if (T < .8 && !Carry && Fi >= 0 && Figs[Fi].On) { Figs[Fi].On = false; Figs[Fi].Back = 25; Carry = true; Picks++; }
                    if (T <= 0) { if (!Carry) { T = 1; St = Doing.Perch; } Fly(Perch(), Doing.Perch); }
                }
            }
            Shown = true;
            // the mud wall with its slit, the female's bill poking out
            WallAt[0] = N[0]; WallAt[1] = N[1]; WallAt[2] = N[2]; WallAt[3] = -Oa; WallAt[4] = kk;
            BillShown = Poke > .05; BillX = .01 + .025 * Poke;
            // the male
            Flying = St == Doing.Fly;
            double bob = St == Doing.Perch ? .004 * Math.Sin(Tt * 2) : 0, cp = Call > 0 ? -.5 * Math.Sin(Math.PI * Math.Min(1, Call / 1.4)) : 0;
            BodyAt[0] = X; BodyAt[1] = Y + bob; BodyAt[2] = Z; BodyAt[3] = -H; BodyAt[4] = 0; BodyAt[5] = Math.Max(-.6, Math.Min(1.2, Pitch)) - cp; BodyAt[6] = S;
            WingA = Flying ? Math.Sin(Tt * 16) * .9 : 0;
            int n = 0;
            foreach (var f in Figs) { if (!f.On) continue; var o = FigAt[n++]; o[0] = f.X; o[1] = f.Y; o[2] = f.Z; }
            NFig = n;
        }
    }
}
