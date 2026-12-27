// Step U975: by the light of the dusk the eye sees less colour, and what it sees leans to blue: yellow sand grows silver, red rock dark. Without it the island's colours only grew weaker, and sand, rock and
// paths stood there in a dull brown grey. _Moonlit (EveningView, Core/Dusk.Moon): the colour of the dusk, and how far it has come (0 by day). What a lamp lights keeps its own colour.
#ifndef TERRAMIR_DUSK
#define TERRAMIR_DUSK
float4 _Moonlit;
float3 Dusky(float3 c, float k)
{
    float w = _Moonlit.w * k * (1 - .85 * smoothstep(.24, .60, c.b));      // snow, white walls and tents are blue enough by the dusk's own light
    c *= lerp(1, _Moonlit.rgb, w);
    return lerp(c, dot(c, float3(.20, .52, .28)) * _Moonlit.rgb, w * .40);
}
#endif
