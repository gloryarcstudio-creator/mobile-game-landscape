from pathlib import Path
import json
r=Path('TerraMir-U452/Assets/TerraMir')
p=r/'Runtime/LandView.cs';s=p.read_text();s=s.replace('(float)weights[3],1)','(float)weights[3],(float)weights[0])')
for a,b in [('HeadlandGrass','LivingGrass'),('HeadlandRock','LivingRock'),('HeadlandSeabed','LivingSand')]:s=s.replace('Textures/'+a,'Textures/'+b)
s=s.replace('landMat.SetTexture("_Grass",','landMat.SetTexture("_Snow", Resources.Load<Texture2D>("TerraMir/Textures/LivingSnow"));\n            landMat.SetTexture("_Grass",')
s=s.replace('U451','U452');p.write_text(s)
p=r/'Editor/TerraMirTextures.cs';s=p.read_text().replace('GetVersion() => 3','GetVersion() => 4');needle='            if (name.StartsWith("Headland")'
i=s.index(needle);s=s[:i]+'''            if (name.StartsWith("Living"))
            {
                var ti = (TextureImporter)assetImporter;
                ti.textureType = TextureImporterType.Default;
                ti.sRGBTexture = true;
                ti.mipmapEnabled = true;
                ti.filterMode = FilterMode.Trilinear;
                ti.wrapMode = TextureWrapMode.Repeat;
                ti.anisoLevel = 4;
                ti.maxTextureSize = 1024;
                ti.alphaSource = TextureImporterAlphaSource.None;
                ti.textureCompression = TextureImporterCompression.CompressedHQ;
                return;
            }
'''+s[i:];p.write_text(s)
p=r/'Core/LandShape.cs';s=p.read_text();needle='                double profile = Lerp(phase, shelf, .94 - marine * .42);';s=s.replace(needle,'''                if (ArtRevision >= 452)
                {
                    // A shared bevel on all islands, widened on taller cuts to avoid single-triangle cliffs.
                    double halfWidth = .21 + .10 * SStep(.6, 1.8, grade);
                    shelf = SStep(.5 - halfWidth, .5 + halfWidth, phase);
                }
'''+needle)
# Residual contour must taper to zero at the patch boundary to prevent geometric discontinuity.
s=s.replace('q+=residual*(1-SStep(.02,.65,changed));','''double border = ArtRevision >= 452 ? (1-SStep(23,25,x))*(1-SStep(27,29,z)) : 1;
                q+=residual*(1-SStep(.02,.65,changed))*border;''');p.write_text(s)
p=r/'Resources/TerraMir/world-u449.json';d=json.loads(p.read_text());d['artRevision']=452;p.write_text(json.dumps(d,separators=(',',':')))
p=r/'Editor/ArtReview445.cs';p.write_text(p.read_text().replace('U451','U452'))
p=r/'Resources/TerraMir/Shaders/Foliage.shader';s=p.read_text().replace('clip(leaves.a - .40);','clip(leaves.a - .40);').replace('o.Emission = c * .17;','o.Emission = c * .09;').replace('o.Gloss = IN.sprig.z > 1.5 ? 1 : (IN.face < 0 ? -1 : 1);','o.Gloss = IN.face < 0 ? -1 : 1;');p.write_text(s)
