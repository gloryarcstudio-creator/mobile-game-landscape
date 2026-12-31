// Step U1220 (Core/Horsebarn, Core/Grooms): what moves in the stable that is looked into: the three horses and the foal, whose heads turn about their necks and whose legs step, the hay in the troughs, the fork with its load, the brush,
// the apple, the door of the grey's box.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed partial class SiteView
    {
        const int HAYED = 0, FORKED = 1, LOADED = 2, BRUSHING = 3, TREATED = 4, STALLED = 5, KNEELAID = 6; Mesh[] mounts; Material hide;
        static readonly string[] MOUNTS = { "own_brn_mare", "own_brn_marehead", "own_brn_bay", "own_brn_bayhead", "own_brn_grey", "own_brn_greyhead", "own_brn_foal", "own_brn_foalhead" };
        static void Barnforms(System.Func<string, System.Action<Sculpt>, Sheet> make, List<Sheet> made)
        {
            made.Add(make("Hay in a trough", Herds.Troughhay)); made.Add(make("Hayfork", Herds.Hayfork)); made.Add(make("Hay on a fork", Herds.Forkhay)); made.Add(make("Brush for a horse", Herds.Bodybrush)); made.Add(make("Apple for a horse", Herds.Treatapple)); made.Add(make("Door of a box", m => Herds.Stalldoor(m, 2))); made.Add(make("Harness", Herds.Kneeharness));
        }
        void Barns(Inside o)
        {
            var home = View.AtHome != null && View.AtHome.P == o.P ? View.AtHome : null; var c = home?.Barn; if (o.Props == null || c == null) return; void Lay(int prop, Matrix4x4 at) => Draws.One(o.Props[prop], o.At * at, o.Things, 0, null, 0, null, ShadowCastingMode.On, true); Quaternion Turned(double yaw) => Quaternion.AngleAxis(-(float)yaw * Mathf.Rad2Deg, Vector3.up);
            if (mounts == null) { mounts = new Mesh[MOUNTS.Length]; for (int k = 0; k < mounts.Length; k++) mounts[k] = k == 6 ? BuildingView.Figure(MOUNTS[k], gamma) : BuildingView.Later(MOUNTS[k], gamma); hide = new Material(Shader.Find("TerraMir/Smooth")) { name = "Horses in the stable" }; Gaits.Learn(mounts[6], Gait.Four(Herds.FOALX, Herds.FOALZ, Herds.FEET_WIDE, Herds.FOALHIP)); }
            for (int k = 0; k < 4; k++)
            {
                var h = k < 3 ? c.Horses[k] : c.Foal; var pivot = k < 3 ? Stable.HEAD : Herds.FOALHEAD; float breath = 1 + .006f * Mathf.Sin(Time.time * (1.5f + .2f * k) + k * 2); var at = o.At * Matrix4x4.TRS(LandView.ToWorld(h.U, .004, h.W), Turned(h.Rot), Vector3.one * (float)h.Size); void Draw(Mesh m, Matrix4x4 to) => Draws.One(m, to, hide, 0, null, 0, null, ShadowCastingMode.On, true);
                Draw(mounts[k * 2], at * Matrix4x4.Scale(new Vector3(breath, 1, 1))); Draw(mounts[k * 2 + 1], at * Matrix4x4.TRS(LandView.ToWorld(pivot[0], pivot[1], pivot[2]), Quaternion.AngleAxis(-(float)h.Yaw * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)h.Pitch * Mathf.Rad2Deg, Vector3.right), Vector3.one));
            }
            for (int k = 0; k < 3; k++) if (c.Full[k] > .02) { float full = (float)c.Full[k]; Lay(HAYED, Matrix4x4.TRS(LandView.ToWorld(Rooms.TROUGHS[k], Rooms.TROUGHY + .004, Rooms.TROUGHW), Turned(k * 3.1), new Vector3(.86f + .14f * full, .25f + .95f * full, .86f + .14f * full))); }
            var fork = Matrix4x4.TRS(Flip(c.Tip), Quaternion.LookRotation(-Flip(c.Along), Vector3.up), Vector3.one); Lay(FORKED, fork); if (c.Load > .02) Lay(LOADED, fork * Matrix4x4.Scale(Vector3.one * Mathf.Max(.2f, (float)c.Load)));
            if (!c.Dusk) Lay(BRUSHING, c.Brushes ? Matrix4x4.TRS(LandView.ToWorld(c.Brush[0], c.Brush[1], c.Brush[2]), Turned(c.Brush[3]) * Quaternion.AngleAxis((float)c.Brush[4] * Mathf.Rad2Deg, Vector3.right), Vector3.one) : Matrix4x4.TRS(LandView.ToWorld(Rooms.MENDBENCH[0] + .06, Rooms.MENDY + .015, Rooms.MENDBENCH[1]), Quaternion.AngleAxis(90, Vector3.right), Vector3.one));
            if (c.Offers && c.Whole > .05) Lay(TREATED, Matrix4x4.TRS(LandView.ToWorld(c.Apple[0], c.Apple[1], c.Apple[2]), Turned(c.Treat * .4), Vector3.one * (.55f + .45f * (float)c.Whole)));
            Lay(STALLED, Matrix4x4.TRS(LandView.ToWorld(Rooms.BOXES[2] + .021, 0, Rooms.BOXFRONT), Turned(c.Dusk ? 0 : -Rooms.OPENDOOR[1]), Vector3.one)); foreach (var who in home.List) if (who.Place == "mend") Lay(KNEELAID, Matrix4x4.TRS(LandView.ToWorld(who.U, who.Lift + .062, who.W + .105), Turned(who.Rot), Vector3.one));
        }
        // what the things in the stable say when they are touched
        public static readonly string[] BARNNAMES = { "Ромашка и Мотылёк", "Василёк", "Тучка", "Сеновал", "Сбруя" };
        public static string Stabled(HouseLife home, int k)
        {
            var c = home?.Barn; if (c == null) return ""; string Trough(int q) => c.Full[q] > .7 ? "кормушка полна" : c.Full[q] > .25 ? "сена ещё хватает" : "в кормушке почти пусто";
            switch (k) { case 0: return (c.Milk ? "Жеребёнок пьёт молоко" : c.Goal == 1 && !c.Walks ? "Жеребёнок выглядывает из-за дверцы" : "Жеребёнок не отходит от мамы") + ", " + Trough(0); case 1: return c.Offers ? "Любит яблоки, особенно с красным боком" : (c.Horses[1].Eats ? "Хрустит сеном" : "Ждёт угощения") + ", " + Trough(1); case 2: return c.Dusk ? "Дремлет в своём стойле, " + Trough(2) : c.Brushes ? "Её чистят щёткой, она щурится от удовольствия" : "Ждёт, когда её почистят"; case 3: return "Сено с летнего луга, хватит до новой травы"; default: return "Два седла, уздечки и бантик к празднику"; }
        }
    }
}
