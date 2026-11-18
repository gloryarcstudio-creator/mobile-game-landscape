import io,re,os
h=io.open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','prototype','landscape.html'),encoding='utf-8').read()
names=['tickWorld','updateFolk','updateClouds','updateMarks','updateHand','updateSmoke','updateBirds','updateClods','updateDucks','updateBoat','updateFest','updateFountains','updateWeather','updateAudio','refreshObjects','rebuild','updateUI','refreshWindows','assignWork','bfsPath','comfort','checkDeeds','renderWork','save','wander','seekRest','seekFest','placeBlades','goalIdx','drawFolk']
have=[n for n in names if re.search(r'\nfunction '+n+r'\(',h)]
inj="window.__dbg={renderer,weather,spawnFolk,obj,bld,hidden,folk,buildings,refreshObjects:()=>refreshObjects(),scene};\nwindow.__perfInit=()=>{ const P=window.__perf={t:{},n:{},frames:0,render:0};\n"
for n in have:
    inj+="  { const f=%s; P.t.%s=0; P.n.%s=0; %s=function(){ const a=performance.now(); const r=f.apply(this,arguments); P.t.%s+=performance.now()-a; P.n.%s++; return r; }; }\n"%(n,n,n,n,n,n)
inj+="  const rr=renderer.render.bind(renderer); renderer.render=(s,c)=>{ const a=performance.now(); rr(s,c); P.render+=performance.now()-a; P.frames++; }; };\n"
a="\nrequestAnimationFrame(frame);\n"; assert h.count(a)==1
io.open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'landscape-perf.html'),'w',encoding='utf-8').write(h.replace(a,"\n"+inj+"requestAnimationFrame(frame);\n"))
