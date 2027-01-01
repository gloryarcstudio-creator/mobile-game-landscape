// Step U1265: cooking jam, the rules (who does it and where: Core/Jamlife, models: Core/Jamware). The berries go into the pan, three scoops of sugar over them; then the spoon goes round after the finger. The more it is stirred the sooner the
// jam thickens; if nobody stirs it climbs up the pan. Foam gathers on it and is taken off by a touch. When a drop keeps its shape it is poured into three jars, and each gets a cloth. Nothing can be spoilt, and nothing is paid for it.
// The pan's frame: x to the right, z toward whoever looks at it, 1 = how wide the pan is within.
using System;
using System.Collections.Generic;
using System.Globalization;

namespace TerraMir.Core
{
    public sealed class Jamming
    {
        public const int KINDS = 4, BERRIES = 36, SCOOPS = 3, JARS = 3, CLOTHS = 6, MOST = 9, BUBBLES = 16;      // the kinds are those of Core/Berrying without the cocoa; so many berries; so many patches of foam one jam gives
        public const double COOKS = 24, FALLS = .55, GOOD = .84, LIFTS = .6, DROPS = 2.4, THICK = .118, WIDE = .15;      // seconds: of good stirring until it is done, a berry falls, a patch of foam flies to the saucer, the drop is looked at; a jar is full enough from there on; how large a berry is, how wide the spoon
        public static readonly string[] NAMES = { "Калиновое варенье", "Облепиховое варенье", "Барбарисовое варенье", "Голубичное варенье" };
        static readonly double[][] FRUIT = { new[] { .70, .035, .026 }, new[] { .96, .36, .020 }, new[] { .62, .018, .036 }, new[] { .085, .110, .400 } }, JUICE = { new[] { .62, .060, .050 }, new[] { .98, .50, .060 }, new[] { .66, .050, .080 }, new[] { .34, .060, .300 } }, DARK = { new[] { .185, .006, .008 }, new[] { .80, .235, .007 }, new[] { .175, .004, .016 }, new[] { .060, .006, .085 } };      // linear

        // St: 0 in the basket, 1 it falls, 2 it swims; Soft: how far it has cooked
        public sealed class Berry { public double X, Z, R, T, Vx, Vz, Fx, Fz, Tone, Wait; public int St, Nth; }
        // St: 0 on the jam, 1 it flies to the saucer, 2 it lies there
        public sealed class Foam { public double X, Z, Size, Wants, T, Turn; public int St, Nth; }
        public sealed class Bubble { public double X, Z, Size, T, Life; }

        public readonly int Kind; public readonly List<Berry> All = new List<Berry>(); public readonly List<Foam> Foams = new List<Foam>(); public readonly Bubble[] Bubbles = new Bubble[BUBBLES]; readonly Func<double> dice;
        public string St { get; private set; } = "pour"; public double T { get; private set; } public int Scoops { get; private set; } public double Sugar { get; private set; } public double Done { get; private set; } public double Stirs { get; private set; } public double Rise { get; private set; } public double Spin { get; private set; } public double Juice { get; private set; }
        public double Sx { get; private set; } = .55; public double Sz { get; private set; } = -.30; public double Angle { get; private set; } public int Skimmed { get; private set; } public int Ups { get; private set; }      // the spoon; how far the jam has turned; foam taken off; so often it has climbed up to the rim
        public readonly double[] Jars = new double[JARS]; public readonly int[] Cloths = { -1, -1, -1 }; public readonly double[] Tied = new double[JARS]; public int Pours { get; private set; } = -1; public bool Poured { get; private set; }
        public Action<double> Splash, Scooped; public Action Boils, Climbs, Ready; public Action<int> Filled; public Action<int, int> Covered; public Action<bool> Pops;
        double wx = .55, wz = -.30, lx = .55, lz = -.30, foams, pops, quiet; bool held; double lastScoop = 9;

        public Jamming(int kind, Func<double> dice)
        {
            Kind = Math.Max(0, Math.Min(KINDS - 1, kind)); this.dice = dice; for (int k = 0; k < BERRIES; k++) All.Add(new Berry { R = THICK * (.90 + .22 * dice()), Tone = dice(), Nth = k }); for (int k = 0; k < BUBBLES; k++) Bubbles[k] = new Bubble();
        }
        void Turn(string st) { St = st; T = 0; held = false; }
        static double Ease(double k) { k = Math.Max(0, Math.Min(1, k)); return k * k * (3 - 2 * k); }
        static double Hyp(double a, double b) => Math.Sqrt(a * a + b * b);

