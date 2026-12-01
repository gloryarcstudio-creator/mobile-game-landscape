// Draws step U134's chalk drawings (Core/KidsCraft; the prototype's melDraw and the plane in updateMel320): a .92 square laid
// on the path cell .012 above it, turned to the camera's turn when the drawing began, fading with its opacity (Shaders/
// Drawing). Its 128 × 128 texture is repainted whenever the drawing grows by a 48th: the revealed part of the design's strokes
// in order, each a wide soft pass (2.3 × its width at .4) and a bright narrow one (1.5 ×), round ends and joins, then 220
// small specks of grain rubbed out of them, placed by the drawing's seed. The six designs are the prototype's MEL_D.
using System;
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed class MelView : MonoBehaviour
    {
        public LandView View;

        const int SZ = 128, N = SZ * SZ;

        // a stroke: its colour (sRGB, 0-1), width in canvas pixels and points x0, y0, x1, y1, … (0-1, y down as on the canvas)
        sealed class Stroke { public float R, G, B, W; public float[] P; }
        static List<Stroke>[] designs;

        sealed class Pic { public Texture2D Tex; public Material Mat; public int Step = -1; }
        readonly Dictionary<Kids.MelGame, Pic> pics = new Dictionary<Kids.MelGame, Pic>();
        readonly List<Kids.MelGame> gone = new List<Kids.MelGame>();
        readonly float[] cr = new float[N], cg = new float[N], cb = new float[N], ca = new float[N], cov = new float[N];
        readonly Color32[] px = new Color32[N];
        Mesh quad; Shader sh;
        static readonly int ColorId = Shader.PropertyToID("_Color");

        void Start()
        {
            sh = Shader.Find("TerraMir/Drawing");
            if (sh == null) { Debug.LogError("TerraMir: the Drawing shader is missing; the chalk drawings are not drawn"); enabled = false; return; }
            if (designs == null) designs = Designs();
            quad = Quad();
        }

        void OnDestroy()
        {
            foreach (var p in pics.Values) { Destroy(p.Tex); Destroy(p.Mat); }
            pics.Clear();
        }

        // PlaneGeometry(.92, .92) laid flat: the canvas's top edge away from the view (three.js -z, here +z)
        static Mesh Quad()
        {
            var m = new Mesh { name = "Chalk drawing" };
            m.vertices = new[] { new Vector3(-.46f, 0, -.46f), new Vector3(.46f, 0, -.46f), new Vector3(.46f, 0, .46f), new Vector3(-.46f, 0, .46f) };
            m.uv = new[] { new Vector2(0, 0), new Vector2(1, 0), new Vector2(1, 1), new Vector2(0, 1) };
            m.normals = new[] { Vector3.up, Vector3.up, Vector3.up, Vector3.up };
            m.triangles = new[] { 0, 3, 2, 0, 2, 1 };
            m.RecalculateBounds();
            return m;
        }

        static double[] C(double cx, double cy, double r, double a0, double a1, int n)
        {
            var p = new double[(n + 1) * 2];
            for (int k = 0; k <= n; k++) { double a = a0 + (a1 - a0) * k / n; p[2 * k] = cx + Math.Cos(a) * r; p[2 * k + 1] = cy + Math.Sin(a) * r; }
            return p;
        }

        static double[] L(params double[] v) => v;

        static double[] Cat(double[] a, double[] b)
        {
            var p = new double[a.Length + b.Length];
            a.CopyTo(p, 0); b.CopyTo(p, a.Length);
            return p;
        }

        static Stroke Mk(int hex, double w, double[] p)
        {
            var f = new float[p.Length];
            for (int k = 0; k < p.Length; k++) f[k] = (float)p[k];
            return new Stroke { R = ((hex >> 16) & 255) / 255f, G = ((hex >> 8) & 255) / 255f, B = (hex & 255) / 255f, W = (float)w, P = f };
        }

        // MEL_D: sun, house, flower, cat, fish, heart
        static List<Stroke>[] Designs()
        {
            const double P2 = Math.PI * 2;
            var sun = new List<Stroke> { Mk(0xffd21f, 6, C(.5, .47, .17, 0, P2, 22)) };
            for (int k = 0; k < 8; k++)
            {
                double a = k * P2 / 8;
                sun.Add(Mk(0xff8a1f, 5, L(.5 + Math.Cos(a) * .24, .47 + Math.Sin(a) * .24, .5 + Math.Cos(a) * .36, .47 + Math.Sin(a) * .36)));
            }
            sun.Add(Mk(0xff8a1f, 5, C(.44, .43, .012, 0, P2, 6))); sun.Add(Mk(0xff8a1f, 5, C(.56, .43, .012, 0, P2, 6))); sun.Add(Mk(0xff5a3c, 5, C(.5, .48, .08, .4, 2.74, 8)));
            var house = new List<Stroke>
            {
                Mk(0xffffff, 6, L(.28, .82, .28, .47, .72, .47, .72, .82, .28, .82)),
                Mk(0xff4f9a, 6, L(.22, .48, .5, .2, .78, .48, .22, .48)),
                Mk(0x3fa8ff, 5, L(.34, .55, .46, .55, .46, .66, .34, .66, .34, .55, .4, .55, .4, .66)),
                Mk(0xffc21f, 5, L(.54, .82, .54, .62, .65, .62, .65, .82)),
                Mk(0xb8c0c8, 5, L(.64, .34, .64, .24, .7, .24, .7, .4)),
                Mk(0xffffff, 4, Cat(C(.69, .17, .035, 3.1, 6.3, 6), C(.75, .1, .03, 3.1, 6.3, 6))),
            };
            var flower = new List<Stroke> { Mk(0x3ccf4e, 6, L(.5, .88, .5, .47)), Mk(0x3ccf4e, 5, L(.5, .74, .38, .66, .33, .7, .5, .74)), Mk(0x3ccf4e, 5, L(.5, .68, .62, .6, .67, .64, .5, .68)) };
            for (int k = 0; k < 6; k++)
            {
                double a = k * P2 / 6;
                flower.Add(Mk(k % 2 != 0 ? 0xff4f9a : 0xff7fc0, 5, C(.5 + Math.Cos(a) * .12, .33 + Math.Sin(a) * .12, .07, 0, P2, 10)));
            }
            flower.Add(Mk(0xffd21f, 6, C(.5, .33, .05, 0, P2, 10)));
            var cat = new List<Stroke>
            {
                Mk(0xffffff, 6, C(.5, .52, .2, 0, P2, 22)), Mk(0xffffff, 6, L(.34, .4, .33, .2, .45, .33)), Mk(0xffffff, 6, L(.55, .33, .67, .2, .66, .4)),
                Mk(0x3ccf4e, 5, C(.43, .48, .025, 0, P2, 8)), Mk(0x3ccf4e, 5, C(.57, .48, .025, 0, P2, 8)), Mk(0xff4f9a, 5, L(.48, .56, .52, .56, .5, .59, .48, .56)),
                Mk(0x7fc4ff, 4, L(.44, .6, .24, .56)), Mk(0x7fc4ff, 4, L(.44, .62, .25, .66)), Mk(0x7fc4ff, 4, L(.56, .6, .76, .56)), Mk(0x7fc4ff, 4, L(.56, .62, .75, .66)),
                Mk(0xff4f9a, 5, C(.5, .62, .05, .3, 2.84, 6)),
            };
            var body = C(.45, .5, .2, 0, P2, 24);
            for (int k = 1; k < body.Length; k += 2) body[k] = .5 + (body[k] - .5) * .62;
            var fish = new List<Stroke>
            {
                Mk(0x3fa8ff, 6, body), Mk(0x3fa8ff, 6, L(.64, .5, .84, .36, .84, .64, .64, .5)), Mk(0xffffff, 5, C(.33, .46, .025, 0, P2, 8)),
                Mk(0xffd21f, 4, C(.47, .5, .06, -1.2, 1.2, 6)), Mk(0xffd21f, 4, C(.55, .5, .06, -1.2, 1.2, 6)), Mk(0x7fc4ff, 4, C(.2, .28, .03, 0, P2, 8)), Mk(0x7fc4ff, 4, C(.16, .18, .022, 0, P2, 8)),
            };
            var hp = new double[62]; var hp2 = new double[62];
            for (int k = 0; k <= 30; k++)
            {
                double a = k * P2 / 30, x = 16 * Math.Pow(Math.Sin(a), 3), y = 13 * Math.Cos(a) - 5 * Math.Cos(2 * a) - 2 * Math.Cos(3 * a) - Math.Cos(4 * a);
                hp[2 * k] = .5 + x * .016; hp[2 * k + 1] = .48 - y * .016;
                hp2[2 * k] = .5 + (hp[2 * k] - .5) * .62; hp2[2 * k + 1] = .48 + (hp[2 * k + 1] - .48) * .62;
            }
            var heart = new List<Stroke> { Mk(0xff3f7f, 7, hp), Mk(0xff7fc0, 5, hp2) };
            foreach (double a in new[] { -.6, -.2, .2, .6 })
                heart.Add(Mk(0xffd21f, 4, L(.5 + Math.Sin(a) * .3, .45 - Math.Cos(a) * .3, .5 + Math.Sin(a) * .38, .45 - Math.Cos(a) * .38)));
            return new[] { sun, house, flower, cat, fish, heart };
        }

        // melDraw(S): the revealed strokes, then the grain, into the drawing's texture
        void Paint(Kids.MelGame S, Pic p)
        {
            Array.Clear(cr, 0, N); Array.Clear(cg, 0, N); Array.Clear(cb, 0, N); Array.Clear(ca, 0, N);
            var D = designs[Mathf.Clamp(S.D, 0, designs.Length - 1)];
            int tot = 0; foreach (var st in D) tot += st.P.Length / 2 - 1;
            int left = (int)Math.Round(S.G * tot, MidpointRounding.AwayFromZero);
            foreach (var st in D)
            {
                if (left <= 0) break;
                int n = Math.Min(st.P.Length / 2 - 1, left); left -= n;
                Pass(st, n, st.W * 2.3f, .4f); Pass(st, n, st.W * 1.5f, 1);
            }
            long rs = S.Seed;
            double Rn() { rs = rs * 16807 % 2147483647; return rs / 2147483647.0; }
            for (int k = 0; k < 220; k++)
            {
                double al = .2 + Rn() * .45, x0 = Rn() * SZ, y0 = Rn() * SZ, w = 1 + Rn() * 1.5, h = 1 + Rn() * 1.5;
                Rub(x0, y0, w, h, (float)al);
            }
            for (int q = 0; q < N; q++)
            {
                int x = q % SZ, y = q / SZ;
                px[(SZ - 1 - y) * SZ + x] = new Color32(Byte(cr[q]), Byte(cg[q]), Byte(cb[q]), Byte(ca[q]));
            }
            p.Tex.SetPixels32(px); p.Tex.Apply(false);
        }

        static byte Byte(float v) => (byte)Mathf.Clamp(Mathf.RoundToInt(v * 255), 0, 255);

        // one pass of a stroke over its first n segments: the coverage of a round-capped line w wide, laid over (source-over)
        void Pass(Stroke st, int n, float w, float al)
        {
            float hw = w / 2, x0 = 1e9f, y0 = 1e9f, x1 = -1e9f, y1 = -1e9f;
            for (int k = 0; k <= n; k++)
            {
                float x = st.P[2 * k] * SZ, y = st.P[2 * k + 1] * SZ;
                x0 = Mathf.Min(x0, x); y0 = Mathf.Min(y0, y); x1 = Mathf.Max(x1, x); y1 = Mathf.Max(y1, y);
            }
            int i0 = Mathf.Max(0, Mathf.FloorToInt(x0 - hw - 1)), i1 = Mathf.Min(SZ - 1, Mathf.CeilToInt(x1 + hw + 1));
            int j0 = Mathf.Max(0, Mathf.FloorToInt(y0 - hw - 1)), j1 = Mathf.Min(SZ - 1, Mathf.CeilToInt(y1 + hw + 1));
            if (i0 > i1 || j0 > j1) return;
            for (int j = j0; j <= j1; j++) for (int i = i0; i <= i1; i++) cov[j * SZ + i] = 0;
            for (int k = 0; k < n; k++)
            {
                float ax = st.P[2 * k] * SZ, ay = st.P[2 * k + 1] * SZ, bx = st.P[2 * k + 2] * SZ, by = st.P[2 * k + 3] * SZ, dx = bx - ax, dy = by - ay, ll = dx * dx + dy * dy;
                int si0 = Mathf.Max(i0, Mathf.FloorToInt(Mathf.Min(ax, bx) - hw - 1)), si1 = Mathf.Min(i1, Mathf.CeilToInt(Mathf.Max(ax, bx) + hw + 1));
                int sj0 = Mathf.Max(j0, Mathf.FloorToInt(Mathf.Min(ay, by) - hw - 1)), sj1 = Mathf.Min(j1, Mathf.CeilToInt(Mathf.Max(ay, by) + hw + 1));
                for (int j = sj0; j <= sj1; j++)
                    for (int i = si0; i <= si1; i++)
                    {
                        float qx = i + .5f, qy = j + .5f, tt = ll > 0 ? Mathf.Clamp01(((qx - ax) * dx + (qy - ay) * dy) / ll) : 0;
                        float ex = ax + dx * tt - qx, ey = ay + dy * tt - qy, cv = Mathf.Clamp01(hw + .5f - Mathf.Sqrt(ex * ex + ey * ey));
                        int q = j * SZ + i; if (cv > cov[q]) cov[q] = cv;
                    }
            }
            for (int j = j0; j <= j1; j++)
                for (int i = i0; i <= i1; i++)
                {
                    int q = j * SZ + i; float sa = al * cov[q];
                    if (sa <= 0) continue;
                    float da = ca[q] * (1 - sa), oa = sa + da;
                    cr[q] = (st.R * sa + cr[q] * da) / oa; cg[q] = (st.G * sa + cg[q] * da) / oa; cb[q] = (st.B * sa + cb[q] * da) / oa; ca[q] = oa;
                }
        }

        // a speck of grain: destination-out over the pixels the rectangle covers, by how much of each it covers
        void Rub(double x0, double y0, double w, double h, float al)
        {
            int i0 = Math.Max(0, (int)Math.Floor(x0)), i1 = Math.Min(SZ - 1, (int)Math.Ceiling(x0 + w) - 1);
            int j0 = Math.Max(0, (int)Math.Floor(y0)), j1 = Math.Min(SZ - 1, (int)Math.Ceiling(y0 + h) - 1);
            for (int j = j0; j <= j1; j++)
                for (int i = i0; i <= i1; i++)
                {
                    double ox = Math.Min(i + 1, x0 + w) - Math.Max(i, x0), oy = Math.Min(j + 1, y0 + h) - Math.Max(j, y0);
                    if (ox <= 0 || oy <= 0) continue;
                    ca[j * SZ + i] *= 1 - al * (float)(ox * oy);
                }
        }

        void LateUpdate()
        {
            var kids = View != null ? View.Kids : null;
            if (kids == null || quad == null) return;
            gone.Clear();
            foreach (var kv in pics) if (!kids.MEL.Contains(kv.Key)) gone.Add(kv.Key);
            foreach (var S in gone) { var p = pics[S]; Destroy(p.Tex); Destroy(p.Mat); pics.Remove(S); }
            int w = View.Land.W;
            foreach (var S in kids.MEL)
            {
                if (!pics.TryGetValue(S, out var p))
                {
                    p = new Pic { Tex = new Texture2D(SZ, SZ, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear } };
                    p.Mat = new Material(sh) { mainTexture = p.Tex };
                    pics[S] = p;
                }
                if (p.Step != S.Last) { p.Step = S.Last; Paint(S, p); }
                double x = S.C % w + .5, z = S.C / w + .5;
                p.Mat.SetColor(ColorId, new Color(1, 1, 1, (float)S.F));
                var m = Matrix4x4.TRS(LandView.ToWorld(x + TerraMath.Wdx(x, z), View.Land.StandY(x, z) + .012, z + TerraMath.Wdz(x, z)), Quaternion.AngleAxis(-(float)(S.Ry * Mathf.Rad2Deg), Vector3.up), Vector3.one);
                Graphics.DrawMesh(quad, m, p.Mat, 0, null, 0, null, false, false);
            }
        }
    }
}
