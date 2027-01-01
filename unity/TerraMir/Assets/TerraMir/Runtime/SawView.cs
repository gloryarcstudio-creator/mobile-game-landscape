// Step U1246 (Core/Sawroom, Core/Sawyers): what moves in the sawmill that is looked into: the logs on the slope and the one on its carriage, the cuts that grow along it, the boards and slabs, the sash with its blades, rod, shaft and
// flywheel, the seams of the belt, the lever, the sawdust that falls from the blades, the children's broom and blocks.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed partial class SiteView
    {
        // for each wood the log, the slab, the board, a block; then what there is one of
        const int SAWSOLE = 4 * Herds.LOGKINDS;
        static void Sawforms(System.Func<string, System.Action<Sculpt>, Sheet> make, List<Sheet> made)
        {
            for (int k = 0; k < Herds.LOGKINDS; k++) { int kind = k; made.Add(make("Log", m => Herds.Sawlog(m, kind))); made.Add(make("Slab", m => Herds.Sawslab(m, kind))); made.Add(make("Board", m => Herds.Sawnboard(m, kind))); made.Add(make("Block", m => Herds.Sawblock(m, kind))); }
            made.Add(make("Cuts", Herds.Sawkerf)); made.Add(make("Sash of the saw", Herds.Sawsash)); made.Add(make("Shaft of the saw", Herds.Sawshaft)); made.Add(make("Rod of the saw", Herds.Sawrod)); made.Add(make("Flywheel", Herds.Sawwheel)); made.Add(make("Seam", Herds.Sawseam)); made.Add(make("Carriage", Herds.Sawtrolley));
            made.Add(make("Lever of the saw", Herds.Sawlever)); made.Add(make("Ratchet", Herds.Sawratchet)); made.Add(make("Pegs", Herds.Sawstop)); made.Add(make("Flake", Herds.Sawchip)); made.Add(make("Sawdust", Herds.Sawheap)); made.Add(make("Broom", Herds.Sawbroom)); made.Add(make("Saw file", Herds.Smithfile));
        }
        void Gangs(Inside o)
        {
            var home = View.AtHome != null && View.AtHome.P == o.P ? View.AtHome : null; var c = home?.Gang; if (o.Props == null || c == null) return; Vector3 V(double x, double y, double z) => LandView.ToWorld(x, y, z); Vector3 P(double[] v) => LandView.ToWorld(v[0], v[1], v[2]); const float DEG = Mathf.Rad2Deg;
            void Lay(int prop, Matrix4x4 at, bool casts = true) => Draws.One(o.Props[prop], o.At * at, o.Things, 0, null, 0, null, casts ? ShadowCastingMode.On : ShadowCastingMode.Off, true); int Wood(int kind, int what) => kind * 4 + what;
            // a turn round the line of the track (x), round the upright, round what points to the front (z: from up towards the right)
            Quaternion Rolled(double a) => Quaternion.AngleAxis(-(float)a * DEG, Vector3.right); Quaternion Yawed(double a) => Quaternion.AngleAxis(-(float)a * DEG, Vector3.up); Quaternion Spun(double a) => Quaternion.AngleAxis(-(float)a * DEG, Vector3.forward); float now = (float)home.Clock;
            // the logs on the slope; the one that rolls down to the carriage
            double slide = c.Slide, r = Rooms.LOGR, mid = -Rooms.SAWRUN; double Eased(double t) => t * t * (3 - 2 * t); double off = Eased(slide); for (int k = 0; k < 3; k++) { var at = Rooms.Deckspot(k + off); float size = Mathf.Max(.04f, (float)c.Fresh[k]); Lay(Wood(c.Deck[k], 0), Matrix4x4.TRS(V(mid, at[1], at[0]), Rolled(1.3 * k + off * 2.05), Vector3.one * size)); }
            double x = c.Carriage, feed = c.Feed; var bed = V(x, 0, Rooms.SAWLINE); Lay(SAWSOLE + 6, Matrix4x4.Translate(bed)); if (c.Has)
            {
                if (c.Rolls < 1) { double t = c.Rolls * c.Rolls * (1.6 - .6 * c.Rolls), w0 = Rooms.Deckspot(0)[0], y0 = Rooms.Deckspot(0)[1]; double w = w0 + (Rooms.SAWLINE - w0) * t, y = y0 + (Rooms.LOGY - y0) * t + .010 * Mathf.Sin(Mathf.PI * (float)t); Lay(Wood(c.Kind, 0), Matrix4x4.TRS(V(x, y, w), Rolled((w - Rooms.SAWLINE) / r), Vector3.one)); }
                else if (feed < 1)
                {
                    Lay(Wood(c.Kind, 0), Matrix4x4.Translate(V(x, Rooms.LOGY, Rooms.SAWLINE))); double front = x + Rooms.LOGHALF, cut = System.Math.Min(2 * Rooms.LOGHALF, front); if (cut > .002) Lay(SAWSOLE, Matrix4x4.TRS(V(front - cut, Rooms.LOGY, Rooms.SAWLINE), Quaternion.identity, new Vector3((float)cut, 1, 1)), false);
                }
                else
                {
                    for (int j = 3 - c.Left; j < 3; j++) Lay(Wood(c.Kind, 2), Matrix4x4.Translate(P(HouseLife.Boardspot(c, j)))); if (c.Slabs) foreach (int e in new[] { 0, 1 }) Lay(Wood(c.Kind, 1), Matrix4x4.TRS(V(x, Rooms.LOGY, Rooms.SAWLINE + (e == 0 ? .008 : -.008) * c.Open), Yawed(e * System.Math.PI), Vector3.one));
                }
            }
            // the two slabs on their way to the heap beside the track, and there until the next log
            if (c.Tips > 0) for (int e = 0; e < 2; e++) { float t = Mathf.Clamp01((float)c.Tips * 1.25f - e * .25f), n = t * t * (3 - 2 * t); var from = V(Rooms.SAWRUN, Rooms.LOGY, Rooms.SAWLINE + (e == 0 ? .008 : -.008)); var to = P(Herds.Slabspot(3 + e)); var lies = Quaternion.LookRotation(Vector3.up, Vector3.forward); var at = Vector3.Lerp(from, to, n) + Vector3.up * (.085f * Mathf.Sin(Mathf.PI * n)); Lay(Wood(c.Tipped, 1), Matrix4x4.TRS(at, Quaternion.Slerp(Yawed(e * System.Math.PI), lies * Slabturn, n), Vector3.one * Mathf.Max(.02f, (float)c.Shown))); }
            foreach (var b in c.Boards) { bool shelf = b.At == HouseLife.Rests.Shelf || b.At == HouseLife.Rests.Basket; float up = (float)Eased(b.Up); Lay(Wood(b.Dye, 2), Matrix4x4.TRS(V(b.U, b.Y, b.W), Yawed(b.Rot) * Quaternion.AngleAxis(shelf ? 3.4f * (float)Eased(System.Math.Min(1, b.Up)) : 0, Vector3.right) * Spun(up * System.Math.PI / 2), Vector3.one * (float)System.Math.Max(.05, b.Size))); }
            // the saw: the shaft turns, the rod follows its pin, the sash goes up and down
            double crank = c.Crank, sash = c.Sash; Lay(SAWSOLE + 2, Matrix4x4.TRS(V(0, Rooms.SAWSHAFT, Rooms.SAWLINE), Spun(crank), Vector3.one)); { double px = Rooms.SAWSTROKE * System.Math.Sin(crank), py = Rooms.SAWSHAFT + Rooms.SAWSTROKE * System.Math.Cos(crank); Lay(SAWSOLE + 3, Matrix4x4.TRS(V(px, py, Rooms.SAWLINE), Spun(System.Math.Asin(px / Rooms.SAWROD)), Vector3.one)); } Lay(SAWSOLE + 1, Matrix4x4.Translate(V(0, sash, Rooms.SAWLINE)));
            Lay(SAWSOLE + 4, Matrix4x4.TRS(V(Rooms.FLYAT[0], Rooms.FLYAT[1], Rooms.BELTW), Spun(c.Angle), Vector3.one)); double run = c.Angle * Rooms.FLYR / Rooms.Beltlong; for (int k = 0; k < 7; k++) { var q = Rooms.Beltspot(run + k / 7.0); Lay(SAWSOLE + 5, Matrix4x4.TRS(V(q[0], q[1], Rooms.BELTW), Quaternion.AngleAxis(Mathf.Atan2((float)q[3], (float)q[2]) * DEG, Vector3.forward), Vector3.one), false); }
            var pivot = P(Rooms.SAWLEVER); Lay(SAWSOLE + 7, Matrix4x4.TRS(pivot, Spun(c.Tilt), Vector3.one)); Lay(SAWSOLE + 8, Matrix4x4.TRS(pivot + new Vector3(-.034f, .018f, -.016f), Spun(x * 22), Vector3.one)); Lay(SAWSOLE + 9, Matrix4x4.Translate(new Vector3((float)mid, -.046f * (1 - (float)c.Stop), 0)));
            Lay(SAWSOLE + 13, Matrix4x4.TRS(P(c.File.At), Yawed(c.File.Yaw) * Rolled(c.File.Pitch), Vector3.one));
            // the sawdust: the heap under the blades, a smaller one before the track, flakes that fall while the saw cuts, a little dust in the air
            float dust = (float)c.Dust; Lay(SAWSOLE + 11, Matrix4x4.TRS(V(-.012, .0004, Rooms.SAWLINE), Quaternion.identity, new Vector3(.078f * dust, .034f * dust, .070f)), false); Lay(SAWSOLE + 11, Matrix4x4.TRS(V(.026, .0004, .098), Yawed(1.1), new Vector3(.044f * (.55f + .45f * dust), .013f * dust, .034f)), false);
            if (c.Cuts)
            {
                for (int k = 0; k < 26; k++) { float phase = now * 1.9f + k * .3846f, t = Mathf.Repeat(phase, 1); int n = Mathf.FloorToInt(phase) * 31 + k; float side = Unrest(n, 71) - .5f, ahead = .020f + .060f * Unrest(n, 72), fall = .9f * t * t * .30f; float y = (float)Rooms.LOGY - .030f - .020f * Unrest(n, 73) - fall; if (y < .006f) continue; float s = .75f + .9f * Unrest(n, 74); Lay(SAWSOLE + 10, Matrix4x4.TRS(V(-.012 - ahead * t, y, Rooms.SAWLINE + side * (.090 + .05 * t)), Quaternion.Euler(400 * t + 50 * k, 300 * t, 70 * k), Vector3.one * s), false); }
                if (Draws.Puffs != null) for (int k = 0; k < 4; k++) { float t = Mathf.Repeat(now * .42f + k * .25f, 1); int n = Mathf.FloorToInt(now * .42f + k * .25f) * 7 + k; var p = o.At.MultiplyPoint3x4(V(-.030 - .05 * t, .095 - .035 * t, Rooms.SAWLINE + .12 * (Unrest(n, 75) - .5f))); Draws.Puffs.Soft(p.x, p.y, -p.z, .016f + .034f * t, t, new Color(.93f, .80f, .56f), .30f, 60 + k); }
            }
            // the broom; the tower of blocks
            { var lean = P(c.Stick); if (lean.sqrMagnitude > 1e-6f) Lay(SAWSOLE + 12, Matrix4x4.TRS(P(c.Broom), Quaternion.FromToRotation(Vector3.up, lean) * Quaternion.Euler(0, 20, 0), Vector3.one * .88f)); } for (int k = 0; k < HouseLife.BLOCKS; k++) { var at = HouseLife.Blockspot(c, k, out double turn); Lay(Wood(k % Herds.LOGKINDS, 3), Matrix4x4.TRS(P(at), Yawed(turn), Vector3.one)); }
        }
        // from a slab on the carriage (its round side to the front) to one that lies on its flat side
        static readonly Quaternion Slabturn = Quaternion.identity;

        // what the card says of the saw, the logs, the flywheel and the boards
        public static readonly string[] SAWNAMES = { "Пилорама", "Брёвна на горке", "Маховик", "Готовые доски" }; static readonly string[] LOGGED = { "сосна", "берёза", "дуб" };
        public static string Sawed(HouseLife home, int at)
        {
            var c = home?.Gang; if (c == null) return ""; if (at == 1) return "Следующие: " + LOGGED[c.Deck[0]] + ", " + LOGGED[c.Deck[1]] + ", " + LOGGED[c.Deck[2]]; if (at == 2) return c.Speed < .4 ? "Сейчас стоит: ждёт нового бревна" : c.Speed < 2 ? "Разгоняется: колесо тяжёлое" : "Один оборот поднимает пилу почти три раза";
            if (at == 3) { int n = c.On(HouseLife.Rests.Shelf); return n == 0 ? "Всё разобрали, скоро напилят ещё" : "Сосна " + c.Of(0) + ", берёза " + c.Of(1) + ", дуб " + c.Of(2); }
            if (!c.Has || c.Rolls < 1) return "Ждёт бревно с горки"; return c.Feed < 1 ? "Из бревна выйдет три доски: распилено " + (int)(c.Feed * 100) + " %" : c.Left == 0 ? "Доски уже в стойке" : "Бревно распилено, осталось снять " + (c.Left == 1 ? "одну доску" : c.Left == 2 ? "две доски" : "три доски");
        }
    }
}
