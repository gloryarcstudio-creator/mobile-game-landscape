// Step U1248 (Core/Bankroom, Core/Bankers): what moves in the port bank that is looked into: the leaves of the safe and the coins behind them, the bags, the coins on the counter, the scales, the press with its mark, the marks in the
// tray and on the velvet, the boxes, the hand of the dial, the pig and the wooden coins; what the card says of each, the row of signs with the numbers, and the key that fetches the marks.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed partial class SiteView
    {
        // the marks as they are made, the bags, what is kept, the weights, the wooden coins; then what there is one of
        const int BANKMARK = 0, BANKBAG = BANKMARK + Rooms.MARKSTEPS + 1, BANKKEEP = BANKBAG + 3, BANKWEIGHT = BANKKEEP + Herds.KEEPS, BANKDISC = BANKWEIGHT + HouseLife.WEIGHTS, BANKSOLE = BANKDISC + Herds.BANKDISCS, BANKCOIN = BANKSOLE, BANKPAIR = BANKSOLE + 1, BANKLEAF = BANKSOLE + 2, BANKSCREW = BANKSOLE + 4, BANKBEAM = BANKSOLE + 5, BANKPAN = BANKSOLE + 6, BANKBOX = BANKSOLE + 7, BANKHAND = BANKSOLE + 8, BANKPIG = BANKSOLE + 9, BANKBRUSH = BANKSOLE + 10, BANKNOTE = BANKSOLE + 11, BANKQUILL = BANKSOLE + 12;
        static void Bankforms(System.Func<string, System.Action<Sculpt>, Sheet> make, List<Sheet> made)
        {
            void Many(string name, int n, System.Action<Sculpt, int> draw) { for (int k = 0; k < n; k++) { int kind = k; made.Add(make(name, m => draw(m, kind))); } } Many("Port mark", Rooms.MARKSTEPS + 1, Herds.Bankmark); Many("Bag of coins", 3, Herds.Bankbag); Many("Kept thing", Herds.KEEPS, Herds.Bankkeep); Many("Weight", HouseLife.WEIGHTS, Herds.Bankweight); Many("Wooden coin", Herds.BANKDISCS, Herds.Bankdisc);
            made.Add(make("Coin", Herds.Bankcoin)); made.Add(make("Stacks of coins", Herds.Bankpair)); made.Add(make("Leaf of the safe", m => Herds.Bankleaf(m, 1))); made.Add(make("Leaf of the safe", m => Herds.Bankleaf(m, -1))); made.Add(make("Screw of the press", Herds.Bankscrew)); made.Add(make("Beam of the scales", Herds.Bankbeam)); made.Add(make("Pan", Herds.Bankpan)); made.Add(make("Own box", Herds.Bankbox)); made.Add(make("Hand of the dial", Herds.Bankhand)); made.Add(make("Clay pig", Herds.Bankpig)); made.Add(make("Brush", Herds.Bankbrush)); made.Add(make("Receipt", Herds.Banknote)); made.Add(make("Quill", Herds.Storequill));
        }
        void Banks1(Inside o)
        {
            var home = View.AtHome != null && View.AtHome.P == o.P ? View.AtHome : null; var c = home?.Bank; if (o.Props == null || c == null) return; Vector3 P(double[] v) => LandView.ToWorld(v[0], v[1], v[2]); Vector3 At(double u, double y, double w) => LandView.ToWorld(u, y, w); const float DEG = Mathf.Rad2Deg; Quaternion Yawed(double a) => Quaternion.AngleAxis(-(float)a * DEG, Vector3.up); Quaternion Tipped(double a) => Quaternion.AngleAxis(-(float)a * DEG, Vector3.right);
            void Lay(int prop, Matrix4x4 at, bool casts = true) => Draws.One(o.Props[prop], o.At * at, o.Things, 0, null, 0, null, casts ? ShadowCastingMode.On : ShadowCastingMode.Off, true); void Put(int prop, Vector3 at, Quaternion turn, float size = 1, bool casts = true) => Lay(prop, Matrix4x4.TRS(at, turn, Vector3.one * size), casts); var flat = Quaternion.identity;
            // the safe: its leaves, and behind them as many stacks as there are coins
            double open = c.Opened * c.Opened * (3 - 2 * c.Opened) * 1.92; Put(BANKLEAF, At(Rooms.SAFEU - .1225, Rooms.LEAFY, Rooms.SAFEFRONT + .0020), Yawed(-open)); Put(BANKLEAF + 1, At(Rooms.SAFEU + .1225, Rooms.LEAFY, Rooms.SAFEFRONT + .0020), Yawed(open)); bool seen = c.Opened > .02;
            if (seen) { for (int k = 0; k < Rooms.PAIRS && k < c.Pile; k++) { float part = Mathf.Clamp01((float)(c.Pile - k)); Lay(BANKPAIR, Matrix4x4.TRS(P(Rooms.Pairspot(k)), Yawed(k % 2 * System.Math.PI + .2 * (k % 3)), new Vector3(1, Mathf.Max(.05f, part), 1))); } Put(BANKBAG, P(Rooms.Bagspot(0)), Yawed(.3), 1.15f); }
            foreach (var b in c.Goods)
            {
                float size = Mathf.Max(.03f, (float)b.Size); var at = At(b.U, b.Y, b.W); if (b.Dye == HouseLife.BAG) { if (seen || b.At != HouseLife.Rests.Shelf) Put(BANKBAG + b.Slot, at, Yawed(b.Rot), size); } else if (b.Dye == HouseLife.MARK) Put(BANKMARK + Rooms.MARKSTEPS, at, Yawed(b.Rot) * Tipped(-System.Math.PI / 2 * (1 - b.Up)), size); else if (b.Dye == HouseLife.KEEP) Put(BANKKEEP + b.Slot, at, Yawed(b.Rot), size, false); else Put(BANKNOTE, at, Yawed(b.Rot + System.Math.PI) * Tipped(.7), size, false);
            }
            for (int k = 0; k < HouseLife.COINS; k++) if (HouseLife.Coinspot(c, k) is double[] q) Put(BANKCOIN, P(q), Yawed(k * 1.9), 1, k % 2 == 0);
            // the scales with their weights
            { var s = Rooms.SCALESAT; Put(BANKBEAM, At(s[0], s[1] + Rooms.SCALEUP, s[2]), Quaternion.AngleAxis(-(float)c.Lean * DEG, Vector3.forward)); foreach (int e in new[] { -1, 1 }) Put(BANKPAN, P(HouseLife.Panspot(c, e)), flat); for (int k = 0; k < HouseLife.WEIGHTS; k++) Put(BANKWEIGHT + k, P(HouseLife.Weightspot(c, k)), flat, 1, false); }
            // the press and the piece on it
            { double k = HouseLife.Screwed(c); var p = Rooms.PRESSAT; Put(BANKSCREW, At(p[0], Rooms.SCREWUP - Rooms.SCREWFALL * k, p[1]), Yawed(HouseLife.Screwangle(k))); int piece = HouseLife.Pieced(c); if (piece >= 0) Put(BANKMARK + piece, At(p[0], Rooms.DIEY - .0008, p[1]), Yawed(-.9) * Tipped(-System.Math.PI / 2)); Put(BANKBRUSH, P(c.Brush.At), Yawed(c.Brush.Yaw) * Tipped(c.Brush.Pitch)); Put(BANKQUILL, P(c.Quill.At), Yawed(c.Quill.Yaw) * Tipped(c.Quill.Pitch)); }
            // the boxes that open, the dial
            for (int k = 0; k < Rooms.CELLROWS * Rooms.CELLCOLS; k++) if (Rooms.Cellopens(k)) { var q = Rooms.Cellspot(o.P, k); double d = k == c.Cell ? c.Drawer : 0; Put(BANKBOX, At(q[0] + .0520 * d * d * (3 - 2 * d), q[1], q[2]), flat); } Put(BANKHAND, At(-o.P.A + .0160, Rooms.DIALAT[1], Rooms.DIALAT[0]), Yawed(System.Math.PI / 2) * Quaternion.AngleAxis(-360 * (float)c.Part, Vector3.forward), 1, false);
            // the pig and its coin, the tower
            { var g = Rooms.PIGAT; float since = (float)c.Wobble, shake = since < 1.2f ? Mathf.Sin(since * 24) * 10 * Mathf.Exp(-4 * since) : 0; Put(BANKPIG, At(g[0], Rooms.PIGY, g[1]), Yawed(-.45) * Quaternion.AngleAxis(shake, Vector3.forward)); if (HouseLife.Pigcoin(c) is double[] q) Put(BANKCOIN, P(q), Yawed(-.45) * Quaternion.AngleAxis(90, Vector3.forward), 1, false); } for (int k = 0; k < HouseLife.DISCS; k++) Put(BANKDISC + k % Herds.BANKDISCS, P(HouseLife.Discspot(c, k)), Yawed(k * .8));
        }

        // the numbers that the bank shows: once a second what the settlement has
        float cashNext; internal int Cashleft { get; private set; }      // seconds until the next mark
        internal void Cash(HouseLife home, bool now = false)
        {
            if (home?.Bank == null || !now && Time.unscaledTime < cashNext) return; cashNext = Time.unscaledTime + 1; var town = View.Sites; long at = town.NowSeconds(); int ready = town.ReadySeals(at); const int EACH = Construction.SealInterval; int gone = town.BankSince <= 0 ? 0 : (int)(System.Math.Max(0, at - town.BankSince) % EACH); Cashleft = EACH - gone; home.Banked(town.Stock.Coins, town.Stock.Seals, ready, ready >= Rooms.TRAYED ? 1 : gone / (double)EACH);
        }
        internal static string Markword(int n) { int t = n % 100, o = n % 10; return t >= 11 && t <= 14 ? "марок" : o == 1 ? "марка" : o >= 2 && o <= 4 ? "марки" : "марок"; }
        public static readonly string[] BANKNAMES = { "Сейф", "Пресс для марок", "Лоток с марками", "Марки поселения", "Ячейки жителей", "Копилка", "Часы банка" };
        public string Cashed(HouseLife home, int at)
        {
            var c = home?.Bank; if (c == null) return ""; string left = Construction.LeftText(Mathf.Max(1, Cashleft)); switch (at)
            {
                case 0: { int more = View.Sites.Campaign.Waiting(View.Sites.NowSeconds()); return "В казне " + c.Coins + " " + IslandCampaign.CoinWord(c.Coins) + (more > 0 ? ", в ратуше ждут ещё " + more : ""); }
                case 1: return c.Ready >= Rooms.TRAYED ? "Обе марки готовы, пресс отдыхает" : "Марка готова на " + (int)(c.Part * 100) + "%, осталось " + left;
                case 2: return c.Ready <= 0 ? "Пока пусто: марка будет через " + left : "Готово: " + c.Ready + " из " + Rooms.TRAYED + ", можно забирать";
                case 3: return c.Marks <= 0 ? "Пока пусто. Марки нужны для террасы у чайной" : "В запасах " + c.Marks + " " + Markword(c.Marks) + ". Марка открывает террасу у чайной";
                case 4: return "Здесь хранят письма, ракушки, колечки и ключики"; case 5: return "Дети копят на общий праздник. Коснитесь, и она зазвенит";
                default: return c.Ready >= Rooms.TRAYED ? "Круг это полчаса. Обе марки уже готовы" : "Круг это полчаса. До марки " + left;
            }
        }
    }

    public sealed partial class EarthTool
    {
        // the coins, the marks and the time to the next one over the card: a touch leads to where they are
        void Bankchips(HouseLife home, float left, float right, float low, float u)
        {
            var c = home?.Bank; if (c == null) return; float gap = 5 * u, high = 36 * u, wide = Mathf.Min(104 * u, (right - left - 2 * gap) / 3); string time = c.Ready >= Core.Rooms.TRAYED ? "готово" : Construction.LeftText(Mathf.Max(1, sites.Cashleft)); for (int k = 0; k < 3; k++) { int to = k == 0 ? 0 : k == 1 ? 3 : 1; if (Key(new Rect(left + k * (wide + gap), low - high, wide, high), k == 0 ? "coin" : k == 1 ? "seal" : "clock", k == 0 ? Num(c.Coins) : k == 1 ? Num(c.Marks) : time, showcase == to)) { Showcase(showcase == to ? -1 : to); return; } }
        }
        // the marks that are ready are fetched here as well as on the card of the building
        void Fetchmarks(HouseLife home)
        {
            int got = View.Sites.CollectSeals(); if (got <= 0) return; sites.Cash(home, true); if (showcase == 2) Showcase(3); SoundView.Now?.Sounds.Found(); Toast("Получено марок: " + got, false); View.SaveNow();
        }
    }
}
