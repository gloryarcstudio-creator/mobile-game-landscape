// Step U690: how a resident or a child of the U455 island holds its arms and legs, and what it looks like. It is only a picture: what they do, where
// they stand and how they lean comes from Core/Folk, Core/Kids and the scenes as before. The legs keep time with the hop the page gives a walker.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Figure
    {
        public enum Stance { Stand, Sit, Ground, Ride, Lie, Swim }     // on a seat; on the ground; on the saddle of a bicycle
        public enum Hands { Down, Hold, Work, Up, Knees, Talk, Wave }   // Talk, Wave: step U693

        // radians forward from hanging straight down; Out: how far the arms stand off; Hip: how much higher the legs turn; Drop: how much lower the figure is; Swing: the waving arm to the side
        public double LegL, LegR, ArmL, ArmR, Out, Hip, Drop, Swing; public bool Shut;   // Shut: the eyes, for a blink or asleep (step U819)
        const double LOW = .1;                                     // step U1093: a saddle from which the feet come down to the pedals
        double talk, say, wave, leg, arm, going, work, px = double.NaN, pz; bool swam;

        // lift: how high it sits (Folk.Person.SitY); beat: the time of its steps, half a turn to each
        public void Update(double dt, double x, double z, double lift, double beat, Stance s, Hands h)
        {
            double v = double.IsNaN(px) || dt <= 0 ? 0 : TerraMath.JsHypot(x - px, z - pz) / dt, k = Math.Min(1, dt * 11), c = Math.Cos(beat); px = x; pz = z; double lid = (beat % 43 + 43) % 43; Shut = s == Stance.Lie || lid < 1.6 || lid > 3.4 && lid < 4.8 && Math.Floor(beat / 43) % 3 == 0;
            going += ((s != Stance.Stand && s != Stance.Ride || v > 6 ? 0 : Math.Min(1, v / .5)) - going) * k; work += ((h == Hands.Work ? 1 : 0) - work) * k;
            leg += ((s == Stance.Sit ? 1.32 : s == Stance.Ground ? 1.48 : s == Stance.Ride ? lift < LOW ? .15 : .8 : 0) - leg) * k;
            arm += ((s == Stance.Lie ? .25 : h == Hands.Hold ? 1 : h == Hands.Work ? .6 : h == Hands.Up ? 2.65 : h == Hands.Knees ? .62 : 0) - arm) * k;
            Out += ((h == Hands.Down ? .13 : h == Hands.Up ? .34 : h == Hands.Knees ? 0 : h == Hands.Talk ? .04 : h == Hands.Wave ? .13 : -.2) - Out) * k;
            Hip += ((s == Stance.Ground ? -lift - .05 : s == Stance.Sit ? -.02 : lift < 0 && s == Stance.Stand ? Math.Min(.1, -lift) : 0) - Hip) * k; Drop += ((s == Stance.Sit ? .03 : 0) - Drop) * k;
            double step = going * (s == Stance.Ride ? lift < LOW ? .30 : .45 : .62) * c, chop = work * 1.45 * Math.Abs(Math.Sin(beat)), hang = Math.Max(0, 1 - arm), idle = Math.Sin(beat * .13);
            LegL = leg + step; LegR = leg - step; ArmL = arm - step * hang * .9 + chop; ArmR = arm + step * hang * .9 + chop;
            if (h == Hands.Hold && s != Stance.Lie) { ArmL += .1 * Math.Sin(beat * .42) * arm; ArmR += .1 * Math.Sin(beat * .42 + 2.2) * arm; }
            else if (h == Hands.Up) { ArmL += .22 * c; ArmR -= .22 * c; }
            else { ArmL += .04 * idle * hang; ArmR -= .04 * idle * hang; }
            if (h == Hands.Talk) { double q = beat * .17; talk += (1 - talk) * k; say = q; } else talk -= talk * k;
            if (talk > .01) { ArmL += talk * (.75 + .45 * Math.Sin(say * 1.9)); ArmR += talk * (.55 + .5 * Math.Sin(say * 1.3 + 1.7)); }
            wave += ((h == Hands.Wave ? 1 : 0) - wave) * k; if (wave > .01) { ArmR += wave * (2.75 - ArmR); Swing = wave * (.3 + .38 * Math.Sin(beat * .9)); } else Swing = 0;
            if (s == Stance.Swim) { double a = beat * .45 % (2 * Math.PI); ArmL = a; ArmR = a + Math.PI; LegL = .3 * Math.Sin(beat * 1.4); LegR = -LegL; Out = .1; }
        }

        // step U1024: on the swing the legs go out on the way forward (1) and in on the way back (-1)
        public void Kick(double way) { LegL += .26 * way - .10; LegR += .26 * way - .10; }

        // step U1034: the legs go with the stilts they stand on
        public void Tread(double l, double r) { LegL = l; LegR = r; }

        // the scenes whose residents sit on something, and those that hold their arms up
        static readonly HashSet<string> SEATS = new HashSet<string> { "BenchTalk", "SpoonCarver", "Knitter", "FarmMilking" }, FLOOR = new HashSet<string> { "Picnic", "TreeReader", "FishSoup" }, ARMS_UP = new HashSet<string> { "MorningExercise", "KiteFest" };
        static readonly HashSet<string> BY_HAND = new HashSet<string> { "pick", "seek", "bake", "weave", "explore", "fish" };

        // what a resident does now: scene: the name of the scene that has it (null: none); fest, party: the festival and the housewarming go on
        public static void Of(Folk.Person f, string scene, bool fest, bool party, double t, out Stance s, out Hands h, out double beat)
        {
            s = Stance.Stand; h = Hands.Down; beat = t * (f.State == "work" ? 9 : 11) + f.Ph;
            if (Math.Abs(f.RotX) > 1.1 && !f.Swim) { s = Stance.Lie; return; }
            if (f.State == "work") { h = BY_HAND.Contains(f.JobKind ?? "") ? Hands.Hold : Hands.Work; return; }
            if (f.State == "walk") return;
            if (f.Cheer && fest || f.Hw && party || f.Wd || f.Dance && f.Rest) { h = Hands.Up; beat = t * (f.Dance ? 6 : 6.5) + f.Ph; return; }
            if (f.Swim && f.Rest) { if (f.SwP == 1) h = Hands.Up; else if (f.SwP == 2 || f.SwP == 3) { s = Stance.Swim; beat = t * 11 + f.Ph; } else if (f.SwP == 4) h = Hands.Hold; return; }
            if (f.Rest)
            {
                bool craft = f.Acc || f.Chk || f.Tea || f.Potter || f.Spin || f.Grind || f.Loom || f.Bask || f.Bal || f.Story;
                if (f.App || f.Fishing || f.Gh || f.Chop || f.Smith || f.Rack || f.Wb || f.Shd || f.Arch || f.Paint || f.Water || f.Gor || f.Pup == 1 || f.Oven || f.Jam || f.Cab || f.Ski != null || f.Icv > 0) { h = Hands.Hold; if (f.Edge) s = Stance.Sit; }
                else if (craft || f.SitY > .08 && f.SitY < .24 && !f.Ban && !f.Swim) { s = Stance.Sit; h = craft ? Hands.Hold : Hands.Knees; }
                return;
            }
            if (scene == null) { if (f.SitY < -.085) { s = Stance.Ground; h = Hands.Hold; } return; }   // at the cow, which is no scene of LandView's list
            h = ARMS_UP.Contains(scene) ? Hands.Up : Hands.Hold;
            if (scene == "BikeRide" && f.SitY > .05) s = Stance.Ride; else if (SEATS.Contains(scene) && f.SitY > .03) s = Stance.Sit; else if (FLOOR.Contains(scene) && f.SitY < -.05) s = Stance.Ground;
        }

        // step U854: the scenes that put a hat on whoever is in them
        public static readonly HashSet<string> HATS = new HashSet<string> { "HatChase", "HiveKeeper", "BeeSwarm", "ChimneySweep", "Photographer", "Conjurer", "Wedding", "NightWatch" };

        static readonly HashSet<int> KID_SEATS = new HashSet<int> { Kids.T_CAROUSEL, Kids.T_SEESAW, Rides.T_HORSE, Rides.T_SWINGBOAT, 33 };
        static readonly HashSet<int> KID_UP = new HashSet<int> { Kids.PK_LUZ, Kids.PK_PUDDLE, Kids.PK_BRZ, Kids.PK_KAR, Kids.PK_ORGAN, Kids.PK_RUC, Strides.T_GIANT, RopeSwings.T_SWING, 29 };
        static readonly HashSet<int> KID_HOLD = new HashSet<int> { 27, Kids.PK_POTATO, Kids.PK_BALLOON, Kids.PK_BUBBLE, Kids.PK_CREAM, Kids.PK_NET, Kids.PK_HOOP, Kids.PK_TOP, Kids.PK_PLANE, Kids.PK_KITE, Kids.PK_ROPE, Kids.PK_LSH, Kids.PK_TDP, Kids.PK_CASTLE,
            Kids.PK_SKIP, Kids.PK_MEL, Kids.PK_PAPER, Kids.PK_SACK, Kids.PK_ZAY, RingToss.T_RINGTOSS, Strides.T_STILTS, Pens.T_HUTCH, Pens.T_GOAT };
        public static void Of(Kids.Kid k, double t, out Stance s, out Hands h, out double beat)
        {
            s = Stance.Stand; h = Hands.Down; beat = t * 12 + k.Ph;
            if (k.St == "fest") { h = Hands.Up; beat = t * 6.5 + k.Ph; return; }
            if (k.St != "play") return;
            if (k.Pk == 28 && k.Slide > 0) { if (k.Slide > 1) s = Stance.Sit; h = k.Slide == 3 ? Hands.Up : Hands.Hold; return; }   // step U697
            if (KID_SEATS.Contains(k.Pk)) { s = Stance.Sit; h = Hands.Hold; } else if (KID_UP.Contains(k.Pk)) { h = Hands.Up; beat = t * 6 + k.Ph; } else if (KID_HOLD.Contains(k.Pk)) h = Hands.Hold;
        }

        // what the k-th resident or child looks like, always the same: the names go in turn (Мила, Тихон, Ива …), so does the look
        public struct Look { public bool Dress; public int Hair, HairCol, Skin, Legs, Garb; }
        static readonly int[] SKIN = { 0xf0c9a0, 0xf6d6b4, 0xe3b184, 0xf0c9a0, 0xc99467 }, LOCKS = { 0x4a2e1c, 0x8a5a2e, 0xd8ae5c, 0x2a1d16, 0xa8481f, 0x6b4a34, 0xc48a42 }, CLOTH = { 0x4fa58c, 0xc9483a, 0x3f7fb0, 0xe9b93f }, LEGS = { 0x46587a, 0x6d5a44, 0x4a5b3c, 0x5e4a68, 0x82705a }, SOCKS = { 0xf0e6d6, 0x8a5a4a, 0x5a6a8c };
        const int GREY = 0xc9c6c0;
        static readonly int[] HERS = { FigureShape.LONG, FigureShape.KERCHIEF, FigureShape.BUN, FigureShape.PLAITS, FigureShape.LONG, FigureShape.BUN, FigureShape.KERCHIEF }, HIS = { 0, FigureShape.BEARD, 0, FigureShape.BALD, 0, FigureShape.BEARD, 0 };
        public static Look Of(int k, bool child) => Wardrobe.Worn(k, child, Born(k, child));
        // what is given from the wardrobe (step U854); the socks and the trousers go with the clothes
        public static Look Dressed(int hair, int hairCol, int skin, int garb, int k) => new Look { Dress = garb >= FigureShape.DRESS, Hair = hair, HairCol = hairCol, Skin = skin, Garb = garb, Legs = garb >= FigureShape.DRESS ? SOCKS[k / 2 % SOCKS.Length] : LEGS[garb == FigureShape.BRACES ? 0 : k / 2 % LEGS.Length] };
        public static Look Born(int k, bool child)
        {
            bool her = k % 2 == (child ? 1 : 0) /* as the names go: Folk.Name, Doings.KID_NM */; int q = k / 2; var o = new Look { Dress = her, Skin = SKIN[(k * 3 + 1) % SKIN.Length] };
            o.Hair = child ? her ? q % 2 == 0 ? FigureShape.PLAITS : FigureShape.LONG : 0 : her ? HERS[q % HERS.Length] : HIS[q % HIS.Length];
            o.HairCol = o.Hair == FigureShape.KERCHIEF ? CLOTH[q % CLOTH.Length] : o.Hair == FigureShape.BALD || o.Hair == FigureShape.BUN && q % 5 == 2 ? GREY : LOCKS[(k * 5 + q) % LOCKS.Length];
            o.Garb = her ? FigureShape.DRESS + (child ? 2 + q % 2 : (q * 3 + q / 4) % 4) : child ? 2 + q % 2 : (q * 3 + q / 4) % 4; o.Legs = her ? SOCKS[q % SOCKS.Length] : LEGS[o.Garb == FigureShape.BRACES ? 0 : q % LEGS.Length]; return o;   // step U819: braces go with blue trousers
        }
    }
}
