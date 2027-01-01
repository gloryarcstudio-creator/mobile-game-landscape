// Step U1256: letters painted by hand with a round brush, for the name on the side of the player's boat (Core/Ownboat). Capitals only, one unit high: a letter is a few strokes of straight lines and arcs.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Handletters
    {
        public const double BRUSH = .082, APART = .22;       // half the width of a stroke, the gap between two letters, in heights of a letter
        // "L x,y x,y …": a line; "A cx,cy,rx,ry,from,to": an arc in degrees; "D x,y": a dot; strokes are parted by ';'. The number before is how wide the letter is
        static readonly Dictionary<char, string> SHAPES = new Dictionary<char, string>
        {
            ['А'] = ".72|L0,0 .36,1 .72,0;L.13,.34 .59,.34", ['Б'] = ".60|L.56,1 0,1 0,0 .30,0;A.30,.29,.30,.29,-90,90;L.30,.58 0,.58", ['В'] = ".60|L.28,1 0,1 0,0 .31,0;A.28,.765,.24,.235,90,-90;L.31,.53 0,.53;A.31,.265,.28,.265,90,-90", ['Г'] = ".52|L0,0 0,1 .50,1",
            ['Д'] = ".74|L.04,-.16 .04,0 .70,0 .70,-.16;L.13,0 .24,.60 .28,1 .58,1 .58,0", ['Е'] = ".54|L.52,1 0,1 0,0 .52,0;L0,.52 .44,.52", ['Ё'] = ".54|L.52,1 0,1 0,0 .52,0;L0,.52 .44,.52;D.14,1.24;D.40,1.24", ['Ж'] = ".92|L.46,0 .46,1;L.04,1 .46,.50 0,0;L.88,1 .46,.50 .92,0",
            ['З'] = ".56|A.27,.76,.24,.24,155,-90;A.27,.265,.28,.265,90,-150", ['И'] = ".66|L0,1 0,0 .64,1 .64,0", ['Й'] = ".66|L0,1 0,0 .64,1 .64,0;A.32,1.30,.15,.11,200,340", ['К'] = ".62|L0,0 0,1;L.58,1 .02,.48;L.17,.61 .62,0", ['Л'] = ".68|L0,.01 .12,.09 .20,.50 .24,1 .64,1 .64,0",
            ['М'] = ".84|L0,0 .08,1 .42,.22 .76,1 .84,0", ['Н'] = ".64|L0,0 0,1;L.64,0 .64,1;L0,.52 .64,.52", ['О'] = ".76|A.38,.5,.38,.5,0,360", ['П'] = ".64|L0,0 0,1 .64,1 .64,0", ['Р'] = ".58|L0,0 0,1 .28,1;A.28,.73,.29,.27,90,-90;L.28,.46 0,.46", ['С'] = ".68|A.38,.5,.38,.5,48,312",
            ['Т'] = ".64|L0,1 .64,1;L.32,1 .32,0", ['У'] = ".64|L.02,1 .34,.34;L.64,1 .30,.16 .18,.02 .04,.04", ['Ф'] = ".84|L.42,-.04 .42,1.06;A.42,.54,.42,.30,0,360", ['Х'] = ".64|L0,0 .62,1;L.02,1 .64,0", ['Ц'] = ".72|L0,1 0,0 .70,0 .70,-.18;L.58,0 .58,1", ['Ч'] = ".60|L.02,1 .02,.66;A.28,.66,.26,.24,180,270;L.28,.42 .60,.46;L.60,1 .60,0",
            ['Ш'] = ".90|L0,1 0,0 .90,0 .90,1;L.45,0 .45,1", ['Щ'] = ".98|L0,1 0,0 .98,0 .98,-.18;L.43,0 .43,1;L.86,0 .86,1", ['Ъ'] = ".72|L0,1 .16,1 .16,0 .42,0;A.42,.28,.28,.28,-90,90;L.42,.56 .16,.56", ['Ы'] = ".84|L0,1 0,0 .26,0;A.26,.28,.28,.28,-90,90;L.26,.56 0,.56;L.84,0 .84,1", ['Ь'] = ".56|L0,1 0,0 .28,0;A.28,.28,.28,.28,-90,90;L.28,.56 0,.56",
            ['Э'] = ".68|A.30,.5,.38,.5,132,-132;L.30,.5 .68,.5", ['Ю'] = "1.02|L0,0 0,1;L0,.5 .30,.5;A.66,.5,.36,.5,0,360", ['Я'] = ".60|L.60,0 .60,1 .32,1;A.32,.73,.29,.27,90,270;L.32,.46 .60,.46;L.34,.46 .02,0",
            ['0'] = ".60|A.30,.5,.30,.5,0,360", ['1'] = ".30|L0,.78 .26,1 .26,0", ['2'] = ".58|A.29,.72,.28,.28,165,-20;L.553,.62 .02,0 .58,0", ['3'] = ".56|A.27,.76,.24,.24,155,-90;A.27,.265,.28,.265,90,-150", ['4'] = ".62|L.46,0 .46,1 0,.30 .62,.30", ['5'] = ".58|L.52,1 .08,1 .05,.53;A.27,.31,.30,.31,135,-145", ['6'] = ".60|A.30,.30,.29,.30,0,360;L.48,1 .12,.56 .02,.36",
            ['7'] = ".56|L0,1 .56,1 .18,0", ['8'] = ".58|A.29,.76,.23,.24,0,360;A.29,.27,.29,.27,0,360", ['9'] = ".60|A.30,.70,.29,.30,0,360;L.58,.64 .48,.44 .12,0", ['-'] = ".34|L0,.46 .34,.46", [' '] = ".30|",
            ['D'] = ".66|L0,0 0,1 .26,1;A.26,.5,.40,.5,90,-90;L.26,0 0,0", ['F'] = ".52|L0,0 0,1 .52,1;L0,.52 .42,.52", ['G'] = ".74|A.38,.5,.38,.5,48,330;L.72,.26 .72,.46 .42,.46", ['I'] = ".06|L.03,0 .03,1", ['J'] = ".46|L.46,1 .46,.26;A.23,.26,.23,.26,0,-160", ['L'] = ".52|L0,1 0,0 .50,0", ['N'] = ".66|L0,0 0,1 .64,0 .64,1", ['Q'] = ".76|A.38,.5,.38,.5,0,360;L.48,.24 .78,-.06",
            ['R'] = ".60|L0,0 0,1 .28,1;A.28,.73,.29,.27,90,-90;L.28,.46 0,.46;L.24,.46 .60,0", ['S'] = ".58|A.29,.75,.26,.25,40,270;A.29,.25,.28,.25,90,-145", ['U'] = ".66|L0,1 0,.32;A.32,.32,.32,.32,180,360;L.64,.32 .64,1", ['V'] = ".66|L0,1 .33,0 .66,1", ['W'] = ".98|L0,1 .22,0 .49,.82 .76,0 .98,1", ['Y'] = ".64|L0,1 .32,.48 .64,1;L.32,.48 .32,0", ['Z'] = ".60|L0,1 .58,1 0,0 .60,0",
        };
        const string SAME = "AАBВCСEЕHНKКMМOОPРTТXХ";      // Latin letters that look like ours
        static char Drawn(char c) { c = char.ToUpperInvariant(c); int k = SAME.IndexOf(c); return k >= 0 && k % 2 == 0 ? SAME[k + 1] : c; }
        public static bool Knows(char c) => SHAPES.ContainsKey(Drawn(c));

        static readonly Dictionary<char, (double wide, List<double[]> lines)> made = new Dictionary<char, (double, List<double[]>)>();
        static double N(string s) => double.Parse(s, System.Globalization.CultureInfo.InvariantCulture);
        // its width, and its strokes as short lines: ax, ay, bx, by
        static (double wide, List<double[]> lines) Letter(char c)
        {
            lock (made)
            {
                if (made.TryGetValue(c, out var has)) return has; var q = SHAPES[c].Split('|'); var L = new List<double[]>(); foreach (string part in q[1].Split(';'))
                {
                    if (part.Length == 0) continue; if (part[0] == 'A') { var a = Array.ConvertAll(part.Substring(1).Split(','), N); int n = Math.Max(3, (int)(Math.Abs(a[5] - a[4]) / 14)); double px = 0, py = 0; for (int k = 0; k <= n; k++) { double w = (a[4] + (a[5] - a[4]) * k / n) * Math.PI / 180, x = a[0] + a[2] * Math.Cos(w), y = a[1] + a[3] * Math.Sin(w); if (k > 0) L.Add(new[] { px, py, x, y }); px = x; py = y; } continue; }
                    var p = Array.ConvertAll(part.Substring(1).Split(' '), s => Array.ConvertAll(s.Split(','), N)); if (p.Length == 1) L.Add(new[] { p[0][0], p[0][1], p[0][0], p[0][1] }); for (int k = 1; k < p.Length; k++) L.Add(new[] { p[k - 1][0], p[k - 1][1], p[k][0], p[k][1] });
                }
                return made[c] = (N(q[0]), L);
            }
        }

        // a word in strokes: how long it is, in heights of a letter (unknown letters are left out)
        public static double Strokes(string word, List<double[]> lines)
        {
            double x = 0; foreach (char raw in word ?? "") { char c = Drawn(raw); if (!SHAPES.ContainsKey(c)) continue; var l = Letter(c); foreach (var s in l.lines) lines?.Add(new[] { s[0] + x, s[1], s[2] + x, s[3] }); x += l.wide + APART; } return Math.Max(0, x - APART);
        }
        // how near a point is to the strokes
        public static double Near(List<double[]> lines, double x, double y)
        {
            double best = 1e9; foreach (var s in lines) { if (x < Math.Min(s[0], s[2]) - .3 || x > Math.Max(s[0], s[2]) + .3) continue; double dx = s[2] - s[0], dy = s[3] - s[1], l = dx * dx + dy * dy, t = l < 1e-12 ? 0 : Math.Max(0, Math.Min(1, ((x - s[0]) * dx + (y - s[1]) * dy) / l)), ex = x - s[0] - dx * t, ey = y - s[1] - dy * t, d = ex * ex + ey * ey; if (d < best) best = d; } return Math.Sqrt(best);
        }
    }
}
