// Step U1283: the folder with the player's own pictures (Core/Watercolour), those still on the table (one of each drawing), and on which easels they stand. What a neighbour says about a picture comes from its colours.
using System;
using System.Collections.Generic;
using System.Text;

namespace TerraMir.Core
{
    public sealed class Artbook
    {
        public const int MOST = 12;      // pictures in the folder
        public sealed class Picture { public int Id, Sheet, Day, Cell = -1; public string Deeds = ""; }      // Day: as Daycard counts them; Cell: the easel where it stands, −1: in the folder

        public readonly List<Picture> All = new List<Picture>(); public readonly SortedDictionary<int, string> Drafts = new SortedDictionary<int, string>(); public int Painted; public long Sheets;      // Painted: how many pictures were finished; Sheets: a bit for each drawing that was
        int next = 1;
        // for the shelf «Ваши картины» (Core/Curios)
        public static readonly string[] ABOUT = { "Он смотрит в окно с утра и знает, кто первым вышел за хлебом", "На этой скале всегда горит огонь: вдруг кто-то ещё в пути", "Ветер в спину, дельфин рядом, и никто никуда не спешит", "Дым из трубы означает одно: пирог почти готов", "Цветы с луга, кувшин с рынка, яблоки прямо из сада", "Полосатая рыба уверена, что риф построили для неё", "Она присела на минуту и осталась на картине навсегда", "Старшая учит младшую не спать. Младшая уже почти спит", "Ветер мелет муку, подсолнухи следят, чтобы солнце не отставало", "Сидит тихо, чтобы вы успели дорисовать хвост", "С такой высоты видно, где заканчивается река", "Чистый лист, на котором теперь живёт ваша выдумка" };

        public bool Full => All.Count - Given >= MOST;
        // step U1284: what hangs in a neighbour's house (Core/Artgift) takes no room in the folder; Cell says so
        public const int GIVEN = -2; public int Given { get { int n = 0; foreach (var p in All) if (p.Cell == GIVEN) n++; return n; } }
        static readonly string[] THANKS = { "Это нам? Повесим на самое видное место!", "Своими руками? Вот это подарок!", "Теперь в доме стало светлее. Спасибо!", "Будем смотреть на неё каждый день", "Гости точно спросят, кто художник!" };
        public static string Thanks(int which) => THANKS[(which & 0x7fffffff) % THANKS.Length];
        public int Kinds { get { int n = 0; for (int k = 0; k < Sketches.N; k++) if (Done(k)) n++; return n; } }
        public bool Done(int sheet) => (Sheets >> sheet & 1) != 0;
        public Picture Of(int id) { foreach (var p in All) if (p.Id == id) return p; return null; }
        public Picture At(int cell) { foreach (var p in All) if (p.Cell == cell) return p; return null; }
        // the latest picture of this drawing, or none
        public Picture Last(int sheet) { for (int k = All.Count - 1; k >= 0; k--) if (All[k].Sheet == sheet) return All[k]; return null; }
        public static string Name(int sheet) => sheet == Sketches.EMPTY ? "Своя картина" : Sketches.NAMES[sheet];

        public void Keep(int sheet, string deeds) { if (string.IsNullOrEmpty(deeds)) Drafts.Remove(sheet); else Drafts[sheet] = deeds; }
        // the picture is ready and goes into the folder; null: there is no room
        public Picture Finish(int sheet, string deeds, int day)
        {
            if (Full || string.IsNullOrEmpty(deeds)) return null; var p = new Picture { Id = next++, Sheet = sheet, Day = day, Deeds = deeds }; All.Add(p); Painted++; Sheets |= 1L << sheet; Drafts.Remove(sheet); return p;
        }
        public void Away(Picture p) => All.Remove(p);
        // on the easel of this cell; what stood there goes back into the folder
        public void Stand(Picture p, int cell) { foreach (var o in All) if (o.Cell == cell) o.Cell = -1; p.Cell = cell; }
        public void Down(Picture p) => p.Cell = -1;
        // easels and houses that are gone; true: something has changed
        public bool Sorted(Func<int, bool> easel, Func<int, bool> house = null) { bool any = false; foreach (var p in All) if (p.Cell >= 0 && !easel(p.Cell) || p.Cell == GIVEN && house != null && !house(p.Id)) { p.Cell = -1; any = true; } return any; }

        public string Saved
        {
            get { var s = new StringBuilder(); s.Append("1~").Append(next).Append('~').Append(Painted).Append('~').Append(Sheets).Append('~'); foreach (var d in Drafts) s.Append(d.Key).Append('.').Append(d.Value).Append(','); foreach (var p in All) s.Append('~').Append(p.Id).Append('.').Append(p.Sheet).Append('.').Append(p.Day).Append('.').Append(p.Cell).Append('.').Append(p.Deeds); return s.ToString(); }
        }
        public static Artbook Read(string saved)
        {
            var b = new Artbook(); if (string.IsNullOrEmpty(saved)) return b; var q = saved.Split('~'); if (q.Length < 5 || q[0] != "1") return b; int.TryParse(q[1], out b.next); int.TryParse(q[2], out b.Painted); long.TryParse(q[3], out b.Sheets); foreach (string one in q[4].Split(',')) { var d = one.Split('.'); if (d.Length == 2 && Sheet(d[0], out int on) && d[1] != "") b.Drafts[on] = d[1]; }
            for (int k = 5; k < q.Length && b.All.Count < 2 * MOST; k++) { var p = q[k].Split('.'); if (p.Length != 5 || !int.TryParse(p[0], out int id) || !Sheet(p[1], out int sheet) || !int.TryParse(p[2], out int day) || !int.TryParse(p[3], out int cell)) continue; b.All.Add(new Picture { Id = id, Sheet = sheet, Day = day, Cell = cell, Deeds = p[4] }); b.next = Math.Max(b.next, id + 1); } return b;
        }
        static bool Sheet(string s, out int k) => int.TryParse(s, out k) && k >= 0 && k < Sketches.N;

        // what a neighbour says: `most` as Watercolour.Most gives it
        public static string Says(List<int> most, int sheet, int seed)
        {
            string One(params string[] of) => of[(seed & 0x7fffffff) % of.Length]; if (most.Count == 0) return "Здесь столько света и воздуха!"; if (sheet == Sketches.EMPTY && seed % 2 == 0) return One("Такой картины нет больше ни у кого!", "Сразу видно: это придумано здесь, на острове"); if (most.Count >= 9 && seed % 3 == 0) return "Кажется, в дело пошла вся коробка красок!"; if (most.Count <= 2) return "Всего пара красок, а как живо вышло!";
            switch (most[0])
            {
                case Sketches.OCHRE: case Sketches.LEMON: case Sketches.ORANGE: case Sketches.PEACH: return One("Сколько солнца! Рядом с ней теплее", "Смотрю на неё, и настроение сразу летнее");
                case Sketches.SCARLET: case Sketches.ROSE: return One("Какая яркая! Её издалека видно", "Вот это смелые краски! Глаз не отвести");
                case Sketches.VIOLET: return One("Тихая, как вечер у воды", "В ней есть какая-то тайна");
                case Sketches.MARINE: case Sketches.AZURE: case Sketches.TEAL: return One("Смотрю, и будто ветер с моря", "Как легко дышится рядом с этой синевой!");
                case Sketches.GRASS: case Sketches.PINEGREEN: return One("Пахнет травой после дождя!", "Какая свежая зелень! Так и тянет на прогулку");
                default: return One("Спокойная и добрая, хочется рассматривать", "Как на старых картинах в музее!");
            }
        }
    }
}
