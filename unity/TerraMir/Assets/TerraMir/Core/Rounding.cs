// Step U727: soft edges for the boxes of the page's models. Its animals are put together of boxes (a pig's body, legs, heads) with edges as sharp as a crate's, which beside
// the round people looks unfinished. A box is found among the corners of a model (BoxGeometry: twelve triangles one after another) and given round edges: a small one gets a
// bevel with the light running over it, a large one a bevel of two steps. The size stays the same, the corners are drawn in.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Rounding
    {
        public const int CORNERS = 36;                                          // of a box, three to a triangle
        const double POST = .92, HEAD = .8, SLIGHT = .012;
        public const double LIVING = .62, STRIPED = .34, MADE = .3, LARGE = .045, LEAST = .007, MOST = .05, BULK = .11;     // how much of half the shortest side goes into the bevel: animals, a piglet with its stripes laid on the sides, things; a side from which on it has two steps;
                                                                                                 // a side under which nothing is done; the widest bevel of a thing and of an animal

        // which of the scenes' models are animals (step U729): the rest of them are things
        static readonly HashSet<string> ALIVE = new HashSet<string> { "rs_bis_", "rs_zbk_", "rs_crn_", "rs_gs_", "rs_hrs_", "rs_elk_", "rs_ml_mole", "rs_sl_", "rs_egl_", "rs_sbk_dog", "rs_sbk_tail", "rs_sh_sheep", "rs_osl_body", "rs_osl_head", "rs_osl_leg", "rs_osl_tail", "rs_ls_chick",
            "rs_bh_horse", "rs_bh_leg", "rs_ri_rider", "rs_pg_horse", "rs_pg_rook", "rs_pik_body", "rs_pik_tail", "rs_pik_fry", "rs_fks_dove", "rs_fks_wing", "rs_og_parrot" };
        public static double Share(string type, bool animals)
        {
            if (!animals) return MADE; if (type == "boar_pig") return STRIPED; if (!type.StartsWith("rs_", StringComparison.Ordinal) && !type.StartsWith("kb_", StringComparison.Ordinal)) return LIVING;
            foreach (var a in ALIVE) if (type.StartsWith(a, StringComparison.Ordinal)) return LIVING; return MADE;
        }

        // p: nine numbers a triangle. Whether the CORNERS corners from k on are a box; o: its middle, a, b, c: halves of its sides
        public static bool Box(float[] p, int k, double[] o, double[] a, double[] b, double[] c)
        {
            if ((k + CORNERS) * 3 > p.Length) return false; int q = k * 3;
            // the right angle of the first triangle gives two of the sides
            int s = -1; for (int i = 0; i < 3 && s < 0; i++) { double d = 0, la = 0, lb = 0; for (int x = 0; x < 3; x++) { double u = p[q + (i + 1) % 3 * 3 + x] - p[q + i * 3 + x], v = p[q + (i + 2) % 3 * 3 + x] - p[q + i * 3 + x]; d += u * v; la += u * u; lb += v * v; } if (la > 1e-10 && lb > 1e-10 && Math.Abs(d) < .004 * Math.Sqrt(la * lb)) s = i; }
            if (s < 0) return false; for (int x = 0; x < 3; x++) { a[x] = (p[q + (s + 1) % 3 * 3 + x] - p[q + s * 3 + x]) * .5; b[x] = (p[q + (s + 2) % 3 * 3 + x] - p[q + s * 3 + x]) * .5; }
            double nx = a[1] * b[2] - a[2] * b[1], ny = a[2] * b[0] - a[0] * b[2], nz = a[0] * b[1] - a[1] * b[0], l = Math.Sqrt(nx * nx + ny * ny + nz * nz); if (l < 1e-12) return false; nx /= l; ny /= l; nz /= l;
            double far = 0; for (int i = 0; i < CORNERS; i++) { double h = 0; for (int x = 0; x < 3; x++) h += (p[q + i * 3 + x] - p[q + s * 3 + x]) * (x == 0 ? nx : x == 1 ? ny : nz); if (Math.Abs(h) > Math.Abs(far)) far = h; }
            c[0] = nx * far * .5; c[1] = ny * far * .5; c[2] = nz * far * .5; for (int x = 0; x < 3; x++) o[x] = p[q + s * 3 + x] + a[x] + b[x] + c[x];
            double A = Dot(a, a), B = Dot(b, b), C = Dot(c, c); if (A < 1e-9 || B < 1e-9 || C < 1e-9) return false;
            // every corner is one of the eight, every triangle lies in one of the six faces
            for (int t = 0; t < CORNERS; t += 3)
            {
                int same = 7, sign = 0; for (int i = 0; i < 3; i++)
                {
                    int e = q + (t + i) * 3; double x = p[e] - o[0], y = p[e + 1] - o[1], z = p[e + 2] - o[2], u = (x * a[0] + y * a[1] + z * a[2]) / A, v = (x * b[0] + y * b[1] + z * b[2]) / B, w = (x * c[0] + y * c[1] + z * c[2]) / C;
                    if (Math.Abs(Math.Abs(u) - 1) > .02 || Math.Abs(Math.Abs(v) - 1) > .02 || Math.Abs(Math.Abs(w) - 1) > .02) return false; int at = (u > 0 ? 1 : 0) | (v > 0 ? 2 : 0) | (w > 0 ? 4 : 0); if (i == 0) sign = at; else same &= ~(at ^ sign);
                }
                if (same != 1 && same != 2 && same != 4) return false;
            }
            return true;
        }

        // how far the edges of a box are drawn in
        public static double Bevel(double[] a, double[] b, double[] c, double share) => Math.Min(share >= LIVING ? BULK : MOST, Least(a, b, c) * .5 * (share >= LIVING ? Flesh(a, b, c, share) : share));
        // Step U763: a neck, a muzzle, a trunk, whose cross-section is nearly a square, is round; a head is rounder than a flat part
        static double Flesh(double[] a, double[] b, double[] c, double share)
        {
            double x = Dot(a, a), y = Dot(b, b), z = Dot(c, c), least = Math.Min(x, Math.Min(y, z)), most = Math.Max(x, Math.Max(y, z)), mid = x + y + z - least - most; return least < .25 * mid || least < SLIGHT * SLIGHT ? share : most > 1.5 * mid ? POST : HEAD;
        }

        // The legs of an animal end where its body's edge was before that was rounded: those of the boxes (o, a, b, c each) that stand upright under a larger one grow up into it.
        // Which of them are legs (step U738) is said back: they become round and slender (Core/Limbs).
        public static bool[] Stand(List<double[][]> boxes, double share)
        {
            var legs = new bool[boxes.Count]; int at = -1;
            foreach (var leg in boxes)
            {
                at++; double h = Up(leg), w = Wide(leg, 0), d = Wide(leg, 2), top = leg[0][1] + h, to = top; if (h < 1.2 * Math.Max(w, d)) continue;
                foreach (var body in boxes)
                {
                    double H = Up(body), W = Wide(body, 0), D = Wide(body, 2), foot = body[0][1] - H, r = Bevel(body[1], body[2], body[3], share); if (body == leg || W * H * D < 2 * w * h * d || Math.Abs(leg[0][0] - body[0][0]) > W || Math.Abs(leg[0][2] - body[0][2]) > D) continue;
                    if (top > foot - .04 && top < foot + r * .8) to = Math.Max(to, foot + r * .8);
                    if (top > foot - .04 && leg[0][1] - h < foot - .5 * h && h > 1.5 * Math.Max(w, d) && Math.Min(w, d) > .55 * Math.Max(w, d) && Math.Min(w, d) >= Limbs.SLIM) legs[at] = true;
                }
                if (to <= top) continue; int tall = 1; for (int i = 2; i < 4; i++) if (Math.Abs(leg[i][1]) > Math.Abs(leg[tall][1])) tall = i; double more = (to - top) * .5, l = leg[tall][1]; for (int i = 0; i < 3; i++) { double step = leg[tall][i] / Math.Abs(l) * more; leg[tall][i] += step; leg[0][i] += l > 0 ? step : -step; }
            }
            return legs;
        }

        public static double Up(double[][] q) => Wide(q, 1);
        public static double Wide(double[][] q, int i) => Math.Abs(q[1][i]) + Math.Abs(q[2][i]) + Math.Abs(q[3][i]);

        // the shortest side
        public static double Least(double[] a, double[] b, double[] c) => 2 * Math.Sqrt(Math.Min(Dot(a, a), Math.Min(Dot(b, b), Dot(c, c))));
        internal static double Dot(double[] a, double[] b) => a[0] * b[0] + a[1] * b[1] + a[2] * b[2];

        // the box with round edges: where its corners are, which way the light meets them, and its triangles; turn: the triangles go the other way round
        public static void Make(double[] o, double[] a, double[] b, double[] c, double share, bool turn, List<float> pos, List<float> nor, List<int> tri)
        {
            double A = Math.Sqrt(Dot(a, a)), B = Math.Sqrt(Dot(b, b)), C = Math.Sqrt(Dot(c, c)), least = Math.Min(A, Math.Min(B, C)), r = Bevel(a, b, c, share); bool fine = least * 2 >= LARGE, round = r > .75 * least; if (round) fine = true;
            var ax = new[] { a, b, c }; var h = new[] { A, B, C }; int first = pos.Count / 3; bool right = Dot(Cross(a, b), c) > 0;
            for (int f = 0; f < 6; f++)                                         // the faces: along axis n, on the side s
            {
                int n = f / 2, u = (n + 1) % 3, v = (n + 2) % 3; double s = f % 2 == 0 ? 1 : -1; int at = pos.Count / 3, m = round ? 6 : fine ? 4 : 2;
                for (int i = 0; i < m; i++) for (int j = 0; j < m; j++)
                {
                    double x = round ? Ring(i, h[u], r) : Step(i, h[u], r, fine), y = round ? Ring(j, h[v], r) : Step(j, h[v], r, fine), ix = Math.Max(-(h[u] - r), Math.Min(h[u] - r, x)), iy = Math.Max(-(h[v] - r), Math.Min(h[v] - r, y)), dx = x - ix, dy = y - iy, l = Math.Sqrt(dx * dx + dy * dy + r * r); dx /= l; dy /= l; double dz = r / l;
                    // the light of a face bends a little toward its edges
                    double px = ix + dx * r, py = iy + dy * r, pz = h[n] - r + dz * r, tx = dx, ty = dy, tz = dz; if (!fine || dx == 0 && dy == 0) { tx += .22 * Math.Sign(x); ty += .22 * Math.Sign(y); l = Math.Sqrt(tx * tx + ty * ty + tz * tz); tx /= l; ty /= l; tz /= l; }
                    for (int k = 0; k < 3; k++) { pos.Add((float)(o[k] + ax[u][k] / h[u] * px + ax[v][k] / h[v] * py + ax[n][k] / h[n] * pz * s)); nor.Add((float)(ax[u][k] / h[u] * tx + ax[v][k] / h[v] * ty + ax[n][k] / h[n] * tz * s)); }
                }
                bool way = right == (s > 0) != turn; for (int i = 0; i + 1 < m; i++) for (int j = 0; j + 1 < m; j++) Four(tri, at + i * m + j, at + (i + 1) * m + j, at + (i + 1) * m + j + 1, at + i * m + j + 1, way);
            }
            if (fine) return;
            // a small one: the bevels between the faces (each face has its four corners i, j) and the eight corners
            int P(int n, int s, int x, int y, int z) { int i = n == 0 ? y : n == 1 ? z : x, j = n == 0 ? z : n == 1 ? x : y; return first + (n * 2 + s) * 4 + i * 2 + j; }       // the corner x, y, z (0, 1) of the box on the face of axis n; s: 0 on its far side, 1 on its near one
            for (int x = 0; x < 2; x++) for (int y = 0; y < 2; y++)
            {
                Edge(tri, P(0, 1 - x, x, y, 0), P(0, 1 - x, x, y, 1), P(1, 1 - y, x, y, 1), P(1, 1 - y, x, y, 0), pos, o, turn);
                Edge(tri, P(1, 1 - x, 0, x, y), P(1, 1 - x, 1, x, y), P(2, 1 - y, 1, x, y), P(2, 1 - y, 0, x, y), pos, o, turn);
                Edge(tri, P(2, 1 - x, y, 0, x), P(2, 1 - x, y, 1, x), P(0, 1 - y, y, 1, x), P(0, 1 - y, y, 0, x), pos, o, turn);
                for (int z = 0; z < 2; z++) Three(tri, P(0, 1 - x, x, y, z), P(1, 1 - y, x, y, z), P(2, 1 - z, x, y, z), pos, o, turn);
            }
        }

        static double Ring(int i, double h, double r) => (i < 3 ? -1 : 1) * (i == 0 || i == 5 ? h : i == 1 || i == 4 ? h - r * .55 : h - r);
        // where the i-th line of a face's grid runs: a small box has two, a large one four
        static double Step(int i, double h, double r, bool fine) => fine ? i == 0 ? -h : i == 1 ? -(h - r) : i == 2 ? h - r : h : i == 0 ? -(h - r) : h - r;
        internal static double[] Cross(double[] a, double[] b) => new[] { a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0] };
        static void Four(List<int> tri, int a, int b, int c, int d, bool way) { if (way) { tri.Add(a); tri.Add(b); tri.Add(c); tri.Add(a); tri.Add(c); tri.Add(d); } else { tri.Add(a); tri.Add(c); tri.Add(b); tri.Add(a); tri.Add(d); tri.Add(c); } }
        static void Edge(List<int> tri, int a, int b, int c, int d, List<float> pos, double[] o, bool turn) { Three(tri, a, b, c, pos, o, turn); Three(tri, a, c, d, pos, o, turn); }
        // a triangle that looks away from the middle
        internal static void Three(List<int> tri, int a, int b, int c, List<float> pos, double[] o, bool turn)
        {
            double ux = pos[b * 3] - pos[a * 3], uy = pos[b * 3 + 1] - pos[a * 3 + 1], uz = pos[b * 3 + 2] - pos[a * 3 + 2], vx = pos[c * 3] - pos[a * 3], vy = pos[c * 3 + 1] - pos[a * 3 + 1], vz = pos[c * 3 + 2] - pos[a * 3 + 2];
            double to = (uy * vz - uz * vy) * (pos[a * 3] - o[0]) + (uz * vx - ux * vz) * (pos[a * 3 + 1] - o[1]) + (ux * vy - uy * vx) * (pos[a * 3 + 2] - o[2]); tri.Add(a); if (to > 0 != turn) { tri.Add(b); tri.Add(c); } else { tri.Add(c); tri.Add(b); }
        }
    }
}
