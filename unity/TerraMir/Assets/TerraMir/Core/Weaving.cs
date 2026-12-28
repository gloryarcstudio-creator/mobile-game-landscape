// The loom and the basket maker's bench (step U57), the prototype's loomGet, loomFolk, loomFinish, updateLooms, bskGet,
// baskFolk, bskFinish and updateBaskets without their sound. At the loom a resident (one at a time, 18..26 s, not late
// in the evening; the rain comes with the weather) throws the shuttle across the warp (1 s, swaying with it) and packs
// the row with the beater (.5 s); after twelve rows the striped runner is rolled up (2.2 s) and laid beside the loom (two
// at most, for 10 minutes), and the next one gets another of four palettes. At the basket a resident (one at a time,
// 18..26 s) weaves a willow rod round the stakes, a row each 1.6 s, swaying with it; after ten rows the basket is lifted
// off (1.8 s) and set beside the bench (three at most, for 10 minutes; what the season brings in it comes with the
// seasons, which the prototype has off). A resident does not stop in the middle of a pass. The first runner and the
// first basket are told once (chronOnce loom1, bask1), and now and then near the camera. The places are in Core/Folk.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Weaving : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U633
        public const string LOOM_TOAST = "Житель соткал полосатый половик", BASK_TOAST = "Житель сплёл корзину из ивовых прутьев";
        public const int LOOM_ROWS = 12, BSK_ROWS = 10;
        public const double LOOM_PASS = 1.5, BSK_PASS = 1.6;
        public static readonly int[][] LOOM_PAL = { new[] { 0xc83c3c, 0xf2e6d0, 0x3a6ab0 }, new[] { 0x4a8a4a, 0xf2c230, 0xe8e0d0 }, new[] { 0x8a4ab0, 0xf08a3a, 0xf2ece0 }, new[] { 0x2a6a8a, 0xd84a3a, 0xf2e6d0 } };
        public static readonly int[] BSK_ROW_COL = { 0xc8a060, 0xa87c48 };
        public static readonly double[][] BSK_SPOT = { new[] { -.31, -.17 }, new[] { -.34, .08 }, new[] { -.1, -.37 } };   // where the baskets stand, x and z by the bench

        public sealed class Rug { public int P; public double Age; }                   // a rolled runner: its palette
        public sealed class Loom { public int N, Pal; public double Sh = .18, Bt, Done; public bool On, Held; public readonly List<Rug> Rolls = new List<Rug>(); }
        public sealed class Ware { public int F = -1; public double Age, Yw; }         // a basket made: the season's fill (-1 none), its turn
        public sealed class Basket { public int N; public double Ang, Done; public bool On, W, Held, Weave; public readonly List<Ware> Made = new List<Ware>(); }

        public readonly Dictionary<int, Loom> LoomS = new Dictionary<int, Loom>();
        public readonly Dictionary<int, Basket> BskS = new Dictionary<int, Basket>();
        public int LoomRows, LoomRugs, BskRows, BskMade;
        public Func<int, bool> NearCam;                  // nearCam(c)
        public Func<int> Season = () => -1;              // seasonNow: off in the prototype
        public event Action<string, float> Toast;
        readonly Folk folk; readonly Lands lands; readonly Random rnd;

        public Weaving(Folk folk, Lands lands, int seed = 23)
        {
            this.folk = folk; this.lands = lands; rnd = new Random(seed);
            folk.LoomFolk = LoomFolk; folk.BaskFolk = BaskFolk;
        }

        double R() => rnd.NextDouble();
        bool Near(int c) => NearCam != null && NearCam(c);

        // loomY(z): the warp's height over the loom at z (it slopes from the beam down to the cloth)
        public static double LoomY(double z) => .42 + (.12 - z) * .2917;

        // ---------- the loom ----------

        // loomGet(c)
        public Loom LoomGet(int c)
        {
            if (!LoomS.TryGetValue(c, out var S)) { S = new Loom { Pal = (int)Math.Floor(R() * 4) }; LoomS[c] = S; }
            return S;
        }

        // loomFolk(f): the shuttle across (1 s, its way eased, every other pass the other way), then the beater (.5 s),
        // the row counted half way through; once the runner is done the weaver leans over it while it is rolled up
        public void LoomFolk(Folk.Person f, double dt)
        {
            int c = f.RestC; var S = LoomGet(c); S.On = true; f.LT += dt; f.RotX = .12;
            if (S.Done > 0) { f.RotZ = 0; f.RotX = .3; if ((S.Done -= dt) <= 0) LoomFinish(c, S); return; }
            double v = f.LT % LOOM_PASS; int cyc = (int)Math.Floor(f.LT / LOOM_PASS);
            if (f.Wait < 1.6 && v < .2) f.LStop = true;
            if (f.LStop) { f.RotZ = 0; S.Bt = 0; return; }
            if (v < 1)
            {
                double e = v * v * (3 - 2 * v), a = cyc % 2 != 0 ? .28 : -.28;
                S.Sh = a - 2 * a * e; S.Bt = 0; f.RotZ = -S.Sh * .5; f.Wait = Math.Max(f.Wait, LOOM_PASS - v + .1);
                return;
            }
            double b = (v - 1) / .5; S.Bt = Math.Sin(Math.PI * b); f.RotZ = 0; f.RotX = .12 + .14 * S.Bt;
            if (b > .5 && f.Lc != cyc)
            {
                f.Lc = cyc; S.N++; LoomRows++; if (Near(c)) this.Beep(210, .08, .02, "triangle", 150);
                if (S.N >= LOOM_ROWS) { S.Done = 2.2; f.Wait = Math.Max(f.Wait, 2.6); }
            }
        }

        // loomFinish(c, S): the runner rolled and laid by, a new palette
        void LoomFinish(int c, Loom S)
        {
            S.Done = 0; S.Rolls.Add(new Rug { P = S.Pal }); if (S.Rolls.Count > 2) S.Rolls.RemoveAt(0);
            S.N = 0; S.Pal = (S.Pal + 1 + (int)Math.Floor(R() * 3)) % 4; LoomRugs++;
            if (folk.ChronOnce("loom1") || Near(c) && R() < .4) Toast?.Invoke(LOOM_TOAST, 3.2f);
            if (Near(c)) this.Beep(660, .2, .01, "triangle", 880);
        }

        // where the beater, the shuttle and each row stand over the loom (updateLooms)
        public static double Fell(Loom S) => .12 - S.N * .019;                      // the cloth's edge
        public static double BeaterZ(Loom S) => Fell(S) - .1 + .1 * S.Bt;
        public static double ShuttleZ(Loom S) => Fell(S) - .04;
        public static double RollK(Loom S) => S.Done > 0 ? Math.Min(1, (2.2 - S.Done) / 2) : 0;   // how far it is rolled up
        // step U1031: while it is rolled up the rug is flat only between these two; they meet where the weaver's hands reach and the roll is not in the weaver's face
        public const double ROLLED = .02; public static double Edge(Loom S) => Fell(S) + (ROLLED - Fell(S)) * RollK(S); public static double Hem(Loom S) => .12 + (ROLLED - .12) * RollK(S);
        public static double RowZ(int k, double roll) { double z0 = .12 - .0095 - k * .019; return .12 - (.12 - z0) * (1 - roll * .95); }

        // ---------- the basket ----------

        // bskGet(c)
        public Basket BskGet(int c)
        {
            if (!BskS.TryGetValue(c, out var S)) { S = new Basket(); BskS[c] = S; }
            return S;
        }

        // baskFolk(f): the rod goes once round the stakes each pass, the row counted at its end; bent over the work, and
        // straightening up while the basket is lifted off
        public void BaskFolk(Folk.Person f, double dt)
        {
            int c = f.RestC; var S = BskGet(c); S.On = true; S.W = false; f.BT += dt; f.RotX = .3;
            if (S.Done > 0) { f.RotZ = 0; f.RotX = .12; if ((S.Done -= dt) <= 0) BskFinish(c, S); return; }
            double v = f.BT % BSK_PASS; int cyc = (int)Math.Floor(f.BT / BSK_PASS);
            if (f.Wait < 1.8 && v < .2) f.BStop = true;
            if (f.BStop) { f.RotZ = 0; return; }
            S.W = true; S.Ang = (cyc + v / BSK_PASS) * 6.283; f.RotZ = Math.Sin(S.Ang) * .08; f.Wait = Math.Max(f.Wait, BSK_PASS - v + .1);
            if (v > BSK_PASS - .15 && f.Bc != cyc)
            {
                f.Bc = cyc; S.N++; BskRows++; if (Near(c)) this.Beep(330 + Voice.Luck() * 50, .05, .005, "triangle", 270);
                if (S.N >= BSK_ROWS) { S.Done = 1.8; f.Wait = Math.Max(f.Wait, 2.2); }
            }
        }

        // bskFinish(c, S)
        void BskFinish(int c, Basket S)
        {
            S.Done = 0; S.N = 0; S.Made.Add(new Ware { F = Season(), Yw = R() * 6.283 }); if (S.Made.Count > 3) S.Made.RemoveAt(0); BskMade++;
            if (folk.ChronOnce("bask1") || Near(c) && R() < .35) Toast?.Invoke(BASK_TOAST, 3.2f);
            if (Near(c)) this.Beep(620, .18, .01, "triangle", 820);
        }

        // the basket being lifted off: how high (updateBaskets)
        public static double LiftY(Basket S) { double e = Math.Min(1, (1.8 - S.Done) / 1.2); return .012 + Math.Sin(Math.PI * e) * .04; }

        // ---------- each frame ----------

        // updateLooms and updateBaskets: a loom no one works lets the beater fall back (3 a second) and finishes rolling a
        // runner; the same for a basket; the runners and baskets laid by are gone after 10 minutes. Held and Weave keep
        // for the drawing whether someone worked it this frame.
        public void Update(double dt)
        {
            foreach (int c in folk.CellsOf(Folk.T_LOOM))
            {
                if (lands.Hidden(c)) continue;
                var S = LoomGet(c); bool on = S.On; S.On = false; S.Held = on;
                if (!on) S.Bt = Math.Max(0, S.Bt - dt * 3);
                if (!on && S.Done > 0 && (S.Done -= dt) <= 0) LoomFinish(c, S);
                for (int q = S.Rolls.Count - 1; q >= 0; q--) if ((S.Rolls[q].Age += dt) > 600) S.Rolls.RemoveAt(q);
            }
            foreach (int c in folk.CellsOf(Folk.T_BASKET))
            {
                if (lands.Hidden(c)) continue;
                var S = BskGet(c); bool on = S.On, wv = S.W; S.On = false; S.W = false; S.Held = on; S.Weave = wv;
                if (!on && S.Done > 0 && (S.Done -= dt) <= 0) BskFinish(c, S);
                for (int q = S.Made.Count - 1; q >= 0; q--) if ((S.Made[q].Age += dt) > 600) S.Made.RemoveAt(q);
            }
        }
    }
}
