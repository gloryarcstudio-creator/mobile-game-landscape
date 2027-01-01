// Step U1249: fables are told in the storytellers' court. A resident goes up on the stage, stands behind the painted screen and moves the wooden figures over it, line after line (Core/Fables); neighbours who are free and children sit
// down on the benches, listen, laugh where it is funny, clap at the end, and some of them go again. After a while the teller goes home, and later somebody else comes. When the player looks at it (Runtime/FablePanel) all of them are
// there at once, a fable can be asked for and a line cut short. Nothing is paid for it. Places and ways: Core/Fableyard.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Fablelife : Squarelife
    {
        public const double FIRST = 20, HUSH = 1.5, BOWS = 4.6, RESTS = 7; public const int KIDS = 4, EACH = 8;      // seconds: until it begins for the first time, the hush before a fable, the bows after it, the pause; children at most, the most of one figure in all the courts
        protected override string Hook => Nth == 0 ? "fables" : "fables2"; public override string Title => "Двор сказителей";
        // the show: none (the teller is not there yet), rest, hush, tell, bow
        public string Show { get; private set; } = "none"; public double ShowT { get; private set; } public int Tale { get; private set; } = -1; public int Wish = -1; public readonly Playlet Play = new Playlet(); public Actor Teller => Lead;
        public int Told { get; private set; } public event Action<int> Ended;      // Ended: a fable was told to its end
        readonly Part[] dolls = new Part[Herds.CUTS]; readonly Light glow; double claps, laughs, knock; int last = -1;
        // the one after that (the ones the player has not heard come first)
        public Func<int, int> Chooses = k => (k + 1) % Fables.ALL.Length;

        public Fablelife(LandShape land, Lands lands, Construction sites, Folk folk, Kids kids, int nth = 0) : base(land, lands, sites, folk, kids, nth, Fableyard.SEATS, Fableyard.GATES.Length, 1249)
        {
            Cool = FIRST + nth * 35; for (int k = 0; k < dolls.Length; k++) dolls[k] = NewPart(Herds.Cutname(k), EACH, true); glow = NewLight(0xffb45a, false); glow.Far = 1.9; last = nth * 4 - 1;
        }

        protected override string Kind => Fableyard.KIND; protected override double[][] Ins => Fableyard.GATES; protected override double[][] Road(int gate, int place, out double far) => Fableyard.Way(gate, place, out far); protected override bool Fronts => true; protected override int Youngest => KIDS; protected override bool Calling => Ready;
        public bool Ready => Show is "rest" or "hush" or "tell" or "bow";
        public int Listening { get { int n = 0; foreach (var a in Actors) if (!a.Host && a.St is "sit" or "hear") n++; return n; } }
        protected override void Begins() { Show = "none"; ShowT = 0; Told = 0; claps = laughs = 0; } protected override void Ends() { Show = "none"; Play.End(); Play.Dolls.Clear(); Wish = -1; glow.On = false; } protected override void Freed(Actor a) { if (a == Lead) { Play.End(); Show = "none"; } }

        // a seat that is free, the front ones first; −1: none
        protected override int Vacant(bool kid) { int best = -1; for (int k = 0; k < seats.Length; k++) if (seats[k] == null && (Watched || Open) && (best < 0 || !kid && Rand() < .35)) best = k; return best; }
        protected override void Put(Actor a)
        {
            if (a.Host) { a.U = Fableyard.TELLS[0]; a.V = Fableyard.TELLS[1]; a.St = "stand"; a.Rot = 0; Show = "rest"; ShowT = RESTS; } else { var s = Fableyard.SEAT[a.K]; a.U = s[0]; a.V = s[1]; a.Rise = 1; a.St = "hear"; a.Stays = 1 + (int)(Rand() * 3); a.Rot = Fableyard.Facing(a.K); }
        }

        protected override double Lift(double u, double v) => Fableyard.Lift(u, v);
        protected override double Seated(Actor a) => a.Rise * (a.H != null ? Fableyard.SITS + .018 : Fableyard.SITS);

        protected override void Always(double dt) { glow.On = false; Play.Reduced = Reduced; if (Nth == 0) Waiting(dt); } protected override void Goes(double dt) => Shows(dt); protected override void Acts(Actor a, double dt) { if (a.Host) Keeps(a, dt); else Hears(a, dt); }
        // ---- the show
        public void Ask(int tale) { Wish = tale; if (Show is "tell" or "bow") { Play.End(); Show = "hush"; ShowT = 0; } else if (Show == "rest") ShowT = RESTS; }
        // the line is cut short, or the next fable begins
        public void Skip() { if (Show == "tell") { Play.Step(); Steps(); } else if (Show is "bow" or "rest") { Play.End(); Show = "rest"; ShowT = RESTS; } }
        void Shows(double dt)
        {
            ShowT += dt; if (Teller == null || Teller.St != "stand") return; switch (Show)
            {
                case "none": Show = "rest"; ShowT = 0; break;
                case "rest": if (Left <= 0) break; if (ShowT >= RESTS || ShowT > 2.5 && Listening >= 3) if (Watched || Listening > 0 || ShowT > 26) { Show = "hush"; ShowT = 0; } break;
                case "hush": if (ShowT < HUSH) break; Tale = Wish >= 0 ? Wish % Fables.ALL.Length : Watched ? Chooses(last) : (last + 1) % Fables.ALL.Length; Wish = -1; last = Tale; Play.Begin(Fables.ALL[Tale]); Play.Step(); Show = "tell"; ShowT = 0; Steps(); if (!Watched) Tell("fables", "Во дворе сказителей собираются слушать сказку"); break;
                case "tell": if (Play.Left <= 0) { Play.Step(); Steps(); } break;
                case "bow": if (ShowT >= BOWS) { Play.End(); Show = "rest"; ShowT = 0; } break;
            }
        }
        void Steps() { if (Play.Over) { Show = "bow"; ShowT = 0; Told++; claps = .2; Ended?.Invoke(Tale); foreach (var a in Actors) a.Stays--; return; } knock = .01; laughs = Play.Now.Fun ? Math.Min(Fables.Lasts(Play.Now) * .62, 4.2) : -1; Beep(392, .30, .010, "triangle"); Beep(Play.Line % 2 == 0 ? 587 : 494, .42, .010, "triangle", 0, .10); }
        bool Laughs => Show == "tell" && laughs > -2.6 && laughs <= 0 && Play.Now != null && Play.Now.Fun; bool Claps => Show == "bow" && ShowT > .3 && ShowT < BOWS - .6;
        void Sounds(double dt)
        {
            if (Show == "tell" && laughs > -3) { bool was = laughs > 0; laughs -= dt; if (Play.Now != null && Play.Now.Fun && laughs <= 0 && laughs > -1.9 && Listening > 0 && (was || (int)(laughs * 5.5) != (int)((laughs + dt) * 5.5))) { double f = 430 + 330 * Rand(); Beep(f, .07, .006, "triangle", f * .86); } }
            if (Claps && Listening > 0 && (claps -= dt) <= 0) { claps = .035 + .05 * Rand() + .30 / Math.Max(2, Listening) * Rand(); double f = 1050 + Rand() * 700; Hiss(f, f * .8, .022, .018 * (.6 + .6 * Rand()), .9); }
            if (Show == "tell" && (knock -= dt) <= 0) { knock = .6; foreach (var d in Play.Dolls) if (d.Now != null && d.Now.Does == "hop" && d.Up > .9) { Beep(620 + 90 * d.Kind % 7, .030, .0045, "sine", 380); break; } }
        }

        // ---- the teller
        void Keeps(Actor a, double dt)
        {
            switch (a.St)
            {
                case "come": if (Along(a, dt, false)) { a.St = "stand"; a.T = 0; } break;
                case "stand": Go(a, Fableyard.TELLS[0], Fableyard.TELLS[1], dt, WALKS); Turned(a, .10 * Math.Sin(clock * .6), dt, 5); if (Left <= 0 && Show == "rest" && ShowT > 3 && Actors.Count == 1) { Leaves(a); Show = "none"; } break;
                case "out": if (Along(a, dt, true)) { Frees(a); return; } break;
            }
            Rise(a); if (a.H == null) a.F.RotX = a.St != "stand" ? 0 : Show == "bow" ? .26 * Math.Max(0, Math.Sin(Math.PI * Math.Min(1, ShowT % 1.9 / 1.3))) : Show == "tell" ? .05 + .025 * Math.Sin(clock * 2.3) : 0;
        }
        // ---- somebody who listens
        void Hears(Actor a, double dt)
        {
            var s = Fableyard.SEAT[a.K]; var from = a.Via[a.Via.Length - 1]; double face = Fableyard.Facing(a.K), hop = 0; switch (a.St)
            {
                case "come": if (Along(a, dt, false)) { a.St = "sit"; a.T = 0; } break;
                case "sit": case "up":
                    {
                        double q = a.St == "sit" ? a.T / 1.15 : 1 - a.T / 1.05, over = SStep(0, .80, q); a.U = from[0] + (s[0] - from[0]) * over; a.V = from[1] + (s[1] - from[1]) * over; a.Rise = SStep(.15, .85, q); if (a.St == "sit" || q > .5) Turned(a, face, dt, 8);
                        if (a.St == "sit" && q >= 1) { a.St = "hear"; a.T = 0; a.Rise = 1; a.Stays = 1 + (int)(Rand() * 3); } else if (a.St == "up" && q <= 0) { a.Rise = 0; Leaves(a); } break;
                    }
                case "hear":
                    Turned(a, face + .10 * Math.Sin(clock * .5 + a.Ph * 3), dt, 4); if (!Reduced) hop = Laughs ? Math.Abs(Math.Sin(clock * 11 + a.Ph * 2)) * .012 : Claps && a.H != null ? Math.Abs(Math.Sin(clock * 7 + a.Ph)) * .030 : 0;
                    if (!Watched && Show is "rest" && ShowT > 1 + .6 * a.K && (a.Stays <= 0 || Left <= 0) || Teller == null && a.T > 2 || Wet > .5 && !Watched) { a.St = "up"; a.T = 0; } break;
                case "out": if (Along(a, dt, true)) { Frees(a); return; } break;
            }
            Rise(a, hop); if (a.H == null) a.F.RotX = Laughs && a.St == "hear" ? -.08 : 0;
        }

        // ---- the figures
        protected override void Things(double dt)
        {
            Play.Update(dt); Sounds(dt);             foreach (var d in Play.Dolls) Over(d.Kind, d.X, Playlet.High(d), d.Lane, d.Yaw, d.Tilt, d.Size * d.Grown); double eve = EveNow; if (eve > .35 && Ready) { glow.On = true; Out(Fableyard.MIDU, Fableyard.SCREENW + .30, out double x, out double z); glow.X = x; glow.Y = y0 + Fableyard.TOP + .16; glow.Z = z; glow.Power = SStep(.35, .75, eve) * 1.25; }
        }
        void Over(int kind, double x, double high, int lane, double yaw, double tilt, double size) { Out(Fableyard.MIDU + x, Fableyard.SCREENW - .016 - Playlet.DEEP * lane - .055 * Math.Abs(Math.Sin(yaw)) * size, out double wx, out double wz); dolls[kind].Put(M4.T(wx, y0 + Fableyard.TOP - .004 + .006 * lane + high, wz), M4.RY(yaw), M4.RZ(tilt), M4.S(size, size, size)); }
        // nobody is there: three of them look over the screen, waiting
        static readonly (int kind, double x, double tilt)[] WAITS = { (Herds.CUT_FOX, -.095, .05), (Herds.CUT_OWL, .012, -.04), (Herds.CUT_CRAB, .108, .03) };
        double counts; List<Building> courts = new List<Building>(); void Waiting(double dt)
        {
            if ((counts -= dt) <= 0) { counts = 1; courts = Courts(); } double ax = cx, ay = y0, az = cz; foreach (var b in courts) { double up = At(b) ? Waits : Mate is Fablelife o1 && o1.At(b) ? o1.Waits : 1; if (up < .03) continue; var o = Evening.Origin(land, b.I, b.J); cx = o[0]; y0 = o[1]; cz = o[2]; for (int k = 0; k < WAITS.Length; k++) Over(WAITS[k].kind, WAITS[k].x, -.17 * (1 - up), k, 0, WAITS[k].tilt + (Reduced ? 0 : .02 * Math.Sin(clock * .7 + k * 2.1)), .82 * Math.Min(1, .35 + up)); } cx = ax; y0 = ay; cz = az;
        }
        double Waits => Show switch { "none" => 1, "rest" => Told > 0 ? SStep(0, .7, ShowT) : 1, "hush" => 1 - SStep(.2, .9, ShowT), _ => 0 };

        // ---- how they stand and where their hands are
        public override void Pose(Folk.Person f, ref Figure.Stance stance, ref Figure.Hands hands) { var a = Of(f); if (a == null || a.St == "way") return; Poses(a, ref stance, ref hands); }
        public override void Pose(Kids.Kid h, ref Figure.Stance stance, ref Figure.Hands hands) { var a = Of(h); if (a == null || a.St == "way") return; Poses(a, ref stance, ref hands); }
        void Poses(Actor a, ref Figure.Stance stance, ref Figure.Hands hands)
        {
            stance = Figure.Stance.Stand; hands = Figure.Hands.Down; if (a.Host) { if (a.St == "stand") hands = Show == "hush" ? Figure.Hands.Wave : Show is "tell" ? Figure.Hands.Hold : Figure.Hands.Down; return; } if (a.Rise > .45) { stance = Figure.Stance.Sit; hands = Figure.Hands.Knees; }
        }
        public override void Grasp(Folk.Person f, out Grips.At? right, out Grips.At? left) { right = left = null; var a = Of(f); if (a != null) Grasps(a, ref right, ref left); }
        public override void Grasp(Kids.Kid h, out Grips.At? right, out Grips.At? left) { right = left = null; var a = Of(h); if (a != null) Grasps(a, ref right, ref left); }
        void Grasps(Actor a, ref Grips.At? right, ref Grips.At? left)
        {
            if (a.St == "way") return; if (a.Host) { if (a.St != "stand" || Show is not ("tell" or "bow")) return; right = Held(Play.Hand(0), -1); left = Held(Play.Hand(1), 1); return; }
            if (a.St == "hear" && Claps) { double c = .012 + .040 * Math.Abs(Math.Sin(clock * 8.5 + a.Ph * 5)); right = new Grips.At(-c, .262, .118); left = new Grips.At(c, .262, .118); }
        }
        // at the stick of a figure behind the screen, else on the screen's edge
        static Grips.At Held(Playlet.Doll d, int side)
        {
            double x = d != null ? Fableyard.MIDU + d.X - Fableyard.TELLS[0] : side * .095, y = Fableyard.TOP - .030 + (d != null ? Math.Min(0, Playlet.High(d)) + .3 * Math.Max(0, Playlet.High(d)) : .012) - Fableyard.STAGE, z = Fableyard.SCREENW - .020 - (d != null ? Playlet.DEEP * d.Lane : 0) - Fableyard.TELLS[1]; double dx = x - side * Grips.ARM_X, dy = y - Grips.ARM_Y, l = Math.Sqrt(dx * dx + dy * dy + z * z), k = l > Grips.REACH * .98 ? Grips.REACH * .98 / l : 1; return new Grips.At(side * Grips.ARM_X + dx * k, Grips.ARM_Y + dy * k, z * k);
        }

        // ---- what is said
        public string Name => Tale >= 0 ? Fables.ALL[Tale].Name : "";
        public override string Says(Folk.Person f) { var a = Of(f); return a == null ? null : Words(a); }
        public override string Says(Kids.Kid h) { var a = Of(h); return a == null ? null : Words(a); }
        string Words(Actor a)
        {
            if (a.Host) return a.St is "way" or "come" ? "идёт рассказывать сказки" : a.St == "out" ? "уходит со двора сказителей" : Show == "tell" || Show == "bow" ? "рассказывает сказку «" + Name + "»" : "выбирает, какую сказку рассказать"; return a.St is "way" or "come" ? "идёт слушать сказку" : a.St is "up" or "out" ? "уходит, улыбаясь сказке" : Laughs ? "смеётся над сказкой" : Claps ? "хлопает рассказчику" : Show == "tell" ? "слушает сказку" : "ждёт следующую сказку";
        }
        // under the name of the place while the player looks at it; who: 1, those on the benches
        public string Tells(int at)
        {
            if (!On || Teller == null) return Wet >= .3 ? "В дождь сказок не рассказывают" : "Здесь тихо: соседи заняты, сказка начнётся позже"; if (at == 1) { var here = Actors.FindAll(a => !a.Host && a.St is "sit" or "hear"); if (here.Count == 0) return "На скамьях пока никого: садитесь первыми"; var s = Called(here[0]); for (int k = 1; k < here.Count && k < 3; k++) s += (k == here.Count - 1 ? " и " : ", ") + Called(here[k]); if (here.Count > 3) s += " и ещё " + (here.Count - 3); return s + (here.Count == 1 ? " " + Words(here[0]) : Laughs ? ": смеются над сказкой" : Claps ? ": хлопают рассказчику" : Show == "tell" ? ": слушают сказку" : ": ждут следующую сказку"); }
            return !Ready || Teller.St != "stand" ? Called(Teller) + " " + Words(Teller) : Show == "tell" && Play.Now != null ? Play.Now.Text : Show == "hush" ? "Тише, сказка начинается" : Show == "bow" ? "Вот и сказке конец. Зрители хлопают" : Called(Teller) + " выбирает следующую сказку";
        }
    }
}
