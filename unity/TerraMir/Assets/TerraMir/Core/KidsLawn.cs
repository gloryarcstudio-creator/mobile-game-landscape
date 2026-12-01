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
            if (t > S.Fr && t > S.Call) { S.Call = t + 2 + Mr() * 1.5; S.Cl = O[(int)Math.Floor(Mr() * O.Count)]; S.Clt = t; S.Tgt = S.Cl; }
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
