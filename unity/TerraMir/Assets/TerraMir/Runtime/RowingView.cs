// Draws the boat station's rowing boats (step U99) with Core/Rowing, from meshes.bytes: each boat's painted hull
// (GEO.rwHull73[k]), its rower (GEO.rwRower73[k]) leaning with the stroke and the two oars (GEO.rwOar73) sweeping and
// dipping, or shipped inside the boat on the thwarts. The boats bob on the water; near the station they move with it
// (the building stands where the land under its centre is drawn), further out with the water. The boats' life runs here
// each frame.
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class RowingView : MonoBehaviour
    {
        public LandView View;

        readonly Mesh[] hull = new Mesh[Rowing.N], rower = new Mesh[Rowing.N];
        Mesh oar; Figures people;
        Material mat;

        void Start()
        {
            var models = Models.All();
            var smooth = Shader.Find("TerraMir/Smooth");
            if (models == null || smooth == null) { Debug.LogError("TerraMir: meshes.bytes or the Smooth shader is missing"); enabled = false; return; }
            bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma; Mesh Boat(MeshData d) => (BuildingView.Soft ? BuildingView.Bloom(d.name, gamma) : null) ?? SiteView.Flat(d, gamma);   // step U782 (Core/Skiffs)
            foreach (var d in models.meshes)
            {
                if (d.name == "rw_oar") { oar = Boat(d); continue; }
                for (int k = 0; k < Rowing.N; k++)
                {
                    if (d.name == "rw_hull" + k) hull[k] = Boat(d);
                    else if (d.name == "rw_rower" + k) rower[k] = SiteView.Flat(d, gamma);
                }
            }
            for (int k = 0; k < Rowing.N; k++)
                if (hull[k] == null || rower[k] == null || oar == null) { Debug.LogError("TerraMir: meshes.bytes has no rowing boats"); enabled = false; return; }
            mat = new Material(smooth);   // matNoSnow
            if (View.Land.ArtRevision >= 455 && BuildingView.Soft) people = new Figures(Rowing.N, false, Strangers.Rower);      // step U991
        }

        // three.js rotation.set(x, y, z) (order XYZ), with z mirrored
        static Quaternion Xyz(double x, double y, double z) =>
            Quaternion.AngleAxis(-(float)(x * Mathf.Rad2Deg), Vector3.right) * Quaternion.AngleAxis(-(float)(y * Mathf.Rad2Deg), Vector3.up) * Quaternion.AngleAxis((float)(z * Mathf.Rad2Deg), Vector3.forward);

        void Draw(Mesh m, Matrix4x4 at) => Draws.One(m, at, mat, 0, null, 0, null, ShadowCastingMode.On, true);

        void LateUpdate()
        {
            var rw = View.Rowing;
            if (rw == null) return;
            float dt = Mathf.Min(Time.deltaTime, .1f), t = Time.time;
            var S = rw.Update(dt, t);
            double cx = S != null ? S.I + 1 : 0, cz = S != null ? S.J + 1 : 0, wx0 = S != null ? TerraMath.Wdx(cx, cz) : 0, wz0 = S != null ? TerraMath.Wdz(cx, cz) : 0;
            for (int k = 0; k < Rowing.N; k++)
            {
                var b = rw.B[k];
                if (b.G <= .01) continue;
                double wx = TerraMath.Wdx(b.X, b.Z), wz = TerraMath.Wdz(b.X, b.Z);
                if (S != null)
                {
                    double m = System.Math.Min(1, System.Math.Max(0, (3.8 - System.Math.Sqrt((b.X - cx) * (b.X - cx) + (b.Z - cz) * (b.Z - cz))) / 1.5));
                    wx += (wx0 - wx) * m; wz += (wz0 - wz) * m;
                }
                var g = Matrix4x4.TRS(LandView.ToWorld(b.X + wx, LandShape.WATER - .02 + System.Math.Sin(t * 1.9 + b.Ph) * .012, b.Z + wz),
                                      Xyz(System.Math.Sin(t * 1.3 + b.Ph) * .03, b.Rot, System.Math.Sin(t * 1.7 + b.Ph) * .04), Vector3.one * (float)b.G);
                Draw(hull[k], g);
                if (b.Rk <= .01) continue;
                float rk = (float)b.Rk, kS = Mathf.Clamp01((float)((b.Ps - .5) / 1.1));   // shipped oars lie inside the boat on the thwarts
                if (people != null)
                {
                    // the oars turn on the gunwale, the hands go with them
                    var ol = g * Matrix4x4.TRS(new Vector3(-.15f + .06f * kS, (float)Strangers.LOCK + .02f * kS, -(-.12f + .3f * kS)), Xyz(0, System.Math.PI - b.Ps, b.Rz), Vector3.one * rk); var or = g * Matrix4x4.TRS(new Vector3(.15f - .06f * kS, (float)Strangers.LOCK + .02f * kS, -(-.12f + .3f * kS)), Xyz(0, b.Ps, b.Rz), Vector3.one * rk);
                    var at = g * Matrix4x4.TRS(LandView.ToWorld(0, Strangers.THWART, Strangers.AFT), Xyz(b.Lean, 0, 0) * Quaternion.AngleAxis(180, Vector3.up), Vector3.one * (float)Strangers.ROWER * rk); var f = people[k]; f.Update(dt, b.X, b.Z, 0, t * 6 + b.Ph, Figure.Stance.Sit, Figure.Hands.Hold);
                    var into = (at * Matrix4x4.Translate(new Vector3(0, -(float)f.Drop, 0))).inverse; people.Hold(k, Hand(into, ol, or, -1), Hand(into, ol, or, 1), dt); people.Add(k, at, at, Strangers.RowerCloth(k)); Draw(oar, ol); Draw(oar, or); continue;
                }
                Draw(rower[k], g * Matrix4x4.TRS(new Vector3(0, .1775f, .02f), Xyz(b.Lean, 0, 0), Vector3.one * rk));
                Draw(oar, g * Matrix4x4.TRS(new Vector3(-.15f + .06f * kS, .15f + .04f * kS, -(-.12f + .3f * kS)), Xyz(0, System.Math.PI - b.Ps, b.Rz), Vector3.one * rk));
                Draw(oar, g * Matrix4x4.TRS(new Vector3(.15f - .06f * kS, .15f + .04f * kS, -(-.12f + .3f * kS)), Xyz(0, b.Ps, b.Rz), Vector3.one * rk));
            }
            people?.Draw();
        }

        // the grip of the oar that is on this side of the rower (-1: the right hand's), in the rower's own space
        static Grips.At Hand(in Matrix4x4 into, in Matrix4x4 a, in Matrix4x4 b, int side)
        {
            var grip = new Vector3((float)Strangers.GRIP, 0, 0); Vector3 p = into.MultiplyPoint3x4(a.MultiplyPoint3x4(grip)), q = into.MultiplyPoint3x4(b.MultiplyPoint3x4(grip)); var h = (p.x < q.x) == (side < 0) ? p : q; return new Grips.At(h.x, h.y, -h.z);
        }
    }
}
