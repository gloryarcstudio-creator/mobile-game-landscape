// Step U1016: how a corner of the lawn stands, for Lawn.shader and for LawnLeaves.shader (LEAVES: some of its faces are cards with a picture on them, whose place in it is in the second coordinates).
// The shader says first what its Input holds: the colour, green, flower, and with LEAVES the card.
float _Breeze, _Grow, _Spreads; float4 _Near, _Close, _SpreadAt[12], _SpreadBy[12], _PartAt[12], _PartBy[12], _LeafSight; float _Parts, _LeafLow;
void vert(inout appdata_full v, out Input o)
{
    UNITY_INITIALIZE_OUTPUT(Input, o);
    float3 root = v.texcoord.xyz; float far = distance(root, _WorldSpaceCameraPos), up = v.color.a, big = step(.1, frac(v.texcoord.w));
    float tall = lerp(1, _Grow, step(1.5, v.texcoord.w)) * (1 - smoothstep(_Near.x, _Near.y, far + 5 * frac(root.x * 7.3 + root.z * 3.1))) * smoothstep(.6 + .7 * big, 1.6 + .8 * big, far);   // nor right before the camera of a walk (step U875)
    for (int k = 0; k < 12; k++)
    {
        if (k >= (int)_Spreads) break;
        float2 way = _SpreadAt[k].zw, from = root.xz - _SpreadAt[k].xy, off = abs(float2(dot(from, way), from.y * way.x - from.x * way.y)) / (_SpreadBy[k].xy + .50 * big);
        tall *= 1 - _SpreadBy[k].w * (1 - smoothstep(.92, 1.12, lerp(max(off.x, off.y), length(off), _SpreadBy[k].z)));
    }
    float2 aside = 0; float low = 0;
    if (big > .5) for (int q = 0; q < 12; q++)
    {
        if (q >= (int)_Parts) break;
        float2 along = _PartAt[q].zw, out2 = root.xz - _PartAt[q].xy; out2 -= along * clamp(dot(out2, along), -_PartBy[q].x, _PartBy[q].x);
        float off2 = length(out2), press = _PartBy[q].w * (1 - smoothstep(_PartBy[q].y, _PartBy[q].y + .36, off2)); aside += press * out2 / max(off2, .001); low = max(low, press);
    }
    tall *= 1 - .80 * low;
    // step U1182: before a cat or a hedgehog small flowers bow as well, a buttercup hid its whole face; _LeafLow: half the height of whoever is so small, or 0
    if ((big > .5 || _LeafLow > 0) && _LeafSight.w > 0)
    {
        float3 to = _LeafSight.xyz - _WorldSpaceCameraPos; float way = max(.01, length(to.xz)), at = dot(root.xz - _WorldSpaceCameraPos.xz, to.xz) / way, off3 = abs((root.x - _WorldSpaceCameraPos.x) * to.z - (root.z - _WorldSpaceCameraPos.z) * to.x) / way;
        float under = _WorldSpaceCameraPos.y + to.y * at / way - (_LeafLow > 0 ? _LeafLow : .16) - root.y; tall *= lerp(big > .5 ? clamp(under / .75, .22, 1) : clamp(under / .32, .30, 1), 1, max(smoothstep(.60, 1.15, off3 / _LeafSight.w), step(way, at)));
    }
    // steps U1148 and U1149: a flower's head (.0125) and a blade or a stalk (.0035) stand twice, the finer one close by: _Close: how near the finer heads are seen, whether these are they, how near the finer blades
    float kind = frac(v.texcoord.w); kind -= .05 * step(.049, kind); float reach = abs(kind - .0125) < .006 ? _Close.x : abs(kind - .0035) < .002 ? _Close.z : -1; if (reach >= 0 && (far < reach) != (_Close.y > .5)) tall = 0;
    v.vertex.xyz = lerp(root - float3(0, .02, 0), v.vertex.xyz, tall);
    v.vertex.xz += aside * (.42 * up * up * tall);
    float wave = sin(_Breeze * 1.9 - dot(root.xz, float2(.62, -.41))), gust = .55 + .45 * sin(_Breeze * .37 + dot(root.xz, float2(.09, .13)));
    float bend = (wave * .5 + .5) * gust + .16 * sin(_Breeze * 5.1 + root.x * 5 + root.z * 9);
    v.vertex.xyz += float3(.062, -.012, .034) * bend * up * up * tall;
    float crag = step(.02, frac(v.texcoord.w)) * step(frac(v.texcoord.w), .1);      // step U1114: the mountain turf is duller than the meadow (Land.shader, alpine)
    o.green = Meadow(root.xz, v.color.r) * float3(.120, .497, .051) * lerp(1, float3(.97, .71, 1.03), crag); o.flower = saturate(v.texcoord.w - 2 * step(1.5, v.texcoord.w) - .05 * crag);
    #ifdef LEAVES
    o.card = v.texcoord1.xyz;
    #endif
}
