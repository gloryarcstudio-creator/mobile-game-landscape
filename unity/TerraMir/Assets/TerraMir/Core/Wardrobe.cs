// Step U854: a resident or a child can be given another name, other hair, clothes and colours («Имя и наряд» on their card, Runtime/WardrobePanel). Who has been given
// nothing looks and is called as before (Figure.Of, Folk.Name, Doings.KID_NM). There is one settlement at a time, so there is one wardrobe; it is saved with the game.
using System;
using System.Collections.Generic;
using System.Text;

namespace TerraMir.Core
{
    // what one person has been given; Name null: their own name; Hair −1: their own look, else all of it is given
    [Serializable] public sealed class Suit { public int k; public bool kid; public string nm; public int hair = -1, tint, skin, garb, cloth; public string scarf, crown; }      // scarf: one that the player has dyed (Knotdye.Saved; step U1253); crown: a wreath that the player has woven (Garland.Saved; step U1289)

    public static class Wardrobe
    {
        public const int NAME_MAX = 14;
        public static readonly string[] HAIR_NAMES = { "Короткие волосы", "Борода", "Седая борода", "Длинные волосы", "Пучок", "Косички", "Платок", "Соломенная шляпа", "Шляпа с лентой", "Венок из цветов", "Картуз" };
        public static readonly string[] GARB_NAMES = { "Рубаха с кушаком", "Рубаха и жилет", "Брюки на подтяжках", "Рубаха с платком", "Платье с фартуком", "Платье и шаль", "Сарафан", "Платье с нагрудником" };
        static readonly int[] HAIRS = { 0, FigureShape.BEARD, FigureShape.BALD, FigureShape.LONG, FigureShape.BUN, FigureShape.PLAITS, FigureShape.KERCHIEF, FigureShape.HAT, FigureShape.SUNHAT, FigureShape.WREATH, FigureShape.CAP }, KID_HAIRS = { 0, FigureShape.LONG, FigureShape.BUN, FigureShape.PLAITS, FigureShape.KERCHIEF, FigureShape.HAT, FigureShape.SUNHAT, FigureShape.WREATH, FigureShape.CAP };
        // the colours to choose from: of the clothes, the hair, a kerchief, the skin
        public static readonly int[] CLOTHS = { 0xd9694f, 0xc7773a, 0xe0b24a, 0x6c8f3f, 0x4fa58c, 0x4f86c6, 0x7a5ea8, 0xd98fb3, 0xb23a48, 0x38507e, 0xefe6d2, 0x5b5048 };
        public static readonly int[] TINTS = { 0x2a1d16, 0x4a2e1c, 0x6b4a34, 0x8a5a2e, 0xa8481f, 0xc48a42, 0xd8ae5c, 0xc9c6c0 };
        public static readonly int[] KERCHIEFS = { 0xf4ecdc, 0xc9483a, 0xe9b93f, 0x6c8f3f, 0x4fa58c, 0x3f7fb0, 0x7a5ea8, 0xd98fb3, 0x5b5048 };
        public static readonly int[] SKINS = { 0xf6d6b4, 0xf0c9a0, 0xe3b184, 0xc99467, 0x9a6a45, 0x6f4a32 };

        static readonly Dictionary<int, Suit> own = new Dictionary<int, Suit>(); static int Key(int k, bool kid) => kid ? -1 - k : k;
        public static int Version { get; private set; }      // goes up with every change: pictures and figures made before are out of date
        public static int Count => own.Count;

        public static int[] HairsOf(bool kid) => kid ? KID_HAIRS : HAIRS;
        public static int[] TintsOf(int hair) => hair == FigureShape.KERCHIEF ? KERCHIEFS : TINTS;
        static Suit Find(int k, bool kid) => own.Count > 0 && own.TryGetValue(Key(k, kid), out var s) ? s : null;
        static Suit Make(int k, bool kid) { var s = Find(k, kid); if (s == null) own[Key(k, kid)] = s = new Suit { k = k, kid = kid }; return s; }
        static void Changed(Suit s) { if (s.nm == null && s.hair < 0 && string.IsNullOrEmpty(s.scarf) && string.IsNullOrEmpty(s.crown)) own.Remove(Key(s.k, s.kid)); Version++; }

        // ---- the name: null when none was given
        public static string NameOf(int k, bool kid) => Find(k, kid)?.nm;
        public static string Clean(string v)
        {
            var s = new StringBuilder(); bool gap = false;
            foreach (char c in v ?? "")
            {
                if (char.IsWhiteSpace(c)) { gap = true; continue; }
                if (char.IsControl(c) || c == '<' || c == '>') continue;
                if (gap && s.Length > 0) s.Append(' '); gap = false; s.Append(c);
            }
            string o = s.ToString(); return o.Length > NAME_MAX ? o.Substring(0, NAME_MAX).TrimEnd() : o;
        }
        // is the name another resident's (people: how many there are) or another child's
        public static bool Taken(int k, bool kid, string name, int people)
        {
            bool Same(string a) => string.Equals(a, name, StringComparison.OrdinalIgnoreCase);
            if (kid) { for (int q = 0; q < Kids.KID_N; q++) if (q != k && Same(Doings.KidName(q))) return true; return false; }
            for (int q = 0; q < people; q++) if (q != k && Same(Folk.Name(q))) return true; return false;
        }
        // gives the name; an empty one, or their own, takes the given one away. wish: what the residents ask for just now, it speaks of them by name
        public static void Rename(int k, bool kid, string name, Wish wish = null)
        {
            string was = kid ? Doings.KidName(k) : Folk.Name(k); name = Clean(name); var s = Make(k, kid); s.nm = null; if (name != "" && name != (kid ? Doings.KidName(k) : Folk.Name(k))) s.nm = name; Changed(s);
            string now = kid ? Doings.KidName(k) : Folk.Name(k); if (kid || wish == null || wish.who != was || now == was) return; wish.who = now; if (wish.t != null && wish.t.StartsWith(was + " ", StringComparison.Ordinal)) wish.t = now + wish.t.Substring(was.Length);
        }

