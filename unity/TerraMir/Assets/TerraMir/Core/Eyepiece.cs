// Step U1218: one looks through the telescope of the observatory. The sky is a plain field, measured in halves of what the glass shows; a finger moves the heavy tube over it, it runs on a little and comes to rest. What comes to the middle of the
// glass is found and tells about itself; whatever draws near is brought to the middle by itself. A little light on the ring shows where the next thing lies that nobody has found yet. What was found is there again at a touch.
using System;

namespace TerraMir.Core
{
    public sealed class Eyepiece
    {
        public const int MOON = 0, SATURN = 1, JUPITER = 2, COMET = 3, SISTERS = 4, NEBULA = 5, GALAXY = 6, PAIR = 7, KINDS = 8;
        public const double WIDE = 4.7, HIGH = 2.6, NEAR = .46, STAYS = .45, FAST = 2.6;      // how far the tube can turn; so near to the middle is in the middle; so long until it is found; the greatest speed on the way to a thing
        // where each lies, and half the height and half the width of its picture
        public static readonly double[][] SKY = { new[] { 0, 0, .64, .64 }, new[] { 2.45, .95, .44, .88 }, new[] { -2.25, -.55, .36, .36 }, new[] { -1.55, 1.75, .66, .99 }, new[] { 1.25, -1.75, .84, .84 }, new[] { 3.85, -1.05, .84, .84 }, new[] { -3.85, .95, .66, .99 }, new[] { -3.10, -2.02, .30, .30 } };
        public static readonly string[] NAMES = { "Луна", "Сатурн", "Юпитер", "Комета", "Плеяды", "Туманность Ориона", "Галактика Андромеды", "Альбирео" };
        static readonly string[] TOLD =
        {
            "", "Его кольца состоят из льда и камней. Ширина тёмной щели между ними почти пять тысяч километров", "Самая большая планета. Четыре луны рядом с ней открыл Галилей: каждую ночь они стоят по-новому", "Ядро из льда и пыли тает у Солнца, и хвост тянется на миллионы километров",
            "Молодые звёзды в голубой дымке. Глазом видно шесть или семь, а всего их больше тысячи", "Облако газа, в котором рождаются звёзды. Его свет летит к нам больше тысячи лет", "Соседняя галактика. Её свет отправился к нам два с половиной миллиона лет назад", "Двойная звезда: золотая и голубая. Без телескопа они сливаются в одну",
        };
        public static string Light(double phase) => phase < .03 || phase > .97 ? "Новолуние" : phase < .22 ? "Молодая Луна" : phase < .28 ? "Первая четверть" : phase < .47 ? "Луна растёт" : phase < .53 ? "Полнолуние" : phase < .72 ? "Луна убывает" : phase < .78 ? "Последняя четверть" : "Старая Луна";
        public static string Tells(int k, double phase) => k == MOON ? Light(phase) + ": Солнце освещает " + (int)Math.Round(Skypaint.Share(phase) * 100) + "% диска. Тёмные пятна зовут морями, но воды в них нет" : TOLD[k];

        public double X, Y, VX, VY, Since; public int Found, Goal = -1, Seen = -1, Fresh = -1; double stays;      // where the tube looks, how fast it turns; what was found (a bit each); what it is on its way to; what stands in the middle; what was found just now, and how long ago
        public Eyepiece(int found = 0) { Found = found & (1 << KINDS) - 1; Since = 99; X = -.55; Y = .42; }
        public bool Has(int k) => (Found >> k & 1) != 0;
        public int Count { get { int n = 0; for (int k = 0; k < KINDS; k++) if (Has(k)) n++; return n; } }

        // the finger has moved over the glass; dx, dy in halves of the glass, up is up
        public void Drag(double dx, double dy, double dt) { Goal = -1; X -= dx; Y -= dy; double k = Math.Min(1, dt * 14), t = Math.Max(1 / 120.0, dt); VX += (-dx / t - VX) * k; VY += (-dy / t - VY) * k; Within(); }
        void Within() { if (X < -WIDE || X > WIDE) { X = Math.Max(-WIDE, Math.Min(WIDE, X)); VX = 0; } if (Y < -HIGH || Y > HIGH) { Y = Math.Max(-HIGH, Math.Min(HIGH, Y)); VY = 0; } }
        public void Turn(int k) { if (Has(k)) Goal = k; }

