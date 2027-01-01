// Step U1228: the tea house is alive. By day and in the evening, while it does not rain, a resident keeps it: stands at the samovar on the counter, fills the cups and carries them on a tray to those who have
// sat down; one after another neighbours who are free come up the steps, sit on the stools, talk, drink and go again, and the cups are fetched. After some minutes the keeper goes home, and later somebody
// opens it again. Where everything stands is in Core/Teahouse. Looks only: nothing is paid or saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Tealife : ResidentScene
    {
        public const double FIRST = 12, OPEN = 200, MORE = 120, SHUT = 70, PACE = .46, FILL = 1.7, LAY = 1.05, PATIENCE = 75;      // seconds: until it opens for the first time, how long it is open, how long it is shut; how fast they walk there; filling a cup, laying one down; how long somebody waits for tea
        protected override string Hook => "tealife";
        // whoever is there: walks on the map (way), up the steps and to the place (in), sits down (sit), waits, drinks (tea), rests (last), gets up (up), goes (out); the keeper: tidy at the counter, brew, bring, serve, back, out
        public sealed class Actor
        {
            public Folk.Person F; public bool Keeps; public int Seat = -1, At, Sips; public string St = "way"; public double T, U, V, Rise, Sip = -1, Rest, Asked; public double[][] Via; public bool Back;
        }
        // a cup: 0 none, 1 on the tray and full, 2 before somebody, 3 empty on the table, 4 on the tray and empty; Age: since it was filled
        public sealed class Cup { public int St; public double Age, Move = -1; public bool Roll; }
        public readonly List<Actor> Actors = new List<Actor>(); public readonly Cup[] Cups = new Cup[Teahouse.SEATS]; public Building House { get; private set; } public Actor Keeper { get; private set; }
        // 1 on the tray: from here on the keeper has it in both hands
        public double Left { get; private set; } public int Served { get; private set; } int table = -1, task, gate; readonly List<int> tasks = new List<int>(); double next, clock, cx, cz, y0; readonly Part tray, saucer, cup, roll;
        // the steam: x, y, z and how thick it is
        public readonly double[][] Steams = new double[Teahouse.SEATS + 1][]; public int NSteam;

        public Tealife(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 1228) : base(land, lands, sites, folk, seed)
        {
            Cool = FIRST; for (int k = 0; k < Cups.Length; k++) Cups[k] = new Cup(); for (int k = 0; k < Steams.Length; k++) Steams[k] = new double[4];
            tray = NewPart("own_th_tray", 1, true); saucer = NewPart("own_th_saucer", Teahouse.SEATS, false); cup = NewPart("own_th_cup", Teahouse.SEATS, false); roll = NewPart("own_th_roll", Teahouse.SEATS, false);
        }

        public Building Stand => sites.List.Find(b => b.T == Teahouse.KIND && b.Done && !b.Ruin && !lands.Hidden(land.Idx(b.I, b.J)));
        bool Fine => Wet < .3; public bool Watched;      // the player looks at it (Runtime/TeaPanel): neighbours come sooner, and nobody goes home meanwhile
        public bool On => St == "on";
        public override bool Holds(Folk.Person f) => f != null && Of(f) != null;
        public Actor Of(Folk.Person f) { foreach (var a in Actors) if (a.F == f) return a; return null; }
        public override bool Takes(int c) => On && c == C;

        // somebody opens it: the free one who lives nearest
        // step U1246: would somebody get from the land to a tea house at this place?
        public bool Reached(int i, int j) { var b = new Building { I = i, J = j }; foreach (var g in Teahouse.GATES) if (Spot(b, g[0][0], g[0][1]) >= 0) return true; return false; }
        public bool Start()
        {
            Why = "no tea house"; var b = Stand; if (On || b == null) return false; Why = "no way"; int at = -1; Folk.Person f = null; List<int> path = null; for (int g = 0; path == null && g < Teahouse.GATES.Length; g++)      // another side when nobody gets to this one (step U1250)
            {
                int c = Spot(b, Teahouse.GATES[g][0][0], Teahouse.GATES[g][0][1]); if (c < 0) continue; at = c; gate = g; Why = "nobody free"; f = Watched ? Summon(b.I + 1, b.J + 1, 60, at) : Nearest(b.I + 1, b.J + 1, 34, false); if (f == null) continue; Why = "too far"; path = folk.PathTo(folk.CellOf(f), at, 120);
            }
            if (path == null) return false;
            Why = ""; House = b; C = at; var o = Evening.Origin(land, b.I, b.J); cx = o[0]; y0 = o[1]; cz = o[2]; X = b.I + 1; Z = b.J + 1; Gy = y0; St = "on"; Left = OPEN + Rand() * MORE; Served = 0; next = 4 + Rand() * 4; clock = 0; table = -1; tasks.Clear(); foreach (var q in Cups) { q.St = 0; q.Move = -1; }
            Keeper = new Actor { F = f, Keeps = true, Via = Teahouse.Inward(gate) }; Actors.Add(Keeper); K++; folk.Send(f, path, Hook); return true;
        }
        // a neighbour comes for tea
        public bool Invite()
        {
            if (!On || House == null) return false; int seat = -1, n = 0; for (int k = (int)(Rand() * Teahouse.SEATS), q = 0; q < Teahouse.SEATS; q++, k = (k + 1) % Teahouse.SEATS)
            {
                if (Cups[k].St != 0 || Actors.Exists(a => a.Seat == k)) continue; int beside = Actors.Exists(a => a.Seat >= 0 && Teahouse.TableOf(a.Seat) == Teahouse.TableOf(k) && a.St != "up" && a.St != "out") ? 1 : 0; if (seat < 0 || beside > n) { seat = k; n = beside; }      // rather to somebody who sits alone
            }
            if (seat < 0) return false; int free = 0; foreach (var f in folk.People) if (folk.SceneFree(f)) free++; int guests = Actors.Count - (Keeper != null ? 1 : 0); if (guests >= Math.Max(2, Math.Min(Teahouse.SEATS, (free + guests + 1) / 2))) return false;
            var who = Watched && guests < 1 ? Summon(House.I + 1, House.J + 1, 60, C) : Nearest(House.I + 1, House.J + 1, 30, false); if (who == null) return false; var path = folk.PathTo(folk.CellOf(who), C, 100); if (path == null) return false; var way = Teahouse.Way(seat, gate);
            Actors.Add(new Actor { F = who, Seat = seat, Via = way }); folk.Send(who, path, Hook); return true;
        }
        public override bool Arrive(Folk.Person f)
        {
            if (f.Next != Hook) return false; f.State = "idle"; f.Next = "idle"; var a = Of(f); if (a == null) { f.Wait = .3; return true; } f.Wait = 99; double x = f.X + TerraMath.Wdx(f.X, f.Z), z = f.Z + TerraMath.Wdz(f.X, f.Z); a.St = "in"; a.T = 0; a.At = -1; a.U = x - cx; a.V = z - cz; return true;
        }

        // ---- where they stand
        void Out(double u, double w, out double x, out double z) { x = cx + u; z = cz + w; }
        void Stands(Actor a)
        {
            Out(a.U, a.V, out double wx, out double wz); var g = FrontScene.Solve(wx, wz); double lift = Teahouse.Lift(a.U, a.V) + a.Rise * Teahouse.STOOL; var f = a.F; f.X = g[0]; f.Z = g[1]; f.Wait = 99; f.Set = false; f.DX = f.DZ = f.DY = 0; f.SitY = lift > .001 ? y0 + lift - land.StandY(g[0], g[1]) : 0;
        }
        void Turned(Actor a, double yaw, double dt, double quick = 8) => a.F.Rot += Wrap(yaw - a.F.Rot) * Math.Min(1, dt * quick);
        bool Go(Actor a, double u, double w, double dt)
        {
            double du = u - a.U, dw = w - a.V, d = Hyp(du, dw), s = PACE * dt; if (d > .02) Turned(a, Math.Atan2(du, dw), dt, 10); if (d <= s || d < 1e-6) { a.U = u; a.V = w; return true; } a.U += du / d * s; a.V += dw / d * s; return false;
        }
        // along its way from the place on the map (−1), forwards or back; true: it is at the end
        bool Along(Actor a, double dt, bool back)
        {
            int to = back ? a.At : a.At + 1; double[] goal = to >= 0 && to < a.Via.Length ? a.Via[to] : null; if (goal == null) { if (!back) return true; var g = Ground(); goal = g; } if (Go(a, goal[0], goal[1], dt)) { if (back) { if (a.At < 0) return true; a.At--; } else { a.At++; return a.At >= a.Via.Length - 1; } } return false;
        }
        // the middle of the cell before the steps, as the model sees it
        double[] Ground() { double x = C % land.W + .5, z = C / land.W + .5; return new[] { x + TerraMath.Wdx(x, z) - cx, z + TerraMath.Wdz(x, z) - cz }; }

        void Free(Actor a) { a.F.SitY = 0; a.F.RotX = 0; if (folk.People.Contains(a.F)) { if (a.F.State == "idle") a.F.Wait = .4 + Rand() * 1.4; } Actors.Remove(a); if (a == Keeper) Keeper = null; }
        void Finish() { for (int k = Actors.Count - 1; k >= 0; k--) { var a = Actors[k]; if (a.St == "way" && a.F.Next == Hook) { a.F.Next = "idle"; a.F.State = "idle"; } Free(a); } foreach (var q in Cups) q.St = 0; St = "off"; House = null; Keeper = null; C = -1; NSteam = 0; Hide(); Cool = SHUT + Rand() * 40; }

        public override void Update(double dt, double t)
        {
            Hide(); NSteam = 0; clock += dt; if (St == "off") { if ((Cool -= dt) <= 0) Cool = Fine && Start() ? 5 : 15; return; }
            if (House == null || !sites.List.Contains(House) || !House.Done) { Finish(); return; }
            for (int k = Actors.Count - 1; k >= 0; k--) { var a = Actors[k]; if (!folk.People.Contains(a.F) || (a.St == "way" ? a.F.Next != Hook || a.F.State != "walk" : a.F.State != "idle")) Lose(a); }
            if (!Fine) Left = Math.Min(Left, 0); if (Keeper == null) Left = 0; else if (Watched && Fine && Left > 0) Left = Math.Max(Left, 40); Left -= dt; if (Left > 12 && Keeper != null && Keeper.St != "way" && Keeper.St != "in" && (next -= dt) <= 0) next = Invite() ? Watched ? 4 + Rand() * 4 : 7 + Rand() * 12 : 3;
            for (int k = Actors.Count - 1; k >= 0; k--) { var a = Actors[k]; if (a.St == "way") continue; a.T += dt; if (a.Keeps) Keep(a, dt); else Visit(a, dt); if (Actors.Contains(a)) Stands(a); }
            if (Actors.Count == 0) { Finish(); return; } foreach (var q in Cups) q.Age += dt; Things();
        }
        // somebody was called away: the cup stays where it is, what was on the tray is gone
        void Lose(Actor a) { a.F.SitY = 0; a.F.RotX = 0; Actors.Remove(a); if (a == Keeper) { Keeper = null; foreach (var q in Cups) if (q.St is 1 or 4) q.St = 0; } else if (a.Seat >= 0 && Cups[a.Seat].St == 2) Cups[a.Seat].St = 3; }

        // ---- a guest
        void Visit(Actor a, double dt)
        {
            var c = Cups[a.Seat]; var s = Teahouse.SEAT[a.Seat]; var from = a.Via[a.Via.Length - 1]; double face = Teahouse.Facing(a.Seat); bool rain = Wet > .45;
            switch (a.St)
            {
                case "in": if (Along(a, dt, false)) { a.St = "sit"; a.T = 0; } break;
                case "sit": case "up":
                    {
                        double q = a.St == "sit" ? a.T / 1.1 : 1 - a.T / 1.0, over = SStep(0, .75, q); a.U = from[0] + (s[0] - from[0]) * over; a.V = from[1] + (s[1] - from[1]) * over; a.Rise = SStep(.35, 1, q); Turned(a, face, dt, a.St == "sit" ? 9 : 3);
                        if (a.St == "sit" && q >= 1) { a.St = "wait"; a.T = 0; } else if (a.St == "up" && q <= 0) { a.Rise = 0; a.St = "out"; a.At = a.Via.Length - 2; if (c.St == 2) c.St = 3; }
                        break;
                    }
                case "wait": Look(a, face, dt); if (c.St == 2 && c.Move < 0) { a.St = "tea"; a.T = 0; a.Sips = 3 + (int)(Rand() * 3); a.Rest = .8 + Rand(); a.Sip = -1; Served++; } else if (a.T > PATIENCE || rain || Keeper == null && c.St != 1) { a.St = "up"; a.T = 0; } break;
                case "tea":
                    Look(a, face, dt); if (rain) { a.St = "up"; a.T = 0; a.Sip = -1; break; }
                    if (a.Sip >= 0) { a.Sip += dt; if (a.Sip >= DRINK) { a.Sip = -1; a.Sips--; a.Rest = 2.5 + Rand() * 4.5; if (a.Sips == 1) c.Roll = false; } } else if ((a.Rest -= dt) <= 0) { if (a.Sips > 0) a.Sip = 0; else { a.St = "last"; a.T = 0; a.Rest = 2 + Rand() * 4; c.St = 3; } }
                    break;
                case "last": Look(a, face, dt); if ((a.Rest -= dt) <= 0 || rain) { a.St = "up"; a.T = 0; } break;
                case "out": if (Along(a, dt, true)) Free(a); break;
            }
        }
        public const double DRINK = 3.1;
        // how far the cup is lifted
        public static double Raised(double sip) => sip < 0 ? 0 : SStep(.45, 1.15, sip) * (1 - SStep(1.95, 2.65, sip));
        // to the one across the table while they talk, else to the cup
        void Look(Actor a, double face, double dt) { Turned(a, face + (Mate(a) == null ? .18 * Math.Sin(clock * .31 + a.F.Ph) : .05 * Math.Sin(clock * .7 + a.F.Ph)), dt, 3); }
        public Actor Mate(Actor a) { foreach (var o in Actors) if (o != a && !o.Keeps && Teahouse.TableOf(o.Seat) == Teahouse.TableOf(a.Seat) && o.St is "wait" or "tea" or "last") return o; return null; }
        // they take turns in talking, some seconds each
        bool Speaks(Actor a) => a.Sip < 0 && a.St is "wait" or "tea" or "last" && Mate(a) != null && (int)Math.Floor(clock / 3.4 + Teahouse.TableOf(a.Seat) * .37) % 2 == a.Seat % 2;

        // ---- the keeper
        void Keep(Actor a, double dt)
        {
            const double BACK = Teahouse.FILLS; switch (a.St)
            {
                case "in": if (Along(a, dt, false)) { a.St = "tidy"; a.T = 0; Tell("tealife", "В чайной у пролива закипел самовар: соседей ждут на чай"); } break;
                case "tidy":
                    Turned(a, BACK + .25 * Math.Sin(clock * .5), dt, 4); if (a.Back && a.T > .55) { a.Back = false; foreach (var c in Cups) if (c.St == 4) c.St = 0; } if (a.T < 1.2) break; table = Wanted(); if (table >= 0) { a.St = "brew"; a.T = 0; task = 0; break; }
                    if (Left <= 0 && Actors.Count == 1) { a.St = "out"; a.T = 0; a.Via = Teahouse.Inward(gate); a.At = a.Via.Length - 2; } break;
                case "brew":
                    {
                        // one cup after another under the tap, then the tray is lifted
                        Turned(a, BACK - (a.T > tasks.Count * FILL ? .30 : 0), dt, 8); for (int n = 0; n < tasks.Count; n++) { var c = Cups[tasks[n]]; if (c.St == 0 && a.T > n * FILL) { c.St = 1; c.Age = 0; c.Roll = false; c.Move = -1; Beep(700, FILL * .5, .004, "sine", 1050); } if (c.St == 1 && !c.Roll && a.T > (n + 1) * FILL) { c.Roll = true; Beep(1650, .05, .006, "sine", 1500); } }
                        if (a.T > tasks.Count * FILL + .7) { a.Via = Teahouse.Round(table); a.At = -1; a.St = "bring"; a.T = 0; } break;
                    }
                case "bring": if (Along(a, dt, false)) { a.St = "serve"; a.T = 0; task = 0; Tasks(); } break;
                case "serve":
                    Turned(a, Teahouse.Serves(table), dt, 9); if (task >= tasks.Count) { if (a.T > .35) { a.St = "back"; a.T = 0; a.At = a.Via.Length - 2; } break; }
                    {
                        var c = Cups[tasks[task]]; if (a.T < .35) break; c.Move = (a.T - .35) / LAY; if (c.Move < 1) break; c.Move = -1; c.St = c.St == 1 ? 2 : 4; Beep(1650, .05, .009, "sine", 1500); task++; a.T = .2;
                    }
                    break;
                case "back": { int to = a.At; double[] goal = to >= 0 ? a.Via[to] : Teahouse.COUNTER; if (Go(a, goal[0], goal[1], dt)) { if (to < 0) { a.St = "tidy"; a.T = 0; a.Back = true; } else a.At--; } break; }
                case "out": if (Along(a, dt, true)) Free(a); break;
            }
        }
        // the table that waits longest: with guests who have no tea, else with empty cups; tasks: the seats there
        int Wanted()
        {
            tasks.Clear(); int best = -1; double longest = -1; foreach (var g in Actors) if (g.St == "wait" && g.T > .8 && Cups[g.Seat].St == 0 && g.T > longest) { longest = g.T; best = Teahouse.TableOf(g.Seat); } if (best >= 0) { foreach (var g in Actors) if (g.Seat >= 0 && Teahouse.TableOf(g.Seat) == best && Cups[g.Seat].St == 0 && g.St is "wait" or "sit") tasks.Add(g.Seat); return best; }
            for (int k = 0; k < Teahouse.SEATS; k++) if (Cups[k].St == 3 && !Actors.Exists(g => g.Seat == k && g.St != "out")) return Teahouse.TableOf(k); return -1;
        }
        // at the table: first the empty cups go on the tray, then the full ones off it
        void Tasks() { var full = new List<int>(); for (int k = 0; k < Teahouse.SEATS; k++) if (Teahouse.TableOf(k) == table && Cups[k].St == 1) full.Add(k); tasks.Clear(); for (int k = 0; k < Teahouse.SEATS; k++) if (Teahouse.TableOf(k) == table && Cups[k].St == 3 && !Actors.Exists(g => g.Seat == k && g.St != "out")) tasks.Add(k); tasks.AddRange(full); }

        // ---- what they hold: from the feet, x to the left hand, y up, z ahead
        const double TRAYY = .212, TRAYZ = .152;
        static void Mine(Actor a, double x, double z, out double u, out double w) { double s = Math.Sin(a.F.Rot), c = Math.Cos(a.F.Rot); u = a.U + x * c + z * s; w = a.V - x * s + z * c; }
        double Foot(Actor a) => Teahouse.Lift(a.U, a.V) + a.Rise * Teahouse.STOOL;
        static double Way(double a, double b, double k) => a + (b - a) * k;
        // the tray: how far it is in the keeper's hands and not on the counter; there before the chest, while something is laid down on the left arm
        double Carried(Actor a) => a == null ? 0 : a.St is "bring" or "serve" or "back" ? 1 : a.St == "brew" ? SStep(tasks.Count * FILL + .1, tasks.Count * FILL + .6, a.T) : a.St == "tidy" && a.Back ? 1 - SStep(.05, .55, a.T) : 0;
        void Arm(Actor a, out double x, out double z) { double k = a.St != "serve" ? 0 : task == 0 ? SStep(0, .35, a.T) : task < tasks.Count ? 1 : 1 - SStep(0, .3, a.T - .2); x = .072 * k; z = TRAYZ - .030 * k; }
        void Tray(out double u, out double y, out double w, out double yaw)
        {
            var a = Keeper; double k = Carried(a); u = Teahouse.TRAYAT[0]; y = Teahouse.TRAYAT[1]; w = Teahouse.TRAYAT[2]; yaw = Teahouse.FILLS; if (k <= 0) return; Arm(a, out double x, out double z); Mine(a, x, z, out double hu, out double hw); u = Way(u, hu, k); w = Way(w, hw, k); y = Way(y, Foot(a) + TRAYY, k); yaw = Teahouse.FILLS + Wrap(a.F.Rot - Teahouse.FILLS) * k;
        }
        static int Side(int seat) => seat is 0 or 2 or 4 ? 1 : -1;
        double[] OnTray(int seat, out double yaw) { Tray(out double u, out double y, out double w, out yaw); double s = Math.Sin(yaw), c = Math.Cos(yaw), e = Side(seat) * .037; yaw += Side(seat) > 0 ? 0 : Math.PI; return new[] { u + e * c + .004 * s, y + .0005, w - e * s + .004 * c }; }
        // under the tap: the n-th of those that are filled now, from 0 to 1; more than 1: it is on the tray
        double Filling(int seat) { if (Keeper == null || Keeper.St != "brew") return 2; int n = tasks.IndexOf(seat); return n < 0 ? 2 : Keeper.T / FILL - n; }
        // where a cup is in the frame of the house
        double[] CupAt(int k, out double yaw)
        {
            var c = Cups[k]; var p = Teahouse.Place(k); yaw = Teahouse.Facing(k) + Off(k); if (c.St is not (1 or 4) && c.Move < 0) return p; var on = OnTray(k, out double own); if (c.Move < 0)
            {
                yaw = own; double f = Filling(k); if (f >= 1) return on; double q0 = SStep(.68, 1, f); return new[] { Way(Teahouse.TAP[0], on[0], q0), Way(Teahouse.TAP[1], on[1], q0) + .030 * Math.Sin(Math.PI * q0), Way(Teahouse.TAP[2], on[2], q0) };
            }
            double q = SStep(0, 1, c.Move), up = .045 * Math.Sin(Math.PI * q); if (c.St != 1) q = 1 - q; yaw = own + Wrap(yaw - own) * q; return new[] { Way(on[0], p[0], q), Way(on[1], p[1], q) + up, Way(on[2], p[2], q) };
        }

        void Things()
        {
            if (Keeper != null && Keeper.St is not ("way" or "in")) { Steam(Teahouse.URNAT[0], Teahouse.URNAT[1] + .200, Teahouse.URNAT[2], 1); Tray(out double u, out double y, out double w, out double yaw); Out(u, w, out double x, out double z); tray.Add(M4.Xyz(x, y0 + y, z, 0, yaw, 0, 1)); }
            for (int k = 0; k < Cups.Length; k++)
            {
                var c = Cups[k]; if (c.St == 0) continue; var p = CupAt(k, out double yaw); var g = c.St == 2 ? Actors.Find(a => a.Seat == k && a.St == "tea") : null; double up = g == null ? 0 : Raised(g.Sip); Out(p[0], p[2], out double x, out double z); saucer.Add(M4.Xyz(x, y0 + p[1], z, 0, yaw, 0, 1));
                if (c.Roll) { double b = yaw + 2.2; roll.Add(M4.Xyz(x + .0265 * Math.Sin(b), y0 + p[1] + .0042, z + .0265 * Math.Cos(b), 0, yaw, 0, .60)); } if (up <= 0) { cup.Add(M4.Xyz(x, y0 + p[1] + .0032, z, 0, yaw, 0, 1)); if (c.St is 1 or 2 && c.Age < 40) Steam(p[0], p[1] + .034, p[2], .5 * (1 - c.Age / 40)); continue; }
                Mouth(g, out double mu, out double my, out double mw); Out(Way(p[0], mu, up), Way(p[2], mw, up), out x, out z); cup.Add(M4.Yxz(x, y0 + Way(p[1] + .0032, my, up), z, -.62 * SStep(.95, 1.25, g.Sip) * (1 - SStep(1.85, 2.15, g.Sip)), g.F.Rot, 0));
            }
        }
        static double Off(int k) => Teahouse.Handed(k) > 0 ? .5 : Math.PI - .5;
        void Mouth(Actor g, out double u, out double y, out double w) { Mine(g, .010 * Teahouse.Handed(g.Seat), Handwork.MOUTH_Z + .010, out u, out w); y = Foot(g) + Handwork.MOUTH_Y - .012; }
        void Steam(double u, double y, double w, double much) { if (NSteam >= Steams.Length) return; Out(u, w, out double x, out double z); var s = Steams[NSteam++]; s[0] = x; s[1] = y0 + y; s[2] = z; s[3] = much; }

        // ---- for the figures (Runtime/FolkView)
        public void Pose(Folk.Person f, ref Figure.Stance stance, ref Figure.Hands hands)
        {
            var a = Of(f); if (a == null || a.St == "way") return; stance = a.Rise > .3 ? Figure.Stance.Sit : Figure.Stance.Stand; hands = Figure.Hands.Down; if (a.Keeps) return; if (a.Rise > .6) hands = Speaks(a) ? Figure.Hands.Talk : Figure.Hands.Knees;
        }
        Grips.At Hand(Actor a, double u, double y, double w) { double s = Math.Sin(a.F.Rot), c = Math.Cos(a.F.Rot), du = u - a.U, dw = w - a.V; return new Grips.At(du * c - dw * s, y - Foot(a), du * s + dw * c); }
        public void Grasp(Folk.Person f, out Grips.At? right, out Grips.At? left)
        {
            right = left = null; var a = Of(f); if (a == null || a.St == "way") return;
            if (!a.Keeps)
            {
                if (a.St != "tea" || a.Sip < .1 || a.Sip > DRINK - .1) return; var p = Teahouse.Place(a.Seat); double up = Raised(a.Sip); Mouth(a, out double mu, out double my, out double mw); int e = Teahouse.Handed(a.Seat); var at = Hand(a, p[0] + (mu - p[0]) * up, p[1] + .020 + (my - p[1]) * up, p[2] + (mw - p[2]) * up); at = new Grips.At(at.X + e * .030, at.Y, at.Z - .010); if (e > 0) left = at; else right = at; return;
            }
            double held = Carried(a); if (a.St == "brew" && a.T < tasks.Count * FILL)      // one hand has the cup, the other turns the tap
            {
                int n = (int)(a.T / FILL); var p = Cups[tasks[n]].St == 0 ? Teahouse.TAP : CupAt(tasks[n], out _); left = Hand(a, p[0] - .026, p[1] + .016, p[2] + .010); if (a.T / FILL - n < .66) right = Hand(a, Teahouse.URNAT[0] + .010, Teahouse.URNAT[1] + .088, Teahouse.URNAT[2] + .084); return;
            }
            if (held <= .02 && a.St != "brew") return; Tray(out double u, out double y, out double w, out double yaw); double s = Math.Sin(yaw), c = Math.Cos(yaw); int turn = Math.Cos(yaw - a.F.Rot) > 0 ? 1 : -1; bool lays = a.St == "serve";
            Grips.At Ear(int e, double back) => Hand(a, u + e * turn * .094 * c - back * s, y, w - e * turn * .094 * s - back * c); left = lays ? Hand(a, u + .040 * c - .055 * s, y - .004, w - .040 * s - .055 * c) : Ear(1, 0); if (!lays) right = Ear(-1, 0); else if (task < tasks.Count && Cups[tasks[task]].Move >= 0) { var p = CupAt(tasks[task], out _); right = Hand(a, p[0], p[1] + .022, p[2]); }
        }
        // the line under the name of the place, of a table (0…) or of the samovar (TABLES) while the player looks at it; −1: all of it
        public string Told(int at)
        {
            string Named(Actor a) => Folk.Name(folk.People.IndexOf(a.F)); if (!On) return Wet >= .3 ? "В дождь чайная закрыта, откроется, когда распогодится" : "Чайная закрыта: у соседей пока нет времени"; if (Keeper == null) return "Чайная закрывается, гости допивают чай"; if (Keeper.St is "way" or "in") return Named(Keeper) + ": " + Says(Keeper.F);
            if (at == Teahouse.TABLES) return Named(Keeper) + ": " + Says(Keeper.F) + (Served > 0 ? ". Подано чашек: " + Served : ""); var here = Actors.FindAll(a => !a.Keeps && a.St is not ("way" or "out") && (at < 0 || Teahouse.TableOf(a.Seat) == at)); if (at < 0) return (here.Count == 0 ? "Самовар кипит, ждём гостей" : "За столиками " + here.Count + (here.Count == 1 ? " гость" : here.Count < 5 ? " гостя" : " гостей")) + ". " + Named(Keeper) + ": " + Says(Keeper.F);
            if (here.Count == 0) return "Здесь свободно"; if (here.Count == 1) return Named(here[0]) + ": " + Says(here[0].F); return Named(here[0]) + " и " + Named(here[1]) + (here.TrueForAll(a => a.St == "tea") ? ": беседа за чаем" : ": ждут чай и беседуют");
        }
        // what the card says of them
        public string Says(Folk.Person f)
        {
            var a = Of(f); if (a == null) return null; if (a.Keeps) return a.St == "way" ? "идёт открывать чайную" : a.St == "brew" ? "наливает чай из самовара" : a.St == "bring" && tasks.Exists(k => Cups[k].St == 1) ? "несёт чай гостям" : a.St == "serve" ? "подаёт чай" : a.St == "out" ? "закрывает чайную" : "хозяйничает в чайной";
            return a.St is "way" or "in" ? "идёт в чайную" : a.St is "sit" or "wait" ? "ждёт чай в чайной" : a.St == "tea" ? "пьёт чай с баранками" : a.St == "last" ? "отдыхает после чая" : "уходит из чайной";
        }
    }
}
