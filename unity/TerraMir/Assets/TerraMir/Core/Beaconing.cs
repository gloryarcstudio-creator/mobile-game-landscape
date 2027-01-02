// Step U1277: an evening at the lighthouse (scene: Core/Beaconlife, Runtime/BeaconPanel). Ships come home in the dark. One points the beam at a ship: it greets with one, two or three flashes of its lamp and wants as many in answer; then it knows that it has
// been seen and sails in, as long as the light is on it and a little longer, and drops anchor before the village. So one light leads several ships. Out of the light a ship only waits and sounds its horn: nothing is lost. What is measured: u to the right
// and v out to the sea from the foot of the lighthouse, in cells.
using System;
using System.Collections.Generic;
using System.Globalization;

namespace TerraMir.Core
{
    public sealed class Beaconing
    {
        public const int KINDS = 8; public const double PACE = 1.5, REMEMBERS = 4.5, FOGGED = 2.4, SEEN = .55, FLASH = .30, DARK = .26, PAUSE = 1.15, SHUT = .17, TURNS = 1.25, REACHES = 17, CALLS = 7, NEAR = 7, FAR = 44;      // cells a second; seconds; the beam turns so fast (radians) and goes out or in so fast (cells)
        // who comes: what is seen of it (Shipbook.SIDES, BANDS), its name, what it carries
        public sealed class Craft { public string Name, Calls, Says, Hint; public int Side, Band; }
        public static readonly Craft[] CRAFTS =
        {
            new Craft { Name = "«Весточка»", Calls = "Почта с дальних островов", Says = "Три мешка писем и одна посылка, которая тихонько мяукает.", Hint = "Почтовый корабль приходит, когда маяк горит.", Side = 5, Band = 2 },
            new Craft { Name = "«Устрица»", Calls = "Рыбаки вернулись с лова", Says = "Сети полны, а самую большую рыбу отпустили: она улыбалась.", Hint = "Рыбаки дольше всех задерживаются в море.", Side = 0, Band = 0 },
            new Craft { Name = "«Каравай»", Calls = "Везёт муку и соль", Says = "Повариха на борту пекла всю дорогу. Чайки летели следом.", Hint = "От этого корабля пахнет свежим хлебом.", Side = 3, Band = 0 },
            new Craft { Name = "«Бубен»", Calls = "Музыканты едут в гости", Says = "В тумане играли погромче, чтобы не потерять друг друга.", Hint = "Его слышно раньше, чем видно.", Side = 2, Band = 1 },
            new Craft { Name = "«Сосна»", Calls = "Везёт смолу и доски", Says = "Палуба скрипит на разные голоса. Плотники уже подпевают.", Hint = "Плотники ждут этот корабль на верфи.", Side = 4, Band = 1 },
            new Craft { Name = "«Черепица»", Calls = "Крыши для новых домов", Says = "Ни одна плитка не треснула: укладывали в солому, как яйца.", Hint = "Его ждут те, кто достраивает крышу.", Side = 6, Band = 2 },
            new Craft { Name = "«Филин»", Calls = "Ночной паром", Says = "Ходит только в темноте: днём капитан спит, а сны у него морские.", Hint = "Этот корабль выходит в море с первой звездой.", Side = 1, Band = 1 },
            new Craft { Name = "«Сирень»", Calls = "Садовники с черенками", Says = "В каюте пахнет весной, и пчёлы плывут зайцами.", Hint = "На его палубе цветут горшки.", Side = 7, Band = 0 },
        };

        // one ship: its way from the dark to where it drops anchor, u and v of each point
        public sealed class Ship
        {
            public int Kind, Flashes, Shown, Given, Misses; public double[][] Way; public double Long, S, Speed, T, Trust, Out, Light, Since = 9, Gone, U, V, Yaw; public string St = "far"; public bool Bright, Lit, Foggy;      // far, asks, listens, sails, moored; S: so far on its way; Out: so long out of the light; Bright: its lamp flashes
            public void At(double s, out double u, out double v) { double left = Math.Max(0, Math.Min(Long, s)); for (int k = 1; k < Way.Length; k++) { double a = Way[k][0] - Way[k - 1][0], b = Way[k][1] - Way[k - 1][1], l = Math.Sqrt(a * a + b * b); if (left <= l || k == Way.Length - 1) { double g = l < 1e-9 ? 0 : Math.Min(1, left / l); u = Way[k - 1][0] + a * g; v = Way[k - 1][1] + b * g; return; } left -= l; } u = Way[0][0]; v = Way[0][1]; }
            internal void Measure() { Long = 0; for (int k = 1; k < Way.Length; k++) Long += Math.Sqrt((Way[k][0] - Way[k - 1][0]) * (Way[k][0] - Way[k - 1][0]) + (Way[k][1] - Way[k - 1][1]) * (Way[k][1] - Way[k - 1][1])); }
            internal void Put() { At(S, out U, out V); At(S - .6, out double a, out double b); At(S + .6, out double c, out double d); if (Math.Abs(c - a) + Math.Abs(d - b) > 1e-6) Yaw = Math.Atan2(c - a, d - b); }
        }
        public readonly List<Ship> Ships = new List<Ship>(); public int Out { get; private set; } public double U, V = 20, WantU, WantV = 20, Shutter, Clock, T; public string St = "watch"; public Action<string, Ship> Heard; public bool Fog; public double FogNear = 19, FogFar = 27;      // Out: so many are on the water; U, V: where the light lies; Shutter: so long the lamp is still covered
        readonly List<Ship> waiting = new List<Ship>(); readonly Random dice;
        public Beaconing(IReadOnlyList<Ship> ships, int seed = 1277) { dice = new Random(seed); foreach (var s in ships) { s.Measure(); s.Put(); s.Flashes = 1 + dice.Next(3); waiting.Add(s); } for (int k = 1; k < waiting.Count; k++) if (waiting[k].Flashes == waiting[k - 1].Flashes) waiting[k].Flashes = waiting[k].Flashes % 3 + 1; }
        public int All => waiting.Count + Ships.Count; public int Moored { get { int n = 0; foreach (var s in Ships) if (s.St == "moored") n++; return n; } } public bool Over => St == "over";

