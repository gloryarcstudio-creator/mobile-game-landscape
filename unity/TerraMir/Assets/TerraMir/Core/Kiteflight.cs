// Step U1239 «Запустить змея»: a child of the village flies the player's kite (Core/Kitecraft). The finger shows where in the sky it shall go: it flies there on its string with some weight, the nose ahead, the tail of bows behind;
// left alone it hangs in the wind. What it can do is counted once each (Kitebook): a loop, an eight, a dive … Two other children come to look on. The wind keeps its direction as long as it is up. No rewards.
using System;
using System.Collections.Generic;
using System.Globalization;

namespace TerraMir.Core
{
    // what the kites have done so far
    public sealed class Kitebook
    {
        public readonly struct Trick { public readonly string Name, How, Done; public Trick(string name, string how, string done) { Name = name; How = how; Done = done; } }
        public const int LOOP = 0, EIGHT = 1, THREE = 2, DIVE = 3, ARC = 4, CANDLE = 5, HIGHEST = 6, EVENING = 7; public const double CLOUDS = 40;      // metres
        public static readonly Trick[] TRICKS =
        {
            new Trick("Петля", "обведите пальцем круг", "Петля!"), new Trick("Восьмёрка", "нарисуйте пальцем восьмёрку", "Восьмёрка!"), new Trick("Три петли", "закрутите три петли подряд", "Три петли подряд!"), new Trick("Пике", "поднимите змея повыше, бросьте вниз и снова вверх", "Пике!"),
            new Trick("Радуга", "проведите змея дугой от края до края неба", "Радуга через всё небо!"), new Trick("Свечка", "подержите змея прямо над головой", "Свечка!"), new Trick("Под облака", "отпустите нить и поднимитесь на сорок метров", "Сорок метров: под самые облака!"), new Trick("Вечерний огонёк", "запустите змея вечером", "Вечерний огонёк на хвосте!"),
        };
        public int Bits { get; private set; } public double Best { get; private set; }
        public int Count { get { int n = 0; for (int k = 0; k < TRICKS.Length; k++) if (Has(k)) n++; return n; } }
        public bool Has(int k) => (Bits >> k & 1) != 0;
        public bool Note(int k) { if (Has(k)) return false; Bits |= 1 << k; return true; }
        public void Rose(double metres) { if (metres > Best) Best = metres; }
        public int Next() { for (int k = 0; k < TRICKS.Length; k++) if (!Has(k)) return k; return -1; }
        public string Saved => Bits.ToString(CultureInfo.InvariantCulture) + "," + Best.ToString("0.0", CultureInfo.InvariantCulture);
        public static Kitebook Read(string s) { var q = (s ?? "").Split(','); var b = new Kitebook(); if (q.Length == 2 && int.TryParse(q[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int bits) && double.TryParse(q[1], NumberStyles.Float, CultureInfo.InvariantCulture, out double best) && best >= 0 && best < 1000) { b.Bits = bits & (1 << TRICKS.Length) - 1; b.Best = best; } return b; }
    }

    public sealed class Kiteflight : ResidentScene
    {
        public const double SHORT = 3.4, LONG = 13, FIRST = 6, METRES = 3.47, LOWEST = .10, STEEPEST = 1.45, SIDE = 1.30, RISES = 3.2;      // the string, cells: shortest, longest, at first; so many metres are a cell (a grown one is 1.70 m); how low, steep and far to the side it goes, radians; so long it goes up
        public const double SIZE = 1.5;      // the kite by its model
        const double QUICK = 6.2, TURNS = 2.7, HELD = .235, AHEAD = .120, STEP = .135; const int TAIL = 12, TWINE = 16, LOOKERS = 2, AROUND = 19; const double BACK = .7, HALFEIGHT = 3.5;      // cells and radians a second; where the reel is held, in the child's own measure; the joints of the tail
        readonly Kids kids; readonly Wind wind; readonly Part frame, reel, bow, twine, lamp, ground, flame; readonly Light glow, torch; double roll, goal = FIRST, was, heads, pivot, far1, before, beforeAt = -99, slow, steepAt = -99, sank = -99, sideAt = -99, sideTop, overhead, rustles; int sideWay, turnsWay, loops; double[] aim;
        readonly double[][] tail = new double[TAIL + 1][];

