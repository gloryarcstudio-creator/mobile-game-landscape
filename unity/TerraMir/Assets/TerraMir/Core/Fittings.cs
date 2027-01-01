// Step U776: things at the page's plain buildings that were only hinted at by a box or two, made anew: the explorers' telescope on its tripod (its brass was taken for thatch), the ladder of the watch
// tower (a slanting board that began half a cell above the ground), the teeth of the sawmill's blade, the scarecrow's shirt, straw and hat, the lighthouse's lamp room and railing, the arch of the
// baker's oven and the cap of its chimney. In the model's own space (y up, z toward the front).
// Step U777: the sails of both mills (four bare planks; on the page's windmill a lattice of straight bars): canvas that the wind fills on a twisted lattice; the many-sided lumps on the counters of the
// market: heaps of apples, pumpkins and cabbages; the flags (boards) as cloth in the wind, the map on the explorers' table, the doorway of their tent, the stones round the summer fire.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Fittings
    {
        static double[] C(params double[] c) => c;
        static readonly double[] BRASS = { .74, .46, .10 }, SHINE = { .95, .72, .28 }, DARK = { .10, .055, .03 }, WOOD = { .30, .16, .07 }, PALE = { .52, .32, .14 }, STEEL = { .60, .65, .68 }, STRAW = { .86, .62, .18 }, SACK = { .72, .54, .30 }, SHIRT = { .16, .30, .52 }, PATCH = { .80, .22, .10 }, CREAM = { .84, .76, .60 }, BRICK = { .44, .14, .07 },
            CANVAS = { .86, .78, .60 }, DYED = { .62, .13, .07 }, APPLE = { .78, .07, .04 }, GREENISH = { .62, .70, .16 }, PUMPKIN = { .92, .36, .04 }, HEART = { .56, .80, .36 }, CABBAGE = { .30, .62, .20 }, PANE = { .27, .53, .63 };

        // type: the mesh's name without its «Site»; rest: the corners that stay; false: nothing here is made anew
        public static bool Strip(string type, IReadOnlyList<float> p, IReadOnlyList<float> c, List<int> rest, List<double> pos, List<double> nor, List<double> col, List<int> tri)
        {
            if (HutWindows.Is(type)) { for (int k = 0; k < p.Count / 3; k++) rest.Add(k); Windowed(p, pos, nor, col, tri); return true; }      // step U906
            string whole = Upgraded.Is(type) ? type : null; if (type.StartsWith("bld_")) type = type.Substring(4); if (type.EndsWith("2")) type = type.Substring(0, type.Length - 1); if (Array.IndexOf(TYPES, type) < 0) return false;
            var m = new Sculpt(pos, nor, col, tri); int seed = 0; foreach (var q in Sculpt.Split(p, c)) { seed++; if (Festivities.Rise("bld_" + type) > 0 && Herds.Sailcloth(m, p, c, q, seed)) continue; if (whole != null && c.Count > 0 && Herds.Yardpiece(m, whole, q, type == "quarry" ? Upgraded.PAVING : 0)) continue; if (!Instead(m, type, q)) rest.AddRange(q.At); } if (type == "quarry" && c.Count > 0 && rest.Count > Stoneyard.BARE) Stoneyard.Lift(m); return tri.Count > 0;
        }
        // the windows of a round hut; Unity's triangles are turned the other way
        internal static void Windowed(IReadOnlyList<float> p, List<double> pos, List<double> nor, List<double> col, List<int> tri) { int n = p.Count / 3; var walls = new float[n * 3]; for (int k = 0; k < n; k++) { int from = k % 3 == 0 ? k : k % 3 == 1 ? k + 1 : k - 1; for (int i = 0; i < 3; i++) walls[k * 3 + i] = p[from * 3 + i]; } HutWindows.Make(walls, pos, nor, col, tri); }
        public static readonly string[] TYPES = { "explorer", "tower", "sawmill", "farm", "light", "bakery", "blades", "wm_sails", "wm_cap", "market", "shipyard", "school", "sch_bell", "rs_dec_fire", "weaver", "tools", "museum", "carpenter", "quarry", "lodge", "obs", "terem", "birdst", "apiary", "songcourt", "ringyard", "teahouse", "feastgrove", "dyefair", "fort", "mill", "stable", "inn", "boats", "windmill", "garden", "pavil", "oldq", "manor", "nhall", "office" };
        public static bool Own(string key) => key.StartsWith("bld_market") || key.StartsWith("bld_teahouse") || HutWindows.Is(key) || Cottages.Is(key) || Festivities.Rise(key) > 0;      // the island's own models among them
        public static bool Is(string critter) => critter == "rs_dec_fire";          // the models of the scenes among them

        // how far the wind moves what was made at this place (as Shaders/Cladding has it): the loose end of a flag
        public static double Sway(string type, double x, double y, double z)
        {
            foreach (var f in FLAGS) if (type == f.Type || type == f.Type + "2") { double u = (x - f.X) / f.Long; if (u > .01 && u < 1.1 && Math.Abs(y - f.Y) < f.High && Math.Abs(z - f.Z) < .12) return 1.1 * u; }
            if (type == "bld_weaver" && Math.Abs(z - Wares.LINE) < .09 && x > .26 && x < .84 && y < Wares.BAR - .02) return .45 * (Wares.BAR - y) / .38;      // the cloths on their bar (step U780)
            if (type == "birdst" && x > 1.69 && Math.Abs(z + .15) < .10 && y > 1.02 && y < 1.26) return .9 * (x - 1.69) / .30;      // the wind sock (step U1051)
            if (Upgraded.Is(type)) return Upgraded.Sway(x, y, z);      // step U1131
            if (type == "bld_farm2" && y > .9 && x > -.835 && Math.Abs(z + .86) < .08) return .9 * (x + .84) / .36;      // the pennant (step U1055)
            return 0;
        }
        // the flags: where each begins at its pole, the middle of its height, how long and how high it is, and the colours of its bands from the top
        sealed class Banner { public string Type; public double X, Y, Z, Long, High; public double[][] Bands; }
        static readonly Banner[] FLAGS =
        {
            new Banner { Type = "bld_tower", X = .012, Y = 3.08, Z = 0, Long = .34, High = .19, Bands = new[] { C(.90, .42, .05), C(.90, .82, .64), C(.90, .42, .05) } },
            new Banner { Type = "bld_explorer", X = .62, Y = 1.36, Z = -.5, Long = .42, High = .24, Bands = new[] { C(.72, .12, .06), C(.72, .12, .06) } },
            new Banner { Type = "bld_shipyard", X = 1.27, Y = 2.2, Z = -1.15, Long = .42, High = .24, Bands = new[] { C(.02, .22, .27), C(.02, .22, .27), C(.90, .82, .64) } },
            new Banner { Type = "fort", X = .218, Y = 2.82, Z = -.75, Long = .42, High = .22, Bands = new[] { C(.90, .82, .64), C(.03, .23, .26), C(.90, .82, .64) } },
        };

        static bool Path(Sculpt.Part q, double x, double z) => q.Faces == 12 && q.Half(1) < .02 && q.Hi[1] < .07 && q.Half(2) > .9 && Math.Abs(q.Mid(0) - x) < .02 && Math.Abs(q.Mid(2) - z) < .02;
        // step U1112: the kerb round the paved yard before a house, whose paving Core/Masonry lays
        static void Forecourt(Sculpt m, string type, Sculpt.Part q, double[] c) { var plan = Courtyard.Of(type); if (plan.Slab(q)) Courtyard.Kerb(m, plan, c); }
        // what comes in the place of this part; false: it stays (and may have got something beside it)
        static bool Instead(Sculpt m, string type, Sculpt.Part q)
        {
            bool At(double x, double y, double z, double e = .03) => Math.Abs(q.Mid(0) - x) < e && Math.Abs(q.Mid(1) - y) < e && Math.Abs(q.Mid(2) - z) < e;
            switch (type)
            {
                case "blades": if (q.Faces == 12 && q.Half(0) < .07 && q.Half(1) < .07) Sails(m, 1.0, .19, .055, 7); return true;
                case "wm_sails": if (q.Faces == 32) Sails(m, 1.36, .27, .08, 9); return true;
                case "market": if (q.Faces != 18 || Math.Abs(q.Half(0) - .043) > .004 || Math.Abs(q.Half(1) - .035) > .003 || q.Lo[1] < .4) return false; Stallgoods(m, q); return true;
                case "explorer":
                    if (q.Faces == 18 && q.Hi[1] > .9) { Herds.CampTent(m); Herds.Travelboard(m); return false; }                    // steps U995: what is on the canvas, U1229: the travellers' board
                    if (q.Faces == 32 && At(.62, .529, .455)) { Telescope(m); return true; }
                    if (q.Faces == 12 && At(.81, 1.36, -.5)) { Flag(m, FLAGS[1]); return true; } if (q.Faces == 12 && At(.05, .335, .62)) { Chart(m); return false; } if (q.Faces == 9 && At(-.3, .25, .383)) { Doorway(m); return true; }
                    return q.Faces == 12 && q.Half(0) < .021 && Math.Abs(q.Half(1) - .23) < .01 && q.Mid(0) > .5;       // the three upright legs
                case "tower": Herds.Watching(m, type, q); if (q.Faces == 12 && At(0, 1.1, .62)) { Ladder(m); return true; } if (q.Faces == 12 && At(.16, 3.08, 0)) { Flag(m, FLAGS[0]); return true; } return Herds.Watchtower(m, q);      // step U1043 (Core/Lookouts)
                case "shipyard": Forecourt(m, type, q, C(.44, .41, .35)); if (q.Faces != 12 || !At(1.45, 2.2, -1.15)) return Herds.Slipway(m, q) || Herds.Shiphall(m, q); if (q.Half(1) > .1) Flag(m, FLAGS[2]); return true;      // step U993 (Core/Boathouse): the ship on its slip
                case "fort": if (q.Faces == 12 && At(.38, 2.82, -.75)) { if (q.Half(1) > .05) Flag(m, FLAGS[3]); return true; } return Garrison.Instead(m, q);      // step U794
                case "mill": if (q.Faces == 30) Herds.Millstead(m); if (q.Faces == 30) Garrison.Knob(m, q.Mid(0), q.Hi[1], q.Mid(2), C(.20, .09, .035), C(.62, .36, .12)); return false;
                case "school": Forecourt(m, type, q, C(.54, .47, .33)); return Herds.Schoolhouse(m, q);      // step U1053 (Core/Schoolhouse)
                case "sch_bell": return Herds.Schoolbell(m, q);
                case "nhall": Forecourt(m, type, q, C(.52, .45, .32)); return Herds.Commonhouse(m, q);      // step U1050 (Core/Townhalls)
                case "stable": if (Herds.Stablehouse(m, q) || Herds.StableYard(m, q)) return true; return Herds.Paddock(m, q);      // steps U990 (Core/Teamster), U1055 (Core/Farmsteads)
                case "inn": Forecourt(m, type, q, C(.50, .42, .31)); return Herds.InnTable(m, q) || Herds.Innhouse(m, q);           // steps U991 (Core/Strangers), U1052 (Core/Hostelry)
                case "windmill": return Herds.Millyard(m, q) || Herds.Smockmill(m, q);      // steps U994 (Core/Millyard), U1052 (Core/Hostelry)
                case "wm_cap": return Herds.Millcap(m, q);
                case "office": return Herds.Harbouroffice(m, q);                               // step U1077 (Core/Customs)
                case "boats": return Herds.Station(m, q) || Herds.Boatshed(m, q);          // steps U992 (Core/Boathouse), U1054 (Core/Boatsheds)
                case "rs_dec_fire": if (q.Faces != 20) return false; Pebble(m, C(q.Mid(0), q.Mid(1), q.Mid(2)), .062, q.Col, q.Mid(0) * 41 + q.Mid(2) * 23); return true;
                case "weaver": if (Herds.WeaverHouse(m, q)) return true;                                     // step U1040 (Core/Workshops); step U780 (Core/Wares)
                    if (q.Faces == 32) { Wares.Yarn(m, q); return true; }
                    if (q.Faces != 12 || q.Half(1) < .1) return false; if (q.Half(2) < .011) { Wares.Cloth(m, q); return true; } if (At(.675, .32, -.1)) { Wares.Loom(m, q); return true; } return false;
                case "tools": if (q.Faces == 12 && At(.35, .24, .6) || !Herds.Toolshop(m, q)) { } else return true; if (q.Faces == 12 && At(.35, .24, .6)) { Wares.Anvil(m, .35, .26, .6); return true; } return q.Faces == 12 && At(.35, .31, .6);
                case "carpenter": if (Herds.JoinersShop(m, q)) return true; if (q.Faces != 12 || !At(.55, .41, .52)) return false; Wares.Plane(m, q); return true;
                case "museum": if (Herds.Gallery(m, q)) return true; if (q.Faces == 80) { Wares.Jar(m, q); return true; } if (q.Faces == 20) { Wares.Crystals(m, q); return true; } return false;
                case "quarry": return Stoneyard.Instead(m, q);                                             // step U785
                case "lodge":                                                                              // the green balls in the ranger's bed; the house itself: Core/Rangers (step U1051)
                    if (q.Faces != 80 || Math.Abs(q.Half(0) - .06) > .01 || Math.Abs(q.Mid(1) - .07) > .02) return Herds.Rangerhouse(m, q); Cabbage(m, q.Mid(0), .042, q.Mid(2), q.Mid(0) * 7 + q.Mid(2) * 5, 1.25 + .2 * Sculpt.Dice(q.Mid(0) * 9, q.Mid(2) * 13)); return true;
                case "obs": if (q.Faces == 12 && At(Math.Sign(q.Mid(0)) * .45, .68, .43)) { Pane(m, q); return true; } return Herds.Skydome(m, q);      // step U1044 (Core/Restorations)
                case "pavil": return Herds.Pavilion(m, q); case "oldq": return Herds.Stonecrane(m, q);
                case "manor": if (Path(q, 0, .95)) Courtyard.Lined(m, -.75, .75, .36, 1.86, .05, C(.52, .48, .38), 1); return Herds.Manorhouse(m, q);      // step U1047 (Core/Estates)
                case "terem": if (Courtyard.Slab(q)) Courtyard.Kerb(m, C(.50, .43, .30)); return Herds.Teremhouse(m, q);      // step U1048 (Core/Terem)       // step U787; the paving itself: Core/Masonry
                case "birdst": Herds.Watching(m, type, q);                                                  // step U1010
                    if (Courtyard.Slab(q)) { Courtyard.Kerb(m, C(.40, .40, .34)); return false; } if (q.Faces != 80 || q.Half(0) < .11 || Math.Abs(q.Col[0] - q.Col[1]) > .02) return Herds.Birdstation(m, q);
                    Pebble(m, C(q.Mid(0), .05 + q.Half(1) * .5, q.Mid(2)), q.Half(0), C(q.Col[0] * 1.25, q.Col[1] * 1.25, q.Col[2] * 1.25), q.Mid(0) * 7 + q.Mid(2) * 3); Courtyard.Tuft(m, q.Mid(0) - q.Half(0) * .9, .045, q.Mid(2) + q.Half(2) * .7, .10, 6, C(.30, .42, .09), q.Mid(0)); return true;
                case "songcourt": if (Festivities.Floor(q)) { Festivities.Frame(m); Herds.Festivefloor(m, q); return true; } return Pleasures.Court(m, q) | Herds.Festivewood(m, q);                                             // step U788
                case "ringyard": if (Festivities.Floor(q)) { Festivities.Frame(m); Herds.Festivefloor(m, q); return true; } if (q.Faces == 12 && q.Half(1) < .016 && q.Half(0) > .6) { Festivities.Sand(m, q); return true; } return Pleasures.Rings(m, q);
                case "teahouse": return Pleasures.Tea(m, q);
                case "feastgrove": if (Festivities.Floor(q)) { Festivities.Frame(m); Herds.Festivefloor(m, q); return true; } return Festivities.Grove(m, q) | Herds.Festivewood(m, q);      // step U789
                case "dyefair": if (Festivities.Floor(q)) { Festivities.Frame(m); Herds.Festivefloor(m, q); return true; } return Festivities.Fair(m, q) | Herds.Festivewood(m, q);
                case "apiary": if (Path(q, -.75, .60)) Courtyard.Lined(m, -1, -.5, -.58, 1.80, .06, C(.46, .41, .31), 2); if (!Courtyard.Slab(q)) return Herds.Beeyard(m, q); Courtyard.Lawn(m, q.Col); return true;      // step U1054 (Core/Beeyard)
                case "sawmill": if (Herds.Sawhouse(m, q)) return true; if (q.Faces == 88 && Math.Abs(q.Half(0) - .29) < .02) { Saw(m, q); return true; } return false;
                case "farm":
                    if (q.Faces == 20 && At(.6, .82, -.5)) { Scarecrow(m, .6, -.5); return true; }
                    return q.Faces == 18 && At(.6, .93, -.5) || Herds.Fieldbed(m, q);      // step U1055 (Core/Farmsteads)
                case "light": if (q.Faces == 176) { Lamp(m); Herds.Beaconry(m); } return false;
                case "garden": return Herds.Gardenhouse(m, q);      // step U1042 (Core/Landmarks)
                case "bakery": if (Herds.Bakehouse(m, q)) { if (q.Half(1) > .3 && q.Half(0) < .09) Cap(m, q); return true; }      // step U1040
                    if (q.Faces == 20 && Math.Abs(q.Mid(1) - .37) < .02) { Wares.Loaf(m, q); return true; }           // step U780
                    if (q.Faces == 12 && At(.68, .17, .68)) { Arch(m, .68, .10, .700); return Herds.Ovenmouth(m); }      // step U1040
                    if (q.Faces == 12 && Math.Abs(q.Half(1) - .36) < .01 && At(.68, .58, .22)) Cap(m, q); return false;
            }
            return false;
        }

        static void Rod(Sculpt m, double[] a, double[] b, double r0, double r1, double[] c, int sides = 7, double light = 1) => m.Stick(new[] { a, b }, new[] { r0, r1 }, c, t => light * (.92 + .12 * t), sides);

        // a short drum with flat ends: from a along d
        internal static void Drum(Sculpt m, double[] a, double[] d, double length, double r0, double r1, double[] c, int sides = 14, double[] end = null)
        {
            d = Sculpt.Unit(d); var side = Sculpt.Unit(Rounding.Cross(d, Math.Abs(d[1]) < .9 ? C(0, 1, 0) : C(1, 0, 0))); var up = Rounding.Cross(side, d); double[] On(double w, double r, double u) => C(a[0] + d[0] * u + (side[0] * Math.Cos(w) + up[0] * Math.Sin(w)) * r, a[1] + d[1] * u + (side[1] * Math.Cos(w) + up[1] * Math.Sin(w)) * r, a[2] + d[2] * u + (side[2] * Math.Cos(w) + up[2] * Math.Sin(w)) * r); int from = m.Count;
            for (int e = 0; e < 2; e++) for (int k = 0; k < sides; k++) { double w = 2 * Math.PI * k / sides; m.Corner(On(w, e == 0 ? r0 : r1, e * length), C(side[0] * Math.Cos(w) + up[0] * Math.Sin(w), side[1] * Math.Cos(w) + up[1] * Math.Sin(w), side[2] * Math.Cos(w) + up[2] * Math.Sin(w)), c); }
            for (int k = 0; k < sides; k++) { int n = (k + 1) % sides; m.Face(from + k, from + n, from + sides + k); m.Face(from + n, from + sides + n, from + sides + k); }
            for (int e = 0; e < 2; e++) { var g = e == 0 ? C(-d[0], -d[1], -d[2]) : d; int mid = m.Corner(On(0, 0, e * length), g, end ?? c, 1.05); for (int k = 0; k < sides; k++) m.Corner(On(2 * Math.PI * k / sides, e == 0 ? r0 : r1, e * length), g, end ?? c, 1); for (int k = 0; k < sides; k++) m.Face(mid, mid + 1 + k, mid + 1 + (k + 1) % sides); }
        }

        static void Telescope(Sculpt m)
        {
            double[] eye = { .62, .447, .252 }, d = Sculpt.Unit(C(0, .172, .384)); double[] On(double u) => C(eye[0], eye[1] + d[1] * u, eye[2] + d[2] * u);
            Drum(m, On(0), d, .03, .030, .024, DARK, 12); Drum(m, On(.02), d, .15, .027, .027, SHINE); Drum(m, On(.15), d, .16, .037, .037, BRASS); Drum(m, On(.29), d, .19, .048, .048, BRASS); foreach (var (u, r) in new[] { (.145, .042), (.285, .053), (.455, .056) }) Drum(m, On(u), d, .022, r, r, SHINE); Drum(m, On(.476), d, .003, .046, .046, C(.20, .38, .48), 14, C(.24, .46, .58));
            var hub = On(.235); hub[1] -= .055; Drum(m, C(hub[0], hub[1] - .02, hub[2]), C(0, 1, 0), .05, .028, .024, DARK, 10);
            for (int k = 0; k < 3; k++) { double w = Math.PI / 2 + 2 * Math.PI * k / 3; var foot = C(hub[0] + Math.Cos(w) * .19, 0, hub[2] + Math.Sin(w) * .19); Rod(m, C(hub[0] + Math.Cos(w) * .02, hub[1], hub[2] + Math.Sin(w) * .02), foot, .015, .012, WOOD); Drum(m, C(foot[0], 0, foot[2]), C(0, 1, 0), .03, .016, .015, BRASS, 8); var at = C(hub[0] + Math.Cos(w) * .10, hub[1] * .53, hub[2] + Math.Sin(w) * .10); Rod(m, C(hub[0], hub[1] * .53, hub[2]), at, .006, .006, BRASS, 5); }
        }

        // four sails round the hub at the origin, which turn to the left as one looks at them: the stock, the canvas behind it with its lattice, the narrow boards before it. The root stands more
        // across the wind than the tip
        static void Sails(Sculpt m, double length, double wide, double hub, int bars)
        {
            double root = length * .27, tip = length * .97; double Twist(double r) => .42 - .34 * (r - root) / (tip - root);
            for (int arm = 0; arm < 4; arm++)
            {
                double a = Math.PI / 2 * arm, ux = -Math.Sin(a), uy = Math.Cos(a); double[] On(double r, double w, double fore = 0) { double t = Twist(Math.Max(root, r)), x = w * Math.Cos(t) + fore * Math.Sin(t), z = .022 - w * Math.Sin(t) + fore * Math.Cos(t); return C(ux * r + uy * x, uy * r - ux * x, z); }
                double[] Way(double r, double w) { var p = On(r, w); var q = On(r, w, 1); return Sculpt.Less(q, p); }
                m.Stick(new[] { On(0, 0), On(length * .5, 0), On(length, 0) }, new[] { hub * .46, hub * .38, hub * .24 }, WOOD, t => 1.15 - .15 * t, 6);
                for (int k = 0; k < bars; k++) { double r = root + (tip - root) * k / (bars - 1); Rod(m, On(r, -wide * .27, .006), On(r, wide * 1.03, .006), .0075, .0065, PALE, 4, .9 + .2 * Sculpt.Dice(k, arm)); }
                Rod(m, On(root - .01, wide, .004), On(tip + .01, wide, .004), .0085, .0085, PALE, 5); Rod(m, On(root, -wide * .25, .004), On(tip, -wide * .25, .004), .0075, .0075, PALE, 5);
                // the canvas, filled between the bars; the last field but one is dyed
                int rows = (bars - 1) * 2, across = 3; foreach (int s in new[] { 1, -1 }) foreach (var (first, last, dye) in new[] { (0, rows - 4, CANVAS), (rows - 4, rows - 2, DYED), (rows - 2, rows, CANVAS) })
                {
                    int from = m.Count; for (int u = first; u <= last; u++) for (int w = 0; w <= across; w++)
                    {
                        double r = root + (tip - root) * u / rows, x = wide * (.04 + .94 * w / across) * (w == across && (u & 1) == 1 ? .93 : 1), belly = -.018 * Math.Sin(Math.PI * w / across) * (.55 + .45 * (u & 1)); var at = On(r, x, belly - .006 + .001 * s); var g = Way(r, x);
                        double lean = (w - across / 2.0) * .22, fold = (u & 1) == 1 ? 1.03 : .90; var n = C((g[0] - uy * lean) * s, (g[1] + ux * lean) * s, g[2] * s); m.Corner(at, n, dye, (s > 0 ? 1 : .86) * fold);
                    }
                    for (int u = 0; u < last - first; u++) for (int w = 0; w < across; w++) { int p = from + u * (across + 1) + w, q = p + across + 1; m.Face(p, p + 1, q); m.Face(p + 1, q + 1, q); }
                }
            }
            Drum(m, C(0, 0, -.16), C(0, 0, 1), .16, hub * .5, hub * .5, DARK, 8); Drum(m, C(0, 0, -.02), C(0, 0, 1), .075, hub * 1.15, hub * 1.05, WOOD, 12); Ball(m, C(0, 0, .06), hub * .55, BRASS, 8, 4);
        }

        // what lies on a counter where one lump lay: red ones are apples, yellow ones a pumpkin, green ones a cabbage
        // step U1255: each kind has its own place on the counters, and there is room for the scales in the middle
        static void Stallgoods(Sculpt m, Sculpt.Part q)
        {
            double x = q.Mid(0), z = q.Mid(2), a = Marketstall.SLANT, u = x * Math.Cos(a) - z * Math.Sin(a), y = Marketstall.TOP - .001, s = q.Mid(0) * 31 + q.Mid(2) * 17; int kind = Marketstall.Kind(u); if (kind < 0) return; if (kind == Weighing.APPLE) { for (int k = 0; k < 5; k++) { double w = 2 * Math.PI * k / 4 + s; bool top = k == 4; Ornaments.Put(m, p => Herds.Stallgood(p, kind), C(x + (top ? 0 : Math.Cos(w) * .030), y + (top ? .034 : 0), z + (top ? 0 : Math.Sin(w) * .030)), 1, s + k * 1.7); } return; }
            if (kind == Weighing.CARROT) { for (int k = 0; k < 3; k++) Ornaments.Put(m, p => Herds.Stallgood(p, kind), C(x + .004 * k, y + (k == 2 ? .030 : 0), z + (k == 2 ? 0 : k * .054 - .027)), .95, a + .12 * (k - 1) + Math.PI * (k == 2 ? 0 : 0)); return; } Ornaments.Put(m, p => Herds.Stallgood(p, kind), C(x, y, z), 1.06, s);
        }
        internal static void Cabbage(Sculpt m, double x, double y, double z, double s, double big = 1)
        {
            Ball(m, C(x, y + .036 * big, z), .036 * big, HEART, 9, 5);
            for (int ring = 0; ring < 2; ring++) for (int k = 0; k < 5; k++) { double w = 2 * Math.PI * (k + .5 * ring) / 5 + s, up = ring == 0 ? .55 : 1.2; Crowns.Blade(m, C(x + Math.Cos(w) * .014 * big, y + .004, z + Math.Sin(w) * .014 * big), Sculpt.Unit(C(Math.Cos(w), up, Math.Sin(w))), C(Math.Cos(w) * .8, .6, Math.Sin(w) * .8), (ring == 0 ? .066 : .058) * big, CABBAGE, .95 + .25 * Sculpt.Dice(k, s + ring)); }
        }
        static void Apple(Sculpt m, double[] at, double r, double[] c, double s)
        {
            Ball(m, at, r, c, 7, 4); double w = s * 2.4; Rod(m, C(at[0], at[1] + r * .8, at[2]), C(at[0] + Math.Cos(w) * .005, at[1] + r * 1.55, at[2] + Math.Sin(w) * .005), .0022, .0018, DARK, 3);
        }
        internal static void Gourd(Sculpt m, double[] at, double r, double s)
        {
            const int N = 16, U = 5; int from = m.Count; for (int u = 0; u <= U; u++) for (int k = 0; k < N; k++) { double a = Math.PI * (.06 + .88 * u / U), w = 2 * Math.PI * k / N + s; bool rib = (k & 1) == 0; double wide = r * Math.Sin(a) * (rib ? 1 : .88), high = r * .74 * (1 + Math.Cos(a)) - (u == 0 ? r * .10 : 0); m.Corner(C(at[0] + Math.Cos(w) * wide, at[1] + high, at[2] + Math.Sin(w) * wide), C(Math.Cos(w) * Math.Sin(a), Math.Cos(a) * 1.2, Math.Sin(w) * Math.Sin(a)), PUMPKIN, rib ? 1.08 : .74); }
            for (int u = 0; u < U; u++) for (int k = 0; k < N; k++) { int a = from + u * N + k, b = from + u * N + (k + 1) % N; m.Face(a, b, a + N); m.Face(b, b + N, a + N); } for (int k = 1; k + 1 < N; k++) m.Face(from, from + k, from + k + 1);
            m.Stick(new[] { C(at[0], at[1] + r * 1.32, at[2]), C(at[0] + .003, at[1] + r * 1.6, at[2]), C(at[0] + .012, at[1] + r * 1.8, at[2]) }, new[] { r * .16, r * .11, r * .10 }, C(.20, .28, .06), t => 1, 5);
        }

        // cloth from its pole along x: two sides, folds that grow toward the loose end, which is cut like a swallow's tail
        static void Flag(Sculpt m, Banner f)
        {
            const int N = 9; int bands = f.Bands.Length; double[] At(double u, double v, double fore) { double cut = 1 - .26 * u * Math.Max(0, 1 - Math.Abs(v - .5) * 2.6) * Math.Max(0, u - .6) / .4; return C(f.X + f.Long * u * cut, f.Y + f.High * (.5 - v) * (1 - .10 * u) - .035 * u * u, f.Z + .030 * Math.Sin(u * 7.5 + v * 1.1) * Math.Sqrt(u) + fore); }
            for (int b = 0; b < bands; b++) foreach (int s in new[] { 1, -1 })
            {
                int from = m.Count; const int V = 2; for (int k = 0; k <= N; k++) for (int j = 0; j <= V; j++) { double u = (double)k / N, v = (b + (double)j / V) / bands, slope = .030 * 7.5 * Math.Cos(u * 7.5 + v * 1.1) * Math.Sqrt(u) / f.Long; m.Corner(At(u, v, .0015 * s), C(-slope * s, .15, s), f.Bands[b], (s > 0 ? 1 : .88) * (1 + .22 * Math.Sin(u * 7.5 + v * 1.1) * Math.Sqrt(u))); }
                for (int k = 0; k < N; k++) for (int j = 0; j < V; j++) { int a = from + k * (V + 1) + j; m.Face(a, a + 1, a + V + 1); m.Face(a + 1, a + V + 2, a + V + 1); }
            }
        }

        // the tent stands on six corners, one of them to the front: an opening on both sides of that edge, its flaps thrown back, and the pole in it
        static void Doorway(Sculpt m)
        {
            double[] apex = { -.3, .95, -.15 }, foot = { -.3, 0, .63 }; const double H = .50, W = .235; double[] Edge(double y) => C(-.3, y, foot[2] + (apex[2] - foot[2]) * y / .95);
            foreach (int s in new[] { -1, 1 })
            {
                double[] side = { s * .866, 0, -.5 }, face = Sculpt.Unit(C(s * .5 * .95, .676, .866 * .95)); double[] On(double y, double u, double fore) { var e = Edge(y); return C(e[0] + side[0] * u + face[0] * fore, e[1] + face[1] * fore, e[2] + side[2] * u + face[2] * fore); }
                int k = m.Count; double[] night = { .035, .022, .016 }; m.Corner(On(H, 0, .004), face, night); m.Corner(On(0, 0, .004), face, night, 1.6); m.Corner(On(0, W * 1.1, .004), face, night, 1.6); m.Face(k, k + 1, k + 2);
                // the flap: from the slanting side of the opening outward, rolled a little
                const int U = 5, V = 4; foreach (int o in new[] { 1, -1 })
                {
                    int from = m.Count; for (int u = 0; u <= U; u++) for (int v = 0; v <= V; v++) { double y = H * (1 - (double)u / U), at = W * 1.1 * (1 - y / H), w = (double)v / V, wide = .135 * Math.Pow((double)u / U, .8), roll = .012 + .040 * Math.Sin(Math.PI * Math.Min(1, w * 1.15)) * (.3 + .7 * u / U); var n = C(face[0] - side[0] * (w - .5) * -1.3, face[1], face[2] - side[2] * (w - .5) * -1.3); m.Corner(On(y, at + wide * w, roll + .001 * o), C(n[0] * o, n[1] * o, n[2] * o), CANVAS, (o > 0 ? .86 + .22 * Math.Sin(Math.PI * w) : .6)); }
                    for (int u = 0; u < U; u++) for (int v = 0; v < V; v++) { int a = from + u * (V + 1) + v; m.Face(a, a + 1, a + V + 1); m.Face(a + 1, a + V + 2, a + V + 1); }
                }
            }
            Rod(m, C(-.3, 0, .62), C(-.3, .52, .215), .013, .012, WOOD, 6); Rod(m, C(-.3, .90, -.15), C(-.3, 1.03, -.15), .014, .010, WOOD, 6);
        }

        // what is drawn on the sheet on the explorers' table: the sea, two islands, the way there and where it ends
        static void Chart(Sculpt m)
        {
            double[] On(double a, double b, double h) => C(.05 + a * .147 + b * .020, .3465 + h, .62 - a * .030 + b * .098); double[] up = { 0, 1, 0 };
            void Spot(double a, double b, double ra, double rb, double[] c, double h, double rough, int n = 11) { int mid = m.Corner(On(a, b, h), up, c); for (int k = 0; k < n; k++) { double w = 2 * Math.PI * k / n, r = 1 + rough * Math.Sin(w * 3 + a * 9) + rough * .6 * Math.Sin(w * 5 + b * 7); m.Corner(On(a + Math.Cos(w) * ra * r, b + Math.Sin(w) * rb * r, h), up, c); } for (int k = 0; k < n; k++) m.Face(mid, mid + 1 + k, mid + 1 + (k + 1) % n); }
            void Dash(double a, double b, double a2, double b2, double wide, double[] c) { double da = a2 - a, db = b2 - b, l = Math.Sqrt(da * da + db * db); da *= wide / l; db *= wide / l; int k = m.Count; m.Corner(On(a - db, b + da * 1.5, .003), up, c); m.Corner(On(a + db, b - da * 1.5, .003), up, c); m.Corner(On(a2 + db, b2 - da * 1.5, .003), up, c); m.Corner(On(a2 - db, b2 + da * 1.5, .003), up, c); m.Face(k, k + 1, k + 2); m.Face(k, k + 2, k + 3); }
            int sea = m.Count; double[] water = { .30, .58, .62 }; m.Corner(On(-.86, -.82, 0), up, water); m.Corner(On(.86, -.82, 0), up, water); m.Corner(On(.86, .82, 0), up, water); m.Corner(On(-.86, .82, 0), up, water); m.Face(sea, sea + 1, sea + 2); m.Face(sea, sea + 2, sea + 3);
            Spot(-.42, .22, .34, .42, C(.80, .62, .30), .001, .13); Spot(-.44, .20, .24, .29, C(.24, .46, .12), .002, .15); Spot(.52, -.34, .22, .30, C(.80, .62, .30), .001, .14); Spot(.53, -.36, .13, .17, C(.24, .46, .12), .002, .15);
            for (int k = 0; k < 5; k++) { double u = -.12 + k * .11, u2 = u + .06; Dash(u, .52 - .9 * (u + .12) - .25 * Math.Sin((u + .12) * 6), u2, .52 - .9 * (u2 + .12) - .25 * Math.Sin((u2 + .12) * 6), .018, PATCH); } Dash(.44, -.44, .60, -.24, .024, PATCH); Dash(.44, -.24, .60, -.44, .024, PATCH);
        }

        // a stone as it lies in a field, about so large
        internal static void Pebble(Sculpt m, double[] at, double r, double[] c, double s)
        {
            const int N = 9, U = 5; int from = m.Count, first = m.Tri.Count; double wide = 1 + .22 * (Sculpt.Dice(s, 1) - .5), deep = 1 + .22 * (Sculpt.Dice(s, 2) - .5), high = .86 + .2 * (Sculpt.Dice(s, 3) - .5);
            for (int u = 0; u <= U; u++) for (int k = 0; k < N; k++) { double a = Math.PI * (.07 + .86 * u / U), w = 2 * Math.PI * (k + .5 * (u & 1)) / N, e = u == 0 || u == U ? .96 : .86 + .26 * Sculpt.Dice(s + k * 3.7, u); double[] d = { Math.Sin(a) * Math.Cos(w), Math.Cos(a), Math.Sin(a) * Math.Sin(w) }; m.Corner(C(at[0] + d[0] * r * e * wide, at[1] + d[1] * r * e * high, at[2] + d[2] * r * e * deep), d, c, (.78 + .34 * (d[1] * .5 + .5)) * (.92 + .2 * Sculpt.Dice(s + k, u + 9))); }
            for (int u = 0; u < U; u++) for (int k = 0; k < N; k++) { int a = from + u * N + k, b = from + u * N + (k + 1) % N, t = u & 1; if (t == 0) { m.Face(a, b, a + N); m.Face(b, b + N, a + N); } else { m.Face(a, b, b + N); m.Face(a, b + N, a + N); } } for (int k = 1; k + 1 < N; k++) m.Face(from, from + k, from + k + 1); m.Light(from, first);
        }

        // a small window of the observatory's round wall: glass between boards, a cross of bars and a sill
        static void Pane(Sculpt m, Sculpt.Part q)
        {
            double r = Math.Sqrt(.5); int to = Math.Sign(q.Mid(0)); double[] o = { q.Mid(0), q.Mid(1), q.Mid(2) }, g = C(to * r, 0, r), t = C(r, 0, -to * r);
            void Board(double u0, double u1, double y0, double y1, double d, double[] c, double light) { var by = new[] { t, C(0, 1, 0), g }; var lo = C(u0, y0, -.05); var hi = C(u1, y1, d); for (int f = 0; f < 6; f++) { int a = f / 2, u = (a + 1) % 3, v = (a + 2) % 3, from = m.Count; if (f == 5) continue; for (int k = 0; k < 4; k++) { var p = new double[3]; p[a] = f % 2 == 0 ? hi[a] : lo[a]; p[u] = k == 0 || k == 3 ? lo[u] : hi[u]; p[v] = k < 2 ? lo[v] : hi[v]; var w = C(o[0], o[1], o[2]); for (int i = 0; i < 3; i++) for (int e = 0; e < 3; e++) w[i] += by[e][i] * p[e]; double s = f % 2 == 0 ? 1 : -1; m.Corner(w, C(by[a][0] * s, by[a][1] * s, by[a][2] * s), c, light); } m.Face(from, from + 1, from + 2); m.Face(from, from + 2, from + 3); } }
            Board(-.068, .068, -.095, .095, .026, PANE, 1); foreach (int s in new[] { -1, 1 }) Board(s * .076 - .014, s * .076 + .014, -.10, .10, .042, WOOD, 1); Board(-.100, .100, .095, .124, .048, WOOD, 1.1); Board(-.104, .104, -.122, -.094, .066, WOOD, 1.1); Board(-.007, .007, -.095, .095, .034, WOOD, 1); Board(-.068, .068, .012, .026, .034, WOOD, 1);
        }
        // the end of the dome: a ring where its plates meet, and a ball on it
        static void Knob(Sculpt m, double top) { Ornaments.Lathe(m, 0, 0, new[] { .255, top - .062, .262, top - .045, .240, top - .030, .150, top - .006, .070, top + .010, .038, top + .030, .030, top + .055, .058, top + .078, .068, top + .108, .052, top + .138, .012, top + .160, .006, top + .215 }, BRASS, 18, .3); }

        static void Ladder(Sculpt m)
        {
            // from the grass beside the door up to the platform's rail
            double[] low = { .30, 0, .93 }, high = { .30, 1.86, .60 }; double[] On(double u, double x) => C(low[0] + x, low[1] + (high[1] - low[1]) * u, low[2] + (high[2] - low[2]) * u);
            foreach (double x in new[] { -.125, .125 }) Rod(m, On(0, x), On(1, x), .021, .018, WOOD, 7); for (int k = 0; k < 13; k++) { double u = (k + .8) / 13.6; Rod(m, On(u, -.135), On(u, .135), .0135, .0135, PALE, 6, .9 + .2 * Sculpt.Dice(k, 3)); }
        }

        static void Saw(Sculpt m, Sculpt.Part q)
        {
            const int N = 24; double x = q.Mid(0), y = q.Mid(1), z = q.Mid(2) + .012, r = .30, half = .009;
            for (int e = -1; e <= 1; e += 2)
            {
                var g = C(0, 0, e); int mid = m.Corner(C(x, y, z + e * half), g, STEEL, 1.05), from = m.Count; for (int k = 0; k < N; k++) { double w = 2 * Math.PI * k / N; m.Corner(C(x + Math.Cos(w) * r * .86, y + Math.Sin(w) * r * .86, z + e * half), g, STEEL, .86 + .2 * (k & 1)); } for (int k = 0; k < N; k++) m.Face(mid, from + k, from + (k + 1) % N);
                for (int k = 0; k < N; k++) { double w = 2 * Math.PI * (k + 1.12) / N; int tip = m.Corner(C(x + Math.Cos(w) * r, y + Math.Sin(w) * r, z + e * half * .4), g, STEEL, 1.2); m.Face(from + k, from + (k + 1) % N, tip); }
            }
            Drum(m, C(x, y, z - .03), C(0, 0, 1), .062, .075, .072, C(.34, .08, .05), 14); Drum(m, C(x, y, z), C(0, 0, 1), .055, .024, .022, DARK, 8);
        }

        internal static void Scarecrow(Sculpt m, double x, double z)
        {
            // the crossbar lies along x at .6; the shirt hangs on it
            double[] X = { .075, .105, .10, .135 }, Y = { .665, .60, .47, .33 }, Z = { .045, .062, .060, .080 }; const int N = 12; int from = m.Count;
            for (int u = 0; u < 4; u++) for (int k = 0; k < N; k++) { double w = 2 * Math.PI * k / N, fold = u == 3 ? 1 + .10 * Math.Cos(w * 4) : 1; m.Corner(C(x + Math.Cos(w) * X[u] * fold, Y[u] + (u == 3 ? .014 * Math.Sin(w * 3) : 0), z + Math.Sin(w) * Z[u] * fold), C(Math.Cos(w) * Z[u], .02, Math.Sin(w) * X[u]), SHIRT, u == 3 ? .8 : .95 + .1 * (u & 1)); }
            for (int u = 0; u < 3; u++) for (int k = 0; k < N; k++) { int a = from + u * N + k, b = from + u * N + (k + 1) % N; m.Face(a, b, a + N); m.Face(b, b + N, a + N); }
            foreach (int s in new[] { -1, 1 })
            {
                m.Stick(new[] { C(x + s * .07, .625, z), C(x + s * .15, .605, z), C(x + s * .225, .585, z) }, new[] { .050, .046, .050 }, SHIRT, t => 1 - .12 * t, 9);
                for (int k = 0; k < 9; k++) { double w = 2 * Math.PI * k / 9; Straw(m, C(x + s * .222, .585 + Math.Sin(w) * .02, z + Math.Cos(w) * .02), C(s * 1.0, Math.Sin(w) * .55 - .25, Math.Cos(w) * .55), .075 + .03 * Sculpt.Dice(k, s + 4)); }
            }
            for (int k = 0; k < 12; k++) { double w = 2 * Math.PI * k / 12; Straw(m, C(x + Math.Cos(w) * .05, .70, z + Math.Sin(w) * .035), C(Math.Cos(w), -.25 + .4 * Sculpt.Dice(k, 2), Math.Sin(w)), .06 + .03 * Sculpt.Dice(k, 9)); Straw(m, C(x + Math.Cos(w) * .10, .35, z + Math.Sin(w) * .055), C(Math.Cos(w) * .5, -1, Math.Sin(w) * .5), .055 + .03 * Sculpt.Dice(k, 5)); }
            Drum(m, C(x + .05, .47, z + .055), C(.18, 0, 1), .012, .030, .030, PATCH, 4);
            // the head of sackcloth, its eyes, nose and mouth, and the hat
            Ball(m, C(x, .80, z), .088, SACK); foreach (int s in new[] { -1, 1 }) Ball(m, C(x + s * .034, .815, z + .077), .0125, DARK, 6, 4); Drum(m, C(x, .797, z + .078), C(0, .1, 1), .055, .014, .002, C(.95, .42, .06), 7); for (int k = -2; k <= 2; k++) Ball(m, C(x + k * .014, .765 + .0022 * k * k, z + .078), .0055, DARK, 5, 3);
            double[] R = { .165, .160, .088, .080, .062, .012 }, H = { .845, .857, .872, .935, .972, .985 }; int top = m.Count; const int B = 14; for (int u = 0; u < R.Length; u++) for (int k = 0; k < B; k++) { double w = 2 * Math.PI * k / B, r = R[u] * (u < 2 ? 1 + .06 * Math.Sin(w * 3 + 1) : 1); m.Corner(C(x + .008 * u + Math.Cos(w) * r, H[u] + (u < 2 ? .012 * Math.Sin(w * 2) : 0), z + Math.Sin(w) * r), C(Math.Cos(w), u == 0 ? -.4 : u < 2 || u > 3 ? 1.4 : .35, Math.Sin(w)), u == 2 || u == 3 ? STRAW : STRAW, u == 0 ? .6 : .92 + .12 * (k & 1)); }
            for (int u = 0; u + 1 < R.Length; u++) for (int k = 0; k < B; k++) { int a = top + u * B + k, b = top + u * B + (k + 1) % B; m.Face(a, b, a + B); m.Face(b, b + B, a + B); } int low = m.Count; m.Corner(C(x, .85, z), C(0, -1, 0), STRAW, .5); for (int k = 0; k < B; k++) { double w = 2 * Math.PI * k / B; m.Corner(C(x + Math.Cos(w) * .16, .846, z + Math.Sin(w) * .16), C(0, -1, 0), STRAW, .55); } for (int k = 0; k < B; k++) m.Face(low, low + 1 + k, low + 1 + (k + 1) % B);
            Drum(m, C(x + .016, .876, z), C(.02, 1, 0), .024, .0895, .0875, PATCH, 14);
        }
        static void Straw(Sculpt m, double[] foot, double[] d, double l) => Crowns.Blade(m, foot, Sculpt.Unit(d), C(d[0] * .2, .9, d[2] * .2 + .3), l, STRAW, .85 + .35 * Sculpt.Dice(foot[0] * 91, foot[2] * 57 + d[1]));

        internal static void Ball(Sculpt m, double[] at, double r, double[] c, int around = 12, int up = 7)
        {
            int from = m.Count; for (int u = 0; u <= up; u++) for (int k = 0; k < around; k++) { double a = Math.PI * (.04 + .92 * u / up), w = 2 * Math.PI * (k + .5 * (u & 1)) / around; var d = C(Math.Sin(a) * Math.Cos(w), Math.Cos(a), Math.Sin(a) * Math.Sin(w)); m.Corner(C(at[0] + d[0] * r, at[1] + d[1] * r, at[2] + d[2] * r), d, c, .95 + .08 * d[1]); }
            for (int u = 0; u < up; u++) for (int k = 0; k < around; k++) { int a = from + u * around + k, b = from + u * around + (k + 1) % around; m.Face(a, b, a + around); m.Face(b, b + around, a + around); } for (int k = 1; k + 1 < around; k++) { m.Face(from, from + k, from + k + 1); int e = from + up * around; m.Face(e, e + k, e + k + 1); }
        }

        static void Ring(Sculpt m, double y, double r, double thick, double[] c, int parts)
        {
            const int S = 5; int from = m.Count; for (int k = 0; k < parts; k++) for (int s = 0; s < S; s++) { double w = 2 * Math.PI * k / parts, q = 2 * Math.PI * s / S + .3; var g = C(Math.Cos(w) * Math.Cos(q), Math.Sin(q), Math.Sin(w) * Math.Cos(q)); m.Corner(C(Math.Cos(w) * r + g[0] * thick, y + g[1] * thick, Math.Sin(w) * r + g[2] * thick), g, c, .95 + .1 * g[1]); }
            for (int k = 0; k < parts; k++) for (int s = 0; s < S; s++) { int a = from + k * S + s, b = from + k * S + (s + 1) % S, a2 = from + (k + 1) % parts * S + s, b2 = from + (k + 1) % parts * S + (s + 1) % S; m.Face(a, b, a2); m.Face(b, b2, a2); }
        }

        // step U998: openings without glass behind which somebody has a light in the evening: the slits of the fort's keep and the little window of the windmill, as Joinery.Glow gives them
        public static List<double[]> Slits(string type) => type == "fort" ? new List<double[]> { C(-.250, 1.350, .332, 0, .140, .240), C(-.250, 1.800, .332, 0, .140, .240), C(.377, 1.500, -.300, Math.PI / 2, .140, .240), C(-.877, 1.500, -.300, -Math.PI / 2, .140, .240), C(-1.680, .950, 2.090, 0, .070, .160), C(1.680, .950, 2.090, 0, .070, .160), C(-1.680, .950, -2.090, Math.PI, .070, .160), C(1.680, .950, -2.090, Math.PI, .070, .160) } : type == "windmill" ? new List<double[]> { C(-.300, 1.300, .225, 0, .160, .202) } : type == "obs" ? new List<double[]> { C(-.4715, .680, .4515, -Math.PI / 4, .136, .190), C(.4715, .680, .4515, Math.PI / 4, .136, .190) } : new List<double[]>();
        // the eight lit panes of the lighthouse's lamp room, as Joinery.Glow gives them
        public static List<double[]> LampPanes() { var r = new List<double[]>(); for (int k = 0; k < 8; k++) { double w = 2 * Math.PI * k / 8; r.Add(C(Math.Sin(w) * .211, 1.925, Math.Cos(w) * .211, w, .162, .28)); } return r; }

        static void Lamp(Sculpt m)
        {
            for (int k = 0; k < 8; k++) { double w = 2 * Math.PI * (k + .5) / 8; Rod(m, C(Math.Cos(w) * .222, 1.765, Math.Sin(w) * .222), C(Math.Cos(w) * .222, 2.085, Math.Sin(w) * .222), .012, .012, CREAM, 5); } Ring(m, 1.785, .224, .014, CREAM, 16); Ring(m, 1.93, .223, .008, CREAM, 16);
            for (int k = 0; k < 14; k++) { double w = 2 * Math.PI * k / 14; Rod(m, C(Math.Cos(w) * .418, 1.765, Math.Sin(w) * .418), C(Math.Cos(w) * .418, 1.915, Math.Sin(w) * .418), .009, .009, CREAM, 5); } Ring(m, 1.915, .418, .012, CREAM, 28); Ring(m, 1.845, .418, .006, CREAM, 28);
            Ball(m, C(0, 2.40, 0), .034, SHINE, 10, 6); Rod(m, C(0, 2.42, 0), C(0, 2.55, 0), .007, .003, DARK, 5);
        }

        // bricks round the oven's mouth, whose floor is at y
        static void Arch(Sculpt m, double x, double y, double z)
        {
            const int N = 9; for (int k = 0; k < N; k++) { double w = Math.PI * (k + .5) / N, r = .130, wide = .040; double[] d = { Math.Cos(w), Math.Sin(w), 0 }, t = { -d[1], d[0], 0 }; Brick(m, C(x + d[0] * r, y + d[1] * r, z), d, t, .026, wide * .47, .034, .85 + .35 * Sculpt.Dice(k, 7)); }
            foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 2; k++) Brick(m, C(x + s * .130, y - .022 - .044 * k, z), C(s, 0, 0), C(0, 1, 0), .026, .019, .034, .85 + .35 * Sculpt.Dice(k, s + 9));
        }
        static void Brick(Sculpt m, double[] at, double[] d, double[] t, double hd, double ht, double hz, double light)
        {
            double[] On(double a, double b, double c) => C(at[0] + d[0] * hd * a + t[0] * ht * b, at[1] + d[1] * hd * a + t[1] * ht * b, at[2] + hz * c); void Side(double[] g, double l, params double[][] q) { int k = m.Count; foreach (var v in q) m.Corner(v, g, BRICK, light * l); m.Face(k, k + 1, k + 2); m.Face(k, k + 2, k + 3); }
            Side(C(0, 0, 1), 1, On(-1, -1, 1), On(1, -1, 1), On(1, 1, 1), On(-1, 1, 1)); foreach (int s in new[] { -1, 1 }) { Side(C(d[0] * s, d[1] * s, 0), .95, On(s, -1, -1), On(s, 1, -1), On(s, 1, 1), On(s, -1, 1)); Side(C(t[0] * s, t[1] * s, 0), .8, On(-1, s, -1), On(1, s, -1), On(1, s, 1), On(-1, s, 1)); }
        }

        static void Cap(Sculpt m, Sculpt.Part q)
        {
            double x = q.Mid(0), z = q.Mid(2), y = q.Hi[1]; void Slab(double h, double y0, double y1, double[] c, double l) { double[] X = { 1, 0 }; int k; void Side(double[] g, double e, params double[][] v) { k = m.Count; foreach (var n in v) m.Corner(n, g, c, l * e); m.Face(k, k + 1, k + 2); m.Face(k, k + 2, k + 3); } Side(C(0, 1, 0), 1.1, C(x - h, y1, z - h), C(x + h, y1, z - h), C(x + h, y1, z + h), C(x - h, y1, z + h)); foreach (int s in new[] { -1, 1 }) { Side(C(s, 0, 0), .9, C(x + s * h, y0, z - h), C(x + s * h, y1, z - h), C(x + s * h, y1, z + h), C(x + s * h, y0, z + h)); Side(C(0, 0, s), 1, C(x - h, y0, z + s * h), C(x + h, y0, z + s * h), C(x + h, y1, z + s * h), C(x - h, y1, z + s * h)); } }
            Slab(.112, y - .075, y - .035, BRICK, 1); Slab(.122, y - .02, y + .022, BRICK, 1.15); Drum(m, C(x, y + .02, z), C(0, 1, 0), .07, .062, .052, C(.52, .20, .10), 12, DARK);
        }
    }
}
