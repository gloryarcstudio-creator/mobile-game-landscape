// Step U1286: who lives in a castle of sand: a shore crab that digs itself out of the mound, walks sideways between the towers, and lifts its claws when it is touched. The rules only; Core/Sandlife draws it.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Sandcrab
    {
        public const double SIZE = .68, DEEP = .044, PEEPS = 1.3, RISES = .45, WAVES = 1.25, SPEED = .115, HURRY = .26;      // how large by the crab of the shore; so deep it sits in the sand; seconds: it looks out, climbs out, lifts its claws; how fast it walks
        public static readonly string[] LINES =
        {
            "Клешни кверху: это он так здоровается.",
            "За проход по мосту берёт одну ракушку. Сдачи не даёт.",
            "Говорит, что потолки низкие, зато вид на море.",
            "Уже заказал шторы. Ждёт отлива.",
            "Ночью сторожит замок. Днём тоже, но с закрытыми глазами.",
            "Ходит боком, чтобы никого не толкнуть.",
            "Просит передать: башня удалась.",
            "Спрашивает, где тут вешают полотенце.",
        };
        public string St = "in"; public double U, V, Up = -DEEP, Rot, Raise, T; public int Cell = -1, Met; double wait = 3; int walks; readonly List<int> way = new List<int>();
        public bool Seen => St != "in"; public string Line => Met == 0 ? "" : LINES[(Met - 1) % LINES.Length];

        static bool Free(Sandwork w, int c) => c >= 0 && w.First(c) == null && !w.Has(c, Sandwork.Is.Sprig) && !w.Has(c, Sandwork.Is.Shell) && !w.Has(c, Sandwork.Is.Pebbles);
        // one sees it there: nothing stands before it
        static bool Open(Sandwork w, int c) { for (int k = 0; k < 2; k++) { c = Sandwork.Beside(c, 1); if (c < 0) return true; if (w.First(c) != null) return false; } return true; }
        static double Mod(double a) { a %= 2 * Math.PI; return a > Math.PI ? a - 2 * Math.PI : a < -Math.PI ? a + 2 * Math.PI : a; }
        void To(string st) { St = st; T = 0; }
        // it is touched; true: it has noticed
        public bool Poke() { if (!Seen || St is "wave" or "dig") return false; Met++; walks = 0; To("wave"); return true; }

        public void Update(Sandwork w, double dt, Func<double> dice)
        {
            T += dt; double raise = St == "wave" ? 1.15 + .30 * Math.Sin(T * 17) : St == "stand" ? .10 + .16 * Math.Max(0, Math.Sin(T * 2.6)) : St == "walk" ? .18 : 0; Raise += (raise - Raise) * Math.Min(1, dt * 12);
            if (St is "wave" or "stand") { double turn = Mod(.25 * Math.Sin(Met * 2.1 + Cell) - Rot); if (St == "wave" || Math.Abs(turn) > Math.PI / 2) Rot += turn * Math.Min(1, dt * (St == "wave" ? 9 : 3)); }      // its face to who looks
            switch (St)
            {
                case "in":
                    Up = -DEEP; if (T < wait) return; var free = new List<int>(); for (int c = 0; c < Sandwork.CELLS; c++) if (Free(w, c)) free.Add(c); if (free.Exists(c => Open(w, c))) free.RemoveAll(c => !Open(w, c)); if (free.Count == 0) { T = 0; wait = 8; return; } Cell = free[(int)(dice() * free.Count) % free.Count]; Sandlife.Middle(Cell, out U, out V); Rot = (dice() - .5) * 1.2; walks = 2 + (int)(dice() * 3); To("peep"); break;
                case "peep": Up = -DEEP + DEEP * .42 * Math.Min(1, T / .3); if (T > PEEPS) To("rise"); break;
                case "rise": { double k = Math.Min(1, T / RISES); Up = -DEEP * .58 * (1 - k) + .010 * Math.Sin(Math.PI * k); if (k >= 1) { Up = 0; To("stand"); wait = .8 + dice(); } break; }
                case "stand":
                    Up = 0; if (T < wait) return; if (walks-- <= 0) { To("dig"); return; } if (!Plan(w, dice)) { To("dig"); return; } To("walk"); break;
                case "walk":
                {
                    if (way.Count == 0) { wait = .7 + 1.6 * dice(); To("stand"); return; } if (!Free(w, way[0])) { way.Clear(); return; } Sandlife.Middle(way[0], out double tu, out double tv); double du = tu - U, dv = tv - V, far = Math.Sqrt(du * du + dv * dv), step = (Met > 0 && walks == 0 ? HURRY : SPEED) * dt; if (far > 1e-6) { double side = Math.Atan2(-dv, du), turn = Mod(side - Rot); if (Math.Abs(turn) > Math.PI / 2) turn = Mod(turn + Math.PI); Rot += turn * Math.Min(1, dt * 9); } if (far <= step) { U = tu; V = tv; Cell = way[0]; way.RemoveAt(0); } else { U += du / far * step; V += dv / far * step; } Up = .0016 * Math.Abs(Math.Sin(T * 21)); break;
                }
                case "wave": Up = .012 * Math.Abs(Math.Sin(Math.PI * 2 * T / WAVES)) * (T < WAVES ? 1 : 0); if (T > WAVES) { Up = 0; walks = 0; if (Plan(w, dice)) To("walk"); else To("dig"); } break;
                case "dig": { double k = Math.Min(1, T / .6); Up = -DEEP * k * k; if (k >= 1) { wait = 4 + 6 * dice(); To("in"); } break; }
            }
        }
        // up to four cells on, never back the same way at once
        bool Plan(Sandwork w, Func<double> dice) { way.Clear(); int at = Cell, came = -1, n = 2 + (int)(dice() * 3); for (int k = 0; k < n; k++) { var next = new List<int>(); for (int s = 0; s < 4; s++) { int c = Sandwork.Beside(at, s); if (c >= 0 && c != came && Free(w, c)) next.Add(c); } if (next.Exists(c => Open(w, c))) next.RemoveAll(c => !Open(w, c)); if (next.Count == 0) break; came = at; at = next[(int)(dice() * next.Count) % next.Count]; way.Add(at); } return way.Count > 0; }
    }

    public static partial class Herds
    {
        // the windows of a round and of a square tower with a light behind them: laid over the dark ones of Core/Sandware
        static void Sdpane(Sculpt m, double[] at, double[] way, double wide, double high) => Posed(m, at, way, C(0, 1, 0), q => { var rim = new double[9][]; rim[0] = C(-wide, .0012, -high); rim[1] = C(wide, .0012, -high); for (int k = 0; k < 7; k++) { double a = Math.PI * k / 6; rim[2 + k] = C(Math.Cos(a) * wide, .0012, high * .35 + Math.Sin(a) * wide); } Inlay(q, C(0, 1, 0), C(1, 1, 1), 1, rim); });
        static void Sdlitround(Sculpt m) { const double R = .0420; foreach (double w in new[] { Math.PI / 2, Math.PI / 2 + 2.09, Math.PI / 2 - 2.09 }) Sdpane(m, C(Math.Cos(w) * R * .928, .0520, Math.Sin(w) * R * .928), Sculpt.Unit(C(Math.Cos(w), .05, Math.Sin(w))), .0044, .0060); }
        static void Sdlitsquare(Sculpt m) { const double R = .0395; for (int s = 0; s < 4; s++) { double a = s * Math.PI / 2, x = Math.Sin(a), z = Math.Cos(a); foreach (int e in s % 2 == 0 ? new[] { -1, 1 } : new[] { 0 }) Sdpane(m, C(x * (R - .0024) + z * e * .0155, .0440, z * (R - .0024) - x * e * .0155), Sculpt.Unit(C(x, .03, z)), .0042, .0060); } }
    }
}