        public Kids.Kid Flier { get; private set; } public readonly List<Kids.Kid> Lookers = new List<Kids.Kid>(); public Kitecraft Craft = new Kitecraft { Hue = 1, Motif = 2 }; public Kitebook Book = new Kitebook();
        public double Face { get; private set; }                                                // where the wind blows to, radians: the kite is there
        public double L { get; private set; } = FIRST; public double Goal => goal;              // the string, and how long it is going to be
        public readonly double[] P = { 0, 0, 1 }, V = { 0, 0, 0 }, Hand = new double[3], At = new double[3], Nose = new double[3], Sail = new double[16];      // from the hand to the kite, unit; its speed on the sphere, radians a second; the reel, the kite, where its nose points; the matrix of its sail
        public double[] Lens;                                                                   // where the camera is, as things are drawn: the string is as thick as it can be seen
        public Action<int, bool> Did;                                                           // a trick, and whether it is the first time
        public int Trick { get; private set; } = -1; public double TrickT { get; private set; } = 99; public double Metres => On ? Math.Max(0, At[1] - Gy) * METRES : 0;
        public double Azimuth => Wrap(Math.Atan2(P[0], P[2]) - Face); public double Steep => Math.Asin(Math.Max(-1, Math.Min(1, P[1]))); public double Speed => Math.Sqrt(V[0] * V[0] + V[1] * V[1] + V[2] * V[2]) * L; public double Roll => roll;
        public bool On => St == "on"; public bool Up => On && U >= RISES; public bool Lit { get; private set; }

        protected override string Hook => "";
        public Kiteflight(LandShape land, Lands lands, Construction sites, Folk folk, Kids kids, Wind wind) : base(land, lands, sites, folk, 1239)
        {
            this.kids = kids; this.wind = wind; frame = NewPart("own_kt_frame", 1, false); reel = NewPart("own_kt_reel", 1, true); twine = NewPart("own_fsh_line", TWINE + TAIL, false); bow = NewTinted("own_kt_bow", TAIL, false); lamp = NewPart("own_kt_lamp", 1, false, 0xffb04a); ground = NewPart("own_stl_lamp", 1, true); flame = NewPart("rs_wm_core", 1, false, 0xffd27a);
            glow = NewLight(0xffb040, false); torch = NewLight(0xffa840, false); torch.Far = 3.2; torch.Walks = true; for (int k = 0; k <= TAIL; k++) tail[k] = new double[3]; X = Z = -1e3; if (kids != null) kids.Flown = Has;
        }
        public bool Has(Kids.Kid h) => On && h != null && (h == Flier || Lookers.Contains(h));
        public string Says(Kids.Kid h) => !Has(h) ? null : h == Flier ? "запускает воздушного змея" : "смотрит, как летает змей";

