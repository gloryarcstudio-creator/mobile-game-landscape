from pathlib import Path
from PIL import Image,ImageDraw
import numpy as np,json
root=Path('TerraMir-U452'); tex=root/'Assets/TerraMir/Resources/TerraMir/Textures'
report={}
for name,out in [('grass','LivingGrass'),('rock','LivingRock'),('sand','LivingSand'),('snow','LivingSnow')]:
 a=np.asarray(Image.open('design-u452/'+name+'.png').convert('RGB'),dtype=float)/255
 # Periodic-plus-smooth decomposition removes boundary illumination mismatch without mirrored motifs.
 h,w,c=a.shape; v=np.zeros_like(a);v[0]=a[-1]-a[0];v[-1]=-v[0];v[:,0]+=a[:,-1]-a[:,0];v[:,-1]-=a[:,-1]-a[:,0]
 den=2*np.cos(2*np.pi*np.arange(h)/h)[:,None]+2*np.cos(2*np.pi*np.arange(w)/w)[None,:]-4;den[0,0]=1
 smooth=np.fft.fft2(v,axes=(0,1))/den[:,:,None];smooth[0,0]=0
 a-=np.fft.ifft2(smooth,axes=(0,1)).real
 mean=a.mean((0,1)); a=mean+(a-mean)*(.72 if name=='sand' else .86)
 # Enforce shared edge texels for repeat sampling, preserving interior microdetail.
 for axis in (0,1):
  b=np.moveaxis(a,axis,0); edge=(b[0]+b[-1])*.5
  d0=edge-b[0].copy();d1=edge-b[-1].copy()
  for k in range(12):
   t=(1-k/12)**2;b[k]+=d0*t;b[-1-k]+=d1*t
 a=np.uint8(np.clip(a,0,1)*255+.5); Image.fromarray(a).save(tex/(out+'.png'))
 report[name]={'size':[w,h],'edge_max':int(max(abs(a[0].astype(int)-a[-1]).max(),abs(a[:,0].astype(int)-a[:,-1]).max()))}
Path('design-u452/texture-check.json').write_text(json.dumps(report,indent=2))
