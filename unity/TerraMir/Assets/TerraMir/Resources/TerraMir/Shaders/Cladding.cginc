// A tile of VillageSurfaces laid over a face by Core/Cladding: Cladding.shader draws with it, Preview.shader the small pictures of the menus.
// The shader declares sampler2D _MainTex before it includes this.
#ifndef TERRAMIR_CLADDING
#define TERRAMIR_CLADDING
// how light the tiles are on average, linear, by Cladding.STUFF
static const float CLAD_MEAN[11] = { 1, 0.453, 0.196, 0.225, 0.824, 0.583, 0.411, 0.473, 0.294, 0.507, 0.743 };
// uv: the place on the picture in tiles; tile: column and row; stuff; strength: how much of the picture is seen
float cladLight(float2 uv, float2 tile, float stuff, float strength)
{
    float2 cell = float2(.125, .25), size = cell * .96, at = (float2(tile.x, 3 - tile.y) + .02) * cell + frac(uv) * size, dx = ddx(uv), dy = ddy(uv);
    float far = max(length(dx), length(dy)), keep = min(1, .06 / max(far, 1e-5));   // tiles in a pixel: from a 16th on the neighbours on the picture would show
    float light = dot(tex2Dgrad(_MainTex, at, dx * size * keep, dy * size * keep).rgb, float3(.3, .5, .2));
    return lerp(1, light / CLAD_MEAN[(int)(stuff + .5)], strength * smoothstep(.16, .05, far));
}
#endif
