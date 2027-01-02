// Step U1275: a cat is stroked (scene: Core/Pusslife, models: Core/Pussware, Runtime/PussPanel). First it wants to smell the hand; then the finger strokes it, slowly. What it thinks of it depends on where: every cat of the village has one
// place it loves most, which one finds out, and the paws and the tail are its own business. When it is quite content it purrs, shuts its eyes and treads with its paws, and from then on it is a friend and may wear a collar.
// Catbook: how good a friend each of the six is, what it loves, its collar. No rewards besides.
using System;
using System.Collections.Generic;
using System.Globalization;

namespace TerraMir.Core
{
    public sealed class Purring
    {
        public const int CATS = Herds.PUSSES, BROW = 0, EAR = 1, CHEEK = 2, CHIN = 3, CHEST = 4, BACK = 5, PAWS = 6, TAIL = 7, NOSE = 8, SPOTS = 9; public const double QUICK = .62, FULL = 2.2;      // so quick (lengths of a model a second) is too quick; so much stroking, all of it liked as any other place, makes it content
        public static readonly int[] LOVES = { CHIN, EAR, BACK, CHEEK, BROW, CHEST };      // the cats in the order of their coats: ginger, grey, black, white, brown, cream
        static readonly string[] WHERE = { "лобик", "за ушком", "щёчку", "подбородок", "грудку", "спинку", "лапки", "хвост", "нос" }, SCRATCH = { "гладят лобик", "чешут за ушком", "гладят щёчку", "чешут подбородок", "гладят грудку", "гладят спинку" };
        public static readonly string[] ABOUT = { "Встаёт раньше всех и первым делом просит завтрак.", "Ходит бесшумно и всегда оказывается рядом.", "Днём спит на тёплом крыльце, вечером гуляет по крышам.", "Весь день лежит на дорожке и остаётся белоснежной.", "Точно знает, у кого сегодня пекут пироги.", "Засыпает на любых коленях." };
        public static string Loves(int cat) => SCRATCH[LOVES[cat % CATS]]; public static string Where(int spot) => WHERE[spot];

        public readonly int Cat; public string St { get; private set; } = "smell"; public double T { get; private set; } public double Mood { get; private set; } public int Spot { get; private set; } = -1;      // smell → stroke → done; Spot: where the hand is just now, −1: nowhere
        public bool Known; public double Smelt { get; private set; } public double Cross { get; private set; } public double Idle { get; private set; } public double Warm { get; private set; }      // Known: its favourite place is known; Smelt: how far it has smelt the hand; Cross: how much it minds, 1 … 0; Warm: how much it likes what is done just now
        public Action Knows, Found, Minds, Done; readonly double[] fed = new double[SPOTS]; double love, quick, sorry; string why = "";
        public Purring(int cat, bool known) { Cat = ((cat % CATS) + CATS) % CATS; Known = known; }
        void Turn(string st) { St = st; T = 0; }

