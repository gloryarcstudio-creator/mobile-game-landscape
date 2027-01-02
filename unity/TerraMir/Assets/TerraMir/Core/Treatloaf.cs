// Step U1243: the player's own loaf (Core/Ownbread) as a treat. It is carried from the bakery to a household and stands on its table; it is cut, whoever sits there eats of it, and piece by piece it grows less until only crumbs are left
// on the board. Here: what the house remembers of it, how much is left after so long, the loaf with a part cut out and the piece in the hand, where it stands.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace TerraMir.Core
{
    public sealed partial class Treatloaf
    {
        public const int PIECES = 8; public const double LASTS = 86400, GATHER = 150;      // the board stays for a day; so long after it was brought all of them keep to the table
        static readonly double[] CUT = { 7, 30, 75, 2 * 3600, 4 * 3600, 6.5 * 3600, 9 * 3600, 12 * 3600 };      // when each piece goes: the first of them while one looks on
        public Ownbread Bread; public long Since;

        public static string Of(Ownbread b, long now) => b == null ? null : b.Saved + "@" + now.ToString(CultureInfo.InvariantCulture);
        public static Treatloaf Read(string s)
        {
            if (string.IsNullOrEmpty(s)) return null; int at = s.IndexOf('@'); if (at <= 0 || !long.TryParse(s.Substring(at + 1), NumberStyles.None, CultureInfo.InvariantCulture, out long since)) return null; if (s.StartsWith(JAM, StringComparison.Ordinal)) return int.TryParse(s.Substring(JAM.Length, at - JAM.Length), NumberStyles.None, CultureInfo.InvariantCulture, out int jam) && jam < Jamming.KINDS ? new Treatloaf { Jam = jam, Since = since } : null; /* step U1267 */ if (s.StartsWith(HONEY, StringComparison.Ordinal)) return int.TryParse(s.Substring(HONEY.Length, at - HONEY.Length), NumberStyles.None, CultureInfo.InvariantCulture, out int comb) && comb < Honeying.KINDS ? new Treatloaf { Honey = comb, Since = since } : null; /* step U1274 */ if (!(Ownbread.Read(s.Substring(0, at)) is Ownbread b)) return null; return new Treatloaf { Bread = b, Since = since };
        }
        public int Gone(long now) { double t = now - Since; int n = 0; while (n < PIECES && t >= CUT[n]) n++; return n; }
        public bool Over(long now) => now - Since > LASTS; public bool Fresh(long now) => now - Since < GATHER;

        // ---- in words
        public static readonly string[] WHOM = { "каравай", "пирог", "калач" };      // whom they eat, and how it is called
        public string Which => WHOM[(int)Bread.Kind];
        public static string Left(int pieces) => pieces == 1 ? "1 кусок" : pieces < 5 ? pieces + " куска" : pieces + " кусков";
        public string Told(long now) { int left = PIECES - Gone(now); return left == PIECES ? Sweet || Golden ? "Открыли вашу баночку, сейчас попробуют" : "Ещё тёплый, сейчас разрежут" : left > 0 ? "Угощение от вас. " + (Sweet && left == 1 ? "Осталась " : Golden && left == 1 ? "Остался " : "Осталось ") + Bits(left) : Sweet ? "Съели до последней ложечки!" : "Съели до последней крошки!"; }
        static readonly string[] THANKS = { "Как пахнет! Садитесь с нами к столу", "Какая красота, резать жалко", "Ещё тёплый! Вот спасибо", "Такого хлеба мы ещё не ели" }, PALE = { "Мягкий, как облако! Спасибо", "Нежный какой! Спасибо" }, DARK = { "С хрустящей корочкой, как мы любим", "Корочку чур мне! Спасибо" };
        public static string Thanks(Ownbread b, int which) { which = Math.Abs(which); var of = b.Done == 3 ? DARK : b.Done == 0 ? PALE : b.Done == 2 ? THANKS : null; return of == null ? which % 2 == 0 ? PALE[1] : THANKS[which / 2 % THANKS.Length] : of[which % of.Length]; }
    }

    public static partial class Rooms
    {
        // before the samovar, on the runner of the tea table: the foot of the board it lies on
        public static bool Tabled(Plan p) => p != null && p.Lived && !p.Small;
        public static double[] Treatplace(Plan p) => new[] { TableU(p), Teatime.CLOTH + .0026, TableW(p) + .0915 };
    }

    // ---- at home
    public sealed partial class HouseLife
    {
        public Treatloaf Treat { get; private set; } public int Eaten { get; private set; } public bool Gathers { get; private set; }      // Eaten: how many pieces are gone; Gathers: it was just brought, they keep to the table
        public const string TREATED = "treat"; readonly List<Spot> behind = new List<Spot>();
        public void Serve(Treatloaf t, int gone, bool fresh)
        {
            if (!P.Lived || P.Small) return; bool news = t != null && fresh && !Gathers; Treat = t; Eaten = gone; Gathers = t != null && fresh && gone < Treatloaf.PIECES;
            if (Gathers && behind.Count == 0) foreach (int s in new[] { 1, -1 }) { double u = Rooms.TableU(P) + s * .118; var by = new Spot { Place = TREATED, U = u, W = Aisle, FromU = u, FromW = Aisle, Rot = -s * .30, Stance = Figure.Stance.Stand, Hands = Figure.Hands.Down, Child = true, Grown = true, Beat = 9 }; behind.Add(by); Spots.Add(by); }
            if (!Gathers && behind.Count > 0) { foreach (var by in behind) { Spots.Remove(by); foreach (var o in List) if (o.At == by) o.Stays = 0; } behind.Clear(); }
            if (news) foreach (var o in List) if (o.At != null && o.At.Place != "tea" && o.At.Place != TREATED && !o.At.Sleeps) o.Stays = Math.Min(o.Stays, .5 + rnd.NextDouble());
        }
        // the places where the treat is
        List<Spot> Treats(List<Spot> free) { if (!Gathers) return null; var at = free.FindAll(s => s.Place == "tea"); if (at.Count == 0) at = free.FindAll(s => s.Place == TREATED); return at.Count > 0 ? at : null; }
        public bool Eats(One o) => Treat != null && Eaten > 0 && Eaten < Treatloaf.PIECES && o.Settled && o.At != null && (o.At.Place == "tea" && !Reads(o) && !Knits(o) || o.At.Place == TREATED);
        // a piece in both hands, up to the mouth now and then
        bool Nibbles(One o, double t, out Grips.At right, out Grips.At left) { double w = t * .8 + List.IndexOf(o) * 1.9, up = Math.Max(0, Math.Sin(w)) * .5 + .5 * Math.Max(0, Math.Sin(w + .3)), y = .222 + (Handwork.MOUTH_Y - .242) * up, z = .124 - .006 * up; right = new Grips.At(-.019, y, z); left = new Grips.At(.019, y, z); return true; }
        void Relish(One o)
        {
            if (Treat == null || Eaten >= Treatloaf.PIECES || !o.Settled || o.At == null || o.At.Place != "tea" && o.At.Place != TREATED || Reads(o) || Knits(o)) return; if (Eats(o)) { bool eats = (List.IndexOf(o) + Eaten) % 2 == 0; o.Does = Treat.Golden ? eats ? "ест пряник с вашим мёдом" : "хвалит ваш мёд" : Treat.Sweet ? eats ? "ест оладьи с вашим вареньем" : "хвалит ваше варенье" : (eats ? "ест ваш " : "хвалит ваш ") + Treat.Which; if (o.Greets <= 0) o.Hands = Figure.Hands.Hold; } else if (Treat.Golden) o.Does = o.At.Place == "tea" ? "открывает ваш мёд" : "ждёт первый пряник"; else if (Treat.Sweet) o.Does = o.At.Place == "tea" ? "открывает ваше варенье" : "ждёт первую оладью"; else o.Does = o.At.Place == "tea" ? "любуется вашим " + (Treat.Bread.Kind == Ownbread.Base.Pie ? "пирогом" : Treat.Bread.Kind == Ownbread.Base.Loaf ? "караваем" : "калачом") : "ждёт первый кусочек";
        }
    }

    public static partial class Herds
    {
        // what lies between two angles of a whole loaf (from its front, to the right), its cut sides closed; the ornaments there stay whole
        public static void Otpart(Sculpt m, Ownbread b, double from, double to)
        {
            List<double> pos = new List<double>(), nor = new List<double>(), col = new List<double>(); var tri = new List<int>(); Obbase(new Sculpt(pos, nor, col, tri), b.Kind, b.Baked); double wide = to - from; bool all = wide > 2 * Math.PI - 1e-6; double sf = Math.Sin(from), cf = Math.Cos(from), st = Math.Sin(to), ct = Math.Cos(to);
            double[] At(int k) => new[] { pos[k * 3], pos[k * 3 + 1], pos[k * 3 + 2], nor[k * 3], nor[k * 3 + 1], nor[k * 3 + 2], col[k * 3], col[k * 3 + 1], col[k * 3 + 2] }; double After(double[] p) => p[0] * cf - p[2] * sf; double Before(double[] p) => p[2] * st - p[0] * ct;
            void Put(List<double[]> q) { if (q.Count < 3) return; int f = m.Count; foreach (var p in q) m.Corner(C(p[0], p[1], p[2]), C(p[3], p[4], p[5]), C(p[6], p[7], p[8])); for (int k = 1; k + 1 < q.Count; k++) m.Face(f, f + k, f + k + 1); }
            List<double[]> Cut(List<double[]> q, Func<double[], double> side) { var r = new List<double[]>(); for (int k = 0; k < q.Count; k++) { double[] a = q[k], c = q[(k + 1) % q.Count]; double x = side(a), y = side(c); if (x >= 0) r.Add(a); if (x >= 0 != y >= 0) { double t = x / (x - y); var o = new double[9]; for (int i = 0; i < 9; i++) o[i] = a[i] + (c[i] - a[i]) * t; r.Add(o); } } return r; }
            for (int k = 0; k < tri.Count; k += 3)
            {
                var q = new List<double[]> { At(tri[k]), At(tri[k + 1]), At(tri[k + 2]) }; if (all) { Put(q); continue; } if (wide <= Math.PI) { Put(Cut(Cut(q, After), Before)); continue; } Put(Cut(q, After)); Put(Cut(Cut(q, p => -After(p)), Before));
            }
            if (!all) { Otside(m, b, from, -1); Otside(m, b, to, 1); }
            var at = new double[16]; foreach (var o in b.Rounds) for (int k = 0; k < o.N; k++)
            {
                b.Stand(o, k, at); if (o.N > 1 && !all) { double a = (o.A + 2 * Math.PI * k / o.N - from) % (2 * Math.PI); if (a < 0) a += 2 * Math.PI; double room = Math.Min(.30, .0045 / Math.Max(.008, o.R)); if (a < room || a > wide - room) continue; } else if (o.N == 1 && wide < Math.PI - .01) continue;
                int first = m.Count, face = m.Tri.Count; Obbit(m, (int)o.What, b.Baked * OBSLOW); for (int q = first; q < m.Count; q++) { double x = m.Pos[q * 3], y = m.Pos[q * 3 + 1], z = m.Pos[q * 3 + 2], nx = m.Nor[q * 3], ny = m.Nor[q * 3 + 1], nz = m.Nor[q * 3 + 2]; for (int i = 0; i < 3; i++) { m.Pos[q * 3 + i] = at[i] * x + at[4 + i] * y + at[8 + i] * z + at[12 + i]; m.Nor[q * 3 + i] = at[i] * nx + at[4 + i] * ny + at[8 + i] * nz; } }
            }
        }
        // one cut side: soft crumb in a thin crust, in a pie the berries
        static void Otside(Sculpt m, Ownbread b, double a, int way)
        {
            double s = Math.Sin(a), c = Math.Cos(a); var n = C(way * c, 0, -way * s); double[] crust = Lit(Obcrust(b.Baked), .92), crumb = C(.905, .760, .480), pore = C(.800, .600, .310), jam = C(.420, .030, .050); bool ring = b.Kind == Ownbread.Base.Kalach, pie = b.Kind == Ownbread.Base.Pie; const int NU = 16, NV = 7; double r0 = ring ? Ownbread.CROWN - Ownbread.TUBE : 0, r1 = ring ? Ownbread.CROWN + Ownbread.TUBE : .0578; int f = m.Count;
            for (int i = 0; i <= NU; i++) for (int j = 0; j <= NV; j++)
                {
                    double u = i / (double)NU, v = j / (double)NV, r = r0 + (r1 - r0) * u, low, top; if (ring) { double x = (r - Ownbread.CROWN) / Ownbread.TUBE, h = Math.Sqrt(Math.Max(0, 1 - x * x)); low = .0130 - .0130 * h; top = .0130 + .0165 * h; } else { low = r < .0480 ? 0 : r < .0550 ? .0030 * (r - .0480) / .0070 : .0030 + .0050 * (r - .0550) / .0028; top = Math.Max(low + .0005, Ownbread.Top(b.Kind, r) + (pie && r < .042 ? -.0008 : 0)); }
                    bool rind = j == 0 || j == NV || i == NU || ring && i == 0; double d = Sculpt.Dice(i * 13 + j * 5, 61 + (int)Math.Round(a * 7)); var tone = rind ? crust : pie && r < .0430 && v > .28 ? Lit(jam, .75 + .7 * d) : d > .80 ? pore : Lit(crumb, .94 + .10 * d); m.Corner(C(r * s, low + (top - low) * v, r * c), n, tone);
                }
            for (int i = 0; i < NU; i++) for (int j = 0; j < NV; j++) { int p = f + i * (NV + 1) + j, q = p + NV + 1; m.Face(p, q, q + 1); m.Face(p, q + 1, p + 1); }
        }
        // on its board of wood with so many pieces gone, crumbs where they lay
        public static void Otloaf(Sculpt m, Ownbread b, int gone)
        {
            double[] wood = C(.400, .185, .070); Turn(m, new[,] { { 0, -.0018 }, { .0640, -.0018 }, { .0665, 0 }, { .0665, .0030 }, { .0640, .0046 }, { .0640, .0046 }, { .0590, .0046 }, { .0575, .0040 }, { .0560, .0046 }, { .0560, .0046 }, { 0, .0046 } }, 40, (k, w) => Lit(wood, k == 7 ? .55 : k > 3 ? 1.10 + .10 * Math.Sin(w * 3 + Math.Sin(w * 7)) : .85));
            if (gone < Treatloaf.PIECES) Ornaments.Put(m, q => Otpart(q, b, 2 * Math.PI * gone / Treatloaf.PIECES - .35, 2 * Math.PI - .35), C(0, .0046, 0), .96);
            double[] crumb = C(.840, .620, .300), crust = Lit(Obcrust(b.Baked), 1.1); for (int k = 0; k < 5 * gone; k++) { double a = -.35 + 2 * Math.PI / Treatloaf.PIECES * (gone * Sculpt.Dice(k, 71)), r = .012 + .046 * Math.Sqrt(Sculpt.Dice(k, 72)), s = .0009 + .0013 * Sculpt.Dice(k, 73); Orb(m, C(r * Math.Sin(a), .0048 + s * .4, r * Math.Cos(a)), s, s * .8, s, y => k % 3 == 0 ? crust : crumb, 6, 4); }
        }
        // a piece in the hand: its crust up and away from who eats it, its middle in the hand's place
        public static void Otpiece(Sculpt m, Ownbread b) => Ornaments.Put(m, q => Otpart(q, b, -Math.PI / Treatloaf.PIECES, Math.PI / Treatloaf.PIECES), C(0, -.012, -.034), 1);
    }
}
