from pathlib import Path
import json, hashlib, re
import numpy as np
from PIL import Image
from tree_sitter import Language,Parser
import tree_sitter_c_sharp
r=Path('TerraMir-U452'); parser=Parser(Language(tree_sitter_c_sharp.language()))
files=list(r.rglob('*.cs'));errors=[str(p) for p in files if parser.parse(p.read_bytes()).root_node.has_error]
assert not errors,errors
w=json.loads((r/'Assets/TerraMir/Resources/TerraMir/world-u449.json').read_text());W,H=w['w'],w['h'];N=W*H
assert w['artRevision']==452
for k in ['heights','baseH','protectedCells']:assert len(w[k])==N
assert len(w['headlandResidual'])==101*117
tex=r/'Assets/TerraMir/Resources/TerraMir/Textures';stats={}
for name in ['LivingGrass','LivingRock','LivingSand','LivingSnow']:
 a=np.asarray(Image.open(tex/(name+'.png'))).astype(float)
 edge=max(abs(a[0]-a[-1]).max(),abs(a[:,0]-a[:,-1]).max());assert edge==0
 stats[name]={'size':list(a.shape[:2]),'edge_error':edge,'sha256':hashlib.sha256((tex/(name+'.png')).read_bytes()).hexdigest()}
# Numeric reconstruction of the new terrain sampling; this is not execution in Unity.
cur=np.asarray(w['heights'],dtype=np.float32).reshape(H,W)*np.float32(.6);initial=np.asarray(w['baseH']).reshape(H,W);rk=np.asarray(w['rock']).reshape(H,W);res=np.asarray(w['headlandResidual']).reshape(117,101)
def ss(a,b,v):
 t=np.clip((v-a)/(b-a),0,1);return t*t*(3-2*t)
def cell(v,i,j):return v[np.clip(j,0,H-1),np.clip(i,0,W-1)]
def lerp(a,b,t):return a+(b-a)*t
def smooth(v,x,z):
 i=np.floor(x).astype(int);j=np.floor(z).astype(int);fx=x-i;fz=z-j
 l=.5*(1-fx)**2;r=.5*fx**2;t=.5*(1-fz)**2;b=.5*fz**2
 def row(jj):return l*cell(v,i-1,jj)+(1-l-r)*cell(v,i,jj)+r*cell(v,i+1,jj)
 return t*row(j-1)+(1-t-b)*row(j)+b*row(j+1)
def sample(x,z):
 x=np.asarray(x);z=np.asarray(z);iu=np.floor(x-.5).astype(int);jv=np.floor(z-.5).astype(int);tx=x-.5-iu;tz=z-.5-jv
 a,b,c,d=[cell(cur,iu+dx,jv+dz) for dx,dz in [(0,0),(1,0),(0,1),(1,1)]]
 raw=lerp(lerp(a,b,tx),lerp(c,d,tx),tz);q=smooth(cur,x,z)/.6
 inside=(x>=0)&(x<25)&(z>=0)&(z<29)
 sx=np.clip(x*4,0,99.99999);sz=np.clip(z*4,0,115.99999);col=sx.astype(int);row=sz.astype(int)
 residual=lerp(lerp(res[row,col],res[row,col+1],sx-col),lerp(res[row+1,col],res[row+1,col+1],sx-col),sz-row)
 change=smooth(abs(cur/.6-initial),x,z)
 q=q+inside*residual*(1-ss(.02,.65,change))*(1-ss(23,25,x))*(1-ss(27,29,z))
 whole=np.floor(q);phase=q-whole;grade=np.maximum.reduce([a,b,c,d])-np.minimum.reduce([a,b,c,d]);half=.21+.10*ss(.6,1.8,grade)
 marine=1-ss(.75,1.05,raw);y=(whole+lerp(phase,ss(.5-half,.5+half,phase),.94-marine*.42))*.6
 depth=.93-y;y=np.where(y>=.93,y,.93-depth*(.88+.56*depth/3.33))
 rr=lerp(lerp(cell(rk,iu,jv),cell(rk,iu+1,jv),tx),lerp(cell(rk,iu,jv+1),cell(rk,iu+1,jv+1),tx),tz)
 return y+rr*(.025+.012*np.sin(x*.7+z*.5))
z=np.linspace(1,28.9,1000);x=np.full_like(z,25.);e1=float(abs(sample(x-1e-5,z)-sample(x+1e-5,z)).max())
x=np.linspace(1,24.9,1000);z=np.full_like(x,29.);e2=float(abs(sample(x,z-1e-5)-sample(x,z+1e-5)).max());assert max(e1,e2)<.001
x,z=np.meshgrid(np.linspace(.1,W-.1,400),np.linspace(.1,H-.1,600));out=sample(x,z);assert np.isfinite(out).all()
report={'csharp_syntax_files':len(files),'syntax_errors':errors,'textures':stats,'terrain_numeric_samples':out.size,'boundary_height_difference':[e1,e2],'unity_editor_run':False,'shader_compilation':False,'android_fps_measured':False,'nunit_tests_run':False}
(r/'Notes/U452-validation.json').write_text(json.dumps(report,indent=2));print(json.dumps(report,indent=2))
