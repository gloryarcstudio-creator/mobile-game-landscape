// A stand-in for the part of UnityEngine the game's Runtime uses, enough to run the whole game without Unity: components, meshes, what is drawn, IMGUI, touches.
// It draws nothing: Rec keeps what the last frame asked for, for counts and for pictures (shot.js).
using System; using System.Collections.Generic; using System.IO; using System.Linq; using System.Reflection; using System.Text.Json; using System.Text.Json.Serialization.Metadata;
using UnityEngine.Rendering;
namespace UnityEngine.Rendering
{
    public enum ShadowCastingMode { Off, On, TwoSided, ShadowsOnly }
    public enum VertexAttribute { Position, Normal, Tangent, Color, TexCoord0, TexCoord1, TexCoord2, TexCoord3, TexCoord4, TexCoord5, TexCoord6, TexCoord7, BlendWeight, BlendIndices } public enum VertexAttributeFormat { Float32, Float16, UNorm8, SNorm8, UNorm16, SNorm16 } [Flags] public enum MeshUpdateFlags { Default = 0, DontValidateIndices = 1, DontResetBoneBounds = 2, DontNotifyMeshUsers = 4, DontRecalculateBounds = 8 }
    public struct VertexAttributeDescriptor { public VertexAttribute attribute; public VertexAttributeFormat format; public int dimension, stream; public VertexAttributeDescriptor(VertexAttribute a = VertexAttribute.Position, VertexAttributeFormat f = VertexAttributeFormat.Float32, int d = 3, int s = 0) { attribute = a; format = f; dimension = d; stream = s; } }
    public enum IndexFormat { UInt16, UInt32 }
    public enum AmbientMode { Skybox, Trilight, Flat = 3 }
    public enum CullMode { Off, Front, Back }
    public enum CompareFunction { Disabled, Never, Less, Equal, LessEqual, Greater, NotEqual, GreaterEqual, Always }
    public enum BlendMode { Zero, One, DstColor, SrcColor, OneMinusDstColor, SrcAlpha, OneMinusSrcColor, DstAlpha, OneMinusDstAlpha, SrcAlphaSaturate, OneMinusSrcAlpha }
    public static class GraphicsSettings { public static bool lightsUseLinearIntensity { get; set; } }
    public struct RenderTargetIdentifier { public RenderTexture To; public static implicit operator RenderTargetIdentifier(Texture t) => new RenderTargetIdentifier { To = t as RenderTexture }; }
    // what is drawn into a render texture is kept with it (Shot.cs)
    public class CommandBuffer
    {
        public struct Item { public Mesh mesh; public Matrix4x4 at; public Material mat; } public RenderTexture To; public Matrix4x4 View, Proj; public Color Back; public readonly List<Item> Items = new List<Item>(); public string name { get; set; }
        public void ClearRenderTarget(bool a, bool b, Color c) { Items.Clear(); Back = c; } public void DrawMesh(Mesh m, Matrix4x4 x, Material a, int s, int p) => Items.Add(new Item { mesh = m, at = x, mat = new Material(a) }); public void Release() { } public void SetRenderTarget(RenderTargetIdentifier t) => To = t.To; public void SetViewProjectionMatrices(Matrix4x4 a, Matrix4x4 b) { View = a; Proj = b; } public void Clear() => Items.Clear();
    }
}
namespace UnityEngine.SceneManagement
{
    public enum LoadSceneMode { Single, Additive }
    public struct Scene { public string name => "Main"; public int buildIndex => 0; }
    public static class SceneManager { public static event Events.UnityAction<Scene, LoadSceneMode> sceneLoaded; public static Scene GetActiveScene() => default; public static bool Asked; public static void LoadScene(int k) => Asked = true; public static void LoadScene(string k) => Asked = true; public static void Loaded() => sceneLoaded?.Invoke(default, LoadSceneMode.Single); }
}
namespace UnityEngine.Events { public delegate void UnityAction<A, B>(A a, B b); }
namespace UnityEngine
{
    [AttributeUsage(AttributeTargets.Class)] public class DefaultExecutionOrder : Attribute { public int order; public DefaultExecutionOrder(int o) { order = o; } }
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)] public class RequireComponent : Attribute { public Type t; public RequireComponent(Type a) { t = a; } }
    public enum RuntimeInitializeLoadType { AfterSceneLoad, BeforeSceneLoad }
    public class RuntimeInitializeOnLoadMethodAttribute : Attribute { public RuntimeInitializeOnLoadMethodAttribute(RuntimeInitializeLoadType t) { } }
    public class SerializeField : Attribute { }
    public class HideInInspector : Attribute { }
    public enum AnisotropicFiltering { Disable, Enable, ForceEnable } public enum CameraClearFlags { Skybox = 1, SolidColor, Depth, Nothing } public enum ColorSpace { Gamma, Linear } public enum DepthTextureMode { None, Depth }
    public enum EventType { MouseDown, MouseUp, MouseMove, MouseDrag, KeyDown, KeyUp, ScrollWheel, Repaint, Layout, Used = 12 } public enum FilterMode { Point, Bilinear, Trilinear } public enum FindObjectsSortMode { None, InstanceID }
    public enum FogMode { Linear = 1, Exponential } public enum FontStyle { Normal, Bold, Italic, BoldAndItalic } [Flags] public enum HideFlags { None, HideAndDontSave = 61, DontSave = 52 } public enum KeyCode { Escape = 27, Space = 32 }
    public enum LightShadows { None, Hard, Soft } public enum LightType { Spot, Directional, Point } public enum MeshTopology { Triangles, Quads = 2, Lines, LineStrip, Points } public enum RenderTextureFormat { ARGB32, Default = 7 } public enum RuntimePlatform { LinuxPlayer = 13, Android = 11, IPhonePlayer = 8 }
    public enum ScaleMode { StretchToFill, ScaleAndCrop, ScaleToFit } public enum ShadowQuality { Disable, HardOnly, All }
    public enum ShadowResolution { Low, Medium, High, VeryHigh } public enum TextAnchor { UpperLeft, UpperCenter, UpperRight, MiddleLeft, MiddleCenter, MiddleRight, LowerLeft, LowerCenter, LowerRight } public enum TextClipping { Overflow, Clip }
    public enum TextureFormat { RGBA32 = 4, ARGB32 = 5, RGB24 = 3 } public enum TextureWrapMode { Repeat, Clamp } public enum TouchPhase { Began, Moved, Stationary, Ended, Canceled }

    public static class Mathf
    { public static float Round(float v) => (float)Math.Round(v); public static float Ceil(float v) => (float)Math.Ceiling(v); 
        public static float DeltaAngle(float a, float b) { float d = (b - a) % 360; if (d < 0) d += 360; return d > 180 ? d - 360 : d; } public const float PI = (float)Math.PI, Rad2Deg = 180f / (float)Math.PI, Deg2Rad = (float)Math.PI / 180f, Infinity = float.PositiveInfinity, Epsilon = 1.401298E-45f;
        public static int Abs(int a) => Math.Abs(a); public static float Abs(float a) => Math.Abs(a); public static int CeilToInt(float a) => (int)Math.Ceiling(a); public static int FloorToInt(float a) => (int)Math.Floor(a); public static int RoundToInt(float a) => (int)Math.Round(a);
        public static int Clamp(int v, int a, int b) => v < a ? a : v > b ? b : v; public static float Clamp(float v, float a, float b) => v < a ? a : v > b ? b : v; public static float Clamp01(float v) => Clamp(v, 0, 1);
        public static float Cos(float a) => (float)Math.Cos(a); public static float Sin(float a) => (float)Math.Sin(a); public static float Tan(float a) => (float)Math.Tan(a); public static float Exp(float a) => (float)Math.Exp(a); public static float Sqrt(float a) => (float)Math.Sqrt(a); public static float Pow(float a, float b) => (float)Math.Pow(a, b); public static float Atan2(float a, float b) => (float)Math.Atan2(a, b);
        public static float Lerp(float a, float b, float t) => a + (b - a) * Clamp01(t); public static int Max(int a, int b) => a > b ? a : b; public static float Max(float a, float b) => a > b ? a : b; public static int Min(int a, int b) => a < b ? a : b; public static float Min(float a, float b) => a < b ? a : b;
        public static float MoveTowards(float a, float b, float d) => Math.Abs(b - a) <= d ? b : a + Math.Sign(b - a) * d;
        public static float Floor(float a) => (float)Math.Floor(a); public static float Repeat(float t, float l) => Clamp(t - Floor(t / l) * l, 0, l); public static float SmoothStep(float a, float b, float t) { t = Clamp01(t); t = -2 * t * t * t + 3 * t * t; return b * t + a * (1 - t); }
    }
    public struct Vector2
    {
        public float x, y; public Vector2(float x, float y) { this.x = x; this.y = y; } public static Vector2 zero => default; public static Vector2 one => new Vector2(1, 1); public float sqrMagnitude => x * x + y * y; public static float Dot(Vector2 a, Vector2 b) => a.x * b.x + a.y * b.y; public static Vector2 Lerp(Vector2 a, Vector2 b, float t) { t = Mathf.Clamp01(t); return new Vector2(a.x + (b.x - a.x) * t, a.y + (b.y - a.y) * t); } public float magnitude => (float)Math.Sqrt(x * x + y * y);
        public static Vector2 operator +(Vector2 a, Vector2 b) => new Vector2(a.x + b.x, a.y + b.y); public static Vector2 operator -(Vector2 a, Vector2 b) => new Vector2(a.x - b.x, a.y - b.y); public static Vector2 operator *(Vector2 a, float k) => new Vector2(a.x * k, a.y * k); public static Vector2 operator /(Vector2 a, float k) => new Vector2(a.x / k, a.y / k);
        public static bool operator ==(Vector2 a, Vector2 b) => a.x == b.x && a.y == b.y; public static bool operator !=(Vector2 a, Vector2 b) => !(a == b); public override bool Equals(object o) => o is Vector2 b && this == b; public override int GetHashCode() => HashCode.Combine(x, y);
        public static implicit operator Vector3(Vector2 a) => new Vector3(a.x, a.y, 0); public static implicit operator Vector2(Vector3 a) => new Vector2(a.x, a.y); public static float Distance(Vector2 a, Vector2 b) => (a - b).magnitude;
    }
    public struct Vector3
    {
        public float x, y, z; public Vector3(float x, float y, float z) { this.x = x; this.y = y; this.z = z; } public Vector3(float x, float y) { this.x = x; this.y = y; z = 0; }
        public static Vector3 positiveInfinity => new Vector3(float.PositiveInfinity, float.PositiveInfinity, float.PositiveInfinity); public static Vector3 negativeInfinity => new Vector3(float.NegativeInfinity, float.NegativeInfinity, float.NegativeInfinity); public static Vector3 zero => default; public static Vector3 one => new Vector3(1, 1, 1); public static Vector3 up => new Vector3(0, 1, 0); public static Vector3 down => new Vector3(0, -1, 0); public static Vector3 left => new Vector3(-1, 0, 0); public static Vector3 right => new Vector3(1, 0, 0); public static Vector3 forward => new Vector3(0, 0, 1); public static Vector3 back => new Vector3(0, 0, -1);
        public float sqrMagnitude => x * x + y * y + z * z; public float magnitude => (float)Math.Sqrt(sqrMagnitude); public Vector3 normalized { get { float m = magnitude; return m > 1e-5f ? this / m : zero; } }
        public static Vector3 operator +(Vector3 a, Vector3 b) => new Vector3(a.x + b.x, a.y + b.y, a.z + b.z); public static Vector3 operator -(Vector3 a, Vector3 b) => new Vector3(a.x - b.x, a.y - b.y, a.z - b.z); public static Vector3 operator -(Vector3 a) => new Vector3(-a.x, -a.y, -a.z);
        public static Vector3 operator *(Vector3 a, float k) => new Vector3(a.x * k, a.y * k, a.z * k); public static Vector3 operator *(float k, Vector3 a) => a * k; public static Vector3 operator /(Vector3 a, float k) => new Vector3(a.x / k, a.y / k, a.z / k);
        public static bool operator ==(Vector3 a, Vector3 b) => (a - b).sqrMagnitude < 9.99999944E-11f; public static bool operator !=(Vector3 a, Vector3 b) => !(a == b); public override bool Equals(object o) => o is Vector3 b && x == b.x && y == b.y && z == b.z; public override int GetHashCode() => HashCode.Combine(x, y, z);
        public static Vector3 Min(Vector3 a, Vector3 b) => new Vector3(Math.Min(a.x, b.x), Math.Min(a.y, b.y), Math.Min(a.z, b.z)); public static Vector3 Max(Vector3 a, Vector3 b) => new Vector3(Math.Max(a.x, b.x), Math.Max(a.y, b.y), Math.Max(a.z, b.z)); public static float Dot(Vector3 a, Vector3 b) => a.x * b.x + a.y * b.y + a.z * b.z; public static Vector3 Cross(Vector3 a, Vector3 b) => new Vector3(a.y * b.z - a.z * b.y, a.z * b.x - a.x * b.z, a.x * b.y - a.y * b.x); public static Vector3 Scale(Vector3 a, Vector3 b) => new Vector3(a.x * b.x, a.y * b.y, a.z * b.z);
        public static Vector3 Lerp(Vector3 a, Vector3 b, float t) => a + (b - a) * Mathf.Clamp01(t); public static float Distance(Vector3 a, Vector3 b) => (a - b).magnitude;
    }
    public struct Vector4
    {
        public float x, y, z, w; public Vector4(float x, float y, float z, float w = 0) { this.x = x; this.y = y; this.z = z; this.w = w; } public static Vector4 one => new Vector4(1, 1, 1, 1); public static Vector4 zero => default;
        public static Vector4 Lerp(Vector4 a, Vector4 b, float t) { t = Mathf.Clamp01(t); return new Vector4(a.x + (b.x - a.x) * t, a.y + (b.y - a.y) * t, a.z + (b.z - a.z) * t, a.w + (b.w - a.w) * t); }
        public static implicit operator Vector3(Vector4 a) => new Vector3(a.x, a.y, a.z); public static implicit operator Vector4(Vector3 a) => new Vector4(a.x, a.y, a.z, 0); public static Vector4 operator *(Vector4 a, float k) => new Vector4(a.x * k, a.y * k, a.z * k, a.w * k);
    }
    public struct Color
    {
        public float r, g, b, a; public Color(float r, float g, float b, float a = 1) { this.r = r; this.g = g; this.b = b; this.a = a; } public static Color white => new Color(1, 1, 1); public static Color black => new Color(0, 0, 0); public static Color clear => default;
        static float L(float c) => c <= .04045f ? c / 12.92f : (float)Math.Pow((c + .055f) / 1.055f, 2.4); static float G(float c) => c <= .0031308f ? c * 12.92f : 1.055f * (float)Math.Pow(c, 1 / 2.4) - .055f;
        public Color linear => new Color(L(r), L(g), L(b), a); public Color gamma => new Color(G(r), G(g), G(b), a); public static Color Lerp(Color p, Color q, float t) { t = Mathf.Clamp01(t); return new Color(p.r + (q.r - p.r) * t, p.g + (q.g - p.g) * t, p.b + (q.b - p.b) * t, p.a + (q.a - p.a) * t); }
        public static implicit operator Vector4(Color c) => new Vector4(c.r, c.g, c.b, c.a); public static implicit operator Color(Vector4 c) => new Color(c.x, c.y, c.z, c.w); public static Color operator *(Color c, float k) => new Color(c.r * k, c.g * k, c.b * k, c.a * k); public static Color operator *(Color c, Color k) => new Color(c.r * k.r, c.g * k.g, c.b * k.b, c.a * k.a);
        public static bool operator ==(Color a, Color b) => a.r == b.r && a.g == b.g && a.b == b.b && a.a == b.a; public static bool operator !=(Color a, Color b) => !(a == b); public override bool Equals(object o) => o is Color b && this == b; public override int GetHashCode() => HashCode.Combine(r, g, b, a);
    }
    public struct Color32 { public byte r, g, b, a; public Color32(byte r, byte g, byte b, byte a) { this.r = r; this.g = g; this.b = b; this.a = a; } static byte B(float v) => (byte)Math.Round(Mathf.Clamp01(v) * 255); public static implicit operator Color32(Color c) => new Color32(B(c.r), B(c.g), B(c.b), B(c.a)); public static implicit operator Color(Color32 c) => new Color(c.r / 255f, c.g / 255f, c.b / 255f, c.a / 255f); }
    public struct Quaternion
    {
        public static float Angle(Quaternion a, Quaternion b) { float d = Math.Abs(a.x * b.x + a.y * b.y + a.z * b.z + a.w * b.w); return d > .999999f ? 0 : (float)(2 * Math.Acos(Math.Min(1f, d)) * 180 / Math.PI); }
        public static Quaternion Slerp(Quaternion a, Quaternion b, float t) { t = t < 0 ? 0 : t > 1 ? 1 : t; float d = a.x * b.x + a.y * b.y + a.z * b.z + a.w * b.w, s = d < 0 ? -t : t, r = 1 - t; if (d < 0) d = -d; if (d < .9995f) { float w = (float)Math.Acos(d), n = (float)Math.Sin(w); r = (float)Math.Sin((1 - t) * w) / n; s = (float)Math.Sin(t * w) / n * Math.Sign(s == 0 ? 1 : s); } var q = new Quaternion(r * a.x + s * b.x, r * a.y + s * b.y, r * a.z + s * b.z, r * a.w + s * b.w); float l = (float)Math.Sqrt(q.x * q.x + q.y * q.y + q.z * q.z + q.w * q.w); return new Quaternion(q.x / l, q.y / l, q.z / l, q.w / l); }
        public float x, y, z, w; public Quaternion(float x, float y, float z, float w) { this.x = x; this.y = y; this.z = z; this.w = w; } public static Quaternion identity => new Quaternion(0, 0, 0, 1);
        public static Quaternion AngleAxis(float deg, Vector3 a) { a = a.normalized; double h = deg * Math.PI / 360, s = Math.Sin(h); return new Quaternion((float)(a.x * s), (float)(a.y * s), (float)(a.z * s), (float)Math.Cos(h)); }
        public static Quaternion Euler(float x, float y, float z) => AngleAxis(y, Vector3.up) * AngleAxis(x, Vector3.right) * AngleAxis(z, Vector3.forward);
        public static Quaternion operator *(Quaternion a, Quaternion b) => new Quaternion(a.w * b.x + a.x * b.w + a.y * b.z - a.z * b.y, a.w * b.y + a.y * b.w + a.z * b.x - a.x * b.z, a.w * b.z + a.z * b.w + a.x * b.y - a.y * b.x, a.w * b.w - a.x * b.x - a.y * b.y - a.z * b.z);
        public static Vector3 operator *(Quaternion q, Vector3 v) { var u = new Vector3(q.x, q.y, q.z); var t = Vector3.Cross(u, v) * 2; return v + t * q.w + Vector3.Cross(u, t); }
        public static Quaternion FromToRotation(Vector3 a, Vector3 b) { a = a.normalized; b = b.normalized; float d = Vector3.Dot(a, b); if (d > .999999f) return identity; if (d < -.999999f) { var o = Vector3.Cross(Vector3.right, a); if (o.sqrMagnitude < 1e-6f) o = Vector3.Cross(Vector3.up, a); return AngleAxis(180, o); } var c = Vector3.Cross(a, b); float s = (float)Math.Sqrt((1 + d) * 2); return new Quaternion(c.x / s, c.y / s, c.z / s, s / 2); }
        public static Quaternion LookRotation(Vector3 f) => LookRotation(f, Vector3.up);
        public static Quaternion LookRotation(Vector3 f, Vector3 up)
        {
            f = f.normalized; if (f.sqrMagnitude < 1e-9f) return identity; var r = Vector3.Cross(up, f); if (r.sqrMagnitude < 1e-9f) return FromToRotation(Vector3.forward, f); r = r.normalized; var u = Vector3.Cross(f, r);
            float t = r.x + u.y + f.z; if (t > 0) { float s = (float)Math.Sqrt(t + 1) * 2; return new Quaternion((u.z - f.y) / s, (f.x - r.z) / s, (r.y - u.x) / s, s / 4); }
            if (r.x > u.y && r.x > f.z) { float s = (float)Math.Sqrt(1 + r.x - u.y - f.z) * 2; return new Quaternion(s / 4, (u.x + r.y) / s, (f.x + r.z) / s, (u.z - f.y) / s); }
            if (u.y > f.z) { float s = (float)Math.Sqrt(1 + u.y - r.x - f.z) * 2; return new Quaternion((u.x + r.y) / s, s / 4, (f.y + u.z) / s, (f.x - r.z) / s); }
            { float s = (float)Math.Sqrt(1 + f.z - r.x - u.y) * 2; return new Quaternion((f.x + r.z) / s, (f.y + u.z) / s, s / 4, (r.y - u.x) / s); }
        }
        public static Quaternion Inverse(Quaternion q) => new Quaternion(-q.x, -q.y, -q.z, q.w);
    }
    public struct Matrix4x4
    {
        public float m00, m10, m20, m30, m01, m11, m21, m31, m02, m12, m22, m32, m03, m13, m23, m33; public static Matrix4x4 identity => new Matrix4x4 { m00 = 1, m11 = 1, m22 = 1, m33 = 1 }; public static Matrix4x4 zero => default;
        public Matrix4x4(Vector4 a, Vector4 b, Vector4 c, Vector4 d) { m00 = a.x; m10 = a.y; m20 = a.z; m30 = a.w; m01 = b.x; m11 = b.y; m21 = b.z; m31 = b.w; m02 = c.x; m12 = c.y; m22 = c.z; m32 = c.w; m03 = d.x; m13 = d.y; m23 = d.z; m33 = d.w; }
        public static Matrix4x4 operator *(Matrix4x4 a, Matrix4x4 b) => new Matrix4x4
        {
            m00 = a.m00 * b.m00 + a.m01 * b.m10 + a.m02 * b.m20 + a.m03 * b.m30, m01 = a.m00 * b.m01 + a.m01 * b.m11 + a.m02 * b.m21 + a.m03 * b.m31, m02 = a.m00 * b.m02 + a.m01 * b.m12 + a.m02 * b.m22 + a.m03 * b.m32, m03 = a.m00 * b.m03 + a.m01 * b.m13 + a.m02 * b.m23 + a.m03 * b.m33,
            m10 = a.m10 * b.m00 + a.m11 * b.m10 + a.m12 * b.m20 + a.m13 * b.m30, m11 = a.m10 * b.m01 + a.m11 * b.m11 + a.m12 * b.m21 + a.m13 * b.m31, m12 = a.m10 * b.m02 + a.m11 * b.m12 + a.m12 * b.m22 + a.m13 * b.m32, m13 = a.m10 * b.m03 + a.m11 * b.m13 + a.m12 * b.m23 + a.m13 * b.m33,
            m20 = a.m20 * b.m00 + a.m21 * b.m10 + a.m22 * b.m20 + a.m23 * b.m30, m21 = a.m20 * b.m01 + a.m21 * b.m11 + a.m22 * b.m21 + a.m23 * b.m31, m22 = a.m20 * b.m02 + a.m21 * b.m12 + a.m22 * b.m22 + a.m23 * b.m32, m23 = a.m20 * b.m03 + a.m21 * b.m13 + a.m22 * b.m23 + a.m23 * b.m33,
            m30 = a.m30 * b.m00 + a.m31 * b.m10 + a.m32 * b.m20 + a.m33 * b.m30, m31 = a.m30 * b.m01 + a.m31 * b.m11 + a.m32 * b.m21 + a.m33 * b.m31, m32 = a.m30 * b.m02 + a.m31 * b.m12 + a.m32 * b.m22 + a.m33 * b.m32, m33 = a.m30 * b.m03 + a.m31 * b.m13 + a.m32 * b.m23 + a.m33 * b.m33
        };
        public Vector4 GetColumn(int k) => k == 0 ? new Vector4(m00, m10, m20, m30) : k == 1 ? new Vector4(m01, m11, m21, m31) : k == 2 ? new Vector4(m02, m12, m22, m32) : new Vector4(m03, m13, m23, m33);
        public void SetColumn(int k, Vector4 v) { if (k == 0) { m00 = v.x; m10 = v.y; m20 = v.z; m30 = v.w; } else if (k == 1) { m01 = v.x; m11 = v.y; m21 = v.z; m31 = v.w; } else if (k == 2) { m02 = v.x; m12 = v.y; m22 = v.z; m32 = v.w; } else { m03 = v.x; m13 = v.y; m23 = v.z; m33 = v.w; } }
        public Vector3 MultiplyPoint3x4(Vector3 p) => new Vector3(m00 * p.x + m01 * p.y + m02 * p.z + m03, m10 * p.x + m11 * p.y + m12 * p.z + m13, m20 * p.x + m21 * p.y + m22 * p.z + m23); public Vector3 MultiplyVector(Vector3 p) => new Vector3(m00 * p.x + m01 * p.y + m02 * p.z, m10 * p.x + m11 * p.y + m12 * p.z, m20 * p.x + m21 * p.y + m22 * p.z);
        public static Matrix4x4 Translate(Vector3 v) { var m = identity; m.m03 = v.x; m.m13 = v.y; m.m23 = v.z; return m; } public static Matrix4x4 Scale(Vector3 v) => new Matrix4x4 { m00 = v.x, m11 = v.y, m22 = v.z, m33 = 1 };
        public static Matrix4x4 Rotate(Quaternion q) { float x = q.x * 2, y = q.y * 2, z = q.z * 2, xx = q.x * x, yy = q.y * y, zz = q.z * z, xy = q.x * y, xz = q.x * z, yz = q.y * z, wx = q.w * x, wy = q.w * y, wz = q.w * z; return new Matrix4x4 { m00 = 1 - (yy + zz), m10 = xy + wz, m20 = xz - wy, m01 = xy - wz, m11 = 1 - (xx + zz), m21 = yz + wx, m02 = xz + wy, m12 = yz - wx, m22 = 1 - (xx + yy), m33 = 1 }; }
        public static Matrix4x4 TRS(Vector3 t, Quaternion q, Vector3 s) { var m = Rotate(q); m.m00 *= s.x; m.m10 *= s.x; m.m20 *= s.x; m.m01 *= s.y; m.m11 *= s.y; m.m21 *= s.y; m.m02 *= s.z; m.m12 *= s.z; m.m22 *= s.z; m.m03 = t.x; m.m13 = t.y; m.m23 = t.z; return m; }
        System.Numerics.Matrix4x4 N => new System.Numerics.Matrix4x4(m00, m10, m20, m30, m01, m11, m21, m31, m02, m12, m22, m32, m03, m13, m23, m33);
        public Matrix4x4 inverse { get { System.Numerics.Matrix4x4.Invert(N, out var i); return new Matrix4x4 { m00 = i.M11, m10 = i.M12, m20 = i.M13, m30 = i.M14, m01 = i.M21, m11 = i.M22, m21 = i.M23, m31 = i.M24, m02 = i.M31, m12 = i.M32, m22 = i.M33, m32 = i.M34, m03 = i.M41, m13 = i.M42, m23 = i.M43, m33 = i.M44 }; } }
        public static Matrix4x4 Perspective(float fov, float asp, float n, float f) { float t = 1 / Mathf.Tan(fov * Mathf.Deg2Rad / 2); return new Matrix4x4 { m00 = t / asp, m11 = t, m22 = -(f + n) / (f - n), m23 = -2 * f * n / (f - n), m32 = -1 }; }
        public float[] Flat() => new[] { m00, m10, m20, m30, m01, m11, m21, m31, m02, m12, m22, m32, m03, m13, m23, m33 };
    }
    public struct Bounds { public void Encapsulate(Bounds o) { var lo = Vector3.Min(min, o.min); var hi = Vector3.Max(max, o.max); this = new Bounds((lo + hi) * .5f, hi - lo); } public float SqrDistance(Vector3 p) { var a = min; var b = max; float x = Math.Max(0, Math.Max(a.x - p.x, p.x - b.x)), y = Math.Max(0, Math.Max(a.y - p.y, p.y - b.y)), z = Math.Max(0, Math.Max(a.z - p.z, p.z - b.z)); return x * x + y * y + z * z; } public Vector3 center { get; set; } public Vector3 extents { get; set; } public Vector3 size => extents * 2; public Vector3 min => center - extents; public Vector3 max => center + extents; public Bounds(Vector3 c, Vector3 s) { center = c; extents = s * .5f; } }
    public struct Plane { public Vector3 normal; public float distance; }
    public struct Ray { public Vector3 origin { get; set; } public Vector3 direction { get; set; } public Ray(Vector3 o, Vector3 d) { origin = o; direction = d.normalized; } }
    public struct Rect : IEquatable<Rect>
    {
        public static bool operator ==(Rect a, Rect b) => a.Equals(b); public static bool operator !=(Rect a, Rect b) => !a.Equals(b); public bool Equals(Rect b) => x == b.x && y == b.y && width == b.width && height == b.height; public override bool Equals(object o) => o is Rect b && Equals(b); public override int GetHashCode() => (x, y, width, height).GetHashCode();
        public float x { get; set; } public float y { get; set; } public float width { get; set; } public float height { get; set; } public Rect(float x, float y, float w, float h) { this.x = x; this.y = y; width = w; height = h; }
        public float xMin => x; public float yMin => y; public float xMax => x + width; public float yMax => y + height; public Vector2 center => new Vector2(x + width / 2, y + height / 2); public bool Overlaps(Rect o) => o.xMax > xMin && o.xMin < xMax && o.yMax > yMin && o.yMin < yMax; public bool Contains(Vector2 p) => p.x >= x && p.x < xMax && p.y >= y && p.y < yMax; public bool Contains(Vector3 p) => Contains((Vector2)p);
    }
    public class RectOffset { public int left { get; set; } public int right { get; set; } public int top { get; set; } public int bottom { get; set; } public RectOffset() { } public RectOffset(int l, int r, int t, int b) { left = l; right = r; top = t; bottom = b; } public int horizontal => left + right; public int vertical => top + bottom; }
    public static class Random { static readonly System.Random R = new System.Random(5); public static float value => (float)R.NextDouble(); public static float Range(float a, float b) => a + (b - a) * value; public static int Range(int a, int b) => R.Next(a, b); }
    // step U1082: the engine may be asked by the main thread only (Runtime/Forge and Hands work beside it)
    public static class MainThread { static readonly int own = Environment.CurrentManagedThreadId; public static bool Here => Environment.CurrentManagedThreadId == own; public static void Only(string what) { if (!Here) throw new InvalidOperationException(what + " can only be called from the main thread."); } }
    public static class Time
    {
        static float dt, t, udt, ut; static int n; public static float deltaTime { get { MainThread.Only("get_deltaTime"); return dt; } set => dt = value; } public static float time { get { MainThread.Only("get_time"); return t; } set => t = value; }
        public static float unscaledDeltaTime { get { MainThread.Only("get_unscaledDeltaTime"); return udt; } set => udt = value; } public static float unscaledTime { get { MainThread.Only("get_unscaledTime"); return ut; } set => ut = value; } public static int frameCount { get { MainThread.Only("get_frameCount"); return n; } set => n = value; }
    }
    public enum LogType { Error, Assert, Warning, Log, Exception }
    public static class Debug { public static readonly List<string> Bad = new List<string>(); public static void Log(object o) => Console.WriteLine("log: " + o); public static void LogWarning(object o) => Console.WriteLine("warning: " + o); public static void LogError(object o) { Bad.Add("" + o); Console.WriteLine("ERROR: " + o); Application.Told("" + o, LogType.Error); } }

    public class Object
    {
        static int ids; public readonly int id = ++ids; public bool dead; string called = ""; public string name { get { MainThread.Only("GetName"); return called; } set { MainThread.Only("SetName"); called = value; } } public HideFlags hideFlags { get; set; } public int GetInstanceID() => id;
        public static bool operator ==(Object a, Object b) => ReferenceEquals(a, b) || (a is null || a.dead) && (b is null || b.dead); public static bool operator !=(Object a, Object b) => !(a == b); public override bool Equals(object o) => o is Object b ? this == b : o == null && dead; public override int GetHashCode() => id; public static implicit operator bool(Object o) => o != null;
        public static void Destroy(Object o) { if (o is null || o.dead) return; Engine.Dead.Add(o); } public static void Destroy(Object o, float t) { if (o is null || o.dead) return; if (t > 0) Engine.Soon.Add((o, Time.time + t)); else Destroy(o); } public static void DestroyImmediate(Object o) => Destroy(o);
        public static T FindAnyObjectByType<T>() where T : Object => FindFirstObjectByType<T>(); public static T FindFirstObjectByType<T>() where T : Object { foreach (var c in Engine.All) if (c is T t && !c.dead) return t; return null; }
        public static T[] FindObjectsByType<T>(FindObjectsSortMode m) where T : Object => Engine.All.Where(c => c is T && !c.dead).Select(c => (T)(Object)c).ToArray();
    }
    public class Component : Object { public GameObject gameObject { get; internal set; } public Transform transform => gameObject.transform; public T GetComponent<T>() where T : class => gameObject.GetComponent<T>(); }
    public class Behaviour : Component { public bool enabled { get; set; } = true; }
    public class MonoBehaviour : Behaviour { public object StartCoroutine(System.Collections.IEnumerator r) { for (int n = 0; n < 1000 && r.MoveNext(); n++) ; return null; } }   // at once
    public class Transform : Component
    {
        public Transform parent; public Vector3 localPosition { get; set; } public Quaternion localRotation { get; set; } = Quaternion.identity; public Vector3 localScale { get; set; } = Vector3.one; public readonly List<Transform> kids = new List<Transform>();
        public Matrix4x4 localToWorldMatrix { get { var m = Matrix4x4.TRS(localPosition, localRotation, localScale); return parent is null ? m : parent.localToWorldMatrix * m; } }
        public Vector3 position { get => parent is null ? localPosition : (Vector3)localToWorldMatrix.GetColumn(3); set => localPosition = parent is null ? value : parent.localToWorldMatrix.inverse.MultiplyPoint3x4(value); }
        public Quaternion rotation { get => parent is null ? localRotation : parent.rotation * localRotation; set => localRotation = parent is null ? value : Quaternion.Inverse(parent.rotation) * value; }
        public Vector3 forward => rotation * Vector3.forward; public Vector3 right => rotation * Vector3.right; public Vector3 up => rotation * Vector3.up; public void LookAt(Vector3 p) => rotation = Quaternion.LookRotation(p - position); public void SetPositionAndRotation(Vector3 p, Quaternion q) { position = p; rotation = q; }
        public void SetParent(Transform p, bool stay = true) { var w = position; var r = rotation; parent?.kids.Remove(this); parent = p; p?.kids.Add(this); if (stay) { position = w; rotation = r; } }
    }
    public class GameObject : Object
    {
        public readonly List<Component> Parts = new List<Component>(); public Transform transform { get; } public bool activeSelf { get; private set; } = true; public string tag { get; set; } = ""; public int layer { get; set; } public bool activeInHierarchy { get { for (var t = transform; t is object; t = t.parent) if (!t.gameObject.activeSelf) return false; return true; } }
        public GameObject(string n = "") { name = n; transform = new Transform { gameObject = this }; Parts.Add(transform); Engine.All.Add(transform); }
        public GameObject(string n, params Type[] p) : this(n) { foreach (var t in p) Add(t); }
        Component Add(Type t)
        {
            foreach (RequireComponent r in t.GetCustomAttributes(typeof(RequireComponent), true)) if (!Parts.Any(p => r.t.IsInstanceOfType(p))) Add(r.t);
            var c = (Component)Activator.CreateInstance(t, true); c.gameObject = this; c.name = name; Parts.Add(c); Engine.All.Add(c); if (c is MonoBehaviour b) Engine.Born(b); return c;
        }
        public T AddComponent<T>() where T : Component => (T)Add(typeof(T)); public T GetComponent<T>() where T : class { foreach (var p in Parts) if (p is T t && !p.dead) return t; return null; } public void SetActive(bool on) => activeSelf = on;
    }
    // the player's loop: Awake at once, Start before the first Update, Update, LateUpdate, what is drawn, OnGUI
    public static class Engine
    {
        public sealed class Life { public MonoBehaviour b; public int order; public Action start, update, late, gui; public bool begun; public double ms, lateMs, guiMs, max; public int heavy; public long bytes; }
        public static readonly List<Component> All = new List<Component>(); public static readonly List<Object> Dead = new List<Object>(); public static List<Life> Lives = new List<Life>(); public static readonly List<string> Errors = new List<string>(); public static bool Clock;
        static Action Do(MonoBehaviour b, string n) { for (var t = b.GetType(); t != typeof(MonoBehaviour); t = t.BaseType) { var m = t.GetMethod(n, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly, null, Type.EmptyTypes, null); if (m != null) return (Action)m.CreateDelegate(typeof(Action), b); } return null; }
        public static void Born(MonoBehaviour b)
        {
            Try(b, "Awake", Do(b, "Awake")); Try(b, "OnEnable", Do(b, "OnEnable"));
            var l = new Life { b = b, order = ((DefaultExecutionOrder)Attribute.GetCustomAttribute(b.GetType(), typeof(DefaultExecutionOrder)))?.order ?? 0, start = Do(b, "Start"), update = Do(b, "Update"), late = Do(b, "LateUpdate"), gui = Do(b, "OnGUI") };
            int k = Lives.Count; while (k > 0 && Lives[k - 1].order > l.order) k--; Lives.Insert(k, l);
        }
        // starts=1: how long each behaviour takes to wake and to start, without those it adds itself (step U863)
        public static readonly Dictionary<string, double> Starts = new Dictionary<string, double>(); static double inner;
        static void Try(MonoBehaviour b, string what, Action a)
        {
            if (what != "Awake" && what != "Start" && what != "OnEnable") { Dare(b, what, a); return; }
            double was = inner; inner = 0; var jit = System.Runtime.JitInfo.GetCompilationTime(true); long t = System.Diagnostics.Stopwatch.GetTimestamp(); Dare(b, what, a); double ms = (System.Diagnostics.Stopwatch.GetTimestamp() - t) * 1000.0 / System.Diagnostics.Stopwatch.Frequency - (System.Runtime.JitInfo.GetCompilationTime(true) - jit).TotalMilliseconds; string n = b.GetType().Name + "." + what; Starts[n] = (Starts.TryGetValue(n, out double had) ? had : 0) + ms - inner; inner = was + ms;
        }
        static void Dare(MonoBehaviour b, string what, Action a) { if (a == null) return; try { a(); } catch (Exception e) { while (e is System.Reflection.TargetInvocationException && e.InnerException != null) e = e.InnerException; string s = b.GetType().Name + "." + what + ": " + e.GetType().Name + " " + e.Message + "\n" + string.Join("\n", (e.StackTrace ?? "").Split('\n').Take(6)); if (!Errors.Contains(s)) { Errors.Add(s); Console.WriteLine("EXCEPTION at " + Time.time + " " + s); } } }
        static bool On(Life l) => !l.b.dead && l.b.enabled && l.b.gameObject.activeInHierarchy;
        static readonly string Heavy = Environment.GetEnvironmentVariable("HEAVY");      // HEAVY=CLASS (step U974): the frames in which this component makes more than 16 KB
        static double Run(Life l, string what, Action a) { if (!Clock) { Try(l.b, what, a); return 0; } var jit = System.Runtime.JitInfo.GetCompilationTime(true); long m = GC.GetAllocatedBytesForCurrentThread(), t = System.Diagnostics.Stopwatch.GetTimestamp(); Try(l.b, what, a); double ms = (System.Diagnostics.Stopwatch.GetTimestamp() - t) * 1000.0 / System.Diagnostics.Stopwatch.Frequency - (System.Runtime.JitInfo.GetCompilationTime(true) - jit).TotalMilliseconds; long made = GC.GetAllocatedBytesForCurrentThread() - m; if (!Rec.Keep) { l.bytes += made; if (made > 16384) l.heavy++; if (made > 16384 && l.b.GetType().Name == Heavy) Console.WriteLine($"heavy {Heavy} {what} at {Time.time:0.00}: {made / 1024} KB, {ms:0.0} ms"); } if (ms > l.max) l.max = ms; return ms; }
        public static double Frame(float dt)
        {
            Time.deltaTime = Time.unscaledDeltaTime = dt; Time.time += dt; Time.unscaledTime += dt; Time.frameCount++; Rec.Clear(); long t0 = System.Diagnostics.Stopwatch.GetTimestamp();
            var L = Lives.ToArray(); foreach (var l in L) if (!l.begun && On(l)) { l.begun = true; Try(l.b, "Start", l.start); }
            foreach (var l in L) if (l.update != null && l.begun && On(l)) l.ms += Run(l, "Update", l.update);
            foreach (var l in L) if (l.late != null && l.begun && On(l)) l.lateMs += Run(l, "LateUpdate", l.late);
            double ms = (System.Diagnostics.Stopwatch.GetTimestamp() - t0) * 1000.0 / System.Diagnostics.Stopwatch.Frequency; Input.Next(); Bury(); return ms;
        }
        public static void Gui(EventType kind, Vector2 at = default, Vector2 by = default)
        {
            GUI.Begin(kind, at); Event.current.delta = by; foreach (var l in Lives.ToArray()) if (l.gui != null && l.begun && On(l)) l.guiMs += Run(l, "OnGUI", l.gui);
        }
        // what is destroyed is gone before the frame is drawn: a mesh or a material of this very frame is missing there, and the thing is not seen, or pink all over (step U1212: a house as its roof came back)
        public static readonly List<(Object o, float at)> Soon = new List<(Object, float)>(); static readonly HashSet<string> pink = new HashSet<string>();
        static void Bury() { for (int k = Soon.Count - 1; k >= 0; k--) if (Soon[k].at <= Time.time) { Dead.Add(Soon[k].o); Soon.RemoveAt(k); } foreach (var o in Dead) { if (o.dead) continue; if ((o is Material || o is Mesh) && Rec.Seen.Contains(o.id) && pink.Add(o.name)) Debug.LogError("drawn and destroyed in one frame: " + o.name); if (o is GameObject g) Kill(g); else { o.dead = true; if (o is MonoBehaviour b) Try(b, "OnDestroy", Do(b, "OnDestroy")); } } if (Dead.Count > 0) { All.RemoveAll(c => c.dead); Lives.RemoveAll(l => l.b.dead); Dead.Clear(); } }
        static void Kill(GameObject g) { foreach (var k in g.transform.kids.ToArray()) Kill(k.gameObject); foreach (var c in g.Parts) { if (c is MonoBehaviour b) { Try(b, "OnDisable", Do(b, "OnDisable")); Try(b, "OnDestroy", Do(b, "OnDestroy")); } c.dead = true; } g.dead = true; g.transform.parent?.kids.Remove(g.transform); }
        public static void Clear() { foreach (var c in All.ToArray()) if (c is Transform t && !t.dead && t.parent is null) Kill(t.gameObject); All.Clear(); Lives.Clear(); Dead.Clear(); Soon.Clear(); }
    }
    // what a frame asked to be drawn
    public static class Rec
    {
        public struct Draw { public Mesh mesh; public int part, n, layer; public Material mat; public Matrix4x4[] at; public MaterialPropertyBlock props; public bool cast, receive; }
        public static readonly List<Draw> Draws = new List<Draw>(); public static Action<Mesh, Matrix4x4[], int> Watch; public static Action<Mesh, Material> Made; public static bool Keep; public static int Calls, Instances; public static long Tris; public static readonly Dictionary<string, int[]> By = new Dictionary<string, int[]>();
        public static readonly HashSet<int> Seen = new HashSet<int>(); public static void Clear() { Draws.Clear(); Seen.Clear(); Calls = Instances = 0; Tris = 0; By.Clear(); }
        public static void Add(Mesh m, int part, Material a, Matrix4x4[] at, int n, MaterialPropertyBlock p, ShadowCastingMode c, bool r)
        { Mesh.Shown?.Add(m);
            if (m == null) throw new ArgumentNullException("mesh"); if (a == null) throw new ArgumentNullException("material"); if (n > 1023) throw new ArgumentOutOfRangeException("count " + n + " > 1023 for " + m.name); if (at.Length < n) throw new ArgumentOutOfRangeException("matrices"); if (n <= 0) return;
            Watch?.Invoke(m, at, n); Made?.Invoke(m, a); Seen.Add(m.id); Seen.Add(a.id); Calls++; Instances += n; int t = m.Tris(part) * n; Tris += t; if (!Keep) return;
            if (!By.TryGetValue(m.name, out var v)) By[m.name] = v = new int[3]; v[0]++; v[1] += n; v[2] += t; var q = new Matrix4x4[n]; Array.Copy(at, q, n); Draws.Add(new Draw { mesh = m, part = part, n = n, mat = new Material(a), at = q, props = p?.Copy(), cast = c != ShadowCastingMode.Off, receive = r });
        }
    }
    public static class Graphics
    {
        static readonly Matrix4x4[] one = new Matrix4x4[1];
        public static void DrawMesh(Mesh m, Matrix4x4 at, Material a, int layer) { one[0] = at; Rec.Add(m, 0, a, one, 1, null, ShadowCastingMode.On, true); }
        public static void DrawMesh(Mesh m, Matrix4x4 at, Material a, int layer, Camera cam, int part, MaterialPropertyBlock p, ShadowCastingMode c, bool r) { one[0] = at; Rec.Add(m, part, a, one, 1, p, c, r); }
        public static void DrawMeshInstanced(Mesh m, int part, Material a, Matrix4x4[] at, int n, MaterialPropertyBlock p, ShadowCastingMode c, bool r) { if (!a.enableInstancing) throw new InvalidOperationException("Material needs to enable instancing: " + m.name); Each(a, n, p, m); Rec.Add(m, part, a, at, n, p, c, r); }
        public static void DrawMeshInstanced(Mesh m, int part, Material a, List<Matrix4x4> at, MaterialPropertyBlock p, ShadowCastingMode c, bool r) { if (!a.enableInstancing) throw new InvalidOperationException("Material needs to enable instancing: " + m.name); Each(a, at.Count, p, m); Rec.Add(m, part, a, Listed(at), at.Count, p, c, r); }
        // step U1137: one value in the block for a property that every instance has of its own reaches only the first of them in Unity; the others keep the material's
        static readonly Dictionary<string, HashSet<string>> own = new Dictionary<string, HashSet<string>>();
        static void Each(Material a, int n, MaterialPropertyBlock p, Mesh m)
        {
            if (n < 2 || p == null || p.P.Count == 0 || a.shader == null) return; if (!own.TryGetValue(a.shader.name, out var l)) own[a.shader.name] = l = Shader.Instanced(a.shader.name);
            foreach (var q in p.P.Keys) if (l.Contains(Shader.Names[q])) throw new InvalidOperationException("only the first of " + n + " instances gets " + Shader.Names[q] + " (SetVectorArray): " + m.name);
        }
        static Matrix4x4[] listed = new Matrix4x4[1024]; static Matrix4x4[] Listed(List<Matrix4x4> l) { if (listed.Length < l.Count) listed = new Matrix4x4[l.Count * 2]; l.CopyTo(listed); return listed; }   // the measured garbage is the game's, not the stand's
        public static void ExecuteCommandBuffer(CommandBuffer b) { if (b.To != null) b.To.Drawn = b; } public static void Blit(Texture a, RenderTexture b) { if (a is RenderTexture r && b != null) b.Drawn = r.Drawn; }
    }
    public class Mesh : Object
    {
        public static List<Mesh> Every; public static HashSet<Mesh> Shown; public Mesh() { Every?.Add(this); }     // meshes=FILE: all that were made (step U863)
        public Vector3[] V = Array.Empty<Vector3>(), N; public Color[] C; public Vector2[] UV; public Vector4[][] U4 = new Vector4[8][]; public List<int[]> Sub = new List<int[]> { Array.Empty<int>() }; public MeshTopology Top; public int Version; Bounds b; bool bset;
        public void Clear() { Open("vertices"); Layout = null; V = Array.Empty<Vector3>(); N = null; C = null; UV = null; U4 = new Vector4[8][]; Sub = new List<int[]> { Array.Empty<int>() }; bset = false; Version++; } public bool isReadable { get; private set; } = true; public void MarkDynamic() { } public void UploadMeshData(bool no) { if (no) isReadable = false; } public int vertexCount => V.Length; public int subMeshCount { get => Sub.Count; set { while (Sub.Count < value) Sub.Add(Array.Empty<int>()); } } public IndexFormat indexFormat { get; set; }
        public int Tris(int k) => k < Sub.Count ? Sub[k].Length / 3 : throw new ArgumentOutOfRangeException("submesh " + k + " of " + name);
        // what Unity says of a mesh given over to the graphics chip (step U864)
        void Open(string what) { MainThread.Only(what + " of a mesh"); if (!isReadable) UnityEngine.Debug.LogError("Not allowed to access " + what + " on mesh '" + name + "' (isReadable is false; Read/Write must be enabled in import settings)"); }
        public Vector3[] vertices { get { Open("vertices"); return (Vector3[])V.Clone(); } set { Open("vertices"); V = (Vector3[])value.Clone(); bset = false; Version++; } } public Vector3[] normals { get { Open("normals"); return N == null ? Array.Empty<Vector3>() : (Vector3[])N.Clone(); } set { Open("normals"); Layout = null; N = Same(value); Version++; } } public Color[] colors { get { Open("colors"); return C == null ? Array.Empty<Color>() : (Color[])C.Clone(); } set { Open("colors"); Layout = null; C = Same(value); Bytes = false; Version++; } } public bool Bytes; public Color32[] colors32 { set { Open("colors"); Layout = null; C = Same(Array.ConvertAll(value, q => new Color(q.r / 255f, q.g / 255f, q.b / 255f, q.a / 255f))); Bytes = true; Version++; } } public Vector2[] uv { get { Open("uv"); return UV ?? Array.Empty<Vector2>(); } set { Open("uv"); Layout = null; UV = Same(value); Version++; } }
        T[] Same<T>(T[] a) { if (a == null || a.Length == 0) return null; if (a.Length != V.Length) throw new ArgumentException("mesh " + name + ": " + a.Length + " values for " + V.Length + " vertices"); return (T[])a.Clone(); }
        public int[] triangles { get { Open("triangles"); return Sub.SelectMany(x => x).ToArray(); } set => SetTriangles(value, 0); } public void GetVertices(List<Vector3> l) { Open("vertices"); l.Clear(); l.AddRange(V); }
        public void SetVertices(List<Vector3> l) { Open("vertices"); V = Into(V, l); bset = false; Version++; } static T[] Into<T>(T[] a, List<T> l) { if (a == null || a.Length != l.Count || l.Count == 0) return l.ToArray(); l.CopyTo(a); return a; } T[] Fits<T>(T[] a, List<T> l) { if (l.Count == 0) return null; if (l.Count != V.Length) throw new ArgumentException("mesh " + name + ": " + l.Count + " values for " + V.Length + " vertices"); return Into(a, l); }
        public void SetNormals(List<Vector3> l) { Open("normals"); Layout = null; N = Fits(N, l); Version++; } public void SetColors(List<Color> l) { Open("colors"); Layout = null; C = Fits(C, l); Version++; } public void GetUVs(int k, List<Vector4> l) { Open("uv"); l.Clear(); if (U4[k] != null) l.AddRange(U4[k]); else if (k == 0 && UV != null) foreach (var q in UV) l.Add(new Vector4(q.x, q.y, 0, 0)); } public MeshTopology GetTopology(int k) => Top; public uint GetIndexCount(int k) => (uint)Sub[k].Length; public int[] GetTriangles(int k) { Open("triangles"); return (int[])Sub[k].Clone(); } public void SetUVs(int k, List<Vector4> l) { Open("uv"); Layout = null; U4[k] = Fits(U4[k], l); Version++; } public void SetUVs(int k, List<Vector2> l) { Open("uv"); Layout = null; UV = Fits(UV, l); Version++; }
        public void SetTriangles(int[] t, int k) { Put((int[])t.Clone(), k); Top = MeshTopology.Triangles; } public void SetTriangles(List<int> t, int k) => SetTriangles(t.ToArray(), k); public void SetTriangles(List<int> t, int k, bool calculateBounds) => SetTriangles(t.ToArray(), k); public void SetIndices(int[] t, MeshTopology m, int k) { Put((int[])t.Clone(), k); Top = m; } public void SetIndices(int[] t, int from, int n, MeshTopology m, int k, bool calc = true, int baseV = 0) { var q = new int[n]; Array.Copy(t, from, q, 0, n); Put(q, k); Top = m; }
        void Put(int[] t, int k) { Open("triangles"); foreach (var i in t) if (i < 0 || i >= V.Length) throw new ArgumentException("mesh " + name + ": index " + i + " of " + V.Length + " vertices"); if (indexFormat == IndexFormat.UInt16 && V.Length > 65535) throw new ArgumentException("mesh " + name + ": 16-bit indices for " + V.Length + " vertices"); subMeshCount = k + 1; Sub[k] = t; Version++; }
        public Bounds bounds { get { if (!bset) RecalculateBounds(); return b; } set { b = value; bset = true; } }
        // step U868: the layout of the corners; null: every number a float, as the plain setters leave it. What is written comes back as the chip would read it
        public Rendering.VertexAttributeDescriptor[] Layout; const Rendering.VertexAttribute TEX = Rendering.VertexAttribute.TexCoord0;
        Rendering.VertexAttributeDescriptor[] Plan() { if (Layout != null) return Layout; var l = new List<Rendering.VertexAttributeDescriptor> { new(Rendering.VertexAttribute.Position, Rendering.VertexAttributeFormat.Float32, 3) }; if (N != null) l.Add(new(Rendering.VertexAttribute.Normal, Rendering.VertexAttributeFormat.Float32, 3)); if (C != null) l.Add(new(Rendering.VertexAttribute.Color, Bytes ? Rendering.VertexAttributeFormat.UNorm8 : Rendering.VertexAttributeFormat.Float32, 4)); for (int k = 0; k < 8; k++) if (U4[k] != null || k == 0 && UV != null) l.Add(new(TEX + k, Rendering.VertexAttributeFormat.Float32, U4[k] != null ? 4 : 2)); return l.ToArray(); }
        static int Wide(Rendering.VertexAttributeFormat f) => f == Rendering.VertexAttributeFormat.Float32 ? 4 : f == Rendering.VertexAttributeFormat.Float16 || f == Rendering.VertexAttributeFormat.UNorm16 ? 2 : 1; public int Stride => Plan().Sum(q => Wide(q.format) * q.dimension);
        public bool HasVertexAttribute(Rendering.VertexAttribute a) => Plan().Any(q => q.attribute == a); public int vertexAttributeCount => Plan().Length; public Rendering.VertexAttributeFormat GetVertexAttributeFormat(Rendering.VertexAttribute a) => Plan().First(q => q.attribute == a).format; public int GetVertexAttributeDimension(Rendering.VertexAttribute a) => Plan().First(q => q.attribute == a).dimension;
        public void GetNormals(List<Vector3> l) { Open("normals"); l.Clear(); if (N != null) l.AddRange(N); } public void GetColors(List<Color> l) { Open("colors"); l.Clear(); if (C != null) l.AddRange(C); }
        public void SetVertexBufferParams(int n, params Rendering.VertexAttributeDescriptor[] plan)
        {
            Open("vertices"); if (n != V.Length) throw new NotSupportedException("the stand keeps the number of corners"); for (int k = 0; k < plan.Length; k++) { if (k > 0 && plan[k].attribute <= plan[k - 1].attribute) throw new ArgumentException("the order of the attributes"); if (Wide(plan[k].format) * plan[k].dimension % 4 != 0) throw new ArgumentException(plan[k].attribute + " is not a multiple of four bytes"); } Layout = plan;
        }
        public void SetVertexBufferData<T>(T[] data, int from, int at, int count, int stream = 0, Rendering.MeshUpdateFlags flags = 0) where T : struct
        {
            Open("vertices"); var raw = System.Runtime.InteropServices.MemoryMarshal.AsBytes(new ReadOnlySpan<T>(data, from, count)); int step = Stride; if (at != 0 || raw.Length != step * V.Length) throw new ArgumentException($"{raw.Length} bytes for {V.Length} corners of {step}"); int off = 0; var plan = Layout;
            foreach (var q in plan)
            {
                float One(ReadOnlySpan<byte> r, int c, int k) { int p = c * step + off + k * Wide(q.format); return q.format switch { Rendering.VertexAttributeFormat.Float32 => BitConverter.ToSingle(r.Slice(p, 4)), Rendering.VertexAttributeFormat.Float16 => (float)BitConverter.ToHalf(r.Slice(p, 2)), Rendering.VertexAttributeFormat.UNorm16 => BitConverter.ToUInt16(r.Slice(p, 2)) / 65535f, Rendering.VertexAttributeFormat.UNorm8 => r[p] / 255f, _ => Math.Max(-1, (sbyte)r[p] / 127f) }; }
                for (int c = 0; c < V.Length; c++)
                    if (q.attribute == Rendering.VertexAttribute.Position) V[c] = new Vector3(One(raw, c, 0), One(raw, c, 1), One(raw, c, 2)); else if (q.attribute == Rendering.VertexAttribute.Normal) N[c] = new Vector3(One(raw, c, 0), One(raw, c, 1), One(raw, c, 2)); else if (q.attribute == Rendering.VertexAttribute.Color) C[c] = new Color(One(raw, c, 0), One(raw, c, 1), One(raw, c, 2), One(raw, c, 3));
                    else if (q.dimension == 2) UV[c] = new Vector2(One(raw, c, 0), One(raw, c, 1)); else U4[q.attribute - TEX][c] = new Vector4(One(raw, c, 0), One(raw, c, 1), One(raw, c, 2), One(raw, c, 3));
                off += Wide(q.format) * q.dimension;
            }
            Version++;
        }
        public void RecalculateBounds() { bset = true; if (V.Length == 0) { b = default; return; } var lo = V[0]; var hi = V[0]; foreach (var v in V) { lo.x = Math.Min(lo.x, v.x); lo.y = Math.Min(lo.y, v.y); lo.z = Math.Min(lo.z, v.z); hi.x = Math.Max(hi.x, v.x); hi.y = Math.Max(hi.y, v.y); hi.z = Math.Max(hi.z, v.z); } b = new Bounds((lo + hi) * .5f, hi - lo); }
        public void RecalculateNormals() { N = new Vector3[V.Length]; foreach (var t in Sub) for (int k = 0; k + 2 < t.Length; k += 3) { var n = Vector3.Cross(V[t[k + 1]] - V[t[k]], V[t[k + 2]] - V[t[k]]); N[t[k]] += n; N[t[k + 1]] += n; N[t[k + 2]] += n; } for (int k = 0; k < N.Length; k++) N[k] = N[k].normalized; Version++; }
    }
    public class Shader : Object
    {
        static readonly Dictionary<string, Shader> found = new Dictionary<string, Shader>(); static readonly Dictionary<string, int> ids = new Dictionary<string, int>(); public static readonly List<string> Names = new List<string>(); public static readonly Dictionary<string, Vector4> Globals = new Dictionary<string, Vector4>();
        public static Shader Find(string n)
        {
            MainThread.Only("Shader.Find");             if (found.TryGetValue(n, out var s)) return s; bool have = n == "Standard" || n.StartsWith("Hidden/") || Directory.GetFiles(Resources.Root + "TerraMir/Shaders", "*.shader").Any(f => File.ReadAllText(f).Contains("Shader \"" + n + "\"")); return found[n] = have ? new Shader { name = n } : null;
        }
        public static HashSet<string> Instanced(string n)
        {
            var o = new HashSet<string>(); foreach (var f in Directory.GetFiles(Resources.Root + "TerraMir/Shaders", "*.shader")) { var t = File.ReadAllText(f); if (t.Contains("Shader \"" + n + "\"")) foreach (System.Text.RegularExpressions.Match q in System.Text.RegularExpressions.Regex.Matches(t, @"UNITY_DEFINE_INSTANCED_PROP\(\s*\w+\s*,\s*(\w+)")) o.Add(q.Groups[1].Value); } return o;
        }
        public static int PropertyToID(string n) { if (!ids.TryGetValue(n, out int k)) { ids[n] = k = Names.Count; Names.Add(n); } return k; }
        public static readonly Dictionary<string, Texture> Pictures = new Dictionary<string, Texture>(); public static void SetGlobalTexture(int k, Texture t) => Pictures[Names[k]] = t; public static void SetGlobalTexture(string k, Texture t) => Pictures[k] = t;
        public static readonly Dictionary<string, Vector4[]> Lists = new Dictionary<string, Vector4[]>(); public static void SetGlobalVectorArray(int k, Vector4[] v) { string n = Names[k]; if (Lists.TryGetValue(n, out var had) && had.Length != v.Length) throw new ArgumentException("Property (" + n + ") exceeds previous array size"); Lists[n] = (Vector4[])v.Clone(); }
        public static float GetGlobalFloat(int k) => GetGlobalVector(k).x; public static Vector4 GetGlobalVector(int k) => Globals.TryGetValue(Names[k], out var v) ? v : default;
        public static void SetGlobalFloat(int k, float v) => Globals[Names[k]] = new Vector4(v, 0, 0, 0); public static void SetGlobalFloat(string k, float v) => Globals[k] = new Vector4(v, 0, 0, 0); public static void SetGlobalVector(int k, Vector4 v) => Globals[Names[k]] = v; public static void SetGlobalVector(string k, Vector4 v) => Globals[k] = v; public static void SetGlobalColor(int k, Color v) => Globals[Names[k]] = v; public static void SetGlobalColor(string k, Color v) => Globals[k] = v;
    }
    public class Material : Object
    {
        public Shader shader; public readonly Dictionary<int, Vector4> P = new Dictionary<int, Vector4>(); public readonly Dictionary<string, Texture> Tx = new Dictionary<string, Texture>(); public bool enableInstancing { get; set; } public int renderQueue { get; set; } = -1; public Texture mainTexture { get => Tx.TryGetValue("_MainTex", out var t) ? t : null; set => Tx["_MainTex"] = value; } public Vector2 mainTextureOffset { get; set; } public Color color { get => GetVector(Shader.PropertyToID("_Color")); set => SetColor(Shader.PropertyToID("_Color"), value); }
        public Material(Shader s) { if (s == null) throw new ArgumentNullException("shader"); shader = s; } public Material(Material m) { shader = m.shader; name = m.name; enableInstancing = m.enableInstancing; renderQueue = m.renderQueue; mainTextureOffset = m.mainTextureOffset; foreach (var p in m.P) P[p.Key] = p.Value; foreach (var p in m.Tx) Tx[p.Key] = p.Value; }
        public void CopyPropertiesFromMaterial(Material m) { foreach (var p in m.P) P[p.Key] = p.Value; foreach (var p in m.Tx) Tx[p.Key] = p.Value; }
        public bool HasProperty(int k) => P.ContainsKey(k); public Vector4 GetVector(int k) => P.TryGetValue(k, out var v) ? v : default; public void SetColor(int k, Color c) => P[k] = c.linear; public void SetColor(string k, Color c) => SetColor(Shader.PropertyToID(k), c); public void SetFloat(int k, float v) => P[k] = new Vector4(v, 0, 0, 0); public void SetFloat(string k, float v) => SetFloat(Shader.PropertyToID(k), v); public void SetTexture(string k, Texture t) => Tx[k] = t; public void SetVector(int k, Vector4 v) => P[k] = v; public void SetVector(string k, Vector4 v) => SetVector(Shader.PropertyToID(k), v); public void SetInt(string k, int v) => SetFloat(k, v);
    }
    public class MaterialPropertyBlock
    {
        public readonly Dictionary<int, Vector4> P = new Dictionary<int, Vector4>(); public readonly Dictionary<int, Vector4[]> A = new Dictionary<int, Vector4[]>(); public void Clear() { P.Clear(); A.Clear(); } public Vector4 GetVector(int k) => P.TryGetValue(k, out var v) ? v : default; public void SetColor(int k, Color c) => P[k] = c.linear; int One(int k) => A.ContainsKey(k) ? throw new ArgumentException("one block has the same name for one and for many (Unity keeps the first size, step U897)") : k; public void SetVector(int k, Vector4 v) => P[One(k)] = v; public void SetFloat(int k, float v) => P[k] = new Vector4(v, 0, 0, 0);
        public void SetVectorArray(int k, Vector4[] v) { if (P.ContainsKey(k)) throw new ArgumentException("one block has the same name for one and for many (Unity keeps the first size, step U897)"); if (A.TryGetValue(k, out var o) && o.Length < v.Length) throw new ArgumentException("the array grows from " + o.Length + " to " + v.Length + " (Unity keeps the first size)"); if (!Rec.Keep) { if (o == null) A[k] = v; return; } A[k] = (Vector4[])v.Clone(); } public void SetVectorArray(string k, Vector4[] v) => SetVectorArray(Shader.PropertyToID(k), v);
        public MaterialPropertyBlock Copy() { var c = new MaterialPropertyBlock(); foreach (var p in P) c.P[p.Key] = p.Value; foreach (var p in A) c.A[p.Key] = (Vector4[])p.Value.Clone(); return c; }
    }
    public class Texture : Object { public int width { get; set; } public int height { get; set; } public FilterMode filterMode { get; set; } public TextureWrapMode wrapMode { get; set; } }
    public class Texture2D : Texture
    {
        public Color32[] Px; public string File; static Texture2D white; public static Texture2D whiteTexture => white ??= new Texture2D(4, 4) { Px = Enumerable.Repeat(new Color32(255, 255, 255, 255), 16).ToArray(), name = "white" };
        public Texture2D(int w, int h) { width = w; height = h; } public Texture2D(int w, int h, TextureFormat f, bool mip) : this(w, h) { } public Texture2D(int w, int h, TextureFormat f, bool mip, bool lin) : this(w, h) { Lin = lin; } public bool Lin;
        // the album (step U715): the stand draws no photographs itself (Play: photos=DIR writes the frames down); a file that is a real JPEG is shown as it is
        public static byte[] Film; public byte[] GetRawTextureData() { var o = new byte[Px.Length * 4]; for (int k = 0; k < Px.Length; k++) { o[k * 4] = Px[k].r; o[k * 4 + 1] = Px[k].g; o[k * 4 + 2] = Px[k].b; o[k * 4 + 3] = Px[k].a; } return o; }
        public void ReadPixels(Rect r, int x, int y, bool mips) { if (Film != null && Film.Length == width * height * 4) { LoadRawTextureData(Film); return; } Px = Enumerable.Range(0, width * height).Select(k => new Color32((byte)(k % 251), 128, 96, 255)).ToArray(); }
        public Color32[] GetPixels32() => (Color32[])Px.Clone(); public UnityEngine.Experimental.Rendering.GraphicsFormat graphicsFormat => UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8_SRGB;
        public bool Take(byte[] d) { if (d.Length < 3 || d[0] != 0xFF || d[1] != 0xD8) return false; if (d.Length < 9) { width = height = 4; Px = Enumerable.Repeat(new Color32(150, 180, 160, 255), 16).ToArray(); return true; } width = height = 256; for (int k = 2; k + 9 < d.Length && d[k] == 0xFF; k += 2 + (d[k + 2] << 8 | d[k + 3])) if (d[k + 1] >= 0xC0 && d[k + 1] <= 0xC2) { height = d[k + 5] << 8 | d[k + 6]; width = d[k + 7] << 8 | d[k + 8]; break; } File = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "stand-" + Convert.ToHexString(System.Security.Cryptography.SHA1.HashData(d)) + ".jpg"); System.IO.File.WriteAllBytes(File, d); return true; }
        public void LoadRawTextureData(byte[] d) { if (d.Length != width * height * 4) throw new ArgumentException("texture " + name + ": " + d.Length + " bytes"); Px = Enumerable.Range(0, width * height).Select(k => new Color32(d[k * 4], d[k * 4 + 1], d[k * 4 + 2], d[k * 4 + 3])).ToArray(); } public void Apply() { } public void Apply(bool a) { } public void Apply(bool a, bool b) { } public void SetPixels(Color[] c) => SetPixels32(c.Select(x => (Color32)x).ToArray()); public void SetPixels32(Color32[] c) { if (c.Length != width * height) throw new ArgumentException("texture " + name + ": " + c.Length + " pixels for " + width + "×" + height); Px = (Color32[])c.Clone(); }
    }
    public static class ImageConversion { public static byte[] EncodeArrayToJPG(System.Array d, UnityEngine.Experimental.Rendering.GraphicsFormat f, uint w, uint h, uint row = 0, int q = 75) => new byte[] { 0xFF, 0xD8, 0xFF, 0xD9 }; public static byte[] EncodeToJPG(this Texture2D t, int q) => new byte[] { 0xFF, 0xD8, 0xFF, 0xD9 }; public static bool LoadImage(this Texture2D t, byte[] d, bool sealedUp) => t.Take(d); }
    public class RenderTexture : Texture { public RenderTexture(int w, int h, int d) { width = w; height = h; } public static RenderTexture active { get; set; } public UnityEngine.Rendering.CommandBuffer Drawn; public int antiAliasing { get; set; } public RenderTexture(int w, int h, int d, RenderTextureFormat f) { width = w; height = h; } bool on; public bool Create() => on = true; public bool IsCreated() => on; public void Release() => on = false; }
    public class Renderer : Component { public bool enabled { get; set; } = true; public Material sharedMaterial { get; set; } public bool receiveShadows { get; set; } = true; public ShadowCastingMode shadowCastingMode { get; set; } = ShadowCastingMode.On; } public class MeshRenderer : Renderer { } public class MeshFilter : Component { public Mesh sharedMesh { get; set; } public Mesh mesh { get => sharedMesh; set => sharedMesh = value; } }
    public class Light : Behaviour { public LightType type { get; set; } = LightType.Point; public Color color { get; set; } public float intensity { get; set; } = 1; public float shadowBias { get; set; } public float shadowNormalBias { get; set; } public LightShadows shadows { get; set; } public float shadowStrength { get; set; } = 1; }
    public class Camera : Behaviour
    {
        float wide; public float aspect { get => wide > 0 ? wide : Screen.width / (float)Screen.height; set => wide = value; } public int cullingMask { get; set; } = -1; public float fieldOfView { get; set; } = 60; public float nearClipPlane { get; set; } = .3f; public float farClipPlane { get; set; } = 1000; public DepthTextureMode depthTextureMode { get; set; } public Color backgroundColor { get; set; } public CameraClearFlags clearFlags { get; set; } public RenderTexture targetTexture { get; set; } public float depth { get; set; }
        public void CopyFrom(Camera c) { fieldOfView = c.fieldOfView; nearClipPlane = c.nearClipPlane; farClipPlane = c.farClipPlane; depthTextureMode = c.depthTextureMode; backgroundColor = c.backgroundColor; clearFlags = c.clearFlags; targetTexture = c.targetTexture; depth = c.depth; transform.position = c.transform.position; transform.rotation = c.transform.rotation; }
        public static Camera main { get { foreach (var c in Engine.All) if (c is Camera k && !k.dead && k.gameObject.tag == "MainCamera") return k; return null; } }
        public Ray ViewportPointToRay(Vector3 v) { float t = Mathf.Tan(fieldOfView * Mathf.Deg2Rad / 2); var q = transform.rotation; var d = q * new Vector3((v.x * 2 - 1) * t * aspect, (v.y * 2 - 1) * t, 1); return new Ray(transform.position + d * nearClipPlane, d); } public Ray ScreenPointToRay(Vector3 s) => ViewportPointToRay(new Vector3(s.x / Screen.width, s.y / Screen.height, 0));
        public Vector3 WorldToViewportPoint(Vector3 p) { var d = Quaternion.Inverse(transform.rotation) * (p - transform.position); float t = Mathf.Tan(fieldOfView * Mathf.Deg2Rad / 2); return new Vector3(d.x / (d.z * t * aspect) * .5f + .5f, d.y / (d.z * t) * .5f + .5f, d.z); } public Vector3 WorldToScreenPoint(Vector3 p) { var v = WorldToViewportPoint(p); return new Vector3(v.x * Screen.width, v.y * Screen.height, v.z); }
    }
    public static class GeometryUtility
    {
        public static Plane[] CalculateFrustumPlanes(Camera c)
        {
            var t = c.transform; var o = t.position; float h = Mathf.Tan(c.fieldOfView * Mathf.Deg2Rad / 2), w = h * c.aspect; Plane P(Vector3 n, Vector3 at) { n = n.normalized; return new Plane { normal = n, distance = -Vector3.Dot(n, at) }; } Vector3 f = t.forward, r = t.right, u = t.up;
            return new[] { P(r + f * w, o), P(-r + f * w, o), P(u + f * h, o), P(-u + f * h, o), P(f, o + f * c.nearClipPlane), P(-f, o + f * c.farClipPlane) };
        }
        public static void CalculateFrustumPlanes(Camera c, Plane[] to) { var t = c.transform; var o = t.position; float h = Mathf.Tan(c.fieldOfView * Mathf.Deg2Rad / 2), w = h * c.aspect; Vector3 f = t.forward, r = t.right, u = t.up; void P(int k, Vector3 n, Vector3 at) { n = n.normalized; to[k] = new Plane { normal = n, distance = -Vector3.Dot(n, at) }; } P(0, r + f * w, o); P(1, -r + f * w, o); P(2, u + f * h, o); P(3, -u + f * h, o); P(4, f, o + f * c.nearClipPlane); P(5, -f, o + f * c.farClipPlane); }
        public static bool TestPlanesAABB(Plane[] ps, Bounds b) { foreach (var p in ps) { var n = p.normal; float r = b.extents.x * Math.Abs(n.x) + b.extents.y * Math.Abs(n.y) + b.extents.z * Math.Abs(n.z); if (Vector3.Dot(n, b.center) + p.distance < -r) return false; } return true; }
    }
    public class AudioClip : Object { public static AudioClip Create(string n, int len, int ch, int hz, bool stream) => new AudioClip { name = n }; public bool SetData(float[] d, int o) => true; }
    public class AudioSource : Behaviour { public AudioClip clip { get; set; } public bool loop { get; set; } public bool playOnAwake { get; set; } public float spatialBlend { get; set; } public float volume { get; set; } = 1; public bool isPlaying => true; public void Play() { } public void Stop() { } } public class AudioListener : Behaviour { } public static class AudioSettings { public static int outputSampleRate => 48000; }
    public static class QualitySettings { public static ColorSpace activeColorSpace { get { MainThread.Only("get_activeColorSpace"); return ColorSpace.Linear; } } public static AnisotropicFiltering anisotropicFiltering { get; set; } public static int antiAliasing { get; set; } public static int shadowCascades { get; set; } public static float shadowCascade2Split { get; set; } public static ShadowQuality shadows { get; set; } public static float shadowDistance { get; set; } public static ShadowResolution shadowResolution { get; set; } public static int vSyncCount { get; set; } }
    public static class RenderSettings { public static Color ambientEquatorColor { get; set; } public static Color ambientGroundColor { get; set; } public static Color ambientSkyColor { get; set; } public static AmbientMode ambientMode { get; set; } public static bool fog { get; set; } public static Color fogColor { get; set; } public static float fogStartDistance { get; set; } public static float fogEndDistance { get; set; } public static FogMode fogMode { get; set; } }
    public static class SystemInfo { public static bool supportsInstancing => true; public static readonly string deviceModel = "Stand", operatingSystem = "Android OS 14 / API-34", graphicsDeviceName = "Mali-G57", graphicsDeviceVersion = "OpenGL ES 3.2"; public static readonly int systemMemorySize = 5600, processorCount = 8; public static float batteryLevel { get; set; } = .8f; public static BatteryStatus batteryStatus { get; set; } = BatteryStatus.Discharging; }
    public enum BatteryStatus { Unknown, Charging, Discharging, NotCharging, Full }
    public struct Vector2Int { public int x, y; public Vector2Int(int a, int b) { x = a; y = b; } }
    public static class Screen { public static void SetResolution(int w, int h, bool full) { notch *= w / (float)width; width = w; height = h; } public static int width = 2340, height = 1080; public static float dpi = 400; public static float notch = 90; public static Rect safeArea => new Rect(notch, 0, width - notch, height); }
    public static class Application { public delegate void LowMemoryCallback(); public static event LowMemoryCallback lowMemory; public static void Short() => lowMemory?.Invoke(); public delegate void LogCallback(string condition, string stackTrace, LogType type); public static event LogCallback logMessageReceived; public static void Told(string what, LogType kind) => logMessageReceived?.Invoke(what, "", kind); public static bool isMobilePlatform => true; public static string persistentDataPath = Environment.GetEnvironmentVariable("UNITY_SAVE") ?? "/tmp/terramir-save"; public static string dataPath => Resources.Root; public static RuntimePlatform platform => RuntimePlatform.Android; public static bool Quitted; public static void Quit() => Quitted = true; public static int targetFrameRate { get; set; } public static bool isPlaying => true; public static string version => "0"; }
    public static class PlayerPrefs { static readonly Dictionary<string, object> D = new Dictionary<string, object>(); public static int GetInt(string k, int d = 0) => D.TryGetValue(k, out var v) ? (int)v : d; public static void SetInt(string k, int v) => D[k] = v; public static string GetString(string k, string d = "") => D.TryGetValue(k, out var v) ? (string)v : d; public static void SetString(string k, string v) => D[k] = v; public static float GetFloat(string k, float d = 0) => D.TryGetValue(k, out var v) ? (float)v : d; public static void SetFloat(string k, float v) => D[k] = v; public static bool HasKey(string k) => D.ContainsKey(k); public static void DeleteKey(string k) => D.Remove(k); public static void Save() { } }
    public class TextAsset : Object { public byte[] bytes { get; set; } public string text => new System.Text.UTF8Encoding(false).GetString(bytes).TrimStart('\uFEFF'); }
    // a font of the game: how wide its letters are, as parts of the size (cmap 4 or 12, hmtx)
    public class Font : Object
    {
        public string File; readonly Dictionary<int, float> wide = new Dictionary<int, float>(); public float Wide(char c) => wide.TryGetValue(c, out float w) ? w : .56f; public bool HasCharacter(char c) => wide.ContainsKey(c);
        public Font(string file)
        {
            File = file; name = Path.GetFileNameWithoutExtension(file); var b = System.IO.File.ReadAllBytes(file); int U(int at) => b[at] << 8 | b[at + 1]; int L(int at) => U(at) << 16 | U(at + 2); var t = new Dictionary<string, int>(); for (int k = 0; k < U(4); k++) t[System.Text.Encoding.ASCII.GetString(b, 12 + k * 16, 4)] = L(12 + k * 16 + 8);
            float em = U(t["head"] + 18); int many = U(t["hhea"] + 34), hm = t["hmtx"], cm = t["cmap"]; float Of(int g) => U(hm + 4 * Math.Min(g, many - 1)) / em;
            for (int k = 0; k < U(cm + 2); k++)
            {
                int s = cm + L(cm + 4 + k * 8 + 4), kind = U(s); if (kind == 12) { for (int q = 0; q < L(s + 12); q++) { int a = L(s + 16 + q * 12), z = L(s + 20 + q * 12), g = L(s + 24 + q * 12); for (int c = a; c <= z; c++) wide[c] = Of(g + c - a); } }
                if (kind == 4) { int n = U(s + 6) / 2; for (int q = 0; q < n; q++) { int z = U(s + 14 + q * 2), a = U(s + 16 + n * 2 + q * 2), d = U(s + 16 + n * 4 + q * 2), at = s + 16 + n * 6 + q * 2, o = U(at); for (int c = a; c <= z && c != 0xffff; c++) { int g = o == 0 ? c + d & 0xffff : U(at + o + (c - a) * 2); if (o != 0 && g != 0) g = g + d & 0xffff; if (g != 0) wide[c] = Of(g); } } }
            }
        }
    }
    public static class Resources
    {
        public static object UnloadUnusedAssets() => null;
        public static string Root = Environment.GetEnvironmentVariable("UNITY_RES"); static readonly Dictionary<string, Object> kept = new Dictionary<string, Object>();
        public static T Load<T>(string path) where T : Object
        {
            MainThread.Only("Resources.Load"); if (kept.TryGetValue(typeof(T).Name + path, out var had)) return (T)had; string p = Path.Combine(Root, path), dir = Path.GetDirectoryName(p); if (!Directory.Exists(dir)) return null;
            var f = Directory.GetFiles(dir, Path.GetFileName(p) + ".*").Where(x => !x.EndsWith(".meta") && Path.GetFileNameWithoutExtension(x) == Path.GetFileName(p) && (typeof(T) == typeof(TextAsset)) == (x.EndsWith(".json") || x.EndsWith(".bytes") || x.EndsWith(".txt"))).ToArray(); if (f.Length == 0) return null;
            if (typeof(T) == typeof(TextAsset)) return (T)(Object)new TextAsset { name = Path.GetFileName(p), bytes = File.ReadAllBytes(f[0]) };
            if (typeof(T) == typeof(Font)) return (T)(kept[typeof(T).Name + path] = (Object)new Font(f[0])); if (typeof(T) != typeof(Texture2D)) return null; var b = File.ReadAllBytes(f[0]); return (T)(kept[typeof(T).Name + path] = new Texture2D(b[18] << 8 | b[19], b[22] << 8 | b[23]) { name = Path.GetFileName(p), File = f[0] });
        }
    }
    public static class JsonUtility
    {
        static readonly JsonSerializerOptions O = new JsonSerializerOptions
        {
            IncludeFields = true, MaxDepth = 64, NumberHandling = System.Text.Json.Serialization.JsonNumberHandling.AllowNamedFloatingPointLiterals, Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            TypeInfoResolver = new DefaultJsonTypeInfoResolver { Modifiers = { t => { for (int i = t.Properties.Count - 1; i >= 0; i--) if (!(t.Properties[i].AttributeProvider is FieldInfo f) || f.IsInitOnly || f.IsDefined(typeof(NonSerializedAttribute))) t.Properties.RemoveAt(i); } } }
        };
        public static T FromJson<T>(string s) => JsonSerializer.Deserialize<T>(s, O); public static string ToJson(object o) => JsonSerializer.Serialize(o, o.GetType(), O); public static string ToJson(object o, bool p) => ToJson(o);
    }
    public struct Touch { public Vector2 position { get; set; } public TouchPhase phase { get; set; } public int fingerId { get; set; } public Vector2 deltaPosition { get; set; } }
    public static class Input
    {
        public static readonly List<Touch> Fingers = new List<Touch>(); public static bool Back; public static bool anyKey => Back || Fingers.Count > 0; public static bool touchSupported => true; public static int touchCount => Fingers.Count; public static Touch GetTouch(int k) => Fingers[k]; public static Vector3 mousePosition; public static Vector2 mouseScrollDelta => default;
        public static bool GetKeyDown(KeyCode k) => Back && k == KeyCode.Escape; public static bool GetMouseButton(int b) => b == 0 && Fingers.Count > 0; public static bool GetMouseButtonDown(int b) => b == 0 && Fingers.Count > 0 && Fingers[0].phase == TouchPhase.Began; public static bool GetMouseButtonUp(int b) => b == 0 && Fingers.Count > 0 && Fingers[0].phase == TouchPhase.Ended;
        internal static void Next() { Back = false; }
        public static void Put(params (float x, float y, TouchPhase p)[] f) { Fingers.Clear(); int n = 0; foreach (var q in f) Fingers.Add(new Touch { position = new Vector2(q.x, q.y), phase = q.p, fingerId = n++ }); if (f.Length > 0) mousePosition = new Vector3(f[0].x, f[0].y, 0); }
    }
    // IMGUI: what a Repaint draws goes to GUI.Out; a click is found under the finger
    public class Event { public static Event current { get; set; } = new Event(); public EventType type { get; set; } public EventType rawType => type; public Vector2 mousePosition { get; set; } public Vector2 delta { get; set; } public KeyCode keyCode { get; set; } public int button { get; set; } public void Use() => type = EventType.Used; }
    public class GUIContent { public static GUIContent none = new GUIContent(""); public string text { get; set; } public Texture image { get; set; } public GUIContent(string t) { text = t; } public GUIContent(Texture t) { image = t; } public GUIContent() { } public string tooltip { get; set; } public GUIContent(string t, string tip) { text = t; tooltip = tip; } }
    public class GUIStyleState { public Texture2D background { get; set; } public Color textColor { get; set; } = Color.white; public GUIStyleState Copy() => new GUIStyleState { background = background, textColor = textColor }; }
    public class GUIStyle
    {
        public string name = ""; public GUIStyleState normal { get; set; } = new GUIStyleState(); public GUIStyleState hover { get; set; } = new GUIStyleState(); public GUIStyleState active { get; set; } = new GUIStyleState(); public GUIStyleState focused { get; set; } = new GUIStyleState(); public GUIStyleState onNormal { get; set; } = new GUIStyleState();
        public RectOffset padding { get; set; } = new RectOffset(); public RectOffset border { get; set; } = new RectOffset(); public RectOffset margin { get; set; } = new RectOffset(); public RectOffset overflow { get; set; } = new RectOffset(); public float fixedWidth { get; set; } public float fixedHeight { get; set; } public int fontSize { get; set; } public FontStyle fontStyle { get; set; } public TextAnchor alignment { get; set; } public bool wordWrap { get; set; } public bool richText { get; set; } = true; public TextClipping clipping { get; set; } public Font font { get; set; } public Font Face => font ?? GUI.skin.font;
        public static readonly GUIStyle none = new GUIStyle(); public GUIStyle() { } public GUIStyle(GUIStyle s) { name = s.name; normal = s.normal.Copy(); hover = s.hover.Copy(); active = s.active.Copy(); focused = s.focused.Copy(); onNormal = s.onNormal.Copy(); padding = C(s.padding); border = C(s.border); margin = C(s.margin); overflow = C(s.overflow); fontSize = s.fontSize; fontStyle = s.fontStyle; alignment = s.alignment; wordWrap = s.wordWrap; richText = s.richText; clipping = s.clipping; font = s.font; }
        static RectOffset C(RectOffset o) => new RectOffset(o.left, o.right, o.top, o.bottom); public static float[] Wide, WideB; public int Size => fontSize > 0 ? fontSize : 13; public float Line => Size * 1.15f;
        public string Plain(string s) => richText && s != null && s.IndexOf('<') >= 0 ? System.Text.RegularExpressions.Regex.Replace(s, "</?(b|i|size|color)[^>]*>", "") : s ?? "";
        float Width(char c) => Face is Font f ? f.Wide(c) * Size : ((fontStyle & FontStyle.Bold) != 0 ? WideB : Wide) is float[] w && c < w.Length ? w[c] * Size : Size * (c > 0x2e80 ? 1f : .56f);
        public float Width(string s) { float w = 0; foreach (char c in s) w += Width(c); return w; }
        public List<string> Lines(string s, float w)
        {
            var L = new List<string>(); foreach (var para in Plain(s).Split('\n')) { if (!wordWrap || Width(para) <= w) { L.Add(para); continue; } string cur = ""; foreach (var word in para.Split(' ')) { string next = cur == "" ? word : cur + " " + word; if (cur != "" && Width(next) > w) { L.Add(cur); cur = word; } else cur = next; } L.Add(cur); } return L;
        }
        public void Draw(Rect r, GUIContent c, bool hot, bool pressed, bool on, bool keyboard) { if (Event.current.type == EventType.Repaint) GUI.Box(r, c, this); }
        public Vector2 CalcSize(GUIContent c) { var L = Plain(c.text).Split('\n'); return new Vector2(L.Max(Width) + padding.horizontal, L.Length * Line + padding.vertical); } public float CalcHeight(GUIContent c, float w) => Lines(c.text, w - padding.horizontal).Count * Line + padding.vertical;
    }
    public class GUISettings { public Color cursorColor { get; set; } public Color selectionColor { get; set; } }
    public class GUISkin : Object { public GUISettings settings { get; } = new GUISettings(); public GUIStyle verticalScrollbar { get; } = new GUIStyle { name = "verticalscrollbar", fixedWidth = 15 }; public GUIStyle verticalScrollbarThumb { get; } = new GUIStyle { name = "verticalscrollbarthumb" }; public Font font { get; set; } public GUIStyle box { get; } = new GUIStyle { name = "box", alignment = TextAnchor.UpperCenter, padding = new RectOffset(4, 4, 4, 4) }; public GUIStyle button { get; } = new GUIStyle { name = "button", clipping = TextClipping.Clip, alignment = TextAnchor.MiddleCenter, padding = new RectOffset(6, 6, 3, 3), margin = new RectOffset(4, 4, 4, 4) }; public GUIStyle label { get; } = new GUIStyle { name = "label", wordWrap = true, clipping = TextClipping.Clip, padding = new RectOffset(0, 0, 3, 3), margin = new RectOffset(4, 4, 4, 4) }; public GUIStyle textField { get; } = new GUIStyle { name = "textfield", padding = new RectOffset(3, 3, 3, 3) }; }
    public static class GUIUtility { public static int hotControl; public static string systemCopyBuffer { get; set; } = ""; }
    public static class GUI
    {
        public static Matrix4x4 matrix { get; set; } = Matrix4x4.identity;   // only what moves the drawing is looked at (step U830)
        public struct Item { public string kind, text, tip; public Rect r, clip; public GUIStyle st; public Texture tex; public Color color, back; public bool on; public ScaleMode mode; }
        public static readonly List<Item> Out = new List<Item>(); public static bool Keep = true; public static Color color { get; set; } = Color.white; public static Color backgroundColor { get; set; } = Color.white; public static bool enabled { get; set; } = true; public static GUISkin skin { get; } = new GUISkin(); public static string Clicked;
        struct Frame { public Vector2 off; public Rect clip; } static readonly Stack<Frame> S = new Stack<Frame>(); static Vector2 off; static Rect clip; public static readonly Dictionary<Rect, Vector2> Scrolls = new Dictionary<Rect, Vector2>();
        static Vector2 before; internal static void Begin(EventType k, Vector2 at) { if (k == EventType.Repaint) Out.Clear(); Event.current = new Event { type = k, mousePosition = at, delta = at - before }; before = at; ids = 0; matrix = Matrix4x4.identity; S.Clear(); off = default; clip = new Rect(0, 0, Screen.width, Screen.height); color = backgroundColor = Color.white; enabled = true; GUILayout.Reset(); }
        internal static void Push(Rect r, Vector2 scroll) { S.Push(new Frame { off = off, clip = clip }); var g = Real(r); float x0 = Math.Max(clip.x, g.x), y0 = Math.Max(clip.y, g.y), x1 = Math.Min(clip.xMax, g.xMax), y1 = Math.Min(clip.yMax, g.yMax); clip = new Rect(x0, y0, Math.Max(0, x1 - x0), Math.Max(0, y1 - y0)); var n = new Vector2(g.x - scroll.x, g.y - scroll.y); Event.current.mousePosition -= n - off; off = n; }
        internal static void Pop() { if (S.Count == 0) throw new InvalidOperationException("GUI: more ends than begins"); var f = S.Pop(); Event.current.mousePosition += off - f.off; off = f.off; clip = f.clip; } public static int Depth => S.Count;
        static Rect Moved(Rect r) => new Rect(r.x + matrix.m03, r.y + matrix.m13, r.width, r.height);
        static Rect Real(Rect r) => new Rect(r.x + off.x, r.y + off.y, r.width, r.height);
        public static Dictionary<string, long> Mem; static long memAt; static int memF, memN; static string memWas = "all before"; static void Weigh(string t) { if (memF != Time.frameCount * 2 + (Event.current.type == EventType.Repaint ? 1 : 0)) { memF = Time.frameCount * 2 + (Event.current.type == EventType.Repaint ? 1 : 0); memN = 0; memWas = "all before"; } t = (memF % 2 == 0 ? "layout " : "") + memN++ + " after " + memWas + " till " + t; memWas = t.Substring(t.IndexOf(" till ") + 6); long now = GC.GetAllocatedBytesForCurrentThread(); t ??= ""; if (memAt > 0) { Mem.TryGetValue(t, out long m); Mem[t] = m + now - memAt; } memAt = GC.GetAllocatedBytesForCurrentThread(); }   // Mem: the garbage made since the call before, by text
        // Cuts (step U888): the texts that Unity would cut off, for a label shows nothing outside its rectangle less its padding: how many pixels of the last line's letters hang below it, or of the line beside it
        public static SortedDictionary<string, string> Cuts; static void Cramped(string kind, Rect r, string t, GUIStyle s)
        {
            if (string.IsNullOrEmpty(t) || s.clipping == TextClipping.Overflow || s.normal.textColor.a < .01f) return; var L = s.Lines(t, r.width - s.padding.horizontal); float high = r.height - s.padding.vertical, text = L.Count * s.Line, top = r.y + s.padding.top;
            if ((int)s.alignment > 5) top += high - text; else if ((int)s.alignment > 2) top += (high - text) / 2; float below = top + text - .03f * s.Size - r.yMax + s.padding.bottom, beside = L.Max(s.Width) + s.padding.horizontal - r.width; if (below < 1.2f && beside < 2.5f) return;
            string where = new System.Diagnostics.StackTrace().GetFrames().Select(f => f.GetMethod()).Where(q => q?.DeclaringType != null && q.DeclaringType.Namespace == "TerraMir").Select(q => q.Name).FirstOrDefault(n => n != "Label" && n != "Button") ?? "?"; string key = where + " | " + (t.Length > 60 ? t.Substring(0, 60) : t).Replace('\n', '/');
            if (!Cuts.ContainsKey(key)) Cuts[key] = (below >= 1.2f ? $"{below:0.0} below " : "") + (beside >= 2.5f ? $"{beside:0.0} beside " : "") + $"of {r.width:0}×{r.height:0}, letters of {s.Size}, {L.Count} lines, {s.alignment}";
        }
        static void Put(string kind, Rect r, string t, GUIStyle s, Texture x = null, ScaleMode m = 0) { if (s == null && kind != "tex" && kind != "scroll" && Event.current.type == EventType.Repaint) throw new NullReferenceException("a style nobody has made: " + kind + " " + t); if (Mem != null) Weigh(kind + " " + t); if (Cuts != null && s != null && Event.current.type == EventType.Repaint && (kind == "label" || kind == "button" || kind == "box")) Cramped(kind, r, t, s); if (Event.current.type == EventType.Repaint && Keep) Out.Add(new Item { kind = kind, r = Moved(Real(r)), clip = Moved(clip), text = t, tip = Tip, st = s == null || !Rec.Keep ? s : new GUIStyle(s), tex = x, color = color, back = backgroundColor, on = enabled, mode = m }); }
        public static void Box(Rect r, string t, GUIStyle s) => Put("box", r, t, s); public static void Box(Rect r, GUIContent t, GUIStyle s) => Put("box", r, t.text, s, t.image); public static void Label(Rect r, string t, GUIStyle s) => Put("label", r, t, s); public static void Label(Rect r, GUIContent t, GUIStyle s) => Put("label", r, t.text, s);
        static string Tip; public static bool Button(Rect r, GUIContent t, GUIStyle s) { Tip = t.tooltip; bool hit = Button(r, t.text, s); Tip = null; return hit; }
        public static bool changed; public static bool Button(Rect r, string t, GUIStyle s) { Put("button", r, t, s); int id = ++ids; var e = Event.current; if (e.type != EventType.MouseUp && e.type != EventType.MouseDown || !enabled || !r.Contains(e.mousePosition) || !clip.Contains(e.mousePosition + off)) return false; if (e.type == EventType.MouseDown) { GUIUtility.hotControl = id; e.Use(); return false; } if (GUIUtility.hotControl != id) return false; GUIUtility.hotControl = 0; e.Use(); Clicked = t; changed = true; return true; } static int ids;
        public static void DrawTexture(Rect r, Texture t) => DrawTexture(r, t, ScaleMode.StretchToFill, true); public static void DrawTexture(Rect r, Texture t, ScaleMode m, bool blend) { if (t == null) throw new ArgumentNullException("texture"); Put("tex", r, null, null, t, m); }
        public static void DrawTextureWithTexCoords(Rect r, Texture t, Rect c) { if (t == null) throw new ArgumentNullException("texture"); float w = r.width / c.width, h = r.height / c.height; Push(r, default); Put("tex", new Rect(-c.x * w, -(1 - c.y - c.height) * h, w, h), null, null, t); Pop(); }
        public static void BeginGroup(Rect r) => Push(r, default); public static void EndGroup() => Pop();
        public static Vector2 BeginScrollView(Rect r, Vector2 at, Rect view, GUIStyle a, GUIStyle b) => Roll(r, at, view, false); public static Vector2 BeginScrollView(Rect r, Vector2 at, Rect view) => Roll(r, at, view, true); public static float Nudge; static Vector2 Roll(Rect r, Vector2 at, Rect view, bool bar) { if (Nudge != 0) { at.y += Nudge; Nudge = 0; } float mx = Math.Max(0, view.width - r.width), my = Math.Max(0, view.height - r.height); at = new Vector2(Mathf.Clamp(at.x, 0, mx), Mathf.Clamp(at.y, 0, my)); Put("scroll", r, view.height > r.height ? "more" : "", null); if (bar && my > 0) { float bw = skin.verticalScrollbar.fixedWidth, th = Math.Max(r.height * r.height / view.height, skin.verticalScrollbarThumb.padding.vertical); Put("box", new Rect(r.xMax - bw, r.y, bw, r.height), "", skin.verticalScrollbar); Put("box", new Rect(r.xMax - bw, r.y + (r.height - th) * at.y / my, bw, th), "", skin.verticalScrollbarThumb); } Push(r, at); return at; } public static void EndScrollView() => Pop();
        public static string Typed; public static string TextField(Rect r, string t, int max, GUIStyle s) { Put("field", r, t, s); if (Typed != null) { t = Typed; Typed = null; } return t.Length > max ? t.Substring(0, max) : t; } public static void FocusControl(string n) { } public static void SetNextControlName(string n) { }
    }
    public class GUILayoutOption { public float w, h; }
    public static class GUILayout
    {
        sealed class Area { public float x, y, w; public bool scroll; public string key; } static readonly Stack<Area> A = new Stack<Area>(); static readonly Dictionary<string, float> tall = new Dictionary<string, float>(); internal static void Reset() => A.Clear(); static Rect area; static int nth;
        public static GUILayoutOption MinHeight(float h) => new GUILayoutOption { h = h }; public static GUILayoutOption Width(float w) => new GUILayoutOption { w = w }; public static GUILayoutOption Height(float h) => new GUILayoutOption { h = h };
        public static void BeginArea(Rect r) { GUI.Push(r, default); area = r; nth = 0; A.Push(new Area { w = r.width }); } public static void EndArea() { A.Pop(); GUI.Pop(); }
        public static Vector2 BeginScrollView(Vector2 at, params GUILayoutOption[] o) { var a = A.Peek(); string k = area.x + "," + area.y + "," + area.width + "," + nth++; tall.TryGetValue(k, out float h); var r = new Rect(0, a.y, a.w, area.height - a.y); at = GUI.BeginScrollView(r, at, new Rect(0, 0, a.w, h)); A.Push(new Area { w = a.w - 16, scroll = true, key = k }); return at; } public static void EndScrollView() { var a = A.Pop(); tall[a.key] = a.y; GUI.EndScrollView(); }
        static Rect Next(string t, GUIStyle s, GUILayoutOption[] o) { var a = A.Peek(); float w = a.w - s.margin.horizontal, h = 0; foreach (var q in o) { if (q.w > 0) w = q.w; if (q.h > 0) h = q.h; } h = Math.Max(h, s.CalcHeight(new GUIContent(t), w)); var r = new Rect(s.margin.left, a.y + s.margin.top, w, h); a.y += h + s.margin.vertical; return r; }
        public static bool Button(string t, GUIStyle s, params GUILayoutOption[] o) => GUI.Button(Next(t, s, o), t, s); public static void Label(string t, GUIStyle s, params GUILayoutOption[] o) => GUI.Label(Next(t, s, o), t, s); public static void Space(float h) => A.Peek().y += h;
        internal static Rect Take(float w, float h) { var a = A.Peek(); var r = new Rect(0, a.y, w, h); a.y += h; return r; }
    }
    public static class GUILayoutUtility { public static Rect GetRect(float w, float h, params GUILayoutOption[] o) => GUILayout.Take(w, h); }
}
namespace UnityEngine.Experimental.Rendering { public enum GraphicsFormat { R8G8B8_SRGB } }
