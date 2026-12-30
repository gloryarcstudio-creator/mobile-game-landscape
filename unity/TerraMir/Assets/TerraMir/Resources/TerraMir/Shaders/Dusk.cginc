// Step U975: by the light of the dusk the eye sees less colour, and what it sees leans to blue: yellow sand grows silver, red rock dark. Without it the island's colours only grew weaker, and sand, rock and
// paths stood there in a dull brown grey. _Moonlit (EveningView, Core/Dusk.Moon): the colour of the dusk, and how far it has come (0 by day). What a lamp lights keeps its own colour.
#ifndef TERRAMIR_DUSK
#define TERRAMIR_DUSK
float4 _Moonlit;
float3 Dusky(float3 c, float k)
{
    float w = _Moonlit.w * k * (1 - .85 * smoothstep(.24, .60, c.b));      // snow, white walls and tents are blue enough by the dusk's own light
    c *= lerp(1, _Moonlit.rgb, w);
    c = lerp(c, dot(c, float3(.20, .52, .28)) * _Moonlit.rgb, w * .40);
    // step U1139: grey stones, pebbles and tents had the whole blue of that light, and lay on the silver sand like blue glass: what is pale turns part of the way to silver as well
    float over = saturate((c.b - max(c.r, c.g) * 1.25) / (c.b + .02) * 3);
    return lerp(c, dot(c, float3(.24, .56, .20)) * float3(.76, .97, 1.52), _Moonlit.w * k * over * (.42 - .24 * smoothstep(.35, .70, c.b)));
}
// Step U1006: the light of the dusk is blue itself, and in it a face was as blue as a wall in the shade, the hair olive. The people of the island are lit as brightly, by a light without that colour, a little
// warm: they stay themselves among all the blue. keep: how much of a thing's own colour is kept (o.Specular)
float3 Lively(float3 light, float keep)
{
    float w = _Moonlit.w * _Moonlit.w * keep;
    return lerp(light, dot(light, float3(.25, .55, .20)) * float3(1.26, .97, .74), w * .95);
}
#endif
