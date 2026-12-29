// U444: small, non-interactive plants near existing vegetation. Never placed on paths,
// building cells, water or steep slopes. Does not alter the economy or the saved map.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;
namespace TerraMir
{
    public sealed class HabitatView : MonoBehaviour
    {
        public LandView View;
        readonly List<Matrix4x4>[] patches = { new List<Matrix4x4>(),new List<Matrix4x4>(),new List<Matrix4x4>() };
        readonly Matrix4x4[] batch = new Matrix4x4[1023];
        Mesh[] meshes, near;      // near: from close by (step U1076, Core/Groundlings)
        Material material;
        float nextCheck;
        int seenGround=-1, seenOccupancy, seenOpen=-1;
        bool placed;
        void Start()
        {
            var shader=Shader.Find("TerraMir/Smooth");
            if(shader==null) { enabled=false; return; }
            material=new Material(shader) { enableInstancing=true };
            meshes=new[] { Plant(false,false),Plant(true,false),Plant(false,true) };
            near=new Mesh[Groundlings.KINDS]; bool gamma=QualitySettings.activeColorSpace==ColorSpace.Gamma;
            for(int kind=0;kind<near.Length;kind++)
            {
                var pos=new List<double>();var nor=new List<double>();var col=new List<double>();var tri=new List<int>();Groundlings.Make(kind,pos,nor,col,tri);
                near[kind]=BuildingView.Made(meshes[kind].name+" near",pos,nor,col,tri,gamma);
            }
        }
        static float Random01(int c,int seed) => (float)TerraMath.Hash(c*.713+seed*3.1,c*.137+seed*7.7);
        void Rebuild()
        {
            foreach(var list in patches) list.Clear();
            var land=View.Land;
            for(int c=0;c<land.N;c++)
            {
                if(land.Obj[c]!=Flora.T_TREE || View.Lands.Hidden(c)) continue;
                string biome=LandSurface.BayRegion(c%land.W,c/land.W,land.ArtRevision);
                if(biome=="sand" || biome=="rock") continue;
                bool snow=biome=="snow";
                if(snow && Random01(c,21)<.65f) continue;
                int kind=snow?2:biome=="jungle"?1:0;
                int count=snow?1:3;
                for(int q=0;q<count;q++)
                {
                    float a=Random01(c,q+1)*Mathf.PI*2;
                    double x=c%land.W+.5+Mathf.Cos(a)*.55, z=c/land.W+.5+Mathf.Sin(a)*.55;
                    int i=(int)System.Math.Floor(x),j=(int)System.Math.Floor(z);
                    if(!land.Inb(i,j)) continue;
                    int cell=land.Idx(i,j);
                    if(land.Bld[cell]!=0 || land.Path[cell]!=0 || land.BridgeAt[cell]!=0 || land.StairCell[cell]!=0 || View.Lands.Hidden(cell)) continue;
                    double y=land.SampleY(x,z);
                    if(y<LandShape.WATER+.17 || System.Math.Abs(land.SampleY(x+.14,z)-land.SampleY(x-.14,z))>.10
                        || System.Math.Abs(land.SampleY(x,z+.14)-land.SampleY(x,z-.14))>.10) continue;
                    var at=LandView.ToWorld(x+TerraMath.Wdx(x,z),y-.015,z+TerraMath.Wdz(x,z));
                    float scale=.75f+Random01(c,q+30)*.5f;
                    patches[kind].Add(Matrix4x4.TRS(at,Quaternion.Euler(0,a*Mathf.Rad2Deg,0),new Vector3(scale,scale*(.8f+Random01(c,43)*.5f),scale)));
                }
            }
        }
        void LateUpdate()
        {
            if(material==null || View==null || View.Land==null) return;
            if(Time.unscaledTime>=nextCheck)
            {
                nextCheck=Time.unscaledTime+.4f;
                int occupied=17, open=0;
                for(int region=0;region<9;region++) if(View.Lands.LandOpen(region)) open|=1<<region;
                unchecked { for(int c=0;c<View.Land.N;c++) occupied=occupied*31+View.Land.Bld[c]*3+View.Land.Path[c]+(View.Land.Obj[c]==Flora.T_TREE?7919:0); }   // step U938: the plants stand round the trees; a picked bush is no reason to plant them all again
                if(!placed || seenGround!=View.GroundVersion || seenOccupancy!=occupied || seenOpen!=open)
                {
                    Rebuild(); placed=true; seenGround=View.GroundVersion; seenOccupancy=occupied; seenOpen=open;
                }
            }
            var cam=Camera.main; if(cam==null) return;
            float limit=IslandQuality.High?40:IslandQuality.Shades?34:27; Vector3 eye=cam.transform.position;
            const float NEAR=(float)Groundlings.NEAR;
            for(int kind=0;kind<patches.Length;kind++) for(int pass=0;pass<2;pass++)
            {
                int n=0;
                foreach(var matrix in patches[kind])
                {
                    Vector3 at=matrix.GetColumn(3);
                    float away=(at-eye).sqrMagnitude; if(away>limit*limit || away<NEAR*NEAR!=(pass==0)) continue;
                    // step U871: near the limit they are still low: they grow as the camera comes nearer, and do not leap out of the ground
                    float grown=Mathf.Clamp01((limit-Mathf.Sqrt(away))/(limit*.22f)); batch[n]=matrix; if(grown<1) batch[n].SetColumn(1,matrix.GetColumn(1)*Mathf.Max(.02f,grown)); n++;
                    if(n==batch.Length) { Draw(pass==0?near[kind]:meshes[kind],n); n=0; }
                }
                if(n>0) Draw(pass==0?near[kind]:meshes[kind],n);
            }
        }
        void Draw(Mesh mesh,int n) => Draws.Instanced(mesh,0,material,batch,n,null,ShadowCastingMode.Off,true);
        static Mesh Plant(bool fern,bool winter)
        {
            var v=new List<Vector3>();var col=new List<Color>();var tri=new List<int>();var normals=new List<Vector3>();
            Color bottom=(winter?new Color(.44f,.48f,.38f):fern?new Color(.25f,.48f,.31f):new Color(.39f,.57f,.25f)).linear;
            Color tip=(winter?new Color(.79f,.84f,.79f):fern?new Color(.48f,.68f,.39f):new Color(.68f,.77f,.40f)).linear;
            void Leaf(Vector3 a,Vector3 b,Vector3 c)
            {
                int t=v.Count;v.Add(a);v.Add(b);v.Add(c);col.Add(bottom);col.Add(bottom);col.Add(tip);
                normals.Add(Vector3.up);normals.Add(Vector3.up);normals.Add(Vector3.up);
                tri.AddRange(new[]{t,t+1,t+2,t+2,t+1,t});
            }
            for(int k=0;k<(fern?7:9);k++)
            {
                float angle=k*2.39996f;var dir=new Vector3(Mathf.Cos(angle),0,Mathf.Sin(angle));
                var side=new Vector3(-dir.z,0,dir.x);float h=winter?.085f:.16f+(k%3)*.035f;
                var end=dir*(fern?.22f:.11f)+Vector3.up*h;
                Leaf(-side*.012f,side*.012f,end);
                if(fern) for(int j=1;j<=4;j++)
                {
                    Vector3 centre=end*(j/5f);float width=.055f*(1-j/6f);
                    Leaf(centre-dir*.022f,centre+dir*.025f,centre+side*width-dir*.025f);
                    Leaf(centre-dir*.022f,centre+dir*.025f,centre-side*width-dir*.025f);
                }
            }
            var mesh=new Mesh { name=winter?"Alpine plants":fern?"Forest ferns":"Meadow tufts" };
            mesh.SetVertices(v);mesh.SetColors(col);mesh.SetNormals(normals);mesh.SetTriangles(tri,0);mesh.RecalculateBounds();return mesh;
        }
        void OnDestroy()
        {
            if(material!=null) Destroy(material);
            if(meshes!=null) foreach(var mesh in meshes) if(mesh!=null) Destroy(mesh);
            if(near!=null) foreach(var mesh in near) if(mesh!=null) Destroy(mesh);
        }
    }
}
