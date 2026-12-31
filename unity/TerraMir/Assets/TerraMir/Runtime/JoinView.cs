// Step U1198 (Core/Joinroom, Core/Joiners): what moves in the joiner's house that is looked into: the board that becomes a seat and a back, the plane and its shavings, the saw, the mallet; the leg that takes shape on the lathe, its wheel;
// the chair that is put together on the stand and painted part by part, the brush and the pot; the finished chairs.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed partial class SiteView
    {
        // for bare wood and for each colour: a leg, the sticks, the seat, the posts, a board of the back; then the whole chairs, the brushes, the pots; then the stages of a leg, then what there is one of
        static readonly int HUES = Herds.STAINS.Length; const int PARTS = 5; static int WHOLE1 => (HUES + 1) * PARTS; static int BRUSHED => WHOLE1 + HUES; static int POTTED => BRUSHED + HUES; static int STAGED1 => POTTED + HUES; static int SINGLE => STAGED1 + Rooms.LEGSTAGES + 1;
        static void Joinforms(System.Func<string, System.Action<Sculpt>, Sheet> make, List<Sheet> made)
        {
            for (int h = -1; h < HUES; h++) { int dye = h; made.Add(make("Leg of a chair", m => Herds.Chairleg(m, dye))); made.Add(make("Sticks of a chair", m => Herds.Chairrungs(m, dye))); made.Add(make("Seat of a chair", m => Herds.Chairseat(m, dye))); made.Add(make("Posts of a chair", m => Herds.Chairposts(m, dye))); made.Add(make("Board of a chair", m => Herds.Chairslat(m, dye))); }
            for (int h = 0; h < HUES; h++) { int dye = h; made.Add(make("Painted chair", m => Herds.Paintedchair(m, dye))); } for (int h = 0; h < HUES; h++) { int dye = h; made.Add(make("Brush", m => Herds.Stainbrush(m, dye))); } for (int h = 0; h < HUES; h++) { int dye = h; made.Add(make("Pot of paint", m => Herds.Stainpot(m, dye))); } for (int k = 0; k <= Rooms.LEGSTAGES; k++) { int stage = k; made.Add(make("Leg on the lathe", m => Herds.Legstage(m, stage))); }
            made.Add(make("Flower", Herds.Backflowers)); made.Add(make("Rest of a board", Herds.Boardrest)); made.Add(make("Plane", Herds.Smoother)); made.Add(make("Saw", Herds.Handsaw)); made.Add(make("Joiner's mallet", Herds.Joinmallet)); made.Add(make("Gouge", Herds.Turngouge)); made.Add(make("Shaving", Herds.Woodcurl)); made.Add(make("Lathe wheel", Herds.Lathewheel)); made.Add(make("Treadle", Herds.Treadle)); made.Add(make("Top of the stand", Herds.Standtop));
        }
        static float Unrest(int k, int salt) => (float)Sculpt.Dice(k, salt);
        void Joins(Inside o)
        {
            var c = View.AtHome != null && View.AtHome.P == o.P ? View.AtHome.Make : null; if (o.Props == null || c == null) return; void Lay(int prop, Matrix4x4 at) => Draws.One(o.Props[prop], o.At * at, o.Things, 0, null, 0, null, ShadowCastingMode.On, true);
            Quaternion Turned(double yaw) => Quaternion.AngleAxis(-(float)yaw * Mathf.Rad2Deg, Vector3.up); Vector3 V(double x, double y, double z) => LandView.ToWorld(x, y, z); Vector3 P(double[] v) => LandView.ToWorld(v[0], v[1], v[2]); Matrix4x4 At(Vector3 p, Quaternion q) => Matrix4x4.TRS(p, q, Vector3.one); int Part(int hue, int part) => (hue + 1) * PARTS + part; float top2 = (float)(Rooms.BENCHY + 2 * Rooms.SEATHICK);
            // a painted part lies over the bare one and grows along it
            void Both(int part, Matrix4x4 at, float done, int along) { if (done < 1) Lay(Part(-1, part), at); if (done > .02f && (along >= 0 || done > .5f)) { var k = Vector3.one * (done < 1 ? 1.04f : 1); if (along == 0) k.x *= done; else if (along == 1) k.y *= done; Lay(Part(c.Stain, part), at * Matrix4x4.Scale(k)); } }
            // the back: its root, how far it is raised, how much of it there is, how many of its parts are painted
            void Back(Matrix4x4 seat, float up, float size, float coat)
            {
                var root = seat * Matrix4x4.TRS(V(0, Rooms.SEATHICK + .004 * (1 - up), Rooms.BACKZ - .006 * (1 - up)), Quaternion.AngleAxis(-(1 - up) * 90, Vector3.right), Vector3.one * size); Both(3, root, Mathf.Clamp01(coat - 6), 1); for (int k = 0; k < 3; k++) Both(4, root * Matrix4x4.Translate(P(Herds.Slatspot(k))), Mathf.Clamp01(coat - 7 - k), 0); if (coat > 10.05f) Lay(SINGLE, root * Matrix4x4.TRS(P(Herds.Flowerspot()), Quaternion.identity, Vector3.one * Mathf.Clamp01(coat - 10)));
            }
            // the bench: the board, the seat with its back, the tools
            if (c.Seat != null)
            {
                var s = c.Seat; float there = Mathf.Clamp01((float)c.Board); var seat = Matrix4x4.TRS(V(s.U, s.Y, s.W), Turned(s.Rot), Vector3.one * (.02f + .98f * there)); Lay(Part(-1, 2), seat); if (c.Backs > .02) Back(seat, 0, (float)c.Backs, 0); if (c.Rest > .03 && s.At == HouseLife.Rests.Loom) Lay(SINGLE + 1, Matrix4x4.TRS(P(Rooms.Benchspot(.0050, Rooms.BENCHY + Rooms.SEATHICK, .0080)), Turned(-Mathf.PI / 2), new Vector3((float)c.Rest * there, (float)c.Rest * .5f + .5f, 1)));
            }
            bool bench = false, joins = false, turns = false; var home = View.AtHome; foreach (var who in home.List) if (who.Settled && !who.Child) { bench |= who.Place == "bench"; joins |= who.Place == "stand"; turns |= who.Place == "lathe"; }
            {
                bool planes = bench && c.Now == HouseLife.Joinsteps.Plane; float lift = !planes || c.Cuts ? 0 : .010f * Mathf.Sin(Mathf.PI * (float)((c.T % HouseLife.STROKE - .75) / (HouseLife.STROKE - .75))); var plane = planes ? P(Rooms.Benchspot(c.PlaneX, top2 + lift, .012)) : P(Rooms.Benchspot(-.1750, Rooms.BENCHY, -.010)); Lay(SINGLE + 2, Matrix4x4.TRS(plane, Turned(planes ? -Mathf.PI / 2 : -1.2f), Vector3.one * .66f));
                bool saws = bench && c.Now == HouseLife.Joinsteps.Saw; if (saws) Lay(SINGLE + 3, At(P(HouseLife.Sawspot(c)), Turned(Mathf.PI / 2) * Quaternion.AngleAxis(19, Vector3.right))); else Lay(SINGLE + 3, At(P(Rooms.Benchspot(-.110, .0640, .0500)), Quaternion.AngleAxis(90, Vector3.up)));
                if (bench && c.Now == HouseLife.Joinsteps.Cut)
                {
                    float up = Mathf.Abs(Mathf.Sin(Mathf.PI * (float)c.T / .42f)); var foot = P(HouseLife.Chiselspot(c)); Lay(SINGLE + 5, Matrix4x4.TRS(foot, Quaternion.LookRotation(new Vector3(.10f, 1, -.05f)) * Quaternion.Euler(0, 180, 0), Vector3.one * .8f)); Lay(SINGLE + 4, At(P(HouseLife.Cutmallet(c)), Quaternion.AngleAxis(-32 * up, Vector3.forward) * Quaternion.AngleAxis(-90, Vector3.up) * Quaternion.AngleAxis(90, Vector3.right)));
                }
                // each stroke throws a shaving to the floor, where the last of them lie
                float t = (float)(c.T % HouseLife.STROKE); for (int k = 0; k < 7; k++) { int n = c.Strokes - k; if (n <= 0) break; float age = planes ? t + k * (float)HouseLife.STROKE - .35f : 9 + k; if (age < 0) continue; float fly = Mathf.Clamp01(age / .75f), small = k == 6 ? 1 - Mathf.Clamp01(planes ? t / 1.2f : 0) : Mathf.Clamp01(age / .25f); if (small < .03f) continue; var from = P(Rooms.Benchspot(0, top2 + .045, .030)); var to = P(Rooms.Benchspot(-.11 + .22 * Unrest(n, 1), .010, .100 + .055 * Unrest(n, 2))); var p = Vector3.Lerp(from, to, fly); p.y = Mathf.Lerp(from.y, to.y, fly * fly) + .05f * Mathf.Sin(Mathf.PI * fly) * (1 - fly); Lay(SINGLE + 6, Matrix4x4.TRS(p, Quaternion.Euler(80 * Unrest(n, 3) + 300 * fly, 360 * Unrest(n, 4), 90 * Unrest(n, 5)), Vector3.one * .42f * small)); }
            }
            // the lathe: the wheel, the board that is trodden, the leg between its points, chips, the gouge; a done leg drops into the tub
            float w = (float)Rooms.LATHEAT[1], tread = Mathf.Sin((float)c.Tread); Lay(SINGLE + 7, At(P(Rooms.Lathespot(-.102, .0760, 0)), Quaternion.AngleAxis((float)c.Tread * Mathf.Rad2Deg, Vector3.forward))); Lay(SINGLE + 8, At(V(Rooms.LATHEAT[0] - .040, .0200 + .006f * tread, w - .010), Quaternion.AngleAxis(-6 - 5 * tread, Vector3.forward)));
            var lying = Quaternion.AngleAxis(-90, Vector3.right); if (c.Stock > .02) { int stage = Mathf.Clamp(Mathf.FloorToInt((float)c.Leg * Rooms.LEGSTAGES + .001f), 0, Rooms.LEGSTAGES); Lay(STAGED1 + stage, Matrix4x4.TRS(P(Rooms.Lathespot(-.0640, Rooms.LATHEY, 0)), Quaternion.AngleAxis((float)c.Spun * Mathf.Rad2Deg, Vector3.forward) * lying, Vector3.one * Mathf.Clamp01((float)c.Stock))); }
            if (c.Flies >= 0) { float n = (float)c.Flown; n = n * n * (3 - 2 * n); var p = Vector3.Lerp(P(Rooms.Lathespot(-.0640, Rooms.LATHEY, .010)), P(Rooms.Tubslot(c.Flies)), n); p.y += .075f * Mathf.Sin(Mathf.PI * n); Lay(Part(-1, 0), At(p, Quaternion.Slerp(lying, Quaternion.identity, n))); } for (int k = 0; k < c.Tub.Length; k++) if (c.Tub[k]) Lay(Part(-1, 0), Matrix4x4.TRS(P(Rooms.Tubslot(k)), Quaternion.Euler(6 * Mathf.Sin(k * 2.1f), 0, 6 * Mathf.Cos(k * 1.7f)), Vector3.one));
            if (turns && c.Spins) { var tip = P(HouseLife.Gougespot(c)); Lay(SINGLE + 5, At(tip, Quaternion.LookRotation(new Vector3(1, -.17f, .06f)))); if (!c.Sands) for (int k = 0; k < 4; k++) { float a = Mathf.Repeat((float)c.Tread * .55f + k * .25f, 1); int n = Mathf.FloorToInt((float)c.Tread * .55f + k * .25f) * 4 + k; Lay(SINGLE + 6, Matrix4x4.TRS(tip + new Vector3(-.10f * a * (.5f + Unrest(n, 6)), .05f * a - .26f * a * a, .08f * a * (Unrest(n, 7) - .5f)), Quaternion.Euler(400 * a, 300 * Unrest(n, 8), 0), Vector3.one * .16f * (1 - .5f * a))); } } else Lay(SINGLE + 5, At(V(Rooms.LATHEAT[0] - .020, .1440, w + .030), Quaternion.Euler(0, 12, 0)));
            // the stand and the chair on it
            var stand = At(V(Rooms.STANDAT[0], Rooms.STANDY, Rooms.STANDAT[1]), Turned(c.Round)); Lay(SINGLE + 9, stand);
            if (c.Built >= 0)
            {
                float coat = (float)c.Coat; if (c.Painted) Lay(WHOLE1 + c.Stain, stand);
                else
                {
                    var away = stand.inverse; for (int k = 0; k < 4; k++) { int a = k % 2 == 0 ? -1 : 1, b = k < 2 ? -1 : 1; float n = (float)HouseLife.Legsway(c.Built, k); if (n <= 0 || c.From[k] < 0) continue; var to = V(a * Rooms.LEGU, 0, b * Rooms.LEGW); if (n < 1) { var from = away.MultiplyPoint3x4(P(Rooms.Tubslot(c.From[k]))); to = Vector3.Lerp(from, to, n); to.y += .060f * Mathf.Sin(Mathf.PI * n); } Both(0, stand * Matrix4x4.Translate(to), Mathf.Clamp01(coat - k), 1); }
                    float r = (float)HouseLife.Legsway(c.Built, 4); if (r > .02f) Both(1, stand * Matrix4x4.TRS(V(0, .05 * (1 - r), 0), Quaternion.identity, new Vector3(r, 1, r)), Mathf.Clamp01(coat - 4), -1); var seat = c.Top != null ? At(V(c.Top.U, c.Top.Y, c.Top.W), Turned(c.Top.Rot)) : stand * Matrix4x4.Translate(V(0, Rooms.SEATY, 0)); Both(2, seat, Mathf.Clamp01(coat - 5), 0); Back(seat, (float)HouseLife.Backup(c.Built), 1, coat);
                }
                if (joins && c.Now == HouseLife.Joinsteps.Join && HouseLife.Hammers(c.Built)) { var grip = P(HouseLife.Malletspot(c.Built)); Lay(SINGLE + 4, At(grip, Quaternion.AngleAxis(-90 + 48 * (float)HouseLife.Blow(c.Built), Vector3.right))); }
            }
            // the finished chairs, the pot with its brush
            foreach (var h in c.Chairs) Lay(WHOLE1 + h.Dye, At(V(h.U, h.Y, h.W), Turned(h.Rot)));
            var pot = At(V(c.Pot.U, c.Pot.Y, c.Pot.W), Turned(c.Pot.Rot)); Lay(POTTED + c.Pot.Dye, pot); if (c.Paints) { Vector3 hand = P(c.Brush), way = P(c.Tip) - hand; if (way.sqrMagnitude > 1e-6f) Lay(BRUSHED + c.Stain, At(hand, Quaternion.LookRotation(-way))); } else Lay(BRUSHED + c.Pot.Dye, pot * Matrix4x4.TRS(new Vector3(.006f, .047f, 0), Quaternion.LookRotation(new Vector3(.16f, 1, .1f)), Vector3.one));
            // shavings from the child's hand over the cat
            if (c.Strews && c.Strewn % 5 > 1.6) { var over = V(Rooms.SHAVINGCAT[0] - .025, .165, Rooms.SHAVINGCAT[2] - .006); float t = (float)(c.Strewn % 5 - 1.6); for (int k = 0; k < 5; k++) { float a = (t - k * .5f) / .9f; if (a <= 0 || a >= 1) continue; int n = (int)(c.Strewn / 5) * 5 + k; Lay(SINGLE + 6, Matrix4x4.TRS(over + new Vector3(.05f * (Unrest(n, 9) - .5f), -.095f * a * a, .05f * (Unrest(n, 10) - .5f)), Quaternion.Euler(300 * a, 360 * Unrest(n, 11), 40), Vector3.one * .24f * (a > .85f ? (1 - a) / .15f : 1))); } }
        }
    }
}
