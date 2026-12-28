// Step U1024: the swing swings. On the page whoever rests on it sits askew on a board that never moves, though their card says that they swing. Now they sit down facing the way the swing is turned, take
// the ropes and work themselves up in a few strokes, their legs out on the way forward and in on the way back; before they get up they let it run out, and the board goes on a little by itself. From
// ArtRevision 455 only; Runtime/DecorView draws the board, Runtime/FolkView the hands and legs. The shapes are in Core/SwingSet.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed partial class Folk
    {
        public sealed class Swinging { public double Ang, Wide, Ph; }       // its angle now (three.js rotation.x: below zero it is before the bar), how far it goes, where in its stroke it is
        public readonly Dictionary<int, Swinging> SwingA = new Dictionary<int, Swinging>();
        public const double SWING_FAR = .52, SWING_PACE = 2.55, SWING_STOP = 2.8;      // so far to each side; radians of its stroke a second; so long before they get up they let it run out
        const double SITS = .1480, BACK = -.0060;                          // where the feet of one who sits there would be, over the ground and behind the middle of the board

        bool Swung(int k) => k == T_SWING && land.ArtRevision >= 455;
        void SitSwing(Person f, int c, double a) { f.Swing = true; f.Rot = a; f.X = c % land.W + .5; f.Z = c / land.W + .5; f.SitY = SITS; f.Wait = 14 + R() * 10; f.Rest = true; SwingFolk(f); }

        public void UpdateSwings(double dt)
        {
            if (land.ArtRevision < 455) return;
            foreach (int c in CellsOf(T_SWING))
            {
                if (!SwingA.TryGetValue(c, out var s)) SwingA[c] = s = new Swinging(); Person on = null; foreach (var f in People) if (f.Rest && f.Swing && f.RestC == c) { on = f; break; }
                bool works = on != null && on.Wait > SWING_STOP; if (on != null && s.Wide < .02) s.Ph = 0;      // the first stroke goes back, from where they pushed off
                s.Wide = works ? s.Wide + (SWING_FAR - s.Wide) * Math.Min(1, dt * .42) : s.Wide * Math.Exp(-dt * (on != null ? 1.5 : .8)); if (s.Wide < .002) s.Wide = 0;
                s.Ph += dt * SWING_PACE; s.Ang = s.Wide * Math.Sin(s.Ph);
            }
        }

        // whoever sits there goes with the board
        public void SwingFolk(Person f)
        {
            double a = SwingA.TryGetValue(f.RestC, out var s) ? s.Ang : 0, h = Herds.SWING_BAR - SITS, zz = -h * Math.Sin(a) + BACK * Math.Cos(a);
            f.X = f.RestC % land.W + .5 + Math.Sin(f.Rot) * zz; f.Z = f.RestC / land.W + .5 + Math.Cos(f.Rot) * zz; f.RotX = a; f.SitY = Herds.SWING_BAR - h * Math.Cos(a) - BACK * Math.Sin(a);
        }
        // on a walk the eye stays with the middle of the swing: to and fro with them it would be the world that swings
        public bool SwingMiddle(Person f, out double x, out double z) => Middle(f.Rest && f.Swing ? f.RestC : -1, out x, out z);
        public bool SwingMiddle(Kids.Kid h, out double x, out double z) => Middle(h.St == "play" && (h.Pk == Rides.T_SWINGBOAT || h.Pk == Rides.T_HORSE) ? h.Play : -1, out x, out z);
        bool Middle(int c, out double x, out double z) { x = z = 0; if (c < 0 || land.ArtRevision < 455) return false; double i = c % land.W + .5, j = c / land.W + .5; x = i + TerraMath.Wdx(i, j); z = j + TerraMath.Wdz(i, j); return true; }
        // how far they stretch their legs (1) or tuck them in (-1)
        public double Stretch(Person f) => f.Swing && SwingA.TryGetValue(f.RestC, out var s) ? -Math.Cos(s.Ph) * s.Wide / SWING_FAR : 0;
    }
}
