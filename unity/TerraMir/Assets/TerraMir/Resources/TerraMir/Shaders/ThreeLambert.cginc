// Lighting like the prototype's MeshLambertMaterial in three.js r160 (physically based light units, no tone
// mapping): the sun gives albedo * NdotL * sun, and a hemisphere light gives albedo * mix(ground, sky,
// .5 * N.y + .5). Bootstrap puts the light values in (already divided by pi, as three's BRDF_Lambert does):
// the sun as the directional light's colour, the hemisphere in _HemiSky and _HemiGround.
// Use: #pragma surface surf ThreeLambert ...; o.Gloss carries the face side (+1 or -1) for two-sided materials;
// o.Specular how much of its own colour a thing keeps in the dusk (0, as nobody sets it: Dusk.cginc has its way; people .95, or their faces would be grey).
#ifndef TERRAMIR_THREE_LAMBERT
#define TERRAMIR_THREE_LAMBERT

#include "UnityGlobalIllumination.cginc"
#include "Dusk.cginc"
#include "Rain.cginc"

float3 _HemiSky, _HemiGround;

// Step U792: the evening's lamps (Core/Lamplight, LamplightView). _LampMap: how much light comes to a place (as a square root), from how high (of 16), and the way to it along x and z;
// _LampRoom: 1 / the map's size, and how bright the lamps are now (0 by day, and nothing is read then).
// _LampHand: a lamp that somebody carries (x, y, z, how bright), _LampHandFar: 1 / the square of how far it reaches.
sampler2D _LampMap; float4 _LampRoom, _LampHand, _LampHandFar;
// step U1175: a salute's burst over the village: where (x, y, z) and its colour, which fades with it; its light falls on roofs and lawns from above
float4 _Burst, _BurstTint;
float3 Burstlight(float3 p, float3 n)
{
    if (_Burst.w < .004) return float3(0, 0, 0);
    float3 way = _Burst.xyz - p; float far = dot(way, way), left = saturate(1 - far * .0065);
    return _BurstTint.rgb * (_Burst.w * left * left * saturate(.12 + .88 * dot(n, way) / sqrt(far + .01)));
}
float3 Lamplight(float3 p, float3 n)
{
    if (_LampRoom.z < .004) return float3(0, 0, 0);
    float4 lamp = tex2Dlod(_LampMap, float4(p.x * _LampRoom.x, -p.z * _LampRoom.y, 0, 0));
    float up = lamp.g * 16 - p.y; float2 way = lamp.ba * 2 - 1;
    float faces = saturate(.30 + .70 * dot(n, normalize(float3(way.x, clamp(up, -1.2, 1.2) + .02, -way.y))));
    float3 hand = _LampHand.xyz - p; float far = dot(hand, hand), left = saturate(1 - far * _LampHandFar.x);
    float light = lamp.r * lamp.r * 2 * faces * (1 - smoothstep(.9, 2.5, abs(up))) + _LampHand.w * left * left * saturate(.30 + .70 * dot(n, hand) / sqrt(far + .01));
    // step U1139: so many lamps burn in the village that their light ran together into one bright lawn, and a wall beside a fire was yellow paper. What is faint fades sooner now and what is strong does not dazzle: pools of light with dusk between them
    light *= light / (light + .30); light /= 1 + .22 * light;
    return float3(1, .53, .23) * (light * _LampRoom.z);
}

inline fixed4 LightingThreeLambert(SurfaceOutput s, UnityGI gi)
{
    float3 n = s.Gloss < 0 ? -s.Normal : s.Normal;
    fixed4 c;
    float damp = _Wet.x * (1 - s.Specular) * smoothstep(-.1, .7, n.y); s.Albedo *= lerp(float3(1, 1, 1), float3(.80, .83, .88), damp);      // step U1134: what the rain falls on is darker; nobody's face is
    // step U1010: where a lamp shines the eye is with the lamp: the dusk's blue goes from there, and red things do not glow redder still. Orange light laid over blue made pink of every rock
    float3 lamp = gi.indirect.specular; float lit = dot(lamp, .3333); lit = lit / (lit + .13) * .9; float red = saturate((s.Albedo.r - s.Albedo.g) / (s.Albedo.r + .02));
    float3 own = lerp(s.Albedo, dot(s.Albedo, float3(.25, .60, .15)) * float3(1.35, .95, .55), .5 * red);
    c.rgb = Dusky(s.Albedo * Lively(gi.light.color * max(0, dot(n, gi.light.dir)) + gi.indirect.diffuse, max(s.Specular, lit)), (1 - s.Specular) * (1 - lit)) + own * lamp;
    c.a = s.Alpha;
    return c;
}

inline void LightingThreeLambert_GI(SurfaceOutput s, UnityGIInput data, inout UnityGI gi)
{
    gi = UnityGlobalIllumination(data, 1.0, s.Normal);
    float3 n = s.Gloss < 0 ? -s.Normal : s.Normal;
    gi.indirect.diffuse = lerp(_HemiGround, _HemiSky, .5 * n.y + .5);
    // step U1140: the light from the lawn is green, and in it a face in the shade was grey, a hand olive. The people of the island have a shade without that green, and where it falls on skin
    // (peach to brown) a warm one: skin lets the light through
    float skin = saturate((s.Albedo.r - s.Albedo.g) * 5 / (s.Albedo.r + .05)) * saturate((s.Albedo.g - s.Albedo.b) * 5 / (s.Albedo.r + .05));
    gi.indirect.diffuse = lerp(gi.indirect.diffuse, dot(gi.indirect.diffuse, float3(.26, .60, .14)) * lerp(float3(1.06, .985, .955), float3(1.25, .925, .74), skin), s.Specular);
    float dim = Overcast(data.worldPos.xz); gi.light.color *= 1 - .62 * dim; gi.indirect.diffuse *= 1 - .08 * dim;      // step U1136: the shade of the small cloud with its shower
    gi.indirect.specular = Lamplight(data.worldPos, n) + Burstlight(data.worldPos, n);     // nothing here shines: the lamps' light goes in its place, for the dusk leaves it alone (step U975)
}

#endif
