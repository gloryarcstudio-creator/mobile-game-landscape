// Step U1237: on board of the expedition's ship while it is away, for hours (Core/Voyage, Core/Pace): begun with «На борт» on the card of the shipyard or the pier it set out from, with the line «Пока ждёте», or through the
// explorers' telescope. The camera goes along with the ship and keeps the shore under the clouds behind it; it can go up to the helmsman and down on deck. The log (Core/Shiplog) lies under a button, and the time that is left
// stands on the card. When the land is found the visit ends, and the new shore is shown (ShorePanel).
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    sealed class Aboardview : Yardview
    {
        public const int HELM = 0, BOW = 1;
        readonly LandView view; public Aboardview(LandView view, Building b)
        {
            this.view = view; At = b; Times = "TerraMir.Aboard"; Hint = "В судовой журнал команда пишет, как идёт плавание. Загляните туда"; Names = new[] { "У штурвала", "На палубе" }; Goes = new[] { "К штурвалу", "На палубу" }; All = "Весь корабль"; Sides = new[] { 0.0, 1.42, 1.05 }; Tilts = new[] { .16, .13, .16 };
        }
        // in the ship's own measure, before it is turned and sized
        public override double[] Seen(int k) { if (k == HELM) { var r = Vessels.Roof("ship"); return new[] { r[0], r[1] + .20, r[2] + .06 }; } return k == BOW ? new[] { 0, Vessels.Deck("ship") + .17, .34 } : new[] { 0, .72, 0 }; }
        public override float Wide(int k, bool upright) => k < 0 ? 2.5f : .62f;
        public override IEnumerable<Folk.Person> People(int k) { yield break; }
        public override void Watched(bool on) { }
        public override string Name(int k) => k < 0 ? "Корабль экспедиции" : Names[k];
        public override string Says(int k)
        {
            var v = view.Voyage; if (!v.Exploring) return "Экспедиция завершена"; bool lies = v.St != "out" || v.Path == null || v.Pi >= v.Path.Count - 1;
            return k == HELM ? lies ? "Якорь брошен. Рулевой сверяет карту и ждёт, когда разойдутся облака" : "Рулевой держит курс " + Voyage.LANDS[v.Goal].To : k == BOW ? lies ? "Вперёдсмотрящий не сводит глаз с облаков: вдруг покажется берег" : "Вперёдсмотрящий высматривает мели и дельфинов" : v.TripLine();
        }
    }

    public sealed partial class EarthTool
    {
        public const string SHIPLOG = "TerraMir.Shiplog"; bool logOpen; double abX, abY, abZ, abWide, abYaw; float abLooks;

        // the building the ship set out from, while it is away; null: there is no ship at sea
        Building AboardFrom() => !View.Voyage.Exploring ? null : View.Voyage.Charter && View.Sites.Of70("pier") is Building pier ? pier : View.Voyage.Yard() ?? View.Sites.Of70("pier");
        int LogNew() => Lognews(View.Voyage);
        public static int Lognews(Voyage v) => v == null || !v.Exploring || v.St == "none" ? 0 : Mathf.Max(0, Shiplog.Count(v.Goal, v.Over) - Shiplog.Read(PlayerPrefs.GetString(SHIPLOG, ""), v.Goal));
        void LogRead() { var v = View.Voyage; if (!v.Exploring || LogNew() == 0) return; PlayerPrefs.SetString(SHIPLOG, v.Goal + ":" + Shiplog.Count(v.Goal, v.Over)); PlayerPrefs.Save(); }

        void GoAboard(bool log = false)
        {
            var b = AboardFrom(); var v = View.Voyage; if (b == null || v.St == "none") { Toast(v.Exploring ? "Корабль как раз выходит в море. Загляните через минуту" : "Сейчас никто не в плавании", false, 3); return; } HushStroll(); walker = null; walkerKid = null; beast = null; Draws.Mate = null;
            var y = new Aboardview(View, b); yard = y; yardNext = 0; campLand = 0; logOpen = false; abLooks = 0; Played(Amusements.Do.Log); View.Lantern?.With(null, null, null); AboardGoal(out abX, out abY, out abZ, out abWide, out abYaw, out double tilt); sailFrom = Time.unscaledTime; yardSeat = new Company { Perched = true, Aside = 0, Least = .8, Closes = true };
            Rig.WalkWith(AlongAboard, View.Open, yardSeat); Rig.Sudden(); if (Rig.Walk != null) Rig.Walk.Turn(Stroll.Wrap(abYaw - Rig.Walk.Yaw), tilt - Rig.Walk.Pitch); int n = PlayerPrefs.GetInt(y.Times, 0); if (n < 2 && !log) { PlayerPrefs.SetInt(y.Times, n + 1); Toast(y.Hint, false, 5); } if (log) { logOpen = true; LogRead(); }
        }

        // where the camera looks and from which side: behind the sailing ship, or from the open sea at the one that lies before the clouds; at the helmsman and the lookout from before them
        void AboardGoal(out double x, out double y, out double z, out double wide, out double yaw, out double tilt)
        {
            var v = View.Voyage; int k = yard.Sight; var at = yard.Seen(k); double s = System.Math.Sin(v.Rot), c = System.Math.Cos(v.Rot), big = Voyage.SCALE; x = v.X + (at[0] * c + at[2] * s) * big; z = v.Z + (-at[0] * s + at[2] * c) * big; y = LandShape.WATER - .08 + at[1] * big; wide = yard.Wide(k, Screen.height > Screen.width); tilt = yard.Tilts[k + 1];
            bool lies = v.Path == null || v.Pi >= v.Path.Count - 1; var l = Voyage.LANDS[Mathf.Clamp(v.Goal, 1, Voyage.LANDS.Length - 1)]; double sea = System.Math.Atan2(v.X - l.Cx, v.Z - l.Cz), side = yard.Sides[k + 1]; yaw = k >= 0 ? v.Rot + (lies && System.Math.Cos(v.Rot + side - sea) < System.Math.Cos(v.Rot - side - sea) ? -side : side) : lies ? sea + .45 : v.Rot + System.Math.PI - .55;
        }
        void AlongAboard(double[] p)
        {
            float dt = Mathf.Min(Time.deltaTime, .1f); AboardGoal(out double x, out double y, out double z, out double wide, out double yaw, out double tilt); double k = 1 - System.Math.Exp(-3.2 * dt); abX += (x - abX) * k; abY += (y - abY) * k; abZ += (z - abZ) * k; abWide += (wide - abWide) * k;
            yardSeat.Set(abX, abY, abZ, abWide, LandShape.WATER - 1, 0, 0, dt); p[0] = yardSeat.X; p[1] = yardSeat.Y; p[2] = yardSeat.Z; p[3] = 0; if (Rig.Walk == null) return; if (Rig.Pressed) { abLooks = 9; yardAims = 0; } else abLooks -= dt; if (yardAims > 0) { yardAims -= dt; abLooks = 0; } if (abLooks > 0) return;
            double turn = Stroll.Wrap(yaw - Rig.Walk.Yaw), most = (yardAims > 0 ? 2.6 : .5) * dt; Rig.Walk.Turn(System.Math.Max(-most, System.Math.Min(most, turn * k)), (tilt - Rig.Walk.Pitch) * k);
        }

        void DrawAboard(float u, float left, float right, float top, float bottom)
        {
            bool lays = Event.current.type == EventType.Layout; var v = View.Voyage; if (!v.Exploring || v.St == "none") { if (lays) EndYard(); return; } float now = Time.unscaledTime - sailFrom; if (now < UNVEILS && Event.current.type == EventType.Repaint) { var was = GUI.color; Veil(1 - now / UNVEILS); GUI.color = was; }
            if (Key(new Rect(left, top, 128 * u, 38 * u), "home", "Закончить")) { EndYard(); return; } float s = 44 * u, w = 178 * u; int at = yard.Sight, next = at < 0 ? 0 : at == yard.Names.Length - 1 ? -1 : at + 1, fresh = logOpen ? 0 : LogNew();
            if (Key(new Rect(right - w, bottom - s, w, s), next < 0 ? "home" : "next", next < 0 ? yard.All : yard.Goes[next])) { logOpen = false; YardStep(next); return; } if (Key(new Rect(right - w, bottom - 2 * s - 8 * u, w, s), "letter", fresh > 0 ? "Журнал · " + fresh : "Журнал", logOpen)) { logOpen = !logOpen; if (logOpen) LogRead(); SoundView.Now?.Sounds.Tap(); return; }
            if (Key(new Rect(right - w - 8 * u - s, bottom - s, s, s), "shutter", "", false, true, false, "Снимок")) { OpenSnap(); return; } float most = right - w - 24 * u - s; if (logOpen) DrawLog(u, left, most, top + 46 * u, bottom); else YardWords(u, left, most, bottom, lays, yard.Name(at), at);
        }

        // the newest entries that find room, the last one at the bottom; each with the hour it was written
        void DrawLog(float u, float left, float right, float top, float bottom)
        {
            var v = View.Voyage; CardStyles(u); JournalStyles(u); Aim(u); var all = Shiplog.Written(v.Goal, v.Over); float pad = 10 * u, head = 27 * u, gap = 5 * u, bw = Mathf.Min(right - left, 470 * u), when = 84 * u, tw = bw - 2 * pad - when - 4 * u; long start = View.Sites.NowSeconds() + v.LeftSeconds - Pace.Trip(v.Goal, v.Charter); int first = all.Count; float high = 0; var rows = new float[all.Count];
            while (first > 0) { float h = bcardLine.CalcHeight(new GUIContent(all[first - 1].Text), tw); if (high + h + gap > bottom - top - 2 * pad - head - 20 * u) break; rows[--first] = h; high += h + gap; }
            float bh = 2 * pad + head + high + 19 * u; var bar = new Rect(left, bottom - bh, bw, bh); drawn.Add(bar); IslandUI.Lay(bar, box); GUI.Label(new Rect(bar.x + pad + 2 * u, bar.y + pad - 3 * u, bw - 2 * pad, head), "Судовой журнал", titleStyle); float y = bar.y + pad + head; var wasInk = bcardLine.normal.textColor; var faded = wasInk; faded.a *= .66f;
            for (int k = first; k < all.Count; k++)
            {
                var at = System.DateTimeOffset.FromUnixTimeSeconds(start + (long)(all[k].At * Pace.Trip(v.Goal, v.Charter))).LocalDateTime; string hour = Shiplog.Clock(at, System.DateTime.Now); bcardLine.normal.textColor = faded; int size = Lettering.Fit(bcardLine, hour, when - 6 * u, .6f); GUI.Label(new Rect(bar.x + pad + 2 * u, y, when, rows[k]), hour, bcardLine); bcardLine.fontSize = size; bcardLine.normal.textColor = wasInk; GUI.Label(new Rect(bar.x + pad + when, y, tw, rows[k]), all[k].Text, bcardLine); y += rows[k] + gap;
            }
            bcardLine.normal.textColor = faded; GUI.Label(new Rect(bar.x + pad + 2 * u, y, bw - 2 * pad, 19 * u), v.TripLine(), bcardLine); bcardLine.normal.textColor = wasInk;
        }
    }
}
