# The game's own .shader files -> GLSL ES 3.00 for shot.js, by glslang (HLSL -> SPIR-V) and spirv-cross. Also a check that they compile.
# shaders.py OUT.json [-v]      needs: apt-get install glslang-tools spirv-cross
import json, os, re, subprocess, sys, tempfile, concurrent.futures as cf
HERE = os.path.dirname(os.path.abspath(__file__)); SH = os.path.join(HERE, '../../../TerraMir/Assets/TerraMir/Resources/TerraMir/Shaders')
read = lambda p: open(p, encoding='utf-8').read()
def plain(s): return re.sub(r'//[^\n]*', '', re.sub(r'/\*.*?\*/', '', s, flags=re.S))
def block(s, at):
    a = s.index('{', at); d = 0
    for k in range(a, len(s)):
        d += (s[k] == '{') - (s[k] == '}')
        if d == 0: return s[a + 1:k]
def inc(s, seen):
    def one(m):
        n = m.group(1)
        if n in seen: return ''
        seen.add(n)
        if n == 'UnityCG.cginc' or n == 'UnityGlobalIllumination.cginc': return ''
        return inc(plain(read(os.path.join(SH, n))), seen)
    return re.sub(r'#include\s+"([^"]+)"', one, s)
SEM = {'POSITION': 'float4(a0, 1)', 'NORMAL': 'a1', 'COLOR': 'a2', 'COLOR0': 'a2', 'TEXCOORD0': 'a3', 'TEXCOORD1': 'a4'}
SW = {'float': '.x', 'float2': '.xy', 'float3': '.xyz', 'float4': '', 'fixed4': '', 'half4': '', 'fixed3': '.xyz', 'half3': '.xyz'}
IN = ', '.join('[[vk::location(%d)]] %s %s : A%d' % (k, t, n, k) for k, (t, n) in enumerate([('float3', 'a0'), ('float3', 'a1'), ('float4', 'a2'), ('float4', 'a3'), ('float4', 'a4'), ('float4', 'r0'), ('float4', 'r1'), ('float4', 'r2'), ('float4', 'ic'), ('float4', 'st')]))
def fields(src, name):
    b = block(src, re.search(r'struct\s+' + name + r'\b', src).start()); out = []
    for d in b.split(';'):
        d = d.strip()
        for w in ('UNITY_VERTEX_INPUT_INSTANCE_ID',): d = d.replace(w, '').strip()
        m = re.match(r'(\w+)\s+([\w\s,]+?)\s*(?::\s*(\w+))?$', d)
        if m: out += [(m.group(1), n.strip(), m.group(3)) for n in m.group(2).split(',')]
    return out
def fill(v, fs): return ' '.join('%s.%s = (%s)%s;' % (v, n, SEM[s], SW[t]) for t, n, s in fs if s in SEM)
def textures(s):
    def decl(m): return ' '.join('Texture2D %s; SamplerState sampler%s;' % (n.strip(), n.strip()) for n in m.group(1).split(','))
    s = re.sub(r'sampler2D\s+([^;]+);', decl, s); s = re.sub(r'tex2Dlod\s*\(\s*(\w+)\s*,\s*float4\((.*?), 0, 0\)\)', r'\1.SampleLevel(sampler\1, float2(\2), 0)', s); s = re.sub(r'tex2Dgrad\s*\(\s*(\w+)\s*,', r'\1.SampleGrad(sampler\1,', s); return re.sub(r'tex2D\s*\(\s*(\w+)\s*,', r'\1.Sample(sampler\1,', s)