        // ---- what the player does
        // the basket is tipped
        public bool Pour() { if (St != "pour" || Poured) return false; Poured = true; T = 0; foreach (var b in All) { double a = b.Nth * 2.399963, r = .80 * Math.Sqrt((b.Nth + .5) / BERRIES); b.X = b.Fx = r * Math.Cos(a) + .06 * (dice() - .5); b.Z = b.Fz = r * Math.Sin(a) + .06 * (dice() - .5); b.Wait = .35 + 1.1 * b.Nth / BERRIES + .12 * dice(); b.T = 0; b.St = 1; } return true; }
        public bool Scoop() { if (St != "sugar" || Scoops >= SCOOPS || lastScoop < .75) return false; Scoops++; lastScoop = 0; return true; }
        // the spoon goes there, as far as the rim lets it
        public void Stir(double x, double z) { if (St != "cook") return; double r = Hyp(x, z), most = 1 - WIDE * .7; if (r > most) { x *= most / r; z *= most / r; } wx = x; wz = z; held = true; }
        public void Leave() { held = false; Pours = -1; }
        // 1 the foam comes off, 0 there is none
        public bool Skim(int k) { if (St != "cook" || k < 0 || k >= Foams.Count || Foams[k].St != 0 || Foams[k].Size < .5 * Foams[k].Wants) return false; var f = Foams[k]; f.St = 1; f.T = 0; f.Nth = Skimmed++; return true; }
        // the finger lies on this jar
        public bool Fill(int k) { if (St != "fill" || k < 0 || k >= JARS || Jars[k] >= 1) return false; Pours = k; return true; }
        public int Empty { get { for (int k = 0; k < JARS; k++) if (Jars[k] < GOOD) return k; return -1; } }
        // the cloth of that kind for the next jar
        public int Cover(int cloth) { if (St != "cloth" || cloth < 0 || cloth >= CLOTHS) return -1; for (int k = 0; k < JARS; k++) if (Cloths[k] < 0) { Cloths[k] = cloth; Tied[k] = 0; Covered?.Invoke(k, cloth); return k; } return -1; }

        // ---- what goes on by itself
        public void Update(double dt)
        {
            T += dt; lastScoop += dt; for (int k = 0; k < JARS; k++) if (Cloths[k] >= 0) Tied[k] = Math.Min(1, Tied[k] + dt / .8);
            switch (St)
            {
                case "pour": if (Poured && All.TrueForAll(b => b.St == 2) && T > 2.0) Turn("sugar"); break;
                case "sugar": double was = Sugar; Sugar = Math.Min(Scoops / (double)SCOOPS, Sugar + dt * .55); if (was < Sugar && lastScoop > .30 && lastScoop - dt <= .30) Scooped?.Invoke(Sugar); if (Scoops == SCOOPS && Sugar > .999 && lastScoop > 1.0) Turn("cook"); break;
                case "cook": Cooks(dt); break;
                case "drop": if (T > DROPS) Turn("fill"); break;
                case "fill":
                    if (Pours >= 0) { double had = Jars[Pours]; Jars[Pours] = Math.Min(1, had + dt * .52); if (had < 1 && Jars[Pours] >= 1) { Filled?.Invoke(Pours); Pours = -1; } } if (Pours < 0 && Empty < 0 && T > .2) Turn("cloth"); break;
                case "cloth": if (Cloths[JARS - 1] >= 0 && Tied[JARS - 1] >= 1) { Turn("done"); Ready?.Invoke(); } break;
            }
            Swims(dt); foreach (var f in Foams) if (f.St == 1 && (f.T += dt) >= LIFTS) f.St = 2;
        }
        // the jam in the pan: so high between its floor and its rim
        public double Level { get { double gone = (Jars[0] + Jars[1] + Jars[2]) / JARS; return (.10 * (St == "pour" ? 0 : 1) + .46 * Juice - .05 * Done) * (1 - .62 * gone) + .24 * Ease(Rise); } }

