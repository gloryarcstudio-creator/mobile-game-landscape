// Neighbours on a bench by a house (step U582), the prototype's updatePsd324 (PSD, psdStart, psdTurns): in the summer (eve under .85), not in
// rain or a storm over .2, the camera within 44, on a level cell of the ring round a house. Three residents come (CompanyScene), a bench
// grows there. States: go → set 1.2 s (they sit down at x −.26, 0, .26) → chat 40 s → up 1.2 s (they stand, the bench shrinks) → off. The
// talk is a list of turns made at the start: a new speaker every 2.2–3.4 s with a bubble (0 dots, 1 «!», 2 «?», 3 a heart, 4 a fish, 5 a rain
// cloud, 6 the sun), a quarter of them end in laughter (7); the speaker leans and turns to a neighbour, the others turn to the speaker and
// nod. All three watch a resident who walks by within 2.4 in front of the bench (8, 9: eyes to the left, to the right); when they have gone
// the middle one says «!» and the others lean in to whisper. The bubbles grow with the camera's distance. The first talk near the view goes
// in the chronicle, with a message. The sounds are not ported, their random is kept. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class BenchTalk : CompanyScene
    {
        public static readonly string[] STATES = { "off", "go", "set", "chat", "up" };
        static readonly double[] SEAT = { -.26, 0, .26 };
        static readonly double[][] FLAT = { new[] { -.42, -.05 }, new[] { -.26, -.05 }, new[] { 0, -.05 }, new[] { .26, -.05 }, new[] { .42, -.05 }, new[] { -.26, .2 }, new[] { .26, .2 }, new[] { 0, .25 } };
        protected override string Hook => "psd324";
        public sealed class Turn { public double T, D; public int Who, Icon; public bool Laugh; }
        public readonly List<Turn> Turns = new List<Turn>();
        public double LookT, Gossip = -1; public int Watched;   // how far they are turned to the passer-by; when the whisper began (−1 none, −2 it will); passers-by
        double lookX, lookZ;
        public readonly int[] Icon = { -1, -1, -1 }; public readonly double[] Fade = new double[3];   // each one's bubble and how clear it is
        public double Big = 1;                         // the bubbles' size by the camera's distance
        // step U1123: whether the camera sees a point as drawn (null, as on the page: not asked). Behind a house a card stood alone on its roof
        public Func<double, double, double, bool> Plain; double looked; readonly bool[] seen = new bool[3]; readonly double[] open = new double[3];
        public readonly Part Bench; readonly Part[] bubble = new Part[10];

        public BenchTalk(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 324) : base(land, lands, sites, folk, seed)
        {
            Cool = 160; Bench = NewPart("rs_psd_bench", 1, true);
            for (int k = 0; k < 10; k++) bubble[k] = NewPicture("rs_psd_b" + k, 3);
        }

        public override bool Ok() => EveNow < .85 && !(Wet > .2) && CamDist() < 44;   // psdOk

        void Plan()                                    // psdTurns
        {
            Turns.Clear(); double t = .6; int sp = 1;
            while (t < 38.5)
            {
                int n = (int)Math.Floor(Rand() * 3); if (n == sp) n = (n + 1 + (int)Math.Floor(Rand() * 2)) % 3;
                sp = n; double d = 2.2 + Rand() * 1.2; int icon = (int)Math.Floor(Rand() * 7); Turns.Add(new Turn { T = t, D = d, Who = sp, Icon = icon, Laugh = Rand() < .25 }); t += d + .35;
            }
        }

        public override bool Start(bool any)
        {
            if (St != "off" || !any && !Ok()) return false;
            var u = ToCam(); double px = CamPX(), pz = CamPZ(), tx = CamX(), tz = CamZ(), ry = Math.Atan2(u[0], u[1]), sn = Math.Sin(ry), cs = Math.Cos(ry); var L = new List<Site>();
            foreach (int c in RingCells(any, any ? 14 : 12))
            {
                double cx = c % land.W + .5, cz = c / land.W + .5, y0 = land.StandY(cx, cz), k = Hyp(cx - px, cz - pz) * .3 + Hyp(cx - tx, cz - tz) * .6 + (Seen(c, u[0], u[1]) ? 0 : 6) + Crowd(cx, cz, 1.2) * 1.5;
                if (Array.Exists(FLAT, p => Math.Abs(land.StandY(cx + p[0] * cs + p[1] * sn, cz - p[0] * sn + p[1] * cs) - y0) > .03)) continue;
                for (int d = -1; d <= 1; d += 2) { int q = CellAt(cx + d * .6 * cs, cz - d * .6 * sn); if (q != c && (land.Bld[q] != 0 || land.Obj[q] != 0)) k += 2; }
                L.Add(new Site { C = c, K = Toward(cx, cz, u, k), X = cx, Z = cz, Ry = ry });
            }
            Sort(L, (a, b) => a.K - b.K); SeenFirst(L, 5, s => s.C);
            for (int s = 0; s < Math.Min(5, L.Count); s++)
            {
                if (!Take(L[s], new double[3], new double[3], 3, 8)) continue;
                Plan(); LookT = 0; Gossip = -1; Watched = 0; return true;
            }
            return false;
        }
        protected override void End() { Dismiss(.5, .8); St = "off"; Cool = 340 + Rand() * 200; Hide(); Icon[0] = Icon[1] = Icon[2] = -1; }

        double[] Place(double grow) => Put(0, 0, -.05, 0, grow);

        public override void Update(double dt, double t)
        {
            if (Meeting(dt, "set", 1.2)) { if (St == "go") Bench.Add(Place(Math.Min(1, W / .8))); return; }
            if (Broken) { End(); return; }
            foreach (var f in Band) f.Wait = 99;
            Hide(); double u0 = U; U += dt; string st = St; double u = U, e = Math.Min(1, u / Dur), m = Reduced ? .4 : 1; bool near = NearCam(C) && CamDist() < 38, chat = st == "chat"; bool At(double te) => chat && u0 < te && u >= te;
            Bench.Add(Place(st == "up" ? 1 - SStep(.5, 1, e) : 1));
            Folk.Person by = null;                     // the nearest who walks by in front of the bench
            if (chat) { double bd = 2.4; foreach (var f in folk.People) { if (f.State != "walk" || Band.Contains(f)) continue; double d = Hyp(f.X - X, f.Z - Z); if (d >= bd || (f.X - X) * Math.Sin(Ry) + (f.Z - Z) * Math.Cos(Ry) < -.2) continue; bd = d; by = f; } }
            if (by != null) { LookT = Math.Min(1, LookT + dt * 3); lookX = by.X; lookZ = by.Z; if (LookT >= 1 && Gossip < 0) Gossip = -2; }
            else { LookT = Math.Max(0, LookT - dt * 2); if (Gossip == -2 && LookT < .5) { Gossip = u; Watched++; if (near) { Beep(330, .08, .009, "triangle", 470); Beep(350, .1, .009, "triangle", 520, .11); } } }
            if (Gossip >= 0 && u - Gossip > 2.4) Gossip = -1;
            double gos = Gossip >= 0 ? u - Gossip : -1; var cur = chat && gos < 0 && LookT < .3 ? Turns.Find(q => u >= q.T && u < q.T + q.D) : null;
            foreach (var q in Turns) if (At(q.T) && gos < 0 && LookT < .3 && near) for (int k = 0; k < 3; k++) Beep(185 + Rand() * 95, .07, .007, "triangle", 0, k * .12);
            foreach (var q in Turns) if (q.Laugh && At(q.T + q.D - .7) && gos < 0 && near) for (int k = 0; k < 3; k++) Beep(430 - 20 * k, k == 2 ? .12 : .09, .01, "triangle", k == 2 ? 340 : 390 - 20 * k, k * .13);
            double end = cur != null ? cur.T + cur.D : 0, laugh = cur != null && cur.Laugh && u > end - .8 ? Math.Sin(Math.PI * Math.Min(1, (u - (end - .8)) / .8)) : 0;
            double slide = st == "set" ? SStep(0, .7, e) : 1, sit = st == "set" ? SStep(.3, 1, e) : st == "up" ? 1 - SStep(0, .5, e) : 1, fw = st == "up" ? .2 * SStep(0, .6, e) : 0;
            for (int q = 0; q < Band.Count; q++)
            {
                var f = Band[q]; var p = Pt(SEAT[q], -.05 + fw); double face = Ry, rx = 0, hop = 0;
                if (st == "set") { f.X = Ax[q] + (p[0] - Ax[q]) * slide; f.Z = Az[q] + (p[1] - Az[q]) * slide; } else { f.X = p[0]; f.Z = p[1]; }
                if (cur != null)
                {
                    int who = cur.Who;
                    if (q == who) { int to = who != 1 ? 1 : Math.Floor(cur.T * 7) % 2 != 0 ? 0 : 2; face += (to > q ? 1 : -1) * .5; rx = .1 + .04 * Math.Sin(u * 9) * m; }
                    else { face += (who > q ? 1 : -1) * (Math.Abs(who - q) > 1 ? .6 : .45); rx = .05 + .05 * Math.Max(0, Math.Sin(u * 6 + q)) * m; }
                }
                if (laugh > 0) { rx = -.14 * laugh; hop = Math.Abs(Math.Sin(u * 16 + q)) * .02 * laugh * m; }
                if (LookT > 0) { double d = Math.Max(-1.3, Math.Min(1.3, Wrap(Math.Atan2(lookX - f.X, lookZ - f.Z) - Ry))); face = face + (Ry + d - face) * SStep(0, 1, LookT); rx = rx * (1 - LookT) + .13 * LookT; }
                if (gos >= 0) { double k = Math.Sin(Math.PI * Math.Min(1, gos / 2.4)); if (q == 1) rx = .12 * k; else { face = Ry + (q == 0 ? 1 : -1) * .75 * k; rx = .16 * k; } }
                Lean(f, face, rx, dt, 7, 8); f.SitY = (Gy + .1 - land.StandY(f.X, f.Z)) * sit + hop;
            }
            Big = Math.Max(1, Math.Min(2.4, CamDist() / 10));
            looked -= dt;
            for (int q = 0; q < 3; q++)
            {
                var f = Band[q]; int ic = -1; double a = 0;
                if (LookT > .5) { ic = (lookX - X) * Math.Cos(Ry) - (lookZ - Z) * Math.Sin(Ry) > 0 ? 9 : 8; a = Math.Min(1, (LookT - .5) * 4); }
                else if (gos >= 0) { if (q == 1 && gos < 1.8) { ic = 1; a = Math.Min(1, Math.Min(gos / .15, (1.8 - gos) / .25)); } }
                else if (cur != null) { if (cur.Laugh && u > end - .8) { ic = 7; a = Math.Min(1, (end - u) / .25); } else if (q == cur.Who) { ic = cur.Icon; a = Math.Min(1, Math.Min((u - cur.T) / .15, (end - .8 - u) / .25)); } }
                if (Plain != null) { if (looked <= 0) { looked = .2; for (int k = 0; k < 3; k++) { var o = Band[k]; seen[k] = Plain(o.X + TerraMath.Wdx(o.X, o.Z), Gy + .36, o.Z + TerraMath.Wdz(o.X, o.Z)); } } open[q] = Math.Max(0, Math.Min(1, open[q] + (seen[q] ? dt : -dt) * 4)); a *= open[q]; }
                if (a <= 0) ic = -1; Icon[q] = ic; if (ic < 0) continue;
                Fade[q] = a; bubble[ic].Show(M4.Bill(f.X + TerraMath.Wdx(f.X, f.Z), Gy + .1 + .47, f.Z + TerraMath.Wdz(f.X, f.Z), CamQ(), 0, .27 * Big), a);
            }
            if (st == "set" && e >= 1) Next("chat", 40);
            else if (chat && e >= 1) Next("up", 1.2);
            else if (st == "up" && e >= 1) { End(); return; }
            if (At(1.5) && !Said && near) { Said = true; Tell("psd1", "Соседи сидят на лавочке и обсуждают прохожих"); }   // «Соседи впервые сидели на лавочке у дома и судачили»
        }
    }
}
