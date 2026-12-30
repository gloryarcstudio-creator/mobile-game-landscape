// Step U1134: what the rain does to the land. _Wet (Runtime/WeatherView): how wet it is, how hard it rains now, a clock in seconds, 1 while the sun shines through the rain.
#ifndef TERRAMIR_RAIN
#define TERRAMIR_RAIN
float4 _Wet;
// Step U1136: the rain under one small cloud that passes by: where it falls (x, z), how wide, how hard; where the cloud was a while ago (x, z), how much of the sun it takes away and how wet its way is
float4 _Shower, _Trail;
// how much of the sun the small cloud takes away here
float Overcast(float2 p)
{
    float o = 0;
    UNITY_BRANCH if (_Trail.z > .004) o = smoothstep(1.60, .50, length(p - _Shower.xy) / _Shower.z) * _Trail.z;
    return o;
}
// how wet the land is here, how hard it rains here
float2 Rained(float2 p)
{
    float2 o = _Wet.xy;
    UNITY_BRANCH if (_Trail.w > .004)
    {
        float2 way = _Shower.xy - _Trail.xy, d = p - _Trail.xy;
        float t = saturate(dot(d, way) / max(.0001, dot(way, way))), ragged = .09 * sin(p.x * 6.1 + 1.4 * sin(p.y * 4.3)) + .07 * sin(p.y * 9.7 + 1.1 * sin(p.x * 7.9));
        o.x = max(o.x, smoothstep(1.12, .74, length(d - way * t) / _Shower.z + ragged) * _Trail.w * (.30 + .70 * t));
        o.y = max(o.y, smoothstep(1.05, .80, length(p - _Shower.xy) / _Shower.z) * _Shower.w);
    }
    return o;
}
float3 Fate(float2 p) { float3 q = frac(p.xyx * float3(.1031, .1030, .0973)); q += dot(q, q.yzx + 33.33); return frac((q.xxy + q.yzz) * q.zyx); }
// The rings that drops draw on still water, light on the crest and dark behind it (-1 to 1). size: of the squares, each has one drop at a time; pixel: how large a dot of the picture is there
float Ringlets(float2 p, float size, float pixel, float much)
{
    float2 q = p / size, id = floor(q);
    float3 luck = Fate(id);
    float when = _Wet.z * (1.05 + .5 * luck.z) + luck.x * 7, age = frac(when), turn = floor(when);
    luck = Fate(id + frac(turn * .618) * 57 + 3);
    float2 off = (q - id - .5 - (luck.xy - .5) * .46) * size;
    float r = length(off), wide = max(.007 + .010 * age, pixel), x = (r - .26 * size * age) / wide;
    float crest = exp(-x * x) - .62 * exp(-(x + 1.7) * (x + 1.7));
    return crest * (1 - age) * (1 - age) * step(luck.z, .25 + .75 * much) * saturate(1.4 - pixel * 22) * saturate(much * 4);
}
float Rings(float2 p, float pixel, float much) { return Ringlets(p, .30, pixel, much) + Ringlets(p.yx * float2(1, -1) + 5.3, .43, pixel, much); }
#endif