        // ---- who and where
        static bool Free(Kids.Kid h) => h.B != null && !Kids.Asked(h) && !(h.St == "play" && h.Pk == Kids.PK_SCHOOL) && !(h.St == "walk" && h.Next == "play" && h.Pk == Kids.PK_SCHOOL);
        public bool Can(Kids.Kid h) => h != null && Free(h) && !lands.Hidden(land.Idx(h.B.I, h.B.J));
        // the child nobody has asked for: one who is out of doors first
        public Kids.Kid Whom() { Kids.Kid best = null; int rank = 9; foreach (var h in kids.List) { if (!Can(h)) continue; int r = kids.Idle(h) ? 0 : h.Ok ? 1 : 2; if (r < rank) { rank = r; best = h; } } return best; }
        bool Open(int i, int j, out int c) { c = -1; if (!land.Inb(i, j)) return false; c = land.Idx(i, j); return land.Bld[c] == 0 && land.Obj[c] != Flora.T_TREE && land.Obj[c] != Flora.T_ORCHARD && land.Obj[c] != Flora.T_FRUIT && !folk.Antique(c); }
        // an open meadow near the house, and from which side the wind shall blow there: nothing behind, where the eye is, and low ahead, with the village farther on
        bool Bare(double x, double z) { int i = (int)Math.Floor(x), j = (int)Math.Floor(z); if (!land.Inb(i, j)) return false; int c = land.Idx(i, j); return land.Bld[c] == 0 && land.Obj[c] == 0 && land.BridgeAt[c] == 0 && land.Rock[c] == 0 && !folk.Antique(c); }
        // the child of those who look on stands there: to the left (1) or the right of the one with the kite
        void Side(double x, double z, double face, int e, out double sx, out double sz) { double s = Math.Sin(face), c = Math.Cos(face); sx = x + c * .52 * e + s * .16; sz = z - s * .52 * e + c * .16; }
        bool Stands(double x, double z, double y) { int q = CellAt(x, z); if (land.Obj[q] != 0 || land.Rock[q] != 0) return false; for (int k = 0; k < 5; k++) { double px = x + (k == 1 ? .2 : k == 2 ? -.2 : 0), pz = z + (k == 3 ? .2 : k == 4 ? -.2 : 0); if (!folk.Walkable(CellAt(px, pz)) || Math.Abs(land.StandY(px, pz) - y) > .16) return false; } return true; }      // not at the very edge of the bank
        bool Find(Kids.Kid h)
        {
            var b = h.B; int from = land.Idx(Math.Min(land.W - 1, b.I + 1), Math.Min(land.H - 1, b.J + 2)), i0 = b.I + 1, j0 = b.J + 1; double best = -1e9; var ways = new Dictionary<int, bool>();
            for (int j = Math.Max(1, j0 - AROUND); j <= Math.Min(land.H - 2, j0 + AROUND); j++) for (int i = Math.Max(1, i0 - AROUND); i <= Math.Min(land.W - 2, i0 + AROUND); i++)
            {
                int c = land.Idx(i, j); double far = Hyp(i + .5 - i0, j + .5 - j0); if (far > AROUND || far < 2.2 || land.Obj[c] != 0 || land.Bld[c] != 0 || land.Path[c] != 0 || land.Rock[c] != 0 || land.BridgeAt[c] != 0 || lands.Hidden(c) || !folk.Walkable(c) || land.Drowned(c) || land.StairCell[c] != 0) continue; bool free = true; for (int q = -1; q <= 1 && free; q++) for (int p = -1; p <= 1 && free; p++) free = Open(i + p, j + q, out _); if (!free) continue;
                double y = land.StandY(i + .5, j + .5); for (int k = 0; k < 16; k++)
                {
                    double a = k * Math.PI / 8, s = Math.Sin(a), q = Math.Cos(a), score = -.07 * far - (y < LandShape.WATER + .42 ? .6 : 0); for (double d = .3; d <= 2.9; d += .65) foreach (double w in new[] { -.65, 0, .65 }) if (!Bare(i + .5 - s * d + q * w, j + .5 - q * d - s * w)) score -= w == 0 ? 1.6 : .8; for (double d = .8; d <= 3.3 && free; d += .5) { if (!Open((int)Math.Floor(i + .5 - s * d), (int)Math.Floor(j + .5 - q * d), out int o) || land.StandY(i + .5 - s * d, j + .5 - q * d) > y + .5) free = false; else if (land.Obj[o] != 0) score -= .25; } if (!free) { free = true; continue; }
                    foreach (double w in new[] { -.70, -.35, 0, .35, .70 }) for (double d = 1.2; d <= 7; d += .8) { double over = Top(i + .5 + Math.Sin(a + w) * d, j + .5 + Math.Cos(a + w) * d) - y - .15 - .50 * d; if (over > 0) score -= Math.Min(1, .35 + over) * (Math.Abs(w) < .4 ? .9 : .5); }      // the string goes up over what stands there
                    foreach (double w in new[] { -.9, .9, -1.7, 1.7, -2.5, 2.5 }) for (double d = -1.6 + Math.Abs(w) * .5; d <= 3.4; d += .8) { double x = i + .5 + s * d + q * w, z = j + .5 + q * d - s * w; if (!Open((int)Math.Floor(x), (int)Math.Floor(z), out int o) && o >= 0) score -= d < 1.5 ? .45 : .22; else if (land.StandY(x, z) > y + .45) score -= .25; } foreach (int e in new[] { -1, 1 }) { Side(i + .5, j + .5, a, e, out double x, out double z); if (Stands(x, z, y)) score += 1; } for (int q1 = -2; q1 <= 2; q1++) for (int p = -2; p <= 2; p++) if (Bare(i + .5 + p, j + .5 + q1) && Math.Abs(land.StandY(i + .5 + p, j + .5 + q1) - y) < .25) score += .07;
                    int homes = 0, last = -1; foreach (double w in new[] { -.55, -.28, 0, .28, .55 }) for (double d = 6; d <= 15; d += 1) { int p = (int)Math.Floor(i + .5 + Math.Sin(a + w) * d), r = (int)Math.Floor(j + .5 + Math.Cos(a + w) * d); if (!land.Inb(p, r)) continue; int o = land.Idx(p, r); if (lands.Hidden(o)) score -= .10; else if (land.Bld[o] != 0 && land.Bld[o] != last) { last = land.Bld[o]; homes++; } } score += Math.Min(homes, 9) * .28;
                    if (score <= best) continue; if (!ways.TryGetValue(c, out bool there)) ways[c] = there = !folk.CutOff(from, c); if (!there) break; best = score; C = c; Face = a;
                }
            }
            return best > -1e8;
        }
        public bool Begin(Kids.Kid h)
        {
            if (On) End(); h ??= Whom(); if (!Can(h) || !Find(h)) { C = -1; return false; } Flier = h; St = "on"; U = 0; X = C % land.W + .5; Z = C / land.W + .5; Gy = land.StandY(X, Z); wind.A = wind.Ta = Face; wind.S = Math.Max(wind.S, .55); wind.Ts = .7;
            L = 1.1; goal = FIRST; roll = 0; aim = null; V[0] = V[1] = V[2] = 0; Point(0, .22, P); was = 0; Straight(); steepAt = sank = sideAt = -99; overhead = 0; Trick = -1; TrickT = 99; Lit = EveNow > .30; Lookers.Clear(); Sets(h, X, Z);
            foreach (var o in kids.List) { if (Lookers.Count == LOOKERS) break; if (o == h || !Free(o) || !kids.Idle(o) && !Lit || Hyp(o.B.I + 1 - X, o.B.J + 1 - Z) > 18) continue; int e = Lookers.Count == 0 ? 1 : -1; Side(X, Z, Face, e, out double x, out double z); if (!Stands(x, z, Gy)) { Side(X, Z, Face, e = -e, out x, out z); if (Lookers.Count > 0 || !Stands(x, z, Gy)) continue; } Lookers.Add(o); Sets(o, x, z); }
            Hands(); for (int k = 0; k <= TAIL; k++) for (int q = 0; q < 3; q++) tail[k][q] = At[q] + (q == 1 ? -.01 * k : 0); Pose(0); return true;
        }
        void Sets(Kids.Kid h, double x, double z) { h.Ok = true; h.St = Kids.GUEST; h.Next = null; h.Path = null; h.Play = -1; h.X = x; h.Z = z; h.Grow = 1; h.Hop = 0; h.Rot = Face; }
        public void End() { if (!On) return; St = "off"; if (Flier != null) Flier.Hop = 0; foreach (var h in Lookers) h.Hop = 0; Flier = null; Lookers.Clear(); Hide(); glow.On = torch.On = false; X = Z = -1e3; C = -1; aim = null; }