        // the hand has gone so far over this place in so long a time; spot −1: it is not on the cat. True: it may stroke there
        public bool Stroke(int spot, double way, double dt)
        {
            Spot = spot; if (spot < 0) return false; Idle = 0; double speed = way / Math.Max(.004, dt); if (St == "smell") { if (spot == NOSE || spot == CHIN || spot == CHEEK) Smelt = Math.Min(1, Smelt + dt * .75 + way); else if (way > .004) Mind("Сначала пусть понюхает вашу руку"); return false; }
            quick += (speed - quick) * Math.Min(1, way * 30 + .05); if (quick > QUICK && way > .002) { Mind("Помедленнее: ладонь должна скользить"); return false; } if (spot == PAWS || spot == TAIL) { if (way > .002) Mind(spot == PAWS ? "Лапки лучше не трогать" : "Хвост кошка никому не даёт"); return false; }
            bool best = spot == LOVES[Cat]; double like = best ? 2.3 : spot == NOSE ? .2 : 1 / (1 + Math.Pow(fed[spot] / .55, 2)); fed[spot] += way; for (int k = 0; k < SPOTS; k++) if (k != spot) fed[k] = Math.Max(0, fed[k] - way * .35); Warm = Math.Min(1, Warm + way * 9 * like); Mood = Math.Min(1, Mood + way * like / FULL); if (best && !Known && (love += way) > .16) { Known = true; Found?.Invoke(); }
            if (St == "stroke" && Mood >= 1) { Turn("done"); Done?.Invoke(); } return true;
        }
        void Mind(string say) { if (sorry > 0) return; sorry = 1.6; why = say; Cross = 1; Mood = Math.Max(0, Mood - .05); Warm = 0; Minds?.Invoke(); }
        // a tap of the hand that is taken away
        public void Lift() { Spot = -1; quick = 0; }
        public void Update(double dt)
        {
            T += dt; Idle += dt; sorry = Math.Max(0, sorry - dt); Cross = Math.Max(0, Cross - dt / 1.1); Warm = Math.Max(0, Warm - dt * .55); if (St == "smell" && Smelt >= 1) { Smelt = 1; if (T > .6) { Turn("stroke"); Knows?.Invoke(); } } else if (St == "smell" && Spot < 0) Smelt = Math.Max(0, Smelt - dt * .1); if (St == "stroke" && Idle > 4) Mood = Math.Max(0, Mood - dt * .012);
        }
        public double Purr => St == "smell" ? 0 : St == "done" ? .75 + .25 * Warm : TerraMath.Clamp((Mood - .10) * 1.3, 0, 1) * (.55 + .45 * Warm); public bool Hints => St != "done" && Idle > 5; public double Share => Mood;
        // how far its eyes are shut: 0 wide open … 1 shut
        public double Shut => Cross > .1 ? .05 : St == "smell" ? .04 : Math.Min(1, .07 + .50 * Mood + .75 * Warm * (.3 + .7 * Mood));
        public string Tells(string name)
        {
            if (Cross > .02 && why != "") return why; if (St == "smell") return Smelt > 0 ? name + " нюхает вашу руку" : "Поднесите палец к носу: пусть понюхает"; if (St == "done") return name + " мурлычет и топчется лапками"; if (Spot >= 0 && Spot < PAWS) return Spot == LOVES[Cat] && Known ? "Вот так хорошо! " + Cap(WHERE[Spot]) + (Spot == EAR ? "" : " можно ещё") : fed[Spot] > .5 ? "Здесь уже хватит, погладьте в другом месте" : Mood < .3 ? "Мурлычет тихонько" : Mood < .7 ? "Мурлычет всё громче" : "Ещё немного!";
            return Known ? "Любит, когда " + SCRATCH[LOVES[Cat]] : Mood < .05 ? "Гладьте медленно: лобик, щёчки, спинку" : "Где приятнее всего? Попробуйте разные места";
        }
        static string Cap(string s) => char.ToUpperInvariant(s[0]) + s.Substring(1);
    }

    // what the player knows of each cat: PlayerPrefs TerraMir.Cats
    public sealed class Catbook
    {
        public const int MOST = 5, DYES = 8, CHARMS = 4; public const long REST = 3600; public static readonly int[] DYE = { 0xc8362e, 0xe58a1f, 0xf0c537, 0x4f9a45, 0x1f8f8d, 0x3d6fc4, 0x8657b8, 0xe3779b }; public static readonly string[] CHARM = { "Бубенчик", "Бантик", "Рыбка", "Сердечко" };      // hearts; so many seconds lie between two of them
        public sealed class Friend { public int Hearts, Dye = -1, Charm; public long Last; public bool Known; } public readonly Friend[] Of = new Friend[Purring.CATS]; public Catbook() { for (int k = 0; k < Of.Length; k++) Of[k] = new Friend(); }
        public int Friends { get { int n = 0; foreach (var f in Of) if (f.Hearts > 0) n++; return n; } }
        // it was stroked until it purred: true: one more heart
        public bool Add(int cat, long now) { var f = Of[cat]; if (f.Hearts >= MOST || f.Hearts > 0 && now - f.Last < REST && now >= f.Last) return false; f.Hearts++; f.Last = now; return true; }
        public string Saved { get { var all = new List<string>(); foreach (var f in Of) all.Add(string.Join(".", f.Hearts, f.Last.ToString(CultureInfo.InvariantCulture), f.Known ? 1 : 0, f.Dye + 1, f.Charm)); return string.Join("/", all); } }
        public static Catbook Read(string s)
        {
            var b = new Catbook(); if (string.IsNullOrEmpty(s)) return b; var all = s.Split('/'); for (int k = 0; k < all.Length && k < b.Of.Length; k++) { var q = all[k].Split('.'); if (q.Length < 5 || !int.TryParse(q[0], out int hearts) || !long.TryParse(q[1], NumberStyles.None, CultureInfo.InvariantCulture, out long last) || !int.TryParse(q[3], out int dye) || !int.TryParse(q[4], out int charm)) continue; var f = b.Of[k]; f.Hearts = Math.Max(0, Math.Min(MOST, hearts)); f.Last = last; f.Known = q[2] == "1"; f.Dye = f.Hearts > 0 && dye > 0 && dye <= DYES ? dye - 1 : -1; f.Charm = charm >= 0 && charm < CHARMS ? charm : 0; } return b;
        }
    }
}
