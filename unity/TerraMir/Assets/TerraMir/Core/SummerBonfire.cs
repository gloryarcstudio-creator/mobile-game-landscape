// The summer bonfire (step U618), the prototype's updateSeaDec in the summer, seekDec and updateLanterns: once the settlement is on its feet a bonfire is
// laid on a free cell by the hall (decPick: near it, not before its door, with room round it). It burns all day and lights the ground in the evening
// (eve over .35), when idle residents come to it, five at most, every other time one would wander, and warm themselves for 4..8 s. After dusk (eve over
// .5), not in the rain, paper lanterns rise from it every 1.4..2.6 s, sixteen at most, and drift away for 17 s. The first goes in the chronicle, with
// a message. The maypole, the harvest and the fir of the other seasons are not ported: here it is always summer. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed partial class SummerBonfire : OutingScene
    {
        public const int LANTERNS = 16, ROUND = 5;     // LAN_N; how many may stand round it
        const double LIFE = 17;
        protected override string Hook => "dec41";
        public Func<bool> Will;                        // the settlement is on its feet (goalIdx over 1; null: yes)
        public Func<int, bool> Dug;                    // a cell being dug (null: none)
        public Func<double> RainK = () => 0;           // weather.k in the rain, else 0
        public sealed class Lantern { public double X, Y, Z, Vy, Ph, Life, From; public Folk.Person By; }
        public readonly List<Lantern> Lanterns = new List<Lantern>();
        public double Look, Pop = 1, Let;              // decT, decPop, lanT
        public double[] Flame = { 1, 1, 1, 0 };        // how the flame stands: its stretch x, y, z and its turn
        public readonly Light Pool, Halo;
        public readonly Part Hearth, Flames, Inner, Heart, Paper, Rim, Lit;

        public SummerBonfire(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 41) : base(land, lands, sites, folk, seed)
        {
            Hearth = NewPart("rs_dec_fire", 1, true); Flames = NewPart("rs_dec_flame", 1, false, 0xff7a1f, .92); Inner = NewPart("rs_dec_flame2", 1, false, 0xffc23a, .92); Heart = NewPart("rs_dec_flame3", 1, false, 0xfff1a0, .92);
            Paper = NewPart("rs_lan_paper", LANTERNS, false, 0xffc066); Rim = NewPart("rs_lan_rim", LANTERNS, false, 0xe39a4c); if (Handwork.On(land)) Lit = NewPart("own_lantern", LANTERNS, false, 0xffc066);
            Pool = NewLight(0xffe5ad, true); Halo = NewLight(0xffb25a, false); for (int k = 0; k < LANTERNS; k++) NewLight(0xffa040, false); Pool.Far = 3.4; Pool.Power = 1.35;
        }

        public bool Shown => C >= 0;                   // decShown
        public override bool Takes(int c) => c == C && C >= 0 || base.Takes(c);

        bool Good(int c, Building h) => c >= 0 && land.Heights[c] == land.Heights[land.Idx(h.I, h.J)] && land.Bld[c] == 0 && land.Obj[c] == 0 && !land.Thorny(c) && land.BridgeAt[c] == 0 && land.Rock[c] == 0 && land.StairCell[c] == 0
            && land.Path[c] == 0 && !lands.Hidden(c) && !(Dug != null && Dug(c));   // decOk

        int Pick(Building h)   // decPick
        {
            int best = -1; double least = 1e9;
            for (int j = h.J - 3; j <= h.J + 4; j++)
                for (int i = h.I - 3; i <= h.I + 4; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j), dx = Math.Max(Math.Max(h.I - i, 0), i - h.I - 1), dz = Math.Max(Math.Max(h.J - j, 0), j - h.J - 1), d = Math.Max(dx, dz), room = 0; if (d < 1 || !Good(c, h)) continue;
                    for (int y = j - 1; y <= j + 1; y++)
                        for (int x = i - 1; x <= i + 1; x++) if (land.Inb(x, y) && (x != i || y != j)) { int e = land.Idx(x, y); if (land.Heights[e] >= 2 && land.Bld[e] == 0 && land.Obj[e] == 0) room++; }
                    double k = d * 10 + (j > h.J + 1 && dx <= 1 ? 30 : 0) + (j < h.J ? 12 : 0) - (j == h.J + 1 ? 4 : 0) - room * 2 + TerraMath.Hash(i, j); if (k < least) { least = k; best = c; }
                }
            return best;
        }

        bool Near(int c) => Shown && c != C && Math.Abs(c % land.W - C % land.W) <= 1 && Math.Abs(c / land.W - C / land.W) <= 1;   // decRing

        public override bool Wander(Folk.Person f)   // seekDec
        {
            if (!Shown || Rand() >= (EveNow > .35 ? .55 : 0) || Goers.Count >= ROUND) return false;
            var way = folk.BfsPath(folk.CellOf(f), c => Near(c) && land.Obj[c] == 0 && land.Bld[c] == 0 && land.BridgeAt[c] == 0 && land.Heights[c] >= 2 && Empty(c), folk.Steps(18)); if (way == null || way.Count > 18) return false;
            SetOut(new Goer(), f, way); return true;
        }
        protected override bool Settle(Goer g)
        {
            if (!Near(g.C) || land.Obj[g.C] != 0) return false;
            var f = g.F; double x = C % land.W + .5, z = C / land.W + .5, a = Math.Atan2(g.C % land.W + .5 - x, g.C / land.W + .5 - z);
            f.X = x + Math.Sin(a) * .8; f.Z = z + Math.Cos(a) * .8; f.Rot = a + Math.PI; f.SitY = 0; g.Stay = 4 + Rand() * 4; return true;
        }

        public override void Update(double dt, double t)
        {
            Hide(); foreach (var l in Lights) l.On = false; Keep(dt, Shown);
            if ((Look -= dt) <= 0)
            {
                Look = .5; var h = sites.Hall;
                if (h == null || h.T != "hall" || !h.Done || Will != null && !Will()) C = -1; else if (!Good(C, h)) { C = Pick(h); Pop = 0; }
            }
            if (land.Kerbs != null) land.Kerbs.Fire = C;      // step U917
            if (Shown) Burn(dt, t);
            if (Handwork.On(land)) Launch(dt, t); else Release(dt, t); St = Shown || Lanterns.Count > 0 ? "left" : "off";   // it stands there for good: not in the way of the yard's scenes
        }

        void Burn(double dt, double t)   // updateSeaDec
        {
            double x = C % land.W + .5, z = C / land.W + .5, s = 1, m = Reduced ? .4 : 1, wet = 1 - RainK() * .6; if (Pop < 1) { Pop = Math.Min(1, Pop + dt * 1.6); double e = Pop - 1; s = Math.Max(.01, 1 + 2.2 * e * e * e + 1.2 * e * e); }
            double wx = x + TerraMath.Wdx(x, z), wz = z + TerraMath.Wdz(x, z), y = land.CurY[C]; var at = M4.Mul(M4.T(wx, y, wz), M4.S(s, s, s)); Hearth.Add(at); if (land.Kerbs != null) land.Around.Tell(null, wx, y, wz, 0, 1, 0, Kerbs.HEARTH * 2 + .08);      // step U1174: across, not half of it: people stood on its stones, a sleeve in the flames
           
            Flame = new[] { 1 + .08 * Math.Sin(t * 7) * m, 1 + (.2 * Math.Sin(t * 9.3) + .1 * Math.Sin(t * 15.1)) * m, 1 + .08 * Math.Cos(t * 8) * m, t * 1.3 * m };
            var flame = M4.Mul(at, M4.RY(Flame[3]), M4.S(Flame[0], Flame[1], Flame[2])); Flames.Add(flame); Inner.Add(flame); Heart.Add(flame);
            Pool.On = Halo.On = true; Pool.X = Halo.X = wx; Pool.Z = Halo.Z = wz; Pool.Y = y + .06 * s; Halo.Y = y + .34 * s; Pool.Wide = Pool.Long = 2.16 * s; Halo.Size = .6 / .2867 * s;
            Pool.Alpha = (.04 + .36 * EveNow) * wet * (1 + .12 * Math.Sin(t * 11) * m); Halo.Alpha = (.02 + .16 * EveNow) * wet;
        }

        void Release(double dt, double t)   // updateLanterns
        {
            if (Shown && EveNow > .5 && !(RainK() > 0) && (Let -= dt) <= 0 && Lanterns.Count < LANTERNS)
            {
                Let = 1.4 + Rand() * 1.2; double x = C % land.W + .5 + (Rand() - .5) * 1.4, z = C / land.W + .5 + (Rand() - .5) * 1.4;
                Lanterns.Add(new Lantern { X = x, Z = z, Y = land.CurY[C] + .45, Vy = .28 + Rand() * .12, Ph = Rand() * 6.283 }); Tell("lant1", "Жители запускают в небо фонарики");   // «Летним вечером жители запустили в небо фонарики»
            }
            for (int k = Lanterns.Count - 1; k >= 0; k--)
            {
                var q = Lanterns[k]; q.Life += dt; if (q.Life > LIFE) { Lanterns.RemoveAt(k); continue; }
                q.Y += q.Vy * dt; q.X += (.07 + Math.Sin(t * .5 + q.Ph) * .05) * dt; q.Z += Math.Cos(t * .4 + q.Ph) * .04 * dt;
            }
            for (int k = 0; k < Lanterns.Count; k++)
            {
                var q = Lanterns[k]; var m = M4.Xyz(q.X, q.Y, q.Z, 0, q.Ph, Math.Sin(t * 1.3 + q.Ph) * .08, Math.Max(.01, Math.Min(1, q.Life * 2) * Math.Min(1, (LIFE - q.Life) / 3))); Paper.Add(m); Rim.Add(m);
                var l = Lights[2 + k]; l.On = true; l.X = q.X; l.Y = q.Y; l.Z = q.Z; l.Size = .75; l.Alpha = .75;
            }
        }
    }
}
