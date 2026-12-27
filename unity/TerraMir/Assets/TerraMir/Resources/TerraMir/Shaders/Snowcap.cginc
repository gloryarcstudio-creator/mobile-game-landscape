// Step U961 (Core/Snowcaps): snow on a roof. The third number of a corner's place on the picture is 4 and as much more as the corner is over the edge of the snow, 8 more on a seam; a model without snow has nothing there.
#ifndef TERRAMIR_SNOWCAP
#define TERRAMIR_SNOWCAP
// c: the roof; p: the place in the world; up: how level the face is; mark: that number
float3 snowcap(float3 c, float3 p, float up, float mark)
{
    float seam = step(8, mark); mark -= seam * 8;       // a seam of the roof lies under it whichever way it looks
    float wave = sin(p.x * 8.3 + 1.7 * sin(p.z * 4.7)) + sin(p.z * 7.7 + 1.3 * sin(p.x * 5.3)), over = mark - 4 - wave * .022, on = max(seam, smoothstep(.24, .32, up));
    c *= 1 - .34 * on * smoothstep(-.034, -.004, over) * step(over, 1.9);               // the roof is dark right under the lip
    float3 white = float3(.86, .91, .97) * lerp(float3(.60, .68, .80), 1, smoothstep(0, .040, over));      // the lip itself is blue with shade
    return lerp(c, white, on * smoothstep(0, .006, over) * smoothstep(.02, .06, c.r + c.g + c.b));         // not over the black mouth of a chimney
}
#endif
