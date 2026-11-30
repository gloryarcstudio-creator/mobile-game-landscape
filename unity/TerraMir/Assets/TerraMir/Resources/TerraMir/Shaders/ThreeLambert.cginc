// Lighting like the prototype's MeshLambertMaterial in three.js r160 (physically based light units, no tone
// mapping): the sun gives albedo * NdotL * sun, and a hemisphere light gives albedo * mix(ground, sky,
// .5 * N.y + .5). Bootstrap puts the light values in (already divided by pi, as three's BRDF_Lambert does):
// the sun as the directional light's colour, the hemisphere in _HemiSky and _HemiGround.
// Use: #pragma surface surf ThreeLambert ...; o.Gloss carries the face side (+1 or -1) for two-sided materials.
#ifndef TERRAMIR_THREE_LAMBERT
#define TERRAMIR_THREE_LAMBERT

#include "UnityGlobalIllumination.cginc"

float3 _HemiSky, _HemiGround;

inline fixed4 LightingThreeLambert(SurfaceOutput s, UnityGI gi)
{
    float3 n = s.Gloss < 0 ? -s.Normal : s.Normal;
    fixed4 c;
    c.rgb = s.Albedo * (gi.light.color * max(0, dot(n, gi.light.dir)) + gi.indirect.diffuse);
    c.a = s.Alpha;
    return c;
}

inline void LightingThreeLambert_GI(SurfaceOutput s, UnityGIInput data, inout UnityGI gi)
{
    gi = UnityGlobalIllumination(data, 1.0, s.Normal);
    float3 n = s.Gloss < 0 ? -s.Normal : s.Normal;
    gi.indirect.diffuse = lerp(_HemiGround, _HemiSky, .5 * n.y + .5);
}

#endif
