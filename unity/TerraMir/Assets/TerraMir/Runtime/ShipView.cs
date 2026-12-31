// Draws the shipyard's ship (step U87) with Core/Voyage, from shipmesh.bytes (the prototype's voyMesh): while a voyage is
// under way it floats on the water at the ship's place, 1.35 times its size, turned the way it sails, bobbing and
// rocking a little. Step U91: the trade ship (shipMesh, 1.25 times its size) with Core/TradeShip, bobbing and rocking on
// its own clocks, and while it waits at the pier the yellow marker (wishMesh, 1.2) turning slowly and bobbing 1.95
// above the water. Step U749: both ships are built of planks and sails (Core/Vessels). The voyage and the trade ship run here each frame.
// Step U882: a merchant, helmsmen and goods aboard (Core/ShipCompany), and beside the merchant the rarity he offers, as it will stand in the village.
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class ShipView : MonoBehaviour
    {
        public LandView View;

        public static Vector3? Stage;      // step U1205: while a new land is shown the ship lies there: x, its turn, z
        Mesh ship, trade, mark, merchant, wave, helm, helmAway, goods, lookout, mate, lamp, shine, panes, tradePanes;
        Material mat, lit; DecorView decor; double look = double.NaN;

        void Start()
        {
            var bytes = Resources.Load<TextAsset>("TerraMir/shipmesh");
            var smooth = Shader.Find("TerraMir/Smooth");
            if (bytes == null || smooth == null) { Debug.LogError("TerraMir: shipmesh.bytes or the Smooth shader is missing"); enabled = false; return; }
            bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma;
            foreach (var b in BuildingMesh.Read(bytes.bytes))
            {
                if (b.Type == "ship") ship = BuildingView.Vessel(b.Type, gamma) ?? BuildingView.ToMesh(b, gamma);
                else if (b.Type == "trade") trade = BuildingView.Vessel(b.Type, gamma) ?? BuildingView.ToMesh(b, gamma);
                else if (b.Type == "mark") mark = BuildingView.ToMesh(b, gamma);
            }
            if (ship == null) { Debug.LogError("TerraMir: shipmesh.bytes lacks the ship"); enabled = false; return; }
            mat = new Material(smooth);
            if (View.Land.ArtRevision >= 455) { merchant = BuildingView.Later("shp_merchant", gamma); wave = BuildingView.Later("shp_wave", gamma); helm = BuildingView.Later("shp_helm", gamma); helmAway = BuildingView.Later("shp_helm2", gamma); lookout = BuildingView.Later("shp_lookout", gamma); mate = BuildingView.Later("shp_mate", gamma); goods = BuildingView.Later("shp_goods", gamma); }
            if (View.ShipLamps != null) { lamp = BuildingView.Later("own_ship_lamp", gamma); shine = BuildingView.Later("own_ship_shine", gamma); panes = BuildingView.Later("own_ship_panes", gamma); tradePanes = BuildingView.Later("own_trade_panes", gamma); lit = new Material(Shader.Find("TerraMir/Unlit")); lit.SetVector("_Color", new Color(1, .84f, .50f).linear); }      // step U1207
        }

        void LateUpdate()
        {
            float dt = Mathf.Min(Time.deltaTime, .1f);
            double t = Time.time;
            var v = View.Voyage;
            if (v != null)
            {
                v.Update(dt);
                if (v.St != "none" || Stage != null)
                {
                    // rotation.set(roll, rot, pitch) in three.js's XYZ order, mirrored in z
                    var q = Quaternion.AngleAxis(-(float)(Voyage.Roll(t) * Mathf.Rad2Deg), Vector3.right)
                          * Quaternion.AngleAxis(-(float)((Stage != null ? Stage.Value.y : v.Rot) * Mathf.Rad2Deg), Vector3.up)
                          * Quaternion.AngleAxis((float)(Voyage.Pitch(t) * Mathf.Rad2Deg), Vector3.forward);
                    var m = Matrix4x4.TRS(LandView.ToWorld(Stage != null ? Stage.Value.x : v.X, Voyage.Bob(t), Stage != null ? Stage.Value.z : v.Z), q, Vector3.one * (float)Voyage.SCALE);
                    Draws.One(ship, m, mat, 0, null, 0, null, ShadowCastingMode.On, true);
                    Lamps("ship", m, panes, View.ShipLamps?.OfVoyage); if (helmAway != null) { Aboard(helmAway, m, Vessels.Roof("ship"), 0, 1); foreach (var who in new[] { lookout, mate }) if (who != null && v.St != "back") Aboard(who, m, new[] { 0, Vessels.Deck("ship"), 0 }, 0, 1); }
                }
            }

            // updateShip: the trade ship at its warped place, and the marker over it while it waits at the pier
            var s = View.Ship;
            if (s == null) return;
            s.Update(dt);
            if (trade == null || !s.Seen()) return;
            double px = s.X + TerraMath.Wdx(s.X, s.Z), pz = s.Z + TerraMath.Wdz(s.X, s.Z);
            var qs = Quaternion.AngleAxis(-(float)(TradeShip.Roll(t) * Mathf.Rad2Deg), Vector3.right)
                   * Quaternion.AngleAxis(-(float)(s.Rot * Mathf.Rad2Deg), Vector3.up)
                   * Quaternion.AngleAxis((float)(TradeShip.Pitch(t) * Mathf.Rad2Deg), Vector3.forward);
            var hull = Matrix4x4.TRS(LandView.ToWorld(px, TradeShip.Bob(t), pz), qs, Vector3.one * (float)TradeShip.SCALE); Draws.One(trade, hull, mat, 0, null, 0, null, ShadowCastingMode.On, true); if (merchant != null) Company(s, hull, dt, t); Lamps("trade", hull, tradePanes, View.ShipLamps?.OfTrade);
            if (s.St == "dock" && mark != null && !View.Photo && !View.Quiet && !View.Signs)
            {
                var qm = Quaternion.AngleAxis(-(float)(t * .8 * Mathf.Rad2Deg), Vector3.up);
                Draws.One(mark, Matrix4x4.TRS(LandView.ToWorld(px, LandShape.WATER + 1.95 + System.Math.Sin(t * 2.2) * .08, pz), qm, Vector3.one * 1.2f), mat, 0, null, 0, null, ShadowCastingMode.Off, false);
            }
        }

        // step U1207: the lantern at the stern; in the evening it shines, and so do the panes of the cabin
        void Lamps(string type, Matrix4x4 hull, Mesh glass, ShipLamps.Hung light)
        {
            if (lamp == null || light == null) return; var at = Vessels.Stern(type); Aboard(lamp, hull, at, 0, 1); if (!light.Lit) return;
            Draws.One(glass, hull, lit, 0, null, 0, null, ShadowCastingMode.Off, false); Draws.One(shine, hull * Matrix4x4.Translate(LandView.ToWorld(at[0], at[1], at[2])), lit, 0, null, 0, null, ShadowCastingMode.Off, false);
        }
        // step U882: a model on a ship, at a place of its deck, turned about its foot
        void Aboard(Mesh what, Matrix4x4 hull, double[] at, double turn, float size, Material with = null) => Draws.One(what, hull * Matrix4x4.TRS(LandView.ToWorld(at[0], at[1], at[2]), Quaternion.AngleAxis(-(float)(turn * Mathf.Rad2Deg), Vector3.up), Vector3.one * size), with ?? mat, 0, null, 0, null, ShadowCastingMode.On, true);
        const float CUSTOMER = 26;
        // who and what is on the trade ship: at the pier the merchant looks to whoever is near and greets, under way he looks ahead
        void Company(TradeShip s, Matrix4x4 hull, float dt, double t)
        {
            double deck = Vessels.Deck("trade"); Aboard(goods, hull, new[] { 0, deck, 0 }, 0, 1); Aboard(helm, hull, Vessels.Roof("trade"), 0, 1); bool dock = s.St == "dock"; double to = dock && s.PierSpot(out double qx, out double qz) ? System.Math.Atan2(qx - s.X, qz - s.Z) - s.Rot : 0;
            // whoever looks at the ship from near by is a customer
            var cam = Camera.main; if (dock && cam != null) { var from = cam.transform.position - hull.MultiplyPoint3x4(Vector3.zero); if (from.sqrMagnitude < CUSTOMER * CUSTOMER) to = System.Math.Atan2(from.x, -from.z) - s.Rot; }
            if (double.IsNaN(look)) look = to; double off = System.Math.IEEERemainder(to - look, 2 * System.Math.PI); look += off * System.Math.Min(1, dt * 1.6); double[] at = { TradeShip.STANDS[0], deck + System.Math.Max(0, System.Math.Sin(t * 2.1)) * .004, TradeShip.STANDS[1] }; const float SIZE = 1 / (float)TradeShip.SCALE; Aboard(merchant, hull, at, look, SIZE);
            // his arm: up and to and fro while he greets, else on his belt
            double hail = dock ? TradeShip.Hail(t) : 0; var body = hull * Matrix4x4.TRS(LandView.ToWorld(at[0], at[1], at[2]), Quaternion.AngleAxis(-(float)(look * Mathf.Rad2Deg), Vector3.up), Vector3.one * SIZE); double side = .16 + 2.45 * hail + .30 * hail * System.Math.Sin(t * 9);
            Draws.One(wave, body * Matrix4x4.TRS(LandView.ToWorld(FigureShape.ARM_X, FigureShape.ARM_Y, 0), Quaternion.AngleAxis((float)(side * Mathf.Rad2Deg), Vector3.forward), Vector3.one), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            // the rarity itself, until it is paid for
            if (s.Off == null || !View.Decor.Kinds.TryGetValue(s.Off.K, out var kind)) return; if (decor == null) decor = View.GetComponent<DecorView>(); if (decor == null || !decor.Show(kind.t, out var mesh, out var with)) return;
            var b = mesh.bounds; Aboard(mesh, hull, new[] { TradeShip.SHOWS[0], deck - b.min.y * Fit(b), TradeShip.SHOWS[1] }, System.Math.PI / 2, Fit(b), with);
        }
        static float Fit(Bounds b) => Mathf.Min((float)TradeShip.TALL / Mathf.Max(b.size.y, .01f), (float)TradeShip.BROAD / Mathf.Max(Mathf.Max(b.size.x, b.size.z), .01f));
    }
}
