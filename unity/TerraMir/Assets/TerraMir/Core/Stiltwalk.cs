// A child on stilts (step U1034): each stilt is stiff with its leg and turns with it about the hip, so the hand holds it,
// the shoe stands on its step, and its lower end stays where it was put while the child goes on. The page drew two sticks
// that went through the child (Strides.Stilt); its results stay as they are.
using System;

namespace TerraMir.Core
{
    public static class Stiltwalk
    {
        // a child's body is .6 of a resident's; the lengths below are in the resident's space (front +z, y from the soles)
        public const double SIZE = .6, SIDE = .083, AHEAD = .040, TOP = .300, HAND = .212, GRASP = .016, SWAY = .265, LIFT = .022, SOLE = -.010;
        // the length the pole is made with, and how the colours go round the children of one stand
        public const double LONG = .39; public const int KINDS = 3;

        // how far forward the leg k (0 the left at +x, 1 the right at -x) is turned, in radians
        public static double Swing(double stride, int k) => SWAY * Math.Sin(stride + k * Math.PI);
        // how high its stilt is over the ground: only while it goes forward
        public static double Raised(double stride, int k) => LIFT * Math.Max(0, Math.Cos(stride + k * Math.PI));
        static double X(int k) => k == 1 ? -SIDE : SIDE;
        // where the stilt is at the height y, once the leg is turned
        static double Z(double a, double y) => AHEAD + (FigureShape.HIP_Y - y) * Math.Tan(a);

        public static Grips.At Hand(double stride, int k) { double a = Swing(stride, k); return new Grips.At(X(k) * .94, HAND, Z(a, HAND) + GRASP); }
        public static Grips.At Step(double stride, int k) { double a = Swing(stride, k); return new Grips.At(X(k), SOLE, Z(a, SOLE)); }
        public static Grips.At Top(double stride, int k) { double a = Swing(stride, k); return new Grips.At(X(k), TOP, Z(a, TOP)); }
        // its lower end: down is how far below the soles the ground is
        public static Grips.At Foot(double stride, int k, double down) { double a = Swing(stride, k), y = -down + Raised(stride, k); return new Grips.At(X(k), y, Z(a, y)); }

        // on stilts now
        public static bool On(Kids.Kid h) => h.St == "play" && h.Pk == Strides.T_STILTS;
        // a place in the space of the child h, in the prototype's coordinates
        public static void World(Kids.Kid h, in Grips.At p, out double x, out double y, out double z)
        {
            double s = SIZE * h.Grow, c = Math.Cos(h.Rot), n = Math.Sin(h.Rot);
            x = h.X + h.Wx + (p.X * c + p.Z * n) * s; y = h.Y + p.Y * s; z = h.Z + h.Wz + (p.Z * c - p.X * n) * s;
        }
    }
}
