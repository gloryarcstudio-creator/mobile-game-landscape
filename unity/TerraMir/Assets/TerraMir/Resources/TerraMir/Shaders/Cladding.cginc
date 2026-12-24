// A tile of VillageCladding laid over a face by Core/Cladding: Cladding.shader draws with it, Preview.shader the small pictures of the menus.
// The shader declares sampler2D _MainTex before it includes this.
#ifndef TERRAMIR_CLADDING
#define TERRAMIR_CLADDING
// uv: the place on the picture in tiles; tile: column and row; strength: how much of the picture is seen
// step U786: the tiles close on themselves and stand in a margin of their own pattern, a 14th of them wide; their mean light is one half
float cladLight(float2 uv, float2 tile, float strength)
{
    float2 at = (float2(tile.x, 3 - tile.y) + .0625 + frac(uv) * .875) * .25, dx = ddx(uv) * .21875, dy = ddy(uv) * .21875;
    float far = max(length(dx), length(dy)) * 4.5714, keep = min(1, .06 / max(far, 1e-5));   // tiles in a pixel: from a 16th on the neighbours on the picture would show
    return lerp(1, tex2Dgrad(_MainTex, at, dx * keep, dy * keep).g * 2, strength * smoothstep(.16, .05, far));
}
#endif
