// Step U1238: «Посадить свои цветы» on the card of a flower bed (Core/Ownbed). The camera looks down at the bed; a flower is chosen below, and the finger sets it into the plots it goes over. Then the plants come up by the
// clock, the can goes over them, and the nosegay of a bed in bloom is given to a household, where it stands on the chest: one goes there to look.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    sealed class Bedview : Yardview
    {
        readonly LandView view; public readonly int C;
        public Bedview(LandView view, int c) { this.view = view; C = c; Times = "TerraMir.Beds"; Hint = "Выберите цветок и ведите пальцем по грядке"; Names = Goes = new string[0]; All = ""; Sides = new[] { 0.0 }; Tilts = new[] { .9 }; }
        public override double[] Seen(int k) => new double[] { 0, .1, 0 };
        public override float Wide(int k, bool upright) => 1;
        public override string Says(int k) { var p = view.Bedside; return p == null ? "" : p.Plans ? p.Empty ? "Пустая грядка: выберите цветы" : "Так она расцветёт. Сейчас выбрано: " + Ownbed.NAMES[Chosen].ToLowerInvariant() : p.Pour >= 0 ? "Пейте на здоровье!" : view.Beds.Tells(p.Bed); }
        public override string Name(int k) { var p = view.Bedside; return p == null || p.Plans ? "Свой цветник" : view.Beds.Headline(p.Bed); }
        public override IEnumerable<Folk.Person> People(int k) { yield break; }
        public override void Watched(bool on) { }
        public int Chosen;
    }

    public sealed partial class EarthTool
    {
        const float BEDFAR = 2.1f, BEDSEES = 24, BEDTILT = .92f; readonly float[] bedGlass = new float[8]; float bedFrom, bedRustles; int bedOver = -1; bool bedHeld, bedGift; Pictures bedPics; Material bedPaint; Mesh bedLast; double bedShift;

        void TendBed(int c)
        {
            if (View.Beds == null || !Ownbed.Can(View.Land, c)) return; HushStroll(); walker = null; walkerKid = null; beast = null; Draws.Mate = null; Played(Amusements.Do.Bed); View.Bedside = new Bedplay(View.Beds, c) { Side = Overbed(c) }; var y = new Bedview(View, c) { Chosen = View.Bedside.Plans ? Mathf.Max(0, View.Bedside.Plan[4]) : 0 }; yard = y; yardNext = 0; campLand = 0;
            bedFrom = Time.unscaledTime; bedHeld = bedGift = false; bedOver = -1; bedShift = View.Bedside.Plans ? 1 : 0; View.Lantern?.With(null, null, null); yardSeat = new Company { Perched = true, Aside = 0, Least = .9, Closes = true }; Rig.WalkWith(BedAlong, View.Open, yardSeat); Rig.Sudden(); Rig.Scope = _ => { }; int n = PlayerPrefs.GetInt(y.Times, 0); if (n < 2 && View.Bedside.Plans) { PlayerPrefs.SetInt(y.Times, n + 1); Toast(y.Hint, false, 5); }
        }
        // from which side: as the map is seen, or past what stands there
        double Overbed(int c)
        {
            int w = View.Land.W; double best = 0, least = 1e9; foreach (var (di, dj, side) in new[] { (0, 1, 0.0), (1, 0, System.Math.PI / 2), (-1, 0, -System.Math.PI / 2), (0, -1, System.Math.PI) })
            {
                int i = c % w + di, j = c / w + dj; double worth = side == 0 ? 0 : System.Math.Abs(side) < 2 ? .5 : 1; if (View.Land.Inb(i, j)) { int q = View.Land.Idx(i, j); if (View.Land.Bld[q] != 0) worth += 3; else if (View.Land.Obj[q] != 0) worth += 1.5; if (View.Land.CurY[q] > View.Land.CurY[c] + .4) worth += 4; } if (worth < least) { least = worth; best = side; }
            }
            return best;
        }
        void BedAlong(double[] at)
        {
            var p = View.Bedside; if (p == null || !(yard is Bedview v)) return; float dt = Mathf.Min(Time.deltaTime, .1f); int was = p.Bed == null ? 0 : p.Bed.Waters; p.Update(dt); if (p.Bed != null && p.Bed.Waters != was) { yardNext = 0; SoundView.Now?.Sounds.Pop(); View.SaveNow(); }
            if (p.Pour > .5 && p.Pour < Bedplay.POURS - .8 && Time.unscaledTime >= bedRustles) { bedRustles = Time.unscaledTime + .16f; SoundView.Now?.Hiss(2600 + 500 * Mathf.Sin(Time.unscaledTime * 5), 1900, .26, .030, .7); } View.Decor.Pose(v.C, out double x, out double y, out double z, out _);
            bedShift += ((p.Plans ? 1 : 0) - bedShift) * (1 - System.Math.Exp(-4 * dt)); double low = .020 + .100 * bedShift, s = System.Math.Sin(p.Side), c = System.Math.Cos(p.Side); x += s * low; z += c * low; bedGlass[0] = (float)x; bedGlass[1] = (float)(y + .13); bedGlass[2] = (float)z; bedGlass[3] = BEDFAR; bedGlass[4] = BEDTILT; bedGlass[5] = (float)(p.Side + System.Math.PI); bedGlass[6] = BEDSEES; bedGlass[7] = .60f; Rig.Glass = bedGlass;
            yardSeat.Set(x, y, z, .3, y - .5, p.Side, 0, dt); at[0] = yardSeat.X; at[1] = yardSeat.Y; at[2] = yardSeat.Z; at[3] = 0; bedPics?.Update(); if (bedLast != null) { Destroy(bedLast); bedLast = null; }
        }
        void LeaveBed() { if (!(yard is Bedview)) return; View.Bedside?.Leave(); View.Bedside = null; Rig.Glass = null; Rig.Scope = null; bedHeld = bedGift = giftOpen = false; giftTo = null; bedPics?.Destroy(); bedPics = null; if (bedPaint != null) Destroy(bedPaint); bedPaint = null; if (bedLast != null) Destroy(bedLast); bedLast = null; }

        void DrawBed(float u, float left, float right, float top, float bottom)
        {
            var p = View.Bedside; bool lays = Event.current.type == EventType.Layout; if (p == null || View.Land.Obj[p.C] != Flowerbeds.KIND) { if (lays) EndYard(); return; } float now = Time.unscaledTime - bedFrom; if (now < UNVEILS && Event.current.type == EventType.Repaint) { var was = GUI.color; Veil(1 - now / UNVEILS); GUI.color = was; }
            if (Key(new Rect(left, top, 128 * u, 38 * u), "home", "Закончить")) { EndYard(); return; } float s = 44 * u, w = 178 * u; var main = new Rect(right - w, bottom - s, w, s); var second = new Rect(right - w, bottom - 2 * s - 8 * u, w, s); void Said() { yardNext = 0; bedHeld = giftOpen = false; }
            if (p.Plans)
            {
                if (p.Empty && p.Bed == null) Key(main, "leaf", "Посадить", false, false); else if (Key(main, p.Empty ? "undo" : "leaf", p.Empty ? "Как было" : "Посадить")) { bool gone = p.Empty; p.Sow(); SoundView.Now?.Sounds.Set(); View.SaveNow(); if (gone) { EndYard(); return; } Said(); return; }
                if (Key(second, "dice", "Вперемешку")) { p.Mix(System.Environment.TickCount); SoundView.Now?.Sounds.Pop(); Said(); return; }
            }
            else
            {
                bool blooms = View.Beds.Stage(p.Bed) == Ownbed.BLOOM; if (blooms) { if (Key(main, "posy", "Подарить букет", giftOpen)) { if (giftOpen) giftOpen = false; else OpenPosy(p); SoundView.Now?.Sounds.Tap(); return; } } else if (Key(main, "pour", View.Beds.Thirsty(p.Bed) ? "Полить" : "Полито", false, p.Pour < 0 && View.Beds.Thirsty(p.Bed))) { p.Begin(); SoundView.Now?.Sounds.Tap(); Said(); return; }
                if (Key(second, "again", "Пересадить", false, p.Pour < 0)) { p.Replan(); SoundView.Now?.Sounds.Tap(); Said(); return; }
            }
            if (Key(new Rect(right - w - 8 * u - s, bottom - s, s, s), "shutter", "", false, true, false, "Снимок")) { OpenSnap(); return; } float most = right - w - 24 * u - s; if (giftOpen) { DrawGift(null, u, left, most, bottom); return; }
            YardWords(u, left, most, bottom, lays, yard.Name(0), 0); if (p.Plans) { DrawSeeds(u, left, most, bottom - 62 * u); Sowing(p); }
        }

        // the eight kinds, each in bloom
        void DrawSeeds(float u, float left, float right, float bottom)
        {
            var y = (Bedview)yard; bedPics ??= new Pictures(key => { if (bedPaint == null) bedPaint = Pictures.Paint(null, false); if (bedLast != null) Destroy(bedLast); string type = "own_ob_" + key + "3"; bedLast = HeadlandArt.Shape(type, QualitySettings.activeColorSpace == ColorSpace.Gamma, (v, n, c, t) => Herds.Shape(type, v, n, c, t)); return (bedLast, bedPaint); }, 12, 32, 128, false);
            float pad = 7 * u, gap = 4 * u, cell = Mathf.Min(54 * u, (right - left - 2 * pad - 7 * gap) / 8), bw = 2 * pad + 8 * cell + 7 * gap, bh = cell + 2 * pad; var bar = new Rect(left, bottom - bh, bw, bh); drawn.Add(bar); IslandUI.Lay(bar, box);
            for (int k = 0; k < Ownbed.SORTS; k++) { var at = new Rect(bar.x + pad + k * (cell + gap), bar.y + pad, cell, cell); if (GUI.Button(at, new GUIContent("", Ownbed.NAMES[k]), k == y.Chosen ? btnOn : btn)) { y.Chosen = k; yardNext = 0; SoundView.Now?.Sounds.Tap(); } if (bedPics.Get(k.ToString()) is Texture t) GUI.DrawTexture(new Rect(at.x + 2 * u, at.y + u, cell - 4 * u, cell - 4 * u), t, ScaleMode.ScaleToFit, true); }
        }

        // the finger over the plots
        int PlotAt(Bedplay p, Vector2 at)
        {
            int best = -1; float near = 1e9f, each = 0; Vector2 first = default; for (int k = 0; k < Ownbed.PLOTS; k++)
            {
                Ownbed.Plot(k, out double lx, out double lz); View.Decor.Local(p.C, lx, .13, lz, out double x, out double y, out double z); var q = cam.WorldToScreenPoint(LandView.ToWorld(x, y, z)); var on = new Vector2(q.x, Screen.height - q.y); if (k == 0) first = on; else if (k == 4) each = (on - first).magnitude / 1.414f; float d = (on - at).sqrMagnitude; if (d < near) { near = d; best = k; }
            }
            return near < each * each * .55f ? best : -1;
        }
        void Sowing(Bedplay p)
        {
            var e = Event.current; if (e.type == EventType.MouseDown && !bedHeld) { foreach (var r in drawn) if (r.Contains(e.mousePosition)) return; int k = PlotAt(p, e.mousePosition); if (k < 0) return; bedHeld = true; bedOver = k; Sown(p, k, true); e.Use(); return; }
            if (!bedHeld) return; if (e.type == EventType.MouseUp || e.rawType == EventType.MouseUp) { bedHeld = false; return; } if (e.type != EventType.MouseDrag) return; int on = PlotAt(p, e.mousePosition); if (on >= 0 && on != bedOver) { bedOver = on; Sown(p, on, false); } e.Use();
        }
        void Sown(Bedplay p, int k, bool begins) { if (p.Put(k, ((Bedview)yard).Chosen, begins)) { SoundView.Now?.Sounds.Cell(); yardNext = 0; } }

        // whom to give the nosegay to
        void OpenPosy(Bedplay p)
        {
            View.Decor.Pose(p.C, out double x, out _, out double z, out _); giftTo = Ownbed.Neighbours(View.Sites, b => View.Lives == null ? 0 : View.Lives.Household(b).Count, b => sites != null && sites.RoomOf(b) != null && sites.RoomOf(b).Lived, x, z); giftOpen = giftTo.Count > 0; if (!giftOpen) Toast("Дарить пока некому: постройте жителям дом", false, 3);
        }
        void GivePosy(Building to)
        {
            var p = View.Bedside; int who = View.Lives.Household(to)[0], cuts = p.Bed.Cuts; string posy = View.Beds.Cut(p.Bed); if (posy == null) return; to.Posy = posy; View.Lives.Flowered(to); View.SaveNow(); SoundView.Now?.Sounds.Found(); EndYard(); ClosePlace(); LookIn(to); Showcase(0); Toast(Folk.Name(who) + ": «" + Ownbed.Thanks(cuts + who) + "»", false, 6);
        }
    }
}
