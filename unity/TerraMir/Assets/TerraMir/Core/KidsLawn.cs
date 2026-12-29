// The children's games from step U114 on, on the lawn and elsewhere (the rest of Core/Kids).
// Step U114: blind man's buff (kidBlind, jmCalc, jmPose, updateBlind145; the prototype's v145): two to five children on a
// lawn cell as the hoop takes (not one with tag on it), two games at most. One, chosen at random, is blindfolded and stands
// 1.4 s; then it gropes at .28 (.5 when within .3) with a wobble towards someone, calling every 2-3.5 s and turning to the
// one who answers (a high hop), else choosing again every 2.5 s. The others keep to a ring of .48, spread by their order
// and turned to «it»; when it comes within .38 each decides once (six in ten) to slip away at .5, else stands still for up
// to 1.5 s and then slips away. A touch (.13) after the stand makes the caught one «it»; the second catch goes into the
// chronicle (blind1) and is told. One alone drifts to the middle facing the camera's target and hops.
// Step U115: the puppet show (kidPuppet): up to four children go to the cells a step before a booth with a resident playing
// in it (Core/Puppets), two to a cell, stand side by side facing it and bob now and then, jumping as they laugh.
// Step U116: the story bench (kidStory): a child runs to a bench with a teller on it and room, 24 steps away at most (the
// playground's way, after the named games, goes 16), and listens there as before (pk 88).
// Step U117: hide-and-seek (kidHide, hsSpots, hsLine, hsPose, hsFind, updateHide): one game at a time, a while after the
// last (20 s at the start, 50-90 s after each). A child at home picks a base near its house (one of eight cells tried) with
// two or more hiding places within three cells: a free cell beside a tree, bush, rock or house, seen straight from the base
// over level, free land; two or three friends at home within 9 join it (24 steps away at most). They gather round the base,
// the seeker counts to ten facing away while the others run and crouch at their places (10 s at most), then it walks to
// each in turn (round by the base when the way is not straight), the one found runs back; the first find goes into the
// chronicle. The game ends 2.5 s after the last is found (45 s of seeking at most), or when the seeker or all but one leave.
// Step U118: paper boats (kidPaper): up to three children on free cells of the low shore, side by side facing the water,
// crouch and set a boat on it every 14 s (Core/PaperBoats), then stand watching it, swaying, with a hop.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed partial class Kids
    {
        public const int PK_BLIND = 1013;                // h.pk 'blind': blind man's buff (step U114)
        public const string BLIND_CHRON = "blind1";      // «Дети впервые играли на лужайке в жмурки»
        public const string BLIND_TOAST = "Дети играют в жмурки";
        public const int JM_N = 2;                       // JM_N: games at a time, the blindfolds drawn

        // JM: blind man's buff on each cell: who is «it» and who was before, when it may move (Fr), the catches; whom it gropes
        // towards (Tgt) until Tt; when it calls next (Call), who answers (Cl) and when (Clt); each child's place about the
        // cell's middle, its speed, heading, wobble (Wo), whether it slips away (Al: not decided yet, yes, no) and how long it
        // has stood (Fz) (P); stepped once a frame (Ct)
        public sealed class BlindPos { public double X, Z, Vx, Vz, Ry, Wo, Fz; public bool? Al; }
        public sealed class BlindGame
        {
            public Kid It, Prev, Tgt, Cl;
            public readonly Dictionary<Kid, BlindPos> P = new Dictionary<Kid, BlindPos>();
            public double Ct = -1, Fr, Tt, Call, Clt = -9;
            public int N;
        }
        public readonly Dictionary<int, BlindGame> JM = new Dictionary<int, BlindGame>();
        public int JmN;                                  // jmN: catches
        public bool PlayBlind;                           // kidTryPlay tries blind man's buff (LandView sets it, as Leapfrog)
        public const int PK_PUPPET = 1014;               // h.pk 'puppet': watching the puppet show (step U115)
        public Puppets Puppets;                          // the shows they watch and laugh at
        static readonly int[] SEAT_X = { 0, -1, 1 };     // the places before a booth, banLocal(c, x, 1)
        public bool StoryWalk;                           // kidTryPlay tries the story bench (LandView sets it, as Leapfrog)
        public const int PK_HIDE = 1015;                 // h.pk 'hide': hide-and-seek (step U117)
        public const string HIDE_CHRON = "hide1";        // «Дети впервые играли в прятки»
        public const string HIDE_TOAST = "Нашёлся! Дети играют в прятки";
        // a hiding place: where the child crouches, facing what it hides behind, on cell C
        public sealed class HideSpot { public double X, Z, Rot; public int C; }
        // hsG: the base cell and its middle, the team (the seeker first), their places, where each is (P) and how it goes
        // (St: gather, run, hid, found, home), the phase (Ph: gather, count, seek, end, over) and its time, the one sought,
        // the count, the way the seeker faces while counting, and whether it goes round by the base to the one sought
        public sealed class HideGame
        {
            public int B, Tgt = -1, Cnt, ViaT;
            public double Bx, Bz, Face, T;
            public string Ph = "gather";
            public bool? Via;
            public readonly List<Kid> Team = new List<Kid>();
            public readonly List<HideSpot> Spot = new List<HideSpot>();
            public readonly List<double[]> P = new List<double[]>();
            public readonly List<string> St = new List<string>();
        }
        public HideGame HsG;                             // hsG: the game going on
        public double HsCool = 20;                       // hsCool: till the next may start
        public int HsGames, HsFound;
        public bool PlayHide;                            // kidTryPlay tries hide-and-seek (LandView sets it, as Leapfrog)
        public Func<int, bool> NearCam;                  // nearCam(c): a find near the camera is told now and then
        public const int PK_PAPER = 1016;                // h.pk 'paper': paper boats (step U118)
        public PaperBoats Papers;                        // the boats they set on the water

        // the other children playing pk (on c, when given) or on their way to
        int Playing(Kid h, int pk, int c = -1)
        {
            int n = 0;
            foreach (var o in List) if (o != h && o.Pk == pk && (c < 0 || o.Play == c) && (o.St == "play" || o.St == "walk" && o.Next == "play")) n++;
            return n;
        }

        // kidBlind(h): ten at most in two games; to a game with fewer than five 12 steps away at most, else (while there are
        // fewer than two games) to a cell as the hoop takes with no game of tag or blind man's buff, 14 steps away at most
        public bool Blind(Kid h)
        {
            if (!TagOk()) return false;
            if (Playing(h, PK_BLIND) >= JM_N * 5) return false;
            Func<int, bool> join = x => JM.ContainsKey(x) && Playing(h, PK_BLIND, x) < 5;
            if (!Go(h, join, "play", 12) && (JM.Count >= JM_N || !Go(h, x => HpCell(x, h) && !JM.ContainsKey(x) && !TG.ContainsKey(x), "play", 14))) return false;
            int c = h.Path.Count > 0 ? h.Path[h.Path.Count - 1] : CellAt(h.X, h.Z);
            h.Play = c; h.Pk = PK_BLIND;
            if (!JM.ContainsKey(c)) JM[c] = new BlindGame();
            return true;
        }

        // jmCalc(c, t, dt)
        public BlindGame BlindCalc(int c, double t, double dt)
        {
            if (!JM.TryGetValue(c, out var S)) return null;
            if (S.Ct == t) return S;
            S.Ct = t;
            int i = c % land.W, j = c / land.W;
            double cx = i + .5, cz = j + .5;
            const double RAD = .62;
            var P = new List<Kid>();
            foreach (var o in List) if (o.Pk == PK_BLIND && o.St == "play" && o.Play == c) P.Add(o);
            var gone = new List<Kid>();
            foreach (var o in S.P.Keys) if (!P.Contains(o)) gone.Add(o);
            foreach (var o in gone) S.P.Remove(o);
            foreach (var o in P)
                if (!S.P.ContainsKey(o)) { double a = Mr() * 6.283, r = .3 + Mr() * .2; S.P[o] = new BlindPos { X = Math.Sin(a) * r, Z = Math.Cos(a) * r, Ry = a + Math.PI, Wo = Mr() * 6.283 }; }
            if (P.Count < 2)
            {
                S.It = null;
                foreach (var o in P) { var q0 = S.P[o]; q0.X *= 1 - Math.Min(1, dt * 2); q0.Z *= 1 - Math.Min(1, dt * 2); q0.Vx = q0.Vz = 0; q0.Ry = Math.Atan2(CamX() - cx, CamZ() - cz); }
                return S;
            }
            if (S.It == null || !P.Contains(S.It)) { S.It = P[(int)Math.Floor(Mr() * P.Count)]; S.Fr = t + 1.4; S.Tgt = null; }
            var it = S.It; var qi = S.P[it];
            var O = P.FindAll(e => e != it);
            dt = Math.Min(dt, .1);
            if (t > S.Fr && t > S.Call) { S.Call = t + 2 + Mr() * 1.5; S.Cl = O[(int)Math.Floor(Mr() * O.Count)]; S.Clt = t; S.Tgt = S.Cl; if (NearCam != null && NearCam(c)) { this.Beep(780, .12, .005, "sine", 760); this.Beep(610, .17, .005, "sine", 590, .18); } }
            if (S.Tgt == null || !O.Contains(S.Tgt) || t > S.Tt)
            {
                if (S.Tgt == null || !O.Contains(S.Tgt) || Mr() < .4) S.Tgt = O[(int)Math.Floor(Mr() * O.Count)];
                S.Tt = t + 2.5;
            }
            for (int n = 1; n < O.Count; n++)   // by the children's numbers (the list is in that order already)
            {
                var y = O[n]; int b = n - 1;
                while (b >= 0 && O[b].K > y.K) { O[b + 1] = O[b]; b--; }
                O[b + 1] = y;
            }
            foreach (var h in P)
            {
                var q = S.P[h]; double dx = 0, dz = 0, sp = 0;
                if (h == it)
                {
                    if (t > S.Fr)
                    {
                        var p = S.P[S.Tgt]; q.Wo += dt * 1.3;
                        double w = Math.Sin(q.Wo) * .7 + Math.Sin(q.Wo * 2.3) * .3, ax = p.X - q.X, az = p.Z - q.Z, c2 = Math.Cos(w), s2 = Math.Sin(w);
                        dx = ax * c2 - az * s2; dz = ax * s2 + az * c2; sp = Hyp(ax, az) < .3 ? .5 : .28;
                    }
                }
                else
                {
                    int k = O.IndexOf(h);
                    double a0 = c * 1.7 % 6.283 + k * 6.283 / O.Count, hx = Math.Sin(a0) * .48, hz = Math.Cos(a0) * .48, ex = q.X - qi.X, ez = q.Z - qi.Z, d = Hyp(ex, ez);
                    if (d > .5) { q.Al = null; q.Fz = 0; }
                    else if (d < .38 && q.Al == null) q.Al = Mr() < .6;
                    if (d < .38 && q.Al == false && t > S.Fr && (q.Fz += dt) > 1.5) q.Al = true;
                    if (d < .38 && t > S.Fr && q.Al == true)
                    {
                        double dd = d != 0 ? d : 1;
                        dx = ex / dd; dz = ez / dd;
                        double r = Hyp(q.X, q.Z);
                        if (r > RAD * .7)
                        {
                            double tx = -q.Z / r, tz = q.X / r, sg = tx * dx + tz * dz >= 0 ? 1 : -1;
                            dx = dx * .3 + tx * sg; dz = dz * .3 + tz * sg; dx -= q.X / r * .6; dz -= q.Z / r * .6;
                        }
                        sp = .5;
                    }
                    else if (d < .38 && t > S.Fr) sp = 0;
                    else { dx = hx - q.X; dz = hz - q.Z; double dl0 = Hyp(dx, dz); sp = dl0 > .04 ? Math.Min(.35, dl0 * 2) : 0; }
                }
                double dl = Hyp(dx, dz);
                if (dl > 1e-4) { dx /= dl; dz /= dl; }
                double kk = Math.Min(1, dt * 6);
                q.Vx += (dx * sp - q.Vx) * kk; q.Vz += (dz * sp - q.Vz) * kk; q.X += q.Vx * dt; q.Z += q.Vz * dt;
                double rr = Hyp(q.X, q.Z);
                if (rr > RAD) { q.X *= RAD / rr; q.Z *= RAD / rr; }
                if (h == it) { if (Hyp(q.Vx, q.Vz) > .03) q.Ry = Math.Atan2(q.Vx, q.Vz); }
                else if (Hyp(q.Vx, q.Vz) > .2) q.Ry = Math.Atan2(q.Vx, q.Vz);
                else
                {
                    double da = Math.Atan2(qi.X - q.X, qi.Z - q.Z) - q.Ry;
                    while (da > Math.PI) da -= 6.283;
                    while (da < -Math.PI) da += 6.283;
                    q.Ry += da * Math.Min(1, dt * 3);
                }
            }
            if (t > S.Fr)
            {
                foreach (var o in O)
                {
                    if (o == S.Prev && t < S.Fr + 1.2 && O.Count > 1) continue;
                    var p = S.P[o];
                    if (Hyp(p.X - qi.X, p.Z - qi.Z) < .13)
                    {
                        S.Prev = it; S.It = o; S.Fr = t + 1.4; S.N++; JmN++; p.Vx = p.Vz = qi.Vx = qi.Vz = 0; S.Tgt = null; S.Call = t + 2.5;
                        if (NearCam != null && NearCam(c)) { this.Beep(1100, .12, .006, "triangle", 1500); this.Beep(1400, .14, .005, "triangle", 1800, .13); }
                        if (JmN >= 2 && folk.ChronOnce(BLIND_CHRON)) Toast?.Invoke(BLIND_TOAST, 3f);
                        break;
                    }
                }
            }
            return S;
        }

        // jmPose: alone, hopping; «it» stands, then gropes leaning forward; the others bob while it stands, lean as they run,
        // and otherwise bob lightly, the one who answered with a high hop
        void BlindPose(Kid h, double t, int c, double cx, double cz, out double lift, out double hop)
        {
            lift = double.NaN;
            var S = BlindCalc(c, t, pdt);
            if (S == null || !S.P.TryGetValue(h, out var q)) { h.X = cx; h.Z = cz; hop = 0; return; }
            h.X = cx + q.X; h.Z = cz + q.Z; h.Rot = q.Ry;
            double v = Hyp(q.Vx, q.Vz);
            if (S.It == null) { h.Tilt = 0; hop = Math.Abs(Math.Sin(t * 7 + h.Ph)) * .05; return; }
            if (S.It == h) { h.Tilt = t < S.Fr ? 0 : .16; hop = t < S.Fr ? 0 : Math.Abs(Math.Sin(t * 6 + h.Ph)) * .012; return; }
            if (t < S.Fr) { h.Tilt = 0; hop = Math.Abs(Math.Sin(t * 9 + h.Ph)) * .03; return; }
            if (v > .2) { h.Tilt = Math.Min(.18, v * .2); hop = Math.Abs(Math.Sin(t * 14 + h.Ph)) * Math.Min(.05, v * .06); return; }
            h.Tilt = 0;
            double call = S.Cl == h && t - S.Clt < .5 ? Math.Sin(Math.PI * (t - S.Clt) / .5) * .07 : 0;
            hop = call != 0 ? call : Math.Abs(Math.Sin(t * 8 + h.Ph)) * .022;
        }

        // kidPuppet(h): not late in the evening; to a cell a booth's places fall in (land, nothing on it, about as high as the
        // booth) with fewer than two children, 20 steps away at most; four at most
        public bool Puppet(Kid h)
        {
            if (Puppets == null || EveNow() > .65 || Playing(h, PK_PUPPET) >= KID_CAP[PK_PUPPET]) return false;
            var bs = folk.CellsOf(Folk.T_PUPPETS).FindAll(e => !lands.Hidden(e) && Puppets.Master(e) != null);
            if (bs.Count == 0) return false;
            int bo = -1;
            Func<int, bool> goal = x =>
            {
                if (Hgt(x) < 2 || land.Obj[x] != 0 || land.Bld[x] != 0 || land.BridgeAt[x] != 0 || land.StairCell[x] != 0) return false;
                foreach (var b in bs) if (Seat(x, b) && Math.Abs(Hgt(b) - Hgt(x)) <= 1 && At(x, h) < 2) { bo = b; return true; }
                return false;
            };
            if (!Go(h, goal, "play", 20)) return false;
            h.Play = h.Path.Count > 0 ? h.Path[h.Path.Count - 1] : CellAt(h.X, h.Z); h.Booth = bo; h.Pk = PK_PUPPET;
            return true;
        }

        // kidStory(h): not late at night, to a story bench with a teller on it (storyOn) and room, 24 steps away at most
        public bool StoryBench(Kid h)
        {
            if (EveNow() > .8) return false;
            var S = folk.CellsOf(Folk.T_STORY).FindAll(e => !lands.Hidden(e) && PlayKind(e) == Folk.T_STORY && At(e, h) < KID_CAP[Folk.T_STORY]);
            if (S.Count == 0) return false;
            if (!Go(h, x => S.Contains(x), "play", 24)) return false;
            h.Play = h.Path.Count > 0 ? h.Path[h.Path.Count - 1] : CellAt(h.X, h.Z); h.Pk = Folk.T_STORY;
            return true;
        }

        // Array.sort with a coin for a comparer (()=>Math.random()-.5): each moved back past those the coin puts after it, so
        // a coin that always says .5 keeps the order
        void RandSort<T>(List<T> a)
        {
            for (int n = 1; n < a.Count; n++)
            {
                var y = a[n]; int b = n - 1;
                while (b >= 0 && Mr() - .5 > 0) { a[b + 1] = a[b]; b--; }
                a[b + 1] = y;
            }
        }

        // hsLine(B, x0, z0, x1, z1, S, S0): every .15 along the way, a cell as high as the base, free and shown (the base, the
        // place's cell and S0 aside)
        bool HsLine(int B, double x0, double z0, double x1, double z1, int S, int S0)
        {
            int H0 = Hgt(B);
            double d = Hyp(x1 - x0, z1 - z0);
            int n = Math.Max(1, (int)Math.Ceiling(d / .15));
            for (int k = 0; k <= n; k++)
            {
                double x = x0 + (x1 - x0) * k / n, z = z0 + (z1 - z0) * k / n;
                int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
                if (!land.Inb(i, j)) return false;
                int e = land.Idx(i, j);
                if (e == B || e == S || e == S0) continue;
                if (Hgt(e) != H0 || land.Bld[e] != 0 || land.Obj[e] != 0 || land.Rock[e] != 0 || land.BridgeAt[e] != 0 || land.StairCell[e] != 0 || lands.Hidden(e)) return false;
            }
            return true;
        }

        // hsSpots(B): within three cells (not next to the base), each free cell as high with a tree, bush, rock or house
        // beside it (the first side so in DIRS' order) seen straight from the base: .3 toward it, facing it; shuffled
        public List<HideSpot> HsSpots(int B)
        {
            int bi = B % land.W, bj = B / land.W;
            double bx = bi + .5, bz = bj + .5;
            var L = new List<HideSpot>();
            for (int j = bj - 3; j <= bj + 3; j++)
                for (int i = bi - 3; i <= bi + 3; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int e = land.Idx(i, j);
                    if (e == B || Hgt(e) != Hgt(B) || land.Obj[e] != 0 || land.Rock[e] != 0 || land.Bld[e] != 0 || land.BridgeAt[e] != 0 || land.StairCell[e] != 0 || lands.Hidden(e)) continue;
                    if (Hyp(i - bi, j - bj) < 1.4) continue;
                    for (int q = 0; q < 4; q++)
                    {
                        int a = i + HDX[q], b = j + HDZ[q];
                        if (!land.Inb(a, b)) continue;
                        int o = land.Idx(a, b);
                        if (!(land.Obj[o] != 0 || land.Bld[o] != 0 || land.Rock[o] != 0)) continue;
                        double x = i + .5 + HDX[q] * .3, z = j + .5 + HDZ[q] * .3;
                        if (HsLine(B, bx, bz, x, z, e, -1)) { L.Add(new HideSpot { X = x, Z = z, Rot = Math.Atan2(HDX[q], HDZ[q]), C = e }); break; }
                    }
                }
            RandSort(L);
            return L;
        }

        // kidHide(h)
        public bool Hide(Kid h)
        {
            if (HsG != null || HsCool > 0 || EveNow() > .55 || Rain != null && Rain(.2) || h.B == null) return false;
            var bd = h.B; var C = new List<int>();
            for (int j = bd.J - 3; j <= bd.J + 4; j++)
                for (int i = bd.I - 3; i <= bd.I + 4; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int e = land.Idx(i, j);
                    if (Hgt(e) >= 2 && land.Obj[e] == 0 && land.Rock[e] == 0 && land.Bld[e] == 0 && land.BridgeAt[e] == 0 && land.StairCell[e] == 0 && !lands.Hidden(e)) C.Add(e);
                }
            RandSort(C);
            int B = -1; List<HideSpot> S = null;
            for (int k = 0; k < C.Count && k < 8; k++) { var sp = HsSpots(C[k]); if (sp.Count >= 2) { B = C[k]; S = sp; break; } }
            if (B < 0) return false;
            double bx = B % land.W + .5, bz = B / land.W + .5;
            var team = new List<Kid> { h }; var paths = new List<List<int>>();
            var p0 = folk.PathTo(CellAt(h.X, h.Z), B, 24);
            if (p0 == null || p0.Count > 24) return false;
            paths.Add(p0);
            foreach (var o in List)
            {
                if (team.Count >= 1 + Math.Min(3, S.Count)) break;
                if (o == h || o.B == null || !o.Ok || o.St != "home" || Hyp(o.X - bx, o.Z - bz) > 9) continue;
                var p = folk.PathTo(CellAt(o.X, o.Z), B, 24);
                if (p != null && p.Count <= 24) { team.Add(o); paths.Add(p); }
            }
            if (team.Count < 3) return false;
            var G = new HideGame { B = B, Bx = bx, Bz = bz };
            double ax = 0, az = 0;
            for (int k = 0; k < team.Count; k++)
            {
                var o = team[k]; o.Path = paths[k]; o.Pi = 0; o.Next = "play"; o.St = "walk"; o.Play = B; o.Pk = PK_HIDE;
                G.Team.Add(o); G.P.Add(null); G.St.Add("gather"); G.Spot.Add(k == 0 ? null : S[k - 1]);
                if (k > 0) { ax = ax + S[k - 1].X - bx; az = az + S[k - 1].Z - bz; }
            }
            G.Face = Math.Atan2(-ax, -az); HsG = G; HsGames++;
            return true;
        }

        // hsAlive(h): in the game going on
        public bool HsAlive(Kid h) => HsG != null && HsG.Team.Contains(h) && HsG.Ph != "over";

        // hsMove(P, x, z, sp): sp nearer to x, z; how far is left
        static double HsMove(double[] P, double x, double z, double sp)
        {
            double dx = x - P[0], dz = z - P[1], d = Hyp(dx, dz);
            if (d < 1e-4) return 0;
            double s = Math.Min(d, sp); P[0] += dx / d * s; P[1] += dz / d * s;
            return d - s;
        }

        // the ring round the base behind the seeker
        static void HsRing(HideGame G, double a, out double x, out double z)
        {
            x = G.Bx + Math.Sin(G.Face + Math.PI + a) * .32; z = G.Bz + Math.Cos(G.Face + Math.PI + a) * .32;
        }

        // hsPose(h, t, dt)
        void HidePose(Kid h, double t, double dt, out double lift, out double hop)
        {
            lift = double.NaN; hop = 0;
            var G = HsG;
            if (G == null) return;
            int i = G.Team.IndexOf(h);
            if (i < 0) return;
            if (G.P[i] == null) G.P[i] = new[] { h.X, h.Z };
            var P = G.P[i]; double crouch = 0;
            if (G.Ph == "gather" || G.Ph == "end" || G.St[i] == "home")
            {
                double rx, rz;
                if (i == 0) { rx = G.Bx; rz = G.Bz; } else HsRing(G, (i - 2) * .8, out rx, out rz);
                double left = HsMove(P, rx, rz, (G.St[i] == "found" || G.St[i] == "home" ? 1.4 : 1) * dt);
                h.Rot = Math.Atan2(G.Bx - P[0], G.Bz - P[1]);
                if (i == 0) h.Rot = G.Face + Math.PI;
                if (left < .02 && G.St[i] == "found") G.St[i] = "home";
                if (G.Ph == "end" || G.St[i] == "home") hop = Math.Abs(Math.Sin(t * 9 + h.Ph)) * .08;
            }
            else if (G.Ph == "count")
            {
                if (i == 0) { HsMove(P, G.Bx, G.Bz, dt); h.Rot = G.Face; h.Tilt = .35; }
                else
                {
                    var S = G.Spot[i];
                    double left = HsMove(P, S.X, S.Z, 1.3 * dt);
                    h.Rot = left > .02 ? Math.Atan2(S.X - P[0], S.Z - P[1]) : S.Rot;
                    if (left < .02) G.St[i] = "hid"; else hop = Math.Abs(Math.Sin(t * 12 + h.Ph)) * .05;
                }
            }
            else if (G.Ph == "seek")
            {
                if (i == 0)
                {
                    var S = G.Tgt >= 0 ? G.Spot[G.Tgt] : null;
                    if (S != null)
                    {
                        if (G.Via == null || G.ViaT != G.Tgt) { G.ViaT = G.Tgt; G.Via = !HsLine(G.B, P[0], P[1], S.X, S.Z, S.C, CellAt(P[0], P[1])); }
                        double tx = G.Via == true ? G.Bx : S.X, tz = G.Via == true ? G.Bz : S.Z, dx = tx - P[0], dz = tz - P[1], d = Hyp(dx, dz);
                        if (G.Via == true && d < .05) G.Via = false;
                        if (G.Via == true || d > .26) { HsMove(P, tx, tz, .8 * dt + .001); h.Rot = Math.Atan2(dx, dz) + Math.Sin(t * 3) * .25; hop = Math.Abs(Math.Sin(t * 10)) * .03; }
                        else HsFind(G);
                    }
                }
                else if (G.St[i] == "hid") { var S = G.Spot[i]; P[0] = S.X; P[1] = S.Z; h.Rot = S.Rot; }
                else if (G.St[i] == "found")
                {
                    HsRing(G, (i - 2) * .8, out double rx, out double rz);
                    double left = HsMove(P, rx, rz, 1.4 * dt);
                    h.Rot = Math.Atan2(rx - P[0], rz - P[1]); hop = Math.Abs(Math.Sin(t * 12 + h.Ph)) * .06;
                    if (left < .02) G.St[i] = "home";
                }
            }
            if (G.St[i] == "hid" && (G.Ph == "count" || G.Ph == "seek")) { crouch = .07; h.Tilt = .55; }
            double bw = TerraMath.Wdx(G.Bx, G.Bz), bwz = TerraMath.Wdz(G.Bx, G.Bz);
            h.X = P[0] + TerraMath.Wdx(P[0], P[1]) - bw; h.Z = P[1] + TerraMath.Wdz(P[0], P[1]) - bwz;
            lift = land.StandY(P[0], P[1]) - crouch;
        }

        // the first of the team still hidden, -1 when none
        static int HsNext(HideGame G)
        {
            for (int q = 1; q < G.St.Count; q++) if (G.St[q] == "hid") return q;
            return -1;
        }

        // hsFind(G): the one sought is found; the next, or the end
        void HsFind(HideGame G)
        {
            G.St[G.Tgt] = "found"; HsFound++;
            bool near = NearCam != null && NearCam(G.B); if (near) { this.Beep(880, .12, .01, "triangle", 1100); this.Beep(1175, .18, .008, "sine", 1400, .1); }
            if (folk.ChronOnce(HIDE_CHRON) || near && Mr() < .3) Toast?.Invoke(HIDE_TOAST, 2.8f);
            G.Tgt = HsNext(G);
            if (G.Tgt < 0) { G.Ph = "end"; G.T = 0; }
        }

        bool HsLive(HideGame G, Kid h) => List.Contains(h) && h.B != null && h.Ok && h.Pk == PK_HIDE && h.Play == G.B && (h.St == "play" || h.St == "walk" && h.Next == "play");

        static void HsDrop(HideGame G, int q) { G.Team.RemoveAt(q); G.Spot.RemoveAt(q); G.P.RemoveAt(q); G.St.RemoveAt(q); }

        // hsEnd(): the children go home; the next game waits 50-90 s
        void HsEnd()
        {
            var G = HsG;
            if (G == null) return;
            G.Ph = "over";
            foreach (var h in G.Team) if (h.St == "play" && h.Pk == PK_HIDE) h.Pt = 0;
            HsG = null; HsCool = 50 + Mr() * 40;
        }

        // updateHide(dt, t): after the children are posed
        public void UpdateHide(double dt, double t)
        {
            var G = HsG;
            if (G == null) { if (HsCool > 0) HsCool -= dt; return; }
            G.T += dt;
            if (!HsLive(G, G.Team[0])) { HsEnd(); return; }
            for (int q = G.Team.Count - 1; q > 0; q--)
                if (!HsLive(G, G.Team[q])) { HsDrop(G, q); if (G.Tgt == q) G.Tgt = -1; else if (G.Tgt > q) G.Tgt--; }
            if (G.Team.Count < 2) { HsEnd(); return; }
            foreach (var h in G.Team) if (h.St == "play") h.Pt = Math.Max(h.Pt, 2);
            if (G.Ph == "gather")
            {
                int here = 0;
                foreach (var o in G.Team) if (o.St == "play") here++;
                if (here == G.Team.Count && G.T > 1.2 || G.T > 14)
                {
                    for (int q = G.Team.Count - 1; q > 0; q--)
                        if (G.Team[q].St != "play") { var o = G.Team[q]; o.Play = -1; if (!Go(o, Near(o), "home", 40)) o.Ok = false; HsDrop(G, q); }
                    if (G.Team.Count < 2 || G.Team[0].St != "play") { HsEnd(); return; }
                    G.Ph = "count"; G.T = 0; G.Cnt = 0;
                    for (int q = 1; q < G.Team.Count; q++) G.St[q] = "run";
                }
            }
            else if (G.Ph == "count")
            {
                if (G.T > G.Cnt + .6 && G.Cnt < 10) { G.Cnt++; if (NearCam != null && NearCam(G.B)) this.Beep(392 + G.Cnt * 22, .12, .006, "triangle"); }
                if (G.T > 6.5 && (HsAllHid(G) || G.T > 10))
                {
                    for (int q = 1; q < G.Team.Count; q++) G.St[q] = "hid";
                    G.Ph = "seek"; G.T = 0; G.Tgt = HsNext(G);
                    if (G.Tgt < 0) { G.Ph = "end"; G.T = 0; }
                }
            }
            else if (G.Ph == "seek")
            {
                if (G.Tgt < 0 || G.St[G.Tgt] != "hid") { G.Tgt = HsNext(G); if (G.Tgt < 0) { G.Ph = "end"; G.T = 0; } }
                if (G.T > 45) { G.Ph = "end"; G.T = 0; }
            }
            else if (G.Ph == "end" && G.T > 2.5) HsEnd();
        }

        static bool HsAllHid(HideGame G)
        {
            for (int q = 1; q < G.St.Count; q++) if (G.St[q] != "hid") return false;
            return true;
        }

        // kidPaper(h): spring or summer (v540 is summer), not late in the day nor in the rain; to a free cell of the low shore
        // 16 steps away at most; three at most
        public bool Paper(Kid h)
        {
            if (Papers == null || folk.LowShore == null || EveNow() > .6 || Rain != null && Rain(.4) || Playing(h, PK_PAPER) >= KID_CAP[PK_PAPER]) return false;
            if (!Go(h, x => folk.LowShore(x) && !land.Drowned(x) && land.Obj[x] == 0 && land.Bld[x] == 0 && land.StairCell[x] == 0, "play", 16)) return false;
            h.Play = h.Path.Count > 0 ? h.Path[h.Path.Count - 1] : CellAt(h.X, h.Z); h.Pk = PK_PAPER; h.Lc = -1;
            return true;
        }

        // kidPose 'paper': .3 toward the water, side by side by slot, facing it; every 14 s (later by 4.3 s a slot) crouched
        // for 1.4 s, then the boat goes on the water .32 ahead, pushed within .3 of straight out, and the child stands
        // swaying, hopping a little at first
        void PaperPose(Kid h, double t, int c, double cx, double cz, double u, out double lift, out double hop)
        {
            lift = double.NaN; hop = 0;
            double a = folk.ShoreRot != null ? folk.ShoreRot(c) : 0, o = (h.Slot % 3 - 1) * .24, w = u + h.Slot * 4.3, cyc = Math.Floor(w / 14), v = w % 14, e = land.Brink(cx + Math.Cos(a) * o, cz - Math.Sin(a) * o, a, .3);
            h.X = cx + Math.Sin(a) * e + Math.Cos(a) * o; h.Z = cz + Math.Cos(a) * e - Math.Sin(a) * o; h.Rot = a;
            if (v < 1.4) { lift = land.StandY(h.X, h.Z) - .05; return; }
            if (h.Lc != cyc) { h.Lc = cyc; double on = .32 + .3 - e; Papers?.Launch(h.X + Math.Sin(a) * on, h.Z + Math.Cos(a) * on, a + (Mr() - .5) * .6); }
            h.Rot = a + Math.Sin(t * 1.5 + h.Ph) * .25;
            hop = v > 1.6 && v < 2.8 ? Math.Abs(Math.Sin(t * 10 + h.Ph)) * .06 : 0;
        }

        // whether one of the booth on c's three places falls in the cell x
        bool Seat(int x, int c)
        {
            int i = x % land.W, j = x / land.W;
            foreach (int sx in SEAT_X)
            {
                folk.BanLocal(c, sx, 1, out double px, out double pz);
                if ((int)Math.Floor(px) == i && (int)Math.Floor(pz) == j) return true;
            }
            return false;
        }

        // kidPose 'puppet': .14 toward the booth from the cell's middle, side by side by slot, facing it; a high bob while the
        // show's watchers laugh, else a little one now and then
        void PuppetPose(Kid h, double t, double cx, double cz, out double lift, out double hop)
        {
            lift = double.NaN;
            int C = h.Booth;
            double bx = C % land.W + .5, bz = C / land.W + .5, dx = bx - cx, dz = bz - cz, d = Hyp(dx, dz);
            if (d == 0) d = 1;
            double ux = dx / d, uz = dz / d, lat = (h.Slot % 3 - 1) * .22;
            h.X = cx + ux * .14 - uz * lat; h.Z = cz + uz * .14 + ux * lat; h.Rot = Math.Atan2(bx - h.X, bz - h.Z);
            bool L = Puppets != null && Puppets.PupS.TryGetValue(C, out var S) && S.Laugh > 0;
            if (L && !h.Lgh && NearCam != null && NearCam(C) && Voice.Luck() < .5) this.Beep(900 + Voice.Luck() * 300, .1, .006, "triangle", 1300);
            h.Lgh = L;
            hop = L ? Math.Abs(Math.Sin(t * 12 + h.Ph)) * .07 : Math.Sin(t * 1.1 + h.Ph) > .8 ? Math.Abs(Math.Sin(t * 6 + h.Ph)) * .025 : 0;
        }

        // updateBlind145: a game no child plays or goes to any more is dropped
        public void DropBlinds()
        {
            var gone = new List<int>();
            foreach (var kv in JM)
                if (!List.Exists(o => o.Pk == PK_BLIND && o.Play == kv.Key && (o.St == "play" || o.St == "walk" && o.Next == "play"))) gone.Add(kv.Key);
            foreach (var g in gone) JM.Remove(g);
        }

        // updateBlind145: the band over «it»'s eyes, .296 up from .05 below its feet and tipped forward with its lean (the cell's
        // warp added), turned with it, as big as it
        public bool BlindBand(int c, out double x, out double y, out double z, out double tilt, out double rot, out double g)
        {
            x = y = z = tilt = rot = g = 0;
            if (!JM.TryGetValue(c, out var S)) return false;
            var h = S.It;
            if (h == null || h.St != "play" || h.Grow < .5) return false;
            int i = c % land.W, j = c / land.W;
            g = h.Grow; tilt = h.Tilt; rot = h.Rot;
            double hy = (h.Y != 0 ? h.Y : land.StandY(h.X, h.Z)) - .05 * g, r = .296 * g;
            x = h.X + TerraMath.Wdx(i + .5, j + .5) + Math.Sin(rot) * Math.Sin(tilt) * r; y = hy + r * Math.Cos(tilt);
            z = h.Z + TerraMath.Wdz(i + .5, j + .5) + Math.Cos(rot) * Math.Sin(tilt) * r;
            return true;
        }
    }
}
