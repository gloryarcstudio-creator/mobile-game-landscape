// Step U1269: a stone from the quarry hides something (the scene: Core/Geodelife, the models: Core/Geodeware, the finger: Runtime/GeodePanel). A light vein runs round it; where the player touches the stone the neighbour sets the chisel and
// strikes. On the vein a piece of it cracks, beside it the stone only rings. When the crack has gone all the way over, the stone opens like a book.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Geode
    {
        public const int KINDS = 12, PARTS = Herds.GDPARTS; public const double BLOW = .52, HITS = .27, OPENS = 1.7, BRINGS = 1.5, NEAR = .047, REACH = 16;      // seconds: a blow, when it lands, the stone opens, another one is brought; so far beside the vein it still cracks; so many degrees of it at once
        public static readonly string[] NAMES = { "Аметист", "Агат", "Горный хрусталь", "Малахит", "Аммонит", "Папоротник", "Пирит", "Трилобит", "Яшма", "Родонит", "Древняя рыбка", "Целестин" };
        public static readonly string[] LINES =
        {
            "В пустоте камня выросли фиолетовые кристаллы", "Полосы ложились одна на другую, слой за слоем", "Такой прозрачный, что в старину из него точили линзы", "Зелёные кольца и завитки: так рос медный камень", "Раковина морского жителя, дальнего родственника кальмара", "Лист упал в ил миллионы лет назад и остался в камне",
            "Кубики вырастают сами, такими ровными. Их часто принимали за золото", "Он ползал по морскому дну задолго до динозавров", "Узор похож на закат над холмами, правда?", "Розовый камень с чёрными прожилками, как ветки в цвету", "Ил сохранил каждую косточку древней рыбки", "Небесный камень: так переводится его имя"
        };

        public readonly int Kind; public readonly double Yaw; public readonly bool[] Cracked = new bool[PARTS]; public int Count { get; private set; } public int Blows { get; private set; } public int Missed { get; private set; }      // Yaw: how the vein lies toward whoever looks; Missed: so many blows one after the other beside it
        public string St { get; private set; } public double T { get; private set; } public double Psi = 62, Off; public double Blow { get; private set; } = 9; bool struck = true; (double psi, double off)? next; double idle;      // bring, find, open, done; where the chisel stands: along the vein in degrees (0 the front, 90 the top), beside it; seconds since the mallet was raised
        public Action<bool, int> Struck; public Action Opens, Ready, Laid;      // a blow landed: on the vein or beside it, how many pieces cracked; the stone opens; it lies open; it lies on the block
        public Geode(int kind, double yaw, bool brought = false) { Kind = ((kind % KINDS) + KINDS) % KINDS; Yaw = yaw; St = brought ? "bring" : "find"; }
        public double Share => Count / (double)PARTS; public static double At(int k) => Herds.GDFROM + Herds.GDSTEP * (k + .5);
        public bool Hints => St == "find" && Blow >= BLOW && (Missed >= 2 || idle > 7);      // a gleam runs along the vein

        // the finger has touched the stone there; one blow may wait for the one before it
        public bool Strike(double psi, double off) { if (St != "find") return false; psi = Math.Max(-34, Math.Min(150, psi)); off = Math.Max(-Herds.GDWIDE, Math.Min(Herds.GDWIDE, off)); idle = 0; if (Blow < BLOW) { next = (psi, off); return true; } Set(psi, off); return true; }
        void Set(double psi, double off) { Psi = psi; Off = Math.Abs(off) <= NEAR ? 0 : off; Blow = 0; struck = false; next = null; }

        public void Update(double dt)
        {
            T += dt; if (St == "bring") { if (T >= BRINGS) { Turn("find"); Laid?.Invoke(); } return; } if (St == "open") { if (T >= OPENS) { Turn("done"); Ready?.Invoke(); } return; } if (St != "find") return; idle += dt; Blow += dt;
            if (!struck && Blow >= HITS) { struck = true; Blows++; int n = Off == 0 ? Cracks(Psi) : 0; if (Off == 0) Missed = 0; else Missed++; Struck?.Invoke(Off == 0, n); if (Count >= PARTS) next = null; } if (Blow < BLOW) return; if (Count >= PARTS) { Turn("open"); Opens?.Invoke(); return; } if (next is (double psi, double off)) Set(psi, off);
        }
        void Turn(string st) { St = st; T = 0; idle = 0; }
        // what cracks: the vein just there; where it has cracked already it goes on at the nearer end
        int Cracks(double psi)
        {
            int n = 0; for (int k = 0; k < PARTS; k++) if (!Cracked[k] && Math.Abs(At(k) - psi) <= REACH) { Cracked[k] = true; n++; } if (n == 0) { int best = -1; for (int k = 0; k < PARTS; k++) if (!Cracked[k] && (best < 0 || Math.Abs(At(k) - psi) < Math.Abs(At(best) - psi))) best = k; if (best >= 0) { Cracked[best] = true; n = 1; } }
            Count += n; if (PARTS - Count is > 0 and < 3) { for (int k = 0; k < PARTS; k++) if (!Cracked[k]) { Cracked[k] = true; n++; Count++; } } return n;      // the last bit gives way by itself
        }
        public string Tells()
        {
            switch (St)
            {
                case "bring": return "Новый камень! Что же в нём?"; case "open": return "Треснул! Открывается…"; case "done": return LINES[Kind];
                default: if (Missed > 0) { double side = Off * Math.Cos(Yaw); return "Камень звенит: мимо жилки. Она " + (side > 0 ? "левее" : "правее"); } return Blows == 0 ? "Найдите светлую жилку и коснитесь её: туда и ударим" : "Трещина идёт по жилке: " + (int)Math.Round(Share * 100) + "%";
            }
        }
        public string Title => St == "done" ? NAMES[Kind] : "Что внутри камня";
    }

    // what the player has found: how many of each
    public sealed class Geodebook
    {
        public readonly int[] Of = new int[Geode.KINDS]; public int Found { get { int n = 0; foreach (int k in Of) if (k > 0) n++; return n; } } public int Mask { get { int n = 0; for (int k = 0; k < Of.Length; k++) if (Of[k] > 0) n |= 1 << k; return n; } } public int Stones { get { int n = 0; foreach (int k in Of) n += k; return n; } }
        public string Saved => string.Join(".", Of); public static Geodebook Read(string s) { var b = new Geodebook(); if (string.IsNullOrEmpty(s)) return b; var all = s.Split('.'); for (int k = 0; k < all.Length && k < b.Of.Length; k++) if (int.TryParse(all[k], out int q)) b.Of[k] = Math.Max(0, q); return b; }
        public bool Add(int kind) => Of[kind]++ == 0;
        // step U1272: what the card says at the case with the stones in the cabinet of finds
        public string Tells() { var l = new List<string>(); for (int k = 0; k < Of.Length; k++) if (Of[k] > 0) l.Add(Geode.NAMES[k].ToLowerInvariant()); int n = l.Count; if (n == 0) return "Пока пусто. Сюда ложатся камни, которые вы открыли у каменоломни"; if (n > 4) { l.RemoveRange(0, n - 3); l[0] = "среди них " + l[0]; } return (n == Of.Length ? "Собраны все " + n : "Открыто " + n + " из " + Of.Length) + ": " + string.Join(", ", l) + (n == Of.Length ? "" : ". Остальные ждут у каменоломни"); }
        // what the next stone hides: one that was not found yet, later on now and then one that is known
        public int Next(Func<double> dice) { var fresh = new List<int>(); for (int k = 0; k < Of.Length; k++) if (Of[k] == 0) fresh.Add(k); bool old = fresh.Count == 0 || Found >= 4 && dice() < .3; return old ? Math.Min(Geode.KINDS - 1, (int)(dice() * Geode.KINDS)) : fresh[Math.Min(fresh.Count - 1, (int)(dice() * fresh.Count))]; }
    }
}
