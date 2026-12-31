// Step U726: where a resident of a scene holds its thing. The page's residents have no arms (a few scenes draw a pair of sticks), so a spade or a bucket moves by itself in front of
// them. From ArtRevision 455 they have arms (step U690), and here is for each thing the place of each hand on it, in the thing's own coordinates; the figures' hands go there
// (Runtime/Figures). A new thing that is held goes in the list; the stand's grips=1 tells how far from the hands its points are.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Grips
    {
        public enum Kind
        {
            Each,       // the right hand at R, the left at L (null: that hand is free)
            Pair,       // a hand at each of the two points, the right one at the point that is more to the right
            One,        // the nearer hand, at R
            Along,      // both hands on the rope or bar between R and L, each where it is nearest
            Ends,       // both hands at the nearer of the two points
        }
        public readonly struct At { public readonly double X, Y, Z; public At(double x, double y, double z) { X = x; Y = y; Z = z; } }
        public sealed class Grip { public Kind How; public At? R, L; public string St; public Grip Or; }     // St: only while the scene is there (null: always), else Or

        public const double REACH = .2, STRETCH = .3, ARM_X = .079, ARM_Y = .268;       // how far from the shoulder a hand goes to a thing; how far a scene's own sticks may be; the shoulders

        static At P(double x, double y, double z) => new At(x, y, z);
        static Grip Each(At r, At? l = null) => new Grip { How = Kind.Each, R = r, L = l };
        static Grip Left(At l) => new Grip { How = Kind.Each, L = l };
        static Grip Pair(double x, double y, double z) => new Grip { How = Kind.Pair, R = P(-x, y, z), L = P(x, y, z) };
        static Grip One(double x, double y, double z) => new Grip { How = Kind.One, R = P(x, y, z) };
        static Grip Along(At a, At b) => new Grip { How = Kind.Along, R = a, L = b };
        static Grip Ends(At a, At b) => new Grip { How = Kind.Ends, R = a, L = b };

        public static readonly Dictionary<string, Grip> OF = new Dictionary<string, Grip>
        {
            // tools with a long handle
            ["rs_vk_spade"] = Each(P(0, .2, 0), P(0, .3, 0)), ["rs_kp_fork"] = Each(P(0, .2, 0), P(0, .3, 0)), ["rs_scy"] = Each(P(.045, .3, 0), P(.042, .5, 0)), ["rs_hay_scythe"] = Each(P(0, 0, .14), P(0, 0, .01)),
            ["rs_kd_axe"] = Each(P(0, 0, .07), P(0, 0, 0)), ["rs_thr_handle"] = Each(P(0, 0, .02), P(0, 0, .08)), ["rs_smb_brush"] = Each(P(0, 0, .02), P(0, 0, .08)), ["rs_lw_brush"] = Each(P(0, 0, -.02), P(0, 0, -.07)),
            ["rs_pht_dash"] = Each(P(0, .1, 0), P(0, .06, 0)), ["rs_lm_pole"] = Each(P(0, .06, 0), P(0, .14, 0)), ["rs_kra_pole"] = Along(P(0, 0, 0), P(0, .3, 0)), ["rs_pl_saw"] = Ends(P(0, .05, -.265), P(0, .05, .265)),
            // tools for one hand
            ["rs_ws_paddle"] = Each(P(0, 0, -.02)), ["rs_pol_beater"] = One(0, .02, 0), ["rs_bnd_mallet"] = Left(P(0, .015, 0)), ["rs_wt_mallet"] = Left(P(0, .015, 0)), ["rs_nb_ham"] = Left(P(0, 0, .015)), ["rs_nts_needle"] = Each(P(0, 0, 0)),
            ["rs_sh_shears"] = Left(P(0, 0, -.03)), ["rs_uha_ladle"] = Each(P(0, 0, .19)), ["rs_jam_spoon"] = One(0, 0, .02), ["rs_arb_knife"] = Each(P(0, 0, -.05)), ["rs_rzb_knife"] = Each(P(0, 0, 0)), ["rs_rzb_spoon"] = Left(P(0, .045, 0)),
            ["rs_rzb_block"] = Left(P(0, .045, 0)), ["rs_fks_wand"] = Each(P(0, .01, 0)), ["rs_bm_rack"] = One(0, .02, 0), ["rs_fkl_spear"] = Left(P(0, 0, 0)), ["rs_fkl_torch"] = Each(P(0, .02, 0)), ["rs_wm_lamp"] = Each(P(.03, .055, 0)),
            ["rs_wm_rattle"] = Left(P(0, -.045, 0)), ["rs_brt_smoker"] = Each(P(0, .1, 0)), ["rs_bee_smoker"] = One(0, 0, -.04), ["rs_og_crank"] = One(-.03, .075, 0), ["rs_ork_stick"] = Each(P(0, 0, .01), P(0, 0, .01)),
            // baskets, buckets, bowls
            ["rs_shl_basket"] = One(0, .1, 0), ["rs_hrb_bkt"] = Each(P(0, .14, 0)), ["rs_by_basket"] = One(0, .12, 0), ["rs_app_basket"] = One(0, .08, 0), ["rs_vdr_bucket"] = Pair(.05, .12, 0), ["rs_ku_bowl"] = Pair(.055, .03, 0),
            ["rs_yk_yoke"] = Pair(.17, .3, -.01), ["rs_sv_basket"] = One(.05, .03, 0),
            // what is eaten, played, read, led, thrown
            ["rs_arb_slice"] = new Grip { How = Kind.Pair, R = P(0, -.02, -.035), L = P(0, -.02, .035) }, ["rs_dk_bread"] = Left(P(0, 0, 0)), ["rs_uha_fish"] = Left(P(0, 0, .03)), ["rs_crf_cray"] = Left(P(0, 0, 0)), ["rs_brt_comb"] = Left(P(0, 0, 0)),
            ["rs_bee_frame"] = Pair(.065, 0, 0), ["rs_kng_half"] = Each(P(.055, 0, 0), P(.055, 0, 0)), ["rs_vz_scarf"] = Pair(.038, 0, .005), ["rs_wr_ring"] = Pair(.062, 0, 0), ["own_suitcase"] = One(0, 0, 0), ["own_carpetbag"] = One(0, 0, 0), ["own_lantern"] = Pair(.094, .012, -.030), ["rs_shp_horn"] = Each(P(0, -.012, .04), P(0, -.015, .1)),
            ["rs_ork_trumpet"] = Each(P(0, -.012, .075), P(0, -.012, .1)), ["rs_ork_tuba"] = Pair(.045, 0, .01), ["rs_bln_line"] = Left(P(0, 0, 0)), ["rs_sbk_stick"] = One(0, 0, 0), ["rs_vnk_twig"] = Left(P(0, 0, 0)), ["rs_vnk_broom"] = Left(P(0, .02, 0)),
            ["rs_cs_rope"] = Left(P(0, 1, 0)), ["rs_kn_rope"] = Along(P(-.5, 0, 0), P(.5, 0, 0)), ["rs_osl_rope"] = Along(P(0, -.5, 0), P(0, .5, 0)), ["rs_snv_float"] = Each(P(0, .01, 0), P(0, .01, 0)),
            ["rs_mk_pail"] = new Grip { How = Kind.Each, R = P(-.02, .13, 0), L = P(.02, .13, 0), St = "milk", Or = One(0, .125, 0) },       // at the udder over the pail, then on its way home
            // what is pushed and ridden
            ["rs_pm_pram"] = Pair(.045, .222, -.148), ["rs_vl_frame"] = Pair(.0505, .166, .0795), ["rs_pg_plough"] = Pair(.02, .25, -.255),
        };

        // a scene's own arms: sticks from the shoulder to the hand; the figures' arms go where these do, and these are not drawn
        public static bool Sleeve(string mesh) => mesh == "rs_slc_arm" || mesh == "rs_jg_arm" || mesh == "rs_hf_arm";

        // where the hands of f are in scene q: right, left: from the feet, turned as f is; null: that hand is free
        public static void Find(ResidentScene q, Folk.Person f, out At? right, out At? left)
        {
            right = left = null; if (f.Swing && f.Rest) { right = P(-Herds.SWING_ROPE, .3100, .0060); left = P(Herds.SWING_ROPE, .3100, .0060); return; }      // step U1024: on the ropes
            double dr = REACH, dl = REACH; if (q == null || q.St == "off") return;
            Folk.Drawn(f, out double gx, out double gy, out double gz); var B = new Body { X = gx, Y = gy, Z = gz, Cr = Math.Cos(f.Rot), Sr = Math.Sin(f.Rot), Cx = Math.Cos(f.RotX), Sx = Math.Sin(f.RotX) };
            foreach (var p in q.Parts)
            {
                if (p.N == 0) continue;
                if (Sleeve(p.Mesh))
                {
                    for (int k = 0; k < p.N; k++)
                    {
                        var m = p.M[k]; At a = B.In(m[12], m[13], m[14]), b = B.In(m[12] + m[4], m[13] + m[5], m[14] + m[6]); if (Math.Abs(a.Y - .27) > .12 || Math.Abs(a.X) > .2 || Math.Abs(a.Z) > .2) continue;   // another's
                        if (a.X < 0) { dr = -1; right = Near(b, -ARM_X); } else { dl = -1; left = Near(b, ARM_X); }
                    }
                    continue;
                }
                if (p.Clear != null || !OF.TryGetValue(p.Mesh, out var g)) continue; while (g != null && g.St != null && g.St != q.St) g = g.Or; if (g == null) continue;
                for (int k = 0; k < p.N; k++)
                {
                    var m = p.M[k]; double w = m[12] - gx, v = m[14] - gz; if (g.How != Kind.Along && g.How != Kind.Ends && w * w + v * v > 1.2) continue;
                    At? a = null, b = null; if (g.R is At gr) a = B.Of(m, gr); if (g.L is At gl) b = B.Of(m, gl);
                    switch (g.How)
                    {
                        case Kind.Pair: if (a.Value.X > b.Value.X) (a, b) = (b, a); break;
                        case Kind.One: if (a.Value.X > 0) { b = a; a = null; } break;
                        case Kind.Ends: a = b = Off(a.Value, -ARM_X) + Off(a.Value, ARM_X) < Off(b.Value, -ARM_X) + Off(b.Value, ARM_X) ? a : b; break;
                        case Kind.Along: At c = a.Value, d = b.Value; a = On(c, d, -.05); b = On(c, d, .05); break;
                    }
                    if (a is At i && Off(i, -ARM_X) < dr) { dr = Off(i, -ARM_X); right = i; }
                    if (b is At j && Off(j, ARM_X) < dl) { dl = Off(j, ARM_X); left = j; }
                }
            }
        }

        static double Off(At p, double x) => Math.Sqrt((p.X - x) * (p.X - x) + (p.Y - ARM_Y) * (p.Y - ARM_Y) + p.Z * p.Z);
        // no farther than an arm of a scene's own goes
        static At Near(At p, double x) { double d = Off(p, x); if (d <= STRETCH) return p; double k = STRETCH / d; return P(x + (p.X - x) * k, ARM_Y + (p.Y - ARM_Y) * k, p.Z * k); }
        // the point of a line nearest to a hand held forward
        static At On(At a, At b, double x)
        {
            double ux = b.X - a.X, uy = b.Y - a.Y, uz = b.Z - a.Z, q = ux * ux + uy * uy + uz * uz, k = q < 1e-9 ? 0 : TerraMath.Clamp(((x - a.X) * ux + (.23 - a.Y) * uy + (.1 - a.Z) * uz) / q, 0, 1); return P(a.X + ux * k, a.Y + uy * k, a.Z + uz * k);
        }

        struct Body
        {
            public double X, Y, Z, Cr, Sr, Cx, Sx;
            public At In(double x, double y, double z) { x -= X; y -= Y; z -= Z; double u = x * Sr + z * Cr; return P(x * Cr - z * Sr, y * Cx + u * Sx, -y * Sx + u * Cx); }
            public At Of(double[] m, At p) => In(m[0] * p.X + m[4] * p.Y + m[8] * p.Z + m[12], m[1] * p.X + m[5] * p.Y + m[9] * p.Z + m[13], m[2] * p.X + m[6] * p.Y + m[10] * p.Z + m[14]);
        }
    }
}
