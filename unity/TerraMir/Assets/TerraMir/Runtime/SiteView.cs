// Draws the buildings the player adds (step U11) and their upgraded levels (U16): a building site rises from the ground as the residents work
// (scale y .1 + .9 × progress, with the scaffold around it), and gives a little jump when it is finished (pops).
// Also the see-through green or red outline of the place being chosen (ghostHouse). The meshes are the
// prototype's own (GEO.bay_cottage1_v0..2, GEO.lumber, GEO.gather, GEO.pier, scaffoldGeo), flat shaded like matFlat.
// The pier (U18) turns to the open water beside it, as pierLayout() turns it (rotation.y, mirrored here); a finished
// pier gets its landing, bank wall, gangway and lantern (U19, makeHomeDock), rebuilt when the ground near it changes.
// When the harbour office is open (U21) it stands in the pier's place (showBayOffice: GEO.bay_stone2 at .74).
// The hall and the ruins of a new game are drawn by BuildingView; a ruin being restored or restored (step U26) is drawn
// here, with the prototype's GEO[t] at the ruin's place (restored.bytes), and the restored mill turns its sails.
// The bridges (step U32, bridgeGeo) are one mesh, built again when one is added, and the bridge being drawn is shown
// in the outline's green or red (ghostBridge). So are the stairs (step U33, stairGeo), whose outline is ghostBridge too.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class SiteView : MonoBehaviour
    {
        public LandView View;
        readonly Dictionary<string, Mesh> meshes = new Dictionary<string, Mesh>();
        Material mat, ghostMat;
        static readonly int ColorId = Shader.PropertyToID("_Color");

        // the place being chosen; Kind is null when there is none
        public string GhostKind; public int GhostI, GhostJ; public bool GhostOk;
        // the bridge being drawn (ghostBridge); null when there is none
        public Bridge GhostBridge; public bool GhostBridgeOk;

        Mesh bridgeMesh, ghostBridgeMesh; int bridgeVer = -1; string ghostBridgeKey = "";
        // the stair being drawn: its lower and higher cell (GhostStairLo -1 when there is none)
        public int GhostStairLo = -1, GhostStairHi = -1; public bool GhostStairOk;
        Mesh stairMesh, ghostStairMesh; int stairVer = -1, ghostStairLo = -1, ghostStairHi = -1;

        Mesh dock, blades; string dockKey = ""; float dockCheck; bool gamma;
        Mesh stiltAcc; string stiltKey = ""; float stiltCheck; int ghostStiltAt = -1; double ghostStiltRot;   // step U101

        HeadlandArt art;
        readonly HashSet<Mesh> painted = new HashSet<Mesh>();

        void Start()
        {
            var json = Resources.Load<TextAsset>("TerraMir/meshes");
            var smooth = Shader.Find("TerraMir/Smooth");
            var blob = Shader.Find("TerraMir/Blob");
            if (json == null || smooth == null || blob == null) { Debug.LogError("TerraMir: meshes.json or the Smooth/Blob shaders are missing"); enabled = false; return; }
            gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma;
            foreach (var d in JsonUtility.FromJson<MeshSet>(json.text).meshes)
                if (d.name.StartsWith("bld_") || d.name.StartsWith("wm_") || d.name.StartsWith("sch_") || d.name == "scaffold") meshes[d.name] = Flat(d, gamma);   // the windmill's cap and sails, the school's birch and bell too
            foreach (var n in new[] { "bld_house_v0", "bld_house_v1", "bld_house_v2", "bld_house2_v0", "bld_house2_v1", "bld_house2_v2", "bld_lumber", "bld_gather", "bld_lumber2", "bld_gather2", "bld_pier", "bld_sawmill", "bld_sawmill2", "bld_quarry", "bld_quarry2", "bld_fisher", "bld_fisher2", "bld_farm", "bld_farm2", "bld_store", "bld_store2", "bld_market", "bld_market2", "bld_bakery", "bld_tools", "bld_carpenter", "bld_weaver", "bld_office", "scaffold" })
                if (!meshes.ContainsKey(n)) { Debug.LogError("TerraMir: meshes.json has no mesh " + n); enabled = false; return; }
            // the restored places as GEO.mill, GEO.garden ... and the mill's sails (bladesGeo), in their own coordinates
            var restored = Resources.Load<TextAsset>("TerraMir/restored");
            if (restored == null) Debug.LogError("TerraMir: Resources/TerraMir/restored.bytes is missing");
            else
                foreach (var b in BuildingMesh.Read(restored.bytes))
                {
                    if (b.Type == "blades") blades = BuildingView.LocalMesh(b, gamma);
                    else meshes[MeshName(b.Type, b.I, b.J)] = BuildingView.LocalMesh(b, gamma);
                }
            // the forest, stone and stilt houses at levels 1 and 2, three variants each (step U100): GEO.bay_<style><level>_v<n>
            var houses = Resources.Load<TextAsset>("TerraMir/housemesh");
            if (houses == null) Debug.LogError("TerraMir: Resources/TerraMir/housemesh.bytes is missing");
            else foreach (var b in BuildingMesh.Read(houses.bytes)) meshes[b.Type] = BuildingView.LocalMesh(b, gamma);
            art = View.GetComponent<HeadlandArt>();
            if (art != null)
                foreach (var item in art.Meshes)
                {
                    if (item.Key.StartsWith("palm_") || item.Key.StartsWith("pass_") || item.Key.StartsWith("snow_"))
                    {
                        meshes["bld_" + item.Key] = item.Value;
                        painted.Add(item.Value);
                        continue;
                    }
                    if (!item.Key.StartsWith("bld_")) continue;
                    if (meshes.TryGetValue(item.Key, out var previous)) Destroy(previous);
                    meshes[item.Key] = item.Value;
                    painted.Add(item.Value);
                }
            mat = new Material(smooth); clads = false;
            var clad = Shader.Find("TerraMir/Cladding");
            if (View.Land.ArtRevision >= 455 && art != null && art.Surface != null && clad != null)   // step U692
            {
                mat = new Material(clad) { mainTexture = art.Surface.mainTexture };
                foreach (var m in new HashSet<Mesh>(meshes.Values)) if (!painted.Contains(m)) Clad(m, gamma);
                if (blades != null) Clad(blades, gamma);
                clads = true;
            }
            ghostMat = new Material(blob);   // MeshBasicMaterial, transparent, opacity .62, no depth writes
        }

        // step U692: the boards, tiles, plaster and stone of Core/Cladding over a mesh of single triangles
        static bool clads;                             // bridges, stairs and piers too
        internal static void Clad(Mesh m, bool gamma, double fine = 1, bool roof = true)
        {
            var v = m.vertices; var c = m.colors; var uv = new Vector2[v.Length]; var on = new List<Vector4>(v.Length); var p = new double[9]; var at = new double[6];
            for (int t = 0; t + 2 < v.Length; t += 3)
            {
                for (int k = 0; k < 3; k++) { p[k * 3] = v[t + k].x; p[k * 3 + 1] = v[t + k].y; p[k * 3 + 2] = -v[t + k].z; }
                var paint = gamma ? c[t] : c[t].gamma; int what = Cladding.Face(p, paint.r, paint.g, paint.b, at, fine); if (what == Cladding.TILES && !roof) what = Cladding.NONE; var s = Cladding.STUFF[what];
                for (int k = 0; k < 3; k++) { uv[t + k] = new Vector2((float)at[k * 2], (float)at[k * 2 + 1]); on.Add(new Vector4(s.Col, s.Row, what, 1)); c[t + k].a = (float)s.Strength; }
            }
            m.uv = uv; m.SetUVs(1, on); m.colors = c;
        }

        // a non-indexed three.js mesh -> Unity, z mirrored, one normal per triangle (flatShading)
        internal static Mesh Flat(MeshData d, bool gamma)
        {
            int n = d.n;
            var v = new Vector3[n]; var nr = new Vector3[n]; var col = new Color[n]; var tri = new int[n - n % 3];
            for (int k = 0; k < n; k++)
            {
                v[k] = new Vector3(d.pos[k * 3], d.pos[k * 3 + 1], -d.pos[k * 3 + 2]);
                var c = d.col != null && d.col.Length == n * 3 ? new Color(d.col[k * 3], d.col[k * 3 + 1], d.col[k * 3 + 2], 1) : Color.white;
                col[k] = gamma ? c.gamma : c;
            }
            for (int t = 0; t + 2 < n; t += 3)
            {
                tri[t] = t; tri[t + 1] = t + 2; tri[t + 2] = t + 1;
                var f = Vector3.Cross(v[t + 2] - v[t], v[t + 1] - v[t]).normalized;
                nr[t] = nr[t + 1] = nr[t + 2] = f;
            }
            if (BuildingView.Soft) BuildingView.Soften(v, nr, n - n % 3, Creases.ANGLE, BuildingView.ROOF);
            var m = new Mesh { name = "Site " + d.name };
            if (n > 65535) m.indexFormat = IndexFormat.UInt32;
            m.vertices = v; m.colors = col; m.normals = nr; m.triangles = tri;
            m.RecalculateBounds();
            return m;
        }

        readonly Dictionary<int,string> houseBiomes = new Dictionary<int,string>();
        string MeshName(string t, int i, int j, int lvl = 1, string style = null)
        {
            if (t == "house" && (string.IsNullOrEmpty(style) || style == "cottage") && View.Land.Inb(i,j) && (i >= 25 || j >= 30))
            {
                int c = View.Land.Idx(i,j);
                if (!houseBiomes.TryGetValue(c, out string prefix))
                {
                    string zone = LandSurface.BayRegion(i+1, j+1, View.Land.ArtRevision);
                    prefix = zone=="jungle" ? "palm_" : zone=="rock" ? "pass_" : zone=="snow" ? "snow_" : "";
                    houseBiomes[c] = prefix;
                }
                if (prefix.Length>0) return prefix=="palm_" ? (lvl>=2 ? "bld_palm_large" : "bld_palm_small") : prefix=="pass_" ? (lvl>=2 ? "bld_pass_large" : "bld_pass_small")
                    : lvl>=2 ? "bld_snow_large" : "bld_snow_small";
            }
            return Construction.MeshName(t, i, j, lvl, style);
        }

        // a house's mesh round its origin in the prototype's coordinates, three vertices a triangle, for the scenes that lean on its walls (step U651)
        readonly Dictionary<string, float[]> walls = new Dictionary<string, float[]>();
        public float[] Walls(Building b)
        {
            string n = MeshName(b.T, b.I, b.J, b.Lvl, b.Style); if (walls.TryGetValue(n, out var w)) return w;
            if (!meshes.TryGetValue(n, out var m) || !m.isReadable) return null;
            var v = m.vertices; var t = m.triangles; w = new float[t.Length * 3];
            for (int k = 0; k < t.Length; k++) { var p = v[t[k % 3 == 0 ? k : k % 3 == 1 ? k + 1 : k - 1]]; w[k * 3] = p.x; w[k * 3 + 1] = p.y; w[k * 3 + 2] = -p.z; }   // z mirrored, each triangle turned back
            return walls[n] = w;
        }
        // drawn with the island's own mesh, whose windows light up themselves (step U679); the hall is BuildingView's
        public bool Lamps(Building b) => b.T == "hall" ? art != null && art.Meshes.ContainsKey("hall")
            : (meshes.TryGetValue(MeshName(b.T, b.I, b.J, b.Lvl, b.Style), out var m) || meshes.TryGetValue(MeshName(b.T, b.I, b.J), out m)) && painted.Contains(m);
        // a house drawn with the island's own model, as the scenes need to know it (step U680); null: one of the page's houses
        readonly Dictionary<Mesh, OwnHouse> own = new Dictionary<Mesh, OwnHouse>();
        public OwnHouse Own(Building b)
        {
            if (b.T != "house" || !meshes.TryGetValue(MeshName(b.T, b.I, b.J, b.Lvl, b.Style), out var m) || !painted.Contains(m)) return null; if (own.TryGetValue(m, out var h)) return h;
            var w = Walls(b); if (w == null) return null; var c = m.colors; var t = m.triangles; var glass = new List<float>();
            for (int k = 0; k < t.Length; k += 3) if (c[t[k]].a < .5f) for (int q = 0; q < 9; q++) glass.Add(w[k * 3 + q]);
            return own[m] = new OwnHouse(m.name, w, glass.ToArray());
        }
        // drawn as the prototype draws a Terra Mir house, not as one of the houses of the hot, rocky or snowy land (step U649)
        public bool Plain(Building b) => MeshName(b.T, b.I, b.J, b.Lvl, b.Style).StartsWith("bld_house");

        // bldWorld(i, j, h)
        static Vector3 Corner(int i, int j, double level)
        {
            double x = i + 1, z = j + 1;
            return LandView.ToWorld(x + TerraMath.Wdx(x, z), level * LandShape.STEP, z + TerraMath.Wdz(x, z));   // levelY(h)
        }

        void Update()
        {
            DrawPreviews();   // step U482
            var sites = View.Sites; var land = View.Land;
            float dt = Mathf.Min(Time.deltaTime, .05f);
            Building mill = null;
            for (int q = 1; q < sites.List.Count; q++)
            {
                var b = sites.List[q];
                if (q < View.StartBuildings && (b.Ruin || !Construction.Kinds.TryGetValue(b.T, out var sk) || sk.Restore == null)) continue;   // BuildingView draws it
                if (b.T == "mill" && b.Done) mill = b;
                if (b.T == "pier" && b.Done && View.Folk.Bay != null && View.Folk.Bay.ProjectDone) continue;   // the office stands there
                if (!meshes.TryGetValue(MeshName(b.T, b.I, b.J, b.Lvl, b.Style), out var mesh) && !meshes.TryGetValue(MeshName(b.T, b.I, b.J), out mesh)) continue;
                var at = Corner(b.I, b.J, land.Heights[land.Idx(b.I, b.J)]);
                bool onStilts = Construction.Stilt(b);   // addBuildingMesh: a stilt house stands on the water at least, turned to the shore (step U101)
                if (onStilts) at.y = Mathf.Max(at.y, (float)LandShape.WATER);
                Vector3 scale;
                if (!b.Done) scale = new Vector3(1, (float)(.1 + .9 * System.Math.Min(1, b.Prog)), 1);
                else if (b.Pop >= 0)
                {
                    // pops: t goes .55 -> 1 at 2.6 per second, scale 1 + 2.2e^3 + 1.2e^2 with e = t - 1
                    b.Pop = System.Math.Min(1, b.Pop + dt * 2.6);
                    double e = b.Pop - 1, s = 1 + 2.2 * e * e * e + 1.2 * e * e;
                    scale = Vector3.one * (float)System.Math.Max(.01, s);
                    if (b.Pop >= 1) b.Pop = -1;
                }
                else scale = Vector3.one;
                Draws.One(mesh, Matrix4x4.TRS(at, onStilts ? Quaternion.Euler(0, -(float)((double.IsNaN(b.Rot) ? 0 : b.Rot) * Mathf.Rad2Deg), 0) : Turn(b.T, b.I, b.J, b.Rot), scale), painted.Contains(mesh) ? art.Surface : mat, 0, null, 0, null, ShadowCastingMode.On, true);
                if (!b.Done)
                {
                    var sc = Construction.Big(b.T) ? new Vector3(2.1f, 1.4f, 2.6f) : Vector3.one;
                    Draws.One(meshes["scaffold"], Matrix4x4.TRS(at, Quaternion.identity, sc), mat, 0, null, 0, null, ShadowCastingMode.On, true);
                }
            }

            // placeBlades(): the sails of the working mill, 1.12 up and .62 to the front, turning (rotation.z = time × 1.1)
            if (mill != null && blades != null)
            {
                var at = Corner(mill.I, mill.J, land.Heights[land.Idx(mill.I, mill.J)]) + new Vector3(0, 1.12f, -.62f);
                Draws.One(blades, Matrix4x4.TRS(at, Quaternion.Euler(0, 0, Time.time * 1.1f * Mathf.Rad2Deg), Vector3.one), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            }

            // updateWindmill: the windmill's cap turned to the wind and its sails spinning (step U89)
            var wm = View.Windmill != null ? View.Windmill.Update(dt) : null;
            if (wm != null && meshes.TryGetValue("wm_cap", out var capM) && meshes.TryGetValue("wm_sails", out var sailM))
            {
                var wv = View.Windmill; var o = Evening.Origin(land, wm.I, wm.J);
                wv.Cap(o, out double cx, out double cy, out double cz);
                wv.Hub(o, out double hx, out double hy, out double hz);
                var yaw = Quaternion.AngleAxis(-(float)(wv.Yaw * Mathf.Rad2Deg), Vector3.up);   // rotation.y
                Draws.One(capM, Matrix4x4.TRS(LandView.ToWorld(cx, cy, cz), yaw, Vector3.one), mat, 0, null, 0, null, ShadowCastingMode.On, true);
                Draws.One(sailM, Matrix4x4.TRS(LandView.ToWorld(hx, hy, hz), yaw * Quaternion.AngleAxis((float)(wv.Spin * Mathf.Rad2Deg), Vector3.forward), Vector3.one), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            }

            // updateSchool: the birch's crown beside the finished school, summer green (baked into sch_crown), and the bell on
            // its post, which swings when the lessons and the breaks begin (steps U90 and U648)
            var sb = sites.List.Find(x => x.T == "school" && x.Done && !x.Ruin);
            if (sb != null && !View.Lands.Hidden(land.Idx(sb.I, sb.J)) && meshes.TryGetValue("sch_crown", out var crownM) && meshes.TryGetValue("sch_bell", out var bellM))
            {
                var so = Evening.Origin(land, sb.I, sb.J);
                Draws.One(crownM, Matrix4x4.TRS(LandView.ToWorld(so[0] + 1.62, so[1] + 1.0, so[2] + .45), Quaternion.identity, Vector3.one), mat, 0, null, 0, null, ShadowCastingMode.On, true);
                Draws.One(bellM, Matrix4x4.TRS(LandView.ToWorld(so[0] + .66, so[1] + .955, so[2] + .55), Quaternion.AngleAxis(-(float)(View.School != null ? View.School.Swing : 0) * Mathf.Rad2Deg, Vector3.right), Vector3.one), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }

            UpdateDock(dt);
            if (dock != null) Draws.One(dock, Matrix4x4.identity, mat, 0, null, 0, null, ShadowCastingMode.On, true);
            UpdateStilts(dt);
            if (stiltAcc != null) Draws.One(stiltAcc, Matrix4x4.identity, mat, 0, null, 0, null, ShadowCastingMode.On, true);
            DrawBridges();
            DrawStairs();
            if (View.Folk.Bay != null && View.Folk.Bay.OfficePose(out double ox, out double oy, out double oz, out double oa))
                Draws.One(meshes["bld_office"], Matrix4x4.TRS(LandView.ToWorld(ox, oy, oz), Quaternion.Euler(0, -(float)(oa * Mathf.Rad2Deg), 0), Vector3.one * .74f), mat, 0, null, 0, null, ShadowCastingMode.On, true);

            // setHouse: the outline stands at the highest of its four cells, at least 1.6 levels up
            if (GhostKind != null && meshes.TryGetValue(MeshName(GhostKind, GhostI, GhostJ), out var gm))
            {
                int i = GhostI, j = GhostJ;
                double h = System.Math.Max(System.Math.Max(land.Heights[land.Idx(i, j)], land.Heights[land.Idx(i + 1, j)]),
                                           System.Math.Max(land.Heights[land.Idx(i, j + 1)], land.Heights[land.Idx(i + 1, j + 1)]));
                h = System.Math.Max(h, 1.6);
                var c = Lin(GhostOk ? 0x8be28a : 0xff7d63); c.a = .62f;
                ghostMat.SetVector(ColorId, c);
                var gq = Turn(GhostKind, i, j);
                if (Construction.Designs.TryGetValue(GhostKind, out var gd) && gd.Style == "stilt")   // ghostHouse.rotation.y = stiltShore117({i, j}).angle (step U101)
                {
                    int gk = j * land.W + i;
                    if (gk != ghostStiltAt) { ghostStiltAt = gk; ghostStiltRot = View.Sites.StiltRot(i, j, View.Sites.Reach()); }
                    gq = Quaternion.Euler(0, -(float)(ghostStiltRot * Mathf.Rad2Deg), 0);
                }
                Draws.One(gm, Matrix4x4.TRS(Corner(i, j, h), gq, Vector3.one), ghostMat, 0, null, 0, null, ShadowCastingMode.Off, false);
            }
        }

        // refreshStiltAccess117(): the finished stilt houses' piles and boardwalks, built again when a stilt house is finished
        // or the drawn ground around one changes (step U101)
        void UpdateStilts(float dt)
        {
            if ((stiltCheck -= dt) > 0) return;
            stiltCheck = .5f;
            var land = View.Land;
            var sb = new System.Text.StringBuilder();
            foreach (var b in View.Sites.List)
            {
                if (!Construction.Stilt(b) || !b.Done) continue;
                double hsum = 0;
                for (int y = b.J - 2; y <= b.J + 3; y++)
                    for (int x = b.I - 2; x <= b.I + 3; x++)
                        if (land.Inb(x, y)) { int c = land.Idx(x, y); hsum = hsum * 1.0001 + land.CurY[c] + 3 * land.Bld[c] + 7 * land.Obj[c]; }
                sb.Append(b.I).Append(',').Append(b.J).Append(':').Append(hsum.ToString("R")).Append(';');
            }
            string key = sb.ToString();
            if (key == stiltKey) return;
            stiltKey = key;
            if (stiltAcc != null) { Destroy(stiltAcc); stiltAcc = null; }
            if (key.Length == 0) return;
            var d = DockMesh.StiltAccess(land, View.Sites);
            if (d.Tris > 0) stiltAcc = TriMesh(d.Pos, d.Col, "Stilt access", gamma);
        }

        // refreshHarbor117(): the dock of the finished pier, built again when the pier or the drawn ground around it changes
        void UpdateDock(float dt)
        {
            if ((dockCheck -= dt) > 0) return;
            dockCheck = .5f;
            var land = View.Land;
            Building pier = null;
            foreach (var b in View.Sites.List) if (b.T == "pier" && b.Done) { pier = b; break; }
            string key = "";
            if (pier != null)
            {
                double hsum = 0;
                for (int y = pier.J - 4; y <= pier.J + 6; y++)
                    for (int x = pier.I - 4; x <= pier.I + 6; x++)
                        if (land.Inb(x, y)) { int c = land.Idx(x, y); hsum = hsum * 1.0001 + land.CurY[c] + 3 * land.Bld[c]; }
                key = pier.I + "," + pier.J + ":" + hsum.ToString("R");
            }
            if (key == dockKey) return;
            dockKey = key;
            if (dock != null) { Destroy(dock); dock = null; }
            if (pier == null) return;
            var d = DockMesh.Build(land, View.Sites, pier.I, pier.J);
            if (d != null && d.Tris > 0) dock = TriMesh(d.Pos, d.Col, "Pier dock", gamma);
        }

        // the bridges (addBridgeMesh), and the one being drawn in the outline's colour (ghostBridge)
        void DrawBridges()
        {
            var land = View.Land;
            if (land.BridgeVersion != bridgeVer)
            {
                bridgeVer = land.BridgeVersion;
                if (bridgeMesh != null) { Destroy(bridgeMesh); bridgeMesh = null; }
                if (land.Bridges.Count > 0) bridgeMesh = TriMesh(BridgeMesh.Build(land.Bridges), "Bridges");
            }
            if (bridgeMesh != null) Draws.One(bridgeMesh, Matrix4x4.identity, mat, 0, null, 0, null, ShadowCastingMode.On, true);

            var g = GhostBridge;
            string key = g == null ? "" : g.Ai + "," + g.Aj + "," + g.Di + "," + g.Dj + "," + g.N + "," + g.Ha + "," + g.Hb;
            if (key != ghostBridgeKey)
            {
                ghostBridgeKey = key;
                if (ghostBridgeMesh != null) { Destroy(ghostBridgeMesh); ghostBridgeMesh = null; }
                if (g != null) ghostBridgeMesh = TriMesh(BridgeMesh.Build(new[] { g }), "Bridge outline");
            }
            if (ghostBridgeMesh != null)
            {
                var c = Lin(GhostBridgeOk ? 0x8be28a : 0xff7d63); c.a = .62f;
                ghostMat.SetVector(ColorId, c);
                Draws.One(ghostBridgeMesh, Matrix4x4.identity, ghostMat, 0, null, 0, null, ShadowCastingMode.Off, false);
            }
        }

        Mesh TriMesh(BridgeMesh b, string name) => b.Tris > 0 ? TriMesh(b.Pos, b.Col, name, gamma) : null;

        // the stairs (addStairMesh), and the one being drawn in the outline's colour (stairGeo in ghostBridge)
        void DrawStairs()
        {
            var land = View.Land;
            if (land.StairVersion != stairVer)
            {
                stairVer = land.StairVersion;
                if (stairMesh != null) { Destroy(stairMesh); stairMesh = null; }
                var sm = StairMesh.Build(land, land.Stairs);
                if (sm.Tris > 0) stairMesh = TriMesh(sm.Pos, sm.Col, "Stairs", gamma);
            }
            if (stairMesh != null) Draws.One(stairMesh, Matrix4x4.identity, mat, 0, null, 0, null, ShadowCastingMode.On, true);

            if (GhostStairLo != ghostStairLo || GhostStairHi != ghostStairHi)
            {
                ghostStairLo = GhostStairLo; ghostStairHi = GhostStairHi;
                if (ghostStairMesh != null) { Destroy(ghostStairMesh); ghostStairMesh = null; }
                if (ghostStairLo >= 0)
                {
                    var gs = new StairMesh(); gs.Add(land, ghostStairLo, ghostStairHi);
                    ghostStairMesh = TriMesh(gs.Pos, gs.Col, "Stair outline", gamma);
                }
            }
            if (ghostStairMesh != null)
            {
                var c = Lin(GhostStairOk ? 0x8be28a : 0xff7d63); c.a = .62f;
                ghostMat.SetVector(ColorId, c);
                Draws.One(ghostStairMesh, Matrix4x4.identity, ghostMat, 0, null, 0, null, ShadowCastingMode.Off, false);
            }
        }

        // triangles in prototype coordinates -> Unity, as Flat() does: z mirrored, the winding turned, one normal per triangle
        static Mesh TriMesh(List<V3> pos, List<int> colors, string name, bool gamma)
        {
            int n = pos.Count, tris = colors.Count;
            var v = new Vector3[n]; var nr = new Vector3[n]; var col = new Color[n]; var tri = new int[n];
            for (int k = 0; k < n; k++) { var p = pos[k]; v[k] = LandView.ToWorld(p.X, p.Y, p.Z); }
            for (int t = 0; t < tris; t++)
            {
                int a = 3 * t;
                tri[a] = a; tri[a + 1] = a + 2; tri[a + 2] = a + 1;
                var f = Vector3.Cross(v[a + 2] - v[a], v[a + 1] - v[a]).normalized;
                nr[a] = nr[a + 1] = nr[a + 2] = f;
                var c = Lin(colors[t]);
                col[a] = col[a + 1] = col[a + 2] = gamma ? c.gamma : c;
            }
            var m = new Mesh { name = name };
            if (n > 65535) m.indexFormat = IndexFormat.UInt32;
            m.vertices = v; m.colors = col; m.normals = nr; m.triangles = tri;
            if (clads) Clad(m, gamma);
            m.RecalculateBounds();
            return m;
        }

        // ---------- step U482: a small picture of each building for the build menu ----------
        // Preview(kind) gives the picture once it is drawn and asks for it otherwise; Update draws the asked ones,
        // outside OnGUI, into their own render textures with the Preview shader and a fixed three-quarter view.
        readonly Dictionary<string, RenderTexture> previews = new Dictionary<string, RenderTexture>();
        readonly List<string> previewAsked = new List<string>();
        Material previewMat, previewPaint;

        public Texture Preview(string kind)
        {
            if (previews.TryGetValue(kind, out var rt))
            {
                if (rt == null || rt.IsCreated()) return rt;
                previews.Remove(kind); rt.Release(); Destroy(rt);
            }
            if (!previewAsked.Contains(kind)) previewAsked.Add(kind);
            return null;
        }

        // step U498: a phone can drop render textures' contents while the game sits in the background,
        // so the pictures are drawn again when it comes back
        void OnApplicationPause(bool paused)
        {
            if (paused) return;
            foreach (var p in previews) if (p.Value != null && !previewAsked.Contains(p.Key)) previewAsked.Add(p.Key);
        }

        void DrawPreviews()
        {
            for (int n = 0; n < 3 && previewAsked.Count > 0; n++)
            {
                string kind = previewAsked[0]; previewAsked.RemoveAt(0);
                if (previews.TryGetValue(kind, out var old) && old != null) { old.Release(); Destroy(old); }
                previews[kind] = DrawPreview(kind);
            }
        }

        RenderTexture DrawPreview(string kind)
        {
            if (!meshes.TryGetValue(MeshName(kind, 0, 0, 1, null), out var mesh) && !meshes.TryGetValue(MeshName(kind, 0, 0), out mesh)) return null;
            if (previewMat == null)
            {
                var shader = Shader.Find("TerraMir/Preview");
                if (shader == null) { Debug.LogError("TerraMir: the Preview shader is missing"); return null; }
                previewMat = new Material(shader);
                previewPaint = new Material(shader);
                if (art != null && art.Surface != null) previewPaint.mainTexture = art.Surface.mainTexture;
            }
            var rt = new RenderTexture(128, 128, 24, RenderTextureFormat.ARGB32) { antiAliasing = 4, name = "Preview " + kind };
            rt.Create();
            var bounds = mesh.bounds;
            float r = Mathf.Max(.5f, bounds.extents.magnitude);
            var rot = Quaternion.Euler(24, 150, 0);
            // step U671: as near as the building's own corners allow (before, the ball round it left it half as large)
            Vector3 lo = Vector3.one * 1e9f, hi = -lo; var back = Quaternion.Inverse(rot);
            for (int k = 0; k < 8; k++) { var c = back * Vector3.Scale(bounds.extents, new Vector3((k & 1) * 2 - 1, (k >> 1 & 1) * 2 - 1, (k >> 2) * 2 - 1)); lo = Vector3.Min(lo, c); hi = Vector3.Max(hi, c); }
            var pos = bounds.center - rot * Vector3.forward * (Mathf.Max(hi.x, hi.y) * .92f / Mathf.Tan(15 * Mathf.Deg2Rad) + hi.z * .5f);
            var view = Matrix4x4.TRS(pos, rot, new Vector3(1, 1, -1)).inverse;
            var proj = Matrix4x4.Perspective(30, 1, .05f, r * 12 + 10);
            var cmd = new CommandBuffer { name = "TerraMir preview" };
            cmd.SetRenderTarget(rt);
            cmd.ClearRenderTarget(true, true, new Color(0, 0, 0, 0));
            cmd.SetViewProjectionMatrices(view, proj);
            cmd.DrawMesh(mesh, Matrix4x4.identity, painted.Contains(mesh) ? previewPaint : previewMat, 0, 0);
            Graphics.ExecuteCommandBuffer(cmd);
            cmd.Release();
            return rt;
        }

        void OnDestroy()
        {
            if (dock != null) Destroy(dock);
            foreach (var p in previews.Values) if (p != null) { p.Release(); Destroy(p); }
            if (previewMat != null) Destroy(previewMat);
            if (previewPaint != null) Destroy(previewPaint);
            if (bridgeMesh != null) Destroy(bridgeMesh);
            if (ghostBridgeMesh != null) Destroy(ghostBridgeMesh);
            if (stairMesh != null) Destroy(stairMesh);
            if (ghostStairMesh != null) Destroy(ghostStairMesh);
        }

        // m.rotation.y = pierLayout(b).angle for the pier, b.rot (yardRot, the side with the most water) for the shipyard;
        // three.js turns the other way round once z is mirrored
        Quaternion Turn(string t, int i, int j, double rot = double.NaN)
        {
            double a;
            if (t == "pier") View.Sites.PierBerth(i, j, out a);
            else if (t == "shipyard" || t == "boats") a = double.IsNaN(rot) ? View.Sites.YardRot(i, j) : rot;   // the boat station too (step U98)
            else return Quaternion.identity;
            return Quaternion.Euler(0, -(float)(a * Mathf.Rad2Deg), 0);
        }

        static Color Lin(int h) => new Color(((h >> 16) & 255) / 255f, ((h >> 8) & 255) / 255f, (h & 255) / 255f).linear;
    }
}
