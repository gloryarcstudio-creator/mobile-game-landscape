// Step U973: the lantern of an evening walk. When it is dark the one with whom the player walks (Core/Stroll) carries a lantern, and its warm light lies on the face, the grass and the way ahead; before, on such a
// walk hardly more than outlines could be seen. It is held in the right hand, a little ahead; whoever needs the hands for something hangs it at the belt, and once they stay in one place it stands on the
// ground beside them. Whoever has a lantern of their own (the night watch, the one who catches crayfish) needs no second one. Beside an animal it is the player who carries the light, out of the picture.
// It is lit and put out with a walk, changes nothing in what the residents do, and is never there in the world of the page's tests.
using System;

namespace TerraMir.Core
{
    public sealed class StrollLantern : ResidentScene
    {
        public enum Place { Hand, Belt, Ground }
        public const double DARK = .36, LIGHT = .28;           // it is lit when the evening has come so far, and put out in the morning
        public const double FAR = 4.3, POWER = 1.8;            // how far its light reaches, how bright it is
        public const double RAISED = .006, FOOT = .0895;       // in the lantern's own measures: the hand on the ring over its middle, its foot below it
        public const double CHILD = .68;                       // a child's lantern to a grown-up's
        const double CHANGE = .45, STAY = .55, GOES = .10, LEFT = .85;     // seconds from one place to another; they have to stay so long before it is set down; from what speed on they go; so far off it is taken up again
        static readonly double[] HAND = { -.158, .212, .110 }, BELT = { .122, .172, -.048 };      // in the frame of the one who carries it, a grown-up's size

        public Func<bool> Walks = () => false;                 // a walk is going on
        public Func<Folk.Person, bool> Engaged;                // a scene has them (null: none)
        public Func<Folk.Person, bool> Lit;                    // they carry a light of their own there (null: none)
        public Func<Kids.Kid, bool> Plays;                     // a child needs its hands (null: it does not)

        public readonly Part Lamp, Flame; public readonly Light Glow;
        Folk.Person who; Kids.Kid child; Company beast; double k, change = 1, still, ox, oz, sway, swayV, gx, gy, gz, gr; bool been, own; readonly double[] from = new double[3], at = new double[3];
        public Place In { get; private set; }
        public double Shown => k;                              // 0: out, 1: lit
        // is it in their right hand, and where: from the feet, turned as they are (Grips), in the size of the one who is drawn
        public bool Held => k > .02 && In == Place.Hand && beast == null && !own;
        public Grips.At Grip { get; private set; }

        public StrollLantern(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 973) : base(land, lands, sites, folk, seed)
        {
            Lamp = NewPart(MADE[0], 1, true); Flame = NewPart("rs_wm_core", 1, false, 0xffd27a); Glow = NewLight(0xffa840, false); Glow.Far = FAR; Glow.Walks = true;
        }
        protected override string Hook => "";
        public static readonly string[] MADE = { "own_stl_lamp" };

        // with whom the player walks now; all null: with nobody
        public void With(Folk.Person f, Kids.Kid h, Company b)
        {
            if (f == who && h == child && b == beast) return; who = f; child = h; beast = b; been = false; k = 0; change = 1; still = 0; sway = swayV = 0; In = Place.Hand;
        }
        public bool Carries(Folk.Person f) => f != null && f == who && Held;
        public bool Carries(Kids.Kid h) => h != null && h == child && Held;

        // which way it hangs best: needs the hands for something, stays where it is so long, may stand on the ground there
        public static Place Best(bool busy, double still, bool room) => !busy ? Place.Hand : still >= STAY && room ? Place.Ground : Place.Belt;

        // a level place for it beside them: to the right, to the left, behind; false: there is none
        bool Room(double x, double z, double rot, out double px, out double py, out double pz, out double turn)
        {
            double y0 = land.StandY(x, z); px = py = pz = turn = 0;
            for (int q = 0; q < SIDES.GetLength(0); q++)
            {
                double c = Math.Cos(rot), s = Math.Sin(rot), a = SIDES[q, 0], b = SIDES[q, 1], u = x + a * c + b * s, v = z - a * s + b * c; int i = (int)Math.Floor(u), j = (int)Math.Floor(v); if (!land.Inb(i, j)) continue; int cell = land.Idx(i, j);
                double y = land.StandY(u, v); if (Math.Abs(y - y0) > .09 || y < LandShape.WATER + .03 || land.Bld[cell] != 0 || cell != CellAt(x, z) && land.Obj[cell] != 0) continue;
                px = u; py = y; pz = v; turn = rot; return true;
            }
            return false;
        }
        static readonly double[,] SIDES = { { -.27, .13 }, { .27, .13 }, { -.24, -.16 }, { .24, -.16 }, { -.38, 0 }, { .38, 0 } };

        void Out() { Hide(); Glow.On = false; }

