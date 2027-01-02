// Step U1285: the nine castles of sand as they stand on the shelf of «Коллекции»: built by the same rules as those on the beach (Core/Sandwork), so that each one shows a way to fulfil its wish.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Sandshow
    {
        // a letter for what is put down and two figures for where: the column from the left, the row from behind
        const string WHAT = "RQWGCDFSPB";
        static readonly string[] BUILT =
        {
            "R11 R51 R13 R53 W21 W31 W41 W12 W52 W23 W43 G33 C11 C51 C13 C53 Q32 Q32 F32 F11 F51 S13 S53",
            "W22 W42 W31 W33 R32 R32 R32 R32 C32 F32 Q12 Q52 W23 W43 P32 S22 S42 P04 P64",
            "Q11 C11 R31 R31 C31 Q51 C51 R22 C22 Q42 C42 R13 C13 Q33 C33 R53 C53 W21 W41 S33 S13 S53 F31",
            "Q11 Q51 Q13 Q53 W21 W31 W41 W12 W52 W23 W43 G33 W21 W31 W41 F11 F51 D13 D53 P22 B42",
            "R11 D11 R51 D51 Q31 Q31 D31 W21 W41 Q23 Q43 G33 S11 S51 S31 S23 S43 S33 S14 S54 P24 P44",
            "Q12 D12 Q52 D52 R31 R31 R31 D31 R23 D23 R43 D43 G33 W22 W42 F31 S12 S52 S23 S43",
            "Q31 Q31 C31 R22 R42 W21 W41 G32 C22 C42 B02 B62 B13 B53 B04 B64 B11 B51 B24 B44 S33",
            "R11 R51 R13 R53 W21 W41 W12 W52 W23 W43 G33 Q31 Q31 C31 F11 F51 F13 F53 F31 F33 F21 F41",
            "R02 R12 R12 R22 R22 R22 R32 R32 R32 R32 C32 F32 W42 Q52 W33 W31 S02 S12 S22 P52 F52 S34",
        };
        public static int Count => BUILT.Length;
        public static Sandwork Of(int k)
        {
            var w = new Sandwork(); foreach (string s in BUILT[k].Split(' ')) if (w.Put((s[2] - '0') * Sandwork.COLS + s[1] - '0', (Sandwork.Is)WHAT.IndexOf(s[0])) == null) throw new InvalidOperationException(Sandwork.PLANS[k].Name + ": " + s); return w;
        }
        // what was asked for and refused: for the tests
        public static string Lost(int k) { var w = new Sandwork(); foreach (string s in BUILT[k].Split(' ')) { string why = w.Refuses((s[2] - '0') * Sandwork.COLS + s[1] - '0', (Sandwork.Is)WHAT.IndexOf(s[0])); if (why != "") return s + ": " + why; w.Put((s[2] - '0') * Sandwork.COLS + s[1] - '0', (Sandwork.Is)WHAT.IndexOf(s[0])); } return ""; }
    }

    public static partial class Herds
    {
        static void Sandshown(Sculpt m, int k)
        {
            var w = Sandshow.Of(k); const double DOWN = SDTOP - .030; void Set(string name, double x, double y, double z, double size = 1, double yaw = 0, double lean = 0, double[] dye = null) => Toy(m, name, C(x, y - DOWN, z), size, yaw, lean, 0, dye); Sdtray(m); foreach (var p in w.All)
            {
                Sandlife.Middle(p.Cell, out double u, out double v); double s = Sandwork.Size(p.Level), y = SDTOP + p.Foot - (p.Level > 0 ? .006 : .001); var first = w.First(p.Cell); switch (p.What)
                {
                    case Sandwork.Is.Wall: { int arms = w.Arms(p); Set("own_sd_hub", u, y, v); for (int e = 0; e < 4; e++) if ((arms >> e & 1) != 0) Set("own_sd_arm", u, y, v, 1, -e * Math.PI / 2); break; }
                    case Sandwork.Is.Flag: { double top = SDTOP + w.Top(p.Cell) - (w.Last(p.Cell).What is Sandwork.Is.Round ? .009 : .001); Set("own_sd_stick", u, top, v); Set("own_sd_cloth", u, top, v, 1, .3, 0, Sandlife.FLAGS[p.Dye % Sandlife.FLAGS.Length]); break; }
                    case Sandwork.Is.Shell: if (first == null) Set("own_sd_lying", u, SDTOP, v, 1, .7 * Math.Sin(p.Cell * 2.1)); else { int q = (int)first.What; double a = first.What == Sandwork.Is.Gate && w.Across(first) ? Math.PI / 2 : 0, e = Sandlife.FRONTS[q], size = q is 2 or 3 ? .72 : 1; Set("own_sd_shell", u + Math.Sin(a) * e, SDTOP + Sandlife.HIGHS[q], v + Math.Cos(a) * e, size, a, q == 4 ? -.48 : q == 5 ? -.15 : -.04); } break;
                    case Sandwork.Is.Pebbles: if (first == null) Set("own_sd_pebbles", u, SDTOP, v, 1, p.Cell * 1.3); else if (first.What is Sandwork.Is.Wall or Sandwork.Is.Gate) foreach (int e in new[] { -1, 1 }) Set("own_sd_pebbles", u + e * .022, SDTOP, v + .034, .48, p.Cell + e); else Set("own_sd_ring", u, SDTOP, v, 1, p.Cell * .7); break;
                    case Sandwork.Is.Sprig: Set("own_sd_sprig", u, SDTOP, v, 1, p.Cell * 2.3); break;
                    default: Set(p.What switch { Sandwork.Is.Round => "own_sd_round", Sandwork.Is.Square => "own_sd_square", Sandwork.Is.Gate => "own_sd_gate", Sandwork.Is.Cone => "own_sd_cone", _ => "own_sd_dome" }, u, y, v, s, p.What == Sandwork.Is.Gate && w.Across(p) ? Math.PI / 2 : p.What == Sandwork.Is.Round ? .35 * (p.Cell % 5 - 2) * (p.Level % 2) : 0); break;
                }
            }
        }
        // what it stands on in the collection: a flat box of pale wood, full of sand
        static void Sdtray(Sculpt m)
        {
            double Round(double w) { double a = Math.Abs(Math.Cos(w)) / .350, b = Math.Abs(Math.Sin(w)) / .256; return 1 / Math.Pow(a * a * a * a + b * b * b * b, .25); } double[] wood = C(.560, .345, .165), dry = C(.700, .540, .320); Turn(m, new[,] { { 0, 0 }, { .985, 0 }, { 1.030, .006 }, { 1.040, .018 }, { 1.040, .032 }, { 1.025, .039 }, { 1.000, .039 }, { .985, .033 }, { .975, .026 }, { .800, .0295 }, { .400, .0300 }, { 0, .0300 } }, 64, (k, w) => k < 8 ? Lit(wood, (k < 2 ? .62 : k < 4 ? .86 : 1.06) + .05 * Math.Sin(w * 23 + k)) : Mix(Sdwet(), dry, k == 8 ? .15 : .40 + .25 * Math.Sin(w * 5 + k * 2) * Math.Sin(w * 3)), (k, w) => Round(w));
        }
        // a wall with its two halves and a pole with its flag: the pictures below the mound
        static void Sandwalled(Sculpt m) { var o = C(0, 0, 0); Toy(m, "own_sd_hub", o, 1); Toy(m, "own_sd_arm", o, 1); Toy(m, "own_sd_arm", o, 1, Math.PI); }
        static void Sandflagged(Sculpt m) { var o = C(0, 0, 0); Toy(m, "own_sd_stick", o, 1); Toy(m, "own_sd_cloth", o, 1, .2, 0, 0, Evening.Lin(0xe2574c)); }
    }
}
