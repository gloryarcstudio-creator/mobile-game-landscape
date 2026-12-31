// The notebook of sightings looks (step U642, obsScan): twice a second one whole frame is watched. At its start, after everything of
// the frame before has been drawn, Draws begins to hand what is drawn to Core/Notebook; at its end the residents, the children and
// the places that are no mesh of their own (the page's functions in SIGHT) are looked at, and the watching stops.
using System;
using System.Collections.Generic;
using UnityEngine;
using TerraMir.Core;

namespace TerraMir
{
    [DefaultExecutionOrder(30000)]                             // after every view's LateUpdate
    public class NotebookView : MonoBehaviour
    {
        public LandView View;
        Notebook book; AlbumView album;
        float next = 1;
        Dictionary<string, Action<Action<double, double, double>>> places;

        void LateUpdate()
        {
            if (View == null || View.Notebook == null) return;
            if (book != View.Notebook) { book = View.Notebook; Draws.Tell(book); Draws.Shading = View.Land.ArtRevision >= 455; Draws.Around = View.Land.ArtRevision >= 455 ? View.Land.Around : null; Draws.Ground = View.Land.ArtRevision >= 455 ? View.Land.StandY : (System.Func<double, double, double>)null; Carpets.Ground = View.Land.ArtRevision >= 455 ? View.Surface.Drawn : (System.Func<double, double, double>)null; Carpets.Stand = (x, z, y) => Carpet.Stood(View.Land, View.Surface, x, z, y); places = Places(View); next = 1; if (View.Land.ArtRevision >= 455) { album = GetComponent<AlbumView>() ?? gameObject.AddComponent<AlbumView>(); album.View = View; album.Open(book); (GetComponent<TownalbumView>() ?? gameObject.AddComponent<TownalbumView>()).View = View; } }
            var cam = Camera.main;
            if (cam != null) { var c = cam.transform.position; book.CamX = c.x; book.CamY = c.y; book.CamZ = -c.z; book.AimX = View.Tables.CamX; book.AimZ = View.Tables.CamZ; }
            if (Draws.Watching)
            {
                Draws.Watching = false; next = (float)Notebook.EVERY;
                book.Scan();
                foreach (var p in places) if (book.Wants(p.Key)) p.Value((x, y, z) => book.See(p.Key, x, y, z));
                if (album != null && album.Taking >= 0) album.Aim(); else if (book.Shot >= 0 && album != null) album.Take(book.Shot, book.ShotX, book.ShotY, book.ShotZ, book.ShotS, book.ShotTurn);   // step U715: in this same frame
                if (album != null && album.Begun) { Draws.Watching = true; book.Shot = -1; }      // step U1173: the next frame is looked at too, for then the lens opens
            }
            else if ((next -= Time.deltaTime) <= 0) { Draws.Watching = cam != null; book.Shot = -1; }
            book.Update(Mathf.Min(Time.deltaTime, .1f)); Touched(cam);
        }

        // step U721: what is under the finger is looked for in one whole frame, and what has its card open in every frame
        FolkView folk; public static bool Afar;      // step U1230: through the telescope there is no ring under it
        void Touched(Camera cam)
        {
            var t = View.Touch; Draws.Touch = null; if (t == null || cam == null) return;
            if (t.Looking)
            {
                foreach (var p in places) { int k = book.Index(p.Key); if (t.Wants(k)) p.Value((x, y, z) => t.Thing(k, x, y, z)); }
                t.People(); t.End(Time.deltaTime);
            }
            if (t.K >= 0 && t.Gone == 0 && Draws.Beside <= 0 && !Afar)  // the ring lies on the ground or the water, or hangs under what flies
            {
                if (folk == null) folk = FindFirstObjectByType<FolkView>(); double y = t.Y - t.Size * .3, low = View.Land.Inb((int)t.X, (int)t.Z) ? System.Math.Max(View.Land.SampleY(t.X, t.Z), LandShape.WATER) : LandShape.WATER;
                if (folk != null && View.Notebook.List[t.K].k != SmokingHill.CHRON) folk.Ring(t.X, y < low + .6 ? low : y, t.Z, Mathf.Clamp((float)t.Size * .42f, .16f, 1.2f));
            }
            if (t.K >= 0 && t.Gone == 0 && album != null && book.Bare != null && book.Bare[t.K] && (book.List[t.K].f != 0 || !book.Hidden(t.K, t.X, t.Y, t.Z, t.Size))) album.Take(t.K, t.X, t.Y, t.Z, t.Size, t.Turn); if (album != null && album.Begun) { Draws.Watching = true; book.Shot = -1; }   // touched from afar: its photograph is taken now
            if (t.Begin()) Draws.Touch = t;
        }