        // ---- the player
        // the finger is there, seen from the hand; null: it is lifted
        public void Steer(double[] to) { if (to == null) { aim = null; return; } double l = Math.Sqrt(to[0] * to[0] + to[1] * to[1] + to[2] * to[2]); if (l < 1e-6) return; aim = new double[3]; Point(Math.Max(-SIDE, Math.Min(SIDE, Wrap(Math.Atan2(to[0], to[2]) - Face))), Math.Max(LOWEST, Math.Min(STEEPEST, Math.Asin(to[1] / l))), aim); }
        public bool Longer(int way) { double to = Math.Max(SHORT, Math.Min(LONG, goal + way * 2.4)); if (Math.Abs(to - goal) < .01) return false; goal = to; return true; }
        // the way in the sky: so far to the left of the wind, seen from the hand with the face to the kite, and so steeply up
        void Point(double side, double steep, double[] to) { double c = Math.Cos(steep); to[0] = Math.Sin(Face + side) * c; to[1] = Math.Sin(steep); to[2] = Math.Cos(Face + side) * c; }
        static double Dot(double[] a, double[] b) => a[0] * b[0] + a[1] * b[1] + a[2] * b[2];

        public override void Update(double dt, double t)
        {
            Hide(); glow.On = torch.On = false; if (!On) return; if (Flier.B == null || !Flier.Ok || !kids.List.Contains(Flier) || land.Obj[C] != 0 || land.Bld[C] != 0) { End(); return; } dt = Math.Min(dt, .1); U += dt; TrickT += dt; wind.Ta = Face; wind.Ts = .7; wind.T = Math.Max(wind.T, 5); Lookers.RemoveAll(h => h.B == null || !kids.List.Contains(h));
            bool rises = U < RISES; L += (goal - L) * (1 - Math.Exp(-dt * (rises ? 1.1 : 1.5))); var to = new double[3]; if (aim != null && U > RISES * .5) for (int q = 0; q < 3; q++) to[q] = aim[q]; else Point(Reduced ? 0 : .16 * Math.Sin(t * .55) + .05 * Math.Sin(t * 1.31), (rises ? .22 + .70 * SStep(0, RISES, U) : .92) + (Reduced ? 0 : .05 * Math.Sin(t * .83 + 1)), to);
            // towards the finger with some weight: the speed goes after the one that is wanted
            double d = Dot(to, P), off = Math.Acos(Math.Max(-1, Math.Min(1, d))), most = Math.Min(TURNS, QUICK / L), want = Math.Min(most, off * (aim != null ? 4.2 : 1.1)); var w = new double[3]; for (int q = 0; q < 3; q++) w[q] = to[q] - P[q] * d; double l = Math.Sqrt(Dot(w, w)); double ease = 1 - Math.Exp(-dt * (aim != null ? 7.5 : 2.6));
            for (int q = 0; q < 3; q++) V[q] += ((l > 1e-6 ? w[q] / l * want : 0) - V[q]) * ease; for (int q = 0; q < 3; q++) P[q] += V[q] * dt; l = Math.Sqrt(Dot(P, P)); for (int q = 0; q < 3; q++) P[q] /= l; d = Dot(V, P); for (int q = 0; q < 3; q++) V[q] -= P[q] * d;
            Hands(); double floor = Floor(At[0], At[2]); if (At[1] < floor) { double steep = Math.Asin(Math.Min(.99, (floor - Hand[1]) / L)), side = Azimuth; Point(side, Math.Max(Steep, Steep + (steep - Steep) * Math.Min(1, dt * 14)), P); if (V[1] < 0) V[1] *= 1 - Math.Min(1, dt * 10); Hands(); }
            Turns(dt); Pose(t); Trails(dt, t); Children(dt, t); Tricks(dt); Shows(dt, t);
            if (Speed > 2.6 && U > rustles) { rustles = U + .19; Press(Sound.Feel.Cell); Hiss(900 + 260 * Speed, 700 + 180 * Speed, .24, Math.Min(.035, .006 * Speed), .8); }
        }
        // how high what stands there is
        double Top(double x, double z) { int i = (int)Math.Floor(x), j = (int)Math.Floor(z); if (!land.Inb(i, j)) return 0; int c = land.Idx(i, j); return land.StandY(x, z) + (land.Bld[c] != 0 ? 1.5 : land.Obj[c] == Flora.T_TREE ? 1.5 : land.Obj[c] != 0 ? .7 : 0); }
        // so high the kite stays over what stands below it
        double Floor(double x, double z) { int c = CellAt(x, z); double y = Math.Max(Gy, land.StandY(x, z)); return y + (land.Bld[c] != 0 ? 1.9 : land.Obj[c] == Flora.T_TREE ? 1.7 : land.Obj[c] != 0 ? .9 : .55); }
        void Hands()
        {
            double x = X + TerraMath.Wdx(X, Z), z = Z + TerraMath.Wdz(X, Z), r = Flier.Rot, high = HELD + .05 * Math.Max(0, Steep - .6), k = Gathering.CHILD; Hand[0] = x + Math.Sin(r) * AHEAD * k; Hand[1] = Gy + Flier.Hop + high * k; Hand[2] = z + Math.Cos(r) * AHEAD * k; for (int q = 0; q < 3; q++) At[q] = Hand[q] + P[q] * L;
        }
        // the frame of the sky where the kite is: up, and towards the left of who looks at it
        void Sky(out double[] up, out double[] left) { double c = Math.Sqrt(Math.Max(1e-6, P[0] * P[0] + P[2] * P[2])); left = new[] { P[2] / c, 0, -P[0] / c }; up = new[] { -P[1] * P[0] / c, c, -P[1] * P[2] / c }; }
        void Turns(double dt)
        {
            Sky(out var up, out var left); double speed = Speed, way = Math.Atan2(Dot(V, left), Dot(V, up)); double to = speed > .9 ? way : .30 * Math.Max(-1, Math.Min(1, Dot(V, left) * L)); roll = Wrap(roll + Wrap(to - roll) * (1 - Math.Exp(-dt * (speed > .9 ? 5 + 2 * speed : 3.2))));
            if (speed <= 1.1) { slow += dt; if (slow > .7) Straight(); return; } slow = 0; double step = Wrap(way - was); was = way; if (Math.Abs(step) > 1.6) return; heads += step;
            if (turnsWay == 0) turnsWay = heads >= pivot ? 1 : -1; if ((heads - far1) * turnsWay > 0) far1 = heads; else if ((far1 - heads) * turnsWay > BACK) { before = Math.Abs(far1 - pivot); beforeAt = U; pivot = far1; far1 = heads; turnsWay = -turnsWay; loops = 0; }      // it turns the other way now
        }
        // the turning is counted anew: heads, all of it; pivot, where it began to turn this way; far1, the farthest since; before, how far it had turned the other way
        void Straight() { pivot = far1 = heads = 0; before = 0; beforeAt = -99; turnsWay = loops = 0; slow = 0; }
        // the sail faces the hand, its nose where it flies
        void Pose(double t)
        {
            Sky(out var up, out var left); double a = roll + (Reduced ? 0 : .05 * Math.Sin(t * 2.3) + .03 * Math.Sin(t * 5.1)), c = Math.Cos(a), s = Math.Sin(a); for (int q = 0; q < 3; q++) Nose[q] = up[q] * c + left[q] * s; var x = new[] { Nose[1] * -P[2] + Nose[2] * P[1], Nose[2] * -P[0] + Nose[0] * P[2], Nose[0] * -P[1] + Nose[1] * P[0] };
            double grow = SIZE * Math.Min(1, .5 + .5 * U / .6); for (int q = 0; q < 3; q++) { Sail[q] = x[q] * grow; Sail[4 + q] = Nose[q] * grow; Sail[8 + q] = -P[q] * grow; Sail[12 + q] = At[q]; } Sail[3] = Sail[7] = Sail[11] = 0; Sail[15] = 1;
        }
        double[] On3(double y, double z) { y *= SIZE; z *= SIZE; return new[] { At[0] + Nose[0] * y - P[0] * z, At[1] + Nose[1] * y - P[1] * z, At[2] + Nose[2] * y - P[2] * z }; }      // a point of the sail's middle line
        void Trails(double dt, double t)
        {
            var foot = On3(Kitecraft.FOOT - .01, 0); int n = Math.Max(1, (int)Math.Ceiling(dt / .034)); double h = dt / n, sx = Math.Sin(Face), sz = Math.Cos(Face); for (int e = 0; e < n; e++)
            {
                for (int q = 0; q < 3; q++) tail[0][q] = foot[q]; for (int k = 1; k <= TAIL; k++)
                {
                    var p = tail[k]; var o = tail[k - 1]; double f = Reduced ? 0 : Math.Sin(t * 5.2 - k * .75) * .30; p[0] += (sx * 1.0 + sz * f) * h; p[1] -= (.95 + (k == TAIL && Lit ? .5 : 0)) * h; p[2] += (sz * 1.0 - sx * f) * h; double dx = p[0] - o[0], dy = p[1] - o[1], dz = p[2] - o[2], l = Math.Sqrt(dx * dx + dy * dy + dz * dz); if (l < 1e-6) { dy = -1; l = 1; } p[0] = o[0] + dx / l * STEP; p[1] = o[1] + dy / l * STEP; p[2] = o[2] + dz / l * STEP;
                }
            }
        }
        void Children(double dt, double t)
        {
            double to = Face + Azimuth * .8, cheer = TrickT < 2.2 ? 1 : 0; Flier.Rot = Wrap(Flier.Rot + Wrap(to - Flier.Rot) * Math.Min(1, dt * 3.5)); Flier.Hop = Reduced ? 0 : U < RISES ? Math.Abs(Math.Sin(t * 11)) * .035 : cheer * Math.Abs(Math.Sin(t * 7)) * .05; Flier.St = Kids.GUEST;
            foreach (var h in Lookers) { h.St = Kids.GUEST; double x = h.X + h.Wx, z = h.Z + h.Wz, a = Math.Atan2(At[0] - x, At[2] - z); h.Rot = Wrap(h.Rot + Wrap(a - h.Rot) * Math.Min(1, dt * 3)); h.Hop = Reduced ? 0 : cheer > 0 ? Math.Abs(Math.Sin(t * 7.5 + h.Ph)) * .08 : Math.Sin(t * .6 + h.Ph) > .7 ? Math.Abs(Math.Sin(t * 6 + h.Ph)) * .05 : 0; }
        }
        public void Pose(Kids.Kid h, ref Figure.Stance stance, ref Figure.Hands hands) { stance = Figure.Stance.Stand; hands = h == Flier ? Figure.Hands.Hold : TrickT < 2.2 ? Figure.Hands.Up : Math.Sin(U * .35 + h.Ph) > .55 ? Figure.Hands.Wave : Figure.Hands.Down; }
        public void Grasp(Kids.Kid h, out Grips.At? right, out Grips.At? left) { right = left = null; if (h != Flier) return; double y = HELD + .05 * Math.Max(0, Steep - .6), g = .034 / Gathering.CHILD; right = new Grips.At(-g, y, AHEAD); left = new Grips.At(g, y, AHEAD); }