        public static double Wide(double far) => 1.55 + .052 * far;      // half the width of the light on the water
        public bool Lights(double u, double v, double more = 1) { double far = Math.Sqrt(U * U + V * V), ax = far < 1e-6 ? 0 : U / far, az = far < 1e-6 ? 1 : V / far, du = u - U, dv = v - V, along = du * ax + dv * az, across = du * az - dv * ax, r = Wide(far) * more; return along * along / (1.45 * 1.45) + across * across <= r * r; }
        // the finger lies there: the lamp turns that way
        public void Point(double u, double v) { double far = Math.Sqrt(u * u + v * v), to = Math.Max(NEAR, Math.Min(FAR, far)); if (far < 1e-6) return; WantU = u / far * to; WantV = v / far * to; }
        // the lamp is covered for a moment; who waits for an answer counts it
        public Ship Blink()
        {
            if (Shutter > 0) return null; Shutter = SHUT; Ship best = null; double least = 1e9; foreach (var s in Ships) { if (s.St != "listens" || !Lights(s.U, s.V, 1.5)) continue; double d = (s.U - U) * (s.U - U) + (s.V - V) * (s.V - V); if (d < least) { least = d; best = s; } } if (best != null) { best.Given++; best.Since = 0; } Heard?.Invoke("blink", best); return best;
        }
        bool InFog(Ship s) => Fog && s.V > FogNear && s.V < FogFar;

