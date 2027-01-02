// Step U1229: a visit to a place under the open sky, begun with «Заглянуть» on its card: the tea house (step U1228, TeaPanel) and the explorers' camp (TentPanel). The camera stands low before all of it; a touch on one of its
// parts, or the button, goes up to that, a touch on somebody greets them. When nobody is there and a neighbour has time, they come at once.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    // such a place: what there is to look at (−1: all of it), who is there, what is said of it
    abstract class Yardview
    {
        public Building At; public int Sight = -1; public string Hint, Times; public string[] Names, Goes; public string All; public double[] Sides, Tilts;      // Sides, Tilts: from which side and how steeply one looks at all of it, then at each part
        public abstract double[] Seen(int k); public abstract float Wide(int k, bool upright); public abstract string Says(int k); public abstract IEnumerable<Folk.Person> People(int k); public abstract void Watched(bool on);
        public virtual double[] Opens(int k) => null;      // step U1251: what hangs over it and is drawn aside: x, y, z from, x, z to, in the building's frame
        public virtual bool Stays(int k) => false;      // the camera keeps to that side by itself, also where it would look for a freer one
        public virtual double Front(int k) => 0;      // step U1255: round which side the camera may swing; not 0: the look begins there
        public virtual double Nigh(int k) => 0;      // step U1273: how much nearer than usual the camera comes to this part
        public virtual double Nearest => .85;      // step U1256: how near the camera comes at most
        public virtual string Name(int k) => k < 0 ? Construction.DisplayName(At) : Names[k];
    }

    public sealed partial class EarthTool
    {
        Yardview yard; float yardNext; string yardSays = ""; Company yardSeat; double yardX, yardY, yardZ, yardWide, yardAims;

        // the place this building is, or null
        Yardview YardOf(Building b) => b == null || !b.Done || b.Ruin ? null : b.T == Teahouse.KIND && View.Tealife != null ? new Teaview(View, b) : b.T == Wayboard.KIND && View.Camplife != null ? new Campview(View, b) : b.T == Fableyard.KIND && View.Fables != null ? new Fableview(View, b) : b.T == Ringyard.KIND && View.Rings != null ? new Ringview(View, b) : b.T == Grovetable.KIND && View.Dinners != null ? new Groveview(View, b) : b.T == Vatyard.KIND && View.Vats != null ? new Vatview(View, b) : b.T == Marketstall.KIND && View.Stallkeepers != null ? new Marketview(View, b) : b.T == Shipwrights.KIND && View.Shipwrights != null ? new Slipview(View, b) : (Yardview)null;

        void SeeYard(Building b)
        {
            var y = YardOf(b); if (y == null) { Toast("Сюда пока не заглянуть", false, 2.5f); return; } Sit(y); }
        void Sit(Yardview y)
        {
            var b = y.At; HushStroll(); walker = null; walkerKid = null; beast = null; Draws.Mate = null; yard = y; yardNext = 0; campLand = 0; if (y is Fableview tales) SeeFables(tales); if (y is Ringview game) SeeRings(game); if (y is Groveview dinner) SeeGrove(dinner); if (y is Vatview vats) SeeVats(vats); if (y is Marketview stall) SeeStall(stall); if (y is Slipview slip) SeeSlip(slip); y.Watched(true); if (y is Campview) Tubering.Begin(View);
            if (!(y is Wallview || y is Berryview || y is Jamview || y is Mowview || y is Sandview || y is Garlandview || y is Skimview || y is Vernview || y is Geodeview || y is Honeyview || y is Pussview || y is Woofview) && View.Peeks.Note(View.Peeks.Inside(b))) { PlayerPrefs.SetString(INSIDES, View.Peeks.Saved); PlayerPrefs.Save(); } View.Lantern?.With(null, null, null); yardSeat = new Company { Tower = true, Perched = true, Aside = y.Sides[y.Sight + 1] - y.Front(y.Sight), Tilt = y.Tilts[y.Sight + 1], Closes = true, Least = y.Nearest, Nigh = y.Nigh(y.Sight) }; yardAims = 0; YardGoal(out yardX, out yardY, out yardZ, out yardWide);
            Rig.WalkWith(p =>
            {
                Awned(); YardGoal(out double x, out double h, out double z, out double wide); double k = 1 - System.Math.Exp(-3.2 * Time.deltaTime); yardX += (x - yardX) * k; yardY += (h - yardY) * k; yardZ += (z - yardZ) * k; yardWide += (wide - yardWide) * k; yardSeat.Nigh += (yard.Nigh(yard.Sight) - yardSeat.Nigh) * k; if (yardAims > 0 && Rig.Walk != null) { yardAims -= Time.deltaTime; Rig.Walk.Front += Stroll.Wrap(yard.Front(yard.Sight) - Rig.Walk.Front) * k; Rig.Walk.Turn(Stroll.Wrap(yard.Sides[yard.Sight + 1] - Rig.Walk.Yaw) * k, (yard.Tilts[yard.Sight + 1] - Rig.Walk.Pitch) * k); } else if (Rig.Walk != null && yard.Stays(yard.Sight)) Rig.Walk.Turn(0, 0); yardSeat.Set(yardX, yardY, yardZ, yardWide, yardY - .4, Rig.Walk != null && yardAims > 0 ? Rig.Walk.Front : yard.Front(yard.Sight), 0, Time.deltaTime); p[0] = yardSeat.X; p[1] = yardSeat.Y; p[2] = yardSeat.Z; p[3] = yardSeat.Turn;
            }, View.Open, yardSeat); if ((y is Slipview || y is Homeview || y is Berryview || y is Jamview || y is Mowview || y is Sandview || y is Garlandview || y is Skimview || y is Vernview || y is Geodeview || y is Honeyview || y is Pussview || y is Woofview) && Rig.Walk != null) Rig.Walk.Turn(Stroll.Wrap(y.Sides[y.Sight + 1] - Rig.Walk.Yaw), y.Tilts[y.Sight + 1] - Rig.Walk.Pitch);      // from that side, not from the other one
            int n = PlayerPrefs.GetInt(y.Times, 0); if (n < 2 && y.Hint != "") { PlayerPrefs.SetInt(y.Times, n + 1); Toast(y.Hint, false, 5); }
        }
        // what the camera looks at: all of it or a part
        void YardGoal(out double x, out double y, out double z, out double wide) { var o = Evening.Origin(View.Land, yard.At.I, yard.At.J); var at = yard.Seen(yard.Sight); x = o[0] + at[0]; y = o[1] + at[1]; z = o[2] + at[2]; wide = yard.Wide(yard.Sight, Screen.height > Screen.width); }
        static readonly int AwningLow = Shader.PropertyToID("_AwningLow"), AwningHigh = Shader.PropertyToID("_AwningHigh"); float awned; double[] awning;
        void Awned()
        {
            var to = yard?.Opens(yard.Sight); if (to != null) awning = to; if (awning == null) return; awned = Mathf.MoveTowards(awned, to != null ? 1 : 0, Time.deltaTime * 2); var o = Evening.Origin(View.Land, yard.At.I, yard.At.J); var a = LandView.ToWorld(o[0] + awning[0], o[1] + awning[1], o[2] + awning[4]); var b = LandView.ToWorld(o[0] + awning[3], o[1] + 3, o[2] + awning[2]); Shader.SetGlobalVector(AwningLow, new Vector4(a.x, a.y, a.z, awned)); Shader.SetGlobalVector(AwningHigh, b); if (awned <= 0) awning = null;
        }
        void LeaveYard() { if (yard == null) return; if (awning != null) { awning = null; awned = 0; Shader.SetGlobalVector(AwningLow, Vector4.zero); } EndAngling(); LeaveWheel(); LeaveBed(); LeaveKite(); LeaveHarp(); LeaveFables(); LeaveRings(); LeaveGrove(); LeaveVats(); LeaveStall(); LeaveSlip(); LeaveWalls(); LeaveBerries(); LeaveJam(); LeaveMowing(); LeaveSand(); LeaveGarland(); LeaveSkim(); LeaveShow(); LeaveStones(); LeaveHoney(); LeaveCats(); LeaveDogs(); LeaveBeacon(); LeaveSkyfire(); LeaveBoat(); LeaveRace(); LeaveFreesail(); LeaveSky(); CloseAfar(); Tubering.Clear(); yard.Watched(false); if (toastMsg == yard.Hint) toastUntil = 0; news.Drop(yard.Hint); yard = null; yardSeat = null; campLand = 0; }
        void EndYard() { var b = yard.At; int c = (yard as Potview)?.C ?? (yard as Bedview)?.C ?? -1; var kid = (yard as Kiteview)?.H; LeaveYard(); Rig.WalkEnd(); selB = b == null || b.T == "" ? null : b; if (c >= 0) View.PickedCell = c; if (kid != null) { View.PickedKid = kid; rcardNext = 0; } BackToFree(); }
        void YardStep(int k) { if (k == yard.Sight) return; yard.Sight = k; yardAims = 1.3; Tells(0); SoundView.Now?.Sounds.Tap(); }

        float Offscreen(Vector2 screen, double x, double y, double z) { var p = cam.WorldToScreenPoint(LandView.ToWorld(x, y, z)); return p.z <= 0 ? 1e9f : (p.x - screen.x) * (p.x - screen.x) + (p.y - screen.y) * (p.y - screen.y); }
        void TapYard(Vector2 screen)
        {
            if (afar != null || yard is Slipview || yard is Wallview || yard is Berryview || yard is Jamview || yard is Mowview || yard is Sandview || yard is Garlandview || yard is Skimview || yard is Vernview || yard is Geodeview || yard is Honeyview || yard is Pussview || yard is Woofview || yard is Fireview) return; if (Casts is Angling rod && rod.Fishing == Angling.Bout.Bite) { rod.Strike(); return; } if (yard is Campview && yard.Sight == Campview.BOARD && TapBoard(screen)) return; float best = 34 * U * 34 * U; Folk.Person who = null;
            foreach (var f in yard.People(-1)) { Folk.Drawn(f, out double x, out double y, out double z); float d = Offscreen(screen, x, View.Land.StandY(f.X, f.Z) + f.SitY + .30, z); if (d < best) { best = d; who = f; } } if (who != null) { AnswerView.Now?.Greet(View.Folk.People.IndexOf(who), false); SoundView.Now?.Sounds.Tap(); return; }
            if (yard is Cruiseview || yard is Castview || yard is Potview || yard is Bedview || yard is Kiteview || yard is Harpview || yard is Skyview) return; if (yard is Aboardview) { if (logOpen) logOpen = false; else if (yard.Sight >= 0) YardStep(-1); return; } var o = Evening.Origin(View.Land, yard.At.I, yard.At.J); int set = -1; best = 60 * U * 60 * U; for (int k = 0; k < yard.Names.Length; k++) { var s = yard.Seen(k); float d = Offscreen(screen, o[0] + s[0], o[1] + s[1], o[2] + s[2]); if (d < best) { best = d; set = k; } } if (yard is Campview && set == Campview.TUBE && yard.Sight == Campview.TUBE) { OpenAfar(); return; } YardStep(set == yard.Sight ? -1 : set);
        }

        void DrawYard(float u, float left, float right, float top, float bottom)
        {
            if (yard is Potview) { DrawPottery(u, left, right, top, bottom); return; } if (yard is Bedview) { DrawBed(u, left, right, top, bottom); return; } if (yard is Kiteview) { DrawKite(u, left, right, top, bottom); return; } if (yard is Beaconview) { DrawBeacon(u, left, right, top, bottom); return; } if (yard is Fireview) { DrawSkyfire(u, left, right, top, bottom); return; } if (yard is Freeview) { DrawFreesail(u, left, right, top, bottom); return; } if (yard is Regattaview) { DrawRace(u, left, right, top, bottom); return; } if (yard is Boatview) { DrawBoat(u, left, right, top, bottom); return; } if (yard is Harpview) { DrawHarp(u, left, right, top, bottom); return; } if (yard is Woofview) { DrawDog(u, left, right, top, bottom); return; } if (yard is Pussview) { DrawCat(u, left, right, top, bottom); return; } if (yard is Honeyview) { DrawHoney(u, left, right, top, bottom); return; } if (yard is Geodeview) { DrawStones(u, left, right, top, bottom); return; } if (yard is Sandview) { DrawSand(u, left, right, top, bottom); return; } if (yard is Garlandview) { DrawGarland(u, left, right, top, bottom); return; } if (yard is Skimview) { DrawSkim(u, left, right, top, bottom); return; } if (yard is Vernview) { DrawShow(u, left, right, top, bottom); return; } if (yard is Mowview) { DrawMowing(u, left, right, top, bottom); return; } if (yard is Jamview) { DrawJam(u, left, right, top, bottom); return; } if (yard is Berryview) { DrawBerries(u, left, right, top, bottom); return; } if (yard is Wallview) { DrawWalls(u, left, right, top, bottom); return; } if (yard is Skyview) { DrawSky(u, left, right, top, bottom); return; } if (yard is Aboardview) { DrawAboard(u, left, right, top, bottom); return; } if (yard is Cruiseview) { DrawCruise(u, left, right, top, bottom); return; } if (yard is Castview) { DrawCasting(u, left, right, top, bottom); return; } bool lays = Event.current.type == EventType.Layout; if (!View.Sites.List.Contains(yard.At) || !yard.At.Done) { if (lays) EndYard(); return; } if (afar != null) { DrawAfar(u, left, right, top, bottom); return; } if (Key(new Rect(left, top, 128 * u, 38 * u), "home", "Закончить")) { EndYard(); return; }
            float s = 44 * u, w = 178 * u; int at = yard.Sight, next = at < 0 ? 0 : at == yard.Names.Length - 1 ? -1 : at + 1; if (Key(new Rect(right - w, bottom - s, w, s), next < 0 ? "home" : "next", next < 0 ? yard.All : yard.Goes[next])) { YardStep(next); return; } if (Key(new Rect(right - w - 8 * u - s, bottom - s, s, s), "shutter", "", false, true, false, "Снимок")) { OpenSnap(); return; }
            if (yard is Campview && DrawBoard(u, new Rect(right - w, bottom - 2 * s - 8 * u, w, s))) return; if (yard is Fableview && DrawFables(new u_(u, left, right, top + 46 * u, new Rect(right - 178 * u, top, 178 * u, 38 * u)))) return; if (yard is Ringview && DrawRings(u, left, right, top, new Rect(right - w, bottom - 2 * s - 8 * u, w, s))) return; if (yard is Groveview && DrawGrove(u, new Rect(right - w, bottom - 2 * s - 8 * u, w, s))) return; if (yard is Vatview && DrawVats(u, right, bottom, w, s)) return; if (yard is Slipview && DrawSlip(u, left, right, bottom, w, s)) return; if (yard is Homeview && DrawShipback(u, right, bottom, w, s)) return; if (yard is Marketview && DrawStall(u, new Rect(right - w, bottom - 2 * s - 8 * u, w, s))) return; string name = campLand > 0 ? BoardName() : yard.Name(at);
            YardWords(u, left, right - w - 24 * u - s, bottom, lays, name, at);
        }
        // the card below: who is there, what the place is called and what is said of it
        void YardWords(float u, float left, float right, float bottom, bool lays, string name, int at)
        {
            CardStyles(u); if (folkView == null) folkView = Object.FindFirstObjectByType<FolkView>(); if (lays && Time.unscaledTime >= yardNext) { yardNext = Time.unscaledTime + .5f; yardSays = campLand > 0 ? BoardSays() : yard.Says(at); }
            var faces = new List<Texture>(); if (campLand == 0) foreach (var f in yard.People(at)) if (faces.Count < 4 && folkView != null && folkView.Face(View.Folk.People.IndexOf(f)) is Texture face) faces.Add(face);
            float pic = 42 * u, pad = 7 * u, most = right - left - 3 * pad - 6 * u, side = faces.Count * (pic + 3 * u); while (faces.Count > 0 && side > most * .5f) { faces.RemoveAt(faces.Count - 1); side = faces.Count * (pic + 3 * u); } float tw = Mathf.Min(most - side, Mathf.Max(titleStyle.CalcSize(new GUIContent(name)).x, bcardLine.CalcSize(new GUIContent(yardSays)).x + 2 * u)), lh = bcardLine.CalcHeight(new GUIContent(yardSays), tw), h = Mathf.Max(pic, 22 * u + lh) + 2 * pad;
            var bar = new Rect(left, bottom - h, side + tw + 2 * pad + (faces.Count > 0 ? pad : 0) + 6 * u, h); fableCard = bar; drawn.Add(bar); IslandUI.Lay(bar, box); for (int k = 0; k < faces.Count; k++) GUI.DrawTexture(new Rect(left + pad + k * (pic + 3 * u), bar.y + (h - pic) * .5f, pic, pic), faces[k]);
            float x = left + side + (faces.Count > 0 ? 2 * pad : pad) + 2 * u, y = bar.y + (h - 22 * u - lh) * .5f - 1 * u; labelBold.normal.textColor = IslandUI.Ink; GUI.Label(new Rect(x, y, tw, Lettering.High(titleStyle, 22 * u)), name, titleStyle); GUI.Label(new Rect(x, y + 22 * u, tw, lh), yardSays, bcardLine);
        }
    }
}
