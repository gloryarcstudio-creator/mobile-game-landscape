import numpy as np,sys
from PIL import Image
R=48000
def spec(f,t0,t1,W=1100,H=420,fmax=8000):
    a=np.fromfile(f,'<f4').reshape(-1,2).mean(1)[int(t0*R):int(t1*R)]; N=4096; hop=max(1,(len(a)-N)//W); w=np.hanning(N)
    X=np.array([np.abs(np.fft.rfft(a[i*hop:i*hop+N]*w)) for i in range(W)]).T; fr=np.fft.rfftfreq(N,1/R); y=np.geomspace(60,fmax,H)[::-1]; idx=np.clip(np.searchsorted(fr,y),0,len(fr)-1)
    D=20*np.log10(X[idx]+1e-6); D=np.clip((D+45)/75,0,1); im=np.zeros((H,W,3),np.uint8); im[...,0]=(255*np.clip(D*1.6-.5,0,1)); im[...,1]=(255*np.clip(D*1.5-.2,0,1)*.9); im[...,2]=(255*np.clip(D*2,0,1)*(1-.5*D)); return Image.fromarray(im)
rows=[spec(a.split('@')[0],*map(float,a.split('@')[1].split('-'))) for a in sys.argv[2:]]
o=Image.new('RGB',(rows[0].width,sum(r.height+6 for r in rows)),(255,255,255)); y=0
for r in rows: o.paste(r,(0,y)); y+=r.height+6
o.save(sys.argv[1],quality=88)
