// Step U778: the decorations of the catalogue that were put together of a few boxes and drums, made anew: the well of laid stones with its bucket, the fountain and its jets, the birds' bath, the
// fisherman's statue, the sundial, the scarecrow, the woodpile, the fire's ring of stones, the jug, the pie and the samovar; and what moves on them: the telescope's tube, the bell, the rocking
// horse. In the model's own space (y up, z toward the front). Still: how much of a decoration stands still, where its own view draws the rest.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Ornaments
    {
        internal static double[] C(params double[] c) => c;
        internal static readonly double[] BRASS = { .74, .44, .09 }, DARK = { .10, .055, .03 }, WOOD = { .30, .16, .07 }, BARK = { .26, .14, .07 }, CUT = { .66, .42, .20 }, STONE = { .50, .50, .45 }, WATER = { .12, .50, .60 }, SPRAY = { .74, .90, .94 }, CLAY = { .56, .20, .08 };

        // The page places these kinds without the parts that move or come and go; the exported model is the whole one, and its last corners are those parts. kind → the corners that stand still
        static readonly Dictionary<int, int> STILL = new Dictionary<int, int> { { 63, 672 }, { 65, 933 }, { 66, 132 }, { 70, 216 }, { 71, 1584 }, { 75, 1542 }, { 82, 624 }, { 83, 420 }, { 87, 708 }, { 92, 1224 } };
        public static bool Still(int kind, out int corners) => STILL.TryGetValue(kind, out corners);
        public static IEnumerable<int> Parted => STILL.Keys;

        static readonly HashSet<string> TYPES = new HashSet<string> { "dec_16", "dec_20", "dec_37", "dec_40", "dec_10", "dec_10b", "dec_10c", "dec_31", "quayman0", "quayman1", "quayleg0", "quayleg1", "dec_35", "dec_52", "dec_56", "bare_56", "dec_87", "bare_87", "stridecap", "striderope", "dec_65", "bare_65", "dec_66", "bare_66", "dec_86", "bare_86", "millwheel", "dec_46", "dec_70", "bare_70", "bare_72", "dec_75", "bare_75", "creamtop", "creamcone", "creamscoop0", "creamscoop1", "creamscoop2", "teacup", "dec_32", "dec_53", "dec_94", "bathpane", "stiltpole0", "stiltpole1", "stiltpole2", "stiltstep", "fishrod", "fishline", "fishfloat", "dec_62", "bare_62", "dec_63", "bare_63", "dec_77", "bare_77", "dec_92", "bare_92", "checkerw", "checkerb", "skittlewood", "batwood", "ropering0", "ropering1", "ropering2", "ropering3", "ropering4", "dec_54", "bare_54", "dec_67", "bare_67", "dec_80", "bare_80", "dec_91", "bare_91", "chopaxe", "choplog", "chophalf", "grindwheel", "grindtreadle", "grindrod", "spyglass", "scopeyoke", "yewbow", "fletched", "dec_64", "bare_64", "dec_71", "bare_71", "dec_73", "bare_73", "dec_76", "bare_76", "wellsweep", "wellrope", "barrelwater", "rackfish", "rackloop", "chimetube", "dec_69", "bare_69", "dec_74", "bare_74", "dec_79", "bare_79", "spinwheel", "spinyarn", "spinthread", "loombeater", "loomshuttle", "loomstrip", "loomroll0", "loomroll1", "loomroll2", "loomroll3", "benchplane", "shavingcurl", "dec_59", "bare_59", "dec_60", "bare_60", "dec_68", "potdisc", "potclay", "potjug0", "potjug1", "potjug2", "potjug3", "potjug4", "potjug5", "ovenloaf", "breadpeel", "ovenglow", "forgecoals", "forgehammer", "horseshoe", "dec_57", "bare_57", "paintbrush", "paintpalette", "gardencan", "bare_58", "dec_84", "bare_84", "tongs", "dec_34", "dec_36", "dec_38", "dec_41", "dec_13", "dec_15", "dec_17", "dec_18", "dec_23", "dec_25", "dec_26", "dec_45", "dec_51", "dec_58", "dec_72", "dec_87", "bare_87", "dec_90", "dec_93", "tube", "rs_wnd_bell", "rockhorse", "dec_78", "bare_78", "dec_85", "bare_85", "dec_50", "dec_81", "dec_88", "bare_88", "dec_12", "dec_27", "dec_28", "dec_22", "bare_22", "dec_47", "dec_83", "bare_83", "swingboard", "sawplank", "swingboat" };
        public static bool Is(string type) => TYPES.Contains(type) || Flowerbeds.PieceOf(type) >= 0;

        // rest: the corners that stay; false: nothing here is made anew
        public static bool Strip(string type, IReadOnlyList<float> p, IReadOnlyList<float> c, List<int> rest, List<double> pos, List<double> nor, List<double> col, List<int> tri)
        {
            int bed = Flowerbeds.Sort(type); if (bed >= 0) { Herds.Gardenbed(new Sculpt(pos, nor, col, tri), bed); return true; } int piece = Flowerbeds.PieceOf(type); if (piece >= 0) { var into = new Sculpt(pos, nor, col, tri); if (piece < 2) Herds.Obbed(into, piece == 1); else Herds.Obplant(into, (piece - 2) / 4, (piece - 2) % 4); return true; }      // steps U1066, U1238
            switch (type)      // step U1067: nothing of the page's model stays
            {
                case "dec_16": Herds.Cherrytree(new Sculpt(pos, nor, col, tri)); return true;
                case "dec_20": Herds.Vanepost(new Sculpt(pos, nor, col, tri)); return true;
                case "dec_25": Herds.Woodstack(new Sculpt(pos, nor, col, tri)); return true;
                case "dec_37": Herds.Gourdbed(new Sculpt(pos, nor, col, tri)); return true;
                case "dec_40": Herds.Sunbed(new Sculpt(pos, nor, col, tri)); return true;
            }
            if (type == "dec_31") { Herds.Flowertub(new Sculpt(pos, nor, col, tri)); return true; }
            if (type.StartsWith("haul_")) return Burdens.Shape(type, new Sculpt(pos, nor, col, tri));      // step U1025: what the residents carry
            if (type.StartsWith("potjug")) { Herds.Potjug(new Sculpt(pos, nor, col, tri), type[6] - '0'); return true; }      // step U1030
            if (type.StartsWith("loomroll")) { Herds.Loomroll(new Sculpt(pos, nor, col, tri), type[8] - '0'); return true; }      // step U1031
            if (!TYPES.Contains(type)) return false; var m = new Sculpt(pos, nor, col, tri); foreach (var q in Sculpt.Split(p, c)) if (!Goes(type, q)) rest.AddRange(q.At); else if (type == "dec_51") Hearth(m, q);
            switch (type)
            {
                case "dec_78": case "bare_78": Herds.PuppetBooth(m); break;                              // step U995
                case "dec_85": case "bare_85": Herds.StageCloth(m); Herds.StageTrim(m); break;
                case "dec_35": Herds.StoneRound(m); break;                                               // step U1039
                case "dec_52": Herds.RowanBunches(m); break;                                             // step U1038
                case "bare_56": break;
                case "dec_56": Herds.TreeApples(m, 0, true); Herds.TreeApples(m, 1, true); break;
                case "dec_87": case "bare_87": Herds.StridePole(m); if (type == "dec_87") { Put(m, Herds.StrideCap, new[] { 0, Stagecraft.POLE, 0 }, 1); for (int k = 0; k < 4; k++) { double w = k * Math.PI / 2; m.Stick(new[] { new[] { Stagecraft.HOOK * Math.Sin(w), Stagecraft.POLE + Stagecraft.HOOK_Y, Stagecraft.HOOK * Math.Cos(w) }, new[] { .16 * Math.Sin(w), .32, .16 * Math.Cos(w) } }, new[] { .0055, .0055 }, new[] { .62, .50, .28 }, t => 1, 5); } } break;
                case "stridecap": Herds.StrideCap(m); break;
                case "striderope": Herds.StrideRope(m); break;
                case "dec_50": Herds.RockerBack(m); break;                                                  // step U1022
                case "dec_81": Herds.GazeboTop(m); break;
                case "dec_88": case "bare_88": Herds.StoryBench(m, type == "dec_88"); break;
                case "dec_12": Herds.VillageBench(m); break;                                                   // step U1023
                case "dec_27": Herds.Sandbox(m); break;
                case "dec_28": Herds.Chute(m); break;
                case "dec_22": Herds.SwingFrame(m); Herds.SwingBoard(m); break;                                   // step U1024; the last three are what moves, and are made of nothing else
                case "bare_22": Herds.SwingFrame(m); break;
                case "dec_47": Herds.SeesawStand(m); break;
                case "dec_83": Herds.BoatFrame(m); Put(m, Herds.SwingBoat, C(0, Herds.BOAT_BAR, 0), 1); break;
                case "bare_83": Herds.BoatFrame(m); break;
                case "swingboard": Herds.SwingBoard(m); break;
                case "sawplank": Herds.SeesawPlank(m); break;
                case "swingboat": Herds.SwingBoat(m); break;
                case "dec_84": case "bare_84": Herds.WithyTable(m); break;                                       // step U1027
                case "tongs": Herds.SmithTongs(m); break;
                case "dec_64": case "bare_64": Herds.ChimeTrim(m, type == "dec_64"); break;              // step U1032
                case "dec_71": case "bare_71": Herds.RainTrim(m); break;
                case "dec_73": case "bare_73": Herds.RackTrim(m, type == "dec_73"); break;
                case "dec_32": Herds.JettyTrim(m); break;                // step U1034
                case "dec_53": Herds.BanyaTrim(m); break;
                case "dec_90": Herds.StiltTrim(m); break;
                case "dec_94": Herds.SkiTrim(m); break;
                case "bathpane": Herds.Bathpane(m); break;
                case "stiltpole0": case "stiltpole1": case "stiltpole2": Herds.Stiltpole(m, type[type.Length - 1] - '0'); break;
                case "stiltstep": Herds.Stiltstep(m); break;
                case "quayman0": case "quayman1": Herds.Quayman(m, type == "quayman1" ? 1 : 0); break; case "quayleg0": case "quayleg1": Herds.Quayleg(m, type == "quayleg1" ? 1 : 0); break;      // step U1045 (Core/Fishhouses)
                case "fishrod": Herds.Fishrod(m); break;
                case "fishline": Herds.Fishline(m); break;
                case "fishfloat": Herds.Fishfloat(m); break;
                case "dec_62": case "bare_62": Herds.CheckTrim(m, type[0] == 'd'); break;
                case "dec_63": case "bare_63": Herds.JamTrim(m, type[0] == 'd'); break;
                case "dec_77": case "bare_77": Herds.TownTrim(m, type[0] == 'd'); break;
                case "dec_92": case "bare_92": Herds.PegTrim(m, type[0] == 'd'); break;
                case "checkerw": case "checkerb": Herds.Checker(m, type == "checkerw"); break;
                case "skittlewood": Herds.Skittlewood(m); break;
                case "batwood": Herds.Batwood(m); break;
                case "ropering0": case "ropering1": case "ropering2": case "ropering3": case "ropering4": Herds.Ropering(m, type[8] - '0'); break;
                case "dec_54": case "bare_54": Herds.ChopTrim(m, type == "dec_54"); break;                // step U1033
                case "dec_67": case "bare_67": Herds.ScopeTrim(m, type == "dec_67"); break;
                case "dec_80": case "bare_80": Herds.ButtsTrim(m, type == "dec_80"); break;
                case "dec_91": case "bare_91": Herds.GrindTrim(m, type == "dec_91"); break;
                case "chopaxe": Herds.Chopaxe(m); break;
                case "choplog": Herds.Choplog(m); break;
                case "chophalf": Herds.Chophalf(m); break;
                case "grindwheel": Herds.Grindwheel(m); break;
                case "grindtreadle": Herds.Grindtreadle(m); break;
                case "grindrod": Herds.Grindrod(m); break;
                case "spyglass": Herds.Spyglass(m); break;
                case "scopeyoke": Herds.Scopeyoke(m); break;
                case "yewbow": Herds.Yewbow(m); break;
                case "fletched": Herds.Fletched(m); break;
                case "dec_76": case "bare_76": Herds.WellTrim(m, type == "dec_76"); break;
                case "wellsweep": Herds.Wellsweep(m); break;
                case "wellrope": Herds.Wellrope(m); break;
                case "barrelwater": Herds.Barrelwater(m); break;
                case "rackfish": Herds.Rackfish(m); break;
                case "rackloop": Herds.Rackloop(m); break;
                case "chimetube": Herds.Chimetube(m); break;
                case "dec_69": case "bare_69": Herds.SpinnerTrim(m, type == "dec_69"); break;              // step U1031
                case "dec_74": case "bare_74": Herds.BenchTrim(m, type == "dec_74"); break;
                case "dec_79": case "bare_79": Herds.LoomTrim(m, type == "dec_79"); break;
                case "spinwheel": Herds.Spinwheel(m); break;
                case "spinyarn": Herds.Spinyarn(m); break;
                case "spinthread": Herds.Spinthread(m); break;
                case "loombeater": Herds.Loombeater(m); break;
                case "loomshuttle": Herds.Loomshuttle(m); break;
                case "loomstrip": Herds.Loomstrip(m); break;
                case "benchplane": Herds.Benchplane(m); break;
                case "shavingcurl": Herds.Shavingcurl(m); break;
                case "dec_59": case "bare_59": Herds.PotteryTrim(m, type == "dec_59"); break;              // step U1030
                case "dec_60": case "bare_60": Herds.OvenTrim(m, type == "dec_60"); break;
                case "dec_68": Herds.SmithyTrim(m); break;
                case "potdisc": Herds.Potdisc(m); break;
                case "potclay": Herds.Potclay(m); break;
                case "ovenloaf": Herds.Ovenloaf(m); break;
                case "ovenglow": Herds.Ovenglow(m); break;
                case "breadpeel": Herds.Breadpeel(m); break;
                case "forgecoals": Herds.Forgecoals(m); break;
                case "forgehammer": Herds.Forgehammer(m); break;
                case "horseshoe": Herds.Horseshoe(m); break;
                case "dec_57": case "bare_57": Herds.EaselTrim(m, type == "dec_57"); break;               // step U1029
                case "dec_58": case "bare_58": Herds.GreenhouseTrim(m); break;
                case "paintbrush": Herds.Paintbrush(m); break;
                case "paintpalette": Herds.Paintpalette(m); break;
                case "gardencan": Herds.GardenCan(m); break;
                case "dec_34": Herds.Washing(m); break;                                                        // step U1026
                case "dec_36": Herds.Pennants(m); break;
                case "dec_38": Herds.KennelTrim(m); break;
                case "dec_41": Herds.FeederTrim(m); break;
                case "dec_13": Well(m); break;
                case "dec_15": Fountain(m); break;
                case "dec_17": Fisherman(m); break;
                case "dec_18": Sundial(m); break;
                case "dec_23": Put(m, s => Fittings.Scarecrow(s, 0, 0), C(0, 0, 0), .8667); break;
                case "dec_26": Bath(m); break;
                case "dec_45": Meal(m); break;
                case "dec_72": case "bare_72": Herds.TeaTrim(m, type == "dec_72"); break;                 // step U1036
                case "teacup": Herds.Teacup(m); break;
                case "dec_75": case "bare_75": Herds.CreamTrim(m, type == "dec_75"); break;
                case "creamtop": Herds.Creamtop(m); break;
                case "creamcone": Herds.Creamcone(m); break;
                case "creamscoop0": case "creamscoop1": case "creamscoop2": Herds.Creamscoop(m, type[10] - '0'); break;
                case "dec_70": case "bare_70": Herds.BellTrim(m, type == "dec_70"); break;
                case "dec_46": Herds.PinTrim(m); break;
                case "dec_65": case "bare_65": Herds.HutchTrim(m); break;                                 // step U1037
                case "dec_66": case "bare_66": Herds.GoatTrim(m); break;
                case "dec_86": case "bare_86": Herds.MillTrim(m, type == "dec_86"); break;
                case "millwheel": Herds.Millwheel(m); break;
                case "dec_93": Herds.CabbageTools(m); break;
                case "tube": Tube(m); break;
                case "rs_wnd_bell": Herds.Ringer(m); break;
                case "rockhorse": Horse(m); break;
            }
            return rest.Count < p.Count / 3 || p.Count == 0;
        }

        // the parts that give way
        static bool Goes(string type, Sculpt.Part q)
        {
            switch (type)
            {
                case "dec_78": case "bare_78":                                                           // step U995: the boards of the screen and what was on them, the board of the scene; the puppets stay
                    return q.Faces == 18 && q.Hi[2] > .05 || q.Faces == 12 && (q.Half(1) > .24 && q.Half(1) < .30 || q.Lo[2] > .031 && q.Hi[2] < .037 && q.Hi[1] < .38 || Math.Abs(q.Half(1) - .15) < .01 || q.Half(0) > .28 && Math.Abs(q.Half(1) - .155) < .01 || q.Hi[2] < -.10 && q.Lo[2] > -.108 || q.Half(0) > .32 && Math.Abs(q.Mid(1) - .90) < .01 || q.Half(0) > .32 && Math.Abs(q.Mid(1) - .565) < .002 || q.Lo[1] > 1.15);
                case "dec_85": case "bare_85": return !(q.Lo[0] > .17 && q.Hi[0] < .39 && q.Lo[1] > .10 && q.Hi[1] is > .12 and < .49);         // step U1038: all but the balalaika of the catalogue's picture
                case "dec_52": case "dec_56": case "bare_56": return Fruitwood.Goes(q);
                case "dec_35": return true;                                                              // step U1039: the grey disc under the merry-go-round
                case "dec_84": case "bare_84": return q.Faces == 12 && q.Hi[1] < .025 && q.Half(0) > .13;       // step U1027: the board under the basket
                case "dec_50": return q.Half(0) > .11 && q.Lo[1] > .26;                                   // step U1022: its back and both cushions
                case "dec_81": return q.Lo[1] > .53 && q.Half(1) < .16 && (q.Half(0) > .45 && q.Half(2) > .45 || Math.Abs(q.Mid(0)) < .03 && Math.Abs(q.Mid(2)) < .03);        // the roof, its tip and the lantern
                case "dec_88": case "bare_88": return q.Hi[1] < .02 && q.Half(0) > .03 && q.Lo[2] > -.09 || q.Faces == 20 || q.Lo[0] > .37 || q.Lo[1] > .21 && q.Hi[2] < -.22 && q.Hi[1] < .31 && q.Half(0) > .002 && q.Half(0) < .11 && Math.Abs(q.Mid(0)) < .24;     // the rug, the sun, the lamp, the books
                case "dec_22": case "bare_22": case "dec_47": case "dec_83": case "bare_83": return true;           // step U1024
                case "dec_34": case "dec_36": return true;                                                // step U1026
                case "dec_38": return q.Half(0) < .07;                                                    // the dark square of its door, the bowl
                case "dec_41": return q.Half(1) < .008;                                                   // the seeds
                case "dec_12": return true;                                                               // step U1023
                case "dec_27": return q.Faces != 48;                                                      // its frame stays
                case "dec_28": return q.Hi[2] > .40;                                                      // the red boards; ladder and platform stay
                case "dec_13": return q.Faces == 40;
                case "dec_15": return true;
                case "dec_17": return q.Lo[1] > .1;
                case "dec_18": return true;
                case "dec_23": return !(q.Faces == 12 && q.Col[2] < .1 && q.Col[0] < .3);                 // the pole and the crossbar stay
                case "dec_26": return true;
                case "dec_45": return q.Faces == 72 || q.Faces == 40 || q.Faces == 12 && q.Mid(0) > .2 && q.Half(1) < .01;
                case "dec_51": return q.Faces != 48;
                case "dec_62": case "bare_62": case "dec_63": case "bare_63": case "dec_77": case "bare_77": case "dec_92": case "bare_92": return true;      // step U1035
                case "dec_32": case "dec_53": case "dec_90": case "dec_94": return true;      // step U1034
                case "dec_54": case "bare_54": case "dec_67": case "bare_67": case "dec_80": case "bare_80": case "dec_91": case "bare_91": return true;      // step U1033
                case "dec_64": case "bare_64": case "dec_71": case "bare_71": case "dec_73": case "bare_73": case "dec_76": case "bare_76": return true;      // step U1032
                case "dec_69": case "bare_69": case "dec_74": case "bare_74": case "dec_79": case "bare_79": return true;      // step U1031
                case "dec_59": case "bare_59": case "dec_60": case "bare_60": case "dec_68": return true;      // step U1030
                case "dec_57": case "bare_57": return true;                                                // step U1029
                case "dec_58": case "bare_58": return q.Faces == 20 || q.Col[2] > .75 && q.Col[0] < .6 || q.Half(1) < .0065 && q.Col[0] < .1;                                    // its panes, which only the picture of the catalogue has: they hid what grows in there
                case "dec_72": case "bare_72": case "dec_75": case "bare_75": case "dec_70": case "bare_70": case "dec_46": return true;      // step U1036
                case "dec_65": case "bare_65": case "dec_66": case "bare_66": case "dec_86": case "bare_86": return true;      // step U1037
                case "dec_87": case "bare_87": return true;                                                  // step U1038; the trodden round is laid on the ground (Core/Trodden)
                case "dec_93": return !(q.Faces == 12 && q.Hi[1] < .075);                                 // step U910: the trough's feet and the stool stay
                case "tube": case "rs_wnd_bell": return true;
                case "rockhorse": return q.Faces != 128 && q.Mid(1) > .07;
            }
            return false;
        }

        // ---- tools
        // what `draw` makes, so large, turned about y and set there
        internal static void Put(Sculpt m, Action<Sculpt> draw, double[] at, double size, double turn = 0)
        {
            var s = new Sculpt(new List<double>(), new List<double>(), new List<double>(), new List<int>()); draw(s); int from = m.Count; double co = Math.Cos(turn), si = Math.Sin(turn);
            for (int k = 0; k < s.Count; k++) { double x = s.Pos[k * 3], z = s.Pos[k * 3 + 2], nx = s.Nor[k * 3], nz = s.Nor[k * 3 + 2]; m.Corner(C(at[0] + (x * co + z * si) * size, at[1] + s.Pos[k * 3 + 1] * size, at[2] + (z * co - x * si) * size), C(nx * co + nz * si, s.Nor[k * 3 + 1], nz * co - nx * si), C(s.Col[k * 3], s.Col[k * 3 + 1], s.Col[k * 3 + 2])); }
            Planks.Moved(s, m, from, size); foreach (int t in s.Tri) m.Tri.Add(from + t);
        }
        // a thing turned on a lathe: rim = r, y, r, y … from below up its outside, over the edge and down its inside; shine: a streak of light on polished metal
        internal static void Lathe(Sculpt m, double x, double z, double[] rim, double[] c, int sides = 16, double shine = 0, double rough = 0)
        {
            int n = rim.Length / 2, from = m.Count; double low = double.MaxValue, high = -double.MaxValue; for (int u = 0; u < n; u++) { low = Math.Min(low, rim[u * 2 + 1]); high = Math.Max(high, rim[u * 2 + 1]); }
            for (int u = 0; u < n; u++)
            {
                double gr = 0, gy = 0; for (int e = -1; e <= 0; e++) { int a = u + e; if (a < 0 || a + 1 >= n) continue; double dr = rim[a * 2 + 2] - rim[a * 2], dy = rim[a * 2 + 3] - rim[a * 2 + 1], l = Math.Sqrt(dr * dr + dy * dy); if (l > 1e-9) { gr += dy / l; gy -= dr / l; } }
                for (int k = 0; k < sides; k++) { double w = 2 * Math.PI * k / sides, co = Math.Cos(w), si = Math.Sin(w), gleam = shine * (1.1 * Math.Pow(Math.Max(0, Math.Cos(w - 1.05)), 7) - .28 * Math.Max(0, Math.Cos(w - 3.6))), light = .86 + .16 * (rim[u * 2 + 1] - low) / (high - low + 1e-9) + gleam + rough * (Sculpt.Dice(u * 7 + k, x * 13 + 2) - .5); m.Corner(C(x + co * rim[u * 2], rim[u * 2 + 1], z + si * rim[u * 2]), C(co * gr, gy, si * gr), c, light); }
            }
            for (int u = 0; u + 1 < n; u++) for (int k = 0; k < sides; k++) { int a = from + u * sides + k, b = from + u * sides + (k + 1) % sides; m.Face(a, b, a + sides); m.Face(b, b + sides, a + sides); }
        }
        internal static void Bar(Sculpt m, double[] a, double[] b, double r, double[] c, int sides) => m.Stick(new[] { a, b }, new[] { r, r }, c, t => .95 + .1 * t, sides);
        internal static void Disc(Sculpt m, double[] at, double r, double[] c, double[] edge, int sides = 16) { int mid = m.Corner(at, C(0, 1, 0), c); for (int k = 0; k < sides; k++) { double w = 2 * Math.PI * k / sides; m.Corner(C(at[0] + Math.Cos(w) * r, at[1], at[2] + Math.Sin(w) * r), C(0, 1, 0), edge ?? c); } for (int k = 0; k < sides; k++) m.Face(mid, mid + 1 + k, mid + 1 + (k + 1) % sides); }
        internal static void Hoop(Sculpt m, double[] at, double r0, double r1, double[] c, int sides = 18, double light = 1) { int from = m.Count; for (int k = 0; k < sides; k++) { double w = 2 * Math.PI * k / sides; m.Corner(C(at[0] + Math.Cos(w) * r0, at[1], at[2] + Math.Sin(w) * r0), C(0, 1, 0), c, light); m.Corner(C(at[0] + Math.Cos(w) * r1, at[1], at[2] + Math.Sin(w) * r1), C(0, 1, 0), c, light); } for (int k = 0; k < sides; k++) { int a = from + k * 2, b = from + (k + 1) % sides * 2; m.Face(a, a + 1, b); m.Face(a + 1, b + 1, b); } }
        // a ball drawn out along its axes
        internal static void Egg(Sculpt m, double[] at, double[] half, double[] c, int around = 10, int up = 6, double tip = 0)
        {
            int from = m.Count; double co = Math.Cos(tip), si = Math.Sin(tip); for (int u = 0; u <= up; u++) for (int k = 0; k < around; k++)
            {
                double a = Math.PI * (.03 + .94 * u / up), w = 2 * Math.PI * (k + .5 * (u & 1)) / around; double[] d = { Math.Sin(a) * Math.Cos(w), Math.Cos(a), Math.Sin(a) * Math.Sin(w) }, g = { d[0] / half[0], d[1] / half[1], d[2] / half[2] }; double y = d[1] * half[1], z = d[2] * half[2], gy = g[1], gz = g[2];
                m.Corner(C(at[0] + d[0] * half[0], at[1] + y * co - z * si, at[2] + z * co + y * si), C(g[0], gy * co - gz * si, gz * co + gy * si), c, .93 + .1 * d[1]);
            }
            for (int u = 0; u < up; u++) for (int k = 0; k < around; k++) { int a = from + u * around + k, b = from + u * around + (k + 1) % around; m.Face(a, b, a + around); m.Face(b, b + around, a + around); } for (int k = 1; k + 1 < around; k++) { m.Face(from, from + k, from + k + 1); int e = from + up * around; m.Face(e, e + k, e + k + 1); }
        }

        // a log between two points: its bark, and on both ends the rings of its years
        internal static void Log(Sculpt m, double[] a, double[] b, double r, double seed)
        {
            const int S = 11; var d = Sculpt.Unit(Sculpt.Less(b, a)); var side = Sculpt.Unit(Rounding.Cross(d, Math.Abs(d[1]) < .9 ? C(0, 1, 0) : C(1, 0, 0))); var up = Rounding.Cross(side, d); double[] Way(double w) => C(side[0] * Math.Cos(w) + up[0] * Math.Sin(w), side[1] * Math.Cos(w) + up[1] * Math.Sin(w), side[2] * Math.Cos(w) + up[2] * Math.Sin(w));
            double Wide(int k) => r * (.93 + .12 * Sculpt.Dice(k % S, seed)); int from = m.Count; for (int e = 0; e < 2; e++) for (int k = 0; k < S; k++) { var g = Way(2 * Math.PI * k / S); var o = e == 0 ? a : b; m.Corner(C(o[0] + g[0] * Wide(k), o[1] + g[1] * Wide(k), o[2] + g[2] * Wide(k)), g, BARK, .8 + .45 * Sculpt.Dice(k, seed + 3)); }
            for (int k = 0; k < S; k++) { int n = (k + 1) % S; m.Face(from + k, from + n, from + S + k); m.Face(from + n, from + S + n, from + S + k); }
            for (int e = 0; e < 2; e++)
            {
                var o = e == 0 ? a : b; var g = e == 0 ? C(-d[0], -d[1], -d[2]) : d; double[] rings = { .86, .60, .34 }; int last = m.Count; for (int k = 0; k < S; k++) { var w = Way(2 * Math.PI * k / S); m.Corner(C(o[0] + w[0] * Wide(k), o[1] + w[1] * Wide(k), o[2] + w[2] * Wide(k)), g, BARK, 1.1); }
                for (int q = 0; q < 3; q++) for (int half = 0; half < 2; half++) { double f = rings[q] - half * .07; int at = m.Count; for (int k = 0; k < S; k++) { var w = Way(2 * Math.PI * k / S); m.Corner(C(o[0] + w[0] * r * f, o[1] + w[1] * r * f, o[2] + w[2] * r * f), g, CUT, half == 0 ? 1.05 : .72); } for (int k = 0; k < S; k++) { int n = (k + 1) % S; m.Face(last + k, last + n, at + k); m.Face(last + n, at + n, at + k); } last = at; }
                int mid = m.Corner(o, g, CUT, 1.1); for (int k = 0; k < S; k++) m.Face(last + k, last + (k + 1) % S, mid);
            }
        }

        // ---- the things
        static void Well(Sculpt m)
        {
            // three rows of laid stones and a broader one on top, round a dark shaft
            Lathe(m, 0, 0, C(.262, 0, .262, .290, .204, .306), DARK, 16); Lathe(m, 0, 0, C(.205, .30, .20, .20, .20, .10), C(.13, .12, .10), 16); Disc(m, C(0, .155, 0), .201, C(.05, .26, .34), C(.02, .12, .17)); Hoop(m, C(.03, .157, .02), .062, .072, SPRAY, 14, .8);
            for (int row = 0; row < 4; row++)
            {
                bool top = row == 3; int n = top ? 12 : 10; double y0 = top ? .268 : .004 + row * .089, y1 = top ? .318 : y0 + .083; for (int k = 0; k < n; k++)
                {
                    double w = 2 * Math.PI * (k + (row & 1) * .5) / n, h = Math.PI / n - .022, big = .005 * (Sculpt.Dice(k, row + 5) - .5), r1 = (top ? .305 : .280) + big, r0 = top ? .195 : .235, light = .80 + .38 * Sculpt.Dice(k * 3, row * 5 + 1); double[] tint = { STONE[0] * (1 + .10 * (Sculpt.Dice(k, row) - .4)), STONE[1], STONE[2] * (1 - .12 * (Sculpt.Dice(k, row) - .4)) };
                    double[] On(double a, double r, double y) => C(Math.Cos(w + a * h) * r, y, Math.Sin(w + a * h) * r); double[] Out(double a, double up) => C(Math.Cos(w + a * h), up, Math.Sin(w + a * h)); const double E = .010; int at = m.Count;
                    // its face with worn edges: three across, four up
                    double[] A = { -1, -.8, .8, 1 }, Y = { y0, y0 + E, y1 - E, y1 }; for (int u = 0; u < 4; u++) for (int v = 0; v < 4; v++) { bool ex = v == 0 || v == 3, ey = u == 0 || u == 3; var g = Out(A[v] * .6, u == 3 ? .8 : u == 0 ? -.5 : 0); if (ex) { g[0] += -Math.Sin(w) * A[v] * .8; g[2] += Math.Cos(w) * A[v] * .8; } m.Corner(On(A[v], r1 - (ex || ey ? E * .8 : 0), Y[u]), g, tint, light * (ey && u == 0 ? .78 : 1)); }
                    for (int u = 0; u < 3; u++) for (int v = 0; v < 3; v++) { int a = at + u * 4 + v; m.Face(a, a + 1, a + 4); m.Face(a + 1, a + 5, a + 4); }
                    if (top) { int q = m.Count; foreach (double a in new[] { -1.0, 1.0 }) { m.Corner(On(a, r1 - E * .8, y1), C(0, 1, 0), tint, light * 1.05); m.Corner(On(a, r0, y1), C(0, 1, 0), tint, light * .95); m.Corner(On(a, r0, y0), C(-Math.Cos(w), .2, -Math.Sin(w)), tint, light * .6); } m.Face(q, q + 1, q + 3); m.Face(q + 1, q + 4, q + 3); m.Face(q + 1, q + 2, q + 4); m.Face(q + 2, q + 5, q + 4); }
                }
            }
            // the rope round its bar, the bucket over the shaft, the crank
            Bar(m, C(-.05, .62, 0), C(.05, .62, 0), .030, CUT, 8); Bar(m, C(.03, .60, .022), C(.03, .47, .022), .006, CUT, 5); Lathe(m, .03, .022, C(.030, .355, .034, .36, .045, .43, .041, .43, .032, .37, 0, .368), WOOD, 11); Hoop(m, C(.03, .4305, .022), .040, .047, DARK, 11, 1.6);
            m.Stick(new[] { C(-.013, .43, .022), C(.0, .465, .022), C(.03, .475, .022), C(.06, .465, .022), C(.073, .43, .022) }, new[] { .004, .004, .004, .004, .004 }, DARK, t => 1.6, 4); m.Stick(new[] { C(.25, .62, 0), C(.30, .62, 0), C(.30, .54, 0), C(.35, .54, 0) }, new[] { .011, .011, .011, .012 }, DARK, t => 1.5, 6);
        }

        static void Fountain(Sculpt m)
        {
            Lathe(m, 0, 0, C(.372, 0, .372, .028, .350, .045, .340, .12, .362, .145, .372, .165, .366, .188, .318, .188, .306, .176, .302, .08), STONE, 24, 0, .10); Disc(m, C(0, .152, 0), .305, WATER, C(.08, .40, .52), 24); Hoop(m, C(0, .1535, 0), .285, .303, SPRAY, 24, .82);
            Lathe(m, 0, 0, C(.105, .10, .105, .17, .070, .20, .045, .29, .058, .36, .042, .43, .050, .465, .115, .495, .166, .540, .176, .556, .170, .566, .154, .564, .140, .548), STONE, 18, 0, .08); Disc(m, C(0, .552, 0), .152, C(.20, .60, .70), WATER, 18); Lathe(m, 0, 0, C(.030, .54, .034, .575, .016, .595, .030, .620, .018, .645, .003, .655), STONE, 10);
            for (int k = 0; k < 9; k++)
            {
                double w = 2 * Math.PI * (k + .3) / 9, co = Math.Cos(w), si = Math.Sin(w); double[] At(double r, double y) => C(co * r, y, si * r);
                m.Stick(new[] { At(.160, .562), At(.186, .560), At(.210, .500), At(.228, .390), At(.240, .260), At(.246, .150) }, new[] { .010, .009, .008, .008, .010, .013 }, SPRAY, t => .86 + .16 * t, 5); Hoop(m, At(.247, .1545), .016, .030, SPRAY, 9, 1.05);
                if (k % 3 == 0) { double[] Up(double r, double y) => C(Math.Cos(w + .3) * r, y, Math.Sin(w + .3) * r); m.Stick(new[] { Up(.004, .65), Up(.022, .70), Up(.050, .705), Up(.075, .655), Up(.088, .555) }, new[] { .006, .006, .006, .006, .008 }, SPRAY, t => 1, 5); }
            }
        }

        static void Bath(Sculpt m)
        {
            Lathe(m, 0, 0, C(.150, 0, .150, .028, .115, .045, .062, .09, .047, .18, .060, .28, .085, .325, .175, .360, .198, .385, .196, .404, .184, .408, .168, .392, .10, .374), STONE, 18, 0, .10); Disc(m, C(0, .392, 0), .172, WATER, C(.20, .60, .68), 18); Hoop(m, C(-.05, .3935, .03), .030, .037, SPRAY, 12); Hoop(m, C(-.05, .3935, .03), .052, .057, SPRAY, 14, .9);
            Put(m, Sparrow, C(.178, .405, .02), 1, -1.9); Put(m, Sparrow, C(-.05, .372, .03), .95, .6);
        }
        // a sparrow on its feet at the origin, looking along z
        static void Sparrow(Sculpt m)
        {
            double[] back = { .30, .15, .07 }, breast = { .62, .50, .36 }, cap = { .24, .11, .05 }; Egg(m, C(0, .046, -.004), C(.027, .026, .040), breast, 9, 6, -.25); Egg(m, C(0, .054, -.010), C(.0285, .021, .040), back, 9, 5, -.25); Egg(m, C(0, .080, .026), C(.020, .019, .021), breast, 9, 5); Egg(m, C(0, .086, .022), C(.0205, .016, .021), cap, 9, 5);
            m.Stick(new[] { C(0, .079, .043), C(0, .077, .062) }, new[] { .006, .001 }, DARK, t => 1.2, 5); foreach (int s in new[] { -1, 1 }) { Fittings.Ball(m, C(s * .017, .084, .036), .0038, C(.01, .01, .01), 5, 3); Crowns.Blade(m, C(s * .025, .060, .012), Sculpt.Unit(C(s * .10, -.10, -1)), C(s, .5, 0), .062, back, .72); m.Stick(new[] { C(s * .010, .026, .002), C(s * .010, 0, .006), C(s * .010, .001, .018) }, new[] { .0024, .0022, .0018 }, C(.46, .22, .10), t => 1, 4); }
            Crowns.Blade(m, C(0, .055, -.036), Sculpt.Unit(C(0, .12, -1)), C(0, 1, 0), .056, cap, .9);
        }

        static void Fisherman(Sculpt m)
        {
            double[] S = { .55, .57, .52 }, D = { .46, .48, .44 }; void Limb(double[] r, params double[][] at) => m.Stick(at, r, S, t => .9 + .1 * t, 9);
            Lathe(m, 0, 0, C(.150, .16, .150, .175, .125, .19, 0, .191), D, 14, 0, .12);
            foreach (int s in new[] { -1, 1 }) { Limb(C(.036, .034, .042), C(s * .045, .33, 0), C(s * .050, .25, .004), C(s * .052, .20, .010)); Egg(m, C(s * .054, .205, .034), C(.034, .022, .055), D, 9, 5); Limb(C(.044, .046), C(s * .050, .262, .004), C(s * .050, .248, .004)); }
            Lathe(m, 0, 0, C(.110, .285, .118, .30, .108, .36, .098, .43, .100, .49, .082, .535, .040, .560), S, 14, 0, .06); Hoop(m, C(0, .305, 0), .100, .118, D, 14, .6); for (int k = 0; k < 3; k++) Fittings.Ball(m, C(0, .36 + k * .055, .106 - k * .004), .009, D, 6, 4);
            // the right arm up to the rod, the left one with the day's fish
            Limb(C(.036, .034, .027), C(.082, .505, 0), C(.145, .425, .030), C(.142, .47, .100)); Egg(m, C(.140, .478, .108), C(.024, .024, .024), S, 8, 5); Limb(C(.036, .033, .026), C(-.082, .505, 0), C(-.140, .410, .010), C(-.142, .335, .050)); Egg(m, C(-.143, .325, .056), C(.023, .023, .023), S, 8, 5);
            m.Stick(new[] { C(.135, .17, .130), C(.140, .48, .108), C(.150, .74, .100), C(.175, .92, .135), C(.21, 1.00, .20) }, new[] { .011, .010, .008, .006, .004 }, D, t => 1, 6); Fittings.Drum(m, C(.128, .40, .113), C(1, 0, 0), .026, .024, .024, D, 10); m.Stick(new[] { C(.21, 1.00, .20), C(.214, .72, .215), C(.216, .52, .22) }, new[] { .0022, .0022, .0022 }, D, t => 1.1, 3); Egg(m, C(.216, .51, .22), C(.009, .014, .009), D, 6, 4);
            Egg(m, C(-.143, .245, .062), C(.017, .062, .030), S, 9, 7); foreach (int s in new[] { -1, 1 }) Crowns.Blade(m, C(-.143, .190, .062), Sculpt.Unit(C(0, -1, s * .7)), C(-1, 0, .3), .040, D, 1.05); m.Stick(new[] { C(-.143, .30, .062), C(-.143, .335, .058) }, new[] { .004, .004 }, D, t => 1, 4);
            // the head: beard, nose, eyes in the shade of the sou'wester
            Egg(m, C(0, .605, .008), C(.058, .062, .058), S, 12, 8); Egg(m, C(0, .575, .036), C(.050, .046, .040), D, 11, 6); Egg(m, C(0, .606, .068), C(.012, .013, .014), S, 7, 4); foreach (int s in new[] { -1, 1 }) Egg(m, C(s * .023, .620, .058), C(.008, .008, .006), C(.22, .23, .21), 6, 4);
            Put(m, h => { Lathe(h, 0, 0, C(.105, -.012, .112, -.006, .070, .018, .064, .045, .048, .072, .020, .084, .002, .086), S, 14, 0, .05); Hoop(h, C(0, -.012, 0), .050, .105, D, 14, .55); Egg(h, C(0, -.010, -.050), C(.070, .008, .070), S, 10, 4, .25); }, C(0, .650, .004), 1);
        }

        static void Sundial(Sculpt m)
        {
            Lathe(m, 0, 0, C(.170, 0, .170, .036, .132, .055, .092, .09, .080, .17, .092, .25, .130, .285, .235, .305, .268, .322, .270, .346, .256, .356, .002, .357), STONE, 24, 0, .10); Hoop(m, C(0, .3585, 0), .165, .222, BRASS, 24, 1.05); Hoop(m, C(0, .3580, 0), .030, .075, BRASS, 18, .85);
            for (int k = 0; k < 12; k++) { double w = 2 * Math.PI * k / 12, wide = k % 3 == 0 ? .009 : .0045, r0 = k % 3 == 0 ? .172 : .182, co = Math.Cos(w), si = Math.Sin(w); int q = m.Count; foreach (var (r, s) in new[] { (r0, -1), (.216, -1), (.216, 1), (r0, 1) }) m.Corner(C(co * r - si * wide * s, .3598, si * r + co * wide * s), C(0, 1, 0), DARK); m.Face(q, q + 1, q + 2); m.Face(q, q + 2, q + 3); }
            // the pointer, and the shadow it throws on the plate in the afternoon
            double[] a = { 0, .357, .125 }, b = { 0, .357, -.120 }, top = { 0, .560, -.120 }, bow = { 0, .4585, .0025 }; foreach (int s in new[] { -1, 1 }) { int q = m.Count; foreach (var v in new[] { a, b, top, bow }) m.Corner(C(s * .007, v[1], v[2]), C(s, 0, 0), BRASS, s > 0 ? 1.1 : .8); m.Face(q, q + 1, q + 3); m.Face(q + 1, q + 2, q + 3); }
            void Edge(double[] g, params double[][] v) { for (int k = 0; k + 1 < v.Length; k++) { int q = m.Count; foreach (var e in new[] { v[k], v[k + 1] }) foreach (int s in new[] { -1, 1 }) m.Corner(C(s * .007, e[1], e[2]), g, BRASS, 1.3); m.Face(q, q + 1, q + 2); m.Face(q + 1, q + 3, q + 2); } } Edge(C(0, .8, .6), a, bow, top); Edge(C(0, 0, -1), top, b);
            int k0 = m.Count; double[] shade = { .20, .18, .15 }; m.Corner(C(0, .3603, .120), C(0, 1, 0), shade); m.Corner(C(0, .3603, -.115), C(0, 1, 0), shade); m.Corner(C(.150, .3603, -.050), C(0, 1, 0), shade); m.Face(k0, k0 + 1, k0 + 2);
        }

        // round the fire: field stones, charred sticks, and logs to sit on
        static void Hearth(Sculpt m, Sculpt.Part q)
        {
            if (q.Faces == 20) Fittings.Pebble(m, C(q.Mid(0), q.Mid(1), q.Mid(2)), .064, q.Col, q.Mid(0) * 41 + q.Mid(2) * 23);
            else if (q.Faces == 28) Log(m, C(q.Mid(0), q.Lo[1], q.Mid(2)), C(q.Mid(0), q.Hi[1], q.Mid(2)), .082, q.Mid(0) * 7 + q.Mid(2) * 3);
            else { double w = q.Mid(1) * 61, l = .15, co = Math.Cos(w), si = Math.Sin(w), y = q.Mid(1); m.Stick(new[] { C(-co * l, y - .012, -si * l), C(co * .02, y + .004, si * .02), C(co * l, y + .012, si * l) }, new[] { .021, .024, .019 }, C(.13, .07, .04), t => .55 + .9 * Math.Abs(t - .5) * 2, 7); }
        }

        // the jug of kvass and the pie on the picnic table
        static void Meal(Sculpt m)
        {
            Lathe(m, .16, 0, C(.036, .385, .040, .39, .056, .43, .054, .47, .036, .505, .032, .525, .039, .542, .034, .542, .028, .525, .026, .50), CLAY, 14, .16); Hoop(m, C(.16, .524, 0), .0, .029, C(.16, .06, .02), 12); Lathe(m, .16, 0, C(.0565, .438, .0570, .447, .0565, .456), C(.88, .74, .50), 14); m.Stick(new[] { C(.196, .525, 0), C(.226, .515, 0), C(.232, .475, 0), C(.212, .435, 0) }, new[] { .007, .008, .008, .007 }, CLAY, t => .9, 6);
            Lathe(m, -.17, 0, C(.052, .386, .080, .392, .088, .400, .082, .400, .074, .394), C(.84, .82, .76), 16); Lathe(m, -.17, 0, C(.070, .392, .076, .404, .070, .414, .055, .416), C(.76, .42, .13), 16, 0, .16); Disc(m, C(-.17, .4155, 0), .058, C(.52, .06, .05), C(.60, .10, .05), 14);
            foreach (int s in new[] { -1, 0, 1 }) { double h = Math.Sqrt(.066 * .066 - s * s * .036 * .036); m.Stick(new[] { C(-.17 - h, .4165, s * .036), C(-.17 + h, .4165, s * .036) }, new[] { .0065, .0065 }, C(.80, .48, .17), t => 1.05, 5); m.Stick(new[] { C(-.17 + s * .036, .4185, -h), C(-.17 + s * .036, .4185, h) }, new[] { .0065, .0065 }, C(.80, .48, .17), t => .95, 5); }
        }

        // the telescope's tube along z, eyepiece behind, where the page has its three drums
        static void Tube(Sculpt m)
        {
            void Ring(double u, double r) => Fittings.Drum(m, C(0, 0, u), C(0, 0, 1), .012, r, r, C(.95, .72, .28), 16); Fittings.Drum(m, C(0, 0, -.16), C(0, 0, 1), .035, .017, .013, C(.02, .02, .02), 10); Fittings.Drum(m, C(0, 0, -.13), C(0, 0, 1), .12, .024, .024, C(.95, .72, .28), 14); Fittings.Drum(m, C(0, 0, -.03), C(0, 0, 1), .15, .033, .033, BRASS, 16); Fittings.Drum(m, C(0, 0, .10), C(0, 0, 1), .195, .041, .041, BRASS, 16, C(.16, .30, .36)); Ring(-.034, .037); Ring(.096, .045); Ring(.286, .046); Lathe(m, 0, 0, C(.010, -.055, .012, -.03), DARK, 8);
        }

        // a wooden horse between its rockers, along z; it stood there in boxes
        static void Horse(Sculpt m)
        {
            double[] white = { .88, .82, .72 }, grey = { .42, .45, .49 }, hair = { .10, .055, .03 }, red = { .62, .05, .04 }, blue = { .05, .17, .46 }; void Limb(double[] c, double[] r, params double[][] at) => m.Stick(at, r, c, t => .96 + .06 * t, 10);
            Limb(white, C(.040, .066, .072, .068, .070, .052), C(0, .372, -.172), C(0, .366, -.130), C(0, .358, -.050), C(0, .358, .040), C(0, .368, .115), C(0, .385, .160)); Limb(white, C(.062, .052, .042, .038), C(0, .380, .110), C(0, .455, .165), C(0, .530, .200), C(0, .590, .215)); Limb(white, C(.036, .043, .037, .029, .027), C(0, .600, .195), C(0, .592, .230), C(0, .568, .280), C(0, .540, .320), C(0, .530, .336));
            Egg(m, C(0, .529, .341), C(.0285, .025, .019), grey, 9, 5); foreach (int s in new[] { -1, 1 })
            {
                foreach (int e in new[] { -1, 1 }) { Limb(white, C(.034, .024, .017, .018), C(s * .040, .340, e * .125), C(s * .062, .225, e * .142 + .008), C(s * .078, .125, e * .150), C(s * .087, .080, e * .155)); Fittings.Drum(m, C(s * .087, .056, e * .155), C(0, 1, 0), .030, .023, .019, hair, 9); }
                Fittings.Ball(m, C(s * .0365, .590, .258), .0085, C(.01, .01, .01), 7, 4); Fittings.Ball(m, C(s * .016, .536, .356), .004, hair, 5, 3); m.Stick(new[] { C(s * .022, .622, .200), C(s * .028, .652, .196), C(s * .026, .676, .204) }, new[] { .013, .011, .002 }, white, t => .95, 6);
                // dapples on its flanks, the bridle's cheek strap and rosette
                foreach (var (z, y, r) in new[] { (-.135, .395, .013), (-.105, .345, .016), (-.150, .350, .010), (.085, .400, .013), (.110, .350, .015), (.135, .395, .010), (-.115, .315, .010), (.075, .320, .010) }) { double k = (y - .362) / .073, x = Math.Sqrt(Math.Max(.05, 1 - k * k)); Egg(m, C(s * .0665 * x, y, z), C(.0045, r, r), grey, 8, 4); }
                m.Stick(new[] { C(s * .030, .628, .214), C(s * .041, .592, .238), C(s * .037, .560, .262), C(s * .035, .548, .300) }, new[] { .0045, .0045, .0045, .0045 }, red, t => 1, 4); Fittings.Ball(m, C(s * .042, .592, .238), .009, BRASS, 7, 4); m.Stick(new[] { C(s * .035, .548, .300), C(s * .060, .480, .190), C(s * .040, .452, .055) }, new[] { .004, .004, .004 }, red, t => .9, 4);
            }
            m.Stick(new[] { C(-.036, .548, .300), C(0, .577, .306), C(.036, .548, .300) }, new[] { .0045, .0045, .0045 }, red, t => 1, 4); Bar(m, C(-.082, .575, .205), C(.082, .575, .205), .009, WOOD, 7); foreach (int s in new[] { -1, 1 }) Fittings.Ball(m, C(s * .084, .575, .205), .012, WOOD, 7, 4);
            for (int k = 0; k < 9; k++) { double u = k / 8.0, z = .222 - .125 * u, y = .640 - .185 * u; for (int s = -1; s <= 1; s += 2) Crowns.Blade(m, C(s * .006, y, z - .004), Sculpt.Unit(C(s * .9, -.75, -.75)), C(s * .6, .3, -.8), .074, hair, 1 + .5 * Sculpt.Dice(k, s)); } for (int k = 0; k < 3; k++) Crowns.Blade(m, C((k - 1) * .010, .642, .214), Sculpt.Unit(C((k - 1) * .35, -.15, 1)), C(0, 1, .4), .052, hair, 1.2);
            m.Stick(new[] { C(0, .398, -.170), C(0, .400, -.215), C(0, .350, -.250), C(0, .270, -.258), C(0, .205, -.240) }, new[] { .012, .020, .028, .022, .003 }, hair, t => 1.1 + .3 * t, 8);
            void Cloth(double z0, double z1, double r, double wide, double[] c) { const int N = 10; int from = m.Count; for (int e = 0; e < 4; e++) for (int k = 0; k <= N; k++) { double w = (k / (double)N * 2 - 1) * wide, z = e == 0 ? z0 : e == 1 ? z0 + .006 : e == 2 ? z1 - .006 : z1, q = e == 0 || e == 3 ? r - .006 : r; m.Corner(C(Math.Sin(w) * q, .359 + Math.Cos(w) * q, z), C(Math.Sin(w), Math.Cos(w), e == 0 ? -.7 : e == 3 ? .7 : 0), c, .9 + .12 * Math.Cos(w)); } for (int e = 0; e < 3; e++) for (int k = 0; k < N; k++) { int a = from + e * (N + 1) + k; m.Face(a, a + 1, a + N + 1); m.Face(a + 1, a + N + 2, a + N + 1); } }
            Cloth(-.085, .055, .0770, 1.75, blue); Cloth(-.079, -.071, .0785, 1.76, C(.90, .64, .20)); Cloth(.041, .049, .0785, 1.76, C(.90, .64, .20)); Cloth(-.060, .035, .0850, 1.05, red); Egg(m, C(0, .447, -.058), C(.045, .016, .012), red, 9, 5); Egg(m, C(0, .445, .034), C(.022, .016, .010), red, 8, 5); Cloth(-.020, -.004, .0785, 3.14, WOOD);
        }
    }
}
