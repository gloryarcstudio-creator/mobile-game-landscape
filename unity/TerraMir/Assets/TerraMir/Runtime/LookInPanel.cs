// Step U1187 (Core/Rooms, Core/HouseLife): a look into a house, begun with «Заглянуть» on its card. The roof comes off, the camera stands before it as beside a companion of a walk (CameraRig.WalkWith) and can be turned
// round the room; below stands who is at home and what they do. A touch on somebody there: they wave.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        public const string INSIDES = "TerraMir.Insides";      // step U1199: the kinds of houses the player has looked into
        const string HOMED = "TerraMir.Homegoods", GIFTED = "TerraMir.Gifted", PEEKED = "TerraMir.Peeked", LOOK_HINT = "Проведите пальцем, чтобы обойти дом. Коснитесь жителя, чтобы поздороваться", CASED = "TerraMir.Cased", CASE_HINT = "Коснитесь витрины, чтобы рассмотреть находки", SIGHT_HINT = "Коснитесь макета, летописи, часов, кассы или доски", SIGHTED = "TerraMir.Sighted", STAGE_HINT = "Коснитесь сцены, чтобы похлопать артистам, или афиши, костюмов, самовара", STAGED = "TerraMir.Staged", TOWER_HINT = "Коснитесь фонаря или комнаты, чтобы подойти ближе", TOWERED = "TerraMir.Towered", MILL_HINT = "Коснитесь колёс, жерновов или мешка с мукой, чтобы подойти ближе", MILLED = "TerraMir.Milled", STAR_HINT = "Коснитесь телескопа, планет или карты, чтобы подойти ближе", STARRED = "TerraMir.Starred", BREAD_HINT = "Коснитесь печи, стола или полки, чтобы подойти ближе", BREADED = "TerraMir.Breaded", LOOM_HINT = "Коснитесь станка, прялки или полки, чтобы подойти ближе", LOOMED = "TerraMir.Loomed", JOIN_HINT = "Коснитесь верстака, токарного станка, круга или стульев", JOINED = "TerraMir.Joined", BARN_HINT = "Коснитесь лошади, и она откликнется. Сеновал и сбрую тоже можно рассмотреть", BARNED = "TerraMir.Barned", IRON_HINT = "Коснитесь горна, наковальни, тисков или готовых вещей на стене", IRONED = "TerraMir.Ironed", SAW_HINT = "Коснитесь пилы, брёвен, маховика или готовых досок", SAWN = "TerraMir.Sawn", DEPOT_HINT = "На полках столько, сколько есть у поселения. Коснитесь товара или доски учёта", DEPOTED = "TerraMir.Depoted", BANK_HINT = "Коснитесь сейфа, пресса для марок, ячеек или копилки", BANKED = "TerraMir.Banked"; int showcase = -1; Building lookedIn; string homeSays = ""; float homeSaysNext;

        void LookIn(Building b)
        {
            if (b != null && Invited) { if (b.T == "stable") DayBegan(Freetime.What.Horses); DayBegan(Freetime.What.Rooms); }      // step U1279
            if (b != null && (b.T == Teahouse.KIND || b.T == Wayboard.KIND || b.T == Fableyard.KIND || b.T == Ringyard.KIND || b.T == Grovetable.KIND || b.T == Vatyard.KIND || b.T == Marketstall.KIND || b.T == Shipwrights.KIND)) { SeeYard(b); return; } if (b != null && b.T == Cruise.KIND) { SetOff(b); return; } if (b != null && b.T == Shorecast.KIND) { CastOff(b); return; }      // steps U1228, U1229
            if (sites == null || sites.RoomOf(b) == null) { Toast("В этот дом не заглянуть", false, 2.5f); return; } bool first = Rig.Walk == null; HushStroll(); View.Housewarming?.Inside(b); sites.OpenUp(b); /* step U1199: only now, or leaving the last house closed the next one too */ walker = null; walkerKid = null; beast = null; Draws.Mate = null; lookedIn = b; homeSaysNext = 0; if (View.Peeks.Note(View.Peeks.Inside(b))) { PlayerPrefs.SetString(INSIDES, View.Peeks.Saved); PlayerPrefs.Save(); } View.Lantern?.With(null, null, null);
            var at = new Company { Room = RoomFar(b), Size = 1, Hides = sites.Hides(b), Barred = sites.Before(b), Tower = SiteView.High(b) }; if (at.Tower) at.Aside = 0; if (SiteView.Long(b) && Screen.height > Screen.width) at.Aside = .2; showcase = -1; sites.Hung = false; hungTurn = 0; if (SiteView.Gazes(b)) Skyglass.Begin(); Rig.WalkWith(p => { if (!sites.CaseAt(b, showcase, p)) sites.RoomAt(b, p); p[1] -= Stylelift(); at.Turn = p[3]; if (hungTurn > 0 && Rig.Walk != null) { hungTurn -= Time.deltaTime; Rig.Walk.Turn(Stroll.Wrap(p[3] - Rig.Walk.Yaw) * (1 - System.Math.Exp(-4 * Time.deltaTime)), 0); } if (b.T == "museum") at.Aside = sites.Hung ? .05 : Stroll.ASIDE; at.Room = RoomFar(b); if (b.T == "house") at.Aside = showcase >= 0 && sites.Loafsight(b) == showcase ? .12 : sites.Hung ? .08 : Stroll.ASIDE; /* step U1243: from before the table, those who eat on both sides of it */ }, sites.Round(b), at); if (b.T == "museum" && PlayerPrefs.GetInt(CASED, 0) < 2) { PlayerPrefs.SetInt(CASED, PlayerPrefs.GetInt(CASED, 0) + 1); Toast(CASE_HINT, false, 5); }
            else if (b.T == "hall" && PlayerPrefs.GetInt(SIGHTED, 0) < 2) { PlayerPrefs.SetInt(SIGHTED, PlayerPrefs.GetInt(SIGHTED, 0) + 1); Toast(SIGHT_HINT, false, 5); }
            else if (b.T == "nhall" && PlayerPrefs.GetInt(STAGED, 0) < 2) { PlayerPrefs.SetInt(STAGED, PlayerPrefs.GetInt(STAGED, 0) + 1); Toast(STAGE_HINT, false, 5); }
            else if (SiteView.Gazes(b)) { if (PlayerPrefs.GetInt(STARRED, 0) < 2) { PlayerPrefs.SetInt(STARRED, PlayerPrefs.GetInt(STARRED, 0) + 1); Toast(STAR_HINT, false, 5); } }
            else if (SiteView.Grinds(b)) { if (PlayerPrefs.GetInt(MILLED, 0) < 2) { PlayerPrefs.SetInt(MILLED, PlayerPrefs.GetInt(MILLED, 0) + 1); Toast(MILL_HINT, false, 5); } }
            else if (at.Tower && PlayerPrefs.GetInt(TOWERED, 0) < 2) { PlayerPrefs.SetInt(TOWERED, PlayerPrefs.GetInt(TOWERED, 0) + 1); Toast(TOWER_HINT, false, 5); }
            else if (b.T == "bakery" && PlayerPrefs.GetInt(BREADED, 0) < 2) { PlayerPrefs.SetInt(BREADED, PlayerPrefs.GetInt(BREADED, 0) + 1); Toast(BREAD_HINT, false, 5); }
            else if (b.T == "stable" && PlayerPrefs.GetInt(BARNED, 0) < 2) { PlayerPrefs.SetInt(BARNED, PlayerPrefs.GetInt(BARNED, 0) + 1); Toast(BARN_HINT, false, 5); }
            else if (b.T == "portbank" && PlayerPrefs.GetInt(BANKED, 0) < 2) { PlayerPrefs.SetInt(BANKED, PlayerPrefs.GetInt(BANKED, 0) + 1); Toast(BANK_HINT, false, 5); }
            else if (b.T == "store" && PlayerPrefs.GetInt(DEPOTED, 0) < 2) { PlayerPrefs.SetInt(DEPOTED, PlayerPrefs.GetInt(DEPOTED, 0) + 1); Toast(DEPOT_HINT, false, 5); }
            else if (b.T == "sawmill" && PlayerPrefs.GetInt(SAWN, 0) < 2) { PlayerPrefs.SetInt(SAWN, PlayerPrefs.GetInt(SAWN, 0) + 1); Toast(SAW_HINT, false, 5); }
            else if (b.T == "tools" && PlayerPrefs.GetInt(IRONED, 0) < 2) { PlayerPrefs.SetInt(IRONED, PlayerPrefs.GetInt(IRONED, 0) + 1); Toast(IRON_HINT, false, 5); }
            else if (b.T == "carpenter" && PlayerPrefs.GetInt(JOINED, 0) < 2) { PlayerPrefs.SetInt(JOINED, PlayerPrefs.GetInt(JOINED, 0) + 1); Toast(JOIN_HINT, false, 5); }
            else if (b.T == "weaver" && PlayerPrefs.GetInt(LOOMED, 0) < 2) { PlayerPrefs.SetInt(LOOMED, PlayerPrefs.GetInt(LOOMED, 0) + 1); Toast(LOOM_HINT, false, 5); }
            else if (b.T == "house" && PlayerPrefs.GetInt(GIFTED, 0) < 4 && Core.Rooms.Presents(Core.Rooms.Furnished(sites.RoomOf(b), View.Sites, b)) is string given && given != "") { PlayerPrefs.SetInt(GIFTED, PlayerPrefs.GetInt(GIFTED, 0) + 1); Toast(given, false, 6); }      // step U1210
            else if (b.T == "house" && PlayerPrefs.GetInt(PEEKED, 0) > 0 && PlayerPrefs.GetInt(HOMED, 0) < 2 && Core.Rooms.Whence(Core.Rooms.Furnished(sites.RoomOf(b), View.Sites, b)) is string whence && whence != "") { PlayerPrefs.SetInt(HOMED, PlayerPrefs.GetInt(HOMED, 0) + 1); Toast(whence, false, 5); }      // step U1200
            else if (first && PlayerPrefs.GetInt(PEEKED, 0) < 3) { PlayerPrefs.SetInt(PEEKED, PlayerPrefs.GetInt(PEEKED, 0) + 1); Toast(LOOK_HINT, false, 5); }
        }
        // on an upright screen the room is as wide as the picture only from farther away
        public const double TowerFar = 4.2;      // step U1195: the whole tower from its foot to its tip
        static double RoomFar(Building b) => SiteView.High(b) ? SiteView.TowerFar(b) : (!SiteView.Long(b) ? 1 : Screen.height > Screen.width ? 1.30 : b.T == "nhall" ? 1.56 : 1.72) * System.Math.Max(2.35, 1.80 / (.85 * Mathf.Max(.3f, (float)Screen.width / Mathf.Max(1, Screen.height))));
        void LeaveHouse() { if (lookedIn == null) return; CloseScope(); CloseBake(); foalNames = false; ShutStyle(); ShutOrder(); View.Stablemates.Fresh = -1; if (SiteView.Gazes(lookedIn)) Skyglass.Clear(); lookedIn = null; if (sites != null) sites.OpenUp(null); if (toastMsg == LOOK_HINT || toastMsg == CASE_HINT || toastMsg == SIGHT_HINT || toastMsg == STAGE_HINT || toastMsg == TOWER_HINT || toastMsg == MILL_HINT || toastMsg == STAR_HINT || toastMsg == BREAD_HINT || toastMsg == LOOM_HINT || toastMsg == JOIN_HINT || toastMsg == BARN_HINT || toastMsg == IRON_HINT || toastMsg == SAW_HINT || toastMsg == DEPOT_HINT || toastMsg == BANK_HINT) toastUntil = 0; }
        void EndLook() { var b = lookedIn; LeaveHouse(); Rig.WalkEnd(); selB = b; BackToFree(); }

        // the nearest house that was not looked into lately; first those where somebody is at home
        void NextHouse()
        {
            var from = lookedIn; var best = View.Peeks.Other(from, View.Sites.List, b => TerraMath.JsHypot(b.I - from.I, b.J - from.J));
            if (best == null) Toast("Других домов рядом нет", false, 2.5f); else LookIn(best);
        }

        // step U1191: up to a case of the museum, or back (-1): the camera stands a third as far from it as from the room
        const double ATCASE = .34; double Closer => lookedIn != null && lookedIn.T == "house" ? sites.Loafsight(lookedIn) == showcase ? .44 : sites.Picsight(lookedIn) == showcase ? artNear : .27 : lookedIn != null && lookedIn.T == "stable" ? .40 : lookedIn != null && SiteView.Crafts(lookedIn) ? .56 : lookedIn != null && lookedIn.T == "hall" ? showcase == 0 ? .40 : .34 : lookedIn != null && lookedIn.T == "nhall" ? showcase == 0 ? .50 : .24 : SiteView.Gazes(lookedIn) ? showcase == 0 ? .62 : .46 : SiteView.Grinds(lookedIn) ? .42 : SiteView.High(lookedIn) ? showcase == 0 ? .40 : .56 : showcase == Core.Rooms.STONECASE ? .25 : ATCASE;
        // what can be touched in a room beside the people: a place each (Core/Council, Core/Concert); null: none
        double[][] SightsOf(Building b) => b.T == "house" ? sites?.GiftsAt(b) : b.T == "portbank" ? Core.Rooms.BANKSIGHTS : b.T == "store" ? Core.Rooms.STORESIGHTS : b.T == "sawmill" ? Core.Rooms.SAWSIGHTS : b.T == "tools" ? Core.Rooms.IRONSIGHTS : b.T == "stable" ? Core.Rooms.BARNSIGHTS : b.T == "carpenter" ? Core.Rooms.JOINSIGHTS : b.T == "weaver" ? Core.Rooms.LOOMSIGHTS : b.T == "bakery" ? Core.Rooms.BREADSIGHTS : b.T == "hall" ? Core.Rooms.SIGHTS : b.T == "nhall" ? Core.Rooms.STAGESIGHTS : SiteView.Gazes(b) ? Core.Rooms.SKYSIGHTS : SiteView.Grinds(b) ? Core.Rooms.MILLSIGHTS : SiteView.High(b) ? Core.Rooms.TOWERSIGHTS : null;
        double hungPitch; float hungTurn;      // step U1272: before the case on the wall the camera comes round to its front, and lower
        void Showcase(int set) { if (set == showcase || Rig.Walk == null) return; double all = RoomFar(lookedIn), was = showcase < 0 ? all : all * Closer; showcase = set; if (lookedIn.T == "house" && set >= 0 && set == sites.Picsight(lookedIn)) artNear = View.ArtComes == lookedIn || View.AtHome != null && View.AtHome.ArtNew ? .42 : .31; bool hung = lookedIn.T == "museum" && set == Core.Rooms.STONECASE || lookedIn.T == "house" && set >= 0 && set == sites.Picsight(lookedIn); if (hung != sites.Hung) { if (hung) hungPitch = Rig.Walk.Pitch; Rig.Walk.Turn(0, (hung ? lookedIn.T == "house" ? .54 : .46 : hungPitch) - Rig.Walk.Pitch); hungTurn = hung ? 1.6f : 0; } sites.Hung = hung; double to = set < 0 ? all : all * Closer; homeSaysNext = 0; if (was != to) Rig.Walk.Resize(was, to); SoundView.Now?.Sounds.Tap(); }
        int CaseUnder(Vector2 screen, Matrix4x4 room)
        {
            var sights = SightsOf(lookedIn); bool rules = sights != null; int best = -1; float near = 1e9f; for (int k = 0; k < (rules ? sights.Length : Journal.FINDS.Length + 1); k++) { var c = rules ? sights[k] : Core.Rooms.Case(k); double about = lookedIn.T == "nhall" && k == 0 ? .52 : lookedIn.T == "stable" ? .24 : SiteView.High(lookedIn) ? k == 0 ? .24 : .34 : .16; var p = cam.WorldToScreenPoint(room.MultiplyPoint3x4(LandView.ToWorld(c[0], c[1] - .03, c[2]))); var side = cam.WorldToScreenPoint(room.MultiplyPoint3x4(LandView.ToWorld(c[0] + about, c[1] - .03, c[2]))); if (p.z <= 0) continue; float r = Mathf.Max(30 * U, (side - p).magnitude), d = ((Vector2)p - screen).magnitude; if (d < r && d < near) { near = d; best = k; } }
            return best;
        }
        void TapHouse(Vector2 screen)
        {
            var home = View.AtHome; if (scope != null || Bakes || home == null || !sites.Within(lookedIn, out var room, out _)) return; HouseLife.One who = null; float best = 34 * U * 34 * U;
            foreach (var o in home.List) { if (o.Comes > 0) continue; var p = cam.WorldToScreenPoint(room.MultiplyPoint3x4(LandView.ToWorld(o.U, o.Lift + (o.Child ? .16 : .26), o.W))); float d = (p.x - screen.x) * (p.x - screen.x) + (p.y - screen.y) * (p.y - screen.y); if (p.z > 0 && d < best) { best = d; who = o; } }
            if (home.Cat != null) { var c = home.Cat; var p = cam.WorldToScreenPoint(room.MultiplyPoint3x4(LandView.ToWorld(c.U, c.Lift + .05, c.W))); float d = (p.x - screen.x) * (p.x - screen.x) + (p.y - screen.y) * (p.y - screen.y); if (p.z > 0 && d < best) { home.Stroke(); if (c.Bird) SoundView.Now?.Sounds.Tap(); else SoundView.Now?.Voice("Purr"); return; } }
            if (home.Bank != null) { var g = Core.Rooms.PIGAT; var p = cam.WorldToScreenPoint(room.MultiplyPoint3x4(LandView.ToWorld(g[0], Core.Rooms.PIGY + .022, g[1]))); if (p.z > 0 && (p.x - screen.x) * (p.x - screen.x) + (p.y - screen.y) * (p.y - screen.y) < Mathf.Min(best, 22 * U * 22 * U)) { home.Jingle(); if (showcase != 5) Showcase(5); return; } }
            if (home.Depot != null && home.Depot.Mouse > .1) { var c = HouseLife.Mousespot(home.Depot); var p = cam.WorldToScreenPoint(room.MultiplyPoint3x4(LandView.ToWorld(c[0], .012, c[2]))); if (p.z > 0 && (p.x - screen.x) * (p.x - screen.x) + (p.y - screen.y) * (p.y - screen.y) < Mathf.Min(best, 20 * U * 20 * U)) { home.Shoo(); return; } }
            if (who == null && (lookedIn.T == "museum" || SightsOf(lookedIn) != null)) { int set = CaseUnder(screen, room); if (set == 0 && showcase == 0 && SiteView.Gazes(lookedIn)) { OpenScope(); return; } if (home.Barn != null && set >= 0 && set < 3) { home.Hail(set); SoundView.Now?.Voice("Neigh"); if (showcase != set) Showcase(set); return; } if (set == 0 && home.Show != null) { home.Applaud(); if (showcase == 0) { SoundView.Now?.Sounds.Tap(); return; } } if (set >= 0 || showcase >= 0) { Showcase(set == showcase ? -1 : set); return; } }
            if (who == null) { if (HouseUnder(screen) is Building other && other != lookedIn) { SoundView.Now?.Sounds.Tap(); LookIn(other); } return; } who.Greets = 2.4; SoundView.Now?.Sounds.Tap(); AnswerView.Now?.Greet(who.K, who.Child);
        }

        // the nearest house under the finger that can be looked into
        Building HouseUnder(Vector2 screen)
        {
            Building best = null; float near = 1e9f; foreach (var b in View.Sites.List)
            {
                if (!sites.CanLook(b) || View.Lands.Hidden(View.Land.Idx(b.I, b.J)) || TerraMath.JsHypot(b.I - lookedIn.I, b.J - lookedIn.J) > 30) continue; double x = b.I + 1 + TerraMath.Wdx(b.I + 1, b.J + 1), z = b.J + 1 + TerraMath.Wdz(b.I + 1, b.J + 1); var mid = LandView.ToWorld(x, View.Land.StandY(b.I + 1, b.J + 1) + .55, z);
                var p = cam.WorldToScreenPoint(mid); var side = cam.WorldToScreenPoint(mid + cam.transform.right * .72f); if (p.z <= 0 || p.z >= near) continue; float r = Mathf.Abs(side.x - p.x); if ((p.x - screen.x) * (p.x - screen.x) + (p.y - screen.y) * (p.y - screen.y) < r * r) { near = p.z; best = b; }
            }
            return best;
        }

        void DrawLook(float u, float left, float right, float top, float bottom)
        {
            var b = lookedIn; bool lays = Event.current.type == EventType.Layout; if (sites == null || !sites.CanLook(b) || !View.Sites.List.Contains(b)) { if (lays) EndLook(); return; }
            if (scope != null) { DrawScope(u, left, right, top, bottom); return; } if (Bakes) { DrawBake(u, left, right, top, bottom); return; } if (Key(new Rect(left, top, 128 * u, 38 * u), "home", "Закончить")) { EndLook(); return; }
            float s = 44 * u, w = 178 * u; if (Key(new Rect(right - w, bottom - s, w, s), "next", "Другой дом")) { NextHouse(); return; }
            if (SiteView.Gazes(b) && Key(new Rect(right - w, bottom - 2 * s - 8 * u, w, s), "eye", "В телескоп")) { OpenScope(); return; }      // step U1218
            if (b.T == "portbank" && View.AtHome?.Bank is HouseLife.Bankwork till && till.Ready > 0 && Key(new Rect(right - w, bottom - 2 * s - 8 * u, w, s), "seal", "Забрать " + till.Ready)) { Fetchmarks(View.AtHome); return; }      // step U1248
            if (b.T == "store" && Key(new Rect(right - w, bottom - 2 * s - 8 * u, w, s), "wood", "Запасы")) { freeBack = false; EndLook(); selB = null; stocksOpen = true; return; }      // step U1247: what is missing and who can bring it
            if (b.T == "bakery" && View.Bakehour != null && Key(new Rect(right - w, bottom - 3 * s - 16 * u, w, s), "kiln", "Испечь")) { bakeAsks = 8; return; }      // step U1242
            if (StyleKeys(b, u, left, right - w - 8 * u, bottom, right, w, s)) return;      // step U1222
            if (OrderKeys(b, u, left, right - w - 8 * u, bottom, right, w, s)) return;      // step U1224
            if (b.T == "museum" && Key(new Rect(right - w, bottom - 2 * s - 8 * u, w, s), "chest", "Коллекции")) { freeBack = false; EndLook(); selB = null; OpenFreetime(); freeTab = Freetime.GROUPS; curioLooks = false; return; }      // step U1272: what was gathered in all the pastimes
            if (b.T == "stable") { if (BarnKeys(right, bottom, w, s, u)) return; Courting(u); }      // step U1221
            if (Key(new Rect(right - w - 8 * u - s, bottom - s, s, s), "shutter", "", false, true, false, "Снимок")) { OpenSnap(); return; } if (styleOpen && b.T == "house" && showcase >= 0) Showcase(-1); if (styleOpen || orderOpen) return;
            CardStyles(u); var home = View.AtHome; if (b.T == "store" && lays) sites.Stock(home); if (b.T == "portbank" && home?.Bank != null) { home.Bank.Shown = showcase == 0; if (lays) sites.Cash(home); } if (folkView == null) folkView = Object.FindFirstObjectByType<FolkView>(); if (lays && Time.unscaledTime >= homeSaysNext) { homeSaysNext = Time.unscaledTime + .5f; homeSays = showcase < 0 ? Said(b, home) : b.T == "house" ? sites.Picsight(b) == showcase ? Artbook.ABOUT[sites.PictureOf(b).Sheet] : sites.Loafsight(b) == showcase ? Treatloaf.Read(b.Loaf).Told(Construction.Clock()) : Claypot.Read(b.Pot) is Claypot own ? b.Posy != null ? "В нём букет от вас: " + Ownbed.Words(b.Posy) : Pottery.Given(own) : Ownbed.Given(b.Posy) : b.T == "hall" ? Sighted() : b.T == "nhall" ? Staged(home) : SiteView.Gazes(b) ? SiteView.Starred(home, showcase) : SiteView.Grinds(b) ? SiteView.Milled(home, showcase) : SiteView.High(b) ? Towered() : b.T == "bakery" ? Baked(home) : b.T == "weaver" ? Woven(home) : b.T == "carpenter" ? Joined(home) : b.T == "stable" ? Friendly() : b.T == "tools" ? SiteView.Forged(home, showcase) : b.T == "portbank" ? sites.Cashed(home, showcase) : b.T == "store" ? sites.Depoted(showcase) : b.T == "sawmill" ? SiteView.Sawed(home, showcase) : Cased(); }
            var who = home != null ? home.List : null; bool rules = SightsOf(b) != null, cased = showcase >= 0 && !rules && View.Folk.Journal != null; int faces = cased ? showcase == Core.Rooms.STONECASE ? 0 : 4 : rules && showcase >= 0 ? 0 : who == null ? 0 : Mathf.Min(4, who.FindAll(o => o.G == null).Count); float pic = 42 * u, pad = 7 * u, most = right - w - 24 * u - s - left - 3 * pad - 6 * u, side = faces * (pic + 3 * u); if (side > most * .5f) { faces = Mathf.Max(0, (int)(most * .5f / (pic + 3 * u))); side = faces * (pic + 3 * u); }
            string name = cased ? showcase == Core.Rooms.STONECASE ? "Тайны камней" : Journal.FINDS[showcase].Name : rules && showcase >= 0 ? b.T == "house" ? sites.Picsight(b) == showcase ? "«" + Artbook.Name(sites.PictureOf(b).Sheet) + "» от вас" : sites.Loafsight(b) == showcase ? Treatloaf.Read(b.Loaf).Title : Claypot.Read(b.Pot)?.Name ?? Ownbed.NOSEGAY : (b.T == "hall" ? SIGHTNAMES : SiteView.Gazes(b) ? SiteView.SKYNAMES : SiteView.Grinds(b) ? SiteView.MILLNAMES : SiteView.High(b) ? TOWERNAMES : b.T == "bakery" ? BREADNAMES : b.T == "weaver" ? LOOMNAMES : b.T == "carpenter" ? JOINNAMES : b.T == "stable" ? SiteView.BARNNAMES : b.T == "portbank" ? SiteView.BANKNAMES : b.T == "store" ? SiteView.DEPOTNAMES : b.T == "sawmill" ? SiteView.SAWNAMES : b.T == "tools" ? SiteView.IRONNAMES : STAGENAMES)[showcase] : Construction.DisplayName(b); bool mated = b.T == "stable" && showcase >= 0 && showcase < 3; if (mated && showcase == 0) name += " и " + View.Stablemates.Foalname; float named = titleStyle.CalcSize(new GUIContent(name)).x; float tw = Mathf.Min(most - side, Mathf.Max(named + (mated ? Heartsw(u) : 0), bcardLine.CalcSize(new GUIContent(homeSays)).x + 2 * u)), lh = bcardLine.CalcHeight(new GUIContent(homeSays), tw), h = Mathf.Max(pic, 22 * u + lh) + 2 * pad;
            var bar = new Rect(left, bottom - h, side + tw + 2 * pad + (faces > 0 ? pad : 0) + 6 * u, h); drawn.Add(bar); IslandUI.Lay(bar, box);
            if (cased) { finds ??= new FindPictures(); for (int k = 0; k < faces; k++) { bool got = (View.Folk.Journal.Finds[showcase] >> k & 1) != 0; var pic1 = finds.Of(showcase, k); var was = GUI.color; if (!got) GUI.color = new Color(.12f, .10f, .08f, .28f); if (pic1 != null) GUI.DrawTexture(new Rect(left + pad + k * (pic + 3 * u), bar.y + (h - pic) * .5f, pic, pic), pic1); GUI.color = was; } }
            else for (int k = 0, q = 0; k < faces && q < who.Count; k++, q++) { while (q < who.Count - 1 && who[q].G != null) q++; var o = who[q]; var face = folkView == null ? null : o.Child ? folkView.Face(o.H) : folkView.Face(o.K); if (face != null) GUI.DrawTexture(new Rect(left + pad + k * (pic + 3 * u), bar.y + (h - pic) * .5f, pic, pic), face); }
            float x = left + side + (faces > 0 ? 2 * pad : pad) + 2 * u, y = bar.y + (h - 22 * u - lh) * .5f - 1 * u; labelBold.normal.textColor = IslandUI.Ink; GUI.Label(new Rect(x, y, tw, Lettering.High(titleStyle, 22 * u)), name, titleStyle); GUI.Label(new Rect(x, y + 22 * u, tw, lh), homeSays, bcardLine); if (mated) { Heartrow(new Rect(x + named, y, Heartsw(u), Lettering.High(titleStyle, 22 * u)), u); if (foalNames) FoalChips(left, right - w - 8 * u, bar.y - 8 * u, u); } if (b.T == "store") Depotchips(left, right - w - 8 * u, bar.y - 8 * u, u); if (b.T == "portbank") Bankchips(home, left, right - w - 8 * u, bar.y - 8 * u, u);
        }
        // step U1193: what the things in the hall say: the model, the chronicle, the clock, the chest, the board
        static readonly string[] SIGHTNAMES = { "Макет островов", "Летопись", "Башенные часы", "Касса", "Доска просьб" };
        string Sighted()
        {
            switch (showcase)
            {
                case 0: { int built = View.Sites.List.FindAll(q => q.Done && !q.Ruin).Count, open = 0; for (int k = 0; k < View.Lands.Open.Length; k++) if (View.Lands.LandOpen(k)) open++; return "Построек: " + built + ", открыто земель: " + open + " из " + View.Lands.Open.Length + (open < View.Lands.Open.Length ? ". Под ватой то, что ещё не открыто" : ""); }
                case 1: { var c = View.Chronicle; return c == null || c.List.Count == 0 ? "Страницы пока пустые" : c.Count() + ". Последняя: " + c.List[c.List.Count - 1].Text; }
                case 2: { var t = System.DateTime.Now; return "Сейчас " + t.Hour + ":" + t.Minute.ToString("00") + ". Гири тянут стрелки на башне"; }
                case 3: { int coins = View.Sites.Campaign.Active ? View.Sites.Campaign.Waiting(View.Sites.NowSeconds()) : 0; return coins > 0 ? "Ждёт " + coins + " " + IslandCampaign.CoinWord(coins) + " с мест досуга" : "Пока пусто: монеты приносят места досуга"; }
                default: return View.Wishes != null && View.Wishes.Now != null ? View.Wishes.Now.t : Wishes.NONE;
            }
        }
        // step U1194: the same in the people's hall: the stage, the playbill, the costumes, the samovar
        static readonly string[] STAGENAMES = { "Сцена", "Афиша", "Костюмы", "Самовар" };
        string Staged(HouseLife home)
        {
            switch (showcase) { case 0: return home != null ? home.Words() : ""; case 1: return "Сегодня в программе: " + string.Join("; ", HouseLife.BILL); case 2: return "Король, моряк, царевна, капитан, пчела и скоморох ждут своего выхода"; default: return EveningView.Eve > .45 ? "После концерта все пьют чай с пирогом" : "В перерыве наливают чай с пирогом"; }
        }
        // step U1195: the same in the lighthouse: the lens, the watch room, the room below
        static readonly string[] TOWERNAMES = { "Фонарь маяка", "Вахтенная комната", "Нижняя комната" };
        string Towered() => showcase == 0 ? EveningView.Eve > .45 ? "Лампа зажжена: линза собирает её свет в луч над морем" : "Линза делает оборот за девять секунд. Вечером она соберёт свет лампы в луч" : showcase == 1 ? "Журнал, карта островов и механизм: гиря опускается и вращает линзу" : "Печка с чайником, канаты, бочки и масло для лампы";
        // step U1196: the same in the bakery: the oven, the table, the shelves
        static readonly string[] BREADNAMES = { "Печь", "Стол пекаря", "Полка с хлебом" };
        static string Loaves(int n) => n + " " + (n % 10 == 1 && n % 100 != 11 ? "хлеб" : n % 10 > 1 && n % 10 < 5 && (n % 100 < 12 || n % 100 > 14) ? "хлеба" : "хлебов");
        string Baked(HouseLife home)
        {
            var c = home?.Bakes; if (c == null) return ""; int oven = c.On(HouseLife.Lies.Oven), board = c.On(HouseLife.Lies.Board), rack = c.On(HouseLife.Lies.Rack); if (showcase == 0) return oven == 0 ? "Дрова горят, печь ждёт следующий хлеб" : c.Now == HouseLife.Batch.Bake ? "В печи " + Loaves(oven) + (c.T < 8 ? ": только посадили" : c.T < 19 ? ": корочка румянится" : ": почти готово") : "В печи " + Loaves(oven);
            return showcase == 1 ? board == 0 ? "Мука, скалка и тесто для следующего хлеба" : c.Now == HouseLife.Batch.Shape || c.Now == HouseLife.Batch.Load ? "На доске " + Loaves(board) + " из сырого теста" : "На доске " + Loaves(board) + " прямо из печи" : rack == 0 ? "Всё раскупили, скоро испекут ещё" : "На полке " + Loaves(rack) + ", ещё тёплые";
        }
        // step U1198: the same in the joiner's house: the bench, the lathe, the stand, the finished chairs
        static readonly string[] JOINNAMES = { "Верстак", "Токарный станок", "Круг для покраски", "Готовые стулья" }, STAINNAMES = { "морской", "медовый", "коралловый", "луговой" };
        static string Counted(int n, string one, string few, string many) => n + " " + (n % 10 == 1 && n % 100 != 11 ? one : n % 10 > 1 && n % 10 < 5 && (n % 100 < 12 || n % 100 > 14) ? few : many);
        string Joined(HouseLife home)
        {
            var c = home?.Make; if (c == null) return ""; if (showcase == 0) return c.Now switch { HouseLife.Joinsteps.Plane => "Доску строгают, стружка летит на пол", HouseLife.Joinsteps.Saw => "От доски отпиливают сиденье", HouseLife.Joinsteps.Cut => "Из обрезка вырезают спинку", HouseLife.Joinsteps.Ready => "Сиденье и спинка готовы", _ => c.Seat != null && c.Backs >= 1 ? "Сиденье и спинка готовы" : "На верстаке лежит новая доска" };
            if (showcase == 1) return c.Sands ? "Ножку шлифуют до блеска" : c.Rests1 > 0 ? "Ставят новую заготовку" : "Ножка выточена на " + (int)(c.Leg * 100) + " %, в кадке ещё " + c.Legs; if (showcase == 3) { int n = c.On(HouseLife.Rests.Shelf); return n == 0 ? "Все стулья разобрали, скоро сделают ещё" : "На помосте " + Counted(n, "стул", "стула", "стульев"); }
            return c.Built < 0 ? "Круг свободен, ждёт следующий стул" : !c.Whole ? "Стул собирают из девяти частей" : c.Painted ? "Стул готов, краска сохнет" : "Красят в " + STAINNAMES[c.Stain] + " цвет: готово " + (int)(c.Coat / HouseLife.COATS * 100) + " %";
        }
        // step U1197: the same in the weaver's house: the loom, the wheel, the shelf
        static readonly string[] LOOMNAMES = { "Ткацкий станок", "Прялка", "Полка с половиками" }, RUGNAMES = { "«Морской»", "«Черепичный»", "«Луговой»", "«Лавандовый»" };
        static string Rugs(int n) => n + " " + (n % 10 == 1 && n % 100 != 11 ? "половик" : n % 10 > 1 && n % 10 < 5 && (n % 100 < 12 || n % 100 > 14) ? "половика" : "половиков");
        string Woven(HouseLife home)
        {
            var c = home?.Web; if (c == null) return ""; int shelf = c.On(HouseLife.Rests.Shelf), part = (int)(c.Rows / Core.Rooms.RUGROWS * 100); if (showcase == 0) return c.Now == HouseLife.Webs.Weave ? "Ткут половик " + RUGNAMES[c.Dye] + ": готово " + part + " %" : c.Now == HouseLife.Webs.Roll ? "Половик " + RUGNAMES[c.Dye] + " готов" : "Для нового половика заправляют нить";
            return showcase == 1 ? c.Changes > 0 ? "Катушка полная, её меняют" : "Из белой шерсти тянется нить, катушка полна на " + (int)(c.Bobbin * 100) + " %" : shelf == 0 ? "Всё разобрали, скоро соткут ещё" : "На полке " + Rugs(shelf);
        }
        // what lies in the case the camera stands at, and who may find what is missing
        string Cased()
        {
            if (showcase == Core.Rooms.STONECASE) return Geodebook.Read(PlayerPrefs.GetString(STONES, "")).Tells(); var jr = View.Folk.Journal; if (jr == null) return ""; var F = Journal.FINDS[showcase]; int n = jr.FindCount(showcase); var have = new List<string>(); for (int k = 0; k < 4; k++) if ((jr.Finds[showcase] >> k & 1) != 0) have.Add(F.Items[k]);
            return n == 4 ? "Собрано всё: " + string.Join(", ", have) : "Собрано " + n + " из 4" + (n > 0 ? ": " + string.Join(", ", have) : "") + ". Остальное " + F.Who;
        }
        // who is at home and what they do; of the others who live there what they are busy with
        string Said(Building b, HouseLife home)
        {
            if (home != null && home.List.Count > 0) return home.Words(); if (b.T == "museum") return "В кабинете сейчас тихо"; if (b.T == "hall") return "В зале тихо, только тикают часы"; if (b.T == "inn") return "В зале пока никого, только потрескивает очаг"; if (b.T == "nhall") return "На сцене пока никого"; if (b.T == "portbank") return "Кассир отошёл, сейф заперт"; if (b.T == "store") return "Кладовщик отошёл, на полках всё на своих местах"; if (b.T == "bakery") return "Пекарь отошёл, печь ещё горячая"; if (b.T == "weaver") return "Никого нет, челнок лежит на станке"; if (b.T == "stable") return "Конюхи отошли, лошади хрустят сеном"; if (b.T == "carpenter") return "Столяр отошёл, пахнет свежей стружкой"; if (SiteView.Gazes(b)) return "Звездочёт отошёл, телескоп ждёт вечера"; if (SiteView.Grinds(b)) return "Мельник отошёл, жернова ещё крутятся"; if (SiteView.High(b)) return "Смотрители ушли, механизм ещё тикает"; if (b.T == "school") return EveningView.Eve < .45 ? "В классе пока никого: дети ещё гуляют" : "Уроки закончились, в классе тихо"; var live = View.Sites.HomeFolk(b); if (live.Count == 0) return "Здесь пока никто не живёт"; var busy = new List<string>(); foreach (int k in live) if (busy.Count < 2) busy.Add(Folk.Name(k) + " " + View.Doings.Now(View.Folk.People[k])); return "Никого нет дома: " + string.Join(", ", busy);
        }
    }
}
