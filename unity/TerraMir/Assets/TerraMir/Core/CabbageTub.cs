// The cabbage tub (step U910), the prototype's cabFolk and updateCabbage. On the page cabbage is chopped in the autumn; this game keeps the summer, and the tub stood there for nothing. Now a resident with nothing to do (not in
// rain over .4, one at a time, 14..19 s) chops cabbage in the trough, shreds fly at each stroke, the trough fills, and at the end it goes into the tub. The first time goes in the chronicle. A full tub is eaten empty in 9 min.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class CabbageTub : ResidentScene
    {
        public const int T_CABBAGE = 93, MANY = 60; const double EATEN = 540, STALE = 40; const int SHRED = 0xb8d890;
        static readonly double[][] HEAP = { new[] { -.38, 0, -.06 }, new[] { -.33, 0, .035 }, new[] { -.44, 0, .03 } };      // where the heads lie before the trough
        protected override string Hook => "cab93";
        public sealed class Tub { public double Fill, Cut; }                 // cbS: fill (the tub), tr (the trough), 0..1
        public readonly Dictionary<int, Tub> Tubs = new Dictionary<int, Tub>();
        public int Chops, Made;                                              // cbChops, cbMade
        public readonly Part Head, Cut, In, Knife;

        public CabbageTub(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 93) : base(land, lands, sites, folk, seed)
        {
            X = Z = -1e3; folk.CabFolk = Chop; folk.CabFine = () => !(Wet > .4);
            Head = NewPart("rs_cab_head", MANY * 3, true); Cut = NewPart("rs_cab_cut", MANY, false); In = NewPart("rs_cab_tub", MANY, false); Knife = NewPart("rs_cab_knife", 12, true);
        }

        public Tub Get(int c) { if (!Tubs.TryGetValue(c, out var s)) Tubs[c] = s = new Tub(); return s; }

        // cabFolk: down she comes, about five strokes in two seconds; the knife is up at .5 of a stroke
        public void Chop(Folk.Person f, double dt, double t)
        {
            if (f.CabDone) { f.CabA = 0; f.RotX = .1; return; }   // the last second and a half: it looks at what it has done
            int c = f.RestC; var s = Get(c); double w = Reduced ? .5 : t * 2.4 + f.Ph; w -= Math.Floor(w); f.RotX = .18;
            if (w < f.CabA)
            {
                Chops++; s.Cut = Math.Min(1, s.Cut + .035); if (NearCam(c)) { Beep(170, .06, .012, "square", 120); var o = At(Frame(c), Larder.TROUGH[0], Larder.TROUGH[1] + .02, Larder.TROUGH[2]); for (int k = 0; k < 3; k++) { double a = Rand() * 6.283; Clod?.Invoke(o[0], o[1], o[2], Math.Cos(a) * .3, .5 + Rand() * .5, Math.Sin(a) * .3, .6, .02, SHRED); } }
            }
            f.CabA = w;
            if (f.Wait >= 1.5) return;
            f.CabDone = true; s.Fill = Math.Min(1, s.Fill + .34 + s.Cut * .1); s.Cut = 0; Made++; if (ChronOnce == null || ChronOnce("cab1") || NearCam(c) && Rand() < .35) Say("Житель сложил рубленую капусту в кадку"); if (NearCam(c)) Beep(330, .25, .01, "triangle", 260);
        }

        double[] Frame(int c) { double x = c % land.W + .5, z = c / land.W + .5; return M4.Mul(M4.T(x + TerraMath.Wdx(x, z), land.CurY[c], z + TerraMath.Wdz(x, z)), M4.RY(folk.DecRot(c))); }      // decW58

        public override void Update(double dt, double t)
        {
            Hide();
            foreach (int c in folk.CellsOf(T_CABBAGE))
            {
                if (lands.Hidden(c)) continue; var s = Get(c); bool busy = folk.People.Exists(f => f.Rest && f.Cab && f.RestC == c); if (!busy) { s.Fill = Math.Max(0, s.Fill - dt / EATEN); s.Cut = Math.Max(0, s.Cut - dt / STALE); }
                var at = Frame(c); foreach (var h in HEAP) Head.Add(M4.Mul(at, M4.T(h[0], h[1], h[2]), M4.RY(h[0] * 40)));
                if (s.Cut > .02) Cut.Add(M4.Mul(at, M4.T(Larder.TROUGH[0], Larder.TROUGH[1] - .004, Larder.TROUGH[2]), M4.S(1, .15 + .85 * s.Cut, 1)));
                if (s.Fill > .02) { double wide = (Larder.TUB_FOOT + (Larder.TUB_RIM - Larder.TUB_FOOT) * s.Fill) / Larder.TUB_RIM; In.Add(M4.Mul(at, M4.T(Larder.TUB[0], .03 + (Larder.TUB_HIGH - .035) * s.Fill, Larder.TUB[2]), M4.S(wide, 1, wide))); }
            }
            foreach (var f in folk.People)
            {
                if (!f.Rest || !f.Cab) continue; double up = f.CabA < .5 ? f.CabA * 2 : 2 - f.CabA * 2; Knife.Add(M4.Mul(Frame(f.RestC), M4.T(Larder.TROUGH[0], Larder.TROUGH[1] + .035 + .09 * up, Larder.TROUGH[2] - .01), M4.RX(-.2 * up)));
            }
        }
    }
}
