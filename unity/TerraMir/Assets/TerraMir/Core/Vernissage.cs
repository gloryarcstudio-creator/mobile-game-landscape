// Step U1287: the neighbours come to look at a picture of the player's that stands on an easel. It is covered with a cloth; the player takes the cloth off, they are amazed and then say one after the other
// what they think of it, each something else. Nothing is earned by that.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Vernissage : Gathering
    {
        public const double UP = .25, DROPS = .95, GASPS = 2.6, SPEAKS = 5.6; public const int FOLDS = 16, MOST = 4, YOUNG = 2;      // UP: how far from above one looks; seconds: the cloth falls, they are amazed, each one speaks
        static readonly double[][] PLACES = { new[] { -.46, .15 }, new[] { .48, .13 }, new[] { -.80, .44 }, new[] { .82, .42 }, new[] { -.72, .02 }, new[] { .74, .00 } }, SMALL = { new[] { .36, .60 }, new[] { -.35, .63 }, new[] { .30, .40 }, new[] { -.30, .41 } };
        readonly Kids kids; readonly Part[] cloth = new Part[FOLDS]; readonly Part stool, flowers, lamp, flame; readonly Light glow, halo; readonly double[] home = new double[16]; double stage; bool told; int warm;

        // ---- what they say
        static readonly string[][] OF =
        {
            new[] { "Это же наш кот! Только на картине он сидит смирно.", "Кот смотрит на меня. Кажется, я ему нравлюсь.", "Цветы как живые. Осталось уговорить кота их не есть." },
            new[] { "С таким маяком и ночью не страшно.", "Слышно, как волны бьются о скалу. Или это мой чайник?", "Хочу подняться на самый верх. Сколько там ступенек?" },
            new[] { "Ветер попутный, сразу видно. Хоть сейчас в море!", "Мне бы такую лодку. И умение не падать за борт.", "Смотрю, и солью пахнет." },
            new[] { "В таком доме всегда пахнет пирогами.", "Дверь приоткрыта. Значит, гостям рады.", "Вот бы там пожить. Сад уже есть, остальное приложится." },
            new[] { "Этот букет не завянет никогда.", "Каждый цветок на своём месте. И кувшин хорош!", "Так и хочется понюхать." },
            new[] { "Под водой, оказывается, не протолкнуться!", "Рыбки плывут прямо ко мне.", "Теперь я знаю, куда девается моя наживка." },
            new[] { "Тише, не спугните бабочку!", "Мак как огонёк. Глаз не отвести.", "Она вот-вот взлетит. Я слежу." },
            new[] { "Сова всё видит. Даже кто взял моё варенье.", "Ночь, а на душе светло.", "Говорю шёпотом, чтобы её не разбудить." },
            new[] { "Крылья будто крутятся. Уже и шляпу придерживаю.", "Там наверху наверняка мелют муку для наших пирогов.", "Хороший холм. С такого далеко видно." },
            new[] { "Какой хитрый нос! Держите кур.", "Он вышел познакомиться. Здравствуй, рыжий!", "В такой роще хорошо играть в прятки." },
            new[] { "Вся долина как на ладони!", "Помашите им! Вдруг там внизу мы.", "Смотрю вверх, а голова уже кружится." },
            new[] { "Такой больше нигде нет. Она одна на весь свет.", "Каждый видит своё. Я вижу ужин.", "Здесь столько свободы, что дышать легче." },
        };
        static readonly string[] ALL =
        {
            "Можно я постою здесь ещё немножко?", "Руки золотые. И чуть-чуть в краске.", "Я в живописи не разбираюсь, но тут всё понятно.", "Надо позвать остальных. Такое нельзя пропускать.",
            "Хорошо, что нет дождя. Такое надо беречь.", "Теперь у нас в посёлке есть своя галерея.", "Подойду поближе. Отойду подальше. И так хорошо, и так.", "Вот бы такую над моим столом…",
        };
        static readonly string[] CHILDREN = { "А можно потрогать? Одним пальцем!", "Я тоже так хочу уметь!", "Красиво! А меня нарисуете?", "Тут семь красок. Или восемь. Сейчас пересчитаю.", "Это даже лучше каникул!", "А там внутри кто-нибудь живёт?" };
        public static IEnumerable<string> Lines { get { foreach (var s in OF) foreach (string t in s) yield return t; foreach (string t in ALL) yield return t; foreach (string t in CHILDREN) yield return t; } }
        public static int Known => OF.Length;

        public Vernissage(LandShape land, Lands lands, Construction sites, Folk folk, Kids kids) : base(land, lands, sites, folk, 12870)
        {
            this.kids = kids; for (int k = 0; k < FOLDS; k++) cloth[k] = NewPart("own_vn_cloth" + k, 1, true); stool = NewPart("own_gv_stool", 2, true); flowers = NewPart("own_hw_flowers", 2, true); lamp = NewPart("own_stl_lamp", 1, true); flame = NewPart("rs_wm_core", 1, false, 0xffd27a);
            glow = NewLight(0xffb45a, false); glow.Far = 2.4; glow.Walks = true; halo = NewLight(0xffb45a, false); X = Z = -1e3; St = "off"; Invites(kids);
        }
        public override string Title => "Вернисаж"; protected override string Hook => "vernissage"; public bool On => St != "off"; public bool Veiled => St == "veil"; public bool Over => St == "over"; public bool Watched; public double T => stage;
        public int Cell { get; private set; } = -1; public int Sheet { get; private set; } public Actor Who { get; private set; } public string Line { get; private set; } = ""; public int Heard { get; private set; }
        readonly Dictionary<Actor, List<string>> lines = new Dictionary<Actor, List<string>>(); readonly HashSet<Actor> spoke = new HashSet<Actor>();

        // ---- the player calls them to the easel on this cell; at: where the easel stands in the world and which way the picture looks; colours: what one of them may say of the colours, "": nothing
        bool Fits(double u, double v)
        {
            Out(u, v, out double wx, out double wz); TerraMath.Unwarp(wx, wz, out double a, out double b); int i = (int)Math.Floor(a), j = (int)Math.Floor(b); if (!land.Inb(i, j)) return false; int c = land.Idx(i, j); if (c == Cell) return true;
            return folk.Walkable(c) && land.Bld[c] == 0 && land.Obj[c] == 0 && land.Rock[c] == 0 && !sites.WaterAt(c) && !lands.Hidden(c) && !land.Drowned(c) && Math.Abs(land.StandY(a, b) - y0) < .12 && !Stone(a, b);
        }
        void Wants(List<double[]> to, double[] p) { if (Fits(p[0], p[1]) && !to.Exists(q => Hyp(q[0] - p[0], q[1] - p[1]) < .26)) to.Add(p); }
        // nobody sits down to paint there meanwhile, nor does who was on the way to it
        void Alone() { foreach (var f in folk.People) if (f.RestC == Cell && Of(f) == null) { folk.EndRest(f); f.Path = null; f.State = "idle"; f.Next = "idle"; f.Wait = .6; } }
        public bool Start(int cell, double x, double y, double z, double turn, int sheet, string colours)
        {
            if (On) Stop(); Cell = cell; Sheet = Math.Max(0, Math.Min(OF.Length - 1, sheet)); cx = x; cz = z; y0 = y; Gy = y; dir = turn; C = cell; X = cell % land.W + .5; Z = cell / land.W + .5; steps = false; stage = 0; told = false; warm = 0; Who = null; Line = ""; Heard = 0; lines.Clear(); spoke.Clear();
            Alone(); St = "veil";
            var mine = new List<double[]>(); foreach (var p in PLACES) Wants(mine, p); var small = new List<double[]>(); foreach (var p in SMALL) Wants(small, p);
            for (int k = 0; k < mine.Count && k < MOST; k++) { var f = Somebody(null); if (f == null) break; f.Path = null; f.State = "idle"; f.Next = "idle"; f.Wait = 99; f.Hw = true; Comes(new Actor { F = f }, mine[k], k); }
            if (kids != null) { var all = new List<(double d, Kids.Kid h)>(); foreach (var h in kids.List) if (kids.Idle(h)) all.Add((Hyp(h.X - X, h.Z - Z), h)); all.Sort((p, q) => p.d.CompareTo(q.d)); for (int k = 0; k < YOUNG && k < all.Count && k < small.Count; k++) { var h = all[k].h; h.Ok = true; h.St = Kids.GUEST; h.Next = null; h.Path = null; h.Play = -1; h.Grow = 1; h.Hop = 0; Comes(new Actor { H = h }, small[k], k); } }
            if (Actors.Count == 0) { St = "off"; C = Cell = -1; X = Z = -1e3; return false; }
            // what each of them has to say: first of this picture, then of the colours, then in general
            int of = (int)(Rand() * 3), al = (int)(Rand() * ALL.Length), ch = (int)(Rand() * CHILDREN.Length), n = 0; foreach (var a in Actors) { var own = new List<string>(); if (a.H != null) { own.Add(CHILDREN[ch++ % CHILDREN.Length]); own.Add(CHILDREN[(ch + 2) % CHILDREN.Length]); } else { own.Add(n < 2 ? OF[Sheet][(of + n) % 3] : n == 2 && !string.IsNullOrEmpty(colours) ? colours : ALL[al++ % ALL.Length]); own.Add(n == 2 ? OF[Sheet][(of + 2) % 3] : ALL[al++ % ALL.Length]); n++; } lines[a] = own; }
            land.Kept = new[] { X, Z, 2.8 }; land.Alone = new[] { X, Z, 2.4 }; Aside(0, .3, 1.3); return true;
        }
        readonly Dictionary<Actor, double[]> place = new Dictionary<Actor, double[]>();
        // they come from a few steps further off, each one a little later
        void Comes(Actor a, double[] p, int k) { a.K = k; a.St = "come"; a.T = -.35 * k - (a.H != null ? .5 : 0); place[a] = p; double far = 1; for (double q = 1.9; q > 1; q -= .15) if (Fits(p[0] * q, p[1] * q + .25 * (q - 1))) { far = q; break; } a.U = p[0] * far; a.V = p[1] * far + .25 * (far - 1); Actors.Add(a); a.Rot = dir + Math.Atan2(p[0] - a.U, p[1] - a.V - .01); Stand(a); }
        void Leave() { foreach (var a in Actors) { if (a.H == null) a.F.RotX = 0; else a.H.Tilt = 0; Frees(a, .3, 2.2); } Actors.Clear(); place.Clear(); lines.Clear(); spoke.Clear(); Who = null; }
        public void Stop() { if (!On) return; land.Kept = land.Alone = null; Leave(); St = "off"; C = Cell = -1; X = Z = -1e3; }

        // ---- what the player does
        public bool Unveil() { if (St != "veil") return false; St = "drop"; stage = 0; Press(Sound.Feel.Firm); Hiss(500, 2100, .55, .040, .7); Hiss(1500, 300, .8, .022, .6); return true; }
        // the next one who has not spoken yet; false: all have
        public bool Next() { if (St != "talk") return false; Actor best = null; foreach (var a in Actors) if (!spoke.Contains(a) && (best == null || Order(a) < Order(best))) best = a; if (best == null) { St = "over"; stage = 0; Who = null; Line = ""; return false; } Speak(best); return true; }
        static int Order(Actor a) => a.H != null ? a.K * 3 + 1 : a.K == 0 ? 0 : a.K * 3 - 1;      // a grown-up, a child, two more, a child …
        // one of them is touched: says what it thinks, the second time something else
        public bool Ask(Actor a) { if (a == null || St != "talk" && St != "over" || !Actors.Contains(a)) return false; if (St == "over") St = "talk"; Speak(a); return true; }
        void Speak(Actor a) { var own = lines[a]; Line = own[0]; own.RemoveAt(0); own.Add(Line); if (spoke.Add(a)) Heard++; Who = a; stage = 0; Press(Sound.Feel.Cell); Greet?.Invoke(a); }
        public Action<Actor> Greet;
        // who stands where the ray goes past, null: nobody
        public Actor Touch(double x, double y, double z, double dx, double dy, double dz)
        {
            Actor best = null; double least = 1e9; foreach (var a in Actors) { double size = a.H != null ? CHILD : 1; Drawn(a, out double ax, out double ay, out double az); foreach (double h in new[] { .14, .30, .46 }) { double px = ax - x, py = ay + h * size - y, pz = az - z, along = px * dx + py * dy + pz * dz; if (along <= 0) continue; double ex = px - dx * along, ey = py - dy * along, ez = pz - dz * along, off = Math.Sqrt(ex * ex + ey * ey + ez * ez); if (off < .17 * Math.Max(.75, size) && off < least) { least = off; best = a; } } } return best;
        }
        // whether the ray meets the covered picture
        public bool Covers(double x, double y, double z, double dx, double dy, double dz) { double px = cx - x, py = y0 + .52 - y, pz = cz - z, along = px * dx + py * dy + pz * dz; if (along <= 0) return false; double ex = px - dx * along, ey = py - dy * along, ez = pz - dz * along; return ex * ex + ey * ey + ez * ez < .27 * .27; }

        // ---- each frame
        public override void Update(double dt, double t)
        {
            Hide(); clock += dt; glow.On = halo.On = false; if (!On) return; for (int k = Actors.Count - 1; k >= 0; k--) if (!Stays(Actors[k])) { if (Who == Actors[k]) Who = null; Actors.RemoveAt(k); } if (Actors.Count == 0 || land.Obj[Cell] != Folk.T_EASEL) { Stop(); return; }
            Alone(); stage += dt; switch (St)
            {
                case "drop": if (!told && stage > DROPS * .45) { told = true; Petals(40); Press(Sound.Feel.Tap); } if (stage > DROPS) { St = "gasp"; stage = 0; double[] f = { 523, 659, 784 }; for (int k = 0; k < 3; k++) Beep(f[k], .3, .014, "triangle", 0, k * .1); } break;
                case "gasp": if (stage < 1.3 && (int)(stage * 8) != (int)((stage - dt) * 8)) Petals(8); if ((int)(stage * 9) != (int)((stage - dt) * 9) && stage < GASPS - .5) Hiss(1500 + 700 * Rand(), 1100, .035, .016, 1.3); if (stage > GASPS) { St = "talk"; stage = 0; Next(); } break;      // they clap
                case "talk": if (stage > SPEAKS) Next(); break;
            }
            foreach (var a in Actors) Moves(a, dt); Things();
        }
        void Moves(Actor a, double dt)
        {
            a.T += dt; var p = place[a]; double hop = 0, lean = 0; if (a.St == "come") { if (a.T < 0) { Stand(a); return; } if (Go(a, p[0], p[1], dt, a.H != null ? .85 : .62)) { a.St = "here"; a.T = 0; } hop = Hop(a) * .5; }
            else
            {
                bool glad = St == "gasp" || St == "drop" && stage > DROPS * .6, speaks = Who == a && St == "talk"; double eye = Math.Atan2(-a.U, .05 - a.V), yaw = speaks ? eye * .25 : eye * (glad ? 1 : .86 + .10 * Math.Sin(clock * .5 + a.Ph * 3)); if (Who != null && Who != a && St == "talk" && (a.K + Heard) % 2 == 0) yaw = Math.Atan2(Who.U - a.U, Who.V - a.V);
                Turned(a, yaw, dt, 6); if (glad && !Reduced) hop = Math.Abs(Math.Sin(clock * (a.H != null ? 8 : 6.5) + a.Ph)) * (a.H != null ? .060 : .030); else if (!speaks && St != "veil") lean = Math.Max(0, .13 * Math.Sin(clock * .55 + a.Ph * 2.3)); else if (speaks) lean = .03 * Math.Sin(clock * 5);
            }
            Stand(a, hop); if (Reduced) lean = 0; if (a.H == null) a.F.RotX += (lean - a.F.RotX) * Math.Min(1, dt * 6); else a.H.Tilt += (lean - a.H.Tilt) * Math.Min(1, dt * 6);
        }
        void Poses(Actor a, ref Figure.Stance stance, ref Figure.Hands hands) { stance = Figure.Stance.Stand; hands = a.St == "come" ? Figure.Hands.Down : St == "gasp" || St == "drop" && stage > DROPS * .6 ? Figure.Hands.Up : Who == a && St == "talk" && stage < SPEAKS - .8 ? Figure.Hands.Talk : a.K % 2 == 0 ? Figure.Hands.Hold : Figure.Hands.Down; }
        public void Pose(Folk.Person f, ref Figure.Stance stance, ref Figure.Hands hands) { var a = Of(f); if (a != null && On) Poses(a, ref stance, ref hands); } public override void Pose(Kids.Kid h, ref Figure.Stance stance, ref Figure.Hands hands) { var a = Of(h); if (a != null && On) Poses(a, ref stance, ref hands); }
        public string Says(Folk.Person f) => Of(f) == null ? "" : "смотрит вашу картину"; public override string Says(Kids.Kid h) => Of(h) == null ? null : "смотрит вашу картину";

        void Petals(int many) { if (Clod == null || Reduced) return; int[] hues = { 0xe9a7c3, 0xfff0d8, 0xf3b93f, 0xf08a6a }; for (int k = 0; k < many; k++) { Out(-.40 + .80 * Rand(), -.02 + .22 * Rand(), out double x, out double z); double a = Rand() * 6.28, f = .15 + .55 * Rand(); Clod(x, y0 + .62 + .12 * Rand(), z, Math.Cos(a) * f, 1.3 + 1.3 * Rand(), Math.Sin(a) * f, 1.0 + .5 * Rand(), (.022 + .014 * Rand()) / Clods.SIZE, hues[k % hues.Length]); } }
        // how far the cloth has slid, 0..1
        public double Slid => St == "veil" ? 0 : St == "drop" ? Math.Pow(Math.Min(1, stage / DROPS), 1.7) : 1;
        void Things()
        {
            M4.Into(home, M4.T(cx, y0, cz), M4.RY(dir)); int now = Math.Min(FOLDS - 1, (int)(Slid * FOLDS)); cloth[now].Put(home, M4.T(0, 0, 0)); if (St == "veil" && warm < FOLDS) { if (warm != now) cloth[warm].Put(home, M4.T(0, -9, 0)); warm++; }      // the folds of the fall are shaped one by one beforehand
            foreach (int e in new[] { -1, 1 }) { double u = e * .37, v = -.17; if (!Fits(u, v)) continue; stool.Put(home, M4.T(u, 0, v), M4.RY(e * .4)); flowers.Put(home, M4.T(u, .213, v), M4.RY(e * 1.1 + .5)); }
            double eve = EveNow; if (eve <= .25) return; double e1 = SStep(.25, .6, eve); lamp.Put(home, M4.T(.20, .17, .34)); flame.Put(home, M4.T(.20, .17, .34)); Out(.05, .42, out double gx, out double gz); glow.On = true; glow.Meant = Watched; glow.X = gx; glow.Y = y0 + .72; glow.Z = gz; glow.Power = 1.9 * e1; glow.Alpha = 0; Out(.20, .34, out double qx, out double qz); halo.On = true; halo.X = qx; halo.Y = y0 + .20; halo.Z = qz; halo.Size = .6; halo.Alpha = .44 * e1; halo.Power = .9 * e1; halo.Far = 1.6;
        }
        public override void Middle(out double x, out double y, out double z, out double turn) { Out(0, .16, out x, out z); y = y0 + .36; turn = dir; }
    }

    public static partial class Herds
    {
        // the cloth over the canvas of an easel, slid off so far (0..1): down the back of it, over its upper edge, down the front, through the air and into folds on the ground. Its way is told by the length along it
        static void Vncloth(Sculpt m, double slid)
        {
            const double BACK = .145, OVER = .036, FRONT = .345, LONG = BACK + OVER + FRONT, TOP = .684, EDGE = .300, GROUND = .668; double go = slid * (GROUND + BACK + OVER + .02); double[] wine = C(.40, .030, .075), deep = C(.24, .012, .045), gold = C(.78, .50, .12);
            double[] At(double s, double t)
            {
                double q = -BACK - OVER + LONG * t + go, x = (s - .5) * 2, free = Math.Max(0, Math.Min(1, (q - .02) / .32)), y, z, half = .190, wave = Math.Sin(x * 10.5 + 1.1) * .6 + Math.Sin(x * 17 + 4 + slid * 3) * .4;
                if (q < -OVER) { y = TOP + q + OVER; z = -.004 - .004 * wave; } else if (q < 0) { double w = -q / OVER; y = TOP + .004 * Math.Sin(Math.PI * w); z = .044 - .048 * w; } else if (q < EDGE) { y = TOP - q * .993; z = .050 + .125 * q + .016 * free * (1 + wave) * .9; } else if (q < GROUND) { double d = q - EDGE; y = TOP - EDGE * .993 - d * .99; z = .0875 + .030 + .10 * d + .020 * (1 + wave) * (1 - .2 * d); half *= 1 - .18 * d; }
                else { double d = (q - GROUND) / (LONG + .02), turnover = d * LONG * 34; y = .012 + .050 * d + .016 * (1 + Math.Sin(turnover + wave * .6)) + .010 * (1 + wave) * .5; z = .158 + .055 * Math.Cos(turnover + wave * .5) * (1 - .3 * d) + .012 * Math.Sin(x * 6); half *= .92 - .10 * d + .03 * Math.Sin(turnover * 1.3); }
                return C(x * half + .006 * free * Math.Sin(q * 31 + x * 2), y, z);
            }
            Plate(m, 30, 46, At, (s, t) => .0022, (s, t, up) => { double rim = Math.Min(Math.Min(s, 1 - s) * .38, Math.Min(t, 1 - t) * LONG); double fold = .5 + .5 * Math.Sin((s - .5) * 21 + 1.1); return rim < .016 && rim > .006 ? gold : Lit(Mix(deep, wine, .35 + .65 * fold), .92 + .16 * TerraMath.VNoise(s * 40, t * 50)); });
        }
    }
}
