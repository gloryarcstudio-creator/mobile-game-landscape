// Step U1187 (Core/HouseLife): those who are at home in the house whose roof is off. Whoever lives there and has nothing to do is seen in the room and not where they stood outside; called to work they go out of the door.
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
        bool Dwells(object who, Building b) => who is Folk.Person f ? Idle(f, 0) : who is Kids.Kid h && h.Ok && h.B == b && Idle(h);

        public bool AnyHome(Building b)
        {
            foreach (int k in View.Sites.HomeFolk(b)) if (Idle(Folk.People[k], k)) return true; foreach (var h in View.Kids.List) if (h.B == b && h.Ok && Idle(h)) return true; return false;
        }

        void Indoors(float dt)
        {
            if (sites == null) sites = View.GetComponent<SiteView>(); if (sites == null) return; var b = sites.Opened;
            if (b != null && b != homeOf) { homeOf = b; home = View.AtHome = new HouseLife(sites.RoomOf(b), 1187 + b.I * 31 + b.J); Folk.Indoors ??= f => View.AtHome != null && View.AtHome.Of(f) is HouseLife.One o && !o.Leaves; Gather(b, true); }
            if (homeOf == null) return; if (!sites.Within(homeOf, out var room, out _)) { homeOf = null; home = View.AtHome = null; return; }
            if (b != null) { if (Time.time >= homeNext) { homeNext = Time.time + 1; Gather(b, false); } home.Night = EveningView.Eve > (home.Night ? .45 : .62); home.Update(dt, who => Dwells(who, homeOf)); }
            sites.Asleep(homeOf, home); if (home.List.Count == 0) return; int n = 0;
            grown ??= new Figures(SaveGame.MANY, false); small ??= new Figures(Kids.KID_N, true);
            foreach (var o in home.List)
            {
                if (n >= homeBlobs.Length) break; var at = room * Matrix4x4.TRS(LandView.ToWorld(o.U, o.Lift, o.W), Quaternion.AngleAxis(-(float)o.Rot * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)o.Tilt * Mathf.Rad2Deg, Vector3.right), Vector3.one); var by = o.Child ? small : grown;
                by[o.K].Update(dt, o.U * (o.Child ? 1.7 : 1), o.W * (o.Child ? 1.7 : 1), o.Stance == Figure.Stance.Ground ? 0 : o.Lift, o.Beat, o.Stance, o.Hands); by.Hold(o.K, null, null, dt);
                if (o.Child) by.Add(o.K, at * Matrix4x4.Scale(Vector3.one * .6f), at * Matrix4x4.Translate(new Vector3(0, -.05f, 0)) * Matrix4x4.Scale(Vector3.one * .76f), o.H.Col); else by.Add(o.K, at, at, o.F.Col);
                if (o.Lift < .02) homeBlobs[n++] = o.Child ? at * Matrix4x4.Scale(Vector3.one * .6f) : at;
            }
            grown.Draw(); small.Draw(); if (n > 0) Draws.Instanced(blob, 0, blobMat, homeBlobs, n, null, ShadowCastingMode.Off, false);
        }
        float homeNext;

        // those of the house who are at home and not in the room yet
        void Gather(Building b, bool already)
        {
            foreach (int k in View.Sites.HomeFolk(b)) { var f = Folk.People[k]; if (home.Of(f) == null && Idle(f, k)) home.Enter(f, null, k, already); }
            foreach (var h in View.Kids.List) if (h.B == b && h.Ok && Idle(h) && home.Of(h) == null) home.Enter(null, h, h.K, already);
        }
    }
}