        // ---- what it has done
        void Make(int k) { bool first = Book.Note(k); Trick = k; TrickT = 0; Did?.Invoke(k, first); }
        void Tricks(double dt)
        {
            if (!Up) { Straight(); return; } Book.Rose(Metres); double steep = Steep, side = Azimuth;
            double turned = Math.Abs(far1 - pivot); int n = (int)(turned / (2 * Math.PI * .94)); if (before > HALFEIGHT && turned > HALFEIGHT && U - beforeAt < 6) { before = 0; Make(Kitebook.EIGHT); } if (n > loops) { loops = n; Make(n % 3 == 0 ? Kitebook.THREE : Kitebook.LOOP); }
            if (steep > .80) { if (U - sank < 3.5) { sank = -99; Make(Kitebook.DIVE); } steepAt = U; } else if (steep < .36 && U - steepAt < 1.5) { sank = U; steepAt = -99; }
            if (Math.Abs(side) > .85) { int e = side > 0 ? 1 : -1; if (sideWay == -e && U - sideAt < 3.6 && sideTop > .72) { sideAt = -99; Make(Kitebook.ARC); } sideWay = e; sideAt = U; sideTop = 0; } else sideTop = Math.Max(sideTop, steep);
            if (steep > 1.27) { double b = overhead; overhead += dt; if (b < 2.2 && overhead >= 2.2) Make(Kitebook.CANDLE); } else overhead = Math.Max(0, overhead - dt * 2);
            if (Metres >= Kitebook.CLOUDS && !Book.Has(Kitebook.HIGHEST)) Make(Kitebook.HIGHEST); if (Lit && U > RISES + 2 && !Book.Has(Kitebook.EVENING)) Make(Kitebook.EVENING);
        }

