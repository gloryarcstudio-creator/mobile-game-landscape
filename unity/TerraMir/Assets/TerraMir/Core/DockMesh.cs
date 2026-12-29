// The landing by the pier (step U19): the prototype's makeHomeDock(), built from the same boxes, posts and
// boards. A paved square at the pier's foot (quayLanding), a stone bank wall out into the water (bankWall117),
// a gangway of boards on posts down to the berth and a short jetty along it (boardwalk, dockBeam, pile117 with
// the ripple around a post that stands in the water, pileWash117), and a lantern at its end (dockLantern).
// Everything is in prototype coordinates (z not mirrored), one colour (0xRRGGBB) per triangle, three.js winding;
// the boxes, cylinders and the ring are the shapes of BoxGeometry, CylinderGeometry(…, 8) and RingGeometry.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public struct V3
    {
        public double X, Y, Z;
        public V3(double x, double y, double z) { X = x; Y = y; Z = z; }
        public static V3 operator +(V3 a, V3 b) => new V3(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
        public static V3 operator -(V3 a, V3 b) => new V3(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
        public static V3 operator *(V3 a, double s) => new V3(a.X * s, a.Y * s, a.Z * s);
        public V3 Lerp(V3 b, double t) => new V3(X + (b.X - X) * t, Y + (b.Y - Y) * t, Z + (b.Z - Z) * t);
    }

    public sealed partial class DockMesh
    {
        public readonly List<V3> Pos = new List<V3>();     // three per triangle
        public readonly List<int> Col = new List<int>();   // one per triangle
        public int Tris => Col.Count;

        readonly LandShape land;
        const double WATER = LandShape.WATER;
        static readonly int[] Timber = { 0xbc895e, 0xd2a775, 0xbf9166, 0xd2a273, 0xbe8c62, 0xcba172 };   // chartTimber

        Func<double, double, double> bed; double sea = WATER;      // step U784 (Core/Haven): the ground and the water of a model that stands on no island

        DockMesh(LandShape land) { this.land = land; }

        // makeHomeDock(parts, pierLayout(b)) for a pier at bi, bj; null when it has no open water beside it
        public static DockMesh Build(LandShape land, Construction sites, int bi, int bj)
        {
            int best = sites.PierBerth(bi, bj, out double angle);
            if (best < 0) return null;
            var m = new DockMesh(land);
            double x = bi + 1, z = bj + 1;
            var origin = new V3(x + TerraMath.Wdx(x, z), land.SampleY(x, z), z + TerraMath.Wdz(x, z));
            double wi = best % land.W + .5, wj = best / land.W + .5;
            double vx = wi + TerraMath.Wdx(wi, wj) - origin.X, vz = wj + TerraMath.Wdz(wi, wj) - origin.Z, len = Math.Sqrt(vx * vx + vz * vz);
            double dx = vx / len, dz = vz / len;
            V3 At(double forward, double side, double y) => new V3(origin.X + dx * forward + dz * side, y, origin.Z + dz * forward - dx * side);
            double dry = origin.Y, dY = WATER + .28;
            m.QuayLanding(At(.08, 0, dry + .042), angle, 1.70, 1.30);
            const double offset = .71;
            var mid = At(len - .10, offset, dY);
            m.BankWall(At(-.12, offset * .53, dry + .095), At(len * .66, offset * .85, dY + .045), .78);
            m.Boardwalk(At(.30, offset * .66, dry + .12), mid, .75, dry - dY > .4);
            m.Boardwalk(mid, At(len + .93, offset, dY), .64, false);
            m.Lantern(At(len + .93, offset + .23, dY));
            return m;
        }

        // refreshStiltAccess117(): each finished stilt house turned to its shore, the piles from under its floor down to the
        // bed where the water is deeper, and a boardwalk from its door to the shore (step U101)
        public static DockMesh StiltAccess(LandShape land, Construction sites, Sculpt fine = null)
        {
            var m = new DockMesh(land) { fine = fine };
            var r = sites.Reach();
            foreach (var b in sites.List)
            {
                if (!Construction.Stilt(b) || !b.Done) continue;
                if (!sites.StiltShore(b.I, b.J, r, out var home, out var foot)) continue;
                double a = Math.Atan2(foot.X - home.X, foot.Z - home.Z), ca = Math.Cos(a), sa = Math.Sin(a);
                b.Rot = a;
                double x = b.I + 1, z = b.J + 1;
                var p = new V3(x + TerraMath.Wdx(x, z), Math.Max(WATER, LandShape.LevelY(land.Heights[land.Idx(b.I, b.J)])), z + TerraMath.Wdz(x, z));
                foreach (double xx in new[] { -.69, .65 })
                    foreach (double zz in new[] { -.57, .57, .89 })
                    {
                        double fy = p.Y - .49, px = p.X + xx * ca + zz * sa, pz = p.Z - xx * sa + zz * ca, bed = m.Ground(px, pz);
                        if (bed < fy && fine != null) Herds.Pierpile(fine, px, pz, bed - .093, fy + .040, m.sea, .052, false, 40 + m.own++);      // step U1080
                        else if (bed < fy) m.Bx(.092, fy - bed + .11, .092, px, (fy + bed) * .5 - .038, pz, 0x71958a, a);
                    }
                m.Boardwalk(new V3(p.X + sa * .81, p.Y + .43, p.Z + ca * .81), new V3(foot.X, foot.Y + .068, foot.Z), .52, false);
            }
            return m;
        }

        double Ground(double X, double Z) { if (bed != null) return bed(X, Z); TerraMath.Unwarp(X, Z, out double x, out double z); return land.SampleY(x, z); }

        // ---------- the prototype's pieces ----------

        void QuayLanding(V3 mid, double angle, double w, double d)
        {
            int[] cols = { 0xccbda4, 0xd9cdb4, 0xb6b0a3, 0xe0cfaf };
            for (int j = 0; j < 3; j++)
                for (int i = 0; i < 4; i++)
                {
                    var o = RotY(new V3(((i + .5) / 4 - .5) * w, 0, ((j + .5) / 3 - .5) * d), angle) + mid;
                    double bottom = Math.Min(mid.Y - .19, Ground(o.X, o.Z) - .09), height = mid.Y + .008 - bottom;
                    Bx(w / 4 - .008, height, d / 3 - .009, o.X, bottom + height * .5, o.Z, cols[(i + 3 * j) % 4], angle);
                }
        }

        void Lantern(V3 p)
        {
            if (fine != null) { Herds.Pierlamp(fine, D(p)); return; }
            Bx(.065, .74, .065, p.X, p.Y + .37, p.Z, 0x655849);
            Bx(.17, .025, .17, p.X, p.Y + .75, p.Z, 0x34494a);
            Bx(.105, .155, .105, p.X, p.Y + .84, p.Z, 0xf8cf79);
            Bx(.19, .05, .19, p.X, p.Y + .94, p.Z, 0x38545a);
        }

        void BankWall(V3 start, V3 end, double width)
        {
            double len = Math.Sqrt((end.X - start.X) * (end.X - start.X) + (end.Z - start.Z) * (end.Z - start.Z));
            if (len < .12) return;
            double yaw = Math.Atan2(end.X - start.X, end.Z - start.Z);
            int steps = (int)Math.Ceiling(len / .34);
            int[] colors = { 0xb5ad98, 0xc2bfaa, 0xa6aca0, 0xd0c6ae };
            for (int k = 0; k < steps; k++)
            {
                double u = (k + .5) / steps;
                var m = start.Lerp(end, u);
                double surface = Ground(m.X, m.Z), top = m.Y - .052, bed = Math.Min(top - .14, surface - .085);
                int layers = Math.Max(1, (int)Math.Ceiling((top - bed) / .18));
                double h = (top - bed) / layers;
                for (int j = 0; j < layers; j++)
                {
                    double w = width * (1 + .17 * (1 - (double)j / layers)) * (1 - .17 * u);
                    Bx(w, h + .008, len / steps + .008, m.X, bed + (j + .5) * h, m.Z, colors[(j * 3 + k) % 4], yaw);
                }
                Bx(width * (1 - .17 * u) + .034, .056, len / steps - .010, m.X, top + .014, m.Z, colors[(k + 1) % 4], yaw);
            }
        }

        void Boardwalk(V3 a, V3 b, double width, bool rail)
        {
            double ddx = b.X - a.X, ddz = b.Z - a.Z, len = Math.Sqrt(ddx * ddx + ddz * ddz);
            if (len < .08) return;
            double ux = ddx / len, uz = ddz / len;
            var side = new V3(uz, 0, -ux);
            int count = Math.Max(1, (int)Math.Ceiling(len / .19));
            for (int k = 0; k < count; k++)
            {
                var lo = a.Lerp(b, (double)k / count); var hi = a.Lerp(b, (double)(k + 1) / count);
                lo = lo.Lerp(hi, .025);
                Beam(lo, hi, width, .088, Timber[(k * 7 + count) % 6]); if (fine != null) Nails(lo, hi, width * .5 - .065, .044);
            }
            foreach (int sign in new[] { -1, 1 })
            {
                var off = side * (sign * (width * .5 - .065));
                var lo = a + off; var hi = b + off;
                lo.Y -= .09; hi.Y -= .09;
                Beam(lo, hi, .09, .14, 0x81583d);
                int spans = Math.Max(1, (int)Math.Ceiling(len / 1.24));
                bool hasPrev = false; V3 prev = default;
                for (int k = 0; k <= spans; k++)
                {
                    var post = lo.Lerp(hi, (double)k / spans); post.Y += .09;
                    Pile(post, .059, rail ? .38 : .15);
                    if (rail) { post.Y += .32; if (hasPrev) Beam(prev, post, .038, .042, 0xbb975e); prev = post; hasPrev = true; }
                }
            }
        }

        // dockBeam: a box from a to b, turned with Euler(-atan2(v.y, h), atan2(v.x, v.z), 0, 'YXZ')
        void Beam(V3 a, V3 b, double width, double height, int color)
        {
            var v = b - a;
            double h = Math.Sqrt(v.X * v.X + v.Z * v.Z), length = Math.Sqrt(v.X * v.X + v.Y * v.Y + v.Z * v.Z);
            if (length < .001) return;
            double pitch = -Math.Atan2(v.Y, h), yaw = Math.Atan2(v.X, v.Z);
            var c = a.Lerp(b, .5);
            Box(width, height, length, p => RotY(RotX(p, pitch), yaw) + c, color);
        }

        void Pile(V3 point, double r, double cap)
        {
            double bottom = Math.Min(Ground(point.X, point.Z) - .12, point.Y - .38);
            if (fine != null) { Herds.Pierpile(fine, point.X, point.Z, bottom, point.Y + cap, sea, r, cap > .2 && own % 3 == 0, own++); if (Math.Min(sea, point.Y + cap) > bottom) Wash(point, r); return; }
            double wetTop = Math.Min(sea, point.Y + cap), dryStart = Math.Max(bottom, wetTop);
            if (wetTop > bottom)
            {
                double middle = Math.Max(bottom, wetTop - .26);
                if (middle > bottom) Cyl(r * .87, r, middle - bottom, new V3(point.X, (bottom + middle) * .5, point.Z), 0x91c3b7);
                if (wetTop > middle) Cyl(r, r * .87, wetTop - middle, new V3(point.X, (wetTop + middle) * .5, point.Z), 0x6d9285);
                Wash(point, r);
            }
            if (point.Y + cap > dryStart) Cyl(r * .92, r, point.Y + cap - dryStart, new V3(point.X, (point.Y + cap + dryStart) * .5, point.Z), 0x82573d);
            Cyl(r * 1.11, r * 1.11, .038, new V3(point.X, point.Y + cap - .043, point.Z), 0x485b5c);
        }

        // pileWash117: RingGeometry(r·1.30, r·1.52, 14, 1, .48, 4.65).rotateX(-π/2) at M4(x, WATER + .014, z, 1, 1, .88, x·.32)
        void Wash(V3 point, double r)
        {
            if (Ground(point.X, point.Z) > sea - .07) return;
            double ri = r * 1.30, ro = r * 1.52, t0 = .48, tl = 4.65, ry = point.X * .32;
            var at = new V3(point.X, sea + .014, point.Z);
            V3 P(double rad, double th)
            {
                var q = new V3(rad * Math.Cos(th), 0, -rad * Math.Sin(th));   // (x, y, 0) after rotateX(-π/2)
                q.Z *= .88;
                return RotY(q, ry) + at;
            }
            for (int s = 0; s < 14; s++)
            {
                double a = t0 + tl * s / 14, b = t0 + tl * (s + 1) / 14;
                Tri(P(ri, a), P(ro, a), P(ro, b), 0x9bd5c3);
                Tri(P(ri, a), P(ro, b), P(ri, b), 0x9bd5c3);
            }
        }

        // ---------- shapes ----------

        void Bx(double w, double h, double d, double x, double y, double z, int color, double ry = 0)
        {
            var c = new V3(x, y, z);
            Box(w, h, d, p => RotY(p, ry) + c, color);
        }

        // BoxGeometry(w, h, d): six faces, each wound counter-clockwise seen from outside
        void Box(double w, double h, double d, Func<V3, V3> to, int color)
        {
            if (fine != null) { Shaped(w, h, d, to, color); return; }      // step U1078 (Core/Pierwork)
            double a = w / 2, b = h / 2, e = d / 2;
            void Face(V3 n, V3 u, V3 v)   // u × v = n
            {
                V3 p0 = n - u - v, p1 = n + u - v, p2 = n + u + v, p3 = n - u + v;
                Tri(to(p0), to(p1), to(p2), color); Tri(to(p0), to(p2), to(p3), color);
            }
            Face(new V3(a, 0, 0), new V3(0, 0, -e), new V3(0, b, 0));
            Face(new V3(-a, 0, 0), new V3(0, 0, e), new V3(0, b, 0));
            Face(new V3(0, b, 0), new V3(a, 0, 0), new V3(0, 0, -e));
            Face(new V3(0, -b, 0), new V3(a, 0, 0), new V3(0, 0, e));
            Face(new V3(0, 0, e), new V3(a, 0, 0), new V3(0, b, 0));
            Face(new V3(0, 0, -e), new V3(-a, 0, 0), new V3(0, b, 0));
        }

        // CylinderGeometry(rTop, rBottom, h, 8) at M4(c): the side and both caps, x = r·sin θ, z = r·cos θ
        void Cyl(double rt, double rb, double h, V3 c, int color)
        {
            const int seg = 8;
            double y0 = c.Y - h / 2, y1 = c.Y + h / 2;
            for (int s = 0; s < seg; s++)
            {
                double ta = 2 * Math.PI * s / seg, tb = 2 * Math.PI * (s + 1) / seg;
                var A = new V3(c.X + rb * Math.Sin(ta), y0, c.Z + rb * Math.Cos(ta));
                var B = new V3(c.X + rb * Math.Sin(tb), y0, c.Z + rb * Math.Cos(tb));
                var C = new V3(c.X + rt * Math.Sin(tb), y1, c.Z + rt * Math.Cos(tb));
                var D = new V3(c.X + rt * Math.Sin(ta), y1, c.Z + rt * Math.Cos(ta));
                Tri(A, B, C, color); Tri(A, C, D, color);
                Tri(new V3(c.X, y1, c.Z), D, C, color);   // top, facing up
                Tri(new V3(c.X, y0, c.Z), B, A, color);   // bottom, facing down
            }
        }

        void Tri(V3 a, V3 b, V3 c, int color) { Pos.Add(a); Pos.Add(b); Pos.Add(c); Col.Add(color); }

        // three.js rotation.y and rotation.x (right-handed)
        static V3 RotY(V3 p, double a) { double c = Math.Cos(a), s = Math.Sin(a); return new V3(p.X * c + p.Z * s, p.Y, -p.X * s + p.Z * c); }
        static V3 RotX(V3 p, double a) { double c = Math.Cos(a), s = Math.Sin(a); return new V3(p.X, p.Y * c - p.Z * s, p.Y * s + p.Z * c); }
    }
}
