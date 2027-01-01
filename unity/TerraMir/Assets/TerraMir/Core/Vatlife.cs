// Step U1252: the weavers' fair at work (places and ways: Core/Vatyard, models: Core/Vatware, the scarves: Core/Knotdye). Two dyers stand between the vats: each ties a white cloth into a bundle, dips it with a long pole into one vat
// and another, opens it and lays it on the counter; two neighbours sell cloth from the counters, others come to look, children watch the vats. When the player comes (Runtime/VatPanel) the dyers lay their poles aside: the player
// chooses how the cloth is folded, carries the bundle to the vats with the finger, opens it and hangs the scarf on the rail, where the last six stay (Core/Knotdye.Dyebook). Nothing is paid for it.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Vatlife : Squarelife
    {
        public const double FIRST = 31, SOAKS = 2.5, TURNS = .55, FLIES = .60, OPENS = 1.25, HANGS = 1.15, TIES = 1.5, SHOWS = 4.6, LAYS = 1.5, AHEAD = .62, HIGHEST = .345;      // seconds: until it begins for the first time; the dye creeps up to the top, a bundle is turned over, flies back to the stool, opens, goes to the rail; a dyer ties, shows, lays down a scarf; how deep a dip by a touch goes; how high the lower end of a carried bundle is
        // one bundle or scarf. St of a dyer's: stir, tie, over, dip, lift, open, lay, rest (the pole stands in the vat); of the player's: fold (on the stool), held, auto (goes to a vat by itself), soak, back, open, show, hang, rail
        public sealed class Job
        {
            public Knotdye Cloth = new Knotdye(); public string St = "stir"; public double T, X, Y, Z, Turn, Size = 1; public int Vat, Plan, Edition; public bool Bundled, Open; internal double fx, fy, fz, wait, px, py, pz, arm = 1; internal int next = -1; internal bool met;
            public double Turned => Cloth.Dips.Count % 2 == 0 ? 0 : Math.PI;      // after every dip its other end is below
        }
        public readonly Job[] Jobs = { new Job { Vat = 0 }, new Job { Vat = 2 } }; public readonly Job Own = new Job { St = "none" }; public Dyebook Book = new Dyebook(); public static readonly double[] OFFER = { 0, .345, .760 }; public const double FLIGHT = .85, THANKS = 3.2;
        public bool Mine { get; private set; } public event Action<Knotdye, bool> Hung; public event Action<int> Dipped; public event Action<Actor, Knotdye, bool> Gave; public Actor Glad { get; private set; } double glad; public int Scarves { get; private set; }      // a scarf of the player's hangs now (true: none like it before); a bundle has gone into a vat; so many the dyers have made
        readonly Part rail, step, stool, pole, hook, lamp, flame; readonly Part[] strings = new Part[Knotdye.FOLDS], drops = new Part[Knotdye.VATS]; readonly Light glow; double cheers, claps; List<Building> courts = new List<Building>(); double counts;
        sealed class Drop { public double X, Y, Z, V, T; public int Vat; } readonly List<Drop> rain = new List<Drop>();

        public Vatlife(LandShape land, Lands lands, Construction sites, Folk folk, Kids kids, int nth = 0) : base(land, lands, sites, folk, kids, nth, Vatyard.SEATS, Vatyard.GATES.Length, 1269)
        {
            Cool = FIRST + nth * 47; rail = NewPart("own_vt_rail", 16, true); step = NewPart("own_vt_step", 16, true); stool = NewPart("own_vt_stool", 8, true); pole = NewPart("own_vt_pole", 2, true); for (int k = 0; k < strings.Length; k++) strings[k] = NewPart("own_vt_tie" + k, 3, false); for (int k = 0; k < drops.Length; k++) drops[k] = NewPart("own_vt_drop" + k, 24, false); hook = NewPart("own_ob_hook", 16, true); lamp = NewPart("own_stl_lamp", 16, true); flame = NewPart("rs_wm_core", 16, false, 0xffd27a); glow = NewLight(0xffb45a, false);
        }
        protected override string Hook => Nth == 0 ? "vats" : "vats2"; public override string Title => "Ярмарка ткачей"; protected override string Kind => Vatyard.KIND; protected override double[][] Ins => Vatyard.GATES; protected override double[][] Road(int gate, int place, out double far) => Vatyard.Way(gate, place, out far); protected override int Youngest => Vatyard.KIDS;
        protected override bool Fronts => true; protected override double Lift(double u, double v) => Vatyard.Lift(u, v); protected override double Opens => 210; protected override int Wanted(int free) => Math.Max(3, Math.Min(Vatyard.ADULTS, free / 2)); protected override double Seated(Actor a) => a.K is Vatyard.SELLER or Vatyard.SELLER + 1 ? a.Rise * Vatyard.STEP : 0;
        static readonly int[] GROWN = { 1, 0, 2, 3, 4 }, SMALL = { 5, 6, 7, 8 }; protected override int Vacant(bool kid) { foreach (int k in kid ? SMALL : GROWN) if (seats[k] == null) return k; return -1; }
        static double[] Place(Actor a) => a.Host ? Vatyard.LEAD : Vatyard.SEAT[a.K]; static double Face(Actor a) => a.Host ? 0 : Vatyard.Facing(a.K);
        protected override void Put(Actor a) { var p = Place(a); a.U = p[0]; a.V = p[1]; a.Rot = Face(a); a.Rise = 1; a.St = "stand"; a.Stays = 1 + (int)(Rand() * 3); }
        protected override void Begins() { Clean(); } protected override void Ends() { Clean(); glow.On = false; }
        void Clean() { for (int k = 0; k < 2; k++) { var j = Jobs[k]; j.St = "rest"; j.T = 0; j.Vat = k * 2; j.arm = 0; j.Bundled = j.Open = false; j.Cloth = new Knotdye(); } Mine = false; Own.St = "none"; Own.Bundled = Own.Open = false; rain.Clear(); cheers = glad = 0; Glad = null; }
        protected override void Freed(Actor a) { if (a == Glad) Glad = null; if (a.Host || a.K == Vatyard.DYER) { var j = Jobs[a.Host ? 0 : 1]; j.St = "rest"; j.T = 0; j.Bundled = j.Open = false; } }
        Actor Dyer(int k) => k == 0 ? Lead != null && Lead.St == "stand" ? Lead : null : seats[Vatyard.DYER] is Actor a && a.St == "stand" ? a : null; public bool Hosted => Dyer(0) != null;

        // ---- the player
        // the player dyes a scarf from now on. now: nobody has seen yet how it stood
        public void Play(bool now = false) { if (!On) return; if (Mine && Own.St is not ("rail" or "none" or "given")) return; Mine = true; Glad = null; Fresh(now); if (now) foreach (var j in Jobs) { j.St = "rest"; j.T = 0; j.arm = 0; j.Bundled = j.Open = false; } }
        void Fresh(bool now) { int was = Own.Cloth.Fold; Own.Cloth = new Knotdye { Fold = Book.Made == 0 && Own.St == "none" ? 0 : (was + 1) % Knotdye.FOLDS }; Own.Edition++; Own.St = "fold"; Own.T = now ? 1 : 0; Own.Turn = 0; Own.Size = 1; Own.Bundled = true; Own.Open = false; Rests(Own); }
        static void Rests(Job j) { j.X = Vatyard.STOOL[0]; j.Y = Vatyard.STOOL[1]; j.Z = Vatyard.STOOL[2]; }
        // a scarf that was opened already is kept
        public void Quit() { if (Mine && Own.St is "open" or "show" or "gift") { Own.St = "show"; Hang(true); } if (Mine && Own.St == "give") Given1(); Mine = false; Own.St = "none"; Own.Bundled = Own.Open = false; }
        public bool Folds => Mine && Own.Cloth.Dips.Count == 0 && Own.St is "fold" or "held"; public bool Carried => Mine && Own.St is "held" or "soak" && Own.met; public bool Takes1 => Mine && Own.St is "fold" or "back" or "auto";
        public bool Full => Own.Cloth.Dips.Count >= Knotdye.DIPS && Own.St != "soak"; public bool Ready => Mine && Own.Cloth.Set != 0 && Own.St is "fold" or "held" or "back"; public bool Shown => Mine && Own.St is "open" or "show"; public bool Hangs => Mine && Own.St is "hang" or "rail";
        public void Fold(int k) { if (!Folds || k == Own.Cloth.Fold) return; Own.Cloth.Fold = Math.Max(0, Math.Min(Knotdye.FOLDS - 1, k)); Own.Edition++; Own.T = 0; Beep(620, .05, .010, "triangle", 760); }
        // the finger holds it: over a vat it goes down into the dye by itself
        public void Hold(double x, double z)
        {
            if (!Mine || Own.St is not ("fold" or "back" or "auto" or "held" or "soak")) return; Own.met = true; x = Math.Max(-.70, Math.Min(.70, x)); z = Math.Max(.22, Math.Min(.80, z)); Own.fx = x; Own.fz = z; if (Own.St is "fold" or "back" or "auto") { Own.St = "held"; Own.T = 0; Own.next = -1; Beep(740, .05, .012, "sine", 900); } if (Own.St == "soak") { if (Vatyard.Over(x, z, .150) != Own.Vat) Leaves1(); return; }
            int v = Vatyard.Over(x, z); if (v >= 0 && !Full && Own.T > .12) Enters(v);
        }
        public void Drop1() { Own.met = false; if (!Mine) return; if (Own.St == "soak") Leaves1(); if (Own.St == "held") Back(); }
        // a touch on a vat: it goes there, takes the dye and comes back
        public bool Dips(int vat) { if (!Mine || Full || Own.St is not ("fold" or "back")) return false; Own.St = "auto"; Own.T = 0; Own.next = vat; Own.px = Own.X; Own.py = Own.Y; Own.pz = Own.Z; return true; }
        void Enters(int v) { Own.St = "soak"; Own.T = 0; Own.Vat = v; Own.Cloth.Dips.Add(new Knotdye.Dip(v, 0)); Own.Edition++; Dipped?.Invoke(v); Hiss(700, 260, .30, .012, .7); Beep(210 + 40 * v, .16, .012, "sine", 150); }
        void Leaves1() { var d = Own.Cloth.Dips; if (d[d.Count - 1].Deep <= Knotdye.FAINT) d.RemoveAt(d.Count - 1); else for (int k = 0; k < 5; k++) Drips(Own, Own.Vat, -.10 * k); Own.Edition++; Own.St = "held"; Own.T = 0; Hiss(420, 900, .25, .009, .8); if (!Own.met) Back(); }
        void Back() { Own.St = "back"; Own.T = 0; Own.px = Own.X; Own.py = Own.Y; Own.pz = Own.Z; }
        public bool Unfold() { if (!Ready) return false; Own.St = "open"; Own.T = 0; Own.met = false; Own.px = Own.X; Own.py = Own.Y; Own.pz = Own.Z; Own.Bundled = false; Own.Open = true; Own.Edition++; cheers = 2.6; Hiss(300, 1400, .45, .012, .7); Beep(523, .16, .014, "triangle"); Beep(659, .16, .014, "triangle", 0, .12); Beep(784, .34, .014, "triangle", 0, .24); return true; }
        public bool Hang(bool now = false) { if (!Shown) return false; bool first = Book.Keep(Own.Cloth); Own.St = now ? "rail" : "hang"; Own.T = 0; Own.px = Own.X; Own.py = Own.Y; Own.pz = Own.Z; if (now) Own.Open = false; Hung?.Invoke(Own.Cloth, first); return true; }
        // step U1253: or it is a present: it waits over the stool until one of those who are here is chosen, flies to them and is tied round their shoulders
        public bool Offers => Mine && Own.St == "gift"; public bool Gives => Mine && Own.St is "gift" or "give" or "given";
        public bool Offer() { if (!Mine || Own.St != "show") return false; Own.St = "gift"; Own.T = 0; From1(); Beep(660, .10, .012, "triangle", 880); return true; }
        public bool Keeps() { if (!Offers) return false; Own.St = "show"; Own.T = 0; return true; }
        public bool Takes2(Actor a) => a != null && a.St == "stand" && Actors.Contains(a); public bool Give(Actor a) { if (!Offers || !Takes2(a)) return false; Glad = a; Own.St = "give"; Own.T = 0; From1(); Hiss(300, 1200, .5, .010, .7); return true; }
        void From1() { Own.px = Own.X; Own.py = Own.Y; Own.pz = Own.Z; }
        void Given1() { var a = Glad; if (a == null) { Own.St = "show"; Hang(true); return; } bool first = Book.Give(Own.Cloth); Own.St = "given"; Own.T = 0; Own.Open = false; glad = THANKS; cheers = 2.2; Beep(659, .14, .013, "triangle"); Beep(784, .14, .013, "triangle", 0, .10); Beep(1047, .34, .013, "triangle", 0, .20); Gave?.Invoke(a, Own.Cloth, first); }
        // where the shoulders of somebody are
        public double[] Neck(Actor a) => new[] { a.U, Vatyard.DECK + (a.K is Vatyard.SELLER or Vatyard.SELLER + 1 ? a.Rise * Vatyard.STEP : 0) + .270 * (a.H != null ? CHILD : 1), a.V };
        // the place on the rail that waits for the scarf on its way there
        public int Waits => Mine && Own.St == "hang" ? Book.Newest : -1;

        void Drips(Job j, int vat, double later) { if (rain.Count < 24) rain.Add(new Drop { X = j.X + .018 * (Rand() * 2 - 1), Y = j.Y, Z = j.Z + .012 * (Rand() * 2 - 1), T = later, Vat = vat }); }
        static double Ease(double t) { t = Math.Max(0, Math.Min(1, t)); return t * t * (3 - 2 * t); }
        void Soaks(Job j, double dt, double most) { var d = j.Cloth.Dips; var q = d[d.Count - 1]; double deep = Math.Min(most, q.Deep + dt / SOAKS * Knotdye.FULL); if ((int)(deep * 14) != (int)(q.Deep * 14) || deep >= most && q.Deep < most) j.Edition++; d[d.Count - 1] = new Knotdye.Dip(q.Vat, deep); }
        double Sunk(Job j) => Vatyard.WET - Math.Min(.048, Knotdye.High(j.Cloth.Fold) * .48);
        // what the player's bundle does
        void Owns(double dt)
        {
            var j = Own; if (j.St == "none") return; j.T += dt; double turn = j.Turned; if (j.St == "soak") turn = j.Turn > Math.PI / 2 ? Math.PI : 0; j.Turn += Math.Max(-Math.PI * dt / TURNS, Math.Min(Math.PI * dt / TURNS, turn - j.Turn)); double k = 1 - Math.Exp(-14 * dt); switch (j.St)
            {
                case "fold": Rests(j); break;
                case "held": { double free = k * Math.Max(.1, Math.Min(1, (j.Y - .26) / .05)); j.X += (j.fx - j.X) * free; j.Y += (HIGHEST - j.Y) * k; j.Z += (j.fz - j.Z) * free; break; }      // (out of a vat: first over its rim)
                case "soak":
                    {
                        var v = Vatyard.VATS[j.Vat]; double swirl = Reduced ? 0 : .014; j.X += (v[0] + swirl * Math.Sin(j.T * 4.2) - j.X) * k; j.Z += (v[1] + swirl * Math.Cos(j.T * 4.2) - j.Z) * k; j.Y += (Sunk(j) - j.Y) * (1 - Math.Exp(-8 * dt)); if (j.T < .22) break; Soaks(j, dt, j.met ? Knotdye.FULL : AHEAD); if (!j.met && j.Cloth.Dips[j.Cloth.Dips.Count - 1].Deep >= AHEAD) Leaves1(); break;
                    }
                case "auto": { var v = Vatyard.VATS[j.next]; double t = Ease(j.T / .55); j.X = j.px + (v[0] - j.px) * t; j.Z = j.pz + (v[1] - j.pz) * t; j.Y = j.py + (HIGHEST - j.py) * t + .05 * Math.Sin(Math.PI * t); if (j.T >= .55) Enters(j.next); break; }
                case "back": { double t = Ease(j.T / FLIES); j.X = j.px + (Vatyard.STOOL[0] - j.px) * t; j.Z = j.pz + (Vatyard.STOOL[2] - j.pz) * t; j.Y = Math.Max(j.py + (Vatyard.STOOL[1] - j.py) * t, Math.Min(HIGHEST, j.py + j.T * .6) * (1 - t)) + .04 * Math.Sin(Math.PI * t); if (j.T >= FLIES && Math.Abs(j.Turn - turn) < .01) { j.St = "fold"; j.T = 1; } break; }
                case "open": case "show": { var s = Vatyard.SHOWN; double t = Ease(j.T / (OPENS * .8)); if (j.St == "show") t = 1; j.X = j.px + (s[0] - j.px) * t; j.Y = j.py + (s[1] - j.py) * t; j.Z = j.pz + (s[2] - j.pz) * t; if (j.St == "open" && j.T >= OPENS) { j.St = "show"; j.T = 0; } break; }
                case "gift": { double t = Ease(j.T / .5); j.X = j.px + (OFFER[0] - j.px) * t; j.Y = j.py + (OFFER[1] - j.py) * t; j.Z = j.pz + (OFFER[2] - j.pz) * t; break; }
                case "give": { if (Glad == null || !Takes2(Glad)) { Glad = null; j.St = "gift"; j.T = 0; From1(); break; } var to = Neck(Glad); double t = Ease(j.T / FLIGHT); j.X = j.px + (to[0] - j.px) * t; j.Y = j.py + (to[1] - j.py) * t + .16 * Math.Sin(Math.PI * t); j.Z = j.pz + (to[2] + .05 - j.pz) * t; if (j.T >= FLIGHT) Given1(); break; }
                case "hang": { double t = Ease(j.T / HANGS), x = Vatyard.PLACES[Math.Max(0, Book.Newest)]; j.X = j.px + (x - j.px) * t; j.Y = j.py + (Vatyard.RAIL - Vatyard.HALF - j.py) * t + .14 * Math.Sin(Math.PI * t); j.Z = j.pz + (Vatyard.BACK - j.pz) * t; if (j.T >= HANGS) { j.St = "rail"; j.T = 0; j.Open = false; Beep(880, .10, .012, "triangle"); } break; }
            }
        }

        // ---- the two dyers
        protected override void Goes(double dt)
        {
            Owns(dt); if (glad > 0) glad -= dt; if (cheers > 0) { cheers -= dt; if ((claps -= dt) <= 0) { claps = .05 + .09 * Rand(); double f = 1050 + Rand() * 700; Hiss(f, f * .8, .022, .012, .9); } } for (int k = 0; k < 2; k++) Works(k, dt); for (int k = rain.Count - 1; k >= 0; k--) { var d = rain[k]; d.T += dt; if (d.T < 0) continue; d.V += 2.6 * dt; d.Y -= d.V * dt; int over = Vatyard.Over(d.X, d.Z); if (d.Y < (over >= 0 ? Vatyard.WET : Vatyard.DECK)) { rain.RemoveAt(k); if (Watched && over >= 0) Beep(900 + 300 * Rand(), .03, .004, "sine", 1500); } }
            bool together = Hosted || Mine; if (Left <= 0 && !Watched && Jobs[0].St == "rest" && Jobs[1].St == "rest" || !together) { }
        }
        // where a dyer's hands lie on the pole, and where its lower end goes: over the vat or in it
        static double[] Grip(Actor a) { double yaw = a.Rot, x = 0, z = .135; return new[] { a.U + x * Math.Cos(yaw) + z * Math.Sin(yaw), Vatyard.DECK + .262, a.V - x * Math.Sin(yaw) + z * Math.Cos(yaw) }; }
        void Works(int k, double dt)
        {
            var j = Jobs[k]; var a = Dyer(k); j.T += dt; bool quiet = Mine || a == null || Left <= 0 && j.St is "rest" or "stir"; if (quiet && j.St is "stir" or "tie" or "over") { j.St = "rest"; j.T = 0; j.Bundled = false; } j.arm += Math.Max(-dt * 2.2, Math.Min(dt * 2.2, (j.St is "rest" or "open" or "lay" ? 0 : 1) - j.arm)); if (a == null) { j.Bundled = j.Open = false; return; } var v = Vatyard.VATS[j.Vat]; double px = v[0], py = Vatyard.WET - .030, pz = v[1], high = Knotdye.High(j.Cloth.Fold), up = HIGHEST + high + .020, down = Vatyard.WET - Math.Min(.048, high * .48) + high + .020; switch (j.St)
            {
                case "rest": if (!quiet && j.T > 1.2) { j.St = "stir"; j.T = 0; j.wait = 4 + 4 * Rand(); } break;
                case "stir": px += .060 * Math.Cos(clock * 1.9 + k); pz += .060 * Math.Sin(clock * 1.9 + k); if (j.T > j.wait && !quiet) { j.St = "tie"; j.T = 0; j.Cloth = new Knotdye { Fold = (int)(Rand() * Knotdye.FOLDS) % Knotdye.FOLDS }; j.Plan = 1 + (int)(Rand() * 2.4); j.Edition++; } break;
                case "tie": py = up; px = a.U + (v[0] - a.U) * .45; pz = a.V + .17; j.Bundled = j.T > .45; j.Size = Ease((j.T - .45) / .4); if (j.T > TIES) { j.St = "over"; j.T = 0; } break;
                case "over": py = up; if (j.T > .9) { j.St = "dip"; j.T = 0; j.Cloth.Dips.Add(new Knotdye.Dip(j.Vat, 0)); j.Edition++; if (Watched) Hiss(700, 260, .30, .010, .7); } break;
                case "dip": { py = down; px += .016 * Math.Cos(j.T * 3.4); pz += .016 * Math.Sin(j.T * 3.4); if (j.T < .35) break; double most = .42 + .5 * ((k * 31 + j.Edition / 16 * 17 + j.Cloth.Fold * 7) % 10) / 10.0; var d = j.Cloth.Dips; if (d[d.Count - 1].Deep < most) Soaks(j, dt, most); else if (j.T > 1.2) { j.St = "lift"; j.T = 0; for (int n = 0; n < 4; n++) Drips(j, j.Vat, -.12 * n); } break; }
                case "lift": py = up; if (j.T < 1.0) break; if (j.Cloth.Dips.Count < j.Plan) { j.Vat = k == 0 ? 1 - j.Vat : 3 - j.Vat; j.St = "over"; j.T = 0; } else { j.St = "open"; j.T = 0; j.Bundled = false; j.Open = true; j.fx = j.X; j.fy = j.Y; j.fz = j.Z; j.Edition++; Scarves++; if (!Mine) cheers = Math.Max(cheers, 1.6); } break;
                case "open": if (j.T > SHOWS) { j.St = "lay"; j.T = 0; } break;
                case "lay": if (j.T > LAYS) { j.Open = false; j.St = "rest"; j.T = 0; j.Vat = k == 0 ? 0 : 2; if (!Mine) { a.Stays--; foreach (var q in Actors) if (q.K >= Vatyard.BUYER) q.Stays--; } } break;
            }
            // the pole's end follows, the bundle hangs from it
            double w = 1 - Math.Exp(-7 * dt); if (j.px == 0 && j.pz == 0) { j.px = px; j.py = py; j.pz = pz; } j.px += (px - j.px) * w; j.py += (py - j.py) * w; j.pz += (pz - j.pz) * w; if (j.Bundled) { double turn = j.St == "dip" ? j.Turn > Math.PI / 2 ? Math.PI : 0 : j.Turned; if (j.St == "tie") j.Turn = 0; j.Turn += Math.Max(-Math.PI * dt / TURNS, Math.Min(Math.PI * dt / TURNS, turn - j.Turn)); j.X = j.px; j.Y = j.py - .020 - high; j.Z = j.pz; }
            if (j.Open)
            {
                double yaw = a.Rot, c = Math.Cos(yaw), s = Math.Sin(yaw), t = j.St == "open" ? Ease(j.T / .9) : 1, l = j.St == "lay" ? Ease((j.T - .35) / .8) : 0, y = Vatyard.DECK + .345 - Vatyard.HALF + (Vatyard.TOP + .03 - Vatyard.DECK - .345 + Vatyard.HALF) * l, z = .150 + .010 * l; double gx = a.U + z * s, gz = a.V + z * c; j.X = j.fx + (gx - j.fx) * t; j.Y = j.fy + (y - j.fy) * t; j.Z = j.fz + (gz - j.fz) * t; j.Size = (.35 + .65 * t) * (1 - .78 * l); if (j.St == "lay" && j.T > LAYS - .25) j.Size *= Math.Max(.05, (LAYS - j.T) / .25);
            }
        }
        public double Yaw(int k) => Dyer(k) is Actor a ? a.Rot - dir : 0;

        // ---- each of them
        protected override void Acts(Actor a, double dt)
        {
            var p = Place(a); double face = Face(a); bool step1 = a.K is Vatyard.SELLER or Vatyard.SELLER + 1; switch (a.St)
            {
                case "come": if (Along(a, dt, false)) { a.St = "stand"; a.T = 0; a.Stays = 1 + (int)(Rand() * 3); } break;
                case "stand":
                    {
                        a.Rise = Math.Min(1, a.Rise + dt * 2.4); double to = face + .16 * Math.Sin(clock * .43 + a.K * 2.3 + a.Ph); if (a.Host || a.K == Vatyard.DYER) { var j = Jobs[a.Host ? 0 : 1]; to = Shown ? 0 : j.St == "lay" ? Math.PI : j.St is "rest" ? Mine && Own.Bundled ? Toward1(a, Own.X, Own.Z, face, .9) : to : j.St == "open" ? 0 : Toward1(a, j.px, j.pz, face, 1.0); }
                        if (a == Glad && Gives) to = .25 * Math.Sin(clock * 1.9); else if (Gives && Glad != null) to = Toward1(a, Glad.U, Glad.V, face, 1.2); else if (Offers) to = Toward1(a, Own.X, Own.Z + .5, 0, .6); else if (Mine && Own.Bundled && !step1) to = Toward1(a, Own.X, Own.Z, face, a.K >= Vatyard.ADULTS ? .8 : .3); else if (Mine && Shown) to = a.K is >= Vatyard.BUYER and < Vatyard.ADULTS ? (a.U < 0 ? .9 : -.9) : face; else if (a.K is >= Vatyard.BUYER and < Vatyard.ADULTS && cheers > 0) to = a.U < 0 ? 1.2 : -1.2; Turned(a, to, dt, 5);
                        bool idle = !(a.Host || a.K == Vatyard.DYER) || Jobs[a.Host ? 0 : 1].St == "rest"; if (!Watched && idle && a.T > 3 && (a.Host ? Left <= 0 && Actors.Count == 1 : a.Stays <= 0 || Left <= 0 || Lead == null) || Wet > .5 && !Watched && idle) { if (a.Rise > 0 && step1) { a.St = "down"; a.T = 0; } else Leaves(a); } break;
                    }
                case "down": a.Rise = Math.Max(0, a.Rise - dt * 2.4); if (a.Rise <= 0) Leaves(a); break;
                case "out": if (Along(a, dt, true)) { Frees(a); return; } break;
            }
            Rise(a, a == Glad && glad > 0 && !Reduced ? Math.Abs(Math.Sin(clock * 6.5)) * .032 : a.H != null && a.St == "stand" && cheers > 0 && !Reduced ? Math.Abs(Math.Sin(clock * 7.5 + a.Ph * 4)) * .030 : 0);
        }
        static double Toward1(Actor a, double u, double v, double face, double most) { double d = Math.Atan2(u - a.U, v - a.V) - face; d -= 2 * Math.PI * Math.Round(d / (2 * Math.PI)); return face + Math.Max(-most, Math.Min(most, d)); }

        protected override void Always(double dt)
        {
            glow.On = false; if (Nth != 0) return; if ((counts -= dt) <= 0) { counts = 1; courts = Courts(); } foreach (var b in courts)
            {
                var o = Evening.Origin(land, b.I, b.J); foreach (int e in new[] { -1, 1 }) { rail.Put(M4.T(o[0] + e * (Vatyard.POST + Vatyard.MIDPOST) / 2, o[1] + Vatyard.RAIL, o[2] + Vatyard.BACK), M4.S(1, 1, 1)); var s = Vatyard.SEAT[e < 0 ? Vatyard.SELLER : Vatyard.SELLER + 1]; step.Put(M4.T(o[0] + s[0], o[1] + Vatyard.DECK, o[2] + s[1]), M4.S(1, 1, 1)); } stool.Put(M4.T(o[0] + Vatyard.STOOL[0], o[1] + Vatyard.DECK, o[2] + Vatyard.STOOL[2]), M4.RY(.4));
                // two lanterns on the posts of the awnings, for the evening
                foreach (int e in new[] { -1, 1 }) { double x = o[0] + e * Vatyard.POST, y = o[1] + Vatyard.HOOK, z = o[2] + Vatyard.FRONT, sway = Reduced ? 0 : .035 * Math.Sin(clock * 1.2 + e + o[0]); hook.Put(M4.T(x, y, z), M4.RY(e > 0 ? Math.PI : 0)); foreach (var q in EveNow > .30 ? new[] { lamp, flame } : new[] { lamp }) q.Put(M4.T(x - e * .066, y + .300, z), M4.RY(.5 + e), M4.RX(sway), M4.S(1.25, 1.25, 1.25)); }
            }
        }
        public IReadOnlyList<Building> Fairs => courts;
        // a bundle or a scarf as the drawing side wants it: where its lower end (its middle, when it is open) is in the world
        public void At(Job j, out double x, out double y, out double z) { Out(j.X, j.Z, out x, out z); y = y0 + j.Y; }
        protected override void Things(double dt)
        {
            foreach (var j in new[] { Jobs[0], Jobs[1], Own }) if (j.Bundled) { At(j, out double x, out double y, out double z); double h = Knotdye.High(j.Cloth.Fold) / 2; strings[j.Cloth.Fold].Put(M4.T(x, y + h, z), M4.RZ(j.Turn), M4.S(j.Size, j.Size, j.Size), M4.T(0, -h, 0)); }
            for (int k = 0; k < 2; k++) { Pole(k, out double ax, out double ay, out double az, out double yaw, out double pitch); Out(ax, az, out double x, out double z); pole.Put(M4.T(x, y0 + ay, z), M4.RY(yaw + dir), M4.RX(pitch)); }
            foreach (var d in rain) if (d.T >= 0) { Out(d.X, d.Z, out double x, out double z); drops[d.Vat].Put(M4.T(x, y0 + d.Y, z), M4.S(1, 1, 1)); }
            double eve = EveNow; if (eve > .35) { glow.On = true; glow.Walks = Watched; glow.Far = Watched ? 3.0 : 1.8; Out(0, Watched ? .30 : .20, out double x, out double z); glow.X = x; glow.Y = y0 + (Watched ? .86 : .74); glow.Z = z; glow.Power = SStep(.35, .75, eve) * (Watched ? 1.7 : 1.0); }
        }
        // the pole from its lower end: in the hands, or leaning in the vat at its rim behind
        void Pole(int k, out double x, out double y, out double z, out double yaw, out double pitch)
        {
            var j = Jobs[k]; var v = Vatyard.VATS[k * 2]; double e = k == 0 ? -1 : 1, rx = v[0] + e * .030, ry = Vatyard.WET - .060, rz = v[1] + .050, tx = v[0] + e * .070, ty = Vatyard.RIM + .012, tz = v[1] - .125; var a = Dyer(k); double w = a == null ? 0 : Ease(j.arm); if (w > 0) { var g = Grip(a); rx += (j.px - rx) * w; ry += (j.py - ry) * w; rz += (j.pz - rz) * w; tx += (g[0] - tx) * w; ty += (g[1] - ty) * w; tz += (g[2] - tz) * w; }
            x = rx; y = ry; z = rz; double dx = tx - rx, dy = ty - ry, dz = tz - rz, l = Math.Sqrt(dx * dx + dz * dz); yaw = Math.Atan2(dx, dz); pitch = -Math.Atan2(dy, l);
        }

        // ---- how they stand and where their hands are
        public override void Pose(Folk.Person f, ref Figure.Stance stance, ref Figure.Hands hands) { var a = Of(f); if (a == null || a.St == "way") return; stance = Figure.Stance.Stand; hands = Figure.Hands.Down; if (a.St == "stand" && a.K is Vatyard.SELLER or Vatyard.SELLER + 1 && cheers <= 0 && Math.Sin(clock * .6 + a.K * 2) > .2) hands = Figure.Hands.Talk; }
        public override void Pose(Kids.Kid h, ref Figure.Stance stance, ref Figure.Hands hands) { var a = Of(h); if (a == null || a.St == "way") return; stance = Figure.Stance.Stand; hands = Figure.Hands.Down; }
        public override void Grasp(Folk.Person f, out Grips.At? right, out Grips.At? left) { right = left = null; var a = Of(f); if (a != null) Grasps(a, ref right, ref left); }
        public override void Grasp(Kids.Kid h, out Grips.At? right, out Grips.At? left) { right = left = null; var a = Of(h); if (a != null) Grasps(a, ref right, ref left); }
        void Grasps(Actor a, ref Grips.At? right, ref Grips.At? left)
        {
            if (a.St != "stand") return; bool dyer = a.Host || a.K == Vatyard.DYER; var j = dyer ? Jobs[a.Host ? 0 : 1] : null; if (dyer && j.St == "open" && j.T > .25 || dyer && j.St == "lay" && j.T < LAYS - .3) { double w = Vatyard.HALF * .92 * j.Size, y = j.Y + Vatyard.HALF * .92 * j.Size - Vatyard.DECK, s1 = Math.Sin(a.Rot - dir), c1 = Math.Cos(a.Rot - dir), z = (j.X - a.U) * s1 + (j.Z - a.V) * c1; right = Within3(-1, -w, y, z); left = Within3(1, w, y, z); return; }
            if (dyer && j.arm > .5) { Pole(a.Host ? 0 : 1, out double x, out double y, out double z, out double yaw, out double pitch); double at = Math.Sqrt(Math.Pow(Grip(a)[0] - x, 2) + Math.Pow(Grip(a)[1] - y, 2) + Math.Pow(Grip(a)[2] - z, 2)), cp = Math.Cos(pitch), sp = -Math.Sin(pitch); Grips.At G(int side, double l) { double u = x + Math.Sin(yaw) * cp * l - a.U, h = y + sp * l - Vatyard.DECK, v = z + Math.Cos(yaw) * cp * l - a.V, c = Math.Cos(a.Rot - dir), s = Math.Sin(a.Rot - dir); return Within3(side, u * c - v * s, h, u * s + v * c); } bool rightnear = yawside(a, yaw); right = G(-1, at + (rightnear ? -.045 : .045)); left = G(1, at + (rightnear ? .045 : -.045)); return; }
            if (cheers > 0 && a.T > .4) { double c = .012 + .040 * Math.Abs(Math.Sin(clock * 8.5 + a.Ph * 5)); right = new Grips.At(-c, .262, .118); left = new Grips.At(c, .262, .118); return; }
            if (a.K is Vatyard.SELLER or Vatyard.SELLER + 1 && Math.Sin(clock * .6 + a.K * 2) <= .2) { double s = .020 * Math.Sin(clock * 1.7 + a.K); right = Within3(-1, -.060 + s, Vatyard.TOP + .012 - Vatyard.DECK - Vatyard.STEP, .150); left = Within3(1, .060 + s, Vatyard.TOP + .012 - Vatyard.DECK - Vatyard.STEP, .150); }
            else if (a.K is >= Vatyard.BUYER and < Vatyard.ADULTS && Math.Sin(clock * .5 + a.K) > -.2) right = Within3(-1, -.050 + .018 * Math.Sin(clock * 1.3), .320, .115);
        }
        // the pole goes away to the right of the one who holds it: then the right hand is the nearer one to its end
        bool yawside(Actor a, double yaw) { double d = yaw + Math.PI - (a.Rot - dir); return Math.Sin(d) < 0; }
        static Grips.At Within3(int side, double x, double y, double z) { double dx = x - side * Grips.ARM_X, dy = y - Grips.ARM_Y, l = Math.Sqrt(dx * dx + dy * dy + z * z), k = l > Grips.REACH * .98 ? Grips.REACH * .98 / l : 1; return new Grips.At(side * Grips.ARM_X + dx * k, Grips.ARM_Y + dy * k, z * k); }

        // ---- what is said
        public override string Says(Folk.Person f) { var a = Of(f); return a == null ? null : Words3(a); } public override string Says(Kids.Kid h) { var a = Of(h); return a == null ? null : Words3(a); }
        string Words3(Actor a)
        {
            bool dyer = a.Host || a.K == Vatyard.DYER, sells = a.K is Vatyard.SELLER or Vatyard.SELLER + 1; if (a.St is "way" or "come") return dyer ? "идёт к чанам красить ткань" : sells ? "идёт на ярмарку торговать тканью" : "идёт на ярмарку ткачей"; if (a.St is "out" or "down") return "уходит с ярмарки ткачей"; if (sells) return "торгует тканью на ярмарке"; if (a.H != null) return "смотрит, как красят платки"; if (!dyer) return "выбирает ткань на ярмарке";
            var j = Jobs[a.Host ? 0 : 1]; return Mine ? "помогает вам красить платок" : j.St is "open" ? "показывает новый платок" : j.St == "lay" ? "кладёт платок на прилавок" : j.St is "rest" or "stir" ? "размешивает краску в чане" : "красит платок в чане";
        }
        public string Tells(int at)
        {
            if (!On || Lead == null) return Wet >= .3 ? "В дождь ткань не красят" : "Здесь тихо: мастера заняты, придут позже"; if (!Hosted) return Called(Lead) + " " + Words3(Lead); if (Mine && at == 0)
            {
                var c = Own.Cloth; switch (Own.St)
                {
                    case "soak": return Knotdye.COLOURS[Own.Vat] + " чан: держите, краска поднимается"; case "open": case "show": return Made(c); case "gift": return "Кому подарить? Коснитесь соседа"; case "give": return "Платок летит к новому хозяину"; case "given": return Glad == null ? "Платок подарен" : Called(Glad) + ": «" + THANK[Math.Abs(Glad.K + Book.Given) % THANK.Length] + "»"; case "hang": case "rail": return "Платок на верёвке. Узоров: " + Book.Kinds + " из " + Knotdye.KINDS;
                    default: return c.Dips.Count == 0 ? Knotdye.FOLDNAMES[c.Fold] + (c.Fold is 3 or 4 ? ": получится " : ": получатся ") + Knotdye.GIVES[c.Fold] + ". Ведите свёрток в чан" : Full ? "Ткань напиталась краской. Пора развернуть" : "Свёрток перевернули: ещё чан или «Развернуть»";
                }
            }
            if (at == 1) return Book.Made + Book.Given == 0 ? "Здесь повиснут ваши платки" : (Book.Given > 0 ? "Платков: " + (Book.Made + Book.Given) + ", подарено: " + Book.Given : "Ваших платков: " + Book.Made) + ". Узоров: " + Book.Kinds + " из " + Knotdye.KINDS; for (int k = 0; k < 2; k++) if (Dyer(k) is Actor d && Jobs[k].St == "open") return Called(d) + ": «" + Jobs[k].Cloth.Name + "!»"; return Called(Lead) + " " + Words3(Lead);
        }
        static readonly string[] THANK = { "Спасибо! Буду носить каждый день!", "Какой красивый! Спасибо!", "Ни у кого такого нет! Спасибо!", "Вот это узор! Спасибо!", "Тёплый и яркий! Спасибо!" };
        static string Made(Knotdye c) => c.Dips.Count == 1 ? "Одна краска, а сколько узора!" : Enough(c.Set) ? "Краски встретились и дали новый цвет" : "Чётко вышло: нитки держали крепко"; static bool Enough(int set) => (set & set - 1) != 0;
    }
}
