// Step U1143: the clothes of the people from close by. On a walk nothing is as near to the camera as a shirt, and it was as smooth as clay: linen has threads that go over and under one another, no two of them quite
// alike, and hangs in soft folds. A corner knows how many threads go round the figure there, how far up it is in threads, and whether it is cloth at all (Core/Homespun); belts, boots, skin and hair are not.
#ifndef TERRAMIR_LINEN
#define TERRAMIR_LINEN
#include "Luck.cginc"
#include "Grit.cginc"
// col: the dye; at: the place on the limb, which hangs along y; weave: threads round, threads up, 1 on cloth
float3 Linen(float3 col, float3 at, float3 weave)
{
    float3 dx = ddx(at), dy = ddy(at); float dot_ = max(length(dx), length(dy)), cloth = _GroundFine * step(.995, weave.z), soft = cloth * (1 - smoothstep(.0045, .0110, dot_));
    UNITY_BRANCH if (soft > .004)
    {
        float light = 1 + soft * (Clump(float3(at.x * 44, at.y * 13 + at.x * 9, at.z * 44) + 17) - .5) * .26, wide = 6.2832 * length(at.xz) / max(weave.x, 1), near = 1 - smoothstep(.30, .62, dot_ / min(wide + 1e-5, .0036));
        UNITY_BRANCH if (near > .004)
        {
            float2 p = float2((atan2(at.x, at.z) / 6.2832 + .5) * weave.x, weave.y), cell = floor(p), f = p - cell - .5, up = 1 - 4 * f * f; float odd = step(.25, frac((cell.x + cell.y) * .5));
            float thread = lerp(up.y * (.55 + .45 * up.x), up.x * (.55 + .45 * up.y), odd), own = Luck(lerp(float2(cell.y + 400, 7), float2(cell.x + 400, 3), odd)).x;
            light *= 1 + near * soft * ((thread - .46) * .46 + (own - .5) * .16);
        }
        col *= light;
    }
    return col;
}
#endif
