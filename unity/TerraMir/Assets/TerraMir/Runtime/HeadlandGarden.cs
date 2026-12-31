using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class HeadlandGarden : MonoBehaviour
    {
        readonly Dictionary<string,List<Matrix4x4>> batches = new Dictionary<string,List<Matrix4x4>>();
        HeadlandArt art; LandView view;
        // step U841: the old places of the archipelago that can be seen; how high each is, and where it shines in the evening, how far and how bright
        readonly List<(int k, Matrix4x4 m)> places = new List<(int k, Matrix4x4 m)>(); static readonly float[] HIGH = { 1.1f, 1.8f, 2.0f, 2.6f, 1.9f, .9f, 1.6f }; static readonly double[,] SHINE = { { .55, 3.0, 1.0 }, { .75, 2.4, .7 }, { .7, 2.4, .8 }, { .8, 2.8, .9 }, { 1.45, 4.6, 1.15 }, { .5, 2.4, .7 }, { .9, 2.4, .7 } };
        int visibility=-1, ground=-1, sites=-1, props=-1, taken=-1, bridges=-1, stairs=-1, brook=-1; float next; bool replant;
        readonly List<Matrix4x4> arches = new List<Matrix4x4>();      // step U939: the arch of the old garden
        // step U683: the plants and rocks as drawn, for ViewLine
        public int Placed { get; private set; }
        public void Into(ViewLine sight)
        {
            foreach (var pair in batches)
            {
                if (!Model(pair.Key, out Mesh mesh, out _)) continue;
                var b = mesh.bounds; bool low = b.max.y < 1; float r = (b.extents.x + b.extents.z) * .5f * .9f;
                foreach (var m in pair.Value)
                {
                    Vector3 at = m.MultiplyPoint3x4(new Vector3(b.center.x, 0, b.center.z)); float size = ((Vector3)m.GetColumn(1)).magnitude;
                    sight.Add(at.x, -at.z, r * size, at.y + (low || pair.Key == "bluff" ? 0 : b.max.y * .33f * size), at.y + b.max.y * size);
                    if (pair.Key != "islandFlags") sight.Plant(at.x, -at.z, r * size);
                }
            }
            foreach (var (k, m) in places) { Vector3 at = m.GetColumn(3); sight.Add(at.x, -at.z, .9f, at.y, at.y + HIGH[k]); sight.Plant(at.x, -at.z, 1.2f); }
            foreach (var m in arches) { Vector3 at = m.GetColumn(3); sight.Add(at.x, -at.z, .45f, at.y, at.y + 1.1f); sight.Plant(at.x, -at.z, .5f); }
        }

        // step U686: the cells nobody walks through when there is a way round
        public void Fill(bool[] solid, LandShape land)
        {
            System.Array.Clear(solid, 0, solid.Length);
            foreach (var pair in batches)
            {
                if (pair.Key == "islandFlags" || !Model(pair.Key, out Mesh mesh, out _)) continue;
                var b = mesh.bounds; bool trunk = b.max.y > 1 && pair.Key != "bluff" && pair.Key != "stars" && pair.Key != "tide"; float r = trunk ? .2f : (b.extents.x + b.extents.z) * .5f * .9f;
                foreach (var m in pair.Value)
                {
                    Vector3 at = m.MultiplyPoint3x4(trunk ? Vector3.zero : new Vector3(b.center.x, 0, b.center.z));
                    ViewLine.Cells(land, at.x, -at.z, r * ((Vector3)m.GetColumn(1)).magnitude, solid);
                }
            }
            foreach (var (_, m) in places) { Vector3 at = m.GetColumn(3); ViewLine.Cells(land, at.x, -at.z, 1.15f, solid); } foreach (var m in arches) { Vector3 at = m.GetColumn(3); ViewLine.Cells(land, at.x, -at.z, .2f, solid); }
        }

        // step U792: what shines here in the evening (Core/Lamplight): the lanterns between the banners, the lamps of a monument that was studied
        public void Lights(List<(double x, double y, double z, double far, double power)> to)
        {
            to.Clear(); if (view == null || view.Sites == null) return; void At(Matrix4x4 m, float dx, float up, double far, double power) { var p = m.MultiplyPoint3x4(new Vector3(dx, up, 0)); to.Add((p.x, p.y, -p.z, far, power)); }
            if (batches.TryGetValue("islandFlags", out var flags)) foreach (var m in flags) for (int k = -1; k <= 1; k++) At(m, k * .6f, 1.25f, 2.1, .25);
            for (int k = 0; k < IslandCampaign.Wonders.Length; k++) if (view.Sites.Campaign.Known(k) && batches.TryGetValue(IslandCampaign.Wonders[k].Key, out var place)) foreach (var m in place) At(m, 0, .75f, 2.6, .85);
            foreach (var (k, m) in places) if (view.Sites.Campaign.Places.Stage[k] >= Mysteries.READY) At(m, 0, (float)SHINE[k, 0], SHINE[k, 1], SHINE[k, 2]);
        }

        // step U987: what a detail is drawn with: the garden's own models, or a decoration of the catalogue in a yard of the neighbours (Core/Homesteads)
        DecorView things;
        SiteView Houses => houses != null ? houses : houses = GetComponent<SiteView>();      // step U1064 (Core/Hamlets): the neighbours' houses take shape beside the game (Runtime/Making)
        bool Model(string kind, out Mesh mesh, out Material with)
        {
            if (!Homesteads.Is(kind, out int t)) { with = null; if (!art.Meshes.TryGetValue(kind, out mesh)) return false; if (Hamlets.Of(kind) != null && Houses != null) Houses.Ready("bld_" + kind); return true; }
            mesh = null; with = null; return (things != null || (things = GetComponent<DecorView>()) != null) && things.Show(t, out mesh, out with);
        }
        // step U1084: the shelter and the gate of the snowy lands carry snow as the houses round them do (their stones have it from the shader)
        Mesh Snowed(int place, Mesh mesh) => mesh != null && Houses != null && Snowcaps.Lies(view.Land, (int)Mysteries.LIST[place].X, (int)Mysteries.LIST[place].Z) ? houses.Capped(mesh, Snowcaps.BELOW, true) : mesh;
        Mesh Capped(Mesh mesh) => Houses != null ? houses.Capped(mesh, Snowcaps.SMALL) : mesh;

        // the tops of the neighbours' chimneys that can be seen (Core/Chimneys)
        readonly List<double[]> flues = new List<double[]>(); readonly Dictionary<string, double[]> flue = new Dictionary<string, double[]>();
        public List<double[]> Flues()
        {
            flues.Clear(); foreach (var pair in batches)
            {
                if (pair.Value.Count == 0 || Homesteads.Village(pair.Key) == "" || !art.Meshes.TryGetValue(pair.Key, out var mesh)) continue;
                if (!flue.TryGetValue(pair.Key, out var o)) flue[pair.Key] = o = mesh.isReadable ? new OwnHouse(pair.Key, SiteView.Corners(Sheet.Of(mesh)), new float[0]).Flue : null; if (o == null) continue;
                foreach (var m in pair.Value) { var p = m.MultiplyPoint3x4(new Vector3((float)o[0], (float)o[1], -(float)o[2])); flues.Add(new double[] { p.x, p.y, -p.z }); }
            }
            return flues;
        }

        SiteView houses; readonly List<Scree.Stone> heap=new List<Scree.Stone>(); Scree scree;
        readonly List<Matrix4x4> warm=new List<Matrix4x4>(),cold=new List<Matrix4x4>();
        bool Cold(Matrix4x4 m) { Vector3 at=m.GetColumn(3); Core.TerraMath.Unwarp(at.x,-at.z,out double x,out double z); int i=(int)System.Math.Floor(x),j=(int)System.Math.Floor(z); return view.Land.Inb(i,j) && view.Land.Cold(view.Land.Idx(i,j)); }
        void Start() { art=GetComponent<HeadlandArt>(); view=GetComponent<LandView>(); }
        void Update()
        {
            if (art==null || art.Surface==null || view==null || view.Sites==null) return;
            var land=view.Land;
            int open = view.Lands.VisibilityMask();
            // step U938: something stands or is gone; only if it is on a cell of the garden the garden is planted anew (it took the longest of all that followed a single picked berry)
            if (props!=land.ObjVersion) { props=land.ObjVersion; int now=HeadlandPlanting.Taken(land); if (now!=taken) { taken=now; replant=true; } }
            if (Time.unscaledTime>=next && (replant || scree!=land.Scree || visibility!=open || ground!=view.GroundVersion || sites!=view.Sites.Version ||
                bridges!=land.BridgeVersion || stairs!=land.StairVersion || brook!=(view.Brook?.MeshV ?? 0)))
            {
                visibility=open; replant=false; scree=land.Scree;
                next=Time.unscaledTime+.22f;
                ground=view.GroundVersion; sites=view.Sites.Version; bridges=land.BridgeVersion; stairs=land.StairVersion; brook=view.Brook?.MeshV ?? 0;
                Placed++; foreach(var batch in batches.Values) batch.Clear(); heap.Clear();
                bool[] yards=new bool[land.N]; foreach(var item in HeadlandPlanting.Sample(land,view.Lands,yards))
                {
                    if(Shrubs.InBrook(item.Kind,item.X,item.Z,item.Size,view.Brook?.Pts)) continue;   // step U774
                    if(!batches.TryGetValue(item.Kind,out var batch)) batches[item.Kind]=batch=new List<Matrix4x4>();
                    if(land.Scree!=null && land.Scree.Knows(item.Kind))      // step U970; U1108: a heap of stones lies as the ground does
                    {
                        var st=new Scree.Stone {Kind=item.Kind,X=item.X,Y=item.Y,Z=item.Z,Rot=item.Turn,Size=item.Size}; if(land.ArtRevision>=455) st=land.Scree.Lying(-1-heap.Count,st); heap.Add(st);
                        batch.Add(FloraView.Slanted(LandView.ToWorld(st.X,st.Y,st.Z),st.Rot,st.Size,st.A,st.B)); continue;
                    }
                    batch.Add(Matrix4x4.TRS(LandView.ToWorld(item.X,item.Y,item.Z),
                        Quaternion.Euler(0,-(float)item.Turn*Mathf.Rad2Deg,0),Vector3.one*(float)item.Size));
                }
                if(land.ArtRevision>=455) land.Yards=yards; land.Scree?.Lay(1,heap);
                arches.Clear(); foreach (int c in Monuments.Arches(land)) if (!view.Lands.Hidden(c)) { double x = c % land.W + .5, z = c / land.W + .5; arches.Add(Matrix4x4.TRS(LandView.ToWorld(x + Core.TerraMath.Wdx(x, z), land.SampleY(x, z) - .012, z + Core.TerraMath.Wdz(x, z)), Quaternion.Euler(0, -(float)Monuments.ARCH_TURN * Mathf.Rad2Deg, 0), Vector3.one)); }
                places.Clear(); var old = view.Sites.Campaign.Places; for (int k = 0; old != null && k < Mysteries.LIST.Length; k++) if (old.Open(k)) { double x = old.Cell[k] % land.W + .5, z = old.Cell[k] / land.W + .5; places.Add((k, Matrix4x4.TRS(LandView.ToWorld(x + Core.TerraMath.Wdx(x, z), land.SampleY(x, z) - .012, z + Core.TerraMath.Wdz(x, z)), Quaternion.identity, Vector3.one))); }
                if(view.Sites.Campaign.FestivalHeld && view.Sites.Hall!=null)
                {
                    if(!batches.TryGetValue("islandFlags",out var flags))batches["islandFlags"]=flags=new List<Matrix4x4>();
                    var hall=view.Sites.Hall;double x=hall.I+1,z=hall.J+1.84;
                    flags.Add(Matrix4x4.TRS(LandView.ToWorld(x+Core.TerraMath.Wdx(x,z),land.SampleY(x,z),z+Core.TerraMath.Wdz(x,z)),Quaternion.identity,Vector3.one));
                }
            }
            foreach (var (k, m) in places)      // step U841: as it was found, with the residents' things while they work there, as it stands again
            {
                int stage = view.Sites.Campaign.Places.Stage[k]; bool again = stage >= Mysteries.READY; void Draw(Mesh mesh, Material of) { if (mesh != null) Draws.One(mesh, m, of, 0); }
                Draw(art.Relic(k, Monuments.Of.Stone), art.Carved); Draw(art.Relic(k, again ? Monuments.Of.Raised : Monuments.Of.Fallen), art.Carved); Draw(Snowed(k, art.Relic(k, again ? Monuments.Of.Restored : Monuments.Of.Wild)), art.Surface); if (stage == Mysteries.WORK) Draw(art.Camp(), art.Surface);
            }
            foreach (var m in arches) { var stone = art.Arch(true); if (stone != null) Draws.One(stone, m, art.Carved, 0); var roses = art.Arch(false); if (roses != null) Draws.One(roses, m, art.Surface, 0); }
            foreach(var pair in batches)
            {
                if(pair.Value.Count==0 || !Model(pair.Key,out Mesh mesh,out var with)) continue;
                if(art.Studied.TryGetValue(pair.Key,out var more))      // step U790: a monument, and what its study brought back
                {
                    int at=System.Array.FindIndex(IslandCampaign.Wonders,w=>w.Key==pair.Key),from=view.Sites.Campaign.Known(at)?2:0;
                    foreach(var matrix in pair.Value){Draws.One(mesh,matrix,art.Carved,0);for(int k=0;k<2;k++)if(more[from+k]!=null)Draws.One(more[from+k],matrix,k==0?art.Carved:art.Surface,0);}
                    continue;
                }
                if(pair.Key=="islandFlags" && Houses!=null && view.Sites.Hall!=null && houses.Standing(view.Sites.Hall) is float stands && stands<.999f)      // step U1193: the masts before the hall stood before the lens of who looks into it
                {
                    if(stands>.02f) foreach(var matrix in pair.Value) { var low=matrix*Matrix4x4.Scale(new Vector3(stands,stands,stands)); Draws.One(mesh,low,art.Of(pair.Key),0); if(art.Banners!=null) Draws.One(art.Banners,low,art.Cloth,0); } continue;
                }
                if(pair.Key=="islandFlags" && art.Banners!=null) foreach(var matrix in pair.Value) Draws.One(art.Banners,matrix,art.Cloth,0);      // step U791
                if(pair.Key.StartsWith("snow_") && Houses!=null) mesh=houses.Capped(mesh);      // step U962
                if(with!=null)      // step U987: a thing in a yard; what stands in the snow carries some
                {
                    warm.Clear(); cold.Clear(); Homesteads.Is(pair.Key,out int t); foreach(var m in pair.Value) (Snowcaps.Carries(t) && Cold(m) ? cold : warm).Add(m);
                    if(warm.Count>0) Draws.Instanced(mesh,0,with,warm,null,ShadowCastingMode.On,true); if(cold.Count>0) Draws.Instanced(Capped(mesh),0,with,cold,null,ShadowCastingMode.On,true); continue;
                }
                if(SystemInfo.supportsInstancing) Draws.Instanced(mesh,0,art.Of(pair.Key),pair.Value,null,ShadowCastingMode.On,true);
                else foreach(var matrix in pair.Value) Draws.One(mesh,matrix,art.Of(pair.Key),0);
            }
        }
    }
}
