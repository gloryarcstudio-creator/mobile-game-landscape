from pathlib import Path
r=Path('TerraMir-U452/Assets/TerraMir')
p=r/'Editor/TerraMirTextures.cs';s=p.read_text();a=s.index('            if (name.StartsWith("Living"))');b=s.index('            if (name.StartsWith("Headland")');s=s[:a]+s[a:b].replace('var ti =','var living =').replace('ti.','living.')+s[b:];p.write_text(s)
p=r/'Core/LandShape.cs';s=p.read_text();needle='        public double SampleY(double x, double z) => SampleY(x, z, out _);';s=s.replace(needle,'''        // Use the same B-spline footprint as the height field when releasing the sculpted startup detail.
        double SmoothChange452(double x, double z)
        {
            int i=(int)Math.Floor(x),j=(int)Math.Floor(z);
            double fx=x-i,fz=z-j;
            double l=.5*(1-fx)*(1-fx),r=.5*fx*fx,t=.5*(1-fz)*(1-fz),b=.5*fz*fz;
            double Change(int ix,int iz) { int c=Clamp(iz,0,H-1)*W+Clamp(ix,0,W-1); return Math.Abs(CurY[c]/STEP-initialLevels[c]); }
            double Row(int iz) => l*Change(i-1,iz)+(1-l-r)*Change(i,iz)+r*Change(i+1,iz);
            return t*Row(j-1)+(1-t-b)*Row(j)+b*Row(j+1);
        }

'''+needle);s=s.replace('double border = ArtRevision >= 452 ?', 'if (ArtRevision >= 452) changed=SmoothChange452(x,z);\n                double border = ArtRevision >= 452 ?');p.write_text(s)
p=r/'Resources/TerraMir/Shaders/Water.shader';s=p.read_text().replace('= 1.65','= 2.45');p.write_text(s)
p=r/'Resources/TerraMir/Shaders/CoastalWater.cginc';s=p.read_text().replace('foam*.92','foam*.52').replace('foam*.73','foam*.48').replace('sea += float3(.083,.138,.101)*sandLight','sea += float3(.055,.090,.073)*sandLight');p.write_text(s)
