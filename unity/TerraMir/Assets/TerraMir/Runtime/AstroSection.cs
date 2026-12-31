// Step U1217 (Core/Astroroom, Core/Stargazers): the observatory cut open from its side by the plane of the lighthouse (Runtime/LightSection). It stands in one place of the world, so one side is enough: the one from which the telescope is seen
// from its eyepiece to its lens. The dome is painted from within, and in the evening its stars shine as the panes of the houses do. The planets of the model run as long as it is wound up.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed partial class SiteView
    {
        public static bool Gazes(Building b) => b != null && b.T == Rooms.SKYHOUSE; const float SKYOUT = .70f; const double SKYMID = .47, SKYSEEN = 3.25;
        static List<Sheet> Starsheets(System.Func<string, System.Action<Sculpt>, Sheet> make, Rooms.Plan p)
        {
            var L = new List<Sheet> { make("Star floors", m => Herds.Astrofloors(m, p)), make("Star things", m => Herds.Astrothings(m, p)), make("Star walls", m => Herds.Astrowalls(m, p)), make("Vault of stars", Herds.Astrovault), make("Telescope", Herds.Skytube), make("Globe of the stars", Herds.Starball), make("Bob of the star clock", Herds.Starbob) };
            for (int k = 0; k < Rooms.ORBITS.Length; k++) { int n = k; L.Add(make("Planet " + k, m => Herds.Planetarm(m, n))); } return L;
        }

        bool Starlit(Inside o, float dt)
        {
            float tall = (float)Rooms.TALL; if (o.Open) o.Roof = Mathf.Max(tall, o.Roof - dt * FALLS * Mathf.Clamp((o.Roof - tall) * 4 + .15f, .15f, 1)); else { o.Roof += dt * FALLS * 1.3f; if (o.Roof >= o.Top) return false; }
            float front = Mathf.Lerp((float)Rooms.SKYCUT, SKYOUT, Mathf.Clamp01((o.Roof - tall) / Mathf.Max(.1f, o.Top - tall))); foreach (var m in new[] { o.House, o.Painted }) if (m != null) { m.SetVector(CutAt, new Vector4(o.Mid.x, o.Mid.y, o.Mid.z, 5)); m.SetVector(CutWay, new Vector4(o.U.x, o.U.z, o.W.x, o.W.z)); m.SetVector(CutHalf, new Vector4(front, .69f, 0, 0)); m.SetVector(CutHigh, new Vector4((float)Rooms.SKYSTUB, 0, 0, 0)); }
            void Lay(Mesh m, Matrix4x4 at) => Draws.One(m, o.At * at, o.Things, 0, null, 0, null, ShadowCastingMode.On, true); Quaternion Up(double a) => Quaternion.AngleAxis(-(float)(a * Mathf.Rad2Deg % 360), Vector3.up);
            Lay(o.Floor, Matrix4x4.identity); Lay(o.In, Matrix4x4.identity); Lay(o.Side[0], Matrix4x4.identity); if (o.Props == null) return true; Lay(o.Props[0], Matrix4x4.identity); Lay(o.Props[1], Matrix4x4.identity);
            var life = View.AtHome != null && View.AtHome.P == o.P ? View.AtHome : null; var sky = life?.Sky; double ran = sky != null ? sky.Ran : 3, spun = sky != null ? sky.Spun : 0; Lay(o.Props[2], Matrix4x4.TRS(LandView.ToWorld(Rooms.STARGLOBE[0], .158, Rooms.STARGLOBE[1]), Quaternion.AngleAxis(23, Vector3.forward) * Up(spun), Vector3.one));
            double a = Herds.SKYCLOCK[0] * System.Math.PI / 180, r = Rooms.Skywall(Herds.SKYCLOCK[1]) - .018; Lay(o.Props[3], Matrix4x4.TRS(LandView.ToWorld(r * System.Math.Sin(a), Herds.SKYCLOCK[1] + .006, r * System.Math.Cos(a)), Up(a + System.Math.PI) * Quaternion.AngleAxis(9 * Mathf.Sin(Time.time * Mathf.PI), Vector3.forward), Vector3.one));
            for (int k = 0; k < Rooms.ORBITS.Length; k++) Lay(o.Props[4 + k], Matrix4x4.TRS(LandView.ToWorld(Rooms.PLANETS[0], 0, Rooms.PLANETS[1]), Up(ran * Rooms.ORBITS[k][3] + k * 1.9), Vector3.one)); return true;
        }

        public static readonly string[] SKYNAMES = { "Телескоп", "Модель планет", "Карта неба" };
        public static string Starred(HouseLife home, int k)
        {
            if (k == 0) return home != null && home.Night ? home.Sky == null ? "Ночью в него видны кольца Сатурна" : INTHESKY[home.Sky.Sees % INTHESKY.Length] : "Труба смотрит в прорезь купола, купол поворачивают колесом на стене"; if (k == 2) return "На карту наносят звёзды, которые увидели за ночь";
            return home?.Sky != null && home.Sky.Winds ? "Пружину заводят ручкой, и планеты бегут вокруг Солнца" : home?.Sky != null && home.Sky.Speed < .2 ? "Пружина ослабла, планеты почти остановились" : "Меркурий обходит Солнце быстрее всех, Сатурн медленнее всех";
        }
        static readonly string[] INTHESKY = { "Сейчас в нём Луна: видны моря, горы и кратеры", "Сейчас в нём Сатурн с кольцами", "Сейчас в нём Юпитер и четыре его спутника", "Ищут комету: у неё светлый хвост", "Сейчас в нём Млечный Путь: тысячи звёзд сразу" };
    }
}
