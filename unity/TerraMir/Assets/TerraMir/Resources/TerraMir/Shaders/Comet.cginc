// Step U1168: the light of the comet (Core/Comet). x: along its tail, 0 the head, 1 the end; y: aside, in lengths of the tail; r: how far from the head (radians). A small head in its haze, a thin straight blue tail,
// a broad bent one of dust. Heaven.shader draws it in the sky of a walk, Comet.shader on the sea under the map.
#ifndef TERRAMIR_COMET
#define TERRAMIR_COMET
float3 CometLight(float x, float y, float r)
{
    float on = saturate(x), there = smoothstep(-.01, .03, x) * saturate(1 - x);
    float wide = .013 + .17 * on, d = (y - .26 * on * on) / wide, dust = exp(-d * d * (d > 0 ? 1.6 : .8)) * there * there * (.86 + .14 * sin(d * 7 + on * 5)) * .013 / wide * (1 + 10 * on);
    float thread = .007 + .022 * on, f = (y + .09 * on) / thread, ion = exp(-f * f) * there * .007 / thread * (1 + 2.2 * on);
    float haze = exp(-r * 95) * .55 + exp(-r * r * 26000) * 2.2 + exp(-r * 26) * .06;
    return float3(1, .84, .56) * dust * .95 + float3(.36, .66, 1) * ion * .62 + float3(.78, .92, 1) * haze;
}
#endif