        // ---- what is drawn
        double Thick(double x, double y, double z) { if (Lens == null) return 1; double dx = x - Lens[0], dy = y - Lens[1], dz = z - Lens[2]; return .55 + .72 * Math.Sqrt(dx * dx + dy * dy + dz * dz); }
        static void Between(double[] a, double[] b, double thick, double[] m)
        {
            double x = b[0] - a[0], y = b[1] - a[1], z = b[2] - a[2], l = Math.Max(1e-5, Math.Sqrt(x * x + y * y + z * z)); double rx = z, rz = -x, r = Math.Sqrt(rx * rx + rz * rz); if (r < 1e-6) { rx = 1; rz = 0; r = 1; } rx /= r; rz /= r; double ux = y / l * rz, uy = (z * rx - x * rz) / l, uz = -y / l * rx;
            m[0] = rx * thick; m[1] = 0; m[2] = rz * thick; m[3] = 0; m[4] = ux * thick; m[5] = uy * thick; m[6] = uz * thick; m[7] = 0; m[8] = x; m[9] = y; m[10] = z; m[11] = 0; m[12] = a[0]; m[13] = a[1]; m[14] = a[2]; m[15] = 1;
        }
        void Shows(double dt, double t)
        {
            Array.Copy(Sail, frame.Next(), 16); M4.Yxz(Hand[0], Hand[1], Hand[2], 0, Flier.Rot, 0, 1, reel.Next()); var end = On3(Kitecraft.KNOTY, Kitecraft.KNOT); double sag = L * .05 / (1 + Speed * .5); var a = new[] { Hand[0], Hand[1], Hand[2] }; for (int k = 1; k <= TWINE; k++) { double u = k / (double)TWINE; u = u * (.55 + .45 * u); var b = new[] { Hand[0] + (end[0] - Hand[0]) * u, Hand[1] + (end[1] - Hand[1]) * u - sag * 4 * u * (1 - u), Hand[2] + (end[2] - Hand[2]) * u }; Between(a, b, Thick((a[0] + b[0]) / 2, (a[1] + b[1]) / 2, (a[2] + b[2]) / 2), twine.Next()); a = b; }
            var dye = Kitecraft.DYES[Craft.Hue]; double[] one = Evening.Lin(dye.A), two = Evening.Lin(dye.B); for (int k = 1; k <= TAIL; k++)
            {
                var p = tail[k]; var o = tail[k - 1]; Between(o, p, Thick(p[0], p[1], p[2]), twine.Next()); if (k % 2 == 1 || k == TAIL && Lit) continue; double dx = p[0] - o[0], dy = p[1] - o[1], dz = p[2] - o[2]; double yaw = Lens == null ? Face + Math.PI : Math.Atan2(Lens[0] - p[0], Lens[2] - p[2]), lean = Math.Atan2(dx * Math.Cos(yaw) - dz * Math.Sin(yaw), -dy); bow.In(k % 4 == 0 ? one : two); M4.Yxz(p[0], p[1], p[2], 0, yaw + (Reduced ? 0 : .5 * Math.Sin(t * 4 + k)), lean, 2.0 - .05 * k, bow.Next());
            }
            double e = Evening.Sstep(.30, .55, EveNow); if (!Lit || e <= 0) return; var q = tail[TAIL]; M4.Yxz(q[0], q[1], q[2], 0, t * .3, .1 * Math.Sin(t * 2.1), 1.7, lamp.Next()); glow.On = true; glow.X = q[0]; glow.Y = q[1] - .08; glow.Z = q[2]; glow.Size = 3.4; glow.Alpha = .80 * e;
            double s = Math.Sin(Face), c = Math.Cos(Face), lx = X + c * .30 - s * .10, lz = Z - s * .30 - c * .10, ly = land.StandY(lx, lz) + .17; lx += TerraMath.Wdx(lx, lz); lz += TerraMath.Wdz(lx, lz); var m = M4.Yxz(lx, ly, lz, 0, Face + .3, 0, 1.1, ground.Next()); flame.Add(m); torch.On = true; torch.X = lx; torch.Y = ly - .06; torch.Z = lz; torch.Size = .6; torch.Alpha = .40 * e; torch.Power = 1.3 * e;
        }

