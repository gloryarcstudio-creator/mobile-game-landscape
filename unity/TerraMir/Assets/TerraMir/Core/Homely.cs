// Step U1188 (Core/HouseLife): what is heard in a house one looks into: the fire in the stove, the samovar, a spoon against a cup, the ladle in the pot, and the cat that purrs. Tones and rustles as in Core/Bustle.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Homely : IVoiced, IRustling
    {
        public Action<double, double, double, string, double, double> Tone { get; set; } public Action<double, double, double, double, double> Rustle { get; set; }
        public Action<string, double, double> Say = (voice, high, loud) => { };
        readonly Random dice; double crackle, steam, spoon = 2, ladle = .5, purr, chalk, tick = .5, tune = 1.5, clink = 1, needle = .3; int played, leaves; public int Stitches { get; private set; } public int Turned1 { get; private set; } public int Ticks { get; private set; } public int Tunes { get; private set; } public int Crackles { get; private set; } public int Spoons { get; private set; } public int Purrs { get; private set; }
        // step U1245: the traveller at the inn has the player's own tunes among his: every other time one of them. null: none
        public Func<Owntune> Own; public Action<Played> Ring; Owntune own; double ownT; int ownAt; public bool Playsown => own != null;
        public Homely(int seed = 1188) { dice = new Random(seed); }
        // step U1194: the people's hall: the rings of the curtain on their rod, and the clapping: each pair of hands for itself, in the dance all on the beat
        double clap; bool drawn; public int Claps { get; private set; }
        void Hall(double dt, HouseLife home)
        {
            var s = home.Show; double R() => dice.NextDouble(); void Clap(double loud) { Claps++; double f = 1050 + R() * 700; this.Hiss(f, f * .8, .022, loud * (.7 + .6 * R()), .9); }
            bool moves = s.Is == HouseLife.Scene.Opening || s.Is == HouseLife.Scene.Closing; if (moves && !drawn) { this.Hiss(900, 1500, 1.3, .0070, .7); for (int k = 0; k < 9; k++) this.Beep(2400 + R() * 700, .03, .0022, "sine", 0, k * .13 + R() * .05); } drawn = moves;
            int hands = 0; foreach (var o in home.List) if (home.Clapping(o)) hands++; if (hands == 0) { clap = .05; return; } if ((clap -= dt) > 0) return; bool time = s.Is == HouseLife.Scene.Playing && s.Cheer <= 0; if (time) { double beat = 60 / Songbook.CONCERT[Rooms.FENCE].Tempo; clap += beat; if (clap < 0) clap = beat; for (int k = 0; k < Math.Min(5, hands); k++) Clap(.016); } else { clap = .30 / (hands + 1.5) * (.6 + .8 * R()); Clap(.017 * (s.Is == HouseLife.Scene.Bowing ? 1 - .75 * Math.Max(0, (s.T - 3) / 1.6) : 1)); }
        }

        // step U1195: the lighthouse: its clockwork ticks, while somebody winds it up the pawl falls from tooth to tooth, and outside is the sea
        double pawl, sea; public int Clicks { get; private set; }
        void Beacon(double dt, HouseLife home)
        {
            if ((tick -= dt) <= 0) { tick += .5; Ticks++; this.Beep(Ticks % 2 == 0 ? 1320 : 1130, .020, .0032, "triangle", 760); } if ((sea -= dt) <= 0) { sea = 4.2 + dice.NextDouble() * 1.6; this.Hiss(520, 300, 2.6, .0060, .8); }
            if (home.Works.Winds) { if ((pawl -= dt) <= 0) { pawl = .12; Clicks++; this.Beep(1900 + dice.NextDouble() * 300, .014, .0050, "square", 900); if (Clicks % 5 == 0) this.Hiss(420, 360, .16, .0060, 2.5); } } else pawl = 0;
        }

        // step U1217: the observatory: the clock of the stars, the spring of the planets that is wound up and runs down, a pen, the globe on its axle
        double ratchet, runs, pen, hum; public int Ratchets { get; private set; } public int Pens { get; private set; } public int Hums1 { get; private set; }
        void Heavens(double dt, HouseLife home)
        {
            double R() => dice.NextDouble(); var s = home.Sky; if ((tick -= dt) <= 0) { tick += 1; Ticks++; this.Beep(Ticks % 2 == 0 ? 1480 : 1240, .022, .0038, "triangle", 820); }
            if (s.Winds) { if ((ratchet -= dt) <= 0) { ratchet = .16; Ratchets++; this.Beep(2100 + R() * 260, .014, .0046, "square", 1000); } } else ratchet = 0; if (s.Speed > .2 && (runs -= dt) <= 0) { runs = .34 / s.Speed; double f = Ratchets % 2 == 0 ? 1046.5 : 1174.7; this.Beep(f * (1 + .5 * (int)(R() * 3)), .10, .0011, "sine", 0); }
            if (home.List.Exists(o => o.Place == "note" || o.Place == "chart") && (pen -= dt) <= 0) { double r = R(); pen = r < .2 ? .9 + r * 5 : .14 + r * .26; Pens++; this.Hiss(4600 + R() * 1200, 3500, .06 + .08 * R(), .0032, 2.4); } if (home.List.Exists(o => o.Place == "globe") && (hum -= dt) <= 0) { hum = 1.7; Hums1++; this.Hiss(640, 720, 1.2, .0030, 3); }
        }

        // step U1216: the great windmill: the stones that rumble under all of it, the wooden cogs, the rope over its pulley, grain that runs into the hopper, the pick on the stone, the sieve
        double rumble, cog, rope, pour, sway; bool struck; public int Rumbles { get; private set; } public int Cogs { get; private set; } public int Creaks { get; private set; } public int Pours { get; private set; } public int Picks { get; private set; } public int Sieves { get; private set; }
        void Stones(double dt, HouseLife home)
        {
            double R() => dice.NextDouble(); var m = home.Mill; if (m.Grinds) { if ((rumble -= dt) <= 0) { rumble = 1.05; Rumbles++; this.Hiss(150 + R() * 20, 128, 1.5, .0150, .9); this.Hiss(900 + R() * 160, 760, 1.3, .0034, .8); } }
            if ((cog -= dt) <= 0) { cog = .36 + R() * .03; Cogs++; this.Beep(Cogs % 2 == 0 ? 262 : 232, .035, .0052, "triangle", 170); if (Cogs % 16 == 0) this.Hiss(470, 400, .34, .0052, 4); }
            if (m.Height > 0 && m.Height < 1) { if ((rope -= dt) <= 0) { rope = .62; Creaks++; this.Hiss(660 + R() * 90, 540, .22, .0060, 5); this.Beep(Creaks % 2 == 0 ? 610 : 560, .05, .0024, "triangle", 500); } } else rope = .1;
            if (m.Pours) { if ((pour -= dt) <= 0) { pour = .30; Pours++; this.Hiss(3000 + R() * 500, 2300, .36, .0080, .8); } } else pour = 0;
            if (home.List.Exists(o => o.Place == "dress")) { double lift = HouseLife.Picking(home.Clock); if (lift > .5) struck = false; else if (lift < .08 && !struck) { struck = true; Picks++; this.Beep(2050 + R() * 200, .030, .0080, "triangle", 1500); this.Hiss(4200, 2600, .05, .0060, 1.2); } }
            if (home.List.Exists(o => o.Place == "sift") && (sway -= dt) <= 0) { sway = .374; Sieves++; this.Hiss(3600 + R() * 300, 3000, .20, .0042, 1.1); }
        }

        // step U1196: the bakery: dough that is thrown on the table, the peel on the stones, a loaf that is laid on a board
        int beats; double slid; HouseLife.Batch step; readonly Dictionary<HouseLife.Bread, HouseLife.Lies> lay = new Dictionary<HouseLife.Bread, HouseLife.Lies>(); public int Thumps { get; private set; } public int Slides { get; private set; } public int Knocks { get; private set; }
        void Ovens(HouseLife home)
        {
            var c = home.Bakes; double R() => dice.NextDouble(); int beat = (int)(c.Kneaded * 5.2 / (2 * Math.PI)); if (beat != beats) { beats = beat; Thumps++; this.Beep(118 + R() * 16, .07, .013, "sine", 82); this.Hiss(420 + R() * 120, 300, .10, .0075, 1.2); }
            if (c.Slide > .02 && slid <= .02 || c.Slide < .98 && slid >= .98) { Slides++; this.Hiss(1250, 760, .42, .0070, 1.6); } slid = c.Slide;
            foreach (var b in c.Loaves) { if (!lay.TryGetValue(b, out var was)) { lay[b] = b.At; continue; } if (was == b.At) continue; lay[b] = b.At; Knocks++; this.Beep(b.At == HouseLife.Lies.Oven ? 150 : 205 + R() * 30, .05, .0075, "triangle", 130); } if (lay.Count > c.Loaves.Count + 24) lay.Clear();
        }

        // step U1198: the joiner's house: the plane that hisses along the board, the saw to and fro, the mallet, the lathe that hums while the gouge cuts, the brush
        int strokes1, saws1, taps1; double lathe1, brush1; public int Planes { get; private set; } public int Saws { get; private set; } public int Mallets { get; private set; } public int Hums { get; private set; } public int Brushes { get; private set; }
        void Joiners(HouseLife home)
        {
            var c = home.Make; double R() => dice.NextDouble(); if (c.Strokes != strokes1) { strokes1 = c.Strokes; Planes++; this.Hiss(2100 + R() * 300, 3300, .62, .0110, .9); } if (c.Saws != saws1) { saws1 = c.Saws; Saws++; this.Hiss(Saws % 2 == 0 ? 1500 : 1150, Saws % 2 == 0 ? 2100 : 800, .26, .0120, 2.2); }
            if (c.Taps != taps1) { taps1 = c.Taps; Mallets++; this.Beep(300 + R() * 26, .06, .0140, "triangle", 190); this.Hiss(1300, 600, .03, .0090, 1.0); } double turn = Math.Floor(c.Tread / Math.PI); if (turn != lathe1) { lathe1 = turn; if (c.Spins) { Hums++; this.Beep(118 + R() * 5, .34, .0050, "sine", 112); this.Hiss(c.Sands ? 3600 : 2500, c.Sands ? 3300 : 2900, .30, .0045, 1.4); } }
            double dab = Math.Floor(c.Coat * 2); if (dab != brush1) { brush1 = dab; if (c.Paints) { Brushes++; this.Hiss(3900, 3000, .20, .0045, .8); } }
        }
        // step U1226: the smithy: the hammer that rings on the anvil and springs back once, the breath of the bellows, the file, the hiss of hot iron in the water
        // step U1246: the sawmill: the saw on its way down and up, the ratchet, a log that has rolled home, boards, the file
        int saws2, clicks2, rolls2, clacks2, files2; public int Cuts1 { get; private set; } public int Thuds { get; private set; } public int Boards1 { get; private set; }
        void Sawing(HouseLife home)
        {
            var c = home.Gang; double R() => dice.NextDouble(); if (c.Strokes != saws2) { saws2 = c.Strokes; bool down = saws2 % 2 == 0; if (c.Cuts) { Cuts1++; if (down) this.Hiss(1250 + R() * 120, 2300, .24, .0150, .9); else this.Hiss(2500 + R() * 200, 1500, .22, .0085, 1.1); } else if (down) this.Hiss(700, 980, .22, .0030, .8); if (saws2 % 6 == 0) this.Beep(196 + R() * 5, .10, .0018, "triangle", 178, .05); }
            if (c.Clicks != clicks2) { clicks2 = c.Clicks; for (int k = 0; k < 3; k++) this.Beep(1180 + 60 * k, .022, .0042, "triangle", 760, .07 * k); } if (c.Rolled != rolls2) { rolls2 = c.Rolled; Thuds++; this.Beep(92, .20, .0190, "sine", 62); this.Beep(176, .09, .0080, "triangle", 120); this.Hiss(420, 210, .12, .0090, .8); }
            if (c.Clacks != clacks2) { clacks2 = c.Clacks; Boards1++; double f = 420 + R() * 90; this.Beep(f, .09, .0110, "triangle", f * .82); this.Beep(f * 1.62, .06, .0046, "triangle", f * 1.4, .045); this.Hiss(900, 500, .05, .0060, 1.1); } if (c.Strokes1 != files2) { files2 = c.Strokes1; this.Hiss(3300 + R() * 300, 4300, .30, .0055, 1.8); }
        }
        // step U1248: the port bank: a coin that is laid on others, a stroke of the press, the quill, a bag, a box that is pulled out, the pig, wooden coins, the leaves of the safe, a mark that is laid into the tray
        int clinks5, strokes5, scratches5, bagged5, slides5, jingles5, clacks5, falls5, laid5, doors5; public int Clinks5 => clinks5; public int Strokes5 => strokes5; public int Jingles5 => jingles5;
        void Banking(HouseLife home)
        {
            var c = home.Bank; double R() => dice.NextDouble(); void Coin(double delay, double loud) { double f = 2350 + R() * 700; this.Beep(f, .05, .0052 * loud, "triangle", f * 1.01, delay); this.Beep(f * 1.52, .11, .0030 * loud, "sine", f * 1.52, delay); }
            if (c.Clinks != clinks5) { clinks5 = c.Clinks; Coin(0, 1); } if (c.Strokes != strokes5) { strokes5 = c.Strokes; this.Beep(92, .20, .0210, "sine", 58); this.Hiss(1900, 700, .06, .0110, 1.1); this.Beep(1180, .26, .0050, "triangle", 1172, .012); this.Beep(1770, .18, .0026, "sine", 1766, .012); }
            if (c.Scratches != scratches5) { scratches5 = c.Scratches; if (scratches5 % 2 == 0) this.Hiss(4300 + R() * 500, 3500, .10, .0032, 1.6); else this.Hiss(3700, 4700 + R() * 300, .12, .0028, 1.6); } if (c.Bagged != bagged5) { bagged5 = c.Bagged; this.Beep(130, .09, .0110, "sine", 86); for (int k = 0; k < 3; k++) Coin(.012 + .030 * k, .55); }
            if (c.Slides != slides5) { slides5 = c.Slides; this.Hiss(520, 880, .26, .0062, .9); this.Beep(240, .05, .0060, "triangle", 190, .27); } if (c.Jingles != jingles5) { jingles5 = c.Jingles; for (int k = 0; k < 4; k++) Coin(.05 * k + .02 * R(), .9 - .17 * k); this.Beep(560 + R() * 40, .07, .0040, "sine", 520); }
            if (c.Clacks != clacks5) { clacks5 = c.Clacks; double f = 620 + 40 * (clacks5 % 8); this.Beep(f, .05, .0085, "triangle", f * .86); } if (c.Falls != falls5) { falls5 = c.Falls; for (int k = 0; k < 6; k++) { double f = 520 + R() * 320; this.Beep(f, .05, .0075, "triangle", f * .84, .07 * k + .03 * R()); } }
            if (c.Laid1 != laid5) { laid5 = c.Laid1; this.Beep(1046, .30, .0060, "sine", 1046); this.Beep(1568, .42, .0050, "sine", 1568, .10); } if (c.Doors != doors5) { doors5 = c.Doors; this.Beep(150, .10, .0100, "triangle", 104); this.Hiss(300, 210, .40, .0042, .8); this.Beep(820, .05, .0040, "triangle", 610, .05); }
        }

        // step U1247: the store: what is put down sounds as what it is, the quill, the mouse, an apple in its basket
        int puts3, scratches3, squeaks3, drops3; public int Puts1 { get; private set; } public int Squeaks1 { get; private set; } public int Scratches1 { get; private set; }
        void Storing(HouseLife home)
        {
            var c = home.Depot; double R() => dice.NextDouble(); if (c.Puts != puts3)
            {
                puts3 = c.Puts; Puts1++; switch (c.Putkind)
                {
                    case Rooms.WOOD: this.Beep(104, .18, .0170, "sine", 70); this.Beep(196 + R() * 12, .08, .0080, "triangle", 130); this.Hiss(430, 220, .10, .0070, .8); break;
                    case Rooms.STONE: this.Beep(88, .14, .0190, "sine", 58); this.Hiss(1500, 620, .07, .0110, 1.0); this.Beep(640 + R() * 60, .03, .0050, "triangle", 420); break;
                    case Rooms.CLOTH: this.Hiss(620, 300, .16, .0100, .7); break;
                    case Rooms.PLANKS: { double f = 430 + R() * 80; this.Beep(f, .09, .0110, "triangle", f * .82); this.Beep(f * 1.6, .06, .0045, "triangle", f * 1.4, .045); break; }
                    default: this.Beep(170 + R() * 14, .10, .0120, "triangle", 112); this.Beep(310, .05, .0050, "triangle", 230, .05); this.Hiss(700, 380, .06, .0060, .9); break;
                }
            }
            if (c.Scratches != scratches3) { scratches3 = c.Scratches; Scratches1++; if (scratches3 % 2 == 0) this.Hiss(4300 + R() * 500, 3500, .10, .0034, 1.6); else this.Hiss(3700, 4700 + R() * 300, .12, .0030, 1.6); } if (c.Squeaks != squeaks3) { squeaks3 = c.Squeaks; Squeaks1++; this.Beep(2900 + R() * 300, .07, .0050, "sine", 3700); this.Beep(3100 + R() * 300, .06, .0040, "sine", 3800, .11); }
            if (c.Drops != drops3) { drops3 = c.Drops; this.Beep(230 + R() * 30, .05, .0050, "sine", 170); this.Hiss(900, 500, .03, .0030, .9); }
        }
        int blows1, puffs1, dips1, files1; public int Rings { get; private set; } public int Breaths { get; private set; } public int Hisses { get; private set; } public int Rasps { get; private set; }
        void Smithing(HouseLife home)
        {
            var c = home.Iron; double R() => dice.NextDouble(); if (c.Blows != blows1) { blows1 = c.Blows; Rings++; double f = 1480 * (1 + .012 * R()) * (1 - .06 * c.Hot); this.Beep(f, .34, .0125, "sine", f * .998); this.Beep(f * 2.76, .20, .0060, "sine", f * 2.75); this.Beep(f * 5.40, .09, .0026, "sine", f * 5.38); this.Hiss(2600, 900, .035, .0150, .9); this.Beep(f * 1.01, .16, .0035, "sine", f, .21); this.Beep(f * 2.78, .09, .0018, "sine", f * 2.76, .21); }
            if (c.Puffs != puffs1) { puffs1 = c.Puffs; Breaths++; this.Hiss(420 + R() * 60, 760, .62, .0110, .8); this.Beep(430, .05, .0024, "triangle", 380, .50); } if (c.Dips != dips1) { dips1 = c.Dips; Hisses++; this.Hiss(5200, 2100, 1.5, .0170, .7); this.Hiss(900, 420, .8, .0070, 1.2); } if (c.Strokes != files1) { files1 = c.Strokes; Rasps++; this.Hiss(3100 + R() * 300, 4200, .30, .0065, 1.8); }
        }
        // step U1220: the stable: horses that chew their hay, step from hoof to hoof and snort; the brush on the grey's back, the fork in the hay, the apple between big teeth
        double chew, hoof = 4, snort = 7, comb, rakes; int tips1, bites1; bool dug; int crunched, glad; public int Chews { get; private set; } public int Hooves { get; private set; } public int Snorts { get; private set; } public int Combs { get; private set; } public int Forkfuls { get; private set; } public int Crunches { get; private set; }
        void Stables(double dt, HouseLife home)
        {
            var c = home.Barn; double R() => dice.NextDouble(); if ((chew -= dt) <= 0) { chew = .44 + R() * .06; if (Array.Exists(c.Horses, h => h.Eats)) { Chews++; this.Hiss(640 + R() * 220, 430, .13, .0052, 1.6); if (Chews % 3 == 0) this.Hiss(2600 + R() * 500, 1900, .07, .0030, 1.1); } }
            if ((hoof -= dt) <= 0) { hoof = 5 + R() * 7; Hooves++; this.Beep(148 + R() * 20, .06, .0110, "triangle", 96); this.Hiss(520, 300, .06, .0060, 1.3); } if ((snort -= dt) <= 0) { snort = 11 + R() * 9; Snorts++; this.Hiss(900 + R() * 120, 380, .22, .0150, 1.0); this.Beep(136, .12, .0040, "sawtooth", 92); }
            double stroke = Math.Floor(c.Strokes * 3.1 / Math.PI); if (stroke != comb) { comb = stroke; if (c.Brushes) { Combs++; this.Hiss(Combs % 2 == 0 ? 2500 : 2050, Combs % 2 == 0 ? 1700 : 2400, .30, .0070, .9); } } bool digs = c.Now == HouseLife.Hay.Fork && c.T > .3; if (digs && !dug || c.Tips != tips1) { tips1 = c.Tips; Forkfuls++; this.Hiss(2900 + R() * 300, 1300, .42, .0100, .8); } dug = digs;
            if (home.Glad != glad) { glad = home.Glad; Say("Neigh", 1, 1); } if (c.Bites != bites1 || home.Crunched != crunched) { bites1 = c.Bites; crunched = home.Crunched; Crunches++; this.Hiss(3300, 1500, .07, .0150, 1.0); this.Beep(250, .035, .0070, "triangle", 170); } bool raked = c.Forks != null && c.Forks.Settled && c.Forks.Place == "rake"; double pull = Math.Floor(home.Clock * 2.6 / (2 * Math.PI)); if (pull != rakes) { rakes = pull; if (raked) this.Hiss(2100 + R() * 260, 1500, .40, .0060, 1.0); }
        }
        // step U1197: the weaver's house: the shuttle that slides through the warp, the beater, the wheel that hums and clicks with each turn
        double boat, beat1, turn1; public int Shuttles { get; private set; } public int Beats { get; private set; } public int Clicks1 { get; private set; }
        void Looms(HouseLife home)
        {
            var c = home.Web; double R() => dice.NextDouble(); if (Math.Abs(c.Boat - boat) > 1e-9 && Math.Abs(boat) > .999) { Shuttles++; this.Hiss(1500, 2300, .34, .0050, 1.8); } boat = c.Boat; if (beat1 < .9 && c.Beat >= .9) { Beats++; this.Beep(212 + R() * 14, .07, .0110, "triangle", 148); this.Hiss(900, 500, .05, .0070, 1.1); } beat1 = c.Beat;
            double turn = Math.Floor(c.Spun / (2 * Math.PI)); if (turn != turn1) { turn1 = turn; Clicks1++; this.Beep(96 + R() * 6, .30, .0050, "sine", 88); this.Beep(1180, .018, .0022, "triangle", 760); }
        }

        public void Update(double dt, HouseLife home)
        {
            if (home == null) return; double R() => dice.NextDouble();
            if (home.P.Stars) Heavens(dt, home); else if (home.P.Mill) Stones(dt, home); else if (home.P.Tower) Beacon(dt, home); if (home.P.Bakes) Ovens(home); if (home.P.Weaves) Looms(home); if (home.P.Carves) Joiners(home); if (home.P.Horses) Stables(dt, home); if (home.P.Irons) Smithing(home); if (home.P.Boards) Sawing(home); if (home.P.Stores) Storing(home); if (home.P.Tills) Banking(home); if (home.P.Plays) Hall(dt, home); else if (home.P.Show || home.P.Rule) { if ((tick -= dt) <= 0) { tick = 1; Ticks++; this.Beep(Ticks % 2 == 0 ? 1750 : 1420, .022, .0045, "triangle", 900); } } else if (!home.P.Mill && !home.P.Stars && !home.P.Horses && !home.P.Boards && !home.P.Stores && !home.P.Tills && (crackle -= dt) <= 0) { double r = R(), f = 1400 + R() * 2600; crackle = .07 + r * r * .9; Crackles++; this.Hiss(f, f * .7, .015 + R() * .03, .010 + .012 * R(), 1.2); if (Crackles % 11 == 0) this.Beep(130, .06, .006, "sine", 80); }
            bool tea = false, cooks = false, writes = false; foreach (var o in home.List) { if (!o.Settled) continue; tea |= o.Drinks; writes |= o.Chalks; cooks |= o.Hands == Figure.Hands.Work && !home.P.Class && !home.P.Show && !home.P.Rule && !home.P.Plays && !home.P.Bakes && !home.P.Weaves && !home.P.Carves && !home.P.Horses && !home.P.Irons && !home.P.Boards && !home.P.Stores && !home.P.Tills && (!home.P.Tap || o.U > 0) && (!home.P.Tower || o.Place == "stove"); }
            if (!home.P.Small && (home.P.Lived || home.P.Tower && !home.P.Mill && !home.P.Stars) && (steam -= dt) <= 0) { steam = 1.1; this.Hiss(3300 + R() * 300, 3000, 1.7, .0028, 1.5); this.Hiss(520, 560, 1.7, .0032, 7); }
            if (tea && (spoon -= dt) <= 0) { spoon = 3.5 + R() * 6; Spoons++; double f = 2350 + R() * 500; int n = 1 + (int)(R() * 3); for (int k = 0; k < n; k++) { this.Beep(f, .11, .006, "sine", 0, k * .17); this.Beep(f * 2.74, .05, .0025, "sine", 0, k * .17); } }
            if (cooks && (ladle -= dt) <= 0) { ladle = .8 + R() * .5; this.Hiss(700 + R() * 200, 480, .22, .008, 2); if (R() < .3) this.Beep(310, .05, .007, "triangle", 240); }
            if (writes && (chalk -= dt) <= 0) { double r = R(); chalk = r < .2 ? .7 + r * 4 : .10 + r * .22; this.Hiss(3600 + R() * 1400, 2700, .05 + .07 * R(), .0045, 3); if (r > .8) this.Beep(1900, .018, .003, "triangle", 1500); }      // step U1190: chalk on the blackboard
            if (home.Handy != null && (needle -= dt) <= 0) { needle = .32; Stitches++; this.Beep(3400, .012, .0013, "square", 3000); } if (home.Leaves1 != leaves) { if (home.Leaves1 > leaves) { Turned1++; this.Hiss(2600, 4200, .34, .0050, 1.4); } leaves = home.Leaves1; }      // step U1208: knitting needles, a page that is turned
            if (home.P.Tap)      // step U1192: the traveller's fiddle, and mugs that meet
            {
                if (own != null) { ownT += dt; for (; ownAt < own.Notes.Count && own.Notes[ownAt].At <= ownT; ownAt++) Ring?.Invoke(new Played { By = Instrument.Strings, F = Songbook.Hertz(Gusliplay.FREE[own.Notes[ownAt].String] - 12), Long = .34 + .3 * own.Pace, Loud = .62f, Side = .2f }); if (!home.Music || ownAt >= own.Notes.Count) { own = null; tune = 3.5; } }      // step U1245: one of the player's own
                else if (home.Music && Own != null && played % 2 == 1 && tune - dt <= 0 && Own() is Owntune mine) { played++; Tunes++; own = mine; ownT = 0; ownAt = 0; }
                else if (home.Music) { if ((tune -= dt) <= 0) { var notes = Inn.FIDDLE_TUNES[played++ % Inn.FIDDLE_TUNES.Length]; tune = 2.6 + R() * 2.4; Tunes++; for (int q = 0; q < notes.Length; q++) { double f = 587.33 * Math.Pow(2, notes[q] / 12.0), d = q * .21; this.Beep(f, .24, .006, "sawtooth", f * 1.003, d); this.Beep(f / 2, .26, .005, "triangle", f / 2, d); } } } else tune = Math.Min(tune, 1.5);
                if ((clink -= dt) <= 0) { clink = 3 + R() * 7; if (home.List.Exists(o => o.Settled && o.At.Place == "board" && o.Hands == Figure.Hands.Hold)) { Spoons++; double f = 1150 + R() * 350; this.Beep(f, .09, .006, "triangle"); this.Beep(f * 2.31, .05, .003, "sine", 0, .012); } }
            }
            if (home.Cat != null && home.Cat.Calls && (purr -= dt) <= 0) { purr = home.Cat.Bird ? 2.2 : 1.15; Purrs++; if (home.Cat.Bird) Say("Polly", home.Cat.Coat == 0 ? 1.12 : .92, .75); else Say("Purr", 1, .30); }
        }
    }
}
