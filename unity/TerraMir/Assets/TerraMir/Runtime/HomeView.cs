// Step U1187 (Core/HouseLife): those who are at home in the house whose roof is off. Whoever lives there and has nothing to do is seen in the room and not where they stood outside; called to work they go out of the door.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed partial class FolkView
    {
        Figures grown, small; HouseLife home; Building homeOf; readonly Matrix4x4[] homeBlobs = new Matrix4x4[16];

        // has nothing to do and is nowhere else: at home, then
        bool Idle(Folk.Person f, int k) => (f.State == "idle" || f.State == "walk" && f.Next == "idle" && f.Stroll == null) && !f.Rest && !f.Swim && !f.Ham && !f.Load && f.CarryR == null && f.JobKind == null && !(f.Cheer && Folk.FestT > 0) && !(f.Hw && Folk.HwT > 0) && !f.Wd && (View.Doings?.SceneOf == null || View.Doings.SceneOf(f) == null);
        static bool Idle(Kids.Kid h) => ResidentCard.Inside(h) || h.St == "home";
        bool Dwells(object who, Building b) => Feasts(who, b) || Dwells1(who, b);
        bool Dwells1(object who, Building b) => SiteView.Crafts(b) ? who is Folk.Person baker ? baker.Role == b || Idle(baker, 0) : who is Kids.Kid small && small.Ok && (Idle(small) || TerraMath.JsHypot(small.X - b.I - 1, small.Z - b.J - 1) > SIGHT) : b.T == "inn" ? who is Inn.Guest at ? at.St == "in" && !at.Lv && View.Inn != null && View.Inn.List.Contains(at) : who is Folk.Person e && Idle(e, 0) : b.T == "museum" || b.T == "hall" || b.T == "nhall" || SiteView.High(b) ? who is Folk.Person g ? Idle(g, 0) : who is Kids.Kid c && c.Ok && (Idle(c) || TerraMath.JsHypot(c.X - b.I - 1, c.Z - b.J - 1) > SIGHT) : b.T == "school" ? who is Folk.Person t ? Idle(t, 0) : who is Kids.Kid s && Learns(s, b) : who is Folk.Person f ? Idle(f, 0) : who is Kids.Kid h && h.Ok && h.B == b && Idle(h);

        // step U1190: at the lesson in the school: the children who have gone in to it, and by day all those who are not somewhere near where one could see them outside; a grown-up who has nothing to do teaches
        const double SIGHT = 11; bool Learns(Kids.Kid h, Building b) => h.Ok && EveningView.Eve < .45 && (h.St == "play" && h.Pk == Kids.PK_SCHOOL && h.SchIn || Idle(h) || TerraMath.JsHypot(h.X - b.I - 1, h.Z - b.J - 1) > SIGHT);
        void Assemble(bool already)
        {
            int pupils = home.List.FindAll(o => o.Child).Count; foreach (var h in View.Kids.List) if (pupils < Rooms.PUPILS && Learns(h, homeOf) && home.Of(h) == null) { home.Enter(null, h, h.K, already); pupils++; }
            if (home.List.Exists(o => !o.Child)) return; int n = Folk.People.Count, from = homeOf.I * 7 + homeOf.J; for (int q = 0; q < n; q++) { int k = (from + q) % n; if (Idle(Folk.People[k], k)) { home.Enter(Folk.People[k], null, k, already); return; } }
        }

        // step U1191: in the cabinet of finds: a keeper, some who have nothing else to do, a child or two; in the evening fewer
        void Guests(bool already)
        {
            int n = Folk.People.Count, from = homeOf.I * 7 + homeOf.J, most = home.Night ? 2 : Rooms.GUESTS - 1, grown = home.List.FindAll(o => !o.Child).Count, small = home.List.Count - grown; if (!already && home.List.Count > 0) most = System.Math.Min(most, grown + 1);
            for (int q = 0; q < n && grown < most; q++) { int k = (from + q * 5) % n; var f = Folk.People[k]; if (Idle(f, k) && home.Of(f) == null) { home.Enter(f, null, k, already); grown++; } } if (home.Night) return;
            foreach (var h in View.Kids.List) if (small < 2 && home.Of(h) == null && Dwells(h, homeOf)) { home.Enter(null, h, h.K, already); small++; }
        }
        // step U1192: in the inn: who keeps it, some who come to eat, and the travellers as soon as they have gone in
        void Diners(bool already)
        {
            if (View.Inn != null) foreach (var g in View.Inn.List) if (home.Of(g) == null && Dwells(g, homeOf)) home.Lodge(g, already);
            int n = Folk.People.Count, from = homeOf.I * 7 + homeOf.J, here = home.List.FindAll(o => o.F != null).Count, most = 1 + Rooms.DINERS; if (!already && here > 0) most = System.Math.Min(most, here + 1); for (int q = 0; q < n && here < most; q++) { int k = (from + q * 5) % n; var f = Folk.People[k]; if (Idle(f, k) && home.Of(f) == null) { home.Enter(f, null, k, already); here++; } }
        }
        // step U1193: in the hall: whoever has an open wish, a clerk, some who come to see the model
        void Callers(bool already)
        {
            var wish = View.Wishes != null ? View.Wishes.Now : null; int n = Folk.People.Count, from = homeOf.I * 7 + homeOf.J, asks = -1; if (wish != null) for (int k = 0; k < n; k++) if (Folk.Name(k) == wish.who && (home.Of(Folk.People[k]) != null || Idle(Folk.People[k], k))) { asks = k; break; } home.Asker = asks;
            if (asks >= 0 && home.Of(Folk.People[asks]) == null) home.Enter(Folk.People[asks], null, asks, already); int grown = home.List.FindAll(o => !o.Child).Count, small = home.List.Count - grown, most = (home.Night ? 2 : Rooms.CALLERS - 1) + (asks >= 0 ? 1 : 0); if (!already && home.List.Count > 0) most = System.Math.Min(most, grown + 1);
            for (int q = 0; q < n && grown < most; q++) { int k = (from + q * 5) % n; var f = Folk.People[k]; if (Idle(f, k) && home.Of(f) == null) { home.Enter(f, null, k, already); grown++; } } if (home.Night) return;
            foreach (var h in View.Kids.List) if (small < 2 && home.Of(h) == null && Dwells(h, homeOf)) { home.Enter(null, h, h.K, already); small++; }
        }
        // step U1194: in the people's hall: who plays, and those who look on, in the evening more of them
        void Spectators(bool already)
        {
            int n = Folk.People.Count, from = homeOf.I * 7 + homeOf.J, most = home.Night ? Rooms.SPECTATORS : Rooms.SPECTATORS - 2, grown = home.List.FindAll(o => !o.Child).Count, small = home.List.Count - grown; if (!already && home.List.Count > 0) most = System.Math.Min(most, grown + 1);
            for (int q = 0; q < n && grown < most; q++) { int k = (from + q * 5) % n; var f = Folk.People[k]; if (Idle(f, k) && home.Of(f) == null) { home.Enter(f, null, k, already); grown++; } }
            foreach (var h in View.Kids.List) if (small < 3 && home.Of(h) == null && Dwells(h, homeOf)) { home.Enter(null, h, h.K, already); small++; }
        }
        // step U1195: in the lighthouse: its keepers, in the evening two of them, and by day a child
        void Watchmen(bool already)
        {
            int n = Folk.People.Count, from = homeOf.I * 7 + homeOf.J, most = home.Night ? Rooms.KEEPERS - 1 : Rooms.KEEPERS, grown = home.List.FindAll(o => !o.Child).Count, small = home.List.Count - grown; if (!already && home.List.Count > 0) most = System.Math.Min(most, grown + 1);
            for (int q = 0; q < n && grown < most; q++) { int k = (from + q * 5) % n; var f = Folk.People[k]; if (Idle(f, k) && home.Of(f) == null) { home.Enter(f, null, k, already); grown++; } } if (home.Night) return;
            foreach (var h in View.Kids.List) if (small < 1 && home.Of(h) == null && Dwells(h, homeOf)) { home.Enter(null, h, h.K, already); small++; }
        }
        // step U1196: in the bakery: its baker and a helper, one customer after another, and by day a child or two
        int served;
        void Crew(bool already)
        {
            int n = Folk.People.Count, from = homeOf.I * 7 + homeOf.J, bakers = home.List.FindAll(o => !o.Child && !o.Buyer).Count, small = home.List.FindAll(o => o.Child).Count; bool buys = home.List.Exists(o => o.Buyer); for (int k = 0; k < n && bakers < Rooms.OVENMEN; k++) if (Folk.People[k].Role == homeOf && home.Of(Folk.People[k]) == null) { home.Enter(Folk.People[k], null, k, already); bakers++; }
            for (int q = 0; q < n && (bakers < Rooms.OVENMEN || !buys && !home.Night); q++) { int k = (from + (q + served) * 5) % n; var f = Folk.People[k]; if (!Idle(f, k) || home.Of(f) != null) continue; home.Enter(f, null, k, already); if (bakers < Rooms.OVENMEN) bakers++; else { buys = true; served += q + 1; } if (!already) break; } if (home.Night) return;
            foreach (var h in View.Kids.List) if (small < 2 && home.Of(h) == null && Dwells(h, homeOf)) { home.Enter(null, h, h.K, already); small++; }
        }
        // the accordion in the hands of who plays it (Core/Strangers), as at the bench before the hall (NHallView)
        Mesh squeezed, endpiece;
        void Accordion(Matrix4x4 at, double drop)
        {
            if (squeezed == null) { bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma; squeezed = BuildingView.Later("own_acc_bel", gamma); endpiece = BuildingView.Later("own_acc_end", gamma); if (lodged == null) lodged = new Material(Shader.Find("TerraMir/Smooth")) { name = "Things of a traveller" }; }
            var d = at * Matrix4x4.Translate(new Vector3(0, -(float)drop, 0)); var c = Strangers.CHEST; double wide = home.Bellows(Time.time); void Lay(Mesh m, Matrix4x4 w) => Draws.One(m, w, lodged, 0, null, 0, null, ShadowCastingMode.On, true); Lay(squeezed, d * Matrix4x4.TRS(LandView.ToWorld(c[0], c[1], c[2]), Quaternion.identity, new Vector3((float)wide, 1, 1))); for (int e = -1; e <= 1; e += 2) Lay(endpiece, d * Matrix4x4.Translate(LandView.ToWorld(c[0] + e * Strangers.EndX(wide), c[1], c[2])));
        }
        // step U1208: what they have in their hands of an evening (Core/Eventide): a book and the page that is turned; the needles, the scarf, the ball of wool on the rug and the thread between them
        Mesh book, leaf, needles, scarf, wool, thread;
        void Things1()
        {
            if (book != null) return; bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma; Mesh M(string name) => BuildingView.Later(name, gamma); book = M("own_home_book"); leaf = M("own_home_leaf"); needles = M("rs_vz_knit"); scarf = M("rs_vz_scarf"); wool = M("rs_vz_ball"); thread = M("own_home_thread"); if (lodged == null) lodged = new Material(Shader.Find("TerraMir/Smooth")) { name = "Things of a traveller" };
        }
        void Lay(Mesh m, Matrix4x4 at) => Draws.One(m, at, lodged, 0, null, 0, null, ShadowCastingMode.On, true);
        void Reading(Matrix4x4 at, double drop)
        {
            Things1(); var p = HouseLife.BOOKAT; var open = at * Matrix4x4.TRS(LandView.ToWorld(p[0], p[1] - drop, p[2]), Quaternion.AngleAxis((float)HouseLife.BOOKLEANS * Mathf.Rad2Deg, Vector3.right), Vector3.one); Lay(book, open);
            if (home.Leaf > 0 && home.Leaf < 1) Lay(leaf, open * Matrix4x4.TRS(LandView.ToWorld(0, .0016, 0), Quaternion.AngleAxis((float)HouseLife.Over(home.Leaf) * Mathf.Rad2Deg, Vector3.forward), Vector3.one));
        }
        void Knitting(Matrix4x4 room, Matrix4x4 at, double drop)
        {
            Things1(); var p = HouseLife.KNITAT; float tick = (float)home.Stitch; Lay(needles, at * Matrix4x4.TRS(LandView.ToWorld(p[0], p[1] - drop, p[2]), Quaternion.AngleAxis(.35f * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis(tick * .12f * Mathf.Rad2Deg, Vector3.forward), Vector3.one));
            Lay(scarf, at * Matrix4x4.TRS(LandView.ToWorld(p[0], p[1] - drop - .003, p[2] - .005), Quaternion.AngleAxis(tick * 2.3f, Vector3.forward), new Vector3(1, (float)home.Scarf, 1)));
            float size = (float)(HouseLife.WOOL / .0365); var lies = LandView.ToWorld(home.BallU, HouseLife.WOOL + .008, home.BallW); Vector3 ball = room.MultiplyPoint3x4(lies), from = at.MultiplyPoint3x4(LandView.ToWorld(p[0] + .030, p[1] - drop - .012, p[2] + .004)); Lay(wool, room * Matrix4x4.TRS(lies, Quaternion.AngleAxis(-(float)home.Rolled * Mathf.Rad2Deg, Vector3.forward), Vector3.one * size));
            var way = ball - from; if (way.sqrMagnitude > .001f) Lay(thread, Matrix4x4.TRS(from, Quaternion.LookRotation(-way), new Vector3(1, 1, way.magnitude)));
        }
        public bool AnyHome(Building b)
        {
            if (b.T == "museum" || b.T == "inn" || b.T == "hall" || b.T == "nhall" || SiteView.Crafts(b) || SiteView.High(b)) return true;
            if (b.T == "school") { foreach (var h in View.Kids.List) if (Learns(h, b)) return true; return false; }
            foreach (int k in View.Sites.HomeFolk(b)) if (Idle(Folk.People[k], k)) return true; foreach (var h in View.Kids.List) if (h.B == b && h.Ok && Idle(h)) return true; return false;
        }

        void Indoors(float dt)
        {
            if (sites == null) sites = View.GetComponent<SiteView>(); if (sites == null) return; var b = sites.Opened;
            if (b != null && b != homeOf) { homeOf = b; home = View.AtHome = new HouseLife(Rooms.Furnished(sites.RoomOf(b), View.Sites, b), 1187 + b.I * 31 + b.J, EveningView.Eve > .5) { Night = EveningView.Eve > .5 }; Folk.Indoors ??= f => View.AtHome != null && View.AtHome.Of(f) is HouseLife.One o && !o.Leaves; if (home.Depot != null) sites.Stock(home, true); if (home.Bank != null) sites.Cash(home, true); if (Orders.Of(home.P) is Orders.List1 asked && !asked.Once && Orders.Get(b.Taste, asked) is int wish && wish > 0) home.Order(wish, true); if (home.P.Pic && sites.PictureOf(b) != null) { home.Admire(View.ArtComes == b); View.ArtComes = null; } Serving(b); Gather(b, true); }
            if (View.School != null) View.School.Held = b != null && b.T == "school";      // the lesson lasts while one looks in
            if (homeOf == null) return; if (!sites.Within(homeOf, out var room, out _)) { homeOf = null; home = View.AtHome = null; return; }
            if (b != null) { if (Time.time >= homeNext) { homeNext = Time.time + 1; Serving(b); Gather(b, false); } home.Night = EveningView.Eve > (home.Night ? .45 : .62); home.Clock = Time.time; home.Update(dt, who => Dwells(who, homeOf)); }
            sites.Asleep(homeOf, home); if (home.List.Count == 0) return; int n = 0;
            grown ??= new Figures(SaveGame.MANY, false); small ??= new Figures(Kids.KID_N, true);
            foreach (var o in home.List)
            {
                if (n >= homeBlobs.Length) break; if (o.Comes > 0) continue; var at = room * Matrix4x4.TRS(LandView.ToWorld(o.U, o.Lift, o.W), Quaternion.AngleAxis(-(float)o.Rot * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)o.Tilt * Mathf.Rad2Deg, Vector3.right), Vector3.one); if (o.G != null) { Traveller(o, at); if (o.Lift < .02) homeBlobs[n++] = at; continue; } var by = o.Child ? small : grown; bool holds = home.Grasp(o, Time.time, out var right, out var left);
                by[o.K].Update(dt, o.U * (o.Child ? 1.7 : 1), o.W * (o.Child ? 1.7 : 1), o.Stance == Figure.Stance.Ground ? 0 : o.Lift - o.Foot, o.Beat, o.Stance, holds ? Figure.Hands.Hold : o.Hands); if (holds) by.Hold(o.K, right, left, dt); else by.Hold(o.K, null, null, dt); if (holds && o.Place == "band") Accordion(at, by[o.K].Drop); if (holds && home.Reads(o)) Reading(at, by[o.K].Drop); else if (holds && home.Knits(o)) Knitting(room, at, by[o.K].Drop); if (holds && home.Eats(o)) sites.Piece(o.Child ? at * Matrix4x4.Scale(Vector3.one * .6f) : at, by[o.K].Drop, right); else if (holds && o.Place == "bun") sites.Bun(homeOf, at * Matrix4x4.Scale(Vector3.one * .6f), by[o.K].Drop, right);
                if (o.Child) by.Add(o.K, at * Matrix4x4.Scale(Vector3.one * .6f), at * Matrix4x4.Translate(new Vector3(0, -.05f, 0)) * Matrix4x4.Scale(Vector3.one * .76f), o.H.Col); else by.Add(o.K, at, at, o.F.Col);
                if (o.Lift - o.Foot < .02) homeBlobs[n++] = o.Child ? at * Matrix4x4.Scale(Vector3.one * .6f) : at;
            }
            grown.Draw(); small.Draw(); lodgers?.Draw(); if (n > 0) Draws.Instanced(blob, 0, blobMat, homeBlobs, n, null, ShadowCastingMode.Off, false);
        }
        float homeNext;
        // step U1243: the treat on the table, as long as there is something of it
        void Serving(Building b) { if (b.T != "house" || b.Loaf == null && home.Treat == null) return; long now = Construction.Clock(); var t = Treatloaf.Read(b.Loaf); if (t != null && t.Over(now)) { b.Loaf = null; t = null; } home.Serve(t, t == null ? 0 : t.Gone(now), t != null && t.Fresh(now)); }

        // a traveller at the table with a mug, on the stool with the fiddle (Core/Strangers), as in the yard of the inn (InnView)
        Figures lodgers; Mesh hat, mug, fiddle, bow; Material lodged;
        void Traveller(HouseLife.One o, Matrix4x4 at)
        {
            if (lodgers == null)
            {
                bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma; lodgers = new Figures(Inn.COL.Length, false, Strangers.Guest); hat = BuildingView.Later("own_trv_hat", gamma); mug = BuildingView.Later("own_trv_mug", gamma); fiddle = BuildingView.Later("own_trv_fiddle", gamma); bow = BuildingView.Later("own_trv_bow", gamma); lodged = new Material(Shader.Find("TerraMir/Smooth")) { name = "Things of a traveller" };
            }
            int k = o.K % Inn.COL.Length; double t = Time.time, tilt = 0; bool plays = o.Place == "fiddle", drinks = o.Place == "board" && o.Hands == Figure.Hands.Hold; Grips.At? right = null, left = null; if (plays) { left = Strangers.Fingers; right = Strangers.Frog(t); } else if (drinks) { right = Strangers.Mug(t, o.G.Ph, out tilt); left = Strangers.REST; }
            var f = lodgers[k]; f.Update(Time.deltaTime, o.U, o.W, o.Lift, o.Beat, o.Stance, right != null ? Figure.Hands.Hold : o.Hands); lodgers.Hold(k, right, left, Time.deltaTime); lodgers.Add(k, at, at, Strangers.CLOTH[k], Strangers.FELT[k]); var d = at * Matrix4x4.Translate(new Vector3(0, -(float)f.Drop, 0));
            void Lay(Mesh m, Matrix4x4 w) => Draws.One(m, w, lodged, 0, null, 0, null, ShadowCastingMode.On, true); if (Strangers.FELT[k]) Lay(hat, d);
            if (plays) { var c = Strangers.CHIN; var r = right.Value; Lay(fiddle, d * Matrix4x4.TRS(LandView.ToWorld(c[0], c[1], c[2]), InnView.Along(Strangers.NECK), Vector3.one)); Lay(bow, d * Matrix4x4.TRS(LandView.ToWorld(r.X, r.Y, r.Z), InnView.Along(Strangers.BOW), Vector3.one)); }
            else if (drinks && right is Grips.At h) Lay(mug, d * Matrix4x4.TRS(LandView.ToWorld(h.X + .030, h.Y - .022, h.Z), Quaternion.AngleAxis(-(float)(tilt * Mathf.Rad2Deg), Vector3.right), Vector3.one));
        }

        // those of the house who are at home and not in the room yet
        void Gather(Building b, bool already)
        {
            if (b.T == "school") { Assemble(already); return; } if (b.T == "museum") { Guests(already); return; } if (b.T == "inn") { Diners(already); return; } if (b.T == "hall") { Callers(already); return; } if (b.T == "nhall") { Spectators(already); return; } if (SiteView.High(b)) { Watchmen(already); return; } if (SiteView.Crafts(b)) { Crew(already); return; }
            foreach (int k in View.Sites.HomeFolk(b)) { var f = Folk.People[k]; if (home.Of(f) == null && Idle(f, k)) home.Enter(f, null, k, already); }
            foreach (var h in View.Kids.List) if (h.B == b && h.Ok && Idle(h) && home.Of(h) == null) home.Enter(null, h, h.K, already); if (home.Gathers || home.ArtNew) Feasters(b, already);
        }
        // step U1243: to a treat all of the household come whom nobody sees at work, and a neighbour or a child from next door when there is still room at the table
        const int TABLED = 4; readonly HashSet<object> feasting = new HashSet<object>(); bool Away(double x, double z, Building b) => TerraMath.JsHypot(x - b.I - 1, z - b.J - 1) > (home.ArtNew ? 4.5 : SIGHT);      // (step U1284: who hangs up a picture comes from nearer, or nobody would)
        void Feasters(Building b, bool already)
        {
            if (already) feasting.Clear(); foreach (int k in View.Sites.HomeFolk(b)) { var f = Folk.People[k]; if (home.Of(f) == null && home.List.Count < TABLED && Away(f.X, f.Z, b)) { feasting.Add(f); home.Enter(f, null, k, already); } } foreach (var h in View.Kids.List) if (h.B == b && h.Ok && home.Of(h) == null && home.List.Count < TABLED && Away(h.X, h.Z, b)) { feasting.Add(h); home.Enter(null, h, h.K, already); }
            int n = Folk.People.Count, from = b.I * 7 + b.J, small = home.List.FindAll(o => o.Child).Count; foreach (var h in View.Kids.List) if (small < 1 && home.List.Count < TABLED && h.Ok && home.Of(h) == null && (Idle(h) || Away(h.X, h.Z, b))) { small++; feasting.Add(h); home.Enter(null, h, h.K, already); }
            for (int q = 0; q < n && home.List.Count < TABLED - 1; q++) { int k = (from + q * 5) % n; var f = Folk.People[k]; if (home.Of(f) != null || !Idle(f, k)) continue; feasting.Add(f); home.Enter(f, null, k, already); }
        }
        bool Feasts(object who, Building b) => home != null && (home.Gathers || home.ArtNew) && b == homeOf && feasting.Contains(who) && (who is Folk.Person f ? Idle(f, 0) || Away(f.X, f.Z, b) : who is Kids.Kid h && h.Ok && (Idle(h) || Away(h.X, h.Z, b)));
    }
}