def convert(path):
    s = plain(read(path)); name = re.search(r'Shader\s+"([^"]+)"', s).group(1); o = {'name': name, 'props': {}, 'tex': {}}
    if 'Properties' in s:
        for m in re.finditer(r'(\w+)\s*\(\s*"[^"]*"\s*,\s*([^)]*\)?)\s*\)\s*=\s*([^\n{]+|"[^"]*")', block(s, s.index('Properties'))):
            n, t, v = m.groups()
            if t.strip() == '2D': o['tex'][n] = re.search(r'"(\w*)"', v).group(1)
            else: q = [float(x) for x in re.findall(r'-?[\d.]+(?:e-?\d+)?', v)]; o['props'][n] = {'v': (q + [0, 0, 0, 0])[:4], 'color': t.strip() == 'Color'}
    sub = block(s, s.index('SubShader')); pre = re.search(r'Pass\s*\{(?=[^{}]*ColorMask 0)', sub); o['before'] = bool(pre)   # a pass for the depth alone first: draw.js draws the thing twice
    while pre: sub = sub.replace(sub[pre.start():pre.end()] + block(sub, pre.start()) + '}', ''); pre = re.search(r'Pass\s*\{(?=[^{}]*ColorMask 0)', sub)   # Shaders/Hidden has three of them
    code = re.search(r'CGPROGRAM(.*?)ENDCG', sub, re.S).group(1); state = sub.replace(code, ''); o['stencil'] = 'Stencil' in state
    q = re.search(r'"Queue"\s*=\s*"(\w+)(?:\+(\d+))?"', state); base = {'Geometry': 2000, 'AlphaTest': 2450, 'Transparent': 3000}
    o['queue'] = base[q.group(1)] + int(q.group(2) or 0) if q else 2000
    st = lambda k, d: (re.search(r'\b' + k + r'\s+(\[?\w+\]?(?:[ ,]+-?\w+)?)', state) or [0, d])[1]
    o['zwrite'] = st('ZWrite', 'On').split()[0] == 'On'; o['cull'] = st('Cull', 'Back').split()[0]; o['ztest'] = st('ZTest', 'LEqual').split()[0]
    m = re.search(r'\bBlend\s+(\w+)\s+(\w+)', state); o['blend'] = [m.group(1), m.group(2)] if m else None
    m = re.search(r'\bOffset\s+(-?[\d.]+)\s*,\s*(-?[\d.]+)', state); o['offset'] = [float(m.group(1)), float(m.group(2))] if m else None
    prag = re.search(r'#pragma\s+surface\s+(\w+)\s+(\w+)([^\n]*)', code); seen = set(); body = inc(plain(code), seen); body = re.sub(r'#pragma[^\n]*', '', body); inst = '_Color' if re.search(r'INSTANCED_PROP\(\w+, _Color', body) else None
    o['instanced'] = bool(inst); head = read(HERE + '/unity.hlsl') + (read(HERE + '/surface.hlsl') if prag else ''); src = head + textures(body)
    world = 'unity_ObjectToWorld = float4x4(r0, r1, r2, float4(0, 0, 0, 1));' + (' _Color = ic;' if inst else '') + (' _Step = st;' if re.search(r'INSTANCED_PROP\(\w+, _Step', body) else '')
    if not prag:
        ap = re.search(r'\bv2f\s+vert\s*\(\s*(\w+)\s+(\w+)\s*\)', body); fs = fields(src, ap.group(1)); o['caster'] = 'FallBack' in s
        src += '\nstruct VOut { v2f o; float4 inst : INSTC; };\nVOut vmain(%s) { %s %s v = (%s)0; %s VOut q = (VOut)0; q.o = vert(v); q.inst = ic; return q; }\n' % (IN, world, ap.group(1), ap.group(1), fill('v', fs))
        src += 'float4 fmain(VOut q) : SV_Target { %s return frag(q.o); }\n' % ('_Color = q.inst;' if inst else '')
    else:
        surf, model, opt = prag.groups(); o['caster'] = 'addshadow' in opt or 'FallBack' in s; vert = re.search(r'vertex:(\w+)', opt); fade = 'alpha:fade' in opt; o['receives'] = 'noshadow' not in opt
        if fade: o['blend'] = ['SrcAlpha', 'OneMinusSrcAlpha']; o['zwrite'] = False
        fs = fields(src, 'Input'); own = []; put = []; k = 6
        for t, n, sem in fs:
            if n == 'worldPos': put.append('IN.worldPos = q.wp;')
            elif n == 'worldNormal': put.append('IN.worldNormal = normalize(q.wn);')
            elif sem == 'COLOR': put.append('IN.%s = q.col;' % n)
            elif sem == 'VFACE': put.append('IN.%s = face ? 1. : -1.;' % n)
            elif n.startswith('uv_'): put.append('IN.%s = q.uv;' % n)
            else: own.append((t, n, k)); put.append('IN.%s = q.%s;' % (n, n)); k += 1
        src += '\nstruct VOut { float4 pos : SV_POSITION; float3 wp : T0; float3 wn : T1; float4 col : T2; float2 uv : T3; float eye : T4; float4 inst : T5; %s };\n' % ' '.join('%s %s : T%d;' % (t, n, k) for t, n, k in own)
        src += 'VOut vmain(%s) { %s appdata_full v = (appdata_full)0; %s VOut q = (VOut)0; %s q.wp = mul(unity_ObjectToWorld, v.vertex).xyz; q.wn = UnityObjectToWorldNormal(v.normal); q.pos = WorldToClip(q.wp); q.col = v.color; q.uv = v.texcoord.xy * _MainTex_ST.xy + _MainTex_ST.zw; q.eye = q.pos.w; q.inst = ic; return q; }\n' % (IN, world, fill('v', fields(src, 'appdata_full')), ('%s(v);' % vert.group(1) if re.search(r'\bvoid\s+' + vert.group(1) + r'\s*\(\s*inout\s+\w+\s+\w+\s*\)', body) else ('Input I = (Input)0; %s(v, I); %s' % (vert.group(1), ' '.join('q.%s = I.%s;' % (n, n) for t, n, k in own)))) if vert else '')
        light = 'LightingThreeLambert_GI(s, d, g); float4 c = LightingThreeLambert(s, g);' if model == 'ThreeLambert' else 'g = UnityGlobalIllumination(d, 1., s.Normal); g.indirect.diffuse = lerp(_AmbientGround.rgb, _AmbientSky.rgb, .5 * s.Normal.y + .5); float4 c = Lighting%s(s, normalize(_WorldSpaceCameraPos - q.wp), g);' % model
        src += 'float4 fmain(VOut q, bool face : SV_IsFrontFace) : SV_Target { %s Input IN = (Input)0; %s SurfaceOutput s = (SurfaceOutput)0; s.Normal = normalize(q.wn); %s(IN, s); UnityGIInput d = (UnityGIInput)0; d.light.color = _SunColor.rgb; d.light.dir = _SunDir.xyz; d.worldPos = q.wp; d.atten = %s; UnityGI g = (UnityGI)0; %s c.rgb += s.Emission; UNITY_APPLY_FOG(q.eye, c); return float4(c.rgb, %s); }\n' % ('_Color = q.inst;' if inst else '', ' '.join(put), surf, 'Sunlit(q.wp, s.Normal)' if o['receives'] else '1.', light, 's.Alpha' if fade else '1.')
    with tempfile.TemporaryDirectory() as t:
        for st, ent in (('vert', 'vmain'), ('frag', 'fmain')):
            open(t + '/a.hlsl', 'w', encoding='utf-8').write(src)
            r = subprocess.run(['glslangValidator', '-D', '-V', '-S', st, '-e', ent, '--auto-map-locations', '--auto-map-bindings', '-o', t + '/a.spv', t + '/a.hlsl'], capture_output=True, text=True)
            if r.returncode: raise SystemExit(name + ' ' + st + '\n' + '\n'.join(x + '   | ' + (src.split('\n')[int(re.search(r'a\.hlsl:(\d+)', x).group(1)) - 1][:200] if re.search(r'a\.hlsl:(\d+)', x) else '') for x in r.stdout.split('\n') if 'ERROR' in x)[:3000])
            r = subprocess.run(['spirv-cross', '--es', '--version', '310', '--combined-samplers-inherit-bindings', t + '/a.spv'], capture_output=True, text=True)
            if r.returncode: raise SystemExit(name + ' ' + st + ' spirv-cross: ' + r.stderr[:2000])
            o[st] = gl(r.stdout, st)
    return o
