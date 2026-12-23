// Badminton (step U597), the prototype's updateBad155 (BM, bmStart, bmServe): by day (eve under .55), not in rain or a storm over .2, the wind
// under .45, the camera within 44. The court runs across the view: a cell off the shore within 8 of it, nothing tall toward the camera, both
// places (.55 to either side, .2 along) on open cells of the same height; best near the view and away from trees and buildings. The two nearest
// free residents walk there: go → set .6 s → play: the shuttle flies from racket to racket in an arc (.95..1.25 s), the other one steps to it
// and swings .16 s before it comes; after 4..9 strokes one is missed → pick 1.1 s → a new serve; after three rallies they go → off. The first
// game near the view goes in the chronicle, with a message. The strokes' sound is not ported, its random is kept. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Badminton : CompanyScene
    {
        public static readonly string[] STATES = { "off", "go", "set", "play", "pick" };
        static readonly double[] ZS = { .55, -.55 }, ALONG = { -.2, 0, .2 };   // BM_Z: where the two stand
        protected override string Hook => "bad155";
        public int From, Rest = 6, Rally, Hits; public bool Miss; public double S, Fly = 1, High = .4;   // who struck last; strokes left in the rally; rallies played, all the strokes; the last stroke is missed; how far the shuttle is, 0..1, its time and arc
        public double[] P0 = new double[3], P1 = new double[3]; public readonly double[] Sw = { 9, 9 }, Px = new double[2], Ptx = new double[2];   // where it flies from and to; since each swung; each one's step aside, and where to
        public readonly Part Racket, Shuttle;
        sealed class Court { public int C; public double K; }

        public Badminton(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 155) : base(land, lands, sites, folk, seed) { Cool = 70; Racket = NewPart("rs_bm_rack", 2, true); Shuttle = NewPart("rs_bm_shut", 1, true); }

        public override bool Ok() => EveNow < .55 && !(Wet > .2) && Wind < .45 && CamDist() < 44;   // bmOk
        bool Fits(int c, int h) => PlCell(c) && !folk.IsShore(c) && land.Heights[c] == h;   // bmCellOk

        public override bool Start(bool any)
        {
            if (St != "off" || !any && !Ok()) return false;
            var u = ToCam(); double tx = CamX(), tz = CamZ(), px = CamPX(), pz = CamPZ(), ry = Math.Atan2(pz - tz, tx - px) + (Rand() - .5) * .3, cs = Math.Cos(ry), sn = Math.Sin(ry); int ci = (int)Math.Floor(tx), cj = (int)Math.Floor(tz); var L = new List<Court>();
            for (int j = cj - 8; j <= cj + 8; j++)
                for (int i = ci - 8; i <= ci + 8; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j), h = land.Heights[c]; if (!Fits(c, h) || !Seen(c, u[0], u[1]) || SceneNear != null && SceneNear(i + .5, j + .5, 2.5)) continue;
                    bool ok = true; foreach (double z in ZS) foreach (double dl in ALONG) if (!Fits(CellAt(i + .5 + dl * cs + z * sn, j + .5 - dl * sn + z * cs), h)) ok = false;
                    if (ok) L.Add(new Court { C = c });
                }
            foreach (var o in L)
            {
                int i = o.C % land.W, j = o.C / land.W; o.K = Hyp(i + .5 - tx, j + .5 - tz) * .6 + Rand() * .5;
                for (int dj = -1; dj <= 1; dj++) for (int di = -1; di <= 1; di++) if (land.Inb(i + di, j + dj) && land.Obj[land.Idx(i + di, j + dj)] == Flora.T_TREE) o.K += 3;
                double l = Hyp(px - i - .5, pz - j - .5); if (l == 0) l = 1; double ux = (px - i - .5) / l, uz = (pz - j - .5) / l;
                for (int st = 1; st <= 3; st++) { int q = CellAt(i + .5 + ux * st, j + .5 + uz * st); if (land.Bld[q] != 0) o.K += 8; else if (land.Obj[q] == Flora.T_TREE) o.K += 3; }
            }
            Sort(L, (a, b) => a.K - b.K); SeenFirst(L, 6, s => s.C);
            for (int s = 0; s < L.Count && s < 6; s++)
            {
                double cx = L[s].C % land.W + .5, cz = L[s].C / land.W + .5; if (BearNear != null && BearNear(cx, cz, 7)) continue;
                int ga = CellAt(cx + ZS[0] * sn, cz + ZS[0] * cs), gb = CellAt(cx + ZS[1] * sn, cz + ZS[1] * cs);
                close.Clear(); foreach (var f in folk.People) if (Hyp(f.X - cx, f.Z - cz) < 25 && Comes(f, cx, cz) && folk.SceneFree(f)) close.Add(f);
                if (close.Count < 2) return false;
                Sort(close, (a, b) => Hyp(a.X - cx, a.Z - cz) - Hyp(b.X - cx, b.Z - cz));
                List<int> wa = WayTo(close[0], ga), wb = WayTo(close[1], gb); if (wa == null || wb == null) continue;
                Band.Clear(); Band.Add(close[0]); Band.Add(close[1]); C = L[s].C; X = cx; Z = cz; Gy = land.StandY(cx, cz); Ry = ry; Rally = 0; Hits = 0;
                for (int k = 0; k < 2; k++) { Px[k] = 0; Ptx[k] = 0; Sw[k] = 9; }
                SetOff(new List<List<int>> { wa, wb }); return true;
            }
            return false;
        }

        protected override void End() { Dismiss(.6, 1); St = "off"; Hide(); }   // bmFinish
        double[] Head(int k) => new[] { Px[k] - .1, .36, ZS[k] + (k == 0 ? -.08 : .08) };   // bmHead
        void Serve(int from)                           // bmServe
        {
            int to = 1 - from; From = from; S = 0; Fly = .95 + Rand() * .3; High = .3 + Rand() * .25; Rest--; Hits++; Miss = Rest <= 0; Ptx[to] = (Rand() - .5) * .24; P0 = Head(from);
            P1 = Miss ? new[] { Ptx[to] - .1 + (Rand() - .5) * .1, .02, ZS[to] * .55 } : new[] { Ptx[to] - .1, .36, ZS[to] + (to == 0 ? -.08 : .08) };
        }

        public override void Update(double dt, double t)
        {
            if (St == "off") { Hide(); if (Ok() && (Cool -= dt) <= 0) Cool = Start(false) ? 140 + Rand() * 80 : 15; return; }
            if (St == "go") { if (Meeting(dt, "set", .6)) return; }
            else if (Broken || Wet > .3) { End(); return; }
            U += dt; for (int k = 0; k < 2; k++) { Sw[k] += dt; Px[k] += (Ptx[k] - Px[k]) * Math.Min(1, dt * 3); }
            int to = 1 - From;
            if (St == "set") { if (U >= .6) { St = "play"; Rally = 0; Rest = 4 + (int)Math.Floor(Rand() * 6); Sw[0] = .1; Serve(0); } }
            else if (St == "play")
            {
                S = Math.Min(1, S + dt / Fly); if (!Miss && S * Fly >= Fly - .16 && Sw[to] > 1.5) Sw[to] = 0;
                if (S >= 1) { if (Miss) { St = "pick"; U = 0; if (NearCam(C)) Beep(260, .05, .006, "triangle", 180); } else { if (NearCam(C)) Beep(1500 + Rand() * 300, .04, .012, "triangle", 900); Serve(to); } }
            }
            else if (U >= 1.1)
            {
                if (++Rally >= 3) { if ((ChronOnce == null || ChronOnce("bad1")) && NearCam(C)) Say("Двое жителей играют в бадминтон"); End(); return; }   // «Жители играли в бадминтон»
                Rest = 4 + (int)Math.Floor(Rand() * 6); Sw[to] = .1; St = "play"; Serve(to);
            }
            Hide(); for (int k = 0; k < 2; k++) Player(k, dt);
            if (St == "play")
            {
                double c = Math.Cos(Ry), s = Math.Sin(Ry), ex = P1[0] - P0[0], ez = P1[2] - P0[2]; var w = In(P0[0] + ex * S, P0[2] + ez * S);
                Shut(w, P0[1] + (P1[1] - P0[1]) * S + 4 * High * S * (1 - S), new[] { -(ex * c + ez * s), -(P1[1] - P0[1] + 4 * High * (1 - 2 * S)), -(-ex * s + ez * c) });
            }
            else if (St == "pick") { bool lies = U < .55; var q = lies ? P1 : Head(1 - From); Shut(In(q[0], q[2]), lies ? .02 : q[1] - .12, new[] { 0.0, 1, 0 }); }
        }

        // one player: at its place, bent for the stroke or for the shuttle, the racket on the camera's side
        void Player(int k, double dt)
        {
            var f = Band[k]; var p = In(Px[k], ZS[k]); double e = Math.Min(1, dt * 8), sg = k == 0 ? -1 : 1, u = Sw[k] / .35, lean = 0;
            f.X += (p[0] - f.X) * e; f.Z += (p[1] - f.Z) * e; f.Rot = Ry + (k == 0 ? Math.PI : 0);
            if (St == "pick" && k == 1 - From) lean = .45 * Math.Sin(Math.PI * Math.Min(1, U / 1.1)); else if (u < 1) lean = .1 * Math.Sin(Math.PI * u);
            f.RotX = Reduced ? 0 : lean;
            double a = u < .45 ? .3 - 1.1 * u / .45 : u < 1 ? -.8 + 1.9 * (u - .45) / .55 : .3 + .8 * Math.Max(0, 1 - (u - 1) / 2.3); var h = In(Px[k] - .1, ZS[k] + sg * .03); var w = Wl(h[0], h[1]);
            Racket.Add(M4.Mul(M4.T(w[0], Gy + .2 - lean * .15, w[1]), M4.RY(Ry), M4.RX(sg * a)));
        }
        // the shuttle, its feathers toward v
        void Shut(double[] at, double y, double[] v)
        {
            double l = Math.Sqrt(v[0] * v[0] + v[1] * v[1] + v[2] * v[2]); if (l == 0) l = 1; var w = Wl(at[0], at[1]);
            Shuttle.Add(M4.Mul(M4.T(w[0], Gy + y, w[1]), M4.Stick(new double[3], new[] { v[0] / l, v[1] / l, v[2] / l }), M4.S(1.5, 1.5, 1.5)));
        }
    }
}
