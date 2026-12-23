// The postman (step U622), the prototype's updateMail, startPost, mailStep and the letterbox's flag: once in 70..130 s, by day (eve up to .6) and not in heavy
// rain, an idle resident takes a white bag on its back and goes round all the letterboxes, the nearest next each time; it stands by each for 1.4 s, puts a
// letter in and the red flag goes up for 30 s. A box it cannot get to within 45 steps is left out. The first letter goes in the chronicle, with a
// message. The bell is not ported.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Postman : ResidentScene
    {
        public const int T_BOX = 49, MANY = 60;
        protected override string Hook => "mail49";
        public readonly List<int> Round = new List<int>();   // f.mail.q: the boxes of this round
        public int Leg, Letters;                        // f.mail.k; mailN
        public double Till = 20, Pause;                // mailT; f.wait: how long it still stands there
        public readonly Dictionary<int, double> Up = new Dictionary<int, double>();   // mailUp: when each box's flag went up
        double now;
        public readonly Part Flag, Bag;

        public Postman(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 49) : base(land, lands, sites, folk, seed)
        {
            X = Z = -1e3; Flag = NewPart("rs_mail_flag", MANY, true); Bag = NewPart("rs_mail_bag", 1, true);
        }

        public override bool Takes(int c) => false;    // it stands beside the boxes, in nobody's way

        void Start(List<int> boxes)   // startPost
        {
            var f = folk.People.Find(folk.SceneFree); if (f == null) return;
            Round.Clear(); int at = folk.CellOf(f);
            while (boxes.Count > 0)
            {
                int best = 0, least = int.MaxValue; for (int k = 0; k < boxes.Count; k++) { int d = Math.Abs(boxes[k] % land.W - at % land.W) + Math.Abs(boxes[k] / land.W - at / land.W); if (d < least) { least = d; best = k; } }
                at = boxes[best]; boxes.RemoveAt(best); Round.Add(at);
            }
            F = f; Leg = 0; Till = 70 + Rand() * 60; Pause = Math.Min(f.Wait, .2); f.Wait = 99; W = 0; K++; St = "mail";
        }

        void Step()   // mailStep
        {
            for (; Leg < Round.Count; Leg++)
            {
                int box = Round[Leg]; if (land.Obj[box] != T_BOX) continue; int i = box % land.W, j = box / land.W;
                var way = folk.BfsPath(folk.CellOf(F), c => Math.Abs(c % land.W - i) + Math.Abs(c / land.W - j) == 1 && land.Bld[c] == 0 && folk.Walkable(c), folk.Steps(45)); if (way == null || way.Count > 45) continue;
                W = 0; folk.Send(F, way, Hook); return;
            }
            Finish(0);
        }

        void Finish(double wait) { if (F != null) F.Wait = Math.Min(F.Wait, wait); F = null; Round.Clear(); St = "off"; }   // endMail

        public override bool Arrive(Folk.Person f)
        {
            if (f.Next != Hook) return false;
            f.State = "idle"; f.Next = "idle"; if (f != F) { f.Wait = .3; return true; }
            f.Wait = 99; Pause = 1.4; if (Leg >= Round.Count) return true;
            int box = Round[Leg++]; if (land.Obj[box] != T_BOX) return true;
            f.Rot = Math.Atan2(box % land.W + .5 - f.X, box / land.W + .5 - f.Z); Up[box] = now; Letters++; Beep(1320, .1, .018, "sine", 1560); Beep(1760, .12, .014, "sine", 0, .12); Tell("mail1", "Почтальон разносит письма: на почтовом ящике поднимается красный флажок"); return true;
        }

        public override void Update(double dt, double t)
        {
            now = t; Hide();
            if (F != null)
            {
                if (!folk.People.Contains(F)) { F = null; Finish(0); }
                else if (F.State == "idle" && F.Next != Hook) { if ((Pause -= dt) <= 0) Step(); }
                else if (F.State != "walk" || F.Next != Hook || (W += dt) > 90) { if (F.Next == Hook) F.Next = "idle"; Finish(.3); }   // called away, or lost
            }
            var boxes = folk.CellsOf(T_BOX).FindAll(c => !lands.Hidden(c));
            if (F == null && folk.CellsOf(T_BOX).Count > 0 && EveNow <= .6 && Wet <= .5 && (Till -= dt) <= 0) { Till = 70 + Rand() * 60; if (boxes.Count > 0) Start(new List<int>(boxes)); }
            foreach (int c in boxes)
            {
                if (Flag.N >= MANY) break; double x = c % land.W + .5, z = c / land.W + .5, r = folk.DecRot(c), cs = Math.Cos(r), sn = Math.Sin(r);
                Flag.Add(M4.Yxz(x + TerraMath.Wdx(x, z) + .09 * cs - .05 * sn, land.CurY[c] + .52, z + TerraMath.Wdz(x, z) - .09 * sn - .05 * cs, Up.TryGetValue(c, out double at) && t - at < 30 ? 0 : Math.PI / 2, r, 0));
            }
            if (F != null) Bag.Add(Body(F, true));
        }
    }
}