        // ---- the picture: where the eye is, and where it looks: target x, y, z, distance, pitch (from above), yaw, field of view in degrees, near distance (CameraRig.Glass). above: from over the kite down on the village
        public void Eye(bool above, double[] g)
        {
            double az = Azimuth, steep = Steep; if (above)
            {
                double yaw = Face + az + Math.PI, pitch = Math.Max(.34, Math.Min(.95, .20 + steep * .52)), far = 2.9, off = 1.15; g[0] = At[0] - Math.Cos(yaw) * off; g[1] = At[1] - .36; g[2] = At[2] + Math.Sin(yaw) * off; g[3] = far; g[4] = pitch; g[5] = yaw; g[6] = 62; g[7] = far - .15; return;
            }
            double back = 1.75 + .05 * L, high = .56, x0 = Hand[0] - Math.Sin(Face + az * .30) * back, z0 = Hand[2] - Math.Cos(Face + az * .30) * back, y0 = Math.Max(Gy + high, land.StandY(x0, z0) + .45), dx = At[0] - x0, dy = At[1] - y0, dz = At[2] - z0, flat = Hyp(dx, dz), e1 = Math.Atan2(dy, flat), e0 = Math.Atan2(Gy - y0, back), way = Math.Atan2(dx, dz), look = Face + Wrap(way - Face) * .72, most = 68 * Math.PI / 180, need = Math.Max(44 * Math.PI / 180, e1 - e0 + .34), mid = need > most ? e1 + .17 - most / 2 : (e0 + e1) / 2 + .02; need = Math.Min(most, need);
            const double D = 4; double cm = Math.Cos(mid); g[0] = x0 + Math.Sin(look) * cm * D; g[1] = y0 + Math.Sin(mid) * D; g[2] = z0 + Math.Cos(look) * cm * D; g[3] = D; g[4] = -mid; g[5] = look; g[6] = need * 180 / Math.PI; g[7] = D - .12;
        }
        // where a ray of the finger meets the sky the kite can be in, seen from the hand; of two places the one nearer to the kite
        public double[] Meets(double ox, double oy, double oz, double dx, double dy, double dz)
        {
            double l = Math.Sqrt(dx * dx + dy * dy + dz * dz); dx /= l; dy /= l; dz /= l; double x = ox - Hand[0], y = oy - Hand[1], z = oz - Hand[2], b = x * dx + y * dy + z * dz, c = x * x + y * y + z * z - L * L, h = b * b - c; double[] On(double s) => new[] { x + dx * s, y + dy * s, z + dz * s }; if (h <= 0) return On(Math.Max(.01, -b)); double r = Math.Sqrt(h); double[] p = -b - r > 0 ? On(-b - r) : null, q = On(Math.Max(.01, -b + r)); return p == null || Dot(q, P) >= Dot(p, P) ? q : p;
        }
    }
}
