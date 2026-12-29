// Step U988: the people of the neighbouring villages. Their houses had yards since step U987, but nobody lived there. Now there are three in each of the villages: they go from one thing of the yards to the next
// (Core/Homesteads) and are busy there: they split wood, fork the hay, draw water, hang up fish and laundry, forge, weave, sit on a bench or by the fire, two of them talk. In the evening they gather round the fire.
// They are drawn as the residents are (Runtime/FolkView), but belong to nobody's list: they have no work for the player, and nothing of them is saved. A touch: they turn round and wave.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Villagers : ResidentScene
    {
        public const int EACH = 3; public const double FAR = 34, ZOOM = 70, SPEED = 1.5;      // so near is the view when they are there; cells a second
        public static readonly string[] HOMES = { "palm", "pass", "snow" }, FROM = { "Пальмовой поляны", "Каменного перевала", "Снежной долины" };
        // who they are: a name none of the residents has, what they look like (Figure.Dressed: hair, its colour, skin, clothes), the colour of the cloth
        static readonly (string name, string who, int hair, int tint, int skin, int garb, int cloth)[] WHO =
        {
            ("Лейла", "ткачиха", FigureShape.PLAITS, 0x2a1d16, 0x9a6a45, 6, 0xe0b24a), ("Кавай", "гончар", FigureShape.HAT, 0x2a1d16, 0x9a6a45, 1, 0x4fa58c), ("Нанами", "рыбачка", FigureShape.SUNHAT, 0x2a1d16, 0xc99467, 4, 0xd9694f),
            ("Горислав", "кузнец", FigureShape.BEARD, 0x4a2e1c, 0xe3b184, 2, 0xb23a48), ("Забава", "хозяйка", FigureShape.KERCHIEF, 0xe9b93f, 0xf0c9a0, 5, 0x6c8f3f), ("Добрыня", "каменотёс", FigureShape.CAP, 0x8a5a2e, 0xe3b184, 1, 0x4f86c6),
            ("Снежана", "мастерица", FigureShape.LONG, 0xd8ae5c, 0xf6d6b4, 5, 0x4f86c6), ("Богдан", "лесоруб", FigureShape.BALD, 0xc9c6c0, 0xf0c9a0, 3, 0xb23a48), ("Умила", "рыбачка", FigureShape.KERCHIEF, 0xc9483a, 0xf6d6b4, 7, 0x7a5ea8),
        };

        // where somebody is at a thing: from its middle (x to its right, z before it), the way they look, how high they sit, what they do there
        public enum Deed { Rest, Hands, Reach, Chop, Fork, Water, Logs, Forge, Flowers, Lie, Meet }
        static (double x, double z, double turn, double sit, Deed deed) At(double x, double z, double turn, double sit, Deed deed) => (x, z, turn, sit, deed);
        const double MEET = 1.66, ASIDE = .25;         // before each door two can stand and talk: so far from the middle of the house, so far from the way to the door
        static readonly double RIM = .46 * Math.Sqrt(.5);
        static readonly Dictionary<int, (double x, double z, double turn, double sit, Deed deed)[]> PLACES = new Dictionary<int, (double, double, double, double, Deed)[]>
        {
            [12] = new[] { At(-.13, .03, 0, .10, Deed.Rest), At(.13, .03, 0, .10, Deed.Rest) }, [84] = new[] { At(0, .30, Math.PI, .10, Deed.Hands) }, [59] = new[] { At(0, -.24, 0, .11, Deed.Hands) }, [79] = new[] { At(0, .37, Math.PI, .14, Deed.Hands) },
            [51] = new[] { At(RIM, RIM, -.75 * Math.PI, .09, Deed.Rest), At(RIM, -RIM, -.25 * Math.PI, .09, Deed.Rest), At(-RIM, -RIM, .25 * Math.PI, .09, Deed.Rest), At(-RIM, RIM, .75 * Math.PI, .09, Deed.Rest) },
            [45] = new[] { At(-.17, .34, Math.PI, .13, Deed.Rest), At(-.17, -.34, 0, .13, Deed.Rest) }, [91] = new[] { At(0, -.29, 0, .17, Deed.Hands) }, [68] = new[] { At(0, -.30, 0, 0, Deed.Forge) }, [73] = new[] { At(0, -.30, 0, 0, Deed.Reach) },
            [34] = new[] { At(-.10, .24, Math.PI, 0, Deed.Reach) }, [54] = new[] { At(0, .37, Math.PI, 0, Deed.Chop) }, [29] = new[] { At(.08, .56, Math.PI, 0, Deed.Fork) }, [13] = new[] { At(0, .50, Math.PI, 0, Deed.Water) }, [25] = new[] { At(.05, .42, Math.PI, 0, Deed.Logs) },
            [31] = new[] { At(.04, .46, Math.PI, 0, Deed.Flowers) }, [21] = new[] { At(-.04, .44, Math.PI, 0, Deed.Flowers) }, [55] = new[] { At(0, .44, Math.PI, 0, Deed.Flowers) }, [44] = new[] { At(.20, 0, Math.PI / 2, .36, Deed.Lie) },
        };

        public sealed class Place
        {
            public int T, Home, C; public double X, Z, Turn, Sit, Tx, Tz, Ty, Hidden; public Deed Deed; public Man Who;      // X, Z: on the map; Sit: how high over the ground there; Tx, Tz, Ty: the thing as it is drawn; Hidden: so little of it is seen for the trees before it
            internal bool Same(Place o) => T == o.T && Home == o.Home && Math.Abs(X - o.X) + Math.Abs(Z - o.Z) < .01 && Deed == o.Deed;
        }
        public sealed class Man
        {
            public readonly Folk.Person F = new Folk.Person(); public int K, Home, Cloth; public string Name, Who; public Figure.Look Look; public Figure.Stance Stance; public Figure.Hands Hands; public double Beat; public Grips.At? Right, Left; public string Tool = "";
            public bool Here; public Place At; internal List<int> Way; internal int Step; internal double Stay, U, Greet, Quiet; internal string Carries = ""; internal bool Struck;
            public bool Walks => Way != null;
        }
        public sealed class Fire { public Place At; public double X, Y, Z, K; public int I, J; }

        protected override string Hook => "vlg988";
        public readonly List<Man> People = new List<Man>(); public readonly List<Place> Places = new List<Place>(); public readonly List<Fire> Fires = new List<Fire>();
        public readonly Part Axe, Fork, Bucket, Log, Can; readonly List<HeadlandPlanting.Detail> things = new List<HeadlandPlanting.Detail>(); bool[] was; readonly double[] body = new double[16], tool = new double[16]; readonly double[][] middle = new double[HOMES.Length][]; readonly bool[] any = new bool[HOMES.Length];

        public Villagers(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 988) : base(land, lands, sites, folk, seed)
        {
            const int N = 9; Axe = NewPart("rs_kd_axe", N, true); Fork = NewPart("rs_kp_fork", N, true); Bucket = NewPart("rs_vdr_bucket", N, true); Log = NewPart("rs_kd_log", N, true); Can = NewPart("lv_can", N, true);
            for (int k = 0; k < WHO.Length; k++)
            {
                var w = WHO[k]; var m = new Man { K = k, Home = k / EACH, Name = w.name, Who = w.who, Cloth = w.cloth, Look = Figure.Dressed(w.hair, w.tint, w.skin, w.garb, k * 3 + 1) }; m.F.Ph = k * 1.7 % 6.28; m.F.Col = w.cloth; People.Add(m);
            }
            for (int k = 0; k < HOMES.Length; k++) NewLight(0xffb25a, false);
        }

        // the places at the things of the yards, as they stand now; whoever is at one that is still there stays
        void Settle()
        {
            var old = new List<Place>(Places); Places.Clear(); Fires.Clear(); things.Clear(); Homesteads.Furnish(land, lands, things, null);
            for (int h = 0; h < HOMES.Length; h++) { double x = 0, z = 0; int n = 0; foreach (var o in land.Neighbours) if (Homesteads.Village(o.mesh) == HOMES[h]) { x += o.i + 1; z += o.j + 1; n++; } middle[h] = n > 0 ? new[] { x / n, z / n } : null; }
            foreach (var d in things)
            {
                if (!Homesteads.Is(d.Kind, out int t) || !PLACES.TryGetValue(t, out var all)) continue; int home = 0; double near = 1e9; for (int h = 0; h < HOMES.Length; h++) if (middle[h] != null && Hyp(middle[h][0] - d.X, middle[h][1] - d.Z) is double q && q < near) { near = q; home = h; }
                double s = Math.Sin(d.Turn), c = Math.Cos(d.Turn); bool any = false;
                foreach (var a in all)
                {
                    any |= Add(old, t, home, d.X + a.x * c + a.z * s, d.Z - a.x * s + a.z * c, d.Turn + a.turn, a.sit, a.deed, d.X, d.Z, d.Y);
                }
                if (t == Folk.T_FIREPIT && any) { var p = Places[Places.Count - 1]; Fires.Add(new Fire { At = p, X = d.X, Y = d.Y, Z = d.Z, I = p.C % land.W, J = p.C / land.W }); }
            }
            foreach (var o in land.Neighbours)
            {
                int home = Array.IndexOf(HOMES, Homesteads.Village(o.mesh)); if (home < 0) continue; double a = o.angle * Math.PI / 180, s = Math.Sin(a), c = Math.Cos(a), hx = o.i + 1, hz = o.j + 1, mx = hx + TerraMath.Wdx(hx, hz) + MEET * s, mz = hz + TerraMath.Wdz(hx, hz) + MEET * c; int first = Places.Count;
                foreach (int side in new[] { -1, 1 }) Add(old, 0, home, mx + ASIDE * side * c, mz - ASIDE * side * s, a - side * Math.PI / 2, 0, Deed.Meet, mx, mz, double.NaN); if (Places.Count == first + 1) Places.RemoveAt(first);
            }
            foreach (var m in People) if (m.At != null && !Places.Contains(m.At)) { m.At = null; m.Way = null; m.Stay = 0; }
            Array.Clear(any, 0, any.Length); foreach (var p in Places) { any[p.Home] = true; if (p.Who != null && p.Who.At != p) p.Who = null; }
        }

        // a place at wx, wz of the drawn map for a thing at tx, tz whose foot is at ty (NaN: there is none), if somebody can stand there
        bool Add(List<Place> old, int t, int home, double wx, double wz, double turn, double sit, Deed deed, double tx, double tz, double ty)
        {
            TerraMath.Unwarp(wx, wz, out double x, out double z); int at = CellAt(x, z); if (at < 0 || !folk.CanStep(at, at) || land.Obj[at] != 0 || land.Rock[at] != 0) return false;
            double y = land.StandY(x, z); if (double.IsNaN(ty)) ty = y; else if (Math.Abs(y - ty) > .16) return false;
            var p = new Place { T = t, Home = home, C = at, X = x, Z = z, Turn = turn, Sit = sit > 0 ? sit + ty - y : 0, Deed = deed, Tx = tx, Tz = tz, Ty = ty, Hidden = Trees(x, z) }; var had = old.Find(o => o.Same(p)); if (had != null) { had.Sit = p.Sit; had.Hidden = p.Hidden; p = had; } Places.Add(p); return true;
        }

        // the trees between a place and the usual view from the south, 0 to .6
        double Trees(double x, double z)
        {
            int n = 0; for (int b = 0; b <= 2; b++) for (int a = -1; a <= 1; a++) { int i = (int)Math.Floor(x) + a, j = (int)Math.Floor(z) + b; if (land.Inb(i, j) && land.Obj[land.Idx(i, j)] == Flora.T_TREE) n++; } return Math.Min(.6, n * .2);
        }

        // the way to a place, or null; the last step goes from the middle of the cell to the place itself
        List<int> Way(Man m, Place p)
        {
            int from = CellAt(m.F.X, m.F.Z); if (from < 0) return null; if (from == p.C) return new List<int>(); var way = folk.BfsPath(from, c => c == p.C, 260); return way == null || way.Count > 34 || way.Exists(c => land.Obj[c] != 0) ? null : way;      // not through a bush: they are in no hurry and find something else to do
        }

        // the next place: not where somebody is, not the last thing again; in the evening the fire, and the one who has the hammer goes to the anvil rather than the one with plaits
        bool Choose(Man m, bool there)
        {
            Place best = null; double most = 0; bool dusk = EveNow > .3, wet = Wet > .3;
            foreach (var p in Places)
            {
                if (p.Home != m.Home || p.Who != null || m.At != null && p.T == m.At.T && Hyp(p.Tx - m.At.Tx, p.Tz - m.At.Tz) < .1) continue; double w = .2 + Rand() - p.Hidden; if (p.T == Folk.T_FIREPIT) w += dusk ? 2 : wet ? -1 : -.15; else if (p.Deed == Deed.Lie && wet) w -= 3; else if (dusk && p.Deed != Deed.Rest && p.Deed != Deed.Meet) w -= .5;
                if (p.Deed == Deed.Forge) w += m.Who == "кузнец" ? .6 : -.6; else if (p.T == 59) w += m.Who == "гончар" ? .6 : -.4; else if (p.T == 79) w += m.Who == "ткачиха" ? .6 : -.4; else if (p.Deed == Deed.Chop) w += m.Look.Dress ? -.5 : .3; else if (p.Deed == Deed.Meet) w -= .1; else if (p.T == 73) w += m.Who == "рыбачка" ? .5 : 0;
                foreach (var o in Places) if (o != p && o.Who != null && o.T == p.T && Hyp(o.Tx - p.Tx, o.Tz - p.Tz) < .1) w += .3; if (w > most || best == null) { most = w; best = p; }      // one likes to sit down beside another
            }
            if (best == null) return false; List<int> way = null; if (!there && (way = Way(m, best)) == null) return false;
            m.Carries = !there && m.At != null ? m.At.Deed == Deed.Water ? "bucket" : m.At.Deed == Deed.Logs ? "log" : "" : ""; if (m.At != null) m.At.Who = null; m.At = best; best.Who = m; m.Step = 0; m.Way = there ? null : way; m.U = 0; m.Stay = Long(best);
            if (there) { m.F.X = best.X; m.F.Z = best.Z; m.F.Rot = best.Turn; m.F.State = "idle"; m.Stay *= Rand(); } else m.F.State = "walk"; return true;
        }
        double Long(Place p) => (p.Deed == Deed.Rest || p.Deed == Deed.Hands || p.Deed == Deed.Lie ? 26 : p.Deed == Deed.Meet ? 9 : 13) + Rand() * 14;

        // a touch: they turn to the one who looks and wave (false: this one is waving already)
        public bool Hail(int k)
        {
            if (k < 0 || k >= People.Count || !People[k].Here || People[k].Greet > 0) return false; var m = People[k]; m.Greet = 2.6; return true;
        }
        public string Words(int k) { var m = People[k]; return char.ToUpper(m.Who[0]) + m.Who.Substring(1) + " " + m.Name + " из " + FROM[m.Home] + " машет вам"; }

        public override void Update(double dt, double t)
        {
            Hide(); foreach (var l in Lights) l.On = false; if (land.ArtRevision < 455 || land.Yards == null) { foreach (var m in People) m.Here = false; return; }
            if (land.Yards != was) { was = land.Yards; Settle(); }
            foreach (var m in People)
            {
                var o = middle[m.Home]; bool here = o != null && CamDist() < ZOOM && Hyp(o[0] - CamX(), o[1] - CamZ()) < FAR && any[m.Home]; if (!here) { m.Here = false; continue; }
                if (m.At == null || !m.Here) { m.Here = m.At != null || Choose(m, true); if (!m.Here) continue; }      // when the view comes they are at their work already
                Live(m, Math.Min(dt, .1), t);
            }
            int n = 0; foreach (var f in Fires)
            {
                bool lit = false; foreach (var m in People) lit |= m.Here && !m.Walks && m.At != null && m.At.T == Folk.T_FIREPIT && Hyp(m.At.Tx - f.X, m.At.Tz - f.Z) < .1; if (EveNow > .22 && CamDist() < ZOOM) lit = true; f.K += ((lit && !(Wet > .45) ? 1 : 0) - f.K) * Math.Min(1, dt * .8);
                if (f.K > .05 && n < Lights.Count) { var l = Lights[n++]; l.On = true; l.X = f.X; l.Y = f.Y + .4; l.Z = f.Z; l.Size = .01; l.Alpha = 0; l.Far = 3.4; l.Power = 1.15 * f.K; }
            }
        }

        void Live(Man m, double dt, double t)
        {
            var f = m.F; m.Right = m.Left = null; m.Tool = ""; m.Stance = Figure.Stance.Stand; m.Hands = Figure.Hands.Down; m.Beat = t * 11 + f.Ph; f.RotX = f.RotZ = f.SitY = 0; double hop = 0; f.Umb = TerraMath.Clamp(f.Umb + (Wet > .3 && m.At.Deed != Deed.Lie ? dt * 1.8 : -dt * 2.2), 0, 1);
            if (m.Greet > 0 && !(m.At.Deed == Deed.Lie && !m.Walks)) { m.Greet -= dt; Face(f, Math.Atan2(CamPX() - f.X, CamPZ() - f.Z), dt, m.Walks || m.At.Sit <= 0 ? 6 : 0); m.Hands = Figure.Hands.Wave; if (!m.Walks && m.At.Sit > 0) { m.Stance = Figure.Stance.Sit; f.SitY = m.At.Sit; } Done(m, 0); return; }
            if (m.Way != null)
            {
                bool last = m.Step >= m.Way.Count; int c = last ? m.At.C : m.Way[m.Step]; double tx = last ? m.At.X : c % land.W + .5, tz = last ? m.At.Z : c / land.W + .5, dx = tx - f.X, dz = tz - f.Z, d = Hyp(dx, dz), go = SPEED * (land.Path[Math.Max(0, CellAt(f.X, f.Z))] != 0 ? 1.25 : 1) * dt;
                if (!last && !folk.CanStep(c, c)) { m.Way = null; m.At.Who = null; if (!Choose(m, false)) { m.At = null; m.Here = false; } return; }      // built upon since
                if (d <= go) { f.X = tx; f.Z = tz; if (last) { m.Way = null; f.State = "idle"; m.U = 0; m.Carries = ""; } else m.Step++; } else { f.X += dx / d * go; f.Z += dz / d * go; Face(f, Math.Atan2(dx, dz), dt, 9); }
                hop = Reduced ? 0 : Math.Abs(Math.Sin(t * 11 + f.Ph)) * .03; Done(m, hop); if (m.Carries == "bucket") Take(m, Bucket, -.115, .045, .035, 0, -.115, .17, .035, null); else if (m.Carries == "log") Take(m, Log, 0, .205, .115, 0, -.07, .19, .11, new Grips.At(.07, .19, .11)); return;
            }
            var p = m.At; m.U += dt; m.Stay -= dt; if (p.Deed == Deed.Lie && Wet > .3) m.Stay = Math.Min(m.Stay, 0); if (m.Stay <= 0) { m.Stay = 4; if (Choose(m, false)) { Done(m, 0); return; } }
            f.X += (p.X - f.X) * Math.Min(1, dt * 8); f.Z += (p.Z - f.Z) * Math.Min(1, dt * 8); Face(f, p.Turn, dt, 8); if (p.Sit > 0) f.SitY = p.Sit * SStep(0, .5, m.U); bool still = Reduced; double u = still ? 0 : m.U;
            switch (p.Deed)
            {
                case Deed.Lie: m.Stance = Figure.Stance.Lie; f.RotX = (-Math.PI / 2 + .12) * SStep(0, .7, m.U); Done(m, 0); break;
                case Deed.Rest:
                    m.Stance = Figure.Stance.Sit; m.Hands = With(m) != null && (int)Math.Floor(t / 4.2 + m.K * 1.37) % 3 == 0 ? Figure.Hands.Talk : p.T == Folk.T_FIREPIT ? Figure.Hands.Hold : Figure.Hands.Knees; Done(m, 0); break;
                case Deed.Meet: m.Hands = With(m) is Man o && (int)Math.Floor(t / 3.6) % 2 == (m.K < o.K ? 0 : 1) ? Figure.Hands.Talk : Figure.Hands.Down; Done(m, 0); break;
                case Deed.Hands: m.Stance = p.Sit > 0 ? Figure.Stance.Sit : Figure.Stance.Stand; m.Hands = Figure.Hands.Hold; f.RotX = .06 + .03 * Math.Sin(u * 1.7); Done(m, 0); break;
                case Deed.Reach: m.Hands = u % 5.2 < 3.1 ? Figure.Hands.Up : Figure.Hands.Hold; m.Beat = t * 3 + f.Ph; f.RotX = u % 5.2 < 3.1 ? 0 : .16; Done(m, 0); break;
                case Deed.Forge:
                {
                    double q = u % .95 / .95, up = q < .55 ? SStep(0, .55, q) : 1 - SStep(.55, .72, q); m.Hands = Figure.Hands.Work; m.Beat = up * Math.PI / 2; m.Tool = "hammer"; f.RotX = .10; Done(m, 0); if (Strikes(m, q > .70)) { Beep(1320 * (1 + Rand() * .06), .16, .013, "triangle"); Beep(2640, .09, .005, "sine"); } break;
                }
                case Deed.Chop:
                {
                    double q = still ? 0 : u % 2.4, up = q < 1.0 ? SStep(.25, .95, q) : 1 - SStep(1.02, 1.17, q); f.RotX = .10 + .16 * (1 - up); Done(m, 0); Take(m, Axe, 0, .19 + .17 * up, .12 - .09 * up, .55 - 2.55 * up, 0, 0, .07, new Grips.At(0, 0, 0), true);
                    if (Strikes(m, q > 1.15)) { Beep(135 + Rand() * 20, .07, .018, "square", 80); Beep(740, .04, .006, "triangle", 340); if (!Reduced) for (int k = 0; k < 3; k++) { double a = Rand() * 6.28, s = .12 + Rand() * .16; Clod?.Invoke(p.Tx, p.Ty + .2, p.Tz, Math.Cos(a) * s, .25 + Rand() * .3, Math.Sin(a) * s, .5 + Rand() * .3, .08 + Rand() * .05, 0xd9b98a); } } break;
                }
                case Deed.Fork:
                {
                    double q = still ? 0 : u % 2.8, up = SStep(.5, 1.3, q) * (1 - SStep(1.9, 2.7, q)); f.RotX = .20 - .18 * up; Done(m, 0); Take(m, Fork, 0, .05 + .17 * up, .36, -1.05 - .25 * up, 0, .28, 0, new Grips.At(0, .40, 0), true); break;
                }
                case Deed.Water:
                {
                    double q = still ? 1 : Math.Min(1, u / 5) ; f.RotX = .26 * (1 - SStep(.55, 1, q)); Done(m, 0); Take(m, Bucket, 0, .10 + .08 * SStep(.4, 1, q), .17, 0, -.05, .12, 0, new Grips.At(.05, .12, 0), true); if (q >= 1 && m.Stay > 1.5) m.Stay = 1.5; break;
                }
                case Deed.Logs:
                {
                    double q = still ? 1 : u % 3.6 / 3.6, down = SStep(0, .3, q) * (1 - SStep(.45, .8, q)); f.RotX = .42 * down; Done(m, 0); if (q > .4 || u > 3.6) Take(m, Log, 0, .205, .125, 0, -.07, .19, .115, new Grips.At(.07, .19, .115)); else m.Hands = Figure.Hands.Hold; break;
                }
                case Deed.Flowers: f.RotX = .12 + .05 * Math.Sin(u * 1.3); Done(m, 0); Take(m, Can, -.05, .25, .12, .28 + .10 * Math.Sin(u * 1.3), 0, .083, -.012, null, true); break;
            }
        }

        // who is at the same thing (null: nobody)
        Man With(Man m) { foreach (var o in People) if (o != m && o.Here && !o.Walks && o.At != null && o.At.T == m.At.T && Hyp(o.At.Tx - m.At.Tx, o.At.Tz - m.At.Tz) < .1) return o; return null; }

        // once in a stroke
        bool Strikes(Man m, bool down) { bool now = down && !m.Struck; m.Struck = down; return now && !Reduced && NearCam(CellAt(m.F.X, m.F.Z)); }

        static void Face(Folk.Person f, double to, double dt, double quick) { f.Rot += Wrap(to - f.Rot) * Math.Min(1, dt * quick); }

        // where the body is drawn; the others are told of it
        void Done(Man m, double hop)
        {
            var f = m.F; f.Y = land.StandY(f.X, f.Z) + hop + f.SitY; Folk.Drawn(f, out double x, out double y, out double z); M4.Yxz(x, y, z, f.RotX, f.Rot, f.RotZ, 1, body); { bool on = m.Walks && m.Greet <= 0; land.Around.Tell(this, x, y, z, on ? Math.Sin(f.Rot) : 0, on ? Math.Cos(f.Rot) : 1, 0, .24, true, on ? SPEED * Elbows.SOON : 0); }
        }

        // a thing at x, y, z of the body, leant by a; where the right hand has it and the left one (null: that hand is free); own: these are points of the thing, not of the body
        void Take(Man m, Part p, double x, double y, double z, double a, double rx, double ry, double rz, Grips.At? left, bool own = false)
        {
            if (m.F.Umb > .3) { m.Hands = Figure.Hands.Hold; return; } M4.Into(tool, body, M4.T(x, y, z), M4.RX(a)); var to = p.Next(); Array.Copy(tool, to, 16); double c = Math.Cos(a), s = Math.Sin(a); Grips.At In(Grips.At g) => own ? new Grips.At(x + g.X, y + g.Y * c - g.Z * s, z + g.Y * s + g.Z * c) : g;
            m.Right = In(new Grips.At(rx, ry, rz)); if (left is Grips.At l) m.Left = In(l); m.Hands = Figure.Hands.Hold;
        }
    }
}
