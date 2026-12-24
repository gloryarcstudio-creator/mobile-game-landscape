// The night watchman (step U579), the prototype's updateWatch161 (WM, wmStart, wmLeg): once a night (eve over .75), not in rain or a storm
// over .5, the camera within 44. The nearest free resident within 25 of the view walks round up to four houses within 12 of it, each the
// nearest to the last (at least two; those it cannot reach within 40 steps are passed over), stands 2.2 s facing each (stop) and knocks with
// the rattle, every 1.2 s on the way and every .45 s at a house. A fur hat, a lantern on a short arm at the left with a soft glow round it
// and on the ground, the rattle at the right; they hang from where the last frame drew him. He goes home when it grows light (eve under .5).
// The first round near the view goes in the chronicle, with a message. The knocks are not ported, their random is kept. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class NightWatch : ResidentScene
    {
        public static readonly string[] STATES = { "off", "go", "stop" };
        protected override string Hook => "watch161";
        public readonly List<Building> Round = new List<Building>();
        public int House, Knocks; public double To, Swing; public bool Night;     // the house, all knocks; to the next one, the rattle's swing; done this night
        public readonly Part Hat, Lamp, Core, Rattle; public readonly Light Glow, Pool;

        public NightWatch(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 161) : base(land, lands, sites, folk, seed)
        {
            Cool = 30; Hat = NewPart("rs_wm_hat", 1, false); Lamp = NewPart("rs_wm_lamp", 1, false); Core = NewPart("rs_wm_core", 1, false, 0xffd27a); Rattle = NewPart("rs_wm_rattle", 1, false);
            Glow = NewLight(0xffa840, false); Pool = NewLight(0xffb850, true); Glow.Far = 2.2; Glow.Power = .9; Glow.Walks = true;
        }

        public bool Ok() => EveNow > .75 && !(Wet > .5) && CamDist() < 44;   // wmOk

        // to the next house it can reach
        bool Leg()
        {
            for (; House < Round.Count; House++)
            {
                var b = Round[House]; int from = folk.CellOf(F); var way = folk.BfsPath(from, x => sites.InRing(x, b) && land.Obj[x] == 0 && land.Bld[x] == 0 && land.Heights[x] >= 2 && !sites.WaterAt(x), folk.Steps(40)); if (way == null || way.Count > 40) continue;
                St = "go"; Arr = false; W = 0; C = way.Count > 0 ? way[way.Count - 1] : from; X = C % land.W + .5; Z = C / land.W + .5; folk.Send(F, way, Hook); return true;
            }
            return false;
        }

        public bool Start(bool any)
        {
            if (St != "off" || !any && !Ok()) return false;
            double tx = CamX(), tz = CamZ(); var L = sites.List.FindAll(b => b.T == "house" && b.Done && !b.Ruin && !lands.Hidden(land.Idx(b.I, b.J)) && Hyp(b.I + 1 - tx, b.J + 1 - tz) < 12); if (L.Count < 2) return false;
            var f = Nearest(tx, tz, 25, false); if (f == null) return false;
            Round.Clear(); double x = f.X, z = f.Z;
            while (Round.Count < 4 && L.Count > 0)
            {
                Building near = null; double least = 1e9; foreach (var b in L) { double d = Hyp(b.I + 1 - x, b.J + 1 - z); if (d < least) { least = d; near = b; } }
                L.Remove(near); Round.Add(near); x = near.I + 1; z = near.J + 1;
            }
            F = f; House = 0; U = 0; To = .3; Swing = 0; Said = false; if (!Leg()) { F = null; St = "off"; return false; }
            K++; return true;
        }

        void End() { Free(.6, 1); F = null; St = "off"; Round.Clear(); Dark(); }
        void Dark() { Hide(); Glow.On = Pool.On = false; }

        public override void Update(double dt, double t)
        {
            double eve = EveNow;
            if (St == "off") { if (eve < .3) Night = false; if (!Night && Ok() && (Cool -= dt) <= 0) { Cool = 20; if (Start(false)) Night = true; } return; }
            if (St == "go" && Lost(dt) || St != "go" && (Gone || F.State != "idle") || eve < .5) { End(); return; }
            var f = F; var M = Body(f, true); if (St == "go" && Arr) Next("stop", 2.2);   // M: as the last frame drew him
            bool near = Hyp(f.X - CamX(), f.Z - CamZ()) < 15 && CamDist() < 40;
            if (St == "stop") { f.Wait = 99; U += dt; var b = Round[House]; f.Rot = Math.Atan2(b.I + 1 - f.X, b.J + 1 - f.Z); if (U >= 2.2) { House++; if (!Leg()) { End(); return; } } }
            if ((To -= dt) <= 0)
            {
                To = St == "stop" ? .45 : 1.2; Swing = 1; Knocks++; if (near) { double q = 1 + Rand() * .06; Beep(820 * q, .035, .013, "square", 560); Beep(760 * q, .035, .011, "square", 520, .11); }
                if (!Said && near && Knocks > 2) { Said = true; Tell("watch1", "Сторож с фонарём обходит дома и стучит колотушкой"); }   // «Ночью по деревне впервые прошёл сторож с колотушкой»
            }
            Swing = Math.Max(0, Swing - dt * 5); Hide(); Hat.Add(M);
            var lamp = M4.Mul(M, M4.T(-.135, .16, .04), M4.RX(Reduced ? 0 : Math.Sin(t * 5) * .12)); Lamp.Add(lamp); Core.Add(lamp); Rattle.Add(M4.Mul(M, M4.T(.12, .2, .05), M4.RX(-.5 + Swing * .9)));
            // the page has a ball of .085 and a disc of .55; here soft discs of that size
            var p = At(lamp, 0, -.052, 0); Glow.On = Pool.On = true; Glow.X = Pool.X = p[0]; Glow.Y = p[1]; Glow.Z = Pool.Z = p[2]; Pool.Y = land.StandY(f.X, f.Z) + .012; Ball = .085 + (Reduced ? 0 : Math.Sin(t * 9) * .004); Glow.Size = Ball * 2 / .2867;
            Glow.Alpha = .3 * eve; Pool.Alpha = .16 * eve; Pool.Wide = Pool.Long = 1.1;
        }
        public double Ball;                            // the glow's radius
    }
}