        public void Update(double dt)
        {
            T += dt; Clock += dt; Shutter = Math.Max(0, Shutter - dt);
            {
                double a = Math.Atan2(U, V), b = Math.Atan2(WantU, WantV), far = Math.Sqrt(U * U + V * V), to = Math.Sqrt(WantU * WantU + WantV * WantV), off = b - a, ease = Math.Min(1, dt * 7); while (off > Math.PI) off -= 2 * Math.PI; while (off < -Math.PI) off += 2 * Math.PI; a += Math.Max(-TURNS * dt, Math.Min(TURNS * dt, off * ease)); far += Math.Max(-REACHES * dt, Math.Min(REACHES * dt, (to - far) * ease)); U = far * Math.Sin(a); V = far * Math.Cos(a);
            }
            // the next one comes up when those before it know their way
            if (waiting.Count > 0) { int busy = 0; double first = 1; foreach (var s in Ships) if (s.St != "moored") { busy++; first = Math.Min(first, s.S / s.Long); } if (busy == 0 && T > 1.2 || busy == 1 && first > .22 && T > 4 || busy == 2 && first > .45 && T > 6) { var s = waiting[0]; waiting.RemoveAt(0); Ships.Add(s); Out++; T = 0; Heard?.Invoke("comes", s); } }
            foreach (var s in Ships)
            {
                s.T += dt; s.Since += dt; bool lit = Shutter <= 0 && Lights(s.U, s.V); s.Lit = lit; s.Foggy = InFog(s); s.Light += ((lit ? 1 : 0) - s.Light) * Math.Min(1, dt * 9); s.Bright = false; if (s.St == "moored") continue; if (Lights(s.U, s.V)) s.Out = 0; else s.Out += dt; switch (s.St)
                {
                    case "far": s.Trust = lit ? Math.Min(1, s.Trust + dt / SEEN) : Math.Max(0, s.Trust - dt); if (s.Trust >= 1) { s.St = "asks"; s.T = -.25; s.Shown = s.Given = 0; Heard?.Invoke("seen", s); } break;
                    case "asks":
                        {
                            double each = FLASH + DARK; int k = s.T < 0 ? -1 : (int)(s.T / each); if (k >= s.Flashes) { s.Shown = s.Flashes; s.St = "listens"; s.T = 0; s.Since = 0; s.Given = 0; break; } s.Bright = k >= 0 && s.T - k * each < FLASH; if (k + 1 > s.Shown) { s.Shown = k + 1; Heard?.Invoke("flash", s); } break;
                        }
                    case "listens":
                        if (s.Given > 0 && s.Since > PAUSE) { bool right = s.Given == s.Flashes || s.Misses >= 2; if (right) { s.St = "sails"; s.T = 0; s.Trust = 1; s.Out = 0; Heard?.Invoke("aye", s); } else { s.Misses++; s.St = "asks"; s.T = -.5; s.Shown = s.Given = 0; Heard?.Invoke("again", s); } } else if (s.Given == 0 && s.Since > CALLS) { s.St = "asks"; s.T = 0; s.Shown = 0; }      // it asks once more
                        break;
                    case "sails":
                        {
                            bool knows = s.Out < (s.Foggy ? FOGGED : REMEMBERS); s.Trust += ((knows ? 1 : 0) - s.Trust) * Math.Min(1, dt * 1.6); double left = s.Long - s.S, want = PACE * s.Trust * Math.Min(1, .22 + left / 4.5); s.Speed += (want - s.Speed) * Math.Min(1, dt * 1.5); s.S = Math.Min(s.Long, s.S + s.Speed * dt); s.Put(); s.Gone = knows ? 0 : s.Gone + dt; if (s.Gone > 3.2) { s.Gone = -CALLS; Heard?.Invoke("lost", s); } if (left < .05) { s.St = "moored"; s.T = 0; s.Speed = 0; Heard?.Invoke("moored", s); } break;
                        }
                }
            }
            if (St == "watch" && waiting.Count == 0 && Moored == Ships.Count) { St = "over"; T = 0; Heard?.Invoke("over", null); }
        }
        public Ship Listening { get { foreach (var s in Ships) if (s.St == "listens") return s; return null; } }
        // what stands on the card
        public string Tells(bool knows)
        {
            if (Over) return "Все корабли дома. Спокойной ночи!"; Ship lost = null, asks = null, far = null; foreach (var s in Ships) { if (s.St == "sails" && s.Out > REMEMBERS) lost = s; if (s.St is "asks" or "listens") asks = s; if (s.St == "far") far = s; }
            if (asks != null) return asks.St == "asks" ? "Корабль мигает. Сосчитайте вспышки" : asks.Given > 0 ? "Ответили: " + asks.Given : "Ответьте столько же раз: " + (asks.Shown == 1 ? "одна вспышка" : asks.Shown == 2 ? "две вспышки" : "три вспышки"); if (lost != null) return "Кораблю темно. Верните ему луч"; if (far != null) return knows ? "Кто-то идёт с моря. Посветите" : "Ведите пальцем по морю: луч пойдёт за ним"; return Ships.Count == 0 ? "Тихий вечер. Смотрите на горизонт" : "Держите корабль в луче, пока идёт к берегу";
        }
    }

    // who has been led home: PlayerPrefs TerraMir.Beacon
    public sealed class Beaconbook
    {
        public int Evenings, Ships; public readonly int[] Times = new int[Beaconing.KINDS]; public int Found { get { int n = 0; foreach (int k in Times) if (k > 0) n++; return n; } }
        public int Tonight => Evenings == 0 ? 2 : Evenings < 3 ? 3 : Evenings < 7 ? 4 : 5; public bool Fog => Evenings % 3 == 2;      // so many ships come this evening
        // who comes: first those who have never been here
        public List<int> Coming(Func<double> rand) { var all = new List<int>(); for (int k = 0; k < Times.Length; k++) all.Add(k); var key = new double[Times.Length]; for (int k = 0; k < key.Length; k++) key[k] = Times[k] + rand() * .9; all.Sort((a, b) => key[a].CompareTo(key[b])); all.RemoveRange(Tonight, all.Count - Tonight); return all; }
        public void Came(int kind) { if (kind < 0 || kind >= Times.Length) return; Times[kind]++; Ships++; }
        public string Saved => string.Join(".", Evenings.ToString(CultureInfo.InvariantCulture), string.Join(".", Array.ConvertAll(Times, k => k.ToString(CultureInfo.InvariantCulture))));
        public static Beaconbook Read(string s) { var b = new Beaconbook(); var q = (s ?? "").Split('.'); if (q.Length != 1 + Beaconing.KINDS) return b; var n = new int[q.Length]; for (int k = 0; k < q.Length; k++) if (!int.TryParse(q[k], NumberStyles.None, CultureInfo.InvariantCulture, out n[k])) return b; b.Evenings = n[0]; for (int k = 0; k < Beaconing.KINDS; k++) { b.Times[k] = n[k + 1]; b.Ships += n[k + 1]; } return b; }
    }
}
