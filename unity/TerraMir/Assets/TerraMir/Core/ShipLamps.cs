// Step U1207: the evening lights of the two ships (Core/Vessels). A lantern of brass and glass stands at the stern in place of the page's yellow ball; when it grows dark it is lit, and with it the windows
// of the cabin. Its light lies on the helmsman, the goods and the pier, and a path of it on the water (Runtime/GlimmerView). By day the panes are glass like those of the houses. Here are the lights; the
// lantern itself and the lit panes are drawn with the ship (Runtime/ShipView), or they would lag behind it.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class ShipLamps : ResidentScene
    {
        public const double LIT = .34, FAR = 3.3, POWER = 1.35, AFLOAT = 1.8;      // it is lit when the evening has come so far; how far its light reaches, how bright it is at the pier and out at sea
        public Func<Voyage> Voyages = () => null; public Func<TradeShip> Trades = () => null;
        public Func<double[]> Stage = () => null;                   // step U1205: while a new land is shown the ship of the voyages lies there: x, its turn, z
        public sealed class Hung { public Light Lamp, Left, Right; public bool Lit => Lamp.On; }
        public readonly Hung OfVoyage, OfTrade;

        public ShipLamps(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 1207) : base(land, lands, sites, folk, seed)
        {
            OfVoyage = Hang(); OfTrade = Hang();
        }
        Hung Hang()
        {
            var h = new Hung { Lamp = NewLight(0xffa840, false), Left = NewLight(0xffa840, false), Right = NewLight(0xffa840, false) }; h.Lamp.Far = FAR; return h;
        }
        protected override string Hook => "";

        public override void Update(double dt, double t)
        {
            double e = EveNow > LIT ? Evening.Sstep(LIT - .06, .60, EveNow) : 0; var v = Voyages(); var at = v == null ? null : Stage();
            if (e > 0 && v != null && (at != null || v.St != "none")) Light(OfVoyage, "ship", at != null ? at[0] : v.X, at != null ? at[2] : v.Z, at != null ? at[1] : v.Rot, Voyage.Bob(t), Voyage.Roll(t), Voyage.Pitch(t), Voyage.SCALE, false, e, t); else Dark(OfVoyage);
            var s = Trades(); if (e > 0 && s != null && s.Seen()) Light(OfTrade, "trade", s.X + TerraMath.Wdx(s.X, s.Z), s.Z + TerraMath.Wdz(s.X, s.Z), s.Rot, TradeShip.Bob(t), TradeShip.Roll(t), TradeShip.Pitch(t), TradeShip.SCALE, s.St == "dock", e, t); else Dark(OfTrade);
        }
        static void Dark(Hung h) => h.Lamp.On = h.Left.On = h.Right.On = false;

        // still: at the pier it stays (and is not drawn anew with every wave), so its light can be drawn in the map with those of the village; under way it goes along like that of somebody who walks
        void Light(Hung h, string type, double x, double z, double turn, double bob, double roll, double pitch, double size, bool still, double e, double t)
        {
            var foot = Vessels.Stern(type); h.Lamp.On = h.Left.On = h.Right.On = true;
            double cos = Math.Cos(turn), sin = Math.Sin(turn), flick = Reduced || still ? 1 : 1 + Math.Sin(t * 7) * .02; var m = still ? M4.Mul(M4.T(x, LandShape.WATER, z), M4.RY(turn), M4.S(size, size, size)) : M4.Mul(M4.T(x, bob, z), M4.RX(roll), M4.RY(turn), M4.RZ(pitch), M4.S(size, size, size));
            void Set(Light l, double u, double y, double w) { l.X = m[0] * u + m[4] * y + m[8] * w + m[12]; l.Y = m[1] * u + m[5] * y + m[9] * w + m[13]; l.Z = m[2] * u + m[6] * y + m[10] * w + m[14]; }
            Set(h.Lamp, foot[0], foot[1] + Herds.SHIPFLAME, foot[2]); h.Lamp.Walks = !still; h.Lamp.Power = (still ? POWER : AFLOAT) * e * flick; h.Lamp.Size = .80; h.Lamp.Alpha = .42 * e;
            var w = Vessels.Window(type); foreach (int k in new[] { -1, 1 }) { var l = k < 0 ? h.Left : h.Right; Set(l, w[0] * k, w[1], w[2]); l.Nx = cos * k; l.Nz = -sin * k; l.Power = .50 * e; l.Size = .42; l.Alpha = .16 * e; }
        }
    }

    public static partial class Herds
    {
        public const double SHIPFLAME = .050;      // so high over its foot the flame of a ship's lantern burns
        static double[] Lampcorner(int k, double y, double more) { double a = Math.PI * (k / 3.0 + 1 / 6.0), r = .0190 + .0085 * (y - .0190) / .0590 + more; return C(Math.Cos(a) * r, y, Math.Sin(a) * r); }
        // six panes that grow wider upward
        static void Lampsides(Sculpt m, double more, double[] c, double light, double y0, double y1)
        {
            for (int k = 0; k < 6; k++)
            {
                double a = Math.PI * (k / 3.0 + 1 / 3.0); var n = C(Math.Cos(a), -.14, Math.Sin(a)); int f = m.Count, first = m.Tri.Count; m.Corner(Lampcorner(k, y0, more), n, c, light); m.Corner(Lampcorner(k + 1, y0, more), n, c, light); m.Corner(Lampcorner(k + 1, y1, more), n, c, light * 1.1); m.Corner(Lampcorner(k, y1, more), n, c, light * 1.1);
                m.Face(f, f + 1, f + 2); m.Face(f, f + 2, f + 3); m.Settle(first);
            }
        }
        // the lantern at the stern of a ship, its foot at 0: a dish of brass, six panes between brass bars, a roof with a chimney and a ring
        static void ShipLantern(Sculpt m)
        {
            Turn(m, new[,] { { 0, 0 }, { .0110, 0 }, { .0110, 0 }, { .0125, .0040 }, { .0250, .0090 }, { .0262, .0130 }, { .0262, .0130 }, { .0215, .0190 }, { 0, .0190 } }, 12, (k, w) => Lit(Ornaments.BRASS, k < 3 ? .72 : 1.05)); Lampsides(m, 0, C(.34, .50, .52), 1, .0190, .0780);
            for (int k = 0; k < 6; k++) m.Stick(new[] { Lampcorner(k, .0170, .0008), Lampcorner(k, .0800, .0008) }, new[] { .0026, .0026 }, Ornaments.BRASS, t => 1.05, 5);
            Turn(m, new[,] { { 0, .0770 }, { .0300, .0770 }, { .0300, .0770 }, { .0325, .0800 }, { .0320, .0835 }, { .0320, .0835 }, { .0200, .0960 }, { .0120, .1010 }, { .0120, .1010 }, { .0112, .1080 }, { .0112, .1080 }, { .0150, .1095 }, { .0140, .1130 }, { 0, .1175 } }, 12, (k, w) => Lit(Ornaments.BRASS, k < 2 ? .6 : k < 6 ? 1.12 : .95));
            Posed(m, C(0, .1230, 0), C(1, 0, 0), C(0, 1, 0), q => q.Stick(Ring(.0075, .0075, 0, 12), Even(13, .0017), Ornaments.BRASS, t => 1.1, 5));
        }
        // what shines of it in the evening, a hair over its panes, and the lit panes of the two cabins
        static void ShipShine(Sculpt m) => Lampsides(m, .0008, C(1, 1, 1), 1, .0200, .0770);
        static void Cabinpanes(Sculpt m, string type)
        {
            foreach (var p in Vessels.Panes(type)) foreach (int side in new[] { 1, -1 }) { var n = C(p[3] * side, 0, p[4] * side); var u = C(p[4], 0, -p[3]); int f = m.Count, first = m.Tri.Count; foreach (var (a, b) in new[] { (-1, -1), (1, -1), (1, 1), (-1, 1) }) m.Corner(C(p[0] + u[0] * p[5] * a + p[3] * .0006, p[1] + p[6] * b, p[2] + u[2] * p[5] * a + p[4] * .0006), n, C(1, 1, 1), 1); m.Face(f, f + 1, f + 2); m.Face(f, f + 2, f + 3); m.Settle(first); }
        }
    }
}
