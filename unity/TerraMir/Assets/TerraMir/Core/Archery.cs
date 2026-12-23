// The archery target (step U59), the prototype's arcGet, arcShoot, arcFolk and updateArchery without their sound. A
// resident (one at a time, 18..26 s, not in the evening; the rain comes with the weather) stands at the line and shoots
// four arrows a round (each 1.7 s: turning to the target, drawing the string, the shot), walks to the target, pulls the
// arrows out one by one, walks back and starts again; a round is 10.4 s and keeps the archer to its end. A better or
// worse hand (by the resident) spreads the arrows; one in fourteen misses the straw and sticks in the ground. The first
// bullseye is told once (chronOnce arc1), and now and then near the camera. The place is in Core/Folk.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Archery : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U633
        public const string BULL_TOAST = "В яблочко! Житель метко стреляет из лука", SHOT_TOAST = "Житель стреляет из лука по мишени";
        public const double ARC_SHOT = 1.7, ARC_SHOOT = 6.8, ARC_CYC = 10.4, FLY = .28;

        public sealed class Arrow { public double X0, Y0, Z0, X, Y, Z, Yw, Pt, F; public bool Hit; }   // on the target's decoration
        public sealed class Target { public readonly List<Arrow> Arrows = new List<Arrow>(); public bool On; public Folk.Person Hand, Shooter; }

        public readonly Dictionary<int, Target> ArcS = new Dictionary<int, Target>();
        public int Shots, Bulls, Miss, Pulled;
        public Func<int, bool> NearCam;                  // nearCam(c)
        public event Action<string, float> Toast;
        readonly Folk folk; readonly LandShape land; readonly Lands lands; readonly Random rnd;

        public Archery(Folk folk, LandShape land, Lands lands, int seed = 31)
        {
            this.folk = folk; this.land = land; this.lands = lands; rnd = new Random(seed);
            folk.ArcFolk = ArcFolk;
        }

        double R() => rnd.NextDouble();
        bool Near(int c) => NearCam != null && NearCam(c);
        bool ArcOk() => folk.ArcOk();   // not in the evening, nor in the rain (step U80)

        // arcGet(c)
        public Target Get(int c)
        {
            if (!ArcS.TryGetValue(c, out var S)) { S = new Target(); ArcS[c] = S; }
            return S;
        }

        // arcShoot(c, S, f): from the bow (.04, .3, .19) at a point of the straw (or of the ground), the arrow's tip stopping
        // .13 short of it
        void Shoot(int c, Target S, Folk.Person f)
        {
            double sk = .6 + .5 * ((f.Ph * 7.3) % 1), tx, ty, tz; bool miss = R() < .07;
            if (miss) { tx = (R() < .5 ? -1 : 1) * (.25 + R() * .08); ty = .015; tz = -.45; Miss++; }
            else { double rr = Math.Min(.2, .2 * sk * Math.Sqrt(R())), a = R() * 6.283; tx = Math.Cos(a) * rr; ty = .42 + Math.Sin(a) * rr; tz = -.33; }
            const double bx = .04, by = .3, bz = .19;
            double dx = tx - bx, dy = ty - by, dz = tz - bz, d = Math.Sqrt(dx * dx + dy * dy + dz * dz);
            S.Arrows.Add(new Arrow
            {
                X0 = bx - dx / d * .13, Y0 = by - dy / d * .13, Z0 = bz - dz / d * .13, X = tx - dx / d * .13, Y = ty - dy / d * .13, Z = tz - dz / d * .13,
                Yw = Math.Atan2(dx, dz), Pt = -Math.Atan2(dy, Math.Sqrt(dx * dx + dz * dz))
            });
            Shots++;
            bool bull = !miss && Math.Sqrt(tx * tx + (ty - .42) * (ty - .42)) < .045;
            if (bull) Bulls++;
            if (Near(c)) this.Beep(240, .08, .02, "triangle", 120);
            if (bull) { if (folk.ChronOnce("arc1") || Near(c) && R() < .4) Toast?.Invoke(BULL_TOAST, 3f); }
            else if (Near(c) && R() < .04) Toast?.Invoke(SHOT_TOAST, 2.6f);
        }

        // arcFolk(f, dt, t): the round; near the end of the visit (or once it is evening) the archer stops at a round's start
        public void ArcFolk(Folk.Person f, double dt, double t)
        {
            int c = f.RestC; var S = Get(c); S.On = true; S.Hand = f; f.AT += dt;
            double r = Decor.QuarterTurns(c % land.W, c / land.W) * Math.PI / 2;
            double v = f.AT % ARC_CYC, bob = Math.Abs(Math.Sin(t * 10 + f.Ph)) * .02; int cyc = (int)Math.Floor(f.AT / ARC_CYC);
            f.SitY = 0; f.RotX = 0; f.Ad = 0; f.AN = false; f.Aw = false;
            if (f.Ac != cyc) { f.Ac = cyc; f.AP = 0; }
            if (v < ARC_SHOOT)
            {
                folk.BanLocal(c, 0, .44, out f.X, out f.Z); f.Rot = r + Math.PI;
                if (v < .3 && (f.Wait < 2 || !ArcOk()) && !f.AStop) { f.AStop = true; f.Wait = Math.Min(f.Wait, 1); }
                if (f.AStop) return;
                int k = (int)Math.Floor(v / ARC_SHOT); double w = v - k * ARC_SHOT;
                f.Aw = true; f.Wait = Math.Max(f.Wait, ARC_CYC - v + .2);
                if (w < .3) { f.Rot = r + Math.PI - .35 * Math.Sin(Math.PI * w / .3); return; }
                if (w < 1.15) { double e = Math.Min(1, (w - .3) / .6); f.AN = true; f.Ad = .12 * e * e * (3 - 2 * e); return; }
                if (f.Ak != cyc * 8 + k) { f.Ak = cyc * 8 + k; Shoot(c, S, f); }
                f.RotX = w < 1.3 ? -.06 : 0;
                return;
            }
            if (v < 7.8) { folk.BanLocal(c, 0, .44 - .64 * (v - 6.8), out f.X, out f.Z); f.Rot = r + Math.PI; f.SitY = bob; f.Wait = Math.Max(f.Wait, 3); return; }
            if (v < 9.2)
            {
                folk.BanLocal(c, 0, -.2, out f.X, out f.Z); f.Rot = r + Math.PI; f.RotX = .12;
                int want = (int)Math.Floor((v - 7.95) / .3) + 1;
                while (v > 7.95 && f.AP < want && S.Arrows.Count > 0) { S.Arrows.RemoveAt(0); f.AP++; Pulled++; if (Near(c)) this.Beep(520 + Voice.Luck() * 80, .05, .006, "triangle", 380); }
                if (v > 9.05 && S.Arrows.Count > 0) { Pulled += S.Arrows.Count; S.Arrows.Clear(); }
                f.Wait = Math.Max(f.Wait, 1.6);
                return;
            }
            if (v < 10.2) { folk.BanLocal(c, 0, -.2 + .64 * (v - 9.2), out f.X, out f.Z); f.Rot = r; f.SitY = bob; f.Wait = Math.Max(f.Wait, .6); return; }
            folk.BanLocal(c, 0, .44, out f.X, out f.Z); f.Rot = r + Math.PI;
        }

        // where an arrow is: flying (.28 s, a little arc) or in the straw
        public static void At(Arrow A, out double x, out double y, out double z)
        {
            double e = Math.Min(1, A.F / FLY);
            if (e >= 1) { x = A.X; y = A.Y; z = A.Z; return; }
            x = A.X0 + (A.X - A.X0) * e; y = A.Y0 + (A.Y - A.Y0) * e + Math.Sin(Math.PI * e) * .03; z = A.Z0 + (A.Z - A.Z0) * e;
        }

        // updateArchery: who holds the bow this frame (else it lies by the target); the arrows fly
        public void Update(double dt)
        {
            foreach (int c in folk.CellsOf(Folk.T_ARCHERY))
            {
                if (lands.Hidden(c)) continue;
                var S = Get(c); bool on = S.On; S.On = false;
                S.Shooter = on ? S.Hand : null; if (!on) S.Hand = null;
                foreach (var A in S.Arrows) if (A.F < FLY) { A.F += dt; if (A.F >= FLY) { A.Hit = true; if (Near(c)) this.Beep(150, .07, .03, "square", 90); } }
            }
        }
    }
}
