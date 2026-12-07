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
        int visibility=-1, ground=-1, sites=-1, props=-1, bridges=-1, stairs=-1; float next;
        void Start() { art=GetComponent<HeadlandArt>(); view=GetComponent<LandView>(); }
        void Update()
        {
            if (art==null || art.Surface==null || view==null || view.Sites==null) return;
            var land=view.Land;
            int open = view.Lands.VisibilityMask();
            if (Time.unscaledTime>=next && (visibility!=open || ground!=view.GroundVersion || sites!=view.Sites.Version ||
                props!=land.ObjVersion || bridges!=land.BridgeVersion || stairs!=land.StairVersion))
            {
                visibility=open;
                next=Time.unscaledTime+.22f;
                ground=view.GroundVersion; sites=view.Sites.Version; props=land.ObjVersion; bridges=land.BridgeVersion; stairs=land.StairVersion;
                foreach(var batch in batches.Values) batch.Clear();
                foreach(var item in HeadlandPlanting.Sample(land,view.Lands))
                {
                    if(!batches.TryGetValue(item.Kind,out var batch)) batches[item.Kind]=batch=new List<Matrix4x4>();
                    batch.Add(Matrix4x4.TRS(LandView.ToWorld(item.X,item.Y,item.Z),
                        Quaternion.Euler(0,-(float)item.Turn*Mathf.Rad2Deg,0),Vector3.one*(float)item.Size));
                }
                if(view.Sites.Campaign.FestivalHeld && view.Sites.Hall!=null)
                {
                    if(!batches.TryGetValue("islandFlags",out var flags))batches["islandFlags"]=flags=new List<Matrix4x4>();
                    var hall=view.Sites.Hall;double x=hall.I+1,z=hall.J+1.84;
                    flags.Add(Matrix4x4.TRS(LandView.ToWorld(x+Core.TerraMath.Wdx(x,z),land.SampleY(x,z),z+Core.TerraMath.Wdz(x,z)),Quaternion.identity,Vector3.one));
                }
            }
            foreach(var pair in batches)
            {
                if(pair.Value.Count==0 || !art.Meshes.TryGetValue(pair.Key,out Mesh mesh)) continue;
                if(SystemInfo.supportsInstancing) Graphics.DrawMeshInstanced(mesh,0,art.Surface,pair.Value,null,ShadowCastingMode.On,true);
                else foreach(var matrix in pair.Value) Graphics.DrawMesh(mesh,matrix,art.Surface,0);
            }
        }
    }
}
