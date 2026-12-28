// The jam copper (step U623), the prototype's jamFolk and updateJam: in the summer a resident with nothing to do (Core/Folk, not in rain over .4, one at a
// time, 16..24 s) stands behind the copper and stirs the jam with a long spoon; the fire under it heats up in 5 s and cools down in 25 s, glows, brighter
// in the evening, and sends up a puff of smoke every .8 s. At the end a jar of jam comes on the shelf beside it, four at most; one from each shelf is
// eaten once in 80..110 s. The first jar goes in the chronicle, with a message, near the view now and then another. It is always strawberry: the apples
// and plums of the autumn are not ported.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class JamPot : ResidentScene
    {
        public const int T_JAM = 63, MANY = 60;
        static readonly double[][] SHELF = { new[] { .31, .21, .06 }, new[] { .39, .21, .06 }, new[] { .47, .21, .06 }, new[] { .35, .21, .14 } };   // JAR_SLOT
        protected override string Hook => "jam63";
        public sealed class Pot { public double Heat, Till; public int Jars; }   // jamS: h, st, J
        public readonly Dictionary<int, Pot> Pots = new Dictionary<int, Pot>();
        public Action<double, double, double, double> Puff;   // smokeAt: x, y, z, how long
        public double Eaten = 80;                      // jarT
        public int Made;                               // jamN
        public readonly Part Jar, Lid, Spoon;

        public JamPot(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 63) : base(land, lands, sites, folk, seed)
        {
            X = Z = -1e3; folk.JamFolk = Cook; folk.JamFine = () => !(Wet > .4);
            Jar = NewPart("rs_jam_jar", MANY * 4, true); Lid = NewPart("rs_jam_lid", MANY * 4, true); Spoon = NewPart("rs_jam_spoon", 12, true); for (int k = 0; k < MANY; k++) { var l = NewLight(0xffae59, false); l.Far = 1.4; l.Power = .5; }
        }

        public static double Round(Folk.Person f, double t) => t * 2.4 + f.Ph;      // how far round the spoon is
        Pot Get(int c) { if (!Pots.TryGetValue(c, out var p)) Pots[c] = p = new Pot(); return p; }

        public void Cook(Folk.Person f, double dt, double t)   // jamFolk
        {
            int c = f.RestC; var p = Get(c); p.Heat = Math.Min(1, p.Heat + dt / 5); f.RotX = Reduced ? .06 : .06 + Math.Sin(t * 2.4 + f.Ph) * .04;
            if (f.Wait >= 1.2 || f.JarDone) return;
            f.JarDone = true; if (p.Jars < 4) p.Jars++; Made++; if (ChronOnce == null || ChronOnce("jam1") || NearCam(c) && Rand() < .4) Say("Сварили банку клубничного варенья");   // «Жители впервые сварили варенье»
        }

        public override void Update(double dt, double t)
        {
            Hide(); foreach (var l in Lights) l.On = false; int n = 0;
            if ((Eaten -= dt) <= 0) { Eaten = 80 + Rand() * 30; foreach (var p in Pots.Values) if (p.Jars > 0) p.Jars--; }
            foreach (int c in folk.CellsOf(T_JAM))
            {
                if (lands.Hidden(c) || !Pots.TryGetValue(c, out var p)) continue;
                if (p.Heat > 0 && !folk.People.Exists(f => f.Rest && f.Jam && f.RestC == c)) p.Heat = Math.Max(0, p.Heat - dt / 25);
                double x = c % land.W + .5, z = c / land.W + .5; var at = M4.Mul(M4.T(x + TerraMath.Wdx(x, z), land.CurY[c], z + TerraMath.Wdz(x, z)), M4.RY(folk.DecRot(c)));   // decW55
                if (p.Heat > .02 && n < MANY)
                {
                    var g = ResidentScene.At(at, 0, .05, .17); var l = Lights[n++]; l.On = true; l.X = g[0]; l.Y = g[1]; l.Z = g[2]; l.Size = .5; l.Alpha = p.Heat * (.5 + .5 * EveNow) * (.8 + .2 * Math.Sin(t * 11 + c));
                    if ((p.Till -= dt) <= 0 && p.Heat > .35) { p.Till = .8; Puff?.Invoke(x + TerraMath.Wdx(x, z), land.CurY[c] + .25, z + TerraMath.Wdz(x, z), 1.5); }
                }
                for (int k = 0; k < p.Jars; k++) { var m = M4.Mul(at, M4.T(SHELF[k][0], SHELF[k][1], SHELF[k][2])); Jar.Add(m); Lid.Add(m); }
            }
            foreach (var f in folk.People)
            {
                if (!f.Rest || !f.Jam) continue; double w = Reduced ? 0 : Round(f, t);
                if (Handwork.On(land)) { var q = Handwork.Spoon(w); Spoon.Put(Body(f, false), M4.T(q.X, q.Y, q.Z), M4.RX(q.Ax), M4.RY(q.Ay)); continue; }      // step U1035: in both hands
                Spoon.Put(Body(f, false), M4.T(.05, .27, .1), M4.RY(Math.Sin(w) * .35), M4.RX(.42 + Math.Cos(w) * .06));
            }
        }
    }
}