def gl(s, st):
    s = s.replace('#version 310 es', '#version 300 es')
    m = re.search(r'layout\([^)]*std140[^)]*\) uniform (\w+)\s*\{(.*?)\}\s*(\w+);', s, re.S)
    if m:
        names = re.findall(r'(\w+)(?:\[\d+\])?;', m.group(2)); decl = '\n'.join('uniform ' + re.sub(r'layout\([^)]*\)\s*', '', d.strip()) for d in m.group(2).strip().split('\n')); s = s.replace(m.group(0), re.sub(r'(\w+)((?:\[\d+\])?;)', r'u\1\2', decl))
        for n in names: s = re.sub(r'\b' + m.group(3) + r'\.' + n + r'\b', 'u' + n, s)
    way = 'out' if st == 'vert' else 'in'
    for loc, q, t, n in re.findall(r'layout\(location = (\d+)\) (flat )?' + way + r' (?:highp |mediump )?(\w+) (\w+);', s): s = re.sub(r'\b' + n + r'\b', 'v_' + loc, s)
    s = re.sub(r'layout\(location = \d+\) ((?:flat )?' + way + ' )', r'\1', s)
    for n in re.findall(r'uniform (?:highp |mediump )?sampler2D (\w+);', s): m = re.match(r'SPIRV_Cross_Combined(\w+?)sampler', n); s = re.sub(r'\b' + n + r'\b', 'u' + (m.group(1) if m else n), s)
    return re.sub(r'layout\(binding = \d+\) ', '', s).replace('precision mediump float', 'precision highp float')
if __name__ == '__main__':
    fs = sorted(f for f in os.listdir(SH) if f.endswith('.shader'))
    with cf.ThreadPoolExecutor(4) as ex: out = {o['name']: o for o in ex.map(lambda f: convert(os.path.join(SH, f)), fs)}
    json.dump(out, open(sys.argv[1], 'w'), indent=1)
    print(len(out), 'shaders'); [print(o['name'], o['queue'], o['blend'], o['cull'], o['zwrite'], o['ztest'], o['caster'], o['instanced'], list(o['props']), o['tex']) for o in out.values()] if '-v' in sys.argv else None
