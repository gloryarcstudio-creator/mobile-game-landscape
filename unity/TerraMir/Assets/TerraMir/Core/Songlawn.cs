// Step U1244: who listens when the player plays on the table harp (Core/Guslitune): up to eight residents on an open lawn of the village. One sits on a stool with the balalaika, one has a tambourine, the others clap, and the longer the tune goes
// well the more of them dance: a waltz in pairs, a ring hand in hand or a jig, each step on the beat at which the player plays. When the player waits, they wait, too. One looks at them over the strings, which are not here but in
// Runtime/GusliPanel. At night two lanterns stand in the grass.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Songlawn : ResidentScene
    {
        public const int MOST = 8, FEW = 4; public const double EYE = .42, AWAY = 2.15, SEAT = .118; const int AROUND = 34; const double KEPT = 6.5, ARMS = .47, TOGETHER = .155;      // how high the eye is, how far from it they dance; the stool; neighbours in the ring, and how far each of two stands from their middle
        public enum Part0 { Strings, Beats, Claps, Dances }
        public sealed class Actor { public Folk.Person F; public Part0 Does; public double L, D, HomeL, HomeD, W, Hop, Lean, Side; public int Mate = -1, K; public bool Joined; }      // L, D: to the left and ahead of the eye; W: how much it dances already
        public readonly List<Actor> Actors = new List<Actor>(); public Gusliplay Play { get; private set; } public double Face { get; private set; }
        readonly ResidentScene.Part stool, drum, lamp, flame; readonly Light[] glows = new Light[2]; double claps; bool lit;

        protected override string Hook => "";
        public Songlawn(LandShape land, Lands lands, Construction sites, Folk folk) : base(land, lands, sites, folk, 1244)
        {
            stool = NewPart("own_gs_stool", 1, true); drum = NewPart("own_gs_tambour", 1, true); lamp = NewPart("own_stl_lamp", 2, true); flame = NewPart("rs_wm_core", 2, false, 0xffd27a); for (int k = 0; k < 2; k++) { glows[k] = NewLight(0xffa840, false); glows[k].Far = 3.0; glows[k].Walks = true; } X = Z = -1e3;
        }
        public bool On => St == "on"; public override bool Takes(int c) => On && c == C; public override bool Holds(Folk.Person f) => f != null && On && Of(f) != null;
        public Actor Of(Folk.Person f) { foreach (var a in Actors) if (a.F == f) return a; return null; }
        public Folk.Person Strummer { get { if (On) foreach (var a in Actors) if (a.Does == Part0.Strings) return a.F; return null; } }
        public int Dancing { get { int n = 0; foreach (var a in Actors) if (a.Does == Part0.Dances && a.W > .5) n++; return n; } }

        // ---- where: an open level lawn not far from the hall, with room for them, nothing before the eye, and houses behind them
        bool Bare(double x, double z) { int i = (int)Math.Floor(x), j = (int)Math.Floor(z); if (!land.Inb(i, j)) return false; int c = land.Idx(i, j); return land.Bld[c] == 0 && land.Obj[c] == 0 && land.BridgeAt[c] == 0 && land.Rock[c] == 0 && land.StairCell[c] == 0 && !sites.WaterAt(c) && !lands.Hidden(c) && folk.Walkable(c); }
        void To(double x, double z, double face, double l, double d, out double px, out double pz) { double s = Math.Sin(face), c = Math.Cos(face); px = x + s * d + c * l; pz = z + c * d - s * l; }
        public Func<IEnumerable<int>> Lairs;      // where animals are at home: nobody dances on top of them
        bool Find()
        {
            Building hall = sites.Hall ?? sites.List.Find(b => b.Done && !b.Ruin && b.T == "house" && !lands.Hidden(land.Idx(b.I, b.J))); if (hall == null) return false; int i0 = hall.I + 1, j0 = hall.J + 1, from = -1; foreach (var f in folk.People) if (folk.SceneFree(f)) { from = folk.CellOf(f); break; } if (from < 0 && folk.People.Count > 0) from = folk.CellOf(folk.People[0]); var lairs = new List<int>(); if (Lairs != null) lairs.AddRange(Lairs()); double best = -1e9; var ways = new Dictionary<int, bool>();
            for (int j = Math.Max(2, j0 - AROUND); j <= Math.Min(land.H - 3, j0 + AROUND); j++) for (int i = Math.Max(2, i0 - AROUND); i <= Math.Min(land.W - 3, i0 + AROUND); i++)
            {
                double far = Hyp(i + .5 - i0, j + .5 - j0); int c = land.Idx(i, j); if (far > AROUND || !Bare(i + .5, j + .5) || land.Drowned(c) || land.Path[c] != 0) continue; bool near = false; for (int q = -1; q <= 1 && !near; q++) for (int p = -1; p <= 1 && !near; p++) { int o = land.Idx(i + p, j + q); near = land.Bld[o] != 0 || land.Obj[o] == Flora.T_TREE || land.Obj[o] == Flora.T_BOULDER; } if (near) continue; double y = land.StandY(i + .5, j + .5);
                for (int k = 0; k < 16; k++)
                {
                    double a = k * Math.PI / 8, score = -.045 * far; int bad = 0; for (double d = .5; d <= 2.95 && bad < 9; d += .4) { double wide = Math.Min(1.25, .25 + d * .55); foreach (double w in new[] { 0, .5, -.5, 1, -1 }) { To(i + .5, j + .5, a, w * wide, d, out double x, out double z); if (!Bare(x, z)) { bad += w == 0 || d < 1.4 ? 3 : 1; score -= Math.Abs(w) == 1 ? 1.3 : 2.2; } else { double off = Math.Abs(land.StandY(x, z) - y); if (off > .05) score -= Math.Min(1.5, off * 8); } } } if (bad >= 9) continue; To(i + .5, j + .5, a, 0, AWAY, out double mx, out double mz); foreach (int h in lairs) if (Hyp(h % land.W + .5 - mx, h / land.W + .5 - mz) < 3) score -= 1.6;
                    // behind them: houses and trees, not too near, and some sky
                    int homes = 0, last = -1; foreach (double w in new[] { -.42, -.21, 0, .21, .42 }) for (double d = 3.2; d <= 12; d += .8) { int p = (int)Math.Floor(i + .5 + Math.Sin(a + w) * d), r = (int)Math.Floor(j + .5 + Math.Cos(a + w) * d); if (!land.Inb(p, r)) continue; int o = land.Idx(p, r); if (lands.Hidden(o)) score -= .10; else if (land.Bld[o] != 0) { if (d < 4.2) score -= .30; if (land.Bld[o] != last) { last = land.Bld[o]; homes++; } } else if (land.Obj[o] == Flora.T_TREE && d < 4) score -= .15; if (land.StandY(p + .5, r + .5) > y + .6 + .1 * d) score -= .08; }
                    score += Math.Min(homes, 7) * .30; if (score <= best) continue; if (!ways.TryGetValue(c, out bool there)) ways[c] = there = from < 0 || !folk.CutOff(from, c); if (!there) break; best = score; C = c; Face = a;
                }
            }
            return best > -1e8;
        }

        // ---- who
        public bool Begin(Gusliplay play)
        {
            if (On) { Play = play; Sorts(); return true; } if (!Find()) { C = -1; return false; } St = "on"; U = 0; Play = play; X = C % land.W + .5; Z = C / land.W + .5; Gy = land.StandY(X, Z); To(X, Z, Face, 0, AWAY + 1.5, out double ax, out double az); land.Kept = new[] { ax, az, KEPT }; lit = EveNow > .30; Actors.Clear();
            var free = new List<(double d, Folk.Person f)>(); foreach (var f in folk.People) { double d = Hyp(f.X - X, f.Z - Z); if (folk.SceneFree(f) && Comes(f, X, Z, false)) free.Add((d, f)); } void Near() => free.Sort((p, q) => p.d != q.d ? p.d.CompareTo(q.d) : folk.People.IndexOf(p.f).CompareTo(folk.People.IndexOf(q.f))); Near();
            if (free.Count < FEW) { var busy = new List<(double d, Folk.Person f)>(); foreach (var f in folk.People) if (f.Role != null && Comes(f, X, Z, false)) busy.Add((Hyp(f.X - X, f.Z - Z), f)); busy.Sort((p, q) => p.d.CompareTo(q.d)); foreach (var p in busy) if (free.Count < FEW && folk.Leaves(p.f)) free.Add(p); }      // in a small settlement everybody is at work: some put it down for a while
            for (int k = 0; k < free.Count && k < MOST; k++) { var f = free[k].f; f.Path = null; f.State = "idle"; f.Next = "idle"; f.Wait = 99; Actors.Add(new Actor { F = f, K = k }); } Sorts(); foreach (var a in Actors) { a.L = a.HomeL; a.D = a.HomeD; Stand(a); a.F.Rot = To0(a); } return true;
        }
        // who does what: two dance; the third plays, the fourth drums; then another pair, and whoever is left claps
        void Sorts()
        {
            int n = Actors.Count; bool ring = Play.Tune != null && Play.Tune.Dance == Guslitune.Kind.Ring; var dances = new List<Actor>(); foreach (var a in Actors) { a.Mate = -1; a.Does = a.K == 2 ? Part0.Strings : a.K == 3 ? Part0.Beats : a.K < 6 || ring && a.K < 7 ? Part0.Dances : Part0.Claps; if (a.Does == Part0.Dances) dances.Add(a); a.W = 0; }
            if (!ring) for (int k = 0; k + 1 < dances.Count; k += 2) { dances[k].Mate = Actors.IndexOf(dances[k + 1]); dances[k + 1].Mate = Actors.IndexOf(dances[k]); }
            int claps = 0; for (int k = 0; k < n; k++)
            {
                var a = Actors[k]; switch (a.Does) { case Part0.Strings: a.HomeL = 1.02; a.HomeD = AWAY - .10; break; case Part0.Beats: a.HomeL = -1.02; a.HomeD = AWAY - .05; break; case Part0.Claps: a.HomeL = claps == 0 ? -.76 : .74; a.HomeD = AWAY + .76; claps++; break; default: int p = dances.IndexOf(a); double wide = Math.Min(.42, 1.35 / Math.Max(1, dances.Count)); a.HomeL = (p - (dances.Count - 1) / 2.0) * wide; a.HomeD = AWAY + .12 + .10 * Math.Abs(a.HomeL); break; }
                To(X, Z, Face, a.HomeL, a.HomeD, out double x, out double z); for (int q = 0; q < 8 && !(Bare(x, z) && Math.Abs(land.StandY(x, z) - Gy) < .12); q++) { a.HomeL *= .84; a.HomeD += q % 2 == 0 ? -.10 : .05; To(X, Z, Face, a.HomeL, a.HomeD, out x, out z); }      // nearer to the middle where there is no room
            }
        }
        double To0(Actor a) => Math.Atan2(-Math.Sin(Face) * a.D - Math.Cos(Face) * a.L, -Math.Cos(Face) * a.D + Math.Sin(Face) * a.L);      // the way to the player
        double Way(double l, double d) => Math.Atan2(Math.Sin(Face) * d + Math.Cos(Face) * l, Math.Cos(Face) * d - Math.Sin(Face) * l);      // a way told in the frame of the eye
        public void Change(Gusliplay play) { Play = play; Sorts(); }
        public void End() { if (!On) return; St = "off"; land.Kept = null; foreach (var a in Actors) { a.F.SitY = 0; a.F.RotX = a.F.RotZ = 0; Free(a.F, .5, 4); } Actors.Clear(); Play = null; Hide(); foreach (var g in glows) g.On = false; X = Z = -1e3; C = -1; }

        // ---- the dance
        void Stand(Actor a)
        {
            To(X, Z, Face, a.L, a.D, out double x, out double z); var f = a.F; f.X = x; f.Z = z; f.Wait = 99; f.State = "idle"; f.Next = "idle"; f.Set = false; f.DX = f.DZ = f.DY = 0; f.SitY = (a.Does == Part0.Strings ? SEAT : 0) + a.Hop; f.RotX = 0; f.RotZ = a.Lean;
        }
        static double Beats(double b, double of) => b - Math.Floor(b / of) * of;
        public override void Update(double dt, double t)
        {
            Hide(); foreach (var g in glows) g.On = false; if (!On) return; Actors.RemoveAll(a => !folk.People.Contains(a.F)); if (Play == null || land.Obj[C] != 0 || land.Bld[C] != 0) { End(); return; } dt = Math.Min(dt, .1); U += dt; double b = Play.Beat; bool goes = Play.Goes; int line = 0; foreach (var a in Actors) if (a.Does == Part0.Dances) line++;
            foreach (var a in Actors)
            {
                double l = a.HomeL, d = a.HomeD, face = To0(a), hop = 0, lean = 0; a.Joined = false; bool cheers = Play.Ended && Play.Over > .7 && Play.Over < Gusliplay.CHEER;
                if (a.Does == Part0.Dances) { bool dance = goes && !cheers && (Play.Mood > .22 + .10 * (a.K / 4) || a.W > .5 && Play.Mood > .15); a.W += ((dance ? 1 : 0) - a.W) * Math.Min(1, dt * 2.4); if (dance) Steps(a, b, line, ref l, ref d, ref face, ref hop, ref lean); }
                else if (goes) lean = .035 * Math.Sin(Math.PI * b / 2 + a.K);
                if (cheers && a.Does != Part0.Strings) hop = Math.Abs(Math.Sin(t * 6.5 + a.F.Ph)) * .045; if (Reduced) hop = lean = 0;
                double k = 1 - Math.Exp(-dt * (a.W > .8 ? 11 : 3.6)); a.L += (l - a.L) * k; a.D += (d - a.D) * k; a.Hop += (hop - a.Hop) * Math.Min(1, dt * 22); a.Lean += (lean - a.Lean) * Math.Min(1, dt * 9); a.F.Rot += Wrap(face - a.F.Rot) * Math.Min(1, dt * (a.W > .5 ? 12 : 6)); Stand(a);
            }
            Sounds(dt); Shows(t); Trod();
        }
        // the grass lies down before the eye and where they dance
        public Action<double, double, double, double, double, double, bool> Flat; void Trod() { if (Flat == null) return; Trod(.62, .95, 1.15, false); Trod(AWAY + .22, 1.45, .78, true); }
        void Trod(double d, double wide, double deep, bool round) { To(X, Z, Face, 0, d, out double x, out double z); double wx = x + TerraMath.Wdx(x, z), wz = z + TerraMath.Wdz(x, z); Flat(wx, wz, Math.Sin(Face), Math.Cos(Face), deep, wide, round); }
        // where somebody is at this beat: the places are those of the frame of the eye
        void Steps(Actor a, double b, int line, ref double l, ref double d, ref double face, ref double hop, ref double lean)
        {
            var kind = Play.Tune == null ? Guslitune.Kind.Jig : Play.Tune.Dance; int first = -1, pairs = 0; for (int k = 0; k < Actors.Count; k++) if (Actors[k].Does == Part0.Dances && (Actors[k].Mate < 0 || Actors[k].Mate > k)) { if (k == Math.Min(a.K, a.Mate < 0 ? a.K : a.Mate)) first = pairs; pairs++; }
            if (kind == Guslitune.Kind.Ring && line > 2)
            {
                int at = 0; for (int k = 0; k < a.K; k++) if (Actors[k].Does == Part0.Dances) at++; double r = ARMS / 2 / Math.Sin(Math.PI / line), way = 2 * Math.PI * at / line + RingWay(b); l = Math.Sin(way) * r; d = AWAY + .30 - Math.Cos(way) * r; face = Way(-Math.Sin(way), Math.Cos(way)); face += Math.Floor(b / 16) % 2 == 0 ? .5 : -.5; hop = .012 * Math.Abs(Math.Sin(Math.PI * b / 2)); a.Joined = a.W > .7; return;
            }
            double cl = pairs < 2 ? 0 : (first - (pairs - 1) / 2.0) * .78, cd = AWAY + .14 + (first % 2) * .12; if (a.Mate < 0) { Solo(a, b, cl, cd, ref l, ref d, ref face, ref hop, ref lean); return; } int e = a.Mate > a.K ? 1 : -1;
            if (kind == Guslitune.Kind.Waltz) { double turn = 2 * Math.PI * b / 6 + first * 1.3, go = 2 * Math.PI * b / 48 + first * Math.PI; cl = pairs < 2 ? Math.Sin(go) * .30 : Math.Sin(go) * .46; cd = AWAY + .22 - Math.Cos(go) * .24; Pair(a, turn, e, cl, cd, ref l, ref d, ref face); hop = .016 * (1 - Math.Cos(2 * Math.PI * b / 3)) * .5; lean = .03 * Math.Sin(2 * Math.PI * b / 6); return; }
            double phrase = Beats(b + first * 8, 32); if (phrase < 16) { double turn = phrase < 8 ? phrase / 8 : 2 - phrase / 8; Pair(a, 2 * Math.PI * turn * 1.5 + first, e, cl, cd, ref l, ref d, ref face); hop = Math.Abs(Math.Sin(Math.PI * b)) * .034; return; }
            l = cl + e * .20; d = cd; Solo(a, phrase + (e > 0 ? 0 : 4), l, d, ref l, ref d, ref face, ref hop, ref lean);
        }
        // hand in hand round their middle
        void Pair(Actor a, double turn, int e, double cl, double cd, ref double l, ref double d, ref double face) { double s = Math.Sin(turn) * e, c = Math.Cos(turn) * e; l = cl + c * TOGETHER; d = cd + s * TOGETHER; face = Way(-c, -s); a.Joined = a.W > .7; }
        // four beats from foot to foot, then once round
        void Solo(Actor a, double b, double cl, double cd, ref double l, ref double d, ref double face, ref double hop, ref double lean) { double q = Beats(b, 8); l = cl + .055 * Math.Sin(Math.PI * q / 2); d = cd; if (q >= 4) face += 2 * Math.PI * SStep(4, 7.6, q); else lean = .07 * Math.Sin(Math.PI * q); hop = Math.Abs(Math.Sin(Math.PI * b)) * .036; a.Side = q; }
        // the ring goes eight steps one way, eight back
        static double RingWay(double b) { double q = Beats(b, 32), u = q < 16 ? q / 16 : 2 - q / 16; return 2 * Math.PI * .5 * SStep(0, 1, u); }
        public double Beat(Folk.Person f) => Play == null ? 0 : Play.Ended && Play.Over > .7 ? U * 6.5 + f.Ph : Math.PI * Play.Beat;

        void Sounds(double dt)
        {
            if (Play.Ended && Play.Over > .8 && Play.Over < Gusliplay.CLAPS - .4) { if ((claps -= dt) <= 0) { claps = .035 + .05 * Rand() + .30 / Math.Max(2, Actors.Count) * Rand(); double f = 1050 + Rand() * 700; Hiss(f, f * .8, .022, .030 * (.6 + .6 * Rand()), .9); } }
        }
        void Shows(double t)
        {
            foreach (var a in Actors)
            {
                if (a.Does == Part0.Strings) { To(X, Z, Face, a.L, a.D, out double x, out double z); M4.Yxz(x + TerraMath.Wdx(x, z), land.StandY(x, z), z + TerraMath.Wdz(x, z), 0, a.F.Rot, 0, 1, stool.Next()); }
                if (a.Does == Part0.Beats) { var q = Tambour(); drum.Put(Body(a.F, false), M4.T(q.X, q.Y, q.Z), M4.RX(q.Ax), M4.RY(q.Ay), M4.RZ(q.Az)); }
            }
            double e = Evening.Sstep(.30, .55, EveNow); if (e <= 0) return; for (int k = 0; k < 2; k++)
            {
                To(X, Z, Face, k == 0 ? 1.28 : -1.24, 1.62, out double x, out double z); if (!Bare(x, z)) continue; double y = land.StandY(x, z) + .17; x += TerraMath.Wdx(x, z); z += TerraMath.Wdz(x, z); var m = M4.Yxz(x, y, z, 0, Face + k, 0, 1.15, lamp.Next()); flame.Add(m); var g = glows[k]; g.On = true; g.X = x; g.Y = y - .05; g.Z = z; g.Size = .6; g.Alpha = .42 * e; g.Power = 1.5 * e;
            }
        }
        // the tambourine in the left hand before the chest; the right one meets it on the beat
        Handwork.Held Tambour() { double b = Play.Beat, k = Play.Goes ? Math.Pow(Math.Abs(Math.Cos(Math.PI * b)), 6) : 0; return new Handwork.Held(.045, .318 + .010 * k, .150, -.25, .5, .35 + .10 * k); }

        // ---- how they stand, where their hands are
        public void Pose(Folk.Person f, ref Figure.Stance stance, ref Figure.Hands hands)
        {
            var a = Of(f); if (a == null) return; stance = a.Does == Part0.Strings ? Figure.Stance.Sit : Figure.Stance.Stand; hands = Figure.Hands.Down; if (a.Does == Part0.Strings) return; bool cheers = Play.Ended && Play.Over > .7 && Play.Over < Gusliplay.CHEER; if (cheers) { if (a.K % 2 == 0 && a.Does != Part0.Beats) hands = Figure.Hands.Up; return; } if (Play.Ended && Play.Over < Gusliplay.CLAPS) return;
            if (a.Does == Part0.Dances && a.W > .6 && !a.Joined && Play.Goes && a.Side >= 4) hands = Figure.Hands.Up; if (!Play.Goes && U > 1 && Math.Sin(U * .8 + f.Ph * 2) > .93) hands = Figure.Hands.Wave;
        }
        public void Grasp(Folk.Person f, out Grips.At? right, out Grips.At? left)
        {
            right = left = null; var a = Of(f); if (a == null) return; double b = Play.Beat, t = U; bool goes = Play.Goes;
            if (a.Does == Part0.Strings) { var q = Handwork.Balalaika(goes ? t : 0); right = q.Of(.004 + (goes ? .020 * Math.Sin(2 * Math.PI * b) : .01), .020, .020); left = q.Of(0, .200 - (goes ? .02 * (Math.Floor(b / 2) % 3) : 0), .010); return; }
            if (a.Does == Part0.Beats) { var q = Tambour(); left = q.Of(.030, -.050, 0); double k = goes ? Math.Pow(Math.Abs(Math.Cos(Math.PI * b)), 4) : 0; var m = q.Of(-.015, .010, .020); right = new Grips.At(m.X - .075 * (1 - k), m.Y - .03 * (1 - k), m.Z + .010 * (1 - k)); return; }
            if (a.Joined && a.Mate >= 0) { right = new Grips.At(-.060, .285, TOGETHER); left = new Grips.At(.060, .285, TOGETHER); return; }
            if (a.Joined) { Neighbour(a, 1, ref right, ref left); Neighbour(a, -1, ref right, ref left); return; }
            bool cheers = Play.Ended && Play.Over > .7 && Play.Over < Gusliplay.CHEER; if (Play.Ended && Play.Over > .7 && Play.Over < Gusliplay.CLAPS) { if (!cheers || a.K % 2 == 1) Clap(t * 2.6 + f.Ph, ref right, ref left); return; }
            if (!goes) return; if (a.Does == Part0.Dances && a.W > .6) { if (a.Side < 4) { right = new Grips.At(-.088, .212, .040); left = new Grips.At(.088, .212, .040); } return; } if (Play.Mood > .16) Clap(b * (Play.Pace < .42 ? .5 : 1) + (a.K % 2) * .03, ref right, ref left);
        }
        // the palms meet on every whole beat
        static void Clap(double b, ref Grips.At? right, ref Grips.At? left) { double g = .010 + .052 * Math.Pow(Math.Abs(Math.Sin(Math.PI * b)), .7); right = new Grips.At(-g, .292, .128); left = new Grips.At(g, .292, .128); }
        // the hand of the next one in the ring
        void Neighbour(Actor a, int step, ref Grips.At? right, ref Grips.At? left)
        {
            var ring = Actors.FindAll(o => o.Does == Part0.Dances); var n = ring[(ring.IndexOf(a) + step + ring.Count) % ring.Count]; To(X, Z, Face, (n.L - a.L) / 2, (n.D - a.D) / 2, out double x, out double z); x -= X; z -= Z; double s = Math.Sin(a.F.Rot), c = Math.Cos(a.F.Rot), u = x * c - z * s, w = x * s + z * c; var at = new Grips.At(u, .235, w); if (u > 0) left = at; else right = at;
        }
        public string Says(Folk.Person f) { var a = Of(f); return a == null ? null : a.Does == Part0.Strings ? "подыгрывает вам на балалайке" : a.Does == Part0.Beats ? "отбивает такт бубном" : a.Does == Part0.Dances && a.W > .5 ? "пляшет под ваши гусли" : "слушает гусли и хлопает в такт"; }

        // ---- the picture (CameraRig.Glass): target x, y, z, distance, pitch, yaw, field of view in degrees, near distance. The strings take the lower part of the screen, so those who dance stand in the upper one
        public void Eye(double[] g)
        {
            const double PITCH = .120, VIEW = 37; double y = Gy + EYE, far = AWAY + .2, sway = Reduced ? 0 : .010 * Math.Sin(U * .23), x0 = X + TerraMath.Wdx(X, Z), z0 = Z + TerraMath.Wdz(X, Z); double c = Math.Cos(PITCH), yaw = Face + sway; g[0] = x0 + Math.Sin(yaw) * c * far; g[1] = y - Math.Sin(PITCH) * far; g[2] = z0 + Math.Cos(yaw) * c * far; g[3] = far; g[4] = PITCH; g[5] = yaw; g[6] = VIEW; g[7] = far - .30;
        }
    }
}
