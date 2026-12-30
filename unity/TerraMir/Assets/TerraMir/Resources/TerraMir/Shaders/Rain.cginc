// Step U1134: what the rain does to the land. _Wet (Runtime/WeatherView): how wet it is, how hard it rains now, a clock in seconds.
#ifndef TERRAMIR_RAIN
#define TERRAMIR_RAIN
float4 _Wet;
float3 Fate(float2 p) { float3 q = frac(p.xyx * float3(.1031, .1030, .0973)); q += dot(q, q.yzx + 33.33); return frac((q.xxy + q.yzz) * q.zyx); }
// The rings that drops draw on still water, light on the crest and dark behind it (-1 to 1). size: of the squares, each has one drop at a time; pixel: how large a dot of the picture is there
float Ringlets(float2 p, float size, float pixel)
{
    float2 q = p / size, id = floor(q);
    float3 luck = Fate(id);
    float when = _Wet.z * (1.05 + .5 * luck.z) + luck.x * 7, age = frac(when), turn = floor(when);
    luck = Fate(id + frac(turn * .618) * 57 + 3);
    float2 off = (q - id - .5 - (luck.xy - .5) * .46) * size;
    float r = length(off), wide = max(.007 + .010 * age, pixel), x = (r - .26 * size * age) / wide;
    float crest = exp(-x * x) - .62 * exp(-(x + 1.7) * (x + 1.7));
    return crest * (1 - age) * (1 - age) * step(luck.z, .25 + .75 * _Wet.y) * saturate(1.4 - pixel * 22) * saturate(_Wet.y * 4);
}
float Rings(float2 p, float pixel) { return Ringlets(p, .30, pixel) + Ringlets(p.yx * float2(1, -1) + 5.3, .43, pixel); }
#endif
