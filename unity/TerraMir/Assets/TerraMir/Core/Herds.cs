// Step U801: the wild herds one sees most: horses, bison, moose. On the page each is a dozen boxes (a hump is a box on a box, a mane a black board). Here a body is one hide drawn over its back, belly and
// sides, the legs have knees, hocks and hooves, the head is a head with cheeks, nostrils, ears and eyes, and what is hair is hair: manes, tails, beards, the shaggy shoulders of a bison. As large as
// before and in the same places: the head turns about the same point, the legs stand where they stood (Core/Gait moves them), horns and antlers sit where they sat.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        static readonly Dictionary<string, Action<Sculpt>> MADE = new Dictionary<string, Action<Sculpt>>
        {
            ["rs_hrs_body"] = HorseBody, ["rs_hrs_head"] = HorseHead, ["rs_bis_body"] = BisonBody, ["rs_bis_head"] = BisonHead, ["rs_elk_body"] = MooseBody, ["rs_elk_head"] = MooseHead, ["swim_moose"] = MooseBody, ["swim_moose_head"] = MooseHead,
            ["cow"] = Cow, ["cow_tail"] = CowTail, ["sheep"] = Sheep, ["rs_sh_sheep"] = Shorn, ["deer"] = Deer, ["deer_antlers"] = DeerAntlers, ["bear"] = Bear, ["boar_sow"] = Boar, ["boar_pig"] = Piglet,
            ["clf_body"] = Calf, ["clf_tail"] = CalfTail, ["der_body"] = StagBody, ["der_head"] = StagHead,
            ["dog"] = Dog, ["dog_tail"] = DogTail, ["swim_dog"] = Hound, ["stick_dog"] = Hound, ["rs_sbk_dog"] = Hound, ["swim_dog_tail"] = HoundTail, ["stick_dog_tail"] = HoundTail, ["rs_sbk_tail"] = HoundTail, ["cat"] = Cat, ["cat_tail"] = CatTail, ["goatbody"] = Goat, ["goathead"] = GoatHead,
            ["hare"] = Hare, ["rabbit0"] = m => Rabbit(m, .90, .89, .84), ["rabbit1"] = m => Rabbit(m, .32, .30, .26), ["rabbit2"] = m => Rabbit(m, .25, .14, .07), ["rabbit3"] = m => Rabbit(m, .69, .58, .43), ["fox"] = Fox, ["lsy_vixen"] = Fox, ["lsy_cub"] = FoxCub,
            ["zbr_body"] = Turned(ZebraBody), ["zbr_head"] = Turned(ZebraHead), ["zbr_leg"] = Turned(ZebraLeg), ["zbr_tail"] = Turned(ZebraTail), ["imp_body"] = Turned(ImpalaBody), ["imp_neck"] = Turned(ImpalaNeck), ["imp_horns"] = Turned(ImpalaHorns), ["imp_leg"] = Turned(ImpalaLeg),
            ["gzl_body"] = Turned(GazelleBody), ["gzl_neck"] = Turned(GazelleNeck), ["gzl_horns"] = Turned(GazelleHorns), ["roe_doe"] = Roe, ["roe_fawn"] = Fawn, ["roe_neck"] = RoeNeck, ["roe_head"] = RoeHead, ["roe_leg"] = RoeLeg,
            // Core/Pasture (step U802): cow … boars, Core/Pets (step U803): dog … fox, Core/Savanna (step U804): zebra … roe, Core/Poultry (step U805): the birds of the farmyard
            ["hen"] = Hen, ["nh_hen"] = NestHen, ["rooster"] = m => Cock(m, RED_COCK), ["ptb_black"] = m => Cock(m, BLACK_COCK), ["rooster_wing"] = m => Hung(m, .065, .165, .082, RED_COCK.Wing, 71), ["ptb_wing"] = m => Hung(m, .065, .165, .082, BLACK_COCK.Wing, 72),
            ["turkey"] = Turkey, ["turkey_fan"] = TurkeyFan, ["turkey_wing"] = m => Hung(m, .078, .185, .096, TURKEYWING, 73), ["duck"] = PondDuck, ["rs_gs_goose"] = Goose,
            // Core/Longlegs (step U806)
            ["stork"] = Stork, ["heron"] = HeronBird, ["rs_crn_body"] = CraneBody, ["rs_crn_neck"] = CraneNeck, ["swan"] = SwanBird, ["peacock"] = PeacockBird, ["peacock_feather"] = PeacockFeather, ["peahen"] = Peahen, ["peahen_head"] = PeahenHead, ["pheasant"] = PheasantBird,
            ["ost_body_m"] = Turned(m => OstrichBody(m, JET, JETEDGE, WHITEPLUME, 171)), ["ost_body_f"] = Turned(m => OstrichBody(m, UMBER, UMBEREDGE, DUNPLUME, 181)), ["ost_neck_m"] = Turned(m => OstrichNeck(m, BLUSH, C(.30, .24, .21))), ["ost_neck_f"] = Turned(m => OstrichNeck(m, DUN, C(.26, .20, .14))),
            ["ost_leg_m"] = Turned(m => OstrichLeg(m, C(.66, .27, .22))), ["ost_leg_f"] = Turned(m => OstrichLeg(m, C(.44, .34, .24))), ["ost_wing_m"] = Turned(m => OstrichWing(m, JET, JETEDGE, WHITEPLUME, 172)), ["ost_wing_f"] = Turned(m => OstrichWing(m, UMBER, UMBEREDGE, DUNPLUME, 182)),
            // Core/Woodland (step U807)
            ["hedgehog"] = Hedgehog, ["squirrel"] = Squirrel, ["badger"] = Badger, ["raccoon"] = RaccoonBody, ["raccoon_head"] = RaccoonHead, ["raccoon_tail"] = RaccoonTail, ["raccoon_leg"] = m => Limb(m, .069, .0115, ASH, MASK, .35, C(.30, .27, .23)),
            ["lynx"] = LynxBody, ["lynx_leg"] = m => Limb(m, .078, .0118, SAND, SANDPALE, .72, null), ["otter"] = Otter, ["beaver"] = Beaver,
            // Core/Giants (step U808)
            ["grf_body"] = Turned(GiraffeBody), ["grf_neck"] = Turned(GiraffeNeck), ["grf_leg"] = Turned(GiraffeLeg), ["ele_body"] = Turned(ElephantBody), ["ele_ear"] = ElephantEar, ["ele_leg"] = Turned(ElephantLeg), ["ele_trunk"] = Turned(ElephantTrunk), ["ele_tusk"] = Turned(ElephantTusks),
            ["rhn_body"] = Turned(RhinoBody), ["rhn_head"] = Turned(RhinoHead), ["rhn_leg"] = Turned(RhinoLeg), ["wtg_body"] = Turned(WarthogBody), ["wtg_head"] = Turned(WarthogHead), ["wtg_leg"] = Turned(WarthogLeg), ["wtg_tail"] = Turned(WarthogTail),
            ["lns_body"] = Turned(LionessBody), ["lns_head"] = Turned(LionessHead), ["lns_jaw"] = Turned(LionessJaw), ["lns_tail"] = Turned(LionessTail), ["lnc_body"] = Turned(LionCub), ["lnc_leg"] = Turned(m => Limb(m, .208, .0320, LTAWN, LPALE, .60, null)),
            // Core/Bushland (step U809)
            ["kdu_body"] = Turned(KuduBody), ["kdu_head"] = Turned(KuduHead), ["kdu_horn"] = KuduHorns, ["kdu_tail"] = Turned(KuduTail), ["kdu_leg"] = Turned(Tall(.28, KuduLeg)),
            ["bgm_body"] = Turned(HippoBody), ["bgm_head"] = Turned(HippoHead), ["bgm_jaw"] = Turned(HippoJaw), ["okp_body"] = Turned(OkapiBody), ["okp_head"] = Turned(OkapiHead), ["okp_leg"] = Turned(OkapiLeg),
            ["okp_tongue"] = m => m.Stick(new[] { C(0, 0, 0), C(.004, .055, 0), C(.002, .105, 0), C(-.004, .138, 0) }, new[] { .0060, .0072, .0074, .0040 }, C(.050, .045, .105), t => 1, 7),
            ["jgr_body"] = JaguarBody, ["jgr_head"] = JaguarHead, ["jgr_tail"] = JaguarTail, ["jgr_leg"] = JaguarLeg, ["leo_body"] = Turned(LeopardBody), ["leo_leg"] = Turned(LeopardLeg), ["leo_tail"] = Turned(LeopardTail), ["leo_jaw"] = Turned(m => Placed(m, q => CatJaw(q, JPALE, true), .42, 0, 0, .0400)),
            ["hyn_body"] = Turned(HyenaBody), ["hyn_head"] = Turned(HyenaHead), ["hyn_leg"] = Turned(Tall(.33, m => { Limb(m, .326, .0215, HYHIDE, HYDARK, .86, null); for (int k = 0; k < 10; k++) { double a = k * 2.4, y = -.030 - .150 * k / 9, r = .0215 * (y > -.12 ? 1.14 : .84); var g = C(Math.Cos(a), 0, Math.Sin(a)); Spot(m, C(g[0] * r * .93, y, g[2] * r * 1.09), g, .0066, 1, HYDARK); } })),
            ["lcn_body"] = Turned(WildDogBody), ["lcn_head"] = Turned(WildDogHead), ["lcn_tail"] = Turned(WildDogTail), ["lcn_leg"] = Turned(Tall(.16, m => Limb(m, .158, .0098, DOGINK, DOGWHITE, .55, null, 0, .009))), ["srv_body"] = Turned(Serval),
            // Core/Wildfolk (step U810)
            ["bbn_body"] = Turned(BaboonBody), ["bbn_head"] = Turned(BaboonHead), ["bbn_tail"] = Turned(BaboonTail), ["bbn_squat"] = Turned(BaboonSquat), ["bbn_limb"] = Turned(m => Limb(m, .188, .0165, BBNFUR, BBNSKIN, .84, null)), ["kln_body"] = SeaOtter,
            ["otc_body"] = Turned(BatFoxBody), ["otc_head"] = Turned(BatFoxHead), ["otc_leg"] = Turned(m => Limb(m, .082, .0080, OTCFUR, OTCDARK, .20, null)), ["capybara"] = Capybara, ["capybara_head"] = CapybaraHead,
            ["tpr_mother"] = m => TapirOf(m, C(.090, .066, .050), C(.040, .030, .024), C(.40, .33, .27), false), ["tpr_calf"] = m => TapirOf(m, C(.200, .098, .045), C(.095, .046, .024), C(.85, .78, .63), true), ["tpr_leg"] = TapirLeg,
            ["atr_body"] = AnteaterBody, ["atr_leg_f"] = m => AnteaterLeg(m, true), ["atr_leg_h"] = m => AnteaterLeg(m, false), ["atr_tail"] = AnteaterTail, ["mfl_body"] = MouflonBody, ["mfl_head"] = MouflonHead, ["mfl_horn"] = MouflonHorns,
            ["dkd_body"] = Turned(DikDikBody), ["dkd_head"] = Turned(DikDikHead), ["dkd_horns"] = Turned(DikDikHorns), ["dkd_leg"] = Turned(Tall(.15, DikDikLeg)),
            ["rs_osl_body"] = DonkeyBody, ["rs_osl_head"] = DonkeyHead, ["rs_osl_leg"] = m => Stride(m, OSLLEG, y => Mix(Mix(OSLFUR, OSLPALE, .5), OSLFUR, Ease(-.14, -.09, y)), C(.030, .024, .022), false, .74), ["rs_osl_tail"] = DonkeyTail,
            ["mng_body"] = Turned(Mongoose), ["arm_body"] = Armadillo, ["arm_ball"] = ArmadilloBall,
            // Core/Treetops (step U811)
            ["kvl_tuft"] = FeatherTuft, ["ibs_body"] = m => IbisBody(m, false), ["ibs_fly"] = m => IbisBody(m, true), ["ibs_neck"] = IbisNeck, ["ibs_head"] = IbisHead, ["rhea"] = Rhea, ["rhea_leg"] = RheaLeg, ["rhea_chick"] = RheaChick,
            ["vrn_body"] = Turned(MonitorBody), ["vrn_head"] = Turned(MonitorHead), ["vrn_tail"] = Turned(MonitorTail), ["vrn_leg"] = Turned(MonitorLeg), ["kpc_body"] = CapuchinBody, ["kpc_head"] = CapuchinHead, ["kpc_arm"] = CapuchinArm,
            ["hwl_body"] = HowlerBody, ["hwl_head"] = HowlerHead, ["hwl_jaw"] = HowlerJaw, ["hwl_tail"] = HowlerTail, ["tcn_body"] = ToucanBody, ["tcn_head"] = ToucanHead, ["slv_body"] = SlothBody, ["slv_head"] = SlothHead,
            // Core/Songbirds (step U812)
            ["gull"] = Gull, ["cuckoo"] = Cuckoo, ["lark"] = Lark, ["kestrel"] = Kestrel, ["blackbird"] = Blackbird, ["oriole"] = Oriole, ["nightingale"] = Nightingale, ["magpie"] = Magpie, ["sparrow"] = Sparrow, ["hunt_sparrow"] = HuntSparrow,
            ["crow"] = m => Songbird(m, CrowOf(.060, .0305, .0275, .062, .095, .070, .0235, 0, C(.040, .038, .038))), ["rs_pg_rook"] = Rook, ["gr_body"] = Rook, ["mob_crow"] = m => Songbird(m, CrowOf(0, .0275, .0255, .060, .009, .060, .0220, double.NaN, C(.040, .038, .038))),
            ["kry_crow"] = m => Songbird(m, CrowOf(.045, .0275, .0255, .060, .057, .059, .0220, 0, C(.040, .038, .038))), ["hoopoe"] = Hoopoe, ["hoopoe_crest"] = HoopoeCrest, ["lapwing"] = Lapwing, ["goldfinch"] = Goldfinch, ["kingfisher"] = Kingfisher, ["wagtail"] = Wagtail, ["wagtail_tail"] = WagtailTail,
            ["jy_body"] = Jay, ["rs_fks_dove"] = WhiteDove, ["woodpecker"] = Woodpecker, ["owl"] = Owl, ["cygnet"] = Cygnet, ["duckling"] = Duckling,
            // step U813 (Core/Farbirds)
            ["ppz_body"] = Nuthatch, ["kz_body"] = NightjarBody, ["sdp_body"] = Sandpiper, ["bgv_body"] = Martin, ["ggl_body"] = GoldeneyeDuck, ["pfn_body"] = PuffinBody, ["sf_body"] = Swift, ["bittern_body"] = BitternBody, ["bittern_neck"] = BitternNeck,
            ["bittern_legs"] = BitternLegs, ["glh_body"] = CapercaillieBody, ["glh_head"] = CapercaillieHead, ["ff_body"] = Fieldfare, ["gal_body"] = Jackdaw, ["hmb_body"] = Hummingbird, ["mcw_body"] = MacawBody, ["mcw_fold"] = MacawFold, ["hpy_body"] = HarpyBody,
            ["hpy_head"] = HarpyHead, ["hpy_chick"] = HarpyChick, ["hpy_chick_head"] = HarpyChickHead, ["sku_body"] = SkuaBody, ["prg_body"] = PeregrineBody, ["woodcock"] = WoodcockBody, ["albatross"] = AlbatrossBody, ["bustard"] = BustardBird, ["capybara_bird"] = Kiskadee,
            ["grebe"] = GrebeBody, ["grebe_head"] = GrebeHead, ["loon"] = LoonBody, ["loon_head"] = LoonHead, ["sov_body"] = OwletBody, ["sov_head"] = OwletHead, ["syc_body"] = BurrowOwlBody, ["syc_head"] = BurrowOwlHead, ["fil_body"] = EagleOwlBody,
            ["fil_head"] = EagleOwlHead, ["jcn_leg"] = JacanaLeg, ["rfh_leg"] = ReefHeronLeg, ["jcn_body"] = Turned(JacanaBody), ["jcn_chick"] = Turned(JacanaChick), ["orl_body"] = Turned(EagleBody), ["orl_head"] = Turned(EagleHead), ["klo_body"] = Turned(HornbillBody), ["trk_body"] = Turned(Turaco),
            ["brv_body"] = Turned(Shearwater), ["lvb_body"] = Turned(Lovebird), ["egr_body"] = Turned(CattleEgret), ["drg_body"] = Turned(DrongoBird), ["oxp_body"] = Turned(Oxpecker), ["rfh_body"] = Turned(ReefHeronBody), ["rfh_neck"] = Turned(ReefHeronNeck), ["rfh_head"] = Turned(ReefHeronHead), ["nod_body"] = Turned(Noddy),
            ["pgz_body"] = Turned(PiedFisher), ["frb_body"] = Turned(Frigate), ["npg_body"] = Turned(NicobarBody), ["npg_head"] = Turned(NicobarHead), ["msb_body"] = Turned(MousebirdBody), ["rbk_body"] = Turned(SandgrouseBody), ["rbk_head"] = Turned(SandgrouseHead), ["hmk_body"] = Turned(HamerkopBody),
            // step U814 (Core/Critters)
            ["souslik"] = TheSouslik, ["brd_body"] = ChipmunkBody, ["brd_head"] = ChipmunkHead, ["brd_tail"] = ChipmunkTail, ["ltg_body"] = FlyingSquirrel, ["pka_body"] = PikaBody, ["gsl_seal"] = GreySeal, ["mns_fin"] = MonkSealFin, ["cht_body"] = Turned(TheCheetah),
            ["cht_mantle"] = Turned(CubMantle), ["krk_body"] = Turned(TheCaracal), ["klp_body"] = Turned(TheKlipspringer), ["klp_horns"] = Turned(KlipspringerHorns), ["cmp_body"] = Turned(TheChimpanzee), ["klb_body"] = Turned(ColobusBody), ["klb_tail"] = Turned(ColobusTail), ["pgl_body"] = Turned(PangolinBody), ["pgl_ball"] = Turned(PangolinBall),
            ["pgl_badger"] = Turned(HoneyBadger), ["ory_body"] = Turned(TheAardvark), ["dkb_body"] = Turned(PorcupineBody), ["dkb_quills"] = Turned(PorcupineQuills), ["dkb_jackal"] = Turned(PorcupineJackal), ["dmn_body"] = Turned(HyraxBody), ["srk_body"] = Turned(TheMeerkat), ["xrs_body"] = Turned(GroundSquirrel), ["xrs_tail"] = Turned(GroundSquirrelTail),
            ["xrs_tail2"] = Turned(GroundSquirrelParasol), ["sng_body"] = Turned(SengiBody), ["mns_body"] = Turned(MonkSeal), ["dkb_leg"] = Turned(PorcupineLeg), ["pgl_leg"] = Turned(HoneyBadgerLeg),
            // step U815 (Core/Seafowl)
            ["hk_body"] = HawkBody, ["tt_male"] = Blackcock, ["tt_hen"] = Greyhen, ["kkn_chick"] = YoungCuckoo, ["rs_og_parrot"] = GrindersParrot, ["gnt_body"] = GannetBody, ["olp_body"] = Dipper, ["krn_father"] = MurreFather,
            ["krn_chick"] = MurreChick, ["coot"] = CootBird, ["cormorant"] = CormorantBird, ["tern"] = TernBird, ["osprey"] = OspreyBody, ["bcl_body"] = SkimGull, ["eid_drake"] = m => Eider(m, true), ["eid_duck"] = m => Eider(m, false),
            ["eid_duckling"] = EiderDuckling, ["ggl_duckling"] = GoldeneyeDuckling, ["nh_chick"] = YellowChick, ["png_body"] = GalapagosPenguin, ["frg_male"] = m => FrigateSits(m, true), ["frg_female"] = m => FrigateSits(m, false), ["lgk_duck"] = MallardFlies, ["stork_flying"] = StorkFlies,
            ["bustard_puff"] = BustardCloud, ["csr_body"] = Turned(GuineafowlBody), ["drm_body"] = Turned(CrabPlover), ["gyp_body"] = Turned(GriffonBody), ["rks_body"] = Turned(Roller), ["lrk_body"] = Turned(Lorikeet), ["srp_body"] = Turned(ShrikeBody), ["wvr_bird"] = Turned(WeaverBird),
            ["shk_bird"] = Turned(BeeEater), ["qla_body"] = Turned(Quelea), ["rhn_bird"] = Turned(RhinoBird), ["psk_bird"] = Turned(Sanderling), ["wtn_body"] = Turned(WhiteTern), ["ftn_body"] = Turned(Tropicbird), ["ftn_chick"] = Turned(TropicChick), ["kms_body"] = Turned(Turnstone),
            ["mol_gull"] = Turned(ShoreGull), ["dmn_eagle"] = Turned(BlackEagle),
            // step U816 (Core/Fishes)
            ["dolphin"] = BottlenoseDolphin, ["kas_body"] = OrcaBody, ["kas_fin"] = OrcaFin, ["kt_body"] = GreatWhale, ["flying_fish"] = FlyingFishBody, ["flying_fish_fin"] = FlyingFishWing, ["hvk_cover"] = SeaSand, ["manta"] = MantaBody,
            ["manta_fin"] = MantaWing, ["frt_fish"] = TroutBody, ["cormorant_fish"] = m => Fry(m, .032, .008, .013, C(.20, .27, .33), C(.52, .60, .66), C(.84, .87, .88), C(.36, .44, .50), .018), ["osprey_fish"] = m => Fry(m, .069, .0165, .021, C(.17, .22, .19), C(.50, .56, .53), C(.84, .85, .80), C(.30, .36, .34), .022), ["vrt_body"] = Turned(SpinnerDolphin), ["grn_body"] = Turned(PilotWhaleBody), ["grn_tail"] = Turned(PilotWhaleTail),
            ["grn_fin"] = Turned(PilotWhaleFin), ["dgn_body"] = Turned(DugongBody), ["dgn_tail"] = Turned(DugongTail), ["mol_body"] = Turned(Mola), ["hmr_body"] = Turned(HammerheadBody), ["hmr_tail"] = Turned(HammerheadTail), ["tun_body"] = Turned(TunaBody),
            ["slf_body"] = Turned(SailfishBody), ["slf_sail"] = Turned(SailfishSail), ["brc_fish"] = Turned(BarracudaBody), ["npl_body"] = Turned(NapoleonBody), ["npl_tail"] = Turned(NapoleonTail), ["prf_body"] = Turned(ParrotfishBody), ["prf_fin"] = Turned(ParrotfishTail),
            ["chs_grouper"] = Turned(GrouperBody), ["chs_jaw"] = Turned(GrouperJaw), ["chs_wrasse"] = Turned(CleanerWrasse), ["amf_fish"] = Turned(Clownfish), ["kzv_body"] = Turned(BoxfishBody), ["kzv_tail"] = Turned(BoxfishTail), ["fgu_body"] = Turned(PufferBody),
            ["lnf_body"] = Turned(LionfishBody), ["lnf_spines"] = Turned(LionfishSpines), ["lnf_fan"] = Turned(LionfishFan), ["lnf_tail"] = Turned(LionfishTail), ["gby_goby"] = Turned(GobyBody), ["mdk_body"] = Turned(MudskipperBody), ["mdk_fin"] = Turned(MudskipperFin),
            ["rmr_body"] = Turned(Remora), ["srg_body"] = Turned(NeedlefishBody), ["kon_body"] = Turned(SeahorseBody), ["aet_body"] = Turned(EagleRayBody), ["aet_wing"] = Turned(EagleRayWing), ["hvk_body"] = Turned(BluespotBody), ["hvk_fin"] = Turned(BluespotFin),
            ["sqd_jack"] = Turned(Jack), ["tng_fish"] = Turned(Tang), ["trd_fish"] = Turned(Butterflyfish), ["apl_fish"] = Turned(AngelfishDwarf), ["brc_sardine"] = Turned(m => Fry(m, .0325, .0065, .009, C(.16, .30, .42), C(.80, .86, .90), C(.92, .94, .94), C(.50, .60, .68), .014)), ["tun_bait"] = Turned(m => Fry(m, .025, .005, .007, C(.20, .34, .44), C(.80, .86, .90), C(.92, .94, .94), C(.56, .66, .72), .012)), ["cpl_fish"] = Turned(m => Fry(m, .025, .006, .007, C(.22, .29, .33), C(.66, .72, .77), C(.88, .90, .90), C(.40, .47, .52), .012)),
            ["ftn_fish"] = Turned(m => Fry(m, .025, .006, .008, C(.10, .22, .38), C(.55, .66, .78), C(.88, .90, .92), C(.30, .42, .56), .013)), ["frb_fish"] = Turned(m => Fry(m, .025, .006, .008, C(.10, .22, .38), C(.55, .66, .78), C(.88, .90, .92), C(.30, .42, .56), .013)), ["lnf_prey"] = Turned(m => Fry(m, .025, .005, .009, C(.32, .42, .50), C(.70, .79, .85), C(.90, .93, .94), C(.46, .56, .64), .013)), ["npl_follower"] = Turned(m => Fry(m, .030, .008, .014, C(.90, .48, .02), C(.96, .66, .05), C(.96, .82, .30), C(.92, .46, .01), .020, C(.030, .10, .42))),
            // step U817 (Core/Crawlers)
            ["turtle"] = PondTurtle, ["turtle_head"] = PondTurtleHead, ["turtle_leg"] = PondTurtleLeg, ["tts_shell"] = TortoiseShell, ["tts_head"] = TortoiseFace, ["tts_leg"] = TortoiseLeg, ["igu_body"] = MarineIguana,
            ["frog"] = LakeFrog, ["lgk_frog"] = HeldFrog, ["snake_bead"] = SnakeLink, ["snake_head"] = GrassSnakeHead, ["bat"] = VillageBat, ["crab"] = ShoreCrab, ["crab_claw"] = ShoreCrabClaw,
            ["pgf_body"] = Sow, ["nsh_body"] = CoatiTrunk, ["nsh_head"] = CoatiHead, ["nsh_tail"] = CoatiTail, ["nsh_leg"] = CoatiLeg, ["yg_body"] = CurlyLamb, ["yg_tail"] = CurlyLambTail,
            ["ltr_body"] = Turned(LeopardTortoise), ["ltr_head"] = Turned(LeopardTortoiseHead), ["ltr_legs"] = Turned(LeopardTortoiseLegs), ["trt_body"] = Turned(SeaTurtle), ["trt_front"] = Turned(SeaTurtleFront), ["trt_rear"] = Turned(SeaTurtleRear), ["htc_body"] = Turned(SeaTurtleHatchling),
            ["agm_body"] = Turned(AgamaBody), ["agm_head"] = Turned(AgamaHead), ["gko_body"] = Turned(DayGecko), ["chm_body"] = Turned(ChameleonBody), ["chm_eye"] = Turned(ChameleonEye), ["glg_body"] = Turned(Galago), ["fbt_body"] = Turned(FlyingFoxBody),
            ["fbt_cloak"] = Turned(FlyingFoxCloak), ["fbt_wing_l"] = Turned(m => FlyingFoxWing(m, 1)), ["fbt_wing_r"] = Turned(m => FlyingFoxWing(m, -1)), ["bao_bat"] = Turned(BaobabBat), ["bao_wing"] = Turned(m => BatWing(m, -1, .004, 0, .0340, -.0440, .1790, .0026, C(.050, .028, .018), C(.095, .055, .035), .02)), ["kkr_body"] = Turned(CoconutCrab), ["kkr_claw"] = Turned(CoconutCrabClaw),
            ["ghc_body"] = Turned(GhostCrab), ["skr_body_m"] = Turned(m => FiddlerBody(m, C(.045, .22, .46), C(.16, .48, .70))), ["skr_body_f"] = Turned(m => FiddlerBody(m, C(.27, .160, .085), C(.44, .29, .160))), ["skr_legs"] = Turned(FiddlerLegs), ["skr_claw"] = Turned(FiddlerClaw), ["skr_pincer"] = Turned(FiddlerPincer), ["skt_body"] = Turned(SecretaryBody),
            ["skt_head"] = Turned(SecretaryHead), ["skt_leg"] = Turned(SecretaryLeg),
            // step U818 (Core/Reeflife)
            ["octopus"] = OctopusBody, ["octopus_arm"] = OctopusArm, ["wsh_front"] = WhaleSharkFront, ["wsh_jaw"] = WhaleSharkJaw, ["wsh_rear"] = WhaleSharkRear, ["wsh_tail"] = WhaleSharkTail, ["wsh_pilot"] = PilotFish,
            ["ots_shell"] = HermitShell, ["ots_body"] = HermitCrab, ["ots_tail"] = HermitTail, ["snail"] = GardenSnail, ["bee"] = HoneyBee, ["starfish"] = Seastar, ["mdz_bell"] = MoonJelly,
            ["mdz_arm"] = MoonJellyArms, ["csp_bell"] = UpsideJelly, ["amf_column"] = AnemoneColumn, ["amf_tentacle"] = AnemoneTentacle, ["trd_valve"] = ClamValve, ["chafer"] = MayBeetle, ["dragonfly"] = DragonflyBody,
            ["dragonfly_wings"] = DragonflyWings, ["ccd_adult"] = m => Cicada(m, C(1, 1, 1), C(.62, .62, .62), C(.40, .030, .016), false), ["ccd_skin"] = m => Cicada(m, C(.40, .190, .062), C(.22, .100, .034), C(.46, .26, .10), true), ["spn_urchin"] = BlackUrchin, ["cpl_canopy"] = BlackHeronShade, ["scb_ball"] = DungBall, ["akl_body"] = Turned(ReefShark),
            ["akl_tail"] = Turned(ReefSharkTail), ["mrn_head"] = Turned(MorayHead), ["mrn_jaw"] = Turned(MorayJaw), ["mrn_neck"] = Turned(MorayNeck), ["krt_head"] = Turned(CuttlefishHead), ["krt_body"] = Turned(CuttlefishBody), ["krt_tentacle"] = Turned(CuttlefishTentacle),
            ["krt_fin"] = Turned(CuttlefishFin), ["sqd_body"] = Turned(SquidBody), ["lng_body"] = Turned(SpinyLobster), ["apl_body"] = Turned(SeaHare), ["apl_wing"] = Turned(SeaHareWing), ["gby_shrimp"] = Turned(PistolShrimp), ["rkb_body"] = Turned(MantisShrimp),
            ["rkb_eye"] = Turned(MantisEye), ["rkb_club"] = Turned(MantisClub), ["spn_body"] = Turned(PicassoFish), ["spn_tail"] = Turned(PicassoTail), ["spn_fin"] = Turned(PicassoFin), ["nkt_male"] = Turned(SunbirdMale), ["nkt_female"] = Turned(SunbirdFemale),
            ["cpl_body"] = Turned(BlackHeron), ["cpl_head"] = Turned(BlackHeronHead), ["trb_body"] = Turned(TrumpetFish), ["trb_tail"] = Turned(TrumpetFishTail), ["grasshopper"] = Turned(MeadowHopper), ["scb_body"] = Turned(Scarab), ["trd_mantle"] = Turned(ClamMantle),
            // step U819 (Core/Townsfolk)
            ["swallow"] = VillageSwallow,
            // step U1095 (Core/Upturned, Core/Oddments): the boat on its trestles, and the last flat things of the scenes
            ["umb0"] = m => Brolly(m, 0), ["umb1"] = m => Brolly(m, 1), ["umb2"] = m => Brolly(m, 2), ["umb3"] = m => Brolly(m, 3), ["umb4"] = m => Brolly(m, 4), ["umb5"] = m => Brolly(m, 5), ["umb6"] = m => Brolly(m, 6), ["hl_stone"] = Hailstone,      // step U1134
            // step U1202 (Core/Ferryboat)
            ["own_ferry_hull"] = Skiffs.Ferryhull, ["own_ferry_sail"] = Skiffs.Ferrysail, ["own_ferry_man"] = Skiffs.Ferryman, ["own_suitcase"] = Suitcase, ["own_carpetbag"] = Carpetbag,
            ["own_smb_hull0"] = m => Skiffs.Hullpart(m, 0), ["own_smb_hull1"] = m => Skiffs.Hullpart(m, 1), ["own_smb_hull2"] = m => Skiffs.Hullpart(m, 2), ["own_smb_hull3"] = m => Skiffs.Hullpart(m, 3), ["own_smb_hull4"] = m => Skiffs.Hullpart(m, 4), ["own_smb_rim"] = Skiffs.Hullrim,
            ["rs_pl_horse"] = Sawhorse, ["rs_thr_canvas"] = Threshcloth, ["rs_thr_grain"] = Grainheap, ["rs_brt_hole"] = Beehole, ["rs_brt_honey"] = Honeytop, ["rs_kra_cloth"] = Dyedcloth, ["rs_kra_hump"] = Dunked, ["rs_kra_dye"] = Dyebath, ["rs_wn_rag"] = Washrag, ["rs_kn_rope"] = Tugrope,
            ["rs_kn_ribbon"] = Tugribbon, ["rs_kn_line"] = Chalkline, ["rs_fks_scarf"] = Silkscarf, ["rs_hrb_fl"] = Floret, ["rs_hrb_line"] = Herbline, ["rs_jg_ball"] = Juggleball, ["rs_sbk_stick"] = Fetchstick, ["rs_lm_pole"] = Lampman, ["rs_pn_roll"] = Rolledrug, ["rs_snv_rope"] = Netrope,
            // step U820 (Core/Belongings): what the residents hold and use
            ["rs_app_basket"] = AppleBasket, ["rs_by_basket"] = BerryBasket, ["rs_kp_basket"] = PotatoBasket, ["rs_hrb_bkt"] = HerbBasket, ["rs_fkl_basket"] = FishBasket, ["rs_sv_basket"] = SowerBasket, ["rs_pn_basket"] = PicnicBasket, ["rs_ws_basket"] = m => LinenBasket(m, true),
            ["rs_ld_line"] = Washline, ["own_ld_sheet"] = HungSheet, ["own_ld_shirt"] = HungShirt, ["own_ld_trousers"] = HungTrousers, ["own_ld_dress"] = HungDress, ["own_ld_towel"] = HungTowel, ["rs_ld_basket"] = m => LinenBasket(m, false), ["rs_nts_basket"] = TwineBasket, ["rs_shl_basket"] = ShellBasket, ["rs_crf_bucket"] = CrayfishPail, ["rs_mk_pail"] = MilkPail, ["rs_vdr_bucket"] = WaterPail, ["rs_lw_bucket"] = LimePail, ["rs_wn_bkt"] = SoapBucket, ["rs_yk_yoke"] = Yoke,
            ["rs_brt_tub"] = HoneyTub, ["rs_vdr_barrel"] = RainBarrel, ["rs_pht_churn"] = Churn, ["rs_pht_lid"] = ChurnLid, ["rs_pht_dash"] = ChurnDash, ["rs_pht_stump"] = ButterStump, ["rs_bnd_lid"] = BarrelLid, ["rs_bnd_stave"] = Stave, ["rs_bnd_hoop"] = LooseHoop, ["rs_mk_stool"] = MilkStool,
            ["rs_rzb_stool"] = m => PlankStool(m, false), ["rs_vz_stool"] = m => PlankStool(m, true), ["rs_psd_bench"] = ParkBench, ["rs_kd_block"] = ChoppingBlock, ["rs_uha_seat"] = SeatLog, ["rs_kd_log"] = FireLog, ["rs_kd_half"] = SplitLog, ["rs_pl_log"] = SawLog, ["rs_pl_chock"] = SawnBlock,
            ["rs_uha_logs"] = SoupLogs, ["rs_hv_bundle"] = Faggot, ["rs_kd_axe"] = SplittingAxe, ["rs_bnd_mallet"] = m => Mallet(m, C(.155, .082, .036), WROUGHT), ["rs_wt_mallet"] = m => Mallet(m, C(.26, .135, .056), C(.40, .28, .13)), ["rs_nb_ham"] = Hammer, ["rs_lw_brush"] = LimeBrush,
            ["rs_smb_brush"] = TarBrush, ["rs_ws_paddle"] = WashPaddle, ["rs_vk_spade"] = Spade, ["rs_kp_fork"] = DiggingFork, ["rs_pl_saw"] = LongSaw, ["rs_rzb_knife"] = CarvingKnife, ["rs_arb_knife"] = MelonKnife, ["rs_rzb_spoon"] = CarvedSpoon, ["rs_rzb_block"] = SpoonBlank,
            ["rs_jam_spoon"] = JamSpoon, ["rs_uha_ladle"] = Ladle, ["rs_scy"] = Scythe, ["rs_hay_scythe"] = HayScythe, ["rs_scy_stone"] = Whetstone, ["rs_sh_shears"] = SheepShears, ["rs_thr_handle"] = FlailHandle, ["rs_thr_beater"] = FlailBeater, ["rs_cs_brush"] = SweepBrush,
            ["rs_wt_stake"] = Stake, ["rs_uha_pot"] = Cauldron, ["rs_uha_stones"] = SoupStones, ["rs_uha_tripod"] = SoupTripod, ["rs_smb_fire"] = TarFire, ["rs_smb_trestle"] = Trestles, ["rs_dec_fire"] = CampFire, ["rs_vz_ball"] = YarnBall, ["rs_vz_knit"] = Needles, ["rs_vz_scarf"] = KnittedScarf,
            ["rs_vnk_broom"] = BirchWhisk, ["rs_vnk_twig"] = BirchTwig, ["rs_nb_box"] = NestingBox, ["rs_app_ladder"] = OrchardLadder, ["rs_cs_ladder"] = RoofLadder,
            // step U821 (Core/Provisions): food, instruments, hats
            ["rs_app_apples"] = PickedApples, ["rs_app_fruit_a"] = m => TreeApples(m, 0, false), ["rs_app_fruit_b"] = m => TreeApples(m, 1, false), ["rs_by_berry"] = OneBerry, ["rs_by_fill"] = BerryHeap, ["rs_jam_jar"] = JamJar, ["rs_jam_lid"] = JamCap, ["rs_dk_bread"] = DuckBread, ["rs_pn_bread"] = PicnicBread, ["rs_pn_cheese"] = PicnicCheese, ["rs_pn_jug"] = MilkJug, ["rs_pn_plate"] = ApplePlate,
            ["tkl_pool"] = Hotspring, ["rs_pn_blanket"] = PicnicCloth, ["rs_arb_slice"] = MelonSlice, ["rs_pht_butter"] = ButterPat, ["rs_kp_fill"] = PotatoHeap, ["rs_kp_tuber"] = OnePotato, ["rs_kp_top"] = PotatoPlant, ["rs_osl_carrot"] = HeldCarrot, ["rs_hrb_bun"] = HerbBundle, ["rs_hrb_tuft"] = HerbTuft,
            ["rs_hrb_fill"] = HerbHeap, ["rs_thr_sheaf"] = WheatSheaf, ["rs_rp_sheaf"] = WheatSheaf, ["rs_rp_stook"] = Stook, ["rs_rp_straw"] = CutStraw, ["rs_mlk_saucer"] = MilkSaucer, ["rs_ku_bowl"] = GrainBowl, ["rs_brt_comb"] = WildComb, ["rs_brt_board"] = HiveLid, ["rs_bee_frame"] = HiveFrame, ["rs_fkl_fish"] = SpearedFish, ["rs_uha_fish"] = SoupFish,
            ["rs_snv_fish"] = NettedFish, ["rs_crf_cray"] = Crayfish, ["rs_ork_drum"] = SideDrum, ["rs_ork_stick"] = DrumStick, ["rs_ork_trumpet"] = Trumpet, ["rs_ork_tuba"] = Tuba, ["rs_shp_horn"] = ShepherdPipe, ["rs_og_box"] = StreetOrgan, ["rs_og_crank"] = OrganCrank, ["rs_ht_hat"] = StrawHat,
            ["rs_roj_hat"] = BeeHat, ["rs_cs_hat"] = SweepHat, ["rs_fg_hat"] = ArtistHat, ["rs_fks_hat"] = MagicHat, ["rs_wd_hat"] = GroomHat, ["rs_wm_hat"] = WatchHat, ["rs_wd_veil"] = BrideVeil,
            // step U822 (Core/Household)
            ["rs_fks_table"] = ConjurorTable, ["rs_fks_wand"] = MagicWand, ["rs_fg_tripod"] = OldCamera, ["rs_pm_pram"] = Pram, ["rs_vl_frame"] = Bicycle, ["rs_vl_wheel"] = BicycleWheel, ["own_vl_crank"] = BicycleCrank, ["own_vl_pedal"] = BicyclePedal, ["rs_wm_lamp"] = HandLantern, ["rs_wm_rattle"] = WatchRattle,
            ["rs_pol_beater"] = RugBeater, ["rs_pol_rack"] = RugRack, ["rs_pol_rug"] = PatternedRug, ["rs_kra_frame"] = DyeRack, ["rs_kra_stack"] = LinenPile, ["rs_mail_bag"] = PostBag, ["rs_mail_flag"] = PostFlag, ["rs_kup_wreath"] = FloatingWreath,
            ["rs_ls_nest"] = SwallowsNest, ["rs_vk_soil"] = DugSoil, ["rs_vk_clod"] = SpadeClod, ["rs_vk_sprout"] = BedSprout, ["rs_kp_soil"] = PotatoSoil, ["rs_sv_shoot"] = YoungGrain, ["rs_wr_bloom"] = LooseBloom, ["rs_wr_stem"] = CutStem,
            ["rs_wr_ring"] = HeadWreath, ["rs_ws_cloth"] = WashedCloth, ["rs_ws_stone"] = WashingStone, ["rs_wd_arch"] = WeddingArch, ["rs_lan_paper"] = SkyLantern, ["rs_lan_rim"] = LanternRim, ["own_lantern"] = PaperLantern, ["rs_bm_rack"] = Racket, ["rs_bm_shut"] = Shuttlecock,
            ["rs_bln_ball"] = PaperBalloon, ["rs_slc_bar"] = BarBell, ["rs_slc_bell"] = KettleBell, ["rs_snv_heap"] = NetHeap, ["rs_snv_float"] = CorkFloat, ["rs_roj_box"] = SwarmBasket, ["rs_roj_cluster"] = BeeSwarm, ["rs_shl_scallop"] = Scallop,
            ["rs_shl_spiral"] = Whelk, ["rs_shl_cowrie"] = Cowrie, ["rs_pg_plough"] = HorsePlough, ["rs_nts_rack"] = NetRack, ["rs_vnk_rack"] = BroomRack, ["rs_hv_stick"] = Deadwood, ["rs_ml_hill"] = MoleHill, ["rs_fkl_spear"] = FishSpear,
            ["rs_fkl_torch"] = FishingTorch, ["rs_sh_pile"] = WoolPile, ["rs_sh_tuft"] = WoolTuft, ["rs_rsw_bar"] = SwingSeat,
            // step U823 (Core/Wayfarers)
            ["bk_fig"] = BeekeeperFigure, ["bk_arm"] = WhiteSleeve, ["bk_glove"] = Glove, ["bk_smoker"] = Smoker, ["bk_frame"] = HoneyFrame, ["bk_roof"] = HiveRoof, ["or_fig"] = WatcherFigure, ["or_arm"] = OliveSleeve, ["or_hand"] = BareHand, ["or_tel"] = SpottingScope,
            ["plt_man"] = RaftsMan, ["plt_pole"] = RaftPole, ["plt_raft"] = LogRaftBody, ["rgt_rower"] = RowerFigure, ["rs_ri_rider"] = TheRider, ["rs_bh_horse"] = BathingHorse, ["rs_pg_horse"] = PloughHorse, ["rs_bh_leg"] = MountLeg, ["bzr_pies"] = PieStall,
            ["bzr_toys"] = ToyStall, ["bzr_honey"] = HoneyStall, ["bl_balloon"] = HotAirBalloon, ["lv_can"] = WateringCan, ["grb_stump"] = MushroomStump, ["grb_rack"] = DryingRack, ["grb_mush"] = DriedMushroom, ["rs_kup_head"] = WreathOnHead, ["gmk_cloth"] = HammockCloth,
            // step U824 (Core/Haunts)
            ["lily"] = WaterLily, ["jcn_pad"] = JacanaPad, ["jcn_flower"] = JacanaFlower, ["lotus_pad"] = LotusPad, ["lotus_cup"] = LotusBowl, ["lotus_petal"] = LotusPetal, ["lotus_pod"] = LotusPod, ["reed"] = ReedClump, ["thistle"] = ThistlePlant, ["thistle_head"] = ThistleHead, ["thistle_seed"] = ThistleTuft,
            ["kingfisher_twig"] = FisherTwig, ["lgk_twig"] = DucksTwig, ["sov_branch"] = OwlBough, ["slv_branch"] = SlothBough, ["beaver_branch"] = BeaverBranch, ["turtle_log"] = TurtleLog, ["brd_stump"] = FeedingStump, ["hpy_nest"] = EagleNest, ["gr_nest"] = RookNest,
            ["ftn_nest"] = RayNest, ["cmp_nest"] = LeafNest, ["hmk_nest"] = DomeNest, ["lct_nest"] = AntCity, ["wvr_nest"] = WeaverNest, ["beaver_lodge"] = BeaverLodge, ["gey_rim"] = GeyserBasin, ["rs_thr_straw"] = StrawHeap, ["krl_branch"] = StagCoral,
            // step U986 (Core/Perches)
            ["chm_branch"] = ChameleonTree, ["leo_tree"] = LeopardTree, ["nkt_shrub"] = LionsTail, ["srv_grass"] = ServalGrass, ["drg_stick"] = DrongoTwig, ["pgz_stick"] = KingfisherReed,
            ["shk_tree"] = DeadThorn, ["bao_tree"] = BottleTree, ["bao_flower"] = BaobabFlower, ["hedgehog_apple"] = SnackApple, ["kpc_anvil"] = NutAnvil,
            // step U910 (Core/Larder)
            ["own_rdr_body"] = ReindeerBody, ["own_rdr_bull"] = ReindeerBull, ["own_rdr_cow"] = ReindeerCow, ["own_rdr_calf"] = ReindeerCalf, ["own_rdr_fore"] = ReindeerFore, ["own_rdr_hind"] = ReindeerHind,
            ["own_owl_fly"] = OwlFlying, ["own_owl_wing"] = OwlWing, ["own_pta_bird"] = PtarmiganBird, ["own_pta_fly"] = PtarmiganFly, ["own_pta_wing"] = PtarmiganWing,      // step U942 (Core/Reindeer, Core/Ptarmigans)
            ["own_dsg_grey"] = HuskyGrey, ["own_dsg_red"] = HuskyRed, ["own_dsg_tail"] = HuskyTail, ["own_dsg_redtail"] = HuskyRedTail, ["own_snow_puff"] = SnowPuff, ["own_dsg_fore"] = HuskyFore, ["own_dsg_hind"] = HuskyHind, ["own_dsg_sled"] = DogSled, ["own_dsg_man"] = Musher, ["own_dsg_line"] = TugLine,      // step U943 (Core/DogTeam)
            ["own_cml_body"] = CamelBody, ["own_cml_calf"] = CamelCalf, ["own_cml_head"] = CamelHead, ["own_cml_calfhead"] = CamelCalfHead, ["own_cml_upfore"] = CamelForearm, ["own_cml_lowfore"] = CamelCannon, ["own_cml_uphind"] = CamelHam, ["own_cml_lowhind"] = CamelHock, ["own_cml_rug"] = CamelRug, ["own_cml_packs"] = CamelPacks, ["own_cml_jars"] = CamelJars, ["own_cml_man"] = CamelGuide, ["own_cml_shoe"] = CamelShoe, ["own_cml_print"] = CamelPrint,      // step U944 (Core/CamelTrain)
            ["own_frg_he"] = m => FrigateBody(m, true, 0), ["own_frg_show"] = m => FrigateBody(m, true, 1), ["own_frg_head"] = FrigateHead, ["own_frg_pouch"] = FrigatePouch, ["own_frg_right"] = m => FrigateCape(m, 1), ["own_frg_left"] = m => FrigateCape(m, -1), ["own_frg_she"] = m => FrigateBody(m, false, 0), ["own_frg_fly"] = m => FrigateBody(m, false, 2),      // step U997 (Core/Pouches)
            ["own_flm_body"] = FlamingoBody, ["own_flm_fly"] = FlamingoFly, ["own_flm_neck"] = FlamingoNeck, ["own_flm_head"] = FlamingoHead, ["own_flm_thigh"] = FlamingoThigh, ["own_flm_shank"] = FlamingoShank, ["own_flm_wing"] = FlamingoWing, ["own_flm_hand"] = FlamingoHand,      // step U945 (Core/Flamingos)
            ["own_jrb_body"] = JerboaBody, ["own_jrb_head"] = JerboaHead, ["own_jrb_haunch"] = JerboaHaunch, ["own_jrb_shin"] = JerboaShin, ["own_jrb_foot"] = JerboaFoot, ["own_jrb_tail"] = JerboaTail, ["own_jrb_brush"] = JerboaBrush, ["own_jrb_hole"] = JerboaHole,      // step U946 (Core/Jerboas)
            ["own_ibx_body"] = IbexBody, ["own_ibx_billy"] = IbexBilly, ["own_ibx_nanny"] = IbexNanny, ["own_ibx_kid"] = IbexKid, ["own_ibx_upfore"] = IbexUpFore, ["own_ibx_lowfore"] = IbexLowFore, ["own_ibx_uphind"] = IbexUpHind, ["own_ibx_lowhind"] = IbexLowHind,      // step U947 (Core/Ibexes)
            ["own_mrm_body"] = MarmotBody, ["own_mrm_head"] = MarmotHead, ["own_mrm_arm"] = MarmotArm, ["own_mrm_leg"] = MarmotLeg, ["own_mrm_tail"] = MarmotTail, ["own_mrm_hole"] = MarmotHole, ["own_mrm_stone"] = MarmotStone,      // step U948 (Core/Marmots)
            ["own_ffl_beetle"] = FireflyBeetle, ["own_ffl_wing"] = FireflyWing,      // step U969
            ["own_vlk_drop"] = Volcano.Glob,      // step U972
            ["own_stl_lamp"] = Lantern,      // step U973
            ["own_home_book"] = Homebook, ["own_home_leaf"] = Homeleaf, ["own_home_thread"] = Homethread,      // step U1208
            ["own_bd_flags"] = Partyflags, ["own_bd_stand"] = Cakestand, ["own_bd_wedge"] = Cakewedge, ["own_bd_candle"] = Cakecandle, ["own_bd_balloons"] = Partyballoons, ["own_bd_parcel"] = Parcelbox, ["own_bd_box"] = Hatbox, ["own_bd_step"] = Footstool, ["own_bd_plate"] = Cakeplate, ["own_bd_spoon"] = Cakespoon,      // step U1213 (Core/BirthdayFeast)
            ["own_ex_find1"] = m => Brought(m, 1), ["own_ex_pin1"] = m => Pinned(m, 1), ["own_ex_find2"] = m => Brought(m, 2), ["own_ex_pin2"] = m => Pinned(m, 2), ["own_ex_find3"] = m => Brought(m, 3), ["own_ex_pin3"] = m => Pinned(m, 3), ["own_ex_find4"] = m => Brought(m, 4), ["own_ex_pin4"] = m => Pinned(m, 4), ["own_ex_find5"] = m => Brought(m, 5), ["own_ex_pin5"] = m => Pinned(m, 5), ["own_ex_find6"] = m => Brought(m, 6), ["own_ex_pin6"] = m => Pinned(m, 6), ["own_ex_find7"] = m => Brought(m, 7), ["own_ex_pin7"] = m => Pinned(m, 7), ["own_ex_find8"] = m => Brought(m, 8), ["own_ex_pin8"] = m => Pinned(m, 8),
            ["own_ob_00"] = m => Obplant(m, 0, 0), ["own_ob_01"] = m => Obplant(m, 0, 1), ["own_ob_02"] = m => Obplant(m, 0, 2), ["own_ob_03"] = m => Obplant(m, 0, 3), ["own_ob_10"] = m => Obplant(m, 1, 0), ["own_ob_11"] = m => Obplant(m, 1, 1), ["own_ob_12"] = m => Obplant(m, 1, 2), ["own_ob_13"] = m => Obplant(m, 1, 3), ["own_ob_20"] = m => Obplant(m, 2, 0), ["own_ob_21"] = m => Obplant(m, 2, 1), ["own_ob_22"] = m => Obplant(m, 2, 2), ["own_ob_23"] = m => Obplant(m, 2, 3), ["own_ob_30"] = m => Obplant(m, 3, 0), ["own_ob_31"] = m => Obplant(m, 3, 1), ["own_ob_32"] = m => Obplant(m, 3, 2), ["own_ob_33"] = m => Obplant(m, 3, 3), ["own_ob_40"] = m => Obplant(m, 4, 0), ["own_ob_41"] = m => Obplant(m, 4, 1), ["own_ob_42"] = m => Obplant(m, 4, 2), ["own_ob_43"] = m => Obplant(m, 4, 3), ["own_ob_50"] = m => Obplant(m, 5, 0), ["own_ob_51"] = m => Obplant(m, 5, 1), ["own_ob_52"] = m => Obplant(m, 5, 2), ["own_ob_53"] = m => Obplant(m, 5, 3), ["own_ob_60"] = m => Obplant(m, 6, 0), ["own_ob_61"] = m => Obplant(m, 6, 1), ["own_ob_62"] = m => Obplant(m, 6, 2), ["own_ob_63"] = m => Obplant(m, 6, 3), ["own_ob_70"] = m => Obplant(m, 7, 0), ["own_ob_71"] = m => Obplant(m, 7, 1), ["own_ob_72"] = m => Obplant(m, 7, 2), ["own_ob_73"] = m => Obplant(m, 7, 3), ["own_ob_bed"] = m => Obbed(m, false), ["own_ob_wet"] = m => Obbed(m, true), ["own_ob_hook"] = Obhook, ["own_kt_frame"] = Kiteframe, ["own_kt_reel"] = Kitereel, ["own_kt_bow"] = Kitebow, ["own_kt_lamp"] = Kitelamp,      // step U1238
            ["own_fsh_cane"] = Cane1, ["own_fsh_grip"] = Canegrip, ["own_fsh_line"] = Twine1, ["own_fsh_drop"] = Spraydrop, ["own_fsh_cork"] = Fishfloat, ["own_fsh_0"] = m => Landed(m, 0), ["own_fsh_1"] = m => Landed(m, 1), ["own_fsh_2"] = m => Landed(m, 2), ["own_fsh_3"] = m => Landed(m, 3), ["own_fsh_4"] = m => Landed(m, 4), ["own_fsh_5"] = m => Landed(m, 5), ["own_fsh_6"] = m => Landed(m, 6), ["own_fsh_7"] = m => Landed(m, 7), ["own_fsh_8"] = m => Landed(m, 8), ["own_fsh_9"] = m => Landed(m, 9), ["own_fsh_10"] = m => Landed(m, 10), ["own_fsh_11"] = m => Landed(m, 11), ["own_fsh_12"] = m => Landed(m, 12), ["own_fsh_13"] = m => Landed(m, 13),      // step U1232 (Core/Catchfish)
            ["own_bk_leaf"] = m => Obtile(m, 0), ["own_bk_flower"] = m => Obtile(m, 1), ["own_bk_rose"] = m => Obtile(m, 2), ["own_bk_ear"] = m => Obtile(m, 3), ["own_bk_bird"] = m => Obtile(m, 4), ["own_bk_curl"] = m => Obtile(m, 5), ["own_bk_berry"] = m => Obtile(m, 6), ["own_bk_plait"] = m => Obtile(m, 7), ["own_bk_cut"] = m => Obtile(m, 8), ["own_bk_poppy"] = m => Obtile(m, 9), ["own_bk_cloth"] = Obcloth, ["own_bk_treat"] = m => Otloaf(m, Obshown(0), 2), ["own_bk_treat_0"] = m => Otloaf(m, Obshown(0), 3), ["own_bk_treat_1"] = m => Otloaf(m, Obshown(1), 2), ["own_bk_treat_2"] = m => Otloaf(m, Obshown(2), 5), ["own_bk_piece"] = m => Otpiece(m, Obshown(0)), ["own_bk_base_0"] = m => Obbase(m, (Ownbread.Base)0, .9), ["own_bk_loaf_0"] = m => Obmodel(m, 0), ["own_bk_base_1"] = m => Obbase(m, (Ownbread.Base)1, .9), ["own_bk_loaf_1"] = m => Obmodel(m, 1), ["own_bk_base_2"] = m => Obbase(m, (Ownbread.Base)2, .9), ["own_bk_loaf_2"] = m => Obmodel(m, 2),      // step U1242 (Core/Ownbread)
            ["own_toy_tale"] = Toytale, ["own_toy_rings"] = Toyrings, ["own_quoit_0"] = m => Quoitring(m, 0), ["own_quoit_1"] = m => Quoitring(m, 1), ["own_quoit_stump"] = Quoitstump, ["own_toy_fly"] = Toyfly, ["own_toy_sail"] = Toysail, ["own_toy_fish"] = Toyfish, ["own_toy_kite"] = Toykite, ["own_toy_clay"] = Toyclay, ["own_toy_bed"] = Toybed, ["own_toy_tube"] = Toytube, ["own_toy_stars"] = Toystars, ["own_toy_horse"] = Toyhorse, ["own_toy_log"] = Toylog, ["own_toy_rooms"] = Toyrooms, ["own_toy_style"] = Toystyle, ["own_toy_bake"] = Toybake, ["own_toy_harp"] = Toyharp, ["own_gs_stool"] = m => Threelegged(m, .118, Toyhex(0x2f9aa0)), ["own_gs_tambour"] = Gstambour, ["own_gs_harp"] = Gsharp,      // step U1241 (Core/Toybox)
            ["own_air_a0"] = m => Airbag(m, 0, false), ["own_air_a1"] = m => Airbag(m, 1, false), ["own_air_a2"] = m => Airbag(m, 2, false), ["own_air_a3"] = m => Airbag(m, 3, false), ["own_air_b0"] = m => Airbag(m, 0, true), ["own_air_b1"] = m => Airbag(m, 1, true), ["own_air_b2"] = m => Airbag(m, 2, true), ["own_air_b3"] = m => Airbag(m, 3, true), ["own_air_trim"] = Airtrim, ["own_air_car"] = Aircar,      // step U1240 (Core/Aerostat)
            ["own_vt_rail"] = Vatrail, ["own_vt_step"] = Vatstep, ["own_vt_stool"] = Vatstool, ["own_vt_pole"] = Vatpole, ["own_vt_tie0"] = m => Vatstring(m, 0), ["own_vt_tie1"] = m => Vatstring(m, 1), ["own_vt_tie2"] = m => Vatstring(m, 2), ["own_vt_tie3"] = m => Vatstring(m, 3), ["own_vt_tie4"] = m => Vatstring(m, 4), ["own_vt_tie5"] = m => Vatstring(m, 5), ["own_vt_drop0"] = m => Vatdrop(m, 0), ["own_vt_drop1"] = m => Vatdrop(m, 1), ["own_vt_drop2"] = m => Vatdrop(m, 2), ["own_toy_vat"] = Toyvat,      // step U1252
            ["own_mk_base"] = Weighbase, ["own_mk_beam"] = Weighbeam, ["own_mk_pan"] = Weighpan, ["own_mk_w1"] = m => Poise(m, 0), ["own_mk_w2"] = m => Poise(m, 1), ["own_mk_w5"] = m => Poise(m, 2), ["own_mk_0"] = Marketapple, ["own_mk_1"] = Carrotbunch, ["own_mk_2"] = Cabbagehead, ["own_mk_3"] = Pumpkinround, ["own_mk_basket"] = Marketbasket, ["own_mk_box"] = Marketbox, ["own_toy_market"] = Toymarket,      // step U1255 (Core/Marketlife)
            ["own_gv_bench"] = Grovebench, ["own_gv_stool"] = Grovestool, ["own_gv_plate0"] = m => Groveplate(m, C(.10, .24, .52)), ["own_gv_plate1"] = m => Groveplate(m, C(.66, .10, .05)), ["own_gv_0"] = Groveslice, ["own_gv_1"] = m => Grovemug(m, C(.600, .230, .090), C(.300, .110, .030)), ["own_gv_2"] = m => Grovefruit(m, 0), ["own_gv_2b"] = m => Grovefruit(m, 1), ["own_gv_3"] = Grovebun, ["own_gv_4"] = Grovebowl, ["own_gv_5"] = m => Grovemug(m, C(.100, .240, .520), C(.600, .300, .050)), ["own_toy_grove"] = Toygrove,      // step U1251 (Core/Grovelife)
            ["own_wc_0"] = m => Woodcut(m, 0), ["own_wc_1"] = m => Woodcut(m, 1), ["own_wc_2"] = m => Woodcut(m, 2), ["own_wc_3"] = m => Woodcut(m, 3), ["own_wc_4"] = m => Woodcut(m, 4), ["own_wc_5"] = m => Woodcut(m, 5), ["own_wc_6"] = m => Woodcut(m, 6), ["own_wc_7"] = m => Woodcut(m, 7), ["own_wc_8"] = m => Woodcut(m, 8), ["own_wc_9"] = m => Woodcut(m, 9), ["own_wc_10"] = m => Woodcut(m, 10), ["own_wc_11"] = m => Woodcut(m, 11), ["own_wc_12"] = m => Woodcut(m, 12), ["own_wc_13"] = m => Woodcut(m, 13), ["own_wc_14"] = m => Woodcut(m, 14), ["own_wc_15"] = m => Woodcut(m, 15), ["own_wc_16"] = m => Woodcut(m, 16), ["own_wc_17"] = m => Woodcut(m, 17), ["own_wc_18"] = m => Woodcut(m, 18), ["own_wc_19"] = m => Woodcut(m, 19), ["own_wc_20"] = m => Woodcut(m, 20), ["own_wc_21"] = m => Woodcut(m, 21), ["own_wc_22"] = m => Woodcut(m, 22), ["own_wc_23"] = m => Woodcut(m, 23),      // step U1249 (Core/Woodcuts, Core/Fablelife)
            ["own_ex_rod"] = Pointer, ["own_ex_diary"] = Travelog, ["own_ex_pencil"] = Pencil, ["own_ex_ship"] = Mapship, ["own_ex_dot"] = Mapdot,      // step U1229 (Core/Wayboard)
            ["own_th_tray"] = Teatray, ["own_th_saucer"] = Teasaucer, ["own_th_cup"] = Teacup, ["own_th_roll"] = Tearoll,      // step U1228 (Core/Tealife)
            ["own_if_shoe"] = Fitshoe, ["own_if_lamp"] = Fitlamp, ["own_if_pole"] = Fitpole, ["own_if_cock"] = Fitcock, ["own_if_hammer"] = Smithhammer,      // step U1227 (Core/Smithcall)
            ["own_hw_post"] = HwPost, ["own_hw_ribbon"] = HwRibbon, ["own_hw_bow"] = HwBow, ["own_hw_blade"] = HwBlade, ["own_hw_table"] = HwTable, ["own_hw_loaf"] = HwLoaf, ["own_hw_bread"] = HwBread, ["own_hw_flowers"] = HwFlowers, ["own_hw_quilt"] = HwQuilt, ["own_hw_basket"] = HwBasket, ["own_hw_kitten"] = HwKitten,      // step U1209 (Core/Housewarming)
            ["own_ship_lamp"] = ShipLantern, ["own_ship_shine"] = ShipShine, ["own_ship_panes"] = m => Cabinpanes(m, "ship"), ["own_trade_panes"] = m => Cabinpanes(m, "trade"),      // step U1207
            ["own_trv_hat"] = TravelHat, ["own_trv_pack"] = TravelPack, ["own_trv_mug"] = TravelMug, ["own_trv_fiddle"] = TravelFiddle, ["own_trv_bow"] = TravelBow, ["own_acc_bel"] = AccordionBellows, ["own_acc_end"] = AccordionEnd,      // step U991 (Core/Strangers)
            ["own_brn_mare"] = Marebody, ["own_brn_marehead"] = Marehead, ["own_brn_bay"] = Baybody, ["own_brn_bayhead"] = Bayhead, ["own_brn_grey"] = Greybody, ["own_brn_greyhead"] = Greyhead, ["own_brn_foal"] = Foalbody, ["own_brn_foalhead"] = Foalheadless,      // step U1220 (Core/Horsebarn)
            ["own_stb_body"] = PaddockHorse, ["own_stb_head"] = PaddockHead, ["own_crt_horse"] = CartHorse, ["own_crt_head"] = CartHead, ["own_crt_body"] = CartBody, ["own_crt_bow"] = CartBow, ["own_crt_shaft"] = CartShaft, ["own_crt_rein"] = CartRein, ["own_crt_wheel"] = CartWheel, ["own_crt_logs"] = CartLogs, ["own_crt_hay"] = CartHay,      // step U990 (Core/Teamster)
            ["own_mph_body"] = MorphoBody, ["own_mph_right"] = MorphoRight, ["own_mph_left"] = MorphoLeft, ["own_mph_fruit"] = MorphoFruit,      // step U951
            ["own_cat_curl"] = CurledCat, ["own_cat_doze"] = m => CatNod(m, false), ["own_cat_wake"] = m => CatNod(m, true), ["own_cat_nap"] = SleepingCat,      // step U1188 (Core/Indoorcat)
            ["own_polly_0"] = m => PollySits(m, 0), ["own_polly_1"] = m => PollySits(m, 1), ["own_polly_2"] = m => PollySits(m, 2), ["own_pollybare_0"] = m => PollyBare(m, 0), ["own_pollybare_1"] = m => PollyBare(m, 1), ["own_pollybare_2"] = m => PollyBare(m, 2), ["own_pollywings_0"] = m => PollyWings(m, 0), ["own_pollywings_1"] = m => PollyWings(m, 1), ["own_pollywings_2"] = m => PollyWings(m, 2),      // step U1189 (Core/Polly)
            ["own_clm_lead"] = ClimberLead, ["own_clm_mate"] = ClimberMate, ["own_clm_leadhead"] = ClimberLeadHead, ["own_clm_matehead"] = ClimberMateHead, ["own_clm_uparm"] = ClimberUpArm, ["own_clm_forearm"] = ClimberForeArm, ["own_clm_hand"] = ClimberHand, ["own_clm_thigh"] = ClimberThigh, ["own_clm_shin"] = ClimberShin, ["own_clm_boot"] = ClimberBoot, ["own_clm_rope"] = ClimbingRope, ["own_clm_flag"] = SummitFlag,      // step U949 (Core/Climbers)
            ["rs_cab_head"] = CabbageHead, ["rs_cab_cut"] = CutCabbage, ["rs_cab_tub"] = TubCabbage, ["rs_cab_knife"] = CabbageKnife, ["rs_ski_red"] = RedSki, ["rs_ski_blue"] = BlueSki, ["rs_ski_pole"] = SkiPole, ["rs_ski_track"] = SkiTrack, ["own_buoy_red"] = RedBuoy, ["own_buoy_green"] = GreenBuoy, ["rs_pmk_green"] = GreenGourd, ["rs_pmk_ripe"] = RipeGourd,
            ["rs_bsk_flowers"] = BasketFlowers, ["rs_bsk_berries"] = BasketBerries, ["rs_bsk_apples"] = BasketApples,
            // step U1106 (Core/Covefolk)
            ["anemone"] = Smallanemone, ["gel_seg"] = Eellink, ["gel_head"] = Eelhead, ["fzl_float"] = Warfloat, ["fzl_crest"] = Warsail, ["fzl_tentacles"] = Warthreads, ["plh_seg"] = Kraitlink, ["plh_head"] = Kraithead,
            ["gby_ball"] = Sandball, ["gby_pile"] = Gobysand, ["htc_nest"] = Turtlesand, ["glt_cast"] = Lugcast, ["kms_shell"] = Clamhalf, ["kpc_shell"] = Nuthalf, ["rkb_snail"] = Reefsnail, ["strider"] = Waterstrider,
            ["osprey_feet"] = Ospreyfeet, ["pgl_termite"] = Pangolinstermite, ["orl_fish"] = Otterfish,
            // step U1105 (Core/Reefbeds)
            ["mrn_rock"] = Morayrock, ["own_reef_0"] = Reefhead(0), ["own_reef_1"] = Reefhead(1), ["own_reef_2"] = Reefhead(2), ["own_reef_3"] = Reefhead(3),
            // step U1104 (Core/Springhead)
            ["odp_stone"] = Dipperstone, ["kpc_stone"] = Hammerstone, ["kpc_nut"] = PalmNut, ["cmp_fig"] = ChimpsFig, ["wtn_egg"] = TernsEgg,
            ["trt_egg"] = TurtlesEgg, ["tcn_berry"] = ToucansBerry, ["kln_stone"] = OttersClam, ["brd_seed"] = ChipmunksSeed, ["ppz_seed"] = FlycatchersSeed, ["gr_twig"] = NestTwig,
            // step U1103 (Core/Morsels)
            ["kingfisher_fish"] = KingfishersFish, ["otter_fish"] = OttersFish, ["pelican_fish"] = PelicansFish, ["tern_fish"] = TernsFish, ["sku_fish"] = SkuasFish, ["nod_fish"] = NoddysFish, ["pgz_fish"] = PelagicFish,
            ["rfh_fish"] = RiverFish, ["glt_fish"] = HerdedFish, ["pfn_fish"] = PuffinsFish, ["wtn_fish"] = WhiteTernsFish, ["trb_fish"] = BlueReefFish, ["krl_fish"] = PaleReefFish, ["fox_mouse"] = FoxsMouse,
            ["kestrel_vole"] = KestrelsVole, ["sov_prey"] = OwlsPrey, ["lsy_mouse"] = LongearsMouse, ["srv_mouse"] = ServalsMouse, ["srv_bird"] = ServalsBird, ["prg_prey"] = FalconsPrey, ["ah_ant"] = WoodAnt,
            ["lct_ant"] = LeafAnt, ["atr_bug"] = Termite, ["drg_grub"] = BeetleGrub, ["hoopoe_grub"] = HoopoesGrub, ["olp_larva"] = CaveLarva, ["kkn_food"] = GreenCaterpillar, ["blackbird_worm"] = Earthworm,
            ["chm_fly"] = ChameleonsFly, ["gko_fly"] = GeckosFly, ["srp_prey"] = SnatchedHopper, ["raccoon_food"] = RaccoonsCrayfish, ["tease_bone"] = ChewedBone, ["kry_cheese"] = RavensCheese, ["jy_acorn"] = JaysAcorn,
            // step U977 (Core/Titbits)
            ["kkr_nut"] = Coconut, ["kkr_half"] = OpenCoconut, ["klo_fig"] = RipeFig, ["rs_ml_mole"] = MoleOut, ["rs_ls_chick"] = SwallowChick, ["pka_hay"] = PikaHay, ["rs_zbk_body"] = GooseBody, ["rs_zbk_neck"] = GanderNeck, ["rs_zbk_head"] = GanderHead, ["wf_body"] = WolfBody, ["wf_head"] = WolfHead,
            // step U882 (Core/ShipCompany)
            ["shp_merchant"] = MerchantFigure, ["shp_wave"] = MerchantArm, ["shp_helm"] = TradeHelm, ["shp_helm2"] = VoyageHelm, ["shp_lookout"] = VoyageLookout, ["shp_mate"] = VoyageMate, ["shp_goods"] = ShipGoods,
        };
        public static IEnumerable<string> Names => MADE.Keys;      // step U1099
        public static bool Is(string type) => MADE.ContainsKey(type) || Airborne(type);
        public static bool Shape(string type, List<double> pos, List<double> nor, List<double> col, List<int> tri) { if (Airborne(type)) { aloft = true; try { MADE[Grounded(type)](new Sculpt(pos, nor, col, tri)); } finally { aloft = false; } } else MADE[type](new Sculpt(pos, nor, col, tri)); return tri.Count > 0; }

        // step U999: a bird in the air. The models of the page have their wings folded and stand on their legs, and in flight the open wings came on top of that; the same bird with the sign ALOFT behind its
        // name has no folded wings and holds its legs under its tail
        public const char ALOFT = '^';
        [ThreadStatic] static bool aloft;
        public static string Grounded(string type) => type.TrimEnd(ALOFT);
        public static bool Airborne(string type) => type.Length > 1 && type[type.Length - 1] == ALOFT && Flies(Grounded(type));
        public static bool Flies(string type) => FOLDED.Contains(type);
        static readonly HashSet<string> FOLDED = new HashSet<string>
        {
            "cuckoo", "blackbird", "oriole", "nightingale", "magpie", "sparrow", "hunt_sparrow", "crow", "gr_body", "mob_crow", "kry_crow", "hoopoe", "lapwing", "goldfinch",
            "kingfisher", "wagtail", "jy_body", "ppz_body", "kz_body", "sdp_body", "ggl_body", "bittern_body", "ff_body", "gal_body", "loon", "orl_body", "klo_body", "trk_body",
            "lvb_body", "egr_body", "drg_body", "oxp_body", "nod_body", "pgz_body", "npg_body", "msb_body", "rbk_body", "hmk_body", "tt_male", "tt_hen", "kkn_chick", "olp_body",
            "bcl_body", "rks_body", "lrk_body", "srp_body", "shk_bird", "wtn_body", "ftn_body", "kms_body", "capybara_bird", "jcn_body"
        };

        static double[] C(double x, double y, double z) => new[] { x, y, z };
        static double[] Mix(double[] a, double[] b, double t) { t = Math.Max(0, Math.Min(1, t)); return C(a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t, a[2] + (b[2] - a[2]) * t); }
        static double Ease(double a, double b, double x) { double t = Math.Max(0, Math.Min(1, (x - a) / (b - a))); return t * t * (3 - 2 * t); }

        // a hide: rings across a line that runs from back to front in the middle of the animal. Each row: z and y of the line, half the width, how far it goes up (across the line) and down
        sealed class Hide
        {
            readonly double[,] row; public readonly int N; public Hide(double[,] rows) { row = rows; N = rows.GetLength(0); }
            public double[] Row(double u) { int k = Math.Max(0, Math.Min(N - 2, (int)u)); double t = Math.Max(0, Math.Min(1, u - k)); var r = new double[5]; for (int i = 0; i < 5; i++) { double b = row[k, i], c = row[k + 1, i], a = k > 0 ? row[k - 1, i] : 2 * b - c, d = k < N - 2 ? row[k + 2, i] : 2 * c - b; r[i] = b + .5 * t * (c - a + t * (2 * a - 5 * b + 4 * c - d + t * (3 * (b - c) + d - a))); } return r; }
            // the place on the hide: u rows from the back, w round it (0: the right side, π/2: the top)
            public double[] At(double u, double w)
            {
                var r = Row(u); double[] a = Row(Math.Max(0, u - .12)), b = Row(Math.Min(N - 1, u + .12)); double tz = b[0] - a[0], ty = b[1] - a[1], l = Math.Max(1e-9, Math.Sqrt(tz * tz + ty * ty)), s = Math.Sin(w), c = Math.Cos(w), h = (s > 0 ? r[3] : r[4]) * Math.Sign(s) * Math.Pow(Math.Abs(s), .92);
                return C(r[2] * Math.Sign(c) * Math.Pow(Math.Abs(c), .92), r[1] + tz / l * h, r[0] - ty / l * h);
            }
            public double[] Out(double u, double w) { double[] a = At(Math.Min(N - 1, u + .06), w), b = At(Math.Max(0, u - .06), w), c = At(u, w + .06), d = At(u, w - .06), g = Sculpt.Unit(Rounding.Cross(Sculpt.Less(c, d), Sculpt.Less(a, b))), m = At(u, w), o = Row(u); if (g[0] * m[0] + g[1] * (m[1] - o[1]) + g[2] * (m[2] - o[0]) < 0) for (int i = 0; i < 3; i++) g[i] = -g[i]; return g; }
            public void Draw(Sculpt m, int around, int steps, Func<double, double, double[]> paint)
            {
                int from = m.Count, first = m.Tri.Count, rings = (N - 1) * steps + 1; for (int k = 0; k < rings; k++) for (int q = 0; q < around; q++) { double u = (double)k / steps, w = 2 * Math.PI * (q + .5 * (k % 2)) / around; m.Corner(At(u, w), Out(u, w), paint(u, w)); }
                for (int k = 1; k < rings; k++) for (int q = 0; q < around; q++) { int a = from + (k - 1) * around, b = a + around, n = (q + 1) % around; if (k % 2 == 1) { m.Lay(a + q, a + n, b + q); m.Lay(a + n, b + n, b + q); } else { m.Lay(a + q, a + n, b + n); m.Lay(a + q, b + n, b + q); } }
                for (int e = 0; e < 2; e++) { double u = e == 0 ? 0 : N - 1; var r = Row(u); var o = Row(e == 0 ? .3 : N - 1.3); double dz = r[0] - o[0], dy = r[1] - o[1], l = Math.Max(1e-9, Math.Sqrt(dz * dz + dy * dy)), more = .45 * r[2]; int tip = m.Corner(C(0, r[1] + dy / l * more, r[0] + dz / l * more), C(0, dy / l, dz / l), paint(u, Math.PI / 2)), ring = from + (e == 0 ? 0 : rings - 1) * around; for (int q = 0; q < around; q++) m.Lay(tip, ring + (q + 1 - e) % around, ring + (q + e) % around); }
                m.Settle(first); m.Light(from, first); m.Own(first);
            }
        }

        // a leg from the body down to the ground: how high, how far forward of its foot, how wide; the lowest two rows are its hoof
        static void Leg(Sculpt m, double x, double z, double[,] row, Func<double, double[]> paint, double[] hoof)
        {
            const int S = 9; int n = row.GetLength(0), from = m.Count, first = m.Tri.Count; for (int part = 0; part < 2; part++)
            {
                int a = part == 0 ? 0 : n - 3, b = part == 0 ? n - 2 : n - 1, at = m.Count; for (int i = a; i <= b; i++) for (int q = 0; q < S; q++) { int k = part == 1 ? Math.Max(i, n - 2) : i; double w = 2 * Math.PI * q / S, r = row[k, 2] * (part == 0 || k == n - 1 ? 1 : i < k ? .7 : 1.12); m.Corner(C(x * (k == 0 ? .55 : k == 1 ? .82 : k == 2 ? .96 : 1) + Math.Cos(w) * r * .92, row[k, 0], z + row[k, 1] + Math.Sin(w) * r * 1.06), C(Math.Cos(w), part == 1 ? .1 : 0, Math.Sin(w)), part == 1 ? hoof : paint(row[k, 0])); }
                for (int k = 0; k < b - a; k++) for (int q = 0; q < S; q++) { int c = at + k * S + q, d = at + k * S + (q + 1) % S; m.Face(c, d, c + S); m.Face(d, d + S, c + S); }
            }
            m.Light(from, first); int sole = m.Corner(C(x, row[n - 1, 0], z + row[n - 1, 1]), C(0, -1, 0), hoof), last = m.Count; for (int q = 0; q < S; q++) { double w = 2 * Math.PI * q / S; m.Corner(C(x + Math.Cos(w) * row[n - 1, 2] * .92, row[n - 1, 0], z + row[n - 1, 1] + Math.Sin(w) * row[n - 1, 2] * 1.06), C(0, -1, 0), hoof); } for (int q = 0; q < S; q++) m.Face(sole, last + q, last + (q + 1) % S);
        }

        // a lock of hair: from its root along d, bending down by its own weight, g: away from the hide
        static void Lock(Sculpt m, double[] root, double[] d, double[] g, double length, double wide, double[] c, double light, double heavy = .35, bool free = false)
        {
            if (free) Lock(m, C(root[0] - g[0] * .05 * wide, root[1] - g[1] * .05 * wide, root[2] - g[2] * .05 * wide), d, C(-g[0], -g[1], -g[2]), length, -wide, c, light * .86, heavy);      // it hangs free: it is seen from behind too (step U1181: its two sides do not lie in one place)
            var side = Sculpt.Unit(Rounding.Cross(d, g)); double bow = wide < 0 ? -.4 * length : .4 * length; wide = Math.Abs(wide); int from = m.Count; for (int k = 0; k < 3; k++) { double t = k / 2.0, w = wide * (k == 0 ? .8 : k == 1 ? 1 : .02); for (int s = -1; s <= 1; s += 2) { if (k == 2 && s > 0) break; m.Corner(C(root[0] + d[0] * length * t + side[0] * w * s + g[0] * bow * t * (1 - t), root[1] + d[1] * length * t + side[1] * w * s + g[1] * bow * t * (1 - t) - heavy * length * t * t, root[2] + d[2] * length * t + side[2] * w * s + g[2] * bow * t * (1 - t)), C(g[0] + side[0] * s * .45, g[1] + side[1] * s * .45, g[2] + side[2] * s * .45), c, light * (k == 0 ? .78 : k == 1 ? 1 : 1.25)); } }
            m.Face(from, from + 1, from + 2); m.Face(from + 1, from + 3, from + 2); m.Face(from + 2, from + 3, from + 4);
        }
        // locks over a piece of a hide, falling backward and down
        static void Fur(Sculpt m, Hide h, double u0, double u1, double w0, double w1, int n, double length, double wide, Func<double, double, double[]> paint, int seed, double back = .8)
        {
            for (int k = 0; k < n; k++)
            {
                double u = u0 + (u1 - u0) * ((k * .7548777 + .3) % 1), w = w0 + (w1 - w0) * ((k * .5698403 + .7) % 1), r = Sculpt.Dice(k, seed), q = Sculpt.Dice(k, seed + 1); double[] p = h.At(u, w), g = h.Out(u, w), d = C((q - .5) * .5, -.75, -back); double on = Rounding.Dot(d, g); d = Sculpt.Unit(C(d[0] - g[0] * (on - .16), d[1] - g[1] * (on - .16), d[2] - g[2] * (on - .16)));
                Lock(m, C(p[0] - g[0] * .004, p[1] - g[1] * .004, p[2] - g[2] * .004), d, g, length * (.7 + .6 * r), wide * (.8 + .4 * q), paint(u, w), .78 + .5 * Sculpt.Dice(k, seed + 2), .12);
            }
        }
        static void Ball(Sculpt m, double x, double y, double z, double rx, double ry, double rz, double[] c)
        {
            const int A = 8, U = 5; int from = m.Count; for (int u = 0; u <= U; u++) for (int k = 0; k < A; k++) { double a = Math.PI * u / U, w = 2 * Math.PI * k / A; var d = C(Math.Sin(a) * Math.Cos(w), Math.Cos(a), Math.Sin(a) * Math.Sin(w)); m.Corner(C(x + d[0] * rx, y + d[1] * ry, z + d[2] * rz), C(d[0] / rx, d[1] / ry, d[2] / rz), c); }
            for (int u = 0; u < U; u++) for (int k = 0; k < A; k++) { int a = from + u * A + k, b = from + u * A + (k + 1) % A; m.Face(a, b, a + A); m.Face(b, b + A, a + A); }
        }
        // both eyes, each with its glint
        static void Eyes(Sculpt m, double x, double y, double z, double r) { foreach (int s in new[] { -1, 1 }) { Ball(m, x * s, y, z, r * .6, r, r, C(.014, .010, .008)); Ball(m, (x + r * .42) * s, y + r * .42, z + r * .30, r * .26, r * .26, r * .26, C(.85, .85, .82)); } }
        // an ear: a leaf, rolled along its middle, dark inside. d: where it points, g: where it is open
        static void Ears(Sculpt m, double[] root, double[] d, double[] g, double length, double wide, double[] c, double[] inner)
        {
            foreach (int s in new[] { -1, 1 })
            {
                var o = C(root[0] * s, root[1], root[2]); var t = Sculpt.Unit(C(d[0] * s, d[1], d[2])); var f = C(g[0] * s, g[1], g[2]); double on = Rounding.Dot(f, t); f = Sculpt.Unit(C(f[0] - t[0] * on, f[1] - t[1] * on, f[2] - t[2] * on)); var side = Rounding.Cross(t, f); double[] w = { .55, 1, .86, .5, .04 };
                for (int face = 0; face < 2; face++)
                {
                    int from = m.Count; double q = face == 0 ? 1 : -1, sky = face == 0 ? 0 : .55; for (int k = 0; k < 5; k++) for (int e = -1; e <= 1; e++) { double u = k / 4.0, x = wide * w[k] * e, deep = (e == 0 ? -.38 : .12) * wide * w[k] - (face == 1 ? .10 * wide : 0); m.Corner(C(o[0] + t[0] * length * u + side[0] * x + f[0] * deep, o[1] + t[1] * length * u + side[1] * x + f[1] * deep, o[2] + t[2] * length * u + side[2] * x + f[2] * deep), C(f[0] * q - side[0] * e * .5 * q + t[0] * sky, f[1] * q - side[1] * e * .5 * q + Math.Abs(t[1]) * sky, f[2] * q - side[2] * e * .5 * q + t[2] * sky), face == 0 && e == 0 ? inner : c, face == 0 ? .92 : 1); }
                    for (int k = 0; k < 4; k++) for (int e = 0; e < 2; e++) { int a = from + k * 3 + e; m.Face(a, a + 1, a + 3); m.Face(a + 1, a + 4, a + 3); }
                }
            }
        }

        // ---- horses: their coat is painted by the herd, so what is white here is of the coat's colour
        static readonly double[] COAT = { 1, 1, 1 }, BELLY = { .84, .79, .72 }, MANE = { .030, .024, .018 }, HOOF = { .035, .028, .022 }, MUZZLE = { .16, .12, .10 };

        // ---- bison
        static readonly double[] RUMP = { .165, .088, .042 }, SHAG = { .092, .046, .022 }, DARK = { .050, .026, .013 }, HORN = { .62, .53, .38 };

        // ---- moose
        static readonly double[] BROWN = { .175, .092, .046 }, UNDER = { .105, .055, .030 }, STOCKING = { .40, .325, .235 }, NOSE = { .085, .048, .030 };
    }
}
