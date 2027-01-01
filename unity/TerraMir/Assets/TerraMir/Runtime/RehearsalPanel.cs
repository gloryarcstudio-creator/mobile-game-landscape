// Step U866: what the game does when it tries itself out (Runtime/Rehearsal): every sheet opened, every building and many residents looked at, a flight over the valley, an evening and a night.
// The stand goes through the same steps with rehearse=1.
using System;
using System.Collections.Generic;
using System.Linq;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        const string HELDNEWS = "Проверка: эта новость ждала, пока игра закончится";
        public struct Trial { public string Name; public Action Do; public int Frames; public bool Shot, Blind; public Func<bool> Until; }      // Frames: how long it is looked at; Shot: a picture is taken; Blind: only time passes, nothing is drawn; Until: it may end before Frames

        // step U912: on a walk, where its companion is in the picture and how much of them is there
        public string WalkLine()
        {
            if (Rig.Walk == null) return null; if (beast != null && View.Touch != null && View.Touch.K >= 0)      // step U916: an animal too, and whether it is still there
            {
                var t = View.Touch; var p = Camera.main != null ? Camera.main.WorldToScreenPoint(LandView.ToWorld(t.X, t.Y, t.Z)) : Vector3.zero;
                return "beside " + View.Notebook.List[t.K].k + " at " + p.x.ToString("0") + "," + (Screen.height - p.y).ToString("0") + " of the picture, " + Rig.Walk.Dist.ToString("0.0") + " away, " + Rig.Walk.Pitch.ToString("0.00") + " high, " + (t.Gone > 0 ? "gone for " + t.Gone.ToString("0.0") + " s" : "there");
            }
            if (walker == null) return null; int k = View.Folk.People.IndexOf(walker); if (k < 0) return "beside somebody who is no longer here"; Folk.Drawn(walker, out double x, out double y, out double z); var at = Camera.main != null ? Camera.main.WorldToScreenPoint(LandView.ToWorld(x, y + .3, z)) : Vector3.zero;
            return "beside " + Folk.Name(k) + " (" + walker.State + " " + View.Doings?.SceneOf?.Invoke(walker)?.GetType().Name + ") at " + at.x.ToString("0") + "," + (Screen.height - at.y).ToString("0") + " of the picture, " + Rig.Walk.Dist.ToString("0.0") + " away, " + Rig.Walk.Pitch.ToString("0.00") + " high, " + (y - View.Land.Underfoot(x, z)).ToString("0.00") + " over the ground";
        }
        // each step begins with everything closed
        public IEnumerable<Trial> Rehearsal()
        {
            Trial T(string name, Action act, int frames = 3, bool shot = true) => new Trial { Name = name, Frames = frames, Shot = shot, Do = () => { Shut(); Rig.Cut(); act(); } };
            yield return new Trial { Name = "start", Do = () => { }, Frames = 25, Shot = true };
            if (landing > 0)      // step U1203
            {
                yield return new Trial { Name = "sails", Do = () => { }, Frames = 600, Blind = true, Until = () => landing == 0 || View.Landfall.Riders.Exists(r => r.St == "leap" || r.St == "ashore") }; yield return new Trial { Name = "landing", Do = () => { }, Frames = 4, Shot = true };
                yield return new Trial { Name = "walks", Do = () => { }, Frames = 900, Blind = true, Until = () => landing == 0 || View.Landfall.Riders.Exists(r => r.St == "there" && r.T > .6) }; yield return new Trial { Name = "landing-hall", Do = () => { }, Frames = 4, Shot = true };
            }
            yield return T("valley", () => Rig.Here(), 5);
            yield return T("menu", () => settingsOpen = true); yield return T("how", () => { howOpen = true; howNew = false; }); yield return T("news", () => OpenUpdates(0, Updates.MOST)); yield return T("freetime", OpenFreetime, 40); yield return new Trial { Name = "freetime-low", Do = () => jScroll.y = 1e4f, Frames = 20, Shot = true }; yield return T("move-world", OpenMove); yield return T("stocks", () => stocksOpen = true);
            yield return T("shop", () => shopOpen = true);
            yield return T("hello", () => helloOpen = true); if (Away.Of(View.Sites, 0, 172800) is Away back) yield return T("welcome", () => Welcome(back));      // step U967: the sheets with a painted head
            if (View.Sites.Campaign.Active) yield return T("stage", () => { stageShown = Mathf.Max(1, View.Sites.Campaign.Stage); stageRows = Milestones.Of(View.Sites, stageShown); stageOpen = true; stageScroll = Vector2.zero; stageFrom = Time.unscaledTime; });
            Action Look(double x, double z, float d) => () => { Rig.tx = (float)x; Rig.tz = (float)z; Rig.dist = d; Rig.Apply(); };
            yield return T("look-ground", Look(13, 18, 9), 6);
            if (View.Ship != null && View.Ship.PierSpot(out double px, out double pz))      // step U882: the trade ship is let in at once
                yield return T("look-ship", () => { for (int k = 0; k < 4000 && View.Ship.St != "dock"; k++) View.Ship.Update(k == 0 ? 600 : .1); Look(px, pz, 11)(); }, 12);
            if (View.Sites.Hall != null) { var hall = View.Sites.Hall; yield return new Trial { Name = "feast", Do = () => { Shut(); View.Folk.StartFest(60); }, Frames = 250, Blind = true }; yield return T("look-feast", Look(hall.I + 1, hall.J + 2, 12), 5); }      // step U883
            for (int k = 0; k < 4; k++) { int tab = k; yield return T("settlement-" + k, () => OpenCampaign(tab)); }
            for (int k = 0; k < (Post ? 4 : 3); k++) { int tab = k; yield return T("journal-" + k, () => { OpenJournal(); jTab = tab; }); }
            if (View.Chronicle != null) yield return T("chronicle", () => { OpenJournal(); chronOpen = true; });
            if (View.Notebook != null && View.Notebook.Open) { yield return T("notebook", OpenBook); for (int g = 0; g < View.Notebook.Groups.Length; g++) { int group = g; yield return T("notebook-" + g, () => { OpenBook(); bookGroup = group; }, g == 0 ? 24 : 3, g == 0); }
                var al = AlbumView.Now; int print = -1; if (al != null) for (int k = 0; k < View.Notebook.List.Length && print < 0; k++) if (al.Has(k)) print = k; if (print >= 0) yield return T("photograph", () => { OpenBook(); bookGroup = View.Notebook.List[print].g; albumBig = print; }, 6); }
            for (int k = 0; k < 4; k++) { int tab = k; yield return T("build-" + k, () => { SetBuild(true); buildTab = (BuildTab)tab; }); }
            var shelf = Shelves.Of(View.Decor, 99, true, true);
            foreach (var s in shelf) for (int page = 0; page * 10 < s.Things.Count; page++) { var name = s.Name; int down = page, at = shelf.IndexOf(s); yield return T("decorations-" + at + "-" + page, () => { SetBuild(true); buildTab = BuildTab.Paths; decorOpen = true; decorShelf = name; dScroll = new Vector2(0, down * 420 * U); }, 14, page == 0); }
            yield return T("earth", () => SetEarth(true)); yield return T("clear", () => clearMode = true, 3, false); yield return T("path", () => { SetBuild(true); buildTab = BuildTab.Paths; SetPath(true); }); yield return T("bridge", () => { SetBuild(true); SetBridge(true); }, 3, false); yield return T("stair", () => { SetBuild(true); SetStair(true); }, 3, false); yield return T("rearrange", () => { SetBuild(true); SetMove(true); }, 3, false);
            var seen = new HashSet<string>(); foreach (var b in View.Sites.List.ToArray()) if (seen.Add(b.T + (b.Done ? "" : "?"))) { var one = b; yield return T("building-" + b.T + (b.Done ? "" : "-site"), () => { selB = one; Rig.FlyTo(one.I + 1, one.J + 1, 14); }, seen.Count <= 6 ? 14 : 3, seen.Count <= 6); }
            var house = sites != null ? View.Sites.List.Find(b => b.Done && sites.Paint(b) != null) : null; if (house != null) yield return T("paint", () => { selB = house; StartPainting(house); }, 8);
            int dyed = Array.FindIndex(View.Land.Obj, t => Dyes.Can(t)); if (dyed >= 0) yield return T("dye", () => { View.PickedCell = dyed; Do(PlaceCard.Do.Dye, dyed); if (Dyes.Paint(View.Land, dyed, 7)) dyeNew = true; }, 8);      // step U867
            for (int k = 0; k < Math.Min(12, View.Folk.People.Count); k++) { int who = k; yield return T("resident-" + k, () => View.Picked = View.Folk.People[who], 3, k == 0); }
            if (View.Folk.People.Count > 0) { yield return T("life", () => { AlbumView.Mask = AlbumView.Whole; AlbumView.Hold = false; OpenLife(View.Folk.People.Count / 2, null); }, 24); yield return T("life-shut", () => { AlbumView.Mask = 0; AlbumView.Hold = true; }, 3, false); }      // step U1212
            if (View.Folk.People.Count > 0) yield return T("wardrobe", () => OpenWardrobe(0, null), 6); yield return T("pet", () => OpenPet(PetNames.CAT, 0));
            var market = View.Sites.List.Find(b => b.T == "market" && b.Done); if (market != null) yield return T("market", () => { selB = market; tradeOpen = true; });
            void Sky(string kind) { var w = View.Weather; if (w == null) return; w.Kind = w.Cur = kind; w.K = kind == "clear" ? 0 : 1; w.Left = 900; }      // step U909: the walks fell into a fog, and nobody saw the clouds
            Sky("clear");
            if (Site(out var site, out var builder))      // step U915: a house that is being built, and who builds it
            {
                int shift = 0; foreach (var (name, p, frames) in new[] { ("site-posts", .17, 90), ("site-walls", .55, 150), ("site-roof", .9, 90) }) yield return T(name, () => { Hire(site, builder, p); if (shift++ == 0) Debug.Log("rehearsal: " + site.T + " at " + site.I + "," + site.J); Rig.FlyTo(site.I + 1, site.J + 1, 7); }, frames);
                Shut(); site.Done = true; site.Prog = 1; site.Nb = 0; builder.JobKind = null; builder.JobB = null; builder.State = "idle"; View.Sites.Version++;
            }
            int shore = 0; for (int k = 1; k < Voyage.LANDS.Length && shore == 0; k++) if (View.Lands.LandOpen(k) && View.Voyage.Offing(k, out _, out _, out _)) shore = k;      // step U1205
            if (shore > 0 && View.Land.ArtRevision >= 455)
            {
                yield return new Trial { Name = "ship", Do = () => { Shut(); Rig.Cut(); ShowShore(shore, true); }, Frames = 400, Blind = true, Until = () => shoreK == 0 || shoreAt == 1 && Time.unscaledTime - shoreFrom > INTO + PARTS }; yield return new Trial { Name = "shore-clouds", Do = () => { }, Frames = 3, Shot = true };
                yield return new Trial { Name = "parting", Do = () => { }, Frames = 400, Blind = true, Until = () => shoreK == 0 || Time.unscaledTime - shoreFrom > INTO + 4 }; yield return new Trial { Name = "shore", Do = () => { }, Frames = 3, Shot = true };
                yield return T("newfound", () => OpenFound(shore)); if (View.Notebook != null) yield return T("newfound-hint", () => { OpenFound(shore, true); foundOne = View.Notebook.Index(Newfound.DWELLERS[shore][0]); });      // step U1206
            }
            // step U1209: a housewarming before the first house with room for it, its guests close by
            if (View.Housewarming is Housewarming feast && View.Sites.List.Find(b => b.T == "house" && b.Done && !b.Ruin && !View.Lands.Hidden(View.Land.Idx(b.I, b.J)) && feast.Side(b) >= 0) is Building fresh)
            {
                yield return new Trial { Name = "feast", Do = () => { Shut(); Rig.Cut(); int n = 0, side = feast.Side(fresh); foreach (var f in View.Folk.People) if (n < 6 && View.Folk.SceneFree(f)) { n++; f.X = fresh.I + (side == 0 ? 1.1 : side == 1 ? 2.5 : -.5); f.Z = fresh.J + (side == 0 ? 2.5 : 1.1); } feast.Welcome(fresh); Debug.Log("rehearsal: a feast at " + fresh.I + "," + fresh.J + " with " + n); }, Frames = 900, Blind = true, Until = () => feast.St == "cut" && feast.U > .4 };
                yield return new Trial { Name = "feast-ribbon", Do = () => ShowFeast(feast), Frames = 25, Shot = true }; yield return new Trial { Name = "feast-gifts", Do = () => { }, Frames = 1200, Blind = true, Until = () => !feastOn || feast.Dancing && feast.U > 2 }; yield return new Trial { Name = "feast-ring", Do = () => { }, Frames = 3, Shot = true };
            }
            // step U1213: a birthday of the first resident who has the time, their neighbours close by
            if (View.Birthday is BirthdayFeast party && View.Folk.People.Count > 5)
            {
                yield return new Trial { Name = "birthday", Do = () => { Shut(); Rig.Cut(); for (int k = 0; k < View.Folk.People.Count; k++) if (party.Begin(k, false)) break; int n = 0; foreach (var a in party.Actors.FindAll(q => q.H == null && q.St == "way")) { double way = n++ * 1.1; a.F.X = party.X + .8 * System.Math.Sin(way); a.F.Z = party.Z + .8 * System.Math.Cos(way); party.Arrive(a.F); } Debug.Log("rehearsal: a birthday at " + party.X + "," + party.Z + " with " + party.Actors.Count); }, Frames = 1500, Blind = true, Until = () => party.St == "off" || party.Dancing && party.U > .5 };
                yield return new Trial { Name = "birthday-song", Do = () => { if (party.St == "off") Debug.LogError("rehearsal: nobody came to the birthday"); ShowFeast(party); }, Frames = 60, Shot = true }; yield return new Trial { Name = "birthday-candles", Do = () => { }, Frames = 1500, Blind = true, Until = () => !feastOn || party.St == "cake" && party.U > BirthdayFeast.BLOWS - .8 }; yield return new Trial { Name = "birthday-breath", Do = () => { }, Frames = 3, Shot = true };
                yield return new Trial { Name = "birthday-share", Do = () => { }, Frames = 900, Blind = true, Until = () => !feastOn || party.St == "slices" && party.U > 5 }; yield return new Trial { Name = "birthday-cake", Do = () => { }, Frames = 3, Shot = true };
                yield return new Trial { Name = "birthday-greet", Do = () => party.Greet(), Frames = 30, Shot = true }; yield return new Trial { Name = "birthday-page", Do = () => { EndFeast(); int k = party.StarK; if (k >= 0 && k < View.Folk.People.Count) OpenLife(k, null); }, Frames = 90, Shot = true }; yield return new Trial { Name = "birthday-list", Do = () => { CloseLife(); OpenCampaign(3); rosterWho = Roster.Who.Days; rosterNext = 0; }, Frames = 40, Shot = true };      // steps U1214, U1215
            }
            if (View.Folk.People.Count > 0) yield return T("stroll", () => BeginStroll(View.Folk.People[0], null), 400); if (View.Folk.People.Count > 3)      // step U894: a walk in the thick of them
            {
                int Near(Folk.Person f) { int n = 0; foreach (var g in View.Folk.People) if ((g.X - f.X) * (g.X - f.X) + (g.Z - f.Z) * (g.Z - f.Z) < 6) n++; return n; }
                yield return T("stroll-crowd", () => { var most = View.Folk.People[0]; foreach (var f in View.Folk.People) if (Near(f) > Near(most)) most = f; BeginStroll(most, null); }, 400);
            }
            foreach (var h in View.Kids.List) if (h.Shown && h.Ok && h.Grow > .9 && !ResidentCard.Inside(h)) { yield return T("stroll-child", () => BeginStroll(null, h), 300); break; }      // step U973
            // step U1187: a look into the house with the most at home, from the other side too, and into the next one
            Building Lived() { Building most = null; int best = -1; if (sites != null) foreach (var b in View.Sites.List) if (sites.CanLook(b) && !View.Lands.Hidden(View.Land.Idx(b.I, b.J))) { int n = View.Sites.HomeFolk(b).Count; foreach (var h in View.Kids.List) if (h.B == b) n++; if (n > best) { best = n; most = b; } } return most; }
            if (Lived() is Building lived) { yield return T("look-in", () => { LookIn(lived); Debug.Log("rehearsal: the house at " + lived.I + "," + lived.J); }, 400); yield return T("look-in-round", () => { LookIn(lived); Rig.Walk?.Turn(2.4, 0); }, 150); yield return T("look-in-style", () => { LookIn(lived); styleOpen = true; int k = 2; foreach (Homestyle.Part part in System.Enum.GetValues(typeof(Homestyle.Part))) lived.Taste = Homestyle.With(lived.Taste, part, k++ % 4); sites.Redress(lived); }, 300); yield return T("look-in-next", () => { LookIn(lived); NextHouse(); if (lookedIn == null || sites.Opened != lookedIn) Debug.LogError("rehearsal: the next house stays closed"); }, 400); }
            // steps U1190 and U1191: the class, the cabinet of finds and one of its cases
            // step U1223: a round hut, by itself and as somebody may like it
            if (sites != null && View.Sites.List.Find(b => b.T == "house" && sites.CanLook(b) && sites.RoomOf(b)?.Round == true && !View.Lands.Hidden(View.Land.Idx(b.I, b.J))) is Building hut) { yield return T("look-in-hut", () => LookIn(hut), 500); yield return T("look-in-hut-style", () => { LookIn(hut); styleOpen = true; int k = 3; foreach (Homestyle.Part part in System.Enum.GetValues(typeof(Homestyle.Part))) hut.Taste = Homestyle.With(hut.Taste, part, k++ % 4); sites.Redress(hut); }, 300); }
            Building Open(string type) { if (sites != null) foreach (var b in View.Sites.List) if (b.T == type && sites.CanLook(b) && !View.Lands.Hidden(View.Land.Idx(b.I, b.J))) return b; return null; }
            if (Open("school") is Building school) { yield return T("look-in-school", () => LookIn(school), 400); yield return T("look-in-lesson", () => { LookIn(school); orderOpen = true; school.Taste = 2; sites.Redress(school); }, 300); }      // step U1224
            if (Open("museum") is Building museum) { yield return T("look-in-museum", () => LookIn(museum), 400); yield return T("look-in-case", () => { LookIn(museum); Showcase(4); }, 400); }
            if (Open("inn") is Building tavern) yield return T("look-in-inn", () => LookIn(tavern), 400);      // step U1192
            if (Open("hall") is Building council) { yield return T("look-in-hall", () => LookIn(council), 400); yield return T("look-in-model", () => { LookIn(council); Showcase(0); }, 400); }      // step U1193
            if (Open("bakery") is Building bakes) { yield return T("look-in-bakery", () => LookIn(bakes), 600); yield return T("look-in-oven", () => { LookIn(bakes); Showcase(0); }, 400); yield return new Trial { Name = "order-pretzels", Frames = 90, Shot = true, Do = () => { orderOpen = true; bakes.Taste = 3; View.AtHome?.Order(3, true); } };
                yield return T("bake-dough", () => { LookIn(bakes); bakeAsks = 8; }, 500); void Puts(Ownbread.Bit what, double r, double a) { var h = View.Bakehour; h.Bit = what; h.Touch(r, a); h.Lift(); }      // step U1242
                yield return new Trial { Name = "bake-pattern", Frames = 90, Shot = true, Do = () => { var h = View.Bakehour; if (!Bakes) { Debug.LogError("rehearsal: the baking has not begun"); return; } for (int k = 0; k < 90; k++) h.Stroke(k % 2 == 0 ? .03 : -.03, .01); h.Base(Ownbread.Base.Loaf); Puts(Ownbread.Bit.Plait, .050, 0); Puts(Ownbread.Bit.Ear, .034, 0); Puts(Ownbread.Bit.Flower, .020, .4); Puts(Ownbread.Bit.Rose, 0, 0); } };
                yield return new Trial { Name = "bake-oven", Frames = 900, Blind = true, Do = () => View.Bakehour.Bake(), Until = () => !Bakes || View.Bakehour.Now.Baked > .9 }; yield return new Trial { Name = "bake-brown", Frames = 4, Shot = true, Do = () => { } };
                yield return new Trial { Name = "bake-done", Frames = 600, Shot = true, Do = () => View.Bakehour.Take(), Until = () => !Bakes || View.Bakehour.St == Bakehour.Stage.Done && View.Bakehour.Since > 2 }; yield return new Trial { Name = "bake-loaves", Frames = 30, Shot = true, Do = () => { if (!Bakes || View.Bakehour.St != Bakehour.Stage.Done) Debug.LogError("rehearsal: no loaf came out"); bakeShelf = true; } };
                yield return new Trial { Name = "bake-whom", Frames = 30, Shot = true, Do = () => { if (Bakes) OpenTreat(View.Bakehour); } }; yield return new Trial { Name = "treat", Frames = 600, Shot = true, Do = () => { if (Bakes && giftOpen && giftTo != null && giftTo.Count > 0) GiveLoaf(View.Bakehour, giftTo[0]); else Debug.Log("rehearsal: nobody to treat"); } }; }      // steps U1196, U1242, U1243
            if (Open("carpenter") is Building joins) { yield return T("look-in-joiner", () => LookIn(joins), 600); yield return T("look-in-lathe", () => { LookIn(joins); Showcase(1); }, 400); }      // step U1198
            if (Open("tools") is Building irons) { yield return T("look-in-smithy", () => LookIn(irons), 700); yield return T("look-in-anvil", () => { LookIn(irons); Showcase(1); }, 420); yield return T("look-in-ironware", () => { LookIn(irons); Showcase(3); }, 300); }      // step U1226
            if (Open("portbank") is Building bank1) { yield return T("look-in-bank", () => LookIn(bank1), 700); yield return T("look-in-safe", () => { LookIn(bank1); Showcase(0); }, 400); yield return T("look-in-marks", () => { LookIn(bank1); if (View.AtHome != null) Fetchmarks(View.AtHome); Showcase(3); }, 300); }      // step U1248
            if (Open("store") is Building goods1) { yield return T("look-in-store", () => LookIn(goods1), 700); yield return T("look-in-goods", () => { LookIn(goods1); Showcase(2); }, 400); yield return T("look-in-tally", () => { LookIn(goods1); Showcase(6); }, 300); }      // step U1247
            if (Open("sawmill") is Building saws1) { yield return T("look-in-sawmill", () => LookIn(saws1), 700); yield return T("look-in-saw", () => { LookIn(saws1); Showcase(0); }, 500); yield return T("look-in-boards", () => { LookIn(saws1); Showcase(3); }, 300); }      // step U1246
            if (Open("stable") is Building stalls) { yield return T("look-in-stable", () => LookIn(stalls), 700); yield return T("look-in-mare", () => { LookIn(stalls); Showcase(0); }, 500); yield return T("look-in-grey", () => { LookIn(stalls); Showcase(2); }, 400); yield return T("apple-for-bay", () => { LookIn(stalls); Showcase(1); OfferApple(); }, 90); yield return T("foal-names", () => { LookIn(stalls); Showcase(0); foalNames = true; }, 200); }      // step U1220
            if (Open("weaver") is Building weaves) { yield return T("look-in-weaver", () => LookIn(weaves), 600); yield return T("look-in-loom", () => { LookIn(weaves); Showcase(0); }, 400); }      // step U1197
            if (Open("windmill") is Building grist) { yield return T("look-in-mill", () => LookIn(grist), 700); yield return T("look-in-wheels", () => { LookIn(grist); Showcase(0); }, 400); yield return T("look-in-millstones", () => { LookIn(grist); Showcase(1); }, 400); }      // step U1216
            if (Open("obs") is Building stars) { yield return T("look-in-stars", () => LookIn(stars), 700); yield return T("look-in-planets", () => { LookIn(stars); Showcase(1); }, 400); yield return T("telescope-moon", () => { LookIn(stars); OpenScope(); scope.X = .3; scope.Y = .1; }, 700); yield return new Trial { Name = "telescope-saturn", Frames = 400, Shot = true, Do = () => { if (scope == null) { Debug.LogError("rehearsal: the telescope is shut"); return; } scope.X = Eyepiece.SKY[Eyepiece.SATURN][0] - .3; scope.Y = Eyepiece.SKY[Eyepiece.SATURN][1]; } }; yield return new Trial { Name = "telescope-nebula", Frames = 400, Shot = true, Do = () => { if (scope == null) { Debug.LogError("rehearsal: the telescope is shut"); return; } scope.X = Eyepiece.SKY[Eyepiece.NEBULA][0] - .3; scope.Y = Eyepiece.SKY[Eyepiece.NEBULA][1]; } }; CloseScope(); }      // step U1217
            if (Open("light") is Building beacon) { yield return T("look-in-tower", () => LookIn(beacon), 400); yield return T("look-in-lens", () => { LookIn(beacon); Showcase(0); }, 400); }      // step U1195
            if (Open("nhall") is Building gathering) { yield return T("look-in-concert", () => LookIn(gathering), 500); yield return T("look-in-stage", () => { LookIn(gathering); Showcase(0); }, 500); }      // step U1194
            void Before(Building b, float d) { Rig.yaw = CameraRig.YAW; if (sites?.Own(b) is OwnHouse o) Rig.yaw = (float)o.Turn + .5f; float back = d * .15f; Rig.At(b.I + 1 - back * Mathf.Sin(Rig.yaw), b.J + 1 - back * Mathf.Cos(Rig.yaw), d); }      // its front, a little from the side
            // step U1227: what the smith brings to a house: somebody on the way to the ridge, then the horseshoe, the lantern and the weathercock as they stay there
            Building gift = null; if (View.Scenes.Find(x => x is Smithcall) is Smithcall smith && smith.Smithy != null)
            {
                double near = 1e9; foreach (var b in View.Sites.List) { double d = System.Math.Sqrt((b.I - 14) * (b.I - 14) + (b.J - 14) * (b.J - 14)); for (int j = -2; j < 6; j++) for (int i = -3; i < 5; i++) if (View.Land.Inb(b.I + i, b.J + j) && View.Land.Obj[View.Land.Idx(b.I + i, b.J + j)] is > 0 and < 10) d += 4; if (d < near && smith.Wants(b, Ironfits.VANE, smith.Smithy) && smith.Leads(b, Ironfits.VANE, out _) != null) { near = d; gift = b; } }
                if (gift != null) { bool sent = false; yield return new Trial { Name = "smith-errand", Do = () => { Shut(); EveningView.Hold = 0; }, Frames = 2400, Blind = true, Until = () => { if (!sent) sent = smith.Start(gift, Ironfits.VANE); return smith.St == "fix"; } }; yield return T("smith-on-roof", () => { Debug.Log("rehearsal: the smith at " + gift.I + "," + gift.J + ": " + smith.St + " " + smith.Why); Before(gift, 6); }, 12); yield return T("smithed", () => { gift.Iron = 7; Before(gift, 6); }, 90); EveningView.Hold = -1; Rig.yaw = CameraRig.YAW; }
            }
            // step U1249: a fable in the storytellers' court; the court is built when there is none
            Building court = View.Sites.List.Find(b => b.T == Fableyard.KIND && b.Done && !b.Ruin); if (court == null && View.Fables != null && View.Sites.SuggestSpot("house", (i, j) => View.Fables[0].Reached(i, j) ? 0 : 20, out int fi, out int fj)) { court = new Building { T = Fableyard.KIND, I = fi, J = fj, Prog = 1, Lvl = 1 }; View.Sites.List.Add(court); View.Sites.IndexBuildings(); View.Sites.Finish(court); }
            if (court != null && View.Fables != null)
            {
                Fablelife tells = null; int told = 0; yield return new Trial { Name = "fable", Do = () => { Shut(); Sky("clear"); EveningView.Hold = 0; HearFable(court); tells = System.Array.Find(View.Fables, l => l.Watched); if (tells == null) Debug.LogError("rehearsal: nobody tells a fable"); }, Frames = 1500, Shot = true, Until = () => { if (told == 0 && tells?.Teller != null) { tells.Ask(0); told = 1; } return told > 0 && ++told > 240; } };      // (in a small settlement the teller may have to come from elsewhere)
                yield return new Trial { Name = "fable-told", Do = () => { if (told == 0) Debug.LogError("rehearsal: no teller came: " + tells?.Why); for (int q = 0; q < 2; q++) tells?.Skip(); }, Frames = 90, Shot = true }; yield return new Trial { Name = "fable-list", Do = () => fableList = true, Frames = 30, Shot = true }; yield return new Trial { Name = "fable-seats", Do = () => { fableList = false; YardStep(Fableview.SEATS); }, Frames = 240, Shot = true }; yield return new Trial { Name = "fable-court", Do = () => YardStep(-1), Frames = 240, Shot = true };
                yield return new Trial { Name = "fable-end", Do = () => { YardStep(Fableview.STAGE); int had = View.Heard.Count; for (int q = 0; q < 9 && tells != null && tells.Show == "tell"; q++) tells.Skip(); if (tells != null && tells.Told == 0) Debug.LogError("rehearsal: the fable has no end"); }, Frames = 120, Shot = true }; yield return T("fable-evening", () => { EveningView.Hold = 1; HearFable(court); System.Array.Find(View.Fables, l => l.Watched)?.Ask(6); }, 420); EveningView.Hold = -1;
            }
            // step U1250: a game in the yard for rings; the yard is built when there is none
            Building ringed = View.Sites.List.Find(b => b.T == Ringyard.KIND && b.Done && !b.Ruin); if (ringed == null && View.Rings != null && View.Sites.SuggestSpot("house", (i, j) => View.Rings[0].Reached(i, j) ? 0 : 20, out int ri, out int rj)) { ringed = new Building { T = Ringyard.KIND, I = ri, J = rj, Prog = 1, Lvl = 1 }; View.Sites.List.Add(ringed); View.Sites.IndexBuildings(); View.Sites.Finish(ringed); }
            if (ringed != null && View.Rings != null)
            {
                Ringlife game = null; void Point(int post) { if (game != null && game.Aims) game.Aim(Ringyard.POSTS[post][0], Ringyard.POSTS[post][1]); } yield return new Trial { Name = "rings", Do = () => { Shut(); Sky("clear"); EveningView.Hold = 0; PlayRings(ringed); game = System.Array.Find(View.Rings, l => l.Watched); if (game == null || !game.Both) Debug.LogError("rehearsal: nobody throws rings: " + game?.Why); }, Frames = 150, Shot = true };
                yield return new Trial { Name = "rings-aim", Do = () => { if (game != null && game.Both && !game.Aims) Debug.LogError("rehearsal: the player cannot aim: " + game.Show); Point(0); }, Frames = 30, Shot = true }; yield return new Trial { Name = "news-held", Do = () => { Told(HELDNEWS, false, 2); if (toastMsg == HELDNEWS) Debug.LogError("rehearsal: the settlement's news came into the game"); }, Frames = 10 }; yield return new Trial { Name = "rings-flight", Do = () => { Point(0); game?.Fire(); }, Frames = 60, Shot = true }; yield return new Trial { Name = "rings-on-post", Do = () => { }, Frames = 60, Shot = true };
                yield return new Trial { Name = "rings-played", Do = () => { }, Frames = 5400, Blind = true, Until = () => { if (game != null && game.Aims && game.AimT > .3) { Point(game.Match.Thrown / 2 % 3); game.Fire(); } return game == null || game.Show == "over"; } }; yield return new Trial { Name = "rings-over", Do = () => { if (game != null && game.Both && View.Ringed.Played == 0) Debug.LogError("rehearsal: the game was not counted"); }, Frames = 60, Shot = true };
                yield return new Trial { Name = "rings-lookers", Do = () => YardStep(Ringview.LOOKERS), Frames = 240, Shot = true }; yield return new Trial { Name = "rings-yard", Do = () => YardStep(-1), Frames = 240, Shot = true }; yield return T("rings-evening", () => { EveningView.Hold = 1; PlayRings(ringed); }, 300); EveningView.Hold = -1;
                yield return new Trial { Name = "news-comes", Do = () => { if (toastMsg == HELDNEWS) Debug.LogError("rehearsal: the settlement's news did not wait"); Shut(); }, Frames = 2400, Blind = true, Until = () => toastMsg == HELDNEWS }; yield return new Trial { Name = "news-told", Do = () => { if (toastMsg != HELDNEWS) Debug.LogError("rehearsal: the settlement's news was lost"); }, Frames = 20, Shot = true };
            }
            // step U1251: dinner in the festive grove; the grove is built when there is none
            Building grove = View.Sites.List.Find(b => b.T == Grovetable.KIND && b.Done && !b.Ruin); if (grove == null && View.Dinners != null && View.Sites.SuggestSpot("house", (i, j) => View.Dinners[0].Reached(i, j) ? 0 : 20, out int gi, out int gj)) { grove = new Building { T = Grovetable.KIND, I = gi, J = gj, Prog = 1, Lvl = 1 }; View.Sites.List.Add(grove); View.Sites.IndexBuildings(); View.Sites.Finish(grove); }
            if (grove != null && View.Dinners != null)
            {
                Grovelife meal = null; void Half() { if (meal == null || !meal.Asks) return; var d = Grovefare.DISH[meal.Want]; var p = Grovetable.PLATES[meal.Who.K]; meal.Carry(meal.Want, (d[0] + p[0]) / 2, Grovetable.CLOTH + .085, (d[2] + p[1]) / 2); } yield return new Trial { Name = "grove", Do = () => { Shut(); Sky("clear"); EveningView.Hold = 0; PlayGrove(grove); meal = System.Array.Find(View.Dinners, l => l.Watched); if (meal == null || !meal.Hosted) Debug.LogError("rehearsal: nobody dines in the grove: " + meal?.Why); }, Frames = 150, Shot = true };
                yield return new Trial { Name = "grove-carry", Do = () => { if (meal != null && meal.Hosted && !meal.Asks) Debug.LogError("rehearsal: no guest wishes for anything: " + meal.Show); Half(); }, Frames = 20, Shot = true }; yield return new Trial { Name = "grove-wrong", Do = () => { if (meal != null && meal.Asks) { meal.Give((meal.Want + 2) % Grovefare.ALL, meal.Who.K); if (meal.Missed != 1) Debug.LogError("rehearsal: the wrong dish was taken"); } }, Frames = 30, Shot = true };
                yield return new Trial { Name = "grove-served", Do = () => { }, Frames = 900, Shot = true, Until = () => { if (meal != null && meal.Asks && meal.ShowT > .3 && meal.Guessed < 2) meal.Give(meal.Want, meal.Who.K); return meal == null || meal.Guessed >= 2 && meal.Show == "thanks" || meal.Show == "toast"; } }; yield return new Trial { Name = "grove-toast", Do = () => { }, Frames = 2400, Blind = true, Until = () => { if (meal != null && meal.Asks && meal.ShowT > .3) meal.Give(meal.Want, meal.Who.K); return meal == null || meal.Show == "toast" && meal.ShowT > 1.6; } };
                yield return new Trial { Name = "grove-mugs", Do = () => { }, Frames = 10, Shot = true }; yield return new Trial { Name = "grove-over", Do = () => { }, Frames = 400, Shot = true, Until = () => meal == null || meal.Show == "over" && meal.ShowT > 1 }; yield return new Trial { Name = "grove-guests", Do = () => { if (meal != null && meal.Hosted && View.Hosting.Dinners == 0) Debug.LogError("rehearsal: the dinner was not counted"); YardStep(Groveview.GUESTS); }, Frames = 240, Shot = true };
                yield return new Trial { Name = "grove-whole", Do = () => YardStep(-1), Frames = 240, Shot = true }; yield return T("grove-evening", () => { EveningView.Hold = 1; PlayGrove(grove); }, 300); EveningView.Hold = -1;
            }
            // step U1252: a scarf is dyed at the weavers' fair; the fair is built when there is none
            Building fair = View.Sites.List.Find(b => b.T == Vatyard.KIND && b.Done && !b.Ruin); if (fair == null && View.Vats != null && View.Sites.SuggestSpot("house", (i, j) => View.Vats[0].Reached(i, j) ? 0 : 20, out int vi, out int vj)) { fair = new Building { T = Vatyard.KIND, I = vi, J = vj, Prog = 1, Lvl = 1 }; View.Sites.List.Add(fair); View.Sites.IndexBuildings(); View.Sites.Finish(fair); }
            if (fair != null && View.Vats != null)
            {
                Vatlife dyes = null; yield return new Trial { Name = "vats", Do = () => { Shut(); Sky("clear"); EveningView.Hold = 0; PlayVats(fair); dyes = System.Array.Find(View.Vats, l => l.Watched); if (dyes == null) Debug.LogError("rehearsal: no fair"); }, Frames = 1500, Shot = true, Until = () => { if (dyes != null && dyes.Hosted && !dyes.Mine) dyes.Play(true); return dyes != null && dyes.Folds && dyes.Own.T > 4; } };
                yield return new Trial { Name = "vats-held", Do = () => { if (dyes == null || !dyes.Mine) { Debug.LogError("rehearsal: no cloth to dye: " + dyes?.Why); return; } dyes.Fold(2); dyes.Hold(-.22, .60); }, Frames = 24, Shot = true }; yield return new Trial { Name = "vats-soak", Do = () => dyes?.Hold(-.42, .45), Frames = 40, Shot = true }; yield return new Trial { Name = "vats-dips", Do = () => dyes?.Drop1(), Frames = 900, Blind = true, Until = () => { if (dyes == null) return true; if (dyes.Own.St == "fold" && dyes.Own.Cloth.Dips.Count == 1) dyes.Dips(2); return dyes.Own.St == "fold" && dyes.Own.Cloth.Dips.Count > 1; } };
                yield return new Trial { Name = "vats-show", Do = () => { if (dyes != null && !dyes.Unfold()) Debug.LogError("rehearsal: the cloth was not opened: " + dyes.Own.St); }, Frames = 150, Shot = true }; yield return new Trial { Name = "vats-rail", Do = () => { int had = View.Vats[0].Book.Made; if (dyes != null && (!dyes.Hang() || View.Vats[0].Book.Made != had + 1)) Debug.LogError("rehearsal: the scarf does not hang: " + dyes.Own.St); YardStep(Vatview.RAIL); }, Frames = 240, Shot = true };
                // step U1253: the next one is a present
                yield return new Trial { Name = "vats-gift", Do = () => { YardStep(Vatview.VATS); dyes?.Play(); }, Frames = 1500, Shot = true, Until = () => { if (dyes == null || !dyes.Mine) return true; if (dyes.Own.St == "fold" && dyes.Own.Cloth.Dips.Count == 0) dyes.Dips(1); else if (dyes.Ready && dyes.Own.St == "fold") dyes.Unfold(); else if (dyes.Own.St == "show") dyes.Offer(); return dyes.Offers && dyes.Own.T > 1.5; } };
                yield return new Trial { Name = "vats-given", Do = () => { int had = View.Vats[0].Book.Given; if (dyes != null && dyes.Offers && !dyes.Give(dyes.Actors.Find(a => dyes.Takes2(a)))) Debug.LogError("rehearsal: nobody takes the scarf"); }, Frames = 240, Shot = true }; yield return T("wardrobe-scarf", () => { int k = 0; while (k < View.Folk.People.Count - 1 && Wardrobe.Scarf(k, false) == null) k++; OpenWardrobe(k, null); }, 30);
                yield return new Trial { Name = "vats-again", Do = () => { Shut(); PlayVats(fair); dyes = System.Array.Find(View.Vats, l => l.Watched); }, Frames = 60, Blind = true };
                yield return new Trial { Name = "vats-whole", Do = () => { dyes?.Quit(); YardStep(-1); }, Frames = 240, Shot = true }; yield return new Trial { Name = "vats-work", Do = () => YardStep(Vatview.VATS), Frames = 1500, Shot = true, Until = () => dyes == null || dyes.Jobs[0].St == "open" && dyes.Jobs[0].T > 1 || dyes.Jobs[1].St == "open" && dyes.Jobs[1].T > 1 }; yield return T("vats-evening", () => { EveningView.Hold = 1; PlayVats(fair); }, 300); EveningView.Hold = -1;
            }
            // step U1228: tea is served; the place is built when there is none
            Building teas = View.Sites.List.Find(b => b.T == Teahouse.KIND && b.Done && !b.Ruin); if (teas == null && View.Tealife != null) { View.Stock.Wood += 50; if (View.Sites.SuggestSpot(Teahouse.KIND, out int ti, out int tj)) teas = View.Sites.Place(ti, tj, Teahouse.KIND); if (teas != null) { teas.Prog = 1; View.Sites.Finish(teas); } }
            if (teas != null && View.Tealife != null)
            {
                yield return new Trial { Name = "tea-comes", Do = () => { Shut(); Sky("clear"); EveningView.Hold = 0; SeeYard(teas); Debug.Log("rehearsal: the tea house at " + teas.I + "," + teas.J + " " + View.Tealife.Why); }, Frames = 3600, Blind = true, Until = () => View.Tealife.Actors.Exists(a => a.St == "tea" && a.T > 2) };
                yield return new Trial { Name = "tea-house", Do = () => { if (!View.Tealife.On) Debug.LogError("rehearsal: the tea house stays shut: " + View.Tealife.Why); }, Frames = 60, Shot = true }; yield return new Trial { Name = "tea-table", Do = () => YardStep(0), Frames = 300, Shot = true }; yield return new Trial { Name = "tea-urn", Do = () => YardStep(Teaview.URN), Frames = 300, Shot = true };
                yield return T("tea-evening", () => { EveningView.Hold = 1; SeeYard(teas); }, 500); EveningView.Hold = -1;
            }
            // step U1231: the trip under sail, past its first two places; the station is built when there is none
            Building jetty = View.Sites.List.Find(b => b.T == Cruise.KIND && b.Done && !b.Ruin); if (jetty == null && View.Cruise != null)
            {
                if (View.Sites.SuggestSpot(Cruise.KIND, out int si, out int sj)) { jetty = new Building { T = Cruise.KIND, I = si, J = sj, Prog = 1, Lvl = 1, Rot = View.Sites.YardRot(si, sj) }; View.Sites.List.Add(jetty); View.Sites.IndexBuildings(); View.Sites.Finish(jetty); } else Debug.Log("rehearsal: no place for the boat station");
            }
            if (jetty != null && View.Cruise != null && View.Cruise.Can(jetty))
            {
                var trip = View.Cruise; yield return new Trial { Name = "cruise", Do = () => { Shut(); Sky("clear"); EveningView.Hold = 0; SetOff(jetty); if (!trip.On) Debug.LogError("rehearsal: the boat does not leave"); else Debug.Log("rehearsal: " + trip.Long.ToString("0") + " cells, " + trip.Sights.Count + " sights, " + trip.Guests.Count + " guests"); }, Frames = 150, Shot = true };
                yield return new Trial { Name = "cruise-sight", Do = () => { if (trip.On && trip.Sights.Count > 0) trip.Skip(trip.Sights[0].S - 3); }, Frames = 330, Shot = true }; yield return new Trial { Name = "cruise-shore", Do = () => { if (trip.On && trip.Sights.Count > 2) trip.Skip(trip.Sights[trip.Sights.Count / 2].S - 3); }, Frames = 330, Shot = true };
                yield return new Trial { Name = "fishing", Do = () => { if (!trip.On) return; trip.Lure(10); if (!trip.Angle()) Debug.Log("rehearsal: no room to fish there"); }, Frames = 500, Blind = true, Until = () => trip.Fishing == Angling.Bout.None || trip.Fishing == Angling.Bout.Bite }; yield return new Trial { Name = "fishing-bite", Do = () => { }, Frames = 12, Shot = true };      // step U1232
                yield return new Trial { Name = "fishing-pull", Do = () => trip.Strike(), Frames = 16, Shot = true }; yield return new Trial { Name = "fishing-show", Do = () => { }, Frames = 110, Shot = true }; yield return new Trial { Name = "fishing-creel", Do = () => creelOpen = trip.Fishing == Angling.Bout.Show, Frames = 50, Shot = true }; yield return new Trial { Name = "fishing-over", Do = () => { creelOpen = false; trip.Away(); }, Frames = 120, Blind = true };
                yield return new Trial { Name = "cruise-home", Do = () => { if (trip.On) trip.Skip(trip.Long - 1); }, Frames = 900, Blind = true, Until = () => !trip.On }; yield return T("cruise-evening", () => { EveningView.Hold = 1; SetOff(jetty); }, 420); EveningView.Hold = -1;
            }
            // step U1233: from the shore, by day and in the evening
            Building cabin = View.Sites.List.Find(b => b.T == Shorecast.KIND && b.Done && !b.Ruin); var strand = View.Shorecast; if (cabin == null && View.Sites.SuggestSpot(Shorecast.KIND, out int hi, out int hj)) { cabin = new Building { T = Shorecast.KIND, I = hi, J = hj, Prog = 1, Lvl = 1 }; View.Sites.List.Add(cabin); View.Sites.IndexBuildings(); View.Sites.Finish(cabin); }
            if (cabin == null || strand == null) Debug.Log("rehearsal: no fishers' hut");
            else
            {
                yield return T("shorecast", () => { CastOff(cabin); if (!strand.On) Debug.Log("rehearsal: nobody fishes there"); }, 160); yield return new Trial { Name = "shorecast-bite", Do = () => strand.Lure(5), Frames = 500, Blind = true, Until = () => !strand.On || strand.Fishing == Angling.Bout.Bite };
                yield return new Trial { Name = "shorecast-show", Do = () => strand.Strike(), Frames = 150, Shot = true }; yield return T("shorecast-over", () => { }, 20, false); yield return T("shorecast-evening", () => { EveningView.Hold = 1; CastOff(cabin); }, 260); EveningView.Hold = -1;
            }
            // step U1234: a pot is shaped, painted, fired
            int Laid(int kind) { for (int c = 0; c < View.Land.N; c++) if (View.Decor.Spot(c, kind) == "") { View.Land.Obj[c] = (byte)kind; View.Land.ObjVersion++; return c; } return -1; }      // a decoration for the rehearsal, where there is none
            int clay = PotterWheel(); if (clay < 0) clay = Laid(Folk.T_POTTER); if (clay < 0 || View.Pottery == null) Debug.Log("rehearsal: no potter's wheel");
            else
            {
                var pots = View.Pottery; yield return T("pottery", () => SitAtWheel(clay), 60); yield return new Trial { Name = "pottery-shape", Do = () => { for (int k = 0; k < 20; k++) { pots.Draw(.9, -.0011, .0034); pots.Draw(.35, .0006, 0); } }, Frames = 60, Shot = true };
                yield return new Trial { Name = "pottery-paint", Do = () => { pots.Ready(); pots.Glaze(3); pots.Motif(4); }, Frames = 60, Shot = true }; yield return new Trial { Name = "pottery-kiln", Do = () => pots.Fire(), Frames = 34, Shot = true };
                yield return new Trial { Name = "pottery-fired", Do = () => { }, Frames = 200, Shot = true, Until = () => pots.St == Pottery.Stage.Done && pots.Since > .5 }; yield return new Trial { Name = "pottery-pots", Do = () => potsOpen = true, Frames = 30, Shot = true }; yield return new Trial { Name = "pottery-gift", Do = () => OpenGift(pots), Frames = 30, Shot = true }; yield return new Trial { Name = "pottery-given", Do = () => { if (giftOpen && giftTo.Count > 0) GiveTo(pots, giftTo[0]); }, Frames = 150, Shot = true }; yield return T("pottery-over", () => { }, 20, false); yield return T("pottery-evening", () => { EveningView.Hold = 1; SitAtWheel(clay); }, 90); EveningView.Hold = -1;
                // step U1238: a flower bed is planted, watered, blooms, and its nosegay goes to a house
                if (View.Beds != null)
                {
                    View.Beds.Calls(out int plotted); if (plotted < 0) plotted = Laid(Flowerbeds.KIND);
                    if (plotted < 0) Debug.Log("rehearsal: no place for a flower bed"); else
                    {
                        yield return T("bed-card", () => View.PickedCell = plotted, 40); yield return T("bed-plan", () => { TendBed(plotted); View.Bedside.Replan(); View.Bedside.Mix(4); }, 60); yield return new Trial { Name = "bed-sown", Do = () => { View.Bedside.Sow(); }, Frames = 50, Shot = true }; yield return new Trial { Name = "bed-water", Do = () => View.Bedside.Begin(), Frames = 40, Shot = true };
                        yield return new Trial { Name = "bed-buds", Do = () => View.Bedside.Bed.Sown -= (long)(Pace.Bed * .6), Frames = 60, Shot = true }; yield return new Trial { Name = "bed-bloom", Do = () => View.Bedside.Bed.Sown -= Pace.Bed, Frames = 70, Shot = true }; yield return new Trial { Name = "bed-gift", Do = () => OpenPosy(View.Bedside), Frames = 30, Shot = true }; yield return new Trial { Name = "bed-given", Do = () => { if (giftOpen && giftTo.Count > 0) GivePosy(giftTo[0]); }, Frames = 120, Shot = true };
                        yield return T("bed-evening", () => { EveningView.Hold = 1; TendBed(plotted); }, 90); yield return T("bed-after", () => EveningView.Hold = -1, 20, false);
                        // step U1239
                        void Finger(float x, float y) { kiteHeld = View.Kite.On; kiteAt = new Vector2(Screen.width * x, Screen.height * y); }
                        yield return T("kite-up", () => FlyKite(null), 150); yield return new Trial { Name = "kite-finger", Do = () => Finger(.72f, .22f), Frames = 60, Shot = true }; yield return new Trial { Name = "kite-paint", Do = () => { kiteHeld = false; View.Kite.Steer(null); kitePaint = true; View.Kite.Craft.Hue = 2; View.Kite.Craft.Motif = 3; }, Frames = 60, Shot = true };
                        yield return new Trial { Name = "kite-above", Do = () => { kitePaint = false; View.Kite.Longer(1); kiteAbove = true; KiteLook(); }, Frames = 110, Shot = true }; yield return new Trial { Name = "kite-away", Do = () => Finger(.30f, .30f), Frames = 50, Shot = true }; yield return T("kite-evening", () => { EveningView.Hold = 1; FlyKite(null); }, 150); yield return T("kite-after", () => EveningView.Hold = -1, 20, false);
                        // step U1244: the harp: so many notes one after the other, each in its time
                        void Harped(int notes) { var p = View.Songlawn.Play; if (!View.Songlawn.On) { Debug.LogError("rehearsal: nobody listens to the harp"); return; } for (int q = 0; q < notes && p.Next >= 0; q++) { var s = p.Tune.Steps[p.At]; Plucked(p, s.String, false); View.Songlawn.Play.Update(s.Long * p.Pace); } }
                        yield return T("harp-begin", () => PlayHarp(2), 90); yield return new Trial { Name = "harp-dance", Do = () => Harped(14), Frames = 50, Shot = true }; yield return new Trial { Name = "harp-tunes", Do = () => { Harped(4); harpList = true; }, Frames = 20, Shot = true }; yield return new Trial { Name = "harp-end", Do = () => { harpList = false; Harped(99); }, Frames = 110, Shot = true };
                        yield return T("harp-ring", () => { EveningView.Hold = 1; PlayHarp(3); Harped(16); }, 120); yield return new Trial { Name = "harp-waltz", Do = () => { Retune(1); Harped(16); }, Frames = 60, Shot = true }; yield return new Trial { Name = "harp-free", Do = () => { Retune(-1); for (int q = 0; q < 11; q++) Plucked(View.Songlawn.Play, q, true); }, Frames = 20, Shot = true }; yield return new Trial { Name = "harp-own", Do = () => { EveningView.Hold = 0; harpRec = new Owntune(); foreach (int q in new[] { 2, 4, 5, 4, 7, 5, 4, 2, 3, 4, 5, 7 }) harpRec.Add(q, .4); Recorded(false); if (View.Songlawn.Play.Told == null) Debug.LogError("rehearsal: the tune was not kept"); }, Frames = 150, Shot = true }; yield return new Trial { Name = "harp-owns", Do = () => harpList = true, Frames = 20, Shot = true };
                        yield return T("harp-after", () => { EveningView.Hold = -1; var t = View.Owns.All; if (t.Count > 0) { View.Owns.Drop(t[t.Count - 1]); KeepOwns(); } }, 20, false);
                    }
                }
                foreach (Amusements.Do play in System.Enum.GetValues(typeof(Amusements.Do))) yield return T("play-" + play.ToString().ToLowerInvariant(), () => PlayAt(play, View.Plays.Where(play)), 90, play == Amusements.Do.Tube);      // step U1236
            }
            // step U1229: the explorers' camp; it is built when there is none, and all lands have sent something home as long as these steps last
            Building tent = View.Sites.List.Find(b => b.T == Wayboard.KIND && b.Done && !b.Ruin); if (tent == null && View.Camplife != null)
            {
                if (View.Sites.SuggestSpot("house", (i, j) => View.Camplife.Reached(i, j) ? 0 : 20, out int ei, out int ej)) { tent = new Building { T = Wayboard.KIND, I = ei, J = ej, Prog = 1, Lvl = 1 }; View.Sites.List.Add(tent); View.Sites.IndexBuildings(); View.Sites.Finish(tent); } else Debug.Log("rehearsal: no place for the explorers");
            }
            if (tent != null && View.Camplife != null)
            {
                var life = View.Camplife; var known = life.Found; yield return new Trial { Name = "camp-comes", Do = () => { Shut(); Sky("clear"); EveningView.Hold = 0; life.Found = k => true; SeeYard(tent); Debug.Log("rehearsal: the camp at " + tent.I + "," + tent.J + " " + life.Why); }, Frames = 3600, Blind = true, Until = () => life.Actors.FindAll(a => a.St is "at" or "write").Count > 2 };
                yield return new Trial { Name = "camp", Do = () => { if (!life.On) Debug.LogError("rehearsal: nobody comes to the camp: " + life.Why + "; residents " + View.Folk.People.Count + ", with time " + View.Folk.People.FindAll(f => View.Folk.SceneFree(f)).Count + ", could leave their work " + View.Folk.People.FindAll(f => View.Folk.Spares(f)).Count + ", in scenes " + View.Folk.People.FindAll(f => View.Folk.SceneHolds(f)).Count); }, Frames = 60, Shot = true }; yield return new Trial { Name = "camp-board", Do = () => YardStep(Campview.BOARD), Frames = 240, Shot = true };
                yield return new Trial { Name = "camp-asked", Do = () => { Tells(5); life.Wish = 5; }, Frames = 1500, Blind = true, Until = () => life.Land == 5 && life.Told > Camplife.HOLD + .4 && life.Teller != null }; yield return new Trial { Name = "camp-shown", Do = () => { }, Frames = 5, Shot = true };
                yield return new Trial { Name = "camp-tube", Do = () => YardStep(Campview.TUBE), Frames = 300, Shot = true }; yield return new Trial { Name = "camp-diary", Do = () => YardStep(Campview.LOG), Frames = 300, Shot = true };
                foreach (int k in new[] { 1, 5, 8 }) if (View.Lands.LandOpen(k)) yield return new Trial { Name = "camp-afar-" + k, Do = () => { YardStep(Campview.TUBE); if (afar == null) OpenAfar(); AfarTurn(k); }, Frames = 700, Shot = true };      // step U1230
                yield return new Trial { Name = "camp-afar", Do = () => { YardStep(Campview.TUBE); if (afar == null) OpenAfar(); AfarTurn(afar.After()); }, Frames = 500, Shot = true }; yield return new Trial { Name = "camp-afar-next", Do = () => { if (afar != null) { Rig.Scope(new Vector2(-120, 60)); AfarTurn(afar.After()); } }, Frames = 500, Shot = true };
                yield return T("camp-evening", () => { EveningView.Hold = 1; SeeYard(tent); YardStep(Campview.BOARD); }, 500); EveningView.Hold = -1; life.Found = known;
                // step U1240: the balloon, from the lawn by the camp
                if (CanFly(tent))
                {
                    var sky = View.Skyride; void Along(double to, bool within, double goal) { if (!sky.On) return; sky.Goal = goal; sky.Skip(to); skyWithin = within; skyLooks = 0; skyYaw = sky.Course() - (within ? 0 : .42); skyTilt = within ? .26 : .36; Skylook(); } double Told(string key) { var p = sky.Sights.Find(q => q.Key == key) ?? sky.Sights[sky.Sights.Count / 2]; return p.S - 3; }
                    yield return T("balloon-rises", () => { EveningView.Hold = 0; Ascend(tent); Debug.Log("rehearsal: the balloon at " + sky.C % View.Land.W + "," + sky.C / View.Land.W + ", " + (int)sky.Long + " cells, " + sky.Sights.Count + " sights, " + sky.Guests.Count + " guests"); }, 130); yield return new Trial { Name = "balloon-hall", Do = () => Along(Told("hall"), false, Skyride.FIRST), Frames = 120, Shot = true }; yield return new Trial { Name = "balloon-basket", Do = () => Along(Told("land4"), true, Skyride.FIRST), Frames = 130, Shot = true };
                    yield return new Trial { Name = "balloon-paint", Do = () => { Along(Told("land1"), false, Skyride.FIRST + Skyride.TAP); skyPaint = true; sky.Log.Cloth.Hue = 5; sky.Log.Cloth.Design = 2; }, Frames = 90, Shot = true }; yield return new Trial { Name = "balloon-up", Do = () => { skyPaint = false; sky.Lift(1); skyWithin = true; skyLooks = 5; skyTilt = -.9; }, Frames = 60, Shot = true }; yield return new Trial { Name = "balloon-lands", Do = () => Along(sky.Long - 1, false, Skyride.FIRST), Frames = 240, Shot = true };
                    yield return T("balloon-evening", () => { EveningView.Hold = 1; Ascend(tent); Along(Told("hall"), false, Skyride.FIRST); sky.Lift(1); }, 90); yield return T("balloon-after", () => EveningView.Hold = -1, 20, false);
                }
            }
            // step U1237: on the expedition's ship off the shore it looks for
            var voyage = View.Voyage; bool away = voyage.Exploring && voyage.St != "none"; int bound = away ? voyage.Goal : voyage.St == "none" ? voyage.NextLand() : 0; if (bound > 0 && !away) { voyage.Due = View.Sites.NowSeconds() + Pace.Trip(bound, true) * 2 / 5; if (voyage.Start(bound, true, true) != "ok") { voyage.Due = 0; bound = 0; } } if (bound == 0) Debug.Log("rehearsal: no voyage");
            else
            {
                yield return T("aboard", () => GoAboard(), 200); yield return new Trial { Name = "aboard-helm", Do = () => YardStep(Aboardview.HELM), Frames = 160, Shot = true }; yield return new Trial { Name = "aboard-deck", Do = () => YardStep(Aboardview.BOW), Frames = 160, Shot = true }; yield return T("aboard-log", () => GoAboard(true), 60); yield return T("aboard-evening", () => { EveningView.Hold = 1; GoAboard(); }, 200);
                EveningView.Hold = -1; Shut(); if (!away) { voyage.St = "none"; voyage.Due = 0; }
            }
            Sky("rain"); yield return T("look-rain", Look(16, 18, 40), 6); Sky("clear");
            if (View.Land.Stream != null) yield return T("look-brook", () => Rig.At((float)View.Land.Stream.X, (float)View.Land.Stream.Z, 11), 8);      // step U891
            yield return T("beast", NextBeast, 400); yield return T("last-goal", () => OpenFinale(false), 25); yield return T("photograph", OpenSnap, 6); yield return T("my-photographs", () => { OpenJournal(); chronOpen = true; OpenSnaps(); }, 30);
            if (View.Folk.People.Count > 0) yield return T("photograph-sunset", () => { BeginStroll(View.Folk.People[0], null); OpenSnap(); EveningView.Hold = SunPath.SUNSET; }, 400);      // step U904
            foreach (var (name, x, z, d) in new[] { ("far", 24f, 18f, 60f), ("near-1", 13f, 15f, 12f), ("near-2", 20f, 9f, 10f), ("shore", 22f, 21f, 12f), ("north", 20f, 4f, 22f), ("sea", 40f, 30f, 45f) }) yield return T("look-" + name, () => { Rig.tx = x; Rig.tz = z; Rig.dist = d; Rig.Apply(); }, 6);
            foreach (var s in View.Scenes) if (s is Ploughing field) yield return T("look-field", () => ToField(field), 60);      // step U900: the furrows and the rye
            foreach (var (name, x, z, land) in new[] { ("jungle", 8, 135, 7), ("sands", 20, 114, 7), ("snow", 15, 57, 4) }) if (View.Lands.LandOpen(land)) yield return T("look-" + name, Look(x, z, 9), 90);      // step U957: the plants and the beasts of the far lands
            if (Volcano.On(View.Land) && View.Lands.LandOpen(7)) yield return T("look-volcano", () => Rig.At((float)Volcano.X0, (float)Volcano.Z0, 24), 90);      // step U972
            yield return T("look-rainbow", () => { Look(14, 16, 35)(); View.Rainbow.T = Rainbow.LEN - 6; View.Rainbow.X = 14; View.Rainbow.Z = 16; }, 6);      // step U902
            yield return T("tilt-shore", () => { Look(16, 18, 22)(); Rig.Lean(true); }, 130); yield return T("tilt-hill", () => { Look(13, 9, 10)(); Rig.Lean(true); }, 130); Rig.Above(); Rig.Apply();      // step U907
            yield return T("look-lagoon", () => { if (View.CloudShadows != null) View.CloudShadows.Force = true; Look(33, 109, 9)(); }, 150); if (View.CloudShadows != null) View.CloudShadows.Force = false;      // step U897: the bottom without steps, the shadow of a cloud
            yield return new Trial { Name = "day", Do = Shut, Frames = 9000, Blind = true, Until = () => EveningView.Eve > .75 }; yield return T("evening", () => { Rig.tx = 20; Rig.tz = 16; Rig.dist = 34; Rig.Apply(); }, 5); yield return T("evening-near", () => { Rig.tx = 13; Rig.tz = 15; Rig.dist = 13; Rig.Apply(); }, 5); if (Lived() is Building warm) yield return T("look-in-evening", () => { EveningView.Hold = 1; LookIn(warm); }, 300); if (Open("inn") is Building late) yield return T("look-in-inn-evening", () => { EveningView.Hold = 1; LookIn(late); }, 700); if (View.Folk.People.Count > 0) yield return T("stroll-evening", () => { Sky("clear"); EveningView.Hold = 1; BeginStroll(View.Folk.People[0], null); }, 400);      // step U903: the sky
            if (View.Land.Stream != null) yield return T("evening-huts", () => { EveningView.Hold = 1; Rig.At((float)View.Land.Stream.X, (float)View.Land.Stream.Z, 12); }, 90);
            if (Volcano.On(View.Land) && View.Lands.LandOpen(7)) yield return T("evening-volcano", () => { EveningView.Hold = 1; Rig.At((float)Volcano.X0, (float)Volcano.Z0, 20); }, 90);
            if (gift != null) yield return T("smithed-evening", () => { EveningView.Hold = 1; Before(gift, 6); }, 60); Rig.yaw = CameraRig.YAW;
            yield return new Trial { Name = "night", Do = () => { Shut(); EveningView.Hold = -1; }, Frames = 9000, Blind = true, Until = () => EveningView.Eve < .02 }; yield return T("later", () => { }, 5);
        }

        // the finished house nearest to the hall with a free place beside it, and somebody who has nothing to do
        bool Site(out Building site, out Folk.Person builder)
        {
            site = null; builder = View.Folk.People.Find(f => f.Role == null && !f.Rest && !f.Seek && f.JobKind == null && f.State != "work"); var hall = View.Sites.Hall; if (builder == null || hall == null) return false; double near = 1e9;
            foreach (var b in View.Sites.List) { double d = (b.I - hall.I) * (b.I - hall.I) + (b.J - hall.J) * (b.J - hall.J); if (b.T == "house" && b.Done && !b.Ruin && d < near && Beside(b) >= 0) { near = d; site = b; } }
            return site != null;
        }
        int Beside(Building b)
        {
            var land = View.Land; int level = land.Heights[land.Idx(b.I, b.J)], at = -1; View.Sites.Ring(b.T, b.I, b.J, c => { if (land.Bld[c] != 0 || land.Obj[c] != 0 || land.Heights[c] != level) return false; at = c; return true; }); return at;
        }
        void Hire(Building b, Folk.Person f, double p)
        {
            int c = Beside(b), w = View.Land.W; b.Done = false; b.BuildSince = 0; b.Prog = p; b.Nb = 1; if (c >= 0) { f.X = c % w + .5; f.Z = c / w + .5; } f.Path = null; f.State = "work"; f.JobKind = "build"; f.JobB = b; f.Shift = 0; View.Sites.Version++;
        }

        // the field that is there, or one sown nearly three minutes ago as near to the hall as there is room; in a grown village that is on the next island (step U901)
        void ToField(Ploughing field)
        {
            var hall = View.Sites.Hall; double x0 = hall != null ? hall.I + 1 : 14, z0 = hall != null ? hall.J + 1 : 14; bool sown = field.Furrows.Count > 0;
            for (int ring = 0; ring < 8 && !sown; ring++) for (int j = -ring; j <= ring && !sown; j++) for (int i = -ring; i <= ring && !sown; i++) if (Mathf.Max(Mathf.Abs(i), Mathf.Abs(j)) == ring) sown = field.Sown(x0 + i * 7, z0 + j * 7, 165, Time.time);
            if (!sown) { Debug.LogWarning("rehearsal: no room for a field"); return; } var m = field.On(field.L / 2.0, 1); Rig.tx = (float)m[0]; Rig.tz = (float)m[1]; Rig.dist = 9; Rig.Apply(); Debug.Log($"rehearsal: a field at {m[0]:0},{m[1]:0}");
        }

        void Shut() { EndLanding(false); EndShore(false); for (int k = 0; k < 12 && Back(); k++) ; finaleOpen = finaleShown = false; Rig.Stay(); }
    }
}
