// Draws and moves the residents (step U9). The figures are the prototype's own (a capsule body, a round
// head, a soft shadow disc, the pack on the back while carrying), exported into meshes.bytes; the walking and
// working rules live in TerraMir.Core.Folk. Step U10 adds the pack and the yellow marks over cells to clear.
// Step U17 adds the housewarming confetti: 56 small coloured paper quads burst over the new house when the first
// guest comes, flutter down and lie on the ground until they fade (hwArrive, updateHouse89; cfM, CF_N).
// Step U28 adds the festival's petals over the hall (TerraMir.Core.Petals, festMesh), and the residents cheer there.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed partial class FolkView : MonoBehaviour
    {
        public LandView View;
        Folk Folk => View.Folk;
        Mesh body, head, blob, pack, mark;
        Material bodyMat, headMat, blobMat, packMat, markMat;
        Matrix4x4[] mats = new Matrix4x4[0], packs = new Matrix4x4[0], blobs = new Matrix4x4[0];
        Vector4[] cols = new Vector4[0], packCols = new Vector4[0];
        readonly Matrix4x4[] marks = new Matrix4x4[64];   // markMesh holds 64
        MaterialPropertyBlock props;
        static readonly int ColorId = Shader.PropertyToID("_Color");

        // confetti (cfs): position, speed, spin and time left; six colours, drawn one colour at a time
        const int CF_N = 56;
        static readonly int[] CF_COL = { 0xf25c54, 0xf7b32b, 0x4fb0c6, 0x7cc16b, 0xb388eb, 0xffffff };
        struct Bit { public float X, Y, Z, VX, VY, VZ, R, RS, T, S; }
        readonly Bit[] cfs = new Bit[CF_N];
        Mesh paper; Material[] paperMats;
        readonly Matrix4x4[] paperM = new Matrix4x4[CF_N];

        // the festival's petals: PlaneGeometry(.2, .13), both faces, unlit, the k-th petal in the k-th of six colours
        readonly Petals petals = new Petals();
        Mesh petal; Material[] petalMats;
        readonly Matrix4x4[] petalM = new Matrix4x4[Petals.MAX];

        // Unity native objects must be allocated on the main thread, not in field initializers.
        void Awake()
        {
            props = new MaterialPropertyBlock();
        }

        void Start()
        {
            var models = Models.All();
            var tinted = Shader.Find("TerraMir/Tinted");
            var blobShader = Shader.Find("TerraMir/Blob");
            if (models == null || tinted == null || blobShader == null) { Debug.LogError("TerraMir: meshes.bytes or the Tinted/Blob shaders are missing"); enabled = false; return; }
            var set = models;
            foreach (var d in set.meshes)
            {
                if (d.name == "folkBody") body = FloraView.ToMesh(d, false);
                else if (d.name == "folkHead") head = FloraView.ToMesh(d, false);
                else if (d.name == "folkBlob") blob = FloraView.ToMesh(d, false);
                else if (d.name == "folkPack") pack = FloraView.ToMesh(d, false);
                else if (d.name == "mark") mark = FloraView.ToMesh(d, false);
            }
            var unlit = Shader.Find("TerraMir/Unlit");
            if (body == null || head == null || blob == null || pack == null || mark == null || unlit == null) { Debug.LogError("TerraMir: meshes.bytes has no resident meshes, or TerraMir/Unlit is missing"); enabled = false; return; }
            bodyMat = new Material(tinted) { enableInstancing = true };
            headMat = new Material(tinted) { enableInstancing = true };
            headMat.SetVector(ColorId, Lin(0xf0c9a0));   // SetVector: the value is already linear, SetColor would convert it again
            blobMat = new Material(blobShader) { enableInstancing = true };
            var b = Lin(0x10201c); b.a = .2f; blobMat.SetVector(ColorId, b);
            packMat = new Material(tinted) { enableInstancing = true };
            markMat = new Material(unlit) { enableInstancing = true };   // MeshBasicMaterial 0xffd866
            markMat.SetVector(ColorId, Lin(0xffd866));

            // PlaneGeometry(.07, .05) with MeshBasicMaterial({side: DoubleSide}): both faces, unlit, one material per colour
            paper = new Mesh { name = "Confetti" };
            paper.vertices = new[] { new Vector3(-.035f, -.025f, 0), new Vector3(.035f, -.025f, 0), new Vector3(-.035f, .025f, 0), new Vector3(.035f, .025f, 0) };
            paper.triangles = new[] { 0, 2, 1, 1, 2, 3, 0, 1, 2, 1, 3, 2 };
            paper.RecalculateBounds();
            paperMats = new Material[CF_COL.Length];
            for (int q = 0; q < CF_COL.Length; q++) { paperMats[q] = new Material(unlit) { enableInstancing = true }; paperMats[q].SetVector(ColorId, Lin(CF_COL[q])); }
            petal = new Mesh { name = "Petal" };
            petal.vertices = new[] { new Vector3(-.1f, -.065f, 0), new Vector3(.1f, -.065f, 0), new Vector3(-.1f, .065f, 0), new Vector3(.1f, .065f, 0) };
            petal.triangles = new[] { 0, 2, 1, 1, 2, 3, 0, 1, 2, 1, 3, 2 };
            if (View.Land.ArtRevision >= 455) Leaf(petal);
            petal.RecalculateBounds();
            petalMats = new Material[Petals.Cols.Length];
            for (int q = 0; q < Petals.Cols.Length; q++) { petalMats[q] = new Material(unlit) { enableInstancing = true }; petalMats[q].SetVector(ColorId, Lin(Petals.Cols[q])); }
            Folk.PartyBegan += Burst; Folk.PaperFlies += Strew;
        }

        // step U729: a petal has the shape of one, a little hollow, seen from both sides
        static void Leaf(Mesh m)
        {
            const int N = 12; var v = new Vector3[N + 1]; var t = new int[N * 6]; v[0] = new Vector3(.01f, 0, .018f);
            for (int k = 0; k < N; k++)
            {
                float a = k * 2 * Mathf.PI / N, x = Mathf.Cos(a), y = Mathf.Sin(a), wide = .068f * (1 - .45f * Mathf.Max(0, -x)), notch = k == 0 ? .82f : 1; v[k + 1] = new Vector3(x * .095f * notch, y * wide, .01f * x * x);
                int b = k + 1, c = (k + 1) % N + 1, q = k * 6; t[q] = 0; t[q + 1] = b; t[q + 2] = c; t[q + 3] = 0; t[q + 4] = c; t[q + 5] = b;
            }
            m.Clear(); m.vertices = v; m.triangles = t;
        }

        // what flies right before the camera would cover half the screen: it grows smaller there (step U729)
        float Near(Vector3 at)
        {
            var cam = Camera.main; if (cam == null || View.Land.ArtRevision < 455) return 1; float far = (float)View.Tables.CamDist; return Mathf.Clamp01((Vector3.Distance(cam.transform.position, at) / Mathf.Max(1, far) - .2f) / .5f);
        }

        // updateFest: the petals move, then each is drawn where it flies, turned by
        // rotation.set(t·sp + ph, ph + .7t, .6·t·sp) (three.js order XYZ; with z mirrored x and y turn the other way)
        void DrawPetals(float dt, float t)
        {
            if (View.FallingStars != null) View.FallingStars.Paper = petals.List;   // step U626: the paper of a wish
            petals.Update(dt, t, Folk.FestT, View.Sites.Hall, View.Land, View.Sites.Of70("nhall"));   // step U97: and from the people's hall
            var list = petals.List;
            for (int col = 0; col < Petals.Cols.Length; col++)
            {
                int n = 0;
                for (int k = col; k < list.Count; k += Petals.Cols.Length)
                {
                    var q = list[k];
                    double x = q.X + TerraMath.Wdx(q.X, q.Z), z = q.Z + TerraMath.Wdz(q.X, q.Z);
                    float a = (float)((t * q.Sp + q.Ph) * Mathf.Rad2Deg), b = (float)((q.Ph + t * .7) * Mathf.Rad2Deg), c = (float)(t * q.Sp * .6 * Mathf.Rad2Deg);
                    var rot = Quaternion.AngleAxis(-a, Vector3.right) * Quaternion.AngleAxis(-b, Vector3.up) * Quaternion.AngleAxis(c, Vector3.forward);
                    var at = LandView.ToWorld(x, q.Y, z); petalM[n++] = Matrix4x4.TRS(at, rot, Vector3.one * Mathf.Max((float)Petals.Scale(q) * Near(at), .001f));
                }
                if (n > 0) Draws.Instanced(petal, 0, petalMats[col], petalM, n, null, ShadowCastingMode.Off, false);
            }
        }

        void OnDestroy() { faces?.Destroy(); if (View != null && View.Folk != null) { View.Folk.PartyBegan -= Burst; View.Folk.PaperFlies -= Strew; } }

        // hwArrive(): the burst over the house
        void Burst(Building b)
        {
            var land = View.Land;
            float x = b.I + 1, z = b.J + 1, y = (float)(LandShape.LevelY(land.Heights[land.Idx(b.I, b.J)]) + 1.5);
            for (int q = 0; q < CF_N; q++)
            {
                float a = Random.value * 6.283f, sp = .6f + Random.value * 1.2f;
                cfs[q] = new Bit
                {
                    X = x + (float)TerraMath.Wdx(x, z), Y = y, Z = z + (float)TerraMath.Wdz(x, z),
                    VX = Mathf.Sin(a) * sp, VZ = Mathf.Cos(a) * sp, VY = 1.6f + Random.value * 1.6f,
                    R = Random.value * 6, RS = (Random.value - .5f) * 12, T = 3.2f + Random.value * 1.2f,
                };
            }
        }

        // step U1213: over a table, where the player stands close by: small pieces that do not fly out of the picture
        void Strew(double x, double y, double z)
        {
            for (int q = 0; q < CF_N; q++)
            {
                float a = Random.value * 6.283f, r = .10f + Random.value * .45f, sp = .05f + Random.value * .40f;
                cfs[q] = new Bit { X = (float)x + Mathf.Sin(a) * r, Y = (float)y + Random.value * .15f, Z = (float)z + Mathf.Cos(a) * r, VX = Mathf.Sin(a) * sp, VZ = Mathf.Cos(a) * sp, VY = .5f + Random.value * .9f, R = Random.value * 6, RS = (Random.value - .5f) * 12, T = 3.2f + Random.value * 1.2f, S = .45f };
            }
        }
        // updateHouse89: the paper falls slower and slower, stops on the ground and shrinks away at the end
        void DrawConfetti(float dt)
        {
            var land = View.Land;
            for (int col = 0; col < CF_COL.Length; col++)
            {
                int n = 0;
                for (int q = col; q < CF_N; q += CF_COL.Length)
                {
                    ref var p = ref cfs[q];
                    if (p.T <= 0) continue;
                    p.T -= dt; p.VY -= dt * 2.2f; p.VX *= 1 - dt * .9f; p.VZ *= 1 - dt * .9f; if (p.VY < -.5f) p.VY = -.5f;
                    p.X += p.VX * dt; p.Y += p.VY * dt; p.Z += p.VZ * dt; p.R += p.RS * dt;
                    float gy = (float)land.StandY(p.X, p.Z) + .02f;
                    if (p.Y < gy) { p.Y = gy; p.VX = p.VZ = 0; p.RS = 0; }
                    if (p.T <= 0) continue;
                    var at = LandView.ToWorld(p.X, p.Y, p.Z); paperM[n++] = Matrix4x4.TRS(at, Quaternion.Euler(p.R * Mathf.Rad2Deg, p.R * .7f * Mathf.Rad2Deg, 0), Vector3.one * Mathf.Max(Mathf.Min(1, p.T * 2) * (p.S > 0 ? p.S : Near(at)), .001f));
                }
                if (n > 0) Draws.Instanced(paper, 0, paperMats[col], paperM, n, null, ShadowCastingMode.Off, false);
            }
        }

        // three.js colours are linear; Unity's Color fields are used as they are by these shaders
        static Color Lin(int h) => new Color(((h >> 16) & 255) / 255f, ((h >> 8) & 255) / 255f, (h & 255) / 255f).linear;

        // f.g.matrix: where the figure stands, and g.rotation (order YXZ): the facing, then leaning back in a rocking chair
        // or lying in a hammock (step U49), then swaying to the accordion at a fire pit (step U50)
        // step U1027 (Core/Handwork): a tool in the hands of f
        public static Matrix4x4 InHand(Folk.Person f, in Handwork.Held q) => Body(f) * Matrix4x4.TRS(new Vector3((float)q.X, (float)q.Y, -(float)q.Z),
            Quaternion.AngleAxis(-(float)(q.Ax * Mathf.Rad2Deg), Vector3.right) * Quaternion.AngleAxis(-(float)(q.Ay * Mathf.Rad2Deg), Vector3.up) * Quaternion.AngleAxis((float)(q.Az * Mathf.Rad2Deg), Vector3.forward), Vector3.one * (float)q.K);
        public static Matrix4x4 Body(Folk.Person f)
        {
            Folk.Drawn(f, out double x, out double y, out double z);
            var q = Quaternion.AngleAxis(-(float)(f.Rot * Mathf.Rad2Deg), Vector3.up) * Quaternion.AngleAxis(-(float)(f.RotX * Mathf.Rad2Deg), Vector3.right)
                    * Quaternion.AngleAxis((float)(f.RotZ * Mathf.Rad2Deg), Vector3.forward);
            return Matrix4x4.TRS(LandView.ToWorld(x, y, z), q, Vector3.one);
        }

        void Update()
        {
            int n = Folk.People.Count; faces?.Update();
            if (mats.Length != n) { mats = new Matrix4x4[n]; cols = new Vector4[n]; blobs = new Matrix4x4[n]; }
            int bn = 0; if (View.Land.ArtRevision >= 455 && n > 0) Aside(n);
            for (int k = 0; k < n; k++)
            {
                var f = Folk.People[k];
                mats[k] = Body(f); if (f.Away || View.AtHome != null && View.AtHome.Of(f) != null) { mats[k] = Matrix4x4.TRS(new Vector3(0, -50, 0), Quaternion.identity, Vector3.zero); cols[k] = Lin(f.Col); continue; }      // step U1187: they are in the house that is open
                if (!f.Ham && !f.Ban && !(f.Swim && f.SwP >= 1 && f.SwP <= 4)) blobs[bn++] = mats[k];   // no shadow blob under the hammock, nor in the bath house (step U66)
                cols[k] = Lin(f.Col);
            }
            DrawMarks(Time.time);
            DrawConfetti(Mathf.Min(Time.deltaTime, .05f));
            DrawPetals(Mathf.Min(Time.deltaTime, .05f), Time.time); Next(Mathf.Min(Time.deltaTime, .1f)); Indoors(Mathf.Min(Time.deltaTime, .1f));
            if (n == 0) return;
            if (View.Land.ArtRevision >= 455) People(n);
            else
            {
                props.Clear(); props.SetVectorArray(ColorId, cols);
                Draws.Instanced(body, 0, bodyMat, mats, n, props, ShadowCastingMode.On, true);
                Draws.Instanced(head, 0, headMat, mats, n, null, ShadowCastingMode.On, true);
            }
            if (bn > 0) Draws.Instanced(blob, 0, blobMat, blobs, bn, null, ShadowCastingMode.Off, false);

            if (View.Land.ArtRevision >= 455 && Carry(n)) return;
            // packs on the backs of those who carry something, coloured by what it is (PACK_COL)
            if (packs.Length != n) { packs = new Matrix4x4[n]; packCols = new Vector4[n]; }
            int pn = 0;
            for (int k = 0; k < n; k++)
            {
                var f = Folk.People[k];
                // a workshop's worker with its raw stuff carries a pack of that colour too (step U25)
                string r = f.CarryR ?? (f.Load && f.Role != null && Folk.PROC.TryGetValue(f.Role.T, out var pr) ? pr.In : null);
                if (r == null) continue;
                packs[pn] = mats[k]; packCols[pn] = Lin(Folk.PackCol.TryGetValue(r, out int pc) ? pc : 0xffffff); pn++;
            }
            if (pn > 0)
            {
                props.Clear(); props.SetVectorArray(ColorId, packCols);
                Draws.Instanced(pack, 0, packMat, packs, pn, props, ShadowCastingMode.On, true);
            }
        }

        // step U716: the face of the k-th resident, or of a child, for the card
        Pictures faces; Material faceMat;
        public Texture Face(int k) => Face("r" + k + "/" + Worn(k, false, Folk.People[k].Col));
        public Texture Face(Kids.Kid h) => Face("c" + h.K + "/" + Worn(h.K, true, h.Col));
        // the colour of the clothes and, for whom the wardrobe has dressed, the whole look: it tells their pictures apart (step U854)
        static string Worn(int k, bool kid, int col) { if (!Wardrobe.Dressed(k, kid)) return col.ToString(); var o = Figure.Of(k, kid); return Wardrobe.Cloth(k, kid, col) + "/" + o.Hair + "/" + o.HairCol + "/" + o.Skin + "/" + o.Garb; }
        Texture Face(string key0) => (faces ??= new Pictures(key => { int comma = key.IndexOf('/'), more = key.IndexOf('/', comma + 1); if (faceMat == null) faceMat = Pictures.Paint(null, false); return (Figures.Bust(int.Parse(key.Substring(1, comma - 1)), key[0] == 'c', int.Parse(more < 0 ? key.Substring(comma + 1) : key.Substring(comma + 1, more - comma - 1))), faceMat); }, 24, 6, stands: false) { Boxed = true }).Get(key0);

        // step U690: with arms, legs, hair and faces. Which scene has a resident is looked up for one of them in a frame
        Figures figures; readonly List<string> scenes = new List<string>(); readonly List<ResidentScene> inScene = new List<ResidentScene>(); int asked; int heldNext; Elbows elbows; Builders builders; SiteView sites; System.Func<int, bool> still, idle; readonly Manners manners = new Manners(); public Manners Manners => manners;
        void Aside(int n)
        {
            while (scenes.Count < n) { var first = View.Doings?.SceneOf?.Invoke(Folk.People[scenes.Count]); scenes.Add(first?.GetType().Name); inScene.Add(first as ResidentScene); } asked = (asked + 1) % n; var its = View.Doings?.SceneOf?.Invoke(Folk.People[asked]); scenes[asked] = its?.GetType().Name; inScene[asked] = its as ResidentScene; for (int q = 0; q < n; q++) { heldNext = (heldNext + 1) % n; if (!Folk.People[heldNext].Hw || inScene[heldNext] != null) continue; its = View.Doings?.SceneOf?.Invoke(Folk.People[heldNext]); scenes[heldNext] = its?.GetType().Name; inScene[heldNext] = its as ResidentScene; break; }      /* step U1273: whom a scene has just called is noticed at once, not when it is their turn */
            elbows ??= new Elbows(View.Land); still ??= k => { var f = Folk.People[k]; return scenes[k] != null || f.Rest || f.State == "work" || f.SitY != 0; };
            if (builders == null && (sites != null || (sites = View.GetComponent<SiteView>()) != null)) { builders = new Builders(View.Land, sites.Plan); Folk.Aloft = builders.Aloft; } builders?.Update(Mathf.Min(Time.deltaTime, .1f), Time.time, Folk.People);      // step U915
            elbows.Update(Mathf.Min(Time.deltaTime, .1f), Folk.People, still);
            var cam = Camera.main; var way = cam != null ? cam.transform.forward : Vector3.forward; idle ??= k => Folk.People[k].State == "idle" && !still(k) && !Folk.People[k].Cheer && !Folk.People[k].Hw && !Folk.People[k].Wd;
            manners.Update(Mathf.Min(Time.deltaTime, .1f), Time.time, Folk.People, idle, View.Picked, Mathf.Atan2(-way.x, way.z));
        }
        Handwork craftsmen; Handwork Hands => craftsmen ??= Handwork.On(View.Land) && View.Decor != null
            ? new Handwork(View.Land, View.Decor) { Bench = View.Workbench, Weaving = View.Weaving, Pastimes = View.Pastimes, Well = View.Sweep, Crafts = View.Crafts, Racks = View.FishRacks, Gorodki = View.Gorodki, Tables = View.Tables } : null;
        void People(int n)
        {
            figures ??= new Figures(SaveGame.MANY + 24, false);      // step U861: room for everybody who may live here, and for the workers at the old places
            float dt = Mathf.Min(Time.deltaTime, .1f), t = Time.time;
            for (int k = 0; k < n; k++)
            {
                var f = Folk.People[k]; Figure.Of(f, scenes[k], Folk.FestT > 0, Folk.HwT > 0, t, out var stance, out var hands, out double beat);
                if (inScene[k] is Cruise trip && trip.Holds(f)) { trip.Pose(f, ref stance, ref hands); if (hands == Figure.Hands.Wave) beat = t * 9 + f.Ph; }      // step U1231
                if (inScene[k] is Freesail own && own.Holds(f)) { own.Pose(f, ref stance, ref hands); if (hands == Figure.Hands.Wave) beat = t * 9 + f.Ph; if (hands == Figure.Hands.Up && own.Angled1) beat = t * 6.5 + f.Ph; }      // step U1258
                if (inScene[k] is Regatta race && race.Holds(f)) { race.Pose(f, ref stance, ref hands); if (hands == Figure.Hands.Wave) beat = t * 9 + f.Ph; else if (hands == Figure.Hands.Up) beat = t * 6.5 + f.Ph; }      // step U1257
                if (inScene[k] is Skyfirelife skyfire && skyfire.Holds(f)) skyfire.Pose(f, ref stance, ref hands);      // step U1271
                if (inScene[k] is Honeylife keeper && keeper.Holds(f)) keeper.Pose(f, ref stance, ref hands);      // step U1273
                if (inScene[k] is Geodelife opener && opener.Holds(f)) opener.Pose(f, ref stance, ref hands);      // step U1269
                if (inScene[k] is Wooflife ring && ring.Holds(f)) ring.Pose(f, ref stance, ref hands);      // step U1288
                if (inScene[k] is Vernissage guests && guests.Holds(f)) guests.Pose(f, ref stance, ref hands);      // step U1287
                if (inScene[k] is Skimlife skims && skims.Holds(f)) skims.Pose(f, ref stance, ref hands);      // step U1290
                if (inScene[k] is Garlandlife wreathed && wreathed.Holds(f)) wreathed.Pose(f, ref stance, ref hands);      // step U1289
                if (inScene[k] is Sandlife sands && sands.Holds(f)) sands.Pose(f, ref stance, ref hands);      // step U1285
                if (inScene[k] is Mowlife mower && mower.Holds(f)) mower.Pose(f, ref stance, ref hands);      // step U1268
                if (inScene[k] is Jamlife cook && cook.Holds(f)) cook.Pose(f, ref stance, ref hands);      // step U1265
                if (inScene[k] is Berrylife picker && picker.Holds(f)) picker.Pose(f, ref stance, ref hands);      // step U1264
                if (inScene[k] is Wallcrew crew && crew.Holds(f)) crew.Pose(f, ref stance, ref hands);      // step U1263
                if (inScene[k] is Skyride sky && sky.Holds(f)) { sky.Pose(f, ref stance, ref hands); if (hands == Figure.Hands.Wave) beat = t * 9 + f.Ph; }      // step U1240
                var song = inScene[k] as Songlawn; if (song != null && !song.Holds(f)) song = null; if (song != null) { song.Pose(f, ref stance, ref hands); beat = hands == Figure.Hands.Wave ? t * 9 + f.Ph : song.Beat(f); }      // step U1244
                if (inScene[k] is Shorecast shore && shore.Holds(f)) { shore.Pose(f, ref stance, ref hands); if (hands == Figure.Hands.Up) beat = t * 6.5 + f.Ph; }      // step U1233
                if (inScene[k] is Landfall boat && boat.Holds(f)) { boat.Pose(f, ref stance, ref hands); if (hands == Figure.Hands.Wave) beat = t * 9 + f.Ph; }      // step U1202
                var feast = inScene[k] as Housewarming; if (feast != null && !feast.Holds(f)) feast = null; if (feast != null) { feast.Pose(f, ref stance, ref hands); if (hands == Figure.Hands.Wave) beat = t * 9 + f.Ph; else if (hands == Figure.Hands.Up) beat = t * 6.5 + f.Ph; }      // step U1209
                var party = inScene[k] as BirthdayFeast; if (party != null && !party.Holds(f)) party = null; if (party != null) { party.Pose(f, ref stance, ref hands); if (hands == Figure.Hands.Wave) beat = t * 9 + f.Ph; else if (hands == Figure.Hands.Up) beat = t * 6.5 + f.Ph; }      // step U1213
                var tea = inScene[k] as Tealife; if (tea != null && !tea.Holds(f)) tea = null; if (tea != null) tea.Pose(f, ref stance, ref hands);      // step U1228
                var fable = inScene[k] as Squarelife; if (fable != null && !fable.Holds(f)) fable = null; if (fable != null) { fable.Pose(f, ref stance, ref hands); if (hands == Figure.Hands.Wave) beat = t * 9 + f.Ph; }      // step U1249
                var camp = inScene[k] as Camplife; if (camp != null && !camp.Holds(f)) camp = null; if (camp != null) { camp.Pose(f, ref stance, ref hands); if (hands == Figure.Hands.Wave) beat = t * 9 + f.Ph; }      // step U1229
                if (stance == Figure.Stance.Ride && inScene[k] is BikeRide bike) beat = bike.Crank;      // step U1093: the feet go with the pedals
                if (stance == Figure.Stance.Stand && hands == Figure.Hands.Down && f.State == "idle") hands = manners.Waves(f) ? Figure.Hands.Wave : manners.Speaks(k) ? Figure.Hands.Talk : hands;
                var hand = f.Builds != 0 ? builders?.Of(f) : null; if (hand != null) { hands = hand.Hands; beat = hand.Beat; }
                figures[k].Update(dt, f.X + (hand != null ? f.DX : 0), f.Z + (hand != null ? f.DZ : 0), f.SitY, beat, stance, hands); if (f.Swing) figures[k].Kick(Folk.Stretch(f)); else if (f.Edge) figures[k].Kick(Mathf.Sin(Time.time * 1.7f + (float)f.Ph) * .6f - .5f);      // step U1024; U1034: dangling over the water
                Grips.Find(inScene[k] != null && inScene[k].Holds(f) ? inScene[k] : null, f, out var right, out var left); if (feast != null) feast.Grasp(f, out right, out left); if (party != null) party.Grasp(f, out right, out left); if (inScene[k] is Smithcall errand && errand.Holds(f)) errand.Grasp(out right, out left); if (tea != null) tea.Grasp(f, out right, out left); if (inScene[k] is Honeylife honey && honey.Holds(f)) honey.Grasp(f, out right, out left); if (inScene[k] is Geodelife geode && geode.Holds(f)) geode.Grasp(f, out right, out left); if (inScene[k] is Mowlife hay && hay.Holds(f)) hay.Grasp(f, out right, out left); if (inScene[k] is Sandlife fort && fort.Holds(f)) fort.Grasp(f, out right, out left); if (inScene[k] is Jamlife jam && jam.Holds(f)) jam.Grasp(f, out right, out left); if (inScene[k] is Berrylife bushes && bushes.Holds(f)) bushes.Grasp(f, out right, out left); if (inScene[k] is Wallcrew walls && walls.Holds(f)) walls.Grasp(f, out right, out left); if (fable != null) fable.Grasp(f, out right, out left); if (song != null) song.Grasp(f, out right, out left); if (camp != null) camp.Grasp(f, out right, out left); if (inScene[k] is Angling rod && rod.Holds(f)) rod.Grasp(f, out right, out left); if (inScene[k] is Garlandlife weaver && weaver.Holds(f)) weaver.Grasp(f, out right, out left); if (inScene[k] is Skimlife thrower && thrower.Holds(f)) thrower.Grasp(f, out right, out left); if (inScene[k] is Freesail sailed && sailed.Angled1 && sailed.Holds(f)) sailed.Rod.Grasp(f, out right, out left); if (hand != null && hand.Tool == "board") { right = HEAP_R; left = HEAP_L; }      // step U1232
                bool craft = f.Rest && !right.HasValue && !left.HasValue && Hands != null && Hands.Find(f, t, out right, out left);      // step U1027
                string load = right.HasValue || left.HasValue || f.Rest ? null : Burdens.Of(f); if (load != null) Burdens.Hold(load, out right, out left);      // step U1025
                if (View.Lantern != null && View.Lantern.Carries(f)) right = View.Lantern.Grip;      // step U973
                figures.Mate = ReferenceEquals(f, Draws.Mate); figures.Hold(k, right, left, dt, craft); figures.Add(k, mats[k], mats[k], f.Col, scenes[k] != null && Figure.HATS.Contains(scenes[k])); if (hand != null && hand.Tool != "") Hold(hand.Tool, mats[k]);
            }
            Restore(dt, t); figures.Draw();
        }

        // step U1025 (Core/Burdens): what they carry, each thing in a shape of its own; false: the page's packs are drawn
        DecorView wares; readonly Dictionary<string, List<Matrix4x4>> burdens = new Dictionary<string, List<Matrix4x4>>();
        bool Carry(int n)
        {
            if (wares == null) wares = View.GetComponent<DecorView>(); if (wares == null || !wares.Moving(Burdens.LOGS, out _, out _)) return false; foreach (var b in burdens.Values) b.Clear();
            for (int k = 0; k < n; k++)
            {
                string load = Burdens.Of(Folk.People[k]); if (load == null) continue; if (!burdens.TryGetValue(load, out var at)) burdens[load] = at = new List<Matrix4x4>(); float drop = figures == null ? 0 : (float)figures[k].Drop; at.Add(drop > 0 ? mats[k] * Matrix4x4.Translate(new Vector3(0, -drop, 0)) : mats[k]);
            }
            foreach (var b in burdens) if (b.Value.Count > 0 && wares.Moving(b.Key, out var mesh, out var with)) Draws.Instanced(mesh, 0, with, b.Value, null, ShadowCastingMode.On, true);
            return true;
        }

        // step U988: the people of the neighbouring villages (Core/Villagers)
        Figures next; readonly Matrix4x4[] nextBlobs = new Matrix4x4[Villagers.EACH * 3];
        void Next(float dt)
        {
            var v = View.Villagers; if (v == null) return; int n = 0;
            foreach (var m in v.People)
            {
                if (!m.Here) continue; next ??= new Figures(v.People.Count, false, k => v.People[k].Look); var f = m.F; var at = Body(f); next[m.K].Update(dt, f.X, f.Z, f.SitY, m.Beat, m.Stance, m.Hands); next.Hold(m.K, m.Right, m.Left, dt); next.Add(m.K, at, at, m.Cloth);
                if (m.Tool != "") Hold(m.Tool, at, next.Palm); if (m.Stance != Figure.Stance.Lie) nextBlobs[n++] = at;
            }
            if (next != null) next.Draw(); if (n > 0) Draws.Instanced(blob, 0, blobMat, nextBlobs, n, null, ShadowCastingMode.Off, false);
        }

        // step U915: the tool of whoever builds, in the hand of the one drawn last
        void Hold(string tool, Matrix4x4 at) => Hold(tool, at, figures.Palm);
        void Hold(string tool, Matrix4x4 at, Matrix4x4 palm) { if (art == null && (art = View.GetComponent<HeadlandArt>()) == null || art.Surface == null) return; var m = art.Tool(tool); if (m != null) Draws.One(m, tool == "hammer" ? palm : at * Matrix4x4.Translate(LandView.ToWorld(0, .275, .15)), art.Surface, 0); }

        // step U843: those who work at the old places, and who came to see them (Core/Restorers), with what they hold
        public List<Restorers.Man> AtOldPlaces => restorers?.Men;      // step U846: for the sounds of their work
        Restorers restorers; HeadlandArt art; static readonly Grips.At SAW_R = new Grips.At(-.035, .345, .15), SAW_L = new Grips.At(.045, .345, .13), HEAP_R = new Grips.At(-.085, .262, .135), HEAP_L = new Grips.At(.085, .262, .135);      // step U1025: the right hand is at -x, their arms were crossed
        void Restore(float dt, float t)
        {
            var old = View.Sites?.Campaign?.Places; if (old == null) return; restorers ??= new Restorers(old); restorers.Update(dt, t); if (restorers.Men.Count == 0) return; if (art == null) art = View.GetComponent<HeadlandArt>(); var land = View.Land;
            foreach (var m in restorers.Men)
            {
                double cx = old.Cell[m.Place] % land.W + .5, cz = old.Cell[m.Place] / land.W + .5, x = cx + TerraMath.Wdx(cx, cz) + m.X, z = cz + TerraMath.Wdz(cx, cz) + m.Z, y = (m.Up > 0 ? land.SampleY(cx, cz) - .012 : land.SampleY(x, z)) + m.Up;
                var at = Matrix4x4.TRS(LandView.ToWorld(x, y, z), Quaternion.AngleAxis(-(float)m.Turn * Mathf.Rad2Deg, Vector3.up), Vector3.one); bool saw = m.Tool == "saw", heap = m.Tool == "board" || m.Tool == "stone"; float push = saw ? .045f * Mathf.Sin(t * 5.5f) : 0;
                figures[m.Look].Update(dt, x, z, m.St == Figure.Stance.Sit ? m.Up : 0, m.Beat, m.St, m.Hands); figures.Hold(m.Look, saw ? new Grips.At(SAW_R.X, SAW_R.Y, SAW_R.Z + push) : heap ? HEAP_R : (Grips.At?)null, saw ? new Grips.At(SAW_L.X, SAW_L.Y, SAW_L.Z + push) : heap ? HEAP_L : (Grips.At?)null, dt); figures.Add(m.Look, at, at, m.Col);
                if (m.Tool == "" || art == null || art.Surface == null) continue; var tool = art.Tool(m.Tool); if (tool == null) continue;
                Draws.One(tool, m.Tool == "hammer" ? figures.Palm : at * Matrix4x4.Translate(LandView.ToWorld(saw ? .035 : 0, saw ? .355 : .275, saw ? .17 + push : .15)), art.Surface, 0);
            }
        }

        // updateMarks(t): a turning yellow gem over every marked cell, bobbing a little
        void DrawMarks(float t)
        {
            DrawPicked();
            DrawMarked(t);
        }

        // selRing under the resident whose panel is open (step U645)
        Mesh ring; Material ringMat; double[] ringOver; Vector3[] ringAt;
        void DrawPicked()
        {
            var f = View.Picked; var h = f == null ? View.PickedKid : null; int c = View.PickedCell; if (View.Quiet || View.Unringed) return;
            if (f == null && h == null && c >= 0 && View.Decor.Lifted < 0) { var (cx, cz) = Flora.Foot(View.Land, c); int t = View.Land.Obj[c]; Ring(cx, System.Math.Max(View.Land.Underfoot(cx, cz), LandShape.WATER), cz, View.Land.ArtRevision >= 455 && (t == Flora.T_TREE || t == Flora.T_ORCHARD) ? .3f : .42f); return; }   // step U722
            if (f == null && (h == null || !h.Shown)) return;
            double x, y, z; float size = f != null ? .26f : .2f;
            if (f != null) { Folk.Drawn(f, out x, out _, out z); y = System.Math.Max(View.Land.StandY(f.X, f.Z), f.Y - .3) + f.DY; }
            else { x = h.X + h.Wx; z = h.Z + h.Wz; y = System.Math.Min(h.Gy, h.Y); }
            Ring(x, y, z, size);
        }

        public void Ring(double x, double y, double z, float size)
        {
            if (markMat == null) return;
            if (ring == null) { ring = DecorView.Ring((float)GroundRing.INNER, (float)GroundRing.OUTER, GroundRing.N); ringMat = new Material(markMat) { enableInstancing = false }; ringOver = new double[2 * GroundRing.N + 2]; ringAt = new Vector3[ringOver.Length]; ring.MarkDynamic(); }
            GroundRing.Lay(View.Land, x, y, z, size, ringOver);      // step U874: over the slope, not through it. The world's z runs the other way, so the ring is laid from its other side
            for (int q = 0; q <= GroundRing.N; q++) { float a = q * 2 * Mathf.PI / GroundRing.N, c = Mathf.Cos(a) * size, s = Mathf.Sin(a) * size; for (int k = 0; k < 2; k++) { float r = (float)(k == 0 ? GroundRing.INNER : GroundRing.OUTER); int at = 2 * (GroundRing.N - q) + k; ringAt[at] = new Vector3(r * c, (float)ringOver[2 * q + k], -r * s); } }
            ring.vertices = ringAt; ring.RecalculateBounds();
            Draws.One(ring, Matrix4x4.Translate(LandView.ToWorld(x, y, z)), ringMat, 0, Camera.main, 0, null, ShadowCastingMode.Off, false);   // not in the photographs of the album
        }

        void DrawMarked(float t)
        {
            var land = View.Land; int n = 0;
            for (int c = 0; c < land.N && n < marks.Length; c++)
            {
                if (Folk.Mark[c] == 0) continue;
                double top = land.Obj[c] == Flora.T_TREE ? 1.55 : .75;
                double y = land.CurY[c] + top + System.Math.Sin(t * 4 + c) * .06;
                var (x, z) = Flora.Foot(land, c); marks[n++] = Matrix4x4.TRS(LandView.ToWorld(x, y, z), Quaternion.Euler(0, -t * 2 * Mathf.Rad2Deg, 0), Vector3.one);
            }
            if (n > 0) Draws.Instanced(mark, 0, markMat, marks, n, null, ShadowCastingMode.Off, false);
        }
    }
}