        // held: the finger lies on the glass. True: something was found
        public bool Update(double dt, bool held)
        {
            Since += dt; if (Goal >= 0)
            {
                double dx = SKY[Goal][0] - X, dy = SKY[Goal][1] - Y, d = TerraMath.JsHypot(dx, dy), v = Math.Min(FAST, d * 2.6), k = 1 - Math.Exp(-dt * 6); if (d < .004) { X = SKY[Goal][0]; Y = SKY[Goal][1]; VX = VY = 0; Goal = -1; } else { VX += (dx / d * v - VX) * k; VY += (dy / d * v - VY) * k; X += VX * dt; Y += VY * dt; }
            }
            else if (!held)
            {
                int by = Nearest(out double off); double ease = Math.Exp(-dt * 3.2); VX *= ease; VY *= ease; X += VX * dt; Y += VY * dt; if (by >= 0 && off < NEAR && TerraMath.JsHypot(VX, VY) < .5) { double k = 1 - Math.Exp(-dt * 1.7); X += (SKY[by][0] - X) * k; Y += (SKY[by][1] - Y) * k; }
            }
            else { double ease = Math.Exp(-dt * 9); VX *= ease; VY *= ease; }
            Within(); int now = Nearest(out double far); if (far > NEAR) now = -1; if (now != Seen) { Seen = now; stays = 0; } if (now < 0 || Has(now) || Goal >= 0) return false; stays += dt; if (stays < STAYS) return false; Found |= 1 << now; Fresh = now; Since = 0; return true;
        }
        int Nearest(out double off) { int best = -1; off = 99; for (int k = 0; k < KINDS; k++) { double d = TerraMath.JsHypot(SKY[k][0] - X, SKY[k][1] - Y); if (d < off) { off = d; best = k; } } return best; }
        // where the nearest thing lies that is still to be found: an angle, 0 to the right, up is a quarter; false: all of them are found
        public bool Hint(out double angle)
        {
            double off = 99; angle = 0; for (int k = 0; k < KINDS; k++) { if (Has(k)) continue; double dx = SKY[k][0] - X, dy = SKY[k][1] - Y, d = TerraMath.JsHypot(dx, dy); if (d < off) { off = d; angle = Math.Atan2(dy, dx); } } return off < 98;
        }

        // Jupiter's four moons: how far each stands to its side, in halves of the glass, and whether it is before the disc or beside it. They go round as fast as the real ones; only the ways are shorter, so that the glass shows all four
        static readonly double[] ROUND = { 1.769138, 3.551181, 7.154553, 16.689018 }, WAYS = { .54, .70, .86, 1.10 }, BEGAN = { .21, .64, .37, .85 };
        public static bool Satellite(int k, double days, out double x, out double y) { double a = (days / ROUND[k] + BEGAN[k]) * 2 * Math.PI, side = WAYS[k] * Math.Sin(a); x = side * .9986; y = -side * .052; return Math.Cos(a) > 0 || Math.Abs(side) > .345; }

        // the bright stars between them: place, size, colour (0 blue, 1 white, 2 gold), when each twinkles
        public const int STARS = 84;
        public static void Star(int k, out double x, out double y, out double big, out int tone, out double beat)
        {
            double a = k * .754877666 + .37, b = k * .569840291 + .11, c = k * .618033989 + .53; a -= Math.Floor(a); b -= Math.Floor(b); c -= Math.Floor(c); x = (a - .5) * 2 * (WIDE + 1); y = (b - .5) * 2 * (HIGH + 1); big = .055 + .10 * c * c * c; tone = k * 7 % 5 < 2 ? 0 : k % 5 == 3 ? 2 : 1; beat = c * 6.28;
        }
    }
}
