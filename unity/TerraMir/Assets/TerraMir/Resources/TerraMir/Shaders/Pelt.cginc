// Step U996 (Core/Pelts, Runtime/PeltView): the grain of an animal's coat over its colour. at, n: the place on the model and its normal before the legs move; a: which coat it wears (1: none).
#ifndef TERRAMIR_PELT
#define TERRAMIR_PELT

sampler2D _Pelts;   // red short hair, green long hair, blue folds of skin; one half is the middle

float3 peltLight(float3 c, float3 at, float3 n, float a)
{
    float worn = floor((1 - a) * 10 + .5);
    float along = step(.5, frac(worn * .5) < .25 ? 1 : 0), kind = floor((worn + 1) * .5);      // odd: it looks along z, even: along x
    float3 q = lerp(float3(at.x, at.y, -at.z), float3(at.z, at.y, at.x), along), m = lerp(n, n.zyx, along);     // across, up, forward
    float size = kind < 1.5 ? 2.1 : kind < 2.5 ? 1.7 : kind < 3.5 ? 1.5 : 4.4;
    float2 side = float2(q.z * .86 + q.y * .5, q.y * .86 - q.z * .5) * size, top = float2(q.z, q.x) * size, front = float2(q.y, q.x) * size;
    float4 ds = float4(ddx(side), ddy(side)), dt = float4(ddx(top), ddy(top)), df = float4(ddx(front), ddy(front));
    UNITY_BRANCH
    if (worn < .5) return c;
    float3 w = m * m; w *= w; w /= w.x + w.y + w.z + 1e-4;
    float3 g = tex2Dgrad(_Pelts, side, ds.xy, ds.zw).rgb * w.x + tex2Dgrad(_Pelts, top, dt.xy, dt.zw).rgb * w.y + tex2Dgrad(_Pelts, front, df.xy, df.zw).rgb * w.z;
    float light = (kind < 1.5 ? g.r : kind < 2.5 ? g.g : kind < 3.5 ? g.b : g.r) * 2 - 1;
    float much = (kind < 1.5 ? .40 : kind < 2.5 ? .50 : kind < 3.5 ? .26 : .40) * (1 - .45 * smoothstep(.35, .85, c.g));     // on white less of it is enough
    return c * (1 + much * light) + .012 * light * much;
}

#endif
