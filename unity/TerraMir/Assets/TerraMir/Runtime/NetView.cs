// Draws the butterfly nets of step U106 (Core/Nets) as the prototype's updateNets: the net in each playing child's hand
// (netM from netmesh.bytes, tipped by how far it is swung), and the butterfly it chases (nbM: two wing triangles, both
// sides, unlit, in the colour of the order it is drawn in), its wings beating. The net's swing eases here each frame.
// Step U107: updateJRope's jump rope too (jrM: four at most, no shadow), turning about the line through the hands.
// Step U109: updateHoop129's hoop (hpM: three at most, standing on the ground where it rolls, turning as it rolls) and the
// stick from the child's right hand to its back (hpStk, no shadow).
// Step U110: updateTop165's spinning tops (tpM: two at most), moved here by Core/Tops after the children are posed, drawn
// from the tip: turned YXZ (lean, precession) and then about its own axis.
// Step U111: updatePlane131's paper planes (plM: two at most, YXZ by pitch, yaw and roll), white, pale blue or cream by
// the order they are drawn in.
// Step U112: updateBall136's balls (mjM: two games at most) where Core/Kids' ball games have them, rolling.
// Step U113: updateTag137's red cap (tgCap: two games at most, no shadow) on the head of whoever is «it» at tag.
// Step U114: updateBlind145's blindfold (jmBand, both sides: exported twice over; no shadow) on «it» at blind man's buff.
// Step U118: updatePapers' paper boats (paperM, no shadow), moved here by Core/PaperBoats after the children are posed.
// Step U119: updateSack207's sacks (skSack, six at most, the body's matrix: YXZ by lean and turn, .6 of its size) and the
// chalk lines at both ends of each race's track (skLine, a box stretched across the lanes); no shadows.
// Step U121: updateRez248's elastic (rezM: four pieces, each a thin box from one point to the next, no shadow).
// Step U122: updateKar250's arm bars between the children in the ring (karLink, four at most, placed as the elastic) and the
// birthday child's paper crown (karCrown, both sides: exported twice over); no shadows.
// Step U123: updateRuc252's arms (rucLink, eight at most: the arm bar's box at .9 of its width, the same colour).
// Step U124: updateGus256's flapping and waving arms (gusLink, ten at most: the arm bar's box at .8 of its width).
// Step U125: updateTel259's cupped hand and raised arms (telArm, four at most, as gusLink).
// Step U126: updateSht260's arms (shtArm, four at most, as gusLink) and the ball (shtBall: blue with a yellow band, spun by
// time about x and y, XYZ).
// Step U127: updateCep263's joined hands (cepArm, eight at most, as gusLink).
// Step U128: updateUdo266's rope (udoRope: a thin box from the leader's hand to the bag) and bag (udoBag, turned with the rope
// and by time, at the game's size).
// Step U129: updateKosh268's ring arms (koshLink, ten at most, as gusLink: two pieces a gate, arched when lifted).
// Step U130: updateLap271's ball (lapBall), bat (lapBat: the handle and the blade, from the hand along its way) and the two
// lines on the grass (lapLine, turned with the field and as long as it is wide).
// Step U131: updateGrl273's pairs' hands (grlLink, eight at most, as gusLink).
// Step U133: updateDodge239's balls (vybBall: red with a white band, at the smallest child's size, spun by time about x, YXZ
// after the game's axis), two at most.
// Step U135: updateHut328's huts (hutStk: a stick from its foot leaning to the top, set up from the way up and stretched
// to its length; hutLf: leafy tufts turned about y and tipped .75; hutFl: the flag turned to the camera), sizes as Kids sets.
// Step U136: updateLsh331's hobby horses (lshStk: the stick from the ground behind to the head, at the child's place and turn;
// lshHd: the carved head, 1.4 times about its neck, in the child's coat colour over its own colours: Shaders/SmoothTint).
// Step U138: updateSplash225's drops (brzDrop: white, unlit, stretched up by how fast they rise or fall; no shadow).
// Step U139: updateTadp206's jars (tdpJar see-through .42, its rim, the water in it .6 and as high as Kids says: Shaders/
// SeeThrough), the tadpoles (tdpTad, unlit vertex colours: Shaders/Flame) and the poured drops (tdpDrop, unlit pale blue).
// Step U140: updateCastle141's sand castles (zcBase, zcKeep, zcTow casting shadows, zcFlag; turned toward the water, as high
// as Kids says) and the red buckets beside the children (zcBuck).
// Step U141: updateStones's flat stones (stone: grey, spinning as they hop, 1.3 as big; no shadow).
// Step U142: updateKites's kites (kite: its colour times the white sail and the brown sticks: Shaders/SmoothTint; the three.js
// matrix Kids works out, mirrored in z), the tails' bows (kitetail, coloured and white by turns) and the strings (LineSegments
// in Shaders/Blob, .75 opaque).
// Step U143: updateChiz228's pegs (czPeg, casting shadows; turned YXZ: about y, then spun about z), the rings drawn round
// them (czRing) and the batters' sticks (czStk, hanging from the hand, swung about x).
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class NetView : MonoBehaviour
    {
        public LandView View;

        Mesh net, wings, rope, hoop, stick, top, plane, ball, cap, band, boat, sack, chalk, elastic, arm, crown, shtBall, udoRope, udoBag, lapBall, lapBat, lapLine, vybBall, hutStk, hutLf, hutFl, lshStk, lshHd, brzDrop, tdpJar, tdpRim, tdpWat, tdpTad, tdpDrop, zcBase, zcKeep, zcTow, zcFlag, zcBuck, stone, kite, kiteTail, kiteLine, czPeg, czStk, czRing;
        Material kiteMat, kiteLineMat, mat, wingMat, planeMat, lshMat, dropMat, jarMat, watMat, tadMat, tdpDropMat;
        readonly Matrix4x4[] netM = new Matrix4x4[Nets.MAX], flyM = new Matrix4x4[Nets.MAX], ropeM = new Matrix4x4[4], hoopM = new Matrix4x4[Kids.HP_N], stickM = new Matrix4x4[Kids.HP_N], topM = new Matrix4x4[Tops.TP_N], planeM = new Matrix4x4[Kids.PL_N], ballM = new Matrix4x4[Kids.MJ_N], capM = new Matrix4x4[Kids.TG_N], bandM = new Matrix4x4[Kids.JM_N], boatM = new Matrix4x4[PaperBoats.MAX], sackM = new Matrix4x4[Kids.SK_N], chalkM = new Matrix4x4[Kids.SK_N], elasticM = new Matrix4x4[4], armM = new Matrix4x4[Kids.KAR_LINKS], crownM = new Matrix4x4[1], rucM = new Matrix4x4[Kids.RUC_LINKS], gusM = new Matrix4x4[Kids.GUS_LINKS], telM = new Matrix4x4[Kids.TEL_LINKS], shtM = new Matrix4x4[Kids.SHT_LINKS], shtBallM = new Matrix4x4[1], cepM = new Matrix4x4[Kids.CEP_LINKS], udoRopeM = new Matrix4x4[1], udoBagM = new Matrix4x4[1], koshM = new Matrix4x4[Kids.KOSH_LINKS], lapBallM = new Matrix4x4[1], lapBatM = new Matrix4x4[1], lapLineM = new Matrix4x4[2], grlM = new Matrix4x4[Kids.GRL_LINKS], vybM = new Matrix4x4[Kids.VYB_N], hutSM = new Matrix4x4[Kids.HUT_N * 11], hutLM = new Matrix4x4[Kids.HUT_N * 8], hutFM = new Matrix4x4[Kids.HUT_N], lshSM = new Matrix4x4[Kids.LSH_N], lshHM = new Matrix4x4[Kids.LSH_N], brzM = new Matrix4x4[Kids.BRZ_DROPS], jarM = new Matrix4x4[Kids.TDP_N], watM = new Matrix4x4[Kids.TDP_N], tadM = new Matrix4x4[Kids.TDP_N * 8], tdpDropM = new Matrix4x4[Kids.TDP_DROPS], zcBaseM = new Matrix4x4[Kids.ZC_N], zcKeepM = new Matrix4x4[Kids.ZC_N], zcTowM = new Matrix4x4[Kids.ZC_N * 4], zcFlagM = new Matrix4x4[Kids.ZC_N], zcBuckM = new Matrix4x4[Kids.ZC_BUCKETS], stoneM = new Matrix4x4[Kids.SKIP_N], kiteM = new Matrix4x4[Kids.KITE_N], kiteTM = new Matrix4x4[Kids.KITE_N * Kids.KITE_TAIL], czPegM = new Matrix4x4[Kids.CHZ_N], czStkM = new Matrix4x4[Kids.CHZ_N], czRingM = new Matrix4x4[Kids.CHZ_N];
        readonly Vector4[] kiteC = new Vector4[Kids.KITE_N], kiteTC = new Vector4[Kids.KITE_N * Kids.KITE_TAIL];
        readonly Vector3[] kiteLineV = new Vector3[Kids.KITE_N * Kids.KITE_SEGS * 2];
        readonly int[] kiteLineIx = new int[Kids.KITE_N * Kids.KITE_SEGS * 2];
        MaterialPropertyBlock kiteProps, kiteTProps;
        readonly double[] rezSeg = new double[24];
        readonly Vector4[] flyC = new Vector4[Nets.MAX], planeC = new Vector4[Kids.PL_N], lshC = new Vector4[Kids.LSH_N];
        MaterialPropertyBlock props, planeProps, lshProps;
        static readonly int ColorId = Shader.PropertyToID("_Color");

        static Color Lin(int h) => new Color(((h >> 16) & 255) / 255f, ((h >> 8) & 255) / 255f, (h & 255) / 255f).linear;

        // Unity native objects must be allocated on the main thread, not in field initializers.
        void Awake()
        {
            props = new MaterialPropertyBlock();
            planeProps = new MaterialPropertyBlock();
            lshProps = new MaterialPropertyBlock();
            kiteProps = new MaterialPropertyBlock();
            kiteTProps = new MaterialPropertyBlock();
        }

        void Start()
        {
            var bytes = Resources.Load<TextAsset>("TerraMir/netmesh");
            var smooth = Shader.Find("TerraMir/Smooth"); var wing = Shader.Find("TerraMir/Wing"); var tinted = Shader.Find("TerraMir/Tinted");
            if (bytes == null || smooth == null || wing == null || tinted == null) { Debug.LogError("TerraMir: netmesh.bytes or the Smooth/Wing/Tinted shaders are missing"); enabled = false; return; }
            bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma;
            foreach (var b in BuildingMesh.Read(bytes.bytes))
            {
                if (b.Type == "net") net = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "jrope") rope = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "hoop") hoop = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "hstick") stick = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "top") top = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "pplane") plane = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ball") ball = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "tgcap") cap = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "jmband") band = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "paper") boat = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "sack") sack = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "skline") chalk = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "rez") elastic = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "karlink") arm = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "crown") crown = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "shtball") shtBall = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "udorope") udoRope = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "udobag") udoBag = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lapball") lapBall = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lapbat") lapBat = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lapline") lapLine = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "vybball") vybBall = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "hutstk") hutStk = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "hutlf") hutLf = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "hutfl") hutFl = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lshstk") lshStk = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lshhd") lshHd = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "brzdrop") brzDrop = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "tdpjar") tdpJar = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "tdprim") tdpRim = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "tdpwat") tdpWat = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "tdptad") tdpTad = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "tdpdrop") tdpDrop = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "zcbase") zcBase = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "zckeep") zcKeep = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "zctow") zcTow = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "zcflag") zcFlag = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "zcbuck") zcBuck = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "stone") stone = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kite") kite = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "kitetail") kiteTail = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "czpeg") czPeg = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "czstk") czStk = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "czring") czRing = BuildingView.ToMesh(b, gamma);
            }
            if (net == null || rope == null || hoop == null || stick == null || top == null || plane == null || ball == null || cap == null || band == null || boat == null || sack == null || chalk == null || elastic == null || arm == null || crown == null || shtBall == null || udoRope == null || udoBag == null || lapBall == null || lapBat == null || lapLine == null || vybBall == null || hutStk == null || hutLf == null || hutFl == null || lshStk == null || lshHd == null || brzDrop == null || tdpJar == null || tdpRim == null || tdpWat == null || tdpTad == null || tdpDrop == null || zcBase == null || zcKeep == null || zcTow == null || zcFlag == null || zcBuck == null || stone == null || kite == null || kiteTail == null || czPeg == null || czStk == null || czRing == null) { Debug.LogError("TerraMir: netmesh.bytes lacks one of the children's toys"); enabled = false; return; }
            // nbGeo: two wing triangles (z mirrored)
            wings = new Mesh { name = "Butterfly" };
            wings.vertices = new[] { Vector3.zero, new Vector3(-.1f, 0, -.06f), new Vector3(-.09f, 0, .05f), Vector3.zero, new Vector3(.1f, 0, -.06f), new Vector3(.09f, 0, .05f) };
            wings.triangles = new[] { 0, 2, 1, 3, 5, 4 };
            wings.RecalculateBounds();
            mat = new Material(smooth) { enableInstancing = true };
            wingMat = new Material(wing) { enableInstancing = true };
            for (int k = 0; k < Nets.MAX; k++) flyC[k] = Lin(Nets.FLY_COL[k % 4]);
            planeMat = new Material(tinted) { enableInstancing = true };
            for (int k = 0; k < Kids.PL_N; k++) planeC[k] = Lin(Kids.PL_COL[k % 3]);
            var smoothTint = Shader.Find("TerraMir/SmoothTint");   // step U136: the hobby horses' coats
            lshMat = new Material(smoothTint != null ? smoothTint : smooth) { enableInstancing = true };
            var unlit = Shader.Find("TerraMir/Unlit");   // step U138: the drops, MeshBasicMaterial white
            dropMat = new Material(unlit != null ? unlit : smooth) { enableInstancing = true };
            dropMat.SetColor(ColorId, Color.white);
            var seeThrough = Shader.Find("TerraMir/SeeThrough"); var flame = Shader.Find("TerraMir/Flame");   // step U139
            jarMat = new Material(seeThrough != null ? seeThrough : smooth) { enableInstancing = true }; jarMat.SetVector(ColorId, new Vector4(1, 1, 1, .42f));
            watMat = new Material(seeThrough != null ? seeThrough : smooth) { enableInstancing = true }; watMat.SetVector(ColorId, new Vector4(1, 1, 1, .6f));
            tadMat = new Material(flame != null ? flame : smooth) { enableInstancing = true };
            tdpDropMat = new Material(unlit != null ? unlit : smooth) { enableInstancing = true }; tdpDropMat.SetVector(ColorId, Lin(0xcfeaf2));
            kiteMat = new Material(smoothTint != null ? smoothTint : smooth) { enableInstancing = true };   // step U142
            var blob = Shader.Find("TerraMir/Blob");
            if (blob != null) { kiteLineMat = new Material(blob); var lc = Lin(0xf4f1e8); kiteLineMat.SetVector(ColorId, new Vector4(lc.r, lc.g, lc.b, .75f)); }
            kiteLine = new Mesh { name = "KiteStrings" };
            kiteLine.MarkDynamic();
            kiteLine.vertices = kiteLineV;
            for (int q = 0; q < kiteLineIx.Length; q++) kiteLineIx[q] = q;
        }

        void LateUpdate()
        {
            var kids = View != null ? View.Kids : null;
            if (kids == null || mat == null) return;
            double dt = Mathf.Min(Time.deltaTime, .05f), t = Time.time;
            int n = 0, b = 0;
            foreach (var h in kids.List)
            {
                if (n >= Nets.MAX) break;
                if (!(h.Pk == Kids.PK_NET && h.St == "play" && h.Grow > .5)) continue;
                Nets.Ease(h, dt, t);
                Nets.NetAt(h, out double x, out double y, out double z);
                var q = Quaternion.AngleAxis(-(float)(h.Rot * Mathf.Rad2Deg), Vector3.up) * Quaternion.AngleAxis(-(float)(h.Np * Mathf.Rad2Deg), Vector3.right);
                netM[n++] = Matrix4x4.TRS(LandView.ToWorld(x, y, z), q, new Vector3(1.05f, 1.05f, 1.05f));
                if (b < Nets.MAX && Nets.FlyLook(h.Nb, t, h.Ph, out double fx, out double fy, out double fz, out double ry, out double sx, out double s))
                    flyM[b++] = Matrix4x4.TRS(LandView.ToWorld(fx, fy, fz), Quaternion.AngleAxis(-(float)(ry * Mathf.Rad2Deg), Vector3.up), new Vector3((float)sx, (float)s, (float)s));
            }
            int r = 0;
            foreach (var h in kids.List)
            {
                if (r >= ropeM.Length) break;
                if (!(h.Pk == Kids.PK_ROPE && h.St == "play" && h.Grow > .5)) continue;
                Nets.RopeAt(h, out double x, out double y, out double z);
                var q = Quaternion.AngleAxis(-(float)(h.Rot * Mathf.Rad2Deg), Vector3.up) * Quaternion.AngleAxis(-(float)(h.Jp * Mathf.Rad2Deg), Vector3.right);
                ropeM[r++] = Matrix4x4.TRS(LandView.ToWorld(x, y, z), q, Vector3.one * (float)h.Grow);
            }
            if (r > 0) Graphics.DrawMeshInstanced(rope, 0, mat, ropeM, r, null, ShadowCastingMode.Off, true);
            int hn = 0;
            foreach (var h in kids.List)
            {
                if (hn >= Kids.HP_N) break;
                if (!kids.HoopAt(h, out double x, out double y, out double z, out double px, out double py, out double pz, out double tx, out double tz)) continue;
                float g = (float)h.Grow;
                var hq = Quaternion.AngleAxis(-(float)((h.Hr - Mathf.PI / 2) * Mathf.Rad2Deg), Vector3.up) * Quaternion.AngleAxis(-(float)(h.Hs * Mathf.Rad2Deg), Vector3.forward);
                hoopM[hn] = Matrix4x4.TRS(LandView.ToWorld(x, y, z), hq, Vector3.one * g);
                // the stick's box runs from 0 to -1 along its own z (mirrored), so its back looks away from the hoop
                Vector3 P = LandView.ToWorld(px, py, pz), D = LandView.ToWorld(tx, y, tz) - P;
                stickM[hn++] = Matrix4x4.TRS(P, Quaternion.LookRotation(-D, Vector3.up), new Vector3(g, g, D.magnitude));
            }
            if (hn > 0)
            {
                Graphics.DrawMeshInstanced(hoop, 0, mat, hoopM, hn, null, ShadowCastingMode.On, true);
                Graphics.DrawMeshInstanced(stick, 0, mat, stickM, hn, null, ShadowCastingMode.Off, true);
            }
            var tops = View.Tops;
            if (tops != null)
            {
                tops.Update(dt, kids.List);
                int tn = 0;
                foreach (var h in kids.List)
                {
                    var tq = h.Tq;
                    if (tq == null || !tq.Shown || tn >= topM.Length) continue;
                    var tr = Quaternion.AngleAxis(-(float)(tq.Pd * Mathf.Rad2Deg), Vector3.up) * Quaternion.AngleAxis(-(float)(tq.Tilt * Mathf.Rad2Deg), Vector3.right)
                             * Quaternion.AngleAxis(-(float)(tq.Sp * Mathf.Rad2Deg), Vector3.up);
                    topM[tn++] = Matrix4x4.TRS(LandView.ToWorld(tq.Dx, tq.Dy, tq.Dz), tr, Vector3.one * (float)tq.S);
                }
                if (tn > 0) Graphics.DrawMeshInstanced(top, 0, mat, topM, tn, null, ShadowCastingMode.On, true);
            }
            int pn = 0;
            foreach (var h in kids.List)
            {
                if (pn >= planeM.Length) break;
                if (!kids.PlaneAt(h, out double x, out double y, out double z)) continue;
                var p = h.Pp;
                var pq = Quaternion.AngleAxis(-(float)(p[3] * Mathf.Rad2Deg), Vector3.up) * Quaternion.AngleAxis(-(float)(p[4] * Mathf.Rad2Deg), Vector3.right)
                         * Quaternion.AngleAxis((float)(p[5] * Mathf.Rad2Deg), Vector3.forward);
                planeM[pn++] = Matrix4x4.TRS(LandView.ToWorld(x, y, z), pq, Vector3.one * (float)h.Grow);
            }
            if (pn > 0) { planeProps.Clear(); planeProps.SetVectorArray(ColorId, planeC); Graphics.DrawMeshInstanced(plane, 0, planeMat, planeM, pn, planeProps, ShadowCastingMode.On, true); }
            int bn = 0;
            foreach (var c in kids.MJ.Keys)
            {
                if (bn >= ballM.Length) break;
                if (!kids.BallAt(c, t, out double x, out double y, out double z, out double ry, out double spin, out double g)) continue;
                var bq = Quaternion.AngleAxis(-(float)(ry * Mathf.Rad2Deg), Vector3.up) * Quaternion.AngleAxis(-(float)(spin * Mathf.Rad2Deg), Vector3.right);
                ballM[bn++] = Matrix4x4.TRS(LandView.ToWorld(x, y, z), bq, Vector3.one * (float)g);
            }
            if (bn > 0) Graphics.DrawMeshInstanced(ball, 0, mat, ballM, bn, null, ShadowCastingMode.On, true);
            int cn = 0;
            foreach (var c in kids.TG.Keys)
            {
                if (cn >= capM.Length) break;
                if (!kids.TagCap(c, out double x, out double y, out double z, out double tilt, out double rot, out double g)) continue;
                var cq = Quaternion.AngleAxis(-(float)(rot * Mathf.Rad2Deg), Vector3.up) * Quaternion.AngleAxis(-(float)(tilt * Mathf.Rad2Deg), Vector3.right);
                capM[cn++] = Matrix4x4.TRS(LandView.ToWorld(x, y, z), cq, Vector3.one * (float)g);
            }
            if (cn > 0) Graphics.DrawMeshInstanced(cap, 0, mat, capM, cn, null, ShadowCastingMode.Off, true);
            int jn = 0;
            foreach (var c in kids.JM.Keys)
            {
                if (jn >= bandM.Length) break;
                if (!kids.BlindBand(c, out double x, out double y, out double z, out double tilt, out double rot, out double g)) continue;
                var jq = Quaternion.AngleAxis(-(float)(rot * Mathf.Rad2Deg), Vector3.up) * Quaternion.AngleAxis(-(float)(tilt * Mathf.Rad2Deg), Vector3.right);
                bandM[jn++] = Matrix4x4.TRS(LandView.ToWorld(x, y, z), jq, Vector3.one * (float)g);
            }
            if (jn > 0) Graphics.DrawMeshInstanced(band, 0, mat, bandM, jn, null, ShadowCastingMode.Off, true);
            var papers = View.Papers;
            if (papers != null)
            {
                papers.Update(dt, t);
                int pb = 0;
                for (int q = papers.List.Count - 1; q >= 0 && pb < boatM.Length; q--)
                {
                    var o = papers.List[q];
                    var oq = Quaternion.AngleAxis(-(float)(o.Ry * Mathf.Rad2Deg), Vector3.up) * Quaternion.AngleAxis(-(float)(o.Rx * Mathf.Rad2Deg), Vector3.right)
                             * Quaternion.AngleAxis((float)(o.Rz * Mathf.Rad2Deg), Vector3.forward);
                    boatM[pb++] = Matrix4x4.TRS(LandView.ToWorld(o.Dx, o.Dy, o.Dz), oq, Vector3.one * (float)o.S);
                }
                if (pb > 0) Graphics.DrawMeshInstanced(boat, 0, mat, boatM, pb, null, ShadowCastingMode.Off, true);
            }
            int sn = 0;
            foreach (var h in kids.List)
            {
                if (h.Pk != Kids.PK_SACK || h.St != "play" || h.Grow <= .3 || sn >= sackM.Length) continue;
                var sq = Quaternion.AngleAxis(-(float)(h.Rot * Mathf.Rad2Deg), Vector3.up) * Quaternion.AngleAxis(-(float)(h.Tilt * Mathf.Rad2Deg), Vector3.right);
                sackM[sn++] = Matrix4x4.TRS(LandView.ToWorld(h.X + h.Wx, h.Y, h.Z + h.Wz), sq, Vector3.one * (float)(.6 * h.Grow));
            }
            if (sn > 0) Graphics.DrawMeshInstanced(sack, 0, mat, sackM, sn, null, ShadowCastingMode.Off, true);
            int ln = 0;
            foreach (var c in kids.SK.Keys)
                for (int sg = -1; sg <= 1 && ln < chalkM.Length; sg += 2)
                {
                    if (!kids.SackLine(c, sg, out double x, out double y, out double z, out double ry, out double wd)) break;
                    chalkM[ln++] = Matrix4x4.TRS(LandView.ToWorld(x, y, z), Quaternion.AngleAxis(-(float)(ry * Mathf.Rad2Deg), Vector3.up), new Vector3((float)wd, 1, 1));
                }
            if (ln > 0) Graphics.DrawMeshInstanced(chalk, 0, mat, chalkM, ln, null, ShadowCastingMode.Off, true);
            int rn = kids.RezSegs(t, rezSeg);
            for (int k = 0; k < rn; k++)
            {
                Vector3 ra = LandView.ToWorld(rezSeg[k * 6], rezSeg[k * 6 + 1], rezSeg[k * 6 + 2]), rb = LandView.ToWorld(rezSeg[k * 6 + 3], rezSeg[k * 6 + 4], rezSeg[k * 6 + 5]), rd = rb - ra;
                // the piece runs along its own +z in the prototype, -z here: turn -z onto the way to the next point
                var rq = rd.sqrMagnitude > 1e-12f ? Quaternion.LookRotation(-rd, Vector3.up) : Quaternion.identity;
                elasticM[k] = Matrix4x4.TRS(ra, rq, new Vector3(1, 1, Mathf.Max(.001f, rd.magnitude)));
            }
            if (rn > 0) Graphics.DrawMeshInstanced(elastic, 0, mat, elasticM, rn, null, ShadowCastingMode.Off, true);
            var kar = kids.KarShown(t);
            if (kar != null)
            {
                double kox = TerraMath.Wdx(kar.Cx, kar.Cz), koz = TerraMath.Wdz(kar.Cx, kar.Cz);
                int an = 0;
                foreach (var L in kar.Links)
                {
                    if (an >= armM.Length) break;
                    Vector3 ka = LandView.ToWorld(L[0] + kox, L[1], L[2] + koz), kb = LandView.ToWorld(L[3] + kox, L[4], L[5] + koz), kd = kb - ka;
                    var kq = kd.sqrMagnitude > 1e-12f ? Quaternion.LookRotation(-kd, Vector3.up) : Quaternion.identity;
                    armM[an++] = Matrix4x4.TRS(ka, kq, new Vector3(1, 1, Mathf.Max(.001f, kd.magnitude)));
                }
                if (an > 0) Graphics.DrawMeshInstanced(arm, 0, mat, armM, an, null, ShadowCastingMode.Off, true);
                if (kar.Crown != null)
                {
                    crownM[0] = Matrix4x4.TRS(LandView.ToWorld(kar.Crown[0] + kox, kar.Crown[1], kar.Crown[2] + koz), Quaternion.AngleAxis(-(float)(kar.Crown[3] * Mathf.Rad2Deg), Vector3.up), Vector3.one);
                    Graphics.DrawMeshInstanced(crown, 0, mat, crownM, 1, null, ShadowCastingMode.Off, true);
                }
            }
            var ruc = kids.RucShown(t);
            if (ruc != null)
            {
                double rox = TerraMath.Wdx(ruc.Cx, ruc.Cz), roz = TerraMath.Wdz(ruc.Cx, ruc.Cz);
                int un = 0;
                foreach (var L in ruc.Links)
                {
                    if (un >= rucM.Length) break;
                    Vector3 ua = LandView.ToWorld(L[0] + rox, L[1], L[2] + roz), ub = LandView.ToWorld(L[3] + rox, L[4], L[5] + roz), ud = ub - ua;
                    var uq = ud.sqrMagnitude > 1e-12f ? Quaternion.LookRotation(-ud, Vector3.up) : Quaternion.identity;
                    rucM[un++] = Matrix4x4.TRS(ua, uq, new Vector3(.9f, .9f, Mathf.Max(.001f, ud.magnitude)));
                }
                if (un > 0) Graphics.DrawMeshInstanced(arm, 0, mat, rucM, un, null, ShadowCastingMode.Off, true);
            }
            var gus = kids.GusShown(t);
            if (gus != null)
            {
                double gox = TerraMath.Wdx(gus.Cx, gus.Cz), goz = TerraMath.Wdz(gus.Cx, gus.Cz);
                int gn = 0;
                foreach (var L in gus.Links)
                {
                    if (gn >= gusM.Length) break;
                    Vector3 ga = LandView.ToWorld(L[0] + gox, L[1], L[2] + goz), gb = LandView.ToWorld(L[3] + gox, L[4], L[5] + goz), gd = gb - ga;
                    var gq = gd.sqrMagnitude > 1e-12f ? Quaternion.LookRotation(-gd, Vector3.up) : Quaternion.identity;
                    gusM[gn++] = Matrix4x4.TRS(ga, gq, new Vector3(.8f, .8f, Mathf.Max(.001f, gd.magnitude)));
                }
                if (gn > 0) Graphics.DrawMeshInstanced(arm, 0, mat, gusM, gn, null, ShadowCastingMode.Off, true);
            }
            var tel = kids.TelShown(t);
            if (tel != null)
            {
                double tox = TerraMath.Wdx(tel.Cx, tel.Cz), toz = TerraMath.Wdz(tel.Cx, tel.Cz);
                int tn = 0;
                foreach (var L in tel.Links)
                {
                    if (tn >= telM.Length) break;
                    Vector3 ta = LandView.ToWorld(L[0] + tox, L[1], L[2] + toz), tb = LandView.ToWorld(L[3] + tox, L[4], L[5] + toz), td = tb - ta;
                    var tq = td.sqrMagnitude > 1e-12f ? Quaternion.LookRotation(-td, Vector3.up) : Quaternion.identity;
                    telM[tn++] = Matrix4x4.TRS(ta, tq, new Vector3(.8f, .8f, Mathf.Max(.001f, td.magnitude)));
                }
                if (tn > 0) Graphics.DrawMeshInstanced(arm, 0, mat, telM, tn, null, ShadowCastingMode.Off, true);
            }
            var sht = kids.ShtShown(t);
            if (sht != null)
            {
                double sox = TerraMath.Wdx(sht.Cx, sht.Cz), soz = TerraMath.Wdz(sht.Cx, sht.Cz);
                int shn = 0;
                foreach (var L in sht.Links)
                {
                    if (shn >= shtM.Length) break;
                    Vector3 sa = LandView.ToWorld(L[0] + sox, L[1], L[2] + soz), sb = LandView.ToWorld(L[3] + sox, L[4], L[5] + soz), sd = sb - sa;
                    var sq = sd.sqrMagnitude > 1e-12f ? Quaternion.LookRotation(-sd, Vector3.up) : Quaternion.identity;
                    shtM[shn++] = Matrix4x4.TRS(sa, sq, new Vector3(.8f, .8f, Mathf.Max(.001f, sd.magnitude)));
                }
                if (shn > 0) Graphics.DrawMeshInstanced(arm, 0, mat, shtM, shn, null, ShadowCastingMode.Off, true);
                if (sht.Ball != null)
                {
                    var spin = Quaternion.AngleAxis(-(float)(t * 3 * Mathf.Rad2Deg), Vector3.right) * Quaternion.AngleAxis(-(float)(t * 2 * Mathf.Rad2Deg), Vector3.up);
                    shtBallM[0] = Matrix4x4.TRS(LandView.ToWorld(sht.Ball[0] + sox, sht.Ball[1], sht.Ball[2] + soz), spin, Vector3.one);
                    Graphics.DrawMeshInstanced(shtBall, 0, mat, shtBallM, 1, null, ShadowCastingMode.On, true);
                }
            }
            var cep = kids.CepShown(t);
            if (cep != null)
            {
                double cox = TerraMath.Wdx(cep.Cx, cep.Cz), coz = TerraMath.Wdz(cep.Cx, cep.Cz);
                int chn = 0;
                foreach (var L in cep.Links)
                {
                    if (chn >= cepM.Length) break;
                    Vector3 ca = LandView.ToWorld(L[0] + cox, L[1], L[2] + coz), cb = LandView.ToWorld(L[3] + cox, L[4], L[5] + coz), cd = cb - ca;
                    var cq = cd.sqrMagnitude > 1e-12f ? Quaternion.LookRotation(-cd, Vector3.up) : Quaternion.identity;
                    cepM[chn++] = Matrix4x4.TRS(ca, cq, new Vector3(.8f, .8f, Mathf.Max(.001f, cd.magnitude)));
                }
                if (chn > 0) Graphics.DrawMeshInstanced(arm, 0, mat, cepM, chn, null, ShadowCastingMode.Off, true);
            }
            var udo = kids.UdoShown(t);
            if (udo != null)
            {
                double uox = TerraMath.Wdx(udo.Cx, udo.Cz), uoz = TerraMath.Wdz(udo.Cx, udo.Cz); var R = udo.Rope; var B = udo.Bag;
                Vector3 ra = LandView.ToWorld(R[0] + uox, R[1], R[2] + uoz), rb = LandView.ToWorld(R[3] + uox, R[4], R[5] + uoz), rd = rb - ra;
                var rq = rd.sqrMagnitude > 1e-12f ? Quaternion.LookRotation(-rd, Vector3.up) : Quaternion.identity;
                udoRopeM[0] = Matrix4x4.TRS(ra, rq, new Vector3(1, 1, Mathf.Max(.001f, rd.magnitude)));
                Graphics.DrawMeshInstanced(udoRope, 0, mat, udoRopeM, 1, null, ShadowCastingMode.Off, true);
                udoBagM[0] = Matrix4x4.TRS(LandView.ToWorld(B[0] + uox, B[1], B[2] + uoz), Quaternion.AngleAxis(-(float)((B[3] + t * 2) * Mathf.Rad2Deg), Vector3.up), Vector3.one * (float)udo.Sc);
                Graphics.DrawMeshInstanced(udoBag, 0, mat, udoBagM, 1, null, ShadowCastingMode.On, true);
            }
            var kosh = kids.KoshShown(t);
            if (kosh != null)
            {
                double kox2 = TerraMath.Wdx(kosh.Cx, kosh.Cz), koz2 = TerraMath.Wdz(kosh.Cx, kosh.Cz);
                int khn = 0;
                foreach (var L in kosh.Links)
                {
                    if (khn >= koshM.Length) break;
                    Vector3 ka = LandView.ToWorld(L[0] + kox2, L[1], L[2] + koz2), kb = LandView.ToWorld(L[3] + kox2, L[4], L[5] + koz2), kd = kb - ka;
                    var kq = kd.sqrMagnitude > 1e-12f ? Quaternion.LookRotation(-kd, Vector3.up) : Quaternion.identity;
                    koshM[khn++] = Matrix4x4.TRS(ka, kq, new Vector3(.8f, .8f, Mathf.Max(.001f, kd.magnitude)));
                }
                if (khn > 0) Graphics.DrawMeshInstanced(arm, 0, mat, koshM, khn, null, ShadowCastingMode.Off, true);
            }
            var lap = kids.LapShown(t);
            if (lap != null)
            {
                double lpx = TerraMath.Wdx(lap.Cx, lap.Cz), lpz = TerraMath.Wdz(lap.Cx, lap.Cz);
                for (int lpi = 0; lpi < 2; lpi++)
                {
                    var lpw = lap.Lines[lpi];
                    lapLineM[lpi] = Matrix4x4.TRS(LandView.ToWorld(lpw[0] + lpx, lpw[1], lpw[2] + lpz), Quaternion.AngleAxis(-(float)(lpw[3] * Mathf.Rad2Deg), Vector3.up), new Vector3(1, 1, (float)lpw[4]));
                }
                Graphics.DrawMeshInstanced(lapLine, 0, mat, lapLineM, 2, null, ShadowCastingMode.Off, true);
                lapBallM[0] = Matrix4x4.Translate(LandView.ToWorld(lap.Ball[0] + lpx, lap.Ball[1], lap.Ball[2] + lpz));
                Graphics.DrawMeshInstanced(lapBall, 0, mat, lapBallM, 1, null, ShadowCastingMode.On, true);
                var lpb = lap.Bat;
                Vector3 lpA = LandView.ToWorld(lpb[0] + lpx, lpb[1], lpb[2] + lpz), lpB = LandView.ToWorld(lpb[3] + lpx, lpb[4], lpb[5] + lpz), lpD = lpB - lpA;
                var lpQ = lpD.sqrMagnitude > 1e-12f ? Quaternion.LookRotation(-lpD, Vector3.up) : Quaternion.identity;
                lapBatM[0] = Matrix4x4.TRS(lpA, lpQ, new Vector3(1, 1, Mathf.Max(.001f, lpD.magnitude)));
                Graphics.DrawMeshInstanced(lapBat, 0, mat, lapBatM, 1, null, ShadowCastingMode.On, true);
            }
            var grl = kids.GrlShown(t);
            if (grl != null)
            {
                double gpx = TerraMath.Wdx(grl.Cx, grl.Cz), gpz = TerraMath.Wdz(grl.Cx, grl.Cz);
                int gln = 0;
                foreach (var L in grl.Links)
                {
                    if (gln >= grlM.Length) break;
                    Vector3 ga = LandView.ToWorld(L[0] + gpx, L[1], L[2] + gpz), gb = LandView.ToWorld(L[3] + gpx, L[4], L[5] + gpz), gd = gb - ga;
                    var gq = gd.sqrMagnitude > 1e-12f ? Quaternion.LookRotation(-gd, Vector3.up) : Quaternion.identity;
                    grlM[gln++] = Matrix4x4.TRS(ga, gq, new Vector3(.8f, .8f, Mathf.Max(.001f, gd.magnitude)));
                }
                if (gln > 0) Graphics.DrawMeshInstanced(arm, 0, mat, grlM, gln, null, ShadowCastingMode.Off, true);
            }
            int vbn = 0;
            foreach (var vkv in kids.VYB)
            {
                if (vbn >= vybM.Length) break;
                var vg = kids.VybCalc(vkv.Key, t);
                if (vg == null || vg.Ball == null) continue;
                double vcx = vkv.Key % View.Land.W + .5, vcz = vkv.Key / View.Land.W + .5, vwx = TerraMath.Wdx(vcx, vcz), vwz = TerraMath.Wdz(vcx, vcz);
                var vb = vg.Ball; float vgr = (float)vg.Gr;
                var vq = Quaternion.AngleAxis(-(float)(vg.A * Mathf.Rad2Deg), Vector3.up) * Quaternion.AngleAxis(-(float)(t * 3 * Mathf.Rad2Deg), Vector3.right);
                vybM[vbn++] = Matrix4x4.TRS(LandView.ToWorld(vb[0] + vwx, View.Land.StandY(vb[0], vb[2]) + vb[1] * vgr, vb[2] + vwz), vq, Vector3.one * vgr);
            }
            if (vbn > 0) Graphics.DrawMeshInstanced(vybBall, 0, mat, vybM, vbn, null, ShadowCastingMode.On, true);
            for (int hk = 0; hk < kids.HutNs; hk++)
            {
                var hs = kids.HutStk[hk]; var hdir = new Vector3((float)hs[3], (float)hs[4], -(float)hs[5]);
                hutSM[hk] = Matrix4x4.TRS(LandView.ToWorld(hs[0], hs[1], hs[2]), Quaternion.FromToRotation(Vector3.up, hdir), new Vector3(1, (float)hs[6], 1));
            }
            if (kids.HutNs > 0) Graphics.DrawMeshInstanced(hutStk, 0, mat, hutSM, kids.HutNs, null, ShadowCastingMode.On, true);
            for (int hk = 0; hk < kids.HutNl; hk++)
            {
                var hl = kids.HutLf[hk];
                hutLM[hk] = Matrix4x4.TRS(LandView.ToWorld(hl[0], hl[1], hl[2]), Quaternion.AngleAxis(-(float)(hl[3] * Mathf.Rad2Deg), Vector3.up) * Quaternion.AngleAxis(-.75f * Mathf.Rad2Deg, Vector3.right), Vector3.one * (float)hl[4]);
            }
            if (kids.HutNl > 0) Graphics.DrawMeshInstanced(hutLf, 0, mat, hutLM, kids.HutNl, null, ShadowCastingMode.On, true);
            for (int hk = 0; hk < kids.HutNf; hk++)
            {
                var hf = kids.HutFl[hk];
                hutFM[hk] = Matrix4x4.TRS(LandView.ToWorld(hf[0], hf[1], hf[2]), Quaternion.AngleAxis(-(float)(hf[3] * Mathf.Rad2Deg), Vector3.up), Vector3.one * (float)hf[4]);
            }
            if (kids.HutNf > 0) Graphics.DrawMeshInstanced(hutFl, 0, mat, hutFM, kids.HutNf, null, ShadowCastingMode.Off, true);
            int lsn = 0;
            foreach (var h in kids.List)
            {
                if (lsn >= Kids.LSH_N) break;
                if (!(h.Pk == Kids.PK_LSH && h.St == "play" && h.Grow > .5)) continue;
                int lc = h.Play, lci = lc % View.Land.W, lcj = lc / View.Land.W; double lwx = TerraMath.Wdx(lci + .5, lcj + .5), lwz = TerraMath.Wdz(lci + .5, lcj + .5);
                var lsm = Matrix4x4.TRS(LandView.ToWorld(h.X + lwx, h.Y != 0 ? h.Y : View.Land.StandY(h.X, h.Z), h.Z + lwz), Quaternion.AngleAxis(-(float)(h.Rot * Mathf.Rad2Deg), Vector3.up), Vector3.one * (float)h.Grow);
                lshSM[lsn] = lsm;
                lshHM[lsn] = lsm * Matrix4x4.Translate(new Vector3(0, .16f, -.11f)) * Matrix4x4.Scale(Vector3.one * 1.4f) * Matrix4x4.Translate(new Vector3(0, -.16f, .11f));
                lshC[lsn] = Lin(Kids.LSH_COL[h.K % Kids.LSH_COL.Length]);
                lsn++;
            }
            if (lsn > 0)
            {
                Graphics.DrawMeshInstanced(lshStk, 0, mat, lshSM, lsn, null, ShadowCastingMode.Off, true);
                lshProps.Clear(); lshProps.SetVectorArray(ColorId, lshC);
                Graphics.DrawMeshInstanced(lshHd, 0, lshMat, lshHM, lsn, lshProps, ShadowCastingMode.On, true);
            }
            int bzn = 0;
            foreach (var bd in kids.BrzDr)
            {
                if (bzn >= brzM.Length) break;
                brzM[bzn++] = Matrix4x4.TRS(LandView.ToWorld(bd.X, bd.Y, bd.Z), Quaternion.identity, new Vector3(1, 1 + Mathf.Min(1.5f, Mathf.Abs((float)bd.Vy) * .6f), 1));
            }
            if (bzn > 0) Graphics.DrawMeshInstanced(brzDrop, 0, dropMat, brzM, bzn, null, ShadowCastingMode.Off, false);
            for (int jk = 0; jk < kids.TdpNj; jk++)
            {
                var tj = kids.TdpJar[jk];
                jarM[jk] = Matrix4x4.TRS(LandView.ToWorld(tj[0], tj[1], tj[2]), Quaternion.AngleAxis(-(float)(tj[3] * Mathf.Rad2Deg), Vector3.up) * Quaternion.AngleAxis(-(float)(tj[4] * Mathf.Rad2Deg), Vector3.right), Vector3.one);
                watM[jk] = jarM[jk] * Matrix4x4.Scale(new Vector3(1, (float)tj[6], 1));
            }
            if (kids.TdpNj > 0)
            {
                Graphics.DrawMeshInstanced(tdpRim, 0, mat, jarM, kids.TdpNj, null, ShadowCastingMode.Off, false);
                Graphics.DrawMeshInstanced(tdpWat, 0, watMat, watM, kids.TdpNj, null, ShadowCastingMode.Off, false);
                Graphics.DrawMeshInstanced(tdpJar, 0, jarMat, jarM, kids.TdpNj, null, ShadowCastingMode.Off, false);
            }
            for (int tk = 0; tk < kids.TdpNt; tk++)
            {
                var tt = kids.TdpTad[tk];
                var tq = Quaternion.AngleAxis(-(float)(tt[3] * Mathf.Rad2Deg), Vector3.up) * Quaternion.AngleAxis(-(float)(tt[4] * Mathf.Rad2Deg), Vector3.right) * Quaternion.AngleAxis(-(float)(tt[5] * Mathf.Rad2Deg), Vector3.up);
                tadM[tk] = Matrix4x4.TRS(LandView.ToWorld(tt[0], tt[1], tt[2]), tq, Vector3.one);
            }
            if (kids.TdpNt > 0) Graphics.DrawMeshInstanced(tdpTad, 0, tadMat, tadM, kids.TdpNt, null, ShadowCastingMode.Off, false);
            int tdn = 0;
            foreach (var td in kids.TdpDr)
            {
                if (tdn >= tdpDropM.Length) break;
                tdpDropM[tdn++] = Matrix4x4.Translate(LandView.ToWorld(td.X, td.Y, td.Z));
            }
            if (tdn > 0) Graphics.DrawMeshInstanced(tdpDrop, 0, tdpDropMat, tdpDropM, tdn, null, ShadowCastingMode.Off, false);
            int zb = 0, zk = 0, zt = 0, zf = 0;   // step U140
            for (int zp = 0; zp < kids.ZcNp; zp++)
            {
                var zr = kids.ZcPart[zp];
                var zm = Matrix4x4.TRS(LandView.ToWorld(zr[1], zr[2], zr[3]), Quaternion.AngleAxis(-(float)(zr[4] * Mathf.Rad2Deg), Vector3.up), new Vector3(1, (float)zr[5], 1));
                switch ((int)zr[0])
                {
                    case Kids.ZC_BASE: if (zb < zcBaseM.Length) zcBaseM[zb++] = zm; break;
                    case Kids.ZC_KEEP: if (zk < zcKeepM.Length) zcKeepM[zk++] = zm; break;
                    case Kids.ZC_TOWER: if (zt < zcTowM.Length) zcTowM[zt++] = zm; break;
                    default: if (zf < zcFlagM.Length) zcFlagM[zf++] = zm; break;
                }
            }
            if (zb > 0) Graphics.DrawMeshInstanced(zcBase, 0, mat, zcBaseM, zb, null, ShadowCastingMode.On, false);
            if (zk > 0) Graphics.DrawMeshInstanced(zcKeep, 0, mat, zcKeepM, zk, null, ShadowCastingMode.On, false);
            if (zt > 0) Graphics.DrawMeshInstanced(zcTow, 0, mat, zcTowM, zt, null, ShadowCastingMode.On, false);
            if (zf > 0) Graphics.DrawMeshInstanced(zcFlag, 0, mat, zcFlagM, zf, null, ShadowCastingMode.Off, false);
            for (int zu = 0; zu < kids.ZcNb; zu++)
            {
                var zw = kids.ZcBuck[zu];
                zcBuckM[zu] = Matrix4x4.TRS(LandView.ToWorld(zw[0], zw[1], zw[2]), Quaternion.identity, Vector3.one * (float)zw[3]);
            }
            if (kids.ZcNb > 0) Graphics.DrawMeshInstanced(zcBuck, 0, mat, zcBuckM, kids.ZcNb, null, ShadowCastingMode.Off, false);
            for (int skn = 0; skn < kids.StoneN; skn++)   // step U141
            {
                var skv = kids.StoneAt[skn];
                stoneM[skn] = Matrix4x4.TRS(LandView.ToWorld(skv[0], skv[1], skv[2]), Quaternion.AngleAxis(-(float)(skv[3] * Mathf.Rad2Deg), Vector3.up), Vector3.one * 1.3f);
            }
            if (kids.StoneN > 0) Graphics.DrawMeshInstanced(stone, 0, mat, stoneM, kids.StoneN, null, ShadowCastingMode.Off, false);
            for (int kk = 0; kk < kids.KiteNk; kk++)   // step U142: three.js's matrix with z mirrored on both sides
            {
                var K = kids.KiteAt[kk];
                var km = Matrix4x4.identity;
                km.m00 = (float)K[3]; km.m10 = (float)K[4]; km.m20 = -(float)K[5];
                km.m01 = (float)K[6]; km.m11 = (float)K[7]; km.m21 = -(float)K[8];
                km.m02 = -(float)K[9]; km.m12 = -(float)K[10]; km.m22 = (float)K[11];
                km.m03 = (float)K[0]; km.m13 = (float)K[1]; km.m23 = -(float)K[2];
                kiteM[kk] = km; kiteC[kk] = Lin(Kids.KITE_COL[(int)K[12]]);
            }
            if (kids.KiteNk > 0) { kiteProps.Clear(); kiteProps.SetVectorArray(ColorId, kiteC); Graphics.DrawMeshInstanced(kite, 0, kiteMat, kiteM, kids.KiteNk, kiteProps, ShadowCastingMode.Off, false); }
            for (int kti = 0; kti < kids.KiteNt; kti++)
            {
                var kt = kids.KiteTailAt[kti];
                kiteTM[kti] = Matrix4x4.TRS(LandView.ToWorld(kt[0], kt[1], kt[2]), Quaternion.AngleAxis(-(float)(kt[3] * Mathf.Rad2Deg), Vector3.up) * Quaternion.AngleAxis((float)(kt[4] * Mathf.Rad2Deg), Vector3.forward), Vector3.one * (float)kt[5]);
                kiteTC[kti] = kt[6] == 1 ? (Vector4)Lin(Kids.KITE_COL[(int)kids.KiteAt[kti / Kids.KITE_TAIL][12]]) : new Vector4(1, 1, 1, 1);
            }
            if (kids.KiteNt > 0) { kiteTProps.Clear(); kiteTProps.SetVectorArray(ColorId, kiteTC); Graphics.DrawMeshInstanced(kiteTail, 0, kiteMat, kiteTM, kids.KiteNt, kiteTProps, ShadowCastingMode.Off, false); }
            if (kids.KiteNl > 0 && kiteLineMat != null)
            {
                for (int kl = 0; kl < kids.KiteNl; kl++)
                {
                    var ks = kids.KiteLine[kl];
                    kiteLineV[kl * 2] = LandView.ToWorld(ks[0], ks[1], ks[2]); kiteLineV[kl * 2 + 1] = LandView.ToWorld(ks[3], ks[4], ks[5]);
                }
                kiteLine.vertices = kiteLineV;
                kiteLine.SetIndices(kiteLineIx, 0, kids.KiteNl * 2, MeshTopology.Lines, 0);
                Graphics.DrawMesh(kiteLine, Matrix4x4.identity, kiteLineMat, 0, null, 0, null, ShadowCastingMode.Off, false);
            }
            for (int cg = 0; cg < kids.ChzNd; cg++)   // step U143
            {
                var cp = kids.ChzPegAt[cg]; var cr = kids.ChzRingAt[cg]; var cs = kids.ChzStkAt[cg];
                czPegM[cg] = Matrix4x4.TRS(LandView.ToWorld(cp[0], cp[1], cp[2]), Quaternion.AngleAxis(-(float)(cp[3] * Mathf.Rad2Deg), Vector3.up) * Quaternion.AngleAxis((float)(cp[4] * Mathf.Rad2Deg), Vector3.forward), Vector3.one * (float)cp[5]);
                czRingM[cg] = Matrix4x4.TRS(LandView.ToWorld(cr[0], cr[1], cr[2]), Quaternion.identity, Vector3.one * (float)cr[3]);
                czStkM[cg] = Matrix4x4.TRS(LandView.ToWorld(cs[0], cs[1], cs[2]), Quaternion.AngleAxis(-(float)(cs[4] * Mathf.Rad2Deg), Vector3.up) * Quaternion.AngleAxis((float)(cs[3] * Mathf.Rad2Deg), Vector3.right), Vector3.one * (float)cs[5]);
            }
            if (kids.ChzNd > 0)
            {
                Graphics.DrawMeshInstanced(czPeg, 0, mat, czPegM, kids.ChzNd, null, ShadowCastingMode.On, false);
                Graphics.DrawMeshInstanced(czRing, 0, mat, czRingM, kids.ChzNd, null, ShadowCastingMode.Off, false);
                Graphics.DrawMeshInstanced(czStk, 0, mat, czStkM, kids.ChzNd, null, ShadowCastingMode.Off, false);
            }
            if (n > 0) Graphics.DrawMeshInstanced(net, 0, mat, netM, n, null, ShadowCastingMode.Off, true);
            if (b > 0) { props.Clear(); props.SetVectorArray(ColorId, flyC); Graphics.DrawMeshInstanced(wings, 0, wingMat, flyM, b, props, ShadowCastingMode.Off, false); }
        }
    }
}
