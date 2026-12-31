// The calm evening (step U30), the prototype's eveAt, the light part of updateWeather, refreshWindows and updateBeam:
// every five minutes of play (DAY_LEN 300 s, the game's time from the start) the light turns warm for about a minute.
// The phase p = (t mod 300) / 300; eve rises over p .6..7 and falls over p .9..1 (smoothstep). The sky goes 90 % of
// the way to 0xf2c6a0, the sun from 0xfff2d7 to 0xff9e58 and 20 % dimmer, the sky light from white to 0xffe0c2 and
// 10 % dimmer; colours blend in linear light, as three.js does with colour management on. While eve > .02 the
// windows of the hall, the houses and the restored mill, lighthouse and terem shine (0xffd88a, opacity min(1, 1.4 eve))
// and a warm pool of light lies before each door (additive, .34 eve, flickering); while eve > .05 the restored
// lighthouse turns its beam (opacity .3 eve, a turn every 9 s). Step U44: each lantern (obj 11) glows, a ball
// (0xffe2a0, additive, .6 eve, flickering) .88 above its cell with a warm pool on the ground, and the first evening of a
// session says whether lanterns are lit or asks for them. Weather and seasons come with their own steps; so does the
// lamplighter who lights them one by one. Positions are in prototype cells; Unity's z is mirrored.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    [Serializable] public sealed class EveningWin { public string k; public double[] v; }
    [Serializable] public sealed class EveningDoor { public string k; public double x, z; }
    [Serializable] public sealed class EveningSet { public int version; public EveningWin[] wins; public EveningDoor[] doors; public EveningWin[] chims; }   // evening.json (chims: CHIMNEY, step U71)

    public sealed class Evening
    {
        public const double DAY_LEN = 300;
        public const int SKY = 0xbfe7f8, SKY_EVE = 0xf2c6a0, SUN_DAY = 0xfff2d7, SUN_EVE = 0xff9e58, HEMI_DAY = 0xffffff, HEMI_EVE = 0xffe0c2;
        public const int WIN = 0xffd88a, BEAM = 0xfff0b0, GROUND = 0x8ca77c;
        public const double SUN_K = 2.27, HEMI_K = 1.63;   // bioSun, bioHemi of the meadow
        public const int WIN_MAX = 160, DOOR_MAX = 60;
        public const int LAMP = 0xffe2a0, LAMP_MAX = 240, T_LANTERN = 11;   // glowMat, glowMesh's 240 (step U44)
        public const string EVE_LIT = "Вечереет: фонари зажглись", EVE_DARK = "Вечереет. Поставьте фонари, и вечером они будут светить";

        public static double Sstep(double a, double b, double x) { double t = TerraMath.Clamp((x - a) / (b - a), 0, 1); return t * t * (3 - 2 * t); }

        // eveAt(t)
        public static double At(double t)
        {
            double p = (t % DAY_LEN) / DAY_LEN;
            return Sstep(.6, .7, p) * (1 - Sstep(.9, 1, p));
        }

        public static bool LightsOn(double eve) => eve > .02;
        public static bool BeamOn(double eve) => eve > .05;
        public static double WinOpacity(double eve) => Math.Min(1, eve * 1.4);
        public static double Flicker(double t) => .9 + Math.Sin(t * 5.3) * .04 + Math.Sin(t * 8.1) * .03;
        public static double PoolOpacity(double eve, double t) => eve * .34 * Flicker(t);
        public static double LampOpacity(double eve, double t) => eve * .6 * Flicker(t);   // glowMat.opacity
        public static bool EveSay(double eve) => eve > .3;   // the evening's toast, once a session

        // placeGlow for each lantern refreshObjects places (in cell order, up to 240, not the one being moved):
        // x, the glow's y (.88 above the cell), z, the pool's y (.09 above it), the cell (step U604)
        public static List<double[]> Lamps(LandShape land, int lifted)
        {
            var r = new List<double[]>();
            for (int c = 0; c < land.N && r.Count < LAMP_MAX; c++)
            {
                bool gift = Souvenirs.Shines(land.Obj[c], out double beside, out double up), hut = land.Obj[c] == Boughs.HUT && land.ArtRevision >= 455; if (land.Obj[c] != T_LANTERN && !gift && !hut || c == lifted) continue;
                double x = c % land.W + .5, z = c / land.W + .5, wx = x + TerraMath.Wdx(x, z), wz = z + TerraMath.Wdz(x, z);
                if (gift) { double turn = land.DecorTurn(c) * Math.PI / 2; wx += Math.Cos(turn) * beside; wz -= Math.Sin(turn) * beside; }      // step U896
                if (hut) { double turn = land.DecorTurn(c) * Math.PI / 2; wx += Math.Sin(turn) * Boughs.HUT_Z; wz += Math.Cos(turn) * Boughs.HUT_Z; up = Boughs.HUT_Y; }      // step U1010
                r.Add(new[] { wx, land.CurY[c] + (gift || hut ? up : .88), wz, land.CurY[c] + .09, c });
            }
            return r;
        }

        // the toast when the first evening comes: lanternMesh.count ? lit : ask for lanterns
        public static string EveText(LandShape land, int lifted) => Lamps(land, lifted).Count > 0 ? EVE_LIT : EVE_DARK;
        public static double BeamOpacity(double eve) => .3 * eve;
        public static double BeamYaw(double t) => t * .7;   // rotation.y
        public static double SunK(double eve) => SUN_K * (1 - .2 * eve);
        public static double HemiK(double eve) => HEMI_K * (1 - .1 * eve);

        // three.js SRGBToLinear and LinearToSRGB
        public static double ToLinear(double c) => c < .04045 ? c * .0773993808 : Math.Pow(c * .9478672986 + .0521327014, 2.4);
        public static double ToSrgb(double c) => c < .0031308 ? c * 12.92 : 1.055 * Math.Pow(c, .41666) - .055;
        public static double[] Lin(int hex) => new[] { ToLinear((hex >> 16 & 255) / 255.0), ToLinear((hex >> 8 & 255) / 255.0), ToLinear((hex & 255) / 255.0) };

        // color.copy(a).lerp(b, k) with colour management: linear values
        public static double[] Mix(int a, int b, double k)
        {
            double[] x = Lin(a), y = Lin(b);
            for (int q = 0; q < 3; q++) x[q] += (y[q] - x[q]) * k;
            return x;
        }

        public static double[] Sky(double eve) => Mix(SKY, SKY_EVE, eve * .9);
        public static double[] Sun(double eve) => Mix(SUN_DAY, SUN_EVE, eve);
        public static double[] Hemi(double eve) => Mix(HEMI_DAY, HEMI_EVE, eve);

        // getHexString() of a linear colour
        public static int Hex(double[] lin)
        {
            int h = 0;
            for (int q = 0; q < 3; q++) h = h << 8 | (int)Math.Floor(TerraMath.Clamp(ToSrgb(lin[q]), 0, 1) * 255 + .5);   // Math.round
            return h;
        }

        // ---------- the windows and the door light (refreshWindows) ----------

        readonly Dictionary<string, double[]> win = new Dictionary<string, double[]>();
        readonly Dictionary<string, double[]> door = new Dictionary<string, double[]>();
        public readonly List<double[]> Windows = new List<double[]>();   // x, y, z
        public readonly List<double> WinTurn = new List<double>();       // each window's rotation.y: a stilt house's turn (step U101)
        public readonly List<double[]> Doors = new List<double[]>();     // x, y, z; the pool is scaled .62 × .5

        public Evening(EveningSet set)
        {
            if (set?.wins != null) foreach (var w in set.wins) if (w?.v != null) win[w.k] = w.v;
            if (set?.doors != null) foreach (var d in set.doors) if (d != null) door[d.k] = new[] { d.x, d.z };
        }

        public bool HasWindows(string key) => win.ContainsKey(key);
        public Func<Building, List<double[]>> More;   // the panes that Core/Joinery has added to it: x, y, z in the building, which way they look, how wide and how high they are (step U775); null: none, and the page's own are lit
        public Func<Building, bool> Bared;   // its roof is off: no light lies behind its panes (step U1190); null: every house is whole
        public Func<Building, bool> Own;   // drawn with windows of its own that light up themselves (step U679), so none are laid over it; null: no building

        // the three colours that the panes of the island's own buildings have, and nothing else of them (village455.bytes): the windows, a front window, the hall's tower
        static readonly int[] GLASS = { 0x214e68, 0x296777, 0x176f87 };
        public static bool Glass(double r, double g, double b)
        {
            foreach (int h in GLASS) if (Math.Abs(r * 255 - (h >> 16 & 255)) < 1.5 && Math.Abs(g * 255 - (h >> 8 & 255)) < 1.5 && Math.Abs(b * 255 - (h & 255)) < 1.5) return true;
            return false;
        }

        // hkey(b) for houses, the kind otherwise
        public static string Key(Building b) => b.T == "house" ? "h_" + (b.Style ?? "cottage") + Math.Min(3, b.Lvl > 0 ? b.Lvl : 1) : b.T;

        // bldWorld(i, j, h): the building mesh's origin
        public static double[] Origin(LandShape land, int i, int j)
        {
            double x = i + 1, z = j + 1;
            return new[] { x + TerraMath.Wdx(x, z), LandShape.LevelY(land.Heights[land.Idx(i, j)]), z + TerraMath.Wdz(x, z) };
        }

        // bldMeshes[k].m: where a building's mesh stands and its turn; a stilt house stands on the water at least and turns
        // to the shore (step U101), the shipyard and the boat station to the side with the most water (step U920: their lit windows hung in the air beside them), the other houses stand unturned
        public static double[] Origin(LandShape land, Building b, out double ry, Construction sites = null)
        {
            var m = Origin(land, b.I, b.J);
            ry = 0;
            if (Construction.Stilt(b)) { m[1] = Math.Max(m[1], LandShape.WATER); ry = double.IsNaN(b.Rot) ? 0 : b.Rot; }
            else if (sites != null && (b.T == "shipyard" || b.T == "boats")) ry = double.IsNaN(b.Rot) ? sites.YardRot(b.I, b.J) : b.Rot;
            return m;
        }

        // refreshWindows(): the lit windows and the door pools of the finished buildings that are not under the clouds
        public void Refresh(Construction sites, LandShape land, Lands lands)
        {
            Windows.Clear(); WinTurn.Clear(); Doors.Clear();
            foreach (var b in sites.List)
            {
                if (!b.Done || b.Ruin || lands.Hidden(land.Idx(b.I, b.J)) || Bared != null && Bared(b)) continue;
                string key = Key(b); var more = More?.Invoke(b);
                if (more != null && more.Count > 0 && Windows.Count + more.Count <= WIN_MAX)
                {
                    var at = Origin(land, b, out double turn, sites); double tc = Math.Cos(turn), ts = Math.Sin(turn);
                    foreach (var q in more) { Windows.Add(new[] { at[0] + q[0] * tc + q[2] * ts, at[1] + q[1], at[2] - q[0] * ts + q[2] * tc, q[4], q[5] }); WinTurn.Add(turn + q[3]); }
                }
                if (!win.TryGetValue(key, out var w) || w.Length < 3) continue;
                var m = Origin(land, b, out double ry, sites);
                double rc = Math.Cos(ry), rs = Math.Sin(ry);
                for (int q = 0; q + 2 < w.Length && !(Own != null && Own(b)) && more == null; q += 3)
                {
                    if (Windows.Count >= WIN_MAX) break;
                    Windows.Add(new[] { m[0] + w[q] * rc + w[q + 2] * rs, m[1] + w[q + 1], m[2] - w[q] * rs + w[q + 2] * rc });
                    WinTurn.Add(ry);
                }
                if (Doors.Count < DOOR_MAX && b.Style != "stilt")
                {
                    door.TryGetValue(key, out var dp);
                    Doors.Add(new[] { m[0] + (dp != null ? dp[0] : w[0] * .4), m[1] + .07, m[2] + (dp != null ? dp[1] : 1.05) });
                }
            }
        }

        // updateBeam(t): the restored lighthouse's lamp, 1.92 above its origin, or null
        public static double[] Beam(Construction sites, LandShape land, double eve) => Restored(sites, land, eve, "light", 1.92, 0);
        // updateObsLens(t) (step U668): the lens of the restored observatory's telescope glows, breathing slowly
        public static double[] Lens(Construction sites, LandShape land, double eve) => Restored(sites, land, eve, "obs", 1.84, .6);
        public static double LensOpacity(double eve, double t) => eve * (.75 + .25 * Math.Sin(t * 1.7));

        static double[] Restored(Construction sites, LandShape land, double eve, string kind, double up, double front)
        {
            if (!BeamOn(eve)) return null;
            var b = sites.List.Find(x => x.T == kind && x.Done && !x.Ruin);
            if (b == null) return null;
            var m = Origin(land, b.I, b.J);
            m[1] += up; m[2] += front;
            return m;
        }
    }
}
