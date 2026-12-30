// Step U1142: whatever is built, from close by. Roof tiles, plaster, stone and iron are one even colour each, and a step away they were a sheet of coloured card. There a surface has a grain, lighter and darker by a
// breath, and fired clay in clouds, as the kiln left it. From the usual height nothing of this is reached.
#ifndef TERRAMIR_GRIT
#define TERRAMIR_GRIT
#include "Fibres.cginc"
// a soft noise in space, 0 to 1 (whole numbers as in Luck.cginc, four corners at a time)
float Clump(float3 p)
{
    float3 c = floor(p), f = p - c; f = f * f * (3 - 2 * f); c -= 289 * floor(c / 289);
    float4 h = Perm(Perm(c.xxxx + float4(0, 1, 0, 1)) + c.yyyy + float4(0, 0, 1, 1)), a = lerp(Perm(h + c.zzzz), Perm(h + c.zzzz + 1), f.z); a.xy = lerp(a.xy, a.zw, f.y); return lerp(a.x, a.y, f.x) / 288;
}
// col: the paint; at: the place in the world; clay: 1 a roof tile, 0 anything else
float3 Grit(float3 col, float3 at, float clay)
{
    float3 dx = ddx(at), dy = ddy(at); float dot_ = min(length(dx), length(dy)), near = _GroundFine * (1 - smoothstep(.0035, .0080, dot_));
    UNITY_BRANCH if (near > .004)
    {
        float clump = Clump(at * 27), hair = Clump(at * 96 + 31), fine = 1 - smoothstep(.0014, .0036, dot_);
        // step U1144: what is as grey as stone is stone: broad lighter and darker clouds, small pits, a vein here and there
        float most = max(col.r, max(col.g, col.b)), least = min(col.r, min(col.g, col.b)), rock = (1 - clay) * (1 - smoothstep(.30, .42, (most - least) / max(most, .001))) * smoothstep(.09, .16, most) * (1 - smoothstep(.50, .62, most));
        UNITY_BRANCH if (rock > .01) { float cloud = Clump(at * 11 + 5), vein = abs(cloud * .7 + clump * .3 - .5); col *= 1 + near * rock * ((cloud - .5) * .34 - .30 * smoothstep(.72, .84, hair * .6 + clump * .4) * fine - .14 * (1 - smoothstep(.004, .015, vein))); }
        col *= 1 + near * ((clump - .5) * (.13 + .17 * clay) + (hair - .5) * (.12 + .16 * clay) * fine);
    }
    return col;
}
#endif
