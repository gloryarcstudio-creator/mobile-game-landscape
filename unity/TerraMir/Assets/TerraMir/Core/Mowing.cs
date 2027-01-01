// Step U1268: a small meadow is mown and its hay raked into a stack (the scene: Core/Mowlife, the models: Core/Mowware, the finger: Runtime/MowPanel). The finger leads the scythe: whoever mows follows it, turns to it, and what the blade sweeps
// over falls. One of the creatures of the meadow lives somewhere in the tall grass; its blades are left standing. Then the sun dries the hay, the finger leads the rake, and what the rake has caught goes up onto the stack.
// The frame is the yard's (Core/Gathering): u to the right, v to the front; the meadow lies between −1 and 1, and between 1 and 1 + Deep.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Mowing
    {
        public const double STEP = .080, EDGE = .965, BLADE = .410, INNER = .25, OUTER = .495, RIGHT = -.66, LEFT = .50, FEET = .17;      // between two tufts, how far from the middle they stand; the middle of the blade before whoever mows, what it sweeps: from, to, and between these two angles; what is trodden down
        public const double FALLS = .42, DRIES = 3.2, FLIES = .62, KEEP = .165, TEETH = .175, NEAR = .50, ENOUGH = .93, CAUGHT = .88, QUICK = 1.35, TURNS = 8.5, HEAP = .25, SLIDES = .09, APART = .60;      // seconds: a tuft falls, the sun dries them, it flies onto the stack; so far round the creature nothing is cut; how wide the rake catches; so near the stack it lets go; shares; cells a second, radians a second; the stack's foot
        public const int BEASTS = 5, BLOOMS = 4, MOST = 640;
        public static readonly string[] WHO = { "жаворонок", "ёжик", "зайчонок", "лягушонок", "полевая мышка" };
        static readonly string[] MET = { "Здесь живёт жаворонок. Его травинки оставим", "Здесь дремлет ёжик. Обойдём его стороной", "Зайчонок притаился! Его травинки не тронем", "Лягушонок греется. Пусть сидит в своей траве", "Здесь норка полевой мышки. Её не заденем" };

        public enum Is { Up, Falls, Lies, Held, Flies, Stacked, Kept }
        public sealed class Tuft
        {
            public double U, V, Yaw, High, Tone, Ground; public int Bloom = -1, Form; public Is St; public double T, Dir, U0, V0, Y0, Wait, Tu, Tv, Ty;      // Dir: which way it has fallen; from U0, V0, Y0 to Tu, Tv, Ty: how it flies
            public double Cu = double.NaN, Cv; public double Su(double u) => double.IsNaN(Cu) ? u : Cu; public double Sv(double v) => double.IsNaN(Cu) ? v : Cv;      // where it grew: the stubble stays there
            public double Bow;      // the blade or somebody is just beside it: it leans away
        }
        public readonly List<Tuft> All = new List<Tuft>(); public readonly double Deep; readonly Func<double> dice;
        public string St { get; private set; } = "mow"; public double T { get; private set; } public double Dry { get; private set; } public int Cut { get; private set; } public int Stacked { get; private set; } public int Total { get; private set; }
        public double MU, MV, Yaw; public double HeadU, HeadV; double aimU, aimV; public bool Leads { get; private set; } public double Walks { get; private set; }      // who mows; the head of the rake; the finger; how fast somebody walks just now
        public int Beast { get; } public double BeastU { get; private set; } public double BeastV { get; private set; } public bool Found { get; private set; } public double FoundT { get; private set; }
        public double StackU { get; private set; } public double StackV { get; private set; } public bool Raked { get; private set; }
        public Action<int> Swept, Landed; public Action<int> Met; public Action Dried, Ready;

        public Mowing(double deep, int beast, Func<double> dice)
        {
            Deep = deep; this.dice = dice; Beast = ((beast % BEASTS) + BEASTS) % BEASTS; int side = dice() < .5 ? -1 : 1; StackU = .16 * side; StackV = 1 + deep * (deep > 1.5 ? .46 : .40); MU = -.80 * side; MV = 1 + deep * .55; Yaw = Math.PI / 2 * side; HeadU = MU + BLADE * side; HeadV = MV;
            for (int k = 0; ; k++) { BeastU = (-.60 + 1.42 * dice()) * side; BeastV = 1.20 + (deep - .40) * dice(); if (Hyp(BeastU - StackU, BeastV - StackV) > APART && Hyp(BeastU - MU, BeastV - MV) > .50) break; if (k < 200) continue; BeastU = .80 * side; BeastV = 1.20; break; }      /* there is room to pass between the two */
            int first = (int)(dice() * BLOOMS) % BLOOMS, second = (first + 1 + (int)(dice() * (BLOOMS - 1)) % (BLOOMS - 1)) % BLOOMS; for (double v = 1 + STEP * .55; v < 1 + deep - .02; v += STEP * .90) for (double u = -EDGE; u <= EDGE + 1e-9; u += STEP)
            {
                if (All.Count >= MOST) break; var t = new Tuft { U = u + STEP * .8 * (dice() - .5), V = v + STEP * .8 * (dice() - .5), Yaw = 6.2831853 * dice(), High = .82 + .34 * dice(), Tone = dice(), Form = dice() < .5 ? 0 : 1 }; double patch = Math.Sin(t.U * 5.1 + first) * Math.Sin(t.V * 4.3 + second * 2); if (dice() < .16 + .34 * Math.Max(0, patch)) t.Bloom = dice() < (patch > .1 ? .80 : .35) ? first : second;
                if (Hyp(t.U - BeastU, t.V - BeastV) < KEEP) { t.St = Is.Kept; t.High *= 1.08; } else { Total++; if (Hyp(t.U - MU, t.V - MV) < .24) { t.St = Is.Lies; t.Dir = 6.28 * dice(); t.Cu = t.U; t.Cv = t.V; Cut++; } } All.Add(t);
            }
        }
        static double Hyp(double a, double b) => Math.Sqrt(a * a + b * b); static double Wrap(double a) { a %= 2 * Math.PI; return a > Math.PI ? a - 2 * Math.PI : a < -Math.PI ? a + 2 * Math.PI : a; }

        // ---- what the player does: the finger lies on this point of the meadow; it is lifted
        public void Lead(double u, double v) { aimU = Math.Max(-1.10, Math.Min(1.10, u)); aimV = Math.Max(.90, Math.Min(1.10 + Deep, v)); Leads = St == "mow" || St == "rake"; }
        public void Leave() { if (!Leads) return; Leads = false; foreach (var t in All) if (t.St == Is.Held) { t.St = Is.Lies; t.T = 1; } }
        public double Mown => Total == 0 ? 1 : Cut / (double)Total; public double Heaped => Total == 0 ? 1 : Stacked / (double)Total;

        public void Update(double dt)
        {
            T += dt; if (Found) FoundT += dt; if (St == "mow") Mow(dt); else if (St == "dry") { Aside(dt); Dry = Math.Min(1, T / DRIES); if (T >= DRIES) { Turn("rake"); Dried?.Invoke(); } } else if (St == "rake") Rake(dt); foreach (var t in All) { t.Bow = Math.Max(0, t.Bow - dt * 3.2); if (t.St == Is.Falls && (t.T += dt / FALLS) >= 1) { t.St = Is.Lies; t.T = 1; t.U += SLIDES * Math.Sin(t.Dir); t.V += SLIDES * Math.Cos(t.Dir); } }
        }
        void Turn(string st) { St = st; T = 0; }
        // while the hay dries whoever stands where the stack will be steps aside
        void Aside(double dt)
        {
            Walks = 0; double x = MU - StackU, y = MV - StackV, d = Hyp(x, y), r = HEAP + .10; if (d >= r || dt <= 0) return; if (d < 1e-6) { x = -1; y = 0; d = 1; } double go = Math.Min(r - d, .40 * dt), u = MU + x / d * go, v = MV + y / d * go; Keeps(ref u, ref v); Walks = Hyp(u - MU, v - MV) / dt; MU = u; MV = v;
        }

        // whoever works goes after the finger: nearer, when it is too far off, back, when it is too close, and turned to it; never through the stack nor over the creature
        void Follow(double dt, double near, double far)
        {
            Walks = 0; if (!Leads) return; double du = aimU - MU, dv = aimV - MV, d = Hyp(du, dv); if (d > .02) { double turn = Wrap(Math.Atan2(du, dv) - Yaw), most = TURNS * dt; Yaw = Wrap(Yaw + Math.Max(-most, Math.Min(most, turn * Math.Min(1, dt * 14)))); } if (d < 1e-6) return;
            double go = d > far ? Math.Min(d - far, QUICK * dt) : d < near ? -Math.Min(near - d, QUICK * dt) : 0; if (go == 0) return; double u = MU + du / d * go, v = MV + dv / d * go; if (go < 0) { u += dv / d * go * .35; v -= du / d * go * .35; } Keeps(ref u, ref v);
            // straight against the stack or the creature's grass one gets nowhere: round it, on the side where there is room
            double left = Math.Abs(go); if (Hyp(u - MU, v - MV) < left * .35 && go > 0) for (int n = 0; n < 2; n++) { double a = Math.Atan2(du, dv) + round * 1.45, p = MU + Math.Sin(a) * left, q = MV + Math.Cos(a) * left; Keeps(ref p, ref q); if (Hyp(p - MU, q - MV) > left * .5) { u = p; v = q; break; } round = -round; }
            Walks = Hyp(u - MU, v - MV) / dt; MU = u; MV = v;
        }
        int round = 1;
        void Keeps(ref double u, ref double v)
        {
            void Out(double ou, double ov, double r, ref double a, ref double b) { double x = a - ou, y = b - ov, d = Hyp(x, y); if (d >= r) return; if (d < 1e-6) { x = 1; y = 0; d = 1; } a = ou + x / d * r; b = ov + y / d * r; }
            if (St == "rake") Out(StackU, StackV, HEAP + .09, ref u, ref v); Out(BeastU, BeastV, KEEP + .045, ref u, ref v); u = Math.Max(-1.02, Math.Min(1.02, u)); v = Math.Max(1.00, Math.Min(1.02 + Deep, v));
        }
        void Mow(double dt)
        {
            double bu = MU + BLADE * Math.Sin(Yaw), bv = MV + BLADE * Math.Cos(Yaw); Follow(dt, BLADE - .09, BLADE + .05); HeadU = MU + BLADE * Math.Sin(Yaw); HeadV = MV + BLADE * Math.Cos(Yaw); double su = HeadU - bu, sv = HeadV - bv, s = Hyp(su, sv), quick = dt > 0 ? s / dt : 0; int n = 0;
            if (!Found && Hyp(HeadU - BeastU, HeadV - BeastV) < .33 && quick > .05) { Found = true; FoundT = 0; Met?.Invoke(Beast); }
            if (quick > .22) { double way = Math.Atan2(su, sv); foreach (var t in All) { if (t.St != Is.Up && t.St != Is.Kept) continue; double x = t.U - MU, y = t.V - MV, r = Hyp(x, y); if (r > OUTER + .12) continue; double a = Wrap(Math.Atan2(x, y) - Yaw); bool under = r < OUTER && r > INNER && a > RIGHT && a < LEFT; if (t.St == Is.Kept) { if (under) t.Bow = 1; continue; } if (under || r < FEET) { Fell(t, under ? way + .7 * (dice() - .5) : Math.Atan2(x, y)); n++; } else if (r < OUTER + .07 && a > RIGHT - .2 && a < LEFT + .2) t.Bow = Math.Max(t.Bow, .6); } }
            if (Mown >= ENOUGH && T > 1) { int rest = Math.Max(1, (int)(dt * 60)); foreach (var t in All) if (t.St == Is.Up && rest-- > 0) { Fell(t, Yaw + Math.PI / 2 + dice() - .5); n++; } }
            if (n > 0) Swept?.Invoke(n); if (Cut >= Total && !All.Exists(t => t.St == Is.Falls)) { Leave(); Turn("dry"); }
        }
        void Fell(Tuft t, double way) { t.Cu = t.U; t.Cv = t.V; t.St = Is.Falls; t.T = 0; t.Dir = way; Cut++; }

        void Rake(double dt)
        {
            double hu = HeadU, hv = HeadV; Follow(dt, .30, .52); double du = aimU - MU, dv = aimV - MV, r = Leads ? Math.Max(.30, Math.Min(.56, Hyp(du, dv))) : Math.Max(.30, Math.Min(.56, Hyp(HeadU - MU, HeadV - MV))); double tu = MU + r * Math.Sin(Yaw), tv = MV + r * Math.Cos(Yaw), k = Math.Min(1, dt * 16); HeadU += (tu - HeadU) * k; HeadV += (tv - HeadV) * k; double quick = dt > 0 ? Hyp(HeadU - hu, HeadV - hv) / dt : 0;
            bool gives = Hyp(HeadU - StackU, HeadV - StackV) < NEAR; double rest = Heaped >= CAUGHT ? dt * 70 : 0; if (Leads && quick > .05) Raked = true;
            foreach (var t in All)
            {
                if (t.St == Is.Lies && Leads && quick > .06 && Hyp(t.U - HeadU, t.V - HeadV) < TEETH) { t.St = Is.Held; t.Wait = dice(); t.Tu = (dice() - .5) * .20; t.Tv = .02 + .09 * dice(); }
                if (t.St == Is.Lies && (Raked && Hyp(t.U - StackU, t.V - StackV) < HEAP + .14 && dice() < dt * 2 || rest > 0 && dice() < .2)) { rest--; Throw(t, .4 * dice()); }
                if (t.St == Is.Held) { if (gives) { Throw(t, .30 * t.Wait); continue; } double s = Math.Sin(Yaw), c = Math.Cos(Yaw), pu = HeadU + t.Tu * c + t.Tv * s, pv = HeadV - t.Tu * s + t.Tv * c, q = Math.Min(1, dt * (9 + 8 * t.Wait)); t.U = Math.Max(-1.30, Math.Min(1.30, t.U + (pu - t.U) * q)); t.V = Math.Max(.70, Math.Min(1.35 + Deep, t.V + (pv - t.V) * q)); t.Dir += Wrap(Yaw + Math.PI / 2 - t.Dir) * Math.Min(1, dt * 4); }
                if (t.St == Is.Flies) { t.T += dt; double w = (t.T - t.Wait) / FLIES; if (w >= 1) { t.St = Is.Stacked; Stacked++; Landed?.Invoke(Stacked); } else if (w > 0) { double g = w * w * (3 - 2 * w); t.U = t.U0 + (t.Tu - t.U0) * g; t.V = t.V0 + (t.Tv - t.V0) * g; } }
            }
            if (Stacked >= Total) { Leave(); Turn("done"); Ready?.Invoke(); }
        }
        // from the ground, over the ground, to where the stack has its side just now
        void Throw(Tuft t, double wait)
        {
            t.St = Is.Flies; t.T = 0; t.Wait = wait; t.U0 = t.U; t.V0 = t.V; double a = Math.Atan2(t.U - StackU, t.V - StackV) + 1.4 * (dice() - .5), h = Math.Pow(dice(), .7); Size(Heaped, out double wide, out double high); t.Tu = StackU + wide * (1 - .75 * h) * Math.Sin(a); t.Tv = StackV + wide * (1 - .75 * h) * Math.Cos(a); t.Ty = high * h * .92;
        }
        // how high a tuft is on its way, over the ground
        public static double Arc(Tuft t) { double w = Math.Max(0, Math.Min(1, (t.T - t.Wait) / FLIES)); return t.Ty * w + .30 * Math.Sin(Math.PI * w); }
        // the stack, so much of the hay in it
        public static void Size(double share, out double wide, out double high) { share = Math.Max(0, Math.Min(1, share)); wide = share <= 0 ? 0 : .11 + (HEAP - .11) * Math.Pow(share, .45); high = share <= 0 ? 0 : .05 + .47 * Math.Pow(share, .72); }

        // ---- in words
        public string Tells()
        {
            if (Found && FoundT < 4.5 && St == "mow") return MET[Beast]; switch (St)
            {
                case "mow": return Mown < .10 ? "Ведите пальцем по траве: коса пойдёт следом" : "Скошено " + Math.Min(99, (int)(Mown * 100)) + "%";
                case "dry": return "Солнышко сушит траву, скоро будет сено";
                case "rake": return !Raked || Heaped < .03 ? "Теперь ведите граблями: сено к стогу" : "В стогу " + Math.Min(99, (int)(Heaped * 100)) + "% сена";
                default: return "Стог готов! Пахнет травами и мёдом";
            }
        }
    }

    // what the player has mown: how many stacks, which of the creatures live there
    public sealed class Mowbook
    {
        public int Stacks; public readonly int[] Met = new int[Mowing.BEASTS]; public int Kinds { get { int n = 0; foreach (int k in Met) if (k > 0) n++; return n; } }
        public string Saved => Stacks + ":" + string.Join(".", Met);
        public static Mowbook Read(string s) { var b = new Mowbook(); if (string.IsNullOrEmpty(s)) return b; int at = s.IndexOf(':'); if (at > 0 && int.TryParse(s.Substring(0, at), out int n)) b.Stacks = Math.Max(0, n); var all = s.Substring(at + 1).Split('.'); for (int k = 0; k < all.Length && k < b.Met.Length; k++) if (int.TryParse(all[k], out int q)) b.Met[k] = Math.Max(0, q); return b; }
        public bool Meet(int beast) => Met[beast]++ == 0;
        // who is met next: one that was not met yet, else anybody
        public int Next(Func<double> dice) { var fresh = new List<int>(); for (int k = 0; k < Met.Length; k++) if (Met[k] == 0) fresh.Add(k); return fresh.Count > 0 ? fresh[Math.Min(fresh.Count - 1, (int)(dice() * fresh.Count))] : Math.Min(Mowing.BEASTS - 1, (int)(dice() * Mowing.BEASTS)); }
    }
}
