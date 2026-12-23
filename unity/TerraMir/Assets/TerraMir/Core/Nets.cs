// Butterfly nets (step U106), the prototype's netN, netSw and updateNets without the sound: a child with a net runs about
// its cell after a butterfly (kidPose, in Core/Kids) and swings the net every 5.2 s, catching it about three times in five;
// a caught one stays in the net a while, a missed one flutters up and away, and a new one comes. The first catch goes into
// the chronicle (net1) and is told, later ones now and then near the camera. The net eases toward the swing (.55) or the
// low sweep (-.75, wobbling); Look gives where the net and the butterfly are drawn (netM, nbM).
using System;

namespace TerraMir.Core
{
    public sealed class Nets : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U633
        public const string CHRON = "net1";   // «Дети впервые ловили бабочек сачком»
        public const string TOAST = "Дети ловят бабочек сачком";
        public static readonly int[] FLY_COL = { 0xf5c842, 0x86bde8, 0xf09ab5, 0xe98f35 };   // the butterflies by the order they are drawn in
        public const int MAX = 8;

        // h.nb: the butterfly a child chases: 1 flying before it, 2 caught, 3 getting away; how far it has come in (k)
        public sealed class Fly { public int St = 1; public double X, Y, Z, K; }

        public int N, Sw;                        // netN: caught, netSw: swings
        public Func<string, bool> ChronOnce;
        public Func<int, bool> NearCam;
        public event Action<string, float> Toast;
        readonly Random rnd;

        public Nets(int seed = 106) { rnd = new Random(seed); }

        // a swing of the net by the child on c: whether it caught the butterfly
        public bool Swing(int c)
        {
            bool got = rnd.NextDouble() < .55;
            Sw++; if (NearCam != null && NearCam(c)) this.Beep(700, .12, .006, "triangle", 380);
            if (got)
            {
                N++;
                if (ChronOnce != null && ChronOnce(CHRON) || NearCam != null && NearCam(c) && rnd.NextDouble() < .3) Toast?.Invoke(TOAST, 3f);
            }
            return got;
        }

        // updateNets: the net eases toward the swing or the low sweep
        public static void Ease(Kids.Kid h, double dt, double t)
        {
            double want = h.Sw != 0 ? .55 : -.75 + Math.Sin(t * 6 + h.Ph) * .08;
            h.Np += (want - h.Np) * Math.Min(1, dt * (h.Sw != 0 ? 12 : 5));
        }

        // the net in the child's hand (turned with it, tipped by np, scaled 1.05)
        public static void NetAt(Kids.Kid h, out double x, out double y, out double z)
        {
            double fx = Math.Sin(h.Rot), fz = Math.Cos(h.Rot);
            x = h.X + TerraMath.Wdx(h.X, h.Z) + fz * .055; y = h.Y + .13; z = h.Z + TerraMath.Wdz(h.X, h.Z) - fx * .055;
        }

        // updateJRope: the jump rope between the hands of a child jumping (step U107), turned with it and about the line
        // through its hands by jp, as big as the child
        public static void RopeAt(Kids.Kid h, out double x, out double y, out double z)
        {
            x = h.X + TerraMath.Wdx(h.X, h.Z); y = h.Y + .15 * h.Grow; z = h.Z + TerraMath.Wdz(h.X, h.Z);
        }

        // the butterfly: turning slowly, its wings beating (sx), as big as it has come in; none when caught or not yet there
        public static bool FlyLook(Fly b, double t, double ph, out double x, out double y, out double z, out double ry, out double sx, out double s)
        {
            x = y = z = ry = sx = s = 0;
            if (b == null || b.St == 2 || b.K <= .02) return false;
            x = b.X + TerraMath.Wdx(b.X, b.Z); y = b.Y; z = b.Z + TerraMath.Wdz(b.X, b.Z);
            ry = t * 1.3 + ph; s = b.K * 1.2; sx = (.25 + .75 * Math.Abs(Math.Sin(t * 14 + ph))) * s;
            return true;
        }
    }
}
