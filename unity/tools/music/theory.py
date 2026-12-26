import re,sys
src=open(''+__import__('os').path.dirname(__import__('os').path.abspath(__file__))+'/../../TerraMir/Assets/TerraMir/Core/Songbook.cs').read()
N={'C':0,'D':2,'E':4,'F':5,'G':7,'A':9,'B':11}; Q={'':[0,4,7],'m':[0,3,7],'7':[0,4,7,10],'maj7':[0,4,7,11],'m7':[0,3,7,10],'6':[0,4,7,9],'add9':[0,2,4,7]}
def pc(s): k=N[s[0]]; r=s[1:]; 
def cls(s):
    k=N[s[0]]; i=1
    if len(s)>1 and s[1]=='#': k+=1;i=2
    elif len(s)>1 and s[1]=='b': k-=1;i=2
    return k%12,s[i:]
names='C C# D Eb E F F# G G# A Bb B'.split()
for m in re.finditer(r'Of\("([^"]+)", SongFor\.\w+, (\d)',src):
    end=src.find('            Of("',m.end()); block=src[m.end():end if end>0 else src.find('};',m.end())]; beats=int(m.group(2))
    for key,ch,tu in re.findall(r'\("(\w+)", "([^"]+)", "([^"]+)"\)',block):
        bad=[];tot=0;ok=0;leaps=[];prev=None
        for b,(c,t) in enumerate(zip(ch.split('|'),tu.split('|'))):
            cs=c.split(' '); at=0
            for w in t.split(' '):
                n,_,d=w.partition(':'); d=float(d) if d else 1
                if n!='-':
                    k,o=cls(n); midi=k+12*(int(o)+1); cc=cs[int(at//(beats/len(cs)))]; r,rest=cls(cc); rest=rest.split('/')[0]; tones=[(r+x)%12 for x in Q[rest]]
                    strong=at in(0,2) or d>=1
                    if strong:
                        tot+=1
                        if k in tones: ok+=1
                        else: bad.append('bar%d@%g %s/%s%s'%(b+1,at,n,cc,'!!' if any((k-x)%12 in(1,) for x in tones) else ''))
                    if prev and abs(midi-prev)>9: leaps.append('%d:%d'%(b+1,midi-prev))
                    prev=midi
                at+=d
        print(m.group(1),key,'%d/%d'%(ok,tot),bad,'leaps',leaps)
