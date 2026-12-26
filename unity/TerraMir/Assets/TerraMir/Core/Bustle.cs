// Step U846: what is heard of the work and of the things near the view: the hammers at a building site, the axe at a tree, the pick at a boulder, the hoe in the field, the saw; the mason and the
// carpenter at the old places (Core/Restorers); a fire that crackles; the mountain brook. The strokes fall together with the arms of those who are seen (Core/Figure lifts them by the
// sine of the beat, so a stroke falls when it goes through nought). Nobody hammers without a rest: each works some strokes and then is quiet for a while.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Bustle : IVoiced, IRustling
    {
        public const double REACH = 11, HANDS = 3;      // so far from the middle of the view it can be heard; so many of the nearest hands at once
        const double LOOK = .5;                         // so often the nearest fire and the brook are looked for

        public Action<double, double, double, string, double, double> Tone { get; set; }
        public Action<double, double, double, double, double> Rustle { get; set; }
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<List<Restorers.Man>> Men = () => null;       // those at the old places, who are drawn by Runtime/FolkView
        public Func<Dictionary<int, double>> Pits = () => null;  // how high each fire burns (Core/FirePits)
        public Func<List<double[]>> Stream = () => null;         // the points of the brook
        public int Strokes, Saws, Crackles, Ripples;

        readonly Folk folk; readonly LandShape land; readonly Lands lands; readonly Construction town; readonly Random dice = new Random(846);
        double look, crackle, breath, ripple, fire, brook; readonly List<(double near, string what)> now = new List<(double, string)>();
        public Bustle(Folk folk, LandShape land, Lands lands, Construction town) { this.folk = folk; this.land = land; this.lands = lands; this.town = town; }

        // 1 in the middle of a near view, 0 out of hearing
        public double Near(double x, double z)
        {
            double dx = x - CamX(), dz = z - CamZ(), far = Math.Sqrt(dx * dx + dz * dz), zoom = Math.Min(1, (42 - CamDist()) / 20); return zoom <= 0 || far >= REACH ? 0 : (1 - far / REACH) * zoom;
        }

        // has the arm come down between these two moments? every: only each second stroke is heard of those who swing fast
        static bool Falls(double beat, double before, int every) { double n = Math.Floor(beat / Math.PI); return n != Math.Floor(before / Math.PI) && n % every == 0; }

        static string Of(string job) => job == "build" ? "wood" : job == "chop" || job == "clear" ? "axe" : job == "mine" ? "pick" : job == "farm" ? "hoe" : job == "saw" ? "saw" : "";

        public void Update(double dt, double t)
        {
            if (Tone == null || dt <= 0) return; now.Clear();
            if (CamDist() < 42)
            {
                foreach (var f in folk.People)
                {
                    if (f.State != "work" || f.Builds == 1) continue; string what = Of(f.JobKind ?? ""); if (what == "" || Math.Sin(t * .42 + f.Ph * 1.7) < 0) continue; double b = t * 9 + f.Ph;
                    if (!Falls(b, b - dt * 9, what == "saw" ? 3 : 2)) continue; double near = Near(f.X, f.Z); if (near > .04) now.Add((near, what));
                }
                var men = Men(); if (men != null) foreach (var m in men)
                    {
                        if (m.Tool != "hammer" && m.Tool != "saw" || m.Tool == "hammer" && m.Hands != Figure.Hands.Work || m.Tool == "saw" && Math.Sin(t * .33 + m.Look) < -.3) continue;
                        double b = m.Tool == "saw" ? t * 5.5 + Math.PI / 2 : t * 5.5; if (!Falls(b, b - dt * 5.5, 1)) continue; var at = Place(m.Place); double near = Near(at.x + m.X, at.z + m.Z); if (near > .04) now.Add((near, m.Tool == "saw" ? "saw" : "chisel"));
                    }
                if (now.Count > HANDS) now.Sort((p, q) => q.near.CompareTo(p.near));
                for (int k = 0; k < now.Count && k < HANDS; k++) Stroke(now[k].what, now[k].near);
            }
            if ((look -= dt) <= 0) { look = LOOK; Listen(); }
            if (fire > .03)
            {
                if ((crackle -= dt) <= 0) { double r = dice.NextDouble(); crackle = .04 + r * r * .55; Crackles++; double f = 1500 + dice.NextDouble() * 3300; this.Hiss(f, f * .7, .015 + dice.NextDouble() * .03, .034 * fire * (.4 + .6 * dice.NextDouble()), 1.2); if (Crackles % 9 == 0) this.Beep(120, .07, .012 * fire, "sine", 70); }
                if ((breath -= dt) <= 0) { breath = .55; this.Hiss(430, 300, 1.1, .011 * fire, .7); }
            }
            if (brook > .03 && (ripple -= dt) <= 0) { ripple = .24 + dice.NextDouble() * .1; Ripples++; double f = 480 + dice.NextDouble() * 420; this.Hiss(f, f * (1 + .5 * dice.NextDouble()), .6 + dice.NextDouble() * .4, .016 * brook, 1.6); }
        }

        void Stroke(string what, double near)
        {
            double luck = .94 + .12 * dice.NextDouble(); if (what == "saw") Saws++; else Strokes++;
            switch (what)
            {
                case "wood": this.Beep(330 * luck, .06, .020 * near, "triangle", 190); this.Hiss(1700, 900, .035, .035 * near, 1.1); break;
                case "axe": this.Beep(190 * luck, .09, .021 * near, "triangle", 95); this.Hiss(950, 420, .07, .038 * near, 1); break;
                case "pick": this.Beep(1450 * luck, .05, .009 * near, "triangle", 1150); this.Hiss(2600, 1300, .05, .035 * near, 1.2); break;
                case "chisel": this.Beep(2050 * luck, .07, .009 * near, "triangle", 1900); this.Beep(3100 * luck, .04, .004 * near); this.Hiss(3000, 1800, .03, .028 * near, 1.4); break;
                case "hoe": this.Hiss(620, 330, .16, .036 * near, .9); break;
                case "saw": bool out_ = Saws % 2 == 0; this.Hiss(out_ ? 1500 : 2100, out_ ? 2300 : 1300, .34, .024 * near, 2.2); break;
            }
        }

        (double x, double z) Place(int k) { var old = town.Campaign.Places; int c = old.Cell[k]; return (c % land.W + .5, c / land.W + .5); }

        void Listen()
        {
            fire = brook = 0; if (CamDist() >= 42) return;
            var pits = Pits(); if (pits != null) foreach (var p in pits) if (p.Value > .05 && p.Key >= 0 && !lands.Hidden(p.Key)) fire = Math.Max(fire, Near(p.Key % land.W + .5, p.Key / land.W + .5) * Math.Min(1, p.Value));
            var old = town.Campaign.Places; for (int k = 0; old != null && k < Mysteries.LIST.Length; k++) if (old.Stage[k] >= Mysteries.READY && old.Open(k) && Monuments.Hearth(Mysteries.LIST[k].Key, out _) > 0) { var at = Place(k); fire = Math.Max(fire, Near(at.x, at.z)); }
            var way = Stream(); if (way != null) for (int k = 0; k < way.Count; k += 4) brook = Math.Max(brook, Near(way[k][0], way[k][2]));
        }
    }
}
