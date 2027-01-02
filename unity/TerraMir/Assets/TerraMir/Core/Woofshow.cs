// Step U1288: a dog that has learnt tricks shows them. The children of the village come to its lawn; one after the other gives a riddle, the player finds out which trick is meant and says it to the dog. Then a hoop is put up: the dog runs toward it, and a touch in time makes it leap
// through, the third time through paper. A wrong answer is a trick all the same, and a missed hoop is only run past. The dog keeps a bow from it.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    // the rules: which riddles, what was answered
    public sealed class Woofshow
    {
        public const int LEAST = 2, ASKS = 4, HOOPS = 3, PATIENT = 2;      // LEAST: so many tricks it must know; PATIENT: after so many misses it leaps by itself
        public static readonly string[][] RIDDLES =
        {
            new[] { "Как здороваются лучшие друзья?", "Что подают вместо руки, если рук нет?", "Она мягкая и с подушечками. Дайте подержать!", "Как сказать «привет» без единого слова?" },
            new[] { "Тише воды, ниже травы. Покажете?", "Что делают после долгой прогулки?", "А пусть превратится в коврик!", "Нос поближе к земле, и никуда не спешить." },
            new[] { "Спросите, кто там. Пусть ответит!", "Хотим песню! Можно без слов.", "Как сказать «здравствуйте» по-собачьи?", "Пусть расскажет, как прошёл день." },
            new[] { "Пусть станет волчком!", "Покатайте хвост на карусели!", "Кто быстрее: нос или хвост?", "Хотим увидеть маленький вихрь." },
            new[] { "Пусть станет высоким-высоким!", "Покажите суслика у норки.", "Что делают, когда очень хочется печенья?", "А столбиком умеет?" },
            new[] { "Как колобок с горки!", "Мир вверх тормашками. Покажете?", "Кубарем по траве, и снова на лапы!", "Где были лапы, там теперь небо. Как это?" },
        };
        public static readonly string[] HINTS = { "Тут хватит одной лапы.", "Сначала сядет, потом ещё ниже.", "Это не увидишь, зато хорошо слышно.", "Нужно повернуться вокруг себя.", "Передние лапы вверх!", "Надо перевернуться через спину." };
        public static readonly string[] GLAD = { "Угадали! Вот это да!", "Точно! Именно это!", "Ура! А можно ещё раз?", "Да-да-да! Вот умница!", "Верно! Какой артист!" }, AGAIN = { "Здорово! Но загадка о другом. ", "Красиво! А отгадка другая. ", "Тоже хорошо! Подумайте ещё. " };
        public readonly int[] Tricks = new int[ASKS]; public readonly string[] Lines = new string[ASKS]; public int At, First, Slips, Hoops, Misses;      // First: so many found at the first try; Slips: wrong answers to this riddle
        public bool Asks => At < ASKS; public int Wanted => Asks ? Tricks[At] : -1;
        public static bool Able(Woofbook.Pal pal) => pal != null && pal.Learnt >= LEAST;
        public Woofshow(Woofbook.Pal pal, int seed)
        {
            var dice = new Random(seed); var known = new List<int>(); for (int k = 0; k < Woofing.TRICKS; k++) if (pal.Know[k] >= Woofbook.STARS) known.Add(k); var row = new List<int>(); while (row.Count < ASKS) { var left = new List<int>(known); while (left.Count > 0) { int q = dice.Next(left.Count); if (row.Count > 0 && left.Count > 1 && left[q] == row[row.Count - 1]) continue; row.Add(left[q]); left.RemoveAt(q); } }
            var from = new int[Woofing.TRICKS]; for (int k = 0; k < from.Length; k++) from[k] = dice.Next(RIDDLES[k].Length); for (int k = 0; k < ASKS; k++) { Tricks[k] = row[k]; Lines[k] = RIDDLES[row[k]][from[row[k]]++ % RIDDLES[row[k]].Length]; }
        }
        // the dog has shown this one: true, if it was meant
        public bool Shown(int trick) { if (!Asks) return false; if (trick != Wanted) { Slips++; return false; } if (Slips == 0) First++; Slips = 0; At++; return true; }
        // it was at the hoop: through it or past it
        public void Leapt(bool through) { if (through) { Hoops++; Misses = 0; } else Misses++; } public bool Helps => Misses >= PATIENT; public bool Done => !Asks && Hoops >= HOOPS;
    }

    public sealed partial class Wooflife
    {
        public const double HOOPAT = -.86, LEAP = .42, LONGLEAP = .46, WINDOW = .66; public const int VIEWERS = 5; static readonly double[] HIGH1 = { .385, .415, .445 };      // the hoop's place, where it leaps off before it, how long it flies, so far before that a touch counts
        static readonly double[][] BESIDE = { new[] { -.68, -.14 }, new[] { .68, -.12 }, new[] { -1.00, -.44 }, new[] { .98, -.42 }, new[] { -.82, -.84 }, new[] { .84, -.82 }, new[] { -1.14, -.92 }, new[] { 1.16, -.90 }, new[] { -1.00, .06 }, new[] { 1.02, .08 } };
        Kids kids; Part rug, flags, posts, ring, sheet, torn, pale, bright, tie; public Woofshow Circus { get; private set; } public string Show { get; private set; } = ""; double showT, popped, hoopU; bool hup, pole1, paper, noted; int shows; public Actor Who { get; private set; } public string Line { get; private set; } = ""; public Action<Actor> Greet; public Action<bool> Ended;
        readonly Dictionary<Actor, double[]> seat = new Dictionary<Actor, double[]>(); readonly HashSet<Actor> spoken = new HashSet<Actor>(); public double ShowT => showT; public bool Shows => Show != ""; public bool Answers => Show == "ask" && Ready; public bool Runs1 => Show == "hoop" && go is "ready" or "charge"; public bool Papered => paper;      // it has gone through the paper

        void Ring1(Kids all)
        {
            kids = all; rug = NewPart("own_ws_rug", 1, false); flags = NewPart("own_ws_flags", 1, true); posts = NewPart("own_ws_stand", 1, true); ring = NewPart("own_ws_ring", 1, true); sheet = NewPart("own_ws_sheet", 1, false); torn = NewPart("own_ws_torn", 1, false); pale = NewPart("own_ws_light", 1, false, 0xfff3d0, .55); bright = NewPart("own_ws_light", 1, false, 0xffc23c, .95); tie = NewTinted("own_ws_tie", 1, false); Invites(kids);
        }
        bool Level(double u, double v) { Out(u, v, out double wx, out double wz); TerraMath.Unwarp(wx, wz, out double a, out double b); int i = (int)Math.Floor(a), j = (int)Math.Floor(b); if (!land.Inb(i, j)) return false; int c = land.Idx(i, j); return land.Heights[c] == land.Heights[C] && folk.Walkable(c) && land.Bld[c] == 0 && land.Obj[c] == 0 && land.Rock[c] == 0 && land.StairCell[c] == 0 && !sites.WaterAt(c) && !lands.Hidden(c) && !land.Drowned(c) && Math.Abs(land.StandY(a, b) - y0) < .12 && !Stone(wx, wz); }      // not Free: the lawn is held by this very scene
        // so many places there are beside a lawn that runs from x, z toward sx, sz
        int Seats(double x, double z, int high, double sx, double sz) { int n = 0; foreach (var p in BESIDE) if (Clear1(x - p[0] * sz - p[1] * sx, z + p[0] * sx - p[1] * sz, high)) n++; return n; }
        // whether the rug lies flat there: a terrace bulges at its foot. mine: this scene holds the cells itself
        bool Flat1(double x, double z, int high, bool mine = false) { double y = high * LandShape.STEP; for (int k = 0; k < 8; k++) { double a = k * Math.PI / 4, px = x + .46 * Math.Cos(a), pz = z + .46 * Math.Sin(a); if (Math.Abs(land.StandY(px, pz) - y) > .07) return false; Real(px, pz, out double wx, out double wz); if (Stone(wx, wz)) return false; int i = (int)Math.Floor(px), j = (int)Math.Floor(pz); if (!land.Inb(i, j) || land.Heights[land.Idx(i, j)] != high || !mine && !Free(i, j, high)) return false; } return true; }
        void Wants1(List<double[]> to, double u, double v) { if (Level(u, v)) to.Add(new[] { u, v }); }

        // the children are called; false: nobody has time, or it knows too little yet
        public bool Begins()
        {
            if (!On || !Woofshow.Able(Play.Mine)) return false; if (Shows) Ends(); held = false; int room = 0; foreach (var p in BESIDE) if (Level(p[0], p[1])) room++; if ((room < 4 || !Flat1(X, Z, land.Heights[C], true)) && Place1(Home1(Dog), out _, out _, out _, out _, true)) Start(Dog, true);      // where nobody finds a place they go to another lawn
            Circus = new Woofshow(Play.Mine, 1288 + Dog * 97 + Play.Mine.Shows * 13 + shows++); Play.Hope = 0; Play.Asked = -1; Play.Misses = 0; Show = "gather"; showT = popped = 0; hup = paper = noted = false; Who = null; Line = ""; spoken.Clear();
            var at = new List<double[]>(); foreach (var p in BESIDE) Wants1(at, p[0], p[1]); int n = 0; if (kids != null) { var all = new List<(double d, Kids.Kid h)>(); foreach (var h in kids.List) if (kids.Idle(h)) all.Add((Hyp(h.X - X, h.Z - Z), h)); all.Sort((p, q) => p.d.CompareTo(q.d)); foreach (var (_, h) in all) { if (n >= VIEWERS - 1 || n >= at.Count) break; h.Ok = true; h.St = Kids.GUEST; h.Next = null; h.Path = null; h.Play = -1; h.Grow = 1; h.Hop = 0; Arrives(new Actor { H = h }, at[n], n); n++; } }
            for (; n < VIEWERS && n < at.Count; n++) { var f = Somebody(null); if (f == null) break; f.Path = null; f.State = "idle"; f.Next = "idle"; f.Wait = 99; f.Hw = true; Arrives(new Actor { F = f }, at[n], n); }
            if (Actors.Count == 0) { Show = ""; Circus = null; return false; } pole1 = Level(-Herds.WSPOLE, -1.28) && Level(Herds.WSPOLE, -1.28); return true;
        }
        void Arrives(Actor a, double[] p, int k) { a.K = k; a.St = "come"; a.T = -.25 * k; seat[a] = p; double far = 1; for (double q = 1.7; q > 1; q -= .1) if (Level(p[0] * q, p[1] * q + .3 * (q - 1))) { far = q; break; } a.U = p[0] * far; a.V = p[1] * far + .3 * (far - 1); Actors.Add(a); a.Rot = dir + Math.Atan2(p[0] - a.U, p[1] - a.V - .01); Stand(a); }
        // everybody goes home, the lawn is a lawn again
        public void Ends() { if (!Shows) return; foreach (var a in Actors) { if (a.H == null) a.F.RotX = 0; else a.H.Tilt = 0; Frees(a, .3, 2.2); } Actors.Clear(); seat.Clear(); spoken.Clear(); Who = null; Line = ""; Show = ""; Circus = null; hup = false; if (go is "aside" or "ready" or "charge" or "leap" or "past" or "home" or "bow") { go = "come"; goT = 0; barked = true; } }

        void Stage(string s) { Show = s; showT = 0; }
        // the next one to speak: who has not yet, children first as they stand
        void Speaks(string words, bool same = false) { if (!same || Who == null) { Actor best = null; foreach (var a in Actors) if (!spoken.Contains(a) && (best == null || a.K < best.K)) best = a; if (best == null) { spoken.Clear(); foreach (var a in Actors) if (a != Who && (best == null || a.K < best.K)) best = a; best ??= Actors.Count > 0 ? Actors[0] : null; } if (best != null) spoken.Add(best); Who = best; } Line = words; if (Who != null) Greet?.Invoke(Who); }
        void Riddle() { Stage("ask"); Speaks(Circus.Lines[Circus.At]); }
        // a trick is said: the answer to the riddle
        public bool Answer(int trick) { if (!Answers || trick < 0 || trick >= Woofing.TRICKS || Play.Mine.Know[trick] < Woofbook.STARS || !Play.Ask(trick)) return false; Stage("does"); return true; }
        // the touch that makes it leap: 1 in time, 0 too early or nothing to do
        public int Hup() { if (Show != "hoop" || go != "charge" || hup) return 0; double left = HOOPAT - LEAP - dv; if (left > WINDOW) { lift0 = lift0 > 0 ? lift0 : .001; return 0; } hup = true; Press(Sound.Feel.Firm); Beep(880, .10, .014, "triangle", 1180, 0); return 1; }
        public double Nearing => Show == "hoop" && go == "charge" ? HOOPAT - LEAP - dv : 9;      // so far it still has to run before it leaps off

        void Ring2(double dt)
        {
            if (!Shows) return; for (int k = Actors.Count - 1; k >= 0; k--) if (!Stays(Actors[k])) { if (Who == Actors[k]) Who = null; seat.Remove(Actors[k]); Actors.RemoveAt(k); } if (Actors.Count == 0) { Ends(); return; } showT += dt; popped = Show is "hoop" or "bow" or "over" ? Math.Min(1, popped + dt * 2.6) : 0;
            switch (Show)
            {
                case "gather": { bool all = true; foreach (var a in Actors) if (a.St == "come") all = false; if ((all || showT > 5) && showT > 1.2 && Ready) { double[] f = { 392, 523, 659, 784 }; for (int k = 0; k < 4; k++) Beep(f[k], .16, .013, "triangle", 0, k * .11); Riddle(); } break; }
                case "does": if (Play.St == "wait") { int did = Play.Does; Play.Hope = 0; Play.Asked = -1; bool right = Circus.Shown(did); Play.Joy = Math.Min(1, Play.Joy + .2); if (right) { joyful = 1.3; Stage("glad"); Speaks(Woofshow.GLAD[(int)(Rand() * Woofshow.GLAD.Length)], true); Scraps(18, 0, .55, .1); double[] f = { 523, 659, 784 }; for (int k = 0; k < 3; k++) Beep(f[k], .2, .013, "triangle", 0, k * .08); } else { Stage("ask"); Speaks(Woofshow.AGAIN[Circus.Slips % Woofshow.AGAIN.Length] + Woofshow.HINTS[Circus.Wanted], true); } } break;
                case "glad": Claps(dt, 1.5); if (showT > 2.3) { if (Circus.Asks) Riddle(); else { Stage("hoop"); Who = null; Line = ""; Hiss(400, 1400, .3, .02, .8); Aims(); } } break;
                case "hoop": if (noted && goT < 1) Claps(dt, 1); break;
                case "bow": Claps(dt, 2.8); if (showT < 2.0 && (int)(showT * 6) != (int)((showT - dt) * 6)) Scraps(7, -.6 + 1.2 * Rand(), .95, -.3); if (showT > 3.0) { Stage("over"); Speaks("Браво! Приходите к нам ещё!"); Next("wait"); } break;
            }
            foreach (var a in Actors) Watches(a, dt);
        }
        // it goes to the far end of the lawn and turns round
        void Aims() { hup = false; hoopU = du > .05 ? .44 : -.44; if (!Level(hoopU, HOOPAT)) hoopU = -hoopU; Next("aside"); way1 = 0; }
        double way1; double Back1 => -Math.Min(Room - .15, 2.75);
        void Claps(double dt, double until) { if (showT < until && (int)(clock1 * 9) != (int)((clock1 - dt) * 9)) Hiss(1500 + 700 * Rand(), 1100, .035, .015, 1.3); }

        // what the dog does at the hoop; the pieces of Wooflife.Acts for it
        void Leaps(double dt)
        {
            switch (go)
            {
                case "aside": { double[][] by = { new[] { hoopU * .8, -.34 }, new[] { hoopU, HOOPAT }, new[] { hoopU * .8, HOOPAT - .35 }, new[] { 0, Back1 } }; if (way1 < by.Length) { var p = by[(int)way1]; if (Runs(p[0], p[1], 1.9, dt, way1 < 3 ? .12 : .07)) way1++; } else if (Turns(0, dt, 7)) Next("ready"); if (goT > 9) { du = 0; dv = Back1; dyaw = 0; Next("ready"); } break; }
                case "ready": du = Near(du, 0, dt * 4); Turns(0, dt); if (goT < .95 && (int)(goT * 18) != (int)((goT - dt) * 18)) Hiss(260 + goT * 120, 180, .04, .016 + .010 * goT, 1.2); if (goT > 1.0) { pace = .5; noted = false; lit1 = false; Next("charge"); } break;
                case "charge":
                {
                    double left = HOOPAT - LEAP - dv; if (!lit1 && left <= WINDOW) { lit1 = true; Press(Sound.Feel.Cell); Beep(660, .06, .010, "sine", 0, 0); } du = Near(du, 0, dt * 6); dyaw = Near(dyaw, 0, dt * 8); pace = Near(pace, 1.35, dt * 5); dv += pace * dt; phase += pace * dt / .40;
                    if (left <= pace * dt) { if (hup || Circus.Helps) { dv = HOOPAT - LEAP; Next("leap"); torn1 = false; Hiss(600, 1500, .28, .020, .8); } else { Next("past"); way1 = 0; } } break;
                }
                case "leap": { double b = Math.Min(1, goT / LONGLEAP); dv = HOOPAT - LEAP + 2 * LEAP * b; du = 0; dyaw = 0; lift = (HIGH1[Math.Min(2, Circus.Hoops)] - .17 * SIZE) * 4 * b * (1 - b); if (!torn1 && b > .30) { torn1 = true; if (Circus.Hoops == Woofshow.HOOPS - 1) { paper = true; Hiss(2400, 700, .30, .060, .6); Hiss(900, 300, .18, .040, .7); Press(Sound.Feel.Firm); Scraps(44, 0, HIGH1[2], HOOPAT + .06, 1.5); } } if (b >= 1) { lift = 0; Circus.Leapt(true); noted = true; showT = 0; pace = 1.5; Hiss(300, 120, .08, .014, 1.1); double high = 440 * Math.Pow(1.19, Circus.Hoops); Beep(high, .12, .013, "triangle", 0, .02); Beep(high * 1.5, .2, .013, "triangle", 0, .12); Scraps(14, 0, .5, HOOPAT + .3); Next("home"); } break; }
                case "past": { double u1 = hoopU; double[][] by = { new[] { u1, HOOPAT }, new[] { u1 * .7, -.34 } }; if (way1 < by.Length) { var p = by[(int)way1]; if (Runs(p[0], p[1], 1.7, dt, .12)) way1++; } else { Circus.Leapt(false); Next("home"); } break; }
                case "home": if (Runs(0, 0, 1.7, dt) && Turns(0, dt)) { if (Circus.Done) { Stage("bow"); Next("bow"); Play.Mine.Shows++; joyful = 0; double[] f = { 523, 659, 784, 1047, 784, 1047 }; for (int k = 0; k < f.Length; k++) Beep(f[k], k == 5 ? .5 : .16, .014, "triangle", 0, k * .13); Ended?.Invoke(Play.Mine.Shows == 1); Kept?.Invoke(); } else if (goT > .9) { noted = false; Aims(); } } break;
                case "bow": Turns(0, dt); break;
            }
        }
        bool lit1, torn1;
        // how it holds itself there; null: as elsewhere
        Woofpose Artist(ref double q, ref double wag, ref double mouth)
        {
            switch (go) { case "aside": case "past": case "home": case "charge": wag = .7; mouth = .6; q = 24; return pace > 1.5 ? Woofpose.Gallop(phase) : Woofpose.Trot(phase, Math.Min(1, pace / .5)); case "ready": wag = 1; mouth = .3; q = 9; return goT < .9 ? Woofpose.Bow() : Woofpose.Stand(); case "leap": wag = .2; mouth = .5; q = 26; return Woofpose.Leap(); case "bow": wag = 1; mouth = .7; q = 7; return showT % 1.5 < .95 ? Woofpose.Bow() : Woofpose.Stand(); }
            return null;
        }
        void Watches(Actor a, double dt)
        {
            a.T += dt; var p = seat[a]; double hop = 0, lean = 0; if (a.St == "come") { if (a.T < 0) { Stand(a); return; } if (Go(a, p[0], p[1], dt, a.H != null ? .95 : .7)) { a.St = "here"; a.T = 0; } hop = Hop(a) * .5; }
            else
            {
                bool glad = Show is "glad" or "bow" || Show == "hoop" && noted, speaks = Who == a && Line != ""; double to = Math.Atan2(du - a.U, dv - a.V), me = Math.Atan2(.1 - a.U, 2.2 - a.V); Turned(a, speaks && showT < 4 ? me * .7 + to * .3 : to, dt, 6); if (glad && !Reduced && showT < 2.6) hop = Math.Abs(Math.Sin(clock * (a.H != null ? 8 : 6.5) + a.Ph)) * (a.H != null ? .070 : .035); else if (!speaks) lean = Math.Max(0, .12 * Math.Sin(clock * .6 + a.Ph * 2.3));
            }
            Stand(a, hop); if (Reduced) lean = 0; if (a.H == null) a.F.RotX += (lean - a.F.RotX) * Math.Min(1, dt * 6); else a.H.Tilt += (lean - a.H.Tilt) * Math.Min(1, dt * 6);
        }
        void Poses(Actor a, ref Figure.Stance stance, ref Figure.Hands hands) { stance = Figure.Stance.Stand; bool glad = Show is "glad" or "bow" || Show == "hoop" && noted && showT < 2; hands = a.St == "come" ? Figure.Hands.Down : glad ? Figure.Hands.Up : Who == a && Line != "" && showT < 4 ? Figure.Hands.Talk : a.K % 2 == 0 ? Figure.Hands.Hold : Figure.Hands.Down; }
        public void Pose(Folk.Person f, ref Figure.Stance stance, ref Figure.Hands hands) { var a = Of(f); if (a != null && Shows) Poses(a, ref stance, ref hands); } public override void Pose(Kids.Kid h, ref Figure.Stance stance, ref Figure.Hands hands) { var a = Of(h); if (a != null && Shows) Poses(a, ref stance, ref hands); }
        public string Says(Folk.Person f) => Of(f) == null ? "" : "смотрит собачий цирк"; public override string Says(Kids.Kid h) => Of(h) == null ? null : "смотрит собачий цирк";

        // bits of paper
        void Scraps(int many, double u, double y, double v, double quick = 1) { if (Clod == null || Reduced) return; int[] hues = { 0xf3b93f, 0xfff0d8, 0xe9a7c3, 0xf08a6a }; for (int k = 0; k < many; k++) { Out(u - .18 + .36 * Rand(), v + .1 * Rand(), out double x, out double z); double a = Rand() * 6.28, f = (.2 + .7 * Rand()) * quick; Clod(x, y0 + y + .14 * Rand(), z, Math.Cos(a) * f, .7 + 1.2 * Rand(), Math.Sin(a) * f, 1.0 + .6 * Rand(), (.020 + .016 * Rand()) / Clods.SIZE, hues[k % hues.Length]); } }

        // what stands there
        readonly double[] lawn1 = new double[16]; static readonly double[] TIEAT = { 0, .1930, .1420 }; static readonly double[][] DYES = Dyed(); static double[][] Dyed() { var all = new double[Herds.WSDYES.Length][]; for (int k = 0; k < all.Length; k++) all[k] = Evening.Lin(Herds.WSDYES[k]); return all; }
        public static double[] Dye(int dog) => DYES[Math.Max(0, Math.Min(DYES.Length - 1, dog))];
        void Ring3()
        {
            if (Play != null && Play.Mine.Shows > 0) tie.In(DYES[Dog]).Put(home, bones.At[2], M4.T(TIEAT[0], TIEAT[1], TIEAT[2]), M4.RX(-.10)); if (!Shows) return; M4.Into(lawn1, M4.T(cx, y0, cz), M4.RY(dir)); double come = Math.Min(1, (Show == "gather" ? showT : 9) * 2.4); come = come * come * (3 - 2 * come); rug.Put(lawn1, M4.T(0, .004, .03), M4.S(come, 1, come)); if (pole1) flags.Put(lawn1, M4.T(0, -1.1 * (1 - come), -1.28));
            if (popped <= 0) return; double b = popped, up = b * b * (3 - 2 * b), high = HIGH1[Math.Min(2, Circus.Hoops)]; if (b < 1) up *= 1 + .12 * Math.Sin(b * Math.PI); at1 += (high - at1) * .12; if (popped < .2) at1 = high; posts.Put(lawn1, M4.T(0, 0, HOOPAT), M4.S(up, up, up)); double swing = Reduced ? 0 : .05 * Math.Sin(clock1 * 7) * Math.Max(0, 1 - goT) * (go == "home" ? 1 : 0); double[] on = M4.Mul(lawn1, M4.T(0, at1 * up, HOOPAT), M4.Mul(M4.RX(swing), M4.S(up, up, up))); ring.Put(on, M4.S(1, 1, 1));
            if (Circus.Hoops >= Woofshow.HOOPS - 1) { if (paper) torn.Put(on, M4.S(1, 1, 1)); else sheet.Put(on, M4.S(1, 1, 1)); } double left = Nearing; if (left > 3 || left < 0 || hup) { if (hup && go == "charge") bright.Put(on, M4.T(0, 0, .02), M4.S(1, 1, 2.2)); return; } double k = 1 + .85 * left; (left <= WINDOW ? bright : pale).Put(on, M4.T(0, 0, .02), M4.S(k, k, 1.6)); }
        double at1 = .385;

        // what stands on the card
        string ShowSays(string name) => Show switch { "gather" => "Сбегаются зрители…", "ask" => Circus.Slips > 0 ? "Какой трюк загадан? Вот подсказка" : "Какой трюк загадан? Скажите его", "does" => Play.T < .7 ? "Слушает…" : name + " показывает «" + Woofing.NAMES[Math.Max(0, Math.Min(Woofing.TRICKS - 1, Play.Does))] + "»", "glad" => "Угадали!", "hoop" => go switch { "aside" => "А теперь прыжок через обруч!", "ready" => "Приготовились…", "charge" => hup ? "Оп!" : Nearing <= WINDOW ? "Ап!" : "Ждите, пока огонёк сойдётся на обруче", "leap" => "Летит!", "past" => "Мимо! Сейчас ещё раз", _ => Circus.Hoops >= Woofshow.HOOPS ? "Сквозь бумагу!" : noted ? "Есть! Прыжков: " + Circus.Hoops + " из " + Woofshow.HOOPS : "Сейчас ещё раз" }, "bow" => name + " кланяется", _ => "С первого раза отгадано: " + Circus.First + " из " + Woofshow.ASKS };
        public override void Middle(out double x, out double y, out double z, out double turn) { Out(0, -.26, out x, out z); y = y0 + .13; turn = dir; }
    }
}
