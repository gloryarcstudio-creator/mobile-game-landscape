// Step U1226 (Core/Smithroom, Core/Smiths): what moves in the smithy that is looked into: the coals that breathe with the bellows, the piece of iron as it takes shape and cools, tongs and hammer, sparks, steam over the tub, the finished
// things on their hooks, the file, the children's magnet and rag.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed partial class SiteView
    {
        // for each kind its five stages, then the same as they shine; the finished ones; then what there is one of
        static int GLOWS => Herds.IRONKINDS * Herds.IRONSTAGES; static int WARED => 2 * GLOWS; static int ALONE => WARED + Herds.IRONKINDS;
        static void Ironforms(System.Func<string, System.Action<Sculpt>, Sheet> make, List<Sheet> made, bool dim)
        {
            for (int e = 0; e < 2; e++) for (int k = 0; k < Herds.IRONKINDS; k++) for (int s = 0; s < Herds.IRONSTAGES; s++) { int kind = k, stage = s; bool glow = e > 0; made.Add(make(glow ? "Heat of iron" : "Iron", m => Herds.Ironstage(m, kind, stage, glow))); } for (int k = 0; k < Herds.IRONKINDS; k++) { int kind = k; var ware = make("Ironware", m => Herds.Ironware(m, kind)); if (k == 2) Kindle(ware, dim, new List<Quayside.Light>()); made.Add(ware); }
            made.Add(make("Tongs", Herds.Smithtongs)); made.Add(make("Smith's hammer", Herds.Smithhammer)); made.Add(make("File", Herds.Smithfile)); made.Add(make("Nail", Herds.Smithnail)); made.Add(make("Magnet", Herds.Smithmagnet)); made.Add(make("Thread", Herds.Smiththread)); made.Add(make("Wand", Herds.Smithwand)); made.Add(make("Rag", Herds.Smithrag));
            made.Add(make("Lid of the bellows", Herds.Blastlid)); made.Add(make("Leather of the bellows", Herds.Blastskin)); made.Add(make("Lever of the bellows", Herds.Blastlever)); made.Add(make("Rod of the bellows", Herds.Blastrod)); made.Add(make("Heat of the hearth", Herds.Hearthcoals)); made.Add(make("Bright chip", Herds.Smithspark));
        }
        static Material hearthHot, ironHot, chipHot; static readonly int HotId = Shader.PropertyToID("_Color");
        static Material Shining(ref Material m, string name) { if (m == null) { var s = Shader.Find("TerraMir/Glow"); m = new Material(s) { name = name, renderQueue = 3003 }; m.SetFloat("_Cull", 2); } return m; }
        // the chips are of one bright colour, seen against a pale apron as well as against the coals
        static Material Chips() { if (chipHot == null) { chipHot = new Material(Shader.Find("TerraMir/Unlit")) { name = "Bright chips" }; chipHot.SetVector(HotId, new Vector4(1, .50f, .060f, 1)); } return chipHot; }
        // the light of hot iron: dark red, orange, at last yellow
        static Vector4 Heated(float h) { h = Mathf.Clamp01(h); return new Vector4(2.1f * Mathf.Pow(h, 1.15f), .90f * Mathf.Pow(h, 1.9f), .15f * h * h * h, 1); }
        void Irons(Inside o)
        {
            var home = View.AtHome != null && View.AtHome.P == o.P ? View.AtHome : null; var c = home?.Iron; if (o.Props == null || c == null) return; Vector3 V(double x, double y, double z) => LandView.ToWorld(x, y, z); Vector3 P(double[] v) => LandView.ToWorld(v[0], v[1], v[2]);
            void Lay(int prop, Matrix4x4 at) => Draws.One(o.Props[prop], o.At * at, o.Things, 0, null, 0, null, ShadowCastingMode.On, true); void Shine(int prop, Matrix4x4 at, Material with) => Draws.One(o.Props[prop], o.At * at, with, 0, null, 0, null, ShadowCastingMode.Off, false);
            Matrix4x4 As(double[] at, double yaw, double pitch, float size = 1) => Matrix4x4.TRS(P(at), Quaternion.AngleAxis(-(float)yaw * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)pitch * Mathf.Rad2Deg, Vector3.right), Vector3.one * size); Matrix4x4 Pose(HouseLife.Held h) => As(h.At, h.Yaw, h.Pitch); float now = (float)home.Clock;
            // the coals and the flame over them
            float fire = (float)c.Fire, breath = fire * (.86f + .10f * Mathf.Sin(now * 5.3f) * Mathf.Sin(now * 1.9f) + .05f * Mathf.Sin(now * 11)); var hearth = Shining(ref hearthHot, "Hot coals"); hearth.SetVector(HotId, new Vector4(1.7f * breath, .58f * breath * breath, .10f * breath * breath * breath, 1)); var bed = V(Rooms.FORGEAT[0], Rooms.COALY - .004, Rooms.FORGEAT[1]); Shine(ALONE + 12, Matrix4x4.Translate(bed), hearth);
            if (Draws.Flames != null) { Draws.Flames.Burn(o.At.MultiplyPoint3x4(bed + new Vector3(.018f, .006f, .012f)), .075f + .055f * fire, .035f + .085f * fire * (.9f + .1f * Mathf.Sin(now * 7)), true); if (fire > .55f) Draws.Flames.Burn(o.At.MultiplyPoint3x4(bed + new Vector3(-.036f, .004f, -.010f)), .05f * fire, .065f * fire, true); }
            // the piece in the tongs
            if (c.Has)
            {
                var piece = Pose(c.Piece) * Matrix4x4.Scale(Vector3.one * Mathf.Max(.05f, (float)c.Grown)); if (c.Cold) Lay(WARED + c.Kind, piece); else { int k = c.Kind * Herds.IRONSTAGES + c.Stage; Lay(k, piece); if (c.Hot > .02) { var hot = Shining(ref ironHot, "Hot iron"); hot.SetVector(HotId, Heated((float)c.Hot)); Shine(GLOWS + k, piece, hot); } }
            }
            Lay(ALONE, Pose(c.Tongs1)); Lay(ALONE + 1, Pose(c.Hammer)); Lay(ALONE + 2, Pose(c.File)); foreach (var h in c.Wares) Lay(WARED + h.Dye, As(new[] { h.U, h.Y, h.W }, h.Rot, System.Math.PI / 2));
            // sparks fly from under the hammer and fade as they fall; small ones rise from the coals while the bellows blow
            float since = (float)c.Since; if (since < .62f && c.Blows > 0)
            {
                var chip = Chips(); var from = V(Rooms.ANVILAT[0] - .008, Rooms.ANVILY + .010, Rooms.ANVILAT[1] - .002); int n = 8 + (int)(12 * Mathf.Clamp01((float)c.Hot * 1.3f)), seed = c.Blows * 31;
                for (int k = 0; k < n; k++) { float life = .26f + .34f * Unrest(k, seed + 1), t = since / life; if (t >= 1) continue; float a = 6.283f * Unrest(k, seed + 2), out0 = .16f + .40f * Unrest(k, seed + 3), up = .22f + .42f * Unrest(k, seed + 4); var v = new Vector3(out0 * Mathf.Cos(a), up - 1.9f * since, out0 * Mathf.Sin(a)); var p = from + new Vector3(v.x * since, up * since - .95f * since * since, v.z * since); if (p.y < .004f) continue; float s = (1 - t * t) * (1.0f + .7f * Unrest(k, seed + 5)); Shine(ALONE + 13, Matrix4x4.TRS(p, Quaternion.LookRotation(v), new Vector3(s, s, s * (1 + 1.6f * v.magnitude))), chip); }
            }
            if (fire > .6f) { var chip = Chips(); for (int k = 0; k < 6; k++) { float t = Mathf.Repeat(now * .55f + k * .167f, 1); int n = Mathf.FloorToInt(now * .55f + k * .167f) * 6 + k; float s = .62f * Mathf.Sin(Mathf.PI * t) * (fire - .5f) * 2; Shine(ALONE + 13, Matrix4x4.TRS(bed + new Vector3(.12f * (Unrest(n, 51) - .5f) + .02f * Mathf.Sin(t * 6 + k), .02f + .24f * t, .07f * (Unrest(n, 52) - .5f)), Quaternion.LookRotation(Vector3.up), new Vector3(s, s, s * .7f)), chip); } }
            // steam when the iron goes into the water
            if (Draws.Puffs != null && c.Steam < 2.6) for (int k = 0; k < 9; k++) { float t = ((float)c.Steam - k * .15f) / 1.25f; if (t <= 0 || t >= 1) continue; var p = o.At.MultiplyPoint3x4(V(Rooms.QUENCHAT[0] + .030 * (Unrest(k, 61) - .5) + .02 * t * Mathf.Sin(k * 2.1f), Rooms.WATERY + .010 + .24 * t, Rooms.QUENCHAT[1] + .030 * (Unrest(k, 62) - .5))); Draws.Puffs.Soft(p.x, p.y, -p.z, .020 + .046 * t, t, new Color(.88f, .90f, .90f), .62f, 40 + k); }
            // the bellows: the lid on its hinge, the leather stretched under it, the rod, the lever
            var hinge = P(Rooms.BLASTAT); float lid = (float)c.Lid, tilt = (float)c.Tilt; Lay(ALONE + 8, Matrix4x4.TRS(hinge, Quaternion.AngleAxis(lid * Mathf.Rad2Deg, Vector3.forward), Vector3.one)); Lay(ALONE + 9, Matrix4x4.TRS(hinge, Quaternion.identity, new Vector3(1, Mathf.Tan(lid) * (float)Rooms.BLASTLONG, 1)));
            var pivot = V(Rooms.LEVERAT[0], Rooms.LEVERY, Rooms.LEVERAT[1] - .012); Lay(ALONE + 10, Matrix4x4.TRS(pivot, Quaternion.AngleAxis(tilt * Mathf.Rad2Deg, Vector3.right), Vector3.one)); { var foot = V(Rooms.LEVERAT[0], c.Lidend + .012, Rooms.BLASTAT[2]); var top = pivot + new Vector3(0, -(float)Rooms.RODAT * Mathf.Sin(tilt), (float)Rooms.RODAT * Mathf.Cos(tilt)); Lay(ALONE + 11, Matrix4x4.TRS(foot, Quaternion.FromToRotation(Vector3.up, top - foot), new Vector3(1, (top - foot).magnitude, 1))); }
            // the nails on the floor and on the magnet, which hangs from the wand; the shoe that is rubbed
            var tied = P(c.Magnet); Lay(ALONE + 4, Matrix4x4.TRS(tied, Quaternion.AngleAxis(12 * Mathf.Sin(now * 2.3f) * (c.Picks ? 1 : 0), Vector3.forward), Vector3.one)); Lay(ALONE + 6, Pose(c.Wand)); if (c.Picks) { var tip = P(HouseLife.Along1(c.Wand, .099)); var d = tip - tied; if (d.sqrMagnitude > 1e-6f) Lay(ALONE + 5, Matrix4x4.TRS(tied, Quaternion.FromToRotation(Vector3.up, d), new Vector3(1, d.magnitude, 1))); }
            for (int k = 0; k < 3; k++)
            {
                double r = c.Round1; Vector3 floor = V(Rooms.NAILSAT[k][0], .0026, Rooms.NAILSAT[k][1]), held = tied + new Vector3((k - 1) * .0085f, -.0335f, (k % 2) * .004f), tin = V(Rooms.NAILCAN[0], .020, Rooms.NAILCAN[1]); var lying = Quaternion.Euler(0, 70 * k + 20, 0); var hangs = Quaternion.AngleAxis(-90, Vector3.right);
                if (c.Sticks(k)) { float n = Mathf.Clamp01((float)(r - .72 - k) / .09f); Lay(ALONE + 3, Matrix4x4.TRS(Vector3.Lerp(floor, held, n), Quaternion.Slerp(lying, hangs, n), Vector3.one)); } else if (r >= 4.2 && r < 4.5) { float n = (float)(r - 4.2) / .3f; Lay(ALONE + 3, Matrix4x4.TRS(Vector3.Lerp(held, tin, n * n), hangs, Vector3.one)); } else if (c.Lies1(k) > .02) Lay(ALONE + 3, Matrix4x4.TRS(floor, lying, Vector3.one * (float)c.Lies1(k)));
            }
            Lay(WARED, Pose(c.Shoe) * Matrix4x4.Scale(Vector3.one * .92f)); Lay(ALONE + 7, Matrix4x4.TRS(P(c.Rag), Quaternion.Euler(0, 40 * Mathf.Sin((float)c.Rub * 3), 0), Vector3.one * .8f));
        }
        // what the card says of the forge, the anvil, the vice and the wall
        public static readonly string[] IRONNAMES = { "Горн", "Наковальня", "Тиски", "Готовые изделия" }; static readonly string[] IRONTHINGS = { "подкова", "флюгер", "фонарь" };
        public static string Forged(HouseLife home, int at)
        {
            var c = home?.Iron; if (c == null) return ""; if (at == 0) return c.Pumps ? "Мехи раздувают угли добела" : c.Has && c.Now == HouseLife.Ironsteps.Heat ? "Железо греется в углях: " + (int)(System.Math.Min(1, c.Hot) * 100) + " %" : "Угли горят ровным жаром"; if (at == 2) return c.Files ? "Петлю шлифуют напильником" : "В тисках зажата дверная петля";
            if (at == 3) { int n = c.On(HouseLife.Rests.Shelf); return n == 0 ? "Всё разобрали, скоро скуют ещё" : "На стене " + n + " из " + Rooms.HOOKS + ": подковы, флюгеры, фонари"; }
            return c.Now == HouseLife.Ironsteps.Beat ? c.Shape < .3 ? "Пока это просто прут" : "Из прута выходит " + IRONTHINGS[c.Kind] + ": готово " + (int)(c.Shape / 4 * 100) + " %" : c.Has && !c.Cold && c.Half > 0 && c.Shape < 4 ? "Остывшее железо греют ещё раз" : c.Now >= HouseLife.Ironsteps.Dip ? "Готова новая вещь: " + IRONTHINGS[c.Kind] : "Ждёт раскалённый прут";
        }
    }
}
