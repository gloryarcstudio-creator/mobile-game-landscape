// Swimming from the jetty (step U619), the prototype's swimOk, swimSpot, swimFolk and swimSplash: by day (eve under .5), not in the rain, every other
// resident who comes to the jetty (two at a time at most, where the water in front is open) leaves the rod alone: it bounces at the end of the deck for
// 1.2 s, dives in with a splash, swims round 1.5 ahead of the jetty with a ring every .8 s, comes back when its 22..30 s are nearly over or it gets dark
// or wet, climbs out and stands there dripping. The first jump goes in the chronicle, with a message, near the view now and then another. Who comes to
// the jetty is up to Core/Folk (SwimSit, asked before the fishing of Core/Jetty). The sounds are not ported.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class JettySwim : ResidentScene
    {
        protected override string Hook => "swim32";
        public Action<double, double> Ripple;          // ripple(x, z)
        public Drops Drops;                            // rbDrops
        public int Dives;                              // swimN

        public JettySwim(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 32) : base(land, lands, sites, folk, seed)
        {
            X = Z = -1e3; folk.SwimSit = Sit; folk.SwimFolk = Swim;
        }

        public override void Update(double dt, double t) { }   // the residents' own update moves them (Folk.SwimFolk)

        public bool Fine => EveNow < .5 && !(WetK != null && WetK() > .2);   // swimOk

        // swimSpot: open water all round the place 1.5 ahead of the jetty
        public bool Spot(int c, double a)
        {
            double x = c % land.W + .5 + Math.Sin(a) * 1.5, z = c / land.W + .5 + Math.Cos(a) * 1.5;
            bool Wet(double ox, double oz)
            {
                int i = (int)Math.Floor(x + ox), j = (int)Math.Floor(z + oz); if (!land.Inb(i, j)) return false;
                int d = land.Idx(i, j); return sites.WaterAt(d) && !lands.Hidden(d) && land.Obj[d] == 0;
            }
            return Wet(0, 0) && Wet(.55, 0) && Wet(-.55, 0) && Wet(0, .55) && Wet(0, -.55);
        }

        // the swimming part of sit(f): a is where the jetty points
        public bool Sit(Folk.Person f, int c, double a)
        {
            if (!Fine || Rand() >= .5 || folk.People.FindAll(o => o != f && o.Rest && o.Swim).Count >= 2 || !Spot(c, a)) return false;
            f.X = c % land.W + .5 + Math.Sin(a) * .62; f.Z = c / land.W + .5 + Math.Cos(a) * .62; f.Rot = a; f.Swim = true; f.SwP = 0; f.SwT = 0; f.SwR = 0; f.SwA = a + Math.PI; f.SwD = a;
            f.SitY = land.CurY[c] - .02 - land.StandY(f.X, f.Z); f.Wait = 22 + Rand() * 8; f.Rest = true; return true;
        }

        const double LEAN = .5, RISE = .13;       // step U1034: lies forward on the water, the face over it; on the page it stood in it
        // swimFolk
        public void Swim(Folk.Person f, double dt, double t)
        {
            int c = f.RestC; double i = c % land.W + .5, j = c / land.W + .5, a = f.SwD, sa = Math.Sin(a), ca = Math.Cos(a), ex = i + sa * .62, ez = j + ca * .62, deck = land.CurY[c] - .02, wy = WaterY() - .33;
            void At(double y) => f.SitY = y - land.StandY(f.X, f.Z);
            f.SwT += dt; int p = f.SwP;
            if (p == 0)   // bounces at the end
            {
                f.X = ex; f.Z = ez; f.Rot = a; f.RotX = 0; At(deck + (f.SwT > .8 ? Math.Abs(Math.Sin((f.SwT - .8) * 8)) * .04 : 0)); if (f.SwT > 1.2) { f.SwP = 1; f.SwT = 0; }
                return;
            }
            if (p == 1)   // in the air
            {
                double q = Math.Min(1, f.SwT / .8); f.X = ex + sa * .55 * q; f.Z = ez + ca * .55 * q; f.RotX = q * 1.4; At(deck + (wy - deck) * q + Math.Sin(Math.PI * q) * .38);
                if (q >= 1) { f.SwP = 2; f.SwT = 0; f.SwR = .4; Splash(f.X, f.Z, c); }
                return;
            }
            if (p == 2 || p == 3)   // round in front of the jetty, then back to it
            {
                double lean = Handwork.On(land) ? LEAN : 0; f.RotX = lean + (f.RotX - lean) * Math.Max(0, 1 - dt * 4); double tx = ex, tz = ez;
                if (p == 2)
                {
                    if (!Fine && f.Wait > 5.5) f.Wait = 5.5;
                    f.SwA += dt * .45 * (Reduced ? .5 : 1); tx = i + sa * 1.5 + Math.Sin(f.SwA) * .42; tz = j + ca * 1.5 + Math.Cos(f.SwA) * .42; if (f.Wait < 5) f.SwP = 3;
                }
                double dx = tx - f.X, dz = tz - f.Z, d = Hyp(dx, dz), sp = Math.Min(d, (p == 3 ? .5 : .35) * dt); if (d > .001) { f.X += dx / d * sp; f.Z += dz / d * sp; f.Rot = Math.Atan2(dx, dz); }
                At(wy + (lean > 0 ? RISE : 0) + (Reduced ? 0 : Math.Sin(t * 3 + f.Ph) * .02)); if ((f.SwR -= dt) <= 0) { f.SwR = .8; Ripple?.Invoke(f.X, f.Z); }
                if (p == 3) { f.Wait = Math.Max(f.Wait, 1.5); if (d < .06) { f.SwP = 4; f.SwT = 0; } }
                return;
            }
            if (p == 4)   // climbs out
            {
                double q = Math.Min(1, f.SwT / .9); f.X = ex; f.Z = ez; f.Rot = a + Math.PI; f.RotX = 0; At(wy + (deck - wy) * q); f.Wait = Math.Max(f.Wait, 1); if (q >= 1) { f.SwP = 5; f.SwT = 0; }
                return;
            }
            f.Rot = a + Math.PI; At(deck);
            if (!Reduced && Rand() < dt * 5) { double ox = (Rand() - .5) * .1, oz = (Rand() - .5) * .1; Drops?.Add(f.X + ox, deck + .3, f.Z + oz, 0, 0, deck); }
        }

        void Splash(double x, double z, int c)   // swimSplash
        {
            Ripple?.Invoke(x, z); Ripple?.Invoke(x + .12, z - .08); double y = WaterY();
            if (!Reduced)
                for (int k = 0; k < 14; k++)
                {
                    double a = Rand() * 6.283, sp = .2 + Rand() * .5, up = 1.1 + Rand() * 1.1; if (Drops == null) continue;
                    Drops.Add(x + Math.Sin(a) * .05, y + .03, z + Math.Cos(a) * .05, Math.Sin(a) * sp, Math.Cos(a) * sp, y); Drops.List[Drops.List.Count - 1].Vy = up;
                }
            if (NearCam(c)) { Beep(240, .35, .03, "sine", 80); Beep(900, .14, .008, "triangle", 300, .03); }
            Dives++; if (ChronOnce == null || ChronOnce("swim1") || NearCam(c) && Rand() < .3) Say("Житель прыгает с мостков в воду");
        }
    }
}
