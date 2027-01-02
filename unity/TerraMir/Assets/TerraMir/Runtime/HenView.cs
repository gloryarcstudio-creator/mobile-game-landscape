// Draws the hens by the farm (step U45): henMesh's look from critters.bytes (exported from the prototype), flat shaded
// like matFlat, GPU instanced, casting shadows. Each frame it moves them (Core/Hens, updateHens) and places each one as
// the prototype does: on the ground plus its hop, turned by rotation.y and bent forward by its peck (rotation.x).
// Step U46: the rooster at each of those farms (Core/Roosters), 1.15 times the size, without shadows, with its two
// wings hinged at its shoulders; it crows at dawn and now and then by day, toward the camera. Step U47: the turkey
// (Core/Turkeys), 1.3 times the size and puffed while it shows off, its fan and its two wings placed on the body as
// updateTurkey144's matrices place them. Step U144: the hares in the meadows away from the houses (Core/Hares, updateHares),
// hareMesh's white look tinted brown per instance (HARE_SUMMER), turned by rotation (tilt, rot, 0), grown in to 1.3, casting shadows.
// Step U145: the deer at the edge of the woods (Core/Deer, updateDeer), turned by rotation (head's tilt, rot, 0), .85 times the
// size as they grow in or fade, the first one with its antlers on the same matrix. Step U146: the cats by the houses (Core/Cats,
// updateCats), 1.25 times the size, each in its coat (tinted per instance), the tail on the body at (0, .075, -.11). Step U147:
// the sheep by the weaver's and the farms (Core/Sheep, updateSheep), turned by rotation (head's tilt, rot, 0), growing in.
// Step U148: the ducks by the shore (Core/Ducks, updateDucks), bobbing and rocking on the water. Step U149: the doves over the
// dovecotes (Core/Pigeons, updatePigeons), wings beating (scale x) while they circle, no shadows. Step U150: the squirrels on
// the trees near the camera (Core/Squirrels, updateSquirrels), turned by sqD (YXZ: rot, then pitch), no shadows. Step U151:
// the swallows over the summer meadows (Core/Swallows, updateSwallows), banking as they swoop, wings beating (scale x).
// Step U152: the heron at the low shore (Core/Heron, updateHeron), turned by hrD (YXZ), its wings beating while it flies.
// Step U153: the dragonflies over the ponds (Core/Dragonflies, updateDragonflies), each in its colour, their see-through wings
// (white at .45, no depth writes, like the prototype's MeshBasicMaterial) flickering; no shadows. Step U154: the woodpecker on a
// tree near the houses (Core/Woodpecker, updateWoodpecker), turned by wpD (YXZ), 1.5 times the size, its wings beating in flight.
// Step U155: the gulls over the water (Core/Gulls, updateGulls), turned by guD (YXZ: pitch, turn, bank), wings beating (scale x).
// Step U156: the water lilies on dug ponds (Core/Lilies, updateLilies), on the bobbing water, turning a little, no shadows.
// Step U157: the frogs on the lilies (Core/Frogs, updateFrogs), turned about y, their throats puffing (scale) as they croak.
// Step U158: the storks at the stork nests (Core/Storks, updateStorks): standing ones turned about y, flying ones banked, wings
// beating (scale x); all cast shadows. Step U159: the owl in the evening (Core/Owl, updateOwl), turned by owlD (YXZ), 1.3 times
// the size, its wings beating as it flies; its eyes unlit (Shaders/Eyes) so they shine in the dusk. Step U160: the bats over the
// hall on summer evenings (Core/Bats, updateBats), banking, wings beating fast (scale x), sized by how far in they are; no shadows.
// Step U161: the hedgehogs by the bushes on summer evenings (Core/Hogs, updateHogs), nodding as they sniff, 1.4 times the size,
// an apple on the back of one from an orchard or fruit tree; both cast shadows. Step U162: the moths round the lanterns on
// summer evenings (Core/Moths, updateMoths), dots facing the camera (Blob), fading in and out with mothK. Step U163: the fox
// mousing on the summer meadows (Core/Fox, updateFox), turned by foxD (YXZ), a mouse in its teeth when it catches one.
// Step U164: the dogs at the doghouses (Core/Dogs, updateDogs), each in its coat (tinted), lying lower as they sleep, tails wagging.
// Step U165: the grasshoppers in the summer grass near the view (Core/Grasshoppers, updateGrasshop), tilting as they jump.
// Step U166: the snails round the houses after the rain (Core/Snails, updateSnails), their shells swaying. Step U167: the bees
// flying from the beehives to the flowers, bushes and orchards round them by day (Core/Bees, updateBees). Step U168: the
// mushrooms and fly agarics by the trees after heavy rain (Core/Mushrooms, updateMushes), growing in and shrinking away.
// Step U169: the five birds wheeling high over the village (Core/SkyBirds, updateBirds), gone in the rain. Step U170: the
// sparrows coming to the bird feeders by day (Core/Feeders, updateFeeders), tinted brown. Step U171: the ducklings behind the
// first duck in early summer (Core/Ducklings, updateDucklings). Step U172: the starlings' murmuration on late summer evenings
// (Core/Murmur, updateMurmur), a flock of dots ahead of the camera. Step U173: the dolphins leaping in the sea near the view
// (Core/Dolphins, updateDolph77). Step U174: the beaver at a dug pond, its lodge, its trips for branches and the chips
// (Core/Beaver, updateBeaver78). Step U175: the reeds on the banks of small ponds, swaying with the wind (Core/Reeds,
// updateReeds82). Step U176: a pair of swans flying in to a small pond, swimming, feeding, bowing, with cygnets early in the
// summer (Core/Swans, updateSwan85). Step U177: crows on the farm fields, kept off by a scarecrow (Core/Crows, updateCrow87).
// Step U178: a brown bear with cubs at a forest edge (Core/Bear, updateBear84). Step U179: a wild sow and four striped piglets
// rooting at a forest edge, the clods they throw up and the dug patches they leave (Core/Boar, updateBoar91). Step U180: a cow
// at each of the first four farms, grazing, ambling and mooing, its tail swishing (Core/Cows, updateCow106). Step U181: the
// cuckoo calling on a tree top near the view early in the summer (Core/Cuckoo, updateCuckoo110). Step U182: the skylark rising
// from the meadow in a spiral, hanging high and singing, dropping into the grass (Core/Lark, updateLark113). Step U183: the
// magpie that hops about near the view and carries off a glinting coin to a tree top (Core/Magpie, updateMagpie120). Step
// U184: the nightingale singing on a bush on early summer evenings (Core/Nightingale, updateNight117). U185: the otter at a low
// bank (Core/Otter, updateOtter118): floating on its back, diving, eating a fish on the bank. U186: the kestrel hovering over
// the meadow and diving for a vole (Core/Kestrel, updateKestrel148). U187: the blackbird pulling a worm out of the lawn
// (Core/Blackbird, updateBlackbird149). U188: the kingfisher on its twig over the water (Core/Kingfisher, updateKingfisher130).
// U189: the wagtail running on the shore and snapping midges (Core/Wagtail, updateWagtail181). U190: the golden oriole singing
// in the tree tops (Core/Oriole, updateOriole172).
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class HenView : MonoBehaviour
    {
        public LandView View;
        public CameraRig Rig;   // where the view is (cam.tx, cam.tz, cam.dist): the rooster nearest it crows

        Mesh mesh, roMesh, wingMesh, tkMesh, tkFanMesh, tkWingMesh, hareMesh, deerMesh, antlerMesh;
        readonly Matrix4x4[] deerM = new Matrix4x4[DeerHerd.N], antlerM = new Matrix4x4[1];
        Mesh catMesh, catTailMesh, sheepMesh, duckMesh, doveMesh, sqMesh, swMesh, heronMesh, heronWingMesh, dfMesh, dfWingMesh, wpMesh, wpWingMesh, guMesh, guWingMesh, lilyMesh, frogMesh, storkMesh, storkFlyMesh, owlMesh, owlEyeMesh, batMesh, hogMesh, hogAppleMesh, foxMesh, foxMouseMesh, dogMesh, dogTailMesh, grsMesh, snailMesh, beeMesh, mushMesh, amaMesh, skyMesh, fbMesh, dlMesh, dlpMesh, bvMesh, bvBrMesh, bvLodgeMesh, bvChMesh, reedMesh, swanMesh, cygMesh, swanFlyMesh, swanWingMesh, crowMesh, crowWingMesh, bearMesh, bbSowMesh, bbPigMesh, bbDirtMesh, bbPatchMesh, cowMesh, cowTailMesh, ckMesh, ckWingMesh, lkMesh, lkWingMesh, mpMesh, mpWingMesh, mpCoinMesh, mpSparkMesh, ngMesh, ngThroatMesh, ngWingMesh, otMesh, otFishMesh, ksMesh, ksTailMesh, ksWingLMesh, ksWingRMesh, ksVoleMesh, drMesh, drWingMesh, drWormMesh, kgMesh, kgWingMesh, kgFishMesh, kgTwigMesh, wgMesh, wgTailMesh, wgWingMesh, wgMidgeMesh, ivMesh, ivWingMesh, udMesh, udCrestMesh, udWingMesh, udGrubMesh, krMesh, krClawMesh, bkMesh, bkWingMesh, bkFishMesh, vbMesh, vbWingMesh, vbPuffMesh, vbPatchMesh, lwMesh, lwWingMesh, fzMesh, fzWingMesh, vdMesh, trnMesh, trnWingMesh, trnFishMesh, trnDropMesh, ospMesh, ospWingMesh, ospFeetMesh, ospFishMesh, ospDropMesh, pdMesh, entMesh, entHeadMesh, entTailMesh, entLegMesh, entFoodMesh, entDropMesh, vrkMesh, vrkWingMesh, vrkCrowMesh, vrkCrowWingMesh, susMesh, susMoundMesh, kvrMesh, kvrWingMesh, chgMesh, chgHeadMesh, chgWeedMesh, chgDropMesh, lswMesh, lswHeadMesh, lswAntMesh, lswDropMesh, kpsMesh, kpsTailMesh, kpsDropMesh, mgdWingMesh, mgdBoneMesh, roeDoeMesh, roeFawnMesh, roeRumpMesh, roeNeckMesh, roeHeadMesh, roeLegMesh, plkMesh, plkHeadMesh, plkPouchMesh, plkWingMesh, plkFishMesh, plkDropMesh, dtpFeetMesh, dtpDropMesh, gagMesh, gagHeadMesh, gagWingMesh, gagDropMesh, lysMesh, lysWRMesh, lysWLMesh, lysFtMesh, lysDrMesh, crpMesh, crpHeadMesh, crpLegMesh, crpLogMesh, crpDropMesh, pvlMesh, pvlFeatherMesh, pvlHenMesh, pvlHenHeadMesh, kdrDogMesh, kdrDogTailMesh, lgkMesh, lgkWRMesh, lgkWLMesh, lgkTwigMesh, lgkFrogMesh, lgkSacMesh, lgkDropMesh, tchCloudMesh, tchStreakMesh, tchVeilMesh, tchRingMesh, pylCloudMesh, pylSpeckMesh, bogCoreMesh, vsmSegMesh, vsmStreakMesh, vsmCloudMesh, vsmSprayMesh, vsmRingMesh, mdzBellMesh, mdzArmMesh, tphAirMesh, tphGroundMesh, ppzMesh, ppzWingMesh, ppzSeedMesh, ppzFlakeMesh, kzMesh, kzThroatMesh, kzWingMesh, kzMothMesh, brdMesh, brdHeadMesh, brdCheekMesh, brdTailMesh, brdSeedMesh, brdStumpMesh, brdHoleMesh, sovMesh, sovHeadMesh, sovBranchMesh, sovWingMesh, sovPreyMesh, bgvHoleMesh, bgvMesh, bgvWingMesh, bgvWingLMesh, sdpMesh, sdpWingMesh, sdpFoamMesh, gglMesh, gglWingMesh, gglDuckMesh, gglHoleMesh, pfnMesh, pfnWingMesh, pfnFishMesh, pfnHoleMesh, ltgMesh, ltgWingMesh, ltgHoleMesh, sfMesh, vdkMesh, vdkWLMesh, vdkWRMesh, zhMesh, zhWingMesh, uzBeadMesh, uzHeadMesh, uzTongueMesh, vypLegsMesh, vypBodyMesh, vypNeckMesh, vypWingMesh, vypRingMesh, bdgMesh, bdgSettMesh, lxMesh, lxLegMesh, thPlantMesh, thHeadMesh, thSeedMesh, gfMesh, gfWLMesh, gfWRMesh, gfDownMesh, dewBeadMesh, dewGlintMesh, grdMesh, mnrMesh, mnrWRMesh, mnrWLMesh, albMesh, albWingMesh, prbDropMesh, prbFoamMesh, mntMesh, mntFinMesh, mntDropMesh, lrbMesh, lrbFinMesh, lrbDropMesh, mzvStarMesh, mzvAnMesh, ltsPadMesh, ltsCupMesh, ltsStkMesh, ltsPetMesh, ltsRecMesh, ltsDropMesh, cpbMesh, cpbHeadMesh, cpbBirdMesh, cpbWRMesh, cpbWLMesh, drfMesh, drfPuffMesh, rhaMesh, rhaLegMesh, rhaChickMesh, osmMesh, osmArmMesh, osmInkMesh, brookFoamMesh, geyRimMesh, geyColMesh, geyDropMesh, geySteamMesh, kvlMesh, ttsShellMesh, ttsHeadMesh, ttsLegMesh, iguMesh, iguDropMesh, pngMesh, pngFlipperMesh, pngDropMesh, ccdSkinMesh, ccdAdultMesh, ccdWingMesh, kasMesh, kasFinMesh, kasSpoutMesh, wshMesh, wshJawMesh, wshRearMesh, wshTailMesh, wshPilotMesh, wshSpeckMesh, ktMesh, ktSpoutMesh, hkMesh, hkWingMesh, hkFeatherMesh, hkShadowMesh, pgfBodyMesh, pgfPuddleMesh, pgfMudMesh, cbBodyMesh, cbWLMesh, cbWRMesh, ptbBlackMesh, ptbWingMesh, ptbFeatherRMesh, ptbFeatherKMesh, frgMaleMesh, frgFemaleMesh, frgPouchMesh, frgWingRMesh, frgWingLMesh, cndMesh, cndShadowMesh, hmbMesh, hmbWingMesh, armMesh, armBallMesh, armHoleMesh, armDirtMesh, atrMesh, atrLegFMesh, atrLegHMesh, atrTailMesh, atrTongueMesh, atrMoundMesh, atrScarMesh, atrBugMesh, ibsMesh, ibsFlyMesh, ibsNeckMesh, ibsHeadMesh, ibsWingMesh, tcnMesh, tcnHeadMesh, tcnWingMesh, tcnBerryMesh, kpcMesh, kpcHeadMesh, kpcArmMesh, kpcStoneMesh, kpcAnvilMesh, kpcNutMesh, kpcShellMesh, tprMesh, tprCalfMesh, tprLegMesh, tprDropMesh, nshMesh, nshHeadMesh, nshTailMesh, nshLegMesh, nshBitMesh, ipeFlowerMesh, ipePetalMesh, ipeCarpetMesh, jgrMesh, jgrHeadMesh, jgrTailMesh, jgrLegMesh, jgrDropMesh, lctNestMesh, lctStripMesh, lctAntMesh, lctLeafMesh, mcwMesh, mcwFoldMesh, mcwWRMesh, mcwWLMesh, mcwCrumbMesh, hwlMesh, hwlHeadMesh, hwlJawMesh, hwlTailMesh, btoMesh, btoPuffMesh, slvMesh, slvHeadMesh, slvBranchMesh, sycMoundMesh, sycMesh, sycHeadMesh, sycWingMesh, hpyNestMesh, hpyMesh, hpyHeadMesh, hpyWingMesh, hpyChickMesh, hpyChickHeadMesh, hpyChickWingMesh, vlkPuffMesh, vlkGlowMesh, krlFishMesh, tklPoolMesh, tklSteamMesh, tklBubbleMesh, otsShellMesh, otsBodyMesh, otsTailMesh, lvrCrustMesh, lvrGlowMesh, lvrSparkMesh, chmBranchMesh, chmBodyMesh, chmEyeMesh, chmPupilMesh, chmFlyMesh, chmTongueMesh, aklBodyMesh, aklTailMesh, aklWakeMesh, vlmSegMesh, vlmFlashMesh, glmStemMesh, glmCapMesh, glmGlowMesh, glmRingMesh, glmSporeMesh, fguBodyMesh, fguSpikesMesh, bgmBodyMesh, bgmHeadMesh, bgmJawMesh, bgmDropMesh, mrnRockMesh, mrnNeckMesh, mrnHeadMesh, mrnJawMesh, eleBodyMesh, eleEarMesh, eleLegMesh, eleTrunkMesh, eleTuskMesh, eleDropMesh, zbrBodyMesh, zbrHeadMesh, zbrLegMesh, zbrTailMesh, zbrDustMesh, grfBodyMesh, grfNeckMesh, grfLegMesh, grfLeafMesh, amfColumnMesh, amfTentacleMesh, amfFishMesh, srkBodyMesh, srkMoundMesh, srkDirtMesh, krtBodyMesh, krtStripeMesh, krtFinMesh, krtHeadMesh, krtTentacleMesh, krtInkMesh, rhnBodyMesh, rhnHeadMesh, rhnLegMesh, rhnPoolMesh, rhnBirdMesh, rhnDropMesh, dgnBodyMesh, dgnTailMesh, dgnBladeMesh, dgnPuffMesh, dgnSprayMesh, wtgBodyMesh, wtgHeadMesh, wtgLegMesh, wtgTailMesh, wtgBurrowMesh, wtgDustMesh, wvrBirdMesh, wvrWingMesh, wvrNestMesh, wvrGrassMesh, wvrFibreMesh, prfBodyMesh, prfFinMesh, prfChipMesh, prfSandMesh, scbBodyMesh, scbWingMesh, scbBallMesh, scbPatMesh, scbSpeckMesh, kkrPalmMesh, kkrBodyMesh, kkrClawMesh, kkrNutMesh, kkrHalfMesh, kkrRockMesh, kkrBitMesh, lnsBodyMesh, lnsHeadMesh, lnsJawMesh, lnsTailMesh, lncBodyMesh, lncLegMesh, gelSegMesh, gelHeadMesh, gelSpeckMesh, impBodyMesh, impNeckMesh, impLegMesh, impHornsMesh, impDustMesh, gbyGobyMesh, gbyShrimpMesh, gbyFeelerMesh, gbyBurrowMesh, gbyPileMesh, gbyBallMesh, gbyPuffMesh, gbyBubbleMesh, kloBodyMesh, kloWingMesh, kloWallMesh, kloBillMesh, kloFigMesh, hvkBodyMesh, hvkFinMesh, hvkCoverMesh, hvkPuffMesh, sktBodyMesh, sktHeadMesh, sktLegMesh, sktWingMesh, sktHopperMesh, sktDustMesh, lnfBodyMesh, lnfSpinesMesh, lnfFanMesh, lnfTailMesh, lnfPreyMesh, shkTreeMesh, shkBirdMesh, shkWingMesh, shkBeeMesh, rkbBurrowMesh, rkbBodyMesh, rkbEyeMesh, rkbClubMesh, rkbSnailMesh, rkbChipMesh, rkbFlashMesh, bbnRockMesh, bbnBodyMesh, bbnHeadMesh, bbnLimbMesh, bbnTailMesh, bbnMouthMesh, fbtBodyMesh, fbtCloakMesh, fbtWingRMesh, fbtWingLMesh, orlBodyMesh, orlHeadMesh, orlWingRMesh, orlWingLMesh, orlFishMesh, orlDropMesh, skrPatchMesh, skrBurrowMesh, skrBodyMMesh, skrBodyFMesh, skrLegsMesh, skrClawMesh, skrPincerMesh, skrPelletMesh, jcnBodyMesh, jcnWingMesh, jcnChickMesh, jcnLegMesh, jcnPadMesh, jcnFlowerMesh, spnBodyMesh, spnFinMesh, spnTailMesh, spnUrchinMesh, spnDustMesh, agmRockMesh, agmBodyMesh, agmHeadMesh, agmFlyMesh, ftnBodyMesh, ftnWingRMesh, ftnWingLMesh, ftnTailMesh, ftnChickMesh, ftnNestMesh, ftnFishMesh, ftnDropMesh, nktShrubMesh, nktMaleMesh, nktFemaleMesh, nktWingRMesh, nktWingLMesh, chsGrouperMesh, chsJawMesh, chsWrasseMesh, dkbBodyMesh, dkbQuillsMesh, dkbBurrowMesh, dkbJackalMesh, dkbLegMesh, dkbDustMesh, konBodyMesh, konFinMesh, konBladeMesh, konFryMesh, pglBodyMesh, pglBallMesh, pglTongueMesh, pglMoundMesh, pglTermiteMesh, pglBadgerMesh, pglLegMesh, trdValveMesh, trdMantleMesh, trdFishMesh, trdBubbleMesh, leoBodyMesh, leoLegMesh, leoTailMesh, leoJawMesh, leoTreeMesh, brcFishMesh, brcSardineMesh, cplBodyMesh, cplHeadMesh, cplCanopyMesh, cplFishMesh, cplRippleMesh, plhSegMesh, plhHeadMesh, plhTongueMesh, plhRocksMesh, glgBodyMesh, glgEyeMesh, glgHollowMesh, glgMothMesh, sqdBodyMesh, sqdJackMesh, sqdInkMesh, dmnBodyMesh, dmnRocksMesh, dmnEagleMesh, vrtBodyMesh, vrtRingMesh, vrtDropMesh, okpBodyMesh, okpLegMesh, okpHeadMesh, okpTongueMesh, okpLeafMesh, htcBodyMesh, htcNestMesh, htcDimpleMesh, htcTrackMesh, trkBodyMesh, trkWingMesh, molBodyMesh, molGullMesh, molWingMesh, molRingMesh, klbBodyMesh, klbTailMesh, tunBodyMesh, tunBaitMesh, tunRingMesh, tunDropMesh, klpRockMesh, klpBodyMesh, klpHornsMesh, brvBodyMesh, brvWingMesh, brvRingMesh, brvDropMesh, gypBodyMesh, gypWingMesh, slfBodyMesh, slfSailMesh, slfRingMesh, slfDropMesh, mngMoundMesh, mngBodyMesh, ghcBodyMesh, ghcBurrowMesh, ghcSandMesh, oryBodyMesh, oryBurrowMesh, oryDirtMesh, lumWaveMesh, lumGlintMesh, srvBodyMesh, srvGrassMesh, srvMouseMesh, srvBirdMesh, tngFishMesh, chtBodyMesh, chtMantleMesh, chtRockMesh, knrBundleMesh, knrSlickMesh, gzlBodyMesh, gzlNeckMesh, gzlHornsMesh, fzlFloatMesh, fzlCrestMesh, fzlTentMesh, fzlRingMesh, lvbBodyMesh, lvbWingMesh, nplBodyMesh, nplTailMesh, nplFollowMesh, nplBitMesh, csrBodyMesh, csrWingMesh, hmrBodyMesh, hmrTailMesh, hmrRingMesh, cmpBodyMesh, cmpNestMesh, cmpFigMesh, mdkBodyMesh, mdkFinMesh, kmsBodyMesh, kmsWingMesh, kmsShellMesh, krkBodyMesh, gkoBodyMesh, gkoTongueMesh, gkoFlyMesh, ltrBodyMesh, ltrHeadMesh, ltrLegsMesh, wtnBodyMesh, wtnWingMesh, wtnFishMesh, wtnTwigMesh, wtnEggMesh, egrBodyMesh, egrWingMesh, drgBodyMesh, drgWingMesh, drgStickMesh, drgGrubMesh, drmBodyMesh, oxpBodyMesh, oxpWingMesh, rfhBodyMesh, rfhNeckMesh, rfhHeadMesh, rfhLegMesh, rfhFishMesh, rfhRingMesh, otcBodyMesh, otcLegMesh, otcHeadMesh, nodBodyMesh, nodWingMesh, nodFishMesh, pgzBodyMesh, pgzWingMesh, pgzFishMesh, pgzStickMesh, pgzRingMesh, rmrBodyMesh, vrnBodyMesh, vrnHeadMesh, vrnTailMesh, vrnLegMesh, vrnTongueMesh, vrnDirtMesh, pskBirdMesh, pskFoamMesh, pskWaterMesh;
        readonly Mesh[] ostMeshes = new Mesh[2 * 4];   // step U388: the ostriches' body, neck, wing and leg, the male's then the female's
        Mesh grnBodyMesh, grnFinMesh, grnTailMesh, grnSplashMesh, grnRingMesh;   // step U389: the pilot whales, their splashes and rings
        Mesh hynBodyMesh, hynHeadMesh, hynLegMesh;   // step U390: the hyenas
        Mesh lrkBodyMesh, lrkWingMesh;   // step U391: the rainbow lorikeets
        Mesh dkdBodyMesh, dkdHeadMesh, dkdHornsMesh, dkdLegMesh;   // step U392: the dik-diks
        Mesh frbBodyMesh, frbWingRMesh, frbWingLMesh, frbFishMesh;   // step U393: the frigate robbing the tropicbirds
        Mesh trmBodyMesh, trmWingMesh; Material trmWingMat;   // step U394: the termite flight (the wings 0xf6f8ff at .85, unlit)
        Mesh npgBodyMesh, npgHeadMesh, npgWingMesh;   // step U395: the Nicobar pigeons
        Mesh srpBodyMesh, srpTailMesh, srpWingMesh, srpPreyMesh, srpThornMesh;   // step U396: the fiscal shrike and its larder
        Mesh trtBodyMesh, trtFrontMesh, trtRearMesh, trtEggMesh, trtTrackMesh, trtSandMesh, trtPatchMesh;   // step U397: the sea turtle and her nest
        Mesh baoTreeMesh, baoFlowerMesh, baoBudMesh, baoBatMesh, baoWingMesh;   // step U398: the baobab and its fruit bats
        Mesh cspBellMesh, cspArmsMesh;   // step U399: the upside-down jellyfish
        Mesh msbBodyMesh, msbTailMesh, msbWingMesh;   // step U400: the mousebirds
        Mesh kzvBodyMesh, kzvTailMesh, kzvFinMesh, kzvPuffMesh;   // step U401: the boxfish and their sand puffs
        Mesh rbkBodyMesh, rbkBandMesh, rbkHeadMesh, rbkWingMesh;   // step U402: the sandgrouse
        Mesh mnsBodyMesh, mnsFinMesh, mnsSandMesh;   // step U403: the monk seal and the sand it flicks
        Mesh rksBodyMesh, rksTailMesh, rksWingMesh;   // step U404: the lilac-breasted roller
        Mesh lngBodyMesh, lngAntMesh;   // step U405: the spiny lobsters
        Mesh xrsBodyMesh, xrsTailMesh, xrsTail2Mesh, xrsMoundMesh, xrsHoleMesh, xrsSandMesh;   // step U406: the ground squirrels
        Mesh aetBodyMesh, aetWingMesh, aetSandMesh;   // step U407: the spotted eagle ray
        Mesh hmkBodyMesh, hmkWingMesh, hmkStickMesh, hmkNestMesh;   // step U408: the hamerkop
        Mesh trbBodyMesh, trbTailMesh, trbFishMesh;   // step U409: the trumpetfish
        Mesh sngBodyMesh, sngSnoutMesh, sngTrailMesh, sngLeafMesh;   // step U410: the sengis
        Mesh gltBodyMesh, gltFishMesh, gltCastMesh;   // step U411: the sea cucumber
        Mesh qlaBodyMesh, qlaWingMesh;   // step U412: the queleas
        Mesh srgBodyMesh, srgRingMesh, srgDropMesh;   // step U413: the needlefish, their splash rings and droplets
        Material srgRingMat;   // step U413: the rings (0xf2fbff at .75, see-through Lambert)
        Mesh kduBodyMesh, kduHeadMesh, kduTailMesh, kduLegMesh, kduShrubMesh, kduHornMesh;   // step U414: the kudu and their shrubs
        readonly Matrix4x4[] kduBM = new Matrix4x4[Kudu.NA], kduHM = new Matrix4x4[Kudu.NA], kduTM = new Matrix4x4[Kudu.NA], kduLM = new Matrix4x4[Kudu.NA * 4],
            kduFM = new Matrix4x4[Kudu.NA], kduHrM = new Matrix4x4[1];   // step U414
        Mesh aplBodyMesh, aplWingMesh, aplAlgaMesh, aplFishMesh, aplInkMesh;   // step U415: the sea hare, its flaps, the algae tufts, the wrasse and the ink
        Material aplInkMat;   // step U415: the ink (0x7a2aa8 at .6, see-through Lambert)
        readonly Matrix4x4[] aplBM = new Matrix4x4[1], aplWM = new Matrix4x4[2], aplGM = new Matrix4x4[SeaHare.NG], aplFM = new Matrix4x4[1],
            aplIM = new Matrix4x4[SeaHare.NI];   // step U415
        Mesh lcnBodyMesh, lcnHeadMesh, lcnTailMesh, lcnLegMesh;   // step U416: the wild dogs
        readonly Matrix4x4[] lcnBM = new Matrix4x4[WildDogs.ND], lcnHM = new Matrix4x4[WildDogs.ND], lcnTM = new Matrix4x4[WildDogs.ND],
            lcnLM = new Matrix4x4[WildDogs.ND * 4];   // step U416
        Mesh clfBodyMesh, clfTailMesh;   // step U417: the calf
        readonly Matrix4x4[] clfBM = new Matrix4x4[1], clfTM = new Matrix4x4[1];   // step U417
        Mesh bclBodyMesh, bclWingLMesh, bclWingRMesh;   // step U418: the seabird colony
        readonly Matrix4x4[] bclBM = new Matrix4x4[SeabirdColony.N], bclLM = new Matrix4x4[SeabirdColony.N], bclRM = new Matrix4x4[SeabirdColony.N];
        readonly Vector4[] bclC = new Vector4[SeabirdColony.N]; MaterialPropertyBlock bclProps;   // step U418: white or dark
        Mesh derBodyMesh, derHeadMesh, derAntMesh;   // step U419: the red deer
        readonly Matrix4x4[] derBM = new Matrix4x4[RedDeer.N], derHM = new Matrix4x4[RedDeer.N], derAM = new Matrix4x4[1];
        readonly Vector4[] derC = new Vector4[RedDeer.N], derAC = { new Vector4(1, 1, 1, 1) };
        MaterialPropertyBlock derProps, derAProps;   // step U419: each deer's tint; the antlers white
        Mesh apbMesh; readonly Matrix4x4[] apbM = new Matrix4x4[ApiaryBees.N];   // step U420: the apiary's bees
        Mesh bkRoofMesh, bkFigMesh, bkArmMesh, bkGloveMesh, bkSmokerMesh, bkFrameMesh, bkPuffMesh;   // step U421: the beekeeper
        readonly Matrix4x4[] bkRM = new Matrix4x4[6], bkPM = new Matrix4x4[Beekeeper.PN], bkFM = new Matrix4x4[1], bkAM = new Matrix4x4[2], bkGM = new Matrix4x4[2],
            bkSM = new Matrix4x4[1], bkFrM = new Matrix4x4[1];
        Material bkPuffMat;   // step U421: the smoke (0xe4e4de at .6, see-through Lambert)
        Mesh orTelMesh, orFigMesh, orArmMesh, orHandMesh;   // step U422: the bird watcher
        Mesh frtFishMesh, frtDropMesh; Material frtDropMat;   // step U423: the trout and their splash drops (unlit 0xf2fbff)
        Mesh drkRingMesh; Material drkRingMat;   // step U424: the rings at the drinking deer's muzzles (0xf4fbff at .55, see-through)
        Mesh rdnWoodMesh, rdnStoneMesh, rdnBubMesh, rdnPoolMesh; Material rdnPoolMat, rdnBubMat;   // step U425: the spring (its pool streaked like the brook at .92; rings 0xf4fbff at .6)
        readonly Matrix4x4[] rdnSM = new Matrix4x4[BrookSpring.STONES], rdnWM = new Matrix4x4[1];
        Mesh gslMesh; readonly Matrix4x4[] gslM = new Matrix4x4[GreySeals.N]; readonly Vector4[] gslC = new Vector4[GreySeals.N];   // step U426: the grey seals
        MaterialPropertyBlock gslProps;   // step U426: each seal's tint by its place
        Mesh skuBodyMesh, skuWingMesh, skuFishMesh; readonly Matrix4x4[] skuBM = new Matrix4x4[2], skuWM = new Matrix4x4[4], skuFM = new Matrix4x4[1];   // step U427: the skua and the gull
        MaterialPropertyBlock skuBProps, skuB1Props, skuWProps, skuW1Props;   // step U427: both birds, or the skua alone
        Mesh gntBodyMesh, gntWingMesh, gntSplashMesh; Material gntSplMat; readonly Matrix4x4[] gntBM = new Matrix4x4[Gannets.N], gntWM = new Matrix4x4[Gannets.N * 2];   // step U428: the gannets and their splash columns (0xf3f8fa at .85)
        Mesh eidDuckMesh, eidDrakeMesh, eidKidMesh; readonly Matrix4x4[] eidFM = new Matrix4x4[Eiders.NF], eidDM = new Matrix4x4[Eiders.ND], eidKM = new Matrix4x4[Eiders.NK];   // step U429: the eiders (ducks, drakes, ducklings)
        Mesh krnFatherMesh, krnChickMesh, krnWingMesh; readonly Matrix4x4[] krnWM = new Matrix4x4[2];   // step U430: the guillemot chick, its wings and its father
        Mesh filBodyMesh, filHeadMesh, filEyesMesh, filThroatMesh, filWingMesh; readonly Matrix4x4[] filWM = new Matrix4x4[2];   // step U432: the eagle owl (its eyes unlit)
        Mesh klnBodyMesh, klnStoneMesh; readonly Matrix4x4[] klnBM = new Matrix4x4[SeaOtters.N];   // step U435: the sea otters and the stone with its shell
        Mesh mflBodyMesh, mflHeadMesh, mflHornMesh, mflDustMesh; Material mflDustMat;   // step U436: the mouflons and the dust of their clash (0xd9cbab at .55)
        readonly Matrix4x4[] mflBM = new Matrix4x4[Mouflons.N], mflHM = new Matrix4x4[Mouflons.N], mflRM = new Matrix4x4[2], mflDM = new Matrix4x4[Mouflons.DUST];
        Mesh prgBodyMesh, prgWingMesh, prgPreyMesh; readonly Matrix4x4[] prgBM = new Matrix4x4[2], prgWM = new Matrix4x4[4];   // step U437: the peregrines and their prey
        Mesh pkaBodyMesh, pkaTuftMesh, pkaHayMesh; readonly Matrix4x4[] pkaBM = new Matrix4x4[Pikas.N], pkaTM = new Matrix4x4[Pikas.N];   // step U438: the pikas, their tufts and the hay
        Mesh odpStoneMesh, olpBodyMesh, olpLegsMesh, olpWingMesh, olpLarvaMesh, olpDropMesh, olpRingMesh; Material olpRingMat;   // step U439: the dipper, its stones, drops and rings (0xf4fbff at .6)
        readonly Matrix4x4[] odpSM = new Matrix4x4[Dipper.STONES];
        Mesh ygBodyMesh, ygTailMesh; readonly Matrix4x4[] ygBM = new Matrix4x4[Lambs.MAX], ygTM = new Matrix4x4[Lambs.MAX];   // step U440: the lambs and their tails
        Mesh nhHenMesh, nhChickMesh; readonly Matrix4x4[] nhCM = new Matrix4x4[TerraMir.Core.Brood.N];   // step U441: the brood hen and her chicks (Core.Brood: HenView has a Brood() of its own, the owlets)
        Mesh ahMoundMesh, ahAntMesh, ahNeedleMesh; readonly Matrix4x4[] ahMM = new Matrix4x4[Anthills.MAX], ahAM = new Matrix4x4[Anthills.ANTS], ahNM = new Matrix4x4[Anthills.ANTS];   // step U442: the anthills, ants and needles
        Mesh sprMistMesh, sprRingMesh; Material sprMistMat, sprRingMat; static readonly int SprOpacityId = Shader.PropertyToID("_Opacity");   // step U431: the spray's mist (0xf4fbff at .28) and its rainbow
        readonly Matrix4x4[] frtFM = new Matrix4x4[Trout.FISH];
        readonly Matrix4x4[] orTM = new Matrix4x4[1], orFM = new Matrix4x4[1], orAM = new Matrix4x4[2], orHM = new Matrix4x4[2];
        readonly Matrix4x4[] srgBM = new Matrix4x4[Needlefish.NF], srgRM = new Matrix4x4[Needlefish.NR], srgDM = new Matrix4x4[Needlefish.ND];   // step U413
        readonly Matrix4x4[] qlaBM = new Matrix4x4[Queleas.NB], qlaWM = new Matrix4x4[Queleas.NB * 2];   // step U412
        Material grnSprayMat, grnRingMat;   // step U389: the splashes (0xf4fbfc at .85, see-through Lambert) and rings (0xf0fafc at .6, unlit)
        readonly Matrix4x4[] grnSM = new Matrix4x4[PilotWhales.NS];   // step U389
        readonly Matrix4x4[] kvrCatM = new Matrix4x4[1], kvrTailM = new Matrix4x4[1];   // step U204: the hunting cat, in its coat
        readonly Vector4[] kvrCatC = new Vector4[1];
        readonly Matrix4x4[] kdrCatM = new Matrix4x4[1], kdrTailM = new Matrix4x4[1];   // step U219: the cat up a tree, grey
        readonly Matrix4x4[] bsgM = new Matrix4x4[3];   // step U226: the squirrel's mushrooms
        readonly Matrix4x4[] mdzBM = new Matrix4x4[7], mdzAM = new Matrix4x4[7];   // step U228: the jellyfish
        readonly Matrix4x4[] tphAM = new Matrix4x4[220], tphGM = new Matrix4x4[320];   // step U229: the poplar fluff
        Material tphAirMat, tphGroundMat;
        Material kzMothMat;   // step U231: the nightjar's pale moth, unlit
        Material sdpFoamMat;  // step U235: the sandpipers' wave foam, white at .6, unlit
        Material zhWingMat;   // step U241: the cockchafers' wings, 0xe6e2ee at .5, unlit
        Material vypRingMat;  // step U243: the bittern's ripple ring, white, fading
        Material gfDownMat;   // step U246: the thistle down, unlit, off-white
        Material dewBeadMat, dewGlintMat;   // step U247: the dew's beads (0xe6f6ff at .9) and glints (white at .95), unlit
        readonly Matrix4x4[] dewBM = new Matrix4x4[Dew.N], dewGM = new Matrix4x4[Dew.N / 2];
        Material grdMat;   // step U248: the sun shower's streaks, warm white at .78, unlit
        Material prbDropMat;   // step U252: the surf's drops, white, unlit
        Material mntDropMat;   // step U253: the mantas' splash drops, white, unlit
        Material[] cshMats; Mesh cshQuad;   // step U249: the cloud shadows (TerraMir/Shade, one alpha map each), a flat unit quad
        readonly Matrix4x4[] grdM = new Matrix4x4[SunShower.N];
        readonly Matrix4x4[] mntDM = new Matrix4x4[Mantas.MAX_DROPS];   // step U253
        readonly Matrix4x4[] lrbDM = new Matrix4x4[FlyingFish.MAX_DROPS];   // step U254
        Material mzvMat;   // step U255: the starfish and the anemones, each in its own colour (SmoothTint on flat normals)
        readonly Mesh[] krlMeshes = new Mesh[3];   // step U290: the branching, brain and fan corals
        Material btoPuffMat, vlkGlowMat;   // steps U285, U289: the dolphins' spray and the crater's glow (Blob, see-through)
        Material tklSteamMat, tklBubbleMat;   // step U291: the spring's steam (white at .3) and bubbles (0xeafffc), unlit
        Material lvrGlowMat, lvrSparkMat;     // step U293: the brook's glowing core (Halo, a colour and opacity each) and its sparks (0xffd27a), unlit
        Material chmPupilMat, chmTongueMat;   // step U294: the chameleon's pupils (0x141414) and tongue (0xf27a9a), unlit
        Material aklWakeMat;   // step U295: the shark's wake, white at .55, unlit
        ResidentScene.Light flash972; Material vlmSegMat, vlmFlashMat;   // step U296: the lightning's strokes (0xeadcff, unlit) and its flash (0xcbb8ff, see-through, over everything)
        readonly Matrix4x4[] vlmM = new Matrix4x4[HillLightning.N]; MaterialPropertyBlock vlmProps;   // step U296
        Material glmGlowMat, glmRingMat, glmSporeMat;   // step U297: the mushrooms' glowing shells and ground glows (0x7dffd2, an opacity each frame) and spores (0xa8ffe4 at .8), unlit
        readonly Matrix4x4[] glmM = new Matrix4x4[GlowMushrooms.N], glmRM = new Matrix4x4[GlowMushrooms.NR], glmDM = new Matrix4x4[GlowMushrooms.ND];   // step U297
        Material bgmDropMat; readonly Matrix4x4[] bgmDM = new Matrix4x4[Hippo.ND];   // step U299: the hippo's drops and bubbles (0xf2fbff at .85), unlit
        readonly Matrix4x4[] mrnNM = new Matrix4x4[MorayEel.NN]; readonly Vector4[] mrnNC = new Vector4[MorayEel.NN]; MaterialPropertyBlock mrnProps;   // step U300: the moray's neck balls, each in its olive
        readonly Matrix4x4[] eleKM = new Matrix4x4[14], eleDM = new Matrix4x4[Elephants.ND];   // step U301: the elephants' trunk balls and drops
        readonly Matrix4x4[] zbrBM = new Matrix4x4[Zebras.NZ], zbrHM = new Matrix4x4[Zebras.NZ], zbrTM = new Matrix4x4[Zebras.NZ], zbrLM = new Matrix4x4[Zebras.NZ * 4], zbrDM = new Matrix4x4[Zebras.ND];   // step U302: the zebras
        readonly Matrix4x4[] grfLM = new Matrix4x4[8], grfFM = new Matrix4x4[Giraffes.NL];   // step U303: the giraffes' legs and leaves
        readonly Matrix4x4[] amfTM = new Matrix4x4[ClownFish.NT], amfFM = new Matrix4x4[2];   // step U304: the anemone's tentacles and the clownfish
        readonly Matrix4x4[] srkKM = new Matrix4x4[Meerkats.NK], srkMM = new Matrix4x4[2], srkDM = new Matrix4x4[Meerkats.ND];   // step U305: the meerkats, their mounds and the dirt
        MaterialPropertyBlock chmProps;   // step U294: the chameleon's colour
        // step U306: the cuttlefish's stripes, fin flaps, tentacles and ink puffs, the stripes' and flaps' colours, and its colours to draw with
        readonly Matrix4x4[] krtSM = new Matrix4x4[Cuttlefish.NS], krtFM = new Matrix4x4[Cuttlefish.NF], krtTM = new Matrix4x4[2], krtIM = new Matrix4x4[Cuttlefish.NI];
        readonly Vector4[] krtSC = new Vector4[Cuttlefish.NS], krtFC = new Vector4[Cuttlefish.NF];
        MaterialPropertyBlock krtProps, krtSProps, krtFProps;
        // step U307: the rhino's legs, oxpeckers and mud drops, the legs' tint, and the tint to draw with
        readonly Matrix4x4[] rhnLM = new Matrix4x4[4], rhnYM = new Matrix4x4[2], rhnDM = new Matrix4x4[Rhino.ND];
        readonly Vector4[] rhnLC = new Vector4[4];
        MaterialPropertyBlock rhnProps, rhnLProps;
        readonly Matrix4x4[] dgnGM = new Matrix4x4[Dugong.NG], dgnPM = new Matrix4x4[Dugong.NP], dgnSM = new Matrix4x4[Dugong.NS];   // step U308: the dugong's seagrass, sand puffs and spray
        readonly Matrix4x4[] wtgBM = new Matrix4x4[4], wtgHM = new Matrix4x4[4], wtgTM = new Matrix4x4[4], wtgLM = new Matrix4x4[16], wtgDM = new Matrix4x4[Warthogs.ND];   // step U309: the warthogs
        readonly Matrix4x4[] wvrBM = new Matrix4x4[4], wvrWM = new Matrix4x4[8], wvrNM = new Matrix4x4[Weavers.NN], wvrFM = new Matrix4x4[Weavers.NF];   // step U310: the weaver birds
        readonly Vector4[] wvrBC = new Vector4[4], wvrWC = new Vector4[8];
        readonly Matrix4x4[] prfBM = new Matrix4x4[2], prfFM = new Matrix4x4[2], prfCM = new Matrix4x4[Parrotfish.NC], prfSM = new Matrix4x4[Parrotfish.NS];   // step U311: the parrotfish
        readonly Matrix4x4[] scbWM = new Matrix4x4[2], scbDM = new Matrix4x4[Scarab.ND];   // step U312: the dung beetle
        readonly Matrix4x4[] kkrCM = new Matrix4x4[2], kkrNM = new Matrix4x4[4], kkrHM = new Matrix4x4[2], kkrDM = new Matrix4x4[CoconutCrab.ND];   // step U313: the coconut crab
        readonly Vector4[] kkrDC = new Vector4[CoconutCrab.ND];
        readonly Matrix4x4[] lncBM = new Matrix4x4[2], lncLM = new Matrix4x4[8];   // step U314: the lioness's cubs and their legs
        readonly Matrix4x4[] gelSM = new Matrix4x4[GardenEels.N * 6], gelHM = new Matrix4x4[GardenEels.N], gelKM = new Matrix4x4[GardenEels.NK];   // step U315: the garden eels
        readonly Vector4[] gelSC = new Vector4[GardenEels.N * 6], gelHC = new Vector4[GardenEels.N];
        readonly Matrix4x4[] impBM = new Matrix4x4[Impalas.NA], impNM = new Matrix4x4[Impalas.NA], impLM = new Matrix4x4[Impalas.NA * 4], impDM = new Matrix4x4[Impalas.ND];   // step U316: the impalas
        MaterialPropertyBlock gelSProps, gelHProps;
        readonly Matrix4x4[] gbyDM = new Matrix4x4[GobyShrimp.ND]; Material gbyBubbleMat; MaterialPropertyBlock gbyProps;   // step U317: the goby and shrimp's puffs and flash bubble (white, see-through)
        readonly Matrix4x4[] kloWM = new Matrix4x4[2], kloFM = new Matrix4x4[Hornbill.NF + 1];   // step U318: the hornbill's wings and figs
        readonly Matrix4x4[] hvkBM = new Matrix4x4[2], hvkFM = new Matrix4x4[4], hvkCM = new Matrix4x4[2], hvkDM = new Matrix4x4[Stingrays.ND];   // step U319: the stingrays
        readonly Matrix4x4[] sktLM = new Matrix4x4[2], sktWM = new Matrix4x4[2], sktDM = new Matrix4x4[SecretaryBird.ND];   // step U320: the secretary bird's legs, wings and dust
        readonly Matrix4x4[] lnfFM = new Matrix4x4[2];   // step U321: the lionfish's fans
        readonly Matrix4x4[] shkBM = new Matrix4x4[BeeEaters.NB], shkWM = new Matrix4x4[BeeEaters.NB * 2], shkYM = new Matrix4x4[BeeEaters.NY];   // step U322: the bee-eaters and bees
        readonly Matrix4x4[] rkbEM = new Matrix4x4[2], rkbCM = new Matrix4x4[2], rkbKM = new Matrix4x4[MantisShrimp.NK]; Material rkbFlashMat; MaterialPropertyBlock rkbProps;   // step U323: the mantis shrimp's eyes, clubs, shell chips and flash (white, see-through)
        readonly Matrix4x4[] bbnBM = new Matrix4x4[Baboons.N], bbnHM = new Matrix4x4[Baboons.N], bbnLM = new Matrix4x4[Baboons.N * 4], bbnTM = new Matrix4x4[Baboons.N], bbnSM = new Matrix4x4[Baboons.N * 2]; Mesh bbnSquatMesh;   // step U324: the baboons
        readonly Matrix4x4[] fbtBM = new Matrix4x4[FlyingFoxes.N], fbtCM = new Matrix4x4[FlyingFoxes.N], fbtRM = new Matrix4x4[FlyingFoxes.N], fbtLM = new Matrix4x4[FlyingFoxes.N];   // step U325: the flying foxes
        readonly Matrix4x4[] orlDM = new Matrix4x4[FishEagle.ND];   // step U326: the fish eagle's splash (the hippo's drop material: 0xf2fbff at .85, unlit)
        readonly Matrix4x4[] skrHM = new Matrix4x4[FiddlerCrabs.NB], skrMM = new Matrix4x4[FiddlerCrabs.NB], skrFM = new Matrix4x4[FiddlerCrabs.NB], skrLM = new Matrix4x4[FiddlerCrabs.NB], skrCM = new Matrix4x4[FiddlerCrabs.NB], skrKM = new Matrix4x4[FiddlerCrabs.NB * 2], skrDM = new Matrix4x4[FiddlerCrabs.ND];   // step U327: the fiddler crabs
        readonly Matrix4x4[] jcnPM = new Matrix4x4[Jacanas.NP], jcnFM = new Matrix4x4[Jacanas.NF], jcnCM = new Matrix4x4[2], jcnLM = new Matrix4x4[6], jcnWM = new Matrix4x4[2];   // step U328: the jacanas
        Material spnDustMat; readonly Matrix4x4[] spnDM = new Matrix4x4[Triggerfish.ND];   // step U329: the triggerfish's sand puffs (0xe8dcc0 at .7), unlit
        MaterialPropertyBlock agmProps;   // step U330: each agama's body and head colour
        Material ftnDropMat; readonly Matrix4x4[] ftnDM = new Matrix4x4[Tropicbirds.ND];   // step U331: the tropicbird's splash (0xf4fbff at .8), unlit
        MaterialPropertyBlock nktProps;   // step U332: the sunbirds' wing colours
        MaterialPropertyBlock konProps;   // step U335: each seahorse's colour
        MaterialPropertyBlock plhProps;   // step U341: the sea krait's bands
        Material glgEyeMat, glgMothMat; MaterialPropertyBlock glgProps;   // step U342: the galago's eyes (unlit, their colour set as the evening grows) and moths (unlit)
        Material sqdInkMat; MaterialPropertyBlock sqdProps;   // step U343: the squid's ink (0x1c1624 at .72, see-through) and tints
        Material molRingMat;   // step U349: the sunfish's splash rings (0xf4fbff at .7, see-through)
        Material rfhRingMat;   // step U381: the reef heron's splash rings (0xf4fbff at .65, see-through)
        Material fzlRingMat;   // step U365: the man o' war's rings (0xf4fbff at .7, see-through)
        readonly Matrix4x4[] fzlFM = new Matrix4x4[ManOWars.N], fzlTM = new Matrix4x4[ManOWars.N];
        readonly Matrix4x4[] lvbBM = new Matrix4x4[Lovebirds.N], lvbWM = new Matrix4x4[Lovebirds.N * 2];   // step U366
        Material nplBitMat; readonly Matrix4x4[] nplFM = new Matrix4x4[3], nplDM = new Matrix4x4[HumpheadWrasse.NB];   // step U367: the wrasse's urchin bits (unlit, a colour each)
        readonly Vector4[] nplDC = new Vector4[HumpheadWrasse.NB]; MaterialPropertyBlock nplDProps;
        readonly Matrix4x4[] csrBM = new Matrix4x4[Guineafowl.N], csrWM = new Matrix4x4[4];   // step U368
        readonly Matrix4x4[] hmrBM = new Matrix4x4[HammerheadSharks.N], hmrTM = new Matrix4x4[HammerheadSharks.N];   // step U369
        readonly Matrix4x4[] cmpBM = new Matrix4x4[3];   // step U370
        readonly Matrix4x4[] mdkBM = new Matrix4x4[Mudskippers.N], mdkDM = new Matrix4x4[2];   // step U371
        readonly Matrix4x4[] kmsBM = new Matrix4x4[Turnstones.N], kmsWM = new Matrix4x4[2 * Turnstones.N], kmsSM = new Matrix4x4[Turnstones.NS];   // step U372
        readonly Matrix4x4[] gkoBM = new Matrix4x4[2], gkoTM = new Matrix4x4[2];   // step U374
        readonly Matrix4x4[] wtnBM = new Matrix4x4[2], wtnWM = new Matrix4x4[4];   // step U376
        readonly Matrix4x4[] egrBM = new Matrix4x4[CattleEgrets.N], egrWM = new Matrix4x4[2 * CattleEgrets.N];   // step U377
        readonly Matrix4x4[] oxpBM = new Matrix4x4[Oxpeckers.N], oxpWM = new Matrix4x4[2 * Oxpeckers.N];   // step U380
        readonly Matrix4x4[] otcBM = new Matrix4x4[BatEaredFoxes.N], otcHM = new Matrix4x4[BatEaredFoxes.N], otcLM = new Matrix4x4[4 * BatEaredFoxes.N];   // step U382
        readonly Matrix4x4[] nodBM = new Matrix4x4[BrownNoddies.N], nodWM = new Matrix4x4[2 * BrownNoddies.N], nodFM = new Matrix4x4[BrownNoddies.N];   // step U383
        readonly Matrix4x4[] rmrBM = new Matrix4x4[Remoras.N];   // step U385
        readonly Matrix4x4[] vrnLM = new Matrix4x4[4], vrnDM = new Matrix4x4[NileMonitor.ND];   // step U386
        readonly Matrix4x4[] pskBM = new Matrix4x4[Sanderlings.N], pskFM = new Matrix4x4[Sanderlings.NF], pskWM = new Matrix4x4[2 * Sanderlings.NF];   // step U387
        LapView[] lumLap; readonly double[][] lumLine = Places(GlowingSurf.LINE); static double[][] Places(int n) { var r = new double[n][]; for (int k = 0; k < n; k++) r[k] = new double[2]; return r; }      // step U765: the atoll's glowing waves
        LapView sdpLap, pskLap, seaLap; readonly double[][] lapAt = Laps0();      // step U761: the lapping waves of the sandpipers and the sanderlings
        static double[][] Laps0() { var r = new double[32][]; for (int k = 0; k < r.Length; k++) r[k] = new double[2]; return r; }
        double Shore(double x, double z) => System.Math.Max(LandShape.WATER, View.Land.Underfoot(x, z));
        Material pskWaterMat;   // step U387: the sanderlings' sheet of water (0xc4ecee at .55, see-through)
        Material slfRingMat, slfDropMat;   // step U355: the sailfish's splash rings (0xf4fbff at .75, see-through) and drops (unlit)
        Material lumMat; readonly Matrix4x4[] lumWM = new Matrix4x4[GlowingSurf.NW], lumGM = new Matrix4x4[GlowingSurf.NG];   // step U359: the glowing surf's waves and glints
        readonly Vector4[] lumWC = new Vector4[GlowingSurf.NW], lumGC = new Vector4[GlowingSurf.NG]; MaterialPropertyBlock lumWProps, lumGProps;
        Material brvRingMat, brvDropMat;   // step U353: the shearwaters' splash rings (0xf4fbff at .75, see-through) and drops (unlit)
        Material tunRingMat, tunDropMat;   // step U351: the tuna boil's splash rings (0xf4fbff at .75, see-through) and drops (unlit)
        Material vrtRingMat, vrtDropMat;   // step U345: the spinner dolphins' splash rings (0xf4fbff at .8, see-through) and drops (unlit)
        MaterialPropertyBlock kkrDProps;
        MaterialPropertyBlock wvrBProps, wvrWProps;
        readonly Matrix4x4[] mzvSM = new Matrix4x4[Starfish.NS], mzvAM = new Matrix4x4[Starfish.NA];
        readonly Vector4[] mzvSC = new Vector4[Starfish.NS], mzvAC = new Vector4[Starfish.NA];
        readonly Matrix4x4[] cpbBM = new Matrix4x4[Capybaras.N], cpbHM = new Matrix4x4[Capybaras.N];   // step U257
        readonly Matrix4x4[] drfM = new Matrix4x4[Bustards.N];   // step U258
        readonly Matrix4x4[] rhaCM = new Matrix4x4[Rheas.N], rhaLM = new Matrix4x4[2];   // step U259
        readonly Matrix4x4[] osmBM = new Matrix4x4[1], osmAM = new Matrix4x4[Octopus.ARMS], osmIM = new Matrix4x4[Octopus.NI];   // step U260: the octopus, tinted like the starfish
        readonly Vector4[] osmBC = new Vector4[1], osmAC = new Vector4[Octopus.ARMS];
        MaterialPropertyBlock osmBProps, osmAProps;
        Mesh brookMesh; Material brookMat, brookFoamMat; int brookMeshV = -1;   // step U261: the brook's ribbon (laid out again with the brook) and foam
        readonly Matrix4x4[] brookFM = new Matrix4x4[Brook.FN];
        readonly Matrix4x4[] geyRM = new Matrix4x4[1], geyCM = new Matrix4x4[Geyser.NC], geyDM = new Matrix4x4[Geyser.ND], geySM = new Matrix4x4[Geyser.NS];   // step U262
        readonly Vector4[] geyCC = new Vector4[Geyser.NC];
        MaterialPropertyBlock geyCProps;
        readonly Matrix4x4[] kvlM = new Matrix4x4[FeatherGrass.N];   // step U263: the feather grass, silver where a gust passes
        readonly Vector4[] kvlC = new Vector4[FeatherGrass.N];
        MaterialPropertyBlock kvlProps;
        readonly Matrix4x4[] ttsLM = new Matrix4x4[4];   // step U264: the tortoise's legs
        readonly Matrix4x4[] iguM = new Matrix4x4[Iguanas.N], iguDM = new Matrix4x4[Iguanas.ND];   // step U265
        readonly Matrix4x4[] pngM = new Matrix4x4[Penguins.N], pngFM = new Matrix4x4[Penguins.N * 2], pngDM = new Matrix4x4[Penguins.ND];   // step U266
        readonly Matrix4x4[] ccdAM = new Matrix4x4[1], ccdWM = new Matrix4x4[2];   // step U267: the cicada, a colour per instance
        readonly Vector4[] ccdAC = new Vector4[1], ccdWC = new Vector4[2];
        MaterialPropertyBlock ccdAProps, ccdWProps;
        readonly Matrix4x4[] kasM = new Matrix4x4[Orcas.N], kasFM = new Matrix4x4[Orcas.N], kasSM = new Matrix4x4[Orcas.N];   // step U268: the orcas
        Material kasSpoutMat;
        Material ktSpoutMat; Color ktSpoutC;   // step U520: the whale's spout, its opacity set each frame
        Material hkShadowMat;   // step U521: the hawk's shadow, its opacity set each frame
        readonly Matrix4x4[] hkFM = new Matrix4x4[Hawk.FEATHERS];
        Mesh kztBodyMesh, kztHeadMesh; readonly MaterialPropertyBlock[] kztProps = new MaterialPropertyBlock[2];   // step U527: the goat kids (the pens' goat meshes)
        Mesh glhBodyMesh, glhHeadMesh, glhTailMesh, glhWingMesh;   // step U529: the capercaillie lek
        Mesh hbUpMesh, hbPawMesh; MaterialPropertyBlock hbProps;   // step U530: the boxing hares (running ones: the hare mesh)
        readonly Matrix4x4[] hbRunM = new Matrix4x4[2], hbUpM = new Matrix4x4[2], hbPawM = new Matrix4x4[4];
        Mesh ttMaleMesh, ttHenMesh, ttWingMMesh, ttWingFMesh;   // step U531: the black grouse lek
        Mesh jyBodyMesh, jyWingMesh, jyAcornMesh, jyLeafMesh;   // step U532: the jay caching acorns
        Mesh ffBodyMesh, ffWingMesh;   // step U533: the fieldfares
        Mesh grBodyMesh, grWingMesh, grTwigMesh, grNestMesh;   // step U534: the rooks
        Mesh wfBodyMesh, wfHeadMesh;   // step U535: the wolf on a hill
        Mesh klSeedMesh;   // step U537: maple seeds
        Mesh galBodyMesh, galWingLMesh, galWingRMesh;   // step U539: jackdaws on a chimney
        Mesh glsSpeckMesh, glsHaloMesh; Material glsSpeckMat, glsHaloMat;   // step U540: the glowing sea
        readonly Matrix4x4[] glsMM = new Matrix4x4[GlowSea.N], glsHM = new Matrix4x4[GlowSea.N];
        Mesh blBalloonMesh, blFlameMesh; Material blFlameMat;   // step U543: the hot-air balloon
        Mesh sbHullMesh, sbSailMesh;   // step U544: the sailing boat
        Mesh pltRaftMesh, pltManMesh, pltPoleMesh;   // step U546: the log raft
        Mesh rgtBoatMesh, rgtStripeMesh, rgtRowerMesh, rgtOarMesh; readonly MaterialPropertyBlock[] rgtProps = new MaterialPropertyBlock[2];   // step U547: the rowing race
        Mesh sceneDisc, sceneShine; MaterialPropertyBlock sceneGlow; Material sceneSheetMat, sceneFlutterMat, sceneOverMat;   // step U565: the scenes' glows; U566: their sheets; U582: their pictures
        Mesh wishMark;
        internal void Own(string name, Mesh m) { m.name = name; sceneMesh[name] = m; } internal Mesh SceneMesh(string name) => sceneMesh.TryGetValue(name, out var m) ? m : null; readonly Dictionary<string, Mesh> sceneMesh = new Dictionary<string, Mesh>(); readonly Matrix4x4[] sceneM = new Matrix4x4[256]; readonly Vector4[] sceneC = new Vector4[256]; MaterialPropertyBlock sceneTints, sceneTint, scenePicture;   // step U556 and on: the resident scenes' props
        readonly Dictionary<ResidentScene.Part, Material> sceneMat = new Dictionary<ResidentScene.Part, Material>();
        Mesh trpRopeMesh, trpBandMesh, trpPoleMesh;   // step U555: the tightrope
        Mesh lvCanMesh, lvDropMesh, lvGlintMesh; Material lvDropMat;   // step U554: the can, its drops (0xc4e8ff at .85, unlit) and the glints (white, unlit)
        readonly Matrix4x4[] lvBed = new Matrix4x4[Bedplay.DROPS]; readonly Matrix4x4[] lvDM = new Matrix4x4[TerraMir.Core.BedWatering.ND], lvGM = new Matrix4x4[TerraMir.Core.BedWatering.NG];
        Mesh gmkClothMesh, gmkRopeMesh;   // step U553: the hammock between two trees
        Mesh grbStumpMesh, grbRackMesh, grbMushMesh, grbLineMesh, grbNeedleMesh;   // step U552: drying mushrooms
        Mesh hlStoneMesh; readonly Matrix4x4[] hlM = new Matrix4x4[TerraMir.Core.Hail.N];   // step U550: hailstones
        readonly Mesh[] bzrMeshes = new Mesh[3];   // step U548: the market day's stalls (pies, toys, honey)
        Mesh vxBitMesh; MaterialPropertyBlock vxProps; readonly Matrix4x4[] vxM = new Matrix4x4[Whirlwind.N]; readonly Vector4[] vxC = new Vector4[Whirlwind.N];   // step U538: the whirlwind
        Mesh kknChickMesh, kknGapeMesh, kknWingMesh, kknFoodMesh;   // step U528: the cuckoo chick (the warbler is the hunting sparrow's mesh)
        Mesh kryCrowMesh, kryWingMesh, kryCheeseMesh;   // step U526: the crow and the fox (the fox mesh is the fox's own)
        Mesh lsyVixenMesh, lsyCubMesh, lsyDenMesh, lsyMouseMesh;   // step U525: the fox cubs at their den
        readonly Matrix4x4[] lsyCM = new Matrix4x4[4];
        readonly Matrix4x4[] pgfBM = new Matrix4x4[FarmPigs.N + 1], pgfDM = new Matrix4x4[FarmPigs.DROPS];   // step U522
        readonly Vector4[] pgfC = new Vector4[FarmPigs.N + 1];
        MaterialPropertyBlock pgfProps;
        Material cndShadowMat;   // step U271: the condors' shadows, black at .16
        Material hmbWingMat;     // step U272: the hummingbirds' wing blurs, 0xdde8e4 at .38, from both sides
        readonly Matrix4x4[] wshPM = new Matrix4x4[WhaleShark.PILOTS], wshKM = new Matrix4x4[WhaleShark.SPECKS];   // step U269: the whale shark
        readonly Matrix4x4[] frgBM = new Matrix4x4[Frigatebirds.N], frgFM = new Matrix4x4[Frigatebirds.N], frgPM = new Matrix4x4[Frigatebirds.N], frgRM = new Matrix4x4[2 * Frigatebirds.N], frgLM = new Matrix4x4[2 * Frigatebirds.N];   // step U270
        readonly Matrix4x4[] cndBM = new Matrix4x4[Condors.N], cndSM = new Matrix4x4[Condors.N];   // step U271
        readonly Matrix4x4[] hmbBM = new Matrix4x4[2], hmbWM = new Matrix4x4[4];   // step U272
        readonly Matrix4x4[] armBM = new Matrix4x4[2], armLM = new Matrix4x4[2], armHM = new Matrix4x4[Armadillos.HOLES], armDM = new Matrix4x4[Armadillos.DIRT];   // step U273
        readonly Matrix4x4[] atrFM = new Matrix4x4[2], atrHM = new Matrix4x4[2], atrMM = new Matrix4x4[3], atrSM = new Matrix4x4[3], atrGM = new Matrix4x4[Anteaters.BUGS];   // step U274
        readonly Matrix4x4[] ibsBM = new Matrix4x4[Ibises.N], ibsFM = new Matrix4x4[Ibises.N], ibsNM = new Matrix4x4[Ibises.N], ibsHM = new Matrix4x4[Ibises.N], ibsWM = new Matrix4x4[2 * Ibises.N];   // step U275
        readonly Matrix4x4[] tcnBM = new Matrix4x4[Toucans.N], tcnHM = new Matrix4x4[Toucans.N], tcnWM = new Matrix4x4[2 * Toucans.N], tcnRM = new Matrix4x4[Toucans.N];   // step U276
        readonly Matrix4x4[] kpcBM = new Matrix4x4[Capuchins.N], kpcHM = new Matrix4x4[Capuchins.N], kpcAM = new Matrix4x4[2 * Capuchins.N], kpcSM = new Matrix4x4[Capuchins.N], kpcLM = new Matrix4x4[Capuchins.SHELLS];   // step U277
        readonly Matrix4x4[] tprLM = new Matrix4x4[8], tprDM = new Matrix4x4[Tapirs.DROPS];   // step U278
        readonly Matrix4x4[] nshBM = new Matrix4x4[Coatis.N], nshHM = new Matrix4x4[Coatis.N], nshTM = new Matrix4x4[Coatis.N], nshLM = new Matrix4x4[4 * Coatis.N], nshXM = new Matrix4x4[Coatis.BITS];   // step U279
        readonly Matrix4x4[] ipeFM = new Matrix4x4[GoldenTrees.FLOWERS], ipePM = new Matrix4x4[GoldenTrees.PETALS], ipeCM = new Matrix4x4[GoldenTrees.CARPET];   // step U280
        readonly Matrix4x4[] jgrLM = new Matrix4x4[4], jgrDM = new Matrix4x4[Jaguar.DROPS];   // step U281
        readonly Matrix4x4[] lctSM = new Matrix4x4[LeafcutterAnts.STRIP], lctAM = new Matrix4x4[LeafcutterAnts.ANTS], lctLM = new Matrix4x4[LeafcutterAnts.ANTS];   // step U282
        readonly Matrix4x4[] mcwBM = new Matrix4x4[Macaws.BIRDS], mcwFM = new Matrix4x4[Macaws.BIRDS], mcwRM = new Matrix4x4[Macaws.BIRDS], mcwLM = new Matrix4x4[Macaws.BIRDS], mcwCM = new Matrix4x4[Macaws.CRUMBS];   // step U283
        readonly Matrix4x4[] hwlBM = new Matrix4x4[Howlers.N], hwlHM = new Matrix4x4[Howlers.N], hwlJM = new Matrix4x4[Howlers.N], hwlTM = new Matrix4x4[Howlers.N];   // step U284
        readonly Matrix4x4[] btoBM = new Matrix4x4[2], btoPM = new Matrix4x4[RiverDolphins.PUFFS];   // step U285
        readonly Matrix4x4[] sycMM = new Matrix4x4[3], sycBM = new Matrix4x4[BurrowingOwls.N], sycHM = new Matrix4x4[BurrowingOwls.N], sycWM = new Matrix4x4[BurrowingOwls.N * 2];   // step U287
        readonly Matrix4x4[] hpyWM = new Matrix4x4[2], hpyCWM = new Matrix4x4[2];   // step U288
        readonly Matrix4x4[] vlkM = new Matrix4x4[SmokingHill.N]; readonly Vector4[] vlkC = new Vector4[SmokingHill.N]; MaterialPropertyBlock vlkProps, vlkGProps;   // step U289
        readonly Matrix4x4[] krlM = new Matrix4x4[CoralReef.MAXC], krlFM = new Matrix4x4[14]; readonly Vector4[] krlC = new Vector4[CoralReef.MAXC], krlFC = new Vector4[14]; MaterialPropertyBlock krlProps, krlFProps;   // step U290
        readonly Matrix4x4[] tklSM = new Matrix4x4[WarmSpring.N], tklBM = new Matrix4x4[7];   // step U291
        readonly Matrix4x4[] otsSM = new Matrix4x4[5], otsBM = new Matrix4x4[4], otsTM = new Matrix4x4[4]; readonly Vector4[] otsC = new Vector4[5]; MaterialPropertyBlock otsProps;   // step U292
        readonly Matrix4x4[] lvrCM = new Matrix4x4[FieryBrook.N], lvrGM = new Matrix4x4[FieryBrook.N], lvrSM = new Matrix4x4[10]; readonly Vector4[] lvrCC = new Vector4[FieryBrook.N], lvrGC = new Vector4[FieryBrook.N];
        MaterialPropertyBlock lvrCProps, lvrGProps;   // step U293
        Material ltsDropMat;   // step U256: the drop rolling on a lotus leaf, pale blue, unlit
        readonly Matrix4x4[] ltsPM = new Matrix4x4[Lotuses.C * 2], ltsCM = new Matrix4x4[Lotuses.C * 2], ltsSM = new Matrix4x4[Lotuses.C * 2 + Lotuses.H], ltsTM = new Matrix4x4[Lotuses.H * Lotuses.PET], ltsRM = new Matrix4x4[Lotuses.H];
        MaterialPropertyBlock mzvSProps, mzvAProps;
        readonly Matrix4x4[] prbDM = new Matrix4x4[Surf.MAX_DROPS], prbFM = new Matrix4x4[Surf.MAX_WAVES * Surf.PUFFS];   // step U252
        readonly Matrix4x4[] mnrBM = new Matrix4x4[Monarchs.N], mnrWM = new Matrix4x4[Monarchs.N], mnrLM = new Matrix4x4[Monarchs.N];   // step U250
        MaterialPropertyBlock vypProps;
        readonly Vector4[] kdrCatC = new Vector4[1];
        readonly Matrix4x4[] lswM = new Matrix4x4[1], lswHM = new Matrix4x4[1];   // step U206: the swimming moose, its coat
        readonly Vector4[] lswC = { new Vector4((float)MooseSwim.TINT[0], (float)MooseSwim.TINT[1], (float)MooseSwim.TINT[2], 1) };
        MaterialPropertyBlock lswProps;
        Material lswDropMat;
        readonly Matrix4x4[] kpsM = new Matrix4x4[1], kpsTM = new Matrix4x4[1];   // step U207: the swimming dog, its coat darker while wet
        readonly Vector4[] kpsC = new Vector4[1];
        MaterialPropertyBlock kpsProps;
        Material kpsDropMat;
        Material tchRainMat, tchVeilMat, tchRingMat;   // step U221: the shower's streaks, veils and rings
        Material vsmSegMat, vsmCloudMat, vsmStreakMat, vsmSprayMat, vsmRingMat;   // step U227: the waterspout
        Funnel vsmFunnel;                                      // step U743: its funnel in one piece
        readonly Matrix4x4[] vsmGM = new Matrix4x4[16], vsmKM = new Matrix4x4[40], vsmPM = new Matrix4x4[24], vsmRM = new Matrix4x4[3], vsmCM = new Matrix4x4[6];
        Material brkCrestMat, brkFoamMat; Mesh brkQuad;   // step U222: the whitecaps (pozTex quads)
        bool brkTorn;                                          // step U743: torn foam (Shaders/Froth) in place of the soft stripes
        Material pylCloudMat, pylSpeckMat;   // step U223: the pollen's puffs and specks
        Material bogHaloMat, bogGlowMat, bogCoreMat; Mesh bogDisc;   // step U224: the will-o'-the-wisps
        readonly Matrix4x4[] bogHM = new Matrix4x4[Wisps.MAX * 2], bogGM = new Matrix4x4[Wisps.MAX * 4];
        readonly Vector4[] bogHC = new Vector4[Wisps.MAX * 2], bogGC = new Vector4[Wisps.MAX * 4];
        MaterialPropertyBlock bogHProps, bogGProps, bogKProps;
        readonly Matrix4x4[] pylPM = new Matrix4x4[PinePollen.P * PinePollen.NT], pylSM = new Matrix4x4[36];
        readonly Matrix4x4[] tchSM = new Matrix4x4[PassingShower.N], tchRM = new Matrix4x4[PassingShower.RN], tchVM = new Matrix4x4[2];
        readonly Matrix4x4[] ktnM = new Matrix4x4[4], ktnTM = new Matrix4x4[4];   // step U208: the mother cat and her kittens, their coats
        readonly Vector4[] ktnC = new Vector4[4];
        MaterialPropertyBlock ktnProps;
        MaterialPropertyBlock kvrProps;
        MaterialPropertyBlock kdrProps;
        readonly Mesh[] pdWingMesh = new Mesh[Puddling.COUNT];   // step U200: one wing per butterfly's colour
        readonly Matrix4x4[] batM = new Matrix4x4[Bats.N];
        readonly Matrix4x4[] hogM = new Matrix4x4[Hogs.N], hogAM = new Matrix4x4[Hogs.N];
        Mesh mothMesh, mothHalf; Material mothMat; readonly Matrix4x4[] mothL = new Matrix4x4[Moths.N], mothR = new Matrix4x4[Moths.N];
        Mesh murMesh; Material murMat;
        readonly Matrix4x4[] murM = new Matrix4x4[Murmur.N];
        Mesh tlkMesh; Material tlkDotMat, tlkGlintMat;   // step U214: the midges' specks and glints
        readonly Matrix4x4[] tlkM = new Matrix4x4[Midges.N], tlkGM = new Matrix4x4[Midges.N];
        readonly Matrix4x4[] dogM = new Matrix4x4[Dogs.N], dogTM = new Matrix4x4[Dogs.N];
        readonly Vector4[] dogC = new Vector4[Dogs.N];
        readonly Matrix4x4[] grsM = new Matrix4x4[Grasshoppers.N], snailM = new Matrix4x4[Snails.N], beeM = new Matrix4x4[Bees.N], mushM = new Matrix4x4[Mushrooms.N], amaM = new Matrix4x4[Mushrooms.N], skyM = new Matrix4x4[SkyBirds.N], fbM = new Matrix4x4[Feeders.N], dlM = new Matrix4x4[Ducklings.N], dlpM = new Matrix4x4[Dolphins.N], bvChM = new Matrix4x4[Beaver.CHIPS], reedM = new Matrix4x4[Reeds.N], crowM = new Matrix4x4[Crows.N], crowWM = new Matrix4x4[Crows.N * 2], bbDirtM = new Matrix4x4[Boar.DIRT], bbPatchM = new Matrix4x4[Boar.PATCHES], cowM = new Matrix4x4[Cows.N], cowTM = new Matrix4x4[Cows.N];
        readonly Vector4[] fbC = new Vector4[Feeders.N];
        MaterialPropertyBlock fbProps;
        MaterialPropertyBlock dogProps;
        readonly Matrix4x4[] mothM = new Matrix4x4[Moths.N];
        Material eyeMat;
        readonly Matrix4x4[] storkM = new Matrix4x4[Storks.N], storkFM = new Matrix4x4[Storks.N];
        readonly Matrix4x4[] frogM = new Matrix4x4[Frogs.N];
        readonly Matrix4x4[] lilyM = new Matrix4x4[Lilies.N];
        readonly Matrix4x4[] guM = new Matrix4x4[Gulls.N], guWM = new Matrix4x4[Gulls.N];
        readonly Matrix4x4[] dfM = new Matrix4x4[Dragonflies.N], dfWM = new Matrix4x4[Dragonflies.N];
        readonly Vector4[] dfC = new Vector4[Dragonflies.N];
        MaterialPropertyBlock dfProps;
        Material dfWingMat;
        readonly Matrix4x4[] swM = new Matrix4x4[Swallows.N];
        readonly Matrix4x4[] sqM = new Matrix4x4[Squirrels.N];
        readonly Matrix4x4[] doveM = new Matrix4x4[Pigeons.N];
        readonly Matrix4x4[] duckM = new Matrix4x4[Ducks.N];
        readonly Matrix4x4[] sheepM = new Matrix4x4[Flock.N], shornM = new Matrix4x4[Flock.N];
        readonly Matrix4x4[] catM = new Matrix4x4[Cats.N], catTM = new Matrix4x4[Cats.N];
        readonly Vector4[] catC = new Vector4[Cats.N];
        MaterialPropertyBlock catProps;
        Material mat, hareMat;
        readonly Matrix4x4[] hareM = new Matrix4x4[Hares.N];
        readonly Vector4[] hareC = new Vector4[Hares.N], boxC = new Vector4[Hares.N]; Color hareWhite; float boxWhite = -1;      // step U952: on the snow a hare is white
        MaterialPropertyBlock hareProps;
        static readonly int ColorId = Shader.PropertyToID("_Color");
        static Color Lin(int h) => new Color(((h >> 16) & 255) / 255f, ((h >> 8) & 255) / 255f, (h & 255) / 255f).linear;
        readonly Matrix4x4[] mats = new Matrix4x4[Hens.N], roM = new Matrix4x4[Roosters.N], wingM = new Matrix4x4[2 * Roosters.N];
        readonly Matrix4x4[] tkM = new Matrix4x4[Turkeys.N], tkFanM = new Matrix4x4[Turkeys.N], tkWingM = new Matrix4x4[2 * Turkeys.N];

        // Unity native objects must be allocated on the main thread, not in field initializers.
        void Awake()
        {
            knrBProps = new MaterialPropertyBlock();
            knrSProps = new MaterialPropertyBlock();
            hareProps = new MaterialPropertyBlock();
            hbProps = new MaterialPropertyBlock();   // step U530
            catProps = new MaterialPropertyBlock();
            dfProps = new MaterialPropertyBlock();
            dogProps = new MaterialPropertyBlock();
            fbProps = new MaterialPropertyBlock();
            kdrProps = new MaterialPropertyBlock();
            kvrProps = new MaterialPropertyBlock();
            ktnProps = new MaterialPropertyBlock();
            bogHProps = new MaterialPropertyBlock();
            bogGProps = new MaterialPropertyBlock();
            bogKProps = new MaterialPropertyBlock();
            kpsProps = new MaterialPropertyBlock();
            lswProps = new MaterialPropertyBlock();
            vypProps = new MaterialPropertyBlock();
            mzvSProps = new MaterialPropertyBlock();
            mzvAProps = new MaterialPropertyBlock();
            lvrCProps = new MaterialPropertyBlock();
            lvrGProps = new MaterialPropertyBlock();
            otsProps = new MaterialPropertyBlock();
            krlProps = new MaterialPropertyBlock();
            krlFProps = new MaterialPropertyBlock();
            vlkProps = new MaterialPropertyBlock();
            vlkGProps = new MaterialPropertyBlock();
            ccdAProps = new MaterialPropertyBlock();
            ccdWProps = new MaterialPropertyBlock();
            kvlProps = new MaterialPropertyBlock();
            geyCProps = new MaterialPropertyBlock();
            osmBProps = new MaterialPropertyBlock();
            osmAProps = new MaterialPropertyBlock();
            wvrBProps = new MaterialPropertyBlock();
            wvrWProps = new MaterialPropertyBlock();
            kkrDProps = new MaterialPropertyBlock();
            lumWProps = new MaterialPropertyBlock();
            lumGProps = new MaterialPropertyBlock();
            nplDProps = new MaterialPropertyBlock();
            sqdProps = new MaterialPropertyBlock();
            glgProps = new MaterialPropertyBlock();
            plhProps = new MaterialPropertyBlock();
            konProps = new MaterialPropertyBlock();
            nktProps = new MaterialPropertyBlock();
            agmProps = new MaterialPropertyBlock();
            rkbProps = new MaterialPropertyBlock();
            gbyProps = new MaterialPropertyBlock();
            gelSProps = new MaterialPropertyBlock();
            gelHProps = new MaterialPropertyBlock();
            rhnProps = new MaterialPropertyBlock();
            rhnLProps = new MaterialPropertyBlock();
            krtProps = new MaterialPropertyBlock();
            krtSProps = new MaterialPropertyBlock();
            krtFProps = new MaterialPropertyBlock();
            chmProps = new MaterialPropertyBlock();
            mrnProps = new MaterialPropertyBlock();
            vlmProps = new MaterialPropertyBlock();
            skuBProps = new MaterialPropertyBlock();
            skuB1Props = new MaterialPropertyBlock();
            skuWProps = new MaterialPropertyBlock();
            skuW1Props = new MaterialPropertyBlock();
            gslProps = new MaterialPropertyBlock();
            derProps = new MaterialPropertyBlock();
            pgfProps = new MaterialPropertyBlock();   // step U522
            vxProps = new MaterialPropertyBlock();   // step U538
            for (int k = 0; k < 2; k++) { var rgc = Lin(BoatRace.COL[k]); rgtProps[k] = new MaterialPropertyBlock(); rgtProps[k].SetVector(ColorId, new Vector4(rgc.r, rgc.g, rgc.b, 1)); }   // step U547
            for (int k = 0; k < 2; k++) { var kc = Lin(GoatKids.COL[k]); kztProps[k] = new MaterialPropertyBlock(); kztProps[k].SetVector(ColorId, new Vector4(kc.r, kc.g, kc.b, 1)); }   // step U527
            var pens = Resources.Load<TextAsset>("TerraMir/penmesh");
            BuildingView.Living = true; if (pens != null)
                foreach (var b in BuildingMesh.Read(pens.bytes))
                {
                    if (b.Type == "goatbody") kztBodyMesh = BuildingView.ToMesh(b, QualitySettings.activeColorSpace == ColorSpace.Gamma);
                    else if (b.Type == "goathead") kztHeadMesh = BuildingView.ToMesh(b, QualitySettings.activeColorSpace == ColorSpace.Gamma);
                }
            BuildingView.Living = false;
            derAProps = new MaterialPropertyBlock();
            bclProps = new MaterialPropertyBlock();
        }

        void Start()
        {
            var shader = Shader.Find("TerraMir/Smooth");
            var bytes = Resources.Load<TextAsset>("TerraMir/critters");
            if (shader == null || bytes == null) { Debug.LogError("TerraMir: shader TerraMir/Smooth or Resources/TerraMir/critters.bytes is missing"); enabled = false; return; }
            mat = new Material(shader) { enableInstancing = true };
            bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma;
            BuildingView.Living = true;                                  // step U727
            foreach (var b in BuildingMesh.Heads(bytes.bytes))
            {
                if (b.Type == "hen") { mesh = BuildingView.ToMesh(b, gamma); if (BuildingView.Soft) for (int k = 0; k < 2; k++) { var p = new List<double>(); var n = new List<double>(); var c = new List<double>(); var t = new List<int>(); Herds.HenOf(k + 1, p, n, c, t); kinMesh[k] = BuildingView.Made(k == 0 ? "hen_brown" : "hen_laced", p, n, c, t, gamma); } }   // step U805
                else if (b.Type == "rooster") roMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "rooster_wing") wingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "turkey") tkMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "turkey_fan") tkFanMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "turkey_wing") tkWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "hare") hareMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "deer") deerMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "deer_antlers") antlerMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "cat") catMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "cat_tail") catTailMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "sheep") sheepMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "duck") duckMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "dove") doveMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "squirrel") sqMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "swallow") sceneMesh[b.Type] = swMesh = BuildingView.ToMesh(b, gamma);   // the nest's too (step U651)
                else if (b.Type == "heron") heronMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "heron_wings") heronWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "dragonfly") dfMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "dragonfly_wings") dfWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "woodpecker") wpMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "woodpecker_wings") wpWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "gull") guMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "gull_wings") guWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lily") lilyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "frog") frogMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "stork") storkMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "stork_flying") storkFlyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "owl") owlMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "owl_eyes") owlEyeMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "bat") batMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "hedgehog") sceneMesh[b.Type] = hogMesh = BuildingView.ToMesh(b, gamma);   // the milk scene's too (step U560)
                else if (b.Type == "hedgehog_apple") hogAppleMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "fox") foxMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "fox_mouse") foxMouseMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "dog") dogMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "dog_tail") dogTailMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "grasshopper") grsMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "snail") snailMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "bee") beeMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "mushroom") mushMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "fly_agaric") amaMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "sky_bird") { skyMesh = BuildingView.ToMesh(b, gamma); if (BuildingView.Soft && BuildingView.Living) rookMesh = Rook(gamma); }
                else if (b.Type == "feeder_bird") fbMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "duckling") dlMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "dolphin") dlpMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "beaver") bvMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "beaver_branch") bvBrMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "beaver_lodge") bvLodgeMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "beaver_chip") bvChMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "reed") reedMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "swan") swanMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "cygnet") cygMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "swan_fly") swanFlyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "swan_wing") swanWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "crow") crowMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "crow_wing") crowWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "bear") bearMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "boar_sow") bbSowMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "boar_pig") bbPigMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "boar_dirt") bbDirtMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "boar_patch") bbPatchMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "cow") cowMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "cow_tail") cowTailMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "cuckoo") ckMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "cuckoo_wing") ckWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lark") lkMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lark_wing") lkWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "magpie") mpMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "magpie_wing") mpWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "magpie_coin") mpCoinMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "magpie_spark") mpSparkMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "nightingale") ngMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "nightingale_throat") ngThroatMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "nightingale_wing") ngWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "otter") otMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "otter_fish") otFishMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kestrel") ksMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kestrel_tail") ksTailMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kestrel_wing_l") ksWingLMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kestrel_wing_r") ksWingRMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kestrel_vole") ksVoleMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "blackbird") drMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "blackbird_wing") drWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "blackbird_worm") drWormMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kingfisher") kgMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kingfisher_wing") kgWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kingfisher_fish") kgFishMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kingfisher_twig") kgTwigMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "wagtail") wgMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "wagtail_tail") wgTailMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "wagtail_wing") wgWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "wagtail_midge") wgMidgeMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "oriole") ivMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "oriole_wing") ivWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "hoopoe") udMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "hoopoe_crest") udCrestMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "hoopoe_wing") udWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "hoopoe_grub") udGrubMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "crab") krMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "crab_claw") krClawMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "cormorant") bkMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "cormorant_wing") bkWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "cormorant_fish") bkFishMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "sparrow") vbMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "sparrow_wing") vbWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "sparrow_puff") vbPuffMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "sparrow_patch") vbPatchMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lapwing") lwMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lapwing_wing") lwWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "pheasant") fzMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "pheasant_wing") fzWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "strider") vdMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "tern") trnMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "tern_wing") trnWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "tern_fish") trnFishMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "tern_drop") trnDropMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "osprey") ospMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "osprey_wing") ospWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "osprey_feet") ospFeetMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "osprey_fish") ospFishMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "osprey_drop") ospDropMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "puddler") pdMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type.StartsWith("puddler_wing")) pdWingMesh[int.Parse(b.Type.Substring(12))] = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "raccoon") entMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "raccoon_head") entHeadMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "raccoon_tail") entTailMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "raccoon_leg") entLegMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "raccoon_food") entFoodMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "raccoon_drop") entDropMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kite") vrkMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kite_wing") vrkWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "mob_crow") vrkCrowMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "mob_crow_wing") vrkCrowWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "souslik") susMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "souslik_mound") susMoundMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "hunt_sparrow") kvrMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "hunt_sparrow_wing") kvrWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "grebe") chgMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "grebe_head") chgHeadMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "grebe_weed") chgWeedMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "grebe_drop") chgDropMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "swim_moose") lswMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "swim_moose_head") lswHeadMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "swim_moose_antlers") lswAntMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "swim_moose_drop") lswDropMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "swim_dog") kpsMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "swim_dog_tail") kpsTailMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "swim_dog_drop") kpsDropMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "tease_magpie_wing") mgdWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "tease_bone") mgdBoneMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "roe_doe") roeDoeMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "roe_fawn") roeFawnMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "roe_rump") roeRumpMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "roe_neck") roeNeckMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "roe_head") roeHeadMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "roe_leg") roeLegMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "pelican") plkMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "pelican_head") plkHeadMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "pelican_pouch") plkPouchMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "pelican_wing") plkWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "pelican_fish") plkFishMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "pelican_drop") plkDropMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "dabble_feet") dtpFeetMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "dabble_drop") dtpDropMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "loon") gagMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "loon_head") gagHeadMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "loon_wing") gagWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "loon_drop") gagDropMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "coot") lysMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "coot_wing_r") lysWRMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "coot_wing_l") lysWLMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "coot_feet") lysFtMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "coot_drop") lysDrMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "turtle") crpMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "turtle_head") crpHeadMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "turtle_leg") crpLegMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "turtle_log") crpLogMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "turtle_drop") crpDropMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "peacock") pvlMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "peacock_feather") pvlFeatherMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "peahen") pvlHenMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "peahen_head") pvlHenHeadMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "stick_dog") kdrDogMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "stick_dog_tail") kdrDogTailMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lgk_duck") lgkMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lgk_wing_r") lgkWRMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lgk_wing_l") lgkWLMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lgk_twig") lgkTwigMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lgk_frog") lgkFrogMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lgk_sac") lgkSacMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lgk_drop") lgkDropMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "tch_cloud") tchCloudMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "tch_streak") tchStreakMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "tch_veil") tchVeilMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "tch_ring") tchRingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "pyl_cloud") pylCloudMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "pyl_speck") pylSpeckMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "bog_core") bogCoreMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "vsm_seg") vsmSegMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "vsm_streak") vsmStreakMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "vsm_cloud") vsmCloudMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "vsm_spray") vsmSprayMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "vsm_ring") vsmRingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "mdz_bell") mdzBellMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "mdz_arm") mdzArmMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "tph_air") tphAirMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "tph_ground") tphGroundMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ppz_body") ppzMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ppz_wing") ppzWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ppz_seed") ppzSeedMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ppz_flake") ppzFlakeMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kz_body") kzMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kz_throat") kzThroatMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kz_wing") kzWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kz_moth") kzMothMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "brd_body") brdMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "brd_head") brdHeadMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "brd_cheek") brdCheekMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "brd_tail") brdTailMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "brd_seed") brdSeedMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "brd_stump") brdStumpMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "brd_hole") brdHoleMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "sov_body") sovMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "sov_head") sovHeadMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "sov_branch") sovBranchMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "sov_wing") sovWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "sov_prey") sovPreyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "bgv_hole") bgvHoleMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "bgv_body") bgvMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "bgv_wing") bgvWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "bgv_wing_l") bgvWingLMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "sdp_body") sdpMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "sdp_wing") sdpWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "sdp_foam") sdpFoamMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ggl_body") gglMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ggl_wing") gglWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ggl_duckling") gglDuckMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ggl_hole") gglHoleMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "pfn_body") pfnMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "pfn_wing") pfnWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "pfn_fish") pfnFishMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "pfn_hole") pfnHoleMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ltg_body") ltgMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ltg_wing") ltgWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ltg_hole") ltgHoleMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "sf_body") sfMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "woodcock") vdkMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "woodcock_wing_l") vdkWLMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "woodcock_wing_r") vdkWRMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "chafer") zhMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "chafer_wing") zhWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "snake_bead") uzBeadMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "snake_head") uzHeadMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "snake_tongue") uzTongueMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "bittern_legs") vypLegsMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "bittern_body") vypBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "bittern_neck") vypNeckMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "bittern_wing") vypWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "bittern_ring") vypRingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "badger") bdgMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "badger_sett") bdgSettMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lynx") lxMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lynx_leg") lxLegMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "thistle") thPlantMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "thistle_head") thHeadMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "thistle_seed") thSeedMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "goldfinch") gfMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "goldfinch_wing_l") gfWLMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "goldfinch_wing_r") gfWRMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "goldfinch_down") gfDownMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "dew_bead") dewBeadMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "dew_glint") dewGlintMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "sun_streak") grdMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "monarch") mnrMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "monarch_wing_r") mnrWRMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "monarch_wing_l") mnrWLMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "albatross") albMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "albatross_wing") albWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "surf_drop") prbDropMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "surf_foam") prbFoamMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "manta") mntMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "manta_fin") mntFinMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "manta_drop") mntDropMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "flying_fish") lrbMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "flying_fish_fin") lrbFinMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "flying_fish_drop") lrbDropMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "starfish") mzvStarMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "anemone") mzvAnMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lotus_pad") ltsPadMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lotus_cup") ltsCupMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lotus_stalk") ltsStkMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lotus_petal") ltsPetMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lotus_pod") ltsRecMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lotus_drop") ltsDropMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "capybara") cpbMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "capybara_head") cpbHeadMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "capybara_bird") cpbBirdMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "capybara_wing_r") cpbWRMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "capybara_wing_l") cpbWLMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "bustard") drfMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "bustard_puff") drfPuffMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "rhea") rhaMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "rhea_leg") rhaLegMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "rhea_chick") rhaChickMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "octopus") osmMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "octopus_arm") osmArmMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "octopus_ink") osmInkMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "brook_foam") brookFoamMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "gey_rim") geyRimMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "gey_col") geyColMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "gey_drop") geyDropMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "gey_steam") geySteamMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kvl_tuft") kvlMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "tts_shell") ttsShellMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "tts_head") ttsHeadMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "tts_leg") ttsLegMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "igu_body") iguMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "igu_drop") iguDropMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "png_body") pngMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "png_flipper") pngFlipperMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "png_drop") pngDropMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ccd_skin") ccdSkinMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ccd_adult") ccdAdultMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ccd_wing") ccdWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kas_body") kasMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kas_fin") kasFinMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kas_spout") kasSpoutMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kt_body") ktMesh = BuildingView.ToMesh(b, gamma);   // step U520
                else if (b.Type == "kt_spout") ktSpoutMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "hk_body") hkMesh = BuildingView.ToMesh(b, gamma);   // step U521
                else if (b.Type == "hk_wing") hkWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "hk_feather") hkFeatherMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "hk_shadow") hkShadowMesh = Shadowed(BuildingView.ToMesh(b, gamma));
                else if (b.Type == "pgf_body") pgfBodyMesh = BuildingView.ToMesh(b, gamma);   // step U522
                else if (b.Type == "pgf_puddle") pgfPuddleMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "pgf_mud") pgfMudMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "cb_body") cbBodyMesh = BuildingView.ToMesh(b, gamma);   // step U523
                else if (b.Type == "cb_wl") cbWLMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "cb_wr") cbWRMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ptb_black") ptbBlackMesh = BuildingView.ToMesh(b, gamma);   // step U524
                else if (b.Type == "ptb_wing") ptbWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ptb_feather_r") ptbFeatherRMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ptb_feather_k") ptbFeatherKMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lsy_vixen") lsyVixenMesh = BuildingView.ToMesh(b, gamma);   // step U525
                else if (b.Type == "lsy_cub") lsyCubMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lsy_den") lsyDenMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lsy_mouse") lsyMouseMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kry_crow") kryCrowMesh = BuildingView.ToMesh(b, gamma);   // step U526
                else if (b.Type == "kry_wing") kryWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kry_cheese") kryCheeseMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kkn_chick") kknChickMesh = BuildingView.ToMesh(b, gamma);   // step U528
                else if (b.Type == "kkn_gape") kknGapeMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kkn_wing") kknWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kkn_food") kknFoodMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "glh_body") glhBodyMesh = BuildingView.ToMesh(b, gamma);   // step U529
                else if (b.Type == "glh_head") glhHeadMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "glh_tail") glhTailMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "glh_wing") glhWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "hb_up") hbUpMesh = BuildingView.ToMesh(b, gamma);   // step U530
                else if (b.Type == "hb_paw") hbPawMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "tt_male") ttMaleMesh = BuildingView.ToMesh(b, gamma);   // step U531
                else if (b.Type == "tt_hen") ttHenMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "tt_wing_m") ttWingMMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "tt_wing_f") ttWingFMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "jy_body") jyBodyMesh = BuildingView.ToMesh(b, gamma);   // step U532
                else if (b.Type == "jy_wing") jyWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "jy_acorn") jyAcornMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "jy_leaf") jyLeafMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ff_body") ffBodyMesh = BuildingView.ToMesh(b, gamma);   // step U533
                else if (b.Type == "ff_wing") ffWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "gr_body") grBodyMesh = BuildingView.ToMesh(b, gamma);   // step U534
                else if (b.Type == "gr_wing") grWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "gr_twig") grTwigMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "gr_nest") grNestMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "wf_body") wfBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "wf_head") wfHeadMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kl_seed") klSeedMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "vx_bit") vxBitMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "gal_body") galBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "gal_wing_l") galWingLMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "gal_wing_r") galWingRMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "gls_speck") glsSpeckMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "gls_halo") glsHaloMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "bl_balloon") blBalloonMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "bl_flame") blFlameMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "sb_hull") sbHullMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "sb_sail") sbSailMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "plt_raft") pltRaftMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "plt_man") pltManMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "plt_pole") pltPoleMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "rgt_boat") rgtBoatMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "rgt_stripe") rgtStripeMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "rgt_rower") rgtRowerMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "rgt_oar") rgtOarMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "bzr_pies") bzrMeshes[0] = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "bzr_toys") bzrMeshes[1] = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "bzr_honey") bzrMeshes[2] = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "hl_stone") hlStoneMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "grb_stump") grbStumpMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "grb_rack") grbRackMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "grb_mush") grbMushMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "grb_line") grbLineMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "grb_needle") grbNeedleMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "gmk_cloth") gmkClothMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "gmk_rope") gmkRopeMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lv_can") sceneMesh[b.Type] = lvCanMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lv_drop") lvDropMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lv_glint") lvGlintMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "trp_rope") trpRopeMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "trp_band") trpBandMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "trp_pole") trpPoleMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "wsh_front") wshMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "wsh_jaw") wshJawMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "wsh_rear") wshRearMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "wsh_tail") wshTailMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "wsh_pilot") wshPilotMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "wsh_speck") wshSpeckMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "frg_male") frgMaleMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "frg_female") frgFemaleMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "frg_pouch") frgPouchMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "frg_wing_r") frgWingRMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "frg_wing_l") frgWingLMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "cnd_body") cndMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "cnd_shadow") cndShadowMesh = Shadowed(BuildingView.ToMesh(b, gamma));
                else if (b.Type == "hmb_body") hmbMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "arm_body") armMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "arm_ball") armBallMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "arm_hole") armHoleMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "arm_dirt") armDirtMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "atr_body") atrMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "atr_leg_f") atrLegFMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "atr_leg_h") atrLegHMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "atr_tail") atrTailMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "atr_tongue") atrTongueMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "atr_mound") atrMoundMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "atr_scar") atrScarMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "atr_bug") atrBugMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ibs_body") ibsMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ibs_fly") ibsFlyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ibs_neck") ibsNeckMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ibs_head") ibsHeadMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ibs_wing") ibsWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "tcn_body") tcnMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "tcn_head") tcnHeadMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "tcn_wing") tcnWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "tcn_berry") tcnBerryMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kpc_body") kpcMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kpc_head") kpcHeadMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kpc_arm") kpcArmMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kpc_stone") kpcStoneMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kpc_anvil") kpcAnvilMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kpc_nut") kpcNutMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kpc_shell") kpcShellMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "tpr_mother") tprMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "tpr_calf") tprCalfMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "tpr_leg") tprLegMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "tpr_drop") tprDropMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "nsh_body") nshMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "nsh_head") nshHeadMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "nsh_tail") nshTailMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "nsh_leg") nshLegMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "nsh_bit") nshBitMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ipe_flower") ipeFlowerMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ipe_petal") ipePetalMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ipe_carpet") ipeCarpetMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "jgr_body") jgrMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "jgr_head") jgrHeadMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "jgr_tail") jgrTailMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "jgr_leg") jgrLegMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "jgr_drop") jgrDropMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lct_nest") lctNestMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lct_strip") lctStripMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lct_ant") lctAntMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lct_leaf") lctLeafMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "mcw_body") mcwMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "mcw_fold") mcwFoldMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "mcw_wing_r") mcwWRMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "mcw_wing_l") mcwWLMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "mcw_crumb") mcwCrumbMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "hwl_body") hwlMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "hwl_head") hwlHeadMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "hwl_jaw") hwlJawMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "hwl_tail") hwlTailMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "bto_body") btoMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "bto_puff") btoPuffMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "slv_body") slvMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "slv_head") slvHeadMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "slv_branch") slvBranchMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "syc_mound") sycMoundMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "syc_body") sycMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "syc_head") sycHeadMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "syc_wing") sycWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "hpy_nest") hpyNestMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "hpy_body") hpyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "hpy_head") hpyHeadMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "hpy_wing") hpyWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "hpy_chick") hpyChickMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "hpy_chick_head") hpyChickHeadMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "hpy_chick_wing") hpyChickWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "vlk_puff") vlkPuffMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "vlk_glow") vlkGlowMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "krl_branch") krlMeshes[0] = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "krl_brain") krlMeshes[1] = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "krl_fan") krlMeshes[2] = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "krl_fish") krlFishMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "tkl_pool") tklPoolMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "tkl_steam") tklSteamMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "tkl_bubble") tklBubbleMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ots_shell") otsShellMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ots_body") otsBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ots_tail") otsTailMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lvr_crust") lvrCrustMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lvr_glow") lvrGlowMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lvr_spark") lvrSparkMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "chm_branch") chmBranchMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "chm_body") chmBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "chm_eye") chmEyeMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "chm_pupil") chmPupilMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "chm_fly") chmFlyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "chm_tongue") chmTongueMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "akl_body") aklBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "akl_tail") aklTailMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "akl_wake") aklWakeMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "vlm_seg") vlmSegMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "vlm_flash") vlmFlashMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "glm_stem") glmStemMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "glm_cap") glmCapMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "glm_glow") glmGlowMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "glm_ring") glmRingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "glm_spore") glmSporeMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "fgu_body") fguBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "fgu_spikes") fguSpikesMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "bgm_body") bgmBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "bgm_head") bgmHeadMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "bgm_jaw") bgmJawMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "bgm_drop") bgmDropMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "mrn_rock") mrnRockMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "mrn_neck") mrnNeckMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "mrn_head") mrnHeadMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "mrn_jaw") mrnJawMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ele_body") eleBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ele_ear") eleEarMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ele_leg") eleLegMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ele_trunk") eleTrunkMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ele_tusk") eleTuskMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ele_drop") eleDropMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "zbr_body") zbrBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "zbr_head") zbrHeadMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "zbr_leg") zbrLegMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "zbr_tail") zbrTailMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "zbr_dust") zbrDustMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "grf_body") grfBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "grf_neck") grfNeckMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "grf_leg") grfLegMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "grf_leaf") grfLeafMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "amf_column") amfColumnMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "amf_tentacle") amfTentacleMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "amf_fish") amfFishMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "srk_body") srkBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "srk_mound") srkMoundMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "srk_dirt") srkDirtMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "krt_body") krtBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "krt_stripe") krtStripeMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "krt_fin") krtFinMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "krt_head") krtHeadMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "krt_tentacle") krtTentacleMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "krt_ink") krtInkMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "rhn_body") rhnBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "rhn_head") rhnHeadMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "rhn_leg") rhnLegMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "rhn_pool") rhnPoolMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "rhn_bird") rhnBirdMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "rhn_drop") rhnDropMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "dgn_body") dgnBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "dgn_tail") dgnTailMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "dgn_blade") dgnBladeMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "dgn_puff") dgnPuffMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "dgn_spray") dgnSprayMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "wtg_body") wtgBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "wtg_head") wtgHeadMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "wtg_leg") wtgLegMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "wtg_tail") wtgTailMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "wtg_burrow") wtgBurrowMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "wtg_dust") wtgDustMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "wvr_bird") wvrBirdMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "wvr_wing") wvrWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "wvr_nest") wvrNestMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "wvr_grass") wvrGrassMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "wvr_fibre") wvrFibreMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "prf_body") prfBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "prf_fin") prfFinMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "prf_chip") prfChipMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "prf_sand") prfSandMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "scb_body") scbBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "scb_wing") scbWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "scb_ball") scbBallMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "scb_pat") scbPatMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "scb_speck") scbSpeckMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kkr_palm") kkrPalmMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kkr_body") kkrBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kkr_claw") kkrClawMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kkr_nut") kkrNutMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kkr_half") kkrHalfMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kkr_rock") kkrRockMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kkr_bit") kkrBitMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lns_body") lnsBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lns_head") lnsHeadMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lns_jaw") lnsJawMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lns_tail") lnsTailMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lnc_body") lncBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lnc_leg") lncLegMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "gel_seg") gelSegMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "gel_head") gelHeadMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "gel_speck") gelSpeckMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "imp_body") impBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "imp_neck") impNeckMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "imp_leg") impLegMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "imp_horns") impHornsMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "imp_dust") impDustMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "gby_goby") gbyGobyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "gby_shrimp") gbyShrimpMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "gby_feeler") gbyFeelerMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "gby_burrow") gbyBurrowMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "gby_pile") gbyPileMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "gby_ball") gbyBallMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "gby_puff") gbyPuffMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "gby_bubble") gbyBubbleMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "klo_body") kloBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "klo_wing") kloWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "klo_wall") kloWallMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "klo_bill") kloBillMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "klo_fig") kloFigMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "hvk_body") hvkBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "hvk_fin") hvkFinMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "hvk_cover") hvkCoverMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "hvk_puff") hvkPuffMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "skt_body") sktBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "skt_head") sktHeadMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "skt_leg") sktLegMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "skt_wing") sktWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "skt_hopper") sktHopperMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "skt_dust") sktDustMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lnf_body") lnfBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lnf_spines") lnfSpinesMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lnf_fan") lnfFanMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lnf_tail") lnfTailMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lnf_prey") lnfPreyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "shk_tree") shkTreeMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "shk_bird") shkBirdMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "shk_wing") shkWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "shk_bee") shkBeeMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "rkb_burrow") rkbBurrowMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "rkb_body") rkbBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "rkb_eye") rkbEyeMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "rkb_club") rkbClubMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "rkb_snail") rkbSnailMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "rkb_chip") rkbChipMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "rkb_flash") rkbFlashMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "bbn_rock") bbnRockMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "bbn_body") bbnBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "bbn_head") bbnHeadMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "bbn_limb") bbnLimbMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "bbn_tail") { bbnTailMesh = BuildingView.ToMesh(b, gamma); bbnSquatMesh = BuildingView.Later("bbn_squat", gamma); }
                else if (b.Type == "bbn_mouth") bbnMouthMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "fbt_body") fbtBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "fbt_cloak") fbtCloakMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "fbt_wing_r") fbtWingRMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "fbt_wing_l") fbtWingLMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "orl_body") orlBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "orl_head") orlHeadMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "orl_wing_r") orlWingRMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "orl_wing_l") orlWingLMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "orl_fish") orlFishMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "orl_drop") orlDropMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "skr_patch") skrPatchMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "skr_burrow") skrBurrowMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "skr_body_m") skrBodyMMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "skr_body_f") skrBodyFMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "skr_legs") skrLegsMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "skr_claw") skrClawMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "skr_pincer") skrPincerMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "skr_pellet") skrPelletMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "jcn_body") jcnBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "jcn_wing") jcnWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "jcn_chick") jcnChickMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "jcn_leg") jcnLegMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "jcn_pad") jcnPadMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "jcn_flower") jcnFlowerMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "spn_body") spnBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "spn_fin") spnFinMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "spn_tail") spnTailMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "spn_urchin") spnUrchinMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "spn_dust") spnDustMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "agm_rock") agmRockMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "agm_body") agmBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "agm_head") agmHeadMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "agm_fly") agmFlyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ftn_body") ftnBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ftn_wing_r") ftnWingRMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ftn_wing_l") ftnWingLMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ftn_tail") ftnTailMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ftn_chick") ftnChickMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ftn_nest") ftnNestMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ftn_fish") ftnFishMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ftn_drop") ftnDropMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "nkt_shrub") nktShrubMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "nkt_male") nktMaleMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "nkt_female") nktFemaleMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "nkt_wing_r") nktWingRMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "nkt_wing_l") nktWingLMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "chs_grouper") chsGrouperMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "chs_jaw") chsJawMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "chs_wrasse") chsWrasseMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "dkb_body") dkbBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "dkb_quills") dkbQuillsMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "dkb_burrow") dkbBurrowMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "dkb_jackal") dkbJackalMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "dkb_leg") dkbLegMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "dkb_dust") dkbDustMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kon_body") konBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kon_fin") konFinMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kon_blade") konBladeMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kon_fry") konFryMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "pgl_body") pglBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "pgl_ball") pglBallMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "pgl_tongue") pglTongueMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "pgl_mound") pglMoundMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "pgl_termite") pglTermiteMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "pgl_badger") pglBadgerMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "pgl_leg") pglLegMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "trd_valve") trdValveMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "trd_mantle") trdMantleMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "trd_fish") trdFishMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "trd_bubble") trdBubbleMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "leo_body") leoBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "leo_leg") leoLegMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "leo_tail") leoTailMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "leo_jaw") leoJawMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "leo_tree") leoTreeMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "brc_fish") brcFishMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "brc_sardine") brcSardineMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "cpl_body") cplBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "cpl_head") cplHeadMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "cpl_canopy") cplCanopyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "cpl_fish") cplFishMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "cpl_ripple") cplRippleMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "plh_seg") plhSegMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "plh_head") plhHeadMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "plh_tongue") plhTongueMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "plh_rocks") plhRocksMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "glg_body") glgBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "glg_eye") glgEyeMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "glg_hollow") glgHollowMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "glg_moth") glgMothMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "sqd_body") sqdBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "sqd_jack") sqdJackMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "sqd_ink") sqdInkMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "dmn_body") dmnBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "dmn_rocks") dmnRocksMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "dmn_eagle") dmnEagleMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "vrt_body") vrtBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "vrt_ring") vrtRingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "vrt_drop") vrtDropMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "okp_body") okpBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "okp_leg") okpLegMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "okp_head") okpHeadMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "okp_tongue") okpTongueMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "okp_leaf") okpLeafMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "htc_body") htcBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "htc_nest") htcNestMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "htc_dimple") htcDimpleMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "htc_track") htcTrackMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "trk_body") trkBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "trk_wing") trkWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "mol_body") molBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "mol_gull") molGullMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "mol_wing") molWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "mol_ring") molRingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "klb_body") klbBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "klb_tail") klbTailMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "tun_body") tunBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "tun_bait") tunBaitMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "tun_ring") tunRingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "tun_drop") tunDropMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "klp_rock") klpRockMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "klp_body") klpBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "klp_horns") klpHornsMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "brv_body") brvBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "brv_wing") brvWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "brv_ring") brvRingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "brv_drop") brvDropMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "gyp_body") gypBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "gyp_wing") gypWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "slf_body") slfBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "slf_sail") slfSailMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "slf_ring") slfRingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "slf_drop") slfDropMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "mng_mound") mngMoundMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "mng_body") mngBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ghc_body") ghcBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ghc_burrow") ghcBurrowMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ghc_sand") ghcSandMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ory_body") oryBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ory_burrow") oryBurrowMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ory_dirt") oryDirtMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lum_wave") lumWaveMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lum_glint") lumGlintMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "srv_body") srvBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "srv_grass") srvGrassMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "srv_mouse") srvMouseMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "srv_bird") srvBirdMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "tng_fish") tngFishMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "cht_body") chtBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "cht_mantle") chtMantleMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "cht_rock") chtRockMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "knr_bundle") knrBundleMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "knr_slick") knrSlickMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "gzl_body") gzlBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "gzl_neck") gzlNeckMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "gzl_horns") gzlHornsMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "fzl_float") fzlFloatMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "fzl_crest") fzlCrestMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "fzl_tentacles") fzlTentMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "fzl_ring") fzlRingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lvb_body") lvbBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lvb_wing") lvbWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "npl_body") nplBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "npl_tail") nplTailMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "npl_follower") nplFollowMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "npl_bit") nplBitMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "csr_body") csrBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "csr_wing") csrWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "hmr_body") hmrBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "hmr_tail") hmrTailMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "hmr_ring") hmrRingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "cmp_body") cmpBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "cmp_nest") cmpNestMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "cmp_fig") cmpFigMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "mdk_body") mdkBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "mdk_fin") mdkFinMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kms_body") kmsBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kms_wing") kmsWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kms_shell") kmsShellMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "krk_body") krkBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "gko_body") gkoBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "gko_tongue") gkoTongueMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "gko_fly") gkoFlyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ltr_body") ltrBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ltr_head") ltrHeadMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ltr_legs") ltrLegsMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "wtn_body") wtnBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "wtn_wing") wtnWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "wtn_fish") wtnFishMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "wtn_twig") wtnTwigMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "wtn_egg") wtnEggMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "egr_body") egrBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "egr_wing") egrWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "drg_body") drgBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "drg_wing") drgWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "drg_stick") drgStickMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "drg_grub") drgGrubMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "drm_body") drmBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "oxp_body") oxpBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "oxp_wing") oxpWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "rfh_body") rfhBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "rfh_neck") rfhNeckMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "rfh_head") rfhHeadMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "rfh_leg") rfhLegMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "rfh_fish") rfhFishMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "rfh_ring") rfhRingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "otc_body") otcBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "otc_leg") otcLegMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "otc_head") otcHeadMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "nod_body") nodBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "nod_wing") nodWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "nod_fish") nodFishMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "pgz_body") pgzBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "pgz_wing") pgzWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "pgz_fish") pgzFishMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "pgz_stick") pgzStickMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "pgz_ring") pgzRingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "rmr_body") rmrBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "vrn_body") vrnBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "vrn_head") vrnHeadMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "vrn_tail") vrnTailMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "vrn_leg") vrnLegMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "vrn_tongue") vrnTongueMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "vrn_dirt") vrnDirtMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "psk_bird") pskBirdMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "psk_foam") pskFoamMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "psk_water") pskWaterMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ost_body_m") ostMeshes[0] = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ost_neck_m") ostMeshes[1] = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ost_wing_m") ostMeshes[2] = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ost_leg_m") ostMeshes[3] = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ost_body_f") ostMeshes[4] = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ost_neck_f") ostMeshes[5] = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ost_wing_f") ostMeshes[6] = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ost_leg_f") ostMeshes[7] = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "grn_body") grnBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "grn_fin") grnFinMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "grn_tail") grnTailMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "grn_splash") grnSplashMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "grn_ring") grnRingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "hyn_body") hynBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "hyn_head") hynHeadMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "hyn_leg") hynLegMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lrk_body") lrkBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lrk_wing") lrkWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "dkd_body") dkdBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "dkd_head") dkdHeadMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "dkd_horns") dkdHornsMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "dkd_leg") dkdLegMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "frb_body") frbBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "frb_wr") frbWingRMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "frb_wl") frbWingLMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "frb_fish") frbFishMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "trm_body") trmBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "trm_wing") trmWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "npg_body") npgBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "npg_head") npgHeadMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "npg_wing") npgWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "srp_body") srpBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "srp_tail") srpTailMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "srp_wing") srpWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "srp_prey") srpPreyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "srp_thorn") srpThornMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "trt_body") trtBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "trt_front") trtFrontMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "trt_rear") trtRearMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "trt_egg") trtEggMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "trt_track") trtTrackMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "trt_sand") trtSandMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "trt_patch") trtPatchMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "bao_tree") baoTreeMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "bao_flower") baoFlowerMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "bao_bud") baoBudMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "bao_bat") baoBatMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "bao_wing") baoWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "csp_bell") cspBellMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "csp_arms") cspArmsMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "msb_body") msbBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "msb_tail") msbTailMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "msb_wing") msbWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kzv_body") kzvBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kzv_tail") kzvTailMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kzv_fin") kzvFinMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kzv_puff") kzvPuffMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "rbk_body") rbkBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "rbk_band") rbkBandMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "rbk_head") rbkHeadMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "rbk_wing") rbkWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "mns_body") mnsBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "mns_fin") mnsFinMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "mns_sand") mnsSandMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "rks_body") rksBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "rks_tail") rksTailMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "rks_wing") rksWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lng_body") lngBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lng_ant") lngAntMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "xrs_body") xrsBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "xrs_tail") xrsTailMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "xrs_tail2") xrsTail2Mesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "xrs_mound") xrsMoundMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "xrs_hole") xrsHoleMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "xrs_sand") xrsSandMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "aet_body") aetBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "aet_wing") aetWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "aet_sand") aetSandMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "hmk_body") hmkBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "hmk_wing") hmkWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "hmk_stick") hmkStickMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "hmk_nest") hmkNestMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "trb_body") trbBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "trb_tail") trbTailMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "trb_fish") trbFishMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "sng_body") sngBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "sng_snout") sngSnoutMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "sng_trail") sngTrailMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "sng_leaf") sngLeafMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "glt_body") gltBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "glt_fish") gltFishMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "glt_cast") gltCastMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "qla_body") qlaBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "qla_wing") qlaWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "srg_body") srgBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "srg_ring") srgRingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "srg_drop") srgDropMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kdu_body") kduBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kdu_head") kduHeadMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kdu_tail") kduTailMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kdu_leg") kduLegMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kdu_shrub") kduShrubMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kdu_horn") kduHornMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "apl_body") aplBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "apl_wing") aplWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "apl_alga") aplAlgaMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "apl_fish") aplFishMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "apl_ink") aplInkMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lcn_body") lcnBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lcn_head") lcnHeadMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lcn_tail") lcnTailMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lcn_leg") lcnLegMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "clf_body") clfBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "clf_tail") clfTailMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "bcl_body") bclBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "bcl_wing_l") bclWingLMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "bcl_wing_r") bclWingRMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "der_body") derBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "der_head") derHeadMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "der_ant") derAntMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "apb_bee") apbMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "bk_roof") bkRoofMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "bk_fig") bkFigMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "bk_arm") bkArmMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "bk_glove") bkGloveMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "bk_smoker") bkSmokerMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "bk_frame") bkFrameMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "bk_puff") bkPuffMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "or_tel") orTelMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "or_fig") orFigMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "or_arm") orArmMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "or_hand") orHandMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "frt_fish") frtFishMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "frt_drop") frtDropMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "drk_ring") drkRingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "rdn_wood") rdnWoodMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "rdn_stone") rdnStoneMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "rdn_bub") rdnBubMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "gsl_seal") gslMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "sku_body") skuBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "sku_wing") skuWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "sku_fish") skuFishMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "gnt_body") gntBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "gnt_wing") gntWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "gnt_splash") gntSplashMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "eid_duck") eidDuckMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "eid_drake") eidDrakeMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "eid_duckling") eidKidMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "krn_father") krnFatherMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "krn_chick") krnChickMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "krn_wing") krnWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "spr_mist") sprMistMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "fil_body") filBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "fil_head") filHeadMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "fil_eyes") filEyesMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "fil_throat") filThroatMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "fil_wing") filWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kln_body") klnBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kln_stone") klnStoneMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "mfl_body") mflBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "mfl_head") mflHeadMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "mfl_horn") mflHornMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "mfl_dust") mflDustMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "prg_body") prgBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "prg_wing") prgWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "prg_prey") prgPreyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "pka_body") pkaBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "pka_tuft") pkaTuftMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "pka_hay") pkaHayMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "odp_stone") odpStoneMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "olp_body") olpBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "olp_legs") olpLegsMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "olp_wing") olpWingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "olp_larva") olpLarvaMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "olp_drop") olpDropMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "olp_ring") olpRingMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "yg_body") ygBodyMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "yg_tail") ygTailMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "nh_hen") nhHenMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "nh_chick") nhChickMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ah_mound") ahMoundMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ah_ant") ahAntMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ah_needle") ahNeedleMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "wish_mark") wishMark = BuildingView.ToMesh(b, gamma);   // step U644
                else if (b.Type.StartsWith("rs_") || b.Type.StartsWith("kb_")) sceneMesh[b.Type] = BuildingView.ToMesh(b, gamma);   // step U556 and on
            }
            if (View.Land.ArtRevision >= 455) foreach (var own in new[] { Reaping.MADE, Larder.MADE, Fairway.MADE, Reindeer.MADE, Ptarmigans.MADE, DogTeam.MADE, CamelTrain.MADE, Flamingos.MADE, Jerboas.MADE, Ibexes.MADE, Marmots.MADE, Climbers.MADE, Morphos.MADE, Volcano.MADE, StrollLantern.MADE, Frigatebirds.MADE }) foreach (string made in own) { var m = BuildingView.Later(made, gamma); if (m != null) sceneMesh[made] = m; }   // steps U900 and U910: not among the page's models
            BuildingView.Living = false;
            var smoothTint = Shader.Find("TerraMir/SmoothTint");   // step U144: the hares' coats
            hareMat = new Material(smoothTint != null ? smoothTint : shader) { enableInstancing = true };
            var hc = Lin(Hares.SUMMER);
            for (int k = 0; k < Hares.N; k++) hareC[k] = boxC[k] = hc; hareWhite = Lin(Hares.WINTER);
            mzvMat = new Material(smoothTint != null ? smoothTint : shader) { enableInstancing = true };   // step U255
            for (int ks = 0; ks < Starfish.NS; ks++) mzvSC[ks] = Lin(Starfish.COLORS[ks]);
            for (int ka = 0; ka < Starfish.NA; ka++) mzvAC[ka] = Lin(Starfish.ACOLORS[ka]);
            mzvSProps.SetVectorArray(ColorId, mzvSC); mzvAProps.SetVectorArray(ColorId, mzvAC);
            for (int kb = 0; kb < SeabirdColony.N; kb++) bclC[kb] = SeabirdColony.Dark(kb) ? new Vector4(.3f, .3f, .34f, 1) : new Vector4(1, 1, 1, 1);   // step U418: linear, as three.js keeps them
            bclProps.SetVectorArray(ColorId, bclC);
            for (int kd = 0; kd < RedDeer.N; kd++) derC[kd] = new Vector4((float)RedDeer.COL[kd][0], (float)RedDeer.COL[kd][1], (float)RedDeer.COL[kd][2], 1);   // step U419: linear
            derProps.SetVectorArray(ColorId, derC); derAProps.SetVectorArray(ColorId, derAC);
            for (int kg = 0; kg < GreySeals.N; kg++) gslC[kg] = new Vector4((float)GreySeals.COL[kg][0], (float)GreySeals.COL[kg][1], (float)GreySeals.COL[kg][2], 1);   // step U426: linear
            gslProps.SetVectorArray(ColorId, gslC);
            var skuC = new Vector4((float)Skua.SKUA_COL[0], (float)Skua.SKUA_COL[1], (float)Skua.SKUA_COL[2], 1);   // step U427: linear
            var skuWC = new Vector4((float)Skua.SKUA_WING[0], (float)Skua.SKUA_WING[1], (float)Skua.SKUA_WING[2], 1);
            skuBProps.SetVectorArray(ColorId, new[] { Vector4.one, skuC }); skuB1Props.SetVectorArray(ColorId, new[] { skuC });
            skuWProps.SetVectorArray(ColorId, new[] { Vector4.one, Vector4.one, skuWC, skuWC }); skuW1Props.SetVectorArray(ColorId, new[] { skuWC, skuWC });
            var blob = Shader.Find("TerraMir/Blob");   // step U153: the dragonflies' wings, white at .45
            var eyes = Shader.Find("TerraMir/Eyes");   // step U159: the owl's eyes, unlit
            eyeMat = new Material(eyes != null ? eyes : shader);
            if (blob != null) { dfWingMat = new Material(blob) { enableInstancing = true }; dfWingMat.SetVector(ColorId, new Vector4(1, 1, 1, .45f)); }
            if (blob != null) { mothMat = new Material(blob) { enableInstancing = true }; mothMesh = Dot(.0351f, 10); }   // step U162: the moths
            if (blob != null) { murMat = new Material(blob) { enableInstancing = true }; murMesh = Dot(.5f, 8); }   // step U172: the starlings
            if (blob != null) { tlkDotMat = new Material(blob) { enableInstancing = true }; tlkGlintMat = new Material(blob) { enableInstancing = true }; tlkMesh = Dot(.5f, 8); }   // step U214
            if (blob != null) { lswDropMat = new Material(blob) { enableInstancing = true }; var dc = Lin(0xe2f4ff); lswDropMat.SetVector(ColorId, new Vector4(dc.r, dc.g, dc.b, .85f)); }   // step U206
            if (blob != null) { kpsDropMat = new Material(blob) { enableInstancing = true }; var kc = Lin(0xd8ecf8); kpsDropMat.SetVector(ColorId, new Vector4(kc.r, kc.g, kc.b, .85f)); }   // step U207
            if (blob != null)   // step U223: the pollen (pylCloud 0xead566 at .26, renderOrder 5; pylSpeck 0xe6cf4e at .85, renderOrder 4)
            {
                var pc = Lin(0xead566); pylCloudMat = new Material(blob) { enableInstancing = true, renderQueue = 3005 }; pylCloudMat.SetVector(ColorId, new Vector4(pc.r, pc.g, pc.b, .26f));
                var sc = Lin(0xe6cf4e); pylSpeckMat = new Material(blob) { enableInstancing = true, renderQueue = 3004 }; pylSpeckMat.SetVector(ColorId, new Vector4(sc.r, sc.g, sc.b, .85f));
            }
            var halo = Shader.Find("TerraMir/Halo"); var spark = Shader.Find("TerraMir/Spark"); var unlit = Shader.Find("TerraMir/Unlit");   // step U224
            if (halo != null && spark != null && unlit != null)
            {
                bogHaloMat = new Material(halo) { enableInstancing = true, renderQueue = 3004 };
                bogGlowMat = new Material(spark) { enableInstancing = true, renderQueue = 3005 };
                bogCoreMat = new Material(unlit);
                bogDisc = Radial(.5f, 20);
            }
            var drawing = Shader.Find("TerraMir/Drawing");   // step U222: the whitecaps, soft quads (pozTex) on the water
            if (drawing != null)
            {
                var poz = PozTex();
                brkCrestMat = new Material(drawing) { mainTexture = poz, renderQueue = 3004 }; brkCrestMat.SetVector(ColorId, new Vector4(1, 1, 1, .95f));
                var fc = Lin(0xeef6fb); brkFoamMat = new Material(drawing) { mainTexture = poz, renderQueue = 3003 }; brkFoamMat.SetVector(ColorId, new Vector4(fc.r, fc.g, fc.b, .5f));
                brkQuad = new Mesh { vertices = new[] { new Vector3(-.5f, 0, -.5f), new Vector3(.5f, 0, -.5f), new Vector3(-.5f, 0, .5f), new Vector3(.5f, 0, .5f) },
                                     uv = new[] { new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, 1), new Vector2(1, 1) }, triangles = new[] { 0, 2, 1, 1, 2, 3 } };
                brkQuad.RecalculateBounds();
                var froth = View.Land.ArtRevision >= 455 ? Shader.Find("TerraMir/Froth") : null;
                if (froth != null)
                {
                    brkTorn = true; brkCrestMat = new Material(froth) { renderQueue = 3004 }; brkCrestMat.SetVector(ColorId, new Vector4(1, 1, 1, .95f)); brkCrestMat.SetFloat("_Spent", 0);
                    brkFoamMat = new Material(froth) { renderQueue = 3003 }; brkFoamMat.SetVector(ColorId, new Vector4(fc.r, fc.g, fc.b, .6f)); brkFoamMat.SetFloat("_Spent", 1);
                }
            }
            if (blob != null)   // step U221: the shower (tchR at .6, tchVl at .08, tchG white at .5; renderOrder 4)
            {
                var rc = Lin(0xd6e4f0); tchRainMat = new Material(blob) { enableInstancing = true, renderQueue = 3004 }; tchRainMat.SetVector(ColorId, new Vector4(rc.r, rc.g, rc.b, .6f));
                var vc = Lin(0xaab6c2); tchVeilMat = new Material(blob) { enableInstancing = true, renderQueue = 3004 }; tchVeilMat.SetVector(ColorId, new Vector4(vc.r, vc.g, vc.b, .08f));
                tchRingMat = new Material(blob) { enableInstancing = true, renderQueue = 3004 }; tchRingMat.SetVector(ColorId, new Vector4(1, 1, 1, .5f));
            }
            var seeThrough = Shader.Find("TerraMir/SeeThrough");   // step U227: the waterspout's funnel (.7) and cloud (.85), see-through Lambert
            if (seeThrough != null)
            {
                vsmSegMat = new Material(seeThrough) { enableInstancing = true, renderQueue = 3004 }; vsmSegMat.SetVector(ColorId, new Vector4(1, 1, 1, .7f));
                vsmCloudMat = new Material(seeThrough) { enableInstancing = true, renderQueue = 3004 }; vsmCloudMat.SetVector(ColorId, new Vector4(1, 1, 1, .85f));
            }
            var brookShader = Shader.Find("TerraMir/Brook");   // step U261: the brook, streaked, .9; its foam see-through, .8
            if (brookShader != null) { brookMat = new Material(brookShader) { mainTexture = BrookStreaks(), renderQueue = 3002 }; brookMat.SetVector(ColorId, new Vector4(1, 1, 1, .9f)); }
            if (brookShader != null) { rdnPoolMat = new Material(brookShader) { mainTexture = brookMat.mainTexture, renderQueue = 3002 }; rdnPoolMat.SetVector(ColorId, new Vector4(1, 1, 1, .92f)); rdnPoolMesh = SpringDisc(); }   // step U425
            if (seeThrough != null) { brookFoamMat = new Material(seeThrough) { enableInstancing = true, renderQueue = 3003 }; brookFoamMat.SetVector(ColorId, new Vector4(1, 1, 1, .8f)); }
            if (blob != null) { sdpFoamMat = new Material(blob) { enableInstancing = true, renderQueue = 3003 }; sdpFoamMat.SetVector(ColorId, new Vector4(1, 1, 1, .6f)); }   // step U235
            if (blob != null) { kasSpoutMat = new Material(blob) { enableInstancing = true, renderQueue = 3003 }; var spc = Lin(0xf6f9fb); kasSpoutMat.SetVector(ColorId, new Vector4(spc.r, spc.g, spc.b, .75f)); }   // step U268: the orcas' spouts
            if (blob != null) { ktSpoutMat = new Material(blob) { renderQueue = 3003 }; ktSpoutC = Lin(Whale.SPOUT); }   // step U520: the whale's spout
            if (blob != null) hkShadowMat = new Material(blob) { renderQueue = 3002 };   // step U521: the hawk's shadow
            if (blob != null) { cndShadowMat = new Material(blob) { enableInstancing = true, renderQueue = 3002 }; cndShadowMat.SetVector(ColorId, new Vector4(0, 0, 0, Veil(.16f))); }   // step U271: the condors' shadows
            if (blob != null) { hmbWingMat = new Material(blob) { enableInstancing = true }; var hwc = Lin(0xdde8e4); hmbWingMat.SetVector(ColorId, new Vector4(hwc.r, hwc.g, hwc.b, .38f)); hmbWingMesh = Dot(1, 12); }   // step U272: the hummingbirds' wing blurs
            if (blob != null) { zhWingMat = new Material(blob) { enableInstancing = true }; var zc = Lin(0xe6e2ee); zhWingMat.SetVector(ColorId, new Vector4(zc.r, zc.g, zc.b, .5f)); }   // step U241
            if (blob != null) vypRingMat = new Material(blob) { renderQueue = 3002 };   // step U243
            if (blob != null) { var gc = Lin(0xfbfaf4); gfDownMat = new Material(blob) { enableInstancing = true }; gfDownMat.SetVector(ColorId, new Vector4(gc.r, gc.g, gc.b, 1)); }   // step U246
            if (blob != null)   // step U247
            {
                var dc = Lin(0xe6f6ff); dewBeadMat = new Material(blob) { enableInstancing = true, renderQueue = 3001 }; dewBeadMat.SetVector(ColorId, new Vector4(dc.r, dc.g, dc.b, .9f));
                dewGlintMat = new Material(blob) { enableInstancing = true, renderQueue = 3001 }; dewGlintMat.SetVector(ColorId, new Vector4(1, 1, 1, .95f));
            }
            if (blob != null) { var lc = Lin(0xe8f6ff); ltsDropMat = new Material(blob) { enableInstancing = true }; ltsDropMat.SetVector(ColorId, new Vector4(lc.r, lc.g, lc.b, 1)); }   // step U256
            if (blob != null) { var mc = Lin(0xf2fbff); mntDropMat = new Material(blob) { enableInstancing = true }; mntDropMat.SetVector(ColorId, new Vector4(mc.r, mc.g, mc.b, 1)); }   // step U253
            if (blob != null) { var pc = Lin(0xf4fbff); prbDropMat = new Material(blob) { enableInstancing = true }; prbDropMat.SetVector(ColorId, new Vector4(pc.r, pc.g, pc.b, 1)); }   // step U252
            if (blob != null) { var sc = Lin(0xfff3cf); grdMat = new Material(blob) { enableInstancing = true, renderQueue = 3002 }; grdMat.SetVector(ColorId, new Vector4(sc.r, sc.g, sc.b, .78f)); }   // step U248
            if (blob != null) { btoPuffMat = new Material(blob) { enableInstancing = true }; var tpc = Lin(0xf4f8fa); btoPuffMat.SetVector(ColorId, new Vector4(tpc.r, tpc.g, tpc.b, .6f)); vlkGlowMat = new Material(blob) { renderQueue = 3003 }; }   // steps U285 (the dolphins' spray at .6), U289 (the crater's glow)
            if (blob != null)   // step U291: the spring's steam (MeshBasic white at .3, no depth writes, renderOrder 3) and bubbles (0xeafffc)
            {
                tklSteamMat = new Material(blob) { enableInstancing = true, renderQueue = 3003 }; tklSteamMat.SetVector(ColorId, new Vector4(1, 1, 1, .3f));
                var bc = Lin(0xeafffc); tklBubbleMat = new Material(blob) { enableInstancing = true }; tklBubbleMat.SetVector(ColorId, new Vector4(bc.r, bc.g, bc.b, 1));
            }
            if (View.Land.ArtRevision >= 455 && Shader.Find("TerraMir/Lava") is Shader lava) lavaMat = new Material(lava) { renderQueue = 3001 };   // step U752
            if (halo != null) lvrGlowMat = new Material(halo) { enableInstancing = true, renderQueue = 3003 };   // step U293: the brook's glow (renderOrder 3)
            if (blob != null) { var lc = Lin(FieryBrook.SPARK); lvrSparkMat = new Material(blob) { enableInstancing = true }; lvrSparkMat.SetVector(ColorId, new Vector4(lc.r, lc.g, lc.b, 1)); }   // step U293: its sparks
            if (blob != null)   // step U294: the chameleon's pupils and tongue
            {
                var pc = Lin(0x141414); chmPupilMat = new Material(blob) { enableInstancing = true }; chmPupilMat.SetVector(ColorId, new Vector4(pc.r, pc.g, pc.b, 1));
                var tc = Lin(0xf27a9a); chmTongueMat = new Material(blob); chmTongueMat.SetVector(ColorId, new Vector4(tc.r, tc.g, tc.b, 1));
            }
            if (blob != null) { aklWakeMat = new Material(blob); aklWakeMat.SetVector(ColorId, new Vector4(1, 1, 1, .55f)); }   // step U295
            if (blob != null) { var vc = Lin(HillLightning.BOLT); vlmSegMat = new Material(blob) { enableInstancing = true, renderQueue = 3004 }; vlmSegMat.SetVector(ColorId, new Vector4(vc.r, vc.g, vc.b, 1)); }   // step U296: renderOrder 4
            var vlmShade = Shader.Find("TerraMir/Shade"); if (vlmShade != null) vlmFlashMat = new Material(vlmShade) { renderQueue = 3004 };   // step U296: no depth test, as vlmF
            if (blob != null)   // step U297: the shells (renderOrder 3), the ground glows (renderOrder 2), the spores (renderOrder 3)
            {
                glmGlowMat = new Material(blob) { enableInstancing = true, renderQueue = 3003 }; glmRingMat = new Material(blob) { enableInstancing = true, renderQueue = 3002 };
                var gc = Lin(GlowMushrooms.SPORE); glmSporeMat = new Material(blob) { enableInstancing = true, renderQueue = 3003 }; glmSporeMat.SetVector(ColorId, new Vector4(gc.r, gc.g, gc.b, .8f));
            }
            if (blob != null) { var bdc = Lin(Hippo.DROP); bgmDropMat = new Material(blob) { enableInstancing = true }; bgmDropMat.SetVector(ColorId, new Vector4(bdc.r, bdc.g, bdc.b, .85f)); }   // step U299
            if (blob != null) { var sdc = Lin(Triggerfish.DUST); spnDustMat = new Material(blob) { enableInstancing = true }; spnDustMat.SetVector(ColorId, new Vector4(sdc.r, sdc.g, sdc.b, .7f)); }   // step U329
            if (blob != null) { var fdc = Lin(Tropicbirds.SPLASH); ftnDropMat = new Material(blob) { enableInstancing = true }; ftnDropMat.SetVector(ColorId, new Vector4(fdc.r, fdc.g, fdc.b, .8f)); }   // step U331
            if (blob != null) { var ldc = Lin(TerraMir.Core.BedWatering.DROP); lvDropMat = new Material(blob) { enableInstancing = true }; lvDropMat.SetVector(ColorId, new Vector4(ldc.r, ldc.g, ldc.b, .85f)); }   // step U554
            if (blob != null) gbyBubbleMat = new Material(blob) { renderQueue = 3003 };   // step U317: the shrimp's flash bubble, its opacity set as it fades
            if (blob != null) rkbFlashMat = new Material(blob) { renderQueue = 3003 };   // step U323: the mantis shrimp's strike flash, its opacity set as it fades
            if (blob != null) { var sic = Lin(Squid.INK); sqdInkMat = new Material(blob) { enableInstancing = true }; sqdInkMat.SetVector(ColorId, new Vector4(sic.r, sic.g, sic.b, .72f)); }   // step U343
            var glgUnlit = Shader.Find("TerraMir/Unlit");   // step U342: the galago's eyes (MeshBasicMaterial, its colour per frame) and moths (0xf0ecd8 by 0xf4f0e0)
            if (glgUnlit != null) { glgEyeMat = new Material(glgUnlit); glgMothMat = new Material(glgUnlit); var gm0 = Lin(0xf0ecd8); var gm1 = Lin(0xf4f0e0); glgMothMat.SetVector(ColorId, new Vector4(gm0.r * gm1.r, gm0.g * gm1.g, gm0.b * gm1.b, 1)); }
            if (blob != null) { var rbc = Lin(BrookSpring.BUB_COL); rdnBubMat = new Material(blob) { enableInstancing = true, renderQueue = 3003 }; rdnBubMat.SetVector(ColorId, new Vector4(rbc.r, rbc.g, rbc.b, .6f)); }   // step U425 (renderOrder 3: over the pool)
            if (blob != null) { var smc = Lin(SprayRainbow.MIST_COL); sprMistMat = new Material(blob) { enableInstancing = true }; sprMistMat.SetVector(ColorId, new Vector4(smc.r, smc.g, smc.b, .28f)); }   // step U431
            if (blob != null) { var mdc = Lin(Mouflons.DUST_COL); mflDustMat = new Material(blob) { enableInstancing = true }; mflDustMat.SetVector(ColorId, new Vector4(mdc.r, mdc.g, mdc.b, .55f)); }   // step U436
            if (blob != null) { var orc = Lin(Dipper.RING_COL); olpRingMat = new Material(blob) { enableInstancing = true }; olpRingMat.SetVector(ColorId, new Vector4(orc.r, orc.g, orc.b, .6f)); }   // step U439
            { var rbs = Shader.Find("TerraMir/Rainbow"); if (rbs != null) { sprRingMat = new Material(rbs) { renderQueue = 3004 }; sprRingMesh = SprRing(); } }   // step U431 (sprRb.renderOrder 4)
            if (blob != null) { var drc = Lin(DeerDrink.RING_COL); drkRingMat = new Material(blob) { enableInstancing = true }; drkRingMat.SetVector(ColorId, new Vector4(drc.r, drc.g, drc.b, .55f)); }   // step U424
            if (blob != null) { var gsc = Lin(Gannets.SPLASH_COL); gntSplMat = new Material(blob) { enableInstancing = true }; gntSplMat.SetVector(ColorId, new Vector4(gsc.r, gsc.g, gsc.b, .85f)); }   // step U428
            if (blob != null) { var vrc = Lin(SpinnerDolphins.SPRAY); vrtRingMat = new Material(blob) { enableInstancing = true }; vrtRingMat.SetVector(ColorId, new Vector4(vrc.r, vrc.g, vrc.b, .8f)); }   // step U345
            if (blob != null) { var mlc = Lin(Sunfish.RING); molRingMat = new Material(blob) { enableInstancing = true }; molRingMat.SetVector(ColorId, new Vector4(mlc.r, mlc.g, mlc.b, .7f)); }   // step U349
            if (blob != null) { var rhc = Lin(ReefHeron.RING); rfhRingMat = new Material(blob) { enableInstancing = true }; rfhRingMat.SetVector(ColorId, new Vector4(rhc.r, rhc.g, rhc.b, .65f)); }   // step U381
            sdpLap = LapView.For(View); pskLap = LapView.For(View); seaLap = LapView.For(View); if (seaLap != null) { lumLap = new LapView[GlowingSurf.NW]; for (int k = 0; k < lumLap.Length; k++) lumLap[k] = LapView.For(View); }
            if (blob != null) { var pwc = Lin(Sanderlings.WATER_C); pskWaterMat = new Material(blob) { enableInstancing = true }; pskWaterMat.SetVector(ColorId, new Vector4(pwc.r, pwc.g, pwc.b, Sanderlings.WATER_A)); }   // step U387
            if (seeThrough != null) { var gsc = Lin(PilotWhales.SPRAY); grnSprayMat = new Material(seeThrough) { enableInstancing = true }; grnSprayMat.SetVector(ColorId, new Vector4(gsc.r, gsc.g, gsc.b, .85f)); }   // step U389
            if (blob != null) { var grc = Lin(PilotWhales.RING); grnRingMat = new Material(blob) { enableInstancing = true }; grnRingMat.SetVector(ColorId, new Vector4(grc.r, grc.g, grc.b, .6f)); }   // step U389
            if (seeThrough != null) { var sgc = Lin(Needlefish.RING); srgRingMat = new Material(seeThrough) { enableInstancing = true }; srgRingMat.SetVector(ColorId, new Vector4(sgc.r, sgc.g, sgc.b, .75f)); }   // step U413
            if (seeThrough != null) { var apc = Lin(SeaHare.INK); aplInkMat = new Material(seeThrough) { enableInstancing = true }; aplInkMat.SetVector(ColorId, new Vector4(apc.r, apc.g, apc.b, .6f)); }   // step U415
            if (seeThrough != null) { var bpc = Lin(Beekeeper.PUFF_COL); bkPuffMat = new Material(seeThrough) { enableInstancing = true }; bkPuffMat.SetVector(ColorId, new Vector4(bpc.r, bpc.g, bpc.b, .6f)); }   // step U421
            if (blob != null) { var twc = Lin(Termites.WING); trmWingMat = new Material(blob) { enableInstancing = true }; trmWingMat.SetVector(ColorId, new Vector4(twc.r, twc.g, twc.b, .85f)); }   // step U394
            if (glgUnlit != null) { var fdc = Lin(Trout.DROP_COL); frtDropMat = new Material(glgUnlit); frtDropMat.SetVector(ColorId, new Vector4(fdc.r, fdc.g, fdc.b, 1)); }   // step U423
            if (glgUnlit != null) { var vdc = Lin(SpinnerDolphins.SPRAY); vrtDropMat = new Material(glgUnlit); vrtDropMat.SetVector(ColorId, new Vector4(vdc.r, vdc.g, vdc.b, 1)); }
            if (blob != null) { var tnc = Lin(Tuna.SPRAY); tunRingMat = new Material(blob) { enableInstancing = true }; tunRingMat.SetVector(ColorId, new Vector4(tnc.r, tnc.g, tnc.b, .75f)); }   // step U351
            if (glgUnlit != null) { var tdc = Lin(Tuna.SPRAY); tunDropMat = new Material(glgUnlit); tunDropMat.SetVector(ColorId, new Vector4(tdc.r, tdc.g, tdc.b, 1)); }
            if (blob != null) { var bwc = Lin(Shearwaters.SPRAY); brvRingMat = new Material(blob) { enableInstancing = true }; brvRingMat.SetVector(ColorId, new Vector4(bwc.r, bwc.g, bwc.b, .75f)); }   // step U353
            if (glgUnlit != null) { var bdc = Lin(Shearwaters.SPRAY); brvDropMat = new Material(glgUnlit); brvDropMat.SetVector(ColorId, new Vector4(bdc.r, bdc.g, bdc.b, 1)); }
            if (blob != null) { var sfc = Lin(Sailfish.SPRAY); slfRingMat = new Material(blob) { enableInstancing = true }; slfRingMat.SetVector(ColorId, new Vector4(sfc.r, sfc.g, sfc.b, .75f)); }   // step U355
            if (blob != null) { var fzc = Lin(ManOWars.SPRAY); fzlRingMat = new Material(blob) { enableInstancing = true }; fzlRingMat.SetVector(ColorId, new Vector4(fzc.r, fzc.g, fzc.b, .7f)); }   // step U365
            if (glgUnlit != null) { var sdc = Lin(Sailfish.SPRAY); slfDropMat = new Material(glgUnlit); slfDropMat.SetVector(ColorId, new Vector4(sdc.r, sdc.g, sdc.b, 1)); }
            var lumSpark = Shader.Find("TerraMir/Spark");   // step U359: the glowing surf, added (MeshBasic, additive, no depth writes, drawn after the sea)
            if (lumSpark != null) lumMat = new Material(lumSpark) { enableInstancing = true, renderQueue = 3006 };
            if (glgUnlit != null) { var gsc = Lin(GlowSea.SPECK); glsSpeckMat = new Material(glgUnlit) { enableInstancing = true }; glsSpeckMat.SetVector(ColorId, new Vector4(gsc.r, gsc.g, gsc.b, 1)); }   // step U540: the glowing sea's specks (MeshBasic)
            if (lumSpark != null) { var ghc = Lin(GlowSea.HALO); float gho = (float)GlowSea.HALO_OPACITY; glsHaloMat = new Material(lumSpark) { enableInstancing = true, renderQueue = 3006 }; glsHaloMat.SetVector(ColorId, new Vector4(ghc.r * gho, ghc.g * gho, ghc.b * gho, 1)); }   // and halos (added at .28)
            if (halo != null) { var blc = Lin(Balloon.FLAME); blFlameMat = new Material(halo) { renderQueue = 3003 }; blFlameMat.SetVector(ColorId, new Vector4(blc.r, blc.g, blc.b, (float)Balloon.FLAME_OPACITY)); }   // step U543: the burner's flame (MeshBasic, .92)
            var knrWing = Shader.Find("TerraMir/Wing"); var knrHalo = Shader.Find("TerraMir/Halo");   // step U363: the coral bundles (unlit, a colour each) and the slick (see-through .78)
            if (knrWing != null) knrBMat = new Material(knrWing) { enableInstancing = true };
            if (knrHalo != null) knrSMat = new Material(knrHalo) { enableInstancing = true, renderQueue = 3003 };
            for (int kb = 0; kb < CoralSpawning.BN; kb++) { var knc = Lin(CoralSpawning.BundleCol(kb)); knrBC[kb] = new Vector4(knc.r, knc.g, knc.b, 1); }
            for (int kb = 0; kb < CoralSpawning.SN; kb++) { var knc = Lin(CoralSpawning.SlickCol(kb)); knrSC[kb] = new Vector4(knc.r, knc.g, knc.b, .78f); }
            knrBProps.SetVectorArray(ColorId, knrBC); knrSProps.SetVectorArray(ColorId, knrSC);
            if (knrWing != null) nplBitMat = new Material(knrWing) { enableInstancing = true };   // step U367: the urchin bits, as the bundles
            for (int kb = 0; kb < HumpheadWrasse.NB; kb++) { var nc = Lin(HumpheadWrasse.BitCol(kb)); nplDC[kb] = new Vector4(nc.r, nc.g, nc.b, 1); }
            nplDProps.SetVectorArray(ColorId, nplDC);
            var shade = Shader.Find(View.Land.ArtRevision >= 455 ? "TerraMir/CloudShade" : "TerraMir/Shade");   // steps U249, U897
            if (shade != null)
            {
                var cc = Lin(CloudShadows.COLOR);
                cshMats = new Material[CloudShadows.N];
                for (int k = 0; k < CloudShadows.N; k++) { cshMats[k] = new Material(shade) { mainTexture = CshTex(k), renderQueue = 3006 }; cshMats[k].SetVector(ColorId, new Vector4(cc.r, cc.g, cc.b, 0)); }
                cshQuad = new Mesh { vertices = new[] { new Vector3(-.5f, 0, -.5f), new Vector3(.5f, 0, -.5f), new Vector3(-.5f, 0, .5f), new Vector3(.5f, 0, .5f) },
                                     uv = new[] { new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, 1), new Vector2(1, 1) }, triangles = new[] { 0, 2, 1, 1, 2, 3 } };
                cshQuad.RecalculateBounds();
            }
            if (blob != null) { var mc = Lin(0xe8e0c8); kzMothMat = new Material(blob) { enableInstancing = true }; kzMothMat.SetVector(ColorId, new Vector4(mc.r, mc.g, mc.b, 1)); }   // step U231
            if (blob != null)   // step U229: the poplar fluff, white at .85 in the air, 0xf4f4ec at .92 on the ground, unlit
            {
                tphAirMat = new Material(blob) { enableInstancing = true }; tphAirMat.SetVector(ColorId, new Vector4(1, 1, 1, .85f));
                var fc = tphPale = Lin(0xf4f4ec); tphGroundMat = new Material(blob) { enableInstancing = true }; tphGroundMat.SetVector(ColorId, new Vector4(fc.r, fc.g, fc.b, .92f));
                var tuft = View.Land.ArtRevision >= 455 ? Shader.Find("TerraMir/Tuft") : null;   // step U744: tufts of hairs and wads of lint on quads in place of the balls (their names kept for the notebook)
                if (tuft != null && tphAirMesh != null && tphGroundMesh != null) { tphAirMat = new Material(tuft) { enableInstancing = true }; tphGroundMat = new Material(tuft) { enableInstancing = true }; tphGroundMat.SetFloat("_Flat", 1); tphAirMesh = Lint(tphAirMesh.name); tphGroundMesh = Lint(tphGroundMesh.name); }
            }
            if (blob != null)   // step U227: its streaks (white .65), spray (0xf4fbff .8) and rings (0xf2fbff .6), unlit
            {
                vsmStreakMat = new Material(blob) { enableInstancing = true, renderQueue = 3004 }; vsmStreakMat.SetVector(ColorId, new Vector4(1, 1, 1, .65f));
                var pc = Lin(0xf4fbff); vsmSprayMat = new Material(blob) { enableInstancing = true, renderQueue = 3004 }; vsmSprayMat.SetVector(ColorId, new Vector4(pc.r, pc.g, pc.b, .8f));
                var gc = Lin(0xf2fbff); vsmRingMat = new Material(blob) { enableInstancing = true, renderQueue = 3004 }; vsmRingMat.SetVector(ColorId, new Vector4(gc.r, gc.g, gc.b, .6f));
            }
            if (mesh == null) { Debug.LogError("TerraMir: critters.bytes has no hen"); enabled = false; }
        }

        readonly Mesh[] kinMesh = new Mesh[2]; readonly Matrix4x4[][] kinM = { new Matrix4x4[Hens.N], new Matrix4x4[Hens.N] }; readonly int[] kinN = new int[2];   // step U805: brown and laced hens
        SheepShearing shearing; YardRoom room;   // step U775: the farm's animals stand beside each other
        void Update() { Draws.Wild = true; try { Beasts(); } finally { Draws.Wild = false; } }
        void Beasts()
        {
            var hens = View.Hens;
            if (hens == null) return;
            View.Land.Around.Next(); hens.Update(Mathf.Min(Time.deltaTime, .1f), Time.time); if (View.Land.ArtRevision >= 455) { if (room == null) room = new YardRoom(View.Land.Underfoot, View.Land.Around, (x, z) => { TerraMath.Unwarp(x, z, out double gx, out double gz); return View.Land.Kerb(gx, gz); }, () => View.Land.Kerbs) { Banks = View.Land }; room.Step(Mathf.Min(Time.deltaTime, .1f)); }   // step U775
            int n = 0, own = 0; kinN[0] = kinN[1] = 0;
            foreach (var h in hens.List)
            {
                own++; if (h.B == null || !h.Ok) continue;
                hens.Pose(h, out double x, out double y, out double z); if (!h.Hk) room?.Of(own, ref x, ref y, ref z, .085, false, h.Rot, .33, .15);
                // three.js rotation (peck .7, rot, shiver) in XYZ order; Unity's z is mirrored, so x and y turn the other way; a hen
                // crouching from the hawk (step U521) shivers about z and is flattened
                float shiver = h.Crouch ? Mathf.Sin(Time.time * 31 + (float)h.Ph) * .05f : 0;
                var q = Quaternion.AngleAxis(-(float)(h.Peck * .7) * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis(-(float)(h.Rot + Askew(own)) * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(shiver * Mathf.Rad2Deg, Vector3.forward);
                var stand = Matrix4x4.TRS(LandView.ToWorld(x, y, z), q, h.Crouch ? new Vector3(1.1f, .82f, 1.05f) : Vector3.one); int kin = own % 3 - 2; if (kin < 0) kin += 3; if (kin < 2 && kinMesh[kin] != null) kinM[kin][kinN[kin]++] = stand; else mats[n++] = stand;
            }
            if (n > 0) Draws.Instanced(mesh, 0, mat, mats, n, null, ShadowCastingMode.On, true); for (int k = 0; k < 2; k++) if (kinN[k] > 0) Draws.Instanced(kinMesh[k], 0, mat, kinM[k], kinN[k], null, ShadowCastingMode.On, true);
            Roost();
            Strut();
            Hop();
            Graze();
            Purr();
            Bleat();
            Quack();
            Coo();
            Scamper();
            Swoop();
            Wade();
            Flit();
            Drum();
            Wheel();
            Float();
            Leap();
            Nest();
            Hoot();
            Flutter();
            Trundle();
            Circle();
            Pounce();
            Wag();
            Chirp();
            Creep();
            Buzz();
            Sprout();
            Soar();
            Peck();
            Trail();
            Swirl();
            Dive();
            Gnaw();
            Sway();
            Paddle();
            Peckers();
            Roam();
            Snout();
            Moo();
            CalfFollow();   // step U417: after the cows, as in the prototype
            KuKu();
            Trill();
            Shiny();
            Warble();
            Holt();
            Hovering();
            Thrush();
            Halcyon();
            Wagging();
            Fluting();
            Upupa();
            Sidle();
            Shag();
            Dusting();
            Peewit();
            Copper();
            Skating();
            Plunge();
            Stoop();
            Sipping();
            Rinse();
            Mob();
            Sentinel();
            Stalk();
            Courtship();
            MooseCross();
            DogBath();
            Litter();
            Tease();
            Fawning();
            Horseshoe();
            Dabble();
            Wail();
            Swarm();
            Dodge();
            Rush();
            Bask();
            Peafowl();
            Treed();
            Garshin();
            Drizzle();
            Froth();
            Pollen();
            Wisp();
            Prick();
            Shroom();
            Spout();
            Jellies();
            Fluff();
            Nut();
            Churr();
            Chip();
            Brood();
            Colony();
            Waders();
            Hollow();
            Burrows();
            Membrane();
            Roofs();
            Roding();
            Maybugs();
            Basking();
            Booming();
            Brock();
            Tassels();
            Thistles();
            Dewdrops();
            SunDrops();
            Overcast();
            MonarchStream();
            AlbatrossFlight();
            SurfBreak();
            MantaLeaps();
            FishGlide();
            Shallows();
            LotusLake();
            CapybaraSwim();
            BustardMeadow();
            RheaRun();
            OctopusInk();
            BrookFlow();
            GeyserSpout();
            SilverGrass();
            TortoiseWalk();
            IguanaShore();
            PenguinBath();
            CicadaMolt();
            OrcaPod();
            WhaleSharkSwim();
            WhaleBlow();   // step U520
            HawkOverFarm();   // step U521
            SowAndPiglets();   // step U522
            ButterflyHunt();   // step U523
            RoosterBrawl();   // step U524
            FoxDen();   // step U525
            CrowAndFox();   // step U526
            GoatKidsPlay();   // step U527
            CuckooFeed();   // step U528
            CapercaillieLek();   // step U529
            BoxingHares();   // step U530
            GrouseLek();   // step U531
            JayAcorns();   // step U532
            FieldfareFlock();   // step U533
            RookVisit();   // step U534
            WolfHowl();   // step U535
            StagFight();   // step U536
            MapleSpin();   // step U537
            WhirlSpin();   // step U538
            JackdawPerch();   // step U539
            SeaGlow();   // step U540
            BalloonFly();   // step U543
            SailRun();   // step U544
            RaftPole();   // step U546
            RowRace();   // step U547
            MarketStalls();   // step U548
            HailFall();   // step U550
            MushroomDry();   // step U552
            HammockSwing();   // step U553
            BedWater();   // step U554
            RopeWalk();   // step U555
            ResidentScenes();   // step U556 and on
            WishMark();         // step U644
            FrigateDisplay();
            CondorKettle();
            HummingbirdSip();
            ArmadilloDig();
            AnteaterFeed();
            IbisFlock();
            ToucanPerch();
            CapuchinTroop();
            TapirBath();
            CoatiTrail();
            GoldenBloom();
            JaguarWade();
            LeafcutterTrail();
            MacawLick();
            HowlerChorus();
            DolphinBreath();
            SlothClimb();
            OwlBurrows();
            HarpyNest();
            HillSmoke();
            ReefFish();
            SpringSteam();
            CrabShells();
            LavaFlow();
            ChameleonHunt();
            SharkCruise();
            SmokeLightning();   // step U296
            MushroomGlow();   // step U297
            PufferSwim();   // step U298
            HippoWallow();   // step U299
            MorayPeek();   // step U300
            ElephantBath();   // step U301
            ZebraHerd();   // step U302
            GiraffeBrowse();   // step U303
            ClownfishHome();   // step U304
            MeerkatWatch();   // step U305
            CuttlefishHover();   // step U306
            RhinoWallow();   // step U307
            DugongGraze();   // step U308
            WarthogRun();   // step U309
            WeaverNests();   // step U310
            ParrotfishBite();   // step U311
            ScarabRoll();   // step U312
            CoconutCrabClimb();   // step U313
            LionessRest();   // step U314
            GardenEelsSway();   // step U315
            ImpalasLeap();   // step U316
            GobyShrimpWork();   // step U317
            HornbillFeed();   // step U318
            StingraysGlide();   // step U319
            SecretaryBirdHunt();   // step U320
            LionfishHunt();   // step U321
            BeeEatersHunt();   // step U322
            MantisShrimpStrike();   // step U323
            BaboonsSit();   // step U324
            FlyingFoxesHang();   // step U325
            FishEagleHunt();   // step U326
            FiddlerCrabsWave();   // step U327
            JacanasOnPads();   // step U328
            TriggerfishBlows();   // step U329
            AgamasBask();   // step U330
            TropicbirdsFish();   // step U331
            SunbirdsSip();   // step U332
            CleanerStationVisit();   // step U333
            PorcupineRattles();   // step U334
            SeahorsesDance();   // step U335
            PangolinCurls();   // step U336
            GiantClamSnaps();   // step U337
            LeopardLies();   // step U338
            BarracudasStrike();   // step U339
            HeronSpreadsWings();   // step U340
            KraitBasks();   // step U341
            GalagoLeaps();   // step U342
            SquidInk();   // step U343
            HyraxesHide();   // step U344
            DolphinsSpin();   // step U345
            OkapiBrowses();   // step U346
            HatchlingsRun();   // step U347
            TuracosHop();   // step U348
            SunfishBasks();   // step U349
            ColobusLeap();   // step U350
            TunaBoil();   // step U351
            KlipspringersHop();   // step U352
            ShearwatersSkim();   // step U353
            VulturesSoar();   // step U354
            SailfishLeap();   // step U355
            MongoosesForage();   // step U356
            GhostCrabsDash();    // step U357
            AardvarkDig();       // step U358
            SurfGlow();          // step U359
            ServalPounce();      // step U360
            TangsGraze();        // step U361
            CheetahsPlay();      // step U362
            CoralsSpawn();       // step U363
            GazellesStot();      // step U364
            ManOWarsGust();      // step U365
            LovebirdsFlush();    // step U366
            WrasseCrunch();      // step U367
            GuineafowlRun();     // step U368
            HammerheadsTurn();   // step U369
            ChimpanzeesPlay();   // step U370
            MudskippersSkip();   // step U371
            TurnstonesRun();   // step U372
            CaracalHunt();   // step U373
            GeckosHunt();   // step U374
            LeopardTortoiseHide();   // step U375
            WhiteTernsNest();   // step U376
            CattleEgretsRide();   // step U377
            DrongoTrick();   // step U378
            CrabPloverHunt();   // step U379
            OxpeckersRide();   // step U380
            ReefHeronWade();   // step U381
            BatEaredFoxesHunt();   // step U382
            BrownNoddiesFlutter();   // step U383
            PiedKingfisherFish();   // step U384
            RemorasRide();   // step U385
            NileMonitorRaid();   // step U386
            SanderlingsRun();   // step U387
            OstrichesGraze();   // step U388
            PilotWhalesSwim();   // step U389
            HyenasSlink();   // step U390
            LorikeetsWhirl();   // step U391
            DikDiksBrowse();   // step U392
            FrigateRobs();   // step U393
            TermitesSwarm();   // step U394
            PigeonsPeck();   // step U395
            ShrikeImpales();   // step U396
            TurtleNests();   // step U397
            BaobabBloom();   // step U398
            JelliesPulse();   // step U399
            MousebirdsHop();   // step U400
            BoxfishBlow();   // step U401
            SandgrouseDrink();   // step U402
            SealFlick();   // step U403
            RollerTumble();   // step U404
            LobstersMarch();   // step U405
            SquirrelsShade();   // step U406
            RayDigs();   // step U407
            HamerkopBuilds();   // step U408
            TrumpetfishRides();   // step U409
            SengisSweep();   // step U410
            SeaCucumberCrawls();   // step U411
            QueleasRoll();   // step U412
            NeedlefishSkip();   // step U413
            KuduBound();   // step U414
            SeaHareInk();   // step U415
            WildDogsRun();   // step U416
            ColonyFly();   // step U418
            RedDeerGraze();   // step U419
            ApiaryBeesFly();   // step U420
            BeekeeperWork();   // step U421
            BirdWatcherLook();   // step U422
            TroutLeap();   // step U423
            DeerAtBrook();   // step U424
            SpringPool();   // step U425
            SealsLie();   // step U426
            SkuaRobs();   // step U427
            GannetsDive();   // step U428
            EidersSwim();   // step U429
            ChickJumps();   // step U430
            RainbowInSpray();   // step U431
            OwlOnTheRock();   // step U432
            BearAtTheFall();   // step U434
            OttersFloat();   // step U435
            MouflonsDuel();   // step U436
            PeregrinesPass();   // step U437
            PikasHay();   // step U438
            DipperDives();   // step U439
            LambsFrolic();   // step U440: after the sheep, as in the prototype
            BroodWalks();   // step U441
            AntsRun();   // step U442
        }

        // updateNight117's drawing (ngD, YXZ: pitch, then the turn; z mirrored: both turn the other way) at 2; the throat puffed
        // out .024 up and .08 ahead; the wings, turned only, while it flies. No shadows, as in the prototype
        void Warble()
        {
            var ng = View.Nightingale;
            if (ng == null || ngMesh == null || ngThroatMesh == null || ngWingMesh == null) return;
            ng.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!ng.Shown) return;
            var pos = LandView.ToWorld(ng.X, ng.Y, ng.Z);
            var turn = Quaternion.AngleAxis(-(float)ng.Rot * Mathf.Rad2Deg, Vector3.up);
            var q = turn * Quaternion.AngleAxis(-(float)ng.Pitch * Mathf.Rad2Deg, Vector3.right);
            float s = (float)Nightingale.SCALE;
            Draws.One(Forge.Aloft(ngMesh, ng.Fly), Matrix4x4.TRS(pos, q, Vector3.one * s), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (ng.Throat > 0) Draws.One(ngThroatMesh, Matrix4x4.TRS(pos, q, Vector3.one) * Matrix4x4.TRS(new Vector3(0, .024f, -.08f), Quaternion.identity, Vector3.one * s * (.8f + .7f * (float)ng.Throat)), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (ng.Fly) Draws.One(ngWingMesh, Matrix4x4.TRS(pos, turn, new Vector3(s * (float)ng.Wing, s, s)), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // updateOriole172's drawing (ivD, YXZ: pitch, the turn; z mirrored: both the other way) at 1.6, 1.6 × stretch, 1.6; the
        // wings while it flies, flicking. Both cast shadows, as in the prototype
        void Fluting()
        {
            var iv = View.Oriole;
            if (iv == null || ivMesh == null || ivWingMesh == null) return;
            iv.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!iv.Shown) return;
            float s = (float)Oriole.SCALE;
            var pos = LandView.ToWorld(iv.X, iv.Y, iv.Z);
            var q = Quaternion.AngleAxis(-(float)iv.Rot * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)iv.Pitch * Mathf.Rad2Deg, Vector3.right);
            Draws.One(Forge.Aloft(ivMesh, iv.Fly), Matrix4x4.TRS(pos, q, new Vector3(s, s * (float)iv.Stretch, s)), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            if (iv.Fly) Draws.One(ivWingMesh, Matrix4x4.TRS(pos, q, new Vector3(s * (float)iv.Flick, s, s)), mat, 0, null, 0, null, ShadowCastingMode.On, true);
        }

        // updateLoon272's drawing (z mirrored: turns and pitches the other way, offsets along z negated): the drops at their places,
        // sized; the loon (not under water, not deeper than .12) at its warped place on the water turned and pitched; its head at
        // (0, .035, .1) bent against the pitch with its nod, then shaken; while its wings beat, each at (±.05, .045, .02) turned (π
        // for the left one), raised about z (as it is) and spread. Bird, head and wings cast shadows, as in the prototype
        void Wail()
        {
            var ln = View.Loon;
            if (ln == null || gagMesh == null || gagHeadMesh == null || gagWingMesh == null || gagDropMesh == null) return;
            float t = Time.time;
            ln.Update(Mathf.Min(Time.deltaTime, .1f), t, Waterwheel.WaterY(t));
            foreach (var d in ln.DropAt)
                Draws.One(gagDropMesh, Matrix4x4.TRS(LandView.ToWorld(d[0], d[1], d[2]), Quaternion.identity, Vector3.one * (float)d[3]), mat, 0, null, 0, null, ShadowCastingMode.Off, false);
            if (!ln.Shown) return;
            var a = ln.BodyAt();
            var body = Matrix4x4.TRS(LandView.ToWorld(a[0], a[1], a[2]), Quaternion.AngleAxis(-(float)a[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)a[4] * Mathf.Rad2Deg, Vector3.right), Vector3.one);
            Draws.One(gagMesh, body, mat, 0, null, 0, null, ShadowCastingMode.On, true);
            var head = body * Matrix4x4.TRS(new Vector3(0, .035f, -.1f), Quaternion.AngleAxis(-(float)(-ln.P * .85 + ln.Nod) * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis(-(float)ln.Sh * Mathf.Rad2Deg, Vector3.up), Vector3.one);
            Draws.One(gagHeadMesh, head, mat, 0, null, 0, null, ShadowCastingMode.On, true);
            if (ln.Wg > .05)
                for (int sd = -1; sd <= 1; sd += 2)
                {
                    var wing = body * Matrix4x4.Translate(new Vector3(sd * .05f, .045f, -.02f)) * Matrix4x4.Rotate(Quaternion.AngleAxis(sd > 0 ? 0f : -180f, Vector3.up))
                               * Matrix4x4.Rotate(Quaternion.AngleAxis((float)((.15 + .75 * ln.Fl) * ln.Wg) * Mathf.Rad2Deg, Vector3.forward)) * Matrix4x4.Scale(new Vector3((float)ln.Wg, 1, 1));
                    Draws.One(gagWingMesh, wing, mat, 0, null, 0, null, ShadowCastingMode.On, true);
                }
        }

        // updatePvl330's drawing (z mirrored: turns and pitches the other way, offsets along z negated): the peacock at his warped place
        // turned, at his size; each feather of his fan at the pivot on him, tilted about x, turned about z (as it is), pushed back
        // and sized; the hen (YXZ: turned, pitched) at hers; her head at (0, .21, .05) on her, pitched as she pecks. All cast
        // shadows, as in the prototype
        void Peafowl()
        {
            var pv = View.Peacock;
            if (pv == null || pvlMesh == null || pvlFeatherMesh == null || pvlHenMesh == null || pvlHenHeadMesh == null) return;
            pv.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!pv.Shown) return;
            var b = pv.Bird;
            var body = Matrix4x4.TRS(LandView.ToWorld(b[0], b[1], b[2]), Quaternion.AngleAxis(-(float)b[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)b[4]);
            Draws.One(pvlMesh, body, mat, 0, null, 0, null, ShadowCastingMode.On, true);
            var fan = body * Matrix4x4.Translate(new Vector3((float)Peacock.PV[0], (float)Peacock.PV[1], -(float)Peacock.PV[2])) * Matrix4x4.Rotate(Quaternion.AngleAxis(-(float)pv.Tilt * Mathf.Rad2Deg, Vector3.right));
            for (int n = 0; n < Peacock.NF; n++)
            {
                var f = fan * Matrix4x4.Rotate(Quaternion.AngleAxis((float)pv.Th[n] * Mathf.Rad2Deg, Vector3.forward)) * Matrix4x4.TRS(new Vector3(0, 0, -(float)pv.Dz0[n]), Quaternion.identity, new Vector3((float)pv.Ls[n], (float)pv.Ly[n], (float)pv.Ls[n]));
                Draws.One(pvlFeatherMesh, f, mat, 0, null, 0, null, ShadowCastingMode.On, true);
            }
            var h = pv.Hen;
            var hen = Matrix4x4.TRS(LandView.ToWorld(h[0], h[1], h[2]), Quaternion.AngleAxis(-(float)h[4] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)h[3] * Mathf.Rad2Deg, Vector3.right), Vector3.one * (float)h[5]);
            Draws.One(pvlHenMesh, hen, mat, 0, null, 0, null, ShadowCastingMode.On, true);
            Draws.One(pvlHenHeadMesh, hen * Matrix4x4.Translate(new Vector3(0, .21f, -.05f)) * Matrix4x4.Rotate(Quaternion.AngleAxis(-(float)(1.35 * pv.Peck) * Mathf.Rad2Deg, Vector3.right)), mat, 0, null, 0, null, ShadowCastingMode.On, true);
        }

        // bogTex as a disc in the XY plane: the radial gradient's alpha (1 at the centre, .75 at .18, .18 at .5, nothing at the rim)
        // in the vertex colours
        static Mesh Radial(float r, int n)
        {
            float[] rr = { .18f, .5f, 1 }, al = { .75f, .18f, 0 };
            var v = new Vector3[1 + 3 * n]; var col = new Color[v.Length]; var tri = new int[n * 15];
            v[0] = Vector3.zero; col[0] = Color.white;
            for (int ring = 0; ring < 3; ring++)
                for (int k = 0; k < n; k++)
                {
                    float a = 2 * Mathf.PI * k / n;
                    v[1 + ring * n + k] = new Vector3(Mathf.Cos(a) * r * rr[ring], Mathf.Sin(a) * r * rr[ring], 0);
                    col[1 + ring * n + k] = new Color(al[ring], al[ring], al[ring], 1);
                }
            int o = 0;
            for (int k = 0; k < n; k++)
            {
                int k1 = (k + 1) % n;
                tri[o++] = 0; tri[o++] = 1 + k1; tri[o++] = 1 + k;
                for (int ring = 0; ring < 2; ring++)
                {
                    int a = 1 + ring * n + k, b = 1 + ring * n + k1, c = 1 + (ring + 1) * n + k, d = 1 + (ring + 1) * n + k1;
                    tri[o++] = a; tri[o++] = b; tri[o++] = d;
                    tri[o++] = a; tri[o++] = d; tri[o++] = c;
                }
            }
            var m = new Mesh { name = "Wisp glow" };
            m.vertices = v; m.colors = col; m.triangles = tri;
            m.RecalculateBounds();
            return m;
        }

        // step U1138: animals of one scene that are drawn by their matrices alone keep out of one another too (Core/Berths). Each is a bar so long and so thick for a model of size 1, along its model's z; most: no further aside than this. One that flies needs no room
        Berths puffinRoom;
        void Give(ref Berths room, Matrix4x4[] m, int n, float length, float thick, float most)
        {
            if (View.Land.ArtRevision < 455 || n < 1) return; room ??= new Berths(View.Land, 24, length, thick, false, most) { Seen = true };
            for (int k = 0; k < n; k++)
            {
                var q = m[k]; Vector3 way = q.GetColumn(2); double x = q.m03, z = -q.m23; bool down = q.m13 < View.Land.Underfoot(x, z) + .12; double up = room.At(k, ref x, ref z, System.Math.Atan2(way.x, -way.z), down, false, way.magnitude); q.m03 = (float)x; q.m23 = -(float)z; q.m13 += (float)up; m[k] = q;
            }
            room.Part(Mathf.Min(Time.deltaTime, .1f));
        }

        // updatePuffin267's drawing (pfnD0, YXZ; z mirrored: pitch and the turn the other way): each bird at its size, its wings at
        // (0, .072, 0) on it, the second mirrored, turned about y; the fish in the beak on the bird; the burrows at their size. The
        // birds cast shadows; the rest don't, as in the prototype
        void Burrows()
        {
            var pf = View.Puffins;
            if (pf == null || pfnMesh == null || pfnWingMesh == null || pfnFishMesh == null || pfnHoleMesh == null) return;
            pf.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            for (int k = 0; k < pf.NHoles; k++)
            {
                var h = pf.HoleAt[k];
                Draws.One(pfnHoleMesh, Matrix4x4.TRS(LandView.ToWorld(h[0], h[1], h[2]), Quaternion.identity, Vector3.one * (float)h[3]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            if (pf.NBodies == 0) return;
            var bodies = new Matrix4x4[pf.NBodies];
            for (int k = 0; k < pf.NBodies; k++)
            {
                var a = pf.BodyAt[k];
                var q = Quaternion.AngleAxis(-(float)a[4] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)a[3] * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis((float)a[5] * Mathf.Rad2Deg, Vector3.forward);
                bodies[k] = Matrix4x4.TRS(LandView.ToWorld(a[0], a[1], a[2]), q, Vector3.one * (float)a[6]);
            }
            Give(ref puffinRoom, bodies, pf.NBodies, .115f, .070f, .22f); for (int k = 0; k < pf.NBodies; k++) Draws.One(pfnMesh, bodies[k], mat, 0, null, 0, null, ShadowCastingMode.On, true);
            for (int k = 0; k < pf.NWings; k++)
            {
                var root = bodies[pf.WingOf[k]] * Matrix4x4.Translate(new Vector3(0, .072f, 0));
                var flap = Matrix4x4.Rotate(Quaternion.AngleAxis(-(float)pf.WingA[k] * Mathf.Rad2Deg, Vector3.up));
                Draws.One(pfnWingMesh, root * flap, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                Draws.One(pfnWingMesh, root * Matrix4x4.Scale(new Vector3(-1, 1, 1)) * flap, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            for (int k = 0; k < pf.NFish; k++) Draws.One(pfnFishMesh, bodies[pf.FishOf[k]], mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // updateSnake169's drawing (uzD; z mirrored: a bead's quaternion x and y the other way, the head's pitch and turn the other
        // way): each bead at its place, turned to the one before, sized; the head turned and pitched, its size; the tongue turned as the
        // head. The beads and the head cast shadows; the tongue doesn't, as in the prototype
        void Basking()
        {
            var uz = View.Snake;
            if (uz == null || uzBeadMesh == null || uzHeadMesh == null || uzTongueMesh == null) return;
            uz.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!uz.Shown) return;
            for (int k = 0; k < Snake.N; k++)
            {
                var a = uz.BeadAt[k];
                Draws.One(uzBeadMesh, Matrix4x4.TRS(LandView.ToWorld(a[0], a[1], a[2]), new Quaternion(-(float)a[3], -(float)a[4], (float)a[5], (float)a[6]), new Vector3((float)a[7], (float)a[8], (float)a[9])), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            }
            var h = uz.HeadAt;
            var turn = Quaternion.AngleAxis(-(float)h[4] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)h[3] * Mathf.Rad2Deg, Vector3.right);
            Draws.One(uzHeadMesh, Matrix4x4.TRS(LandView.ToWorld(h[0], h[1], h[2]), turn, Vector3.one * (float)h[5]), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            if (uz.TongueOn)
            {
                var g = uz.TongueAt;
                Draws.One(uzTongueMesh, Matrix4x4.TRS(LandView.ToWorld(g[0], g[1], g[2]), turn, new Vector3((float)g[3], (float)g[4], (float)g[5])), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
        }

        // updateLynx151's drawing (lxA: T·Ry·Rx·S(2); z mirrored: turns about y and x the other way, the hips' z too): the body,
        // then each leg at its hip swung about x and squashed as it crouches. They cast shadows, as in the prototype
        void Tassels()
        {
            var lx = View.Lynx;
            if (lx == null || lxMesh == null || lxLegMesh == null) return;
            lx.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!lx.Shown) return;
            var a = lx.BodyAt;
            var body = Matrix4x4.TRS(LandView.ToWorld(a[0], a[1], a[2]), Quaternion.AngleAxis(-(float)a[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)a[4] * Mathf.Rad2Deg, Vector3.right), Vector3.one * (float)Lynx.SC);
            Draws.One(lxMesh, body, mat, 0, null, 0, null, ShadowCastingMode.On, true);
            for (int k = 0; k < 4; k++)
            {
                var h = Lynx.HIP[k];
                var leg = body * Matrix4x4.Translate(new Vector3((float)h[0], (float)h[1], -(float)h[2])) * Matrix4x4.Rotate(Quaternion.AngleAxis(-(float)lx.LegA[k] * Mathf.Rad2Deg, Vector3.right)) * Matrix4x4.Scale(new Vector3(1, (float)lx.LegY, 1));
                Draws.One(lxLegMesh, leg, mat, 0, null, 0, null, ShadowCastingMode.On, true);
            }
        }

        // updateSunRain231's drawing (grdD, XYZ; z mirrored: the tilt about x the other way, about z as it is): the streaks, all
        // slanted with the wind, unlit and see-through, no shadows
        void SunDrops()
        {
            var sh = View.SunShower;
            if (sh == null || grdMesh == null || grdMat == null) return;
            sh.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (sh.NStreak == 0 || View.Land.ArtRevision >= 455) return;      // step U1136: WeatherView lets real rain fall, with the sun in it
            var q = Quaternion.AngleAxis(-(float)sh.Lean[0] * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis((float)sh.Lean[1] * Mathf.Rad2Deg, Vector3.forward);
            for (int k = 0; k < sh.NStreak; k++)
            {
                var o = sh.StreakAt[k];
                grdM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), q, Vector3.one);
            }
            Draws.Instanced(grdMesh, 0, grdMat, grdM, sh.NStreak, null, ShadowCastingMode.Off, false);
        }

        // updateDew232's drawing (rsaD; z mirrored): the beads, unlit and see-through; the glints as four-point stars facing the camera
        // (turned with it, spun about the view axis), no shadows
        void Dewdrops()
        {
            var dw = View.Dew;
            if (dw == null || dewBeadMesh == null || dewGlintMesh == null || dewBeadMat == null || dewGlintMat == null) return;
            dw.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            Vector3 lens = View.Land.ArtRevision >= 455 && Camera.main != null ? Camera.main.transform.position : Vector3.up * 1e4f;      // step U1013: beside one on a walk the beads were as large as marbles
            for (int k = 0; k < dw.NBead; k++)
            {
                var o = dw.BeadAt[k]; var at = LandView.ToWorld(o[0], o[1], o[2]);
                dewBM[k] = Matrix4x4.TRS(at, Quaternion.identity, Vector3.one * ((float)o[3] * Fine(at, 8, .30f)));
            }
            if (dw.NBead > 0) Draws.Instanced(dewBeadMesh, 0, dewBeadMat, dewBM, dw.NBead, null, ShadowCastingMode.Off, false);
            if (dw.NGlint == 0 || Camera.main == null) return;
            var face = Camera.main != null ? Camera.main.transform.rotation : Quaternion.identity;
            for (int k = 0; k < dw.NGlint; k++)
            {
                var o = dw.GlintAt[k];
                var at = LandView.ToWorld(o[0], o[1], o[2]); dewGM[k] = Matrix4x4.TRS(at, face * Quaternion.AngleAxis((float)o[3] * Mathf.Rad2Deg, Vector3.forward), Vector3.one * ((float)o[4] * Fine(at, 6, .45f)));
            }
            Draws.Instanced(dewGlintMesh, 0, dewGlintMat, dewGM, dw.NGlint, null, ShadowCastingMode.Off, false);
            float Fine(Vector3 at, float whole, float least) => Mathf.Clamp((at - lens).magnitude / whole, least, 1);
        }

        // updateGoldfinch247's drawing (gfD, YXZ; z mirrored: turns about y and x the other way, about z as it is): the thistle's
        // plants turned and swaying in the wind, stretched up as they grow; the heads and the seed heads sized as they grow; each bird
        // turned and tilted as it pecks; its wings .035 up on it while it flies, flapping about z. Plants, heads and birds cast
        // shadows, the wings not, as in the prototype. The bits of down are unlit, off-white
        void Thistles()
        {
            var gf = View.Goldfinch;
            if (gf == null || thPlantMesh == null || thHeadMesh == null || thSeedMesh == null || gfMesh == null || gfWLMesh == null || gfWRMesh == null) return;
            gf.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            float th = (float)Goldfinch.TH_SC, sc = (float)Goldfinch.SC;
            for (int k = 0; k < gf.NPlant; k++)
            {
                var a = gf.PlantAt[k];
                var q = Quaternion.AngleAxis(-(float)a[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)a[4] * Mathf.Rad2Deg, Vector3.forward);
                Draws.One(thPlantMesh, Matrix4x4.TRS(LandView.ToWorld(a[0], a[1], a[2]), q, new Vector3(th, th * (float)a[5], th)), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            }
            for (int k = 0; k < gf.NHead; k++)
            {
                var a = gf.HeadAt[k];
                Draws.One(thHeadMesh, Matrix4x4.TRS(LandView.ToWorld(a[0], a[1], a[2]), Quaternion.identity, Vector3.one * (float)a[3]), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            }
            for (int k = 0; k < gf.NSeed; k++)
            {
                var a = gf.SeedAt[k];
                Draws.One(thSeedMesh, Matrix4x4.TRS(LandView.ToWorld(a[0], a[1], a[2]), Quaternion.identity, Vector3.one * (float)a[3]), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            }
            for (int k = 0; k < gf.NBird; k++)
            {
                var a = gf.BirdAt[k];
                var q = Quaternion.AngleAxis(-(float)a[4] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)a[3] * Mathf.Rad2Deg, Vector3.right);
                Draws.One(Forge.Aloft(gfMesh, Spread(a, gf.WingAt, gf.NWing, sc)), Matrix4x4.TRS(LandView.ToWorld(a[0], a[1], a[2]), q, Vector3.one * sc), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            }
            for (int k = 0; k < gf.NWing; k++)
            {
                var a = gf.WingAt[k];
                var y = Quaternion.AngleAxis(-(float)a[3] * Mathf.Rad2Deg, Vector3.up);
                var at = LandView.ToWorld(a[0], a[1], a[2]);
                Draws.One(gfWLMesh, Matrix4x4.TRS(at, y * Quaternion.AngleAxis((float)a[4] * Mathf.Rad2Deg, Vector3.forward), Vector3.one * sc), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                Draws.One(gfWRMesh, Matrix4x4.TRS(at, y * Quaternion.AngleAxis(-(float)a[4] * Mathf.Rad2Deg, Vector3.forward), Vector3.one * sc), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            if (gfDownMesh == null || gfDownMat == null) return;
            if (View.Land.ArtRevision >= 455 && gf.NDown > 0)      // step U1096: parachutes, no hexagons
            {
                int n = Mathf.Min(gf.NDown, sceneM.Length); for (int k = 0; k < n; k++) { var a = gf.DownAt[k]; sceneM[k] = Matrix4x4.TRS(LandView.ToWorld(a[0], a[1], a[2]), Quaternion.identity, Vector3.one * (float)a[3]); }
                if (down.Draw(DownView.THISTLE, sceneM, n)) return;
            }
            for (int k = 0; k < gf.NDown; k++)
            {
                var a = gf.DownAt[k];
                Draws.One(gfDownMesh, Matrix4x4.TRS(LandView.ToWorld(a[0], a[1], a[2]), Quaternion.identity, Vector3.one * (float)a[3]), gfDownMat, 0, null, 0, null, ShadowCastingMode.Off, false);
            }
        }

        // updateBadger140's drawing (dummy; z mirrored: turns about y and x the other way): the sett turned and sized as it fades; the
        // badger turned and sized, its head down about (0, .06, .1) as it digs and sniffs. Both cast shadows, as in the prototype. Its
        // clods fly with the boars' (Snout)
        void Brock()
        {
            var bd = View.Badger;
            if (bd == null || bdgMesh == null || bdgSettMesh == null) return;
            bd.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (bd.SettOn)
            {
                var s = bd.SettAt;
                Draws.One(bdgSettMesh, Matrix4x4.TRS(LandView.ToWorld(s[0], s[1], s[2]), Quaternion.AngleAxis(-(float)s[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)s[4]), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            }
            if (!bd.Shown) return;
            var a = bd.BodyAt;
            var m = Matrix4x4.TRS(LandView.ToWorld(a[0], a[1], a[2]), Quaternion.AngleAxis(-(float)a[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)a[4])
                * Matrix4x4.Translate(new Vector3(0, .06f, -.1f)) * Matrix4x4.Rotate(Quaternion.AngleAxis(-(float)a[5] * Mathf.Rad2Deg, Vector3.right)) * Matrix4x4.Translate(new Vector3(0, -.06f, .1f));
            Draws.One(bdgMesh, m, mat, 0, null, 0, null, ShadowCastingMode.On, true);
        }

        // updateBittern176's drawing (vpD: T·Ry·Rz(sway)·S, XYZ; z mirrored: the turn and the pitches the other way, the sway as it
        // is): the legs while it stands, the body pitched about its middle (.17 up) and pumped, the neck on it, the wings while it
        // flies; all cast a shadow, as in the prototype. The ripple ring lies on the water, white, fading as it spreads
        void Booming()
        {
            var vp = View.Bittern;
            if (vp == null || vypLegsMesh == null || vypBodyMesh == null || vypNeckMesh == null || vypWingMesh == null) return;
            vp.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!vp.Shown) return;
            var a = vp.At;
            var d = Matrix4x4.TRS(LandView.ToWorld(a[0], a[1], a[2]), Quaternion.AngleAxis(-(float)a[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)a[4] * Mathf.Rad2Deg, Vector3.forward), Vector3.one * (float)Bittern.SC);
            var body = d * Matrix4x4.Translate(new Vector3(0, .17f, 0)) * Matrix4x4.Rotate(Quaternion.AngleAxis(-(float)a[5] * Mathf.Rad2Deg, Vector3.right)) * Matrix4x4.Translate(new Vector3(0, -.17f, 0))
                * Matrix4x4.Scale(new Vector3(1 + .06f * (float)a[6], 1 - .05f * (float)a[6], 1));
            var neck = body * Matrix4x4.Translate(new Vector3(0, .21f, -.06f)) * Matrix4x4.Rotate(Quaternion.AngleAxis(-(float)a[7] * Mathf.Rad2Deg, Vector3.right)) * Matrix4x4.Scale(new Vector3((float)a[9], (float)a[8], (float)a[9]));
            if (vp.LegsOn) Draws.One(vypLegsMesh, d, mat, 0, null, 0, null, ShadowCastingMode.On, true);
            Draws.One(Forge.Aloft(vypBodyMesh, vp.WingOn), body, mat, 0, null, 0, null, ShadowCastingMode.On, true);
            Draws.One(vypNeckMesh, neck, mat, 0, null, 0, null, ShadowCastingMode.On, true);
            if (vp.WingOn) Draws.One(vypWingMesh, body * Matrix4x4.Scale(new Vector3((float)vp.WingW, 1, 1)), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            if (!vp.RingOn || vypRingMesh == null || vypRingMat == null) return;
            var r = vp.RingAt;
            vypProps.SetVector(ColorId, new Vector4(1, 1, 1, Mathf.Max(0, (float)r[4])));
            Draws.One(vypRingMesh, Matrix4x4.TRS(LandView.ToWorld(r[0], r[1], r[2]), Quaternion.identity, Vector3.one * (float)r[3]), vypRingMat, 0, null, 0, vypProps, ShadowCastingMode.Off, false);
        }

        // updateChafer158's drawing (zhA: T·Ry·Rx(-nose)·S; z mirrored: the turn and the tilt the other way): each beetle at its size;
        // each wing at (±.004, .005, .004) on it, the left mirrored, turned .35 about y and beating about z, pale and see-through.
        // Nothing casts a shadow, as in the prototype
        void Maybugs()
        {
            var zh = View.Chafers;
            if (zh == null || zhMesh == null || zhWingMesh == null) return;
            zh.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (zh.NBodies == 0) return;
            var bodies = new Matrix4x4[zh.NBodies];
            for (int k = 0; k < zh.NBodies; k++)
            {
                var a = zh.BodyAt[k];
                bodies[k] = Matrix4x4.TRS(LandView.ToWorld(a[0], a[1], a[2]), Quaternion.AngleAxis(-(float)a[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)a[4] * Mathf.Rad2Deg, Vector3.right), Vector3.one * (float)Chafers.SC);
                Draws.One(zhMesh, bodies[k], mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            if (zhWingMat == null) return;
            var turn = Matrix4x4.Rotate(Quaternion.AngleAxis(-.35f * Mathf.Rad2Deg, Vector3.up));
            for (int k = 0; k < zh.NWings; k++)
            {
                int sd = zh.WingSd[k];
                var root = bodies[zh.WingOf[k]] * Matrix4x4.Translate(new Vector3(sd * .004f, .005f, -.004f));
                if (sd < 0) root = root * Matrix4x4.Scale(new Vector3(-1, 1, 1));
                Draws.One(zhWingMesh, root * turn * Matrix4x4.Rotate(Quaternion.AngleAxis((float)zh.WingFl[k] * Mathf.Rad2Deg, Vector3.forward)), zhWingMat, 0, null, 0, null, ShadowCastingMode.Off, false);
            }
        }

        // updateWoodcock162's drawing (vdA: T·Ry·Rx(.1)·S; z mirrored: the turn and the tilt the other way): the bird at its size, its
        // left wing at (-.03, .012, .005) on it beating -WingA about z, the right at (.03, .012, .005) beating WingA. Nothing casts a
        // shadow, as in the prototype
        void Roding()
        {
            var vd = View.Woodcock;
            if (vd == null || vdkMesh == null || vdkWLMesh == null || vdkWRMesh == null) return;
            vd.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!vd.Shown) return;
            var a = vd.BodyAt;
            var body = Matrix4x4.TRS(LandView.ToWorld(a[0], a[1], a[2]), Quaternion.AngleAxis(-(float)a[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-.1f * Mathf.Rad2Deg, Vector3.right), Vector3.one * (float)Woodcock.SC);
            float wa = (float)vd.WingA * Mathf.Rad2Deg;
            Draws.One(vdkMesh, body, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            Draws.One(vdkWLMesh, body * Matrix4x4.Translate(new Vector3(-.03f, .012f, -.005f)) * Matrix4x4.Rotate(Quaternion.AngleAxis(-wa, Vector3.forward)), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            Draws.One(vdkWRMesh, body * Matrix4x4.Translate(new Vector3(.03f, .012f, -.005f)) * Matrix4x4.Rotate(Quaternion.AngleAxis(wa, Vector3.forward)), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // updateSwifts189's drawing (dummy, YXZ; z mirrored: pitch and the turn the other way): each swift turned, pitched and banked,
        // its wings flickering in the size across. They cast no shadow, as in the prototype
        void Roofs()
        {
            var sf = View.Swifts;
            if (sf == null || sfMesh == null) return;
            sf.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            for (int k = 0; k < sf.NBirds; k++)
            {
                var a = sf.BirdAt[k];
                var q = Quaternion.AngleAxis(-(float)a[4] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)a[3] * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis((float)a[5] * Mathf.Rad2Deg, Vector3.forward);
                Draws.One(sfMesh, Matrix4x4.TRS(LandView.ToWorld(a[0], a[1], a[2]), q, new Vector3((float)a[6], (float)a[7], (float)a[7])), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
        }

        // updateGlider222's drawing (ltgD at the page's quaternion; z mirrored: its x and y the other way): the squirrel at its size,
        // its skin on it scaled across and along as wide as it is spread; the hollow turned about y at .85 of the size. The squirrel
        // casts a shadow; the skin and the hollow don't, as in the prototype
        void Membrane()
        {
            var gl = View.Glider;
            if (gl == null || ltgMesh == null || ltgWingMesh == null || ltgHoleMesh == null) return;
            gl.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (gl.HoleOn)
            {
                var h = gl.HoleAt;
                Draws.One(ltgHoleMesh, Matrix4x4.TRS(LandView.ToWorld(h[0], h[1], h[2]), Quaternion.AngleAxis(-(float)h[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)(Glider.SC * .85)), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            if (!gl.Shown) return;
            var a = gl.BodyAt;
            var body = Matrix4x4.TRS(LandView.ToWorld(a[0], a[1], a[2]), new Quaternion(-(float)a[3], -(float)a[4], (float)a[5], (float)a[6]), Vector3.one * (float)Glider.SC);
            Draws.One(ltgMesh, body, mat, 0, null, 0, null, ShadowCastingMode.On, true);
            if (gl.WingOn) Draws.One(ltgWingMesh, body * Matrix4x4.Scale(new Vector3((float)gl.WingS[0], 1, (float)gl.WingS[1])), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // updateGoldeneye264's drawing (gglD0, YXZ; z mirrored: pitch and the turn the other way): the duck at her size, her wings
        // at (0, .06, 0) on her, the second mirrored, beating about z; each duckling the same at its size; the hole turned about y. The
        // duck and the ducklings cast shadows; the wings and the hole don't, as in the prototype
        void Hollow()
        {
            var gg = View.Goldeneye;
            if (gg == null || gglMesh == null || gglWingMesh == null || gglDuckMesh == null || gglHoleMesh == null) return;
            gg.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!gg.Shown) return;
            var o = gg.DuckAt;
            var body = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[4] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis((float)o[5] * Mathf.Rad2Deg, Vector3.forward), Vector3.one * (float)o[6]);
            Draws.One(Forge.Aloft(gglMesh, gg.WingOn), body, mat, 0, null, 0, null, ShadowCastingMode.On, true);
            if (gg.WingOn)
            {
                var root = body * Matrix4x4.Translate(new Vector3(0, .06f, 0));
                var flap = Matrix4x4.Rotate(Quaternion.AngleAxis((float)gg.WingA * Mathf.Rad2Deg, Vector3.forward));
                Draws.One(gglWingMesh, root * flap, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                Draws.One(gglWingMesh, root * Matrix4x4.Scale(new Vector3(-1, 1, 1)) * flap, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            for (int k = 0; k < gg.NDrawn; k++)
            {
                var a = gg.DuckletAt[k];
                var q = Quaternion.AngleAxis(-(float)a[4] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)a[3] * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis((float)a[5] * Mathf.Rad2Deg, Vector3.forward);
                Draws.One(gglDuckMesh, Matrix4x4.TRS(LandView.ToWorld(a[0], a[1], a[2]), q, Vector3.one * (float)a[6]), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            }
            var h = gg.HoleAt;
            Draws.One(gglHoleMesh, Matrix4x4.TRS(LandView.ToWorld(h[0], h[1], h[2]), Quaternion.AngleAxis(-(float)h[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)h[4]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // updateSandpiper214's drawing (sdpD, YXZ; z mirrored: pitch and the turn the other way): each bird turned, pitched and
        // banked at its size; the wings of those in the air the same, as wide as their beat; the wave's foam turned about y, as long as
        // it shows, unlit white at .6. Nothing casts a shadow, as in the prototype
        void Waders()
        {
            var sd = View.Sandpipers;
            if (sd == null || sdpMesh == null || sdpWingMesh == null || sdpFoamMesh == null) return;
            sd.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            for (int k = 0; k < sd.NBodies; k++)
            {
                var a = sd.BodyAt[k];
                var q = Quaternion.AngleAxis(-(float)a[4] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)a[3] * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis((float)a[5] * Mathf.Rad2Deg, Vector3.forward);
                Draws.One(Forge.Aloft(sdpMesh, Spread(a, sd.WingAt, sd.NWings, a[6])), Matrix4x4.TRS(LandView.ToWorld(a[0], a[1], a[2]), q, Vector3.one * (float)a[6]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            for (int k = 0; k < sd.NWings; k++)
            {
                var w = sd.WingAt[k];
                var q = Quaternion.AngleAxis(-(float)w[4] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)w[3] * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis((float)w[5] * Mathf.Rad2Deg, Vector3.forward);
                Draws.One(sdpWingMesh, Matrix4x4.TRS(LandView.ToWorld(w[0], w[1], w[2]), q, new Vector3((float)w[6], (float)w[7], (float)w[7])), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            if (sdpLap != null)                                 // step U761
            {
                int n = Mathf.Min(sd.NFoam, lapAt.Length); if (n < 2) return; for (int k = 0; k < n; k++) { lapAt[k][0] = sd.FoamAt[k][0]; lapAt[k][1] = sd.FoamAt[k][2]; }
                double turn = sd.FoamAt[0][3]; Draws.Seen(sdpFoamMesh, null, 0); sdpLap.Draw(lapAt, n, k => .17, -System.Math.Sin(turn), -System.Math.Cos(turn), Shore, (float)sd.FoamAt[0][4]); return;
            }
            if (sdpFoamMat == null) return;
            for (int k = 0; k < sd.NFoam; k++)
            {
                var f = sd.FoamAt[k];
                Draws.One(sdpFoamMesh, Matrix4x4.TRS(LandView.ToWorld(f[0], f[1], f[2]), Quaternion.AngleAxis(-(float)f[3] * Mathf.Rad2Deg, Vector3.up), new Vector3(1, 1, (float)f[4])), sdpFoamMat, 0, null, 0, null, ShadowCastingMode.Off, false);
            }
        }

        // updateMartin209's drawing (z mirrored: the turn and the pitch the other way): each burrow at its warped place facing along
        // the ground's normal (Object3D.lookAt: its z toward the normal), as wide as 1.25 its growth and as high; each bird turned
        // about y, then pitched about x, its wings (each its own mesh) beating about z. Nothing casts a shadow, as in the prototype
        void Colony()
        {
            var ma = View.Martins;
            if (ma == null || bgvHoleMesh == null || bgvMesh == null || bgvWingMesh == null || bgvWingLMesh == null) return;
            ma.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            for (int k = 0; k < ma.NHoles; k++)
            {
                var o = ma.HoleAt[k];
                var q = Quaternion.LookRotation(new Vector3(-(float)o[3], -(float)o[4], (float)o[5]), Vector3.up);
                Draws.One(bgvHoleMesh, Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), q, new Vector3((float)o[6], (float)o[7], 1)), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            for (int k = 0; k < ma.NBirds; k++)
            {
                var a = ma.BirdAt[k];
                var body = Matrix4x4.TRS(LandView.ToWorld(a[0], a[1], a[2]), Quaternion.AngleAxis(-(float)a[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)a[4] * Mathf.Rad2Deg, Vector3.right), Vector3.one);
                Draws.One(bgvMesh, body, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                Draws.One(bgvWingMesh, body * Matrix4x4.Rotate(Quaternion.AngleAxis((float)a[5] * Mathf.Rad2Deg, Vector3.forward)), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                Draws.One(bgvWingLMesh, body * Matrix4x4.Rotate(Quaternion.AngleAxis(-(float)a[5] * Mathf.Rad2Deg, Vector3.forward)), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
        }

        // updateOwlet269's drawing (sovD0, YXZ; z mirrored: pitch and the turn the other way, offsets along z negated): the branch from
        // the trunk, tilted up RISE, stretched to its length; each owlet at 1.9 with its head at (0, .072, 0) turned about y, then x,
        // then z; the mother in the evening owl's look (and its eyes) with her wings at (0, .14, 0), the second mirrored, beating about
        // z; the mouse in her beak at (0, .165, .075) tipped 1.2 about x, or going down the outer owlet's throat at (0, .006, .034) on
        // its head tipped 1.3 and shrinking. The owlets, the branch and the mother cast shadows, as in the prototype
        void Brood()
        {
            var sv = View.Owlets;
            if (sv == null || sovMesh == null || sovHeadMesh == null || sovBranchMesh == null || sovWingMesh == null || sovPreyMesh == null || owlMesh == null) return;
            sv.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!sv.Shown) return;
            var o = sv.BranchAt;
            Draws.One(sovBranchMesh, Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)Owlets.RISE * Mathf.Rad2Deg, Vector3.right), new Vector3(1, 1, (float)o[4])), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            Matrix4x4 lastHead = Matrix4x4.identity;
            for (int k = 0; k < sv.NOwlets; k++)
            {
                var a = sv.OwletAt[k]; var h = sv.HeadAt[k];
                var q = Quaternion.AngleAxis(-(float)a[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)a[4] * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis((float)a[5] * Mathf.Rad2Deg, Vector3.forward);
                var body = Matrix4x4.TRS(LandView.ToWorld(a[0], a[1], a[2]), q, Vector3.one * (float)a[6]);
                Draws.One(sovMesh, body, mat, 0, null, 0, null, ShadowCastingMode.On, true);
                var head = body * Matrix4x4.Translate(new Vector3(0, .072f, 0)) * Matrix4x4.Rotate(Quaternion.AngleAxis(-(float)h[0] * Mathf.Rad2Deg, Vector3.up))
                           * Matrix4x4.Rotate(Quaternion.AngleAxis(-(float)h[1] * Mathf.Rad2Deg, Vector3.right)) * Matrix4x4.Rotate(Quaternion.AngleAxis((float)h[2] * Mathf.Rad2Deg, Vector3.forward));
                Draws.One(sovHeadMesh, head, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                lastHead = head;
            }
            Matrix4x4 mm = Matrix4x4.identity;
            if (sv.MotherOn)
            {
                var m = sv.MotherAt;
                mm = Matrix4x4.TRS(LandView.ToWorld(m[0], m[1], m[2]), Quaternion.AngleAxis(-(float)m[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)m[4] * Mathf.Rad2Deg, Vector3.right), Vector3.one * (float)m[5]);
                bool air = sv.WingOn && Found("own_owl_fly", out var _);
                if (!air) Draws.One(owlMesh, mm, mat, 0, null, 0, null, ShadowCastingMode.On, true);
                if (!air && owlEyeMesh != null) Draws.One(owlEyeMesh, mm, eyeMat, 0, null, 0, null, ShadowCastingMode.Off, false);
                if (air) { double beat = Owl.Flap(Time.time, 0, out double reach); Winged(mm, beat, reach); mm *= Matrix4x4.Translate(new Vector3(0, (float)Herds.OWLHEAD[1], -(float)Herds.OWLHEAD[2])); }   // the prey stays in its beak
                else if (sv.WingOn)
                {
                    var root = mm * Matrix4x4.Translate(new Vector3(0, .14f, 0));
                    var flap = Matrix4x4.Rotate(Quaternion.AngleAxis((float)sv.WingA * Mathf.Rad2Deg, Vector3.forward));
                    Draws.One(sovWingMesh, root * flap, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                    Draws.One(sovWingMesh, root * Matrix4x4.Scale(new Vector3(-1, 1, 1)) * flap, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                }
            }
            if (sv.PreyOn)
            {
                Matrix4x4 pm;
                if (sv.PreyMode == 0) pm = mm * Matrix4x4.Translate(new Vector3(0, .165f, -.075f)) * Matrix4x4.Rotate(Quaternion.AngleAxis(-1.2f * Mathf.Rad2Deg, Vector3.right));
                else { float e = (float)sv.PreyE; pm = lastHead * Matrix4x4.Translate(new Vector3(0, .006f, -.034f)) * Matrix4x4.Rotate(Quaternion.AngleAxis(-1.3f * Mathf.Rad2Deg, Vector3.right)) * Matrix4x4.Scale(new Vector3(1 - e, 1 - e, 1 - e * .7f)); }
                Draws.One(sovPreyMesh, pm, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
        }

        // updateChip253's drawing (brdD, YXZ: pitch, the turn; z mirrored: pitch and the turn the other way, offsets along z negated):
        // the stump and the burrow at their warped places, turned about y, grown; the seeds on the stump and the one flying to the
        // mouth; the chipmunk at 1.8 with its head at (0, .045, .064) turned x then y (XYZ), the cheeks at (±.013, -.002, .03) on the
        // head puffed CheekS (× 1.15 wide), the tail at its root turned like the body with its own pitch. The stump and the body cast
        // shadows; the rest don't, as in the prototype
        void Chip()
        {
            var br = View.Chipmunk;
            if (br == null || brdMesh == null || brdHeadMesh == null || brdCheekMesh == null || brdTailMesh == null || brdSeedMesh == null || brdStumpMesh == null || brdHoleMesh == null) return;
            br.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (br.PropsOn)
            {
                var o = br.StumpAt;
                Draws.One(brdStumpMesh, Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)o[4]), mat, 0, null, 0, null, ShadowCastingMode.On, true);
                o = br.HoleAt;
                Draws.One(brdHoleMesh, Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)o[4]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            for (int k = 0; k < br.NSeeds; k++)
            {
                var o = br.SeedAt[k];
                Draws.One(brdSeedMesh, Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)o[4]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            if (!br.Shown) return;
            var b = br.BodyAt; float s = (float)Chipmunk.SC;
            var body = Matrix4x4.TRS(LandView.ToWorld(b[0], b[1], b[2]), Quaternion.AngleAxis(-(float)b[4] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)b[3] * Mathf.Rad2Deg, Vector3.right), Vector3.one * s);
            Draws.One(brdMesh, body, mat, 0, null, 0, null, ShadowCastingMode.On, true);
            var head = body * Matrix4x4.Translate(new Vector3(0, .045f, -.064f))
                       * Matrix4x4.Rotate(Quaternion.AngleAxis(-(float)br.HeadE[0] * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis(-(float)br.HeadE[1] * Mathf.Rad2Deg, Vector3.up));
            Draws.One(brdHeadMesh, head, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            float cs = (float)br.CheekS;
            for (int q = 0; q < 2; q++)
                Draws.One(brdCheekMesh, head * Matrix4x4.Translate(new Vector3(q == 1 ? -.013f : .013f, -.002f, -.03f)) * Matrix4x4.Scale(new Vector3(cs * 1.15f, cs, cs)), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            var tl = br.TailAt;
            Draws.One(brdTailMesh, Matrix4x4.TRS(LandView.ToWorld(tl[0], tl[1], tl[2]), Quaternion.AngleAxis(-(float)tl[4] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)tl[3] * Mathf.Rad2Deg, Vector3.right), Vector3.one * s), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // updateNightjar257's drawing (kzD, YXZ: pitch, the turn, roll; z mirrored: pitch and the turn the other way, offsets along
        // z negated): the bird at its warped place, 2.5 × its fade; the white throat at (0, .014, .066) on it, puffed 1, .7 + .7 ×
        // Throat, .7 + .6 × Throat; the wings at (0, .026, .008), the second mirrored, beating about z; the moth at its warped place,
        // turned about y, its wings fluttering in width, unlit. Only the bird casts a shadow, as in the prototype
        void Churr()
        {
            var kz = View.Nightjar;
            if (kz == null || kzMesh == null || kzThroatMesh == null || kzWingMesh == null || kzMothMesh == null) return;
            kz.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (kz.Shown)
            {
                var b = kz.BodyAt;
                var q = Quaternion.AngleAxis(-(float)b[4] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)b[3] * Mathf.Rad2Deg, Vector3.right)
                        * Quaternion.AngleAxis((float)b[5] * Mathf.Rad2Deg, Vector3.forward);
                var body = Matrix4x4.TRS(LandView.ToWorld(b[0], b[1], b[2]), q, Vector3.one * (float)b[6]);
                Draws.One(Forge.Aloft(kzMesh, kz.WingOn), body, mat, 0, null, 0, null, ShadowCastingMode.On, true);
                if (kz.ThroatOn)
                {
                    float th = (float)kz.Throat;
                    Draws.One(kzThroatMesh, body * Matrix4x4.Translate(new Vector3(0, .014f, -.066f)) * Matrix4x4.Scale(new Vector3(1, .7f + .7f * th, .7f + .6f * th)), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                }
                if (kz.WingOn)
                {
                    var root = body * Matrix4x4.Translate(new Vector3(0, .026f, -.008f));
                    var flap = Matrix4x4.Rotate(Quaternion.AngleAxis((float)kz.WingA * Mathf.Rad2Deg, Vector3.forward));
                    Draws.One(kzWingMesh, root * flap, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                    Draws.One(kzWingMesh, root * Matrix4x4.Scale(new Vector3(-1, 1, 1)) * flap, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                }
            }
            if (kz.MothOn)
            {
                var o = kz.MothAt;
                Draws.One(kzMothMesh, Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up), new Vector3((float)o[4], 2.6f, 2.6f)),
                    kzMothMat != null ? kzMothMat : mat, 0, null, 0, null, ShadowCastingMode.Off, false);
            }
        }

        // updateNuthatch254's drawing (ppzD, YXZ: pitch, the turn, roll; z mirrored: pitch and the turn the other way, offsets along
        // z negated): the bird at its place by the trunk, 1.8; its wings while flying at (0, .034, .006) on it, the second mirrored,
        // flapping about z; the seed at the beak or wedged in the bark, turned about y; the bark flakes tumbling (turn, then tilt).
        // Only the bird casts a shadow; the wings, the seed and the flakes don't, as in the prototype
        void Nut()
        {
            var nh = View.Nuthatch;
            if (nh == null || ppzMesh == null || ppzWingMesh == null || ppzSeedMesh == null || ppzFlakeMesh == null) return;
            nh.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!nh.Shown) return;
            var b = nh.BodyAt; float s = (float)Nuthatch.SC;
            var q = Quaternion.AngleAxis(-(float)b[4] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)b[3] * Mathf.Rad2Deg, Vector3.right)
                    * Quaternion.AngleAxis((float)b[5] * Mathf.Rad2Deg, Vector3.forward);
            var body = Matrix4x4.TRS(LandView.ToWorld(b[0], b[1], b[2]), q, Vector3.one * s);
            Draws.One(Forge.Aloft(ppzMesh, nh.WingOn), body, mat, 0, null, 0, null, ShadowCastingMode.On, true);
            if (nh.WingOn)
            {
                var root = body * Matrix4x4.Translate(new Vector3(0, .034f, -.006f));
                var flap = Matrix4x4.Rotate(Quaternion.AngleAxis((float)nh.WingA * Mathf.Rad2Deg, Vector3.forward));
                Draws.One(ppzWingMesh, root * flap, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                Draws.One(ppzWingMesh, root * Matrix4x4.Scale(new Vector3(-1, 1, 1)) * flap, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            if (nh.SeedShown)
            {
                var o = nh.SeedAt;
                Draws.One(ppzSeedMesh, Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            for (int k = 0; k < nh.NFlakes; k++)
            {
                var o = nh.FlakeAt[k]; float r = (float)o[3];
                var fq = Quaternion.AngleAxis(-r * .7f * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-r * Mathf.Rad2Deg, Vector3.right);
                Draws.One(ppzFlakeMesh, Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), fq, Vector3.one), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
        }

        // updateFluff229's drawing (tphD, XYZ; z mirrored: tilts and turns the other way): the tufts in the air tumbling, the ones on
        // the ground or the water flattened, both unlit and see-through, no shadows
        Color tphPale;
        static Mesh Lint(string name)
        {
            const float R = .06f; var m = new Mesh { name = name, vertices = new[] { new Vector3(-R, 0, -R), new Vector3(R, 0, -R), new Vector3(-R, 0, R), new Vector3(R, 0, R) }, triangles = new[] { 0, 2, 1, 1, 2, 3 } }; m.RecalculateBounds(); return m;
        }
        void Fluff()
        {
            var pf = View.PoplarFluff;
            if (pf == null || tphAirMesh == null || tphGroundMesh == null || tphAirMat == null) return;
            pf.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (View.Land.ArtRevision >= 455) { float day = 1 - .62f * (float)EveningView.Eve; tphAirMat.SetVector(ColorId, new Vector4(day, day, day, .85f)); tphGroundMat.SetVector(ColorId, new Vector4(tphPale.r * day, tphPale.g * day, tphPale.b * day, .92f)); }   // step U689: it does not shine at night
            for (int k = 0; k < pf.NAir; k++)
            {
                var o = pf.AirAt[k];
                tphAM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis(-(float)o[4] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)o[5]);
            }
            if (pf.NAir > 0) Draws.Instanced(tphAirMesh, 0, tphAirMat, tphAM, pf.NAir, null, ShadowCastingMode.Off, false);
            for (int k = 0; k < pf.NGround; k++)
            {
                var o = pf.GroundAt[k];
                tphGM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up), new Vector3((float)o[4], (float)o[5], (float)o[6]));
            }
            if (pf.NGround > 0) Draws.Instanced(tphGroundMesh, 0, tphGroundMat, tphGM, pf.NGround, null, ShadowCastingMode.Off, false);
        }

        // updateJelly234's drawing (mdzD, rotations YXZ; z mirrored: turns and pitches the other way, rolls stay): each jelly's bell and
        // arms (their own meshes, vertex colours) at their warped places just under the water, squeezed as they pulse; no shadows, as
        // in the prototype
        void Jellies()
        {
            var jf = View.Jellyfish;
            if (jf == null || mdzBellMesh == null || mdzArmMesh == null) return;
            jf.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            int n = jf.NDrawn;
            if (n == 0) return;
            for (int k = 0; k < n; k++)
            {
                var b = jf.BellAt[k]; var a = jf.ArmAt[k];
                mdzBM[k] = Matrix4x4.TRS(LandView.ToWorld(b[0], b[1], b[2]), Quaternion.AngleAxis(-(float)b[4] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)b[3] * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis((float)b[5] * Mathf.Rad2Deg, Vector3.forward), new Vector3((float)b[6], (float)b[7], (float)b[8]));
                mdzAM[k] = Matrix4x4.TRS(LandView.ToWorld(a[0], a[1], a[2]), Quaternion.AngleAxis(-(float)a[4] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)a[3] * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis((float)a[5] * Mathf.Rad2Deg, Vector3.forward), new Vector3((float)a[6], (float)a[7], (float)a[8]));
            }
            Draws.Instanced(mdzBellMesh, 0, mat, mdzBM, n, null, ShadowCastingMode.Off, true);
            Draws.Instanced(mdzArmMesh, 0, mat, mdzAM, n, null, ShadowCastingMode.Off, true);
        }

        // the page's funnel: open cylinders one above the other, and white sticks that turn about them
        void SpoutPieces(Waterspout ws, bool onlySeen)
        {
            for (int k = 0; k < ws.NSegs; k++)
            {
                var o = ws.SegAt[k];
                vsmGM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), new Quaternion(-(float)o[3], -(float)o[4], (float)o[5], (float)o[6]), new Vector3((float)o[7], (float)o[8], (float)o[7]));
            }
            if (onlySeen) { Draws.Seen(vsmSegMesh, vsmGM, ws.NSegs); return; }
            if (ws.NSegs > 0) Draws.Instanced(vsmSegMesh, 0, vsmSegMat, vsmGM, ws.NSegs, null, ShadowCastingMode.Off, false);
            for (int k = 0; k < ws.NStreaks; k++)
            {
                var o = ws.StreakAt[k];
                vsmKM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)o[4]);
            }
            if (ws.NStreaks > 0) Draws.Instanced(vsmStreakMesh, 0, vsmStreakMat, vsmKM, ws.NStreaks, null, ShadowCastingMode.Off, false);
        }

        // updateVsm282's drawing (z mirrored: turns the other way, the funnel pieces' quaternions mirrored as (-x, -y, z, w)): the
        // funnel pieces (an open cylinder, both sides) and the cloud puffs see-through and lit; the streaks, the spray and the rings
        // unlit; all after the water (renderOrder 4), no shadows
        void Spout()
        {
            var ws = View.Waterspout;
            if (ws == null || vsmSegMesh == null || vsmStreakMesh == null || vsmCloudMesh == null || vsmSprayMesh == null || vsmRingMesh == null || vsmSegMat == null || vsmStreakMat == null) return;
            ws.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            bool whole = View.Land.ArtRevision >= 455 && (vsmFunnel ??= new Funnel()).Draws; SpoutPieces(ws, whole); if (whole) vsmFunnel.Draw(ws);
            for (int k = 0; k < ws.NSpray; k++)
            {
                var o = ws.SprayAt[k];
                vsmPM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.identity, Vector3.one * (float)o[3]);
            }
            if (ws.NSpray > 0) Draws.Instanced(vsmSprayMesh, 0, vsmSprayMat, vsmPM, ws.NSpray, null, ShadowCastingMode.Off, false);
            for (int k = 0; k < ws.NRings; k++)
            {
                var o = ws.RingAt[k];
                vsmRM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.identity, Vector3.one * (float)o[3]);
            }
            if (ws.NRings > 0) Draws.Instanced(vsmRingMesh, 0, vsmRingMat, vsmRM, ws.NRings, null, ShadowCastingMode.Off, false);
            for (int k = 0; k < ws.NClouds; k++)
            {
                var o = ws.CloudAt[k];
                vsmCM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up), new Vector3((float)o[4], (float)o[5], (float)o[6]));
            }
            if (ws.NClouds > 0) Draws.Instanced(vsmCloudMesh, 0, vsmCloudMat, vsmCM, ws.NClouds, null, ShadowCastingMode.Off, false);
        }

        // updateBsg290's drawing (bsgD, bsgE, rotations YXZ; z mirrored: turns and pitches the other way): the squirrel (the trees'
        // squirrel mesh) at its warped place, turned and pitched, at its size, casting a shadow; the mushrooms (the mushroom mesh) at
        // their places, turned and tilted, sized, without shadows, as in the prototype
        void Shroom()
        {
            var bs = View.SquirrelMushrooms;
            if (bs == null || sqMesh == null || mushMesh == null) return;
            bs.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (bs.SqShown)
            {
                var a = bs.SqAt;
                var q = Quaternion.AngleAxis(-(float)a[4] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)a[3] * Mathf.Rad2Deg, Vector3.right);
                Draws.One(sqMesh, Matrix4x4.TRS(LandView.ToWorld(a[0], a[1], a[2]), q, Vector3.one * (float)a[5]), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            }
            for (int k = 0; k < bs.NMush; k++)
            {
                var o = bs.MushAt[k];
                var q = Quaternion.AngleAxis(-(float)o[4] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.right);
                bsgM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), q, Vector3.one * (float)o[5]);
            }
            if (bs.NMush > 0) Draws.Instanced(mushMesh, 0, mat, bsgM, bs.NMush, null, ShadowCastingMode.Off, true);
        }

        // updateEzh295's drawing (ezhD, rotations YXZ; z mirrored: turns and pitches the other way, rolls stay, offsets along z
        // negated): the hedgehog (the hedgehogs' mesh) at its warped place, pitched as it curls, turned, squashed into a ball; the dog
        // (the stick dog's meshes) at its place, turned, pitched and rolled, sized; its tail at (0, .15, -.1) on it wagged about y,
        // then raised about x. All cast shadows, as in the prototype
        void Prick()
        {
            var ez = View.DogHedgehog;
            if (ez == null || hogMesh == null || kdrDogMesh == null || kdrDogTailMesh == null) return;
            ez.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (ez.HogShown)
            {
                var h = ez.HogAt;
                var q = Quaternion.AngleAxis(-(float)h[4] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)h[3] * Mathf.Rad2Deg, Vector3.right);
                Draws.One(hogMesh, Matrix4x4.TRS(LandView.ToWorld(h[0], h[1], h[2]), q, new Vector3((float)h[5], (float)h[6], (float)h[7])), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            }
            if (ez.DogShown)
            {
                var g = ez.DogAt;
                var q = Quaternion.AngleAxis(-(float)g[4] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)g[3] * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis((float)g[5] * Mathf.Rad2Deg, Vector3.forward);
                var dog = Matrix4x4.TRS(LandView.ToWorld(g[0], g[1], g[2]), q, Vector3.one * (float)g[6]);
                Draws.One(kdrDogMesh, dog, mat, 0, null, 0, null, ShadowCastingMode.On, true);
                var tail = dog * Matrix4x4.TRS(new Vector3(0, .15f, .1f), Quaternion.AngleAxis(-(float)ez.DogTail * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)ez.TailUp * Mathf.Rad2Deg, Vector3.right), Vector3.one);
                Draws.One(kdrDogTailMesh, tail, mat, 0, null, 0, null, ShadowCastingMode.On, true);
            }
        }

        // updateBog315's drawing: each wisp's halo (normal blending, its colour at .7) and core (its colour, unlit) facing the camera
        // at its place, sized; its glow (added) facing the camera, .2 across; its pool (added) flat on the water under it, .45
        // across. No fog on the halo, as in the prototype; no shadows
        void Wisp()
        {
            var bg = View.Wisps;
            if (bg == null || bogDisc == null || bogCoreMesh == null || bogHaloMat == null) return;
            bg.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            int n = bg.NDrawn;
            if (n == 0) return;
            var face = Camera.main != null ? Camera.main.transform.rotation : Quaternion.identity;
            var flat = Quaternion.AngleAxis(90, Vector3.right);
            for (int k = 0; k < n; k++)
            {
                var a = bg.At[k]; var p = LandView.ToWorld(a[0], a[1], a[2]);
                double[] h = bg.HaloC[k], c = bg.CoreC[k], g = bg.GlowC[k], q = bg.PoolC[k];
                bogHM[k] = Matrix4x4.TRS(p, face, Vector3.one * (float)a[3]);
                bogHC[k] = new Vector4((float)h[0], (float)h[1], (float)h[2], .7f);
                bogGM[2 * k] = Matrix4x4.TRS(p, face, Vector3.one * (float)a[5]);
                bogGC[2 * k] = new Vector4((float)g[0], (float)g[1], (float)g[2], 1);
                bogGM[2 * k + 1] = Matrix4x4.TRS(LandView.ToWorld(a[0], a[6], a[2]), flat, new Vector3(.45f, .45f, 1));
                bogGC[2 * k + 1] = new Vector4((float)q[0], (float)q[1], (float)q[2], 1);
                bogKProps.Clear(); bogKProps.SetColor(ColorId, new Color((float)c[0], (float)c[1], (float)c[2], 1));
                Draws.One(bogCoreMesh, Matrix4x4.TRS(p, face, Vector3.one * (float)a[4]), bogCoreMat, 0, null, 0, bogKProps, ShadowCastingMode.Off, false);
            }
            bogHProps.Clear(); bogHProps.SetVectorArray(ColorId, bogHC);
            Draws.Instanced(bogDisc, 0, bogHaloMat, bogHM, n, bogHProps, ShadowCastingMode.Off, false);
            bogGProps.Clear(); bogGProps.SetVectorArray(ColorId, bogGC);
            Draws.Instanced(bogDisc, 0, bogGlowMat, bogGM, 2 * n, bogGProps, ShadowCastingMode.Off, false);
        }

        // updatePyl288's drawing (dummy, rotations XYZ here; z mirrored: tilts and turns the other way): each puff at its warped
        // place, tilted about x and turned about y as it ages, sized (flattened to .8); each speck flat on the water, turned, sized.
        // See-through, no shadows, as in the prototype
        void Pollen()
        {
            var py = View.PinePollen;
            if (py == null || pylCloudMesh == null || pylSpeckMesh == null || pylCloudMat == null) return;
            py.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            for (int k = 0; k < py.NPuffs; k++)
            {
                var a = py.PuffAt[k]; float sz = (float)a[5];
                pylPM[k] = Matrix4x4.TRS(LandView.ToWorld(a[0], a[1], a[2]), Quaternion.AngleAxis(-(float)a[3] * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis(-(float)a[4] * Mathf.Rad2Deg, Vector3.up), new Vector3(sz, sz * .8f, sz));
            }
            if (py.NPuffs > 0) Draws.Instanced(pylCloudMesh, 0, pylCloudMat, pylPM, py.NPuffs, null, ShadowCastingMode.Off, false);
            for (int k = 0; k < py.NSpecks; k++)
            {
                var a = py.SpeckAt[k];
                pylSM[k] = Matrix4x4.TRS(LandView.ToWorld(a[0], a[1], a[2]), Quaternion.AngleAxis(-(float)a[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)a[4]);
            }
            if (py.NSpecks > 0) Draws.Instanced(pylSpeckMesh, 0, pylSpeckMat, pylSM, py.NSpecks, null, ShadowCastingMode.Off, false);
        }

        // cshTex[v]: the canvas's alpha (CloudShadows.Alpha), its top row at v = 1 as three.js flips a canvas
        static Texture2D CshTex(int v)
        {
            int n = CloudShadows.TEX;
            var a = CloudShadows.Alpha(v);
            var tx = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var px = new Color[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++) px[(n - 1 - y) * n + x] = new Color(1, 1, 1, a[y * n + x]);
            tx.SetPixels(px); tx.Apply();
            return tx;
        }

        // updateMnr386's drawing (mnrB, mnrW, mnrL, YXZ; z mirrored: turns about y and x the other way, about z as it is): each
        // butterfly's body turned, tilted and sized; its right wing flapping about z on it by the flap, the left by minus the flap.
        // No shadows, as in the prototype
        void MonarchStream()
        {
            var mn = View.Monarchs;
            if (mn == null || mnrMesh == null || mnrWRMesh == null || mnrWLMesh == null) return;
            mn.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            int n = mn.NFly;
            if (n == 0) return;
            var tilt = Quaternion.AngleAxis(-(float)Monarchs.PITCH * Mathf.Rad2Deg, Vector3.right);
            for (int k = 0; k < n; k++)
            {
                var o = mn.At[k];
                var body = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up) * tilt, Vector3.one * (float)o[4]);
                float fl = (float)o[5] * Mathf.Rad2Deg;
                mnrBM[k] = body;
                mnrWM[k] = body * Matrix4x4.Rotate(Quaternion.AngleAxis(fl, Vector3.forward));
                mnrLM[k] = body * Matrix4x4.Rotate(Quaternion.AngleAxis(-fl, Vector3.forward));
            }
            Draws.Instanced(mnrMesh, 0, mat, mnrBM, n, null, ShadowCastingMode.Off, true);
            Draws.Instanced(mnrWRMesh, 0, mat, mnrWM, n, null, ShadowCastingMode.Off, true);
            Draws.Instanced(mnrWLMesh, 0, mat, mnrLM, n, null, ShadowCastingMode.Off, true);
        }

        // updateAlb375's drawing (albB, albW; z mirrored: turns about y and x the other way, about z as it is, the wings' place on the
        // body mirrored): the body moved, turned, pitched, banked and sized; each wing on it at (± .028, .012, .01), the left turned
        // half round, both lifted about z by .07 + the flap. No shadows, as in the prototype
        void AlbatrossFlight()
        {
            var al = View.Albatross;
            if (al == null || albMesh == null || albWingMesh == null) return;
            al.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!al.Shown) return;
            var o = al.At;
            var q = Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)o[4] * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis((float)o[5] * Mathf.Rad2Deg, Vector3.forward);
            var body = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), q, Vector3.one * (float)o[6]);
            Draws.One(albMesh, body, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            var lift = Quaternion.AngleAxis((float)(.07 + al.Flap) * Mathf.Rad2Deg, Vector3.forward);
            for (int sd = -1; sd <= 1; sd += 2)
            {
                var wing = body * Matrix4x4.TRS(new Vector3(sd * .028f, .012f, -.01f), Quaternion.AngleAxis(sd > 0 ? 0 : 180, Vector3.up) * lift, Vector3.one);
                Draws.One(albWingMesh, wing, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
        }

        // updatePrb377's drawing (prbD, prbF; z mirrored: turns the other way): the drops unlit, white; each foam puff turned and
        // stretched flat. No shadows, as in the prototype
        void SurfBreak()
        {
            var br = View.Breakers; if (br != null && seaLap != null) { br.Update(Mathf.Min(Time.deltaTime, .1f)); seaLap.Draw(br.Pos, br.Way, br.Tri, 1, br.Kind); }   // step U762
            var sf = View.Surf;
            if (sf == null || prbDropMesh == null || prbFoamMesh == null || prbDropMat == null) return;
            sf.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            for (int k = 0; k < sf.NDrop; k++)
            {
                var o = sf.DropAt[k];
                prbDM[k] = Matrix4x4.Translate(LandView.ToWorld(o[0], o[1], o[2]));
            }
            if (sf.NDrop > 0) Draws.Instanced(prbDropMesh, 0, prbDropMat, prbDM, sf.NDrop, null, ShadowCastingMode.Off, false);
            for (int k = 0; k < sf.NFoam; k++)
            {
                var o = sf.FoamAt[k];
                prbFM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up), new Vector3((float)o[4], (float)o[5], (float)o[6]));
            }
            if (sf.NFoam > 0) Draws.Instanced(prbFoamMesh, 0, mat, prbFM, sf.NFoam, null, ShadowCastingMode.Off, true);
            if (!Asked || prbFoamMesh == null) return; int n = 0;
            foreach (var w in sf.Wv) if (w.Lace && w.T > .6 && n < prbFM.Length) { double x = w.P.Ex, z = w.P.Ez; prbFM[n++] = Matrix4x4.TRS(LandView.ToWorld(x + TerraMath.Wdx(x, z), sf.WaterY() + .05, z + TerraMath.Wdz(x, z)), Quaternion.identity, Vector3.one * .4f); }
            Draws.Seen(prbFoamMesh, prbFM, n);
        }

        // updateMnt376's drawing (mntB, mntW, mntD; z mirrored: turns about y and x the other way, about z as it is, the fins' place
        // on the body mirrored): each ray shown moved, turned, pitched and sized; its fins on it at (± .035, 0, 0), the left turned half
        // round, both flapping about z; the drops unlit, white. No shadows, as in the prototype
        void MantaLeaps()
        {
            var mt = View.Mantas;
            if (mt == null || mntMesh == null || mntFinMesh == null || mntDropMesh == null || mntDropMat == null) return;
            mt.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (mt.Drawn)
            {
                var turn = Quaternion.AngleAxis(-(float)mt.H * Mathf.Rad2Deg, Vector3.up);
                for (int i = 0; i < Mantas.RAYS; i++)
                {
                    if (!mt.Shown[i]) continue;
                    var o = mt.At[i];
                    var body = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), turn * Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.right), Vector3.one * (float)o[4]);
                    Draws.One(mntMesh, body, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                    var flap = Quaternion.AngleAxis((float)o[5] * Mathf.Rad2Deg, Vector3.forward);
                    for (int sd = -1; sd <= 1; sd += 2)
                        Draws.One(mntFinMesh, body * Matrix4x4.TRS(new Vector3(sd * .035f, 0, 0), Quaternion.AngleAxis(sd > 0 ? 0 : 180, Vector3.up) * flap, Vector3.one), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                }
            }
            for (int k = 0; k < mt.NDrop; k++)
            {
                var o = mt.DropAt[k];
                mntDM[k] = Matrix4x4.Translate(LandView.ToWorld(o[0], o[1], o[2]));
            }
            if (mt.NDrop > 0) Draws.Instanced(mntDropMesh, 0, mntDropMat, mntDM, mt.NDrop, null, ShadowCastingMode.Off, false);
        }

        // updateLrb373's drawing (lrbB, lrbF, lrbD; z mirrored: turns about y and x the other way, about z as it is, the fins' place
        // on the body mirrored): each fish shown moved, turned, pitched, banked and sized; its fins on it at (± .014, 0, .025), swept
        // about y and lifted about z as they spread; the drops unlit, white (the mantas' material). No shadows, as in the prototype
        void FishGlide()
        {
            var ff = View.FlyingFish;
            if (ff == null || lrbMesh == null || lrbFinMesh == null || lrbDropMesh == null || mntDropMat == null) return;
            ff.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (ff.Drawn)
            {
                for (int i = 0; i < FlyingFish.FISH; i++)
                {
                    if (!ff.Shown[i]) continue;
                    var o = ff.At[i];
                    var q = Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)o[4] * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis((float)o[5] * Mathf.Rad2Deg, Vector3.forward);
                    var body = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), q, Vector3.one * (float)FlyingFish.S);
                    Draws.One(lrbMesh, body, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                    double sw = 1.45 - 1.2 * o[6];
                    var lift = Quaternion.AngleAxis((float)(.12 * o[6]) * Mathf.Rad2Deg, Vector3.forward);
                    for (int sd = -1; sd <= 1; sd += 2)
                    {
                        var sweep = Quaternion.AngleAxis(-(float)(sd > 0 ? sw : System.Math.PI - sw) * Mathf.Rad2Deg, Vector3.up);
                        Draws.One(lrbFinMesh, body * Matrix4x4.TRS(new Vector3(sd * .014f, 0, -.025f), sweep * lift, Vector3.one), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                    }
                }
            }
            for (int k = 0; k < ff.NDrop; k++)
            {
                var o = ff.DropAt[k];
                lrbDM[k] = Matrix4x4.Translate(LandView.ToWorld(o[0], o[1], o[2]));
            }
            if (ff.NDrop > 0) Draws.Instanced(lrbDropMesh, 0, mntDropMat, lrbDM, ff.NDrop, null, ShadowCastingMode.Off, false);
        }

        // updateMzv371's drawing (mzvS, mzvA, mzvC; z mirrored: turns about y and x the other way, about z as it is): the starfish
        // turned, tilted and sized, each in its colour; the anemones swaying and sized, each in its colour; the crab (the crabs'
        // body) turned and sized. No shadows, as in the prototype
        void Shallows()
        {
            var sf = View.Starfish;
            if (sf == null || mzvStarMesh == null || mzvAnMesh == null || krMesh == null || mzvMat == null) return;
            sf.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!sf.Shown) return;
            for (int k = 0; k < Starfish.NS; k++)
            {
                var o = sf.StarAt[k];
                mzvSM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)o[4] * Mathf.Rad2Deg, Vector3.right), Vector3.one * (float)o[5]);
            }
            Draws.Instanced(mzvStarMesh, 0, mzvMat, mzvSM, Starfish.NS, mzvSProps, ShadowCastingMode.Off, true);
            for (int k = 0; k < Starfish.NA; k++)
            {
                var o = sf.AnAt[k];
                mzvAM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis((float)o[3] * Mathf.Rad2Deg, Vector3.forward) * Quaternion.AngleAxis(-(float)o[4] * Mathf.Rad2Deg, Vector3.right), Vector3.one * (float)o[5]);
            }
            Draws.Instanced(mzvAnMesh, 0, mzvMat, mzvAM, Starfish.NA, mzvAProps, ShadowCastingMode.Off, true);
            var c = sf.CrabAt;
            Draws.One(krMesh, Matrix4x4.TRS(LandView.ToWorld(c[0], c[1], c[2]), Quaternion.AngleAxis(-(float)c[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)c[4]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // updateIgu383's drawing (z mirrored: turned about y, then pitched about x, the other way): the iguanas and the salt drops.
        // No shadows cast, as in the prototype
        void IguanaShore()
        {
            var ig = View.Iguanas;
            if (ig == null || iguMesh == null || iguDropMesh == null) return;
            ig.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!ig.Shown) return;
            for (int k = 0; k < ig.NB; k++)
            {
                var o = ig.At[k];
                iguM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)o[4] * Mathf.Rad2Deg, Vector3.right), Vector3.one * (float)o[5]);
            }
            if (ig.NB > 0) Draws.Instanced(iguMesh, 0, mat, iguM, ig.NB, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < ig.NDrop; k++)
            {
                var o = ig.DropAt[k];
                iguDM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.identity, Vector3.one * (float)o[3]);
            }
            if (ig.NDrop > 0) Draws.Instanced(iguDropMesh, 0, mat, iguDM, ig.NDrop, null, ShadowCastingMode.Off, true);
        }
        // the penguins of step U266: the body turned about y, pitched about x and rolled about z (YXZ, mirrored for Unity), the
        // flippers at (∓ .026, .062, 0) on it turned about z, the drops
        void PenguinBath()
        {
            var pg = View.Penguins;
            if (pg == null || pngMesh == null || pngFlipperMesh == null || pngDropMesh == null) return;
            pg.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!pg.Shown) return;
            for (int k = 0; k < pg.NB; k++)
            {
                var o = pg.At[k];
                var bm = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)o[4] * Mathf.Rad2Deg, Vector3.right)
                    * Quaternion.AngleAxis((float)o[5] * Mathf.Rad2Deg, Vector3.forward), Vector3.one * (float)o[6]);
                pngM[k] = bm;
                for (int f = 0; f < 2; f++)
                {
                    float sg = f == 1 ? 1 : -1;
                    pngFM[k * 2 + f] = bm * Matrix4x4.TRS(new Vector3(sg * .026f, .062f, 0), Quaternion.AngleAxis(sg * (float)pg.Fl[k] * Mathf.Rad2Deg, Vector3.forward), Vector3.one);
                }
            }
            if (pg.NB > 0)
            {
                Draws.Instanced(pngMesh, 0, mat, pngM, pg.NB, null, ShadowCastingMode.Off, true);
                Draws.Instanced(pngFlipperMesh, 0, mat, pngFM, pg.NB * 2, null, ShadowCastingMode.Off, true);
            }
            for (int k = 0; k < pg.NDrop; k++)
            {
                var o = pg.DropAt[k];
                pngDM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.identity, Vector3.one * (float)o[3]);
            }
            if (pg.NDrop > 0) Draws.Instanced(pngDropMesh, 0, mat, pngDM, pg.NDrop, null, ShadowCastingMode.Off, true);
        }
        // the cicada of step U267: the skin on the trunk; the cicada turned about y, then pitched about x (mirrored for Unity), and its
        // wings at (∓ .006, .022, .016) on it turned about z, then .12 about x, scaled; the cicada and its wings tinted
        void CicadaMolt()
        {
            var cc = View.Cicada;
            if (cc == null || ccdSkinMesh == null || ccdAdultMesh == null || ccdWingMesh == null || mzvMat == null) return;
            cc.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!cc.Shown) return;
            var s = cc.SkinAt;
            Draws.One(ccdSkinMesh, Matrix4x4.TRS(LandView.ToWorld(s[0], s[1], s[2]), Quaternion.AngleAxis(-(float)s[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)s[4]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (cc.NA == 0) return;
            var o = cc.AdultAt;
            var am = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)o[4] * Mathf.Rad2Deg, Vector3.right), Vector3.one * (float)o[5]);
            ccdAM[0] = am; ccdAC[0] = new Vector4((float)cc.AdultCol[0], (float)cc.AdultCol[1], (float)cc.AdultCol[2], 1);
            ccdAProps.Clear(); ccdAProps.SetVectorArray(ColorId, ccdAC);
            Draws.Instanced(ccdAdultMesh, 0, mzvMat, ccdAM, 1, ccdAProps, ShadowCastingMode.Off, true);
            for (int f = 0; f < 2; f++)
            {
                float sg = f == 1 ? 1 : -1;
                ccdWM[f] = am * Matrix4x4.TRS(new Vector3(sg * .006f, .022f, -.016f), Quaternion.AngleAxis(sg * (float)cc.WingAt[0] * Mathf.Rad2Deg, Vector3.forward) * Quaternion.AngleAxis(-.12f * Mathf.Rad2Deg, Vector3.right),
                    new Vector3((float)cc.WingAt[1], (float)cc.WingAt[2], 1));
                ccdWC[f] = new Vector4((float)cc.WingCol[0], (float)cc.WingCol[1], (float)cc.WingCol[2], 1);
            }
            ccdWProps.Clear(); ccdWProps.SetVectorArray(ColorId, ccdWC);
            Draws.Instanced(ccdWingMesh, 0, mzvMat, ccdWM, 2, ccdWProps, ShadowCastingMode.Off, true);
        }
        // the orcas of step U268: each turned about y, then pitched about x (mirrored for Unity), its fin at (0, .07, -.02) leaning
        // back, its height times the fin's; the spouts, white see-through
        void OrcaPod()
        {
            var oc = View.Orcas;
            if (oc == null || kasMesh == null || kasFinMesh == null || kasSpoutMesh == null || kasSpoutMat == null) return;
            oc.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!oc.Drawn) return;
            int n = 0, ns = 0;
            for (int k = 0; k < Orcas.N; k++)
            {
                if (oc.Shown[k])
                {
                    var o = oc.At[k];
                    var bm = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)o[4] * Mathf.Rad2Deg, Vector3.right), Vector3.one * (float)o[5]);
                    kasM[n] = bm;
                    kasFM[n] = bm * Matrix4x4.TRS(new Vector3(0, .07f, .02f), Quaternion.AngleAxis((float)o[6] * Mathf.Rad2Deg, Vector3.right), new Vector3(1, (float)o[7], 1));
                    n++;
                }
                if (oc.SpoutShown[k])
                {
                    var s = oc.SpoutAt[k];
                    kasSM[ns++] = Matrix4x4.TRS(LandView.ToWorld(s[0], s[1], s[2]), Quaternion.identity, new Vector3((float)s[3], (float)s[4], (float)s[5]));
                }
            }
            if (n > 0)
            {
                Draws.Instanced(kasMesh, 0, mat, kasM, n, null, ShadowCastingMode.Off, true);
                Draws.Instanced(kasFinMesh, 0, mat, kasFM, n, null, ShadowCastingMode.Off, true);
            }
            if (ns > 0) Draws.Instanced(kasSpoutMesh, 0, kasSpoutMat, kasSM, ns, null, ShadowCastingMode.Off, false);
        }
        // the whale shark of step U269: the front turned about y, then pitched about x (mirrored for Unity); the jaw on it at (0, -.04,
        // 1.01) opened by its height; the rear at (0, 0, -.12) and the tail on it at (0, 0, -.74), each swaying about y; the pilot fish;
        // the plankton specks
        // the whale of step U520: turned about y, then pitched about x (both mirrored for Unity), then rolled about z; the spout
        // leaning about x (mirrored) and z, white and fading
        void WhaleBlow()
        {
            var kt = View.Whale;
            if (kt == null || ktMesh == null || ktSpoutMesh == null || ktSpoutMat == null) return;
            double t = Time.time;
            kt.Update(Mathf.Min(Time.deltaTime, .1f), t, Waterwheel.WaterY(t));
            if (kt.Shown)
            {
                var q = Quaternion.AngleAxis(-(float)kt.AtRy * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)kt.AtP * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis((float)kt.AtRoll * Mathf.Rad2Deg, Vector3.forward);
                Draws.One(ktMesh, Matrix4x4.TRS(LandView.ToWorld(kt.AtX, kt.AtY, kt.AtZ), q, Vector3.one), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            if (kt.SpoutShown)
            {
                ktSpoutMat.SetVector(ColorId, new Vector4(ktSpoutC.r, ktSpoutC.g, ktSpoutC.b, (float)kt.SpoutOpacity));
                var q = Quaternion.AngleAxis(-(float)kt.SpoutRx * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis((float)kt.SpoutRz * Mathf.Rad2Deg, Vector3.forward);
                Draws.One(ktSpoutMesh, Matrix4x4.TRS(LandView.ToWorld(kt.SpoutX, kt.SpoutY, kt.SpoutZ), q, new Vector3((float)kt.SpoutW, (float)kt.SpoutH, (float)kt.SpoutW)), ktSpoutMat, 0, null, 0, null, ShadowCastingMode.Off, false);
            }
        }
        // the hawk of step U521 (after the hens, as the prototype updates them): body and wings turned about y, pitched about x
        // (both mirrored for Unity) and banked about z, 1.5 times; the wings' span by the flap; the feathers (YXZ); the shadow
        void HawkOverFarm()
        {
            var hk = View.Hawk;
            if (hk == null || hkMesh == null || hkWingMesh == null || hkFeatherMesh == null || hkShadowMesh == null || hkShadowMat == null) return;
            double t = Time.time;
            hk.Update(Mathf.Min(Time.deltaTime, .1f), t);
            if (hk.Shown)
            {
                var q = Quaternion.AngleAxis(-(float)hk.Rot * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)hk.Pitch * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis((float)hk.Roll * Mathf.Rad2Deg, Vector3.forward);
                var at = LandView.ToWorld(hk.X, hk.Y, hk.Z); float S = (float)Hawk.SCALE;
                Draws.One(hkMesh, Matrix4x4.TRS(at, q, Vector3.one * S), mat, 0, null, 0, null, ShadowCastingMode.On, true);
                Draws.One(hkWingMesh, Matrix4x4.TRS(at, q, new Vector3(S * (float)hk.WingX, S, S)), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            }
            if (hk.ShadowShown)
            {
                hkShadowMat.SetVector(ColorId, new Vector4(0, 0, 0, Veil((float)hk.ShadowOpacity)));
                Draws.One(hkShadowMesh, Matrix4x4.TRS(LandView.ToWorld(hk.ShadowX, hk.ShadowY, hk.ShadowZ), Quaternion.AngleAxis(-(float)hk.Rot * Mathf.Rad2Deg, Vector3.up), new Vector3((float)hk.ShadowW, 1, 1.1f)), hkShadowMat, 0, null, 0, null, ShadowCastingMode.Off, false);
            }
            int nf = 0;
            foreach (var f in hk.Feathers)
            {
                if (nf >= Hawk.FEATHERS) break;
                Hawk.FeatherTurn(f, t, out double rx, out double ry);
                hkFM[nf++] = Matrix4x4.TRS(LandView.ToWorld(f.X, f.Y, f.Z), Quaternion.AngleAxis(-(float)ry * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)rx * Mathf.Rad2Deg, Vector3.right), Vector3.one);
            }
            if (nf > 0) Draws.Instanced(hkFeatherMesh, 0, mat, hkFM, nf, null, ShadowCastingMode.Off, true);
        }
        // the cat and the butterfly of step U523 (cbD, YXZ, z mirrored): the butterfly turned about y, its wings rolled about z
        // (-wa left, +wa right), 1.4 times the size; the hunting cat is drawn with the others (Purr)
        void ButterflyHunt()
        {
            var cb = View.Catfly;
            if (cb == null || cbBodyMesh == null || cbWLMesh == null || cbWRMesh == null) return;
            cb.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!cb.Shown) return;
            var at = LandView.ToWorld(cb.X, cb.Y, cb.Z); var turn = Quaternion.AngleAxis(-(float)cb.DrawYaw * Mathf.Rad2Deg, Vector3.up); float S = (float)CatButterfly.SCALE, wa = (float)cb.Wa * Mathf.Rad2Deg;
            Draws.One(cbBodyMesh, Matrix4x4.TRS(at, turn, Vector3.one * S), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            Draws.One(cbWLMesh, Matrix4x4.TRS(at, turn * Quaternion.AngleAxis(-wa, Vector3.forward), Vector3.one * S), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            Draws.One(cbWRMesh, Matrix4x4.TRS(at, turn * Quaternion.AngleAxis(wa, Vector3.forward), Vector3.one * S), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // the rooster fight of step U524 (ptbD, YXZ, z mirrored): each bird turned about y and pitched about x (both mirrored),
        // puffed (x 1 + .06 puff, y 1 + .1 puff), 1.15 times its size; the wings hinged as on the farm roosters (Roost); the
        // feathers turned (YXZ, mirrored), red and dark by turns. The farm's rooster leaves Roost while it fights.
        void RoosterBrawl()
        {
            var pt = View.RoosterFight;
            if (pt == null || roMesh == null || wingMesh == null || ptbBlackMesh == null || ptbWingMesh == null || ptbFeatherRMesh == null || ptbFeatherKMesh == null) return;
            double t = Time.time;
            pt.Update(Mathf.Min(Time.deltaTime, .1f), t);
            for (int k = 0; k < 2; k++)
            {
                if (!pt.Shown[k]) continue;
                var r = pt.Poses[k]; float s = (float)(RoosterFight.S * r.Size);
                var at = LandView.ToWorld(r.X + TerraMath.Wdx(r.X, r.Z), View.Land.StandY(r.X, r.Z) + r.Hop, r.Z + TerraMath.Wdz(r.X, r.Z));
                var q = Quaternion.AngleAxis(-(float)r.Ry * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)r.Pitch * Mathf.Rad2Deg, Vector3.right);
                var body = Matrix4x4.TRS(at, q, new Vector3(s * (float)(1 + .06 * r.Puff), s * (float)(1 + .1 * r.Puff), s));
                Draws.One(k == 0 ? roMesh : ptbBlackMesh, body, mat, 0, null, 0, null, ShadowCastingMode.On, true);
                for (int sg = 1; sg >= -1; sg -= 2)
                    Draws.One(k == 0 ? wingMesh : ptbWingMesh, body * Matrix4x4.TRS(new Vector3(sg * .08f, .165f, .005f), Quaternion.AngleAxis(sg * (float)r.Wing * Mathf.Rad2Deg, Vector3.forward), Vector3.one), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            for (int n = 0; n < pt.Nf; n++)
            {
                var f = pt.Feathers[n];
                var fq = Quaternion.AngleAxis(-(float)f.Ry * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)f.Rx * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis((float)f.Rz * Mathf.Rad2Deg, Vector3.forward);
                Draws.One(n % 2 == 1 ? ptbFeatherKMesh : ptbFeatherRMesh, Matrix4x4.TRS(LandView.ToWorld(f.X, f.Y, f.Z), fq, Vector3.one * 1.15f), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
        }

        // the fox cubs of step U525 (lsyDraw): each fox turned about y (mirrored), sized by its scale and how far out it is, sunk as it
        // hides; reared about (0, 0, hz), pitched about (0, hy, 0) (both mirrored) and rolled about z; the den turned about y and grown;
        // the mouse in the vixen's or a cub's mouth, or on the ground
        Matrix4x4 FoxPose(FoxAnim a, double sc, double hz, double hy)
        {
            double sk = .75 + .25 * a.Vis;
            var m = Matrix4x4.TRS(LandView.ToWorld(a.X, View.Land.StandY(a.X, a.Z) + a.Lift - (1 - a.Vis) * .1, a.Z), Quaternion.AngleAxis(-(float)a.Ry * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)(sc * sk));
            if (a.Rear > .001) m = m * Matrix4x4.Translate(new Vector3(0, 0, -(float)hz)) * Matrix4x4.Rotate(Quaternion.AngleAxis((float)a.Rear * Mathf.Rad2Deg, Vector3.right)) * Matrix4x4.Translate(new Vector3(0, 0, (float)hz));
            if (System.Math.Abs(a.Pitch) > .001) m = m * Matrix4x4.Translate(new Vector3(0, (float)hy, 0)) * Matrix4x4.Rotate(Quaternion.AngleAxis(-(float)a.Pitch * Mathf.Rad2Deg, Vector3.right)) * Matrix4x4.Translate(new Vector3(0, -(float)hy, 0));
            if (System.Math.Abs(a.Roll) > .001) m = m * Matrix4x4.Rotate(Quaternion.AngleAxis((float)a.Roll * Mathf.Rad2Deg, Vector3.forward));
            return m;
        }
        void FoxDen()
        {
            var fx = View.FoxCubs;
            if (fx == null || lsyVixenMesh == null || lsyCubMesh == null || lsyDenMesh == null || lsyMouseMesh == null) return;
            fx.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (fx.DenShown)
                Draws.One(lsyDenMesh, Matrix4x4.TRS(LandView.ToWorld(fx.Sx, View.Land.StandY(fx.Sx, fx.Sz) - .02, fx.Sz), Quaternion.AngleAxis(-(float)fx.Sry * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)System.Math.Max(.001, fx.Sv)), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            var vm = Matrix4x4.identity;
            if (fx.VixenShown)
            {
                vm = FoxPose(fx.V, FoxCubs.VIXEN, -.075, .12);
                Draws.One(lsyVixenMesh, vm, mat, 0, null, 0, null, ShadowCastingMode.On, true);
            }
            for (int k = 0; k < fx.Cubs.Count && k < lsyCM.Length; k++)
            {
                var c = fx.Cubs[k];
                if (!fx.CubShown(c)) continue;
                lsyCM[k] = FoxPose(c, FoxCubs.CUB, -.06, .1);
                Draws.One(lsyCubMesh, lsyCM[k], mat, 0, null, 0, null, ShadowCastingMode.On, true);
            }
            if (!fx.MouseShown) return;
            var mo = fx.Mo; Matrix4x4 mm;
            var turn = Matrix4x4.Rotate(Quaternion.AngleAxis(-90, Vector3.up));
            if (mo.St == "mouth") mm = vm * Matrix4x4.Translate(new Vector3(0, .14f, -.255f)) * turn;
            else if (mo.St == "cub" && mo.Ci >= 0 && mo.Ci < lsyCM.Length) mm = lsyCM[mo.Ci] * Matrix4x4.Translate(new Vector3(0, .13f, -.215f)) * turn * Matrix4x4.Scale(Vector3.one * (float)mo.K);
            else mm = Matrix4x4.TRS(LandView.ToWorld(mo.X, View.Land.StandY(mo.X, mo.Z) + .016, mo.Z), Quaternion.AngleAxis(-(float)mo.Ry * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)System.Math.Max(.001, mo.K));
            Draws.One(lsyMouseMesh, mm, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // the rooks of step U534: the scene gives three.js matrices
        void RookVisit()
        {
            var gr = View.Rooks;
            if (gr == null || grBodyMesh == null || grWingMesh == null || grTwigMesh == null || grNestMesh == null) return;
            gr.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            for (int k = 0; k < gr.NNest; k++) Draws.One(grNestMesh, ThreeM(gr.NestM[k]), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            for (int n = 0; n < gr.Count; n++)
            {
                Draws.One(Forge.Aloft(grBodyMesh, gr.WingOn[n]), ThreeM(gr.BodyM[n]), mat, 0, null, 0, null, ShadowCastingMode.On, true);
                if (gr.WingOn[n]) Draws.One(grWingMesh, ThreeM(gr.WingM[n]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            for (int k = 0; k < gr.NTwig; k++) Draws.One(grTwigMesh, ThreeM(gr.TwigM[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // the log raft of step U546: the scene gives three.js matrices for the raft, the raftsman and his pole
        void RaftPole()
        {
            var plt = View.LogRaft;
            if (plt == null || pltRaftMesh == null || pltManMesh == null || pltPoleMesh == null) return;
            plt.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!plt.Shown) return;
            Draws.One(pltRaftMesh, ThreeM(plt.Raft), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            Draws.One(pltManMesh, ThreeM(plt.Man), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            Draws.One(pltPoleMesh, ThreeM(plt.Pole), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // the rowing race of step U547: the scene gives three.js matrices; the stripe on each hull in its boat's colour (red, blue)
        void RowRace()
        {
            var rg = View.BoatRace;
            if (rg == null || rgtBoatMesh == null || rgtStripeMesh == null || rgtRowerMesh == null || rgtOarMesh == null || mzvMat == null) return;
            rg.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!rg.Shown) return;
            for (int i = 0; i < 2; i++)
            {
                var hm = ThreeM(rg.Hull[i]);
                Draws.One(rgtBoatMesh, hm, mat, 0, null, 0, null, ShadowCastingMode.On, true);
                Draws.One(rgtStripeMesh, hm, mzvMat, 0, null, 0, rgtProps[i], ShadowCastingMode.Off, true);
                Draws.One(rgtRowerMesh, ThreeM(rg.Rower[i]), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            }
            for (int k = 0; k < 4; k++) Draws.One(rgtOarMesh, ThreeM(rg.Oar[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // updateWishMark: the yellow pin over the building a resident's wish is for, bobbing and turning (step U644)
        void WishMark()
        {
            var w = View.Wishes?.Now;
            if (w == null || w.bt == "" || wishMark == null || View.Photo || View.Quiet || View.Signs) return;
            float t = Time.time, top = w.bt == "hall" ? 2.9f : 2.2f;
            var at = LandView.ToWorld(w.i + 1, LandShape.LevelY(View.Land.Heights[View.Land.Idx(w.i, w.j)]) + top, w.j + 1) + Vector3.up * (Mathf.Sin(t * 2.2f) * .09f);
            Draws.One(wishMark, Matrix4x4.TRS(at, Quaternion.AngleAxis(-t * .8f * Mathf.Rad2Deg, Vector3.up), Vector3.one * 1.4f), mat, 0, null, 0, null, ShadowCastingMode.Off, false);
        }

        // the resident scenes from step U556 on: each moves its resident and gives three.js matrices for its props by mesh name
        FieldView fields; readonly DownView down = new DownView(); readonly CorollaView corollas = new CorollaView();
        // step U1094: a scene may use a model of its own (own_…) that is in none of the lists above: the pedals of the bicycle were in none and nobody saw them
        bool Found(string name, out Mesh mesh)
        {
            if (sceneMesh.TryGetValue(name, out mesh)) return mesh != null; if (name.StartsWith("own_", System.StringComparison.Ordinal) && View.Land.ArtRevision >= 455) mesh = BuildingView.Later(name, QualitySettings.activeColorSpace == ColorSpace.Gamma);
            sceneMesh[name] = mesh; return mesh != null;
        }
        // what rises from the samovar and from the fresh cups
        void Steaming(Tealife tea)
        {
            float now = Time.time; for (int n = 0; n < tea.NSteam; n++)
            {
                var s = tea.Steams[n]; bool big = n == 0 && s[3] >= 1; int of = big ? 6 : 3; float high = big ? .15f : .075f; for (int k = 0; k < of; k++)
                {
                    float t = Mathf.Repeat(now * (big ? .42f : .34f) + (float)k / of + n * .37f, 1), sway = Mathf.Sin(now * 1.1f + k * 2.1f + n) * .012f * t; Draws.Puffs.Soft(s[0] + sway, s[1] + high * t, s[2] + sway * .6, (big ? .012f : .006f) + (big ? .022f : .013f) * t, t, new Color(.96f, .97f, 1), (big ? .34f : .30f) * (float)s[3] * Mathf.Min(1, t * 6), 700 + n * 8 + k);
                }
            }
        }
        // what rises from the soup and the honey drink of a dinner in the grove (step U1251)
        static readonly double[][] dinnerSteam = { new double[4], new double[4], new double[4], new double[4], new double[4], new double[4], new double[4], new double[4], new double[4], new double[4], new double[4], new double[4] };
        void Steaming(Grovelife dinner)
        {
            float now = Time.time; int n = dinner.Steams(dinnerSteam); for (int k = 0; k < n; k++) for (int q = 0; q < 3; q++) { var s = dinnerSteam[k]; float t = Mathf.Repeat(now * .36f + q / 3f + k * .37f, 1), sway = Mathf.Sin(now * 1.1f + q * 2.1f + k) * .010f * t; Draws.Puffs.Soft(s[0] + sway, s[1] + .070f * t, s[2] + sway * .6, .006f + .013f * t, t, new Color(.96f, .97f, 1), .28f * (float)s[3] * Mathf.Min(1, t * 6), 900 + dinner.Nth * 40 + k * 3 + q); }
        }
        TentView tentmap; JamView jamview; HoneyView honeyview; PussView pussview; WoofView woofview; readonly Matrix4x4[] ringM = new Matrix4x4[Cats.N], charmM = new Matrix4x4[1]; readonly Vector4[] ringC = new Vector4[Cats.N], charmC = new Vector4[1]; MaterialPropertyBlock ringProps, charmProps;
        // step U1264: an elephant before the berry bush: who stood there when the player came is left out of the picture as long as the player is there; afterwards nobody walks in (LandShape.Kept)
        double[] alone; float aloneSince; readonly HashSet<object> gone = new HashSet<object>();
        bool Gone(object herd, double x, double z) { if (View.Land.Alone == null) return false; Alone(); if (gone.Contains(herd)) return true; var a = alone; if ((x - a[0]) * (x - a[0]) + (z - a[1]) * (z - a[1]) > (a[2] + .8) * (a[2] + .8)) return false; gone.Add(herd); return true; }      // the large ones of the page
        void Alone() { var a = View.Land.Alone; if (!ReferenceEquals(a, alone)) { alone = a; aloneSince = Time.time; gone.Clear(); } }
        bool Gone(WildScene herd)
        {
            Alone(); var a = alone; if (a == null) return false; if (gone.Contains(herd)) return true; if (Time.time - aloneSince > .8f) return false;
            foreach (var p in herd.Parts) for (int k = 0; k < p.N; k++) { double x = p.M[k][12] - a[0], z = p.M[k][14] - a[1]; if (x * x + z * z < a[2] * a[2]) { gone.Add(herd); return true; } } return false;
        }
        void ResidentScenes()
        {
            foreach (var scene in View.Scenes)
            {
                scene.Update(Mathf.Min(Time.deltaTime, .1f), Time.time); if (scene is Ploughing field && field.Tilled) (fields ??= new FieldView()).Draw(View, field, mat);   // step U900
                if (scene is Gathering feast && feast.Board is double[] board) View.Land.Around.Tell(null, board[0], board[1], board[2], 0, 1, 0, Gathering.BOARDWIDE, thing: true);      // step U1213: walkers go round the table
                if (scene is BirthdayFeast party && Draws.Flames != null) foreach (var q in party.Flames) Draws.Flames.Burn(LandView.ToWorld(q[0], q[1], q[2]), .020f * (float)q[3], .030f * (float)q[3], true);      // step U1213
                if (scene is Tealife tea && Draws.Puffs != null) Steaming(tea); if (scene is Grovelife dinner && Draws.Puffs != null) Steaming(dinner);      // step U1228
                if (scene is Cruise trip && trip.On) View.Land.Around.Tell(null, trip.Bx, LandShape.WATER, trip.Bz, System.Math.Sin(trip.Yaw), System.Math.Cos(trip.Yaw), .55, .55, thing: true);      // step U1232: ducks swam through the boat
                if (scene is Camplife camp) (tentmap ??= new TentView()).Draw(View, camp);      // step U1229
                if (scene is Skyride sky && sky.On && Draws.Flames != null) Draws.Flames.Burn(LandView.ToWorld(sky.Flame[0], sky.Flame[1], sky.Flame[2]), (float)sky.Flame[3], (float)sky.Flame[4], true);      // step U1240
                if (scene is Wooflife woof && woof.On) { (woofview ??= new WoofView()).Draw(woof); woof.Look(out double wx, out _, out double wz, out _); View.Land.Around.Tell(null, wx, View.Land.StandY(wx, wz), wz, 0, 1, .30, .30, thing: true); }      // step U1276
                if (scene is Pusslife puss && puss.On) { (pussview ??= new PussView()).Draw(puss); puss.Look(out double px, out _, out double pz, out _); View.Land.Around.Tell(null, px, View.Land.StandY(px, pz), pz, 0, 1, .20, .20, thing: true); }      // step U1275
                if (scene is Honeylife honey && honey.On) { (honeyview ??= new HoneyView()).Draw(honey); for (int q = 1; q < 3; q++) { honey.Look(q, out double hx, out _, out double hz, out _); View.Land.Around.Tell(null, hx, View.Land.StandY(hx, hz), hz, System.Math.Cos(honey.Turn), -System.Math.Sin(honey.Turn), .22, .20, thing: true); } }      // step U1273
                if (scene is Jamlife jam && (jam.On || jamview != null)) { (jamview ??= new JamView()).Draw(jam); if (jam.On) { jam.Middle1(out double jx, out double jy, out double jz); View.Land.Around.Tell(null, jx, jy, jz, System.Math.Cos(jam.Turn), -System.Math.Sin(jam.Turn), .62, .20, thing: true); } }      // step U1265
                if (scene is Vatlife vats) View.Vatcloths?.Draw(View, vats, Camera.main);      // step U1252
                if (scene is Boatberth mine) { (EarthTool.Boatcloths ??= new Boatcloth()).Draw(View); if (mine.Here) View.Land.Around.Tell(null, mine.Bx, LandShape.WATER, mine.Bz, System.Math.Sin(mine.Yaw), System.Math.Cos(mine.Yaw), .55, .55, thing: true); }      // step U1256
                if (scene is Freesail own && own.On) View.Land.Around.Tell(null, own.Me.Bx, LandShape.WATER, own.Me.Bz, System.Math.Sin(own.Me.Helm.Yaw), System.Math.Cos(own.Me.Helm.Yaw), .55, .55, thing: true);      // step U1258
                if (scene is Regatta race && race.On) foreach (var r in race.All) View.Land.Around.Tell(null, r.Bx, LandShape.WATER, r.Bz, System.Math.Sin(r.Helm.Yaw), System.Math.Cos(r.Helm.Yaw), .55, .55, thing: true);      // step U1257
                if (scene is Kiteflight kite && kite.On) (EarthTool.Sailpaper ??= new Kitepaper()).Draw(kite);      // step U1239
                if (scene is WildScene wild && Gone(wild)) continue;      // step U1264
                Draws.Alien = scene.F == null; foreach (var p in scene.Parts)
                {
                    if (p.N == 0 || !Found(p.Mesh, out var mesh) || View.Land.ArtRevision >= 455 && Grips.Sleeve(p.Mesh)) continue;   // step U726: the figures' own arms
                    var shadow = p.Shadow ? ShadowCastingMode.On : ShadowCastingMode.Off;
                    if (p.Clear != null) { Pictures(p, mesh); continue; }
                    if (p.Tint != null) { Tinted(p, mesh, shadow); continue; }
                    if (p.N == 1 && !Downs.Is(p.Mesh)) { var m = ThreeM(p.M[0]); if (p.Unlit < 0 || !Lost(m)) Draws.One(mesh, m, SceneMat(p), 0, null, 0, null, shadow, p.Unlit < 0); continue; }
                    int n = 0;
                    for (int k = 0; k < p.N && n < sceneM.Length; k++) { sceneM[n] = ThreeM(p.M[k]); if (p.Unlit < 0 || !Lost(sceneM[n])) n++; }      // step U1005: the strings of the balloons
                    if (n == 0 || Downs.Is(p.Mesh) && View.Land.ArtRevision >= 455 && down.Draw(p.Mesh, sceneM, n)) continue;      // step U1013
                    Draws.Instanced(mesh, 0, SceneMat(p), sceneM, n, null, shadow, p.Unlit < 0);
                }
                Draws.Alien = false; if (!(scene is FallingStars && View.Land.ArtRevision >= 455)) foreach (var l in scene.Lights) if (l.On && !(l.Flat && l.Y > LandShape.WATER + .05 && LamplightView.On)) SceneLight(l);      // a disc on the ground: step U792 lights the ground itself
                foreach (var c in scene.Clouds) if (c.N > 0 && !c.Off) SceneCloud(c);
            }
        }
        // step U1005: on a walk whoever comes before the camera is taken out of the picture (Figures.There, Core/Passing). What they hold and has one colour only went on hanging there without them
        static bool Lost(in Matrix4x4 at) => Draws.Part(new Vector3(at.m03, at.m13, at.m23)) < (Passing.GONE + Passing.WHOLE) * .5;
        // a glow of a scene (step U565): glowTex as a disc one unit across; a three.js point of size 1 is .2867 across under the 32° view
        void SceneLight(ResidentScene.Light l)
        {
            if (bogGlowMat == null) return;
            if (sceneDisc == null) { sceneDisc = FireView.Disc(.5f, 20); sceneGlow = new MaterialPropertyBlock(); }
            var c = Lin(l.Colour); float a = (float)l.Alpha; sceneGlow.SetVector(ColorId, new Vector4(c.r * a, c.g * a, c.b * a, 1));
            var at = LandView.ToWorld(l.X, l.Y, l.Z);
            var m = l.Flat ? Matrix4x4.TRS(at, Quaternion.AngleAxis(-(float)(l.Ry * Mathf.Rad2Deg), Vector3.up) * Quaternion.AngleAxis(90, Vector3.right), new Vector3((float)l.Wide, (float)l.Long, 1))
                           : Matrix4x4.TRS(at, Camera.main != null ? Camera.main.transform.rotation : Quaternion.identity, Vector3.one * (float)(l.Size * .2867));
            Draws.One(sceneDisc, m, bogGlowMat, 0, null, 0, sceneGlow, ShadowCastingMode.Off, false);
        }
        // many lights of a scene (step U627), as glows facing the camera; each is moved .9 toward it and made as much smaller, so that it looks the same and
        // the water does not cut it (a three.js point has one depth)
        Material closeGlowMat;
        void SceneCloud(ResidentScene.Points c)
        {
            var cam = Camera.main; if (bogGlowMat == null || cam == null) return;
            if (sceneDisc == null) { sceneDisc = FireView.Disc(.5f, 20); sceneGlow = new MaterialPropertyBlock(); }
            if (sceneTints == null) { sceneTints = new MaterialPropertyBlock(); sceneTint = new MaterialPropertyBlock(); }
            if (c.Close && closeGlowMat == null) { closeGlowMat = new Material(bogGlowMat); closeGlowMat.SetVector("_Lens", new Vector4(.08f, .4f, 0, 0)); } var glow = c.Close ? closeGlowMat : bogGlowMat;
            Vector3 eye = cam.transform.position, ahead = cam.transform.forward; var turn = cam.transform.rotation; float px = 2 * Mathf.Tan(cam.fieldOfView * .5f * Mathf.Deg2Rad) / Mathf.Max(320, Mathf.Min(Screen.height, 800)), a = (float)c.Alpha; var disc = c.Close ? sceneShine ??= NightLightsView.Shine() : sceneDisc; float wide = 1; if (c.Close) { wide = 2.1f; a *= 1.5f; }      // step U1139
            for (int from = 0; from < c.N; from += sceneM.Length)
            {
                int n = Mathf.Min(c.N - from, sceneM.Length);
                for (int k = 0; k < n; k++)
                {
                    var p = c.P[from + k]; var at = LandView.ToWorld(p[0], p[1], p[2]); var way = eye - at; float far = way.magnitude, near = Mathf.Min(.9f / Mathf.Max(far, .01f), .5f);
                    float size = c.Pixels ? (float)c.Size * px * Mathf.Max(0, Vector3.Dot(at - eye, ahead)) : (float)(c.Size * p[6] * .2867) * wide;
                    sceneM[k] = Matrix4x4.TRS(at + way * near, turn, Vector3.one * (size * (1 - near))); sceneC[k] = new Vector4((float)p[3] * a, (float)p[4] * a, (float)p[5] * a, 1);
                }
                sceneTints.SetVectorArray(ColorId, sceneC); Draws.Instanced(disc, 0, glow, sceneM, n, sceneTints, ShadowCastingMode.Off, false);
            }
        }
        // the pictures of a part, over all that is there (step U582: the speech bubbles, the prototype's sprites with depthTest false)
        void Pictures(ResidentScene.Part p, Mesh mesh)
        {
            if (Says.Of(p.Mesh, out int said) && View.Land.ArtRevision >= 455 && Card(p, said)) return;
            if (sceneOverMat == null)
            {
                var sprite = Shader.Find("TerraMir/Sprite"); if (sprite == null) return;
                sceneOverMat = new Material(sprite) { renderQueue = 3010 }; sceneOverMat.SetFloat("_ZTest", (float)UnityEngine.Rendering.CompareFunction.Always); scenePicture = new MaterialPropertyBlock();
            }
            for (int k = 0; k < p.N; k++) { scenePicture.SetVector(ColorId, new Vector4(1, 1, 1, (float)p.Clear[k])); Draws.One(mesh, ThreeM(p.M[k]), sceneOverMat, 0, null, 0, scenePicture, ShadowCastingMode.Off, false); }
        }
        // step U1123: the cards of Core/Says instead of the page's squares, each growing out of the point of its tail
        readonly Mesh[] sayCards = new Mesh[Says.KINDS]; Material sayMat;
        bool Card(ResidentScene.Part p, int kind)
        {
            if (sayMat == null) { var s = Shader.Find("TerraMir/Says"); if (s == null) return false; sayMat = new Material(s) { mainTexture = Paints.Of("Says"), renderQueue = 3010 }; }
            var card = sayCards[kind]; if (card == null)
            {
                float a = kind / (float)Says.KINDS, b = (kind + 1) / (float)Says.KINDS, low = (float)(Says.TIP / 24 - 1); card = sayCards[kind] = new Mesh { name = "Says " + kind, vertices = new[] { new Vector3(-.5f, low, 0), new Vector3(.5f, low, 0), new Vector3(-.5f, 1 + low, 0), new Vector3(.5f, 1 + low, 0) }, normals = new[] { Vector3.up, Vector3.up, Vector3.up, Vector3.up }, uv = new[] { new Vector2(a, 0), new Vector2(b, 0), new Vector2(a, 1), new Vector2(b, 1) }, triangles = new[] { 0, 1, 2, 2, 1, 3 } };
            }
            sayTint ??= new MaterialPropertyBlock(); for (int k = 0; k < p.N; k++) { sayTint.SetVector(ColorId, new Vector4(1, 1, 1, Mathf.Clamp01((float)p.Clear[k] * 1.6f))); Draws.One(card, ThreeM(p.M[k]) * Matrix4x4.Scale(Vector3.one * (float)Says.Grown(p.Clear[k])), sayMat, 0, null, 0, sayTint, ShadowCastingMode.Off, false); }
            return true;
        }
        MaterialPropertyBlock sayTint;
        // a part with a colour for each instance (step U562): lit all at once, or see-through one by one
        void Tinted(ResidentScene.Part p, Mesh mesh, ShadowCastingMode shadow)
        {
            if (sceneTints == null) { sceneTints = new MaterialPropertyBlock(); sceneTint = new MaterialPropertyBlock(); }
            int n = Mathf.Min(p.N, sceneM.Length);
            for (int k = 0; k < n; k++) { var c = p.Tint[k]; sceneC[k] = new Vector4((float)c[0], (float)c[1], (float)c[2], (float)p.Alpha); sceneM[k] = ThreeM(p.M[k]); }
            if (p.Sheet)   // step U566: a sheet, without light, from both sides
            {
                if (sceneSheetMat == null) { var wing = Shader.Find("TerraMir/Wing"); if (wing == null) return; sceneSheetMat = new Material(wing) { enableInstancing = true }; sceneFlutterMat = new Material(wing) { enableInstancing = true }; sceneFlutterMat.SetFloat("_Painted", 1); }
                bool pool = p.Mesh == "rs_lu_puddle" && Pools(mesh); if (p.Mesh == "rs_lu_ring" && poolMat != null) return;      // step U1134: the drops draw their rings in the puddle itself (Shaders/Pool)
                sceneTints.SetVectorArray(ColorId, sceneC); Draws.Instanced(mesh, 0, pool ? poolMat : TerraMir.Core.Flutter.Is(p.Mesh) ? sceneFlutterMat : sceneSheetMat, sceneM, n, sceneTints, ShadowCastingMode.Off, false); return;
            }
            if (p.Alpha >= 1) { sceneTints.SetVectorArray(ColorId, sceneC); Draws.Instanced(mesh, 0, mzvMat != null ? mzvMat : mat, sceneM, n, sceneTints, shadow, true); return; }
            for (int k = 0; k < n; k++) { sceneTint.SetVector(ColorId, sceneC[k]); Draws.One(mesh, sceneM[k], SceneMat(p), 0, null, 0, sceneTint, shadow, false); }
        }
        Material poolMat; bool Pools(Mesh disc) { if (poolMat != null) return true; var s = View.Land.ArtRevision >= 455 ? Shader.Find("TerraMir/Pool") : null; if (s == null) return false; poolMat = new Material(s) { enableInstancing = true, renderQueue = 3001 }; poolMat.SetFloat("_Rim", disc.bounds.extents.x); return true; }
        // a part's material: the critters' own, or a plain colour without light
        Material sandMat, moatMat;
        Material SceneMat(ResidentScene.Part p)
        {
            if (p.Sandy || p.Wet) { if (sandMat == null) { var s = Shader.Find("TerraMir/Sand"); var w = Shader.Find("TerraMir/Moat"); sandMat = s != null ? new Material(s) { enableInstancing = true } : mat; moatMat = w != null ? new Material(w) { enableInstancing = true, renderQueue = 3001 } : mat; } return p.Wet ? moatMat : sandMat; }      // step U1285
            if (p.Unlit < 0 && p.Alpha >= 1) return mat;
            if (sceneMat.TryGetValue(p, out var m)) { if (p.Unlit >= 0) { var was = m.GetVector(ColorId); if (was.w != (float)p.Alpha) { was.w = (float)p.Alpha; m.SetVector(ColorId, was); } } return m; }   // a part may fade (step U625)
            var blob = Shader.Find("TerraMir/Blob"); if (blob == null) return mat; if (View.Land.ArtRevision >= 455 && p.Mesh == "own_lantern" && Shader.Find("TerraMir/Lantern") is Shader paper) return sceneMat[p] = new Material(paper) { enableInstancing = true };      // step U1177: paper with a flame in it
            var c = Lin(p.Unlit < 0 ? 0xffffff : p.Unlit); m = new Material(blob) { enableInstancing = true }; m.SetVector(ColorId, new Vector4(c.r, c.g, c.b, (float)p.Alpha));
            return sceneMat[p] = m;
        }

        // the tightrope of step U555: the scene moves its resident and gives three.js matrices for the bands, the rope and the pole
        void RopeWalk()
        {
            var tr = View.TightRope;
            if (tr == null || trpRopeMesh == null || trpBandMesh == null || trpPoleMesh == null) return;
            tr.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            for (int k = 0; k < tr.Bands; k++) Draws.One(trpBandMesh, ThreeM(tr.Band[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < tr.Ropes; k++) Draws.One(trpRopeMesh, ThreeM(tr.Rope[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (tr.PoleOn) Draws.One(trpPoleMesh, ThreeM(tr.Pole), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // the watering of step U554: the scene moves its resident and gives three.js matrices for the can, the drops and the glints
        void BedWater()
        {
            var bw = View.BedWatering;
            if (View.Bedside is Bedplay bed && bed.Pour >= 0 && lvCanMesh != null && lvDropMesh != null)      // step U1238: the can over the player's own bed, seen from where the camera stands
            {
                View.Decor.Pose(bed.C, out double ox, out double oy, out double oz, out _); double s = System.Math.Sin(bed.Side), c = System.Math.Cos(bed.Side); Vector3 In(double x, double y, double z) => LandView.ToWorld(ox + x * c + z * s, oy + y, oz - x * s + z * c);
                bed.Can(bed.Pour, out double cx, out double cy, out double cz, out double tip); Draws.One(lvCanMesh, Matrix4x4.TRS(In(cx, cy, cz), Quaternion.AngleAxis(-(float)(System.Math.Atan2(-c, s) * Mathf.Rad2Deg), Vector3.up) * Quaternion.AngleAxis(-(float)(tip * Mathf.Rad2Deg), Vector3.right), Vector3.one * (float)Bedplay.BIG), mat, 0);
                int n = 0; for (int k = 0; k < Bedplay.DROPS && n < lvBed.Length; k++) if (bed.Drop(k, out double x, out double y, out double z)) lvBed[n++] = Matrix4x4.TRS(In(x, y, z), Quaternion.identity, new Vector3(1, 1.9f, 1)); if (n > 0) Draws.Instanced(lvDropMesh, 0, lvDropMat != null ? lvDropMat : mat, lvBed, n, null, ShadowCastingMode.Off, false);
            }
            if (bw == null || lvCanMesh == null || lvDropMesh == null || lvGlintMesh == null) return;
            bw.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (bw.CanOn) Draws.One(lvCanMesh, ThreeM(bw.Can), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            for (int k = 0; k < bw.Drops; k++) lvDM[k] = ThreeM(bw.DropM[k]);
            if (bw.Drops > 0) Draws.Instanced(lvDropMesh, 0, lvDropMat != null ? lvDropMat : mat, lvDM, bw.Drops, null, ShadowCastingMode.Off, false);
            for (int k = 0; k < bw.Glints; k++) lvGM[k] = ThreeM(bw.GlintM[k]);
            if (bw.Glints > 0) Draws.Instanced(lvGlintMesh, 0, prbDropMat != null ? prbDropMat : mat, lvGM, bw.Glints, null, ShadowCastingMode.Off, false);
        }

        // the hammock of step U553: the scene moves its resident and gives three.js matrices for the cloth and its two ropes
        void HammockSwing()
        {
            var hk = View.TreeHammock;
            if (hk == null || gmkClothMesh == null || gmkRopeMesh == null) return;
            hk.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!hk.On) return;
            Draws.One(gmkClothMesh, ThreeM(hk.Cloth), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            foreach (var r in hk.Rope) Draws.One(gmkRopeMesh, ThreeM(r), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // the drying mushrooms of step U552: the scene moves its resident and gives three.js matrices for the props
        void MushroomDry()
        {
            var gr = View.MushroomString;
            if (gr == null || grbStumpMesh == null || grbRackMesh == null || grbMushMesh == null || grbLineMesh == null || grbNeedleMesh == null) return;
            gr.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (gr.StumpOn) Draws.One(grbStumpMesh, ThreeM(gr.Stump), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            if (gr.RackOn) Draws.One(grbRackMesh, ThreeM(gr.Rack), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            for (int k = 0; k < gr.Mush; k++) Draws.One(grbMushMesh, ThreeM(gr.MushM[k]), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            for (int k = 0; k < gr.Line; k++) Draws.One(grbLineMesh, ThreeM(gr.LineM[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (gr.NeedleOn) Draws.One(grbNeedleMesh, ThreeM(gr.Needle), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // the hail of step U550: the scene gives three.js matrices for the stones (no shadow, as in the prototype)
        void HailFall()
        {
            var hs = View.Hail;
            if (hs == null || hlStoneMesh == null) return;
            hs.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (hs.Count == 0) return;
            for (int k = 0; k < hs.Count; k++) hlM[k] = ThreeM(hs.M[k]);
            Draws.Instanced(hlStoneMesh, 0, mat, hlM, hs.Count, null, ShadowCastingMode.Off, true);
        }

        // the market day of step U548: the scene gives three.js matrices for the stalls round the market (casting shadows)
        void MarketStalls()
        {
            var bz = View.MarketDay;
            if (bz == null) return;
            bz.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!bz.Shown) return;
            for (int k = 0; k < 3; k++)
                if (bz.Vis[k] && bzrMeshes[k] != null) Draws.One(bzrMeshes[k], ThreeM(bz.M[k]), mat, 0, null, 0, null, ShadowCastingMode.On, true);
        }

        // the sailing boat of step U544: the scene gives three.js matrices for the hull and the sail (no shadow, as in the prototype)
        void SailRun()
        {
            var sb = View.Sailboat;
            if (sb == null || sbHullMesh == null || sbSailMesh == null) return;
            sb.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!sb.Shown) return;
            Draws.One(sbHullMesh, ThreeM(sb.M), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            Draws.One(sbSailMesh, ThreeM(sb.Sail), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // the hot-air balloon of step U543: the scene gives a three.js matrix (no shadow, as in the prototype); the flame unturned
        void BalloonFly()
        {
            var bl = View.Balloon;
            if (bl == null || blBalloonMesh == null) return;
            bl.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!bl.Shown) return;
            Draws.One(blBalloonMesh, ThreeM(bl.M), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (bl.FlameOn && blFlameMesh != null && blFlameMat != null)
                Draws.One(blFlameMesh, Matrix4x4.TRS(LandView.ToWorld(bl.Fx, bl.Fy, bl.Fz), Quaternion.identity, Vector3.one * (float)bl.Fs), blFlameMat, 0, null, 0, null, ShadowCastingMode.Off, false);
        }

        // the glowing sea of step U540: the scene gives three.js matrices; the specks unlit, the halos added, no shadows
        void SeaGlow()
        {
            var gls = View.GlowSea;
            if (gls == null || glsSpeckMesh == null || glsHaloMesh == null || glsSpeckMat == null || glsHaloMat == null) return;
            gls.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (gls.Shown == 0) return;
            for (int k = 0; k < gls.Shown; k++) { glsMM[k] = ThreeM(gls.M[k]); glsHM[k] = ThreeM(gls.H[k]); }
            Draws.Instanced(glsSpeckMesh, 0, glsSpeckMat, glsMM, gls.Shown, null, ShadowCastingMode.Off, false);
            Draws.Instanced(glsHaloMesh, 0, glsHaloMat, glsHM, gls.Shown, null, ShadowCastingMode.Off, false);
        }

        // the jackdaws on a chimney of step U539: the scene gives three.js matrices
        void JackdawPerch()
        {
            var gal = View.Jackdaws;
            if (gal == null || galBodyMesh == null || galWingLMesh == null || galWingRMesh == null) return;
            gal.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            for (int k = 0; k < gal.NB; k++) Draws.One(Forge.Aloft(galBodyMesh, Winged(gal.BodyM[k], gal.LeftM, gal.NW)), ThreeM(gal.BodyM[k]), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            for (int k = 0; k < gal.NW; k++)
            {
                Draws.One(galWingLMesh, ThreeM(gal.LeftM[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                Draws.One(galWingRMesh, ThreeM(gal.RightM[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
        }

        // the whirlwind of step U538: the scene gives three.js matrices; each bit in its colour (vxCol) through mzvMat
        void WhirlSpin()
        {
            var vx = View.Whirlwind;
            if (vx == null || vxBitMesh == null || mzvMat == null || vxProps == null) return;
            vx.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (vx.Shown == 0) return;
            var col = Whirlwind.COL[System.Math.Max(0, System.Math.Min(2, vx.Kd))];
            for (int k = 0; k < vx.Shown; k++)
            {
                vxM[k] = ThreeM(vx.M[k]);
                var l = Evening.Lin(col[vx.P[k].C]);
                vxC[k] = new Vector4((float)l[0], (float)l[1], (float)l[2], 1);
            }
            vxProps.SetVectorArray(ColorId, vxC);
            Draws.Instanced(vxBitMesh, 0, mzvMat, vxM, vx.Shown, vxProps, ShadowCastingMode.Off, true);
        }

        // the maple seeds of step U537: the scene gives three.js matrices
        void MapleSpin()
        {
            var kl = View.MapleSeeds;
            if (kl == null || klSeedMesh == null) return;
            kl.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            for (int k = 0; k < kl.Count; k++) Draws.One(klSeedMesh, ThreeM(kl.M[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // the red deer rut of step U536: the stags reuse the deer and antler meshes; the scene gives three.js matrices
        void StagFight()
        {
            var gon = View.DeerRut;
            if (gon == null || deerMesh == null || antlerMesh == null) return;
            gon.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            for (int k = 0; k < gon.Count; k++)
            {
                var m = ThreeM(gon.M[k]);
                Draws.One(deerMesh, m, mat, 0, null, 0, null, ShadowCastingMode.On, true);
                Draws.One(antlerMesh, m, mat, 0, null, 0, null, ShadowCastingMode.On, true);
            }
        }

        // the wolf on a far hill of step U535: the scene gives three.js matrices
        void WolfHowl()
        {
            var wf = View.HillWolf;
            if (wf == null || wfBodyMesh == null || wfHeadMesh == null) return;
            wf.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!wf.On) return;
            Draws.One(wfBodyMesh, ThreeM(wf.BodyM), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            Draws.One(wfHeadMesh, ThreeM(wf.HeadM), mat, 0, null, 0, null, ShadowCastingMode.On, true);
        }

        // the fieldfares of step U533: the scene gives three.js matrices
        void FieldfareFlock()
        {
            var ff = View.Fieldfares;
            if (ff == null || ffBodyMesh == null || ffWingMesh == null) return;
            ff.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            for (int n = 0; n < ff.Count; n++)
            {
                Draws.One(Forge.Aloft(ffBodyMesh, ff.WingOn[n]), ThreeM(ff.BodyM[n]), mat, 0, null, 0, null, ShadowCastingMode.On, true);
                if (ff.WingOn[n]) Draws.One(ffWingMesh, ThreeM(ff.WingM[n]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
        }

        // the jay caching acorns of step U532: the scene gives three.js matrices
        void JayAcorns()
        {
            var jy = View.JayCache;
            if (jy == null || jyBodyMesh == null || jyWingMesh == null || jyAcornMesh == null || jyLeafMesh == null) return;
            jy.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            for (int k = 0; k < jy.NLeaf; k++) Draws.One(jyLeafMesh, ThreeM(jy.LeafM[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (!jy.On) return;
            if (jy.Shown) Draws.One(Forge.Aloft(jyBodyMesh, jy.WingOn), ThreeM(jy.BirdM), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            if (jy.WingOn) Draws.One(jyWingMesh, ThreeM(jy.WingM), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            if (jy.AcornOn) Draws.One(jyAcornMesh, ThreeM(jy.AcornM), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // the black grouse lek of step U531: the scene gives three.js matrices (cocks first, then hens)
        void GrouseLek()
        {
            var tt = View.Grouse;
            if (tt == null || ttMaleMesh == null || ttHenMesh == null || ttWingMMesh == null || ttWingFMesh == null) return;
            tt.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            for (int k = 0; k < Grouse.NM + Grouse.NF; k++)
            {
                bool m = k < Grouse.NM;
                if (tt.BodyOn[k]) Draws.One(Forge.Aloft(m ? ttMaleMesh : ttHenMesh, tt.WingOn[k]), ThreeM(tt.BodyM[k]), mat, 0, null, 0, null, ShadowCastingMode.On, true);
                if (tt.WingOn[k]) Draws.One(m ? ttWingMMesh : ttWingFMesh, ThreeM(tt.WingM[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
        }

        // the boxing hares of step U530: the scene gives three.js matrices; all parts in the hares' summer coat
        void BoxingHares()
        {
            var hb = View.HareBox;
            if (hb == null || hareMesh == null || hbUpMesh == null || hbPawMesh == null || hareMat == null) return;
            hb.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (hb.NRun + hb.NUp == 0) { boxWhite = -1; return; }
            var first = hb.NRun > 0 ? hb.RunM[0] : hb.UpM[0]; float snow = View.Land.Cold(Mathf.FloorToInt((float)first[12]), Mathf.FloorToInt((float)first[14])) ? 1 : 0; boxWhite = boxWhite < 0 ? snow : Mathf.MoveTowards(boxWhite, snow, Time.deltaTime * .3f);
            Vector4 coat = Color.Lerp(Lin(Hares.SUMMER), hareWhite, boxWhite); for (int k = 0; k < boxC.Length; k++) boxC[k] = coat; hbProps.Clear(); hbProps.SetVectorArray(ColorId, boxC);
            for (int n = 0; n < hb.NRun; n++) hbRunM[n] = ThreeM(hb.RunM[n]);
            for (int n = 0; n < hb.NUp; n++) hbUpM[n] = ThreeM(hb.UpM[n]);
            for (int n = 0; n < hb.NPaw; n++) hbPawM[n] = ThreeM(hb.PawM[n]);
            if (hb.NRun > 0) Draws.Instanced(hareMesh, 0, hareMat, hbRunM, hb.NRun, hbProps, ShadowCastingMode.On, true);
            if (hb.NUp > 0) Draws.Instanced(hbUpMesh, 0, hareMat, hbUpM, hb.NUp, hbProps, ShadowCastingMode.On, true);
            if (hb.NPaw > 0) Draws.Instanced(hbPawMesh, 0, hareMat, hbPawM, hb.NPaw, hbProps, ShadowCastingMode.Off, true);
        }

        // the capercaillie lek of step U529: the scene gives three.js matrices
        void CapercaillieLek()
        {
            var gl = View.Capercaillie;
            if (gl == null || glhBodyMesh == null || glhHeadMesh == null || glhTailMesh == null || glhWingMesh == null) return;
            gl.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            for (int n = 0; n < gl.Count; n++)
            {
                Draws.One(glhBodyMesh, ThreeM(gl.BodyM[n]), mat, 0, null, 0, null, ShadowCastingMode.On, true);
                Draws.One(glhHeadMesh, ThreeM(gl.HeadM[n]), mat, 0, null, 0, null, ShadowCastingMode.On, true);
                Draws.One(glhTailMesh, ThreeM(gl.TailM[n]), mat, 0, null, 0, null, ShadowCastingMode.On, true);
                for (int w = 0; w < 2; w++) Draws.One(glhWingMesh, ThreeM(gl.WingM[n * 2 + w]), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            }
        }

        // the cuckoo chick of step U528: the scene gives three.js matrices
        void CuckooFeed()
        {
            var kk = View.CuckooChick;
            if (kk == null || kknChickMesh == null || kknGapeMesh == null || kknWingMesh == null || kknFoodMesh == null || kvrMesh == null || kvrWingMesh == null) return;
            if (kk.Perch.Rock == null) { var fl = View.GetComponent<FloraView>(); if (fl != null) kk.Perch.Rock = fl.BoulderTris(); }
            kk.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (kk.ChickShown) Draws.One(Forge.Aloft(kknChickMesh, kk.ChickWings), ThreeM(kk.ChickM), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            if (kk.GapeShown) Draws.One(kknGapeMesh, ThreeM(kk.GapeM), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (kk.ChickWings) for (int k = 0; k < 2; k++) Draws.One(kknWingMesh, ThreeM(kk.ChickWingM[k]), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            if (kk.BirdShown) Draws.One(Forge.Aloft(kvrMesh, kk.BirdWings), ThreeM(kk.BirdM), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            if (kk.BirdWings) for (int k = 0; k < 2; k++) Draws.One(kvrWingMesh, ThreeM(kk.BirdWingM[k]), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            if (kk.FoodShown) Draws.One(kknFoodMesh, ThreeM(kk.FoodM), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // the goat kids of step U527: the scene gives three.js matrices; the white and the brown kid tint the goat meshes
        void GoatKidsPlay()
        {
            var gk = View.GoatKids;
            if (gk == null || kztBodyMesh == null || kztHeadMesh == null || mzvMat == null) return;
            if (gk.Perch.Rock == null) { var fl = View.GetComponent<FloraView>(); if (fl != null) gk.Perch.Rock = fl.BoulderTris(); }
            gk.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            for (int n = 0; n < gk.Count; n++)
            {
                var pr = kztProps[gk.Kid[n]];
                Draws.One(kztBodyMesh, ThreeM(gk.BodyM[n]), mzvMat, 0, null, 0, pr, ShadowCastingMode.On, true);
                Draws.One(kztHeadMesh, ThreeM(gk.HeadM[n]), mzvMat, 0, null, 0, pr, ShadowCastingMode.On, true);
            }
        }

        // the crow and the fox of step U526: the scene gives three.js matrices; the rock it perches on is the boulder as drawn
        void CrowAndFox()
        {
            var kf = View.CrowFox;
            if (kf == null || kryCrowMesh == null || kryWingMesh == null || kryCheeseMesh == null || foxMesh == null) return;
            if (kf.Rock == null) { var fl = View.GetComponent<FloraView>(); if (fl != null) kf.Rock = fl.BoulderTris(); }
            kf.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (kf.CrowShown) Draws.One(Forge.Aloft(kryCrowMesh, kf.WingsShown), ThreeM(kf.CrowM), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            if (kf.WingsShown)
                for (int k = 0; k < 2; k++) Draws.One(kryWingMesh, ThreeM(kf.WingM[k]), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            if (kf.CheeseShown) Draws.One(kryCheeseMesh, ThreeM(kf.CheeseM), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (kf.FoxShown) Draws.One(foxMesh, ThreeM(kf.FoxM), mat, 0, null, 0, null, ShadowCastingMode.On, true);
        }

        // the sow with piglets of step U522: each turned about y, pitched about x (both mirrored for Unity) and rolled about z,
        // its size, tinted by its mud; the puddle turned about y (mirrored); the mud drops
        void SowAndPiglets()
        {
            var pg = View.FarmPigs;
            if (pg == null || pgfBodyMesh == null || pgfPuddleMesh == null || pgfMudMesh == null || mzvMat == null || pgfProps == null) return;
            pg.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!pg.Drawn) return;
            int n = 0;
            foreach (var h in pg.List)
            {
                if (n >= pgfBM.Length) break;
                double gx = h.X + h.Dx, gz = h.Z + h.Dz, hx = gx + TerraMath.Wdx(gx, gz), hz = gz + TerraMath.Wdz(gx, gz), hy = View.Land.StandY(gx, gz) + h.Lift;
                var q = Quaternion.AngleAxis(-(float)h.Rot * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)h.Pitch * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis((float)h.Roll * Mathf.Rad2Deg, Vector3.forward);
                pgfBM[n] = Matrix4x4.TRS(LandView.ToWorld(hx, hy, hz), q, Vector3.one * (float)System.Math.Max(.01, h.Sc * h.Grow));
                FarmPigs.Tint(h, out double cr, out double cg, out double cb);
                pgfC[n++] = new Vector4((float)cr, (float)cg, (float)cb, 1);
            }
            for (int k = n; k < pgfC.Length; k++) pgfC[k] = Vector4.one;
            pgfProps.SetVectorArray(ColorId, pgfC);
            if (n > 0) Draws.Instanced(pgfBodyMesh, 0, mzvMat, pgfBM, n, pgfProps, ShadowCastingMode.On, true);
            if (pg.PuddleShown)
            {
                double px = pg.Px + TerraMath.Wdx(pg.Px, pg.Pz), pz = pg.Pz + TerraMath.Wdz(pg.Px, pg.Pz);
                Draws.One(pgfPuddleMesh, Matrix4x4.TRS(LandView.ToWorld(px, View.Land.StandY(pg.Px, pg.Pz) + .004, pz), Quaternion.AngleAxis(-(float)pg.PuddleRy * Mathf.Rad2Deg, Vector3.up), new Vector3((float)pg.Pud, 1, (float)pg.Pud)), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            int nd = 0;
            foreach (var p in pg.Drops)
            {
                if (p.A >= p.L) continue;
                pgfDM[nd++] = Matrix4x4.TRS(LandView.ToWorld(p.X + TerraMath.Wdx(p.X, p.Z), p.Y, p.Z + TerraMath.Wdz(p.X, p.Z)), Quaternion.identity, Vector3.one * (float)FarmPigs.DropScale(p));
            }
            if (nd > 0) Draws.Instanced(pgfMudMesh, 0, mat, pgfDM, nd, null, ShadowCastingMode.Off, true);
        }
        void WhaleSharkSwim()
        {
            var ws = View.WhaleShark;
            if (ws == null || wshMesh == null || wshJawMesh == null || wshRearMesh == null || wshTailMesh == null || wshPilotMesh == null || wshSpeckMesh == null) return;
            ws.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (ws.Shown)
            {
                var o = ws.BodyAt;
                var bm = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)o[4] * Mathf.Rad2Deg, Vector3.right), Vector3.one);
                Draws.One(wshMesh, bm, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                Draws.One(wshJawMesh, bm * Matrix4x4.TRS(new Vector3(0, -.04f, -1.01f), Quaternion.identity, new Vector3(1, (float)ws.JawS, 1)), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                var rm = bm * Matrix4x4.TRS(new Vector3(0, 0, .12f), Quaternion.AngleAxis(-(float)ws.RearA * Mathf.Rad2Deg, Vector3.up), Vector3.one);
                Draws.One(wshRearMesh, rm, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                Draws.One(wshTailMesh, rm * Matrix4x4.TRS(new Vector3(0, 0, .74f), Quaternion.AngleAxis(-(float)ws.TailA * Mathf.Rad2Deg, Vector3.up), Vector3.one), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                for (int k = 0; k < WhaleShark.PILOTS; k++)
                {
                    var p = ws.PilotAt[k];
                    wshPM[k] = Matrix4x4.TRS(LandView.ToWorld(p[0], p[1], p[2]), Quaternion.AngleAxis(-(float)p[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one);
                }
                Draws.Instanced(wshPilotMesh, 0, mat, wshPM, WhaleShark.PILOTS, null, ShadowCastingMode.Off, true);
            }
            for (int k = 0; k < ws.NK; k++)
            {
                var o = ws.KAt[k];
                wshKM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)o[4]);
            }
            if (ws.NK > 0) Draws.Instanced(wshSpeckMesh, 0, mat, wshKM, ws.NK, null, ShadowCastingMode.Off, true);
        }
        // the frigatebirds of step U270: the males turned about y and pitched about x, the females also banked about z (YXZ, mirrored
        // for Unity); the males' pouches at (0, .15, .16); on each bird the right wing at (.06, .19, .02) swept back by the fold about y,
        // raised by the lift about z and shortened when folded, the left one mirrored
        void FrigateDisplay()
        {
            var fb = View.Frigatebirds;
            if (fb == null || frgMaleMesh == null || frgFemaleMesh == null || frgPouchMesh == null || frgWingRMesh == null || frgWingLMesh == null) return;
            fb.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!fb.Shown) return;
            if (sceneMesh.ContainsKey("own_frg_he")) { FrigateHearts(fb); return; }
            for (int n = 0; n < 2 * Frigatebirds.N; n++)
            {
                bool male = n < Frigatebirds.N;
                var o = male ? fb.MaleAt[n] : fb.FemaleAt[n - Frigatebirds.N];
                var rot = Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)o[4] * Mathf.Rad2Deg, Vector3.right);
                if (!male) rot = rot * Quaternion.AngleAxis((float)o[5] * Mathf.Rad2Deg, Vector3.forward);
                var bm = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), rot, Vector3.one * (float)(male ? o[5] : o[6]));
                if (male)
                {
                    float f = (float)o[6];
                    frgBM[n] = bm; frgPM[n] = bm * Matrix4x4.TRS(new Vector3(0, .15f, -.16f), Quaternion.identity, new Vector3(.14f * f, .13f * f, .13f * f));
                }
                else frgFM[n - Frigatebirds.N] = bm;
                float fold = (float)o[7] * Mathf.Rad2Deg, lift = (float)o[8] * Mathf.Rad2Deg, sx = (float)Frigatebirds.WingLen(o[7]);
                frgRM[n] = bm * Matrix4x4.TRS(new Vector3(.06f, .19f, -.02f), Quaternion.AngleAxis(-fold, Vector3.up) * Quaternion.AngleAxis(lift, Vector3.forward), new Vector3(sx, 1, 1));
                frgLM[n] = bm * Matrix4x4.TRS(new Vector3(-.06f, .19f, -.02f), Quaternion.AngleAxis(fold, Vector3.up) * Quaternion.AngleAxis(-lift, Vector3.forward), new Vector3(sx, 1, 1));
            }
            Draws.Instanced(frgMaleMesh, 0, mat, frgBM, Frigatebirds.N, null, ShadowCastingMode.Off, true);
            Draws.Instanced(frgPouchMesh, 0, mat, frgPM, Frigatebirds.N, null, ShadowCastingMode.Off, true);
            Draws.Instanced(frgFemaleMesh, 0, mat, frgFM, Frigatebirds.N, null, ShadowCastingMode.Off, true);
            Draws.Instanced(frgWingRMesh, 0, mat, frgRM, 2 * Frigatebirds.N, null, ShadowCastingMode.Off, true);
            Draws.Instanced(frgWingLMesh, 0, mat, frgLM, 2 * Frigatebirds.N, null, ShadowCastingMode.Off, true);
        }

        // step U997: the same birds drawn anew (Core/Pouches): a male at rest with folded wings, at its display with its head thrown back, its pouch a heart and its wings open; a female in the air without
        // legs that hang down, on the ground with folded wings
        readonly double[] frgHold = new double[5];
        void FrigateHearts(Frigatebirds fb)
        {
            for (int n = 0; n < Frigatebirds.N && n < fb.M.Count; n++)
            {
                var o = fb.MaleAt[n]; var q = fb.M[n]; Frigatebirds.Hold(q.Dk, q.Inf, Time.time, q.Ph, frgHold); double e = q.Dk;
                var bm = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)o[4] * Mathf.Rad2Deg, Vector3.right), Vector3.one * (float)o[5]); bool open = e > .06;
                Draws.One(sceneMesh[open ? "own_frg_show" : "own_frg_he"], bm, mat, 0, null, 0, null, ShadowCastingMode.On, true);
                Draws.One(sceneMesh["own_frg_head"], bm * Matrix4x4.TRS(FrgAt(Frigatebirds.NECK, 1), Quaternion.AngleAxis(-(float)frgHold[1] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)frgHold[0] * Mathf.Rad2Deg, Vector3.right), Vector3.one), mat, 0, null, 0, null, ShadowCastingMode.On, true);
                Draws.One(sceneMesh["own_frg_pouch"], bm * Matrix4x4.TRS(FrgAt(Frigatebirds.THROAT, 1), Quaternion.identity, Vector3.one * (float)frgHold[4]), mat, 0, null, 0, null, ShadowCastingMode.On, true);
                if (open) for (int s = -1; s <= 1; s += 2) Draws.One(sceneMesh[s > 0 ? "own_frg_right" : "own_frg_left"], bm * Matrix4x4.TRS(FrgAt(Frigatebirds.SHOULDER, s), Quaternion.AngleAxis(-s * 75 * (1 - (float)e), Vector3.up) * Quaternion.AngleAxis(s * (float)frgHold[3] * Mathf.Rad2Deg, Vector3.forward), new Vector3(.4f + .6f * (float)e, .7f + .3f * (float)e, 1)), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            }
            for (int n = 0; n < Frigatebirds.N && n < fb.F.Count; n++)
            {
                var o = fb.FemaleAt[n]; bool sits = fb.F[n].St == "perch", air = o[1] - View.Land.StandY(fb.F[n].X, fb.F[n].Z) > Frigatebirds.AIRBORNE;
                var bm = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)o[4] * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis((float)o[5] * Mathf.Rad2Deg, Vector3.forward), Vector3.one * (float)o[6]);
                Draws.One(sits ? sceneMesh["own_frg_she"] : air ? sceneMesh["own_frg_fly"] : frgFemaleMesh, bm, mat, 0, null, 0, null, ShadowCastingMode.On, true); if (sits) continue; float fold = (float)o[7] * Mathf.Rad2Deg, lift = (float)o[8] * Mathf.Rad2Deg;
                Draws.One(frgWingRMesh, bm * Matrix4x4.TRS(new Vector3(.05f, .19f, -.02f), Quaternion.AngleAxis(-fold, Vector3.up) * Quaternion.AngleAxis(lift, Vector3.forward), Vector3.one), mat, 0, null, 0, null, ShadowCastingMode.On, true);
                Draws.One(frgWingLMesh, bm * Matrix4x4.TRS(new Vector3(-.05f, .19f, -.02f), Quaternion.AngleAxis(fold, Vector3.up) * Quaternion.AngleAxis(-lift, Vector3.forward), Vector3.one), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            }
        }
        static Vector3 FrgAt(double[] p, int s) => new Vector3((float)p[0] * s, (float)p[1], -(float)p[2]);

        // updateCnd392's drawing (z mirrored: turned about y the other way, banked about z as it is): each condor's body, and its
        // shadow, a flat disc turned about y and scaled, black at .16 over the ground or the water. No shadows cast, as in the prototype
        void CondorKettle()
        {
            var cn = View.Condors;
            if (cn == null || cndMesh == null || cndShadowMesh == null) return;
            cn.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!cn.Shown) return;
            int n = 0;
            for (int k = 0; k < Condors.N; k++)
            {
                if (!cn.On[k]) continue;
                var o = cn.BodyAt[k]; var h = cn.ShadowAt[k];
                var rot = Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)o[4] * Mathf.Rad2Deg, Vector3.forward);
                cndBM[n] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), rot, Vector3.one * (float)o[5]);
                cndSM[n] = Matrix4x4.TRS(LandView.ToWorld(h[0], h[1], h[2]), Quaternion.AngleAxis(-(float)h[3] * Mathf.Rad2Deg, Vector3.up), new Vector3((float)h[4], 1, (float)h[5]));
                n++;
            }
            if (n == 0) return;
            Draws.Instanced(cndMesh, 0, mat, cndBM, n, null, ShadowCastingMode.Off, true);
            if (cndShadowMat != null) Draws.Instanced(cndShadowMesh, 0, cndShadowMat, cndSM, n, null, ShadowCastingMode.Off, false);
        }

        // step U774 (Core/BirdShade): the shadow of a bird in the air has its outline and a soft edge
        bool outlined;
        float Veil(float dark) => outlined ? (float)BirdShade.Layer(dark) : dark;
        Mesh Shadowed(Mesh old)
        {
            if (!BuildingView.Soft || !BuildingView.Living) return old; outlined = true; Forge.Wake(old); var e = old.bounds.extents; var pos = new List<double>(); var tri = new List<int>(); BirdShade.Make(e.x, e.z, pos, tri);
            var v = new Vector3[pos.Count / 3]; for (int k = 0; k < v.Length; k++) v[k] = LandView.ToWorld(pos[k * 3], pos[k * 3 + 1], pos[k * 3 + 2]); for (int t = 0; t + 2 < tri.Count; t += 3) (tri[t + 1], tri[t + 2]) = (tri[t + 2], tri[t + 1]);
            var m = new Mesh { name = old.name }; m.vertices = v; m.triangles = tri.ToArray(); m.RecalculateNormals(); m.RecalculateBounds(); return m;
        }

        // updateHmb393's drawing (z mirrored: turned about y and x the other way, about z as it is, the parts' places on it mirrored):
        // each bird's body, and on it two wing blurs, flat discs seen from both sides. No shadows cast, as in the prototype
        void HummingbirdSip()
        {
            var hb = View.Hummingbirds;
            if (hb == null || hmbMesh == null || hmbWingMesh == null) return;
            hb.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!hb.Shown) return;
            for (int k = 0; k < 2; k++)
            {
                var o = hb.BodyAt[k];
                var bm = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)o[4] * Mathf.Rad2Deg, Vector3.right), Vector3.one * (float)o[5]);
                hmbBM[k] = bm;
                for (int w = 0; w < 2; w++)
                {
                    float sg = w == 1 ? 1 : -1;
                    hmbWM[k * 2 + w] = bm * Matrix4x4.TRS(new Vector3(sg * .03f, .014f, -.004f), Quaternion.AngleAxis(sg * (float)hb.Flap[k] * Mathf.Rad2Deg, Vector3.forward) * Quaternion.AngleAxis(90, Vector3.right), new Vector3(.05f, .028f, 1));
                }
            }
            Draws.Instanced(hmbMesh, 0, mat, hmbBM, 2, null, ShadowCastingMode.Off, true);
            if (hmbWingMat != null) Draws.Instanced(hmbWingMesh, 0, hmbWingMat, hmbWM, 4, null, ShadowCastingMode.Off, false);
        }

        // updateArm394's drawing (z mirrored: turned about y and x the other way): each armadillo's body, or its rolled-up ball, the
        // holes it dug (flat on the ground) and the dirt clods flying. No shadows cast, as in the prototype
        void ArmadilloDig()
        {
            var ar = View.Armadillos;
            if (ar == null || armMesh == null || armBallMesh == null || armHoleMesh == null || armDirtMesh == null) return;
            ar.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!ar.Shown) return;
            int nb = 0, nl = 0;
            for (int k = 0; k < 2; k++)
            {
                if (ar.BodyOn[k]) armBM[nb++] = ArmPose(ar.BodyAt[k]);
                if (ar.BallOn[k]) armLM[nl++] = ArmPose(ar.BallAt[k]);
            }
            if (nb > 0) Draws.Instanced(armMesh, 0, mat, armBM, nb, null, ShadowCastingMode.Off, true);
            if (nl > 0) Draws.Instanced(armBallMesh, 0, mat, armLM, nl, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < ar.NHole; k++) { var o = ar.HoleAt[k]; armHM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.identity, Vector3.one * (float)o[3]); }
            if (ar.NHole > 0) Draws.Instanced(armHoleMesh, 0, mat, armHM, ar.NHole, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < ar.NDirt; k++) armDM[k] = ArmPose(ar.DirtAt[k]);
            if (ar.NDirt > 0) Draws.Instanced(armDirtMesh, 0, mat, armDM, ar.NDirt, null, ShadowCastingMode.Off, true);
        }

        // [x, y, z, turn about y, then about x, size] (YXZ) to a matrix, z mirrored
        static Matrix4x4 ArmPose(double[] o) => Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)o[4] * Mathf.Rad2Deg, Vector3.right), Vector3.one * (float)o[5]);

        // updateAtr395's drawing (z mirrored: turned about y and x the other way, about z as it is): the anteater's body, its legs
        // (front and hind, gone while it lies), its tail (folded over it while it lies), its tongue while it licks; the three termite
        // mounds, the scars torn in them, the termites running about. No shadows cast, as in the prototype
        void AnteaterFeed()
        {
            var an = View.Anteaters;
            if (an == null || atrMesh == null || atrLegFMesh == null || atrLegHMesh == null || atrTailMesh == null || atrTongueMesh == null || atrMoundMesh == null || atrScarMesh == null || atrBugMesh == null) return;
            an.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!an.Shown) return;
            Draws.One(atrMesh, ArmPose(an.BodyAt), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            int nf = 0, nh = 0;
            for (int k = 0; k < 4; k++)
                if (an.LegOn[k]) { if (k < 2) atrFM[nf++] = ArmPose(an.LegAt[k]); else atrHM[nh++] = ArmPose(an.LegAt[k]); }
            if (nf > 0) Draws.Instanced(atrLegFMesh, 0, mat, atrFM, nf, null, ShadowCastingMode.Off, true);
            if (nh > 0) Draws.Instanced(atrLegHMesh, 0, mat, atrHM, nh, null, ShadowCastingMode.Off, true);
            var tl = an.TailAt;
            var tq = Quaternion.AngleAxis(-(float)tl[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)tl[4] * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis((float)tl[5] * Mathf.Rad2Deg, Vector3.forward);
            Draws.One(atrTailMesh, Matrix4x4.TRS(LandView.ToWorld(tl[0], tl[1], tl[2]), tq, Vector3.one * (float)tl[6]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (an.TongueOn)
            {
                var tg = an.TongueAt;
                var gq = Quaternion.AngleAxis(-(float)tg[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)tg[4] * Mathf.Rad2Deg, Vector3.right);
                Draws.One(atrTongueMesh, Matrix4x4.TRS(LandView.ToWorld(tg[0], tg[1], tg[2]), gq, new Vector3((float)tg[5], (float)tg[5], (float)tg[6])), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            int ns = 0;
            for (int k = 0; k < 3; k++)
            {
                var o = an.MoundAt[k];
                atrMM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)o[4]);
                if (an.ScarOn[k]) atrSM[ns++] = ArmPose(an.ScarAt[k]);
            }
            Draws.Instanced(atrMoundMesh, 0, mat, atrMM, 3, null, ShadowCastingMode.Off, true);
            if (ns > 0) Draws.Instanced(atrScarMesh, 0, mat, atrSM, ns, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < an.NBug; k++) atrGM[k] = ArmPose(an.BugAt[k]);
            if (an.NBug > 0) Draws.Instanced(atrBugMesh, 0, mat, atrGM, an.NBug, null, ShadowCastingMode.Off, true);
        }

        // updateIbs396's drawing (z mirrored: turned about y and x the other way, about z as it is): each ibis standing (its body
        // pitched while it probes) or flying (the flying body, pitched as it rises or glides down, and its two wings flapping about
        // z), always its neck and its head. No shadows cast, as in the prototype
        void IbisFlock()
        {
            var ib = View.Ibises;
            if (ib == null || ibsMesh == null || ibsFlyMesh == null || ibsNeckMesh == null || ibsHeadMesh == null || ibsWingMesh == null) return;
            ib.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!ib.Shown) return;
            int ns = 0, nf = 0, nw = 0, n = ib.B.Count;
            for (int k = 0; k < n; k++)
            {
                if (!ib.Fly[k]) ibsBM[ns++] = ArmPose(ib.BodyAt[k]);
                else
                {
                    ibsFM[nf++] = ArmPose(ib.BodyAt[k]);
                    for (int s = 0; s < 2; s++)
                    {
                        var g = ib.WingAt[k * 2 + s];
                        ibsWM[nw++] = Matrix4x4.TRS(LandView.ToWorld(g[0], g[1], g[2]), Quaternion.AngleAxis(-(float)g[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)g[4] * Mathf.Rad2Deg, Vector3.forward), Vector3.one * (float)g[5]);
                    }
                }
                ibsNM[k] = ArmPose(ib.NeckAt[k]);
                ibsHM[k] = ArmPose(ib.HeadAt[k]);
            }
            if (ns > 0) Draws.Instanced(ibsMesh, 0, mat, ibsBM, ns, null, ShadowCastingMode.Off, true);
            if (nf > 0) Draws.Instanced(ibsFlyMesh, 0, mat, ibsFM, nf, null, ShadowCastingMode.Off, true);
            if (nw > 0) Draws.Instanced(ibsWingMesh, 0, mat, ibsWM, nw, null, ShadowCastingMode.Off, true);
            if (n > 0) { Draws.Instanced(ibsNeckMesh, 0, mat, ibsNM, n, null, ShadowCastingMode.Off, true); Draws.Instanced(ibsHeadMesh, 0, mat, ibsHM, n, null, ShadowCastingMode.Off, true); }
        }

        // updateTcn397's drawing (z mirrored: turned about y and x the other way, about z as it is): each toucan's body (pitched
        // forward in flight) and its head (looking about, thrown back to toss), its wings while it flies, the berry while it tosses
        // one. No shadows cast, as in the prototype
        void ToucanPerch()
        {
            var tu = View.Toucans;
            if (tu == null || tcnMesh == null || tcnHeadMesh == null || tcnWingMesh == null || tcnBerryMesh == null) return;
            tu.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!tu.Shown || tu.NDrawn == 0) return;
            int n = tu.NDrawn, nw = 0, nr = 0;
            for (int k = 0; k < n; k++)
            {
                tcnBM[k] = ArmPose(tu.BodyAt[k]);
                tcnHM[k] = ArmPose(tu.HeadAt[k]);
                if (tu.WingOn[k])
                    for (int s = 0; s < 2; s++)
                    {
                        var g = tu.WingAt[k * 2 + s];
                        tcnWM[nw++] = Matrix4x4.TRS(LandView.ToWorld(g[0], g[1], g[2]), Quaternion.AngleAxis(-(float)g[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)g[4] * Mathf.Rad2Deg, Vector3.forward), Vector3.one * (float)g[5]);
                    }
                if (tu.BerOn[k]) { var o = tu.BerAt[k]; tcnRM[nr++] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.identity, Vector3.one * (float)o[3]); }
            }
            Draws.Instanced(tcnMesh, 0, mat, tcnBM, n, null, ShadowCastingMode.Off, true);
            Draws.Instanced(tcnHeadMesh, 0, mat, tcnHM, n, null, ShadowCastingMode.Off, true);
            if (nw > 0) Draws.Instanced(tcnWingMesh, 0, mat, tcnWM, nw, null, ShadowCastingMode.Off, true);
            if (nr > 0) Draws.Instanced(tcnBerryMesh, 0, mat, tcnRM, nr, null, ShadowCastingMode.Off, true);
        }

        // updateKpc398's drawing (z mirrored: turned about y and x the other way, about z as it is): each monkey's body and head, its
        // two arms (splayed, swinging as it walks, raised to strike), the stone in its hand while it cracks nuts; the anvil stone, the
        // nut on it and the shell bits flying. No shadows cast, as in the prototype
        void CapuchinTroop()
        {
            var kc = View.Capuchins;
            if (kc == null || kpcMesh == null || kpcHeadMesh == null || kpcArmMesh == null || kpcStoneMesh == null || kpcAnvilMesh == null || kpcNutMesh == null || kpcShellMesh == null) return;
            kc.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!kc.Shown) return;
            int n = kc.NDrawn, ns = 0;
            for (int k = 0; k < n; k++)
            {
                kpcBM[k] = ArmPose(kc.BodyAt[k]);
                kpcHM[k] = ArmPose(kc.HeadAt[k]);
                for (int s = 0; s < 2; s++)
                {
                    var g = kc.ArmAt[k * 2 + s];
                    kpcAM[k * 2 + s] = Matrix4x4.TRS(LandView.ToWorld(g[0], g[1], g[2]), Quaternion.AngleAxis(-(float)g[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)g[4] * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis((float)g[5] * Mathf.Rad2Deg, Vector3.forward), Vector3.one * (float)g[6]);
                }
                if (kc.StoneOn[k]) { var o = kc.StoneAt[k]; kpcSM[ns++] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)o[4]); }
            }
            if (n > 0)
            {
                Draws.Instanced(kpcMesh, 0, mat, kpcBM, n, null, ShadowCastingMode.Off, true);
                Draws.Instanced(kpcHeadMesh, 0, mat, kpcHM, n, null, ShadowCastingMode.Off, true);
                Draws.Instanced(kpcArmMesh, 0, mat, kpcAM, n * 2, null, ShadowCastingMode.Off, true);
            }
            if (ns > 0) Draws.Instanced(kpcStoneMesh, 0, mat, kpcSM, ns, null, ShadowCastingMode.Off, true);
            var a = kc.AnvAt;
            Draws.One(kpcAnvilMesh, Matrix4x4.TRS(LandView.ToWorld(a[0], a[1], a[2]), Quaternion.AngleAxis(-(float)a[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)a[4]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (kc.NutOn) { var u = kc.NutAt; Draws.One(kpcNutMesh, Matrix4x4.TRS(LandView.ToWorld(u[0], u[1], u[2]), Quaternion.identity, Vector3.one * (float)u[3]), mat, 0, null, 0, null, ShadowCastingMode.Off, true); }
            for (int k = 0; k < kc.NShell; k++) kpcLM[k] = ArmPose(kc.ShellAt[k]);
            if (kc.NShell > 0) Draws.Instanced(kpcShellMesh, 0, mat, kpcLM, kc.NShell, null, ShadowCastingMode.Off, true);
        }

        // updateTpr399's drawing (z mirrored: turned about y and x the other way): the mother (dipping as she ducks) and the striped
        // calf, their legs swinging as they walk, the splash drops. No shadows cast, as in the prototype
        void TapirBath()
        {
            var tp = View.Tapirs;
            if (tp == null || tprMesh == null || tprCalfMesh == null || tprLegMesh == null || tprDropMesh == null) return;
            tp.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!tp.Shown) return;
            Draws.One(tprMesh, ArmPose(tp.BodyAt[0]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            Draws.One(tprCalfMesh, ArmPose(tp.BodyAt[1]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < 8; k++) tprLM[k] = ArmPose(tp.LegAt[k]);
            Draws.Instanced(tprLegMesh, 0, mat, tprLM, 8, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < tp.NDrop; k++) tprDM[k] = ArmPose(tp.DropAt[k]);
            if (tp.NDrop > 0) Draws.Instanced(tprDropMesh, 0, mat, tprDM, tp.NDrop, null, ShadowCastingMode.Off, true);
        }

        // updateNsh400's drawing (z mirrored: turned about y and x the other way, about z as it is): the five coatis in single file,
        // their bodies, heads nosing in the ground, ringed tails held up and swishing, legs swinging as they walk; the dirt bits.
        // No shadows cast, as in the prototype
        void CoatiTrail()
        {
            var ns = View.Coatis;
            if (ns == null || nshMesh == null || nshHeadMesh == null || nshTailMesh == null || nshLegMesh == null || nshBitMesh == null) return;
            ns.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!ns.Shown) return;
            for (int k = 0; k < Coatis.N; k++)
            {
                nshBM[k] = ArmPose(ns.BodyAt[k]); nshHM[k] = ArmPose(ns.HeadAt[k]);
                var a = ns.TailAt[k];
                nshTM[k] = Matrix4x4.TRS(LandView.ToWorld(a[0], a[1], a[2]), Quaternion.AngleAxis(-(float)a[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)a[4] * Mathf.Rad2Deg, Vector3.right)
                    * Quaternion.AngleAxis((float)a[5] * Mathf.Rad2Deg, Vector3.forward), Vector3.one * (float)a[6]);
            }
            Draws.Instanced(nshMesh, 0, mat, nshBM, Coatis.N, null, ShadowCastingMode.Off, true);
            Draws.Instanced(nshHeadMesh, 0, mat, nshHM, Coatis.N, null, ShadowCastingMode.Off, true);
            Draws.Instanced(nshTailMesh, 0, mat, nshTM, Coatis.N, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < 4 * Coatis.N; k++) nshLM[k] = ArmPose(ns.LegAt[k]);
            Draws.Instanced(nshLegMesh, 0, mat, nshLM, 4 * Coatis.N, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < ns.NBit; k++) nshXM[k] = ArmPose(ns.BitAt[k]);
            if (ns.NBit > 0) Draws.Instanced(nshBitMesh, 0, mat, nshXM, ns.NBit, null, ShadowCastingMode.Off, true);
        }

        // [x, y, z, turn about y, then about x, then about z, size] (YXZ), z mirrored: turned about y and x the other way, about z as it is
        // step U760: a scene that finds its place by the cells of the shore stays with them; it is drawn as far aside as the ground of (x, z) is
        Matrix4x4 Aside(double x, double z) => View.Land.ArtRevision >= 455 ? Matrix4x4.Translate(LandView.ToWorld(TerraMath.Wdx(x, z), 0, TerraMath.Wdz(x, z))) : Matrix4x4.identity;
        static Matrix4x4 YxzPose(double[] a) => Matrix4x4.TRS(LandView.ToWorld(a[0], a[1], a[2]), Quaternion.AngleAxis(-(float)a[3] * Mathf.Rad2Deg, Vector3.up)
            * Quaternion.AngleAxis(-(float)a[4] * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis((float)a[5] * Mathf.Rad2Deg, Vector3.forward), Vector3.one * (float)a[6]);

        // updateIpe401's drawing: the yellow flower clusters on the golden trees' crowns, the petals fluttering down and the carpet
        // under the trees. The counts stay as the prototype leaves them. No shadows cast, as in the prototype
        void GoldenBloom()
        {
            var ip = View.GoldenTrees;
            if (ip == null || ipeFlowerMesh == null || ipePetalMesh == null || ipeCarpetMesh == null) return;
            ip.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            for (int k = 0; k < ip.NFlower; k++) ipeFM[k] = YxzPose(ip.FlowerAt[k]);
            if (ip.NFlower > 0 && !(View.Land.ArtRevision >= 455 && corollas.Draw(ipeFM, ip.NFlower))) Draws.Instanced(ipeFlowerMesh, 0, mat, ipeFM, ip.NFlower, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < ip.NPetal; k++) ipePM[k] = YxzPose(ip.PetalAt[k]);
            if (ip.NPetal > 0) Draws.Instanced(ipePetalMesh, 0, mat, ipePM, ip.NPetal, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < ip.NCarpet; k++) ipeCM[k] = YxzPose(ip.CarpetAt[k]);
            if (ip.NCarpet > 0) Draws.Instanced(ipeCarpetMesh, 0, mat, ipeCM, ip.NCarpet, null, ShadowCastingMode.Off, true);
        }

        // updateJgr402's drawing (z mirrored: turned about y and x the other way, about z as it is): the spotted body crouching and
        // lunging, the head nodding and shaking, the tail, the legs swinging (the right forepaw striking), the splash drops. No shadows
        // cast, as in the prototype
        void JaguarWade()
        {
            var jg = View.Jaguar;
            if (jg == null || jgrMesh == null || jgrHeadMesh == null || jgrTailMesh == null || jgrLegMesh == null || jgrDropMesh == null) return;
            jg.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!jg.Shown) return; var aside = Aside(jg.X, jg.Z);
            Draws.One(jgrMesh, aside * ArmPose(jg.BodyAt), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            Draws.One(jgrHeadMesh, aside * YxzPose(jg.HeadAt), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            Draws.One(jgrTailMesh, aside * ArmPose(jg.TailAt), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < 4; k++) jgrLM[k] = aside * ArmPose(jg.LegAt[k]);
            Draws.Instanced(jgrLegMesh, 0, mat, jgrLM, 4, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < jg.NDrop; k++) jgrDM[k] = aside * ArmPose(jg.DropAt[k]);
            if (jg.NDrop > 0) Draws.Instanced(jgrDropMesh, 0, mat, jgrDM, jg.NDrop, null, ShadowCastingMode.Off, true);
        }

        // updateLct403's drawing (z mirrored: turned about y and x the other way, about z as it is): the sandy nest mound, the cleared
        // strip along the trail (each piece stretched to its share of the trail), the ants, the leaf pieces held up like sails. No
        // shadows cast, as in the prototype
        void LeafcutterTrail()
        {
            var la = View.LeafcutterAnts;
            if (la == null || lctNestMesh == null || lctStripMesh == null || lctAntMesh == null || lctLeafMesh == null) return;
            la.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!la.Shown) return;
            Draws.One(lctNestMesh, ArmPose(la.NestAt), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < LeafcutterAnts.STRIP; k++)
            {
                var s = la.StripAt[k];
                lctSM[k] = Matrix4x4.TRS(LandView.ToWorld(s[0], s[1], s[2]), Quaternion.AngleAxis(-(float)s[3] * Mathf.Rad2Deg, Vector3.up), new Vector3((float)s[4], 1, (float)s[5]));
            }
            Draws.Instanced(lctStripMesh, 0, mat, lctSM, LeafcutterAnts.STRIP, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < LeafcutterAnts.ANTS; k++) lctAM[k] = ArmPose(la.AntAt[k]);
            Draws.Instanced(lctAntMesh, 0, mat, lctAM, LeafcutterAnts.ANTS, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < la.NLeaf; k++) lctLM[k] = YxzPose(la.LeafAt[k]);
            if (la.NLeaf > 0) Draws.Instanced(lctLeafMesh, 0, mat, lctLM, la.NLeaf, null, ShadowCastingMode.Off, true);
        }

        // updateMcw404's drawing (z mirrored: turned about y and x the other way, about z as it is): the scarlet macaws, clinging to
        // the bank with folded wings or flying with flapping ones, the clay crumbs. The counts stay as the prototype leaves them. No
        // shadows cast, as in the prototype
        void MacawLick()
        {
            var mc = View.Macaws;
            if (mc == null || mcwMesh == null || mcwFoldMesh == null || mcwWRMesh == null || mcwWLMesh == null || mcwCrumbMesh == null) return;
            mc.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            for (int k = 0; k < mc.NBird; k++) { mcwBM[k] = ArmPose(mc.BodyAt[k]); mcwFM[k] = ArmPose(mc.FoldAt[k]); mcwRM[k] = YxzPose(mc.WingRAt[k]); mcwLM[k] = YxzPose(mc.WingLAt[k]); }
            if (mc.NBird > 0)
            {
                Draws.Instanced(mcwMesh, 0, mat, mcwBM, mc.NBird, null, ShadowCastingMode.Off, true);
                Draws.Instanced(mcwFoldMesh, 0, mat, mcwFM, mc.NBird, null, ShadowCastingMode.Off, true);
                Draws.Instanced(mcwWRMesh, 0, mat, mcwRM, mc.NBird, null, ShadowCastingMode.Off, true);
                Draws.Instanced(mcwWLMesh, 0, mat, mcwLM, mc.NBird, null, ShadowCastingMode.Off, true);
            }
            for (int k = 0; k < mc.NCrumb; k++) mcwCM[k] = ArmPose(mc.CrumbAt[k]);
            if (mc.NCrumb > 0) Draws.Instanced(mcwCrumbMesh, 0, mat, mcwCM, mc.NCrumb, null, ShadowCastingMode.Off, true);
        }

        // updateHwl405's drawing (z mirrored: turned about y and x the other way, about z as it is): the four howlers on the two
        // crown tops, leaning as they roar, heads up and jaws open, tails swaying. No shadows cast, as in the prototype
        void HowlerChorus()
        {
            var hw = View.Howlers;
            if (hw == null || hwlMesh == null || hwlHeadMesh == null || hwlJawMesh == null || hwlTailMesh == null) return;
            hw.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (hw.NDrawn == 0) return;
            for (int k = 0; k < hw.NDrawn; k++) { hwlBM[k] = ArmPose(hw.BodyAt[k]); hwlHM[k] = ArmPose(hw.HeadAt[k]); hwlJM[k] = ArmPose(hw.JawAt[k]); hwlTM[k] = YxzPose(hw.TailAt[k]); }
            Draws.Instanced(hwlMesh, 0, mat, hwlBM, hw.NDrawn, null, ShadowCastingMode.Off, true);
            Draws.Instanced(hwlHeadMesh, 0, mat, hwlHM, hw.NDrawn, null, ShadowCastingMode.Off, true);
            Draws.Instanced(hwlJawMesh, 0, mat, hwlJM, hw.NDrawn, null, ShadowCastingMode.Off, true);
            Draws.Instanced(hwlTailMesh, 0, mat, hwlTM, hw.NDrawn, null, ShadowCastingMode.Off, true);
        }

        // updateBto406's drawing (z mirrored): the mother and calf while up, nose up then down, and the puffs of spray. No shadows cast,
        // as in the prototype
        void DolphinBreath()
        {
            var bt = View.RiverDolphins;
            if (bt == null || btoMesh == null || btoPuffMesh == null) return;
            bt.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            for (int k = 0; k < bt.NBody; k++) btoBM[k] = ArmPose(bt.BodyAt[k]);
            if (bt.NBody > 0) Draws.Instanced(btoMesh, 0, mat, btoBM, bt.NBody, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < bt.NPuff; k++) btoPM[k] = ArmPose(bt.PuffAt[k]);
            if (bt.NPuff > 0) Draws.Instanced(btoPuffMesh, 0, btoPuffMat != null ? btoPuffMat : mat, btoPM, bt.NPuff, null, ShadowCastingMode.Off, false);
        }

        // updateSlv407's drawing (z mirrored): the body (turned, pitched onto the trunk, swaying), the head turned toward the view
        // and its branch. No shadows cast, as in the prototype
        void SlothClimb()
        {
            var sl = View.Sloth;
            if (sl == null || slvMesh == null || slvHeadMesh == null || slvBranchMesh == null) return;
            sl.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!sl.Shown) return;
            Draws.One(slvMesh, YxzPose(sl.BodyAt), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            Draws.One(slvHeadMesh, ArmPose(sl.HeadAt), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            Draws.One(slvBranchMesh, ArmPose(sl.BranchAt), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // updateSyc408's drawing (z mirrored): the three mounds, the owls' bodies bowing and heads turning, the wings flapping on a hop.
        // No shadows cast, as in the prototype
        void OwlBurrows()
        {
            var sy = View.BurrowingOwls;
            if (sy == null || sycMoundMesh == null || sycMesh == null || sycHeadMesh == null || sycWingMesh == null) return;
            sy.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (sy.NMound == 0) return;
            for (int k = 0; k < sy.NMound; k++) sycMM[k] = ArmPose(sy.MoundAt[k]);
            Draws.Instanced(sycMoundMesh, 0, mat, sycMM, sy.NMound, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < sy.NBody; k++) { sycBM[k] = ArmPose(sy.BodyAt[k]); sycHM[k] = ArmPose(sy.HeadAt[k]); }
            if (sy.NBody > 0) { Draws.Instanced(sycMesh, 0, mat, sycBM, sy.NBody, null, ShadowCastingMode.Off, true); Draws.Instanced(sycHeadMesh, 0, mat, sycHM, sy.NBody, null, ShadowCastingMode.Off, true); }
            for (int k = 0; k < sy.NWing; k++) sycWM[k] = YxzPose(sy.WingAt[k]);
            if (sy.NWing > 0) Draws.Instanced(sycWingMesh, 0, mat, sycWM, sy.NWing, null, ShadowCastingMode.Off, true);
        }

        // updateHpy409's drawing (z mirrored): the nest, the chick with its head and begging wings, and the parent with its head and
        // wings while it is about. No shadows cast, as in the prototype
        void HarpyNest()
        {
            var hp = View.Harpy;
            if (hp == null || hpyNestMesh == null || hpyMesh == null || hpyHeadMesh == null || hpyWingMesh == null || hpyChickMesh == null || hpyChickHeadMesh == null || hpyChickWingMesh == null) return;
            hp.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!hp.NestShown) return;
            Draws.One(hpyNestMesh, ArmPose(hp.NestAt), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            Draws.One(hpyChickMesh, ArmPose(hp.ChickAt), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            Draws.One(hpyChickHeadMesh, ArmPose(hp.ChickHeadAt), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < hp.NChickWing; k++) hpyCWM[k] = YxzPose(hp.ChickWingAt[k]);
            if (hp.NChickWing > 0) Draws.Instanced(hpyChickWingMesh, 0, mat, hpyCWM, hp.NChickWing, null, ShadowCastingMode.Off, true);
            if (!hp.Shown) return;
            Draws.One(hpyMesh, ArmPose(hp.BodyAt), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            Draws.One(hpyHeadMesh, ArmPose(hp.HeadAt), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < hp.NWing; k++) hpyWM[k] = YxzPose(hp.WingAt[k]);
            if (hp.NWing > 0) Draws.Instanced(hpyWingMesh, 0, mat, hpyWM, hp.NWing, null, ShadowCastingMode.Off, true);
        }

        // updateVlk412's drawing: the puffs a little flat, each in its grey (linear, SmoothTint), and at dusk the orange glow in the
        // crater (see-through, its opacity from the hill). No shadows cast, as in the prototype
        // step U831: the soft smoke, the lava and the lace of the surf stand for models of the page, and the notebook and the finger look for those
        static bool Asked => Draws.Watching || Draws.Touch != null;
        static Matrix4x4 Spot(double[] o) => Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.identity, new Vector3((float)o[3], (float)o[4], (float)o[5]));
        SmokeView smokeView; bool Fluffy { get { if (smokeView == null) smokeView = View.GetComponent<SmokeView>(); return smokeView != null && smokeView.Softens; } }   // step U723: smoke and steam are soft
        void HillSmoke()
        {
            var vl = View.SmokingHill;
            if (vl == null || vlkPuffMesh == null || vlkGlowMesh == null || mzvMat == null) return;
            vl.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (Fluffy) for (int k = 0; k < vl.NPuff; k++) { var o = vl.At[k]; var c = vl.Col[k]; smokeView.Soft(o[0], o[1], o[2], vl.Whole[k], vl.Part[k], new Color((float)c[0], (float)c[1], (float)c[2]), .85f * (float)vl.K, k); if (Asked) vlkM[k] = Spot(o); if (k == vl.NPuff - 1) Draws.Seen(vlkPuffMesh, vlkM, vl.NPuff); }   // step U723
            else if (vl.NPuff > 0)
            {
                for (int k = 0; k < vl.NPuff; k++)
                {
                    var o = vl.At[k]; var c = vl.Col[k];
                    vlkM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.identity, new Vector3((float)o[3], (float)o[4], (float)o[5]));
                    vlkC[k] = new Vector4((float)c[0], (float)c[1], (float)c[2], 1);
                }
                vlkProps.Clear(); vlkProps.SetVectorArray(ColorId, vlkC);
                Draws.Instanced(vlkPuffMesh, 0, mzvMat, vlkM, vl.NPuff, vlkProps, ShadowCastingMode.Off, false);
            }
            if (vl.GlowShown && vlkGlowMat != null && vl.Lake != null) { if (Asked) Draws.Seen(vlkGlowMesh, new[] { Spot(vl.GlowAt) }, 1); }      // step U972: VolcanoView draws a lake of lava there
            else if (vl.GlowShown && vlkGlowMat != null)
            {
                var g = vl.GlowAt; var gc = Lin(SmokingHill.GLOW);
                vlkGProps.Clear(); vlkGProps.SetVector(ColorId, new Vector4(gc.r, gc.g, gc.b, (float)vl.GlowA));
                Draws.One(vlkGlowMesh, Matrix4x4.TRS(LandView.ToWorld(g[0], g[1], g[2]), Quaternion.identity, new Vector3((float)g[3], (float)g[4], (float)g[5])), vlkGlowMat, 0, null, 0, vlkGProps, ShadowCastingMode.Off, false);
            }
        }

        // updateKrl413's drawing (z mirrored): the corals of each kind and the fish, each in its colour (SmoothTint). No shadows cast,
        // as in the prototype
        readonly Matrix4x4[] reefM = new Matrix4x4[Reefbeds.MOST];
        void ReefFish()
        {
            var kr = View.CoralReef;
            if (kr == null || krlMeshes[0] == null || krlMeshes[1] == null || krlMeshes[2] == null || krlFishMesh == null || mzvMat == null) return;
            kr.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (kr.CoralsShown && kr.Beds)      // step U1105: the heads of the reef
                for (int kd = 0; kd < Reefbeds.KINDS; kd++)
                {
                    int n = 0; if (!Found(Reefbeds.Name(kd), out var head)) continue;
                    foreach (var h in kr.Heads) if (h.Kind == kd) reefM[n++] = Matrix4x4.TRS(LandView.ToWorld(h.X + TerraMath.Wdx(h.X, h.Z), h.Y, h.Z + TerraMath.Wdz(h.X, h.Z)), Quaternion.FromToRotation(Vector3.up, new Vector3((float)h.Nx, 1, -(float)h.Nz)) * Quaternion.AngleAxis(-(float)h.Turn * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)h.Size);
                    if (n > 0) Draws.Instanced(head, 0, mat, reefM, n, null, ShadowCastingMode.Off, true);
                }
            if (kr.CoralsShown)
                for (int kd = 0; kd < 3; kd++)
                {
                    int n = kr.NCoral[kd]; if (n == 0) continue;
                    for (int k = 0; k < n; k++) { krlM[k] = ArmPose(kr.CoralAt[kd][k]); var c = Lin(kr.CoralCol[kd][k]); krlC[k] = new Vector4(c.r, c.g, c.b, 1); }
                    krlProps.Clear(); krlProps.SetVectorArray(ColorId, krlC);
                    Draws.Instanced(krlMeshes[kd], 0, mzvMat, krlM, n, krlProps, ShadowCastingMode.Off, true);
                }
            if (kr.NFish == 0) return;
            for (int k = 0; k < kr.NFish; k++) { krlFM[k] = ArmPose(kr.FishAt[k]); var c = Lin(kr.FishCol[k]); krlFC[k] = new Vector4(c.r, c.g, c.b, 1); }
            krlFProps.Clear(); krlFProps.SetVectorArray(ColorId, krlFC);
            Draws.Instanced(krlFishMesh, 0, mzvMat, krlFM, kr.NFish, krlFProps, ShadowCastingMode.Off, true);
        }

        // step U1102: the water in the bowl of the warm spring (Core/Hotspring, Shaders/Spring); it trembles more while the spring gurgles
        Mesh springWater; Material springMat; float springBoil; static readonly string[] DOMES = { "_Dome0", "_Dome1", "_Dome2", "_Dome3", "_Dome4", "_Dome5", "_Dome6" };
        void Springs(WarmSpring tk, in Matrix4x4 at)
        {
            if (springWater == null)
            {
                var shader = Shader.Find("TerraMir/Spring"); if (shader == null) return; springMat = new Material(shader) { renderQueue = 3001 }; var (pos, uv, tri) = Herds.Springwater(); var p = new Vector3[pos.Length / 3]; var q = new Vector2[p.Length]; var up = new Vector3[p.Length];
                for (int k = 0; k < p.Length; k++) { p[k] = new Vector3(pos[k * 3], pos[k * 3 + 1], -pos[k * 3 + 2]); q[k] = new Vector2(uv[k * 2], -uv[k * 2 + 1]); up[k] = Vector3.up; } System.Array.Reverse(tri); springWater = new Mesh { name = "Warm spring", vertices = p, normals = up, uv = q, triangles = tri }; springWater.RecalculateBounds();
            }
            springBoil = Mathf.MoveTowards(springBoil, tk.Gurgle > 0 ? 1 : 0, Time.deltaTime * 1.2f); springMat.SetFloat("_Flow", Mathf.Repeat(Time.time, 400)); springMat.SetFloat("_Boil", springBoil); 
            double co = System.Math.Cos(tk.PoolAt[3]), si = System.Math.Sin(tk.PoolAt[3]); for (int k = 0; k < DOMES.Length; k++) { if (k >= tk.NBubble) { springMat.SetVector(DOMES[k], new Vector4(9, 9, 0, 0)); continue; } var o = tk.BubbleAt[k]; double x = o[0] - tk.PoolAt[0], z = o[2] - tk.PoolAt[2]; Herds.Springspot(x * co - z * si, x * si + z * co, out double u, out double v); springMat.SetVector(DOMES[k], new Vector4((float)u, -(float)v, (float)(o[3] * .042 / Herds.SPRINGWIDE), 0)); }
            Draws.One(springWater, at, springMat, 0, null, 0, null, ShadowCastingMode.Off, false);
        }

        // updateTkl414's drawing (z mirrored: turned about y the other way): the pool (matFlat, its own colours), the steam's puffs
        // and the bubbles on the water. No shadows cast, as in the prototype
        void SpringSteam()
        {
            var tk = View.WarmSpring;
            if (tk == null || tklPoolMesh == null || tklSteamMesh == null || tklBubbleMesh == null) return;
            tk.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (tk.PoolShown)
            {
                var o = tk.PoolAt;
                var at = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one); Draws.One(tklPoolMesh, at, mat, 0, null, 0, null, View.Land.ArtRevision >= 455 ? ShadowCastingMode.On : ShadowCastingMode.Off, true);
                if (View.Land.ArtRevision >= 455) Springs(tk, at);
            }
            if (Fluffy) for (int k = 0; k < tk.NPuff; k++) { var o = tk.PuffAt[k]; smokeView.Soft(o[0], o[1], o[2], tk.Whole[k], tk.Part[k], Color.white, .5f * (float)tk.K, k + 5); if (Asked) tklSM[k] = Spot(o); if (k == tk.NPuff - 1) Draws.Seen(tklSteamMesh, tklSM, tk.NPuff); }
            else if (tk.NPuff > 0)
            {
                for (int k = 0; k < tk.NPuff; k++) { var o = tk.PuffAt[k]; tklSM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.identity, new Vector3((float)o[3], (float)o[4], (float)o[5])); }
                Draws.Instanced(tklSteamMesh, 0, tklSteamMat != null ? tklSteamMat : mat, tklSM, tk.NPuff, null, ShadowCastingMode.Off, false);
            }
            if (tk.NBubble > 0 && springWater == null)      // step U1102: the water of the spring has its own (Springs)
            {
                for (int k = 0; k < tk.NBubble; k++) { var o = tk.BubbleAt[k]; tklBM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.identity, new Vector3((float)o[3], (float)o[4], (float)o[5])); }
                Draws.Instanced(tklBubbleMesh, 0, tklBubbleMat != null ? tklBubbleMat : mat, tklBM, tk.NBubble, null, ShadowCastingMode.Off, false);
            }
        }

        // updateOts415's drawing (z mirrored: turned about y and x the other way, about z as it is): the shells in their colours
        // (SmoothTint), the crabs' bodies and the bare tail of one crawling between shells. No shadows cast, as in the prototype
        void CrabShells()
        {
            var ot = View.HermitCrabs;
            if (ot == null || otsShellMesh == null || otsBodyMesh == null || otsTailMesh == null || mzvMat == null) return;
            ot.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (ot.NShell > 0)
            {
                for (int k = 0; k < ot.NShell; k++) { otsSM[k] = YxzPose(ot.ShellAt[k]); var c = Lin(ot.ShellCol[k]); otsC[k] = new Vector4(c.r, c.g, c.b, 1); }
                otsProps.Clear(); otsProps.SetVectorArray(ColorId, otsC);
                Draws.Instanced(otsShellMesh, 0, mzvMat, otsSM, ot.NShell, otsProps, ShadowCastingMode.Off, true);
            }
            for (int k = 0; k < ot.NBody; k++) otsBM[k] = ArmPose(ot.BodyAt[k]);
            if (ot.NBody > 0) Draws.Instanced(otsBodyMesh, 0, mat, otsBM, ot.NBody, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < ot.NTail; k++) otsTM[k] = ArmPose(ot.TailAt[k]);
            if (ot.NTail > 0) Draws.Instanced(otsTailMesh, 0, mat, otsTM, ot.NTail, null, ShadowCastingMode.Off, true);
        }

        // updateLvr416's drawing (z mirrored: turned about y and x the other way): the dark crust ribbons (SmoothTint), the glowing
        // core over them, each stretch in its colour at the glow's opacity (Halo: both faces and no fog, unlike the prototype's
        // MeshBasicMaterial), and the sparks. No shadows cast, as in the prototype
        void LavaFlow()
        {
            var lv = View.FieryBrook;
            if (lv == null || lvrCrustMesh == null || lvrGlowMesh == null || lvrSparkMesh == null || mzvMat == null) return;
            lv.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!lv.Visible || lv.NSeg == 0) return;
            var cc = Lin(FieryBrook.CRUST); float ga = (float)lv.GlowA;
            for (int k = 0; k < lv.NSeg; k++)
            {
                lvrCM[k] = SegPose(lv.CrustAt[k]); if (lavaMat != null) continue; lvrCC[k] = new Vector4(cc.r, cc.g, cc.b, 1);
                lvrGM[k] = SegPose(lv.GlowAt[k]); var g = lv.GlowCol[k]; lvrGC[k] = new Vector4((float)g[0], (float)g[1], (float)g[2], ga);
            }
            if (lavaMat != null)   // step U752: one tongue of lava (Core/LavaBed, Shaders/Lava)
            {
                int key = lv.Paths * 1000 + (View.WarmSpring != null ? View.WarmSpring.Sites : 0); if (lavaPath != key) { lavaPath = key; LavaTongue(lv); }
                lavaMat.SetFloat("_Flow", (float)lv.Tt); lavaMat.SetFloat("_Glow", (float)(lv.Front ? .32 * lv.K + .72 * lv.GlowA : lv.GlowA)); lavaMat.SetFloat("_Dusk", (float)EveningView.Eve); lavaMat.SetFloat("_Whole", (float)lv.K);
                Draws.One(lavaMesh, Matrix4x4.identity, lavaMat, 0, null, 0, null, ShadowCastingMode.Off, false); Draws.Seen(lvrGlowMesh, lvrCM, lv.NSeg);
            }
            else
            {
                lvrCProps.Clear(); lvrCProps.SetVectorArray(ColorId, lvrCC);
                Draws.Instanced(lvrCrustMesh, 0, mzvMat, lvrCM, lv.NSeg, lvrCProps, ShadowCastingMode.Off, true);
            }
            if (lvrGlowMat != null && lavaMat == null)
            {
                lvrGProps.Clear(); lvrGProps.SetVectorArray(ColorId, lvrGC);
                Draws.Instanced(lvrGlowMesh, 0, lvrGlowMat, lvrGM, lv.NSeg, lvrGProps, ShadowCastingMode.Off, false);
            }
            for (int k = 0; k < lv.NSpark; k++) { var o = lv.SparkAt[k]; lvrSM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.identity, new Vector3((float)o[3], (float)o[4], (float)o[5])); }
            if (lv.NSpark > 0) Draws.Instanced(lvrSparkMesh, 0, lvrSparkMat != null ? lvrSparkMat : mat, lvrSM, lv.NSpark, null, ShadowCastingMode.Off, false);
        }

        Mesh lavaMesh; Material lavaMat; int lavaPath = -1;   // step U752
        void LavaTongue(FieryBrook lv)
        {
            var pos = new List<double>(); var uv = new List<double>(); var tri = new List<int>(); var way = lv.Pts; double[] pool = View.WarmSpring?.C; int end = pool == null ? -1 : way.FindIndex(q => (q[0] - pool[0]) * (q[0] - pool[0]) + (q[1] - pool[1]) * (q[1] - pool[1]) < .42);   // it stops at the stones of the warm spring
            LavaBed.Make(end < 4 ? way : way.GetRange(0, end), View.Land.SampleY, pos, uv, tri, lv.Front ? FieryBrook.BROAD : 1); int n = pos.Count / 3; var v = new Vector3[n]; var t = new Vector2[n];
            for (int k = 0; k < n; k++) { v[k] = LandView.ToWorld(pos[k * 3], pos[k * 3 + 1], pos[k * 3 + 2]); t[k] = new Vector2((float)uv[k * 2], (float)uv[k * 2 + 1]); }
            for (int k = 0; k + 2 < tri.Count; k += 3) (tri[k + 1], tri[k + 2]) = (tri[k + 2], tri[k + 1]);   // the space is mirrored
            if (lavaMesh == null) { lavaMesh = new Mesh { name = "lava" }; lavaMesh.MarkDynamic(); } lavaMesh.Clear(); lavaMesh.vertices = v; lavaMesh.uv = t; lavaMesh.triangles = tri.ToArray(); lavaMesh.RecalculateNormals(); lavaMesh.RecalculateBounds();
        }

        // [x, y, z, turn about y, then about x, width, height, length] (YXZ), z mirrored: turned about y and x the other way
        static Matrix4x4 SegPose(double[] o) => Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up)
            * Quaternion.AngleAxis(-(float)o[4] * Mathf.Rad2Deg, Vector3.right), new Vector3((float)o[5], (float)o[6], (float)o[7]));

        // updateChm417's drawing (z mirrored: turned about y and x the other way): the branch, the body in its colour (SmoothTint),
        // the eyes, the pupils, the fly and the tongue (turned from straight up to the fly). No shadows cast, as in the prototype
        void ChameleonHunt()
        {
            var ch = View.Chameleon;
            if (ch == null || chmBranchMesh == null || chmBodyMesh == null || chmEyeMesh == null || chmPupilMesh == null || chmFlyMesh == null || chmTongueMesh == null || mzvMat == null) return;
            ch.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!ch.Shown) return;
            Draws.One(chmBranchMesh, ArmPose(ch.BranchAt), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            var bc = ch.BodyCol; chmProps.Clear(); chmProps.SetVector(ColorId, new Vector4((float)bc[0], (float)bc[1], (float)bc[2], 1));
            Draws.One(chmBodyMesh, ArmPose(ch.BodyAt), mzvMat, 0, null, 0, chmProps, ShadowCastingMode.Off, true);
            for (int e = 0; e < 2; e++)
            {
                var o = ch.EyeAt[e]; Draws.One(chmEyeMesh, Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.identity, Vector3.one * (float)o[3]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                var u = ch.PupilAt[e]; Draws.One(chmPupilMesh, Matrix4x4.TRS(LandView.ToWorld(u[0], u[1], u[2]), Quaternion.identity, Vector3.one * (float)u[3]), chmPupilMat != null ? chmPupilMat : mat, 0, null, 0, null, ShadowCastingMode.Off, false);
            }
            if (ch.FlyShown) Draws.One(chmFlyMesh, SegPose(ch.FlyAt), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (ch.TongueShown)
            {
                var g = ch.TongueAt;
                Draws.One(chmTongueMesh, Matrix4x4.TRS(LandView.ToWorld(g[0], g[1], g[2]), Quaternion.FromToRotation(Vector3.up, new Vector3((float)g[3], (float)g[4], -(float)g[5])),
                    new Vector3((float)g[6], (float)g[7], (float)g[8])), chmTongueMat != null ? chmTongueMat : mat, 0, null, 0, null, ShadowCastingMode.Off, false);
            }
        }

        // updateAkl418's drawing (z mirrored: turned about y the other way): the shark's body, its swaying tail and, while the fin
        // is out, its wake on the water. No shadows cast, as in the prototype
        void SharkCruise()
        {
            var ak = View.ReefShark;
            if (ak == null || aklBodyMesh == null || aklTailMesh == null || aklWakeMesh == null) return;
            ak.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!ak.Shown) return;
            Draws.One(aklBodyMesh, ArmPose(ak.BodyAt), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            Draws.One(aklTailMesh, ArmPose(ak.TailAt), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (ak.WakeShown) Draws.One(aklWakeMesh, SegPose(ak.WakeAt), aklWakeMat != null ? aklWakeMat : mat, 0, null, 0, null, ShadowCastingMode.Off, false);
        }

        // updateVlm419's drawing (z mirrored): each stroke a thin box turned from straight up along it, and the flash ball at the
        // bolt's start. The flash's shader draws both faces with no depth test, so each face takes 1 - sqrt(1 - opacity) to make the
        // prototype's one face of that opacity. No shadows cast, as in the prototype
        void SmokeLightning()
        {
            var hl = View.HillLightning;
            if (hl == null || vlmSegMesh == null || vlmFlashMesh == null) return;
            hl.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            for (int k = 0; k < hl.NSeg; k++)
            {
                var g = hl.SegAt[k];
                vlmM[k] = Matrix4x4.TRS(LandView.ToWorld(g[0], g[1], g[2]), Quaternion.FromToRotation(Vector3.up, new Vector3((float)g[3], (float)g[4], -(float)g[5])), new Vector3((float)g[6], (float)g[7], (float)g[8]));
            }
            if (hl.NSeg > 0) Draws.Instanced(vlmSegMesh, 0, vlmSegMat != null ? vlmSegMat : mat, vlmM, hl.NSeg, null, ShadowCastingMode.Off, false);
            if (hl.FlashShown && View.Land.ArtRevision >= 455) { flash972 ??= new ResidentScene.Light { Colour = HillLightning.FLASH }; var o = hl.FlashAt; flash972.X = o[0]; flash972.Y = o[1]; flash972.Z = o[2]; flash972.Size = 14 * o[3]; flash972.Alpha = 1.5 * hl.FlashA; SceneLight(flash972); }      // step U972: a soft light in the smoke in place of a lilac ball
            else if (hl.FlashShown && vlmFlashMat != null)
            {
                var f = hl.FlashAt; var fc = Lin(HillLightning.FLASH); float a = 1 - Mathf.Sqrt(1 - Mathf.Clamp01((float)hl.FlashA));
                vlmProps.Clear(); vlmProps.SetVector(ColorId, new Vector4(fc.r, fc.g, fc.b, a));
                Draws.One(vlmFlashMesh, Matrix4x4.TRS(LandView.ToWorld(f[0], f[1], f[2]), Quaternion.identity, Vector3.one * (float)f[3]), vlmFlashMat, 0, null, 0, vlmProps, ShadowCastingMode.Off, false);
            }
        }

        // updateGlm420's drawing (z mirrored: tilted about x the other way, about z as it is): each mushroom's stem and cap, at dusk
        // its glowing shell in mint at the shells' opacity; the mint glows on the ground at theirs; the spores. No shadows cast, as in
        // the prototype
        void MushroomGlow()
        {
            var gm = View.GlowMushrooms;
            if (gm == null || glmStemMesh == null || glmCapMesh == null || glmGlowMesh == null || glmRingMesh == null || glmSporeMesh == null) return;
            gm.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            int n = gm.NMush;
            if (n == 0) return;
            for (int k = 0; k < n; k++) glmM[k] = BuildingView.Soft ? YxzPose(gm.MushAt[k]) * Matrix4x4.Rotate(Quaternion.AngleAxis(k * 137, Vector3.up)) : YxzPose(gm.MushAt[k]);
            Draws.Instanced(glmStemMesh, 0, mat, glmM, n, null, ShadowCastingMode.Off, true);
            Draws.Instanced(glmCapMesh, 0, mat, glmM, n, null, ShadowCastingMode.Off, true);
            var lc = Lin(GlowMushrooms.GLOW);
            if (gm.GlowShown && glmGlowMat != null)
            {
                glmGlowMat.SetVector(ColorId, new Vector4(lc.r, lc.g, lc.b, (float)gm.GlowA));
                Draws.Instanced(glmGlowMesh, 0, glmGlowMat, glmM, n, null, ShadowCastingMode.Off, false);
            }
            if (gm.RingShown && gm.NRing > 0 && glmRingMat != null)
            {
                for (int k = 0; k < gm.NRing; k++) { var o = gm.RingAt[k]; glmRM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.identity, Vector3.one * (float)o[3]); }
                glmRingMat.SetVector(ColorId, new Vector4(lc.r, lc.g, lc.b, (float)gm.RingA));
                Draws.Instanced(glmRingMesh, 0, glmRingMat, glmRM, gm.NRing, null, ShadowCastingMode.Off, false);
            }
            if (gm.NSpore > 0)
            {
                for (int k = 0; k < gm.NSpore; k++) { var o = gm.SporeAt[k]; glmDM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.identity, Vector3.one * (float)o[3]); }
                Draws.Instanced(glmSporeMesh, 0, glmSporeMat != null ? glmSporeMat : mat, glmDM, gm.NSpore, null, ShadowCastingMode.Off, false);
            }
        }

        // updateFgu421's drawing (z mirrored: turned about y the other way): the pufferfish's body, swollen while it puffs, and its
        // spikes while they are out. No shadows cast, as in the prototype
        void PufferSwim()
        {
            var pf = View.Pufferfish;
            if (pf == null || fguBodyMesh == null || fguSpikesMesh == null) return;
            pf.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!pf.Shown) return;
            Draws.One(fguBodyMesh, SegPose(pf.BodyAt), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (pf.SpikesShown) Draws.One(fguSpikesMesh, SegPose(pf.SpikesAt), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // updateBgm422's drawing (z mirrored: turned about y the other way, the head's hinge about z as it is): the hippo's body, its
        // upper head tipped up and its jaw dropped about the hinge at the back of the head, and the drops and bubbles. No shadows
        // cast, as in the prototype
        void HippoWallow()
        {
            var bg = View.Hippo;
            if (bg == null || bgmBodyMesh == null || bgmHeadMesh == null || bgmJawMesh == null || bgmDropMesh == null) return;
            bg.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!bg.Shown) return;
            var body = ArmPose(bg.BodyAt); var hinge = new Vector3(.24f, .02f, 0);
            Draws.One(bgmBodyMesh, body, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            Draws.One(bgmHeadMesh, body * Matrix4x4.TRS(hinge, Quaternion.AngleAxis((float)bg.A * Mathf.Rad2Deg, Vector3.forward), Vector3.one), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            Draws.One(bgmJawMesh, body * Matrix4x4.TRS(hinge, Quaternion.AngleAxis(-(float)bg.B * Mathf.Rad2Deg, Vector3.forward), Vector3.one), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < bg.NDrop; k++) { var o = bg.DropAt[k]; bgmDM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.identity, Vector3.one * (float)o[3]); }
            if (bg.NDrop > 0) Draws.Instanced(bgmDropMesh, 0, bgmDropMat != null ? bgmDropMat : mat, bgmDM, bg.NDrop, null, ShadowCastingMode.Off, false);
        }

        // updateMrn423's drawing (z mirrored: turned about y the other way, the head's tilt and the jaw's hinge about z as they are):
        // the rock with its hole, the neck balls each in its olive (SmoothTint), the head and the jaw dropped about the hinge at the
        // back of the head. No shadows cast, as in the prototype
        void MorayPeek()
        {
            var mr = View.MorayEel;
            if (mr == null || mrnRockMesh == null || mrnNeckMesh == null || mrnHeadMesh == null || mrnJawMesh == null || mzvMat == null) return;
            mr.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!mr.Shown) return;
            Draws.One(mrnRockMesh, ArmPose(mr.RockAt), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (mr.NSeg > 0)
            {
                for (int k = 0; k < mr.NSeg; k++) { mrnNM[k] = SegPose(mr.NeckAt[k]); var c = Lin(MorayEel.COL[k]); mrnNC[k] = new Vector4(c.r, c.g, c.b, 1); }
                mrnProps.Clear(); mrnProps.SetVectorArray(ColorId, mrnNC);
                Draws.Instanced(mrnNeckMesh, 0, mzvMat, mrnNM, mr.NSeg, mrnProps, ShadowCastingMode.Off, true);
            }
            if (mr.HeadShown)
            {
                var head = YxzPose(mr.HeadAt);
                Draws.One(mrnHeadMesh, head, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                Draws.One(mrnJawMesh, head * Matrix4x4.Rotate(Quaternion.AngleAxis(-(float)mr.B * Mathf.Rad2Deg, Vector3.forward)), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
        }

        // updateEle424's drawing (z mirrored: turned about y the other way, the tilt about z as it is, the parts' places on the body
        // mirrored, the ears turned about y the other way, the legs' swing and the trunk balls' turns about z as they are): the cow
        // and the calf, their ears flapping, legs swinging and trunks' seven balls, the cow's tusks, and the drops. No shadows cast,
        // as in the prototype
        void ElephantBath()
        {
            var el = View.Elephants;
            if (el == null || eleBodyMesh == null || eleEarMesh == null || eleLegMesh == null || eleTrunkMesh == null || eleTuskMesh == null || eleDropMesh == null) return;
            el.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!el.Shown || Gone(el, el.M.X, el.M.Z) || Gone(el, el.C.X, el.C.Z)) return;
            for (int a = 0; a < 2; a++)
            {
                var body = YxzPose(el.BodyAt[a]);
                Draws.One(eleBodyMesh, body, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                if (a == 0) Draws.One(eleTuskMesh, body, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                for (int sd = 1; sd >= -1; sd -= 2)
                    Draws.One(eleEarMesh, body * Matrix4x4.TRS(new Vector3(.24f, .43f, -.12f * sd), Quaternion.AngleAxis(-sd * (.25f + (float)el.EarFl[a]) * Mathf.Rad2Deg, Vector3.up), Vector3.one), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                for (int q = 0; q < 4; q++)
                {
                    var L = Elephants.LEGS[q];
                    Draws.One(eleLegMesh, body * Matrix4x4.TRS(new Vector3((float)L[0], .24f, -(float)L[1]), Quaternion.AngleAxis((float)(L[2] * el.LegSw[a]) * Mathf.Rad2Deg, Vector3.forward), Vector3.one), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                }
                for (int i = 0; i < 7; i++)
                {
                    var o = el.TrunkAt[a * 7 + i];
                    eleKM[a * 7 + i] = body * Matrix4x4.TRS(new Vector3((float)o[0], (float)o[1], 0), Quaternion.AngleAxis((float)o[2] * Mathf.Rad2Deg, Vector3.forward), new Vector3((float)o[3], (float)o[4], (float)o[4]));
                }
            }
            Draws.Instanced(eleTrunkMesh, 0, mat, eleKM, 14, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < el.NDrop; k++) { var o = el.DropAt[k]; eleDM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.identity, Vector3.one * (float)o[3]); }
            if (el.NDrop > 0) Draws.Instanced(eleDropMesh, 0, mat, eleDM, el.NDrop, null, ShadowCastingMode.Off, false);
        }

        // updateZbr425's drawing (z mirrored: turned about y and the roll and tail's swish about x the other way, the head's turn, the
        // tail's tilt and the legs' swing about z as they are, the parts' places on the body mirrored): each zebra's body (rolled
        // about its back while it rolls in the dust), head and neck, tail and four legs, and the dust puffs. No shadows cast, as in
        // the prototype
        void ZebraHerd()
        {
            var zb = View.Zebras;
            if (zb == null || zbrBodyMesh == null || zbrHeadMesh == null || zbrLegMesh == null || zbrTailMesh == null || zbrDustMesh == null) return;
            zb.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!zb.Shown || zb.NShown == 0) return; if (View.Land.Alone != null) for (int n = 0; n < zb.NShown; n++) if (Gone(zb, zb.ZebraAt[n][0], zb.ZebraAt[n][2])) return;
            for (int n = 0; n < zb.NShown; n++)
            {
                var o = zb.ZebraAt[n];
                var w = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)o[4]);
                if (o[6] > 0 || o[5] > 0)
                    w = w * Matrix4x4.Translate(new Vector3(0, .33f - (float)o[5], 0)) * Matrix4x4.Rotate(Quaternion.AngleAxis(-(float)o[6] * Mathf.Rad2Deg, Vector3.right)) * Matrix4x4.Translate(new Vector3(0, -.33f, 0));
                zbrBM[n] = w;
                zbrHM[n] = w * Matrix4x4.TRS(new Vector3(.15f, .33f, 0), Quaternion.AngleAxis((float)o[7] * Mathf.Rad2Deg, Vector3.forward), Vector3.one);
                zbrTM[n] = w * Matrix4x4.TRS(new Vector3(-.19f, .36f, 0), Quaternion.AngleAxis(-(float)zb.TailA[n] * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis(-.35f * Mathf.Rad2Deg, Vector3.forward), Vector3.one);
                for (int q = 0; q < 4; q++)
                {
                    var L = Zebras.LEGS[q];
                    zbrLM[n * 4 + q] = w * Matrix4x4.TRS(new Vector3((float)L[0], .25f, -(float)L[1]), Quaternion.AngleAxis((float)(L[2] * zb.LegSw[n]) * Mathf.Rad2Deg, Vector3.forward), Vector3.one);
                }
            }
            Draws.Instanced(zbrBodyMesh, 0, mat, zbrBM, zb.NShown, null, ShadowCastingMode.Off, true);
            Draws.Instanced(zbrHeadMesh, 0, mat, zbrHM, zb.NShown, null, ShadowCastingMode.Off, true);
            Draws.Instanced(zbrTailMesh, 0, mat, zbrTM, zb.NShown, null, ShadowCastingMode.Off, true);
            Draws.Instanced(zbrLegMesh, 0, mat, zbrLM, zb.NShown * 4, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < zb.NDust; k++) { var d = zb.DustAt[k]; float sc = (float)d[3]; zbrDM[k] = Matrix4x4.TRS(LandView.ToWorld(d[0], d[1], d[2]), Quaternion.identity, new Vector3(sc, sc * .7f, sc)); }
            if (zb.NDust > 0) Draws.Instanced(zbrDustMesh, 0, mat, zbrDM, zb.NDust, null, ShadowCastingMode.Off, false);
        }

        // updateGrf426's drawing (z mirrored: turned about y the other way, the neck's lean and the legs' swing about z as they are,
        // the parts' places on the body mirrored): the giraffe and her young, each with its neck and head and four legs, and the
        // falling leaves. No shadows cast, as in the prototype
        void GiraffeBrowse()
        {
            var gf = View.Giraffes;
            if (gf == null || grfBodyMesh == null || grfNeckMesh == null || grfLegMesh == null || grfLeafMesh == null) return;
            gf.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!gf.Shown || Gone(gf, gf.BodyAt[0][0], gf.BodyAt[0][2]) || Gone(gf, gf.BodyAt[1][0], gf.BodyAt[1][2])) return;
            for (int a = 0; a < 2; a++)
            {
                var body = ArmPose(gf.BodyAt[a]);
                Draws.One(grfBodyMesh, body, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                Draws.One(grfNeckMesh, body * Matrix4x4.TRS(new Vector3(.16f, .74f, 0), Quaternion.AngleAxis((float)gf.NeckA[a] * Mathf.Rad2Deg, Vector3.forward), Vector3.one), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                for (int q = 0; q < 4; q++)
                {
                    var L = Giraffes.LEGS[q];
                    grfLM[a * 4 + q] = body * Matrix4x4.TRS(new Vector3((float)L[0], (float)L[1], -(float)L[2]), Quaternion.AngleAxis((float)(L[3] * gf.LegSw[a]) * Mathf.Rad2Deg, Vector3.forward), Vector3.one);
                }
            }
            Draws.Instanced(grfLegMesh, 0, mat, grfLM, 8, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < gf.NLeaf; k++) grfFM[k] = ArmPose(gf.LeafAt[k]);
            if (gf.NLeaf > 0) Draws.Instanced(grfLeafMesh, 0, mat, grfFM, gf.NLeaf, null, ShadowCastingMode.Off, true);
        }

        // updateAmf427's drawing (z mirrored: turned about y the other way, the tentacles' tilt and the fish's roll about z as they
        // are): the anemone's column, its 26 tentacles (each turned to its place on the ring, then tilted out and shortened as it
        // closes) and the two clownfish. No shadows cast, as in the prototype
        void ClownfishHome()
        {
            var cf = View.ClownFish;
            if (cf == null || amfColumnMesh == null || amfTentacleMesh == null || amfFishMesh == null) return;
            cf.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!cf.Shown) return;
            var b = cf.BodyAt;
            Draws.One(amfColumnMesh, Matrix4x4.TRS(LandView.ToWorld(b[0], b[1], b[2]), Quaternion.identity, Vector3.one * (float)b[3]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < ClownFish.NT; k++)
            {
                var o = cf.TentAt[k];
                amfTM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)o[4] * Mathf.Rad2Deg, Vector3.forward), new Vector3((float)o[5], (float)o[6], (float)o[5]));
            }
            Draws.Instanced(amfTentacleMesh, 0, mat, amfTM, ClownFish.NT, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < 2; k++) amfFM[k] = YxzPose(cf.FishAt[k]);
            Draws.Instanced(amfFishMesh, 0, mat, amfFM, 2, null, ShadowCastingMode.Off, true);
        }

        // updateSrk428's drawing (z mirrored: turned about y the other way, the lean about z as it is): the two burrow mounds, the
        // meerkats not sunk in their burrows, and the dirt they flick. No shadows cast, as in the prototype
        void MeerkatWatch()
        {
            var mk = View.Meerkats;
            if (mk == null || srkBodyMesh == null || srkMoundMesh == null || srkDirtMesh == null) return;
            mk.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!mk.Shown) return;
            for (int k = 0; k < 2; k++) { var o = mk.MoundAt[k]; srkMM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.identity, Vector3.one * (float)o[3]); }
            Draws.Instanced(srkMoundMesh, 0, mat, srkMM, 2, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < mk.NShown; k++) srkKM[k] = YxzPose(mk.KatAt[k]);
            if (mk.NShown > 0) Draws.Instanced(srkBodyMesh, 0, mat, srkKM, mk.NShown, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < mk.NDirt; k++) { var o = mk.DirtAt[k]; srkDM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.identity, Vector3.one * (float)o[3]); }
            if (mk.NDirt > 0) Draws.Instanced(srkDirtMesh, 0, mat, srkDM, mk.NDirt, null, ShadowCastingMode.Off, false);
        }

        // updateKrt429's drawing (z mirrored: turned about y the other way, the parts' places on it mirrored, the fin flaps turned
        // about y and x the other way): the mantle in its colour and the five stripes in theirs (SmoothTint), the fin flaps in the
        // light brown, the head with its eyes and arms, the two tentacles while it strikes, and the ink puffs. No shadows cast, as in
        // the prototype
        void CuttlefishHover()
        {
            var cf = View.Cuttlefish;
            if (cf == null || krtBodyMesh == null || krtStripeMesh == null || krtFinMesh == null || krtHeadMesh == null || krtTentacleMesh == null || krtInkMesh == null || mzvMat == null) return;
            cf.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!cf.Shown) return;
            var w = ArmPose(cf.BodyAt);
            var bc = cf.BodyCol; krtProps.Clear(); krtProps.SetVector(ColorId, new Vector4((float)bc[0], (float)bc[1], (float)bc[2], 1));
            Draws.One(krtBodyMesh, w, mzvMat, 0, null, 0, krtProps, ShadowCastingMode.Off, true);
            for (int k = 0; k < Cuttlefish.NS; k++)
            {
                var o = cf.StripeAt[k]; var c = cf.StripeCol[k];
                krtSM[k] = w * Matrix4x4.TRS(new Vector3((float)o[0], .004f, 0), Quaternion.identity, new Vector3(.022f, (float)o[1], (float)o[2]));
                krtSC[k] = new Vector4((float)c[0], (float)c[1], (float)c[2], 1);
            }
            krtSProps.Clear(); krtSProps.SetVectorArray(ColorId, krtSC);
            Draws.Instanced(krtStripeMesh, 0, mzvMat, krtSM, Cuttlefish.NS, krtSProps, ShadowCastingMode.Off, true);
            var lc = Cuttlefish.LIGHT;
            for (int k = 0; k < Cuttlefish.NF; k++)
            {
                var o = cf.FinAt[k];
                krtFM[k] = w * Matrix4x4.TRS(new Vector3((float)o[0], -.004f, -(float)o[1]), Quaternion.AngleAxis(-(float)o[2] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.right), Vector3.one);
                krtFC[k] = new Vector4((float)lc[0], (float)lc[1], (float)lc[2], 1);
            }
            krtFProps.Clear(); krtFProps.SetVectorArray(ColorId, krtFC);
            Draws.Instanced(krtFinMesh, 0, mzvMat, krtFM, Cuttlefish.NF, krtFProps, ShadowCastingMode.Off, true);
            Draws.One(krtHeadMesh, w, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (cf.TentShown)
            {
                for (int k = 0; k < 2; k++) krtTM[k] = w * Matrix4x4.TRS(new Vector3(.12f, 0, k == 1 ? -.006f : .006f), Quaternion.identity, new Vector3((float)cf.Ext, 1, 1));
                Draws.Instanced(krtTentacleMesh, 0, mat, krtTM, 2, null, ShadowCastingMode.Off, true);
            }
            for (int k = 0; k < cf.NInk; k++) { var o = cf.InkAt[k]; krtIM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.identity, Vector3.one * (float)o[3]); }
            if (cf.NInk > 0) Draws.Instanced(krtInkMesh, 0, mat, krtIM, cf.NInk, null, ShadowCastingMode.Off, true);
        }

        // updateRhn430's drawing (z mirrored: turned about y the other way, rolled about x the other way, the parts' places on it
        // mirrored, the head's and legs' turns about z as they are): the wallow, the body, head and legs in the mud tint (SmoothTint),
        // the two oxpeckers and the mud drops. No shadows cast, as in the prototype
        void RhinoWallow()
        {
            var rh = View.Rhino;
            if (rh == null || rhnBodyMesh == null || rhnHeadMesh == null || rhnLegMesh == null || rhnPoolMesh == null || rhnBirdMesh == null || rhnDropMesh == null || mzvMat == null) return;
            rh.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!rh.Shown || Gone(rh, rh.BodyAt[0], rh.BodyAt[2])) return;
            var p = rh.PoolAt;
            Draws.One(rhnPoolMesh, Matrix4x4.TRS(LandView.ToWorld(p[0], p[1], p[2]), Quaternion.identity, Vector3.one * (float)p[3]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            var w = ArmPose(rh.BodyAt);
            if (rh.Roll != 0) w = w * Matrix4x4.Translate(new Vector3(0, .22f, 0)) * Matrix4x4.Rotate(Quaternion.AngleAxis(-(float)rh.Roll * Mathf.Rad2Deg, Vector3.right)) * Matrix4x4.Translate(new Vector3(0, -.22f, 0));
            var tc = new Vector4((float)rh.Tint[0], (float)rh.Tint[1], (float)rh.Tint[2], 1);
            rhnProps.Clear(); rhnProps.SetVector(ColorId, tc);
            Draws.One(rhnBodyMesh, w, mzvMat, 0, null, 0, rhnProps, ShadowCastingMode.Off, true);
            Draws.One(rhnHeadMesh, w * Matrix4x4.TRS(new Vector3(.22f, .32f, 0), Quaternion.AngleAxis((float)rh.Hd * Mathf.Rad2Deg, Vector3.forward), Vector3.one), mzvMat, 0, null, 0, rhnProps, ShadowCastingMode.Off, true);
            for (int k = 0; k < 4; k++)
            {
                var g = Rhino.LEGS[k];
                rhnLM[k] = w * Matrix4x4.TRS(new Vector3((float)g[0], .2f, -(float)g[1]), Quaternion.AngleAxis((float)rh.LegA[k] * Mathf.Rad2Deg, Vector3.forward), Vector3.one);
                rhnLC[k] = tc;
            }
            rhnLProps.Clear(); rhnLProps.SetVectorArray(ColorId, rhnLC);
            Draws.Instanced(rhnLegMesh, 0, mzvMat, rhnLM, 4, rhnLProps, ShadowCastingMode.Off, true);
            for (int k = 0; k < 2; k++) rhnYM[k] = YxzPose(rh.BirdAt[k]);
            Draws.Instanced(rhnBirdMesh, 0, mat, rhnYM, 2, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < rh.NDrop; k++) { var o = rh.DropAt[k]; rhnDM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.identity, Vector3.one * (float)o[3]); }
            if (rh.NDrop > 0) Draws.Instanced(rhnDropMesh, 0, mat, rhnDM, rh.NDrop, null, ShadowCastingMode.Off, false);
        }

        // updateDgn431's drawing (z mirrored: turned about y and x the other way, about z as it is, the fluke's place mirrored): the
        // body pitched, the fluke beating, the seagrass blades swaying, the sand puffs (flattened) and the breath's spray. No shadows
        // cast, as in the prototype
        void DugongGraze()
        {
            var dg = View.Dugong;
            if (dg == null || dgnBodyMesh == null || dgnTailMesh == null || dgnBladeMesh == null || dgnPuffMesh == null || dgnSprayMesh == null) return;
            dg.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!dg.Shown) return;
            var w = YxzPose(dg.BodyAt);
            Draws.One(dgnBodyMesh, w, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            Draws.One(dgnTailMesh, w * Matrix4x4.TRS(new Vector3(-.22f, 0, 0), Quaternion.AngleAxis((float)dg.TailA * Mathf.Rad2Deg, Vector3.forward), Vector3.one), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < dg.NBlade; k++)
            {
                var o = dg.BladeAt[k];
                dgnGM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)o[4] * Mathf.Rad2Deg, Vector3.right)
                    * Quaternion.AngleAxis((float)o[5] * Mathf.Rad2Deg, Vector3.forward), new Vector3((float)o[6], (float)o[7], (float)o[8]));
            }
            if (dg.NBlade > 0) Draws.Instanced(dgnBladeMesh, 0, mat, dgnGM, dg.NBlade, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < dg.NPuff; k++) { var o = dg.PuffAt[k]; dgnPM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.identity, new Vector3((float)o[3], (float)o[3] * .6f, (float)o[3])); }
            if (dg.NPuff > 0) Draws.Instanced(dgnPuffMesh, 0, mat, dgnPM, dg.NPuff, null, ShadowCastingMode.Off, false);
            for (int k = 0; k < dg.NSpray; k++) { var o = dg.SprayAt[k]; dgnSM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.identity, Vector3.one * (float)o[3]); }
            if (dg.NSpray > 0) Draws.Instanced(dgnSprayMesh, 0, mat, dgnSM, dg.NSpray, null, ShadowCastingMode.Off, false);
        }

        // updateWtg432's drawing (z mirrored: turned about y the other way, the tilt about z as it is, the parts' places on the body
        // mirrored, the head's, tail's and legs' turns about z as they are): the burrow, the warthogs not deep in it with their
        // heads, tails and legs (the front legs squashed while kneeling), and the dust. No shadows cast, as in the prototype
        void WarthogRun()
        {
            var wt = View.Warthogs;
            if (wt == null || wtgBodyMesh == null || wtgHeadMesh == null || wtgLegMesh == null || wtgTailMesh == null || wtgBurrowMesh == null || wtgDustMesh == null) return;
            wt.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!wt.Shown) return;
            Draws.One(wtgBurrowMesh, ArmPose(wt.NestAt), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            int nl = 0;
            for (int k = 0; k < wt.NHog; k++)
            {
                var w = YxzPose(wt.HogAt[k]);
                wtgBM[k] = w;
                wtgHM[k] = w * Matrix4x4.TRS(new Vector3(.18f, .22f, 0), Quaternion.AngleAxis((float)wt.HeadA[k] * Mathf.Rad2Deg, Vector3.forward), Vector3.one);
                wtgTM[k] = w * Matrix4x4.TRS(new Vector3(-.19f, .25f, 0), Quaternion.AngleAxis((float)wt.TailA[k] * Mathf.Rad2Deg, Vector3.forward), Vector3.one);
                for (int l = 0; l < 4; l++)
                {
                    var g = Warthogs.LEGS[l];
                    wtgLM[nl++] = w * Matrix4x4.TRS(new Vector3((float)g[0], .16f, -(float)g[1]), Quaternion.AngleAxis((float)wt.LegA[k][l] * Mathf.Rad2Deg, Vector3.forward), new Vector3(1, g[0] > 0 ? (float)wt.LegSy[k] : 1, 1));
                }
            }
            if (wt.NHog > 0)
            {
                Draws.Instanced(wtgBodyMesh, 0, mat, wtgBM, wt.NHog, null, ShadowCastingMode.Off, true);
                Draws.Instanced(wtgHeadMesh, 0, mat, wtgHM, wt.NHog, null, ShadowCastingMode.Off, true);
                Draws.Instanced(wtgTailMesh, 0, mat, wtgTM, wt.NHog, null, ShadowCastingMode.Off, true);
                Draws.Instanced(wtgLegMesh, 0, mat, wtgLM, nl, null, ShadowCastingMode.Off, true);
            }
            for (int k = 0; k < wt.NDust; k++) { var o = wt.DustAt[k]; wtgDM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.identity, new Vector3((float)o[3], (float)o[3] * .7f, (float)o[3])); }
            if (wt.NDust > 0) Draws.Instanced(wtgDustMesh, 0, mat, wtgDM, wt.NDust, null, ShadowCastingMode.Off, false);
        }

        // updateWvr433's drawing (z mirrored: turned about y and x the other way, about z as it is, the parts' places on the birds
        // mirrored, the wings' turns about x the other way and the grass strip's about y): the nests swaying, the birds and their
        // wings (the female's dull, SmoothTint), the grass strip in the builder's beak and the falling fibres. No shadows cast, as in
        // the prototype
        void WeaverNests()
        {
            var wv = View.Weavers;
            if (wv == null || wvrBirdMesh == null || wvrWingMesh == null || wvrNestMesh == null || wvrGrassMesh == null || wvrFibreMesh == null || mzvMat == null) return;
            wv.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!wv.Shown) return;
            for (int k = 0; k < wv.NNest; k++)
            {
                var o = wv.NestAt[k];
                wvrNM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)o[4] * Mathf.Rad2Deg, Vector3.right)
                    * Quaternion.AngleAxis((float)o[5] * Mathf.Rad2Deg, Vector3.forward), new Vector3((float)o[6], (float)o[7], (float)o[8]));
            }
            if (wv.NNest > 0) Draws.Instanced(wvrNestMesh, 0, mat, wvrNM, wv.NNest, null, ShadowCastingMode.Off, true);
            var half = Matrix4x4.Rotate(Quaternion.AngleAxis(180, Vector3.up));
            for (int k = 0; k < wv.NBird; k++)
            {
                var w = YxzPose(wv.BirdAt[k]); bool she = wv.BirdOf[k] == 3;
                var bc = she ? Weavers.FEMALE : Weavers.WHITE; var wc = she ? Weavers.FEMALE_WING : Weavers.WHITE;
                wvrBM[k] = w; wvrBC[k] = new Vector4((float)bc[0], (float)bc[1], (float)bc[2], 1);
                for (int s = 0; s < 2; s++)
                {
                    float sd = s == 0 ? 1 : -1;
                    var m = w * Matrix4x4.TRS(new Vector3(0, .02f, -.02f * sd), Quaternion.AngleAxis(-(float)wv.WingA[2 * k + s] * Mathf.Rad2Deg, Vector3.right), Vector3.one);
                    wvrWM[2 * k + s] = s == 1 ? m * half : m;
                    wvrWC[2 * k + s] = new Vector4((float)wc[0], (float)wc[1], (float)wc[2], 1);
                }
                if (k == wv.GrassOf)
                    Draws.One(wvrGrassMesh, w * Matrix4x4.TRS(new Vector3(.08f, .014f, 0), Quaternion.AngleAxis(-(float)wv.GrassA * Mathf.Rad2Deg, Vector3.up), Vector3.one), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            if (wv.NBird > 0)
            {
                wvrBProps.Clear(); wvrBProps.SetVectorArray(ColorId, wvrBC);
                Draws.Instanced(wvrBirdMesh, 0, mzvMat, wvrBM, wv.NBird, wvrBProps, ShadowCastingMode.Off, true);
                wvrWProps.Clear(); wvrWProps.SetVectorArray(ColorId, wvrWC);
                Draws.Instanced(wvrWingMesh, 0, mzvMat, wvrWM, 2 * wv.NBird, wvrWProps, ShadowCastingMode.Off, true);
            }
            for (int k = 0; k < wv.NFibre; k++)
            {
                var o = wv.FibreAt[k]; float r = (float)o[3] * Mathf.Rad2Deg;
                wvrFM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-r * .7f, Vector3.up) * Quaternion.AngleAxis(-r, Vector3.right) * Quaternion.AngleAxis(r * .3f, Vector3.forward), Vector3.one * (float)wv.FibreS);
            }
            if (wv.NFibre > 0) Draws.Instanced(wvrFibreMesh, 0, mat, wvrFM, wv.NFibre, null, ShadowCastingMode.Off, true);
        }

        // updatePrf434's drawing (z mirrored: turned about y the other way, the pitch about z as it is, the fin's turn about y the
        // other way): the two fish with their tail fins, the white chips and the sand settling. No shadows cast, as in the prototype
        void ParrotfishBite()
        {
            var pf = View.Parrotfish;
            if (pf == null || prfBodyMesh == null || prfFinMesh == null || prfChipMesh == null || prfSandMesh == null) return;
            pf.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!pf.Shown) return;
            for (int k = 0; k < 2; k++)
            {
                var w = YxzPose(pf.FishAt[k]);
                prfBM[k] = w;
                prfFM[k] = w * Matrix4x4.TRS(new Vector3(-.095f, 0, 0), Quaternion.AngleAxis(-(float)pf.FinA[k] * Mathf.Rad2Deg, Vector3.up), Vector3.one);
            }
            Draws.Instanced(prfBodyMesh, 0, mat, prfBM, 2, null, ShadowCastingMode.Off, true);
            Draws.Instanced(prfFinMesh, 0, mat, prfFM, 2, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < pf.NChip; k++) { var o = pf.ChipAt[k]; prfCM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.identity, Vector3.one * (float)pf.ChipS); }
            if (pf.NChip > 0) Draws.Instanced(prfChipMesh, 0, mat, prfCM, pf.NChip, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < pf.NSand; k++) { var o = pf.SandAt[k]; prfSM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.identity, new Vector3((float)o[3], (float)o[3] * .7f, (float)o[3])); }
            if (pf.NSand > 0) Draws.Instanced(prfSandMesh, 0, mat, prfSM, pf.NSand, null, ShadowCastingMode.Off, false);
        }

        // updateScb435's drawing (z mirrored: turned about y the other way, the pitch and the ball's roll about z as they are, the
        // wings' places mirrored and their turns about x the other way): the pat, the ball, the beetle with its wings while flying,
        // and the earth specks. No shadows cast, as in the prototype
        void ScarabRoll()
        {
            var sc = View.Scarab;
            if (sc == null || scbBodyMesh == null || scbWingMesh == null || scbBallMesh == null || scbPatMesh == null || scbSpeckMesh == null) return;
            sc.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!sc.Shown) return;
            var pa = sc.PatAt;
            Draws.One(scbPatMesh, Matrix4x4.TRS(LandView.ToWorld(pa[0], pa[1], pa[2]), Quaternion.identity, Vector3.one * (float)pa[3]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (sc.BallShown) Draws.One(scbBallMesh, YxzPose(sc.BallAt), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (sc.BodyShown)
            {
                var w = YxzPose(sc.BodyAt);
                Draws.One(scbBodyMesh, w, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                if (sc.Wings)
                {
                    float a = (float)sc.WingA * Mathf.Rad2Deg;
                    scbWM[0] = w * Matrix4x4.TRS(new Vector3(0, .03f, -.008f), Quaternion.AngleAxis(-a, Vector3.right), Vector3.one);
                    scbWM[1] = w * Matrix4x4.TRS(new Vector3(0, .03f, .008f), Quaternion.AngleAxis(a, Vector3.right), Vector3.one)
                        * Matrix4x4.TRS(new Vector3(-.028f, 0, 0), Quaternion.AngleAxis(180, Vector3.up), Vector3.one);
                    Draws.Instanced(scbWingMesh, 0, mat, scbWM, 2, null, ShadowCastingMode.Off, true);
                }
            }
            for (int k = 0; k < sc.NSpeck; k++) { var o = sc.SpeckAt[k]; scbDM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.identity, Vector3.one * (float)sc.SpeckS); }
            if (sc.NSpeck > 0) Draws.Instanced(scbSpeckMesh, 0, mat, scbDM, sc.NSpeck, null, ShadowCastingMode.Off, true);
        }

        // updateKkr436's drawing (z mirrored: turned about y and x the other way, about z as it is, the claws' places mirrored):
        // the palm (also while the crab is away); the rocks of the crevice, the crab with its two claws, the coconuts on the crown
        // and the one cut, the two halves and the flying bits, husk or meat (kkrD holds 20). No shadows cast, as in the prototype
        Mesh atollPalm; Material atollGreen; public void Palm(Mesh m, Material of) { atollPalm = m; atollGreen = of; }      // step U1075: the same palm as the others wear (Runtime/FloraView)
        void CoconutCrabClimb()
        {
            var kc = View.CoconutCrab;
            if (kc == null || kkrPalmMesh == null || kkrBodyMesh == null || kkrClawMesh == null || kkrNutMesh == null || kkrHalfMesh == null || kkrRockMesh == null || kkrBitMesh == null || mzvMat == null) return;
            kc.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (kc.PalmShown && atollPalm != null)
            {
                var pa = kc.PalmAt;
                Draws.One(atollPalm, Matrix4x4.TRS(LandView.ToWorld(pa[0], pa[1], pa[2]), Quaternion.AngleAxis(-(float)pa[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one), atollGreen, 0, null, 0, null, ShadowCastingMode.On, true);
            }
            else if (kc.PalmShown)
            {
                var pa = kc.PalmAt;
                Draws.One(kkrPalmMesh, Matrix4x4.TRS(LandView.ToWorld(pa[0], pa[1], pa[2]), Quaternion.AngleAxis(-(float)pa[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            if (!kc.Shown) return;
            Draws.One(kkrRockMesh, ArmPose(kc.RockAt), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            var w = YxzPose(kc.BodyAt);
            Draws.One(kkrBodyMesh, w, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            for (int q = 0; q < 2; q++)
            {
                float sg = q == 1 ? -1 : 1;
                kkrCM[q] = w * Matrix4x4.TRS(new Vector3(.05f, .035f, -.04f * sg), Quaternion.AngleAxis(-(float)kc.ClawY[q] * Mathf.Rad2Deg, Vector3.up)
                    * Quaternion.AngleAxis((float)kc.ClawZ * Mathf.Rad2Deg, Vector3.forward), Vector3.one * (q == 1 ? .8f : 1));
            }
            Draws.Instanced(kkrClawMesh, 0, mat, kkrCM, 2, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < kc.NNut; k++)
            {
                var o = kc.NutAt[k];
                kkrNM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis((float)o[4] * Mathf.Rad2Deg, Vector3.forward), Vector3.one * (float)o[5]);
            }
            if (kc.NNut > 0) Draws.Instanced(kkrNutMesh, 0, mat, kkrNM, kc.NNut, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < kc.NHalf; k++) { var o = kc.HalfAt[k]; kkrHM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.identity, Vector3.one * (float)o[3]); }
            if (kc.NHalf > 0) Draws.Instanced(kkrHalfMesh, 0, mat, kkrHM, kc.NHalf, null, ShadowCastingMode.Off, true);
            int nb = Mathf.Min(kc.NBit, CoconutCrab.ND);
            for (int k = 0; k < nb; k++)
            {
                var o = kc.BitAt[k]; float a = (float)o[3] * Mathf.Rad2Deg; var c = kc.BitWhite[k] ? CoconutCrab.MEAT : CoconutCrab.HUSK;
                kkrDM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-5 * a, Vector3.up) * Quaternion.AngleAxis(-7 * a, Vector3.right), Vector3.one * (float)kc.BitS);
                kkrDC[k] = new Vector4((float)c[0], (float)c[1], (float)c[2], 1);
            }
            if (nb > 0)
            {
                kkrDProps.Clear(); kkrDProps.SetVectorArray(ColorId, kkrDC);
                Draws.Instanced(kkrBitMesh, 0, mzvMat, kkrDM, nb, kkrDProps, ShadowCastingMode.Off, true);
            }
        }

        // updateLns437's drawing (z mirrored: turned about y and x the other way, about z as it is, the cubs' legs' places mirrored):
        // the lioness with her head (and its jaw) and her tail; the two cubs, each with its four legs. No shadows cast, as in the
        // prototype
        void LionessRest()
        {
            var ln = View.Lioness;
            if (ln == null || lnsBodyMesh == null || lnsHeadMesh == null || lnsJawMesh == null || lnsTailMesh == null || lncBodyMesh == null || lncLegMesh == null) return;
            ln.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!ln.Shown) return;
            var w = YxzPose(ln.BodyAt);
            Draws.One(lnsBodyMesh, w, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            var hd = w * Matrix4x4.TRS(new Vector3(.36f, .26f, 0), Quaternion.AngleAxis(-(float)ln.HeadY * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)ln.HeadZ * Mathf.Rad2Deg, Vector3.forward), Vector3.one);
            Draws.One(lnsHeadMesh, hd, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            Draws.One(lnsJawMesh, hd * Matrix4x4.TRS(new Vector3(.12f, -.03f, 0), Quaternion.AngleAxis((float)ln.JawZ * Mathf.Rad2Deg, Vector3.forward), Vector3.one), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            Draws.One(lnsTailMesh, w * Matrix4x4.TRS(new Vector3(-.38f, .06f, 0), Quaternion.AngleAxis(-(float)ln.TailY * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)ln.TailZ * Mathf.Rad2Deg, Vector3.forward), Vector3.one),
                mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            int nl = 0;
            for (int q = 0; q < 2; q++)
            {
                var cw = YxzPose(ln.CubAt[q]) * Matrix4x4.Rotate(Quaternion.AngleAxis(-(float)ln.CubWob[q] * Mathf.Rad2Deg, Vector3.up));
                lncBM[q] = cw;
                foreach (var L in Lioness.LEGS)
                {
                    lncLM[nl] = cw * Matrix4x4.TRS(new Vector3((float)L[0], .2f, -(float)L[1]), Quaternion.AngleAxis((float)ln.LegZ[nl] * Mathf.Rad2Deg, Vector3.forward), Vector3.one);
                    nl++;
                }
            }
            Draws.Instanced(lncBodyMesh, 0, mat, lncBM, 2, null, ShadowCastingMode.Off, true);
            Draws.Instanced(lncLegMesh, 0, mat, lncLM, 8, null, ShadowCastingMode.Off, true);
        }

        // updateGel438's drawing (z mirrored: turned about y the other way, about z as it is): each eel's six segments one on another,
        // bent by the current and its sway (the last one turned at a snap), and its head while it is out, in their colours (the
        // k-th head drawn in the k-th eel's colour, as in the prototype); the plankton specks. No shadows cast, as in the prototype
        void GardenEelsSway()
        {
            var ge = View.GardenEels;
            if (ge == null || gelSegMesh == null || gelHeadMesh == null || gelSpeckMesh == null || mzvMat == null) return;
            ge.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!ge.Shown) return;
            int n = 0, nh = 0;
            for (int q = 0; q < ge.E.Count; q++)
            {
                var o = ge.EelAt[q];
                var w = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)o[4]);
                for (int k = 0; k < 6; k++)
                {
                    if (k > 0) w *= Matrix4x4.Translate(new Vector3(0, .05f, 0));
                    w *= Matrix4x4.Rotate(Quaternion.AngleAxis((float)ge.SegZ[q][k] * Mathf.Rad2Deg, Vector3.forward));
                    if (ge.Snapping[q] && k == 5) w *= Matrix4x4.Rotate(Quaternion.AngleAxis(-(float)ge.SnapY[q] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)ge.SnapZ[q] * Mathf.Rad2Deg, Vector3.forward));
                    var c = ge.SegCol[q * 6 + k];
                    gelSM[n] = w; gelSC[n] = new Vector4((float)c[0], (float)c[1], (float)c[2], 1); n++;
                }
                if (ge.HeadOn[q])
                {
                    var c = ge.HeadCol[nh];
                    gelHM[nh] = w * Matrix4x4.TRS(new Vector3(0, .05f, 0), Quaternion.AngleAxis((float)GardenEels.HEAD_Z * Mathf.Rad2Deg, Vector3.forward), Vector3.one);
                    gelHC[nh] = new Vector4((float)c[0], (float)c[1], (float)c[2], 1); nh++;
                }
            }
            if (n > 0) { gelSProps.Clear(); gelSProps.SetVectorArray(ColorId, gelSC); Draws.Instanced(gelSegMesh, 0, mzvMat, gelSM, n, gelSProps, ShadowCastingMode.Off, true); }
            if (nh > 0) { gelHProps.Clear(); gelHProps.SetVectorArray(ColorId, gelHC); Draws.Instanced(gelHeadMesh, 0, mzvMat, gelHM, nh, gelHProps, ShadowCastingMode.Off, true); }
            for (int k = 0; k < ge.NPk; k++) { var o = ge.PkAt[k]; gelKM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.identity, Vector3.one * (float)ge.PkS); }
            if (ge.NPk > 0) Draws.Instanced(gelSpeckMesh, 0, mat, gelKM, ge.NPk, null, ShadowCastingMode.Off, true);
        }

        // updateImp439's drawing (z mirrored: turned about y the other way, about z as it is, the legs' places mirrored): the six
        // impalas with their necks and heads (the ram's horns on his), their legs swinging or tucked in a leap, and the dust puffs.
        // No shadows cast, as in the prototype
        void ImpalasLeap()
        {
            var im = View.Impalas;
            if (im == null || impBodyMesh == null || impNeckMesh == null || impLegMesh == null || impHornsMesh == null || impDustMesh == null) return;
            im.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!im.Shown) return;
            int nl = 0;
            for (int q = 0; q < Impalas.NA; q++)
            {
                var w = YxzPose(im.BodyAt[q]);
                impBM[q] = w;
                impNM[q] = w * Matrix4x4.TRS(new Vector3(.22f, .43f, 0), Quaternion.AngleAxis((float)im.HeadZ[q] * Mathf.Rad2Deg, Vector3.forward), Vector3.one);
                foreach (var L in Impalas.LEGS)
                {
                    impLM[nl] = w * Matrix4x4.TRS(new Vector3((float)L[0], .36f, -(float)L[1]), Quaternion.AngleAxis((float)im.LegZ[nl] * Mathf.Rad2Deg, Vector3.forward), Vector3.one);
                    nl++;
                }
            }
            Draws.Instanced(impBodyMesh, 0, mat, impBM, Impalas.NA, null, ShadowCastingMode.Off, true);
            Draws.Instanced(impNeckMesh, 0, mat, impNM, Impalas.NA, null, ShadowCastingMode.Off, true);
            Draws.Instanced(impLegMesh, 0, mat, impLM, nl, null, ShadowCastingMode.Off, true);
            Draws.One(impHornsMesh, impNM[0], mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < im.NDust; k++) { var o = im.DustAt[k]; float sc = (float)o[3]; impDM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.identity, new Vector3(sc, sc * .7f, sc)); }
            if (im.NDust > 0) Draws.Instanced(impDustMesh, 0, mat, impDM, im.NDust, null, ShadowCastingMode.Off, true);
        }

        // updateGby440's drawing (z mirrored: turned about y and x the other way, about z as it is): the burrow and its sand pile, the
        // goby flicking its tail, the shrimp with its sand ball, its two feelers (one turned from +x onto the goby), the sand puffs and
        // the claw's flash bubble (white, see-through, fading). No shadows cast, as in the prototype
        void GobyShrimpWork()
        {
            var gb = View.GobyShrimp;
            if (gb == null || gbyGobyMesh == null || gbyShrimpMesh == null || gbyFeelerMesh == null || gbyBurrowMesh == null || gbyPileMesh == null || gbyBallMesh == null || gbyPuffMesh == null) return;
            gb.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!gb.Shown) return;
            var b = gb.BurrowAt;
            Draws.One(gbyBurrowMesh, Matrix4x4.TRS(LandView.ToWorld(b[0], b[1], b[2]), Quaternion.identity, Vector3.one * (float)b[3]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            var p = gb.PileAt;
            Draws.One(gbyPileMesh, Matrix4x4.TRS(LandView.ToWorld(p[0], p[1], p[2]), Quaternion.AngleAxis(-(float)p[3] * Mathf.Rad2Deg, Vector3.up), new Vector3((float)p[4], (float)p[5], (float)p[4])), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (gb.GobyShown) Draws.One(gbyGobyMesh, YxzPose(gb.GobyAt) * Matrix4x4.Rotate(Quaternion.AngleAxis(-(float)gb.GobyFlick * Mathf.Rad2Deg, Vector3.up)), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            var sh = YxzPose(gb.ShrimpAt);
            if (gb.ShrimpShown) Draws.One(gbyShrimpMesh, sh, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (gb.BallShown) Draws.One(gbyBallMesh, sh * Matrix4x4.Translate(new Vector3(.1f, .012f, 0)), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (gb.Feel1)
            {
                var f = gb.Feel1At;
                Draws.One(gbyFeelerMesh, Matrix4x4.TRS(LandView.ToWorld(f[0], f[1], f[2]), Quaternion.FromToRotation(Vector3.right, new Vector3((float)f[3], (float)f[4], -(float)f[5])), new Vector3((float)f[6], (float)f[7], (float)f[7])), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            if (gb.Feel2)
            {
                var f = gb.Feel2At;
                Draws.One(gbyFeelerMesh, Matrix4x4.TRS(LandView.ToWorld(f[0], f[1], f[2]), Quaternion.AngleAxis(-(float)f[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)f[4] * Mathf.Rad2Deg, Vector3.forward), new Vector3((float)f[5], (float)f[6], (float)f[6])), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            for (int k = 0; k < gb.NPuff; k++) { var o = gb.PuffAt[k]; float sc = (float)o[3]; gbyDM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.identity, new Vector3(sc, sc * .6f, sc)); }
            if (gb.NPuff > 0) Draws.Instanced(gbyPuffMesh, 0, mat, gbyDM, gb.NPuff, null, ShadowCastingMode.Off, true);
            if (gb.BubbleShown && gbyBubbleMesh != null && gbyBubbleMat != null)
            {
                var u = gb.BubbleAt;
                gbyProps.Clear(); gbyProps.SetVector(ColorId, new Vector4(1, 1, 1, (float)gb.BubbleA));
                Draws.One(gbyBubbleMesh, Matrix4x4.TRS(LandView.ToWorld(u[0], u[1], u[2]), Quaternion.identity, Vector3.one * (float)u[3]), gbyBubbleMat, 0, null, 0, gbyProps, ShadowCastingMode.Off, false);
            }
        }

        // updateKlo441's drawing (z mirrored: turned about y and x the other way, about z as it is, the parts' places on it mirrored):
        // the mud wall on the nest tree with the female's bill poking out of its slit, the male with his wings (flapping in flight,
        // folded when perched), the figs on the fruit tree and the one he carries. No shadows cast, as in the prototype
        void HornbillFeed()
        {
            var hb = View.Hornbill;
            if (hb == null || kloBodyMesh == null || kloWingMesh == null || kloWallMesh == null || kloBillMesh == null || kloFigMesh == null) return;
            hb.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!hb.Shown) return;
            var o = hb.WallAt;
            var wl = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)o[4]);
            Draws.One(kloWallMesh, wl, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (hb.BillShown) Draws.One(kloBillMesh, wl * Matrix4x4.Translate(new Vector3((float)hb.BillX, .005f, 0)), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            var body = YxzPose(hb.BodyAt);
            Draws.One(Forge.Aloft(kloBodyMesh, hb.Flying), body, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            for (int w = 0; w < 2; w++)
            {
                float sg = w == 0 ? 1 : -1;
                var wm = body * Matrix4x4.Translate(new Vector3(0, .02f, -.025f * sg)) * Matrix4x4.Rotate(hb.Flying ? Quaternion.AngleAxis(-sg * (float)hb.WingA * Mathf.Rad2Deg, Vector3.right) : Quaternion.AngleAxis(sg * 1.4f * Mathf.Rad2Deg, Vector3.up));
                if (sg < 0) wm *= Matrix4x4.Rotate(Quaternion.AngleAxis(180, Vector3.up));
                kloWM[w] = wm;
            }
            Draws.Instanced(kloWingMesh, 0, mat, kloWM, 2, null, ShadowCastingMode.Off, true);
            int n = 0;
            for (int k = 0; k < hb.NFig; k++) { var f = hb.FigAt[k]; kloFM[n++] = Matrix4x4.TRS(LandView.ToWorld(f[0], f[1], f[2]), Quaternion.identity, Vector3.one * (float)hb.K); }
            if (hb.Carry) kloFM[n++] = body * Matrix4x4.Translate(new Vector3(.2f, -.005f, 0));
            if (n > 0) Draws.Instanced(kloFigMesh, 0, mat, kloFM, n, null, ShadowCastingMode.Off, true);
        }

        // updateHvk442's drawing (z mirrored: turned about y and x the other way, about z as it is, the parts' places on it mirrored):
        // the two rays with their fins rippling (the left fin the right one turned half round), the sand covering a buried ray and the
        // sand puffs. No shadows cast, as in the prototype
        void StingraysGlide()
        {
            var hv = View.Stingrays;
            if (hv == null || hvkBodyMesh == null || hvkFinMesh == null || hvkCoverMesh == null || hvkPuffMesh == null) return;
            hv.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!hv.Shown) return;
            for (int q = 0; q < 2; q++)
            {
                var w = YxzPose(hv.BodyAt[q]);
                hvkBM[q] = w;
                for (int f = 0; f < 2; f++)
                {
                    float sg = f == 0 ? 1 : -1;
                    var fm = w * Matrix4x4.Translate(new Vector3(0, 0, -.025f * sg)) * Matrix4x4.Rotate(Quaternion.AngleAxis(-sg * (float)hv.FinA[q] * Mathf.Rad2Deg, Vector3.right));
                    if (sg < 0) fm *= Matrix4x4.Rotate(Quaternion.AngleAxis(180, Vector3.up));
                    hvkFM[q * 2 + f] = fm;
                }
            }
            Draws.Instanced(hvkBodyMesh, 0, mat, hvkBM, 2, null, ShadowCastingMode.Off, true);
            Draws.Instanced(hvkFinMesh, 0, mat, hvkFM, 4, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < hv.NCover; k++) { var o = hv.CoverAt[k]; hvkCM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up), new Vector3((float)o[4], (float)o[5], (float)o[4])); }
            if (hv.NCover > 0) Draws.Instanced(hvkCoverMesh, 0, mat, hvkCM, hv.NCover, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < hv.NPuff; k++) { var o = hv.PuffAt[k]; float sc = (float)o[3]; hvkDM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.identity, new Vector3(sc, sc * .6f, sc)); }
            if (hv.NPuff > 0) Draws.Instanced(hvkPuffMesh, 0, mat, hvkDM, hv.NPuff, null, ShadowCastingMode.Off, true);
        }

        // updateSkt443's drawing (z mirrored: turned about y and x the other way, about z as it is, the parts' places on it mirrored):
        // the bird's body pitching round its hips, its head, its legs (striding, the right one kicking), its wings spread (the left one
        // the right one turned half round), the grasshopper and the dust puffs. No shadows cast, as in the prototype
        void SecretaryBirdHunt()
        {
            var sk = View.SecretaryBird;
            if (sk == null || sktBodyMesh == null || sktHeadMesh == null || sktLegMesh == null || sktWingMesh == null || sktHopperMesh == null || sktDustMesh == null) return;
            sk.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!sk.Shown) return;
            var o = sk.At;
            var root = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)o[4]);
            for (int l = 0; l < 2; l++) sktLM[l] = root * Matrix4x4.TRS(new Vector3(.02f, (float)sk.LegY[l], l == 1 ? .04f : -.04f), Quaternion.AngleAxis((float)sk.LegZ[l] * Mathf.Rad2Deg, Vector3.forward), Vector3.one);
            Draws.Instanced(sktLegMesh, 0, mat, sktLM, 2, null, ShadowCastingMode.Off, true);
            var body = root * Matrix4x4.Translate(new Vector3(0, .46f, 0)) * Matrix4x4.Rotate(Quaternion.AngleAxis((float)sk.Pt * Mathf.Rad2Deg, Vector3.forward)) * Matrix4x4.Translate(new Vector3(0, -.46f, 0));
            Draws.One(sktBodyMesh, body, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            Draws.One(sktHeadMesh, body * Matrix4x4.TRS(new Vector3(.12f, .55f, 0), Quaternion.AngleAxis((float)sk.Hd * Mathf.Rad2Deg, Vector3.forward), Vector3.one), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (sk.Wings)
            {
                for (int w = 0; w < 2; w++)
                {
                    float sg = w == 0 ? 1 : -1;
                    var wm = body * Matrix4x4.Translate(new Vector3(.02f, .54f, -.05f * sg)) * Matrix4x4.Rotate(Quaternion.AngleAxis(sg * (float)sk.WingA * Mathf.Rad2Deg, Vector3.right));
                    if (sg < 0) wm *= Matrix4x4.Rotate(Quaternion.AngleAxis(180, Vector3.up));
                    sktWM[w] = wm;
                }
                Draws.Instanced(sktWingMesh, 0, mat, sktWM, 2, null, ShadowCastingMode.Off, true);
            }
            if (sk.HopperShown)
            {
                var g = sk.HopperAt;
                Draws.One(sktHopperMesh, Matrix4x4.TRS(LandView.ToWorld(g[0], g[1], g[2]), Quaternion.AngleAxis(-(float)g[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)sk.K), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            for (int k = 0; k < sk.NPuff; k++) { var p = sk.PuffAt[k]; float sc = (float)p[3]; sktDM[k] = Matrix4x4.TRS(LandView.ToWorld(p[0], p[1], p[2]), Quaternion.identity, new Vector3(sc, sc * .7f, sc)); }
            if (sk.NPuff > 0) Draws.Instanced(sktDustMesh, 0, mat, sktDM, sk.NPuff, null, ShadowCastingMode.Off, true);
        }

        // updateLnf444's drawing (z mirrored: turned about y and x the other way, about z as it is, the parts' places on it mirrored):
        // the lionfish's body, its spines stretched up as its fans spread, the two fans waving (the left one the right one turned half
        // round about x), the tail swishing, and the small silver fish. No shadows cast, as in the prototype
        void LionfishHunt()
        {
            var lf = View.Lionfish;
            if (lf == null || lnfBodyMesh == null || lnfSpinesMesh == null || lnfFanMesh == null || lnfTailMesh == null || lnfPreyMesh == null) return;
            lf.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!lf.Shown) return;
            var body = YxzPose(lf.BodyAt);
            Draws.One(lnfBodyMesh, body, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            Draws.One(lnfSpinesMesh, body * Matrix4x4.Scale(new Vector3(1, (float)lf.SpineH, 1)), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            for (int w = 0; w < 2; w++)
            {
                float sg = w == 0 ? 1 : -1;
                var fm = body * Matrix4x4.Translate(new Vector3(.03f, -.005f, -.02f * sg)) * Matrix4x4.Rotate(Quaternion.AngleAxis(-(float)lf.FinX[w] * Mathf.Rad2Deg, Vector3.right))
                    * Matrix4x4.Rotate(Quaternion.AngleAxis(-(float)lf.FinY[w] * Mathf.Rad2Deg, Vector3.up));
                if (sg < 0) fm *= Matrix4x4.Rotate(Quaternion.AngleAxis(180, Vector3.right));
                lnfFM[w] = fm;
            }
            Draws.Instanced(lnfFanMesh, 0, mat, lnfFM, 2, null, ShadowCastingMode.Off, true);
            Draws.One(lnfTailMesh, body * Matrix4x4.Translate(new Vector3(-.065f, 0, 0)) * Matrix4x4.Rotate(Quaternion.AngleAxis(-(float)lf.TailY * Mathf.Rad2Deg, Vector3.up)), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (lf.PreyShown)
            {
                var y = lf.PreyAt;
                Draws.One(lnfPreyMesh, Matrix4x4.TRS(LandView.ToWorld(y[0], y[1], y[2]), Quaternion.AngleAxis(-(float)y[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)lf.BodyAt[6]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
        }

        // updateShk445's drawing (z mirrored: turned about y and x the other way, about z as it is, the parts' places on it mirrored):
        // the dead tree, the five birds with their wings folded along the back or beating in flight (the left one the right one turned
        // half round), the bees about the tree and those carried in a bill. No shadows cast, as in the prototype
        void BeeEatersHunt()
        {
            var be = View.BeeEaters;
            if (be == null || shkTreeMesh == null || shkBirdMesh == null || shkWingMesh == null || shkBeeMesh == null) return;
            be.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!be.Shown) return;
            var o = be.TreeAt;
            Draws.One(shkTreeMesh, Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.identity, Vector3.one * (float)o[3]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            for (int q = 0; q < BeeEaters.NB; q++)
            {
                var body = YxzPose(be.BodyAt[q]);
                shkBM[q] = body;
                for (int w = 0; w < 2; w++)
                {
                    float sg = w == 0 ? 1 : -1;
                    var wm = body * Matrix4x4.Translate(new Vector3(0, .012f, -.015f * sg));
                    wm *= be.Flying[q] ? Matrix4x4.Rotate(Quaternion.AngleAxis(-sg * (float)be.WingA[q] * Mathf.Rad2Deg, Vector3.right)) : Matrix4x4.Rotate(Quaternion.AngleAxis(sg * 1.35f * Mathf.Rad2Deg, Vector3.up));
                    if (sg < 0) wm *= Matrix4x4.Rotate(Quaternion.AngleAxis(180, Vector3.up));
                    shkWM[q * 2 + w] = wm;
                }
            }
            for (int q = 0; q < BeeEaters.NB; q++) Draws.One(Forge.Aloft(shkBirdMesh, be.Flying[q]), shkBM[q], mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            Draws.Instanced(shkWingMesh, 0, mat, shkWM, BeeEaters.NB * 2, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < be.NBee; k++)
            {
                var c = be.BeeAt[k];
                var m = Matrix4x4.TRS(LandView.ToWorld(c[0], c[1], c[2]), Quaternion.AngleAxis(-(float)c[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)c[4]);
                shkYM[k] = c[5] != 0 ? m * Matrix4x4.Translate(new Vector3(.11f, .01f, 0)) : m;
            }
            if (be.NBee > 0) Draws.Instanced(shkBeeMesh, 0, mat, shkYM, be.NBee, null, ShadowCastingMode.Off, true);
        }

        // updateRkb446's drawing (z mirrored: turned about y and x the other way, about z as it is, the parts' places on it mirrored):
        // the burrow, the shrimp sliding out of it with its clubs cocked and flicking, its eyes swivelling, the cone snail, the shell
        // chips and the white flash of a strike. No shadows cast, as in the prototype
        void MantisShrimpStrike()
        {
            var rk = View.MantisShrimp;
            if (rk == null || rkbBurrowMesh == null || rkbBodyMesh == null || rkbEyeMesh == null || rkbClubMesh == null || rkbSnailMesh == null || rkbChipMesh == null) return;
            rk.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!rk.Shown) return;
            var o = rk.BurrowAt;
            Draws.One(rkbBurrowMesh, Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)o[4]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            var body = YxzPose(rk.BodyAt);
            if (rk.BodyShown)
            {
                Draws.One(rkbBodyMesh, body, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                for (int c = 0; c < 2; c++) rkbCM[c] = body * Matrix4x4.Translate(new Vector3(.06f, .006f, c == 0 ? -.012f : .012f)) * Matrix4x4.Rotate(Quaternion.AngleAxis((float)rk.ClubZ * Mathf.Rad2Deg, Vector3.forward));
                Draws.Instanced(rkbClubMesh, 0, mat, rkbCM, 2, null, ShadowCastingMode.Off, true);
            }
            if (rk.EyesShown)
            {
                for (int e = 0; e < 2; e++)
                    rkbEM[e] = body * Matrix4x4.Translate(new Vector3(.07f, .022f, e == 0 ? -.008f : .008f)) * Matrix4x4.Rotate(Quaternion.AngleAxis(-(float)rk.EyeY[e] * Mathf.Rad2Deg, Vector3.up))
                        * Matrix4x4.Rotate(Quaternion.AngleAxis(-.2f * Mathf.Rad2Deg, Vector3.forward));
                Draws.Instanced(rkbEyeMesh, 0, mat, rkbEM, 2, null, ShadowCastingMode.Off, true);
            }
            if (rk.SnailShown)
            {
                var a = rk.SnailAt;
                Draws.One(rkbSnailMesh, Matrix4x4.TRS(LandView.ToWorld(a[0], a[1], a[2]), Quaternion.AngleAxis(-(float)a[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)rk.BodyAt[6]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            for (int k = 0; k < rk.NChip; k++) rkbKM[k] = YxzPose(new[] { rk.ChipAt[k][0], rk.ChipAt[k][1], rk.ChipAt[k][2], rk.ChipAt[k][3], rk.ChipAt[k][4], 0, rk.ChipAt[k][5] });
            if (rk.NChip > 0) Draws.Instanced(rkbChipMesh, 0, mat, rkbKM, rk.NChip, null, ShadowCastingMode.Off, true);
            if (rk.FlashShown && rkbFlashMesh != null && rkbFlashMat != null)
            {
                var u = rk.FlashAt;
                rkbProps.Clear(); rkbProps.SetVector(ColorId, new Vector4(1, 1, 1, (float)rk.FlashA));
                Draws.One(rkbFlashMesh, Matrix4x4.TRS(LandView.ToWorld(u[0], u[1], u[2]), Quaternion.identity, Vector3.one * (float)u[3]), rkbFlashMat, 0, null, 0, rkbProps, ShadowCastingMode.Off, false);
            }
        }

        // updateBbn447's drawing (z mirrored: turned about y and x the other way, about z as it is, the parts' places on it mirrored):
        // the boulder and the six baboons, each a body pitched up round its hips when sitting, a head, a tail and four limbs (sitting:
        // arms on the body, legs folded on the ground; walking: all four swinging), and the male's open mouth while he yawns. No
        // shadows cast, as in the prototype
        void BaboonsSit()
        {
            var bb = View.Baboons;
            if (bb == null || bbnRockMesh == null || bbnBodyMesh == null || bbnHeadMesh == null || bbnLimbMesh == null || bbnTailMesh == null || bbnMouthMesh == null) return;
            bb.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!bb.Shown) return;
            var o = bb.RockAt;
            Draws.One(bbnRockMesh, Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)o[4]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            for (int q = 0; q < Baboons.N; q++)
            {
                var a = bb.At[q]; float seat = bbnSquatMesh != null && q == 0 && bb.Sitting[0] ? .035f * (float)a[4] : 0;      // the page's leader sits a little above its rock
                var root = Matrix4x4.TRS(LandView.ToWorld(a[0], a[1] - seat, a[2]), Quaternion.AngleAxis(-(float)a[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)a[4]);
                var body = root * Matrix4x4.Translate(new Vector3(-.1f, .16f, 0)) * Matrix4x4.Rotate(Quaternion.AngleAxis((float)bb.Pitch[q] * Mathf.Rad2Deg, Vector3.forward)) * Matrix4x4.Translate(new Vector3(.1f, -.16f, 0));
                bbnBM[q] = body;
                bbnHM[q] = body * Matrix4x4.Translate(new Vector3(.13f, .26f, 0)) * Matrix4x4.Rotate(Quaternion.AngleAxis(-(float)bb.HeadY[q] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)bb.HeadZ[q] * Mathf.Rad2Deg, Vector3.forward));
                bbnTM[q] = body * Matrix4x4.Translate(new Vector3(-.13f, .22f, 0)) * Matrix4x4.Rotate(Quaternion.AngleAxis((float)bb.TailZ[q] * Mathf.Rad2Deg, Vector3.forward));
                for (int l = 0; l < 4; l++)
                {
                    bool front = l < 2; float sg = l % 2 == 1 ? -1 : 1;
                    Matrix4x4 lm;
                    if (bb.Sitting[q]) lm = front ? body * Matrix4x4.Translate(new Vector3(.1f, .2f, -.05f * sg)) : root * Matrix4x4.Translate(new Vector3(-.06f, .14f, -.06f * sg));
                    else lm = body * Matrix4x4.Translate(new Vector3(front ? .1f : -.1f, .2f, -.055f * sg));
                    bbnLM[q * 4 + l] = lm * Matrix4x4.Rotate(Quaternion.AngleAxis((float)bb.LimbZ[q][l] * Mathf.Rad2Deg, Vector3.forward));
                }
            }
            Draws.Instanced(bbnBodyMesh, 0, mat, bbnBM, Baboons.N, null, ShadowCastingMode.Off, true);
            Draws.Instanced(bbnHeadMesh, 0, mat, bbnHM, Baboons.N, null, ShadowCastingMode.Off, true);
            Draws.Instanced(bbnTailMesh, 0, mat, bbnTM, Baboons.N, null, ShadowCastingMode.Off, true);
            // step U1164: one that sits has its knees up and its hands before them
            if (bbnSquatMesh != null)
            {
                int walk = 0, sit = 0; for (int q = 0; q < Baboons.N; q++) for (int l = 0; l < 4; l++)
                {
                    if (bb.Sitting[q] && l >= 2) { var a = bb.At[q]; bbnSM[sit++] = Matrix4x4.TRS(LandView.ToWorld(a[0], a[1] - (q == 0 ? .035 * a[4] : 0), a[2]), Quaternion.AngleAxis(-(float)a[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)a[4]) * Matrix4x4.Translate(new Vector3(-.06f, .14f, l == 3 ? .052f : -.052f)) * Matrix4x4.Rotate(Quaternion.AngleAxis(l == 3 ? -16 : 16, Vector3.up)); continue; }
                    bbnLM[walk++] = bb.Sitting[q] && bb.LimbZ[q][l] < -1 ? bbnLM[q * 4 + l] * Matrix4x4.Rotate(Quaternion.AngleAxis(29, Vector3.forward)) : bbnLM[q * 4 + l];
                }
                if (sit > 0) Draws.Instanced(bbnSquatMesh, 0, mat, bbnSM, sit, null, ShadowCastingMode.Off, true); if (walk > 0) Draws.Instanced(bbnLimbMesh, 0, mat, bbnLM, walk, null, ShadowCastingMode.Off, true);
            }
            else Draws.Instanced(bbnLimbMesh, 0, mat, bbnLM, Baboons.N * 4, null, ShadowCastingMode.Off, true);
            if (bb.MouthShown) Draws.One(bbnMouthMesh, bbnHM[0], mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // updateFbt448's drawing (z mirrored: turned about y and x the other way, about z as it is, the parts' places on it mirrored):
        // the four bats hanging head down from the palm's fronds or flying round the crown, each a body, its wrapped cloak squashed as
        // the wings open, and the two wings (each side its own mesh) turned out about x and stretched. No shadows cast, as in the
        // prototype
        void FlyingFoxesHang()
        {
            var ff = View.FlyingFoxes;
            if (ff == null || fbtBodyMesh == null || fbtCloakMesh == null || fbtWingRMesh == null || fbtWingLMesh == null) return;
            ff.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!ff.Shown) return;
            int nw = 0;
            for (int i = 0; i < FlyingFoxes.N; i++)
            {
                var o = ff.BodyAt[i];
                var body = YxzPose(o) * Matrix4x4.Translate(new Vector3((float)o[7], 0, 0));
                fbtBM[i] = body;
                float cs = (float)ff.Cloak[i];
                fbtCM[i] = body * Matrix4x4.Scale(new Vector3(1, cs, cs));
                if (!ff.WingsShown[i]) continue;
                var span = Matrix4x4.Scale(new Vector3(1, 1, (float)ff.Span[i]));
                fbtRM[nw] = body * Matrix4x4.Rotate(Quaternion.AngleAxis(-(float)ff.WingR[i] * Mathf.Rad2Deg, Vector3.right)) * span;
                fbtLM[nw] = body * Matrix4x4.Rotate(Quaternion.AngleAxis((float)ff.WingL[i] * Mathf.Rad2Deg, Vector3.right)) * span;
                nw++;
            }
            Draws.Instanced(fbtBodyMesh, 0, mat, fbtBM, FlyingFoxes.N, null, ShadowCastingMode.Off, true);
            Draws.Instanced(fbtCloakMesh, 0, mat, fbtCM, FlyingFoxes.N, null, ShadowCastingMode.Off, true);
            if (nw > 0)
            {
                Draws.Instanced(fbtWingRMesh, 0, mat, fbtRM, nw, null, ShadowCastingMode.Off, true);
                Draws.Instanced(fbtWingLMesh, 0, mat, fbtLM, nw, null, ShadowCastingMode.Off, true);
            }
        }

        // updateOrl449's drawing (z mirrored: turned about y and x the other way, about z as it is, the parts' places on it mirrored):
        // the eagle on its crown or in flight, its head turned and tipped, the two wings (each side its own mesh) spread and flapped
        // about x, the fish in its talons and the splash. No shadows cast, as in the prototype
        void FishEagleHunt()
        {
            var fe = View.FishEagle;
            if (fe == null || orlBodyMesh == null || orlHeadMesh == null || orlWingRMesh == null || orlWingLMesh == null || orlFishMesh == null || orlDropMesh == null) return;
            fe.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!fe.Shown) return;
            var body = YxzPose(fe.BodyAt);
            Draws.One(Forge.Aloft(orlBodyMesh, fe.WingsShown), body, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            var head = body * Matrix4x4.Translate(new Vector3(.115f, .065f, 0)) * Matrix4x4.Rotate(Quaternion.AngleAxis(-(float)fe.HeadY * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)fe.HeadZ * Mathf.Rad2Deg, Vector3.forward));
            Draws.One(orlHeadMesh, head, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (fe.WingsShown)
            {
                var root = body * Matrix4x4.Translate(new Vector3(.01f, .03f, 0));
                Draws.One(orlWingRMesh, root * Matrix4x4.Rotate(Quaternion.AngleAxis((float)fe.WingA * Mathf.Rad2Deg, Vector3.right)), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                Draws.One(orlWingLMesh, root * Matrix4x4.Rotate(Quaternion.AngleAxis(-(float)fe.WingA * Mathf.Rad2Deg, Vector3.right)), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            if (fe.FishShown)
            {
                var fish = body * Matrix4x4.Translate(new Vector3(.01f, -.09f, 0)) * Matrix4x4.Rotate(Quaternion.AngleAxis((float)fe.FishZ * Mathf.Rad2Deg, Vector3.forward)) * Matrix4x4.Scale(Vector3.one * (float)fe.FishS);
                Draws.One(orlFishMesh, fish, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            for (int k = 0; k < fe.NDrop; k++)
            {
                var d = fe.DropAt[k];
                orlDM[k] = Matrix4x4.TRS(LandView.ToWorld(d[0], d[1], d[2]), Quaternion.identity, Vector3.one * (float)d[3]);
            }
            if (fe.NDrop > 0) Draws.Instanced(orlDropMesh, 0, bgmDropMat != null ? bgmDropMat : mat, orlDM, fe.NDrop, null, ShadowCastingMode.Off, false);
        }

        // updateSkr450's drawing (z mirrored: turned about y the other way, about z as it is, the parts' places on it mirrored): the
        // sand patch, the burrows, each crab's carapace (blue for the males, brown for the females, two meshes for the page's one
        // coloured per crab) and legs, the males' big claws and the small claws, and the sand pellets. No shadows cast, as in the
        // prototype
        void FiddlerCrabsWave()
        {
            var fc = View.FiddlerCrabs;
            if (fc == null || skrPatchMesh == null || skrBurrowMesh == null || skrBodyMMesh == null || skrBodyFMesh == null || skrLegsMesh == null || skrClawMesh == null || skrPincerMesh == null || skrPelletMesh == null) return;
            fc.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!fc.Shown) return;
            var pa = fc.PatchAt;
            Draws.One(skrPatchMesh, Matrix4x4.TRS(LandView.ToWorld(pa[0], pa[1], pa[2]), Quaternion.AngleAxis(-(float)pa[3] * Mathf.Rad2Deg, Vector3.up), new Vector3((float)pa[4], 1, (float)pa[4])), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < fc.NBurrow; k++) { var h = fc.BurrowAt[k]; skrHM[k] = Matrix4x4.TRS(LandView.ToWorld(h[0], h[1], h[2]), Quaternion.identity, Vector3.one * (float)h[3]); }
            if (fc.NBurrow > 0) Draws.Instanced(skrBurrowMesh, 0, mat, skrHM, fc.NBurrow, null, ShadowCastingMode.Off, true);
            int nm = 0, nf = 0, nc = 0, nk = 0;
            for (int k = 0; k < fc.NBody; k++)
            {
                var o = fc.BodyAt[k];
                var m = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)o[4]);
                skrLM[k] = m;
                if (fc.BodyMale[k])
                {
                    skrMM[nm++] = m;
                    skrCM[nc++] = m * Matrix4x4.Translate(new Vector3(.035f, .03f, -.05f)) * Matrix4x4.Rotate(Quaternion.AngleAxis(.5f * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)fc.ClawZ[k] * Mathf.Rad2Deg, Vector3.forward));
                    skrKM[nk++] = m * Matrix4x4.Translate(new Vector3(.04f, .028f, .03f)) * Matrix4x4.Rotate(Quaternion.AngleAxis(-.3f * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)fc.PinZ[k][0] * Mathf.Rad2Deg, Vector3.forward));
                }
                else
                {
                    skrFM[nf++] = m;
                    skrKM[nk++] = m * Matrix4x4.Translate(new Vector3(.04f, .028f, -.03f)) * Matrix4x4.Rotate(Quaternion.AngleAxis(.3f * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)fc.PinZ[k][0] * Mathf.Rad2Deg, Vector3.forward));
                    skrKM[nk++] = m * Matrix4x4.Translate(new Vector3(.04f, .028f, .03f)) * Matrix4x4.Rotate(Quaternion.AngleAxis(-.3f * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)fc.PinZ[k][1] * Mathf.Rad2Deg, Vector3.forward));
                }
            }
            if (nm > 0) Draws.Instanced(skrBodyMMesh, 0, mat, skrMM, nm, null, ShadowCastingMode.Off, true);
            if (nf > 0) Draws.Instanced(skrBodyFMesh, 0, mat, skrFM, nf, null, ShadowCastingMode.Off, true);
            if (fc.NBody > 0) Draws.Instanced(skrLegsMesh, 0, mat, skrLM, fc.NBody, null, ShadowCastingMode.Off, true);
            if (nc > 0) Draws.Instanced(skrClawMesh, 0, mat, skrCM, nc, null, ShadowCastingMode.Off, true);
            if (nk > 0) Draws.Instanced(skrPincerMesh, 0, mat, skrKM, nk, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < fc.NPellet; k++) { var p = fc.PelletAt[k]; skrDM[k] = Matrix4x4.TRS(LandView.ToWorld(p[0], p[1], p[2]), Quaternion.identity, Vector3.one * (float)p[3]); }
            if (fc.NPellet > 0) Draws.Instanced(skrPelletMesh, 0, mat, skrDM, fc.NPellet, null, ShadowCastingMode.Off, true);
        }

        // updateJcn451's drawing (z mirrored: turned about y and x the other way, about z as it is, the parts' places on it mirrored):
        // the lily pads and flowers, the father (his body lifted and pecking, his wings lowered into a tent), the chicks (shrunk as
        // they tuck in) and every bird's two legs, swung and stretched. No shadows cast, as in the prototype
        void JacanasOnPads()
        {
            var jc = View.Jacanas;
            if (jc == null || jcnBodyMesh == null || jcnWingMesh == null || jcnChickMesh == null || jcnLegMesh == null || jcnPadMesh == null || jcnFlowerMesh == null) return;
            jc.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!jc.Shown) return;
            for (int k = 0; k < jc.NPad; k++) { var o = jc.PadAt[k]; jcnPM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up), new Vector3((float)o[4], (float)o[5], (float)o[4])); }
            if (jc.NPad > 0) Draws.Instanced(jcnPadMesh, 0, mat, jcnPM, jc.NPad, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < jc.NFlower; k++) { var o = jc.FlowerAt[k]; jcnFM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.identity, Vector3.one * (float)o[3]); }
            if (jc.NFlower > 0) Draws.Instanced(jcnFlowerMesh, 0, mat, jcnFM, jc.NFlower, null, ShadowCastingMode.Off, true);
            int nl = 0;
            for (int k = 0; k <= jc.NChick; k++)
            {
                var o = jc.BirdAt[k];
                var root = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)o[4]);
                float lift = (float)o[5];
                for (int sd = 1; sd >= -1; sd -= 2)
                    jcnLM[nl++] = root * Matrix4x4.Translate(new Vector3(0, .13f + lift, -.02f * sd)) * Matrix4x4.Rotate(Quaternion.AngleAxis(sd * (float)o[7] * Mathf.Rad2Deg, Vector3.forward)) * Matrix4x4.Scale(new Vector3(1, (.13f + lift) / .13f, 1));
                var body = root * Matrix4x4.Translate(new Vector3(0, lift, 0)) * Matrix4x4.Rotate(Quaternion.AngleAxis((float)o[6] * Mathf.Rad2Deg, Vector3.forward)) * Matrix4x4.Scale(Vector3.one * (float)o[8]);
                if (k == 0)
                {
                    Draws.One(Forge.Aloft(jcnBodyMesh, jc.WingsShown), body, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                    if (jc.WingsShown)
                    {
                        for (int w = 0; w < 2; w++)
                        {
                            int sw = w == 0 ? 1 : -1;
                            jcnWM[w] = body * Matrix4x4.Translate(new Vector3(-.01f, .19f, -.034f * sw)) * Matrix4x4.Rotate(Quaternion.AngleAxis(-sw * (float)jc.WingX * Mathf.Rad2Deg, Vector3.right));
                        }
                        Draws.Instanced(jcnWingMesh, 0, mat, jcnWM, 2, null, ShadowCastingMode.Off, true);
                    }
                }
                else jcnCM[k - 1] = body;
            }
            if (jc.NChick > 0) Draws.Instanced(jcnChickMesh, 0, mat, jcnCM, jc.NChick, null, ShadowCastingMode.Off, true);
            Draws.Instanced(jcnLegMesh, 0, mat, jcnLM, nl, null, ShadowCastingMode.Off, true);
        }

        // updateSpn452's drawing (z mirrored: turned about y and x the other way, about z as it is, the parts' places on it mirrored):
        // the fish tipped head down as it blows and bites, its two fins flicking and its tail swinging, the urchin rocking, rolling
        // over and shrinking, and the sand puffs. No shadows cast, as in the prototype
        void TriggerfishBlows()
        {
            var sp = View.Triggerfish;
            if (sp == null || spnBodyMesh == null || spnFinMesh == null || spnTailMesh == null || spnUrchinMesh == null || spnDustMesh == null) return;
            sp.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!sp.Shown) return;
            var body = YxzPose(sp.BodyAt);
            Draws.One(spnBodyMesh, body, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            for (int sd = 1; sd >= -1; sd -= 2)
                Draws.One(spnFinMesh, body * Matrix4x4.Translate(new Vector3(.01f, -.005f, -.024f * sd)) * Matrix4x4.Rotate(Quaternion.AngleAxis(-sd * (.4f + (float)sp.Fin) * Mathf.Rad2Deg, Vector3.up)), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            Draws.One(spnTailMesh, body * Matrix4x4.Translate(new Vector3(-.075f, 0, 0)) * Matrix4x4.Rotate(Quaternion.AngleAxis(-(float)sp.TailY * Mathf.Rad2Deg, Vector3.up)), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (sp.UrchinShown)
            {
                var u = sp.UrchinAt;
                var m = Matrix4x4.TRS(LandView.ToWorld(u[0], u[1], u[2]), Quaternion.AngleAxis(-(float)u[3] * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis((float)u[4] * Mathf.Rad2Deg, Vector3.forward), Vector3.one * (float)u[5]) * Matrix4x4.Translate(new Vector3(0, -.022f, 0));
                Draws.One(spnUrchinMesh, m, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            for (int k = 0; k < sp.NDust; k++) { var o = sp.DustAt[k]; spnDM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.identity, Vector3.one * (float)o[3]); }
            if (sp.NDust > 0) Draws.Instanced(spnDustMesh, 0, spnDustMat != null ? spnDustMat : mat, spnDM, sp.NDust, null, ShadowCastingMode.Off, false);
        }

        // updateAgm453's drawing (z mirrored: turned about y the other way, about z as it is): the three rocks, each lizard's body
        // (lifted, pitched and wiggling) and head (nodding), each in its own colour (the body and head meshes are pale, tinted per
        // lizard as the prototype's setColorAt), and the fly. No shadows cast, as in the prototype
        void AgamasBask()
        {
            var ag = View.Agamas;
            if (ag == null || agmRockMesh == null || agmBodyMesh == null || agmHeadMesh == null || agmFlyMesh == null) return;
            ag.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!ag.Shown) return;
            for (int k = 0; k < ag.NRock; k++)
            {
                var o = ag.RockAt[k];
                Draws.One(agmRockMesh, Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up), new Vector3((float)o[4], (float)o[5], (float)o[4])), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            var tint = mzvMat != null ? mzvMat : mat;
            for (int k = 0; k < ag.NLiz; k++)
            {
                var a = ag.LizAt[k];
                var body = Matrix4x4.TRS(LandView.ToWorld(a[0], a[1], a[2]), Quaternion.AngleAxis(-(float)a[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)a[4])
                    * Matrix4x4.Translate(new Vector3(0, (float)a[5], 0)) * Matrix4x4.Rotate(Quaternion.AngleAxis((float)a[6] * Mathf.Rad2Deg, Vector3.forward) * Quaternion.AngleAxis(-(float)a[7] * Mathf.Rad2Deg, Vector3.up));
                var bc = ag.BodyCol[k]; agmProps.Clear(); agmProps.SetVector(ColorId, new Vector4((float)bc[0], (float)bc[1], (float)bc[2], 1));
                Draws.One(agmBodyMesh, body, tint, 0, null, 0, agmProps, ShadowCastingMode.Off, true);
                var hc = ag.HeadCol[k]; agmProps.Clear(); agmProps.SetVector(ColorId, new Vector4((float)hc[0], (float)hc[1], (float)hc[2], 1));
                var head = body * Matrix4x4.Translate(new Vector3(.036f, .024f, 0)) * Matrix4x4.Rotate(Quaternion.AngleAxis((float)ag.Nod[k] * Mathf.Rad2Deg, Vector3.forward));
                Draws.One(agmHeadMesh, head, tint, 0, null, 0, agmProps, ShadowCastingMode.Off, true);
            }
            if (ag.FlyShown)
            {
                var f = ag.FlyAt;
                Draws.One(agmFlyMesh, Matrix4x4.TRS(LandView.ToWorld(f[0], f[1], f[2]), Quaternion.AngleAxis(-(float)f[3] * Mathf.Rad2Deg, Vector3.up), new Vector3((float)f[4], (float)f[5], (float)f[4])), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
        }

        // updateFtn454's drawing (z mirrored: turned about y and x the other way, about z as it is, the parts' places on it mirrored):
        // the three birds (the sitter and the feeder sitting, the others flying: banked, pitched and flapping, the diver's wings swept
        // back as it plunges), their tail streamers, the nest, the chick begging, the fish in the bill and the splash drops. No shadows
        // cast, as in the prototype
        void TropicbirdsFish()
        {
            var ft = View.Tropicbirds;
            if (ft == null || ftnBodyMesh == null || ftnWingRMesh == null || ftnWingLMesh == null || ftnTailMesh == null || ftnChickMesh == null || ftnNestMesh == null || ftnFishMesh == null || ftnDropMesh == null) return;
            ft.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!ft.Shown) return;
            for (int k = 0; k < ft.NBird; k++)
            {
                var o = ft.BirdAt[k];
                var body = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)o[4] * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis((float)o[5] * Mathf.Rad2Deg, Vector3.forward), Vector3.one * (float)o[6]);
                Draws.One(Forge.Aloft(ftnBodyMesh, ft.Flying[k]), body, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                Draws.One(ftnTailMesh, body * Matrix4x4.Translate(new Vector3(-.085f, .005f, 0)) * Matrix4x4.Rotate(Quaternion.AngleAxis((float)o[7] * Mathf.Rad2Deg, Vector3.forward)), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                if (!ft.Flying[k]) continue;
                var at = body * Matrix4x4.Translate(new Vector3(.01f, .02f, 0));
                bool fo = ft.Folded[k];
                var wr = fo ? at * Matrix4x4.Rotate(Quaternion.AngleAxis(1.25f * Mathf.Rad2Deg, Vector3.up)) : at;
                var wl = fo ? at * Matrix4x4.Rotate(Quaternion.AngleAxis(-1.25f * Mathf.Rad2Deg, Vector3.up)) : at;
                Draws.One(ftnWingRMesh, wr * Matrix4x4.Rotate(Quaternion.AngleAxis(-(float)ft.WingX[k][0] * Mathf.Rad2Deg, Vector3.right)), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                Draws.One(ftnWingLMesh, wl * Matrix4x4.Rotate(Quaternion.AngleAxis(-(float)ft.WingX[k][1] * Mathf.Rad2Deg, Vector3.right)), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            var ne = ft.NestAt;
            Draws.One(ftnNestMesh, Matrix4x4.TRS(LandView.ToWorld(ne[0], ne[1], ne[2]), Quaternion.identity, Vector3.one * (float)ne[3]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            var ch = ft.ChickAt;
            Draws.One(ftnChickMesh, Matrix4x4.TRS(LandView.ToWorld(ch[0], ch[1], ch[2]), Quaternion.AngleAxis(-(float)ch[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)ch[4]) * Matrix4x4.Rotate(Quaternion.AngleAxis((float)ch[5] * Mathf.Rad2Deg, Vector3.forward)), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (ft.FishShown)
            {
                var f = ft.FishAt;
                var fm = Matrix4x4.TRS(LandView.ToWorld(f[0], f[1], f[2]), Quaternion.AngleAxis(-(float)f[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)f[4] * Mathf.Rad2Deg, Vector3.forward), Vector3.one * (float)f[5])
                    * Matrix4x4.Translate(new Vector3(.14f, .012f, 0)) * Matrix4x4.Rotate(Quaternion.AngleAxis(-1.4f * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)f[6] * Mathf.Rad2Deg, Vector3.forward));
                Draws.One(ftnFishMesh, fm, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            for (int k = 0; k < ft.NDrop; k++) { var o = ft.DropAt[k]; ftnDM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.identity, Vector3.one * (float)o[3]); }
            if (ft.NDrop > 0) Draws.Instanced(ftnDropMesh, 0, ftnDropMat != null ? ftnDropMat : mat, ftnDM, ft.NDrop, null, ShadowCastingMode.Off, false);
        }

        // updateNkt455's drawing (z mirrored: turned about y and x the other way, about z as it is, the parts' places on it mirrored):
        // the shrub, the two males and the female (pitched while probing), and each bird's two wings (flapping, or folded back while
        // perched), tinted green for the males and olive for the female. No shadows cast, as in the prototype
        void SunbirdsSip()
        {
            var su = View.Sunbirds;
            if (su == null || nktShrubMesh == null || nktMaleMesh == null || nktFemaleMesh == null || nktWingRMesh == null || nktWingLMesh == null) return;
            su.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!su.Shown) return;
            var s = su.ShrubAt;
            Draws.One(nktShrubMesh, Matrix4x4.TRS(LandView.ToWorld(s[0], s[1], s[2]), Quaternion.AngleAxis(-(float)s[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)s[4]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            var tint = mzvMat != null ? mzvMat : mat;
            for (int q = 0; q < 3; q++)
            {
                var o = su.BirdAt[q];
                var body = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)o[4] * Mathf.Rad2Deg, Vector3.forward), Vector3.one * (float)o[5]);
                Draws.One(q < 2 ? nktMaleMesh : nktFemaleMesh, body, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                var w = su.WingAt[q]; var wc = Lin(Sunbirds.WING[q < 2 ? 0 : 1]);
                nktProps.Clear(); nktProps.SetVector(ColorId, new Vector4(wc.r, wc.g, wc.b, 1));
                var wr = body * Matrix4x4.Translate(new Vector3(.004f, .01f, -.012f)) * Matrix4x4.Rotate(Quaternion.AngleAxis(-(float)w[0] * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis(-(float)w[1] * Mathf.Rad2Deg, Vector3.up));
                var wl = body * Matrix4x4.Translate(new Vector3(.004f, .01f, .012f)) * Matrix4x4.Rotate(Quaternion.AngleAxis(-(float)w[2] * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis(-(float)w[3] * Mathf.Rad2Deg, Vector3.up));
                Draws.One(nktWingRMesh, wr, tint, 0, null, 0, nktProps, ShadowCastingMode.Off, true);
                Draws.One(nktWingLMesh, wl, tint, 0, null, 0, nktProps, ShadowCastingMode.Off, true);
            }
        }

        // updateChs456's drawing (z mirrored: turned about y the other way, about z as it is): the grouper while it is here, its lower
        // jaw opening on it, and the two wrasses (wagging, and bobbing while they dance). No shadows cast, as in the prototype
        void CleanerStationVisit()
        {
            var cs = View.CleanerStation;
            if (cs == null || chsGrouperMesh == null || chsJawMesh == null || chsWrasseMesh == null) return;
            cs.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!cs.Shown) return;
            if (cs.GrouperShown)
            {
                var body = YxzPose(cs.GrouperAt);
                Draws.One(chsGrouperMesh, body, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                Draws.One(chsJawMesh, body * Matrix4x4.Translate(new Vector3(.068f, -.018f, 0)) * Matrix4x4.Rotate(Quaternion.AngleAxis((float)cs.JawZ * Mathf.Rad2Deg, Vector3.forward)), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            for (int q = 0; q < cs.NWrasse; q++) Draws.One(chsWrasseMesh, YxzPose(cs.WrasseAt[q]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // updateDkb457's drawing (z mirrored: turned about x and y the other way, about z as it is, the parts' places on it mirrored):
        // the body (Euler XYZ: shaking, head down while digging, swaying while walking), the quills on it raised and fanned, the
        // burrow, the jackal with its four trotting legs, the dirt puffs and the dropped quills. No shadows cast, as in the prototype
        void PorcupineRattles()
        {
            var dk = View.Porcupine;
            if (dk == null || dkbBodyMesh == null || dkbQuillsMesh == null || dkbBurrowMesh == null || dkbJackalMesh == null || dkbLegMesh == null || dkbDustMesh == null) return;
            dk.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!dk.Shown) return;
            var o = dk.BodyAt;
            var body = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis(-(float)o[4] * Mathf.Rad2Deg, Vector3.up)
                * Quaternion.AngleAxis((float)o[5] * Mathf.Rad2Deg, Vector3.forward), Vector3.one * (float)o[6]);
            Draws.One(dkbBodyMesh, body, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            float R = (float)dk.Raise;
            var quills = body * Matrix4x4.Translate(new Vector3(.05f, .1f, 0)) * Matrix4x4.Rotate(Quaternion.AngleAxis(-(float)dk.QuillX * Mathf.Rad2Deg, Vector3.right))
                * Matrix4x4.Scale(new Vector3(1 + .25f * R, 1 + 1.3f * R, 1 + .9f * R)) * Matrix4x4.Translate(new Vector3(-.05f, -.1f, 0));
            Draws.One(dkbQuillsMesh, quills, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            var n = dk.BurrowAt;
            Draws.One(dkbBurrowMesh, Matrix4x4.TRS(LandView.ToWorld(n[0], n[1], n[2]), Quaternion.AngleAxis(-(float)n[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)n[4]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (dk.JackalShown)
            {
                var j = YxzPose(dk.JackalAt);
                Draws.One(dkbJackalMesh, j, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                foreach (var l in Porcupine.LEGS)
                    Draws.One(dkbLegMesh, j * Matrix4x4.Translate(new Vector3((float)l[0], .15f, -(float)l[1])) * Matrix4x4.Rotate(Quaternion.AngleAxis(.45f * (float)(dk.Gait * l[2]) * Mathf.Rad2Deg, Vector3.forward)), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            for (int k = 0; k < dk.NDust; k++)
            {
                var p = dk.DustAt[k];
                Draws.One(dkbDustMesh, Matrix4x4.TRS(LandView.ToWorld(p[0], p[1], p[2]), Quaternion.AngleAxis(-(float)p[3] * Mathf.Rad2Deg, Vector3.up), new Vector3((float)p[4], (float)p[5], (float)p[6])), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
        }

        // updateKon458's drawing (z mirrored: turned about y the other way, about z as it is, the parts' places on it mirrored): the
        // swaying seagrass blades, the two seahorses tinted per instance (dull to bright with the glow), their fluttering fins and
        // the drifting fry. No shadows cast, as in the prototype
        void SeahorsesDance()
        {
            var ks = View.Seahorses;
            if (ks == null || konBodyMesh == null || konFinMesh == null || konBladeMesh == null || konFryMesh == null) return;
            ks.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!ks.Shown) return;
            for (int k = 0; k < ks.G.Count && k < Seahorses.NG; k++)
            {
                var o = ks.BladeAt[k];
                Draws.One(konBladeMesh, Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)o[4] * Mathf.Rad2Deg, Vector3.forward),
                    new Vector3((float)o[5], (float)o[6], (float)o[7])), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            var tint = mzvMat != null ? mzvMat : mat;
            for (int q = 0; q < 2; q++)
            {
                var body = YxzPose(ks.HorseAt[q]); var c = ks.HorseCol[q];
                konProps.Clear(); konProps.SetVector(ColorId, new Vector4((float)c[0], (float)c[1], (float)c[2], 1));
                Draws.One(konBodyMesh, body, tint, 0, null, 0, konProps, ShadowCastingMode.Off, true);
                Draws.One(konFinMesh, body * Matrix4x4.Translate(new Vector3(-.024f, .058f, 0)) * Matrix4x4.Rotate(Quaternion.AngleAxis(-(float)ks.FinY[q] * Mathf.Rad2Deg, Vector3.up)), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            for (int k = 0; k < ks.NFry; k++)
            {
                var o = ks.FryAt[k]; float f = (float)o[3];
                Draws.One(konFryMesh, Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.identity, new Vector3(f, f * 1.6f, f)), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
        }

        // updatePgl459's drawing (z mirrored: turned about x and y the other way, about z as it is, the roll's axis mirrored, the
        // parts' places on it mirrored): the pangolin upright (Euler XYZ) with its tongue, or curled into the rolling ball, the
        // termite mound, the honey badger with its four legs and the termites. No shadows cast, as in the prototype
        void PangolinCurls()
        {
            var pg = View.Pangolin;
            if (pg == null || pglBodyMesh == null || pglBallMesh == null || pglTongueMesh == null || pglMoundMesh == null || pglTermiteMesh == null || pglBadgerMesh == null || pglLegMesh == null) return;
            pg.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!pg.Shown) return;
            if (pg.BodyShown)
            {
                var o = pg.BodyAt;
                var body = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis(-(float)o[4] * Mathf.Rad2Deg, Vector3.up)
                    * Quaternion.AngleAxis((float)o[5] * Mathf.Rad2Deg, Vector3.forward), Vector3.one * (float)o[6]);
                Draws.One(pglBodyMesh, body, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                if (pg.TongueShown) Draws.One(pglTongueMesh, body * Matrix4x4.Translate(new Vector3(.245f, .06f, 0)) * Matrix4x4.Scale(new Vector3((float)pg.Lick, 1, 1)), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            if (pg.BallShown)
            {
                var o = pg.BallAt;
                var axis = new Vector3(Mathf.Sin((float)o[3]), 0, Mathf.Cos((float)o[3]));
                var rot = Quaternion.AngleAxis(-(float)o[4] * Mathf.Rad2Deg, axis) * Quaternion.AngleAxis(-(float)o[5] * Mathf.Rad2Deg, Vector3.up);
                Draws.One(pglBallMesh, Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), rot, Vector3.one * (float)o[6]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            var m = pg.MoundAt;
            Draws.One(pglMoundMesh, Matrix4x4.TRS(LandView.ToWorld(m[0], m[1], m[2]), Quaternion.AngleAxis(-(float)m[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)m[4]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (pg.BadgerShown)
            {
                var j = YxzPose(pg.BadgerAt);
                Draws.One(pglBadgerMesh, j, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                for (int k = 0; k < 4; k++)
                {
                    var l = Pangolin.LEGS[k];
                    Draws.One(pglLegMesh, j * Matrix4x4.Translate(new Vector3((float)l[0], .09f, -(float)l[1])) * Matrix4x4.Rotate(Quaternion.AngleAxis((float)pg.LegZ[k] * Mathf.Rad2Deg, Vector3.forward)), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                }
            }
            for (int k = 0; k < pg.NTer; k++)
            {
                var o = pg.TerAt[k]; float f = (float)o[3];
                Draws.One(pglTermiteMesh, Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.identity, new Vector3(f, f * .7f, f)), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
        }

        // updateTrd460's drawing (z mirrored: turned about x and y the other way): the two valves opening about their hinge, the
        // swelling mantle, the butterflyfish and the bubbles. No shadows cast, as in the prototype
        void GiantClamSnaps()
        {
            var gc = View.GiantClam;
            if (gc == null || trdValveMesh == null || trdMantleMesh == null || trdFishMesh == null || trdBubbleMesh == null) return;
            gc.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!gc.Shown) return;
            var hinge = Matrix4x4.Rotate(Quaternion.AngleAxis(-(float)gc.ValveX * Mathf.Rad2Deg, Vector3.right));
            for (int q = 0; q < 2; q++)
            {
                var m = Matrix4x4.TRS(LandView.ToWorld(gc.X, gc.ValveY, gc.Z), Quaternion.AngleAxis(-(float)(gc.Ry + q * System.Math.PI) * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)gc.S) * hinge;
                Draws.One(trdValveMesh, m, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            if (gc.MantleShown)
            {
                var o = gc.MantleAt;
                Draws.One(trdMantleMesh, Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up), new Vector3((float)o[4], (float)o[5], (float)o[6])), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            if (gc.FishShown)
            {
                var o = gc.FishAt;
                Draws.One(trdFishMesh, Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)o[4]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            for (int k = 0; k < gc.NJet; k++)
            {
                var o = gc.JetAt[k];
                Draws.One(trdBubbleMesh, Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.identity, Vector3.one * (float)o[3]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
        }

        // updateLeo461's drawing (z mirrored: turned about x and y the other way, about z as it is, the parts' places on it mirrored):
        // the acacia, the leopard's body breathing in y, its four legs, its tail and its jaw. No shadows cast, as in the prototype
        void LeopardLies()
        {
            var lo = View.Leopard;
            if (lo == null || leoBodyMesh == null || leoLegMesh == null || leoTailMesh == null || leoJawMesh == null || leoTreeMesh == null) return;
            lo.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!lo.Shown) return;
            var n = lo.TreeAt;
            Draws.One(leoTreeMesh, Matrix4x4.TRS(LandView.ToWorld(n[0], n[1], n[2]), Quaternion.AngleAxis(-(float)n[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)n[4]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            var o = lo.BodyAt;
            var body = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis(-(float)o[4] * Mathf.Rad2Deg, Vector3.up)
                * Quaternion.AngleAxis((float)o[5] * Mathf.Rad2Deg, Vector3.forward), new Vector3((float)o[6], (float)o[7], (float)o[6]));
            Draws.One(leoBodyMesh, body, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            for (int q = 0; q < 4; q++)
            {
                var l = Leopard.LEGS[q];
                Draws.One(leoLegMesh, body * Matrix4x4.Translate(new Vector3((float)l[0], .06f, -(float)l[1])) * Matrix4x4.Rotate(Quaternion.AngleAxis(-(float)lo.LegX[q] * Mathf.Rad2Deg, Vector3.right)
                    * Quaternion.AngleAxis((float)lo.LegZ[q] * Mathf.Rad2Deg, Vector3.forward)), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            Draws.One(leoTailMesh, body * Matrix4x4.Translate(new Vector3(-.15f, .08f, 0)) * Matrix4x4.Rotate(Quaternion.AngleAxis(-(float)lo.TailX * Mathf.Rad2Deg, Vector3.right)
                * Quaternion.AngleAxis((float)lo.TailZ * Mathf.Rad2Deg, Vector3.forward)), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            Draws.One(leoJawMesh, body * Matrix4x4.Translate(new Vector3(.15f, .07f, 0)) * Matrix4x4.Rotate(Quaternion.AngleAxis((float)lo.JawZ * Mathf.Rad2Deg, Vector3.forward)), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // updateBrc462's drawing (z mirrored: turned about y the other way): the milling barracudas and the sardines' ball. No shadows
        // cast, as in the prototype
        void BarracudasStrike()
        {
            var bc = View.Barracudas;
            if (bc == null || brcFishMesh == null || brcSardineMesh == null) return;
            bc.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!bc.Shown) return;
            for (int k = 0; k < bc.NFish; k++)
            {
                var o = bc.FishAt[k];
                Draws.One(brcFishMesh, Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)o[4]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            for (int k = 0; k < bc.NSard; k++)
            {
                var o = bc.SardAt[k];
                Draws.One(brcSardineMesh, Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)o[4]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
        }

        // updateCpl463's drawing (z mirrored: turned about x and y the other way, about z as it is): the heron, its neck and head, the
        // fish in its bill, the wing canopy and the ripples. No shadows cast, as in the prototype
        void HeronSpreadsWings()
        {
            var cp = View.BlackHeron;
            if (cp == null || cplBodyMesh == null || cplHeadMesh == null || cplCanopyMesh == null || cplFishMesh == null || cplRippleMesh == null) return;
            cp.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!cp.Shown) return;
            var o = cp.BodyAt;
            var body = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis(-(float)o[4] * Mathf.Rad2Deg, Vector3.up)
                * Quaternion.AngleAxis((float)o[5] * Mathf.Rad2Deg, Vector3.forward), Vector3.one * (float)o[6]);
            Draws.One(cplBodyMesh, body, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            var head = body * Matrix4x4.Translate(new Vector3(.06f, .28f, 0)) * Matrix4x4.Rotate(Quaternion.AngleAxis((float)cp.HeadZ * Mathf.Rad2Deg, Vector3.forward));
            Draws.One(cplHeadMesh, head, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (cp.FishShown)
                Draws.One(cplFishMesh, head * Matrix4x4.Translate(new Vector3(.115f, .118f, 0)) * Matrix4x4.Rotate(Quaternion.AngleAxis(-1.571f * Mathf.Rad2Deg, Vector3.up)) * Matrix4x4.Scale(Vector3.one * (float)cp.FishS),
                    mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (cp.CanopyShown)
            {
                var c = cp.CanopyAt;
                Draws.One(cplCanopyMesh, body * Matrix4x4.Translate(new Vector3((float)c[0], (float)c[1], 0)) * Matrix4x4.Scale(new Vector3((float)c[2], (float)c[3], (float)c[2])), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            for (int k = 0; k < cp.NRip; k++)
            {
                var r = cp.RipAt[k];
                Draws.One(cplRippleMesh, Matrix4x4.TRS(LandView.ToWorld(r[0], r[1], r[2]), Quaternion.identity, Vector3.one * (float)r[3]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
        }

        // updatePlh464's drawing (z mirrored: turned about y the other way, about z as it is): the rocks, the 16 banded segments tinted
        // per instance (black and pale blue), the head and the flicking tongue. No shadows cast, as in the prototype
        void KraitBasks()
        {
            var kt = View.SeaKrait;
            if (kt == null || plhSegMesh == null || plhHeadMesh == null || plhTongueMesh == null || plhRocksMesh == null) return;
            kt.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!kt.Shown) return;
            var k = kt.RockAt;
            Draws.One(plhRocksMesh, Matrix4x4.TRS(LandView.ToWorld(k[0], k[1], k[2]), Quaternion.AngleAxis(-(float)k[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)k[4]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (!kt.BodyShown) return;
            var tint = mzvMat != null ? mzvMat : mat;
            for (int q = 0; q < SeaKrait.N; q++)
            {
                var o = kt.SegAt[q]; var c = Lin(SeaKrait.BANDS[q % 2]);
                plhProps.Clear(); plhProps.SetVector(ColorId, new Vector4(c.r, c.g, c.b, 1));
                Draws.One(plhSegMesh, Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)o[4] * Mathf.Rad2Deg, Vector3.forward),
                    new Vector3((float)o[5], (float)o[6], (float)o[7])), tint, 0, null, 0, plhProps, ShadowCastingMode.Off, true);
            }
            var h = kt.HeadAt;
            var head = Matrix4x4.TRS(LandView.ToWorld(h[0], h[1], h[2]), Quaternion.AngleAxis(-(float)h[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)h[4] * Mathf.Rad2Deg, Vector3.forward), Vector3.one * (float)h[5]);
            Draws.One(plhHeadMesh, head, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (kt.TongueShown)
                Draws.One(plhTongueMesh, head * Matrix4x4.Translate(new Vector3(.03f, -.004f, 0)) * Matrix4x4.Scale(new Vector3((float)kt.TongueX, 1, 1)), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // updateGlg465's drawing (z mirrored: turned about y and x the other way, about z as it is): the hollow on tree A; out of it the
        // body and its eyes (unlit, dim brown to glowing orange as the evening grows) clinging or leaping; the moths. No shadows cast
        void GalagoLeaps()
        {
            var gg = View.Galago;
            if (gg == null || glgBodyMesh == null || glgEyeMesh == null || glgHollowMesh == null || glgMothMesh == null) return;
            gg.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!gg.Shown) return;
            var n = gg.HollowAt;
            Draws.One(glgHollowMesh, Matrix4x4.TRS(LandView.ToWorld(n[0], n[1], n[2]), Quaternion.AngleAxis(-(float)n[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)n[4]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (gg.BodyShown)
            {
                var o = gg.BodyAt;
                var body = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[4] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)o[5] * Mathf.Rad2Deg, Vector3.forward)
                    * Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.right), Vector3.one * (float)o[6]);
                Draws.One(glgBodyMesh, body, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                glgProps.Clear(); glgProps.SetVector(ColorId, new Vector4((float)gg.EyeCol[0], (float)gg.EyeCol[1], (float)gg.EyeCol[2], 1));
                Draws.One(glgEyeMesh, body, glgEyeMat != null ? glgEyeMat : mat, 0, null, 0, glgEyeMat != null ? glgProps : null, ShadowCastingMode.Off, false);
            }
            for (int k = 0; k < gg.NMoth; k++)
            {
                var m = gg.MothAt[k];
                Quaternion mx = Quaternion.AngleAxis(-(float)m[3] * Mathf.Rad2Deg, Vector3.right), my = Quaternion.AngleAxis(-(float)m[4] * Mathf.Rad2Deg, Vector3.up);
                Draws.One(glgMothMesh, Matrix4x4.TRS(LandView.ToWorld(m[0], m[1], m[2]), m[6] > 0 ? my * mx : mx * my,
                    Vector3.one * (float)m[5]), glgMothMat != null ? glgMothMat : mat, 0, null, 0, null, ShadowCastingMode.Off, false);
            }
        }

        // updateSqd466's drawing (z mirrored: turned about y the other way, about z as it is): the five squid tinted each (pink-brown
        // pulses, white flashes), the jack, the ink puffs (dark, see-through). No shadows cast
        void SquidInk()
        {
            var sq = View.Squid;
            if (sq == null || sqdBodyMesh == null || sqdJackMesh == null || sqdInkMesh == null) return;
            sq.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!sq.Shown) return;
            var tint = mzvMat != null ? mzvMat : mat;
            for (int k = 0; k < sq.NSq; k++)
            {
                var o = sq.SqAt[k]; var c = sq.SqCol[k];
                sqdProps.Clear(); sqdProps.SetVector(ColorId, new Vector4((float)c[0], (float)c[1], (float)c[2], 1));
                Draws.One(sqdBodyMesh, Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)o[4] * Mathf.Rad2Deg, Vector3.forward),
                    new Vector3((float)o[5], (float)o[6], (float)o[7])), tint, 0, null, 0, sqdProps, ShadowCastingMode.Off, true);
            }
            if (sq.JackShown)
            {
                var j = sq.JackAt;
                Draws.One(sqdJackMesh, Matrix4x4.TRS(LandView.ToWorld(j[0], j[1], j[2]), Quaternion.AngleAxis(-(float)j[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)j[4]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            for (int k = 0; k < sq.NInk; k++)
            {
                var i = sq.InkAt[k];
                Draws.One(sqdInkMesh, Matrix4x4.TRS(LandView.ToWorld(i[0], i[1], i[2]), Quaternion.AngleAxis(-(float)i[3] * Mathf.Rad2Deg, Vector3.up), new Vector3((float)i[4], (float)i[5], (float)i[6])),
                    sqdInkMat != null ? sqdInkMat : mat, 0, null, 0, null, ShadowCastingMode.Off, false);
            }
        }

        // updateDmn467's drawing (z mirrored: turned about y and x the other way, about z as it is): the rock pile, the hyraxes basking,
        // running, peeking and climbing back, the eagle circling over them. No shadows cast, as in the prototype
        void HyraxesHide()
        {
            var hx = View.Hyraxes;
            if (hx == null || dmnBodyMesh == null || dmnRocksMesh == null || dmnEagleMesh == null) return;
            hx.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!hx.Shown) return;
            var k0 = hx.RockAt;
            Draws.One(dmnRocksMesh, Matrix4x4.TRS(LandView.ToWorld(k0[0], k0[1], k0[2]), Quaternion.identity, Vector3.one * (float)k0[3]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < hx.NBody; k++)
            {
                var o = hx.BodyAt[k];
                Draws.One(dmnBodyMesh, Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)o[4] * Mathf.Rad2Deg, Vector3.forward),
                    new Vector3((float)o[5], (float)o[6], (float)o[7])), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            if (hx.EagleShown)
            {
                var g = hx.EagleAt;
                Draws.One(dmnEagleMesh, Matrix4x4.TRS(LandView.ToWorld(g[0], g[1], g[2]), Quaternion.AngleAxis(-(float)g[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)g[4] * Mathf.Rad2Deg, Vector3.right),
                    Vector3.one * (float)g[5]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
        }

        // updateVrt468's drawing (z mirrored: turned about y and x the other way, about z as it is): the four dolphins rolling and
        // spinning, the splash rings (see-through), the drops (unlit). No shadows cast
        void DolphinsSpin()
        {
            var vd = View.SpinnerDolphins;
            if (vd == null || vrtBodyMesh == null || vrtRingMesh == null || vrtDropMesh == null) return;
            vd.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!vd.Shown) return;
            for (int k = 0; k < vd.NBody; k++)
            {
                var o = vd.BodyAt[k];
                Draws.One(vrtBodyMesh, Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[4] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)o[5] * Mathf.Rad2Deg, Vector3.forward)
                    * Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.right), Vector3.one * (float)o[6]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            for (int k = 0; k < vd.NRing; k++)
            {
                var r = vd.RingAt[k];
                Draws.One(vrtRingMesh, Matrix4x4.TRS(LandView.ToWorld(r[0], r[1], r[2]), Quaternion.identity, new Vector3((float)r[3], (float)r[4], (float)r[5])), vrtRingMat != null ? vrtRingMat : mat, 0, null, 0, null, ShadowCastingMode.Off, false);
            }
            for (int k = 0; k < vd.NDrop; k++)
            {
                var p = vd.DropAt[k];
                Draws.One(vrtDropMesh, Matrix4x4.TRS(LandView.ToWorld(p[0], p[1], p[2]), Quaternion.identity, Vector3.one * (float)p[3]), vrtDropMat != null ? vrtDropMat : mat, 0, null, 0, null, ShadowCastingMode.Off, false);
            }
        }

        // updateOkp469's drawing (z mirrored: turned about y the other way, about z as it is, the parts' places on it mirrored): the
        // body; on it the four legs swung, the neck and head turned and raised, the tongue stretched; the falling leaves (Euler YZX once
        // the head has been drawn, as the prototype's shared okpEu). No shadows cast
        void OkapiBrowses()
        {
            var ok = View.Okapi;
            if (ok == null || okpBodyMesh == null || okpLegMesh == null || okpHeadMesh == null || okpTongueMesh == null || okpLeafMesh == null) return;
            ok.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (ok.BodyShown)
            {
                var o = ok.BodyAt;
                var body = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)o[4]);
                Draws.One(okpBodyMesh, body, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                for (int k = 0; k < 4; k++)
                {
                    var g = Okapi.LEGS[k];
                    Draws.One(okpLegMesh, body * Matrix4x4.TRS(new Vector3((float)g[0], .32f, -(float)g[1]), Quaternion.AngleAxis((float)ok.LegSw[k] * Mathf.Rad2Deg, Vector3.forward), Vector3.one),
                        mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                }
                var head = body * Matrix4x4.TRS(new Vector3(.2f, .44f, 0), Quaternion.AngleAxis(-(float)ok.HeadY * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)ok.HeadZ * Mathf.Rad2Deg, Vector3.forward), Vector3.one);
                Draws.One(okpHeadMesh, head, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                if (ok.TongueShown)
                    Draws.One(okpTongueMesh, head * Matrix4x4.TRS(new Vector3(.3f, .235f, 0), Quaternion.AngleAxis(-1.1f * Mathf.Rad2Deg, Vector3.forward), new Vector3(1, (float)ok.TongueE, 1)),
                        mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            for (int k = 0; k < ok.NLeaf; k++)
            {
                var f = ok.LeafAt[k];
                Quaternion fx = Quaternion.AngleAxis(-(float)f[3] * Mathf.Rad2Deg, Vector3.right), fy = Quaternion.AngleAxis(-(float)f[4] * Mathf.Rad2Deg, Vector3.up);
                Draws.One(okpLeafMesh, Matrix4x4.TRS(LandView.ToWorld(f[0], f[1], f[2]), f[6] > 0 ? fy * fx : fx * fy, Vector3.one * (float)f[5]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
        }

        // updateHtc470's drawing (z mirrored: turned about y the other way, about z as it is): the mound over the nest (flattened once
        // it has hatched, shaking while it stirs), the dimple after a hatch, the hatchlings, their tracks. No shadows cast
        void HatchlingsRun()
        {
            var ht = View.Hatchlings;
            if (ht == null || htcBodyMesh == null || htcNestMesh == null || htcDimpleMesh == null || htcTrackMesh == null) return;
            ht.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!ht.Shown) return;
            var n = ht.NestAt;
            Draws.One(htcNestMesh, Matrix4x4.TRS(LandView.ToWorld(n[0], n[1], n[2]), Quaternion.AngleAxis(-(float)n[3] * Mathf.Rad2Deg, Vector3.up), new Vector3((float)n[4], (float)n[5], (float)n[4])),
                mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (ht.DimpleShown)
            {
                var o = ht.DimpleAt;
                Draws.One(htcDimpleMesh, Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.identity, Vector3.one * (float)o[3]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            for (int k = 0; k < ht.NBody; k++)
            {
                var b = ht.BodyAt[k];
                Draws.One(htcBodyMesh, Matrix4x4.TRS(LandView.ToWorld(b[0], b[1], b[2]), Quaternion.AngleAxis(-(float)b[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)b[4] * Mathf.Rad2Deg, Vector3.forward),
                    Vector3.one * (float)b[5]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            for (int k = 0; k < ht.NTrack; k++)
            {
                var r = ht.TrackAt[k];
                Draws.One(htcTrackMesh, Matrix4x4.TRS(LandView.ToWorld(r[0], r[1], r[2]), Quaternion.identity, new Vector3((float)r[3], 1, (float)r[3])), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
        }

        // updateTrk471's drawing (z mirrored: turned about y and x the other way, about z as it is): the two turacos, the crest up as
        // they call; their wings, open in a hop or a flight. No shadows cast
        void TuracosHop()
        {
            var tu = View.Turacos;
            if (tu == null || trkBodyMesh == null || trkWingMesh == null) return;
            tu.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!tu.Shown) return;
            for (int k = 0; k < tu.NBody; k++)
            {
                var o = tu.BodyAt[k];
                trkBodies[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)o[4] * Mathf.Rad2Deg, Vector3.forward), Vector3.one * (float)o[5]);
                bool up = false; for (int w = 0; w < tu.NWing; w++) up |= (int)tu.WingAt[w][0] == k; Draws.One(Forge.Aloft(trkBodyMesh, up), trkBodies[k], mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            for (int k = 0; k < tu.NWing; k++)
            {
                var w = tu.WingAt[k];
                Draws.One(trkWingMesh, trkBodies[(int)w[0]] * Matrix4x4.TRS(new Vector3(-.01f, .07f, 0), Quaternion.AngleAxis(-(float)w[1] * Mathf.Rad2Deg, Vector3.right), new Vector3(1, 1, (float)w[2])),
                    mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
        }
        readonly Matrix4x4[] trkBodies = new Matrix4x4[2];
        readonly Matrix4x4[] ghcHM = new Matrix4x4[GhostCrabs.NC], ghcBM = new Matrix4x4[GhostCrabs.NC], ghcSM = new Matrix4x4[GhostCrabs.NS];   // step U357: the ghost crabs
        readonly Matrix4x4[] oryDM = new Matrix4x4[Aardvark.ND];   // step U358: the aardvark's dirt
        readonly Matrix4x4[] srvGM = new Matrix4x4[Serval.NT];   // step U360: the serval's tall grass
        readonly Matrix4x4[] tngFM = new Matrix4x4[YellowTangs.NF];   // step U361: the yellow tangs
        Material knrBMat, knrSMat; readonly Matrix4x4[] knrBM = new Matrix4x4[CoralSpawning.BN], knrSM = new Matrix4x4[CoralSpawning.SN];   // step U363: the coral bundles and slick
        readonly Vector4[] knrBC = new Vector4[CoralSpawning.BN], knrSC = new Vector4[CoralSpawning.SN]; MaterialPropertyBlock knrBProps, knrSProps;

        // updateMol472's drawing (z mirrored: turned about y and x the other way, about z as it is): the sunfish on its side (or
        // upright going down), the gull and its wings while it is here, the splash rings (see-through). No shadows cast
        void SunfishBasks()
        {
            var mf = View.Sunfish;
            if (mf == null || molBodyMesh == null || molGullMesh == null || molWingMesh == null || molRingMesh == null) return;
            mf.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!mf.Shown) return;
            if (mf.BodyShown)
            {
                var o = mf.BodyAt;
                Draws.One(molBodyMesh, Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[4] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.right)
                    * Quaternion.AngleAxis((float)o[5] * Mathf.Rad2Deg, Vector3.forward), Vector3.one * (float)o[6]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            if (mf.GullShown)
            {
                var g = mf.GullAt;
                var gull = Matrix4x4.TRS(LandView.ToWorld(g[0], g[1], g[2]), Quaternion.AngleAxis(-(float)g[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)g[4] * Mathf.Rad2Deg, Vector3.forward), Vector3.one * (float)g[5]);
                Draws.One(molGullMesh, gull, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                for (int k = 0; k < 2; k++)
                {
                    var w = mf.WingAt[k];
                    Draws.One(molWingMesh, gull * Matrix4x4.TRS(new Vector3(-.01f, .06f, 0), Quaternion.AngleAxis(-(float)w[0] * Mathf.Rad2Deg, Vector3.right), new Vector3(1, 1, (float)w[1])),
                        mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                }
            }
            for (int k = 0; k < mf.NRing; k++)
            {
                var r = mf.RingAt[k];
                Draws.One(molRingMesh, Matrix4x4.TRS(LandView.ToWorld(r[0], r[1], r[2]), Quaternion.identity, new Vector3((float)r[3], (float)r[4], (float)r[3])), molRingMat != null ? molRingMat : mat, 0, null, 0, null, ShadowCastingMode.Off, false);
            }
        }

        // updateKlb473's drawing (z mirrored: turned about y the other way, about z as it is): the three colobus, stretched as they
        // leap; a sitting one's tail hangs upright from its back, swinging, a leaping one's streams out behind. No shadows cast
        void ColobusLeap()
        {
            var kb = View.Colobus;
            if (kb == null || klbBodyMesh == null || klbTailMesh == null) return;
            kb.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!kb.Shown) return;
            for (int k = 0; k < kb.NBody; k++)
            {
                var o = kb.BodyAt[k]; var tl = kb.TailAt[k];
                var body = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)o[4] * Mathf.Rad2Deg, Vector3.forward),
                    new Vector3((float)o[5], (float)o[6], (float)o[7]));
                Draws.One(klbBodyMesh, body, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                var swing = Quaternion.AngleAxis((float)tl[1] * Mathf.Rad2Deg, Vector3.forward);
                var tail = tl[0] > 0 ? body * Matrix4x4.TRS(new Vector3(-.04f, .03f, 0), swing, Vector3.one)
                    : Matrix4x4.TRS(body.MultiplyPoint3x4(new Vector3(-.04f, .03f, 0)), swing, Vector3.one * (float)o[5]);
                Draws.One(klbTailMesh, tail, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
        }

        // updateTun474's drawing (z mirrored: turned about y the other way, about z as it is): the tuna circling and leaping, the
        // baitfish in their arcs, the splash rings (see-through) and drops (unlit). No shadows cast
        void TunaBoil()
        {
            var tn = View.Tuna;
            if (tn == null || tunBodyMesh == null || tunBaitMesh == null || tunRingMesh == null || tunDropMesh == null) return;
            tn.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!tn.Shown) return;
            for (int k = 0; k < tn.NFish; k++)
            {
                var o = tn.FishAt[k];
                Draws.One(tunBodyMesh, Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)o[4] * Mathf.Rad2Deg, Vector3.forward),
                    Vector3.one * (float)o[5]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            for (int k = 0; k < tn.NBait; k++)
            {
                var o = tn.BaitAt[k];
                Draws.One(tunBaitMesh, Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)o[4] * Mathf.Rad2Deg, Vector3.forward),
                    Vector3.one * (float)o[5]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            for (int k = 0; k < tn.NRing; k++)
            {
                var r = tn.RingAt[k];
                Draws.One(tunRingMesh, Matrix4x4.TRS(LandView.ToWorld(r[0], r[1], r[2]), Quaternion.identity, new Vector3((float)r[3], (float)r[4], (float)r[3])), tunRingMat != null ? tunRingMat : mat, 0, null, 0, null, ShadowCastingMode.Off, false);
            }
            for (int k = 0; k < tn.NDrop; k++)
            {
                var p = tn.DropAt[k];
                Draws.One(tunDropMesh, Matrix4x4.TRS(LandView.ToWorld(p[0], p[1], p[2]), Quaternion.identity, Vector3.one * (float)p[3]), tunDropMat != null ? tunDropMat : mat, 0, null, 0, null, ShadowCastingMode.Off, false);
            }
        }

        // updateKlp475's drawing (z mirrored: turned about y the other way, about z as it is): the three tall rocks, each turned
        // about y; the two klipspringers stretched as they hop, the male's horns on him. No shadows cast
        void KlipspringersHop()
        {
            var kl = View.Klipspringers;
            if (kl == null || klpRockMesh == null || klpBodyMesh == null || klpHornsMesh == null) return;
            kl.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!kl.Shown) return;
            for (int k = 0; k < kl.NRock; k++)
            {
                var o = kl.RockAt[k];
                Draws.One(klpRockMesh, Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up), new Vector3((float)o[4], (float)o[5], (float)o[4])),
                    mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            for (int k = 0; k < kl.NBody; k++)
            {
                var o = kl.BodyAt[k];
                var body = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)o[4] * Mathf.Rad2Deg, Vector3.forward),
                    new Vector3((float)o[5], (float)o[6], (float)o[7]));
                Draws.One(klpBodyMesh, body, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                if (k == 0 && kl.NHorn > 0) Draws.One(klpHornsMesh, body, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
        }

        // updateBrv476's drawing (z mirrored: turned about y and x the other way, about z as it is): the seven shearwaters rolled and
        // pitched, each with its two long wings flapped about x and swept back about y; the splash rings (see-through) and drops
        // (unlit). No shadows cast
        void ShearwatersSkim()
        {
            var bw = View.Shearwaters;
            if (bw == null || brvBodyMesh == null || brvWingMesh == null || brvRingMesh == null || brvDropMesh == null) return;
            bw.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!bw.Shown) return;
            for (int k = 0; k < bw.NBody; k++)
            {
                var o = bw.BodyAt[k];
                var body = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)o[4] * Mathf.Rad2Deg, Vector3.forward)
                    * Quaternion.AngleAxis(-(float)o[5] * Mathf.Rad2Deg, Vector3.right), Vector3.one * (float)o[6]);
                Draws.One(brvBodyMesh, body, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                for (int sd = 0; sd < 2; sd++)
                {
                    var w = bw.WingAt[k * 2 + sd];
                    Draws.One(brvWingMesh, body * Matrix4x4.TRS(new Vector3(-.005f, .012f, 0), Quaternion.AngleAxis(-(float)w[0] * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis(-(float)w[1] * Mathf.Rad2Deg, Vector3.up),
                        new Vector3(1, 1, (float)w[2])), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                }
            }
            for (int k = 0; k < bw.NRing; k++)
            {
                var r = bw.RingAt[k];
                Draws.One(brvRingMesh, Matrix4x4.TRS(LandView.ToWorld(r[0], r[1], r[2]), Quaternion.identity, new Vector3((float)r[3], (float)r[4], (float)r[3])), brvRingMat != null ? brvRingMat : mat, 0, null, 0, null, ShadowCastingMode.Off, false);
            }
            for (int k = 0; k < bw.NDrop; k++)
            {
                var p = bw.DropAt[k];
                Draws.One(brvDropMesh, Matrix4x4.TRS(LandView.ToWorld(p[0], p[1], p[2]), Quaternion.identity, Vector3.one * (float)p[3]), brvDropMat != null ? brvDropMat : mat, 0, null, 0, null, ShadowCastingMode.Off, false);
            }
        }

        // updateGyp477's drawing (z mirrored: turned about y and x the other way, about z as it is): the three vultures pitched and
        // rolled, each with its two broad wings flapped about x and swept about y (folded while perched, spread in the sun and in the
        // air). No shadows cast
        void VulturesSoar()
        {
            var vu = View.Vultures;
            if (vu == null || gypBodyMesh == null || gypWingMesh == null) return;
            vu.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!vu.Shown) return;
            for (int k = 0; k < vu.NBody; k++)
            {
                var o = vu.BodyAt[k];
                var body = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)o[4] * Mathf.Rad2Deg, Vector3.forward)
                    * Quaternion.AngleAxis(-(float)o[5] * Mathf.Rad2Deg, Vector3.right), Vector3.one * (float)o[6]);
                Draws.One(gypBodyMesh, body, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                for (int sd = 0; sd < 2; sd++)
                {
                    var w = vu.WingAt[k * 2 + sd];
                    Draws.One(gypWingMesh, body * Matrix4x4.TRS(new Vector3(-.005f, .11f, 0), Quaternion.AngleAxis(-(float)w[0] * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis(-(float)w[1] * Mathf.Rad2Deg, Vector3.up),
                        new Vector3(1, 1, (float)w[2])), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                }
            }
        }

        // updateSlf478's drawing (z mirrored: turned about y and x the other way, about z as it is): the sailfish pitched and rolled,
        // its sail on it (moved up .02, its height as far as it is raised); the splash rings (see-through) and drops (unlit). No
        // shadows cast
        void SailfishLeap()
        {
            var sf = View.Sailfish;
            if (sf == null || slfBodyMesh == null || slfSailMesh == null || slfRingMesh == null || slfDropMesh == null) return;
            sf.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!sf.Shown) return;
            var o = sf.BodyAt;
            var body = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)o[4] * Mathf.Rad2Deg, Vector3.forward)
                * Quaternion.AngleAxis(-(float)o[5] * Mathf.Rad2Deg, Vector3.right), Vector3.one * (float)o[6]);
            Draws.One(slfBodyMesh, body, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            Draws.One(slfSailMesh, body * Matrix4x4.TRS(new Vector3(0, .02f, 0), Quaternion.identity, new Vector3(1, (float)sf.SailAt, 1)), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < sf.NRing; k++)
            {
                var r = sf.RingAt[k];
                Draws.One(slfRingMesh, Matrix4x4.TRS(LandView.ToWorld(r[0], r[1], r[2]), Quaternion.identity, new Vector3((float)r[3], (float)r[4], (float)r[3])), slfRingMat != null ? slfRingMat : mat, 0, null, 0, null, ShadowCastingMode.Off, false);
            }
            for (int k = 0; k < sf.NDrop; k++)
            {
                var p = sf.DropAt[k];
                Draws.One(slfDropMesh, Matrix4x4.TRS(LandView.ToWorld(p[0], p[1], p[2]), Quaternion.identity, Vector3.one * (float)p[3]), slfDropMat != null ? slfDropMat : mat, 0, null, 0, null, ShadowCastingMode.Off, false);
            }
        }

        // updateMng479's drawing (z mirrored: turned about y the other way, about z as it is): the old termite mound turned about y;
        // the mongooses out of their holes (a peeking one a little smaller), pitched. No shadows cast
        void MongoosesForage()
        {
            var mg = View.Mongooses;
            if (mg == null || mngMoundMesh == null || mngBodyMesh == null) return;
            mg.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!mg.Shown) return;
            var md = mg.MoundAt;
            Draws.One(mngMoundMesh, Matrix4x4.TRS(LandView.ToWorld(md[0], md[1], md[2]), Quaternion.AngleAxis(-(float)md[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)md[4]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (!TermitesOn) MongooseBodies(mg, null);   // else after the termites (step U394)
        }

        // the mongooses' bodies at the poses updateMng479 gave them; while the termites fly (step U394), a mongoose rearing up for a
        // termite at its hop pose (HopM) in place of its own, as updateTrm517 overwrites mngB's matrices in the prototype
        void MongooseBodies(Mongooses mg, Termites tm)
        {
            for (int k = 0; k < mg.NBody; k++)
            {
                if (tm != null && tm.Shown && tm.Hopping[k]) { Draws.One(mngBodyMesh, ThreeM(tm.HopM[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true); continue; }
                var o = mg.BodyAt[k];
                Draws.One(mngBodyMesh, Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)o[4] * Mathf.Rad2Deg, Vector3.forward),
                    Vector3.one * (float)o[5]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
        }

        bool TermitesOn => View.Termites != null && trmBodyMesh != null && trmWingMesh != null;   // step U394

        // updateTrm517 (step U394), in the prototype's place after the frigate: after the Nile monitor, whose alarm can send the
        // mongooses home this frame. Then the mongooses' bodies (MongoosesForage leaves them to it), and the termites at their three.js
        // matrices (z mirrored on both sides); no shadows, as in the prototype
        void TermitesSwarm()
        {
            var mg = View.Mongooses; var tm = View.Termites;
            if (!TermitesOn || mg == null || mngMoundMesh == null || mngBodyMesh == null) return;
            tm.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (mg.Shown) MongooseBodies(mg, tm);
            if (!tm.Shown) return;
            for (int k = 0; k < tm.NT; k++)
            {
                Draws.One(trmBodyMesh, ThreeM(tm.BodyM[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                Draws.One(trmWingMesh, ThreeM(tm.WingM[k]), trmWingMat != null ? trmWingMat : mat, 0, null, 0, null, ShadowCastingMode.Off, false);
            }
        }

        // updateNpg518's drawing (step U395): the pigeons' bodies, heads and, in flight, wings at their three.js matrices (z mirrored on
        // both sides); no shadows cast, as in the prototype
        void PigeonsPeck()
        {
            var np = View.NicobarPigeons;
            if (np == null || npgBodyMesh == null || npgHeadMesh == null || npgWingMesh == null) return;
            np.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!np.Shown) return;
            for (int k = 0; k < np.NBird; k++)
            {
                Draws.One(Forge.Aloft(npgBodyMesh, Winged(np.BodyM[k], np.WingM, np.NWing)), ThreeM(np.BodyM[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                Draws.One(npgHeadMesh, ThreeM(np.HeadM[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            for (int k = 0; k < np.NWing; k++) Draws.One(npgWingMesh, ThreeM(np.WingM[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // updateSrp519's drawing (step U396): the shrike's body, tail and, in flight, wings, the three thorns on its bush and the
        // grasshoppers (on the thorns, then in the bill) at their three.js matrices (z mirrored on both sides); no shadows cast, as in
        // the prototype
        void ShrikeImpales()
        {
            var sr = View.FiscalShrike;
            if (sr == null || srpBodyMesh == null || srpTailMesh == null || srpWingMesh == null || srpPreyMesh == null || srpThornMesh == null) return;
            sr.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!sr.Shown) return;
            Draws.One(Forge.Aloft(srpBodyMesh, sr.NWing > 0), ThreeM(sr.BodyM), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            Draws.One(srpTailMesh, ThreeM(sr.TailM), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < sr.NWing; k++) Draws.One(srpWingMesh, ThreeM(sr.WingM[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < sr.NPrey; k++) Draws.One(srpPreyMesh, ThreeM(sr.PreyM[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < 3; k++) Draws.One(srpThornMesh, ThreeM(sr.ThornM[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // updateTrt521's drawing (step U397): the turtle's body and flippers (one side mirrored), her eggs, the flipper tracks, the
        // flying sand and the smoothed patch at their three.js matrices (z mirrored on both sides); no shadows cast, as in the prototype
        void TurtleNests()
        {
            var tu = View.SeaTurtle;
            if (tu == null || trtBodyMesh == null || trtFrontMesh == null || trtRearMesh == null || trtEggMesh == null || trtTrackMesh == null || trtSandMesh == null || trtPatchMesh == null) return;
            tu.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!tu.Shown) return;
            if (tu.BodyShown)
            {
                Draws.One(trtBodyMesh, ThreeM(tu.BodyM), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                for (int k = 0; k < 2; k++)
                {
                    Draws.One(trtFrontMesh, ThreeM(tu.FrontM[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                    Draws.One(trtRearMesh, ThreeM(tu.RearM[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                }
            }
            for (int k = 0; k < tu.NEgg; k++) Draws.One(trtEggMesh, ThreeM(tu.EggM[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < tu.NTrack; k++) Draws.One(trtTrackMesh, ThreeM(tu.TrackM[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < tu.NSand; k++) Draws.One(trtSandMesh, ThreeM(tu.SandM[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (tu.PatchShown) Draws.One(trtPatchMesh, ThreeM(tu.PatchM), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // updateBao522's drawing (step U398): the baobab, its open flowers or buds, the fruit bats and their wings at their three.js
        // matrices (z mirrored on both sides); no shadows cast, as in the prototype
        void BaobabBloom()
        {
            var bo = View.Baobab;
            if (bo == null || baoTreeMesh == null || baoFlowerMesh == null || baoBudMesh == null || baoBatMesh == null || baoWingMesh == null) return;
            bo.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!bo.Shown) return;
            Draws.One(baoTreeMesh, ThreeM(bo.TreeM), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < bo.NFlower; k++) Draws.One(baoFlowerMesh, ThreeM(bo.FlowerM[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < bo.NBud; k++) Draws.One(baoBudMesh, ThreeM(bo.BudM[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < bo.NBat; k++) Draws.One(baoBatMesh, ThreeM(bo.BatM[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < bo.NWing; k++) Draws.One(baoWingMesh, ThreeM(bo.WingM[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // updateCsp523's drawing (step U399): each jelly's bell and arms at their three.js matrices (z mirrored on both sides); no
        // shadows cast, as in the prototype
        void JelliesPulse()
        {
            var cp = View.Cassiopea;
            if (cp == null || cspBellMesh == null || cspArmsMesh == null) return;
            cp.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!cp.Shown) return;
            for (int k = 0; k < cp.NJelly; k++)
            {
                Draws.One(cspBellMesh, ThreeM(cp.BellM[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                Draws.One(cspArmsMesh, ThreeM(cp.ArmM[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
        }

        // updateMsb524's drawing (step U400): each bird's body and tail and the flying birds' wings at their three.js matrices (z
        // mirrored on both sides); no shadows cast, as in the prototype
        void MousebirdsHop()
        {
            var mb = View.Mousebirds;
            if (mb == null || msbBodyMesh == null || msbTailMesh == null || msbWingMesh == null) return;
            mb.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!mb.Shown) return;
            for (int k = 0; k < mb.NBird; k++)
            {
                Draws.One(Forge.Aloft(msbBodyMesh, Winged(mb.BodyM[k], mb.WingM, mb.NWing)), ThreeM(mb.BodyM[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                Draws.One(msbTailMesh, ThreeM(mb.TailM[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            for (int k = 0; k < mb.NWing; k++) Draws.One(msbWingMesh, ThreeM(mb.WingM[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // updateKzv525's drawing (step U401): each boxfish's body, tail and two fins and the sand puffs at their three.js matrices (z
        // mirrored on both sides); no shadows cast, as in the prototype
        void BoxfishBlow()
        {
            var bx = View.Boxfish;
            if (bx == null || kzvBodyMesh == null || kzvTailMesh == null || kzvFinMesh == null || kzvPuffMesh == null) return;
            bx.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!bx.Shown) return;
            for (int k = 0; k < bx.NFish; k++)
            {
                Draws.One(kzvBodyMesh, ThreeM(bx.BodyM[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                Draws.One(kzvTailMesh, ThreeM(bx.TailM[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            for (int k = 0; k < bx.NFin; k++) Draws.One(kzvFinMesh, ThreeM(bx.FinM[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < bx.NPuff; k++) Draws.One(kzvPuffMesh, ThreeM(bx.PuffM[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // updateRbk526's drawing (step U402): each bird's body and head, the males' breast bands and the flying birds' wings at their
        // three.js matrices (z mirrored on both sides); no shadows cast, as in the prototype
        void SandgrouseDrink()
        {
            var sg = View.Sandgrouse;
            if (sg == null || rbkBodyMesh == null || rbkBandMesh == null || rbkHeadMesh == null || rbkWingMesh == null) return;
            sg.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!sg.Shown) return;
            for (int k = 0; k < sg.NBird; k++)
            {
                Draws.One(Forge.Aloft(rbkBodyMesh, Winged(sg.BodyM[k], sg.WingM, sg.NWing)), ThreeM(sg.BodyM[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                Draws.One(rbkHeadMesh, ThreeM(sg.HeadM[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            for (int k = 0; k < sg.NBand; k++) Draws.One(rbkBandMesh, ThreeM(sg.BandM[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < sg.NWing; k++) Draws.One(rbkWingMesh, ThreeM(sg.WingM[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // updateMns527's drawing (step U403): the seal's body and two front flippers and the flicked sand at their three.js matrices
        // (z mirrored on both sides); no shadows cast, as in the prototype
        void SealFlick()
        {
            var mn = View.MonkSeal;
            if (mn == null || mnsBodyMesh == null || mnsFinMesh == null || mnsSandMesh == null) return;
            mn.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!mn.Shown) return;
            Draws.One(mnsBodyMesh, ThreeM(mn.BodyM), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < 2; k++) Draws.One(mnsFinMesh, ThreeM(mn.FinM[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < mn.NSand; k++) Draws.One(mnsSandMesh, ThreeM(mn.SandM[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // updateRks528's drawing (step U404): the roller's body, its tail and, while it flies, its two wings at their three.js matrices
        // (z mirrored on both sides); no shadows cast, as in the prototype
        void RollerTumble()
        {
            var rk = View.Roller;
            if (rk == null || rksBodyMesh == null || rksTailMesh == null || rksWingMesh == null) return;
            rk.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!rk.Shown) return;
            Draws.One(Forge.Aloft(rksBodyMesh, rk.NWing > 0), ThreeM(rk.BodyM), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            Draws.One(rksTailMesh, ThreeM(rk.TailM), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < rk.NWing; k++) Draws.One(rksWingMesh, ThreeM(rk.WingM[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // updateLng529's drawing (step U405): the five lobsters' bodies and their two antennae each at their three.js matrices (z
        // mirrored on both sides); no shadows cast, as in the prototype
        void LobstersMarch()
        {
            var lg = View.SpinyLobsters;
            if (lg == null || lngBodyMesh == null || lngAntMesh == null) return;
            lg.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!lg.Shown) return;
            for (int k = 0; k < lg.NBody; k++) Draws.One(lngBodyMesh, ThreeM(lg.BodyM[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < lg.NAnt; k++) Draws.One(lngAntMesh, ThreeM(lg.AntM[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // updateXrs530's drawing (step U406): the squirrels (body, tail and tail tip), the two burrows' mounds and holes and the sand
        // puffs at their three.js matrices (z mirrored on both sides); no shadows cast, as in the prototype
        void SquirrelsShade()
        {
            var xr = View.GroundSquirrels;
            if (xr == null || xrsBodyMesh == null || xrsTailMesh == null || xrsTail2Mesh == null || xrsMoundMesh == null || xrsHoleMesh == null || xrsSandMesh == null) return;
            xr.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!xr.Shown) return;
            for (int k = 0; k < xr.NBody; k++)
            {
                Draws.One(xrsBodyMesh, ThreeM(xr.BodyM[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                Draws.One(xrsTailMesh, ThreeM(xr.TailM[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                Draws.One(xrsTail2Mesh, ThreeM(xr.Tail2M[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            for (int k = 0; k < xr.NHole; k++)
            {
                Draws.One(xrsMoundMesh, ThreeM(xr.MoundM[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                Draws.One(xrsHoleMesh, ThreeM(xr.HoleM[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            for (int k = 0; k < xr.NSand; k++) Draws.One(xrsSandMesh, ThreeM(xr.SandM[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // updateAet531's drawing (step U407): the ray's body, its two wings (the second mirrored) and the sand puffs at their three.js
        // matrices (z mirrored on both sides); no shadows cast, as in the prototype
        void RayDigs()
        {
            var er = View.EagleRay;
            if (er == null || aetBodyMesh == null || aetWingMesh == null || aetSandMesh == null) return;
            er.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!er.Shown) return;
            Draws.One(aetBodyMesh, ThreeM(er.BodyM), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < 2; k++) Draws.One(aetWingMesh, ThreeM(er.WingM[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < er.NSand; k++) Draws.One(aetSandMesh, ThreeM(er.SandM[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // updateHmk532's drawing (step U408): the bird, its wings while flying (the second mirrored), the stick in its bill and the nest
        // at their three.js matrices (z mirrored on both sides); no shadows cast, as in the prototype
        void HamerkopBuilds()
        {
            var hk = View.Hamerkop;
            if (hk == null || hmkBodyMesh == null || hmkWingMesh == null || hmkStickMesh == null || hmkNestMesh == null) return;
            hk.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!hk.Shown) return;
            Draws.One(Forge.Aloft(hmkBodyMesh, hk.NWing > 0), ThreeM(hk.BodyM), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < hk.NWing; k++) Draws.One(hmkWingMesh, ThreeM(hk.WingM[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (hk.NStick > 0) Draws.One(hmkStickMesh, ThreeM(hk.StickM), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            Draws.One(hmkNestMesh, ThreeM(hk.NestM), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // updateTrb533's drawing (step U409): the trumpetfish's body and tail fan and the damselfish at their three.js matrices (z
        // mirrored on both sides); no shadows cast, as in the prototype
        void TrumpetfishRides()
        {
            var tb = View.Trumpetfish;
            if (tb == null || trbBodyMesh == null || trbTailMesh == null || trbFishMesh == null) return;
            tb.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!tb.Shown) return;
            Draws.One(trbBodyMesh, ThreeM(tb.BodyM), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            Draws.One(trbTailMesh, ThreeM(tb.TailM), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (tb.FishShown) Draws.One(trbFishMesh, ThreeM(tb.FishM), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // updateSng534's drawing (step U410): the sengis' bodies and snouts, the trail strips and the leaves at their three.js matrices
        // (z mirrored on both sides); no shadows cast, as in the prototype
        void SengisSweep()
        {
            var sn = View.Sengis;
            if (sn == null || sngBodyMesh == null || sngSnoutMesh == null || sngTrailMesh == null || sngLeafMesh == null) return;
            sn.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!sn.Shown) return;
            for (int k = 0; k < sn.NBody; k++)
            {
                Draws.One(sngBodyMesh, ThreeM(sn.BodyM[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                Draws.One(sngSnoutMesh, ThreeM(sn.SnoutM[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            for (int k = 0; k < sn.NStrip; k++) Draws.One(sngTrailMesh, ThreeM(sn.StripM[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < sn.NLeaf; k++) Draws.One(sngLeafMesh, ThreeM(sn.LeafM[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // updateGlt535's drawing (step U411): the sea cucumber, its pearlfish while out and the sand casts at their three.js matrices
        // (z mirrored on both sides); no shadows cast, as in the prototype
        void SeaCucumberCrawls()
        {
            var cu = View.SeaCucumber;
            if (cu == null || gltBodyMesh == null || gltFishMesh == null || gltCastMesh == null) return;
            cu.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!cu.Shown) return;
            Draws.One(gltBodyMesh, ThreeM(cu.BodyM), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (cu.FishShown) Draws.One(gltFishMesh, ThreeM(cu.FishM), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < cu.NCast; k++) Draws.One(gltCastMesh, ThreeM(cu.CastM[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // updateQla536's drawing (step U412): the queleas and their wings (two each, the second mirrored) at their three.js matrices
        // (z mirrored on both sides); no shadows cast, as in the prototype
        void QueleasRoll()
        {
            var qa = View.Queleas;
            if (qa == null || qlaBodyMesh == null || qlaWingMesh == null) return;
            qa.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!qa.Shown) return;
            for (int k = 0; k < qa.NBody; k++) qlaBM[k] = ThreeM(qa.BodyM[k]);
            for (int k = 0; k < qa.NWing; k++) qlaWM[k] = ThreeM(qa.WingM[k]);
            if (qa.NBody > 0) Draws.Instanced(qlaBodyMesh, 0, mat, qlaBM, qa.NBody, null, ShadowCastingMode.Off, true);
            if (qa.NWing > 0) Draws.Instanced(qlaWingMesh, 0, mat, qlaWM, qa.NWing, null, ShadowCastingMode.Off, true);
        }

        // updateSrg537's drawing (step U413): the needlefish, their splash rings (see-through) and droplets at their three.js matrices
        // (z mirrored on both sides); no shadows cast, as in the prototype
        void NeedlefishSkip()
        {
            var sg = View.Needlefish;
            if (sg == null || srgBodyMesh == null || srgRingMesh == null || srgDropMesh == null) return;
            sg.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!sg.Shown) return;
            for (int k = 0; k < sg.NBody; k++) srgBM[k] = ThreeM(sg.BodyM[k]);
            for (int k = 0; k < sg.NRing; k++) srgRM[k] = ThreeM(sg.RingM[k]);
            for (int k = 0; k < sg.NDrop; k++) srgDM[k] = ThreeM(sg.DropM[k]);
            if (sg.NBody > 0) Draws.Instanced(srgBodyMesh, 0, mat, srgBM, sg.NBody, null, ShadowCastingMode.Off, true);
            if (sg.NRing > 0) Draws.Instanced(srgRingMesh, 0, srgRingMat != null ? srgRingMat : mat, srgRM, sg.NRing, null, ShadowCastingMode.Off, false);
            if (sg.NDrop > 0) Draws.Instanced(srgDropMesh, 0, mat, srgDM, sg.NDrop, null, ShadowCastingMode.Off, true);
        }

        // updateKdu538's drawing (step U414): the kudu (bodies, heads with necks, tails, four legs each, the bull's horns) and their
        // leafy shrubs at their three.js matrices (z mirrored on both sides); no shadows cast, as in the prototype
        void KuduBound()
        {
            var ku = View.Kudu;
            if (ku == null || kduBodyMesh == null || kduHeadMesh == null || kduTailMesh == null || kduLegMesh == null || kduShrubMesh == null || kduHornMesh == null) return;
            ku.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!ku.Shown) return;
            for (int k = 0; k < ku.NBody; k++) { kduBM[k] = ThreeM(ku.BodyM[k]); kduHM[k] = ThreeM(ku.HeadM[k]); kduTM[k] = ThreeM(ku.TailM[k]); }
            for (int k = 0; k < ku.NLeg; k++) kduLM[k] = ThreeM(ku.LegM[k]);
            for (int k = 0; k < ku.NShrub; k++) kduFM[k] = ThreeM(ku.ShrubM[k]);
            if (ku.NBody > 0)
            {
                Draws.Instanced(kduBodyMesh, 0, mat, kduBM, ku.NBody, null, ShadowCastingMode.Off, true);
                Draws.Instanced(kduHeadMesh, 0, mat, kduHM, ku.NBody, null, ShadowCastingMode.Off, true);
                Draws.Instanced(kduTailMesh, 0, mat, kduTM, ku.NBody, null, ShadowCastingMode.Off, true);
            }
            if (ku.NLeg > 0) Draws.Instanced(kduLegMesh, 0, mat, kduLM, ku.NLeg, null, ShadowCastingMode.Off, true);
            if (ku.NShrub > 0) Draws.Instanced(kduShrubMesh, 0, mat, kduFM, ku.NShrub, null, ShadowCastingMode.Off, true);
            if (ku.HornShown) { kduHrM[0] = ThreeM(ku.HornM); Draws.Instanced(kduHornMesh, 0, mat, kduHrM, 1, null, ShadowCastingMode.Off, true); }
        }

        // updateApl539's drawing (step U415): the sea hare and its two flaps, the algae tufts, the wrasse and the ink puffs
        // (see-through) at their three.js matrices (z mirrored on both sides); no shadows cast, as in the prototype
        void SeaHareInk()
        {
            var sh = View.SeaHare;
            if (sh == null || aplBodyMesh == null || aplWingMesh == null || aplAlgaMesh == null || aplFishMesh == null || aplInkMesh == null) return;
            sh.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!sh.Shown) return;
            aplBM[0] = ThreeM(sh.BodyM);
            for (int k = 0; k < sh.NWing; k++) aplWM[k] = ThreeM(sh.WingM[k]);
            for (int k = 0; k < sh.NAlga; k++) aplGM[k] = ThreeM(sh.AlgaM[k]);
            for (int k = 0; k < sh.NInk; k++) aplIM[k] = ThreeM(sh.InkM[k]);
            Draws.Instanced(aplBodyMesh, 0, mat, aplBM, 1, null, ShadowCastingMode.Off, true);
            if (sh.NWing > 0) Draws.Instanced(aplWingMesh, 0, mat, aplWM, sh.NWing, null, ShadowCastingMode.Off, true);
            if (sh.NAlga > 0) Draws.Instanced(aplAlgaMesh, 0, mat, aplGM, sh.NAlga, null, ShadowCastingMode.Off, true);
            if (sh.FishShown) { aplFM[0] = ThreeM(sh.FishM); Draws.Instanced(aplFishMesh, 0, mat, aplFM, 1, null, ShadowCastingMode.Off, true); }
            if (sh.NInk > 0) Draws.Instanced(aplInkMesh, 0, aplInkMat != null ? aplInkMat : mat, aplIM, sh.NInk, null, ShadowCastingMode.Off, false);
        }

        // updateLcn540's drawing (step U416): the wild dogs (bodies, heads, tails, four legs each) at their three.js matrices (z
        // mirrored on both sides); no shadows cast, as in the prototype
        void WildDogsRun()
        {
            var wd = View.WildDogs;
            if (wd == null || lcnBodyMesh == null || lcnHeadMesh == null || lcnTailMesh == null || lcnLegMesh == null) return;
            wd.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!wd.Shown) return;
            for (int k = 0; k < wd.NBody; k++) { lcnBM[k] = ThreeM(wd.BodyM[k]); lcnHM[k] = ThreeM(wd.HeadM[k]); lcnTM[k] = ThreeM(wd.TailM[k]); }
            for (int k = 0; k < wd.NLeg; k++) lcnLM[k] = ThreeM(wd.LegM[k]);
            if (wd.NBody > 0)
            {
                Draws.Instanced(lcnBodyMesh, 0, mat, lcnBM, wd.NBody, null, ShadowCastingMode.Off, true);
                Draws.Instanced(lcnHeadMesh, 0, mat, lcnHM, wd.NBody, null, ShadowCastingMode.Off, true);
                Draws.Instanced(lcnTailMesh, 0, mat, lcnTM, wd.NBody, null, ShadowCastingMode.Off, true);
            }
            if (wd.NLeg > 0) Draws.Instanced(lcnLegMesh, 0, mat, lcnLM, wd.NLeg, null, ShadowCastingMode.Off, true);
        }

        // updateCalf219's drawing (step U417): the calf and its tail at their three.js matrices (z mirrored on both sides); no
        // shadows cast, as in the prototype
        void CalfFollow()
        {
            var cf = View.Calf;
            if (cf == null || clfBodyMesh == null || clfTailMesh == null) return;
            cf.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!cf.Shown) return;
            clfBM[0] = ThreeM(cf.BodyM); clfTM[0] = ThreeM(cf.TailM);
            Draws.Instanced(clfBodyMesh, 0, mat, clfBM, 1, null, ShadowCastingMode.Off, true);
            Draws.Instanced(clfTailMesh, 0, mat, clfTM, 1, null, ShadowCastingMode.Off, true);
        }

        // updateBcl346's drawing (step U418): the seabirds and their wings at their three.js matrices (z mirrored on both sides),
        // each tinted white or dark as the prototype's instance colours; no shadows cast, as in the prototype
        void ColonyFly()
        {
            var bc = View.SeabirdColony;
            if (bc == null || bclBodyMesh == null || bclWingLMesh == null || bclWingRMesh == null || mzvMat == null) return;
            bc.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!bc.Shown) return;
            for (int k = 0; k < bc.NB; k++) { bclBM[k] = ThreeM(bc.BodyM[k]); bclLM[k] = ThreeM(bc.WingLM[k]); bclRM[k] = ThreeM(bc.WingRM[k]); }
            Draws.Instanced(Forge.Aloft(bclBodyMesh, true), 0, mzvMat, bclBM, bc.NB, bclProps, ShadowCastingMode.Off, true);
            Draws.Instanced(bclWingLMesh, 0, mzvMat, bclLM, bc.NB, bclProps, ShadowCastingMode.Off, true);
            Draws.Instanced(bclWingRMesh, 0, mzvMat, bclRM, bc.NB, bclProps, ShadowCastingMode.Off, true);
        }

        // updateDeer347's drawing (step U419): the deer's bodies and heads at their three.js matrices (z mirrored on both sides),
        // each tinted as the prototype's instance colours, the antlers on the stag's head; they cast shadows, as in the prototype
        void RedDeerGraze()
        {
            var dr = View.RedDeer;
            if (dr == null || derBodyMesh == null || derHeadMesh == null || derAntMesh == null || mzvMat == null) return;
            dr.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!dr.Shown) return;
            for (int k = 0; k < dr.NB; k++) { derBM[k] = ThreeM(dr.BodyM[k]); derHM[k] = ThreeM(dr.HeadM[k]); }
            derAM[0] = ThreeM(dr.AntM);
            Draws.Instanced(derBodyMesh, 0, mzvMat, derBM, dr.NB, derProps, ShadowCastingMode.On, true);
            Draws.Instanced(derHeadMesh, 0, mzvMat, derHM, dr.NB, derProps, ShadowCastingMode.On, true);
            Draws.Instanced(derAntMesh, 0, mzvMat, derAM, 1, derAProps, ShadowCastingMode.On, true);
        }

        // updateApb348's drawing (step U420): the bees at their three.js matrices (z mirrored on both sides); no shadows, as in
        // the prototype
        void ApiaryBeesFly()
        {
            var ab = View.ApiaryBees;
            if (ab == null || apbMesh == null) return;
            ab.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!ab.Shown) return;
            for (int k = 0; k < ab.NB; k++) apbM[k] = ThreeM(ab.BeeM[k]);
            Draws.Instanced(apbMesh, 0, mat, apbM, ab.NB, null, ShadowCastingMode.Off, true);
        }

        // updateBk349's drawing (step U421): the hive roofs, the smoke puffs (see-through) and, while he is out, the beekeeper,
        // his arms, gloves and smoker and the honey frame, at their three.js matrices (z mirrored on both sides); no shadows cast,
        // the roofs take them, as in the prototype
        void BeekeeperWork()
        {
            var bk = View.Beekeeper;
            if (bk == null || bkRoofMesh == null || bkFigMesh == null || bkArmMesh == null || bkGloveMesh == null || bkSmokerMesh == null || bkFrameMesh == null || bkPuffMesh == null) return;
            bk.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            for (int k = 0; k < bk.NRoof; k++) bkRM[k] = ThreeM(bk.RoofM[k]);
            if (bk.NRoof > 0) Draws.Instanced(bkRoofMesh, 0, mat, bkRM, bk.NRoof, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < bk.NPuff; k++) bkPM[k] = ThreeM(bk.PuffM[k]);
            if (bk.NPuff > 0) Draws.Instanced(bkPuffMesh, 0, bkPuffMat != null ? bkPuffMat : mat, bkPM, bk.NPuff, null, ShadowCastingMode.Off, false);
            if (!bk.FigShown) return;
            bkFM[0] = ThreeM(bk.FigM); bkAM[0] = ThreeM(bk.ArmM[0]); bkAM[1] = ThreeM(bk.ArmM[1]); bkGM[0] = ThreeM(bk.GloveM[0]); bkGM[1] = ThreeM(bk.GloveM[1]); bkSM[0] = ThreeM(bk.SmokerM);
            Draws.Instanced(bkFigMesh, 0, mat, bkFM, 1, null, ShadowCastingMode.Off, true);
            Draws.Instanced(bkArmMesh, 0, mat, bkAM, 2, null, ShadowCastingMode.Off, true);
            Draws.Instanced(bkGloveMesh, 0, mat, bkGM, 2, null, ShadowCastingMode.Off, true);
            Draws.Instanced(bkSmokerMesh, 0, mat, bkSM, 1, null, ShadowCastingMode.Off, true);
            if (bk.FrameShown) { bkFrM[0] = ThreeM(bk.FrameM); Draws.Instanced(bkFrameMesh, 0, mat, bkFrM, 1, null, ShadowCastingMode.Off, true); }
        }

        // updateOr351's drawing (step U422): the telescope and, while he is out, the bird watcher, his arms and hands, at their
        // three.js matrices (z mirrored on both sides); no shadows cast, as in the prototype. The colony updates first
        void BirdWatcherLook()
        {
            var bw = View.BirdWatcher;
            if (bw == null || orTelMesh == null || orFigMesh == null || orArmMesh == null || orHandMesh == null) return;
            bw.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!bw.TelShown) return;
            orTM[0] = ThreeM(bw.TelM);
            Draws.Instanced(orTelMesh, 0, mat, orTM, 1, null, ShadowCastingMode.Off, true);
            if (!bw.FigShown) return;
            orFM[0] = ThreeM(bw.FigM); orAM[0] = ThreeM(bw.ArmM[0]); orAM[1] = ThreeM(bw.ArmM[1]); orHM[0] = ThreeM(bw.HandM[0]); orHM[1] = ThreeM(bw.HandM[1]);
            Draws.Instanced(orFigMesh, 0, mat, orFM, 1, null, ShadowCastingMode.Off, true);
            Draws.Instanced(orArmMesh, 0, mat, orAM, 2, null, ShadowCastingMode.Off, true);
            Draws.Instanced(orHandMesh, 0, mat, orHM, 2, null, ShadowCastingMode.Off, true);
        }

        // updateFrt355's drawing (step U423): the leaping trout at their three.js matrices and the splash drops (unlit 0xf2fbff,
        // the prototype's MeshBasicMaterial) at theirs (z mirrored); no shadows cast, as in the prototype. The brook updates first
        void TroutLeap()
        {
            var ft = View.Trout;
            if (ft == null || frtFishMesh == null || frtDropMesh == null) return;
            ft.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            for (int k = 0; k < ft.NFish; k++) frtFM[k] = ThreeM(ft.FishM[k]);
            if (ft.NFish > 0) Draws.Instanced(frtFishMesh, 0, mat, frtFM, ft.NFish, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < ft.NDrop; k++) Draws.One(frtDropMesh, ThreeM(ft.DropM[k]), frtDropMat != null ? frtDropMat : mat, 0, null, 0, null, ShadowCastingMode.Off, false);
        }

        // updateDrk356's drawing (step U424): two rings pulsing on the water at each drinking deer's muzzle (0xf4fbff at .55,
        // see-through, no depth writes) at their three.js matrices (z mirrored); no shadows. The deer and the brook update first
        void DeerAtBrook()
        {
            var dk = View.DeerDrink;
            if (dk == null || drkRingMesh == null) return;
            dk.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            for (int k = 0; k < dk.NR; k++) Draws.One(drkRingMesh, ThreeM(dk.RingM[k]), drkRingMat != null ? drkRingMat : mat, 0, null, 0, null, ShadowCastingMode.Off, false);
        }

        // rdnPool: CircleGeometry(.24, 22) laid flat (rotateX(-π/2)), its texture coordinates across the disc, z mirrored like the
        // brook's ribbon (and its triangles turned)
        static Mesh SpringDisc()
        {
            const int S = 22; double r = BrookSpring.POOL_R;
            var v = new Vector3[S + 2]; var uv = new Vector2[S + 2]; var tri = new int[S * 3];
            v[0] = LandView.ToWorld(0, 0, 0); uv[0] = new Vector2(.5f, .5f);
            for (int s = 0; s <= S; s++)
            {
                double a = (double)s / S * System.Math.PI * 2, x = r * System.Math.Cos(a), y = r * System.Math.Sin(a);
                v[s + 1] = LandView.ToWorld(x, 0, -y); uv[s + 1] = new Vector2((float)((x / r + 1) / 2), (float)((y / r + 1) / 2));
            }
            for (int i = 1; i <= S; i++) { int o = (i - 1) * 3; tri[o] = i; tri[o + 1] = 0; tri[o + 2] = i + 1; }
            var m = new Mesh { name = "rdn_pool", vertices = v, uv = uv, triangles = tri };
            m.RecalculateNormals(); m.RecalculateBounds();
            return m;
        }

        // updateRdn357's drawing (step U425): the pool at the source, streaked and scrolling with the brook (.92, see-through), the
        // trough and the stones at their three.js matrices (z mirrored; they cast shadows), and the rings widening on the pool
        // (0xf4fbff at .6, see-through). The brook updates first
        void SpringPool()
        {
            var sp = View.BrookSpring; var br = View.Brook;
            if (sp == null || br == null || rdnWoodMesh == null || rdnStoneMesh == null || rdnBubMesh == null) return;
            sp.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (sp.C == null) return;
            if (rdnPoolMesh != null && rdnPoolMat != null && brookBed == null)      // step U891: the pool is the brook's own beginning
            {
                rdnPoolMat.mainTextureOffset = new Vector2(0, (float)br.TexV);
                Draws.One(rdnPoolMesh, Matrix4x4.Translate(LandView.ToWorld(sp.C[0], sp.Y + .03, sp.C[1])), rdnPoolMat, 0, null, 0, null, ShadowCastingMode.Off, false);
            }
            if (brookBed != null) return;                                           // step U1104: the works at the source are part of the brook's bed (Core/Springhead), and the rings are the water's own (Shaders/Stream)
            rdnWM[0] = ThreeM(sp.WoodM);
            Draws.Instanced(rdnWoodMesh, 0, mat, rdnWM, 1, null, ShadowCastingMode.On, true);
            for (int k = 0; k < sp.NStone; k++) rdnSM[k] = ThreeM(sp.StoneM[k]);
            if (sp.NStone > 0) Draws.Instanced(rdnStoneMesh, 0, mat, rdnSM, sp.NStone, null, ShadowCastingMode.On, true);
            for (int k = 0; k < sp.NB; k++) Draws.One(rdnBubMesh, ThreeM(sp.BubM[k]), rdnBubMat != null ? rdnBubMat : mat, 0, null, 0, null, ShadowCastingMode.Off, false);
        }

        // updateGsl358's drawing (step U426): the seals (the v65 seal mesh) at their three.js matrices (z mirrored), each tinted by its
        // place in the group (linear, SmoothTint); they cast shadows, as in the prototype
        void SealsLie()
        {
            var gs = View.GreySeals;
            if (gs == null || gslMesh == null || mzvMat == null) return;
            gs.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!gs.Shown) return;
            for (int k = 0; k < gs.NB; k++) gslM[k] = ThreeM(gs.SealM[k]);
            Draws.Instanced(gslMesh, 0, mzvMat, gslM, gs.NB, gslProps, ShadowCastingMode.On, true);
        }

        // updateSku359's drawing (step U427): the gull (white) and the skua (dark) at their three.js matrices (z mirrored), tinted
        // by instance (linear, SmoothTint); the bodies cast shadows, the wings not; the gull and its wings are left out once it has
        // faded (scaled to nothing in the prototype); the fish while it is shown
        void SkuaRobs()
        {
            var sk = View.Skua;
            if (sk == null || skuBodyMesh == null || skuWingMesh == null || skuFishMesh == null || mzvMat == null) return;
            sk.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (sk.NB == 0) return;
            int g = sk.GullShown ? 0 : 1;
            for (int k = g; k < 2; k++) skuBM[k - g] = ThreeM(sk.BodyM[k]);
            for (int k = 2 * g; k < 4; k++) skuWM[k - 2 * g] = ThreeM(sk.WingM[k]);
            Draws.Instanced(skuBodyMesh, 0, mzvMat, skuBM, 2 - g, g == 0 ? skuBProps : skuB1Props, ShadowCastingMode.On, true);
            Draws.Instanced(skuWingMesh, 0, mzvMat, skuWM, 4 - 2 * g, g == 0 ? skuWProps : skuW1Props, ShadowCastingMode.Off, true);
            if (sk.NFish > 0) { skuFM[0] = ThreeM(sk.FishM); Draws.Instanced(skuFishMesh, 0, mat, skuFM, 1, null, ShadowCastingMode.Off, true); }
        }

        // updateGnt361's drawing (step U428): the gannets and their wings at their three.js matrices (z mirrored), the ones under water
        // or gone left out (scaled to nothing in the prototype); the splash columns (open cones, both sides, 0xf3f8fa at .85,
        // see-through, unlit) while shown. None casts a shadow, as in the prototype
        void GannetsDive()
        {
            var gn = View.Gannets;
            if (gn == null || gntBodyMesh == null || gntWingMesh == null || gntSplashMesh == null) return;
            gn.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (gn.NB == 0) return;
            int nb = 0, nw = 0;
            for (int k = 0; k < Gannets.N; k++)
            {
                if (gn.BirdOn[k]) { gntBM[nb++] = ThreeM(gn.BodyM[k]); gntWM[nw++] = ThreeM(gn.WingM[k * 2]); gntWM[nw++] = ThreeM(gn.WingM[k * 2 + 1]); }
                if (gn.SplOn[k]) Draws.One(gntSplashMesh, ThreeM(gn.SplM[k]), gntSplMat != null ? gntSplMat : mat, 0, null, 0, null, ShadowCastingMode.Off, false);
            }
            if (nb == 0) return;
            Draws.Instanced(gntBodyMesh, 0, mat, gntBM, nb, null, ShadowCastingMode.Off, true);
            Draws.Instanced(gntWingMesh, 0, mat, gntWM, nw, null, ShadowCastingMode.Off, true);
        }

        // updateEid362's drawing (step U429): the ducks, drakes and ducklings at their three.js matrices (z mirrored), a duckling under
        // water left out (scaled to nothing in the prototype). None casts a shadow, as in the prototype
        void EidersSwim()
        {
            var ei = View.Eiders;
            if (ei == null || eidDuckMesh == null || eidDrakeMesh == null || eidKidMesh == null) return;
            ei.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            EidersDraw(eidDuckMesh, ei.FM, ei.FUp, ei.NFd, eidFM);
            EidersDraw(eidDrakeMesh, ei.DM, ei.DUp, ei.NDd, eidDM);
            EidersDraw(eidKidMesh, ei.KM, ei.KUp, ei.NKd, eidKM);
        }

        void EidersDraw(Mesh mesh, double[][] m, bool[] up, int n, Matrix4x4[] to)
        {
            int c = 0;
            for (int k = 0; k < n; k++) if (up[k]) to[c++] = ThreeM(m[k]);
            if (c > 0) Draws.Instanced(mesh, 0, mat, to, c, null, ShadowCastingMode.Off, true);
        }

        // updateFil365's drawing (step U432): the body, the head with its eyes (unlit, as the owl's of step U159), the throat and, while
        // it flies, the two wings at their three.js matrices (z mirrored). None casts a shadow, as in the prototype
        void OwlOnTheRock()
        {
            var fo = View.EagleOwl;
            if (fo == null || filBodyMesh == null || filHeadMesh == null || filEyesMesh == null || filThroatMesh == null || filWingMesh == null) return;
            fo.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!fo.Shown) return;
            Draws.One(filBodyMesh, ThreeM(fo.BM), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            var hm = ThreeM(fo.HM);
            Draws.One(filHeadMesh, hm, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            Draws.One(filEyesMesh, hm, eyeMat, 0, null, 0, null, ShadowCastingMode.Off, false);
            Draws.One(filThroatMesh, ThreeM(fo.TM), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (!fo.Wings) return;
            filWM[0] = ThreeM(fo.WM[0]); filWM[1] = ThreeM(fo.WM[1]);
            Draws.Instanced(filWingMesh, 0, mat, filWM, 2, null, ShadowCastingMode.Off, true);
        }

        // updateBrf368's drawing (step U434): the bear of step U84 (1.5 times as big, its head pitched about its neck) and, while it
        // eats, the trout across its jaws, at their three.js matrices (z mirrored). Neither casts a shadow, as in the prototype (new
        // instanced meshes). The brook and the trout update first
        void BearAtTheFall()
        {
            var bf = View.BrookBear;
            if (bf == null || bearMesh == null || frtFishMesh == null) return;
            bf.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!bf.Shown) return;
            Draws.One(bearMesh, ThreeM(bf.BM), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (bf.FishShown) Draws.One(frtFishMesh, ThreeM(bf.FM), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // updateKln369's drawing (step U435): the otters (the pup after its mother) and, while the diver comes up and cracks its shell,
        // the stone on its chest, at their three.js matrices (z mirrored). None casts a shadow, as in the prototype
        void OttersFloat()
        {
            var ko = View.SeaOtters;
            if (ko == null || klnBodyMesh == null || klnStoneMesh == null) return;
            ko.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            for (int k = 0; k < ko.NB; k++) klnBM[k] = ThreeM(ko.BM[k]);
            if (ko.NB > 0) Draws.Instanced(klnBodyMesh, 0, mat, klnBM, ko.NB, null, ShadowCastingMode.Off, true);
            if (ko.NS > 0) Draws.One(klnStoneMesh, ThreeM(ko.SM[0]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // updateMfl370's drawing (step U436): the bodies and heads (put68, kid68), the rams' horns at their heads, all casting shadows,
        // and the dust of a clash (see-through, no shadows), at their three.js matrices (z mirrored)
        void MouflonsDuel()
        {
            var mf = View.Mouflons;
            if (mf == null || mflBodyMesh == null || mflHeadMesh == null || mflHornMesh == null || mflDustMesh == null) return;
            mf.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (mf.NB > 0)
            {
                for (int k = 0; k < mf.NB; k++) { mflBM[k] = ThreeM(mf.BodyM[k]); mflHM[k] = ThreeM(mf.HeadM[k]); }
                int nr = Mathf.Min(2, mf.NB);
                for (int k = 0; k < nr; k++) mflRM[k] = mflHM[k];
                Draws.Instanced(mflBodyMesh, 0, mat, mflBM, mf.NB, null, ShadowCastingMode.On, true);
                Draws.Instanced(mflHeadMesh, 0, mat, mflHM, mf.NB, null, ShadowCastingMode.On, true);
                Draws.Instanced(mflHornMesh, 0, mat, mflRM, nr, null, ShadowCastingMode.On, true);
            }
            for (int k = 0; k < mf.ND; k++) mflDM[k] = ThreeM(mf.DustM[k]);
            if (mf.ND > 0) Draws.Instanced(mflDustMesh, 0, mflDustMat != null ? mflDustMat : mat, mflDM, mf.ND, null, ShadowCastingMode.Off, false);
        }

        // updatePrg372's drawing (step U437): the male and the female (the male scaled to nothing once he has flown off), their four
        // wings and the prey, at their three.js matrices (z mirrored). None casts a shadow, as in the prototype
        void PeregrinesPass()
        {
            var pg = View.Peregrines;
            if (pg == null || prgBodyMesh == null || prgWingMesh == null || prgPreyMesh == null) return;
            pg.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (pg.NB == 0) return;
            for (int k = 0; k < pg.NB; k++) prgBM[k] = ThreeM(pg.BodyM[k]);
            for (int k = 0; k < pg.NW; k++) prgWM[k] = ThreeM(pg.WingM[k]);
            Draws.Instanced(prgBodyMesh, 0, mat, prgBM, pg.NB, null, ShadowCastingMode.Off, true);
            Draws.Instanced(prgWingMesh, 0, mat, prgWM, pg.NW, null, ShadowCastingMode.Off, true);
            if (pg.NPrey > 0) Draws.One(prgPreyMesh, ThreeM(pg.PreyM), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // updatePka374's drawing (step U438): the two pikas, the tufts they carry (a tuft not carried is scaled to nothing in the
        // prototype, so left out) and the hay, at their three.js matrices (z mirrored). None casts a shadow, as in the prototype
        void PikasHay()
        {
            var pk = View.Pikas;
            if (pk == null || pkaBodyMesh == null || pkaTuftMesh == null || pkaHayMesh == null) return;
            pk.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (pk.NB == 0) return;
            int nt = 0;
            for (int k = 0; k < pk.NB; k++) { pkaBM[k] = ThreeM(pk.BodyM[k]); if (k < pk.NG && pk.P[k].Carry) pkaTM[nt++] = ThreeM(pk.TuftM[k]); }
            Draws.Instanced(pkaBodyMesh, 0, mat, pkaBM, pk.NB, null, ShadowCastingMode.Off, true);
            if (nt > 0) Draws.Instanced(pkaTuftMesh, 0, mat, pkaTM, nt, null, ShadowCastingMode.Off, true);
            if (pk.NH > 0) Draws.One(pkaHayMesh, ThreeM(pk.HayM), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // updateOdp354's drawing (step U439): the stones (taking shadows), the dipper's body (casting a shadow), legs unless it
        // flies, wings while it flies and the larva, at OLP_SC; the drops unlit (0xf2fbff, as the trout's) and the rings see-through,
        // at their three.js matrices (z mirrored); the rest cast no shadow, as in the prototype
        void DipperDives()
        {
            var dp = View.Dipper;
            if (dp == null || odpStoneMesh == null || olpBodyMesh == null || olpLegsMesh == null || olpWingMesh == null || olpLarvaMesh == null || olpDropMesh == null || olpRingMesh == null) return;
            dp.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            for (int k = 0; k < dp.NStone; k++) odpSM[k] = ThreeM(dp.StoneM[k]);
            if (dp.NStone > 0) Draws.Instanced(odpStoneMesh, 0, mat, odpSM, dp.NStone, null, ShadowCastingMode.Off, true);
            if (dp.NBody > 0) Draws.One(Forge.Aloft(olpBodyMesh, dp.NWing > 0), ThreeM(dp.BodyM), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            if (dp.NLegs > 0) Draws.One(olpLegsMesh, ThreeM(dp.LegsM), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < dp.NWing; k++) Draws.One(olpWingMesh, ThreeM(dp.WingM[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (dp.NLarva > 0) Draws.One(olpLarvaMesh, ThreeM(dp.LarvaM), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < dp.NDrop; k++) Draws.One(olpDropMesh, ThreeM(dp.DropM[k]), frtDropMat != null ? frtDropMat : mat, 0, null, 0, null, ShadowCastingMode.Off, false);
            for (int k = 0; k < dp.NRing; k++) Draws.One(olpRingMesh, ThreeM(dp.RingM[k]), olpRingMat != null ? olpRingMat : mat, 0, null, 0, null, ShadowCastingMode.Off, false);
        }

        // step U890: the way an animal of the farm is drawn aside of its own place, for its body and all that belongs to it
        Matrix4x4 Aside(int key, in Matrix4x4 at, double r)
        {
            if (room == null) return Matrix4x4.identity; double x = at.m03, y = at.m13, z = -at.m23, x0 = x, y0 = y, z0 = z; room.Of(key, ref x, ref y, ref z, r); double turn = room.Turn(key); if (turn != 0) return Matrix4x4.TRS(LandView.ToWorld(x, y, z), Quaternion.AngleAxis(-(float)turn * Mathf.Rad2Deg, Vector3.up), Vector3.one) * Matrix4x4.Translate(-LandView.ToWorld(x0, y0, z0)); return Matrix4x4.Translate(new Vector3((float)(x - x0), (float)(y - y0), -(float)(z - z0)));
        }
        // step U1133: how far it is turned from its way as it goes round a bed of flowers
        double Askew(int key) => room != null ? room.Turn(key) : 0;

        // updateLamb184's drawing (step U440): the lambs (casting shadows) and their tails (casting none) at their three.js
        // matrices (z mirrored), as in the prototype
        void LambsFrolic()
        {
            var lm = View.Lambs;
            if (lm == null || ygBodyMesh == null || ygTailMesh == null) return;
            lm.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (lm.NB == 0) return;
            for (int k = 0; k < lm.NB; k++) { ygBM[k] = ThreeM(lm.BodyM[k]); ygTM[k] = ThreeM(lm.TailM[k]); var aside = Aside(6000 + k, ygBM[k], .10); ygBM[k] = aside * ygBM[k]; ygTM[k] = aside * ygTM[k]; }
            Draws.Instanced(ygBodyMesh, 0, mat, ygBM, lm.NB, null, ShadowCastingMode.On, true);
            Draws.Instanced(ygTailMesh, 0, mat, ygTM, lm.NB, null, ShadowCastingMode.Off, true);
        }

        // updateBrood153's drawing (step U441): the hen and her chicks at their three.js matrices (z mirrored), all casting
        // shadows, as in the prototype
        void BroodWalks()
        {
            var br = View.Brood;
            if (br == null || nhHenMesh == null || nhChickMesh == null) return;
            br.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!br.On) return;
            Draws.One(nhHenMesh, ThreeM(br.HenM), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            for (int k = 0; k < br.NC; k++) nhCM[k] = ThreeM(br.ChickM[k]);
            if (br.NC > 0) Draws.Instanced(nhChickMesh, 0, mat, nhCM, br.NC, null, ShadowCastingMode.On, true);
        }

        // updateAnthill163's drawing (step U442): the mounds (casting shadows), the ants and their needles (casting none) at
        // their three.js matrices (z mirrored), as in the prototype
        void AntsRun()
        {
            var ah = View.Anthills;
            if (ah == null || ahMoundMesh == null || ahAntMesh == null || ahNeedleMesh == null) return;
            ah.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            for (int k = 0; k < ah.NM; k++) ahMM[k] = ThreeM(ah.MoundM[k]);
            if (ah.NM > 0) Draws.Instanced(ahMoundMesh, 0, mat, ahMM, ah.NM, null, ShadowCastingMode.On, true);
            for (int k = 0; k < ah.NA; k++) ahAM[k] = ThreeM(ah.AntM[k]);
            if (ah.NA > 0) Draws.Instanced(ahAntMesh, 0, mat, ahAM, ah.NA, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < ah.NN; k++) ahNM[k] = ThreeM(ah.NeedleM[k]);
            if (ah.NN > 0) Draws.Instanced(ahNeedleMesh, 0, mat, ahNM, ah.NN, null, ShadowCastingMode.Off, true);
        }

        // sprGeo (step U431): RingGeometry(.7, 1, 40, 5, 0, PI) in the XY plane, coloured by SprayRainbow.Color
        static Mesh SprRing()
        {
            int n = (SprayRainbow.SEG + 1) * (SprayRainbow.RINGS + 1);
            var v = new Vector3[n]; var col = new Color[n]; var tri = new int[SprayRainbow.SEG * SprayRainbow.RINGS * 6];
            int k = 0;
            for (int j = 0; j <= SprayRainbow.RINGS; j++)
            {
                double r = SprayRainbow.R0 + j * (SprayRainbow.R1 - SprayRainbow.R0) / SprayRainbow.RINGS;
                for (int i = 0; i <= SprayRainbow.SEG; i++, k++)
                {
                    double a = (double)i / SprayRainbow.SEG * System.Math.PI;
                    float x = (float)(r * System.Math.Cos(a)), y = (float)(r * System.Math.Sin(a));
                    v[k] = new Vector3(x, y, 0);
                    var c = SprayRainbow.Color(x, y);   // from the float position, as sprGeo's attribute holds it
                    col[k] = new Color((float)c[0], (float)c[1], (float)c[2], (float)c[3]);   // linear: the Rainbow shader takes it as it is
                }
            }
            int t = 0;
            for (int j = 0; j < SprayRainbow.RINGS; j++)
                for (int i = 0; i < SprayRainbow.SEG; i++)
                {
                    int s = i + j * (SprayRainbow.SEG + 1), b = s + SprayRainbow.SEG + 1, c2 = s + SprayRainbow.SEG + 2, d = s + 1;
                    tri[t++] = s; tri[t++] = b; tri[t++] = d; tri[t++] = b; tri[t++] = c2; tri[t++] = d;
                }
            var m = new Mesh { name = "spr_ring" };
            m.vertices = v; m.colors = col; m.triangles = tri;
            m.bounds = new Bounds(Vector3.zero, new Vector3(4, 4, 4));
            return m;
        }

        // updateSpr364's drawing (step U431): the puffs of mist at their three.js matrices (z mirrored; 0xf4fbff at .28, see-through, no
        // shadows) and the rainbow's half ring at its matrix (both faces, no fog, at its opacity, over the water's see-through things).
        // The brook and the trout update first
        void RainbowInSpray()
        {
            var sr = View.SprayRainbow;
            if (sr == null || sprMistMesh == null) return;
            sr.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            for (int k = 0; k < sr.NMist; k++) Draws.One(sprMistMesh, ThreeM(sr.MistM[k]), sprMistMat != null ? sprMistMat : mat, 0, null, 0, null, ShadowCastingMode.Off, false);
            if (!sr.RingOn || sprRingMesh == null || sprRingMat == null) return;
            sprRingMat.SetFloat(SprOpacityId, (float)sr.Opacity);
            Draws.One(sprRingMesh, ThreeM(sr.RingM), sprRingMat, 0, null, 0, null, ShadowCastingMode.Off, false);
        }

        // updateKrn363's drawing (step U430): the father, the chick and its two wings at their three.js matrices (z mirrored). None casts
        // a shadow, as in the prototype
        void ChickJumps()
        {
            var kr = View.GuillemotChick;
            if (kr == null || krnFatherMesh == null || krnChickMesh == null || krnWingMesh == null) return;
            kr.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (kr.NC == 0) return;
            Draws.One(krnFatherMesh, ThreeM(kr.AM), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            Draws.One(krnChickMesh, ThreeM(kr.CM), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < kr.NCW; k++) krnWM[k] = ThreeM(kr.CWM[k]);
            Draws.Instanced(krnWingMesh, 0, mat, krnWM, kr.NCW, null, ShadowCastingMode.Off, true);
        }

        // updateGhc480's drawing (z mirrored: turned about y the other way): the burrows (wider than high), the crabs out of them
        // (a peeping one sunk into the sand), the flicked sand grains. No shadows cast, as in the prototype
        void GhostCrabsDash()
        {
            var gh = View.GhostCrabs;
            if (gh == null || ghcBodyMesh == null || ghcBurrowMesh == null || ghcSandMesh == null) return;
            gh.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!gh.Shown) return;
            for (int k = 0; k < gh.NHole; k++) { var h = gh.HoleAt[k]; ghcHM[k] = Matrix4x4.TRS(LandView.ToWorld(h[0], h[1], h[2]), Quaternion.identity, new Vector3(1.3f * (float)h[3], (float)h[3], 1.3f * (float)h[3])); }
            if (gh.NHole > 0) Draws.Instanced(ghcBurrowMesh, 0, mat, ghcHM, gh.NHole, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < gh.NBody; k++) { var o = gh.BodyAt[k]; ghcBM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)o[4]); }
            if (gh.NBody > 0) Draws.Instanced(ghcBodyMesh, 0, mat, ghcBM, gh.NBody, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < gh.NSand; k++) { var p = gh.SandAt[k]; ghcSM[k] = Matrix4x4.TRS(LandView.ToWorld(p[0], p[1], p[2]), Quaternion.identity, Vector3.one * (float)p[3]); }
            if (gh.NSand > 0) Draws.Instanced(ghcSandMesh, 0, mat, ghcSM, gh.NSand, null, ShadowCastingMode.Off, true);
        }

        // updateOry481's drawing (z mirrored: turned about y the other way, about z as it is): the burrow turned about y; the
        // aardvark out of it, pitched; the flying dirt. No shadows cast, as in the prototype
        void AardvarkDig()
        {
            var ov = View.Aardvark;
            if (ov == null || oryBodyMesh == null || oryBurrowMesh == null || oryDirtMesh == null) return;
            ov.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!ov.Shown) return;
            var h = ov.HoleAt;
            Draws.One(oryBurrowMesh, Matrix4x4.TRS(LandView.ToWorld(h[0], h[1], h[2]), Quaternion.AngleAxis(-(float)h[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)h[4]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (ov.NBody > 0)
            {
                var o = ov.BodyAt;
                Draws.One(oryBodyMesh, Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)o[4] * Mathf.Rad2Deg, Vector3.forward),
                    Vector3.one * (float)o[5]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            for (int k = 0; k < ov.NDirt; k++) { var p = ov.DirtAt[k]; oryDM[k] = Matrix4x4.TRS(LandView.ToWorld(p[0], p[1], p[2]), Quaternion.identity, Vector3.one * (float)p[3]); }
            if (ov.NDirt > 0) Draws.Instanced(oryDirtMesh, 0, mat, oryDM, ov.NDirt, null, ShadowCastingMode.Off, true);
        }

        // updateLum482's drawing (z mirrored: turned about y the other way): the waves (their colour (.12, .75, 1) × glow) turned
        // across the shore and stretched as they break; the glints (their colour (.2, .85, 1) × brightness). Added, no depth writes,
        // no shadows, as in the prototype
        void SurfGlow()
        {
            var ls = View.GlowingSurf;
            if (ls == null || lumWaveMesh == null || lumGlintMesh == null || lumMat == null) return;
            ls.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!ls.Shown) return;
            for (int k = 0; k < ls.NWave; k++)
            {
                var o = ls.WaveAt[k]; float gl = (float)o[5];
                lumWM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up), new Vector3(1, 1, (float)o[4]));
                lumWC[k] = new Vector4(.12f * gl, .75f * gl, gl, 1);
            }
            if (lumLap != null && ls.Line != null)              // step U765: strips of glowing foam along the shore as it is drawn
            {
                for (int k = 0; k < ls.NWave; k++)
                {
                    var q = lumLap[k]; if (q == null) continue; float gl = (float)ls.WaveAt[k][5], roll = (float)ls.Roll[k]; ls.LineOf(k, lumLine); q.Own = 1; q.Foam = new Vector4(.30f + .5f * gl, .85f + .15f * gl, 1, Mathf.Min(1, gl * 1.5f)); q.Film = new Vector4(.01f, .30f, .95f, Mathf.Min(.7f, gl * .8f));
                    q.Draw(lumLine, lumLine.Length, _ => roll < .8f ? .22 : .30, System.Math.Cos(ls.A), System.Math.Sin(ls.A), Shore, 1);
                }
                if (ls.NWave > 0) Draws.Seen(lumWaveMesh, lumWM, ls.NWave);
            }
            else if (ls.NWave > 0) { lumWProps.Clear(); lumWProps.SetVectorArray(ColorId, lumWC); Draws.Instanced(lumWaveMesh, 0, lumMat, lumWM, ls.NWave, lumWProps, ShadowCastingMode.Off, false); }
            for (int k = 0; k < ls.NGlint; k++)
            {
                var o = ls.GlintAt[k]; float b = (float)o[4]; if (ls.Line != null) { ls.Lie(o[0], o[2], out double lx, out double lz); lumGM[k] = Matrix4x4.TRS(LandView.ToWorld(lx, System.Math.Max(o[1], View.Land.Underfoot(lx, lz) + .012), lz), Quaternion.identity, Vector3.one * (float)o[3]); } else
                lumGM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.identity, Vector3.one * (float)o[3]);
                lumGC[k] = new Vector4(.2f * b, .85f * b, b, 1);
            }
            if (ls.NGlint > 0) { lumGProps.Clear(); lumGProps.SetVectorArray(ColorId, lumGC); Draws.Instanced(lumGlintMesh, 0, lumMat, lumGM, ls.NGlint, lumGProps, ShadowCastingMode.Off, false); }
        }

        // updateSrv483's drawing (z mirrored: turned about y and x the other way, about z as it is, the mouse's place on the body
        // mirrored): the tall grass tufts turned about y and stretched; the serval pitched; the mouse in its mouth while it eats;
        // the bird fluttering off, rolled and its wings flicking about x. No shadows cast, as in the prototype
        void ServalPounce()
        {
            var sv = View.Serval;
            if (sv == null || srvBodyMesh == null || srvGrassMesh == null || srvMouseMesh == null || srvBirdMesh == null) return;
            sv.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!sv.Shown) return;
            for (int k = 0; k < sv.NGrass; k++) { var g = sv.GrassAt[k]; srvGM[k] = Matrix4x4.TRS(LandView.ToWorld(g[0], g[1], g[2]), Quaternion.AngleAxis(-(float)g[3] * Mathf.Rad2Deg, Vector3.up), new Vector3((float)g[4], (float)g[5], (float)g[4])); }
            if (sv.NGrass > 0) Draws.Instanced(srvGrassMesh, 0, mat, srvGM, sv.NGrass, null, ShadowCastingMode.Off, true);
            var o = sv.BodyAt;
            var body = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)o[4] * Mathf.Rad2Deg, Vector3.forward), Vector3.one * (float)o[5]);
            Draws.One(srvBodyMesh, body, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (sv.NMouse > 0) Draws.One(srvMouseMesh, body * Matrix4x4.TRS(new Vector3(.255f, .255f, 0), Quaternion.AngleAxis(-1.4f * Mathf.Rad2Deg, Vector3.up), Vector3.one), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (sv.NBird > 0)
            {
                var f = sv.BirdAt;
                Draws.One(srvBirdMesh, Matrix4x4.TRS(LandView.ToWorld(f[0], f[1], f[2]), Quaternion.AngleAxis(-(float)f[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)f[4] * Mathf.Rad2Deg, Vector3.forward)
                    * Quaternion.AngleAxis(-(float)f[5] * Mathf.Rad2Deg, Vector3.right), Vector3.one * (float)f[6]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
        }

        // updateTng484's drawing (z mirrored: turned about y the other way, about z as it is): the yellow tangs, each pitched as it
        // nibbles. No shadows cast, as in the prototype
        void TangsGraze()
        {
            var yt = View.YellowTangs;
            if (yt == null || tngFishMesh == null) return;
            yt.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!yt.Shown || yt.NFish == 0) return;
            for (int k = 0; k < yt.NFish; k++)
            {
                var o = yt.FishAt[k];
                tngFM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)o[4] * Mathf.Rad2Deg, Vector3.forward), Vector3.one * (float)o[5]);
            }
            Draws.Instanced(tngFishMesh, 0, mat, tngFM, yt.NFish, null, ShadowCastingMode.Off, true);
        }

        // updateCht485's drawing (z mirrored: turned about y and x the other way, about z as it is): the boulder; the mother on it
        // turned about y, sitting up (pitched) or lying; the cubs turned, pitched and rolled, each with its grey mantle. No shadows
        // cast, as in the prototype
        void CheetahsPlay()
        {
            var ch = View.Cheetahs;
            if (ch == null || chtBodyMesh == null || chtMantleMesh == null || chtRockMesh == null) return;
            ch.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!ch.Shown) return;
            var r = ch.RockAt;
            Draws.One(chtRockMesh, Matrix4x4.TRS(LandView.ToWorld(r[0], r[1], r[2]), Quaternion.identity, Vector3.one * (float)r[3]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            var o = ch.MomAt;
            Draws.One(chtBodyMesh, Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)o[4] * Mathf.Rad2Deg, Vector3.forward), Vector3.one * (float)o[5]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < ch.NCub; k++)
            {
                var c = ch.CubAt[k];
                var m = Matrix4x4.TRS(LandView.ToWorld(c[0], c[1], c[2]), Quaternion.AngleAxis(-(float)c[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)c[4] * Mathf.Rad2Deg, Vector3.forward)
                    * Quaternion.AngleAxis(-(float)c[5] * Mathf.Rad2Deg, Vector3.right), Vector3.one * (float)c[6]);
                Draws.One(chtBodyMesh, m, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                Draws.One(chtMantleMesh, m, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
        }

        // updateKnr486's drawing: the bundles, each in its colour (by its place in the list, as the prototype's instance colours),
        // unlit; the slick spots over the water (stretched 1.3 along x), see-through (.78) and drawn after the water. No shadows
        void CoralsSpawn()
        {
            var ks = View.CoralSpawning;
            if (ks == null || knrBundleMesh == null || knrSlickMesh == null || knrBMat == null || knrSMat == null) return;
            ks.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!ks.Shown) return;
            for (int k = 0; k < ks.NBundle; k++) { var o = ks.BundleAt[k]; knrBM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.identity, Vector3.one * (float)o[3]); }
            if (ks.NBundle > 0) Draws.Instanced(knrBundleMesh, 0, knrBMat, knrBM, ks.NBundle, knrBProps, ShadowCastingMode.Off, false);
            for (int k = 0; k < ks.NSlick; k++) { var o = ks.SlickAt[k]; knrSM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.identity, new Vector3((float)o[3], 1, (float)o[4])); }
            if (ks.NSlick > 0) Draws.Instanced(knrSlickMesh, 0, knrSMat, knrSM, ks.NSlick, knrSProps, ShadowCastingMode.Off, false);
        }

        // updateGzl487's drawing (z mirrored: turned about y the other way, about z as it is): each gazelle turned about y and pitched
        // as it grazes; its neck and head on it (moved .07 forward, .19 up) turned about z, down while grazing; the buck's horns on
        // its neck. No shadows cast, as in the prototype
        void GazellesStot()
        {
            var gz = View.Gazelles;
            if (gz == null || gzlBodyMesh == null || gzlNeckMesh == null || gzlHornsMesh == null) return;
            gz.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!gz.Shown) return;
            for (int k = 0; k < gz.NBody; k++)
            {
                var o = gz.BodyAt[k];
                var body = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)o[4] * Mathf.Rad2Deg, Vector3.forward), Vector3.one * (float)o[5]);
                var neck = body * Matrix4x4.TRS(new Vector3(.07f, .19f, 0), Quaternion.AngleAxis((float)o[6] * Mathf.Rad2Deg, Vector3.forward), Vector3.one);
                Draws.One(gzlBodyMesh, body, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                Draws.One(gzlNeckMesh, neck, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                if (gz.G[k].Q == 0) Draws.One(gzlHornsMesh, neck, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
        }

        // updateFzl488's drawing (z mirrored: turned about y and x the other way, about z as it is): each float's bladder and crest
        // heeled, rocked and rolled, its tentacles swaying under it; the gust rings (see-through). No shadows cast, as in the prototype
        void ManOWarsGust()
        {
            var fz = View.ManOWars;
            if (fz == null || fzlFloatMesh == null || fzlCrestMesh == null || fzlTentMesh == null || fzlRingMesh == null) return;
            fz.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!fz.Shown) return;
            for (int k = 0; k < fz.NFloat; k++)
            {
                var o = fz.FloatAt[k]; var p = fz.TentAt[k];
                fzlFM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)o[4] * Mathf.Rad2Deg, Vector3.forward)
                    * Quaternion.AngleAxis(-(float)o[5] * Mathf.Rad2Deg, Vector3.right), Vector3.one * (float)o[6]);
                fzlTM[k] = Matrix4x4.TRS(LandView.ToWorld(p[0], p[1], p[2]), Quaternion.AngleAxis(-(float)p[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)p[4] * Mathf.Rad2Deg, Vector3.forward)
                    * Quaternion.AngleAxis(-(float)p[5] * Mathf.Rad2Deg, Vector3.right), Vector3.one * (float)p[6]);
            }
            if (fz.NFloat > 0)
            {
                Draws.Instanced(fzlFloatMesh, 0, mat, fzlFM, fz.NFloat, null, ShadowCastingMode.Off, true);
                Draws.Instanced(fzlCrestMesh, 0, mat, fzlFM, fz.NFloat, null, ShadowCastingMode.Off, true);
                Draws.Instanced(fzlTentMesh, 0, mat, fzlTM, fz.NFloat, null, ShadowCastingMode.Off, true);
            }
            for (int k = 0; k < fz.NRing; k++)
            {
                var r = fz.RingAt[k];
                Draws.One(fzlRingMesh, Matrix4x4.TRS(LandView.ToWorld(r[0], r[1], r[2]), Quaternion.identity, new Vector3((float)r[3], (float)r[4], (float)r[3])), fzlRingMat != null ? fzlRingMat : mat, 0, null, 0, null, ShadowCastingMode.Off, false);
            }
        }

        // updateLvb489's drawing (z mirrored: turned about y and x the other way, about z as it is): the lovebirds turned, tipped
        // (leaning to preen, or banking in flight) and pitched; the flapping wings of those in the air. No shadows cast, as in the
        // prototype
        void LovebirdsFlush()
        {
            var lv = View.Lovebirds;
            if (lv == null || lvbBodyMesh == null || lvbWingMesh == null) return;
            lv.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!lv.Shown) return;
            for (int k = 0; k < lv.NBody; k++) lvbBM[k] = YzxTRS(lv.BodyAt[k]);
            for (int k = 0; k < lv.NWing; k++) lvbWM[k] = YzxTRS(lv.WingAt[k]);
            if (lv.NBody > 0) Flown(lvbBodyMesh, lvbBM, lv.NBody, lvbWM, lv.NWing, ShadowCastingMode.Off);
            if (lv.NWing > 0) Draws.Instanced(lvbWingMesh, 0, mat, lvbWM, lv.NWing, null, ShadowCastingMode.Off, true);
        }

        // updateNpl490's drawing (z mirrored: turned about y and x the other way, about z as it is): the wrasse turned, nosing down and
        // rolling a little, its tail on it (.25 back) swaying about y; the three yellow fish behind; the urchin bits, each in its
        // colour (unlit). No shadows cast, as in the prototype
        void WrasseCrunch()
        {
            var nw = View.HumpheadWrasse;
            if (nw == null || nplBodyMesh == null || nplTailMesh == null || nplFollowMesh == null || nplBitMesh == null || nplBitMat == null) return;
            nw.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!nw.Shown) return;
            var body = YzxTRS(nw.BodyAt);
            Draws.One(nplBodyMesh, body, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            Draws.One(nplTailMesh, body * Matrix4x4.TRS(new Vector3(-.25f, 0, 0), Quaternion.AngleAxis(-(float)nw.TailA * Mathf.Rad2Deg, Vector3.up), Vector3.one), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < nw.NFollow; k++) nplFM[k] = YzxTRS(nw.FollowAt[k]);
            if (nw.NFollow > 0) Draws.Instanced(nplFollowMesh, 0, mat, nplFM, nw.NFollow, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < nw.NBit; k++) { var o = nw.BitAt[k]; nplDM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.identity, Vector3.one * (float)o[3]); }
            if (nw.NBit > 0) Draws.Instanced(nplBitMesh, 0, nplBitMat, nplDM, nw.NBit, nplDProps, ShadowCastingMode.Off, false);
        }

        // updateCsr491's drawing (z mirrored: turned about y and x the other way, about z as it is): the guineafowl turned, pecking or
        // bobbing (about z); the wings of the two that flutter up. No shadows cast, as in the prototype
        void GuineafowlRun()
        {
            var cs = View.Guineafowl;
            if (cs == null || csrBodyMesh == null || csrWingMesh == null) return;
            cs.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!cs.Shown) return;
            for (int k = 0; k < cs.NBody; k++) csrBM[k] = YzxTRS(cs.BodyAt[k]);
            for (int k = 0; k < cs.NWing; k++) csrWM[k] = YzxTRS(cs.WingAt[k]);
            if (cs.NBody > 0) Draws.Instanced(csrBodyMesh, 0, mat, csrBM, cs.NBody, null, ShadowCastingMode.Off, true);
            if (cs.NWing > 0) Draws.Instanced(csrWingMesh, 0, mat, csrWM, cs.NWing, null, ShadowCastingMode.Off, true);
        }

        // updateHmr492's drawing (z mirrored: turned about y the other way): each hammerhead turned, its tail on it (.25 back) sweeping
        // about y; the fins' rings (as the man o' war's, see-through). No shadows cast, as in the prototype
        void HammerheadsTurn()
        {
            var hh = View.HammerheadSharks;
            if (hh == null || hmrBodyMesh == null || hmrTailMesh == null || hmrRingMesh == null) return;
            hh.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!hh.Shown) return;
            for (int k = 0; k < hh.NShark; k++)
            {
                var o = hh.SharkAt[k];
                hmrBM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)o[4]);
                hmrTM[k] = hmrBM[k] * Matrix4x4.TRS(new Vector3(-.25f, 0, 0), Quaternion.AngleAxis(-(float)hh.TailAt[k] * Mathf.Rad2Deg, Vector3.up), Vector3.one);
            }
            if (hh.NShark > 0)
            {
                Draws.Instanced(hmrBodyMesh, 0, mat, hmrBM, hh.NShark, null, ShadowCastingMode.Off, true);
                Draws.Instanced(hmrTailMesh, 0, mat, hmrTM, hh.NShark, null, ShadowCastingMode.Off, true);
            }
            for (int k = 0; k < hh.NRing; k++)
            {
                var r = hh.RingAt[k];
                Draws.One(hmrRingMesh, Matrix4x4.TRS(LandView.ToWorld(r[0], r[1], r[2]), Quaternion.identity, new Vector3((float)r[3], (float)r[4], (float)r[3])), fzlRingMat != null ? fzlRingMat : mat, 0, null, 0, null, ShadowCastingMode.Off, false);
            }
        }

        // updateCmp493's drawing (z mirrored: turned about y and x the other way, about z as it is): the mother, the baby on her back
        // and the youngster, turned, rocking, rolling in a somersault and lying back at night; the leafy nest round them; the fig in
        // the youngster's hand. No shadows cast, as in the prototype
        void ChimpanzeesPlay()
        {
            var cp = View.Chimpanzees;
            if (cp == null || cmpBodyMesh == null || cmpNestMesh == null || cmpFigMesh == null) return;
            cp.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!cp.Shown) return;
            for (int k = 0; k < cp.NBody; k++) cmpBM[k] = YzxTRS(cp.BodyAt[k]);
            if (cp.NBody > 0) Draws.Instanced(cmpBodyMesh, 0, mat, cmpBM, cp.NBody, null, ShadowCastingMode.Off, true);
            if (cp.NNest > 0) Draws.One(cmpNestMesh, YzxTRS(cp.NestAt), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (cp.NFig > 0) { var f = cp.FigAt; Draws.One(cmpFigMesh, Matrix4x4.TRS(LandView.ToWorld(f[0], f[1], f[2]), Quaternion.identity, Vector3.one * (float)f[3]), mat, 0, null, 0, null, ShadowCastingMode.Off, true); }
        }

        // updateMdk494's drawing (z mirrored: turned about y the other way, about z as it is): the mudskippers turned and tipped up (more
        // while hopping); the males' sail fins on them, raised (stretched in y) as they display. No shadows cast, as in the prototype
        void MudskippersSkip()
        {
            var md = View.Mudskippers;
            if (md == null || mdkBodyMesh == null || mdkFinMesh == null) return;
            md.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!md.Shown) return;
            for (int k = 0; k < md.NFish; k++)
            {
                var o = md.FishAt[k];
                mdkBM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)o[4] * Mathf.Rad2Deg, Vector3.forward), Vector3.one * (float)o[5]);
            }
            for (int k = 0; k < md.NFin; k++) mdkDM[k] = mdkBM[md.FinOf[k]] * Matrix4x4.Scale(new Vector3(1, (float)md.FinY[k], 1));
            if (md.NFish > 0) Draws.Instanced(mdkBodyMesh, 0, mat, mdkBM, md.NFish, null, ShadowCastingMode.Off, true);
            if (md.NFin > 0) Draws.Instanced(mdkFinMesh, 0, mat, mdkDM, md.NFin, null, ShadowCastingMode.Off, true);
        }

        // updateKms496's drawing (z mirrored: turned about y and x the other way, about z as it is; the wings' offsets across mirrored):
        // the turnstones turned, pitched as they peck (tipped .1 in flight); two beating wings on each bird in flight; the shells,
        // turned over as they are flipped. No shadows cast, as in the prototype
        void TurnstonesRun()
        {
            var ks = View.Turnstones;
            if (ks == null || kmsBodyMesh == null || kmsWingMesh == null || kmsShellMesh == null) return;
            ks.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!ks.Shown) return;
            for (int k = 0; k < ks.NBird; k++) kmsBM[k] = YzxTRS(ks.BirdAt[k]);
            for (int k = 0; k < ks.NWing; k++)
                kmsWM[k] = kmsBM[ks.WingOf[k]] * Matrix4x4.TRS(new Vector3(0, .065f, -(float)ks.WingZ[k]), Quaternion.AngleAxis(-(float)ks.WingA[k] * Mathf.Rad2Deg, Vector3.right), Vector3.one);
            for (int k = 0; k < ks.NShell; k++) kmsSM[k] = YxzPose(ks.ShellAt[k]);
            if (ks.NBird > 0) Flown(kmsBodyMesh, kmsBM, ks.NBird, kmsWM, ks.NWing, ShadowCastingMode.Off);
            if (ks.NWing > 0) Draws.Instanced(kmsWingMesh, 0, mat, kmsWM, ks.NWing, null, ShadowCastingMode.Off, true);
            if (ks.NShell > 0) Draws.Instanced(kmsShellMesh, 0, mat, kmsSM, ks.NShell, null, ShadowCastingMode.Off, true);
        }

        // updateKrk497's drawing (z mirrored): the caracal turned, lying low or crouching, pitched as it leaps, sits and washes. No
        // shadow cast, as in the prototype
        void CaracalHunt()
        {
            var kc = View.Caracal;
            if (kc == null || krkBodyMesh == null) return;
            kc.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (kc.Shown) Draws.One(krkBodyMesh, YzxTRS(kc.BodyAt), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // updateGko498's drawing (z mirrored): the geckos by three.js's matrices with z mirrored on both sides (the kite's way), the
        // tongue moved (.06, .008, 0) in the gecko's frame; the fly turned about y the other way. No shadows cast, as in the prototype
        void GeckosHunt()
        {
            var gk = View.Geckos;
            if (gk == null || gkoBodyMesh == null || gkoTongueMesh == null || gkoFlyMesh == null) return;
            gk.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!gk.Shown) return;
            for (int k = 0; k < gk.NBody; k++) gkoBM[k] = ThreeM(gk.BodyM[k]);
            for (int k = 0; k < gk.NTongue; k++) gkoTM[k] = gkoBM[gk.TongueOf[k]] * Matrix4x4.Translate(new Vector3(.06f, .008f, 0));
            if (gk.NBody > 0) Draws.Instanced(gkoBodyMesh, 0, mat, gkoBM, gk.NBody, null, ShadowCastingMode.Off, true);
            if (gk.NTongue > 0) Draws.Instanced(gkoTongueMesh, 0, mat, gkoTM, gk.NTongue, null, ShadowCastingMode.Off, true);
            if (gk.NFly > 0)
            {
                var f = gk.FlyAt;
                Draws.One(gkoFlyMesh, Matrix4x4.TRS(LandView.ToWorld(f[0], f[1], f[2]), Quaternion.AngleAxis(-(float)f[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)f[4]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
        }

        // updateLtr499's drawing (z mirrored): the shell turned (waddling as it walks), sunk as it pulls in; on it the head moved out
        // or in, tipped down to nibble and sized, and the legs squashed into the shell. No shadows cast, as in the prototype
        void LeopardTortoiseHide()
        {
            var lt = View.LeopardTortoise;
            if (lt == null || ltrBodyMesh == null || ltrHeadMesh == null || ltrLegsMesh == null) return;
            lt.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!lt.Shown) return;
            var b = YzxTRS(lt.BodyAt);
            Draws.One(ltrBodyMesh, b, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            Draws.One(ltrHeadMesh, b * Matrix4x4.TRS(new Vector3((float)lt.HeadAt[0], .04f, 0), Quaternion.AngleAxis((float)lt.HeadAt[1] * Mathf.Rad2Deg, Vector3.forward), Vector3.one * (float)lt.HeadAt[2]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            Draws.One(ltrLegsMesh, b * Matrix4x4.TRS(new Vector3(0, .04f, 0), Quaternion.identity, new Vector3(1, (float)lt.LegY, 1)), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // updateWtn500's drawing (z mirrored: turned about y and x the other way, about z as it is, the wings' offsets across mirrored):
        // the two terns (tipped as they hover); two beating wings on each in flight; the fish on the bill of the one bringing them;
        // the bare twig and the egg. No shadows cast, as in the prototype
        void WhiteTernsNest()
        {
            var wn = View.WhiteTerns;
            if (wn == null || wtnBodyMesh == null || wtnWingMesh == null || wtnFishMesh == null || wtnTwigMesh == null || wtnEggMesh == null) return;
            wn.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!wn.Shown) return;
            for (int k = 0; k < wn.NBird; k++) wtnBM[k] = YzxTRS(wn.BirdAt[k]);
            for (int k = 0; k < wn.NWing; k++)
                wtnWM[k] = wtnBM[wn.WingOf[k]] * Matrix4x4.TRS(new Vector3(0, .04f, -(float)wn.WingZ[k]), Quaternion.AngleAxis(-(float)wn.WingA[k] * Mathf.Rad2Deg, Vector3.right), Vector3.one);
            if (wn.NBird > 0) Flown(wtnBodyMesh, wtnBM, wn.NBird, wtnWM, wn.NWing, ShadowCastingMode.Off);
            if (wn.NWing > 0) Draws.Instanced(wtnWingMesh, 0, mat, wtnWM, wn.NWing, null, ShadowCastingMode.Off, true);
            if (wn.NFish > 0) Draws.One(wtnFishMesh, wtnBM[wn.FishOf] * Matrix4x4.Translate(new Vector3(.088f, .044f, 0)), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            Draws.One(wtnTwigMesh, YzxTRS(wn.TwigAt), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            var g = wn.EggAt;
            Draws.One(wtnEggMesh, Matrix4x4.TRS(LandView.ToWorld(g[0], g[1], g[2]), Quaternion.identity, Vector3.one * (float)g[3]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // updateEgr495's drawing (z mirrored: turned about y and x the other way, about z as it is, the wings' offsets across
        // mirrored): the four egrets (pitched as they peck), two beating wings on each in the air. Drawn after the elephants have
        // moved this frame, as in the prototype's loop. No shadows cast, as in the prototype
        void CattleEgretsRide()
        {
            var eg = View.CattleEgrets;
            if (eg == null || egrBodyMesh == null || egrWingMesh == null) return;
            eg.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!eg.Shown) return;
            for (int k = 0; k < eg.NBird; k++) egrBM[k] = YzxTRS(eg.BirdAt[k]);
            for (int k = 0; k < eg.NWing; k++)
                egrWM[k] = egrBM[eg.WingOf[k]] * Matrix4x4.TRS(new Vector3(0, .085f, -(float)eg.WingZ[k]), Quaternion.AngleAxis(-(float)eg.WingA[k] * Mathf.Rad2Deg, Vector3.right), Vector3.one);
            if (eg.NBird > 0) Flown(egrBodyMesh, egrBM, eg.NBird, egrWM, eg.NWing, ShadowCastingMode.Off);
            if (eg.NWing > 0) Draws.Instanced(egrWingMesh, 0, mat, egrWM, eg.NWing, null, ShadowCastingMode.Off, true);
        }

        // updateDrg501's drawing (z mirrored: turned about y and x the other way, about z as it is, the offsets across mirrored, the
        // grub in the bill turned a quarter about y the other way): the drongo (tipped as it calls, picks, eats and flicks its tail),
        // two beating wings in flight, the stick, and the grub on the ground or in the bill. Drawn after the meerkats and the
        // tortoise have moved this frame, as in the prototype's loop. No shadows cast, as in the prototype
        void DrongoTrick()
        {
            var dg = View.Drongo;
            if (dg == null || drgBodyMesh == null || drgWingMesh == null || drgStickMesh == null || drgGrubMesh == null) return;
            dg.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!dg.Shown) return;
            var b = YzxTRS(dg.BirdAt);
            Draws.One(Forge.Aloft(drgBodyMesh, dg.NWing > 0), b, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < dg.NWing; k++)
                Draws.One(drgWingMesh, b * Matrix4x4.TRS(new Vector3(0, .042f, -(float)dg.WingZ[k]), Quaternion.AngleAxis(-(float)dg.WingA[k] * Mathf.Rad2Deg, Vector3.right), Vector3.one), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            Draws.One(drgStickMesh, YzxTRS(dg.StickAt), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (dg.Grub == 1) Draws.One(drgGrubMesh, YzxTRS(dg.GrubAt), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            else if (dg.Grub == 2)
                Draws.One(drgGrubMesh, b * Matrix4x4.TRS(new Vector3(.072f, .038f, 0), Quaternion.AngleAxis(-90, Vector3.up), Vector3.one * (float)(dg.GrubSh / Drongo.SIZE)), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // updateDrm502's drawing (z mirrored: turned about y and x the other way, about z as it is): the plover, bobbing as it walks
        // and runs, pitched as it probes, its head shaken about x. Drawn after the ghost crabs have moved this frame, as in the
        // prototype's loop. No shadows cast, as in the prototype
        void CrabPloverHunt()
        {
            var dm = View.CrabPlover;
            if (dm == null || drmBodyMesh == null) return;
            dm.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!dm.Shown) return;
            Draws.One(drmBodyMesh, YzxTRS(dm.BirdAt), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // updateOxp503's drawing (z mirrored: a rider's three.js matrix mirrored on both sides; a flyer turned about y and x the other
        // way, about z as it is, the wings' offsets across mirrored): the three birds on their zebras or in the air, two beating wings
        // on each flyer. Drawn after the zebras have moved this frame, as in the prototype's loop. No shadows cast, as in the prototype
        void OxpeckersRide()
        {
            var ox = View.Oxpeckers;
            if (ox == null || oxpBodyMesh == null || oxpWingMesh == null) return;
            ox.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!ox.Shown) return;
            for (int k = 0; k < ox.NBird; k++) oxpBM[k] = ox.Flying[k] ? YzxTRS(ox.FlyAt[k]) : ThreeM(ox.RideM[k]);
            for (int k = 0; k < ox.NWing; k++)
                oxpWM[k] = oxpBM[ox.WingOf[k]] * Matrix4x4.TRS(new Vector3(0, .026f, -(float)ox.WingZ[k]), Quaternion.AngleAxis(-(float)ox.WingA[k] * Mathf.Rad2Deg, Vector3.right), Vector3.one);
            if (ox.NBird > 0) Flown(oxpBodyMesh, oxpBM, ox.NBird, oxpWM, ox.NWing, ShadowCastingMode.Off);
            if (ox.NWing > 0) Draws.Instanced(oxpWingMesh, 0, mat, oxpWM, ox.NWing, null, ShadowCastingMode.Off, true);
        }

        // updateRfh504's drawing (z mirrored: turned about y the other way, about z as it is, the parts' places across mirrored): the
        // heron's body, bobbing as it wades; on it the two legs swung, the neck on its pivot and on that the head; a fish held in the
        // bill, the darting fish, the splash rings (see-through). Drawn after the mudskippers have moved this frame, as in the
        // prototype's loop. No shadows cast, as in the prototype
        void ReefHeronWade()
        {
            var rf = View.ReefHeron;
            if (rf == null || rfhBodyMesh == null || rfhNeckMesh == null || rfhHeadMesh == null || rfhLegMesh == null || rfhFishMesh == null || rfhRingMesh == null) return;
            rf.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!rf.Shown) return;
            var body = YzxTRS(rf.BodyAt);
            Draws.One(rfhBodyMesh, body, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            for (int q = 0; q < 2; q++)
                Draws.One(rfhLegMesh, body * Matrix4x4.TRS(new Vector3(0, .1f, q == 0 ? -.012f : .012f), Quaternion.AngleAxis((float)rf.LegA[q] * Mathf.Rad2Deg, Vector3.forward), Vector3.one),
                    mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            var neck = body * Matrix4x4.TRS(new Vector3(.045f, .145f, 0), Quaternion.AngleAxis((float)rf.NeckA * Mathf.Rad2Deg, Vector3.forward), Vector3.one);
            Draws.One(rfhNeckMesh, neck, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            var head = neck * Matrix4x4.TRS(new Vector3(.09f, 0, 0), Quaternion.AngleAxis((float)rf.HeadA * Mathf.Rad2Deg, Vector3.forward), Vector3.one);
            Draws.One(rfhHeadMesh, head, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (rf.FishHeld)
                Draws.One(rfhFishMesh, head * Matrix4x4.TRS(new Vector3(.07f, -.004f, 0), Quaternion.AngleAxis(-(90 + .3f * Mathf.Rad2Deg), Vector3.up), Vector3.one),
                    mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < rf.NDart; k++) Draws.One(rfhFishMesh, YzxTRS(rf.DartAt[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < rf.NRing; k++)
            {
                var g = rf.RingAt[k];
                Draws.One(rfhRingMesh, Matrix4x4.TRS(LandView.ToWorld(g[0], g[1], g[2]), Quaternion.identity, new Vector3((float)g[3], (float)g[4], (float)g[3])), rfhRingMat != null ? rfhRingMat : mat,
                    0, null, 0, null, ShadowCastingMode.Off, false);
            }
        }

        // updateOtc505's drawing (z mirrored: turned about y and x the other way, about z as it is, the parts' places across mirrored):
        // the two foxes' bodies (pitched as they pounce); the legs of a fox that is up, swung as it moves and folded as it lies down;
        // the heads turned, pitched and cocked. Drawn after the aardvark has moved this frame, as in the prototype's loop. No shadows
        // cast, as in the prototype
        void BatEaredFoxesHunt()
        {
            var ot = View.BatEaredFoxes;
            if (ot == null || otcBodyMesh == null || otcLegMesh == null || otcHeadMesh == null) return;
            ot.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!ot.Shown) return;
            for (int k = 0; k < ot.NFox; k++)
            {
                otcBM[k] = YzxTRS(ot.BodyAt[k]);
                var h = ot.HeadAt[k];
                otcHM[k] = otcBM[k] * Matrix4x4.TRS(new Vector3(.085f, .135f, 0), Quaternion.AngleAxis(-(float)h[0] * Mathf.Rad2Deg, Vector3.up)
                    * Quaternion.AngleAxis((float)h[1] * Mathf.Rad2Deg, Vector3.forward) * Quaternion.AngleAxis(-(float)h[2] * Mathf.Rad2Deg, Vector3.right), Vector3.one);
            }
            for (int k = 0; k < ot.NLeg; k++)
            {
                var l = ot.LegAt[k];
                otcLM[k] = otcBM[ot.LegOf[k]] * Matrix4x4.TRS(new Vector3((float)l[0], .08f, -(float)l[1]), Quaternion.AngleAxis((float)l[2] * Mathf.Rad2Deg, Vector3.forward), Vector3.one);
            }
            if (ot.NFox > 0)
            {
                Draws.Instanced(otcBodyMesh, 0, mat, otcBM, ot.NFox, null, ShadowCastingMode.Off, true);
                Draws.Instanced(otcHeadMesh, 0, mat, otcHM, ot.NFox, null, ShadowCastingMode.Off, true);
            }
            if (ot.NLeg > 0) Draws.Instanced(otcLegMesh, 0, mat, otcLM, ot.NLeg, null, ShadowCastingMode.Off, true);
        }

        // updateNod506's drawing (z mirrored: turned about y and x the other way, about z as it is, the wings' places across mirrored):
        // the five noddies (preening afloat, pitched as they fly and dip), two beating wings on each one off the water, a fish in the
        // bill of each that caught one. Drawn after the tuna have moved this frame, as in the prototype's loop. No shadows cast, as in
        // the prototype
        void BrownNoddiesFlutter()
        {
            var nd = View.BrownNoddies;
            if (nd == null || nodBodyMesh == null || nodWingMesh == null || nodFishMesh == null) return;
            nd.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!nd.Shown) return;
            for (int k = 0; k < nd.NBird; k++) nodBM[k] = YzxTRS(nd.BodyAt[k]);
            for (int k = 0; k < nd.NWing; k++)
                nodWM[k] = nodBM[nd.WingOf[k]] * Matrix4x4.TRS(new Vector3(0, .038f, -(float)nd.WingZ[k]), Quaternion.AngleAxis(-(float)nd.WingA[k] * Mathf.Rad2Deg, Vector3.right), Vector3.one);
            for (int k = 0; k < nd.NFish; k++) nodFM[k] = nodBM[nd.FishOf[k]] * Matrix4x4.Translate(new Vector3(.082f, .038f, 0));
            if (nd.NBird > 0) Flown(nodBodyMesh, nodBM, nd.NBird, nodWM, nd.NWing, ShadowCastingMode.Off);
            if (nd.NWing > 0) Draws.Instanced(nodWingMesh, 0, mat, nodWM, nd.NWing, null, ShadowCastingMode.Off, true);
            if (nd.NFish > 0) Draws.Instanced(nodFishMesh, 0, mat, nodFM, nd.NFish, null, ShadowCastingMode.Off, true);
        }

        // updatePgz507's drawing (z mirrored: turned about y and x the other way, about z as it is, the parts' places across mirrored):
        // the reed stick leaning to the water; the kingfisher on it or in the air (not while under the water), pitched as it hovers,
        // plunges and beats its fish; two whirring wings while it flies; the fish in its bill; the splash rings (the reef heron's
        // see-through material: the same 0xf4fbff at .65). Drawn after the black heron has moved this frame, as in the prototype's
        // loop. No shadows cast, as in the prototype
        void PiedKingfisherFish()
        {
            var pz = View.PiedKingfisher;
            if (pz == null || pgzBodyMesh == null || pgzWingMesh == null || pgzFishMesh == null || pgzStickMesh == null || pgzRingMesh == null) return;
            pz.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!pz.Shown) return;
            Draws.One(pgzStickMesh, YzxTRS(pz.StickAt), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (pz.BirdShown)
            {
                var body = YzxTRS(pz.BodyAt);
                Draws.One(Forge.Aloft(pgzBodyMesh, pz.NWing > 0), body, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                for (int k = 0; k < pz.NWing; k++)
                    Draws.One(pgzWingMesh, body * Matrix4x4.TRS(new Vector3(0, .045f, -(float)pz.WingZ[k]), Quaternion.AngleAxis(-(float)pz.WingA[k] * Mathf.Rad2Deg, Vector3.right), Vector3.one),
                        mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                if (pz.FishShown)
                    Draws.One(pgzFishMesh, body * Matrix4x4.TRS(new Vector3(.09f, .048f, 0), Quaternion.AngleAxis(-90, Vector3.up), Vector3.one), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            for (int k = 0; k < pz.NRing; k++)
            {
                var g = pz.RingAt[k];
                Draws.One(pgzRingMesh, Matrix4x4.TRS(LandView.ToWorld(g[0], g[1], g[2]), Quaternion.identity, new Vector3((float)g[3], (float)g[4], (float)g[3])), rfhRingMat != null ? rfhRingMat : mat,
                    0, null, 0, null, ShadowCastingMode.Off, false);
            }
        }

        // updateRmr508's drawing: the four remoras at their three.js matrices (on a shark's back or flank, or swimming beside it), z
        // mirrored. Drawn after the hammerheads have moved this frame, as in the prototype's loop. No shadows cast, as in the prototype
        void RemorasRide()
        {
            var rm = View.Remoras;
            if (rm == null || rmrBodyMesh == null) return;
            rm.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!rm.Shown || rm.NFish == 0) return;
            for (int k = 0; k < rm.NFish; k++) rmrBM[k] = ThreeM(rm.M[k]);
            Draws.Instanced(rmrBodyMesh, 0, mat, rmrBM, rm.NFish, null, ShadowCastingMode.Off, true);
        }

        // updateVrn509's drawing (z mirrored: turned about y and x the other way, about z as it is, the parts' places across mirrored):
        // the monitor's body, swaying as it waddles and rearing as it hisses; on it the head turned and pitched, the flicking tongue
        // stretched along it, the tail swung and the four legs swung and splayed; the flying dirt. Drawn after the mongooses have moved
        // this frame, as in the prototype's loop. No shadows cast, as in the prototype
        void NileMonitorRaid()
        {
            var vr = View.NileMonitor;
            if (vr == null || vrnBodyMesh == null || vrnHeadMesh == null || vrnTailMesh == null || vrnLegMesh == null || vrnTongueMesh == null || vrnDirtMesh == null) return;
            vr.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!vr.Shown) return;
            var body = YzxTRS(vr.BodyAt);
            Draws.One(vrnBodyMesh, body, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            var head = body * Matrix4x4.TRS(new Vector3(.13f, .06f, 0), Quaternion.AngleAxis(-(float)vr.HeadY * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)vr.HeadZ * Mathf.Rad2Deg, Vector3.forward), Vector3.one);
            Draws.One(vrnHeadMesh, head, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (vr.TongueShown)
                Draws.One(vrnTongueMesh, head * Matrix4x4.TRS(new Vector3(.15f, -.006f, 0), Quaternion.identity, new Vector3((float)vr.TongueS, 1, 1)), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            Draws.One(vrnTailMesh, body * Matrix4x4.TRS(new Vector3(-.13f, .045f, 0), Quaternion.AngleAxis(-(float)vr.TailY * Mathf.Rad2Deg, Vector3.up), Vector3.one), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            for (int q = 0; q < 4; q++)
            {
                var L = NileMonitor.LEGS[q]; var a = vr.LegAt[q];
                vrnLM[q] = body * Matrix4x4.TRS(new Vector3((float)L[0], .05f, -(float)L[1]), Quaternion.AngleAxis(-(float)a[0] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)a[1] * Mathf.Rad2Deg, Vector3.right), Vector3.one);
            }
            Draws.Instanced(vrnLegMesh, 0, mat, vrnLM, 4, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < vr.NDirt; k++) { var p = vr.DirtAt[k]; vrnDM[k] = Matrix4x4.TRS(LandView.ToWorld(p[0], p[1], p[2]), Quaternion.identity, Vector3.one * (float)p[3]); }
            if (vr.NDirt > 0) Draws.Instanced(vrnDirtMesh, 0, mat, vrnDM, vr.NDirt, null, ShadowCastingMode.Off, true);
        }

        // updatePsk510's drawing (z mirrored: turned about y and x the other way, about z as it is): the four sanderlings, pitched as
        // they probe and run; the foam along the wave's edge, turned along it; the sheet of water at its three.js matrices (the
        // see-through 0xc4ecee at .55). Drawn after the turnstones have moved this frame, as in the prototype's loop. No shadows cast,
        // as in the prototype
        void SanderlingsRun()
        {
            var ps = View.Sanderlings;
            if (ps == null || pskBirdMesh == null || pskFoamMesh == null || pskWaterMesh == null) return;
            ps.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!ps.Shown) return;
            for (int k = 0; k < ps.NBird; k++) pskBM[k] = Aside(ps.BirdAt[k][0], ps.BirdAt[k][2]) * YzxTRS(ps.BirdAt[k]);
            if (ps.NBird > 0) Draws.Instanced(pskBirdMesh, 0, mat, pskBM, ps.NBird, null, ShadowCastingMode.Off, true);
            if (pskLap != null)                                 // step U761
            {
                int n = Mathf.Min(ps.NFoam, lapAt.Length); if (n < 2) return; for (int k = 0; k < n; k++) { var f = ps.FoamAt[k]; lapAt[k][0] = f[0] + TerraMath.Wdx(f[0], f[2]); lapAt[k][1] = f[2] + TerraMath.Wdz(f[0], f[2]); }
                pskLap.Draw(lapAt, n, k => { double a = -.7 + 1.4 * (k + .5) / n; return .12 + System.Math.Max(0, ps.D0(a) - ps.Edge(a)); }, ps.Wd[0], ps.Wd[1], Shore, Mathf.Clamp01((float)(ps.FoamAt[0][5] * System.Math.Min(1, ps.Fo * 1.4)))); return;
            }
            for (int k = 0; k < ps.NFoam; k++)
            {
                var f = ps.FoamAt[k];
                pskFM[k] = Aside(f[0], f[2]) * Matrix4x4.TRS(LandView.ToWorld(f[0], f[1], f[2]), Quaternion.AngleAxis(-(float)f[3] * Mathf.Rad2Deg, Vector3.up), new Vector3((float)f[4], (float)f[5], (float)f[6]));
            }
            if (ps.NFoam > 0) Draws.Instanced(pskFoamMesh, 0, mat, pskFM, ps.NFoam, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < ps.NWater; k++) pskWM[k] = Aside(ps.WaterM[k][12], ps.WaterM[k][14]) * ThreeM(ps.WaterM[k]);
            if (ps.NWater > 0) Draws.Instanced(pskWaterMesh, 0, pskWaterMat != null ? pskWaterMat : mat, pskWM, ps.NWater, null, ShadowCastingMode.Off, false);
        }

        // updateOst511's drawing at its three.js matrices (z mirrored on both sides): each ostrich's body, pitched, and dropped as the
        // male sits; on it the neck bent down to graze or rocking as he dances, the two wings (the right one turned round) spread in
        // turn, and the two legs swung as they walk or folded as he sits. The male's meshes black and white, the female's grey-brown.
        // Drawn after the zebras have moved this frame, as in the prototype's loop. No shadows cast, as in the prototype
        void OstrichesGraze()
        {
            var os = View.Ostriches;
            if (os == null) return;
            foreach (var me in ostMeshes) if (me == null) return;
            os.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!os.Shown) return;
            for (int q = 0; q < os.NBird; q++)
            {
                int at = q * Ostriches.PARTS;
                Draws.One(ostMeshes[q * 4], ThreeM(os.M[at]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                Draws.One(ostMeshes[q * 4 + 1], ThreeM(os.M[at + 1]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                for (int k = 0; k < 2; k++)
                {
                    Draws.One(ostMeshes[q * 4 + 2], ThreeM(os.M[at + 2 + k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                    Draws.One(ostMeshes[q * 4 + 3], ThreeM(os.M[at + 4 + k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                }
            }
        }

        // updateGrn512's drawing: each pilot whale's body at its three.js matrix (z mirrored on both sides), rolled, turned and
        // pitched as it rises to blow or leaps; its fin on the back, stretched up by the whale's own height; its tail flukes beating
        // about z. The splashes of the blows and the falls as small see-through balls, the rings of the falls flat on the water,
        // widening. None casts a shadow, as in the prototype
        void PilotWhalesSwim()
        {
            var gw = View.PilotWhales;
            if (gw == null || grnBodyMesh == null || grnFinMesh == null || grnTailMesh == null || grnSplashMesh == null || grnRingMesh == null) return;
            gw.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!gw.Shown) return;
            for (int k = 0; k < gw.NWhale; k++)
            {
                Draws.One(grnBodyMesh, ThreeM(gw.M[k * 3]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                Draws.One(grnFinMesh, ThreeM(gw.M[k * 3 + 1]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                Draws.One(grnTailMesh, ThreeM(gw.M[k * 3 + 2]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            for (int k = 0; k < gw.NSplash; k++)
            {
                var p = gw.SplashAt[k]; float sz = (float)p[3];
                grnSM[k] = Matrix4x4.TRS(LandView.ToWorld(p[0], p[1], p[2]), Quaternion.identity, new Vector3(sz, sz, sz));
            }
            if (gw.NSplash > 0) Draws.Instanced(grnSplashMesh, 0, grnSprayMat != null ? grnSprayMat : mat, grnSM, gw.NSplash, null, ShadowCastingMode.Off, false);
            for (int k = 0; k < gw.NRing; k++)
            {
                var g = gw.RingAt[k]; float r3 = (float)g[3];
                Draws.One(grnRingMesh, Matrix4x4.TRS(LandView.ToWorld(g[0], g[1], g[2]), Quaternion.identity, new Vector3(r3, 1, r3)), grnRingMat != null ? grnRingMat : mat,
                    0, null, 0, null, ShadowCastingMode.Off, false);
            }
        }

        // updateHyn513's drawing at its three.js matrices (z mirrored on both sides): each hyena's body, dropped as it lies; on it the
        // head bent low as it slinks or raised as it faces the lioness; the four legs folded under it as it lies, or swung as it
        // walks and runs. Drawn after the lioness has moved this frame, as in the prototype's loop. No shadows cast, as in the prototype
        void HyenasSlink()
        {
            var hn = View.Hyenas;
            if (hn == null || hynBodyMesh == null || hynHeadMesh == null || hynLegMesh == null) return;
            hn.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!hn.Shown) return;
            for (int q = 0; q < hn.NHyena; q++)
            {
                Draws.One(hynBodyMesh, ThreeM(hn.B[q]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                Draws.One(hynHeadMesh, ThreeM(hn.Hm[q]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                for (int k = 0; k < 4; k++) Draws.One(hynLegMesh, ThreeM(hn.Lm[q * 4 + k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
        }

        // updateLrk514's drawing at its three.js matrices (z mirrored on both sides): each lorikeet's body, rolled over as it hangs
        // upside down, pitched as it hops or flies; its two wings only while it hops or flies, beating in flight. No shadows cast, as
        // in the prototype
        void LorikeetsWhirl()
        {
            var lk = View.Lorikeets;
            if (lk == null || lrkBodyMesh == null || lrkWingMesh == null) return;
            lk.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!lk.Shown) return;
            for (int k = 0; k < lk.NBird; k++) Draws.One(Forge.Aloft(lrkBodyMesh, Winged(lk.BodyM[k], lk.WingM, lk.NWing)), ThreeM(lk.BodyM[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < lk.NWing; k++) Draws.One(lrkWingMesh, ThreeM(lk.WingM[k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // updateDkd515's drawing at its three.js matrices (z mirrored on both sides): each dik-dik's body; on it the head, bent down
        // to nibble or raised to look, and the male's short horns on his head; the four legs swung as they shuffle, dash or walk.
        // Drawn after the giraffes have moved this frame, as in the prototype's loop. No shadows cast, as in the prototype
        void DikDiksBrowse()
        {
            var dk = View.DikDiks;
            if (dk == null || dkdBodyMesh == null || dkdHeadMesh == null || dkdHornsMesh == null || dkdLegMesh == null) return;
            dk.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!dk.Shown) return;
            for (int q = 0; q < dk.NDik; q++)
            {
                Draws.One(dkdBodyMesh, ThreeM(dk.B[q]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                Draws.One(dkdHeadMesh, ThreeM(dk.Hm[q]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                for (int k = 0; k < 4; k++) Draws.One(dkdLegMesh, ThreeM(dk.Lm[q * 4 + k]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            if (dk.NDik > 0) Draws.One(dkdHornsMesh, ThreeM(dk.Hm[0]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // updateFrb516's drawing at its three.js matrices (z mirrored on both sides): the frigate's body, banked and pitched; its two
        // long wings flapped and folded; the fish in its bill once caught, or falling while it is dropped. Drawn after the tropicbirds
        // have moved this frame (it moves them too), as in the prototype's loop. No shadows cast, as in the prototype
        void FrigateRobs()
        {
            var fr = View.FrigateRobber;
            if (fr == null || frbBodyMesh == null || frbWingRMesh == null || frbWingLMesh == null || frbFishMesh == null) return;
            fr.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!fr.Shown) return;
            Draws.One(frbBodyMesh, ThreeM(fr.BodyM), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            Draws.One(frbWingRMesh, ThreeM(fr.WingRM), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            Draws.One(frbWingLMesh, ThreeM(fr.WingLM), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (fr.FishShown) Draws.One(frbFishMesh, ThreeM(fr.FishM), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // three.js's matrix (16 numbers, column by column) as a Unity matrix with z mirrored on both sides: the entries with one z
        // index change sign
        // step U999: a bird whose wings are drawn is in the air (Forge.Aloft). Its wings hang on its body: which of a flock have some is told by their places
        const float SHOULDER = .11f;
        static bool Winged(double[] body, double[][] wings, int n)
        {
            double far = SHOULDER * SHOULDER * (body[0] * body[0] + body[1] * body[1] + body[2] * body[2]); for (int k = 0; k < n; k++) { double x = wings[k][12] - body[12], y = wings[k][13] - body[13], z = wings[k][14] - body[14]; if (x * x + y * y + z * z < far) return true; } return false;
        }
        static bool Spread(double[] body, double[][] wings, int n, double size)
        {
            double far = SHOULDER * SHOULDER * size * size; for (int k = 0; k < n; k++) { double x = wings[k][0] - body[0], y = wings[k][1] - body[1], z = wings[k][2] - body[2]; if (x * x + y * y + z * z < far) return true; } return false;
        }
        readonly Matrix4x4[] sits = new Matrix4x4[64], flies = new Matrix4x4[64];
        void Flown(Mesh body, Matrix4x4[] at, int n, Matrix4x4[] wings, int nw, ShadowCastingMode shadows)
        {
            int a = 0, b = 0; for (int k = 0; k < n && k < sits.Length; k++)
            {
                var m = at[k]; Vector3 p = m.GetColumn(3); float far = SHOULDER * SHOULDER * ((Vector3)m.GetColumn(0)).sqrMagnitude; bool up = false; for (int w = 0; w < nw && !up; w++) up = ((Vector3)wings[w].GetColumn(3) - p).sqrMagnitude < far; if (up) flies[b++] = m; else sits[a++] = m;
            }
            if (a > 0) Draws.Instanced(body, 0, mat, sits, a, null, shadows, true); if (b > 0) Draws.Instanced(Forge.Aloft(body, true), 0, mat, flies, b, null, shadows, true);
        }

        static Matrix4x4 ThreeM(double[] e)
        {
            var m = Matrix4x4.identity;
            m.m00 = (float)e[0]; m.m10 = (float)e[1]; m.m20 = -(float)e[2];
            m.m01 = (float)e[4]; m.m11 = (float)e[5]; m.m21 = -(float)e[6];
            m.m02 = -(float)e[8]; m.m12 = -(float)e[9]; m.m22 = (float)e[10];
            m.m03 = (float)e[12]; m.m13 = (float)e[13]; m.m23 = -(float)e[14];
            return m;
        }

        // [x, y, z, turn about y, about z, about x, size] (Euler YZX) as a Unity matrix, z mirrored
        static Matrix4x4 YzxTRS(double[] o) => Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up)
            * Quaternion.AngleAxis((float)o[4] * Mathf.Rad2Deg, Vector3.forward) * Quaternion.AngleAxis(-(float)o[5] * Mathf.Rad2Deg, Vector3.right), Vector3.one * (float)o[6]);

        // updateTts382's drawing (z mirrored: turned about y and x the other way, about z as it is, the parts' places on it mirrored):
        // the shell; on it the head pitched and the four legs swung and splayed. No shadows cast, as in the prototype
        void TortoiseWalk()
        {
            var tt = View.Tortoise;
            if (tt == null || ttsShellMesh == null || ttsHeadMesh == null || ttsLegMesh == null) return;
            tt.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!tt.Shown) return;
            var b = tt.BodyAt; var h = tt.HeadAt;
            var body = Matrix4x4.TRS(LandView.ToWorld(b[0], b[1], b[2]), Quaternion.AngleAxis(-(float)b[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)b[4]);
            Draws.One(ttsShellMesh, body, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            var head = body * Matrix4x4.TRS(new Vector3(0, (float)h[0], -(float)h[1]), Quaternion.AngleAxis(-(float)h[2] * Mathf.Rad2Deg, Vector3.right), Vector3.one * (float)h[3]);
            Draws.One(ttsHeadMesh, head, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < 4; k++)
            {
                var l = tt.LegAt[k];
                ttsLM[k] = body * Matrix4x4.TRS(new Vector3((float)l[0], (float)l[1], -(float)l[2]), Quaternion.AngleAxis(-(float)l[3] * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis((float)l[4] * Mathf.Rad2Deg, Vector3.forward), new Vector3(1, (float)l[5], 1));
            }
            Draws.Instanced(ttsLegMesh, 0, mat, ttsLM, 4, null, ShadowCastingMode.Off, true);
        }

        // updateKvl381's drawing (z mirrored: turned about y, then leaning about x, the other way): each plume in its colour (linear,
        // SmoothTint). No shadows cast, as in the prototype
        void SilverGrass()
        {
            var kv = View.FeatherGrass;
            if (kv == null || kvlMesh == null || mzvMat == null) return;
            kv.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (kv.NDrawn == 0) return;
            for (int k = 0; k < kv.NDrawn; k++)
            {
                var o = kv.At[k]; var c = kv.Col[k];
                kvlM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)o[4] * Mathf.Rad2Deg, Vector3.right), Vector3.one * (float)o[5]);
                kvlC[k] = new Vector4((float)c[0], (float)c[1], (float)c[2], 1);
            }
            kvlProps.Clear(); kvlProps.SetVectorArray(ColorId, kvlC);
            Draws.Instanced(kvlMesh, 0, mzvMat, kvlM, kv.NDrawn, kvlProps, ShadowCastingMode.Off, true);
        }

        // updateGey380's drawing (z mirrored): the rim and its pool, the column's puffs (pale blues in turn, SmoothTint), the drops
        // stretched up and the steam puffs a little flat. No shadows cast, as in the prototype
        void GeyserSpout()
        {
            var gy = View.Geyser;
            if (gy == null || geyRimMesh == null || geyColMesh == null || geyDropMesh == null || geySteamMesh == null || mzvMat == null) return;
            gy.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!gy.Shown) return;
            var r = gy.RimAt;
            geyRM[0] = Matrix4x4.TRS(LandView.ToWorld(r[0], r[1], r[2]), Quaternion.identity, new Vector3((float)r[3], (float)r[4], (float)r[5]));
            Draws.Instanced(geyRimMesh, 0, mat, geyRM, 1, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < gy.NCol; k++)
            {
                var o = gy.ColAt[k]; var c = Lin(Geyser.COL[k % 2]);
                geyCM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.identity, new Vector3((float)o[3], (float)o[4], (float)o[5]));
                geyCC[k] = new Vector4(c.r, c.g, c.b, 1);
            }
            if (gy.NCol > 0)
            {
                geyCProps.Clear(); geyCProps.SetVectorArray(ColorId, geyCC);
                Draws.Instanced(geyColMesh, 0, mzvMat, geyCM, gy.NCol, geyCProps, ShadowCastingMode.Off, true);
            }
            for (int k = 0; k < gy.NDrop; k++)
            {
                var o = gy.DropAt[k]; float s = (float)o[3];
                geyDM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.identity, new Vector3(s, s * 1.5f, s));
            }
            if (gy.NDrop > 0) Draws.Instanced(geyDropMesh, 0, mat, geyDM, gy.NDrop, null, ShadowCastingMode.Off, true);
            if (Fluffy) { for (int k = 0; k < gy.NSteam; k++) { var o = gy.SteamAt[k]; smokeView.Soft(o[0], o[1], o[2], gy.Whole[k], gy.Part[k], Color.white, .8f, k + 9); } return; }
            for (int k = 0; k < gy.NSteam; k++)
            {
                var o = gy.SteamAt[k]; float s = (float)o[3];
                geySM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.identity, new Vector3(s, s * .85f, s));
            }
            if (gy.NSteam > 0) Draws.Instanced(geySteamMesh, 0, mat, geySM, gy.NSteam, null, ShadowCastingMode.Off, true);
        }

        // brkTex: the brook's streaks, a 32 × 128 canvas (#5d9cc2, 30 light streaks laid over it, each a little see-through), its
        // colours taken as they are (three.js leaves a canvas texture's alone, as a linear texture does); the canvas flipped, so its
        // first row is the texture's last; repeating
        static Texture2D BrookStreaks()
        {
            var px = new double[32 * 128 * 3];
            for (int k = 0; k < 32 * 128; k++) { px[k * 3] = 0x5d; px[k * 3 + 1] = 0x9c; px[k * 3 + 2] = 0xc2; }
            for (int q = 0; q < 30; q++)
            {
                double a = q % 3 != 0 ? .32 : .62;
                var c = q % 3 != 0 ? new double[] { 255, 255, 255 } : new double[] { 225, 242, 255 };
                int x0 = 1 + q * 13 % 29, y0 = q * 37 % 128, x1 = Mathf.Min(32, x0 + 2 + q % 2), y1 = Mathf.Min(128, y0 + 8 + q * 7 % 20);
                for (int y = y0; y < y1; y++)
                    for (int x = x0; x < x1; x++)
                        for (int e = 0; e < 3; e++) { int o = (y * 32 + x) * 3 + e; px[o] = System.Math.Round(c[e] * a + px[o] * (1 - a)); }
            }
            var cols = new Color32[32 * 128];
            for (int y = 0; y < 128; y++)
                for (int x = 0; x < 32; x++)
                {
                    int o = (y * 32 + x) * 3;
                    cols[(127 - y) * 32 + x] = new Color32((byte)px[o], (byte)px[o + 1], (byte)px[o + 2], 255);
                }
            var tex = new Texture2D(32, 128, TextureFormat.RGBA32, true, true) { name = "brook streaks", wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Trilinear };
            tex.SetPixels32(cols); tex.Apply(true, true);
            return tex;
        }

        // updateBrk353's drawing (z mirrored, so each triangle is wound the other way): the ribbon, laid out again when the brook is,
        // its streaks scrolling down (brkTex.offset.y); the foam puffs turned about x, then y, the other way. No shadows cast
        BrookView brookBed;
        void BrookFlow()
        {
            var br = View.Brook;
            if (br == null || brookMat == null || brookFoamMesh == null || brookFoamMat == null) return;
            br.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!br.Shown) return;
            if (brookBed == null && View.Land.ArtRevision >= 455 && Shader.Find("TerraMir/Stream") is Shader stream) brookBed = new BrookView(stream);
            if (brookBed != null) { brookBed.Draw(View, mat); return; }   // step U891
            if (brookMeshV != br.MeshV)
            {
                brookMeshV = br.MeshV;
                if (brookMesh == null) { brookMesh = new Mesh { name = "brook" }; brookMesh.MarkDynamic(); }
                int n = br.Pos.Length / 3;
                var v = new Vector3[n]; var uv = new Vector2[n]; var tri = new int[br.Ind.Length];
                for (int k = 0; k < n; k++) { v[k] = LandView.ToWorld(br.Pos[k * 3], br.Pos[k * 3 + 1], br.Pos[k * 3 + 2]); uv[k] = new Vector2((float)br.Uv[k * 2], (float)br.Uv[k * 2 + 1]); }
                for (int k = 0; k < tri.Length; k += 3) { tri[k] = br.Ind[k]; tri[k + 1] = br.Ind[k + 2]; tri[k + 2] = br.Ind[k + 1]; }
                brookMesh.Clear(); brookMesh.vertices = v; brookMesh.uv = uv; brookMesh.triangles = tri; brookMesh.RecalculateNormals(); brookMesh.RecalculateBounds();
            }
            brookMat.mainTextureOffset = new Vector2(0, (float)br.TexV);
            Draws.One(brookMesh, Matrix4x4.identity, brookMat, 0, null, 0, null, ShadowCastingMode.Off, false);
            for (int k = 0; k < br.NFoam; k++)
            {
                var f = br.FoamAt[k];
                brookFM[k] = Matrix4x4.TRS(LandView.ToWorld(f[0], f[1], f[2]), Quaternion.AngleAxis(-(float)f[3] * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis(-(float)f[4] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)f[5]);
            }
            if (br.NFoam > 0) Draws.Instanced(brookFoamMesh, 0, brookFoamMat, brookFM, br.NFoam, null, ShadowCastingMode.Off, false);
        }

        // updateOsm379's drawing (z mirrored): the body and the 24 arm segments in the octopus's colour (linear, SmoothTint), the ink
        // puffs squashed
        void OctopusInk()
        {
            var oc = View.Octopus;
            if (oc == null || osmMesh == null || osmArmMesh == null || osmInkMesh == null || mzvMat == null) return;
            oc.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!oc.Shown) return;
            var col = new Vector4((float)oc.Col[0], (float)oc.Col[1], (float)oc.Col[2], 1);
            osmBC[0] = col;
            for (int k = 0; k < Octopus.ARMS; k++) osmAC[k] = col;
            var b = oc.BodyAt;
            osmBM[0] = Matrix4x4.TRS(LandView.ToWorld(b[0], b[1], b[2]), Quaternion.AngleAxis(-(float)b[3] * Mathf.Rad2Deg, Vector3.up), new Vector3((float)b[4], (float)b[5], (float)b[4]));
            osmBProps.Clear(); osmBProps.SetVectorArray(ColorId, osmBC);
            Draws.Instanced(osmMesh, 0, mzvMat, osmBM, 1, osmBProps, ShadowCastingMode.Off, true);
            for (int k = 0; k < Octopus.ARMS; k++)
            {
                var a = oc.ArmAt[k];
                osmAM[k] = Matrix4x4.TRS(LandView.ToWorld(a[0], a[1], a[2]), Quaternion.AngleAxis(-(float)a[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)a[4] * Mathf.Rad2Deg, Vector3.right), Vector3.one * (float)a[5]);
            }
            osmAProps.Clear(); osmAProps.SetVectorArray(ColorId, osmAC);
            Draws.Instanced(osmArmMesh, 0, mzvMat, osmAM, Octopus.ARMS, osmAProps, ShadowCastingMode.Off, true);
            for (int k = 0; k < oc.NInk; k++)
            {
                var g = oc.InkAt[k]; float s = (float)g[3];
                osmIM[k] = Matrix4x4.TRS(LandView.ToWorld(g[0], g[1], g[2]), Quaternion.identity, new Vector3(s, s * .75f, s));
            }
            if (oc.NInk > 0) Draws.Instanced(osmInkMesh, 0, mat, osmIM, oc.NInk, null, ShadowCastingMode.Off, true);
        }

        // updateRha390's drawing (z mirrored): the male, his legs on him at (∓ .05, .24, 0) swung about x, and the chicks
        void RheaRun()
        {
            var rh = View.Rheas;
            if (rh == null || rhaMesh == null || rhaLegMesh == null || rhaChickMesh == null) return;
            rh.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!rh.Shown) return;
            var mm = YawPitch(rh.MaleAt);
            Draws.One(rhaMesh, mm, mat, 0, null, 0, null, ShadowCastingMode.On, true);
            float sw = (float)rh.Swing * Mathf.Rad2Deg;
            rhaLM[0] = mm * Matrix4x4.TRS(new Vector3(-.05f, .24f, 0), Quaternion.AngleAxis(-sw, Vector3.right), Vector3.one);
            rhaLM[1] = mm * Matrix4x4.TRS(new Vector3(.05f, .24f, 0), Quaternion.AngleAxis(sw, Vector3.right), Vector3.one);
            Draws.Instanced(rhaLegMesh, 0, mat, rhaLM, 2, null, ShadowCastingMode.On, true);
            for (int k = 0; k < Rheas.N; k++) rhaCM[k] = YawPitch(rh.ChickAt[k]);
            Draws.Instanced(rhaChickMesh, 0, mat, rhaCM, Rheas.N, null, ShadowCastingMode.On, true);
        }

        // updateDrf378's drawing (z mirrored): the four birds turned about y, then pitched about x; the male's feather ball the same
        void BustardMeadow()
        {
            var br = View.Bustards;
            if (br == null || drfMesh == null || drfPuffMesh == null) return;
            br.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!br.Shown) return;
            for (int k = 0; k < Bustards.N; k++) drfM[k] = YawPitch(br.At[k]);
            Draws.Instanced(drfMesh, 0, mat, drfM, Bustards.N, null, ShadowCastingMode.On, true);
            if (br.PuffShown) Draws.One(drfPuffMesh, YawPitch(br.PuffAt), mat, 0, null, 0, null, ShadowCastingMode.On, true);
        }

        // [x, y, z, turn about y, pitch about x (YXZ), size] in the prototype's frame to a Unity matrix
        static Matrix4x4 YawPitch(double[] o) =>
            Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)o[4] * Mathf.Rad2Deg, Vector3.right), Vector3.one * (float)o[5]);

        // updateCpb389's drawing (z mirrored): the bodies, each head on its body at (0, .24, -.2) turned about y, then about x; the bird,
        // and while it flies its wings on it at (0, .055, 0) turned about z
        void CapybaraSwim()
        {
            var cb = View.Capybaras;
            if (cb == null || cpbMesh == null || cpbHeadMesh == null || cpbBirdMesh == null || cpbWRMesh == null || cpbWLMesh == null) return;
            cb.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            int n = cb.NDrawn;
            if (n == 0) return;
            for (int k = 0; k < n; k++)
            {
                var o = cb.BodyAt[k]; var h = cb.HeadAt[k];
                cpbBM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)o[4]);
                cpbHM[k] = cpbBM[k] * Matrix4x4.TRS(new Vector3(0, .24f, -.2f), Quaternion.AngleAxis(-(float)h[0] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)h[1] * Mathf.Rad2Deg, Vector3.right), Vector3.one);
            }
            Draws.Instanced(cpbMesh, 0, mat, cpbBM, n, null, ShadowCastingMode.On, true);
            Draws.Instanced(cpbHeadMesh, 0, mat, cpbHM, n, null, ShadowCastingMode.On, true);
            if (!cb.BirdShown) return;
            var b = cb.BirdAt;
            var bm = Matrix4x4.TRS(LandView.ToWorld(b[0], b[1], b[2]), Quaternion.AngleAxis(-(float)b[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)Capybaras.BIRD_S);
            Draws.One(Forge.Aloft(cpbBirdMesh, cb.WingsShown), bm, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (!cb.WingsShown) return;
            var wm = bm * Matrix4x4.Translate(new Vector3(0, .055f, 0));
            float fa = (float)cb.Flap * Mathf.Rad2Deg;
            Draws.One(cpbWRMesh, wm * Matrix4x4.Rotate(Quaternion.AngleAxis(fa, Vector3.forward)), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            Draws.One(cpbWLMesh, wm * Matrix4x4.Rotate(Quaternion.AngleAxis(-fa, Vector3.forward)), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // updateLts388's drawing (z mirrored: turns about y and x go the other way, about z the same): floating leaves, raised cups on
        // stalks, the flower heads' stalks (a unit box stood on its foot, stretched), petals and seed pods; the drop unlit
        void LotusLake()
        {
            var lt = View.Lotuses;
            if (lt == null || ltsPadMesh == null || ltsCupMesh == null || ltsStkMesh == null || ltsPetMesh == null || ltsRecMesh == null) return;
            lt.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            for (int k = 0; k < lt.NPad; k++)
            {
                var o = lt.PadAt[k];
                ltsPM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)o[4]);
            }
            if (lt.NPad > 0) Draws.Instanced(ltsPadMesh, 0, mat, ltsPM, lt.NPad, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < lt.NCup; k++)
            {
                var o = lt.CupAt[k];
                ltsCM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)o[4] * Mathf.Rad2Deg, Vector3.right), Vector3.one * (float)o[5]);
            }
            if (lt.NCup > 0) Draws.Instanced(ltsCupMesh, 0, mat, ltsCM, lt.NCup, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < lt.NStk; k++)
            {
                var o = lt.StkAt[k];
                ltsSM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis((float)o[4] * Mathf.Rad2Deg, Vector3.forward), new Vector3(1, (float)o[5], 1));
            }
            if (lt.NStk > 0) Draws.Instanced(ltsStkMesh, 0, mat, ltsSM, lt.NStk, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < lt.NPet; k++)
            {
                var o = lt.PetAt[k];
                ltsTM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)o[4] * Mathf.Rad2Deg, Vector3.right), Vector3.one * (float)o[5]);
            }
            if (lt.NPet > 0) Draws.Instanced(ltsPetMesh, 0, mat, ltsTM, lt.NPet, null, ShadowCastingMode.Off, true);
            for (int k = 0; k < lt.NRec; k++)
            {
                var o = lt.RecAt[k];
                ltsRM[k] = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)o[4]);
            }
            if (lt.NRec > 0) Draws.Instanced(ltsRecMesh, 0, mat, ltsRM, lt.NRec, null, ShadowCastingMode.Off, true);
            if (lt.DropShown && ltsDropMesh != null && ltsDropMat != null)
                Draws.One(ltsDropMesh, Matrix4x4.TRS(LandView.ToWorld(lt.DropAt[0], lt.DropAt[1], lt.DropAt[2]), Quaternion.identity, Vector3.one), ltsDropMat, 0, null, 0, null, ShadowCastingMode.Off, false);
        }

        // updateCloudSh245's drawing (z mirrored: turns the other way; the quad's v runs with Unity's z, so the map lies mirrored as
        // the world does): each shadow a flat quad turned and stretched (length along x, width along z), dark, over everything
        void Overcast()
        {
            var cs = View.CloudShadows;
            if (cs == null || cshMats == null || cshQuad == null) return;
            cs.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            var cc = Lin(CloudShadows.COLOR);
            for (int k = 0; k < CloudShadows.N; k++)
            {
                if (!cs.Shown[k]) continue;
                var o = cs.At[k];
                cshMats[k].SetVector(ColorId, new Vector4(cc.r, cc.g, cc.b, (float)o[6]));
                var m = Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up), new Vector3((float)o[4], 1, (float)o[5]));
                Draws.One(cshQuad, m, cshMats[k], 0, null, 0, null, ShadowCastingMode.Off, false);
            }
        }

        // pozTex: 64 × 16, white, a gradient along it (clear, .95 at .3, .8 at .65, clear), its alpha times a sine across it
        static Texture2D PozTex()
        {
            var tx = new Texture2D(64, 16, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var px = new Color[64 * 16];
            for (int j = 0; j < 16; j++)
            {
                float f = Mathf.Sin(Mathf.PI * (j + .5f) / 16);
                for (int i = 0; i < 64; i++)
                {
                    float u = (i + .5f) / 64, a = u < .3f ? .95f * u / .3f : u < .65f ? .95f + (.8f - .95f) * (u - .3f) / .35f : .8f * (1 - u) / .35f;
                    px[j * 64 + i] = new Color(1, 1, 1, a * f);
                }
            }
            tx.SetPixels(px); tx.Apply();
            return tx;
        }

        // updateBrk323's drawing (z mirrored: turns the other way): each crest and foam patch a soft quad flat on the water, turned
        // with its cap, stretched to its length and width; the foam under the crests. No shadows, as in the prototype
        void Froth()
        {
            var wc = View.Whitecaps;
            if (wc == null || brkQuad == null || brkCrestMat == null) return;
            wc.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            for (int pass = 0; pass < 2; pass++)
            {
                var list = pass == 0 ? wc.Foam : wc.Crest; int n = pass == 0 ? wc.NFoam : wc.NCrest; var m = pass == 0 ? brkFoamMat : brkCrestMat;
                for (int k = 0; k < n; k++)
                {
                    var o = list[k];
                    Draws.One(brkQuad, Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up), new Vector3((float)o[4] * (brkTorn ? 1.25f : 1), 1, (float)o[5] * (!brkTorn ? 1 : pass == 0 ? 1.8f : 2.6f))), m, 0, null, 0, null, ShadowCastingMode.Off, false);
                }
            }
        }

        // updateTch332's drawing (z mirrored: turns the other way): the cloud at its warped place, turned along its path, at its size,
        // without shadows; the two veils (open cylinders) from the ground to the cloud; the streaks at their places; the rings flat
        // on the water, growing. The streaks, veils and rings are see-through and cast no shadows, as in the prototype
        void Drizzle()
        {
            var sh = View.PassingShower;
            if (sh == null || tchCloudMesh == null || tchStreakMesh == null || tchVeilMesh == null || tchRingMesh == null || tchRainMat == null) return;
            sh.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (sh.CloudShown && View.Land.ArtRevision < 455)
            {
                var c = sh.CloudAt;
                Draws.One(tchCloudMesh, Matrix4x4.TRS(LandView.ToWorld(c[0], c[1], c[2]), Quaternion.AngleAxis(-(float)c[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)c[4]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            for (int k = 0; k < sh.NVeil; k++)
            {
                var v = sh.VeilAt[k];
                tchVM[k] = Matrix4x4.TRS(LandView.ToWorld(v[0], v[1], v[2]), Quaternion.identity, new Vector3((float)v[3], (float)v[4], (float)v[3]));
            }
            if (sh.NVeil > 0 && View.Land.ArtRevision < 455) Draws.Instanced(tchVeilMesh, 0, tchVeilMat, tchVM, sh.NVeil, null, ShadowCastingMode.Off, false);
            for (int k = 0; k < sh.NStreaks; k++)
            {
                var p = sh.StreakAt[k];
                tchSM[k] = Matrix4x4.Translate(LandView.ToWorld(p[0], p[1], p[2]));
            }
            if (View.Land.ArtRevision >= 455) return;      // step U1136: WeatherView draws the rain under it
            if (sh.NStreaks > 0) Draws.Instanced(tchStreakMesh, 0, tchRainMat, tchSM, sh.NStreaks, null, ShadowCastingMode.Off, false);
            for (int k = 0; k < sh.NRings; k++)
            {
                var r = sh.RingAt[k];
                tchRM[k] = Matrix4x4.TRS(LandView.ToWorld(r[0], r[1], r[2]), Quaternion.identity, new Vector3((float)r[3], 1, (float)r[3]));
            }
            if (sh.NRings > 0) Draws.Instanced(tchRingMesh, 0, tchRingMat, tchRM, sh.NRings, null, ShadowCastingMode.Off, false);
        }

        // updateLgk321's drawing (lgkD, rotations YXZ; z mirrored: turns and pitches the other way, offsets along z negated, rolls
        // about z as they are): each duck at its place, pitched and turned, at its size; its wings at (±.05, .025, 0) on it turned
        // about z; the twig between the beaks turned with the heading, stretched to their gap; the frog turned, pitched and rolled,
        // squashed as she swims; her throat sac at (0, -.042, -.032) on her while she croaks; the splash drops. The ducks, wings,
        // twig and frog cast shadows, the sac and the drops do not, as in the prototype. The bubble is drawn in OnGUI
        void Garshin()
        {
            var lg = View.FrogTraveller;
            if (lg == null || lgkMesh == null || lgkWRMesh == null || lgkWLMesh == null || lgkTwigMesh == null || lgkFrogMesh == null || lgkSacMesh == null || lgkDropMesh == null) return;
            lg.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (lg.DucksShown)
            {
                for (int k = 0; k < 2; k++)
                {
                    var d = lg.DuckAt[k]; float th = (float)lg.WingTh[k] * Mathf.Rad2Deg;
                    var duck = Matrix4x4.TRS(LandView.ToWorld(d[0], d[1], d[2]), Quaternion.AngleAxis(-(float)d[4] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)d[3] * Mathf.Rad2Deg, Vector3.right), Vector3.one * (float)d[5]);
                    Draws.One(lgkMesh, duck, mat, 0, null, 0, null, ShadowCastingMode.On, true);
                    Draws.One(lgkWRMesh, duck * Matrix4x4.TRS(new Vector3(.05f, .025f, 0), Quaternion.AngleAxis(th, Vector3.forward), Vector3.one), mat, 0, null, 0, null, ShadowCastingMode.On, true);
                    Draws.One(lgkWLMesh, duck * Matrix4x4.TRS(new Vector3(-.05f, .025f, 0), Quaternion.AngleAxis(-th, Vector3.forward), Vector3.one), mat, 0, null, 0, null, ShadowCastingMode.On, true);
                }
                var tw = lg.TwigAt;
                Draws.One(lgkTwigMesh, Matrix4x4.TRS(LandView.ToWorld(tw[0], tw[1], tw[2]), Quaternion.AngleAxis(-(float)lg.A * Mathf.Rad2Deg, Vector3.up), new Vector3((float)tw[3], (float)tw[4], (float)tw[4])), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            }
            if (lg.FrogShown)
            {
                var f = lg.FrogAt;
                var q = Quaternion.AngleAxis(-(float)f[4] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)f[3] * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis((float)f[5] * Mathf.Rad2Deg, Vector3.forward);
                var frog = Matrix4x4.TRS(LandView.ToWorld(f[0], f[1], f[2]), q, new Vector3((float)f[6], (float)f[7], (float)f[8]));
                Draws.One(lgkFrogMesh, frog, mat, 0, null, 0, null, ShadowCastingMode.On, true);
                if (lg.Sac > 0)
                    Draws.One(lgkSacMesh, frog * Matrix4x4.TRS(new Vector3(0, -.042f, .032f), Quaternion.identity, Vector3.one * (float)(.6 + .9 * lg.Sac)), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            for (int k = 0; k < lg.NDrops; k++)
            {
                var d = lg.DropAt[k];
                Draws.One(lgkDropMesh, Matrix4x4.TRS(LandView.ToWorld(d[0], d[1], d[2]), Quaternion.identity, Vector3.one * (float)d[3]), mat, 0, null, 0, null, ShadowCastingMode.Off, false);
            }
        }

        // the frog's boast (lgkBub, a sprite 1.25 × .366 times BubK anchored .137 in from its left at its foot, over everything):
        // a light rounded card with a dark rim and the words, its tail down to the anchor, faded with BubAlpha
        void OnGUI()
        {
            var lg = View != null ? View.FrogTraveller : null;
            var cam = Camera.main;
            if (lg == null || !lg.BubShown || cam == null) return;
            var p = LandView.ToWorld(lg.Bub[0], lg.Bub[1], lg.Bub[2]);
            var s0 = cam.WorldToScreenPoint(p);
            if (s0.z <= 0) return;
            var s1 = cam.WorldToScreenPoint(p + cam.transform.up * (float)(.366 * lg.BubK));
            float h = Mathf.Abs(s1.y - s0.y), w = h * 1.25f / .366f;
            if (h < 4) return;
            float x0 = s0.x - .137f * w, y0 = Screen.height - s0.y - h, bh = h * 108 / 150f;
            var keep = GUI.color;
            float al = Mathf.Clamp01((float)lg.BubAlpha); bool own = View.Land.ArtRevision >= 455;
            if (own) { x0 = s0.x - h * .5f - w * 22 / 512f; bh = h * (float)(Says.TOP + Says.LOW) / 24; GUI.color = new Color(1, 1, 1, al); Blank(new Rect(x0 + w * 22 / 512f, y0 + h * (1 - (float)Says.TIP / 24), w * 484 / 512f, h)); }
            else
            {
                var rim = new Color(.184f, .29f, .149f, al); var card = new Color(1, .992f, .957f, al);
                float lw = Mathf.Max(1, h * 6 / 150f);
                GUI.color = rim;
                GUI.DrawTexture(new Rect(x0 + w * 22 / 512f, y0, w * 484 / 512f, bh), Texture2D.whiteTexture);
                GUI.DrawTexture(new Rect(s0.x - lw * 2, y0 + bh - lw, lw * 4, h - bh + lw), Texture2D.whiteTexture);
                GUI.color = card;
                GUI.DrawTexture(new Rect(x0 + w * 22 / 512f + lw, y0 + lw, w * 484 / 512f - 2 * lw, bh - 2 * lw), Texture2D.whiteTexture);
                GUI.DrawTexture(new Rect(s0.x - lw, y0 + bh - lw * 2, lw * 2, (h - bh) * .7f + lw), Texture2D.whiteTexture);
            }
            Lettering.Dress(); if (bubStyle == null) bubStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, font = Lettering.Strong, fontStyle = Lettering.Fat, wordWrap = false, clipping = TextClipping.Overflow };
            bubStyle.fontSize = Mathf.Max(8, Mathf.RoundToInt(h * 40 / 150f));
            bubStyle.normal.textColor = new Color(.141f, .212f, .114f, al);
            GUI.color = Color.white;
            GUI.Label(new Rect(x0 + w * 22 / 512f, y0, w * 484 / 512f, bh), FrogTraveller.BOAST, bubStyle);
            GUI.color = keep;
        }
        GUIStyle bubStyle; Texture2D blank;
        // step U1123: the empty card of Core/Says for words: its left end with the tail, its right end, and the paper between them drawn out
        void Blank(Rect r)
        {
            if (blank == null) { const int n = 192; blank = new Texture2D(n, n, TextureFormat.RGBA32, true) { name = "Blank card", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear }; var from = Says.Draw(Says.BLANK, n); var px = new Color32[n * n]; for (int k = 0; k < px.Length; k++) px[k] = new Color32(from[k * 4], from[k * 4 + 1], from[k * 4 + 2], from[k * 4 + 3]); blank.SetPixels32(px); blank.Apply(true, true); }
            const float A = .68f, B = .70f; r = new Rect(Mathf.Round(r.x), Mathf.Round(r.y), Mathf.Round(r.width), Mathf.Round(r.height)); float left = Mathf.Round(r.height * A), right = Mathf.Round(r.height * (1 - B));
            GUI.DrawTextureWithTexCoords(new Rect(r.x, r.y, left, r.height), blank, new Rect(0, 0, A, 1)); GUI.DrawTextureWithTexCoords(new Rect(r.x + left, r.y, r.width - left - right, r.height), blank, new Rect(A, 0, B - A, 1)); GUI.DrawTextureWithTexCoords(new Rect(r.xMax - right, r.y, right, r.height), blank, new Rect(B, 0, 1 - B, 1));
        }

        // updateKdr292's drawing (kdrD, rotations YXZ; z mirrored: turns and pitches the other way, offsets along z negated): the cat
        // (the cats' meshes, grey) at its warped place, turned and pitched, at its size; its tail at (0, .075, -.11) on it turned about
        // y and then x, puffed while it bristles; the dog (the stick dog's meshes) at its place, turned and pitched (rearing), sized;
        // its tail at (0, .15, -.1) wagged about y, then raised .75 about x. All cast shadows, as in the prototype
        void Treed()
        {
            var kd = View.CatUpTree;
            if (kd == null || catMesh == null || catTailMesh == null || kdrDogMesh == null || kdrDogTailMesh == null) return;
            kd.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (kd.CatShown)
            {
                var c = kd.CatAt; var ta = kd.TailAt;
                var q = Quaternion.AngleAxis(-(float)c[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)c[4] * Mathf.Rad2Deg, Vector3.right);
                var body = Matrix4x4.TRS(LandView.ToWorld(c[0], c[1], c[2]), q, Vector3.one * (float)c[5]);
                kdrCatM[0] = body;
                kdrTailM[0] = body * Matrix4x4.TRS(new Vector3(0, .075f, .11f), Quaternion.AngleAxis(-(float)ta[0] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)ta[1] * Mathf.Rad2Deg, Vector3.right),
                                                   ta[2] != 0 ? new Vector3(1.6f, 1.6f, 1) : Vector3.one);
                kdrCatC[0] = Lin(CatUpTree.CAT_COL);
                kdrProps.Clear(); kdrProps.SetVectorArray(ColorId, kdrCatC);
                Draws.Instanced(catMesh, 0, hareMat, kdrCatM, 1, kdrProps, ShadowCastingMode.On, true);
                Draws.Instanced(catTailMesh, 0, hareMat, kdrTailM, 1, kdrProps, ShadowCastingMode.On, true);
            }
            if (kd.DogShown)
            {
                var g = kd.DogAt;
                var q = Quaternion.AngleAxis(-(float)g[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)g[4] * Mathf.Rad2Deg, Vector3.right);
                var dog = Matrix4x4.TRS(LandView.ToWorld(g[0], g[1], g[2]), q, Vector3.one * (float)g[5]);
                Draws.One(kdrDogMesh, dog, mat, 0, null, 0, null, ShadowCastingMode.On, true);
                var tail = dog * Matrix4x4.TRS(new Vector3(0, .15f, .1f), Quaternion.AngleAxis(-(float)kd.DogTail * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(.75f * Mathf.Rad2Deg, Vector3.right), Vector3.one);
                Draws.One(kdrDogTailMesh, tail, mat, 0, null, 0, null, ShadowCastingMode.On, true);
            }
        }

        // updateCrp329's drawing (z mirrored: turns and pitches the other way, offsets along z negated): the log at its warped place
        // turned along the heading; each turtle shown (YXZ, then rolled about z as it is) at its size; its head at (0, .03, .105 +
        // .03 × reach) on it, turned and pitched; its legs at their hips, turned, squashed when tucked; the drops at their places,
        // sized. Log, bodies and heads cast shadows, legs and drops do not, as in the prototype
        void Bask()
        {
            var crp = View.LogTurtles;
            if (crp == null || crpMesh == null || crpHeadMesh == null || crpLegMesh == null || crpLogMesh == null || crpDropMesh == null) return;
            crp.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            foreach (var d in crp.DropAt)
                Draws.One(crpDropMesh, Matrix4x4.TRS(LandView.ToWorld(d[0], d[1], d[2]), Quaternion.identity, Vector3.one * (float)d[3]), mat, 0, null, 0, null, ShadowCastingMode.Off, false);
            if (crp.LogShown)
            {
                var L = crp.LogAt;
                Draws.One(crpLogMesh, Matrix4x4.TRS(LandView.ToWorld(L[0], L[1], L[2]), Quaternion.AngleAxis(-(float)L[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            }
            for (int k = 0; k < crp.Shown; k++)
            {
                var b = crp.Body[k];
                var q = Quaternion.AngleAxis(-(float)b[4] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)b[3] * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis((float)b[5] * Mathf.Rad2Deg, Vector3.forward);
                var body = Matrix4x4.TRS(LandView.ToWorld(b[0], b[1], b[2]), q, Vector3.one * (float)b[6]);
                Draws.One(crpMesh, body, mat, 0, null, 0, null, ShadowCastingMode.On, true);
                var head = body * Matrix4x4.TRS(new Vector3(0, .03f, -(float)(.105 + .03 * b[7])), Quaternion.AngleAxis(-(float)b[8] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)b[9] * Mathf.Rad2Deg, Vector3.right), Vector3.one);
                Draws.One(crpHeadMesh, head, mat, 0, null, 0, null, ShadowCastingMode.On, true);
                for (int l = 0; l < 4; l++)
                {
                    var H = LogTurtles.HIP[l];
                    var leg = body * Matrix4x4.TRS(new Vector3((float)H[0], (float)H[1], -(float)H[2]), Quaternion.AngleAxis(-(float)b[10 + l] * Mathf.Rad2Deg, Vector3.up), new Vector3((float)b[14], 1, (float)b[14]));
                    Draws.One(crpLegMesh, leg, mat, 0, null, 0, null, ShadowCastingMode.Off, false);
                }
            }
        }

        // updateLys326's drawing (z mirrored: turns and pitches the other way, offsets along z negated): each coot shown at its warped
        // place on the water (YXZ: turned, pitched) at its size; its wings while raised at (±.045, .06, -.01) on it, turned about z
        // (as it is) by ± the lift; its feet while it runs at (∓.03, -.035 + .015 × max(0, swing), -.04 + .05 × swing), sized by
        // the run; the drops at their places, sized. Bodies and wings cast shadows, feet and drops do not, as in the prototype
        void Rush()
        {
            var lys = View.Coots;
            if (lys == null || lysMesh == null || lysWRMesh == null || lysWLMesh == null || lysFtMesh == null || lysDrMesh == null) return;
            lys.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            foreach (var d in lys.DropAt)
                Draws.One(lysDrMesh, Matrix4x4.TRS(LandView.ToWorld(d[0], d[1], d[2]), Quaternion.identity, Vector3.one * (float)d[3]), mat, 0, null, 0, null, ShadowCastingMode.Off, false);
            for (int k = 0; k < lys.Shown; k++)
            {
                var b = lys.Bird[k];
                var body = Matrix4x4.TRS(LandView.ToWorld(b[0], b[1], b[2]), Quaternion.AngleAxis(-(float)b[4] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)b[3] * Mathf.Rad2Deg, Vector3.right), Vector3.one * (float)b[5]);
                Draws.One(lysMesh, body, mat, 0, null, 0, null, ShadowCastingMode.On, true);
                if (b[6] > .02)
                {
                    Draws.One(lysWRMesh, body * Matrix4x4.Translate(new Vector3(.045f, .06f, .01f)) * Matrix4x4.Rotate(Quaternion.AngleAxis((float)b[6] * Mathf.Rad2Deg, Vector3.forward)), mat, 0, null, 0, null, ShadowCastingMode.On, true);
                    Draws.One(lysWLMesh, body * Matrix4x4.Translate(new Vector3(-.045f, .06f, .01f)) * Matrix4x4.Rotate(Quaternion.AngleAxis(-(float)b[6] * Mathf.Rad2Deg, Vector3.forward)), mat, 0, null, 0, null, ShadowCastingMode.On, true);
                }
                if (b[7] > .05)
                    for (int s = 0; s < 2; s++)
                    {
                        float f = (float)b[8 + s], sd = s == 0 ? -1 : 1;
                        var foot = body * Matrix4x4.TRS(new Vector3(sd * .03f, -.035f + .015f * Mathf.Max(0, f), .04f - .05f * f), Quaternion.identity, Vector3.one * (float)b[7]);
                        Draws.One(lysFtMesh, foot, mat, 0, null, 0, null, ShadowCastingMode.Off, false);
                    }
            }
        }

        // updateBgd307's drawing (z mirrored: turns and pitches the other way): each squirrel shown at its warped place, YXZ (turned,
        // pitched), then turned about y on the bark by phi, the trees' squirrel mesh at its size; they cast shadows, as in the prototype
        void Dodge()
        {
            var bg = View.SquirrelTag;
            if (bg == null || sqMesh == null) return;
            bg.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            for (int k = 0; k < bg.Shown; k++)
            {
                var d = bg.Drawn[k];
                var q = Quaternion.AngleAxis(-(float)d[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)d[4] * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis(-(float)d[5] * Mathf.Rad2Deg, Vector3.up);
                Draws.One(sqMesh, Matrix4x4.TRS(LandView.ToWorld(d[0], d[1], d[2]), q, Vector3.one * (float)d[6]), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            }
        }

        // updateTlk296's drawing: every midge at its place (z mirrored) twice, a dark speck 0x2c2822 and a golden glint 0xffdc96 over it,
        // each a dot facing the camera so many pixels across whatever the distance (sizeAttenuation false), at the scene's opacities;
        // the page adds the glints' light (additive blending), here they are laid over. No shadows, as in the prototype
        void Swarm()
        {
            var mg = View.Midges;
            if (mg == null || tlkMesh == null || tlkDotMat == null || tlkGlintMat == null) return;
            mg.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            var cam = Camera.main;
            if (mg.St == "off" || !mg.Visible || cam == null) return;
            var tr = cam.transform;
            Vector3 cp = tr.position, fw = tr.forward;
            float k = 2f * Mathf.Tan(cam.fieldOfView * .5f * Mathf.Deg2Rad) / Mathf.Max(1, Screen.height);
            for (int pass = 0; pass < 2; pass++)
            {
                float px = (float)(pass == 0 ? mg.DotSize : mg.GlintSize) * k;
                var ms = pass == 0 ? tlkM : tlkGM;
                for (int i = 0; i < Midges.N; i++)
                {
                    var p = LandView.ToWorld(mg.Pos[i * 3], mg.Pos[i * 3 + 1], mg.Pos[i * 3 + 2]);
                    ms[i] = Matrix4x4.TRS(p, tr.rotation, Vector3.one * (px * Mathf.Max(.05f, Vector3.Dot(p - cp, fw))));
                }
                var c = Lin(pass == 0 ? 0x2c2822 : 0xffdc96);
                var m = pass == 0 ? tlkDotMat : tlkGlintMat;
                m.SetVector(ColorId, new Vector4(c.r, c.g, c.b, (float)(pass == 0 ? mg.DotOpacity : mg.GlintOpacity)));
                Draws.Instanced(tlkMesh, 0, m, ms, Midges.N, null, ShadowCastingMode.Off, false);
            }
        }

        // updateDtp310's drawing (z mirrored: turns and pitches the other way, offsets along z negated): the drops at their places;
        // the taken duck at its warped place on the water (YXZ: turned, tipped, rolled; on the frame the scene ends, at its last
        // pose, as the page leaves it), casting shadows; its feet while they show at (±.06, -.004, -.1) on it, splayed about z
        // (as it is), paddling about x and hung .022 down. As in the prototype
        void Dabble()
        {
            var dd = View.DuckDabble;
            if (dd == null || duckMesh == null || dtpFeetMesh == null || dtpDropMesh == null) return;
            bool was = dd.St != "off";
            dd.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            foreach (var p in dd.DropAt)
                Draws.One(dtpDropMesh, Matrix4x4.Translate(LandView.ToWorld(p[0], p[1], p[2])), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (!dd.Shown && !(was && dd.St == "off")) return;
            var a = dd.DuckAt;
            var q = Quaternion.AngleAxis(-(float)a[4] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)a[3] * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis((float)a[5] * Mathf.Rad2Deg, Vector3.forward);
            var duck = Matrix4x4.TRS(LandView.ToWorld(a[0], a[1], a[2]), q, Vector3.one);
            Draws.One(duckMesh, duck, mat, 0, null, 0, null, ShadowCastingMode.On, true);
            if (!dd.Shown || !dd.Feet) return;
            for (int f = 0; f < 2; f++)
            {
                float sd = f != 0 ? 1 : -1;
                var foot = duck * Matrix4x4.Translate(new Vector3(sd * .06f, -.004f, .1f)) * Matrix4x4.Rotate(Quaternion.AngleAxis(sd * .75f * Mathf.Rad2Deg, Vector3.forward))
                           * Matrix4x4.Rotate(Quaternion.AngleAxis(-(float)dd.Pad * sd * Mathf.Rad2Deg, Vector3.right)) * Matrix4x4.Translate(new Vector3(0, -.022f, 0));
                Draws.One(dtpFeetMesh, foot, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
        }

        // updatePelican275's drawing (z mirrored: turns and pitches the other way, offsets along z negated): the drops at their
        // places, sized; each pelican at its warped place on the water turned and pitched, 1.3 big; its head at (0, .045, .13) bent,
        // the pouch at (0, .118, .085) on it tilted .12, swollen and lowered; while its wings are out, each at (±.07, .05, .02)
        // turned (π for the left one), raised about z (as it is) by its beat and spread; the jumping fish turned and pitched. The
        // bodies, heads and wings cast shadows, as in the prototype
        void Horseshoe()
        {
            var pl = View.Pelicans;
            if (pl == null || plkMesh == null || plkHeadMesh == null || plkPouchMesh == null || plkWingMesh == null || plkFishMesh == null || plkDropMesh == null) return;
            float t = Time.time;
            pl.Update(Mathf.Min(Time.deltaTime, .1f), t, Waterwheel.WaterY(t));
            foreach (var d in pl.DropAt)
                Draws.One(plkDropMesh, Matrix4x4.TRS(LandView.ToWorld(d[0], d[1], d[2]), Quaternion.identity, Vector3.one * (float)d[3]), mat, 0, null, 0, null, ShadowCastingMode.Off, false);
            if (!pl.Shown) return;
            float s = (float)Pelicans.SCALE;
            for (int i = 0; i < pl.B.Count; i++)
            {
                var b = pl.B[i]; var a = pl.BodyAt(i);
                var body = Matrix4x4.TRS(LandView.ToWorld(a[0], a[1], a[2]), Quaternion.AngleAxis(-(float)a[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)a[4] * Mathf.Rad2Deg, Vector3.right), Vector3.one * s);
                Draws.One(plkMesh, body, mat, 0, null, 0, null, ShadowCastingMode.On, true);
                var head = body * Matrix4x4.TRS(new Vector3(0, .045f, -.13f), Quaternion.AngleAxis(-(float)b.Nk * Mathf.Rad2Deg, Vector3.right), Vector3.one);
                Draws.One(plkHeadMesh, head, mat, 0, null, 0, null, ShadowCastingMode.On, true);
                float pc = (float)b.Pch;
                var pouch = head * Matrix4x4.TRS(new Vector3(0, .118f, -.085f), Quaternion.AngleAxis(-.12f * Mathf.Rad2Deg, Vector3.right), new Vector3(1 + .5f * pc, 1 + 1.7f * pc, 1 + .15f * pc))
                            * Matrix4x4.Translate(new Vector3(0, -.008f * pc, 0));
                Draws.One(plkPouchMesh, pouch, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                if (b.Wg > .05)
                    for (int sd = -1; sd <= 1; sd += 2)
                    {
                        var wing = body * Matrix4x4.Translate(new Vector3(sd * .07f, .05f, -.02f)) * Matrix4x4.Rotate(Quaternion.AngleAxis(sd > 0 ? 0f : -180f, Vector3.up))
                                   * Matrix4x4.Rotate(Quaternion.AngleAxis((.08f + .55f * (float)(b.Fl * b.Wg)) * Mathf.Rad2Deg, Vector3.forward)) * Matrix4x4.Scale(new Vector3((float)b.Wg, 1, 1));
                        Draws.One(plkWingMesh, wing, mat, 0, null, 0, null, ShadowCastingMode.On, true);
                    }
            }
            foreach (var f in pl.FishAt)
                Draws.One(plkFishMesh, Matrix4x4.TRS(LandView.ToWorld(f[0], f[1], f[2]), Quaternion.AngleAxis(-(float)f[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)f[4] * Mathf.Rad2Deg, Vector3.right), Vector3.one), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // updateRoe262's drawing (kslDraw; z mirrored: turns and bends the other way, offsets along z negated): the doe and the fawn
        // each at the warped place turned (with the wiggle), pitched and sized, sunk by .28 (the fawn .315) times its lying; the
        // rump patch at (0, .33, -.165) sized by its flare (no shadow); the neck at (0, .34, .13) turned then bent, the head at
        // (0, .26, 0) on it bent; the four legs at the hips swung, the fawn's 1.13 long, flat while it lies (the fawn's offsets
        // .035 higher). As in the prototype
        void Fawning()
        {
            var roe = View.Roe;
            if (roe == null || roeDoeMesh == null || roeFawnMesh == null || roeRumpMesh == null || roeNeckMesh == null || roeHeadMesh == null || roeLegMesh == null) return;
            roe.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!roe.Shown) return;
            for (int k = 0; k < 2; k++)
            {
                var a = roe.A[k]; var b = roe.BodyAt(k); float h0 = k != 0 ? .035f : 0f;
                var body = Matrix4x4.TRS(LandView.ToWorld(b[0], b[1], b[2]), Quaternion.AngleAxis(-(float)b[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)b[4] * Mathf.Rad2Deg, Vector3.right), Vector3.one * (float)b[5]);
                if (b[6] != 0) body = body * Matrix4x4.Translate(new Vector3(0, -(.28f + h0) * (float)b[6], 0));
                Draws.One(k != 0 ? roeFawnMesh : roeDoeMesh, body, mat, 0, null, 0, null, ShadowCastingMode.On, true);
                Draws.One(roeRumpMesh, body * Matrix4x4.TRS(new Vector3(0, .33f + h0, .165f), Quaternion.identity, Vector3.one * (float)a.Rf), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                var neck = body * Matrix4x4.TRS(new Vector3(0, .34f + h0, -.13f), Quaternion.AngleAxis(-(float)a.Hy * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)a.Nk * Mathf.Rad2Deg, Vector3.right), Vector3.one);
                Draws.One(roeNeckMesh, neck, mat, 0, null, 0, null, ShadowCastingMode.On, true);
                Draws.One(roeHeadMesh, neck * Matrix4x4.TRS(new Vector3(0, .26f, 0), Quaternion.AngleAxis(-(float)a.Hd * Mathf.Rad2Deg, Vector3.right), Vector3.one), mat, 0, null, 0, null, ShadowCastingMode.On, true);
                for (int l = 0; l < 4; l++)
                {
                    var leg = body * Matrix4x4.TRS(new Vector3((float)Roe.HIP[l][0], .28f + h0, -(float)Roe.HIP[l][1]), Quaternion.AngleAxis(-(float)a.Lg[l] * Mathf.Rad2Deg, Vector3.right), Vector3.one);
                    if (k != 0) leg = leg * Matrix4x4.Scale(new Vector3(1, 1.13f, 1));
                    if (a.Lie > .45) leg = leg * Matrix4x4.Scale(new Vector3(1, .001f, 1));
                    Draws.One(roeLegMesh, leg, mat, 0, null, 0, null, ShadowCastingMode.On, true);
                }
            }
        }

        // updateMgd302's drawing (rotations YXZ, z mirrored: turns and pitches the other way): the dog (the swimming dog's meshes) at
        // its warped place turned and pitched, sized, its tail at (0, .15, .1) turned then pitched; each magpie turned and pitched,
        // sized, its wings at (0, .012, 0) on it turned about z (as it is), the second mirrored; the bone in the dog's mouth at
        // (0, .165, -.235), on the ground, or in the magpie's beak at (0, .024, -.118), turned a quarter and sized back. All cast
        // shadows. As in the prototype
        void Tease()
        {
            var mg = View.MagpieTease;
            if (mg == null || kpsMesh == null || kpsTailMesh == null || mpMesh == null || mgdWingMesh == null || mgdBoneMesh == null) return;
            mg.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            var quarter = Quaternion.AngleAxis(-90f, Vector3.up);
            Matrix4x4 dog = Matrix4x4.identity;
            if (mg.DogShown)
            {
                var a = mg.DogAt;
                dog = Matrix4x4.TRS(LandView.ToWorld(a[0], a[1], a[2]), Quaternion.AngleAxis(-(float)a[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)a[4] * Mathf.Rad2Deg, Vector3.right), Vector3.one * (float)a[5]);
                Draws.One(kpsMesh, dog, mat, 0, null, 0, null, ShadowCastingMode.On, true);
                var tail = dog * Matrix4x4.TRS(new Vector3(0, .15f, .1f), Quaternion.AngleAxis(-(float)a[6] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)a[7] * Mathf.Rad2Deg, Vector3.right), Vector3.one);
                Draws.One(kpsTailMesh, tail, mat, 0, null, 0, null, ShadowCastingMode.On, true);
            }
            int k = 0;
            foreach (var b in mg.MagAt)
            {
                var body = Matrix4x4.TRS(LandView.ToWorld(b[0], b[1], b[2]), Quaternion.AngleAxis(-(float)b[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)b[4] * Mathf.Rad2Deg, Vector3.right), Vector3.one * (float)b[5]);
                Draws.One(Forge.Aloft(mpMesh, !double.IsNaN(b[6])), body, mat, 0, null, 0, null, ShadowCastingMode.On, true);
                if (!double.IsNaN(b[6]))
                {
                    var hinge = body * Matrix4x4.Translate(new Vector3(0, .012f, 0));
                    var flap = Matrix4x4.Rotate(Quaternion.AngleAxis((float)b[6] * Mathf.Rad2Deg, Vector3.forward));
                    Draws.One(mgdWingMesh, hinge * flap, mat, 0, null, 0, null, ShadowCastingMode.On, true);
                    Draws.One(mgdWingMesh, hinge * Matrix4x4.Scale(new Vector3(-1, 1, 1)) * flap, mat, 0, null, 0, null, ShadowCastingMode.On, true);
                }
                if (mg.Bone == 3 && mg.BoneMag == k)
                    Draws.One(mgdBoneMesh, body * Matrix4x4.TRS(new Vector3(0, .024f, -.118f), quarter, Vector3.one * (float)(1 / MagpieTease.MAG_S)), mat, 0, null, 0, null, ShadowCastingMode.On, true);
                k++;
            }
            if (mg.Bone == 1 && mg.DogShown)
                Draws.One(mgdBoneMesh, dog * Matrix4x4.TRS(new Vector3(0, .165f, -.235f), quarter, Vector3.one * (float)(1 / MagpieTease.DOG_S)), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            else if (mg.Bone == 2)
            {
                var o = mg.BoneAt;
                Draws.One(mgdBoneMesh, Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            }
        }

        // updateKtn306's drawing (the cats' meshes, rotations YXZ, z mirrored: turns and pitches the other way): the mother at her
        // warped place turned, pitched and rolled, sized, and each shown kitten turned and pitched, sized, in their coats; their
        // tails at (0, .075, .11) on them turned then pitched; all cast shadows. As in the prototype
        void Litter()
        {
            var kt = View.CatKittens;
            if (kt == null || catMesh == null || catTailMesh == null) return;
            float t = Time.time;
            kt.Update(Mathf.Min(Time.deltaTime, .1f), t);
            int n = 0;
            if (kt.MumShown)
            {
                var a = kt.MumAt;
                var q = Quaternion.AngleAxis(-(float)a[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)a[4] * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis((float)a[5] * Mathf.Rad2Deg, Vector3.forward);
                ktnM[n] = Matrix4x4.TRS(LandView.ToWorld(a[0], a[1], a[2]), q, Vector3.one * (float)a[6]);
                ktnTM[n] = ktnM[n] * Matrix4x4.TRS(new Vector3(0, .075f, .11f), Quaternion.AngleAxis(-(float)a[7] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)a[8] * Mathf.Rad2Deg, Vector3.right), Vector3.one);
                ktnC[n] = Lin(Cats.COL[kt.Col]);
                n++;
            }
            foreach (var b in kt.KitAt)
            {
                if (n >= ktnM.Length) break;
                var q = Quaternion.AngleAxis(-(float)b[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)b[4] * Mathf.Rad2Deg, Vector3.right);
                ktnM[n] = Matrix4x4.TRS(LandView.ToWorld(b[0], b[1], b[2]), q, Vector3.one * (float)b[5]);
                ktnTM[n] = ktnM[n] * Matrix4x4.TRS(new Vector3(0, .075f, .11f), Quaternion.AngleAxis(-(float)b[6] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)b[7] * Mathf.Rad2Deg, Vector3.right), Vector3.one);
                ktnC[n] = Lin(Cats.COL[(int)b[8]]);
                n++;
            }
            if (n == 0) return;
            ktnProps.Clear(); ktnProps.SetVectorArray(ColorId, ktnC);
            Draws.Instanced(catMesh, 0, hareMat, ktnM, n, ktnProps, ShadowCastingMode.On, true);
            Draws.Instanced(catTailMesh, 0, hareMat, ktnTM, n, ktnProps, ShadowCastingMode.On, true);
        }

        // updateKps293's drawing (rotations YXZ, z mirrored: turns and pitches the other way): the dog at its warped place turned,
        // pitched and rolled, 1.5 × its size, its coat grey while wet; its tail at (0, .15, .1) on it turned then pitched; both cast
        // shadows. The drops pale blue at .85, no shadows. As in the prototype
        void DogBath()
        {
            var ks = View.DogSwim;
            if (ks == null || kpsMesh == null || kpsTailMesh == null || kpsDropMesh == null) return;
            float t = Time.time;
            ks.Update(Mathf.Min(Time.deltaTime, .1f), t, Waterwheel.WaterY(t));
            if (kpsDropMat != null)
                foreach (var d in ks.DropAt)
                    Draws.One(kpsDropMesh, Matrix4x4.Translate(LandView.ToWorld(d[0], d[1], d[2])), kpsDropMat, 0, null, 0, null, ShadowCastingMode.Off, false);
            if (!ks.DogShown) return;
            var a = ks.DogAt;
            var q = Quaternion.AngleAxis(-(float)a[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)a[4] * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis((float)a[5] * Mathf.Rad2Deg, Vector3.forward);
            kpsM[0] = Matrix4x4.TRS(LandView.ToWorld(a[0], a[1], a[2]), q, Vector3.one * (float)a[6]);
            kpsTM[0] = kpsM[0] * Matrix4x4.TRS(new Vector3(0, .15f, .1f), Quaternion.AngleAxis(-(float)a[7] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)a[8] * Mathf.Rad2Deg, Vector3.right), Vector3.one);
            float g = (float)ks.Col;
            kpsC[0] = new Vector4(g, g, g, 1);
            kpsProps.Clear(); kpsProps.SetVectorArray(ColorId, kpsC);
            Draws.Instanced(kpsMesh, 0, hareMat, kpsM, 1, kpsProps, ShadowCastingMode.On, true);
            Draws.Instanced(kpsTailMesh, 0, hareMat, kpsTM, 1, kpsProps, ShadowCastingMode.On, true);
        }

        // updateMooseSwim237's drawing (put68 and kid68, z mirrored): the moose at its warped place turned and rolled (YXZ), sized,
        // its coat times the parts' colours; its head and antlers at the neck's pivot (0, .53, -.2) pitched; all cast shadows. The
        // drops pale blue at .85, stretched 1.6 up, no shadows. As in the prototype
        void MooseCross()
        {
            var ls = View.MooseSwim;
            if (ls == null || lswMesh == null || lswHeadMesh == null || lswAntMesh == null || lswDropMesh == null) return;
            float t = Time.time;
            ls.Update(Mathf.Min(Time.deltaTime, .1f), t, Waterwheel.WaterY(t));
            if (lswDropMat != null)
                foreach (var d in ls.DropAt)
                    Draws.One(lswDropMesh, Matrix4x4.TRS(LandView.ToWorld(d[0], d[1], d[2]), Quaternion.identity, new Vector3(1, 1.6f, 1)), lswDropMat, 0, null, 0, null, ShadowCastingMode.Off, false);
            if (!ls.Shown) return;
            var a = ls.At;
            var q = Quaternion.AngleAxis(-(float)a[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)a[4] * Mathf.Rad2Deg, Vector3.forward);
            lswM[0] = Matrix4x4.TRS(LandView.ToWorld(a[0], a[1], a[2]), q, Vector3.one * (float)a[5]);
            lswHM[0] = lswM[0] * Matrix4x4.TRS(new Vector3((float)MooseSwim.HEAD[0], (float)MooseSwim.HEAD[1], -(float)MooseSwim.HEAD[2]), Quaternion.AngleAxis(-(float)a[6] * Mathf.Rad2Deg, Vector3.right), Vector3.one);
            lswProps.Clear(); lswProps.SetVectorArray(ColorId, lswC);
            Draws.Instanced(lswMesh, 0, hareMat, lswM, 1, lswProps, ShadowCastingMode.On, true);
            Draws.Instanced(lswHeadMesh, 0, hareMat, lswHM, 1, lswProps, ShadowCastingMode.On, true);
            Draws.One(lswAntMesh, lswHM[0], mat, 0, null, 0, null, ShadowCastingMode.On, true);
        }

        // updateGrebe205's drawing (z mirrored: turns and pitches the other way): each shown bird at its warped place on the water,
        // turned then pitched, casting shadows; its head at (0, .04, -.085) on it pitched, then shaken about y, widened by the ruff;
        // the weed in its bill at the head's (0, .128, -.095) turned about y alone; the dropped weed floating flat and shrinking; the
        // drops sized, no shadows. As in the prototype
        void Courtship()
        {
            var gb = View.Grebes;
            if (gb == null || chgMesh == null || chgHeadMesh == null || chgWeedMesh == null || chgDropMesh == null) return;
            float t = Time.time;
            gb.Update(Mathf.Min(Time.deltaTime, .1f), t, Waterwheel.WaterY(t));
            foreach (var d in gb.DropAt)
                Draws.One(chgDropMesh, Matrix4x4.TRS(LandView.ToWorld(d[0], d[1], d[2]), Quaternion.identity, Vector3.one * (float)d[3]), mat, 0, null, 0, null, ShadowCastingMode.Off, false);
            if (gb.FwAt != null)
            {
                var f = gb.FwAt;
                var flat = Quaternion.AngleAxis(-(float)f[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-90f, Vector3.right);
                Draws.One(chgWeedMesh, Matrix4x4.TRS(LandView.ToWorld(f[0], f[1], f[2]), flat, Vector3.one * (float)f[4]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            foreach (var b in gb.BodyAt)
            {
                var body = Matrix4x4.TRS(LandView.ToWorld(b[0], b[1], b[2]), Quaternion.AngleAxis(-(float)b[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)b[4] * Mathf.Rad2Deg, Vector3.right), Vector3.one);
                var hq = Quaternion.AngleAxis(-(float)(-b[4] * .85 + b[5]) * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis(-(float)b[6] * Mathf.Rad2Deg, Vector3.up);
                var head = body * Matrix4x4.TRS(new Vector3(0, .04f, -.085f), hq, new Vector3((float)b[7], 1, 1));
                Draws.One(chgMesh, body, mat, 0, null, 0, null, ShadowCastingMode.On, true);
                Draws.One(chgHeadMesh, head, mat, 0, null, 0, null, ShadowCastingMode.On, true);
                if (b[8] == 0) continue;
                var bill = head.MultiplyPoint3x4(new Vector3(0, .128f, -.095f));
                Draws.One(chgWeedMesh, Matrix4x4.TRS(bill, Quaternion.AngleAxis(-(float)(b[3] + b[6]) * Mathf.Rad2Deg, Vector3.up), Vector3.one), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
        }

        // updateKvr299's drawing (kvrD, rotations YXZ; z mirrored: turns and pitches the other way): the cat (the cats' meshes, in
        // its coat) at its warped place, turned and pitched, squashed when it crouches; its tail at (0, .075, -.11) (z mirrored)
        // turned about y and then x (the other way); each sparrow turned and pitched at its place, sized; its wings at (0, .03, 0) on
        // it turned about z (as it is), the left one mirrored, while it flies. All cast shadows, as in the prototype
        void Stalk()
        {
            var kv = View.CatHunt;
            if (kv == null || catMesh == null || catTailMesh == null || kvrMesh == null || kvrWingMesh == null) return;
            float t = Time.time;
            kv.Update(Mathf.Min(Time.deltaTime, .1f), t);
            if (kv.CatShown)
            {
                var c = kv.CatAt;
                var q = Quaternion.AngleAxis(-(float)c[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)c[4] * Mathf.Rad2Deg, Vector3.right);
                var body = Matrix4x4.TRS(LandView.ToWorld(c[0], c[1], c[2]), q, new Vector3((float)c[5], (float)c[6], (float)c[7]));
                kvrCatM[0] = body;
                kvrTailM[0] = body * Matrix4x4.TRS(new Vector3(0, .075f, .11f), Quaternion.AngleAxis(-(float)c[8] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)c[9] * Mathf.Rad2Deg, Vector3.right), Vector3.one);
                kvrCatC[0] = Lin(Cats.COL[kv.Col]);
                kvrProps.Clear(); kvrProps.SetVectorArray(ColorId, kvrCatC);
                Draws.Instanced(catMesh, 0, hareMat, kvrCatM, 1, kvrProps, ShadowCastingMode.On, true);
                Draws.Instanced(catTailMesh, 0, hareMat, kvrTailM, 1, kvrProps, ShadowCastingMode.On, true);
            }
            foreach (var b in kv.BirdAt)
            {
                var q = Quaternion.AngleAxis(-(float)b[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)b[4] * Mathf.Rad2Deg, Vector3.right);
                var body = Matrix4x4.TRS(LandView.ToWorld(b[0], b[1], b[2]), q, Vector3.one * (float)b[5]);
                Draws.One(Forge.Aloft(kvrMesh, b[6] != 0), body, mat, 0, null, 0, null, ShadowCastingMode.On, true);
                if (b[6] == 0) continue;
                var hinge = body * Matrix4x4.Translate(new Vector3(0, .03f, 0));
                var flap = Matrix4x4.Rotate(Quaternion.AngleAxis((float)b[6] * Mathf.Rad2Deg, Vector3.forward));
                Draws.One(kvrWingMesh, hinge * flap, mat, 0, null, 0, null, ShadowCastingMode.On, true);
                Draws.One(kvrWingMesh, hinge * Matrix4x4.Scale(new Vector3(-1, 1, 1)) * flap, mat, 0, null, 0, null, ShadowCastingMode.On, true);
            }
        }

        // updateSus298's drawing (susD, rotations YXZ; z mirrored: turns and pitches the other way): the mounds at their warped
        // places turned and sized, no shadows; each animal turned and pitched at its warped place, 1.6 × its size, casting shadows;
        // the kite (the mob's meshes) turned, .75 × its size, with its wings, casting shadows. As in the prototype
        void Sentinel()
        {
            var su = View.Sousliks;
            if (su == null || susMesh == null || susMoundMesh == null || vrkMesh == null || vrkWingMesh == null) return;
            su.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (su.HolesShown)
                foreach (var o in su.HoleAt)
                    Draws.One(susMoundMesh, Matrix4x4.TRS(LandView.ToWorld(o[0], o[1], o[2]), Quaternion.AngleAxis(-(float)o[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)o[4]), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            foreach (var b in su.BodyAt)
            {
                var q = Quaternion.AngleAxis(-(float)b[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)b[4] * Mathf.Rad2Deg, Vector3.right);
                Draws.One(susMesh, Matrix4x4.TRS(LandView.ToWorld(b[0], b[1], b[2]), q, Vector3.one * (float)b[5]), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            }
            if (su.KiteShown)
            {
                var k = su.KiteAt;
                MobBird(vrkMesh, vrkWingMesh, Matrix4x4.TRS(LandView.ToWorld(k[0], k[1], k[2]), Quaternion.AngleAxis(-(float)k[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)(Sousliks.KITE_S * k[4])), (float)k[5]);
            }
        }

        // updateVrk294's drawing (vrkD, rotations YXZ; z mirrored: the turn and the pitch the other way, the roll as it is): the kite
        // at its place turned and rolled, .75 × its size; each crow turned and pitched, .72 × its size; the wings of each on it,
        // turned about z (as it is), the left ones mirrored in x. All cast shadows, as in the prototype
        void Mob()
        {
            var vr = View.Mobbing;
            if (vr == null || vrkMesh == null || vrkWingMesh == null || vrkCrowMesh == null || vrkCrowWingMesh == null) return;
            float t = Time.time;
            vr.Update(Mathf.Min(Time.deltaTime, .1f), t, Waterwheel.WaterY(t));
            if (vr.KiteShown)
            {
                var k = vr.KiteAt;
                var q = Quaternion.AngleAxis(-(float)k[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)k[4] * Mathf.Rad2Deg, Vector3.forward);
                MobBird(vrkMesh, vrkWingMesh, Matrix4x4.TRS(LandView.ToWorld(k[0], k[1], k[2]), q, Vector3.one * (float)(Mobbing.KITE_S * k[5])), (float)k[6]);
            }
            foreach (var c in vr.CrowAt)
            {
                var q = Quaternion.AngleAxis(-(float)c[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)c[4] * Mathf.Rad2Deg, Vector3.right);
                MobBird(vrkCrowMesh, vrkCrowWingMesh, Matrix4x4.TRS(LandView.ToWorld(c[0], c[1], c[2]), q, Vector3.one * (float)(Mobbing.CROW_S * c[5])), (float)c[6]);
            }
        }

        void MobBird(Mesh body, Mesh wing, Matrix4x4 m, float ang)
        {
            Draws.One(Forge.Aloft(body, true), m, mat, 0, null, 0, null, ShadowCastingMode.On, true);
            var flap = Matrix4x4.Rotate(Quaternion.AngleAxis(ang * Mathf.Rad2Deg, Vector3.forward));
            Draws.One(wing, m * flap, mat, 0, null, 0, null, ShadowCastingMode.On, true);
            Draws.One(wing, m * Matrix4x4.Scale(new Vector3(-1, 1, 1)) * flap, mat, 0, null, 0, null, ShadowCastingMode.On, true);
        }

        // updateRaccoon284's drawing: the body (entA: the turn, the size, pitched about (0, .075, 0); z mirrored: the turn and pitch
        // the other way) at its warped place on the ground, casting shadows; the head at (0, .095, .085) (z mirrored), turned and
        // nodded the other way; the tail at (0, .08, -.085) (z mirrored), swung and raised .35 the other way; the four legs at their
        // hips at .062, swung the other way; the food at (0, .075, .115) turned .9 the other way, scaled; the drops at their places,
        // scaled. All but the drops cast shadows, as in the prototype
        void Rinse()
        {
            var en = View.Raccoon;
            if (en == null || entMesh == null || entHeadMesh == null || entTailMesh == null || entLegMesh == null || entFoodMesh == null || entDropMesh == null) return;
            float t = Time.time;
            en.Update(Mathf.Min(Time.deltaTime, .1f), t, Waterwheel.WaterY(t));
            foreach (var d in en.DropAt)
                Draws.One(entDropMesh, Matrix4x4.TRS(LandView.ToWorld(d[0], d[1], d[2]), Quaternion.identity, Vector3.one * (float)d[3]), mat, 0, null, 0, null, ShadowCastingMode.Off, false);
            if (!en.Shown) return;
            var p = en.P;
            var pivot = new Vector3(0, .075f, 0);
            var body = Matrix4x4.TRS(LandView.ToWorld(en.X, en.Y, en.Z), Quaternion.AngleAxis(-(float)p.Yaw * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)en.S)
                       * Matrix4x4.Translate(pivot) * Matrix4x4.Rotate(Quaternion.AngleAxis(-(float)p.Pitch * Mathf.Rad2Deg, Vector3.right)) * Matrix4x4.Translate(-pivot);
            Draws.One(entMesh, body, mat, 0, null, 0, null, ShadowCastingMode.On, true);
            var head = body * Matrix4x4.Translate(new Vector3(0, .095f, -.085f)) * Matrix4x4.Rotate(Quaternion.AngleAxis(-(float)p.Hy * Mathf.Rad2Deg, Vector3.up))
                       * Matrix4x4.Rotate(Quaternion.AngleAxis(-(float)p.Head * Mathf.Rad2Deg, Vector3.right));
            Draws.One(entHeadMesh, head, mat, 0, null, 0, null, ShadowCastingMode.On, true);
            var tail = body * Matrix4x4.Translate(new Vector3(0, .08f, .085f)) * Matrix4x4.Rotate(Quaternion.AngleAxis(-(float)p.Tail * Mathf.Rad2Deg, Vector3.up))
                       * Matrix4x4.Rotate(Quaternion.AngleAxis(-.35f * Mathf.Rad2Deg, Vector3.right));
            Draws.One(entTailMesh, tail, mat, 0, null, 0, null, ShadowCastingMode.On, true);
            for (int k = 0; k < 4; k++)
            {
                var h = Raccoon.Hips[k];
                var leg = body * Matrix4x4.Translate(new Vector3((float)h[0], .062f, -(float)h[1])) * Matrix4x4.Rotate(Quaternion.AngleAxis(-(float)p.Legs[k] * Mathf.Rad2Deg, Vector3.right));
                Draws.One(entLegMesh, leg, mat, 0, null, 0, null, ShadowCastingMode.On, true);
            }
            if (p.Food > .02)
            {
                float f = (float)p.Food;
                var food = body * Matrix4x4.Translate(new Vector3(0, .075f, -.115f)) * Matrix4x4.Rotate(Quaternion.AngleAxis(.9f * Mathf.Rad2Deg, Vector3.right)) * Matrix4x4.Scale(Vector3.one * f);
                Draws.One(entFoodMesh, food, mat, 0, null, 0, null, ShadowCastingMode.On, true);
            }
        }

        // updateGlb289's drawing: each butterfly (glbA: the turn, pitch; z mirrored: both the other way) at its warped place, sized;
        // its two wings on it turned about z (as it is), the left one mirrored, in its own colour. No shadows, as in the prototype
        void Sipping()
        {
            var gl = View.Puddling;
            if (gl == null || pdMesh == null || System.Array.IndexOf(pdWingMesh, null) >= 0) return;
            float t = Time.time;
            gl.Update(Mathf.Min(Time.deltaTime, .1f), t, Waterwheel.WaterY(t));
            foreach (var a in gl.FlyAt)
            {
                var q = Quaternion.AngleAxis(-(float)a[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)a[4] * Mathf.Rad2Deg, Vector3.right);
                var body = Matrix4x4.TRS(LandView.ToWorld(a[0], a[1], a[2]), q, Vector3.one * (float)a[6]);
                Draws.One(pdMesh, body, mat, 0, null, 0, null, ShadowCastingMode.Off, false);
                var flap = Matrix4x4.Rotate(Quaternion.AngleAxis((float)a[5] * Mathf.Rad2Deg, Vector3.forward));
                var wing = pdWingMesh[(int)a[7]];
                Draws.One(wing, body * flap, mat, 0, null, 0, null, ShadowCastingMode.Off, false);
                Draws.One(wing, body * Matrix4x4.Scale(new Vector3(-1, 1, 1)) * flap, mat, 0, null, 0, null, ShadowCastingMode.Off, false);
            }
        }

        // updateOsprey283's drawing: the bird (ospA: the turn, roll, pitch; z mirrored: the turn and pitch the other way) at its warped
        // place, 1.25, casting shadows; its wings at (±.03, .014, .02) (z mirrored), turned (π for the left one) and swept back (the
        // other way), raised about z (as it is), narrowed when swept; the feet at (0, -.02, .02 + .05 × feet) swung about x (the
        // other way); the fish at (0, -.07, .01); the drops at their places, scaled. Only the bird casts shadows, as in the prototype
        void Stoop()
        {
            var os = View.Osprey;
            if (os == null || ospMesh == null || ospWingMesh == null || ospFeetMesh == null || ospFishMesh == null || ospDropMesh == null) return;
            float t = Time.time;
            os.Update(Mathf.Min(Time.deltaTime, .1f), t, Waterwheel.WaterY(t));
            foreach (var d in os.DropAt)
                Draws.One(ospDropMesh, Matrix4x4.TRS(LandView.ToWorld(d[0], d[1], d[2]), Quaternion.identity, Vector3.one * (float)d[3]), mat, 0, null, 0, null, ShadowCastingMode.Off, false);
            if (!os.Shown) return;
            var p = os.P;
            float s = (float)Osprey.SCALE, fold = (float)p.Fold;
            var q = Quaternion.AngleAxis(-(float)p.Yaw * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)p.Roll * Mathf.Rad2Deg, Vector3.forward)
                    * Quaternion.AngleAxis(-(float)p.Pitch * Mathf.Rad2Deg, Vector3.right);
            var body = Matrix4x4.TRS(LandView.ToWorld(os.Px, p.Y, os.Pz), q, Vector3.one * s);
            Draws.One(ospMesh, body, mat, 0, null, 0, null, ShadowCastingMode.On, true);
            for (int sd = -1; sd <= 1; sd += 2)
            {
                float turn = (sd > 0 ? 0 : Mathf.PI) + sd * .9f * fold, lift = .08f + .6f * (float)p.Flap + 1.1f * (float)p.Up;
                var wing = body * Matrix4x4.Translate(new Vector3(sd * .03f, .014f, -.02f)) * Matrix4x4.Rotate(Quaternion.AngleAxis(-turn * Mathf.Rad2Deg, Vector3.up))
                           * Matrix4x4.Rotate(Quaternion.AngleAxis(lift * Mathf.Rad2Deg, Vector3.forward)) * Matrix4x4.Scale(new Vector3(1 - .45f * fold, 1, 1));
                Draws.One(ospWingMesh, wing, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            if (p.Feet > .05 || p.Fish != 0)
            {
                float f = (float)p.Feet;
                var feet = body * Matrix4x4.Translate(new Vector3(0, -.02f, -(.02f + .05f * f))) * Matrix4x4.Rotate(Quaternion.AngleAxis(1.2f * f * Mathf.Rad2Deg, Vector3.right));
                Draws.One(ospFeetMesh, feet, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            if (p.Fish != 0) Draws.One(ospFishMesh, body * Matrix4x4.Translate(new Vector3(0, -.07f, -.01f)), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // updateTern277's drawing: each shown tern (trnA: the turn, then pitch; z mirrored: both the other way) at its warped place,
        // 1.4, casting shadows; its wings at (±.02, .012, .01) (z mirrored), turned (π for the left one) and folded back (the other
        // way), flapped about z (as it is), narrowed when folded; the fish at (0, .004, .125) turned π/2 about y (the other way);
        // the drops at their places, scaled. Wings, fish and drops cast no shadows, as in the prototype
        void Plunge()
        {
            var tn = View.Terns;
            if (tn == null || trnMesh == null || trnWingMesh == null || trnFishMesh == null || trnDropMesh == null) return;
            float t = Time.time;
            tn.Update(Mathf.Min(Time.deltaTime, .1f), t, Waterwheel.WaterY(t));
            foreach (var d in tn.DropAt)
                Draws.One(trnDropMesh, Matrix4x4.TRS(LandView.ToWorld(d[0], d[1], d[2]), Quaternion.identity, Vector3.one * (float)d[3]), mat, 0, null, 0, null, ShadowCastingMode.Off, false);
            float s = (float)Terns.SCALE;
            foreach (var a in tn.BirdAt)
            {
                var q = Quaternion.AngleAxis(-(float)a[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)a[4] * Mathf.Rad2Deg, Vector3.right);
                var body = Matrix4x4.TRS(LandView.ToWorld(a[0], a[1], a[2]), q, Vector3.one * s);
                Draws.One(trnMesh, body, mat, 0, null, 0, null, ShadowCastingMode.On, true);
                bool fold = a[6] != 0;
                for (int sd = -1; sd <= 1; sd += 2)
                {
                    float turn = (sd > 0 ? 0 : Mathf.PI) + (fold ? sd * -.9f : 0), flap = fold ? .5f : .1f + .55f * (float)a[5];
                    var wing = body * Matrix4x4.Translate(new Vector3(sd * .02f, .012f, -.01f)) * Matrix4x4.Rotate(Quaternion.AngleAxis(-turn * Mathf.Rad2Deg, Vector3.up))
                               * Matrix4x4.Rotate(Quaternion.AngleAxis(flap * Mathf.Rad2Deg, Vector3.forward)) * Matrix4x4.Scale(new Vector3(fold ? .55f : 1, 1, 1));
                    Draws.One(trnWingMesh, wing, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                }
                if (a[7] != 0)
                    Draws.One(trnFishMesh, body * Matrix4x4.Translate(new Vector3(0, .004f, -.125f)) * Matrix4x4.Rotate(Quaternion.AngleAxis(-90, Vector3.up)), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
        }

        // updateStrider230's drawing: each strider (vdmD: the turn; z mirrored: the other way) at the warped place on the water,
        // .003 up and its bob, 2 × g wide and high, 2 × g × (1 - .12 × sweep) long. No shadows, as in the prototype
        void Skating()
        {
            var vd = View.Striders;
            if (vd == null || vdMesh == null) return;
            float t = Time.time;
            double wy = Waterwheel.WaterY(t);
            vd.Update(Mathf.Min(Time.deltaTime, .1f), t, wy);
            if (!vd.Shown) return;
            float s = (float)(Striders.SCALE * vd.G) * (View.Land.ArtRevision >= 455 ? .55f : 1);   // step U741: they were wider than a gull
            foreach (var o in vd.List)
            {
                var pos = LandView.ToWorld(o.X + TerraMath.Wdx(o.X, o.Z), wy + .003 + o.Bob, o.Z + TerraMath.Wdz(o.X, o.Z));
                var q = Quaternion.AngleAxis(-(float)o.Ry * Mathf.Rad2Deg, Vector3.up);
                Draws.One(vdMesh, Matrix4x4.TRS(pos, q, new Vector3(s, s, s * (1 - .12f * (float)o.Sweep))), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
        }

        // updatePheasant227's drawing (fzD, YXZ: pitch, the turn; z mirrored: both the other way) at the warped place, hopY up,
        // 2.4 × Sc, casting shadows; the wings while they beat or glide at (0, .07, .005) (z mirrored), the second mirrored in x,
        // turned WingA about z (as it is), no shadows, as in the prototype
        void Copper()
        {
            var fz = View.Pheasant;
            if (fz == null || fzMesh == null || fzWingMesh == null) return;
            fz.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!fz.Shown) return;
            float s = (float)(Pheasant.SCALE * fz.Sc);
            var pos = LandView.ToWorld(fz.X + TerraMath.Wdx(fz.X, fz.Z), fz.Y + fz.HopY, fz.Z + TerraMath.Wdz(fz.X, fz.Z));
            var q = Quaternion.AngleAxis(-(float)fz.Rot * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)fz.Pitch * Mathf.Rad2Deg, Vector3.right);
            var body = Matrix4x4.TRS(pos, q, Vector3.one * s); if (fz.HopY < .1) body = Aside(7000, body, .10) * body;
            Draws.One(fzMesh, body, mat, 0, null, 0, null, ShadowCastingMode.On, true);
            if (!fz.Wing) return;
            var root = body * Matrix4x4.Translate(new Vector3(0, .07f, -.005f));
            var flap = Matrix4x4.Rotate(Quaternion.AngleAxis((float)fz.WingA * Mathf.Rad2Deg, Vector3.forward));
            Draws.One(fzWingMesh, root * flap, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            Draws.One(fzWingMesh, root * Matrix4x4.Scale(new Vector3(-1, 1, 1)) * flap, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // updateLapwing196's drawing (lwD, YXZ: pitch, the turn, roll; z mirrored: pitch and the turn the other way) at the warped
        // place, hopY up, 1.6; the wings while it flies at (0, .07, .005) (z mirrored), the second mirrored in x, turned WingA
        // about z (as it is). No shadows, as in the prototype
        void Peewit()
        {
            var lw = View.Lapwing;
            if (lw == null || lwMesh == null || lwWingMesh == null) return;
            lw.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!lw.Shown) return;
            float s = (float)Lapwing.SCALE;
            var pos = LandView.ToWorld(lw.X + TerraMath.Wdx(lw.X, lw.Z), lw.Y + lw.HopY, lw.Z + TerraMath.Wdz(lw.X, lw.Z));
            var q = Quaternion.AngleAxis(-(float)lw.Rot * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)lw.Pitch * Mathf.Rad2Deg, Vector3.right)
                    * Quaternion.AngleAxis((float)lw.Roll * Mathf.Rad2Deg, Vector3.forward);
            var body = Matrix4x4.TRS(pos, q, Vector3.one * s);
            Draws.One(Forge.Aloft(lwMesh, lw.Wing), body, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (!lw.Wing) return;
            var root = body * Matrix4x4.Translate(new Vector3(0, .07f, -.005f));
            var flap = Matrix4x4.Rotate(Quaternion.AngleAxis((float)lw.WingA * Mathf.Rad2Deg, Vector3.forward));
            Draws.One(lwWingMesh, root * flap, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            Draws.One(lwWingMesh, root * Matrix4x4.Scale(new Vector3(-1, 1, 1)) * flap, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // updateSparrow183's drawing: each sparrow (vbD, YXZ: pitch, the turn, roll; z mirrored: pitch and the turn the other way)
        // at the warped place, 1.4; its wings on the same place and turn, 1.4 × WingX wide; the dust puffs at their places, turned
        // about y (the other way), scaled; the dusty patch at the warped centre, .012 up, turned Az (the other way), .24 × PatchK
        // wide. No shadows cast; the patch takes them, as in the prototype
        void Dusting()
        {
            var vb = View.Sparrows;
            if (vb == null || vbMesh == null || vbWingMesh == null || vbPuffMesh == null || vbPatchMesh == null) return;
            float t = Time.time;
            vb.Update(Mathf.Min(Time.deltaTime, .1f), t);
            float s = (float)Sparrows.SCALE;
            foreach (var b in vb.List)
            {
                if (!b.Shown) continue;
                var pos = LandView.ToWorld(b.X + b.Dx + TerraMath.Wdx(b.X, b.Z), b.Y, b.Z + b.Dz + TerraMath.Wdz(b.X, b.Z));
                var q = Quaternion.AngleAxis(-(float)b.Rot * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)b.Pitch * Mathf.Rad2Deg, Vector3.right)
                        * Quaternion.AngleAxis((float)b.Roll * Mathf.Rad2Deg, Vector3.forward);
                Draws.One(Forge.Aloft(vbMesh, b.Wing), Matrix4x4.TRS(pos, q, Vector3.one * s), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                if (b.Wing) Draws.One(vbWingMesh, Matrix4x4.TRS(pos, q, new Vector3(s * (float)b.WingX, s, s)), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            if (vb.On)
                foreach (var p in vb.Puffs)
                {
                    var f = vb.PuffAt(p);
                    Draws.One(vbPuffMesh, Matrix4x4.TRS(LandView.ToWorld(f[0], f[1], f[2]), Quaternion.AngleAxis(-(float)f[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)f[4]), mat, 0, null, 0, null, ShadowCastingMode.Off, false);
                }
            if (vb.Patch)
            {
                float k = (float)vb.PatchK;
                var at = LandView.ToWorld(vb.Cx + TerraMath.Wdx(vb.Cx, vb.Cz), vb.Cy + .012, vb.Cz + TerraMath.Wdz(vb.Cx, vb.Cz));
                Draws.One(vbPatchMesh, Matrix4x4.TRS(at, Quaternion.AngleAxis(-(float)vb.Az * Mathf.Rad2Deg, Vector3.up), new Vector3(.24f * k, 1, .24f * k)), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
        }

        // updateCormorant199's drawing (bkD, YXZ: pitch, the turn; z mirrored: both the other way) at its place (warped on the
        // bank), 1.7; the wings flapping at (0, .095, 0), the second mirrored in x, turned about z (as it is); or spread to dry at
        // (0, .1, -.005) (z mirrored), turned lift × spread about z and -1.25 × spread about x (the other way), .25 + .75 × spread
        // wide; the fish at (0, .158, .16) (z mirrored), turned π/2 about y (the other way). No shadows, as in the prototype
        void Shag()
        {
            var bk = View.Cormorant;
            if (bk == null || bkMesh == null || bkWingMesh == null || bkFishMesh == null) return;
            float t = Time.time;
            bk.Update(Mathf.Min(Time.deltaTime, .1f), t, Waterwheel.WaterY(t));
            if (!bk.Shown) return;
            float s = (float)Cormorant.SCALE;
            double wx = bk.Warped ? TerraMath.Wdx(bk.X, bk.Z) : 0, wz = bk.Warped ? TerraMath.Wdz(bk.X, bk.Z) : 0;
            var body = Matrix4x4.TRS(LandView.ToWorld(bk.X + wx, bk.Y, bk.Z + wz), Quaternion.AngleAxis(-(float)bk.Rot * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)bk.Pitch * Mathf.Rad2Deg, Vector3.right), Vector3.one * s);
            Draws.One(bkMesh, body, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            var mirror = Matrix4x4.Scale(new Vector3(-1, 1, 1));
            if (bk.Wing == 1)
            {
                var root = body * Matrix4x4.Translate(new Vector3(0, .095f, 0));
                var flap = Matrix4x4.Rotate(Quaternion.AngleAxis((float)bk.WingA * Mathf.Rad2Deg, Vector3.forward));
                Draws.One(bkWingMesh, root * flap, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                Draws.One(bkWingMesh, root * mirror * flap, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            else if (bk.Wing == 2)
            {
                float k = (float)bk.Spread;
                var root = body * Matrix4x4.Translate(new Vector3(0, BuildingView.Soft ? .083f : .1f, .005f));      // step U878: the back was drawn thinner in U812, and the raised wings stood over it
                var turn = Matrix4x4.TRS(Vector3.zero, Quaternion.AngleAxis((float)bk.Lift * k * Mathf.Rad2Deg, Vector3.forward) * Quaternion.AngleAxis(1.25f * k * Mathf.Rad2Deg, Vector3.right), new Vector3(.25f + .75f * k, 1, 1));
                Draws.One(bkWingMesh, root * turn, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                Draws.One(bkWingMesh, root * mirror * turn, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            if (bk.Fish > .02)
                Draws.One(bkFishMesh, body * Matrix4x4.TRS(new Vector3(0, .158f, -.16f), Quaternion.AngleAxis(-90, Vector3.up), Vector3.one * (float)bk.Fish), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // updateCrab182's drawing: each crab (krD, YXZ: the turn, then rz; z mirrored: the turn the other way, rz as it is) at the
        // warped place, 1.3; its claws on it at (±.03, .022, .022) (z mirrored), turned ∓.3 about y and raised by raise about x
        // (both the other way in the mirror). All cast shadows, as in the prototype
        void Sidle()
        {
            var kr = View.Crabs;
            if (kr == null || krMesh == null || krClawMesh == null) return;
            float t = Time.time;
            kr.Update(Mathf.Min(Time.deltaTime, .1f), t, Waterwheel.WaterY(t));
            if (!kr.On) return;
            float s = (float)Crabs.SCALE;
            foreach (var c in kr.List)
            {
                if (!c.Shown) continue;
                var pos = LandView.ToWorld(c.X + c.Dx + TerraMath.Wdx(c.X, c.Z), c.Y, c.Z + c.Dz + TerraMath.Wdz(c.X, c.Z));
                var body = Matrix4x4.TRS(pos, Quaternion.AngleAxis(-(float)c.Rot * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)c.Rz * Mathf.Rad2Deg, Vector3.forward), Vector3.one * s);
                Draws.One(krMesh, body, mat, 0, null, 0, null, ShadowCastingMode.On, true);
                var raise = Quaternion.AngleAxis((float)c.Raise * Mathf.Rad2Deg, Vector3.right);
                for (int sx = -1; sx <= 1; sx += 2)
                    Draws.One(krClawMesh, body * Matrix4x4.TRS(new Vector3(sx * .03f, .022f, -.022f), Quaternion.AngleAxis(sx * .3f * Mathf.Rad2Deg, Vector3.up) * raise, Vector3.one), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            }
        }

        // updateHoopoe194's drawing (udD, YXZ: pitch, the turn; z mirrored: both the other way) at the warped place, hopY up, 1.6;
        // the crest on it at (0, .1, .054) (z mirrored) folded back by (1 - crest) × 1.05 and flattened; the two wings at (0, .068,
        // 0), the second mirrored in x, turned about z (unchanged by the mirror) while it flies; the grub at its place, turned
        // (0, the turn, up × 6) (XYZ). No shadows, as in the prototype
        void Upupa()
        {
            var ud = View.Hoopoe;
            if (ud == null || udMesh == null || udCrestMesh == null || udWingMesh == null || udGrubMesh == null) return;
            ud.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!ud.Shown) return;
            float s = (float)Hoopoe.SCALE, k = (float)ud.Crest;
            var pos = LandView.ToWorld(ud.X + TerraMath.Wdx(ud.X, ud.Z), ud.Y + ud.HopY, ud.Z + TerraMath.Wdz(ud.X, ud.Z));
            var turn = Quaternion.AngleAxis(-(float)ud.Rot * Mathf.Rad2Deg, Vector3.up);
            var body = Matrix4x4.TRS(pos, turn * Quaternion.AngleAxis(-(float)ud.Pitch * Mathf.Rad2Deg, Vector3.right), Vector3.one * s);
            Draws.One(Forge.Aloft(udMesh, ud.Wing), body, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            Draws.One(udCrestMesh, body * Matrix4x4.TRS(new Vector3(0, .1f, -.054f), Quaternion.AngleAxis((1 - k) * 1.05f * Mathf.Rad2Deg, Vector3.right), new Vector3(1, .45f + .55f * k, 1)), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (ud.Wing)
            {
                var flap = Quaternion.AngleAxis((float)ud.WingA * Mathf.Rad2Deg, Vector3.forward);
                var root = body * Matrix4x4.Translate(new Vector3(0, .068f, 0));
                Draws.One(udWingMesh, root * Matrix4x4.Rotate(flap), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
                Draws.One(udWingMesh, root * Matrix4x4.Scale(new Vector3(-1, 1, 1)) * Matrix4x4.Rotate(flap), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            if (ud.Grub)
                Draws.One(udGrubMesh, Matrix4x4.TRS(LandView.ToWorld(ud.GrubAt[0], ud.GrubAt[1], ud.GrubAt[2]), turn * Quaternion.AngleAxis((float)ud.GrubUp * 6 * Mathf.Rad2Deg, Vector3.forward), Vector3.one * s), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // updateWagtail181's drawing (wgD, YXZ: pitch, the turn; z mirrored: both the other way) at the warped place, 1.5; the tail
        // on it at (0, .062, -.05) (z mirrored) tipped by wag; the wings while it flies or snaps, flicking; the midge, unlit. No
        // shadows, as in the prototype
        void Wagging()
        {
            var wg = View.Wagtail;
            if (wg == null || wgMesh == null || wgTailMesh == null || wgWingMesh == null || wgMidgeMesh == null) return;
            wg.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!wg.Shown) return;
            float s = (float)Wagtail.SCALE;
            var pos = LandView.ToWorld(wg.X + TerraMath.Wdx(wg.X, wg.Z), wg.Y, wg.Z + TerraMath.Wdz(wg.X, wg.Z));
            var q = Quaternion.AngleAxis(-(float)wg.Rot * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)wg.Pitch * Mathf.Rad2Deg, Vector3.right);
            var body = Matrix4x4.TRS(pos, q, Vector3.one * s);
            Draws.One(Forge.Aloft(wgMesh, wg.Flap), body, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            Draws.One(wgTailMesh, body * Matrix4x4.TRS(new Vector3(0, .062f, .05f), Quaternion.AngleAxis(-(float)wg.Wag * Mathf.Rad2Deg, Vector3.right), Vector3.one), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (wg.Flap) Draws.One(wgWingMesh, Matrix4x4.TRS(pos, q, new Vector3(s * (float)wg.Flick, s, s)), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (wg.Mid) Draws.One(wgMidgeMesh, Matrix4x4.Translate(LandView.ToWorld(wg.Midge[0], wg.Midge[1], wg.Midge[2])), eyeMat, 0, null, 0, null, ShadowCastingMode.Off, false);
        }

        // updateKingfisher130's drawing (kgD, YXZ: pitch, yaw; z mirrored: both the other way) at the warped place, 1.5, casting
        // shadows; the fish on the same matrix; the wings while it flies, flicking; the twig, casting shadows, from its base to
        // its tip (a unit box along z stretched and turned to look at the tip; mirrored: Unity's forward points back from the tip)
        void Halcyon()
        {
            var kg = View.Kingfisher;
            if (kg == null || kgMesh == null || kgWingMesh == null || kgFishMesh == null || kgTwigMesh == null) return;
            float t = Time.time;
            kg.Update(Mathf.Min(Time.deltaTime, .1f), t, Waterwheel.WaterY(t));
            if (kg.TwigShown)
            {
                Vector3 from = LandView.ToWorld(kg.TwigB[0], kg.TwigB[1], kg.TwigB[2]), to = LandView.ToWorld(kg.TwigT[0], kg.TwigT[1], kg.TwigT[2]);
                Draws.One(kgTwigMesh, Matrix4x4.TRS(from, Quaternion.LookRotation(from - to, Vector3.up), new Vector3(1, 1, (float)kg.TwigLen)), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            }
            if (!kg.Shown) return;
            float s = (float)Kingfisher.SCALE;
            var pos = LandView.ToWorld(kg.X + TerraMath.Wdx(kg.X, kg.Z), kg.Y, kg.Z + TerraMath.Wdz(kg.X, kg.Z));
            var q = Quaternion.AngleAxis(-(float)kg.Ry * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)kg.P * Mathf.Rad2Deg, Vector3.right);
            var body = Matrix4x4.TRS(pos, q, Vector3.one * s);
            Draws.One(Forge.Aloft(kgMesh, kg.Flap), body, mat, 0, null, 0, null, ShadowCastingMode.On, true);
            if (kg.FishShown) Draws.One(kgFishMesh, body, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (kg.Flap) Draws.One(kgWingMesh, Matrix4x4.TRS(pos, q, new Vector3(s * (float)kg.Flick, s, s)), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // updateBlackbird149's drawing (drD, YXZ: pitch, the turn, roll; z mirrored: pitch and the turn the other way) at the warped
        // place, 1.6; the wings while it flies, flicking; the worm from its hole to the beak's tip, a unit cylinder along z
        // stretched to its length and turned to look at the tip (mirrored: Unity's forward points back from the tip). No shadows
        void Thrush()
        {
            var dr = View.Blackbird;
            if (dr == null || drMesh == null || drWingMesh == null || drWormMesh == null) return;
            dr.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!dr.Shown) return;
            float s = (float)Blackbird.SCALE;
            var pos = LandView.ToWorld(dr.X + TerraMath.Wdx(dr.X, dr.Z), dr.Y, dr.Z + TerraMath.Wdz(dr.X, dr.Z));
            var q = Quaternion.AngleAxis(-(float)dr.Rot * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)dr.Pitch * Mathf.Rad2Deg, Vector3.right)
                    * Quaternion.AngleAxis((float)dr.Roll * Mathf.Rad2Deg, Vector3.forward);
            Draws.One(Forge.Aloft(drMesh, dr.Flap), Matrix4x4.TRS(pos, q, Vector3.one * s), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (dr.Flap) Draws.One(drWingMesh, Matrix4x4.TRS(pos, q, new Vector3(s * (float)dr.Flick, s, s)), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (dr.Worm)
            {
                Vector3 from = LandView.ToWorld(dr.Hole[0], dr.Hole[1], dr.Hole[2]), to = LandView.ToWorld(dr.Tip[0], dr.Tip[1], dr.Tip[2]);
                Draws.One(drWormMesh, Matrix4x4.TRS(from, Quaternion.LookRotation(from - to, Vector3.up), new Vector3(1, 1, (float)dr.Len)), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
        }

        // updateKestrel148's drawing (T·Ry·Rx·S at 1.7; z mirrored: both turn the other way); the wings on it at (±.018, .016, .008),
        // turned ±wa about z (unchanged by the mirror), wsx wide; the tail at (0, .004, -.06), tipped tp, tsx wide; the vole beside
        // it on the ground or .062 down in its claws. No shadows, as in the prototype
        void Hovering()
        {
            var ks = View.Kestrel;
            if (ks == null || ksMesh == null || ksTailMesh == null || ksWingLMesh == null || ksWingRMesh == null || ksVoleMesh == null) return;
            ks.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!ks.Shown) return;
            float s = (float)Kestrel.SCALE, rot = (float)ks.Rot;
            var body = Matrix4x4.TRS(LandView.ToWorld(ks.X, ks.Y, ks.Z), Quaternion.AngleAxis(-rot * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)ks.Pitch * Mathf.Rad2Deg, Vector3.right), Vector3.one * s);
            Draws.One(ksMesh, body, mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            var wide = new Vector3((float)ks.Wsx, 1, 1);
            Draws.One(ksWingLMesh, body * Matrix4x4.TRS(new Vector3(-.018f, .016f, -.008f), Quaternion.AngleAxis(-(float)ks.Wa * Mathf.Rad2Deg, Vector3.forward), wide), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            Draws.One(ksWingRMesh, body * Matrix4x4.TRS(new Vector3(.018f, .016f, -.008f), Quaternion.AngleAxis((float)ks.Wa * Mathf.Rad2Deg, Vector3.forward), wide), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            Draws.One(ksTailMesh, body * Matrix4x4.TRS(new Vector3(0, .004f, .06f), Quaternion.AngleAxis(-(float)ks.Tp * Mathf.Rad2Deg, Vector3.right), new Vector3((float)ks.Tsx, 1, 1)), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (ks.Vole == 1)
            {
                double sn = System.Math.Sin(ks.Rot), cs = System.Math.Cos(ks.Rot);
                Draws.One(ksVoleMesh, Matrix4x4.TRS(LandView.ToWorld(ks.Gx + sn * .13 + cs * .04, ks.Gy + .004, ks.Gz + cs * .13 - sn * .04), Quaternion.AngleAxis(-(rot + 2.2f) * Mathf.Rad2Deg, Vector3.up), Vector3.one * s), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            else if (ks.Vole == 2) Draws.One(ksVoleMesh, body * Matrix4x4.Translate(new Vector3(0, -.062f, 0)), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // updateOtter118's drawing (otD, YXZ: pitch, yaw, then the roll; z mirrored: pitch and yaw turn the other way) at 1.6; the
        // fish .012 down and .15 ahead along it (× 1.6), turned across, at 1.6 × fish. No shadows, as in the prototype
        void Holt()
        {
            var ot = View.Otter;
            if (ot == null || otMesh == null || otFishMesh == null) return;
            float t = Time.time;
            ot.Update(Mathf.Min(Time.deltaTime, .1f), t, Waterwheel.WaterY(t));
            if (!ot.Shown) return;
            var pos = LandView.ToWorld(ot.X, ot.Y, ot.Z);
            var q = Quaternion.AngleAxis(-(float)ot.Yaw * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)ot.Pitch * Mathf.Rad2Deg, Vector3.right)
                    * Quaternion.AngleAxis((float)ot.Roll * Mathf.Rad2Deg, Vector3.forward);
            float s = (float)Otter.SCALE;
            Draws.One(otMesh, Matrix4x4.TRS(pos, q, Vector3.one * s), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (ot.Fish > 0)
                Draws.One(otFishMesh, Matrix4x4.TRS(pos, q, Vector3.one) * Matrix4x4.TRS(new Vector3(0, -.012f * s, -.15f * s), Quaternion.AngleAxis(-90, Vector3.up), Vector3.one * s * (float)ot.Fish), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // updateMagpie120's drawing (mpD, YXZ: pitch, then yaw; z mirrored: both turn the other way) at 1.4, the wings while it
        // flies; the coin in its beak (.027, .108 along the head at 1.4, turned flat) or lying in the grass at 1.3; the glint, unlit,
        // facing the camera and turning. No shadows, as in the prototype
        void Shiny()
        {
            var mg = View.Magpie;
            if (mg == null || mpMesh == null || mpWingMesh == null || mpCoinMesh == null || mpSparkMesh == null) return;
            mg.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!mg.Shown) return;
            var pos = LandView.ToWorld(mg.X, mg.Y, mg.Z);
            var q = Quaternion.AngleAxis(-(float)mg.Yaw * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)mg.Pitch * Mathf.Rad2Deg, Vector3.right);
            float s = (float)Magpie.SCALE;
            Draws.One(Forge.Aloft(mpMesh, mg.Fly), Matrix4x4.TRS(pos, q, Vector3.one * s), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (mg.Fly) Draws.One(mpWingMesh, Matrix4x4.TRS(pos, q, new Vector3(s * (float)mg.Wing, s, s)), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (mg.Coin == 2)
                Draws.One(mpCoinMesh, Matrix4x4.TRS(pos, q, Vector3.one) * Matrix4x4.Translate(new Vector3(0, .027f * s, -.108f * s)) * Matrix4x4.Rotate(Quaternion.AngleAxis(-90, Vector3.right)) * Matrix4x4.Scale(Vector3.one * 1.1f), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            else if (mg.Coin == 1)
                Draws.One(mpCoinMesh, Matrix4x4.TRS(LandView.ToWorld(mg.Cx, mg.CoinY, mg.Cz), Quaternion.identity, Vector3.one * 1.3f), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (mg.Spark && Camera.main != null)
                Draws.One(mpSparkMesh, Matrix4x4.TRS(LandView.ToWorld(mg.Cx, mg.SparkY, mg.Cz), (Camera.main != null ? Camera.main.transform.rotation : Quaternion.identity) * Quaternion.AngleAxis((float)mg.SparkRz * Mathf.Rad2Deg, Vector3.forward), Vector3.one * (float)mg.SparkS), eyeMat, 0, null, 0, null, ShadowCastingMode.Off, false);
        }

        // updateLark113's drawing (lkD, YXZ: pitch, then the turn; z mirrored: both turn the other way) at 2.1; the wings while
        // they beat, across. No shadows, as in the prototype
        void Trill()
        {
            var lk = View.Lark;
            if (lk == null || lkMesh == null || lkWingMesh == null) return;
            lk.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!lk.Shown) return;
            var pos = LandView.ToWorld(lk.X, lk.Y, lk.Z);
            var q = Quaternion.AngleAxis(-(float)lk.Rot * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)lk.Pitch * Mathf.Rad2Deg, Vector3.right);
            float s = (float)Lark.SCALE;
            Draws.One(lkMesh, Matrix4x4.TRS(pos, q, Vector3.one * s), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            if (lk.Flap) Draws.One(lkWingMesh, Matrix4x4.TRS(pos, q, new Vector3(s * (float)lk.Wing, s, s)), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // updateCuckoo110's drawing (ckD, YXZ: pitch, then the turn; z mirrored: both turn the other way), stretched up as it
        // calls; the wings while it flies, beating across. Both cast shadows
        void KuKu()
        {
            var ck = View.Cuckoo;
            if (ck == null || ckMesh == null || ckWingMesh == null) return;
            ck.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!ck.Shown) return;
            var pos = LandView.ToWorld(ck.X, ck.Y, ck.Z);
            var q = Quaternion.AngleAxis(-(float)ck.Rot * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)ck.Pitch * Mathf.Rad2Deg, Vector3.right);
            float s = (float)Cuckoo.SCALE;
            Draws.One(Forge.Aloft(ckMesh, ck.Fly), Matrix4x4.TRS(pos, q, new Vector3(s, s * (float)ck.Stretch, s)), mat, 0);
            if (ck.Fly) Draws.One(ckWingMesh, Matrix4x4.TRS(pos, q, new Vector3(s * (float)ck.Wing, s, s)), mat, 0);
        }

        // updateCow106's drawing (aniD, YXZ: the head tilt, the turn, 0; z mirrored: both turn the other way) at 1.1; the tail
        // hung from the rump (0, .31, -.19), Euler(.18, 0, swish) (x turns the other way, z stays). No shadows, as in the prototype
        void Moo()
        {
            var cw = View.Cows;
            if (cw == null || cowMesh == null || cowTailMesh == null) return;
            cw.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            for (int i = 0; i < cw.Shown; i++)
            {
                var A = cw.At[i];
                double x = A[0], y = A[1], z = A[2]; int own = 9000 + cw.List.IndexOf(cw.Shows[i]); room?.Of(own, ref x, ref y, ref z, .2, cw.Shows[i].Milk != 0, A[3], .62, .26);      // step U1182: it hung over the brink of the farm's terrace
                cowM[i] = Matrix4x4.TRS(LandView.ToWorld(x, y, z), Quaternion.AngleAxis(-(float)(A[3] + Askew(own)) * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)A[4] * Mathf.Rad2Deg, Vector3.right), Vector3.one * 1.1f);
                cowTM[i] = cowM[i] * Matrix4x4.Translate(new Vector3(0, .31f, .19f)) * Matrix4x4.Rotate(Quaternion.AngleAxis(-.18f * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis((float)A[5] * Mathf.Rad2Deg, Vector3.forward));
            }
            if (cw.Shown > 0)
            {
                Draws.Instanced(cowMesh, 0, mat, cowM, cw.Shown, null, ShadowCastingMode.Off, true);
                Draws.Instanced(cowTailMesh, 0, mat, cowTM, cw.Shown, null, ShadowCastingMode.Off, true);
            }
        }

        // updateBoar91's drawing (z mirrored: turns about y and x go the other way): the sow and her piglets turned and sized,
        // the head down about the neck (0, .06, .1) as they root, casting shadows; the clods (XYZ) sized as they fly and the dug
        // patches turned and stretched, casting none
        void Snout()
        {
            var bb = View.Boar;
            if (bb == null || bbSowMesh == null || bbPigMesh == null || bbDirtMesh == null || bbPatchMesh == null) return;
            bb.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (bb.Shown)
            {
                Draws.One(bbSowMesh, Swine(bb.SowAt), mat, 0);
                for (int i = 0; i < 4; i++) Draws.One(bbPigMesh, Swine(bb.PigAt[i]), mat, 0);
            }
            for (int i = 0; i < bb.DirtN; i++)
            {
                var D = bb.DirtAt[i];
                var q = Quaternion.AngleAxis(-(float)D[3] * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis(-(float)D[4] * Mathf.Rad2Deg, Vector3.up);
                bbDirtM[i] = Matrix4x4.TRS(LandView.ToWorld(D[0], D[1], D[2]), q, Vector3.one * (float)D[5]);
            }
            if (bb.DirtN > 0) Draws.Instanced(bbDirtMesh, 0, mat, bbDirtM, bb.DirtN, null, ShadowCastingMode.Off, false);
            for (int i = 0; i < bb.PatchN; i++)
            {
                var A = bb.PatchAt[i];
                bbPatchM[i] = Matrix4x4.TRS(LandView.ToWorld(A[0], A[1], A[2]), Quaternion.AngleAxis(-(float)A[3] * Mathf.Rad2Deg, Vector3.up), new Vector3((float)A[4], 1, (float)A[5]));
            }
            if (bb.PatchN > 0) Draws.Instanced(bbPatchMesh, 0, mat, bbPatchM, bb.PatchN, null, ShadowCastingMode.Off, true);
        }

        static Matrix4x4 Swine(double[] P)
        {
            var m = Matrix4x4.TRS(LandView.ToWorld(P[0], P[1], P[2]), Quaternion.AngleAxis(-(float)P[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)P[4]);
            if (P[5] == 0) return m;
            return m * Matrix4x4.Translate(new Vector3(0, .06f, -.1f)) * Matrix4x4.Rotate(Quaternion.AngleAxis(-(float)P[5] * Mathf.Rad2Deg, Vector3.right)) * Matrix4x4.Translate(new Vector3(0, -.06f, .1f));
        }

        // updateBear84's drawing (z mirrored: turns about y and x go the other way): the bear and its cubs turned and sized,
        // the bear reared about its hind feet (0, 0, -.11) or its head down about its neck (0, .1, .11); all cast shadows
        void Roam()
        {
            var br = View.Bear;
            if (br == null || bearMesh == null) return;
            br.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            for (int i = 0; i < br.Shown; i++)
            {
                var P = br.At[i];
                var m = Matrix4x4.TRS(LandView.ToWorld(P[0], P[1], P[2]), Quaternion.AngleAxis(-(float)P[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)P[4]);
                if (P[5] > .001) m = m * Matrix4x4.Translate(new Vector3(0, 0, .11f)) * Matrix4x4.Rotate(Quaternion.AngleAxis((float)P[5] * Mathf.Rad2Deg, Vector3.right)) * Matrix4x4.Translate(new Vector3(0, 0, -.11f));
                else if (P[6] != 0) m = m * Matrix4x4.Translate(new Vector3(0, .1f, -.11f)) * Matrix4x4.Rotate(Quaternion.AngleAxis(-(float)P[6] * Mathf.Rad2Deg, Vector3.right)) * Matrix4x4.Translate(new Vector3(0, -.1f, .11f));
                Draws.One(bearMesh, m, mat, 0);
            }
        }

        // updateCrow87's drawing (z mirrored: turns about y and x go the other way, about z they stay): each crow turned,
        // pitched while it pecks and 1.6 times the size, casting a shadow; in the air its two wings flap at the shoulders
        // (.03 out, .075 up), without shadows
        void Peckers()
        {
            var cw = View.Crows;
            if (cw == null || crowMesh == null || crowWingMesh == null) return;
            cw.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            int nw = 0;
            for (int i = 0; i < cw.Shown; i++)
            {
                var A = cw.At[i];
                crowM[i] = Matrix4x4.TRS(LandView.ToWorld(A[0], A[1], A[2]), Quaternion.AngleAxis(-(float)A[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)A[4] * Mathf.Rad2Deg, Vector3.right), Vector3.one * 1.6f);
                if (A[5] == 0) continue;
                for (int s = 0; s < 2; s++)
                    crowWM[nw++] = crowM[i] * Matrix4x4.Translate(new Vector3(s != 0 ? -.03f : .03f, .075f, 0)) * Matrix4x4.Rotate(Quaternion.AngleAxis((s != 0 ? Mathf.PI - (float)A[6] : (float)A[6]) * Mathf.Rad2Deg, Vector3.forward));
            }
            if (cw.Shown > 0) Flown(crowMesh, crowM, cw.Shown, crowWM, nw, ShadowCastingMode.On);
            if (nw > 0) Draws.Instanced(crowWingMesh, 0, mat, crowWM, nw, null, ShadowCastingMode.Off, false);
        }

        // updateSwan85's drawing (z mirrored: turns about y and x go the other way, about z they stay): on the water each swan
        // turned and sized, its neck bent down about its foot (0, .02, .08); in the air each turned, pitched and 1.5 times the
        // size, its two wings flapping at the shoulders. All cast shadows
        void Paddle()
        {
            var sn = View.Swans;
            if (sn == null || swanMesh == null || cygMesh == null || swanFlyMesh == null || swanWingMesh == null) return;
            double t = Time.time;
            sn.Update(Mathf.Min(Time.deltaTime, .1f), t, Waterwheel.WaterY(t));
            for (int i = 0; i < sn.SwanN; i++) Draws.One(swanMesh, OnWater(sn.SwanAt[i]), mat, 0);
            for (int i = 0; i < sn.CygN; i++) Draws.One(cygMesh, OnWater(sn.CygAt[i]), mat, 0);
            for (int i = 0; i < sn.FlyN; i++)
            {
                var P = sn.FlyAt[i];
                var body = Matrix4x4.TRS(LandView.ToWorld(P[0], P[1], P[2]), Quaternion.AngleAxis(-(float)P[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)P[4] * Mathf.Rad2Deg, Vector3.right), Vector3.one * 1.5f);
                Draws.One(swanFlyMesh, body, mat, 0);
                for (int s = 0; s < 2; s++)
                    Draws.One(swanWingMesh, body * Matrix4x4.Translate(new Vector3(s != 0 ? -.05f : .05f, .03f, -.02f)) * Matrix4x4.Rotate(Quaternion.AngleAxis((s != 0 ? Mathf.PI - (float)P[5] : (float)P[5]) * Mathf.Rad2Deg, Vector3.forward)), mat, 0);
            }
        }

        static Matrix4x4 OnWater(double[] P)
        {
            var m = Matrix4x4.TRS(LandView.ToWorld(P[0], P[1], P[2]), Quaternion.AngleAxis(-(float)P[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)P[4]);
            if (P[5] == 0) return m;
            return m * Matrix4x4.Translate(new Vector3(0, .02f, -.08f)) * Matrix4x4.Rotate(Quaternion.AngleAxis(-(float)P[5] * Mathf.Rad2Deg, Vector3.right)) * Matrix4x4.Translate(new Vector3(0, -.02f, .08f));
        }

        // updateReeds82's drawing: each clump (XYZ: x and y turn the other way, z stays) at its size; no shadows
        void Sway()
        {
            var rd = View.Reeds;
            if (rd == null || reedMesh == null) return;
            rd.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            for (int i = 0; i < rd.Shown; i++)
            {
                var P = rd.At[i];
                var q = Quaternion.AngleAxis(-(float)P[3] * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis(-(float)P[4] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)P[5] * Mathf.Rad2Deg, Vector3.forward);
                reedM[i] = Matrix4x4.TRS(LandView.ToWorld(P[0], P[1], P[2]), q, new Vector3((float)P[6], (float)P[7], (float)P[8]));
            }
            if (rd.Shown > 0) Draws.Instanced(reedMesh, 0, mat, reedM, rd.Shown, null, ShadowCastingMode.Off, false);
        }

        // updateBeaver78's drawing: the lodge turned about y (z mirrored: the other way); the beaver (dummy, YXZ: pitch, turn, 0;
        // x and y turn the other way) 1.5 times the size, the branch on the same matrix while it carries it; all three cast
        // shadows. The chips (XYZ: x and y turn the other way, z stays), sized as they fly, cast none
        void Gnaw()
        {
            var bv = View.Beaver;
            if (bv == null || bvMesh == null || bvLodgeMesh == null) return;
            double t = Time.time;
            bv.Update(Mathf.Min(Time.deltaTime, .1f), t, Waterwheel.WaterY(t));
            if (!bv.LodgeShown) return;
            var L = bv.LodgeAt;
            Draws.One(bvLodgeMesh, Matrix4x4.TRS(LandView.ToWorld(L[0], L[1], L[2]), Quaternion.AngleAxis(-(float)L[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one), mat, 0);
            if (!bv.Shown) return;
            var A = bv.At;
            var q = Quaternion.AngleAxis(-(float)A[4] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)A[3] * Mathf.Rad2Deg, Vector3.right);
            var body = Matrix4x4.TRS(LandView.ToWorld(A[0], A[1], A[2]), q, Vector3.one * (float)Beaver.SCALE);
            Draws.One(bvMesh, body, mat, 0);
            if (bv.Carry && bvBrMesh != null) Draws.One(bvBrMesh, body, mat, 0);
            if (bv.Chips == 0 || bvChMesh == null) return;
            for (int i = 0; i < bv.Chips; i++)
            {
                var C = bv.ChipAt[i];
                var cq = Quaternion.AngleAxis(-(float)C[3] * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis(-(float)C[4] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)C[5] * Mathf.Rad2Deg, Vector3.forward);
                bvChM[i] = Matrix4x4.TRS(LandView.ToWorld(C[0], C[1], C[2]), cq, Vector3.one * (float)C[6]);
            }
            Draws.Instanced(bvChMesh, 0, mat, bvChM, bv.Chips, null, ShadowCastingMode.Off, false);
        }

        // updateDolph77's drawing (dummy, YXZ: pitch, turn, 0; z mirrored: x and y turn the other way), 1.35 times the size,
        // casting shadows
        void Dive()
        {
            var dlp = View.Dolphins;
            if (dlp == null || dlpMesh == null) return;
            double t = Time.time;
            dlp.Update(Mathf.Min(Time.deltaTime, .1f), t, Waterwheel.WaterY(t));
            int n = dlp.Shown;
            if (n == 0) return;
            for (int i = 0; i < n; i++)
            {
                var A = dlp.At[i];
                var q = Quaternion.AngleAxis(-(float)A[4] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)A[3] * Mathf.Rad2Deg, Vector3.right);
                dlpM[i] = Matrix4x4.TRS(LandView.ToWorld(A[0], A[1], A[2]), q, Vector3.one * (float)Dolphins.SCALE);
            }
            Draws.Instanced(dlpMesh, 0, mat, dlpM, n, null, ShadowCastingMode.On, true);
        }

        // updateMurmur's drawing: the flock ahead of the camera, its centre D along the way through the screen point (murV, from
        // ScreenX, .42), each bird at centre + right * x + up * y + murV * z; each a dot facing the camera, 2.6 pixels across
        // whatever the distance (sizeAttenuation false), 0x22242a at .9 × murK's opacity, no shadows
        void Swirl()
        {
            var mur = View.Murmur;
            if (mur == null || murMat == null) return;
            mur.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            var cam = Camera.main;
            if (!mur.Shown || cam == null) return;
            var tr = cam.transform;
            Vector3 v = cam.ViewportPointToRay(new Vector3((float)(mur.ScreenX + 1) * .5f, (float)(Murmur.SCREEN_Y + 1) * .5f, 0)).direction, r = tr.right, u = tr.up;
            var c0 = tr.position + v * (float)mur.D;
            float px = 2.6f * 2f * (float)mur.D * Mathf.Tan(cam.fieldOfView * .5f * Mathf.Deg2Rad) / Mathf.Max(1, Screen.height);
            for (int k = 0; k < Murmur.N; k++)
            {
                var L = mur.Local[k];
                murM[k] = Matrix4x4.TRS(c0 + r * (float)L[0] + u * (float)L[1] + v * (float)L[2], tr.rotation, Vector3.one * px);
            }
            var c = Lin(0x22242a);
            murMat.SetVector(ColorId, new Vector4(c.r, c.g, c.b, (float)(.9 * mur.K)));
            Draws.Instanced(murMesh, 0, murMat, murM, Murmur.N, null, ShadowCastingMode.Off, false);
        }

        // updateDucklings' drawing (dummy): turned about y (z mirrored: the other way), sized by dlK; they cast shadows
        void Trail()
        {
            var dls = View.Ducklings;
            if (dls == null || dlMesh == null) return;
            dls.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            int n = dls.Shown;
            if (n == 0) return;
            for (int i = 0; i < n; i++)
            {
                var A = dls.At[i];
                dlM[i] = Matrix4x4.TRS(LandView.ToWorld(A[0], A[1], A[2]), Quaternion.AngleAxis(-(float)A[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)dls.K);
            }
            Draws.Instanced(dlMesh, 0, mat, dlM, n, null, ShadowCastingMode.On, true);
        }

        // updateFeeders' drawing (fbD, YXZ: peck, turn, 0; z mirrored: x and y turn the other way), the summer birds' brown
        // tint on the white look per instance, the wings' width beating as they fly; no shadows
        void Peck()
        {
            var fb = View.Feeders;
            if (fb == null || fbMesh == null) return;
            fb.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            int n = fb.Shown;
            if (n == 0) return;
            var col = Lin(Feeders.SUMMER);
            for (int i = 0; i < n; i++)
            {
                var A = fb.At[i];
                var q = Quaternion.AngleAxis(-(float)A[4] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)A[3] * Mathf.Rad2Deg, Vector3.right);
                fbM[i] = Matrix4x4.TRS(LandView.ToWorld(A[0], A[1], A[2]), q, new Vector3((float)A[5], 1, 1));
                fbC[i] = col;
            }
            fbProps.Clear(); fbProps.SetVectorArray(ColorId, fbC);
            Draws.Instanced(fbMesh, 0, hareMat, fbM, n, fbProps, ShadowCastingMode.Off, true);
        }

        // step U795: rooks with wings that beat (Core/Corvids)
        bool flocked; Mesh rookMesh; readonly Mesh[] rookWing = new Mesh[4]; readonly Matrix4x4[][] rookM = { new Matrix4x4[SkyBirds.N], new Matrix4x4[SkyBirds.N], new Matrix4x4[SkyBirds.N], new Matrix4x4[SkyBirds.N], new Matrix4x4[SkyBirds.N] }; float rookRise; int rooksSeen = -1;
        Mesh Rook(bool gamma)
        {
            flocked = true; Mesh Of(string name, System.Action<List<double>, List<double>, List<double>, List<int>> make) { var p = new List<double>(); var n = new List<double>(); var c = new List<double>(); var t = new List<int>(); make(p, n, c, t); return BuildingView.Made(name, p, n, c, t, gamma); }
            for (int k = 0; k < 2; k++) { int side = 1 - 2 * k; rookWing[k] = Of("sky_rook_arm", (p, n, c, t) => Corvids.Arm(side, p, n, c, t)); rookWing[k + 2] = Of("sky_rook_hand", (p, n, c, t) => Corvids.Hand(side, p, n, c, t)); } return Of("sky_rook", Corvids.Body);
        }
        void Flocks(SkyBirds birds)
        {
            double t = Time.time; birds.Update(t); if (birds.Hide >= 1) { rooksSeen = -1; return; } var cam = Camera.main; var eye = cam != null ? cam.transform.position : new Vector3(0, 99, 0);
            float want = (float)(Corvids.Level(6.3, eye.y) - 6.3); rookRise = rooksSeen < 0 ? want : Mathf.MoveTowards(rookRise, want, Time.deltaTime * (2 + 2 * Mathf.Abs(want - rookRise))); rooksSeen = 1; int count = 0;
            for (int i = 0; i < SkyBirds.N; i++)
            {
                var A = birds.At[i]; Corvids.Beat(t, i, out double arm, out double hand, out double lift); var at = LandView.ToWorld(A[0], A[1] + rookRise + lift, A[2]); float big = (float)(A[6] * Corvids.Shown((at - eye).magnitude)); if (big < .02f) continue;
                var body = Matrix4x4.TRS(at, Quaternion.AngleAxis(-(float)Corvids.Way(t, i) * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)(A[4] + .26) * Mathf.Rad2Deg, Vector3.forward), Vector3.one * big); rookM[0][count] = body;
                for (int k = 0; k < 2; k++)
                {
                    int s = 1 - 2 * k; Matrix4x4 On(Matrix4x4 m, double[] p, double turn) => m * Matrix4x4.TRS(new Vector3((float)(s * p[0]), (float)p[1], -(float)p[2]), Quaternion.AngleAxis((float)(s * turn) * Mathf.Rad2Deg, Vector3.forward), Vector3.one);
                    var inner = On(body, Corvids.SHOULDER, arm); rookM[1 + k][count] = inner; rookM[3 + k][count] = On(inner, Corvids.WRIST, hand);
                }
                count++;
            }
            if (count == 0) return; Draws.Instanced(rookMesh, 0, mat, rookM[0], count, null, ShadowCastingMode.On, true); for (int k = 0; k < 4; k++) Draws.Instanced(rookWing[k], 0, mat, rookM[1 + k], count, null, ShadowCastingMode.On, true);
        }

        // updateBirds' drawing (dummy, XYZ with no x turn): turned about y and rolled about z (z mirrored: y turns the other way,
        // z stays), the wings' span beating; none drawn once the rain has hidden them; no shadows (they are high up)
        void Soar()
        {
            var birds = View.SkyBirds;
            if (birds == null || skyMesh == null) return;
            if (flocked) { birds.Roost ??= () => Mathf.Clamp01((float)(EveningView.Eve - .35) / .4f); Flocks(birds); return; }
            birds.Update(Time.time);
            if (birds.Hide >= 1) return;
            for (int i = 0; i < SkyBirds.N; i++)
            {
                var A = birds.At[i];
                var q = Quaternion.AngleAxis(-(float)A[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)A[4] * Mathf.Rad2Deg, Vector3.forward);
                skyM[i] = Matrix4x4.TRS(LandView.ToWorld(A[0], A[1], A[2]), q, new Vector3((float)A[5], (float)A[6], (float)A[7]));
            }
            Draws.Instanced(skyMesh, 0, mat, skyM, SkyBirds.N, null, ShadowCastingMode.Off, true);
        }

        // updateMushes' drawing (dummy): turned about y (z mirrored: the other way), sized by how grown; they cast shadows
        void Sprout()
        {
            var mush = View.Mushrooms;
            if (mush == null || mushMesh == null || amaMesh == null) return;
            mush.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            for (int look = 0; look < 2; look++)
            {
                int n = look == 0 ? mush.Shown : mush.ShownAma;
                if (n == 0) continue;
                var At = look == 0 ? mush.At : mush.AmaAt;
                var M = look == 0 ? mushM : amaM;
                for (int i = 0; i < n; i++)
                {
                    var A = At[i];
                    M[i] = Matrix4x4.TRS(LandView.ToWorld(A[0], A[1], A[2]), Quaternion.AngleAxis(-(float)A[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)A[4]);
                }
                Draws.Instanced(look == 0 ? mushMesh : amaMesh, 0, mat, M, n, null, ShadowCastingMode.On, true);
            }
        }

        // updateBees' drawing (dummy): turned about y the way each flies (z mirrored: the other way), scale 1; no shadows
        void Buzz()
        {
            var bees = View.Bees;
            if (bees == null || beeMesh == null) return;
            bees.Update(Time.time);
            int n = bees.Shown;
            if (n == 0) return;
            for (int i = 0; i < n; i++)
            {
                var A = bees.At[i];
                beeM[i] = Matrix4x4.TRS(LandView.ToWorld(A[0], A[1], A[2]), Quaternion.AngleAxis(-(float)A[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one);
            }
            Draws.Instanced(beeMesh, 0, mat, beeM, n, null, ShadowCastingMode.Off, true);
        }

        // updateSnails' drawing (dummy): turned about y (z mirrored: the other way), sized by how far out each is, its length
        // swaying; they cast shadows
        void Creep()
        {
            var snails = View.Snails;
            if (snails == null || snailMesh == null) return;
            snails.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            int n = snails.Shown;
            if (n == 0) return;
            for (int i = 0; i < n; i++)
            {
                var A = snails.At[i];
                snailM[i] = Matrix4x4.TRS(LandView.ToWorld(A[0], A[1], A[2]), Quaternion.AngleAxis(-(float)A[3] * Mathf.Rad2Deg, Vector3.up), new Vector3((float)A[4], (float)A[4], (float)A[5]));
            }
            Draws.Instanced(snailMesh, 0, mat, snailM, n, null, ShadowCastingMode.On, true);
        }

        // updateGrasshop's drawing (dummy, XYZ with no x turn): turned about y and tilted about z as it jumps (z mirrored: y turns
        // the other way, z stays), sized by grsK; no shadows
        void Chirp()
        {
            var grs = View.Grasshoppers;
            if (grs == null || grsMesh == null) return;
            grs.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            int n = grs.Shown;
            if (n == 0) return; float small = View.Land.ArtRevision >= 455 ? .6f : 1;   // step U741: they were as long as a hen
            int near = 0; var clear = View.Land.Alone; for (int k = 0; k < n; k++)
            {
                var A = grs.At[k]; if (clear != null && (A[0] - clear[0]) * (A[0] - clear[0]) + (A[2] - clear[1]) * (A[2] - clear[1]) < clear[2] * clear[2]) continue; int i = near++;      // step U1275: right before a camera so low they were as large as a cat's paw
                var q = Quaternion.AngleAxis(-(float)A[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)A[4] * Mathf.Rad2Deg, Vector3.forward);
                grsM[i] = Matrix4x4.TRS(LandView.ToWorld(A[0], A[1], A[2]), q, Vector3.one * (float)A[5] * small);
            }
            if (near > 0) Draws.Instanced(grsMesh, 0, mat, grsM, near, null, ShadowCastingMode.Off, true);
        }

        // updateDogs' drawing (aniD, YXZ order, no tilt): rotation (0, rot, 0), scale (g, g × (1 - .25 lie), g), the coat DOG_COL[k];
        // tailD at (0, .19, -.13) on the body turned (x, y, 0); z mirrored: the tail's -.13 becomes +.13, both turns change sign
        readonly Matrix4x4[] bowM = new Matrix4x4[Woofing.DOGS]; readonly Vector4[] bowC = new Vector4[Woofing.DOGS]; MaterialPropertyBlock bowProps; static readonly Matrix4x4 BowAt = Matrix4x4.TRS(LandView.ToWorld(0, .186, .151), Quaternion.AngleAxis(14, Vector3.right), Vector3.one * 1.35f);
        void Wag()
        {
            var dogs = View.Dogs;
            if (dogs == null || dogMesh == null) return;
            dogs.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            int n = dogs.Shown, bows = 0;
            if (n == 0) return;
            for (int i = 0; i < n; i++)
            {
                var A = dogs.At[i]; if (View.Wooflife != null && View.Wooflife.Dog == dogs.Col[i]) { dogM[i] = dogTM[i] = Matrix4x4.zero; dogC[i] = Vector4.one; continue; }      // step U1276: the one that plays with the player is there
                double x = A[0], y = A[1], z = A[2]; int own = 8000 + dogs.Col[i]; room?.Of(own, ref x, ref y, ref z, .13, false, A[3], .46 * A[4], .16 * A[4]);      // step U1182: they stood with their hind legs in the bank behind them
                var body = Matrix4x4.TRS(LandView.ToWorld(x, y, z), Quaternion.AngleAxis(-(float)(A[3] + Askew(own)) * Mathf.Rad2Deg, Vector3.up), new Vector3((float)A[4], (float)A[5], (float)A[4]));
                dogM[i] = body;
                dogTM[i] = body * Matrix4x4.TRS(new Vector3(0, .19f, .13f), Quaternion.AngleAxis(-(float)A[6] * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis(-(float)A[7] * Mathf.Rad2Deg, Vector3.up), Vector3.one);
                dogC[i] = Lin(Dogs.COL[dogs.Col[i]]); if (View.Wooflife != null && bows < bowM.Length && dogs.Col[i] < Woofing.DOGS && View.Wooflife.Book.Of[dogs.Col[i]].Shows > 0) { bowM[bows] = body * BowAt; bowC[bows++] = Lin(Herds.WSDYES[dogs.Col[i]]); }      // step U1288: the bow from its show
            }
            dogProps.Clear(); dogProps.SetVectorArray(ColorId, dogC);
            Draws.Instanced(dogMesh, 0, hareMat, dogM, n, dogProps, ShadowCastingMode.On, true);
            if (dogTailMesh != null) Draws.Instanced(dogTailMesh, 0, hareMat, dogTM, n, dogProps, ShadowCastingMode.On, true);
            if (bows > 0 && Found("own_ws_tie", out var bow)) { bowProps ??= new MaterialPropertyBlock(); bowProps.Clear(); bowProps.SetVectorArray(ColorId, bowC); Draws.Instanced(bow, 0, hareMat, bowM, bows, bowProps, ShadowCastingMode.Off, true); }
        }

        // updateFox's drawing (foxD, YXZ: pitch, turn, roll; z mirrored: x and y turn the other way, z stays), 1.35 times the
        // size, casting a shadow; the mouse in its teeth on the fox's matrix at the snout (FOX336.mo)
        static readonly Matrix4x4 MouseAt = Matrix4x4.TRS(LandView.ToWorld(.008, .146, .262), Quaternion.AngleAxis(-1.35f * Mathf.Rad2Deg, Vector3.up), Vector3.one);
        void Pounce()
        {
            var fox = View.Fox;
            if (fox == null || foxMesh == null) return;
            fox.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!fox.Shown) return;
            double x = fox.X, z = fox.Z;
            var at = LandView.ToWorld(x + TerraMath.Wdx(x, z), View.Land.StandY(x, z) + fox.Lift, z + TerraMath.Wdz(x, z));
            var q = Quaternion.AngleAxis(-(float)fox.Rot * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)fox.Pitch * Mathf.Rad2Deg, Vector3.right)
                    * Quaternion.AngleAxis((float)fox.Roll * Mathf.Rad2Deg, Vector3.forward);
            var m = Matrix4x4.TRS(at, q, Vector3.one * (float)fox.Size);
            Draws.One(foxMesh, m, mat, 0, null, 0, null, ShadowCastingMode.On, true);
            if (fox.MouseShown && foxMouseMesh != null) Draws.One(foxMouseMesh, m * MouseAt, mat, 0, null, 0, null, ShadowCastingMode.On, true);
        }

        // a flat round dot in the XY plane, both faces: the moths' murTex point (.28 under the prototype's 32° view is .08 across,
        // the dot in it seven eighths of that)
        static Mesh Dot(float r, int n)
        {
            var v = new Vector3[n + 1]; var tri = new int[n * 6];
            for (int k = 0; k < n; k++) { float a = 2 * Mathf.PI * k / n; v[1 + k] = new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * r, 0); }
            for (int k = 0; k < n; k++)
            {
                int a = 1 + k, b = 1 + (k + 1) % n, o = k * 6;
                tri[o] = 0; tri[o + 1] = b; tri[o + 2] = a;
                tri[o + 3] = 0; tri[o + 4] = a; tri[o + 5] = b;
            }
            var m = new Mesh { name = "Moth" };
            m.vertices = v; m.triangles = tri;
            m.RecalculateBounds();
            return m;
        }

        // updateMoths' drawing: each moth a dot facing the camera, 0xfff6e4 at mothK's opacity, no shadows
        void Circle()
        {
            var moths = View.Moths;
            if (moths == null || mothMat == null) return;
            moths.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            int n = moths.Shown;
            if (n == 0) return;
            if (View.Land.ArtRevision >= 455 && mat != null)      // step U792: with wings, lit by the lantern
            {
                if (mothHalf == null) { var p = new List<double>(); var d = new List<double>(); var q = new List<double>(); var tri = new List<int>(); Moths.Half(p, d, q, tri); mothHalf = BuildingView.Made("moth", p, d, q, tri, QualitySettings.activeColorSpace == ColorSpace.Gamma); }
                float size = Mathf.Clamp01((float)moths.K * 1.1f);
                for (int i = 0; i < n; i++)
                {
                    var A = moths.At[i]; var fly = Matrix4x4.TRS(LandView.ToWorld(A[0], A[1], A[2]), Quaternion.LookRotation(LandView.ToWorld(System.Math.Cos(moths.Way[i]), .12, System.Math.Sin(moths.Way[i]))), Vector3.one * size); float up = (float)moths.Beat[i] * Mathf.Rad2Deg;
                    mothR[i] = fly * Matrix4x4.Rotate(Quaternion.Euler(0, 0, up)); mothL[i] = fly * Matrix4x4.Scale(new Vector3(-1, 1, 1)) * Matrix4x4.Rotate(Quaternion.Euler(0, 0, up));
                }
                Draws.Instanced(mothHalf, 0, mat, mothR, n, null, ShadowCastingMode.Off, false); Draws.Instanced(mothHalf, 0, mat, mothL, n, null, ShadowCastingMode.Off, false); return;
            }
            var cam = Camera.main;
            var face = cam != null ? cam.transform.rotation : Quaternion.identity;
            for (int i = 0; i < n; i++)
            {
                var A = moths.At[i];
                mothM[i] = Matrix4x4.TRS(LandView.ToWorld(A[0], A[1], A[2]), face, Vector3.one);
            }
            var c = Lin(0xfff6e4);
            mothMat.SetVector(ColorId, new Vector4(c.r, c.g, c.b, (float)moths.K));
            Draws.Instanced(mothMesh, 0, mothMat, mothM, n, null, ShadowCastingMode.Off, false);
        }

        // updateHogs' drawing (dummy, XYZ): nodding about x, turned about y (z mirrored: both turn the other way), scaled; the
        // apple on the back of a hedgehog from an orchard, at the same turn and size, .115 × size higher
        void Trundle()
        {
            var hogs = View.Hogs;
            if (hogs == null || hogMesh == null) return;
            hogs.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            int n = hogs.Shown, na = 0;
            if (n == 0) return;
            for (int i = 0; i < n; i++)
            {
                var A = hogs.At[i];
                var q = Quaternion.AngleAxis(-(float)A[3] * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis(-(float)A[4] * Mathf.Rad2Deg, Vector3.up);
                var s = Vector3.one * (float)A[5];
                hogM[i] = Matrix4x4.TRS(LandView.ToWorld(A[0], A[1], A[2]), q, s);
                if (hogs.List[i].Apple) hogAM[na++] = Matrix4x4.TRS(LandView.ToWorld(A[0], A[6], A[2]), q, s);
            }
            Draws.Instanced(hogMesh, 0, mat, hogM, n, null, ShadowCastingMode.On, true);
            if (na > 0 && hogAppleMesh != null) Draws.Instanced(hogAppleMesh, 0, mat, hogAM, na, null, ShadowCastingMode.On, true);
        }

        // updateBats' drawing (dummy, XYZ with no x turn): turned about y and banked about z (z mirrored: y turns the other way,
        // z stays), scale (K × wings, K, K)
        void Flutter()
        {
            var bats = View.Bats;
            if (bats == null || batMesh == null) return;
            bats.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            int n = bats.Shown;
            if (n == 0) return;
            float s = (float)bats.K;
            for (int i = 0; i < n; i++)
            {
                var A = bats.At[i];
                var q = Quaternion.AngleAxis(-(float)A[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)A[4] * Mathf.Rad2Deg, Vector3.forward);
                batM[i] = Matrix4x4.TRS(LandView.ToWorld(A[0], A[1], A[2]), q, new Vector3(s * (float)A[5], s, s));
            }
            Draws.Instanced(batMesh, 0, mat, batM, n, null, ShadowCastingMode.Off, true);
        }

        // step U1168: an owl in the air: the body that lies, its two wings turned about the shoulder, the shining eyes in its face
        void Winged(Matrix4x4 at, double wing, double reach)
        {
            if (!Found("own_owl_fly", out var body) || !Found("own_owl_wing", out var spread)) return;
            Draws.One(body, at, mat, 0, null, 0, null, ShadowCastingMode.On, true); double[] o = Herds.OWLWING, h = Herds.OWLHEAD;
            for (int k = 1; k >= -1; k -= 2) Draws.One(spread, at * Matrix4x4.Scale(new Vector3(k, 1, 1)) * Matrix4x4.TRS(new Vector3((float)o[0], (float)o[1], -(float)o[2]), Quaternion.AngleAxis((float)wing * Mathf.Rad2Deg, Vector3.forward) * Quaternion.AngleAxis(((float)reach - 1) * 110, Vector3.up), new Vector3((float)reach, 1, 1)), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            if (owlEyeMesh != null) Draws.One(owlEyeMesh, at * Matrix4x4.Translate(new Vector3((float)h[0], (float)h[1], -(float)h[2])), eyeMat, 0, null, 0, null, ShadowCastingMode.Off, false);
        }

        // updateOwl's drawing: owlD in YXZ order (look about y, then pitch about x), the body 1.3 times the size and its wings'
        // beat in scale x while it flies, casting a shadow; the eyes on the same place, unlit
        void Hoot()
        {
            var owl = View.Owl;
            if (owl == null || owlMesh == null) return;
            owl.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!owl.Shown) return;
            var at = LandView.ToWorld(owl.X, owl.Y, owl.Z);
            var q = Quaternion.AngleAxis(-(float)owl.Look * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)owl.Pitch * Mathf.Rad2Deg, Vector3.right);
            float s = (float)Owl.SCALE;
            if (owl.St == "fly" && Found("own_owl_fly", out var _)) { Winged(Matrix4x4.TRS(at, Quaternion.AngleAxis(-(float)owl.Look * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)owl.Tilt * Mathf.Rad2Deg, Vector3.right), Vector3.one * s), owl.Wing, owl.Reach); return; }
            Draws.One(owlMesh, Matrix4x4.TRS(at, q, new Vector3((float)owl.Sx, s, s)), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            if (owlEyeMesh != null) Draws.One(owlEyeMesh, Matrix4x4.TRS(at, q, Vector3.one * s), eyeMat, 0, null, 0, null, ShadowCastingMode.Off, false);
        }

        // updateStorks' drawing (dummy, XYZ with no x turn): the standing ones turned about y, the flying ones turned about y and
        // banked about z (z mirrored: y turns the other way, z stays), the wings' width in scale x
        void Nest()
        {
            var storks = View.Storks;
            if (storks == null || storkMesh == null) return;
            storks.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            for (int i = 0; i < storks.NStand; i++)
            {
                var S = storks.Stand[i];
                storkM[i] = Matrix4x4.TRS(LandView.ToWorld(S[0], S[1], S[2]), Quaternion.AngleAxis(-(float)S[3] * Mathf.Rad2Deg, Vector3.up), Vector3.one);
            }
            for (int i = 0; i < storks.NFly; i++)
            {
                var F = storks.Fly[i];
                var q = Quaternion.AngleAxis(-(float)F[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)F[4] * Mathf.Rad2Deg, Vector3.forward);
                storkFM[i] = Matrix4x4.TRS(LandView.ToWorld(F[0], F[1], F[2]), q, new Vector3((float)F[5], 1, 1));
            }
            if (storks.NStand > 0) Draws.Instanced(storkMesh, 0, mat, storkM, storks.NStand, null, ShadowCastingMode.On, true);
            if (storks.NFly > 0 && storkFlyMesh != null) Draws.Instanced(storkFlyMesh, 0, mat, storkFM, storks.NFly, null, ShadowCastingMode.On, true);
        }

        // updateFrogs' drawing: each frog turned about y (z mirrored: the other way), scaled (x, y, z) as its throat puffs; no shadows
        void Leap()
        {
            var frogs = View.Frogs;
            if (frogs == null || frogMesh == null) return;
            frogs.Update(Mathf.Min(Time.deltaTime, .1f), Time.time, Waterwheel.WaterY(Time.time));
            int n = frogs.Shown;
            for (int i = 0; i < n; i++)
            {
                var A = frogs.At[i];
                frogM[i] = Matrix4x4.TRS(LandView.ToWorld(A[0], A[1], A[2]), Quaternion.AngleAxis(-(float)A[3] * Mathf.Rad2Deg, Vector3.up), new Vector3((float)A[4], (float)A[5], (float)A[6]));
            }
            if (n > 0) Draws.Instanced(frogMesh, 0, mat, frogM, n, null, ShadowCastingMode.Off, true);
        }

        // updateLilies' drawing: each pad turned about y (z mirrored: the other way), scaled by its size, on the water's height
        void Float()
        {
            var lilies = View.Lilies;
            if (lilies == null || lilyMesh == null) return;
            lilies.Update(Mathf.Min(Time.deltaTime, .1f));
            int n = lilies.List.Count;
            if (n == 0) return;
            double t = Time.time, wy = Waterwheel.WaterY(t);
            for (int i = 0; i < n; i++)
            {
                lilies.Pose(i, t, wy, out double x, out double y, out double z, out double rot);
                lilyM[i] = Matrix4x4.TRS(LandView.ToWorld(x, y, z), Quaternion.AngleAxis(-(float)rot * Mathf.Rad2Deg, Vector3.up), Vector3.one * (float)lilies.List[i].S);
            }
            Draws.Instanced(lilyMesh, 0, mat, lilyM, n, null, ShadowCastingMode.Off, true);
        }

        // step U1288: how high a bird goes that would fly through the place where the player is at something: over the heads
        double Overfly(double x, double y, double z)
        {
            var kept = View.Land.Kept; if (kept == null) return y; double a = x - kept[0], b = z - kept[1], far = kept[2] + 1.8 - System.Math.Sqrt(a * a + b * b); if (far <= 0) return y; double k = System.Math.Min(1, far / 1.8), over = View.Land.StandY(kept[0], kept[1]) + 2.3; return y >= over ? y : y + (over - y) * k * k * (3 - 2 * k);
        }

        // updateGulls' drawing: guD in YXZ order (z mirrored: the turn and the pitch change sign, the bank stays), scale guK × 1.15,
        // the wings x scaled as they beat; both cast shadows
        void Wheel()
        {
            var gulls = View.Gulls;
            if (gulls == null || guMesh == null) return;
            gulls.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            int n = gulls.Shown;
            if (n == 0) return;
            float s = (float)gulls.Size;
            for (int i = 0; i < n; i++)
            {
                var A = gulls.At[i];
                var at = LandView.ToWorld(A[0], Overfly(A[0], A[1], A[2]), A[2]);
                var q = Quaternion.AngleAxis(-(float)A[4] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)A[3] * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis((float)A[5] * Mathf.Rad2Deg, Vector3.forward);
                guM[i] = Matrix4x4.TRS(at, q, Vector3.one * s);
                guWM[i] = Matrix4x4.TRS(at, q, new Vector3(s * (float)A[6], s, s));
            }
            Draws.Instanced(guMesh, 0, mat, guM, n, null, ShadowCastingMode.On, true);
            if (guWingMesh != null) Draws.Instanced(guWingMesh, 0, mat, guWM, n, null, ShadowCastingMode.On, true);
        }

        // updateWoodpecker's drawing: wpD in YXZ order (rot about y, then pitch about x), scale 1.5; the wings (x scaled as they beat)
        void Drum()
        {
            var wp = View.Woodpecker;
            if (wp == null || wpMesh == null) return;
            wp.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!wp.Shown) return;
            var at = LandView.ToWorld(wp.X, wp.Y, wp.Z);
            var q = Quaternion.AngleAxis(-(float)wp.Rot * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)wp.Pitch * Mathf.Rad2Deg, Vector3.right);
            float s = (float)Woodpecker.SCALE;
            Draws.One(wpMesh, Matrix4x4.TRS(at, q, Vector3.one * s), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            if (wp.Fly && wpWingMesh != null)
                Draws.One(wpWingMesh, Matrix4x4.TRS(at, q, new Vector3((float)Woodpecker.Wings(Time.time), s, s)), mat, 0, null, 0, null, ShadowCastingMode.On, true);
        }

        // updateDragonflies' drawing: dfD turned about y alone (z mirrored: it turns the other way), scale max(.001, g) × 1.6, each
        // body in its colour; the wings on the same place, x scaled as they flicker; no shadows
        void Flit()
        {
            var dfs = View.Dragonflies;
            if (dfs == null || dfMesh == null) return;
            dfs.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            int n = dfs.Shown;
            if (n == 0) return;
            for (int i = 0; i < n; i++)
            {
                var A = dfs.At[i];
                var at = LandView.ToWorld(A[0], A[1], A[2]);
                var q = Quaternion.AngleAxis(-(float)A[3] * Mathf.Rad2Deg, Vector3.up);
                float s = (float)A[4];
                dfM[i] = Matrix4x4.TRS(at, q, Vector3.one * s);
                dfWM[i] = Matrix4x4.TRS(at, q, new Vector3(s * (float)A[5], s, s));
                dfC[i] = Lin(Dragonflies.COL[dfs.Col[i]]);
            }
            dfProps.Clear(); dfProps.SetVectorArray(ColorId, dfC);
            Draws.Instanced(dfMesh, 0, hareMat, dfM, n, dfProps, ShadowCastingMode.Off, true);
            if (dfWingMesh != null && dfWingMat != null) Draws.Instanced(dfWingMesh, 0, dfWingMat, dfWM, n, null, ShadowCastingMode.Off, false);
        }

        // updateHeron's drawing: hrD in YXZ order (rot about y, then pitch about x), scale 1.4; the wings (x scaled as they beat)
        void Wade()
        {
            var heron = View.Heron;
            if (heron == null || heronMesh == null) return;
            heron.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            if (!heron.Shown) return;
            heron.Pose(out double x, out double y, out double z);
            var at = LandView.ToWorld(x, y, z);
            var q = Quaternion.AngleAxis(-(float)heron.Rot * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)heron.Pitch * Mathf.Rad2Deg, Vector3.right);
            float s = (float)heron.Grown;
            Draws.One(heronMesh, Matrix4x4.TRS(at, q, Vector3.one * s), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            if (heron.Fly && heronWingMesh != null)
                Draws.One(heronWingMesh, Matrix4x4.TRS(at, q, new Vector3((float)(Heron.Wings(Time.time) / Heron.SCALE) * s, s, s)), mat, 0, null, 0, null, ShadowCastingMode.On, true);
        }

        // updateSwallows' drawing: swD (YXZ, no x turn) turned about y, banked about z (z mirrored: y turns the other way, z
        // stays), scale (swK × 1.3 × wings, swK × 1.3, swK × 1.3), no shadows
        void Swoop()
        {
            var sws = View.Swallows;
            if (sws == null || swMesh == null) return;
            sws.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            float s = (float)sws.Size;
            for (int i = 0; i < sws.Shown; i++)
            {
                var A = sws.At[i];
                var q = Quaternion.AngleAxis(-(float)A[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)sws.Climb[i] * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis((float)A[4] * Mathf.Rad2Deg, Vector3.forward);
                swM[i] = Matrix4x4.TRS(LandView.ToWorld(A[0], Overfly(A[0], A[1], A[2]), A[2]), q, new Vector3(s * (float)A[5], s, s));
            }
            if (sws.Shown > 0) Draws.Instanced(swMesh, 0, mat, swM, sws.Shown, null, ShadowCastingMode.Off, true);
        }

        // updateSquirrels' drawing: sqD in YXZ order (rot about y, then pitch about x), scale max(.001, g) × 1.6
        void Scamper()
        {
            var sqs = View.Squirrels;
            if (sqs == null || sqMesh == null) return;
            sqs.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            int n = 0;
            foreach (var o in sqs.List)
            {
                if (!o.On || n >= Squirrels.N) continue;
                Squirrels.Pose(o, out double x, out double y, out double z);
                var q = Quaternion.AngleAxis(-(float)o.Rot * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)o.Pitch * Mathf.Rad2Deg, Vector3.right);
                sqM[n++] = Matrix4x4.TRS(LandView.ToWorld(x, y, z), q, Vector3.one * (float)Squirrels.Size(o));
            }
            if (n > 0) Draws.Instanced(sqMesh, 0, mat, sqM, n, null, ShadowCastingMode.Off, true);
        }

        // updatePigeons' drawing: rotation (0, b, g) in XYZ order (z mirrored: y turns the other way, z stays), scale (wings, 1, 1)
        void Coo()
        {
            var doves = View.Pigeons;
            if (doves == null || doveMesh == null) return;
            doves.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            for (int i = 0; i < doves.Shown; i++)
            {
                var A = doves.At[i];
                var q = Quaternion.AngleAxis(-(float)A[3] * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)A[4] * Mathf.Rad2Deg, Vector3.forward);
                doveM[i] = Matrix4x4.TRS(LandView.ToWorld(A[0], A[1], A[2]), q, new Vector3((float)A[5], 1, 1));
            }
            if (doves.Shown > 0) Draws.Instanced(doveMesh, 0, mat, doveM, doves.Shown, null, ShadowCastingMode.Off, true);
        }

        // updateDucks' drawing: rotation (rock, rot, 0) in XYZ order; the ducks not out are not drawn (the prototype shrinks them)
        void Quack()
        {
            var ducks = View.Ducks;
            if (ducks == null || duckMesh == null) return;
            ducks.Update(Mathf.Min(Time.deltaTime, .1f));
            int n = 0;
            var dab = View.DuckDabble;
            for (int k = 0; k < ducks.List.Count; k++)
            {
                var d = ducks.List[k];
                if (!d.Ok || dab != null && dab.Taken(k)) continue;   // the up-ending duck is drawn by Dabble
                Ducks.Pose(d, Time.time, out double x, out double y, out double z, out double rock);
                var q = Quaternion.AngleAxis(-(float)rock * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis(-(float)d.Rot * Mathf.Rad2Deg, Vector3.up);
                double dip = View.DuckFeeder != null ? View.DuckFeeder.Dip(k) : 0; if (dip > 0) q = Quaternion.AngleAxis(-(float)d.Rot * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)dip * Mathf.Rad2Deg, Vector3.right);   // eats a crumb (step U588)
                duckM[n++] = Matrix4x4.TRS(LandView.ToWorld(x, y, z), q, Vector3.one);
            }
            if (n > 0) Draws.Instanced(duckMesh, 0, mat, duckM, n, null, ShadowCastingMode.On, true);
        }

        // updateSheep's drawing (aniD, YXZ order): rotation y rot, then x tl, scale max(.01, grow)
        void Bleat()
        {
            var flock = View.Flock;
            if (flock == null || sheepMesh == null) return;
            flock.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            int n = 0, bare = 0, own = 3000; if (shearing == null) foreach (var s in View.Scenes) if (s is SheepShearing sh) shearing = sh; sceneMesh.TryGetValue("rs_sh_sheep", out var shorn);
            foreach (var h in flock.List)
            {
                own++; if (h.B == null || !h.Ok) continue;
                flock.Pose(h, out double x, out double y, out double z); room?.Of(own, ref x, ref y, ref z, .06 + .13 * Flock.Size(h), shearing?.Ewe == h, h.Rot, .46 * Flock.Size(h), .26 * Flock.Size(h));
                var q = Quaternion.AngleAxis(-(float)(h.Rot + Askew(own)) * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)h.Tl * Mathf.Rad2Deg, Vector3.right);
                var at = Matrix4x4.TRS(LandView.ToWorld(x, y, z), q, Vector3.one * (float)Flock.Size(h));
                if (h.Shorn > 0 && shorn != null) shornM[bare++] = at; else sheepM[n++] = at;   // without its wool (step U655)
            }
            if (n > 0) Draws.Instanced(sheepMesh, 0, mat, sheepM, n, null, ShadowCastingMode.On, true);
            if (bare > 0) Draws.Instanced(shorn, 0, mat, shornM, bare, null, ShadowCastingMode.On, true);
        }

        // updateCats' drawing (aniD, YXZ order, no tilt): rotation (0, rot, 0) (step U523: while hunting the butterfly (ht, rot + ht[5], 0), its height times ht[2]), scale max(.01, grow) × 1.25, the coat h.col; tailD at (0, .075, -.11) on the
        // body turned (x, y, 0); z mirrored: the tail's -.11 becomes +.11, both turns change sign
        double[] throatAt;
        void Purr()
        {
            var cats = View.Cats;
            if (cats == null || catMesh == null) return;
            cats.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            int n = 0, own = 5000, worn = 0; var friends = View.Pusslife?.Book;
            foreach (var h in cats.List)
            {
                if (h.B == null || !h.Ok || View.Pusslife != null && View.Pusslife.Cat == h.Col) continue;      // step U1275: the one that is stroked sits on its mat
                cats.Pose(h, out double x, out double y, out double z); own++; if (h.Ht == null) room?.Of(own, ref x, ref y, ref z, .11, false, h.Rot, .34, .15);   // step U890
                var ht = h.Ht; float sz = (float)Cats.Size(h);
                var body = ht == null ? Matrix4x4.TRS(LandView.ToWorld(x, y, z), Quaternion.AngleAxis(-(float)(h.Rot + Askew(own)) * Mathf.Rad2Deg, Vector3.up), Vector3.one * sz)
                    : Matrix4x4.TRS(LandView.ToWorld(x, y, z), Quaternion.AngleAxis(-(float)(h.Rot + ht[5]) * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)ht[1] * Mathf.Rad2Deg, Vector3.right), new Vector3(sz, sz * (float)ht[2], sz));
                Cats.Tail(h, Time.time, out double rx, out double ry);
                catM[n] = body;
                catTM[n] = body * Matrix4x4.TRS(new Vector3(0, .075f, .11f), Quaternion.AngleAxis(-(float)rx * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis(-(float)ry * Mathf.Rad2Deg, Vector3.up), Vector3.one);
                catC[n++] = Lin(Cats.COL[h.Col]);
                // step U1275: the collar that the player has given it, and what hangs on it
                if (friends == null || friends.Of[h.Col].Dye < 0) continue; var f = friends.Of[h.Col]; ringM[worn] = body; ringC[worn++] = Lin(Catbook.DYE[f.Dye]); if (Camera.main == null || (Camera.main.transform.position - LandView.ToWorld(x, y, z)).sqrMagnitude > 144 || !Found("own_ps_charm" + f.Charm, out var charm)) continue;
                throatAt ??= Herds.Pussthroat(0); charmM[0] = body * Matrix4x4.Translate(new Vector3(0, (float)throatAt[1] - .002f, -(float)throatAt[2] - .004f)); charmC[0] = f.Charm is 1 or 3 ? ringC[worn - 1] : Vector4.one; charmProps ??= new MaterialPropertyBlock(); charmProps.Clear(); charmProps.SetVectorArray(ColorId, charmC); Draws.Instanced(charm, 0, hareMat, charmM, 1, charmProps, ShadowCastingMode.Off, true);
            }
            if (worn > 0 && Found("own_ps_ring", out var ring)) { ringProps ??= new MaterialPropertyBlock(); ringProps.Clear(); ringProps.SetVectorArray(ColorId, ringC); Draws.Instanced(ring, 0, hareMat, ringM, worn, ringProps, ShadowCastingMode.Off, true); }
            if (n == 0) return;
            catProps.Clear(); catProps.SetVectorArray(ColorId, catC);
            Draws.Instanced(catMesh, 0, hareMat, catM, n, catProps, ShadowCastingMode.On, true);
            if (catTailMesh != null) Draws.Instanced(catTailMesh, 0, hareMat, catTM, n, catProps, ShadowCastingMode.On, true);
        }

        // updateDeer's drawing (aniD, YXZ order): rotation y rot, then x tl, scale max(.01, grow) × .85; the antlers on the first deer
        void Graze()
        {
            var herd = View.DeerHerd;
            if (herd == null || deerMesh == null) return;
            herd.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            int n = 0;
            for (int k = 0; k < herd.List.Count; k++)
            {
                var h = herd.List[k];
                if (!h.Ok) continue;
                herd.Pose(h, out double x, out double y, out double z);
                var q = Quaternion.AngleAxis(-(float)h.Rot * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(-(float)h.Tl * Mathf.Rad2Deg, Vector3.right);
                deerM[n] = Matrix4x4.TRS(LandView.ToWorld(x, y, z), q, Vector3.one * (float)DeerHerd.Size(h));
                if (k == 0) antlerM[0] = deerM[n];
                n++;
            }
            if (n == 0) return;
            Draws.Instanced(deerMesh, 0, mat, deerM, n, null, ShadowCastingMode.On, true);
            if (herd.Antlers && antlerMesh != null) Draws.Instanced(antlerMesh, 0, mat, antlerM, 1, null, ShadowCastingMode.On, true);
        }

        // updateHares' drawing: rotation (tilt, rot, 0) in XYZ order, scale grow × 1.3, in this season's coat
        void Hop()
        {
            var hares = View.Hares;
            if (hares == null || hareMesh == null) return;
            hares.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            int n = 0;
            foreach (var h in hares.List)
            {
                if (!h.Ok) continue;
                hares.Pose(h, out double x, out double y, out double z);
                var q = Quaternion.AngleAxis(-(float)h.Tilt * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis(-(float)h.Rot * Mathf.Rad2Deg, Vector3.up);
                hareC[n] = Color.Lerp(Lin(Hares.SUMMER), hareWhite, (float)h.White); hareM[n++] = Matrix4x4.TRS(LandView.ToWorld(x, y, z), q, Vector3.one * (float)(h.Grow * 1.3));
            }
            if (n == 0) return;
            hareProps.Clear(); hareProps.SetVectorArray(ColorId, hareC);
            Draws.Instanced(hareMesh, 0, hareMat, hareM, n, hareProps, ShadowCastingMode.On, true);
        }

        static Quaternion Turn(double pitch, double rot) =>
            Quaternion.AngleAxis(-(float)pitch * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis(-(float)rot * Mathf.Rad2Deg, Vector3.up);

        // updateTurkey144's drawing, with z mirrored (translations' z and rotation.x change sign, rotation.z stays):
        // body: rotation (.6 pitch, rot, 0), scale (1.3 puff, 1.3 puff, 1.3); on the body at scale 1.3, the fan at
        // (0, .17, -.11) × rotX(tilt) × scale(wide, tall, 1), each wing at (±x, y, 0) × rotZ(±turn) × rotX(tilt) × scale(1, long, 1)
        void Strut()
        {
            var tks = View.Turkeys;
            if (tks == null || tkMesh == null || Rig == null) return;
            tks.Update(Mathf.Min(Time.deltaTime, .1f), Time.time, EveningView.Eve, Rig.tx, Rig.tz, Rig.dist, View.Roosters != null ? View.Roosters.CrowN : 0);
            int n = 0, wn = 0;
            foreach (var h in tks.List)
            {
                if (h.B == null || !h.Ok) continue;
                tks.Pose(h, out double x, out double y, out double z); room?.Of(2000 + n, ref x, ref y, ref z, .13, false, h.Rot, .36, .22);
                var at = LandView.ToWorld(x, y, z); var q = Turn(h.Pitch * .6, h.Rot + Askew(2000 + n));
                float s = (float)Turkeys.SCALE, p = (float)h.Puff;
                tkM[n] = Matrix4x4.TRS(at, q, new Vector3(s * p, s * p, s));
                var b = Matrix4x4.TRS(at, q, Vector3.one * s);
                tkFanM[n++] = b * Matrix4x4.TRS(new Vector3(0, .17f, .11f), Quaternion.AngleAxis(-(float)Turkeys.FanTilt(h.Fan) * Mathf.Rad2Deg, Vector3.right),
                                                new Vector3((float)Turkeys.FanWide(h.Fan), (float)Turkeys.FanTall(h.Fan), 1));
                for (int sg = 1; sg >= -1; sg -= 2)
                {
                    var wq = Quaternion.AngleAxis(sg * (float)Turkeys.WingTurn(h.Wd) * Mathf.Rad2Deg, Vector3.forward) * Quaternion.AngleAxis(-(float)Turkeys.WingTilt(h.Wd) * Mathf.Rad2Deg, Vector3.right);
                    tkWingM[wn++] = b * Matrix4x4.TRS(new Vector3(sg * (float)Turkeys.WingX(h.Wd), (float)Turkeys.WingY(h.Wd), 0), wq, new Vector3(1, (float)Turkeys.WingLong(h.Wd), 1));
                }
            }
            if (n == 0) return;
            Draws.Instanced(tkMesh, 0, mat, tkM, n, null, ShadowCastingMode.Off, true);
            if (tkFanMesh != null) Draws.Instanced(tkFanMesh, 0, mat, tkFanM, n, null, ShadowCastingMode.Off, true);
            if (tkWingMesh != null) Draws.Instanced(tkWingMesh, 0, mat, tkWingM, wn, null, ShadowCastingMode.Off, true);
        }

        // updateRooster102's drawing: rotation (.6 pitch, rot, 0), scale 1.15; each wing = body × (±.08, .165, -.005) × rotZ(±wing)
        void Roost()
        {
            var roos = View.Roosters;
            if (roos == null || roMesh == null || Rig == null) return;
            roos.Update(Mathf.Min(Time.deltaTime, .1f), Time.time, EveningView.Eve, Rig.tx, Rig.tz, Rig.dist);
            int r = 0, wn = 0;
            for (int k = 0; k < roos.List.Count; k++)
            {
                var h = roos.List[k];
                if (h.B == null || !h.Ok || roos.Fighting != null && roos.Fighting(k)) continue;
                roos.Pose(h, out double x, out double y, out double z); room?.Of(1000 + k, ref x, ref y, ref z, .1, false, h.Rot, .40, .16);
                var q = Quaternion.AngleAxis(-(float)(h.Pitch * .6) * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis(-(float)(h.Rot + Askew(1000 + k)) * Mathf.Rad2Deg, Vector3.up);
                var body = Matrix4x4.TRS(LandView.ToWorld(x, y, z), q, Vector3.one * (float)Roosters.SCALE);
                roM[r++] = body;
                for (int sg = 1; sg >= -1; sg -= 2)   // z mirrored: the hinge's -.005 becomes +.005; rotation.z stays
                    wingM[wn++] = body * Matrix4x4.TRS(new Vector3(sg * .08f, .165f, .005f), Quaternion.AngleAxis(sg * (float)h.Wing * Mathf.Rad2Deg, Vector3.forward), Vector3.one);
            }
            if (r == 0) return;
            Draws.Instanced(roMesh, 0, mat, roM, r, null, ShadowCastingMode.Off, true);
            if (wingMesh != null) Draws.Instanced(wingMesh, 0, mat, wingM, wn, null, ShadowCastingMode.Off, true);
        }
    }
}