        public override void Update(double dt, double t)
        {
            double eve = EveNow; bool on = Walks() && (who != null || child != null || beast != null) && eve > (k > 0 ? LIGHT : DARK);
            k = Math.Max(0, Math.Min(1, k + (on ? dt : -dt) / .5)); if (k <= 0) { Out(); been = false; return; }
            if (beast != null) { Beside(eve); return; }
            if (who == null && child == null) { Out(); return; }
            bool kid = who == null; double size = kid ? CHILD * child.Grow : 1, x, z, wx, wz, rot; double[] M;
            if (kid) { x = child.X; z = child.Z; wx = child.Wx; wz = child.Wz; rot = child.Rot; M = M4.Yxz(x + wx, child.Y, z + wz, child.Tilt, rot, 0); }
            else { x = who.X + who.DX; z = who.Z + who.DZ; wx = TerraMath.Wdx(x, z); wz = TerraMath.Wdz(x, z); rot = who.Rot; M = Body(who, true); }

            double went = been && dt > 0 ? Hyp(x - ox, z - oz) : 0, pace = dt > 0 ? went / dt : 0; if (went > 1.5) been = false; ox = x; oz = z; still = pace < GOES ? still + dt : 0;
            own = !kid && Lit != null && Lit(who); bool swims = !kid && who.Swim;
            bool busy = kid ? Plays != null && Plays(child) : who.State == "work" || who.Builds != 0 || who.Rest || who.SitY != 0 || who.Ham || who.Cheer || who.Hw || who.Wd || Engaged != null && Engaged(who);
            var best = In == Place.Ground && busy && been && Hyp(x - gx, z - gz) < LEFT ? Place.Ground : busy && still >= STAY && Room(x, z, rot, out gx, out gy, out gz, out gr) ? Place.Ground : Best(busy, 0, false);
            if (!been) { been = true; change = 1; In = best; still = STAY; } else if (best != In) { from[0] = at[0]; from[1] = at[1]; from[2] = at[2]; change = 0; In = best; }
            change = Math.Min(1, change + dt / CHANGE);

            // where it is in their frame: in the hand, at the belt, or the place on the ground seen from there
            double hx, hy, hz; double hand = kid ? child.Grow * .6 : 1;
            if (In == Place.Ground)
            {
                double u = gx + TerraMath.Wdx(gx, gz) - M[12], v = gy + FOOT * size - M[13], w = gz + TerraMath.Wdz(gx, gz) - M[14]; hx = u * M[0] + v * M[1] + w * M[2]; hy = u * M[4] + v * M[5] + w * M[6]; hz = u * M[8] + v * M[9] + w * M[10];
            }
            else { var p = In == Place.Hand ? HAND : BELT; double bob = Reduced || pace < GOES ? 0 : Math.Sin(t * 9) * .004; hx = p[0] * hand; hy = (p[1] + bob) * hand - RAISED * size; hz = p[2] * hand; }
            double e = change * change * (3 - 2 * change), arc = change < 1 ? Math.Sin(change * Math.PI) * .05 * size : 0; at[0] = from[0] + (hx - from[0]) * e; at[1] = from[1] + (hy - from[1]) * e + arc; at[2] = from[2] + (hz - from[2]) * e;
            if (change >= 1) { at[0] = hx; at[1] = hy; at[2] = hz; }
            Grip = new Grips.At(at[0] / hand, (at[1] + RAISED * size) / hand, at[2] / hand);

            // it hangs straight down whatever the one who carries it does, and swings a little when they start and stop
            var c = At(M, at[0], at[1], at[2]); double lean = In == Place.Ground || Reduced ? 0 : -Math.Min(1.2, pace) * .16 + (pace < GOES ? 0 : Math.Sin(t * 6) * .07); swayV += ((lean - sway) * 60 - swayV * 5) * Math.Min(dt, .05); sway += swayV * Math.Min(dt, .05);
            double turn = In == Place.Ground ? gr : rot, s = size * (k * k * (3 - 2 * k)); Hide();
            if (!own && !swims) { Flame.Add(M4.Yxz(c[0], c[1], c[2], sway, turn, 0, Math.Max(.001, s), Lamp.Next())); }
            Shine(c[0], c[1] - .052 * size, c[2], eve, own || swims ? 0 : 1, size, t);
        }

        // beside an animal: the light comes from the side of the one who looks, over it. High in the air there is none
        void Beside(double eve)
        {
            Hide(); double dx = CamPX() - beast.X, dz = CamPZ() - beast.Z, d = Math.Max(.01, Hyp(dx, dz)), out1 = Math.Min(d * .5, .45 + beast.Size * .8), up = .35 + beast.Size * .55, far = beast.High ? Math.Max(0, 1 - beast.Above / 3) : 1;
            Shine(beast.X + dx / d * out1, beast.Y + up, beast.Z + dz / d * out1, eve, 0, Math.Min(1.4, .8 + beast.Size * .2), 0); Glow.Power *= far * .75;
        }
        void Shine(double x, double y, double z, double eve, double seen, double size, double t)
        {
            Glow.On = true; Glow.X = x; Glow.Y = y; Glow.Z = z; Glow.Far = FAR * (.6 + .4 * size); Glow.Power = POWER * k * k * (3 - 2 * k) * (1 + (Reduced ? 0 : Math.Sin(t * 9) * .02)); Glow.Size = .62 * size; Glow.Alpha = seen * k * .34 * eve;
        }
    }
}