        // ---- the look
        public static bool Dressed(int k, bool kid) => Find(k, kid) is Suit s && s.hair >= 0;
        public static bool Given(int k, bool kid) => Find(k, kid) is Suit s && (s.nm != null || s.hair >= 0);
        // step U1253: the player's scarf round their shoulders, null: none. It stays when the rest is taken back
        public static string Scarf(int k, bool kid) => Find(k, kid)?.scarf;
        public static void Tie(int k, bool kid, string scarf) { var c = Knotdye.From(scarf); var s = Make(k, kid); s.scarf = c != null && c.Set != 0 ? c.Saved : null; Changed(s); }
        // step U1289: the player's wreath on their head, over whatever hair there is, null: none. Whoever is having one woven just now wears neither the old one nor a hat
        public static string Crown(int k, bool kid) => Find(k, kid)?.crown;
        public static void Crown(int k, bool kid, string wreath) { var s = Make(k, kid); s.crown = Garland.From(wreath)?.Saved; Changed(s); }
        static int? bare; public static void Uncover(int k, bool kid) { bare = k < 0 ? (int?)null : Key(k, kid); } public static bool Bare(int k, bool kid) => bare.HasValue && bare.Value == Key(k, kid);
        // the look they were born with, with what they have been given over it
        public static Figure.Look Worn(int k, bool kid, Figure.Look born) => Find(k, kid) is Suit s && s.hair >= 0 ? Figure.Dressed(s.hair, s.tint, s.skin, s.garb, k) : born;
        public static int Cloth(int k, bool kid, int born) => Find(k, kid) is Suit s && s.hair >= 0 ? s.cloth : born;
        public static void Wear(int k, bool kid, int hair, int tint, int skin, int garb, int cloth)
        {
            var s = Make(k, kid); s.hair = Array.IndexOf(HairsOf(kid), hair) < 0 ? 0 : hair; s.tint = tint; s.skin = skin; s.garb = Math.Max(0, Math.Min(FigureShape.BODIES - 1, garb)); s.cloth = cloth; Changed(s);
        }
        // the name and the look they came with
        public static void Undo(int k, bool kid, Wish wish = null) { if (Find(k, kid) == null) return; Rename(k, kid, "", wish); if (Find(k, kid) is Suit s) { s.hair = -1; Changed(s); } }
        // other hair, clothes and colours by chance; the skin stays, and so does a dress or a shirt with trousers
        public static void Chance(int k, bool kid, Figure.Look now, Random luck)
        {
            int garb = now.Dress ? luck.Next(FigureShape.DRESS, FigureShape.BODIES) : luck.Next(FigureShape.DRESS), hair; var hairs = HairsOf(kid); do hair = hairs[luck.Next(hairs.Length)]; while (now.Dress ? hair < FigureShape.LONG || hair == FigureShape.CAP || hair == FigureShape.HAT : hair >= FigureShape.LONG && hair != FigureShape.CAP && hair != FigureShape.HAT);
            var tints = TintsOf(hair); Wear(k, kid, hair, tints[luck.Next(tints.Length)], now.Skin, garb, CLOTHS[luck.Next(CLOTHS.Length)]);
        }
        // the next (d = 1) or the one before (−1) of the hairs or the clothes, round and round
        public static int Turn(int[] all, int now, int d) { int at = Array.IndexOf(all, now); return all[((at < 0 ? 0 : at + d) + all.Length) % all.Length]; }
        // another colour for other hair: a kerchief is not grey as hair is, hair is not blue
        public static int Tint(int hair, int tint) { var all = TintsOf(hair); return Array.IndexOf(all, tint) >= 0 ? tint : Nearest(all, tint); }
        static int Nearest(int[] all, int c) { int best = all[0]; long far = long.MaxValue; foreach (int q in all) { long d = 0; for (int s = 0; s <= 16; s += 8) { long e = (q >> s & 255) - (c >> s & 255); d += e * e; } if (d < far) { far = d; best = q; } } return best; }

        // ---- the save
        public static void Clear() { if (own.Count > 0) Version++; own.Clear(); }
        public static Suit[] Save() { var o = new List<Suit>(own.Values); o.Sort((a, b) => Key(a.k, a.kid).CompareTo(Key(b.k, b.kid))); return o.ToArray(); }
        public static void Load(Suit[] from)
        {
            Clear(); if (from == null) return;
            foreach (var s in from)
            {
                if (s == null || s.k < 0 || s.kid && s.k >= Kids.KID_N) continue; string name = Clean(s.nm); var o = new Suit { k = s.k, kid = s.kid, nm = name == "" ? null : name };
                if (s.hair >= 0 && Array.IndexOf(HairsOf(s.kid), s.hair) >= 0 && s.garb >= 0 && s.garb < FigureShape.BODIES) { o.hair = s.hair; o.tint = s.tint & 0xffffff; o.skin = s.skin & 0xffffff; o.garb = s.garb; o.cloth = s.cloth & 0xffffff; }
                if (Knotdye.From(s.scarf) is Knotdye tied && tied.Set != 0) o.scarf = tied.Saved; o.crown = Garland.From(s.crown)?.Saved;
                if (o.nm != null || o.hair >= 0 || o.scarf != null || o.crown != null) own[Key(o.k, o.kid)] = o;
            }
            Version++;
        }
    }
}
