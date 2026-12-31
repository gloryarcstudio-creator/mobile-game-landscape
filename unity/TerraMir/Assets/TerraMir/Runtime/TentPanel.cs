// Step U1229: the explorers' camp as a place to visit (Runtime/YardPanel): the board of the travellers, the telescope, the log with the diary (Core/Camplife). Before the board a touch on what was brought from a land tells of
// it, and whoever stands there takes it down and shows it; the button leads to the page of that land, or to the map of the archipelago.
using System;
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    sealed class Campview : Yardview
    {
        public const int BOARD = 0, TUBE = 1, LOG = 2; readonly Camplife camp; public int Touched;      // the land whose find is told of: the lower ones are looked at from lower down, above the text
        public Campview(LandView view, Building b)
        {
            At = b; camp = view.Camplife; Hint = "Коснитесь стенда, трубы или дневника, чтобы подойти ближе"; Times = "TerraMir.Camptimes"; Names = new[] { "Стенд путешественников", "Подзорная труба", "Путевой дневник" }; Goes = new[] { "К стенду", "К трубе", "К дневнику" }; All = "Весь лагерь"; Sides = new[] { .30, Free(view, b), -.75, .30 }; Tilts = new[] { .33, .16, .24, .30 };
        }
        // past the telescope one sees the board from the right, or from the left where a house or a slope is in the way on that side
        static double Free(LandView view, Building b)
        {
            var land = view.Land; double best = .30, least = 1e9; foreach (double yaw in new[] { .30, -.42, .50, -.60 })
            {
                double cost = Math.Abs(yaw) * .1; for (double d = .9; d < 2.1; d += .2) { int i = b.I + 1 + (int)Math.Floor(Wayboard.U + d * Math.Sin(yaw)), j = b.J + 1 + (int)Math.Floor(Wayboard.W + d * Math.Cos(yaw)); if (i >= b.I && i < b.I + 2 && j >= b.J && j < b.J + 2) continue; if (!land.Inb(i, j)) continue; int c = land.Idx(i, j); if (land.Bld[c] != 0 || land.Heights[c] > land.Heights[land.Idx(b.I, b.J)]) cost += 1; }
                if (cost < least) { least = cost; best = yaw; }
            }
            return best;
        }
        public override bool Stays(int k) => k == BOARD;
        public override double[] Seen(int k) => k < 0 ? new[] { .12, .40, .25 } : k == BOARD ? new[] { Wayboard.U, .338 - (Touched > 0 ? .012 + .024 * Wayboard.Row(Touched) : 0), Wayboard.W + .03 } : k == TUBE ? new[] { Wayboard.EYE[0], .400, Wayboard.EYE[2] } : new[] { Wayboard.SITS[0], .205, Wayboard.SITS[1] };
        public override float Wide(int k, bool upright) => k < 0 ? upright ? 1.0f : .72f : k == BOARD ? upright ? .42f : .16f : k == LOG ? .40f : .27f;
        public override string Says(int k) => camp.Says(k);
        public override IEnumerable<Folk.Person> People(int k) { foreach (var a in camp.Actors) if (a.St != "way" && (k < 0 || a.St != "go" && a.St != "out" && (k == BOARD ? a.Post < 2 : a.Post == k + 1))) yield return a.F; }
        public override void Watched(bool on) { camp.Watched = on; camp.Wish = 0; if (on && !camp.On) camp.Start(); }
    }

    public sealed partial class EarthTool
    {
        int campLand;      // the land whose find was touched, 0: none

        // a touch before the board: on a pigeonhole or on a pin
        bool TapBoard(Vector2 screen)
        {
            var o = Evening.Origin(View.Land, yard.At.I, yard.At.J); int hit = 0; float best = 30 * U * 30 * U; for (int k = 1; k <= Wayboard.LANDS; k++)
            {
                var h = Wayboard.Hole(k); float d = Offscreen(screen, o[0] + h[0], o[1] + h[1] + .045, o[2] + h[2] + .02); if (d < best) { best = d; hit = k; } Wayboard.Pin(k, out double s, out double y); d = Offscreen(screen, o[0] + Wayboard.U + s, o[1] + y, o[2] + Wayboard.W + Wayboard.FACE) * 2.5f; if (d < best) { best = d; hit = k; }
            }
            if (hit == 0) { if (campLand == 0) return false; Tells(0); return true; } Tells(hit == campLand ? 0 : hit); View.Camplife.Wish = campLand; SoundView.Now?.Sounds.Tap(); return true;
        }
        void Tells(int k) { campLand = k; yardNext = 0; if (yard is Campview c) c.Touched = k; }
        string BoardName() => View.Camplife.Found(campLand) ? Wayboard.FINDS[campLand] : "За облаками";
        string BoardSays() => View.Camplife.Found(campLand) ? Voyage.LANDS[campLand].Name + ". " + Wayboard.TELLS[campLand] : View.Voyage.Exploring && View.Voyage.Goal == campLand ? "Корабль уже в пути. " + View.Voyage.TripLine() : "Эту землю ещё не открыли. Снарядите экспедицию, и здесь появится находка";
        // the frame round what was touched and the button above the others; true: it has been pressed
        bool DrawBoard(float u, Rect key)
        {
            if (yard.Sight == Campview.TUBE) { if (!Key(key, "eye", "Посмотреть")) return false; OpenAfar(); return true; } if (yard.Sight != Campview.BOARD) return false; if (campLand > 0 && Event.current.type == EventType.Repaint)
            {
                var o = Evening.Origin(View.Land, yard.At.I, yard.At.J); var h = Wayboard.Hole(campLand); float x0 = 1e9f, y0 = 1e9f, x1 = -1e9f, y1 = -1e9f; foreach (int e in new[] { -1, 1 }) foreach (int f in new[] { 0, 1 }) { var p = cam.WorldToScreenPoint(LandView.ToWorld(o[0] + h[0] + e * .054, o[1] + h[1] + f * .108, o[2] + Wayboard.W + Wayboard.FRONT)); if (p.z <= 0) return false; x0 = Mathf.Min(x0, p.x); x1 = Mathf.Max(x1, p.x); y0 = Mathf.Min(y0, Screen.height - p.y); y1 = Mathf.Max(y1, Screen.height - p.y); }
                Outlined(new Rect(x0, y0, x1 - x0, y1 - y0), 2.5f * u, new Color(1, .86f, .45f));
            }
            bool land = campLand > 0 && View.Camplife.Found(campLand); if (!Key(key, land ? "pin" : "boat", land ? "Об этой земле" : "Карта островов")) return false; int k = campLand; EndYard(); if (land) OpenFound(k, true); else OpenCampaign(2); return true;
        }
    }
}
