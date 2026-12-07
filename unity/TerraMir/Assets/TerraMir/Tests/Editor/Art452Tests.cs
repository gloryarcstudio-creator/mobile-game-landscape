using NUnit.Framework;
using UnityEngine;
using TerraMir.Core;
namespace TerraMir.Tests
{
    public class Art452Tests
    {
        [Test] public void AllTerrainMaterialsArePresent()
        {
            foreach(var name in new[]{"LivingGrass","LivingRock","LivingSand","LivingSnow"})
            {
                var t=Resources.Load<Texture2D>("TerraMir/Textures/"+name);
                Assert.IsNotNull(t,name); Assert.AreEqual(TextureWrapMode.Repeat,t.wrapMode,name);
                Assert.Greater(t.mipmapCount,1,name);
            }
        }
        [Test] public void StartupDetailJoinsTheRestOfTheIslandContinuously()
        {
            var data=JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u449").text);
            var land=LandShape.FromWorld(data);
            Assert.AreEqual(452,land.ArtRevision);
            for(double z=1;z<29;z+=.23)
                Assert.Less(System.Math.Abs(land.SampleY(25-1e-5,z)-land.SampleY(25+1e-5,z)),.001);
            for(double x=1;x<25;x+=.23)
                Assert.Less(System.Math.Abs(land.SampleY(x,29-1e-5)-land.SampleY(x,29+1e-5)),.001);
        }
        [Test] public void FastDragHasNoHolesAndCancelRestoresTargets()
        {
            var land=new LandShape(20,20){ArtRevision=452};
            for(int c=0;c<land.N;c++) land.SetLevel(c,3);
            var lands=new Lands(land);for(int c=0;c<land.N;c++) lands.BaseH[c]=3;
            var surface=new LandSurface(land);
            var works=new Earthworks(land,lands,surface){Mode=EarthMode.Raise,Stone=100};
            works.SaveCheckpoint();works.BeginStroke(land.Idx(3,5));works.MoveStroke(12,5,100);
            Assert.IsNotNull(works.Op);
            for(int x=3;x<=12;x++) Assert.IsTrue(works.Op.Cells.ContainsKey(land.Idx(x,5)));
            works.Rollback();Assert.IsNull(works.Op);Assert.AreEqual(100,works.Stone);
            for(int x=3;x<=12;x++) Assert.AreEqual(1.8,land.TgtY[land.Idx(x,5)],1e-5);
        }
    }
}
