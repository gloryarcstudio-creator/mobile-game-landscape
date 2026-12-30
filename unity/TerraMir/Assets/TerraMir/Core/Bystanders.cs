// Step U890: where everybody stands, animals of all kinds and residents, so that they go round each other whichever scene they belong to. Core/Berths and Core/YardRoom keep the animals of one scene apart, Core/Elbows the
// residents; each of them tells here where its own are drawn, Runtime/Draws tells of the animals that are in none of them (a cow, a fox, a tortoise), and each gives way to all the others by what was told in the
// frame before. A body is a bar as long and as thick as the animal; a resident is a round one. Next is called once a frame, and whoever was not told of since then is no longer in the way.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Bystanders
    {
        // Whose: what moves it aside itself, or null for one that never gives way; Person: a resident; Ahead: so far before it, along Sin and Cos, it will be in a moment (step U1100): the others leave its way
        public struct Body { public double X, Y, Z, Sin, Cos, Half, Thick, Ahead; public object Whose; public bool Person; }
        public const double HIGH = .3;                                  // whoever is so much higher or lower is on a roof, on a bridge or in the air
        const int MOST = 2048;                                          // when nobody calls Next
        Body[] last = new Body[128], now = new Body[128]; int n, m;
        public int Count => n;
        public ref readonly Body this[int k] => ref last[k];

        public void Next() { (last, now) = (now, last); n = m; m = 0; for (int k = 0; k < now.Length; k++) now[k].Whose = null; }

        public void Tell(object whose, double x, double y, double z, double sin, double cos, double half, double thick, bool person = false, double ahead = 0, bool thing = false)
        {
            if (m >= MOST || whose == null && !person && !thing && Twice(x, y, z, sin, cos, half * 2 + thick)) return; if (m == now.Length) Array.Resize(ref now, m * 2); now[m++] = new Body { X = x, Y = y, Z = z, Sin = sin, Cos = cos, Half = half, Thick = thick, Ahead = ahead, Whose = whose, Person = person };
        }

        // step U1007: an animal whose scene has told of it is told of once more when it is drawn, unless its model is in the list below. Impalas, zebras, wild dogs, reindeer and iguanas were not in it: each gave way to
        // its own likeness and stood half a cell beside its place. One that lies on one of them, the same way, is that animal itself, which is smaller while it fades in, but not larger
        const double SAME = .45, ALONG = .97, LIKE = 1.6;
        bool Twice(double x, double y, double z, double sin, double cos, double length)
        {
            for (int k = 0; k < m; k++)
            {
                ref readonly var b = ref now[k]; if (b.Whose == null || b.Person) continue; if (length > LIKE * (b.Half * 2 + b.Thick)) continue; double dx = x - b.X, dz = z - b.Z, r = SAME * (b.Half + b.Thick); if (dx * dx + dz * dz < r * r && Math.Abs(y - b.Y) < HIGH && Math.Abs(sin * b.Sin + cos * b.Cos) > ALONG) return true;
            }
            return false;
        }

        // the models whose scenes tell of them themselves, with Berths or YardRoom: the others are told of when they are drawn
        static readonly HashSet<string> TOLD = new HashSet<string>(("hen sheep rs_sh_sheep yg_body rooster turkey pheasant cat duck swan cygnet sparrow crab bustard capybara arm_body ibs_body mfl_body pgf_body sdp_body rs_bis_body rs_hrs_body tt_male tt_hen rs_gs_goose nh_hen nh_chick").Split(' '));
        public static bool Told(string model) => TOLD.Contains(model);

        // step U1143: a cat stood in the sawhorse, under the saw, and hens in the net mender's rack. What the residents' scenes put on the ground is gone round as well, by whoever has no part in the scene (thing in Tell: it is nobody's likeness)
        static readonly HashSet<string> THINGS = new HashSet<string>("rs_pl_horse rs_pl_log rs_smb_trestle rs_smb_fire rs_vdr_barrel rs_pht_stump rs_pht_churn rs_kra_frame rs_kra_stack rs_fks_table rs_uha_stones rs_uha_logs rs_uha_seat rs_nts_rack rs_nts_basket rs_pn_basket rs_pol_rack rs_kd_block rs_rzb_stool rs_rzb_block rs_vz_stool rs_fg_tripod rs_vnk_rack rs_psd_bench kb_pit rs_kp_basket rs_brt_tub rs_mk_stool rs_ws_basket rs_shl_basket".Split(' '));
        public static bool Laid(string model) => THINGS.Contains(model); public static IEnumerable<string> Things => THINGS;

        // whether nobody stands within r of a point of the drawn map (step U981): for a bird that looks where to come down
        public bool Free(double x, double z, double r)
        {
            for (int k = 0; k < Count; k++) { ref readonly var b = ref last[k]; double dx = x - b.X, dz = z - b.Z, far = r + b.Half + b.Thick / 2; if (dx * dx + dz * dz < far * far) return false; } return true;
        }

        // what the body at x, z has to give way to the k-th: how far it is in it, and the direction out; 0: not at all. share: how much of the way is its own to go
        public double In(int k, object whose, double x, double y, double z, double sin, double cos, double half, double thick, out double nx, out double nz, out double share)
        {
            nx = nz = share = 0; ref var b = ref last[k]; if (ReferenceEquals(b.Whose, whose) || Math.Abs(b.Y - y) > HIGH) return 0; double far = b.Ahead / 2, ux = x - b.X - b.Sin * far, uz = z - b.Z - b.Cos * far, its = b.Half + far, room = (thick + b.Thick) / 2, reach = half + its + room; if (ux > reach || ux < -reach || uz > reach || uz < -reach) return 0;
            double d = Between(ux, uz, sin, cos, half, b.Sin, b.Cos, its, room, out nx, out nz); if (d >= room) return 0; share = b.Whose == null ? 1 : b.Thick / (thick + b.Thick); return room - d;
        }

        // step U894: how much of a place at x, y, z (the body of the one a walk goes with) somebody hides from an eye, 0 to 1. Whoever is at the place itself is the one who is looked at
        public const double TALL = .52, HERE = .35;
        public double Hide(double ex, double ey, double ez, double x, double y, double z)
        {
            double dx = x - ex, dz = z - ez, l = Math.Sqrt(dx * dx + dz * dz), sum = 0; if (l < HERE) return 0; dx /= l; dz /= l;
            for (int k = 0; k < n && sum < 1; k++)
            {
                ref var b = ref last[k]; double ux = b.X - ex, uz = b.Z - ez, t = ux * dx + uz * dz; if (t <= 0 || t >= l) continue; double wide = b.Half * Math.Abs(b.Sin * dz - b.Cos * dx) + (b.Person ? .15 : b.Thick / 2), off = Math.Abs(ux * dz - uz * dx) - wide; if (off > .10) continue;
                if ((b.X - x) * (b.X - x) + (b.Z - z) * (b.Z - z) < HERE * HERE) continue; double tall = b.Person ? TALL : Math.Min(TALL * 1.6, (b.Half + b.Thick) * 1.1), at = ey + (y - ey) * t / l - b.Y; if (at < -.05 || at > tall) continue;
                sum += Math.Min(1, (.10 - off) / .16);
            }
            return Math.Min(1, sum);
        }

        // how near the middle lines of two bodies come, the first being ux, uz from the second, and the way from the second to the first there; where they cross or one lies along the other, the way to the side: along
        // its length one would come out at the other end
        public static double Between(double ux, double uz, double sa, double ca, double ha, double sb, double cb, double hb, double room, out double nx, out double nz)
        {
            double best = 1e9, bx = 0, bz = 0;
            for (int e = 0; e < 4; e++)      // the nearest place of two lines is at an end of one of them, unless they cross
            {
                bool first = e < 2; double s = first ? 1 : -1, sp = first ? sa : sb, cp = first ? ca : cb, sq = first ? sb : sa, cq = first ? cb : ca, end = (e & 1) == 0 ? 1 : -1; end *= first ? ha : hb;
                double far = first ? hb : ha, ex = ux * s + sp * end, ez = uz * s + cp * end, t = Math.Max(-far, Math.Min(far, ex * sq + ez * cq)), wx = ex - sq * t, wz = ez - cq * t, d = wx * wx + wz * wz; if (d < best) { best = d; bx = wx * s; bz = wz * s; }
            }
            double cross = sa * cb - ca * sb; bool over = false; if (Math.Abs(cross) > 1e-6) { double t = (uz * sb - ux * cb) / cross, r = (uz * sa - ux * ca) / cross; over = Math.Abs(t) <= ha && Math.Abs(r) <= hb; }
            double l = Math.Sqrt(best); if (over || l < room * .2)
            {
                double la = ux * ca - uz * sa, lb = ux * cb - uz * sb; if (Math.Abs(lb) > Math.Abs(la) + .02) { double s = lb < 0 ? -1 : 1; nx = cb * s; nz = -sb * s; } else { double s = la < 0 ? -1 : 1; nx = ca * s; nz = -sa * s; } return over ? 0 : l;
            }
            nx = bx / l; nz = bz / l; return l;
        }
    }
}