        void OnDisable() => Draws.Tell(null);

        static double WX(double x, double z) => x + TerraMath.Wdx(x, z);
        static double WZ(double x, double z) => z + TerraMath.Wdz(x, z);

        static Dictionary<string, Action<Action<double, double, double>>> Places(LandView v)
        {
            T Scene<T>() where T : ResidentScene => v.Scenes.Find(s => s is T) as T;
            var herd = Scene<HorseHerd>(); var exercise = Scene<MorningExercise>(); var mist = Scene<PondMist>(); var fest = Scene<KiteFest>(); var decor = Scene<WindDecor>();
            var land = v.Land; double water = LandShape.WATER;
            void At(Action<double, double, double> see, double[] p) => see(p[0], p[1], p[2]);
            void Cells(Action<double, double, double> see, int kind, double up)
            {
                foreach (int c in v.Folk.CellsOf(kind)) { double x = c % land.W + .5, z = c / land.W + .5; if (!v.Lands.Hidden(c)) see(WX(x, z), land.SampleY(x, z) + up, WZ(x, z)); }
            }
            Vector3 Ahead(double nx, double ny, double d)       // the point at d from the camera through a point of the screen
            {
                var cam = Camera.main; var r = cam.ViewportPointToRay(new Vector3((float)(nx + 1) / 2, (float)(ny + 1) / 2, 0));
                return cam.transform.position + r.direction.normalized * (float)d;
            }
            void Sky(Action<double, double, double> see, Vector3 p) => see(p.x, p.y, -p.z);
            return new Dictionary<string, Action<Action<double, double, double>>>
            {
                ["school"] = see => { var s = v.School; if (s.Recess >= 1 && s.At != null) see(s.At[0] - .15, s.At[1] + .3, s.At[2] + 1.42); },   // schYardPos (step U648)
                ["boats"] = see => { foreach (var b in v.Rowing.B) if (b.St != "none" && b.G > .9 && b.Rk > .9) see(WX(b.X, b.Z), water + .2, WZ(b.X, b.Z)); },
                ["brf368"] = see => { var b = v.BrookBear; if (b.Shown) see(b.X, b.Y, b.Z); },
                ["rdn357"] = see => { var b = v.BrookSpring; if (b.C != null) see(b.C[0], b.Y, b.C[1]); },
                ["brk353"] = see => { var b = v.Brook; if (b.Shown && b.Pts != null && b.Pts.Count > 0) At(see, b.Pts[b.Pts.Count / 2]); },
                ["hrl334"] = see =>
                {
                    if (herd != null) foreach (var h in herd.Herd) if (h.Rl > 0) see(WX(h.X, h.Z), land.SampleY(h.X, h.Z), WZ(h.X, h.Z));
                    var s = v.Stable.H.Rl > 0 ? v.Stable.B() : null;
                    if (s != null) { var p = Evening.Origin(land, s.I, s.J); see(p[0] + v.Stable.H.X, p[1], p[2] + v.Stable.H.Z); }
                },
                ["brk323"] = see => { var w = v.Whitecaps; for (int k = 0; k < w.NCrest && k < Notebook.LOOK; k++) At(see, w.Crest[k]); },
                ["bog315"] = see => { foreach (var w in v.Wisps.L) if (w.G > .3) see(w.X, w.Y, w.Z); },
                ["bgd307"] = see => { var s = v.SquirrelTag; if (s.St != "off") for (int k = 0; k < s.Shown; k++) At(see, s.Drawn[k]); },
                ["ktn306"] = see => { if (v.CatKittens.MumShown) At(see, v.CatKittens.MumAt); },
                ["mgd302"] = see => { if (v.MagpieTease.DogShown) At(see, v.MagpieTease.DogAt); },
                ["kzt301"] = see => { var g = v.GoatKids; if (g.St != "off") for (int k = 0; k < g.Count; k++) see(g.BodyM[k][12], g.BodyM[k][13], g.BodyM[k][14]); },
                ["kvr299"] = see => { if (v.CatHunt.CatShown) At(see, v.CatHunt.CatAt); },
                ["tlk296"] = see => { var m = v.Midges; if (m.St != "off" && m.Visible) see(m.Cx, m.Gy + 1.7, m.Cz); },
                ["ezh295"] = see => { if (v.DogHedgehog.HogShown) At(see, v.DogHedgehog.HogAt); },
                ["kdr292"] = see => { if (v.CatUpTree.CatShown) At(see, v.CatUpTree.CatAt); },
                ["bsg290"] = see => { if (v.SquirrelMushrooms.SqShown) At(see, v.SquirrelMushrooms.SqAt); },
                ["cloudsh245"] = see =>
                {
                    var c = v.CloudShadows;
                    if (c.K > .5) foreach (var q in c.List) if (TerraMath.JsHypot(q.X - v.Tables.CamX, q.Z - v.Tables.CamZ) < q.S * .45) { see(q.X, c.Y, q.Z); break; }
                },
                ["eclipse243"] = see => { if (v.LunarEclipse.On && v.LunarEclipse.Cov > .9 && v.MoonPath.Vis) At(see, v.MoonPath.At); },
                ["glider222"] = see => { var g = v.Glider; if (g.St != "off" && g.St != "hide") see(g.X + g.Wx, g.Y, g.Z + g.Wz); },
                ["rut202"] = see => { var r = v.DeerRut; if (r.St != "off") foreach (var s in r.S) if (s.Vis > .5) see(WX(s.X, s.Z), land.SampleY(s.X, s.Z) + .4, WZ(s.X, s.Z)); },
                ["exercise186"] = see => { if (exercise != null && exercise.St == "ex") see(WX(exercise.X, exercise.Z), exercise.Gy + .25, WZ(exercise.X, exercise.Z)); },
                ["comet178"] = see => { var c = v.Comet; if (c.K > .4 && c.Vis) Sky(see, Ahead(c.Nx, Comet.NY, v.Tables.CamDist * .5)); },
                ["chafer158"] = see => { var c = v.Chafers; if (c.On) see(WX(c.X, c.Z), c.Gy + .9 * c.S, WZ(c.X, c.Z)); },
                ["moon90"] = see => { if (v.MoonPath.Vis) At(see, v.MoonPath.At); },
                ["kitefest81"] = see => { if (fest != null && fest.On && v.Kids.KiteNk >= 4) At(see, v.Kids.KiteAt[0]); },
                ["storm76"] = see => { if (v.Thunderstorm.Fk > .2) At(see, v.Thunderstorm.At); },
                ["heatflash"] = see => { if (v.HeatLightning.Fk * v.HeatLightning.K > .2) see(v.Tables.CamX, 2, v.Tables.CamZ); },
                ["rainbow"] = see => { var r = v.Rainbow; if (r.On && Rainbow.Fade(r.T, EveningView.Eve) * .85 > .3) { if (r.Top != null) { At(see, r.Top); return; } r.Place(v.Tables.CamYaw, out double x, out double y, out double z); see(x, y + 4, z); } },
                ["murmur"] = see => { var m = v.Murmur; if (m.K > .5 && m.Shown) Sky(see, Ahead(m.ScreenX, Murmur.SCREEN_Y, m.D)); },
                ["mist"] = see => { if (mist != null && mist.Thick > .5) for (int k = 0; k < mist.List.Count && k < 6; k++) see(mist.List[k].X, water + .22, mist.List[k].Z); },
                ["firework"] = see => { var l = v.Salute.Lights; for (int k = 0; k < l.Count && k < 6; k++) see(l[k].X, l[k].Y, l[k].Z); },
                ["moths"] = see => { if (v.Moths.K > .5) foreach (var p in v.Moths.Pos) At(see, p); },
                ["bell"] = see => { if (decor != null) Cells(see, WindDecor.T_BELL, .5); },
                ["star"] = see => { var s = v.FallingStars.S; if (s != null && s.T < 1) { var h = FallingStars.Head(s, s.T); At(see, h); } },
                ["nhall"] = see =>
                {
                    var b = v.NHall.K > .9 ? v.NHall.B() : null;
                    if (b != null) { var p = Evening.Origin(land, b.I, b.J); see(p[0] + NHall.PLAYER[0], p[1] + NHall.PLAYER[1] + .3, p[2] + NHall.PLAYER[2]); }
                },
                ["waterwheel"] = see => Cells(see, 86, .3),
                ["inn"] = see =>
                {
                    var b = v.Inn.B();
                    if (b == null) return;
                    var p = Evening.Origin(land, b.I, b.J);
                    foreach (var g in v.Inn.List) if (g.St == "sit" && g.K > .9) { see(WX(g.X, g.Z), p[1] + .5, WZ(g.X, g.Z)); break; }
                },
                ["stable"] = see => { var c = v.Stable.Cart; if (c.St != "home" && c.K > .5) see(WX(c.X, c.Z), land.SampleY(c.X, c.Z) + .2, WZ(c.X, c.Z)); },
                ["fishjump"] = see => { foreach (var f in v.FishJumps.FishJ) { FishJumps.Pose(f, out double x, out double y, out double z, out _, out _); see(x, y, z); } },
                ["ship"] = see => { if (v.Ship.St != "away") see(v.Ship.X, water, v.Ship.Z); },
            };
        }
    }
}
