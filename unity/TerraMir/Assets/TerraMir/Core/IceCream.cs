// The ice-cream cart (step U104), the prototype's icFolk and updateCarts without the sound. In summer (not late in the day
// nor in the rain: Folk.CreamOk) the cart's striped umbrella opens out (.8 a second; it folds up tall and narrow when the
// cart closes). The first resident to come sells behind the cart; up to two more come to buy, one on each side, and get a
// cone 2.4 s after they come, with a scoop in one of three colours, while the seller bends over the cart. The first one
// sold goes into the chronicle (cream0) and is told, later ones now and then near the camera. A buyer with nothing to buy
// leaves soon; when the cart closes, the seller packs up within a second and the buyers within two. The places are in
// Core/Folk. Step U105: the children (Core/Kids) get theirs 2.6 s after they come; the first goes into the chronicle
// (cream1), and the seller bends over the cart for them too.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class IceCream : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U633
        public const string CHRON = "cream0";   // «Житель купил первое мороженое у тележки»
        public const string TOAST = "У тележки продают мороженое";
        public const string CHRON_KID = "cream1";   // «Дети впервые купили мороженое у тележки»
        public const string TOAST_KID = "Дети получили мороженое";
        public static readonly int[] CONE_COL = { 0xf4a6c0, 0xfaf4e6, 0x8a5a3a };   // the scoops: strawberry, vanilla, chocolate
        public const int MAX_CONES = 40;

        public readonly Dictionary<int, double> UmbU = new Dictionary<int, double>();   // icS: how far each cart's umbrella is open
        public int CreamN;                               // creamN: cones sold
        public int CreamKid;                             // creamKid: of them to the children (step U105)
        public Func<int, double, bool> KidWaits;         // a child waits at the cart on c for its cone (Kids.ConeWait)
        public Func<int, bool> NearCam;                  // nearCam(c)
        public event Action<string, float> Toast;
        readonly Folk folk; readonly Lands lands; readonly Random rnd;

        public IceCream(Folk folk, Lands lands, int seed = 104)
        {
            this.folk = folk; this.lands = lands; rnd = new Random(seed);
            folk.IcFolk = IcFolk;
        }

        // icFolk(f, dt, t): the seller bends over the cart while someone waits for a cone; a buyer gets one after 2.4 s and
        // licks it now and then, turning about a little after 4.5 s
        public void IcFolk(Folk.Person f, double dt, double t)
        {
            int c = f.RestC;
            if (f.Icv == 1)
            {
                bool buyer = folk.People.Exists(o => o.Rest && o.Icv == 2 && o.RestC == c && !o.Cone && o.IcT > .8) || KidWaits != null && KidWaits(c, t);
                f.RotX = buyer ? .22 + Math.Abs(Math.Sin(t * 5 + f.Ph)) * .15 : .03;
                if (!folk.CreamOk()) f.Wait = Math.Min(f.Wait, 1);
                return;
            }
            f.IcT += dt;
            bool vend = folk.People.Exists(o => o.Rest && o.Icv == 1 && o.RestC == c);
            if (!folk.CreamOk()) f.Wait = Math.Min(f.Wait, 2);
            if (!f.Cone)
            {
                if (!vend) { f.Wait = Math.Min(f.Wait, .3); return; }
                if (f.IcT > 2.4)
                {
                    f.Cone = true; CreamN++; if (NearCam != null && NearCam(c)) this.Beep(1320, .12, .012, "triangle", 1760);
                    if (folk.ChronOnce(CHRON) || NearCam != null && NearCam(c) && rnd.NextDouble() < .3) Toast?.Invoke(TOAST, 3f);
                }
                f.RotX = 0;
                return;
            }
            f.RotX = Math.Sin(t * 1.4 + f.Ph) > .55 ? -.12 : 0;
            if (f.IcT > 4.5) f.Rot += Math.Sin(t * .4 + f.Ph) * .4 * dt;
        }

        // a child at the cart got its cone (kidPose): c is where it stands
        public void KidCone(int c)
        {
            CreamN++; CreamKid++;
            if (folk.ChronOnce(CHRON_KID) || NearCam != null && NearCam(c) && rnd.NextDouble() < .3) Toast?.Invoke(TOAST_KID, 3f);
        }

        // where updateCarts puts a child's cone (scaled 1.25, turned with the child): in its right hand before it
        public static void KidConeAt(double x, double z, double y, double rot, out double cx, out double cy, out double cz)
        {
            double fx = Math.Sin(rot), fz = Math.Cos(rot);
            cx = x + TerraMath.Wdx(x, z) + fx * .07 + fz * .05; cy = y + .17; cz = z + TerraMath.Wdz(x, z) + fz * .07 - fx * .05;
        }

        // updateCarts' umbrellas: each shown cart's opens while the cart is open and folds when it closes
        public void Update(double dt)
        {
            bool open = folk.CreamOk();
            foreach (int c in folk.CellsOf(Folk.T_ICECART))
            {
                if (lands.Hidden(c)) continue;
                if (!UmbU.TryGetValue(c, out double u)) u = open ? 1 : 0;
                UmbU[c] = Math.Max(0, Math.Min(1, u + (open ? dt : -dt) * .8));
            }
        }

        // the umbrella's scale (umbM: sx across, sy up), from how far it is open, eased
        public double Umb(int c, out double sx, out double sy)
        {
            double u = UmbU.TryGetValue(c, out double v) ? v : 0, e = u * u * (3 - 2 * u);
            sx = .16 + .84 * e; sy = 1.9 - .9 * e;
            return u;
        }
    }
}
