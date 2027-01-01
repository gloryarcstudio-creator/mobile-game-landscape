// Step U1249: the ten fables that are told in the storytellers' court (Core/Fablelife), each in six lines, and how the painted figures (Core/Woodcuts) play them over the screen: for every line who is there (kind, or kind:size in
// percent), where (hundredths of a metre from the middle, and over the screen's edge), what it does, and < when it looks to the left. Who is not in the next line goes down again. * at the end: here they laugh.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Fables
    {
        public sealed class Line { public string Text; public bool Fun; public Cast[] Who; }
        public sealed class Cast { public int Kind, Nth; public double X, Y, Size; public string Does; public bool Left; }
        public sealed class Tale { public string Name; public int Cover; public Line[] Lines; }
        static readonly string[] KINDS = { "whale", "gull", "fox", "greyfox", "boat", "fire", "moon", "cat", "hare", "turtle", "bear", "owl", "crab", "mountain", "honey", "wave", "star", "lantern", "girl", "grandad", "goldfish", "cloud", "house", "tree" };
        public static readonly string[] DOINGS = { "still", "bob", "hop", "talk", "sleep", "shake", "spin", "fall", "glow", "dive" };

        static Tale T(string name, string cover, params string[] lines)
        {
            var t = new Tale { Name = name, Cover = Array.IndexOf(KINDS, cover), Lines = new Line[lines.Length / 2] }; for (int k = 0; k < t.Lines.Length; k++) t.Lines[k] = Read(lines[k * 2], lines[k * 2 + 1]); return t;
        }
        static Line Read(string text, string stage)
        {
            var l = new Line { Text = text, Fun = stage.EndsWith("*") }; var parts = stage.TrimEnd('*').Split('|'); l.Who = new Cast[parts.Length]; var seen = new int[KINDS.Length]; for (int k = 0; k < parts.Length; k++)
            {
                var w = parts[k].Trim().Split(' '); var name = w[0].Split(':'); int kind = Array.IndexOf(KINDS, name[0]); if (kind < 0 || w.Length < 4 || Array.IndexOf(DOINGS, w[3]) < 0) throw new ArgumentException("a fable: " + parts[k]);
                l.Who[k] = new Cast { Kind = kind, Nth = seen[kind]++, Size = name.Length > 1 ? int.Parse(name[1]) / 100.0 : 1, X = int.Parse(w[1]) / 100.0, Y = int.Parse(w[2]) / 100.0, Does = w[3], Left = w.Length > 4 && w[4] == "<" };
            }
            return l;
        }

        public static readonly Tale[] ALL =
        {
            T("Кит и остров", "whale",
                "Жил в тёплом море кит и любил подремать у самой воды.", "wave 0 0 bob|whale 0 2 sleep",
                "Чайка решила, что это остров, и свила на нём гнездо.", "wave 0 0 bob|whale 0 2 sleep|gull 0 10 hop <",
                "Кит проснулся, хотел нырнуть и вдруг услышал: пищат птенцы.", "wave 0 0 bob|whale 0 2 shake|gull 3 10 talk <|gull:50 -4 10 hop|gull:50 -8 9 hop",
                "Сорок дней он не нырял и плавал тихо-тихо, как настоящий остров.", "wave 0 0 bob|whale 2 2 bob|gull 4 10 still <|gull:60 -2 10 still|gull:60 -6 9 still",
                "Птенцы выросли и разлетелись. А чайка позвала к киту всех подруг.", "wave 0 0 bob|whale 0 2 talk|gull 9 13 bob <|gull -10 14 bob|gull:80 0 16 bob*",
                "С тех пор чайки показывают китам, где рыба, а киты чайкам, где дом.", "wave 0 0 bob|whale -4 2 bob|goldfish:70 12 2 hop|gull 3 13 bob"),
            T("Отчего лиса рыжая", "fox",
                "В старину лиса была серая, как туман, и никто её не замечал.", "greyfox -2 0 still|tree 11 0 still",
                "Однажды ночью заблудилась в море лодка: ни луны, ни звёзд.", "wave 0 0 bob|boat 0 1 shake",
                "Лиса схватила из костра уголёк и побежала с ним на высокий мыс.", "greyfox -7 0 hop|fire:80 2 0 glow|mountain 9 0 still",
                "Так она спешила, что от уголька весь её мех стал огненным.", "fox 2 0 hop|fire:60 11 3 glow|mountain 9 0 still*",
                "Рыбаки увидели рыжий огонёк и повернули к берегу.", "wave 0 0 bob|boat -7 1 bob|fox:80 10 7 glow <|mountain:80 10 0 still",
                "Уголёк погас, а лиса так и осталась рыжей: чтобы дом было видно издалека.", "fox -5 0 talk|house 9 0 still"),
            T("Кот и луна", "moon",
                "Увидел кот в пруду луну и ахнул: утонула!", "cat -8 0 talk|wave 7 0 bob|moon:80 7 -3 still",
                "Позвал он зайца: держи меня за хвост, будем луну спасать.", "cat -4 0 talk <|hare -12 0 hop|wave 8 0 bob|moon:80 8 -3 still",
                "Тянули они, тянули, да и шлёпнулись оба на спину.", "cat -2 0 fall|hare -11 0 fall|wave 9 0 bob*",
                "Глядят, а луна уже на небе, круглая и совсем сухая.", "cat -3 0 hop|hare -12 0 hop|moon 7 11 glow|wave 9 0 bob",
                "Спасли, сказал кот. Конечно спасли, согласился заяц.", "cat -1 0 talk <|hare -10 0 talk|moon 8 11 still*",
                "С той ночи луна светит коту в окошко: помнит, кто её выручал.", "cat 1 0 sleep|house -10 0 still|moon 9 11 glow"),
            T("Дом черепахи", "turtle",
                "Черепаха спрашивала у всех, какой ей построить дом.", "turtle 0 0 talk|tree:90 -12 0 still",
                "С глубокой берлогой, сказал медведь. С тремя выходами, сказал заяц.", "turtle 0 0 still|bear 11 0 talk|hare -11 0 talk",
                "У самой воды, сказал краб. Повыше, сказала сова.", "turtle 0 0 still|crab 11 0 talk|owl -11 7 talk",
                "Думала черепаха сто лет и построила маленький, зато свой.", "turtle 0 0 sleep",
                "Пришли гости: тесно! Пришлось всем сесть вокруг.", "turtle 0 0 still|bear 11 0 hop|hare -11 0 hop|owl -2 10 shake*",
                "Так и вышло, что у её домика самое весёлое место в лесу.", "turtle 0 0 talk|bear 10 0 hop|hare -10 0 hop|owl:80 0 10 hop|tree 15 0 still"),
            T("Медведь и эхо", "bear",
                "Крикнул медведь в горах: кто там? И горы ответили: кто там?", "bear -8 0 talk|mountain 7 0 still",
                "Это я, медведь! И горы снова: медведь! Обрадовался он: родня нашлась.", "bear -8 0 hop|mountain 7 0 shake*",
                "Стал он каждый день носить в горы мёд, родне к чаю.", "bear -3 0 still|honey:90 7 0 hop|mountain 9 0 still",
                "А мёд съедал заяц, и под конец стало ему совестно.", "hare -2 0 shake|honey:90 6 0 still|mountain 9 0 still",
                "Вышел он и сказал: это просто эхо, а мёд ел я. Прости.", "hare 3 0 talk <|bear -9 0 still|honey:90 10 0 still",
                "Засмеялся медведь: приходи к чаю! И горы ответили: к чаю!", "bear -9 0 talk|hare 8 0 hop|honey 0 0 hop|mountain:90 4 0 shake*"),
            T("Краб-часовщик", "crab",
                "Раньше море приходило на берег когда вздумается и мочило всем лапы.", "wave 2 0 dive|cat -9 2 hop|hare 9 2 hop*",
                "Надоело это крабу. Сел он на камень и стал считать.", "crab 0 4 talk|mountain:45 0 0 still|wave 0 0 still",
                "Щёлкнет левой клешнёй: отлив. Щёлкнет правой: прилив.", "wave 0 0 dive|crab 0 4 shake|mountain:45 0 0 still",
                "Море заслушалось и пошло под его счёт, туда и обратно.", "wave 0 0 bob|crab 0 5 bob|boat:60 -10 1 bob",
                "Луна посмотрела сверху и тоже стала ходить по часам.", "wave 0 0 bob|crab -7 5 bob|moon:90 9 11 bob",
                "Если краб машет вам клешнёй, не мешайте: он заводит море.", "crab 0 1 hop*"),
            T("Звезда в фонаре", "star",
                "Упала на берег маленькая звезда и от испуга погасла.", "star 0 0 fall|wave 8 0 bob",
                "Нашла её девочка, завернула в платок и принесла домой.", "girl -4 0 hop|star:80 5 2 still|house 12 0 still",
                "Дедушка смастерил для звезды фонарь, чтобы не дуло.", "grandad -8 0 talk|lantern 2 0 still|girl:90 11 0 still <",
                "Звезда отогрелась и засияла так, что проснулась вся деревня.", "lantern 0 0 glow|star 0 9 glow|cat -11 0 hop|house 12 0 still*",
                "Но ей хотелось на небо. Девочка открыла дверцу и помахала.", "girl -8 0 hop|lantern 2 0 still|star:90 9 15 glow",
                "С тех пор одна звезда всегда подмигивает: говорит спасибо.", "girl -4 0 still|grandad 5 0 still|star 12 15 glow|moon:70 -12 12 still"),
            T("Учёная сова", "owl",
                "Сова не знала ни одной сказки и очень этого стеснялась.", "owl 0 0 still|tree 10 0 still",
                "Как-то ночью она прилетела ко двору и стала слушать с крыши.", "owl:80 -4 10 bob|house -4 0 still|moon 10 10 still",
                "Услышала про кита, услышала про лису и про луну.", "owl 0 0 still|whale:60 -11 11 bob|fox:60 11 10 hop <|moon:50 0 14 glow",
                "Вернулась в лес и всё рассказала зайцам.", "owl -6 3 talk|hare 5 0 hop <|hare:80 12 0 hop <|tree -12 0 still",
                "А что было дальше, спросили зайцы. Сова важно сказала: уу.", "owl -6 3 shake|hare 5 0 talk <|hare:80 12 0 talk <*",
                "Теперь все думают, что она знает продолжение.", "owl 0 9 sleep|tree 0 0 still|hare -10 0 still|hare:80 10 0 still <"),
            T("Дед и золотая рыбка", "goldfish",
                "Поймал дед золотую рыбку. Отпусти, просит, любое желание исполню.", "grandad -8 0 still|goldfish 5 5 talk <|wave 7 0 bob",
                "Да всё у меня есть, сказал дед. Ну хоть сказку расскажи.", "grandad -8 0 talk|goldfish 5 5 shake <|wave 7 0 bob*",
                "Рыбка рассказывала до самого утра, и дед её отпустил.", "grandad -8 0 sleep|goldfish 4 5 talk <|wave 7 0 bob|moon:70 11 12 still",
                "А вечером она приплыла сама: вспомнила ещё одну.", "grandad -8 0 hop|goldfish 5 4 hop <|wave 7 0 bob*",
                "С тех пор дед ходит к морю без удочки.", "grandad -1 0 hop|wave 10 0 bob|tree:90 -13 0 still",
                "А соседи удивляются: с кем это он там смеётся?", "girl -12 0 talk|cat -5 0 still|grandad 5 0 hop|goldfish:80 12 4 hop <|wave 12 0 bob*"),
            T("Облако-трусишка", "cloud",
                "Одно облако боялось высоты и ползало у самой земли.", "cloud 0 0 shake|tree -12 0 still",
                "Лиса приняла его за овечку, понюхала и чихнула.", "fox -6 0 shake|cloud 7 0 shake*",
                "Пойдём на гору, сказал медведь. Только вниз не смотри.", "bear -8 0 talk|cloud:90 1 0 still|mountain 11 0 still",
                "Облако зажмурилось и поползло за ним, шаг за шагом.", "bear:80 6 6 hop|cloud:80 -5 3 bob|mountain 5 0 still",
                "Открыло глаза, а внизу весь остров, маленький, как пирог.", "cloud 0 12 glow|mountain:45 -4 0 still|house:35 7 0 still|tree:40 12 0 still",
                "Теперь оно спускается вниз туманом, но только в гости.", "cloud 2 7 bob|house -7 0 still|cat 4 0 hop|tree 13 0 still")
        };

        // how long a line stays: as long as it takes to read it aloud
        public static double Lasts(Line l) => 2.0 + l.Text.Length * .062;
        public static double Lasts(Tale t) { double s = 0; foreach (var l in t.Lines) s += Lasts(l); return s; }

        // the ones the player has heard to the end, a bit for each
        public sealed class Heard
        {
            public long Bits; public int Count { get { int n = 0; for (int k = 0; k < ALL.Length; k++) if (Has(k)) n++; return n; } }
            public bool Has(int k) => (Bits >> k & 1) != 0;
            public bool Note(int k) { if (k < 0 || k >= ALL.Length || Has(k)) return false; Bits |= 1L << k; return true; }
            public string Saved => Bits.ToString(); public static Heard From(string s) => new Heard { Bits = long.TryParse(s, out long b) && b > 0 ? b & (1L << ALL.Length) - 1 : 0 };
            // the one after this that has not been heard, else just the next
            public int Next(int after) { for (int k = 1; k <= ALL.Length; k++) { int q = ((after + k) % ALL.Length + ALL.Length) % ALL.Length; if (!Has(q)) return q; } return ((after + 1) % ALL.Length + ALL.Length) % ALL.Length; }
        }
    }

    // the figures over the screen: where each of them is, from one line to the next
    public sealed class Playlet
    {
        public const double RISES = .45, LOW = .30, DEEP = .0165, PACE = .17;      // how long a figure takes to come up; how far it goes down; how far one stands behind the other; how fast it goes
        public sealed class Doll { public int Kind, Nth, Lane; public double X, Y, Size = 1, Up, Yaw, Tilt, Hop, T, Grown = 1; public Fables.Cast Now; }
        public readonly List<Doll> Dolls = new List<Doll>(); public Fables.Tale Tale { get; private set; } public int Line { get; private set; } = -1; public double T, Bows = -1; public bool Reduced;
        public bool Over => Tale != null && Line >= Tale.Lines.Length; public Fables.Line Now => Tale != null && Line >= 0 && Line < Tale.Lines.Length ? Tale.Lines[Line] : null; public double Left => Now == null ? 0 : Math.Max(0, Fables.Lasts(Now) - T);

        public void Begin(Fables.Tale tale) { Tale = tale; Line = -1; T = 0; Bows = -1; foreach (var d in Dolls) d.Now = null; }
        public void End() { Tale = null; Line = -1; Bows = -1; foreach (var d in Dolls) d.Now = null; }
        public void Step()
        {
            if (Tale == null || Over) return; Line++; T = 0; foreach (var d in Dolls) d.Now = null; if (Over) { Bows = 0; return; }
            var who = Tale.Lines[Line].Who; for (int k = 0; k < who.Length; k++)
            {
                var c = who[k]; var d = Dolls.Find(q => q.Kind == c.Kind && q.Nth == c.Nth); if (d == null) Dolls.Add(d = new Doll { Kind = c.Kind, Nth = c.Nth, X = c.X, Y = c.Y, Size = c.Size, Yaw = c.Left ? Math.PI : 0 }); else if (d.Up <= 0) { d.X = c.X; d.Y = c.Y; d.Size = c.Size; d.Yaw = c.Left ? Math.PI : 0; }
                d.Now = c; d.T = -.12 * k; d.Lane = k;
            }
        }
        // whoever is there at the end bows
        void Ends() { var last = Tale.Lines[Tale.Lines.Length - 1].Who; foreach (var d in Dolls) d.Now = Bows < 3.2 ? Array.Find(last, c => c.Kind == d.Kind && c.Nth == d.Nth) : null; }
        public void Update(double dt)
        {
            T += dt; if (Over && Bows >= 0) { Bows += dt; Ends(); }
            for (int k = Dolls.Count - 1; k >= 0; k--)
            {
                var d = Dolls[k]; var c = d.Now; d.T += dt; double to = c != null && d.T > 0 ? 1 : 0; d.Up = to > d.Up ? Math.Min(1, d.Up + dt / RISES) : Math.Max(0, d.Up - dt / (RISES * .8)); if (c == null) { if (d.Up <= 0) Dolls.RemoveAt(k); d.Hop *= Math.Exp(-dt * 8); d.Tilt *= Math.Exp(-dt * 8); continue; }
                double dx = c.X - d.X, go = Math.Sign(dx) * Math.Min(Math.Abs(dx), PACE * dt); bool goes = Math.Abs(dx) > .004; d.X += go; d.Y += (c.Y - d.Y) * Math.Min(1, dt * 3.2); d.Size += (c.Size - d.Size) * Math.Min(1, dt * 3);
                double face = c.Left ? Math.PI : 0; d.Yaw += (face - d.Yaw) * Math.Min(1, dt * 5); double t = Math.Max(0, d.T), ph = d.Kind * 1.7 + d.Nth * 2.3, hop = 0, tilt = 0, yaw = 0, big = 1;
                if (!Reduced) switch (Bows >= 0 ? "bow" : c.Does)
                {
                    case "bow": { double b = Bows % 1.6; tilt = -.42 * Math.Sin(Math.PI * Math.Min(1, b / 1.1)) * (Math.Cos(d.Yaw) < 0 ? -1 : 1); break; }
                    case "bob": hop = .0070 * Math.Sin(t * 2.1 + ph); tilt = .07 * Math.Sin(t * 1.5 + ph); break;
                    case "hop": hop = .026 * Math.Abs(Math.Sin(t * 5.2 + ph)); tilt = .10 * Math.Sin(t * 5.2 + ph); break;
                    case "talk": tilt = .15 * Math.Sin(t * 7.5) * (.55 + .45 * Math.Sin(t * 1.9 + ph)); hop = .006 * Math.Abs(Math.Sin(t * 7.5)); break;
                    case "sleep": tilt = -.12 + .035 * Math.Sin(t * 1.3); hop = .003 * Math.Sin(t * 1.3); break;
                    case "shake": tilt = .09 * Math.Sin(t * 19) * (.5 + .5 * Math.Sin(t * 2.3)); break;
                    case "spin": yaw = 2 * Math.PI * Math.Min(1, t / 1.2); break;
                    case "fall": { double f = Math.Min(1, t / .55); hop = .17 * Math.Min(1, t / .22) * (1 - f * f) + (t > .55 ? .030 * Math.Abs(Math.Sin((t - .55) * 7)) * Math.Exp(-(t - .55) * 2.6) : 0); tilt = 1.35 * Math.Min(1, Math.Max(0, (t - .25) / .45)) * (1 - Math.Min(1, Math.Max(0, (t - 3.0) / .7))) * (d.Nth % 2 == 0 ? 1 : -1); break; }
                    case "glow": big = 1 + .07 * Math.Sin(t * 3.4 + ph); hop = .005 * Math.Sin(t * 1.7); break;
                    case "dive": hop = -.040 * Math.Max(0, Math.Sin(t * 1.5)); tilt = .05 * Math.Sin(t * 1.5); break;
                }
                if (goes && hop < .020 && !Reduced) { hop = Math.Max(hop, .016 * Math.Abs(Math.Sin(t * 9))); tilt += -.10 * Math.Sign(dx); } double k1 = Math.Min(1, dt * 14); d.Hop += (hop - d.Hop) * k1; d.Tilt += (tilt - d.Tilt) * k1; d.Grown += (big - d.Grown) * k1; Spun(d, yaw);
            }
        }
        static void Spun(Doll d, double yaw) { if (yaw > 0) d.Yaw = (d.Now.Left ? Math.PI : 0) + yaw; }
        // over the screen's edge: 0 when it stands there, far below when it is away
        public static double High(Doll d) { double u = d.Up * d.Up * (3 - 2 * d.Up); return d.Y * u - LOW * (1 - u) + d.Hop * u; }
        // the liveliest on the left or on the right, for the teller's hands
        public Doll Hand(int which) { Doll best = null; double most = -99; foreach (var d in Dolls) { if (d.Now == null || d.Up < .5 || which == 0 != d.X < .01) continue; double rank = (d.Now.Does is "still" or "sleep" ? 0 : 10) - d.Lane; if (rank > most) { most = rank; best = d; } } return best; }
    }
}
