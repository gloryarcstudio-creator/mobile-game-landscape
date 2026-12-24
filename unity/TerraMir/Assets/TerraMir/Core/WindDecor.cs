// The decorations that move by themselves (step U624), the prototype's updateVanes, updatePinwheels, updateSunflowers, updateFountains and updateBells:
// a weather vane shows where the wind comes from and trembles in it, a pinwheel turns the faster the harder it blows, four sunflowers stand in their
// bed, four drops at a time spring from a fountain, and a bell rings three times when the evening begins (twice when it has just been put up). Until
// this step only the poles, the bed, the basin and the frame were drawn. Summer all year, as in the game. The bell's tone is not ported.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class WindDecor : ResidentScene
    {
        public const int T_VANE = 20, T_SUNFLOWERS = 40, T_PINWHEEL = 46, T_BELL = 70;
        protected override string Hook => "winddecor";
        public sealed class Bell { public double A, V, Wait; public int Left; }   // bellS: how far it swings, how fast, until the next stroke, strokes left
        public readonly Dictionary<int, Bell> Bells = new Dictionary<int, Bell>();
        public int Strokes;                            // bellN
        public double Spun;                            // pinA
        double evening; bool ready;                    // bellPrevEve, bellReady
        int seen = -1; double again;                   // when the sunflowers were last planted
        public const float BELL_UP = .7f; public static readonly double[][] BED = { new[] { -.17, -.13 }, new[] { .15, -.15 }, new[] { -.05, .13 }, new[] { .19, .12 } };
        public readonly Part Arrow, Rotor, Stem, Head, Jet, Swing;

        public WindDecor(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 46) : base(land, lands, sites, folk, seed)
        {
            X = Z = -1e3; Arrow = NewPart("rs_wnd_vane", 30, true); Rotor = NewPart("rs_wnd_pin", 60, true); Stem = NewPart("rs_wnd_stem", 240, true); Head = NewPart("rs_wnd_head", 240, true);
            Jet = NewPart("rs_wnd_jet", 160, false, 0xdaf4fb); Swing = NewPart("rs_wnd_bell", 60, true);
        }

        double[] Foot(int c, double up, double ox = 0, double oz = 0)   // over the middle of the cell, ox and oz off it
        {
            double x = c % land.W + .5, z = c / land.W + .5; return M4.T(x + ox + TerraMath.Wdx(x, z), land.CurY[c] + up, z + oz + TerraMath.Wdz(x, z));
        }

        public override void Update(double dt, double t)
        {
            Arrow.N = Rotor.N = Jet.N = Swing.N = 0;
            foreach (int c in folk.CellsOf(T_VANE)) Arrow.Add(M4.Mul(Foot(c, .95), M4.RY(WindA() + Math.PI / 2 + (Reduced ? 0 : Math.Sin(t * 2.3 + c % land.W * 1.7) * .12 * Wind))));
            Pinwheels(dt); Sunflowers(dt); Fountains(t); Ring(dt);
        }

        void Pinwheels(double dt)
        {
            var list = folk.CellsOf(T_PINWHEEL); if (list.Count == 0) return;
            Spun += dt * (Reduced ? .6 : 1) * (1.2 + Wind * 15); double yaw = WindA() + Math.PI;
            foreach (int c in list)
                if (!lands.Hidden(c)) Rotor.Add(M4.Mul(Foot(c, .64, Math.Sin(yaw) * .03, Math.Cos(yaw) * .03), M4.RY(yaw), M4.RZ(Spun + TerraMath.Hash(c % land.W, c / land.W) * 6.283)));
        }

        // planted anew when a decoration has changed, and twice a second for ground that moves under them
        void Sunflowers(double dt)
        {
            var list = folk.CellsOf(T_SUNFLOWERS); if (seen == land.ObjVersion && (again -= dt) > 0) return;
            seen = land.ObjVersion; again = .5; Stem.N = Head.N = 0;
            foreach (int c in list)
            {
                int i = c % land.W, j = c / land.W; double r = folk.DecRot(c), cs = Math.Cos(r), sn = Math.Sin(r);
                for (int q = 0; q < 4; q++)
                {
                    double lx = BED[q][0] * cs + BED[q][1] * sn, lz = -BED[q][0] * sn + BED[q][1] * cs, h = .85 * (.88 + TerraMath.Hash(i + q * 3, j + 7) * .24);
                    Stem.Add(M4.Mul(Foot(c, .06, lx, lz), M4.RY(q), M4.S(1, h, 1)));
                    Head.Add(M4.Mul(Foot(c, .06 + h, lx, lz), M4.RY(-.45 + (TerraMath.Hash(i + q, j) - .5) * .5), M4.RX(-.25)));
                }
            }
        }

        void Fountains(double t)
        {
            foreach (int c in folk.CellsOf(Folk.T_FOUNTAIN))
            {
                int i = c % land.W, j = c / land.W;
                for (int q = 0; q < 4; q++)
                {
                    double u = t * .8 + q * .25 + TerraMath.Hash(i, j), p = u % 1, a = q * 1.571 + Math.Floor(u) * 2.4 + TerraMath.Hash(j, i) * 6, r = .03 + .22 * p, k = (1 - .4 * p) * (land.Canopy != null ? .35 : 1);
                    Jet.Add(M4.Mul(Foot(c, .6 + .5 * p - .92 * p * p, Math.Cos(a) * r, Math.Sin(a) * r), M4.S(k, k, k)));
                }
            }
        }

        void Ring(double dt)
        {
            bool begins = EveNow > .3 && evening <= .3; evening = EveNow;
            foreach (int c in folk.CellsOf(T_BELL))
            {
                if (lands.Hidden(c)) continue;
                if (!Bells.TryGetValue(c, out var b)) Bells[c] = b = new Bell { Left = ready ? 2 : 0, Wait = .4 };
                if (begins) { b.Left = Math.Max(b.Left, 3); b.Wait = Math.Min(b.Wait, .2 + Rand() * .6); }   // bellRing
                if (b.Left > 0 && (b.Wait -= dt) <= 0)
                {
                    b.Left--; b.Wait = 1.7; b.V += (b.A > 0 ? -1 : 1) * (Reduced ? .9 : 2.3); Strokes++;
                    if (Hyp(c % land.W + .5 - CamX(), c / land.W + .5 - CamZ()) < 22 && CamDist() < 45) { Beep(262, 2.6, .03, "sine"); Beep(629, 1.7, .011, "sine"); Beep(786, 1.1, .007, "triangle"); Tell("bell1", "Наступает вечер: звонит колокол"); }
                }
                b.V += (-16 * b.A - 1.1 * b.V) * dt; b.A += b.V * dt; if (Math.Abs(b.A) < .002 && Math.Abs(b.V) < .01) b.A = b.V = 0;
                Swing.Add(M4.Mul(Foot(c, 0), M4.RY(folk.DecRot(c)), M4.T(0, .7, 0), M4.RX(b.A)));
            }
            ready = true;
        }
    }
}
