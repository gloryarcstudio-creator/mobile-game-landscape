struct SurfaceOutput { float3 Albedo, Normal, Emission; float Specular, Gloss, Alpha; };
struct UnityLight { float3 color, dir; };
struct UnityIndirect { float3 diffuse, specular; };
struct UnityGI { UnityLight light; UnityIndirect indirect; };
struct UnityGIInput { UnityLight light; float3 worldPos; float atten; };
UnityGI UnityGlobalIllumination(UnityGIInput d, float occlusion, float3 n) { UnityGI g = (UnityGI)0; g.light = d.light; g.light.color *= d.atten; return g; }
#define _WorldSpaceLightPos0 _SunDir
float4 _SunColor, _SunDir, _SpecColor, _MainTex_ST, _AmbientSky, _AmbientGround;
float4 _ShadowRows[4], _ShadowSize;      // _ShadowSize: 1 / size, strength, normal bias in metres, how far from the camera there are shadows
Texture2D _ShadowTex; SamplerState sampler_ShadowTex;
float Sunlit(float3 p, float3 n)
{
    float4 q = float4(p + n * _ShadowSize.z, 1); float3 s = float3(dot(_ShadowRows[0], q), dot(_ShadowRows[1], q), dot(_ShadowRows[2], q)) * .5 + .5;
    if (_ShadowSize.y <= 0. || any(s < 0.) || any(s > 1.) || distance(p, _WorldSpaceCameraPos) > _ShadowSize.w) return 1.;
    float lit = 0.; for (int j = -1; j <= 1; j++) for (int i = -1; i <= 1; i++) lit += _ShadowTex.SampleLevel(sampler_ShadowTex, s.xy + float2(float(i), float(j)) * _ShadowSize.x, 0.).r < s.z - .0006 ? 0. : 1.;
    return 1. - _ShadowSize.y * (1. - lit / 9.);
}
float4 LightingBlinnPhong(SurfaceOutput s, float3 view, UnityGI g)
{
    float3 h = normalize(g.light.dir + view); float d = max(0., dot(s.Normal, g.light.dir)), sp = pow(max(0., dot(s.Normal, h)), s.Specular * 128.) * s.Gloss;
    return float4(s.Albedo * g.light.color * d + g.light.color * _SpecColor.rgb * sp + s.Albedo * g.indirect.diffuse, s.Alpha);
}