        void Cooks(double dt)
        {
            double vx = (Sx - lx) / Math.Max(1e-4, dt), vz = (Sz - lz) / Math.Max(1e-4, dt), fast = Math.Min(1, Hyp(vx, vz) / 1.1); Stirs += (fast - Stirs) * (1 - Math.Exp(-dt / .7)); double moment = Math.Max(-2.6, Math.Min(2.6, (Sx * vz - Sz * vx) * 1.5)); Spin += (moment - Spin) * (1 - Math.Exp(-dt * (Stirs > .15 ? .9 : .30)));
            Sugar = Math.Max(0, Sugar - dt * (.05 + .30 * Stirs)); Juice = Math.Min(1, Juice + dt * (.04 + .20 * Stirs)); bool hot = Juice > .55; if (hot) { if (quiet == 0) Boils?.Invoke(); quiet += dt; Done = Math.Min(1, Done + dt / COOKS * (.22 + .78 * Stirs)); }
            if (hot) { double before = Rise; Rise = Math.Max(0, Math.Min(1, Rise + dt * (.10 - .42 * Stirs))); if (before < 1 && Rise >= 1) { Ups++; Climbs?.Invoke(); } if (Rise >= 1) Rise = .999; }
            int now = 0; foreach (var f in Foams) if (f.St == 0) now++; if (hot && Done < .90 && now < 4 && Foams.Count < MOST && (foams += dt) > 2.1) { foams = 0; double a = dice() * 2 * Math.PI, r = .30 + .42 * dice(); Foams.Add(new Foam { X = r * Math.Cos(a), Z = r * Math.Sin(a), Wants = .17 + .05 * dice(), Turn = dice() * 6 }); }
            if (Done >= 1 && T > 6) { Rise = 0; Turn("drop"); }
        }
        void Swims(double dt)
        {
            foreach (var b in All) if (b.St == 1 && (b.T += dt) >= b.Wait + FALLS) { b.St = 2; b.T = 0; Splash?.Invoke(b.X); }
            lx = Sx; lz = Sz; double k0 = 1 - Math.Exp(-dt * 16); if (held) { Sx += (wx - Sx) * k0; Sz += (wz - Sz) * k0; } double sx = (Sx - lx) / Math.Max(1e-4, dt), sz = (Sz - lz) / Math.Max(1e-4, dt); if (St != "cook") { Spin *= Math.Exp(-dt * .5); Stirs *= Math.Exp(-dt * 2); Rise = Math.Max(0, Rise - dt * .8); }
            Angle += Spin * dt; double thin = Math.Max(.15, Juice), jolt = Juice > .55 && (St == "cook" || St == "drop") ? .55 * Math.Sqrt(dt) * (1 - .5 * Done) : 0, follow = 1 - Math.Exp(-dt * 2.6);
            foreach (var b in All)
            {
                if (b.St != 2) continue; double r2 = b.X * b.X + b.Z * b.Z, by = Spin * (1 - .45 * r2) * thin, draws = .11 * Math.Abs(Spin) * thin; b.Vx += (-b.Z * by - b.X * draws - b.Vx) * follow + jolt * (dice() - .5); b.Vz += (b.X * by - b.Z * draws - b.Vz) * follow + jolt * (dice() - .5); double dx = b.X - Sx, dz = b.Z - Sz, d = Hyp(dx, dz);
                if (St == "cook" && d < .40) { double near = (1 - d / .40) * Math.Min(1, dt * 14); b.Vx += (sx * .8 - b.Vx) * near; b.Vz += (sz * .8 - b.Vz) * near; double room = WIDE + b.R * .6; if (d < room) { double push = (room - d) / Math.Max(1e-3, d); b.X += dx * push; b.Z += dz * push; } }
                b.X += b.Vx * dt; b.Z += b.Vz * dt; double r = Hyp(b.X, b.Z), most = .985 - b.R; if (r > most) { b.X *= most / r; b.Z *= most / r; double nx = b.X / most, nz = b.Z / most, v = b.Vx * nx + b.Vz * nz; if (v > 0) { b.Vx -= v * nx; b.Vz -= v * nz; } }
            }
            for (int i = 0; i < All.Count; i++) for (int j = 0; j < i; j++) { var a = All[i]; var b = All[j]; if (a.St != 2 || b.St != 2) continue; double dx = a.X - b.X, dz = a.Z - b.Z, room = (a.R + b.R) * .92, d2 = dx * dx + dz * dz; if (d2 >= room * room || d2 < 1e-9) continue; double d = Math.Sqrt(d2), push = (room - d) / d * .42; a.X += dx * push; a.Z += dz * push; b.X -= dx * push; b.Z -= dz * push; }
            foreach (var f in Foams)
            {
                if (f.St != 0) continue; f.Size = Math.Min(f.Wants, f.Size + dt * .11); double by = Spin * .75; f.X += -f.Z * by * dt; f.Z += f.X * by * dt; f.Turn += by * dt; double dx = f.X - Sx, dz = f.Z - Sz, d = Hyp(dx, dz), room = f.Size * .8 + WIDE * .6; if (St == "cook" && d < room && d > 1e-3) { f.X += dx / d * (room - d); f.Z += dz / d * (room - d); } double r = Hyp(f.X, f.Z), most = .97 - f.Size * .8; if (r > most) { f.X *= most / r; f.Z *= most / r; }
            }
            bool boils = Juice > .55 && (St == "cook" || St == "drop"); if (boils) pops += dt * (7 - 3.5 * Done); foreach (var q in Bubbles)
            {
                if (q.Life > 0) { q.T += dt; if (q.T >= q.Life) { q.Life = 0; Pops?.Invoke(q.Size > .08); } else { double by = Spin * .8; q.X += -q.Z * by * dt; q.Z += q.X * by * dt; } }
                else if (pops >= 1) { pops -= 1; double a = dice() * 2 * Math.PI, r = .90 * Math.Sqrt(dice()); q.X = r * Math.Cos(a); q.Z = r * Math.Sin(a); q.T = 0; q.Life = .45 + .7 * dice() + .5 * Done; q.Size = .040 + .045 * dice() + .035 * Done; }
            } if (pops > 2) pops = 2;
        }

