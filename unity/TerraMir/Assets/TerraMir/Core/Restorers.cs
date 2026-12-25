// Step U843: people at the old places of the archipelago (Core/Mysteries). While a place is being restored a mason knocks at its stones, a carpenter saws at the trestle and a third brings boards or stones
// from the heap; once it stands again somebody has come to it: two sit by the fire of the settlers' circle, a traveller goes through the frost's gate, a woodman brings boards to the tower's door. They are of
// no settlement's number (as the raftsman and the balloonist are), so a place on an island without a bridge has them too. Measures are of the place, from its middle; z goes towards the player.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Restorers
    {
        public const int EACH = 3, FIRST = 131;                 // so many at most at a place; their looks and limbs come after those of the residents
        public const double MID = 1.46;                         // where the carpenter stands: the log lies at 1.16
        public sealed class Man
        {
            public int Place, Q, Look; public double X, Z, Up, Turn, Beat; public Figure.Stance St; public Figure.Hands Hands; public string Tool = "";      // Tool: hammer, saw, board, stone; Up: over the place's ground
            internal double Wait, Tx, Tz, Going; internal int Step;
            public int Col => Folk.Cols[(Place * 5 + Q * 3 + 1) % Folk.Cols.Length];
        }

        // where the mason stands and what he looks at: x, z, x, z
        static readonly double[][] KNOCK =
        {
            new[] { -.52, .50, -1.0, -.1, .46, .56, 1.0, .2 }, new[] { -.16, -.12, -.75, .1, .18, .02, .75, .1 }, new[] { -1.10, .08, -.5, .1, -1.08, -.36, -.5, -.3 }, new[] { -1.14, .06, -.5, .1, -1.10, -.42, -.5, -.2 },
            new[] { -1.18, .10, -.4, .1, -1.12, -.40, -.4, -.2 }, new[] { -1.44, .32, -.5, .1, -1.44, -.28, -.5, -.1 }, new[] { -.80, .52, -.2, .4, -.88, -.06, -.2, -.1 }
        };
        static bool Stones(int k) => Mysteries.LIST[k].Stone > Mysteries.LIST[k].Planks + Mysteries.LIST[k].Wood;

        readonly Mysteries old; int[] stage = new int[0];
        public readonly List<Man> Men = new List<Man>();
        public Restorers(Mysteries old) { this.old = old; }

        public void Update(double dt, double t)
        {
            bool same = stage.Length == old.Stage.Length; for (int k = 0; same && k < stage.Length; k++) same = stage[k] == Kind(k); if (!same) Come();
            foreach (var m in Men) if (old.Stage[m.Place] == Mysteries.WORK) Work(m, dt, t); else Rest(m, dt, t);
        }
        int Kind(int k) => !old.Open(k) ? 0 : old.Stage[k] == Mysteries.WORK ? 1 : old.Stage[k] >= Mysteries.READY ? 2 : 0;      // who is there
        void Come()
        {
            var was = stage; stage = new int[old.Stage.Length];
            for (int k = 0; k < stage.Length; k++)
            {
                stage[k] = Kind(k); if (k < was.Length && was[k] == stage[k]) continue; int place = k; Men.RemoveAll(m => m.Place == place); int n = stage[k] == 1 ? EACH : stage[k] == 2 ? Guests(k) : 0;
                for (int q = 0; q < n; q++) { var m = new Man { Place = k, Q = q, Look = FIRST + k * EACH + q, Step = -1 }; Men.Add(m); if (stage[k] == 1) Work(m, 0, 0); else Rest(m, 0, 0); }
            }
        }
        static int Guests(int k) => k == 0 ? 3 : 1;

        static double Way(double dx, double dz) => Math.Atan2(dx, dz);
        static void Face(Man m, double way, double dt) { double d = Math.IEEERemainder(way - m.Turn, 2 * Math.PI); m.Turn += dt <= 0 ? d : d * Math.Min(1, dt * 7); }
        // a step on the way; true: it is there
        static bool Go(Man m, double x, double z, double pace, double dt, double t)
        {
            double dx = x - m.X, dz = z - m.Z, far = Math.Sqrt(dx * dx + dz * dz); if (far < .015) { m.X = x; m.Z = z; return true; }
            double go = Math.Min(far, pace * dt); m.X += dx / far * go; m.Z += dz / far * go; Face(m, Way(dx, dz), dt); m.Beat = t * 11 + m.Look; return false;
        }
        static void Set(Man m, double x, double z, double way) { m.X = x; m.Z = z; m.Turn = way; }

        void Work(Man m, double dt, double t)
        {
            m.St = Figure.Stance.Stand; m.Up = 0;
            if (m.Q == 0)      // the mason, by turns at two sides
            {
                var at = KNOCK[m.Place]; int s = Math.Max(0, m.Step) % 2 * 4; if (m.Step < 0) { m.Step = 0; Set(m, at[0], at[1], Way(at[2] - at[0], at[3] - at[1])); m.Wait = 9; }
                m.Tool = "hammer"; m.Hands = Figure.Hands.Down; if (!Round(m, at[s], at[s + 1], dt, t)) return;
                Face(m, Way(at[s + 2] - m.X, at[s + 3] - m.Z), dt); double b = t % 5.2; m.Hands = b < 3.9 ? Figure.Hands.Work : Figure.Hands.Down; m.Beat = t * 5.5; if ((m.Wait -= dt) <= 0) { m.Step++; m.Wait = 9 + 5 * TerraMath.Hash(m.Step, m.Place); }
            }
            else if (m.Q == 1) { if (m.Step < 0) { m.Step = 0; Set(m, MID, .23, -Math.PI / 2); } m.Hands = Figure.Hands.Hold; m.Tool = "saw"; m.Beat = t * 4; }      // the carpenter at the trestle
            else Carry(m, .55, m.Place == 6 ? -.55 : -.95, m.Place == 0 ? 1.32 : 1.47, dt, t);      // boards or stones from the heap to the place and empty-handed back
        }
        static void Carry(Man m, double from, double to, double line, double dt, double t)
        {
            if (m.Step <= 0 && m.Tool == "" && m.Going == 0) { m.Going = 1; m.Step = 0; Set(m, from, line, 0); m.Wait = 1; } int side = Math.Sign(from - to);
            bool laden = m.Step == 1 || m.Step == 2; m.Tool = laden ? Stones(m.Place) ? "stone" : "board" : ""; m.Hands = m.Step == 3 ? Figure.Hands.Down : Figure.Hands.Hold;
            if (m.Step == 0) { Face(m, Way(.35 * side, -.35), dt); m.Beat = t * 4; if ((m.Wait -= dt) <= 0) { m.Step = 1; m.Wait = 1.3; } }
            else if (m.Step == 1) { if (Go(m, to, line, .34, dt, t)) m.Step = 2; }
            else if (m.Step == 2) { Face(m, Way(.2 * side, -.9), dt); m.Beat = t * 4; if ((m.Wait -= dt) <= 0) m.Step = 3; }
            else if (Go(m, from, line, .46, dt, t)) { m.Step = 0; m.Wait = 1.6; }
        }
        // the mason's way from side to side goes about the middle, where the stones are; within the circle and at the frost's gate straight through
        static bool Round(Man m, double x, double z, double dt, double t)
        {
            if (m.Place <= 1 || (m.X - x) * (m.X - x) + (m.Z - z) * (m.Z - z) < .3) return Go(m, x, z, .36, dt, t);
            double a = Math.Atan2(m.Z, m.X), b = Math.Atan2(z, x), d = Math.IEEERemainder(b - a, 2 * Math.PI); if (d < 0 && a > 0 && a + d < -.3) d += 2 * Math.PI; if (Math.Abs(d) < .12) return Go(m, x, z, .36, dt, t);
            double n = a + Math.Sign(d) * .25, r = Math.Min(1.44 / Math.Max(Math.Abs(Math.Cos(n)), Math.Abs(Math.Sin(n))), 1.62); Go(m, Math.Cos(n) * r, Math.Sin(n) * r, .36, dt, t); return false;
        }

        void Rest(Man m, double dt, double t)
        {
            m.Tool = ""; m.St = Figure.Stance.Stand; m.Hands = Figure.Hands.Down; m.Up = 0; m.Beat = t * 3 + m.Look; bool first = m.Step < 0; if (first) m.Step = 0;
            switch (m.Place)
            {
                case 0:      // by the fire: two on the benches, a third tells them something
                    if (m.Q < 2) { int s = m.Q == 0 ? -1 : 1; Set(m, s * .60, .765, Way(-s * .60, -.765)); m.St = Figure.Stance.Sit; m.Up = .125; m.Hands = Figure.Hands.Knees; }
                    else { Set(m, .02, 1.12, Math.PI); m.Hands = t % 23 < 15 ? Figure.Hands.Talk : Figure.Hands.Down; m.Beat = t * 9; } break;
                case 1:      // through the gate and back
                    if (first) { Set(m, 0, 1.40, Math.PI); m.Wait = 3; } if (m.Wait > 0) { m.Wait -= dt; m.Hands = m.Step % 2 == 0 && m.Wait > 1 ? Figure.Hands.Wave : Figure.Hands.Down; m.Beat = t * 9; break; }
                    if (Go(m, 0, m.Step % 2 == 0 ? -1.36 : 1.40, .30, dt, t)) { m.Step++; m.Wait = 5 + 4 * TerraMath.Hash(m.Step, 3); } break;
                case 2: Set(m, .02, .56, 0); m.St = Figure.Stance.Sit; m.Up = .145; m.Hands = Figure.Hands.Knees; break;      // on the edge of the floor, over the steps
                case 3: Carry(m, -.72, .16, 1.24, dt, t); if (m.Tool != "") m.Tool = "board"; break;      // from the woodpile to the door
                case 4: Set(m, -.12, 1.34, .25 * Math.Sin(t * .21)); m.Hands = t % 31 < 4 ? Figure.Hands.Wave : Figure.Hands.Down; m.Beat = t * 9; break;      // by the bell, out to sea
                case 5: Set(m, -.42, 1.44, Way(.42, -1.44)); m.Hands = t % 27 < 6 ? Figure.Hands.Talk : Figure.Hands.Down; break;      // reads the dial
                default: Set(m, -.98, .72, Way(.98, -.72)); m.Hands = t % 29 < 4 ? Figure.Hands.Wave : Figure.Hands.Down; m.Beat = t * 9; break;      // before the ship
            }
        }
    }
}
