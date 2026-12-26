// Stand-in for UnityCG.cginc and UnityGlobalIllumination.cginc: only what the shaders of Resources/TerraMir/Shaders use.
#define fixed float
#define fixed2 float2
#define fixed3 float3
#define fixed4 float4
#define half float
#define half3 float3
#define half4 float4
#define UNITY_BRANCH
#define FOG_LINEAR 1
#define UNITY_VERTEX_INPUT_INSTANCE_ID
#define UNITY_SETUP_INSTANCE_ID(v)
#define UNITY_TRANSFER_INSTANCE_ID(a, b)
#define UNITY_INITIALIZE_OUTPUT(T, o) o = (T)0
#define UNITY_INSTANCING_BUFFER_START(n)
#define UNITY_INSTANCING_BUFFER_END(n)
#define UNITY_DEFINE_INSTANCED_PROP(T, n) static T n;
#define UNITY_ACCESS_INSTANCED_PROP(b, n) n
#define UNITY_FOG_COORDS(k) float fogCoord : TEXCOORD##k;
#define UNITY_TRANSFER_FOG(o, p) o.fogCoord = (p).w
#define UNITY_CALC_FOG_FACTOR_RAW(z) float unityFogFactor = (_Fog.y - (z)) / (_Fog.y - _Fog.x)
#define UNITY_APPLY_FOG_COLOR(z, c, f) c.rgb = lerp((f).rgb, c.rgb, saturate((_Fog.y - (z)) / (_Fog.y - _Fog.x)))
#define UNITY_APPLY_FOG(z, c) UNITY_APPLY_FOG_COLOR(z, c, unity_FogColor)
#define UNITY_DECLARE_DEPTH_TEXTURE(n) Texture2D n; SamplerState sampler##n
#define SAMPLE_DEPTH_TEXTURE_PROJ(n, u) n.Sample(sampler##n, (u).xy / (u).w).r
#define UNITY_PROJ_COORD(u) u

float4 _VP[4];          // rows of view-projection
float4 _View[4];        // rows of the view, z towards the eye
#define UNITY_MATRIX_V float4x4(_View[0], _View[1], _View[2], float4(0, 0, 0, 1))
float4 _Time, unity_FogColor, _Fog, _Clip;   // _Fog: start, end; _Clip: near, far
float3 _WorldSpaceCameraPos; float4 _ProjectionParams, _ScreenParams;
static float4x4 unity_ObjectToWorld;

float4 WorldToClip(float3 p) { float4 q = float4(p, 1); return float4(dot(_VP[0], q), dot(_VP[1], q), dot(_VP[2], q), dot(_VP[3], q)); }
float4 UnityObjectToClipPos(float4 p) { return WorldToClip(mul(unity_ObjectToWorld, float4(p.xyz, 1)).xyz); }
float4 UnityObjectToClipPos(float3 p) { return UnityObjectToClipPos(float4(p, 1)); }
float4 UnityWorldToClipPos(float3 p) { return WorldToClip(p); }
float3 UnityObjectToViewPos(float4 p) { float4 q = mul(unity_ObjectToWorld, float4(p.xyz, 1)); return float3(dot(_View[0], q), dot(_View[1], q), dot(_View[2], q)); }
float3 UnityObjectToWorldNormal(float3 n)
{
    float3 x = float3(unity_ObjectToWorld._m00, unity_ObjectToWorld._m10, unity_ObjectToWorld._m20), y = float3(unity_ObjectToWorld._m01, unity_ObjectToWorld._m11, unity_ObjectToWorld._m21), z = float3(unity_ObjectToWorld._m02, unity_ObjectToWorld._m12, unity_ObjectToWorld._m22);
    float3 r = cross(y, z) * n.x + cross(z, x) * n.y + cross(x, y) * n.z; r *= dot(cross(x, y), z) < 0 ? -1. : 1.; return r / max(1e-12, length(r));
}
float4 ComputeScreenPos(float4 p) { return float4(.5 * (p.x + p.w), .5 * (p.y + p.w), p.z, p.w); }
float LinearEyeDepth(float d) { return 2. * _Clip.x * _Clip.y / (_Clip.y + _Clip.x - (2. * d - 1.) * (_Clip.y - _Clip.x)); }

struct appdata_base { float4 vertex : POSITION; float3 normal : NORMAL; float4 texcoord : TEXCOORD0; };
struct appdata_full { float4 vertex : POSITION; float3 normal : NORMAL; float4 texcoord : TEXCOORD0; float4 texcoord1 : TEXCOORD1; fixed4 color : COLOR; };