        // ---- how it looks
        static double[] Mix(double[] a, double[] b, double k) => new[] { a[0] + (b[0] - a[0]) * k, a[1] + (b[1] - a[1]) * k, a[2] + (b[2] - a[2]) * k };
        // a berry, darker and a little smaller with time
        public double[] Dye(Berry b) { var c = Mix(FRUIT[Kind], DARK[Kind], .78 * Ease(Done)); double l = .82 + .36 * b.Tone; return new[] { c[0] * l, c[1] * l, c[2] * l }; }
        public double Girth(Berry b) => b.R * (1 - .26 * Ease(Done));
        public double[] Jam => Mix(JUICE[Kind], DARK[Kind], Ease(.15 + .85 * Done)); public double[] Fresh => FRUIT[Kind]; public static double[] Of(int kind, double done) => Mix(JUICE[kind], DARK[kind], Ease(.15 + .85 * done));
        public static double[] Ribbon(int cloth) => cloth switch { 0 => new[] { .90, .84, .70 }, 1 => new[] { .95, .60, .10 }, 2 => new[] { .70, .070, .050 }, 3 => new[] { .95, .42, .28 }, 4 => new[] { .93, .78, .30 }, _ => new[] { .62, .060, .060 } };
        // foam is nearly white and takes a little of the jam's colour
        public double[] Foamy => Mix(new[] { .93, .88, .82 }, JUICE[Kind], .24);

        // ---- what is said
        public string Tells()
        {
            switch (St)
            {
                case "pour": return Poured ? "Ягоды в тазу!" : "Коснитесь корзины: ягоды в таз"; case "sugar": return Scoops == 0 ? "Теперь сахар: три совка из миски" : Scoops < SCOOPS ? "Ещё сахар: " + Scoops + " из " + SCOOPS : "Сахар засыпан, берите ложку";
                case "cook": int now = 0; foreach (var f in Foams) if (f.St == 0 && f.Size > .1) now++; if (Rise > .60) return "Поднимается! Мешайте скорее"; if (Juice < .55) return Stirs < .12 ? "Водите ложкой по кругу" : "Ягоды пускают сок"; if (now >= 3) return "Снимите пенку: коснитесь её"; if (Stirs < .12 && Done < .95) return "Мешайте, чтобы не убежало"; return Done < .35 ? "Закипает, пузырится" : Done < .70 ? "Густеет, пахнет на всю улицу" : "Совсем немного осталось";
                case "drop": return "Капля держится на ложке: готово!"; case "fill": return Jars[0] + Jars[1] + Jars[2] <= 0 ? "Подержите палец на банке" : Empty < 0 ? "Все банки полны" : Left < 2 ? "Ещё одна банка" : "Ещё " + Left + " " + Chronicle.Plur(Left, "банка", "банки", "банок"); case "cloth": return "Выберите ткань на крышки"; default: return "Три банки варенья готовы";
            }
        }
        int Left { get { int n = 0; foreach (double j in Jars) if (j < GOOD) n++; return n; } }
    }

    // what has been cooked so far: of each kind so many jars; the cloths of the last ones
    public sealed class Jambook
    {
        public readonly int[] Of = new int[Jamming.KINDS]; public int Pans, Gift; public int Jars { get { int n = 0; foreach (int k in Of) n += k; return n; } }
        public string Saved => Pans + ":" + string.Join(".", Of);
        public static Jambook Read(string s) { var b = new Jambook(); if (string.IsNullOrEmpty(s)) return b; int at = s.IndexOf(':'); if (at > 0 && int.TryParse(s.Substring(0, at), NumberStyles.Integer, CultureInfo.InvariantCulture, out int n)) b.Pans = Math.Max(0, n); var all = s.Substring(at + 1).Split('.'); for (int k = 0; k < all.Length && k < b.Of.Length; k++) if (int.TryParse(all[k], NumberStyles.Integer, CultureInfo.InvariantCulture, out int q)) b.Of[k] = Math.Max(0, q); return b; }
        // true: the first jam of this kind
        public bool Add(int kind) { bool first = Of[kind] == 0; Of[kind] += Jamming.JARS; Pans++; return first; }
    }
}
