# prof.py: HenView with a clock round each call of its Update -> HenProf.cs
import re, os
T = os.path.dirname(os.path.abspath(__file__))
p=''+T+'/../../TerraMir/Assets/TerraMir/Runtime/HenView.cs'; L=open(p).read().split('\n'); i=next(k for k,l in enumerate(L) if l=='        void Update()'); j=next(k for k in range(i,len(L)) if L[k]=='        }')
for k in range(i,j):
    m=re.match(r'^            (\w+)\(\);(.*)$',L[k])
    if m: L[k]='            Prof.Go("%s", %s);%s'%(m[1],m[1],m[2])
s='\n'.join(L).replace('View.Scenes[q].Update','View.Scenes[q].Update')
open(''+T+'/HenProf.cs','w').write(s)
s=open(''+T+'/HenProf.cs').read(); a='                scene.Update('; n=s.count(a); print(n)
s=re.sub(r'^(                )scene\.Update\((.*?)\);',r'\1{ var sc_ = scene; Prof.Go(sc_.GetType().Name + "*", () => sc_.Update(\2)); }',s,flags=re.M); open(''+T+'/HenProf.cs','w').write(s)
